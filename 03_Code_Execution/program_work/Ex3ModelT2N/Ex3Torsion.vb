Imports System
Imports FemCore
Imports FemRcModel

'V2c J duzeltmesi (2026-11-23). Ex3ModelJ = Ex3Model (SHA 0379101b...) + bu dosya + MakeSection cagri noktalarinin (Combos3D.MakeSections, Design3D.ServiceModel) bu sarmalayiciya gecirilmesi.
'Donmus FemRcModel.dll DEGISMEZ: RcFrameBuilder.MakeSection (Roark J) cagrilir, sonra FemSection.J Saint-Venant dikdortgen serisiyle ustune yazilir.
'Formul (Timoshenko & Goodier; dikdortgen kesit, a >= c): J = a c^3 [ 1/3 - (64/pi^5) (c/a) SUM_{n=1,3,5,...} tanh(n pi a / (2 c)) / n^5 ].
'ETABS J'sine esdegerlik: ETABS PropFrame.GetSectProps J'si bu seriden %0,20-0,22 buyuk okundu (4 kesit: 0,3x0,3; 0,4x0,3; 0,35x0,3; 0,3x0,25), Roark farki %0,04-0,69 idi.
'ETABS'e J degistiricisi ATILMAZ; ETABS tarafi degismez.
'KALIBRASYON (EMPIRIK, TURETILMEDI): ETABS J / Saint-Venant seri = 1,0021936; 1,0019763; 1,0020825; 1,0020771 (ort 1,0020824; yayilim +-0,011 %; ETABS J'si sayisal, seri kapali-form degil).
'Kullanilan J = Saint-Venant x EtabsJRatio (1,00208). Amac FEM-ETABS kimlik (FE4) testinde burulma rijitligi farkini ihmal duzeyine indirmek; fiziksel dogruluk iddiasi DEGIL
'(Saint-Venant serisi ham J'dir ve ETABS'ten %0,2 dusuktur). Bagimsiz dogrulama: kalibrasyonda kullanilmayan big/ort tasarim kesitlerinin ETABS J okumasi (v2c_diag/jprobe).
Public Module Ex3Torsion
    Public Const EtabsJRatio As Double = 1.00208

    ''' <summary>Dikdortgen kesit Saint-Venant burulma sabiti (m4), b ve h herhangi sirada.</summary>
    Public Function SaintVenantJ(b As Double, h As Double) As Double
        Dim a As Double = Math.Max(b, h), c As Double = Math.Min(b, h)
        Dim s As Double = 0.0
        For n As Integer = 1 To 199 Step 2
            s += Math.Tanh(n * Math.PI * a / (2.0 * c)) / Math.Pow(n, 5)
        Next
        Return a * c ^ 3 * (1.0 / 3.0 - 64.0 / Math.Pow(Math.PI, 5) * (c / a) * s)
    End Function

    ''' <summary>RcFrameBuilder.MakeSection + J = EtabsJRatio x Saint-Venant serisi (b, h mm).</summary>
    Public Function MakeSection(name As String, bMm As Double, hMm As Double, fcMpa As Double, unitWeight As Double, Optional crackFlex As Double = 1.0) As FemSection
        Dim s As FemSection = RcFrameBuilder.MakeSection(name, bMm, hMm, fcMpa, unitWeight, crackFlex)
        s.J = EtabsJRatio * SaintVenantJ(bMm / 1000.0, hMm / 1000.0)
        Return s
    End Function
End Module

