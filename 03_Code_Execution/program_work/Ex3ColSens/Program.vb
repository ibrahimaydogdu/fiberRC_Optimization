Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports FemCore
Imports FemRcModel
Imports RcCore

'V3a (4): kolon kapasite duyarliligi, FEM-only. Girdi: colcap.csv (V2f; ETABS (P, MMajor, MMinor, ratio) + b, h, fc, nbars, bardia). Her satir icin programin ColCurve/DcrWithEffects (d = 1) D/C'si:
'  (i) donati agirlik merkezi mesafesi (d') 45/50/55/60 (program)/65/70 mm; (ii) farkli donati duzeni N = 4 (program), 6, 8, 12 (ColumnDesign.MakeSection; ETABS'e KARSILASTIRMA DEGIL, yalniz program duyarliligi).
'Ayrica uc capa noktasi (program): Po (22.4.2.2), phi Pn,max, saf egilme phi Mn (P = 0), dengeli nokta (epsT = fy/Es). Cikti: colsens.csv, anchors.csv. Hicbiri makale bulgusu degildir.
Module Program
    Function Build(b As Double, h As Double, fc As Double, n As Integer, dia As Double, cover As Double, transposed As Boolean) As ColumnSection
        Dim s As ColumnSection = ColumnDesign.MakeSection(If(transposed, h, b), If(transposed, b, h), fc, n, dia, False, transposed)
        Dim Hb As Double = s.H
        Dim k As Integer
        Dim ys(s.LayerY.Length - 1) As Double
        For k = 0 To s.LayerY.Length - 1
            ys(k) = cover + (Hb - 2.0 * cover) * k / (s.LayerY.Length - 1)
        Next
        s.LayerY = ys
        Return s
    End Function

    Function Dcr(b As Double, h As Double, fc As Double, n As Integer, dia As Double, cover As Double, pu As Double, m3 As Double, m2 As Double) As Double
        Dim cvx As New ColumnDesign.ColCurve(Build(b, h, fc, n, dia, cover, False))
        Dim cvy As New ColumnDesign.ColCurve(Build(b, h, fc, n, dia, cover, True))
        Return ColumnDesign.DcrWithEffects(cvx, cvy, pu, m3, m2, 1.0, 1.0)
    End Function

    Function Main(args As String()) As Integer
        Dim ci = CultureInfo.InvariantCulture
        Dim outDir As String = args(0)
        Directory.CreateDirectory(outDir)
        Dim lines = File.ReadAllLines(args(1)).Skip(1).Where(Function(l) l.Trim().Length > 0).ToList()
        Dim sb As New StringBuilder
        sb.AppendLine("design;label;P_kN;MMajor_kNm;MMinor_kNm;etabs_ratio;variant;nbars;cover_mm;prog_dcr;prog_over_etabs")
        Dim anch As New StringBuilder
        anch.AppendLine("design;group;b;h;fc;nbars;cover_mm;direction;Po_kN;PhiPnMax_kN;PnMax_kN;PhiMn_P0_kNm;Balanced_PhiPn_kN;Balanced_PhiMn_kNm;Balanced_c_mm;Ast_mm2")
        Dim seenA As New HashSet(Of String)
        For Each ln In lines
            Dim t = ln.Split(";"c)
            Dim b As Double = Double.Parse(t(11), ci), h As Double = Double.Parse(t(12), ci), fc As Double = Double.Parse(t(13), ci)
            Dim n As Integer = Integer.Parse(t(9), ci), dia As Double = Double.Parse(t(10), ci)
            Dim pu As Double = Double.Parse(t(3), ci) * 1000.0
            Dim m3 As Double = Math.Abs(Double.Parse(t(4), ci)) * 1.0E6, m2 As Double = Math.Abs(Double.Parse(t(5), ci)) * 1.0E6
            Dim er As Double = Double.Parse(t(6), ci)
            For Each cv In {45.0, 50.0, 55.0, 60.0, 65.0, 70.0}
                Dim d As Double = Dcr(b, h, fc, n, dia, cv, pu, m3, m2)
                sb.AppendLine(t(0) & ";" & t(1) & ";" & t(3) & ";" & t(4) & ";" & t(5) & ";" & t(6) & ";cover;" & n & ";" & cv.ToString(ci) & ";" & d.ToString("R", ci) & ";" & (d / er).ToString("R", ci))
            Next
            Dim du3 As Double = Dcr(b, h, fc, n, dia, 60.0, pu, m3, 0.0)
            Dim du2 As Double = Dcr(b, h, fc, n, dia, 60.0, pu, 0.0, m2)
            sb.AppendLine(t(0) & ";" & t(1) & ";" & t(3) & ";" & t(4) & ";" & t(5) & ";" & t(6) & ";uniax_major_only;" & n & ";60;" & du3.ToString("R", ci) & ";" & (du3 / er).ToString("R", ci))
            sb.AppendLine(t(0) & ";" & t(1) & ";" & t(3) & ";" & t(4) & ";" & t(5) & ";" & t(6) & ";uniax_minor_only;" & n & ";60;" & du2.ToString("R", ci) & ";" & (du2 / er).ToString("R", ci))
            Dim du3n8 As Double = Dcr(b, h, fc, 8, dia, 60.0, pu, m3, 0.0)
            Dim du2n8 As Double = Dcr(b, h, fc, 8, dia, 60.0, pu, 0.0, m2)
            sb.AppendLine(t(0) & ";" & t(1) & ";" & t(3) & ";" & t(4) & ";" & t(5) & ";" & t(6) & ";uniax_major_only_N8;8;60;" & du3n8.ToString("R", ci) & ";" & (du3n8 / er).ToString("R", ci))
            sb.AppendLine(t(0) & ";" & t(1) & ";" & t(3) & ";" & t(4) & ";" & t(5) & ";" & t(6) & ";uniax_minor_only_N8;8;60;" & du2n8.ToString("R", ci) & ";" & (du2n8 / er).ToString("R", ci))
            For Each nn In {4, 6, 8, 12}
                Dim d As Double = Dcr(b, h, fc, nn, dia, 60.0, pu, m3, m2)
                sb.AppendLine(t(0) & ";" & t(1) & ";" & t(3) & ";" & t(4) & ";" & t(5) & ";" & t(6) & ";layout;" & nn & ";60;" & d.ToString("R", ci) & ";" & (d / er).ToString("R", ci))
            Next
            Dim key As String = t(0) & "|" & t(2)
            If seenA.Add(key) Then
                For Each tr In {False, True}
                    Dim s As ColumnSection = Build(b, h, fc, n, dia, 60.0, tr)
                    Dim cv As New ColumnDesign.ColCurve(s)
                    Dim po As Double = AciColumn.Po(s), pnm As Double = AciColumn.PnMax(s), dpn As Double = AciColumn.DesignPnMax(s)
                    Dim pb = AciColumn.PureBending(s)
                    Dim cb As Double = AciColumn.CForEpsT(s, s.Fy / Aci.Es)
                    Dim bp = AciColumn.AtC(s, cb)
                    anch.AppendLine(t(0) & ";" & t(2) & ";" & b & ";" & h & ";" & fc & ";" & n & ";60;" & If(tr, "M2 (minor)", "M3 (major)") & ";" & (po / 1000.0).ToString("F3", ci) & ";" & (dpn / 1000.0).ToString("F3", ci) & ";" & (pnm / 1000.0).ToString("F3", ci) & ";" & (Math.Abs(pb.PhiMn) / 1.0E6).ToString("F3", ci) & ";" & (bp.PhiPn / 1000.0).ToString("F3", ci) & ";" & (Math.Abs(bp.PhiMn) / 1.0E6).ToString("F3", ci) & ";" & cb.ToString("F2", ci) & ";" & s.Ast.ToString("F1", ci))
                Next
            End If
        Next
        File.WriteAllText(Path.Combine(outDir, "colsens.csv"), sb.ToString())
        File.WriteAllText(Path.Combine(outDir, "anchors.csv"), anch.ToString())
        Console.WriteLine("ok")
        Return 0
    End Function
End Module
