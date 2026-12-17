# S2 TAM METİN İNCELEMESİ — GRUP 2 (C-5 … C-8)

Kural 11 (anti-hallucination) uygulandı. Alıntılar PDF'den birebir (≤25 kelime); sayfa no = basılı sayfa numarası (Yoo 2015: 84–92; Yoo 2018: 237–254; Sadiku ve Yun: dergi sayfa "x of N"). Hüküm/öneri yok; olgu ve alıntı. Metin `pdftotext -layout` ile çıkarıldı; bozuk okunan tablo/şekil sayfaları (Yoo 2018 s.238–239, Yun 2023 s.3, 5, 6) görüntü olarak da kontrol edildi. PDF'ler değiştirilmedi. S2 ölçütü: (1) çelik donatılı kiriş eğilme deneyi + (3) EN 14651 artık dayanımlar (fR1/fR3 veya fR1–fR4) + (4) ölçülmüş fc, hepsi aynı karışım/kirişte.

## 0. Künye ve bütünlük (sha256sum, stat)

| Kod | Dosya | Künye (PDF ilk sayfasından) | DOI | SHA-256 | Bayt |
|---|---|---|---|---|---|
| C-5 | `C-5_Sadiku2026_Buildings.pdf` | Sadiku, H.; Salihu, F.; Sadiku, D. (2026). Experimental Investigation and Numerical Modeling of Deformations in Reinforced Concrete Beams Reinforced with Hybrid Polypropylene and Steel Fibers. *Buildings*, 16(3), 605 (25 s.; yayın 2 Şubat 2026) | 10.3390/buildings16030605 | `017f74f5ed5ea20c5dc4607ac8710470f737a5d210762ed9ec7ed4064a371d5a` | 4917696 |
| C-6 | `1-s2.0-S0958946515300287-main.pdf` | Yoo, D.-Y.; Yoon, Y.-S.; Banthia, N. (2015). Flexural response of steel-fiber-reinforced concrete beams: Effects of strength, fiber content, and strain-rate. *Cement and Concrete Composites*, 64, 84–92 | 10.1016/j.cemconcomp.2015.10.001 | `75b44cd7e3c5a9d4263a8398680d08cca0a351ad48c8f67e5c9be9099a7e0ed5` | 2359762 |
| C-7 | `1-s2.0-S0950061818320336-main.pdf` | Yoo, D.-Y.; Moon, D.-Y. (2018). Effect of steel fibers on the flexural behavior of RC beams with very low reinforcement ratios. *Construction and Building Materials*, 188, 237–254 | 10.1016/j.conbuildmat.2018.08.099 | `6cbcf4e3d94e3af57e88045a95ae0d14243a917086ab429013104f2f4ba66b73` | 5697143 |
| C-8 | `C-8_Yun2023_Materials.pdf` | Yun, H.-D.; Choi, K.-B.; Choi, W.-C. (2023). Comparative Evaluation of Flexural Toughness of Steel Fiber-Reinforced Concrete Beams. *Materials*, 16(10), 3789 (14 s.; yayın 17 Mayıs 2023) | 10.3390/ma16103789 | `8cd2b4541fdfe5378dfd73aecc7ff9f6a3aa7763e23d1b5afc9e9a683154d92b` | 6333545 |

Künye durumu: dört makale için yazar, yıl, dergi, cilt, sayfa ve DOI birinci sayfada okundu — DOĞRULANDI. (Sadiku: cilt/sayı "Buildings 2026, 16, 605"; sayı numarası 3, DOI sonekinden `16030605` çıkarımı — sayfa üstbilgisinde yalnız "16, 605" yazıyor; sayı no KISMEN.) Yun: sayı no 10, DOI sonekinden (`ma16103789`); üstbilgi "16, 3789".

---

## C-5 — Sadiku, Salihu & Sadiku (2026), Buildings

