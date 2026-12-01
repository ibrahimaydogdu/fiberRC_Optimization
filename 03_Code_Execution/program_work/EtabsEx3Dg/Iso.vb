Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports ETABSv1
Imports FemCore
Imports FemRcModel
Imports Ex3Model

'FE4 tanısı, izole deney (2026-11-22): tek kiriş, iki ucu ankastre; yük = Ö3 modelindeki G1 ve QP0_1 desenlerinin o kirişe düşen yayılı yük parçaları (ve karşılaştırma için düzgün yük).
'ETABS uç momenti / kesme ↔ kapalı form (Euler-Hermite tutarlı yük: M_A = ∫ q x (L-x)^2 / L^2 dx, M_B = ∫ q x^2 (L-x) / L^2 dx; simetrik yükte Timoshenko ile aynıdır).
Module IsoPart
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    ReadOnly gx() As Double = {-0.9739065285171717, -0.8650633666889845, -0.6794095682990244, -0.4333953941292472, -0.1488743389816312, 0.1488743389816312, 0.4333953941292472, 0.6794095682990244, 0.8650633666889845, 0.9739065285171717}
    ReadOnly gw() As Double = {0.0666713443086881, 0.1494513491505806, 0.219086362515982, 0.2692667193099963, 0.2955242247147529, 0.2955242247147529, 0.2692667193099963, 0.219086362515982, 0.1494513491505806, 0.0666713443086881}

    Sub Closed(L As Double, pieces As List(Of FemDistLoad), ByRef ma As Double, ByRef mb As Double, ByRef va As Double, ByRef tot As Double)
        ma = 0 : mb = 0 : va = 0 : tot = 0
        For Each dl In pieces
            Dim x1 As Double = If(dl.Relative, dl.D1 * L, dl.D1), x2 As Double = If(dl.Relative, dl.D2 * L, dl.D2)
            For g As Integer = 0 To gx.Length - 1
                Dim x As Double = 0.5 * (x1 + x2) + 0.5 * (x2 - x1) * gx(g)
                Dim w As Double = 0.5 * (x2 - x1) * gw(g)
                Dim t As Double = (x - x1) / (x2 - x1)
                Dim q As Double = dl.V1 + (dl.V2 - dl.V1) * t
                ma += q * w * x * (L - x) ^ 2 / L ^ 2
                mb += q * w * x ^ 2 * (L - x) / L ^ 2
                va += q * w * (L - x) ^ 2 * (L + 2 * x) / L ^ 3
                tot += q * w
            Next
        Next
    End Sub

    Sub Fe4Iso(a As Analysis3D, dname As String)
        Dim fm As FrameModel3D = a.GrossFrame
        Dim model = fm.Model
        Dim se = Program.StartEtabs()
        Dim obj = se.Item1, m = se.Item2
        Dim P = Sub(s As String) Program.P(s)
        Try
            Dim sbCsv As New StringBuilder
            sbCsv.AppendLine("design;beam;L_m;pattern;quantity;ETABS;closed_form;diff;rel_percent")
            For Each g In {"BG1", "BG2"}
                Dim ei As Integer = Enumerable.Range(0, model.Elements.Count).First(Function(k) model.Elements(k).Group = g)
                Dim e = model.Elements(ei)
                Dim L As Double = e.Length
                Dim na = model.Nodes(e.NI), nb = model.Nodes(e.NJ)
                Chk(m.InitializeNewModel(eUnits.kN_m_C), "Init")
                Chk(m.File.NewBlank(), "NewBlank")
                Dim s = e.Section
                Chk(m.PropMaterial.SetMaterial("C", eMatType.Concrete), "mat")
                Chk(m.PropMaterial.SetMPIsotropic("C", s.E, 0.2, 0.00001), "mp")
                Chk(m.PropMaterial.SetWeightAndMass("C", 1, s.UnitWeight), "w") : Chk(m.PropMaterial.SetWeightAndMass("C", 2, s.UnitMass), "m")
                Chk(m.PropFrame.SetRectangle("S1", "C", s.Depth, s.Width), "sec")
                Dim nm As String = ""
                Dim dx As Double = nb.X - na.X, dy As Double = nb.Y - na.Y
                Chk(m.FrameObj.AddByCoord(0, 0, 0, dx, dy, 0, nm, "S1", "B1", "Global"), "AddByCoord")
                Dim p1 As String = "", p2 As String = ""
                m.FrameObj.GetPoints(nm, p1, p2)
                Dim rs() As Boolean = {True, True, True, True, True, True}
                Chk(m.PointObj.SetRestraint(p1, rs), "r1") : Chk(m.PointObj.SetRestraint(p2, rs), "r2")
                Chk(m.FrameObj.SetEndLengthOffset(nm, False, 0, 0, 0), "off")
                Chk(m.FrameObj.SetOutputStations(nm, 2, 0.0, 9), "stn")
                Dim pats As New List(Of Tuple(Of String, List(Of FemDistLoad)))
                For Each pn In {"G1", "QP0_1", "QP1_1", "QP2_1", "QP3_1"}
                    Dim pt = model.Patterns(model.PatternIndex(pn))
                    Dim dls = pt.DistLoads.Where(Function(dl) dl.Element = ei).ToList()
                    If dls.Count > 0 Then pats.Add(Tuple.Create(pn, dls))
                Next
                Dim uni As New List(Of FemDistLoad)
                uni.Add(New FemDistLoad With {.Element = ei, .Dir = 10, .IsGlobal = True, .Relative = True, .D1 = 0.0, .D2 = 1.0, .V1 = -10.0, .V2 = -10.0})
                pats.Add(Tuple.Create("UNI", uni))
                P("ISO " & g & " (" & e.Name & ") L " & Program.F(L, "F3") & " m; b x h = " & Program.F(s.Width, "F3") & " x " & Program.F(s.Depth, "F3") & "; E " & Program.F(s.E, "F0") & "; desenler: " & String.Join(",", pats.Select(Function(q) q.Item1 & "(" & q.Item2.Count & " parça)")))
                For Each pr In pats
                    Chk(m.LoadPatterns.Add(pr.Item1, eLoadPatternType.Other, 0, True), "pat " & pr.Item1)
                    For Each dl In pr.Item2
                        Chk(m.FrameObj.SetLoadDistributed(nm, pr.Item1, 1, dl.Dir, dl.D1, dl.D2, dl.V1, dl.V2, If(dl.IsGlobal, "Global", "Local"), dl.Relative, False), "load " & pr.Item1)
                        P("   " & pr.Item1 & " parça: dir " & dl.Dir & " D1 " & Program.F(dl.D1, "F4") & " D2 " & Program.F(dl.D2, "F4") & " V1 " & Program.F(dl.V1, "F4") & " V2 " & Program.F(dl.V2, "F4") & " rel " & dl.Relative)
                    Next
                Next
                Chk(m.File.Save(Path.Combine(Program.WorkDir, "iso_" & g & ".edb")), "Save")
                Chk(m.Analyze.RunAnalysis(), "Run")
                m.Results.Setup.DeselectAllCasesAndCombosForOutput()
                For Each pr In pats : Chk(m.Results.Setup.SetCaseSelectedForOutput(pr.Item1, True), "sel") : Next
                Dim ff = Program.GetFrameForces(m, nm)
                For Each pr In pats
                    Dim ma As Double, mb As Double, va As Double, tot As Double
                    Closed(L, pr.Item2, ma, mb, va, tot)
                    Dim sst = ff(pr.Item1)
                    Dim j0 As Integer = 0, j1 As Integer = sst.Pos.Count - 1
                    'ETABS: istasyon 0 (I ucu), son istasyon (J ucu); gravite yükü negatif (aşağı); kapalı formda |q| kullanılır
                    Dim m3a As Double = Math.Abs(sst.V(j0)(5)), m3b As Double = Math.Abs(sst.V(j1)(5)), v2a As Double = Math.Abs(sst.V(j0)(2 - 1)), v3a As Double = Math.Abs(sst.V(j0)(2))
                    Dim vz As Double = Math.Max(v2a, v3a)
                    Dim cmA As Double = Math.Abs(ma), cmB As Double = Math.Abs(mb), cvA As Double = Math.Abs(va)
                    Dim m2a As Double = Math.Abs(sst.V(j0)(4)), m2b As Double = Math.Abs(sst.V(j1)(4))
                    Dim mA2 As Double = Math.Max(m3a, m2a), mB2 As Double = Math.Max(m3b, m2b)
                    Dim rows As New List(Of Tuple(Of String, Double, Double))
                    rows.Add(Tuple.Create("M_I (uç momenti, I)", mA2, cmA))
                    rows.Add(Tuple.Create("M_J (uç momenti, J)", mB2, cmB))
                    rows.Add(Tuple.Create("V_I (uç kesmesi)", vz, cvA))
                    For Each q In rows
                        Dim df As Double = q.Item2 - q.Item3
                        sbCsv.AppendLine(dname & ";" & g & ";" & Program.F(L, "F3") & ";" & pr.Item1 & ";" & q.Item1 & ";" & q.Item2.ToString("R", ci) & ";" & q.Item3.ToString("R", ci) & ";" & df.ToString("R", ci) & ";" & Program.F(100.0 * df / Math.Max(Math.Abs(q.Item3), 1.0E-12), "F6"))
                        P("ISO-SONUÇ " & g & " " & pr.Item1 & " " & q.Item1 & ": ETABS " & Program.F(q.Item2, "F6") & " kapalı form " & Program.F(q.Item3, "F6") & " fark " & df.ToString("E3", ci) & " (%" & Program.F(100.0 * df / Math.Max(Math.Abs(q.Item3), 1.0E-12), "F5") & ")")
                    Next
                    P("   toplam yük (kapalı form) " & Program.F(tot, "F5") & " kN; Euler-Hermite")
                Next
            Next
            File.WriteAllText(Path.Combine(Program.OutDir, "fe4iso_" & dname & ".csv"), sbCsv.ToString(), New UTF8Encoding(True))
        Catch ex As Exception
            P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
        End Try
    End Sub

    Sub Chk(ret As Integer, what As String)
        Program.Chk(ret, what)
    End Sub
End Module
