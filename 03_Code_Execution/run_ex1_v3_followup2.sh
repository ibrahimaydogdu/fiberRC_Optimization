#!/bin/bash
# V3b test A (SCWB ΣMnc/ΣMnb ayrımı): ETABS'e verilen kiriş donatısı ×1,20 (V3B_ASSCALE). Önceki zincirin (run_ex1_v3_followup.sh) bitmesini bekler; ETABS tek örnek.
cd "$(dirname "$0")/program_work/EtabsEx1_V3b" || exit 1
R=../../../04_Results/ex1_v3; F=$R/followup_etabs
until grep -q ALL_DONE $F/progress.txt 2>/dev/null; do sleep 20; done
for sc in 1.2; do
  n=P_asscale_$sc; [ -f $F/$n/DONE ] && continue; mkdir -p $F/$n
  V3B_ASSCALE=$sc ./bin/Release_v3b_asscale/EtabsEx1V3b.exe --xfile=$R/O1-P/x.csv --mode=design --fibre=0 --work=C:/etabs_v3_work/ex1fu_$n --out=$F/$n > $F/$n/stdout.txt 2>&1 && date -u +%FT%TZ > $F/$n/DONE
  echo "$n done $(date -u +%FT%TZ)" >> $F/progress2.txt
done
echo ALL2_DONE >> $F/progress2.txt
