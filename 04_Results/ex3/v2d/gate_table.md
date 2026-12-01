# Ö3 V2d kapı tablosu (GATES_V4; 2026-11-23)

Etiket: İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. ETABS-EŞLEMELİ kimlik/uygulama testi; **"bağımsız doğrulama" DEĞİL**; hiçbir sayı makale bulgusu değildir; "doğrulandı" yok. Eşikler GATES_V4.md ile (oynatılmadı). Birincil = P00 (PatLLF 0); P75 (PatLLF 0,75) zorunlu eşlik.


## big | PatLLF P00 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2807.520 FEM 2807.520); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00019 (G06) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2653.920 FEM 2653.920); ΣFh %0.00000 W05 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00022 (W06) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0000 (E41); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E39), max 1.0144 (E31); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0000 (E38); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0204 (E25); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.000001 (E28 üst); tolerans dışı 0 yüz | ≤ 1 + R-TOL | GEÇTİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.5730 (E19); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 12 kiriş) | min 1.0000 (E19), max 1.0000 (E19); band dışı 0 | 0,98–1,02 (+ R-TOL) | GEÇTİ |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.988 (0 satır < 0,95; 414 satır) | min ≥ 0,95 | GEÇTİ |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 339 satır, min oran 0.991 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.3424 program 0.3800; (ETABS−program)/ETABS = -10.99 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.968 (0 satır < 0,95; 108 satır) | min ≥ 0,95 | GEÇTİ |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 61 satır, min oran 0.968 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.3409 program 0.4930; (ETABS−program)/ETABS = -44.61 % | ≤ %5 | GEÇTİ |

## big | PatLLF P75 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2807.520 FEM 2807.520); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00019 (G06) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2653.920 FEM 2653.920); ΣFh %0.00000 W04 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00022 (W06) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0000 (E37); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.8025 (E27), max 0.9816 (E31); band dışı 20; GÜVENSİZ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0000 (E38); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0204 (E25); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.000001 (E28 üst); tolerans dışı 0 yüz | ≤ 1 + R-TOL | GEÇTİ |
| V4-P75-EKSİK | G+W | P75: ETABS As > program sağlanan As + tolerans (eleman×yüz) | 0 yüz; eksik çelik ≈ 0.00 kg (yalnız eksik, eleman boyu x ρ çelik) | BİLGİ | BİLGİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.5730 (E19); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 12 kiriş) | min 1.0000 (E19), max 1.0000 (E19); band dışı 0 | 0,98–1,02 (+ R-TOL) | GEÇTİ |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.988 (0 satır < 0,95; 414 satır) | min ≥ 0,95 | GEÇTİ |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 339 satır, min oran 0.991 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.3424 program 0.3800; (ETABS−program)/ETABS = -10.99 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.968 (0 satır < 0,95; 108 satır) | min ≥ 0,95 | GEÇTİ |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 61 satır, min oran 0.968 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.3409 program 0.4930; (ETABS−program)/ETABS = -44.61 % | ≤ %5 | GEÇTİ |

## mid | PatLLF P00 | sınıf K

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2245.020 FEM 2245.020); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00016 (G05) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2091.420 FEM 2091.420); ΣFh %0.00000 W06 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00022 (W06) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9990 (E25), max 1.0000 (E41); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9985 (E25), max 1.0056 (E32); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9986 (E38), max 1.0000 (E28); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9981 (E38), max 1.0255 (E25); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.000000 (E21 alt); tolerans dışı 0 yüz | ≤ 1 + R-TOL | GEÇTİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.6099 (E21); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9408 (E27), max 1.0000 (E19); band dışı 4 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | G | program Al / ETABS TLngRebar (4 kiriş) | min 0.9967 (E25), max 0.9967 (E30); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | G | program At/s (talep) / ETABS TTrnRebar (4 kiriş) | min 0.9943 (E30), max 0.9943 (E26); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | W | program Al / ETABS TLngRebar (4 kiriş) | min 0.9967 (E37), max 0.9967 (E42); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | W | program At/s (talep) / ETABS TTrnRebar (4 kiriş) | min 0.9943 (E37), max 0.9943 (E38); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.939 (14 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 264 satır, min oran 0.939 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.8304 program 0.8247; (ETABS−program)/ETABS = 0.68 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.939 (2 satır < 0,95; 108 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 41 satır, min oran 0.961 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.9122 program 0.9541; (ETABS−program)/ETABS = -4.59 % | ≤ %5 | GEÇTİ |

## mid | PatLLF P75 | sınıf K

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2245.020 FEM 2245.020); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00016 (G05) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2091.420 FEM 2091.420); ΣFh %0.00000 W06 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00022 (W06) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9990 (E26), max 1.0000 (E41); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.7666 (E27), max 0.9577 (E32); band dışı 24; GÜVENSİZ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9986 (E38), max 1.0000 (E28); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9981 (E38), max 1.0255 (E25); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.287642 (E21 alt); tolerans dışı 2 yüz | ≤ 1 + R-TOL | KALDI |
| V4-P75-EKSİK | G+W | P75: ETABS As > program sağlanan As + tolerans (eleman×yüz) | 2 yüz; eksik çelik ≈ 23.67 kg (yalnız eksik, eleman boyu x ρ çelik) | BİLGİ | BİLGİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.6099 (E21); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9408 (E27), max 1.0000 (E19); band dışı 4 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | G | program Al / ETABS TLngRebar (4 kiriş) | min 0.9967 (E25), max 0.9967 (E30); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | G | program At/s (talep) / ETABS TTrnRebar (4 kiriş) | min 0.9943 (E30), max 0.9943 (E26); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | W | program Al / ETABS TLngRebar (4 kiriş) | min 0.9967 (E37), max 0.9967 (E42); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | W | program At/s (talep) / ETABS TTrnRebar (4 kiriş) | min 0.9943 (E41), max 0.9943 (E37); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.939 (14 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 264 satır, min oran 0.939 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.8304 program 0.8247; (ETABS−program)/ETABS = 0.68 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.939 (2 satır < 0,95; 108 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 41 satır, min oran 0.961 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.9122 program 0.9541; (ETABS−program)/ETABS = -4.59 % | ≤ %5 | GEÇTİ |

## min | PatLLF P00 | sınıf M (kapı taşımaz; BİLGİ)

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 150 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2074.245 FEM 2074.245); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00023 (G07) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 150 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 1920.645 FEM 1920.645); ΣFh %0.00000 W05 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00029 (W06) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 20 yüz; sentinel 4) | min 0.9994 (E32), max 2.4802 (E33); band dışı 2; GÜVENLİ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.2748 (E27), max 1.0084 (E31); band dışı 4; GÜVENSİZ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9993 (E36), max 2.0004 (E21); band dışı 2; GÜVENLİ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9989 (E32), max 1.0137 (E25); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 24 yüz) | max 3.199641 (E27 alt); tolerans dışı 4 yüz | ≤ 1 + R-TOL | KALDI |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.6905 (E22); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9428 (E39), max 1.0114 (E37); band dışı 8 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | G | program Al / ETABS TLngRebar (18 kiriş) | min 0.9969 (E19), max 0.9987 (E26); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | G | program At/s (talep) / ETABS TTrnRebar (18 kiriş) | min 0.9952 (E24), max 0.9969 (E28); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | W | program Al / ETABS TLngRebar (12 kiriş) | min 0.9969 (E31), max 0.9984 (E38); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | W | program At/s (talep) / ETABS TTrnRebar (12 kiriş) | min 0.9952 (E36), max 0.9969 (E25); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.993 (0 satır < 0,95; 414 satır) | min ≥ 0,95 | GEÇTİ |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 342 satır, min oran 0.995 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 1.3555 program 1.5274; (ETABS−program)/ETABS = -12.67 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 1.006 (0 satır < 0,95; 108 satır) | min ≥ 0,95 | GEÇTİ |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 57 satır, min oran 1.006 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 1.3386 program 1.4762; (ETABS−program)/ETABS = -10.28 % | ≤ %5 | GEÇTİ |

## min | PatLLF P75 | sınıf M (kapı taşımaz; BİLGİ)

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 150 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2074.245 FEM 2074.245); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00023 (G06) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 150 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 1920.645 FEM 1920.645); ΣFh %0.00000 W02 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00029 (W06) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 20 yüz; sentinel 4) | min 0.9994 (E31), max 2.4802 (E33); band dışı 2; GÜVENLİ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.2748 (E27), max 0.9571 (E37); band dışı 24; GÜVENSİZ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9993 (E32), max 2.0004 (E21); band dışı 2; GÜVENLİ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9989 (E32), max 1.0137 (E25); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 24 yüz) | max 3.199641 (E27 alt); tolerans dışı 4 yüz | ≤ 1 + R-TOL | KALDI |
| V4-P75-EKSİK | G+W | P75: ETABS As > program sağlanan As + tolerans (eleman×yüz) | 4 yüz; eksik çelik ≈ 238.61 kg (yalnız eksik, eleman boyu x ρ çelik) | BİLGİ | BİLGİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.6905 (E22); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9428 (E39), max 1.0114 (E38); band dışı 8 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | G | program Al / ETABS TLngRebar (18 kiriş) | min 0.9969 (E19), max 0.9987 (E25); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | G | program At/s (talep) / ETABS TTrnRebar (18 kiriş) | min 0.9952 (E24), max 0.9969 (E28); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | W | program Al / ETABS TLngRebar (12 kiriş) | min 0.9969 (E31), max 0.9984 (E37); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | W | program At/s (talep) / ETABS TTrnRebar (12 kiriş) | min 0.9952 (E36), max 0.9969 (E25); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.993 (0 satır < 0,95; 414 satır) | min ≥ 0,95 | GEÇTİ |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 342 satır, min oran 0.995 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 1.3555 program 1.5274; (ETABS−program)/ETABS = -12.67 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 1.006 (0 satır < 0,95; 108 satır) | min ≥ 0,95 | GEÇTİ |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 57 satır, min oran 1.006 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 1.3386 program 1.4762; (ETABS−program)/ETABS = -10.28 % | ≤ %5 | GEÇTİ |

