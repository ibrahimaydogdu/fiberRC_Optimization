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
        Dim dst As String = Path.Combine(outDir, "thesis_copy", "o3_v0c.EDB")
        Directory.CreateDirectory(Path.GetDirectoryName(dst))
        File.Copy(src, dst, True)
        P("Ex3V0c " & DateTime.Now.ToString("s") & "; copy of " & src & " -> " & dst)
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
            P("## B. Wind load element map")
            Dim nd As Integer, frn() As String = Nothing, lp() As String = Nothing, mt() As Integer = Nothing, cs() As String = Nothing, dr() As Integer = Nothing, rd1() As Double = Nothing, rd2() As Double = Nothing, d1() As Double = Nothing, d2() As Double = Nothing, v1() As Double = Nothing, v2() As Double = Nothing
            Dim sums As New Dictionary(Of String, Double)
            m.FrameObj.GetLoadDistributed("All", nd, frn, lp, mt, cs, dr, rd1, rd2, d1, d2, v1, v2, eItemType.Group)
            P("frame|pattern|dir|coordsys|type|rel dist|dist1|dist2|v1 kN/m|v2 kN/m|length m|resultant kN")
            For i As Integer = 0 To nd - 1
                If lp(i).ToLower() <> "wx" AndAlso lp(i).ToLower() <> "wy" Then Continue For
                Dim p1 As String = "", p2 As String = ""
                m.FrameObj.GetPoints(frn(i), p1, p2)
                Dim q1 = pc(p1), q2 = pc(p2)
                Dim L As Double = Math.Sqrt((q1(0) - q2(0)) ^ 2 + (q1(1) - q2(1)) ^ 2 + (q1(2) - q2(2)) ^ 2)
                Dim ra As Double = (rd2(i) - rd1(i)) * L
                Dim res As Double = 0.5 * (v1(i) + v2(i)) * ra
                Dim key As String = lp(i) & " dir" & dr(i)
                sums(key) = If(sums.ContainsKey(key), sums(key), 0) + res
                P(frn(i) & " (" & ftype(frn(i)) & " " & p1 & "-" & p2 & ")|" & lp(i) & "|" & dr(i) & "|" & cs(i) & "|" & mt(i) & "|rel " & F(rd1(i), "F2") & "-" & F(rd2(i), "F2") & "|" & F(d1(i), "F2") & "|" & F(d2(i), "F2") & "|" & F(v1(i), "F2") & "|" & F(v2(i), "F2") & "|" & F(L, "F2") & "|" & F(res, "F2") & "  @ z " & F(q1(2), "F1") & "-" & F(q2(2), "F1") & " x " & F(q1(0), "F1") & " y " & F(q1(1), "F1"))
            Next
            For Each kv In sums : P("SUM frame distributed " & kv.Key & " = " & F(kv.Value, "F2") & " kN") : Next
            Dim npl As Integer, jn() As String = Nothing, jl() As String = Nothing, jst() As Integer = Nothing, jcs() As String = Nothing, f1() As Double = Nothing, f2() As Double = Nothing, f3() As Double = Nothing, m1() As Double = Nothing, m2() As Double = Nothing, m3() As Double = Nothing
            m.PointObj.GetLoadForce("All", npl, jn, jl, jst, jcs, f1, f2, f3, m1, m2, m3, eItemType.Group)
            P("joint|xyz|pattern|coordsys|F1|F2|F3 kN")
            Dim js As New Dictionary(Of String, Double())
            For i As Integer = 0 To npl - 1
                Dim q = pc(jn(i))
                P(jn(i) & "|(" & F(q(0), "F1") & "," & F(q(1), "F1") & "," & F(q(2), "F1") & ")|" & jl(i) & "|" & jcs(i) & "|" & F(f1(i), "F2") & "|" & F(f2(i), "F2") & "|" & F(f3(i), "F2"))
                Dim k As String = jl(i)
                If Not js.ContainsKey(k) Then js(k) = {0, 0, 0}
                js(k)(0) += f1(i) : js(k)(1) += f2(i) : js(k)(2) += f3(i)
            Next
            For Each kv In js : P("SUM joint " & kv.Key & " F1=" & F(kv.Value(0), "F2") & " F2=" & F(kv.Value(1), "F2") & " F3=" & F(kv.Value(2), "F2")) : Next
            P("")
            P("## C. Base reactions (analysis of the COPY)")
            P("RunAnalysis ret=" & m.Analyze.RunAnalysis())
            m.Results.Setup.DeselectAllCasesAndCombosForOutput()
            Dim ncs0 As Integer, csn0() As String = Nothing
            m.LoadCases.GetNameList(ncs0, csn0)
            For Each c In csn0
                m.Results.Setup.SetCaseSelectedForOutput(c)
            Next
            Dim nr As Integer, lc() As String = Nothing, stp() As String = Nothing, sn() As Double = Nothing, fx() As Double = Nothing, fy() As Double = Nothing, fz() As Double = Nothing, mx() As Double = Nothing, my() As Double = Nothing, mz() As Double = Nothing, gx, gy, gz As Double
            Dim rr As Integer = m.Results.BaseReact(nr, lc, stp, sn, fx, fy, fz, mx, my, mz, gx, gy, gz)
            P("BaseReact ret=" & rr & " rows " & nr)
            For i As Integer = 0 To nr - 1
                P("BASE " & lc(i) & "|FX " & F(fx(i), "F2") & "|FY " & F(fy(i), "F2") & "|FZ " & F(fz(i), "F2") & " kN")
            Next
            P("")
            P("## D. Load cases (static linear) and loads; point reactions of wy/Wy")
            Dim ncs As Integer, csn() As String = Nothing
            m.LoadCases.GetNameList(ncs, csn)
            For Each c In csn
                Dim ty As eLoadCaseType, st As Integer, dty As eLoadPatternType, dto As Integer, aut As Integer
                m.LoadCases.GetTypeOAPI_1(c, ty, st, dty, dto, aut)
                Dim nld As Integer, lt() As String = Nothing, ln() As String = Nothing, sf() As Double = Nothing
                If ty = eLoadCaseType.LinearStatic Then
                    m.LoadCases.StaticLinear.GetLoads(c, nld, lt, ln, sf)
                    P("case " & c & " type " & ty.ToString() & ": " & String.Join(" + ", Enumerable.Range(0, nld).Select(Function(i) F(sf(i), "F3") & " x " & lt(i) & ":" & ln(i))))
                Else
                    P("case " & c & " type " & ty.ToString())
                End If
            Next
            Dim nj As Integer, jo() As String = Nothing, jle() As String = Nothing, jlc() As String = Nothing, jsn() As String = Nothing, jst2() As Double = Nothing, jfx() As Double = Nothing, jfy() As Double = Nothing, jfz() As Double = Nothing, jmx() As Double = Nothing, jmy() As Double = Nothing, jmz() As Double = Nothing
            Dim rj As Integer = m.Results.JointReact("All", eItemTypeElm.GroupElm, nj, jo, jle, jlc, jsn, jst2, jfx, jfy, jfz, jmx, jmy, jmz)
            P("JointReact ret=" & rj & " rows " & nj)
            Dim sfy As New Dictionary(Of String, Double), sfx As New Dictionary(Of String, Double)
            For i As Integer = 0 To nj - 1
                If jlc(i).ToLower() = "wx" OrElse jlc(i).ToLower() = "wy" Then
                    P("REACT joint " & jo(i) & "|" & jlc(i) & "|FX " & F(jfx(i), "F2") & "|FY " & F(jfy(i), "F2") & "|FZ " & F(jfz(i), "F2"))
                End If
            Next
            P("")
            P("## E. Joint displacements (mm) and column end forces for Wx/Wy")
            Dim ndp As Integer, dob() As String = Nothing, del() As String = Nothing, dlc() As String = Nothing, dstp() As String = Nothing, dsn() As Double = Nothing, ux() As Double = Nothing, uy() As Double = Nothing, uz() As Double = Nothing, rx() As Double = Nothing, ry() As Double = Nothing, rz() As Double = Nothing
            m.Results.JointDispl("All", eItemTypeElm.GroupElm, ndp, dob, del, dlc, dstp, dsn, ux, uy, uz, rx, ry, rz)
            For i As Integer = 0 To ndp - 1
                If dlc(i).ToLower() = "wx" OrElse dlc(i).ToLower() = "wy" Then P("DISP joint " & dob(i) & "|" & dlc(i) & "|Ux " & F(ux(i) * 1000, "F3") & "|Uy " & F(uy(i) * 1000, "F3") & "|Uz " & F(uz(i) * 1000, "F3") & " mm")
            Next
            For Each fnn In {"27", "28", "29", "34", "35", "36", "30", "37"}
                Dim nfr As Integer, fo() As String = Nothing, fe() As String = Nothing, fst() As Double = Nothing, ft() As String = Nothing, fl() As String = Nothing, fp() As Double = Nothing, fv2() As Double = Nothing, fv3() As Double = Nothing, ftt() As Double = Nothing, fm2() As Double = Nothing, fm3() As Double = Nothing, fsn() As Double = Nothing
                Dim fo2() As String = Nothing, fel() As String = Nothing, fst2() As Double = Nothing, fobj() As Double = Nothing
                Dim lcs() As String = Nothing, stp2() As String = Nothing, stn() As Double = Nothing
                Dim rrf As Integer = m.Results.FrameForce(fnn, eItemTypeElm.ObjectElm, nfr, fo, fst, fe, fobj, lcs, stp2, stn, fp, fv2, fv3, ftt, fm2, fm3)
                For i As Integer = 0 To nfr - 1
                    If lcs(i).ToLower() = "wx" OrElse lcs(i).ToLower() = "wy" Then P("FFORCE frame " & fnn & "|" & lcs(i) & "|pos " & F(fst(i), "F2") & "|P " & F(fp(i), "F2") & "|V2 " & F(fv2(i), "F2") & "|V3 " & F(fv3(i), "F2") & "|M2 " & F(fm2(i), "F2") & "|M3 " & F(fm3(i), "F2"))
                Next
            Next
        Catch ex As Exception
            P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            Try : o.ApplicationExit(False) : Catch : End Try
            File.WriteAllText(Path.Combine(outDir, "v0c_log.txt"), log.ToString())
        End Try
        Return 0
    End Function
End Module
