Option Explicit On
Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq

'Ex3PlanN2 (IA-6, 2026-12-02): N2 aday sinif tanimlari (N2_PLAN v1 §3 + v2 §3) ve secim motoru. SAF MANTIK: DLL ve ETABS bagimliligi YOK (sentetik girdiyle sinanir).
'Girdi = CandFeat (FEM ozellikleri; Features.vb Ex3Result'tan uretir). ETABS ciktisina bakilmaz. n1-n9 / V2d / V2e / V2f ETABS ciktilari secimde kullanilmaz (yalniz n1-n9 x vektorleri Hamming icin).
'Hicbir sonuc makale bulgusu degildir.

Public Class ColFeat
    Public Name As String
    Public Dc, DcG, DcW As Double
End Class

Public Class BeamElemFeat
    Public Group, Name As String
    Public Interior As Boolean        'ic aks: X kirisi icin 1 <= lineJ <= Ny-1; Y kirisi icin 1 <= lineI <= Nx-1 (R-2)
    Public TuRatio As Double          'Tu_eleman / phi Tth (grup kesiti); tum kombinasyonlar G+W, tum istasyonlar
    Public BotMargin As Double        'R-2: AsBot(saglanan, grup) / (Asreq,alt(eleman Mu alt zarfi, grup d, grup Nt) + Al/2); ic aks degilse NaN
End Class

Public Class BeamGroupFeat
    Public Name As String
    Public TorsionRequired As Boolean
    Public PhiTthKNm, TuGroupKNm As Double
    Public WindGoverns As Boolean
    Public RowsTop, RowsBot As Integer
    Public TopFaceDc, BotFaceDc As Double
    Public TopFlexGov, BotFlexGov As Boolean      'yuz As,gerekli (burulma ve As,min haric) > As,min
    Public AvsRatioG As Double                    'N2-F: G oturumu grup zarfi Av/s (ETABS sabitleri) / Av,min; Av,min bolgesi degilse 0
    Public StirrupGov As String                   'program etriye aralik belirleyicisi (BeamShr.StirrupGov)
End Class

Public Class CandFeat
    Public X As Integer()
    Public Cost, T As Double
    Public Origin As String
    Public Ext As Boolean                          'havuz B genisletmesi (2 001..6 000): yalniz E ve F icin
    Public Governing As String
    Public Cols As New List(Of ColFeat)
    Public Groups As New List(Of BeamGroupFeat)
    Public Elems As New List(Of BeamElemFeat)

    Public ReadOnly Property XKey As String
        Get
            Return String.Join(",", X)
        End Get
    End Property
    Public Function CritCol() As ColFeat
        Dim best As ColFeat = Nothing
        For Each c In Cols
            If best Is Nothing OrElse c.Dc > best.Dc Then best = c
        Next
        Return best
    End Function
    Public Function ColDcMax() As Double
        Dim c = CritCol()
        Return If(c Is Nothing, Double.NaN, c.Dc)
    End Function
End Class

Public Class ClassEval
    Public Ok As Boolean
    Public Key As Double          'kucuk = daha iyi
    Public Reason As String = ""  'Ok = False ise ilk tutmayan kosul
    Public Detail As String = ""
End Class