## n1 | PatLLF P00 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2173.320 FEM 2173.320); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00024 (G02) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2019.720 FEM 2019.720); ΣFh %0.00000 W01 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00023 (W06) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E33), max 1.0000 (E35); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E34), max 1.0328 (E31); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E28), max 1.0000 (E36); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E26), max 1.0374 (E23); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.000001 (E22 alt); tolerans dışı 0 yüz | ≤ 1 + R-TOL | GEÇTİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.6366 (E22); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9580 (E28), max 1.0000 (E19); band dışı 4 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.948 (11 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 250 satır, min oran 0.948 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.8382 program 0.8339; (ETABS−program)/ETABS = 0.52 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.930 (1 satır < 0,95; 108 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 39 satır, min oran 0.930 | ≥ 0,95 | KALDI |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.9482 program 0.9719; (ETABS−program)/ETABS = -2.50 % | ≤ %5 | GEÇTİ |

## n1 | PatLLF P75 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2173.320 FEM 2173.320); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00024 (G02) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2019.720 FEM 2019.720); ΣFh %0.00000 W05 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00023 (W06) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E33), max 1.0000 (E35); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.7442 (E27), max 1.0030 (E31); band dışı 20; GÜVENSİZ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E28), max 1.0000 (E36); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E26), max 1.0374 (E23); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.343693 (E27 alt); tolerans dışı 4 yüz | ≤ 1 + R-TOL | KALDI |
| V4-P75-EKSİK | G+W | P75: ETABS As > program sağlanan As + tolerans (eleman×yüz) | 4 yüz; eksik çelik ≈ 32.50 kg (yalnız eksik, eleman boyu x ρ çelik) | BİLGİ | BİLGİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.6366 (E22); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9580 (E28), max 1.0000 (E19); band dışı 4 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.948 (11 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 250 satır, min oran 0.948 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.8382 program 0.8339; (ETABS−program)/ETABS = 0.52 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.930 (1 satır < 0,95; 108 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 39 satır, min oran 0.930 | ≥ 0,95 | KALDI |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.9482 program 0.9719; (ETABS−program)/ETABS = -2.50 % | ≤ %5 | GEÇTİ |

## n2 | PatLLF P00 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2121.120 FEM 2121.120); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00037 (G05) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1475.640 FEM 1475.640); ΣFh %0.00000 W04 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00044 (W06) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0000 (E42); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E39), max 1.0341 (E32); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E39), max 1.0000 (E41); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0385 (E23); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.000002 (E27 alt); tolerans dışı 0 yüz | ≤ 1 + R-TOL | GEÇTİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.6865 (E21); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9390 (E33), max 1.0000 (E19); band dışı 6 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.901 (38 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 346 satır, min oran 0.901 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.7083 program 0.7329; (ETABS−program)/ETABS = -3.48 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.922 (6 satır < 0,95; 108 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 62 satır, min oran 0.922 | ≥ 0,95 | KALDI |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.8363 program 0.9390; (ETABS−program)/ETABS = -12.28 % | ≤ %5 | GEÇTİ |

## n2 | PatLLF P75 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2121.120 FEM 2121.120); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00037 (G05) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1475.640 FEM 1475.640); ΣFh %0.00000 W04 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00044 (W06) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0000 (E42); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.7859 (E28), max 1.0003 (E31); band dışı 20; GÜVENSİZ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E39), max 1.0000 (E37); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0385 (E19); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.272415 (E27 alt); tolerans dışı 4 yüz | ≤ 1 + R-TOL | KALDI |
| V4-P75-EKSİK | G+W | P75: ETABS As > program sağlanan As + tolerans (eleman×yüz) | 4 yüz; eksik çelik ≈ 27.01 kg (yalnız eksik, eleman boyu x ρ çelik) | BİLGİ | BİLGİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.6865 (E21); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9390 (E33), max 1.0000 (E19); band dışı 6 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.901 (38 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 346 satır, min oran 0.901 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.7083 program 0.7329; (ETABS−program)/ETABS = -3.48 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.922 (6 satır < 0,95; 108 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 62 satır, min oran 0.922 | ≥ 0,95 | KALDI |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.8363 program 0.9390; (ETABS−program)/ETABS = -12.28 % | ≤ %5 | GEÇTİ |

## n5 | PatLLF P00 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2133.720 FEM 2133.720); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00029 (G03) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 1980.120 FEM 1980.120); ΣFh %0.00000 W04 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00034 (W06) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0000 (E41); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0305 (E31); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E28), max 1.0000 (E36); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E39), max 1.0335 (E19); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.000001 (E21 alt); tolerans dışı 0 yüz | ≤ 1 + R-TOL | GEÇTİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.6823 (E21); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9384 (E33), max 1.0000 (E19); band dışı 6 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.929 (26 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 347 satır, min oran 0.929 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.7499 program 0.7578; (ETABS−program)/ETABS = -1.07 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.951 (0 satır < 0,95; 108 satır) | min ≥ 0,95 | GEÇTİ |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 65 satır, min oran 0.963 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.8786 program 0.9100; (ETABS−program)/ETABS = -3.56 % | ≤ %5 | GEÇTİ |

## n5 | PatLLF P75 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2133.720 FEM 2133.720); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00029 (G03) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 1980.120 FEM 1980.120); ΣFh %0.00000 W05 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00034 (W06) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0000 (E41); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.7726 (E27), max 1.0075 (E31); band dışı 20; GÜVENSİZ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E28), max 1.0000 (E36); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E39), max 1.0335 (E19); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.294256 (E27 alt); tolerans dışı 4 yüz | ≤ 1 + R-TOL | KALDI |
| V4-P75-EKSİK | G+W | P75: ETABS As > program sağlanan As + tolerans (eleman×yüz) | 4 yüz; eksik çelik ≈ 27.18 kg (yalnız eksik, eleman boyu x ρ çelik) | BİLGİ | BİLGİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.6823 (E21); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9384 (E33), max 1.0000 (E19); band dışı 6 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.929 (26 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 347 satır, min oran 0.929 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.7499 program 0.7578; (ETABS−program)/ETABS = -1.07 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.951 (0 satır < 0,95; 108 satır) | min ≥ 0,95 | GEÇTİ |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 65 satır, min oran 0.963 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.8786 program 0.9100; (ETABS−program)/ETABS = -3.56 % | ≤ %5 | GEÇTİ |

## n6 | PatLLF P00 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2124.270 FEM 2124.270); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00042 (G04) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1478.003 FEM 1478.003); ΣFh %0.00000 W06 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00056 (W04) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9989 (E29), max 1.0000 (E32); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E39), max 1.0321 (E33); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9989 (E42), max 1.0000 (E31); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9985 (E42), max 1.0320 (E19); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.000002 (E22 alt); tolerans dışı 0 yüz | ≤ 1 + R-TOL | GEÇTİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.7299 (E21); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9426 (E33), max 1.0000 (E19); band dışı 6 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | G | program Al / ETABS TLngRebar (4 kiriş) | min 0.9971 (E26), max 0.9971 (E30); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | G | program At/s (talep) / ETABS TTrnRebar (4 kiriş) | min 0.9986 (E30), max 0.9986 (E26); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | W | program Al / ETABS TLngRebar (4 kiriş) | min 0.9972 (E41), max 0.9972 (E37); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | W | program At/s (talep) / ETABS TTrnRebar (4 kiriş) | min 0.9986 (E41), max 0.9986 (E38); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.905 (55 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 346 satır, min oran 0.905 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.8354 program 0.8751; (ETABS−program)/ETABS = -4.75 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.912 (14 satır < 0,95; 108 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 60 satır, min oran 0.912 | ≥ 0,95 | KALDI |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.9611 program 0.9365; (ETABS−program)/ETABS = 2.55 % | ≤ %5 | GEÇTİ |

## n6 | PatLLF P75 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2124.270 FEM 2124.270); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00042 (G06) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 1970.670 FEM 1970.670); ΣFh %0.00000 W01 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00056 (W04) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9989 (E29), max 1.0000 (E32); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.7687 (E27), max 1.0057 (E31); band dışı 18; GÜVENSİZ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9989 (E42), max 1.0000 (E35); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9985 (E42), max 1.0320 (E23); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.196929 (E22 alt); tolerans dışı 2 yüz | ≤ 1 + R-TOL | KALDI |
| V4-P75-EKSİK | G+W | P75: ETABS As > program sağlanan As + tolerans (eleman×yüz) | 2 yüz; eksik çelik ≈ 13.68 kg (yalnız eksik, eleman boyu x ρ çelik) | BİLGİ | BİLGİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.7299 (E21); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9426 (E33), max 1.0000 (E19); band dışı 6 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | G | program Al / ETABS TLngRebar (4 kiriş) | min 0.9971 (E25), max 0.9971 (E30); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | G | program At/s (talep) / ETABS TTrnRebar (4 kiriş) | min 0.9986 (E30), max 0.9986 (E25); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | W | program Al / ETABS TLngRebar (4 kiriş) | min 0.9972 (E42), max 0.9972 (E37); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | W | program At/s (talep) / ETABS TTrnRebar (4 kiriş) | min 0.9986 (E41), max 0.9986 (E37); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.905 (55 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 346 satır, min oran 0.905 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.8354 program 0.8751; (ETABS−program)/ETABS = -4.75 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.912 (14 satır < 0,95; 108 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 60 satır, min oran 0.912 | ≥ 0,95 | KALDI |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.9611 program 0.9365; (ETABS−program)/ETABS = 2.55 % | ≤ %5 | GEÇTİ |

## n7 | PatLLF P00 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2121.120 FEM 2121.120); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00042 (G06) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1475.640 FEM 1475.640); ΣFh %0.00000 W04 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00054 (W04) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E33), max 1.0000 (E35); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E40), max 1.0321 (E32); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9989 (E42), max 1.0000 (E35); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9985 (E42), max 1.0343 (E23); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.000002 (E22 alt); tolerans dışı 0 yüz | ≤ 1 + R-TOL | GEÇTİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.7204 (E21); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9418 (E33), max 1.0000 (E19); band dışı 6 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | W | program Al / ETABS TLngRebar (4 kiriş) | min 0.9971 (E42), max 0.9971 (E38); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | W | program At/s (talep) / ETABS TTrnRebar (4 kiriş) | min 0.9986 (E41), max 0.9986 (E37); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.910 (56 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 346 satır, min oran 0.910 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.8006 program 0.7940; (ETABS−program)/ETABS = 0.83 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.935 (3 satır < 0,95; 108 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 58 satır, min oran 0.935 | ≥ 0,95 | KALDI |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.9192 program 0.9318; (ETABS−program)/ETABS = -1.38 % | ≤ %5 | GEÇTİ |

## n7 | PatLLF P75 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2121.120 FEM 2121.120); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00042 (G06) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1475.640 FEM 1475.640); ΣFh %0.00000 W02 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00054 (W04) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E33), max 1.0000 (E35); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.7743 (E27), max 1.0023 (E35); band dışı 18; GÜVENSİZ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9989 (E42), max 1.0000 (E31); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9985 (E42), max 1.0343 (E19); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.200423 (E21 alt); tolerans dışı 2 yüz | ≤ 1 + R-TOL | KALDI |
| V4-P75-EKSİK | G+W | P75: ETABS As > program sağlanan As + tolerans (eleman×yüz) | 2 yüz; eksik çelik ≈ 13.84 kg (yalnız eksik, eleman boyu x ρ çelik) | BİLGİ | BİLGİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.7204 (E21); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9418 (E33), max 1.0000 (E19); band dışı 6 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | W | program Al / ETABS TLngRebar (4 kiriş) | min 0.9971 (E41), max 0.9971 (E38); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | W | program At/s (talep) / ETABS TTrnRebar (4 kiriş) | min 0.9986 (E41), max 0.9986 (E38); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.910 (56 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 346 satır, min oran 0.910 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.8006 program 0.7940; (ETABS−program)/ETABS = 0.83 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.935 (3 satır < 0,95; 108 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 58 satır, min oran 0.935 | ≥ 0,95 | KALDI |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.9192 program 0.9318; (ETABS−program)/ETABS = -1.38 % | ≤ %5 | GEÇTİ |

## n9 | PatLLF P00 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2128.470 FEM 2128.470); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00040 (G04) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1481.153 FEM 1481.153); ΣFh %0.00000 W02 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00052 (W04) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E34), max 1.0000 (E32); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E21), max 1.0323 (E31); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9987 (E42), max 1.0000 (E36); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9985 (E42), max 1.0342 (E19); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.000002 (E21 alt); tolerans dışı 0 yüz | ≤ 1 + R-TOL | GEÇTİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.7257 (E21); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9425 (E33), max 1.0000 (E19); band dışı 6 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | W | program Al / ETABS TLngRebar (4 kiriş) | min 0.9971 (E42), max 0.9971 (E41); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | W | program At/s (talep) / ETABS TTrnRebar (4 kiriş) | min 0.9986 (E41), max 0.9986 (E38); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 2 (E41, E42) | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.910 (52 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 340 satır, min oran 0.910 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.7852 program 0.7852; (ETABS−program)/ETABS = -0.01 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.933 (4 satır < 0,95; 108 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 52 satır, min oran 0.933 | ≥ 0,95 | KALDI |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.9087 program 0.9274; (ETABS−program)/ETABS = -2.06 % | ≤ %5 | GEÇTİ |

## n9 | PatLLF P75 | sınıf U

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2128.470 FEM 2128.470); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00040 (G04) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 132 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1481.153 FEM 1481.153); ΣFh %0.00000 W02 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00052 (W04) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E34), max 1.0000 (E32); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.7422 (E28), max 1.0019 (E31); band dışı 18; GÜVENSİZ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9987 (E42), max 1.0000 (E36); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.9985 (E42), max 1.0342 (E19); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.200089 (E21 alt); tolerans dışı 2 yüz | ≤ 1 + R-TOL | KALDI |
| V4-P75-EKSİK | G+W | P75: ETABS As > program sağlanan As + tolerans (eleman×yüz) | 2 yüz; eksik çelik ≈ 13.80 kg (yalnız eksik, eleman boyu x ρ çelik) | BİLGİ | BİLGİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.7257 (E21); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 24 kiriş) | min 0.9425 (E33), max 1.0000 (E19); band dışı 6 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-AL | W | program Al / ETABS TLngRebar (4 kiriş) | min 0.9971 (E38), max 0.9971 (E37); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-AT | W | program At/s (talep) / ETABS TTrnRebar (4 kiriş) | min 0.9986 (E41), max 0.9986 (E37); band dışı 0 | 0,98–1,02 | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 2 (E41, E42) | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.910 (52 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 340 satır, min oran 0.910 | ≥ 0,95 | KALDI |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.7852 program 0.7852; (ETABS−program)/ETABS = -0.01 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.933 (4 satır < 0,95; 108 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 52 satır, min oran 0.933 | ≥ 0,95 | KALDI |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.9087 program 0.9274; (ETABS−program)/ETABS = -2.06 % | ≤ %5 | GEÇTİ |

## ort | PatLLF P00 | sınıf K

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2282.895 FEM 2282.895); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00031 (G05) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2129.295 FEM 2129.295); ΣFh %0.00000 W02 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00038 (W04) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E32), max 1.0000 (E33); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E19), max 1.0041 (E31); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E32), max 1.0000 (E34); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E36), max 1.0215 (E29); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.000000 (E27 alt); tolerans dışı 0 yüz | ≤ 1 + R-TOL | GEÇTİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.5178 (E22); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 20 kiriş) | min 0.9495 (E22), max 0.9806 (E25); band dışı 2 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.944 (1 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 186 satır, min oran 0.971 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.7565 program 0.7579; (ETABS−program)/ETABS = -0.18 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.955 (0 satır < 0,95; 108 satır) | min ≥ 0,95 | GEÇTİ |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 34 satır, min oran 0.999 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.8160 program 0.9094; (ETABS−program)/ETABS = -11.44 % | ≤ %5 | GEÇTİ |

## ort | PatLLF P75 | sınıf K

| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |
|---|---|---|---|---|---|
| V4-PREF | G | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | G | kombinasyon tanımı geri okuma | ETABS kombinasyon 23, FEM oturum 23, terim 197 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | G | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2282.895 FEM 2282.895); ΣFh %0.00000  | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | G | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00031 (G05) | ≤ %0,1 | GEÇTİ |
| V4-PREF | W | SDC, çerçeve tipi, K, lu oranı, Ds geri okuma | 114 overwrite, fark 0; SDC 1 | atanan = okunan | GEÇTİ |
| V4-COMBO-DEF | W | kombinasyon tanımı geri okuma | ETABS kombinasyon 6, FEM oturum 6, terim 40 | FEM ile eşit | GEÇTİ |
| V4-COMBO-FZ | W | kombinasyon taban ΣFz (ve rüzgârda ΣFx/ΣFy) ETABS ↔ Σ çarpan × FEM | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2129.295 FEM 2129.295); ΣFh %0.00000 W02 | ≤ %0,1 | GEÇTİ |
| V4-COMBO-FE4 | W | kombinasyon uç kuvvetleri (P V2 V3 T M2 M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM | maks bağıl fark %0.00038 (W04) | ≤ %0,1 | GEÇTİ |
| V4-B1 | G | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E32), max 1.0000 (E33); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | G | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 0.7489 (E27), max 0.9592 (E37); band dışı 24; GÜVENSİZ | 0,98–1,10 (+ R-TOL 1 mm²) | KALDI |
| V4-B1 | W | üst yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E32), max 1.0000 (E34); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1 | W | alt yüzü program(T1)/ETABS (zarf; 24 yüz; sentinel 0) | min 1.0000 (E36), max 1.0215 (E29); band dışı 0; eşik içi/tolerans içi | 0,98–1,10 (+ R-TOL 1 mm²) | GEÇTİ |
| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; 48 yüz) | max 1.335224 (E27 alt); tolerans dışı 4 yüz | ≤ 1 + R-TOL | KALDI |
| V4-P75-EKSİK | G+W | P75: ETABS As > program sağlanan As + tolerans (eleman×yüz) | 4 yüz; eksik çelik ≈ 32.96 kg (yalnız eksik, eleman boyu x ρ çelik) | BİLGİ | BİLGİ |
| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (24 kiriş) | max 0.5178 (E22); tolerans dışı 0 | ≤ 1 + R-TOL (BİLGİ) | GEÇTİ (BİLGİ) |
| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; 20 kiriş) | min 0.9495 (E22), max 0.9806 (E25); band dışı 2 | 0,98–1,02 (+ R-TOL) | KALDI |
| V4-T-ENV | G | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | G | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-T-ENV | W | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; 24 kiriş) | uyuşmazlık 0 (); eşik-yakını (±%2) muaf 0 () | = 0 (muaf: ±%2) | GEÇTİ |
| V4-T-DUY | W | |Tu/φTth − 1| ≤ %0,5 kiriş sayısı | 0 () | BİLGİ | BİLGİ |
| V4-CD1 | G | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | G | kolon D/C | program/ETABS min 0.944 (1 satır < 0,95; 414 satır) | min ≥ 0,95 | KALDI |
| V4-CD2b | G | kolon D/C | ETABS D/C ≥ 0,5×kritik: 186 satır, min oran 0.971 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | G | kolon D/C | kritik D/C ETABS 0.7565 program 0.7579; (ETABS−program)/ETABS = -0.18 % | ≤ %5 | GEÇTİ |
| V4-CD1 | W | kolon D/C | ETABS D/C > 1 ve program ≤ 1: 0 satır | = 0 | GEÇTİ |
| V4-CD2 | W | kolon D/C | program/ETABS min 0.955 (0 satır < 0,95; 108 satır) | min ≥ 0,95 | GEÇTİ |
| V4-CD2b | W | kolon D/C | ETABS D/C ≥ 0,5×kritik: 34 satır, min oran 0.999 | ≥ 0,95 | GEÇTİ |
| V4-CD3 | W | kolon D/C | kritik D/C ETABS 0.8160 program 0.9094; (ETABS−program)/ETABS = -11.44 % | ≤ %5 | GEÇTİ |

