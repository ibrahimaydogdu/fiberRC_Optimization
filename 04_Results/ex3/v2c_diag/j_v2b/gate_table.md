# Ö3 V2b D/C turu: kapı tablosu (EK-2 eşikleri, koşudan önce donduruldu)

Etiket: ETABS-EŞLEMELİ (kimlik/uygulama testi; "bağımsız doğrulama" DEĞİL). Eşik değiştirilmedi. Hiçbir sayı makale bulgusu değildir.


## Tasarım mid

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V2b-PREF-J | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V2b-COMBO-DEF-J | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V2b-COMBO-FZ-J | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2245.020 FEM 2245.020); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V2b-COMBO-FE4-J | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00016 (G05) | ≤ %0,1 | GEÇTİ |
| V2b-PREF-J | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V2b-COMBO-DEF-J | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V2b-COMBO-FZ-J | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2091.420 FEM 2091.420); ΣFh %0.00000 W06 | ≤ %0,1 | GEÇTİ |
| V2b-COMBO-FE4-J | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00022 (W06) | ≤ %0,1 | GEÇTİ |
| V2b-CD1 | G | ETABS D/C > 1 olup program ≤ 1 (kolon x kombinasyon; 414 satır) | 0 | = 0 | GEÇTİ |
| V2b-CD2 | G | program/ETABS D/C (ETABS D/C > 0,02; 414 satır) | min 0.939 (G01 E17), max 1.144 (G08 E2); < 0,95 olan 14 satır | min ≥ 0,95; max BİLGİ | KALDI |
| V2b-CD3 | G | kritik D/C: ETABS 0.8304, program 0.8247 | (ETABS−program)/ETABS = 0.68 % | ≤ %5 | GEÇTİ |
| V2b-CD1 | W | ETABS D/C > 1 olup program ≤ 1 (kolon x kombinasyon; 108 satır) | 0 | = 0 | GEÇTİ |
| V2b-CD2 | W | program/ETABS D/C (ETABS D/C > 0,02; 108 satır) | min 0.939 (W05 E11), max 1.229 (W06 E15); < 0,95 olan 2 satır | min ≥ 0,95; max BİLGİ | KALDI |
| V2b-CD3 | W | kritik D/C: ETABS 0.9122, program 0.9541 | (ETABS−program)/ETABS = -4.59 % | ≤ %5 | GEÇTİ |
| V2b-B1 | G | gerekli As program/ETABS (zarf; ETABS As > 50 mm²; 48 yüz) | min 0.502 (E29 alt), max 1.000 (E38 üst); nt = 0 programı: min 0.502 max 1.000 | 0,98–1,10 | KALDI |
| V2b-B2 | G | gravite Av/s ETABS-formu program/ETABS (zarf; 24 kiriş) | min 0.941 (E27), max 1.000 (E19) | 0,98–1,02 | KALDI |
| V2b-B1 | W | gerekli As program/ETABS (zarf; ETABS As > 50 mm²; 48 yüz) | min 0.437 (E38 alt), max 1.026 (E25 alt); nt = 0 programı: min 0.437 max 1.026 | 0,98–1,10 | KALDI |
| V2b-B1b | G+W | ETABS gerekli As / programın sağladığı As (iki oturum zarfı; 48 yüz) | max 1.3045 (E27 alt); > 1 olan 10 yüz | ≤ 1 (tautoloji uyarısı) | KALDI |
| V2b-B2b | G+W | ETABS ham Av/s / programın sağladığı Av/s (iki oturum zarfı; 24 kiriş) | max 0.6099 (E21) | ≤ 1 (istasyon ayrılamaz: BİLGİ) | GEÇTİ |

