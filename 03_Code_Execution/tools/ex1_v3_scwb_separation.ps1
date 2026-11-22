# Ö1 V3 test A: SCWB ΣMnc / ΣMnb ayrımı. ETABS yalnız ORAN (ΣMnc/ΣMnb) verir. İki koşu: taban (kiriş donatısı ×1,0) ve ölçekli (×s).
# Mantık (ÇIKARIM): ETABS ΣMnb'si ELLE ΣMnb'ye eşitse, ETABS oranı × ELLE ΣMnb = ETABS'in ima ettiği ΣMnc, iki koşuda AYNI çıkar.
# ETABS ΣMnb'si ELLE'den farklıysa (ör. farklı Mn tanımı) ima edilen ΣMnc ölçekle değişir. Yön eşlemesi (major/minor ↔ x/y) tabanda programa en yakın eşleşmeyle seçilir ve ölçekli koşuya aynen uygulanır.
# Kullanım: powershell -File ex1_v3_scwb_separation.ps1 -Base <console_design/all.txt> -Scaled <console_design.txt> -Scale 1.2 -Out <md>
param([Parameter(Mandatory)][string]$Base, [Parameter(Mandatory)][string]$Scaled, [double]$Scale = 1.2, [Parameter(Mandatory)][string]$OutFile)
$ci = [Globalization.CultureInfo]::InvariantCulture
$fy = 420.0
function Mn([double]$As, [double]$b, [double]$d, [double]$fc) { if ($As -le 0) { return 0.0 }; $a = $As * $fy / (0.85 * $fc * $b); return $As * $fy * ($d - $a / 2.0) / 1e6 }   # kN.m, phi = 1
$lb = Get-Content -LiteralPath $Base -Encoding UTF8; $ls = Get-Content -LiteralPath $Scaled -Encoding UTF8
$grp = @{}
foreach ($l in $lb) { if ($l -match '^BEAMGROUP (\S+) B=(\S+) H=(\S+) fc=(\S+) AsTop=(\S+) AsBot=(\S+)') { $grp[$Matches[1]] = @{ b = [double]::Parse($Matches[2], $ci); h = [double]::Parse($Matches[3], $ci); fc = [double]::Parse($Matches[4], $ci); t = [double]::Parse($Matches[5], $ci); bo = [double]::Parse($Matches[6], $ci) } } }
# kombinasyon kümesi: (grup, tip) -> taban ve ölçekli ΣMb
$combo = @()
foreach ($k in $grp.Keys) { $g = $grp[$k]; $d = $g.h - 60.0
  $mt = Mn $g.t $g.b $d $g.fc; $mb = Mn $g.bo $g.b $d $g.fc; $mt2 = Mn ($g.t * $Scale) $g.b $d $g.fc; $mb2 = Mn ($g.bo * $Scale) $g.b $d $g.fc
  $combo += [pscustomobject]@{ key = "$k both"; base = $mt + $mb; scaled = $mt2 + $mb2 }
  $combo += [pscustomobject]@{ key = "$k max"; base = [Math]::Max($mt, $mb); scaled = [Math]::Max($mt2, $mb2) } }
function Parse-Scwb($lines) { $r = @{}; foreach ($l in $lines) { if ($l.StartsWith("SCWBROW,")) { $t = $l.Split(','); $h = @{}; for ($i = 2; $i -lt $t.Length - 1; $i += 2) { $h[$t[$i]] = $t[$i + 1] }
  $g = { param($k) if ($h[$k] -eq 'NA') { $null } else { [double]::Parse($h[$k], $ci) } }
  $r[$t[1]] = [pscustomobject]@{ joint = $t[1]; maj = [double]::Parse($h.ETABS_BC_major, $ci); min = [double]::Parse($h.ETABS_BC_minor, $ci); xMc = (& $g 'progX_SumMc_kNm'); xMb = (& $g 'progX_SumMb_kNm'); yMc = (& $g 'progY_SumMc_kNm'); yMb = (& $g 'progY_SumMb_kNm') } } }; return $r }
