#!/bin/bash
# R10 / stress ozet tablosu: her run'in gate_table.md satirlarindan olcum sutunu (3. alan) cikarilir. Kullanim (proje kokunden): bash tools/ex1_v3_r10_summary.sh <dizin ...> (dizin = .../R01 gibi, icinde A/gate_table.md ve expected_cost_T.txt)
m() { grep -m1 "^| $2 " "$1/A/gate_table.md" | awk -F'|' '{gsub(/^ +| +$/,"",$3); print $3}'; }
echo "| Kod | Maliyet (TL) | T(prog) | FE1 % | FE2 % | FE3 % | CD2 min | ETABS maks kolon D/C | B2(i) min | B3 min | SCWB max | JT min…max % | B1b max | Q ETABS-işl. / program |"
echo "|---|---|---|---|---|---|---|---|---|---|---|---|---|---|"
for d in "$@"; do c=$(basename $d)
 pl=$(grep -m1 "^PROGRAM cost=" $d/A/evalonly_all.txt)
 cost=$(echo "$pl" | sed -E 's/.*cost=([0-9.]+) T=.*/\1/' | awk '{printf "%.0f",$1}'); T=$(echo "$pl" | sed -E 's/.* T=([0-9.eE+-]+) Fpen.*/\1/' | awk '{printf "%.3f",$1}')
 fe() { grep -m1 "^| $2 " $1/A/gate_table.md | grep -oE "[0-9]+.[0-9]+ %" | head -1 | tr -d " %"; }; fe1=$(fe $d V3-FE1); fe2=$(fe $d V3-FE2); fe3=$(fe $d V3-FE3)
 cd2=$(m $d V3-CD2 | sed -E 's/program\/ETABS min ([0-9.]+) .*/\1/'); rep=$(m $d V3-REP | sed -E 's/.*ETABS maks D\/C: ([0-9.]+)$/\1/')
 b2=$(m $d "V3-B2 (i)" | sed -E 's/.* min ([0-9.]+) max.*/\1/'); b3=$(m $d V3-B3 | sed -E 's/.* min ([0-9.]+); .*/\1/'); scw=$(m $d V3-SCWB | sed -E 's/.*max ([0-9.-]+)% min.*/\1/')
 jt=$(m $d V3-JT | sed -E 's/program\/ETABS - 1: min ([0-9.-]+)% max ([0-9.-]+)%.*/\1…\2/'); b1b=$(m $d V3-B1b | sed -E 's/max ([0-9.]+) .*/\1/'); q=$(m $d V3-Q | sed -E 's/ETABS-işlenmiş ([0-9.]+) program ([0-9.]+) .*/\1 \/ \2/')
 echo "| $c | $cost | $T | $fe1 | $fe2 | $fe3 | $cd2 | $rep | $b2 | $b3 | $scw | $jt | $b1b | $q |"
done