| # | Madde | Bulgu (sayfa + alıntı) |
|---|---|---|
| 1 | Çelik donatılı mı? | EVET, donatılı kiriş. s.7: "the longitudinal reinforcement consisted of B500B steel, while the stirrups were made of S 240/360 steel." s.7: "2×10 mm bars in the tension zone and 2×8 mm bars in the compression zone". Donatı oranı (ρ) sayısal verilmemiş: BULUNAMADI. Ölçülmüş fy: BULUNAMADI (yalnız sınıf adı B500B). Modelde E=200 000 N/mm² (s.12). |
| 2 | Lif türü/doz/boyut/üretici | s.6: "B3 series utilized a hybrid fiber system, comprising steel fibers at 0.19% (15.0 kg/m3), macro polypropylene fibers (Durus) at 0.19% (1.73 kg/m3), and micro polypropylene fibers at 0.1% (0.91 kg/m3)." B1: yalnız makro PP 3,64 kg/m³; B2: makro PP + mikro PP. Yani yalnız B3'te çelik lif var, PP ile hibrit; lifsiz (lif içermeyen) seri YOK. Çelik lif boyu/çapı: BULUNAMADI (Şekil 1 fotoğraf). Üretici: yalnız PP makro lif için "Durus" geçiyor; çelik lif üreticisi BULUNAMADI. Not: Tablo 2 (s.7) makro PP için 3,46 yazıyor, metin 3,64 — metin içi tutarsızlık. |
| 3 | EN 14651 / RILEM artık dayanımlar | EN 14651 DEĞİL. s.10–11: "Flexural testing was conducted in accordance with the recommendations of RILEM TC-162-TDF [9]"; çentikli prizma 150×150 mm, boy 600 mm, açıklık 500 mm (s.11). Yük–sehim eğrileri Şekil 10'da; **fR1…fR4 veya fR,L sayısal tablosu YOK** (metinde "fR" araması boş) — BULUNAMADI. Numune sayısı belirtilmemiş (kiriş: "two beams per series", s.11). |
| 4 | Basınç dayanımı | KÜP (150 mm), ölçülmüş. s.10: "The compressive strength of the concrete was determined on 150 × 150 × 150 mm cubic specimens". Tablo 4 (s.13): seri ortalamaları 39,14 / 35,56 / 50,07 MPa (B1/B2/B3; seri başı 3 küp: B1 41,30-38,20-37,90; B2 36,90-34,20-35,60; B3 48,00-49,10-53,10). Silindir fc: BULUNAMADI (silindir 150×300 yalnız ayrılma çekmesi ve elastisite modülü için, s.10). Aynı döküm olup olmadığı: BULUNAMADI. |
| 5 | Kiriş boyutları, açıklık, yükleme, göçme | s.7: "The test beams had cross-sectional dimensions of 15 × 28 cm." (b=150, h=280 mm). d: kesit donatısı konumu Şekil 8'de (ölçü "31 mm" çekme donatısı eksenine mesafe, s.11; s.15 "3.1 cm from the center of the reinforcement") → d ≈ 249 mm (çıkarım, metinde d açıkça yazılı değil: KISMEN). Açıklık: BULUNAMADI (sayısal; Şekil 3). Yükleme s.8: "simply supported beams subjected to two symmetrical point loads, creating a region of pure bending" (4 nokta). Göçme modu: s.22: "Beams reinforced with hybrid fibers (B3) exhibited a more ductile failure mode characterized by distributed cracking and delayed stiffness degradation" (eğilme; ayrıntılı mod tanımı yok). |
| 6 | Ölçülen Mu/Pmax, lifsiz referans | Mu veya Pmax sayısal olarak raporlanmamış. Tablo 3 (s.9) yükleme protokolü (F5–F27, 2×5 … kademeler); M=22,0 kN·m seviyeleri şekil etiketlerinde (s.16). Kırılma yükü değerleri: BULUNAMADI. Lifsiz referans kiriş: YOK (B1 makro PP referans, lifsiz değil). |
| 7 | Model karşılaştırması | MC2010/RILEM σ–ε ile analitik moment hesabı YOK. s.12: "built-in fib fiber-reinforced concrete tensile model in DIANA. A CMOD-based multilinear stress–crack opening relationship" (DIANA FE; yük–sehim ve birim şekil değiştirme karşılaştırması; Mu karşılaştırması yok). |
| 8 | Örnek 3 aralığıyla çakışma | ÇAKIŞMAZ: b=150 mm (<250), h=280 mm (<300). |
| 9 | S2 uygunluğu | **HAYIR.** (1) sağlanıyor (donatılı kiriş) ama fy ölçülmemiş; (3) sağlanmıyor: RILEM TC-162 prizma eğrileri yalnız şekilde, fR sayısal değeri yok, EN 14651 yok; (4) küp fc, silindir yok; ek olarak lif hibrit (15 kg/m³ çelik + PP) ve Mu raporlanmamış. Eksik girdiler: fR1/fR3 tablosu, silindir fc, Mu/Pmax, lifsiz referans. |

