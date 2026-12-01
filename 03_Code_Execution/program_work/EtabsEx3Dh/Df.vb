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

'Ö3 V2e teşhis modu (2026-11-23): hold-out'u yakmayan ETABS teşhisleri. DcSession kurulumu (Dc2.vb satır 89-194) birebir kopya; yalnız kiriş örtüsü --cover ile değiştirilebilir. Tasarım kararı için n2/n5..n9 kullanılmaz.
Module DfPart
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    Const CoverTie As Double = 40.0
    Public CoverCentroid As Double = 60.0
    Public RebarFy As Double = 420.0
    Sub P(s As String)
        Program.P(s)
    End Sub
    Sub Chk(ret As Integer, what As String)
        Program.Chk(ret, what)
    End Sub
    Function F(x As Double, Optional fmt As String = "F4") As String
        Return x.ToString(fmt, ci)
    End Function
    Sub Gate(id As String, model As String, item As String, measured As String, thr As String, status As String, detail As String)
        P("GATE|" & id & "|" & model & "|" & item & "|" & measured & "|" & thr & "|" & status & "|" & detail)
    End Sub

    Function ProgColDcrDbg(a As Analysis3D, st As StoreyStability3D, ei As Integer, ci As Integer, c As ColumnDef, cvx As ColumnDesign.ColCurve, cvy As ColumnDesign.ColCurve) As Double
        Dim b As Double = c.B, h As Double = c.H, fc As Double = c.Fc
        Dim m = a.GrossFrame.Model
        Dim el = m.Elements(ei)
        Dim lu As Double = ColumnCheck3D.ClearHeight(a.GrossFrame, ei) * 1000.0
        Dim nsX As Boolean = st Is Nothing OrElse st.NonSwayX(el.Story), nsY As Boolean = st Is Nothing OrElse st.NonSwayY(el.Story)
        Dim dSx As Double = If(nsX, 1.0, st.DeltaSX(el.Story)), dSy As Double = If(nsY, 1.0, st.DeltaSY(el.Story))
        Dim f = a.Face(ci)(ei)
        Dim fsw = a.SwayPart(ci)(ei)
        Dim sus As Double = a.Sustained(ci)(ei) * 1000.0
        Dim worst As Double = 0.0
        For endI As Integer = 0 To 1
            Dim i3 As Integer = If(endI = 0, 5, 11), i2 As Integer = If(endI = 0, 4, 10)
            Dim pu As Double = If(endI = 0, f(0), -f(6)) * 1000.0
            Dim m2 As Double = Math.Abs(f(i2)) * 1.0E6
            Dim m3 As Double = Math.Abs(f(i3)) * 1.0E6
            Dim beta As Double = If(pu > 0.0, Math.Abs(sus) / pu, 0.0)
            Dim d3 As Double, m3use As Double, d2 As Double, m2use As Double
            Dim ms3 As Double = fsw(i3) * 1.0E6, ms2 As Double = fsw(i2) * 1.0E6
            If nsX Then
                d3 = ColumnDesignGravity.DeltaNsNonSway(fc, h, b, lu, pu, beta, -f(5) * 1.0E6, f(11) * 1.0E6) : m3use = m3
            Else
                d3 = If(Double.IsInfinity(dSx), Double.PositiveInfinity, ColumnDesignGravity.DeltaNsNoExemption(fc, h, b, lu, pu, beta))
                m3use = ColumnCheck3D.SwayMoment(f(i3) * 1.0E6, ms3, dSx)
            End If
            If nsY Then
                d2 = ColumnDesignGravity.DeltaNsNonSway(fc, b, h, lu, pu, beta, -f(4) * 1.0E6, f(10) * 1.0E6) : m2use = m2
            Else
                d2 = If(Double.IsInfinity(dSy), Double.PositiveInfinity, ColumnDesignGravity.DeltaNsNoExemption(fc, b, h, lu, pu, beta))
                m2use = ColumnCheck3D.SwayMoment(f(i2) * 1.0E6, ms2, dSy)
            End If
            Dim dcr As Double
            If Double.IsInfinity(m3use) OrElse Double.IsInfinity(m2use) Then
                dcr = ColumnDesign.DcrCap
            Else
                dcr = ColumnDesign.DcrWithEffects(cvx, cvy, pu, m3use, m2use, d3, d2)
            End If
            P("PROG-COL-DBG elem " & el.Name & " ucu " & endI & " pu_N " & DfPart.F(pu, "F1") & " m3_Nmm " & DfPart.F(m3, "F0") & " m2_Nmm " & DfPart.F(m2, "F0") & " beta_dns " & DfPart.F(beta, "F4") & " lu_mm " & DfPart.F(lu, "F0") & " nsX " & nsX & " nsY " & nsY & " d3 " & DfPart.F(d3, "F4") & " d2 " & DfPart.F(d2, "F4") & " m3use " & DfPart.F(m3use, "F0") & " m2use " & DfPart.F(m2use, "F0") & " dcr " & DfPart.F(dcr, "F4"))
            worst = Math.Max(worst, dcr)
        Next
        Return worst
    End Function

    Sub DiagSession(a As Analysis3D, r As Ex3Result, dz As Ex3Design, spec As FrameSpec3D, dname As String, cracked As Boolean, sdc As Integer, assignFraming As Boolean, tag As String, outDir As String)
        Dim label As String = If(cracked, "W", "G")
        Dim fr As FrameModel3D = If(cracked, a.CrackFrame, a.GrossFrame)
        Dim fs As FemStatic = If(cracked, a.FsC, a.FsG)
        Dim RR = If(cracked, a.RC, a.RG)
        Dim fm = fr.Model
        Dim st = r.Stability
        Dim cis As New List(Of Integer)
        For k As Integer = 0 To a.Combos.Count - 1
            If a.Combos(k).Gross <> cracked Then cis.Add(k)
        Next
        Dim cname As New Dictionary(Of Integer, String)
        Dim mapCsv As New StringBuilder
        mapCsv.AppendLine("design;session;etabs_name;program_index;program_name;terms")
        For k As Integer = 0 To cis.Count - 1
            cname(cis(k)) = label & (k + 1).ToString("00")
            mapCsv.AppendLine(dname & ";" & label & ";" & cname(cis(k)) & ";" & cis(k) & ";" & a.Combos(cis(k)).Name & ";" & String.Join(" ", a.Combos(cis(k)).Terms.Select(Function(t) t.Key & "*" & t.Value.ToString("G6", ci))))
        Next
        File.WriteAllText(Path.Combine(outDir, "combo_map_" & tag & "_" & label & ".csv"), mapCsv.ToString(), New UTF8Encoding(True))
        P("=== OTURUM " & tag & " " & label & ": " & cis.Count & " kombinasyon; SDC atama " & sdc & "; çerçeve tipi atanıyor mu " & assignFraming)
        Dim se = Program.StartEtabs()
        Dim obj = se.Item1, m = se.Item2
        Try
            Dim pts As New Dictionary(Of Integer, String), frames As New Dictionary(Of Integer, String)
            Program.BuildEtabs(m, fr, cracked, pts, frames)
            For Each s In fm.Sections
                Chk(m.PropMaterial.SetOConcrete_1(s.MaterialName, Double.Parse(s.MaterialName.Substring(1), ci) * 1000.0, False, 1.0, 2, 0, 0.002, 0.003, -0.1), "SetOConcrete_1 " & s.MaterialName)
            Next
            Chk(m.PropMaterial.SetMaterial("R420", eMatType.Rebar), "SetMaterial rebar")
            Chk(m.PropMaterial.SetORebar_1("R420", RebarFy * 1000.0, RebarFy * 1000.0 * 500.0 / 420.0, RebarFy * 1000.0 * 1.1, RebarFy * 1000.0 * 550.0 / 420.0 * 1.0, 1, 0, 0.01, 0.09, -0.1, False), "SetORebar_1")
            Dim okSize As String = ""
            For Each s In fm.Sections
                If Not s.Name.StartsWith("C") Then Continue For
                Dim cd = dz.Columns(s.Name)
                Dim cres = r.ColRes(s.Name)
                Dim nW As Integer, nD As Integer
                ColumnDesign.PerimeterCounts(cd.B, cd.H, Integer.Parse(Program.GetA(Program.Args, "colN", cres.NBars.ToString())), nW, nD)
                P("KOLON " & s.Name & ": " & cd.B & " x " & cd.H & " (b = Y, h = X) fc " & cd.Fc & " rho " & F(cd.Rho, "F4") & " NBars " & cres.NBars & " (b tarafı " & nW & ", h tarafı " & nD & ") ETABS NR3 = " & nW & " NR2 = " & nD)
                Dim ret As Integer = -1
                For Each rs In {"20", "#20", "Ø20", "20mm"}
                    For Each ts In {"10", "#10", "Ø10", "10mm"}
                        ret = m.PropFrame.SetRebarColumn(s.Name, "R420", "R420", 1, 1, Double.Parse(Program.GetA(Program.Args, "colcover", CoverTie.ToString(ci)), ci) / 1000.0, 0, nW, nD, rs, ts, 0.15, 2, 2, False)
                        If ret = 0 Then okSize = rs & "/" & ts : Exit For
                    Next
                    If ret = 0 Then Exit For
                Next
                Chk(ret, "SetRebarColumn " & s.Name)
            Next
            P("boyuna/etriye adları kabul: " & okSize)
            For Each s In fm.Sections
                If Not s.Name.StartsWith("B") Then Continue For
                Dim br = r.BeamRes(s.Name)
                Dim aT As Double = If(Double.IsInfinity(br.AsTop) OrElse br.AsTop <= 0, 1000.0, br.AsTop), aB As Double = If(Double.IsInfinity(br.AsBot) OrElse br.AsBot <= 0, 1000.0, br.AsBot)
                Chk(m.PropFrame.SetRebarBeam(s.Name, "R420", "R420", CoverCentroid / 1000.0, CoverCentroid / 1000.0, aT * 1.0E-6, aT * 1.0E-6, aB * 1.0E-6, aB * 1.0E-6), "SetRebarBeam " & s.Name)
            Next
            For Each cx In cis
                Chk(m.RespCombo.Add(cname(cx), 0), "RespCombo.Add " & cname(cx))
                For Each t In a.Combos(cx).Terms
                    Chk(m.RespCombo.SetCaseList(cname(cx), eCNameType.LoadCase, t.Key, t.Value * If(t.Key.StartsWith("QP"), Double.Parse(Program.GetA(Program.Args, "lscale", "1"), ci), 1.0)), "SetCaseList " & cname(cx) & " " & t.Key & " (V3a lscale)")
                Next
            Next
            Chk(m.File.Save(Path.Combine(Program.WorkDir, "diag_" & tag & "_" & label & ".edb")), "Save")
            Chk(m.Analyze.SetRunCaseFlag("Modal", False, False), "run flag Modal off")
            Chk(m.Analyze.RunAnalysis(), "RunAnalysis")
            Chk(m.DesignConcrete.SetCode("ACI 318-14"), "DesignConcrete.SetCode")
            Dim pv As Double
            Chk(m.DesignConcrete.ACI318_14.SetPreference(5, CDbl(sdc)), "SetPreference SDC")
            Dim plArg As String = Program.GetA(Program.Args, "patllf", "")
            If plArg <> "" Then Chk(m.DesignConcrete.ACI318_14.SetPreference(16, Double.Parse(plArg, ci)), "SetPreference 16 (PatLLF) V2c")
            Dim sdcBack As Double
            m.DesignConcrete.ACI318_14.GetPreference(5, sdcBack)
            For it As Integer = 1 To 18
                If m.DesignConcrete.ACI318_14.GetPreference(it, pv) = 0 Then P("PREF " & it & " = " & pv.ToString(ci))
            Next
            Program.DumpTable(m, "Concrete Frame Design Preferences - ACI 318-14", 2)
            Dim nAsg As Integer = 0, nBad As Integer = 0
            Dim asgLog As New StringBuilder
            For ei As Integer = 0 To fm.Elements.Count - 1
                Dim e = fm.Elements(ei)
                Dim items As New List(Of Tuple(Of Integer, Double, String))
                If fr.IsColumn(ei) Then
                    Dim lr As Double = ColumnCheck3D.ClearHeight(fr, ei) / e.Length
                    Dim nsX As Boolean = st Is Nothing OrElse st.NonSwayX(e.Story), nsY As Boolean = st Is Nothing OrElse st.NonSwayY(e.Story)
                    If assignFraming Then
                        items.Add(Tuple.Create(1, If(nsX AndAlso nsY, 4.0, 3.0), "çerçeve tipi"))
                        If Not (nsX AndAlso nsY) Then
                            items.Add(Tuple.Create(11, If(nsX, 1.0, st.DeltaSX(e.Story)), "Ds major"))
                            items.Add(Tuple.Create(12, If(nsY, 1.0, st.DeltaSY(e.Story)), "Ds minor"))
                        End If
                    End If
                    items.Add(Tuple.Create(3, lr, "lu major")) : items.Add(Tuple.Create(4, lr, "lu minor"))
                    items.Add(Tuple.Create(5, 1.0, "K major")) : items.Add(Tuple.Create(6, 1.0, "K minor"))
                ElseIf assignFraming Then
                    items.Add(Tuple.Create(1, 3.0, "kiriş çerçeve tipi"))
                End If
                For Each it In items
                    Chk(m.DesignConcrete.ACI318_14.SetOverwrite(frames(ei), it.Item1, it.Item2, eItemType.Objects), "SetOverwrite " & e.Name & " " & it.Item3)
                    Dim back As Double, pd As Boolean
                    m.DesignConcrete.ACI318_14.GetOverwrite(frames(ei), it.Item1, back, pd)
                    nAsg += 1
                    If Math.Abs(back - it.Item2) > 1.0E-9 Then nBad += 1 : asgLog.AppendLine("ATAMA-FARKI " & e.Name & " " & it.Item3 & " atanan " & it.Item2 & " okunan " & back)
                Next
            Next
            P("V2b-PREF atama sayısı " & nAsg & ", geri okuma farkı " & nBad & "; SDC atanan " & sdc & " okunan " & sdcBack)
            If asgLog.Length > 0 Then P(asgLog.ToString())
            Gate("V2b-PREF", label, "SDC, çerçeve tipi, K, lu oranı, Ds geri okuma", nAsg & " overwrite, fark " & nBad & "; SDC " & sdcBack, "atanan = okunan", If(nBad = 0 AndAlso sdcBack = sdc, "GEÇTİ", "KALDI"), "tag " & tag)
            '================ V2e teşhis bloğu ================
            Dim nCmb0 As Integer, cmbNames0() As String = Nothing
            m.RespCombo.GetNameList(nCmb0, cmbNames0)
            P("DIAG-B1 kombinasyon sayısı (StartDesign ÖNCE) " & nCmb0)
            Program.ListTables(m, "Combination", "Combo")
            m.Results.Setup.DeselectAllCasesAndCombosForOutput()
            For Each cx In cis : Chk(m.Results.Setup.SetComboSelectedForOutput(cname(cx), True), "select combo " & cname(cx)) : Next
            Dim ei2n As New Dictionary(Of String, Integer)
            For ei As Integer = 0 To fm.Elements.Count - 1 : ei2n(fm.Elements(ei).Name) = ei : Next
            Dim beamNames As String() = Program.GetA(Program.Args, "beams", "E21,E27").Split(","c)
            Dim wantC As String() = Program.GetA(Program.Args, "combos", "G01,G10,G15,G02,G05").Split(","c)
            Dim doBeams As Boolean = Program.GetA(Program.Args, "beamdiag", "1") = "1"
            If doBeams Then
                Dim ffd As New Dictionary(Of String, Dictionary(Of String, Program.Stn))
                Dim fname2el As New Dictionary(Of String, String)
                For Each bn In beamNames
                    ffd(bn) = Program.GetFrameForces(m, frames(ei2n(bn)))
                    fname2el(frames(ei2n(bn))) = bn
                Next
                Dim csv As New StringBuilder
                csv.AppendLine("design;tag;state;selected_combo;frame;elem;loc_m;topcombo;topreq_mm2;botcombo;botreq_mm2;vcombo;vreq_mm2_per_mm;vmin;vprov;tl;tt;etabs_V2_first_kN;etabs_V2_last_kN")
                Dim extraNames As New List(Of String)
                For state As Integer = 0 To 1
                    For Each cw In wantC
                        For Each nm In cmbNames0 : m.DesignConcrete.SetComboStrength(nm, nm = cw) : Next
                        If state = 1 Then
                            For Each nm In extraNames : m.DesignConcrete.SetComboStrength(nm, False) : Next
                        End If
                        Dim rd As Integer = m.DesignConcrete.StartDesign()
                        Dim n1 As Integer, names1() As String = Nothing
                        m.RespCombo.GetNameList(n1, names1)
                        If state = 0 AndAlso extraNames.Count = 0 Then
                            For Each nm In names1
                                If Not cmbNames0.Contains(nm) Then extraNames.Add(nm)
                            Next
                            P("DIAG-B2 StartDesign sonrası kombinasyon sayısı " & n1 & "; kullanıcı dışı (ETABS tarafından eklenen) " & extraNames.Count & ": " & String.Join(",", extraNames.Take(40)))
                        End If
                        Dim nB As Integer, fnb() As String = Nothing, locb() As Double = Nothing
                        Dim tc() As String = Nothing, ta() As Double = Nothing, tar() As Double = Nothing, tam() As Double = Nothing, tap() As Double = Nothing
                        Dim bc() As String = Nothing, ba() As Double = Nothing, bar() As Double = Nothing, bam() As Double = Nothing, bap() As Double = Nothing
                        Dim vcb() As String = Nothing, va() As Double = Nothing, var() As Double = Nothing, vam() As Double = Nothing, vap() As Double = Nothing
                        Dim tlc() As String = Nothing, tla() As Double = Nothing, ttc() As String = Nothing, tta() As Double = Nothing, es2() As String = Nothing, ws2() As String = Nothing
                        Dim rb As Integer = m.DesignConcrete.GetSummaryResultsBeam_2("All", nB, fnb, locb, tc, ta, tar, tam, tap, bc, ba, bar, bam, bap, vcb, va, var, vam, vap, tlc, tla, ttc, tta, es2, ws2, eItemType.Group)
                        P("DIAG-B3 state " & state & " seçili " & cw & " StartDesign ret " & rd & " kiriş satırı " & nB)
                        If Program.GetA(Program.Args, "beamtab", "0") = "1" AndAlso state = 0 Then
                            If cw = wantC(0) Then Program.ListTables(m, "Beam", "Flexure")
                            For Each key In {"Concrete Beam Flexure Envelope - ACI 318-14", "Concrete Beam Summary - ACI 318-14"}
                                Dim flb() As String = Nothing
                                Dim rowsb = Program.DisplayTable(m, key, flb, True)
                                If flb Is Nothing OrElse rowsb.Count = 0 Then P("BTAB " & key & ": okunamadi/bos") : Continue For
                                If cw = wantC(0) Then P("BTAB-ALANLAR " & key & " kayit " & rowsb.Count & " alanlar=" & String.Join("|", flb))
                                Dim iU As Integer = Array.IndexOf(flb, "UniqueName")
                                For Each rw In rowsb
                                    If iU >= 0 AndAlso fname2el.ContainsKey(rw(iU)) Then P("BTAB " & cw & " " & key.Substring(0, 24) & " " & String.Join("|", rw))
                                Next
                            Next
                        End If
                        For i As Integer = 0 To nB - 1
                            If Not fname2el.ContainsKey(fnb(i)) Then Continue For
                            Dim bn As String = fname2el(fnb(i))
                            Dim v2a As String = "", v2b As String = ""
                            If ffd(bn).ContainsKey(cw) Then
                                Dim s = ffd(bn)(cw)
                                v2a = F(s.V(0)(1), "F3") : v2b = F(s.V(s.V.Count - 1)(1), "F3")
                            End If
                            csv.AppendLine(dname & ";" & tag & ";" & state & ";" & cw & ";" & fnb(i) & ";" & bn & ";" & locb(i).ToString("R", ci) & ";" & tc(i) & ";" & (tar(i) * 1.0E6).ToString("R", ci) & ";" & bc(i) & ";" & (bar(i) * 1.0E6).ToString("R", ci) & ";" & vcb(i) & ";" & (var(i) * 1.0E3).ToString("R", ci) & ";" & (vam(i) * 1.0E3).ToString("R", ci) & ";" & (vap(i) * 1.0E3).ToString("R", ci) & ";" & (tla(i) * 1.0E6).ToString("R", ci) & ";" & (tta(i) * 1.0E3).ToString("R", ci) & ";" & v2a & ";" & v2b)
                        Next
                    Next
                Next
                File.WriteAllText(Path.Combine(outDir, "diag_beams_" & tag & ".csv"), csv.ToString(), New UTF8Encoding(True))
            End If
            '---------------- kolon teşhisi (D)
            Dim colEl As String = Program.GetA(Program.Args, "colelem", "")
            If colEl <> "" Then
                Dim colCombo As String = Program.GetA(Program.Args, "colcombo", "G01")
                Dim ei As Integer = ei2n(colEl)
                Dim e = fm.Elements(ei)
                Dim cxs As Integer = -1
                For Each cx In cis
                    If cname(cx) = colCombo Then cxs = cx
                Next
                Dim cvx As New Dictionary(Of String, ColumnDesign.ColCurve), cvy As New Dictionary(Of String, ColumnDesign.ColCurve)
                For Each g In fr.ColumnGroups
                    Dim cd0 = dz.Columns(g), cres0 = r.ColRes(g)
                    cvx(g) = New ColumnDesign.ColCurve(ColumnDesign.MakeSection(cd0.B, cd0.H, cd0.Fc, cres0.NBars, cd0.BarDia))
                    cvy(g) = New ColumnDesign.ColCurve(ColumnDesign.MakeSection(cd0.H, cd0.B, cd0.Fc, cres0.NBars, cd0.BarDia, False, True))
                Next
                P("DIAG-D kolon " & colEl & " (ETABS " & frames(ei) & ") grup " & e.Group & " kat " & e.Story & " kombinasyon " & colCombo & " = " & a.Combos(cxs).Name)
                Dim labD As String = "", stD As String = ""
                m.FrameObj.GetLabelFromName(frames(ei), labD, stD)
                P("DIAG-D ETABS etiket " & labD & " kat " & stD)
                Dim pdv As Double = ProgColDcrDbg(a, st, ei, cxs, dz.Columns(e.Group), cvx(e.Group), cvy(e.Group))
                P("DIAG-D program D/C (iki uçtan büyük) " & F(pdv, "F4"))
                Dim ffc = Program.GetFrameForces(m, frames(ei))
                If ffc.ContainsKey(colCombo) Then
                    Dim s = ffc(colCombo)
                    For j As Integer = 0 To s.V.Count - 1
                        P("DIAG-D ETABS kuvvet istasyon " & j & " pos " & F(s.Pos(j), "F4") & " P " & F(s.V(j)(0), "F3") & " V2 " & F(s.V(j)(1), "F3") & " V3 " & F(s.V(j)(2), "F3") & " T " & F(s.V(j)(3), "F3") & " M2 " & F(s.V(j)(4), "F3") & " M3 " & F(s.V(j)(5), "F3") & " (kN, kN.m)")
                    Next
                End If
                Dim fa = a.Face(cxs)(ei)
                P("DIAG-D FEM yüz kuvvetleri (kN,kN.m; a.Face) " & String.Join(" ", fa.Select(Function(q) F(q, "F3"))))
                For Each nm In cmbNames0 : m.DesignConcrete.SetComboStrength(nm, nm = colCombo) : Next
                Dim rd As Integer = m.DesignConcrete.StartDesign()
                Dim nI As Integer, fn() As String = Nothing, opt() As Integer = Nothing, loc() As Double = Nothing, pc() As String = Nothing, pa() As Double = Nothing, pr() As Double = Nothing, vc() As String = Nothing, av() As Double = Nothing, vc2() As String = Nothing, av2() As Double = Nothing, es() As String = Nothing, ws() As String = Nothing
                Dim rr1 As Integer = m.DesignConcrete.GetSummaryResultsColumn("All", nI, fn, opt, loc, pc, pa, pr, vc, av, vc2, av2, es, ws, eItemType.Group)
                For i As Integer = 0 To nI - 1
                    If fn(i) = frames(ei) Then P("DIAG-D ETABS-ÖZET opt " & opt(i) & " loc " & F(loc(i), "F4") & " PMMcombo " & pc(i) & " PMMarea " & F(pa(i) * 1.0E6, "F1") & " ratio " & F(pr(i), "F5") & " VMajor " & vc(i) & "/" & F(av(i) * 1.0E3, "F5") & " VMinor " & vc2(i) & "/" & F(av2(i) * 1.0E3, "F5"))
                Next
                Dim fl2() As String = Nothing
                For Each key In {"Concrete Column PMM Envelope - ACI 318-14", "Concrete Column Shear Envelope - ACI 318-14", "Concrete Column Design Summary - ACI 318-14", "Concrete Column Overwrites - ACI 318-14", "Concrete Column Summary - ACI 318-14", "Concrete Column Design Information - ACI 318-14"}
                    Dim rows = Program.DisplayTable(m, key, fl2, True)
                    If fl2 Is Nothing OrElse rows.Count = 0 Then P("DIAG-D TABLO " & key & ": okunamadı/boş") : Continue For
                    P("DIAG-D TABLO " & key & " kayıt " & rows.Count & " alanlar=" & String.Join("|", fl2))
                    Dim labC As String = "", stC As String = ""
                    m.FrameObj.GetLabelFromName(frames(ei), labC, stC)
                    Dim iU As Integer = Array.IndexOf(fl2, "UniqueName"), iL As Integer = Array.IndexOf(fl2, "Label"), iSt As Integer = Array.IndexOf(fl2, "Story")
                    Dim sel = rows.Where(Function(rw) (iU >= 0 AndAlso rw(iU) = frames(ei)) OrElse (iL >= 0 AndAlso rw(iL) = labC AndAlso (iSt < 0 OrElse rw(iSt) = stC)))
                    For Each rw In sel.Take(30) : P("   " & String.Join("|", rw)) : Next
                    If Not sel.Any() Then
                        P("   (eşleşen satır yok; ilk 4 satır:)")
                        For Each rw In rows.Take(4) : P("   " & String.Join("|", rw)) : Next
                    End If
                Next
            End If
        Catch ex As Exception
            P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
        End Try
    End Sub

    Sub DiagMode(prob As Ex3Problem, spec As FrameSpec3D, dz As Ex3Design, x() As Integer, dname As String, args As String())
        Dim sdc As Integer = Integer.Parse(Program.GetA(args, "sdc", "1"))
        Dim tag As String = Program.GetA(args, "tag", dname)
        CoverCentroid = Double.Parse(Program.GetA(args, "cover", "60"), ci)
        RebarFy = Double.Parse(Program.GetA(args, "fy", "420"), ci)
        Dim r As Ex3Result = Ex3Evaluator.Evaluate(spec, dz, New RcCore.PriceSet(), ShearModels.ByName("delta", False), prob.Opts)
        P("PROGRAM: maliyet " & F(r.Cost.Total, "F0") & " TL; DIAG kiriş örtüsü " & F(CoverCentroid, "F1") & " mm")
        DiagSession(r.Analysis, r, dz, spec, dname, False, sdc, True, tag, Program.OutDir)
    End Sub
End Module
