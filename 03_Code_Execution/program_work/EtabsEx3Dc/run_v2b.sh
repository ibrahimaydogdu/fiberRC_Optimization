#!/bin/bash
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v2b_dc
P=../../../04_Results/ex3/v2a/posthoc
mkdir -p $R
while ! grep -q ALL_DONE $P/progress.txt 2>/dev/null; do sleep 10; done
EXE=./bin/Release_v2b_dc/EtabsEx3Dc.exe
mkdir -p $P/fe4iso_mid; $EXE --mode fe4iso --design mid --out $P/fe4iso_mid > $P/fe4iso_mid/stdout.txt 2>&1; echo "fe4iso mid $(date -u +%FT%TZ)" >> $R/progress.txt
for d in mid big min ort; do mkdir -p $R/$d; $EXE --mode dc --design $d --tag $d --sdc 1 --out $R/$d > $R/$d/stdout.txt 2>&1; echo "dc $d $(date -u +%FT%TZ)" >> $R/progress.txt; done
mkdir -p $R/mid_sdcD; $EXE --mode dc --design mid --tag mid_sdcD --sdc 4 --framing default --out $R/mid_sdcD > $R/mid_sdcD/stdout.txt 2>&1; echo "dc mid_sdcD $(date -u +%FT%TZ)" >> $R/progress.txt
for d in mid big min ort; do mkdir -p $R/ds_$d; $EXE --mode ds --design $d --out $R/ds_$d > $R/ds_$d/stdout.txt 2>&1; echo "ds $d $(date -u +%FT%TZ)" >> $R/progress.txt; done
echo ALL_DONE >> $R/progress.txt
