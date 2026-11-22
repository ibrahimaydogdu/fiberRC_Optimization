Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports FemCore
Imports FemRcModel
Imports RcCore

'Ex1JtOffline (PCR-29 draft input): ETABS-free re-evaluation of the joint-shear ratio of recorded design vectors with the FROZEN program.
'Variants (ratio = Vu / (phi Vn); max over all joints x directions):
' P   = program rule (JointShear.Check logic replicated; regression against JointShear.Check)
' A   = 29a: confinement class by shear-direction beams (inline): coef 1.7 (4 faces) / 1.2 (3 faces or two inline faces) / 1.0
' AC  = A + 29c: ETABS 12/15/20 coefficient scale in SI (0.9966 / 1.2457 / 1.6609)
' ABC = AC + 29b: Vcol = min(SumMpr, SumMnc,col)/H (INFERENCE from ETABS fit; not documented)
'Usage: Ex1JtOffline --list <all_runs.csv> --out <csv> [--dop N]. Rows with T = 0 in source, unique by (fibre flag, price, x) as in Ex1ShearFixRun.
Module Program
    Dim ci As CultureInfo = CultureInfo.InvariantCulture
    Function Arg(args() As String, name As String, def As String) As String
        For i As Integer = 0 To args.Length - 2
            If args(i) = "--" & name Then Return args(i + 1)
        Next
        Return def
    End Function
    Class Row
        Public Idx As Integer, File As String, Dll8 As String, Method As String, Fibre As Integer, Price As Double, TOrig As Double, CostOrig As Double, X As Integer(), Dup As Integer
    End Class
    Function SC(coef As Double) As Double
        If coef = 1.7 Then Return 1.6609
        If coef = 1.2 Then Return 1.2457
        Return 0.9966
    End Function

    Sub Main(args() As String)
        Dim lines = System.IO.File.ReadAllLines(Arg(args, "list", "")).Skip(1).Where(Function(s) s.Trim() <> "").ToList()
        Dim rows As New List(Of Row)
        Dim seen As New Dictionary(Of String, Row)
        For Each ln In lines
            Dim f = ln.Split(","c)
            Dim r As New Row With {.File = f(0), .Dll8 = f(1), .Method = f(2), .Fibre = Integer.Parse(f(6)), .Price = Double.Parse(f(7), ci), .CostOrig = Double.Parse(f(9), ci), .TOrig = Double.Parse(f(10), ci)}
            r.X = f(12).Split(" "c).Where(Function(s) s <> "").Select(Function(s) Integer.Parse(s)).ToArray()
            If r.TOrig <> 0.0 Then Continue For
            Dim key As String = r.Fibre & "|" & r.Price.ToString("R", ci) & "|" & String.Join(",", r.X)
            If seen.ContainsKey(key) Then
                seen(key).Dup += 1
                Continue For
            End If
            r.Idx = rows.Count + 1
            seen(key) = r
            rows.Add(r)
        Next
        Console.WriteLine("rows " & rows.Count & ", library " & GetType(Ex1Problem).Assembly.Location)
        Dim res(rows.Count - 1) As String
        Dim sw = Diagnostics.Stopwatch.StartNew()
        Dim done As Integer = 0
        Dim opts As New ParallelOptions With {.MaxDegreeOfParallelism = Integer.Parse(Arg(args, "dop", "4"))}
        Parallel.For(0, rows.Count, opts, Sub(i)
                                              Dim r = rows(i)
                                              Try
                                                  res(i) = Eval(r)
                                              Catch ex As Exception
                                                  res(i) = r.Idx & "," & r.File & ",ERROR,""" & ex.Message.Replace(vbCr, " ").Replace(vbLf, " ") & """"
                                              End Try
                                              Dim n As Integer = Threading.Interlocked.Increment(done)
                                              If n Mod 100 = 0 Then Console.WriteLine("[" & n & "/" & rows.Count & "] " & (sw.ElapsedMilliseconds / 60000.0).ToString("F1", ci) & " min")
                                          End Sub)
        System.IO.File.WriteAllText(Arg(args, "out", "out.csv"), "idx,file,method,fibre,price,n_dup,cost_src,cost_eval,T_eval,prog_ratio_check,ratioP,ratioA,ratioAC,ratioABC,jointP,jointABC,nviolP,nviolA,nviolAC,nviolABC,nCapActive,nonroofABC" & vbLf & String.Join(vbLf, res) & vbLf)
        Console.WriteLine("rows written " & res.Length & " in " & (sw.ElapsedMilliseconds / 60000.0).ToString("F1", ci) & " min")
    End Sub

    Function Eval(r As Row) As String
        Dim prs As New PriceSet With {.Fibre = r.Price}
        Dim dd3 As New TbdyParams With {.SDS = 0.294, .SD1 = 0.091}
        Dim sp As New FrameSpec, tp As New TbdyParams
        Dim prob As New Ex1Problem(sp, tp, dd3, prs, r.Fibre = 1, 1.0, True)
        Dim d As Ex1Design = prob.Decode(r.X)
        Dim ev = Ex1Evaluator.Evaluate(sp, d, tp, dd3, prs)
        Dim fa = ev.Analysis
        Dim fibs As New Dictionary(Of String, BeamFibre)
        For Each kv In d.Beams : fibs(kv.Key) = kv.Value.Fibre : Next
        Dim colShear As New Dictionary(Of String, ColumnShearResult)
        For Each g In fa.Gross.ColumnGroups : colShear(g) = ColumnShear.Design(fa, ev.ColRes(g), ev.ColRes, ev.BeamRes, fibs) : Next
        Dim jshear = JointShear.Check(fa, sp, ev.ColRes, colShear, ev.BeamRes, fibs)
        Dim joints = Checks.StrongColumn(fa, sp, ev.ColRes, ev.BeamRes, fibs)
        Dim mcOf As New Dictionary(Of String, Double)
        For Each j In joints : mcOf(j.Name) = j.SumMrColumns : Next
        Dim progMax As Double = Double.MinValue
        For Each j In jshear : progMax = Math.Max(progMax, j.G + 1.0) : Next

        Dim m = fa.Gross
        Dim mm = m.Model
        Dim beams = ev.BeamRes, cols = ev.ColRes
        Dim mx(3) As Double, nv(3) As Integer, nCap As Integer = 0
        Dim nameP As String = "", nameABC As String = "", nonroofABC As Integer = 0
        For k As Integer = 1 To sp.NStory
            For j As Integer = 0 To sp.NyBays
                For i As Integer = 0 To sp.NxBays
                    Dim node As Integer = m.NodeAt(i, j, k)
                    For dir As Integer = 0 To 1
                        Dim nm As String = "J" & i & j & k & If(dir = 0, "x", "y")
                        Dim hasAbove As Boolean = False
                        Dim cg As ColumnGroupResult = Nothing
                        For ei As Integer = 0 To mm.Elements.Count - 1
                            Dim e = mm.Elements(ei)
                            If Math.Abs(e.Axes(0, 2)) <= 0.9 Then Continue For
                            If e.NJ = node Then cg = cols(e.Group)
                            If e.NI = node Then hasAbove = True
                        Next
                        Dim tops As New List(Of Double), bots As New List(Of Double), bws As New List(Of Double), mTop As New List(Of Double), mBot As New List(Of Double)
                        For ei As Integer = 0 To mm.Elements.Count - 1
                            Dim e = mm.Elements(ei)
                            If Math.Abs(e.Axes(0, 2)) > 0.9 OrElse e.Story <> k Then Continue For
                            If e.NI <> node AndAlso e.NJ <> node Then Continue For
                            Dim alongX As Boolean = Math.Abs(mm.Nodes(e.NJ).X - mm.Nodes(e.NI).X) > 0.001
                            If alongX <> (dir = 0) Then Continue For
                            Dim br = beams(e.Group)
                            tops.Add(br.AsTop) : bots.Add(br.AsBot) : bws.Add(br.B)
                            Dim fb As BeamFibre = If(fibs.ContainsKey(e.Group), fibs(e.Group), Nothing)
                            mTop.Add(BeamShear.MrOf(br, br.AsTop, fb)) : mBot.Add(BeamShear.MrOf(br, br.AsBot, fb))
                        Next
                        Dim as12 As Double, mpr12 As Double
                        If tops.Count = 2 Then
                            Dim p1 As Double = tops(0) + bots(1), p2 As Double = tops(1) + bots(0)
                            as12 = Math.Max(p1, p2)
                            mpr12 = If(p1 >= p2, mTop(0) + mBot(1), mTop(1) + mBot(0))
                        ElseIf tops.Count = 1 Then
                            as12 = Math.Max(tops(0), bots(0))
                            mpr12 = Math.Max(mTop(0), mBot(0))
                        End If
                        Dim H As Double = sp.StoryH * 1000.0
                        Dim hC As Double = If(dir = 0, cg.H, cg.B), bC As Double = If(dir = 0, cg.B, cg.H)
                        Dim bwMax As Double = 0.0
                        For Each w In bws : bwMax = Math.Max(bwMax, w) : Next
                        Dim bj As Double = Math.Min(bC, bwMax + hC)
                        Dim faceCountX As Integer = 0, faceCountY As Integer = 0
                        For ei As Integer = 0 To mm.Elements.Count - 1
                            Dim e2 = mm.Elements(ei)
                            If Math.Abs(e2.Axes(0, 2)) > 0.9 OrElse e2.Story <> k Then Continue For
                            If e2.NI <> node AndAlso e2.NJ <> node Then Continue For
                            Dim bw2 As Double = beams(e2.Group).B
                            Dim alongX2 As Boolean = Math.Abs(mm.Nodes(e2.NJ).X - mm.Nodes(e2.NI).X) > 0.001
                            If alongX2 Then
                                If bw2 >= 0.75 * cg.B Then faceCountX += 1
                            Else
                                If bw2 >= 0.75 * cg.H Then faceCountY += 1
                            End If
                        Next
                        Dim nConf As Integer = faceCountX + faceCountY
                        Dim inl As Integer = If(dir = 0, faceCountX, faceCountY)
                        Dim coefP As Double = If(nConf = 4, 1.7, If(nConf = 3 OrElse faceCountX = 2 OrElse faceCountY = 2, 1.2, 1.0))
                        Dim coefA As Double = If(nConf = 4, 1.7, If(nConf = 3 OrElse inl = 2, 1.2, 1.0))
                        Dim aj As Double = bj * hC, rt As Double = Math.Sqrt(cg.Fc)
                        Dim vkP As Double = If(hasAbove, mpr12 / H, 0.0)
                        Dim mc As Double = mcOf(nm)
                        Dim vkC As Double = If(hasAbove, Math.Min(mpr12, mc) / H, 0.0)
                        If hasAbove AndAlso mc < mpr12 Then nCap += 1
                        Dim vu0 As Double = 1.25 * 420.0 * as12
                        Dim rp As Double = Math.Max(vu0 - vkP, 0.0) / (0.85 * coefP * rt * aj)
                        Dim ra As Double = Math.Max(vu0 - vkP, 0.0) / (0.85 * coefA * rt * aj)
                        Dim rac As Double = Math.Max(vu0 - vkP, 0.0) / (0.85 * SC(coefA) * rt * aj)
                        Dim rabc As Double = Math.Max(vu0 - vkC, 0.0) / (0.85 * SC(coefA) * rt * aj)
                        Dim v() As Double = {rp, ra, rac, rabc}
                        For q As Integer = 0 To 3
                            If v(q) > mx(q) Then
                                mx(q) = v(q)
                                If q = 0 Then nameP = nm
                                If q = 3 Then nameABC = nm : nonroofABC = If(k < sp.NStory, 1, 0)
                            End If
                            If v(q) > 1.0 Then nv(q) += 1
                        Next
                    Next
                Next
            Next
        Next
        Return String.Join(",", New String() {r.Idx.ToString(), r.File, r.Method, r.Fibre.ToString(), r.Price.ToString("R", ci), (r.Dup + 1).ToString(), r.CostOrig.ToString("R", ci), ev.Cost.Total.ToString("R", ci), ev.T.ToString("R", ci), (mx(0) / progMax - 1.0).ToString("E3", ci), mx(0).ToString("R", ci), mx(1).ToString("R", ci), mx(2).ToString("R", ci), mx(3).ToString("R", ci), nameP, nameABC, nv(0).ToString(), nv(1).ToString(), nv(2).ToString(), nv(3).ToString(), nCap.ToString(), nonroofABC.ToString()})
    End Function
End Module
