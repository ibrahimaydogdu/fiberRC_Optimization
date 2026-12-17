$f = "DesignBeam.vb"
$t = [System.IO.File]::ReadAllText($f)
# 1) early return for GZERO non-cracked pass
$t = $t.Replace("    Sub Run(fa As FrameAnalysis, spec As FrameSpec, tp As TbdyParams, cracked As Boolean, P As Action(Of String), Chk As Action(Of Integer, String))`n        Dim helper As cHelper = New Helper()",
"    Sub Run(fa As FrameAnalysis, spec As FrameSpec, tp As TbdyParams, cracked As Boolean, P As Action(Of String), Chk As Action(Of Integer, String))`n        Dim gz As Boolean = Environment.GetEnvironmentVariable(`"V3B_GZERO`") = `"1`"        'V3b test B: gravity factors (G, Q, S) of the seismic combinations set to zero; only the cracked (seismic) pass is run`n        If gz AndAlso Not cracked Then Return`n        Dim helper As cHelper = New Helper()")
# 2) zero gravity terms
$t = $t.Replace("            Dim beamSh As New Dictionary(Of String, BeamShearResult)`n",
"            If gz Then`n                For Each c0 In cl : c0.Terms = c0.Terms.Where(Function(tt) tt.Item1 = `"EX`" OrElse tt.Item1 = `"EY`").ToList() : Next`n                P(`"V3B GZERO: combinations reduced to the earthquake terms: `" & String.Join(`" ; `", cl.Select(Function(c0) c0.Name & `"=`" & String.Join(`"+`", c0.Terms.Select(Function(tt) tt.Item2.ToString(`"G3`", ci) & tt.Item1)))))`n            End If`n            Dim beamSh As New Dictionary(Of String, BeamShearResult)`n")
# 3) declare locals
$t = $t.Replace("                    Dim pV As Double`n", "                    Dim pV As Double`n                    Dim mprT0 As Double = 0, mprB0 As Double = 0, vp0 As Double = 0, vg0 As Double = 0, ve0 As Double = 0`n")
$t = $t.Replace("                        Dim ve As Double = vp + vg`n", "                        Dim ve As Double = vp + vg`n                        mprT0 = mprT : mprB0 = mprB : vp0 = vp : vg0 = vg : ve0 = ve`n")
# 4) BEAMROW print (after nCmp += 1)
$row = @'
                    If Program.V3Res IsNot Nothing AndAlso beamSh.ContainsKey(e.Group) Then
                        Dim bsx = beamSh(e.Group)
                        P("BEAMROW," & c.Name & "," & e.Name & "," & fr & "," & e.Group & ",b," & d.B.ToString("R", ci) & ",h," & d.H.ToString("R", ci) & ",fc," & d.Fc.ToString("R", ci) & ",dd," & dd.ToString("R", ci) & ",ln_mm," & ln.ToString("R", ci) &
                          ",AsTopE," & r.TopArea.ToString("R", ci) & ",AsBotE," & r.BotArea.ToString("R", ci) & ",TopReqE," & r.TopReq.ToString("R", ci) & ",BotReqE," & r.BotReq.ToString("R", ci) &
                          ",VareaE," & r.VArea.ToString("R", ci) & ",VminE," & r.VMin.ToString("R", ci) & ",AvMinProg," & avMin.ToString("R", ci) &
                          ",mprT_Nmm," & mprT0.ToString("R", ci) & ",mprB_Nmm," & mprB0.ToString("R", ci) & ",vp_N," & vp0.ToString("R", ci) & ",vg_N," & vg0.ToString("R", ci) & ",ve_N," & ve0.ToString("R", ci) & ",pV," & pV.ToString("R", ci) &
                          ",prodVe_N," & bsx.Ve.ToString("R", ci) & ",prodVdy_N," & bsx.Vdy.ToString("R", ci) & ",prodVseis_N," & bsx.Vseis.ToString("R", ci) & ",prodAvConf," & bsx.AvConfPerS.ToString("R", ci) & ",prodZeroVc," & If(bsx.ZeroVc, 1, 0) & ",cracked," & If(cracked, 1, 0))
                    End If
'@
$row = $row
$t = $t.Replace("                    nCmp += 1`n", "                    nCmp += 1`n" + $row + "`n")
[System.IO.File]::WriteAllText($f, $t)
"done"
