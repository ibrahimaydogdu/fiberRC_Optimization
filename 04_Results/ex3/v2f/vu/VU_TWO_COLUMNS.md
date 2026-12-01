# V2f: Vu iki sütun (ACI d'de / ETABS uç istasyon); n1, PatLLF 0; post-processing, kod değişikliği YOK

Etiketler: ETABS Av/s = ETABS-DOĞRUDAN; Vu(uç) = FEM istasyon kuvveti (ETABS uç V2 ile aynı, bkz. kontrol sütunu); Vu(d) = FEM kuvvet diyagramının x = d uzaklığına doğrusal enterpolasyonu (ÇIKARIM/FEM; tek eleman, ACI 9.4.3.2 koşullarının sağlandığı varsayımı, program grup zarfı DEĞİL); Av/s formülü V2e §3 (HESAP, ETABS sabitleri). d = 390 mm, b = 250, f'c = 30. Yalnız ETABS Av/s > Av,min olan uç istasyonlar.

| kombinasyon | eleman | uç | x (m) | ETABS Av/s | formül(Vu uç) / ETABS | formül(Vu d'de) / ETABS | Vu uç (kN) | Vu d'de (kN) | d'de/uç |
|---|---|---|---|---|---|---|---|---|---|
| G01 | E21 | I | 0.00 | 0.31688 | 0.99968 | 0.9040 | 104.86 | 101.19 | 0.9650 |
| G01 | E21 | J | 6.00 | 0.50972 | 0.99980 | 0.9403 | 128.19 | 124.52 | 0.9714 |
| G02 | E21 | J | 6.00 | 0.24966 | 0.99959 | 0.8986 | 96.72 | 93.67 | 0.9685 |
| G03 | E21 | J | 6.00 | 0.24966 | 0.99959 | 0.8986 | 96.72 | 93.67 | 0.9685 |
| G08 | E21 | J | 6.00 | 0.24966 | 0.99959 | 0.8986 | 96.72 | 93.67 | 0.9685 |
| G10 | E21 | I | 0.00 | 0.35782 | 0.99972 | 0.9150 | 109.81 | 106.14 | 0.9666 |
| G10 | E21 | J | 6.00 | 0.46878 | 0.99978 | 0.9350 | 123.24 | 119.57 | 0.9702 |
| G15 | E21 | I | 0.00 | 0.31467 | 0.99968 | 0.9033 | 104.59 | 100.92 | 0.9649 |
| G15 | E21 | J | 6.00 | 0.51193 | 0.99980 | 0.9405 | 128.46 | 124.79 | 0.9714 |

Özet: uç Vu ile formül/ETABS aralığı 0.999595–0.999803 (n = 9); Vu(d) ile formül/ETABS 0.8986–0.9405. Vu(d) sütunu ETABS-uç kuralından düşüktür (ACI d de daha az talep); büyüklük bu tek tasarım/eleman için, genelleme YOK. Grup zarfı (program) bu tabloda yoktur; programın gerçek Av/s değeri grup zarfı ve etriye aralığı yuvarlaması içerir.
