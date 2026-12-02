#!/bin/bash
# RESMI WP-8 (IA-5, 2026-12-02): 100 FE, YAKO/BTO/ATO/RAND x lifsiz/lifli x 10 kosu, tohum 4001-4010, --dop 2, T3 konfigurasyonu (K2 noex ACIK, K4 dd KAPALI).
# *** HAZIRLANDI, KOSULMADI. *** Kosmadan once: ikili kumesi Gemini commit'iyle dondurulmus olmali (EX3_CAMPAIGN_PREREG_v0.3.md; IA-2, IA-5).
# Kullanim:  FROZEN_COMMIT=<gemini commit hash> bash ./run_wp8_official.sh
# Betik: (1) FROZEN_COMMIT'in depoda bir commit olmasini ve ikili kopyasinin (../v3c_ax/bin_ax) o commit'te bulunmasini/aynen eslesmesini (read-only git) kontrol eder;
#        (2) EXPECTED_SHA256.txt ile her dosyanin SHA-256'sini dogrular; (3) --dop 2'den fazlasini KULLANMAZ; (4) ETABS yok.
set -u
cd "$(dirname "$0")"
: "${FROZEN_COMMIT:?FROZEN_COMMIT (Gemini commit hash) verilmedi: resmi tur dondurma commit oncesi kosulamaz}"
ROOT="$(cd ../../.. && pwd)"
git -C "$ROOT" cat-file -e "${FROZEN_COMMIT}^{commit}" || { echo "FROZEN_COMMIT depoda commit degil"; exit 2; }
SRC="../v3c_ax/bin_ax"
rm -rf bin && mkdir bin && cp "$SRC"/* bin/
fail=0
while read -r sha path; do
  got=$(sha256sum "$path" | cut -d' ' -f1)
  [ "$got" = "$sha" ] || { echo "SHA UYUMSUZ: $path beklenen $sha bulunan $got"; fail=1; }
done < EXPECTED_SHA256.txt
[ $fail = 0 ] || { echo "Dondurulmus ikili kumesi dogrulanamadi; resmi tur DURDURULDU"; exit 3; }
mkdir -p logs out
echo "$FROZEN_COMMIT" > logs/frozen_commit.txt
date -u +%FT%TZ > logs/start.txt
for f in 0 1; do
  ./bin/Ex3RunnerT3AX.exe --method ALL --fibre $f --runs 10 --fes 100 --seed0 4000 --dop 2 --noex 1 --dd 0 --out out >> logs/stdout.txt 2>> logs/stderr.txt
done
date -u +%FT%TZ > logs/end.txt
(cd out && sha256sum *.csv) > logs/csv_SHA256SUMS.txt
echo "Bitti. Aciklama: README.md"
