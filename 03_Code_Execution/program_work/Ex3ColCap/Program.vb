Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports FemCore
Imports FemRcModel
Imports RcCore
Imports Ex2Model
Imports Ex3Model

'V2f: ETABS PMM Envelope (P, MMajor, MMinor; delta-ns ve e_min ETABS tarafindan dahil) degerlerini programin kolon kapasite fonksiyonuna (DcrWithEffects, d=1) verir: talep/kapasite ayristirmasi. FEM-only. Eski: kolon D/C, non-sway delta-ns muafiyetli (programin kendisi) ve muafiyetsiz (ETABS CFD-ACI-318-14 s.3-13: delta_ns her kolonda uygulanir) varyantlari. FEM-only. ProgColDcr = Dc2.vb kopyasi + noEx bayragi.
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
    'Girdi csv: design;label;P_kN;MMajor_kNm;MMinor_kNm;etabs_ratio;group   (design: mid veya x-dizgesi; group: C1..C3)
    Sub Run(outDir As String, csvPath As String)
        Dim ci = CultureInfo.InvariantCulture
        Dim lines = File.ReadAllLines(csvPath).Skip(1).Where(Function(l) l.Trim().Length > 0).ToList()
        Dim sb As New StringBuilder
        sb.AppendLine("design;label;group;P_kN;MMajor_kNm;MMinor_kNm;etabs_ratio;prog_dcr_with_etabs_PM;ratio_prog_over_etabs;nbars;bardia;b;h;fc")
        Dim cache As New Dictionary(Of String, Tuple(Of Ex3Design, Ex3Result, Dictionary(Of String, ColumnDesign.ColCurve), Dictionary(Of String, ColumnDesign.ColCurve)))
        For Each ln In lines
            Dim t = ln.Split(";"c)
            Dim dn = t(0)
            If Not cache.ContainsKey(dn) Then
                Dim x = DesignX(dn)
                Dim spec As New FrameSpec3D
                Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
                Dim dz As Ex3Design = prob.Decode(x)
                Dim r As Ex3Result = Ex3Evaluator.Evaluate(spec, dz, New RcCore.PriceSet(), ShearModels.ByName("delta", False), prob.Opts)
                Dim cvx As New Dictionary(Of String, ColumnDesign.ColCurve), cvy As New Dictionary(Of String, ColumnDesign.ColCurve)
                For Each g In r.Analysis.GrossFrame.ColumnGroups
                    Dim cd = dz.Columns(g), cres = r.ColRes(g)
                    cvx(g) = New ColumnDesign.ColCurve(ColumnDesign.MakeSection(cd.B, cd.H, cd.Fc, cres.NBars, cd.BarDia))
                    cvy(g) = New ColumnDesign.ColCurve(ColumnDesign.MakeSection(cd.H, cd.B, cd.Fc, cres.NBars, cd.BarDia, False, True))
                Next
                cache(dn) = Tuple.Create(dz, r, cvx, cvy)
            End If
            Dim c = cache(dn)
            Dim grp = t(6)
            Dim pu As Double = Double.Parse(t(2), ci) * 1000.0
            Dim m3 As Double = Math.Abs(Double.Parse(t(3), ci)) * 1.0E6
            Dim m2 As Double = Math.Abs(Double.Parse(t(4), ci)) * 1.0E6
            Dim er As Double = Double.Parse(t(5), ci)
            Dim dcr As Double = ColumnDesign.DcrWithEffects(c.Item3(grp), c.Item4(grp), pu, m3, m2, 1.0, 1.0)
            Dim cd2 = c.Item1.Columns(grp)
            sb.AppendLine(dn & ";" & t(1) & ";" & grp & ";" & t(2) & ";" & t(3) & ";" & t(4) & ";" & t(5) & ";" & dcr.ToString("R", ci) & ";" & (dcr / er).ToString("R", ci) & ";" & c.Item2.ColRes(grp).NBars & ";" & cd2.BarDia & ";" & cd2.B & ";" & cd2.H & ";" & cd2.Fc)
        Next
        File.WriteAllText(Path.Combine(outDir, "colcap.csv"), sb.ToString())
    End Sub

    Function Main(args As String()) As Integer
        Directory.CreateDirectory(args(0))
        Run(args(0), args(1))
        Return 0
    End Function
End Module