---

## C-6 — Yoo, Yoon & Banthia (2015), Cement and Concrete Composites

| # | Madde | Bulgu (sayfa + alıntı) |
|---|---|---|
| 1 | Çelik donatılı mı? | **HAYIR — donatısız.** Kirişler yalnız çelik lifli (SFRC) beton prizmalardır; boyuna/enine donatı yok. s.85: "Three prismatic specimens (100 × 100 × 400 mm) each of variables concerned were fabricated and tested in four-point flexure according to ASTM C 1609". Donatı oranı / fy: BULUNAMADI (donatı yok). |
| 2 | Lif | s.85: "hooked-end bundled and low carbon steel fibers with a diameter of 0.5 mm and a length of 30 mm"; vf = 0, 0,5, 1, 2 % (NC ve HSC), UHSC için 0 ve 2 %. Tablo 2 (s.86): çekme dayanımı 1195,5 MPa, narinlik 60. kg/m³ cinsinden doz: BULUNAMADI (hacim yüzdesi verilmiş; vf·7850 ile hesap çıkarımı yapılmadı). Üretici adı: BULUNAMADI. |
| 3 | EN 14651 / RILEM artık dayanımlar | EN 14651 YOK, fR YOK. Standart: ASTM C 1609 (4 nokta, çentiksiz, açıklık 300 mm). Raporlanan: maks. yük, eğilme dayanımı, tepe sehim, tokluk L/150 ve L/75 (Tablo 4, s.89). "Three prismatic specimens … each". fR1–fR4: BULUNAMADI. |
| 4 | Basınç dayanımı | SİLİNDİR, ölçülmüş. s.85: "Compression tests were performed as per ASTM C 39 [12] using at least three cylinders (Ø100 × 200 mm)" (metinde "4100 × 200" okunuyor; Ø100×200 şeklinde yorumlandı — OCR bozukluğu, KISMEN). Tablo 3 (s.87): NC 49,21; NC-0,5 % 39,14; NC-1,0 % 40,77; NC-2,0 % 40,61; HSC 90,14 …; UHSC 179,88 … 190,94 MPa (SS'li). Aynı karışımdan; aynı döküm: belirtilmemiş. |
| 5 | Kesit, açıklık, yükleme, göçme | 100×100×400 mm prizma; 4 nokta eğilme, açıklık 300 mm (s.85); etkileme (darbe) deneyi ayrıca. Kiriş b/h/d (donatılı yapısal kiriş): YOK. Göçme modu: eğilme çatlağı; sınıflandırma "deflection-softening / -hardening" (Tablo 4). |
| 6 | Ölçülen kapasite, lifsiz referans | EVET (prizma, kN): Tablo 4 (s.89) maks. yük NC 15,97 (1,49) kN … HSC-2,0 % 31,96 (0,82) kN; lifsiz NC/HSC/UHSC referansları mevcut (UHSC 50,13 kN vs UHSC-2,0 % 56,37 kN). Bunlar donatısız prizma yükleridir, Mu değil. |
| 7 | Model karşılaştırması | MC2010 / RILEM σ–ε ile hesap: BULUNAMADI. |
| 8 | Örnek 3 aralığıyla çakışma | ÇAKIŞMAZ (kiriş 100×100 mm donatısız prizma; yapısal kiriş yok). |
| 9 | S2 uygunluğu | **HAYIR.** (1) donatısız; (3) ASTM C 1609, fR yok, EN 14651 yok; (4) silindir fc ölçülmüş ama kiriş donatısız ve vf %; ayrıca darbe/hız çalışması. Eksik girdiler: çelik donatı, EN 14651 fR1–fR4, yapısal kiriş boyutları. |

---

## C-7 — Yoo & Moon (2018), Construction and Building Materials

| # | Madde | Bulgu (sayfa + alıntı) |
|---|---|---|
| 1 | Çelik donatılı mı? | **EVET.** s.239: "four different reinforcement ratios (ρ = As/bd) of 0.178%, 0.267%, 0.317%, and 0.406% were adopted using longitudinal steel rebar with nominal diameters of 9.53 and 12.7 mm, respectively, for D10 and D13." fy: s.239 "The grade 60 deformed steel rebar with a yield strength of about 500 MPa"; s.247: "The yield and ultimate tensile strengths of used steel rebar were found to be approximately 500 and 620 MPa" (çekme deneyiyle ölçülmüş/raporlanmış; "approximately"). Etriye D10@150 (s.239, Şekil 1; metin "nominal diameter of 9.53 mm"). Donatı oranları minimum oranın %44, %66, %78, %100'ü (ρmin = 0,406 %, ACI 318-14); kiriş ρ ≪ pratik oran. |
| 2 | Lif | s.238: "hooked-end steel fibers … The diameter and length of the fibers were 0.55 and 35 mm, respectively, leading to an aspect ratio of 65, … ultimate tensile strength was approximately 1100 MPa." Doz: Tablo 1 (s.238): 0, 20, 40, 60, 80 kg/m³ ("equal to 0, 0.25, 0.5, 0.75, and 1.0% in volume fractions"). Üretici adı: BULUNAMADI. |
| 3 | EN 14651 artık dayanımlar | EVET (kısmen). s.239: "The flexural tests were conducted according to the EN 14651 standard [14], and the clear span length and notch depth were 500 and 25 mm" (prizma 150×150×550 mm); "At least nine prismatic beams … for each concrete mixture" (s.239, s.240). Tablo 3 (s.240) — fR,1 (CMOD 0,5 mm) ve fR,4 (CMOD 3,5 mm) [MPa]: vf 0,25 %: 3,84 / 1,51; 0,50 %: 5,04 / 2,43; 0,75 %: 7,87 / 4,35; 1,00 %: 8,11 / 5,80; ayrıca fLOP (4,97 lifsiz; 6,50; 6,58; 6,40; 6,08), fMOR, feq,2, feq,3. **fR,2 ve fR,3 tabloda YOK** (yalnız ortalama σ–CMOD eğrisi Şekil 2'de). Alıntı: "The residual strengths (fR,1 and fR,4) at CMODs of 0.5 and 3.5 mm [14] were also calculated and compared as given in Table 3." Lifsiz karışım için fR: "–" (Tablo 3). Prizma sayısı ≥ 9/karışım (aynı karışımın kirişle aynı dökümden olduğu: BULUNAMADI). |
| 4 | Basınç dayanımı | SİLİNDİR, ölçülmüş. s.239: "cylindrical specimens with a diameter of 100 mm and a height of 200 mm … Three cylindrical specimens were used to obtain an average compressive strength for each concrete mixture." Tablo 1 (s.238), ASTM C39, 28 gün: 0/20/40/60/80 kg/m³ → 43,4 / 46,2 / 48,9 / 36,6 / 40,9 MPa (s.240: "The measured compressive strength of ordinary concrete was 43.4 MPa"). Hesaplanmış değil; ölçülmüş. Aynı karışımlar (aynı döküm: açık değil → KISMEN). |
| 5 | Kiriş boyutları, açıklık, yükleme, göçme | b×h = 320×300 mm (s.239: "The cross-sectional area of the RC beams was 320 × 300 mm2 and a total length of 3000 mm was adopted with a clear span length of 2600 mm."). d: Şekil 1b'den alt kenardan çekme donatısı eksenine 50 mm ile 250 mm yükseklik okunuyor → d ≈ 250 mm (şekil okuması; metinde sayısal d yazılı değil: KISMEN). Yükleme: "A four-point loading test was adopted … The distance between loading points in the pure bending zone was 600 mm." (s.240). Göçme: s.241: "All tested RC beams finally failed in a flexural failure mode with a widening of flexural cracks"; donatı kopması ve çatlak lokalizasyonu (s.244–245). Kiriş sayısı: "Two specimens were used for each concrete mixture" (s.240). |
| 6 | Ölçülen kapasite, lifsiz referans | EVET (göreli). Lifsiz kiriş (vf = 0) aynı ρ ile mevcut. Tablo 4 (s.246): son yük oranı (1,00ρmin lifsize göre) — 1,00ρmin: 1,00 / 1,08 / 1,01 / 1,02 / 1,07 (vf 0 … 1,0 %); 0,44ρmin: 0,46 … 0,63. Mutlak Pu/Mu değerleri tabloda yok; Şekil 3, 7, 14, 16'da (görsel). Metinden: ortalama çatlama yükü "The average value of Pcr was found to be 32.5 kN" (s.241). |
| 7 | Model karşılaştırması | EVET, RILEM TC 162-TDF σ–ε ile kesit analizi (60 katman); fib MC2010 YOK. s.246: "In accordance with the RILEM TC 162-TDF recommendation [27] … a parabolic compressive stress–strain model"; s.247–249: "the analytical results generally overestimated the flexural capacities of R-SFRC beams, and higher inaccuracy was obtained with higher volume fractions of steel fibers" (s.251); özet: "analytical results considering material models … RILEM recommendation, generally overestimated the flexural capacities of reinforced SFRC beams, and the inaccuracy increased with increasing fiber contents" (s.237). Tahmin/deney sayısal oranı: BULUNAMADI (şekil içinde). |
| 8 | Örnek 3 aralığıyla çakışma | KISMEN/SINIRDA: b=320 mm ∈ [250, 500] içinde; h=300 mm = alt sınır (h aralığı 300–800). Kiriş bölgesinin alt ucunda, ρ çok düşük (0,178–0,406 %). |
| 9 | S2 uygunluğu | **KISMEN.** (1) EVET: donatılı kiriş, fy≈500 MPa (kiriş çubuğundan); (3) EVET kısmen: EN 14651'e göre fR1 ve fR4 (≥ 9 prizma) aynı karışımdan, fR2/fR3 tabloda yok (fR3 yalnız Şekil 2 eğrisinden okunabilir); (4) EVET: silindir (Ø100×200) fc ölçülmüş, 5 karışım için tabloda. Eksik/sınırlayıcı: mutlak Mu/Pu tablo olarak yok (şekil), fR3 yok, ρ aşırı düşük (≤ ρmin) — pratik Örnek 3 oranlarını temsil etmez. |

---

## C-8 — Yun, Choi & Choi (2023), Materials

| # | Madde | Bulgu (sayfa + alıntı) |
|---|---|---|
| 1 | Çelik donatılı mı? | **HAYIR — donatısız numuneler.** Özette ve tüm metinde "beam" olarak anılan 100×100×400 mm prizmalar, çelik donatısız. s.3: "The geometry of a 3PBT specimen is 100 mm × 100 mm × 400 mm with a single notch cut at the midpoint"; "The 4PBT specimen has cross-section dimensions of 100 mm × 100 mm with a span length of 400 mm." Donatı oranı / fy: BULUNAMADI (donatı yok). |
| 2 | Lif | s.3, Tablo 1–2: kancalı uç çelik lif, 35 mm, Ø0,55 mm, L/d=64; çekme dayanımı 1200 MPa (NF) ve 1600 MPa (HF) [özet: 1200 / 1500 MPa; Tablo 2: 1600 — metin içi tutarsız]; doz 58,9 kg/m³ (s.2: "steel fiber dosage of 58.9 kg/m3"). Üretici adı: BULUNAMADI. |
| 3 | EN 14651 artık dayanımlar | EVET (3 nokta, çentikli, EN 14651). Tablo 4 (s.6), fL, fp, fR1, fR3 (MPa): 70-NF (3 numune): fL 7,43±0,18; fp 8,68±0,49; fR1 8,42±0,46; fR3 4,12±0,39; 70-HF (3 numune): fL 7,19±0,26; fp 9,46±0,85; fR1 8,25±0,49; fR3 8,96±1,02. fR2, fR4: BULUNAMADI (tabloda yok; metin s.9'da fR1–fR4 CTOD eşdeğeri anılıyor). Prizma sayısı: 3/karışım. Ayrıca ASTM C1609 4PBT (4 NF, 3 HF) Tablo 5. |
| 4 | Basınç dayanımı | SİLİNDİR, ölçülmüş. s.3: "compressive strength of the SFRC was determined in accordance with ASTM C39 [20]"; Tablo 3 (s.5): 70-NF ortalama 67,2 MPa (67,4; 67,1), 70-HF ortalama 64,5 MPa (65,4; 62,9; 65,3); E_c 33,6 / 31,3 GPa. Silindir boyutu: BULUNAMADI (metinde yazılı değil; "cylindrical"). Aynı karışım; aynı döküm: BULUNAMADI. |
| 5 | Kesit, açıklık, yükleme, göçme | 3PBT: 100×100×400 mm (çentikli); 4PBT: 100×100 mm, açıklık 400 mm (s.3); yapısal kiriş boyutları (b, h, d): YOK. Göçme: s.7: "unintended cracking was observed in this study for both 3PBTs and 4PBTs." |
| 6 | Ölçülen Mu/Pmax, lifsiz | Mu/Pmax YOK. Eğilme gerilmeleri (MPa) raporlanmış (Tablo 4–5). Lifsiz referans: YOK (yalnız iki lif türü, NF vs HF). |
| 7 | Model karşılaştırması | MC2010 ile yalnız kural karşılaştırması: s.9: "In this study, the residual strength ratios at CMODs of 0.05 mm and 0.5 mm are 1.19 and 1.18, respectively, which exceed the 0.4 limit values in fib Model Code 2010." fR3/fR1 (0,49 ve 1,09): "SFRC with normal-strength fiber does not satisfy the standard". Kesit analizi / σ–ε ile Mu hesabı: BULUNAMADI. |
| 8 | Örnek 3 aralığıyla çakışma | ÇAKIŞMAZ (100×100 mm prizma, yapısal kiriş yok). |
| 9 | S2 uygunluğu | **HAYIR.** (3) ve (4) sağlanıyor (EN 14651 fR1/fR3 ve silindir fc, aynı karışımdan, 3'er numune); ancak (1) sağlanmıyor: donatılı kiriş yok, Mu/Pmax yok, lifsiz referans yok. Eksik girdi: çelik donatılı kiriş eğilme deneyi. |

---

## Özet tablosu (madde 9)

| Makale | Donatılı kiriş (1) | EN 14651 fR (3) | Ölçülmüş fc (4) | S2 |
|---|---|---|---|---|
| C-5 Sadiku 2026 | Evet (150×280, B500B) | Hayır (RILEM TC-162 şekil, fR sayı yok) | Küp (ölçülmüş) | HAYIR |
| C-6 Yoo 2015 | Hayır (donatısız prizma) | Hayır (ASTM C1609) | Silindir (ölçülmüş) | HAYIR |
| C-7 Yoo 2018 | Evet (320×300, fy≈500 MPa) | Evet: fR1, fR4 (fR2/fR3 tabloda yok) | Silindir (ölçülmüş) | KISMEN |
| C-8 Yun 2023 | Hayır (donatısız prizma) | Evet: fR1, fR3 (3 numune) | Silindir (ölçülmüş) | HAYIR |

Okunamayan/belirsiz noktalar: Yoo 2018 mutlak Pu/Mu değerleri yalnız şekillerde (Şekil 3, 7, 14, 16) — OKUNAMADI (sayısal tablo yok); Yoo 2018 d=250 mm Şekil 1b okumasıdır; Yun 2023 silindir boyutu metinde yok.
