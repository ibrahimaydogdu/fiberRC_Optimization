#!/bin/bash
# V3-REP: duzeltilmis program (FemRcModelFix 687cb60d) ile ETABS; sirayla. Yeniden baslatma guvenli (DONE atlanir).
cd "$(dirname "$0")" || exit 1
R=../../../04_Results/ex1_v3; O=$R/pcr28
run() { # name vec mode(A|C)
  n=$1; vd=$2; m=$3; d=$O/etabs_$n/$m
  [ -f $d/DONE ] && return
  mkdir -p $d
  if [ $m = A ]; then extra="--mode=all"; else extra="--mode=design --nomag=1"; fi
  ./bin/Release_v3fix/EtabsEx1V3fix.exe --xfile=$R/$vd/x.csv $extra --fibre=0 --work=C:/etabs_v3_work/ex1fix_${n}_$m --out=$d > $d/stdout.txt 2>&1 && date -u +%FT%TZ > $d/DONE
  echo "$n $m $(date -u +%FT%TZ)" >> $O/vrep_progress.txt
}
run O1P2 O1-P2 A; run O1ACT1 O1-ACT1 A; run O1Z1 O1-Z1 A; run O1L0 O1-L0 A; run O1P O1-P C
echo ALL_DONE >> $O/vrep_progress.txt
