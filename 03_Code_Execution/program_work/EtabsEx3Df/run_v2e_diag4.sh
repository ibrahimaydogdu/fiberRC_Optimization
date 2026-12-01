#!/bin/bash
# V2e teshis zinciri 4: kolon tablo satirlari (esleme hata ayiklama; exe bin/v2e4).
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v2e/etabs
while [ ! -f $R/ALL_DONE3 ]; do sleep 15; done
EXE=./bin/v2e4/EtabsEx3Df.exe
run() { local tag=$1 xv=$2; shift 2
  [ -f $R/$tag/DONE ] && return
  mkdir -p $R/$tag
  $EXE --mode t2diag --design "$xv" --tag $tag --sdc 1 --out $R/$tag --work C:/etabs_v3_work/v2e_$tag "$@" > $R/$tag/stdout.txt 2>&1
  echo done > $R/$tag/DONE
}
run colC_mid_E17_G01 mid --patllf 0 --beamdiag 0 --colelem E17 --colcombo G01
run colC_mid_E15_G11 mid --patllf 0 --beamdiag 0 --colelem E15 --colcombo G11
echo ALL_DONE > $R/ALL_DONE4