'---------------------------------------------------------------------------------------------------------------------------------------------
'V2d PCR-Ö3-T1 (2026-11-23; ic+dis hakem V2c ortak tavsiyesi, otomatik mod; IA'ya raporlanir, geri alinabilir): Ex3ModelT = Ex3ModelJ (J duzeltmesi) + bu BURULMA TASARIMI (BeamTorsion) + Design3D/BeamResult3D baglantilari. Kuvvetler (Analysis3D) DEGISMEZ.
'PCR-Ö3-T1: kiris burulma tasarimi, ACI 318M-14 (SI; N, mm, MPa). Maddeler (dogrulama durumu: V2D_REPORT.md §3):
'  22.7.4.1(a) esik: Tth = 0,083 lambda sqrt(f'c) Acp^2/pcp; Tu < phi Tth ise burulma ihmal. phi = 0,75 (21.2.1).
'  22.7.5.1 Tcr = 0,33 lambda sqrt(f'c) Acp^2/pcp (yalniz bilgi: phi Tcr).
'  22.7.3.3 uyumluluk burulmasi azaltmasi UYGULANMAZ (Tu azaltilmaz; bagayici degil: phi Tcr > Tu; muhafazakar).
'  22.7.6.1: At/s = Tu / (phi 2 Ao fyt cot(theta)); Ao = 0,85 Aoh; theta = 45 derece (22.7.6.1.2); Al = (At/s) ph (fyt/fy) cot^2(theta).
'  9.6.4.2: (Av + 2 At)/s >= max(0,062 sqrt(f'c), 0,35) bw/fyt (burulma gerekiyorsa kosulsuz).
'  9.6.4.3: Al,min = 0,42 sqrt(f'c) Acp/fy - (At/s) ph (fyt/fy); burada At/s >= 0,175 bw/fyt.
'  22.7.7.1: sqrt((Vu/(bw d))^2 + (Tu ph/(1,7 Aoh^2))^2) <= phi (Vc/(bw d) + 0,66 sqrt(f'c)) (birlesik kesit siniri).
'  9.7.6.3.3: burulma etriye araligi <= min(ph/8, 300) (T1-EK: hakem listesinde yoktu; ACI zorunlulugu).
'Aoh/ph: etriye eksen ofseti = Cover + StirrupDia/2 = 45 mm (ETABS TLngRebar 459 mm2 <-> 457,5 hesap: %0,3).
'Boyuna ek donati ETABS gibi UST/ALT yariya bolunur (Al/2 her yuze). Lifin burulma katkisi 0 (lifli kirisler dahil; beyan).
'Gruplanmis tasarim (program): Tu = grubun butun elemanlari, butun kombinasyonlar (G ve W), butun istasyonlar zarfi.
Public Class TorsionResult
    Public Acp, Pcp, Aoh, Ph, Ao As Double
    Public Tu, PhiTth, PhiTcr As Double          'N.mm
    Public Required As Boolean                   'Tu >= phi Tth
    Public AtPerSReq, AtPerS, AlReq, AlMin, Al As Double     'AtPerS = max(AtPerSReq, 0,175 bw/fyt) (yalniz Required iken); Al toplam (mm2)
    Public SMaxTorsion As Double                 'min(ph/8, 300)
End Class

