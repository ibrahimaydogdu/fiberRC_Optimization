Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports FemRcModel
Imports Ex2Model
Imports Ex3Model

'Kullanim: Ex3Dump.exe <cikti dizini> [x vektoru: "2,2,2,..." ...]. Her tasarim icin: (A) Analysis3D butun kombinasyon x eleman x istasyon kuvvetleri (6 bilesen, "R" biçimi), Face, SwayPart, Sustained -> KUVVET dokumu (SHA);
'(B) Ex3Result ozeti (maliyet, T, MaxG, kiris As/Av/s, kolon D/C) -> OZET dokumu (burulma gerekmeyen tasarimlarda J ile T BIT-BIT ayni beklenir).
Module Program
    Function DesignX(name As String) As Integer()
        Select Case name
            Case "mid" : Return {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1}
            Case "big" : Return {6, 4, 5, 4, 3, 3, 3, 3, 3, 3, 0, 1}
            Case "min" : Return {0, 2, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0}
            Case "ort" : Return {3, 1, 2, 3, 0, 2, 1, 3, 2, 0, 1, 2}
        End Select
        Return name.Split(","c).Select(Function(s) Integer.Parse(s)).ToArray()
    End Function
    'ACI 6.4.3.2 desen TAMLIK testi (FEM): gravite kombinasyonlari (brut model) zarfi <-> TUM panel yuk durumlari (2^(panel x kat) alt kume) kesin ust siniri.
    'Dogrusal superpozisyon: kesin zarf = D kismi (1,2 x SW,G) + SUM_p max(0, c_p) (en buyuk) / SUM_p min(0, c_p) (en kucuk); c_p = 1,6 L_kat x QP_p istasyon kuvveti. Ayni istasyonlarda program zarfi (Gross gravite kombinasyonlari).
    'Kapsam: kiris M3 (+/-), V2 (mutlak), T (mutlak). Oran = program/kesin sinir (>= 1: tam). Kesin sinir ACI'nin istedigi iki desenden (6.4.3.2 a, b) KATI olabilir: program < sinir ACI ihlali ANLAMINA GELMEZ; ACI esdegerligi ayrica DOGRULANAMADI olarak etiketlenir.
    Sub PatternMode(outDir As String, dn As String)
        Dim ci = CultureInfo.InvariantCulture
        Dim x = DesignX(dn)
        Dim spec As New FrameSpec3D
        Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
        Dim r As Ex3Result = prob.Evaluate(x)
        Dim a = r.Analysis
        Dim fm = a.GrossFrame
        Dim sb As New StringBuilder
        sb.AppendLine("design;element;group;comp;exact_bound;program_envelope;ratio_program_over_bound;n_bound_patterns_nonzero")
        Dim dnames = RcCombos3D.DNames(spec)
        Dim nWorst As Integer = 0, minRatio As Double = 9.0
        Dim gross = Enumerable.Range(0, a.Combos.Count).Where(Function(k) a.Combos(k).Gross).ToList()
        For ei As Integer = 0 To fm.Model.Elements.Count - 1
            If fm.IsColumn(ei) Then Continue For
            Dim ns As Integer = a.StationX(ei).Length
            For comp As Integer = 0 To 2
                Dim cidx As Integer = If(comp = 0, 5, If(comp = 1, 1, 3))
                Dim nm As String = If(comp = 0, "M3", If(comp = 1, "V2", "T"))
                Dim exMax(ns - 1) As Double, exMin(ns - 1) As Double
                Dim nnz As Integer = 0
                For j As Integer = 0 To ns - 1
                    Dim dsum As Double = 0.0
                    For Each d In dnames : dsum += 1.2 * a.PatStations(True, d, ei)(j)(cidx) : Next
                    Dim up As Double = 0.0, dn2 As Double = 0.0
                    For f As Integer = 1 To spec.NStory
                        For pnl As Integer = 0 To fm.NPanels - 1
                            Dim c As Double = 1.6 * fm.Lval(f) * a.PatStations(True, fm.QPName(pnl, f), ei)(j)(cidx)
                            If c > 0 Then up += c : If j = 0 Then nnz += 1
                            If c < 0 Then dn2 += c : If j = 0 Then nnz += 1
                        Next
                    Next
                    exMax(j) = dsum + up : exMin(j) = dsum + dn2
                Next
                Dim pMax As Double = Double.MinValue, pMin As Double = Double.MaxValue, bMax As Double = Double.MinValue, bMin As Double = Double.MaxValue
                For j As Integer = 0 To ns - 1
                    For Each k In gross
                        Dim v As Double = a.Station(k)(ei)(j)(cidx)
                        pMax = Math.Max(pMax, v) : pMin = Math.Min(pMin, v)
                    Next
                    bMax = Math.Max(bMax, exMax(j)) : bMin = Math.Min(bMin, exMin(j))
                Next
                Dim pos As Double, ex1 As Double, neg As Double, ex2 As Double
                If comp = 0 Then
                    sb.AppendLine(dn & ";" & fm.Model.Elements(ei).Name & ";" & fm.Model.Elements(ei).Group & ";M3+;" & bMax.ToString("R", ci) & ";" & pMax.ToString("R", ci) & ";" & (pMax / bMax).ToString("R", ci) & ";" & nnz)
                    sb.AppendLine(dn & ";" & fm.Model.Elements(ei).Name & ";" & fm.Model.Elements(ei).Group & ";M3-;" & bMin.ToString("R", ci) & ";" & pMin.ToString("R", ci) & ";" & (If(bMin <> 0, pMin / bMin, 1.0)).ToString("R", ci) & ";" & nnz)
                Else
                    Dim bAbs As Double = Math.Max(Math.Abs(bMax), Math.Abs(bMin)), pAbs As Double = Math.Max(Math.Abs(pMax), Math.Abs(pMin))
                    sb.AppendLine(dn & ";" & fm.Model.Elements(ei).Name & ";" & fm.Model.Elements(ei).Group & ";" & nm & ";" & bAbs.ToString("R", ci) & ";" & pAbs.ToString("R", ci) & ";" & (If(bAbs > 1.0E-9, pAbs / bAbs, 1.0)).ToString("R", ci) & ";" & nnz)
                End If
            Next
        Next
        File.WriteAllText(Path.Combine(outDir, "patterns_" & dn.Replace(",", "_") & ".csv"), sb.ToString())
        Console.WriteLine("patterns " & dn & " yazildi")
    End Sub

