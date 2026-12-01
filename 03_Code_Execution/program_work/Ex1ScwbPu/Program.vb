Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports FemCore
Imports FemRcModel
Imports RcCore

'Ex1ScwbPu: PROGRAM-side dump for the SCWB diagnosis (no ETABS). Same evaluation calls as Ex1Margins; for every joint (below roof), every direction, prints the axial range (min/max Nd over the
'seismic combinations) used by Checks.StrongColumn, Mr at both ends, the program SumMrCol/SumMrBeam, and the Mr(P) curve of the column below at fixed P. Does not modify any frozen file.
'Usage: Ex1ScwbPu <xfile> <fibre 0|1>
Module Program
    Dim ci As CultureInfo = CultureInfo.InvariantCulture
    Sub Main(args() As String)
        Dim xv As Integer() = File.ReadAllText(args(0)).Replace(vbCr, "").Replace(vbLf, ",").Trim(","c).Split(New Char() {","c, " "c}, StringSplitOptions.RemoveEmptyEntries).Select(Function(s) Integer.Parse(s, ci)).ToArray()
        Dim useFibre As Boolean = args(1) = "1"
        Dim prs As New PriceSet With {.Fibre = 90.0}
        Dim dd3 As New TbdyParams With {.SDS = 0.294, .SD1 = 0.091}
        Dim sp As New FrameSpec, tp As New TbdyParams
        Dim prob As New Ex1Problem(sp, tp, dd3, prs, useFibre, 1.0, True)
        Dim d As Ex1Design = prob.Decode(xv)
        Dim r = Ex1Evaluator.Evaluate(sp, d, tp, dd3, prs)
        Dim fa = r.Analysis
        Dim fibs As New Dictionary(Of String, BeamFibre)
        For Each kv In d.Beams : fibs(kv.Key) = kv.Value.Fibre : Next
        Dim joints = Checks.StrongColumn(fa, sp, r.ColRes, r.BeamRes, fibs)
        Dim m = fa.Gross
        Dim mm = m.Model
        Console.WriteLine("cost " & r.Cost.Total.ToString("R", ci) & " T " & r.T.ToString("R", ci))
        Console.WriteLine("joint;dir;role;elem;group;B;H;fc;nbars;dia;NdMin_kN;NdMax_kN;Mr_NdMin_kNm;Mr_NdMax_kNm;Mr_used_kNm;ProgSumMrCol_kNm;ProgSumMrBeam_kNm;Pused_kN;Slope_kNm_per_kN;Mr_P0;Mr_P100;Mr_P200;Mr_P300;Mr_P400;Mr_P600;Mr_P800;Mr_P1000;Mr_P1500")
        For k As Integer = 1 To sp.NStory
            For j As Integer = 0 To sp.NyBays
                For i As Integer = 0 To sp.NxBays
                    Dim node As Integer = m.NodeAt(i, j, k)
                    For dir As Integer = 0 To 1
                        Dim nm As String = "J" & i & j & k & If(dir = 0, "x", "y")
                        Dim jr = joints.First(Function(x) x.Name = nm)
                        Dim below As Integer = -1, above As Integer = -1
                        For ei As Integer = 0 To mm.Elements.Count - 1
                            Dim e = mm.Elements(ei)
                            If Math.Abs(e.Axes(0, 2)) <= 0.9 Then Continue For
                            If e.NJ = node Then below = ei
                            If e.NI = node Then above = ei
                        Next
                        For Each pr In {Tuple.Create("below", below), Tuple.Create("above", above)}
                            Dim ci2 As Integer = pr.Item2
                            If ci2 < 0 Then Continue For
                            Dim e = mm.Elements(ci2)
                            Dim cg = r.ColRes(e.Group)
                            Dim ndMin As Double = Double.MaxValue, ndMax As Double = 0.0
                            For Each cs In fa.Combos
                                If Not cs.Seismic Then Continue For
                                For q As Integer = 0 To cs.Forces.Count - 1
                                    Dim f = cs.Forces(q)(ci2)
                                    Dim pu As Double = If(e.NJ = node, -f(6), f(0)) * 1000.0
                                    ndMin = Math.Min(ndMin, pu) : ndMax = Math.Max(ndMax, pu)
                                Next
                            Next
                            Dim sec = If(dir = 0, ColumnDesign.MakeSection(cg.B, cg.H, cg.Fc, cg.NBars, cg.BarDia, False), ColumnDesign.MakeSection(cg.H, cg.B, cg.Fc, cg.NBars, cg.BarDia, False, True))
                            Dim a As Double = ColumnShear.MrAtP(sec, ndMin), b As Double = ColumnShear.MrAtP(sec, ndMax)
                            Dim s As String = nm & ";" & If(dir = 0, "x", "y") & ";" & pr.Item1 & ";" & e.Name & ";" & e.Group & ";" & cg.B.ToString("F0", ci) & ";" & cg.H.ToString("F0", ci) & ";" & cg.Fc.ToString("F0", ci) & ";" & cg.NBars & ";" & cg.BarDia.ToString("F0", ci) & ";" &
                                (ndMin / 1000.0).ToString("F2", ci) & ";" & (ndMax / 1000.0).ToString("F2", ci) & ";" & (a / 1.0E6).ToString("F3", ci) & ";" & (b / 1.0E6).ToString("F3", ci) & ";" & (Math.Min(a, b) / 1.0E6).ToString("F3", ci) & ";" &
                                (jr.SumMrColumns / 1.0E6).ToString("F3", ci) & ";" & (jr.SumMrBeams / 1.0E6).ToString("F3", ci)
                            Dim pUsed As Double = If(a <= b, ndMin, ndMax)
                            Dim slope As Double = (ColumnShear.MrAtP(sec, pUsed + 10000.0) - ColumnShear.MrAtP(sec, Math.Max(pUsed - 10000.0, 0.0))) / (pUsed + 10000.0 - Math.Max(pUsed - 10000.0, 0.0)) * 1000.0 / 1.0E6
                            s &= ";" & (pUsed / 1000.0).ToString("F2", ci) & ";" & slope.ToString("F5", ci)
                            For Each pk In {0.0, 100.0, 200.0, 300.0, 400.0, 600.0, 800.0, 1000.0, 1500.0}
                                s &= ";" & (ColumnShear.MrAtP(sec, pk * 1000.0) / 1.0E6).ToString("F3", ci)
                            Next
                            Console.WriteLine(s)
                        Next
                    Next
                Next
            Next
        Next
    End Sub
End Module
