Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports FemRcModel
Imports RcCore
Imports Ex2Model

'WP-4 (EX3_SPEC v0.5 §5, §6): tasarım -> maliyet (TL, ÇŞİDB 2026) ve normalize kısıtlar (g <= 0 uygun), Ö1 çarpımsal ceza F (1 + T)^2. Ön tasarım yok.
Public Class Ex3Design
    Public Columns As New Dictionary(Of String, ColumnDef)     'C1, C2, C3: B = Y boyutu, H = X boyutu (mm)
    Public Beams As New Dictionary(Of String, BeamDef)         'BG1 (6 m, X), BG2 (5 m, Y)
End Class

Public Class Ex3Options
    Public BothWindSigns As Boolean = False       'ek kapsam (±W)
    Public ReportDrift As Boolean = True          'g9 raporu (kısıt değil)
    Public G9Constraint As Boolean = False        'eskalasyon kuralı (spec §5.4): pilotta eşik aşılırsa kampanya öncesi True
    Public BeamAxial As Boolean = True
    Public DeflCheck As Boolean = True            'g5: l/480, desenli, Ie zarfı
    Public QCheck As Boolean = True
    'C-1 / C-2 / C-11 ölçüm ve eşleme anahtarları; ANA SERİDE varsayılanlar (0) kullanılır, diğerleri yalnız duyarlılık/ETABS eşleme ölçümü
    Public SwayRule As Integer = 0                'ColumnCheck3D.CheckGroup swayRule (0 ayrıştırılmış M_ns + dS M_s; 1 eski tüm-moment; 2 dS kapalı)
    Public QClassOverride As Integer = 0          'Stability3D.Assess classOverride (0 normal; 1 hepsi non-sway; 2 hepsi sway)
    Public Regime As Integer = 0                  'O-1 rejimi (0 ana; 1 hepsi brüt; 2 hepsi çatlamış)
End Class

Public Class Ex3Result
    Public Cost As CostBreakdown
    Public CostBeams, CostColumns As Double
    Public T, Fpen As Double
    Public Violations As New List(Of Tuple(Of String, Double))
    Public MaxG As New List(Of Tuple(Of String, Double))          'kısıt başına en büyük normalize değer (g = D/C - 1 türü; uygun <= 0)
    Public Governing As String                                     'baskın kısıt kimliği: en büyük g, g8 hariç (g8 = D/C - 1 - 1e-6 tasarım gereği ~ -1e-6; C-4); g8 yalnız gerçekten ihlalde (> 1e-3) aday
    Public GoverningRaw As String                                  'ham en büyük g (g8 dahil), izlenebilirlik
    Public WindBinding As Boolean                                  'rüzgârlı kombinasyon herhangi bir elemanın zarfını belirliyor mu (kiriş VEYA kolon)
    Public WindBindingBeam, WindBindingCol As Boolean              'D-5: ayrı
    Public QMax As Double, SwayCount As Integer, QNear As Boolean  'C-2: en büyük Q, sway (kat, yön) sayısı, eşik bandı (+-0,005)
    Public FibreZero As Boolean                                    'iki kiriş grubunda da lif = 0
    Public ColRes As New Dictionary(Of String, ColumnResult3D)
    Public BeamRes As New Dictionary(Of String, BeamResult3D)
    Public BeamShr As New Dictionary(Of String, BeamShearGravityResult)
    Public Analysis As Analysis3D
    Public Stability As StoreyStability3D
    Public DeflRatios As List(Of Double)                           'dAfter/(L/480) kiriş başına
    Public ConcreteM3, FormworkM2, LongKg, TieKg, FibreKg As Double
    Public ReadOnly Property SteelKg As Double
        Get
            Return LongKg + TieKg
        End Get
    End Property
End Class

