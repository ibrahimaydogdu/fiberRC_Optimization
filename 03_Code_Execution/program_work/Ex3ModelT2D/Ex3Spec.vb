Option Explicit On
Imports System

'Ö3 (EX3_SPEC v0.4) geometri, yük girdileri ve grup yapısı. ISKELET: yalnız sabitler ve ad/sayı kuralları; analiz, kısıt ve maliyet YOK.
'Birimler: kN, m (FEM içi); kesit girdileri mm / MPa. Her sabitin kaynağı yorumda (spec madde no).

''' <summary>Ö3 çerçeve girdileri. Değerler EX3_SPEC v0.4'tendir; hiçbiri bu iskelette hesaplanmamış sonuç değildir.</summary>
Public Class FrameSpec3D
    Public NxBays As Integer = 2, NyBays As Integer = 2, NStory As Integer = 2      'spec §1 (EDB V0a: 27 düğüm, 42 çerçeve)
    Public Lx As Double = 6.0, Ly As Double = 5.0, StoryH As Double = 3.5           'spec §1: X 6 m, Y 5 m, kat 3,5 m (EDB eksen adı esas)
    Public ConcreteUnitWeight As Double = 25.0                                      'kN/m3, IA 2026-11-22 (spec §2); 23,563 yalnız duyarlılık
    'Tablo 1 (N&C), kN/m2: yorum D-9 (A) ile (iki yönlü alan koruyan paylaşım), spec §3
    Public DeadFloor As Double = 4.8, DeadRoof As Double = 5.43
    Public LiveFloor As Double = 4.0, LiveRoof As Double = 0.8
    'Rüzgâr basıncı (kN/m2): 0-5 m ve 7 m (spec §3.1); ana seri = basınç x tributary kat kuvveti (D-2)
    Public WindP1 As Double = 0.92, WindP2 As Double = 1.01
    Public RigidDiaphragm As Boolean = True                                         'spec §5.1 (D-3): kat başına UX, UY, RZ bağlı
    Public RigidEndZones As Boolean = False                                         'ÖNERİ (Ex3_DESIGN_NOTE §2.3): Ö2 gibi yok; IA geri alabilir
    Public ReadOnly Property NodeCount As Integer
        Get
            Return (NxBays + 1) * (NyBays + 1) * (NStory + 1)
        End Get
    End Property
    Public ReadOnly Property ColumnCount As Integer
        Get
            Return (NxBays + 1) * (NyBays + 1) * NStory
        End Get
    End Property
    Public ReadOnly Property BeamCount As Integer
        Get
            Return (NxBays * (NyBays + 1) + (NxBays + 1) * NyBays) * NStory
        End Get
    End Property
End Class

''' <summary>Grup adları (spec §1, D-1): iki katta aynı kesit. C1 iç, C2 kenar (köşe değil), C3 köşe; BG1 = X yönü 6 m kirişler, BG2 = Y yönü 5 m kirişler.</summary>
Public Module Ex3Groups
    Public Function ColumnGroup(spec As FrameSpec3D, i As Integer, j As Integer) As String
        Dim ex As Boolean = (i = 0 OrElse i = spec.NxBays), ey As Boolean = (j = 0 OrElse j = spec.NyBays)
        If ex AndAlso ey Then Return "C3"
        If ex OrElse ey Then Return "C2"
        Return "C1"
    End Function
    Public Function BeamGroup(dirX As Boolean) As String
        Return If(dirX, "BG1", "BG2")
    End Function
End Module

''' <summary>Eksen/yönelim kuralı (Ex3_AXES.md). Ö1 FemRcModel.RcFrameBuilder.MakeSection(name, bMm, hMm, ...): h = yerel 2 doğrultusu (kolonda global X), b = yerel 3 (kolonda global Y);
''' I33 = b h^3 / 12. Spec "x y" kolon boyutu (X doğrultusu x, Y doğrultusu y) -> b = y, h = x.</summary>
Public Module Ex3Axes
    Public Sub ColumnBH(xMm As Double, yMm As Double, ByRef bMm As Double, ByRef hMm As Double)
        bMm = yMm
        hMm = xMm
    End Sub
End Module
