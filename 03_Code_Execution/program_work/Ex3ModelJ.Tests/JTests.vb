Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports FemCore
Imports FemRcModel
Imports RcCore
Imports Ex2Model
Imports Ex3Model

'V2c J duzeltmesi testleri (2026-11-23). Bagimsiz referanslar: (1) kare icin literatur sabiti 0,140577 a^4 (Timoshenko & Goodier; ince serit sinirinda a c^3/3);
'(2) ETABS PropFrame.GetSectProps ile V2a/V2b (jfix) kosularinda OKUNAN J degerleri (dort kesit; ETABS-DOGRUDAN); (3) uretilen model kesitlerinin J'si = Saint-Venant, Roark'tan farkli.
Module JTests
    Sub Run()
        Dim jSq As Double = Ex3Torsion.SaintVenantJ(0.3, 0.3)
        Program.Near("J1 kare 0,30 m: J = 0,140577 a^4 (literatur sabiti)", jSq, 0.140577 * 0.3 ^ 4, 2.0E-5)
        Program.Near("J1 b-h simetrik", Ex3Torsion.SaintVenantJ(0.25, 0.4), Ex3Torsion.SaintVenantJ(0.4, 0.25), 1.0E-12)
        Dim strip As Double = Ex3Torsion.SaintVenantJ(1.0, 0.01)
        Program.Near("J1 ince serit siniri: a c^3 (1/3 - 0,2092 c/a)", strip, 1.0 * 0.01 ^ 3 * (1.0 / 3.0 - 0.21015 * 0.01), 2.0E-3)
        'ETABS-DOGRUDAN J (m4): C 0,30x0,30; BG1 0,40x0,30; BG2 0,35x0,30; (min) 0,30x0,25
        Dim etabs As New List(Of Tuple(Of Double, Double, Double)) From {
            Tuple.Create(0.3, 0.3, 0.0011411716385428283), Tuple.Create(0.4, 0.3, 0.0019527902806242296),
            Tuple.Create(0.35, 0.3, 0.0015360864265497275), Tuple.Create(0.3, 0.25, 0.00078029978882893124)}
        For Each t In etabs
            Dim jn As Double = Ex3Torsion.SaintVenantJ(t.Item1, t.Item2)
            Dim sec = Ex3Torsion.MakeSection("t", t.Item1 * 1000.0, t.Item2 * 1000.0, 30.0, 25.0)
            Dim rk = RcFrameBuilder.MakeSection("t", t.Item1 * 1000.0, t.Item2 * 1000.0, 30.0, 25.0)
            Dim eNew As Double = Math.Abs(sec.J / t.Item3 - 1.0), eOld As Double = Math.Abs(rk.J / t.Item3 - 1.0)
            Program.Check("J2 " & t.Item1 & "x" & t.Item2 & ": |J/J_ETABS-1| <= 0,0002 (kalibre Saint-Venant)", eNew <= 0.0002, "yeni " & (100.0 * eNew).ToString("F3") & " %, Roark " & (100.0 * eOld).ToString("F3") & " %")
            Program.Check("J2 " & t.Item1 & "x" & t.Item2 & ": yeni fark <= Roark farki", eNew <= eOld + 1.0E-12, "yeni " & (100.0 * eNew).ToString("F3") & " %, Roark " & (100.0 * eOld).ToString("F3") & " %")
            Program.Near("J2 MakeSection J = EtabsJRatio x SaintVenantJ", sec.J, Ex3Torsion.EtabsJRatio * jn, 1.0E-12)
        Next
        Dim sq = Ex3Torsion.MakeSection("t", 300.0, 300.0, 30.0, 25.0), sqRk = RcFrameBuilder.MakeSection("t", 300.0, 300.0, 30.0, 25.0)
        Program.Check("J3 mutasyon: yeni J Roark J'sinden farkli (kare 300: > %0,01)", Math.Abs(sq.J / sqRk.J - 1.0) > 1.0E-4, (100.0 * (sq.J / sqRk.J - 1.0)).ToString("F3") & " %")
        Program.Near("J3 E, G, A, I33 degismedi (kare 300): I33 = b h^3/12", sq.I33, 0.3 ^ 4 / 12.0, 1.0E-12)
        Program.Near("J3 G = E/2,4 degismedi", sq.G, sq.E / 2.4, 1.0E-12)
        'model kesitleri: uretim yolu (Combos3D.MakeSections, gross ve catlamis) tum kesitler icin Saint-Venant
        Dim spec As New FrameSpec3D
        Dim defs = Program.MidDefs()
        For Each cr In New Boolean() {False, True}
            Dim secs = RcCombos3D.MakeSections(spec, defs, cr)
            Dim ok As Boolean = True, det As String = ""
            For Each kv In secs
                Dim want As Double = Ex3Torsion.SaintVenantJ(defs(kv.Key).B / 1000.0, defs(kv.Key).H / 1000.0)
                If Math.Abs(kv.Value.J / (Ex3Torsion.EtabsJRatio * want) - 1.0) > 1.0E-12 Then ok = False : det &= kv.Key & " "
            Next
            Program.Check("J4 MakeSections (catlamis = " & cr & "): tum kesit J = kalibre Saint-Venant", ok, det)
        Next
        'servis modeli yolu (Design3D.ServiceModel): J = kalibre Saint-Venant
        Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
        Dim dz As Ex3Design = prob.Decode(New Integer() {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1})
        Dim ratio As New Dictionary(Of String, Double)
        For Each k In dz.Beams.Keys : ratio(k) = 0.35 : Next
        Dim fm As FrameModel3D = Nothing
        Deflection3D.ServiceModel(spec, dz, ratio, fm)
        Dim okS As Boolean = True
        For Each s In fm.Model.Sections
            Dim bb As Double = If(s.Name.StartsWith("C"), dz.Columns(s.Name).B, dz.Beams(s.Name).B), hh As Double = If(s.Name.StartsWith("C"), dz.Columns(s.Name).H, dz.Beams(s.Name).H)
            If Math.Abs(s.J / (Ex3Torsion.EtabsJRatio * Ex3Torsion.SaintVenantJ(bb / 1000.0, hh / 1000.0)) - 1.0) > 1.0E-12 Then okS = False
        Next
        Program.Check("J5 ServiceModel kesitleri: J = kalibre Saint-Venant", okS)
    End Sub
End Module
