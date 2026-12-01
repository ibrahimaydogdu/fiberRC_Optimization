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

'WP-7 (EX3_SPEC v0.5 §18; EX3_CAMPAIGN_PREREG v0.2 §6): kutu fizibilitesi testi. FEM, ETABS yok, optimizasyon/kampanya/pilot yok. Hicbir sayi makale bulgusu degildir.
'Kullanim: Ex3Feas --out <dir> [--n 2000] [--seed 20261122]
Class Pt
    Public Arm, Label As String
    Public X As Integer()
    Public Cost, T, Fpen As Double
    Public Feasible, FibreZero, Err As Boolean
    Public Gov As String = ""
    Public MaxG As Double()
    Public Viol As Double()
    Public WindBinding As Boolean
    Public Sec As Double
End Class

Module Program
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    Dim names As String() = Nothing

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

    Function Eval(prob As Ex3Problem, arm As String, label As String, x As Integer()) As Pt
        Dim p As New Pt With {.Arm = arm, .Label = label, .X = CType(x.Clone(), Integer())}
        Dim sw = Diagnostics.Stopwatch.StartNew()
        Try
            Dim r = prob.Evaluate(x)
            p.Cost = r.Cost.Total : p.T = r.T : p.Fpen = r.Fpen
            p.Feasible = (r.T = 0.0) : p.FibreZero = r.FibreZero : p.Gov = r.Governing : p.WindBinding = r.WindBinding
            p.MaxG = r.MaxG.Select(Function(t) t.Item2).ToArray()
            p.Viol = r.Violations.Select(Function(t) t.Item2).ToArray()
            If names Is Nothing Then
                SyncLock GetType(Pt)
                    If names Is Nothing Then names = r.MaxG.Select(Function(t) t.Item1).ToArray()
                End SyncLock
            End If
        Catch ex As Exception
            p.Err = True : p.Gov = "ERR " & ex.GetType().Name & ": " & ex.Message.Replace(","c, ";"c).Replace(vbLf, " ")
            p.Cost = Double.NaN : p.T = Double.NaN : p.Fpen = Double.NaN
        End Try
        p.Sec = sw.Elapsed.TotalSeconds
        Return p
    End Function

    Function FeasibleIgnoring(p As Pt, ign As IEnumerable(Of Integer)) As Boolean
        If p.Err Then Return False
        Dim s As New HashSet(Of Integer)(ign)
        For i As Integer = 0 To p.Viol.Length - 1
            If Not s.Contains(i) AndAlso p.Viol(i) > 0.0 Then Return False
        Next
        Return True
    End Function

    Function Family(nm As String) As String
        Dim parts = nm.Split(" "c)
        If parts(0).StartsWith("g") AndAlso parts(0).Length <= 3 Then Return parts(0)
        Return parts(0) & "-" & parts(1)
    End Function

    Function XStr(x As Integer()) As String
        Return String.Join(" ", x)
    End Function

    Sub WritePts(path As String, pts As IEnumerable(Of Pt))
        Dim sb As New StringBuilder
        sb.Append("arm,label,x,cost_TL,T,Fpen,feasible,fibreZero,windBinding,governing,error,sec")
        For Each n In names : sb.Append(",maxG:" & n.Replace(","c, ";"c)) : Next
        sb.AppendLine()
        For Each p In pts
            sb.Append(p.Arm & "," & p.Label.Replace(","c, ";"c) & "," & XStr(p.X) & "," & p.Cost.ToString("R", ci) & "," & p.T.ToString("R", ci) & "," & p.Fpen.ToString("R", ci) & "," & p.Feasible & "," & p.FibreZero & "," & p.WindBinding & "," & p.Gov.Replace(","c, ";"c) & "," & p.Err & "," & p.Sec.ToString("F3", ci))
            For i As Integer = 0 To names.Length - 1 : sb.Append("," & If(p.Err, "NaN", p.MaxG(i).ToString("F6", ci))) : Next
            sb.AppendLine()
        Next
        File.WriteAllText(path, sb.ToString(), New UTF8Encoding(False))
    End Sub

    Function MidX(prob As Ex3Problem) As Integer()
        Return Enumerable.Range(0, prob.NVars).Select(Function(i) (prob.Lb(i) + prob.Ub(i) + 1) \ 2).ToArray()   'yukari yuvarlanmis orta (onceden tanimli kural)
    End Function

    Function Q(v As List(Of Double), f As Double) As Double
        If v.Count = 0 Then Return Double.NaN
        Dim s = v.OrderBy(Function(a) a).ToList()
        Return s(CInt(Math.Min(s.Count - 1, Math.Floor(f * (s.Count - 1)))))
    End Function

    Function Main(args() As String) As Integer
        Dim outDir As String = Arg(args, "out", "feas_out")
        Dim nRand As Integer = Integer.Parse(Arg(args, "n", "2000"))
        Dim seed As Integer = Integer.Parse(Arg(args, "seed", "20261122"))
        Directory.CreateDirectory(outDir)
        Dim sum As New StringBuilder
        Dim Say = Sub(s As String)
                    sum.AppendLine(s) : Console.WriteLine(s)
                End Sub
        Dim pr As New RcCore.PriceSet With {.Fibre = 90.0}
        Dim spec As New FrameSpec3D
        Dim probPlain As New Ex3Problem(spec, pr, False, ShearModels.ByName("delta", False), 1.0, False)
        Dim probFull As New Ex3Problem(spec, pr, False, ShearModels.ByName("delta", False), 1.0, True)
        Dim probFib As New Ex3Problem(spec, pr, True, ShearModels.ByName("delta", True), 1.0, False)
        For Each pb In {probPlain, probFull, probFib}
            pb.Opts.ReportDrift = True : pb.Opts.G9Constraint = False : pb.Opts.BothWindSigns = False : pb.Opts.BeamAxial = True : pb.Opts.DeflCheck = True
        Next
        Dim verParts As New List(Of String)
        For Each t In {GetType(Ex3Problem), GetType(Ex2Problem), GetType(Optimizers), GetType(RcCore.PriceSet), GetType(FemCore.FemModel)}
            verParts.Add(System.IO.Path.GetFileName(t.Assembly.Location) & " sha256=" & Sha256Of(t.Assembly.Location))
        Next
        verParts.Add("Ex3Feas.exe sha256=" & Sha256Of(GetType(Program).Assembly.Location))
        Say("# program: " & String.Join("; ", verParts) & "; Ex3Model built=" & File.GetLastWriteTimeUtc(GetType(Ex3Problem).Assembly.Location).ToString("s") & "Z; ETABS=not used (FEM only)")
        Say("# n_random=" & nRand & ", seed=" & seed & ", fibre price 90 TL/kg, fR scale 1.0, shear format delta, opts: drift report on, g9 not constraint, beam axial on, defl check on; mid = (Lb+Ub+1)\2")
        Say("# baslangic UTC " & DateTime.UtcNow.ToString("s"))

        Dim ceil = Function(pb As Ex3Problem) As Integer()
                       Dim x = CType(pb.Ub.Clone(), Integer())
                       If pb.UseFibre Then
                           For k As Integer = 12 To 15 : x(k) = 0 : Next
                       End If
                       Return x
                   End Function
        Dim allPts As New List(Of Pt)
        'N&C Tablo 4 (spec 0.16): BG1 h350 b200; BG2 h300 b200; C1 250x350; C2,C3 300x250 (x x y); kolon fc' 30
        Dim ncX = Function(beamFcIdx As Integer, colFcIdx As Integer) As Integer()
                      Return {1, 0, 1, 0, 0, 2, 1, 0, 1, 0, beamFcIdx, colFcIdx}
                  End Function
        Dim arms As New List(Of Tuple(Of String, Ex3Problem))
        arms.Add(Tuple.Create("PLAIN_main", probPlain))
        arms.Add(Tuple.Create("FIBRE_main", probFib))
        arms.Add(Tuple.Create("PLAIN_fullbox", probFull))
        Dim fixedPts As New List(Of Pt)
        For Each a In arms
            Dim pb = a.Item2
            fixedPts.Add(Eval(pb, a.Item1, "CEILING", ceil(pb)))
            fixedPts.Add(Eval(pb, a.Item1, "FLOOR", New Integer(pb.NVars - 1) {}))
            fixedPts.Add(Eval(pb, a.Item1, "MID", MidX(pb)))
            If Not pb.UseFibre Then
                If a.Item1 = "PLAIN_fullbox" Then
                    fixedPts.Add(Eval(pb, a.Item1, "NC_TABLE4(beam fc25,col fc30)", ncX(0, 1)))
                Else
                    fixedPts.Add(Eval(pb, a.Item1, "NC_TABLE4_geom(beam fc30,col fc30)", ncX(0, 1)))
                    fixedPts.Add(Eval(pb, a.Item1, "NC_TABLE4_geom(beam fc40,col fc30)", ncX(1, 1)))
                End If
            End If
        Next
        allPts.AddRange(fixedPts)
        Dim nbr As New List(Of Pt)
        For Each a In arms
            Dim pb = a.Item2
            Dim xc = ceil(pb)
            For k As Integer = 0 To If(pb.UseFibre, 11, pb.NVars - 1)
                If xc(k) > pb.Lb(k) Then
                    Dim xn = CType(xc.Clone(), Integer())
                    xn(k) -= 1
                    nbr.Add(Eval(pb, a.Item1, "CEIL_NEIGHBOUR_x" & (k + 1) & "-1", xn))
                End If
            Next
        Next
        allPts.AddRange(nbr)
        Dim fibCeil As New List(Of Pt)
        Dim xcf = CType(probFib.Ub.Clone(), Integer())
        For t1 As Integer = 0 To 1
            For d1 As Integer = 0 To 5
                For t2 As Integer = 0 To 1
                    For d2 As Integer = 0 To 5
                        Dim xx = CType(xcf.Clone(), Integer())
                        xx(12) = t1 : xx(13) = d1 : xx(14) = t2 : xx(15) = d2
                        fibCeil.Add(Eval(probFib, "FIBRE_main", "CEIL_FIBRE_combo", xx))
                    Next
                Next
            Next
        Next
        allPts.AddRange(fibCeil)
        Dim randPts As New Dictionary(Of String, List(Of Pt))
        For Each a In arms
            Dim pb = a.Item2
            Dim rng As New Random(seed)
            Dim xs As New List(Of Integer())
            For i As Integer = 0 To nRand - 1
                Dim x(pb.NVars - 1) As Integer
                For k As Integer = 0 To pb.NVars - 1 : x(k) = rng.Next(pb.Lb(k), pb.Ub(k) + 1) : Next
                xs.Add(x)
            Next
            Dim res(nRand - 1) As Pt
            Dim armName = a.Item1
            Parallel.For(0, nRand, New ParallelOptions With {.MaxDegreeOfParallelism = 8}, Sub(i) res(i) = Eval(pb, armName, "RANDOM_" & (i + 1), xs(i)))
            randPts(a.Item1) = res.ToList()
            allPts.AddRange(res)
            Console.WriteLine("[random " & a.Item1 & " bitti] " & DateTime.UtcNow.ToString("s"))
        Next
        Dim probe As New List(Of Pt)
        Dim probeBase As New List(Of Pt)
        probeBase.AddRange(randPts("PLAIN_main").Where(Function(p) p.Feasible).OrderBy(Function(p) p.Cost).Take(20))
        Dim ceilPlain = fixedPts.First(Function(p) p.Arm = "PLAIN_main" AndAlso p.Label = "CEILING")
        If ceilPlain.Feasible Then probeBase.Add(ceilPlain)
        For Each bp In probeBase
            For t1 As Integer = 0 To 1
                For d1 As Integer = 0 To 5
                    For t2 As Integer = 0 To 1
                        For d2 As Integer = 0 To 5
                            Dim xx = New Integer(15) {}
                            Array.Copy(bp.X, xx, 12) : xx(12) = t1 : xx(13) = d1 : xx(14) = t2 : xx(15) = d2
                            probe.Add(Eval(probFib, "FIBRE_probe", "PROBE_base[" & XStr(bp.X) & "]", xx))
                        Next
                    Next
                Next
            Next
        Next
        allPts.AddRange(probe)

        WritePts(Path.Combine(outDir, "feas_fixed_points.csv"), fixedPts.Concat(nbr).Concat(fibCeil))
        For Each a In arms : WritePts(Path.Combine(outDir, "feas_random_" & a.Item1 & ".csv"), randPts(a.Item1)) : Next
        WritePts(Path.Combine(outDir, "feas_fibre_probe.csv"), probe)

        Say("")
        Say("## A. Dort kesin nokta (kisit basina en buyuk normalize g; g <= 0 uygun; T = ceza toplami)")
        For Each p In fixedPts
            Say("### " & p.Arm & " / " & p.Label & ": x=[" & XStr(p.X) & "] maliyet " & p.Cost.ToString("F0", ci) & " TL; T=" & p.T.ToString("F4", ci) & "; uygun=" & p.Feasible & "; baskin=" & p.Gov & "; ruzgar baglayici=" & p.WindBinding & If(p.Err, " HATA", ""))
            If Not p.Err Then
                For i As Integer = 0 To names.Length - 1 : Say("    maxG " & names(i) & " = " & p.MaxG(i).ToString("F4", ci) & If(p.Viol(i) > 0.0, "  <-- IHLAL (ceza " & p.Viol(i).ToString("F4", ci) & ")", "")) : Next
            End If
        Next
        Say("")
        Say("## B. Tavan komsulari (bilgi: tavandan bir adim asagi)")
        For Each p In nbr : Say(p.Arm & " " & p.Label & ": T=" & p.T.ToString("F4", ci) & " uygun=" & p.Feasible & " maliyet " & p.Cost.ToString("F0", ci) & " baskin=" & p.Gov) : Next
        Say("")
        Say("## C. Lifli tavan, 144 (tip, doz) kombinasyonu")
        Dim fcF = fibCeil.Where(Function(p) p.Feasible).ToList()
        Say("uygun kombinasyon sayisi: " & fcF.Count & " / " & fibCeil.Count & "; lif>0 uygun: " & Enumerable.Count(fcF, Function(p) Not p.FibreZero) & "; lif=0 uygun: " & Enumerable.Count(fcF, Function(p) p.FibreZero) & "; en kucuk T: " & fibCeil.Min(Function(p) p.T).ToString("F4", ci) & " (x13..16=" & XStr(fibCeil.OrderBy(Function(p) p.T).First().X.Skip(12).ToArray()) & ")")
        If fcF.Count > 0 Then Say("en ucuz uygun lifli-tavan: " & fcF.OrderBy(Function(p) p.Cost).First().Cost.ToString("F0", ci) & " TL")
        Say("")
        Say("## D. Rastgele ornekleme (n=" & nRand & ", tohum " & seed & ")")
        For Each a In arms
            Dim rp = randPts(a.Item1)
            Dim feas = rp.Where(Function(p) p.Feasible).ToList()
            Say("### " & a.Item1 & ": uygun " & feas.Count & " / " & rp.Count & " (" & (100.0 * feas.Count / rp.Count).ToString("F2", ci) & " %); hata " & Enumerable.Count(rp, Function(p) p.Err))
            If feas.Count > 0 Then
                Dim b = feas.OrderBy(Function(p) p.Cost).First()
                Say("  en ucuz uygun: " & b.Cost.ToString("F0", ci) & " TL x=[" & XStr(b.X) & "]; uygun maliyet medyani " & Q(feas.Select(Function(p) p.Cost).ToList(), 0.5).ToString("F0", ci))
                If a.Item2.UseFibre Then
                    Dim fpos = feas.Where(Function(p) Not p.FibreZero).ToList()
                    Say("  lif>0 uygun: " & fpos.Count & "; lif=0 uygun: " & Enumerable.Count(feas, Function(p) p.FibreZero) & If(fpos.Count > 0, "; en ucuz lif>0 uygun " & fpos.OrderBy(Function(p) p.Cost).First().Cost.ToString("F0", ci) & " TL", ""))
                End If
            End If
            Dim ts = rp.Where(Function(p) Not p.Err).Select(Function(p) p.T).ToList()
            Say("  T dagilimi: min " & Q(ts, 0).ToString("F3", ci) & ", %10 " & Q(ts, 0.1).ToString("F3", ci) & ", medyan " & Q(ts, 0.5).ToString("F3", ci) & ", maks " & Q(ts, 1).ToString("F3", ci))
            Say("  kisit basina: ihlal eden nokta orani | medyan maxG | baskin-kisit sayisi")
            For i As Integer = 0 To names.Length - 1
                Dim idx = i
                Dim vcount = Enumerable.Count(rp, Function(p) Not p.Err AndAlso p.Viol(idx) > 0.0)
                Dim gm = Q(rp.Where(Function(p) Not p.Err).Select(Function(p) p.MaxG(idx)).ToList(), 0.5)
                Say("    " & names(i) & " | " & (100.0 * vcount / rp.Count).ToString("F1", ci) & " % | " & gm.ToString("F3", ci) & " | " & Enumerable.Count(rp, Function(p) p.Gov = names(idx)))
            Next
        Next
        Say("")
        Say("## E. Kisit-kisit gevsetme (rastgele ornekte: kisit k yok sayilirsa uygun nokta sayisi; tavanda: ihlal eden kisitlar)")
        For Each a In arms
            Dim rp = randPts(a.Item1)
            Say("### " & a.Item1 & " rastgele: tek kisit gevsetme")
            For i As Integer = 0 To names.Length - 1
                Dim idx = i
                Dim c = Enumerable.Count(rp, Function(p) FeasibleIgnoring(p, {idx}))
                Say("    gevset: " & names(i) & " -> uygun " & c & " / " & rp.Count)
            Next
            Dim fams = names.Select(Function(n) Family(n)).Distinct().ToList()
            Say("  (aile bazinda)")
            For Each f In fams
                Dim fam = f
                Dim ig = Enumerable.Range(0, names.Length).Where(Function(i) Family(names(i)) = fam).ToList()
                Say("    gevset aile " & f & " -> uygun " & Enumerable.Count(rp, Function(p) FeasibleIgnoring(p, ig)) & " / " & rp.Count)
            Next
            Dim best As New List(Of Tuple(Of Integer, Integer, Integer))
            For i As Integer = 0 To names.Length - 1
                For j As Integer = i + 1 To names.Length - 1
                    Dim ii = i, jj = j
                    best.Add(Tuple.Create(Enumerable.Count(rp, Function(p) FeasibleIgnoring(p, {ii, jj})), i, j))
                Next
            Next
            Say("  en etkili 5 ikili gevsetme:")
            For Each t In best.OrderByDescending(Function(z) z.Item1).Take(5) : Say("    {" & names(t.Item2) & " ; " & names(t.Item3) & "} -> " & t.Item1) : Next
            Dim cp = fixedPts.First(Function(p) p.Arm = a.Item1 AndAlso p.Label = "CEILING")
            Dim viol = Enumerable.Range(0, names.Length).Where(Function(i) cp.Viol(i) > 0.0).ToList()
            Say("  TAVAN ihlal eden kisitlar (" & viol.Count & "): " & String.Join(" | ", viol.Select(Function(i) names(i) & " (g=" & cp.MaxG(i).ToString("F3", ci) & ")")))
            If viol.Count > 0 Then Say("  TAVAN tek kisit gevsetme ile uygun: " & If(viol.Count = 1, names(viol(0)), "yok (birden cok ihlal; kapatilmasi gereken kume = ihlal edenlerin tamami)"))
        Next
        Say("")
        Say("## F. Lif probu (duz kolda uygun bulunan kesitlerde 144 (tip, doz) kombinasyonu)")
        If probeBase.Count = 0 Then
            Say("Duz kolda uygun nokta yok; prob yapilmadi.")
        Else
            Say("taban nokta sayisi: " & probeBase.Count & "; toplam FE " & probe.Count & "; uygun " & Enumerable.Count(probe, Function(p) p.Feasible) & "; lif>0 uygun " & Enumerable.Count(probe, Function(p) p.Feasible AndAlso Not p.FibreZero) & "; lif=0 uygun " & Enumerable.Count(probe, Function(p) p.Feasible AndAlso p.FibreZero))
            Dim better = 0
            For Each bp In probeBase
                Dim key = "PROBE_base[" & XStr(bp.X) & "]"
                Dim grp = probe.Where(Function(p) p.Label = key).ToList()
                Dim fp = grp.Where(Function(p) p.Feasible AndAlso Not p.FibreZero).ToList()
                Say("  taban [" & XStr(bp.X) & "] duz maliyet " & bp.Cost.ToString("F0", ci) & "; lif>0 uygun kombinasyon " & fp.Count & " / " & (grp.Count - Enumerable.Count(grp, Function(p) p.FibreZero)) & If(fp.Count > 0, "; en ucuz lifli " & fp.Min(Function(p) p.Cost).ToString("F0", ci) & " TL (" & (100.0 * (fp.Min(Function(p) p.Cost) / bp.Cost - 1.0)).ToString("F2", ci) & " %)", ""))
                If fp.Count > 0 AndAlso fp.Min(Function(p) p.Cost) < bp.Cost Then better += 1
            Next
            Say("  lifli en ucuz kombinasyonun duz tabandan ucuz oldugu taban sayisi: " & better & " / " & probeBase.Count & " (betimsel; 90 TL/kg; 'lif ekonomik' iddiasi degildir)")
        End If
        Say("")
        Say("## G. Toplam FE: " & allPts.Count & "; FE sure toplami " & allPts.Sum(Function(p) p.Sec).ToString("F0", ci) & " s; ortalama " & (allPts.Sum(Function(p) p.Sec) / allPts.Count).ToString("F4", ci) & " s/FE (8 is parcacigi paralel)")
        Say("# bitis UTC " & DateTime.UtcNow.ToString("s"))
        File.WriteAllText(Path.Combine(outDir, "feas_summary.txt"), sum.ToString(), New UTF8Encoding(False))
        Return 0
    End Function
End Module
