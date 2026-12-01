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

'V2b D/C turu (GATES_FROZEN EK-2, koşudan önce donduruldu). ETABS Concrete Frame Design (ACI 318-14) ↔ programın (Ex3Model) kolon P-M-M D/C, kiriş gerekli As ve Av/s.
'Çıktı: GATE satırları (V2b-PREF, COMBO-DEF, COMBO-FZ, COMBO-FE4) ve ham CSV (kolon x kombinasyon, kiriş x kombinasyon); CD1-CD3, B1, B1b, B2, B2b kapıları betikle (tools/v2b_gate_table.py) CSV'den hesaplanır.
Module DcPart2
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    Const Dia As Double = 20.0, TieD As Double = 10.0, CoverTie As Double = 40.0, CoverCentroid As Double = 60.0
    Const FyS As Double = 420.0, PhiS As Double = 0.75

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
        If id.StartsWith("V2b-") Then id = "V4-" & id.Substring(4)      'V2d: kapi kimlikleri yeni (GATES_V4.md); eski V2b/V2c/-J kimlikleri yerine gecmez
        P("GATE|" & id & "|" & model & "|" & item & "|" & measured & "|" & thr & "|" & status & "|" & detail)
    End Sub

    'programın kolon D/C'si: ColumnCheck3D.CheckGroup iç döngüsünün (eleman x kombinasyon) birebir kopyası; iki uçtan en büyüğü
    Function ProgColDcr(a As Analysis3D, st As StoreyStability3D, ei As Integer, ci As Integer, c As ColumnDef, cvx As ColumnDesign.ColCurve, cvy As ColumnDesign.ColCurve) As Double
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
            worst = Math.Max(worst, dcr)
        Next
        Return worst
    End Function

    Class BeamRow
        Public TopReq, BotReq, VArea, TLng, TTrn As Double
    End Class

    Function Judge(ref As Double, diff As Double, thr As Double, floorRef As Double, absTol As Double, ByRef pct As Double) As Boolean
        If ref >= floorRef Then
            pct = 100.0 * diff / ref : Return diff <= thr * ref
        End If
        pct = 0.0 : Return diff <= absTol
    End Function

    Sub DcSession(a As Analysis3D, r As Ex3Result, dz As Ex3Design, spec As FrameSpec3D, dname As String, cracked As Boolean, sdc As Integer, assignFraming As Boolean, tag As String, outDir As String)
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
            Chk(m.PropMaterial.SetORebar_1("R420", 420000.0, 500000.0, 462000.0, 550000.0, 1, 0, 0.01, 0.09, -0.1, False), "SetORebar_1")
            Dim okSize As String = ""
            For Each s In fm.Sections
                If Not s.Name.StartsWith("C") Then Continue For
                Dim cd = dz.Columns(s.Name)
                Dim cres = r.ColRes(s.Name)
                Dim nW As Integer, nD As Integer
                ColumnDesign.PerimeterCounts(cd.B, cd.H, cres.NBars, nW, nD)
                P("KOLON " & s.Name & ": " & cd.B & " x " & cd.H & " (b = Y, h = X) fc " & cd.Fc & " rho " & F(cd.Rho, "F4") & " NBars " & cres.NBars & " (b tarafı " & nW & ", h tarafı " & nD & ") ETABS NR3 = " & nW & " NR2 = " & nD)
                Dim ret As Integer = -1
                For Each rs In {"20", "#20", "Ø20", "20mm"}
                    For Each ts In {"10", "#10", "Ø10", "10mm"}
                        ret = m.PropFrame.SetRebarColumn(s.Name, "R420", "R420", 1, 1, CoverTie / 1000.0, 0, nW, nD, rs, ts, 0.15, 2, 2, False)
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
                    Chk(m.RespCombo.SetCaseList(cname(cx), eCNameType.LoadCase, t.Key, t.Value), "SetCaseList " & cname(cx) & " " & t.Key)
                Next
            Next
            Chk(m.File.Save(Path.Combine(Program.WorkDir, "dc_" & tag & "_" & label & ".edb")), "Save")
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
            Dim fl() As String = Nothing
            Dim ovRows = Program.DisplayTable(m, "Concrete Column Overwrites - ACI 318-14", fl, True)
            If fl IsNot Nothing Then
                Dim iFT As Integer = Array.IndexOf(fl, "FrameType")
                If iFT >= 0 Then P("OVERWRITE-TABLO kolon FrameType dağılımı: " & String.Join(", ", ovRows.GroupBy(Function(rw) rw(iFT)).Select(Function(g) g.Key & " x" & g.Count())))
            End If
            ovRows = Program.DisplayTable(m, "Concrete Beam Overwrites - ACI 318-14", fl, True)
            If fl IsNot Nothing Then
                Dim iFT As Integer = Array.IndexOf(fl, "FrameType")
                If iFT >= 0 Then P("OVERWRITE-TABLO kiriş FrameType dağılımı: " & String.Join(", ", ovRows.GroupBy(Function(rw) rw(iFT)).Select(Function(g) g.Key & " x" & g.Count())))
            End If
            'kombinasyon tanımı geri okuma
            Dim defOk As Boolean = True, nDefTerms As Integer = 0
            Dim nCmb As Integer, cmbNames() As String = Nothing
            m.RespCombo.GetNameList(nCmb, cmbNames)
            For Each cx In cis
                Dim n As Integer, ty() As eCNameType = Nothing, nm() As String = Nothing, sf() As Double = Nothing
                Dim rc As Integer = m.RespCombo.GetCaseList(cname(cx), n, ty, nm, sf)
                Dim want = a.Combos(cx).Terms
                If rc <> 0 OrElse n <> want.Count Then defOk = False : P("COMBO-DEF FARK " & cname(cx) & " terim " & n & " beklenen " & want.Count) : Continue For
                For k As Integer = 0 To n - 1
                    nDefTerms += 1
                    If Not want.ContainsKey(nm(k)) OrElse Math.Abs(want(nm(k)) - sf(k)) > 1.0E-12 Then defOk = False : P("COMBO-DEF FARK " & cname(cx) & " " & nm(k) & " " & sf(k))
                Next
            Next
            Gate("V2b-COMBO-DEF", label, "kombinasyon tanımı geri okuma", "ETABS kombinasyon " & nCmb & ", FEM oturum " & cis.Count & ", terim " & nDefTerms, "FEM ile eşit", If(defOk AndAlso nCmb = cis.Count, "GEÇTİ", "KALDI"), "tag " & tag)
            m.Results.Setup.DeselectAllCasesAndCombosForOutput()
            For Each cx In cis : Chk(m.Results.Setup.SetComboSelectedForOutput(cname(cx), True), "select combo " & cname(cx)) : Next
            Dim nr As Integer, lc() As String = Nothing, stp() As String = Nothing, snn() As Double = Nothing, fx() As Double = Nothing, fy() As Double = Nothing, fz() As Double = Nothing, mx() As Double = Nothing, my() As Double = Nothing, mz() As Double = Nothing, gx As Double, gy As Double, gz As Double
            Chk(m.Results.BaseReact(nr, lc, stp, snn, fx, fy, fz, mx, my, mz, gx, gy, gz), "BaseReact")
            Dim worstFz As Double = 0.0, worstFzN As String = "", worstFh As Double = 0.0, worstFhN As String = ""
            For i As Integer = 0 To nr - 1
                Dim cx As Integer = -1
                For Each kk In cis
                    If cname(kk) = lc(i) Then cx = kk
                Next
                If cx < 0 Then Continue For
                Dim sfx As Double = 0, sfy As Double = 0, sfz As Double = 0
                For Each t In a.Combos(cx).Terms
                    Dim pi As Integer = fm.PatternIndex(t.Key)
                    For ni As Integer = 0 To fm.Nodes.Count - 1
                        sfx += t.Value * RR.Reaction(pi)(ni * 6) : sfy += t.Value * RR.Reaction(pi)(ni * 6 + 1) : sfz += t.Value * RR.Reaction(pi)(ni * 6 + 2)
                    Next
                Next
                Dim dz1 As Double = Math.Abs(fz(i) - sfz) / Math.Max(Math.Abs(sfz), 1.0E-12)
                If dz1 > worstFz Then worstFz = dz1 : worstFzN = cname(cx) & " ETABS " & F(fz(i), "F3") & " FEM " & F(sfz, "F3")
                If a.Combos(cx).HasWind Then
                    Dim dd As Double = Math.Max(Math.Abs(fx(i) - sfx), Math.Abs(fy(i) - sfy)) / Math.Max(Math.Max(Math.Abs(sfx), Math.Abs(sfy)), 1.0E-12)
                    If dd > worstFh Then worstFh = dd : worstFhN = cname(cx)
                End If
            Next
            Gate("V2b-COMBO-FZ", label, "kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM", "ΣFz maks bağıl fark %" & F(100.0 * worstFz, "F5") & " (" & worstFzN & "); ΣFh %" & F(100.0 * worstFh, "F5") & " " & worstFhN, "≤ %0,1", If(worstFz <= 0.001 AndAlso worstFh <= 0.001 AndAlso nr >= cis.Count, "GEÇTİ", "KALDI"), "tag " & tag & "; ETABS kombinasyon satırı " & nr)
            Dim worstEnd As Double = 0.0, worstEndN As String = "", okEnd As Boolean = True, worstInt As Double = 0.0, worstIntN As String = "", okInt As Boolean = True
            Dim agg As New Dictionary(Of String, Double())
            Dim cmbCsv As New StringBuilder
            For ei As Integer = 0 To fm.Elements.Count - 1
                Dim ff = Program.GetFrameForces(m, frames(ei))
                Dim patCache As New Dictionary(Of String, Double()())
                For Each cx In cis
                    If Not ff.ContainsKey(cname(cx)) Then Continue For
                    Dim s = ff(cname(cx))
                    Dim xs() As Double = s.Pos.ToArray()
                    Dim posMin As Double = xs.Min(), posMax As Double = xs.Max()
                    Dim fem(xs.Length - 1)() As Double
                    For j As Integer = 0 To xs.Length - 1 : fem(j) = New Double(5) {} : Next
                    For Each t In a.Combos(cx).Terms
                        If Not patCache.ContainsKey(t.Key) Then patCache(t.Key) = fs.StationForces(RR, fm.PatternIndex(t.Key), ei, xs)
                        Dim pf = patCache(t.Key)
                        For j As Integer = 0 To xs.Length - 1
                            fem(j)(0) += t.Value * pf(j)(0) : fem(j)(1) += t.Value * pf(j)(1) : fem(j)(2) += t.Value * pf(j)(2) : fem(j)(3) += t.Value * pf(j)(3) : fem(j)(4) += -t.Value * pf(j)(4) : fem(j)(5) += t.Value * pf(j)(5)
                        Next
                    Next
                    For j As Integer = 0 To xs.Length - 1
                        Dim part As String = If(Math.Abs(xs(j) - posMin) < 1.0E-9 OrElse Math.Abs(xs(j) - posMax) < 1.0E-9, "uç", "ara")
                        Dim key As String = cname(cx) & "|" & part
                        If Not agg.ContainsKey(key) Then agg(key) = New Double(3) {}
                        Dim ar = agg(key)
                        For k As Integer = 0 To 5
                            If k < 3 Then
                                ar(0) = Math.Max(ar(0), Math.Abs(fem(j)(k))) : ar(1) = Math.Max(ar(1), Math.Abs(s.V(j)(k) - fem(j)(k)))
                            Else
                                ar(2) = Math.Max(ar(2), Math.Abs(fem(j)(k))) : ar(3) = Math.Max(ar(3), Math.Abs(s.V(j)(k) - fem(j)(k)))
                            End If
                        Next
                    Next
                Next
            Next
            cmbCsv.AppendLine("combo;part;maks |F| FEM;maks fark F;bağıl %;maks |M| FEM;maks fark M;bağıl %")
            For Each kv In agg.OrderBy(Function(q) q.Key)
                Dim pf As Double, pm As Double
                Dim okf As Boolean = Judge(kv.Value(0), kv.Value(1), 0.001, 0.01, 0.001, pf), okm As Boolean = Judge(kv.Value(2), kv.Value(3), 0.001, 0.01, 0.001, pm)
                cmbCsv.AppendLine(kv.Key.Replace("|", ";") & ";" & F(kv.Value(0), "F4") & ";" & kv.Value(1).ToString("E3", ci) & ";" & F(pf, "F5") & ";" & F(kv.Value(2), "F4") & ";" & kv.Value(3).ToString("E3", ci) & ";" & F(pm, "F5"))
                Dim w As Double = Math.Max(pf, pm)
                If kv.Key.EndsWith("|uç") Then
                    If Not (okf AndAlso okm) Then okEnd = False
                    If w > worstEnd Then worstEnd = w : worstEndN = kv.Key.Split("|"c)(0)
                Else
                    If Not (okf AndAlso okm) Then okInt = False
                    If w > worstInt Then worstInt = w : worstIntN = kv.Key.Split("|"c)(0)
                End If
            Next
            File.WriteAllText(Path.Combine(outDir, "combo_fe4_" & tag & "_" & label & ".csv"), cmbCsv.ToString(), New UTF8Encoding(True))
            Gate("V2b-COMBO-FE4", label, "kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM", "maks bağıl fark %" & F(worstEnd, "F5") & " (" & worstEndN & ")", "≤ %0,1", If(okEnd, "GEÇTİ", "KALDI"), "tag " & tag & "; FEM = Σ çarpan × FemCore istasyon kuvveti; ara istasyonlar BİLGİ: maks %" & F(worstInt, "F5") & " (" & worstIntN & ") " & If(okInt, "≤ %0,1", "> %0,1"))
            'program kolon eğrileri
            Dim cvx As New Dictionary(Of String, ColumnDesign.ColCurve), cvy As New Dictionary(Of String, ColumnDesign.ColCurve)
            For Each g In fr.ColumnGroups
                Dim cd = dz.Columns(g), cres = r.ColRes(g)
                cvx(g) = New ColumnDesign.ColCurve(ColumnDesign.MakeSection(cd.B, cd.H, cd.Fc, cres.NBars, cd.BarDia))
                cvy(g) = New ColumnDesign.ColCurve(ColumnDesign.MakeSection(cd.H, cd.B, cd.Fc, cres.NBars, cd.BarDia, False, True))
            Next
            Dim colCsv As New StringBuilder, beamCsv As New StringBuilder
            colCsv.AppendLine("design;session;tag;combo;element;group;story;etabs_dcr;prog_dcr;etabs_pmm_combo")
            beamCsv.AppendLine("design;session;tag;combo;element;group;etabs_top_req;etabs_bot_req;etabs_av_s;prov_top;prov_bot;prog_top_nt;prog_bot_nt;prog_top_nt0;prog_bot_nt0;prog_av_s_etabsform;nt_max_N;vu_max_N;vc_N;prov_av_s;etabs_tlng;etabs_ttrn;prog_tu_kNm;prog_phiTth_kNm;prog_t_req;prog_al;prog_atps_req;prog_atps;prog_top_t1;prog_bot_t1;prog_top_t1_nt0;prog_bot_t1_nt0;prog_tors_tot_t1;prog_vreb_t1")
            Dim nColRows As Integer = 0
            For Each cx In cis
                For Each nm In cmbNames : m.DesignConcrete.SetComboStrength(nm, nm = cname(cx)) : Next
                Dim rd As Integer = m.DesignConcrete.StartDesign()
                Dim nI As Integer, fn() As String = Nothing, opt() As Integer = Nothing, loc() As Double = Nothing, pc() As String = Nothing, pa() As Double = Nothing, pr() As Double = Nothing, vc() As String = Nothing, av() As Double = Nothing, vc2() As String = Nothing, av2() As Double = Nothing, es() As String = Nothing, ws() As String = Nothing
                Dim rr1 As Integer = m.DesignConcrete.GetSummaryResultsColumn("All", nI, fn, opt, loc, pc, pa, pr, vc, av, vc2, av2, es, ws, eItemType.Group)
                P("=== tasarım " & cname(cx) & " (" & a.Combos(cx).Name & ") StartDesign ret=" & rd & " kolon satırı " & nI & " ret " & rr1)
                Dim byFrame As New Dictionary(Of String, Double), byCombo As New Dictionary(Of String, String)
                For i As Integer = 0 To nI - 1
                    If opt(i) <> 1 Then Continue For
                    If Not byFrame.ContainsKey(fn(i)) OrElse pr(i) > byFrame(fn(i)) Then byFrame(fn(i)) = pr(i) : byCombo(fn(i)) = pc(i)
                Next
                For ei As Integer = 0 To fm.Elements.Count - 1
                    If Not fr.IsColumn(ei) Then Continue For
                    Dim e = fm.Elements(ei)
                    If Not byFrame.ContainsKey(frames(ei)) Then Continue For
                    Dim cd = dz.Columns(e.Group)
                    Dim pd As Double = ProgColDcr(a, st, ei, cx, cd, cvx(e.Group), cvy(e.Group))
                    colCsv.AppendLine(dname & ";" & label & ";" & tag & ";" & cname(cx) & ";" & e.Name & ";" & e.Group & ";" & e.Story & ";" & byFrame(frames(ei)).ToString("R", ci) & ";" & pd.ToString("R", ci) & ";" & byCombo(frames(ei)))
                    nColRows += 1
                Next
                Dim bc() As String = Nothing, ba() As Double = Nothing, bar() As Double = Nothing, bam() As Double = Nothing, bap() As Double = Nothing
                Dim tc() As String = Nothing, ta() As Double = Nothing, tar() As Double = Nothing, tam() As Double = Nothing, tap() As Double = Nothing
                Dim vcb() As String = Nothing, va() As Double = Nothing, var() As Double = Nothing, vam() As Double = Nothing, vap() As Double = Nothing
                Dim tlc() As String = Nothing, tla() As Double = Nothing, ttc() As String = Nothing, tta() As Double = Nothing, es2() As String = Nothing, ws2() As String = Nothing
                Dim nB As Integer, fnb() As String = Nothing, locb() As Double = Nothing
                Dim rb As Integer = m.DesignConcrete.GetSummaryResultsBeam_2("All", nB, fnb, locb, tc, ta, tar, tam, tap, bc, ba, bar, bam, bap, vcb, va, var, vam, vap, tlc, tla, ttc, tta, es2, ws2, eItemType.Group)
                Dim res As New Dictionary(Of String, BeamRow)
                For i As Integer = 0 To nB - 1
                    If Not res.ContainsKey(fnb(i)) Then res(fnb(i)) = New BeamRow
                    Dim q = res(fnb(i))
                    q.TopReq = Math.Max(q.TopReq, tar(i) * 1.0E6) : q.BotReq = Math.Max(q.BotReq, bar(i) * 1.0E6)
                    q.VArea = Math.Max(q.VArea, va(i) * 1.0E3)
                    q.TLng = Math.Max(q.TLng, tla(i) * 1.0E6) : q.TTrn = Math.Max(q.TTrn, tta(i) * 1.0E3)
                Next
                For ei As Integer = 0 To fm.Elements.Count - 1
                    If fr.IsColumn(ei) Then Continue For
                    Dim e = fm.Elements(ei)
                    If Not res.ContainsKey(frames(ei)) Then Continue For
                    Dim q = res(frames(ei))
                    Dim bd = dz.Beams(e.Group)
                    Dim dd As Double = bd.H - CoverCentroid
                    Dim stt = a.Station(cx)(ei)
                    Dim muT As Double = 0, muB As Double = 0, nt As Double = 0, vmax As Double = 0
                    For Each s2 In stt
                        muT = Math.Max(muT, -s2(5) * 1.0E6) : muB = Math.Max(muB, s2(5) * 1.0E6)
                        nt = Math.Max(nt, s2(0) * 1000.0)
                        vmax = Math.Max(vmax, Math.Abs(s2(1)) * 1000.0)
                    Next
                    Dim bdL = bd
                    Dim req = Function(mu As Double, n As Double) As Double
                                  If mu <= 0.0 Then Return 0.0
                                  Dim v As Double = BeamDesignGravity.RequiredFace(mu, n, bdL.B, bdL.H, dd, bdL.Fc, Nothing, True)
                                  Return If(Double.IsInfinity(v), 1.0E9, v)
                              End Function
                    Dim ag As Double = bd.B * bd.H
                    Dim vc0 As Double = AciBeam.Vc(bd.B, dd, bd.Fc)
                    Dim vcN As Double = vc0 * Math.Max(0.0, 1.0 - nt / (3.5 * ag))
                    Dim avMin As Double = AciBeam.AvMinPerS(bd.B, bd.Fc, FyS)
                    Dim tuCE As Double = 0.0
                    For Each s3 In stt : tuCE = Math.Max(tuCE, Math.Abs(s3(3)) * 1.0E6) : Next
                    Dim tr As TorsionResult = BeamTorsion.Design(bd.B, bd.H, bd.Fc, tuCE)
                    Dim alH As Double = If(tr.Required, 0.5 * tr.Al, 0.0)
                    Dim avStr As Double = Math.Max((vmax / PhiS - vcN) / (FyS * dd), 0.0)      'kesme gereksinimi (Av,min'siz)
                    Dim avMinT As Double = AciBeam.AvMinPerS(bd.B, bd.Fc, FyS)
                    Dim totT1 As Double = If(tr.Required, Math.Max(avStr + 2.0 * tr.AtPerSReq, avMinT), 0.0)        'burulma gerekliyse (Av + 2At)/s (9.6.4.2)
                    Dim vrebT1 As Double = If(tr.Required, Math.Max(avStr, avMinT - 2.0 * tr.AtPerSReq), 0.0)       'ETABS VRebar anlami: Av, toplam siniri saglayacak sekilde artirilir (CFD s.3-50)
                    Dim pAv As Double = If(vmax <= 0.5 * PhiS * vcN, 0.0, Math.Max((vmax / PhiS - vcN) / (FyS * dd), avMin))
                    beamCsv.AppendLine(dname & ";" & label & ";" & tag & ";" & cname(cx) & ";" & e.Name & ";" & e.Group & ";" & q.TopReq.ToString("R", ci) & ";" & q.BotReq.ToString("R", ci) & ";" & q.VArea.ToString("R", ci) & ";" & r.BeamRes(e.Group).AsTop.ToString("R", ci) & ";" & r.BeamRes(e.Group).AsBot.ToString("R", ci) & ";" & req(muT, nt).ToString("R", ci) & ";" & req(muB, nt).ToString("R", ci) & ";" & req(muT, 0.0).ToString("R", ci) & ";" & req(muB, 0.0).ToString("R", ci) & ";" & pAv.ToString("R", ci) & ";" & nt.ToString("R", ci) & ";" & vmax.ToString("R", ci) & ";" & vcN.ToString("R", ci) & ";" & r.BeamShr(e.Group).AvSProvided.ToString("R", ci) & ";" & q.TLng.ToString("R", ci) & ";" & q.TTrn.ToString("R", ci) & ";" & (tuCE / 1.0E6).ToString("R", ci) & ";" & (tr.PhiTth / 1.0E6).ToString("R", ci) & ";" & If(tr.Required, 1, 0) & ";" & tr.Al.ToString("R", ci) & ";" & tr.AtPerSReq.ToString("R", ci) & ";" & tr.AtPerS.ToString("R", ci) & ";" & (req(muT, nt) + alH).ToString("R", ci) & ";" & (req(muB, nt) + alH).ToString("R", ci) & ";" & (req(muT, 0.0) + alH).ToString("R", ci) & ";" & (req(muB, 0.0) + alH).ToString("R", ci) & ";" & totT1.ToString("R", ci) & ";" & vrebT1.ToString("R", ci))
                Next
            Next
            File.WriteAllText(Path.Combine(outDir, "dc_columns_" & tag & "_" & label & ".csv"), colCsv.ToString(), New UTF8Encoding(True))
            File.WriteAllText(Path.Combine(outDir, "dc_beams_" & tag & "_" & label & ".csv"), beamCsv.ToString(), New UTF8Encoding(True))
            P("DC-ÖZET " & tag & " " & label & ": kolon satırı " & nColRows)
        Catch ex As Exception
            P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
        End Try
    End Sub

    Sub DcMode(prob As Ex3Problem, spec As FrameSpec3D, dz As Ex3Design, x() As Integer, dname As String, models As String(), args As String())
        Dim sdc As Integer = Integer.Parse(Program.GetA(args, "sdc", "1"))
        Dim assignFraming As Boolean = Program.GetA(args, "framing", "assign") = "assign"
        Dim tag As String = Program.GetA(args, "tag", dname)
        Dim outDir As String = Program.OutDir
        Dim r As Ex3Result = Ex3Evaluator.Evaluate(spec, dz, New RcCore.PriceSet(), ShearModels.ByName("delta", False), prob.Opts)
        Dim a = r.Analysis
        P("PROGRAM: maliyet " & F(r.Cost.Total, "F0") & " TL, T = " & F(r.T, "G6") & ", kombinasyon " & a.Combos.Count & " (gravite " & a.Combos.Where(Function(c) c.Gross).Count() & ", rüzgâr " & a.Combos.Where(Function(c) Not c.Gross).Count() & "), QMax " & F(r.QMax, "F4") & ", sway (kat,yön) " & r.SwayCount)
        For k As Integer = 1 To spec.NStory
            P("PROGRAM-Q kat " & k & ": QX " & F(r.Stability.QX(k), "F5") & " QY " & F(r.Stability.QY(k), "F5") & " non-sway X " & r.Stability.NonSwayX(k) & " Y " & r.Stability.NonSwayY(k) & " dsX " & F(r.Stability.DeltaSX(k), "F5") & " dsY " & F(r.Stability.DeltaSY(k), "F5"))
        Next
        For Each g In r.ColRes.Keys : P("PROGRAM-KOLON " & g & ": DcrMax " & F(r.ColRes(g).DcrMax, "F4") & " (G " & F(r.ColRes(g).DcrMaxG, "F4") & " W " & F(r.ColRes(g).DcrMaxW, "F4") & ") rho " & F(r.ColRes(g).Rho, "F4") & " NBars " & r.ColRes(g).NBars & " lu " & F(r.ColRes(g).LuMin, "F0") & "-" & F(r.ColRes(g).LuMax, "F0")) : Next
        For Each g In r.BeamRes.Keys : P("PROGRAM-KİRİŞ " & g & ": " & dz.Beams(g).B & " x " & dz.Beams(g).H & " fc " & dz.Beams(g).Fc & " AsTop " & F(r.BeamRes(g).AsTop, "F1") & " AsBot " & F(r.BeamRes(g).AsBot, "F1") & " NtMax " & F(r.BeamRes(g).NtMax, "F0") & " N; Av/s " & F(r.BeamShr(g).AvSProvided, "F5") & " Vu(d) " & F(r.BeamShr(g).Vu, "F0") & " N") : Next
        For Each mdl In models
            DcSession(a, r, dz, spec, dname, mdl = "W", sdc, assignFraming, tag, outDir)
        Next
    End Sub
End Module
