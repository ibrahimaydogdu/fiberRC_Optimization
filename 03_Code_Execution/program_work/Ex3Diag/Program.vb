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

'Ex3 tanı ölçümleri (kod düzeltmesi turu, iç Critic C-1/C-2/C-11, dış hakem D-1/D-6). FEM, ETABS YOK, optimizasyon/kampanya/pilot YOK. Hiçbir sayı makale bulgusu değildir; kural kararı için girdidir.
'Kullanım: Ex3Diag --mode regime --out <dir> [--n 2000] [--seed 20261123] [--dop 6]
'          Ex3Diag --mode fibrescan --out <dir>
'regime: her nokta için 7 değerlendirme: ana (rejim 0, ayrıştırılmış sway), rejim 1 (hepsi brüt), rejim 2 (hepsi çatlamış), swayRule 1 (eski tüm-moment), swayRule 2 (dS kapalı), qclass 1 (hepsi non-sway), qclass 2 (hepsi sway).
Module Program
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture

    Function Arg(args() As String, name As String, def As String) As String
        For i As Integer = 0 To args.Length - 2
            If args(i) = "--" & name Then Return args(i + 1)
        Next
        Return def
    End Function

    Class V
        Public Cost, T, G1, G6, G5, Gmax As Double
        Public Feas, Err, WindBind, WindCol, WindBeam As Boolean
        Public Gov As String = ""
        Public Q, QMax As Double
        Public Sway As Integer
    End Class

    Function Ev(spec As FrameSpec3D, x As Integer(), swayRule As Integer, qclass As Integer, regime As Integer) As V
        Dim v As New V
        Try
            Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
            prob.Opts.SwayRule = swayRule : prob.Opts.QClassOverride = qclass : prob.Opts.Regime = regime
            prob.Opts.ReportDrift = False
            Dim r = prob.Evaluate(x)
            v.Cost = r.Cost.Total : v.T = r.T : v.Feas = (r.T = 0.0) : v.Gov = r.Governing
            v.G1 = r.MaxG.First(Function(t) t.Item1.StartsWith("g1 col")).Item2
            v.G6 = r.MaxG.First(Function(t) t.Item1.StartsWith("g6 col")).Item2
            v.G5 = r.MaxG.First(Function(t) t.Item1.StartsWith("g5")).Item2
            v.Gmax = r.MaxG.Where(Function(t) Not t.Item1.StartsWith("g8")).Max(Function(t) t.Item2)
            v.WindBind = r.WindBinding : v.WindCol = r.WindBindingCol : v.WindBeam = r.WindBindingBeam
            v.QMax = r.QMax : v.Sway = r.SwayCount
        Catch ex As Exception
            v.Err = True
        End Try
        Return v
    End Function

    Function Q(v As List(Of Double), f As Double) As Double
        If v.Count = 0 Then Return Double.NaN
        Dim s = v.OrderBy(Function(a) a).ToList()
        Return s(CInt(Math.Min(s.Count - 1, Math.Floor(f * (s.Count - 1)))))
    End Function

    Function Stat(name As String, v As List(Of Double)) As String
        Return name & ": n=" & v.Count & ", min " & Q(v, 0).ToString("G4", ci) & ", P25 " & Q(v, 0.25).ToString("G4", ci) & ", median " & Q(v, 0.5).ToString("G4", ci) & ", P75 " & Q(v, 0.75).ToString("G4", ci) & ", P95 " & Q(v, 0.95).ToString("G4", ci) & ", max " & Q(v, 1).ToString("G4", ci)
    End Function

    Sub Regime(args() As String)
        Dim outDir As String = Arg(args, "out", "diag_out")
        Dim n As Integer = Integer.Parse(Arg(args, "n", "2000"))
        Dim seed As Integer = Integer.Parse(Arg(args, "seed", "20261123"))
        Dim dop As Integer = Integer.Parse(Arg(args, "dop", "6"))
        Directory.CreateDirectory(outDir)
        Dim spec As New FrameSpec3D
        Dim probRef As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
        Dim pts As New List(Of Tuple(Of String, Integer()))
        pts.Add(Tuple.Create("mid", New Integer() {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1}))
        pts.Add(Tuple.Create("big", New Integer() {6, 4, 5, 4, 3, 3, 3, 3, 3, 3, 0, 1}))
        pts.Add(Tuple.Create("min", New Integer() {0, 2, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0}))
        Dim rnd As New Random(seed)
        For k As Integer = 1 To n
            pts.Add(Tuple.Create("rand" & k, Enumerable.Range(0, 12).Select(Function(i) rnd.Next(probRef.Lb(i), probRef.Ub(i) + 1)).ToArray()))
        Next
        Dim res(pts.Count - 1)() As V
        Dim done As Integer = 0
        Parallel.For(0, pts.Count, New ParallelOptions With {.MaxDegreeOfParallelism = dop}, Sub(k)
                                                                                              Dim x = pts(k).Item2
                                                                                              res(k) = {Ev(spec, x, 0, 0, 0), Ev(spec, x, 0, 0, 1), Ev(spec, x, 0, 0, 2), Ev(spec, x, 1, 0, 0), Ev(spec, x, 2, 0, 0), Ev(spec, x, 0, 1, 0), Ev(spec, x, 0, 2, 0)}
                                                                                              Dim c As Integer = Threading.Interlocked.Increment(done)
                                                                                              If c Mod 200 = 0 Then Console.Error.WriteLine("[" & c & "/" & pts.Count & "] " & DateTime.Now.ToString("HH:mm:ss"))
                                                                                          End Sub)
        Dim vn As String() = {"base(rejim0,ayrisik)", "rejim1(hepsi brut)", "rejim2(hepsi catlamis)", "swayRule1(eski)", "swayRule2(dS kapali)", "qclass1(non-sway)", "qclass2(sway)"}
        Dim sb As New StringBuilder
        sb.AppendLine("point,x," & String.Join(",", vn.Select(Function(nm) nm & "_cost," & nm & "_T," & nm & "_g1," & nm & "_g6," & nm & "_windBind," & nm & "_windCol," & nm & "_QMax,")).TrimEnd(","c))
        For k As Integer = 0 To pts.Count - 1
            sb.AppendLine(pts(k).Item1 & "," & String.Join(" ", pts(k).Item2) & "," & String.Join(",", res(k).Select(Function(v) If(v.Err, "ERR,ERR,ERR,ERR,ERR,ERR,ERR", v.Cost.ToString("R", ci) & "," & v.T.ToString("R", ci) & "," & v.G1.ToString("F6", ci) & "," & v.G6.ToString("F6", ci) & "," & v.WindBind & "," & v.WindCol & "," & v.QMax.ToString("F5", ci)))))
        Next
        File.WriteAllText(Path.Combine(outDir, "regime_points.csv"), sb.ToString(), New UTF8Encoding(False))

        Dim rep As New StringBuilder
        Dim S = Sub(t As String)
                    rep.AppendLine(t) : Console.WriteLine(t)
                End Sub
        S("# Ex3Diag regime/sway/Q olcumu (FEM, ETABS yok, kampanya yok). n_random=" & n & ", seed=" & seed & ", tarih " & DateTime.UtcNow.ToString("s") & "Z")
        S("## Sabit tasarimlar (mid/big/min; tanim kod yorumunda)")
        For k As Integer = 0 To 2
            S("### " & pts(k).Item1 & " x=" & String.Join(" ", pts(k).Item2))
            For j As Integer = 0 To 6
                Dim v = res(k)(j)
                S("- " & vn(j) & ": " & If(v.Err, "HATA", "cost " & v.Cost.ToString("F0", ci) & " TL, T " & v.T.ToString("F4", ci) & ", g1 " & v.G1.ToString("F4", ci) & ", g6 " & v.G6.ToString("F4", ci) & ", g5 " & v.G5.ToString("F4", ci) & ", baskin(g8 haric) " & v.Gov & ", ruzgar-bagl.(kolon) " & v.WindCol & ", (kiris) " & v.WindBeam & ", QMax " & v.QMax.ToString("F4", ci) & ", sway(kat,yon) " & v.Sway))
            Next
        Next
        'rastgele nokta istatistikleri (2000)
        Dim rp = Enumerable.Range(3, pts.Count - 3).Where(Function(k) res(k).All(Function(v) Not v.Err)).ToList()
        S("## Rastgele " & rp.Count & " nokta (gecerli); ana kurala gore")
        S("- uygun (T=0) oran: " & String.Join("; ", Enumerable.Range(0, 7).Select(Function(j) vn(j) & " " & rp.Cnt(Function(k) res(k)(j).Feas) & " (" & (100.0 * rp.Cnt(Function(k) res(k)(j).Feas) / rp.Count).ToString("F2", ci) & " %)")))
        S("- rejim 1 (hepsi brut) ve rejim 2 (hepsi catlamis) uygunlugu, ana rejimde UYGUN olan noktalarda: " & rp.Cnt(Function(k) res(k)(0).Feas AndAlso res(k)(1).Feas) & "/" & rp.Cnt(Function(k) res(k)(0).Feas) & " (r1), " & rp.Cnt(Function(k) res(k)(0).Feas AndAlso res(k)(2).Feas) & "/" & rp.Cnt(Function(k) res(k)(0).Feas) & " (r2)")
        S("- rejim 1 uygun, ana rejimde uygun DEGIL: " & rp.Cnt(Function(k) Not res(k)(0).Feas AndAlso res(k)(1).Feas) & "; rejim 2 uygun, ana uygun degil: " & rp.Cnt(Function(k) Not res(k)(0).Feas AndAlso res(k)(2).Feas))
        Dim both01 = rp.Where(Function(k) res(k)(0).Feas AndAlso res(k)(1).Feas).ToList()
        Dim both02 = rp.Where(Function(k) res(k)(0).Feas AndAlso res(k)(2).Feas).ToList()
        S(Stat("maliyet farki % (rejim1 - ana)/ana, ikisi de uygun", both01.Select(Function(k) 100.0 * (res(k)(1).Cost - res(k)(0).Cost) / res(k)(0).Cost).ToList()))
        S(Stat("maliyet farki % (rejim2 - ana)/ana, ikisi de uygun", both02.Select(Function(k) 100.0 * (res(k)(2).Cost - res(k)(0).Cost) / res(k)(0).Cost).ToList()))
        S(Stat("g1 farki (rejim1 - ana), tum noktalar", rp.Select(Function(k) res(k)(1).G1 - res(k)(0).G1).ToList()))
        S(Stat("g1 farki (rejim2 - ana), tum noktalar", rp.Select(Function(k) res(k)(2).G1 - res(k)(0).G1).ToList()))
        S(Stat("T farki (rejim1 - ana), tum noktalar", rp.Select(Function(k) res(k)(1).T - res(k)(0).T).ToList()))
        S(Stat("T farki (rejim2 - ana), tum noktalar", rp.Select(Function(k) res(k)(2).T - res(k)(0).T).ToList()))
        S("- ruzgar bagliyor (kolon) orani, ana rejim, tum noktalar: " & (100.0 * rp.Cnt(Function(k) res(k)(0).WindCol) / rp.Count).ToString("F1", ci) & " %; uygun noktalarda: " & rp.Cnt(Function(k) res(k)(0).Feas AndAlso res(k)(0).WindCol) & "/" & rp.Cnt(Function(k) res(k)(0).Feas))
        S("- ruzgar bagliyor (kiris): " & (100.0 * rp.Cnt(Function(k) res(k)(0).WindBeam) / rp.Count).ToString("F1", ci) & " % (kiris zarfini ruzgarli kombinasyon belirler)")
        S("## C-1 sway kurali (ana = ayrisik M_ns + dS M_s) ile eski (tum moment x dS) ve dS kapali farki")
        S("- sway sinifli (kat,yon) en az 1 olan nokta orani (ana, sinif Q'ya gore): " & (100.0 * rp.Cnt(Function(k) res(k)(0).Sway > 0) / rp.Count).ToString("F1", ci) & " %")
        Dim sw = rp.Where(Function(k) res(k)(0).Sway > 0).ToList()
        S(Stat("g1 farki (eski - ana), sway sinifli noktalar", sw.Select(Function(k) res(k)(3).G1 - res(k)(0).G1).ToList()))
        S(Stat("g6 farki (eski - ana), sway sinifli noktalar", sw.Select(Function(k) res(k)(3).G6 - res(k)(0).G6).ToList()))
        S(Stat("g1 farki (dS kapali - ana), sway sinifli noktalar", sw.Select(Function(k) res(k)(4).G1 - res(k)(0).G1).ToList()))
        S(Stat("g6 farki (dS kapali - ana), sway sinifli noktalar", sw.Select(Function(k) res(k)(4).G6 - res(k)(0).G6).ToList()))
        S("- uygunluk (T=0) bayragi: eski kuralda uygun, ana kuralda degil: " & rp.Cnt(Function(k) res(k)(3).Feas AndAlso Not res(k)(0).Feas) & "; ana kuralda uygun, eski kuralda degil: " & rp.Cnt(Function(k) res(k)(0).Feas AndAlso Not res(k)(3).Feas) & "; dS kapali uygun ama ana degil: " & rp.Cnt(Function(k) res(k)(4).Feas AndAlso Not res(k)(0).Feas))
        S("## C-2 Q = 0,05 esiginde sinif gecisi sicramasi (qclass1 = hepsi non-sway, qclass2 = hepsi sway; esik bandi QMax in [0,04, 0,06])")
        Dim nearK = rp.Where(Function(k) res(k)(0).QMax >= 0.04 AndAlso res(k)(0).QMax <= 0.06).ToList()
        S("- esik bandindaki nokta sayisi: " & nearK.Count & " / " & rp.Count & "; QMax dagilimi: " & Stat("QMax", rp.Select(Function(k) res(k)(0).QMax).ToList()))
        S(Stat("g1 sicramasi (qclass2 - qclass1), esik bandi", nearK.Select(Function(k) res(k)(6).G1 - res(k)(5).G1).ToList()))
        S(Stat("g6 sicramasi (qclass2 - qclass1), esik bandi", nearK.Select(Function(k) res(k)(6).G6 - res(k)(5).G6).ToList()))
        S(Stat("maliyet sicramasi % (qclass2 - qclass1)/qclass1, esik bandi (rho turetimi)", nearK.Select(Function(k) 100.0 * (res(k)(6).Cost - res(k)(5).Cost) / res(k)(5).Cost).ToList()))
        S("- sinif gecisinde uygunluk bayragi degisen nokta (esik bandi): " & nearK.Cnt(Function(k) res(k)(5).Feas <> res(k)(6).Feas))
        File.WriteAllText(Path.Combine(outDir, "regime_summary.md"), rep.ToString(), New UTF8Encoding(False))
    End Sub

    Sub FibreScan(args() As String)
        Dim outDir As String = Arg(args, "out", "diag_out")
        Directory.CreateDirectory(outDir)
        Dim spec As New FrameSpec3D
        Dim probF As New Ex3Problem(spec, New RcCore.PriceSet(), True, ShearModels.ByName("delta", True))
        Dim designs As New List(Of Tuple(Of String, Integer()))
        designs.Add(Tuple.Create("mid", New Integer() {2, 2, 2, 2, 1, 1, 1, 1, 1, 1}))
        designs.Add(Tuple.Create("big", New Integer() {6, 4, 5, 4, 3, 3, 3, 3, 3, 3}))
        designs.Add(Tuple.Create("midplus", New Integer() {3, 2, 3, 2, 2, 2, 2, 2, 2, 2}))
        Dim sb As New StringBuilder
        Dim rep As New StringBuilder
        Dim S = Sub(t As String)
                    rep.AppendLine(t) : Console.WriteLine(t)
                End Sub
        S("# Ex3Diag lif doz taramasi (D-6): sabit boyutlu tasarim (kolon fc' idx 1 = 30), iki kirisa AYNI (tip, doz); lif fiyati 90 TL/kg; FEM, ETABS yok; sonuc DEGIL, ON TARAMA; tarih " & DateTime.UtcNow.ToString("s") & "Z")
        sb.AppendLine("design,beamFc,type,dose_idx,dose_kgm3,cost_total,cost_fibre,cost_without_fibre,rebar_kg,T,feasible,stirrupS_BG1,stirrupS_BG2,VcfRatio_BG1,governing")
        For Each d In designs
            For Each fcIdx In {0, 1}
                Dim baseCost As Double = Double.NaN, baseNoFib As Double = Double.NaN
                Dim lines As New List(Of String)
                Dim combos As New List(Of Tuple(Of Integer, Integer))
                combos.Add(Tuple.Create(0, 0))
                For t As Integer = 0 To 1 : For dz As Integer = 1 To 5 : combos.Add(Tuple.Create(t, dz)) : Next : Next
                For Each cmb In combos
                    Dim x = d.Item2.Concat({fcIdx, 1, cmb.Item1, cmb.Item2, cmb.Item1, cmb.Item2}).ToArray()
                    Dim r = probF.Evaluate(x)
                    Dim bd = probF.Decode(x)
                    Dim dose As Double = If(cmb.Item2 = 0, 0.0, If(bd.Beams("BG1").Fibre IsNot Nothing, bd.Beams("BG1").Fibre.DoseKgM3, 0.0))
                    If cmb.Item2 = 0 Then baseCost = r.Cost.Total : baseNoFib = r.Cost.Total - r.Cost.Fibre
                    Dim tn As String = If(cmb.Item2 = 0, "none", Ex3Problem.FibreTypes(cmb.Item1))
                    sb.AppendLine(d.Item1 & "," & probF.BeamFcSet(fcIdx).ToString("0", ci) & "," & tn & "," & cmb.Item2 & "," & dose.ToString("F1", ci) & "," & r.Cost.Total.ToString("F2", ci) & "," & r.Cost.Fibre.ToString("F2", ci) & "," & (r.Cost.Total - r.Cost.Fibre).ToString("F2", ci) & "," & r.SteelKg.ToString("F1", ci) & "," & r.T.ToString("F5", ci) & "," & (r.T = 0.0) & "," & r.BeamShr("BG1").S.ToString("F1", ci) & "," & r.BeamShr("BG2").S.ToString("F1", ci) & "," & r.BeamShr("BG1").RatioVcf.ToString("F3", ci) & "," & r.Governing.Replace(","c, ";"c))
                    lines.Add("  " & tn & " idx" & cmb.Item2 & " (" & dose.ToString("F0", ci) & " kg/m3): toplam " & r.Cost.Total.ToString("F0", ci) & " TL (lifsiz-ref'e gore " & (100.0 * (r.Cost.Total - baseCost) / baseCost).ToString("+0.00;-0.00", ci) & " %), lifsiz kalemler " & (r.Cost.Total - r.Cost.Fibre).ToString("F0", ci) & " TL (" & (100.0 * ((r.Cost.Total - r.Cost.Fibre) - baseNoFib) / baseNoFib).ToString("+0.00;-0.00", ci) & " %), etriye aralik BG1 " & r.BeamShr("BG1").S.ToString("F0", ci) & " mm, T " & r.T.ToString("F4", ci) & ", Vcf/Vc " & r.BeamShr("BG1").RatioVcf.ToString("F2", ci))
                Next
                S("### tasarim " & d.Item1 & ", kiris fc' " & probF.BeamFcSet(fcIdx).ToString("0", ci))
                For Each l In lines : S(l) : Next
            Next
        Next
        File.WriteAllText(Path.Combine(outDir, "fibre_dose_scan.csv"), sb.ToString(), New UTF8Encoding(False))
        File.WriteAllText(Path.Combine(outDir, "fibre_dose_scan.md"), rep.ToString(), New UTF8Encoding(False))
    End Sub

    Function Main(args() As String) As Integer
        Optimizers.OneDimMove = False
        Select Case Arg(args, "mode", "regime")
            Case "regime" : Regime(args)
            Case "fibrescan" : FibreScan(args)
            Case Else : Console.WriteLine("mode: regime | fibrescan")
        End Select
        Return 0
    End Function
End Module

Module Ext
    <System.Runtime.CompilerServices.Extension>
    Function Cnt(Of T)(src As IEnumerable(Of T), pred As Func(Of T, Boolean)) As Integer
        Dim n As Integer = 0
        For Each x In src
            If pred(x) Then n += 1
        Next
        Return n
    End Function
End Module
