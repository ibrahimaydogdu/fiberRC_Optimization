#!/bin/bash
# V2e teshis zinciri (2026-11-23): ETABS tek ornek, seri. n1 (V2d'de kullanilmis; hold-out degil), tasarim ayari icin n2/n5..n9 KULLANILMAZ.
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v2e/etabs
EXE=./bin/Release/net472/EtabsEx3Df.exe
N1="x:3,1,3,0,1,1,1,2,0,0,0,1"
run() { # tag design extra...
  local tag=$1 xv=$2; shift 2
  [ -f $R/$tag/DONE ] && return
  mkdir -p $R/$tag
  $EXE --mode t2diag --design "$xv" --tag $tag --sdc 1 --out $R/$tag --work C:/etabs_v3_work/v2e_$tag "$@" > $R/$tag/stdout.txt 2>&1
  echo done > $R/$tag/DONE
}
for pl in 0 0.25 0.5 1; do
  t=n1_PL$(echo $pl | tr -d .)
  run $t "$N1" --patllf $pl --combos G01,G02,G03,G05,G08,G10,G11,G15 --beams E21,E27
done
for cv in 50 70; do
  run n1_cov$cv "$N1" --patllf 0 --cover $cv --combos G01,G02,G03,G04,G05,G08,G10 --beams E21,E27
done
run n1_cov60 "$N1" --patllf 0 --cover 60 --combos G01,G02,G03,G04,G05,G08,G10 --beams E21,E27
run mid_PL0 mid --patllf 0 --combos G01,G02,G03,G05,G08,G10 --beams E21,E25,E27
echo ALL_DONE > $R/ALL_DONE
