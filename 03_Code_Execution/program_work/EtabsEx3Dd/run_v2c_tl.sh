#!/bin/bash
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v2c_diag
while ! grep -q ALL_DONE $R/progress_j.txt 2>/dev/null; do sleep 10; done
mkdir -p $R/bdiag_mid_tl; ./bin/EtabsEx3Dd/EtabsEx3Dd.exe --mode bdiag --design mid --combos G03,G06,G10 --patllf 0 --out $R/bdiag_mid_tl --work C:/etabs_v3_work/v2c_tl > $R/bdiag_mid_tl/stdout.txt 2>&1
echo TL_DONE >> $R/progress_j.txt
