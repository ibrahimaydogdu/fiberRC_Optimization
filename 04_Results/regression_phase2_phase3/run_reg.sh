#!/bin/bash
# Regression phase2_bin vs phase3_bin (copies bin2/bin3), --onedim 1 --dop 1, seeds 1001-1003, 10000 FE, BTO/ATO x {plain,fibre} x {A,C,ABC}
# Usage: run_reg.sh 3   (runs phase3 copy; resumable)   |  run_reg.sh 2 (phase2 copy)
cd "$(dirname "$0")" || exit 1
B=$1; OUT=out$B
job() { # method scn arm k
  m=$1; scn=$2; arm=$3; k=$4
  fib=$([ $scn = fibre ] && echo 1 || echo 0)
  case $arm in A) fl="--derive 1";; C) fl="--derive 1 --predesign 1 --usebox 0";; ABC) fl="--derive 1 --predesign 1 --usebox 1";; esac
  d=$OUT/${m}_${scn}_${arm}_s$((1001+k)); [ -f $d/done ] && return
  mkdir -p $d
  (cd bin$B && ./Ex1Runner.exe --method $m --fibre $fib --runs 1 --fes 10000 --fr 1.0 --out ../$d --dop 1 --seed0 $((1000+k)) --onedim 1 $fl > ../$d.log 2>&1) && touch $d/done
}
export -f job; export B OUT
for m in BTO ATO; do for s in plain fibre; do for a in A C ABC; do for k in 0 1 2; do echo "$m $s $a $k"; done; done; done; done | xargs -P 8 -L1 bash -c 'job $0 $1 $2 $3'
echo "DONE $(date)" > $OUT/ALLDONE
