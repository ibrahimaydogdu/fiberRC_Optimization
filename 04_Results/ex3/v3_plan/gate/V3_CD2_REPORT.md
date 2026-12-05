# V3 V5-CD2 / CD2b son-islem raporu (BULGU DEGIL; Critic + IA onayi bekler)

Kaynak: `etabs/<tasarim>_<P00|P75>/dc_columns_*_{G,W}.csv` (etabs_dcr, prog_dcr = X muafiyetli) ve `gate/inputs/colnoex_V3-x.csv` (A, bayrak ACIK; FEM-only, ETABS SONRASI uretildi; hold-out degil). Esikler gevsetilmedi: min >= 0,95; 0,977 alti satir sayisi 'artik' olarak ayri yazilir. Tanimlar `v4_gate_table.py` ile ayni; dondurulmus kapi betigi degismedi.

CD2: ETABS D/C > 0,02 satirlari; CD2b: ETABS D/C >= 0,5 x oturum kritik ETABS D/C. Oran = program / ETABS. GATES_V5 notu: A sutununda muafiyet nedeniyle KALDI olabilir; bu 'bilinen sebepli' sayilmaz (sebep ETABS-DOGRUDAN + HESAP ile gosterilmedi).

| Tasarim | PatLLF | Oturum | Sutun | CD2 n | CD2 min (combo/eleman) | < 0,95 | < 0,977 | CD2 durum | CD2b n | CD2b min | CD2b < 0,95 | CD2b durum | Rol |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| V3-1 | P00 | G | A | 414 | 0.977 (G02/E5) | 0 | 0 | GECTI | 335 | 0.977 | 0 | GECTI | KARAR (A/P00) |
| V3-1 | P00 | G | X | 414 | 0.977 (G02/E5) | 0 | 0 | GECTI | 335 | 0.977 | 0 | GECTI | BILGI |
| V3-1 | P00 | W | A | - | - | - | - | URETILEMEDI (A girdisi yalniz G oturumu icin var) | - | - | - | URETILEMEDI | BILGI |
| V3-1 | P00 | W | X | 108 | 0.966 (W06/E11) | 0 | 1 | GECTI | 53 | 0.984 | 0 | GECTI | BILGI |
| V3-1 | P75 | G | A | 414 | 0.977 (G02/E5) | 0 | 0 | GECTI | 335 | 0.977 | 0 | GECTI | BILGI |
| V3-1 | P75 | G | X | 414 | 0.977 (G02/E5) | 0 | 0 | GECTI | 335 | 0.977 | 0 | GECTI | BILGI |
| V3-1 | P75 | W | A | - | - | - | - | URETILEMEDI (A girdisi yalniz G oturumu icin var) | - | - | - | URETILEMEDI | BILGI |
| V3-1 | P75 | W | X | 108 | 0.966 (W06/E11) | 0 | 1 | GECTI | 53 | 0.984 | 0 | GECTI | BILGI |
| V3-2 | P00 | G | A | 414 | 0.977 (G03/E5) | 0 | 0 | GECTI | 323 | 0.977 | 0 | GECTI | KARAR (A/P00) |
| V3-2 | P00 | G | X | 414 | 0.977 (G03/E5) | 0 | 0 | GECTI | 323 | 0.977 | 0 | GECTI | BILGI |
| V3-2 | P00 | W | A | - | - | - | - | URETILEMEDI (A girdisi yalniz G oturumu icin var) | - | - | - | URETILEMEDI | BILGI |
| V3-2 | P00 | W | X | 108 | 0.998 (W06/E8) | 0 | 0 | GECTI | 49 | 1.007 | 0 | GECTI | BILGI |
| V3-2 | P75 | G | A | 414 | 0.977 (G03/E5) | 0 | 0 | GECTI | 323 | 0.977 | 0 | GECTI | BILGI |
| V3-2 | P75 | G | X | 414 | 0.977 (G03/E5) | 0 | 0 | GECTI | 323 | 0.977 | 0 | GECTI | BILGI |
| V3-2 | P75 | W | A | - | - | - | - | URETILEMEDI (A girdisi yalniz G oturumu icin var) | - | - | - | URETILEMEDI | BILGI |
| V3-2 | P75 | W | X | 108 | 0.998 (W06/E8) | 0 | 0 | GECTI | 49 | 1.007 | 0 | GECTI | BILGI |
| V3-3 | P00 | G | A | 414 | 0.975 (G23/E14) | 0 | 9 | GECTI | 322 | 0.990 | 0 | GECTI | KARAR (A/P00) |
| V3-3 | P00 | G | X | 414 | 0.962 (G23/E14) | 0 | 13 | GECTI | 322 | 0.990 | 0 | GECTI | BILGI |
| V3-3 | P00 | W | A | - | - | - | - | URETILEMEDI (A girdisi yalniz G oturumu icin var) | - | - | - | URETILEMEDI | BILGI |
| V3-3 | P00 | W | X | 108 | 0.963 (W06/E8) | 0 | 4 | GECTI | 46 | 0.970 | 0 | GECTI | BILGI |
| V3-3 | P75 | G | A | 414 | 0.975 (G23/E14) | 0 | 9 | GECTI | 322 | 0.990 | 0 | GECTI | BILGI |
| V3-3 | P75 | G | X | 414 | 0.962 (G23/E14) | 0 | 13 | GECTI | 322 | 0.990 | 0 | GECTI | BILGI |
| V3-3 | P75 | W | A | - | - | - | - | URETILEMEDI (A girdisi yalniz G oturumu icin var) | - | - | - | URETILEMEDI | BILGI |
| V3-3 | P75 | W | X | 108 | 0.963 (W06/E8) | 0 | 4 | GECTI | 46 | 0.970 | 0 | GECTI | BILGI |
| V3-4 | P00 | G | A | 414 | 0.975 (G01/E5) | 0 | 14 | GECTI | 323 | 0.975 | 0 | GECTI | KARAR (A/P00) |
| V3-4 | P00 | G | X | 414 | 0.956 (G18/E5) | 0 | 18 | GECTI | 323 | 0.956 | 0 | GECTI | BILGI |
| V3-4 | P00 | W | A | - | - | - | - | URETILEMEDI (A girdisi yalniz G oturumu icin var) | - | - | - | URETILEMEDI | BILGI |
| V3-4 | P00 | W | X | 108 | 0.940 (W02/E6) | 1 | 2 | KALDI | 42 | 0.940 | 1 | KALDI | BILGI |
| V3-4 | P75 | G | A | 414 | 0.975 (G01/E5) | 0 | 14 | GECTI | 323 | 0.975 | 0 | GECTI | BILGI |
| V3-4 | P75 | G | X | 414 | 0.956 (G19/E5) | 0 | 18 | GECTI | 323 | 0.956 | 0 | GECTI | BILGI |
| V3-4 | P75 | W | A | - | - | - | - | URETILEMEDI (A girdisi yalniz G oturumu icin var) | - | - | - | URETILEMEDI | BILGI |
| V3-4 | P75 | W | X | 108 | 0.940 (W02/E6) | 1 | 2 | KALDI | 42 | 0.940 | 1 | KALDI | BILGI |
| V3-5 | P00 | G | A | 414 | 0.977 (G20/E5) | 0 | 0 | GECTI | 300 | 1.056 | 0 | GECTI | KARAR (A/P00) |
| V3-5 | P00 | G | X | 414 | 0.973 (G14/E14) | 0 | 6 | GECTI | 300 | 0.983 | 0 | GECTI | BILGI |
| V3-5 | P00 | W | A | - | - | - | - | URETILEMEDI (A girdisi yalniz G oturumu icin var) | - | - | - | URETILEMEDI | BILGI |
| V3-5 | P00 | W | X | 108 | 0.975 (W05/E17) | 0 | 1 | GECTI | 47 | 0.975 | 0 | GECTI | BILGI |
| V3-5 | P75 | G | A | 414 | 0.977 (G20/E5) | 0 | 0 | GECTI | 300 | 1.056 | 0 | GECTI | BILGI |
| V3-5 | P75 | G | X | 414 | 0.973 (G16/E14) | 0 | 6 | GECTI | 300 | 0.983 | 0 | GECTI | BILGI |
| V3-5 | P75 | W | A | - | - | - | - | URETILEMEDI (A girdisi yalniz G oturumu icin var) | - | - | - | URETILEMEDI | BILGI |
| V3-5 | P75 | W | X | 108 | 0.975 (W05/E17) | 0 | 1 | GECTI | 47 | 0.975 | 0 | GECTI | BILGI |

