Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports RcCore
Imports FemCore
Imports FemRcModel
Imports Ex2Model
Imports Ex3Model

'Kullanim: Ex3FaceCheck.exe <v2c_diag dizini>. bdiag_mid* altindaki tab_<combo>_Concrete_Beam_Flexure_Envelope CSV'lerinden ETABS tasarim momentini (kN.m) okur;
'ayni Mu'yu programin BeamDesignGravity.RequiredFace(mu, 0, b, h, d = h - 60, fc, Nothing, True) fonksiyonuna verir; ETABS As (tablo, m2) ile karsilastirir.
'Kesit: mid tasarimi BG1 300x400, BG2 300x350, fc 30.
Module Program
    Function Main(args As String()) As Integer
        If args.Length > 1 AndAlso args(1) = "tors" Then Return Tors(args(0))
        Dim ci = CultureInfo.InvariantCulture
        Dim root As String = args(0)
        Dim sb As New StringBuilder
        sb.AppendLine("run;combo;element;section;location;face;Mu_etabs_kNm;As_etabs_mm2;As_prog_RequiredFace_mm2;ratio_prog_over_etabs;AsMin_prog_mm2")
        Dim dims As New Dictionary(Of String, Double()) From {{"BG1", {300.0, 400.0}}, {"BG2", {300.0, 350.0}}}
        For Each dd In Directory.GetDirectories(root, "bdiag_mid*")
            Dim run As String = Path.GetFileName(dd)
            For Each f In Directory.GetFiles(dd, "tab_*Flexure_Envelope*.csv")
                Dim cmb As String = Path.GetFileName(f).Split("_"c)(1)
                Dim lines = File.ReadAllLines(f)
                For Each ln In lines.Skip(1)
                    Dim p = ln.Split(";"c)
                    If p.Length < 11 Then Continue For
                    Dim sect As String = p(3)
                    If Not dims.ContainsKey(sect) Then Continue For
                    Dim b As Double = dims(sect)(0), h As Double = dims(sect)(1), d As Double = h - 60.0
                    For face As Integer = 0 To 1
                        Dim mu As Double = Double.Parse(If(face = 0, p(6), p(9)), ci)
                        Dim asE As Double = Double.Parse(If(face = 0, p(7), p(10)), ci) * 1.0E6
                        Dim muN As Double = Math.Abs(mu) * 1.0E6
                        Dim req As Double = If(muN <= 0.0, 0.0, BeamDesignGravity.RequiredFace(muN, 0.0, b, h, d, 30.0, Nothing, True))
                        Dim asMin As Double = AciBeam.MinAs(b, d, 30.0, BeamDesignGravity.Fy)
                        sb.AppendLine(run & ";" & cmb & ";" & p(2) & ";" & sect & ";" & p(4) & ";" & If(face = 0, "ust", "alt") & ";" & mu.ToString("F4", ci) & ";" & asE.ToString("F2", ci) & ";" & req.ToString("F2", ci) & ";" & If(asE > 1.0, (req / asE).ToString("F4", ci), "") & ";" & asMin.ToString("F2", ci))
                    Next
                Next
            Next
        Next
        File.WriteAllText(Path.Combine(root, "face_check.csv"), sb.ToString(), New UTF8Encoding(True))
        Console.WriteLine("face_check.csv yazildi")
        Return 0
    End Function

    'Kiris burulma momenti T (kN.m; FEM istasyon indeksi 3) zarfi; ACI 318-14 22.7.4.1 esik ve uyumluluk siniri (22.7.3.3) ile karsilastirma.
    Function Tors(root As String) As Integer
        Dim ci = CultureInfo.InvariantCulture
        Dim sb As New StringBuilder
        sb.AppendLine("design;session;element;group;b_mm;h_mm;Tmax_kNm;phi_Tth_kNm;phi_Tcr_kNm;above_threshold;above_compat_cap")
        For Each dn In New String() {"mid", "big", "min", "ort"}
            Dim x As Integer() = DX(dn)
            Dim spec As New FrameSpec3D
            Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
            Dim dz As Ex3Design = prob.Decode(x)
            Dim a As Analysis3D = Analysis3D.Analyze(spec, Ex3Evaluator.Defs(dz), False, 0)
            Dim m = a.GrossFrame.Model
            For ei As Integer = 0 To m.Elements.Count - 1
                If a.GrossFrame.IsColumn(ei) Then Continue For
                Dim g = m.Elements(ei).Group
                Dim bd = dz.Beams(g)
                Dim tmax As Double = 0.0
                For cx As Integer = 0 To a.Combos.Count - 1
                    If Not a.Combos(cx).Gross Then Continue For
                    For Each st In a.Station(cx)(ei) : tmax = Math.Max(tmax, Math.Abs(st(3))) : Next
                Next
                Dim acp As Double = bd.B * bd.H, pcp As Double = 2.0 * (bd.B + bd.H)
                Dim tth As Double = 0.75 * 0.083 * Math.Sqrt(bd.Fc) * acp * acp / pcp / 1.0E6
                Dim tcr As Double = 0.75 * 0.33 * Math.Sqrt(bd.Fc) * acp * acp / pcp / 1.0E6
                sb.AppendLine(dn & ";G;" & m.Elements(ei).Name & ";" & g & ";" & bd.B & ";" & bd.H & ";" & tmax.ToString("F3", ci) & ";" & tth.ToString("F3", ci) & ";" & tcr.ToString("F3", ci) & ";" & (tmax > tth) & ";" & (tmax > tcr))
            Next
        Next
        File.WriteAllText(Path.Combine(root, "torsion_envelope.csv"), sb.ToString(), New UTF8Encoding(True))
        Console.WriteLine("torsion_envelope.csv yazildi")
        Return 0
    End Function
    Function DX(name As String) As Integer()
        Select Case name
            Case "mid" : Return {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1}
            Case "big" : Return {6, 4, 5, 4, 3, 3, 3, 3, 3, 3, 0, 1}
            Case "min" : Return {0, 2, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0}
            Case Else : Return {3, 1, 2, 3, 0, 2, 1, 3, 2, 0, 1, 2}
        End Select
    End Function
End Module
