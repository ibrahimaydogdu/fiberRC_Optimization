Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports ETABSv1
Imports FemCore
Imports FemRcModel
Imports RcCore
Imports Ex2Model
Imports Ex3Model

'V2c B1/B1b tanisi (2026-11-23; ic Critic + dis hakem V2b turu). ETABS tasarim momenti/istasyonu okuma; secilmis kombinasyon icin istasyon bazli ETABS tablo + GetSummaryResultsBeam_2 dokumu.
'Kurulum DcSession (V2b) ile ayni (ayni model, malzeme, donati atamasi, kombinasyon adlandirmasi G01.., kiris cerceve tipi overwrite). Yalniz okuma cikisi farkli.
'Kullanim: --mode bdiag --design mid --combos G01,G02 --out <dizin> [--patllf 0.75] [--sdc 1]
Module DdPart
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    Const CoverCentroid As Double = 60.0
    Sub P(s As String)
        Program.P(s)
    End Sub
    Sub Chk(ret As Integer, what As String)
        Program.Chk(ret, what)
    End Sub

    Sub BDiag(prob As Ex3Problem, spec As FrameSpec3D, dz As Ex3Design, dname As String, args As String())
        Dim want As String() = Program.GetA(args, "combos", "G01").Split(","c)
        Dim sdc As Integer = Integer.Parse(Program.GetA(args, "sdc", "1"))
        Dim outDir As String = Program.OutDir
        Dim r As Ex3Result = Ex3Evaluator.Evaluate(spec, dz, New RcCore.PriceSet(), ShearModels.ByName("delta", False), prob.Opts)
        Dim a = r.Analysis
        Dim fr As FrameModel3D = a.GrossFrame
        Dim fm = fr.Model
        Dim cis As New List(Of Integer)
        For k As Integer = 0 To a.Combos.Count - 1
            If a.Combos(k).Gross Then cis.Add(k)
        Next
        Dim cname As New Dictionary(Of Integer, String)
        For k As Integer = 0 To cis.Count - 1 : cname(cis(k)) = "G" & (k + 1).ToString("00") : Next
        Dim se = Program.StartEtabs()
        Dim obj = se.Item1, m = se.Item2
        Try
            Dim pts As New Dictionary(Of Integer, String), frames As New Dictionary(Of Integer, String)
            Program.BuildEtabs(m, fr, False, pts, frames)
            For Each s In fm.Sections
                Chk(m.PropMaterial.SetOConcrete_1(s.MaterialName, Double.Parse(s.MaterialName.Substring(1), ci) * 1000.0, False, 1.0, 2, 0, 0.002, 0.003, -0.1), "SetOConcrete_1")
            Next
            Chk(m.PropMaterial.SetMaterial("R420", eMatType.Rebar), "SetMaterial rebar")
            Chk(m.PropMaterial.SetORebar_1("R420", 420000.0, 500000.0, 462000.0, 550000.0, 1, 0, 0.01, 0.09, -0.1, False), "SetORebar_1")
            For Each s In fm.Sections
                If Not s.Name.StartsWith("C") Then Continue For
                Dim cd = dz.Columns(s.Name)
                Dim cres = r.ColRes(s.Name)
                Dim nW As Integer, nD As Integer
                ColumnDesign.PerimeterCounts(cd.B, cd.H, cres.NBars, nW, nD)
                Dim ret As Integer = -1
                For Each rs In {"20", "#20", "Ø20", "20mm"}
                    For Each ts In {"10", "#10", "Ø10", "10mm"}
                        ret = m.PropFrame.SetRebarColumn(s.Name, "R420", "R420", 1, 1, 0.04, 0, nW, nD, rs, ts, 0.15, 2, 2, False)
                        If ret = 0 Then Exit For
                    Next
                    If ret = 0 Then Exit For
                Next
                Chk(ret, "SetRebarColumn " & s.Name)
            Next
            For Each s In fm.Sections
                If Not s.Name.StartsWith("B") Then Continue For
                Dim br = r.BeamRes(s.Name)
                Dim aT As Double = If(Double.IsInfinity(br.AsTop) OrElse br.AsTop <= 0, 1000.0, br.AsTop), aB As Double = If(Double.IsInfinity(br.AsBot) OrElse br.AsBot <= 0, 1000.0, br.AsBot)
                Chk(m.PropFrame.SetRebarBeam(s.Name, "R420", "R420", CoverCentroid / 1000.0, CoverCentroid / 1000.0, aT * 1.0E-6, aT * 1.0E-6, aB * 1.0E-6, aB * 1.0E-6), "SetRebarBeam " & s.Name)
            Next
            For Each cx In cis
                Chk(m.RespCombo.Add(cname(cx), 0), "RespCombo.Add")
                For Each t In a.Combos(cx).Terms
                    Chk(m.RespCombo.SetCaseList(cname(cx), eCNameType.LoadCase, t.Key, t.Value), "SetCaseList")
                Next
            Next
            Chk(m.File.Save(Path.Combine(Program.WorkDir, "bdiag.edb")), "Save")
            Chk(m.Analyze.SetRunCaseFlag("Modal", False, False), "run flag Modal off")
            Chk(m.Analyze.RunAnalysis(), "RunAnalysis")
            Chk(m.DesignConcrete.SetCode("ACI 318-14"), "SetCode")
            Chk(m.DesignConcrete.ACI318_14.SetPreference(5, CDbl(sdc)), "SetPreference SDC")
            Dim pl As String = Program.GetA(args, "patllf", "")
            Dim pv As Double
            If pl <> "" Then
                Chk(m.DesignConcrete.ACI318_14.SetPreference(16, Double.Parse(pl, ci)), "SetPreference 16 (PatLLF)")
            End If
            For it As Integer = 1 To 18
                If m.DesignConcrete.ACI318_14.GetPreference(it, pv) = 0 Then P("PREF " & it & " = " & pv.ToString(ci))
            Next
            For ei As Integer = 0 To fm.Elements.Count - 1
                If Not fr.IsColumn(ei) Then Chk(m.DesignConcrete.ACI318_14.SetOverwrite(frames(ei), 1, 3.0, eItemType.Objects), "SetOverwrite beam type")
            Next
            Program.ListTables(m, "Concrete Beam", "Beam Summary", "Beam Envelope", "Beam Design")
            Dim cmbN As Integer, cmbNames() As String = Nothing
            m.RespCombo.GetNameList(cmbN, cmbNames)
            Dim stCsv As New StringBuilder
            stCsv.AppendLine("combo;element;frame;etabs_loc_m;etabs_top_req;etabs_bot_req;top_combo;bot_combo;av_s")
            For Each cw In want
                Dim cx As Integer = -1
                For Each kk In cis
                    If cname(kk) = cw Then cx = kk
                Next
                If cx < 0 Then P("kombinasyon yok " & cw) : Continue For
                For Each nm In cmbNames : m.DesignConcrete.SetComboStrength(nm, nm = cw) : Next
                Dim rd As Integer = m.DesignConcrete.StartDesign()
                P("=== tasarim " & cw & " (" & a.Combos(cx).Name & ") StartDesign ret=" & rd)
                Dim bc() As String = Nothing, ba() As Double = Nothing, bar() As Double = Nothing, bam() As Double = Nothing, bap() As Double = Nothing
                Dim tc() As String = Nothing, ta() As Double = Nothing, tar() As Double = Nothing, tam() As Double = Nothing, tap() As Double = Nothing
                Dim vcb() As String = Nothing, va() As Double = Nothing, var() As Double = Nothing, vam() As Double = Nothing, vap() As Double = Nothing
                Dim tlc() As String = Nothing, tla() As Double = Nothing, ttc() As String = Nothing, tta() As Double = Nothing, es2() As String = Nothing, ws2() As String = Nothing
                Dim nB As Integer, fnb() As String = Nothing, locb() As Double = Nothing
                Dim rb As Integer = m.DesignConcrete.GetSummaryResultsBeam_2("All", nB, fnb, locb, tc, ta, tar, tam, tap, bc, ba, bar, bam, bap, vcb, va, var, vam, vap, tlc, tla, ttc, tta, es2, ws2, eItemType.Group)
                P("GetSummaryResultsBeam_2 ret=" & rb & " satir " & nB)
                For i As Integer = 0 To nB - 1
                    Dim en As String = ""
                    For Each kv In frames
                        If kv.Value = fnb(i) Then en = fm.Elements(kv.Key).Name
                    Next
                    stCsv.AppendLine(cw & ";" & en & ";" & fnb(i) & ";" & locb(i).ToString("R", ci) & ";" & (tar(i) * 1.0E6).ToString("R", ci) & ";" & (bar(i) * 1.0E6).ToString("R", ci) & ";" & tc(i) & ";" & bc(i) & ";" & (va(i) * 1.0E3).ToString("R", ci))
                Next
                Dim tabs As String() = {"Concrete Beam Summary - ACI 318-14", "Concrete Beam Envelope - ACI 318-14", "Concrete Beam Flexure Envelope - ACI 318-14", "Concrete Beam Design Forces - ACI 318-14", "Concrete Beam Design Summary - ACI 318-14"}
                For Each tk In tabs
                    Dim fl() As String = Nothing
                    Dim rows = Program.DisplayTable(m, tk, fl, True)
                    If fl Is Nothing Then Continue For
                    P("TABLO " & tk & " satir " & rows.Count & " alanlar " & String.Join("|", fl))
                    Dim tf As String = Path.Combine(outDir, "tab_" & cw & "_" & tk.Replace(" ", "_").Replace("-", "") & ".csv")
                    Dim sb As New StringBuilder
                    sb.AppendLine(String.Join(";", fl))
                    For Each rw In rows : sb.AppendLine(String.Join(";", rw)) : Next
                    File.WriteAllText(tf, sb.ToString(), New UTF8Encoding(True))
                Next
            Next
            File.WriteAllText(Path.Combine(outDir, "etabs_stations.csv"), stCsv.ToString(), New UTF8Encoding(True))
            Dim pg As New StringBuilder
            pg.AppendLine("combo;element;group;station;x_m;M3_kNm;V2_kN;N_kN")
            For Each cw In want
                Dim cx As Integer = -1
                For Each kk In cis
                    If cname(kk) = cw Then cx = kk
                Next
                If cx < 0 Then Continue For
                For ei As Integer = 0 To fm.Elements.Count - 1
                    If fr.IsColumn(ei) Then Continue For
                    Dim xs = a.StationX(ei), st = a.Station(cx)(ei)
                    For j As Integer = 0 To xs.Length - 1
                        pg.AppendLine(cw & ";" & fm.Elements(ei).Name & ";" & fm.Elements(ei).Group & ";" & j & ";" & xs(j).ToString("R", ci) & ";" & st(j)(5).ToString("R", ci) & ";" & st(j)(1).ToString("R", ci) & ";" & st(j)(0).ToString("R", ci))
                    Next
                Next
            Next
            File.WriteAllText(Path.Combine(outDir, "prog_stations.csv"), pg.ToString(), New UTF8Encoding(True))
        Catch ex As Exception
            P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
        End Try
    End Sub
End Module
