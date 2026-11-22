#!/bin/bash
# Kolon P-M-M satir analizi (ETABS OL/OC ↔ program): her run icin console_all.txt'deki "C### ... ETABS x [combo] program radial y ... PRODUCTION z" satirlari.
# Kullanim: bash ex1_v3_stress_analyze.sh <console_all.txt> <kod>  -> stdout CSV satirlari: kod,combo,col,etabs,radial,production
awk -v code="$2" '
 /^C[0-9][0-9][0-9] +C[0-9][0-9][0-9] +ETABS / {
   col=$1; e=$4; combo=$5; gsub(/[\[\]]/,"",combo);
   r=""; p=""; for (i=1;i<=NF;i++) { if ($i=="radial") r=$(i+1); if ($i ~ /^PRODUCTION/) p=$(i+1) }
   print code "," combo "," col "," e "," r "," p }' "$1"
