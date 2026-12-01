# Ö3 V1 / V2-a kapı tablosu (ETABS 22.6.0 ↔ Ex3Model/FemCore; statik tutarlılık turu)

Eşikler: `GATES_FROZEN.md` (koşudan önce donduruldu, değişmedi). Tasarımlar (`Program.vb` `DesignX`): mid {2,2,2,2,1,1,1,1,1,1,0,1}, big {6,4,5,4,3,3,3,3,3,3,0,1}, min {0,2,0,2,0,0,0,0,0,0,0,0} (code_fixes.md tanımları); ort {3,1,2,3,0,2,1,3,2,0,1,2} (yalnız kolon X ≠ Y yönelim testi). Modeller: G brüt, W çatlamış (0,70/0,35). Hücre: durum: ölçüm. Ham: `<tasarım>/stdout.txt`, `gates_*.txt`, CSV'ler.

## Tasarım mid

| Kapı | Ölçüt | Eşik | G | W |
|---|---|---|---|---|
| V1-DOF | GetActiveDOF altısı True | altısı True | **GEÇTİ**: T,T,T,T,T,T | **GEÇTİ**: T,T,T,T,T,T |
| V1-GEO | nokta/çerçeve sayısı ve uç koordinatları | 27/42; ≤ 1e-6 m | **KALDI**: 29 nokta, 42 çerçeve; maks koordinat farkı 0.00E+000 m | **KALDI**: 29 nokta, 42 çerçeve; maks koordinat farkı 0.00E+000 m |
| V1-SEC | kesit boyutu (T3/T2) ↔ FEM | ≤ 1e-9 m | **GEÇTİ**: maks fark 0.00E+000 m | **GEÇTİ**: maks fark 0.00E+000 m |
| V1-SEC | I33, I22 (GetSectProps) ↔ FEM | ≤ 1e-4 | **GEÇTİ**: maks bağıl fark 8.88E-016 | **GEÇTİ**: maks bağıl fark 8.88E-016 |
| V1-SEC | yönlendirme kosinüsleri (yerel 1, 2, 3) ↔ FEM Axes | ≤ 1e-6 | **GEÇTİ**: maks fark 0.00E+000 | **GEÇTİ**: maks fark 0.00E+000 |
| V1-SEC | kolon yönelimi (X boyutu, Y boyutu) ↔ tasarım | eşit | **GEÇTİ**: C3: ETABS X 300.0 x Y 300.0 mm; beklenen X 300 x Y 300; C2: ETABS X 300.0 x Y 300.0 mm; beklenen X 300 x Y 300; C1: ETABS X 300.0 x Y 300.0 mm; beklenen X 300 x Y 300 | **GEÇTİ**: C3: ETABS X 300.0 x Y 300.0 mm; beklenen X 300 x Y 300; C2: ETABS X 300.0 x Y 300.0 mm; beklenen X 300 x Y 300; C1: ETABS X 300.0 x Y 300.0 mm; beklenen X 300 x Y 300 |
| V1-DIA | kat diyaframı atamaları (D1, D2 rijit) | FEM ile eşit | **GEÇTİ**: 18 kat düğümü atanmış; semi-rigid False | **GEÇTİ**: 18 kat düğümü atanmış; semi-rigid False |
| V1-RES | mesnet (9 taban düğümü, altı DOF tutulu) | FEM ile eşit | **GEÇTİ**: 9 mesnet düğümü | **GEÇTİ**: 9 mesnet düğümü |
| V1-LOAD | taban reaksiyonu ↔ ELLE kapalı form (SW, G1, G2, QPk_f, WX, WY, HX, HY) | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00000 (SW Fz ETABS 515.2500 elle 515.2500) | **GEÇTİ**: maks bağıl fark %0.00000 (SW Fz ETABS 515.2500 elle 515.2500) |
| V2a-G | ΣFz (SW, G1, G2, QPk_f) ETABS ↔ FEM | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00000 (SW ETABS 515.2500 FEM 515.2500) | **GEÇTİ**: maks bağıl fark %0.00000 (SW ETABS 515.2500 FEM 515.2500) |
| V2a-FE2 | taban kesmesi (WX Fx, WY Fy, HX, HY) ETABS ↔ FEM | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00000 (HX ETABS -2.0000 FEM -2.0000) | **GEÇTİ**: maks bağıl fark %0.00000 (HY ETABS -2.0000 FEM -2.0000) |
| V2a-FE1 | periyotlar (6 mod; ETABS 6, FEM 6) ETABS ↔ FEM | ≤ %0,5 (uyarı %0,3) | **GEÇTİ**: maks \|fark\| %0.0075 | **GEÇTİ**: maks \|fark\| %0.0209 |
| V2a-FE3 | düğüm yer değiştirmeleri (27 düğüm x 15 desen, U ve R ayrı) ETABS ↔ FEM | ≤ %0,5 | **GEÇTİ**: maks bağıl fark %0.04528 (QP1_2 dönme) | **GEÇTİ**: maks bağıl fark %0.07000 (QP3_2 dönme) |
| V2a-FE4 | çubuk uç kuvvetleri (42 eleman x 15 desen; P V2 V3 T M2 M3) | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.05521 (QP3_2) | **GEÇTİ**: maks bağıl fark %0.07895 (QP0_2) |
| V2a-FE4st | ara istasyon kuvvetleri (kiriş 9, kolon 5 istasyon) | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.05053 (QP3_2) | **GEÇTİ**: maks bağıl fark %0.08626 (QP0_2) |

