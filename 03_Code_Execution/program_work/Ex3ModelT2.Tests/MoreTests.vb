Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports FemCore
Imports FemRcModel
Imports RcCore
Imports Ex2Model
Imports Ex3Model

'Ex3 ek birim testleri (kod düzeltmesi turu 2026-11-22; iç Critic C-3, dış hakem D-4). Her test BAĞIMSIZ referansla (elle türetme / sabit sayı / ayrı hesap) karşılaştırır,
'modelin kendi çıktısıyla değil. Amaç mutasyon yakalama: Denk. 1/2 katsayıları, Q/dS, sway dalı, kiriş çekme işareti, g10 iki sıra d, maliyet miktarları, sehim birleşimi, SHA, Parallel.
'Hiçbiri makale bulgusu değildir; ETABS kullanılmaz.
Module MoreTests
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture

    Private Function MidDefs() As Dictionary(Of String, RcSectionDef)
        Return Program.MidDefs()
    End Function

    Private Function SumColAxial(a As Analysis3D, ci_ As Integer, story As Integer) As Double
        Dim t As Double = 0.0, fmc = a.FrameOf(a.Combos(ci_))
        For ei As Integer = 0 To fmc.Model.Elements.Count - 1
            If fmc.IsColumn(ei) AndAlso fmc.Model.Elements(ei).Story = story Then t += a.Face(ci_)(ei)(0)
        Next
        Return t
    End Function

    Public Sub Run()
        Dim spec As New FrameSpec3D
        Dim prices As New PriceSet
        Dim shear = ShearModels.ByName("delta", False)
        Dim prob As New Ex3Problem(spec, prices, False, shear)
        Dim probF As New Ex3Problem(spec, prices, True, ShearModels.ByName("delta", True))
        Dim x0 As Integer() = {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1}

        '=== T14: Denk. 1-4 katsayıları (sabit sayılar; N&C, spec §5.2). Mutasyon: 1,6L -> 1,4L, 1,2D -> 1,4D, 0,8W -> 1,0W, 0,5L -> 1,0L
        Dim an = Analysis3D.Analyze(spec, MidDefs())
        Dim okG As Boolean = True, okW As Boolean = True, dtl As String = ""
        For Each c In an.Combos.Where(Function(k) Not k.HasWind)
            For Each t In c.Terms
                Dim exp As Double
                If t.Key = "SW" OrElse t.Key = "G1" OrElse t.Key = "G2" Then
                    exp = 1.2
                ElseIf t.Key.EndsWith("_1") Then
                    exp = 1.6 * 4.0
                ElseIf t.Key.EndsWith("_2") Then
                    exp = 1.6 * 0.8
                Else
                    exp = Double.NaN
                End If
                If Double.IsNaN(exp) OrElse Math.Abs(t.Value - exp) > 1.0E-12 Then okG = False : dtl &= c.Name & ":" & t.Key & "=" & t.Value & "; "
            Next
            If Math.Abs(c.DFactor - 1.2) > 1.0E-12 Then okG = False
        Next
        Near("T14 Denk. 1: 24 -> 23 rüzgârsız kombinasyon sayısı (tekrarsız)", an.Combos.Where(Function(k) Not k.HasWind).Count(), 23.0, 1.0E-12)
        Check("T14 Denk. 1: 1,2D + 1,6L, canlı yük kat 1 = 4,0 x 1,6 = 6,4; çatı 0,8 x 1,6 = 1,28 (tüm terimler)", okG, dtl)
        For Each c In an.Combos.Where(Function(k) k.HasWind)
            Dim wn As String = If(c.WindDir = 1, "WX", "WY")
            Dim nq As Integer = c.Terms.Keys.Where(Function(k) k.StartsWith("QP")).Count()
            If c.Name.StartsWith("U2") Then
                okW = okW AndAlso Math.Abs(c.Terms("SW") - 1.2) < 1.0E-12 AndAlso Math.Abs(c.Terms("G1") - 1.2) < 1.0E-12 AndAlso Math.Abs(c.Terms("G2") - 1.2) < 1.0E-12 AndAlso Math.Abs(c.Terms(wn) - 0.8) < 1.0E-12 AndAlso nq = 0 AndAlso c.Terms.Count = 4
            ElseIf c.Name.StartsWith("U3") Then
                okW = okW AndAlso Math.Abs(c.Terms("SW") - 1.2) < 1.0E-12 AndAlso Math.Abs(c.Terms(wn) - 1.4) < 1.0E-12 AndAlso nq = 8 AndAlso c.Terms.Where(Function(k) k.Key.StartsWith("QP")).All(Function(k) Math.Abs(k.Value - If(k.Key.EndsWith("_1"), 2.0, 0.4)) < 1.0E-12)
            ElseIf c.Name.StartsWith("U4") Then
                okW = okW AndAlso Math.Abs(c.Terms("SW") - 0.9) < 1.0E-12 AndAlso Math.Abs(c.Terms("G2") - 0.9) < 1.0E-12 AndAlso Math.Abs(c.Terms(wn) - 1.4) < 1.0E-12 AndAlso nq = 0 AndAlso c.Terms.Count = 4
            Else
                okW = False
            End If
        Next
        Check("T14 Denk. 2 (1,2D + 0,8W), 3 (1,2D + 1,4W + 0,5L), 4 (0,9D + 1,4W): tüm terim katsayıları ve terim sayıları", okW AndAlso an.Combos.Where(Function(k) k.HasWind).Count() = 6)

        '=== T15: M_s ayrışması verisi: SwayPart = rüzgâr teriminin çatlamış model uç kuvvetleri x faktör; rüzgârsız kombinasyonda sıfır
        Dim okSw As Boolean = True
        For ci_ As Integer = 0 To an.Combos.Count - 1
            Dim c = an.Combos(ci_)
            For ei As Integer = 0 To 11
                For k As Integer = 0 To 11
                    Dim expv As Double = 0.0
                    If c.HasWind Then
                        Dim wn As String = If(c.WindDir = 1, "WX", "WY")
                        expv = c.Terms(wn) * an.RC.FaceForce(an.CrackFrame.Model.PatternIndex(wn))(ei)(k)
                    End If
                    If Math.Abs(an.SwayPart(ci_)(ei)(k) - expv) > 1.0E-9 * Math.Max(1.0, Math.Abs(expv)) Then okSw = False
                Next
            Next
        Next
        Check("T15 SwayPart (M_s) = faktör x rüzgâr deseni uç kuvveti (çatlamış model); rüzgârsız kombinasyonda 0", okSw)

        '=== T16: Q ve dS, tek kat 1 x 1 açıklık, çok rijit kiriş (400 x 2500), kolon 200 x 200: elle ΣPu ve Q
        Dim sp1 As New FrameSpec3D With {.NxBays = 1, .NyBays = 1, .NStory = 1}
        Dim d1 As New Dictionary(Of String, RcSectionDef)
        d1("C3") = New RcSectionDef With {.B = 200, .H = 200, .Fc = 30}
        d1("BG1") = New RcSectionDef With {.B = 400, .H = 2500, .Fc = 30}
        d1("BG2") = New RcSectionDef With {.B = 400, .H = 2500, .Fc = 30}
        Dim a1 = Analysis3D.Analyze(sp1, d1)
        Dim st1 = Stability3D.Assess(a1)
        'ΣPu elle: 1,2 (Dead levha + öz ağırlık) + 1,6 L; çatı 5,43 / 0,8 kN/m2, panel 6 x 5 = 30 m2; SW = 25 (4 kolon 0,04 x 3,5 + 2 x 6 x 1,0 + 2 x 5 x 1,0)
        Dim sw1 As Double = 25.0 * (4.0 * 0.2 * 0.2 * 3.5 + 2.0 * 6.0 * 0.4 * 2.5 + 2.0 * 5.0 * 0.4 * 2.5)
        Dim sumPuHand As Double = 1.2 * (5.43 * 30.0 + sw1) + 1.6 * (0.8 * 30.0)
        Near("T16 ΣPu = 1,2 (5,43 x 30 + SW) + 1,6 (0,8 x 30) (kolon tabanı düşey tepki toplamı, elle)", st1.SumPu(1), sumPuHand, 1.0E-9)
        'Δo elle: rijit kiriş, 4 kolon, sabit uç: k = 1 / (h^3 / (12 E 0,7 I) + h / (G As2)), G = E / 2,4, As2 = 5/6 A (FEM kesit tanımı)
        Dim E1 As Double = 4700.0 * Math.Sqrt(30.0) * 1000.0
        Dim Ic As Double = 0.7 * 0.2 ^ 4 / 12.0
        Dim flex As Double = 3.5 ^ 3 / (12.0 * E1 * Ic) + 3.5 / ((E1 / 2.4) * (5.0 / 6.0 * 0.04))
        Dim dHand As Double = flex / 4.0
        Dim qHand As Double = sumPuHand * dHand / (1.0 * 3.5)
        Near("T16 Qx(1) = ΣPu Δo / (Vus lc) elle (rijit kiriş; %3: kiriş esnekliği)", st1.QX(1), qHand, 0.03)
        Near("T16 Qy(1) = ΣPu Δo / (Vus lc) elle (kare kolon -> Qy = Qx)", st1.QY(1), qHand, 0.03)
        Check("T16 sway sınıfı (Q > 0,05) ve dS = 1/(1 - Q)", Not st1.NonSwayX(1) AndAlso Math.Abs(st1.DeltaSX(1) - 1.0 / (1.0 - st1.QX(1))) < 1.0E-12 AndAlso st1.SwayCount = 2, "Qx " & st1.QX(1).ToString("F4", ci) & " dS " & st1.DeltaSX(1).ToString("F4", ci))
        Dim stNS = Stability3D.Assess(a1, Nothing, 1)
        Check("T16 qclass=1 tüm non-sway, dS = 1", stNS.NonSwayX(1) AndAlso stNS.DeltaSX(1) = 1.0)

        '=== T17: sway dalı. SwayMoment(M_ns + dS M_s) bilinen cevapla (işaret karşıtı dahil) ve CheckGroup üzerinden ayrışma davranışı
        Near("T17 SwayMoment: M_ns = 10, M_s = 4, dS = 1,2 -> 10 + 4,8 = 14,8", ColumnCheck3D.SwayMoment(14.0, 4.0, 1.2), 14.8, 1.0E-12)
        Near("T17 SwayMoment işaret karşıtı: M_ns = 10, M_s = -10 (toplam 0), dS = 1,1 -> |10 - 11| = 1 (eski kural 0 verirdi)", ColumnCheck3D.SwayMoment(0.0, -10.0, 1.1), 1.0, 1.0E-12)
        Near("T17 SwayMoment: M_s = 0 -> dS uygulanmaz (dS sonsuz olsa da): |M_ns|", ColumnCheck3D.SwayMoment(-7.0, 0.0, Double.PositiveInfinity), 7.0, 1.0E-12)
        Dim ss As New StoreyStability3D
        Dim nst As Integer = spec.NStory
        ReDim ss.QX(nst) : ReDim ss.QY(nst) : ReDim ss.NonSwayX(nst) : ReDim ss.NonSwayY(nst) : ReDim ss.DeltaSX(nst) : ReDim ss.DeltaSY(nst) : ReDim ss.SumPu(nst)
        For k As Integer = 0 To nst
            ss.NonSwayX(k) = False : ss.NonSwayY(k) = False : ss.DeltaSX(k) = 1.25 : ss.DeltaSY(k) = 1.25 : ss.QX(k) = 0.2 : ss.QY(k) = 0.2
        Next
        Dim rNew = ColumnCheck3D.CheckGroup(an, "C1", 350, 350, 30, 0.02, 20, False, ss, 0)
        Dim rOff = ColumnCheck3D.CheckGroup(an, "C1", 350, 350, 30, 0.02, 20, False, ss, 2)
        Dim rOld = ColumnCheck3D.CheckGroup(an, "C1", 350, 350, 30, 0.02, 20, False, ss, 1)
        Check("T17 ayrıştırma: rüzgârsız (gravite) D/C dS'den ETKİLENMEZ (yeni = dS kapalı), eski kural gravite D/C'yi büyütür", Math.Abs(rNew.DcrMaxG - rOff.DcrMaxG) < 1.0E-12 AndAlso rOld.DcrMaxG > rOff.DcrMaxG * 1.0001, "yeni " & rNew.DcrMaxG.ToString("F4", ci) & ", dS kapalı " & rOff.DcrMaxG.ToString("F4", ci) & ", eski " & rOld.DcrMaxG.ToString("F4", ci))
        Check("T17 rüzgârlı D/C: yeni > dS kapalı (M_s büyütülür); eski >= yeni (tüm moment x dS)", rNew.DcrMaxW > rOff.DcrMaxW * 1.0001 AndAlso rOld.DcrMaxW >= rNew.DcrMaxW * (1.0 - 1.0E-9), "yeni " & rNew.DcrMaxW.ToString("F4", ci) & ", dS kapalı " & rOff.DcrMaxW.ToString("F4", ci) & ", eski " & rOld.DcrMaxW.ToString("F4", ci))
        Near("T17 DeltaSMax kaydı = 1,25", rNew.DeltaSMax, 1.25, 1.0E-12)

        '=== T18: kiriş çekme işareti ve GroupTension. (a) FEM istasyon eksenel kuvveti çekmede +; (b) GroupTension yalnız çekmenin en büyüğü (N), basınç yok sayılır
        Dim bar As New FemModel
        Dim sbar = RcFrameBuilder.MakeSection("B", 300.0, 500.0, 30.0, 25.0)
        For k As Integer = 0 To 1
            Dim n As New FemNode With {.Name = "N" & k, .X = k * 4.0, .Y = 0.0, .Z = 0.0}
            If k = 0 Then
                For r As Integer = 0 To 5 : n.Restraint(r) = True : Next
            End If
            bar.Nodes.Add(n)
        Next
        bar.Sections.Add(sbar)
        Dim eb As New FemElement With {.Name = "E0", .NI = 0, .NJ = 1, .Section = sbar, .Group = "B", .Story = 1, .Length = 4.0}
        eb.Axes(0, 0) = 1.0 : eb.Axes(1, 2) = 1.0 : eb.Axes(2, 1) = -1.0
        bar.Elements.Add(eb)
        Dim pb As New FemPattern With {.Name = "P", .SelfWeightMultiplier = 0.0}
        Dim nl As New FemNodalLoad With {.Node = 1}
        nl.F(0) = 100.0
        pb.NodalLoads.Add(nl)
        bar.Patterns.Add(pb)
        Dim fsb = New FemStatic(bar)
        Dim rb = fsb.Solve()
        Dim stb = fsb.StationForces(rb, 0, 0, fsb.StationLocations(0))
        Check("T18a FEM istasyon eksenel kuvveti: +X çekme yükü -> +100 kN (çekme +) tüm istasyonlarda", stb.All(Function(s) Math.Abs(s(0) - 100.0) < 1.0E-6), String.Join(";", stb.Select(Function(s) s(0).ToString("F3", ci))))
        Dim fmM = Program.Frame()
        Dim mock As New Analysis3D With {.Spec = spec, .GrossFrame = fmM}
        mock.Combos.Add(New Combo3D With {.Name = "mock", .Gross = True})
        Dim stM(fmM.Model.Elements.Count - 1)()() As Double
        Dim bg1 As New List(Of Integer)
        For ei As Integer = 0 To fmM.Model.Elements.Count - 1
            If fmM.IsColumn(ei) Then Continue For
            stM(ei) = New Double(2)() {}
            For j As Integer = 0 To 2 : stM(ei)(j) = New Double(5) {} : Next
            If fmM.Model.Elements(ei).Group = "BG1" Then bg1.Add(ei)
        Next
        stM(bg1(0))(1)(0) = 123.4 : stM(bg1(1))(0)(0) = -80.0 : stM(bg1(2))(2)(0) = 55.0
        mock.Station.Add(stM)
        Near("T18b GroupTension: en büyük çekme 123,4 kN -> 123 400 N (birim kN -> N, basınç -80 yok sayılır)", BeamDesign3D.GroupTension(mock, "BG1"), 123400.0, 1.0E-12)
        stM(bg1(0))(1)(0) = -5.0 : stM(bg1(2))(2)(0) = -1.0
        Near("T18b GroupTension: yalnız basınç -> 0 (çekme yok)", BeamDesign3D.GroupTension(mock, "BG1"), 0.0, 1.0E-12)

        '=== T19: g10 iki sıra. (a) BarFit elle: b = 200, As = 1500 -> Ø20 n = 5 > 4 sığmaz; Ø22 n = 4, 2 sıra (sıra başı 2), kayma (4-2)/4 x (22+25) = 23,5 mm
        Dim bf = BarFit.Fit(200.0, 1500.0)
        Check("T19a b = 200, As = 1500: 2 sıra, 4Ø22, ağırlık merkezi kayması 23,5 mm (elle)", bf.Fits AndAlso bf.Rows = 2 AndAlso bf.NBars = 4 AndAlso bf.Db = 22.0 AndAlso Math.Abs(bf.Shift - 23.5) < 1.0E-9, bf.NBars & "Ø" & bf.Db & " rows " & bf.Rows & " shift " & bf.Shift.ToString("F3", ci))
        'ACI 25.2: Ø22 net aralık min(25, 22, 26,67) = 26,67; kullanılabilir b - 100 = 100 mm; (100 + 26,67)/(22 + 26,67) = 2,60 -> 2 çubuk/sıra (elle)
        Check("T19a RowMax(200, 22) = 2; RowMax(200, 12) = 3 (net aralık 4/3 dagg = 26,67)", BarFit.RowMax(200.0, 22.0) = 2 AndAlso BarFit.RowMax(200.0, 12.0) = 3)
        '(b) DesignFace uçtan uca: d = h - 60 - kayma ve As bağımsız kapalı form: As = 0,85 fc' b d / fy (1 - sqrt(1 - 2 Mu / (0,9 x 0,85 fc' b d^2)))
        Dim bB As Double = 200.0, hB As Double = 500.0, fcB As Double = 30.0, mu As Double = 200.0E6
        Dim dFin As Double, asFin As Double, lay As BeamLayout = Nothing, conv As Boolean
        BeamDesign3D.DesignFace(mu, 0.0, bB, hB, fcB, Nothing, dFin, asFin, lay, conv)
        Check("T19b DesignFace yakınsadı, iki sıra, d = h - 60 - kayma (= 416,5)", conv AndAlso lay.Rows = 2 AndAlso Math.Abs(dFin - (hB - 60.0 - lay.Shift)) < 1.0E-9 AndAlso Math.Abs(dFin - 416.5) < 1.0E-9, "d " & dFin.ToString("F3", ci) & " rows " & lay.Rows)
        Dim disc As Double = 1.0 - 2.0 * mu / (0.9 * 0.85 * fcB * bB * dFin * dFin)
        Dim asHand As Double = 0.85 * fcB * bB * dFin / 420.0 * (1.0 - Math.Sqrt(disc))
        Near("T19b As = bağımsız kapalı form (φ = 0,9, d = 416,5; ε_t >= 0,005 elle: c/d = 0,355)", asFin, asHand, 5.0E-4)
        Dim cByD As Double = (asHand * 420.0 / (0.85 * fcB * bB) / 0.8357) / dFin
        Check("T19b ε_t = 0,003 (1/(c/d) - 1) >= 0,005 (tension-controlled, φ = 0,9 varsayımı doğru)", 0.003 * (1.0 / cByD - 1.0) >= 0.005, "c/d " & cByD.ToString("F3", ci))

        '=== T20: maliyet miktarları elle (x0: BG1 300 x 400, BG2 300 x 350, tüm kolon 300 x 300, fc' 30)
        Dim r0 = prob.Evaluate(x0)
        Dim volH As Double = 18.0 * 0.3 * 0.3 * 3.5 + 12.0 * 0.3 * 0.4 * 6.0 + 12.0 * 0.3 * 0.35 * 5.0
        Dim formH As Double = 18.0 * 2.0 * (0.3 + 0.3) * 3.5 + 12.0 * (0.3 + 2.0 * 0.4) * 6.0 + 12.0 * (0.3 + 2.0 * 0.35) * 5.0
        Near("T20 beton hacmi = 20,61 m3 (elle: 5,67 + 8,64 + 6,30)", r0.ConcreteM3, volH, 1.0E-12)
        Near("T20 kalıp = 214,8 m2 (elle: 75,6 + 79,2 + 60,0)", r0.FormworkM2, formH, 1.0E-12)
        Near("T20 beton maliyeti = 20,61 x 3649,35 (C30/37, ÇŞİDB 15.150.1006)", r0.Cost.Concrete, volH * 3649.35, 1.0E-12)
        Near("T20 kalıp maliyeti = 214,8 x 873,03 (15.180.1002)", r0.Cost.Formwork, formH * 873.03, 1.0E-12)
        Dim kgm As Double = 7850.0E-6
        Dim longH As Double = 0.0, tieH As Double = 0.0
        Dim cnt As New Dictionary(Of String, Integer) From {{"C1", 2}, {"C2", 8}, {"C3", 8}}
        For Each g In {"C1", "C2", "C3"}
            Dim cr = r0.ColRes(g)
            longH += cnt(g) * 3.5 * cr.AsTotal * kgm
            Dim setLen As Double = cr.Legs(0) * (cr.H - 90.0) + cr.Legs(1) * (cr.B - 90.0) + 2.0 * 12.0 * 10.0
            tieH += cnt(g) * (3500.0 / cr.S + 1.0) * setLen * 1.0E-3 * (Math.PI * 100.0 / 4.0 * kgm)
        Next
        For Each gl In {Tuple.Create("BG1", 6.0, 12), Tuple.Create("BG2", 5.0, 12)}
            Dim br = r0.BeamRes(gl.Item1), bs = r0.BeamShr(gl.Item1)
            longH += gl.Item3 * gl.Item2 * (br.AsTop + br.AsBot) * kgm
            Dim setLen As Double = (2.0 * (br.B - 90.0) + 2.0 * (br.H - 90.0) + 2.0 * 12.0 * 10.0) * 1.0E-3
            tieH += gl.Item3 * (gl.Item2 * 1000.0 / bs.S + 1.0) * setLen * (Math.PI * 100.0 / 4.0 * kgm)
        Next
        Near("T20 boyuna donatı kütlesi (eleman sayısı x boy x As, elle toplam)", r0.LongKg, longH, 1.0E-9)
        Near("T20 etriye/bağ kütlesi (elle: (L/s + 1) x set boyu x kg/m)", r0.TieKg, tieH, 1.0E-9)
        Near("T20 donatı maliyeti = etriye/bağ x (24,2 + 46,48243) + boyuna x (24,2 + 44,68118) (Ø <= 12 / > 12 işçilik)", r0.Cost.Rebar, tieH * (24.2 + 46.48243) + longH * (24.2 + 44.68118), 1.0E-9)
        Near("T20 toplam = beton + kalıp + donatı (üç bağımsız kalem; lifsiz)", r0.Cost.Total, volH * 3649.35 + formH * 873.03 + tieH * (24.2 + 46.48243) + longH * (24.2 + 44.68118), 1.0E-9)
        'lif: kiriş hacmi x doz x fiyat (4D 25 kg/m3 BG1, 5D 30 BG2; doz tablodan RepairDose çevrimi kullanılabilir -> r.FibreKg ile tutarlılık: FibreKg x 90)
        Dim xf As Integer() = {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1, 0, 2, 1, 2}
        Dim rfb = probF.Evaluate(xf)
        Near("T20 lif maliyeti = lif kütlesi x 90 TL/kg (kütle = doz x kiriş hacmi)", rfb.Cost.Fibre, rfb.FibreKg * 90.0, 1.0E-12)
        Dim dzF = probF.Decode(xf)
        Near("T20 lif kütlesi = BG1 doz x 8,64 + BG2 doz x 6,30 m3 (elle hacim, doz Decode'dan)", rfb.FibreKg, dzF.Beams("BG1").Fibre.DoseKgM3 * 8.64 + dzF.Beams("BG2").Fibre.DoseKgM3 * 6.30, 1.0E-12)

        '=== T21: sehim birleşimi (MidDeflection): kiriş orta noktası, sanal iş integrali ∫ M m̄ / EI dx (bağımsız; Euler) ile; uç dönmeli formül ile fark kesme etkisindendir (<= %5)
        Dim dz0 = prob.Decode(x0)
        Dim rat As New Dictionary(Of String, Double)
        For Each g In {"BG1", "BG2", "C1", "C2", "C3"} : rat(g) = 1.0 : Next
        Dim fmS As FrameModel3D = Nothing
        Dim rrS = Deflection3D.ServiceModel(spec, dz0, rat, fmS)
        Dim fsS = New FemStatic(fmS.Model)
        Dim rrS2 = fsS.Solve()
        For Each tg In {Tuple.Create(0, "BG1 (X, 6 m)"), Tuple.Create(1, "BG2 (Y, 5 m)")}
            Dim ei As Integer = -1
            For q As Integer = 0 To fmS.Model.Elements.Count - 1
                If Not fmS.IsColumn(q) AndAlso fmS.Model.Elements(q).Group = If(tg.Item1 = 0, "BG1", "BG2") AndAlso fmS.Model.Elements(q).Story = 1 Then ei = q : Exit For
            Next
            Dim fac As New Dictionary(Of String, Double) From {{"SW", 1.0}, {"G1", 1.0}, {"G2", 1.0}}
            Dim bd = dz0.Beams(If(tg.Item1 = 0, "BG1", "BG2"))
            Dim ecm As Double = 4700.0 * Math.Sqrt(bd.Fc) * 1000.0, ig As Double = bd.B * bd.H ^ 3 / 12.0 * 1.0E-12
            Dim got = Deflection3D.MidDeflection(fmS, rrS, ei, fac, ecm * ig, spec)
            Dim xs = fsS.StationLocations(ei)
            Dim Ls As Double = fmS.Model.Elements(ei).Length
            Dim mm(xs.Length - 1) As Double
            For Each t In fac
                Dim ps = fsS.StationForces(rrS2, fmS.Model.PatternIndex(t.Key), ei, xs)
                For j As Integer = 0 To xs.Length - 1 : mm(j) += t.Value * ps(j)(5) : Next
            Next
            Dim integ As Double = 0.0
            For j As Integer = 0 To xs.Length - 2
                Dim m1 As Double = Math.Min(xs(j), Ls - xs(j)) / 2.0, m2 As Double = Math.Min(xs(j + 1), Ls - xs(j + 1)) / 2.0     'mbar (birim yük orta noktada)
                integ += 0.5 * (mm(j) * m1 + mm(j + 1) * m2) * (xs(j + 1) - xs(j))
            Next
            Dim refD As Double = integ / (ecm * ig) * 1000.0
            Near("T21 " & tg.Item2 & " orta nokta sehim (D deseni) = sanal iş integrali (kolon kısalması hariç, kirişe göre); fark <= %5", got, refD, 0.05)
            Check("T21 " & tg.Item2 & " sehim aşağı (+) ve makul (0,3-30 mm)", got > 0.3 AndAlso got < 30.0, got.ToString("F3", ci) & " mm, ref " & refD.ToString("F3", ci))
        Next

        '=== T22: SHA koruma (donmuş ikililer). Kayıt: Ex3_DESIGN_NOTE.md §4 / SHA256SUMS_ex2_campaign4_2026-11-19.txt
        Dim shaExp As New Dictionary(Of String, String) From {
            {"FemCore.dll", "8da9dfd2e9d6f74e992c0ccbf4dbc5b742500ba1876725623db4503a11c9c0c8"},
            {"RcCore.dll", "14f84b7552de4020dd653cde19a5e7ccf258b0afa491f6f0be476751a6bdbeef"},
            {"FemRcModel.dll", "c1a95951560715777d137be63ebf313102f69dd6e772265eb42ff850b228f5a9"},
            {"Ex2Model.dll", "f7207d660edbf8f1542d2671bc0b9b33ee72d2ba83bc9f21cb122fcf23c666bb"}}
        Dim baseDir As String = AppDomain.CurrentDomain.BaseDirectory
        For Each kv In shaExp
            Dim p As String = Path.Combine(baseDir, kv.Key)
            Dim h As String = ""
            Using fs = File.OpenRead(p)
                Using sha = System.Security.Cryptography.SHA256.Create()
                    h = BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "").ToLowerInvariant()
                End Using
            End Using
            Check("T22 SHA-256 " & kv.Key & " = kayıtlı değer (donmuş)", h = kv.Value, h.Substring(0, 12))
        Next

        '=== T23: Parallel belirlenimciliği: aynı x, sıralı ve Parallel.For altında bit-bit aynı Fpen/maliyet (paylaşılan önbellekler: UFix, Analysis3D, FibreTable)
        Dim rnd As New Random(20261122)
        Dim xs8 As New List(Of Integer())
        xs8.Add(x0) : xs8.Add({6, 4, 5, 4, 3, 3, 3, 3, 3, 3, 0, 1}) : xs8.Add({2, 2, 2, 2, 0, 3, 1, 1, 1, 1, 0, 1})
        For k As Integer = 0 To 5
            xs8.Add(Enumerable.Range(0, 12).Select(Function(i) rnd.Next(prob.Lb(i), prob.Ub(i) + 1)).ToArray())
        Next
        Dim seqF(xs8.Count - 1) As Double, seqC(xs8.Count - 1) As Double, parF(xs8.Count - 1) As Double, parC(xs8.Count - 1) As Double
        For k As Integer = 0 To xs8.Count - 1
            Dim rr = prob.Evaluate(xs8(k)) : seqF(k) = rr.Fpen : seqC(k) = rr.Cost.Total
        Next
        Dim reps As Integer = 3
        Dim allSame As Boolean = True
        For rp As Integer = 1 To reps
            Parallel.For(0, xs8.Count * 2, New ParallelOptions With {.MaxDegreeOfParallelism = 4}, Sub(k)
                                                                                                  Dim kk As Integer = k Mod xs8.Count
                                                                                                  Dim rr = prob.Evaluate(xs8(kk))
                                                                                                  parF(kk) = rr.Fpen : parC(kk) = rr.Cost.Total
                                                                                              End Sub)
            For k As Integer = 0 To xs8.Count - 1
                If parF(k) <> seqF(k) OrElse parC(k) <> seqC(k) Then allSame = False
            Next
        Next
        Check("T23 Parallel (4 iş parçacığı, 2 x 9 x 3 değerlendirme) = sıralı değerlendirme: Fpen ve maliyet bit-bit aynı", allSame)

        '=== T24: baskın kısıt tanımı (g8 hariç), sınır-dışı, NullReference koruması (kutu tabanı tasarımı)
        Dim rbig = prob.Evaluate({6, 4, 5, 4, 3, 3, 3, 3, 3, 3, 0, 1})
        Check("T24 baskın kısıt g8 olamaz (g8 ≈ -1e-6 tasarım gereği); ham tanımda g8 görünebilir", Not rbig.Governing.StartsWith("g8") AndAlso rbig.MaxG.First(Function(t) t.Item1.StartsWith("g8")).Item2 <= Ex3Evaluator.G8GoverningTol, rbig.Governing & " / ham " & rbig.GoverningRaw)
        Dim thrown As Boolean = False, rmin As Ex3Result = Nothing
        Try
            rmin = prob.Evaluate(Enumerable.Repeat(0, 12).ToArray())
        Catch ex As Exception
            thrown = True
        End Try
        Check("T24 kutu tabanı (tüm indeks 0) değerlendirmesi istisnasız; LayTop Nothing olabilir (kesit yetersiz) ve yazdırma korumalı", Not thrown AndAlso rmin IsNot Nothing AndAlso rmin.BeamRes.Values.All(Function(b) b.SectionOk OrElse b.LayTop Is Nothing OrElse b.LayTop IsNot Nothing))
        Near("T24 lifli havuz = lifsiz x 11^2 (doz 0 iken tip anlamsız; kodlanan x 12^2 = 144)", probF.FibrePoolSizeDistinct(), 391910400.0 * 121.0, 1.0E-12)
        Near("T24 lifli kodlanan havuz = lifsiz x 144", probF.FibrePoolSizeCoded(), 391910400.0 * 144.0, 1.0E-12)
    End Sub
End Module