#If TDLL Then
    'T-ENV (V4): kiris burulma zarfi, G ve W oturumlari AYRI (FEM; ETABS yok). Esik/Al/At-s eleman duzeyinde (BeamTorsion.Design, oturum zarfi ve toplam zarf).
    Sub TorsionEnvMode(outDir As String, dn As String)
        Dim ci = CultureInfo.InvariantCulture
        Dim x = DesignX(dn)
        Dim spec As New FrameSpec3D
        Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
        Dim dz As Ex3Design = prob.Decode(x)
        Dim r As Ex3Result = prob.Evaluate(x)
        Dim a = r.Analysis, m = a.GrossFrame.Model
        Dim sb As New StringBuilder
        sb.AppendLine("design;element;group;b_mm;h_mm;fc_MPa;Tu_G_kNm;Tu_W_kNm;Tu_all_kNm;phiTth_kNm;phiTcr_kNm;req_G;req_W;req_all;ratio_G;ratio_W;Al_all_mm2;AtPerSReq_all;AtPerS_all;group_Tu_kNm;group_req;group_Al_mm2")
        For ei As Integer = 0 To m.Elements.Count - 1
            If a.GrossFrame.IsColumn(ei) Then Continue For
            Dim e = m.Elements(ei), bd = dz.Beams(e.Group)
            Dim tg As Double = BeamTorsion.ElementEnvelopeSession(a, ei, True), tw As Double = BeamTorsion.ElementEnvelopeSession(a, ei, False), tall As Double = BeamTorsion.ElementEnvelope(a, ei)
            Dim t0 = BeamTorsion.Design(bd.B, bd.H, bd.Fc, tall)
            Dim grp = r.BeamRes(e.Group)
            sb.AppendLine(dn & ";" & e.Name & ";" & e.Group & ";" & bd.B & ";" & bd.H & ";" & bd.Fc & ";" & (tg / 1.0E6).ToString("R", ci) & ";" & (tw / 1.0E6).ToString("R", ci) & ";" & (tall / 1.0E6).ToString("R", ci) & ";" & (t0.PhiTth / 1.0E6).ToString("R", ci) & ";" & (t0.PhiTcr / 1.0E6).ToString("R", ci) & ";" & If(tg >= t0.PhiTth, 1, 0) & ";" & If(tw >= t0.PhiTth, 1, 0) & ";" & If(t0.Required, 1, 0) & ";" & (tg / t0.PhiTth).ToString("R", ci) & ";" & (tw / t0.PhiTth).ToString("R", ci) & ";" & t0.Al.ToString("R", ci) & ";" & t0.AtPerSReq.ToString("R", ci) & ";" & t0.AtPerS.ToString("R", ci) & ";" & (grp.Torsion.Tu / 1.0E6).ToString("R", ci) & ";" & If(grp.Torsion.Required, 1, 0) & ";" & grp.Torsion.Al.ToString("R", ci))
        Next
        File.WriteAllText(Path.Combine(outDir, "tenv_" & dn.Replace(",", "_") & ".csv"), sb.ToString())
        Console.WriteLine("tenv " & dn & " yazildi")
    End Sub