## Matris: kapı × tasarım (P00 / P75); tüm oturumlar birlikte

| Kapı | mid (K) | big (U) | ort (K) | min (M) | n1 (U) | n2 (U) | n5 (U) | n6 (U) | n7 (U) | n9 (U) |
|---|---|---|---|---|---|---|---|---|---|---|
| V4-B1 | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | KALDI / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI |
| V4-B1b | GEÇTİ / KALDI | GEÇTİ / GEÇTİ | GEÇTİ / KALDI | KALDI / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI |
| V4-B2 | KALDI / KALDI | GEÇTİ / GEÇTİ | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI |
| V4-T-ENV | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ |
| V4-T-AL | GEÇTİ / GEÇTİ | - / - | - / - | GEÇTİ / GEÇTİ | - / - | - / - | - / - | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ |
| V4-T-AT | GEÇTİ / GEÇTİ | - / - | - / - | GEÇTİ / GEÇTİ | - / - | - / - | - / - | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ |
| V4-CD1 | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ |
| V4-CD2 | KALDI / KALDI | GEÇTİ / GEÇTİ | KALDI / KALDI | GEÇTİ / GEÇTİ | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI |
| V4-CD2b | KALDI / KALDI | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI |
| V4-CD3 | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ |

## Özet: kapı × tasarım × PatLLF

