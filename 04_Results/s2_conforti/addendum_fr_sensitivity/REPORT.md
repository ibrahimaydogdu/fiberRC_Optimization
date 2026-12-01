# REPORT.md: S2 Conforti vd. (2013) fR duyarlılığı (POST HOC EK; ön kayıtlı DEĞİL)

**Etiket: post hoc, ön kayıtlı değil.** Ek materyal adayı; ana metne giriş yok; Critic + IA bekler. "Model doğrulandı" denmez. Ön kayıt `../S2_CONFORTI_PREREG.md` (SHA-256 `fc5098ca15cb26880fde28bd7de1065301152ebc07ab569451657aaaa06dc595`) ve ana `../REPORT.md` değiştirilmedi. G0/G1/G2 bantları ön kayıttaki değerleriyle **bant değiştirilmeden** uygulandı; sonuçlar bantlara bakılmadan aynen aşağıdadır.

## 1. Yöntem
- Aynı sürücü ve aynı dondurulmuş `RcCore.dll` (SHA-256 `14f84b7552de4020dd653cde19a5e7ccf258b0afa491f6f0be476751a6bdbeef`); sürücü kaynağı birebir kopya (`Program.vb` SHA-256 `0c6ab806...d687`, `S2Conforti.exe` `1e8cbb4d...e372`; orijinalle aynı). Kopya klasörü: `03_Code_Execution/program_work/S2Conforti_fr/` (orijinal `S2Conforti/` değişmedi).
- Tek fark: girdi CSV'sindeki fR1 ve fR3 sütunları k ile çarpıldı (`make_scaled_inputs.py`; k = 1,0; 0,8; 0,6). Diğer tüm girdiler (fc, fy, d, As, Mexp), γ = φ = 1, Linear = True, EpsFu 0,02, **üretim konfigürasyonu lcs = 0,7h = 175 mm** (varyant V-A) değişmedi. MSR kirişlerde fR = 0 olduğundan k etkisizdir.
- Kontrol: k = 1,0 çıktısı ön kayıtlı `../s2_model_raw.csv` ile bayt bayt aynı (`cmp` başarılı).
- Analiz: `../s2_analyze.py` birebir kopyası (`s2_analyze_copy.py`), bant mantığı aynı. Aşağıda yalnız V-A (üretim) sunulur; diğer varyantlar (lcs100, lcs200, RP) `s2_results_x*.md` içinde.
- k seçimi (0,8 ve 0,6) post hoc; IA/Critic talebi, ön kayıtta yok. Bu, tek parametreli duyarlılıktır, kalibrasyon değildir.

## 2. Özet (V-A, R = Mexp/Mmodel; R > 1: model Mexp'i düşük hesaplar)

| k (fR çarpanı) | ort R (8 FRC) | SD | CoV (%) | ort R (4 MSR) | G0 | G1a | G1b | G1c | G2a | G2b |
|---|---|---|---|---|---|---|---|---|---|---|
| 1.0 | 1.0282 | 0.0221 | 2.15 | 1.0485 | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ (4/4) |
| 0.8 | 1.0510 | 0.0224 | 2.13 | 1.0485 | GEÇTİ | GEÇTİ | KALDI | GEÇTİ | GEÇTİ | GEÇTİ (4/4) |
| 0.6 | 1.0749 | 0.0229 | 2.13 | 1.0485 | GEÇTİ | KALDI | KALDI | GEÇTİ | GEÇTİ | GEÇTİ (4/4) |

Bant tanımları (ön kayıttan): G0 = 4 MSR her biri R ∈ [0,93; 1,07]; G1a = 8 FRC her biri R ∈ [0,90; 1,10]; G1b = ortalama R ∈ [0,95; 1,05]; G1c = CoV ≤ %5; G2a = lifli |R−1| ortalaması < lifsiz-referans; G2b = 4 koşulda ΔMmodel/ΔMexp ∈ [0,5; 1,5].

## 3.1. fR × 1.0: kiriş başına sonuç ve kapılar (V-A, lcs = 175 mm)

