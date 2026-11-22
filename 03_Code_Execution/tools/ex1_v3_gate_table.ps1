# Ö1 V3 kapı tablosu: EtabsEx1_V3 günlüğünü (console_all.txt) EX1_V3_PLAN.md "Kapılar" tablosunun DONMUŞ eşikleriyle değerlendirir.
# Kullanım: powershell -File ex1_v3_gate_table.ps1 -Log <console_*.txt> [-Log2 <ek günlük>] -Out <gate_table.md> -Code O1-P [-Label "ETABS-DOĞRUDAN|ETABS-LİF-KATKISIZ"]
# Eşikler burada değiştirilmez (plan §3, ETABS koşusu görülmeden donduruldu). Durum: GEÇTİ / KALDI / ÖLÇÜLEMEDİ / BİLGİ.
param([Parameter(Mandatory)][string]$Log, [Parameter(Mandatory)][string]$Out, [string]$Code = "", [string]$Label = "")
$ci = [Globalization.CultureInfo]::InvariantCulture
$Lines = Get-Content -LiteralPath $Log -Encoding UTF8
function D([string]$s) { [double]::Parse($s, $ci) }
$rows = New-Object System.Collections.Generic.List[object]
function Add-Gate($id, $meas, $thr, $status, $note = "") { $rows.Add([pscustomobject]@{ Kapi = $id; Olcum = $meas; Esik = $thr; Durum = $status; Not = $note }) }
function St($ok) { if ($ok) { "GEÇTİ" } else { "KALDI" } }
function Mx($a) { ($a | Measure-Object -Maximum).Maximum }
function Mn($a) { ($a | Measure-Object -Minimum).Minimum }

