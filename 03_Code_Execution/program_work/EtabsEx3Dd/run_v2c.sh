#!/bin/bash
# V2c: PatLLF=0 dc turu (mid, big, ort, min) ve SDC x cerceve tipi 2x2 (mid). Eski Ex3Model.dll (0379101b...) ile; EtabsEx3Dd.exe bin/Release_old.
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v2c_diag
EXE=./bin/EtabsEx3Dd/EtabsEx3Dd.exe
for d in mid big ort min; do mkdir -p $R/dc_pat0_$d; $EXE --mode dc --design $d --tag $d --sdc 1 --patllf 0 --out $R/dc_pat0_$d --work C:/etabs_v3_work/v2c_pat0_$d > $R/dc_pat0_$d/stdout.txt 2>&1; echo "dc_pat0 $d $(date -u +%FT%TZ)" >> $R/progress.txt; done
mkdir -p $R/mid_sdcD_assign; $EXE --mode dc --design mid --tag mid_sdcD_assign --sdc 4 --framing assign --out $R/mid_sdcD_assign --work C:/etabs_v3_work/v2c_sdcDa > $R/mid_sdcD_assign/stdout.txt 2>&1; echo "dc mid_sdcD_assign $(date -u +%FT%TZ)" >> $R/progress.txt
mkdir -p $R/mid_sdcA_default; $EXE --mode dc --design mid --tag mid_sdcA_default --sdc 1 --framing default --out $R/mid_sdcA_default --work C:/etabs_v3_work/v2c_sdcAd > $R/mid_sdcA_default/stdout.txt 2>&1; echo "dc mid_sdcA_default $(date -u +%FT%TZ)" >> $R/progress.txt
echo ALL_DONE >> $R/progress.txt