Public Module N2Rules
    Public ReadOnly ClassOrder As String() = {"A1", "A2", "B", "C", "D", "E", "F"}
    Public Const HammingMin As Integer = 4
    Public Const A_Lo As Double = 0.975, A_Hi As Double = 1.0
    Public Const B_ColLo As Double = 0.85, B_RatioLo As Double = 1.0, B_RatioHi As Double = 1.15, B_Target As Double = 1.05
    Public Const C_WG As Double = 1.1, C_WMin As Double = 0.9
    Public Const D_Face As Double = 0.95, D_ColLo As Double = 0.85
    Public Const E_Margin As Double = 1.1, E_ColLo As Double = 0.8
    Public Const F_Ratio As Double = 1.15, F_Groups As Integer = 2
    Public Const ColHi As Double = 1.0
    'N2-F "etriye araligi belirleyici" okumasi. "default" = StirrupGov = "strength" (onceki kural, varsayilan).
    '"posthoc" = "strength" VEYA "smax(Av/s by strength)" (IA karari 2026-12-02, POST-HOC: havuz sonuclari gorulduktan sonra; havuzda 2 804 aday).
    Public FRule As String = "default"

    Public Function FStirrupOk(gov As String) As Boolean
        If gov = "strength" Then Return True
        Return FRule = "posthoc" AndAlso gov = "smax(Av/s by strength)"
    End Function

    Private Function Fmt(v As Double) As String
        Return v.ToString("R", CultureInfo.InvariantCulture)
    End Function

    Private Function Fail(reason As String) As ClassEval
        Return New ClassEval With {.Ok = False, .Reason = reason}
    End Function

    Public Function EvalClass(c As CandFeat, cls As String) As ClassEval
        If c.T <> 0.0 Then Return Fail("T <> 0 (ortak kosul)")
        Dim dcMax As Double = c.ColDcMax()
        Dim crit As ColFeat = c.CritCol()
        Select Case cls
            Case "A1", "A2"
                If Not (dcMax >= A_Lo AndAlso dcMax <= A_Hi) Then Return Fail("kolon D/C maks " & Fmt(dcMax) & " not in [0.975; 1.000]")
                If crit.DcG < crit.DcW Then Return Fail("G oturumu belirleyici degil (D/C(G) " & Fmt(crit.DcG) & " < D/C(W) " & Fmt(crit.DcW) & ")")
                Return New ClassEval With {.Ok = True, .Key = -dcMax, .Detail = "critCol=" & crit.Name & ";governing=" & c.Governing}
            Case "B"
                If Not (dcMax >= B_ColLo AndAlso dcMax <= ColHi) Then Return Fail("kolon D/C maks " & Fmt(dcMax) & " not in [0.85; 1.00]")
                Dim anyReq As Boolean = c.Groups.Any(Function(g) g.TorsionRequired)
                If Not anyReq Then Return Fail("hicbir kiris grubunda Tu >= phi Tth yok")
                Dim best As Double = Double.PositiveInfinity, bestEl As String = ""
                For Each e In c.Elems
                    If e.TuRatio >= B_RatioLo AndAlso e.TuRatio <= B_RatioHi Then
                        Dim d As Double = Math.Abs(e.TuRatio - B_Target)
                        If d < best Then best = d : bestEl = e.Name & "(" & Fmt(e.TuRatio) & ")"
                    End If
                Next
                If Double.IsPositiveInfinity(best) Then Return Fail("Tu/phiTth in [1.00; 1.15] olan eleman yok")
                Return New ClassEval With {.Ok = True, .Key = best, .Detail = "elem=" & bestEl}
            Case "C"
                Dim wg As Double = If(crit.DcG > 0.0, crit.DcW / crit.DcG, Double.PositiveInfinity)
                If Not (wg >= C_WG) Then Return Fail("D/C(W)/D/C(G) " & Fmt(wg) & " < 1.10 (kritik kolon " & crit.Name & ")")
                If Not (crit.DcW >= C_WMin) Then Return Fail("D/C(W) " & Fmt(crit.DcW) & " < 0.90")
                If Not c.Groups.Any(Function(g) g.WindGoverns) Then Return Fail("hicbir kiris grubunda ruzgar belirleyici degil")
                Return New ClassEval With {.Ok = True, .Key = -wg, .Detail = "critCol=" & crit.Name & ";W/G=" & Fmt(wg)}
            Case "D"
                If Not (dcMax >= D_ColLo AndAlso dcMax <= ColHi) Then Return Fail("kolon D/C maks " & Fmt(dcMax) & " not in [0.85; 1.00]")
                Dim best As Double = Double.NegativeInfinity, bestF As String = ""
                For Each g In c.Groups
                    If g.RowsTop = 2 AndAlso g.TopFlexGov AndAlso g.TopFaceDc >= D_Face AndAlso g.TopFaceDc > best Then best = g.TopFaceDc : bestF = g.Name & "/ust"
                    If g.RowsBot = 2 AndAlso g.BotFlexGov AndAlso g.BotFaceDc >= D_Face AndAlso g.BotFaceDc > best Then best = g.BotFaceDc : bestF = g.Name & "/alt"
                Next
                If Double.IsNegativeInfinity(best) Then Return Fail("FaceDc >= 0.95, iki sira, As > As,min kosullarini saglayan yuz yok")
                Return New ClassEval With {.Ok = True, .Key = -best, .Detail = "face=" & bestF & ";FaceDc=" & Fmt(best)}
            Case "E"
                If Not (dcMax >= E_ColLo AndAlso dcMax <= ColHi) Then Return Fail("kolon D/C maks " & Fmt(dcMax) & " not in [0.80; 1.00]")
                Dim best As Double = Double.PositiveInfinity, bestEl As String = ""
                Dim anyRows As Boolean = False
                For Each g In c.Groups
                    If g.RowsBot = 2 AndAlso g.BotFlexGov Then
                        anyRows = True
                        For Each e In c.Elems
                            If e.Group = g.Name AndAlso e.Interior AndAlso Not Double.IsNaN(e.BotMargin) AndAlso e.BotMargin <= E_Margin AndAlso e.BotMargin < best Then best = e.BotMargin : bestEl = e.Name
                        Next
                    End If
                Next
                If Not anyRows Then Return Fail("alt yuz iki sira ve As > As,min olan kiris grubu yok")
                If Double.IsPositiveInfinity(best) Then Return Fail("ic aks alt yuz marji <= 1.10 olan kiris yok")
                Return New ClassEval With {.Ok = True, .Key = best, .Detail = "elem=" & bestEl & ";margin=" & Fmt(best)}
            Case "F"
                Dim q = c.Groups.Where(Function(g) Not g.TorsionRequired AndAlso g.AvsRatioG >= F_Ratio AndAlso FStirrupOk(g.StirrupGov)).ToList()
                If q.Count < F_Groups Then Return Fail("Av/s >= 1.15 Av,min, burulmasiz, aralik=dayanim olan grup sayisi " & q.Count & " < 2")
                Dim mn As Double = q.Min(Function(g) g.AvsRatioG)
                Return New ClassEval With {.Ok = True, .Key = -mn, .Detail = "minAvsRatio=" & Fmt(mn)}
        End Select
        Throw New ArgumentException("bilinmeyen sinif " & cls)
    End Function
