Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports ETABSv1

'V3a (3): elle cozulur basit kiris modeli; ETABS PatLLF 0 / 1. Argumanlar: --spans 1|2 --patllf p --wd 20 --wl 15 (kN/m, birim agirlik 0). Mu = "Concrete Beam Flexure Envelope - ACI 318-14" tablosu.
'Hesap: 1 aciklik basit mesnet Mu = (1,2 wd + 1,6 wl) L^2/8; 2 esit aciklik surekli, canli yuk yalniz 1. acikliga: M_B = (w1 + w2) L^2/16, R_A = w1 L/2 - M_B/L, M+ = R_A^2/(2 w1).
Module SimplePart
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    Sub SimpleBeam()
        Dim a = Program.Args
        Dim nSpans As Integer = Integer.Parse(Program.GetA(a, "spans", "1"), ci)
        Dim pl As String = Program.GetA(a, "patllf", "")
        Dim wd As Double = Double.Parse(Program.GetA(a, "wd", "20"), ci), wl As Double = Double.Parse(Program.GetA(a, "wl", "15"), ci)
        Dim L As Double = 6.0
        Dim se = Program.StartEtabs()
        Dim obj = se.Item1, m = se.Item2
        Try
            Program.Chk(m.InitializeNewModel(eUnits.kN_m_C), "InitializeNewModel")
            Program.Chk(m.File.NewBlank(), "NewBlank")
            Program.Chk(m.PropMaterial.SetMaterial("C30", eMatType.Concrete), "SetMaterial")
            Program.Chk(m.PropMaterial.SetMPIsotropic("C30", 27000000.0, 0.2, 0.00001), "SetMPIsotropic")
            Program.Chk(m.PropMaterial.SetWeightAndMass("C30", 1, 0.0), "w0")
            Program.Chk(m.PropMaterial.SetOConcrete_1("C30", 30000.0, False, 1.0, 2, 0, 0.002, 0.003, -0.1), "SetOConcrete_1")
            Program.Chk(m.PropMaterial.SetMaterial("R420", eMatType.Rebar), "SetMaterial rebar")
            Program.Chk(m.PropMaterial.SetORebar_1("R420", 420000.0, 420000.0 * 500.0 / 420.0, 420000.0 * 1.1, 420000.0 * 550.0 / 420.0, 1, 0, 0.01, 0.09, -0.1, False), "SetORebar_1")
            Program.Chk(m.PropFrame.SetRectangle("B1", "C30", 0.45, 0.25), "SetRectangle")
            Program.Chk(m.PropFrame.SetRebarBeam("B1", "R420", "R420", 0.06, 0.06, 0.001, 0.001, 0.001, 0.001), "SetRebarBeam")
            Program.Chk(m.LoadPatterns.Add("D", eLoadPatternType.Dead, 0.0, True), "pat D")
            Program.Chk(m.LoadPatterns.Add("L", eLoadPatternType.Live, 0.0, True), "pat L")
            Dim names As New List(Of String)
            For s As Integer = 0 To nSpans - 1
                Dim nm As String = ""
                Program.Chk(m.FrameObj.AddByCoord(s * L, 0, 3, (s + 1) * L, 0, 3, nm, "B1", "S" & (s + 1), "Global"), "AddByCoord " & s)
                names.Add(nm)
                Program.Chk(m.FrameObj.SetEndLengthOffset(nm, False, 0.0, 0.0, 0.0), "SetEndLengthOffset")
                Program.Chk(m.FrameObj.SetOutputStations(nm, 2, 0.0, 25), "SetOutputStations")
                Program.Chk(m.FrameObj.SetLoadDistributed(nm, "D", 1, 10, 0.0, 1.0, wd, wd, "Global", True, False), "load D")
                Program.Chk(m.FrameObj.SetLoadDistributed(nm, "L", 1, 10, 0.0, 1.0, wl, wl, "Global", True, False), "load L")
            Next
            'mesnetler: x = 0 pimli (UX,UY,UZ,RX); digerleri UY,UZ,RX
            For s As Integer = 0 To nSpans
                Dim pn As String = "", p2 As String = ""
                Dim fn As String = names(Math.Min(s, nSpans - 1))
                m.FrameObj.GetPoints(fn, pn, p2)
                Dim pt As String = If(s < nSpans, pn, p2)
                Dim r() As Boolean = {s = 0, True, True, True, False, False}
                Program.Chk(m.PointObj.SetRestraint(pt, r), "SetRestraint " & s)
            Next
            Program.Chk(m.RespCombo.Add("U1", 0), "combo")
            Program.Chk(m.RespCombo.SetCaseList("U1", eCNameType.LoadCase, "D", 1.2), "U1 D")
            Program.Chk(m.RespCombo.SetCaseList("U1", eCNameType.LoadCase, "L", 1.6), "U1 L")
            Program.Chk(m.File.Save(Path.Combine(Program.WorkDir, "simple.edb")), "Save")
            Program.Chk(m.Analyze.RunAnalysis(), "RunAnalysis")
            Program.Chk(m.DesignConcrete.SetCode("ACI 318-14"), "SetCode")
            Program.Chk(m.DesignConcrete.ACI318_14.SetPreference(5, 1.0), "SDC")
            If pl <> "" Then Program.Chk(m.DesignConcrete.ACI318_14.SetPreference(16, Double.Parse(pl, ci)), "PatLLF")
            Dim pv As Double
            If m.DesignConcrete.ACI318_14.GetPreference(16, pv) = 0 Then Program.P("PREF 16 (PatLLF) okunan = " & pv.ToString(ci))
            Dim n0 As Integer, cn0() As String = Nothing
            m.RespCombo.GetNameList(n0, cn0)
            For Each nm In cn0 : m.DesignConcrete.SetComboStrength(nm, nm = "U1") : Next
            Dim rd As Integer = m.DesignConcrete.StartDesign()
            Program.P("StartDesign ret " & rd)
            Dim n1 As Integer, cn1() As String = Nothing
            m.RespCombo.GetNameList(n1, cn1)
            Program.P("kombinasyon sayisi once " & n0 & " sonra " & n1 & ": " & String.Join(",", cn1))
            Dim fl() As String = Nothing
            Dim rows = Program.DisplayTable(m, "Concrete Beam Flexure Envelope - ACI 318-14", fl)
            If fl IsNot Nothing Then Program.P("BTAB-ALANLAR " & String.Join("|", fl))
            For Each rw In rows : Program.P("BTAB " & String.Join("|", rw)) : Next
            Dim csv As New StringBuilder
            If fl IsNot Nothing Then
                csv.AppendLine(String.Join(";", fl))
                For Each rw In rows : csv.AppendLine(String.Join(";", rw)) : Next
            End If
            File.WriteAllText(Path.Combine(Program.OutDir, "simple_beam_flexure_env.csv"), csv.ToString(), New UTF8Encoding(True))
            Dim hand As Double, allL As Double
            Dim w1 As Double = 1.2 * wd + 1.6 * wl, w2 As Double = 1.2 * wd
            If nSpans = 1 Then
                hand = w1 * L * L / 8.0 : allL = hand
            Else
                Dim mb As Double = (w1 + w2) * L * L / 16.0
                Dim ra As Double = w1 * L / 2.0 - mb / L
                hand = ra * ra / (2.0 * w1)
                allL = 9.0 / 128.0 * w1 * L * L
            End If
            Program.P("ELLE (kN.m) " & nSpans & " aciklik: Mu(+) canli yuk yalniz 1. acikliga (desen, elle 3-moment) = " & hand.ToString("F3", ci) & "; U1 tum-yuklu (PL=0 beklenen) = " & allL.ToString("F3", ci))
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
        End Try
    End Sub
End Module
