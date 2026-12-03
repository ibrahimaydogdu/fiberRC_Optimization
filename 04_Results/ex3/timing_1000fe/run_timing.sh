#!/bin/bash
# FE sure olcumu (kampanya oncesi, bu makine). Sonuc yok; tohum 9001 (kampanya/WP-8 tohumlarindan ayri). T3 konfig: --noex 1 --dd 0 --dop 2.
cd "$(dirname "$0")"
date -u +%FT%TZ > logs/start.txt
for f in 0 1; do
  ./bin/Ex3RunnerT3AX.exe --method ALL --fibre $f --runs 1 --fes 1000 --seed0 9000 --dop 2 --noex 1 --dd 0 --out out >> logs/stdout.txt 2>> logs/stderr.txt
done
date -u +%FT%TZ > logs/end.txt
(cd out && sha256sum *.csv) > logs/csv_SHA256SUMS.txt
