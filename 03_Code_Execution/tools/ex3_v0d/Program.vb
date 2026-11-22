Imports System.IO
Imports System.Text
Imports System.Globalization
Imports ETABSv1
Module Program
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    ReadOnly log As New StringBuilder
    Sub P(s As String)
        Console.WriteLine(s) : log.AppendLine(s)
    End Sub
    Function F(x As Double, Optional f2 As String = "F3") As String
        Return x.ToString(f2, ci)
    End Function
    Function Main(args As String()) As Integer
        Dim src As String = args(0), outDir As String = args(1)
        Directory.CreateDirectory(outDir)
        Dim dst As String = Path.Combine(outDir, "thesis_copy", "o3_v0d.EDB")
        Directory.CreateDirectory(Path.GetDirectoryName(dst))
        File.Copy(src, dst, True)
        P("Ex3V0d " & DateTime.Now.ToString("s") & "; copy of " & src & " -> " & dst)
        Dim h As cHelper = New Helper()
        Dim o As cOAPI = h.CreateObjectProgID("CSI.ETABS.API.ETABSObject")
        o.ApplicationStart()
        Try
            Dim m As cSapModel = o.SapModel
            P("OpenFile ret=" & m.File.OpenFile(dst))
            m.SetPresentUnits(eUnits.kN_m_C)
            Dim ver As String = "", vn As Double = 0 : m.GetVersion(ver, vn) : P("ETABS " & ver)
            Dim np As Integer, pn() As String = Nothing
            m.PointObj.GetNameList(np, pn)
            Dim pc As New Dictionary(Of String, Double())
            For Each nm In pn
                Dim x, y, z As Double
                m.PointObj.GetCoordCartesian(nm, x, y, z) : pc(nm) = {x, y, z}
            Next
            Dim nf As Integer, fn() As String = Nothing
            m.FrameObj.GetNameList(nf, fn)
            P("")
            P("## A. Frame local axes (GetTransformationMatrix: direction cosines of local 1,2,3 in global X,Y,Z)")
            P("frame|pts|section|T3 mm|T2 mm|I33 m4|I22 m4|axis1(X,Y,Z)|axis2|axis3|ext along global X mm|ext along global Y mm|location")
            Dim ftype As New Dictionary(Of String, String)
            For Each nm In fn
                Dim p1 As String = "", p2 As String = "", prop As String = "", sa As String = ""
                m.FrameObj.GetPoints(nm, p1, p2) : m.FrameObj.GetSection(nm, prop, sa)
                Dim fnm As String = "", mp As String = "", t3, t2 As Double, col As Integer, nt As String = "", gd As String = ""
                m.PropFrame.GetRectangle(prop, fnm, mp, t3, t2, col, nt, gd)
                Dim area, as2, as3, tor, i22, i33, s22, s33, z22, z33, r22, r33 As Double
                m.PropFrame.GetSectProps(prop, area, as2, as3, tor, i22, i33, s22, s33, z22, z33, r22, r33)
                Dim tm(8) As Double, isg As Boolean = True
                Dim rt As Integer = m.FrameObj.GetTransformationMatrix(nm, tm, isg)
                Dim e2, e3 As Double
                If Math.Abs(i33 - t2 * t3 ^ 3 / 12) < 0.001 * i33 Then
                    e2 = t3 : e3 = t2
                Else
                    e2 = t2 : e3 = t3
                End If
                Dim exX As Double = e2 * Math.Abs(tm(1)) + e3 * Math.Abs(tm(2))
                Dim exY As Double = e2 * Math.Abs(tm(4)) + e3 * Math.Abs(tm(5))
                Dim a As String = "(" & F(tm(0), "F2") & "," & F(tm(3), "F2") & "," & F(tm(6), "F2") & ")"
                Dim b As String = "(" & F(tm(1), "F2") & "," & F(tm(4), "F2") & "," & F(tm(7), "F2") & ")"
                Dim c As String = "(" & F(tm(2), "F2") & "," & F(tm(5), "F2") & "," & F(tm(8), "F2") & ")"
                Dim q1 = pc(p1), q2 = pc(p2)
                Dim isCol As Boolean = Math.Abs(q1(2) - q2(2)) > 0.000001
                ftype(nm) = If(isCol, "col", "beam")
                Dim loc As String
                If isCol Then
                    loc = "x=" & F(q1(0), "F1") & " y=" & F(q1(1), "F1") & " z " & F(Math.Min(q1(2), q2(2)), "F1") & "-" & F(Math.Max(q1(2), q2(2)), "F1")
                Else
                    loc = "z=" & F(q1(2), "F1") & " (" & F(q1(0), "F1") & "," & F(q1(1), "F1") & ")-(" & F(q2(0), "F1") & "," & F(q2(1), "F1") & ")"
                End If
                P(nm & "|" & p1 & "-" & p2 & "|" & prop & "|" & F(t3 * 1000, "F0") & "|" & F(t2 * 1000, "F0") & "|" & F(i33, "E4") & "|" & F(i22, "E4") & "|" & a & "|" & b & "|" & c & "|" & F(exX * 1000, "F0") & "|" & F(exY * 1000, "F0") & "|" & loc & " [rt=" & rt & "]")
            Next
            Dim adof(5) As Boolean
            m.Analyze.GetActiveDOF(adof)
            P("ACTIVE DOF (UX,UY,UZ,RX,RY,RZ) = " & String.Join(",", adof.Select(Function(b) b.ToString())))
            P("")
            P("## B. Gravity line loads per frame (Dead, Live; kN/m)")
            Dim nd As Integer, frn() As String = Nothing, lp() As String = Nothing, mt() As Integer = Nothing, cs() As String = Nothing, dr() As Integer = Nothing, rd1() As Double = Nothing, rd2() As Double = Nothing, d1() As Double = Nothing, d2() As Double = Nothing, v1() As Double = Nothing, v2() As Double = Nothing
            m.FrameObj.GetLoadDistributed("All", nd, frn, lp, mt, cs, dr, rd1, rd2, d1, d2, v1, v2, eItemType.Group)
            Dim sums As New Dictionary(Of String, Double)
            Dim lenSum As New Dictionary(Of String, Double)
            P("frame|kind|dir code|pattern|coordsys|type|rel|v1|v2|L m|resultant kN|location")
            For i As Integer = 0 To nd - 1
                Dim pl As String = lp(i).ToLower()
                If pl <> "dead" AndAlso pl <> "live" Then Continue For
                Dim p1 As String = "", p2 As String = ""
                m.FrameObj.GetPoints(frn(i), p1, p2)
                Dim q1 = pc(p1), q2 = pc(p2)
                Dim L As Double = Math.Sqrt((q1(0) - q2(0)) ^ 2 + (q1(1) - q2(1)) ^ 2 + (q1(2) - q2(2)) ^ 2)
                Dim ra As Double = (rd2(i) - rd1(i)) * L
                Dim res As Double = 0.5 * (v1(i) + v2(i)) * ra
                Dim kind As String = ftype(frn(i))
                If kind = "beam" Then
                    kind = If(Math.Abs(q1(0) - q2(0)) > 0.001, "Xbeam", "Ybeam") & " z=" & F(q1(2), "F1")
                End If
                Dim key As String = lp(i) & "|" & kind
                sums(key) = If(sums.ContainsKey(key), sums(key), 0) + res
                lenSum(key) = If(lenSum.ContainsKey(key), lenSum(key), 0) + L * (rd2(i) - rd1(i))
                P(frn(i) & "|" & kind & "|" & dr(i) & "|" & lp(i) & "|" & cs(i) & "|" & mt(i) & "|" & F(rd1(i), "F2") & "-" & F(rd2(i), "F2") & "|" & F(v1(i), "F3") & "|" & F(v2(i), "F3") & "|" & F(L, "F2") & "|" & F(res, "F2") & "|(" & F(q1(0), "F1") & "," & F(q1(1), "F1") & ")-(" & F(q2(0), "F1") & "," & F(q2(1), "F1") & ")")
            Next
            P("--- sums by pattern|kind")
            Dim tot As New Dictionary(Of String, Double)
            For Each kv In sums
                P("SUM " & kv.Key & " = " & F(kv.Value, "F2") & " kN (loaded length " & F(lenSum(kv.Key), "F2") & " m)")
                Dim pat As String = kv.Key.Split("|"c)(0)
                tot(pat) = If(tot.ContainsKey(pat), tot(pat), 0) + kv.Value
            Next
            For Each kv In tot : P("SUM-TOTAL frame line load " & kv.Key & " = " & F(kv.Value, "F2") & " kN") : Next
            Dim loaded As New HashSet(Of String)
            For i As Integer = 0 To nd - 1
                If lp(i).ToLower() = "dead" OrElse lp(i).ToLower() = "live" Then loaded.Add(lp(i).ToLower() & "|" & frn(i))
            Next
            Dim noLive As New List(Of String), noDead As New List(Of String)
            For Each nm In fn
                If ftype(nm) = "beam" Then
                    If Not loaded.Contains("live|" & nm) Then noLive.Add(nm)
                    If Not loaded.Contains("dead|" & nm) Then noDead.Add(nm)
                End If
            Next
            P("BEAMS WITHOUT Live line load: " & String.Join(",", noLive))
            P("BEAMS WITHOUT Dead line load: " & String.Join(",", noDead))
            Dim npl As Integer, jn() As String = Nothing, jl() As String = Nothing, jst() As Integer = Nothing, jcs() As String = Nothing, f1() As Double = Nothing, f2() As Double = Nothing, f3() As Double = Nothing, m1() As Double = Nothing, m2() As Double = Nothing, m3() As Double = Nothing
            m.PointObj.GetLoadForce("All", npl, jn, jl, jst, jcs, f1, f2, f3, m1, m2, m3, eItemType.Group)
            Dim pjs As Double = 0
            For i As Integer = 0 To npl - 1
                If jl(i).ToLower() = "dead" OrElse jl(i).ToLower() = "live" Then
                    P("POINT LOAD joint " & jn(i) & "|" & jl(i) & "|F3 " & F(f3(i), "F2")) : pjs += f3(i)
                End If
            Next
            P("SUM point Dead/Live F3 = " & F(pjs, "F2"))
            Dim npt As Integer, ptn() As String = Nothing
            m.LoadPatterns.GetNameList(npt, ptn)
            For Each pn2 In ptn
                Dim swm As Double = 0
                m.LoadPatterns.GetSelfWTMultiplier(pn2, swm)
                Dim lt As eLoadPatternType
                m.LoadPatterns.GetLoadType(pn2, lt)
                P("PATTERN " & pn2 & " type " & lt.ToString() & " selfwt mult " & F(swm, "F3"))
            Next
            Dim nmat As Integer, mn() As String = Nothing
            m.PropMaterial.GetNameList(nmat, mn)
            For Each mm In mn
                Dim w, ms As Double
                m.PropMaterial.GetWeightAndMass(mm, w, ms)
                P("MATERIAL " & mm & " weight/vol kN/m3 = " & F(w, "F3"))
            Next
            Dim swBeam As Double = 0, swCol As Double = 0
            For Each nm In fn
                Dim p1 As String = "", p2 As String = "", prop As String = "", sa As String = ""
                m.FrameObj.GetPoints(nm, p1, p2) : m.FrameObj.GetSection(nm, prop, sa)
                Dim fnm As String = "", mp As String = "", t3, t2 As Double, col As Integer, nt As String = "", gd As String = ""
                m.PropFrame.GetRectangle(prop, fnm, mp, t3, t2, col, nt, gd)
                Dim w, ms As Double
                m.PropMaterial.GetWeightAndMass(mp, w, ms)
                Dim q1 = pc(p1), q2 = pc(p2)
                Dim L As Double = Math.Sqrt((q1(0) - q2(0)) ^ 2 + (q1(1) - q2(1)) ^ 2 + (q1(2) - q2(2)) ^ 2)
                If ftype(nm) = "col" Then swCol += t2 * t3 * L * w Else swBeam += t2 * t3 * L * w
            Next
            P("SELF-WEIGHT estimate (area x L x gamma): beams " & F(swBeam, "F2") & " kN, columns " & F(swCol, "F2") & " kN, total " & F(swBeam + swCol, "F2") & " kN")
            P("")
            P("## C. Base reactions (analysis of the COPY) and plan-area comparison")
            P("RunAnalysis ret=" & m.Analyze.RunAnalysis())
            m.Results.Setup.DeselectAllCasesAndCombosForOutput()
            Dim ncs0 As Integer, csn0() As String = Nothing
            m.LoadCases.GetNameList(ncs0, csn0)
            For Each c In csn0
                m.Results.Setup.SetCaseSelectedForOutput(c)
            Next
            Dim nr As Integer, lc() As String = Nothing, stp() As String = Nothing, sn() As Double = Nothing, fx() As Double = Nothing, fy() As Double = Nothing, fz() As Double = Nothing, mx() As Double = Nothing, my() As Double = Nothing, mz() As Double = Nothing, gx, gy, gz As Double
            Dim rr As Integer = m.Results.BaseReact(nr, lc, stp, sn, fx, fy, fz, mx, my, mz, gx, gy, gz)
            For i As Integer = 0 To nr - 1
                P("BASE " & lc(i) & "|FX " & F(fx(i), "F2") & "|FY " & F(fy(i), "F2") & "|FZ " & F(fz(i), "F2") & "|MX " & F(mx(i), "F2") & "|MY " & F(my(i), "F2") & " (kN, kN.m)")
            Next
            P("PLAN AREA CHECK: 12 m x 10 m = 120.00 m2; Live floor 4.00 + roof 0.80 = 4.80 kN/m2 -> " & F(120 * 4.8, "F2") & " kN; Dead floor 4.80 + roof 5.43 = 10.23 kN/m2 -> " & F(120 * 10.23, "F2") & " kN")
            P("")
            P("## D. Frame end forces (Dead, Live): i/j end; M3 = vertical-plane bending of beams, M2 = out-of-plane (beam) / column M2")
            For Each nm In fn
                Dim nfr As Integer, fo() As String = Nothing, fe() As String = Nothing, fst() As Double = Nothing, fobj() As Double = Nothing, lcs() As String = Nothing, stp2() As String = Nothing, stn() As Double = Nothing
                Dim fp() As Double = Nothing, fv2() As Double = Nothing, fv3() As Double = Nothing, ftt() As Double = Nothing, fm2() As Double = Nothing, fm3() As Double = Nothing
                Dim rrf As Integer = m.Results.FrameForce(nm, eItemTypeElm.ObjectElm, nfr, fo, fst, fe, fobj, lcs, stp2, stn, fp, fv2, fv3, ftt, fm2, fm3)
                Dim p1 As String = "", p2 As String = ""
                m.FrameObj.GetPoints(nm, p1, p2)
                Dim q1 = pc(p1), q2 = pc(p2)
                Dim lbl As String
                If ftype(nm) = "col" Then
                    lbl = "col"
                ElseIf Math.Abs(q1(0) - q2(0)) > 0.001 Then
                    lbl = "Xbeam"
                Else
                    lbl = "Ybeam"
                End If
                For c As Integer = 0 To 1
                    Dim want As String = If(c = 0, "dead", "live")
                    Dim imin As Integer = -1, imax As Integer = -1, mx3 As Double = -1.0E+99, mn3 As Double = 1.0E+99, mx2 As Double = 0
                    For i As Integer = 0 To nfr - 1
                        If lcs(i).ToLower() <> want Then Continue For
                        If imin < 0 OrElse fst(i) < fst(imin) Then imin = i
                        If imax < 0 OrElse fst(i) > fst(imax) Then imax = i
                        mx3 = Math.Max(mx3, fm3(i)) : mn3 = Math.Min(mn3, fm3(i)) : mx2 = Math.Max(mx2, Math.Abs(fm2(i)))
                    Next
                    If imin >= 0 Then
                        P("EF " & lbl & " " & nm & "|" & want & "|i: P " & F(fp(imin), "F2") & " V2 " & F(fv2(imin), "F2") & " V3 " & F(fv3(imin), "F2") & " M2 " & F(fm2(imin), "F2") & " M3 " & F(fm3(imin), "F2") & "|j: P " & F(fp(imax), "F2") & " V2 " & F(fv2(imax), "F2") & " V3 " & F(fv3(imax), "F2") & " M2 " & F(fm2(imax), "F2") & " M3 " & F(fm3(imax), "F2") & "|M3 max " & F(mx3, "F2") & " min " & F(mn3, "F2") & "|max|M2| " & F(mx2, "F2") & "|loc " & F(q1(0), "F1") & "," & F(q1(1), "F1") & "," & F(q1(2), "F1") & "-" & F(q2(0), "F1") & "," & F(q2(1), "F1") & "," & F(q2(2), "F1"))
                    End If
                Next
            Next
            P("")
            P("## E. Joint displacements/rotations under Dead/Live (RX is a closed DOF: expected 0)")
            Dim ndp As Integer, dob() As String = Nothing, del() As String = Nothing, dlc() As String = Nothing, dstp() As String = Nothing, dsn() As Double = Nothing, ux() As Double = Nothing, uy() As Double = Nothing, uz() As Double = Nothing, rx() As Double = Nothing, ry() As Double = Nothing, rz() As Double = Nothing
            m.Results.JointDispl("All", eItemTypeElm.GroupElm, ndp, dob, del, dlc, dstp, dsn, ux, uy, uz, rx, ry, rz)
            For i As Integer = 0 To ndp - 1
                If dlc(i).ToLower() = "dead" OrElse dlc(i).ToLower() = "live" Then P("DISP joint " & dob(i) & "|" & dlc(i) & "|Ux " & F(ux(i) * 1000, "F3") & "|Uy " & F(uy(i) * 1000, "F3") & "|Uz " & F(uz(i) * 1000, "F3") & " mm|Rx " & F(rx(i), "E3") & "|Ry " & F(ry(i), "E3") & "|Rz " & F(rz(i), "E3"))
            Next
        Catch ex As Exception
            P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            Try : o.ApplicationExit(False) : Catch : End Try
            File.WriteAllText(Path.Combine(outDir, "v0d_log.txt"), log.ToString())
        End Try
        Return 0
    End Function
End Module
