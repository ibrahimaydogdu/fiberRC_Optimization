Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports FemCore
Imports FemRcModel
Imports RcCore
Imports Ex2Model
Imports Ex3Model

'PCR-Ö3-T2 (taslak kodlama, 2026-11-23): yalniz ph/8 bayragi. Kesme d'si DEGISTIRILMEDI (V2e teshis: ETABS d = h - 60; bkz. V2E_REPORT). Hicbiri makale bulgusu degildir; ETABS yok.
Module T2Tests
    Sub Run()
        Dim spec As New FrameSpec3D
        Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
        Dim xMid() As Integer = {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1}
        Dim xBig() As Integer = {6, 4, 5, 4, 3, 3, 3, 3, 3, 3, 0, 1}
        'T2a: varsayilan True (T1 davranisi)
        Program.Check("T2a Ph8Enabled varsayilan True", BeamTorsion.Ph8Enabled)
        Dim rOn As Ex3Result = prob.Evaluate(xMid)
        Dim shOn = rOn.BeamShr("BG2")
        Program.Check("T2b ph/8 acik: mid BG2 etriye araligi = ph/8 (117,5 mm) ile sinirli", Math.Abs(shOn.S - rOn.BeamRes("BG2").Torsion.Ph / 8.0) < 1.0E-6, "S " & shOn.S.ToString("F2") & " ph/8 " & (rOn.BeamRes("BG2").Torsion.Ph / 8.0).ToString("F2"))
        'T2c: kapali
        BeamTorsion.Ph8Enabled = False
        Dim rOff As Ex3Result = prob.Evaluate(xMid)
        BeamTorsion.Ph8Enabled = True
        Dim shOff = rOff.BeamShr("BG2")
        Program.Check("T2c ph/8 kapali: mid BG2 etriye araligi >= ph/8'li aralik ve <= 300", shOff.S >= shOn.S - 1.0E-9 AndAlso shOff.S <= 300.0 + 1.0E-9, "S off " & shOff.S.ToString("F2") & " on " & shOn.S.ToString("F2"))
        Program.Check("T2d ph/8 kapali: maliyet <= acik (etriye azalir)", rOff.Cost.Total <= rOn.Cost.Total + 1.0E-9, "off " & rOff.Cost.Total.ToString("F1") & " on " & rOn.Cost.Total.ToString("F1"))
        'T2e: bayrak donatiyi (Al, At/s talep, kesit As) degistirmez; yalniz aralik/etriye
        Program.Check("T2e ph/8 bayragi Al ve As'i degistirmez (BG2)", Math.Abs(rOff.BeamRes("BG2").AsTop - rOn.BeamRes("BG2").AsTop) < 1.0E-12 AndAlso Math.Abs(rOff.BeamRes("BG2").Torsion.Al - rOn.BeamRes("BG2").Torsion.Al) < 1.0E-12)
        'T2f: burulmasiz tasarimda bayrak etkisiz (big)
        Dim bOn As Ex3Result = prob.Evaluate(xBig)
        BeamTorsion.Ph8Enabled = False
        Dim bOff As Ex3Result = prob.Evaluate(xBig)
        BeamTorsion.Ph8Enabled = True
        Program.Check("T2f burulmasiz (big): bayrak maliyeti degistirmez (bit-bit)", bOn.Cost.Total = bOff.Cost.Total, "on " & bOn.Cost.Total.ToString("R") & " off " & bOff.Cost.Total.ToString("R"))
        Program.Check("T2g bayrak geri True", BeamTorsion.Ph8Enabled)
    End Sub
End Module
