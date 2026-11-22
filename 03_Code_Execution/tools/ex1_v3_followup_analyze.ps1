# Ö1 V3 takip analizi: EtabsEx1_V3b günlüğündeki BEAMROW / SCWBROW / BEAMGROUP satırlarını okur, ELLE (bağımsız kod yolu) hesapla yan yana koyar.
# Kullanım: powershell -File ex1_v3_followup_analyze.ps1 -Log <console_all.txt|console_beam.txt> -Out <analysis.md> -Code O1-P [-Log2 <ikinci günlük>]
# Etiketler: PROGRAM (program formülü ETABS donatısı üzerinde, araç içi) / ETABS-DOĞRUDAN / ELLE (bu betik, ACI 318M-14 formülleri) / ÇIKARIM.
param([Parameter(Mandatory)][string]$Log, [Parameter(Mandatory)][string]$Out, [string]$Code = "")
$ci = [Globalization.CultureInfo]::InvariantCulture
$lines = Get-Content -LiteralPath $Log -Encoding UTF8
function KV($line) {  # "NAME,a,b,c,d,key,val,key,val,..." -> hashtable (first 5 tokens positional)
  $t = $line.Split(','); $h = @{}; $h._tok = $t
  for ($i = 5; $i -lt $t.Length - 1; $i += 2) { $h[$t[$i]] = $t[$i + 1] }
  return $h
}
$fy = 420.0
function Mpr([double]$As, [double]$b, [double]$d, [double]$fc, [double]$fs) {  # ELLE: rectangular stress block, N.mm
  if ($As -le 0) { return 0.0 }
  $a = $As * $fs / (0.85 * $fc * $b); return $As * $fs * ($d - $a / 2.0)
}
$rows = @()
foreach ($l in $lines) {
  if ($l.StartsWith("BEAMROW,")) {
    $h = KV $l
    $o = [ordered]@{ combo = $h._tok[1]; beam = $h._tok[2]; frame = $h._tok[3]; group = $h._tok[4]; cracked = [int]$h.cracked }
    foreach ($k in 'b','h','fc','dd','ln_mm','AsTopE','AsBotE','TopReqE','BotReqE','VareaE','VminE','AvMinProg','mprT_Nmm','mprB_Nmm','vp_N','vg_N','ve_N','pV','prodVe_N','prodVdy_N','prodVseis_N','prodAvConf') { $o[$k] = [double]::Parse($h[$k], $ci) }
    $o.prodZeroVc = [int]$h.prodZeroVc
    $rows += [pscustomobject]$o
  }
}
$sb = New-Object System.Text.StringBuilder
function W($s) { [void]$sb.AppendLine($s) }
W "# Ö1 V3 takip analizi — $Code (günlük: $Log)"
W "Üretici: ex1_v3_followup_analyze.ps1. Etiketler: PROGRAM / ETABS-DOĞRUDAN / ELLE / ÇIKARIM. BEAMROW satırı sayısı: $($rows.Count)."
$seis = $rows | Where-Object { $_.cracked -eq 1 }
if ($seis.Count -gt 0) {
  # --- (C) tüm kiriş x birleşim satırları ---
  W ""; W "## C. Kiriş × birleşim: Av/s (mm²/mm). ETABS-DOĞRUDAN = VareaE (istasyon zarfı); PROGRAM = pV (program formülü, ETABS donatısıyla); ELLE = bu betik; prod = programın üretim tasarımı (grup maksimumu)"
  $tbl = @()
  foreach ($r in $seis) {
    $mT = Mpr $r.AsTopE $r.b $r.dd $r.fc (1.25 * $fy); $mB = Mpr $r.AsBotE $r.b $r.dd $r.fc (1.25 * $fy)
    $ve = ($mT + $mB) / $r.ln_mm + $r.vg_N
    $avMinHand = [Math]::Max(0.062 * [Math]::Sqrt($r.fc) * $r.b / $fy, 0.35 * $r.b / $fy)
    $hand = [Math]::Max($ve / 0.75 / ($fy * $r.dd), $avMinHand)
    $tbl += [pscustomobject]@{ combo = $r.combo; beam = $r.beam; group = $r.group; fc = $r.fc; b = $r.b; ln = [Math]::Round($r.ln_mm, 0); AsTop = [Math]::Round($r.AsTopE, 0); AsBot = [Math]::Round($r.AsBotE, 0)
      MprHandVsProbe = [Math]::Round(($mT + $mB) / ($r.mprT_Nmm + $r.mprB_Nmm), 5); vg_kN = [Math]::Round($r.vg_N / 1000, 2); ve_hand_kN = [Math]::Round($ve / 1000, 2); ve_prog_kN = [Math]::Round($r.ve_N / 1000, 2)
      AvS_ETABS = $r.VareaE; AvS_PROGRAM = $r.pV; AvS_ELLE = $hand; AvMin_ETABS = $r.VminE; AvMin_hand = $avMinHand
      ratio_PROGRAM_ETABS = if ($r.VareaE -gt 1e-9) { $r.pV / $r.VareaE } else { $null }; ratio_ELLE_ETABS = if ($r.VareaE -gt 1e-9) { $hand / $r.VareaE } else { $null }
      ETABS_at_min = [int]($r.VareaE -le $r.VminE * 1.0001 + 1e-9); prodAvConf = $r.prodAvConf; prodZeroVc = $r.prodZeroVc }
  }
  $tbl | Export-Csv -LiteralPath ([IO.Path]::ChangeExtension($Out, "csv")) -NoTypeInformation -Encoding UTF8
  foreach ($cb in ($tbl | Group-Object combo)) {
    $rr = $cb.Group | Where-Object { $_.ratio_PROGRAM_ETABS -ne $null }
    $s = $rr | Sort-Object ratio_PROGRAM_ETABS
    $med = $s[[int]([Math]::Floor($s.Count / 2))].ratio_PROGRAM_ETABS
    $n95 = @($rr | Where-Object { $_.ratio_PROGRAM_ETABS -lt 0.95 }).Count
    $nMin = @($cb.Group | Where-Object { $_.ETABS_at_min -eq 1 }).Count
    W ("- **{0}**: kiriş sayısı {1}; PROGRAM/ETABS Av/s min {2:F3} medyan {3:F3} max {4:F3}; < 0,95 olan kiriş {5}; ETABS değeri kendi Av,min'inde olan kiriş {6}; ELLE/PROGRAM max |fark| {7:E2}" -f $cb.Name, $rr.Count, $s[0].ratio_PROGRAM_ETABS, $med, $s[-1].ratio_PROGRAM_ETABS, $n95, $nMin, (($rr | ForEach-Object { [Math]::Abs($_.AvS_ELLE / $_.AvS_PROGRAM - 1) } | Measure-Object -Maximum).Maximum))
  }
  W ""; W "### En düşük 6 oran (PROGRAM/ETABS) — birleşim, kiriş"
  W "| birleşim | kiriş | grup | fc | b | ln mm | vg kN | Ve_ELLE kN | Av/s ETABS | Av/s PROGRAM | Av/s ELLE | PROGRAM/ETABS | ELLE/ETABS | ETABS Av,min'de |"; W "|---|---|---|---|---|---|---|---|---|---|---|---|---|---|"
  foreach ($x in ($tbl | Where-Object { $_.ratio_PROGRAM_ETABS -ne $null } | Sort-Object ratio_PROGRAM_ETABS | Select-Object -First 6)) { W ("| {0} | {1} | {2} | {3} | {4} | {5} | {6} | {7} | {8:F4} | {9:F4} | {10:F4} | {11:F3} | {12:F3} | {13} |" -f $x.combo, $x.beam, $x.group, $x.fc, $x.b, $x.ln, $x.vg_kN, $x.ve_hand_kN, $x.AvS_ETABS, $x.AvS_PROGRAM, $x.AvS_ELLE, $x.ratio_PROGRAM_ETABS, $x.ratio_ELLE_ETABS, $x.ETABS_at_min) }
  W ""; W "### 0,92–0,95 bandındaki oranlar (V3-B2(i) satırlarının kaynağı): birleşim, kiriş"
  W "| birleşim | kiriş | grup | Av/s ETABS | Av/s PROGRAM | PROGRAM/ETABS | ETABS Av,min'de | gravite vg kN |"; W "|---|---|---|---|---|---|---|---|"
  foreach ($x in ($tbl | Where-Object { $_.ratio_PROGRAM_ETABS -ne $null -and $_.ratio_PROGRAM_ETABS -ge 0.92 -and $_.ratio_PROGRAM_ETABS -le 0.95 } | Sort-Object ratio_PROGRAM_ETABS | Select-Object -First 14)) { W ("| {0} | {1} | {2} | {3:F4} | {4:F4} | {5:F3} | {6} | {7} |" -f $x.combo, $x.beam, $x.group, $x.AvS_ETABS, $x.AvS_PROGRAM, $x.ratio_PROGRAM_ETABS, $x.ETABS_at_min, $x.vg_kN) }
  # --- C2: hakem/Critic kök neden testi: ETABS kapasite kesmesi hangi donatı tabanıyla ve hangi Vc kuralıyla eşleşiyor? (ELLE varyantları) ---
  $bgp = @{}
  foreach ($l in $lines) { if ($l -match '^BEAMGROUP (\S+) B=(\S+) H=(\S+) fc=(\S+) AsTop=(\S+) AsBot=(\S+)') { $bgp[$Matches[1]] = @{ t = [double]::Parse($Matches[5], $ci); bo = [double]::Parse($Matches[6], $ci) } } }
  W ""; W "## C2. ETABS Av/s ↔ ELLE varyantları (ETABS-DOĞRUDAN = VareaE). Varyantlar: H1 = ETABS TopArea/BotArea (gerekli alan zarfı) ile Mpr, Vc = 0 (araçtaki PROGRAM); H2 = SAĞLANAN grup As (SetRebarBeam girdisi) ile Mpr, Vc = 0; H3 = SAĞLANAN As, ACI 18.6.5.2 kuralı: Vp ≥ 0,5·Ve ise Vc = 0, değilse Vc = 0,17√f'c·b·d; fyt = 420 (a) ve 413,69 MPa = 60 ksi (b). Oran = ELLE / ETABS."
  W "| birleşim | n | H1 med (min–max) | H2a med (min–max) | H3a med (min–max) | H3b med (min–max) | H3a, |oran−1| ≤ %1 olan kiriş | H3b, ≤ %1 |"; W "|---|---|---|---|---|---|---|---|"
  $c2 = @()
  foreach ($r in $seis) {
    $pg = $bgp[$r.group]; if ($pg -eq $null -or $r.VareaE -le 1e-9) { continue }
    $mT = Mpr $pg.t $r.b $r.dd $r.fc (1.25 * $fy); $mB = Mpr $pg.bo $r.b $r.dd $r.fc (1.25 * $fy)
    $vp = ($mT + $mB) / $r.ln_mm; $ve = $vp + $r.vg_N; $vc = 0.17 * [Math]::Sqrt($r.fc) * $r.b * $r.dd
    $am = [Math]::Max(0.062 * [Math]::Sqrt($r.fc) * $r.b / $fy, 0.35 * $r.b / $fy)
    $h1 = [Math]::Max(((Mpr $r.AsTopE $r.b $r.dd $r.fc (1.25 * $fy)) + (Mpr $r.AsBotE $r.b $r.dd $r.fc (1.25 * $fy))) / $r.ln_mm + $r.vg_N, 0) / 0.75 / ($fy * $r.dd); $h1 = [Math]::Max($h1, $am)
    $h2a = [Math]::Max($ve / 0.75 / ($fy * $r.dd), $am)
    $vcu = if ($vp -ge 0.5 * $ve) { 0.0 } else { $vc }
    $h3a = [Math]::Max([Math]::Max($ve / 0.75 - $vcu, 0) / ($fy * $r.dd), $am)
    $h3b = [Math]::Max([Math]::Max($ve / 0.75 - $vcu, 0) / (413.69 * $r.dd), $am)
    $c2 += [pscustomobject]@{ combo = $r.combo; beam = $r.beam; group = $r.group; etabs = $r.VareaE; h1 = $h1 / $r.VareaE; h2a = $h2a / $r.VareaE; h3a = $h3a / $r.VareaE; h3b = $h3b / $r.VareaE; vpOverVe = $vp / $ve }
  }
  foreach ($cb in ($c2 | Group-Object combo)) {
    $f = { param($p) $v = @($cb.Group | ForEach-Object { $_.$p } | Sort-Object); ("{0:F3} ({1:F3}–{2:F3})" -f $v[[int][Math]::Floor($v.Count / 2)], $v[0], $v[-1]) }
    $n3a = @($cb.Group | Where-Object { [Math]::Abs($_.h3a - 1) -le 0.01 }).Count; $n3b = @($cb.Group | Where-Object { [Math]::Abs($_.h3b - 1) -le 0.01 }).Count
    W ("| {0} | {1} | {2} | {3} | {4} | {5} | {6} | {7} |" -f $cb.Name, $cb.Count, (& $f 'h1'), (& $f 'h2a'), (& $f 'h3a'), (& $f 'h3b'), $n3a, $n3b)
  }
  $c2 | Export-Csv -LiteralPath ([IO.Path]::ChangeExtension($Out, "c2.csv")) -NoTypeInformation -Encoding UTF8
  W ""; W "En sapan 8 kiriş×birleşim (H3b ↔ ETABS): "; W "| birleşim | kiriş | grup | ETABS Av/s | H3b/ETABS | H3a/ETABS | Vp/Ve |"; W "|---|---|---|---|---|---|---|"
  foreach ($x in ($c2 | Sort-Object { [Math]::Abs($_.h3b - 1) } -Descending | Select-Object -First 8)) { W ("| {0} | {1} | {2} | {3:F4} | {4:F3} | {5:F3} | {6:F3} |" -f $x.combo, $x.beam, $x.group, $x.etabs, $x.h3b, $x.h3a, $x.vpOverVe) }
  # --- (B) üç kiriş: program / ETABS / elle ---
  W ""; W "## B. Üç kirişlik elle Ve tablosu (birleşim başına en düşük oran, en yakın 0,93 ve en yüksek oran)"
  foreach ($cb in ($tbl | Group-Object combo)) {
    $s = $cb.Group | Where-Object { $_.ratio_PROGRAM_ETABS -ne $null } | Sort-Object ratio_PROGRAM_ETABS
    if ($s.Count -eq 0) { continue }
    $pick = @($s[0], ($s | Sort-Object { [Math]::Abs($_.ratio_PROGRAM_ETABS - 0.93) } | Select-Object -First 1), $s[-1])
    W ""; W "**$($cb.Name)**"; W "| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |"; W "|---|---|---|---|---|---|---|---|---|---|"
    foreach ($x in $pick) {
      $rw = $seis | Where-Object { $_.combo -eq $x.combo -and $_.beam -eq $x.beam }
      $mT = Mpr $rw.AsTopE $rw.b $rw.dd $rw.fc (1.25 * $fy); $mB = Mpr $rw.AsBotE $rw.b $rw.dd $rw.fc (1.25 * $fy)
      W ("| {0} | {1:F1} | {2:F2} | {3:F2} | {4:F2} | {5:F2} | {6:F4} | {7:F4} | {8:F4} | {9:F3} |" -f $x.beam, (($mT + $mB) / 1e6), (($mT + $mB) / $rw.ln_mm / 1000), ($rw.vg_N / 1000), $x.ve_hand_kN, $x.ve_prog_kN, $x.AvS_ELLE, $x.AvS_PROGRAM, $x.AvS_ETABS, $x.ratio_ELLE_ETABS)
    }
  }
  # --- (D) min Av/s ---
  W ""; W "## D. Minimum Av/s: ETABS-DOĞRUDAN (VminE) ↔ ELLE ACI 318M-14 9.6.3.3: max(0,062√f'c·b/fyt ; 0,35·b/fyt), fyt = 420"
  W "| grup | fc | b | VminE | Av,min ELLE (0,062) | VminE/ELLE | ima edilen katsayı k = VminE·fyt/(b√fc) | 0,0625 ile |"; W "|---|---|---|---|---|---|---|---|"
  foreach ($g in ($seis | Group-Object group)) {
    $r = $g.Group[0]; $hand = [Math]::Max(0.062 * [Math]::Sqrt($r.fc) * $r.b / $fy, 0.35 * $r.b / $fy)
    $vm = ($g.Group | Measure-Object VminE -Maximum).Maximum
    W ("| {0} | {1} | {2} | {3:F5} | {4:F5} | {5:F4} | {6:F5} | {7:F5} |" -f $g.Name, $r.fc, $r.b, $vm, $hand, ($vm / $hand), ($vm * $fy / ($r.b * [Math]::Sqrt($r.fc))), (0.0625 * [Math]::Sqrt($r.fc) * $r.b / $fy))
  }
}
# --- (A) SCWB ---
$scw = $lines | Where-Object { $_.StartsWith("SCWBROW,") }
if ($scw.Count -gt 0) {
  W ""; W "## A. Güçlü kolon–zayıf kiriş: PROGRAM ΣMnc, ΣMnb (kN·m) ↔ ETABS oranı (ETABS-DOĞRUDAN yalnız ORAN; ΣMnc ve ΣMnb OAPI'de ayrı okunamıyor)"
  $bg = @{}
  foreach ($l in $lines) { if ($l -match '^BEAMGROUP (\S+) B=(\S+) H=(\S+) fc=(\S+) AsTop=(\S+) AsBot=(\S+)') { $bg[$Matches[1]] = @{ b = [double]$Matches[2]; h = [double]$Matches[3]; fc = [double]$Matches[4]; t = [double]$Matches[5]; bo = [double]$Matches[6] } } }
  $hand = @{}  # ELLE: Mn (phi=1, fy=420), d = h - 60
  foreach ($k in $bg.Keys) { $g = $bg[$k]; $d = $g.h - 60.0; $hand[$k] = @{ mt = (Mpr $g.t $g.b $d $g.fc $fy) / 1e6; mb = (Mpr $g.bo $g.b $d $g.fc $fy) / 1e6 } }
  W "ELLE kiriş Mn (kN·m, φ=1): " + (($hand.Keys | Sort-Object | ForEach-Object { "$_ üst {0:F2} alt {1:F2}" -f $hand[$_].mt, $hand[$_].mb }) -join "; ")
  $allowed = @(); foreach ($k in $hand.Keys) { $allowed += ($hand[$k].mt + $hand[$k].mb); $allowed += [Math]::Max($hand[$k].mt, $hand[$k].mb) }
  $vals = @(); $sc = @()
  foreach ($l in $scw) {
    $t = $l.Split(','); $h = @{}; for ($i = 2; $i -lt $t.Length - 1; $i += 2) { $h[$t[$i]] = $t[$i + 1] }
    $o = [pscustomobject]@{ joint = $t[1]; col = $h.colElem; bcMaj = [double]::Parse($h.ETABS_BC_major, $ci); bcMin = [double]::Parse($h.ETABS_BC_minor, $ci)
      xMc = if ($h.progX_SumMc_kNm -eq 'NA') { $null } else { [double]::Parse($h.progX_SumMc_kNm, $ci) }; xMb = if ($h.progX_SumMb_kNm -eq 'NA') { $null } else { [double]::Parse($h.progX_SumMb_kNm, $ci) }
      yMc = if ($h.progY_SumMc_kNm -eq 'NA') { $null } else { [double]::Parse($h.progY_SumMc_kNm, $ci) }; yMb = if ($h.progY_SumMb_kNm -eq 'NA') { $null } else { [double]::Parse($h.progY_SumMb_kNm, $ci) } }
    $sc += $o
  }
  $matched = 0; $tot = 0; $maxdev = 0.0
  foreach ($o in $sc) { foreach ($v in @($o.xMb, $o.yMb)) { if ($v -ne $null) { $tot++; $dm = ($allowed | ForEach-Object { [Math]::Abs($_ / $v - 1) } | Measure-Object -Minimum).Minimum; if ($dm -lt 0.001) { $matched++ }; $maxdev = [Math]::Max($maxdev, $dm) } } }
  W ""; W "ELLE ΣMnb denetimi: programın $tot ΣMnb değerinden $matched tanesi, ELLE grup Mn kombinasyonlarından (Mt+Mb ya da max(Mt,Mb)) %0,1 içinde eşleşti; en kötü en yakın-eşleşme sapması $([Math]::Round(100*$maxdev,3)) %. (ÇIKARIM: eşleşme ΣMnb tarafında fark olmadığını gösterir ancak ETABS'in kendi ΣMnb'si okunamadığı için ETABS tarafı DOĞRULANAMADI.)"
  W ""; W "| birleşim | ETABS BC maj | ETABS BC min | PROGRAM ΣMc x | ΣMb x | oran x | ΣMc y | ΣMb y | oran y | min(oran x,y) / min(ETABS) | ÇIKARIM: ETABS ΣMc = BC_min×ΣMb (kN·m) ↔ PROGRAM ΣMc |"; W "|---|---|---|---|---|---|---|---|---|---|---|"
  $diffs = @()
  foreach ($o in ($sc | Sort-Object { $_.bcMaj, $_.bcMin | Measure-Object -Minimum | ForEach-Object Minimum } | Select-Object -First 12)) {
    $rx = if ($o.xMb -gt 0) { $o.xMc / $o.xMb } else { $null }; $ry = if ($o.yMb -gt 0) { $o.yMc / $o.yMb } else { $null }
    $pm = @($rx, $ry | Where-Object { $_ -ne $null } | Measure-Object -Minimum).Minimum; $em = [Math]::Min($o.bcMaj, $o.bcMin)
    W ("| {0} | {1:F3} | {2:F3} | {3:F1} | {4:F1} | {5:F3} | {6:F1} | {7:F1} | {8:F3} | {9:F3} | — |" -f $o.joint, $o.bcMaj, $o.bcMin, $o.xMc, $o.xMb, $rx, $o.yMc, $o.yMb, $ry, ($pm / $em))
  }
  $ratios = @(); foreach ($o in $sc) { $rx = if ($o.xMb -gt 0) { $o.xMc / $o.xMb } else { $null }; $ry = if ($o.yMb -gt 0) { $o.yMc / $o.yMb } else { $null }; $pm = @($rx, $ry | Where-Object { $_ -ne $null } | Measure-Object -Minimum).Minimum; $em = [Math]::Min($o.bcMaj, $o.bcMin); if ($em -gt 0 -and $pm -gt 0) { $ratios += ($pm / $em - 1) * 100 } }
  W ""; W ("Tüm {0} birleşim: PROGRAM min-oran / ETABS min-oran − 1 (%): min {1:F2}, medyan {2:F2}, max {3:F2}." -f $ratios.Count, ($ratios | Measure-Object -Minimum).Minimum, ($ratios | Sort-Object)[[int][Math]::Floor($ratios.Count / 2)], ($ratios | Measure-Object -Maximum).Maximum)
}
[IO.File]::WriteAllText($Out, $sb.ToString(), (New-Object Text.UTF8Encoding($true)))
"wrote $Out"