Public Module BeamTorsion
    'PCR-Ö3-T2: 9.7.6.3.3 ph/8 sinirini ayri bayrak olarak acip kapatma (maliyet ayristirmasi). Varsayilan True = T1 ile birebir.
    Public Ph8Enabled As Boolean = True
    Public Const PhiT As Double = 0.75
    Public Const Fyl As Double = 420.0
    Public Const Fyt As Double = 420.0
    Public Const Lambda As Double = 1.0
    Public ReadOnly Property StirrupCentreOffset As Double
        Get
            Return BarFit.Cover + BarFit.StirrupDia / 2.0
        End Get
    End Property

    'Tu (N.mm) icin burulma tasarimi. Required = False ise Al = At/s = 0.
    Public Function Design(b As Double, h As Double, fc As Double, tuNmm As Double) As TorsionResult
        Dim r As New TorsionResult
        Dim sq As Double = Math.Min(Math.Sqrt(fc), 8.3)
        r.Acp = b * h : r.Pcp = 2.0 * (b + h)
        Dim c As Double = StirrupCentreOffset
        r.Aoh = (b - 2.0 * c) * (h - 2.0 * c) : r.Ph = 2.0 * ((b - 2.0 * c) + (h - 2.0 * c)) : r.Ao = 0.85 * r.Aoh
        r.Tu = tuNmm
        r.PhiTth = PhiT * 0.083 * Lambda * sq * r.Acp * r.Acp / r.Pcp
        r.PhiTcr = PhiT * 0.33 * Lambda * sq * r.Acp * r.Acp / r.Pcp
        r.SMaxTorsion = If(Ph8Enabled, Math.Min(r.Ph / 8.0, 300.0), 300.0)      'T2: Ph8Enabled=False -> yalniz 300 mm (ph/8 ayri bayrak; varsayilan True = T1 davranisi bit-bit)
        r.Required = tuNmm >= r.PhiTth AndAlso tuNmm > 0.0
        If Not r.Required Then Return r
        r.AtPerSReq = tuNmm / (PhiT * 2.0 * r.Ao * Fyt)
        r.AtPerS = Math.Max(r.AtPerSReq, 0.175 * b / Fyt)
        r.AlReq = r.AtPerSReq * r.Ph * (Fyt / Fyl)
        r.AlMin = Math.Max(0.0, 0.42 * sq * r.Acp / Fyl - r.AtPerS * r.Ph * (Fyt / Fyl))
        r.Al = Math.Max(r.AlReq, r.AlMin)
        Return r
    End Function

    '22.7.7.1 birlesik kesit siniri: lhs/rhs - 1 (uygun <= 0). vu N, tu N.mm, vc N (lifsiz Vc), d mm. Burulma gerekmiyorsa -1.
    Public Function CombinedG(t As TorsionResult, vu As Double, vc As Double, b As Double, d As Double, fc As Double) As Double
        If t Is Nothing OrElse Not t.Required Then Return -1.0
        Dim lhs As Double = Math.Sqrt((vu / (b * d)) ^ 2 + (t.Tu * t.Ph / (1.7 * t.Aoh * t.Aoh)) ^ 2)
        Dim rhs As Double = PhiT * (vc / (b * d) + 0.66 * Math.Sqrt(fc))
        Return lhs / rhs - 1.0
    End Function

    'Bir grubun (tum elemanlar, tum kombinasyonlar G+W, tum istasyonlar) burulma zarfi Tu (N.mm).
    Public Function GroupEnvelope(a As Analysis3D, group As String) As Double
        Dim tu As Double = 0.0
        Dim m = a.GrossFrame.Model
        For ei As Integer = 0 To m.Elements.Count - 1
            If m.Elements(ei).Group <> group Then Continue For
            tu = Math.Max(tu, ElementEnvelope(a, ei))
        Next
        Return tu
    End Function

    'Bir elemanin tum kombinasyonlar x istasyonlar |T| zarfi (N.mm).
    Public Function ElementEnvelope(a As Analysis3D, ei As Integer) As Double
        Dim tu As Double = 0.0
        For ci As Integer = 0 To a.Combos.Count - 1
            For Each s In a.Station(ci)(ei) : tu = Math.Max(tu, Math.Abs(s(3)) * 1.0E6) : Next
        Next
        Return tu
    End Function

    'Oturum (G = gross kombinasyonlar, W = catlamis) icin elemanin |T| zarfi (N.mm); T-ENV kapisi icin (Gross = gravite oturumu)
    Public Function ElementEnvelopeSession(a As Analysis3D, ei As Integer, gross As Boolean) As Double
        Dim tu As Double = 0.0
        For ci As Integer = 0 To a.Combos.Count - 1
            If a.Combos(ci).Gross <> gross Then Continue For
            For Each s In a.Station(ci)(ei) : tu = Math.Max(tu, Math.Abs(s(3)) * 1.0E6) : Next
        Next
        Return tu
    End Function
End Module
