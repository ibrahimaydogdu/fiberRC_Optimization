Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports FemCore
Imports FemRcModel
Imports RcCore
Imports Ex2Model

'WP-4 (EX3_SPEC v0.5 §5): rejim ACI 318M-14, deprem yok, Bölüm 18 yok. Ö2 GravityDesign/Serviceability2D kopya+uyarlama (3B; kaynak SHA Ex3_DESIGN_NOTE.md §4);
'Ex2Model.dll'in skaler yardımcıları (BeamDesignGravity.RequiredFace/FaceDc/BendingSteel/FlexFixed, ShearModels, Deflection2D.Ie, ColumnDesignGravity.DeltaNs*/Ratio626Of) çağrılır.
'Birimler: N, mm, MPa; FEM kuvvetleri kN, m.

'---------------------------------------------------------------------------------------------------------------------------------------------
'g10: kiriş donatı sığması. ACI 318M-14 25.2.1/25.2.2 (CODE_PROVISIONS_EVIDENCE.md A65, A66, DOĞRULANDI 2026-11-22): net aralık >= max(25 mm, db, 4/3 dagg), dagg = 20 mm;
'sıralar arası net 25 mm (A66); en çok iki sıra (bizim KARAR'ımız, ACI'den değil). Etkin d sıra ağırlık merkezinden hesaplanır (güvenli yön; İÇ+DIŞ HAKEM, otomatik mod): Ö2'den kasıtlı sapma (Ö2: sabit d = h - 60).
Public Class BeamLayout
    Public Rows, NBars As Integer
    Public Db, Shift As Double          'Shift: ağırlık merkezinin ilk sıra ağırlık merkezinden uzaklığı (mm)
    Public Fits As Boolean
    Public AsCap As Double              'iki sıraya sığan en büyük As (mm2), o b için
End Class

Public Module BarFit
    Public ReadOnly Dias As Double() = {12.0, 14.0, 16.0, 18.0, 20.0, 22.0, 25.0}
    Public Const Cover As Double = 40.0
    Public Const StirrupDia As Double = 10.0
    Public Const DAgg As Double = 20.0
    Public Const LayerNet As Double = 25.0
    Public Const CentroidBase As Double = 60.0        'Ö2 / Ö1 değeri (kapak 40 + etriye 10 + 10)

    Public Function MinNet(db As Double) As Double
        Return Math.Max(25.0, Math.Max(db, 4.0 / 3.0 * DAgg))
    End Function

    Public Function RowMax(b As Double, db As Double) As Integer
        Dim sn As Double = MinNet(db)
        Dim avail As Double = b - 2.0 * (Cover + StirrupDia)
        Return Math.Max(0, CInt(Math.Floor((avail + sn) / (db + sn) + 1.0E-9)))
    End Function

    Public Function Fit(b As Double, asReq As Double) As BeamLayout
        Dim r As New BeamLayout
        Dim cap As Double = 0.0
        For Each db In Dias : cap = Math.Max(cap, 2.0 * RowMax(b, db) * Math.PI * db * db / 4.0) : Next
        r.AsCap = cap
        For Each db In Dias
            Dim n As Integer = Math.Max(2, CInt(Math.Ceiling(asReq / (Math.PI * db * db / 4.0) - 1.0E-9)))
            If n <= RowMax(b, db) Then r.Rows = 1 : r.NBars = n : r.Db = db : r.Shift = 0.0 : r.Fits = True : Return r
        Next
        For Each db In Dias
            Dim n As Integer = Math.Max(3, CInt(Math.Ceiling(asReq / (Math.PI * db * db / 4.0) - 1.0E-9)))
            Dim nm As Integer = RowMax(b, db)
            If nm >= 1 AndAlso n <= 2 * nm Then
                r.Rows = 2 : r.NBars = n : r.Db = db : r.Fits = True
                r.Shift = (n - nm) / CDbl(n) * (db + LayerNet)
                Return r
            End If
        Next
        r.Rows = 2 : r.Fits = False : r.Db = 25.0 : r.NBars = 0 : r.Shift = 0.5 * (25.0 + LayerNet)
        Return r
    End Function
End Module

Public Class BeamResult3D
    Public Group As String
    Public B, H, Fc, DTop, DBot, DShear As Double
    Public MuTop, MuBot As Double              'N.mm zarf (tüm kombinasyonlar)
    Public MuTopG, MuBotG As Double            'yalnız rüzgârsız kombinasyonlar
    Public AsTop, AsBot, AsMin As Double
    Public LayTop, LayBot As BeamLayout
    Public EpsTOk, SectionOk As Boolean
    Public DcFlex As Double
    Public NtMax As Double
    Public G10 As Double                       'sığma: As / AsCap - 1 (en kötü yüz)
    Public ConvTop, ConvBot As Boolean         'DesignFace (d, sığma, As) yinelemesi yakınsadı mı (C-7); yakınsamazsa g10 ihlali sayılır (güvenli yön)
    Public WindGoverns As Boolean              'rüzgârlı kombinasyon kiriş moment zarfını belirliyor mu
    Public Governing As String
    Public Torsion As TorsionResult            'PCR-Ö3-T1: grup burulma zarfi tasarimi (Required = False ise ek donati yok)
    Public AlHalf As Double                    'her yuze eklenen burulma boyuna donatisi (mm2) = Al/2
End Class