## Tasarım big

| Kapı | Ölçüt | Eşik | G | W |
|---|---|---|---|---|
| V1-DOF | GetActiveDOF altısı True | altısı True | **GEÇTİ**: T,T,T,T,T,T | **GEÇTİ**: T,T,T,T,T,T |
| V1-GEO | nokta/çerçeve sayısı ve uç koordinatları | 27/42; ≤ 1e-6 m | **KALDI**: 29 nokta, 42 çerçeve; maks koordinat farkı 0.00E+000 m | **KALDI**: 29 nokta, 42 çerçeve; maks koordinat farkı 0.00E+000 m |
| V1-SEC | kesit boyutu (T3/T2) ↔ FEM | ≤ 1e-9 m | **GEÇTİ**: maks fark 0.00E+000 m | **GEÇTİ**: maks fark 0.00E+000 m |
| V1-SEC | I33, I22 (GetSectProps) ↔ FEM | ≤ 1e-4 | **GEÇTİ**: maks bağıl fark 6.66E-016 | **GEÇTİ**: maks bağıl fark 6.66E-016 |
| V1-SEC | yönlendirme kosinüsleri (yerel 1, 2, 3) ↔ FEM Axes | ≤ 1e-6 | **GEÇTİ**: maks fark 0.00E+000 | **GEÇTİ**: maks fark 0.00E+000 |
| V1-SEC | kolon yönelimi (X boyutu, Y boyutu) ↔ tasarım | eşit | **GEÇTİ**: C3: ETABS X 400.0 x Y 400.0 mm; beklenen X 400 x Y 400; C2: ETABS X 400.0 x Y 400.0 mm; beklenen X 400 x Y 400; C1: ETABS X 400.0 x Y 400.0 mm; beklenen X 400 x Y 400 | **GEÇTİ**: C3: ETABS X 400.0 x Y 400.0 mm; beklenen X 400 x Y 400; C2: ETABS X 400.0 x Y 400.0 mm; beklenen X 400 x Y 400; C1: ETABS X 400.0 x Y 400.0 mm; beklenen X 400 x Y 400 |
| V1-DIA | kat diyaframı atamaları (D1, D2 rijit) | FEM ile eşit | **GEÇTİ**: 18 kat düğümü atanmış; semi-rigid False | **GEÇTİ**: 18 kat düğümü atanmış; semi-rigid False |
| V1-RES | mesnet (9 taban düğümü, altı DOF tutulu) | FEM ile eşit | **GEÇTİ**: 9 mesnet düğümü | **GEÇTİ**: 9 mesnet düğümü |
| V1-LOAD | taban reaksiyonu ↔ ELLE kapalı form (SW, G1, G2, QPk_f, WX, WY, HX, HY) | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00000 (SW Fz ETABS 984.0000 elle 984.0000) | **GEÇTİ**: maks bağıl fark %0.00000 (SW Fz ETABS 984.0000 elle 984.0000) |
| V2a-G | ΣFz (SW, G1, G2, QPk_f) ETABS ↔ FEM | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00000 (SW ETABS 984.0000 FEM 984.0000) | **GEÇTİ**: maks bağıl fark %0.00000 (SW ETABS 984.0000 FEM 984.0000) |
| V2a-FE2 | taban kesmesi (WX Fx, WY Fy, HX, HY) ETABS ↔ FEM | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00000 (HY ETABS -2.0000 FEM -2.0000) | **GEÇTİ**: maks bağıl fark %0.00000 (WX ETABS -49.8750 FEM -49.8750) |
| V2a-FE1 | periyotlar (6 mod; ETABS 6, FEM 6) ETABS ↔ FEM | ≤ %0,5 (uyarı %0,3) | **GEÇTİ**: maks \|fark\| %0.0045 | **GEÇTİ**: maks \|fark\| %0.0126 |
| V2a-FE3 | düğüm yer değiştirmeleri (27 düğüm x 15 desen, U ve R ayrı) ETABS ↔ FEM | ≤ %0,5 | **GEÇTİ**: maks bağıl fark %0.03734 (QP1_2 dönme) | **GEÇTİ**: maks bağıl fark %0.06022 (QP0_2 dönme) |
| V2a-FE4 | çubuk uç kuvvetleri (42 eleman x 15 desen; P V2 V3 T M2 M3) | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.04789 (QP1_2) | **GEÇTİ**: maks bağıl fark %0.07003 (QP2_2) |
| V2a-FE4st | ara istasyon kuvvetleri (kiriş 9, kolon 5 istasyon) | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.03939 (QP1_2) | **GEÇTİ**: maks bağıl fark %0.06993 (QP2_2) |

