Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports ETABSv1
Imports FemCore
Imports FemRcModel
Imports Ex3Model

'Ö3 WP-6 (EX3_SPEC v0.5 §18): ETABS 22 OAPI ile 3B Ö3 modelinin kurulması (V1) ve FEM (Ex3Model / FemCore) <-> ETABS statik/modal tutarlılığı (V2-a).
'Yapı: Ö1 EtabsEx1_V3fix şablonu (model kurma, yük aktarımı, FrameForce / JointDispl / BaseReact okuma); Ex3Model.dll salt-okunur dosya referansı.
'İki model dosyası (O-1): G = brüt (değiştirici 1,0), W = çatlamış (kolon 0,70, kiriş 0,35 I22/I33). Aynı 15 yük deseni her iki modelde analiz edilir; kapılar
'04_Results/ex3/v2a/GATES_FROZEN.md (koşudan önce donduruldu). D/C ve As kapıları (CD1-3, B1-2) bu turda YOK. Kullanım:
'  EtabsEx3.exe --design=mid|big|min [--x=a,b,...] --out=<dizin> [--work=<dizin>] [--models=G,W]
Module Program
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    ReadOnly log As New StringBuilder
    ReadOnly gateCsv As New StringBuilder
    Dim OutDir As String

    Sub P(s As String)
        Console.WriteLine(s) : log.AppendLine(s)
    End Sub

    Sub Chk(ret As Integer, what As String)
        If ret <> 0 Then P("ETABS ERROR ret=" & ret & " in " & what)
    End Sub

    Function F(x As Double, Optional fmt As String = "F4") As String
        Return x.ToString(fmt, ci)
    End Function

    'Kapı satırı: GATE|id|model|item|measured|threshold|status|detail   (status: GEÇTİ / KALDI / BİLGİ)
    Sub Gate(id As String, model As String, item As String, measured As String, thr As String, status As String, detail As String)
        Dim line As String = "GATE|" & id & "-J|" & model & "|" & item & "|" & measured & "|" & thr & "|" & status & "|" & detail
        P(line) : gateCsv.AppendLine(line)
    End Sub

    Function St(ok As Boolean) As String
        Return If(ok, "GEÇTİ", "KALDI")
    End Function

    Function DesignX(name As String) As Integer()
        Select Case name
            Case "mid" : Return {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1}
            Case "big" : Return {6, 4, 5, 4, 3, 3, 3, 3, 3, 3, 0, 1}
            Case "min" : Return {0, 2, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0}
            Case "ort" : Return {3, 1, 2, 3, 0, 2, 1, 3, 2, 0, 1, 2}      'yönelim testi: kolon X ≠ Y (C1 250x350, C2 300x400, C3 350x250), kiriş fc 40, kolon fc 35
        End Select
        Throw New ArgumentException("design " & name)
    End Function

    Function GetA(args As String(), nm As String, def As String) As String
        For Each a In args
            If a.StartsWith("--" & nm & "=") Then Return a.Substring(nm.Length + 3)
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

    '----------------------------------------------------------------------------------------------------------------------------------
    Sub BuildEtabs(m As cSapModel, fm As FrameModel3D, cracked As Boolean, pts As Dictionary(Of Integer, String), frames As Dictionary(Of Integer, String))
        Dim sp = fm.Spec
        Dim model = fm.Model
        Chk(m.InitializeNewModel(eUnits.kN_m_C), "InitializeNewModel")
        Chk(m.File.NewGridOnly(sp.NStory, sp.StoryH, sp.StoryH, sp.NxBays + 1, sp.NyBays + 1, sp.Lx, sp.Ly), "NewGridOnly")
        Dim mats As New HashSet(Of String)
        For Each s In model.Sections
            If mats.Add(s.MaterialName) Then
                Dim fc As Double = Double.Parse(s.MaterialName.Substring(1), ci)
                Chk(m.PropMaterial.SetMaterial(s.MaterialName, eMatType.Concrete), "SetMaterial " & s.MaterialName)
                Chk(m.PropMaterial.SetMPIsotropic(s.MaterialName, s.E, 0.2, 0.00001), "SetMPIsotropic")
                Chk(m.PropMaterial.SetWeightAndMass(s.MaterialName, 1, s.UnitWeight), "SetWeightAndMass w")
                Chk(m.PropMaterial.SetWeightAndMass(s.MaterialName, 2, s.UnitMass), "SetWeightAndMass m")
                Chk(m.PropMaterial.SetOConcrete_1(s.MaterialName, fc * 1000.0, False, 1.0, 2, 0, 0.002, 0.003, -0.1), "SetOConcrete_1 " & s.MaterialName)
            End If
            Chk(m.PropFrame.SetRectangle(s.Name, s.MaterialName, s.Depth, s.Width), "SetRectangle " & s.Name)       'T3 = Depth (yerel 2 doğrultusu), T2 = Width (yerel 3)
        Next
        For Each pt In model.Patterns
            Dim typ As eLoadPatternType = eLoadPatternType.Live
            If pt.Name = "SW" OrElse pt.Name.StartsWith("G") Then typ = eLoadPatternType.Dead
            If pt.Name = "WX" OrElse pt.Name = "WY" Then typ = eLoadPatternType.Wind
            If pt.Name = "HX" OrElse pt.Name = "HY" Then typ = eLoadPatternType.Other
            Chk(m.LoadPatterns.Add(pt.Name, typ, pt.SelfWeightMultiplier, True), "LoadPatterns.Add " & pt.Name)
        Next
        For ei As Integer = 0 To model.Elements.Count - 1
            Dim e = model.Elements(ei)
            Dim a = model.Nodes(e.NI), b = model.Nodes(e.NJ)
            Dim nm As String = ""
            Chk(m.FrameObj.AddByCoord(a.X, a.Y, a.Z, b.X, b.Y, b.Z, nm, e.Section.Name, e.Name, "Global"), "AddByCoord " & e.Name)
            frames(ei) = nm
            Dim p1 As String = "", p2 As String = ""
            Chk(m.FrameObj.GetPoints(nm, p1, p2), "GetPoints")
            pts(e.NI) = p1 : pts(e.NJ) = p2
            Chk(m.FrameObj.SetEndLengthOffset(nm, False, 0.0, 0.0, 0.0), "SetEndLengthOffset " & nm)     'O-3: rijit uç bölgesi yok
            Chk(m.FrameObj.SetOutputStations(nm, 2, 0.0, If(fm.IsColumn(ei), 5, 9)), "SetOutputStations " & nm)
        Next
        For d As Integer = 0 To model.DiaphragmCount - 1
            Chk(m.Diaphragm.SetDiaphragm("D" & (d + 1), False), "SetDiaphragm D" & (d + 1))
        Next
        For ni As Integer = 0 To model.Nodes.Count - 1
            Dim n = model.Nodes(ni)
            If Not pts.ContainsKey(ni) Then Continue For
            If n.Restraint(0) Then
                Dim r() As Boolean = {True, True, True, True, True, True}
                Chk(m.PointObj.SetRestraint(pts(ni), r), "SetRestraint")
            End If
            If n.Diaphragm >= 0 Then Chk(m.PointObj.SetDiaphragm(pts(ni), eDiaphragmOption.DefinedDiaphragm, "D" & (n.Diaphragm + 1)), "PointObj.SetDiaphragm")
        Next
        For Each pt In model.Patterns
            For Each dl In pt.DistLoads
                Chk(m.FrameObj.SetLoadDistributed(frames(dl.Element), pt.Name, 1, dl.Dir, dl.D1, dl.D2, dl.V1, dl.V2, If(dl.IsGlobal, "Global", "Local"), dl.Relative, False), "SetLoadDistributed " & pt.Name)
            Next
            For Each nl In pt.NodalLoads
                Dim fv() As Double = {nl.F(0), nl.F(1), nl.F(2), nl.F(3), nl.F(4), nl.F(5)}
                Chk(m.PointObj.SetLoadForce(pts(nl.Node), pt.Name, fv, False, "Global", 0), "SetLoadForce " & pt.Name)
            Next
            If pt.PointLoads.Count > 0 Then P("WARNING pattern " & pt.Name & " has element point loads (not exported)")
        Next
        If cracked Then
            For Each s In model.Sections
                Dim mod8() As Double = CType(s.Modifier.Clone(), Double())
                Chk(m.PropFrame.SetModifiers(s.Name, mod8), "SetModifiers " & s.Name)
            Next
        End If
        'kütle kaynağı: öz kütle + G1 + G2 (çarpan 1), yalnız yanal; modal durum 6 mod (FEM: kütle DOF sayısı = 6)
        Dim keys() As String = {"Name", "IsDefault", "IncLateral", "IncVertical", "LumpMass", "SourceSelf", "SourceAdded", "SourceLoads", "LoadPattern", "Multiplier"}
        Dim data() As String = {
            "MsSrc1", "Yes", "Yes", "No", "Yes", "Yes", "No", "Yes", "G1", "1",
            "MsSrc1", "", "", "", "", "", "", "", "G2", "1"}
        Dim ver As Integer = 0
        Chk(m.DatabaseTables.SetTableForEditingArray("Mass Source Definition", ver, keys, 2, data), "Mass Source table")
        Dim nf As Integer, nInfo As Integer, nw As Integer, ne As Integer, lg As String = ""
        Chk(m.DatabaseTables.ApplyEditedTables(True, nf, ne, nw, nInfo, lg), "ApplyEditedTables")
        P("tables applied: fatal=" & nf & " errors=" & ne & " warnings=" & nw)
        If nf + ne > 0 Then P(lg)
        Chk(m.LoadCases.ModalEigen.SetNumberModes("Modal", 6, 1), "SetNumberModes")
    End Sub

    Class Stn
        Public Pos As New List(Of Double)
        Public V As New List(Of Double())       'P, V2, V3, T, M2, M3
    End Class

    'tek çerçeve için tüm seçili durumların istasyon kuvvetleri
    Function GetFrameForces(m As cSapModel, frame As String) As Dictionary(Of String, Stn)
        Dim n As Integer, obj() As String = Nothing, os() As Double = Nothing, el() As String = Nothing, es() As Double = Nothing, lc() As String = Nothing, stp() As String = Nothing, sn() As Double = Nothing
        Dim pP() As Double = Nothing, v2() As Double = Nothing, v3() As Double = Nothing, t() As Double = Nothing, m2() As Double = Nothing, m3() As Double = Nothing
        Dim r = m.Results.FrameForce(frame, eItemTypeElm.ObjectElm, n, obj, os, el, es, lc, stp, sn, pP, v2, v3, t, m2, m3)
        Dim d As New Dictionary(Of String, Stn)
        If r <> 0 Then P("FrameForce ret=" & r & " frame " & frame) : Return d
        For i As Integer = 0 To n - 1
            If Not d.ContainsKey(lc(i)) Then d(lc(i)) = New Stn
            d(lc(i)).Pos.Add(os(i)) : d(lc(i)).V.Add({pP(i), v2(i), v3(i), t(i), m2(i), m3(i)})
        Next
        Return d
    End Function

    Class Rel
        Public Ref, Diff As Double
        Public Ok As Boolean
        Public Pct As Double
        Public Note As String
    End Class

    'bağıl ölçüt (GATES_FROZEN): ref >= floor -> diff/ref <= thr; ref < floor -> mutlak fark <= absTol
    Function Judge(ref As Double, diff As Double, thr As Double, floorRef As Double, absTol As Double) As Rel
        Dim r As New Rel With {.Ref = ref, .Diff = diff}
        If ref >= floorRef Then
            r.Pct = 100.0 * diff / ref : r.Ok = diff <= thr * ref : r.Note = "bağıl"
        Else
            r.Pct = 0.0 : r.Ok = diff <= absTol : r.Note = "ref ≈ 0 (mutlak)"
        End If
        Return r
    End Function

    '----------------------------------------------------------------------------------------------------------------------------------
    Sub RunSession(a As Analysis3D, spec As FrameSpec3D, dz As Ex3Design, cracked As Boolean, label As String, workDir As String)
        Dim helper As cHelper = New Helper()
        Dim obj As cOAPI = helper.CreateObjectProgID("CSI.ETABS.API.ETABSObject")
        Chk(obj.ApplicationStart(), "ApplicationStart")
        Dim m As cSapModel = obj.SapModel
        Dim ver As String = "", vn As Double = 0
        m.GetVersion(ver, vn)
        P("ETABS version " & ver & " (" & vn.ToString(ci) & "), model " & label & If(cracked, " ÇATLAMIŞ (kolon 0,70 / kiriş 0,35)", " BRÜT (1,0)"))
        Try
            Dim pts As New Dictionary(Of Integer, String), frames As New Dictionary(Of Integer, String)
            Dim fr As FrameModel3D = If(cracked, a.CrackFrame, a.GrossFrame)
            Dim fs As FemStatic = If(cracked, a.FsC, a.FsG)
            Dim R = If(cracked, a.RC, a.RG)
            Dim fm = fr.Model
            BuildEtabs(m, fr, cracked, pts, frames)
            Dim npre As Integer, pnpre() As String = Nothing
            m.PointObj.GetNameList(npre, pnpre)
            P("TANI: analizden ÖNCE ETABS nokta sayısı = " & npre & " (kapı satırı analizden sonra ölçülür)")
            Directory.CreateDirectory(workDir)
            Dim edb As String = Path.Combine(workDir, "ex3_v2a_" & label & ".edb")
            Chk(m.File.Save(edb), "Save")
            Chk(m.Analyze.RunAnalysis(), "RunAnalysis")
            m.Results.Setup.DeselectAllCasesAndCombosForOutput()
            Dim patNames As List(Of String) = fm.Patterns.Select(Function(p) p.Name).ToList()
            For Each c In patNames : Chk(m.Results.Setup.SetCaseSelectedForOutput(c, True), "select " & c) : Next
            Chk(m.Results.Setup.SetCaseSelectedForOutput("Modal", True), "select Modal")
            P("--- " & label & ": " & patNames.Count & " desen: " & String.Join(",", patNames))

            '================= V1 =================
            Dim adof(5) As Boolean
            m.Analyze.GetActiveDOF(adof)
            P("ACTIVE DOF (UX,UY,UZ,RX,RY,RZ) = " & String.Join(",", adof.Select(Function(b) b.ToString())))
            Gate("V1-DOF", label, "GetActiveDOF altısı True", String.Join(",", adof.Select(Function(b) If(b, "T", "F"))), "altısı True", St(adof.All(Function(b) b)), "ETABS-DOĞRUDAN")
            Dim npt As Integer, pn() As String = Nothing, nfr As Integer, fnm() As String = Nothing
            m.PointObj.GetNameList(npt, pn) : m.FrameObj.GetNameList(nfr, fnm)
            Dim maxCo As Double = 0.0
            For ei As Integer = 0 To fm.Elements.Count - 1
                Dim e = fm.Elements(ei)
                For Each pair In {Tuple.Create(e.NI, 0), Tuple.Create(e.NJ, 1)}
                    Dim x, y, z As Double
                    m.PointObj.GetCoordCartesian(pts(pair.Item1), x, y, z)
                    Dim nd = fm.Nodes(pair.Item1)
                    maxCo = Math.Max(maxCo, Math.Max(Math.Abs(x - nd.X), Math.Max(Math.Abs(y - nd.Y), Math.Abs(z - nd.Z))))
                Next
            Next
            For ei As Integer = 0 To fm.Elements.Count - 1
                Dim q1 As String = "", q2 As String = ""
                m.FrameObj.GetPoints(frames(ei), q1, q2)
                Dim xa, ya, za, xb, yb, zb As Double
                m.PointObj.GetCoordCartesian(q1, xa, ya, za) : m.PointObj.GetCoordCartesian(q2, xb, yb, zb)
                If (Math.Abs(xa - 6.0) < 0.001 AndAlso Math.Abs(ya - 5.0) < 0.001) OrElse (Math.Abs(xb - 6.0) < 0.001 AndAlso Math.Abs(yb - 5.0) < 0.001) Then P("CENTER-NODE frame " & frames(ei) & " (" & fm.Elements(ei).Name & ") pts " & q1 & "-" & q2)
            Next
            Dim used As New HashSet(Of String)(pts.Values)
            For Each pnm In pn
                If Not used.Contains(pnm) Then
                    Dim ex, ey, ez As Double
                    m.PointObj.GetCoordCartesian(pnm, ex, ey, ez)
                    P("EXTRA POINT (frame ucu degil) " & pnm & " (" & F(ex, "F3") & "," & F(ey, "F3") & "," & F(ez, "F3") & ")")
                End If
            Next
            Gate("V1-GEO", label, "nokta/çerçeve sayısı ve uç koordinatları", npt & " nokta, " & nfr & " çerçeve; maks koordinat farkı " & maxCo.ToString("E2", ci) & " m", "27/42; ≤ 1e-6 m", St(npt = 27 AndAlso nfr = 42 AndAlso maxCo <= 0.000001), "FEM " & fm.Nodes.Count & " düğüm / " & fm.Elements.Count & " eleman")
            Dim maxDim As Double = 0.0, maxI As Double = 0.0, maxCos As Double = 0.0
            Dim orient As New List(Of String)
            Dim colOk As Boolean = True
            For ei As Integer = 0 To fm.Elements.Count - 1
                Dim e = fm.Elements(ei)
                Dim prop As String = "", sa As String = ""
                m.FrameObj.GetSection(frames(ei), prop, sa)
                Dim fnm2 As String = "", mp As String = "", t3, t2 As Double, col As Integer, nt As String = "", gd As String = ""
                m.PropFrame.GetRectangle(prop, fnm2, mp, t3, t2, col, nt, gd)
                Dim area, as2, as3, tor, i22, i33, s22, s33, z22, z33, r22, r33 As Double
                m.PropFrame.GetSectProps(prop, area, as2, as3, tor, i22, i33, s22, s33, z22, z33, r22, r33)
                maxDim = Math.Max(maxDim, Math.Max(Math.Abs(t3 - e.Section.Depth), Math.Abs(t2 - e.Section.Width)))
                maxI = Math.Max(maxI, Math.Max(Math.Abs(i33 / e.Section.I33 - 1.0), Math.Abs(i22 / e.Section.I22 - 1.0)))
                Dim tm(8) As Double
                m.FrameObj.GetTransformationMatrix(frames(ei), tm, True)
                For k As Integer = 0 To 2
                    For c As Integer = 0 To 2
                        maxCos = Math.Max(maxCos, Math.Abs(tm(3 * c + k) - e.Axes(k, c)))
                    Next
                Next
                If fr.IsColumn(ei) Then
                    Dim exX As Double = t3 * Math.Abs(tm(1)) + t2 * Math.Abs(tm(2)), exY As Double = t3 * Math.Abs(tm(4)) + t2 * Math.Abs(tm(5))
                    Dim cd = dz.Columns(e.Group)         'B = Y boyutu, H = X boyutu (mm)
                    Dim ok As Boolean = Math.Abs(exX * 1000.0 - cd.H) < 0.000001 AndAlso Math.Abs(exY * 1000.0 - cd.B) < 0.000001
                    If Not ok Then colOk = False
                    Dim ln As String = e.Group & ": ETABS X " & F(exX * 1000.0, "F1") & " x Y " & F(exY * 1000.0, "F1") & " mm; beklenen X " & F(cd.H, "F0") & " x Y " & F(cd.B, "F0")
                    If Not orient.Contains(ln) Then orient.Add(ln)
                End If
            Next
            For Each o In orient : P("ORIENT " & o) : Next
            Gate("V1-SEC", label, "kesit boyutu (T3/T2) ↔ FEM", "maks fark " & maxDim.ToString("E2", ci) & " m", "≤ 1e-9 m", St(maxDim <= 0.000000001), "42 çerçeve")
            Gate("V1-SEC", label, "I33, I22 (GetSectProps) ↔ FEM", "maks bağıl fark " & maxI.ToString("E2", ci), "≤ 1e-4", St(maxI <= 0.0001), "42 çerçeve")
            Gate("V1-SEC", label, "yönlendirme kosinüsleri (yerel 1, 2, 3) ↔ FEM Axes", "maks fark " & maxCos.ToString("E2", ci), "≤ 1e-6", St(maxCos <= 0.000001), "42 çerçeve")
            Gate("V1-SEC", label, "kolon yönelimi (X boyutu, Y boyutu) ↔ tasarım", String.Join("; ", orient), "eşit", St(colOk), "yerel 2 = X; X boyutu = Depth (Ex3_AXES)")
            Dim diaOk As Boolean = True, resOk As Boolean = True, nDia As Integer = 0, nRes As Integer = 0
            For ni As Integer = 0 To fm.Nodes.Count - 1
                If Not pts.ContainsKey(ni) Then Continue For
                Dim n = fm.Nodes(ni)
                Dim opt As eDiaphragmOption = eDiaphragmOption.Disconnect, dname As String = ""
                m.PointObj.GetDiaphragm(pts(ni), opt, dname)
                Dim expD As String = If(n.Diaphragm >= 0, "D" & (n.Diaphragm + 1), "")
                Dim gotD As String = If(opt = eDiaphragmOption.DefinedDiaphragm, dname, "")
                If gotD <> expD Then diaOk = False
                If n.Diaphragm >= 0 Then nDia += 1
                Dim rs(5) As Boolean
                m.PointObj.GetRestraint(pts(ni), rs)
                For k As Integer = 0 To 5
                    If rs(k) <> n.Restraint(k) Then resOk = False
                Next
                If n.Restraint(0) Then nRes += 1
            Next
            Dim semi As Boolean = True
            For d As Integer = 1 To fm.DiaphragmCount : m.Diaphragm.GetDiaphragm("D" & d, semi) : If semi Then diaOk = False
            Next
            Gate("V1-DIA", label, "kat diyaframı atamaları (D1, D2 rijit)", nDia & " kat düğümü atanmış; semi-rigid " & semi, "FEM ile eşit", St(diaOk), "taban düğümleri diyaframsız")
            Gate("V1-RES", label, "mesnet (9 taban düğümü, altı DOF tutulu)", nRes & " mesnet düğümü", "FEM ile eşit", St(resOk), "")

            '================= taban reaksiyonları (V1-LOAD, V2a-G, V2a-FE2) =================
            Dim nr As Integer, lc() As String = Nothing, stp() As String = Nothing, snn() As Double = Nothing, fx() As Double = Nothing, fy() As Double = Nothing, fz() As Double = Nothing, mx() As Double = Nothing, my() As Double = Nothing, mz() As Double = Nothing, gx As Double, gy As Double, gz As Double
            Chk(m.Results.BaseReact(nr, lc, stp, snn, fx, fy, fz, mx, my, mz, gx, gy, gz), "BaseReact")
            'ELLE kapalı form (FemCore'dan bağımsız): SW = gamma x Sum(b h L); panel 6 x 5 = 30 m2; 2 x 2 panel
            Dim swHand As Double = 0.0
            For Each e In fm.Elements
                Dim bm As Double, hm As Double
                If e.Group.StartsWith("C") Then
                    bm = dz.Columns(e.Group).B : hm = dz.Columns(e.Group).H
                Else
                    bm = dz.Beams(e.Group).B : hm = dz.Beams(e.Group).H
                End If
                swHand += spec.ConcreteUnitWeight * bm * hm * 1.0E-6 * e.Length
            Next
            Dim plan As Double = spec.Lx * spec.NxBays * spec.Ly * spec.NyBays
            Dim windX As Double = 0.92 * 3.5 * 10.0 + 1.01 * 1.75 * 10.0, windY As Double = 0.92 * 3.5 * 12.0 + 1.01 * 1.75 * 12.0
            Dim worstLoad As Double = 0.0, worstLoadN As String = "", worstG As Double = 0.0, worstGN As String = "", worstV As Double = 0.0, worstVN As String = ""
            Dim csvBase As New StringBuilder
            csvBase.AppendLine("model;pattern;ETABS Fx;ETABS Fy;ETABS Fz;FEM Fx;FEM Fy;FEM Fz;hand (kapalı form);hand yönü")
            Dim g2Fz As Double = 0
            For i As Integer = 0 To nr - 1
                Dim pi As Integer = fm.PatternIndex(lc(i))
                If pi < 0 Then Continue For
                Dim sf(2) As Double
                For ni As Integer = 0 To fm.Nodes.Count - 1
                    For c As Integer = 0 To 2 : sf(c) += R.Reaction(pi)(ni * 6 + c) : Next
                Next
                Dim hand As Double = Double.NaN, hd As String = "Fz"
                Dim nm As String = lc(i)
                If nm = "SW" Then hand = swHand
                If nm = "G1" Then hand = spec.DeadFloor * plan
                If nm = "G2" Then hand = spec.DeadRoof * plan
                If nm.StartsWith("QP") Then hand = 1.0 * spec.Lx * spec.Ly
                If nm = "WX" Then hand = windX : hd = "Fx"
                If nm = "WY" Then hand = windY : hd = "Fy"
                If nm = "HX" Then hand = 2.0 : hd = "Fx"
                If nm = "HY" Then hand = 2.0 : hd = "Fy"
                Dim eV As Double = If(hd = "Fz", fz(i), If(hd = "Fx", fx(i), fy(i))), fV As Double = If(hd = "Fz", sf(2), If(hd = "Fx", sf(0), sf(1)))
                csvBase.AppendLine(label & ";" & nm & ";" & F(fx(i), "F4") & ";" & F(fy(i), "F4") & ";" & F(fz(i), "F4") & ";" & F(sf(0), "F4") & ";" & F(sf(1), "F4") & ";" & F(sf(2), "F4") & ";" & F(hand, "F4") & ";" & hd)
                Dim dh As Double = Math.Abs(Math.Abs(eV) - hand) / hand
                If dh > worstLoad Then worstLoad = dh : worstLoadN = nm & " " & hd & " ETABS " & F(Math.Abs(eV), "F4") & " elle " & F(hand, "F4")
                Dim dF As Double = Math.Abs(fz(i) - sf(2)) / Math.Max(Math.Abs(sf(2)), 1.0E-12)
                If nm = "SW" OrElse nm.StartsWith("G") OrElse nm.StartsWith("QP") Then
                    If dF > worstG Then worstG = dF : worstGN = nm & " ETABS " & F(fz(i), "F4") & " FEM " & F(sf(2), "F4")
                End If
                If nm = "WX" OrElse nm = "WY" OrElse nm = "HX" OrElse nm = "HY" Then
                    Dim ev2 As Double = If(nm.EndsWith("X"), fx(i), fy(i)), fv2 As Double = If(nm.EndsWith("X"), sf(0), sf(1))
                    Dim dd As Double = Math.Abs(ev2 - fv2) / Math.Abs(fv2)
                    If dd > worstV Then worstV = dd : worstVN = nm & " ETABS " & F(ev2, "F4") & " FEM " & F(fv2, "F4")
                End If
            Next
            File.WriteAllText(Path.Combine(OutDir, "base_reactions_" & label & ".csv"), csvBase.ToString(), Encoding.UTF8)
            Gate("V1-LOAD", label, "taban reaksiyonu ↔ ELLE kapalı form (SW, G1, G2, QPk_f, WX, WY, HX, HY)", "maks bağıl fark %" & F(100.0 * worstLoad, "F5") & " (" & worstLoadN & ")", "≤ %0,1", St(worstLoad <= 0.001), "SW elle = " & F(swHand, "F3") & " kN; rüzgâr ΣFx/ΣFy elle " & F(windX, "F3") & "/" & F(windY, "F3"))
            Gate("V2a-G", label, "ΣFz (SW, G1, G2, QPk_f) ETABS ↔ FEM", "maks bağıl fark %" & F(100.0 * worstG, "F5") & " (" & worstGN & ")", "≤ %0,1", St(worstG <= 0.001), "")
            Gate("V2a-FE2", label, "taban kesmesi (WX Fx, WY Fy, HX, HY) ETABS ↔ FEM", "maks bağıl fark %" & F(100.0 * worstV, "F5") & " (" & worstVN & ")", "≤ %0,1", St(worstV <= 0.001), "statik")

            '================= V2a-FE1 modal =================
            Try
                fm.MassSource.SelfMass = True : fm.MassSource.IncludeVertical = False
                fm.MassSource.Patterns.Clear()
                fm.MassSource.Patterns.Add(New FemTerm With {.Name = "G1", .Factor = 1.0})
                fm.MassSource.Patterns.Add(New FemTerm With {.Name = "G2", .Factor = 1.0})
                Dim fsm As New FemStatic(fm)
                Dim md = fsm.ModalSolve(6)
                Dim np As Integer, lc2() As String = Nothing, st2() As String = Nothing, sn2() As Double = Nothing, per() As Double = Nothing, fq() As Double = Nothing, cf() As Double = Nothing, ev() As Double = Nothing
                Chk(m.Results.ModalPeriod(np, lc2, st2, sn2, per, fq, cf, ev), "ModalPeriod")
                Dim nmod As Integer = Math.Min(np, md.Period.Length)
                Dim worstT As Double = 0.0
                Dim sbm As New StringBuilder
                sbm.AppendLine("model;mod;T ETABS (s);T FEM (s);fark %")
                For i As Integer = 0 To nmod - 1
                    Dim dT As Double = 100.0 * (per(i) - md.Period(i)) / md.Period(i)
                    worstT = Math.Max(worstT, Math.Abs(dT))
                    sbm.AppendLine(label & ";" & (i + 1) & ";" & F(per(i), "F5") & ";" & F(md.Period(i), "F5") & ";" & F(dT, "F4"))
                    P("mod " & (i + 1) & "  T(ETABS) " & F(per(i), "F5") & "  T(FEM) " & F(md.Period(i), "F5") & "  fark " & F(dT, "F4") & " %")
                Next
                P("kütle katılımı FEM (X, Y, toplam kütle t): " & String.Join(" | ", Enumerable.Range(0, Math.Min(3, md.Period.Length)).Select(Function(k) "mod" & (k + 1) & " X " & F(md.MassRatio(k, 0), "F3") & " Y " & F(md.MassRatio(k, 1), "F3"))) & " ; toplam kütle X " & F(md.TotalMass(0), "F4") & " Y " & F(md.TotalMass(1), "F4") & " kN s2/m")
                File.WriteAllText(Path.Combine(OutDir, "modal_" & label & ".csv"), sbm.ToString(), Encoding.UTF8)
                Gate("V2a-FE1", label, "periyotlar (" & nmod & " mod; ETABS " & np & ", FEM " & md.Period.Length & ") ETABS ↔ FEM", "maks |fark| %" & F(worstT, "F4"), "≤ %0,5 (uyarı %0,3)", St(worstT <= 0.5 AndAlso np = md.Period.Length), If(worstT > 0.3, "UYARI > %0,3; ", "") & "T1 ETABS " & F(per(0), "F5") & " s")
            Catch ex As Exception
                Gate("V2a-FE1", label, "periyotlar", "ÖLÇÜLEMEDİ: " & ex.Message, "≤ %0,5", "KALDI", "istisna")
            End Try

            '================= V2a-FE3 yer değiştirmeler =================
            Dim U As New Dictionary(Of String, Double())
            For ni As Integer = 0 To fm.Nodes.Count - 1
                If Not pts.ContainsKey(ni) Then Continue For
                Dim nn As Integer, ob() As String = Nothing, el() As String = Nothing, lcx() As String = Nothing, stx() As String = Nothing, snx() As Double = Nothing, u1() As Double = Nothing, u2() As Double = Nothing, u3() As Double = Nothing, r1() As Double = Nothing, r2() As Double = Nothing, r3() As Double = Nothing
                Chk(m.Results.JointDispl(pts(ni), eItemTypeElm.ObjectElm, nn, ob, el, lcx, stx, snx, u1, u2, u3, r1, r2, r3), "JointDispl")
                For i As Integer = 0 To nn - 1
                    U(lcx(i) & "|" & ni) = {u1(i), u2(i), u3(i), r1(i), r2(i), r3(i)}
                Next
            Next
            Dim sbd As New StringBuilder
            sbd.AppendLine("model;pattern;maks |U| FEM (mm);maks fark (mm);bağıl %;maks |R| FEM (rad);maks fark (rad);bağıl %;not")
            Dim worstU As Double = 0.0, worstUN As String = "", u3ok As Boolean = True
            For Each pname In patNames
                Dim pi As Integer = fm.PatternIndex(pname)
                Dim refT As Double = 0, dfT As Double = 0, refR As Double = 0, dfR As Double = 0
                For ni As Integer = 0 To fm.Nodes.Count - 1
                    If Not U.ContainsKey(pname & "|" & ni) Then Continue For
                    Dim ue = U(pname & "|" & ni)
                    For c As Integer = 0 To 5
                        Dim fv As Double = R.U(pi)(ni * 6 + c)
                        If c < 3 Then
                            refT = Math.Max(refT, Math.Abs(fv)) : dfT = Math.Max(dfT, Math.Abs(ue(c) - fv))
                        Else
                            refR = Math.Max(refR, Math.Abs(fv)) : dfR = Math.Max(dfR, Math.Abs(ue(c) - fv))
                        End If
                    Next
                Next
                Dim jt = Judge(refT, dfT, 0.005, 1.0E-12, 1.0E-12), jr = Judge(refR, dfR, 0.005, 1.0E-12, 1.0E-12)
                sbd.AppendLine(label & ";" & pname & ";" & F(refT * 1000.0, "F6") & ";" & F(dfT * 1000.0, "F8") & ";" & F(jt.Pct, "F5") & ";" & refR.ToString("E4", ci) & ";" & dfR.ToString("E3", ci) & ";" & F(jr.Pct, "F5") & ";" & jt.Note & "/" & jr.Note)
                If Not (jt.Ok AndAlso jr.Ok) Then u3ok = False
                If jt.Pct > worstU Then worstU = jt.Pct : worstUN = pname & " ötelenme"
                If jr.Pct > worstU Then worstU = jr.Pct : worstUN = pname & " dönme"
            Next
            File.WriteAllText(Path.Combine(OutDir, "fe3_displacements_" & label & ".csv"), sbd.ToString(), Encoding.UTF8)
            Gate("V2a-FE3", label, "düğüm yer değiştirmeleri (27 düğüm x 15 desen, U ve R ayrı) ETABS ↔ FEM", "maks bağıl fark %" & F(worstU, "F5") & " (" & worstUN & ")", "≤ %0,5", St(u3ok), "en büyük farkın desen içi en büyük değere oranı")

            '================= V2a-FE4 çubuk kuvvetleri =================
            Dim sbf As New StringBuilder
            sbf.AppendLine("model;pattern;bölüm;maks |F| FEM (kN);maks fark F (kN);bağıl %;maks |M| FEM (kN·m);maks fark M (kN·m);bağıl %;not")
            Dim agg As New Dictionary(Of String, Double())      'pattern|part -> refF, dfF, refM, dfM
            Dim worstEnd As Double = 0.0, worstEndN As String = "", okEnd As Boolean = True
            Dim worstInt As Double = 0.0, worstIntN As String = "", okInt As Boolean = True
            Dim nStationsBeam As Integer = 0, nStationsCol As Integer = 0
            For ei As Integer = 0 To fm.Elements.Count - 1
                Dim ff = GetFrameForces(m, frames(ei))
                For Each pname In patNames
                    If Not ff.ContainsKey(pname) Then Continue For
                    Dim s = ff(pname)
                    Dim xs() As Double = s.Pos.ToArray()
                    Dim fem = fs.StationForces(R, fm.PatternIndex(pname), ei, xs)
                    Dim posMin As Double = xs.Min(), posMax As Double = xs.Max()
                    If pname = patNames(0) Then
                        If fr.IsColumn(ei) Then nStationsCol = Math.Max(nStationsCol, xs.Length) Else nStationsBeam = Math.Max(nStationsBeam, xs.Length)
                    End If
                    For j As Integer = 0 To xs.Length - 1
                        Dim part As String = If(Math.Abs(xs(j) - posMin) < 1.0E-9 OrElse Math.Abs(xs(j) - posMax) < 1.0E-9, "uç", "ara")
                        Dim key As String = pname & "|" & part
                        If Not agg.ContainsKey(key) Then agg(key) = New Double(3) {}
                        Dim ar = agg(key)
                        Dim ev6() As Double = s.V(j)
                        Dim fv6() As Double = {fem(j)(0), fem(j)(1), fem(j)(2), fem(j)(3), -fem(j)(4), fem(j)(5)}        'FEM M2 işareti ETABS'in tersi
                        For k As Integer = 0 To 5
                            If k < 3 Then
                                ar(0) = Math.Max(ar(0), Math.Abs(fv6(k))) : ar(1) = Math.Max(ar(1), Math.Abs(ev6(k) - fv6(k)))
                            Else
                                ar(2) = Math.Max(ar(2), Math.Abs(fv6(k))) : ar(3) = Math.Max(ar(3), Math.Abs(ev6(k) - fv6(k)))
                            End If
                        Next
                    Next
                Next
            Next
            For Each kv In agg.OrderBy(Function(x) x.Key)
                Dim pname As String = kv.Key.Split("|"c)(0), part As String = kv.Key.Split("|"c)(1)
                Dim jf = Judge(kv.Value(0), kv.Value(1), 0.001, 0.01, 0.001), jm = Judge(kv.Value(2), kv.Value(3), 0.001, 0.01, 0.001)
                sbf.AppendLine(label & ";" & pname & ";" & part & ";" & F(kv.Value(0), "F4") & ";" & kv.Value(1).ToString("E3", ci) & ";" & F(jf.Pct, "F5") & ";" & F(kv.Value(2), "F4") & ";" & kv.Value(3).ToString("E3", ci) & ";" & F(jm.Pct, "F5") & ";" & jf.Note & "/" & jm.Note)
                Dim ok As Boolean = jf.Ok AndAlso jm.Ok
                Dim worst As Double = Math.Max(jf.Pct, jm.Pct)
                If part = "uç" Then
                    If Not ok Then okEnd = False
                    If worst > worstEnd Then worstEnd = worst : worstEndN = pname
                Else
                    If Not ok Then okInt = False
                    If worst > worstInt Then worstInt = worst : worstIntN = pname
                End If
            Next
            File.WriteAllText(Path.Combine(OutDir, "fe4_forces_" & label & ".csv"), sbf.ToString(), Encoding.UTF8)
            Gate("V2a-FE4", label, "çubuk uç kuvvetleri (42 eleman x 15 desen; P V2 V3 T M2 M3)", "maks bağıl fark %" & F(worstEnd, "F5") & " (" & worstEndN & ")", "≤ %0,1", St(okEnd), "ETABS M2 = −FEM(StationForces M2) dönüşümü; ilk/son istasyon")
            Gate("V2a-FE4st", label, "ara istasyon kuvvetleri (kiriş " & nStationsBeam & ", kolon " & nStationsCol & " istasyon)", "maks bağıl fark %" & F(worstInt, "F5") & " (" & worstIntN & ")", "≤ %0,1", St(okInt), "ETABS çıkış istasyonlarında")

            '================= C-9 ETABS tarafı notları (kapı değil) =================
            Try
                Chk(m.DesignConcrete.SetCode("ACI 318-14"), "DesignConcrete.SetCode")
                Dim pv As Double
                Dim pnames() As String = {"", "Number of interaction curves", "Number of interaction points", "Consider minimum eccentricity", "Design for B/C capacity ratio", "Seismic design category", "Design system Omega0", "Design system Rho", "Design system Sds", "Consider ICC_ESR 2017", "Phi tension controlled", "Phi compression controlled tied", "Phi compression controlled spiral", "Phi shear", "Phi shear seismic", "Phi shear joint", "Pattern live load factor", "Utilization factor limit"}
                For it As Integer = 1 To 17
                    If m.DesignConcrete.ACI318_14.GetPreference(it, pv) = 0 Then P("C9-PREF " & it & " " & pnames(it) & " = " & pv.ToString(ci))
                Next
                Dim ovn() As String = {"", "Framing type (0 = program determined? see value)", "Live load reduction factor", "Unbraced length ratio major", "Unbraced length ratio minor", "K major", "K minor", "Cm major", "Cm minor", "Db major", "Db minor", "Ds major", "Ds minor", "Consider minimum eccentricity"}
                Dim col0 As Integer = Enumerable.Range(0, fm.Elements.Count).First(Function(k) fr.IsColumn(k)), bm0 As Integer = Enumerable.Range(0, fm.Elements.Count).First(Function(k) Not fr.IsColumn(k))
                For Each ei0 In {col0, bm0}
                    For it As Integer = 1 To 13
                        Dim pd2 As Boolean
                        If m.DesignConcrete.ACI318_14.GetOverwrite(frames(ei0), it, pv, pd2) = 0 Then P("C9-OVERWRITE " & fm.Elements(ei0).Name & " " & it & " " & ovn(it) & " = " & pv.ToString(ci) & If(pd2, " (program determined)", ""))
                    Next
                Next
            Catch ex As Exception
                P("C9 tasarım tercihi okuma istisnası: " & ex.Message)
            End Try
            'J (burulma) ve diğer değiştiriciler: ETABS geri okuma
            For Each s In fm.Sections
                Dim mv() As Double = Nothing
                Dim rr As Integer = m.PropFrame.GetModifiers(s.Name, mv)
                If rr = 0 AndAlso mv IsNot Nothing Then P("C9-MODIFIERS " & label & " " & s.Name & " (A,As2,As3,J,I22,I33,m,w) ETABS = " & String.Join(",", mv.Select(Function(v) v.ToString("G4", ci))) & " | FEM = " & String.Join(",", s.Modifier.Select(Function(v) v.ToString("G4", ci))))
            Next
            Dim lcType As Integer = 0
            Try
                Dim nlOpt As Integer = 0
                P("C9-ANALİZ: yük durumları doğrusal statik (P-Δ ve geometrik doğrusalsızlık tanımlanmadı); ETABS δs = 1 eşlemesi bu turda kullanılmadı")
            Catch
            End Try
        Catch ex As Exception
            P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
        End Try
    End Sub

    Function Main(args As String()) As Integer
        Dim dname As String = GetA(args, "design", "mid")
        OutDir = GetA(args, "out", Path.Combine(Directory.GetCurrentDirectory(), "out_" & dname))
        Dim workDir As String = GetA(args, "work", "C:/etabs_v3_work/ex3_v2a_" & dname)
        Dim xs As String = GetA(args, "x", "")
        Directory.CreateDirectory(OutDir)
        Dim x() As Integer = If(xs = "", DesignX(dname), xs.Split(","c).Select(Function(s) Integer.Parse(s)).ToArray())
        Dim spec As New FrameSpec3D
        Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, Nothing)
        Dim dz As Ex3Design = prob.Decode(x)
        Dim defs = Ex3Evaluator.Defs(dz)
        P("EtabsEx3 V1/V2-a " & DateTime.UtcNow.ToString("s") & "Z; tasarım " & dname & " x=" & String.Join(",", x))
        For Each kv In dz.Columns : P("KOLON " & kv.Key & " X " & kv.Value.H & " x Y " & kv.Value.B & " mm, fc " & kv.Value.Fc) : Next
        For Each kv In dz.Beams : P("KİRİŞ " & kv.Key & " b " & kv.Value.B & " x h " & kv.Value.H & " mm, fc " & kv.Value.Fc) : Next
        P("Ex3Model.dll " & GetType(Ex3Problem).Assembly.Location & " SHA-256 " & Sha(GetType(Ex3Problem).Assembly.Location))
        P("EtabsEx3.exe SHA-256 " & Sha(System.Reflection.Assembly.GetExecutingAssembly().Location))
        Dim a As Analysis3D = Analysis3D.Analyze(spec, defs, False, 0)
        P("FEM analizi tamam: " & a.GrossFrame.Model.Elements.Count & " eleman, " & a.GrossFrame.Model.Patterns.Count & " desen")
        Dim models As String() = GetA(args, "models", "G,W").Split(","c)
        For Each mdl In models
            If mdl = "G" Then RunSession(a, spec, dz, False, "G", workDir)
            If mdl = "W" Then RunSession(a, spec, dz, True, "W", workDir)
        Next
        File.WriteAllText(Path.Combine(OutDir, "console_" & dname & ".txt"), log.ToString(), Encoding.UTF8)
        File.WriteAllText(Path.Combine(OutDir, "gates_" & dname & ".txt"), gateCsv.ToString(), Encoding.UTF8)
        Return 0
    End Function
End Module
