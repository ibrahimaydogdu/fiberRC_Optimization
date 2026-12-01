#!/bin/bash
cd "$(dirname "$0")"
P=../../../04_Results/ex3/v2a/posthoc/jfix
R=../../../04_Results/ex3/v2b_dc
mkdir -p $P
while ! grep -q ALL_DONE $R/progress.txt 2>/dev/null; do sleep 10; done
for d in mid min; do mkdir -p $P/fe4diag_$d; ./bin/Release_v2b_j/EtabsEx3Dc.exe --mode fe4diag --design $d --jfix 1 --out $P/fe4diag_$d > $P/fe4diag_$d/stdout.txt 2>&1; echo "jfix $d $(date -u +%FT%TZ)" >> $P/progress.txt; done
echo ALL_DONE >> $P/progress.txt