Public Module BeamDesign3D
    Public Function GroupTension(a As Analysis3D, group As String) As Double
        Dim nt As Double = 0.0
        For ei As Integer = 0 To a.GrossFrame.Model.Elements.Count - 1
            If a.GrossFrame.Model.Elements(ei).Group <> group Then Continue For
            For ci As Integer = 0 To a.Combos.Count - 1
                For Each s In a.Station(ci)(ei) : nt = Math.Max(nt, s(0) * 1000.0) : Next
            Next
        Next
        Return nt
    End Function

    'tek yüz (üst/alt): d, sığma ve As yinelemesi. d yalnız azalır (monoton); son d, son yerleşimin gerçek d'si ile min alınır.
    'Public: birim testi (C-3). conv = yinelemenin sabit noktaya ulaşması (d yalnız azalır, <= 6 iterasyon); ulaşmazsa conv = False. req = sonsuz (kesit yetersiz) dönüşünde lay = Nothing, conv = True.
    Public Sub DesignFace(mu As Double, nt As Double, b As Double, h As Double, fc As Double, fib As BeamFibre, ByRef d As Double, ByRef asOut As Double, ByRef lay As BeamLayout, Optional ByRef conv As Boolean = True, Optional alHalf As Double = 0.0)
        Dim dd As Double = h - BarFit.CentroidBase
        asOut = 0.0 : lay = Nothing : conv = False
        For it As Integer = 0 To 5
            Dim req As Double = BeamDesignGravity.RequiredFace(mu, nt, b, h, dd, fc, fib, True)
            If Double.IsInfinity(req) Then asOut = req : d = dd : conv = True : Return
            Dim a As Double = Math.Max(req, AciBeam.MinAs(b, dd, fc, BeamDesignGravity.Fy)) + alHalf    'T1: + Al/2 (alHalf = 0 ise onceki davranis bit-bit)
            lay = BarFit.Fit(b, a)
            asOut = a
            Dim dn As Double = h - BarFit.CentroidBase - lay.Shift
            If dn >= dd - 0.001 Then conv = True : Exit For
            dd = dn
        Next
        d = Math.Min(dd, h - BarFit.CentroidBase - lay.Shift)
    End Sub

    Public Function DesignGroup(a As Analysis3D, group As String, b As Double, h As Double, fc As Double, fib As BeamFibre, Optional withAxial As Boolean = True) As BeamResult3D
        Dim r As New BeamResult3D With {.Group = group, .B = b, .H = h, .Fc = fc}
        Dim m = a.GrossFrame.Model
        For ei As Integer = 0 To m.Elements.Count - 1
            If m.Elements(ei).Group <> group Then Continue For
            For ci As Integer = 0 To a.Combos.Count - 1
                For Each s In a.Station(ci)(ei)
                    Dim m3 As Double = s(5) * 1.0E6
                    r.MuTop = Math.Max(r.MuTop, -m3) : r.MuBot = Math.Max(r.MuBot, m3)
                    If Not a.Combos(ci).HasWind Then r.MuTopG = Math.Max(r.MuTopG, -m3) : r.MuBotG = Math.Max(r.MuBotG, m3)
                Next
            Next
        Next
        r.WindGoverns = r.MuTop > r.MuTopG * (1.0 + 1.0E-9) OrElse r.MuBot > r.MuBotG * (1.0 + 1.0E-9)
        r.NtMax = If(withAxial, GroupTension(a, group), 0.0)
        r.Torsion = BeamTorsion.Design(b, h, fc, BeamTorsion.GroupEnvelope(a, group))
        r.AlHalf = If(r.Torsion.Required, 0.5 * r.Torsion.Al, 0.0)
        DesignFace(r.MuTop, r.NtMax, b, h, fc, fib, r.DTop, r.AsTop, r.LayTop, r.ConvTop, r.AlHalf)
        DesignFace(r.MuBot, r.NtMax, b, h, fc, fib, r.DBot, r.AsBot, r.LayBot, r.ConvBot, r.AlHalf)
        r.DShear = Math.Min(r.DTop, r.DBot)
        r.AsMin = AciBeam.MinAs(b, r.DShear, fc, BeamDesignGravity.Fy)
        r.SectionOk = Not (Double.IsInfinity(r.AsTop) OrElse Double.IsInfinity(r.AsBot))
        r.EpsTOk = False
        r.G10 = -1.0
        If r.SectionOk Then
            Dim et = Function(d As Double, as_ As Double) As Double
                         Dim asb As Double = BeamDesignGravity.BendingSteel(b, h, d, as_ - r.AlHalf, r.NtMax, fc, fib)
                         If asb <= 0.0 Then Return Double.PositiveInfinity
                         Return BeamDesignGravity.FlexFixed(b, h, d, asb, fc, fib).EpsT
                     End Function
            r.EpsTOk = et(r.DTop, r.AsTop) >= 0.004 AndAlso et(r.DBot, r.AsBot) >= 0.004
            r.DcFlex = Math.Max(BeamDesignGravity.FaceDc(r.MuTop, r.NtMax, b, h, r.DTop, r.AsTop - r.AlHalf, fc, fib), BeamDesignGravity.FaceDc(r.MuBot, r.NtMax, b, h, r.DBot, r.AsBot - r.AlHalf, fc, fib))
            r.G10 = Math.Max(r.AsTop / r.LayTop.AsCap, r.AsBot / r.LayBot.AsCap) - 1.0
            If Not (r.LayTop.Fits AndAlso r.LayBot.Fits AndAlso r.ConvTop AndAlso r.ConvBot) Then r.G10 = Math.Max(r.G10, 1.0E-6)
        Else
            r.DcFlex = Double.PositiveInfinity
        End If
        r.Governing = If(Not r.SectionOk, "section too small", If(Not r.EpsTOk, "epsT < 0.004", "ok"))
        Return r
    End Function
End Module