## Tasarım min

| Kapı | Ölçüt | Eşik | G | W |
|---|---|---|---|---|
| V1-DOF | GetActiveDOF altısı True | altısı True | **GEÇTİ**: T,T,T,T,T,T | **GEÇTİ**: T,T,T,T,T,T |
| V1-GEO | nokta/çerçeve sayısı ve uç koordinatları | 27/42; ≤ 1e-6 m | **KALDI**: 29 nokta, 42 çerçeve; maks koordinat farkı 0.00E+000 m | **KALDI**: 29 nokta, 42 çerçeve; maks koordinat farkı 0.00E+000 m |
| V1-SEC | kesit boyutu (T3/T2) ↔ FEM | ≤ 1e-9 m | **GEÇTİ**: maks fark 0.00E+000 m | **GEÇTİ**: maks fark 0.00E+000 m |
| V1-SEC | I33, I22 (GetSectProps) ↔ FEM | ≤ 1e-4 | **GEÇTİ**: maks bağıl fark 6.66E-016 | **GEÇTİ**: maks bağıl fark 6.66E-016 |
| V1-SEC | yönlendirme kosinüsleri (yerel 1, 2, 3) ↔ FEM Axes | ≤ 1e-6 | **GEÇTİ**: maks fark 0.00E+000 | **GEÇTİ**: maks fark 0.00E+000 |
| V1-SEC | kolon yönelimi (X boyutu, Y boyutu) ↔ tasarım | eşit | **GEÇTİ**: C3: ETABS X 250.0 x Y 250.0 mm; beklenen X 250 x Y 250; C2: ETABS X 250.0 x Y 250.0 mm; beklenen X 250 x Y 250; C1: ETABS X 250.0 x Y 250.0 mm; beklenen X 250 x Y 250 | **GEÇTİ**: C3: ETABS X 250.0 x Y 250.0 mm; beklenen X 250 x Y 250; C2: ETABS X 250.0 x Y 250.0 mm; beklenen X 250 x Y 250; C1: ETABS X 250.0 x Y 250.0 mm; beklenen X 250 x Y 250 |
| V1-DIA | kat diyaframı atamaları (D1, D2 rijit) | FEM ile eşit | **GEÇTİ**: 18 kat düğümü atanmış; semi-rigid False | **GEÇTİ**: 18 kat düğümü atanmış; semi-rigid False |
| V1-RES | mesnet (9 taban düğümü, altı DOF tutulu) | FEM ile eşit | **GEÇTİ**: 9 mesnet düğümü | **GEÇTİ**: 9 mesnet düğümü |
| V1-LOAD | taban reaksiyonu ↔ ELLE kapalı form (SW, G1, G2, QPk_f, WX, WY, HX, HY) | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00000 (SW Fz ETABS 372.9375 elle 372.9375) | **GEÇTİ**: maks bağıl fark %0.00000 (SW Fz ETABS 372.9375 elle 372.9375) |
| V2a-G | ΣFz (SW, G1, G2, QPk_f) ETABS ↔ FEM | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00000 (SW ETABS 372.9375 FEM 372.9375) | **GEÇTİ**: maks bağıl fark %0.00000 (SW ETABS 372.9375 FEM 372.9375) |
| V2a-FE2 | taban kesmesi (WX Fx, WY Fy, HX, HY) ETABS ↔ FEM | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00000 (HX ETABS -2.0000 FEM -2.0000) | **GEÇTİ**: maks bağıl fark %0.00000 (HX ETABS -2.0000 FEM -2.0000) |
| V2a-FE1 | periyotlar (6 mod; ETABS 6, FEM 6) ETABS ↔ FEM | ≤ %0,5 (uyarı %0,3) | **GEÇTİ**: maks \|fark\| %0.0047 | **GEÇTİ**: maks \|fark\| %0.0128 |
| V2a-FE3 | düğüm yer değiştirmeleri (27 düğüm x 15 desen, U ve R ayrı) ETABS ↔ FEM | ≤ %0,5 | **GEÇTİ**: maks bağıl fark %0.04900 (QP2_2 dönme) | **GEÇTİ**: maks bağıl fark %0.07364 (QP2_2 dönme) |
| V2a-FE4 | çubuk uç kuvvetleri (42 eleman x 15 desen; P V2 V3 T M2 M3) | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.05859 (QP0_2) | **GEÇTİ**: maks bağıl fark %0.08148 (QP0_2) |
| V2a-FE4st | ara istasyon kuvvetleri (kiriş 9, kolon 5 istasyon) | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.05464 (QP0_2) | **GEÇTİ**: maks bağıl fark %0.09033 (QP2_2) |

