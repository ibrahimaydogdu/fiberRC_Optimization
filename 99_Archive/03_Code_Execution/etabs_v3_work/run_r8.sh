#!/bin/bash
cd "/f/My Drive/MyProjects/Makale Çalışmaları/2027/SedaDoktora3"
EXE="03_Code_Execution/ex2_work/EtabsEx2_V3/bin/Release_p4/EtabsEx2V3.exe"
X=04_Results/ex2/v3_etabs/x
for s in 1.0000 1.0300 1.0350 1.0400 1.0450 1.0500; do
  out=04_Results/ex2/v3_etabs/r8_gscale/s$s
  mkdir -p "$out"
  "$EXE" "$out" "C:/etabs_v3_work/r8_$s" P=$X/P.txt F0=$X/F0.txt --patterns --gscale=$s > "$out/console.txt" 2>&1
  echo "done $s $(date +%T)" >> /c/etabs_v3_work/r8_progress.txt
done
echo ALLDONE >> /c/etabs_v3_work/r8_progress.txt