'---------------------------------------------------------------------------------------------------------------------------------------------
'Kiriş kesmesi (Ö2 BeamShearGravity kopyası; girdi: 3B istasyon kuvvetleri). Vu: uç yüzlerden d uzaklıkta (ACI 9.4.3.2).
Public Module BeamShear3D
    Public Const Phi As Double = 0.75
    Public Const Fyt As Double = 420.0

    Public Function ShearAt(a As Analysis3D, ci As Integer, ei As Integer, x As Double) As Double
        Dim xs = a.StationX(ei), st = a.Station(ci)(ei)
        If x <= xs(0) Then Return st(0)(1)
        For k As Integer = 0 To xs.Length - 2
            If x <= xs(k + 1) Then
                Dim t As Double = (x - xs(k)) / (xs(k + 1) - xs(k))
                Return st(k)(1) + t * (st(k + 1)(1) - st(k)(1))
            End If
        Next
        Return st(xs.Length - 1)(1)
    End Function

    Public Function DemandAtD(a As Analysis3D, group As String, d As Double) As Double
        Dim m = a.GrossFrame.Model, vu As Double = 0.0
        Dim dm As Double = d / 1000.0
        For ei As Integer = 0 To m.Elements.Count - 1
            If m.Elements(ei).Group <> group Then Continue For
            Dim xs = a.StationX(ei), lc As Double = xs(xs.Length - 1)
            For ci As Integer = 0 To a.Combos.Count - 1
                Dim v1 As Double = Math.Abs(ShearAt(a, ci, ei, Math.Min(dm, 0.5 * lc)))
                Dim v2 As Double = Math.Abs(ShearAt(a, ci, ei, Math.Max(lc - dm, 0.5 * lc)))
                vu = Math.Max(vu, Math.Max(v1, v2) * 1000.0)
            Next
        Next
        Return vu
    End Function

    Public Function Design(a As Analysis3D, r As BeamResult3D, fib As BeamFibre, model As IBeamShear) As BeamShearGravityResult
        Dim o As New BeamShearGravityResult With {.Group = r.Group}
        Dim d As Double = r.DShear
        o.Vu = DemandAtD(a, r.Group, d)
        o.AxialFactor = Math.Max(0.0, 1.0 - r.NtMax / (3.5 * r.B * r.H))
        Dim vc0 As Double = AciBeam.Vc(r.B, d, r.Fc)
        Dim dVcAxial As Double = vc0 - vc0 * o.AxialFactor
        o.VcPlain = vc0 * o.AxialFactor
        o.Vcf = model.ConcreteShear(r.B, d, r.Fc, r.AsTop, r.AsBot, fib) - dVcAxial
        o.DeltaVF = o.Vcf - o.VcPlain
        o.RatioVcf = o.Vcf / o.VcPlain
        o.FibreValid = FibreShearCommon.FibreValid(fib)
        Dim vsReq As Double = Math.Max(o.Vu / Phi - o.Vcf, 0.0)
        Dim avsStrength As Double = vsReq / (Fyt * d)
        Dim tors As Boolean = r.Torsion IsNot Nothing AndAlso r.Torsion.Required
        Dim atTwo As Double = If(tors, 2.0 * r.Torsion.AtPerSReq, 0.0)      'T1: (Av + 2 At)/s, 9.6.4.2; At/s = talep (ETABS CFD-ACI-318-14 s.3-50: Av arttirilir, 0,175 bw/fyt yalniz Al,min icin)
        o.AvMinApplied = o.Vu > 0.5 * Phi * o.VcPlain OrElse tors
        Dim avsMin As Double = If(o.AvMinApplied, AciBeam.AvMinPerS(r.B, r.Fc, Fyt), 0.0)
        If tors Then avsStrength += atTwo
        o.AvPerS = Math.Max(avsStrength, avsMin)
        o.AvSStrength = avsStrength : o.AvSMin = avsMin
        Dim av As Double = 2.0 * Math.PI * BarFit.StirrupDia * BarFit.StirrupDia / 4.0
        Dim sMax As Double = AciBeam.MaxStirrupSpacing(vsReq, r.B, d, r.Fc)
        If tors Then sMax = Math.Min(sMax, r.Torsion.SMaxTorsion)         'T1-EK: 9.7.6.3.3
        o.SMax = sMax
        o.S = If(o.AvPerS > 0.0, Math.Min(av / o.AvPerS, sMax), sMax)
        o.AvSProvided = av / o.S
        If o.AvPerS <= 0.0 Then
            o.StirrupGov = "smax-nominal"
        ElseIf av / o.AvPerS >= sMax Then
            o.StirrupGov = If(avsStrength >= avsMin, "smax(Av/s by strength)", "smax(Av/s by Avmin)")
        ElseIf avsStrength >= avsMin Then
            o.StirrupGov = "strength"
        Else
            o.StirrupGov = "Avmin"
        End If
        Dim vsProv As Double = Math.Min(av * Fyt * d / o.S, AciBeam.VsMax(r.B, d, r.Fc))
        If tors Then vsProv = Math.Min(Math.Max(av / o.S - atTwo, 0.0) * Fyt * d, AciBeam.VsMax(r.B, d, r.Fc))    'etriyenin burulmaya ayrilan kismi kesmeden dusulur
        o.DcShear = o.Vu / (Phi * (o.Vcf + vsProv))
        o.G_Crush = vsReq / AciBeam.VsMax(r.B, d, r.Fc) - 1.0
        If tors Then o.G_Crush = Math.Max(o.G_Crush, BeamTorsion.CombinedG(r.Torsion, o.Vu, o.VcPlain, r.B, d, r.Fc))   'T1: 22.7.7.1 (Vu ve Tu zarf-zarf: muhafazakar)
        o.Governing = If(o.G_Crush > 0.0, "Vs > 0.66 sqrt(f'c) bw d", If(o.S < 50.0, "stirrup spacing < 50 mm", "ok"))
        Return o
    End Function
End Module

'---------------------------------------------------------------------------------------------------------------------------------------------
'Kat stabilitesi, ACI 318M-14 6.6.4.4.1: Q = Sum Pu Delta_o / (Vus lc), x ve y yönünde ayrı; çatlamış model (kolon 0,70 Ig, kiriş 0,35 Ig), kat başına birim yanal yük (HX/HY).
'Sway kat (Q > 0,05) KARAR (C-1 düzeltmesi, 2026-11-22; önceki "tüm moment x dS" kuralı kaldırıldı, iç/dış hakem C-1/D-2): M = M_ns + dS M_s (ACI 6.6.4.6.1), M_s = kombinasyondaki RÜZGÂR teriminin kolon uç momenti
'(Analysis3D.SwayPart), M_ns = kalan; rüzgârsız (gravite) kombinasyonlarda M_s = 0 (desen asimetrisinin sway'i beyan edilir, büyütülmez); sway katta dns muafiyetsiz (PCR-22). Q kat başına birim yük (HX/HY), 0,05 eşiği SÜREKSİZDİR (C-2).
'ds <= 1,5 (Q <= 1/3) kısıt g7. ACI 6.7 ikinci mertebe elastik (P-Delta) alternatifi DEĞERLENDİRİLDİ, seçilmedi: Spec §12 (viii) gerekçe.
Public Class StoreyStability3D
    Public QX, QY As Double()
    Public NonSwayX, NonSwayY As Boolean()
    Public DeltaSX, DeltaSY As Double()
    Public SumPu As Double()
    Public QMaxAll As Double                    'tüm katlar, x ve y, en büyük Q
    Public SwayCount As Integer                 'sway sınıflı (kat, yön) sayısı (Q > 0,05)
    Public NearThreshold As Boolean             '|Q - 0,05| <= 0,005 olan en az bir (kat, yön): süreksizlik bölgesi (C-2)
    Public DriftTopX, DriftTopY As Double       'mm, servis 1,0D + 1,0W, 1,4 x çatlamış I (<= Ig): g9 RAPOR (A28 6.6.3.2.2, KISMEN)
    Public DriftRatioMax As Double              'Delta_top / H_toplam, en büyük
End Class

