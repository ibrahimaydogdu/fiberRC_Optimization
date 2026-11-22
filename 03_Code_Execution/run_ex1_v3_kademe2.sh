#!/bin/bash
# Ö1 V3 Kademe 2: sırayla F2 -> ABC -> BTO1D. Her tasarım: A (varsayılan, tüm kolonlarda δns; mode=all) ve C (δns kapalı; mode=design --nomag=1).
# B (program-sway katlarda Sway) kurulmaz: Q <= 0,05 kısıtı nedeniyle uygun tasarımda program-sway kat yoktur (B ≡ A); bkz. EX1_V3_PLAN §12.
# ETABS tek örnek: bu betik işleri art arda koşar. Yeniden başlatma güvenli: SHA256SUMS.txt olan çıktı atlanır.
cd "$(dirname "$0")/program_work/EtabsEx1_V3" || exit 1
R=../../../04_Results/ex1_v3
for c in O1-F2:1 O1-ABC:0 O1-BTO1D:0; do
  code=${c%%:*}; fib=${c##*:}; d=$R/$code
  [ -f $d/x.csv ] || { echo "no vector $code"; continue; }
  if [ ! -f $d/A/DONE ]; then
    mkdir -p $d/A
    ./bin/Release_v3/EtabsEx1V3.exe --xfile=$d/x.csv --mode=all --fibre=$fib --work=C:/etabs_v3_work/ex1_${code}_A --out=$d/A > $d/A/stdout.txt 2>&1 && date -u +%FT%TZ > $d/A/DONE
  fi
  if [ ! -f $d/C/DONE ]; then
    mkdir -p $d/C
    ./bin/Release_v3/EtabsEx1V3.exe --xfile=$d/x.csv --mode=design --nomag=1 --fibre=$fib --work=C:/etabs_v3_work/ex1_${code}_C --out=$d/C > $d/C/stdout.txt 2>&1 && date -u +%FT%TZ > $d/C/DONE
  fi
  echo "$code done $(date -u +%FT%TZ)" >> $R/kademe2_progress.txt
done
echo ALL_DONE >> $R/kademe2_progress.txt
