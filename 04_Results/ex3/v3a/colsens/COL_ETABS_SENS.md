# V3a (4): ETABS kolon ratio duyarliligi (mid; PatLLF 0; ETABS 22.6.0.4035; tek tasarim, 2 kolon; genellenmez)

Etiket: ETABS-DOGRUDAN (PMM Envelope ratio, 3 hane), FEM (program D/C ayni (P, M) icin), HESAP (oranlar). Program eslemesi (ÇIKARIM): ETABS cover c <-> programda bar merkezi d' = c + 20 mm (40 -> 60); ETABS cover tanimi dogrudan okunmadi. Beklenen: P, M, M degismez (talep rebardan bagimsiz).

| kolon | uc | varyant | ETABS P (kN) | MMajor | MMinor | ETABS ratio | program D/C (esleme) | program/ETABS | ETABS ratio / taban |
|---|---|---|---|---|---|---|---|---|---|
| E17 | Top | taban (cover 40, N=4) | 152.868 | 3.915 | -36.171 | 0.46500 | 0.4801 | 1.033 | 1.000 |
| E17 | Bottom | taban (cover 40, N=4) | 162.318 | -4.172 | 37.118 | 0.47700 | 0.4874 | 1.022 | 1.000 |
| E15 | Top | taban (cover 40, N=4) | 140.228 | -52.600 | -3.574 | 0.74000 | 0.7909 | 1.069 | 1.000 |
| E15 | Bottom | taban (cover 40, N=4) | 149.678 | 58.334 | 3.829 | 0.83000 | 0.8846 | 1.066 | 1.000 |
| E17 | Top | cover 30 | 152.868 | 3.915 | -36.171 | 0.42300 | 0.4502 | 1.064 | 0.910 |
| E17 | Bottom | cover 30 | 162.318 | -4.172 | 37.118 | 0.43500 | 0.4567 | 1.050 | 0.912 |
| E17 | Top | cover 50 | 152.868 | 3.915 | -36.171 | 0.50700 | 0.5083 | 1.003 | 1.090 |
| E17 | Bottom | cover 50 | 162.318 | -4.172 | 37.118 | 0.52000 | 0.5224 | 1.005 | 1.090 |
| E17 | Top | N=8 (3+3 yuzlu) | 152.868 | 3.915 | -36.171 | 0.40000 | 0.4052 | 1.013 | 0.860 |
| E17 | Bottom | N=8 (3+3 yuzlu) | 162.318 | -4.172 | 37.118 | 0.41300 | 0.4186 | 1.014 | 0.866 |
| E15 | Top | cover 30 | 140.228 | -52.600 | -3.574 | 0.70200 | 0.7517 | 1.071 | 0.949 |
| E15 | Bottom | cover 30 | 149.678 | 58.334 | 3.829 | 0.78900 | 0.8416 | 1.067 | 0.951 |
| E15 | Top | cover 50 | 140.228 | -52.600 | -3.574 | 0.77300 | 0.8259 | 1.068 | 1.045 |
| E15 | Bottom | cover 50 | 149.678 | 58.334 | 3.829 | 0.86700 | 0.9228 | 1.064 | 1.045 |
| E15 | Top | N=8 (3+3 yuzlu) | 140.228 | -52.600 | -3.574 | 0.55200 | 0.5530 | 1.002 | 0.746 |
| E15 | Bottom | N=8 (3+3 yuzlu) | 149.678 | 58.334 | 3.829 | 0.61200 | 0.6110 | 0.998 | 0.737 |

Okuma (yorumsuz): ETABS ratio'nun cover ile degisim hizi (ETABS ratio / taban) ile programin d' ile degisim hizi karsilastirilir; program/ETABS oraninin cover degisince sabit kalmasi (≈ 1,02-1,07) farkin d' secimi kaynakli olmadigina isaret eder (ÇIKARIM; N = 8 ayni sorgu). Hicbiri "kapasite farki cozuldu" DEGILDIR.
