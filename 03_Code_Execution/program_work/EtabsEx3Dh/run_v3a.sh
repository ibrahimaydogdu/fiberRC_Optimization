#!/bin/bash
# V3a ETABS zinciri (2026-11-23): tek ETABS ornegi, SERI. (a) elle cozulur basit kiris PatLLF 0/1; (b) n1 L-carpani taramasi (lscale 1.0, 0.5) x PatLLF {0,0.5,1}. N2 DEGIL.
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v3a/etabs
EXE=./bin/Release/net472/EtabsEx3Dh.exe
N1="x:3,1,3,0,1,1,1,2,0,0,0,1"
C=G01,G02,G03,G05,G08,G10,G11,G15
mkdir -p $R
for sp in 1 2; do for pl in 0 1; do
  t=simple_S${sp}_PL${pl}; [ -f $R/$t/DONE ] && continue; mkdir -p $R/$t
  $EXE --mode simplebeam --design mid --tag $t --out $R/$t --work C:/etabs_v3_work/v3a_$t --spans $sp --patllf $pl > $R/$t/stdout.txt 2>&1
  echo done > $R/$t/DONE
done; done
for ls in 1.0 0.5; do for pl in 0 0.5 1; do
  t=n1_L$(echo $ls | tr -d .)_PL$(echo $pl | tr -d .); [ -f $R/$t/DONE ] && continue; mkdir -p $R/$t
  $EXE --mode t2diag --design "$N1" --tag $t --sdc 1 --out $R/$t --work C:/etabs_v3_work/v3a_$t --patllf $pl --combos $C --beams E21,E27 --beamtab 1 --lscale $ls > $R/$t/stdout.txt 2>&1
  echo done > $R/$t/DONE
done; done
echo ALL_DONE > $R/ALL_DONE