Public Module Stability3D
    Public Const QLimit As Double = 0.05
    Public Const QMaxMethodA As Double = 1.0 / 3.0
    Public Const DriftLimitRatio As Double = 1.0 / 500.0      'rapor eşiği (VARSAYIM, ön kayıtlı)

    Public Const QBand As Double = 0.005

    'classOverride (yalnız C-2/C-9 duyarlılık ölçümü): 0 normal; 1 = tüm katlar non-sway; 2 = tüm katlar sway (dS = 1/(1-Q))
    Public Function Assess(a As Analysis3D, Optional spec As FrameSpec3D = Nothing, Optional classOverride As Integer = 0) As StoreyStability3D
        Dim s As New StoreyStability3D
        Dim sp = a.Spec
        Dim n As Integer = sp.NStory
        ReDim s.QX(n) : ReDim s.QY(n) : ReDim s.NonSwayX(n) : ReDim s.NonSwayY(n) : ReDim s.DeltaSX(n) : ReDim s.DeltaSY(n) : ReDim s.SumPu(n)
        Dim fm = a.CrackFrame, R = a.RC
        Dim pHX As Integer = fm.Model.PatternIndex("HX"), pHY As Integer = fm.Model.PatternIndex("HY")
        Dim avgX(n) As Double, avgY(n) As Double
        For lev As Integer = 0 To n
            For j As Integer = 0 To sp.NyBays
                For i As Integer = 0 To sp.NxBays
                    avgX(lev) += R.U(pHX)(fm.NodeAt(i, j, lev) * 6) / ((sp.NxBays + 1) * (sp.NyBays + 1))
                    avgY(lev) += R.U(pHY)(fm.NodeAt(i, j, lev) * 6 + 1) / ((sp.NxBays + 1) * (sp.NyBays + 1))
                Next
            Next
        Next
        For k As Integer = 1 To n
            Dim sumP As Double = 0.0
            For ci As Integer = 0 To a.Combos.Count - 1
                Dim tot As Double = 0.0
                Dim fmc = a.FrameOf(a.Combos(ci))
                For ei As Integer = 0 To fmc.Model.Elements.Count - 1
                    If fmc.IsColumn(ei) AndAlso fmc.Model.Elements(ei).Story = k Then tot += a.Face(ci)(ei)(0)
                Next
                sumP = Math.Max(sumP, tot)
            Next
            s.SumPu(k) = sumP
            Dim vus As Double = n - k + 1.0
            s.QX(k) = sumP * Math.Abs(avgX(k) - avgX(k - 1)) / (vus * sp.StoryH)
            s.QY(k) = sumP * Math.Abs(avgY(k) - avgY(k - 1)) / (vus * sp.StoryH)
        Next
        For k As Integer = 0 To n
            s.NonSwayX(k) = If(classOverride = 1, True, If(classOverride = 2 AndAlso k > 0, False, s.QX(k) <= QLimit))
            s.NonSwayY(k) = If(classOverride = 1, True, If(classOverride = 2 AndAlso k > 0, False, s.QY(k) <= QLimit))
            s.DeltaSX(k) = If(s.NonSwayX(k), 1.0, If(s.QX(k) >= 1.0, Double.PositiveInfinity, Math.Max(1.0 / (1.0 - s.QX(k)), 1.0)))
            s.DeltaSY(k) = If(s.NonSwayY(k), 1.0, If(s.QY(k) >= 1.0, Double.PositiveInfinity, Math.Max(1.0 / (1.0 - s.QY(k)), 1.0)))
            If k > 0 Then
                s.QMaxAll = Math.Max(s.QMaxAll, Math.Max(s.QX(k), s.QY(k)))
                If s.QX(k) > QLimit Then s.SwayCount += 1
                If s.QY(k) > QLimit Then s.SwayCount += 1
                If Math.Abs(s.QX(k) - QLimit) <= QBand OrElse Math.Abs(s.QY(k) - QLimit) <= QBand Then s.NearThreshold = True
            End If
        Next
        Return s
    End Function

    'g9 raporu: servis 1,0D + 1,0W, 1,4 x çatlamış I (<= Ig): kolon 0,98, kiriş 0,49 (A28, KISMEN)
    Public Sub ServiceDrift(spec As FrameSpec3D, defs As Dictionary(Of String, RcSectionDef), s As StoreyStability3D)
        Dim fm = RcFrameBuilder3D.Build(spec, RcCombos3D.MakeSections(spec, defs, True, Math.Min(1.0, 1.4 * RcCombos3D.CrackColumn), Math.Min(1.0, 1.4 * RcCombos3D.CrackBeam)))
        Dim r = New FemStatic(fm.Model).Solve()
        If r.Failed Then Throw New InvalidOperationException("Ex3 drift model: " & r.Message)
        Dim m = fm.Model
        Dim pSW As Integer = m.PatternIndex("SW"), pWX As Integer = m.PatternIndex("WX"), pWY As Integer = m.PatternIndex("WY")
        Dim nn As Integer = (spec.NxBays + 1) * (spec.NyBays + 1)
        Dim ux As Double = 0.0, uy As Double = 0.0
        For j As Integer = 0 To spec.NyBays
            For i As Integer = 0 To spec.NxBays
                Dim nd As Integer = fm.NodeAt(i, j, spec.NStory)
                Dim gx As Double = 0.0, gy As Double = 0.0
                gx = r.U(pSW)(nd * 6) + r.U(pWX)(nd * 6)
                For f As Integer = 1 To spec.NStory : gx += r.U(m.PatternIndex("G" & f))(nd * 6) : Next
                gy = r.U(pSW)(nd * 6 + 1) + r.U(pWY)(nd * 6 + 1)
                For f As Integer = 1 To spec.NStory : gy += r.U(m.PatternIndex("G" & f))(nd * 6 + 1) : Next
                ux += gx / nn : uy += gy / nn
            Next
        Next
        s.DriftTopX = Math.Abs(ux) * 1000.0 : s.DriftTopY = Math.Abs(uy) * 1000.0
        s.DriftRatioMax = Math.Max(s.DriftTopX, s.DriftTopY) / (spec.NStory * spec.StoryH * 1000.0)
    End Sub
End Module

