Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports FemCore
Imports FemRcModel

'WP-3 (EX3_SPEC v0.5 §5, §5.2): N&C Denk. 1-4; panel tabanlı ACI 6.4 desenleri; O-1 rijitlik rejimi (KARAR, İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir):
'  her kombinasyon TEK modelde çözülür: rüzgârsız (Denk. 1 ve desenleri) brüt model; rüzgârlı (Denk. 2-4) ve Q/dS çatlamış model (kolon 0,70 Ig, kiriş 0,35 Ig);
'  modeller arası süperpozisyon yok. D = SW + G<f>.
Public Class Combo3D
    Public Name As String
    Public Gross As Boolean                              'True: brüt model; False: çatlamış model
    Public Terms As New Dictionary(Of String, Double)    'desen adı -> çarpan
    Public HasWind As Boolean
    Public WindDir As Integer                            '0 yok, 1 = X, 2 = Y
    Public DFactor As Double                             'D (SW + G) çarpanı: sürekli (uzun süreli) eksenel kuvvet için
End Class

Public Module RcCombos3D
    Public IncludeDD As Boolean = False
    Public Const CrackColumn As Double = 0.7
    Public Const CrackBeam As Double = 0.35

    Public Function DNames(spec As FrameSpec3D) As List(Of String)
        Dim l As New List(Of String) From {"SW"}
        For f As Integer = 1 To spec.NStory : l.Add("G" & f) : Next
        Return l
    End Function

    'panel durumu: kat başına yüklü panel kümesi (kat -> panel listesi)
    Private Function LiveStates(np As Integer) As List(Of Tuple(Of String, Integer()))
        Dim l As New List(Of Tuple(Of String, Integer()))
        l.Add(Tuple.Create("all", Enumerable.Range(0, np).ToArray()))
        If np = 4 Then
            l.Add(Tuple.Create("damaA", New Integer() {0, 3})) : l.Add(Tuple.Create("damaB", New Integer() {1, 2}))
            For k As Integer = 0 To 3 : l.Add(Tuple.Create("single" & k, New Integer() {k})) : Next
            l.Add(Tuple.Create("pairX1", New Integer() {0, 1})) : l.Add(Tuple.Create("pairX2", New Integer() {2, 3}))
            l.Add(Tuple.Create("pairY1", New Integer() {0, 2})) : l.Add(Tuple.Create("pairY2", New Integer() {1, 3}))
        Else
            For k As Integer = 0 To np - 1 : l.Add(Tuple.Create("single" & k, New Integer() {k})) : Next
        End If
        Return l
    End Function

    'yüklü panel kümelerinden (kat -> küme) birim canlı yük terimleri; factor = kombinasyon çarpanı (1,6 / 0,5 / 1,0)
    Public Sub AddLive(fm As FrameModel3D, c As Combo3D, loaded As Dictionary(Of Integer, Integer()), factor As Double)
        For Each kv In loaded
            For Each p In kv.Value
                c.Terms(fm.QPName(p, kv.Key)) = factor * fm.Lval(kv.Key)
            Next
        Next
    End Sub

    Private Sub AddD(spec As FrameSpec3D, c As Combo3D, f As Double)
        For Each n In DNames(spec) : c.Terms(n) = f : Next
        c.DFactor = f
    End Sub

    'canlı yük durumları (ACI 6.4, panel tabanlı): kat f'de panel durumu S, diğer katlar tümü yüklü (tekrarsız); ayrıca yalnız kat f yüklü (kat-arası desen).
    Public Function LiveCases(fm As FrameModel3D) As List(Of Tuple(Of String, Dictionary(Of Integer, Integer())))
        Dim spec = fm.Spec
        Dim res As New List(Of Tuple(Of String, Dictionary(Of Integer, Integer()))), seen As New HashSet(Of String)
        Dim np As Integer = fm.NPanels
        Dim allP As Integer() = Enumerable.Range(0, np).ToArray()
        Dim add = Sub(nm As String, loaded As Dictionary(Of Integer, Integer()))
                      Dim key As String = String.Join("|", loaded.OrderBy(Function(kv) kv.Key).Select(Function(kv) kv.Key & ":" & String.Join(",", kv.Value)))
                      If Not seen.Add(key) Then Return
                      res.Add(Tuple.Create(nm, loaded))
                  End Sub
        Dim stt = LiveStates(np)
        For f As Integer = 1 To spec.NStory
            For Each s In stt
                Dim loaded As New Dictionary(Of Integer, Integer())
                For g As Integer = 1 To spec.NStory : loaded(g) = If(g = f, s.Item2, allP) : Next
                add("fl" & f & " " & s.Item1, loaded)
            Next
        Next
        For f As Integer = 1 To spec.NStory
            Dim loaded As New Dictionary(Of Integer, Integer())
            loaded(f) = allP
            add("only fl" & f, loaded)
        Next
        'V2f (KOPYA, Ex3ModelT2D): IncludeDD = True -> ACI 6.4.1 'diger kat yuksuz' (dd) varyanti: kat f'de panel durumu s, diger katlar canli yuksuz (add tekrarsiz). Varsayilan False = T2 ile birebir.
        If IncludeDD Then
            For f As Integer = 1 To spec.NStory
                For Each s In stt
                    Dim loaded As New Dictionary(Of Integer, Integer())
                    loaded(f) = s.Item2
                    add("dd fl" & f & " " & s.Item1, loaded)
                Next
            Next
        End If
        Return res
    End Function

    'Denk. 1 (1,2D + 1,6L) desenleri, brüt model
    Public Function GravityCombos(fm As FrameModel3D) As List(Of Combo3D)
        Dim res As New List(Of Combo3D)
        For Each lc In LiveCases(fm)
            Dim c As New Combo3D With {.Name = "U1 1.2D+1.6L " & lc.Item1, .Gross = True}
            AddD(fm.Spec, c, 1.2)
            AddLive(fm, c, lc.Item2, 1.6)
            res.Add(c)
        Next
        Return res
    End Function

    'Denk. 2-4 (rüzgârlı), çatlamış model; 0,5L tüm panellerde (VARSAYIM; spec §5.2). bothSigns: ±W (ek kapsam)
    Public Function WindCombos(fm As FrameModel3D, bothSigns As Boolean) As List(Of Combo3D)
        Dim spec = fm.Spec
        Dim res As New List(Of Combo3D)
        Dim allP As Integer() = Enumerable.Range(0, fm.NPanels).ToArray()
        Dim allL As New Dictionary(Of Integer, Integer())
        For f As Integer = 1 To spec.NStory : allL(f) = allP : Next
        For Each wdir As Integer In New Integer() {1, 2}
            For Each sg In If(bothSigns, New Double() {1.0, -1.0}, New Double() {1.0})
                Dim wn As String = If(wdir = 1, "WX", "WY")
                Dim sfx As String = wn & If(sg > 0, "+", "-")
                Dim c2 As New Combo3D With {.Name = "U2 1.2D+0.8" & sfx, .Gross = False, .HasWind = True, .WindDir = wdir}
                AddD(spec, c2, 1.2) : c2.Terms(wn) = 0.8 * sg
                Dim c3 As New Combo3D With {.Name = "U3 1.2D+1.4" & sfx & "+0.5L", .Gross = False, .HasWind = True, .WindDir = wdir}
                AddD(spec, c3, 1.2) : c3.Terms(wn) = 1.4 * sg : AddLive(fm, c3, allL, 0.5)
                Dim c4 As New Combo3D With {.Name = "U4 0.9D+1.4" & sfx, .Gross = False, .HasWind = True, .WindDir = wdir}
                AddD(spec, c4, 0.9) : c4.Terms(wn) = 1.4 * sg
                res.Add(c2) : res.Add(c3) : res.Add(c4)
            Next
        Next
        Return res
    End Function

    Public Function MakeSections(spec As FrameSpec3D, defs As Dictionary(Of String, RcSectionDef), cracked As Boolean, Optional colFactor As Double = CrackColumn, Optional beamFactor As Double = CrackBeam) As Dictionary(Of String, FemSection)
        Dim d As New Dictionary(Of String, FemSection)
        For Each kv In defs
            Dim f As Double = 1.0
            If cracked Then f = If(kv.Key.StartsWith("C"), colFactor, beamFactor)
            d(kv.Key) = Ex3Torsion.MakeSection(kv.Key, kv.Value.B, kv.Value.H, kv.Value.Fc, spec.ConcreteUnitWeight, f)
        Next
        Return d
    End Function
