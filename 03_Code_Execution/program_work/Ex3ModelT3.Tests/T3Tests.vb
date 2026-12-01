Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports FemCore
Imports FemRcModel
Imports RcCore
Imports Ex2Model
Imports Ex3Model

'PCR-Ö3-T3 (V3a, 2026-11-23): iki calisma-zamani bayragi (NoNonSwayExemption, IncludeDD); DLL varsayilani ikisi de False (= T2). ETABS yok; hicbiri makale bulgusu degildir.
Module T3Tests
    Function CountCombos(spec As FrameSpec3D) As Integer
        Return Ex3Model.RcCombos3D.GravityCombos(Program.Frame()).Count
    End Function
    Sub Run()
        Dim spec As New FrameSpec3D
        Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
        Dim xMid() As Integer = {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1}
        Program.Check("T3a varsayilan NoNonSwayExemption = False", Not ColumnCheck3D.NoNonSwayExemption)
        Program.Check("T3b varsayilan IncludeDD = False", Not Ex3Model.RcCombos3D.IncludeDD)
        Dim rOff As Ex3Result = prob.Evaluate(xMid)
        ColumnCheck3D.NoNonSwayExemption = True
        Dim rNo As Ex3Result = prob.Evaluate(xMid)
        ColumnCheck3D.NoNonSwayExemption = False
        Dim rOff2 As Ex3Result = prob.Evaluate(xMid)
        Program.Check("T3c bayrak kapaliyken tekrar degerlendirme bit-bit ayni (durum sizmasi yok)", rOff.Cost.Total = rOff2.Cost.Total, rOff.Cost.Total.ToString("R") & " / " & rOff2.Cost.Total.ToString("R"))
        Program.Check("T3d muafiyetsiz: maliyet >= muafiyetli (delta_ns >= 1 tum kolonlarda; kolon donatisi azalmaz)", rNo.Cost.Total >= rOff.Cost.Total - 1.0E-9, "no " & rNo.Cost.Total.ToString("R") & " off " & rOff.Cost.Total.ToString("R"))
        Program.Check("T3e muafiyetsiz: T (burulma) degismez", rNo.T = rOff.T OrElse Math.Abs(rNo.T - rOff.T) < 1.0E-12, "T no " & rNo.T.ToString("R") & " off " & rOff.T.ToString("R"))
        Dim n0 As Integer = CountCombos(spec)
        Ex3Model.RcCombos3D.IncludeDD = True
        Dim n1 As Integer = CountCombos(spec)
        Dim rDd As Ex3Result = prob.Evaluate(xMid)
        Ex3Model.RcCombos3D.IncludeDD = False
        Dim n2 As Integer = CountCombos(spec)
        Program.Check("T3f dd: gravite kombinasyon sayisi 23 -> 43 -> 23", n0 = 23 AndAlso n1 = 43 AndAlso n2 = 23, n0 & "/" & n1 & "/" & n2)
        Program.Check("T3g dd: maliyet >= dd'siz (zarf genisler)", rDd.Cost.Total >= rOff.Cost.Total - 1.0E-9, "dd " & rDd.Cost.Total.ToString("R") & " off " & rOff.Cost.Total.ToString("R"))
    End Sub
End Module
