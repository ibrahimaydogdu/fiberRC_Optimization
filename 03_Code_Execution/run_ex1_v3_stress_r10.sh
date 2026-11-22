#!/bin/bash
# Ö1 V3 kolon zorlama testi (SC1..SC7, derive=0: kolon rho/sinif vektorden) ve R10 (R01..R12, derive=1) - arac EtabsEx1_V3c (V3b + yalniz --derive bayragi).
# ETABS tek ornek; art arda. Yeniden baslatma guvenli: A/DONE olan atlanir. Her kosudan sonra kapi tablosu (donmus esikler; tools/ex1_v3_gate_table.ps1).
cd "$(dirname "$0")/program_work/EtabsEx1_V3c" || exit 1
R=../../../04_Results/ex1_v3; T=../../tools
runone() { # dir derive fibre label
  local d=$1 der=$2 fib=$3 lab=$4 code; code=$(basename $d)
  [ -f $d/A/DONE ] && return
  mkdir -p $d/A
  ./bin/Release_v3c/EtabsEx1V3c.exe --xfile=$d/x.csv --mode=all --derive=$der --fibre=$fib --work=C:/etabs_v3_work/ex1_${code}_A --out=$d/A > $d/A/stdout.txt 2>&1 && date -u +%FT%TZ > $d/A/DONE
  powershell -NoProfile -ExecutionPolicy Bypass -File $T/ex1_v3_gate_table.ps1 -Log $d/A/console_all.txt -Out $d/A/gate_table.md -Code $code $lab > /dev/null 2>&1
  echo "$code done $(date -u +%FT%TZ)" >> $R/stress_r10_progress.txt
}
for n in SC1 SC2 SC3 SC4 SC5 SC6 SC7; do runone $R/stress_columns/$n 0 0 ""; done
while IFS=, read c st file dll ff fk rest; do
  [ "$c" = "code" ] && continue
  lab=""; [ "$ff" = "1" ] && awk "BEGIN{exit !($fk>0)}" && lab="-Label ETABS-LİF-KATKISIZ"
  runone $R/R10/$c 1 $ff "$lab"
done < $R/R10/check.csv
echo ALL_DONE $(date -u +%FT%TZ) >> $R/stress_r10_progress.txt
