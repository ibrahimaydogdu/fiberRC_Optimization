# SCWB: ETABS mutlak ΣMnc/ΣMnb tablosu (ETABS-DOĞRUDAN; JOINT satırları, 48 birleşim × 2 doğrultu, günlük `console_all.txt`)

Kapı eşiği DONUK: program/ETABS − 1 ≤ +%2 (EX1_V3_PLAN §3). Tablo yeni ölçüm değildir; mevcut günlüklerin yeniden okunmasıdır. x/y eşlemesi "ETABS ilk = program x" varsayımıdır (k1_followup §1; sayısal tutarlılıkla desteklenir, GetLocalAxes ile doğrulanmadı).
Yönetmelik eşiği: ΣMnc/ΣMnb ≥ 1,2 (ACI 318M-14 18.7.3.2). "ETABS<1,20" = ETABS mutlak oranı eşiğin altında olan birleşim sayısı (her birleşim için min(ETABS ilk, ETABS ikinci)).

| tasarım | küme | ETABS min oran | ETABS min birleşimi | program min oran | program/ETABS−1 min…maks | ETABS<1,20 birleşim | ETABS<1,25 birleşim |
|---|---|---|---|---|---|---|---|
| O1-P | kayıtlı8 | 1.206 | C104 | 1.226 | +1.24%…+2.38% | 0 | 6 |
| O1-F1 | kayıtlı8 | 1.455 | C104 | 1.405 | -9.69%…+2.35% | 0 | 0 |
| O1-P2 | kayıtlı8 | 1.242 | C014 | 1.266 | +1.05%…+2.47% | 0 | 2 |
| O1-Z1 | kayıtlı8 | 1.455 | C104 | 1.488 | +1.34%…+2.43% | 0 | 0 |
| O1-L0 | kayıtlı8 | 1.206 | C014 | 1.226 | +1.25%…+2.38% | 0 | 6 |
| O1-F2 | kayıtlı8 | 1.206 | C014 | 1.226 | +0.56%…+2.38% | 0 | 6 |
| O1-ABC | kayıtlı8 | 1.247 | C114 | 1.263 | +1.26%…+2.39% | 0 | 2 |
| O1-BTO1D | kayıtlı8 | 1.223 | C104 | 1.243 | +1.40%…+2.54% | 0 | 4 |
| O1-ACT1 | kayıtlı+ | 1.192 | C104 | 1.212 | +1.21%…+2.46% | 4 | 6 |
| R01 | R10 | 1.227 | C014 | 1.247 | +1.26%…+2.37% | 0 | 6 |
| R02 | R10 | 1.209 | C104 | 1.228 | +1.24%…+2.40% | 0 | 6 |
| R03 | R10 | 1.248 | C104 | 1.272 | +1.33%…+2.41% | 0 | 4 |
| R04 | R10 | 1.282 | C014 | 1.309 | +1.30%…+2.38% | 0 | 0 |
| R05 | R10 | 1.215 | C014 | 1.238 | +1.40%…+2.48% | 0 | 2 |
| R06 | R10 | 1.336 | C114 | 1.362 | +1.72%…+3.32% | 0 | 0 |
| R07 | R10 | 1.295 | C114 | 1.311 | +1.24%…+2.88% | 0 | 0 |
| R08 | R10 | 1.219 | C014 | 1.239 | +1.27%…+2.39% | 0 | 6 |
| R09 | R10 | 1.235 | C014 | 1.258 | +1.18%…+2.37% | 0 | 2 |
| R10 | R10 | 1.249 | C114 | 1.265 | +1.28%…+2.44% | 0 | 2 |
| R11 | R10 | 1.303 | C114 | 1.324 | +1.31%…+2.46% | 0 | 0 |
| R12 | R10 | 1.261 | C011 | 1.205 | -9.44%…+2.46% | 0 | 0 |
| SC1 | zorlama7 | 0.458 | C104 | 0.438 | -16.98%…+1.48% | 44 | 44 |
| SC2 | zorlama7 | 0.459 | C104 | 0.440 | -13.77%…+1.49% | 34 | 34 |
| SC3 | zorlama7 | 0.612 | C104 | 0.598 | -13.15%…+1.80% | 28 | 32 |
| SC4 | zorlama7 | 0.493 | C014 | 0.475 | -18.82%…+1.99% | 40 | 40 |
| SC5 | zorlama7 | 0.485 | C104 | 0.465 | -18.60%…+2.00% | 34 | 34 |
| SC6 | zorlama7 | 0.584 | C014 | 0.562 | -17.03%…+1.84% | 42 | 42 |
| SC7 | zorlama7 | 0.483 | C014 | 0.463 | -17.06%…+1.69% | 44 | 44 |

