#!/bin/bash
# Pilot WP-8 asama B: sure olcumu (1000 FE, 3 tohum, YAKO/BTO/ATO x lifsiz/lifli), FEM-only, dop 4 (8 mantiksal cekirdegin yarisi).
cd "$(dirname "$0")"
date -u +%FT%TZ > logs/stageB_start.txt
for f in 0 1; do
  for m in YAKO BTO ATO; do
    ./bin/Ex3RunnerT3.exe --method $m --fibre $f --runs 3 --fes 1000 --seed0 2000 --dop 4 --out stageB >> logs/stageB_stdout.txt 2>> logs/stageB_stderr.txt
  done
done
date -u +%FT%TZ > logs/stageB_end.txt
