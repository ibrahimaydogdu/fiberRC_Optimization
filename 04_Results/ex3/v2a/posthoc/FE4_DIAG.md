# Ö3 V2-a FE4/FE4st marj tanısı (post-hoc, 2026-11-22)

Veri: `fe4diag_raw_<tasarım>_<G|W>.csv` (ETABS ham ve FEM istasyon kuvvetleri; 4 tasarım x 2 model x 42 eleman x 15 desen x istasyon x 6 bileşen; toplam 220320 satır). Bağıl fark = |fark| / (aynı tasarım, model, desen ve aynı tür en büyük |FEM|) [V2a normalizasyonu; ref < 0,01 ise 0]. Hiçbir sayı makale bulgusu değildir.


### 1. Model x desen türü (kuvvet+moment, tüm istasyonlar)

| Grup | maks mutlak fark | maks bağıl % | ortalama mutlak fark | n |
|---|---|---|---|---|
| G | G1/G2 (panel sabit, yayılı değişken) | 1.279e-02 | 0.01726 | 4.786e-04 | 14688 |
| G | HX/HY (düğüm yükü) | 1.806e-05 | 0.00252 | 2.046e-07 | 14688 |
| G | QP (panel canlı, yayılı değişken) | 2.728e-03 | 0.05464 | 5.780e-05 | 58752 |
| G | SW (öz ağırlık, düzgün) | 2.350e-04 | 0.00226 | 4.333e-06 | 7344 |
| G | WX/WY (düğüm yükü) | 4.909e-04 | 0.00230 | 5.031e-06 | 14688 |
| W | G1/G2 (panel sabit, yayılı değişken) | 1.664e-02 | 0.02387 | 6.224e-04 | 14688 |
| W | HX/HY (düğüm yükü) | 2.587e-05 | 0.00404 | 2.695e-07 | 14688 |
| W | QP (panel canlı, yayılı değişken) | 3.989e-03 | 0.08148 | 8.850e-05 | 58752 |
| W | SW (öz ağırlık, düzgün) | 5.748e-04 | 0.00584 | 7.544e-06 | 7344 |
| W | WX/WY (düğüm yükü) | 6.073e-04 | 0.00326 | 6.615e-06 | 14688 |

### 2. Model x bileşen (tüm desenler)

| Grup | maks mutlak fark | maks bağıl % | ortalama mutlak fark | n |
|---|---|---|---|---|
| G | M2 | 4.246e-03 | 0.01240 | 1.455e-05 | 18360 |
| G | M3 | 1.279e-02 | 0.02857 | 1.605e-04 | 18360 |
| G | P | 9.082e-03 | 0.00482 | 7.153e-05 | 18360 |
| G | T | 1.074e-02 | 0.05464 | 2.271e-04 | 18360 |
| G | V2 | 3.273e-03 | 0.00542 | 8.866e-05 | 18360 |
| G | V3 | 1.598e-03 | 0.00266 | 1.148e-05 | 18360 |
| W | M2 | 7.487e-03 | 0.02412 | 2.592e-05 | 18360 |
| W | M3 | 1.664e-02 | 0.05287 | 2.087e-04 | 18360 |
| W | P | 9.121e-03 | 0.00560 | 7.253e-05 | 18360 |
| W | T | 1.458e-02 | 0.08148 | 3.393e-04 | 18360 |
| W | V2 | 6.151e-03 | 0.01104 | 1.233e-04 | 18360 |
| W | V3 | 2.753e-03 | 0.00515 | 1.994e-05 | 18360 |

### 3. QP desenleri: model x eleman türü x bileşen

