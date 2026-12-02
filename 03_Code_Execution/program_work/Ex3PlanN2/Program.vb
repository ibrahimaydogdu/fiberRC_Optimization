Option Explicit On
Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Threading.Tasks
Imports FemRcModel
Imports Ex2Model
Imports Ex3Model

'Ex3PlanN2 (IA-6, IA gercek kullanici mesaji 2026-12-02: "N2 kodunu simdi baslat"): N2 aday uretici + siniflandirici. YALNIZ FEM; ETABS YOK; git YOK; kampanya/WP-8 DEGIL.
'R-1 (Claude onerisi, geri alinabilir): koşucu gunlugu DEGISTIRILMEDI; bu ince host Optimizers.Run'u ayni konfigurasyonla (noex=1, dd=0, OneDimMove=False, tohum 8001-8004, 1 500 FE)
'  cagirir ve amac fonksiyonu icinde HER uygun (T = 0) FE'nin x'ini ve FEM ozelliklerini toplar (FE-basina x akisi).
'Kullanim: Ex3PlanN2 --out <dizin> [--seed0 8000] [--runs 4] [--fes 1500] [--dop 2] [--bseed 8500] [--poolb 2000] [--poolbext 6000] [--dseed 8242]
'Girdi disi: n1-n9 x vektorleri (Hamming icin; V2d design_classes.csv + V2D_ERRATA §6; ETABS ciktisi DEGIL).
Module Program
    Const ErrPenalty As Double = 1.0E+12

    Function Arg(args() As String, name As String, def As String) As String
        For i As Integer = 0 To args.Length - 2
            If args(i) = "--" & name Then Return args(i + 1)
        Next
        Return def
    End Function

    Function Sha256Of(path As String) As String
        Using fs = File.OpenRead(path)
            Using sha = System.Security.Cryptography.SHA256.Create()
                Return BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "").ToLowerInvariant()
            End Using
        End Using
    End Function

    Function Sha256Text(s As String) As String
        Using sha = System.Security.Cryptography.SHA256.Create()
            Return BitConverter.ToString(sha.ComputeHash(New UTF8Encoding(False).GetBytes(s))).Replace("-", "").ToLowerInvariant()
        End Using
    End Function

    Sub WriteLf(path As String, lines As IEnumerable(Of String))
        File.WriteAllText(path, String.Join(vbLf, lines) & vbLf, New UTF8Encoding(False))
    End Sub

    Function VersionLine() As String
        Dim parts As New List(Of String)
        For Each t In {GetType(Ex3Problem), GetType(Ex2Problem), GetType(Optimizers), GetType(RcCore.PriceSet), GetType(FemCore.FemModel)}
            Dim p As String = t.Assembly.Location
            parts.Add(System.IO.Path.GetFileName(p) & " sha256=" & Sha256Of(p))
        Next
        Return String.Join("; ", parts)
    End Function

    Function F(v As Double) As String
        Return v.ToString("R", CultureInfo.InvariantCulture)
    End Function

    Function Refs() As List(Of RefDesign)
        'x vektorleri: V2d design_classes.csv (n1, n2, n5, n6, n7, n9) ve V2D_ERRATA §6 (n3, n4, n8, aday #9). ETABS ciktisi DEGIL.
        'Not: n9 icin SELECTED_DESIGNS (4,0,3,0,0,5,0,1,0,0,0,1) ile ERRATA "aday #9" (4,0,5,0,1,3,1,0,0,0,0,0) farkli yazilmis; ikisi de dislama kumesinde (daha siki).
        Dim l As New List(Of RefDesign)
        Dim add = Sub(nm As String, s As String) l.Add(New RefDesign With {.Name = nm, .X = s.Split(","c).Select(Function(t) Integer.Parse(t)).ToArray()})
        add("n1", "3,1,3,0,1,1,1,2,0,0,0,1")
        add("n2", "4,0,3,0,1,1,1,0,0,0,0,2")
        add("n3", "4,0,3,0,4,0,1,0,0,0,0,2")
        add("n4", "4,0,3,0,0,4,0,1,0,0,0,2")
        add("n5", "4,0,3,0,1,1,1,1,0,0,0,0")
        add("n6", "4,0,3,0,1,2,0,1,0,0,0,0")
        add("n7", "4,0,3,0,1,1,0,1,0,0,0,1")
        add("n8", "4,0,3,0,1,1,2,0,0,0,0,1")
        add("n9", "4,0,3,0,0,5,0,1,0,0,0,1")
        add("n9-ERRATA#9", "4,0,5,0,1,3,1,0,0,0,0,0")
        Return l
    End Function

    Class RunRec
        Public Method As String, Run, Seed As Integer
        Public Feats As New List(Of CandFeat)
        Public BestX As Integer() = Nothing
        Public BestCost As Double = Double.PositiveInfinity
        Public Fe, NFeas, Errors, FeatFail As Integer
        Public Last As String = ""
    End Class

    Function Main(args As String()) As Integer
        Dim ci = CultureInfo.InvariantCulture
        Dim outDir As String = Arg(args, "out", "n2_out")
        Dim seed0 As Integer = Integer.Parse(Arg(args, "seed0", "8000"))
        Dim runs As Integer = Integer.Parse(Arg(args, "runs", "4"))
        Dim fes As Integer = Integer.Parse(Arg(args, "fes", "1500"))
        Dim dop As Integer = Math.Min(2, Integer.Parse(Arg(args, "dop", "2")))      'cekirdek siniri: dop <= 2
        Dim bseed As Integer = Integer.Parse(Arg(args, "bseed", "8500"))
        Dim nB As Integer = Integer.Parse(Arg(args, "poolb", "2000"))
        Dim nBExt As Integer = Integer.Parse(Arg(args, "poolbext", "6000"))
        Dim dseed As Integer = Integer.Parse(Arg(args, "dseed", "8242"))
        Dim fRule As String = Arg(args, "fRule", "default")
        If fRule <> "default" AndAlso fRule <> "posthoc" Then Console.Error.WriteLine("--fRule default|posthoc") : Return 2
        N2Rules.FRule = fRule
        Directory.CreateDirectory(outDir)
        Dim sw = Diagnostics.Stopwatch.StartNew()

        'konfigurasyon: K2 ACIK (noex=1), K4 KAPALI (dd=0), K1 ph/8 ACIK (varsayilan), tum-boyut hamle (OneDimMove=False); lifsiz. ReportDrift kapali (T/maliyet/ozellikleri etkilemez; sure).
        Dim spec As New FrameSpec3D
        Dim prob As New Ex3Problem(spec, New RcCore.PriceSet() With {.Fibre = 90.0}, False, ShearModels.ByName("delta", False), 1.0, False)
        prob.Opts.ReportDrift = False
        prob.Opts.G9Constraint = False
        prob.Opts.BothWindSigns = False
        prob.Opts.BeamAxial = True
        prob.Opts.DeflCheck = True
        Ex3Model.ColumnCheck3D.NoNonSwayExemption = True
        Ex3Model.RcCombos3D.IncludeDD = False
        Optimizers.OneDimMove = False
        Dim flags As String = "NoNonSwayExemption=" & Ex3Model.ColumnCheck3D.NoNonSwayExemption & "; IncludeDD=" & Ex3Model.RcCombos3D.IncludeDD & "; OneDimMove=" & Optimizers.OneDimMove & "; Ph8Enabled=" & Ex3Model.BeamTorsion.Ph8Enabled & "; fibre=False; drift=False; g9=False; signs=False; axial=True; defl=True"

        '---- Havuz A: YAKO/BTO/ATO x runs x fes (R-1: FE-basina x akisi)
        Dim tasks As New List(Of Tuple(Of String, Integer))
        For Each mname In {"YAKO", "BTO", "ATO"}
            For rr As Integer = 1 To runs : tasks.Add(Tuple.Create(mname, rr)) : Next
        Next
        Dim recs(tasks.Count - 1) As RunRec
        Dim popts As New ParallelOptions With {.MaxDegreeOfParallelism = dop}
        Parallel.For(0, tasks.Count, popts, Sub(ti)
                                                Dim t = tasks(ti)
                                                Dim rec As New RunRec With {.Method = t.Item1, .Run = t.Item2, .Seed = seed0 + t.Item2}
                                                Dim seen As New HashSet(Of String)
                                                Dim obj = Function(x As Integer()) As Double
                                                              rec.Fe += 1
                                                              Try
                                                                  Dim r = prob.Evaluate(x)
                                                                  If r.T = 0.0 Then
                                                                      rec.NFeas += 1
                                                                      If seen.Add(String.Join(",", x)) Then
                                                                          Try
                                                                              rec.Feats.Add(N2Features.Extract(r, x, "A/" & rec.Method & "/r" & rec.Run & "/FE" & rec.Fe))
                                                                          Catch exF As Exception
                                                                              rec.FeatFail += 1 : rec.Last = "feat:" & exF.Message
                                                                          End Try
                                                                      End If
                                                                      If r.Cost.Total < rec.BestCost Then rec.BestCost = r.Cost.Total : rec.BestX = CType(x.Clone(), Integer())
                                                                  End If
                                                                  Return r.Fpen
                                                              Catch ex As Exception
                                                                  rec.Errors += 1 : rec.Last = ex.GetType().Name
                                                                  Return ErrPenalty
                                                              End Try
                                                          End Function
                                                Optimizers.Run(rec.Method, obj, prob.Lb, prob.Ub, fes, rec.Seed, Nothing)
                                                recs(ti) = rec
                                            End Sub)
        Dim pool As New List(Of CandFeat)
        Dim index As New HashSet(Of String)
        Dim addCand = Function(c As CandFeat) As Boolean
                          If index.Add(c.XKey) Then pool.Add(c) : Return True
                          Return False
                      End Function
        Dim nA As Integer = 0
        For Each rec In recs
            For Each c In rec.Feats
                If addCand(c) Then nA += 1
            Next
        Next
        '---- tek-degisken azaltma inisi (tohum 8242): her kosunun en iyi uygun x'i baslangic; T = 0 korundukca kabul
        Dim rnd As New Random(dseed)
        Dim nDesc As Integer = 0, nDescStart As Integer = 0
        For Each rec In recs
            If rec.BestX Is Nothing Then Continue For
            nDescStart += 1
            Dim x = CType(rec.BestX.Clone(), Integer())
            Dim steps As Integer = 0
            Dim improved As Boolean = True
            While improved
                improved = False
                Dim order = Enumerable.Range(0, x.Length).OrderBy(Function(i) rnd.Next()).ToList()
                For Each v In order
                    If x(v) <= 0 Then Continue For
                    x(v) -= 1
                    Dim r As Ex3Result = Nothing
                    Try : r = prob.Evaluate(x) : Catch : r = Nothing : End Try
                    If r IsNot Nothing AndAlso r.T = 0.0 Then
                        steps += 1 : improved = True
                        If addCand(N2Features.Extract(r, x, "A/descent/" & rec.Method & "/r" & rec.Run & "/step" & steps)) Then nDesc += 1
                    Else
                        x(v) += 1
                    End If
                Next
            End While
        Next

        '---- Havuz B: tohum 8500, kutuda duzgun rastgele; ilk poolb (2 000) FE; E/F bos kalirsa dizinin devami (2 001 .. poolbext)
        Dim lb = prob.Lb, ub = prob.Ub
        Dim brnd As New Random(bseed)
        Dim bx As New List(Of Integer())
        For k As Integer = 0 To nBExt - 1
            Dim x(lb.Length - 1) As Integer
            For i As Integer = 0 To lb.Length - 1 : x(i) = brnd.Next(lb(i), ub(i) + 1) : Next
            bx.Add(x)
        Next
        Dim evalB = Function(lo As Integer, hi As Integer, ext As Boolean) As List(Of CandFeat)
                        Dim res(hi - lo - 1) As CandFeat
                        Dim errs As Integer = 0
                        Parallel.For(lo, hi, popts, Sub(k)
                                                            Try
                                                                Dim r = prob.Evaluate(bx(k))
                                                                If r.T = 0.0 Then
                                                                    Dim cf = N2Features.Extract(r, bx(k), "B/" & (k + 1))
                                                                    cf.Ext = ext
                                                                    res(k - lo) = cf
                                                                End If
                                                            Catch
                                                                Threading.Interlocked.Increment(errs)
                                                            End Try
                                                        End Sub)
                        Dim l As New List(Of CandFeat)
                        For Each c In res
                            If c IsNot Nothing Then l.Add(c)
                        Next
                        evalBErrors += errs
                        Return l
                    End Function
        Dim bBase As List(Of CandFeat) = evalB(0, nB, False)
        Dim nBFeas As Integer = bBase.Count, nBAdded As Integer = 0
        For Each c In bBase
            If addCand(c) Then nBAdded += 1
        Next
        Dim refList = Refs()
        Dim allowExt As New HashSet(Of String)
        Dim outc = N2Select.SelectAll(pool, refList, allowExt)
        Dim extUsed As Boolean = False, nBExtFeas As Integer = 0, nBExtAdded As Integer = 0
        If Not outc.Picks.ContainsKey("E") OrElse Not outc.Picks.ContainsKey("F") Then
            extUsed = True
            Dim bExt = evalB(nB, nBExt, True)
            nBExtFeas = bExt.Count
            For Each c In bExt
                If addCand(c) Then nBExtAdded += 1
            Next
            allowExt.Add("E") : allowExt.Add("F")
            outc = N2Select.SelectAll(pool, refList, allowExt)
        End If

        '---- ciktilar (deterministik; sure ayri dosyada)
        Dim hdr = "idx;origin;ext;x;cost_TL;governing;colDcMax;critCol;critDcG;critDcW;windOverG;BG1_torsReq;BG1_windGov;BG1_rowsTop;BG1_rowsBot;BG1_topFaceDc;BG1_botFaceDc;BG1_topFlexGov;BG1_botFlexGov;BG1_avsRatioG;BG1_stirrupGov;BG2_torsReq;BG2_windGov;BG2_rowsTop;BG2_rowsBot;BG2_topFaceDc;BG2_botFaceDc;BG2_topFlexGov;BG2_botFlexGov;BG2_avsRatioG;BG2_stirrupGov;maxElemTuRatio;minInteriorBotMargin"
        Dim featRow = Function(i As Integer, c As CandFeat) As String
                          Dim sb As New StringBuilder
                          Dim cr = c.CritCol()
                          sb.Append(i & ";" & c.Origin & ";" & c.Ext & ";" & c.XKey & ";" & F(c.Cost) & ";" & c.Governing.Replace(";", ",") & ";" & F(cr.Dc) & ";" & cr.Name & ";" & F(cr.DcG) & ";" & F(cr.DcW) & ";" & If(cr.DcG > 0.0, F(cr.DcW / cr.DcG), "inf"))
                          For Each gn In {"BG1", "BG2"}
                              Dim g = c.Groups.FirstOrDefault(Function(q) q.Name = gn)
                              If g Is Nothing Then
                                  sb.Append(";;;;;;;;;;;")
                              Else
                                  sb.Append(";" & g.TorsionRequired & ";" & g.WindGoverns & ";" & g.RowsTop & ";" & g.RowsBot & ";" & F(g.TopFaceDc) & ";" & F(g.BotFaceDc) & ";" & g.TopFlexGov & ";" & g.BotFlexGov & ";" & F(g.AvsRatioG) & ";" & g.StirrupGov)
                              End If
                          Next
                          sb.Append(";" & F(c.Elems.Max(Function(e) e.TuRatio)))
                          Dim ms = c.Elems.Where(Function(e) e.Interior AndAlso Not Double.IsNaN(e.BotMargin)).Select(Function(e) e.BotMargin).ToList()
                          sb.Append(";" & If(ms.Count = 0, "none", F(ms.Min())))
                          Return sb.ToString()
                      End Function
        Dim lines As New List(Of String)
        lines.Add(hdr)
        For i As Integer = 0 To pool.Count - 1 : lines.Add(featRow(i, pool(i))) : Next
        WriteLf(Path.Combine(outDir, "N2_POOL_FEATURES.csv"), lines)

        Dim cl As New List(Of String)
        cl.Add("design;class;rank;" & hdr & ";classDetail;xSha256")
        For ci2 As Integer = 0 To N2Rules.ClassOrder.Length - 1
            Dim cls = N2Rules.ClassOrder(ci2)
            If outc.Picks.ContainsKey(cls) Then
                Dim k = outc.Picks(cls)
                cl.Add("N2-" & cls & ";" & cls & ";" & outc.Rank(ci2)(k) & ";" & featRow(k, pool(k)) & ";" & outc.Evals(ci2)(k).Detail & ";" & Sha256Text(pool(k).XKey))
            Else
                cl.Add("N2-" & cls & ";" & cls & ";ARANDI, BULUNAMADI" & New String(";"c, hdr.Split(";"c).Length + 1))
            End If
        Next
        Dim candPath = Path.Combine(outDir, "N2_CANDIDATES.csv")
        WriteLf(candPath, cl)
        WriteLf(Path.Combine(outDir, "N2_CANDIDATES_SHA256.txt"), {Sha256Of(candPath) & "  N2_CANDIDATES.csv"})

        'ELENENLER_FULL.csv: her havuz adayi x her sinif durumu (silinmez)
        Dim el As New List(Of String)
        el.Add("idx;origin;x;cost_TL;" & String.Join(";", N2Rules.ClassOrder.Select(Function(c) "status_" & c)))
        For i As Integer = 0 To pool.Count - 1
            el.Add(i & ";" & pool(i).Origin & ";" & pool(i).XKey & ";" & F(pool(i).Cost) & ";" & String.Join(";", outc.Status(i).Select(Function(s) s.Replace(";", ","))))
        Next
        Dim elPath = Path.Combine(outDir, "ELENENLER_FULL.csv")
        WriteLf(elPath, el)

        Dim md As New List(Of String)
        md.Add("# ELENENLER.md: N2 aday uretimi (FEM-only; ETABS GORULMEDEN; uretici cikti, elle duzenlenmez)")
        md.Add("")
        md.Add("Etiket: Ex3PlanN2 ciktisi. Hicbir sayi makale bulgusu degil; 'N2 dogrulama sonucu' degil. Elenenler SILINMEZ: tam tablo `ELENENLER_FULL.csv` (SHA-256 `" & Sha256Of(elPath) & "`), her aday x her sinif durumu. n1-n9 ve V2d/V2e/V2f ETABS ciktilari secimde kullanilmadi (yalniz n1-n9 x vektorleri Hamming icin).")
        If fRule = "posthoc" Then md.Add("") : md.Add("**POST-HOC ETIKETI:** N2-F kurali (`--fRule posthoc`: etriye araligi belirleyici = `strength` VEYA `smax(Av/s by strength)`) havuz sonuclari gorulduktan sonra secildi (IA karari 2026-12-02). Onceki (varsayilan) kuralla N2-F bos. B ve D secimleri bu kuraldan etkilenmez (ardisik atama; F son sinif).")
        md.Add("")
        md.Add("## Havuz")
        md.Add("| Kaynak | Deger |")
        md.Add("|---|---|")
        md.Add("| Havuz A kosulari | " & String.Join(", ", recs.Select(Function(r) r.Method & " r" & r.Run & " tohum " & r.Seed & " (FE " & r.Fe & ", uygun FE " & r.NFeas & ", benzersiz uygun x " & r.Feats.Count & ", hata " & r.Errors & ", ozellik hatasi " & r.FeatFail & ")")) & " |")
        md.Add("| Havuz A benzersiz uygun x (aramadan, FE-basina akis R-1) | " & nA & " |")
        md.Add("| Tek-degisken azaltma inisi (tohum " & dseed & ", " & nDescStart & " baslangic) ek benzersiz x | " & nDesc & " |")
        md.Add("| Havuz B (tohum " & bseed & ", ilk " & nB & " ornek) uygun (T = 0) | " & nBFeas & " (havuza eklenen benzersiz: " & nBAdded & ") |")
        md.Add("| Havuz B genisletme (" & (nB + 1) & ".." & nBExt & ") kullanildi mi | " & If(extUsed, "EVET (E ve/veya F bos kaldi; yalniz E/F icin; uygun " & nBExtFeas & ", eklenen " & nBExtAdded & ")", "HAYIR") & " |")
        md.Add("| Toplam havuz (benzersiz x) | " & pool.Count & " |")
        md.Add("")
        md.Add("## Sinif ozeti")
        md.Add("| Sinif | Ozellik tutan | Hamming elemesi | A1'den ayrismama | daha iyi sirali aday var | onceki sinifa atandi | Sonuc |")
        md.Add("|---|---|---|---|---|---|---|")
        For ci2 As Integer = 0 To N2Rules.ClassOrder.Length - 1
            Dim cls = N2Rules.ClassOrder(ci2)
            Dim st = Enumerable.Range(0, pool.Count).Select(Function(i) outc.Status(i)(ci2)).ToList()
            Dim okN = outc.Evals(ci2).Count(Function(e) e.Ok)
            Dim res As String = If(outc.Picks.ContainsKey(cls), "SECILDI: x=" & pool(outc.Picks(cls)).XKey & " (idx " & outc.Picks(cls) & ", " & pool(outc.Picks(cls)).Origin & ")", "ARANDI, BULUNAMADI")
            md.Add("| " & cls & " | " & okN & " | " & Enumerable.Count(st, Function(s) s.StartsWith("Hamming")) & " | " & Enumerable.Count(st, Function(s) s.StartsWith("A1'den")) & " | " & Enumerable.Count(st, Function(s) s.StartsWith("sinifta daha iyi")) & " | " & Enumerable.Count(st, Function(s) s.StartsWith("atandi")) & " | " & res & " |")
        Next
        md.Add("")
        md.Add("## Sinif basina siralanmis ozellik tutan adaylar (ilk 25; secilmeyenlerin elenme nedeni)")
        For ci2 As Integer = 0 To N2Rules.ClassOrder.Length - 1
            Dim cls = N2Rules.ClassOrder(ci2)
            md.Add("")
            md.Add("### N2-" & cls)
            Dim idxs = Enumerable.Range(0, pool.Count).Where(Function(i) outc.Rank(ci2)(i) > 0).OrderBy(Function(i) outc.Rank(ci2)(i)).Take(25).ToList()
            If idxs.Count = 0 Then
                md.Add("Ozellik tutan aday yok: ARANDI, BULUNAMADI (kural gevsetilmedi).")
                Continue For
            End If
            md.Add("| sira | idx | x | havuz/kaynak | maliyet TL | ozellik | durum |")
            md.Add("|---|---|---|---|---|---|---|")
            For Each i In idxs
                md.Add("| " & outc.Rank(ci2)(i) & " | " & i & " | " & pool(i).XKey & " | " & pool(i).Origin & " | " & F(pool(i).Cost) & " | " & outc.Evals(ci2)(i).Detail & " | " & outc.Status(i)(ci2) & " |")
            Next
        Next
        WriteLf(Path.Combine(outDir, "ELENENLER.md"), md)

        Dim lg As New List(Of String)
        lg.Add("# N2_SELECTION_LOG (deterministik kisim; sure N2_RUNTIME.txt'de)")
        lg.Add("version: " & VersionLine())
        lg.Add("flags: " & flags)
        lg.Add("fRule: " & fRule & If(fRule = "posthoc", " (N2-F 'etriye araligi belirleyici' = strength VEYA smax(Av/s by strength); POST-HOC: havuz sonuclari gorulduktan sonra, IA karari 2026-12-02)", " (varsayilan: yalniz strength)"))
        lg.Add("seeds: poolA seed0=" & seed0 & " runs=" & runs & " (tohum " & (seed0 + 1) & ".." & (seed0 + runs) & "); descent " & dseed & "; poolB " & bseed)
        lg.Add("budget: fes=" & fes & " per run; poolB " & nB & " (ext " & nBExt & " kullanildi=" & extUsed & ")")
        lg.Add("poolB eval errors: " & evalBErrors)
        lg.Add("pool: A " & nA & ", descent " & nDesc & ", B " & nBAdded & ", Bext " & nBExtAdded & ", total " & pool.Count)
        lg.Add("hamming min: " & N2Rules.HammingMin & "; refs: " & String.Join(",", refList.Select(Function(r) r.Name)))
        lg.Add("selection order: " & String.Join(",", N2Rules.ClassOrder) & "; sequential (secilen aday sonraki siniflara atanamaz)")
        For ci2 As Integer = 0 To N2Rules.ClassOrder.Length - 1
            Dim cls = N2Rules.ClassOrder(ci2)
            lg.Add("class " & cls & ": " & If(outc.Picks.ContainsKey(cls), "x=" & pool(outc.Picks(cls)).XKey & " idx=" & outc.Picks(cls), "ARANDI, BULUNAMADI") & "; ozellik tutan " & outc.Evals(ci2).Count(Function(e) e.Ok))
        Next
        WriteLf(Path.Combine(outDir, "N2_SELECTION_LOG.txt"), lg)
        File.WriteAllText(Path.Combine(outDir, "N2_RUNTIME.txt"), "wallSeconds," & sw.Elapsed.TotalSeconds.ToString("F1", ci) & ",dop," & dop & vbLf)
        Console.WriteLine("N2 tamam: havuz " & pool.Count & ", secilen " & outc.Picks.Count & "/7, sure " & sw.Elapsed.TotalSeconds.ToString("F1", ci) & " s")
        Return 0
    End Function

    Private evalBErrors As Integer = 0
End Module
