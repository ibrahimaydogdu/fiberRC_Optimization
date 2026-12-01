# Ö3 V2c tanı turu: kapı tabloları (2026-11-23)

Etiket: ETABS-EŞLEMELİ tanı (kimlik/uygulama testi; "bağımsız doğrulama" DEĞİL). Eşikler EK-2 ile aynı (oynatılmadı); kapı kimlikleri V2c-*; V2b sonuçlarının yerine GEÇMEZ. Hiçbir sayı makale bulgusu değildir.
Veri kümeleri: **P75** = V2b ham (ETABS PatLLF = 0,75 varsayılan, DONMUŞ); **P00** = V2c koşusu (ETABS PatLLF = 0; aynı model/dll 0379101b…).

## 1. B1 / B1b (kiriş gerekli As), yön etiketli, sentinel ayrı sınıf

| Küme | Tasarım | Uygun mu (program kıstası) | Oturum | Yüz | Yüz sayısı | min oran | max oran | Yön | Sentinel (program uygulanamaz) | B1 durum | B1b max (ETABS req/prov) | B1b > 1 yüz | B1b durum |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| P75 | mid | EVET | G | üst | 24 | 0.693 | 1.000 | GÜVENSİZ | 0 | KALDI | | | |
| P75 | mid | EVET | G | alt | 24 | 0.502 | 0.958 | GÜVENSİZ | 0 | KALDI | | | |
| P75 | mid | EVET | W | üst | 24 | 0.576 | 1.000 | GÜVENSİZ | 0 | KALDI | | | |
| P75 | mid | EVET | W | alt | 24 | 0.437 | 1.025 | GÜVENSİZ | 0 | KALDI | | | |
| P75 | mid | EVET | G+W | tümü | 48 | | 1.3044 (E27 alt) | GÜVENSİZ (ETABS > sağlanan) | | | 1.3044 (E27 alt) | 8 | KALDI |
| P75 | big | EVET | G | üst | 24 | 1.000 | 1.000 | eşik içi | 0 | GEÇTİ | | | |
| P75 | big | EVET | G | alt | 24 | 0.803 | 0.982 | GÜVENSİZ | 0 | KALDI | | | |
| P75 | big | EVET | W | üst | 24 | 1.000 | 1.000 | eşik içi | 0 | GEÇTİ | | | |
| P75 | big | EVET | W | alt | 24 | 1.000 | 1.020 | eşik içi | 0 | GEÇTİ | | | |
| P75 | big | EVET | G+W | tümü | 48 | | 1.0000 (E28 üst) | güvenli | | | 1.0000 (E28 üst) | 0 | GEÇTİ |
| P75 | min | HAYIR (kolon DcrMax 1.528; AsTop/AsBot Infinity) | G | üst | 20 | 0.789 | 2.480 | GÜVENLİ/GÜVENSİZ | 4 | KALDI | | | |
| P75 | min | HAYIR (kolon DcrMax 1.528; AsTop/AsBot Infinity) | G | alt | 24 | 0.275 | 0.929 | GÜVENSİZ | 0 | KALDI | | | |
| P75 | min | HAYIR (kolon DcrMax 1.528; AsTop/AsBot Infinity) | W | üst | 24 | 0.766 | 2.001 | GÜVENLİ/GÜVENSİZ | 0 | KALDI | | | |
| P75 | min | HAYIR (kolon DcrMax 1.528; AsTop/AsBot Infinity) | W | alt | 24 | 0.643 | 1.007 | GÜVENSİZ | 0 | KALDI | | | |
| P75 | min | HAYIR (kolon DcrMax 1.528; AsTop/AsBot Infinity) | G+W | tümü | 24 | | 3.6386 (E27 alt) | GÜVENSİZ (ETABS > sağlanan) | | | 3.6386 (E27 alt) | 4 | KALDI |
| P75 | ort | EVET | G | üst | 24 | 1.000 | 1.000 | eşik içi | 0 | GEÇTİ | | | |
| P75 | ort | EVET | G | alt | 24 | 0.749 | 0.959 | GÜVENSİZ | 0 | KALDI | | | |
| P75 | ort | EVET | W | üst | 24 | 1.000 | 1.000 | eşik içi | 0 | GEÇTİ | | | |
| P75 | ort | EVET | W | alt | 24 | 1.000 | 1.022 | eşik içi | 0 | GEÇTİ | | | |
| P75 | ort | EVET | G+W | tümü | 48 | | 1.3352 (E27 alt) | GÜVENSİZ (ETABS > sağlanan) | | | 1.3352 (E27 alt) | 6 | KALDI |
| P00 | mid | EVET | G | üst | 24 | 0.693 | 1.000 | GÜVENSİZ | 0 | KALDI | | | |
| P00 | mid | EVET | G | alt | 24 | 0.603 | 1.005 | GÜVENSİZ | 0 | KALDI | | | |
| P00 | mid | EVET | W | üst | 24 | 0.576 | 1.000 | GÜVENSİZ | 0 | KALDI | | | |
| P00 | mid | EVET | W | alt | 24 | 0.437 | 1.025 | GÜVENSİZ | 0 | KALDI | | | |
| P00 | mid | EVET | G+W | tümü | 48 | | 1.0000 (E27 üst) | güvenli | | | 1.0000 (E27 üst) | 0 | GEÇTİ |
| P00 | big | EVET | G | üst | 24 | 1.000 | 1.000 | eşik içi | 0 | GEÇTİ | | | |
| P00 | big | EVET | G | alt | 24 | 1.000 | 1.014 | eşik içi | 0 | GEÇTİ | | | |
| P00 | big | EVET | W | üst | 24 | 1.000 | 1.000 | eşik içi | 0 | GEÇTİ | | | |
| P00 | big | EVET | W | alt | 24 | 1.000 | 1.020 | eşik içi | 0 | GEÇTİ | | | |
| P00 | big | EVET | G+W | tümü | 48 | | 1.0000 (E28 üst) | güvenli | | | 1.0000 (E28 üst) | 0 | GEÇTİ |
| P00 | min | HAYIR (kolon DcrMax 1.528; AsTop/AsBot Infinity) | G | üst | 20 | 0.789 | 2.480 | GÜVENLİ/GÜVENSİZ | 4 | KALDI | | | |
| P00 | min | HAYIR (kolon DcrMax 1.528; AsTop/AsBot Infinity) | G | alt | 24 | 0.275 | 1.000 | GÜVENSİZ | 0 | KALDI | | | |
| P00 | min | HAYIR (kolon DcrMax 1.528; AsTop/AsBot Infinity) | W | üst | 24 | 0.766 | 2.001 | GÜVENLİ/GÜVENSİZ | 0 | KALDI | | | |
| P00 | min | HAYIR (kolon DcrMax 1.528; AsTop/AsBot Infinity) | W | alt | 24 | 0.643 | 1.007 | GÜVENSİZ | 0 | KALDI | | | |
| P00 | min | HAYIR (kolon DcrMax 1.528; AsTop/AsBot Infinity) | G+W | tümü | 24 | | 3.6386 (E27 alt) | GÜVENSİZ (ETABS > sağlanan) | | | 3.6386 (E27 alt) | 4 | KALDI |
| P00 | ort | EVET | G | üst | 24 | 1.000 | 1.000 | eşik içi | 0 | GEÇTİ | | | |
| P00 | ort | EVET | G | alt | 24 | 1.000 | 1.004 | eşik içi | 0 | GEÇTİ | | | |
| P00 | ort | EVET | W | üst | 24 | 1.000 | 1.000 | eşik içi | 0 | GEÇTİ | | | |
| P00 | ort | EVET | W | alt | 24 | 1.000 | 1.022 | eşik içi | 0 | GEÇTİ | | | |
| P00 | ort | EVET | G+W | tümü | 48 | | 1.0000 (E27 üst) | GÜVENSİZ (ETABS > sağlanan) | | | 1.0000 (E27 üst) | 2 | KALDI |

