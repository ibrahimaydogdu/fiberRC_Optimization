Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Diagnostics
Imports ETABSv1
Imports FemCore
Imports FemRcModel
Imports Ex2Model
Imports Ex3Model

'Ö3 WP-6 devamı (2026-11-22, hakem turu V2-a). V2a aracı EtabsEx3 DEĞİŞMEDİ; bu araç ondan türedi. Donmuş DLL'ler (dll/ kopyası) DEĞİŞMEDİ.
'Kullanım: EtabsEx3Dc.exe --mode geo|fe4diag|prefs|dc --design mid|big|min|ort --out <dizin> [--work <dizin>] [--models G,W] [--vname <ad>]
'  geo     : V1-GEO-b (post-hoc, açıklayıcı): analiz öncesi/sonrası nokta sayısı, fazlalık nokta koordinatları, kat kütle merkezi (ETABS tablosu + elle), diyaframsız model.
'  fe4diag : FE4/FE4st marj tanısı: ham ETABS ve FEM istasyon kuvvetleri (CSV, bileşen/desen/eleman/istasyon).
'  prefs   : ETABS tasarım tercihleri / overwrite okuma ve atama sınaması (SDC, çerçeve tipi anlamı).
'  dc      : D/C turu (Program.Dc.vb).
Module Program
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    ReadOnly log As New StringBuilder
    Public OutDir As String
    Public WorkDir As String
    Public JFix As Boolean = False
    Public Args As String() = New String() {}

    Sub P(s As String)
        Console.WriteLine(s) : log.AppendLine(s)
    End Sub

    Sub Chk(ret As Integer, what As String)
        If ret <> 0 Then P("ETABS ERROR ret=" & ret & " in " & what)
    End Sub

    Function F(x As Double, Optional fmt As String = "F4") As String
        Return x.ToString(fmt, ci)
    End Function

    Function DesignX(name As String) As Integer()
        Select Case name
            Case "mid" : Return {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1}
            Case "big" : Return {6, 4, 5, 4, 3, 3, 3, 3, 3, 3, 0, 1}
            Case "min" : Return {0, 2, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0}
            Case "ort" : Return {3, 1, 2, 3, 0, 2, 1, 3, 2, 0, 1, 2}
        End Select
        If name.StartsWith("x:") Then Return name.Substring(2).Split(","c).Select(Function(t) Integer.Parse(t)).ToArray()
        Throw New ArgumentException("design " & name)
    End Function

    Function ShaText(t As String) As String
        Using h = System.Security.Cryptography.SHA256.Create()
            Return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(t))).Replace("-", "").ToLowerInvariant()
        End Using
    End Function

    Function GetA(args As String(), nm As String, def As String) As String
        For i As Integer = 0 To args.Length - 2
            If args(i) = "--" & nm Then Return args(i + 1)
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

    '---------------------------------------------------------------- ETABS modeli (V2a BuildEtabs ile aynı; withDia = diyafram atamaları)
    Sub BuildEtabs(m As cSapModel, fm As FrameModel3D, cracked As Boolean, pts As Dictionary(Of Integer, String), frames As Dictionary(Of Integer, String), Optional withDia As Boolean = True)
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
            Chk(m.PropFrame.SetRectangle(s.Name, s.MaterialName, s.Depth, s.Width), "SetRectangle " & s.Name)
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
            Chk(m.FrameObj.SetEndLengthOffset(nm, False, 0.0, 0.0, 0.0), "SetEndLengthOffset " & nm)
            Chk(m.FrameObj.SetOutputStations(nm, 2, 0.0, If(fm.IsColumn(ei), 5, 9)), "SetOutputStations " & nm)
        Next
        If withDia Then
            For d As Integer = 0 To model.DiaphragmCount - 1
                Chk(m.Diaphragm.SetDiaphragm("D" & (d + 1), False), "SetDiaphragm D" & (d + 1))
            Next
        End If
        For ni As Integer = 0 To model.Nodes.Count - 1
            Dim n = model.Nodes(ni)
            If Not pts.ContainsKey(ni) Then Continue For
            If n.Restraint(0) Then
                Dim r() As Boolean = {True, True, True, True, True, True}
                Chk(m.PointObj.SetRestraint(pts(ni), r), "SetRestraint")
            End If
            If withDia AndAlso n.Diaphragm >= 0 Then Chk(m.PointObj.SetDiaphragm(pts(ni), eDiaphragmOption.DefinedDiaphragm, "D" & (n.Diaphragm + 1)), "PointObj.SetDiaphragm")
        Next
        For Each pt In model.Patterns
            For Each dl In pt.DistLoads
                Chk(m.FrameObj.SetLoadDistributed(frames(dl.Element), pt.Name, 1, dl.Dir, dl.D1, dl.D2, dl.V1, dl.V2, If(dl.IsGlobal, "Global", "Local"), dl.Relative, False), "SetLoadDistributed " & pt.Name)
            Next
            For Each nl In pt.NodalLoads
                Dim fv() As Double = {nl.F(0), nl.F(1), nl.F(2), nl.F(3), nl.F(4), nl.F(5)}
                Chk(m.PointObj.SetLoadForce(pts(nl.Node), pt.Name, fv, False, "Global", 0), "SetLoadForce " & pt.Name)
            Next
        Next
        If cracked Then
            For Each s In model.Sections
                Dim mod8() As Double = CType(s.Modifier.Clone(), Double())
                Chk(m.PropFrame.SetModifiers(s.Name, mod8), "SetModifiers " & s.Name)
            Next
        End If
        Dim keys() As String = {"Name", "IsDefault", "IncLateral", "IncVertical", "LumpMass", "SourceSelf", "SourceAdded", "SourceLoads", "LoadPattern", "Multiplier"}
        Dim data() As String = {
            "MsSrc1", "Yes", "Yes", "No", "Yes", "Yes", "No", "Yes", "G1", "1",
            "MsSrc1", "", "", "", "", "", "", "", "G2", "1"}
        Dim ver As Integer = 0
        Chk(m.DatabaseTables.SetTableForEditingArray("Mass Source Definition", ver, keys, 2, data), "Mass Source table")
        Dim nf As Integer, nInfo As Integer, nw As Integer, ne As Integer, lg As String = ""
        Chk(m.DatabaseTables.ApplyEditedTables(True, nf, ne, nw, nInfo, lg), "ApplyEditedTables")
        P("tables applied: fatal=" & nf & " errors=" & ne & " warnings=" & nw)
        Chk(m.LoadCases.ModalEigen.SetNumberModes("Modal", 6, 1), "SetNumberModes")
        'J teşhisi: ETABS J ve FEM (Roark yaklaşımı) J'nin okunması; JFix ise J değiştiricisi = J_FEM / J_ETABS (yalnız FE4 tanı deneyi)
        For Each s In model.Sections
            Dim area, as2, as3, tor, i22, i33, s22, s33, z22, z33, r22, r33 As Double
            m.PropFrame.GetSectProps(s.Name, area, as2, as3, tor, i22, i33, s22, s33, z22, z33, r22, r33)
            P("JPROBE " & s.Name & " ETABS J " & tor.ToString("R", ci) & " FEM J " & s.J.ToString("R", ci) & " FEM/ETABS-1 = " & ((s.J / tor - 1.0) * 100.0).ToString("F4", ci) & " %")
            If JFix Then
                Dim mod8() As Double = CType(s.Modifier.Clone(), Double())
                mod8(3) = mod8(3) * s.J / tor
                Chk(m.PropFrame.SetModifiers(s.Name, mod8), "SetModifiers JFix " & s.Name)
            End If
        Next
    End Sub

    '---------------------------------------------------------------- görüntü tablosu okuma
    Function DisplayTable(m As cSapModel, key As String, ByRef fields() As String, Optional quiet As Boolean = False) As List(Of String())
        Dim tv As Integer, fi() As String = Nothing, nrec As Integer, td() As String = Nothing
        Dim rows As New List(Of String())
        Dim rt = m.DatabaseTables.GetTableForDisplayArray(key, New String() {""}, "All", tv, fi, nrec, td)
        fields = fi
        If rt <> 0 OrElse td Is Nothing OrElse fi Is Nothing Then
            If Not quiet Then P("TABLE " & key & " ret=" & rt & " (okunamadı)")
            Return rows
        End If
        For i As Integer = 0 To nrec - 1 : rows.Add(td.Skip(i * fi.Length).Take(fi.Length).ToArray()) : Next
        Return rows
    End Function

    Sub DumpTable(m As cSapModel, key As String, maxRows As Integer)
        Dim fl() As String = Nothing
        Dim rows = DisplayTable(m, key, fl)
        If fl Is Nothing Then Return
        P("TABLE " & key & " kayıt=" & rows.Count & " alanlar=" & String.Join("|", fl))
        For i As Integer = 0 To Math.Min(rows.Count, maxRows) - 1 : P("   " & String.Join("|", rows(i))) : Next
    End Sub

    Sub ListTables(m As cSapModel, ParamArray words() As String)
        Dim ntb As Integer, tkey() As String = Nothing, tnm() As String = Nothing, timp() As Integer = Nothing
        m.DatabaseTables.GetAvailableTables(ntb, tkey, tnm, timp)
        For ti As Integer = 0 To ntb - 1
            For Each w In words
                If tnm(ti).IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0 OrElse tkey(ti).IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0 Then P("AVAILABLE-TABLE " & tkey(ti) & " | " & tnm(ti)) : Exit For
            Next
        Next
    End Sub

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

    Sub Finish(args As String(), tag As String)
        File.WriteAllText(Path.Combine(OutDir, "console_" & tag.Replace(":", "_").Replace(",", "_") & ".txt"), log.ToString(), Encoding.UTF8)
    End Sub

    Function Main(args As String()) As Integer
        Program.Args = args
        Dim mode As String = GetA(args, "mode", "geo")
        Dim dname As String = GetA(args, "design", "mid")
        OutDir = GetA(args, "out", Path.Combine(Directory.GetCurrentDirectory(), "out_" & dname))
        WorkDir = GetA(args, "work", "C:/etabs_v3_work/ex3_" & mode & "_" & dname)
        Directory.CreateDirectory(OutDir) : Directory.CreateDirectory(WorkDir)
        Dim x() As Integer = DesignX(dname)
        Dim spec As New FrameSpec3D
        Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
        Dim dz As Ex3Design = prob.Decode(x)
        P("EtabsEx3Dg " & mode & " " & DateTime.UtcNow.ToString("s") & "Z; tasarım " & dname & " x=" & String.Join(",", x))
        P("Ex3Model.dll SHA-256 " & Sha(GetType(Ex3Problem).Assembly.Location))
        P("EtabsEx3Dg.exe SHA-256 " & Sha(System.Reflection.Assembly.GetExecutingAssembly().Location))
        P("TASARIM x SHA-256 " & ShaText(String.Join(",", x)) & " (" & String.Join(",", x) & ")")
        Dim gf As String = GetA(args, "gates", "")
        If gf <> "" AndAlso File.Exists(gf) Then P("GATES SHA-256 " & Sha(gf) & " (" & New FileInfo(gf).Length & " bayt) " & Path.GetFileName(gf)) Else P("GATES dosyasi YOK/belirtilmedi")
        For Each ef In {"C:\Program Files\Computers and Structures\ETABS 22\ETABS.exe", "C:\Program Files\Computers and Structures\ETABS 22\ETABSv1.dll"}
            If File.Exists(ef) Then P("ETABS-DOSYA SHA-256 " & Sha(ef) & " " & Path.GetFileName(ef) & " " & FileVersionInfo.GetVersionInfo(ef).FileVersion)
        Next
        P("PatLLF argumani: " & GetA(args, "patllf", "(verilmedi: ETABS varsayilani)"))
        JFix = GetA(args, "jfix", "0") = "1"
        Dim models As String() = GetA(args, "models", "G,W").Split(","c)
        Select Case mode
            Case "geo"
                Dim a As Analysis3D = Analysis3D.Analyze(spec, Ex3Evaluator.Defs(dz), False, 0)
                GeoMode(a, dz, dname)
            Case "fe4diag"
                Dim a As Analysis3D = Analysis3D.Analyze(spec, Ex3Evaluator.Defs(dz), False, 0)
                For Each mdl In models
                    Fe4Diag(a, mdl = "W", dname)
                Next
            Case "ds"
                Dim r2 As Ex3Result = Ex3Evaluator.Evaluate(spec, dz, New RcCore.PriceSet(), ShearModels.ByName("delta", False), prob.Opts)
                DsPart.DsMode(r2.Analysis, r2, dname)
            Case "fe4iso"
                Dim a As Analysis3D = Analysis3D.Analyze(spec, Ex3Evaluator.Defs(dz), False, 0)
                IsoPart.Fe4Iso(a, dname)
            Case "prefs"
                Dim a As Analysis3D = Analysis3D.Analyze(spec, Ex3Evaluator.Defs(dz), False, 0)
                DcPart.PrefsMode(a, dz, dname, GetA(args, "vname", "probe"))
            Case "dc"
                DcPart2.DcMode(prob, spec, dz, x, dname, models, args)
            Case "jprobe"
                DjPart.JProbe(OutDir)
            Case "t2diag"
                DfPart.DiagMode(prob, spec, dz, x, dname, args)
            Case "simplebeam"
                SimplePart.SimpleBeam()
            Case "bdiag"
                DdPart.BDiag(prob, spec, dz, dname, args)
        End Select
        Finish(args, mode & "_" & dname)
        Return 0
    End Function

    '================================================================ geo
    Sub GeoMode(a As Analysis3D, dz As Ex3Design, dname As String)
        Dim fm As FrameModel3D = a.GrossFrame
        Dim model = fm.Model
        Dim sp = fm.Spec
        'elle (ETABS'ten bağımsız) kat kütle merkezi: eleman öz ağırlığı (düğümlere yarı yarıya) + G{k} yayılı yük bileşkeleri
        For lev As Integer = 1 To sp.NStory
            Dim zk As Double = lev * sp.StoryH
            Dim sw As Double = 0.0, sx As Double = 0.0, sy As Double = 0.0, wTot As Double = 0.0
            For ei As Integer = 0 To model.Elements.Count - 1
                Dim e = model.Elements(ei)
                Dim na = model.Nodes(e.NI), nb = model.Nodes(e.NJ)
                Dim wE As Double = sp.ConcreteUnitWeight * e.Section.Width * e.Section.Depth * e.Length
                For Each nd In {na, nb}
                    If Math.Abs(nd.Z - zk) < 1.0E-6 Then sw += 0.5 * wE : sx += 0.5 * wE * nd.X : sy += 0.5 * wE * nd.Y
                Next
            Next
            Dim gp = model.Patterns.First(Function(pt) pt.Name = "G" & lev)
            Dim gl As Double = 0.0, gx As Double = 0.0, gy As Double = 0.0
            For Each dl In gp.DistLoads
                Dim e = model.Elements(dl.Element)
                Dim na = model.Nodes(e.NI), nb = model.Nodes(e.NJ)
                If Math.Abs(na.Z - zk) > 1.0E-6 OrElse Math.Abs(nb.Z - zk) > 1.0E-6 Then Continue For
                Dim L As Double = e.Length
                Dim d1 As Double = If(dl.Relative, dl.D1 * L, dl.D1), d2 As Double = If(dl.Relative, dl.D2 * L, dl.D2)
                Dim ell As Double = d2 - d1
                Dim v1 As Double = Math.Abs(dl.V1), v2 As Double = Math.Abs(dl.V2)
                Dim w As Double = 0.5 * (v1 + v2) * ell
                If w = 0.0 Then Continue For
                Dim cen As Double = d1 + ell * (v1 + 2.0 * v2) / (3.0 * (v1 + v2))
                Dim px As Double = na.X + (nb.X - na.X) * cen / L, py As Double = na.Y + (nb.Y - na.Y) * cen / L
                gl += w : gx += w * px : gy += w * py
            Next
            Dim tot As Double = sw + gl
            P("ELLE-KM kat " & lev & ": öz ağırlık " & F(sw, "F3") & " kN, G" & lev & " bileşkesi " & F(gl, "F3") & " kN (beklenen " & F(If(lev = 1, sp.DeadFloor, sp.DeadRoof) * sp.Lx * sp.NxBays * sp.Ly * sp.NyBays, "F3") & "); kütle merkezi X " & F((sx + gx) / tot, "F6") & " Y " & F((sy + gy) / tot, "F6") & " m; plan merkezi (" & F(0.5 * sp.Lx * sp.NxBays, "F3") & "; " & F(0.5 * sp.Ly * sp.NyBays, "F3") & ")")
        Next
        For Each vname In {"dia", "nodia"}
            Dim se = StartEtabs()
            Dim obj = se.Item1, m = se.Item2
            Try
                Dim pts As New Dictionary(Of Integer, String), frames As New Dictionary(Of Integer, String)
                BuildEtabs(m, fm, False, pts, frames, vname = "dia")
                Dim npre As Integer, pnpre() As String = Nothing
                m.PointObj.GetNameList(npre, pnpre)
                Chk(m.File.Save(Path.Combine(WorkDir, "geo_" & vname & ".edb")), "Save")
                Chk(m.Analyze.RunAnalysis(), "RunAnalysis")
                Dim npt As Integer, pn() As String = Nothing, nfr As Integer, fnm() As String = Nothing
                m.PointObj.GetNameList(npt, pn) : m.FrameObj.GetNameList(nfr, fnm)
                Dim used As New HashSet(Of String)(pts.Values)
                Dim nExtra As Integer = 0
                Dim sb As New StringBuilder
                For Each pnm In pn
                    If used.Contains(pnm) Then Continue For
                    nExtra += 1
                    Dim ex, ey, ez As Double
                    m.PointObj.GetCoordCartesian(pnm, ex, ey, ez)
                    Dim nfc As Integer, ftyp() As Integer = Nothing, fobj() As String = Nothing, fpt() As Integer = Nothing
                    Dim rr As Integer = m.PointObj.GetConnectivity(pnm, nfc, ftyp, fobj, fpt)
                    Dim opt As eDiaphragmOption = eDiaphragmOption.Disconnect, dnm As String = ""
                    m.PointObj.GetDiaphragm(pnm, opt, dnm)
                    Dim rs(5) As Boolean
                    m.PointObj.GetRestraint(pnm, rs)
                    P("GEO-EXTRA " & vname & " nokta " & pnm & " (" & F(ex, "F6") & "; " & F(ey, "F6") & "; " & F(ez, "F6") & ") GetConnectivity ret=" & rr & " bağlı nesne=" & nfc & " diyafram=" & opt.ToString() & "/" & dnm)
                Next
                'FEM düğümü <-> ETABS noktası koordinat eşlemesi (27 düğüm)
                Dim matched As Integer = 0, maxD As Double = 0.0
                For ni As Integer = 0 To fm.Model.Nodes.Count - 1
                    If Not pts.ContainsKey(ni) Then Continue For
                    Dim x, y, z As Double
                    m.PointObj.GetCoordCartesian(pts(ni), x, y, z)
                    Dim nd = fm.Model.Nodes(ni)
                    Dim dd As Double = Math.Max(Math.Abs(x - nd.X), Math.Max(Math.Abs(y - nd.Y), Math.Abs(z - nd.Z)))
                    maxD = Math.Max(maxD, dd)
                    If dd <= 0.000001 Then matched += 1
                Next
                Dim femNodes As Integer = fm.Model.Nodes.Count
                P("GEO-SONUÇ " & vname & ": FEM düğüm " & femNodes & ", eşleşen (koordinat farkı ≤ 1e-6 m) " & matched & "/" & femNodes & ", maks fark " & maxD.ToString("E2", ci) & " m; analizden ÖNCE nokta " & npre & "; analizden SONRA nokta " & npt & " (çerçeve " & nfr & "); fazlalık nokta (çerçeve ucu olmayan) " & nExtra & "; çerçeve ucu olan benzersiz nokta " & used.Count)
                If vname = "dia" Then
                    ListTables(m, "Center", "Mass")
                    Dim fl() As String = Nothing
                    For Each key In {"Centers Of Mass And Rigidity", "Centers of Mass and Rigidity"}
                        Dim rows = DisplayTable(m, key, fl, True)
                        If fl IsNot Nothing Then
                            P("TABLE " & key & " alanlar=" & String.Join("|", fl))
                            For Each r In rows : P("   " & String.Join("|", r)) : Next
                            Exit For
                        End If
                    Next
                    DumpTable(m, "Story Definitions", 10)
                End If
            Catch ex As Exception
                P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
            Finally
                Try : obj.ApplicationExit(False) : Catch : End Try
            End Try
        Next
    End Sub

    '================================================================ fe4diag
    Class Stn
        Public Pos As New List(Of Double)
        Public V As New List(Of Double())
    End Class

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

    Sub Fe4Diag(a As Analysis3D, cracked As Boolean, dname As String)
        Dim label As String = If(cracked, "W", "G")
        Dim fr As FrameModel3D = If(cracked, a.CrackFrame, a.GrossFrame)
        Dim fs As FemStatic = If(cracked, a.FsC, a.FsG)
        Dim R = If(cracked, a.RC, a.RG)
        Dim fm = fr.Model
        Dim se = StartEtabs()
        Dim obj = se.Item1, m = se.Item2
        Try
            Dim pts As New Dictionary(Of Integer, String), frames As New Dictionary(Of Integer, String)
            BuildEtabs(m, fr, cracked, pts, frames)
            Chk(m.File.Save(Path.Combine(WorkDir, "fe4diag_" & label & ".edb")), "Save")
            Chk(m.Analyze.RunAnalysis(), "RunAnalysis")
            m.Results.Setup.DeselectAllCasesAndCombosForOutput()
            Dim patNames As List(Of String) = fm.Patterns.Select(Function(p) p.Name).ToList()
            For Each c In patNames : Chk(m.Results.Setup.SetCaseSelectedForOutput(c, True), "select " & c) : Next
            Dim comp() As String = {"P", "V2", "V3", "T", "M2", "M3"}
            Dim sb As New StringBuilder
            sb.AppendLine("design;model;pattern;element;etype;group;length_m;load_shape;station;pos_m;comp;ETABS;FEM;diff")
            For ei As Integer = 0 To fm.Elements.Count - 1
                Dim e = fm.Elements(ei)
                Dim ff = GetFrameForces(m, frames(ei))
                Dim etype As String = If(fr.IsColumn(ei), "kolon", "kiriş")
                For Each pname In patNames
                    If Not ff.ContainsKey(pname) Then Continue For
                    Dim s = ff(pname)
                    Dim xs() As Double = s.Pos.ToArray()
                    Dim fem = fs.StationForces(R, fm.PatternIndex(pname), ei, xs)
                    Dim pat = fm.Patterns(fm.PatternIndex(pname))
                    Dim dls = pat.DistLoads.Where(Function(dl) dl.Element = ei).ToList()
                    Dim shape As String = "yok"
                    If dls.Count > 0 Then
                        shape = If(dls.All(Function(dl) Math.Abs(dl.V1 - dl.V2) < 1.0E-12 AndAlso dl.D1 = 0.0 AndAlso dl.D2 = 1.0 AndAlso dl.Relative), "düzgün", "değişken")
                    ElseIf pat.NodalLoads.Count > 0 Then
                        shape = "düğüm"
                    End If
                    For j As Integer = 0 To xs.Length - 1
                        Dim fv6() As Double = {fem(j)(0), fem(j)(1), fem(j)(2), fem(j)(3), -fem(j)(4), fem(j)(5)}
                        For k As Integer = 0 To 5
                            sb.AppendLine(dname & ";" & label & ";" & pname & ";" & e.Name & ";" & etype & ";" & e.Group & ";" & F(e.Length, "F3") & ";" & shape & ";" & (j + 1) & ";" & F(xs(j), "F4") & ";" & comp(k) & ";" & s.V(j)(k).ToString("R", ci) & ";" & fv6(k).ToString("R", ci) & ";" & (s.V(j)(k) - fv6(k)).ToString("R", ci))
                        Next
                    Next
                Next
            Next
            File.WriteAllText(Path.Combine(OutDir, "fe4diag_raw_" & dname & "_" & label & ".csv"), sb.ToString(), New UTF8Encoding(True))
            P("FE4DIAG yazıldı: " & label & " " & dname & " satır " & sb.ToString().Split(ChrW(10)).Length)
        Catch ex As Exception
            P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
        End Try
    End Sub

    '================================================================ prefs (ayrı dosya: Program.Dc.vb)
End Module
