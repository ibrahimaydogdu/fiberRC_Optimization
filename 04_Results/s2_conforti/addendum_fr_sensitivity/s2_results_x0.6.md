
## Varyant V-A (ANA, uretim: Linear, lcs=0.7h=175)
| Kiris | Mexp | Mmodel | R=Mexp/Mmodel | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
|---|---|---|---|---|---|---|---|---|---|
| W750_MSR-1 | 176 | 166.89 | 1.0546 | +5.46 | 166.89 | 1.0546 | 44.0 | 0.01133 | False |
| W750_MSR-2 | 177 | 166.89 | 1.0605 | +6.05 | 166.89 | 1.0605 | 44.0 | 0.01133 | False |
| W1000_MSR-1 | 244 | 228.95 | 1.0657 | +6.57 | 228.95 | 1.0657 | 45.4 | 0.01089 | False |
| W1000_MSR-2 | 232 | 228.95 | 1.0133 | +1.33 | 228.95 | 1.0133 | 45.4 | 0.01089 | False |
| W750_FRC25-1 | 187 | 177.16 | 1.0555 | +5.55 | 165.94 | 1.1269 | 51.3 | 0.00928 | False |
| W750_FRC25-2 | 195 | 177.16 | 1.1007 | +10.07 | 165.94 | 1.1751 | 51.3 | 0.00928 | False |
| W750_FRC35-1 | 189 | 178.86 | 1.0567 | +5.67 | 165.49 | 1.1421 | 53.4 | 0.00880 | False |
| W750_FRC35-2 | 194 | 178.86 | 1.0847 | +8.47 | 165.49 | 1.1723 | 53.4 | 0.00880 | False |
| W1000_FRC25-1 | 262 | 242.52 | 1.0803 | +8.03 | 227.61 | 1.1511 | 52.8 | 0.00894 | False |
| W1000_FRC25-2 | 257 | 242.52 | 1.0597 | +5.97 | 227.61 | 1.1291 | 52.8 | 0.00894 | False |
| W1000_FRC35-1 | 257 | 244.69 | 1.0503 | +5.03 | 226.95 | 1.1324 | 54.8 | 0.00849 | False |
| W1000_FRC35-2 | 272 | 244.69 | 1.1116 | +11.16 | 226.95 | 1.1985 | 54.8 | 0.00849 | False |

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GECTI** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0503, maks 1.1116 -> **KALDI** (6/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0749 -> **KALDI**
- **G1c** (CoV <= %5): SD 0.0229, CoV %2.13 -> **GECTI**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0749 vs 0.1534 -> **GECTI**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 10.27 | 0.708 | 8.22 | 6.15 | GECTI |
  | W750 FRC35 | 15.00 | 11.96 | 0.798 | 8.50 | 7.17 | GECTI |
  | W1000 FRC25 | 21.50 | 13.56 | 0.631 | 9.03 | 5.92 | GECTI |
  | W1000 FRC35 | 26.50 | 15.74 | 0.594 | 11.13 | 6.87 | GECTI |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GECTI** (4/4); birlesik oran 0.665 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0749 - 1.0485| = 0.0264 -> **GECTI**
- **G2 (a ve b)**: **GECTI**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0749 (+7.49 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

  Cift ortalamasi R (dis hakem tablosu karsilastirmasi icin):
  - W750_MSR: Mexp ort 176.5, Mmodel ort 166.89, oran 1.0576
  - W750_FRC25: Mexp ort 191.0, Mmodel ort 177.16, oran 1.0781
  - W750_FRC35: Mexp ort 191.5, Mmodel ort 178.86, oran 1.0707
  - W1000_MSR: Mexp ort 238.0, Mmodel ort 228.95, oran 1.0395
  - W1000_FRC25: Mexp ort 259.5, Mmodel ort 242.52, oran 1.0700
  - W1000_FRC35: Mexp ort 264.5, Mmodel ort 244.69, oran 1.0809

## Varyant V-lcs100
| Kiris | Mexp | Mmodel | R=Mexp/Mmodel | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
|---|---|---|---|---|---|---|---|---|---|
| W750_MSR-1 | 176 | 166.89 | 1.0546 | +5.46 | 166.89 | 1.0546 | 44.0 | 0.01133 | False |
| W750_MSR-2 | 177 | 166.89 | 1.0605 | +6.05 | 166.89 | 1.0605 | 44.0 | 0.01133 | False |
| W1000_MSR-1 | 244 | 228.95 | 1.0657 | +6.57 | 228.95 | 1.0657 | 45.4 | 0.01089 | False |
| W1000_MSR-2 | 232 | 228.95 | 1.0133 | +1.33 | 228.95 | 1.0133 | 45.4 | 0.01089 | False |
| W750_FRC25-1 | 187 | 178.21 | 1.0493 | +4.93 | 165.94 | 1.1269 | 51.7 | 0.00919 | False |
| W750_FRC25-2 | 195 | 178.21 | 1.0942 | +9.42 | 165.94 | 1.1751 | 51.7 | 0.00919 | False |
| W750_FRC35-1 | 189 | 179.87 | 1.0508 | +5.08 | 165.49 | 1.1421 | 53.7 | 0.00872 | False |
| W750_FRC35-2 | 194 | 179.87 | 1.0786 | +7.86 | 165.49 | 1.1723 | 53.7 | 0.00872 | False |
| W1000_FRC25-1 | 262 | 243.84 | 1.0745 | +7.45 | 227.61 | 1.1511 | 53.1 | 0.00886 | False |
| W1000_FRC25-2 | 257 | 243.84 | 1.0540 | +5.40 | 227.61 | 1.1291 | 53.1 | 0.00886 | False |
| W1000_FRC35-1 | 257 | 245.97 | 1.0448 | +4.48 | 226.95 | 1.1324 | 55.2 | 0.00842 | False |
| W1000_FRC35-2 | 272 | 245.97 | 1.1058 | +10.58 | 226.95 | 1.1985 | 55.2 | 0.00842 | False |

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GECTI** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0448, maks 1.1058 -> **KALDI** (7/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0690 -> **KALDI**
- **G1c** (CoV <= %5): SD 0.0228, CoV %2.13 -> **GECTI**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0690 vs 0.1534 -> **GECTI**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 11.31 | 0.780 | 8.22 | 6.78 | GECTI |
  | W750 FRC35 | 15.00 | 12.97 | 0.865 | 8.50 | 7.77 | GECTI |
  | W1000 FRC25 | 21.50 | 14.89 | 0.693 | 9.03 | 6.50 | GECTI |
  | W1000 FRC35 | 26.50 | 17.02 | 0.642 | 11.13 | 7.43 | GECTI |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GECTI** (4/4); birlesik oran 0.725 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0690 - 1.0485| = 0.0205 -> **GECTI**
- **G2 (a ve b)**: **GECTI**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0690 (+6.90 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

  Cift ortalamasi R (dis hakem tablosu karsilastirmasi icin):
  - W750_MSR: Mexp ort 176.5, Mmodel ort 166.89, oran 1.0576
  - W750_FRC25: Mexp ort 191.0, Mmodel ort 178.21, oran 1.0718
  - W750_FRC35: Mexp ort 191.5, Mmodel ort 179.87, oran 1.0647
  - W1000_MSR: Mexp ort 238.0, Mmodel ort 228.95, oran 1.0395
  - W1000_FRC25: Mexp ort 259.5, Mmodel ort 243.84, oran 1.0642
  - W1000_FRC35: Mexp ort 264.5, Mmodel ort 245.97, oran 1.0753

## Varyant V-lcs200
| Kiris | Mexp | Mmodel | R=Mexp/Mmodel | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
|---|---|---|---|---|---|---|---|---|---|
| W750_MSR-1 | 176 | 166.89 | 1.0546 | +5.46 | 166.89 | 1.0546 | 44.0 | 0.01133 | True |
| W750_MSR-2 | 177 | 166.89 | 1.0605 | +6.05 | 166.89 | 1.0605 | 44.0 | 0.01133 | True |
| W1000_MSR-1 | 244 | 228.95 | 1.0657 | +6.57 | 228.95 | 1.0657 | 45.4 | 0.01089 | True |
| W1000_MSR-2 | 232 | 228.95 | 1.0133 | +1.33 | 228.95 | 1.0133 | 45.4 | 0.01089 | True |
| W750_FRC25-1 | 187 | 176.81 | 1.0576 | +5.76 | 165.94 | 1.1269 | 51.2 | 0.00931 | False |
| W750_FRC25-2 | 195 | 176.81 | 1.1029 | +10.29 | 165.94 | 1.1751 | 51.2 | 0.00931 | False |
| W750_FRC35-1 | 189 | 178.52 | 1.0587 | +5.87 | 165.49 | 1.1421 | 53.2 | 0.00883 | False |
| W750_FRC35-2 | 194 | 178.52 | 1.0867 | +8.67 | 165.49 | 1.1723 | 53.2 | 0.00883 | False |
| W1000_FRC25-1 | 262 | 242.07 | 1.0823 | +8.23 | 227.61 | 1.1511 | 52.6 | 0.00897 | False |
| W1000_FRC25-2 | 257 | 242.07 | 1.0617 | +6.17 | 227.61 | 1.1291 | 52.6 | 0.00897 | False |
| W1000_FRC35-1 | 257 | 244.26 | 1.0522 | +5.22 | 226.95 | 1.1324 | 54.7 | 0.00852 | False |
| W1000_FRC35-2 | 272 | 244.26 | 1.1136 | +11.36 | 226.95 | 1.1985 | 54.7 | 0.00852 | False |

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GECTI** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0522, maks 1.1136 -> **KALDI** (6/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0770 -> **KALDI**
- **G1c** (CoV <= %5): SD 0.0230, CoV %2.13 -> **GECTI**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0770 vs 0.1534 -> **GECTI**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 9.92 | 0.684 | 8.22 | 5.94 | GECTI |
  | W750 FRC35 | 15.00 | 11.62 | 0.775 | 8.50 | 6.96 | GECTI |
  | W1000 FRC25 | 21.50 | 13.11 | 0.610 | 9.03 | 5.73 | GECTI |
  | W1000 FRC35 | 26.50 | 15.31 | 0.578 | 11.13 | 6.68 | GECTI |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GECTI** (4/4); birlesik oran 0.645 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0770 - 1.0485| = 0.0284 -> **GECTI**
- **G2 (a ve b)**: **GECTI**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0770 (+7.70 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

  Cift ortalamasi R (dis hakem tablosu karsilastirmasi icin):
  - W750_MSR: Mexp ort 176.5, Mmodel ort 166.89, oran 1.0576
  - W750_FRC25: Mexp ort 191.0, Mmodel ort 176.81, oran 1.0803
  - W750_FRC35: Mexp ort 191.5, Mmodel ort 178.52, oran 1.0727
  - W1000_MSR: Mexp ort 238.0, Mmodel ort 228.95, oran 1.0395
  - W1000_FRC25: Mexp ort 259.5, Mmodel ort 242.07, oran 1.0720
  - W1000_FRC35: Mexp ort 264.5, Mmodel ort 244.26, oran 1.0829

## Varyant V-RP (rijit-plastik)
| Kiris | Mexp | Mmodel | R=Mexp/Mmodel | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
|---|---|---|---|---|---|---|---|---|---|
| W750_MSR-1 | 176 | 166.89 | 1.0546 | +5.46 | 166.89 | 1.0546 | 44.0 | 0.01133 | False |
| W750_MSR-2 | 177 | 166.89 | 1.0605 | +6.05 | 166.89 | 1.0605 | 44.0 | 0.01133 | False |
| W1000_MSR-1 | 244 | 228.95 | 1.0657 | +6.57 | 228.95 | 1.0657 | 45.4 | 0.01089 | False |
| W1000_MSR-2 | 232 | 228.95 | 1.0133 | +1.33 | 228.95 | 1.0133 | 45.4 | 0.01089 | False |
| W750_FRC25-1 | 187 | 176.03 | 1.0623 | +6.23 | 165.94 | 1.1269 | 50.5 | 0.00947 | False |
| W750_FRC25-2 | 195 | 176.03 | 1.1077 | +10.77 | 165.94 | 1.1751 | 50.5 | 0.00947 | False |
| W750_FRC35-1 | 189 | 177.53 | 1.0646 | +6.46 | 165.49 | 1.1421 | 52.5 | 0.00901 | False |
| W750_FRC35-2 | 194 | 177.53 | 1.0928 | +9.28 | 165.49 | 1.1723 | 52.5 | 0.00901 | False |
| W1000_FRC25-1 | 262 | 240.91 | 1.0875 | +8.75 | 227.61 | 1.1511 | 51.9 | 0.00913 | False |
| W1000_FRC25-2 | 257 | 240.91 | 1.0668 | +6.68 | 227.61 | 1.1291 | 51.9 | 0.00913 | False |
| W1000_FRC35-1 | 257 | 242.83 | 1.0584 | +5.84 | 226.95 | 1.1324 | 53.9 | 0.00869 | False |
| W1000_FRC35-2 | 272 | 242.83 | 1.1201 | +12.01 | 226.95 | 1.1985 | 53.9 | 0.00869 | False |

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GECTI** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0584, maks 1.1201 -> **KALDI** (6/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0825 -> **KALDI**
- **G1c** (CoV <= %5): SD 0.0231, CoV %2.14 -> **GECTI**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0825 vs 0.1534 -> **GECTI**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 9.14 | 0.630 | 8.22 | 5.48 | GECTI |
  | W750 FRC35 | 15.00 | 10.63 | 0.709 | 8.50 | 6.37 | GECTI |
  | W1000 FRC25 | 21.50 | 11.96 | 0.556 | 9.03 | 5.22 | GECTI |
  | W1000 FRC35 | 26.50 | 13.88 | 0.524 | 11.13 | 6.06 | GECTI |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GECTI** (4/4); birlesik oran 0.588 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0825 - 1.0485| = 0.0340 -> **GECTI**
- **G2 (a ve b)**: **GECTI**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0825 (+8.25 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

  Cift ortalamasi R (dis hakem tablosu karsilastirmasi icin):
  - W750_MSR: Mexp ort 176.5, Mmodel ort 166.89, oran 1.0576
  - W750_FRC25: Mexp ort 191.0, Mmodel ort 176.03, oran 1.0850
  - W750_FRC35: Mexp ort 191.5, Mmodel ort 177.53, oran 1.0787
  - W1000_MSR: Mexp ort 238.0, Mmodel ort 228.95, oran 1.0395
  - W1000_FRC25: Mexp ort 259.5, Mmodel ort 240.91, oran 1.0771
  - W1000_FRC35: Mexp ort 264.5, Mmodel ort 242.83, oran 1.0892