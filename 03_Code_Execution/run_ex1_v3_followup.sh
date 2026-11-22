#!/bin/bash
# Ö1 V3 hakem takip testleri (EtabsEx1_V3b; araç = V3 + BEAMROW/SCWBROW satırları + V3B_GZERO seçeneği). ETABS tek örnek; sırayla.
# 1) O1-P tekrar koşusu (V3-REP, tam A) + tüm kiriş satırları + SCWB ayrıntısı   2) O1-P gravite sıfır deprem koşusu (yalnız kiriş, cracked)
# 3) O1-P2 (A)   4) O1-ACT1 (A)   Yeniden başlatma güvenli: DONE olan atlanır.
cd "$(dirname "$0")/program_work/EtabsEx1_V3b" || exit 1
R=../../../04_Results/ex1_v3; F=$R/followup_etabs; mkdir -p $F
run() { # name vectordir mode extraenv
  local name=$1 vd=$2 mode=$3 gz=$4
  [ -f $F/$name/DONE ] && return
  mkdir -p $F/$name
  V3B_GZERO=$gz ./bin/Release_v3b/EtabsEx1V3b.exe --xfile=$R/$vd/x.csv --mode=$mode --fibre=0 --work=C:/etabs_v3_work/ex1fu_$name --out=$F/$name > $F/$name/stdout.txt 2>&1 && date -u +%FT%TZ > $F/$name/DONE
  echo "$name done $(date -u +%FT%TZ)" >> $F/progress.txt
}
run P_rep O1-P all 0
run P_gzero O1-P beam 1
run P2_A O1-P2 all 0
run ACT1_A O1-ACT1 all 0
echo ALL_DONE >> $F/progress.txt
