#!/bin/bash
# V3a ETABS zinciri 2 (zincir 1 bitince; SERI, tek ETABS ornegi): (a) basit 2 aciklik kiris ek PatLLF/yuk olcegi; (b) kolon cover/N duyarliligi (mid E17 G01, E15 G11; PatLLF 0). N2 DEGIL.
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v3a/etabs
while [ ! -f $R/ALL_DONE ]; do sleep 20; done
dotnet build -c Release > $R/build_after_chain1.txt 2>&1
EXE=./bin/Release/net472/EtabsEx3Dh.exe
mid="mid"
runs() { local tag=$1; shift; [ -f $R/$tag/DONE ] && return; mkdir -p $R/$tag
  $EXE "$@" --tag $tag --out $R/$tag --work C:/etabs_v3_work/v3a_$tag > $R/$tag/stdout.txt 2>&1; echo done > $R/$tag/DONE; }
runs simple_S2_PL05 --mode simplebeam --design mid --spans 2 --patllf 0.5
runs simple_S2_PL075 --mode simplebeam --design mid --spans 2 --patllf 0.75
runs simple_S2_PL1_wl75 --mode simplebeam --design mid --spans 2 --patllf 1 --wl 7.5
runs simple_S2_PL1_wl30 --mode simplebeam --design mid --spans 2 --patllf 1 --wl 30
runs simple_S2_PL0_wl30 --mode simplebeam --design mid --spans 2 --patllf 0 --wl 30
for cv in 30 50; do
  runs col_E17_G01_cov$cv --mode t2diag --design mid --sdc 1 --patllf 0 --beamdiag 0 --colelem E17 --colcombo G01 --colcover $cv
  runs col_E15_G11_cov$cv --mode t2diag --design mid --sdc 1 --patllf 0 --beamdiag 0 --colelem E15 --colcombo G11 --colcover $cv
done
runs col_E17_G01_N8 --mode t2diag --design mid --sdc 1 --patllf 0 --beamdiag 0 --colelem E17 --colcombo G01 --colN 8
runs col_E15_G11_N8 --mode t2diag --design mid --sdc 1 --patllf 0 --beamdiag 0 --colelem E15 --colcombo G11 --colN 8
echo ALL_DONE_B > $R/ALL_DONE_B
