Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Threading.Tasks
Imports FemRcModel
Imports Ex2Model
Imports Ex3Model

'PCR-Oe3-AX KOPYASI (2026-12-02, IA-3 onayli): Ex3RunnerT3 + yalniz gunluk alani axRatio (AxRatio.vb); DLL ve optimizasyon akisi degismez.
'WP-4 (EX3_SPEC v0.5 §9 iş 7, EX3_CAMPAIGN_PREREG v0.2 §4): Ex3 koşucu. BU OTURUMDA KOŞU/KAMPANYA YOK; kod yalnız derlenir ve --evalonly ile sınanır.
'Kullanım: Ex3Runner --evalonly <dosya> [--fibre 0|1] [--fullbox 0|1] [--fr 1.0] [--fibreprice 90] [--drift 1] [--g9 0] [--signs 0] [--axial 1] [--defl 1]
'          Ex3Runner --method YAKO|BTO|ATO|ALL --fibre 0|1 --runs 30 --fes 10000 --seed0 1000 --dop 8 --out <dir>   (kampanya: pilot + IA onayı sonrası; BTO/ATO tüm-boyut)
'Günlük alanları (prereg §4): koşu/tohum, yöntem, senaryo, FE sayacı, anlık en iyi uygun maliyet (geçmiş), x vektörü (12 + lif), uygunluk bayrağı, kısıt başına en büyük g (g1-g10),
'baskın kısıt kimliği, rüzgâr-bağlayıcı bayrağı, lif = 0 bayrağı, FE başına süre, program/DLL SHA-256, ETABS sürümü (kullanılmadı).
Class RunLog
    Public Fe, NFeas, FirstFeas, Feas100 As Integer
    Public BestFeas As Double = Double.PositiveInfinity
    Public BestFeasX As Integer() = Nothing                'C-5: en iyi UYGUN tasarım (T = 0) vektörü; V3 (ETABS yeniden analiz) bunu kullanır
    Public ReadOnly FeasHist As New List(Of Tuple(Of Integer, Double))
    Public ReadOnly Viol As New SortedDictionary(Of String, Integer)
    Public ReadOnly Gov As New SortedDictionary(Of String, Integer)           'baskın kısıt (g8 hariç; C-4), tüm FE
    Public ReadOnly GovFeas As New SortedDictionary(Of String, Integer)       'baskın kısıt (g8 hariç), yalnız uygun FE
    Public WindBindingFe, WindBindingBeamFe, WindBindingColFe, WindBindingFeasFe As Integer
    Public SwayFe, QNearFe As Integer                                          'C-2: en az bir sway (kat, yön) olan FE; Q eşik bandında olan FE
    Public QMaxSeen As Double
    Public DriftFeasMax As Double, DriftFeasOver As Integer                    'g9 kural tanımı: yalnız uygun (T = 0) tasarımlar; oran = Delta_top / H; eşik H/500
    Public Errors As Integer
    Public LastError As String = ""
    Public ReadOnly Ax As New AxLog                                            'PCR-Oe3-AX: kiris eksenel cekme orani (yalniz gunluk; arama akisina girmez)
    Public AxFail As Integer
    Public Sub AddError(x As Integer(), ex As Exception)
        Fe += 1 : Errors += 1
        LastError = ex.GetType().Name & ": " & ex.Message.Replace(","c, ";"c).Replace(vbCr, " ").Replace(vbLf, " ") & " @x=" & String.Join(" ", x)
    End Sub
    Public Sub Add(r As Ex3Result, x As Integer())
        Fe += 1
        For Each v In r.Violations
            If v.Item2 > 0.0 Then Viol(v.Item1) = If(Viol.ContainsKey(v.Item1), Viol(v.Item1) + 1, 1)
        Next
        Gov(r.Governing) = If(Gov.ContainsKey(r.Governing), Gov(r.Governing) + 1, 1)
        If r.WindBinding Then WindBindingFe += 1
        If r.WindBindingBeam Then WindBindingBeamFe += 1
        If r.WindBindingCol Then WindBindingColFe += 1
        If r.SwayCount > 0 Then SwayFe += 1
        If r.QNear Then QNearFe += 1
        QMaxSeen = Math.Max(QMaxSeen, r.QMax)
        If r.T = 0.0 Then
            NFeas += 1
            GovFeas(r.Governing) = If(GovFeas.ContainsKey(r.Governing), GovFeas(r.Governing) + 1, 1)
            If r.WindBinding Then WindBindingFeasFe += 1
            If r.Stability IsNot Nothing Then
                DriftFeasMax = Math.Max(DriftFeasMax, r.Stability.DriftRatioMax)
                If r.Stability.DriftRatioMax > Ex3Model.Stability3D.DriftLimitRatio Then DriftFeasOver += 1
            End If
            If FirstFeas = 0 Then FirstFeas = Fe
            If Fe <= 100 Then Feas100 += 1
            If r.Cost.Total < BestFeas Then BestFeas = r.Cost.Total : BestFeasX = CType(x.Clone(), Integer()) : FeasHist.Add(Tuple.Create(Fe, BestFeas))
        End If
        Try
            Ax.Add(AxGroups(r), r.T = 0.0, BeamDesignGravity.Fy)
        Catch
            AxFail += 1       'gunluk hatasi arama akisini etkilemez (sayac raporlanir)
        End Try
    End Sub
    Public Shared Function AxGroups(r As Ex3Result) As List(Of KeyValuePair(Of String, Tuple(Of Double, Double, Double)))
        Dim l As New List(Of KeyValuePair(Of String, Tuple(Of Double, Double, Double)))
        For Each kv In r.BeamRes
            l.Add(New KeyValuePair(Of String, Tuple(Of Double, Double, Double))(kv.Key, Tuple.Create(kv.Value.NtMax, kv.Value.AsTop, kv.Value.AsBot)))
        Next
        Return l
    End Function
