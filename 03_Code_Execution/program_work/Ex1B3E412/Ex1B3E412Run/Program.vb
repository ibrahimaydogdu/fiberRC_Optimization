Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports FemCore
Imports FemRcModel
Imports RcCore

'Ex1ShearFixRun: ETABS-free re-evaluation of recorded design vectors with the analysis copy FemRcModelFix (BeamShear ZeroVc per member, PCR-28 draft) or, with --mode legacy, the frozen group-envelope rule.
'Usage: Ex1ShearFixRun --list <all_runs.csv> --mode legacy|member [--jt legacy|etabs] --out <csv> [--only <file-substring>] [--all 1] [--dop N]. Default: rows with T = 0 in the source, unique by (fibre flag, fibre price, x).
'Results are collected in an array and written once by one thread (no parallel file writes). Label: PROGRAM (analysis copy).
Module Program
    Dim ci As CultureInfo = CultureInfo.InvariantCulture
    Function Arg(args() As String, name As String, def As String) As String
        For i As Integer = 0 To args.Length - 2
            If args(i) = "--" & name Then Return args(i + 1)
        Next
        Return def
    End Function

    Function ZeroInfo(s As BeamShearResult) As String
#If FROZEN Then
        Return "na"
#Else
        Return s.NZero & "of" & s.NMembers
#End If
    End Function

    Function JtInfo(ev As Ex1Result) As String
#If FROZEN Then
        Return "na"
#Else
        Return ev.JtMaxRatio.ToString("R", ci)
#End If
    End Function

    Class Row
        Public Idx As Integer, File As String, Dll8 As String, Method As String, Fibre As Integer, Price As Double, TOrig As Double, CostOrig As Double, X As Integer(), Dup As Integer
    End Class

    Sub Main(args() As String)
        Dim mode As String = Arg(args, "mode", "member")
#If Not FROZEN Then
        BeamShear.LegacyGroupZeroVc = (mode = "legacy")
        BeamShear.E412Envelope = (Arg(args, "e412", "0") = "1")      'PCR-28e explanatory variant
        JointShear.LegacyConfinementClass = (Arg(args, "jt", "etabs") = "legacy")   'PCR-29a flag: legacy = frozen joint class rule, etabs = shear-direction class
