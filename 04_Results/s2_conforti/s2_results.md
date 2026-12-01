
## Varyant V-A (ANA, uretim: Linear, lcs=0.7h=175)
| Kiris | Mexp | Mmodel | R=Mexp/Mmodel | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
|---|---|---|---|---|---|---|---|---|---|
| W750_MSR-1 | 176 | 166.89 | 1.0546 | +5.46 | 166.89 | 1.0546 | 44.0 | 0.01133 | False |
| W750_MSR-2 | 177 | 166.89 | 1.0605 | +6.05 | 166.89 | 1.0605 | 44.0 | 0.01133 | False |
| W1000_MSR-1 | 244 | 228.95 | 1.0657 | +6.57 | 228.95 | 1.0657 | 45.4 | 0.01089 | False |
| W1000_MSR-2 | 232 | 228.95 | 1.0133 | +1.33 | 228.95 | 1.0133 | 45.4 | 0.01089 | False |
| W750_FRC25-1 | 187 | 184.72 | 1.0123 | +1.23 | 165.94 | 1.1269 | 55.0 | 0.00846 | False |
| W750_FRC25-2 | 195 | 184.72 | 1.0557 | +5.57 | 165.94 | 1.1751 | 55.0 | 0.00846 | False |
| W750_FRC35-1 | 189 | 187.76 | 1.0066 | +0.66 | 165.49 | 1.1421 | 57.7 | 0.00791 | False |
| W750_FRC35-2 | 194 | 187.76 | 1.0332 | +3.32 | 165.49 | 1.1723 | 57.7 | 0.00791 | False |
| W1000_FRC25-1 | 262 | 252.53 | 1.0375 | +3.75 | 227.61 | 1.1511 | 56.4 | 0.00817 | False |
| W1000_FRC25-2 | 257 | 252.53 | 1.0177 | +1.77 | 227.61 | 1.1291 | 56.4 | 0.00817 | False |
| W1000_FRC35-1 | 257 | 256.47 | 1.0021 | +0.21 | 226.95 | 1.1324 | 59.2 | 0.00765 | False |
| W1000_FRC35-2 | 272 | 256.47 | 1.0605 | +6.05 | 226.95 | 1.1985 | 59.2 | 0.00765 | False |

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GECTI** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0021, maks 1.0605 -> **GECTI** (8/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0282 -> **GECTI**
- **G1c** (CoV <= %5): SD 0.0221, CoV %2.15 -> **GECTI**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0282 vs 0.1534 -> **GECTI**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 17.82 | 1.229 | 8.22 | 10.68 | GECTI |
  | W750 FRC35 | 15.00 | 20.87 | 1.391 | 8.50 | 12.50 | GECTI |
  | W1000 FRC25 | 21.50 | 23.57 | 1.096 | 9.03 | 10.30 | GECTI |
  | W1000 FRC35 | 26.50 | 27.52 | 1.038 | 11.13 | 12.02 | GECTI |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GECTI** (4/4); birlesik oran 1.158 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0282 - 1.0485| = 0.0203 -> **GECTI**
- **G2 (a ve b)**: **GECTI**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0282 (+2.82 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

  Cift ortalamasi R (dis hakem tablosu karsilastirmasi icin):
  - W750_MSR: Mexp ort 176.5, Mmodel ort 166.89, oran 1.0576
  - W750_FRC25: Mexp ort 191.0, Mmodel ort 184.72, oran 1.0340
  - W750_FRC35: Mexp ort 191.5, Mmodel ort 187.76, oran 1.0199
  - W1000_MSR: Mexp ort 238.0, Mmodel ort 228.95, oran 1.0395
  - W1000_FRC25: Mexp ort 259.5, Mmodel ort 252.53, oran 1.0276
  - W1000_FRC35: Mexp ort 264.5, Mmodel ort 256.47, oran 1.0313

## Varyant V-lcs100
| Kiris | Mexp | Mmodel | R=Mexp/Mmodel | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
|---|---|---|---|---|---|---|---|---|---|
| W750_MSR-1 | 176 | 166.89 | 1.0546 | +5.46 | 166.89 | 1.0546 | 44.0 | 0.01133 | False |
| W750_MSR-2 | 177 | 166.89 | 1.0605 | +6.05 | 166.89 | 1.0605 | 44.0 | 0.01133 | False |
| W1000_MSR-1 | 244 | 228.95 | 1.0657 | +6.57 | 228.95 | 1.0657 | 45.4 | 0.01089 | False |
| W1000_MSR-2 | 232 | 228.95 | 1.0133 | +1.33 | 228.95 | 1.0133 | 45.4 | 0.01089 | False |
| W750_FRC25-1 | 187 | 186.27 | 1.0039 | +0.39 | 165.94 | 1.1269 | 55.5 | 0.00835 | False |
| W750_FRC25-2 | 195 | 186.27 | 1.0469 | +4.69 | 165.94 | 1.1751 | 55.5 | 0.00835 | False |
| W750_FRC35-1 | 189 | 189.23 | 0.9988 | -0.12 | 165.49 | 1.1421 | 58.3 | 0.00781 | False |
| W750_FRC35-2 | 194 | 189.23 | 1.0252 | +2.52 | 165.49 | 1.1723 | 58.3 | 0.00781 | False |
| W1000_FRC25-1 | 262 | 254.50 | 1.0295 | +2.95 | 227.61 | 1.1511 | 56.9 | 0.00807 | False |
| W1000_FRC25-2 | 257 | 254.50 | 1.0098 | +0.98 | 227.61 | 1.1291 | 56.9 | 0.00807 | False |
| W1000_FRC35-1 | 257 | 258.34 | 0.9948 | -0.52 | 226.95 | 1.1324 | 59.7 | 0.00756 | False |
| W1000_FRC35-2 | 272 | 258.34 | 1.0529 | +5.29 | 226.95 | 1.1985 | 59.7 | 0.00756 | False |

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GECTI** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 0.9948, maks 1.0529 -> **GECTI** (8/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0202 -> **GECTI**
- **G1c** (CoV <= %5): SD 0.0219, CoV %2.15 -> **GECTI**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0218 vs 0.1534 -> **GECTI**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 19.38 | 1.336 | 8.22 | 11.61 | GECTI |
  | W750 FRC35 | 15.00 | 22.34 | 1.489 | 8.50 | 13.38 | GECTI |
  | W1000 FRC25 | 21.50 | 25.55 | 1.188 | 9.03 | 11.16 | GECTI |
  | W1000 FRC35 | 26.50 | 29.39 | 1.109 | 11.13 | 12.84 | GECTI |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GECTI** (4/4); birlesik oran 1.247 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0202 - 1.0485| = 0.0283 -> **GECTI**
- **G2 (a ve b)**: **GECTI**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0202 (+2.02 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

  Cift ortalamasi R (dis hakem tablosu karsilastirmasi icin):
  - W750_MSR: Mexp ort 176.5, Mmodel ort 166.89, oran 1.0576
  - W750_FRC25: Mexp ort 191.0, Mmodel ort 186.27, oran 1.0254
  - W750_FRC35: Mexp ort 191.5, Mmodel ort 189.23, oran 1.0120
  - W1000_MSR: Mexp ort 238.0, Mmodel ort 228.95, oran 1.0395
  - W1000_FRC25: Mexp ort 259.5, Mmodel ort 254.50, oran 1.0196
  - W1000_FRC35: Mexp ort 264.5, Mmodel ort 258.34, oran 1.0238

## Varyant V-lcs200
| Kiris | Mexp | Mmodel | R=Mexp/Mmodel | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
|---|---|---|---|---|---|---|---|---|---|
| W750_MSR-1 | 176 | 166.89 | 1.0546 | +5.46 | 166.89 | 1.0546 | 44.0 | 0.01133 | True |
| W750_MSR-2 | 177 | 166.89 | 1.0605 | +6.05 | 166.89 | 1.0605 | 44.0 | 0.01133 | True |
| W1000_MSR-1 | 244 | 228.95 | 1.0657 | +6.57 | 228.95 | 1.0657 | 45.4 | 0.01089 | True |
| W1000_MSR-2 | 232 | 228.95 | 1.0133 | +1.33 | 228.95 | 1.0133 | 45.4 | 0.01089 | True |
| W750_FRC25-1 | 187 | 184.19 | 1.0153 | +1.53 | 165.94 | 1.1269 | 54.8 | 0.00850 | False |
| W750_FRC25-2 | 195 | 184.19 | 1.0587 | +5.87 | 165.94 | 1.1751 | 54.8 | 0.00850 | False |
| W750_FRC35-1 | 189 | 187.26 | 1.0093 | +0.93 | 165.49 | 1.1421 | 57.5 | 0.00795 | False |
| W750_FRC35-2 | 194 | 187.26 | 1.0360 | +3.60 | 165.49 | 1.1723 | 57.5 | 0.00795 | False |
| W1000_FRC25-1 | 262 | 251.85 | 1.0403 | +4.03 | 227.61 | 1.1511 | 56.2 | 0.00821 | False |
| W1000_FRC25-2 | 257 | 251.85 | 1.0204 | +2.04 | 227.61 | 1.1291 | 56.2 | 0.00821 | False |
| W1000_FRC35-1 | 257 | 255.84 | 1.0046 | +0.46 | 226.95 | 1.1324 | 59.0 | 0.00768 | False |
| W1000_FRC35-2 | 272 | 255.84 | 1.0632 | +6.32 | 226.95 | 1.1985 | 59.0 | 0.00768 | False |

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GECTI** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0046, maks 1.0632 -> **GECTI** (8/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0310 -> **GECTI**
- **G1c** (CoV <= %5): SD 0.0222, CoV %2.15 -> **GECTI**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0310 vs 0.1534 -> **GECTI**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 17.30 | 1.193 | 8.22 | 10.36 | GECTI |
  | W750 FRC35 | 15.00 | 20.37 | 1.358 | 8.50 | 12.20 | GECTI |
  | W1000 FRC25 | 21.50 | 22.90 | 1.065 | 9.03 | 10.00 | GECTI |
  | W1000 FRC35 | 26.50 | 26.88 | 1.014 | 11.13 | 11.74 | GECTI |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GECTI** (4/4); birlesik oran 1.128 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0310 - 1.0485| = 0.0176 -> **GECTI**
- **G2 (a ve b)**: **GECTI**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0310 (+3.10 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

  Cift ortalamasi R (dis hakem tablosu karsilastirmasi icin):
  - W750_MSR: Mexp ort 176.5, Mmodel ort 166.89, oran 1.0576
  - W750_FRC25: Mexp ort 191.0, Mmodel ort 184.19, oran 1.0370
  - W750_FRC35: Mexp ort 191.5, Mmodel ort 187.26, oran 1.0226
  - W1000_MSR: Mexp ort 238.0, Mmodel ort 228.95, oran 1.0395
  - W1000_FRC25: Mexp ort 259.5, Mmodel ort 251.85, oran 1.0304
  - W1000_FRC35: Mexp ort 264.5, Mmodel ort 255.84, oran 1.0339

## Varyant V-RP (rijit-plastik)
| Kiris | Mexp | Mmodel | R=Mexp/Mmodel | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
|---|---|---|---|---|---|---|---|---|---|
| W750_MSR-1 | 176 | 166.89 | 1.0546 | +5.46 | 166.89 | 1.0546 | 44.0 | 0.01133 | False |
| W750_MSR-2 | 177 | 166.89 | 1.0605 | +6.05 | 166.89 | 1.0605 | 44.0 | 0.01133 | False |
| W1000_MSR-1 | 244 | 228.95 | 1.0657 | +6.57 | 228.95 | 1.0657 | 45.4 | 0.01089 | False |
| W1000_MSR-2 | 232 | 228.95 | 1.0133 | +1.33 | 228.95 | 1.0133 | 45.4 | 0.01089 | False |
| W750_FRC25-1 | 187 | 182.55 | 1.0244 | +2.44 | 165.94 | 1.1269 | 53.6 | 0.00876 | False |
| W750_FRC25-2 | 195 | 182.55 | 1.0682 | +6.82 | 165.94 | 1.1751 | 53.6 | 0.00876 | False |
| W750_FRC35-1 | 189 | 185.25 | 1.0203 | +2.03 | 165.49 | 1.1421 | 56.2 | 0.00822 | False |
| W750_FRC35-2 | 194 | 185.25 | 1.0473 | +4.73 | 165.49 | 1.1723 | 56.2 | 0.00822 | False |
| W1000_FRC25-1 | 262 | 249.51 | 1.0500 | +5.00 | 227.61 | 1.1511 | 55.0 | 0.00846 | False |
| W1000_FRC25-2 | 257 | 249.51 | 1.0300 | +3.00 | 227.61 | 1.1291 | 55.0 | 0.00846 | False |
| W1000_FRC35-1 | 257 | 253.01 | 1.0158 | +1.58 | 226.95 | 1.1324 | 57.6 | 0.00794 | False |
| W1000_FRC35-2 | 272 | 253.01 | 1.0751 | +7.51 | 226.95 | 1.1985 | 57.6 | 0.00794 | False |

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GECTI** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0158, maks 1.0751 -> **GECTI** (8/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0414 -> **GECTI**
- **G1c** (CoV <= %5): SD 0.0223, CoV %2.14 -> **GECTI**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0414 vs 0.1534 -> **GECTI**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 15.66 | 1.080 | 8.22 | 9.38 | GECTI |
  | W750 FRC35 | 15.00 | 18.35 | 1.223 | 8.50 | 11.00 | GECTI |
  | W1000 FRC25 | 21.50 | 20.56 | 0.956 | 9.03 | 8.98 | GECTI |
  | W1000 FRC35 | 26.50 | 24.06 | 0.908 | 11.13 | 10.51 | GECTI |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GECTI** (4/4); birlesik oran 1.015 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0414 - 1.0485| = 0.0072 -> **GECTI**
- **G2 (a ve b)**: **GECTI**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0414 (+4.14 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

  Cift ortalamasi R (dis hakem tablosu karsilastirmasi icin):
  - W750_MSR: Mexp ort 176.5, Mmodel ort 166.89, oran 1.0576
  - W750_FRC25: Mexp ort 191.0, Mmodel ort 182.55, oran 1.0463
  - W750_FRC35: Mexp ort 191.5, Mmodel ort 185.25, oran 1.0338
  - W1000_MSR: Mexp ort 238.0, Mmodel ort 228.95, oran 1.0395
  - W1000_FRC25: Mexp ort 259.5, Mmodel ort 249.51, oran 1.0400
  - W1000_FRC35: Mexp ort 264.5, Mmodel ort 253.01, oran 1.0454