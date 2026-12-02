Option Explicit On
Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports FemRcModel
Imports Ex2Model
Imports Ex3Model

'Ex3PlanN2 birim testleri. Sentetik girdiler (siniflandirici, Hamming, secim sirasi, bos sinif) + DLL tabanli tutarlilik (elle hesap). ETABS yok. Cikti sonuc degil; kod sinamasidir.
Module Program
    Dim nPass As Integer, nFail As Integer

    Sub Check(name As String, cond As Boolean)
        If cond Then
            nPass += 1 : Console.WriteLine("PASS " & name)
        Else
            nFail += 1 : Console.WriteLine("FAIL " & name)
        End If
    End Sub
    Sub Near(name As String, a As Double, b As Double, tol As Double)
        Check(name & " (" & a.ToString("R") & " ~ " & b.ToString("R") & ")", Math.Abs(a - b) <= tol * Math.Max(1.0, Math.Abs(b)))
    End Sub

    Function Grp(name As String) As BeamGroupFeat
        Return New BeamGroupFeat With {.Name = name, .TorsionRequired = False, .WindGoverns = False, .RowsTop = 1, .RowsBot = 1, .TopFaceDc = 0.5, .BotFaceDc = 0.5, .TopFlexGov = False, .BotFlexGov = False, .AvsRatioG = 1.0, .StirrupGov = "Avmin"}
    End Function

    'sentetik aday: varsayilan hicbir sinifa girmez (kolon D/C 0.5)
    Function Mk(x As String, cost As Double, Optional dc As Double = 0.5, Optional dcg As Double = -1.0, Optional dcw As Double = 0.1, Optional gov As String = "g5") As CandFeat
        Dim c As New CandFeat With {.X = x.Split(","c).Select(Function(s) Integer.Parse(s)).ToArray(), .Cost = cost, .T = 0.0, .Origin = "syn", .Governing = gov}
        c.Cols.Add(New ColFeat With {.Name = "C1", .Dc = 0.3, .DcG = 0.3, .DcW = 0.1})
        c.Cols.Add(New ColFeat With {.Name = "C2", .Dc = dc, .DcG = If(dcg < 0, dc, dcg), .DcW = dcw})
        c.Groups.Add(Grp("BG1")) : c.Groups.Add(Grp("BG2"))
        Return c
    End Function

    Function Ev(c As CandFeat, cls As String) As ClassEval
        Return N2Rules.EvalClass(c, cls)
    End Function

    Sub TestHamming()
        Check("Hamming ayni = 0", N2Select.Hamming({1, 2, 3, 4}, {1, 2, 3, 4}) = 0)
        Check("Hamming 3 fark = 3", N2Select.Hamming({1, 2, 3, 4}, {1, 0, 0, 0}) = 3)
        Check("Hamming 4 fark = 4", N2Select.Hamming({1, 2, 3, 4}, {0, 0, 0, 0}) = 4)
        Check("XCompare sozluk", N2Select.XCompare({1, 2}, {1, 3}) < 0 AndAlso N2Select.XCompare({2, 0}, {1, 9}) > 0 AndAlso N2Select.XCompare({1, 1}, {1, 1}) = 0)
    End Sub

    Sub TestA()
        Check("A1 0.974 RED (gevsetme yok)", Not Ev(Mk("0", 1, 0.974), "A1").Ok)
        Check("A1 0.975 KABUL", Ev(Mk("0", 1, 0.975), "A1").Ok)
        Check("A1 1.000 KABUL", Ev(Mk("0", 1, 1.0), "A1").Ok)
        Check("A1 1.0001 RED", Not Ev(Mk("0", 1, 1.0001), "A1").Ok)
        Check("A1 W belirleyici RED", Not Ev(Mk("0", 1, 0.99, 0.98, 0.99), "A1").Ok)
        Dim t As CandFeat = Mk("0", 1, 0.99)
        t.T = 0.1
        Check("A1 T<>0 RED", Not Ev(t, "A1").Ok)
        Check("A1 anahtar = -D/C (buyuk D/C once)", Ev(Mk("0", 1, 0.99), "A1").Key < Ev(Mk("0", 1, 0.98), "A1").Key)
    End Sub

    Sub TestB()
        Dim c = Mk("0", 1, 0.9)
        c.Groups(1).TorsionRequired = True
        c.Elems.Add(New BeamElemFeat With {.Group = "BG2", .Name = "E1", .TuRatio = 1.0})
        Check("B oran 1.00 KABUL", Ev(c, "B").Ok)
        c.Elems(0).TuRatio = 1.15 : Check("B oran 1.15 KABUL", Ev(c, "B").Ok)
        c.Elems(0).TuRatio = 0.999 : Check("B oran 0.999 RED", Not Ev(c, "B").Ok)
        c.Elems(0).TuRatio = 1.151 : Check("B oran 1.151 RED", Not Ev(c, "B").Ok)
        c.Elems(0).TuRatio = 1.05 : Near("B anahtar |oran-1.05|", Ev(c, "B").Key, 0.0, 1.0E-12)
        Dim c2 = Mk("0", 1, 0.84) : c2.Groups(1).TorsionRequired = True : c2.Elems.Add(New BeamElemFeat With {.Group = "BG2", .Name = "E1", .TuRatio = 1.05})
        Check("B kolon 0.84 RED", Not Ev(c2, "B").Ok)
        Dim c3 = Mk("0", 1, 0.9) : c3.Elems.Add(New BeamElemFeat With {.Group = "BG2", .Name = "E1", .TuRatio = 1.05})
        Check("B grup burulma gerektirmiyor RED", Not Ev(c3, "B").Ok)
    End Sub

    Sub TestC()
        Dim c = Mk("0", 1, 0.95, 0.8, 0.95) : c.Groups(0).WindGoverns = True
        Near("C oran 0.95/0.80", c.CritCol().DcW / c.CritCol().DcG, 1.1875, 1.0E-12)
        Check("C KABUL", Ev(c, "C").Ok)
        Dim c2 = Mk("0", 1, 0.99, 0.9, 0.990000000001) : c2.Groups(0).WindGoverns = True
        Check("C oran 1.10 (sinir; kayan nokta payi 1e-12) KABUL", Ev(c2, "C").Ok)
        Dim c3 = Mk("0", 1, 0.989, 0.9, 0.989) : c3.Groups(0).WindGoverns = True
        Check("C oran 1.0989 RED", Not Ev(c3, "C").Ok)
        Dim c4 = Mk("0", 1, 0.89, 0.5, 0.89) : c4.Groups(0).WindGoverns = True
        Check("C D/C(W) 0.89 RED", Not Ev(c4, "C").Ok)
        Dim c5 = Mk("0", 1, 0.95, 0.8, 0.95)
        Check("C ruzgar kirisi yok RED", Not Ev(c5, "C").Ok)
    End Sub

    Sub TestD()
        Dim c = Mk("0", 1, 0.9) : c.Groups(0).RowsTop = 2 : c.Groups(0).TopFlexGov = True : c.Groups(0).TopFaceDc = 0.95
        Check("D FaceDc 0.95 iki sira KABUL", Ev(c, "D").Ok)
        c.Groups(0).TopFaceDc = 0.9499 : Check("D FaceDc 0.9499 RED", Not Ev(c, "D").Ok)
        c.Groups(0).TopFaceDc = 0.97 : c.Groups(0).RowsTop = 1 : Check("D tek sira RED", Not Ev(c, "D").Ok)
        c.Groups(0).RowsTop = 2 : c.Groups(0).TopFlexGov = False : Check("D As,min belirleyici RED", Not Ev(c, "D").Ok)
        Dim c2 = Mk("0", 1, 0.9) : c2.Groups(1).RowsBot = 2 : c2.Groups(1).BotFlexGov = True : c2.Groups(1).BotFaceDc = 0.99
        Check("D alt yuz KABUL", Ev(c2, "D").Ok)
    End Sub

    Sub TestE()
        Dim c = Mk("0", 1, 0.9)
        c.Groups(0).RowsBot = 2 : c.Groups(0).BotFlexGov = True
        c.Elems.Add(New BeamElemFeat With {.Group = "BG1", .Name = "E1", .Interior = True, .BotMargin = 1.1})
        Check("E marj 1.10 KABUL", Ev(c, "E").Ok)
        c.Elems(0).BotMargin = 1.1001 : Check("E marj 1.1001 RED", Not Ev(c, "E").Ok)
        c.Elems(0).BotMargin = 1.0 : c.Elems(0).Interior = False : Check("E dis aks RED", Not Ev(c, "E").Ok)
        c.Elems(0).Interior = True : c.Groups(0).RowsBot = 1 : Check("E tek sira RED", Not Ev(c, "E").Ok)
        c.Groups(0).RowsBot = 2 : c.Groups(0).BotFlexGov = False : Check("E As,min belirleyici RED", Not Ev(c, "E").Ok)
        c.Groups(0).BotFlexGov = True
        Dim c2 = Mk("0", 1, 0.79) : c2.Groups(0).RowsBot = 2 : c2.Groups(0).BotFlexGov = True : c2.Elems.Add(New BeamElemFeat With {.Group = "BG1", .Name = "E1", .Interior = True, .BotMargin = 1.0})
        Check("E kolon 0.79 RED", Not Ev(c2, "E").Ok)
        Dim m1 = Mk("0", 1, 0.9) : m1.Groups(0).RowsBot = 2 : m1.Groups(0).BotFlexGov = True : m1.Elems.Add(New BeamElemFeat With {.Group = "BG1", .Name = "E1", .Interior = True, .BotMargin = 1.0})
        Dim m2 = Mk("0", 1, 0.9) : m2.Groups(0).RowsBot = 2 : m2.Groups(0).BotFlexGov = True : m2.Elems.Add(New BeamElemFeat With {.Group = "BG1", .Name = "E1", .Interior = True, .BotMargin = 1.08})
        Check("E anahtar: marj kucuk once", Ev(m1, "E").Key < Ev(m2, "E").Key)
    End Sub

    Sub TestF()
        Dim c = Mk("0", 1, 0.5)
        For Each g In c.Groups : g.AvsRatioG = 1.15 : g.StirrupGov = "strength" : Next
        Check("F 2 grup 1.15 KABUL", Ev(c, "F").Ok)
        c.Groups(1).AvsRatioG = 1.149 : Check("F bir grup 1.149 RED", Not Ev(c, "F").Ok)
        c.Groups(1).AvsRatioG = 2.0 : c.Groups(1).TorsionRequired = True : Check("F burulmali grup sayilmaz RED", Not Ev(c, "F").Ok)
        c.Groups(1).TorsionRequired = False : c.Groups(1).StirrupGov = "smax(Av/s by strength)" : Check("F aralik smax RED", Not Ev(c, "F").Ok)
        'post-hoc okuma (IA 2026-12-02): smax(Av/s by strength) de kabul; digerleri (Avmin, smax-nominal, smax(Av/s by Avmin)) hala RED; varsayilan geri yuklenir
        N2Rules.FRule = "posthoc"
        Check("F posthoc smax(by strength) KABUL", Ev(c, "F").Ok)
        c.Groups(1).StirrupGov = "smax(Av/s by Avmin)" : Check("F posthoc smax(by Avmin) RED", Not Ev(c, "F").Ok)
        c.Groups(1).StirrupGov = "smax-nominal" : Check("F posthoc smax-nominal RED", Not Ev(c, "F").Ok)
        c.Groups(1).StirrupGov = "smax(Av/s by strength)" : c.Groups(1).AvsRatioG = 1.149 : Check("F posthoc oran 1.149 RED", Not Ev(c, "F").Ok)
        c.Groups(1).AvsRatioG = 1.15 : c.Groups(1).TorsionRequired = True : Check("F posthoc burulmali RED", Not Ev(c, "F").Ok)
        c.Groups(1).TorsionRequired = False : c.Groups(1).StirrupGov = "strength"
        N2Rules.FRule = "default"
        c.Groups(1).StirrupGov = "smax(Av/s by strength)" : Check("F varsayilan geri yuklendi: smax RED", Not Ev(c, "F").Ok)
    End Sub

    Sub TestSelection()
        Dim refs As New List(Of RefDesign) From {New RefDesign With {.Name = "n1", .X = New Integer() {0, 0, 0, 0, 0, 0, 0, 0}}}
        Dim none As New HashSet(Of String)
        'bir aday hem A1 hem D'ye uygun: A1'e gider, D baska aday secer
        Dim a = Mk("1,1,1,1,1,1,1,1", 100, 0.99) : a.Groups(0).RowsTop = 2 : a.Groups(0).TopFlexGov = True : a.Groups(0).TopFaceDc = 0.99
        Dim d = Mk("2,2,2,2,2,2,2,2", 200, 0.9) : d.Groups(0).RowsTop = 2 : d.Groups(0).TopFlexGov = True : d.Groups(0).TopFaceDc = 0.96
        Dim o = N2Select.SelectAll(New List(Of CandFeat) From {a, d}, refs, none)
        Check("secim: A1 = aday 0", o.Picks.ContainsKey("A1") AndAlso o.Picks("A1") = 0)
        Check("secim: D = aday 1 (aday 0 A1'e atandi)", o.Picks.ContainsKey("D") AndAlso o.Picks("D") = 1)
        Check("secim: atanan aday durumu atandi:A1", o.Status(0)(4) = "atandi:A1")
        Check("secim: A2 bos", Not o.Picks.ContainsKey("A2"))
        Check("secim: B, C, E, F bos", Not o.Picks.ContainsKey("B") AndAlso Not o.Picks.ContainsKey("C") AndAlso Not o.Picks.ContainsKey("E") AndAlso Not o.Picks.ContainsKey("F"))
        'Hamming: ref ile < 4 olan aday elenir
        Dim nr = Mk("0,0,0,1,1,0,0,0", 50, 0.99)
        Dim o2 = N2Select.SelectAll(New List(Of CandFeat) From {nr}, refs, none)
        Check("Hamming: n1'e 2 fark -> A1 bos", Not o2.Picks.ContainsKey("A1") AndAlso o2.Status(0)(0).StartsWith("Hamming<4 (n1)"))
        'N2 icinde Hamming
        Dim p1 = Mk("1,1,1,1,1,1,1,1", 100, 0.99, 0.99, 0.5, "g5")
        Dim p2 = Mk("1,1,1,1,1,1,2,2", 90, 0.985, 0.985, 0.5, "g6")      'A1'e 2 fark; baskin kisit farkli ama Hamming < 4
        Dim p3 = Mk("3,3,3,3,1,1,1,1", 95, 0.98, 0.98, 0.5, "g6")        'A1'e 4 fark, baskin kisit farkli
        Dim o3 = N2Select.SelectAll(New List(Of CandFeat) From {p1, p2, p3}, refs, none)
        Check("N2 ici Hamming: A1 = p1", o3.Picks("A1") = 0)
        Check("N2 ici Hamming: A2 p2 degil (Hamming<4), p3", o3.Picks.ContainsKey("A2") AndAlso o3.Picks("A2") = 2 AndAlso o3.Status(1)(1).StartsWith("Hamming<4 (N2-A1)"))
        'A2 ayrisma
        Dim q1 = Mk("1,1,1,1,1,1,1,1", 100, 0.99, 0.99, 0.5, "g5")
        Dim q2 = Mk("3,3,3,3,3,3,3,3", 90, 0.985, 0.985, 0.5, "g5")
        Dim o4 = N2Select.SelectAll(New List(Of CandFeat) From {q1, q2}, refs, none)
        Check("A2 ayrisma: ayni kolon+kisit -> ARANDI, BULUNAMADI", Not o4.Picks.ContainsKey("A2") AndAlso o4.Status(1)(1).StartsWith("A1'den ayrismiyor"))
        'siralama
        Dim r1 = Mk("1,1,1,1,1,1,1,1", 100, 0.98) : Dim r2 = Mk("3,3,3,3,3,3,3,3", 50, 0.98) : Dim r3 = Mk("5,5,5,5,5,5,5,5", 10, 0.97)
        Dim o5 = N2Select.SelectAll(New List(Of CandFeat) From {r1, r2, r3}, refs, none)
        Check("siralama: D/C esit -> maliyet kucuk (r2)", o5.Picks("A1") = 1)
        'Ext: yalniz E/F
        Dim e1 = Mk("1,1,1,1,1,1,1,1", 100, 0.99) : e1.Ext = True
        Dim o6 = N2Select.SelectAll(New List(Of CandFeat) From {e1}, refs, none)
        Check("Ext aday A1'e giremez", Not o6.Picks.ContainsKey("A1"))
        Dim e2 = Mk("1,1,1,1,1,1,1,1", 100, 0.9) : e2.Ext = True : e2.Groups(0).RowsBot = 2 : e2.Groups(0).BotFlexGov = True
        e2.Elems.Add(New BeamElemFeat With {.Group = "BG1", .Name = "E1", .Interior = True, .BotMargin = 1.01})
        Dim o7 = N2Select.SelectAll(New List(Of CandFeat) From {e2}, refs, none)
        Check("Ext aday izin yokken E'ye giremez", Not o7.Picks.ContainsKey("E"))
        Dim o8 = N2Select.SelectAll(New List(Of CandFeat) From {e2}, refs, New HashSet(Of String) From {"E", "F"})
        Check("Ext aday E izinliyken girer", o8.Picks.ContainsKey("E"))
        Dim o9 = N2Select.SelectAll(New List(Of CandFeat), refs, none)
        Check("bos havuz: hicbir sinif secilmez", o9.Picks.Count = 0)
    End Sub

    Sub TestAvsHand()
        Dim avm As Double
        Dim v As Double = N2Features.AvsEtabs(200000.0, 0.0, 300.0, 500.0, 30.0, avm)
        Near("AvsEtabs elle hesap (b300 h500 fc30 Vu200 kN)", v, 0.805275646097349, 1.0E-9)
        Near("Av,min elle hesap", avm, 0.25, 1.0E-12)
        Near("AvsEtabs Av,min bolgesi disi = 0 (Vu <= 0,5 phi Vc)", N2Features.AvsEtabs(45000.0, 0.0, 300.0, 500.0, 30.0, avm), 0.0, 1.0E-12)
        Near("AvsEtabs dusuk Vu: Av,min", N2Features.AvsEtabs(60000.0, 0.0, 300.0, 500.0, 30.0, avm), 0.25, 1.0E-12)
    End Sub

    Function Prob() As Ex3Problem
        Dim p As New Ex3Problem(New FrameSpec3D, New RcCore.PriceSet() With {.Fibre = 90.0}, False, ShearModels.ByName("delta", False), 1.0, False)
        p.Opts.ReportDrift = False
        Return p
    End Function

    Sub TestDll()
        Ex3Model.ColumnCheck3D.NoNonSwayExemption = True
        Ex3Model.RcCombos3D.IncludeDD = False
        Dim p = Prob()
        Dim anyOk As Boolean = False
        For Each xs In {"3,1,3,0,1,1,1,2,0,0,0,1", "4,0,3,0,1,2,0,1,0,0,0,0", "3,0,1,3,3,4,3,2,0,1,1,0"}
            Dim x = xs.Split(","c).Select(Function(s) Integer.Parse(s)).ToArray()
            Dim r = p.Evaluate(x)
            If r.T <> 0.0 Then
                Console.WriteLine("  (not: " & xs & " T=" & r.T & ")")
                Continue For
            End If
            anyOk = True
            Dim f1 = N2Features.Extract(r, x, "t"), f2 = N2Features.Extract(r, x, "t")
            Near(xs & " kolon D/C maks = ColRes", f1.ColDcMax(), r.ColRes.Values.Max(Function(c) c.DcrMax), 1.0E-12)
            Dim same As Boolean = f1.Elems.Count = f2.Elems.Count
            For i As Integer = 0 To f1.Elems.Count - 1
                If f1.Elems(i).TuRatio <> f2.Elems(i).TuRatio Then same = False
                If Not (f1.Elems(i).BotMargin = f2.Elems(i).BotMargin OrElse (Double.IsNaN(f1.Elems(i).BotMargin) AndAlso Double.IsNaN(f2.Elems(i).BotMargin))) Then same = False
            Next
            For i As Integer = 0 To f1.Groups.Count - 1
                If f1.Groups(i).AvsRatioG <> f2.Groups(i).AvsRatioG Then same = False
            Next
            Check(xs & " belirlenimlilik (iki cikarim ayni)", same)
            Check(xs & " ic aks kiris sayisi = 8", f1.Elems.Where(Function(e) e.Interior).Count() = 8)
            Check(xs & " kiris eleman sayisi = 24", f1.Elems.Count = 24)
            For Each g In f1.Groups
                Dim gname As String = g.Name
                Dim maxTu = f1.Elems.Where(Function(e) e.Group = gname).Max(Function(e) e.TuRatio)
                Check(xs & " " & gname & " TorsionRequired <=> max Tu/phiTth >= 1", g.TorsionRequired = (maxTu >= 1.0))
            Next
            Check(xs & " ic aks marjlari >= 1 (saglanan >= gerekli)", f1.Elems.Where(Function(e) e.Interior AndAlso Not Double.IsNaN(e.BotMargin)).All(Function(e) e.BotMargin >= 1.0 - 0.000000001))
            'grup zarfi Av/s: bagimsiz elle yeniden hesap
            Dim a = r.Analysis, fm = a.GrossFrame, m = fm.Model
            For Each g In f1.Groups
                Dim br = r.BeamRes(g.Name)
                Dim best As Double = 0.0
                For ei As Integer = 0 To m.Elements.Count - 1
                    If fm.IsColumn(ei) OrElse m.Elements(ei).Group <> g.Name Then Continue For
                    Dim vu As Double = 0.0, nt As Double = 0.0
                    For ci As Integer = 0 To a.Combos.Count - 1
                        If Not a.Combos(ci).Gross Then Continue For
                        Dim st = a.Station(ci)(ei)
                        vu = Math.Max(vu, Math.Abs(st(0)(1)) * 1000.0)
                        vu = Math.Max(vu, Math.Abs(st(st.Length - 1)(1)) * 1000.0)
                        For Each s In st : nt = Math.Max(nt, s(0) * 1000.0) : Next
                    Next
                    Dim d As Double = br.H - 60.0
                    Dim vc As Double = 0.1661 * Math.Sqrt(br.Fc) * br.B * d * Math.Max(0.0, 1.0 - nt / (3.5 * br.B * br.H))
                    Dim avmin As Double = Math.Max(0.062 * Math.Sqrt(br.Fc) * br.B / 420.0, 0.35 * br.B / 420.0)
                    Dim v As Double = If(vu <= 0.5 * 0.75 * vc, 0.0, Math.Max(Math.Max((vu / 0.75 - vc) / (413.685 * d), 0.0), avmin))
                    best = Math.Max(best, v / avmin)
                Next
                Near(xs & " " & g.Name & " Av/s oran bagimsiz elle", g.AvsRatioG, best, 0.000000001)
            Next
        Next
        Check("DLL testi: en az bir tasarim uygun (T = 0)", anyOk)
    End Sub

    Function Main(args As String()) As Integer
        TestHamming() : TestA() : TestB() : TestC() : TestD() : TestE() : TestF() : TestSelection() : TestAvsHand() : TestDll()
        Console.WriteLine("Toplam: PASS " & nPass & ", FAIL " & nFail)
        Return If(nFail = 0, 0, 1)
    End Function
End Module