# FE1 periods
$per = @(); foreach ($l in $Lines) { if ($l -match '^\s*(\d+)\s+(\d+\.\d+)\s+(\d+\.\d+)\s+(-?\d+\.\d+)\s*$') { $per += [math]::Abs((D $Matches[4])) } }
if ($per.Count -gt 0) { $m = Mx $per; Add-Gate "V3-FE1" ("max |dT| {0:F3} % ({1} mod)" -f $m, $per.Count) "<= 0,5 (uyarı 0,3)" (St ($m -le 0.5)) $(if ($m -gt 0.3 -and $m -le 0.5) { "UYARI" } else { "" }) } else { Add-Gate "V3-FE1" "-" "<= 0,5" "ÖLÇÜLEMEDİ" "mod tablosu yok" }
# FE2 base shear
$bs = @(); foreach ($l in $Lines) { if ($l -match 'base shear F[xy]:.*diff (-?\d+\.\d+) %') { $bs += [math]::Abs((D $Matches[1])) } }
if ($bs.Count -gt 0) { $m = Mx $bs; Add-Gate "V3-FE2" ("max |d| {0:F3} %" -f $m) "<= 0,5 (uyarı 0,3)" (St ($m -le 0.5)) } else { Add-Gate "V3-FE2" "-" "<= 0,5" "ÖLÇÜLEMEDİ" "" }
# FE3 corner displacements
$cd = @(); foreach ($l in $Lines) { if ($l -match 'corner joint U:.*diff (-?\d+\.\d+) %') { $cd += [math]::Abs((D $Matches[1])) } }
if ($cd.Count -gt 0) { $m = Mx $cd; Add-Gate "V3-FE3" ("max |d| {0:F3} % ({1} değer)" -f $m, $cd.Count) "<= 0,5 (uyarı 0,3)" (St ($m -le 0.5)) } else { Add-Gate "V3-FE3" "-" "<= 0,5" "ÖLÇÜLEMEDİ" "" }
# FE4 static (M3 % of the largest) and RS
$st = @(); $rs = @()
foreach ($l in $Lines) {
  if ($l -match '^(gross|cracked) [GQS]:.*kNm \((\d+\.\d+) %') { $st += (D $Matches[2]) }
  if ($l -match '^E[XY] ALL \d+ members.*dM3\| .* = (\d+\.\d+) % of.*dV2\| .* = (\d+\.\d+) % of') { $rs += (D $Matches[1]); $rs += (D $Matches[2]) }
}
if ($st.Count -gt 0) { $m = Mx $st; Add-Gate "V3-FE4 statik" ("max dM3 {0:F3} % (en büyük M3'ün yüzdesi)" -f $m) "<= 0,1" (St ($m -le 0.1)) "yalnız M3 yüzdesi günlükte; P/V mutlak fark kN" } else { Add-Gate "V3-FE4 statik" "-" "<= 0,1" "ÖLÇÜLEMEDİ" "" }
if ($rs.Count -gt 0) { $m = Mx $rs; Add-Gate "V3-FE4 RS" ("max dM3/dV2 {0:F3} %" -f $m) "<= 0,5 (uyarı 0,3)" (St ($m -le 0.5)) } else { Add-Gate "V3-FE4 RS" "-" "<= 0,5" "ÖLÇÜLEMEDİ" "" }
# G
$g = @(); foreach ($l in $Lines) { if ($l -match '^GATE,V3-G,([^,]*),ETABS ([\d.\-]+),program ([\d.\-]+),(-?[\d.]+) %') { $g += [pscustomobject]@{ n = $Matches[1]; d = [math]::Abs((D $Matches[4])) } }; if ($l -match '^GATE,V3-G,[^,]*,OLCULEMEDI') { $g += [pscustomobject]@{ n = "ölçülemedi"; d = [double]::NaN } } }
if ($g.Count -gt 0) {
  $okv = $g | Where-Object { (-not [double]::IsNaN($_.d)) -and ($_.n -like "SumFz*") }; $nan = $g | Where-Object { [double]::IsNaN($_.d) }; $inf = $g | Where-Object { $_.n -like "seismic weight*" }
  if ($okv) { $m = Mx ($okv | ForEach-Object { $_.d }); Add-Gate "V3-G" ("max |d| {0:F5} % ({1})" -f $m, (($okv | ForEach-Object { $_.n }) -join "; ")) "<= 0,1" (St ($m -le 0.1)) $(if ($inf) { ("BİLGİ: kütle tablosu x g ↔ FemCore TotalMass farkı {0:F3} % (FemCore mesnet düğümü kütlesini dışlar; kapı ΣFz ile)" -f $inf.d) } else { "" }) } else { Add-Gate "V3-G" "-" "<= 0,1" "ÖLÇÜLEMEDİ" "" }
} else { Add-Gate "V3-G" "-" "<= 0,1" "ÖLÇÜLEMEDİ" "GATE satırı yok" }
# ORD
$jc = ($Lines | Select-String -SimpleMatch "Joint check not done").Count
$na = ($Lines | Where-Object { $_ -match '(^|[|\s])N/A([|\s]|$)' }).Count
$err = ($Lines | Where-Object { $_ -match '^ETABS ERROR' -and $_ -notmatch 'SetDiaphragm' }).Count
$dia = ($Lines | Where-Object { $_ -match '^ETABS ERROR ret=1 in SetDiaphragm' }).Count
$prov = ($Lines | Where-Object { $_ -match 'provided to ETABS' }).Count
Add-Gate "V3-ORD" ("Joint check not done {0}; N/A {1}; ETABS ERROR (SetDiaphragm dışı) {2}; 'provided to ETABS' satırı {3}" -f $jc, $na, $err, $prov) "0; 0; 0; > 0" (St (($jc -eq 0) -and ($na -eq 0) -and ($err -eq 0) -and ($prov -gt 0))) ("SetDiaphragm ret=1 x{0}: D1 yeni modelde zaten var (diag_diaph.txt), zararsız" -f $dia)