| Grup | maks mutlak fark | maks bağıl % | ortalama mutlak fark | n |
|---|---|---|---|---|
| G | kiriş | M2 | 1.966e-15 | 0.00000 | 1.029e-16 | 6912 |
| G | kiriş | M3 | 1.426e-03 | 0.02857 | 1.017e-04 | 6912 |
| G | kiriş | P | 0.000e+00 | 0.00000 | 0.000e+00 | 6912 |
| G | kiriş | T | 2.728e-03 | 0.05464 | 2.243e-04 | 6912 |
| G | kiriş | V2 | 1.963e-04 | 0.00227 | 2.774e-05 | 6912 |
| G | kiriş | V3 | 3.126e-16 | 0.00000 | 2.994e-17 | 6912 |
| G | kolon | M2 | 6.248e-04 | 0.01240 | 3.519e-05 | 2880 |
| G | kolon | M3 | 1.302e-03 | 0.02608 | 1.043e-04 | 2880 |
| G | kolon | P | 4.181e-04 | 0.00482 | 7.840e-05 | 2880 |
| G | kolon | T | 6.471e-05 | 0.00129 | 7.181e-06 | 2880 |
| G | kolon | V2 | 4.676e-04 | 0.00542 | 7.841e-05 | 2880 |
| G | kolon | V3 | 2.310e-04 | 0.00266 | 2.661e-05 | 2880 |
| W | kiriş | M2 | 1.304e-15 | 0.00000 | 7.122e-17 | 6912 |
| W | kiriş | M3 | 1.471e-03 | 0.03100 | 1.109e-04 | 6912 |
| W | kiriş | P | 0.000e+00 | 0.00000 | 0.000e+00 | 6912 |
| W | kiriş | T | 3.989e-03 | 0.08148 | 3.691e-04 | 6912 |
| W | kiriş | V2 | 2.107e-04 | 0.00255 | 3.302e-05 | 6912 |
| W | kiriş | V3 | 2.425e-16 | 0.00000 | 2.126e-17 | 6912 |
| W | kolon | M2 | 1.175e-03 | 0.02412 | 6.541e-05 | 2880 |
| W | kolon | M3 | 2.588e-03 | 0.05287 | 2.096e-04 | 2880 |
| W | kolon | P | 4.660e-04 | 0.00560 | 8.687e-05 | 2880 |
| W | kolon | T | 1.033e-04 | 0.00210 | 1.214e-05 | 2880 |
| W | kolon | V2 | 9.130e-04 | 0.01104 | 1.521e-04 | 2880 |
| W | kolon | V3 | 4.286e-04 | 0.00515 | 4.814e-05 | 2880 |

### 4. Eleman türü x yük şekli (o desende elemanın kendi yükü: yok / düzgün / değişken / düğüm)

| Grup | maks mutlak fark | maks bağıl % | ortalama mutlak fark | n |
|---|---|---|---|---|
| G | kiriş | yük şekli = değişken | 1.279e-02 | 0.02274 | 3.699e-04 | 12096 |
| G | kiriş | yük şekli = düğüm | 4.909e-04 | 0.00249 | 2.524e-06 | 20736 |
| G | kiriş | yük şekli = yok | 2.753e-03 | 0.05464 | 6.194e-05 | 44928 |
| G | kolon | yük şekli = düğüm | 4.277e-04 | 0.00252 | 2.843e-06 | 8640 |
| G | kolon | yük şekli = yok | 9.082e-03 | 0.02608 | 1.347e-04 | 23760 |
| W | kiriş | yük şekli = değişken | 1.458e-02 | 0.02368 | 4.647e-04 | 12096 |
| W | kiriş | yük şekli = düğüm | 5.984e-04 | 0.00277 | 3.144e-06 | 20736 |
| W | kiriş | yük şekli = yok | 3.989e-03 | 0.08148 | 8.535e-05 | 44928 |
| W | kolon | yük şekli = düğüm | 6.073e-04 | 0.00404 | 4.158e-06 | 8640 |
| W | kolon | yük şekli = yok | 1.664e-02 | 0.05287 | 2.080e-04 | 23760 |

### 5. QP desenleri: model x grup

| Grup | maks mutlak fark | maks bağıl % | ortalama mutlak fark | n |
|---|---|---|---|---|
| G | BG1 | 1.426e-03 | 0.02857 | 5.055e-05 | 20736 |
| G | BG2 | 2.728e-03 | 0.05464 | 6.736e-05 | 20736 |
| G | C1 | 7.136e-04 | 0.01429 | 7.966e-05 | 1920 |
| G | C2 | 1.108e-03 | 0.02220 | 5.919e-05 | 7680 |
| G | C3 | 1.302e-03 | 0.02608 | 4.468e-05 | 7680 |
| W | BG1 | 1.624e-03 | 0.03336 | 6.475e-05 | 20736 |
| W | BG2 | 3.989e-03 | 0.08148 | 1.062e-04 | 20736 |
| W | C1 | 1.347e-03 | 0.02752 | 1.281e-04 | 1920 |
| W | C2 | 1.901e-03 | 0.03883 | 1.002e-04 | 7680 |
| W | C3 | 2.588e-03 | 0.05287 | 8.311e-05 | 7680 |

### 6. QP desenleri: tasarım x model (kare/dikdörtgen kolon, kiriş boyutu etkisi)

