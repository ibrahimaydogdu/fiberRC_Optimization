
## Varyant V-A (ANA, uretim: Linear, lcs=0.7h=175)
| Kiris | Mexp | Mmodel | R=Mexp/Mmodel | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
|---|---|---|---|---|---|---|---|---|---|
| W750_MSR-1 | 176 | 166.89 | 1.0546 | +5.46 | 166.89 | 1.0546 | 44.0 | 0.01133 | False |
| W750_MSR-2 | 177 | 166.89 | 1.0605 | +6.05 | 166.89 | 1.0605 | 44.0 | 0.01133 | False |
| W1000_MSR-1 | 244 | 228.95 | 1.0657 | +6.57 | 228.95 | 1.0657 | 45.4 | 0.01089 | False |
| W1000_MSR-2 | 232 | 228.95 | 1.0133 | +1.33 | 228.95 | 1.0133 | 45.4 | 0.01089 | False |
| W750_FRC25-1 | 187 | 180.94 | 1.0335 | +3.35 | 165.94 | 1.1269 | 53.1 | 0.00886 | False |
| W750_FRC25-2 | 195 | 180.94 | 1.0777 | +7.77 | 165.94 | 1.1751 | 53.1 | 0.00886 | False |
| W750_FRC35-1 | 189 | 183.32 | 1.0310 | +3.10 | 165.49 | 1.1421 | 55.6 | 0.00834 | False |
| W750_FRC35-2 | 194 | 183.32 | 1.0583 | +5.83 | 165.49 | 1.1723 | 55.6 | 0.00834 | False |
| W1000_FRC25-1 | 262 | 247.52 | 1.0585 | +5.85 | 227.61 | 1.1511 | 54.6 | 0.00854 | False |
| W1000_FRC25-2 | 257 | 247.52 | 1.0383 | +3.83 | 227.61 | 1.1291 | 54.6 | 0.00854 | False |
| W1000_FRC35-1 | 257 | 250.60 | 1.0256 | +2.56 | 226.95 | 1.1324 | 57.0 | 0.00805 | False |
| W1000_FRC35-2 | 272 | 250.60 | 1.0854 | +8.54 | 226.95 | 1.1985 | 57.0 | 0.00805 | False |

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GECTI** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0256, maks 1.0854 -> **GECTI** (8/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0510 -> **KALDI**
- **G1c** (CoV <= %5): SD 0.0224, CoV %2.13 -> **GECTI**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0510 vs 0.1534 -> **GECTI**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 14.05 | 0.969 | 8.22 | 8.42 | GECTI |
  | W750 FRC35 | 15.00 | 16.42 | 1.095 | 8.50 | 9.84 | GECTI |
  | W1000 FRC25 | 21.50 | 18.57 | 0.864 | 9.03 | 8.11 | GECTI |
  | W1000 FRC35 | 26.50 | 21.64 | 0.817 | 11.13 | 9.45 | GECTI |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GECTI** (4/4); birlesik oran 0.912 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0510 - 1.0485| = 0.0025 -> **GECTI**
- **G2 (a ve b)**: **GECTI**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0510 (+5.10 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

  Cift ortalamasi R (dis hakem tablosu karsilastirmasi icin):
  - W750_MSR: Mexp ort 176.5, Mmodel ort 166.89, oran 1.0576
  - W750_FRC25: Mexp ort 191.0, Mmodel ort 180.94, oran 1.0556
  - W750_FRC35: Mexp ort 191.5, Mmodel ort 183.32, oran 1.0446
  - W1000_MSR: Mexp ort 238.0, Mmodel ort 228.95, oran 1.0395
  - W1000_FRC25: Mexp ort 259.5, Mmodel ort 247.52, oran 1.0484
  - W1000_FRC35: Mexp ort 264.5, Mmodel ort 250.60, oran 1.0555

## Varyant V-lcs100
| Kiris | Mexp | Mmodel | R=Mexp/Mmodel | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
|---|---|---|---|---|---|---|---|---|---|
| W750_MSR-1 | 176 | 166.89 | 1.0546 | +5.46 | 166.89 | 1.0546 | 44.0 | 0.01133 | False |
| W750_MSR-2 | 177 | 166.89 | 1.0605 | +6.05 | 166.89 | 1.0605 | 44.0 | 0.01133 | False |
| W1000_MSR-1 | 244 | 228.95 | 1.0657 | +6.57 | 228.95 | 1.0657 | 45.4 | 0.01089 | False |
| W1000_MSR-2 | 232 | 228.95 | 1.0133 | +1.33 | 228.95 | 1.0133 | 45.4 | 0.01089 | False |
| W750_FRC25-1 | 187 | 182.25 | 1.0260 | +2.60 | 165.94 | 1.1269 | 53.6 | 0.00875 | False |
| W750_FRC25-2 | 195 | 182.25 | 1.0699 | +6.99 | 165.94 | 1.1751 | 53.6 | 0.00875 | False |
| W750_FRC35-1 | 189 | 184.57 | 1.0240 | +2.40 | 165.49 | 1.1421 | 56.0 | 0.00825 | False |
| W750_FRC35-2 | 194 | 184.57 | 1.0511 | +5.11 | 165.49 | 1.1723 | 56.0 | 0.00825 | False |
| W1000_FRC25-1 | 262 | 249.19 | 1.0514 | +5.14 | 227.61 | 1.1511 | 55.0 | 0.00845 | False |
| W1000_FRC25-2 | 257 | 249.19 | 1.0313 | +3.13 | 227.61 | 1.1291 | 55.0 | 0.00845 | False |
| W1000_FRC35-1 | 257 | 252.19 | 1.0191 | +1.91 | 226.95 | 1.1324 | 57.4 | 0.00797 | False |
| W1000_FRC35-2 | 272 | 252.19 | 1.0785 | +7.85 | 226.95 | 1.1985 | 57.4 | 0.00797 | False |

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GECTI** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0191, maks 1.0785 -> **GECTI** (8/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0439 -> **GECTI**
- **G1c** (CoV <= %5): SD 0.0223, CoV %2.13 -> **GECTI**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0439 vs 0.1534 -> **GECTI**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 15.36 | 1.059 | 8.22 | 9.20 | GECTI |
  | W750 FRC35 | 15.00 | 17.68 | 1.179 | 8.50 | 10.59 | GECTI |
  | W1000 FRC25 | 21.50 | 20.24 | 0.941 | 9.03 | 8.84 | GECTI |
  | W1000 FRC35 | 26.50 | 23.24 | 0.877 | 11.13 | 10.15 | GECTI |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GECTI** (4/4); birlesik oran 0.987 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0439 - 1.0485| = 0.0046 -> **GECTI**
- **G2 (a ve b)**: **GECTI**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0439 (+4.39 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

  Cift ortalamasi R (dis hakem tablosu karsilastirmasi icin):
  - W750_MSR: Mexp ort 176.5, Mmodel ort 166.89, oran 1.0576
  - W750_FRC25: Mexp ort 191.0, Mmodel ort 182.25, oran 1.0480
  - W750_FRC35: Mexp ort 191.5, Mmodel ort 184.57, oran 1.0375
  - W1000_MSR: Mexp ort 238.0, Mmodel ort 228.95, oran 1.0395
  - W1000_FRC25: Mexp ort 259.5, Mmodel ort 249.19, oran 1.0414
  - W1000_FRC35: Mexp ort 264.5, Mmodel ort 252.19, oran 1.0488

## Varyant V-lcs200
| Kiris | Mexp | Mmodel | R=Mexp/Mmodel | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
|---|---|---|---|---|---|---|---|---|---|
| W750_MSR-1 | 176 | 166.89 | 1.0546 | +5.46 | 166.89 | 1.0546 | 44.0 | 0.01133 | True |
| W750_MSR-2 | 177 | 166.89 | 1.0605 | +6.05 | 166.89 | 1.0605 | 44.0 | 0.01133 | True |
| W1000_MSR-1 | 244 | 228.95 | 1.0657 | +6.57 | 228.95 | 1.0657 | 45.4 | 0.01089 | True |
| W1000_MSR-2 | 232 | 228.95 | 1.0133 | +1.33 | 228.95 | 1.0133 | 45.4 | 0.01089 | True |
| W750_FRC25-1 | 187 | 180.49 | 1.0360 | +3.60 | 165.94 | 1.1269 | 53.0 | 0.00889 | False |
| W750_FRC25-2 | 195 | 180.49 | 1.0804 | +8.04 | 165.94 | 1.1751 | 53.0 | 0.00889 | False |
| W750_FRC35-1 | 189 | 182.89 | 1.0334 | +3.34 | 165.49 | 1.1421 | 55.4 | 0.00837 | False |
| W750_FRC35-2 | 194 | 182.89 | 1.0607 | +6.07 | 165.49 | 1.1723 | 55.4 | 0.00837 | False |
| W1000_FRC25-1 | 262 | 246.95 | 1.0609 | +6.09 | 227.61 | 1.1511 | 54.4 | 0.00858 | False |
| W1000_FRC25-2 | 257 | 246.95 | 1.0407 | +4.07 | 227.61 | 1.1291 | 54.4 | 0.00858 | False |
| W1000_FRC35-1 | 257 | 250.05 | 1.0278 | +2.78 | 226.95 | 1.1324 | 56.9 | 0.00808 | False |
| W1000_FRC35-2 | 272 | 250.05 | 1.0878 | +8.78 | 226.95 | 1.1985 | 56.9 | 0.00808 | False |

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GECTI** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0278, maks 1.0878 -> **GECTI** (8/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0535 -> **KALDI**
- **G1c** (CoV <= %5): SD 0.0225, CoV %2.13 -> **GECTI**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0535 vs 0.1534 -> **GECTI**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 13.60 | 0.938 | 8.22 | 8.15 | GECTI |
  | W750 FRC35 | 15.00 | 16.00 | 1.067 | 8.50 | 9.59 | GECTI |
  | W1000 FRC25 | 21.50 | 18.00 | 0.837 | 9.03 | 7.86 | GECTI |
  | W1000 FRC35 | 26.50 | 21.10 | 0.796 | 11.13 | 9.22 | GECTI |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GECTI** (4/4); birlesik oran 0.886 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0535 - 1.0485| = 0.0049 -> **GECTI**
- **G2 (a ve b)**: **GECTI**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0535 (+5.35 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

  Cift ortalamasi R (dis hakem tablosu karsilastirmasi icin):
  - W750_MSR: Mexp ort 176.5, Mmodel ort 166.89, oran 1.0576
  - W750_FRC25: Mexp ort 191.0, Mmodel ort 180.49, oran 1.0582
  - W750_FRC35: Mexp ort 191.5, Mmodel ort 182.89, oran 1.0471
  - W1000_MSR: Mexp ort 238.0, Mmodel ort 228.95, oran 1.0395
  - W1000_FRC25: Mexp ort 259.5, Mmodel ort 246.95, oran 1.0508
  - W1000_FRC35: Mexp ort 264.5, Mmodel ort 250.05, oran 1.0578

## Varyant V-RP (rijit-plastik)
| Kiris | Mexp | Mmodel | R=Mexp/Mmodel | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
|---|---|---|---|---|---|---|---|---|---|
| W750_MSR-1 | 176 | 166.89 | 1.0546 | +5.46 | 166.89 | 1.0546 | 44.0 | 0.01133 | False |
| W750_MSR-2 | 177 | 166.89 | 1.0605 | +6.05 | 166.89 | 1.0605 | 44.0 | 0.01133 | False |
| W1000_MSR-1 | 244 | 228.95 | 1.0657 | +6.57 | 228.95 | 1.0657 | 45.4 | 0.01089 | False |
| W1000_MSR-2 | 232 | 228.95 | 1.0133 | +1.33 | 228.95 | 1.0133 | 45.4 | 0.01089 | False |
| W750_FRC25-1 | 187 | 179.31 | 1.0429 | +4.29 | 165.94 | 1.1269 | 52.1 | 0.00910 | False |
| W750_FRC25-2 | 195 | 179.31 | 1.0875 | +8.75 | 165.94 | 1.1751 | 52.1 | 0.00910 | False |
| W750_FRC35-1 | 189 | 181.42 | 1.0418 | +4.18 | 165.49 | 1.1421 | 54.3 | 0.00860 | False |
| W750_FRC35-2 | 194 | 181.42 | 1.0694 | +6.94 | 165.49 | 1.1723 | 54.3 | 0.00860 | False |
| W1000_FRC25-1 | 262 | 245.24 | 1.0683 | +6.83 | 227.61 | 1.1511 | 53.5 | 0.00878 | False |
| W1000_FRC25-2 | 257 | 245.24 | 1.0480 | +4.80 | 227.61 | 1.1291 | 53.5 | 0.00878 | False |
| W1000_FRC35-1 | 257 | 247.96 | 1.0365 | +3.65 | 226.95 | 1.1324 | 55.8 | 0.00830 | False |
| W1000_FRC35-2 | 272 | 247.96 | 1.0970 | +9.70 | 226.95 | 1.1985 | 55.8 | 0.00830 | False |

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GECTI** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0365, maks 1.0970 -> **GECTI** (8/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0614 -> **KALDI**
- **G1c** (CoV <= %5): SD 0.0226, CoV %2.13 -> **GECTI**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0614 vs 0.1534 -> **GECTI**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 12.42 | 0.856 | 8.22 | 7.44 | GECTI |
  | W750 FRC35 | 15.00 | 14.52 | 0.968 | 8.50 | 8.70 | GECTI |
  | W1000 FRC25 | 21.50 | 16.29 | 0.757 | 9.03 | 7.11 | GECTI |
  | W1000 FRC35 | 26.50 | 19.00 | 0.717 | 11.13 | 8.30 | GECTI |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GECTI** (4/4); birlesik oran 0.803 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0614 - 1.0485| = 0.0129 -> **GECTI**
- **G2 (a ve b)**: **GECTI**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0614 (+6.14 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

  Cift ortalamasi R (dis hakem tablosu karsilastirmasi icin):
  - W750_MSR: Mexp ort 176.5, Mmodel ort 166.89, oran 1.0576
  - W750_FRC25: Mexp ort 191.0, Mmodel ort 179.31, oran 1.0652
  - W750_FRC35: Mexp ort 191.5, Mmodel ort 181.42, oran 1.0556
  - W1000_MSR: Mexp ort 238.0, Mmodel ort 228.95, oran 1.0395
  - W1000_FRC25: Mexp ort 259.5, Mmodel ort 245.24, oran 1.0581
  - W1000_FRC35: Mexp ort 264.5, Mmodel ort 247.96, oran 1.0667