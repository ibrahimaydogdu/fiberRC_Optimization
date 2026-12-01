Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports FemCore
Imports FemRcModel
Imports RcCore
Imports Ex2Model
Imports Ex3Model

'Ex3 birim testleri (WP-5; EX3_SPEC v0.5 §9 iş 7b). Çıkış kodu = başarısız kontrol sayısı. Hiçbiri makale bulgusu değildir; ETABS kullanılmaz.
'Kabul maddeleri: Ex3_AXES.md §5; O-2 (rüzgâr %25/50/25 <-> merkez tek yük <= %0,1); tributary toplamları 49,88 / 59,85 kN; alan korunumu D-9 (A): Live 576,00, Dead levha 1 227,6 kN;
'kolon çekme dalı; e_min her eksende ayrı; MakeSection yönü; O-1 rejimi (kombinasyon başına tek model); g10 sığma; sabit uçlu orta çökme (FEM çapraz kontrol).
Module Program
    Dim fails As Integer = 0, passes As Integer = 0
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture

    Sub Check(name As String, ok As Boolean, Optional detail As String = "")
        If ok Then passes += 1 Else fails += 1
        Console.WriteLine(If(ok, "PASS ", "FAIL ") & name & If(detail <> "", "  [" & detail & "]", ""))
    End Sub

    Sub Near(name As String, actual As Double, expected As Double, relTol As Double)
        Dim rel As Double = Math.Abs(actual - expected) / Math.Max(Math.Abs(expected), 1.0E-12)
        Check(name, rel <= relTol, "actual " & actual.ToString("R", ci) & ", expected " & expected.ToString("R", ci) & ", rel.err " & rel.ToString("E2", ci))
    End Sub

    Function MidDefs() As Dictionary(Of String, RcSectionDef)
        Dim d As New Dictionary(Of String, RcSectionDef)
        d("C1") = New RcSectionDef With {.B = 350, .H = 350, .Fc = 30}      'B = Y boyutu, H = X boyutu
        d("C2") = New RcSectionDef With {.B = 300, .H = 350, .Fc = 30}
        d("C3") = New RcSectionDef With {.B = 300, .H = 300, .Fc = 30}
        d("BG1") = New RcSectionDef With {.B = 300, .H = 500, .Fc = 30}
        d("BG2") = New RcSectionDef With {.B = 300, .H = 400, .Fc = 30}
        Return d
    End Function

    Function Frame(Optional cracked As Boolean = False, Optional centre As Boolean = False) As FrameModel3D
        Dim spec As New FrameSpec3D
        Return RcFrameBuilder3D.Build(spec, RcCombos3D.MakeSections(spec, MidDefs(), cracked), centre)
    End Function

    Function MaxAbs(v As Double()) As Double
        Return v.Max(Function(x) Math.Abs(x))
    End Function

    Function Main() As Integer
        Dim spec As New FrameSpec3D
        Dim fm = Frame()
        Dim m = fm.Model

        '--- geometri, sayılar, diyafram, rijit uç yok
        Check("T1 27 düğüm", m.Nodes.Count = 27, m.Nodes.Count.ToString())
        Check("T1 42 eleman = 18 kolon + 24 kiriş", m.Elements.Count = 42 AndAlso fm.NCol = 18, m.Elements.Count & "/" & fm.NCol)
        Check("T1 X 12 m, Y 10 m, Z 7 m", Math.Abs(m.Nodes.Max(Function(n) n.X) - 12.0) < 1.0E-9 AndAlso Math.Abs(m.Nodes.Max(Function(n) n.Y) - 10.0) < 1.0E-9 AndAlso Math.Abs(m.Nodes.Max(Function(n) n.Z) - 7.0) < 1.0E-9)
        Check("T1 mesnet ankastre (9 düğüm)", m.Nodes.Cnt(Function(n) n.Restraint.All(Function(r) r)) = 9)
        Check("T1 rijit diyafram: 2 diyafram, kat düğümleri atanmış", m.DiaphragmCount = 2 AndAlso m.Nodes.Cnt(Function(n) n.Diaphragm = 0) = 9 AndAlso m.Nodes.Cnt(Function(n) n.Diaphragm = 1) = 9)
        Check("T1 rijit uç bölgesi yok (offset 0)", m.Elements.All(Function(e) e.OffsetI = 0.0 AndAlso e.OffsetJ = 0.0 AndAlso e.RigidZone = 0.0))
        Check("T1 kiriş grupları: 12 BG1 (6 m) + 12 BG2 (5 m)", m.Elements.Cnt(Function(e) e.Group = "BG1" AndAlso Math.Abs(e.Length - 6.0) < 1.0E-9) = 12 AndAlso m.Elements.Cnt(Function(e) e.Group = "BG2" AndAlso Math.Abs(e.Length - 5.0) < 1.0E-9) = 12)
        Check("T1 kolon grupları C1 2, C2 8, C3 8", m.Elements.Cnt(Function(e) e.Group = "C1") = 2 AndAlso m.Elements.Cnt(Function(e) e.Group = "C2") = 8 AndAlso m.Elements.Cnt(Function(e) e.Group = "C3") = 8)

        '--- Ex3_AXES §5: kesit yönü, yerel eksenler
        Dim bb As Double, hh As Double
        Ex3Axes.ColumnBH(250.0, 300.0, bb, hh)
        Check("T2 250 (X) x 300 (Y): b = 300, h = 250", bb = 300.0 AndAlso hh = 250.0)
        Dim sec = RcFrameBuilder.MakeSection("t", bb, hh, 30.0, 25.0)
        Near("T2 I33 = 3,9063e-4 m4 (ETABS V0c)", sec.I33, 3.90625E-4, 1.0E-9)
        Near("T2 I22 = 5,6250e-4 m4 (ETABS V0c)", sec.I22, 5.625E-4, 1.0E-9)
        Dim col0 = m.Elements(0), bx = m.Elements(BeamX(fm, 0, 0, 1)), by = m.Elements(BeamY(fm, 0, 0, 1))
        Dim axChk = Function(e As FemElement, a1 As Double(), a2 As Double(), a3 As Double()) As Boolean
                        For c As Integer = 0 To 2
                            If Math.Abs(e.Axes(0, c) - a1(c)) > 1.0E-9 OrElse Math.Abs(e.Axes(1, c) - a2(c)) > 1.0E-9 OrElse Math.Abs(e.Axes(2, c) - a3(c)) > 1.0E-9 Then Return False
                        Next
                        Return True
                    End Function
        Check("T2 kolon eksenleri (0,0,1),(1,0,0),(0,1,0)", axChk(col0, {0, 0, 1}, {1, 0, 0}, {0, 1, 0}))
        Check("T2 X kirişi (1,0,0),(0,0,1),(0,-1,0)", axChk(bx, {1, 0, 0}, {0, 0, 1}, {0, -1, 0}))
        Check("T2 Y kirişi (0,1,0),(0,0,1),(1,0,0)", axChk(by, {0, 1, 0}, {0, 0, 1}, {1, 0, 0}))
        Check("T2 kolon kesit derinliği (yerel 2 = X) = h, genişlik = b", Math.Abs(col0.Section.Depth - 0.30) < 1.0E-9 AndAlso Math.Abs(col0.Section.Width - 0.30) < 1.0E-9 AndAlso Math.Abs(m.Elements(1).Section.Depth - 0.35) < 1.0E-9 AndAlso Math.Abs(m.Elements(1).Section.Width - 0.30) < 1.0E-9)
        Dim cx = ColumnDesign.MakeSection(300.0, 250.0, 30.0, 8, 20.0), cy = ColumnDesign.MakeSection(250.0, 300.0, 30.0, 8, 20.0, False, True)
        Check("T2 M3 eğrisi derinliği = X boyutu (250), M2 eğrisi derinliği = Y boyutu (300)", cx.H = 250.0 AndAlso cy.H = 300.0)

        '--- yük aktarımı D-9 (A): alan korunumu
        Dim px = RcFrameBuilder3D.ProfilePieces(6.0, 5.0), py = RcFrameBuilder3D.ProfilePieces(5.0, 6.0)
        Dim area = Function(ps As List(Of LoadPiece), L As Double) As Double
                       Return ps.Sum(Function(p) 0.5 * (p.V1 + p.V2) * (p.X2 - p.X1) * L)
                   End Function
        Near("T3 6 m kenar trapez alanı = 8,75", area(px, 6.0), 8.75, 1.0E-12)
        Near("T3 5 m kenar üçgen alanı = 6,25", area(py, 5.0), 6.25, 1.0E-12)
        Near("T3 panel 4 kenar toplamı = 30,0 = 6 x 5 (q = 1)", 2.0 * area(px, 6.0) + 2.0 * area(py, 5.0), 30.0, 1.0E-12)
        Dim iG1 = m.PatternIndex("G1"), iG2 = m.PatternIndex("G2")
        Dim aG = New Analysis3D With {.Spec = spec}
        Dim gross = Analysis3D.Analyze(spec, MidDefs())
        Near("T3 Dead levha toplamı (kat 4,80 x 120 + çatı 5,43 x 120) = 1227,6 kN (mesnet düşey tepkisi, G1 + G2)", gross.Reaction(True, "G1", 2) + gross.Reaction(True, "G2", 2), 1227.6, 1.0E-9)
        Dim live As Double = 0.0
        For p As Integer = 0 To 3
            live += 4.0 * gross.Reaction(True, fm.QPName(p, 1), 2) + 0.8 * gross.Reaction(True, fm.QPName(p, 2), 2)
        Next
        Near("T3 Live toplamı = 576,00 kN (4,00 x 120 + 0,80 x 120)", live, 576.0, 1.0E-9)
        Dim sw As Double = m.Elements.Sum(Function(e) 25.0 * e.Section.A * e.Length)
        Near("T3 SW tepkisi = 25 x Sum(A L)", gross.Reaction(True, "SW", 2), sw, 1.0E-9)
        'orta hat kirişi iki panel (çift taraf), kenar kirişi tek panel: eleman başına toplam yük
        Dim loadOf = Function(pname As String, ei As Integer) As Double
                         Dim pat = m.Patterns(m.PatternIndex(pname)), s As Double = 0.0
                         For Each dl In pat.DistLoads
                             If dl.Element = ei Then s += 0.5 * (dl.V1 + dl.V2) * (dl.D2 - dl.D1) * m.Elements(ei).Length
                         Next
                         Return s
                     End Function
        Near("T3 X kenar kirişi (hat 0) birim yük = 8,75 (tek panel payı)", loadOf("G1", BeamX(fm, 0, 0, 1)) / 4.8, 8.75, 1.0E-9)
        Near("T3 X orta hat kirişi (hat 1) = 17,5 (iki panel)", loadOf("G1", BeamX(fm, 0, 1, 1)) / 4.8, 17.5, 1.0E-9)
        Near("T3 Y orta hat kirişi (hat 1) = 12,5 (iki panel, üçgen)", loadOf("G1", BeamY(fm, 1, 0, 1)) / 4.8, 12.5, 1.0E-9)

        '--- rüzgâr: tributary toplamları ve O-2 dağılım/merkez eşdeğerliği
        Near("T4 Wx kat 1 = 0,92 x 3,5 x 10 = 32,20", RcFrameBuilder3D.StoryWindForce(spec, 1, RcFrameBuilder3D.WindFacadeX(spec)), 32.20, 1.0E-12)
        Near("T4 Wx çatı = 1,01 x 1,75 x 10 = 17,675", RcFrameBuilder3D.StoryWindForce(spec, 2, RcFrameBuilder3D.WindFacadeX(spec)), 17.675, 1.0E-12)
        Near("T4 Wx toplam kat kuvvetleri = 49,88 (tributary konvansiyonu; 0-1,75 m payı dahil değil)", gross.Reaction(True, "WX", 0) * -1.0, 49.875, 1.0E-9)
        Near("T4 Wy toplam kat kuvvetleri = 59,85 (38,64 + 21,21)", gross.Reaction(True, "WY", 1) * -1.0, 59.85, 1.0E-9)
        Check("T4 Wx: windward kolon düğümlerinde %25/50/25 (3 düğüm / kat)", NodalShares(m, "WX", 0).SequenceEqual({0.25, 0.5, 0.25, 0.25, 0.5, 0.25}), String.Join(",", NodalShares(m, "WX", 0)))
        Check("T4 Wy: %25/50/25", NodalShares(m, "WY", 1).SequenceEqual({0.25, 0.5, 0.25, 0.25, 0.5, 0.25}))
        Dim fmC = Frame(False, True)
        Dim rG = New FemStatic(fm.Model).Solve(), rC = New FemStatic(fmC.Model).Solve()
        For Each pn In {"WX", "WY"}
            Dim p1 As Integer = m.PatternIndex(pn), p2 As Integer = fmC.Model.PatternIndex(pn)
            Dim worst As Double = 0.0
            For ei As Integer = 0 To m.Elements.Count - 1
                Dim a = rG.FaceForce(p1)(ei), b = rC.FaceForce(p2)(ei)
                Dim nrm As Double = Math.Max(MaxAbs(a), 1.0E-9)
                For k As Integer = 0 To 11 : worst = Math.Max(worst, Math.Abs(a(k) - b(k)) / nrm) : Next
            Next
            Check("T4 O-2 " & pn & ": %25/50/25 ile merkez tek yük uç kuvvetleri farkı <= %0,1", worst <= 0.001, "en büyük bağıl fark " & worst.ToString("E2", ci))
        Next
        Dim wxCol As Double = 0.0, wxColM2 As Double = 0.0, wyColM3 As Double = 0.0, wyCol As Double = 0.0
        For ei As Integer = 0 To fm.NCol - 1
            Dim fx = rG.FaceForce(m.PatternIndex("WX"))(ei), fy = rG.FaceForce(m.PatternIndex("WY"))(ei)
            wxCol = Math.Max(wxCol, Math.Abs(fx(5))) : wxColM2 = Math.Max(wxColM2, Math.Abs(fx(4)))
            wyCol = Math.Max(wyCol, Math.Abs(fy(4))) : wyColM3 = Math.Max(wyColM3, Math.Abs(fy(5)))
        Next
        Check("T4 WX kolon M3 baskın, M2 ~ 0; WY kolon M2 baskın, M3 ~ 0 (Ex3_AXES §1)", wxCol > 1.0 AndAlso wxColM2 < 1.0E-3 * wxCol AndAlso wyCol > 1.0 AndAlso wyColM3 < 1.0E-3 * wyCol, "WX M3 " & wxCol.ToString("F2", ci) & " M2 " & wxColM2.ToString("E1", ci) & "; WY M2 " & wyCol.ToString("F2", ci) & " M3 " & wyColM3.ToString("E1", ci))

        '--- kiriş işareti: sagging X ve Y kirişinde aynı işaret
        Dim ix = BeamX(fm, 0, 0, 1), iy = BeamY(fm, 0, 0, 1)
        Dim sx = gross.PatStations(True, "G1", ix), sy = gross.PatStations(True, "G1", iy)
        Dim mid As Func(Of Double()(), Double) = Function(s) s(s.Length \ 2)(5)
        Dim sup As Func(Of Double()(), Double) = Function(s) s(0)(5)
        Check("T5 X kirişi: açıklık momenti sagging (+), mesnet hogging (-)", mid(sx) > 0.0 AndAlso sup(sx) < 0.0, "orta " & mid(sx).ToString("F2", ci) & ", mesnet " & sup(sx).ToString("F2", ci))
        Check("T5 Y kirişi: aynı işaret kuralı", mid(sy) > 0.0 AndAlso sup(sy) < 0.0, "orta " & mid(sy).ToString("F2", ci) & ", mesnet " & sup(sy).ToString("F2", ci))

        '--- kombinasyonlar ve O-1 rejimi
        Dim gc = gross.Combos.Where(Function(c) c.Gross).ToList(), wc = gross.Combos.Where(Function(c) Not c.Gross).ToList()
        Check("T6 rüzgârsız (Denk. 1) kombinasyon sayısı = 23 (spec ≈ 24: 11 x 2 + 2 tekrarsız)", gc.Count = 23, gc.Count.ToString())
        Check("T6 rüzgârlı: Denk. 2-4 x {+X, +Y} = 6, hepsi çatlamış modelde", wc.Count = 6 AndAlso wc.All(Function(c) c.HasWind AndAlso Not c.Gross))
        Check("T6 rüzgârsız kombinasyonlar brüt modelde ve rüzgâr içermez", gc.All(Function(c) c.Gross AndAlso Not c.HasWind AndAlso Not c.Terms.ContainsKey("WX") AndAlso Not c.Terms.ContainsKey("WY")))
        Dim c4 = wc.First(Function(c) c.Name.StartsWith("U4") AndAlso c.WindDir = 1)
        Check("T6 Denk. 4: 0,9D + 1,4W", Math.Abs(c4.Terms("SW") - 0.9) < 1.0E-12 AndAlso Math.Abs(c4.Terms("WX") - 1.4) < 1.0E-12 AndAlso Not c4.Terms.Keys.Any(Function(k) k.StartsWith("QP")))
        Dim c3 = wc.First(Function(c) c.Name.StartsWith("U3") AndAlso c.WindDir = 2)
        Check("T6 Denk. 3: 1,2D + 1,4W + 0,5L (tüm paneller, L kat 4,0 / çatı 0,8)", Math.Abs(c3.Terms("WY") - 1.4) < 1.0E-12 AndAlso Math.Abs(c3.Terms("QP0_1") - 2.0) < 1.0E-12 AndAlso Math.Abs(c3.Terms("QP3_2") - 0.4) < 1.0E-12)
        Dim ci4 = gross.Combos.IndexOf(c4)
        Dim ei0 As Integer = 0
        Dim expC = New Double(11) {}
        For Each t In c4.Terms
            Dim f = gross.RC.FaceForce(gross.CrackFrame.Model.PatternIndex(t.Key))(ei0)
            For k As Integer = 0 To 11 : expC(k) += t.Value * f(k) : Next
        Next
        Dim expG = New Double(11) {}
        For Each t In c4.Terms
            Dim f = gross.RG.FaceForce(gross.GrossFrame.Model.PatternIndex(t.Key))(ei0)
            For k As Integer = 0 To 11 : expG(k) += t.Value * f(k) : Next
        Next
        Dim dC As Double = 0.0, dG As Double = 0.0
        For k As Integer = 0 To 11 : dC = Math.Max(dC, Math.Abs(gross.Face(ci4)(ei0)(k) - expC(k))) : dG = Math.Max(dG, Math.Abs(expG(k) - expC(k))) : Next
        Check("T6 O-1: W'li kombinasyon kuvveti = çatlamış modelin desen toplamı; brüt toplamdan farklı (tek rejim, süperpozisyon yok)", dC < 1.0E-9 AndAlso dG > 1.0E-3, "fark çatlamış " & dC.ToString("E1", ci) & ", brüt-çatlamış " & dG.ToString("F4", ci))
        Check("T6 çatlamış model: kolon 0,70, kiriş 0,35 (I22, I33); brüt 1,0", gross.CrackFrame.Model.Elements.All(Function(e) Math.Abs(e.Section.Modifier(5) - If(e.Group.StartsWith("C"), 0.7, 0.35)) < 1.0E-12) AndAlso gross.GrossFrame.Model.Elements.All(Function(e) e.Section.Modifier(5) = 1.0))

        '--- kolon: çekme dalı, e_min her eksende ayrı
        Dim sxc = ColumnDesign.MakeSection(300.0, 250.0, 30.0, 8, 20.0), syc = ColumnDesign.MakeSection(250.0, 300.0, 30.0, 8, 20.0, False, True)
        Dim cvx As New ColumnDesign.ColCurve(sxc), cvy As New ColumnDesign.ColCurve(syc)
        Near("T7 çekme dalı: saf çekme phiPn = -0,9 fy Ast = -950,0 kN (8Ø20)", cvx.P(0) / 1000.0, -0.9 * 420.0 * 8.0 * Math.PI * 100.0 / 1000.0, 1.0E-9)
        Near("T7 çekme dalı: pu = -50 kN, M = 0 -> D/C = 50/950 (Denk. 4 köşe kolon)", ColumnDesign.DcrWithEffects(cvx, cvy, -50000.0, 0.0, 0.0, 1.0, 1.0), 50000.0 / -cvx.P(0), 1.0E-9)
        Dim pp As Double() = {cvx.P(0), cvx.P(1), cvx.P(2)}
        Check("T7 çekme dalı sürekli ve monoton (P artar, M >= 0)", cvx.P.Zip(cvx.P.Skip(1), Function(a, b) b > a).All(Function(t) t) AndAlso cvx.M.All(Function(v) v >= 0.0))
        Dim capT As Double = cvx.CapM(-200000.0)
        Check("T7 [GEVŞEK: yalnız pozitiflik/üst sınır] çekme dalında moment kapasitesi pozitif ve çekmesiz değerden küçük", capT > 0.0 AndAlso capT < cvx.CapM(100000.0) * 3.0 AndAlso cvx.CapM(-200000.0) > 0.0, "phiMn(-200 kN) = " & (capT / 1.0E6).ToString("F2", ci) & " kN m")
        Dim pu As Double = 300000.0
        Dim e3 As Double = pu * (15.24 + 0.03 * 250.0), e2 As Double = pu * (15.24 + 0.03 * 300.0)
        Near("T8 e_min M3 = Pu (15,24 + 0,03 x 250) = 6,822 kN m", e3 / 1.0E6, 6.8220, 1.0E-9)
        Near("T8 e_min M2 = Pu (15,24 + 0,03 x 300) = 7,272 kN m", e2 / 1.0E6, 7.2720, 1.0E-9)
        Dim dEm = ColumnDesign.DcrWithEffects(cvx, cvy, pu, 0.0, 0.0, 1.0, 1.0)
        Dim d3only = ColumnDesign.RadialDcr(cvx, cvy, pu, e3, 0.0), d2only = ColumnDesign.RadialDcr(cvx, cvy, pu, 0.0, e2), dBoth = ColumnDesign.RadialDcr(cvx, cvy, pu, e3, e2)
        Near("T8 e_min her eksende AYRI: D/C = max(yalnız M3, yalnız M2)", dEm, Math.Max(d3only, d2only), 1.0E-9)
        Check("T8 e_min eksenlerde aynı anda uygulanmaz: iki momentli D/C daha büyük", dBoth > dEm * 1.0000001, dEm.ToString("F4", ci) & " < " & dBoth.ToString("F4", ci))
        Near("T8 [dairesel: aynı kodun WP-1 ön değeri, bağımsız değil] Pu = 300 kN, M = 0, 8Ø20 (b 300, h 250, C30): D/C = 0,207 (WP-1 ön kontrolü ile uyumlu)", dEm, 0.207, 0.01)

        '--- g10 sığma
        Check("T9 g10: b = 200, Ø19 kullanılabilir 100 mm, tek sıra en çok 2 çubuk (3Ø19 sığmaz)", BarFit.RowMax(200.0, 19.0) = 2, BarFit.RowMax(200.0, 19.0).ToString())
        Dim f300 = BarFit.Fit(200.0, 300.0), f850 = BarFit.Fit(200.0, 1200.0), f5000 = BarFit.Fit(200.0, 5000.0)
        Check("T9 As = 300 mm2, b = 200: tek sıra, d kayması 0", f300.Fits AndAlso f300.Rows = 1 AndAlso f300.Shift = 0.0, f300.NBars & "Ø" & f300.Db)
        Check("T9 As = 1200 mm2, b = 200: iki sıra, ağırlık merkezi kayması > 0 (d azalır)", f850.Fits AndAlso f850.Rows = 2 AndAlso f850.Shift > 0.0, f850.NBars & "Ø" & f850.Db & " kayma " & f850.Shift.ToString("F1", ci))
        Check("T9 As = 5000 mm2, b = 200: iki sıraya sığmaz (g10 ihlali)", Not f5000.Fits AndAlso 5000.0 / f5000.AsCap - 1.0 > 0.0, "AsCap " & f5000.AsCap.ToString("F0", ci))

        '--- sabit uçlu orta çökme: UFix <-> FEM (iki elemanlı, As2 = 0, Euler)
        For Each lp In {Tuple.Create(6.0, 5.0), Tuple.Create(5.0, 6.0)}
            Dim lb As Double = lp.Item1, lo As Double = lp.Item2
            Dim fem = FixedFixedMid(lb, lo, 300.0, 500.0, 30.0)
            Dim ei As Double = fem.Item2
            Near("T10 UFix(" & lb & ", " & lo & ") / EI = FEM orta çökme (sabit uçlu, trapez/üçgen)", Deflection3D.UFix(lb, lo) / ei, fem.Item1, 0.002)
        Next

        '--- değişkenler ve havuz (spec §4)
        Dim prices As New PriceSet
        Dim shear = ShearModels.ByName("delta", False)
        Dim prob As New Ex3Problem(spec, prices, False, shear)
        Dim probBox As New Ex3Problem(spec, prices, False, shear, 1.0, True)
        Dim probF As New Ex3Problem(spec, prices, True, ShearModels.ByName("delta", True))
        Near("T11 lifsiz ana seri havuz = 391 910 400", prob.PlainPoolSize(), 391910400.0, 1.0E-12)
        Near("T11 N&C kutusu (kiriş fc' 25-40) = 783 820 800", probBox.PlainPoolSize(), 783820800.0, 1.0E-12)
        Check("T11 değişken sayısı: lifsiz 12, lifli 16; üst sınır 12 değişkende N&C Tablo 3", prob.NVars = 12 AndAlso probF.NVars = 16 AndAlso prob.Ub(0) = 6 AndAlso prob.Ub(2) = 5 AndAlso prob.Ub(10) = 1 AndAlso prob.Ub(11) = 3)
        Dim x0 As Integer() = {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1}
        Dim dz = prob.Decode(x0)
        Check("T11 Decode: BG1 h 400 b 300, BG2 h 350 b 300, C1 x 300 y 300 (b = y, h = x), kiriş fc' 30, kolon fc' 30", dz.Beams("BG1").H = 400.0 AndAlso dz.Beams("BG1").B = 300.0 AndAlso dz.Beams("BG2").H = 350.0 AndAlso dz.Columns("C1").B = 300.0 AndAlso dz.Beams("BG1").Fc = 30.0 AndAlso dz.Columns("C1").Fc = 30.0)
        Dim xAsym As Integer() = {2, 2, 2, 2, 0, 3, 1, 1, 1, 1, 0, 1}      'C1: x 250, y 400
        Dim da = prob.Decode(xAsym)
        Check("T11 Decode kolon C1 x = 250, y = 400 -> b = 400 (Y), h = 250 (X)", da.Columns("C1").B = 400.0 AndAlso da.Columns("C1").H = 250.0)
        Dim thrown As Boolean = False
        Try : prob.Decode({7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}) : Catch ex As ArgumentOutOfRangeException : thrown = True : End Try
        Check("T11 sınır dışı vektör reddedilir", thrown)

        '--- değerlendirici: çalışır, deterministik, sonlu (SONUÇ DEĞİL: yalnız sağlamlık)
        Dim t0 = Diagnostics.Stopwatch.StartNew()
        Dim r1 = prob.Evaluate(x0)
        Dim secs As Double = t0.Elapsed.TotalSeconds
        Dim r2 = prob.Evaluate(x0)
        Check("T12 plain değerlendirme: maliyet sonlu ve > 0, ceza sonlu", r1.Cost.Total > 0.0 AndAlso Not Double.IsInfinity(r1.Cost.Total) AndAlso Not Double.IsNaN(r1.Fpen), "maliyet " & r1.Cost.Total.ToString("F0", ci) & " TL, T " & r1.T.ToString("F3", ci) & ", süre " & secs.ToString("F3", ci) & " s (ilk çağrı JIT dahil)")
        Check("T12 deterministik: iki çağrı bit-bit aynı Fpen", r1.Fpen = r2.Fpen AndAlso r1.Cost.Total = r2.Cost.Total)
        Check("T12 tüm kısıt değerleri sayı (NaN yok), baskın kısıt kimliği dolu", r1.MaxG.All(Function(t) Not Double.IsNaN(t.Item2)) AndAlso r1.Governing <> "")
        Check("T12 [TUTARLILIK, bağımsız referans DEĞİL; bağımsız maliyet kontrolü T20] maliyet = parçaların toplamı", Math.Abs(r1.Cost.Total - (r1.Cost.Concrete + r1.Cost.Rebar + r1.Cost.Formwork + r1.Cost.Fibre)) < 1.0E-9 AndAlso Math.Abs(r1.Cost.Total - (r1.CostBeams + r1.CostColumns)) < 1.0E-6 * r1.Cost.Total)
        Check("T12 Q ve servis ötelenme raporu hesaplandı", r1.Stability IsNot Nothing AndAlso r1.Stability.QX(1) >= 0.0 AndAlso r1.Stability.DriftTopX > 0.0 AndAlso r1.Stability.DriftTopY > 0.0, "Qx " & String.Join(";", r1.Stability.QX.Skip(1).Select(Function(q) q.ToString("F4", ci))) & " Qy " & String.Join(";", r1.Stability.QY.Skip(1).Select(Function(q) q.ToString("F4", ci))))
        Check("T12 g5 sehim oranları 24 kiriş için hesaplandı (sonlu)", r1.DeflRatios IsNot Nothing AndAlso r1.DeflRatios.Count = 24 AndAlso r1.DeflRatios.All(Function(q) Not Double.IsNaN(q) AndAlso Not Double.IsInfinity(q)))
        Dim xf As Integer() = {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1, 0, 2, 1, 2}
        Dim rf = probF.Evaluate(xf)
        Check("T12 lifli değerlendirme (4D 25 kg/m3 + 5D 30 kg/m3): lif maliyeti > 0, FibreZero = False", rf.Cost.Fibre > 0.0 AndAlso Not rf.FibreZero, "lif TL " & rf.Cost.Fibre.ToString("F0", ci))
        Check("T12 lifsiz tasarımda FibreZero = True, lif maliyeti 0", r1.FibreZero AndAlso r1.Cost.Fibre = 0.0)
        '--- O-3 (dış hakem): tek sıralı yerleşimde Ex3 kiriş tasarımı = Ö2 skaler fonksiyonları (aynı girişle aynı As ve D/C; yüz/kritik kesit kuralı Ö2 ile aynı fonksiyonlar)
        Dim xBig As Integer() = {6, 4, 5, 4, 3, 3, 3, 3, 3, 3, 0, 1}
        Dim rb = prob.Evaluate(xBig)
        Dim okSame As Boolean = True, detSame As String = ""
        For Each g In {"BG1", "BG2"}
            Dim br = rb.BeamRes(g)
            If br.LayTop.Rows <> 1 OrElse br.LayBot.Rows <> 1 Then okSame = False : detSame &= g & " iki sıra; " : Continue For
            Dim reqT = Math.Max(BeamDesignGravity.RequiredFace(br.MuTop, br.NtMax, br.B, br.H, br.H - 60.0, br.Fc, Nothing, True), br.AsMin)
            Dim reqB = Math.Max(BeamDesignGravity.RequiredFace(br.MuBot, br.NtMax, br.B, br.H, br.H - 60.0, br.Fc, Nothing, True), br.AsMin)
            Dim dcT = BeamDesignGravity.FaceDc(br.MuTop, br.NtMax, br.B, br.H, br.H - 60.0, reqT, br.Fc, Nothing)
            If Math.Abs(br.AsTop - reqT) > 1.0E-9 * Math.Max(reqT, 1.0) OrElse Math.Abs(br.AsBot - reqB) > 1.0E-9 * Math.Max(reqB, 1.0) OrElse Math.Abs(br.DTop - (br.H - 60.0)) > 1.0E-9 Then okSame = False : detSame &= g & " As/d farkı; "
            detSame &= g & " AsTop " & br.AsTop.ToString("F1", ci) & " D/C(üst) " & dcT.ToString("F4", ci) & "; "
        Next
        Check("T13 O-3 [İZLENEBİLİRLİK, bağımsız referans DEĞİL: aynı fonksiyonlar; bağımsız referans T19b]: tek sıra durumunda Ex3 As = Ö2 RequiredFace/MinAs (d = h - 60), aynı girişle aynı D/C", okSame, detSame)
        Console.WriteLine("INFO mid tasarım (sonuç değildir): lifsiz Fpen " & r1.Fpen.ToString("F0", ci) & ", T " & r1.T.ToString("F4", ci) & ", baskın " & r1.Governing & ", rüzgâr bağlayıcı " & r1.WindBinding)
        Console.WriteLine("INFO FE başına süre (ilk çağrı): " & secs.ToString("F3", ci) & " s; ikinci çağrı ölçümü aşağıda")
        Dim t1 = Diagnostics.Stopwatch.StartNew()
        For i As Integer = 1 To 5 : prob.Evaluate(x0) : Next
        Console.WriteLine("INFO FE başına süre (5 çağrı ortalaması): " & (t1.Elapsed.TotalSeconds / 5.0).ToString("F3", ci) & " s")

        '--- birleşik/yük yönü: W yönü ötelenmeyi yalnız o yönde üretir
        Dim ddx As Double = r1.Stability.DriftTopX, ddy As Double = r1.Stability.DriftTopY
        Console.WriteLine("INFO servis üst kat ötelenmesi X " & ddx.ToString("F3", ci) & " mm, Y " & ddy.ToString("F3", ci) & " mm (eşik 14 mm; sonuç değildir)")

        MoreTests.Run()
        JTests.Run()
        TTests.Run()
        T2Tests.Run()
        T3Tests.Run()
        Console.WriteLine()
        Console.WriteLine("Ex3 testleri: " & passes & " geçti, " & fails & " başarısız")
        Return fails
    End Function

    Function BeamX(fm As FrameModel3D, bay As Integer, line As Integer, floor As Integer) As Integer
        Return RcFrameBuilder3D.BeamIndexX(fm, bay, line, floor)
    End Function
    Function BeamY(fm As FrameModel3D, line As Integer, bay As Integer, floor As Integer) As Integer
        Return RcFrameBuilder3D.BeamIndexY(fm, line, bay, floor)
    End Function

    'rüzgâr yüklü düğümlerin kat başına payları (toplam kuvvete oranı), sıra: kat 1 düğümleri, kat 2 düğümleri
    Function NodalShares(m As FemModel, pname As String, dof As Integer) As List(Of Double)
        Dim pat = m.Patterns(m.PatternIndex(pname)), res As New List(Of Double)
        Dim byFloor As New SortedDictionary(Of Double, List(Of Double))
        For Each nl In pat.NodalLoads
            Dim z As Double = m.Nodes(nl.Node).Z
            If Not byFloor.ContainsKey(z) Then byFloor(z) = New List(Of Double)
            byFloor(z).Add(nl.F(dof))
        Next
        For Each kv In byFloor
            Dim tot As Double = kv.Value.Sum()
            For Each v In kv.Value : res.Add(Math.Round(v / tot, 6)) : Next
        Next
        Return res
    End Function

    'sabit uçlu kiriş (lb), q = 1 kN/m2 D-9 profili; iki elemanlı FEM, Euler (As2 = 0): (orta çökme m, EI kN m2)
    Function FixedFixedMid(lb As Double, lo As Double, bMm As Double, hMm As Double, fc As Double) As Tuple(Of Double, Double)
        Dim s = RcFrameBuilder.MakeSection("B", bMm, hMm, fc, 25.0)
        s.As2 = 0.0 : s.As3 = 0.0
        Dim m As New FemModel
        For k As Integer = 0 To 2
            Dim n As New FemNode With {.Name = "N" & k, .X = k * lb / 2.0, .Y = 0.0, .Z = 0.0}
            If k <> 1 Then
                For r As Integer = 0 To 5 : n.Restraint(r) = True : Next
            End If
            m.Nodes.Add(n)
        Next
        m.Sections.Add(s)
        For k As Integer = 0 To 1
            Dim e As New FemElement With {.Name = "E" & k, .NI = k, .NJ = k + 1, .Section = s, .Group = "B", .Story = 1, .Length = lb / 2.0}
            e.Axes(0, 0) = 1.0 : e.Axes(1, 2) = 1.0 : e.Axes(2, 1) = -1.0
            m.Elements.Add(e)
        Next
        Dim p As New FemPattern With {.Name = "L", .SelfWeightMultiplier = 0.0}
        For Each pc In RcFrameBuilder3D.ProfilePieces(lb, lo)
            'parçayı 0,5 noktasında böl; her yarıyı kendi elemanına yerel orana çevir
            For half As Integer = 0 To 1
                Dim lo_t As Double = Math.Max(pc.X1, 0.5 * half), hi_t As Double = Math.Min(pc.X2, 0.5 * (half + 1))
                If hi_t - lo_t < 1.0E-12 Then Continue For
                Dim v = Function(t As Double) As Double
                            Return pc.V1 + (t - pc.X1) / (pc.X2 - pc.X1) * (pc.V2 - pc.V1)
                        End Function
                p.DistLoads.Add(New FemDistLoad With {.Element = half, .Dir = 10, .IsGlobal = True, .Relative = True, .D1 = (lo_t - 0.5 * half) / 0.5, .D2 = (hi_t - 0.5 * half) / 0.5, .V1 = v(lo_t), .V2 = v(hi_t)})
            Next
        Next
        m.Patterns.Add(p)
        Dim rs = New FemStatic(m).Solve()
        Dim w As Double = -rs.U(0)(1 * 6 + 2)        'aşağı +
        Return Tuple.Create(w, s.E * s.I33)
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
