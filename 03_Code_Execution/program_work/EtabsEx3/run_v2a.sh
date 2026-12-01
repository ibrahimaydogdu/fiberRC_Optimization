#!/bin/bash
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v2a
for d in mid big min ort; do mkdir -p $R/$d; ./bin/Release_v2a/EtabsEx3.exe --design=$d --out=$R/$d > $R/$d/stdout.txt 2>&1; echo "$d $(date -u +%FT%TZ)" >> $R/progress.txt; done
echo ALL_DONE >> $R/progress.txt
