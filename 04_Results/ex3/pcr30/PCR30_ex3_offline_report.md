# PCR-30 çevrimdışı tolerans analizi, Ö3 fizibilite havuzu — 2026-11-23

Etiket: PROGRAM (çevrimdışı, FEM; ETABS YOK; kampanya/pilot YOK; kod/DLL değişmedi). Girdi: dış hakem sırası 2 (çevrimdışı eksik ölçümler), `Review_Round_PCR30_*`. **Hiçbir sayı makale bulgusu değildir** (EX3_SPEC §18 WP-7 madde 5; havuz kampanya değil, tek tohumlu rastgele örnek). "Tolerans maliyeti %X artırdı" iddiası yalnız bu kayıtlı havuz için ve yalnız "kayıtlı havuzda en ucuz kalan nokta" olarak söylenebilir.

## 1. Yöntem
- Havuz: WP-7 fizibilite çıktıları (`04_Results/ex3/feasibility/`): `feas_random_{PLAIN_main,FIBRE_main,PLAIN_fullbox}.csv` (2 000 nokta/kol, tohum 20261122; uygun: 608 / 592 / 592) ve `feas_fixed_points.csv` (192 nokta: tavan, taban, orta, N&C Tablo 4, tavan komşuları, lifli tavan × 144; uygun 186). Aynı x vektörleri, aynı seçenekler (lif fiyatı 90 TL/kg, fR 1,0, kesme biçimi delta, g9 kısıt değil, kiriş eksenel, sehim açık).
- Araç: `program_work/Ex3PcrTol/` (yeni; donmuş `Ex3Model.dll` **0379101b…a8bd6** dosya referansı = fizibilite çalışmasının ikilisi; Ex2Model `ex2_campaign4_bin`, RcCore/FemCore/FemRcModel `phase3_bin`). Tolerans yalnız SIKILAŞTIRIR: kayıtlı uygunsuz noktalar uygunsuz kalır; yalnız T = 0 noktalar yeniden değerlendirildi (`cost_eval` kayıtlı maliyetle 3 havuzda ve sabit noktalarda 0 farkla aynı; T_eval = 0).
- Senaryolar (`Ex3Result` son-işlemi; program değişmez): **AVS** (kiriş Av/s gereksinimi × (1+t); DEM = yalnız dayanım kısmı, Av,min tabanı korunur; ALL = Av,min dahil üst sınır; S = min(av/req, Smax); S < 50 mm ihlal; etriye kütlesi Ex3Evaluator formülüyle yeniden), **CD2** (kolon biaksiyel P-M D/C × 1,07 ≤ 1), **B1B** (alt yüz As × (1+t); yalnız lifsiz kollar; εt ≥ 0,004 ve As/AsCap ≤ 1 değişmemiş d ve yerleşimle yeniden bakıldı = YAKLAŞIK, yeniden yerleşim/d yineleme yok; maliyet: alt boyuna donatı kütlesi). Çıktı: `tol_summary.csv`, ham: `tol_*.csv`.