'---------------------------------------------------------------------------------------------------------------------------------------------
'Kolon kontrolü: iki eksenli radyal D/C (ColCurve; çekme dalı dahil), e_min her eksende ayrı (15,24 + 0,03h mm; ACI 6.6.4.5.4, A58 DOĞRULANDI), dns (6.6.4.5), 6.2.6 oranı, bağlar.
'b = Y boyutu, h = X boyutu (Ex3Axes). M3 (XZ düzlemi) derinlik h, M2 (YZ düzlemi) derinlik b. Uç kuvvet dizini: M2 = 4/10, M3 = 5/11, V2 = 1/7, V3 = 2/8.
Public Class ColumnResult3D
    Public Group As String
    Public B, H, Fc, Rho, BarDia As Double
    Public NBars As Integer
    Public AsTotal As Double
    Public DcrMax, DcrMaxG, DcrMaxW As Double
    Public NdMax, NdMin As Double
    Public G_RhoLow, G_RhoHigh As Double
    Public Vu2, Vu3, Vc2, Vc3, S As Double
    Public Legs(1) As Integer
    Public TieLenPerSet As Double
    Public G_Crush As Double
    Public LuMin, LuMax As Double
    Public Ratio626 As Double
    Public Delta3Max, Delta2Max, DeltaSMax As Double
    Public AnySway As Boolean
    Public G10 As Double                       'boyuna donatı net aralığı (ACI 25.2.3, A67)
    Public Governing As String
End Class