| Kiriş | Mexp | Mmodel | R | R−1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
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

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GEÇTİ** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0021, maks 1.0605 -> **GEÇTİ** (8/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0282 -> **GEÇTİ**
- **G1c** (CoV <= %5): SD 0.0221, CoV %2.15 -> **GEÇTİ**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0282 vs 0.1534 -> **GEÇTİ**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 17.82 | 1.229 | 8.22 | 10.68 | GEÇTİ |
  | W750 FRC35 | 15.00 | 20.87 | 1.391 | 8.50 | 12.50 | GEÇTİ |
  | W1000 FRC25 | 21.50 | 23.57 | 1.096 | 9.03 | 10.30 | GEÇTİ |
  | W1000 FRC35 | 26.50 | 27.52 | 1.038 | 11.13 | 12.02 | GEÇTİ |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GEÇTİ** (4/4); birlesik oran 1.158 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0282 - 1.0485| = 0.0203 -> **GEÇTİ**
- **G2 (a ve b)**: **GEÇTİ**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0282 (+2.82 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

## 3.2. fR × 0.8: kiriş başına sonuç ve kapılar (V-A, lcs = 175 mm)

| Kiriş | Mexp | Mmodel | R | R−1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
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

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GEÇTİ** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0256, maks 1.0854 -> **GEÇTİ** (8/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0510 -> **KALDI**
- **G1c** (CoV <= %5): SD 0.0224, CoV %2.13 -> **GEÇTİ**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0510 vs 0.1534 -> **GEÇTİ**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 14.05 | 0.969 | 8.22 | 8.42 | GEÇTİ |
  | W750 FRC35 | 15.00 | 16.42 | 1.095 | 8.50 | 9.84 | GEÇTİ |
  | W1000 FRC25 | 21.50 | 18.57 | 0.864 | 9.03 | 8.11 | GEÇTİ |
  | W1000 FRC35 | 26.50 | 21.64 | 0.817 | 11.13 | 9.45 | GEÇTİ |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GEÇTİ** (4/4); birlesik oran 0.912 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0510 - 1.0485| = 0.0025 -> **GEÇTİ**
- **G2 (a ve b)**: **GEÇTİ**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0510 (+5.10 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

## 3.3. fR × 0.6: kiriş başına sonuç ve kapılar (V-A, lcs = 175 mm)

| Kiriş | Mexp | Mmodel | R | R−1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |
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

- **G0** (4 MSR, R in [0,93; 1,07]): R = 1.0546, 1.0605, 1.0657, 1.0133 -> **GEÇTİ** (4/4)
- **G1a** (8 FRC her biri R in [0,90; 1,10]): min 1.0503, maks 1.1116 -> **KALDI** (6/8)
- **G1b** (ortalama R in [0,95; 1,05]): ortalama 1.0749 -> **KALDI**
- **G1c** (CoV <= %5): SD 0.0229, CoV %2.13 -> **GEÇTİ**
- **G2a** (lifli model ort |R-1| < lifsiz-referans): 0.0749 vs 0.1534 -> **GEÇTİ**

  Lif artisi (koşul başına):

  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |
  |---|---|---|---|---|---|---|
  | W750 FRC25 | 14.50 | 10.27 | 0.708 | 8.22 | 6.15 | GEÇTİ |
  | W750 FRC35 | 15.00 | 11.96 | 0.798 | 8.50 | 7.17 | GEÇTİ |
  | W1000 FRC25 | 21.50 | 13.56 | 0.631 | 9.03 | 5.92 | GEÇTİ |
  | W1000 FRC35 | 26.50 | 15.74 | 0.594 | 11.13 | 6.87 | GEÇTİ |

- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **GEÇTİ** (4/4); birlesik oran 0.665 (bilgi)
- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |1.0749 - 1.0485| = 0.0264 -> **GEÇTİ**
- **G2 (a ve b)**: **GEÇTİ**
- **G3 (isaret)**: ort R(MSR) = 1.0485 (+4.85 %), ort R(FRC) = 1.0749 (+7.49 %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = 1.1534

## 4. Okuma notu (bantlara bakılmadan sonuç aynen)
- k = 0,8: ort R(FRC) = 1,0510, G1b için üst sınır 1,05'in 0,0010 üstünde → G1b KALDI; G1a (8/8), G0, G1c, G2a, G2b GEÇTİ. k = 0,6: ort R = 1,0749; G1a KALDI (en yüksek R = 1,1116, W1000_FRC35-2 > 1,10) ve G1b KALDI; diğerleri GEÇTİ.
- İşaret (G3): fR küçüldükçe tüm lifli kirişlerde R artar, yani model Mexp'i giderek daha düşük hesaplar (muhafazakâr yön); k = 1,0'da lifli ortalama R (1,0282) MSR ortalamasının (1,0485) altındayken k = 0,8'de ikisi hemen hemen eşit (1,0510 vs 1,0485). Bu bir kalibrasyon değildir ve "ortalama fR yerine karakteristik fRk kullanıldığında kapı davranışı" için yalnız göstergedir; fRk/ortalama oranı bu çalışmada fR çarpanıyla eşlenmemiştir.
- Kapsam sınırı: 12 kiriş, tek veri seti, yalnız eğilme; bağımsız ikinci veri seti ve ETABS karşılaştırması bu ekte yoktur. "Model doğrulandı" iddiası yapılamaz.

## 5. Dosyalar
`make_scaled_inputs.py`, `s2_inputs_x{1.0,0.8,0.6}.csv`, `s2_model_raw_x{...}.csv`, `s2_analyze_copy.py`, `s2_results_x{...}.md` (4 varyantın tamamı), `make_report.py`, `SHA256SUMS.txt`. Sürücü/exe: `03_Code_Execution/program_work/S2Conforti_fr/` (`run/S2Conforti.exe`, `dll/RcCore.dll`).
