Imports System
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports ETABSv1
Imports FemRcModel

'V3 kolon el hesabi, Adim 0 ETABS turu (V3_HANDCALC_REPORT.md §5-6; on kayit §6 ETABS sonucundan ONCE yazildi).
'TEK dusey kolon (lu = --lu m, varsayilan 1,0; kisa kolon, kl/r < 22; NOT: ETABS kisa kolonda da delta_ns uyguluyor, 2026-12-07 olcumu, V3_HANDCALC_REPORT §6a), taban ankastre, tepe ucunda yerel kuvvet: eksenel P (basinc), M3, M2 (sabit moment).
'ETABS ACI 318-14 kolon tasarimi (cerceve tipi non-sway, K = 1, lu orani 1, SDC --sdc 1); PMM orani GetSummaryResultsColumn'dan (tam hassasiyet) ve PMM tablosundan okunur.
'e_min ETABS tarafindan eklenir (kapatilamaz) - rapor "rol" sutunu bunu isaretler. Tasarim bilgi tablolari dokulur (delta_ns=1 beklentisi DOGRULANAMADI: tablolar bos; PMM kuvvetleri delta_ns buyutmesini gosteriyor, bkz. §6a).
'Kullanim: EtabsColSingle.exe --cases <vaka_csv> --out <dizin> [--work <dizin>] [--ids 1,2,3] [--lu 1.0] [--sdc 1] [--restart 0|1]
Module Program
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    ReadOnly log As New StringBuilder
    Public Args As String() = New String() {}
    Public OutDir As String, WorkDir As String

    Sub P(s As String)
        Console.WriteLine(s) : log.AppendLine(s)
    End Sub
    Sub Chk(ret As Integer, what As String)
        If ret <> 0 Then P("ETABS ERROR ret=" & ret & " in " & what)
    End Sub
    Function F(x As Double, Optional fmt As String = "F4") As String
        Return x.ToString(fmt, ci)
    End Function
    Function GetA(nm As String, def As String) As String
        For i As Integer = 0 To Args.Length - 2
            If Args(i) = "--" & nm Then Return Args(i + 1)
        Next
        Return def
    End Function
    Function Sha(path As String) As String
        Using fs = File.OpenRead(path)
            Using h = System.Security.Cryptography.SHA256.Create()
                Return BitConverter.ToString(h.ComputeHash(fs)).Replace("-", "").ToLowerInvariant()
            End Using
        End Using
    End Function
    Function StartEtabs() As Tuple(Of cOAPI, cSapModel)
        Dim helper As cHelper = New Helper()
        Dim obj As cOAPI = helper.CreateObjectProgID("CSI.ETABS.API.ETABSObject")
        Chk(obj.ApplicationStart(), "ApplicationStart")
        Dim m As cSapModel = obj.SapModel
        Dim ver As String = "", vn As Double = 0
        m.GetVersion(ver, vn)
        P("ETABS version " & ver & " (" & vn.ToString(ci) & ")")
        Return Tuple.Create(obj, m)
    End Function
    Function DisplayTable(m As cSapModel, key As String, ByRef fields() As String) As List(Of String())
        Dim tv As Integer, fi() As String = Nothing, nrec As Integer, td() As String = Nothing
        Dim rows As New List(Of String())
        Dim rt = m.DatabaseTables.GetTableForDisplayArray(key, New String() {""}, "All", tv, fi, nrec, td)
        fields = fi
        If rt <> 0 OrElse td Is Nothing OrElse fi Is Nothing Then Return rows
        For i As Integer = 0 To nrec - 1 : rows.Add(td.Skip(i * fi.Length).Take(fi.Length).ToArray()) : Next
        Return rows
    End Function

    Class CaseRow
        Public Id As Integer, Design As String, Group As String, Section As String, Tag As String, Rol As String
        Public Pk As Double, M3 As Double, M2 As Double
        Public B As Double, H As Double, N As Integer, Dia As Double, Fc As Double
    End Class

    Function ReadCases(path As String, ids As HashSet(Of Integer)) As List(Of CaseRow)
        Dim res As New List(Of CaseRow)
        For Each ln In File.ReadAllLines(path).Skip(1)
            If ln.Trim().Length = 0 Then Continue For
            Dim t = ln.Split(";"c)
            Dim c As New CaseRow
            c.Id = Integer.Parse(t(0), ci) : c.Design = t(1) : c.Group = t(2) : c.Section = t(3) : c.Tag = t(4)
            c.Pk = Double.Parse(t(5), ci) : c.M3 = Double.Parse(t(6), ci) : c.M2 = Double.Parse(t(7), ci)
            c.Rol = If(t.Length > 11, t(11), "")
            'kesit: "300x300 n=4 d=20 fc=40"
            Dim sp = c.Section.Split(" "c)
            Dim dm = sp(0).Split("x"c)
            c.B = Double.Parse(dm(0), ci) : c.H = Double.Parse(dm(1), ci)
            c.N = Integer.Parse(sp(1).Substring(2), ci) : c.Dia = Double.Parse(sp(2).Substring(2), ci) : c.Fc = Double.Parse(sp(3).Substring(3), ci)
            If ids Is Nothing OrElse ids.Contains(c.Id) Then res.Add(c)
        Next
        Return res
    End Function

    Sub RunCase(m As cSapModel, c As CaseRow, lu As Double, sdc As Integer, resCsv As StringBuilder, tabCsv As StringBuilder)
        Dim tag As String = "case" & c.Id
        Dim secName As String = "COL" & c.Id, mat As String = "C" & c.Fc.ToString("0", ci)
        P("=== VAKA " & c.Id & " " & c.Design & " " & c.Group & " " & c.Section & " | " & c.Tag & " | P " & F(c.Pk, "F3") & " M3 " & F(c.M3, "F3") & " M2 " & F(c.M2, "F3") & " lu " & F(lu, "F3") & " m")
        Chk(m.InitializeNewModel(eUnits.kN_m_C), "InitializeNewModel")
        Chk(m.File.NewBlank(), "NewBlank")
        Chk(m.PropMaterial.SetMaterial(mat, eMatType.Concrete), "SetMaterial")
        Chk(m.PropMaterial.SetMPIsotropic(mat, 4700.0 * Math.Sqrt(c.Fc) * 1000.0, 0.2, 0.00001), "SetMPIsotropic")
        Chk(m.PropMaterial.SetWeightAndMass(mat, 1, 0.0), "weight 0")
        Chk(m.PropMaterial.SetOConcrete_1(mat, c.Fc * 1000.0, False, 1.0, 2, 0, 0.002, 0.003, -0.1), "SetOConcrete_1")
        Dim fy As Double = 420.0
        Chk(m.PropMaterial.SetMaterial("R420", eMatType.Rebar), "SetMaterial rebar")
        Chk(m.PropMaterial.SetORebar_1("R420", fy * 1000.0, fy * 1000.0 * 500.0 / 420.0, fy * 1000.0 * 1.1, fy * 1000.0 * 550.0 / 420.0, 1, 0, 0.01, 0.09, -0.1, False), "SetORebar_1")
        'V3 modelleriyle ayni: SetRectangle(ad, malzeme, Depth = h (t3), Width = b (t2)); M3 -> derinlik h (rapor: M3 = u ekseni, derinlik h)
        Chk(m.PropFrame.SetRectangle(secName, mat, c.H / 1000.0, c.B / 1000.0), "SetRectangle")
        Dim nW As Integer, nD As Integer
        ColumnDesign.PerimeterCounts(c.B, c.H, c.N, nW, nD)
        P("   bar deseni: N=" & c.N & " nW(NR3)=" & nW & " nD(NR2)=" & nD & " Ø" & c.Dia.ToString("0", ci))
        Dim ret As Integer = -1, okSize As String = ""
        Dim dS As String = c.Dia.ToString("0", ci)
        For Each rs In {dS, "#" & dS, "Ø" & dS, dS & "mm"}
            For Each ts In {"10", "#10", "Ø10", "10mm"}
                ret = m.PropFrame.SetRebarColumn(secName, "R420", "R420", 1, 1, 0.04, 0, nW, nD, rs, ts, 0.15, 2, 2, False)
                If ret = 0 Then okSize = rs & "/" & ts : Exit For
            Next
            If ret = 0 Then Exit For
        Next
        Chk(ret, "SetRebarColumn")
        P("   boyuna/etriye adi kabul: " & okSize & "; ortu (etriye dis yuzu) 40 mm")
        Dim nm As String = ""
        Chk(m.FrameObj.AddByCoord(0, 0, 0, 0, 0, lu, nm, secName, "COL", "Global"), "AddByCoord")
        Chk(m.FrameObj.SetEndLengthOffset(nm, False, 0.0, 0.0, 0.0), "SetEndLengthOffset")
        Chk(m.FrameObj.SetOutputStations(nm, 2, 0.0, 5), "SetOutputStations")
        Dim p1 As String = "", p2 As String = ""
        m.FrameObj.GetPoints(nm, p1, p2)
        Chk(m.PointObj.SetRestraint(p1, New Boolean() {True, True, True, True, True, True}), "SetRestraint")
        Chk(m.LoadPatterns.Add("LP", eLoadPatternType.Other, 0.0, True), "pattern LP")
        'tepe ucunda (rel. mesafe 1,0) YEREL yuk: dir 1 = eksen 1 (kolon ekseni, yukari +); basinc P => -P; moment tipi 2: dir 3 = M3, dir 2 = M2
        If c.Pk <> 0 Then Chk(m.FrameObj.SetLoadPoint(nm, "LP", 1, 1, 1.0, -c.Pk, "Local", True, False, eItemType.Objects), "SetLoadPoint P")
        If c.M3 <> 0 Then Chk(m.FrameObj.SetLoadPoint(nm, "LP", 2, 3, 1.0, c.M3, "Local", True, False, eItemType.Objects), "SetLoadPoint M3")
        If c.M2 <> 0 Then Chk(m.FrameObj.SetLoadPoint(nm, "LP", 2, 2, 1.0, c.M2, "Local", True, False, eItemType.Objects), "SetLoadPoint M2")
        Chk(m.RespCombo.Add("U1", 0), "combo U1")
        Chk(m.RespCombo.SetCaseList("U1", eCNameType.LoadCase, "LP", 1.0), "U1 LP")
        Chk(m.File.Save(Path.Combine(WorkDir, "col_" & tag & ".edb")), "Save")
        P("   [adim] model kaydedildi; analiz basliyor")
        Chk(m.Analyze.SetRunCaseFlag("Modal", False, False), "run flag Modal off")
        Chk(m.Analyze.RunAnalysis(), "RunAnalysis")
        P("   [adim] analiz bitti")
        'uc kuvvetleri geri okuma (girilen = okunan kontrolu)
        m.Results.Setup.DeselectAllCasesAndCombosForOutput()
        Chk(m.Results.Setup.SetComboSelectedForOutput("U1", True), "select U1")
        Dim nf As Integer, obj() As String = Nothing, os() As Double = Nothing, el() As String = Nothing, es() As Double = Nothing, lc() As String = Nothing, stp() As String = Nothing, sn() As Double = Nothing
        Dim pP() As Double = Nothing, v2() As Double = Nothing, v3() As Double = Nothing, tt() As Double = Nothing, mm2() As Double = Nothing, mm3() As Double = Nothing
        Dim rf = m.Results.FrameForce(nm, eItemTypeElm.ObjectElm, nf, obj, os, el, es, lc, stp, sn, pP, v2, v3, tt, mm2, mm3)
        Dim fMin As String = "", fMax As String = ""
        If rf = 0 AndAlso nf > 0 Then
            For i As Integer = 0 To nf - 1
                P("   FEM-KUVVET pos " & F(os(i), "F3") & " P " & F(pP(i), "F4") & " V2 " & F(v2(i), "F4") & " V3 " & F(v3(i), "F4") & " T " & F(tt(i), "F4") & " M2 " & F(mm2(i), "F4") & " M3 " & F(mm3(i), "F4"))
            Next
            fMax = F(pP(0), "F4") & "|" & F(mm2(0), "F4") & "|" & F(mm3(0), "F4") & "|" & F(pP(nf - 1), "F4") & "|" & F(mm2(nf - 1), "F4") & "|" & F(mm3(nf - 1), "F4")
        End If
        P("   [adim] SetCode")
        Chk(m.DesignConcrete.SetCode("ACI 318-14"), "SetCode")
        Chk(m.DesignConcrete.ACI318_14.SetPreference(5, CDbl(sdc)), "SetPreference SDC")
        'V3 ile ayni overwrite: cerceve tipi non-sway (4), K = 1, lu orani = 1 (lu = eleman boyu)
        For Each it In New Tuple(Of Integer, Double)() {Tuple.Create(1, 4.0), Tuple.Create(3, 1.0), Tuple.Create(4, 1.0), Tuple.Create(5, 1.0), Tuple.Create(6, 1.0)}
            Chk(m.DesignConcrete.ACI318_14.SetOverwrite(nm, it.Item1, it.Item2, eItemType.Objects), "SetOverwrite " & it.Item1)
            Dim back As Double, pd As Boolean
            m.DesignConcrete.ACI318_14.GetOverwrite(nm, it.Item1, back, pd)
            If Math.Abs(back - it.Item2) > 1.0E-9 Then P("   ATAMA-FARKI overwrite " & it.Item1 & " atanan " & it.Item2 & " okunan " & back)
        Next
        Dim n0 As Integer, cn0() As String = Nothing
        m.RespCombo.GetNameList(n0, cn0)
        For Each cnm In cn0 : m.DesignConcrete.SetComboStrength(cnm, cnm = "U1") : Next
        P("   [adim] StartDesign basliyor")
        Dim rd As Integer = m.DesignConcrete.StartDesign()
        P("   StartDesign ret " & rd & "; kombinasyonlar: " & String.Join(",", cn0))
        Dim nI As Integer, fn() As String = Nothing, opt() As Integer = Nothing, loc() As Double = Nothing, pc() As String = Nothing, pa() As Double = Nothing, pr() As Double = Nothing, vc() As String = Nothing, av() As Double = Nothing, vc2() As String = Nothing, av2() As Double = Nothing, es2() As String = Nothing, ws() As String = Nothing
        Dim rr1 As Integer = m.DesignConcrete.GetSummaryResultsColumn(nm, nI, fn, opt, loc, pc, pa, pr, vc, av, vc2, av2, es2, ws, eItemType.Objects)
        Dim ratio As String = "ANALİZ ÇALIŞTIRILAMADI", pmmc As String = "", locS As String = "", areaS As String = ""
        If rr1 = 0 AndAlso nI > 0 Then
            Dim bi As Integer = 0
            For i As Integer = 1 To nI - 1
                If pr(i) > pr(bi) Then bi = i
            Next
            ratio = pr(bi).ToString("R", ci) : pmmc = pc(bi) : locS = F(loc(bi), "F4") : areaS = F(pa(bi) * 1.0E6, "F2")
            P("   ETABS-OZET ratio " & ratio & " (F5 " & F(pr(bi), "F5") & ") combo " & pmmc & " loc " & locS & " PMMarea mm2 " & areaS & " err[" & es2(bi) & "] warn[" & ws(bi) & "]")
        Else
            P("   GetSummaryResultsColumn ret " & rr1 & " n " & nI)
        End If
        For Each key In {"Concrete Column PMM Envelope - ACI 318-14", "Concrete Column Design Information - ACI 318-14", "Concrete Column Overwrites - ACI 318-14", "Concrete Column Summary - ACI 318-14", "Concrete Column Shear Envelope - ACI 318-14"}
            Dim fl() As String = Nothing
            Dim rows = DisplayTable(m, key, fl)
            If fl Is Nothing OrElse rows.Count = 0 Then P("   TABLO " & key & ": okunamadi/bos") : Continue For
            P("   TABLO " & key & " kayit " & rows.Count & " alanlar=" & String.Join("|", fl))
            For Each rw In rows.Take(40)
                P("      " & String.Join("|", rw))
                tabCsv.AppendLine(c.Id & ";" & key & ";" & String.Join("|", fl) & ";" & String.Join("|", rw))
            Next
        Next
        resCsv.AppendLine(String.Join(";", {c.Id.ToString(ci), c.Design, c.Group, c.Section, c.Tag, c.Rol, F(c.Pk, "F4"), F(c.M3, "F4"), F(c.M2, "F4"), F(lu, "F3"), ratio, pmmc, locS, areaS, fMax}))
    End Sub

    Function Main(argv As String()) As Integer
        Args = argv
        Dim casesPath As String = GetA("cases", "")
        OutDir = GetA("out", Path.Combine(Directory.GetCurrentDirectory(), "out_colsingle"))
        WorkDir = GetA("work", "C:/etabs_colsingle")
        Directory.CreateDirectory(OutDir) : Directory.CreateDirectory(WorkDir)
        Dim lu As Double = Double.Parse(GetA("lu", "1.0"), ci)
        Dim sdc As Integer = Integer.Parse(GetA("sdc", "1"), ci)
        Dim restart As Boolean = GetA("restart", "0") = "1"
        Dim ids As HashSet(Of Integer) = Nothing
        Dim ia As String = GetA("ids", "")
        If ia <> "" Then ids = New HashSet(Of Integer)(ia.Split(","c).Select(Function(s) Integer.Parse(s.Trim(), ci)))
        If casesPath = "" OrElse Not File.Exists(casesPath) Then P("HATA: --cases dosyasi yok: " & casesPath) : Return 2
        P("EtabsColSingle " & DateTime.UtcNow.ToString("s") & "Z; lu " & F(lu, "F3") & " m; SDC " & sdc & "; yeniden baslatma " & restart)
        P("EtabsColSingle.exe SHA-256 " & Sha(System.Reflection.Assembly.GetExecutingAssembly().Location))
        P("Vaka dosyasi SHA-256 " & Sha(casesPath) & " (" & New FileInfo(casesPath).Length & " bayt)")
        For Each ef In {"C:\Program Files\Computers and Structures\ETABS 22\ETABS.exe", "C:\Program Files\Computers and Structures\ETABS 22\ETABSv1.dll"}
            If File.Exists(ef) Then P("ETABS-DOSYA SHA-256 " & Sha(ef) & " " & Path.GetFileName(ef) & " " & FileVersionInfo.GetVersionInfo(ef).FileVersion)
        Next
        Dim cases = ReadCases(casesPath, ids)
        P("vaka sayisi " & cases.Count)
        Dim resCsv As New StringBuilder, tabCsv As New StringBuilder
        resCsv.AppendLine("id;design;group;section;case;rol;P_kN;M3_kNm;M2_kNm;lu_m;etabs_ratio_R;pmm_combo;location_m;pmm_area_mm2;fem_kuvvet_ilk_son(P|M2|M3|P|M2|M3)")
        Dim se = StartEtabs()
        Dim obj = se.Item1, m = se.Item2
        Dim k As Integer = 0
        Try
            For Each c In cases
                Try
                    RunCase(m, c, lu, sdc, resCsv, tabCsv)
                Catch ex As Exception
                    P("EXCEPTION vaka " & c.Id & " " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
                    resCsv.AppendLine(String.Join(";", {c.Id.ToString(ci), c.Design, c.Group, c.Section, c.Tag, c.Rol, F(c.Pk, "F4"), F(c.M3, "F4"), F(c.M2, "F4"), F(lu, "F3"), "ANALİZ ÇALIŞTIRILAMADI", "", "", "", ""}))
                End Try
                k += 1
                File.WriteAllText(Path.Combine(OutDir, "etabs_single_col_results.csv"), resCsv.ToString(), New UTF8Encoding(True))
                File.WriteAllText(Path.Combine(OutDir, "etabs_single_col_tables.csv"), tabCsv.ToString(), New UTF8Encoding(True))
                File.WriteAllText(Path.Combine(OutDir, "console_colsingle.txt"), log.ToString(), Encoding.UTF8)
                If restart AndAlso k < cases.Count Then
                    Try : obj.ApplicationExit(False) : Catch : End Try
                    se = StartEtabs() : obj = se.Item1 : m = se.Item2
                End If
            Next
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
        End Try
        P("BITTI: " & k & " vaka")
        File.WriteAllText(Path.Combine(OutDir, "console_colsingle.txt"), log.ToString(), Encoding.UTF8)
        Return 0
    End Function
End Module
