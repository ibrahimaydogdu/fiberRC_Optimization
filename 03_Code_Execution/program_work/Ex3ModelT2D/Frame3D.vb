Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports FemCore
Imports FemRcModel

'WP-3 (EX3_SPEC v0.5): 3B model of Ö3. Birimler kN, m; kesit girdileri mm/MPa. Tam 3B (altı DOF), rijit diyafram (kat başına), rijit uç bölgesi YOK (O-3), mesnet ankastre.
'Yük desenleri (kopya+uyarlama: Ö2 Frame2D yapısı): SW, G<f> (Tablo 1 ölü, kat f), QP<k>_<f> (birim alan yükü q=1 kN/m2, panel k, kat f),
'WX/WY (rüzgâr düğüm kuvvetleri), HX/HY (Q analizi için kat başına toplam 1 kN birim yanal yük).
'D-9 (A): iki yönlü alan koruyan paylaşım, 45 derece çizgiler: 6 m kirişe trapez, 5 m kirişe üçgen, orta hat kirişlerine iki panel payı.
Public Class FrameModel3D
    Public Model As New FemModel
    Public Spec As FrameSpec3D
    Public ColumnGroups As New List(Of String)
    Public BeamGroups As New List(Of String)
    Public NCol As Integer
    Public Kind As New List(Of Integer)          '0 = kolon, 1 = X kirişi, 2 = Y kirişi (eleman sırasıyla)
    Public Pos1 As New List(Of Integer)          'kolon: i; X kirişi: bay i; Y kirişi: hat i
    Public Pos2 As New List(Of Integer)          'kolon: j; X kirişi: hat j; Y kirişi: bay j
    Public Function NodeAt(i As Integer, j As Integer, k As Integer) As Integer
        Return (k * (Spec.NyBays + 1) + j) * (Spec.NxBays + 1) + i
    End Function
    Public Function IsColumn(ei As Integer) As Boolean
        Return Kind(ei) = 0
    End Function
    Public Function PanelIndex(pi As Integer, pj As Integer) As Integer
        Return pj * Spec.NxBays + pi
    End Function
    Public ReadOnly Property NPanels As Integer
        Get
            Return Spec.NxBays * Spec.NyBays
        End Get
    End Property
    Public Function QPName(panel As Integer, floor As Integer) As String
        Return "QP" & panel & "_" & floor
    End Function
    Public Function Lval(floor As Integer) As Double
        Return If(floor < Spec.NStory, Spec.LiveFloor, Spec.LiveRoof)
    End Function
    Public Function Dval(floor As Integer) As Double
        Return If(floor < Spec.NStory, Spec.DeadFloor, Spec.DeadRoof)
    End Function
End Class

Public Class LoadPiece
    Public X1, X2, V1, V2 As Double        'konum oranları, değer kN/m (q = 1 kN/m2 için)
End Class

