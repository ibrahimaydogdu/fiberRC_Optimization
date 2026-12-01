#!/bin/bash
# fibrex0 0 vs 1, same seed, 10000 FE, all-dimension moves (no --onedim, as Phase 3c), --dop 1, phase3_bin copy bin3
# Usage: run_fx.sh NSEEDS PARALLEL
cd "$(dirname "$0")" || exit 1
NS=${1:-5}; P=${2:-4}
job() { m=$1; arm=$2; fx=$3; k=$4
  case $arm in C) fl="--derive 1 --predesign 1 --usebox 0";; ABC) fl="--derive 1 --predesign 1 --usebox 1";; esac
  d=out/${m}_${arm}_fx${fx}_s$((1001+k)); [ -f $d/done ] && return
  mkdir -p $d
  (cd bin3 && ./Ex1Runner.exe --method $m --fibre 1 --runs 1 --fes 10000 --fr 1.0 --out ../$d --dop 1 --seed0 $((1000+k)) $fl --fibrex0 $fx > ../$d.log 2>&1) && touch $d/done
}
export -f job
for k in $(seq 0 $((NS-1))); do for m in BTO ATO; do for a in C ABC; do for fx in 0 1; do echo "$m $a $fx $k"; done; done; done; done | xargs -P $P -L1 bash -c 'job $0 $1 $2 $3'
echo "DONE $(date)" > out/ALLDONE
