Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports FemCore
Imports FemRcModel
Imports RcCore
Imports Ex2Model
Imports Ex3Model

'V2d PCR-Ö3-T1 burulma tasarimi testleri (2026-11-23). Bagimsiz referans: ELLE hesap (ACI 318M-14 22.7.4.1, 22.7.5.1, 22.7.6.1, 9.6.4.2, 9.6.4.3, 22.7.7.1); ETABS-DOGRUDAN deger (V2c): mid BG2 300x350 fc30 ->
'ETABS TLngRebar = 459 mm2 (G10), ETABS tablosu 1 mm2 duyarlik; esik phi Tth = 2,892 kN.m, phi Tcr = 11,50 kN.m (V2c iki hakem, kendi aritmetikleri). Hicbiri makale bulgusu degildir; ETABS kullanilmaz.
Module TTests
    Sub Run()
        Dim fc As Double = 30.0, b As Double = 300.0, h As Double = 350.0
        Dim sq As Double = Math.Sqrt(fc)
        Dim acp As Double = b * h, pcp As Double = 2.0 * (b + h)
        Dim tth As Double = 0.75 * 0.083 * sq * acp * acp / pcp
        Dim t0 = BeamTorsion.Design(b, h, fc, 1000.0)
        Program.Near("T1a esik phi Tth (elle) = 2,892 kN.m", t0.PhiTth / 1.0E6, 2.8915, 2.0E-3)
        Program.Near("T1a phi Tcr (elle) = 11,50 kN.m", t0.PhiTcr / 1.0E6, 11.4985, 2.0E-3)
        Program.Check("T1a esik altinda Tu: Required = False, Al = 0, At/s = 0", Not t0.Required AndAlso t0.Al = 0.0 AndAlso t0.AtPerS = 0.0)
        Dim t1 = BeamTorsion.Design(b, h, fc, 3.043E6)
        Program.Check("T1b Tu = 3,043 kN.m (> esik): Required", t1.Required)
        Program.Near("T1b Aoh = (300-90)(350-90) = 54 600 mm2", t1.Aoh, 54600.0, 1.0E-12)
        Program.Near("T1b ph = 2(210+260) = 940 mm", t1.Ph, 940.0, 1.0E-12)
        Program.Near("T1b At/s talep = Tu/(0,75 x 2 x 0,85 Aoh x 420)", t1.AtPerSReq, 3.043E6 / (0.75 * 2.0 * 0.85 * 54600.0 * 420.0), 1.0E-12)
        Program.Check("T1b At/s talep ~ 0,10 mm2/mm (hakem hesabi)", Math.Abs(t1.AtPerSReq - 0.104) < 0.01, t1.AtPerSReq.ToString("F4"))
        Program.Check("T1b Al talep ~ 100 mm2 (hakem hesabi)", Math.Abs(t1.AlReq - 98.0) < 8.0, t1.AlReq.ToString("F1"))
        Program.Near("T1b At/s tasarim = max(talep, 0,175 bw/fyt = 0,125)", t1.AtPerS, 0.125, 1.0E-12)
        Program.Near("T1b Al,min = 0,42 sqrt(fc) Acp/fy - 0,125 ph = 457,5 (elle)", t1.AlMin, 0.42 * sq * acp / 420.0 - 0.125 * 940.0, 1.0E-12)
        Program.Check("T1b Al = Al,min = 457,5 mm2; ETABS TLngRebar 459 mm2 ile fark <= %0,5", t1.Al = t1.AlMin AndAlso Math.Abs(t1.Al / 459.0 - 1.0) <= 0.005, t1.Al.ToString("F2") & " vs 459 (ETABS-DOGRUDAN, V2c)")
        Program.Near("T1b smax burulma = min(ph/8, 300) = 117,5", t1.SMaxTorsion, 117.5, 1.0E-12)
        'buyuk Tu: talep Al/At'yi belirler; Al = At/s ph (fyt/fy)
        Dim t2 = BeamTorsion.Design(b, h, fc, 10.0E6)
        Program.Near("T1c Tu = 10 kN.m: At/s = Tu/(phi 2 Ao fyt)", t2.AtPerS, 10.0E6 / (0.75 * 2.0 * 0.85 * 54600.0 * 420.0), 1.0E-12)
        Program.Near("T1c Tu = 10 kN.m: Al = At/s ph (cot 45 = 1; fyt = fy)", t2.Al, t2.AtPerS * 940.0, 1.0E-12)
        Program.Check("T1c talep > min: Al = Al,req", t2.Al = t2.AlReq AndAlso t2.AlReq > t2.AlMin)
        'esik tam uzerinde/altinda basamak
        Dim tb = BeamTorsion.Design(b, h, fc, tth * 1.0001), ta = BeamTorsion.Design(b, h, fc, tth * 0.9999)
        Program.Check("T1d basamak: esigin %0,01 altinda Al = 0; ustunde Al > 400 mm2", ta.Al = 0.0 AndAlso tb.Al > 400.0, "alt " & ta.Al.ToString("F1") & " ust " & tb.Al.ToString("F1"))
        'birlesik kesit siniri 22.7.7.1 (elle)
        Dim vu As Double = 60000.0, d As Double = 290.0, vc As Double = AciBeam.Vc(b, d, fc)
        Dim lhs As Double = Math.Sqrt((vu / (b * d)) ^ 2 + (3.043E6 * t1.Ph / (1.7 * t1.Aoh * t1.Aoh)) ^ 2), rhs As Double = 0.75 * (vc / (b * d) + 0.66 * sq)
        Program.Near("T1e birlesik kesit siniri g = lhs/rhs - 1 (elle)", BeamTorsion.CombinedG(t1, vu, vc, b, d, fc), lhs / rhs - 1.0, 1.0E-12)
        Program.Near("T1e burulma gerekmiyorsa g = -1", BeamTorsion.CombinedG(t0, vu, vc, b, d, fc), -1.0, 0.0)
        'program: mid (BG2 300x350 esik ustu), big (esik alti)
        Dim spec As New FrameSpec3D
        Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
        Dim rm As Ex3Result = prob.Evaluate(New Integer() {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1})
        Dim bg2 = rm.BeamRes("BG2"), bg1 = rm.BeamRes("BG1")
        Program.Check("T1f mid BG2: burulma gerekli (Tu >= phi Tth), Al ~ 457 mm2 (min)", bg2.Torsion.Required AndAlso Math.Abs(bg2.Torsion.Al / 457.5 - 1.0) < 0.01, "Tu " & (bg2.Torsion.Tu / 1.0E6).ToString("F3") & " phiTth " & (bg2.Torsion.PhiTth / 1.0E6).ToString("F3") & " Al " & bg2.Torsion.Al.ToString("F1"))
        Program.Check("T1f mid BG2: AlHalf = Al/2 her yuze", Math.Abs(bg2.AlHalf - 0.5 * bg2.Torsion.Al) < 1.0E-9)
        Program.Check("T1f mid BG1 (300x400): burulma gerekmiyor (V2c: yalniz E25/26/29/30 BG2 asiyor)", Not bg1.Torsion.Required AndAlso bg1.AlHalf = 0.0, "Tu " & (bg1.Torsion.Tu / 1.0E6).ToString("F3") & " phiTth " & (bg1.Torsion.PhiTth / 1.0E6).ToString("F3"))
        Dim asTopFlex As Double = 0.0, asTopOnly As Double = 0.0, dTmp As Double = 0.0, convTmp As Boolean = True
        Dim layTmp As BeamLayout = Nothing
        BeamDesign3D.DesignFace(bg2.MuTop, bg2.NtMax, bg2.B, bg2.H, bg2.Fc, Nothing, dTmp, asTopOnly, layTmp, convTmp)
        Program.Check("T1g mid BG2 ust As = (lifli-olmayan flexure As + Al/2), Al/2 yuzde artis", bg2.AsTop >= asTopOnly + bg2.AlHalf - 1.0E-9, "As " & bg2.AsTop.ToString("F1") & " >= " & (asTopOnly + bg2.AlHalf).ToString("F1"))
        Dim sh = rm.BeamShr("BG2")
        Program.Check("T1h mid BG2 etriye: AvPerS >= 2 At/s(talep) ve >= min (9.6.4.2)", sh.AvPerS >= 2.0 * bg2.Torsion.AtPerSReq - 1.0E-12 AndAlso sh.AvPerS >= AciBeam.AvMinPerS(bg2.B, bg2.Fc, 420.0) - 1.0E-12, sh.AvPerS.ToString("F4"))
        Program.Check("T1h mid BG2 etriye araligi <= ph/8", sh.S <= bg2.Torsion.SMaxTorsion + 1.0E-9, sh.S.ToString("F1") & " <= " & bg2.Torsion.SMaxTorsion.ToString("F1"))
        Dim rb As Ex3Result = prob.Evaluate(New Integer() {6, 4, 5, 4, 3, 3, 3, 3, 3, 3, 0, 1})
        Program.Check("T1i big: iki grupta da burulma gerekmiyor (V2c: Tmax 3,147 < esik)", rb.BeamRes.Values.All(Function(x) Not x.Torsion.Required AndAlso x.AlHalf = 0.0), String.Join(" ", rb.BeamRes.Select(Function(kv) kv.Key & ":" & (kv.Value.Torsion.Tu / 1.0E6).ToString("F3") & "/" & (kv.Value.Torsion.PhiTth / 1.0E6).ToString("F3"))))
        'zarf: G ve W oturumlari
        Dim a = rm.Analysis
        Dim okEnv As Boolean = True
        For ei As Integer = 0 To a.GrossFrame.Model.Elements.Count - 1
            If a.GrossFrame.IsColumn(ei) Then Continue For
            Dim all As Double = BeamTorsion.ElementEnvelope(a, ei)
            Dim gW As Double = Math.Max(BeamTorsion.ElementEnvelopeSession(a, ei, True), BeamTorsion.ElementEnvelopeSession(a, ei, False))
            If Math.Abs(all - gW) > 1.0E-9 Then okEnv = False
        Next
        Program.Check("T1j burulma zarfi = max(G oturumu, W oturumu) (24 kiris)", okEnv)
        Program.Check("T1j W oturumu kombinasyonu var (rüzgârlı, çatlamış)", a.Combos.Any(Function(c) Not c.Gross))
    End Sub
End Module
