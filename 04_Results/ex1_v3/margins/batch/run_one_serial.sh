#!/bin/bash
# usage: run_one.sh "<fibre>|<x>|<cost>|<file>"
IFS='|' read fib x cost file <<< "$1"
cd "/f/My Drive/MyProjects/Makale Çalışmaları/2027/SedaDoktora3/04_Results/ex1_v3/margins/batch"
id=$(echo "$fib $x" | sha256sum | cut -c1-12)
echo "$x" | tr ' ' ',' > "x_$id.csv"
out=$(../../../../03_Code_Execution/program_work/Ex1Margins/bin/Release/Ex1Margins.exe "x_$id.csv" "$fib" 2>&1)
rm -f "x_$id.csv"
c=$(echo "$out" | head -1)
get(){ echo "$out" | awk -F';' -v n="$1" '$1==n{print $5}' ; }
echo "$id,$fib,$cost,$file,\"$c\",PM=$(get 'P-M biaxial D/C - 1'),SCWB=$(get 'A5 strong column (ACI 18.7.3.2)'),JS=$(get 'C1f joint shear (ACI 18.8.4)'),DR=$(get 'C2 drift'),Q=$(get 'ACI 6.6.4.3 Q <= 0.05'),BSH=$(get 'C1e beam shear crush'),CSH=$(get 'C1c col shear crush')" >> results_serial.csv