## Tasarım ort

| Kapı | Ölçüt | Eşik | G | W |
|---|---|---|---|---|
| V1-DOF | GetActiveDOF altısı True | altısı True | **GEÇTİ**: T,T,T,T,T,T | **GEÇTİ**: T,T,T,T,T,T |
| V1-GEO | nokta/çerçeve sayısı ve uç koordinatları | 27/42; ≤ 1e-6 m | **KALDI**: 29 nokta, 42 çerçeve; maks koordinat farkı 0.00E+000 m | **KALDI**: 29 nokta, 42 çerçeve; maks koordinat farkı 0.00E+000 m |
| V1-SEC | kesit boyutu (T3/T2) ↔ FEM | ≤ 1e-9 m | **GEÇTİ**: maks fark 0.00E+000 m | **GEÇTİ**: maks fark 0.00E+000 m |
| V1-SEC | I33, I22 (GetSectProps) ↔ FEM | ≤ 1e-4 | **GEÇTİ**: maks bağıl fark 1.11E-015 | **GEÇTİ**: maks bağıl fark 1.11E-015 |
| V1-SEC | yönlendirme kosinüsleri (yerel 1, 2, 3) ↔ FEM Axes | ≤ 1e-6 | **GEÇTİ**: maks fark 0.00E+000 | **GEÇTİ**: maks fark 0.00E+000 |
| V1-SEC | kolon yönelimi (X boyutu, Y boyutu) ↔ tasarım | eşit | **GEÇTİ**: C3: ETABS X 350.0 x Y 250.0 mm; beklenen X 350 x Y 250; C2: ETABS X 300.0 x Y 400.0 mm; beklenen X 300 x Y 400; C1: ETABS X 250.0 x Y 350.0 mm; beklenen X 250 x Y 350 | **GEÇTİ**: C3: ETABS X 350.0 x Y 250.0 mm; beklenen X 350 x Y 250; C2: ETABS X 300.0 x Y 400.0 mm; beklenen X 300 x Y 400; C1: ETABS X 250.0 x Y 350.0 mm; beklenen X 250 x Y 350 |
| V1-DIA | kat diyaframı atamaları (D1, D2 rijit) | FEM ile eşit | **GEÇTİ**: 18 kat düğümü atanmış; semi-rigid False | **GEÇTİ**: 18 kat düğümü atanmış; semi-rigid False |
| V1-RES | mesnet (9 taban düğümü, altı DOF tutulu) | FEM ile eşit | **GEÇTİ**: 9 mesnet düğümü | **GEÇTİ**: 9 mesnet düğümü |
| V1-LOAD | taban reaksiyonu ↔ ELLE kapalı form (SW, G1, G2, QPk_f, WX, WY, HX, HY) | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00000 (SW Fz ETABS 546.8125 elle 546.8125) | **GEÇTİ**: maks bağıl fark %0.00000 (SW Fz ETABS 546.8125 elle 546.8125) |
| V2a-G | ΣFz (SW, G1, G2, QPk_f) ETABS ↔ FEM | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00000 (SW ETABS 546.8125 FEM 546.8125) | **GEÇTİ**: maks bağıl fark %0.00000 (SW ETABS 546.8125 FEM 546.8125) |
| V2a-FE2 | taban kesmesi (WX Fx, WY Fy, HX, HY) ETABS ↔ FEM | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00000 (HX ETABS -2.0000 FEM -2.0000) | **GEÇTİ**: maks bağıl fark %0.00000 (HY ETABS -2.0000 FEM -2.0000) |
| V2a-FE1 | periyotlar (6 mod; ETABS 6, FEM 6) ETABS ↔ FEM | ≤ %0,5 (uyarı %0,3) | **GEÇTİ**: maks \|fark\| %0.0069 | **GEÇTİ**: maks \|fark\| %0.0132 |
| V2a-FE3 | düğüm yer değiştirmeleri (27 düğüm x 15 desen, U ve R ayrı) ETABS ↔ FEM | ≤ %0,5 | **GEÇTİ**: maks bağıl fark %0.00665 (QP2_2 ötelenme) | **GEÇTİ**: maks bağıl fark %0.00960 (QP0_2 ötelenme) |
| V2a-FE4 | çubuk uç kuvvetleri (42 eleman x 15 desen; P V2 V3 T M2 M3) | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00364 (QP1_2) | **GEÇTİ**: maks bağıl fark %0.00590 (QP3_2) |
| V2a-FE4st | ara istasyon kuvvetleri (kiriş 9, kolon 5 istasyon) | ≤ %0,1 | **GEÇTİ**: maks bağıl fark %0.00428 (HY) | **GEÇTİ**: maks bağıl fark %0.00722 (SW) |