End Class

Module Program
    Function Arg(args() As String, name As String, def As String) As String
        For i As Integer = 0 To args.Length - 2
            If args(i) = "--" & name Then Return args(i + 1)
        Next
        Return def
    End Function

    Function Sha256Of(path As String) As String
        Using fs = File.OpenRead(path)
            Using sha = System.Security.Cryptography.SHA256.Create()
                Return BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "").ToLowerInvariant()
            End Using
        End Using
    End Function

    Function VersionLine() As String
        Dim parts As New List(Of String)
        For Each t In {GetType(Ex3Problem), GetType(Ex2Problem), GetType(Optimizers), GetType(RcCore.PriceSet), GetType(FemCore.FemModel), GetType(MathNet.Numerics.Constants), GetType(Program)}
            Dim p As String = t.Assembly.Location
            parts.Add(System.IO.Path.GetFileName(p) & " sha256=" & Sha256Of(p))
        Next
        Return String.Join("; ", parts) & "; Ex3Model built=" & File.GetLastWriteTimeUtc(GetType(Ex3Problem).Assembly.Location).ToString("s") & "Z; ETABS=not used (FEM only)"
    End Function

    Sub PrintResult(prob As Ex3Problem, x As Integer(), ci As CultureInfo)
        Dim r = prob.Evaluate(x)
        Console.WriteLine("cost_TL," & r.Cost.Total.ToString("R", ci) & ",T," & r.T.ToString("R", ci) & ",Fpen," & r.Fpen.ToString("R", ci) & ",concrete," & r.Cost.Concrete.ToString("F2", ci) & ",rebar," & r.Cost.Rebar.ToString("F2", ci) & ",formwork," & r.Cost.Formwork.ToString("F2", ci) & ",fibre," & r.Cost.Fibre.ToString("F2", ci))
        Console.WriteLine("governing(g8 excluded)," & r.Governing & ",governingRaw," & r.GoverningRaw & ",windBinding," & r.WindBinding & ",windBindingBeam," & r.WindBindingBeam & ",windBindingCol," & r.WindBindingCol & ",fibreZero," & r.FibreZero & ",QMax," & r.QMax.ToString("F5", ci) & ",swayStoreyDirs," & r.SwayCount & ",QnearThreshold," & r.QNear)
        For Each t In r.MaxG : Console.WriteLine("g," & t.Item1.Replace(",", ";") & "," & t.Item2.ToString("F6", ci)) : Next
        If r.Stability IsNot Nothing Then
            Console.WriteLine("Qx," & String.Join(";", r.Stability.QX.Skip(1).Select(Function(q) q.ToString("F5", ci))) & ",Qy," & String.Join(";", r.Stability.QY.Skip(1).Select(Function(q) q.ToString("F5", ci))) & ",driftTopX_mm," & r.Stability.DriftTopX.ToString("F4", ci) & ",driftTopY_mm," & r.Stability.DriftTopY.ToString("F4", ci) & ",driftRatioMax," & r.Stability.DriftRatioMax.ToString("E4", ci) & ",limit,2.0E-03 (H/500; rapor)")
        End If
        For Each kv In r.BeamRes : Console.WriteLine("beam," & kv.Key & ",b," & kv.Value.B & ",h," & kv.Value.H & ",AsTop," & kv.Value.AsTop.ToString("F1", ci) & ",AsBot," & kv.Value.AsBot.ToString("F1", ci) & ",rowsTop," & If(kv.Value.LayTop Is Nothing, "none", kv.Value.LayTop.Rows.ToString()) & ",rowsBot," & If(kv.Value.LayBot Is Nothing, "none", kv.Value.LayBot.Rows.ToString()) & ",convTop," & kv.Value.ConvTop & ",convBot," & kv.Value.ConvBot & ",dTop," & kv.Value.DTop.ToString("F1", ci) & ",dBot," & kv.Value.DBot.ToString("F1", ci) & ",DcFlex," & kv.Value.DcFlex.ToString("F4", ci) & ",windGoverns," & kv.Value.WindGoverns) : Next
        For Each kv In r.BeamRes.OrderBy(Function(q) q.Key)
            Dim axr As Double = AxRatioCalc.Ratio(kv.Value.NtMax, kv.Value.AsTop, kv.Value.AsBot, BeamDesignGravity.Fy)
            Console.WriteLine("beamAxial," & kv.Key & ",NtMaxKN," & (kv.Value.NtMax / 1000.0).ToString("R", ci) & ",AsTop," & kv.Value.AsTop.ToString("F1", ci) & ",AsBot," & kv.Value.AsBot.ToString("F1", ci) & ",axRatio," & axr.ToString("E4", ci) & ",over2pct," & (Not Double.IsNaN(axr) AndAlso axr > AxRatioCalc.Threshold))
        Next
        For Each kv In r.ColRes : Console.WriteLine("col," & kv.Key & ",b(Y)," & kv.Value.B & ",h(X)," & kv.Value.H & ",rho," & kv.Value.Rho.ToString("F4", ci) & ",DC," & kv.Value.DcrMax.ToString("F4", ci) & ",DC_grav," & kv.Value.DcrMaxG.ToString("F4", ci) & ",DC_wind," & kv.Value.DcrMaxW.ToString("F4", ci) & ",ratio626," & kv.Value.Ratio626.ToString("F4", ci)) : Next
    End Sub

    Const ErrPenalty As Double = 1.0E+12      'FE başına çözüm hatası (ör. FEM singülerliği): büyük ceza + sayaç; kampanyayı düşürmez (C-10)

    'rastgele arama tabanı (spec §11, prereg §4; cross-check, rakip DEĞİL): aynı FeBudget, aynı sınırlar, tek tohumlu System.Random, her FE bağımsız tek tip örnek
    Function RandomSearch(obj As Func(Of Integer(), Double), lb As Integer(), ub As Integer(), fes As Integer, seed As Integer) As OptResult
        Dim rnd As New Random(seed)
        Dim b As New FeBudget(fes, obj)
        While Not b.Exhausted
            Dim x(lb.Length - 1) As Integer
            For i As Integer = 0 To lb.Length - 1 : x(i) = rnd.Next(lb(i), ub(i) + 1) : Next
            b.Eval(x)
        End While
        Return New OptResult With {.Method = "RAND", .BestX = b.BestX, .BestF = b.BestF, .FEs = b.Used, .History = b.Hist}
    End Function

    Function Main(args() As String) As Integer
        Dim ci = CultureInfo.InvariantCulture
        Dim useFibre As Boolean = Arg(args, "fibre", "0") = "1"
        Dim fullBox As Boolean = Arg(args, "fullbox", "0") = "1"
        Dim fr As Double = Double.Parse(Arg(args, "fr", "1.0"), ci)
        Dim pr As New RcCore.PriceSet With {.Fibre = Double.Parse(Arg(args, "fibreprice", "90"), ci)}
        Dim spec As New FrameSpec3D
        Dim shear As IBeamShear = ShearModels.ByName(Arg(args, "shearformat", "delta"), useFibre)
        Dim prob As New Ex3Problem(spec, pr, useFibre, shear, fr, fullBox)
        prob.Opts.ReportDrift = Arg(args, "drift", "1") = "1"
        prob.Opts.G9Constraint = Arg(args, "g9", "0") = "1"
        prob.Opts.BothWindSigns = Arg(args, "signs", "0") = "1"
        prob.Opts.BeamAxial = Arg(args, "axial", "1") = "1"
        prob.Opts.DeflCheck = Arg(args, "defl", "1") = "1"
        prob.Opts.SwayRule = Integer.Parse(Arg(args, "swayrule", "0"))
        prob.Opts.QClassOverride = Integer.Parse(Arg(args, "qclass", "0"))
        prob.Opts.Regime = Integer.Parse(Arg(args, "regime", "0"))
        Ex3Model.ColumnCheck3D.NoNonSwayExemption = Arg(args, "noex", "1") = "1"   'PILOT KOPYASI: HANDOFF (144) calisma karari (kampanya konfigurasyonu: noex ACIK, dd KAPALI)
        Ex3Model.RcCombos3D.IncludeDD = Arg(args, "dd", "0") = "1"
        Dim ver As String = VersionLine()
        Dim ef As String = Arg(args, "evalonly", "")
        Optimizers.OneDimMove = False                       'BTO/ATO tüm-boyut (PCR-12 tek-boyut kullanılmaz); günlük başlığına yazılır (C-10)
        Dim optLine As String = "NoNonSwayExemption=" & Ex3Model.ColumnCheck3D.NoNonSwayExemption & "; IncludeDD=" & Ex3Model.RcCombos3D.IncludeDD & "; OneDimMove=" & Optimizers.OneDimMove & "; swayRule=" & prob.Opts.SwayRule & "; qClassOverride=" & prob.Opts.QClassOverride & "; regime=" & prob.Opts.Regime & "; bothSigns=" & prob.Opts.BothWindSigns & "; g9Constraint=" & prob.Opts.G9Constraint & "; beamAxial=" & prob.Opts.BeamAxial & "; defl=" & prob.Opts.DeflCheck & "; axRatioLog=PCR-AX"
        If ef <> "" Then
            Console.WriteLine("# " & ver)
            Console.WriteLine("# " & optLine)
            Dim x = File.ReadAllText(ef).Split({","c, ";"c, " "c, ControlChars.Cr, ControlChars.Lf}, StringSplitOptions.RemoveEmptyEntries).Select(Function(s) Integer.Parse(s, ci)).ToArray()
            Dim sw = Diagnostics.Stopwatch.StartNew()
            PrintResult(prob, x, ci)
            Console.WriteLine("wallSeconds," & sw.Elapsed.TotalSeconds.ToString("F3", ci))
            Return 0
        End If

        Dim methods As String() = If(Arg(args, "method", "ALL") = "ALL", {"YAKO", "BTO", "ATO", "RAND"}, {Arg(args, "method", "ATO")})
        Dim runs As Integer = Integer.Parse(Arg(args, "runs", "30"))
        Dim fes As Integer = Integer.Parse(Arg(args, "fes", "10000"))
        Dim seed0 As Integer = Integer.Parse(Arg(args, "seed0", "1000"))
        Dim dop As Integer = Integer.Parse(Arg(args, "dop", Environment.ProcessorCount.ToString()))
        Dim outDir As String = Arg(args, "out", "ex3_runs_out")
        Directory.CreateDirectory(outDir)
        Dim tasks As New List(Of Tuple(Of String, Integer))
        For Each mname In methods
            For rr As Integer = 1 To runs : tasks.Add(Tuple.Create(mname, rr)) : Next
        Next
        Dim tag As String = If(useFibre, "fibre", "plain") & If(fullBox, "_fullbox", "")
        Console.WriteLine("Ex3Runner " & tag & " nvars " & prob.NVars & " fR x" & fr.ToString(ci) & " fibre price " & pr.Fibre.ToString(ci) & " TL/kg, " & tasks.Count & " runs, " & fes & " FEs, dop " & dop)
        Console.WriteLine(ver)
        Console.WriteLine(optLine)
        Dim done As Integer = 0
        Dim popts As New ParallelOptions With {.MaxDegreeOfParallelism = dop}
        Parallel.ForEach(tasks, popts, Sub(t)
                                           Dim name As String = "EX3_" & t.Item1 & "_" & tag & "_fr" & fr.ToString("0.00", ci) & "_fp" & pr.Fibre.ToString("0", ci) & "_run" & t.Item2.ToString("00")
                                           Dim path As String = System.IO.Path.Combine(outDir, name & ".csv")
                                           If File.Exists(path) Then Return
                                           Try
                                               Dim seed As Integer = seed0 + t.Item2
                                               Dim lg As New RunLog
                                               Dim tw = Diagnostics.Stopwatch.StartNew()
                                               'FE başına istisna yakalanır (C-10): büyük ceza döner, sayaç artar; tek FE kampanyayı düşürmez
                                               Dim obj = Function(x As Integer()) As Double
                                                             Try
                                                                 Dim rr2 = prob.Evaluate(x)
                                                                 lg.Add(rr2, x)
                                                                 Return rr2.Fpen
                                                             Catch exFe As Exception
                                                                 lg.AddError(x, exFe)
                                                                 Return ErrPenalty
                                                             End Try
                                                         End Function
                                               Dim res As OptResult = If(t.Item1 = "RAND", RandomSearch(obj, prob.Lb, prob.Ub, fes, seed), Optimizers.Run(t.Item1, obj, prob.Lb, prob.Ub, fes, seed, Nothing))
                                               Dim secs As Double = tw.Elapsed.TotalSeconds
                                               Dim ev = prob.Evaluate(res.BestX)
                                               Dim evF As Ex3Result = If(lg.BestFeasX IsNot Nothing, prob.Evaluate(lg.BestFeasX), Nothing)
                                               Dim sb As New System.Text.StringBuilder
                                               sb.AppendLine("# " & ver)
                                               sb.AppendLine("# " & optLine)
                                               sb.AppendLine("method," & t.Item1 & ",run," & t.Item2 & ",seed," & seed & ",FEs," & res.FEs & ",scenario," & tag & ",fRscale," & fr.ToString(ci) & ",fibreprice," & pr.Fibre.ToString(ci) & ",wallSeconds," & secs.ToString("F2", ci) & ",secPerFE," & (secs / Math.Max(res.FEs, 1)).ToString("F5", ci) & ",etabs,not used")
                                               sb.AppendLine("Fpen," & res.BestF.ToString("R", ci) & ",cost," & ev.Cost.Total.ToString("R", ci) & ",T," & ev.T.ToString("R", ci) & ",feasible," & (ev.T = 0.0) & ",fibreZero," & ev.FibreZero & ",windBinding," & ev.WindBinding & ",windBindingBeam," & ev.WindBindingBeam & ",windBindingCol," & ev.WindBindingCol & ",governing," & ev.Governing.Replace(",", ";"))
                                               sb.AppendLine("x," & String.Join(",", res.BestX))
                                               sb.AppendLine("maxG," & String.Join(",", ev.MaxG.Select(Function(g) g.Item1.Replace(",", ";") & "=" & g.Item2.ToString("F6", ci))))
                                               'C-5: en iyi UYGUN tasarım (birincil ölçü; V3 ETABS yeniden analizi bunu alır)
                                               If evF IsNot Nothing Then
                                                   sb.AppendLine("bestFeasible_x," & String.Join(",", lg.BestFeasX))
                                                   sb.AppendLine("bestFeasible,cost," & evF.Cost.Total.ToString("R", ci) & ",T," & evF.T.ToString("R", ci) & ",fibreZero," & evF.FibreZero & ",windBindingBeam," & evF.WindBindingBeam & ",windBindingCol," & evF.WindBindingCol & ",governing," & evF.Governing.Replace(",", ";") & ",QMax," & evF.QMax.ToString("F5", ci) & ",swayStoreyDirs," & evF.SwayCount & ",driftRatio," & If(evF.Stability IsNot Nothing, evF.Stability.DriftRatioMax.ToString("E4", ci), "n/a"))
                                                   sb.AppendLine("bestFeasible_maxG," & String.Join(",", evF.MaxG.Select(Function(g) g.Item1.Replace(",", ";") & "=" & g.Item2.ToString("F6", ci))))
                                                   sb.AppendLine("bestFeasible_axRatio," & String.Join(",", evF.BeamRes.OrderBy(Function(q) q.Key).Select(Function(q) q.Key & "=" & AxRatioCalc.Ratio(q.Value.NtMax, q.Value.AsTop, q.Value.AsBot, BeamDesignGravity.Fy).ToString("E4", ci) & "(NtMaxKN=" & (q.Value.NtMax / 1000.0).ToString("R", ci) & ")")))
                                               Else
                                                   sb.AppendLine("bestFeasible_x,none")
                                               End If
                                               sb.AppendLine("feas_summary,evals," & lg.Fe & ",feasibleEvals," & lg.NFeas & ",firstFeasibleFE," & lg.FirstFeas & ",feasibleInFirst100," & lg.Feas100 & ",bestFeasible," & If(Double.IsPositiveInfinity(lg.BestFeas), "none", lg.BestFeas.ToString("R", ci)) & ",windBindingEvals," & lg.WindBindingFe & ",windBindingBeamEvals," & lg.WindBindingBeamFe & ",windBindingColEvals," & lg.WindBindingColFe & ",windBindingFeasibleEvals," & lg.WindBindingFeasFe)
                                               sb.AppendLine("sway_summary,swayEvals," & lg.SwayFe & ",QnearThresholdEvals," & lg.QNearFe & ",QmaxSeen," & lg.QMaxSeen.ToString("F5", ci) & ",driftFeasibleMaxRatio," & lg.DriftFeasMax.ToString("E4", ci) & ",driftFeasibleOverH500," & lg.DriftFeasOver)
                                               sb.AppendLine("beamAxial_summary,phi," & AxRatioCalc.Phi.ToString(ci) & ",fy," & BeamDesignGravity.Fy.ToString(ci) & ",threshold," & AxRatioCalc.Threshold.ToString(ci) & ",axMaxFeasible," & AxLog.Fmt(lg.Ax.MaxFeas) & ",axMaxAll," & AxLog.Fmt(lg.Ax.MaxAll) & ",NtMaxKN_all," & AxLog.Fmt(lg.Ax.NtMaxKN, "R") & ",feasibleOver2pct," & lg.Ax.OverFeas & ",undefinedGroupFE," & lg.Ax.Undefined & ",axLogFail," & lg.AxFail)
                                               sb.AppendLine("errors,count," & lg.Errors & ",last," & lg.LastError)
                                               sb.AppendLine("violation_counts," & String.Join(",", lg.Viol.Select(Function(kv) kv.Key.Replace(",", ";") & "=" & kv.Value)))
                                               sb.AppendLine("governing_counts(g8 excluded)," & String.Join(",", lg.Gov.Select(Function(kv) kv.Key.Replace(",", ";") & "=" & kv.Value)))
                                               sb.AppendLine("governing_counts_feasible," & String.Join(",", lg.GovFeas.Select(Function(kv) kv.Key.Replace(",", ";") & "=" & kv.Value)))
                                               sb.AppendLine("feasible_history," & String.Join(";", lg.FeasHist.Select(Function(h) h.Item1 & ":" & h.Item2.ToString("R", ci))))
                                               sb.AppendLine("history_FE,best")
                                               For Each h In res.History : sb.AppendLine(h.Item1 & "," & h.Item2.ToString("R", ci)) : Next
                                               File.WriteAllText(path, sb.ToString())
                                               Dim n As Integer = Threading.Interlocked.Increment(done)
                                               Console.WriteLine("[" & n & "/" & tasks.Count & "] " & name & " Fpen=" & res.BestF.ToString("F0", ci) & " T=" & ev.T.ToString("F3", ci) & " errors=" & lg.Errors & " " & secs.ToString("F2", ci) & " s")
                                           Catch ex As Exception
                                               'koşu düzeyinde beklenmeyen istisna: koşu atlanır ve bir hata dosyası yazılır; diğer koşular sürer (C-10)
                                               File.WriteAllText(System.IO.Path.Combine(outDir, name & ".ERROR.txt"), ex.ToString())
                                               Console.WriteLine("[ERROR] " & name & " " & ex.GetType().Name & ": " & ex.Message)
                                           End Try
                                       End Sub)
        Return 0
    End Function

End Module