#End If

    'V2d (R-SINIF): kisita yakin uygun tasarim uretimi. Baslangic = kisa FEM aramasi (Ex3RunnerT) en iyi uygun x'leri; tek degisken azaltma (kesit indeksi -1 / fc indeksi -1) rastgele sirayla,
    'T = 0 korundukca kabul (tohum sabit) -> uygun bolgenin sinirinda bir tasarim. Cikti: descent.csv (x, maliyet, T, kolon D/C, kiris g, baskin kisit).
    Sub DescentMode(outDir As String, starts As List(Of String), seed As Integer)
        Dim ci = CultureInfo.InvariantCulture
        Dim spec As New FrameSpec3D
        Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
        Dim sb As New StringBuilder
        sb.AppendLine("start;final_x;cost;T;steps;col_dc_max;col_dc_C1;col_dc_C2;col_dc_C3;governing;max_g_noG8")
        Dim rnd As New Random(seed)
        For Each st In starts
            Dim x = DesignX(st)
            Dim cur As Ex3Result = prob.Evaluate(x)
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
                        cur = r : steps += 1 : improved = True
                    Else
                        x(v) += 1
                    End If
                Next
            End While
            Dim cd = cur.ColRes
            sb.AppendLine(st & ";" & String.Join(",", x) & ";" & cur.Cost.Total.ToString("R", ci) & ";" & cur.T.ToString("R", ci) & ";" & steps & ";" & cd.Values.Max(Function(c) c.DcrMax).ToString("F4", ci) & ";" & cd("C1").DcrMax.ToString("F4", ci) & ";" & cd("C2").DcrMax.ToString("F4", ci) & ";" & cd("C3").DcrMax.ToString("F4", ci) & ";" & cur.Governing.Replace(";", ",") & ";" & cur.MaxG.Where(Function(t) Not t.Item1.StartsWith("g8")).Max(Function(t) t.Item2).ToString("F6", ci))
            Console.WriteLine("descent " & st & " -> " & String.Join(",", x))
        Next
        File.WriteAllText(Path.Combine(outDir, "descent.csv"), sb.ToString())
    End Sub

    Function Main(args As String()) As Integer
        Dim ci = CultureInfo.InvariantCulture
        Dim outDir As String = args(0)
        If Environment.GetEnvironmentVariable("PH8") = "0" Then BeamTorsion.Ph8Enabled = False : Console.WriteLine("PH8 = KAPALI (BeamTorsion.Ph8Enabled=False)")
        If Environment.GetEnvironmentVariable("NOEX") = "1" Then Ex3Model.ColumnCheck3D.NoNonSwayExemption = True : Console.WriteLine("NoNonSwayExemption = ACIK (muafiyet YOK)")
        If Environment.GetEnvironmentVariable("DD") = "1" Then RcCombos3D.IncludeDD = True : Console.WriteLine("IncludeDD = ACIK (F642 dd varyanti)")
        Directory.CreateDirectory(outDir)
#If TDLL Then
        If args.Length > 1 AndAlso args(1) = "tenv" Then
            For Each dn In args.Skip(2) : TorsionEnvMode(outDir, dn) : Next
            Return 0
        End If
