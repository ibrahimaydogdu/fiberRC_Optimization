Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports FemRcModel
Imports Ex2Model
Imports Ex3Model

'V2e desen kumesi karsilastirmasi (FEM-only, ETABS yok; 2026-11-23). Ex3Dump PatternMode tabanli; T DLL (8ddbb862...) salt-okunur.
'Kiris istasyonlarinda (M3+, M3-, |V2|, |T|): program gravite kombinasyonlari zarfi ve su aile zarflari (dogrusal superpozisyon; D = 1,2 x (SW + G), L = 1,6 x Lval x QP):
'  F642  : ACI 318M-14 6.4.2 (a) bir dogrultudaki hat uzerinde aciklik + alternatif aciklik panelleri (hat bazli, aciklik komsulari panel), (b) mesnette yalniz komsu iki aciklik; panel = aciga bitisik paneller. Katsayi 1,0.
'  F6433 : 6.4.3.3 (a) panel + alternatif (damali) paneller, (b) mesnet dugumune bitisik paneller; katsayi 0,75; + 6.4.3 alt sinir: tum paneller 1,0.
'  ALL   : 2^(panel x kat) tum yuk durumlari (kesin ust sinir; katsayi 1,0).
'Her aile iki varyant: "dd" diger kat yuksuz (6.4.1: yalniz dikkate alinan kat), "df" diger kat tam yuklu (programin gravite kombinasyonlarindaki gibi).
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

    'bir desen = (kat, panel kumesi, katsayi); aile = desenlerin listesi
    Class Pat
        Public Floor As Integer
        Public Panels As New List(Of Integer)
        Public W As Double
        Public Label As String
    End Class

    Function PanelId(ix As Integer, iy As Integer, nx As Integer, ny As Integer) As Integer
        If ix < 0 OrElse iy < 0 OrElse ix >= nx OrElse iy >= ny Then Return -1
        Return iy * nx + ix
    End Function

    Function Family642(nx As Integer, ny As Integer, nStory As Integer) As List(Of Pat)
        Dim res As New List(Of Pat)
        For f As Integer = 1 To nStory
            For dirX As Integer = 0 To 1
                Dim nSpan As Integer = If(dirX = 1, nx, ny)                       'hat boyunca aciklik sayisi
                Dim nLine As Integer = If(dirX = 1, ny + 1, nx + 1)               'hat sayisi
                For g As Integer = 0 To nLine - 1
                    'aciklik s'e bitisik paneller
                    Dim adj = Function(s As Integer) As List(Of Integer)
                                  Dim l As New List(Of Integer)
                                  If dirX = 1 Then
                                      l.Add(PanelId(s, g - 1, nx, ny)) : l.Add(PanelId(s, g, nx, ny))
                                  Else
                                      l.Add(PanelId(g - 1, s, nx, ny)) : l.Add(PanelId(g, s, nx, ny))
                                  End If
                                  Return l.Where(Function(q) q >= 0).ToList()
                              End Function
                    'a) aciklik s + alternatif aciklıklar
                    For s As Integer = 0 To nSpan - 1
                        Dim p As New Pat With {.Floor = f, .W = 1.0, .Label = "6.4.2a f" & f & If(dirX = 1, " x", " y") & " hat" & g & " acik" & s}
                        For s2 As Integer = 0 To nSpan - 1
                            If (s2 - s) Mod 2 = 0 Then p.Panels.AddRange(adj(s2))
                        Next
                        p.Panels = p.Panels.Distinct().ToList()
                        If p.Panels.Count > 0 Then res.Add(p)
                    Next
                    'b) mesnet k: yalniz komsu aciklıklar (k-1, k)
                    For k As Integer = 0 To nSpan
                        Dim p As New Pat With {.Floor = f, .W = 1.0, .Label = "6.4.2b f" & f & If(dirX = 1, " x", " y") & " hat" & g & " mesnet" & k}
                        If k - 1 >= 0 Then p.Panels.AddRange(adj(k - 1))
                        If k <= nSpan - 1 Then p.Panels.AddRange(adj(k))
                        p.Panels = p.Panels.Distinct().ToList()
                        If p.Panels.Count > 0 Then res.Add(p)
                    Next
                Next
            Next
        Next
        Return res
    End Function

    Function Family6433(nx As Integer, ny As Integer, nStory As Integer) As List(Of Pat)
        Dim res As New List(Of Pat)
        For f As Integer = 1 To nStory
            'tum paneller 1,0 (6.4.3 alt siniri)
            Dim pa As New Pat With {.Floor = f, .W = 1.0, .Label = "6.4.3 tum panel f" & f}
            For q As Integer = 0 To nx * ny - 1 : pa.Panels.Add(q) : Next
            res.Add(pa)
            'a) panel + alternatif (damali) paneller, 0,75
            For iy As Integer = 0 To ny - 1
                For ix As Integer = 0 To nx - 1
                    Dim p As New Pat With {.Floor = f, .W = 0.75, .Label = "6.4.3.3a f" & f & " panel(" & ix & "," & iy & ")"}
                    For jy As Integer = 0 To ny - 1
                        For jx As Integer = 0 To nx - 1
                            If ((jx - ix) + (jy - iy)) Mod 2 = 0 Then p.Panels.Add(PanelId(jx, jy, nx, ny))
                        Next
                    Next
                    res.Add(p)
                Next
            Next
            'b) mesnet dugumu (i,j): bitisik paneller, 0,75
            For j As Integer = 0 To ny
                For i As Integer = 0 To nx
                    Dim p As New Pat With {.Floor = f, .W = 0.75, .Label = "6.4.3.3b f" & f & " dugum(" & i & "," & j & ")"}
                    For Each q In {PanelId(i - 1, j - 1, nx, ny), PanelId(i, j - 1, nx, ny), PanelId(i - 1, j, nx, ny), PanelId(i, j, nx, ny)}
                        If q >= 0 Then p.Panels.Add(q)
                    Next
                    If p.Panels.Count > 0 Then res.Add(p)
                Next
            Next
        Next
        Return res
    End Function

    Sub Run(outDir As String, dn As String)
        Dim ci = CultureInfo.InvariantCulture
        Dim x = DesignX(dn)
        Dim spec As New FrameSpec3D
        Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
        Dim r As Ex3Result = prob.Evaluate(x)
        Dim a = r.Analysis
        Dim fm = a.GrossFrame
        Dim nx As Integer = spec.NxBays, ny As Integer = spec.NyBays
        Dim fam642 = Family642(nx, ny, spec.NStory), fam6433 = Family6433(nx, ny, spec.NStory)
        Dim dnames = RcCombos3D.DNames(spec)
        Dim gross = Enumerable.Range(0, a.Combos.Count).Where(Function(k) a.Combos(k).Gross).ToList()
        Console.WriteLine(dn & ": panel " & nx & "x" & ny & ", kat " & spec.NStory & ", F642 desen " & fam642.Count & ", F6433 desen " & fam6433.Count & ", gravite kombinasyon " & gross.Count)
        Dim sb As New StringBuilder
        sb.AppendLine("design;element;group;comp;program;F642_dd;F642_df;F6433_dd;F6433_df;ALL;r_prog_642dd;r_prog_642df;r_prog_6433dd;r_prog_6433df;r_prog_ALL;r_642df_ALL;r_6433df_ALL")
        'pattern kuvvetleri onbellegi: (eleman, kat, panel, istasyon, bilesen)
        For ei As Integer = 0 To fm.Model.Elements.Count - 1
            If fm.IsColumn(ei) Then Continue For
            Dim ns As Integer = a.StationX(ei).Length
            For comp As Integer = 0 To 2
                Dim cidx As Integer = If(comp = 0, 5, If(comp = 1, 1, 3))
                'c(f)(p)(j) = 1,6 x L x QP istasyon kuvveti; d(j)
                Dim d(ns - 1) As Double
                Dim c(spec.NStory)(,) As Double
                For f As Integer = 1 To spec.NStory
                    ReDim c(f)(fm.NPanels - 1, ns - 1)
                Next
                For j As Integer = 0 To ns - 1
                    Dim dsum As Double = 0.0
                    For Each dd In dnames : dsum += 1.2 * a.PatStations(True, dd, ei)(j)(cidx) : Next
                    d(j) = dsum
                    For f As Integer = 1 To spec.NStory
                        For pn As Integer = 0 To fm.NPanels - 1
                            c(f)(pn, j) = 1.6 * fm.Lval(f) * a.PatStations(True, fm.QPName(pn, f), ei)(j)(cidx)
                        Next
                    Next
                Next
                'aile zarfi: istasyon bazinda max/min; varyant otherFull
                Dim famEnv = Function(fam As List(Of Pat), otherFull As Boolean, ByRef hi As Double, ByRef lo As Double) As Integer
                                 hi = Double.MinValue : lo = Double.MaxValue
                                 For Each pt In fam
                                     For j As Integer = 0 To ns - 1
                                         Dim v As Double = d(j)
                                         For f As Integer = 1 To spec.NStory
                                             If f = pt.Floor Then
                                                 For Each q In pt.Panels : v += pt.W * c(f)(q, j) : Next
                                             ElseIf otherFull Then
                                                 For q As Integer = 0 To fm.NPanels - 1 : v += c(f)(q, j) : Next
                                             End If
                                         Next
                                         hi = Math.Max(hi, v) : lo = Math.Min(lo, v)
                                     Next
                                 Next
                                 Return 0
                             End Function
                Dim h642d As Double, l642d As Double, h642f As Double, l642f As Double, h64d As Double, l64d As Double, h64f As Double, l64f As Double
                famEnv(fam642, False, h642d, l642d) : famEnv(fam642, True, h642f, l642f)
                famEnv(fam6433, False, h64d, l64d) : famEnv(fam6433, True, h64f, l64f)
                Dim bMax As Double = Double.MinValue, bMin As Double = Double.MaxValue
                For j As Integer = 0 To ns - 1
                    Dim up As Double = 0.0, dn2 As Double = 0.0
                    For f As Integer = 1 To spec.NStory
                        For pn As Integer = 0 To fm.NPanels - 1
                            If c(f)(pn, j) > 0 Then up += c(f)(pn, j)
                            If c(f)(pn, j) < 0 Then dn2 += c(f)(pn, j)
                        Next
                    Next
                    bMax = Math.Max(bMax, d(j) + up) : bMin = Math.Min(bMin, d(j) + dn2)
                Next
                Dim pMax As Double = Double.MinValue, pMin As Double = Double.MaxValue
                For j As Integer = 0 To ns - 1
                    For Each k In gross
                        Dim v As Double = a.Station(k)(ei)(j)(cidx)
                        pMax = Math.Max(pMax, v) : pMin = Math.Min(pMin, v)
                    Next
                Next
                Dim nm As String
                Dim pv As Double, f1 As Double, f2 As Double, f3 As Double, f4 As Double, al As Double
                If comp = 0 Then
                    'M3+ ve M3-
                    For sgn As Integer = 0 To 1
                        nm = If(sgn = 0, "M3+", "M3-")
                        pv = If(sgn = 0, pMax, pMin) : f1 = If(sgn = 0, h642d, l642d) : f2 = If(sgn = 0, h642f, l642f) : f3 = If(sgn = 0, h64d, l64d) : f4 = If(sgn = 0, h64f, l64f) : al = If(sgn = 0, bMax, bMin)
                        sb.AppendLine(Row(dn, fm, ei, nm, pv, f1, f2, f3, f4, al))
                    Next
                Else
                    nm = If(comp = 1, "V2", "T")
                    Dim ab = Function(u As Double, v As Double) As Double
                                 Return Math.Max(Math.Abs(u), Math.Abs(v))
                             End Function
                    sb.AppendLine(Row(dn, fm, ei, nm, ab(pMax, pMin), ab(h642d, l642d), ab(h642f, l642f), ab(h64d, l64d), ab(h64f, l64f), ab(bMax, bMin)))
                End If
            Next
        Next
        File.WriteAllText(Path.Combine(outDir, "aci_patterns_" & dn.Replace(",", "_") & ".csv"), sb.ToString())
    End Sub

    Function Row(dn As String, fm As FrameModel3D, ei As Integer, nm As String, pv As Double, f1 As Double, f2 As Double, f3 As Double, f4 As Double, al As Double) As String
        Dim ci = CultureInfo.InvariantCulture
        Dim rt = Function(u As Double, v As Double) As Double
                     Return If(Math.Abs(v) > 1.0E-9, u / v, 1.0)
                 End Function
        Dim e = fm.Model.Elements(ei)
        Return dn & ";" & e.Name & ";" & e.Group & ";" & nm & ";" & pv.ToString("R", ci) & ";" & f1.ToString("R", ci) & ";" & f2.ToString("R", ci) & ";" & f3.ToString("R", ci) & ";" & f4.ToString("R", ci) & ";" & al.ToString("R", ci) & ";" &
            rt(pv, f1).ToString("R", ci) & ";" & rt(pv, f2).ToString("R", ci) & ";" & rt(pv, f3).ToString("R", ci) & ";" & rt(pv, f4).ToString("R", ci) & ";" & rt(pv, al).ToString("R", ci) & ";" & rt(f2, al).ToString("R", ci) & ";" & rt(f4, al).ToString("R", ci)
    End Function

    Function Main(args As String()) As Integer
        If Environment.GetEnvironmentVariable("DD") = "1" Then RcCombos3D.IncludeDD = True : Console.WriteLine("IncludeDD = ACIK")
        Directory.CreateDirectory(args(0))
        For Each dn In args.Skip(1) : Run(args(0), dn) : Next
        Return 0
    End Function
End Module