## Tasarım big

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V2b-PREF-J | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V2b-COMBO-DEF-J | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V2b-COMBO-FZ-J | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2807.520 FEM 2807.520); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V2b-COMBO-FE4-J | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00019 (G06) | ≤ %0,1 | GEÇTİ |
| V2b-PREF-J | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V2b-COMBO-DEF-J | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V2b-COMBO-FZ-J | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2653.920 FEM 2653.920); ΣFh %0.00000 W01 | ≤ %0,1 | GEÇTİ |
| V2b-COMBO-FE4-J | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00022 (W06) | ≤ %0,1 | GEÇTİ |
| V2b-CD1 | G | ETABS D/C > 1 olup program ≤ 1 (kolon x kombinasyon; 414 satır) | 0 | = 0 | GEÇTİ |
| V2b-CD2 | G | program/ETABS D/C (ETABS D/C > 0,02; 414 satır) | min 0.988 (G14 E14), max 1.404 (G01 E12); < 0,95 olan 0 satır | min ≥ 0,95; max BİLGİ | GEÇTİ |
| V2b-CD3 | G | kritik D/C: ETABS 0.3424, program 0.3800 | (ETABS−program)/ETABS = -10.99 % | ≤ %5 | GEÇTİ |
| V2b-CD1 | W | ETABS D/C > 1 olup program ≤ 1 (kolon x kombinasyon; 108 satır) | 0 | = 0 | GEÇTİ |
| V2b-CD2 | W | program/ETABS D/C (ETABS D/C > 0,02; 108 satır) | min 0.968 (W05 E17), max 1.458 (W03 E12); < 0,95 olan 0 satır | min ≥ 0,95; max BİLGİ | GEÇTİ |
| V2b-CD3 | W | kritik D/C: ETABS 0.3409, program 0.4930 | (ETABS−program)/ETABS = -44.61 % | ≤ %5 | GEÇTİ |
| V2b-B1 | G | gerekli As program/ETABS (zarf; ETABS As > 50 mm²; 48 yüz) | min 0.802 (E27 alt), max 1.000 (E41 üst); nt = 0 programı: min 0.802 max 1.000 | 0,98–1,10 | KALDI |
| V2b-B2 | G | gravite Av/s ETABS-formu program/ETABS (zarf; 12 kiriş) | min 1.000 (E19), max 1.000 (E19) | 0,98–1,02 | GEÇTİ |
| V2b-B1 | W | gerekli As program/ETABS (zarf; ETABS As > 50 mm²; 48 yüz) | min 1.000 (E40 üst), max 1.020 (E25 alt); nt = 0 programı: min 1.000 max 1.020 | 0,98–1,10 | GEÇTİ |
| V2b-B1b | G+W | ETABS gerekli As / programın sağladığı As (iki oturum zarfı; 48 yüz) | max 1.0000 (E28 üst); > 1 olan 2 yüz | ≤ 1 (tautoloji uyarısı) | KALDI |
| V2b-B2b | G+W | ETABS ham Av/s / programın sağladığı Av/s (iki oturum zarfı; 24 kiriş) | max 0.5730 (E19) | ≤ 1 (istasyon ayrılamaz: BİLGİ) | GEÇTİ |