#End If
        If args.Length > 2 AndAlso args(1) = "descent" Then
            DescentMode(outDir, args.Skip(3).ToList(), Integer.Parse(args(2)))
            Return 0
        End If
        If args.Length > 1 AndAlso args(1) = "patterns" Then
            For Each dn In args.Skip(2) : PatternMode(outDir, dn) : Next
            Return 0
        End If
        If args.Length > 2 AndAlso args(1) = "time" Then
            Dim reps As Integer = Integer.Parse(args(2))
            Dim sbT As New StringBuilder
            For Each dn In args.Skip(3)
                Dim xx = DesignX(dn)
                Dim sp As New FrameSpec3D
                Dim pr As New Ex3Problem(sp, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
                pr.Evaluate(xx)  'isinma
                Dim ts As New List(Of Double)
                For k As Integer = 1 To reps
                    Dim sw = System.Diagnostics.Stopwatch.StartNew()
                    pr.Evaluate(xx)
                    ts.Add(sw.Elapsed.TotalMilliseconds)
                Next
                ts.Sort()
                sbT.AppendLine(dn.Replace(",", "_") & ";median_ms;" & ts(ts.Count \ 2).ToString("F2", ci) & ";min_ms;" & ts(0).ToString("F2", ci) & ";max_ms;" & ts(ts.Count - 1).ToString("F2", ci))
            Next
            File.WriteAllText(Path.Combine(outDir, "time.csv"), sbT.ToString())
            Console.Write(sbT.ToString())
            Return 0
        End If
        For Each dn In args.Skip(1)
            Dim x = DesignX(dn)
            Dim spec As New FrameSpec3D
            Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
            Dim r As Ex3Result = prob.Evaluate(x)
            Dim a = r.Analysis
            Dim f As New StringBuilder, o As New StringBuilder
            For ci2 As Integer = 0 To a.Combos.Count - 1
                f.AppendLine("combo " & ci2 & " " & a.Combos(ci2).Name & " gross=" & a.Combos(ci2).Gross)
                For ei As Integer = 0 To a.GrossFrame.Model.Elements.Count - 1
                    Dim st = a.Station(ci2)(ei)
                    If st Is Nothing Then f.AppendLine(ei & ";null") : Continue For
                    For j As Integer = 0 To st.Length - 1
                        f.AppendLine(ei & ";" & j & ";" & String.Join(";", st(j).Select(Function(v) v.ToString("R", ci))))
                    Next
                    If a.Face(ci2)(ei) IsNot Nothing Then f.AppendLine("F;" & String.Join(";", a.Face(ci2)(ei).Select(Function(v) v.ToString("R", ci))))
                    If a.SwayPart(ci2)(ei) IsNot Nothing Then f.AppendLine("S;" & String.Join(";", a.SwayPart(ci2)(ei).Select(Function(v) v.ToString("R", ci))) & ";" & a.Sustained(ci2)(ei).ToString("R", ci))
                Next
            Next
            o.AppendLine("cost;" & r.Cost.Total.ToString("R", ci) & ";T;" & r.T.ToString("R", ci) & ";Fpen;" & r.Fpen.ToString("R", ci))
            For Each g In r.MaxG : o.AppendLine("maxG;" & g.Item1 & ";" & g.Item2.ToString("R", ci)) : Next
            For Each kv In r.BeamRes.OrderBy(Function(q) q.Key)
                o.AppendLine("beam;" & kv.Key & ";" & kv.Value.AsTop.ToString("R", ci) & ";" & kv.Value.AsBot.ToString("R", ci) & ";" & kv.Value.DTop.ToString("R", ci) & ";" & kv.Value.DBot.ToString("R", ci) & ";" & kv.Value.DcFlex.ToString("R", ci) & ";" & kv.Value.G10.ToString("R", ci))
                Dim s = r.BeamShr(kv.Key)
                o.AppendLine("shear;" & kv.Key & ";" & s.AvPerS.ToString("R", ci) & ";" & s.S.ToString("R", ci) & ";" & s.AvSProvided.ToString("R", ci) & ";" & s.DcShear.ToString("R", ci) & ";" & s.G_Crush.ToString("R", ci))
            Next
            For Each kv In r.ColRes.OrderBy(Function(q) q.Key)
                o.AppendLine("col;" & kv.Key & ";" & kv.Value.DcrMax.ToString("R", ci) & ";" & kv.Value.Rho.ToString("R", ci) & ";" & kv.Value.NBars)
            Next
            Dim tag As String = dn.Replace(",", "_")
            File.WriteAllText(Path.Combine(outDir, "forces_" & tag & ".txt"), f.ToString())
            File.WriteAllText(Path.Combine(outDir, "summary_" & tag & ".txt"), o.ToString())
            Console.WriteLine("dump " & tag & " ok; Ex3Model " & GetType(Ex3Problem).Assembly.Location)
        Next
        Return 0
    End Function
End Module
