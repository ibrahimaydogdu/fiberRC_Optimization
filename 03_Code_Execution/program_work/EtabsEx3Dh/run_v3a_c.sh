#!/bin/bash
# V3a ETABS zinciri 3 (zincir 2 bitince; SERI): n1 L carpani taramasi ek noktalar: lscale 0.625 (etkin L 1,0) ve 0.3125 (etkin L 0,5) x PatLLF {0, 0.5, 1}.
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v3a/etabs
while [ ! -f $R/ALL_DONE_B ]; do sleep 20; done
EXE=./bin/Release/net472/EtabsEx3Dh.exe
N1="x:3,1,3,0,1,1,1,2,0,0,0,1"
C=G01,G02,G03,G05,G08,G10,G11,G15
for ls in 0.625 0.3125; do for pl in 0 0.5 1; do
  t=n1_L$(echo $ls | sed 's/0\.//')_PL$(echo $pl | tr -d .); [ -f $R/$t/DONE ] && continue; mkdir -p $R/$t
  $EXE --mode t2diag --design "$N1" --tag $t --sdc 1 --out $R/$t --work C:/etabs_v3_work/v3a_$t --patllf $pl --combos $C --beams E21,E27 --beamtab 1 --lscale $ls > $R/$t/stdout.txt 2>&1
  echo done > $R/$t/DONE
done; done
echo ALL_DONE_C > $R/ALL_DONE_C