| Tasarım | PatLLF | Kapı | Oturum | Durum | Ölçülen |
|---|---|---|---|---|---|
| big | P00 | V4-PREF | G | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| big | P00 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| big | P00 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2807.520 FEM 2807.520); ΣFh %0.00000  |
| big | P00 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00019 (G06) |
| big | P00 | V4-PREF | W | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| big | P00 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| big | P00 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2653.920 FEM 2653.920); ΣFh %0.00000 W05 |
| big | P00 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00022 (W06) |
| big | P00 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| big | P00 | V4-B1 | G-alt | GEÇTİ | 1.000-1.014; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| big | P00 | V4-B1 | W-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| big | P00 | V4-B1 | W-alt | GEÇTİ | 1.000-1.020; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| big | P00 | V4-B1b | G+W | GEÇTİ | max 1.000001; tolerans dışı 0 |
| big | P00 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.5730 |
| big | P00 | V4-B2 | G | GEÇTİ | 1.000-1.000; band dışı 0 |
| big | P00 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| big | P00 | V4-T-DUY | G | BİLGİ | 0 |
| big | P00 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| big | P00 | V4-T-DUY | W | BİLGİ | 0 |
| big | P00 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| big | P00 | V4-CD2 | G | GEÇTİ | program/ETABS min 0.988 (0 satır < 0,95; 414 satır) |
| big | P00 | V4-CD2b | G | GEÇTİ | ETABS D/C ≥ 0,5×kritik: 339 satır, min oran 0.991 |
| big | P00 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.3424 program 0.3800; (ETABS−program)/ETABS = -10.99 % |
| big | P00 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| big | P00 | V4-CD2 | W | GEÇTİ | program/ETABS min 0.968 (0 satır < 0,95; 108 satır) |
| big | P00 | V4-CD2b | W | GEÇTİ | ETABS D/C ≥ 0,5×kritik: 61 satır, min oran 0.968 |
| big | P00 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.3409 program 0.4930; (ETABS−program)/ETABS = -44.61 % |
| big | P75 | V4-PREF | G | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| big | P75 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| big | P75 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2807.520 FEM 2807.520); ΣFh %0.00000  |
| big | P75 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00019 (G06) |
| big | P75 | V4-PREF | W | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| big | P75 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| big | P75 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2653.920 FEM 2653.920); ΣFh %0.00000 W04 |
| big | P75 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00022 (W06) |
| big | P75 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| big | P75 | V4-B1 | G-alt | KALDI | 0.802-0.982; band dışı 20; sentinel 0; GÜVENSİZ |
| big | P75 | V4-B1 | W-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| big | P75 | V4-B1 | W-alt | GEÇTİ | 1.000-1.020; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| big | P75 | V4-B1b | G+W | GEÇTİ | max 1.000001; tolerans dışı 0 |
| big | P75 | V4-P75-EKSİK | G+W | BİLGİ | 0 yüz; 0.00 kg |
| big | P75 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.5730 |
| big | P75 | V4-B2 | G | GEÇTİ | 1.000-1.000; band dışı 0 |
| big | P75 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| big | P75 | V4-T-DUY | G | BİLGİ | 0 |
| big | P75 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| big | P75 | V4-T-DUY | W | BİLGİ | 0 |
| big | P75 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| big | P75 | V4-CD2 | G | GEÇTİ | program/ETABS min 0.988 (0 satır < 0,95; 414 satır) |
| big | P75 | V4-CD2b | G | GEÇTİ | ETABS D/C ≥ 0,5×kritik: 339 satır, min oran 0.991 |
| big | P75 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.3424 program 0.3800; (ETABS−program)/ETABS = -10.99 % |
| big | P75 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| big | P75 | V4-CD2 | W | GEÇTİ | program/ETABS min 0.968 (0 satır < 0,95; 108 satır) |
| big | P75 | V4-CD2b | W | GEÇTİ | ETABS D/C ≥ 0,5×kritik: 61 satır, min oran 0.968 |
| big | P75 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.3409 program 0.4930; (ETABS−program)/ETABS = -44.61 % |
| mid | P00 | V4-PREF | G | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| mid | P00 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| mid | P00 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2245.020 FEM 2245.020); ΣFh %0.00000  |
| mid | P00 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00016 (G05) |
| mid | P00 | V4-PREF | W | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| mid | P00 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| mid | P00 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2091.420 FEM 2091.420); ΣFh %0.00000 W06 |
| mid | P00 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00022 (W06) |
| mid | P00 | V4-B1 | G-üst | GEÇTİ | 0.999-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| mid | P00 | V4-B1 | G-alt | GEÇTİ | 0.999-1.006; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| mid | P00 | V4-B1 | W-üst | GEÇTİ | 0.999-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| mid | P00 | V4-B1 | W-alt | GEÇTİ | 0.998-1.026; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| mid | P00 | V4-B1b | G+W | GEÇTİ | max 1.000000; tolerans dışı 0 |
| mid | P00 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.6099 |
| mid | P00 | V4-B2 | G | KALDI | 0.941-1.000; band dışı 4 |
| mid | P00 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 4, ETABS gerekli 4 |
| mid | P00 | V4-T-AL | G | GEÇTİ | 0.9967-0.9967 |
| mid | P00 | V4-T-AT | G | GEÇTİ | 0.9943-0.9943 |
| mid | P00 | V4-T-DUY | G | BİLGİ | 0 |
| mid | P00 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 4, ETABS gerekli 4 |
| mid | P00 | V4-T-AL | W | GEÇTİ | 0.9967-0.9967 |
| mid | P00 | V4-T-AT | W | GEÇTİ | 0.9943-0.9943 |
| mid | P00 | V4-T-DUY | W | BİLGİ | 0 |
| mid | P00 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| mid | P00 | V4-CD2 | G | KALDI | program/ETABS min 0.939 (14 satır < 0,95; 414 satır) |
| mid | P00 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 264 satır, min oran 0.939 |
| mid | P00 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.8304 program 0.8247; (ETABS−program)/ETABS = 0.68 % |
| mid | P00 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| mid | P00 | V4-CD2 | W | KALDI | program/ETABS min 0.939 (2 satır < 0,95; 108 satır) |
| mid | P00 | V4-CD2b | W | GEÇTİ | ETABS D/C ≥ 0,5×kritik: 41 satır, min oran 0.961 |
| mid | P00 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.9122 program 0.9541; (ETABS−program)/ETABS = -4.59 % |
| mid | P75 | V4-PREF | G | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| mid | P75 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| mid | P75 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2245.020 FEM 2245.020); ΣFh %0.00000  |
| mid | P75 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00016 (G05) |
| mid | P75 | V4-PREF | W | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| mid | P75 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| mid | P75 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2091.420 FEM 2091.420); ΣFh %0.00000 W06 |
| mid | P75 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00022 (W06) |
| mid | P75 | V4-B1 | G-üst | GEÇTİ | 0.999-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| mid | P75 | V4-B1 | G-alt | KALDI | 0.767-0.958; band dışı 24; sentinel 0; GÜVENSİZ |
| mid | P75 | V4-B1 | W-üst | GEÇTİ | 0.999-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| mid | P75 | V4-B1 | W-alt | GEÇTİ | 0.998-1.026; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| mid | P75 | V4-B1b | G+W | KALDI | max 1.287642; tolerans dışı 2 |
| mid | P75 | V4-P75-EKSİK | G+W | BİLGİ | 2 yüz; 23.67 kg |
| mid | P75 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.6099 |
| mid | P75 | V4-B2 | G | KALDI | 0.941-1.000; band dışı 4 |
| mid | P75 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 4, ETABS gerekli 4 |
| mid | P75 | V4-T-AL | G | GEÇTİ | 0.9967-0.9967 |
| mid | P75 | V4-T-AT | G | GEÇTİ | 0.9943-0.9943 |
| mid | P75 | V4-T-DUY | G | BİLGİ | 0 |
| mid | P75 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 4, ETABS gerekli 4 |
| mid | P75 | V4-T-AL | W | GEÇTİ | 0.9967-0.9967 |
| mid | P75 | V4-T-AT | W | GEÇTİ | 0.9943-0.9943 |
| mid | P75 | V4-T-DUY | W | BİLGİ | 0 |
| mid | P75 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| mid | P75 | V4-CD2 | G | KALDI | program/ETABS min 0.939 (14 satır < 0,95; 414 satır) |
| mid | P75 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 264 satır, min oran 0.939 |
| mid | P75 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.8304 program 0.8247; (ETABS−program)/ETABS = 0.68 % |
| mid | P75 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| mid | P75 | V4-CD2 | W | KALDI | program/ETABS min 0.939 (2 satır < 0,95; 108 satır) |
| mid | P75 | V4-CD2b | W | GEÇTİ | ETABS D/C ≥ 0,5×kritik: 41 satır, min oran 0.961 |
| mid | P75 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.9122 program 0.9541; (ETABS−program)/ETABS = -4.59 % |
| min | P00 | V4-PREF | G | GEÇTİ | 150 overwrite, fark 0; SDC 1 |
| min | P00 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| min | P00 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2074.245 FEM 2074.245); ΣFh %0.00000  |
| min | P00 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00023 (G07) |
| min | P00 | V4-PREF | W | GEÇTİ | 150 overwrite, fark 0; SDC 1 |
| min | P00 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| min | P00 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 1920.645 FEM 1920.645); ΣFh %0.00000 W05 |
| min | P00 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00029 (W06) |
| min | P00 | V4-B1 | G-üst | BİLGİ(KALDI) | 0.999-2.480; band dışı 2; sentinel 4; GÜVENLİ |
| min | P00 | V4-B1 | G-alt | BİLGİ(KALDI) | 0.275-1.008; band dışı 4; sentinel 0; GÜVENSİZ |
| min | P00 | V4-B1 | W-üst | BİLGİ(KALDI) | 0.999-2.000; band dışı 2; sentinel 0; GÜVENLİ |
| min | P00 | V4-B1 | W-alt | BİLGİ(GEÇTİ) | 0.999-1.014; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| min | P00 | V4-B1b | G+W | BİLGİ(KALDI) | max 3.199641; tolerans dışı 4 |
| min | P00 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.6905 |
| min | P00 | V4-B2 | G | BİLGİ(KALDI) | 0.943-1.011; band dışı 8 |
| min | P00 | V4-T-ENV | G | BİLGİ(GEÇTİ) | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 18, ETABS gerekli 18 |
| min | P00 | V4-T-AL | G | BİLGİ(GEÇTİ) | 0.9969-0.9987 |
| min | P00 | V4-T-AT | G | BİLGİ(GEÇTİ) | 0.9952-0.9969 |
| min | P00 | V4-T-DUY | G | BİLGİ | 0 |
| min | P00 | V4-T-ENV | W | BİLGİ(GEÇTİ) | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 12, ETABS gerekli 12 |
| min | P00 | V4-T-AL | W | BİLGİ(GEÇTİ) | 0.9969-0.9984 |
| min | P00 | V4-T-AT | W | BİLGİ(GEÇTİ) | 0.9952-0.9969 |
| min | P00 | V4-T-DUY | W | BİLGİ | 0 |
| min | P00 | V4-CD1 | G | BİLGİ(GEÇTİ) | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| min | P00 | V4-CD2 | G | BİLGİ(GEÇTİ) | program/ETABS min 0.993 (0 satır < 0,95; 414 satır) |
| min | P00 | V4-CD2b | G | BİLGİ(GEÇTİ) | ETABS D/C ≥ 0,5×kritik: 342 satır, min oran 0.995 |
| min | P00 | V4-CD3 | G | BİLGİ(GEÇTİ) | kritik D/C ETABS 1.3555 program 1.5274; (ETABS−program)/ETABS = -12.67 % |
| min | P00 | V4-CD1 | W | BİLGİ(GEÇTİ) | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| min | P00 | V4-CD2 | W | BİLGİ(GEÇTİ) | program/ETABS min 1.006 (0 satır < 0,95; 108 satır) |
| min | P00 | V4-CD2b | W | BİLGİ(GEÇTİ) | ETABS D/C ≥ 0,5×kritik: 57 satır, min oran 1.006 |
| min | P00 | V4-CD3 | W | BİLGİ(GEÇTİ) | kritik D/C ETABS 1.3386 program 1.4762; (ETABS−program)/ETABS = -10.28 % |
| min | P75 | V4-PREF | G | GEÇTİ | 150 overwrite, fark 0; SDC 1 |
| min | P75 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| min | P75 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2074.245 FEM 2074.245); ΣFh %0.00000  |
| min | P75 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00023 (G06) |
| min | P75 | V4-PREF | W | GEÇTİ | 150 overwrite, fark 0; SDC 1 |
| min | P75 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| min | P75 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 1920.645 FEM 1920.645); ΣFh %0.00000 W02 |
| min | P75 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00029 (W06) |
| min | P75 | V4-B1 | G-üst | BİLGİ(KALDI) | 0.999-2.480; band dışı 2; sentinel 4; GÜVENLİ |
| min | P75 | V4-B1 | G-alt | BİLGİ(KALDI) | 0.275-0.957; band dışı 24; sentinel 0; GÜVENSİZ |
| min | P75 | V4-B1 | W-üst | BİLGİ(KALDI) | 0.999-2.000; band dışı 2; sentinel 0; GÜVENLİ |
| min | P75 | V4-B1 | W-alt | BİLGİ(GEÇTİ) | 0.999-1.014; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| min | P75 | V4-B1b | G+W | BİLGİ(KALDI) | max 3.199641; tolerans dışı 4 |
| min | P75 | V4-P75-EKSİK | G+W | BİLGİ | 4 yüz; 238.61 kg |
| min | P75 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.6905 |
| min | P75 | V4-B2 | G | BİLGİ(KALDI) | 0.943-1.011; band dışı 8 |
| min | P75 | V4-T-ENV | G | BİLGİ(GEÇTİ) | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 18, ETABS gerekli 18 |
| min | P75 | V4-T-AL | G | BİLGİ(GEÇTİ) | 0.9969-0.9987 |
| min | P75 | V4-T-AT | G | BİLGİ(GEÇTİ) | 0.9952-0.9969 |
| min | P75 | V4-T-DUY | G | BİLGİ | 0 |
| min | P75 | V4-T-ENV | W | BİLGİ(GEÇTİ) | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 12, ETABS gerekli 12 |
| min | P75 | V4-T-AL | W | BİLGİ(GEÇTİ) | 0.9969-0.9984 |
| min | P75 | V4-T-AT | W | BİLGİ(GEÇTİ) | 0.9952-0.9969 |
| min | P75 | V4-T-DUY | W | BİLGİ | 0 |
| min | P75 | V4-CD1 | G | BİLGİ(GEÇTİ) | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| min | P75 | V4-CD2 | G | BİLGİ(GEÇTİ) | program/ETABS min 0.993 (0 satır < 0,95; 414 satır) |
| min | P75 | V4-CD2b | G | BİLGİ(GEÇTİ) | ETABS D/C ≥ 0,5×kritik: 342 satır, min oran 0.995 |
| min | P75 | V4-CD3 | G | BİLGİ(GEÇTİ) | kritik D/C ETABS 1.3555 program 1.5274; (ETABS−program)/ETABS = -12.67 % |
| min | P75 | V4-CD1 | W | BİLGİ(GEÇTİ) | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| min | P75 | V4-CD2 | W | BİLGİ(GEÇTİ) | program/ETABS min 1.006 (0 satır < 0,95; 108 satır) |
| min | P75 | V4-CD2b | W | BİLGİ(GEÇTİ) | ETABS D/C ≥ 0,5×kritik: 57 satır, min oran 1.006 |
| min | P75 | V4-CD3 | W | BİLGİ(GEÇTİ) | kritik D/C ETABS 1.3386 program 1.4762; (ETABS−program)/ETABS = -10.28 % |
| n1 | P00 | V4-PREF | G | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| n1 | P00 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| n1 | P00 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2173.320 FEM 2173.320); ΣFh %0.00000  |
| n1 | P00 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00024 (G02) |
| n1 | P00 | V4-PREF | W | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| n1 | P00 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| n1 | P00 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2019.720 FEM 2019.720); ΣFh %0.00000 W01 |
| n1 | P00 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00023 (W06) |
| n1 | P00 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n1 | P00 | V4-B1 | G-alt | GEÇTİ | 1.000-1.033; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n1 | P00 | V4-B1 | W-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n1 | P00 | V4-B1 | W-alt | GEÇTİ | 1.000-1.037; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n1 | P00 | V4-B1b | G+W | GEÇTİ | max 1.000001; tolerans dışı 0 |
| n1 | P00 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.6366 |
| n1 | P00 | V4-B2 | G | KALDI | 0.958-1.000; band dışı 4 |
| n1 | P00 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n1 | P00 | V4-T-DUY | G | BİLGİ | 0 |
| n1 | P00 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n1 | P00 | V4-T-DUY | W | BİLGİ | 0 |
| n1 | P00 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n1 | P00 | V4-CD2 | G | KALDI | program/ETABS min 0.948 (11 satır < 0,95; 414 satır) |
| n1 | P00 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 250 satır, min oran 0.948 |
| n1 | P00 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.8382 program 0.8339; (ETABS−program)/ETABS = 0.52 % |
| n1 | P00 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n1 | P00 | V4-CD2 | W | KALDI | program/ETABS min 0.930 (1 satır < 0,95; 108 satır) |
| n1 | P00 | V4-CD2b | W | KALDI | ETABS D/C ≥ 0,5×kritik: 39 satır, min oran 0.930 |
| n1 | P00 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.9482 program 0.9719; (ETABS−program)/ETABS = -2.50 % |
| n1 | P75 | V4-PREF | G | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| n1 | P75 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| n1 | P75 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2173.320 FEM 2173.320); ΣFh %0.00000  |
| n1 | P75 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00024 (G02) |
| n1 | P75 | V4-PREF | W | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| n1 | P75 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| n1 | P75 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2019.720 FEM 2019.720); ΣFh %0.00000 W05 |
| n1 | P75 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00023 (W06) |
| n1 | P75 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n1 | P75 | V4-B1 | G-alt | KALDI | 0.744-1.003; band dışı 20; sentinel 0; GÜVENSİZ |
| n1 | P75 | V4-B1 | W-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n1 | P75 | V4-B1 | W-alt | GEÇTİ | 1.000-1.037; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n1 | P75 | V4-B1b | G+W | KALDI | max 1.343693; tolerans dışı 4 |
| n1 | P75 | V4-P75-EKSİK | G+W | BİLGİ | 4 yüz; 32.50 kg |
| n1 | P75 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.6366 |
| n1 | P75 | V4-B2 | G | KALDI | 0.958-1.000; band dışı 4 |
| n1 | P75 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n1 | P75 | V4-T-DUY | G | BİLGİ | 0 |
| n1 | P75 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n1 | P75 | V4-T-DUY | W | BİLGİ | 0 |
| n1 | P75 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n1 | P75 | V4-CD2 | G | KALDI | program/ETABS min 0.948 (11 satır < 0,95; 414 satır) |
| n1 | P75 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 250 satır, min oran 0.948 |
| n1 | P75 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.8382 program 0.8339; (ETABS−program)/ETABS = 0.52 % |
| n1 | P75 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n1 | P75 | V4-CD2 | W | KALDI | program/ETABS min 0.930 (1 satır < 0,95; 108 satır) |
| n1 | P75 | V4-CD2b | W | KALDI | ETABS D/C ≥ 0,5×kritik: 39 satır, min oran 0.930 |
| n1 | P75 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.9482 program 0.9719; (ETABS−program)/ETABS = -2.50 % |
| n2 | P00 | V4-PREF | G | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n2 | P00 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| n2 | P00 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2121.120 FEM 2121.120); ΣFh %0.00000  |
| n2 | P00 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00037 (G05) |
| n2 | P00 | V4-PREF | W | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n2 | P00 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| n2 | P00 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1475.640 FEM 1475.640); ΣFh %0.00000 W04 |
| n2 | P00 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00044 (W06) |
| n2 | P00 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n2 | P00 | V4-B1 | G-alt | GEÇTİ | 1.000-1.034; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n2 | P00 | V4-B1 | W-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n2 | P00 | V4-B1 | W-alt | GEÇTİ | 1.000-1.038; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n2 | P00 | V4-B1b | G+W | GEÇTİ | max 1.000002; tolerans dışı 0 |
| n2 | P00 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.6865 |
| n2 | P00 | V4-B2 | G | KALDI | 0.939-1.000; band dışı 6 |
| n2 | P00 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n2 | P00 | V4-T-DUY | G | BİLGİ | 0 |
| n2 | P00 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n2 | P00 | V4-T-DUY | W | BİLGİ | 0 |
| n2 | P00 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n2 | P00 | V4-CD2 | G | KALDI | program/ETABS min 0.901 (38 satır < 0,95; 414 satır) |
| n2 | P00 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 346 satır, min oran 0.901 |
| n2 | P00 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.7083 program 0.7329; (ETABS−program)/ETABS = -3.48 % |
| n2 | P00 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n2 | P00 | V4-CD2 | W | KALDI | program/ETABS min 0.922 (6 satır < 0,95; 108 satır) |
| n2 | P00 | V4-CD2b | W | KALDI | ETABS D/C ≥ 0,5×kritik: 62 satır, min oran 0.922 |
| n2 | P00 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.8363 program 0.9390; (ETABS−program)/ETABS = -12.28 % |
| n2 | P75 | V4-PREF | G | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n2 | P75 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| n2 | P75 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2121.120 FEM 2121.120); ΣFh %0.00000  |
| n2 | P75 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00037 (G05) |
| n2 | P75 | V4-PREF | W | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n2 | P75 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| n2 | P75 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1475.640 FEM 1475.640); ΣFh %0.00000 W04 |
| n2 | P75 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00044 (W06) |
| n2 | P75 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n2 | P75 | V4-B1 | G-alt | KALDI | 0.786-1.000; band dışı 20; sentinel 0; GÜVENSİZ |
| n2 | P75 | V4-B1 | W-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n2 | P75 | V4-B1 | W-alt | GEÇTİ | 1.000-1.038; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n2 | P75 | V4-B1b | G+W | KALDI | max 1.272415; tolerans dışı 4 |
| n2 | P75 | V4-P75-EKSİK | G+W | BİLGİ | 4 yüz; 27.01 kg |
| n2 | P75 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.6865 |
| n2 | P75 | V4-B2 | G | KALDI | 0.939-1.000; band dışı 6 |
| n2 | P75 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n2 | P75 | V4-T-DUY | G | BİLGİ | 0 |
| n2 | P75 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n2 | P75 | V4-T-DUY | W | BİLGİ | 0 |
| n2 | P75 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n2 | P75 | V4-CD2 | G | KALDI | program/ETABS min 0.901 (38 satır < 0,95; 414 satır) |
| n2 | P75 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 346 satır, min oran 0.901 |
| n2 | P75 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.7083 program 0.7329; (ETABS−program)/ETABS = -3.48 % |
| n2 | P75 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n2 | P75 | V4-CD2 | W | KALDI | program/ETABS min 0.922 (6 satır < 0,95; 108 satır) |
| n2 | P75 | V4-CD2b | W | KALDI | ETABS D/C ≥ 0,5×kritik: 62 satır, min oran 0.922 |
| n2 | P75 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.8363 program 0.9390; (ETABS−program)/ETABS = -12.28 % |
| n5 | P00 | V4-PREF | G | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n5 | P00 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| n5 | P00 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2133.720 FEM 2133.720); ΣFh %0.00000  |
| n5 | P00 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00029 (G03) |
| n5 | P00 | V4-PREF | W | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n5 | P00 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| n5 | P00 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 1980.120 FEM 1980.120); ΣFh %0.00000 W04 |
| n5 | P00 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00034 (W06) |
| n5 | P00 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n5 | P00 | V4-B1 | G-alt | GEÇTİ | 1.000-1.030; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n5 | P00 | V4-B1 | W-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n5 | P00 | V4-B1 | W-alt | GEÇTİ | 1.000-1.034; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n5 | P00 | V4-B1b | G+W | GEÇTİ | max 1.000001; tolerans dışı 0 |
| n5 | P00 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.6823 |
| n5 | P00 | V4-B2 | G | KALDI | 0.938-1.000; band dışı 6 |
| n5 | P00 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n5 | P00 | V4-T-DUY | G | BİLGİ | 0 |
| n5 | P00 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n5 | P00 | V4-T-DUY | W | BİLGİ | 0 |
| n5 | P00 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n5 | P00 | V4-CD2 | G | KALDI | program/ETABS min 0.929 (26 satır < 0,95; 414 satır) |
| n5 | P00 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 347 satır, min oran 0.929 |
| n5 | P00 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.7499 program 0.7578; (ETABS−program)/ETABS = -1.07 % |
| n5 | P00 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n5 | P00 | V4-CD2 | W | GEÇTİ | program/ETABS min 0.951 (0 satır < 0,95; 108 satır) |
| n5 | P00 | V4-CD2b | W | GEÇTİ | ETABS D/C ≥ 0,5×kritik: 65 satır, min oran 0.963 |
| n5 | P00 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.8786 program 0.9100; (ETABS−program)/ETABS = -3.56 % |
| n5 | P75 | V4-PREF | G | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n5 | P75 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| n5 | P75 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2133.720 FEM 2133.720); ΣFh %0.00000  |
| n5 | P75 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00029 (G03) |
| n5 | P75 | V4-PREF | W | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n5 | P75 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| n5 | P75 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 1980.120 FEM 1980.120); ΣFh %0.00000 W05 |
| n5 | P75 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00034 (W06) |
| n5 | P75 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n5 | P75 | V4-B1 | G-alt | KALDI | 0.773-1.008; band dışı 20; sentinel 0; GÜVENSİZ |
| n5 | P75 | V4-B1 | W-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n5 | P75 | V4-B1 | W-alt | GEÇTİ | 1.000-1.034; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n5 | P75 | V4-B1b | G+W | KALDI | max 1.294256; tolerans dışı 4 |
| n5 | P75 | V4-P75-EKSİK | G+W | BİLGİ | 4 yüz; 27.18 kg |
| n5 | P75 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.6823 |
| n5 | P75 | V4-B2 | G | KALDI | 0.938-1.000; band dışı 6 |
| n5 | P75 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n5 | P75 | V4-T-DUY | G | BİLGİ | 0 |
| n5 | P75 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n5 | P75 | V4-T-DUY | W | BİLGİ | 0 |
| n5 | P75 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n5 | P75 | V4-CD2 | G | KALDI | program/ETABS min 0.929 (26 satır < 0,95; 414 satır) |
| n5 | P75 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 347 satır, min oran 0.929 |
| n5 | P75 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.7499 program 0.7578; (ETABS−program)/ETABS = -1.07 % |
| n5 | P75 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n5 | P75 | V4-CD2 | W | GEÇTİ | program/ETABS min 0.951 (0 satır < 0,95; 108 satır) |
| n5 | P75 | V4-CD2b | W | GEÇTİ | ETABS D/C ≥ 0,5×kritik: 65 satır, min oran 0.963 |
| n5 | P75 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.8786 program 0.9100; (ETABS−program)/ETABS = -3.56 % |
| n6 | P00 | V4-PREF | G | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n6 | P00 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| n6 | P00 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2124.270 FEM 2124.270); ΣFh %0.00000  |
| n6 | P00 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00042 (G04) |
| n6 | P00 | V4-PREF | W | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n6 | P00 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| n6 | P00 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1478.003 FEM 1478.003); ΣFh %0.00000 W06 |
| n6 | P00 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00056 (W04) |
| n6 | P00 | V4-B1 | G-üst | GEÇTİ | 0.999-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n6 | P00 | V4-B1 | G-alt | GEÇTİ | 1.000-1.032; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n6 | P00 | V4-B1 | W-üst | GEÇTİ | 0.999-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n6 | P00 | V4-B1 | W-alt | GEÇTİ | 0.999-1.032; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n6 | P00 | V4-B1b | G+W | GEÇTİ | max 1.000002; tolerans dışı 0 |
| n6 | P00 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.7299 |
| n6 | P00 | V4-B2 | G | KALDI | 0.943-1.000; band dışı 6 |
| n6 | P00 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 4, ETABS gerekli 4 |
| n6 | P00 | V4-T-AL | G | GEÇTİ | 0.9971-0.9971 |
| n6 | P00 | V4-T-AT | G | GEÇTİ | 0.9986-0.9986 |
| n6 | P00 | V4-T-DUY | G | BİLGİ | 0 |
| n6 | P00 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 4, ETABS gerekli 4 |
| n6 | P00 | V4-T-AL | W | GEÇTİ | 0.9972-0.9972 |
| n6 | P00 | V4-T-AT | W | GEÇTİ | 0.9986-0.9986 |
| n6 | P00 | V4-T-DUY | W | BİLGİ | 0 |
| n6 | P00 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n6 | P00 | V4-CD2 | G | KALDI | program/ETABS min 0.905 (55 satır < 0,95; 414 satır) |
| n6 | P00 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 346 satır, min oran 0.905 |
| n6 | P00 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.8354 program 0.8751; (ETABS−program)/ETABS = -4.75 % |
| n6 | P00 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n6 | P00 | V4-CD2 | W | KALDI | program/ETABS min 0.912 (14 satır < 0,95; 108 satır) |
| n6 | P00 | V4-CD2b | W | KALDI | ETABS D/C ≥ 0,5×kritik: 60 satır, min oran 0.912 |
| n6 | P00 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.9611 program 0.9365; (ETABS−program)/ETABS = 2.55 % |
| n6 | P75 | V4-PREF | G | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n6 | P75 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| n6 | P75 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2124.270 FEM 2124.270); ΣFh %0.00000  |
| n6 | P75 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00042 (G06) |
| n6 | P75 | V4-PREF | W | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n6 | P75 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| n6 | P75 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 1970.670 FEM 1970.670); ΣFh %0.00000 W01 |
| n6 | P75 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00056 (W04) |
| n6 | P75 | V4-B1 | G-üst | GEÇTİ | 0.999-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n6 | P75 | V4-B1 | G-alt | KALDI | 0.769-1.006; band dışı 18; sentinel 0; GÜVENSİZ |
| n6 | P75 | V4-B1 | W-üst | GEÇTİ | 0.999-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n6 | P75 | V4-B1 | W-alt | GEÇTİ | 0.999-1.032; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n6 | P75 | V4-B1b | G+W | KALDI | max 1.196929; tolerans dışı 2 |
| n6 | P75 | V4-P75-EKSİK | G+W | BİLGİ | 2 yüz; 13.68 kg |
| n6 | P75 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.7299 |
| n6 | P75 | V4-B2 | G | KALDI | 0.943-1.000; band dışı 6 |
| n6 | P75 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 4, ETABS gerekli 4 |
| n6 | P75 | V4-T-AL | G | GEÇTİ | 0.9971-0.9971 |
| n6 | P75 | V4-T-AT | G | GEÇTİ | 0.9986-0.9986 |
| n6 | P75 | V4-T-DUY | G | BİLGİ | 0 |
| n6 | P75 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 4, ETABS gerekli 4 |
| n6 | P75 | V4-T-AL | W | GEÇTİ | 0.9972-0.9972 |
| n6 | P75 | V4-T-AT | W | GEÇTİ | 0.9986-0.9986 |
| n6 | P75 | V4-T-DUY | W | BİLGİ | 0 |
| n6 | P75 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n6 | P75 | V4-CD2 | G | KALDI | program/ETABS min 0.905 (55 satır < 0,95; 414 satır) |
| n6 | P75 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 346 satır, min oran 0.905 |
| n6 | P75 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.8354 program 0.8751; (ETABS−program)/ETABS = -4.75 % |
| n6 | P75 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n6 | P75 | V4-CD2 | W | KALDI | program/ETABS min 0.912 (14 satır < 0,95; 108 satır) |
| n6 | P75 | V4-CD2b | W | KALDI | ETABS D/C ≥ 0,5×kritik: 60 satır, min oran 0.912 |
| n6 | P75 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.9611 program 0.9365; (ETABS−program)/ETABS = 2.55 % |
| n7 | P00 | V4-PREF | G | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n7 | P00 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| n7 | P00 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2121.120 FEM 2121.120); ΣFh %0.00000  |
| n7 | P00 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00042 (G06) |
| n7 | P00 | V4-PREF | W | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n7 | P00 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| n7 | P00 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1475.640 FEM 1475.640); ΣFh %0.00000 W04 |
| n7 | P00 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00054 (W04) |
| n7 | P00 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n7 | P00 | V4-B1 | G-alt | GEÇTİ | 1.000-1.032; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n7 | P00 | V4-B1 | W-üst | GEÇTİ | 0.999-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n7 | P00 | V4-B1 | W-alt | GEÇTİ | 0.998-1.034; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n7 | P00 | V4-B1b | G+W | GEÇTİ | max 1.000002; tolerans dışı 0 |
| n7 | P00 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.7204 |
| n7 | P00 | V4-B2 | G | KALDI | 0.942-1.000; band dışı 6 |
| n7 | P00 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n7 | P00 | V4-T-DUY | G | BİLGİ | 0 |
| n7 | P00 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 4, ETABS gerekli 4 |
| n7 | P00 | V4-T-AL | W | GEÇTİ | 0.9971-0.9971 |
| n7 | P00 | V4-T-AT | W | GEÇTİ | 0.9986-0.9986 |
| n7 | P00 | V4-T-DUY | W | BİLGİ | 0 |
| n7 | P00 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n7 | P00 | V4-CD2 | G | KALDI | program/ETABS min 0.910 (56 satır < 0,95; 414 satır) |
| n7 | P00 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 346 satır, min oran 0.910 |
| n7 | P00 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.8006 program 0.7940; (ETABS−program)/ETABS = 0.83 % |
| n7 | P00 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n7 | P00 | V4-CD2 | W | KALDI | program/ETABS min 0.935 (3 satır < 0,95; 108 satır) |
| n7 | P00 | V4-CD2b | W | KALDI | ETABS D/C ≥ 0,5×kritik: 58 satır, min oran 0.935 |
| n7 | P00 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.9192 program 0.9318; (ETABS−program)/ETABS = -1.38 % |
| n7 | P75 | V4-PREF | G | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n7 | P75 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| n7 | P75 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2121.120 FEM 2121.120); ΣFh %0.00000  |
| n7 | P75 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00042 (G06) |
| n7 | P75 | V4-PREF | W | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n7 | P75 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| n7 | P75 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1475.640 FEM 1475.640); ΣFh %0.00000 W02 |
| n7 | P75 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00054 (W04) |
| n7 | P75 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n7 | P75 | V4-B1 | G-alt | KALDI | 0.774-1.002; band dışı 18; sentinel 0; GÜVENSİZ |
| n7 | P75 | V4-B1 | W-üst | GEÇTİ | 0.999-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n7 | P75 | V4-B1 | W-alt | GEÇTİ | 0.998-1.034; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n7 | P75 | V4-B1b | G+W | KALDI | max 1.200423; tolerans dışı 2 |
| n7 | P75 | V4-P75-EKSİK | G+W | BİLGİ | 2 yüz; 13.84 kg |
| n7 | P75 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.7204 |
| n7 | P75 | V4-B2 | G | KALDI | 0.942-1.000; band dışı 6 |
| n7 | P75 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n7 | P75 | V4-T-DUY | G | BİLGİ | 0 |
| n7 | P75 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 4, ETABS gerekli 4 |
| n7 | P75 | V4-T-AL | W | GEÇTİ | 0.9971-0.9971 |
| n7 | P75 | V4-T-AT | W | GEÇTİ | 0.9986-0.9986 |
| n7 | P75 | V4-T-DUY | W | BİLGİ | 0 |
| n7 | P75 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n7 | P75 | V4-CD2 | G | KALDI | program/ETABS min 0.910 (56 satır < 0,95; 414 satır) |
| n7 | P75 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 346 satır, min oran 0.910 |
| n7 | P75 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.8006 program 0.7940; (ETABS−program)/ETABS = 0.83 % |
| n7 | P75 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n7 | P75 | V4-CD2 | W | KALDI | program/ETABS min 0.935 (3 satır < 0,95; 108 satır) |
| n7 | P75 | V4-CD2b | W | KALDI | ETABS D/C ≥ 0,5×kritik: 58 satır, min oran 0.935 |
| n7 | P75 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.9192 program 0.9318; (ETABS−program)/ETABS = -1.38 % |
| n9 | P00 | V4-PREF | G | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n9 | P00 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| n9 | P00 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2128.470 FEM 2128.470); ΣFh %0.00000  |
| n9 | P00 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00040 (G04) |
| n9 | P00 | V4-PREF | W | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n9 | P00 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| n9 | P00 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1481.153 FEM 1481.153); ΣFh %0.00000 W02 |
| n9 | P00 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00052 (W04) |
| n9 | P00 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n9 | P00 | V4-B1 | G-alt | GEÇTİ | 1.000-1.032; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n9 | P00 | V4-B1 | W-üst | GEÇTİ | 0.999-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n9 | P00 | V4-B1 | W-alt | GEÇTİ | 0.998-1.034; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n9 | P00 | V4-B1b | G+W | GEÇTİ | max 1.000002; tolerans dışı 0 |
| n9 | P00 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.7257 |
| n9 | P00 | V4-B2 | G | KALDI | 0.943-1.000; band dışı 6 |
| n9 | P00 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n9 | P00 | V4-T-DUY | G | BİLGİ | 0 |
| n9 | P00 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 4, ETABS gerekli 4 |
| n9 | P00 | V4-T-AL | W | GEÇTİ | 0.9971-0.9971 |
| n9 | P00 | V4-T-AT | W | GEÇTİ | 0.9986-0.9986 |
| n9 | P00 | V4-T-DUY | W | BİLGİ | 2 |
| n9 | P00 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n9 | P00 | V4-CD2 | G | KALDI | program/ETABS min 0.910 (52 satır < 0,95; 414 satır) |
| n9 | P00 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 340 satır, min oran 0.910 |
| n9 | P00 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.7852 program 0.7852; (ETABS−program)/ETABS = -0.01 % |
| n9 | P00 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n9 | P00 | V4-CD2 | W | KALDI | program/ETABS min 0.933 (4 satır < 0,95; 108 satır) |
| n9 | P00 | V4-CD2b | W | KALDI | ETABS D/C ≥ 0,5×kritik: 52 satır, min oran 0.933 |
| n9 | P00 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.9087 program 0.9274; (ETABS−program)/ETABS = -2.06 % |
| n9 | P75 | V4-PREF | G | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n9 | P75 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| n9 | P75 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2128.470 FEM 2128.470); ΣFh %0.00000  |
| n9 | P75 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00040 (G04) |
| n9 | P75 | V4-PREF | W | GEÇTİ | 132 overwrite, fark 0; SDC 1 |
| n9 | P75 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| n9 | P75 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W03 ETABS 1481.153 FEM 1481.153); ΣFh %0.00000 W02 |
| n9 | P75 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00052 (W04) |
| n9 | P75 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n9 | P75 | V4-B1 | G-alt | KALDI | 0.742-1.002; band dışı 18; sentinel 0; GÜVENSİZ |
| n9 | P75 | V4-B1 | W-üst | GEÇTİ | 0.999-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n9 | P75 | V4-B1 | W-alt | GEÇTİ | 0.998-1.034; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| n9 | P75 | V4-B1b | G+W | KALDI | max 1.200089; tolerans dışı 2 |
| n9 | P75 | V4-P75-EKSİK | G+W | BİLGİ | 2 yüz; 13.80 kg |
| n9 | P75 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.7257 |
| n9 | P75 | V4-B2 | G | KALDI | 0.943-1.000; band dışı 6 |
| n9 | P75 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| n9 | P75 | V4-T-DUY | G | BİLGİ | 0 |
| n9 | P75 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 4, ETABS gerekli 4 |
| n9 | P75 | V4-T-AL | W | GEÇTİ | 0.9971-0.9971 |
| n9 | P75 | V4-T-AT | W | GEÇTİ | 0.9986-0.9986 |
| n9 | P75 | V4-T-DUY | W | BİLGİ | 2 |
| n9 | P75 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n9 | P75 | V4-CD2 | G | KALDI | program/ETABS min 0.910 (52 satır < 0,95; 414 satır) |
| n9 | P75 | V4-CD2b | G | KALDI | ETABS D/C ≥ 0,5×kritik: 340 satır, min oran 0.910 |
| n9 | P75 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.7852 program 0.7852; (ETABS−program)/ETABS = -0.01 % |
| n9 | P75 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| n9 | P75 | V4-CD2 | W | KALDI | program/ETABS min 0.933 (4 satır < 0,95; 108 satır) |
| n9 | P75 | V4-CD2b | W | KALDI | ETABS D/C ≥ 0,5×kritik: 52 satır, min oran 0.933 |
| n9 | P75 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.9087 program 0.9274; (ETABS−program)/ETABS = -2.06 % |
| ort | P00 | V4-PREF | G | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| ort | P00 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| ort | P00 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2282.895 FEM 2282.895); ΣFh %0.00000  |
| ort | P00 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00031 (G05) |
| ort | P00 | V4-PREF | W | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| ort | P00 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| ort | P00 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2129.295 FEM 2129.295); ΣFh %0.00000 W02 |
| ort | P00 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00038 (W04) |
| ort | P00 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| ort | P00 | V4-B1 | G-alt | GEÇTİ | 1.000-1.004; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| ort | P00 | V4-B1 | W-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| ort | P00 | V4-B1 | W-alt | GEÇTİ | 1.000-1.022; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| ort | P00 | V4-B1b | G+W | GEÇTİ | max 1.000000; tolerans dışı 0 |
| ort | P00 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.5178 |
| ort | P00 | V4-B2 | G | KALDI | 0.949-0.981; band dışı 2 |
| ort | P00 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| ort | P00 | V4-T-DUY | G | BİLGİ | 0 |
| ort | P00 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| ort | P00 | V4-T-DUY | W | BİLGİ | 0 |
| ort | P00 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| ort | P00 | V4-CD2 | G | KALDI | program/ETABS min 0.944 (1 satır < 0,95; 414 satır) |
| ort | P00 | V4-CD2b | G | GEÇTİ | ETABS D/C ≥ 0,5×kritik: 186 satır, min oran 0.971 |
| ort | P00 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.7565 program 0.7579; (ETABS−program)/ETABS = -0.18 % |
| ort | P00 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| ort | P00 | V4-CD2 | W | GEÇTİ | program/ETABS min 0.955 (0 satır < 0,95; 108 satır) |
| ort | P00 | V4-CD2b | W | GEÇTİ | ETABS D/C ≥ 0,5×kritik: 34 satır, min oran 0.999 |
| ort | P00 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.8160 program 0.9094; (ETABS−program)/ETABS = -11.44 % |
| ort | P75 | V4-PREF | G | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| ort | P75 | V4-COMBO-DEF | G | GEÇTİ | ETABS kombinasyon 23, FEM oturum 23, terim 197 |
| ort | P75 | V4-COMBO-FZ | G | GEÇTİ | ΣFz maks bağıl fark %0.00000 (G23 ETABS 2282.895 FEM 2282.895); ΣFh %0.00000  |
| ort | P75 | V4-COMBO-FE4 | G | GEÇTİ | maks bağıl fark %0.00031 (G05) |
| ort | P75 | V4-PREF | W | GEÇTİ | 114 overwrite, fark 0; SDC 1 |
| ort | P75 | V4-COMBO-DEF | W | GEÇTİ | ETABS kombinasyon 6, FEM oturum 6, terim 40 |
| ort | P75 | V4-COMBO-FZ | W | GEÇTİ | ΣFz maks bağıl fark %0.00000 (W01 ETABS 2129.295 FEM 2129.295); ΣFh %0.00000 W02 |
| ort | P75 | V4-COMBO-FE4 | W | GEÇTİ | maks bağıl fark %0.00038 (W04) |
| ort | P75 | V4-B1 | G-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| ort | P75 | V4-B1 | G-alt | KALDI | 0.749-0.959; band dışı 24; sentinel 0; GÜVENSİZ |
| ort | P75 | V4-B1 | W-üst | GEÇTİ | 1.000-1.000; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| ort | P75 | V4-B1 | W-alt | GEÇTİ | 1.000-1.022; band dışı 0; sentinel 0; eşik içi/tolerans içi |
| ort | P75 | V4-B1b | G+W | KALDI | max 1.335224; tolerans dışı 4 |
| ort | P75 | V4-P75-EKSİK | G+W | BİLGİ | 4 yüz; 32.96 kg |
| ort | P75 | V4-B2b | G+W | BİLGİ(GEÇTİ) | max 0.5178 |
| ort | P75 | V4-B2 | G | KALDI | 0.949-0.981; band dışı 2 |
| ort | P75 | V4-T-ENV | G | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| ort | P75 | V4-T-DUY | G | BİLGİ | 0 |
| ort | P75 | V4-T-ENV | W | GEÇTİ | uyuşmazlık 0; eşik-yakını 0; FEM gerekli 0, ETABS gerekli 0 |
| ort | P75 | V4-T-DUY | W | BİLGİ | 0 |
| ort | P75 | V4-CD1 | G | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| ort | P75 | V4-CD2 | G | KALDI | program/ETABS min 0.944 (1 satır < 0,95; 414 satır) |
| ort | P75 | V4-CD2b | G | GEÇTİ | ETABS D/C ≥ 0,5×kritik: 186 satır, min oran 0.971 |
| ort | P75 | V4-CD3 | G | GEÇTİ | kritik D/C ETABS 0.7565 program 0.7579; (ETABS−program)/ETABS = -0.18 % |
| ort | P75 | V4-CD1 | W | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır |
| ort | P75 | V4-CD2 | W | GEÇTİ | program/ETABS min 0.955 (0 satır < 0,95; 108 satır) |
| ort | P75 | V4-CD2b | W | GEÇTİ | ETABS D/C ≥ 0,5×kritik: 34 satır, min oran 0.999 |
| ort | P75 | V4-CD3 | W | GEÇTİ | kritik D/C ETABS 0.8160 program 0.9094; (ETABS−program)/ETABS = -11.44 % |