Public Module ColumnCheck3D
    'V2f (KOPYA, Ex3ModelT2N): NoNonSwayExemption=True -> non-sway kolonda ACI 6.2.5 narinlik muafiyeti UYGULANMAZ (delta_ns her kolonda; ETABS CFD-ACI-318-14 s.3-13 davranisi). Varsayilan False = T2 ile birebir.
    Public NoNonSwayExemption As Boolean = False
    Public Const Fy As Double = 420.0
    Public Const Fyt As Double = 420.0
    Public Const Phi As Double = 0.75
    Public Const TieDia As Double = 10.0
    Public Const TieCover As Double = 45.0
    Public Const Cover As Double = 60.0
    Public Const ColNetMin As Double = 40.0     'ACI 25.2.3 (A67, DOĞRULANDI): net aralık >= max(40 mm, 1,5 db, 4/3 dagg)
    Public Const Ratio626Limit As Double = 1.4

    Private Function HalfBeamDepth(fm As FrameModel3D, node As Integer, level As Integer) As Double
        If level < 1 Then Return 0.0
        Dim best As Double = 0.0
        For ej As Integer = 0 To fm.Model.Elements.Count - 1
            If fm.IsColumn(ej) Then Continue For
            Dim e = fm.Model.Elements(ej)
            If e.Story <> level Then Continue For
            If e.NI = node OrElse e.NJ = node Then best = Math.Max(best, e.Section.Depth)
        Next
        Return best / 2.0
    End Function

    'net yükseklik lu (m): Ö2 PCR-21 kuralı (rijit bölge yok; lu = L - h_b(alt)/2 - h_b(üst)/2)
    Public Function ClearHeight(fm As FrameModel3D, ei As Integer) As Double
        Dim e = fm.Model.Elements(ei)
        Return e.Length - HalfBeamDepth(fm, e.NI, e.Story - 1) - HalfBeamDepth(fm, e.NJ, e.Story)
    End Function

    'ACI 6.6.4.6.1: M = M_ns + dS M_s (işaretli uç momentleri; mTotal = M_ns + M_s). Ms = 0 ise dS uygulanmaz (dS sonsuz olsa da).
    Public Function SwayMoment(mTotal As Double, mSway As Double, dS As Double) As Double
        If mSway = 0.0 Then Return Math.Abs(mTotal)
        If Double.IsInfinity(dS) Then Return Double.PositiveInfinity
        Return Math.Abs(mTotal - mSway + dS * mSway)
    End Function

    'swayRule: 0 = AYRIŞTIRILMIŞ (ana; M_ns + dS M_s, yukarıda), 1 = ESKİ (tüm moment x dS x dns; yalnız C-1 karşılaştırma ölçümü), 2 = dS KAPALI (dS = 1, dns sway-kat kuralıyla; ETABS P-Delta eşleme seçeneği, C-9)
    Public Function CheckGroup(a As Analysis3D, group As String, b As Double, h As Double, fc As Double, rho As Double, dia As Double, withTies As Boolean, stab As StoreyStability3D, Optional swayRule As Integer = 0) As ColumnResult3D
        Dim r As New ColumnResult3D With {.Group = group, .B = b, .H = h, .Fc = fc, .Rho = rho, .BarDia = dia, .LuMin = Double.MaxValue, .Ratio626 = 1.0, .Delta3Max = 1.0, .Delta2Max = 1.0, .DeltaSMax = 1.0}
        r.NBars = ColumnDesign.BarCount(b, h, rho, dia)
        r.AsTotal = r.NBars * Math.PI * dia * dia / 4.0
        Dim sx = ColumnDesign.MakeSection(b, h, fc, r.NBars, dia)                 'M3: derinlik h (X)
        Dim sy = ColumnDesign.MakeSection(h, b, fc, r.NBars, dia, False, True)    'M2: derinlik b (Y)
        Dim cvx As New ColumnDesign.ColCurve(sx), cvy As New ColumnDesign.ColCurve(sy)
        Dim m = a.GrossFrame.Model
        Dim ndMin As Double = Double.MaxValue
        For ei As Integer = 0 To m.Elements.Count - 1
            Dim el = m.Elements(ei)
            If el.Group <> group Then Continue For
            Dim lu As Double = ClearHeight(a.GrossFrame, ei) * 1000.0
            r.LuMin = Math.Min(r.LuMin, lu) : r.LuMax = Math.Max(r.LuMax, lu)
            Dim nsX As Boolean = stab Is Nothing OrElse stab.NonSwayX(el.Story), nsY As Boolean = stab Is Nothing OrElse stab.NonSwayY(el.Story)
            Dim dSx As Double = If(nsX, 1.0, stab.DeltaSX(el.Story)), dSy As Double = If(nsY, 1.0, stab.DeltaSY(el.Story))
            If Not nsX OrElse Not nsY Then r.AnySway = True : r.DeltaSMax = Math.Max(r.DeltaSMax, Math.Max(dSx, dSy))
            For ci As Integer = 0 To a.Combos.Count - 1
                Dim f = a.Face(ci)(ei)
                Dim fsw = a.SwayPart(ci)(ei)
                Dim sus As Double = a.Sustained(ci)(ei) * 1000.0
                r.Vu2 = Math.Max(r.Vu2, Math.Max(Math.Abs(f(1)), Math.Abs(f(7))) * 1000.0)
                r.Vu3 = Math.Max(r.Vu3, Math.Max(Math.Abs(f(2)), Math.Abs(f(8))) * 1000.0)
                For endI As Integer = 0 To 1
                    Dim i3 As Integer = If(endI = 0, 5, 11), i2 As Integer = If(endI = 0, 4, 10)
                    Dim pu As Double = If(endI = 0, f(0), -f(6)) * 1000.0
                    Dim m2 As Double = Math.Abs(f(i2)) * 1.0E6
                    Dim m3 As Double = Math.Abs(f(i3)) * 1.0E6
                    r.NdMax = Math.Max(r.NdMax, pu) : ndMin = Math.Min(ndMin, pu)
                    Dim beta As Double = If(pu > 0.0, Math.Abs(sus) / pu, 0.0)
                    Dim d3 As Double, m3use As Double, d2 As Double, m2use As Double
                    Dim ms3 As Double = fsw(i3) * 1.0E6, ms2 As Double = fsw(i2) * 1.0E6        'M_s (işaretli, N.mm)
                    If nsX Then
                        d3 = If(NoNonSwayExemption, ColumnDesignGravity.DeltaNsNoExemption(fc, h, b, lu, pu, beta), ColumnDesignGravity.DeltaNsNonSway(fc, h, b, lu, pu, beta, -f(5) * 1.0E6, f(11) * 1.0E6)) : m3use = m3
                    Else
                        d3 = If(Double.IsInfinity(dSx), Double.PositiveInfinity, ColumnDesignGravity.DeltaNsNoExemption(fc, h, b, lu, pu, beta))
                        If swayRule = 1 Then
                            m3use = If(Double.IsInfinity(dSx), Double.PositiveInfinity, dSx * m3)
                        ElseIf swayRule = 2 Then
                            m3use = m3
                        Else
                            m3use = SwayMoment(f(i3) * 1.0E6, ms3, dSx)
                        End If
                    End If
                    If nsY Then
                        d2 = If(NoNonSwayExemption, ColumnDesignGravity.DeltaNsNoExemption(fc, b, h, lu, pu, beta), ColumnDesignGravity.DeltaNsNonSway(fc, b, h, lu, pu, beta, -f(4) * 1.0E6, f(10) * 1.0E6)) : m2use = m2
                    Else
                        d2 = If(Double.IsInfinity(dSy), Double.PositiveInfinity, ColumnDesignGravity.DeltaNsNoExemption(fc, b, h, lu, pu, beta))
                        If swayRule = 1 Then
                            m2use = If(Double.IsInfinity(dSy), Double.PositiveInfinity, dSy * m2)
                        ElseIf swayRule = 2 Then
                            m2use = m2
                        Else
                            m2use = SwayMoment(f(i2) * 1.0E6, ms2, dSy)
                        End If
                    End If
                    r.Delta3Max = Math.Max(r.Delta3Max, d3) : r.Delta2Max = Math.Max(r.Delta2Max, d2)
                    Dim dcr As Double
                    If Double.IsInfinity(m3use) OrElse Double.IsInfinity(m2use) Then
                        dcr = ColumnDesign.DcrCap
                    Else
                        dcr = ColumnDesign.DcrWithEffects(cvx, cvy, pu, m3use, m2use, d3, d2)
                    End If
                    r.DcrMax = Math.Max(r.DcrMax, dcr)
                    If a.Combos(ci).HasWind Then r.DcrMaxW = Math.Max(r.DcrMaxW, dcr) Else r.DcrMaxG = Math.Max(r.DcrMaxG, dcr)
                    Dim e3 As Double = If(pu > 0.0, pu * (ColumnDesign.EminBase + 0.03 * h), 0.0), e2 As Double = If(pu > 0.0, pu * (ColumnDesign.EminBase + 0.03 * b), 0.0)
                    Dim rin As Double = If(Double.IsInfinity(m3use), ColumnDesignGravity.RatioCap, ColumnDesignGravity.Ratio626Of(d3, m3, m3use, e3))
                    Dim rout As Double = If(Double.IsInfinity(m2use), ColumnDesignGravity.RatioCap, ColumnDesignGravity.Ratio626Of(d2, m2, m2use, e2))
                    r.Ratio626 = Math.Max(r.Ratio626, Math.Max(rin, rout))
                Next
            Next
        Next
        If r.LuMin = Double.MaxValue Then r.LuMin = 0.0
        r.NdMin = If(ndMin = Double.MaxValue, 0.0, ndMin)
        Dim actual As Double = r.AsTotal / (b * h)
        r.G_RhoLow = 0.01 / actual - 1.0
        r.G_RhoHigh = actual / 0.04 - 1.0
        'g10 kolon: net aralık (bar merkezleri arası - çap) kenar boyunca
        Dim nB As Integer, nH As Integer
        ColumnDesign.PerimeterCounts(b, h, r.NBars, nB, nH)
        Dim cB As Double = If(nB > 1, (b - 2.0 * Cover) / (nB - 1), Double.MaxValue), cH As Double = If(nH > 1, (h - 2.0 * Cover) / (nH - 1), Double.MaxValue)
        Dim net As Double = Math.Min(cB, cH) - dia
        r.G10 = Math.Max(ColNetMin, 1.5 * dia) / Math.Max(net, 1.0) - 1.0
        If withTies Then Ties(r)
        r.Governing = If(r.DcrMax > 1.0, "D/C > 1", If(r.Ratio626 > Ratio626Limit, "2nd-order M > 1.4 x 1st-order (ACI 6.2.6)", If(r.G_RhoHigh > 0.0, "rho > 4 %", If(r.G_Crush > 0.0, "Vs > 0.66 sqrt(f'c) b d", "ok"))))
        Return r
    End Function

    'Bağlar (Ö2 kopyası; iki yön): V2 (X doğrultusu, bw = B, d = H - cover) ve V3 (bw = H, d = B - cover); daha sıkı aralık geçerli.
    Private Sub Ties(r As ColumnResult3D)
        Dim nB As Integer, nH As Integer
        ColumnDesign.PerimeterCounts(r.B, r.H, r.NBars, nB, nH)
        r.Legs(0) = Math.Max(2, nB) : r.Legs(1) = Math.Max(2, nH)
        Dim ag As Double = r.B * r.H
        Dim vcF = Function(bw As Double, dEff As Double) As Double
                      If r.NdMin >= 0.0 Then Return 0.17 * (1.0 + r.NdMin / (14.0 * ag)) * Math.Sqrt(r.Fc) * bw * dEff
                      Return Math.Max(0.0, 0.17 * (1.0 + r.NdMin / (3.5 * ag)) * Math.Sqrt(r.Fc) * bw * dEff)
                  End Function
        Dim sLimBase As Double = Math.Min(Math.Min(16.0 * r.BarDia, 48.0 * TieDia), Math.Min(r.B, r.H))
        Dim sBest As Double = sLimBase, crush As Double = -1.0
        For tdir As Integer = 0 To 1
            Dim bw As Double = If(tdir = 0, r.B, r.H), dEff As Double = If(tdir = 0, r.H, r.B) - Cover
            Dim vu As Double = If(tdir = 0, r.Vu2, r.Vu3)
            Dim vc As Double = vcF(bw, dEff)
            If tdir = 0 Then r.Vc2 = vc Else r.Vc3 = vc
            Dim vsReq As Double = Math.Max(vu / Phi - vc, 0.0)
            Dim avPerS As Double = vsReq / (Fyt * dEff)
            Dim shearReinf As Boolean = vu > 0.5 * Phi * vc
            If shearReinf Then avPerS = Math.Max(avPerS, AciBeam.AvMinPerS(bw, r.Fc, Fyt))
            Dim sLim As Double = sLimBase
            If shearReinf Then sLim = Math.Min(sLim, AciBeam.MaxStirrupSpacing(vsReq, bw, dEff, r.Fc))
            Dim av As Double = r.Legs(tdir) * Math.PI * TieDia * TieDia / 4.0
            Dim s As Double = If(avPerS > 0.0, Math.Min(sLim, av / avPerS), sLim)
            sBest = Math.Min(sBest, s)
            crush = Math.Max(crush, vsReq / AciBeam.VsMax(bw, dEff, r.Fc) - 1.0)
        Next
        r.S = sBest : r.G_Crush = crush
        r.TieLenPerSet = r.Legs(0) * (r.H - 2.0 * TieCover) + r.Legs(1) * (r.B - 2.0 * TieCover) + 2.0 * 12.0 * TieDia
    End Sub