# columns: rows "Cijk  Cijk   ETABS d [combo] ... PRODUCTION(e_min+delta_ns) p", per combo block header "=== design combo X"
$combo = ""; $colRows = @()
foreach ($l in $Lines) {
  if ($l -match '^=== design combo (\S+)') { $combo = $Matches[1] }
  elseif ($l -match '^(C\d{3})\s+C\d{3}\s+ETABS (\d+\.\d+) \[[^\]]*\].*PRODUCTION\(e_min\+delta_ns\) (\d+\.\d+)') { $colRows += [pscustomobject]@{ combo = $combo; col = $Matches[1]; e = (D $Matches[2]); p = (D $Matches[3]) } }
}
if ($colRows.Count -gt 0) {
  $viol = @($colRows | Where-Object { $_.e -gt 1.0 -and $_.p -le 1.0 }).Count
  Add-Gate "V3-CD1" ("ETABS D/C > 1 ve program ≤ 1: {0} satır ({1} kolon×birleşim); ETABS D/C>1 toplam {2}" -f $viol, $colRows.Count, @($colRows | Where-Object { $_.e -gt 1.0 }).Count) "= 0" (St ($viol -eq 0)) "O/S durumu (sınır aşımı) bu günlükte ayrı satır değil: ETABS PMM oranı okunur"
  $rr = @($colRows | Where-Object { $_.e -gt 0.02 } | ForEach-Object { $_.p / $_.e })
  Add-Gate "V3-CD2" ("program/ETABS min {0:F3} max {1:F3} medyan {2:F3} (ETABS D/C>0,02 satır {3})" -f (Mn $rr), (Mx $rr), (($rr | Sort-Object)[[int]($rr.Count / 2)]), $rr.Count) ">= 0,95 (üst sınır bilgi)" (St ((Mn $rr) -ge 0.95))
  $bycombo = $colRows | Group-Object combo
  $worst = 0; $txt = @()
  foreach ($gc in $bycombo) { $me = Mx ($gc.Group | ForEach-Object { $_.e }); $mp = Mx ($gc.Group | ForEach-Object { $_.p }); $u = ($me - $mp) / $me * 100; $txt += ("{0}: ETABS {1:F3} prog {2:F3} ({3:+0.0;-0.0} %)" -f $gc.Name, $me, $mp, $u); if ($u -gt $worst) { $worst = $u } }
  Add-Gate "V3-CD3" (($txt -join " | ")) "güvensiz yön <= 5 %" (St ($worst -le 5.0)) "pozitif % = ETABS kritik D/C programdan büyük"
  # REP: independent (type x combo) rows in D/C band
  $type = { param($c) $i = [int]$c[1].ToString(); $j = [int]$c[2].ToString(); $k = [int]$c[3].ToString(); $pos = $(if ((($i -eq 0) -or ($i -eq 3)) -and (($j -eq 0) -or ($j -eq 2))) { "Corner" } elseif (($i -eq 0) -or ($i -eq 3) -or ($j -eq 0) -or ($j -eq 2)) { "Edge" } else { "Inter" }); "$pos" + $(if ($k -le 2) { "_S12" } else { "_S34" }) }
  $keyed = $colRows | ForEach-Object { [pscustomobject]@{ t = (& $type $_.col); combo = $_.combo; e = $_.e } }
  $ind = $keyed | Group-Object { $_.t + "|" + $_.combo } | ForEach-Object { Mx ($_.Group | ForEach-Object { $_.e }) }
  $b1 = @($ind | Where-Object { $_ -ge 0.8 -and $_ -le 1.0 }).Count; $b2 = @($ind | Where-Object { $_ -ge 0.8 -and $_ -le 1.2 }).Count
  Add-Gate "V3-REP D/C bandı" ("bağımsız (kolon tipi × birleşim) satır: {0}; ETABS maks D/C 0,8–1,0: {1}; 0,8–1,2: {2}; ETABS maks D/C: {3:F3}" -f @($ind).Count, $b1, $b2, (Mx $ind)) "rapor" "BİLGİ" "tip eşlemesi kolon adından (konum/kat) türetilir"
} else { Add-Gate "V3-CD1/2/3" "-" "" "ÖLÇÜLEMEDİ" "kolon satırı yok" }
# B1 (required As ratio) from SUMMARY beams lines
$b1l = @(); foreach ($l in $Lines) { if ($l -match '^SUMMARY (\S+): beams \d+; program/ETABS required top As min (\d+\.\d+) max (\d+\.\d+) .*bottom min (\d+\.\d+) max (\d+\.\d+).*Av/s program/ETABS min (\d+\.\d+) max (\d+\.\d+)') { $b1l += [pscustomobject]@{ c = $Matches[1]; tmin = (D $Matches[2]); tmax = (D $Matches[3]); bmin = (D $Matches[4]); bmax = (D $Matches[5]); vmin = (D $Matches[6]); vmax = (D $Matches[7]) } } }
if ($b1l.Count -gt 0) {
  $lo = Mn ($b1l | ForEach-Object { [math]::Min($_.tmin, $_.bmin) }); $hi = Mx ($b1l | ForEach-Object { [math]::Max($_.tmax, $_.bmax) })
  Add-Gate "V3-B1" ("program/ETABS gerekli As min {0:F3} max {1:F3} ({2} birleşim)" -f $lo, $hi, $b1l.Count) "0,98–1,10" (St (($lo -ge 0.98) -and ($hi -le 1.10)))
  $u1 = $b1l | Where-Object { $_.c -eq "U1" } | Select-Object -First 1
  if ($u1) { Add-Gate "V3-B2 (i)" ("gravite U1 Av/s program/ETABS min {0:F3} max {1:F3}" -f $u1.vmin, $u1.vmax) "0,98–1,02" (St (($u1.vmin -ge 0.98) -and ($u1.vmax -le 1.02))) }
  $sz = @($b1l | Where-Object { $_.c -ne "U1" }); if ($sz.Count -gt 0) { $m = Mn ($sz | ForEach-Object { $_.vmin }); Add-Gate "V3-B3" ("deprem birleşimleri Av/s (kapasite kesmesi) program/ETABS min {0:F3}; max {1:F3}" -f $m, (Mx ($sz | ForEach-Object { $_.vmax }))) ">= 0,95" (St ($m -ge 0.95)) "Av/s oranı: programın kapasite-kesmesi formülü (ETABS donatı zarfından) ↔ ETABS gereksinimi" }
}
foreach ($id in "V3-B1b", "V3-B2b", "V3-N") {
  $x = @(); foreach ($l in $Lines) { if ($l -match ("^GATE," + $id + ",(\S+) .*?,max (\d+\.\d+) \(([^)]*)\),median (\d+\.\d+) p95 (\d+\.\d+),n=(\d+)(?:,atMin=(\d+))?")) { $x += [pscustomobject]@{ c = $Matches[1]; mx = (D $Matches[2]); w = $Matches[3]; med = (D $Matches[4]); p95 = (D $Matches[5]); n = $Matches[6]; atMin = $(if ($Matches[7]) { [int]$Matches[7] } else { 0 }) } } }
  $excl = @(); if ($id -eq "V3-B2b") { $excl = @($x | Where-Object { $_.atMin -ge ([int]$_.n / 2) }); $x = @($x | Where-Object { $_.atMin -lt ([int]$_.n / 2) }) }
  if ($x.Count -gt 0) {
    $m = Mx ($x | ForEach-Object { $_.mx }); $w = ($x | Sort-Object mx -Descending | Select-Object -First 1)
    $thr = $(if ($id -eq "V3-N") { "<= 0,02 (ihmal edilebilir; aşılırsa BULGU)" } else { "<= 1" })
    $lim = $(if ($id -eq "V3-N") { 0.02 } else { 1.0 })
    $lab = $(if ($Label) { $Label } else { "" })
    Add-Gate $id ("max {0:F4} ({1}, {2}); medyan {3:F4}; %95 {4:F4}; n={5} kiriş/birleşim" -f $m, $w.c, $w.w, $w.med, $w.p95, $w.n) $thr (St ($m -le $lim)) ($lab + $(if ($excl.Count -gt 0) { " ETABS yalnız Av,min verdi (ölçülemedi, hariç): " + (($excl | ForEach-Object { $_.c + " atMin=" + $_.atMin + "/" + $_.n }) -join "; ") } else { "" }))
  } else { Add-Gate $id "-" "" "ÖLÇÜLEMEDİ" $(if ($excl.Count -gt 0) { "tüm birleşimlerde ETABS yalnız Av,min" } else { "GATE satırı yok" }) }
}
# CV (column capacity shear): production / ETABS
$cv = @(); foreach ($l in $Lines) { if ($l -match '^COLVE \S+ design shear ETABS .* ratio (\d+\.\d+)') { $cv += (D $Matches[1]) } }
if ($cv.Count -gt 0) { Add-Gate "V3-CV" ("program/ETABS kolon kesmesi min {0:F3} medyan {1:F3} max {2:F3} (n={3})" -f (Mn $cv), (($cv | Sort-Object)[[int]($cv.Count / 2)]), (Mx $cv), $cv.Count) ">= 1,000" (St ((Mn $cv) -ge 1.0)) $(if ($Label -match "LİF") { "lifli: ETABS lif katkısız; doğrulama değil" } else { "" }) } else { Add-Gate "V3-CV" "-" ">= 1,000" "ÖLÇÜLEMEDİ" "" }
# JT / SCWB
$jt = @(); $sc = @()
foreach ($l in $Lines) { if ($l -match '^JOINT \S+ joint shear ratio ETABS (\d+\.\d+) program (\d+\.\d+) \| sum Mnc/sum Mnb ETABS (\d+\.\d+) / (\d+\.\d+) program x (\d+\.\d+) y (\d+\.\d+)') {
  $jt += (D $Matches[2]) / (D $Matches[1]) - 1; $sc += (D $Matches[5]) / (D $Matches[3]) - 1; $sc += (D $Matches[6]) / (D $Matches[4]) - 1 } }
