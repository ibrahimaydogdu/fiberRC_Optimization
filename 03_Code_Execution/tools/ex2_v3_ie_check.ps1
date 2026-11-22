# V3 sehim bacagi: Ie/Icr/Mcr bagimsiz yeniden hesap (ETABS SW+G istasyon momentlerinden). Etiket: UYGULAMA-BAGIMSIZ (ETABS kuvvet, ayri Ie kodu; ayni ACI 24.2.3.5 denklemi)
# kullanim: powershell -File ex2_v3_ie_check.ps1 <proje_koku>
param([string]$Root='.')
$ci=[Globalization.CultureInfo]::InvariantCulture
$dir="$Root\04_Results\ex2\v3_etabs"
function Icr($b,$d,$As,$n){ $qa=$b/2;$qb=$n*$As;$qc=-$n*$As*$d; $x=(-$qb+[math]::Sqrt($qb*$qb-4*$qa*$qc))/(2*$qa); return $b*[math]::Pow($x,3)/3+$n*$As*[math]::Pow($d-$x,2)}
function Ie($b,$h,$d,$As,$fc,$Ma){ $ig=$b*[math]::Pow($h,3)/12; $mcr=0.62*[math]::Sqrt($fc)*$ig/($h/2); if($Ma -le $mcr){return $ig}; $n=200000/(4700*[math]::Sqrt($fc)); $r3=[math]::Pow($mcr/$Ma,3); return [math]::Min($ig,$r3*$ig+(1-$r3)*(Icr $b $d $As $n)) }
# kiris elemanlari -> grup: raw_patterns_p3/<X>_beam_groups.csv veya geometry
$out=@()
$spec=@{
 'P' =@{B_S1=@(250,550,490,1325.3,751.1);B_S2=@(250,600,540,1156.6,736.3);B_S3=@(250,600,540,1135.1,752.8);fc=30};
 'F0'=@{B_S1=@(250,550,490,1276.6,742.8);B_S2=@(250,500,440,1370.9,847.0);B_S3=@(250,550,490,1232.1,798.8);fc=30};
 'F0Z'=@{B_S1=@(250,550,490,1329.0,755.2);B_S2=@(250,500,440,1471.2,872.8);B_S3=@(250,550,490,1283.9,815.7);fc=30}}
$grp=@{E5='B_S1';E6='B_S1';E7='B_S1';E12='B_S2';E13='B_S2';E14='B_S2';E19='B_S3';E20='B_S3';E21='B_S3'}
foreach($c in 'P','F0','F0Z'){
 $rows=Import-Csv "$dir\raw_patterns_p3\${c}_station_forces.csv" | ?{$_.type -eq 'beam' -and ($_.case -eq 'SW' -or $_.case -eq 'G')}
 foreach($g in 'B_S1','B_S2','B_S3'){
  $els=$grp.Keys|?{$grp[$_] -eq $g}
  $sum=@{}
  foreach($r in ($rows|?{$els -contains $_.element})){ $k=$r.element+'|'+$r.x_m; if(-not $sum.ContainsKey($k)){$sum[$k]=0.0}; $sum[$k]+=[double]::Parse($r.M3_ETABS_kNm,$ci) }
  $neg=0.0;$pos=0.0; foreach($v in $sum.Values){ $neg=[math]::Max($neg,-$v); $pos=[math]::Max($pos,$v) }
  $s=$spec[$c][$g]; $b=$s[0];$h=$s[1];$d=$s[2];$ig=$b*[math]::Pow($h,3)/12
  $rt=0.5*((Ie $b $h $d $s[3] 30 ($neg*1e6))+(Ie $b $h $d $s[4] 30 ($pos*1e6)))/$ig
  $out+=[pscustomobject]@{design=$c;group=$g;Mneg_kNm=[math]::Round($neg,3);Mpos_kNm=[math]::Round($pos,3);Mcr_kNm=[math]::Round(0.62*[math]::Sqrt(30)*$ig/($h/2)/1e6,2);IeOverIg_D_indep=[math]::Round($rt,6)}
 }}
$out | Export-Csv "$dir\deflection\Ie_independent_D.csv" -NoTypeInformation -Encoding utf8
$out | ft -AutoSize | Out-String -Width 200
