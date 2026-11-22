Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports ETABSv1
Imports FemCore
Imports FemRcModel

'V2 FEM <-> ETABS 22 comparison on the Ex1 trial design: the FemCore model (gross for gravity, cracked for modal / response spectrum) is rebuilt in ETABS through the OAPI
'with identical sections, rigid zones, diaphragms, patterns (beam loads copied from the FemCore patterns), mass source and TBDY spectrum.
'Compared: static member face forces (G, Q, S; gross and cracked), periods, base shear, joint displacements and member forces of the RS cases.
Module Program
    Dim ci As CultureInfo = CultureInfo.InvariantCulture
    Dim log As New System.Text.StringBuilder
    Dim dbgCount As Integer

    Sub P(s As String)
        Console.WriteLine(s) : log.AppendLine(s)
    End Sub

    Sub Chk(ret As Integer, what As String)
        If ret <> 0 Then P("ETABS ERROR ret=" & ret & " in " & what)
    End Sub

    Public V3Design As Ex1Design, V3Res As Ex1Result, V3Fibs As Dictionary(Of String, BeamFibre), V3Defs As Dictionary(Of String, RcSectionDef)
    Public WorkDir As String = "C:/etabs_v3_work/ex1_run"

    Function Defs() As Dictionary(Of String, RcSectionDef)
        If V3Defs IsNot Nothing Then Return V3Defs
        Dim d As New Dictionary(Of String, RcSectionDef)
        For Each pos In {"Corner", "Edge", "Inter"}
            Dim c12 As Double = 500.0, c34 As Double = 400.0
            If Environment.GetEnvironmentVariable("COL12") <> Nothing Then c12 = Double.Parse(Environment.GetEnvironmentVariable("COL12"), ci)      'V2d: smaller columns to reach D/C 0.8-1.2
            If Environment.GetEnvironmentVariable("COL34") <> Nothing Then c34 = Double.Parse(Environment.GetEnvironmentVariable("COL34"), ci)
            Dim h12 As Double = c12
            If Environment.GetEnvironmentVariable("COL12H") <> Nothing Then h12 = Double.Parse(Environment.GetEnvironmentVariable("COL12H"), ci)    'rectangular S12 column: B = COL12, H = COL12H
            d("C" & pos & "_S12") = New RcSectionDef With {.B = c12, .H = h12, .Fc = 30.0}
            d("C" & pos & "_S34") = New RcSectionDef With {.B = c34, .H = c34, .Fc = 30.0}
        Next
        For Each dd In {"x", "y"}
            For Each sg In {"_S12", "_S34"}
                d("B" & dd & sg) = New RcSectionDef With {.B = 300.0, .H = 600.0, .Fc = 30.0}
            Next
        Next
        Return d
    End Function

    Sub BuildEtabs(m As cSapModel, fm As FemModel, pts As Dictionary(Of Integer, String), frames As Dictionary(Of Integer, String))
        Chk(m.InitializeNewModel(eUnits.kN_m_C), "InitializeNewModel")
        Chk(m.File.NewGridOnly(4, 3.0, 3.0, 4, 3, 5.0, 5.0), "NewGridOnly")
        'materials and sections
        Dim mats As New HashSet(Of String)
        For Each s In fm.Sections
            If mats.Add(s.MaterialName) Then
                Chk(m.PropMaterial.SetMaterial(s.MaterialName, eMatType.Concrete), "SetMaterial")
                Chk(m.PropMaterial.SetMPIsotropic(s.MaterialName, s.E, 0.2, 0.00001), "SetMPIsotropic")
                Chk(m.PropMaterial.SetWeightAndMass(s.MaterialName, 1, s.UnitWeight), "SetWeightAndMass w")
                Chk(m.PropMaterial.SetWeightAndMass(s.MaterialName, 2, s.UnitMass), "SetWeightAndMass m")
            End If
            Chk(m.PropFrame.SetRectangle(s.Name, s.MaterialName, s.Depth, s.Width), "SetRectangle " & s.Name)
        Next
        'patterns
        For Each pt In fm.Patterns
            Dim typ As eLoadPatternType = If(pt.Name = "G", eLoadPatternType.Dead, If(pt.Name = "S", eLoadPatternType.Snow, eLoadPatternType.Live))
            Chk(m.LoadPatterns.Add(pt.Name, typ, pt.SelfWeightMultiplier, True), "LoadPatterns.Add " & pt.Name)
        Next
        'frames
        For ei As Integer = 0 To fm.Elements.Count - 1
            Dim e = fm.Elements(ei)
            Dim a = fm.Nodes(e.NI), b = fm.Nodes(e.NJ)
            Dim nm As String = ""
            Chk(m.FrameObj.AddByCoord(a.X, a.Y, a.Z, b.X, b.Y, b.Z, nm, e.Section.Name, e.Name, "Global"), "AddByCoord " & e.Name)
            frames(ei) = nm
            Dim p1 As String = "", p2 As String = ""
            Chk(m.FrameObj.GetPoints(nm, p1, p2), "GetPoints")
            pts(e.NI) = p1 : pts(e.NJ) = p2
            Chk(m.FrameObj.SetEndLengthOffset(nm, False, e.OffsetI, e.OffsetJ, e.RigidZone), "SetEndLengthOffset " & nm)
        Next
        'restraints and diaphragms
        For d As Integer = 0 To fm.DiaphragmCount - 1
            Chk(m.Diaphragm.SetDiaphragm("D" & (d + 1), False), "SetDiaphragm")
        Next
        For ni As Integer = 0 To fm.Nodes.Count - 1
            Dim n = fm.Nodes(ni)
            If Not pts.ContainsKey(ni) Then Continue For
            If n.Restraint(0) Then
                Dim r() As Boolean = {True, True, True, True, True, True}
                Chk(m.PointObj.SetRestraint(pts(ni), r), "SetRestraint")
            End If
            If n.Diaphragm >= 0 Then Chk(m.PointObj.SetDiaphragm(pts(ni), eDiaphragmOption.DefinedDiaphragm, "D" & (n.Diaphragm + 1)), "PointObj.SetDiaphragm")
        Next
        'loads
        For Each pt In fm.Patterns
            For Each dl In pt.DistLoads
                Chk(m.FrameObj.SetLoadDistributed(frames(dl.Element), pt.Name, 1, dl.Dir, dl.D1, dl.D2, dl.V1, dl.V2, If(dl.IsGlobal, "Global", "Local"), dl.Relative, False), "SetLoadDistributed")
            Next
            If pt.PointLoads.Count > 0 OrElse pt.NodalLoads.Count > 0 Then P("WARNING pattern " & pt.Name & " has point/nodal loads (not exported)")
        Next
    End Sub

    Sub SetCracked(m As cSapModel, cracked As FemModel)
        For Each s In cracked.Sections
            Dim mod8() As Double = CType(s.Modifier.Clone(), Double())
            Chk(m.PropFrame.SetModifiers(s.Name, mod8), "SetModifiers " & s.Name)
        Next
    End Sub

    Sub SetMassSourceAndRs(m As cSapModel, cr As FrameAnalysis, tpName As String)
        'mass source G + 0.3 Q + 0.3 S, lateral only, no self mass
        Dim ver As Integer = 0, keys() As String = {"Name", "IsDefault", "IncLateral", "IncVertical", "LumpMass", "SourceSelf", "SourceAdded", "SourceLoads", "LoadPattern", "Multiplier"}
        Dim data() As String = {
            "MsSrc1", "Yes", "Yes", "No", "Yes", "No", "No", "Yes", "G", "1",
            "MsSrc1", "", "", "", "", "", "", "", "Q", "0.3",
            "MsSrc1", "", "", "", "", "", "", "", "S", "0.3"}
        Dim msVar As String = Environment.GetEnvironmentVariable("MSVAR")
        If msVar = "1" Then data = {"MsSrc1", "Yes", "Yes", "No", "Yes", "Yes", "No", "No", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", ""}.Take(10).ToArray()
        Chk(m.DatabaseTables.SetTableForEditingArray("Mass Source Definition", ver, keys, If(msVar = "1", 1, 3), data), "Mass Source table")
        'response spectrum function (values in g; SF = g)
        Dim sp = cr.Cracked.Model.Spectra(0)
        Dim fk() As String = {"Name", "Period", "Value", "DampRatio"}
        Dim fd As New List(Of String)
        For i As Integer = 0 To sp.T.Length - 1
            fd.AddRange({"SPD", sp.T(i).ToString("R", ci), sp.Sa(i).ToString("R", ci), "0.05"})
        Next
        Dim ver2 As Integer = 0
        Chk(m.DatabaseTables.SetTableForEditingArray("Functions - Response Spectrum - User Defined", ver2, fk, sp.T.Length, fd.ToArray()), "RS function table")
        Dim nf As Integer, ni As Integer, nw As Integer, ne As Integer, lg As String = ""
        Chk(m.DatabaseTables.ApplyEditedTables(True, nf, ne, nw, ni, lg), "ApplyEditedTables")
        P("tables applied: fatal=" & nf & " errors=" & ne & " warnings=" & nw)
        If nf + ne > 0 Then P(lg)
        DumpTable(m, "Mass Source Definition")
        Chk(m.LoadCases.ModalEigen.SetNumberModes("Modal", 12, 1), "SetNumberModes")
        For Each nm In {"EX", "EY"}
            Chk(m.LoadCases.ResponseSpectrum.SetCase(nm), "RS SetCase " & nm)
            Dim ln() As String = {If(nm = "EX", "U1", "U2")}, fn() As String = {"SPD"}, sf() As Double = {FrameModel.G}, cs() As String = {"Global"}, an() As Double = {0.0}
            Chk(m.LoadCases.ResponseSpectrum.SetLoads(nm, 1, ln, fn, sf, cs, an), "RS SetLoads " & nm)
            Chk(m.LoadCases.ResponseSpectrum.SetModalCase(nm, "Modal"), "RS SetModalCase")
            Chk(m.LoadCases.ResponseSpectrum.SetEccentricity(nm, RcCombos.AccidentalEcc), "RS SetEccentricity")
        Next
    End Sub

    Sub DumpTable(m As cSapModel, key As String)
        Dim v As Integer, fi() As String = Nothing, nrec As Integer, td() As String = Nothing
        Dim r = m.DatabaseTables.GetTableForEditingArray(key, "", v, fi, nrec, td)
        P("table " & key & " ret=" & r & " records=" & nrec & " fields=" & If(fi Is Nothing, "-", String.Join("|", fi)))
        If td IsNot Nothing AndAlso fi IsNot Nothing Then
            For i As Integer = 0 To nrec - 1
                P("   " & String.Join("|", td.Skip(i * fi.Length).Take(fi.Length)))
            Next
        End If
    End Sub

    Class FrameForces
        Public Sta As New List(Of Double), Pv As New List(Of Double), V2 As New List(Of Double), V3 As New List(Of Double), T As New List(Of Double), M2 As New List(Of Double), M3 As New List(Of Double)
    End Class

    Function GetForces(m As cSapModel, frame As String, case_ As String) As FrameForces
        Dim n As Integer, obj() As String = Nothing, os() As Double = Nothing, el() As String = Nothing, es() As Double = Nothing, lc() As String = Nothing, st() As String = Nothing, sn() As Double = Nothing
        Dim pP() As Double = Nothing, v2() As Double = Nothing, v3() As Double = Nothing, t() As Double = Nothing, m2() As Double = Nothing, m3() As Double = Nothing
        Dim r = m.Results.FrameForce(frame, eItemTypeElm.ObjectElm, n, obj, os, el, es, lc, st, sn, pP, v2, v3, t, m2, m3)
        Dim o As New FrameForces
        If dbgCount < 3 Then dbgCount += 1 : P("FrameForce(" & frame & ") ret=" & r & " n=" & n & If(n > 0, " case0=" & lc(0) & " step0='" & st(0) & "'", ""))
        For i As Integer = 0 To n - 1
            If lc(i) <> case_ Then Continue For
            If st(i) <> "" AndAlso st(i) <> "Max" AndAlso st(i) <> "Single Value" Then Continue For
            o.Sta.Add(os(i)) : o.Pv.Add(pP(i)) : o.V2.Add(v2(i)) : o.V3.Add(v3(i)) : o.T.Add(t(i)) : o.M2.Add(m2(i)) : o.M3.Add(m3(i))
        Next
        Return o
    End Function

    'compares ETABS first / last station internal forces with the FemCore face forces f (12). Internal force at the I end = -(force on the element), at the J end = +(force on the element).
    Sub CompareStatic(m As cSapModel, fm As FemModel, frames As Dictionary(Of Integer, String), pattern As String, faces As Double()(), tag As String)
        Dim maxRef As Double() = {0, 0, 0}, maxDiff As Double() = {0, 0, 0}
        Dim worst As String = ""
        Dim idx As Integer = 0
        Dim rows As New List(Of Tuple(Of Double, String))
        For ei As Integer = 0 To fm.Elements.Count - 1
            Dim ff = GetForces(m, frames(ei), pattern)
            If ff.Sta.Count < 2 Then Continue For
            Dim i0 As Integer = ff.Sta.IndexOf(ff.Sta.Min()), i1 As Integer = ff.Sta.IndexOf(ff.Sta.Max())
            Dim f = faces(ei)
            'P, V2, M3 at both ends (tension positive in ETABS P: FemCore f(0) force on element at I along +axis1 -> internal P = -f(0)?)
            Dim ref() As Double = {f(0), f(1), f(5), f(6), f(7), f(11)}
            Dim got() As Double = {ff.Pv(i0), ff.V2(i0), ff.M3(i0), ff.Pv(i1), ff.V2(i1), ff.M3(i1)}
            Dim sgn() As Double = {-1, -1, -1, 1, 1, 1}
            If pattern = "G" Then rows.Add(Tuple.Create(Math.Abs(got(2) + ref(2)) + Math.Abs(got(5) - ref(5)), frames(ei) & " M3 I: ETABS " & got(2).ToString("F2", ci) & " FemCore " & (-ref(2)).ToString("F2", ci) & " | J: ETABS " & got(5).ToString("F2", ci) & " FemCore " & ref(5).ToString("F2", ci) & " | P I: " & got(0).ToString("F1", ci) & " vs " & (-ref(0)).ToString("F1", ci)))
            For q As Integer = 0 To 5
                Dim k As Integer = If(q Mod 3 = 0, 0, If(q Mod 3 = 1, 1, 2))
                Dim rv As Double = sgn(q) * ref(q)
                maxRef(k) = Math.Max(maxRef(k), Math.Abs(rv))
                Dim dv As Double = Math.Abs(got(q) - rv)
                If dv > maxDiff(k) Then maxDiff(k) = dv : If k = 2 Then worst = frames(ei) & " end" & (q \ 3)
            Next
        Next
        If rows.Count > 0 Then
            For Each rw In rows.OrderByDescending(Function(t) t.Item1).Take(6) : P("   worst " & tag & " " & rw.Item2) : Next
        End If
        P(tag & " " & pattern & ": max|P| " & maxRef(0).ToString("F1", ci) & " diff " & maxDiff(0).ToString("F3", ci) & " kN | max|V2| " & maxRef(1).ToString("F1", ci) & " diff " & maxDiff(1).ToString("F3", ci) & " kN | max|M3| " & maxRef(2).ToString("F1", ci) & " diff " & maxDiff(2).ToString("F3", ci) & " kNm (" & (100.0 * maxDiff(2) / Math.Max(maxRef(2), 1.0E-9)).ToString("F3", ci) & " %, worst " & worst & ")")
    End Sub

    Sub Main()
        If Environment.GetEnvironmentVariable("SFRCX") <> Nothing Then SfrcX.Run(Environment.GetEnvironmentVariable("SFRCX")) : Return
        Dim v3Mode As String = ""
        Dim v3Args = Environment.GetCommandLineArgs().Skip(1).ToArray()
        Dim GetA = Function(nm As String, def As String) As String
                       For Each a In v3Args
                           If a.StartsWith("--" & nm & "=") Then Return a.Substring(nm.Length + 3)
                       Next
                       Return def
                   End Function
        Dim xs As String = GetA("x", "")
        If xs = "" AndAlso GetA("xfile", "") <> "" Then xs = File.ReadAllText(GetA("xfile", "")).Replace(vbCr, "").Replace(vbLf, ",").Trim(","c)
        If xs <> "" Then
            v3Mode = GetA("mode", "all")
            WorkDir = GetA("work", WorkDir)
            Directory.CreateDirectory(WorkDir)
            Dim outDir As String = GetA("out", WorkDir)
            Directory.CreateDirectory(outDir)
            If GetA("nomag", "0") = "1" Then Environment.SetEnvironmentVariable("NOMAG", "1")
            Dim xv As Integer() = xs.Split(New Char() {","c, " "c}, StringSplitOptions.RemoveEmptyEntries).Select(Function(s) Integer.Parse(s)).ToArray()
            Dim useFibre As Boolean = GetA("fibre", "0") = "1"
            Dim prs As New RcCore.PriceSet With {.Fibre = Double.Parse(GetA("fibreprice", "90"), ci)}
            Dim dd3 As New TbdyParams With {.SDS = 0.294, .SD1 = 0.091}
            Dim sp3 As New FrameSpec, tp3 As New TbdyParams
            Dim prob As New Ex1Problem(sp3, tp3, dd3, prs, useFibre, Double.Parse(GetA("fr", "1.0"), ci), GetA("derive", "1") = "1")      'V3c: only change vs V3b - --derive=0 reads column rho and class from the vector (stress test)
            If xv.Length <> 44 Then P("ERROR vector length " & xv.Length & " <> 44") : Environment.Exit(2)
            Dim dz As Ex1Design = prob.Decode(xv)
            V3Res = Ex1Evaluator.Evaluate(sp3, dz, tp3, dd3, prs)
            V3Design = dz
            V3Fibs = New Dictionary(Of String, BeamFibre)
            For Each kv In dz.Beams : V3Fibs(kv.Key) = kv.Value.Fibre : Next
            V3Defs = New Dictionary(Of String, RcSectionDef)
            For Each kv In dz.Columns : V3Defs(kv.Key) = New RcSectionDef With {.B = kv.Value.B, .H = kv.Value.H, .Fc = kv.Value.Fc} : Next
            For Each kv In dz.Beams : V3Defs(kv.Key) = New RcSectionDef With {.B = kv.Value.B, .H = kv.Value.H, .Fc = kv.Value.Fc} : Next
            Dim dll As String = GetType(Ex1Problem).Assembly.Location
            P("EtabsEx1V3 mode=" & v3Mode & " x=" & String.Join(",", xv) & " fibre=" & useFibre & " price=" & prs.Fibre)
            P("FemRcModel.dll " & dll)
            P("PROGRAM cost=" & V3Res.Cost.Total.ToString("R", ci) & " T=" & V3Res.T.ToString("R", ci) & " Fpen=" & V3Res.Fpen.ToString("R", ci) & " steelKg=" & V3Res.SteelKg.ToString("F2", ci) & " fibreKg=" & V3Res.FibreKg.ToString("F2", ci) & " concreteM3=" & V3Res.ConcreteM3.ToString("F3", ci) & " Q=" & V3Res.Q.ToString("F5", ci) & " driftG=" & V3Res.Drift.G.ToString("F5", ci))
            For Each v In V3Res.Violations : P("VIOL " & v.Item1 & " = " & v.Item2.ToString("R", ci)) : Next
            For Each kv In dz.Columns
                Dim cr = V3Res.ColRes(kv.Key)
                P("COLGROUP " & kv.Key & " B=" & kv.Value.B & " H=" & kv.Value.H & " fc=" & kv.Value.Fc & " rho=" & kv.Value.Rho & " AsTotal=" & cr.AsTotal.ToString("F0", ci) & " DcrMax=" & cr.DcrMax.ToString("F4", ci))
            Next
            For Each kv In dz.Beams
                Dim br = V3Res.BeamRes(kv.Key)
                P("BEAMGROUP " & kv.Key & " B=" & kv.Value.B & " H=" & kv.Value.H & " fc=" & kv.Value.Fc & " AsTop=" & br.AsTop.ToString("F0", ci) & " AsBot=" & br.AsBot.ToString("F0", ci) & " fibre=" & If(kv.Value.Fibre IsNot Nothing AndAlso kv.Value.Fibre.Params IsNot Nothing, kv.Value.Fibre.DoseKgM3.ToString("F0", ci), "0"))
            Next
            File.WriteAllText(Path.Combine(outDir, "evalonly_" & v3Mode & ".txt"), log.ToString())
            If v3Mode = "evalonly" Then Return
            If GetA("diag", "") = "diaph" Then
                DiagDiaph(Nothing)
                File.WriteAllText(Path.Combine(outDir, "diag_diaph.txt"), log.ToString())
                Return
            End If
        End If
        Dim spec As New FrameSpec
        Dim tp As New TbdyParams
        RcFrameBuilder.NoRigidZones = Environment.GetEnvironmentVariable("NORZ") = "1"
                        Dim ecs As String = Environment.GetEnvironmentVariable("ECC")
        If ecs <> Nothing Then RcCombos.AccidentalEcc = Double.Parse(ecs, ci)
        Dim rzm As String = Environment.GetEnvironmentVariable("RZMODE")
        If rzm <> Nothing Then RcFrameBuilder.RzMode = Integer.Parse(rzm)
        P("FemCore analysis of the trial design ... (no rigid zones = " & RcFrameBuilder.NoRigidZones & ")")
        FemStatic.TorsionFromStoryShear = Environment.GetEnvironmentVariable("TORSIONOLD") <> "1"
        Dim fa = If(V3Res IsNot Nothing, V3Res.Analysis, RcCombos.Analyze(spec, Defs(), tp))
        If Environment.GetEnvironmentVariable("QCHECK") = "1" Then
            'ACI 6.6.4.3 stability index per storey, Q = sum(Pu) * Delta_o / (Vus * lc), Delta_o = RS story drift at the corner (0,0) (magnitudes), amplified by D = 3 (TBDY deflection amplification)
            Dim fq0 = RcCombos.Analyze(spec, Defs(), tp)
            Dim mq = fq0.Cracked.Model
            Dim ezq As Double = 0.3 * (2.0 / 3.0) * tp.SDS
            Dim pg = mq.PatternIndex("G"), pq = mq.PatternIndex("Q"), ps = mq.PatternIndex("S")
            For Each cs In {"EX", "EY"}
                Dim d As Integer = If(cs = "EX", 0, 1)
                Dim rr = If(cs = "EX", fq0.RSx, fq0.RSy)
                For k As Integer = 1 To spec.NStory
                    Dim zb As Double = (k - 1) * 3.0
                    Dim sumP As Double = 0.0
                    For ei As Integer = 0 To mq.Elements.Count - 1
                        Dim el = mq.Elements(ei)
                        If Not el.Name.StartsWith("C") Then Continue For
                        If Math.Abs(mq.Nodes(el.NI).Z - zb) > 0.01 Then Continue For
                        Dim f As Double = (1.0 + ezq) * fq0.Rc.FaceForce(pg)(ei)(0) + fq0.Rc.FaceForce(pq)(ei)(0) + 0.2 * fq0.Rc.FaceForce(ps)(ei)(0)
                        sumP += Math.Abs(f)
                    Next
                    Dim n1 As Integer = fq0.Cracked.NodeAt(0, 0, k), n0 As Integer = If(k = 1, -1, fq0.Cracked.NodeAt(0, 0, k - 1))
                    Dim u1 As Double = Math.Abs(rr.U(n1 * 6 + d)), u0 As Double = If(n0 < 0, 0.0, Math.Abs(rr.U(n0 * 6 + d)))
                    Dim dlt As Double = u1 - u0
                    Dim vus As Double = rr.StoryShear(k - 1)
                    P(cs & " storey " & k & ": sum Pu " & sumP.ToString("F0", ci) & " kN, Vus " & vus.ToString("F1", ci) & " kN, drift " & (dlt * 1000.0).ToString("F3", ci) & " mm, Q(Delta) " & (sumP * dlt / (vus * 3.0)).ToString("F4", ci) & ", Q(3 Delta) " & (sumP * 3.0 * dlt / (vus * 3.0)).ToString("F4", ci))
                Next
            Next
            Return
        End If
        If Environment.GetEnvironmentVariable("ECCDIAG") = "1" Then
            'combination rule of the accidental torsion: corner displacement of ETABS (ECC 5 %, V2 log 2026-10-29) against FemCore with ECC=0 plus torsion response combined by absolute sum / SRSS
            Dim e5 As Double = RcCombos.AccidentalEcc
            Dim fa0 As FrameAnalysis
            RcCombos.AccidentalEcc = 0.0 : fa0 = RcCombos.Analyze(spec, Defs(), tp) : RcCombos.AccidentalEcc = e5
            Dim etabsX() As Double = {1.3213, 3.0854, 4.8186, 5.8288}, etabsY() As Double = {1.4231, 3.3699, 5.2844, 6.4269}
            For Each cs In {"EX", "EY"}
                Dim d As Integer = If(cs = "EX", 0, 1)
                Dim r5 = If(cs = "EX", fa.RSx, fa.RSy), r0 = If(cs = "EX", fa0.RSx, fa0.RSy)
                For k As Integer = 1 To spec.NStory
                    Dim node As Integer = fa.Cracked.NodeAt(0, 0, k)
                    Dim u0 As Double = Math.Abs(r0.U(node * 6 + d)) * 1000.0, u5 As Double = Math.Abs(r5.U(node * 6 + d)) * 1000.0
                    Dim ut As Double = u5 - u0
                    Dim ue As Double = If(cs = "EX", etabsX(k - 1), etabsY(k - 1))
                    P(cs & " storey " & k & ": ETABS(5%) " & ue.ToString("F4", ci) & "  FemCore ECC=0 " & u0.ToString("F4", ci) & "  torsion part " & ut.ToString("F4", ci) & "  abs-sum " & (u0 + ut).ToString("F4", ci) & " (" & (100 * ((u0 + ut) / ue - 1)).ToString("F2", ci) & " %)  SRSS " & Math.Sqrt(u0 * u0 + ut * ut).ToString("F4", ci) & " (" & (100 * (Math.Sqrt(u0 * u0 + ut * ut) / ue - 1)).ToString("F2", ci) & " %)")
                Next
                P(cs & " diaphragm force (CQC) per storey: " & String.Join(", ", r5.DiaphragmForce.Select(Function(x) x.ToString("F2", ci))))
            Next
            'implied story torques: ETABS torsion part (ECC 5 % minus ECC 0, abs-sum assumed) = A * t, A = corner response to unit torques of the diaphragms (FemCore static)
            Dim mc = fa.Cracked.Model
            Dim Tmp As New FemModel With {.DiaphragmCount = mc.DiaphragmCount, .AxialFactor = mc.AxialFactor, .FlexuralFactor = mc.FlexuralFactor}
            Tmp.Nodes = mc.Nodes : Tmp.Elements = mc.Elements : Tmp.Sections = mc.Sections
            Dim att(mc.Nodes.Count - 1) As Boolean
            For Each el In mc.Elements : att(el.NI) = True : att(el.NJ) = True : Next
            For k As Integer = 0 To mc.DiaphragmCount - 1
                Dim pt As New FemPattern With {.Name = "TQ" & k}
                Dim ni As Integer = Enumerable.Range(0, mc.Nodes.Count).First(Function(i) att(i) AndAlso mc.Nodes(i).Diaphragm = k)
                Dim nl As New FemNodalLoad With {.Node = ni}
                nl.F(5) = 1.0
                pt.NodalLoads.Add(nl) : Tmp.Patterns.Add(pt)
            Next
            Dim sol As New FemStatic(Tmp)
            Dim rs = sol.Solve()
            P("diaphragm order: " & String.Join(",", Enumerable.Range(0, mc.DiaphragmCount).Select(Function(k) k.ToString())))
            For Each cs In {"EX", "EY"}
                Dim d As Integer = If(cs = "EX", 0, 1)
                Dim r0 = If(cs = "EX", fa0.RSx, fa0.RSy)
                Dim ns As Integer = spec.NStory
                Dim A(ns - 1, ns - 1) As Double, b(ns - 1) As Double
                For k As Integer = 1 To ns
                    Dim node As Integer = fa.Cracked.NodeAt(0, 0, k)
                    Dim ue As Double = If(cs = "EX", etabsX(k - 1), etabsY(k - 1))
                    b(k - 1) = ue - Math.Abs(r0.U(node * 6 + d)) * 1000.0
                    For j As Integer = 0 To ns - 1 : A(k - 1, j) = Math.Abs(rs.U(j)(node * 6 + d)) * 1000.0 : Next
                Next
                'Gauss elimination
                Dim n As Integer = ns
                For c As Integer = 0 To n - 1
                    Dim pv As Integer = c
                    For r As Integer = c + 1 To n - 1 : If Math.Abs(A(r, c)) > Math.Abs(A(pv, c)) Then pv = r
                    Next
                    For q As Integer = 0 To n - 1 : Dim tq = A(c, q) : A(c, q) = A(pv, q) : A(pv, q) = tq : Next
                    Dim tb = b(c) : b(c) = b(pv) : b(pv) = tb
                    For r As Integer = c + 1 To n - 1
                        Dim f As Double = A(r, c) / A(c, c)
                        For q As Integer = c To n - 1 : A(r, q) -= f * A(c, q) : Next
                        b(r) -= f * b(c)
                    Next
                Next
                Dim t(n - 1) As Double
                For r As Integer = n - 1 To 0 Step -1
                    Dim sm As Double = b(r)
                    For q As Integer = r + 1 To n - 1 : sm -= A(r, q) * t(q) : Next
                    t(r) = sm / A(r, r)
                Next
                Dim r5 = If(cs = "EX", fa.RSx, fa.RSy)
                Dim perp As Double = If(cs = "EX", 10.0, 15.0)
                P(cs & " implied ETABS torques (kN m) per storey: " & String.Join(", ", t.Select(Function(x) x.ToString("F1", ci))) & "   FemCore used F_k*0.05*perp: " & String.Join(", ", If(FemStatic.TorsionFromStoryShear, r5.StoryForce, r5.DiaphragmForce).Select(Function(x) (x * 0.05 * perp).ToString("F1", ci))) & "   (CQC diaphragm force variant: " & String.Join(", ", r5.DiaphragmForce.Select(Function(x) (x * 0.05 * perp).ToString("F1", ci))) & ")")
            Next
            Return
        End If
        If v3Mode <> "" Then
            Dim outD As String = Environment.GetCommandLineArgs().Skip(1).Where(Function(a) a.StartsWith("--out=")).Select(Function(a) a.Substring(6)).DefaultIfEmpty(WorkDir).First()
            If v3Mode = "design" OrElse v3Mode = "all" Then
                DesignProbe.Run(fa, spec, tp, False, AddressOf P, AddressOf Chk)
                DesignProbe.Run(fa, spec, tp, True, AddressOf P, AddressOf Chk)
            End If
            If v3Mode = "beam" OrElse v3Mode = "all" Then
                DesignBeamProbe.Run(fa, spec, tp, False, AddressOf P, AddressOf Chk)
                DesignBeamProbe.Run(fa, spec, tp, True, AddressOf P, AddressOf Chk)
            End If
            If v3Mode = "all" OrElse v3Mode = "fe" Then
                RunSession(fa, spec, False)
                RunSession(fa, spec, True)
            End If
            File.WriteAllText(Path.Combine(outD, "console_" & v3Mode & ".txt"), log.ToString())
            Return
        End If
        If Environment.GetEnvironmentVariable("DESIGN") = "2" Then
            DesignBeamProbe.Run(fa, spec, tp, False, AddressOf P, AddressOf Chk)
            DesignBeamProbe.Run(fa, spec, tp, True, AddressOf P, AddressOf Chk)
            File.WriteAllText(Path.Combine(Path.GetTempPath(), "etabs_v2c_log.txt"), log.ToString())
            Return
        End If
        If Environment.GetEnvironmentVariable("DESIGN") = "1" Then
            DesignProbe.Run(fa, spec, tp, False, AddressOf P, AddressOf Chk)
            DesignProbe.Run(fa, spec, tp, True, AddressOf P, AddressOf Chk)
            File.WriteAllText(Path.Combine(Path.GetTempPath(), "etabs_v2b_log.txt"), log.ToString())
            Return
        End If
        If v3Mode = "all" OrElse v3Mode = "fe" Then RunSession(fa, spec, False)
        If v3Mode = "all" OrElse v3Mode = "fe" Then RunSession(fa, spec, True)
        File.WriteAllText(Path.Combine(Path.GetTempPath(), "etabs_v2_log.txt"), log.ToString())
    End Sub

    'V3 diagnostic: why does Diaphragm.SetDiaphragm return 1? Lists the diaphragm names before/after, semi-rigid flags, point assignments and the mass table.
    Sub DiagDiaph(fa As FrameAnalysis)
        Dim helper As cHelper = New Helper()
        Dim obj As cOAPI = helper.CreateObjectProgID("CSI.ETABS.API.ETABSObject")
        Chk(obj.ApplicationStart(), "ApplicationStart")
        Dim m As cSapModel = obj.SapModel
        Try
            Chk(m.InitializeNewModel(eUnits.kN_m_C), "InitializeNewModel")
            Chk(m.File.NewGridOnly(4, 3.0, 3.0, 4, 3, 5.0, 5.0), "NewGridOnly")
            Dim n0 As Integer, nm0() As String = Nothing
            P("DIAG before: GetNameList ret=" & m.Diaphragm.GetNameList(n0, nm0) & " n=" & n0 & " names=" & If(nm0 Is Nothing, "-", String.Join(",", nm0)))
            For d As Integer = 0 To 3
                Dim r As Integer = m.Diaphragm.SetDiaphragm("D" & (d + 1), False)
                P("DIAG SetDiaphragm(D" & (d + 1) & ", False) ret=" & r)
            Next
            Dim n1 As Integer, nm1() As String = Nothing
            P("DIAG after: GetNameList ret=" & m.Diaphragm.GetNameList(n1, nm1) & " n=" & n1 & " names=" & If(nm1 Is Nothing, "-", String.Join(",", nm1)))
            If nm1 IsNot Nothing Then
                For Each nm In nm1
                    Dim semi As Boolean = False
                    P("DIAG GetDiaphragm " & nm & " ret=" & m.Diaphragm.GetDiaphragm(nm, semi) & " semiRigid=" & semi)
                Next
            End If
            Dim r2 As Integer = m.Diaphragm.SetDiaphragm("D1", False)
            P("DIAG repeat SetDiaphragm(D1) ret=" & r2)
        Catch ex As Exception
            P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message)
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
        End Try
    End Sub

    Sub RunSession(fa As FrameAnalysis, spec As FrameSpec, cracked As Boolean)
        Dim helper As cHelper = New Helper()
        Dim obj As cOAPI = helper.CreateObjectProgID("CSI.ETABS.API.ETABSObject")
        Chk(obj.ApplicationStart(), "ApplicationStart")
        Dim m As cSapModel = obj.SapModel
        Dim ver As String = "", vn As Double = 0
        m.GetVersion(ver, vn)
        P("ETABS version " & ver & ", session " & If(cracked, "CRACKED (modal + RS)", "GROSS (static)"))
        Try
            Dim pts As New Dictionary(Of Integer, String), frames As New Dictionary(Of Integer, String)
            Dim fm = fa.Gross.Model
            BuildEtabs(m, fm, pts, frames)
            Dim dir As String = Program.WorkDir
            Directory.CreateDirectory(dir)
            Dim edb As String = Path.Combine(dir, If(cracked, "ex1_v2_cracked.edb", "ex1_v2_gross.edb"))
            If cracked Then
                SetCracked(m, fa.Cracked.Model)
                SetMassSourceAndRs(m, fa, "SPD")
            End If
            Chk(m.File.Save(edb), "Save")
            Dim gm As Boolean = Environment.GetEnvironmentVariable("GROSSMODAL") = "1"
            If Not cracked AndAlso Not gm Then Chk(m.Analyze.SetRunCaseFlag("Modal", False, False), "run flag Modal off")
            Chk(m.Analyze.RunAnalysis(), "RunAnalysis")
            m.Results.Setup.DeselectAllCasesAndCombosForOutput()
            For Each c In {"G", "Q", "S", "EX", "EY", "Modal"} : m.Results.Setup.SetCaseSelectedForOutput(c, True) : Next
            Dim fmx = If(cracked, fa.Cracked.Model, fm)
            Dim rs = If(cracked, fa.Rc, fa.Rg)
            P("--- " & If(cracked, "cracked", "gross") & " model, static cases (ETABS vs FemCore face forces) ---")
            For Each c In {"G", "Q", "S"}
                CompareStatic(m, fmx, frames, c, rs.FaceForce(fmx.PatternIndex(c)), If(cracked, "cracked", "gross"))
            Next
            If Not cracked Then
                For Each cs In {"G"}
                    Dim pi As Integer = fm.PatternIndex(cs)
                    Dim mxU As Double() = {0, 0, 0}, mxD As Double() = {0, 0, 0}, worstN As String = ""
                    For ni As Integer = 0 To fm.Nodes.Count - 1
                        If Not pts.ContainsKey(ni) Then Continue For
                        Dim nn As Integer, ob() As String = Nothing, el() As String = Nothing, lcx() As String = Nothing, stx() As String = Nothing, snx() As Double = Nothing, u1() As Double = Nothing, u2() As Double = Nothing, u3() As Double = Nothing, r1() As Double = Nothing, r2() As Double = Nothing, r3() As Double = Nothing
                        m.Results.JointDispl(pts(ni), eItemTypeElm.ObjectElm, nn, ob, el, lcx, stx, snx, u1, u2, u3, r1, r2, r3)
                        For i As Integer = 0 To nn - 1
                            If lcx(i) <> cs Then Continue For
                            Dim e3() As Double = {u3(i), r1(i), r2(i)}
                            Dim f3() As Double = {fa.Rg.U(pi)(ni * 6 + 2), fa.Rg.U(pi)(ni * 6 + 3), fa.Rg.U(pi)(ni * 6 + 4)}
                            For q As Integer = 0 To 2
                                mxU(q) = Math.Max(mxU(q), Math.Abs(f3(q)))
                                If Math.Abs(e3(q) - f3(q)) > mxD(q) Then mxD(q) = Math.Abs(e3(q) - f3(q)) : If q = 0 Then worstN = fm.Nodes(ni).Name & " ETABS " & (e3(0) * 1000).ToString("F4", ci) & " FemCore " & (f3(0) * 1000).ToString("F4", ci)
                            Next
                        Next
                    Next
                    P("G joint displacements: max|U3| " & (mxU(0) * 1000).ToString("F4", ci) & " mm diff " & (mxD(0) * 1000).ToString("F4", ci) & " mm (" & (100 * mxD(0) / Math.Max(mxU(0), 1.0E-12)).ToString("F2", ci) & " %, node " & worstN & ") | max|R1| " & mxU(1).ToString("G4", ci) & " diff " & mxD(1).ToString("G3", ci) & " (" & (100 * mxD(1) / Math.Max(mxU(1), 1.0E-12)).ToString("F2", ci) & " %) | max|R2| " & mxU(2).ToString("G4", ci) & " diff " & mxD(2).ToString("G3", ci) & " (" & (100 * mxD(2) / Math.Max(mxU(2), 1.0E-12)).ToString("F2", ci) & " %)")
                Next
            End If
            Dim nr As Integer, lc() As String = Nothing, stp() As String = Nothing, sn() As Double = Nothing, fx() As Double = Nothing, fy() As Double = Nothing, fz() As Double = Nothing, mx() As Double = Nothing, my() As Double = Nothing, mz() As Double = Nothing, gx As Double, gy As Double, gz As Double
            m.Results.BaseReact(nr, lc, stp, sn, fx, fy, fz, mx, my, mz, gx, gy, gz)
            If Not cracked AndAlso gm Then
                Dim np0 As Integer, a1() As String = Nothing, a2() As String = Nothing, a3() As Double = Nothing, per0() As Double = Nothing, a5() As Double = Nothing, a6() As Double = Nothing, a7() As Double = Nothing
                Dim r0 As Integer = m.Results.ModalPeriod(np0, a1, a2, a3, per0, a5, a6, a7)
                Dim nT As Integer, tk() As String = Nothing, tn() As String = Nothing, ti() As Integer = Nothing
                m.DatabaseTables.GetAvailableTables(nT, tk, tn, ti)
                For i As Integer = 0 To nT - 1
                    If tn(i).Contains("Mass") Then P("table: " & tn(i))
                Next
                For Each tkey In {"Assembled Joint Masses", "Mass Summary by Diaphragm"}
                    Dim tv As Integer, fi() As String = Nothing, nrec As Integer, td() As String = Nothing, fl() As String = Nothing
                    Dim rt = m.DatabaseTables.GetTableForDisplayArray(tkey, fl, "", tv, fi, nrec, td)
                    P("display " & tkey & " ret=" & rt & " records=" & nrec & " fields=" & If(fi Is Nothing, "-", String.Join("|", fi)))
                    If td IsNot Nothing AndAlso fi IsNot Nothing Then
                        For i As Integer = 0 To Math.Min(nrec, 8) - 1 : P("   " & String.Join("|", td.Skip(i * fi.Length).Take(fi.Length))) : Next
                    End If
                Next
                P("GROSSMODAL ModalPeriod ret=" & r0 & " n=" & np0 & If(np0 > 0, " T1=" & per0(0).ToString("F4", ci), ""))
            End If
            If Not cracked Then
                For i As Integer = 0 To nr - 1
                    Dim pi As Integer = fm.PatternIndex(lc(i))
                    If pi < 0 Then Continue For
                    Dim sumF As Double = 0.0
                    For ni As Integer = 0 To fm.Nodes.Count - 1 : sumF += fa.Rg.Reaction(pi)(ni * 6 + 2) : Next
                    P("base reaction " & lc(i) & ": ETABS Fz=" & fz(i).ToString("F2", ci) & " kN, FemCore " & sumF.ToString("F2", ci) & " kN")
                    P("GATE,V3-G,SumFz " & lc(i) & ",ETABS " & fz(i).ToString("F3", ci) & ",program " & sumF.ToString("F3", ci) & "," & (100.0 * (fz(i) - sumF) / sumF).ToString("F5", ci) & " %,base reaction")
                Next
            Else
                CompareDynamic(m, fa, spec, pts, frames, lc, fx, fy, nr)
                V3Gates.Run(m, fa, spec, New TbdyParams, pts, frames)
            End If
        Catch ex As Exception
            P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
        End Try
    End Sub

    Sub CompareDynamic(m As cSapModel, fa As FrameAnalysis, spec As FrameSpec, pts As Dictionary(Of Integer, String), frames As Dictionary(Of Integer, String), lc() As String, fx() As Double, fy() As Double, nb As Integer)
        Dim fmc = fa.Cracked.Model
        Dim np As Integer, lc2() As String = Nothing, st2() As String = Nothing, sn2() As Double = Nothing, per() As Double = Nothing, fq() As Double = Nothing, cf() As Double = Nothing, ev() As Double = Nothing
        Dim rmp As Integer = m.Results.ModalPeriod(np, lc2, st2, sn2, per, fq, cf, ev)
        P("ModalPeriod ret=" & rmp & " n=" & np)
        P("mode  T(ETABS)  T(FemCore)  diff%")
        For i As Integer = 0 To Math.Min(np, fa.Modal.Period.Length) - 1
            P((i + 1).ToString().PadLeft(4) & "  " & per(i).ToString("F5", ci) & "  " & fa.Modal.Period(i).ToString("F5", ci) & "  " & (100.0 * (per(i) - fa.Modal.Period(i)) / fa.Modal.Period(i)).ToString("F3", ci))
        Next
        For i As Integer = 0 To nb - 1
            If lc(i) = "EX" Then P("EX base shear Fx: ETABS " & Math.Abs(fx(i)).ToString("F2", ci) & " kN, FemCore " & fa.BaseShearX.ToString("F2", ci) & " kN, diff " & (100.0 * (Math.Abs(fx(i)) - fa.BaseShearX) / fa.BaseShearX).ToString("F3", ci) & " %")
            If lc(i) = "EY" Then P("EY base shear Fy: ETABS " & Math.Abs(fy(i)).ToString("F2", ci) & " kN, FemCore " & fa.BaseShearY.ToString("F2", ci) & " kN, diff " & (100.0 * (Math.Abs(fy(i)) - fa.BaseShearY) / fa.BaseShearY).ToString("F3", ci) & " %")
        Next
        For Each cs In {"EX", "EY"}
            Dim d As Integer = If(cs = "EX", 0, 1)
            Dim rr = If(cs = "EX", fa.RSx, fa.RSy)
            For k As Integer = 1 To spec.NStory
                Dim node As Integer = fa.Cracked.NodeAt(0, 0, k)
                Dim nn As Integer, ob() As String = Nothing, el() As String = Nothing, lcx() As String = Nothing, stx() As String = Nothing, snx() As Double = Nothing, u1() As Double = Nothing, u2() As Double = Nothing, u3() As Double = Nothing, r1() As Double = Nothing, r2() As Double = Nothing, r3() As Double = Nothing
                m.Results.JointDispl(pts(node), eItemTypeElm.ObjectElm, nn, ob, el, lcx, stx, snx, u1, u2, u3, r1, r2, r3)
                For i As Integer = 0 To nn - 1
                    If lcx(i) <> cs Then Continue For
                    Dim ue As Double = Math.Abs(If(d = 0, u1(i), u2(i)))
                    Dim uf As Double = Math.Abs(rr.U(node * 6 + d))
                    P(cs & " storey " & k & " corner joint U: ETABS " & (ue * 1000.0).ToString("F4", ci) & " mm, FemCore " & (uf * 1000.0).ToString("F4", ci) & " mm, diff " & (100.0 * (ue - uf) / uf).ToString("F3", ci) & " %")
                Next
            Next
        Next
        For Each cs In {"EX", "EY"}
            Dim rr = If(cs = "EX", fa.RSx, fa.RSy)
            Dim maxRef3 As Double = 0, maxRef2 As Double = 0, maxD3 As Double = 0, maxD2 As Double = 0, nEl As Integer = 0
            For ei As Integer = 0 To fmc.Elements.Count - 1
                Dim ff = GetForces(m, frames(ei), cs)
                If ff.Sta.Count = 0 Then Continue For
                Dim i0 As Integer = ff.Sta.IndexOf(ff.Sta.Min()), i1 As Integer = ff.Sta.IndexOf(ff.Sta.Max())
                Dim f = rr.FaceForce(ei)
                If ei = 0 OrElse ei = fmc.Elements.Count - 1 Then
                    P(cs & " " & frames(ei) & " M3 (I,J) ETABS " & Math.Abs(ff.M3(i0)).ToString("F2", ci) & " / " & Math.Abs(ff.M3(i1)).ToString("F2", ci) & "  FemCore(RS incl. accidental torsion) " & Math.Abs(f(5)).ToString("F2", ci) & " / " & Math.Abs(f(11)).ToString("F2", ci) & " kNm;  V2 ETABS " & Math.Abs(ff.V2(i0)).ToString("F2", ci) & "  FemCore " & Math.Abs(f(1)).ToString("F2", ci))
                End If
                nEl += 1
                For Each pr In {Tuple.Create(Math.Abs(ff.M3(i0)), Math.Abs(f(5))), Tuple.Create(Math.Abs(ff.M3(i1)), Math.Abs(f(11)))}
                    maxRef3 = Math.Max(maxRef3, pr.Item1) : maxD3 = Math.Max(maxD3, Math.Abs(pr.Item1 - pr.Item2))
                Next
                For Each pr In {Tuple.Create(Math.Abs(ff.V2(i0)), Math.Abs(f(1))), Tuple.Create(Math.Abs(ff.V2(i1)), Math.Abs(f(7)))}
                    maxRef2 = Math.Max(maxRef2, pr.Item1) : maxD2 = Math.Max(maxD2, Math.Abs(pr.Item1 - pr.Item2))
                Next
            Next
            P(cs & " ALL " & nEl & " members (RS incl. accidental torsion): max |dM3| " & maxD3.ToString("F3", ci) & " kNm = " & (100.0 * maxD3 / Math.Max(maxRef3, 1.0E-9)).ToString("F3", ci) & " % of the largest M3 (" & maxRef3.ToString("F2", ci) & " kNm); max |dV2| " & maxD2.ToString("F3", ci) & " kN = " & (100.0 * maxD2 / Math.Max(maxRef2, 1.0E-9)).ToString("F3", ci) & " % of the largest V2 (" & maxRef2.ToString("F2", ci) & " kN)")
        Next
    End Sub
End Module