Özet: okunan 28 tasarım; ETABS min oran en küçük 0.458; ETABS < 1,20 birleşimi olan tasarım sayısı 8; program/ETABS−1 genel aralık -18.82% … +3.32% (F1/F2 lifli: program lif katkısını sayar, ETABS saymaz; işaret ters olabilir).

## Havuz (kayıtlı 863 T = 0 tasarım; `margins/all_T0_margins.csv`, program SCWB marjı = 1 − 1,2/oran): HESAP

| program SCWB marjı eşiği | tasarım sayısı |
|---|---|
| < 0.0125 | 56 |
| < 0.02 | 112 |
| < 0.025 | 194 |
| < 0.0321 | 255 |
| < 0.03846 | 336 |
| < 0.05 | 447 |

En küçük marj SCWB olan tasarım sayısı: **79** (diğerleri: PM 0, JS 0, DR 0, Q 784, BSH 0, CSH 0; toplam 863). 'Aktif kısıt 79' kaynağı: `jt_offline/JT_offline_report.md` madde 4 ("en dar marj Q (784 tasarım) ve SCWB (79 tasarım)"): 7 marjın (PM, SCWB, JS, DR, Q, BSH, CSH) en küçüğü SCWB olan tasarım sayısıdır; bir "aktif" EŞİK tanımı değildir (marj < 0,05 olan 447 tasarım ayrı bir sayıdır).

## ×1,04 çevrimdışı duyarlılık (eşik 1,20 → 1,248; program ve eşik dosyaları değişmez): HESAP

Kural: program oranı ≥ 1,248 ⇔ SCWB marjı ≥ 1 − 1,2/1,248 = 0,03846. Kayıtlı havuz yeniden ARANMADI; "en ucuz kalan" yalnız bu havuzdaki alt kümedir, yeniden aramanın sonucu bilinmez ("tolerans maliyeti %X" cümlesi YASAK).

| kriter | lif bayrağı | n | en ucuz (tüm havuz) TL | marj | kalan n | en ucuz kalan TL | fark % | kalanın marjı |
|---|---|---|---|---|---|---|---|---|
| ×1,04 (marj ≥ 0,03846) | 0 | 408 | 1386277.29 | 0.0212 | 247 | 1394414.83 | +0.59 | 0.0415 |
| program/ETABS maks +%3,32 kapsaması (marj ≥ 0,0321) | 0 | 408 | 1386277.29 | 0.0212 | 294 | 1394414.83 | +0.59 | 0.0415 |
| ×1,04 (marj ≥ 0,03846) | 1 | 455 | 1392753.22 | 0.0485 | 280 | 1392753.22 | +0.00 | 0.0485 |
| program/ETABS maks +%3,32 kapsaması (marj ≥ 0,0321) | 1 | 455 | 1392753.22 | 0.0485 | 314 | 1392753.22 | +0.00 | 0.0485 |

Not: lif bayrağı 1 = lifli senaryo (`all_T0_margins.csv` 2. sütun); lifli kümede lif miktarı çoğu tasarımda 0 olabilir (phase3_stats): "lifli pahalı/ekonomik" yorumu YASAK. Elenen en ucuz tasarım yerine gelen tasarım için ETABS koşusu YAPILMADI.

