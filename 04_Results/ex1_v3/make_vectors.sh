#!/bin/bash
# Kademe 1 design vectors: x (44 integers) from the campaign CSV, expected cost; Z1 = F1 with fibre genes (type, dose of each beam group) set to 0.
# Run from the project root: bash 04_Results/ex1_v3/make_vectors.sh
cd "$(dirname "$0")/../.."
mk() { # code file fibre
  d=04_Results/ex1_v3/$1; mkdir -p $d
  grep '^x,' "$2" | head -1 | cut -d, -f2- > $d/x.csv
  grep '^Fpen' "$2" | head -1 | sed 's/.*,cost,\([^,]*\),T,\([^,]*\),.*/\1 \2/' > $d/expected_cost_T.txt
  echo "$2 fibre=$3" > $d/source.txt
  sha256sum "$2" | cut -d' ' -f1 >> $d/source.txt
}
mk O1-P  04_Results/phase3/bto_alldim/plain_A/BTO_plain_fr1.00_run29.csv 0
mk O1-F1 04_Results/phase3/ato_alldim/fibre_A/ATO_fibre_fr1.00_run17.csv 1
mk O1-P2 04_Results/phase3/20k/plain_A/YAKO_plain_fr1.00_run07.csv 0
mk O1-L0 04_Results/phase3/20k/fibre_A/ATO_fibre_fr1.00_run05.csv 0
# Z1: fibre genes of F1 set to 0 (beam group g at 24 + 5 g; type = +3, dose = +4)
d=04_Results/ex1_v3/O1-Z1; mkdir -p $d
awk -F, '{for(g=0;g<4;g++){$(24+5*g+4)=0; $(24+5*g+5)=0}; OFS=","; print}' 04_Results/ex1_v3/O1-F1/x.csv > $d/x.csv
echo "O1-F1 x with fibre type and dose genes = 0 (fibre=0)" > $d/source.txt
for c in O1-P O1-F1 O1-P2 O1-L0 O1-Z1; do echo "$c: $(cat 04_Results/ex1_v3/$c/x.csv)"; done
