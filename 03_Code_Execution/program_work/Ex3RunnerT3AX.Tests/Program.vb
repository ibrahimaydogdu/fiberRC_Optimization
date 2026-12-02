Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports FemCore
Imports FemRcModel
Imports RcCore
Imports Ex2Model
Imports Ex3Model

'PCR-Oe3-AX birim testleri (IA-3 onayi 2026-12-02). ETABS yok. Cikis kodu = basarisiz kontrol sayisi. Hicbiri makale bulgusu degildir.
Module Program
    Dim fails As Integer = 0, passes As Integer = 0
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    Sub Check(name As String, ok As Boolean, Optional detail As String = "")
        If ok Then passes += 1 Else fails += 1
        Console.WriteLine(If(ok, "PASS ", "FAIL ") & name & If(detail <> "", "  [" & detail & "]", ""))
    End Sub
    Sub Near(name As String, actual As Double, expected As Double, relTol As Double)
        Dim rel As Double = Math.Abs(actual - expected) / Math.Max(Math.Abs(expected), 1.0E-12)
        Check(name, rel <= relTol, "actual " & actual.ToString("R", ci) & ", expected " & expected.ToString("R", ci))
    End Sub
    Function MkG(k As String, a As Double, b As Double, c As Double) As KeyValuePair(Of String, Tuple(Of Double, Double, Double))
        Return New KeyValuePair(Of String, Tuple(Of Double, Double, Double))(k, Tuple.Create(a, b, c))
    End Function

    Function Main() As Integer
        Dim fy As Double = BeamDesignGravity.Fy
        Check("AX0 fy = 420 MPa (BeamDesignGravity.Fy)", fy = 420.0)

        '--- AX1: isaret kurali (koddan): FEM istasyon N'si cekmede +; GroupTension max(0, N*1000). Kaynak: FemDesignDriver.StationForces yorumu ve Ex3ModelT3.Tests T18a.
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
        Dim pT As New FemPattern With {.Name = "PT", .SelfWeightMultiplier = 0.0}
        Dim nlT As New FemNodalLoad With {.Node = 1}
        nlT.F(0) = 100.0
        pT.NodalLoads.Add(nlT)
        bar.Patterns.Add(pT)
        Dim pC As New FemPattern With {.Name = "PC", .SelfWeightMultiplier = 0.0}
        Dim nlC As New FemNodalLoad With {.Node = 1}
        nlC.F(0) = -60.0
        pC.NodalLoads.Add(nlC)
        bar.Patterns.Add(pC)
        Dim fsb = New FemStatic(bar)
        Dim rb = fsb.Solve()
        Dim stT = fsb.StationForces(rb, 0, 0, fsb.StationLocations(0))
        Dim stC = fsb.StationForces(rb, 1, 0, fsb.StationLocations(0))
        Check("AX1a +X yuku (+100 kN, serbest uca, uzaga dogru) -> istasyon N = +100 (cekme +)", stT.All(Function(s) Math.Abs(s(0) - 100.0) < 1.0E-6), String.Join(";", stT.Select(Function(s) s(0).ToString("F3", ci))))
        Check("AX1b -X yuku (-60 kN, basinc) -> istasyon N = -60 (basinc -)", stC.All(Function(s) Math.Abs(s(0) + 60.0) < 1.0E-6), String.Join(";", stC.Select(Function(s) s(0).ToString("F3", ci))))

        '--- AX2: GroupTension (sahte Analysis3D, T18b yontemi)
        Dim spec As New FrameSpec3D
        Dim defs As New Dictionary(Of String, RcSectionDef)
        defs("C1") = New RcSectionDef With {.B = 350, .H = 350, .Fc = 30}
        defs("C2") = New RcSectionDef With {.B = 300, .H = 350, .Fc = 30}
        defs("C3") = New RcSectionDef With {.B = 300, .H = 300, .Fc = 30}
        defs("BG1") = New RcSectionDef With {.B = 300, .H = 500, .Fc = 30}
        defs("BG2") = New RcSectionDef With {.B = 300, .H = 400, .Fc = 30}
        Dim fmM = RcFrameBuilder3D.Build(spec, RcCombos3D.MakeSections(spec, defs, False))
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
        stM(bg1(0))(1)(0) = 100.0 : stM(bg1(1))(0)(0) = -80.0
        mock.Station.Add(stM)
        Dim nt As Double = BeamDesign3D.GroupTension(mock, "BG1")
        Near("AX2a GroupTension 100 kN cekme (basinc -80 yok sayilir) -> 100 000 N", nt, 100000.0, 1.0E-12)
        Dim expR As Double = 100000.0 / (0.9 * 420.0 * (900.0 + 600.0))     'elle: 100000 / 567000 = 0,176367
        Near("AX2b oran = NtMax/(0,9 fy (AsTop+AsBot)), elle 100000/567000", AxRatioCalc.Ratio(nt, 900.0, 600.0, fy), 100000.0 / 567000.0, 1.0E-12)
        Near("AX2c elle sayi tutarli (0,9 x 420 x 1500 = 567000)", expR, 0.176366843033509, 1.0E-9)
        stM(bg1(0))(1)(0) = -5.0
        Near("AX2d yalniz basinc -> NtMax 0 -> oran 0", AxRatioCalc.Ratio(BeamDesign3D.GroupTension(mock, "BG1"), 900.0, 600.0, fy), 0.0, 1.0E-12)
        Check("AX2e As sonsuz (kesit yetersiz) -> NaN; As = 0 -> NaN", Double.IsNaN(AxRatioCalc.Ratio(1000.0, Double.PositiveInfinity, 500.0, fy)) AndAlso Double.IsNaN(AxRatioCalc.Ratio(1000.0, 0.0, 0.0, fy)))

        '--- AX3: esik ve birikim (AxLog)
        Dim lg As New AxLog
        Dim g1 As New List(Of KeyValuePair(Of String, Tuple(Of Double, Double, Double)))
        g1.Add(MkG("BG1", 7560.0, 600.0, 400.0))
        g1.Add(MkG("BG2", 0.0, 300.0, 300.0))
        lg.Add(g1, True, fy)
        Check("AX3a oran = 0,02 tam: over sayilmaz (> 0,02 kurali); BG1 max 0,02", lg.OverFeas = 0 AndAlso Math.Abs(lg.MaxFeas("BG1") - 0.02) < 1.0E-12)
        Dim g2 As New List(Of KeyValuePair(Of String, Tuple(Of Double, Double, Double)))
        g2.Add(MkG("BG1", 18900.0, 600.0, 400.0))
        lg.Add(g2, False, fy)
        Check("AX3b uygun olmayan FE: MaxAll 0,05; MaxFeas hala 0,02; OverFeas 0", Math.Abs(lg.MaxAll("BG1") - 0.05) < 1.0E-12 AndAlso Math.Abs(lg.MaxFeas("BG1") - 0.02) < 1.0E-12 AndAlso lg.OverFeas = 0)
        lg.Add(g2, True, fy)
        Check("AX3c uygun FE 0,05 > 0,02: OverFeas 1; NtMax kN = 0,05 x 0,9 x 420", lg.OverFeas = 1 AndAlso Math.Abs(lg.NtMaxKN("BG1") - 0.05 * 0.9 * 420.0) < 1.0E-9)

        '--- AX4: gercek Ex3Problem.Evaluate sonucu (DLL alanlari) ile oran = elle
        Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
        Dim xMid() As Integer = {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1}
        Dim res As Ex3Result = prob.Evaluate(xMid)
        Dim okAll As Boolean = res.BeamRes.Count > 0, det As String = ""
        For Each kv In res.BeamRes
            Dim v = kv.Value
            Dim manual As Double = v.NtMax / (0.9 * 420.0 * (v.AsTop + v.AsBot))
            Dim viaFn As Double = AxRatioCalc.Ratio(v.NtMax, v.AsTop, v.AsBot, fy)
            If Not (manual = viaFn OrElse (Double.IsNaN(manual) AndAlso Double.IsNaN(viaFn))) Then okAll = False
            det &= kv.Key & ": NtMax " & (v.NtMax / 1000.0).ToString("F3", ci) & " kN, AsTop " & v.AsTop.ToString("F1", ci) & ", AsBot " & v.AsBot.ToString("F1", ci) & ", oran " & viaFn.ToString("E4", ci) & "; "
        Next
        Check("AX4 Ex3Problem.Evaluate(xMid): oran fonksiyonu = elle formul (her grup)", okAll, det)
        Console.WriteLine()
        Console.WriteLine("PCR-AX testleri: " & passes & " gecti, " & fails & " basarisiz")
        Return fails
    End Function
End Module
