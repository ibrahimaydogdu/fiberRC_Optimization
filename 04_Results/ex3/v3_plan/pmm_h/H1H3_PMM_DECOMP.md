# H1–H3: ETABS PMM kuvvetlerinde program / el D/C ayrıştırması (2026-12-08)
Kaynak: pmm_h/H*/console_t2diag_*.txt (ETABS 22, RUN_V3_PMM_H1H3_ETABS.bat, exit code 0, DONE var). Kabul ölçütü sağlandı: ETABS ratio H1 0,42419 / H2 0,42964 / H3 0,56273 (beklenen 0,4242 / 0,4296 / 0,5627).
Yöntem: V2f (ETABS PMM zarfı satırındaki P, |MMajor|, |MMinor| → Ex3ColCap ve v3_handcalc_col.py dcr_def/dcr_surf; e_min sarması yok). Betik: scratchpad h13.py (sonuçlar aşağıda).

| Vaka | Satır | P kN | MMajor | MMinor | ETABS | ColCap | EL-TANIM | EL-YÜZEY | E/ColCap | E/TANIM | E/YÜZEY |
|---|---|---|---|---|---|---|---|---|---|---|---|
| H1 G13/E10 (C3 300x250) | Alt | 61,16 | 14,51 | 17,33 | 0,4242 | 0,5343 | 0,5343 | 0,4227 | 0,794 | 0,794 | 1,0035 |
| H1 | Üst | 53,28 | 12,56 | 15,53 | 0,3737 | 0,4716 | 0,4716 | 0,3722 | 0,792 | 0,792 | 1,0040 |
| H2 G01/E5 (C1 300x300) | Alt | 757,16 | 0 | 23,45 | 0,4296 | 0,5176* | 0,4177 | 0,4177 | 0,830 | 1,029 | 1,029 |
| H2 | Üst | 750,08 | 23,16 | 0 | 0,4240 | 0,5123* | 0,4134 | 0,4134 | 0,828 | 1,026 | 1,026 |
| H3 G11/E15 (C2 350x300) | Alt | 145,61 | 46,54 | 3,84 | 0,5627 | 0,6024 | 0,6023 | 0,5473 | 0,934 | 0,934 | 1,028 |
| H3 | Üst | 134,58 | 41,28 | 3,54 | 0,4906 | 0,5272 | 0,5272 | 0,4767 | 0,931 | 0,931 | 1,029 |
*H2 (ColCap hücreleri vekil DEĞİL, e_min sarmalı; karşılaştırmada EL-TANIM esas): bir eksende M < P·e_min, ColCap e_min sarması ikinci varyantı ekler → vekil olarak EL-TANIM kullanılır.
Gözlem (Critic: KOŞULLU ONAY, 06_Review_Audit/Review_v3_pmm_h1h3_critic.md; betimsel, tek tasarım, makaleye girmez):
- H1'de ColCap, ETABS'in kendi PMM kuvvetlerinde V3'teki muafiyetsiz program değerini (0,5343; H3: 0,6024) yeniden üretir; bu değerin farkı talep (kuvvet) kaynaklı değildir. Kapasite ile D/C tanımı payı ayrıştırılmadı (hipotez: doğrusal toplam tanımı).
- Ön kayıt sınıfı: H1 ETABS/YÜZEY 1,0035 = "ETABS≈YÜZEY, program farklı"; H2/H3 (≈1,03) = "ayrıştırılamadı". "Örtüşme" denmez.
- t2diag günlüğündeki program D/C (0,5181 / 0,5747) δns muafiyetli (DeltaNsNonSway, GravityDesign.vb:593-597; d3=d2=1), V3 değeri (0,5343 / 0,6024) muafiyetsiz; fark = δns muafiyeti (H1 %3,1; H3 %4,8). Model eşdeğerliği yalnız 3 elemanda ratio ve program D/C çakışmasıyla gösterildi.
- 'SetDiaphragm D1 ret=1' ratio'ları etkilememiş görünüyor (dolaylı kanıt; neden açık).
- Betik: 03_Code_Execution/tools/v3_pmm_h1h3_decomp.py (SHA-256 5443c1683f75015b3e8008dc2da33fa276894bf0d489a483debc46b82c01ee49).
