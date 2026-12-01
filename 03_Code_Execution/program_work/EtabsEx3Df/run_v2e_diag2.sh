#!/bin/bash
# V2e teshis zinciri 2 (chain 1 bitince): fy duyarliligi, PatLLF esigi, kolon teshisi. Exe: bin/v2e2 (fy argumani eklendi; diger davranis ayni).
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v2e/etabs
while [ ! -f $R/ALL_DONE ]; do sleep 20; done
EXE=./bin/v2e2/EtabsEx3Df.exe
N1="x:3,1,3,0,1,1,1,2,0,0,0,1"
run() { local tag=$1 xv=$2; shift 2
  [ -f $R/$tag/DONE ] && return
  mkdir -p $R/$tag
  $EXE --mode t2diag --design "$xv" --tag $tag --sdc 1 --out $R/$tag --work C:/etabs_v3_work/v2e_$tag "$@" > $R/$tag/stdout.txt 2>&1
  echo done > $R/$tag/DONE
}
run n1_fy500 "$N1" --patllf 0 --fy 500 --combos G01,G02,G10 --beams E21,E27
run n1_fy400 "$N1" --patllf 0 --fy 400 --combos G01,G02,G10 --beams E21,E27
run n1_PL035 "$N1" --patllf 0.35 --combos G01,G02,G05,G10 --beams E21,E27
run n1_PL04 "$N1" --patllf 0.4 --combos G01,G02,G05,G10 --beams E21,E27
run mid_colE17G01 mid --patllf 0 --beamdiag 0 --colelem E17 --colcombo G01
run mid_colE15G11 mid --patllf 0 --beamdiag 0 --colelem E15 --colcombo G11
run n1_colE13G10 "$N1" --patllf 0 --beamdiag 0 --colelem E13 --colcombo G10
echo ALL_DONE > $R/ALL_DONE2