## 2. CD2 (V2b tanımı, ağırlıksız) ve CD2b (ağırlıklı: ETABS D/C >= 0,5 x oturum kritik D/C; program/ETABS >= 0,95); SDC x çerçeve tipi 2x2 (yalnız mid)

CD2b tanımı iç Critic önerisindendir ("ETABS D/C ≥ 0,5 × kritik"); sonuçlara bakılmadan bu betikte sabitlendi; eşik 0,95 (CD2 ile aynı). 
Sürekli özet: program/ETABS D/C oranı yüzdelikleri (ETABS D/C > 0,02 satırları).

| Küme | Tasarım/koşu | SDC | Çerçeve tipi atanmış | Oturum | maks ETABS D/C | CD1 ihlal | CD2 min oran (< 0,95 satır) | CD2 durum | CD2b satır (≥0,5×kritik) | CD2b min oran | CD2b durum | CD3 fark % | oran p5 / p50 / p95 | CD3 durum |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| P75 | mid | A | evet | G | 0.8304 | 0 | 0.939 (14) | KALDI | 264 | 0.939 | KALDI | 0.65 | 0.952 / 1.043 / 1.118 | GEÇTİ |
| P75 | mid | A | evet | W | 0.9122 | 0 | 0.940 (2) | KALDI | 41 | 0.962 | GEÇTİ | -4.63 | 0.992 / 1.078 / 1.154 | GEÇTİ |
| P75 | big | A | evet | G | 0.3424 | 0 | 0.988 (0) | GEÇTİ | 339 | 0.991 | GEÇTİ | -10.97 | 0.993 / 1.092 / 1.402 | GEÇTİ |
| P75 | big | A | evet | W | 0.3409 | 0 | 0.968 (0) | GEÇTİ | 61 | 0.968 | GEÇTİ | -44.58 | 0.997 / 1.098 / 1.447 | GEÇTİ |
| P75 | min | A | evet | G | 1.3555 | 0 | 0.994 (0) | GEÇTİ | 342 | 0.995 | GEÇTİ | -12.69 | 1.007 / 1.067 / 1.121 | GEÇTİ |
| P75 | min | A | evet | W | 1.3386 | 0 | 1.007 (0) | GEÇTİ | 57 | 1.007 | GEÇTİ | -10.28 | 1.011 / 1.065 / 1.123 | GEÇTİ |
| P75 | ort | A | evet | G | 0.7565 | 0 | 0.944 (1) | KALDI | 186 | 0.971 | GEÇTİ | -0.03 | 0.978 / 1.086 / 1.344 | GEÇTİ |
| P75 | ort | A | evet | W | 0.8160 | 0 | 0.955 (0) | GEÇTİ | 34 | 0.999 | GEÇTİ | -11.44 | 0.999 / 1.105 / 1.373 | GEÇTİ |
| P75 | mid_sdcD | D | hayır | G | 0.8407 | 0 | 0.937 (26) | KALDI | 264 | 0.937 | KALDI | 1.88 | 0.950 / 1.045 / 1.116 | GEÇTİ |
| P75 | mid_sdcD | D | hayır | W | 0.9234 | 0 | 0.936 (2) | KALDI | 40 | 0.962 | GEÇTİ | -3.36 | 0.982 / 1.086 / 1.150 | GEÇTİ |
| V2c | mid_sdcD_assign | D | evet | G | 0.8407 | 0 | 0.937 (26) | KALDI | 264 | 0.937 | KALDI | 1.88 | 0.950 / 1.045 / 1.116 | GEÇTİ |
| V2c | mid_sdcD_assign | D | evet | W | 0.9234 | 0 | 0.936 (2) | KALDI | 41 | 0.962 | GEÇTİ | -3.36 | 0.982 / 1.074 / 1.140 | GEÇTİ |
| V2c | mid_sdcA_default | A | hayır | G | 0.8304 | 0 | 0.939 (14) | KALDI | 264 | 0.939 | KALDI | 0.65 | 0.952 / 1.043 / 1.118 | GEÇTİ |
| V2c | mid_sdcA_default | A | hayır | W | 0.9122 | 0 | 0.940 (2) | KALDI | 41 | 0.962 | GEÇTİ | -4.63 | 0.992 / 1.086 / 1.154 | GEÇTİ |

