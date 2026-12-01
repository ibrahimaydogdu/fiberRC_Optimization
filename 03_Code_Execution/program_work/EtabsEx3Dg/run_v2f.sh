#!/bin/bash
# V2f ETABS zinciri (2026-11-23): n1, tek ETABS ornegi, seri. PatLLF ince tarama + kiris Mu tablosu. N2 DEGIL. Df/V2e verisi degismez; cikti 04_Results/ex3/v2f/etabs.
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v2f/etabs
EXE=./bin/Release/net472/EtabsEx3Dg.exe
N1="x:3,1,3,0,1,1,1,2,0,0,0,1"
C=G01,G02,G03,G05,G08,G10,G11,G15
run() { local tag=$1 xv=$2; shift 2
  [ -f $R/$tag/DONE ] && return
  mkdir -p $R/$tag
  $EXE --mode t2diag --design "$xv" --tag $tag --sdc 1 --out $R/$tag --work C:/etabs_v3_work/v2f_$tag "$@" > $R/$tag/stdout.txt 2>&1
  echo done > $R/$tag/DONE
}
for pl in 0.45 0 0.5 1 0.42 0.48 0.4 0.35; do
  t=n1_PL$(echo $pl | tr -d .)
  run $t "$N1" --patllf $pl --combos $C --beams E21,E27 --beamtab 1
done
echo ALL_DONE > $R/ALL_DONE
