#!/bin/bash
# Rerun pilot WP-8, --dop 2, ayni ikili (bin/ = pilot_wp8/bin kopyasi), ayni tohumlar. FEM-only.
cd "$(dirname "$0")"
date -u +%FT%TZ > logs/stageA_start.txt
for f in 0 1; do
  ./bin/Ex3RunnerT3.exe --method ALL --fibre $f --runs 10 --fes 100 --seed0 1000 --dop 2 --out stageA >> logs/stageA_stdout.txt 2>> logs/stageA_stderr.txt
done
date -u +%FT%TZ > logs/stageA_end.txt
date -u +%FT%TZ > logs/stageB_start.txt
for f in 0 1; do
  for m in YAKO BTO ATO; do
    ./bin/Ex3RunnerT3.exe --method $m --fibre $f --runs 3 --fes 1000 --seed0 2000 --dop 2 --out stageB >> logs/stageB_stdout.txt 2>> logs/stageB_stderr.txt
  done
done
date -u +%FT%TZ > logs/stageB_end.txt
