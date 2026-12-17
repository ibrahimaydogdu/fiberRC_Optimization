    '==================================================================================================================================
    'V3 DEFLECTION LEG (2026-11-20, --deflection; EX2_V3_PLAN §5; supplementary, label ETABS-ESLEMELI). Separate mode: no design, no force comparison, existing modes unchanged.
    'Program side (frozen DLL Deflection2D, replicated step by step here and cross-checked against Deflection2D.PatternedEnvelope): one Ie/Ig per beam group
    '(rD: D state; rEnv: smallest over the all-loaded case and the 24 ACI 6.4.2 patterns), dAfter = 2 dD + (dDL - dD) = dD + dDL per beam and case; Xi = 2.0.
    'ETABS side: each beam is built as TWO frame objects (mid joint); beam I33 modifier = Ie/Ig of the group (analysis D: rD, SD = SW + G; analysis E: rEnv,
    'combos SV00 = SW + G + Q, SV01..SV24 = SW + G + Q_E<beams of the pattern>); columns gross; shear areas ETABS default (Timoshenko, as FemCore).
    'Two ETABS deflection definitions per beam and case (mm, downward positive):
    '  A (ETABS-DOGRUDAN): mid joint U3 relative to the chord of the end joints (includes the in-span shear deflection w L^2 / (8 G As));
    '  B (program definition on ETABS end rotations): L/8 (thI - thJ) - w L^4 / (384 E Ie) (Deflection2D.MidspanDeflection; excludes the in-span shear term).
    'Negative control (analysis D only): I22-only modifier must not change the in-plane deflection; unmodified and I33 = rD runs show the effect of the modifier.
    Public DeflMode As Boolean = False
    ReadOnly CaseX As New Dictionary(Of String, Integer())

    Class DeflCase
        Public Label As String, Combo As String
        Public Loaded As List(Of Integer)
    End Class

    Class JointVal
        Public U3, R2 As Double
    End Class

    Sub BuildEtabsDefl(m As cSapModel, cd As CaseDef, map As EtabsModelMap, halves As Dictionary(Of Integer, String()), mids As Dictionary(Of Integer, String))
        Dim a = cd.Analysis, fm = a.Frame.Model
        Chk(m.InitializeNewModel(eUnits.kN_m_C), "InitializeNewModel")
        Chk(m.File.NewGridOnly(3, 3.3, 3.3, 4, 2, 5.0, 5.0), "NewGridOnly")
        Dim mat As String = "C30"
        Dim s0 = fm.Sections(0)
        Chk(m.PropMaterial.SetMaterial(mat, eMatType.Concrete), "SetMaterial")
        Chk(m.PropMaterial.SetOConcrete_1(mat, 30000.0, False, 1.0, 2, 0, 0.002, 0.003, -0.1), "SetOConcrete_1")
        Chk(m.PropMaterial.SetMPIsotropic(mat, s0.E, 0.2, 0.00001), "SetMPIsotropic")
        Chk(m.PropMaterial.SetWeightAndMass(mat, 1, s0.UnitWeight), "SetWeightAndMass")
        For Each s In fm.Sections
            If Math.Abs(s.E - s0.E) > 1.0E-6 OrElse Math.Abs(s.UnitWeight - s0.UnitWeight) > 1.0E-9 Then P("WARNING section " & s.Name & " has another E / unit weight")
            Chk(m.PropFrame.SetRectangle(s.Name, mat, s.Depth, s.Width), "SetRectangle " & s.Name)
        Next
        Chk(m.LoadPatterns.Add("SW", eLoadPatternType.Dead, 1.0, True), "LoadPatterns SW")
        Chk(m.LoadPatterns.Add("G", eLoadPatternType.SuperDead, 0.0, True), "LoadPatterns G")
        Chk(m.LoadPatterns.Add("Q", eLoadPatternType.Live, 0.0, True), "LoadPatterns Q")
        m.LoadPatterns.SetSelfWTMultiplier("Dead", 0.0)
        For Each pt In fm.Patterns
            If pt.Name.StartsWith("Q_E") Then Chk(m.LoadPatterns.Add(pt.Name, eLoadPatternType.Live, 0.0, True), "LoadPatterns " & pt.Name)
        Next
        For ei As Integer = 0 To fm.Elements.Count - 1
            Dim e = fm.Elements(ei)
            Dim na = fm.Nodes(e.NI), nb2 = fm.Nodes(e.NJ)
            Dim nm As String = ""
            If a.Frame.IsColumn(ei) Then
                Chk(m.FrameObj.AddByCoord(na.X, na.Y, na.Z, nb2.X, nb2.Y, nb2.Z, nm, e.Section.Name, e.Name, "Global"), "AddByCoord " & e.Name)
                map.Frames(ei) = nm
                Dim p1 As String = "", p2 As String = ""
                Chk(m.FrameObj.GetPoints(nm, p1, p2), "GetPoints")
                map.Points(e.NI) = p1 : map.Points(e.NJ) = p2
                Chk(m.FrameObj.SetEndLengthOffset(nm, False, 0.0, 0.0, 0.0), "SetEndLengthOffset " & nm)
            Else
                Dim xm As Double = 0.5 * (na.X + nb2.X), ym As Double = 0.5 * (na.Y + nb2.Y), zm As Double = 0.5 * (na.Z + nb2.Z)
                Dim n1 As String = "", n2 As String = ""
                Chk(m.FrameObj.AddByCoord(na.X, na.Y, na.Z, xm, ym, zm, n1, e.Section.Name, e.Name & "a", "Global"), "AddByCoord " & e.Name & "a")
                Chk(m.FrameObj.AddByCoord(xm, ym, zm, nb2.X, nb2.Y, nb2.Z, n2, e.Section.Name, e.Name & "b", "Global"), "AddByCoord " & e.Name & "b")
                halves(ei) = {n1, n2}
                map.Frames(ei) = n1
                Dim pa As String = "", pm As String = "", pm2 As String = "", pb As String = ""
                Chk(m.FrameObj.GetPoints(n1, pa, pm), "GetPoints a")
                Chk(m.FrameObj.GetPoints(n2, pm2, pb), "GetPoints b")
                If pm <> pm2 Then Throw New InvalidOperationException("mid joint not shared for " & e.Name)
                map.Points(e.NI) = pa : map.Points(e.NJ) = pb : mids(ei) = pm
                For Each h In halves(ei) : Chk(m.FrameObj.SetEndLengthOffset(h, False, 0.0, 0.0, 0.0), "SetEndLengthOffset " & h) : Next
            End If
        Next
        For ni As Integer = 0 To fm.Nodes.Count - 1
            Dim n = fm.Nodes(ni)
            Dim r(5) As Boolean
            For k As Integer = 0 To 5 : r(k) = n.Restraint(k) : Next
            Chk(m.PointObj.SetRestraint(map.Points(ni), r), "SetRestraint " & n.Name)
        Next
        For Each pt In fm.Patterns
            For Each dl In pt.DistLoads
                If a.Frame.IsColumn(dl.Element) Then
                    Chk(m.FrameObj.SetLoadDistributed(map.Frames(dl.Element), pt.Name, 1, dl.Dir, dl.D1, dl.D2, dl.V1, dl.V2, If(dl.IsGlobal, "Global", "Local"), dl.Relative, True), "SetLoadDistributed col")
                Else
                    If Not (dl.Relative AndAlso dl.D1 = 0.0 AndAlso dl.D2 = 1.0 AndAlso dl.V1 = dl.V2) Then Throw New InvalidOperationException("beam load is not a full-length uniform load: " & pt.Name)
                    For Each h In halves(dl.Element)
                        Chk(m.FrameObj.SetLoadDistributed(h, pt.Name, 1, dl.Dir, 0.0, 1.0, dl.V1, dl.V2, If(dl.IsGlobal, "Global", "Local"), True, True), "SetLoadDistributed beam")
                    Next
                End If
            Next
            If pt.PointLoads.Count > 0 OrElse pt.NodalLoads.Count > 0 Then P("WARNING pattern " & pt.Name & " has point/nodal loads (not exported)")
        Next
    End Sub

    Function ReadJoints(m As cSapModel, joints As IEnumerable(Of String), combos As IEnumerable(Of String)) As Dictionary(Of String, Dictionary(Of String, JointVal))
        Dim res As New Dictionary(Of String, Dictionary(Of String, JointVal))
        m.Results.Setup.DeselectAllCasesAndCombosForOutput()
        For Each c In combos : Chk(m.Results.Setup.SetComboSelectedForOutput(c, True), "SetComboSelectedForOutput " & c) : Next
        For Each j In joints.Distinct()
            Dim n As Integer, ob() As String = Nothing, el() As String = Nothing, lc() As String = Nothing, st() As String = Nothing, sn() As Double = Nothing
            Dim u1() As Double = Nothing, u2() As Double = Nothing, u3() As Double = Nothing, r1() As Double = Nothing, r2() As Double = Nothing, r3() As Double = Nothing
            Chk(m.Results.JointDispl(j, eItemTypeElm.ObjectElm, n, ob, el, lc, st, sn, u1, u2, u3, r1, r2, r3), "JointDispl " & j)
            Dim d As New Dictionary(Of String, JointVal)
            For i As Integer = 0 To n - 1 : d(lc(i)) = New JointVal With {.U3 = u3(i), .R2 = r2(i)} : Next
            res(j) = d
        Next
        Return res
    End Function

    Sub RunDeflection(m As cSapModel, cd As CaseDef, x As Integer())
        Dim name As String = cd.Name
        P("================ deflection leg " & name & " ================")
        Dim spec As New FrameSpec2D With {.Groups = 9}
        Dim isFibre As Boolean = x.Length = 24
        Dim prob As New Ex2Problem(spec, New PriceSet With {.Fibre = If(name.StartsWith("F0"), 0.0, 90.0)}, isFibre, ShearModels.ByName("delta", isFibre), 1.0)
        prob.Opts.QCheck = True : prob.Opts.Patterned = True : prob.Opts.BeamAxial = True : prob.Opts.FlexCheck = True : prob.Opts.DeflCheck = True : prob.Opts.DeflPatterned = True
        Dim d = prob.Decode(x)
        Dim res = cd.Result
        Dim a = cd.Analysis, fm = a.Frame.Model
        Dim beamEls As New List(Of Integer)
        For ei As Integer = 0 To fm.Elements.Count - 1
            If Not a.Frame.IsColumn(ei) Then beamEls.Add(ei)
        Next
        Dim pSW As Integer = fm.PatternIndex("SW"), pG As Integer = fm.PatternIndex("G")
        'cases: all loaded + 24 patterns
        Dim cases As New List(Of DeflCase)
        cases.Add(New DeflCase With {.Label = "ALL", .Combo = "SV00", .Loaded = New List(Of Integer)(beamEls)})
        Dim kk As Integer = 0
        For Each c In RcCombos2D.PatternCombos(a.Frame)
            kk += 1
            cases.Add(New DeflCase With {.Label = "PAT" & kk.ToString("00"), .Combo = "SV" & kk.ToString("00"), .Loaded = New List(Of Integer)(c.QOn)})
        Next
        'program Ie ratios (replica of Deflection2D.PatternedEnvelope)
        Dim mBase As New Dictionary(Of Integer, Double()), mQ As New Dictionary(Of Long, Double())
        For Each ei In beamEls
            Dim xs = a.StationX(ei)
            Dim s0 = a.Fs.StationForces(a.R, pSW, ei, xs), s1 = a.Fs.StationForces(a.R, pG, ei, xs)
            Dim b(xs.Length - 1) As Double
            For j As Integer = 0 To xs.Length - 1 : b(j) = s0(j)(5) + s1(j)(5) : Next
            mBase(ei) = b
            For Each e2 In beamEls
                Dim sq = a.Fs.StationForces(a.R, fm.PatternIndex("Q_E" & e2), ei, xs)
                Dim q(xs.Length - 1) As Double
                For j As Integer = 0 To xs.Length - 1 : q(j) = sq(j)(5) : Next
                mQ(CLng(ei) * 100000L + e2) = q
            Next
        Next
        Dim ratioOf = Function(g As String, qon As List(Of Integer)) As Double
                          Dim bd = d.Beams(g), br = res.BeamRes(g)
                          Dim neg As Double = 0.0, pos As Double = 0.0
                          For Each ei In beamEls
                              If fm.Elements(ei).Group <> g Then Continue For
                              Dim b = mBase(ei)
                              For j As Integer = 0 To b.Length - 1
                                  Dim m3 As Double = b(j)
                                  For Each e2 In qon : m3 += mQ(CLng(ei) * 100000L + e2)(j) : Next
                                  neg = Math.Max(neg, -m3) : pos = Math.Max(pos, m3)
                              Next
                          Next
                          Dim igL As Double = bd.B * bd.H ^ 3 / 12.0
                          Return 0.5 * (Deflection2D.Ie(bd.B, bd.H, br.D, br.AsTop, bd.Fc, neg * 1.0E6) + Deflection2D.Ie(bd.B, bd.H, br.D, br.AsBot, bd.Fc, pos * 1.0E6)) / igL
                      End Function
        Dim rD As New Dictionary(Of String, Double), rEnv As New Dictionary(Of String, Double)
        For Each g In a.Frame.BeamGroups
            rD(g) = ratioOf(g, New List(Of Integer))
            Dim mn As Double = Double.MaxValue
            For Each cs In cases : mn = Math.Min(mn, ratioOf(g, cs.Loaded)) : Next
            rEnv(g) = mn
            P("   group " & g & ": Ie/Ig D = " & F(rD(g), "F6") & ", envelope = " & F(rEnv(g), "F6") & " (" & F(d.Beams(g).B, "F0") & "x" & F(d.Beams(g).H, "F0") & ", d " & F(res.BeamRes(g).D, "F1") & ", AsTop " & F(res.BeamRes(g).AsTop, "F1") & ", AsBot " & F(res.BeamRes(g).AsBot, "F1") & ")")
        Next
        'program deflections
        Dim secsD As New Dictionary(Of String, FemSection), secsE As New Dictionary(Of String, FemSection)
        For Each kv In d.Columns
            secsD(kv.Key) = RcFrameBuilder.MakeSection(kv.Key, kv.Value.B, kv.Value.H, kv.Value.Fc, spec.ConcreteUnitWeight, 1.0)
            secsE(kv.Key) = RcFrameBuilder.MakeSection(kv.Key, kv.Value.B, kv.Value.H, kv.Value.Fc, spec.ConcreteUnitWeight, 1.0)
        Next
        For Each kv In d.Beams
            secsD(kv.Key) = RcFrameBuilder.MakeSection(kv.Key, kv.Value.B, kv.Value.H, kv.Value.Fc, spec.ConcreteUnitWeight, rD(kv.Key))
            secsE(kv.Key) = RcFrameBuilder.MakeSection(kv.Key, kv.Value.B, kv.Value.H, kv.Value.Fc, spec.ConcreteUnitWeight, rEnv(kv.Key))
        Next
        Dim fmD = RcFrameBuilder2D.Build(spec, secsD)
        Dim rrD = New FemStatic(fmD.Model).Solve()
        If rrD.Failed Then Throw New InvalidOperationException("deflection D model failed")
        Dim uD As Double() = New Double(rrD.U(fmD.Model.PatternIndex("SW")).Length - 1) {}
        For k As Integer = 0 To uD.Length - 1 : uD(k) = rrD.U(fmD.Model.PatternIndex("SW"))(k) + rrD.U(fmD.Model.PatternIndex("G"))(k) : Next
        Dim fmE = RcFrameBuilder2D.Build(spec, secsE)
        For Each ei In beamEls
            Dim pq As New FemPattern With {.Name = "QD_E" & ei, .SelfWeightMultiplier = 0.0}
            pq.DistLoads.Add(New FemDistLoad With {.Element = ei, .Dir = 10, .IsGlobal = True, .Relative = True, .D1 = 0, .D2 = 1, .V1 = spec.LiveLine, .V2 = spec.LiveLine})
            fmE.Model.Patterns.Add(pq)
        Next
        Dim rrE = New FemStatic(fmE.Model).Solve()
        If rrE.Failed Then Throw New InvalidOperationException("deflection envelope model failed")
        Dim ecm As New Dictionary(Of Integer, Double), igM As New Dictionary(Of Integer, Double), wSelf As New Dictionary(Of Integer, Double)
        For Each ei In beamEls
            Dim bd = d.Beams(fm.Elements(ei).Group)
            ecm(ei) = 4700.0 * Math.Sqrt(bd.Fc) * 1000.0
            igM(ei) = bd.B * bd.H ^ 3 / 12.0 * 1.0E-12
            wSelf(ei) = spec.ConcreteUnitWeight * bd.B * bd.H * 1.0E-6
        Next
        Dim progD As New Dictionary(Of Integer, Double), progDL As New Dictionary(Of Integer, Double())
        Dim uDa()() As Double = {uD}
        For Each ei In beamEls
            progD(ei) = Deflection2D.MidspanDeflection(uDa, fmD, ei, wSelf(ei) + spec.DeadLine, ecm(ei) * igM(ei) * rD(fm.Elements(ei).Group)) * 1000.0
            progDL(ei) = New Double(cases.Count - 1) {}
        Next
        For ci As Integer = 0 To cases.Count - 1
            Dim n As Integer = rrE.U(fmE.Model.PatternIndex("SW")).Length
            Dim u(n - 1) As Double
            For k As Integer = 0 To n - 1 : u(k) = rrE.U(fmE.Model.PatternIndex("SW"))(k) + rrE.U(fmE.Model.PatternIndex("G"))(k) : Next
            For Each e2 In cases(ci).Loaded
                Dim uq = rrE.U(fmE.Model.PatternIndex("QD_E" & e2))
                For k As Integer = 0 To n - 1 : u(k) += uq(k) : Next
            Next
            Dim ua()() As Double = {u}
            For Each ei In beamEls
                progDL(ei)(ci) = Deflection2D.MidspanDeflection(ua, fmE, ei, wSelf(ei) + spec.DeadLine + If(cases(ci).Loaded.Contains(ei), spec.LiveLine, 0.0), ecm(ei) * igM(ei) * rEnv(fm.Elements(ei).Group)) * 1000.0
            Next
        Next
        Dim dllRatio = Deflection2D.PatternedEnvelope(spec, d, res)
        Dim maxDllDiff As Double = 0.0, progWorst As Double = 0.0
        Dim progRatio As New Dictionary(Of Integer, Double)
        For bi As Integer = 0 To beamEls.Count - 1
            Dim ei = beamEls(bi)
            Dim lim As Double = fm.Elements(ei).Length * 1000.0 / 480.0
            Dim wr As Double = Double.NegativeInfinity
            For ci As Integer = 0 To cases.Count - 1 : wr = Math.Max(wr, (progD(ei) + progDL(ei)(ci)) / lim) : Next
            progRatio(ei) = wr : progWorst = Math.Max(progWorst, wr)
            maxDllDiff = Math.Max(maxDllDiff, Math.Abs(wr - dllRatio(bi)))
        Next
        P("program side: worst l/480 ratio " & F(progWorst, "F4") & " (replica) vs DLL PatternedEnvelope worst " & F(dllRatio.Max(), "F4") & "; max element difference replica-DLL " & F(maxDllDiff, "E2"))

        'ETABS model
        Dim map As New EtabsModelMap, halves As New Dictionary(Of Integer, String()), mids As New Dictionary(Of Integer, String)
        BuildEtabsDefl(m, cd, map, halves, mids)
        Chk(m.RespCombo.Add("SD", 0), "RespCombo.Add SD")
        Chk(m.RespCombo.SetCaseList("SD", eCNameType.LoadCase, "SW", 1.0), "SD SW") : Chk(m.RespCombo.SetCaseList("SD", eCNameType.LoadCase, "G", 1.0), "SD G")
        For Each cs In cases
            Chk(m.RespCombo.Add(cs.Combo, 0), "RespCombo.Add " & cs.Combo)
            Chk(m.RespCombo.SetCaseList(cs.Combo, eCNameType.LoadCase, "SW", 1.0), cs.Combo & " SW") : Chk(m.RespCombo.SetCaseList(cs.Combo, eCNameType.LoadCase, "G", 1.0), cs.Combo & " G")
            If cs.Label = "ALL" Then
                Chk(m.RespCombo.SetCaseList(cs.Combo, eCNameType.LoadCase, "Q", 1.0), cs.Combo & " Q")
            Else
                For Each e2 In cs.Loaded : Chk(m.RespCombo.SetCaseList(cs.Combo, eCNameType.LoadCase, "Q_E" & e2, 1.0), cs.Combo & " Q_E") : Next
            End If
        Next
        Chk(m.File.Save(Path.Combine(workDir, "ex2_" & name & "_defl.edb")), "Save")
        Chk(m.Analyze.SetRunCaseFlag("Modal", False, False), "run flag Modal off")
        Dim setMods = Sub(kind As String, ratio As Dictionary(Of String, Double))
                          For Each ei In beamEls
                              Dim r As Double = If(kind = "none", 1.0, ratio(fm.Elements(ei).Group))
                              Dim mods() As Double = {1.0, 1.0, 1.0, 1.0, If(kind = "I22", r, 1.0), If(kind = "I33", r, 1.0), 1.0, 1.0}
                              For Each h In halves(ei) : Chk(m.FrameObj.SetModifiers(h, mods, eItemType.Objects), "SetModifiers " & h) : Next
                          Next
                      End Sub
        Dim allJoints As New List(Of String)
        For Each ei In beamEls
            allJoints.Add(map.Points(fm.Elements(ei).NI)) : allJoints.Add(map.Points(fm.Elements(ei).NJ)) : allJoints.Add(mids(ei))
        Next
        'definitions A (mid joint) and B (program formula on end rotations); EI = Ec Ig ratio, w in kN/m
        Dim defA = Function(jv As Dictionary(Of String, Dictionary(Of String, JointVal)), ei As Integer, cmb As String) As Double
                       Dim e = fm.Elements(ei)
                       Dim ui As Double = jv(map.Points(e.NI))(cmb).U3, uj As Double = jv(map.Points(e.NJ))(cmb).U3, um As Double = jv(mids(ei))(cmb).U3
                       Return -(um - 0.5 * (ui + uj)) * 1000.0
                   End Function
        Dim defB = Function(jv As Dictionary(Of String, Dictionary(Of String, JointVal)), ei As Integer, cmb As String, w As Double, ratio As Double) As Double
                       Dim e = fm.Elements(ei)
                       Dim thI As Double = -jv(map.Points(e.NI))(cmb).R2, thJ As Double = -jv(map.Points(e.NJ))(cmb).R2
                       Dim L As Double = e.Length
                       Return -(L / 8.0 * (thI - thJ) - w * L ^ 4 / (384.0 * ecm(ei) * igM(ei) * ratio)) * 1000.0
                   End Function
        Dim solve = Sub()
                        Chk(m.Analyze.RunAnalysis(), "RunAnalysis")
                    End Sub
        'analysis D variants: unmodified, I22 only (negative control), I33 = rD
        Dim dA0 As New Dictionary(Of Integer, Double), dA22 As New Dictionary(Of Integer, Double), dA33 As New Dictionary(Of Integer, Double), dB33 As New Dictionary(Of Integer, Double)
        setMods("none", Nothing) : solve()
        Dim jv0 = ReadJoints(m, allJoints, {"SD"})
        For Each ei In beamEls : dA0(ei) = defA(jv0, ei, "SD") : Next
        setMods("I22", rD) : solve()
        Dim jv22 = ReadJoints(m, allJoints, {"SD"})
        For Each ei In beamEls : dA22(ei) = defA(jv22, ei, "SD") : Next
        setMods("I33", rD) : solve()
        Dim jv33 = ReadJoints(m, allJoints, {"SD"})
        For Each ei In beamEls
            dA33(ei) = defA(jv33, ei, "SD")
            dB33(ei) = defB(jv33, ei, "SD", wSelf(ei) + spec.DeadLine, rD(fm.Elements(ei).Group))
        Next
        Dim ncMaxAbs As Double = 0.0, ncMaxRelChange As Double = 0.0, ncMinRelChange As Double = Double.MaxValue
        For Each ei In beamEls
            ncMaxAbs = Math.Max(ncMaxAbs, Math.Abs(dA22(ei) - dA0(ei)))
            Dim rc As Double = Math.Abs(dA33(ei) - dA0(ei)) / Math.Max(Math.Abs(dA0(ei)), 1.0E-12)
            ncMaxRelChange = Math.Max(ncMaxRelChange, rc) : ncMinRelChange = Math.Min(ncMinRelChange, rc)
        Next
        P("negative control (analysis D, definition A): max |dD(I22-only) - dD(unmodified)| = " & F(ncMaxAbs, "E3") & " mm; relative change of dD with I33 = rD vs unmodified: min " & F(ncMinRelChange, "P2") & ", max " & F(ncMaxRelChange, "P2"))
        'analysis E: I33 = rEnv, all combos
        setMods("I33", rEnv) : solve()
        Dim jvE = ReadJoints(m, allJoints, cases.Select(Function(c) c.Combo))
        Dim worstA As New Dictionary(Of Integer, Double), worstB As New Dictionary(Of Integer, Double)
        Dim maxRelDiffB As Double = 0.0, maxAbsDiffB As Double = 0.0, maxRelDiffA As Double = 0.0, maxShearErr As Double = 0.0, maxShear As Double = 0.0, worstBCase As String = ""
        Using w As New StreamWriter(Path.Combine(outDir, name & "_deflection.csv"))
            w.WriteLine("element,group,span_m,case,IeIg_D,IeIg_env,dD_prog_mm,dDL_prog_mm,dAfter_prog_mm,ratio480_prog,dD_B_mm,dDL_B_mm,dAfter_B_mm,ratio480_B,dD_A_mm,dDL_A_mm,dAfter_A_mm,ratio480_A,shear_term_analytic_mm")
            For Each ei In beamEls
                Dim e = fm.Elements(ei)
                Dim lim As Double = e.Length * 1000.0 / 480.0
                worstA(ei) = Double.NegativeInfinity : worstB(ei) = Double.NegativeInfinity
                Dim bd = d.Beams(e.Group)
                Dim gShear As Double = ecm(ei) / 2.4 * (5.0 / 6.0 * bd.B * bd.H * 1.0E-6)
                For ci As Integer = 0 To cases.Count - 1
                    Dim cmb As String = cases(ci).Combo
                    Dim wDL As Double = wSelf(ei) + spec.DeadLine + If(cases(ci).Loaded.Contains(ei), spec.LiveLine, 0.0)
                    Dim dDLA As Double = defA(jvE, ei, cmb), dDLB As Double = defB(jvE, ei, cmb, wDL, rEnv(e.Group))
                    Dim dAfP As Double = progD(ei) + progDL(ei)(ci)
                    Dim dAfB As Double = dB33(ei) + dDLB, dAfA As Double = dA33(ei) + dDLA
                    Dim shearTerm As Double = wDL * e.Length ^ 2 / (8.0 * gShear) * 1000.0
                    w.WriteLine(String.Join(",", e.Name, e.Group, F(e.Length, "F3"), cases(ci).Label, F(rD(e.Group), "F6"), F(rEnv(e.Group), "F6"), F(progD(ei), "F4"), F(progDL(ei)(ci), "F4"), F(dAfP, "F4"), F(dAfP / lim, "F5"), F(dB33(ei), "F4"), F(dDLB, "F4"), F(dAfB, "F4"), F(dAfB / lim, "F5"), F(dA33(ei), "F4"), F(dDLA, "F4"), F(dAfA, "F4"), F(dAfA / lim, "F5"), F(shearTerm, "F4")))
                    worstA(ei) = Math.Max(worstA(ei), dAfA / lim) : worstB(ei) = Math.Max(worstB(ei), dAfB / lim)
                    Dim rel As Double = Math.Abs(dAfB - dAfP) / Math.Abs(dAfP)
                    If rel > maxRelDiffB Then maxRelDiffB = rel : worstBCase = e.Name & " " & cases(ci).Label
                    maxAbsDiffB = Math.Max(maxAbsDiffB, Math.Abs(dAfB - dAfP))
                    maxRelDiffA = Math.Max(maxRelDiffA, Math.Abs(dAfA - dAfP) / Math.Abs(dAfP))
                    'A - B should equal the in-span shear deflection (D part: wD; DL part: wDL)
                    Dim shD As Double = (wSelf(ei) + spec.DeadLine) * e.Length ^ 2 / (8.0 * gShear) * 1000.0
                    maxShearErr = Math.Max(maxShearErr, Math.Abs((dAfA - dAfB) - (shD + shearTerm)))
                    maxShear = Math.Max(maxShear, shD + shearTerm)
                Next
            Next
        End Using
        Dim wA As Double = worstA.Values.Max(), wB As Double = worstB.Values.Max()
        P("RESULT " & name & ": worst l/480 ratio program " & F(progWorst, "F4") & " | ETABS-B (program definition on ETABS rotations) " & F(wB, "F4") & " | ETABS-A (mid joint, includes in-span shear) " & F(wA, "F4"))
        P("RESULT " & name & ": B vs program: max |d dAfter| " & F(maxAbsDiffB, "E3") & " mm, max relative " & F(maxRelDiffB, "P4") & " (" & worstBCase & "); A vs program max relative " & F(maxRelDiffA, "P3") & "; (A - B) vs analytic in-span shear term: max error " & F(maxShearErr, "E3") & " mm, largest shear term in dAfter " & F(maxShear, "F4") & " mm")
        For Each ei In beamEls
            P("   " & fm.Elements(ei).Name & " " & fm.Elements(ei).Group & " L " & F(fm.Elements(ei).Length, "F2") & " ratio: program " & F(progRatio(ei), "F4") & ", B " & F(worstB(ei), "F4") & ", A " & F(worstA(ei), "F4"))
        Next
        Chk(m.File.Save(Path.Combine(workDir, "ex2_" & name & "_defl.edb")), "Save after")
    End Sub

