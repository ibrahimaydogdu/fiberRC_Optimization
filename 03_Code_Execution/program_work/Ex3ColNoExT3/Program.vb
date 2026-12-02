Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports FemCore
Imports FemRcModel
Imports RcCore
Imports Ex2Model
Imports Ex3Model

'V2e: kolon D/C, non-sway delta-ns muafiyetli (programin kendisi) ve muafiyetsiz (ETABS CFD-ACI-318-14 s.3-13: delta_ns her kolonda uygulanir) varyantlari. FEM-only. ProgColDcr = Dc2.vb kopyasi + noEx bayragi.
Module Program
    Function DesignX(name As String) As Integer()
        Select Case name
            Case "mid" : Return {2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 0, 1}
            Case "big" : Return {6, 4, 5, 4, 3, 3, 3, 3, 3, 3, 0, 1}
            Case "min" : Return {0, 2, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0}
            Case "ort" : Return {3, 1, 2, 3, 0, 2, 1, 3, 2, 0, 1, 2}
        End Select
        Return name.Split(","c).Select(Function(s) Integer.Parse(s)).ToArray()
    End Function
    Function ProgColDcr(a As Analysis3D, st As StoreyStability3D, ei As Integer, ci As Integer, c As ColumnDef, cvx As ColumnDesign.ColCurve, cvy As ColumnDesign.ColCurve, noEx As Boolean) As Double
        Dim b As Double = c.B, h As Double = c.H, fc As Double = c.Fc
        Dim m = a.GrossFrame.Model
        Dim el = m.Elements(ei)
        Dim lu As Double = ColumnCheck3D.ClearHeight(a.GrossFrame, ei) * 1000.0
        Dim nsX As Boolean = st Is Nothing OrElse st.NonSwayX(el.Story), nsY As Boolean = st Is Nothing OrElse st.NonSwayY(el.Story)
        Dim dSx As Double = If(nsX, 1.0, st.DeltaSX(el.Story)), dSy As Double = If(nsY, 1.0, st.DeltaSY(el.Story))
        Dim f = a.Face(ci)(ei)
        Dim fsw = a.SwayPart(ci)(ei)
        Dim sus As Double = a.Sustained(ci)(ei) * 1000.0
        Dim worst As Double = 0.0
        For endI As Integer = 0 To 1
            Dim i3 As Integer = If(endI = 0, 5, 11), i2 As Integer = If(endI = 0, 4, 10)
            Dim pu As Double = If(endI = 0, f(0), -f(6)) * 1000.0
            Dim m2 As Double = Math.Abs(f(i2)) * 1.0E6
            Dim m3 As Double = Math.Abs(f(i3)) * 1.0E6
            Dim beta As Double = If(pu > 0.0, Math.Abs(sus) / pu, 0.0)
            Dim d3 As Double, m3use As Double, d2 As Double, m2use As Double
            Dim ms3 As Double = fsw(i3) * 1.0E6, ms2 As Double = fsw(i2) * 1.0E6
            If nsX Then
                d3 = If(noEx, ColumnDesignGravity.DeltaNsNoExemption(fc, h, b, lu, pu, beta), ColumnDesignGravity.DeltaNsNonSway(fc, h, b, lu, pu, beta, -f(5) * 1.0E6, f(11) * 1.0E6)) : m3use = m3
            Else
                d3 = If(Double.IsInfinity(dSx), Double.PositiveInfinity, ColumnDesignGravity.DeltaNsNoExemption(fc, h, b, lu, pu, beta))
                m3use = ColumnCheck3D.SwayMoment(f(i3) * 1.0E6, ms3, dSx)
            End If
            If nsY Then
                d2 = If(noEx, ColumnDesignGravity.DeltaNsNoExemption(fc, b, h, lu, pu, beta), ColumnDesignGravity.DeltaNsNonSway(fc, b, h, lu, pu, beta, -f(4) * 1.0E6, f(10) * 1.0E6)) : m2use = m2
            Else
                d2 = If(Double.IsInfinity(dSy), Double.PositiveInfinity, ColumnDesignGravity.DeltaNsNoExemption(fc, b, h, lu, pu, beta))
                m2use = ColumnCheck3D.SwayMoment(f(i2) * 1.0E6, ms2, dSy)
            End If
            Dim dcr As Double
            If Double.IsInfinity(m3use) OrElse Double.IsInfinity(m2use) Then
                dcr = ColumnDesign.DcrCap
            Else
                dcr = ColumnDesign.DcrWithEffects(cvx, cvy, pu, m3use, m2use, d3, d2)
            End If
            worst = Math.Max(worst, dcr)
        Next
        Return worst
    End Function

    Dim Campaign As Boolean = False
    Dim FlagOnly As Boolean = False
    Sub Run(outDir As String, dn0 As String)
        Dim ci = CultureInfo.InvariantCulture
        'T5-b (2026-12-02): "ad=x" bicimi (ornek N2-B=3,0,2,...) ad dosya adi/design sutunu, x tasarim vektoru. Yalnız ad verilirse eski davranis (DesignX adi ya da x).
        Dim dn As String = dn0
        Dim x As Integer()
        If dn0.Contains("=") Then
            dn = dn0.Substring(0, dn0.IndexOf("="c))
            x = dn0.Substring(dn0.IndexOf("="c) + 1).Split(","c).Select(Function(s) Integer.Parse(s)).ToArray()
        Else
            x = DesignX(dn)
        End If
        Dim spec As New FrameSpec3D
        Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
        If FlagOnly Then Ex3Model.ColumnCheck3D.NoNonSwayExemption = True   'tani: yalniz bayrak (opts varsayilan); uretimde KULLANILMAZ
        If Campaign Then
            'Ex3PlanN2/Ex3RunnerT3AX kampanya konfigurasyonu (K1/K2/K4): NoNonSwayExemption AÇIK, IncludeDD KAPALI; kiris/ceza secenekleri host ile ayni
            prob.Opts.ReportDrift = False : prob.Opts.G9Constraint = False : prob.Opts.BothWindSigns = False : prob.Opts.BeamAxial = True : prob.Opts.DeflCheck = True
            Ex3Model.ColumnCheck3D.NoNonSwayExemption = True
            Ex3Model.RcCombos3D.IncludeDD = False
        End If
        Dim dz As Ex3Design = prob.Decode(x)
        Dim r As Ex3Result = Ex3Evaluator.Evaluate(spec, dz, New RcCore.PriceSet(), ShearModels.ByName("delta", False), prob.Opts)
        Dim a = r.Analysis
        Dim fr = a.GrossFrame
        Dim st = r.Stability
        Dim cvx As New Dictionary(Of String, ColumnDesign.ColCurve), cvy As New Dictionary(Of String, ColumnDesign.ColCurve)
        For Each g In fr.ColumnGroups
            Dim cd = dz.Columns(g), cres = r.ColRes(g)
            cvx(g) = New ColumnDesign.ColCurve(ColumnDesign.MakeSection(cd.B, cd.H, cd.Fc, cres.NBars, cd.BarDia))
            cvy(g) = New ColumnDesign.ColCurve(ColumnDesign.MakeSection(cd.H, cd.B, cd.Fc, cres.NBars, cd.BarDia, False, True))
        Next
        Dim sb As New StringBuilder
        sb.AppendLine("design;combo;element;group;story;prog_dcr;prog_dcr_noexempt")
        Dim k As Integer = 0
        For cx As Integer = 0 To a.Combos.Count - 1
            If Not a.Combos(cx).Gross Then Continue For
            k += 1
            For ei As Integer = 0 To fr.Model.Elements.Count - 1
                If Not fr.IsColumn(ei) Then Continue For
                Dim e = fr.Model.Elements(ei)
                Dim d0 As Double = ProgColDcr(a, st, ei, cx, dz.Columns(e.Group), cvx(e.Group), cvy(e.Group), False)
                Dim d1 As Double = ProgColDcr(a, st, ei, cx, dz.Columns(e.Group), cvx(e.Group), cvy(e.Group), True)
                sb.AppendLine(dn & ";G" & k.ToString("00") & ";" & e.Name & ";" & e.Group & ";" & e.Story & ";" & d0.ToString("R", ci) & ";" & d1.ToString("R", ci))
            Next
        Next
        File.WriteAllText(Path.Combine(outDir, "colnoex_" & dn.Replace(",", "_") & ".csv"), sb.ToString())
        If Campaign Then
            'T5-c: FEM-only kiris uc Vu/Nt (G oturumu = Gross kombinasyonlar, ayni k sayaci; Features.vb ile ayni tanim: uc istasyonlar x=0 ve L, N; Nt = max eksenel cekme N)
            Dim sv As New StringBuilder
            sv.AppendLine("design;combo;element;group;b_mm;h_mm;fc_MPa;vu_end_N;nt_max_N")
            Dim k2 As Integer = 0
            For cx As Integer = 0 To a.Combos.Count - 1
                If Not a.Combos(cx).Gross Then Continue For
                k2 += 1
                For ei As Integer = 0 To fr.Model.Elements.Count - 1
                    If fr.IsColumn(ei) Then Continue For
                    Dim e = fr.Model.Elements(ei)
                    Dim br = r.BeamRes(e.Group)
                    Dim stt = a.Station(cx)(ei)
                    Dim vu As Double = Math.Max(Math.Abs(stt(0)(1)), Math.Abs(stt(stt.Length - 1)(1))) * 1000.0
                    Dim nt As Double = 0.0
                    For Each s3 In stt : nt = Math.Max(nt, s3(0) * 1000.0) : Next
                    sv.AppendLine(dn & ";G" & k2.ToString("00") & ";" & e.Name & ";" & e.Group & ";" & br.B.ToString("R", ci) & ";" & br.H.ToString("R", ci) & ";" & br.Fc.ToString("R", ci) & ";" & vu.ToString("R", ci) & ";" & nt.ToString("R", ci))
                Next
            Next
            File.WriteAllText(Path.Combine(outDir, "beamvu_" & dn.Replace(",", "_") & ".csv"), sv.ToString())
        End If
    End Sub

    Function Main(args As String()) As Integer
        Directory.CreateDirectory(args(0))
        Campaign = args.Contains("--campaign")
        FlagOnly = args.Contains("--flagonly")
        For Each dn In args.Skip(1) : If dn <> "--campaign" AndAlso dn <> "--flagonly" Then Run(args(0), dn)
        Next
        Return 0
    End Function
End Module
