#!/bin/bash
# V2e teshis zinciri 3: kolon tablo dokumu (etiket eslemesi duzeltilmis exe: bin/v2e3). chain 2 bitince.
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v2e/etabs
while [ ! -f $R/ALL_DONE2 ]; do sleep 15; done
EXE=./bin/v2e3/EtabsEx3Df.exe
N1="x:3,1,3,0,1,1,1,2,0,0,0,1"
run() { local tag=$1 xv=$2; shift 2
  [ -f $R/$tag/DONE ] && return
  mkdir -p $R/$tag
  $EXE --mode t2diag --design "$xv" --tag $tag --sdc 1 --out $R/$tag --work C:/etabs_v3_work/v2e_$tag "$@" > $R/$tag/stdout.txt 2>&1
  echo done > $R/$tag/DONE
}
run colB_mid_E17_G01 mid --patllf 0 --beamdiag 0 --colelem E17 --colcombo G01
run colB_mid_E15_G11 mid --patllf 0 --beamdiag 0 --colelem E15 --colcombo G11
run colB_n1_E13_G10 "$N1" --patllf 0 --beamdiag 0 --colelem E13 --colcombo G10
echo ALL_DONE > $R/ALL_DONE3
