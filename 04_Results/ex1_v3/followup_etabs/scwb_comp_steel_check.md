# Ö1 V3 — SCWB: basınç donatılı elle Mn kontrolü (iç Critic k2 §6.3 / dış hakem (c); 2026-11-22, Claude Code fork; ETABS yok)

**Dosya adı notu:** direktifteki ad `scwb_comp_steel_check.md` olarak yazıldı; ham: `scwb_comp_steel_rows.csv`, `scwb_comp_steel_stdout.txt`; araç `03_Code_Execution/tools/ex1_v3_scwb_compsteel_check.py` (`python -I -X utf8`, proje kökünden). SHA-256: araç `b93adf72…5a58`, rows `0cef9c97…d097`, stdout `a2180753…bfbf`.
Etiketler: PROGRAM / ELLE (programın formülü veya bağımsız elle hesap) / ÇIKARIM. **Bu belge ETABS'in basınç donatısını kullandığını göstermez**; ETABS Mnb'si OAPI'den okunamaz. Soru yalnız: hakemin "%1–2'lik seviye farkı" adayı (ETABS'in ΣMnb'de basınç donatısı katkısını saymak) sayıca makul mü.

## Girdi ve yöntem
- O1-P kiriş grupları (`O1-P/evalonly_evalonly.txt`, BEAMGROUP): Bx_S12 250×600 (As üst 508 / alt 508), Bx_S34 250×400 (654 / 390), By_S12 250×650 (555 / 555), By_S34 250×400 (644 / 391); hepsi fc = 40; d = h − 60; basınç donatısı ağırlık merkezi d' = 60 mm; fy = 420 (programın SCWB'de kullandığı nominal; `Checks.vb` StrongColumn: `AciBeam.Flexure(..., 420.0).Mn`).
- (A) PROGRAM formülü: tek donatılı, basınç donatısı ihmal (`AciBeam.Flexure`). Yeniden hesabın doğruluğu: `SCWB_separation.csv` "ELLE_Mb_base" ile **96/96 satırda |fark| ≤ %0,2** (eşleşmeyen 0).
- (B1) basınç donatılı, birim şekil değiştirme uygunluğu, fs' = ±fy ile sınırlı; (B2) B1 + yer değiştiren beton düzeltmesi (As'(fs' − 0,85 fc)). ΣMnb birleşim kuralı programınki: iki kirişli birleşimde (aynı grup) MnÜst + MnAlt, tek kirişli birleşimde max(MnÜst, MnAlt).
- "Gerekli" sütunu = ETABS ΣMnc'si PROGRAM ΣMnc'sine eşit varsayılırsa, ETABS oranından ters çözülen ETABS ΣMnb / ELLE ΣMnb (= 1 / `impliedBase_over_PROGRAM`).

## Sonuçlar (96 birleşim × doğrultu; P_rep ETABS-DOĞRUDAN oranları ile)
| Büyüklük | min | medyan | maks |
|---|---|---|---|
| Basınç donatılı / tek donatılı ΣMnb, B1 | 1,0135 | 1,0167 | 1,0389 |
| Aynısı, B2 | 1,0152 | 1,0181 | 1,0414 |
| "Gerekli" ETABS ΣMnb / ELLE (ΣMnc_ETABS = ΣMnc_PROGRAM varsayımı) | 1,0041 | 1,0155 | 1,0383 |
| İma edilen ETABS ΣMnc / PROGRAM ΣMnc, ETABS ΣMnb = tek donatılı | 0,9631 | 0,9847 | 0,9959 |
| İma edilen ETABS ΣMnc / PROGRAM ΣMnc, ETABS ΣMnb = B1 | 0,9771 | 1,0035 | 1,0341 |
| Aynısı, B2 | 0,9788 | 1,0050 | 1,0366 |

- B1'de 96 satırın 68'i |1 − oran| ≤ 0,01 içinde (B2'de 62); 8 satır < 0,99 (hepsi By_S34: J003/J004/J023/J024/J303/J304/J323/J324, 0,9771–0,9777), 20 satır > 1,01 (12 Bx_S34, 8 By_S34).
- **Bağlayıcı çatı birleşimleri (ETABS oranı 1,206; Bx_S34 doğrultusu: J104, J124, J204, J224):** basınç donatısı ΣMnb'yi +%3,83 artırır (B1), oysa ETABS oranını açıklamak için ΣMnc eşit varsayımında yalnız +%1,63 gerekir. B1 varsayımında ima edilen ETABS ΣMnc / PROGRAM = 1,0217 (yani aşırı açıklama: ETABS ΣMnc'si programınkinden %2,2 yüksek çıkmalı). Aynı birleşimlerin y doğrultusu (ETABS oranı 1,969) 0,9982.
- **Donatı ölçeği ×1,2 deneyi (çatı, 10 sapan satır):** ΣMnb ölçekli/taban — tek donatılı 1,1899–1,1900; basınç donatılı B1/B2 1,1725–1,1730; ΣMnc sabit varsayımında ETABS'ten ima edilen 1,1326–1,1527. Basınç donatısı ölçek oranını 1,19'dan 1,173'e indirir (doğru yön), ama ima edilen 1,133–1,153'e **yetmez**. 86 sapmayan satırda gözlenen ölçek 1,19 (tek donatılı), yani ETABS bu satırlarda basınç donatılı modelden (1,173) değil, tek donatılı ölçekten daha uyumlu görünür (ÇIKARIM; ΣMnc'nin Pu'ya bağlı değişimi karışabilir).

## Yorum (ÇIKARIM; kanıtlanmadı)
1. Basınç donatısı katkısı büyüklük olarak hakemin %1–2 adayıyla uyumludur: medyan +%1,67 (B1), ima edilen medyan seviye farkı −%1,5'ten +%0,35'e iner. Bu, iç Critic'in "seviye farkı ΣMnb tarafında olabilir" alternatifinin sayıca makul olduğunu gösterir; "fark ΣMnc tarafındadır" cümlesi bu nedenle yazılamaz (REPORT.md buna göre düzeltildi).
2. Ancak bağımsız kanıt değil: ETABS'in Mnb'sinde basınç donatısını saydığı OAPI'den okunmadı; satır bazında desen uymuyor (bağlayıcı çatı satırlarında B1 aşırı açıklıyor, By_S34 3. kat/4. kat satırlarında 8 satır −%2,3'e düşüyor, ölçek deneyindeki 10 çatı satırı açıklanmıyor). Tek bir nedenle (basınç donatısı) bütün satırlar açıklanamaz; PMM yüzeyi/Pu seçimi (dış hakem adayları) hâlâ açık.
3. Sonuç iddia sınırı: "SCWB farkı ETABS'in basınç donatısını saymasından kaynaklanır" yazılamaz; yazılabilir: "basınç donatısı katkısı +%1,35…+%3,89 (B1) ΣMnb farkı doğurur; bu büyüklük gözlenen program/ETABS oran farkıyla (+%1,05…+%2,54) aynı mertebedir; nedensellik doğrulanmadı."
4. Düzeltme PCR'ı (kolon ΣMnc/ΣMnb değerlendirmesi) bu kontrol sonucuna bağlanmaz; programın SCWB ΣMnb formülü (basınç donatısı ihmal) kiriş eğilme kapasitesi için muhafazakâr, ama SCWB için **güvensiz yöndedir** (ΣMnb düşük hesaplanır ⇒ program oranı ΣMnc/ΣMnb yüksek ⇒ ETABS'e göre iyimser), bu nedenle program oranına ek pay (dış hakem: ×1,04 duyarlılık) PCR-28 kapsamı dışında ayrı bir duyarlılık işidir.
