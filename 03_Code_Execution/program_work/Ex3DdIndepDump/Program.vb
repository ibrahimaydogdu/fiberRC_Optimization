Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports FemRcModel
Imports Ex2Model
Imports Ex3Model

'V3a (2) dd bagimsizlik kontrolu: YALNIZ ham desen kuvvetlerini disari yazar (aile/zarf kodu YOK). Python (tools/v3a_dd_indep.py) aileyi ve zarfi ayri kodla uretir.
'Cikti satirlari: kind;floor;panel;element;group;station;M3;V2;T  (kind D: 1,2 x SUM(SW,G1..); kind C: 1,6 x Lval(kat) x QP(panel,kat) istasyon kuvveti); ayrica meta satiri.
'Kullanim: Ex3DdIndepDump.exe <cikti dizini> <tasarim x: "a,b,..." veya mid|big|min|ort>. T3 DLL (varsayilan bayraklar kapali).
Module Program
    Function DesignX(name As String) As Integer()
        Select Case name
            Case "mid" : Return {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1}
            Case "big" : Return {6, 4, 5, 4, 3, 3, 3, 3, 3, 3, 0, 1}
            Case "min" : Return {0, 2, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0}
            Case "ort" : Return {3, 1, 2, 3, 0, 2, 1, 3, 2, 0, 1, 2}
        End Select
        Return name.Split(","c).Select(Function(s) Integer.Parse(s)).ToArray()
    End Function
    Function Main(args As String()) As Integer
        Dim ci = CultureInfo.InvariantCulture
        Directory.CreateDirectory(args(0))
        For Each dn In args.Skip(1)
            Dim x = DesignX(dn)
            Dim spec As New FrameSpec3D
            Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
            Dim r As Ex3Result = prob.Evaluate(x)
            Dim a = r.Analysis, fm = a.GrossFrame
            Dim sb As New StringBuilder
            sb.AppendLine("meta;nx=" & spec.NxBays & ";ny=" & spec.NyBays & ";nstory=" & spec.NStory & ";npanels=" & fm.NPanels & ";combos=" & a.Combos.Count)
            For ei As Integer = 0 To fm.Model.Elements.Count - 1
                If fm.IsColumn(ei) Then Continue For
                Dim ns As Integer = a.StationX(ei).Length
                Dim grp As String = fm.Model.Elements(ei).Group
                For j As Integer = 0 To ns - 1
                    Dim dm(5) As Double
                    For Each d In RcCombos3D.DNames(spec)
                        Dim st = a.PatStations(True, d, ei)(j)
                        For q As Integer = 0 To 5 : dm(q) += 1.2 * st(q) : Next
                    Next
                    sb.AppendLine("D;0;0;" & ei & ";" & grp & ";" & j & ";" & dm(5).ToString("R", ci) & ";" & dm(1).ToString("R", ci) & ";" & dm(3).ToString("R", ci))
                    For f As Integer = 1 To spec.NStory
                        For pn As Integer = 0 To fm.NPanels - 1
                            Dim st = a.PatStations(True, fm.QPName(pn, f), ei)(j)
                            Dim k As Double = 1.6 * fm.Lval(f)
                            sb.AppendLine("C;" & f & ";" & pn & ";" & ei & ";" & grp & ";" & j & ";" & (k * st(5)).ToString("R", ci) & ";" & (k * st(1)).ToString("R", ci) & ";" & (k * st(3)).ToString("R", ci))
                        Next
                    Next
                Next
            Next
            File.WriteAllText(Path.Combine(args(0), "patforces_" & dn.Replace(",", "_") & ".csv"), sb.ToString())
            Console.WriteLine("ok " & dn)
        Next
        Return 0
    End Function
End Module
