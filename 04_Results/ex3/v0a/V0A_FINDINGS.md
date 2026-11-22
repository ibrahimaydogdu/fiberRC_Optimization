# Ö3 V0a — tez EDB yük yorumu (2026-11-21, Claude Code; ETABS-DOĞRUDAN OKUMA; taslak)

Kaynak: `Sources/tez_sonuç tablo grafik/örnek_3_son/rc/3B_Örnek3_Ivan_A_Nergin_Ernesto_L_Chagoyen_2022)+wind_19_06_24_BETON.EDB` (SHA-256 `cab4bb9e3bc1a741b228a104d723773cbe794c85783845c9661fc80bc55c1f54`, 340 005 bayt; kopya `C:/etabs_v3_work/o3_rc.EDB` okundu, Sources değişmedi). Araç: `EtabsEx2_V3/bin/Release_p6` `--thesis=` (yalnız okuma); ham: `console.txt`. ETABS 22.6.0. **Not:** bu, TEZİN modeli; N&C 2022 makalesinin SAP2000 modeli değil.

| Bulgu | Değer (ETABS) | Yorum |
|---|---|---|
| Geometri | 27 düğüm; X = 0/6/12 m, Y = 0/5/10 m, Z = 0/3,5/7 m; 42 çerçeve | 3,5 m kat yüksekliği doğrulandı (tezdeki 3,3 m yanlış) |
| Kesitler | kiriş 350×200 (x12) ve 300×200 (x12); kolon 250×250 (x2), 250×300 (x16) | tablo 3 grup yapısıyla uyumlu (çıkarım) |
| Dead | öz ağırlık çarpanı **1,00**; kiriş yayılı yükü 12,00 ve 13,58 kN/m | 4,80 × 2,5 = 12,00; 5,43 × 2,5 = 13,575 → Tablo 1 **alan yükü × 2,5 m** çizgisel yüke çevrilmiş; D öz ağırlığı **ayrıca** (çarpan) içerir |
| Live | 10,00 ve 2,00 kN/m | 4,00 × 2,5; 0,80 × 2,5 |
| Rüzgâr | Wx kiriş yayılı 2,30 / 4,60 kN/m; wy 2,76 / 5,52; ek düğüm yükleri Wx 2,53 (x2), 5,05; wy 3,03 (x2), 6,03; tip Wind | 0,92 × 2,5 = 2,30; 1,01 × 2,5 = 2,525; basınç × 2,5 m (kiriş çizgisel) + düğüm kuvveti; yön ayrı desen (Wx, wy) |
| Kombinasyonlar | 1,2D+1,6L; 1,2D+0,8Wx/0,8Wy; 1,2D+1,4Wx/Wy+0,5L; 0,9D+1,4Wx/Wy | N&C katsayıları (1,4 / 0,8); ±W yok (yalnız +) |
| Alan nesnesi | 0 | döşeme modellenmemiş; yük yolu kiriş çizgisel |

**Sonuç:** tez modelinde yük yorumu "alan yükü × 2,5 m → kiriş çizgisel kN/m" (dış hakem R1 kaygısındaki 40–47 kN/m okuması geçerli değil; 6 m kirişte 12–13,6 kN/m). D öz ağırlık içerir. **Sınır:** bu, tezin yorumudur; N&C 2022 makalesinin kendi yük yolu ile aynı olduğu DOĞRULANAMADI (Şekil 1 okunamadı); N&C Tablo 8 maliyetinden hacim/çelik geri hesabı hâlâ yapılmalı. ±W ve emme tezde yok.