End Module

Public Class RefDesign
    Public Name As String
    Public X As Integer()
End Class

Public Class SelectionOutcome
    Public Picks As New Dictionary(Of String, Integer)          'sinif -> aday indeksi (yoksa anahtar yok)
    Public Status As String()()                                   '[aday][sinif sirasi]
    Public Evals As ClassEval()()                                 '[sinif sirasi][aday]
    Public Rank As Integer()()                                    '[sinif sirasi][aday] = sira (Ok olmayan -1)
End Class

Public Module N2Select
    Public Function Hamming(a As Integer(), b As Integer()) As Integer
        Dim n As Integer = 0
        For i As Integer = 0 To a.Length - 1
            If a(i) <> b(i) Then n += 1
        Next
        Return n
    End Function

    Public Function XCompare(a As Integer(), b As Integer()) As Integer
        For i As Integer = 0 To Math.Min(a.Length, b.Length) - 1
            If a(i) <> b(i) Then Return a(i).CompareTo(b(i))
        Next
        Return a.Length.CompareTo(b.Length)
    End Function

    'ilk ihlal edilen Hamming kaynagi ("n#" ya da "N2-<sinif>"), yoksa ""
    Private Function HammingViolation(x As Integer(), refs As List(Of RefDesign), picks As List(Of Tuple(Of String, Integer())), min As Integer) As String
        For Each r In refs
            If Hamming(x, r.X) < min Then Return r.Name
        Next
        For Each p In picks
            If Hamming(x, p.Item2) < min Then Return "N2-" & p.Item1
        Next
        Return ""
    End Function

    'A2: A1'den farkli kritik kolon grubu ya da baskin kisit (v1 §3)
    Private Function A2Differs(c As CandFeat, a1 As CandFeat) As Boolean
        If a1 Is Nothing Then Return True
        Return c.CritCol().Name <> a1.CritCol().Name OrElse c.Governing <> a1.Governing
    End Function

    'Secim: sira A1, A2, B, C, D, E, F; bir sinifta en iyi siradaki, Hamming >= hmin uygun aday; secilen aday sonraki siniflara atanamaz. allowExt: Ext adaylarin girebildigi siniflar.
    Public Function SelectAll(cands As List(Of CandFeat), refs As List(Of RefDesign), allowExt As ISet(Of String), Optional hmin As Integer = HammingMin) As SelectionOutcome
        Dim n As Integer = cands.Count
        Dim o As New SelectionOutcome
        ReDim o.Status(n - 1)
        For i As Integer = 0 To n - 1 : o.Status(i) = New String(N2Rules.ClassOrder.Length - 1) {} : Next
        ReDim o.Evals(N2Rules.ClassOrder.Length - 1)
        ReDim o.Rank(N2Rules.ClassOrder.Length - 1)
        Dim assigned As New Dictionary(Of Integer, String)
        Dim picks As New List(Of Tuple(Of String, Integer()))
        For ci As Integer = 0 To N2Rules.ClassOrder.Length - 1
            Dim cls As String = N2Rules.ClassOrder(ci)
            Dim ev(n - 1) As ClassEval
            For i As Integer = 0 To n - 1
                If cands(i).Ext AndAlso Not allowExt.Contains(cls) Then
                    ev(i) = New ClassEval With {.Ok = False, .Reason = "havuz B genisletmesi (2001-6000) yalniz E/F icin"}
                Else
                    ev(i) = N2Rules.EvalClass(cands(i), cls)
                End If
            Next
            o.Evals(ci) = ev
            Dim order As List(Of Integer) = Enumerable.Range(0, n).Where(Function(i) ev(i).Ok).ToList()
            order.Sort(Function(p, q)
                           Dim d As Integer = ev(p).Key.CompareTo(ev(q).Key)
                           If d <> 0 Then Return d
                           d = cands(p).Cost.CompareTo(cands(q).Cost)
                           If d <> 0 Then Return d
                           Return XCompare(cands(p).X, cands(q).X)
                       End Function)
            Dim rk(n - 1) As Integer
            For i As Integer = 0 To n - 1 : rk(i) = -1 : Next
            For k As Integer = 0 To order.Count - 1 : rk(order(k)) = k + 1 : Next
            o.Rank(ci) = rk
            Dim a1 As CandFeat = Nothing
            If o.Picks.ContainsKey("A1") Then a1 = cands(o.Picks("A1"))
            Dim picked As Integer = -1
            Dim hv(n - 1) As String, a2bad(n - 1) As Boolean
            For Each i In order
                hv(i) = HammingViolation(cands(i).X, refs, picks, hmin)
                a2bad(i) = (cls = "A2" AndAlso Not A2Differs(cands(i), a1))
            Next
            For Each i In order
                If assigned.ContainsKey(i) Then Continue For
                If hv(i) <> "" OrElse a2bad(i) Then Continue For
                picked = i : Exit For
            Next
            For i As Integer = 0 To n - 1
                If assigned.ContainsKey(i) Then
                    o.Status(i)(ci) = "atandi:" & assigned(i)
                ElseIf Not ev(i).Ok Then
                    o.Status(i)(ci) = "ozellik tutmadi: " & ev(i).Reason
                ElseIf i = picked Then
                    o.Status(i)(ci) = "SECILDI"
                ElseIf hv(i) <> "" Then
                    o.Status(i)(ci) = "Hamming<" & hmin & " (" & hv(i) & ")"
                ElseIf a2bad(i) Then
                    o.Status(i)(ci) = "A1'den ayrismiyor (kritik kolon ve baskin kisit ayni)"
                Else
                    o.Status(i)(ci) = "sinifta daha iyi sirali aday var (sira " & rk(i) & ")"
                End If
            Next
            If picked >= 0 Then
                o.Picks(cls) = picked : assigned(picked) = cls
                picks.Add(Tuple.Create(cls, cands(picked).X))
            End If
        Next
        Return o
    End Function
End Module