| Grup | maks mutlak fark | maks bağıl % | ortalama mutlak fark | n |
|---|---|---|---|---|
| big | G | 2.112e-03 | 0.03939 | 6.601e-05 | 14688 |
| big | W | 3.319e-03 | 0.06993 | 1.044e-04 | 14688 |
| mid | G | 2.547e-03 | 0.05053 | 8.617e-05 | 14688 |
| mid | W | 3.844e-03 | 0.07895 | 1.308e-04 | 14688 |
| min | G | 2.728e-03 | 0.05464 | 6.851e-05 | 14688 |
| min | W | 3.989e-03 | 0.08148 | 1.025e-04 | 14688 |
| ort | G | 1.714e-04 | 0.00340 | 1.050e-05 | 14688 |
| ort | W | 2.901e-04 | 0.00590 | 1.625e-05 | 14688 |

### 7. QP desenleri: uç / ara istasyon

| Grup | maks mutlak fark | maks bağıl % | ortalama mutlak fark | n |
|---|---|---|---|---|
| G | pozisyon ara | 2.728e-03 | 0.05464 | 5.652e-05 | 42624 |
| G | pozisyon uç | 2.728e-03 | 0.05464 | 6.117e-05 | 16128 |
| W | pozisyon ara | 3.989e-03 | 0.08148 | 8.504e-05 | 42624 |
| W | pozisyon uç | 3.989e-03 | 0.08148 | 9.764e-05 | 16128 |

### 8. En büyük 12 mutlak fark (tüm desenler)

| tasarım | model | desen | eleman | tür | yük şekli | istasyon (m) | bileşen | ETABS | FEM | fark |
|---|---|---|---|---|---|---|---|---|---|---|
| min | W | G2 | E15 | kolon | yok | 3.500 | M3 | -30.51865 | -30.53529 | 1.664e-02 |
| min | W | G2 | E13 | kolon | yok | 3.500 | M3 | 30.51865 | 30.53529 | -1.664e-02 |
| mid | W | G2 | E15 | kolon | yok | 3.500 | M3 | -30.48252 | -30.49873 | 1.620e-02 |
| mid | W | G2 | E13 | kolon | yok | 3.500 | M3 | 30.48252 | 30.49873 | -1.620e-02 |
| min | W | G2 | E37 | kiriş | değişken | 0.000 | T | 3.38441 | 3.36983 | 1.458e-02 |
| min | W | G2 | E37 | kiriş | değişken | 0.625 | T | 3.38441 | 3.36983 | 1.458e-02 |
| min | W | G2 | E37 | kiriş | değişken | 1.250 | T | 3.38441 | 3.36983 | 1.458e-02 |
| min | W | G2 | E37 | kiriş | değişken | 1.875 | T | 3.38441 | 3.36983 | 1.458e-02 |
| min | W | G2 | E37 | kiriş | değişken | 2.500 | T | 3.38441 | 3.36983 | 1.458e-02 |
| min | W | G2 | E37 | kiriş | değişken | 3.125 | T | 3.38441 | 3.36983 | 1.458e-02 |
| min | W | G2 | E37 | kiriş | değişken | 3.750 | T | 3.38441 | 3.36983 | 1.458e-02 |
| min | W | G2 | E37 | kiriş | değişken | 4.375 | T | 3.38441 | 3.36983 | 1.458e-02 |

### 9. mid, QP0_2: eleman başına maks mutlak fark (üst 14; W)

| eleman | yük şekli | maks mutlak fark |
|---|---|---|
| E38 | yok | 3.844e-03 |
| E40 | yok | 3.161e-03 |
| E16 | yok | 2.474e-03 |
| E13 | yok | 1.867e-03 |
| E17 | yok | 1.745e-03 |
| E32 | yok | 1.624e-03 |
| E34 | yok | 1.396e-03 |
| E35 | yok | 1.370e-03 |
| E14 | yok | 1.307e-03 |
| E12 | yok | 1.175e-03 |
| E36 | yok | 1.086e-03 |
| E37 | değişken | 1.006e-03 |
| E33 | değişken | 9.705e-04 |
| E11 | yok | 8.267e-04 |

### 10. G / W

QP desenlerinde maks mutlak fark: G 2.728e-03, W 3.989e-03 (oran W/G = 1.46).

QP desenlerinde elemanın KENDİ yükü olmayan (kolon ve yüksüz kirişler) satırlarda maks mutlak fark 3.989e-03; yüklü (değişken) kirişlerde 1.159e-03.

SW (düzgün) deseninde maks mutlak fark: 5.748e-04; WX/WY/HX/HY (düğüm yükü) maks mutlak fark: 6.073e-04.

Kiriş M3 farkı > 1e-4 olan QP satırlarında işaret: G: + 844, − 920; W: + 968, − 1044