## Tasarım min

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V2b-PREF-J | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 150 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V2b-COMBO-DEF-J | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V2b-COMBO-FZ-J | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2074.245 FEM 2074.245); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V2b-COMBO-FE4-J | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00023 (G07) | ≤ %0,1 | GEÇTİ |
| V2b-PREF-J | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 150 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V2b-COMBO-DEF-J | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V2b-COMBO-FZ-J | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1440.484 FEM 1440.484); ΣFh %0.00000 W05 | ≤ %0,1 | GEÇTİ |
| V2b-COMBO-FE4-J | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00029 (W06) | ≤ %0,1 | GEÇTİ |
| V2b-CD1 | G | ETABS D/C > 1 olup program ≤ 1 (kolon x kombinasyon; 414 satır) | 0 | = 0 | GEÇTİ |
| V2b-CD2 | G | program/ETABS D/C (ETABS D/C > 0,02; 414 satır) | min 0.993 (G23 E5), max 1.159 (G09 E5); < 0,95 olan 0 satır | min ≥ 0,95; max BİLGİ | GEÇTİ |
| V2b-CD3 | G | kritik D/C: ETABS 1.3555, program 1.5274 | (ETABS−program)/ETABS = -12.67 % | ≤ %5 | GEÇTİ |
| V2b-CD1 | W | ETABS D/C > 1 olup program ≤ 1 (kolon x kombinasyon; 108 satır) | 0 | = 0 | GEÇTİ |
| V2b-CD2 | W | program/ETABS D/C (ETABS D/C > 0,02; 108 satır) | min 1.006 (W03 E15), max 1.139 (W01 E5); < 0,95 olan 0 satır | min ≥ 0,95; max BİLGİ | GEÇTİ |
| V2b-CD3 | W | kritik D/C: ETABS 1.3386, program 1.4762 | (ETABS−program)/ETABS = -10.28 % | ≤ %5 | GEÇTİ |
| V2b-B1 | G | gerekli As program/ETABS (zarf; ETABS As > 50 mm²; 48 yüz) | min 0.275 (E27 alt), max 683960.017 (E27 üst); nt = 0 programı: min 0.275 max 683960.017 | 0,98–1,10 | KALDI |
| V2b-B2 | G | gravite Av/s ETABS-formu program/ETABS (zarf; 24 kiriş) | min 0.943 (E39), max 4.730 (E38) | 0,98–1,02 | KALDI |
| V2b-B1 | W | gerekli As program/ETABS (zarf; ETABS As > 50 mm²; 48 yüz) | min 0.643 (E32 alt), max 2.000 (E21 üst); nt = 0 programı: min 0.643 max 2.000 | 0,98–1,10 | KALDI |
| V2b-B1b | G+W | ETABS gerekli As / programın sağladığı As (iki oturum zarfı; 48 yüz) | max 3.6386 (E27 alt); > 1 olan 4 yüz | ≤ 1 (tautoloji uyarısı) | KALDI |
| V2b-B2b | G+W | ETABS ham Av/s / programın sağladığı Av/s (iki oturum zarfı; 24 kiriş) | max 0.7892 (E22) | ≤ 1 (istasyon ayrılamaz: BİLGİ) | GEÇTİ |

## Tasarım ort

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V2b-PREF-J | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V2b-COMBO-DEF-J | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V2b-COMBO-FZ-J | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2282.895 FEM 2282.895); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V2b-COMBO-FE4-J | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00031 (G05) | ≤ %0,1 | GEÇTİ |
| V2b-PREF-J | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V2b-COMBO-DEF-J | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V2b-COMBO-FZ-J | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1596.971 FEM 1596.971); ΣFh %0.00000 W06 | ≤ %0,1 | GEÇTİ |
| V2b-COMBO-FE4-J | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00038 (W04) | ≤ %0,1 | GEÇTİ |
| V2b-CD1 | G | ETABS D/C > 1 olup program ≤ 1 (kolon x kombinasyon; 414 satır) | 0 | = 0 | GEÇTİ |
| V2b-CD2 | G | program/ETABS D/C (ETABS D/C > 0,02; 414 satır) | min 0.944 (G11 E4), max 1.346 (G21 E16); < 0,95 olan 1 satır | min ≥ 0,95; max BİLGİ | KALDI |
| V2b-CD3 | G | kritik D/C: ETABS 0.7565, program 0.7579 | (ETABS−program)/ETABS = -0.18 % | ≤ %5 | GEÇTİ |
| V2b-CD1 | W | ETABS D/C > 1 olup program ≤ 1 (kolon x kombinasyon; 108 satır) | 0 | = 0 | GEÇTİ |
| V2b-CD2 | W | program/ETABS D/C (ETABS D/C > 0,02; 108 satır) | min 0.955 (W02 E6), max 1.396 (W03 E17); < 0,95 olan 0 satır | min ≥ 0,95; max BİLGİ | GEÇTİ |
| V2b-CD3 | W | kritik D/C: ETABS 0.8160, program 0.9094 | (ETABS−program)/ETABS = -11.44 % | ≤ %5 | GEÇTİ |
| V2b-B1 | G | gerekli As program/ETABS (zarf; ETABS As > 50 mm²; 48 yüz) | min 0.749 (E27 alt), max 1.000 (E33 üst); nt = 0 programı: min 0.749 max 1.000 | 0,98–1,10 | KALDI |
| V2b-B2 | G | gravite Av/s ETABS-formu program/ETABS (zarf; 20 kiriş) | min 0.949 (E22), max 0.981 (E25) | 0,98–1,02 | KALDI |
| V2b-B1 | W | gerekli As program/ETABS (zarf; ETABS As > 50 mm²; 48 yüz) | min 1.000 (E32 üst), max 1.022 (E29 alt); nt = 0 programı: min 1.000 max 1.022 | 0,98–1,10 | GEÇTİ |
| V2b-B1b | G+W | ETABS gerekli As / programın sağladığı As (iki oturum zarfı; 48 yüz) | max 1.3352 (E27 alt); > 1 olan 4 yüz | ≤ 1 (tautoloji uyarısı) | KALDI |
| V2b-B2b | G+W | ETABS ham Av/s / programın sağladığı Av/s (iki oturum zarfı; 24 kiriş) | max 0.5178 (E22) | ≤ 1 (istasyon ayrılamaz: BİLGİ) | GEÇTİ |