## 2. Sonuçlar
Taban en ucuz uygun: PLAIN_main 475 209,66 TL; FIBRE_main 486 146,70; PLAIN_fullbox 475 209,66.
| Senaryo | PLAIN_main kalan / en ucuz (Δ%) | FIBRE_main kalan / en ucuz (Δ%) | PLAIN_fullbox kalan / en ucuz (Δ%) | Tavan T = 0 / orta nokta |
|---|---|---|---|---|
| Av/s 0,075 (DEM ve ALL), 0,10 | 608/608; aynı (0,000) | 592/592; aynı (0,000) | 592/592; aynı (0,000) | korundu / korundu |
| **CD2 0,07** | 597/608; aynı (0,000) | 589/592; aynı (0,000) | 581/592; aynı (0,000) | korundu / korundu |
| CD2 0,07 + Av/s 0,075 | 597; aynı (0,000) | 589; aynı (0,000) | 581; aynı (0,000) | korundu / korundu |
| B1B 0,10 (duyarlılık) | 608; 479 148,45 (+0,83) | yok (lif kolu uygulanmadı) | 592; 479 148,45 (+0,83) | korundu / korundu |
| B1B 0,30 | 608; 487 026,03 (+2,49) | — | 592; 487 026,03 (+2,49) | korundu / korundu |
| B1B 0,34 (B1b maks. 1,3352 düzeyi) | 608; 488 601,55 (+2,82) | — | 592; 488 601,55 (+2,82) | korundu / korundu |
- **Av/s 0,075:** havuzdaki TÜM uygun noktalarda etriye aralığı Smax tarafından belirleniyor (en küçük S: 120 mm rastgele, 170 mm sabit noktalar; 50 mm tabanından çok uzak) ⇒ etriye Av/s gereksinimi bağlayıcı değil; tolerans maliyet ve uygunlukta **sıfır etkili** (hiçbir noktada ΔC > 0, hiçbir ihlal). Ö3 min tasarımında ETABS/program Av/s 0,943–4,730 farkı Av,min KURAL farkıdır (V2b) ve çarpanla kapanmaz; bu havuzda ölçülmemiştir (min tasarımı havuz noktası değildir).
- **CD2 0,07:** rastgele uygun noktaların yalnız 11 / 3 / 11'i elenir (elenenler D/C 0,935–0,995 bandında; elenen en ucuz nokta 508 035,71 / 567 690,59 / 508 035,71 TL); **kayıtlı en ucuz uygun nokta değişmez** (uygun noktalarda en büyük kolon D/C 0,995 / 0,965 / 0,985; en ucuz uygun noktanın en büyük kolon D/C'si 0,774 / 0,775 / 0,774, yani 1/1,07 = 0,935 eşiğinin altında; en küçük etriye aralığı en ucuz noktada 170 mm). Tavan (en büyük kolon D/C 0,327), orta (0,538 / 0,543) ve tavanın 36 komşusu ile 144 lifli tavan kombinasyonu CD2 0,07 ve Av/s altında uygun kalır. Lif > 0 uygun nokta varlığı korunur (CD2 sonrası lif > 0 olan 584 nokta; en ucuz lif > 0 509 706,80 TL = taban).
- **B1B (SKALER TOLERANS ÖNERİLMİYOR; duyarlılık):** ETABS B1b oranı 1,00–3,64 (tutarsız) olduğundan tolerans önerisi yoktur. Duyarlılık: alt yüz As %30–34 artırılsa hiçbir kayıtlı nokta (yaklaşık sığma/εt testinde) uygunsuz olmaz, en ucuz uygun nokta +%2,5–2,8 pahalanır (≈ 487–489 bin TL). Yaklaşık test: ρmax/yerleşim/d yinelemesi ve sehim (g5) yeniden çalıştırılmadı; kesin sonuç için aday programda tolerans uygulanması gerekir (bu görevde kod yok). Min tasarımı gibi B1b = 3,64 uç durumunda ölçek kapanmaz.
- **g8 notu:** kiriş eğilme D/C'si As boyutlandırmasıyla 1'e eşitlenir (maxG = 0), bu yüzden B1b/B1 farkı g8 üzerine tolerans koymakla değil, "gerekli As" tanımıyla ilgilidir; g8 üzerinde skaler tolerans tüm noktaları uygunsuz yapar (bilgi; denenmedi).

## 3. Sorulara kısa cevap
- Tolerans uygulayınca kutuda uygun çözüm hâlâ var mı? **EVET** (CD2 0,07: 597 / 589 / 581 nokta; Av/s 0,075: etkisiz; B1B duyarlılığı: hepsi kalır).
- Tavan T = 0 korunuyor mu? **EVET** (tüm kollarda, tüm senaryolarda; kutu korunur kuralı geçerli).
- Kayıtlı havuzda en ucuz uygun nokta CD2 0,07 ve Av/s 0,075 ile **değişmez (+%0,000)**; B1B duyarlılığı +%0,8 – +%2,8.
- Sınırlar: havuz 2 000 noktalık tek tohumlu örnek (12/16 boyutlu uzayın küçük örneği), optimum aramaz; tol ZAYIF kanıtlıdır (CD2: mid ve mid_sdcD aynı geometri); 4 sabit tasarımdan türetilen toleranslar hold-out değildir.

## Dosyalar
`tol_fixed_points.csv`, `tol_random_PLAIN_main.csv`, `tol_random_FIBRE_main.csv`, `tol_random_PLAIN_fullbox.csv`, `tol_summary.csv`, `SHA256SUMS.txt`. Araçlar: `tools/pcr30_ex3_summary.py`, `program_work/Ex3PcrTol/{Program.vb,Ex3PcrTol.vbproj}` (derleme `dotnet build -c Release -o bin`; çalıştırma `bin/Ex3PcrTol.exe --csv 04_Results/ex3/feasibility/feas_<…>.csv --out 04_Results/ex3/pcr30/tol_<…>.csv --dop 8`).
