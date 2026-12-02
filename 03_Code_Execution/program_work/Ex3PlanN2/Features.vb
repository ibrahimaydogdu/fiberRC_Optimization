Option Explicit On
Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports Ex2Model
Imports RcCore
Imports Ex3Model

'Ex3PlanN2: Ex3Result (FEM) -> CandFeat. ETABS YOK. Tanimlar: N2_PLAN_v2 §3, N2_PLAN_v3_REQUIREMENTS R-2/R-3 ve CLAUDE_R2_R3 notlari (N2_CODE_REPORT.md).
'R-2 (N2-E alt yuz marji, Claude onerisi, geri alinabilir): marj = AsBot (saglanan, GRUP) / (Asreq,alt(ELEMAN) + Al/2); Asreq,alt(ELEMAN) = BeamDesignGravity.RequiredFace(MuBot_eleman, NtMax_grup, b, h, DBot_grup, fc, Nothing, True);
'  MuBot_eleman = elemanin tum kombinasyon (G+W) x tum istasyon alt yuz momenti zarfi (grup zarfiyla ayni kume); ic aks = X kirisi icin 1 <= lineJ <= Ny-1, Y kirisi icin 1 <= lineI <= Nx-1 (her iki kat).
'R-3 (N2-F): Av/s ETABS sabitleriyle: d = h - 60, Vu = G oturumu (Gross) kombinasyonlari, uc istasyonlar (x = 0, L), Vc = 0,1661 sqrt(fc) b d (1 - Nt/(3,5 Ag)) (Nt: G oturumu), fyt = min(420; 413,685), phi = 0,75;
'  Av,min bolgesi: Vu > 0,5 phi Vc -> max(strength; Av,min), Av,min = AvMinPerS(b, fc, 420) (GATES_V5_READY §2 "Av,min bolgesi ETABS 420 MPa"). Oran = grup zarfi max Av/s / Av,min.
Public Module N2Features
    Public Const EtabsKappa As Double = 0.1661
    Public Const EtabsFyt As Double = 413.685
    Public Const AvMinFyt As Double = 420.0
    Public Const ShearD As Double = 60.0          'd = h - 60 (V5-KESME B tanimi; CoverCentroid)
    Public Const PhiS As Double = 0.75

    Private Function RowsOf(l As BeamLayout) As Integer
        Return If(l Is Nothing, 0, l.Rows)
    End Function

    Private Function Req(mu As Double, nt As Double, b As Double, h As Double, d As Double, fc As Double) As Double
        If mu <= 0.0 AndAlso nt <= 0.0 Then Return 0.0
        Return BeamDesignGravity.RequiredFace(mu, nt, b, h, d, fc, Nothing, True)
    End Function

    'ETABS-sabitli Av/s (mm2/mm): grup/eleman zarfi icin tek kaynak (R-3). Vu N, nt N. Dondurulen: max(strength; Av,min) ya da 0 (Av,min bolgesi disinda)
    Public Function AvsEtabs(vu As Double, nt As Double, b As Double, h As Double, fc As Double, ByRef avMin As Double) As Double
        Dim d As Double = h - ShearD
        Dim vc As Double = EtabsKappa * Math.Min(Math.Sqrt(fc), 8.3) * b * d * Math.Max(0.0, 1.0 - nt / (3.5 * b * h))
        avMin = AciBeam.AvMinPerS(b, fc, AvMinFyt)
        If vu <= 0.5 * PhiS * vc Then Return 0.0
        Dim strength As Double = Math.Max((vu / PhiS - vc) / (EtabsFyt * d), 0.0)
        Return Math.Max(strength, avMin)
    End Function

    Public Function InteriorBeamIndices(fm As FrameModel3D) As HashSet(Of Integer)
        Dim s = fm.Spec
        Dim hs As New HashSet(Of Integer)
        For fl As Integer = 1 To s.NStory
            For bay As Integer = 0 To s.NxBays - 1
                For lineJ As Integer = 1 To s.NyBays - 1
                    hs.Add(RcFrameBuilder3D.BeamIndexX(fm, bay, lineJ, fl))
                Next
            Next
            For lineI As Integer = 1 To s.NxBays - 1
                For bay As Integer = 0 To s.NyBays - 1
                    hs.Add(RcFrameBuilder3D.BeamIndexY(fm, lineI, bay, fl))
                Next
            Next
        Next
        Return hs
    End Function

    Public Function Extract(r As Ex3Result, x As Integer(), origin As String) As CandFeat
        Dim f As New CandFeat With {.X = CType(x.Clone(), Integer()), .Cost = r.Cost.Total, .T = r.T, .Origin = origin, .Governing = r.Governing}
        For Each g In r.ColRes.Keys.OrderBy(Function(k) k, StringComparer.Ordinal)
            Dim c = r.ColRes(g)
            f.Cols.Add(New ColFeat With {.Name = g, .Dc = c.DcrMax, .DcG = c.DcrMaxG, .DcW = c.DcrMaxW})
        Next
        Dim a = r.Analysis, fm = a.GrossFrame, m = fm.Model
        Dim interior = InteriorBeamIndices(fm)
        Dim gross As New List(Of Integer)
        For ci As Integer = 0 To a.Combos.Count - 1
            If a.Combos(ci).Gross Then gross.Add(ci)
        Next
        Dim avsMax As New Dictionary(Of String, Double), avMinOf As New Dictionary(Of String, Double)
        For Each g In r.BeamRes.Keys.OrderBy(Function(k) k, StringComparer.Ordinal)
            Dim br = r.BeamRes(g), bs = r.BeamShr(g)
            Dim gf As New BeamGroupFeat With {.Name = g, .TorsionRequired = br.Torsion IsNot Nothing AndAlso br.Torsion.Required, .WindGoverns = br.WindGoverns,
                .RowsTop = RowsOf(br.LayTop), .RowsBot = RowsOf(br.LayBot), .StirrupGov = bs.StirrupGov}
            If br.Torsion IsNot Nothing Then gf.PhiTthKNm = br.Torsion.PhiTth / 1.0E6 : gf.TuGroupKNm = br.Torsion.Tu / 1.0E6
            If br.SectionOk Then
                Dim alH As Double = br.AlHalf
                gf.TopFaceDc = BeamDesignGravity.FaceDc(br.MuTop, br.NtMax, br.B, br.H, br.DTop, br.AsTop - alH, br.Fc, Nothing)
                gf.BotFaceDc = BeamDesignGravity.FaceDc(br.MuBot, br.NtMax, br.B, br.H, br.DBot, br.AsBot - alH, br.Fc, Nothing)
                gf.TopFlexGov = Req(br.MuTop, br.NtMax, br.B, br.H, br.DTop, br.Fc) > AciBeam.MinAs(br.B, br.DTop, br.Fc, BeamDesignGravity.Fy) * (1.0 + 1.0E-9)
                gf.BotFlexGov = Req(br.MuBot, br.NtMax, br.B, br.H, br.DBot, br.Fc) > AciBeam.MinAs(br.B, br.DBot, br.Fc, BeamDesignGravity.Fy) * (1.0 + 1.0E-9)
            Else
                gf.TopFaceDc = Double.PositiveInfinity : gf.BotFaceDc = Double.PositiveInfinity
            End If
            f.Groups.Add(gf)
            avsMax(g) = 0.0 : avMinOf(g) = AciBeam.AvMinPerS(br.B, br.Fc, AvMinFyt)
        Next
        For ei As Integer = 0 To m.Elements.Count - 1
            If fm.IsColumn(ei) Then Continue For
            Dim e = m.Elements(ei)
            Dim br = r.BeamRes(e.Group)
            Dim muBot As Double = 0.0
            For ci As Integer = 0 To a.Combos.Count - 1
                For Each s In a.Station(ci)(ei) : muBot = Math.Max(muBot, s(5) * 1.0E6) : Next
            Next
            Dim ef As New BeamElemFeat With {.Group = e.Group, .Name = e.Name, .Interior = interior.Contains(ei), .BotMargin = Double.NaN}
            ef.TuRatio = If(br.Torsion IsNot Nothing AndAlso br.Torsion.PhiTth > 0.0, BeamTorsion.ElementEnvelope(a, ei) / br.Torsion.PhiTth, 0.0)
            If ef.Interior AndAlso br.SectionOk Then
                Dim reqE As Double = Req(muBot, br.NtMax, br.B, br.H, br.DBot, br.Fc) + br.AlHalf
                ef.BotMargin = If(reqE <= 0.0, Double.PositiveInfinity, br.AsBot / reqE)
            End If
            f.Elems.Add(ef)
            'N2-F: G oturumu, uc istasyonlar
            Dim vu As Double = 0.0, nt As Double = 0.0
            For Each ci In gross
                Dim st = a.Station(ci)(ei)
                vu = Math.Max(vu, Math.Max(Math.Abs(st(0)(1)), Math.Abs(st(st.Length - 1)(1))) * 1000.0)
                For Each s In st : nt = Math.Max(nt, s(0) * 1000.0) : Next
            Next
            Dim avm As Double
            Dim av As Double = AvsEtabs(vu, nt, br.B, br.H, br.Fc, avm)
            If av > avsMax(e.Group) Then avsMax(e.Group) = av
        Next
        For Each gf In f.Groups
            gf.AvsRatioG = If(avMinOf(gf.Name) > 0.0, avsMax(gf.Name) / avMinOf(gf.Name), 0.0)
        Next
        Return f
    End Function
End Module