## V2b-DS (δs eşlemesi; EK-2 eşiği: mutlak fark ≤ 0,02; ds_<tasarım>/console_ds_<tasarım>.txt)

| Tasarım | Kapı | Oturum | Ölçülen: maks mutlak fark (ETABS büyütme − 1/(1−Q)) | Eşik | Durum | Programın kullandığı δs (BİLGİ: sınıf) |
|---|---|---|---|---|---|---|

## Özet (kapı x tasarım)

| Tasarım | Kapı | Oturum | Durum | Ölçülen |
|---|---|---|---|---|
| mid | V2b-PREF-J | G | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| mid | V2b-COMBO-DEF-J | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| mid | V2b-COMBO-FZ-J | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2245.020 FEM 2245.020); ΣFh %0.00000  |
| mid | V2b-COMBO-FE4-J | G | GEÇTİ | maks bağıl fark %0.00016 (G05) |
| mid | V2b-PREF-J | W | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| mid | V2b-COMBO-DEF-J | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| mid | V2b-COMBO-FZ-J | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2091.420 FEM 2091.420); ΣFh %0.00000 W06 |
| mid | V2b-COMBO-FE4-J | W | GEÇTİ | maks bağıl fark %0.00022 (W06) |
| mid | V2b-CD1 | G | GEÇTİ | 0 |
| mid | V2b-CD2 | G | KALDI | 0.939 |
| mid | V2b-CD3 | G | GEÇTİ | 0.68 |
| mid | V2b-CD1 | W | GEÇTİ | 0 |
| mid | V2b-CD2 | W | KALDI | 0.939 |
| mid | V2b-CD3 | W | GEÇTİ | -4.59 |
| mid | V2b-B1 | G | KALDI | 0.502-1.000 |
| mid | V2b-B2 | G | KALDI | 0.941-1.000 |
| mid | V2b-B1 | W | KALDI | 0.437-1.026 |
| mid | V2b-B1b | G+W | KALDI | 1.3045 |
| mid | V2b-B2b | G+W | GEÇTİ | 0.6099 |
| big | V2b-PREF-J | G | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| big | V2b-COMBO-DEF-J | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| big | V2b-COMBO-FZ-J | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2807.520 FEM 2807.520); ΣFh %0.00000  |
| big | V2b-COMBO-FE4-J | G | GEÇTİ | maks bağıl fark %0.00019 (G06) |
| big | V2b-PREF-J | W | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| big | V2b-COMBO-DEF-J | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| big | V2b-COMBO-FZ-J | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2653.920 FEM 2653.920); ΣFh %0.00000 W01 |
| big | V2b-COMBO-FE4-J | W | GEÇTİ | maks bağıl fark %0.00022 (W06) |
| big | V2b-CD1 | G | GEÇTİ | 0 |
| big | V2b-CD2 | G | GEÇTİ | 0.988 |
| big | V2b-CD3 | G | GEÇTİ | -10.99 |
| big | V2b-CD1 | W | GEÇTİ | 0 |
| big | V2b-CD2 | W | GEÇTİ | 0.968 |
| big | V2b-CD3 | W | GEÇTİ | -44.61 |
| big | V2b-B1 | G | KALDI | 0.802-1.000 |
| big | V2b-B2 | G | GEÇTİ | 1.000-1.000 |
| big | V2b-B1 | W | GEÇTİ | 1.000-1.020 |
| big | V2b-B1b | G+W | KALDI | 1.0000 |
| big | V2b-B2b | G+W | GEÇTİ | 0.5730 |
| min | V2b-PREF-J | G | GEÇTİ | 150 overwrite, fark 0; SDC 1 |
| min | V2b-COMBO-DEF-J | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| min | V2b-COMBO-FZ-J | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2074.245 FEM 2074.245); ΣFh %0.00000  |
| min | V2b-COMBO-FE4-J | G | GEÇTİ | maks bağıl fark %0.00023 (G07) |
| min | V2b-PREF-J | W | GEÇTİ | 150 overwrite, fark 0; SDC 1 |
| min | V2b-COMBO-DEF-J | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| min | V2b-COMBO-FZ-J | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1440.484 FEM 1440.484); ΣFh %0.00000 W05 |
| min | V2b-COMBO-FE4-J | W | GEÇTİ | maks bağıl fark %0.00029 (W06) |
| min | V2b-CD1 | G | GEÇTİ | 0 |
| min | V2b-CD2 | G | GEÇTİ | 0.993 |
| min | V2b-CD3 | G | GEÇTİ | -12.67 |
| min | V2b-CD1 | W | GEÇTİ | 0 |
| min | V2b-CD2 | W | GEÇTİ | 1.006 |
| min | V2b-CD3 | W | GEÇTİ | -10.28 |
| min | V2b-B1 | G | KALDI | 0.275-683960.017 |
| min | V2b-B2 | G | KALDI | 0.943-4.730 |
| min | V2b-B1 | W | KALDI | 0.643-2.000 |
| min | V2b-B1b | G+W | KALDI | 3.6386 |
| min | V2b-B2b | G+W | GEÇTİ | 0.7892 |
| ort | V2b-PREF-J | G | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| ort | V2b-COMBO-DEF-J | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| ort | V2b-COMBO-FZ-J | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2282.895 FEM 2282.895); ΣFh %0.00000  |
| ort | V2b-COMBO-FE4-J | G | GEÇTİ | maks bağıl fark %0.00031 (G05) |
| ort | V2b-PREF-J | W | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| ort | V2b-COMBO-DEF-J | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| ort | V2b-COMBO-FZ-J | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1596.971 FEM 1596.971); ΣFh %0.00000 W06 |
| ort | V2b-COMBO-FE4-J | W | GEÇTİ | maks bağıl fark %0.00038 (W04) |
| ort | V2b-CD1 | G | GEÇTİ | 0 |
| ort | V2b-CD2 | G | KALDI | 0.944 |
| ort | V2b-CD3 | G | GEÇTİ | -0.18 |
| ort | V2b-CD1 | W | GEÇTİ | 0 |
| ort | V2b-CD2 | W | GEÇTİ | 0.955 |
| ort | V2b-CD3 | W | GEÇTİ | -11.44 |
| ort | V2b-B1 | G | KALDI | 0.749-1.000 |
| ort | V2b-B2 | G | KALDI | 0.949-0.981 |
| ort | V2b-B1 | W | GEÇTİ | 1.000-1.022 |
| ort | V2b-B1b | G+W | KALDI | 1.3352 |
| ort | V2b-B2b | G+W | GEÇTİ | 0.5178 |