## Karar hucreleri (A/P00, G oturumu)

| Tasarim | CD2 min | CD2 durum | CD2b min | CD2b durum | CD2'de < 0,95 satir | ETABS kritik D/C |
|---|---|---|---|---|---|---|
| V3-1 | 0.977 | GECTI | 0.977 | GECTI | 0 | 0.6416 |
| V3-2 | 0.977 | GECTI | 0.977 | GECTI | 0 | 0.6043 |
| V3-3 | 0.975 | GECTI | 0.990 | GECTI | 0 | 0.5994 |
| V3-4 | 0.975 | GECTI | 0.975 | GECTI | 0 | 0.5627 |
| V3-5 | 0.977 | GECTI | 1.056 | GECTI | 0 | 0.6294 |

CD2 (A/P00/G) GECTI sayisi: 5/5; CD2b: 5/5. Bu sayilar tek basina 'program ETABS ile eslesti' demek degildir: CD3 dagilimi (V3_GATE_REPORT_POSTPROCESS bolum 2) ve satir bazli artik birlikte okunur.

## Sinirlar

- 'CD2 cozuldu' denmez (GATES_V5_DRAFT yasak listesi). KALDI hucreleri sebep gosterilmeden 'muafiyet nedeniyle' diye aciklanmaz.
- W oturumunda A (bayrak ACIK) program degeri girdisi yok; W icin yalniz X (muafiyetli, BILGI).
- P75 satirlari zorunlu esliktir (kolon D/C P00 ile ayni olmasi beklenir); karar hucresi degil.
