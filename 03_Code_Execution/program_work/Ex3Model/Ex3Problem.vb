Imports System
Imports System.Collections.Generic
Imports FemRcModel
Imports RcCore
Imports Ex2Model

'WP-4 (EX3_SPEC v0.5 §4, Ex3_AXES.md §4): 12 ayrık değişken + lifli senaryoda grup başına (tip, doz) 4 değişken.
'x(0..3)  BG1 (6 m, X) h, b;  BG2 (5 m, Y) h, b           (N&C Tablo 3: BG1 h 300-600, b 200-400; BG2 h 250-500, b 200-400; 50 mm adım)
'x(4..9)  C1x, C1y, C2x, C2y, C3x, C3y                    (250-500, 50 mm; x = X doğrultusu boyutu = h, y = Y boyutu = b; Ex3Axes.ColumnBH)
'x(10)    kiriş fc' indeksi (ana seri {30, 40}; lifsiz tam kutu {25, 30, 35, 40} ek kol), x(11) kolon fc' indeksi ({25, 30, 35, 40}; lifli ve lifsiz aynı)
'x(12..15) lifli: BG1 (tip, doz idx), BG2 (tip, doz idx)    (Ö2 Doses/FibreTypes/RepairDose yapısı)
Public Class Ex3Problem
    Public Shared ReadOnly Bg1H As Double() = {300, 350, 400, 450, 500, 550, 600}
    Public Shared ReadOnly Bg2H As Double() = {250, 300, 350, 400, 450, 500}
    Public Shared ReadOnly BeamB As Double() = {200, 250, 300, 350, 400}
    Public Shared ReadOnly ColDim As Double() = {250, 300, 350, 400, 450, 500}
    Public Shared ReadOnly ColFc As Double() = {25, 30, 35, 40}
    Public Shared ReadOnly Doses As Double() = {0.0, 20.0, 25.0, 30.0, 35.0, 40.0}
    Public Shared ReadOnly FibreTypes As String() = {"4D", "5D"}

    Public ReadOnly Spec As FrameSpec3D, Prices As PriceSet, UseFibre As Boolean, FRScale As Double
    Public ReadOnly Shear As IBeamShear
    Public ReadOnly BeamFcSet As Double()
    Public ReadOnly Lb() As Integer, Ub() As Integer
    Public Opts As New Ex3Options

    Public Sub New(spec As FrameSpec3D, prices As PriceSet, useFibre As Boolean, shear As IBeamShear, Optional fRScale As Double = 1.0, Optional fullBox As Boolean = False)
        Me.Spec = spec : Me.Prices = prices : Me.UseFibre = useFibre : Me.Shear = shear : Me.FRScale = fRScale
        If fullBox AndAlso useFibre Then Throw New ArgumentException("full box (beam fc 25-40) is plain only: FibreTable covers C30/C40")
        BeamFcSet = If(fullBox, New Double() {25, 30, 35, 40}, New Double() {30, 40})
        Dim n As Integer = If(useFibre, 16, 12)
        Dim l(n - 1) As Integer, u(n - 1) As Integer
        u(0) = Bg1H.Length - 1 : u(1) = BeamB.Length - 1 : u(2) = Bg2H.Length - 1 : u(3) = BeamB.Length - 1
        For k As Integer = 4 To 9 : u(k) = ColDim.Length - 1 : Next
        u(10) = BeamFcSet.Length - 1 : u(11) = ColFc.Length - 1
        If useFibre Then
            u(12) = FibreTypes.Length - 1 : u(13) = Doses.Length - 1 : u(14) = FibreTypes.Length - 1 : u(15) = Doses.Length - 1
        End If
        Lb = l : Ub = u
    End Sub

    Public ReadOnly Property NVars As Integer
        Get
            Return Lb.Length
        End Get
    End Property

    Public Shared Function Pool(vs As Double()) As Integer
        Return vs.Length
    End Function

    'havuz büyüklüğü (hesap; spec §4): lifsiz 35*30*6^6*|fcB|*4; lifli üst sınır 35*30*6^6*4*(9^2+8^2)
    Public Function PlainPoolSize() As Double
        Return 35.0 * 30.0 * Math.Pow(6.0, 6) * BeamFcSet.Length * ColFc.Length
    End Function

    'lifli havuz: kodlamada doz indeksi 0 iken tip alanı anlamsız (kopya) -> grup başına ayrık seçenek = 1 + (tip sayısı) x (doz sayısı - 1) = 11, kodlanan 12 (C-13); lifli = lifsiz x 11^2
    Public Function FibrePoolSizeDistinct() As Double
        Return PlainPoolSize() * Math.Pow(1.0 + FibreTypes.Length * (Doses.Length - 1.0), 2)
    End Function
    Public Function FibrePoolSizeCoded() As Double
        Return PlainPoolSize() * Math.Pow(FibreTypes.Length * Doses.Length, 2)
    End Function

    Public Function Decode(x() As Integer) As Ex3Design
        If x.Length <> NVars Then Throw New ArgumentException("design vector length " & x.Length & " <> " & NVars)
        For i As Integer = 0 To NVars - 1
            If x(i) < Lb(i) OrElse x(i) > Ub(i) Then Throw New ArgumentOutOfRangeException("x(" & i & ") = " & x(i) & " outside [" & Lb(i) & "," & Ub(i) & "]")
        Next
        Dim d As New Ex3Design
        Dim fcB As Double = BeamFcSet(x(10)), fcC As Double = ColFc(x(11))
        Dim names As String() = {"C1", "C2", "C3"}
        For g As Integer = 0 To 2
            Dim xs As Double = ColDim(x(4 + 2 * g)), ys As Double = ColDim(x(5 + 2 * g))
            Dim b As Double, h As Double
            Ex3Axes.ColumnBH(xs, ys, b, h)
            d.Columns(names(g)) = New ColumnDef With {.B = b, .H = h, .Fc = fcC, .Rho = 0.01, .BarDia = Ex3Evaluator.ColBarDia, .RhoDerived = True}
        Next
        Dim bg As String() = {"BG1", "BG2"}
        Dim hs()() As Double = {Bg1H, Bg2H}
        For g As Integer = 0 To 1
            Dim bd As New BeamDef With {.H = hs(g)(x(If(g = 0, 0, 2))), .B = BeamB(x(If(g = 0, 1, 3))), .Fc = fcB}
            If UseFibre Then
                Dim k As Integer = 12 + 2 * g
                If x(k + 1) > 0 Then
                    Dim t As String = FibreTypes(x(k))
                    Dim dose As Double = Ex2Problem.RepairDose(t, fcB, Doses(x(k + 1)))
                    Dim ok As Boolean
                    bd.Fibre = FibreTable.MakeBeamFibre(t, fcB, dose, ok, FRScale)
                    If Not ok Then Throw New InvalidOperationException("fibre grid lookup failed: " & t & " " & dose)
                End If
            End If
            d.Beams(bg(g)) = bd
        Next
        Return d
    End Function

    Public Function Evaluate(x() As Integer) As Ex3Result
        Return Ex3Evaluator.Evaluate(Spec, Decode(x), Prices, Shear, Opts)
    End Function

    'sabit tasarım: sizes(grup) = (b, h) mm (kirişte b, h; kolonda b = Y, h = X)
    Public Shared Function FromSizes(sizes As Dictionary(Of String, Double()), colFc As Double, beamFc As Double, Optional rho As Double = 0.0) As Ex3Design
        Dim d As New Ex3Design
        For Each kv In sizes
            If kv.Key.StartsWith("C") Then
                d.Columns(kv.Key) = New ColumnDef With {.B = kv.Value(0), .H = kv.Value(1), .Fc = colFc, .Rho = If(rho > 0.0, rho, 0.01), .BarDia = Ex3Evaluator.ColBarDia, .RhoDerived = rho <= 0.0}
            Else
                d.Beams(kv.Key) = New BeamDef With {.B = kv.Value(0), .H = kv.Value(1), .Fc = beamFc}
            End If
        Next
        Return d
    End Function
End Class