Public Module Ex3Evaluator
    Public Const SteelDensity As Double = 7850.0
    Public Const StirrupCover As Double = 45.0
    Public Const HookLen As Double = 12.0
    Public Const ColBarDia As Double = 20.0
    Public Const RhoSteps As Integer = 12
    Public Const DcTol As Double = 0.000001
    Public Const G8GoverningTol As Double = 0.001          'g8 yalnız bu eşiğin üstünde baskın kısıt adayıdır (C-4)
    Public Const G5Name As String = "g5 beam deflection after attachment <= l/480 (ACI 24.2; panel live-load patterns; group Ie envelope)"

    Public Function RhoOfIdx(i As Integer) As Double
        Return 0.01 + 0.0025 * i
    End Function

    Private Function KgPerM(areaMm2 As Double) As Double
        Return areaMm2 * 1.0E-6 * SteelDensity
    End Function

    Private Function DeriveRho(a As Analysis3D, g As String, c As ColumnDef, st As StoreyStability3D, Optional swayRule As Integer = 0) As Integer
        Dim ok = Function(i As Integer) ColumnCheck3D.CheckGroup(a, g, c.B, c.H, c.Fc, RhoOfIdx(i), c.BarDia, False, st, swayRule).DcrMax <= 1.0
        If ok(0) Then Return 0
        If Not ok(RhoSteps) Then Return RhoSteps
        Dim lo As Integer = 0, hi As Integer = RhoSteps
        While hi - lo > 1
            Dim mid As Integer = (lo + hi) \ 2
            If ok(mid) Then hi = mid Else lo = mid
        End While
        Return hi
    End Function

    Public Function Defs(d As Ex3Design) As Dictionary(Of String, RcSectionDef)
        Dim r As New Dictionary(Of String, RcSectionDef)
        For Each kv In d.Columns : r(kv.Key) = New RcSectionDef With {.B = kv.Value.B, .H = kv.Value.H, .Fc = kv.Value.Fc} : Next
        For Each kv In d.Beams : r(kv.Key) = New RcSectionDef With {.B = kv.Value.B, .H = kv.Value.H, .Fc = kv.Value.Fc} : Next
        Return r
    End Function

    Public Function Evaluate(spec As FrameSpec3D, d As Ex3Design, prices As PriceSet, shear As IBeamShear, Optional opts As Ex3Options = Nothing) As Ex3Result
        If shear Is Nothing Then Throw New ArgumentNullException(NameOf(shear))
        If opts Is Nothing Then opts = New Ex3Options()
        Dim r As New Ex3Result
        Dim defs As Dictionary(Of String, RcSectionDef) = Ex3Evaluator.Defs(d)
        Dim a = Analysis3D.Analyze(spec, defs, opts.BothWindSigns, opts.Regime)
        r.Analysis = a
        Dim m = a.GrossFrame.Model
        If opts.QCheck Then r.Stability = Stability3D.Assess(a, Nothing, opts.QClassOverride)
        If r.Stability IsNot Nothing Then r.QMax = r.Stability.QMaxAll : r.SwayCount = r.Stability.SwayCount : r.QNear = r.Stability.NearThreshold
        If opts.ReportDrift AndAlso r.Stability IsNot Nothing Then Stability3D.ServiceDrift(spec, defs, r.Stability)
        For Each g In a.GrossFrame.BeamGroups
            Dim b = d.Beams(g)
            r.BeamRes(g) = BeamDesign3D.DesignGroup(a, g, b.B, b.H, b.Fc, b.Fibre, opts.BeamAxial)
            r.BeamShr(g) = BeamShear3D.Design(a, r.BeamRes(g), b.Fibre, shear)
        Next
        For Each g In a.GrossFrame.ColumnGroups
            Dim c = d.Columns(g)
            If c.RhoDerived Then c.Rho = RhoOfIdx(DeriveRho(a, g, c, r.Stability, opts.SwayRule))
            r.ColRes(g) = ColumnCheck3D.CheckGroup(a, g, c.B, c.H, c.Fc, c.Rho, c.BarDia, True, r.Stability, opts.SwayRule)
        Next
        r.WindBindingBeam = r.BeamRes.Values.Any(Function(x) x.WindGoverns)
        r.WindBindingCol = r.ColRes.Values.Any(Function(x) x.DcrMaxW > x.DcrMaxG * (1.0 + 1.0E-9))
        r.WindBinding = r.WindBindingBeam OrElse r.WindBindingCol
        r.FibreZero = d.Beams.Values.All(Function(b) b.Fibre Is Nothing OrElse b.Fibre.Params Is Nothing)

        'maliyet (spec §6; Ö2 §5.4 kuralları): beton b h L; boyuna donatı eksen boyu; kalıp kiriş (b + 2h) L, kolon 2 (b + h) L; etriye/bağ tek aralık; lif = doz x kiriş hacmi
        Dim tieKgPerM As Double = KgPerM(Math.PI * ColumnCheck3D.TieDia ^ 2 / 4.0)
        Dim stirKgPerM As Double = KgPerM(Math.PI * BarFit.StirrupDia ^ 2 / 4.0)
        For ei As Integer = 0 To m.Elements.Count - 1
            Dim e = m.Elements(ei)
            Dim L As Double = e.Length
            If a.GrossFrame.IsColumn(ei) Then
                Dim c = d.Columns(e.Group), cr = r.ColRes(e.Group)
                Dim vol As Double = c.B * c.H * 1.0E-6 * L
                Dim form As Double = 2.0 * (c.B + c.H) * 0.001 * L
                Dim longKg As Double = KgPerM(cr.AsTotal) * L
                Dim tieKg As Double = (L * 1000.0 / cr.S + 1.0) * cr.TieLenPerSet * 0.001 * tieKgPerM
                Dim cb = Cost.Member(prices, c.Fc, vol, form, tieKg, longKg, 0.0, 0.0)
                r.Cost.Concrete += cb.Concrete : r.Cost.Rebar += cb.Rebar : r.Cost.Formwork += cb.Formwork
                r.CostColumns += cb.Total
                r.ConcreteM3 += vol : r.FormworkM2 += form : r.LongKg += longKg : r.TieKg += tieKg
            Else
                Dim b = d.Beams(e.Group), br = r.BeamRes(e.Group), bs = r.BeamShr(e.Group)
                Dim vol As Double = b.B * b.H * 1.0E-6 * L
                Dim form As Double = (b.B + 2.0 * b.H) * 0.001 * L
                Dim longKg As Double = KgPerM(br.AsTop + br.AsBot) * L
                Dim setLen As Double = (2.0 * (b.B - 2.0 * StirrupCover) + 2.0 * (b.H - 2.0 * StirrupCover) + 2.0 * HookLen * BarFit.StirrupDia) * 0.001
                Dim stirKg As Double = (L * 1000.0 / bs.S + 1.0) * setLen * stirKgPerM
                Dim dose As Double = If(b.Fibre IsNot Nothing AndAlso b.Fibre.Params IsNot Nothing, b.Fibre.DoseKgM3, 0.0)
                If Double.IsInfinity(longKg) Then longKg = 0.0
                Dim cb = Cost.Member(prices, b.Fc, vol, form, stirKg, longKg, dose, vol)
                r.Cost.Concrete += cb.Concrete : r.Cost.Rebar += cb.Rebar : r.Cost.Formwork += cb.Formwork : r.Cost.Fibre += cb.Fibre
                r.CostBeams += cb.Total
                r.ConcreteM3 += vol : r.FormworkM2 += form : r.LongKg += longKg : r.TieKg += stirKg : r.FibreKg += dose * vol
            End If
        Next

        Dim viol As New List(Of IEnumerable(Of Double)), names As New List(Of String)
        Dim add = Sub(nm As String, vals As IEnumerable(Of Double))
                      names.Add(nm) : viol.Add(vals.ToList())
                  End Sub
        Dim cl = r.ColRes.Values
        add("g1 col biaxial P-M D/C (ACI 22.4, 6.6.4.5)", cl.Select(Function(x) x.DcrMax - 1.0))
        add("g6 col 2nd-order M <= 1.4 x 1st-order M (ACI 6.2.6)", cl.Select(Function(x) x.Ratio626 / ColumnCheck3D.Ratio626Limit - 1.0))
        add("g7 storey Q <= 1/3 (x and y)", If(r.Stability Is Nothing, New Double() {-1.0}, r.Stability.QX.Skip(1).Concat(r.Stability.QY.Skip(1)).Select(Function(q) q / Stability3D.QMaxMethodA - 1.0)))
        add("g2 col rho >= 1 % (ACI 10.6.1.1)", cl.Select(Function(x) x.G_RhoLow))
        add("g2 col rho <= 4 % (grid bound)", cl.Select(Function(x) x.G_RhoHigh))
        add("col shear Vs <= 0.66 sqrt(fc) b d (ACI 22.5.1.2)", cl.Select(Function(x) x.G_Crush))
        add("col tie spacing >= 50", cl.Select(Function(x) 50.0 / Math.Max(x.S, 1.0) - 1.0))
        add("g10 col bar net spacing (ACI 25.2.3)", cl.Select(Function(x) x.G10))
        Dim bl = r.BeamRes.Values
        add("g3 beam section capacity (As finite)", bl.Select(Function(x) If(x.SectionOk, -1.0, 1.0)))
        add("g3 beam eps_t >= 0.004 (ACI 9.3.3.1)", bl.Select(Function(x) If(x.EpsTOk, -1.0, 1.0)))
        add("g8 beam flexure D/C <= 1 (ACI 9.5.1; envelope incl. patterns)", bl.Select(Function(x) If(x.SectionOk AndAlso x.EpsTOk, Math.Min(x.DcFlex - (1.0 + DcTol), 10.0), -1.0)))
        add("g4 beam shear Vs <= 0.66 sqrt(fc) bw d (ACI 22.5.1.2)", r.BeamShr.Values.Select(Function(x) x.G_Crush))
        add("g4 beam stirrup spacing >= 50", r.BeamShr.Values.Select(Function(x) 50.0 / Math.Max(x.S, 1.0) - 1.0))
        add("g10 beam bar fit (ACI 25.2.1, 25.2.2; <= 2 rows; d from row centroid)", bl.Select(Function(x) If(x.SectionOk, x.G10, -1.0)))
        If opts.DeflCheck Then
            Dim sectionsOk As Boolean = bl.All(Function(x) x.SectionOk AndAlso x.EpsTOk)
            Dim vals As IEnumerable(Of Double)
            If sectionsOk Then
                r.DeflRatios = Deflection3D.PatternedEnvelope(spec, d, a, r.BeamRes)
                vals = r.DeflRatios.Select(Function(q) If(Double.IsNaN(q) OrElse Double.IsInfinity(q), 10.0, Math.Min(q - 1.0, 10.0))).ToList()
            Else
                vals = New Double() {-1.0}
            End If
            add(G5Name, vals)
        End If
        If opts.G9Constraint AndAlso r.Stability IsNot Nothing Then add("g9 top drift <= H/500 (escalated)", New Double() {r.Stability.DriftRatioMax / Stability3D.DriftLimitRatio - 1.0})
        For i As Integer = 0 To viol.Count - 1
            r.Violations.Add(Tuple.Create(names(i), Penalty.GroupViolation(viol(i))))
            r.MaxG.Add(Tuple.Create(names(i), If(viol(i).Any(), viol(i).Max(), -1.0)))
        Next
        r.GoverningRaw = r.MaxG.OrderByDescending(Function(t) t.Item2).First().Item1
        r.Governing = r.MaxG.Where(Function(t) Not (t.Item1.StartsWith("g8") AndAlso t.Item2 <= G8GoverningTol)).OrderByDescending(Function(t) t.Item2).First().Item1
        r.T = Penalty.Total(viol)
        r.Fpen = Penalty.Apply(r.Cost.Total, r.T)
        Return r
    End Function
End Module
