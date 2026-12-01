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
