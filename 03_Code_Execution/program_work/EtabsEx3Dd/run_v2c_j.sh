#!/bin/bash
# V2c J duzeltmesi turu: yeni Ex3Model.dll (J = EtabsJRatio x Saint-Venant; SHA fea9969f...). Kapi kimlikleri "-J" ekli (V2a-FE4-J, V2b-COMBO-FE4-J ...). Esikler ayni.
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v2c_diag
while ! grep -q ALL_DONE $R/progress.txt 2>/dev/null; do sleep 10; done
mkdir -p $R/jprobe; ./bin/EtabsEx3DdJ/EtabsEx3DdJ.exe --mode jprobe --design mid --out $R/jprobe --work C:/etabs_v3_work/v2c_jprobe > $R/jprobe/stdout.txt 2>&1; echo "jprobe $(date -u +%FT%TZ)" >> $R/progress_j.txt
for d in mid big min ort; do mkdir -p $R/j_v2a/$d; ../EtabsEx3J/bin/Release/EtabsEx3J.exe --design=$d --out=$R/j_v2a/$d --work=C:/etabs_v3_work/v2c_jv2a_$d > $R/j_v2a/$d/stdout.txt 2>&1; echo "j_v2a $d $(date -u +%FT%TZ)" >> $R/progress_j.txt; done
for d in mid big min ort; do mkdir -p $R/j_v2b/$d; ./bin/EtabsEx3DdJ/EtabsEx3DdJ.exe --mode dc --design $d --tag $d --sdc 1 --out $R/j_v2b/$d --work C:/etabs_v3_work/v2c_jv2b_$d > $R/j_v2b/$d/stdout.txt 2>&1; echo "j_v2b $d $(date -u +%FT%TZ)" >> $R/progress_j.txt; done
echo ALL_DONE >> $R/progress_j.txt