End Module

'İki model (brüt, çatlamış), kombinasyon kuvvetleri. Face: [kombinasyon][eleman](12); Station: [kombinasyon][eleman][istasyon](6) yalnız kirişler (kolonlar için Nothing).
Public Class Analysis3D
    Public Spec As FrameSpec3D
    Public GrossFrame, CrackFrame As FrameModel3D
    Public FsG, FsC As FemStatic
    Public RG, RC As StaticResults
    Public Combos As New List(Of Combo3D)
    Public Face As New List(Of Double()())
    Public StationX As Double()()
    Public Station As New List(Of Double()()())
    Public Sustained As New List(Of Double())          '[kombinasyon][eleman]: D kısmının uç I eksenel kuvveti (basınç +)
    Public SwayPart As New List(Of Double()())         '[kombinasyon][eleman](12): kombinasyondaki RÜZGÂR teriminin uç kuvvetleri = M_s (C-1; ACI 6.6.4.6.1: M = M_ns + dS M_s); rüzgârsız kombinasyonda sıfır
    Public Regime As Integer                           'O-1 rejimi (0 = ana: rüzgârsız brüt, rüzgârlı çatlamış; 1 = hepsi brüt; 2 = hepsi çatlamış; yalnız C-11/D-1 duyarlılık ölçümü)

    Public Function FrameOf(c As Combo3D) As FrameModel3D
        Return If(c.Gross, GrossFrame, CrackFrame)
    End Function

    Public Shared Function Analyze(spec As FrameSpec3D, defs As Dictionary(Of String, RcSectionDef), Optional bothSigns As Boolean = False, Optional regime As Integer = 0) As Analysis3D
        Dim a As New Analysis3D With {.Spec = spec, .Regime = regime}
        a.GrossFrame = RcFrameBuilder3D.Build(spec, RcCombos3D.MakeSections(spec, defs, False))
        a.CrackFrame = RcFrameBuilder3D.Build(spec, RcCombos3D.MakeSections(spec, defs, True))
        a.FsG = New FemStatic(a.GrossFrame.Model) : a.RG = a.FsG.Solve()
        If a.RG.Failed Then Throw New InvalidOperationException("Ex3 gross: " & a.RG.Message)
        a.FsC = New FemStatic(a.CrackFrame.Model) : a.RC = a.FsC.Solve()
        If a.RC.Failed Then Throw New InvalidOperationException("Ex3 cracked: " & a.RC.Message)
        a.Combos.AddRange(RcCombos3D.GravityCombos(a.GrossFrame))
        a.Combos.AddRange(RcCombos3D.WindCombos(a.CrackFrame, bothSigns))
        If regime = 1 Then
            For Each c In a.Combos : c.Gross = True : Next
        ElseIf regime = 2 Then
            For Each c In a.Combos : c.Gross = False : Next
        End If
        Dim ne As Integer = a.GrossFrame.Model.Elements.Count
        ReDim a.StationX(ne - 1)
        For ei As Integer = 0 To ne - 1
            a.StationX(ei) = If(a.GrossFrame.IsColumn(ei), New Double() {}, a.FsG.StationLocations(ei))
        Next
        'desen başına kiriş istasyon kuvvetleri (her model için bir kez; yalnız kullanılan desenler)
        For Each c In a.Combos
            Dim fm = a.FrameOf(c)
            Dim R = If(c.Gross, a.RG, a.RC)
            Dim face(ne - 1)() As Double, st(ne - 1)()() As Double, sus(ne - 1) As Double, swp(ne - 1)() As Double
            For ei As Integer = 0 To ne - 1
                face(ei) = New Double(11) {} : swp(ei) = New Double(11) {}
                For Each t In c.Terms
                    Dim p As Integer = fm.Model.PatternIndex(t.Key)
                    Dim f = R.FaceForce(p)(ei)
                    For k As Integer = 0 To 11 : face(ei)(k) += t.Value * f(k) : Next
                    If t.Key = "WX" OrElse t.Key = "WY" Then
                        For k As Integer = 0 To 11 : swp(ei)(k) += t.Value * f(k) : Next
                    End If
                Next
                For Each dn In RcCombos3D.DNames(a.Spec)
                    If c.Terms.ContainsKey(dn) Then sus(ei) += c.Terms(dn) * R.FaceForce(fm.Model.PatternIndex(dn))(ei)(0)
                Next
                If Not fm.IsColumn(ei) Then
                    Dim ns As Integer = a.StationX(ei).Length
                    st(ei) = New Double(ns - 1)() {}
                    For j As Integer = 0 To ns - 1 : st(ei)(j) = New Double(5) {} : Next
                    For Each t In c.Terms
                        Dim ps = a.PatStations(c.Gross, t.Key, ei)
                        For j As Integer = 0 To ns - 1
                            For k As Integer = 0 To 5 : st(ei)(j)(k) += t.Value * ps(j)(k) : Next
                        Next
                    Next
                End If
            Next
            a.Face.Add(face) : a.Station.Add(st) : a.Sustained.Add(sus) : a.SwayPart.Add(swp)
        Next
        Return a
    End Function

    Private ReadOnly Cache As New Dictionary(Of String, Double()())
    'desen istasyon kuvvetleri (önbellekli): [istasyon](6)
    Public Function PatStations(isGross As Boolean, pname As String, ei As Integer) As Double()()
        Dim key As String = If(isGross, "G", "C") & pname & "#" & ei
        Dim v As Double()() = Nothing
        If Not Cache.TryGetValue(key, v) Then
            Dim fm = If(isGross, GrossFrame, CrackFrame)
            v = StationsOf(isGross, fm.Model.PatternIndex(pname), ei)
            Cache(key) = v
        End If
        Return v
    End Function

    Public Function StationsOf(isGross As Boolean, p As Integer, ei As Integer) As Double()()
        Return If(isGross, FsG, FsC).StationForces(If(isGross, RG, RC), p, ei, StationX(ei))
    End Function

    Public Function Reaction(isGross As Boolean, pattern As String, dof As Integer) As Double
        Dim fm = If(isGross, GrossFrame, CrackFrame), R = If(isGross, RG, RC)
        Dim p As Integer = fm.Model.PatternIndex(pattern)
        Dim s As Double = 0.0
        For i As Integer = 0 To fm.Model.Nodes.Count - 1 : s += R.Reaction(p)(i * 6 + dof) : Next
        Return s
    End Function
End Class