$sb0 = Parse-Scwb $lb; $sb1 = Parse-Scwb $ls
function Match-Combo([double]$v) { $best = $null; $bd = 9; foreach ($c in $combo) { $dd = [Math]::Abs($c.base / $v - 1); if ($dd -lt $bd) { $bd = $dd; $best = $c } }; if ($bd -lt 0.001) { return $best } else { return $null } }
$rows = @(); $n = 0
foreach ($jn in ($sb0.Keys | Sort-Object)) {
  $a = $sb0[$jn]; $b = $sb1[$jn]; if ($b -eq $null -or $a.xMb -eq $null -or $a.yMb -eq $null) { continue }
  $cx = Match-Combo $a.xMb; $cy = Match-Combo $a.yMb; if ($cx -eq $null -or $cy -eq $null) { continue }
  $px = $a.xMc / $a.xMb; $py = $a.yMc / $a.yMb
  # eşleme: (maj↔x, min↔y) ya da (maj↔y, min↔x); programa en yakın olanı tabanda seç
  $e1 = [Math]::Abs($a.maj / $px - 1) + [Math]::Abs($a.min / $py - 1); $e2 = [Math]::Abs($a.maj / $py - 1) + [Math]::Abs($a.min / $px - 1)
  if ($e1 -le $e2) { $mapNote = "maj=x"; $dirs = @(@($a.maj, $b.maj, $a.xMb, $cx.scaled, $a.xMc), @($a.min, $b.min, $a.yMb, $cy.scaled, $a.yMc)) } else { $mapNote = "maj=y"; $dirs = @(@($a.maj, $b.maj, $a.yMb, $cy.scaled, $a.yMc), @($a.min, $b.min, $a.xMb, $cx.scaled, $a.xMc)) }
  foreach ($d in $dirs) {
    $impBase = $d[0] * $d[2]          # ETABS oranı × ELLE ΣMb(taban)
    $impScal = $d[1] * $d[3]          # ETABS oranı(ölçekli) × ELLE ΣMb(ölçekli)
    $rows += [pscustomobject]@{ joint = $jn; map = $mapNote; etabsBC_base = $d[0]; etabsBC_scaled = $d[1]; ELLE_Mb_base = $d[2]; ELLE_Mb_scaled = $d[3]; implied_Mc_base = $impBase; implied_Mc_scaled = $impScal; PROGRAM_Mc = $d[4]; scaled_over_base = $impScal / $impBase; impliedBase_over_PROGRAM = $impBase / $d[4]; BCratio_scaled_over_base = $d[1] / $d[0]; Mb_ratio = $d[3] / $d[2] }
  }
}
$rows | Export-Csv -LiteralPath ([IO.Path]::ChangeExtension($OutFile, "csv")) -NoTypeInformation -Encoding UTF8
$sbd = New-Object System.Text.StringBuilder
function W($s) { [void]$sbd.AppendLine($s) }
function Stat($vals) { $s = @($vals | Sort-Object); "{0:F4} / {1:F4} / {2:F4}" -f $s[0], $s[[int][Math]::Floor($s.Count / 2)], $s[-1] }
W "# Ö1 V3 test A — SCWB ΣMnc / ΣMnb ayrımı (kiriş donatısı ×$Scale)"
W "Girdi: taban $Base ; ölçekli $Scaled. ETABS-DOĞRUDAN yalnız ETABS ORANI (BC = ΣMnc/ΣMnb); ΣMnb ELLE (φ=1, fy=420, d = h − 60, ACI dikdörtgen blok); ΣMnc ima edilen değer = ÇIKARIM."
W ""
W "Eşleşen (birleşim × yön) sayısı: $($rows.Count) ($(@($rows | Group-Object joint).Count) birleşim)."
W "- ELLE ΣMnb ölçek oranı (ölçekli/taban), min / medyan / max: $(Stat ($rows.Mb_ratio))"
W "- ETABS BC oranı ölçekli/taban, min / medyan / max: $(Stat ($rows.BCratio_scaled_over_base))   (ETABS ΣMnb ≈ ELLE ise bu değer ≈ 1 / Mb_ratio olur)"
W "- İma edilen ETABS ΣMnc (ölçekli) / (taban), min / medyan / max: $(Stat ($rows.scaled_over_base))   (1,000 ⇒ ETABS ΣMnb, ELLE ΣMnb ile aynı ölçeklenir ⇒ taban farkı ΣMnc tarafında)"
W "- İma edilen ETABS ΣMnc (taban) / PROGRAM ΣMnc, min / medyan / max: $(Stat ($rows.impliedBase_over_PROGRAM))   (ETABS ΣMnb = ELLE varsayımıyla; 1,000'dan sapma = ΣMnc farkı)"
W ""
W "| birleşim | eşleme | BC taban | BC ölçekli | ELLE ΣMb taban kN·m | ELLE ΣMb ölçekli | ima ΣMc taban | ima ΣMc ölçekli | PROGRAM ΣMc | ölçekli/taban | ima(taban)/PROGRAM |"; W "|---|---|---|---|---|---|---|---|---|---|---|"
foreach ($r in ($rows | Sort-Object impliedBase_over_PROGRAM | Select-Object -First 6) + ($rows | Sort-Object impliedBase_over_PROGRAM -Descending | Select-Object -First 4)) {
  W ("| {0} | {1} | {2:F3} | {3:F3} | {4:F1} | {5:F1} | {6:F1} | {7:F1} | {8:F1} | {9:F4} | {10:F4} |" -f $r.joint, $r.map, $r.etabsBC_base, $r.etabsBC_scaled, $r.ELLE_Mb_base, $r.ELLE_Mb_scaled, $r.implied_Mc_base, $r.implied_Mc_scaled, $r.PROGRAM_Mc, $r.scaled_over_base, $r.impliedBase_over_PROGRAM) }
[IO.File]::WriteAllText($OutFile, $sbd.ToString(), (New-Object Text.UTF8Encoding($true)))
"wrote $OutFile ; rows $($rows.Count)"
