Imports System
Imports ETABSv1
Module M
    Sub Main(args() As String)
        Dim helper As cHelper = New Helper()
        Dim obj As cOAPI = helper.CreateObjectProgID("CSI.ETABS.API.ETABSObject")
        Console.WriteLine("ApplicationStart ret=" & obj.ApplicationStart())
        Dim m As cSapModel = obj.SapModel
        Try
            For Each f In args
                Console.WriteLine("OpenFile " & f & " ret=" & m.File.OpenFile(f))
                m.SetPresentUnits(eUnits.kN_mm_C)
                Try
                    Dim code As String = ""
                    m.DesignConcrete.GetCode(code)
                    Console.WriteLine("DESIGNCODE " & code)
                    For it As Integer = 1 To 40
                        Dim v As Double = 0
                        Dim rr = m.DesignConcrete.ACI318_14.GetPreference(it, v)
                        Console.WriteLine("ACI318_14 pref item " & it & " ret=" & rr & " value=" & v)
                    Next
                Catch ex As Exception
                    Console.WriteLine("PREFERR " & ex.Message)
                End Try
                Dim n As Integer = 0, names() As String = Nothing
                m.PropMaterial.GetNameList(n, names)
                For i As Integer = 0 To n - 1
                    Dim mt As eMatType = eMatType.Steel, sc As Integer = 0, col As Integer = 0, nt As String = "", gu As String = ""
                    m.PropMaterial.GetMaterial(names(i), mt, col, nt, gu)
                    Console.WriteLine("MATERIAL " & names(i) & " type=" & mt.ToString())
                    If mt = eMatType.Rebar Then
                        Dim fy, fu, efy, efu As Double, ss, sh, fc As Integer, ssm, ssu, fcTie As Double, useCal As Boolean
                        Dim ret = m.PropMaterial.GetORebar_1(names(i), fy, fu, efy, efu, ss, sh, ssm, ssu, fcTie, useCal)
                        Console.WriteLine("REBAR " & names(i) & " GetORebar_1 ret=" & ret & " Fy=" & fy & " Fu=" & fu & " eFy=" & efy & " eFu=" & efu & " (kN/mm2 = x1000 MPa) FyMPa=" & (fy * 1000) & " FuMPa=" & (fu * 1000) & " eFyMPa=" & (efy * 1000) & " eFuMPa=" & (efu * 1000))
                    End If
                Next
                Dim nf As Integer = 0, fnames() As String = Nothing
                Dim rn = m.PropFrame.GetNameList(nf, fnames)
                Console.WriteLine("PropFrame.GetNameList ret=" & rn & " n=" & nf)
                Dim fg = m.FrameObj.GetNameList(nf, fnames)
                Console.WriteLine("FrameObj n=" & nf)
                Dim secs As New System.Collections.Generic.HashSet(Of String)
                For Each nm In fnames
                    Dim pn As String = "", sa As String = ""
                    m.FrameObj.GetSection(nm, pn, sa)
                    secs.Add(pn)
                Next
                fnames = New System.Collections.Generic.List(Of String)(secs).ToArray() : nf = fnames.Length
                For i As Integer = 0 To nf - 1
                    Console.WriteLine("FRAMEPROP " & fnames(i))
                    If True Then
                        Try
                            Dim lm, cm As String, c1, c2, at, ab, bt, bb As Double
                            Dim rr = m.PropFrame.GetRebarBeam(fnames(i), lm, cm, c1, c2, at, ab, bt, bb)
                            Console.WriteLine("BEAMPROP " & fnames(i) & " longMat=" & lm & " confMat=" & cm & " ret=" & rr)
                        Catch ex As Exception
                            Console.WriteLine("ERR " & ex.Message)
                        End Try
                    End If
                Next
            Next
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
        End Try
    End Sub
End Module
