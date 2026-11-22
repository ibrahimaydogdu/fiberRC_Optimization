Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports ETABSv1
Imports FemCore
Imports FemRcModel
Imports RcCore
Imports Ex2Model

'Ex2 V2-a RE-VALIDATION (2026-11-16, after PCR-20/21/22; frozen ex2_bin/Ex2Model.dll). Copy of ../EtabsEx2/Program.vb with these changes:
' - cases PILOT2 (04_Results/ex2/v2a_pilot2) and K1 (04_Results/ex2/v1_v2a_etabs/k1_design_x.txt), evaluated with the frozen Ex2Model (PCR-20/21/22);
' - ETABS column unbraced length ratio (major and minor) = ColumnDesignGravity.ClearHeight / L (program lu), read back and written per column;
' - program column check per element mirrors ColumnDesignGravity.CheckGroup (clear height, sway-storey branch with delta_s, ACI 6.2.6 ratio);
'   extra program mode "noex" (delta_ns without slenderness exemption in both planes = ETABS NonSway behaviour) for the formula-level comparison;
' - ETABS PMM design moments -> ETABS implied 6.2.6 ratio (design M / max(first-order M, Pu e_min));
' - beams: raw comparison plus ETABS-compatible constants (Vc = 2 sqrt(f'c psi) bw d = 0.16607 sqrt(f'c) bw d; fyt = 60 ksi = 413.685 MPa) and an
'   axial-tension diagnostic (M + N_t (d - h/2), BULGU-2), program code unchanged.
'Usage: EtabsEx2V3 <outDir> <workDir> NAME=<x file> [NAME=<x file> ...] [--dry]
Module Program
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    Dim log As New System.Text.StringBuilder
    Dim outDir As String, workDir As String

    Sub P(s As String)
        Console.WriteLine(s) : log.AppendLine(s)
    End Sub

    Sub Chk(ret As Integer, what As String)
        If ret <> 0 Then P("ETABS ERROR ret=" & ret & " in " & what)
    End Sub

    Function F(x As Double, Optional fmt As String = "F3") As String
        Return x.ToString(fmt, ci)
    End Function

    Public GScale As Double = 1.0               'R8 (2026-11-20): uniform multiplier on all gravity combination factors in ETABS (--gscale k); ETABS-side forces are then NOT comparable with the unscaled FEM (comparison files are tagged)
    Public WithPatterns As Boolean = False     'V3 pass 2: ACI 6.4.2 live-load patterns (Q_E<n> load patterns + PC<k> combinations) defined and designed in ETABS
    ReadOnly CaseNames As String() = {"SW", "G", "Q", "U1", "U2"}

    'pattern factors (SW, G, Q) of a case / combination
    Function Factors(c As String) As Double()
        Select Case c
            Case "SW" : Return {1.0, 0.0, 0.0}
            Case "G" : Return {0.0, 1.0, 0.0}
            Case "Q" : Return {0.0, 0.0, 1.0}
            Case "U1" : Return {1.4, 1.4, 0.0}
            Case "U2" : Return {1.2, 1.2, 1.6}
        End Select
        Throw New ArgumentException(c)
    End Function

    'FEM station forces (ETABS convention: N tension +, V2, V3, T, M2, M3) of a case at the distances xs (m)
    Function FemStations(a As Analysis2D, ei As Integer, c As String, xs As Double()) As Double()()
        Dim m = a.Frame.Model
        Dim fac = Factors(c)
        Dim pats() As String = {"SW", "G", "Q"}
        Dim res(xs.Length - 1)() As Double
        For j As Integer = 0 To xs.Length - 1 : res(j) = New Double(5) {} : Next
        For q As Integer = 0 To 2
            If fac(q) = 0.0 Then Continue For
            Dim st = a.Fs.StationForces(a.R, m.PatternIndex(pats(q)), ei, xs)
            For j As Integer = 0 To xs.Length - 1
                For k As Integer = 0 To 5 : res(j)(k) += fac(q) * st(j)(k) : Next
            Next
        Next
        Return res
    End Function

    Class EtabsModelMap
        Public Frames As New Dictionary(Of Integer, String)
        Public Points As New Dictionary(Of Integer, String)
    End Class

    Class CaseDef
        Public Name As String
        Public Analysis As Analysis2D
        Public Result As Ex2Result          'Nothing for T1
        Public Defs As Dictionary(Of String, RcSectionDef)
    End Class

    '----------------------------------------------------------------------------------------------------------------------------------
    Sub BuildEtabs(m As cSapModel, cd As CaseDef, map As EtabsModelMap)
        Dim a = cd.Analysis, fm = a.Frame.Model
        Chk(m.InitializeNewModel(eUnits.kN_m_C), "InitializeNewModel")
        Chk(m.File.NewGridOnly(3, 3.3, 3.3, 4, 2, 5.0, 5.0), "NewGridOnly")
        Dim mat As String = "C30"
        Dim s0 = fm.Sections(0)
        Chk(m.PropMaterial.SetMaterial(mat, eMatType.Concrete), "SetMaterial")
        Chk(m.PropMaterial.SetOConcrete_1(mat, 30000.0, False, 1.0, 2, 0, 0.002, 0.003, -0.1), "SetOConcrete_1")
        Chk(m.PropMaterial.SetMPIsotropic(mat, s0.E, 0.2, 0.00001), "SetMPIsotropic")
        Chk(m.PropMaterial.SetWeightAndMass(mat, 1, s0.UnitWeight), "SetWeightAndMass")
        Chk(m.PropMaterial.SetMaterial("R420", eMatType.Rebar), "SetMaterial rebar")
        Chk(m.PropMaterial.SetORebar_1("R420", 420000.0, 500000.0, 462000.0, 550000.0, 1, 0, 0.01, 0.09, -0.1, False), "SetORebar_1")
        For Each s In fm.Sections
            If Math.Abs(s.E - s0.E) > 1.0E-6 OrElse Math.Abs(s.UnitWeight - s0.UnitWeight) > 1.0E-9 Then P("WARNING section " & s.Name & " has another E / unit weight")
            Chk(m.PropFrame.SetRectangle(s.Name, mat, s.Depth, s.Width), "SetRectangle " & s.Name)      'T3 = depth h (along local 2), T2 = width b
        Next
        'design reinforcement data: beams cover to bar centroid 60 mm (d = h - 60); columns: clear cover to ties 40 mm, ties 10 mm, bars 20 mm (centroid 60 mm), count from the program
        Dim sizeOk As String = ""
        For Each s In fm.Sections
            If s.Name.StartsWith("B") Then
                Chk(m.PropFrame.SetRebarBeam(s.Name, "R420", "R420", 0.06, 0.06, 0, 0, 0, 0), "SetRebarBeam " & s.Name)
            Else
                Dim nBars As Integer = 4
                If cd.Result IsNot Nothing Then nBars = cd.Result.ColRes(s.Name).NBars
                Dim nB As Integer, nH As Integer
                ColumnDesign.PerimeterCounts(s.Width * 1000.0, s.Depth * 1000.0, nBars, nB, nH)
                Dim ret As Integer = -1
                For Each rs In {"20", "20d", "#20", "Ø20", "20mm", "M20", "N20"}
                    For Each ts In {"10", "10d", "#10", "Ø10", "10mm", "M10", "N10"}
                        ret = m.PropFrame.SetRebarColumn(s.Name, "R420", "R420", 1, 1, 0.04, 0, nB, nH, rs, ts, 0.15, 2, 2, False)
                        If ret = 0 Then sizeOk = rs & "/" & ts : Exit For
                    Next
                    If ret = 0 Then Exit For
                Next
                Chk(ret, "SetRebarColumn " & s.Name)
                P("column section " & s.Name & ": b x h = " & F(s.Width * 1000, "F0") & " x " & F(s.Depth * 1000, "F0") & " mm, bars " & nBars & " (NR3 = " & nB & " on the faces along b, NR2 = " & nH & " along h), size " & sizeOk)
            End If
        Next
        'patterns: SW = self weight only (multiplier 1), G and Q without self weight; the default pattern Dead gets multiplier 0
        Chk(m.LoadPatterns.Add("SW", eLoadPatternType.Dead, 1.0, True), "LoadPatterns SW")
        Chk(m.LoadPatterns.Add("G", eLoadPatternType.SuperDead, 0.0, True), "LoadPatterns G")
        Chk(m.LoadPatterns.Add("Q", eLoadPatternType.Live, 0.0, True), "LoadPatterns Q")
        m.LoadPatterns.SetSelfWTMultiplier("Dead", 0.0)
        For ei As Integer = 0 To fm.Elements.Count - 1
            Dim e = fm.Elements(ei)
            Dim na = fm.Nodes(e.NI), nb2 = fm.Nodes(e.NJ)
            Dim nm As String = ""
            Chk(m.FrameObj.AddByCoord(na.X, na.Y, na.Z, nb2.X, nb2.Y, nb2.Z, nm, e.Section.Name, e.Name, "Global"), "AddByCoord " & e.Name)
            map.Frames(ei) = nm
            Dim p1 As String = "", p2 As String = ""
            Chk(m.FrameObj.GetPoints(nm, p1, p2), "GetPoints")
            map.Points(e.NI) = p1 : map.Points(e.NJ) = p2
            Chk(m.FrameObj.SetEndLengthOffset(nm, False, 0.0, 0.0, 0.0), "SetEndLengthOffset " & nm)       'no rigid end zones (spec §10 V1, AÇIK-3)
        Next
        For ni As Integer = 0 To fm.Nodes.Count - 1
            Dim n = fm.Nodes(ni)
            Dim r(5) As Boolean
            For k As Integer = 0 To 5 : r(k) = n.Restraint(k) : Next
            Chk(m.PointObj.SetRestraint(map.Points(ni), r), "SetRestraint " & n.Name)
        Next
        If WithPatterns Then
            For Each pt In fm.Patterns
                If pt.Name.StartsWith("Q_E") Then Chk(m.LoadPatterns.Add(pt.Name, eLoadPatternType.Live, 0.0, True), "LoadPatterns " & pt.Name)
            Next
        End If
        For Each pt In fm.Patterns
            If pt.Name.StartsWith("Q_E") AndAlso Not WithPatterns Then Continue For
            For Each dl In pt.DistLoads
                Chk(m.FrameObj.SetLoadDistributed(map.Frames(dl.Element), pt.Name, 1, dl.Dir, dl.D1, dl.D2, dl.V1, dl.V2, If(dl.IsGlobal, "Global", "Local"), dl.Relative, True), "SetLoadDistributed")
            Next
            If pt.PointLoads.Count > 0 OrElse pt.NodalLoads.Count > 0 Then P("WARNING pattern " & pt.Name & " has point/nodal loads (not exported)")
        Next
        If WithPatterns Then
            Dim k As Integer = 0
            For Each cb In cd.Analysis.Combos
                If cb.QOn Is Nothing OrElse cb.QOn.Count = 0 Then Continue For
                k += 1
                Dim cn As String = "PC" & k.ToString("00")
                Chk(m.RespCombo.Add(cn, 0), "RespCombo.Add " & cn)
                Chk(m.RespCombo.SetCaseList(cn, eCNameType.LoadCase, "SW", cb.FSW * GScale), "SetCaseList SW " & cn)
                Chk(m.RespCombo.SetCaseList(cn, eCNameType.LoadCase, "G", cb.FG * GScale), "SetCaseList G " & cn)
                For Each ei In cb.QOn : Chk(m.RespCombo.SetCaseList(cn, eCNameType.LoadCase, "Q_E" & ei, cb.FQP * GScale), "SetCaseList Q " & cn) : Next
                P("combination " & cn & " = " & cb.Name & " (1.2SW + 1.2G + 1.6 x " & cb.QOn.Count & " loaded beams)")
            Next
        End If
        For Each c In {"U1", "U2"}
            Chk(m.RespCombo.Add(c, 0), "RespCombo.Add " & c)
            Dim fac = Factors(c)
            Dim pats() As String = {"SW", "G", "Q"}
            For q As Integer = 0 To 2
                If fac(q) = 0.0 Then Continue For
                Dim ty As eCNameType = eCNameType.LoadCase
                Chk(m.RespCombo.SetCaseList(c, ty, pats(q), fac(q) * GScale), "SetCaseList " & c)
            Next
        Next
    End Sub

    '----------------------------------------------------------------------------------------------------------------------------------
    'V1 (a): geometry / orientation read back from ETABS
    Sub CheckGeometry(m As cSapModel, cd As CaseDef, map As EtabsModelMap, w As StreamWriter)
        Dim fm = cd.Analysis.Frame.Model
        Dim maxDx As Double = 0
        w.WriteLine("element,etabsName,section,xI,zI,xJ,zJ,L_m,t3_mm,t2_mm,local2_global,femDepth_mm,femWidth_mm")
        For ei As Integer = 0 To fm.Elements.Count - 1
            Dim e = fm.Elements(ei)
            Dim p1 As String = "", p2 As String = ""
            m.FrameObj.GetPoints(map.Frames(ei), p1, p2)
            Dim x1 As Double, y1 As Double, z1 As Double, x2 As Double, y2 As Double, z2 As Double
            m.PointObj.GetCoordCartesian(p1, x1, y1, z1) : m.PointObj.GetCoordCartesian(p2, x2, y2, z2)
            Dim ni = fm.Nodes(e.NI), nj = fm.Nodes(e.NJ)
            maxDx = Math.Max(maxDx, {Math.Abs(x1 - ni.X), Math.Abs(z1 - ni.Z), Math.Abs(x2 - nj.X), Math.Abs(z2 - nj.Z), Math.Abs(y1), Math.Abs(y2)}.Max())
            Dim prop As String = "", sAuto As String = ""
            m.FrameObj.GetSection(map.Frames(ei), prop, sAuto)
            Dim fn As String = "", mp As String = "", t3 As Double, t2 As Double, col As Integer, nt As String = "", gd As String = ""
            m.PropFrame.GetRectangle(prop, fn, mp, t3, t2, col, nt, gd)
            Dim tm(8) As Double
            m.FrameObj.GetTransformationMatrix(map.Frames(ei), tm, True)
            'columns of the 3x3 matrix = local axes 1, 2, 3 in global coordinates (row-major Value(0..8)): local 2 = (tm(1), tm(4), tm(7))
            Dim l2 As String = "(" & F(tm(1), "F2") & ";" & F(tm(4), "F2") & ";" & F(tm(7), "F2") & ")"
            w.WriteLine(String.Join(",", e.Name, map.Frames(ei), prop, F(x1), F(z1), F(x2), F(z2), F(Math.Sqrt((x2 - x1) ^ 2 + (z2 - z1) ^ 2)), F(t3 * 1000, "F0"), F(t2 * 1000, "F0"), l2, F(e.Section.Depth * 1000, "F0"), F(e.Section.Width * 1000, "F0")))
        Next
        Dim np As Integer, pn() As String = Nothing
        m.PointObj.GetNameList(np, pn)
        Dim nfr As Integer, frn() As String = Nothing
        m.FrameObj.GetNameList(nfr, frn)
        P("V1(a) " & cd.Name & ": ETABS points " & np & ", frames " & nfr & " (FEM nodes " & fm.Nodes.Count & ", elements " & fm.Elements.Count & "); max coordinate difference " & F(maxDx, "G3") & " m")
    End Sub

    '----------------------------------------------------------------------------------------------------------------------------------
    Class ForceStats
        Public MaxRef(2) As Double, MaxDiff(2) As Double, Worst(2) As String
        Public MaxRelEnd(2) As Double, WorstRelEnd(2) As String
    End Class

    'V1 (b): reactions; V2-a forces: station forces of all elements, all cases
    Sub CompareForces(m As cSapModel, cd As CaseDef, map As EtabsModelMap, tag As String)
        Dim a = cd.Analysis, fm = a.Frame.Model
        m.Results.Setup.DeselectAllCasesAndCombosForOutput()
        For Each c In {"SW", "G", "Q"} : m.Results.Setup.SetCaseSelectedForOutput(c, True) : Next
        For Each c In {"U1", "U2"} : m.Results.Setup.SetComboSelectedForOutput(c, True) : Next
        'reactions
        Dim nr As Integer, lc() As String = Nothing, stp() As String = Nothing, sn() As Double = Nothing, fx() As Double = Nothing, fy() As Double = Nothing, fz() As Double = Nothing, mx() As Double = Nothing, my() As Double = Nothing, mz() As Double = Nothing, gx As Double, gy As Double, gz As Double
        Chk(m.Results.BaseReact(nr, lc, stp, sn, fx, fy, fz, mx, my, mz, gx, gy, gz), "BaseReact")
        Using w As New StreamWriter(Path.Combine(outDir, tag & "_reactions.csv"))
            w.WriteLine("case,ETABS_Fz_kN,FEM_kN,diff_pct,ETABS_Fx_kN,ETABS_Fy_kN")
            For i As Integer = 0 To nr - 1
                If Not CaseNames.Contains(lc(i)) Then Continue For
                Dim fac = Factors(lc(i))
                Dim fem As Double = fac(0) * a.VerticalReaction("SW") + fac(1) * a.VerticalReaction("G") + fac(2) * a.VerticalReaction("Q")
                Dim dp As Double = 100.0 * (fz(i) - fem) / fem
                w.WriteLine(String.Join(",", lc(i), F(fz(i), "F4"), F(fem, "F4"), F(dp, "F5"), F(fx(i), "F4"), F(fy(i), "F4")))
                P("V1(b) " & tag & " reaction " & lc(i) & ": ETABS Fz " & F(fz(i), "F3") & " kN, FEM " & F(fem, "F3") & " kN, diff " & F(dp, "F4") & " %  (Fx " & F(fx(i), "F3") & ", Fy " & F(fy(i), "F3") & ")")
            Next
        End Using
        'forces
        Dim stats As New Dictionary(Of String, ForceStats)
        For Each c In CaseNames : stats(c) = New ForceStats : Next
        Using w As New StreamWriter(Path.Combine(outDir, tag & "_station_forces.csv"))
            w.WriteLine("element,type,case,x_m,P_ETABS_kN,P_FEM_kN,V2_ETABS_kN,V2_FEM_kN,M3_ETABS_kNm,M3_FEM_kNm")
            Using we As New StreamWriter(Path.Combine(outDir, tag & "_end_forces.csv"))
                we.WriteLine("element,type,case,end,P_ETABS_kN,P_FEM_kN,dP_pct,V2_ETABS_kN,V2_FEM_kN,dV2_pct,M3_ETABS_kNm,M3_FEM_kNm,dM3_pct")
                For ei As Integer = 0 To fm.Elements.Count - 1
                    Dim n As Integer, obj() As String = Nothing, os() As Double = Nothing, el() As String = Nothing, es() As Double = Nothing, lcs() As String = Nothing, st() As String = Nothing, sno() As Double = Nothing
                    Dim pP() As Double = Nothing, v2() As Double = Nothing, v3() As Double = Nothing, t() As Double = Nothing, m2() As Double = Nothing, m3() As Double = Nothing
                    Chk(m.Results.FrameForce(map.Frames(ei), eItemTypeElm.ObjectElm, n, obj, os, el, es, lcs, st, sno, pP, v2, v3, t, m2, m3), "FrameForce " & ei)
                    Dim typ As String = If(a.Frame.IsColumn(ei), "column", "beam")
                    For Each c In CaseNames
                        Dim idx = Enumerable.Range(0, n).Where(Function(i) lcs(i) = c).ToList()
                        If idx.Count = 0 Then P("WARNING no ETABS forces for " & fm.Elements(ei).Name & " " & c) : Continue For
                        Dim xs = idx.Select(Function(i) os(i)).ToArray()
                        Dim fe = FemStations(a, ei, c, xs)
                        Dim s = stats(c)
                        For j As Integer = 0 To idx.Count - 1
                            Dim i = idx(j)
                            Dim got() As Double = {pP(i), v2(i), m3(i)}, ref() As Double = {fe(j)(0), fe(j)(1), fe(j)(5)}
                            w.WriteLine(String.Join(",", fm.Elements(ei).Name, typ, c, F(xs(j), "F4"), F(got(0), "F4"), F(ref(0), "F4"), F(got(1), "F4"), F(ref(1), "F4"), F(got(2), "F4"), F(ref(2), "F4")))
                            For k As Integer = 0 To 2
                                s.MaxRef(k) = Math.Max(s.MaxRef(k), Math.Abs(ref(k)))
                                Dim dv As Double = Math.Abs(got(k) - ref(k))
                                If dv > s.MaxDiff(k) Then s.MaxDiff(k) = dv : s.Worst(k) = fm.Elements(ei).Name & " x=" & F(xs(j), "F2")
                            Next
                        Next
                        'ends
                        For Each jj In {0, idx.Count - 1}
                            Dim i = idx(jj)
                            Dim got() As Double = {pP(i), v2(i), m3(i)}, ref() As Double = {fe(jj)(0), fe(jj)(1), fe(jj)(5)}
                            Dim rel(2) As Double
                            For k As Integer = 0 To 2
                                rel(k) = If(Math.Abs(ref(k)) > 0.001, 100.0 * (got(k) - ref(k)) / Math.Abs(ref(k)), 0.0)
                            Next
                            we.WriteLine(String.Join(",", fm.Elements(ei).Name, typ, c, If(jj = 0, "I", "J"), F(got(0), "F4"), F(ref(0), "F4"), F(rel(0), "F5"), F(got(1), "F4"), F(ref(1), "F4"), F(rel(1), "F5"), F(got(2), "F4"), F(ref(2), "F4"), F(rel(2), "F5")))
                        Next
                    Next
                Next
            End Using
        End Using
        Dim qn() As String = {"P", "V2", "M3"}
        For Each c In CaseNames
            Dim s = stats(c)
            P("V2-a forces " & tag & " " & c & ": " & String.Join(" | ", Enumerable.Range(0, 3).Select(Function(k) qn(k) & " max " & F(s.MaxRef(k), "F2") & " maxdiff " & F(s.MaxDiff(k), "F4") & " (" & F(100.0 * s.MaxDiff(k) / Math.Max(s.MaxRef(k), 1.0E-9), "F4") & " % of max; " & s.Worst(k) & ")")))
        Next
    End Sub

    '----------------------------------------------------------------------------------------------------------------------------------
    'V3 pass 3: ETABS vs FEM station forces of the 24 ACI 6.4.2 pattern combinations (PC01..PC24) in all beams (closes the gap of pass 2, which compared base cases only)
    Sub ComparePatternForces(m As cSapModel, cd As CaseDef, map As EtabsModelMap, tag As String)
        Dim a = cd.Analysis, fm = a.Frame.Model
        m.Results.Setup.DeselectAllCasesAndCombosForOutput()
        Dim pcs As New List(Of Tuple(Of String, Combo2D))
        Dim k As Integer = 0
        For Each cb In a.Combos
            If cb.QOn Is Nothing OrElse cb.QOn.Count = 0 Then Continue For
            k += 1
            Dim cn As String = "PC" & k.ToString("00")
            Chk(m.Results.Setup.SetComboSelectedForOutput(cn, True), "SetComboSelectedForOutput " & cn)
            pcs.Add(Tuple.Create(cn, cb))
        Next
        Dim maxDiffM As Double = 0.0, maxRefM As Double = 0.0, maxDiffV As Double = 0.0, maxRefV As Double = 0.0, maxDiffP As Double = 0.0, worst As String = ""
        Using w As New StreamWriter(Path.Combine(outDir, tag & "_pattern_forces.csv"))
            w.WriteLine("element,combo,x_m,P_ETABS_kN,P_FEM_kN,V2_ETABS_kN,V2_FEM_kN,M3_ETABS_kNm,M3_FEM_kNm")
            For ei As Integer = 0 To fm.Elements.Count - 1
                If a.Frame.IsColumn(ei) Then Continue For
                Dim n As Integer, obj() As String = Nothing, os() As Double = Nothing, el() As String = Nothing, es() As Double = Nothing, lcs() As String = Nothing, st() As String = Nothing, sno() As Double = Nothing
                Dim pP() As Double = Nothing, v2() As Double = Nothing, v3() As Double = Nothing, t() As Double = Nothing, m2() As Double = Nothing, m3() As Double = Nothing
                Chk(m.Results.FrameForce(map.Frames(ei), eItemTypeElm.ObjectElm, n, obj, os, el, es, lcs, st, sno, pP, v2, v3, t, m2, m3), "FrameForce(pattern) " & ei)
                For Each pc In pcs
                    Dim cn = pc.Item1
                    Dim idx = Enumerable.Range(0, n).Where(Function(i) lcs(i) = cn).ToList()
                    If idx.Count = 0 Then P("WARNING no ETABS pattern forces for " & fm.Elements(ei).Name & " " & cn) : Continue For
                    Dim xs = idx.Select(Function(i) os(i)).ToArray()
                    Dim fac = a.Factors(pc.Item2)
                    Dim fe(xs.Length - 1)() As Double
                    For j As Integer = 0 To xs.Length - 1 : fe(j) = New Double(5) {} : Next
                    For q As Integer = 0 To fm.Patterns.Count - 1
                        If fac(q) = 0.0 Then Continue For
                        Dim stq = a.Fs.StationForces(a.R, q, ei, xs)
                        For j As Integer = 0 To xs.Length - 1
                            For kk As Integer = 0 To 5 : fe(j)(kk) += fac(q) * stq(j)(kk) : Next
                        Next
                    Next
                    For j As Integer = 0 To idx.Count - 1
                        Dim i = idx(j)
                        w.WriteLine(String.Join(",", fm.Elements(ei).Name, cn, F(xs(j), "F4"), F(pP(i), "F4"), F(fe(j)(0), "F4"), F(v2(i), "F4"), F(fe(j)(1), "F4"), F(m3(i), "F4"), F(fe(j)(5), "F4")))
                        maxRefM = Math.Max(maxRefM, Math.Abs(fe(j)(5))) : maxRefV = Math.Max(maxRefV, Math.Abs(fe(j)(1)))
                        Dim dm As Double = Math.Abs(m3(i) - fe(j)(5))
                        If dm > maxDiffM Then maxDiffM = dm : worst = fm.Elements(ei).Name & " " & cn & " x=" & F(xs(j), "F2")
                        maxDiffV = Math.Max(maxDiffV, Math.Abs(v2(i) - fe(j)(1)))
                        maxDiffP = Math.Max(maxDiffP, Math.Abs(pP(i) - fe(j)(0)))
                    Next
                Next
            Next
        End Using
        P("V3 pass 3 pattern forces " & tag & ": " & pcs.Count & " combinations x beams; M3 max " & F(maxRefM, "F2") & " maxdiff " & F(maxDiffM, "F4") & " (" & worst & "); V2 max " & F(maxRefV, "F2") & " maxdiff " & F(maxDiffV, "F4") & "; P maxdiff " & F(maxDiffP, "F4"))
    End Sub

    '----------------------------------------------------------------------------------------------------------------------------------
    'program column check of ONE element, mirroring ColumnDesignGravity.CheckGroup (frozen ex2_bin Ex2Model, PCR-20/21/22) per element.
    'mode: "code"  = evaluator classification (stab = Result.Stability: sway storeys -> no exemption, M = |Mns + delta_s Ms|; non-sway -> 6.2.5(b)(c) exemption; out-of-plane non-sway)
    '      "noex"  = delta_ns WITHOUT exemption in both planes, every storey (ETABS NonSway behaviour: ETABS does not apply 6.2.5 exemption), M_s = 0
    '      "nomag" = delta = 1
    Class ProgCol
        Public Dcr As Double, R626 As Double, R626In As Double, R626Out As Double, D3 As Double = 1.0, D2 As Double = 1.0, Lu As Double, Gov As String = ""
        'first-order moments (kN m) and Pu (kN) by "combo|end" for the ETABS implied ratio
        Public First As New Dictionary(Of String, Double())
    End Class

    Function ProgColumn(a As Analysis2D, ei As Integer, cr As ColumnGravityResult, stab As StoreyStability, mode As String) As ProgCol
        Dim o As New ProgCol With {.R626 = 1.0, .R626In = 1.0, .R626Out = 1.0}
        Dim el = a.Frame.Model.Elements(ei)
        Dim b As Double = cr.B, h As Double = cr.H, fc As Double = cr.Fc
        Dim sx = ColumnDesign.MakeSection(b, h, fc, cr.NBars, cr.BarDia)
        Dim sy = ColumnDesign.MakeSection(h, b, fc, cr.NBars, cr.BarDia, False, True)
        Dim cvx As New ColumnDesign.ColCurve(sx), cvy As New ColumnDesign.ColCurve(sy)
        Dim lu As Double = ColumnDesignGravity.ClearHeight(a.Frame, ei) * 1000.0
        o.Lu = lu
        Dim ns As Boolean = mode <> "code" OrElse stab Is Nothing OrElse stab.NonSway(el.Story)
        Dim dS As Double = If(ns, 1.0, stab.DeltaS(el.Story))
        For ci2 As Integer = 0 To a.Combos.Count - 1
            If Not a.Combos(ci2).Main Then Continue For
            Dim fv = a.Face(ci2)(ei)
            Dim fs As Double() = If(Not ns AndAlso stab.SwayFace.Count > 0, stab.SwayFace(ci2)(ei), Nothing)
            Dim sus As Double = a.SustainedAxial(ci2)(ei) * 1000.0
            For endI As Integer = 0 To 1
                Dim i3 As Integer = If(endI = 0, 5, 11), i2 As Integer = If(endI = 0, 4, 10)
                Dim pu As Double = If(endI = 0, fv(0), -fv(6)) * 1000.0
                Dim m2 As Double = Math.Abs(fv(i2)) * 1.0E6
                Dim m3 As Double = Math.Abs(fv(i3)) * 1.0E6
                Dim beta As Double = If(pu > 0.0, Math.Abs(sus) / pu, 0.0)
                Dim d3 As Double, d2 As Double, m3use As Double = m3
                Select Case mode
                    Case "nomag" : d3 = 1.0 : d2 = 1.0
                    Case "noex"
                        d3 = ColumnDesignGravity.DeltaNsNoExemption(fc, h, b, lu, pu, beta)
                        d2 = ColumnDesignGravity.DeltaNsNoExemption(fc, b, h, lu, pu, beta)
                    Case Else
                        If ns Then
                            d3 = ColumnDesignGravity.DeltaNsNonSway(fc, h, b, lu, pu, beta, -fv(5) * 1.0E6, fv(11) * 1.0E6)
                        Else
                            Dim msw As Double = If(fs Is Nothing, 0.0, fs(i3)), mns As Double = fv(i3) - msw
                            m3use = If(Double.IsInfinity(dS), Double.PositiveInfinity, Math.Abs(mns + dS * msw) * 1.0E6)
                            d3 = If(Double.IsInfinity(dS), Double.PositiveInfinity, ColumnDesignGravity.DeltaNsNoExemption(fc, h, b, lu, pu, beta))
                        End If
                        d2 = ColumnDesignGravity.DeltaNsNonSway(fc, b, h, lu, pu, beta, -fv(4) * 1.0E6, fv(10) * 1.0E6)
                End Select
                o.D3 = Math.Max(o.D3, d3) : o.D2 = Math.Max(o.D2, d2)
                Dim dc As Double = If(Double.IsInfinity(m3use) OrElse Double.IsInfinity(d3) OrElse Double.IsInfinity(d2), ColumnDesign.DcrCap, ColumnDesign.DcrWithEffects(cvx, cvy, pu, m3use, m2, d3, d2))
                Dim e3 As Double = If(pu > 0.0, pu * (ColumnDesign.EminBase + 0.03 * h), 0.0), e2 As Double = If(pu > 0.0, pu * (ColumnDesign.EminBase + 0.03 * b), 0.0)
                Dim rin As Double = If(Double.IsInfinity(m3use), ColumnDesignGravity.RatioCap, ColumnDesignGravity.Ratio626Of(d3, m3, m3use, e3))
                Dim rout As Double = ColumnDesignGravity.Ratio626Of(d2, m2, m2, e2)
                o.R626In = Math.Max(o.R626In, rin) : o.R626Out = Math.Max(o.R626Out, rout) : o.R626 = Math.Max(o.R626, Math.Max(rin, rout))
                Dim cn As String = a.Combos(ci2).Name.Split(" "c)(0)
                o.First(cn & "|" & If(endI = 0, "Bottom", "Top")) = {pu / 1000.0, m3 / 1.0E6, m2 / 1.0E6, e3 / 1.0E6, e2 / 1.0E6}
                If dc > o.Dcr Then o.Dcr = dc : o.Gov = cn & If(endI = 0, " bottom", " top") & " Pu=" & F(pu / 1000.0, "F1") & " M3=" & F(m3 / 1.0E6, "F2") & " d3=" & F(d3, "F3") & " d2=" & F(d2, "F3") & " beta=" & F(beta, "F3")
            Next
        Next
        Return o
    End Function

    Class ColRow
        Public Name As String, Group As String, Story As Integer
        Public Etabs As Double, EtabsCombo As String, EtabsLoc As Double
        Public EtabsAv As Double
    End Class

    Function ReadColumns(m As cSapModel, map As EtabsModelMap, a As Analysis2D) As Dictionary(Of Integer, ColRow)
        Dim nI As Integer, fn() As String = Nothing, opt() As Integer = Nothing, loc() As Double = Nothing, pc() As String = Nothing, pa() As Double = Nothing, pr() As Double = Nothing, vc() As String = Nothing, av() As Double = Nothing, vc2() As String = Nothing, av2() As Double = Nothing, es() As String = Nothing, ws() As String = Nothing
        Dim rr As Integer = m.DesignConcrete.GetSummaryResultsColumn("All", nI, fn, opt, loc, pc, pa, pr, vc, av, vc2, av2, es, ws, eItemType.Group)
        P("GetSummaryResultsColumn ret=" & rr & " items=" & nI & If(nI > 0, " option(0)=" & opt(0), ""))
        Dim rev As New Dictionary(Of String, Integer)
        For Each kv In map.Frames : rev(kv.Value) = kv.Key : Next
        Dim res As New Dictionary(Of Integer, ColRow)
        For i As Integer = 0 To nI - 1
            If Not rev.ContainsKey(fn(i)) Then Continue For
            Dim ei = rev(fn(i))
            If Not res.ContainsKey(ei) Then res(ei) = New ColRow With {.Name = a.Frame.Model.Elements(ei).Name, .Group = a.Frame.Model.Elements(ei).Group, .Story = a.Frame.Model.Elements(ei).Story, .Etabs = -1}
            Dim r = res(ei)
            If pr(i) > r.Etabs Then r.Etabs = pr(i) : r.EtabsCombo = pc(i) : r.EtabsLoc = loc(i)
            r.EtabsAv = Math.Max(r.EtabsAv, Math.Max(av(i), av2(i)) * 1000.0)
            If es(i) <> "" AndAlso es(i) <> "No Message" Then P("   ETABS column " & fn(i) & " error: " & es(i))
            If ws(i) <> "" AndAlso ws(i) <> "No Message" AndAlso i Mod 3 = 0 Then P("   ETABS column " & fn(i) & " warning: " & ws(i))
        Next
        Return res
    End Function

    'ETABS display table as a list of records (field -> value)
    Function GetTable(m As cSapModel, key As String) As List(Of Dictionary(Of String, String))
        Dim res As New List(Of Dictionary(Of String, String))
        Dim fk() As String = {""}
        Dim tv As Integer = 0, fin() As String = Nothing, nrec As Integer = 0, tdat() As String = Nothing
        If m.DatabaseTables.GetTableForDisplayArray(key, fk, "All", tv, fin, nrec, tdat) <> 0 OrElse fin Is Nothing Then Return res
        For i As Integer = 0 To nrec - 1
            Dim d As New Dictionary(Of String, String)
            For k As Integer = 0 To fin.Length - 1 : d(fin(k)) = tdat(i * fin.Length + k) : Next
            res.Add(d)
        Next
        Return res
    End Function

    'column comparison of one ETABS design run: CD1 (ETABS D/C > 1 OR ETABS status O/S, program <= 1), CD2, CD3
    Sub CompareColumns(m As cSapModel, cd As CaseDef, map As EtabsModelMap, run As String, progMode As String)
        Dim a = cd.Analysis
        Dim rows = ReadColumns(m, map, a)
        'ETABS status / messages per column (O/S flags, e.g. ACI 6.2.6 delta > 1.4)
        Dim stat As New Dictionary(Of String, String), warn As New Dictionary(Of String, String)
        For Each r In GetTable(m, "Concrete Column PMM Envelope - ACI 318-14")
            If r.ContainsKey("Status") AndAlso r("Status") <> "" Then stat(r("UniqueName")) = r("Status") & " [" & r("Location") & " " & r("PMMCombo") & "]"
        Next
        For Each r In GetTable(m, "Concrete Column Design Summary - ACI 318-14")
            If r.ContainsKey("WarnMsg") AndAlso r("WarnMsg") <> "No Message" Then warn(r("UniqueName")) = r("WarnMsg")
            If r.ContainsKey("ErrMsg") AndAlso r("ErrMsg") <> "No Message" Then warn(r("UniqueName")) = r("ErrMsg")
        Next
        'ETABS PMM envelope design moments per column end -> implied 6.2.6 ratio (design M incl. 2nd order and e_min) / max(first-order M, Pu e_min)
        Dim envIn As New Dictionary(Of String, Double), envOut As New Dictionary(Of String, Double), envTxt As New Dictionary(Of String, String)
        Dim envRows = GetTable(m, "Concrete Column PMM Envelope - ACI 318-14")
        Dim cd1 As Integer = 0, cd1Formula As Integer = 0, nOS As Integer = 0, minR As Double = 1.0E9, maxR As Double = 0, maxE As Double = 0, maxPg As Double = 0, n As Integer = 0
        Dim minRx As Double = 1.0E9, maxRx As Double = 0, n626Agree As Integer = 0, n626 As Integer = 0
        Using w As New StreamWriter(Path.Combine(outDir, cd.Name & "_columns_" & run & ".csv"))
            w.WriteLine("element,group,storey,storeyQ,sway_prog,b_mm,h_mm,nBars,L_mm,lu_prog_mm,ETABS_LMajor_ratio,ETABS_LMinor_ratio,lu_ETABS_major_mm,ETABS_PMM,ETABS_combo,ETABS_loc_m,ETABS_status,ETABS_message,program_DC_" & progMode & ",ratio_prog_ETABS,program_DC_code,program_DC_noex,program_DC_nomag,ratio_noex_ETABS,program_ok_code(DC<=1 and 626<=1.4),prog626_code,prog626_in_code,prog626_out_code,prog626_noex,prog_delta3_code,prog_delta2_code,prog_delta3_noex,prog_delta2_noex,ETABS626_in_implied,ETABS626_out_implied,ETABS_env_rows,program_governing_" & progMode)
            For Each kv In rows.OrderBy(Function(k) k.Key)
                Dim ei = kv.Key, r = kv.Value
                Dim el = a.Frame.Model.Elements(ei)
                Dim cr = cd.Result.ColRes(r.Group)
                Dim stab = cd.Result.Stability
                Dim pv = ProgColumn(a, ei, cr, stab, progMode)
                Dim pc = ProgColumn(a, ei, cr, stab, "code"), px = ProgColumn(a, ei, cr, stab, "noex"), pn = ProgColumn(a, ei, cr, stab, "nomag")
                'ETABS overwrites read back (unbraced length ratios)
                Dim lMaj As Double = Double.NaN, lMin As Double = Double.NaN, pd As Boolean
                m.DesignConcrete.ACI318_14.GetOverwrite(map.Frames(ei), 3, lMaj, pd)
                m.DesignConcrete.ACI318_14.GetOverwrite(map.Frames(ei), 4, lMin, pd)
                'ETABS implied 6.2.6 ratios from the envelope rows of this element
                Dim eIn As Double = 0, eOut As Double = 0, eTxt As New List(Of String)
                For Each er In envRows
                    If er("UniqueName") <> r.Name Then Continue For
                    Dim key As String = er("PMMCombo") & "|" & er("Location")
                    Dim mMaj As Double = Math.Abs(Double.Parse(er("MMajor"), ci)), mMin As Double = Math.Abs(Double.Parse(er("MMinor"), ci))
                    If pc.First.ContainsKey(key) Then
                        Dim fo = pc.First(key)      'Pu, M3, M2, Pu e3, Pu e2 (kN, kN m)
                        Dim ri As Double = mMaj / Math.Max(fo(1), fo(3)), ro As Double = mMin / Math.Max(fo(2), fo(4))
                        eIn = Math.Max(eIn, ri) : eOut = Math.Max(eOut, ro)
                        eTxt.Add(key & ":P=" & er("P") & ";M3=" & er("MMajor") & ";M2=" & er("MMinor") & ";in=" & F(ri, "F3") & ";out=" & F(ro, "F3") & ";st=" & er("Status"))
                    Else
                        eTxt.Add(key & ":no program match")
                    End If
                Next
                Dim os As Boolean = stat.ContainsKey(r.Name) AndAlso stat(r.Name).StartsWith("O/S")
                Dim progOk As Boolean = pc.Dcr <= 1.0 AndAlso pc.R626 <= ColumnDesignGravity.Ratio626Limit
                Dim ratio As Double = If(r.Etabs > 0.02 AndAlso Not os, pv.Dcr / r.Etabs, Double.NaN)
                Dim ratioX As Double = If(r.Etabs > 0.02 AndAlso Not os, px.Dcr / r.Etabs, Double.NaN)
                If (r.Etabs > 1.0 OrElse os) AndAlso progOk Then cd1 += 1
                If (r.Etabs > 1.0 OrElse os) AndAlso pv.Dcr <= 1.0 Then cd1Formula += 1
                If os Then nOS += 1
                n626 += 1
                If os = (pc.R626 > ColumnDesignGravity.Ratio626Limit) Then n626Agree += 1
                If r.Etabs > 0.02 AndAlso Not os Then
                    minR = Math.Min(minR, ratio) : maxR = Math.Max(maxR, ratio) : n += 1
                    minRx = Math.Min(minRx, ratioX) : maxRx = Math.Max(maxRx, ratioX)
                End If
                If Not os Then maxE = Math.Max(maxE, r.Etabs)
                maxPg = Math.Max(maxPg, pv.Dcr)
                Dim q As Double = If(cd.Result.StoreyQ Is Nothing, Double.NaN, cd.Result.StoreyQ(r.Story))
                Dim swayP As Boolean = stab IsNot Nothing AndAlso Not stab.NonSway(r.Story)
                w.WriteLine(String.Join(",", r.Name, r.Group, r.Story, F(q, "F4"), swayP, F(cr.B, "F0"), F(cr.H, "F0"), cr.NBars, F(el.Length * 1000.0, "F0"), F(pc.Lu, "F1"), F(lMaj, "F5"), F(lMin, "F5"), F(lMaj * el.Length * 1000.0, "F1"),
                                         F(r.Etabs, "F4"), r.EtabsCombo, F(r.EtabsLoc, "F3"), If(stat.ContainsKey(r.Name), stat(r.Name), "ok"), If(warn.ContainsKey(r.Name), warn(r.Name).Replace(",", ";"), ""),
                                         F(pv.Dcr, "F4"), F(ratio, "F4"), F(pc.Dcr, "F4"), F(px.Dcr, "F4"), F(pn.Dcr, "F4"), F(ratioX, "F4"), progOk, F(pc.R626, "F4"), F(pc.R626In, "F4"), F(pc.R626Out, "F4"), F(px.R626, "F4"),
                                         F(pc.D3, "F4"), F(pc.D2, "F4"), F(px.D3, "F4"), F(px.D2, "F4"), F(eIn, "F4"), F(eOut, "F4"), String.Join(" | ", eTxt).Replace(",", ";"), pv.Gov.Replace(",", ";")))
            Next
        End Using
        Dim cd3 As Double = 100.0 * (maxE - maxPg) / maxE
        P("COLUMNS " & cd.Name & " run " & run & " (program mode " & progMode & "): compared " & n & ", ETABS O/S " & nOS & "; CD1 (ETABS>1 or O/S while program OK incl. 6.2.6) = " & cd1 & " [formula-only (D/C<=1) " & cd1Formula & "]; CD2 min ratio program/ETABS = " & F(minR, "F4") & " (max " & F(maxR, "F4") & "); noex mode min " & F(minRx, "F4") & " max " & F(maxRx, "F4") & "; CD3 max D/C (non-O/S) ETABS " & F(maxE, "F4") & " program " & F(maxPg, "F4") & " -> unsafe-side difference " & F(Math.Max(cd3, 0.0), "F2") & " %; 6.2.6 agreement (ETABS O/S == program ratio > 1.4) " & n626Agree & "/" & n626)
    End Sub

    '----------------------------------------------------------------------------------------------------------------------------------
    Class BeamRow
        Public Loc As Double, TopReq, BotReq, TopArea, BotArea, TopMin, BotMin, VArea, VReq, VMin As Double
        Public TopCombo, BotCombo, VCombo As String
    End Class

    Sub CompareBeams(m As cSapModel, cd As CaseDef, map As EtabsModelMap, Optional suffix As String = "")
        Dim a = cd.Analysis, fm = a.Frame.Model
        Dim nI As Integer, fn() As String = Nothing, loc() As Double = Nothing
        Dim tc() As String = Nothing, ta() As Double = Nothing, tar() As Double = Nothing, tam() As Double = Nothing, tap() As Double = Nothing
        Dim bc() As String = Nothing, ba() As Double = Nothing, bar() As Double = Nothing, bam() As Double = Nothing, bap() As Double = Nothing
        Dim vc() As String = Nothing, va() As Double = Nothing, var() As Double = Nothing, vam() As Double = Nothing, vap() As Double = Nothing
        Dim tlc() As String = Nothing, tla() As Double = Nothing, ttc() As String = Nothing, tta() As Double = Nothing, es() As String = Nothing, ws() As String = Nothing
        Dim rr As Integer = m.DesignConcrete.GetSummaryResultsBeam_2("All", nI, fn, loc, tc, ta, tar, tam, tap, bc, ba, bar, bam, bap, vc, va, var, vam, vap, tlc, tla, ttc, tta, es, ws, eItemType.Group)
        P("GetSummaryResultsBeam_2 ret=" & rr & " rows=" & nI)
        Dim rev As New Dictionary(Of String, Integer)
        For Each kv In map.Frames : rev(kv.Value) = kv.Key : Next
        Dim byEl As New Dictionary(Of Integer, List(Of BeamRow))
        For i As Integer = 0 To nI - 1
            If Not rev.ContainsKey(fn(i)) Then Continue For
            Dim ei = rev(fn(i))
            If Not byEl.ContainsKey(ei) Then byEl(ei) = New List(Of BeamRow)
            byEl(ei).Add(New BeamRow With {.Loc = loc(i), .TopReq = tar(i) * 1.0E6, .BotReq = bar(i) * 1.0E6, .TopArea = ta(i) * 1.0E6, .BotArea = ba(i) * 1.0E6, .TopMin = tam(i) * 1.0E6, .BotMin = bam(i) * 1.0E6,
                                             .VArea = va(i) * 1000.0, .VReq = var(i) * 1000.0, .VMin = vam(i) * 1000.0, .TopCombo = tc(i), .BotCombo = bc(i), .VCombo = vc(i)})
            If es(i) <> "" AndAlso es(i) <> "No Message" Then P("   ETABS beam " & fn(i) & " @" & F(loc(i), "F2") & " error: " & es(i))
        Next
        Const fy As Double = 420.0, phi As Double = 0.75
        'ETABS-compatible constants (V2-a 1st round, AÇIK-18): Vc = 2 sqrt(f'c [psi]) bw d, fyt <= 60 ksi
        Const psi As Double = 0.00689475729       'MPa per psi
        Dim fytE As Double = 60000.0 * psi        '413.685 MPa
        Dim vcCoefE As Double = 2.0 * Math.Sqrt(1.0 / psi) * psi       '0.16607 (x sqrt(f'c MPa))
        Dim adjTop As New Dictionary(Of String, Double), adjBot As New Dictionary(Of String, Double), maxNt As New Dictionary(Of String, Double), rawTopSt As New Dictionary(Of String, Double), rawBotSt As New Dictionary(Of String, Double)
        'station table (formula-level test: same station forces, program formulas, ETABS results)
        Using w As New StreamWriter(Path.Combine(outDir, cd.Name & "_beam_stations" & suffix & ".csv"))
            w.WriteLine("element,group,x_m,ETABS_TopReq_mm2,prog_TopReq_mm2,prog_TopReq_axialadj_mm2,ETABS_BotReq_mm2,prog_BotReq_mm2,prog_BotReq_axialadj_mm2,N_tension_max_kN,ETABS_TopArea,ETABS_BotArea,ETABS_TopMin,ETABS_BotMin,ETABS_Av_s_mm2pmm,ETABS_VReq,ETABS_VMin,prog_Av_s_station_mm2pmm,prog_Av_s_station_ETABSconst,Vu_FEM_kN,ETABS_Vc_implied_kN(fyt413.69),prog_Vc_kN,ETABSconst_Vc_kN,ETABS_Vcombo")
            For Each kv In byEl.OrderBy(Function(k) k.Key)
                Dim ei = kv.Key, e = fm.Elements(ei)
                Dim br = cd.Result.BeamRes(e.Group)
                Dim b As Double = br.B, d As Double = br.D, fc As Double = br.Fc, hh As Double = br.H
                Dim xs = kv.Value.Select(Function(r) r.Loc).ToArray()
                Dim f1 = FemStations(a, ei, "U1", xs), f2 = FemStations(a, ei, "U2", xs)
                Dim vcP As Double = AciBeam.Vc(b, d, fc)
                Dim vcE As Double = vcCoefE * Math.Sqrt(fc) * b * d
                Dim avMin As Double = AciBeam.AvMinPerS(b, fc, fy)
                For j As Integer = 0 To xs.Length - 1
                    Dim r = kv.Value(j)
                    Dim mTop As Double = Math.Max(Math.Max(-f1(j)(5), -f2(j)(5)), 0.0) * 1.0E6, mBot As Double = Math.Max(Math.Max(f1(j)(5), f2(j)(5)), 0.0) * 1.0E6
                    'axial tension diagnostic (BULGU-2): per combination M + N_t (d - h/2), N_t = tension (+) of that combination
                    Dim aTop As Double = 0, aBot As Double = 0, nt As Double = 0
                    For Each fz In {f1(j), f2(j)}
                        Dim ntc As Double = Math.Max(fz(0), 0.0) * 1000.0
                        nt = Math.Max(nt, ntc)
                        Dim mt As Double = Math.Max(-fz(5), 0.0) * 1.0E6, mb As Double = Math.Max(fz(5), 0.0) * 1.0E6
                        If mt > 0 Then aTop = Math.Max(aTop, AciBeam.RequiredAs(mt + ntc * (d - hh / 2.0), b, d, fc, fy))
                        If mb > 0 Then aBot = Math.Max(aBot, AciBeam.RequiredAs(mb + ntc * (d - hh / 2.0), b, d, fc, fy))
                    Next
                    Dim vu As Double = Math.Max(Math.Abs(f1(j)(1)), Math.Abs(f2(j)(1))) * 1000.0
                    Dim pTop As Double = If(mTop > 0, AciBeam.RequiredAs(mTop, b, d, fc, fy), 0.0), pBot As Double = If(mBot > 0, AciBeam.RequiredAs(mBot, b, d, fc, fy), 0.0)
                    Dim vsReq As Double = Math.Max(vu / phi - vcP, 0.0)
                    Dim pAv As Double = If(vu > 0.5 * phi * vcP, Math.Max(vsReq / (fy * d), avMin), vsReq / (fy * d))
                    Dim vsReqE As Double = Math.Max(vu / phi - vcE, 0.0)
                    Dim pAvE As Double = If(vu > 0.5 * phi * vcE, Math.Max(vsReqE / (fytE * d), avMin), vsReqE / (fytE * d))
                    Dim vcImpl As Double = If(r.VArea > avMin * 1.001, (vu / phi - r.VArea * fytE * d) / 1000.0, Double.NaN)
                    Dim g = e.Group
                    adjTop(g) = Math.Max(If(adjTop.ContainsKey(g), adjTop(g), 0.0), aTop) : adjBot(g) = Math.Max(If(adjBot.ContainsKey(g), adjBot(g), 0.0), aBot)
                    rawTopSt(g) = Math.Max(If(rawTopSt.ContainsKey(g), rawTopSt(g), 0.0), pTop) : rawBotSt(g) = Math.Max(If(rawBotSt.ContainsKey(g), rawBotSt(g), 0.0), pBot)
                    maxNt(g) = Math.Max(If(maxNt.ContainsKey(g), maxNt(g), 0.0), nt)
                    w.WriteLine(String.Join(",", e.Name, e.Group, F(r.Loc, "F4"), F(r.TopReq, "F1"), F(pTop, "F1"), F(aTop, "F1"), F(r.BotReq, "F1"), F(pBot, "F1"), F(aBot, "F1"), F(nt / 1000.0, "F3"), F(r.TopArea, "F1"), F(r.BotArea, "F1"), F(r.TopMin, "F1"), F(r.BotMin, "F1"), F(r.VArea, "F5"), F(r.VReq, "F5"), F(r.VMin, "F5"), F(pAv, "F5"), F(pAvE, "F5"), F(vu / 1000.0, "F3"), F(vcImpl, "F3"), F(vcP / 1000.0, "F3"), F(vcE / 1000.0, "F3"), r.VCombo))
                Next
            Next
        End Using
        'group-level gates B1 (required As) and B2 (Av/s), and D/C proxies
        Using w As New StreamWriter(Path.Combine(outDir, cd.Name & "_beam_groups" & suffix & ".csv"))
            w.WriteLine("group,b_mm,h_mm,d_mm,prog_MuTop_kNm,prog_MuBot_kNm,prog_AsTopReq,ETABS_TopReq_max,B1_top,prog_AsBotReq,ETABS_BotReq_max,B1_bot,prog_AsTop_prov,ETABS_TopArea_max,prog_AsBot_prov,ETABS_BotArea_max,prog_DCflex,ETABSreq_over_progProv_top,ETABSreq_over_progProv_bot,prog_Vu_d_kN,prog_Av_s,ETABS_Av_s_max_node,B2_node,ETABS_Av_s_at_d,B2_at_d,prog_s_mm,prog_Av_s_provided,prog_DCshear,ETABSnode_over_progProv,ETABSd_over_progProv,stirrupGov,prog_AvS_strength,prog_AvS_min,progETABSconst_Av_s_at_d,B2_at_d_ETABSconst,N_tension_max_kN,prog_AsTop_axialadj,B1_top_axialadj,prog_AsBot_axialadj,B1_bot_axialadj")
            For Each g In a.Frame.BeamGroups
                Dim br = cd.Result.BeamRes(g), bs = cd.Result.BeamShr(g)
                Dim els = byEl.Keys.Where(Function(k) fm.Elements(k).Group = g).ToList()
                Dim eTop = els.Max(Function(k) byEl(k).Max(Function(r) r.TopReq)), eBot = els.Max(Function(k) byEl(k).Max(Function(r) r.BotReq))
                Dim eTopA = els.Max(Function(k) byEl(k).Max(Function(r) r.TopArea)), eBotA = els.Max(Function(k) byEl(k).Max(Function(r) r.BotArea))
                Dim eAvNode = els.Max(Function(k) byEl(k).Max(Function(r) r.VArea))
                'ETABS Av/s at x = d and L - d (linear interpolation between the ETABS stations)
                Dim eAvD As Double = 0
                For Each k In els
                    Dim lst = byEl(k).OrderBy(Function(r) r.Loc).ToList()
                    Dim L As Double = lst.Last().Loc, dm As Double = br.D / 1000.0
                    For Each x In {dm, L - dm}
                        eAvD = Math.Max(eAvD, Interp(lst.Select(Function(r) r.Loc).ToArray(), lst.Select(Function(r) r.VArea).ToArray(), x))
                    Next
                Next
                Dim pTopReq As Double = AciBeam.RequiredAs(br.MuTop, br.B, br.D, br.Fc, 420.0), pBotReq As Double = AciBeam.RequiredAs(br.MuBot, br.B, br.D, br.Fc, 420.0)
                Dim avProv As Double = 2.0 * Math.PI * 100.0 / 4.0 / bs.S
                'program formula (Vu at d, program rule) with the ETABS constants
                Dim vcE As Double = vcCoefE * Math.Sqrt(br.Fc) * br.B * br.D
                Dim vsE As Double = Math.Max(bs.Vu / phi - vcE, 0.0)
                Dim avE As Double = If(bs.Vu > 0.5 * phi * vcE, Math.Max(vsE / (fytE * br.D), AciBeam.AvMinPerS(br.B, br.Fc, fy)), vsE / (fytE * br.D))
                w.WriteLine(String.Join(",", g, F(br.B, "F0"), F(br.H, "F0"), F(br.D, "F0"), F(br.MuTop / 1.0E6, "F3"), F(br.MuBot / 1.0E6, "F3"), F(pTopReq, "F1"), F(eTop, "F1"), F(pTopReq / eTop, "F4"), F(pBotReq, "F1"), F(eBot, "F1"), F(pBotReq / eBot, "F4"), F(br.AsTop, "F1"), F(eTopA, "F1"), F(br.AsBot, "F1"), F(eBotA, "F1"), F(br.DcFlex, "F4"), F(eTop / br.AsTop, "F4"), F(eBot / br.AsBot, "F4"),
                                             F(bs.Vu / 1000.0, "F3"), F(bs.AvPerS, "F5"), F(eAvNode, "F5"), F(bs.AvPerS / eAvNode, "F4"), F(eAvD, "F5"), F(bs.AvPerS / eAvD, "F4"), F(bs.S, "F1"), F(avProv, "F5"), F(bs.DcShear, "F4"), F(eAvNode / avProv, "F4"), F(eAvD / avProv, "F4"), bs.StirrupGov,
                                             F(bs.AvSStrength, "F5"), F(bs.AvSMin, "F5"), F(avE, "F5"), F(avE / eAvD, "F4"), F(maxNt(g) / 1000.0, "F3"), F(adjTop(g), "F1"), F(adjTop(g) / eTop, "F4"), F(adjBot(g), "F1"), F(adjBot(g) / eBot, "F4")))
                P("BEAMS" & suffix & " " & cd.Name & " " & g & ": B1 top " & F(pTopReq / eTop, "F4") & " bot " & F(pBotReq / eBot, "F4") & " (axial-adj top " & F(adjTop(g) / eTop, "F4") & " bot " & F(adjBot(g) / eBot, "F4") & ", N_t max " & F(maxNt(g) / 1000.0, "F2") & " kN) | B2 Av/s program " & F(bs.AvPerS, "F4") & " / ETABS node " & F(eAvNode, "F4") & " = " & F(bs.AvPerS / eAvNode, "F4") & ", / ETABS at d " & F(eAvD, "F4") & " = " & F(bs.AvPerS / eAvD, "F4") & "; ETABS-const program " & F(avE, "F4") & " -> " & F(avE / eAvD, "F4") & " | stirrups " & bs.StirrupGov & " s=" & F(bs.S, "F1"))
            Next
        End Using
    End Sub

    Function Interp(xs As Double(), ys As Double(), x As Double) As Double
        If x <= xs(0) Then Return ys(0)
        For k As Integer = 0 To xs.Length - 2
            If x <= xs(k + 1) Then
                Dim t As Double = (x - xs(k)) / Math.Max(xs(k + 1) - xs(k), 1.0E-12)
                Return ys(k) + t * (ys(k + 1) - ys(k))
            End If
        Next
        Return ys(ys.Length - 1)
    End Function

    '----------------------------------------------------------------------------------------------------------------------------------
    Sub DumpConcreteTables(m As cSapModel, tag As String)
        Dim ntb As Integer, tkey() As String = Nothing, tnm() As String = Nothing, timp() As Integer = Nothing
        m.DatabaseTables.GetAvailableTables(ntb, tkey, tnm, timp)
        Dim dir As String = Path.Combine(outDir, "tables_" & tag)
        Directory.CreateDirectory(dir)
        For ti As Integer = 0 To ntb - 1
            Dim k As String = tkey(ti)
            If Not (k.StartsWith("Concrete") OrElse k.Contains("Overwrites") OrElse k.Contains("Preferences")) Then Continue For
            Dim fk() As String = {""}
            Dim tv As Integer = 0, fin() As String = Nothing, nrec As Integer = 0, tdat() As String = Nothing
            Dim rt As Integer = m.DatabaseTables.GetTableForDisplayArray(k, fk, "All", tv, fin, nrec, tdat)
            If rt <> 0 OrElse fin Is Nothing Then Continue For
            Dim fname As String = String.Join("_", k.Split(Path.GetInvalidFileNameChars())).Replace(" ", "_").Replace("/", "_") & ".csv"
            Using w As New StreamWriter(Path.Combine(dir, fname))
                w.WriteLine(String.Join(",", fin))
                For i As Integer = 0 To nrec - 1
                    w.WriteLine(String.Join(",", tdat.Skip(i * fin.Length).Take(fin.Length).Select(Function(s) If(s Is Nothing, "", s.Replace(",", ";")))))
                Next
            End Using
            P("   table dumped: " & k & " (" & nrec & " records)")
        Next
    End Sub

    Sub DumpDesignSettings(m As cSapModel, map As EtabsModelMap, a As Analysis2D, tag As String)
        Dim pn() As String = {"", "Number of interaction curves", "Number of interaction points", "Consider minimum eccentricity", "Design for B/C capacity ratio", "Seismic design category", "Design system Omega0", "Design system Rho", "Design system Sds", "Consider ICC_ESR 2017", "Phi tension controlled", "Phi compression controlled tied", "Phi compression controlled spiral", "Phi shear and/or torsion", "Phi shear seismic", "Phi joint shear", "Pattern live load factor", "Utilization factor limit", "Multi-response case design"}
        Dim pv As Double
        For it As Integer = 1 To 18
            If m.DesignConcrete.ACI318_14.GetPreference(it, pv) = 0 Then P("PREF " & tag & " " & it & " " & pn(it) & " = " & pv.ToString(ci))
        Next
        Dim ovn() As String = {"", "Framing type", "Live load reduction factor", "Unbraced length ratio major", "Unbraced length ratio minor", "K major", "K minor", "Cm major", "Cm minor", "Db major", "Db minor", "Ds major", "Ds minor", "Consider minimum eccentricity"}
        For Each nm In {"E1", "E9", "E15", "E5", "E6"}
            Dim ei As Integer = a.Frame.Model.Elements.FindIndex(Function(x) x.Name = nm)
            If ei < 0 Then Continue For
            Dim s As New List(Of String)
            For it As Integer = 1 To 13
                Dim pd As Boolean
                If m.DesignConcrete.ACI318_14.GetOverwrite(map.Frames(ei), it, pv, pd) = 0 Then s.Add(ovn(it) & "=" & pv.ToString(ci) & If(pd, "(prog)", ""))
            Next
            P("OVERWRITES " & tag & " " & nm & ": " & String.Join("; ", s))
        Next
    End Sub

    'design run: framing types per column storey (4 = NonSway, 3 = Sway Ordinary), unbraced length ratio 1 (lu = axis length = program), K = 1, Cm = 1 (program PCR-2); nomag: Dns = 1
    'NOTE (2026-11-16, PCR-21/22; NOT yet applied, this tool was neither rebuilt nor run in that package): Ex2Model now uses lu = clear height
    '(ColumnDesignGravity.ClearHeight: L - h_b(below)/2 - h_b(above)/2, Ö1 rule). In the next ETABS V2-a re-validation set the unbraced length ratio
    '(items 3 and 4, major AND minor) explicitly to ClearHeight(a.Frame, ei) / e.Length (ETABS program-determined value is 1.0 = axis length without
    'end offsets, run D) and read it back (WriteOverwrites). Also: ProgColumnDcr / ProgMaxDelta below still use the axis length and the pre-PCR-22 sway
    'branch (frozen DeltaNs with limit 22); replace by ColumnDesignGravity.CheckGroup (stab = Result.Stability) or mirror PCR-22 (no exemption in
    'Q > 0.05 storeys, delta_s on M2s) and report the ACI 6.2.6 ratio (PCR-20) next to the ETABS "Delta_ns exceeds 1.4" message.
    Sub SetColumnOverwrites(m As cSapModel, map As EtabsModelMap, a As Analysis2D, swayStorey As Boolean(), nomag As Boolean)
        Dim fm = a.Frame.Model
        For ei As Integer = 0 To fm.Elements.Count - 1
            Dim e = fm.Elements(ei)
            Dim isSway As Boolean = swayStorey IsNot Nothing AndAlso swayStorey(e.Story)
            Chk(m.DesignConcrete.ACI318_14.SetOverwrite(map.Frames(ei), 1, If(isSway, 3.0, 4.0), eItemType.Objects), "SetOverwrite framing " & e.Name)
            If Not a.Frame.IsColumn(ei) Then Continue For
            Dim luRatio As Double = ColumnDesignGravity.ClearHeight(a.Frame, ei) / e.Length          'program lu (PCR-21) / object length
            For item As Integer = 3 To 4 : Chk(m.DesignConcrete.ACI318_14.SetOverwrite(map.Frames(ei), item, luRatio, eItemType.Objects), "SetOverwrite lu " & item) : Next
            For item As Integer = 5 To 8 : Chk(m.DesignConcrete.ACI318_14.SetOverwrite(map.Frames(ei), item, 1.0, eItemType.Objects), "SetOverwrite K/Cm " & item) : Next
            For item As Integer = 9 To 12 : Chk(m.DesignConcrete.ACI318_14.SetOverwrite(map.Frames(ei), item, If(nomag, 1.0, 0.0), eItemType.Objects), "SetOverwrite D " & item) : Next
        Next
    End Sub

    '----------------------------------------------------------------------------------------------------------------------------------
    Function MakeCase(name As String, x As Integer()) As CaseDef
        Dim spec As New FrameSpec2D With {.Groups = 9}
        'V3 (2026-11-20): campaign-4 rule set (patterns, beam axial, g8, g5 l/480 with Ie envelope); 18 variables = plain, 24 = fibre (Q17 increment shear, fR x1.0; ETABS ignores fibre)
        Dim isFibre As Boolean = x.Length = 24
        Dim prob As New Ex2Problem(spec, New PriceSet With {.Fibre = If(name.StartsWith("F0"), 0.0, 90.0)}, isFibre, ShearModels.ByName("delta", isFibre), 1.0)
        prob.Opts.QCheck = True : prob.Opts.Patterned = True : prob.Opts.BeamAxial = True : prob.Opts.FlexCheck = True : prob.Opts.DeflCheck = True : prob.Opts.DeflPatterned = True
        Dim r = prob.Evaluate(x)
        Dim cd As New CaseDef With {.Name = name, .Analysis = r.Analysis, .Result = r}
        P(name & ": x = " & String.Join(",", x) & "; program cost " & F(r.Cost.Total, "F2") & " TL, T = " & F(r.T, "G4") & "; storey Q = " & String.Join(" / ", r.StoreyQ.Skip(1).Select(Function(q) F(q, "F4"))))
        For Each kv In r.ColRes : P("   col " & kv.Key & " " & F(kv.Value.B, "F0") & "x" & F(kv.Value.H, "F0") & " bars " & kv.Value.NBars & " D/C " & F(kv.Value.DcrMax, "F4") & " lu " & F(kv.Value.LuMin, "F0") & "-" & F(kv.Value.LuMax, "F0") & " 6.2.6 " & F(kv.Value.Ratio626, "F4") & " (in " & F(kv.Value.Ratio626In, "F4") & ", out " & F(kv.Value.Ratio626Out, "F4") & ") sway " & kv.Value.AnySway & " gov " & kv.Value.Governing) : Next
        P("   violations: " & String.Join("; ", r.Violations.Select(Function(t) t.Item1 & "=" & F(t.Item2, "G4"))))
        For Each kv In r.BeamRes : P("   beam " & kv.Key & " " & F(kv.Value.B, "F0") & "x" & F(kv.Value.H, "F0") & " AsTop " & F(kv.Value.AsTop, "F1") & " AsBot " & F(kv.Value.AsBot, "F1") & " | shear Vu(d) " & F(r.BeamShr(kv.Key).Vu / 1000, "F2") & " Av/s " & F(r.BeamShr(kv.Key).AvPerS, "F4") & " s " & F(r.BeamShr(kv.Key).S, "F1") & " " & r.BeamShr(kv.Key).StirrupGov) : Next
        Return cd
    End Function

    Function ReadX(path As String) As Integer()
        Dim t = File.ReadAllText(path).Trim().Split(","c).Where(Function(s) s.Trim() <> "x").Select(Function(s) Integer.Parse(s.Trim())).ToArray()
        Return t
    End Function

    Sub RunCase(m As cSapModel, cd As CaseDef, design As Boolean)
        P("================ case " & cd.Name & " ================")
        Dim map As New EtabsModelMap
        BuildEtabs(m, cd, map)
        Using w As New StreamWriter(Path.Combine(outDir, cd.Name & "_geometry.csv"))
            CheckGeometry(m, cd, map, w)
        End Using
        Chk(m.File.Save(Path.Combine(workDir, "ex2_" & cd.Name & ".edb")), "Save")
        Chk(m.Analyze.SetRunCaseFlag("Modal", False, False), "run flag Modal off")
        Chk(m.Analyze.RunAnalysis(), "RunAnalysis")
        CompareForces(m, cd, map, cd.Name)
        If WithPatterns Then ComparePatternForces(m, cd, map, cd.Name)
        If Not design Then Return
        Chk(m.DesignConcrete.SetCode("ACI 318-14"), "DesignConcrete.SetCode")
        Dim nc As Integer, names() As String = Nothing
        m.RespCombo.GetNameList(nc, names)
        For Each nm In names : m.DesignConcrete.SetComboStrength(nm, nm = "U1" OrElse nm = "U2" OrElse nm.StartsWith("PC")) : Next
        P("design combinations in model: " & String.Join(", ", names))
        DumpDesignSettings(m, map, cd.Analysis, cd.Name & "_default")
        'no live-load patterning in ETABS either (spec §3 [K b], E3): Pattern live load factor (preference 16) = 0
        Chk(m.DesignConcrete.ACI318_14.SetPreference(16, 0.0), "SetPreference PatLLF 0")
        'run A: all members NonSway (spec §10 V2-a), lu ratio 1, K 1, Cm 1, delta program-determined
        SetColumnOverwrites(m, map, cd.Analysis, Nothing, False)
        DumpDesignSettings(m, map, cd.Analysis, cd.Name & "_runA")
        P("StartDesign A ret=" & m.DesignConcrete.StartDesign())
        CompareColumns(m, cd, map, "A_nonsway_vs_code", "code")
        CompareColumns(m, cd, map, "A_nonsway_vs_noex", "noex")
        CompareBeams(m, cd, map)
        DumpConcreteTables(m, cd.Name & "_A")
        'run B: Sway Ordinary in the storeys the program classifies as sway (Q > 0.05)
        Dim sw As Boolean() = cd.Result.NonSway.Select(Function(b) Not b).ToArray()
        SetColumnOverwrites(m, map, cd.Analysis, sw, False)
        P("StartDesign B ret=" & m.DesignConcrete.StartDesign())
        DumpDesignSettings(m, map, cd.Analysis, cd.Name & "_runB")
        CompareColumns(m, cd, map, "B_swayQ_vs_code", "code")
        DumpConcreteTables(m, cd.Name & "_B")
        'run C: NonSway with Dns = Ds = 1 (no magnification) against the program without magnification
        SetColumnOverwrites(m, map, cd.Analysis, Nothing, True)
        P("StartDesign C ret=" & m.DesignConcrete.StartDesign())
        CompareColumns(m, cd, map, "C_nomag", "nomag")
        DumpConcreteTables(m, cd.Name & "_C")
        'back to run A settings for the saved model
        SetColumnOverwrites(m, map, cd.Analysis, Nothing, False)
        P("StartDesign A (final, saved) ret=" & m.DesignConcrete.StartDesign())
        Chk(m.File.Save(Path.Combine(workDir, "ex2_" & cd.Name & ".edb")), "Save after design")
    End Sub

    'V0a: area uniform loads, point/joint loads, wind-related load patterns of a thesis EDB (read only)
    Sub ThesisAreaPointLoads(m As cSapModel)
        Dim na As Integer, an() As String = Nothing
        If m.AreaObj.GetNameList(na, an) = 0 Then P("thesis area objects: " & na)
        Dim nu As Integer, aName() As String = Nothing, lp() As String = Nothing, cs() As String = Nothing, dr() As Integer = Nothing, v() As Double = Nothing
        If na > 0 AndAlso m.AreaObj.GetLoadUniform("All", nu, aName, lp, cs, dr, v, eItemType.Group) = 0 Then
            Dim sums As New Dictionary(Of String, List(Of Double))
            For i As Integer = 0 To nu - 1
                Dim k As String = lp(i) & " dir" & dr(i)
                If Not sums.ContainsKey(k) Then sums(k) = New List(Of Double)
                sums(k).Add(v(i))
            Next
            For Each kv In sums : P("   area uniform loads " & kv.Key & ": " & kv.Value.Count & " items, values " & String.Join(" ", kv.Value.Distinct().Select(Function(x) F(x, "F3"))) & " kN/m2") : Next
        End If
        Dim np As Integer, pn() As String = Nothing, pl() As String = Nothing, pcs() As String = Nothing, pst() As Integer = Nothing, f1() As Double = Nothing, f2() As Double = Nothing, f3() As Double = Nothing, m1() As Double = Nothing, m2() As Double = Nothing, m3() As Double = Nothing
        If m.PointObj.GetLoadForce("All", np, pn, pl, pst, pcs, f1, f2, f3, m1, m2, m3, eItemType.Group) = 0 AndAlso np > 0 Then
            Dim sums As New Dictionary(Of String, Double)
            For i As Integer = 0 To np - 1
                Dim k As String = pl(i) & " F1=" & F(f1(i), "F2") & " F2=" & F(f2(i), "F2") & " F3=" & F(f3(i), "F2")
                sums(k) = If(sums.ContainsKey(k), sums(k) + 1, 1)
            Next
            For Each kv In sums : P("   joint load " & kv.Key & " x" & kv.Value) : Next
        End If
        Dim nd As Integer, dn() As String = Nothing
        Dim nl As Integer, ln() As String = Nothing
        m.LoadPatterns.GetNameList(nl, ln)
        For Each l In ln
            Dim t As eLoadPatternType
            m.LoadPatterns.GetLoadType(l, t)
            P("   pattern type " & l & " = " & t.ToString())
        Next
    End Sub

    'V0b: restraints, diaphragms, frame sections and end points of a thesis EDB (read only)
    Sub ThesisStructure(m As cSapModel)
        Dim np As Integer, pn() As String = Nothing
        m.PointObj.GetNameList(np, pn)
        For Each nm In pn
            Dim x As Double, y As Double, z As Double
            m.PointObj.GetCoordCartesian(nm, x, y, z)
            Dim rr() As Boolean = Nothing
            m.PointObj.GetRestraint(nm, rr)
            Dim dg As String = ""
            Dim dgt As eDiaphragmOption
            m.PointObj.GetDiaphragm(nm, dgt, dg)
            P("   pt " & nm & " (" & F(x, "F2") & "," & F(y, "F2") & "," & F(z, "F2") & ") restraint " & String.Join("", rr.Select(Function(b) If(b, "1", "0"))) & " diaph " & dgt.ToString() & " " & dg)
        Next
        Dim nf As Integer, fn() As String = Nothing
        m.FrameObj.GetNameList(nf, fn)
        For Each nm In fn
            Dim p1 As String = "", p2 As String = "", prop As String = "", sa As String = ""
            m.FrameObj.GetPoints(nm, p1, p2)
            m.FrameObj.GetSection(nm, prop, sa)
            Dim ang As Double, adv As Boolean
            m.FrameObj.GetLocalAxes(nm, ang, adv)
            P("   frame " & nm & " " & p1 & "-" & p2 & " " & prop & " localAngle " & F(ang, "F1"))
        Next
    End Sub

    'V1 (d): thesis EDB (a COPY in the work folder; Sources is read-only)
    Sub ReadThesisEdb(m As cSapModel, src As String)
        P("================ thesis EDB (copy) ================")
        Dim dst As String = Path.Combine(workDir, "thesis_copy", "ornek2_thesis.EDB")
        Directory.CreateDirectory(Path.GetDirectoryName(dst))
        File.Copy(src, dst, True)
        P("source " & src & " (" & New FileInfo(src).Length & " bytes) copied to " & dst)
        Dim r As Integer = m.File.OpenFile(dst)
        P("OpenFile ret=" & r)
        Chk(m.SetPresentUnits(eUnits.kN_m_C), "SetPresentUnits")
        Dim np As Integer, pn() As String = Nothing
        m.PointObj.GetNameList(np, pn)
        Dim xs As New SortedSet(Of Double), ys As New SortedSet(Of Double), zs As New SortedSet(Of Double)
        For Each nm In pn
            Dim x As Double, y As Double, z As Double
            m.PointObj.GetCoordCartesian(nm, x, y, z)
            xs.Add(Math.Round(x, 3)) : ys.Add(Math.Round(y, 3)) : zs.Add(Math.Round(z, 3))
        Next
        P("thesis points " & np & "; X = " & String.Join(" ", xs.Select(Function(v) F(v, "F3"))) & "; Y = " & String.Join(" ", ys.Select(Function(v) F(v, "F3"))) & "; Z = " & String.Join(" ", zs.Select(Function(v) F(v, "F3"))))
        Dim nf As Integer, fnm() As String = Nothing
        m.FrameObj.GetNameList(nf, fnm)
        Dim secs As New Dictionary(Of String, Integer)
        For Each nm In fnm
            Dim prop As String = "", sa As String = ""
            m.FrameObj.GetSection(nm, prop, sa)
            secs(prop) = If(secs.ContainsKey(prop), secs(prop) + 1, 1)
        Next
        P("thesis frames " & nf & "; sections: " & String.Join("; ", secs.Select(Function(kv) kv.Key & " x" & kv.Value)))
        For Each s In secs.Keys
            Dim fn As String = "", mp As String = "", t3 As Double, t2 As Double, col As Integer, nt As String = "", gd As String = ""
            If m.PropFrame.GetRectangle(s, fn, mp, t3, t2, col, nt, gd) = 0 Then P("   section " & s & ": " & mp & " T3 " & F(t3 * 1000, "F0") & " T2 " & F(t2 * 1000, "F0") & " mm")
        Next
        Dim nlp As Integer, lpn() As String = Nothing
        m.LoadPatterns.GetNameList(nlp, lpn)
        For Each l In lpn
            Dim swm As Double
            m.LoadPatterns.GetSelfWTMultiplier(l, swm)
            P("   pattern " & l & " self weight multiplier " & F(swm, "F2"))
        Next
        Dim nd As Integer, frn() As String = Nothing, lp() As String = Nothing, mt() As Integer = Nothing, cs() As String = Nothing, dr() As Integer = Nothing, rd1() As Double = Nothing, rd2() As Double = Nothing, d1() As Double = Nothing, d2() As Double = Nothing, v1() As Double = Nothing, v2() As Double = Nothing
        If m.FrameObj.GetLoadDistributed("All", nd, frn, lp, mt, cs, dr, rd1, rd2, d1, d2, v1, v2, eItemType.Group) = 0 Then
            Dim sums As New Dictionary(Of String, List(Of Double))
            For i As Integer = 0 To nd - 1
                Dim k As String = lp(i) & " dir" & dr(i)
                If Not sums.ContainsKey(k) Then sums(k) = New List(Of Double)
                sums(k).Add(v1(i))
            Next
            For Each kv In sums : P("   distributed loads " & kv.Key & ": " & kv.Value.Count & " items, values " & String.Join(" ", kv.Value.Distinct().Select(Function(v) F(v, "F2"))) & " kN/m") : Next
        End If
        Dim nc As Integer, cn() As String = Nothing
        m.RespCombo.GetNameList(nc, cn)
        For Each c In cn
            Dim n As Integer, ct() As eCNameType = Nothing, cnm() As String = Nothing, sf() As Double = Nothing
            m.RespCombo.GetCaseList(c, n, ct, cnm, sf)
            P("   combo " & c & ": " & String.Join(" + ", Enumerable.Range(0, n).Select(Function(i) F(sf(i), "F2") & " " & cnm(i))))
        Next
    End Sub

    '==================================================================================================================================
    'V3 DEFLECTION LEG (2026-11-20, --deflection; EX2_V3_PLAN §5; supplementary, label ETABS-ESLEMELI). Separate mode: no design, no force comparison, existing modes unchanged.
    'Program side (frozen DLL Deflection2D, replicated step by step here and cross-checked against Deflection2D.PatternedEnvelope): one Ie/Ig per beam group
    '(rD: D state; rEnv: smallest over the all-loaded case and the 24 ACI 6.4.2 patterns), dAfter = 2 dD + (dDL - dD) = dD + dDL per beam and case; Xi = 2.0.
    'ETABS side: each beam is built as TWO frame objects (mid joint); beam I33 modifier = Ie/Ig of the group (analysis D: rD, SD = SW + G; analysis E: rEnv,
    'combos SV00 = SW + G + Q, SV01..SV24 = SW + G + Q_E<beams of the pattern>); columns gross; shear areas ETABS default (Timoshenko, as FemCore).
    'Two ETABS deflection definitions per beam and case (mm, downward positive):
    '  A (ETABS-DOGRUDAN): mid joint U3 relative to the chord of the end joints (includes the in-span shear deflection w L^2 / (8 G As));
    '  B (program definition on ETABS end rotations): L/8 (thI - thJ) - w L^4 / (384 E Ie) (Deflection2D.MidspanDeflection; excludes the in-span shear term).
    'Negative control (analysis D only): I22-only modifier must not change the in-plane deflection; unmodified and I33 = rD runs show the effect of the modifier.
    Public DeflMode As Boolean = False
    ReadOnly CaseX As New Dictionary(Of String, Integer())

    Class DeflCase
        Public Label As String, Combo As String
        Public Loaded As List(Of Integer)
    End Class

    Class JointVal
        Public U3, R2 As Double
    End Class

    Sub BuildEtabsDefl(m As cSapModel, cd As CaseDef, map As EtabsModelMap, halves As Dictionary(Of Integer, String()), mids As Dictionary(Of Integer, String))
        Dim a = cd.Analysis, fm = a.Frame.Model
        Chk(m.InitializeNewModel(eUnits.kN_m_C), "InitializeNewModel")
        Chk(m.File.NewGridOnly(3, 3.3, 3.3, 4, 2, 5.0, 5.0), "NewGridOnly")
        Dim mat As String = "C30"
        Dim s0 = fm.Sections(0)
        Chk(m.PropMaterial.SetMaterial(mat, eMatType.Concrete), "SetMaterial")
        Chk(m.PropMaterial.SetOConcrete_1(mat, 30000.0, False, 1.0, 2, 0, 0.002, 0.003, -0.1), "SetOConcrete_1")
        Chk(m.PropMaterial.SetMPIsotropic(mat, s0.E, 0.2, 0.00001), "SetMPIsotropic")
        Chk(m.PropMaterial.SetWeightAndMass(mat, 1, s0.UnitWeight), "SetWeightAndMass")
        For Each s In fm.Sections
            If Math.Abs(s.E - s0.E) > 1.0E-6 OrElse Math.Abs(s.UnitWeight - s0.UnitWeight) > 1.0E-9 Then P("WARNING section " & s.Name & " has another E / unit weight")
            Chk(m.PropFrame.SetRectangle(s.Name, mat, s.Depth, s.Width), "SetRectangle " & s.Name)
        Next
        Chk(m.LoadPatterns.Add("SW", eLoadPatternType.Dead, 1.0, True), "LoadPatterns SW")
        Chk(m.LoadPatterns.Add("G", eLoadPatternType.SuperDead, 0.0, True), "LoadPatterns G")
        Chk(m.LoadPatterns.Add("Q", eLoadPatternType.Live, 0.0, True), "LoadPatterns Q")
        m.LoadPatterns.SetSelfWTMultiplier("Dead", 0.0)
        For Each pt In fm.Patterns
            If pt.Name.StartsWith("Q_E") Then Chk(m.LoadPatterns.Add(pt.Name, eLoadPatternType.Live, 0.0, True), "LoadPatterns " & pt.Name)
        Next
        For ei As Integer = 0 To fm.Elements.Count - 1
            Dim e = fm.Elements(ei)
            Dim na = fm.Nodes(e.NI), nb2 = fm.Nodes(e.NJ)
            Dim nm As String = ""
            If a.Frame.IsColumn(ei) Then
                Chk(m.FrameObj.AddByCoord(na.X, na.Y, na.Z, nb2.X, nb2.Y, nb2.Z, nm, e.Section.Name, e.Name, "Global"), "AddByCoord " & e.Name)
                map.Frames(ei) = nm
                Dim p1 As String = "", p2 As String = ""
                Chk(m.FrameObj.GetPoints(nm, p1, p2), "GetPoints")
                map.Points(e.NI) = p1 : map.Points(e.NJ) = p2
                Chk(m.FrameObj.SetEndLengthOffset(nm, False, 0.0, 0.0, 0.0), "SetEndLengthOffset " & nm)
            Else
                Dim xm As Double = 0.5 * (na.X + nb2.X), ym As Double = 0.5 * (na.Y + nb2.Y), zm As Double = 0.5 * (na.Z + nb2.Z)
                Dim n1 As String = "", n2 As String = ""
                Chk(m.FrameObj.AddByCoord(na.X, na.Y, na.Z, xm, ym, zm, n1, e.Section.Name, e.Name & "a", "Global"), "AddByCoord " & e.Name & "a")
                Chk(m.FrameObj.AddByCoord(xm, ym, zm, nb2.X, nb2.Y, nb2.Z, n2, e.Section.Name, e.Name & "b", "Global"), "AddByCoord " & e.Name & "b")
                halves(ei) = {n1, n2}
                map.Frames(ei) = n1
                Dim pa As String = "", pm As String = "", pm2 As String = "", pb As String = ""
                Chk(m.FrameObj.GetPoints(n1, pa, pm), "GetPoints a")
                Chk(m.FrameObj.GetPoints(n2, pm2, pb), "GetPoints b")
                If pm <> pm2 Then Throw New InvalidOperationException("mid joint not shared for " & e.Name)
                map.Points(e.NI) = pa : map.Points(e.NJ) = pb : mids(ei) = pm
                For Each h In halves(ei) : Chk(m.FrameObj.SetEndLengthOffset(h, False, 0.0, 0.0, 0.0), "SetEndLengthOffset " & h) : Next
            End If
        Next
        For ni As Integer = 0 To fm.Nodes.Count - 1
            Dim n = fm.Nodes(ni)
            Dim r(5) As Boolean
            For k As Integer = 0 To 5 : r(k) = n.Restraint(k) : Next
            Chk(m.PointObj.SetRestraint(map.Points(ni), r), "SetRestraint " & n.Name)
        Next
        For Each pt In fm.Patterns
            For Each dl In pt.DistLoads
                If a.Frame.IsColumn(dl.Element) Then
                    Chk(m.FrameObj.SetLoadDistributed(map.Frames(dl.Element), pt.Name, 1, dl.Dir, dl.D1, dl.D2, dl.V1, dl.V2, If(dl.IsGlobal, "Global", "Local"), dl.Relative, True), "SetLoadDistributed col")
                Else
                    If Not (dl.Relative AndAlso dl.D1 = 0.0 AndAlso dl.D2 = 1.0 AndAlso dl.V1 = dl.V2) Then Throw New InvalidOperationException("beam load is not a full-length uniform load: " & pt.Name)
                    For Each h In halves(dl.Element)
                        Chk(m.FrameObj.SetLoadDistributed(h, pt.Name, 1, dl.Dir, 0.0, 1.0, dl.V1, dl.V2, If(dl.IsGlobal, "Global", "Local"), True, True), "SetLoadDistributed beam")
                    Next
                End If
            Next
            If pt.PointLoads.Count > 0 OrElse pt.NodalLoads.Count > 0 Then P("WARNING pattern " & pt.Name & " has point/nodal loads (not exported)")
        Next
    End Sub

    Function ReadJoints(m As cSapModel, joints As IEnumerable(Of String), combos As IEnumerable(Of String)) As Dictionary(Of String, Dictionary(Of String, JointVal))
        Dim res As New Dictionary(Of String, Dictionary(Of String, JointVal))
        m.Results.Setup.DeselectAllCasesAndCombosForOutput()
        For Each c In combos : Chk(m.Results.Setup.SetComboSelectedForOutput(c, True), "SetComboSelectedForOutput " & c) : Next
        For Each j In joints.Distinct()
            Dim n As Integer, ob() As String = Nothing, el() As String = Nothing, lc() As String = Nothing, st() As String = Nothing, sn() As Double = Nothing
            Dim u1() As Double = Nothing, u2() As Double = Nothing, u3() As Double = Nothing, r1() As Double = Nothing, r2() As Double = Nothing, r3() As Double = Nothing
            Chk(m.Results.JointDispl(j, eItemTypeElm.ObjectElm, n, ob, el, lc, st, sn, u1, u2, u3, r1, r2, r3), "JointDispl " & j)
            Dim d As New Dictionary(Of String, JointVal)
            For i As Integer = 0 To n - 1 : d(lc(i)) = New JointVal With {.U3 = u3(i), .R2 = r2(i)} : Next
            res(j) = d
        Next
        Return res
    End Function

    Sub RunDeflection(m As cSapModel, cd As CaseDef, x As Integer())
        Dim name As String = cd.Name
        P("================ deflection leg " & name & " ================")
        Dim spec As New FrameSpec2D With {.Groups = 9}
        Dim isFibre As Boolean = x.Length = 24
        Dim prob As New Ex2Problem(spec, New PriceSet With {.Fibre = If(name.StartsWith("F0"), 0.0, 90.0)}, isFibre, ShearModels.ByName("delta", isFibre), 1.0)
        prob.Opts.QCheck = True : prob.Opts.Patterned = True : prob.Opts.BeamAxial = True : prob.Opts.FlexCheck = True : prob.Opts.DeflCheck = True : prob.Opts.DeflPatterned = True
        Dim d = prob.Decode(x)
        Dim res = cd.Result
        Dim a = cd.Analysis, fm = a.Frame.Model
        Dim beamEls As New List(Of Integer)
        For ei As Integer = 0 To fm.Elements.Count - 1
            If Not a.Frame.IsColumn(ei) Then beamEls.Add(ei)
        Next
        Dim pSW As Integer = fm.PatternIndex("SW"), pG As Integer = fm.PatternIndex("G")
        'cases: all loaded + 24 patterns
        Dim cases As New List(Of DeflCase)
        cases.Add(New DeflCase With {.Label = "ALL", .Combo = "SV00", .Loaded = New List(Of Integer)(beamEls)})
        Dim kk As Integer = 0
        For Each c In RcCombos2D.PatternCombos(a.Frame)
            kk += 1
            cases.Add(New DeflCase With {.Label = "PAT" & kk.ToString("00"), .Combo = "SV" & kk.ToString("00"), .Loaded = New List(Of Integer)(c.QOn)})
        Next
        'program Ie ratios (replica of Deflection2D.PatternedEnvelope)
        Dim mBase As New Dictionary(Of Integer, Double()), mQ As New Dictionary(Of Long, Double())
        For Each ei In beamEls
            Dim xs = a.StationX(ei)
            Dim s0 = a.Fs.StationForces(a.R, pSW, ei, xs), s1 = a.Fs.StationForces(a.R, pG, ei, xs)
            Dim b(xs.Length - 1) As Double
            For j As Integer = 0 To xs.Length - 1 : b(j) = s0(j)(5) + s1(j)(5) : Next
            mBase(ei) = b
            For Each e2 In beamEls
                Dim sq = a.Fs.StationForces(a.R, fm.PatternIndex("Q_E" & e2), ei, xs)
                Dim q(xs.Length - 1) As Double
                For j As Integer = 0 To xs.Length - 1 : q(j) = sq(j)(5) : Next
                mQ(CLng(ei) * 100000L + e2) = q
            Next
        Next
        Dim ratioOf = Function(g As String, qon As List(Of Integer)) As Double
                          Dim bd = d.Beams(g), br = res.BeamRes(g)
                          Dim neg As Double = 0.0, pos As Double = 0.0
                          For Each ei In beamEls
                              If fm.Elements(ei).Group <> g Then Continue For
                              Dim b = mBase(ei)
                              For j As Integer = 0 To b.Length - 1
                                  Dim m3 As Double = b(j)
                                  For Each e2 In qon : m3 += mQ(CLng(ei) * 100000L + e2)(j) : Next
                                  neg = Math.Max(neg, -m3) : pos = Math.Max(pos, m3)
                              Next
                          Next
                          Dim igL As Double = bd.B * bd.H ^ 3 / 12.0
                          Return 0.5 * (Deflection2D.Ie(bd.B, bd.H, br.D, br.AsTop, bd.Fc, neg * 1.0E6) + Deflection2D.Ie(bd.B, bd.H, br.D, br.AsBot, bd.Fc, pos * 1.0E6)) / igL
                      End Function
        Dim rD As New Dictionary(Of String, Double), rEnv As New Dictionary(Of String, Double)
        For Each g In a.Frame.BeamGroups
            rD(g) = ratioOf(g, New List(Of Integer))
            Dim mn As Double = Double.MaxValue
            For Each cs In cases : mn = Math.Min(mn, ratioOf(g, cs.Loaded)) : Next
            rEnv(g) = mn
            P("   group " & g & ": Ie/Ig D = " & F(rD(g), "F6") & ", envelope = " & F(rEnv(g), "F6") & " (" & F(d.Beams(g).B, "F0") & "x" & F(d.Beams(g).H, "F0") & ", d " & F(res.BeamRes(g).D, "F1") & ", AsTop " & F(res.BeamRes(g).AsTop, "F1") & ", AsBot " & F(res.BeamRes(g).AsBot, "F1") & ")")
        Next
        'program deflections
        Dim secsD As New Dictionary(Of String, FemSection), secsE As New Dictionary(Of String, FemSection)
        For Each kv In d.Columns
            secsD(kv.Key) = RcFrameBuilder.MakeSection(kv.Key, kv.Value.B, kv.Value.H, kv.Value.Fc, spec.ConcreteUnitWeight, 1.0)
            secsE(kv.Key) = RcFrameBuilder.MakeSection(kv.Key, kv.Value.B, kv.Value.H, kv.Value.Fc, spec.ConcreteUnitWeight, 1.0)
        Next
        For Each kv In d.Beams
            secsD(kv.Key) = RcFrameBuilder.MakeSection(kv.Key, kv.Value.B, kv.Value.H, kv.Value.Fc, spec.ConcreteUnitWeight, rD(kv.Key))
            secsE(kv.Key) = RcFrameBuilder.MakeSection(kv.Key, kv.Value.B, kv.Value.H, kv.Value.Fc, spec.ConcreteUnitWeight, rEnv(kv.Key))
        Next
        Dim fmD = RcFrameBuilder2D.Build(spec, secsD)
        Dim rrD = New FemStatic(fmD.Model).Solve()
        If rrD.Failed Then Throw New InvalidOperationException("deflection D model failed")
        Dim uD As Double() = New Double(rrD.U(fmD.Model.PatternIndex("SW")).Length - 1) {}
        For k As Integer = 0 To uD.Length - 1 : uD(k) = rrD.U(fmD.Model.PatternIndex("SW"))(k) + rrD.U(fmD.Model.PatternIndex("G"))(k) : Next
        Dim fmE = RcFrameBuilder2D.Build(spec, secsE)
        For Each ei In beamEls
            Dim pq As New FemPattern With {.Name = "QD_E" & ei, .SelfWeightMultiplier = 0.0}
            pq.DistLoads.Add(New FemDistLoad With {.Element = ei, .Dir = 10, .IsGlobal = True, .Relative = True, .D1 = 0, .D2 = 1, .V1 = spec.LiveLine, .V2 = spec.LiveLine})
            fmE.Model.Patterns.Add(pq)
        Next
        Dim rrE = New FemStatic(fmE.Model).Solve()
        If rrE.Failed Then Throw New InvalidOperationException("deflection envelope model failed")
        Dim ecm As New Dictionary(Of Integer, Double), igM As New Dictionary(Of Integer, Double), wSelf As New Dictionary(Of Integer, Double)
        For Each ei In beamEls
            Dim bd = d.Beams(fm.Elements(ei).Group)
            ecm(ei) = 4700.0 * Math.Sqrt(bd.Fc) * 1000.0
            igM(ei) = bd.B * bd.H ^ 3 / 12.0 * 1.0E-12
            wSelf(ei) = spec.ConcreteUnitWeight * bd.B * bd.H * 1.0E-6
        Next
        Dim progD As New Dictionary(Of Integer, Double), progDL As New Dictionary(Of Integer, Double())
        Dim uDa()() As Double = {uD}
        For Each ei In beamEls
            progD(ei) = Deflection2D.MidspanDeflection(uDa, fmD, ei, wSelf(ei) + spec.DeadLine, ecm(ei) * igM(ei) * rD(fm.Elements(ei).Group)) * 1000.0
            progDL(ei) = New Double(cases.Count - 1) {}
        Next
        For ci As Integer = 0 To cases.Count - 1
            Dim n As Integer = rrE.U(fmE.Model.PatternIndex("SW")).Length
            Dim u(n - 1) As Double
            For k As Integer = 0 To n - 1 : u(k) = rrE.U(fmE.Model.PatternIndex("SW"))(k) + rrE.U(fmE.Model.PatternIndex("G"))(k) : Next
            For Each e2 In cases(ci).Loaded
                Dim uq = rrE.U(fmE.Model.PatternIndex("QD_E" & e2))
                For k As Integer = 0 To n - 1 : u(k) += uq(k) : Next
            Next
            Dim ua()() As Double = {u}
            For Each ei In beamEls
                progDL(ei)(ci) = Deflection2D.MidspanDeflection(ua, fmE, ei, wSelf(ei) + spec.DeadLine + If(cases(ci).Loaded.Contains(ei), spec.LiveLine, 0.0), ecm(ei) * igM(ei) * rEnv(fm.Elements(ei).Group)) * 1000.0
            Next
        Next
        Dim dllRatio = Deflection2D.PatternedEnvelope(spec, d, res)
        Dim maxDllDiff As Double = 0.0, progWorst As Double = 0.0
        Dim progRatio As New Dictionary(Of Integer, Double)
        For bi As Integer = 0 To beamEls.Count - 1
            Dim ei = beamEls(bi)
            Dim lim As Double = fm.Elements(ei).Length * 1000.0 / 480.0
            Dim wr As Double = Double.NegativeInfinity
            For ci As Integer = 0 To cases.Count - 1 : wr = Math.Max(wr, (progD(ei) + progDL(ei)(ci)) / lim) : Next
            progRatio(ei) = wr : progWorst = Math.Max(progWorst, wr)
            maxDllDiff = Math.Max(maxDllDiff, Math.Abs(wr - dllRatio(bi)))
        Next
        P("program side: worst l/480 ratio " & F(progWorst, "F4") & " (replica) vs DLL PatternedEnvelope worst " & F(dllRatio.Max(), "F4") & "; max element difference replica-DLL " & F(maxDllDiff, "E2"))

        'ETABS model
        Dim map As New EtabsModelMap, halves As New Dictionary(Of Integer, String()), mids As New Dictionary(Of Integer, String)
        BuildEtabsDefl(m, cd, map, halves, mids)
        Chk(m.RespCombo.Add("SD", 0), "RespCombo.Add SD")
        Chk(m.RespCombo.SetCaseList("SD", eCNameType.LoadCase, "SW", 1.0), "SD SW") : Chk(m.RespCombo.SetCaseList("SD", eCNameType.LoadCase, "G", 1.0), "SD G")
        For Each cs In cases
            Chk(m.RespCombo.Add(cs.Combo, 0), "RespCombo.Add " & cs.Combo)
            Chk(m.RespCombo.SetCaseList(cs.Combo, eCNameType.LoadCase, "SW", 1.0), cs.Combo & " SW") : Chk(m.RespCombo.SetCaseList(cs.Combo, eCNameType.LoadCase, "G", 1.0), cs.Combo & " G")
            If cs.Label = "ALL" Then
                Chk(m.RespCombo.SetCaseList(cs.Combo, eCNameType.LoadCase, "Q", 1.0), cs.Combo & " Q")
            Else
                For Each e2 In cs.Loaded : Chk(m.RespCombo.SetCaseList(cs.Combo, eCNameType.LoadCase, "Q_E" & e2, 1.0), cs.Combo & " Q_E") : Next
            End If
        Next
        Chk(m.File.Save(Path.Combine(workDir, "ex2_" & name & "_defl.edb")), "Save")
        Chk(m.Analyze.SetRunCaseFlag("Modal", False, False), "run flag Modal off")
        Dim setMods = Sub(kind As String, ratio As Dictionary(Of String, Double))
                          m.SetModelIsLocked(False)
                          For Each ei In beamEls
                              Dim r As Double = If(kind = "none", 1.0, ratio(fm.Elements(ei).Group))
                              Dim mods() As Double = {1.0, 1.0, 1.0, 1.0, If(kind = "I22", r, 1.0), If(kind = "I33", r, 1.0), 1.0, 1.0}
                              For Each h In halves(ei) : Chk(m.FrameObj.SetModifiers(h, mods, eItemType.Objects), "SetModifiers " & h) : Next
                          Next
                      End Sub
        Dim allJoints As New List(Of String)
        For Each ei In beamEls
            allJoints.Add(map.Points(fm.Elements(ei).NI)) : allJoints.Add(map.Points(fm.Elements(ei).NJ)) : allJoints.Add(mids(ei))
        Next
        'definitions A (mid joint) and B (program formula on end rotations); EI = Ec Ig ratio, w in kN/m
        Dim defA = Function(jv As Dictionary(Of String, Dictionary(Of String, JointVal)), ei As Integer, cmb As String) As Double
                       Dim e = fm.Elements(ei)
                       Dim ui As Double = jv(map.Points(e.NI))(cmb).U3, uj As Double = jv(map.Points(e.NJ))(cmb).U3, um As Double = jv(mids(ei))(cmb).U3
                       Return -(um - 0.5 * (ui + uj)) * 1000.0
                   End Function
        Dim defB = Function(jv As Dictionary(Of String, Dictionary(Of String, JointVal)), ei As Integer, cmb As String, w As Double, ratio As Double) As Double
                       Dim e = fm.Elements(ei)
                       Dim thI As Double = -jv(map.Points(e.NI))(cmb).R2, thJ As Double = -jv(map.Points(e.NJ))(cmb).R2
                       Dim L As Double = e.Length
                       Return -(L / 8.0 * (thI - thJ) - w * L ^ 4 / (384.0 * ecm(ei) * igM(ei) * ratio)) * 1000.0
                   End Function
        Dim solve = Sub()
                        Chk(m.Analyze.RunAnalysis(), "RunAnalysis")
                    End Sub
        'analysis D variants: unmodified, I22 only (negative control), I33 = rD
        Dim dA0 As New Dictionary(Of Integer, Double), dA22 As New Dictionary(Of Integer, Double), dA33 As New Dictionary(Of Integer, Double), dB33 As New Dictionary(Of Integer, Double)
        setMods("none", Nothing) : solve()
        Dim jv0 = ReadJoints(m, allJoints, {"SD"})
        For Each ei In beamEls : dA0(ei) = defA(jv0, ei, "SD") : Next
        setMods("I22", rD) : solve()
        Dim jv22 = ReadJoints(m, allJoints, {"SD"})
        For Each ei In beamEls : dA22(ei) = defA(jv22, ei, "SD") : Next
        setMods("I33", rD) : solve()
        Dim jv33 = ReadJoints(m, allJoints, {"SD"})
        For Each ei In beamEls
            dA33(ei) = defA(jv33, ei, "SD")
            dB33(ei) = defB(jv33, ei, "SD", wSelf(ei) + spec.DeadLine, rD(fm.Elements(ei).Group))
        Next
        Dim ncMaxAbs As Double = 0.0, ncMaxRelChange As Double = 0.0, ncMinRelChange As Double = Double.MaxValue
        For Each ei In beamEls
            ncMaxAbs = Math.Max(ncMaxAbs, Math.Abs(dA22(ei) - dA0(ei)))
            Dim rc As Double = Math.Abs(dA33(ei) - dA0(ei)) / Math.Max(Math.Abs(dA0(ei)), 1.0E-12)
            ncMaxRelChange = Math.Max(ncMaxRelChange, rc) : ncMinRelChange = Math.Min(ncMinRelChange, rc)
        Next
        P("negative control (analysis D, definition A): max |dD(I22-only) - dD(unmodified)| = " & F(ncMaxAbs, "E3") & " mm; relative change of dD with I33 = rD vs unmodified: min " & F(ncMinRelChange, "P2") & ", max " & F(ncMaxRelChange, "P2"))
        'analysis E: I33 = rEnv, all combos
        setMods("I33", rEnv) : solve()
        Dim jvE = ReadJoints(m, allJoints, cases.Select(Function(c) c.Combo))
        Dim worstA As New Dictionary(Of Integer, Double), worstB As New Dictionary(Of Integer, Double)
        Dim maxRelDiffB As Double = 0.0, maxAbsDiffB As Double = 0.0, maxRelDiffA As Double = 0.0, maxShearErr As Double = 0.0, maxShear As Double = 0.0, worstBCase As String = ""
        Using w As New StreamWriter(Path.Combine(outDir, name & "_deflection.csv"))
            w.WriteLine("element,group,span_m,case,IeIg_D,IeIg_env,dD_prog_mm,dDL_prog_mm,dAfter_prog_mm,ratio480_prog,dD_B_mm,dDL_B_mm,dAfter_B_mm,ratio480_B,dD_A_mm,dDL_A_mm,dAfter_A_mm,ratio480_A,shear_term_analytic_mm")
            For Each ei In beamEls
                Dim e = fm.Elements(ei)
                Dim lim As Double = e.Length * 1000.0 / 480.0
                worstA(ei) = Double.NegativeInfinity : worstB(ei) = Double.NegativeInfinity
                Dim bd = d.Beams(e.Group)
                Dim gShear As Double = ecm(ei) / 2.4 * (5.0 / 6.0 * bd.B * bd.H * 1.0E-6)
                For ci As Integer = 0 To cases.Count - 1
                    Dim cmb As String = cases(ci).Combo
                    Dim wDL As Double = wSelf(ei) + spec.DeadLine + If(cases(ci).Loaded.Contains(ei), spec.LiveLine, 0.0)
                    Dim dDLA As Double = defA(jvE, ei, cmb), dDLB As Double = defB(jvE, ei, cmb, wDL, rEnv(e.Group))
                    Dim dAfP As Double = progD(ei) + progDL(ei)(ci)
                    Dim dAfB As Double = dB33(ei) + dDLB, dAfA As Double = dA33(ei) + dDLA
                    Dim shearTerm As Double = wDL * e.Length ^ 2 / (8.0 * gShear) * 1000.0
                    w.WriteLine(String.Join(",", e.Name, e.Group, F(e.Length, "F3"), cases(ci).Label, F(rD(e.Group), "F6"), F(rEnv(e.Group), "F6"), F(progD(ei), "F4"), F(progDL(ei)(ci), "F4"), F(dAfP, "F4"), F(dAfP / lim, "F5"), F(dB33(ei), "F4"), F(dDLB, "F4"), F(dAfB, "F4"), F(dAfB / lim, "F5"), F(dA33(ei), "F4"), F(dDLA, "F4"), F(dAfA, "F4"), F(dAfA / lim, "F5"), F(shearTerm, "F4")))
                    worstA(ei) = Math.Max(worstA(ei), dAfA / lim) : worstB(ei) = Math.Max(worstB(ei), dAfB / lim)
                    Dim rel As Double = Math.Abs(dAfB - dAfP) / Math.Abs(dAfP)
                    If rel > maxRelDiffB Then maxRelDiffB = rel : worstBCase = e.Name & " " & cases(ci).Label
                    maxAbsDiffB = Math.Max(maxAbsDiffB, Math.Abs(dAfB - dAfP))
                    maxRelDiffA = Math.Max(maxRelDiffA, Math.Abs(dAfA - dAfP) / Math.Abs(dAfP))
                    'A - B should equal the in-span shear deflection (D part: wD; DL part: wDL)
                    Dim shD As Double = (wSelf(ei) + spec.DeadLine) * e.Length ^ 2 / (8.0 * gShear) * 1000.0
                    maxShearErr = Math.Max(maxShearErr, Math.Abs((dAfA - dAfB) - (shD + shearTerm)))
                    maxShear = Math.Max(maxShear, shD + shearTerm)
                Next
            Next
        End Using
        Dim wA As Double = worstA.Values.Max(), wB As Double = worstB.Values.Max()
        P("RESULT " & name & ": worst l/480 ratio program " & F(progWorst, "F4") & " | ETABS-B (program definition on ETABS rotations) " & F(wB, "F4") & " | ETABS-A (mid joint, includes in-span shear) " & F(wA, "F4"))
        P("RESULT " & name & ": B vs program: max |d dAfter| " & F(maxAbsDiffB, "E3") & " mm, max relative " & F(maxRelDiffB, "P4") & " (" & worstBCase & "); A vs program max relative " & F(maxRelDiffA, "P3") & "; (A - B) vs analytic in-span shear term: max error " & F(maxShearErr, "E3") & " mm, largest shear term in dAfter " & F(maxShear, "F4") & " mm")
        For Each ei In beamEls
            P("   " & fm.Elements(ei).Name & " " & fm.Elements(ei).Group & " L " & F(fm.Elements(ei).Length, "F2") & " ratio: program " & F(progRatio(ei), "F4") & ", B " & F(worstB(ei), "F4") & ", A " & F(worstA(ei), "F4"))
        Next
        Chk(m.File.Save(Path.Combine(workDir, "ex2_" & name & "_defl.edb")), "Save after")
    End Sub

    Function Main(args() As String) As Integer
        outDir = args(0) : workDir = args(1)
        Directory.CreateDirectory(outDir) : Directory.CreateDirectory(workDir)
        P("EtabsEx2V3 start " & DateTime.Now.ToString("s"))
        For Each t In {GetType(Ex2Problem), GetType(FemModel), GetType(PriceSet), GetType(ColumnDesign)}
            Using fs = File.OpenRead(t.Assembly.Location)
                Using sha = System.Security.Cryptography.SHA256.Create()
                    P(Path.GetFileName(t.Assembly.Location) & " sha256=" & BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "").ToLowerInvariant())
                End Using
            End Using
        Next
        'cases: args(2..) = NAME=path (x vector file; 18 or 24 integers); optional --dry as last argument
        'V0a thesis-EDB reader (Ö3 load interpretation; 2026-11-21): --thesis=<edb path>; opens a COPY, prints frame/area/point loads, patterns, combinations
        For Each ta In args.Skip(2)
            If ta.StartsWith("--thesis=") Then
                Dim h0 As cHelper = New Helper()
                Dim o0 As cOAPI = h0.CreateObjectProgID("CSI.ETABS.API.ETABSObject")
                Chk(o0.ApplicationStart(), "ApplicationStart")
                Try
                    Dim m0 As cSapModel = o0.SapModel
                    ReadThesisEdb(m0, ta.Substring(9))
                    ThesisAreaPointLoads(m0)
                    ThesisStructure(m0)
                Catch ex As Exception
                    P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message)
                Finally
                    Try : o0.ApplicationExit(False) : Catch : End Try
                    File.WriteAllText(Path.Combine(outDir, "thesis_read_log.txt"), log.ToString())
                End Try
                Return 0
            End If
        Next
        Dim cases As New List(Of CaseDef)
        For i As Integer = 2 To args.Length - 1
            If args(i) = "--dry" Then Continue For
            If args(i) = "--patterns" Then WithPatterns = True : Continue For
            If args(i) = "--deflection" Then DeflMode = True : Continue For
            If args(i).StartsWith("--gscale=") Then GScale = Double.Parse(args(i).Substring(9), ci) : P("R8 gravity scale = " & GScale.ToString("F4", ci)) : Continue For
            Dim kv = args(i).Split(New Char() {"="c}, 2)
            Dim xx As Integer() = ReadX(kv(1)) : CaseX(kv(0)) = xx : cases.Add(MakeCase(kv(0), xx))
        Next
        If args.Contains("--dry") Then
            File.WriteAllText(Path.Combine(outDir, "etabs_ex2_log.txt"), log.ToString())
            Return 0
        End If

        Dim helper As cHelper = New Helper()
        Dim obj As cOAPI = helper.CreateObjectProgID("CSI.ETABS.API.ETABSObject")
        Chk(obj.ApplicationStart(), "ApplicationStart")
        Dim m As cSapModel = obj.SapModel
        Dim ver As String = "", vn As Double = 0
        m.GetVersion(ver, vn)
        P("ETABS version " & ver & " (" & vn.ToString(ci) & ")")
        Try
            For Each cd In cases : If DeflMode Then RunDeflection(m, cd, CaseX(cd.Name)) Else RunCase(m, cd, True)
            Next
        Catch ex As Exception
            P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
            File.WriteAllText(Path.Combine(outDir, "etabs_ex2_log.txt"), log.ToString())
        End Try
        Return 0
    End Function
End Module