End Module

'---------------------------------------------------------------------------------------------------------------------------------------------
'Sehim (ACI 24.2, Tablo 24.2.2 l/480): ACI 6.4 desenli L (panel durumları), kiriş GRUBU başına tek Ie/Ig = grup içi tüm D+L durumlarında en küçük (PCR-26b "Ie env", 3B).
'dAfter = xi dD + dL, xi = 2,0; D durumu D-Ie modeli, D+L durumları zarf-Ie modeli. Orta nokta sehim KİRİŞİN KENDİ UÇ DÜĞÜMLERİNİ BİRLEŞTİREN KORDA GÖRE hesaplanır (kolon kısalması / uç düşey ötelenme farkı dahil DEĞİL; spec §5.3 ile tutarlı, C-8).
'Tanım "B" (Ö2 ile aynı, Ö2 V3 §11): uç dönmeleri Timoshenko FEM'den (As = 5/6 A; dönmelerde kesme etkisi VAR), sabit uçlu yük terimi Euler (EI), açıklık-içi kesme terimi (w L2/8 G As) YOK. Yani "kesme deformasyonsuz" TAM değil: "açıklık-içi kesme terimsiz".
'Sabit uçlu yükleme terimi: orta nokta = integral w(x) g(x) dx / EI, g(a) = a^2 (3L - 4a) / 48 (a = uca en yakın mesafe) (D-9 A trapez/üçgen için tam).
Public Module Deflection3D
    Public Const Xi As Double = 2.0
    Private ReadOnly UCache As New Dictionary(Of String, Double)

    Private Function ProfileValue(pieces As List(Of LoadPiece), L As Double, x As Double) As Double
        Dim t As Double = x / L
        For Each pc In pieces
            If t <= pc.X2 + 1.0E-12 Then
                If pc.X2 - pc.X1 < 1.0E-12 Then Return pc.V2
                Return pc.V1 + (t - pc.X1) / (pc.X2 - pc.X1) * (pc.V2 - pc.V1)
            End If
        Next
        Return 0.0
    End Function

    'q = 1 kN/m2 için sabit uçlu orta nokta çökmesi x EI (kN m3): U / EI = çökme (m)
    Public Function UFix(lb As Double, lo As Double) As Double
        Dim key As String = lb.ToString("R") & "_" & lo.ToString("R")
        Dim v As Double
        SyncLock UCache
            If UCache.TryGetValue(key, v) Then Return v
        End SyncLock
        Dim pieces = RcFrameBuilder3D.ProfilePieces(lb, lo)
        Dim n As Integer = 2000
        Dim s As Double = 0.0
        For i As Integer = 0 To n - 1
            Dim x As Double = (i + 0.5) * lb / n
            Dim aa As Double = Math.Min(x, lb - x)
            s += ProfileValue(pieces, lb, x) * aa * aa * (3.0 * lb - 4.0 * aa) / 48.0 * (lb / n)
        Next
        SyncLock UCache
            UCache(key) = s
        End SyncLock
        Return s
    End Function

    'kirişin (ei) panel ile komşuluğu: panel p, kat f
    Public Function Adjacent(fm As FrameModel3D, ei As Integer, panel As Integer, floor As Integer) As Boolean
        Dim e = fm.Model.Elements(ei)
        If e.Story <> floor Then Return False
        Dim pi As Integer = panel Mod fm.Spec.NxBays, pj As Integer = panel \ fm.Spec.NxBays
        Dim k = fm.Kind(ei)
        If k = 1 Then
            Dim bay As Integer = fm.Pos1(ei), line As Integer = fm.Pos2(ei)
            Return pi = bay AndAlso (pj = line - 1 OrElse pj = line)
        Else
            Dim line As Integer = fm.Pos1(ei), bay As Integer = fm.Pos2(ei)
            Return pj = bay AndAlso (pi = line - 1 OrElse pi = line)
        End If
    End Function

    Public Function Ie3(b As Double, h As Double, d As Double, as_ As Double, fc As Double, ma As Double) As Double
        Return Deflection2D.Ie(b, h, d, as_, fc, ma)
    End Function

    'servis momentleri (kN m) -> zarf Ie/Ig oranı (grup)
    Private Function RatioOf(a As Analysis3D, g As String, br As BeamResult3D, factors As Dictionary(Of String, Double)) As Double
        Dim m = a.GrossFrame.Model
        Dim neg As Double = 0.0, pos As Double = 0.0
        For ei As Integer = 0 To m.Elements.Count - 1
            If m.Elements(ei).Group <> g Then Continue For
            Dim ns As Integer = a.StationX(ei).Length
            Dim mm(ns - 1) As Double
            For Each t In factors
                Dim ps = a.PatStations(True, t.Key, ei)
                For j As Integer = 0 To ns - 1 : mm(j) += t.Value * ps(j)(5) : Next
            Next
            For j As Integer = 0 To ns - 1 : neg = Math.Max(neg, -mm(j)) : pos = Math.Max(pos, mm(j)) : Next
        Next
        Dim ig As Double = br.B * br.H ^ 3 / 12.0
        Return 0.5 * (Ie3(br.B, br.H, br.DTop, br.AsTop, br.Fc, neg * 1.0E6) + Ie3(br.B, br.H, br.DBot, br.AsBot, br.Fc, pos * 1.0E6)) / ig
    End Function

    Public Function ServiceModel(spec As FrameSpec3D, d As Ex3Design, ratio As Dictionary(Of String, Double), ByRef fm As FrameModel3D) As StaticResults
        Dim secs As New Dictionary(Of String, FemSection)
        For Each kv In d.Columns : secs(kv.Key) = Ex3Torsion.MakeSection(kv.Key, kv.Value.B, kv.Value.H, kv.Value.Fc, spec.ConcreteUnitWeight, 1.0) : Next
        For Each kv In d.Beams : secs(kv.Key) = Ex3Torsion.MakeSection(kv.Key, kv.Value.B, kv.Value.H, kv.Value.Fc, spec.ConcreteUnitWeight, ratio(kv.Key)) : Next
        fm = RcFrameBuilder3D.Build(spec, secs)
        Return New FemStatic(fm.Model).Solve()
    End Function

    'faktörlü desen birleşimi için kiriş orta nokta çökmesi (mm, aşağı +); EI = Ec Ig ratio
    Public Function MidDeflection(fm As FrameModel3D, R As StaticResults, ei As Integer, factors As Dictionary(Of String, Double), eiKnm2 As Double, spec As FrameSpec3D) As Double
        Dim e = fm.Model.Elements(ei)
        Dim L As Double = e.Length
        Dim sl As Double = 0.0, fix As Double = 0.0
        For Each t In factors
            Dim p As Integer = fm.Model.PatternIndex(t.Key)
            Dim thI As Double, thJ As Double
            If fm.Kind(ei) = 1 Then
                thI = -R.U(p)(e.NI * 6 + 4) : thJ = -R.U(p)(e.NJ * 6 + 4)
            Else
                thI = R.U(p)(e.NI * 6 + 3) : thJ = R.U(p)(e.NJ * 6 + 3)
            End If
            sl += t.Value * L / 8.0 * (thI - thJ)
            Dim nm As String = t.Key
            If nm = "SW" Then
                fix += t.Value * (spec.ConcreteUnitWeight * e.Section.A) * L ^ 4 / 384.0
            ElseIf nm.StartsWith("G") Then
                Dim f As Integer = Integer.Parse(nm.Substring(1))
                If e.Story = f Then fix += t.Value * fm.Dval(f) * PanelsFix(fm, ei, f, Nothing)
            ElseIf nm.StartsWith("QP") Then
                Dim us As Integer = nm.IndexOf("_"c)
                Dim pnl As Integer = Integer.Parse(nm.Substring(2, us - 2)), f As Integer = Integer.Parse(nm.Substring(us + 1))
                If Adjacent(fm, ei, pnl, f) Then fix += t.Value * UFixOf(fm, ei)
            End If
        Next
        Return (fix / eiKnm2 - sl) * 1000.0
    End Function

    Private Function UFixOf(fm As FrameModel3D, ei As Integer) As Double
        Dim sp = fm.Spec
        Return If(fm.Kind(ei) = 1, UFix(sp.Lx, sp.Ly), UFix(sp.Ly, sp.Lx))
    End Function

    'G<f> deseni = tüm panellerde birim yük (komşu panel sayısı kadar) x Dval
    Private Function PanelsFix(fm As FrameModel3D, ei As Integer, floor As Integer, dummy As Object) As Double
        Dim cnt As Integer = 0
        For p As Integer = 0 To fm.NPanels - 1
            If Adjacent(fm, ei, p, floor) Then cnt += 1
        Next
        Return cnt * UFixOf(fm, ei)
    End Function

    'her kiriş elemanı için en kötü dAfter / (L/480) (model sırasıyla; yalnız kirişler)
    Public Function PatternedEnvelope(spec As FrameSpec3D, d As Ex3Design, a As Analysis3D, br As Dictionary(Of String, BeamResult3D)) As List(Of Double)
        Dim gm = a.GrossFrame
        Dim m = gm.Model
        Dim dNames = RcCombos3D.DNames(spec)
        Dim dF As New Dictionary(Of String, Double)
        For Each n In dNames : dF(n) = 1.0 : Next
        Dim cases As New List(Of Dictionary(Of String, Double))
        For Each lc In RcCombos3D.LiveCases(gm)
            Dim f As New Dictionary(Of String, Double)(dF)
            For Each kv In lc.Item2
                For Each p In kv.Value : f(gm.QPName(p, kv.Key)) = gm.Lval(kv.Key) : Next
            Next
            cases.Add(f)
        Next
        Dim rD As New Dictionary(Of String, Double), rEnv As New Dictionary(Of String, Double)
        For Each g In gm.BeamGroups
            rD(g) = RatioOf(a, g, br(g), dF)
            Dim mn As Double = Double.MaxValue
            For Each cs In cases : mn = Math.Min(mn, RatioOf(a, g, br(g), cs)) : Next
            rEnv(g) = mn
        Next
        Dim fmD As FrameModel3D = Nothing, fmE As FrameModel3D = Nothing
        Dim rrD = ServiceModel(spec, d, rD, fmD)
        If rrD.Failed Then Throw New InvalidOperationException("Ex3 deflection D model failed")
        Dim rrE = ServiceModel(spec, d, rEnv, fmE)
        If rrE.Failed Then Throw New InvalidOperationException("Ex3 deflection envelope model failed")
        Dim res As New List(Of Double)
        For ei As Integer = 0 To m.Elements.Count - 1
            If gm.IsColumn(ei) Then Continue For
            Dim e = m.Elements(ei), bd = d.Beams(e.Group)
            Dim ecm As Double = 4700.0 * Math.Sqrt(bd.Fc) * 1000.0
            Dim ig As Double = bd.B * bd.H ^ 3 / 12.0 * 1.0E-12
            Dim dD As Double = MidDeflection(fmD, rrD, ei, dF, ecm * ig * rD(e.Group), spec)
            Dim worst As Double = Double.NegativeInfinity
            For Each cs In cases
                Dim dDL As Double = MidDeflection(fmE, rrE, ei, cs, ecm * ig * rEnv(e.Group), spec)
                Dim dA As Double = Xi * dD + (dDL - dD)
                worst = Math.Max(worst, dA / (e.Length * 1000.0 / 480.0))
            Next
            res.Add(worst)
        Next
        Return res
    End Function
End Module
