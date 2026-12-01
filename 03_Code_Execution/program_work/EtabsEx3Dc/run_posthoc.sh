#!/bin/bash
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v2a/posthoc
mkdir -p $R
for d in mid ort; do mkdir -p $R/geo_$d; ./bin/Release_v2b/EtabsEx3Dc.exe --mode geo --design $d --out $R/geo_$d > $R/geo_$d/stdout.txt 2>&1; echo "geo $d $(date -u +%FT%TZ)" >> $R/progress.txt; done
for d in mid big min ort; do mkdir -p $R/fe4diag_$d; ./bin/Release_v2b/EtabsEx3Dc.exe --mode fe4diag --design $d --out $R/fe4diag_$d > $R/fe4diag_$d/stdout.txt 2>&1; echo "fe4diag $d $(date -u +%FT%TZ)" >> $R/progress.txt; done
echo ALL_DONE >> $R/progress.txt
