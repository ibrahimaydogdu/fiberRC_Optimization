$f = "Design.vb"
$t = [System.IO.File]::ReadAllText($f)
$anchor = "                    If pjx IsNot Nothing Then cntJ += 1"
$add = @'
                    P("SCWBROW," & jn & ",colElem," & en & ",ETABS_BC_major," & bc1(i).ToString("R", ci) & ",ETABS_BC_minor," & bc2(i).ToString("R", ci) & ",progX_SumMc_kNm," & If(pbx Is Nothing, "NA", (pbx.SumMrColumns / 1.0E6).ToString("R", ci)) & ",progX_SumMb_kNm," & If(pbx Is Nothing, "NA", (pbx.SumMrBeams / 1.0E6).ToString("R", ci)) & ",progY_SumMc_kNm," & If(pby Is Nothing, "NA", (pby.SumMrColumns / 1.0E6).ToString("R", ci)) & ",progY_SumMb_kNm," & If(pby Is Nothing, "NA", (pby.SumMrBeams / 1.0E6).ToString("R", ci)))
'@
$t = $t.Replace($anchor, $add + "`n" + $anchor)
[System.IO.File]::WriteAllText($f, $t)
"ok"
