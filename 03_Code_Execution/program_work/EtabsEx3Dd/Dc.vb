Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports ETABSv1
Imports FemCore
Imports FemRcModel
Imports Ex2Model
Imports Ex3Model

Module DcPart
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture

    Sub PrefsMode(a As Analysis3D, dz As Ex3Design, dname As String, vname As String)
        Dim se = Program.StartEtabs()
        Dim obj = se.Item1, m = se.Item2
        Dim P = Sub(s As String) Program.P(s)
        Try
            Dim pts As New Dictionary(Of Integer, String), frames As New Dictionary(Of Integer, String)
            Program.BuildEtabs(m, a.GrossFrame, False, pts, frames)
            Program.Chk(m.DesignConcrete.SetCode("ACI 318-14"), "SetCode")
            Dim code As String = ""
            m.DesignConcrete.GetCode(code)
            P("DESIGN-CODE " & code)
            Program.ListTables(m, "Preferences", "Overwrites")
            Dim pv As Double
            For it As Integer = 1 To 18
                If m.DesignConcrete.ACI318_14.GetPreference(it, pv) = 0 Then P("PREF " & it & " = " & pv.ToString(ci))
            Next
            Program.DumpTable(m, "Concrete Frame Design Preferences - ACI 318-14", 4)
            For Each v In {1, 2, 3, 4, 5, 6}
                Dim r As Integer = m.DesignConcrete.ACI318_14.SetPreference(5, CDbl(v))
                Dim back As Double
                m.DesignConcrete.ACI318_14.GetPreference(5, back)
                Dim fl() As String = Nothing
                Dim rows = Program.DisplayTable(m, "Concrete Frame Design Preferences - ACI 318-14", fl, True)
                Dim lbl As String = ""
                If fl IsNot Nothing AndAlso rows.Count > 0 Then
                    For k As Integer = 0 To fl.Length - 1
                        If fl(k).IndexOf("Seismic", StringComparison.OrdinalIgnoreCase) >= 0 OrElse fl(k).IndexOf("SDC", StringComparison.OrdinalIgnoreCase) >= 0 OrElse fl(k).IndexOf("Category", StringComparison.OrdinalIgnoreCase) >= 0 Then lbl &= fl(k) & "=" & rows(0)(k) & ";"
                    Next
                End If
                Dim fb As Double, fpd As Boolean
                Dim c0 As String = frames(Enumerable.Range(0, a.GrossFrame.Model.Elements.Count).First(Function(k) a.GrossFrame.IsColumn(k)))
                m.DesignConcrete.ACI318_14.SetOverwrite(c0, 1, 0.0, eItemType.Objects)
                m.DesignConcrete.ACI318_14.GetOverwrite(c0, 1, fb, fpd)
                P("SDC-SINAMA program belirlemeli çerçeve tipi okuması (SDC " & v & "): değer " & fb.ToString(ci) & " programDetermined=" & fpd)
                P("SDC-SINAMA SetPreference(5," & v & ") ret=" & r & " geri okuma " & back.ToString(ci) & " tablo: " & lbl)
            Next
            Dim fr0 As String = frames(Enumerable.Range(0, a.GrossFrame.Model.Elements.Count).First(Function(k) a.GrossFrame.IsColumn(k)))
            For Each v In {0, 1, 2, 3, 4, 5}
                Dim r As Integer = m.DesignConcrete.ACI318_14.SetOverwrite(fr0, 1, CDbl(v), eItemType.Objects)
                Dim back As Double, pd As Boolean
                m.DesignConcrete.ACI318_14.GetOverwrite(fr0, 1, back, pd)
                Dim fl() As String = Nothing
                Dim rows = Program.DisplayTable(m, "Concrete Column Overwrites - ACI 318-14", fl, True)
                Dim lbl As String = ""
                If fl IsNot Nothing AndAlso rows.Count > 0 Then
                    Dim row = rows.FirstOrDefault(Function(rw) rw.Contains(fr0))
                    If row Is Nothing Then row = rows(0)
                    For k As Integer = 0 To fl.Length - 1
                        If fl(k).IndexOf("FrameType", StringComparison.OrdinalIgnoreCase) >= 0 OrElse fl(k).IndexOf("Framing", StringComparison.OrdinalIgnoreCase) >= 0 OrElse fl(k).IndexOf("Sway", StringComparison.OrdinalIgnoreCase) >= 0 Then lbl &= fl(k) & "=" & row(k) & ";"
                    Next
                    If v = 0 Then P("OVERWRITE-TABLO alanlar=" & String.Join("|", fl)) : P("   " & String.Join("|", row))
                End If
                P("FRAMING-SINAMA SetOverwrite(1," & v & ") ret=" & r & " geri okuma " & back.ToString(ci) & " (program determined=" & pd & ") tablo: " & lbl)
            Next
        Catch ex As Exception
            P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
        End Try
    End Sub

End Module
