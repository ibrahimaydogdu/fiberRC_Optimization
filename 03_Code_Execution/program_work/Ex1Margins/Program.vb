Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports FemCore
Imports FemRcModel
Imports RcCore

'Ex1Margins: ETABS-free margin table. Re-runs the frozen program evaluation (same calls as Ex1Evaluator.Evaluate) and prints, per constraint, the RAW g (<= 0 feasible; margin = -g)
'of the most critical item and the number of items within 0.02 of the limit. Usage: Ex1Margins <xfile> <fibre 0|1>. Does not modify any frozen file.
Module Program
    Dim ci As CultureInfo = CultureInfo.InvariantCulture
    Sub Main(args() As String)
        Dim xv As Integer() = File.ReadAllText(args(0)).Replace(vbCr, "").Replace(vbLf, ",").Trim(","c).Split(New Char() {","c, " "c}, StringSplitOptions.RemoveEmptyEntries).Select(Function(s) Integer.Parse(s.Trim())).ToArray()
        Dim useFibre As Boolean = args(1) = "1"
        Dim prs As New PriceSet With {.Fibre = 90.0}
        Dim dd3 As New TbdyParams With {.SDS = 0.294, .SD1 = 0.091}
        Dim sp As New FrameSpec, tp As New TbdyParams
        Dim prob As New Ex1Problem(sp, tp, dd3, prs, useFibre, 1.0, True)
        Dim d As Ex1Design = prob.Decode(xv)
        Dim r = Ex1Evaluator.Evaluate(sp, d, tp, dd3, prs)
        Console.WriteLine("cost " & r.Cost.Total.ToString("R", ci) & " T " & r.T.ToString("R", ci))
        Dim fa = r.Analysis
        Dim fibs As New Dictionary(Of String, BeamFibre)
        For Each kv In d.Beams : fibs(kv.Key) = kv.Value.Fibre : Next
        Dim colShear As New Dictionary(Of String, ColumnShearResult)
        For Each g In fa.Gross.ColumnGroups : colShear(g) = ColumnShear.Design(fa, r.ColRes(g), r.ColRes, r.BeamRes, fibs) : Next
        Dim beamShr As New Dictionary(Of String, BeamShearResult)
        For Each g In fa.Gross.BeamGroups
            Dim b = d.Beams(g)
            Dim fctk As Double = 0.0, fftuk As Double = 0.0
            If b.Fibre IsNot Nothing AndAlso b.Fibre.Params IsNot Nothing Then fctk = SfrcBeam.FctkMin(b.Fc) : fftuk = SfrcBeam.FFtukShear(b.Fibre.Params)
            beamShr(g) = BeamShear.DesignGroup(fa, r.BeamRes(g), b.Fibre, fctk, fftuk)
        Next
        Dim joints = Checks.StrongColumn(fa, sp, r.ColRes, r.BeamRes, fibs)
        Dim jshear = JointShear.Check(fa, sp, r.ColRes, colShear, r.BeamRes, fibs)
        Dim rows As New List(Of Tuple(Of String, List(Of Tuple(Of String, Double))))
        Dim add = Sub(nm As String, items As IEnumerable(Of Tuple(Of String, Double)))
                      rows.Add(Tuple.Create(nm, items.ToList()))
                  End Sub
        Dim cg = r.ColRes.Select(Function(kv) kv)
        add("A1 col min dim", cg.Select(Function(kv) Tuple.Create(kv.Key, kv.Value.G_MinDim)))
        add("A2 col axial", cg.Select(Function(kv) Tuple.Create(kv.Key, kv.Value.G_Axial)))
        add("18.7.2.1(b) col aspect", cg.Select(Function(kv) Tuple.Create(kv.Key, kv.Value.G_Aspect)))
        add("18.8.2.3 col dim >= 20 db", cg.Select(Function(kv) Tuple.Create(kv.Key, kv.Value.G_JointBar)))
        add("A3 col rho >= 1 %", cg.Select(Function(kv) Tuple.Create(kv.Key, kv.Value.G_RhoLow)))
        add("A3 col rho <= 4 %", cg.Select(Function(kv) Tuple.Create(kv.Key, kv.Value.G_RhoHigh)))
        add("P-M biaxial D/C - 1", cg.Select(Function(kv) Tuple.Create(kv.Key, kv.Value.DcrMax - 1.0)))
        add("C1c col shear crush", colShear.Select(Function(kv) Tuple.Create(kv.Key, Math.Max(kv.Value.G_Crush(0), kv.Value.G_Crush(1)))))
        add("18.7.5.2(e) col hx", colShear.Select(Function(kv) Tuple.Create(kv.Key, kv.Value.G_Hx)))
        add("C1a col tie spacing >= 50", colShear.Select(Function(kv) Tuple.Create(kv.Key, 50.0 / Math.Max(kv.Value.SConf, 1.0) - 1.0 + If(kv.Value.SConf <= 50.0 AndAlso kv.Value.Governing <> "ok", 1.0, 0.0))))
        Dim bg = r.BeamRes.Select(Function(kv) kv)
        add("B1 beam bw >= 250", bg.Select(Function(kv) Tuple.Create(kv.Key, 250.0 / kv.Value.B - 1.0)))
        add("B2 beam h >= 300", bg.Select(Function(kv) Tuple.Create(kv.Key, 300.0 / kv.Value.H - 1.0)))
        add("B2 beam h <= 3.5 bw", bg.Select(Function(kv) Tuple.Create(kv.Key, kv.Value.H / (3.5 * kv.Value.B) - 1.0)))
        Dim minCol As Double = d.Columns.Values.Min(Function(c) Math.Min(c.B, c.H))
        add("B1 beam bw <= h + bc", bg.Select(Function(kv) Tuple.Create(kv.Key, kv.Value.B / (kv.Value.H + minCol) - 1.0)))
        add("B7 beam rho <= 2 % (max(AsTop,AsBot)/AsMaxRho - 1)", bg.Select(Function(kv) Tuple.Create(kv.Key, Math.Max(kv.Value.AsTop, kv.Value.AsBot) / kv.Value.AsMaxRho - 1.0)))
        add("B7 beam eps_t >= 0.004 (binary: -1 ok / +1 fail)", bg.Select(Function(kv) Tuple.Create(kv.Key, If(kv.Value.EpsTOk, -1.0, 1.0))))
        add("C1e beam shear crush", beamShr.Select(Function(kv) Tuple.Create(kv.Key, kv.Value.G_Crush)))
        add("C1d beam stirrup spacing >= 50 (binary)", beamShr.Select(Function(kv) Tuple.Create(kv.Key, If(kv.Value.Governing = "stirrup spacing < 50 mm", 1.0, -1.0))))
        add("A5 strong column (ACI 18.7.3.2)", joints.Where(Function(x) Not x.Exempt).Select(Function(x) Tuple.Create(x.Name, x.G)))
        add("C1f joint shear (ACI 18.8.4)", jshear.Select(Function(x) Tuple.Create(x.Name, x.G)))
        add("C2 drift", {Tuple.Create("drift", r.Drift.G)})
        add("ACI 6.6.4.3 Q <= 0.05", {Tuple.Create("Q", r.Q / 0.05 - 1.0)})
        Console.WriteLine("constraint;n_items;max_g(closest to violation);item;margin=-g;n_items_g>-0.02;n_items_g>-0.001")
        For Each rw In rows
            Dim mx = rw.Item2.OrderByDescending(Function(t) t.Item2).First()
            Console.WriteLine(rw.Item1 & ";" & rw.Item2.Count & ";" & mx.Item2.ToString("F4", ci) & ";" & mx.Item1 & ";" & (-mx.Item2).ToString("F4", ci) & ";" & Enumerable.Count(rw.Item2, Function(t) t.Item2 > -0.02) & ";" & Enumerable.Count(rw.Item2, Function(t) t.Item2 > -0.001))
        Next
        'detail: SCWB joints (ratio = 1.2 SumMrBeams/SumMrColumns -> G = ratio - 1), SumMr columns / beams in kN.m
        Console.WriteLine("SCWB detail (non-exempt): name;SumMrCol_kNm;SumMrBeam_kNm;G")
        For Each j In joints.Where(Function(x) Not x.Exempt).OrderByDescending(Function(x) x.G).Take(8)
            Console.WriteLine(j.Name & ";" & (j.SumMrColumns / 1.0E6).ToString("F1", ci) & ";" & (j.SumMrBeams / 1.0E6).ToString("F1", ci) & ";" & j.G.ToString("F4", ci))
        Next
        Console.WriteLine("beam shear per group: group;Ve_kN;Vdy_kN;Vseis_kN;ZeroVc;AvConf/s;AvMid/s;SConf;SMid;Ln_mm")
        For Each kv In beamShr
            Dim v = kv.Value
            Console.WriteLine(kv.Key & ";" & (v.Ve / 1000.0).ToString("F1", ci) & ";" & (v.Vdy / 1000.0).ToString("F1", ci) & ";" & (v.Vseis / 1000.0).ToString("F1", ci) & ";" & v.ZeroVc & ";" & v.AvConfPerS.ToString("F4", ci) & ";" & v.AvMidPerS.ToString("F4", ci) & ";" & v.SConf.ToString("F0", ci) & ";" & v.SMid.ToString("F0", ci) & ";" & v.Ln.ToString("F0", ci))
        Next
        Console.WriteLine("beam flexure per group: group;B;H;Fc;D;AsTop;AsBot;AsMin;AsMaxRho;MuTop_kNm;MuBot_kNm;Governing")
        For Each kv In r.BeamRes
            Dim v = kv.Value
            Console.WriteLine(kv.Key & ";" & v.B & ";" & v.H & ";" & v.Fc & ";" & v.D.ToString("F0", ci) & ";" & v.AsTop.ToString("F1", ci) & ";" & v.AsBot.ToString("F1", ci) & ";" & v.AsMin.ToString("F1", ci) & ";" & v.AsMaxRho.ToString("F1", ci) & ";" & (v.MuTop / 1.0E6).ToString("F1", ci) & ";" & (v.MuBot / 1.0E6).ToString("F1", ci) & ";" & v.Governing)
        Next
    End Sub
End Module