**2x2 özet (mid; ETABS kritik D/C / CD2 min oran / CD2b min oran):**

| | çerçeve tipi atanmış (Ds, tip) | ETABS "program determined" |
|---|---|---|
| SDC = A | G: 0.8304 / 0.939 / 0.939; W: 0.9122 / 0.940 / 0.962 | G: 0.8304 / 0.939 / 0.939; W: 0.9122 / 0.940 / 0.962 |
| SDC = D | G: 0.8407 / 0.937 / 0.937; W: 0.9234 / 0.936 / 0.962 | G: 0.8407 / 0.937 / 0.937; W: 0.9234 / 0.936 / 0.962 |

## 3. Özet (V2c kapı satırları)

| Küme | Tasarım/koşu | Kapı | Oturum | Durum | Ölçülen |
|---|---|---|---|---|---|
| P75 | mid | V2c-B1 | G-üst | KALDI | 0.693-1.000; sentinel 0; GÜVENSİZ; uygun=True |
| P75 | mid | V2c-B1 | G-alt | KALDI | 0.502-0.958; sentinel 0; GÜVENSİZ; uygun=True |
| P75 | mid | V2c-B1 | W-üst | KALDI | 0.576-1.000; sentinel 0; GÜVENSİZ; uygun=True |
| P75 | mid | V2c-B1 | W-alt | KALDI | 0.437-1.025; sentinel 0; GÜVENSİZ; uygun=True |
| P75 | mid | V2c-B1b | G+W | KALDI | 1.3044; >1 yüz 8; uygun=True |
| P75 | big | V2c-B1 | G-üst | GEÇTİ | 1.000-1.000; sentinel 0; eşik içi; uygun=True |
| P75 | big | V2c-B1 | G-alt | KALDI | 0.803-0.982; sentinel 0; GÜVENSİZ; uygun=True |
| P75 | big | V2c-B1 | W-üst | GEÇTİ | 1.000-1.000; sentinel 0; eşik içi; uygun=True |
| P75 | big | V2c-B1 | W-alt | GEÇTİ | 1.000-1.020; sentinel 0; eşik içi; uygun=True |
| P75 | big | V2c-B1b | G+W | GEÇTİ | 1.0000; >1 yüz 0; uygun=True |
| P75 | min | V2c-B1 | G-üst | KALDI | 0.789-2.480; sentinel 4; GÜVENLİ/GÜVENSİZ; uygun=False |
| P75 | min | V2c-B1 | G-alt | KALDI | 0.275-0.929; sentinel 0; GÜVENSİZ; uygun=False |
| P75 | min | V2c-B1 | W-üst | KALDI | 0.766-2.001; sentinel 0; GÜVENLİ/GÜVENSİZ; uygun=False |
| P75 | min | V2c-B1 | W-alt | KALDI | 0.643-1.007; sentinel 0; GÜVENSİZ; uygun=False |
| P75 | min | V2c-B1b | G+W | KALDI | 3.6386; >1 yüz 4; uygun=False |
| P75 | ort | V2c-B1 | G-üst | GEÇTİ | 1.000-1.000; sentinel 0; eşik içi; uygun=True |
| P75 | ort | V2c-B1 | G-alt | KALDI | 0.749-0.959; sentinel 0; GÜVENSİZ; uygun=True |
| P75 | ort | V2c-B1 | W-üst | GEÇTİ | 1.000-1.000; sentinel 0; eşik içi; uygun=True |
| P75 | ort | V2c-B1 | W-alt | GEÇTİ | 1.000-1.022; sentinel 0; eşik içi; uygun=True |
| P75 | ort | V2c-B1b | G+W | KALDI | 1.3352; >1 yüz 6; uygun=True |
| P00 | mid | V2c-B1 | G-üst | KALDI | 0.693-1.000; sentinel 0; GÜVENSİZ; uygun=True |
| P00 | mid | V2c-B1 | G-alt | KALDI | 0.603-1.005; sentinel 0; GÜVENSİZ; uygun=True |
| P00 | mid | V2c-B1 | W-üst | KALDI | 0.576-1.000; sentinel 0; GÜVENSİZ; uygun=True |
| P00 | mid | V2c-B1 | W-alt | KALDI | 0.437-1.025; sentinel 0; GÜVENSİZ; uygun=True |
| P00 | mid | V2c-B1b | G+W | GEÇTİ | 1.0000; >1 yüz 0; uygun=True |
| P00 | big | V2c-B1 | G-üst | GEÇTİ | 1.000-1.000; sentinel 0; eşik içi; uygun=True |
| P00 | big | V2c-B1 | G-alt | GEÇTİ | 1.000-1.014; sentinel 0; eşik içi; uygun=True |
| P00 | big | V2c-B1 | W-üst | GEÇTİ | 1.000-1.000; sentinel 0; eşik içi; uygun=True |
| P00 | big | V2c-B1 | W-alt | GEÇTİ | 1.000-1.020; sentinel 0; eşik içi; uygun=True |
| P00 | big | V2c-B1b | G+W | GEÇTİ | 1.0000; >1 yüz 0; uygun=True |
| P00 | min | V2c-B1 | G-üst | KALDI | 0.789-2.480; sentinel 4; GÜVENLİ/GÜVENSİZ; uygun=False |
| P00 | min | V2c-B1 | G-alt | KALDI | 0.275-1.000; sentinel 0; GÜVENSİZ; uygun=False |
| P00 | min | V2c-B1 | W-üst | KALDI | 0.766-2.001; sentinel 0; GÜVENLİ/GÜVENSİZ; uygun=False |
| P00 | min | V2c-B1 | W-alt | KALDI | 0.643-1.007; sentinel 0; GÜVENSİZ; uygun=False |
| P00 | min | V2c-B1b | G+W | KALDI | 3.6386; >1 yüz 4; uygun=False |
| P00 | ort | V2c-B1 | G-üst | GEÇTİ | 1.000-1.000; sentinel 0; eşik içi; uygun=True |
| P00 | ort | V2c-B1 | G-alt | GEÇTİ | 1.000-1.004; sentinel 0; eşik içi; uygun=True |
| P00 | ort | V2c-B1 | W-üst | GEÇTİ | 1.000-1.000; sentinel 0; eşik içi; uygun=True |
| P00 | ort | V2c-B1 | W-alt | GEÇTİ | 1.000-1.022; sentinel 0; eşik içi; uygun=True |
| P00 | ort | V2c-B1b | G+W | KALDI | 1.0000; >1 yüz 2; uygun=True |
| P75 | mid | V2c-CD2b | G | KALDI | 0.939 (satır 264); CD2 KALDI 0.939; CD3 0.65% |
| P75 | mid | V2c-CD2b | W | GEÇTİ | 0.962 (satır 41); CD2 KALDI 0.940; CD3 -4.63% |
| P75 | big | V2c-CD2b | G | GEÇTİ | 0.991 (satır 339); CD2 GEÇTİ 0.988; CD3 -10.97% |
| P75 | big | V2c-CD2b | W | GEÇTİ | 0.968 (satır 61); CD2 GEÇTİ 0.968; CD3 -44.58% |
| P75 | min | V2c-CD2b | G | GEÇTİ | 0.995 (satır 342); CD2 GEÇTİ 0.994; CD3 -12.69% |
| P75 | min | V2c-CD2b | W | GEÇTİ | 1.007 (satır 57); CD2 GEÇTİ 1.007; CD3 -10.28% |
| P75 | ort | V2c-CD2b | G | GEÇTİ | 0.971 (satır 186); CD2 KALDI 0.944; CD3 -0.03% |
| P75 | ort | V2c-CD2b | W | GEÇTİ | 0.999 (satır 34); CD2 GEÇTİ 0.955; CD3 -11.44% |
| P75 | mid_sdcD | V2c-CD2b | G | KALDI | 0.937 (satır 264); CD2 KALDI 0.937; CD3 1.88% |
| P75 | mid_sdcD | V2c-CD2b | W | GEÇTİ | 0.962 (satır 40); CD2 KALDI 0.936; CD3 -3.36% |
| V2c | mid_sdcD_assign | V2c-CD2b | G | KALDI | 0.937 (satır 264); CD2 KALDI 0.937; CD3 1.88% |
| V2c | mid_sdcD_assign | V2c-CD2b | W | GEÇTİ | 0.962 (satır 41); CD2 KALDI 0.936; CD3 -3.36% |
| V2c | mid_sdcA_default | V2c-CD2b | G | KALDI | 0.939 (satır 264); CD2 KALDI 0.939; CD3 0.65% |
| V2c | mid_sdcA_default | V2c-CD2b | W | GEÇTİ | 0.962 (satır 41); CD2 KALDI 0.940; CD3 -4.63% |
