# N2 ETABS oturumu: komut listesi (2026-12-03)

**Etiket:** hazırlık belgesi; ETABS KOŞULMADI. Komut biçimi `EtabsEx3Dh` kaynağından (`Program.vb` Main/DesignX, `Dc2.vb` DcMode) ve önceki n1 günlüğünden çıkarıldı; bu belge ETABS'te denenmedi. Sapma görürseniz komutu değiştirmeden bana yazın.

## Ön kontrol
- ETABS 22.6.0.4035 kapalı, başka ETABS örneği yok; aynı anda başka ağır iş yok (kampanya koşmuyor).
- `GATES_V5.md` commit `834989e7…` (SHA `c7ee72df…d258`), kapı betiği `v5_gate_table_v2.py` SHA `2c8181a4…7362`: değişmemiş olmalı (`sha256sum`).
- Koşucu: `03_Code_Execution/program_work/EtabsEx3Dh/bin/Release/net472/EtabsEx3Dh.exe` (SHA `c5e651cc2533d29c93b37412fe206911dc5b989529e425f0b61fb64f81791757`; yanındaki `Ex3Model.dll` T1 `8ddbb862…dfd9`, bilinen not).
- **`--work` mutlaka verilir:** varsayılan çalışma klasörü adı `x:` ve virgül içerir, Windows'ta geçersizdir.
- `--tag` = klasör adı (`N2-B_P00` gibi); kapı betiği `dc_beams_<tag>_<G|W>.csv` arar.
- Önceki n1 günlüğünde `SetDiaphragm D1 ret=1` satırı vardı; yine görünürse silmeyin, günlüğe girsin.

## Komutlar (bash; kök = proje klasörü)
```bash
ROOT="/g/Drive'ım/MyProjects/Makale Çalışmaları/2027/SedaDoktora3"
EXE="$ROOT/03_Code_Execution/program_work/EtabsEx3Dh/bin/Release/net472/EtabsEx3Dh.exe"
GATES="$ROOT/04_Results/ex3/v2e/GATES_V5.md"
OUT="$ROOT/04_Results/ex3/v2d/etabs"
run() {  # $1=ad  $2=x  $3=P00|P75  $4=patllf
  mkdir -p "$OUT/$1_$3"
  "$EXE" --mode dc --design "x:$2" --patllf "$4" --models G,W --tag "$1_$3" \
    --gates "$GATES" --out "$OUT/$1_$3" --work "C:/etabs_v3_work/n2_$1_$3" \
    > "$OUT/$1_$3/stdout.txt" 2> "$OUT/$1_$3/stderr.txt"
  touch "$OUT/$1_$3/DONE"
}
run N2-B 3,0,2,2,2,2,4,0,1,3,0,0 P00 0
run N2-B 3,0,2,2,2,2,4,0,1,3,0,0 P75 0.75
run N2-D 4,0,3,0,2,1,1,1,2,1,1,2 P00 0
run N2-D 4,0,3,0,2,1,1,1,2,1,1,2 P75 0.75
run N2-F 5,0,3,0,3,3,1,0,1,0,0,1 P00 0
run N2-F 5,0,3,0,3,3,1,0,1,0,0,1 P75 0.75
```
Sıra sabit: B, D, F; her biri P00 sonra P75; seri. P00 `--patllf 0` (önceki n1 günlüğündeki "PatLLF argumani: 0"); P75 `--patllf 0.75`.

## Kontrol (her koşudan sonra)
Her `N2-X_<P00|P75>/` klasöründe: `dc_beams_<tag>_{G,W}.csv`, `dc_columns_<tag>_{G,W}.csv`, `combo_map_*`, `combo_fe4_*`, `console_*.txt`, `stdout.txt`, `stderr.txt` (boş olmalı), `DONE`. `stdout.txt` başında dörtlü SHA: Ex3Model.dll + EXE + tasarım x, GATES SHA (8 294 bayt), ETABS.exe/ETABSv1.dll (22.6.0.4035), PatLLF argümanı. `GATES dosyasi YOK` yazıyorsa koşuyu durdurup yolu düzeltin.

## Sonra
`python 03_Code_Execution/tools/v5_gate_table_v2.py 04_Results/ex3 <çıktı klasörü>` gerçek modda (stderr'i kaydedin; 6 N2 hücresi beklenir: 3 KESME-B + 3 CD3-A). Hiçbir tasarım ETABS sonucuna göre değiştirilmez; sonuç "doğrulama" değil, "kapı sayıları ve sınırlamalar" olarak raporlanır.
