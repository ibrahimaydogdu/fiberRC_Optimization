# V3 hold-out: 5 tasarimin secim kaydi (ETABS sonucu gorulmeden yazildi; 2026-12-05, Claude Code)

**Durum:** DONDURMA ADAYI. Gemini commit edip hash'i IA verince dondurulmus sayilir. ETABS V3 kosusu bu kayit commit edilmeden BASLATILMAZ. Kayitta hicbir ETABS sonucu yoktur.
**Karar:** IA 2026-12-05: "5 tasarimla devam edelim." Ayrintili neden: HANDOFF (204).
**Sapma kaydi (post hoc, ON KAYITTAN SAPMA):** `EX3_CAMPAIGN_PREREG_v0.3.md` md. 77 "en az 3 gercek optimum" der. Kampanyada BTO/ATO 60/60 ve YAKO lifsiz 28/30 ayni tasarima indi; ayri optimum yok. Bu nedenle V3 tasarimlari **"en iyi bilinen / kampanya orneklemi tasarimlar"** olarak adlandirilir; "optimum ETABS ile dogrulandi" YAZILMAZ. On kayit metni degistirilmez; sapma burada etiketlenir.

## Secim kurali (ETABS'ten once; kampanya CSV'lerine dayanir; tum sirali esitliklerde kucuk kosu numarasi)
1. Ortak nokta: BTO/ATO/YAKO lifsiz kampanya noktasi (kaynak: ATO lifsiz run01; tum BTO/ATO lifsiz kosulari ayni x).
2. YAKO lifsiz kosularinin ortak noktadan FARKLI en iyi tasarimi (iki kosu: run14 ve run19, ayni x; kucuk numara run14).
3. En dusuk maliyetli RAND lifsiz kosu.
4. RAND lifsiz kosularinin maliyet medyanina (|maliyet - medyan| en kucuk) en yakin kosu. Medyan 469 222,96 TL.
5. En dusuk maliyetli RAND lifli kosu (ilk 12 degisken; lif bloğu ETABS'e verilmez: ETABS lif katkisini okumaz, "lifsiz-esdeger" etiketi).

## Tasarimlar (x12; kampanya kaynak CSV ve SHA-256)
| # | Ad | x12 | Maliyet (TL, programdan) | Kaynak CSV | CSV SHA-256 |
|---|---|---|---|---|---|
| 1 | V3-1 ortak | 5,0,3,0,1,1,2,1,0,0,0,1 | 456 328,86 | EX3_ATO_plain_fr1.00_fp90_run01.csv | e159f7e37ae5fd8978894a5a35792908d7152e17caa983aa3dec2d98a53d57fc |
| 2 | V3-2 YAKO-farkli | 5,0,3,0,1,1,3,1,0,0,0,1 | 457 459,26 | EX3_YAKO_plain_fr1.00_fp90_run14.csv | e33a56359f5ed90105ff757cb59bcc4420a442b97f7b063f56df4d269377a218 |
| 3 | V3-3 RAND-en-iyi | 5,0,3,0,0,3,2,1,0,0,1,3 | 461 218,90 | EX3_RAND_plain_fr1.00_fp90_run09.csv | 757ee3b539fa8bb6ce1f23f33fcfdf5fc5a87af6ff35db22b36e653d80033127 |
| 4 | V3-4 RAND-medyan | 6,0,3,0,1,1,1,2,0,1,1,3 | 469 192,81 | EX3_RAND_plain_fr1.00_fp90_run02.csv | 724ac9f9ac2c4acfc6a4694da301c0e371afc5c4d696152d6fafb5e9603e28c2 |
| 5 | V3-5 RAND-lifli-en-iyi (lifsiz-esdeger) | 4,0,3,0,5,1,4,0,0,0,0,3 | 474 337,16 (lifli x16: ...,0,0,0,1) | EX3_RAND_fibre_fr1.00_fp90_run22.csv | f3aee4ac4adb680dfab2974ec5009da70f4a720f8a29d4b7dd7d83fcdc5667b5 |

## Kosu plani
Her tasarim P00 (`--patllf 0`) ve P75 (`--patllf 0.75`); 10 tur; tahmini 45-50 dk (N2: 6 tur 25-30 dk). Arac `EtabsEx3Dh` (SHA c5e651cc...1757), kapilar `GATES_V5.md` (SHA c7ee72df...d258; degismez). Bat: `RUN_V3_ETABS.bat`. ETABS 22.6.0.4035 gerekir (bu kayit yazilirken Claude'un makinesinde yalniz ETABS 19.1 vardi).
Kapi sonuclari tasarim secimini DEGISTIRMEZ; kalan kapi (ornegin CD3) once kayitli karar (a) uyarinca sinirlama olarak yazilir.
Yazilabilir: "kampanyanin 5 tasarimi ETABS'te yeniden analiz edildi; kapi sonuclari ...". Yazilamaz: "optimum dogrulandi", "ACI uyumlu", "lifli tasarim ETABS ile dogrulandi".
