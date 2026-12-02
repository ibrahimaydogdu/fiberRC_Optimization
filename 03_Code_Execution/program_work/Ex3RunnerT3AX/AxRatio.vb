Imports System
Imports System.Collections.Generic
Imports System.Globalization

'PCR-Oe3-AX (IA onayi 2026-12-02, IA-3): kiris eksenel cekme orani, YALNIZ KOSUCU GUNLUGU. DLL ve hesap degismez; rastgele sayi akisina dokunulmaz.
'axRatio_g = NtMax_g / (phi * fy * (AsTop_g + AsBot_g)); phi = 0,9; fy = BeamDesignGravity.Fy (420 MPa); NtMax [N] (GroupTension: FEM istasyon N'si cekmede +, kN x 1000),
'AsTop/AsBot [mm2] (grup tasariminin sagladigi donati). Esik 0,02 (PREREG:46). Cekme yok (NtMax = 0) -> oran 0. As sonlu degil / <= 0 (kesit yetersiz) -> oran tanimsiz (NaN), ozetlere alinmaz.
Public Module AxRatioCalc
    Public Const Phi As Double = 0.9
    Public Const Threshold As Double = 0.02

    Public Function Ratio(ntN As Double, asTop As Double, asBot As Double, fy As Double) As Double
        Dim s As Double = asTop + asBot
        If Double.IsNaN(s) OrElse Double.IsInfinity(s) OrElse s <= 0.0 Then Return Double.NaN
        Return ntN / (Phi * fy * s)
    End Function
End Module

'Kosu basina birikim (RunLog icinde kullanilir). Tum degerler gruba gore (SortedDictionary: belirlenimci sira).
Public Class AxLog
    Public ReadOnly MaxFeas As New SortedDictionary(Of String, Double)     '(i) yalniz uygun FE (T = 0) uzerinde en buyuk oran
    Public ReadOnly MaxAll As New SortedDictionary(Of String, Double)      '(ii) tum FE uzerinde en buyuk oran
    Public ReadOnly NtMaxKN As New SortedDictionary(Of String, Double)     '(iii) tum FE uzerinde en buyuk NtMax (kN)
    Public OverFeas As Integer                                             '(iv) uygun FE'lerden, herhangi bir grupta oran > 0,02 olanlarin sayisi
    Public Undefined As Integer                                            'oran tanimsiz (As sonlu degil) grup-FE sayisi

    Public Sub Add(groups As IEnumerable(Of KeyValuePair(Of String, Tuple(Of Double, Double, Double))), feasible As Boolean, fy As Double)
        Dim over As Boolean = False
        For Each kv In groups
            Dim nt As Double = kv.Value.Item1, at As Double = kv.Value.Item2, ab As Double = kv.Value.Item3
            Dim r As Double = AxRatioCalc.Ratio(nt, at, ab, fy)
            If Double.IsNaN(r) Then Undefined += 1 : Continue For
            Upd(MaxAll, kv.Key, r)
            Upd(NtMaxKN, kv.Key, nt / 1000.0)
            If feasible Then
                Upd(MaxFeas, kv.Key, r)
                If r > AxRatioCalc.Threshold Then over = True
            End If
        Next
        If over Then OverFeas += 1
    End Sub

    Private Shared Sub Upd(d As SortedDictionary(Of String, Double), k As String, v As Double)
        If Not d.ContainsKey(k) OrElse v > d(k) Then d(k) = v
    End Sub

    Public Shared Function Fmt(d As SortedDictionary(Of String, Double), Optional digits As String = "E4") As String
        If d.Count = 0 Then Return "none"
        Dim ci = CultureInfo.InvariantCulture
        Dim parts As New List(Of String)
        Dim mx As Double = Double.NegativeInfinity
        For Each kv In d
            parts.Add(kv.Key & "=" & kv.Value.ToString(digits, ci))
            mx = Math.Max(mx, kv.Value)
        Next
        parts.Add("max=" & mx.ToString(digits, ci))
        Return String.Join(",", parts)
    End Function
End Class
