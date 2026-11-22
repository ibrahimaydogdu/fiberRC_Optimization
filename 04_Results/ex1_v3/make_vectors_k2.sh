#!/bin/bash
# Kademe 2 design vectors (O1-F2, O1-ABC, O1-BTO1D). Run from project root: bash 04_Results/ex1_v3/make_vectors_k2.sh
# ABC representative: lowest-seed ato_alldim file with the box-floor cost 1424611.1976880247 (plain_ABC run01; fibre_ABC run01 has the same cost, fibre flag 1 and dose 0).
# BTO1D: cheapest T=0 plain BTO of phase2 (one-dimension rule, post-hoc label), by selection/all_runs.csv.
cd "$(dirname "$0")/../.."
mk() { d=04_Results/ex1_v3/$1; mkdir -p $d
  grep '^x,' "$2" | head -1 | cut -d, -f2- > $d/x.csv
  grep '^Fpen' "$2" | head -1 | sed 's/.*,cost,\([^,]*\),T,\([^,]*\),.*/\1 \2/' > $d/expected_cost_T.txt
  echo "$2 fibre=$3" > $d/source.txt; sha256sum "$2" | cut -d' ' -f1 >> $d/source.txt; }
mk O1-F2    04_Results/phase2/fibre_A/ATO_fibre_fr1.00_run05.csv 1
mk O1-ABC   04_Results/phase3/ato_alldim/plain_ABC/ATO_plain_fr1.00_run01.csv 0
mk O1-BTO1D 04_Results/phase2/plain_A/BTO_plain_fr1.00_run08.csv 0
for c in O1-F2 O1-ABC O1-BTO1D; do echo "$c: $(cat 04_Results/ex1_v3/$c/x.csv) | $(cat 04_Results/ex1_v3/$c/expected_cost_T.txt)"; done
