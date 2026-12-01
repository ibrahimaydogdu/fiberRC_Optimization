#!/bin/bash
# V2d: PCR-Ö3-T1 DLL ile (EtabsEx3De_dll/t) ETABS dc turu; tasarim x PatLLF (P00 birincil, P75 zorunlu esdeger). Kapi dosyasi GATES_V4.md (SHA gunluge yazilir). ETABS tek ornek (seri).
cd "$(dirname "$0")"
R=../../../04_Results/ex3/v2d
G=$R/GATES_V4.md
EXE=./bin/EtabsEx3De.exe
mkdir -p $R/etabs
run() { # ad x pat
  local name=$1 xv=$2 pat=$3
  local val=0; [ "$pat" = "P75" ] && val=0.75
  local tag=${name}_${pat}
  if [ -f $R/etabs/$tag/DONE ]; then return; fi
  mkdir -p $R/etabs/$tag
  $EXE --mode dc --design "$xv" --tag $tag --sdc 1 --patllf $val --gates $G --out $R/etabs/$tag --work C:/etabs_v3_work/v2d_$tag > $R/etabs/$tag/stdout.txt 2>&1
  echo done > $R/etabs/$tag/DONE
  echo "$tag $(date -u +%FT%TZ)" >> $R/progress.txt
}
for pat in P00 P75; do
  run mid mid $pat; run big big $pat; run ort ort $pat; run n1 "x:3,1,3,0,1,1,1,2,0,0,0,1" $pat; run n2 "x:4,0,3,0,1,1,1,0,0,0,0,2" $pat
  run n5 "x:4,0,3,0,1,1,1,1,0,0,0,0" $pat; run n6 "x:4,0,3,0,1,2,0,1,0,0,0,0" $pat; run n7 "x:4,0,3,0,1,1,0,1,0,0,0,1" $pat; run n9 "x:4,0,3,0,0,5,0,1,0,0,0,1" $pat; run min min $pat
done
echo ALL_DONE >> $R/progress.txt