### 11. Neden sonucu: J (burulma sabiti) düzeltme deneyi ve yalnız-kiriş yük sınaması (post-hoc, 2026-11-23)

**Veri:** `fe4iso_mid/fe4iso_mid.csv` (tek kiriş, kapalı form), `jfix/fe4diag_mid`, `jfix/fe4diag_min` (EtabsEx3Dc.exe `c0e1a77f…`, `--jfix 1`; Ex3Model.dll `0379101b…` değişmedi); karşılaştırma: aynı tasarımların `fe4diag_mid`, `fe4diag_min` ham verisi (EtabsEx3Dc.exe `c3b2badc…`). Etiketler: ETABS-DOĞRUDAN (sayılar), ÇIKARIM (nedensel yorum). Hiçbir sayı makale bulgusu değildir.

1. **J okuması (ETABS-DOĞRUDAN, `JPROBE`):** kolonlarda FEM J (Roark yaklaşımı) ETABS J'den %0,037 düşük; kirişlerde %0,037 (mid BG1) ve %0,688 (mid BG2); min tasarımında BG2 %0,660. Yani FEM ve ETABS burulma rijitliği tam aynı değil.
2. **Yalnız-kiriş yük sınaması (`fe4iso_mid`, mid BG1 ve BG2; G1, QP0_1, UNI desenleri; trapez parça yükler ETABS'e atanır):** uç momenti ve uç kesmesi ETABS ↔ kapalı form fark ≤ 2,3e-13 (%0,00000; 18 satır). **Trapez yayılı yük atama/integrasyonu bu farkın kaynağı değildir** (ETABS-DOĞRUDAN; tek eleman, burulmasız).
3. **J düzeltme deneyi:** J değiştiricisi = J_FEM / J_ETABS atanarak (yalnız tanı; model/dll değişikliği değil, kampanya tasarımına girmez) FE4 ham farkı yeniden okundu.

| Tasarım | Model | Ham fark (J'siz) maks mutlak: M3, T, V2, P | J düzeltmeli maks mutlak: M3, T, V2, P | Bağıl % (V2a normalizasyonu, QP maks) önce → sonra |
|---|---|---|---|---|
| mid | G | 1,23e-2; 1,02e-2; 3,07e-3; 9,08e-3 | 2,2e-7; 2,2e-9; 2,1e-7; 1,7e-6 | 0,05053 → ≈ 0 (< 1e-5) |
| mid | W | 1,62e-2; 1,45e-2; 5,97e-3; 9,12e-3 | 2,1e-7; 1,9e-9; 2,0e-7; 1,7e-6 | 0,07895 → ≈ 0 |
| min | G | 1,28e-2; 1,07e-2; 3,27e-3; 6,58e-3 | 1,7e-7; 1,5e-9; 1,5e-7; 1,2e-6 | 0,05464 → ≈ 0 |
| min | W | 1,66e-2; 1,46e-2; 6,15e-3; 6,44e-3 | 1,6e-7; 1,4e-9; 1,5e-7; 1,2e-6 | 0,08148 → ≈ 0 |

(Ham fark sütununun bileşen sırası M3, T, V2, P; P'deki 1e-6 mertebesi sayısal gürültüdür. Mutlak fark birimi kN veya kN·m.)

**Sonuç (ÇIKARIM, ETABS müdahale deneyine dayalı):** J değiştiricisi FEM'in J'sine eşitlenince V2-a FE4/FE4st marjını oluşturan farkların tamamı (mid ve min, G ve W) ~1e-6 ve altına iner; yani **marjın kaynağı FEM ile ETABS arasındaki J (burulma sabiti) tanımı farkıdır** (iki yöntemin Saint-Venant/Roark yaklaşım farkı; en büyük mutlak fark burulma ve M3 bileşeninde, en çok yüksüz kolon/kiriş eleman uçlarında, burulma uyumluluğu üzerinden). Deney yalnız mid ve min'de koşuldu (big ve ort koşulmadı: YAPILMADI); büyüklük sıralaması ort'ta (0,004-0,010 %) J farkı olmadığı için küçük olması bu açıklamayla tutarlıdır (ort'un kiriş kesitleri ve kolonları için J okuması ayrıca alınmadı: ÇIKARIM). J düzeltmesi V2-a/V2b kapılarına UYGULANMADI; dondurulan koşuların sonuçları değişmedi; J = 1,0 iki tarafta aynı kalır (EK-2 "J = 1,0" etiketi geçerli; FEM tarafında Roark J ile ETABS J farkı bilinen bir model farkıdır).