#End If
        Dim only As String = Arg(args, "only", "")
        Dim all As String = Arg(args, "all", "0")
        Dim lines = System.IO.File.ReadAllLines(Arg(args, "list", "")).Skip(1).Where(Function(s) s.Trim() <> "").ToList()
        Dim rows As New List(Of Row)
        Dim seen As New Dictionary(Of String, Row)
        For Each ln In lines
            Dim f = ln.Split(","c)
            Dim r As New Row With {.File = f(0), .Dll8 = f(1), .Method = f(2), .Fibre = Integer.Parse(f(6)), .Price = Double.Parse(f(7), ci), .CostOrig = Double.Parse(f(9), ci), .TOrig = Double.Parse(f(10), ci)}
            r.X = f(12).Split(" "c).Where(Function(s) s <> "").Select(Function(s) Integer.Parse(s)).ToArray()
            If only <> "" AndAlso Not r.File.Contains(only) Then Continue For
            If all <> "1" AndAlso r.TOrig <> 0.0 Then Continue For
            Dim key As String = r.Fibre & "|" & r.Price.ToString("R", ci) & "|" & String.Join(",", r.X)
            If seen.ContainsKey(key) Then
                seen(key).Dup += 1
                Continue For
            End If
            r.Idx = rows.Count + 1
            seen(key) = r
            rows.Add(r)
        Next
        Console.WriteLine("mode " & mode & ", rows " & rows.Count & ", library " & GetType(Ex1Problem).Assembly.Location)
        Dim res(rows.Count - 1) As String
        Dim det(rows.Count - 1) As String
        Dim sw = Diagnostics.Stopwatch.StartNew()
        Dim done As Integer = 0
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
                                                  Dim viol = String.Join("|", ev.Violations.Where(Function(v) v.Item2 > 0.0).Select(Function(v) v.Item1.Split(" "c)(0) & "=" & v.Item2.ToString("G6", ci)))
                                                  Dim sb As New System.Text.StringBuilder
                                                  Dim sd As New System.Text.StringBuilder
                                                  For Each g In fa.Gross.BeamGroups
                                                      Dim b = d.Beams(g)
                                                      Dim fctk As Double = 0.0, fftuk As Double = 0.0
                                                      If b.Fibre IsNot Nothing AndAlso b.Fibre.Params IsNot Nothing Then
                                                          fctk = SfrcBeam.FctkMin(b.Fc) : fftuk = SfrcBeam.FFtukShear(b.Fibre.Params)
                                                      End If
                                                      Dim s = BeamShear.DesignGroup(fa, ev.BeamRes(g), b.Fibre, fctk, fftuk)
                                                      sd.Append(r.Idx & "," & r.File & "," & g & "," & s.AvConfPerS.ToString("R", ci) & "," & s.SConf.ToString("R", ci) & "," & s.G_Crush.ToString("R", ci) & "," & s.AvGrp411.ToString("R", ci) & "," & s.AvGrp412.ToString("R", ci) & "," & s.AvMem411.ToString("R", ci) & "," & s.AvMem412.ToString("R", ci) & "," & If(s.GrpZero411, 1, 0) & "," & If(s.GrpZero412, 1, 0) & "," & s.NZero411 & "," & s.NZero412 & "," & s.NMembers & "," & (s.Ve / 1000.0).ToString("R", ci) & "," & (s.Ve412 / 1000.0).ToString("R", ci) & "," & (b.B).ToString("R", ci) & "," & (s.MemberDetail) & vbLf)
                                                      sb.Append(";" & g & ":Av" & s.AvConfPerS.ToString("F4", ci) & "/s" & s.SConf.ToString("F0", ci) & "/z" & ZeroInfo(s) & "/Ve" & (s.Ve / 1000.0).ToString("F1", ci) & "/crush" & s.G_Crush.ToString("F3", ci))
                                                  Next
                                                  det(i) = sd.ToString()
                                                  res(i) = String.Join(",", New String() {r.Idx.ToString(), r.File, r.Dll8, r.Method, r.Fibre.ToString(), r.Price.ToString("R", ci), (r.Dup + 1).ToString(), r.TOrig.ToString("R", ci), r.CostOrig.ToString("R", ci), ev.Cost.Total.ToString("R", ci), ev.T.ToString("R", ci), JtInfo(ev), """" & viol & """", """" & sb.ToString().TrimStart(";"c) & """"})
                                              Catch ex As Exception
                                                  res(i) = r.Idx & "," & r.File & ",ERROR,""" & ex.Message.Replace(vbCr, " ").Replace(vbLf, " ") & """"
                                              End Try
                                              Dim n As Integer = Threading.Interlocked.Increment(done)
                                              If n Mod 50 = 0 Then Console.WriteLine("[" & n & "/" & rows.Count & "] " & (sw.ElapsedMilliseconds / 60000.0).ToString("F1", ci) & " min")
                                          End Sub)
        Dim outPath As String = Arg(args, "out", "out.csv")
        System.IO.File.WriteAllText(outPath, "idx,file,dll8,method,fibre,fibreprice,n_dup_vectors,T_src,cost_src,cost_eval,T_eval,jt_max_ratio,violated_constraints,beam_groups_AvConf_Sconf_zeroVc_Ve_crush" & vbLf & String.Join(vbLf, res) & vbLf)
        Dim detPath As String = Arg(args, "detail", "")
        If detPath <> "" Then System.IO.File.WriteAllText(detPath, "idx,file,group,AvConf_selected,SConf,G_Crush,AvGrp411,AvGrp412,AvMem411,AvMem412,GrpZero411,GrpZero412,NZero411,NZero412,NMembers,Ve411_kN,Ve412_kN,b,member_detail(name:ve411/z411/av411/ve412/z412/av412)" & vbLf & String.Join("", det.Where(Function(x) x IsNot Nothing)))
        Console.WriteLine("rows written " & res.Length & ", non-empty " & res.Count(Function(s) s <> Nothing) & " in " & (sw.ElapsedMilliseconds / 60000.0).ToString("F1", ci) & " min")
    End Sub
End Module