if ($jt.Count -gt 0) {
  $m = Mx ($jt | ForEach-Object { [math]::Abs($_) }); Add-Gate "V3-JT" ("program/ETABS - 1: min {0:P2} max {1:P2} (n={2} birleşim)" -f (Mn $jt), (Mx $jt), $jt.Count) "±%5" (St ($m -le 0.05))
  $m2 = Mx $sc; Add-Gate "V3-SCWB" ("program/ETABS - 1 (güvensiz yön = +): max {0:P2} min {1:P2}" -f $m2, (Mn $sc)) "<= +%2 (güvensiz yön)" (St ($m2 -le 0.02)) "x/y eşlemesi: ETABS ilk = program x varsayımı (günlük biçimi); marj için JOINTSUM"
}
# DR / Q
$dr = @($Lines | Where-Object { $_ -match '^GATE,V3-DR,max drift ratio,ETABS (\d+\.\d+),program (\d+\.\d+),(-?[\d.]+) %' })
if ($dr.Count -gt 0) { $null = $dr[0] -match 'ETABS (\d+\.\d+),program (\d+\.\d+),(-?[\d.]+) %'; $e = D $Matches[1]; $p = D $Matches[2]; $d = D $Matches[3]
  Add-Gate "V3-DR" ("ETABS {0:F6} program {1:F6} fark {2:F3} %" -f $e, $p, $d) "|fark| <= 0,5 % ve ikisi <= 0,008" (St (([math]::Abs($d) -le 0.5) -and ($e -le 0.008) -and ($p -le 0.008))) "UYGULAMA-BAĞIMSIZ" } else { Add-Gate "V3-DR" "-" "" "ÖLÇÜLEMEDİ" "" }
