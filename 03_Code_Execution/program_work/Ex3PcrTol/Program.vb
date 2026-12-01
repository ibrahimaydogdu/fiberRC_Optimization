Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Threading.Tasks
Imports FemRcModel
Imports Ex2Model
Imports Ex3Model

'Ex3PcrTol (PCR-30 offline, ETABS-free, no campaign): effect of tolerances on the recorded FEASIBLE points of the WP-7 feasibility pool (feas_random_*.csv, feas_fixed_points.csv;
'frozen Ex3Model.dll 0379101b...). The tolerance only TIGHTENS constraints, so infeasible points stay infeasible; only T = 0 points are re-evaluated (same Ex3Problem options as Ex3Feas).
'Scenarios (all post-processing of the Ex3Result; no program change):
'  AVS_DEM_t : beam Av/s requirement strength part x (1+t) (Av,min floor kept), spacing S re-chosen (S = min(av/req, Smax)); trip if S < 50 mm; cost: stirrup mass re-computed (Ex3Evaluator formula).
'  AVS_ALL_t : final requirement incl. Av,min x (1+t) (upper bound).
'  CD2_t     : column biaxial P-M D/C x (1+t) <= 1 (g1 form).
'  B1B_t     : bottom-face beam As x (1+t) (PLAIN arms only): eps_t >= 0.004 and As/AsCap <= 1 re-checked at unchanged d and layout (approximation; no re-fit); cost: bottom longitudinal mass.
'Usage: Ex3PcrTol --csv <file> --out <csv>   (arm column selects the Ex3Problem: PLAIN_main, FIBRE_main, PLAIN_fullbox)
Module Program
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    Function Arg(args() As String, name As String, def As String) As String
        For i As Integer = 0 To args.Length - 2
            If args(i) = "--" & name Then Return args(i + 1)
        Next
        Return def
    End Function
    Function Sha256Of(path As String) As String
        Using fs = File.OpenRead(path)
            Using sha = System.Security.Cryptography.SHA256.Create()
                Return BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "").ToLowerInvariant()
            End Using
        End Using
    End Function
    Class P
        Public Arm, Label As String, X As Integer(), Cost, T As Double, Line As String
    End Class
    Function KgPerMm2(a As Double) As Double
        Return a * 1.0E-6 * Ex3Evaluator.SteelDensity
    End Function

    Function Main(args() As String) As Integer
        Dim pr As New RcCore.PriceSet With {.Fibre = 90.0}
        Dim spec As New FrameSpec3D
        Dim probs As New Dictionary(Of String, Ex3Problem)
        probs("PLAIN_main") = New Ex3Problem(spec, pr, False, ShearModels.ByName("delta", False), 1.0, False)
        probs("PLAIN_fullbox") = New Ex3Problem(spec, pr, False, ShearModels.ByName("delta", False), 1.0, True)
        probs("FIBRE_main") = New Ex3Problem(spec, pr, True, ShearModels.ByName("delta", True), 1.0, False)
        For Each pb In probs.Values
            pb.Opts.ReportDrift = True : pb.Opts.G9Constraint = False : pb.Opts.BothWindSigns = False : pb.Opts.BeamAxial = True : pb.Opts.DeflCheck = True
        Next
        Dim tAvs() As Double = {0.05, 0.075, 0.1}
        Dim tB1b() As Double = {0.1, 0.3, 0.34}
        Dim lines = File.ReadAllLines(Arg(args, "csv", "")).Skip(1).Where(Function(s) s.Trim() <> "").ToList()
        Dim pts As New List(Of P)
        For Each ln In lines
            Dim f = ln.Split(","c)
            Dim p As New P With {.Arm = f(0), .Label = f(1), .X = f(2).Split(" "c).Select(Function(s) Integer.Parse(s)).ToArray()}
            p.Cost = Double.Parse(f(3), ci) : p.T = Double.Parse(f(4), ci)
            pts.Add(p)
        Next
        Dim hdr As New StringBuilder("arm,label,x,cost_TL,T_src,cost_eval,T_eval,stirKg_base")
        For Each t In tAvs : hdr.Append(",dCost_AVSDEM_" & t.ToString(ci) & ",trip_AVSDEM_" & t.ToString(ci) & ",dCost_AVSALL_" & t.ToString(ci) & ",trip_AVSALL_" & t.ToString(ci)) : Next
        hdr.Append(",maxDcr,CD2_0.07_ok,minS_mm,nGroupsAvsStrengthGov")
        For Each t In tB1b : hdr.Append(",dCost_B1B_" & t.ToString(ci) & ",ok_B1B_" & t.ToString(ci)) : Next
        Dim res(pts.Count - 1) As String
        Dim todo = Enumerable.Range(0, pts.Count).Where(Function(i) pts(i).T = 0.0).ToList()
        Console.WriteLine("points " & pts.Count & " feasible-to-evaluate " & todo.Count)
        Parallel.ForEach(todo, New ParallelOptions With {.MaxDegreeOfParallelism = Integer.Parse(Arg(args, "dop", "8"))}, Sub(i)
                                                                                                                              Dim p = pts(i)
                                                                                                                              Try
                                                                                                                                  Dim pb = probs(p.Arm)
                                                                                                                                  Dim r = pb.Evaluate(p.X)
                                                                                                                                  Dim m = r.Analysis.GrossFrame.Model
                                                                                                                                  Dim av As Double = 2.0 * Math.PI * BarFit.StirrupDia * BarFit.StirrupDia / 4.0
                                                                                                                                  Dim setLenOf = Function(b As Double, h As Double) (2.0 * (b - 2.0 * Ex3Evaluator.StirrupCover) + 2.0 * (h - 2.0 * Ex3Evaluator.StirrupCover) + 2.0 * Ex3Evaluator.HookLen * BarFit.StirrupDia) * 0.001
                                                                                                                                  Dim stirPerM As Double = KgPerMm2(Math.PI * BarFit.StirrupDia ^ 2 / 4.0)
                                                                                                                                  Dim rebS As Double = pr.RebarPerKg(12.0), rebL As Double = pr.RebarPerKg(16.0)
                                                                                                                                  Dim nA As Integer = tAvs.Length
                                                                                                                                  Dim dDem(nA - 1) As Double, dAll(nA - 1) As Double, tripDem(nA - 1) As Integer, tripAll(nA - 1) As Integer
                                                                                                                                  Dim kgBase As Double = 0.0, minS As Double = Double.PositiveInfinity, nStr As Integer = 0
                                                                                                                                  For Each kv In r.BeamShr
                                                                                                                                      Dim g = kv.Key, bs = kv.Value, br = r.BeamRes(g)
                                                                                                                                      minS = Math.Min(minS, bs.S)
                                                                                                                                      If bs.AvPerS > 0.0 AndAlso bs.AvSStrength >= bs.AvSMin Then nStr += 1
                                                                                                                                      Dim sl As Double = setLenOf(br.B, br.H)
                                                                                                                                      Dim sD(nA - 1) As Double, sA(nA - 1) As Double
                                                                                                                                      For k As Integer = 0 To nA - 1
                                                                                                                                          Dim rd As Double = Math.Max(bs.AvSStrength * (1.0 + tAvs(k)), bs.AvSMin)
                                                                                                                                          Dim ra As Double = bs.AvPerS * (1.0 + tAvs(k))
                                                                                                                                          sD(k) = If(rd > 0.0, Math.Min(av / rd, bs.SMax), bs.SMax)
                                                                                                                                          sA(k) = If(ra > 0.0, Math.Min(av / ra, bs.SMax), bs.SMax)
                                                                                                                                          If sD(k) < 50.0 Then tripDem(k) += 1
                                                                                                                                          If sA(k) < 50.0 Then tripAll(k) += 1
                                                                                                                                      Next
                                                                                                                                      For ei As Integer = 0 To m.Elements.Count - 1
                                                                                                                                          Dim e = m.Elements(ei)
                                                                                                                                          If e.Group <> g OrElse r.Analysis.GrossFrame.IsColumn(ei) Then Continue For
                                                                                                                                          Dim kg0 As Double = (e.Length * 1000.0 / bs.S + 1.0) * sl * stirPerM
                                                                                                                                          kgBase += kg0
                                                                                                                                          For k As Integer = 0 To nA - 1
                                                                                                                                              dDem(k) += ((e.Length * 1000.0 / sD(k) + 1.0) * sl * stirPerM - kg0) * rebS
                                                                                                                                              dAll(k) += ((e.Length * 1000.0 / sA(k) + 1.0) * sl * stirPerM - kg0) * rebS
                                                                                                                                          Next
                                                                                                                                      Next
                                                                                                                                  Next
                                                                                                                                  Dim maxDcr As Double = r.ColRes.Values.Max(Function(c) c.DcrMax)
                                                                                                                                  'B1B (plain arms): bottom As x (1+t)
                                                                                                                                  Dim nB As Integer = tB1b.Length
                                                                                                                                  Dim dB(nB - 1) As Double, okB(nB - 1) As String
                                                                                                                                  For k As Integer = 0 To nB - 1 : okB(k) = "na" : Next
                                                                                                                                  If p.Arm <> "FIBRE_main" Then
                                                                                                                                      For k As Integer = 0 To nB - 1
                                                                                                                                          Dim ok As Boolean = True
                                                                                                                                          For Each kv In r.BeamRes
                                                                                                                                              Dim br = kv.Value
                                                                                                                                              Dim asN As Double = br.AsBot * (1.0 + tB1b(k))
                                                                                                                                              If asN / br.LayBot.AsCap - 1.0 > 0.0 Then ok = False
                                                                                                                                              Dim asb As Double = BeamDesignGravity.BendingSteel(br.B, br.H, br.DBot, asN, br.NtMax, br.Fc, Nothing)
                                                                                                                                              Dim et As Double = If(asb <= 0.0, Double.PositiveInfinity, BeamDesignGravity.FlexFixed(br.B, br.H, br.DBot, asb, br.Fc, Nothing).EpsT)
                                                                                                                                              If et < 0.004 Then ok = False
                                                                                                                                              For ei As Integer = 0 To m.Elements.Count - 1
                                                                                                                                                  If m.Elements(ei).Group = kv.Key AndAlso Not r.Analysis.GrossFrame.IsColumn(ei) Then dB(k) += KgPerMm2(asN - br.AsBot) * m.Elements(ei).Length * rebL
                                                                                                                                              Next
                                                                                                                                          Next
                                                                                                                                          okB(k) = If(ok, "1", "0")
                                                                                                                                      Next
                                                                                                                                  End If
                                                                                                                                  Dim sb As New StringBuilder
                                                                                                                                  sb.Append(p.Arm & "," & p.Label.Replace(","c, ";"c) & "," & String.Join(" ", p.X) & "," & p.Cost.ToString("R", ci) & "," & p.T.ToString("R", ci) & "," & r.Cost.Total.ToString("R", ci) & "," & r.T.ToString("R", ci) & "," & kgBase.ToString("R", ci))
                                                                                                                                  For k As Integer = 0 To nA - 1
                                                                                                                                      sb.Append("," & dDem(k).ToString("R", ci) & "," & tripDem(k) & "," & dAll(k).ToString("R", ci) & "," & tripAll(k))
                                                                                                                                  Next
                                                                                                                                  sb.Append("," & maxDcr.ToString("R", ci) & "," & If(maxDcr * 1.07 <= 1.0, "1", "0") & "," & minS.ToString("R", ci) & "," & nStr)
                                                                                                                                  For k As Integer = 0 To nB - 1 : sb.Append("," & dB(k).ToString("R", ci) & "," & okB(k)) : Next
                                                                                                                                  res(i) = sb.ToString()
                                                                                                                              Catch ex As Exception
                                                                                                                                  res(i) = p.Arm & "," & p.Label & ",ERROR,""" & ex.Message.Replace(vbCr, " ").Replace(vbLf, " ") & """"
                                                                                                                              End Try
                                                                                                                          End Sub)
        Dim sbo As New StringBuilder(hdr.ToString() & vbLf)
        For Each i In todo : sbo.Append(res(i) & vbLf) : Next
        File.WriteAllText(Arg(args, "out", "ex3_tol.csv"), sbo.ToString(), New UTF8Encoding(False))
        Console.WriteLine("done; Ex3Model.dll sha256=" & Sha256Of(GetType(Ex3Problem).Assembly.Location))
        Return 0
    End Function
End Module