## Bu turda yapılmayan kapılar

| Kapı | Durum |
|---|---|
| CD1 | YAPILMADI (kapsam dışı; geçti sayılmaz) |
| CD2 | YAPILMADI (kapsam dışı; geçti sayılmaz) |
| CD3 | YAPILMADI (kapsam dışı; geçti sayılmaz) |
| B1 | YAPILMADI (kapsam dışı; geçti sayılmaz) |
| B2 | YAPILMADI (kapsam dışı; geçti sayılmaz) |
| kolon iki eksenli D/C | YAPILMADI (kapsam dışı; geçti sayılmaz) |
| δns/δs eşlemesi (C-9) | YAPILMADI (kapsam dışı; geçti sayılmaz) |

## V1-GEO post-hoc ve V1-GEO-b (EK-1, 2026-11-22/23; dondurulan eşik değişmedi)

Kaynak: `posthoc/geo_mid/console_geo_mid.txt`, `posthoc/geo_ort/console_geo_ort.txt` (EtabsEx3Dc.exe `c3b2badc…`, Ex3Model.dll `0379101b…`). V1-GEO-b yalnız **mid ve ort** tasarımlarında koşuldu (big ve min için koşulmadı: YAPILMADI).

| Kapı | Ölçüt | Eşik | mid | ort | Durum / etiket |
|---|---|---|---|---|---|
| V1-GEO (post-hoc) | nokta/çerçeve sayısı (dondurulan kapı; yukarıdaki 4 tasarım satırı) | 27/42; ≤ 1e-6 m | analizden önce 27, sonra 29 nokta; çerçeve 42 | aynı | **KALDI (açıklanmış)**; GEÇTİ yazılmaz |
| V1-GEO-b (a) | FEM 27 düğümü ETABS'te aynı koordinatta | 27/27; ≤ 1e-6 m | 27/27, maks fark 0 | 27/27, maks fark 0 | GEÇTİ (AÇIKLAYICI, POST-HOC) |
| V1-GEO-b (b) | fazlalık nokta sayısı = kat sayısı (2); GetConnectivity bağlı nesne = 0 | 2; 0 | 2 (nokta 28: 6;5;7,0 D2; nokta 29: 6;5;3,5 D1); bağlı nesne 0, 0 | aynı | GEÇTİ (AÇIKLAYICI, POST-HOC) |
| V1-GEO-b (c) | fazlalık nokta (x, y) ↔ ETABS "Centers Of Mass And Rigidity" XCM/YCM | ≤ 1e-3 m | XCM/YCM kat 1 ve 2: 6; 5 (tablo tam sayı basar); nokta 6,000000; 5,000000 | aynı | GEÇTİ (AÇIKLAYICI, POST-HOC; değer konsoldan okundu, tablo duyarlılığı 1e-3 m'den kaba olabilir: ÇIKARIM) |
| V1-GEO-b (d) | ETABS kütle merkezi ↔ ELLE (öz ağırlık + G yayılı bileşkesi) kütle merkezi | ≤ 1e-3 m | ELLE 6,000000; 5,000000 (iki kat); plan merkezi (6; 5) ile örtüşür | aynı | GEÇTİ (AÇIKLAYICI, POST-HOC) |
| V1-GEO-b (e) | diyaframsız kontrol modeli, analiz sonrası nokta sayısı | = 27 | 27 (fazlalık 0) | 27 (fazlalık 0) | GEÇTİ: "29 = diyafram noktaları" ETABS-DOĞRUDAN (mid, ort) |

Not: V1-GEO-b, V1-GEO'nun yerine geçmez; makalede V1-GEO "geçti" sayılmaz.
