Imports System
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports Ex2Model
Imports FemRcModel

'DELTANS_PREREG.md (2026-12-13): salt-okunur arac. Programin delta_ns fonksiyonlarini (donmus T3 DLL) dogrudan cagirir; FEM/ETABS yok.
'Girdi csv (;): key;fc;depth;width;lu_mm;pu_N;betaDns;mA;mB  -> cikti: key;...;dns_noexempt;dns_nonsway;nonsway_limit;lu_over_r
Module Program
    Sub Main(args As String())
        If args.Length < 2 Then
            Console.WriteLine("Kullanim: Ex3DeltaNsChk <girdi.csv> <cikti.csv>") : Return
        End If
        Dim ci = CultureInfo.InvariantCulture
        Dim sb As New StringBuilder
        sb.AppendLine("key;fc;depth;width;lu_mm;pu_N;betaDns;mA;mB;dns_noexempt;dns_nonsway;nonsway_limit;lu_over_r")
        For Each ln In File.ReadAllLines(args(0)).Skip(1).Where(Function(l) l.Trim().Length > 0)
            Dim t = ln.Split(";"c)
            Dim fc = Double.Parse(t(1), ci), d = Double.Parse(t(2), ci), w = Double.Parse(t(3), ci), lu = Double.Parse(t(4), ci)
            Dim pu = Double.Parse(t(5), ci), bd = Double.Parse(t(6), ci), mA = Double.Parse(t(7), ci), mB = Double.Parse(t(8), ci)
            Dim ne = ColumnDesignGravity.DeltaNsNoExemption(fc, d, w, lu, pu, bd)
            Dim ns = ColumnDesignGravity.DeltaNsNonSway(fc, d, w, lu, pu, bd, mA, mB)
            Dim lim = ColumnDesignGravity.NonSwayLimit(mA, mB)
            sb.AppendLine(String.Join(";", t(0), t(1), t(2), t(3), t(4), t(5), t(6), t(7), t(8), ne.ToString("R", ci), ns.ToString("R", ci), lim.ToString("R", ci), (lu / (0.3 * d)).ToString("R", ci)))
        Next
        File.WriteAllText(args(1), sb.ToString(), New UTF8Encoding(False))
        Console.WriteLine("BITTI")
    End Sub
End Module
