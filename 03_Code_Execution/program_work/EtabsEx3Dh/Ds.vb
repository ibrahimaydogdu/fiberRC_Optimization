Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports ETABSv1
Imports FemCore
Imports FemRcModel
Imports Ex2Model
Imports Ex3Model

'V2b-DS (GATES_FROZEN EK-2): ETABS P-Δ'lı yanal yük durumunda kat öteleme büyütmesi ↔ programın δs = 1/(1 - Q).
'Çatlamış model (kolon 0,70 / kiriş 0,35). Önyük PD0 = 1,2 (SW + G1 + G2) + 1,6 (tüm QP desenleri) [programın U1 "tüm paneller" kombinasyonu], geometrik doğrusalsızlık P-Δ;
'PDX / PDY = PD0'dan devam + HX / HY (doğrusal olmayan statik, P-Δ). δs_ETABS(kat) = [Δ(PDx) - Δ(PD0)]_kat / [Δ(HX, doğrusal)]_kat (kat öteleme farkı, kat düğümlerinin ortalaması; programın Q tanımıyla aynı ortalama).
Module DsPart
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture

    Sub DsMode(a As Analysis3D, r As Ex3Result, dname As String)
        Dim fm As FrameModel3D = a.CrackFrame
        Dim model = fm.Model
        Dim sp = fm.Spec
        Dim st = r.Stability
        Dim se = Program.StartEtabs()
        Dim obj = se.Item1, m = se.Item2
        Dim P = Sub(s As String) Program.P(s)
        Try
            Dim pts As New Dictionary(Of Integer, String), frames As New Dictionary(Of Integer, String)
            Program.BuildEtabs(m, fm, True, pts, frames)
            Dim pre As New List(Of Tuple(Of String, Double))
            For Each pt In model.Patterns
                If pt.Name = "SW" OrElse pt.Name.StartsWith("G") Then pre.Add(Tuple.Create(pt.Name, 1.2))
                If pt.Name.StartsWith("QP") Then pre.Add(Tuple.Create(pt.Name, 1.6))
            Next
            Dim n As Integer = pre.Count
            Dim lt() As String = pre.Select(Function(t) "Load").ToArray(), ln() As String = pre.Select(Function(t) t.Item1).ToArray(), sf() As Double = pre.Select(Function(t) t.Item2).ToArray()
            Chk(m.LoadCases.StaticNonlinear.SetCase("PD0"), "SetCase PD0")
            Chk(m.LoadCases.StaticNonlinear.SetGeometricNonlinearity("PD0", 1), "SetGeometricNonlinearity PD0")
            Chk(m.LoadCases.StaticNonlinear.SetLoads("PD0", n, lt, ln, sf), "SetLoads PD0")
            For Each dxn In {"X", "Y"}
                Dim cn As String = "PD" & dxn
                Chk(m.LoadCases.StaticNonlinear.SetCase(cn), "SetCase " & cn)
                Chk(m.LoadCases.StaticNonlinear.SetInitialCase(cn, "PD0"), "SetInitialCase " & cn)
                Chk(m.LoadCases.StaticNonlinear.SetGeometricNonlinearity(cn, 1), "SetGeometricNonlinearity " & cn)
                Chk(m.LoadCases.StaticNonlinear.SetLoads(cn, 1, New String() {"Load"}, New String() {"H" & dxn}, New Double() {1.0}), "SetLoads " & cn)
            Next
            Chk(m.File.Save(Path.Combine(Program.WorkDir, "ds_" & dname & ".edb")), "Save")
            Chk(m.Analyze.SetRunCaseFlag("Modal", False, False), "run flag Modal off")
            Chk(m.Analyze.RunAnalysis(), "RunAnalysis")
            m.Results.Setup.DeselectAllCasesAndCombosForOutput()
            For Each c In {"PD0", "PDX", "PDY", "HX", "HY"} : Chk(m.Results.Setup.SetCaseSelectedForOutput(c, True), "select " & c) : Next
            'kat düğümü ortalama yer değiştirmesi
            Dim avg As New Dictionary(Of String, Double)    'case|dxn|level
            Dim cnt As Integer = (sp.NxBays + 1) * (sp.NyBays + 1)
            For lev As Integer = 0 To sp.NStory
                For j As Integer = 0 To sp.NyBays
                    For i As Integer = 0 To sp.NxBays
                        Dim ni As Integer = fm.NodeAt(i, j, lev)
                        Dim nn As Integer, ob() As String = Nothing, el() As String = Nothing, lcx() As String = Nothing, stx() As String = Nothing, snx() As Double = Nothing, u1() As Double = Nothing, u2() As Double = Nothing, u3() As Double = Nothing, r1() As Double = Nothing, r2() As Double = Nothing, r3() As Double = Nothing
                        Chk(m.Results.JointDispl(pts(ni), eItemTypeElm.ObjectElm, nn, ob, el, lcx, stx, snx, u1, u2, u3, r1, r2, r3), "JointDispl")
                        Dim last As New Dictionary(Of String, Integer)
                        For q As Integer = 0 To nn - 1 : last(lcx(q)) = q : Next
                        For Each kv In last
                            Dim kx As String = kv.Key & "|X|" & lev, ky As String = kv.Key & "|Y|" & lev
                            If Not avg.ContainsKey(kx) Then avg(kx) = 0.0
                            If Not avg.ContainsKey(ky) Then avg(ky) = 0.0
                            avg(kx) += u1(kv.Value) / cnt : avg(ky) += u2(kv.Value) / cnt
                        Next
                    Next
                Next
            Next
            Dim csv As New StringBuilder
            csv.AppendLine("design;story;dxn;drift_lin_HX_m;drift_PD_increment_m;amp_ETABS;Q_program;one_over_1mQ;delta_s_program_used;sumPu_program_kN;fark_amp_vs_1_over_1mQ;sinif")
            Dim worst As Double = 0.0, worstN As String = "", nSwayWorst As Double = 0.0
            For Each dxn In {"X", "Y"}
                For k As Integer = 1 To sp.NStory
                    Dim lin As Double = Math.Abs(avg("H" & dxn & "|" & dxn & "|" & k)) - Math.Abs(avg("H" & dxn & "|" & dxn & "|" & (k - 1)))
                    Dim pdk As Double = (avg("PD" & dxn & "|" & dxn & "|" & k) - avg("PD0|" & dxn & "|" & k)) - (avg("PD" & dxn & "|" & dxn & "|" & (k - 1)) - avg("PD0|" & dxn & "|" & (k - 1)))
                    pdk = Math.Abs(pdk)
                    Dim amp As Double = pdk / lin
                    Dim q As Double = If(dxn = "X", st.QX(k), st.QY(k))
                    Dim formula As Double = 1.0 / (1.0 - q)
                    Dim used As Double = If(dxn = "X", st.DeltaSX(k), st.DeltaSY(k))
                    Dim ns As Boolean = If(dxn = "X", st.NonSwayX(k), st.NonSwayY(k))
                    Dim df As Double = amp - formula
                    csv.AppendLine(dname & ";" & k & ";" & dxn & ";" & lin.ToString("R", ci) & ";" & pdk.ToString("R", ci) & ";" & amp.ToString("R", ci) & ";" & q.ToString("R", ci) & ";" & formula.ToString("R", ci) & ";" & used.ToString("R", ci) & ";" & st.SumPu(k).ToString("R", ci) & ";" & df.ToString("R", ci) & ";" & If(ns, "non-sway", "sway"))
                    P("DS kat " & k & " yön " & dxn & ": Δ_lin(HX) " & lin.ToString("E4", ci) & " m, Δ_PD artış " & pdk.ToString("E4", ci) & " m, büyütme ETABS " & amp.ToString("F5", ci) & "; program Q " & q.ToString("F5", ci) & " -> 1/(1-Q) " & formula.ToString("F5", ci) & ", programın kullandığı δs " & used.ToString("F5", ci) & " (" & If(ns, "non-sway", "sway") & "); fark (ETABS − 1/(1−Q)) " & df.ToString("F5", ci))
                    If Math.Abs(df) > worst Then worst = Math.Abs(df) : worstN = "kat " & k & " " & dxn
                Next
            Next
            Program.P("GATE|V2b-DS|W|δs eşlemesi: ETABS P-Δ büyütmesi ↔ programın 1/(1−Q) (her kat x 2 yön)|maks |fark| " & worst.ToString("F5", ci) & " (" & worstN & ")|≤ 0,02 (mutlak)|" & If(worst <= 0.02, "GEÇTİ", "KALDI") & "|önyük 1,2D+1,6L tüm paneller; P-Δ doğrusal olmayan statik durum")
            File.WriteAllText(Path.Combine(Program.OutDir, "ds_" & dname & ".csv"), csv.ToString(), New UTF8Encoding(True))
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
