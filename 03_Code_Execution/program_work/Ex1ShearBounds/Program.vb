Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Threading.Tasks
Imports FemCore
Imports FemRcModel
Imports RcCore

'Ex1ShearBounds: ETABS-free offline bound tests (PCR-28/29a follow-up) on the recorded designs. Uses the analysis copy DLL FemRcModelFix (default = member rule, 29a) read-only; the copy is not modified.
'Per beam group and per variant: required Av/s (confinement and middle zone) / provided Av/s (av / chosen spacing of the baseline design). Utilisation u > 1 would be a new shear violation.
'Variants: BASE (member ZeroVc, gravity (1+ez)G+Q+0.2S); VC0 (Vc = 0 in every beam of the group, confinement AND middle zone; the middle-zone part is an extreme outside ACI 18.6.5.2 scope); GRAV (gravity 1.2G+1.0Q+0.2S, member ZeroVc);
'SC (BASE requirement / 0.889, ETABS-scale hypothesis); ALL (Vc = 0 in the confinement zone of every beam, middle zone keeps Vc, gravity 1.2/1.0/0.2, requirement / 0.889). Crush check (ACI 22.5.1.2 form, confinement-zone Vc) reported alongside.
Module Program
    Dim ci As CultureInfo = CultureInfo.InvariantCulture
    Const Scale As Double = 0.889
    Function Arg(args() As String, name As String, def As String) As String
        For i As Integer = 0 To args.Length - 2
            If args(i) = "--" & name Then Return args(i + 1)
        Next
        Return def
    End Function

    Function VdyG(fa As FrameAnalysis, ei As Integer, fG As Double) As Double
        Dim m = fa.Gross.Model
        Dim w As Double = 0.0
        For Each t In {Tuple.Create(m.PatternIndex("G"), fG), Tuple.Create(m.PatternIndex("Q"), 1.0), Tuple.Create(m.PatternIndex("S"), 0.2)}
            Dim f = fa.Rg.FaceForce(t.Item1)(ei)
            w += t.Item2 * (f(1) + f(7))
        Next
        Return Math.Abs(w) / 2.0 * 1000.0
    End Function

    Class Row
        Public Idx As Integer, File As String, Method As String, Fibre As Integer, Price As Double, X As Integer(), Dup As Integer
    End Class

    Sub Main(args() As String)
        Dim lines = System.IO.File.ReadAllLines(Arg(args, "list", "")).Skip(1).Where(Function(s) s.Trim() <> "").ToList()
        Dim rows As New List(Of Row)
        Dim seen As New Dictionary(Of String, Row)
        For Each ln In lines
            Dim f = ln.Split(","c)
            Dim r As New Row With {.File = f(0), .Method = f(2), .Fibre = Integer.Parse(f(6)), .Price = Double.Parse(f(7), ci)}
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
        Dim res(rows.Count - 1) As List(Of String)
        Dim opts As New ParallelOptions With {.MaxDegreeOfParallelism = Integer.Parse(Arg(args, "dop", "4"))}
        Dim names() As String = {"BASE", "VC0", "GRAV", "SC", "ALL"}
        Parallel.For(0, rows.Count, opts, Sub(i)
                                              Dim r = rows(i)
                                              Dim outL As New List(Of String)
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
                                                      Dim provConf As Double = av / s.SConf, provMid As Double = av / s.SMid
                                                      Dim denomCr As Double = 0.66 * Math.Sqrt(rr.Fc) * rr.B * rr.D
                                                      Dim wc(4) As Double, wm(4) As Double, wk(4) As Double
                                                      For k As Integer = 0 To 4 : wc(k) = 0.0 : wm(k) = 0.0 : wk(k) = Double.NegativeInfinity : Next
                                                      For ei As Integer = 0 To m.Elements.Count - 1
                                                          Dim e = m.Elements(ei)
                                                          If e.Group <> g Then Continue For
                                                          Dim ln As Double = (e.Length - e.OffsetI - e.OffsetJ) * 1000.0
                                                          Dim vs As Double = (s.MrTop + s.MrBot) / ln
                                                          Dim vdyB As Double = BeamShear.VdySimple(fa, ei)
                                                          Dim vdyG12 As Double = VdyG(fa, ei, 1.2)
                                                          For k As Integer = 0 To 4
                                                              Dim vdy As Double = If(k = 2 OrElse k = 4, vdyG12, vdyB)
                                                              Dim ve As Double = vdy + vs
                                                              Dim zero As Boolean = vs >= 0.5 * ve
                                                              Dim vcC As Double = If(k = 1 OrElse k = 4 OrElse zero, 0.0, vc)
                                                              Dim vcM As Double = If(k = 1, 0.0, vc)
                                                              Dim sc As Double = If(k = 3 OrElse k = 4, 1.0 / Scale, 1.0)
                                                              Dim rc As Double = Math.Max(Math.Max(ve / BeamShear.Phi - vcC, 0.0) / (fyt * rr.D), avMin) * sc
                                                              Dim rm As Double = Math.Max(Math.Max(ve / BeamShear.Phi - vcM, 0.0) / (fyt * rr.D), avMin) * sc
                                                              Dim ck As Double = (ve / BeamShear.Phi - vcC) / denomCr - 1.0
                                                              If rc > wc(k) Then wc(k) = rc
                                                              If rm > wm(k) Then wm(k) = rm
                                                              If ck > wk(k) Then wk(k) = ck
                                                          Next
                                                      Next
                                                      For k As Integer = 0 To 4
                                                          outL.Add(String.Join(",", New String() {r.Idx.ToString(), r.File, r.Method, r.Fibre.ToString(), r.Price.ToString("R", ci), (r.Dup + 1).ToString(), g, names(k),
                                                              rr.B.ToString("R", ci), rr.D.ToString("R", ci), rr.Fc.ToString("R", ci), s.SConf.ToString("R", ci), s.SMid.ToString("R", ci),
                                                              wc(k).ToString("R", ci), (wc(k) / provConf).ToString("R", ci), wm(k).ToString("R", ci), (wm(k) / provMid).ToString("R", ci), wk(k).ToString("R", ci), ev.T.ToString("R", ci)}))
                                                      Next
                                                  Next
                                              Catch ex As Exception
                                                  outL.Add(r.Idx & "," & r.File & ",ERROR,""" & ex.Message.Replace(vbCr, " ").Replace(vbLf, " ") & """")
                                              End Try
                                              res(i) = outL
                                          End Sub)
        Dim sb As New System.Text.StringBuilder
        sb.Append("idx,file,method,fibre,fibreprice,n_dup,group,variant,b_mm,d_mm,fc_MPa,SConf_mm,SMid_mm,AvConfReq_mm2_per_mm,uConf,AvMidReq_mm2_per_mm,uMid,crush_g,T_base" & vbLf)
        For Each l In res
            For Each s In l : sb.Append(s & vbLf) : Next
        Next
        System.IO.File.WriteAllText(Arg(args, "out", "bounds_groups.csv"), sb.ToString())
        Console.WriteLine("done")
    End Sub
End Module
