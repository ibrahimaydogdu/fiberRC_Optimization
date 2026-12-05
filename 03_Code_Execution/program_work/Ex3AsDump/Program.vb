Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports FemRcModel
Imports RcCore
Imports Ex2Model
Imports Ex3Model

'Kullanim: Ex3AsDump.exe <cikti.csv> <x12: "5,0,3,0,1,1,2,1,0,0,0,1">   (kampanya ayarlari: NoNonSwayExemption ACIK, IncludeDD KAPALI, 90 TL/kg, fR 1,0)
'Her kiris grubu ve yuz (ust/alt) icin: Mu, d, req (RequiredFace, lif varsa lifli), MinAs(b,d), As(son), AlHalf, "min-yonetiyor" = req <= MinAs.
'Lifsiz taban + lifli adaylar (iki grupta ayni tip/doz idx 1..5) icin ayni dokum; maliyet ve uygunluk (T) eklenir. Salt okunur tani; program kodu degismez.
Module Program
    Function Main(args As String()) As Integer
        Dim ci = CultureInfo.InvariantCulture
        Ex3Model.ColumnCheck3D.NoNonSwayExemption = True
        Dim frs As Double = If(args.Length > 2, Double.Parse(args(2), ci), 1.0)
        Dim x12 = args(1).Split(","c).Select(Function(s) Integer.Parse(s)).ToArray()
        Dim sb As New StringBuilder
        sb.AppendLine("fRscale,x12,case,group,face,b_mm,h_mm,fc,d_mm,Mu_kNm,Nt_kN,req_mm2,minAs_mm2,As_final_mm2,AlHalf_mm2,minAs_governs,cost_TL,T,fibreZero,concrete_TL,rebar_TL,formwork_TL,fibre_TL")
        Dim cases As New List(Of Tuple(Of String, Integer()))
        cases.Add(Tuple.Create("plain", x12))
        For t As Integer = 0 To 1
            For dz As Integer = 1 To 5
                Dim v = x12.Concat({t, dz, t, dz}).ToArray()
                cases.Add(Tuple.Create("fibre_t" & t & "_dose" & Ex3Problem.Doses(dz).ToString("0", ci), v))
            Next
        Next
        For Each cs In cases
            Dim fibre As Boolean = cs.Item2.Length = 16
            Dim spec As New FrameSpec3D
            Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), fibre, ShearModels.ByName("delta", fibre), frs)
            Dim dz2 = prob.Decode(cs.Item2)
            Dim r As Ex3Result = prob.Evaluate(cs.Item2)
            For Each kv In r.BeamRes.OrderBy(Function(q) q.Key)
                Dim br = kv.Value
                Dim bd = dz2.Beams(kv.Key)
                For face As Integer = 0 To 1
                    Dim mu As Double = If(face = 0, br.MuTop, br.MuBot)
                    Dim d As Double = If(face = 0, br.DTop, br.DBot)
                    Dim asf As Double = If(face = 0, br.AsTop, br.AsBot)
                    Dim req As Double = BeamDesignGravity.RequiredFace(mu, br.NtMax, br.B, br.H, d, br.Fc, bd.Fibre, True)
                    Dim mn As Double = AciBeam.MinAs(br.B, d, br.Fc, BeamDesignGravity.Fy)
                    sb.AppendLine(String.Join(",", {frs.ToString("0.00", ci), args(1).Replace(",", "_"), cs.Item1, kv.Key, If(face = 0, "top", "bot"), br.B.ToString("0", ci), br.H.ToString("0", ci), br.Fc.ToString("0", ci), d.ToString("F2", ci), (mu / 1.0E6).ToString("F3", ci), (br.NtMax / 1000.0).ToString("F3", ci), req.ToString("F1", ci), mn.ToString("F1", ci), asf.ToString("F1", ci), br.AlHalf.ToString("F1", ci), (req <= mn).ToString(), r.Cost.Total.ToString("F2", ci), r.T.ToString("R", ci), r.FibreZero.ToString(), r.Cost.Concrete.ToString("F2", ci), r.Cost.Rebar.ToString("F2", ci), r.Cost.Formwork.ToString("F2", ci), r.Cost.Fibre.ToString("F2", ci)}))
                Next
            Next
        Next
        File.WriteAllText(args(0), sb.ToString())
        Console.WriteLine("ok " & args(0) & "; Ex3Model " & GetType(Ex3Problem).Assembly.Location)
        Return 0
    End Function
End Module
