#!/bin/bash
# Ö1 V3 aday seçimi (2026-11-21, Claude Code fork). Girdi: 04_Results/phase2, phase3 koşu CSV'leri (salt-okunur). Çıktı: selection/all_runs.csv, selection/summary.txt
# Her CSV: satır1 "# FemRcModel.dll sha256=<h> built=<t>"; satır2 "method,M,run,N,seed,S,FEs,F,fibre,B,fRscale,R,fibreprice,P,derivedRho,D"; satır3 "Fpen,..,cost,..,T,..,fibreKg,.."; "x,..."
# Kullanım: bash select_candidates.sh   (proje kökünden)
OUT=04_Results/ex1_v3/selection
echo "file,dll8,method,runno,seed,FEs,fibre_flag,fibreprice,onedim_dir,cost,T,fibreKg,x" > $OUT/all_runs.csv
find 04_Results/phase2 04_Results/phase3 -name '*.csv' -path '*run*' | sort | while read -r f; do
  awk -F, -v F="$f" '
    NR==1 { n=split($0,a,"sha256="); d=substr(a[2],1,8) }
    NR==2 { for(i=1;i<=NF;i++){ if($i=="method")m=$(i+1); if($i=="run")r=$(i+1); if($i=="seed")s=$(i+1); if($i=="FEs")fe=$(i+1); if($i=="fibre")fl=$(i+1); if($i=="fibreprice")fp=$(i+1) } }
    $1=="Fpen" { for(i=1;i<=NF;i++){ if($i=="cost")c=$(i+1); if($i=="T")t=$(i+1); if($i=="fibreKg")fk=$(i+1) } }
    $1=="x" { x=$0; sub(/^x,/,"",x); gsub(","," ",x) }
    END { if (m!="") printf "%s,%s,%s,%s,%s,%s,%s,%s,-,%s,%s,%s,%s\n", F,d,m,r,s,fe,fl,fp,c,t,fk,x }
  ' "$f"
done >> $OUT/all_runs.csv
{
echo "toplam CSV satiri: $(($(wc -l < $OUT/all_runs.csv)-1))"
echo "T=0 olanlar: $(awk -F, 'NR>1 && $11==0' $OUT/all_runs.csv | wc -l)"
echo "T!=0 olanlar: $(awk -F, 'NR>1 && $11!=0' $OUT/all_runs.csv | wc -l)"
echo "DLL dagilimi:"; awk -F, 'NR>1{c[$2]++} END{for(k in c)print "  "k, c[k]}' $OUT/all_runs.csv
echo "--- en ucuz T=0, lifsiz (fibre=0), fibreprice=90 veya lifsiz: ilk 5 ---"
awk -F, 'NR>1 && $11==0 && $7==0' $OUT/all_runs.csv | sort -t, -k10 -g | head -5 | cut -d, -f1,2,3,4,10,12
echo "--- en ucuz T=0, fibre=1, fibreprice=90, fibreKg>0: ilk 8 ---"
awk -F, 'NR>1 && $11==0 && $7==1 && $8==90 && $12>0' $OUT/all_runs.csv | sort -t, -k10 -g | head -8 | cut -d, -f1,2,3,4,10,12
echo "--- en ucuz T=0, fibre=1, fibreprice=90, fibreKg=0: ilk 3 ---"
awk -F, 'NR>1 && $11==0 && $7==1 && $8==90 && $12==0' $OUT/all_runs.csv | sort -t, -k10 -g | head -3 | cut -d, -f1,2,3,4,10,12
echo "--- fibreprice=0 en ucuz 3 ---"
awk -F, 'NR>1 && $11==0 && $8==0' $OUT/all_runs.csv | sort -t, -k10 -g | head -3 | cut -d, -f1,2,3,4,10,12
} > $OUT/summary.txt
cat $OUT/summary.txt