$q = @($Lines | Where-Object { $_ -match '^GATE,V3-Q,max Q,' })
if ($q.Count -gt 0) { $null = $q[0] -match 'ETABS (\d+\.\d+),program (\d+\.\d+),(-?[\d.]+) %'; $e = D $Matches[1]; $p = D $Matches[2]; $d = D $Matches[3]
  Add-Gate "V3-Q" ("ETABS-işlenmiş {0:F5} program {1:F5} fark {2:F3} %" -f $e, $p, $d) "|fark| <= 1 % (Q <= 0,05)" (St (([math]::Abs($d) -le 1.0) -and ($e -le 0.05))) "UYGULAMA-BAĞIMSIZ" } else { Add-Gate "V3-Q" "-" "" "ÖLÇÜLEMEDİ" ($Lines | Where-Object { $_ -match 'GATE,V3-Q' } | Select-Object -First 1) }

$sb = New-Object System.Text.StringBuilder
[void]$sb.AppendLine("# Ö1 V3 kapı tablosu — $Code ($Label)")
[void]$sb.AppendLine("Kaynak günlük: ``$Log`` · eşikler EX1_V3_PLAN.md §3 (donmuş) · üretim: tools/ex1_v3_gate_table.ps1")
[void]$sb.AppendLine("")
[void]$sb.AppendLine("| Kapı | Ölçüm | Eşik | Durum | Not |")
[void]$sb.AppendLine("|---|---|---|---|---|")
foreach ($r in $rows) { [void]$sb.AppendLine(("| {0} | {1} | {2} | **{3}** | {4} |" -f $r.Kapi, $r.Olcum, $r.Esik, $r.Durum, $r.Not)) }
[IO.File]::WriteAllText($Out, $sb.ToString(), (New-Object Text.UTF8Encoding($true)))
$rows | ForEach-Object { "{0,-16} {1,-10} {2}" -f $_.Kapi, $_.Durum, $_.Olcum }
