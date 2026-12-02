#!/bin/bash
# PCR-AX bit-bit regresyonu: referans (T3 kosucusu d5b1fb9b, AX'siz) <-> yeni (AX gunluklu); T3-kapali (--noex 0 --dd 0), --dop 1, tohum 3001-3003, 200 FE.
cd "$(dirname "$0")"
date -u +%FT%TZ > regress_start.txt
for side in ref ax; do
  mkdir -p out_$side
  exe=bin_$side/Ex3RunnerT3.exe; [ $side = ax ] && exe=bin_ax/Ex3RunnerT3AX.exe
  for f in 0 1; do for m in YAKO BTO ATO; do
    $exe --method $m --fibre $f --runs 3 --fes 200 --seed0 3000 --dop 1 --noex 0 --dd 0 --out out_$side >> stdout_$side.txt 2>> stderr_$side.txt
  done; done
done
date -u +%FT%TZ > regress_end.txt
