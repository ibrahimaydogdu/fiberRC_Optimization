#!/bin/bash
# R10: stratified random selection of T = 0 designs from the whole pool (selection/all_runs.csv, 1 050 run files).
# Strata: method (ATO, BTO, YAKO) x fibre scenario flag (0 = plain, 1 = fibre scenario; fibre designs may have fibreKg = 0). 2 designs per stratum = 12.
# Rules: T = 0 only; distinct x vectors; excludes the x vectors already run in Kademe 1/2/pilot/ACT1 (O1-*/x.csv); seed 20261122 (awk srand), candidates ordered by file name before shuffling.
# Run from the project root: bash 04_Results/ex1_v3/R10/select_R10.sh
cd "$(dirname "$0")/../../.."
R=04_Results/ex1_v3
for f in $R/O1-*/x.csv; do tr -d '\r\n' < $f | tr ',' ' ' ; echo; done | sort -u > $R/R10/excluded_x.txt
awk -F, -v seed=20261122 '
 NR==FNR { ex[$0]=1; next }
 FNR==1 { next }
 { x=$13; if ($11+0 != 0) next; if (x in ex) next; if (x in seen) next; seen[x]=1;
   key=$3 "," $7; n[key]++; row[key, n[key]]=$0 }
 END { srand(seed);
   nk=0; for (k in n) keys[++nk]=k;
   # deterministic key order
   for (i=1;i<=nk;i++) for (j=i+1;j<=nk;j++) if (keys[j] < keys[i]) { t=keys[i]; keys[i]=keys[j]; keys[j]=t }
   for (i=1;i<=nk;i++) { k=keys[i]; m=n[k];
     # Fisher-Yates over rows in file order (all_runs.csv is ordered by file name)
     for (a=1;a<=m;a++) idx[a]=a;
     for (a=m;a>1;a--) { b=int(rand()*a)+1; t=idx[a]; idx[a]=idx[b]; idx[b]=t }
     for (c=1;c<=2 && c<=m;c++) print k "," m "," row[k, idx[c]] } }' $R/R10/excluded_x.txt $R/selection/all_runs.csv > $R/R10/selected_raw.csv
echo "stratum(method,fibreFlag),poolSize,file,dll8,method,runno,seed,FEs,fibre_flag,fibreprice,onedim_dir,cost,T,fibreKg,x" > $R/R10/selected.csv
cat $R/R10/selected_raw.csv >> $R/R10/selected.csv
cut -d, -f1-4 $R/R10/selected_raw.csv
