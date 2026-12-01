Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading.Tasks
Imports FemCore
Imports FemRcModel
Imports RcCore

'Ex1ShearTol (PCR-30 offline, ETABS-free): cost and feasibility effect of an Av/s tolerance on the recorded T = 0 designs. Analysis copy FemRcModelFix is read-only; BOTH legacy flags True
'(= frozen campaign rule; cost_eval reproduces the recorded cost). Per design and tolerance: required Av/s x (1+tol), spacings re-chosen with the program rules (floor 50 mm, ACI limits),
'stirrup mass re-computed per member (same formula as Ex1Evaluator), delta cost = delta kg x RebarPerKg(12). Feasibility: C1d (av/AvConf < 50 mm) trips -> infeasible.
'Modes: DEM = tolerance on the demand part (Ve/phi - Vc)/(fyt d) before the Av,min floor; ALL = tolerance on the final requirement incl. Av,min (upper bound). Crush check is not tolerance-scaled.
Module Program
    Dim ci As CultureInfo = CultureInfo.InvariantCulture
    Function Arg(args() As String, name As String, def As String) As String
        For i As Integer = 0 To args.Length - 2
            If args(i) = "--" & name Then Return args(i + 1)
        Next
        Return def
    End Function
    Class Row
        Public Idx As Integer, File As String, Method As String, Fibre As Integer, Price As Double, CostSrc As Double, X As Integer(), Dup As Integer
    End Class
    Sub Main(args() As String)
        BeamShear.LegacyGroupZeroVc = True
        JointShear.LegacyConfinementClass = True
        Dim tols() As Double = {0.0, 0.05, 0.075, 0.1}
        Dim lines = System.IO.File.ReadAllLines(Arg(args, "list", "")).Skip(1).Where(Function(s) s.Trim() <> "").ToList()
        Dim rows As New List(Of Row)
        Dim seen As New Dictionary(Of String, Row)
        For Each ln In lines
            Dim f = ln.Split(","c)
            Dim r As New Row With {.File = f(0), .Method = f(2), .Fibre = Integer.Parse(f(6)), .Price = Double.Parse(f(7), ci), .CostSrc = Double.Parse(f(9), ci)}
            Dim tOrig As Double = Double.Parse(f(10), ci)
            r.X = f(12).Split(" "c).Where(Function(s) s <> "").Select(Function(s) Integer.Parse(s)).ToArray()
            If tOrig <> 0.0 Then Continue For
            Dim key As String = r.Fibre & "|" & r.Price.ToString("R", ci) & "|" & String.Join(",", r.X)
            If seen.ContainsKey(key) Then
                seen(key).Dup += 1
                Continue For
            End If
            r.Idx = rows.Count + 1
            seen(key) = r
            rows.Add(r)
        Next
        Console.WriteLine("rows " & rows.Count)
        Dim res(rows.Count - 1) As String
        Dim opts As New ParallelOptions With {.MaxDegreeOfParallelism = Integer.Parse(Arg(args, "dop", "4"))}
        Parallel.For(0, rows.Count, opts, Sub(i)
                                              Dim r = rows(i)
                                              Try
                                                  Dim prs As New PriceSet With {.Fibre = r.Price}
                                                  Dim dd3 As New TbdyParams With {.SDS = 0.294, .SD1 = 0.091}
                                                  Dim sp As New FrameSpec, tp As New TbdyParams
                                                  Dim prob As New Ex1Problem(sp, tp, dd3, prs, r.Fibre = 1, 1.0, True)
                                                  Dim d As Ex1Design = prob.Decode(r.X)
                                                  Dim ev = Ex1Evaluator.Evaluate(sp, d, tp, dd3, prs)
                                                  Dim fa = ev.Analysis
                                                  Dim m = fa.Gross.Model
                                                  Dim av As Double = 2.0 * Math.PI * BeamShear.StirrupDia * BeamShear.StirrupDia / 4.0
                                                  Dim fyt As Double = 420.0
                                                  Dim kgPerMm2 As Double = 1.0E-6 * Ex1Evaluator.SteelDensity
                                                  Dim rebarP As Double = prs.RebarPerKg(12.0)
                                                  Dim nV As Integer = 1 + 2 * (tols.Length - 1)
                                                  Dim dKg(nV - 1) As Double, trip(nV - 1) As Integer
                                                  Dim kgBase As Double = 0.0
                                                  For Each g In fa.Gross.BeamGroups
                                                      Dim b = d.Beams(g)
                                                      Dim rr = ev.BeamRes(g)
                                                      Dim fctk As Double = 0.0, fftuk As Double = 0.0
                                                      If b.Fibre IsNot Nothing AndAlso b.Fibre.Params IsNot Nothing Then
                                                          fctk = SfrcBeam.FctkMin(b.Fc) : fftuk = SfrcBeam.FFtukShear(b.Fibre.Params)
                                                      End If
                                                      Dim s = BeamShear.DesignGroup(fa, rr, b.Fibre, fctk, fftuk)
                                                      Dim vc As Double
                                                      If b.Fibre Is Nothing OrElse b.Fibre.Params Is Nothing Then
                                                          vc = AciBeam.Vc(rr.B, rr.D, rr.Fc)
                                                      Else
                                                          vc = SfrcBeam.VRdF(rr.B, rr.D, rr.AsBot, rr.Fc, fctk, fftuk, 1.5)
                                                      End If
                                                      Dim avMin As Double = AciBeam.AvMinPerS(rr.B, rr.Fc, fyt)
                                                      Dim vcConf As Double = If(s.ZeroVc, 0.0, vc)
                                                      Dim demConf As Double = Math.Max(s.Ve / BeamShear.Phi - vcConf, 0.0) / (fyt * rr.D)
                                                      Dim demMid As Double = Math.Max(s.Ve / BeamShear.Phi - vc, 0.0) / (fyt * rr.D)
                                                      Dim sLimConf As Double = Math.Min(Math.Min(rr.D / 4.0, 6.0 * BeamShear.LongBarDia), 150.0)
                                                      Dim sLimMid As Double = Math.Min(rr.D / 2.0, 300.0)
                                                      Dim reqConf0 As Double = Math.Max(demConf, avMin), reqMid0 As Double = Math.Max(demMid, avMin)
                                                      If Math.Abs(reqConf0 - s.AvConfPerS) > 1.0E-9 * Math.Max(1.0, s.AvConfPerS) Then Throw New Exception("AvConf mismatch " & g & " " & reqConf0 & " vs " & s.AvConfPerS)
                                                      Dim setLen As Double = (2.0 * (b.B - 2.0 * Ex1Evaluator.StirrupCover) + 2.0 * (b.H - 2.0 * Ex1Evaluator.StirrupCover) + 2.0 * Ex1Evaluator.HookLen * BeamShear.StirrupDia) * 0.001
                                                      Dim kgPerM As Double = Math.PI * BeamShear.StirrupDia ^ 2 / 4.0 * kgPerMm2
                                                      Dim sc(nV - 1) As Double, sm(nV - 1) As Double
                                                      sc(0) = s.SConf : sm(0) = s.SMid
                                                      Dim k As Integer = 1
                                                      For ti As Integer = 1 To tols.Length - 1
                                                          For md As Integer = 0 To 1
                                                              Dim rc As Double, rm As Double
                                                              If md = 0 Then
                                                                  rc = Math.Max(demConf * (1.0 + tols(ti)), avMin) : rm = Math.Max(demMid * (1.0 + tols(ti)), avMin)
                                                              Else
                                                                  rc = reqConf0 * (1.0 + tols(ti)) : rm = reqMid0 * (1.0 + tols(ti))
                                                              End If
                                                              sc(k) = Math.Max(50.0, Math.Min(av / rc, sLimConf))
                                                              sm(k) = Math.Max(50.0, Math.Min(av / rm, sLimMid))
                                                              If av / rc < 50.0 Then trip(k) += 1
                                                              k += 1
                                                          Next
                                                      Next
                                                      For ei As Integer = 0 To m.Elements.Count - 1
                                                          Dim e = m.Elements(ei)
                                                          If e.Group <> g Then Continue For
                                                          Dim cl As Double = (e.Length - e.OffsetI - e.OffsetJ)
                                                          Dim lconf As Double = Math.Min(2.0 * 2.0 * b.H, cl * 1000.0)
                                                          Dim lmid As Double = Math.Max(cl * 1000.0 - lconf, 0.0)
                                                          Dim kg0 As Double = (lconf / sc(0) + lmid / sm(0) + 1.0) * setLen * kgPerM
                                                          kgBase += kg0
                                                          For q As Integer = 1 To nV - 1
                                                              dKg(q) += (lconf / sc(q) + lmid / sm(q) + 1.0) * setLen * kgPerM - kg0
                                                          Next
                                                      Next
                                                  Next
                                                  Dim sb As New System.Text.StringBuilder
                                                  sb.Append(String.Join(",", New String() {r.Idx.ToString(), r.File, r.Method, r.Fibre.ToString(), r.Price.ToString("R", ci), (r.Dup + 1).ToString(), r.CostSrc.ToString("R", ci), ev.Cost.Total.ToString("R", ci), ev.T.ToString("R", ci), kgBase.ToString("R", ci)}))
                                                  For q As Integer = 1 To nV - 1
                                                      sb.Append("," & (dKg(q) * rebarP).ToString("R", ci) & "," & trip(q))
                                                  Next
                                                  res(i) = sb.ToString()
                                              Catch ex As Exception
                                                  res(i) = r.Idx & "," & r.File & ",ERROR,""" & ex.Message.Replace(vbCr, " ").Replace(vbLf, " ") & """"
                                              End Try
                                          End Sub)
        Dim sbo As New System.Text.StringBuilder
        Dim hdr As String = "idx,file,method,fibre,fibreprice,n_dup,cost_src,cost_eval,T_eval,stirKg_base"
        For ti As Integer = 1 To tols.Length - 1
            For Each md In {"DEM", "ALL"}
                hdr &= ",dCost_" & md & "_" & tols(ti).ToString(ci) & ",trip_" & md & "_" & tols(ti).ToString(ci)
            Next
        Next
        sbo.Append(hdr & vbLf)
        For Each l In res : sbo.Append(l & vbLf) : Next
        System.IO.File.WriteAllText(Arg(args, "out", "avs_tol.csv"), sbo.ToString())
        Console.WriteLine("done")
    End Sub
End Module
