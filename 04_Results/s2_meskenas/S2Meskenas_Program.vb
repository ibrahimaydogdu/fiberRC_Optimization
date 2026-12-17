Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports RcCore

'S2Meskenas: calls the REAL frozen RcCore.SfrcBeam.Flexure (no source change). Reads s2_inputs.csv (sealed), writes per-beam Mmodel for 4 variants and
'the no-fibre reference (fR = 0). Usage: S2Meskenas <inputs.csv> <out.csv> [frscale]. Units: mm, MPa; Mn N.mm -> kN.m. gamma = phi = 1.
Module Program
    Dim ci As CultureInfo = CultureInfo.InvariantCulture
    Sub Main(args() As String)
        Dim lines = File.ReadAllLines(args(0))
        Dim frs As Double = If(args.Length > 2, Double.Parse(args(2), ci), 1.0)
        Dim outL As New List(Of String)
        outL.Add("beam,type,pair,variant,lcs_mm,fibre,Mexp_kNm,Mmodel_kNm,c_mm,EpsT,FibreLimited")
        For i As Integer = 1 To lines.Length - 1
            If lines(i).Trim() = "" Then Continue For
            Dim f = lines(i).Split(","c)
            Dim b = Double.Parse(f(2), ci), h = Double.Parse(f(3), ci), d = Double.Parse(f(4), ci), a = Double.Parse(f(5), ci)
            Dim fc = Double.Parse(f(6), ci), fy = Double.Parse(f(7), ci)
            Dim fr1 = Double.Parse(f(8), ci), fr3 = Double.Parse(f(9), ci), mexp = Double.Parse(f(10), ci)
            For Each v In New String() {"A", "lcs100", "lcs200", "RP"}
                For Each fibre In New Boolean() {True, False}
                    If Not fibre AndAlso f(1) = "PC" Then Continue For       'PC beams: fR = 0 already; "fibre" row = the model itself
                    Dim p As New SfrcParams With {.GammaF = 1.0}
                    p.FR1 = If(fibre, fr1 * frs, 0.0) : p.FR3 = If(fibre, fr3 * frs, 0.0)
                    Dim lcs As Double = 0.7 * h
                    If v = "lcs100" Then lcs = 100.0
                    If v = "lcs200" Then lcs = 200.0
                    If v = "RP" Then p.Linear = False
                    Dim r As FlexureResult = SfrcBeam.Flexure(b, h, d, a, fc, fy, p, lcs)
                    outL.Add(String.Join(",", f(0), f(1), f(11), v, lcs.ToString("R", ci), If(fibre, "1", "0"), mexp.ToString("R", ci), (r.Mn / 1.0E6).ToString("R", ci), r.C.ToString("R", ci), r.EpsT.ToString("R", ci), r.FibreLimited.ToString()))
                Next
            Next
        Next
        File.WriteAllLines(args(1), outL)
        Console.WriteLine("rows " & (outL.Count - 1))
    End Sub
End Module