Public Module RcFrameBuilder3D
    Public Function ColumnGroupName(spec As FrameSpec3D, i As Integer, j As Integer) As String
        Return Ex3Groups.ColumnGroup(spec, i, j)
    End Function

    Private Sub SetAxes(e As FemElement, dx As Double, dy As Double, dz As Double)
        Dim L As Double = Math.Sqrt(dx * dx + dy * dy + dz * dz)
        Dim ax1() As Double = {dx / L, dy / L, dz / L}
        Dim ax2() As Double
        If Math.Abs(ax1(0)) < 0.000001 AndAlso Math.Abs(ax1(1)) < 0.000001 Then ax2 = {1.0, 0.0, 0.0} Else ax2 = {0.0, 0.0, 1.0}
        Dim ax3() As Double = {ax1(1) * ax2(2) - ax1(2) * ax2(1), ax1(2) * ax2(0) - ax1(0) * ax2(2), ax1(0) * ax2(1) - ax1(1) * ax2(0)}
        ax2 = {ax3(1) * ax1(2) - ax3(2) * ax1(1), ax3(2) * ax1(0) - ax3(0) * ax1(2), ax3(0) * ax1(1) - ax3(1) * ax1(0)}
        For c As Integer = 0 To 2 : e.Axes(0, c) = ax1(c) : e.Axes(1, c) = ax2(c) : e.Axes(2, c) = ax3(c) : Next
        e.Length = L
    End Sub

    'D-9 (A): bir panel kenarının birim (q = 1) yük profili. lb = kirişin boyu, lo = panelin diğer boyutu. Tepe = min/2, rampa = min/2 (45 derece).
    'lb > lo: trapez; lb <= lo: üçgen. Dört kenarın toplam alanı = lb * lo (birim testi).
    Public Function ProfilePieces(lb As Double, lo As Double) As List(Of LoadPiece)
        Dim s As Double = Math.Min(lb, lo) / 2.0, peak As Double = s
        Dim r As Double = s / lb
        Dim l As New List(Of LoadPiece)
        If 2.0 * s >= lb - 1.0E-9 Then
            l.Add(New LoadPiece With {.X1 = 0.0, .X2 = 0.5, .V1 = 0.0, .V2 = peak})
            l.Add(New LoadPiece With {.X1 = 0.5, .X2 = 1.0, .V1 = peak, .V2 = 0.0})
        Else
            l.Add(New LoadPiece With {.X1 = 0.0, .X2 = r, .V1 = 0.0, .V2 = peak})
            l.Add(New LoadPiece With {.X1 = r, .X2 = 1.0 - r, .V1 = peak, .V2 = peak})
            l.Add(New LoadPiece With {.X1 = 1.0 - r, .X2 = 1.0, .V1 = peak, .V2 = 0.0})
        End If
        Return l
    End Function

    Public Function BeamIndexX(fm As FrameModel3D, bayI As Integer, lineJ As Integer, floor As Integer) As Integer
        Dim s = fm.Spec
        Dim per As Integer = s.NxBays * (s.NyBays + 1) + (s.NxBays + 1) * s.NyBays
        Return fm.NCol + (floor - 1) * per + lineJ * s.NxBays + bayI
    End Function

    Public Function BeamIndexY(fm As FrameModel3D, lineI As Integer, bayJ As Integer, floor As Integer) As Integer
        Dim s = fm.Spec
        Dim per As Integer = s.NxBays * (s.NyBays + 1) + (s.NxBays + 1) * s.NyBays
        Return fm.NCol + (floor - 1) * per + s.NxBays * (s.NyBays + 1) + lineI * s.NyBays + bayJ
    End Function

    'bir paneli çevreleyen kirişler: X kirişleri hat pj ve pj+1 (bay pi); Y kirişleri hat pi ve pi+1 (bay pj)
    Public Sub PanelBeams(fm As FrameModel3D, pi As Integer, pj As Integer, floor As Integer, ByRef xBeams() As Integer, ByRef yBeams() As Integer)
        xBeams = {BeamIndexX(fm, pi, pj, floor), BeamIndexX(fm, pi, pj + 1, floor)}
        yBeams = {BeamIndexY(fm, pi, pj, floor), BeamIndexY(fm, pi + 1, pj, floor)}
    End Sub

    Private Sub AddPanelLoad(fm As FrameModel3D, p As FemPattern, pi As Integer, pj As Integer, floor As Integer, q As Double)
        Dim xb() As Integer = Nothing, yb() As Integer = Nothing
        PanelBeams(fm, pi, pj, floor, xb, yb)
        Dim px = ProfilePieces(fm.Spec.Lx, fm.Spec.Ly), py = ProfilePieces(fm.Spec.Ly, fm.Spec.Lx)
        For Each ei In xb
            For Each pc In px
                p.DistLoads.Add(New FemDistLoad With {.Element = ei, .Dir = 10, .IsGlobal = True, .Relative = True, .D1 = pc.X1, .D2 = pc.X2, .V1 = q * pc.V1, .V2 = q * pc.V2})
            Next
        Next
        For Each ei In yb
            For Each pc In py
                p.DistLoads.Add(New FemDistLoad With {.Element = ei, .Dir = 10, .IsGlobal = True, .Relative = True, .D1 = pc.X1, .D2 = pc.X2, .V1 = q * pc.V1, .V2 = q * pc.V2})
            Next
        Next
    End Sub

    'rüzgâr kat kuvveti (kN): D-2 tributary (alt katlar p1 x H, çatı p2 x H/2) x cephe genişliği
    Public Function StoryWindForce(spec As FrameSpec3D, floor As Integer, cephe As Double) As Double
        If floor < spec.NStory Then Return spec.WindP1 * spec.StoryH * cephe
        Return spec.WindP2 * spec.StoryH / 2.0 * cephe
    End Function

    Public Function WindFacadeX(spec As FrameSpec3D) As Double       '+X rüzgârı: cephe = Y uzunluğu
        Return spec.Ly * spec.NyBays
    End Function
    Public Function WindFacadeY(spec As FrameSpec3D) As Double
        Return spec.Lx * spec.NxBays
    End Function

    'sections: grup -> FemSection (C1, C2, C3, BG1, BG2). windAtCentre: yalnız birim testi için, rüzgâr tek merkez düğüme (diyafram merkezi) uygulanır.
    Public Function Build(spec As FrameSpec3D, sections As Dictionary(Of String, FemSection), Optional windAtCentre As Boolean = False) As FrameModel3D
        Dim fm As New FrameModel3D With {.Spec = spec}
        Dim m = fm.Model
        For k As Integer = 0 To spec.NStory
            For j As Integer = 0 To spec.NyBays
                For i As Integer = 0 To spec.NxBays
                    Dim n As New FemNode With {.Name = "N" & (fm.NodeAt(i, j, k) + 1), .X = i * spec.Lx, .Y = j * spec.Ly, .Z = k * spec.StoryH}
                    If k = 0 Then
                        For r As Integer = 0 To 5 : n.Restraint(r) = True : Next
                    ElseIf spec.RigidDiaphragm Then
                        n.Diaphragm = k - 1
                    End If
                    m.Nodes.Add(n)
                Next
            Next
        Next
        m.DiaphragmCount = If(spec.RigidDiaphragm, spec.NStory, 0)
        For Each s In sections.Values
            If Not m.Sections.Contains(s) Then m.Sections.Add(s)
        Next
        Dim num As Integer = 0
        For k As Integer = 1 To spec.NStory
            For j As Integer = 0 To spec.NyBays
                For i As Integer = 0 To spec.NxBays
                    num += 1
                    Dim g As String = ColumnGroupName(spec, i, j)
                    Dim e As New FemElement With {.Name = "E" & num, .NI = fm.NodeAt(i, j, k - 1), .NJ = fm.NodeAt(i, j, k), .Section = sections(g), .Group = g, .Story = k}
                    SetAxes(e, 0, 0, spec.StoryH)
                    m.Elements.Add(e) : fm.Kind.Add(0) : fm.Pos1.Add(i) : fm.Pos2.Add(j)
                    fm.NCol += 1
                    If Not fm.ColumnGroups.Contains(g) Then fm.ColumnGroups.Add(g)
                Next
            Next
        Next
        For k As Integer = 1 To spec.NStory
            For j As Integer = 0 To spec.NyBays
                For i As Integer = 0 To spec.NxBays - 1
                    num += 1
                    Dim g As String = Ex3Groups.BeamGroup(True)
                    Dim e As New FemElement With {.Name = "E" & num, .NI = fm.NodeAt(i, j, k), .NJ = fm.NodeAt(i + 1, j, k), .Section = sections(g), .Group = g, .Story = k}
                    SetAxes(e, spec.Lx, 0, 0)
                    m.Elements.Add(e) : fm.Kind.Add(1) : fm.Pos1.Add(i) : fm.Pos2.Add(j)
                    If Not fm.BeamGroups.Contains(g) Then fm.BeamGroups.Add(g)
                Next
            Next
            For i As Integer = 0 To spec.NxBays
                For j As Integer = 0 To spec.NyBays - 1
                    num += 1
                    Dim g As String = Ex3Groups.BeamGroup(False)
                    Dim e As New FemElement With {.Name = "E" & num, .NI = fm.NodeAt(i, j, k), .NJ = fm.NodeAt(i, j + 1, k), .Section = sections(g), .Group = g, .Story = k}
                    SetAxes(e, 0, spec.Ly, 0)
                    m.Elements.Add(e) : fm.Kind.Add(2) : fm.Pos1.Add(i) : fm.Pos2.Add(j)
                    If Not fm.BeamGroups.Contains(g) Then fm.BeamGroups.Add(g)
                Next
            Next
        Next
        For Each e In m.Elements
            e.OffsetI = 0.0 : e.OffsetJ = 0.0 : e.RigidZone = 0.0
        Next
        m.Patterns.Add(New FemPattern With {.Name = "SW", .SelfWeightMultiplier = 1.0})
        For f As Integer = 1 To spec.NStory
            Dim pg As New FemPattern With {.Name = "G" & f, .SelfWeightMultiplier = 0.0}
            For pj As Integer = 0 To spec.NyBays - 1
                For pi As Integer = 0 To spec.NxBays - 1 : AddPanelLoad(fm, pg, pi, pj, f, fm.Dval(f)) : Next
            Next
            m.Patterns.Add(pg)
        Next
        For f As Integer = 1 To spec.NStory
            For pj As Integer = 0 To spec.NyBays - 1
                For pi As Integer = 0 To spec.NxBays - 1
                    Dim pq As New FemPattern With {.Name = fm.QPName(fm.PanelIndex(pi, pj), f), .SelfWeightMultiplier = 0.0}
                    AddPanelLoad(fm, pq, pi, pj, f, 1.0)
                    m.Patterns.Add(pq)
                Next
            Next
        Next
        'rüzgâr: rüzgâr yüzündeki kolon düğümlerine cephe boyunca tributary payla (O-2: %25/50/25)
        Dim pwx As New FemPattern With {.Name = "WX", .SelfWeightMultiplier = 0.0}, pwy As New FemPattern With {.Name = "WY", .SelfWeightMultiplier = 0.0}
        Dim phx As New FemPattern With {.Name = "HX", .SelfWeightMultiplier = 0.0}, phy As New FemPattern With {.Name = "HY", .SelfWeightMultiplier = 0.0}
        Dim nn As Integer = (spec.NxBays + 1) * (spec.NyBays + 1)
        For f As Integer = 1 To spec.NStory
            Dim fx As Double = StoryWindForce(spec, f, WindFacadeX(spec)), fy As Double = StoryWindForce(spec, f, WindFacadeY(spec))
            If windAtCentre Then
                Dim nc As New FemNodalLoad With {.Node = fm.NodeAt(spec.NxBays \ 2, spec.NyBays \ 2, f)}
                nc.F(0) = fx : pwx.NodalLoads.Add(nc)
                Dim nd As New FemNodalLoad With {.Node = fm.NodeAt(spec.NxBays \ 2, spec.NyBays \ 2, f)}
                nd.F(1) = fy : pwy.NodalLoads.Add(nd)
            Else
                For j As Integer = 0 To spec.NyBays
                    Dim sh As Double = If(j = 0 OrElse j = spec.NyBays, 0.5, 1.0) / spec.NyBays
                    Dim nl As New FemNodalLoad With {.Node = fm.NodeAt(0, j, f)}
                    nl.F(0) = fx * sh : pwx.NodalLoads.Add(nl)
                Next
                For i As Integer = 0 To spec.NxBays
                    Dim sh As Double = If(i = 0 OrElse i = spec.NxBays, 0.5, 1.0) / spec.NxBays
                    Dim nl As New FemNodalLoad With {.Node = fm.NodeAt(i, 0, f)}
                    nl.F(1) = fy * sh : pwy.NodalLoads.Add(nl)
                Next
            End If
            For j As Integer = 0 To spec.NyBays
                For i As Integer = 0 To spec.NxBays
                    Dim a As New FemNodalLoad With {.Node = fm.NodeAt(i, j, f)}
                    a.F(0) = 1.0 / nn : phx.NodalLoads.Add(a)
                    Dim b As New FemNodalLoad With {.Node = fm.NodeAt(i, j, f)}
                    b.F(1) = 1.0 / nn : phy.NodalLoads.Add(b)
                Next
            Next
        Next
        m.Patterns.Add(pwx) : m.Patterns.Add(pwy) : m.Patterns.Add(phx) : m.Patterns.Add(phy)
        Return fm
    End Function
End Module
