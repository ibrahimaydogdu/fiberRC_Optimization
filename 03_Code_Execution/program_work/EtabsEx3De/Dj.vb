Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports ETABSv1
Imports FemCore
Imports FemRcModel
Imports RcCore
Imports Ex2Model
Imports Ex3Model

'V2c J okumasi (2026-11-23): ETABS PropFrame.GetSectProps J'si; mid/big/min/ort tasarim kesitleri; FEM Roark (FemRcModel) ve Saint-Venant (Ex3Torsion; yalniz JDLL derlemesi). Analiz YOK.
Module DjPart
    ReadOnly ci As CultureInfo = CultureInfo.InvariantCulture
    Sub JProbe(outDir As String)
        Dim se = Program.StartEtabs()
        Dim obj = se.Item1, m = se.Item2
        Dim sb As New StringBuilder
        sb.AppendLine("design;section;b_mm;h_mm;etabs_J;roark_J;saintvenant_J;used_J_in_dll;etabs_over_roark;etabs_over_sv;etabs_over_used")
        Try
            Program.Chk(m.InitializeNewModel(eUnits.kN_m_C), "InitializeNewModel")
            Program.Chk(m.File.NewBlank(), "NewBlank")
            Program.Chk(m.PropMaterial.SetMaterial("C30", eMatType.Concrete), "SetMaterial")
            Program.Chk(m.PropMaterial.SetMPIsotropic("C30", 30000000.0, 0.2, 0.00001), "SetMPIsotropic")
            For Each dn In {"mid", "big", "min", "ort"}
                Dim spec As New FrameSpec3D
                Dim prob As New Ex3Problem(spec, New RcCore.PriceSet(), False, ShearModels.ByName("delta", False))
                Dim dz As Ex3Design = prob.Decode(Program.DesignX(dn))
                Dim defs = Ex3Evaluator.Defs(dz)
                For Each kv In defs
                    Dim nm As String = dn & "_" & kv.Key
                    Program.Chk(m.PropFrame.SetRectangle(nm, "C30", kv.Value.H / 1000.0, kv.Value.B / 1000.0), "SetRectangle " & nm)
                    Dim area, as2, as3, tor, i22, i33, s22, s33, z22, z33, r22, r33 As Double
                    Program.Chk(m.PropFrame.GetSectProps(nm, area, as2, as3, tor, i22, i33, s22, s33, z22, z33, r22, r33), "GetSectProps " & nm)
                    Dim rk = RcFrameBuilder.MakeSection(nm, kv.Value.B, kv.Value.H, kv.Value.Fc, 25.0, 1.0)
                    Dim sv As Double = 0.0, used As Double = 0.0
#If JDLL Then
                    sv = Ex3Torsion.SaintVenantJ(kv.Value.B / 1000.0, kv.Value.H / 1000.0)
                    used = Ex3Torsion.MakeSection(nm, kv.Value.B, kv.Value.H, kv.Value.Fc, 25.0, 1.0).J
#End If
                    sb.AppendLine(dn & ";" & kv.Key & ";" & kv.Value.B & ";" & kv.Value.H & ";" & tor.ToString("R", ci) & ";" & rk.J.ToString("R", ci) & ";" & sv.ToString("R", ci) & ";" & used.ToString("R", ci) & ";" & (tor / rk.J).ToString("F6", ci) & ";" & If(sv > 0, (tor / sv).ToString("F6", ci), "") & ";" & If(used > 0, (tor / used).ToString("F6", ci), ""))
                Next
            Next
            File.WriteAllText(Path.Combine(outDir, "jprobe.csv"), sb.ToString(), New UTF8Encoding(True))
            Program.P(sb.ToString())
        Catch ex As Exception
            Program.P("EXCEPTION " & ex.GetType().Name & ": " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            Try : obj.ApplicationExit(False) : Catch : End Try
        End Try
    End Sub
End Module
