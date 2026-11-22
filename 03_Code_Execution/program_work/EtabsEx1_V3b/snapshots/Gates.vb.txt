Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports ETABSv1
Imports FemCore
Imports FemRcModel

'V3 gates computed from ETABS output in the cracked (response spectrum) session: V3-G (total weight), V3-DR (drift ratio), V3-Q (stability index).
'DR and Q are UYGULAMA-BAGIMSIZ: ETABS supplies displacements, member forces and story shears; the definitions are the program's (Checks.Drift, Stability.MaxQ).
'Every gate line is written as "GATE,<id>,<item>,<ETABS>,<program>,<ratio or diff %>,<note>" into the log (Program.P) and parsed by tools/ex1_v3_gate_table.ps1.
Module V3Gates
    Dim ci As CultureInfo = CultureInfo.InvariantCulture

    Function DisplayTable(m As cSapModel, key As String, ByRef fields() As String) As List(Of String())
        Dim tv As Integer, fi() As String = Nothing, nrec As Integer, td() As String = Nothing, fl() As String = Nothing
        Dim rt = m.DatabaseTables.GetTableForDisplayArray(key, fl, "", tv, fi, nrec, td)
        Dim rows As New List(Of String())
        fields = fi
        If rt <> 0 OrElse td Is Nothing OrElse fi Is Nothing Then Program.P("GATE-TABLE " & key & " ret=" & rt & " (not available)") : Return rows
        For i As Integer = 0 To nrec - 1 : rows.Add(td.Skip(i * fi.Length).Take(fi.Length).ToArray()) : Next
        Program.P("GATE-TABLE " & key & " records=" & nrec & " fields=" & String.Join("|", fi))
        For i As Integer = 0 To Math.Min(nrec, 12) - 1 : Program.P("   " & String.Join("|", rows(i))) : Next
        Return rows
    End Function

    Function FieldIdx(fields() As String, ParamArray names() As String) As Integer
        For Each nm In names
            For i As Integer = 0 To fields.Length - 1
                If String.Equals(fields(i), nm, StringComparison.OrdinalIgnoreCase) Then Return i
            Next
        Next
        Return -1
    End Function

    Function Num(s As String) As Double
        Dim v As Double
        If Double.TryParse(s, NumberStyles.Float, ci, v) Then Return v
        Return Double.NaN
    End Function

    Sub Run(m As cSapModel, fa As FrameAnalysis, spec As FrameSpec, tp As TbdyParams, pts As Dictionary(Of Integer, String), frames As Dictionary(Of Integer, String))
        Dim fmc = fa.Cracked.Model
        'V3-G: total seismic weight (mass source G + 0.3Q + 0.3S): ETABS mass table x g against FemCore total mass x g
        Try
            Dim fl() As String = Nothing
            Dim rows = DisplayTable(m, "Mass Summary by Story", fl)
            Dim ux As Integer = If(fl Is Nothing, -1, FieldIdx(fl, "UX"))
            If rows.Count > 0 AndAlso ux >= 0 Then
                Dim mass As Double = rows.Sum(Function(r) If(Double.IsNaN(Num(r(ux))), 0.0, Num(r(ux))))
                Dim wE As Double = mass * FrameModel.G, wP As Double = fa.Modal.TotalMass(0) * FrameModel.G
                Program.P("GATE,V3-G,seismic weight kN,ETABS " & wE.ToString("F3", ci) & ",program " & wP.ToString("F3", ci) & "," & (100.0 * (wE - wP) / wP).ToString("F4", ci) & " %,INFO only: FemCore TotalMass excludes the mass of restrained base joints; gate uses SumFz of the mass-source patterns")
            Else
                Program.P("GATE,V3-G,seismic weight kN,OLCULEMEDI,-,-,Mass Summary by Story table/UX field not found")
            End If
        Catch ex As Exception
            Program.P("GATE,V3-G,seismic weight kN,OLCULEMEDI,-,-," & ex.Message)
        End Try
        'joint displacements of the RS cases
        Dim U As New Dictionary(Of String, Double())      'key case|node -> u1,u2
        For ni As Integer = 0 To fmc.Nodes.Count - 1
            If Not pts.ContainsKey(ni) Then Continue For
            Dim nn As Integer, ob() As String = Nothing, el() As String = Nothing, lcx() As String = Nothing, stx() As String = Nothing, snx() As Double = Nothing, u1() As Double = Nothing, u2() As Double = Nothing, u3() As Double = Nothing, r1() As Double = Nothing, r2() As Double = Nothing, r3() As Double = Nothing
            m.Results.JointDispl(pts(ni), eItemTypeElm.ObjectElm, nn, ob, el, lcx, stx, snx, u1, u2, u3, r1, r2, r3)
            For i As Integer = 0 To nn - 1
                If lcx(i) = "EX" OrElse lcx(i) = "EY" Then U(lcx(i) & "|" & ni) = {u1(i), u2(i)}
            Next
        Next
        Dim dd3 As New TbdyParams With {.SDS = 0.294, .SD1 = 0.091}
        Dim lam As Double = Tbdy.Sae(dd3, fa.Modal.Period(0)) / Tbdy.Sae(tp, fa.Modal.Period(0))
        Dim ri As Double = tp.R / tp.I
        'V3-DR
        Dim worstE As Double = 0.0, worstP As Double = 0.0, wl As String = ""
        For d As Integer = 0 To 1
            Dim cs As String = If(d = 0, "EX", "EY")
            Dim rr = If(d = 0, fa.RSx, fa.RSy)
            For k As Integer = 1 To spec.NStory
                Dim wE As Double = 0.0, wP As Double = 0.0
                For j As Integer = 0 To spec.NyBays
                    For i As Integer = 0 To spec.NxBays
                        Dim nU As Integer = fa.Cracked.NodeAt(i, j, k), nL As Integer = fa.Cracked.NodeAt(i, j, k - 1)
                        If Not U.ContainsKey(cs & "|" & nU) Then Continue For
                        Dim ue As Double = Math.Abs(U(cs & "|" & nU)(d))
                        Dim le As Double = If(U.ContainsKey(cs & "|" & nL), Math.Abs(U(cs & "|" & nL)(d)), 0.0)
                        wE = Math.Max(wE, ue - le)
                        wP = Math.Max(wP, Math.Abs(rr.U(nU * 6 + d)) - Math.Abs(rr.U(nL * 6 + d)))
                    Next
                Next
                Dim rE As Double = lam * ri * wE / spec.StoryH, rP As Double = lam * ri * wP / spec.StoryH
                Program.P("GATE,V3-DR,drift ratio " & cs & " storey " & k & ",ETABS " & rE.ToString("F6", ci) & ",program " & rP.ToString("F6", ci) & "," & (100.0 * (rE - rP) / rP).ToString("F4", ci) & " %,lambda " & lam.ToString("F4", ci) & " R/I " & ri.ToString("F3", ci))
                If rE > worstE Then worstE = rE
                If rP > worstP Then worstP = rP : wl = cs & " k" & k
            Next
        Next
        Program.P("GATE,V3-DR,max drift ratio,ETABS " & worstE.ToString("F6", ci) & ",program " & worstP.ToString("F6", ci) & "," & (100.0 * (worstE - worstP) / worstP).ToString("F4", ci) & " %,worst " & wl & " limit 0.008")
        'V3-Q
        Try
            Dim fl() As String = Nothing
            Dim rows = DisplayTable(m, "Story Forces", fl)
            Dim iCase As Integer = If(fl Is Nothing, -1, FieldIdx(fl, "OutputCase", "Output Case", "Case"))
            Dim iLoc As Integer = If(fl Is Nothing, -1, FieldIdx(fl, "Location"))
            Dim iVX As Integer = If(fl Is Nothing, -1, FieldIdx(fl, "VX")), iVY As Integer = If(fl Is Nothing, -1, FieldIdx(fl, "VY"))
            If rows.Count = 0 OrElse iCase < 0 OrElse iLoc < 0 OrElse iVX < 0 Then
                Program.P("GATE,V3-Q,stability index,OLCULEMEDI,-,-,Story Forces table/fields not found")
                Return
            End If
            'static column axial forces of G, Q, S (element I end = lower end), tension positive in ETABS
            Dim axial As New Dictionary(Of String, Double)
            For Each pn In {"G", "Q", "S"}
                For ei As Integer = 0 To fmc.Elements.Count - 1
                    Dim el = fmc.Elements(ei)
                    If Math.Abs(el.Axes(0, 2)) <= 0.9 Then Continue For
                    Dim ff = Program.GetForces(m, frames(ei), pn)
                    If ff.Sta.Count = 0 Then Continue For
                    axial(pn & "|" & ei) = ff.Pv(ff.Sta.IndexOf(ff.Sta.Min()))
                Next
            Next
            Dim worstQE As Double = 0.0, worstQP As Double = 0.0, ql As String = ""
            For d As Integer = 0 To 1
                Dim cs As String = If(d = 0, "EX", "EY")
                Dim rr = If(d = 0, fa.RSx, fa.RSy)
                Dim shear As New List(Of Double)
                For Each r In rows
                    If r(iCase) = cs AndAlso r(iLoc).StartsWith("Bottom", StringComparison.OrdinalIgnoreCase) Then shear.Add(Math.Abs(Num(r(If(d = 0, iVX, iVY)))))
                Next
                shear = shear.OrderByDescending(Function(x) x).ToList()       'storey 1 (base) carries the largest shear
                If shear.Count < spec.NStory Then Program.P("GATE,V3-Q,stability index " & cs & ",OLCULEMEDI,-,-,story shear rows " & shear.Count) : Continue For
                For k As Integer = 1 To spec.NStory
                    Dim zb As Double = (k - 1) * spec.StoryH
                    Dim sumPE As Double = 0.0, sumPP As Double = 0.0
                    Dim pg = fmc.PatternIndex("G"), pq = fmc.PatternIndex("Q"), ps = fmc.PatternIndex("S")
                    For ei As Integer = 0 To fmc.Elements.Count - 1
                        Dim el = fmc.Elements(ei)
                        If Math.Abs(el.Axes(0, 2)) <= 0.9 Then Continue For
                        If Math.Abs(fmc.Nodes(el.NI).Z - zb) > 0.01 Then Continue For
                        If Not axial.ContainsKey("G|" & ei) Then Continue For
                        sumPE += Math.Abs((1.0 + fa.Ez) * axial("G|" & ei) + axial("Q|" & ei) + 0.2 * axial("S|" & ei))
                        sumPP += Math.Abs((1.0 + fa.Ez) * fa.Rc.FaceForce(pg)(ei)(0) + fa.Rc.FaceForce(pq)(ei)(0) + 0.2 * fa.Rc.FaceForce(ps)(ei)(0))
                    Next
                    Dim n1 As Integer = fa.Cracked.NodeAt(0, 0, k), n0 As Integer = fa.Cracked.NodeAt(0, 0, k - 1)
                    Dim dE As Double = Math.Abs(U(cs & "|" & n1)(d)) - If(U.ContainsKey(cs & "|" & n0), Math.Abs(U(cs & "|" & n0)(d)), 0.0)
                    Dim dP As Double = Math.Abs(rr.U(n1 * 6 + d)) - Math.Abs(rr.U(n0 * 6 + d))
                    Dim qE As Double = sumPE * tp.D * dE / (shear(k - 1) * spec.StoryH)
                    Dim qP As Double = sumPP * tp.D * dP / (rr.StoryShear(k - 1) * spec.StoryH)
                    Program.P("GATE,V3-Q,Q " & cs & " storey " & k & ",ETABS " & qE.ToString("F5", ci) & ",program " & qP.ToString("F5", ci) & "," & (100.0 * (qE - qP) / qP).ToString("F3", ci) & " %,sumPu ETABS " & sumPE.ToString("F1", ci) & " program " & sumPP.ToString("F1", ci) & " Vus ETABS " & shear(k - 1).ToString("F2", ci) & " program " & rr.StoryShear(k - 1).ToString("F2", ci))
                    If qE > worstQE Then worstQE = qE
                    If qP > worstQP Then worstQP = qP : ql = cs & " k" & k
                Next
            Next
            Program.P("GATE,V3-Q,max Q,ETABS " & worstQE.ToString("F5", ci) & ",program " & worstQP.ToString("F5", ci) & "," & (100.0 * (worstQE - worstQP) / Math.Max(worstQP, 1.0E-12)).ToString("F3", ci) & " %,worst " & ql & " limit 0.05")
        Catch ex As Exception
            Program.P("GATE,V3-Q,stability index,OLCULEMEDI,-,-," & ex.Message)
        End Try
    End Sub
End Module
