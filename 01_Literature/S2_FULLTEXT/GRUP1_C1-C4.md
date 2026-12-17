# S2 tam metin incelemesi, Grup 1 (C-1 ... C-4)

Yöntem: `pdftotext -layout` (tablolar için gerektiğinde `-raw`). Sayfa numaraları dergi basılı sayfa numarasıdır (C-2 için makale içi sayfa 1..18; C-1, C-3 için dergi sayfası; C-4 için makale içi sayfa). Alıntılar PDF'ten birebirdir (≤25 kelime); çıkarma kaynaklı bozulmalar (ör. Yunan harfleri düşmesi) köşeli parantezle belirtilmiştir. Hüküm yoktur; olgu ve alıntı verilmiştir. Durum etiketleri: DOĞRULANDI / KISMEN / BULUNAMADI / OKUNAMADI.

S2 ölçütleri: (1) çelik donatılı kiriş, (3) EN 14651 benzeri çentikli prizma fR (CMOD) değerleri, (4) silindir fc; üçü aynı karışımda/kirişte.

## 0. Künye ve dosya bütünlüğü

| Kod | Dosya | SHA-256 | Bayt | Sayfa (PDF) |
|---|---|---|---|---|
| C-1 | `scs6101007.pdf` | 7c2af0b3296639e38f9256b055e61e6c1ae0c57153e7905d791c43de69083f0e | 3 383 687 | 28 |
| C-2 | `1-s2.0-S2214509525008903-main.pdf` | 0b2f5fdd03fe8efe2708a808cc65f72772522edb1d8bda2cbea213029ce39d69 | 11 589 244 | OKUNMADI (pdfinfo yalnız C-1 için çalıştırıldı) |
| C-3 | `1-s2.0-S2352012421009176-main.pdf` | d344124c28d574cf1eca327ac94bdf26fdef63fc3550601f50fd7657bf331857 | 12 807 780 | OKUNMADI (aynı neden) |
| C-4 | `1-s2.0-S2352012424022227-main.pdf` | 91c044ee0631ec27b8f7e521d96b1edc69451603817c90ffab83c198f6320d8c | 7 884 723 | OKUNMADI (aynı neden) |

Künye (ilk sayfadan):
- C-1: Serkan Simsek, Serkan Tokgoz, Sedat Karaahmetli, Cengiz Dundar. "Effects of 3D, 4D and 5D steel fibers on the flexural behavior of high strength reinforced concrete beams". *Steel and Composite Structures*, Vol. 61, No. 1 (2026) 153-180. DOI basılı haliyle: `https://doi.org/10.12989/scs.2026.61.1.07` (p.153). Kabul tarihi "Accepted May 1, 2026".
- C-2: Amarjeet Kumar, Aleksandr Sokolov, Alinda Dey, Karolis Sakalauskas, Darius Bacinskas, Juozas Valivonis, Gintaris Kaklauskas. "Moment-curvature response of concrete beams reinforced with steel bars and dual hooked-end fibers: Tests versus predictions by Model Code 2020 and Rilem TC 162-TDF". *Case Studies in Construction Materials* 23 (2025) e05092. DOI `10.1016/j.cscm.2025.e05092`.
- C-3: A. Meskenas, R. Ramanauskas, A. Sokolov, D. Bacinskas, G. Kaklauskas. "Residual stress-strain relations inversely derived from experimental moment-curvature response of RC beams with fibres compared to the recommendations of design codes". *Structures* 34 (2021) 3363-3375. DOI `10.1016/j.istruc.2021.09.070`.
- C-4: Amanda T. Costa, Antonio D. de Figueiredo, Renata Monte, Luís A.G. Bitencourt Jr. "Steel fiber reinforced recycled aggregate concrete as structural material: From predicting post-cracking parameters to designing beams aided by FEM-based model". *Structures* 71 (2025) 108068. DOI `10.1016/j.istruc.2024.108068`.

Ara metin dosyaları (pdftotext çıktısı): `01_Literature/S2_FULLTEXT/_scs6101007.txt`, `_1-s2.0-S2214509525008903-main.txt`, `_1-s2.0-S2352012421009176-main.txt`, `_1-s2.0-S2352012424022227-main.txt`.

---

## C-1. Simsek vd. 2026 (Steel Compos. Struct. 61(1))

| # | Madde | Bulgu (sayfa + alıntı) | Durum |
|---|---|---|---|
| 1 | Çelik donatılı mı? | p.155: "The beams were prepared with 2Ø14 (308 mm2) steel bars placed at bottom and 2Ø10 steel bars applied at top". p.155: "The yield strength and the modulus of the elasticity of steel were 550 MPa and 200 GPa, respectively." Etriye Ø8/90 mm. ρ: p.175 "As/bd, were 1.17%, 1.76% and 2.35%" (2Ø14, 3Ø14, 4Ø14 için; deney kirişi 2Ø14 = %1,17). fy'nin ölçüldüğüne dair ifade yok (bildirilen değerler). | KISMEN (fy bildirilmiş; "ölçüldü" ifadesi BULUNAMADI) |
| 2 | Lif | p.155-156: "40 and 60 kg/m3 dosages of 3D, 4D and 5D"; Table 1: lf = 60 mm, df = 0.9 mm, çekme dayanımı 3D 1160 / 4D 1500 / 5D 2300 MPa. p.156: "Dramix 3D, 4D and 5D types of hooked-end steel fibers", "aspect ratio (lf/df) of the steel fibers was 65". Üretici raporlanmış (not). | DOĞRULANDI |
| 3 | EN 14651 / RILEM artık dayanımlar | Çentikli prizma deneyi BULUNAMADI. fR değerleri deneyden değil ampirik denklemlerle hesaplanıyor: p.166 "The residual flexural strengths of fft,R1 and fft,R3 ... depend on steel fiber concrete material properties. The expressions ... [2]" (Eq. 4-7; Venkateshwaran ve Tan 2018 bağıntıları, RILEM TC 162 σ-ε diyagramı). Metinde "EN 14651" geçmiyor (grep: 0 eşleşme). fR1..fR4 sayısal değer tablosu BULUNAMADI. | BULUNAMADI (ölçülmüş fR yok) |
| 4 | Basınç dayanımı | p.157-158: "three control concrete cylinder specimens (150 × 300 mm) were cast from each concrete batches to determine the concrete compressive strength (fc)". Table 3 (p.157): B-0 63.76; BSF-40-3D 61.09; BSF-40-4D 69.29; BSF-40-5D 68.92; BSF-60-3D 65.16; BSF-60-4D 69.30; BSF-60-5D 64.04 MPa (silindir, ölçülmüş, aynı partiden). | DOĞRULANDI |
| 5 | Kesit/açıklık/yükleme/göçme | p.155: "cross-section sizes ... 150 mm in width and 200 mm in height", "effective depth ... 175 mm", "shear span (a) ... 600 mm", "simply supported clear span was 1500 mm". Dört nokta eğilme (p.158). Göçme: p.164 "Ductile flexural failure was observed for all the tested beams." | DOĞRULANDI |
| 6 | Ölçülen kapasite, lifsiz referansla | Table 6 (p.170): Pu,test / Mu,test (kN, kN·m): B-0 100.94 / 30.28; BSF-40-3D 95.48 / 28.64; BSF-40-4D 114.58 / 34.37; BSF-40-5D 106.56 / 31.97; BSF-60-3D 116.28 / 34.88; BSF-60-4D 117.30 / 35.19; BSF-60-5D 116.45 / 34.94. Lifsiz kiriş B-0 var. Her koşulda tek kiriş (tekrar yok). | DOĞRULANDI |
| 7 | Model karşılaştırması | p.170: "Generally, the obtained theoretical results agree well with the experimental results"; Pu,theo/Pu,test: ortalama 1.038, SS 0.0741, COV 0.0714. Çekme σ-ε: RILEM TC 162 [34] (p.166); basınç: Hsu ve Hsu modeli. fib Model Code 2010 ile hesap BULUNAMADI (metinde yok). | KISMEN (RILEM evet, MC2010 yok) |
| 8 | Örnek 3 aralığı | b = 150, h = 200 mm; Örnek 3 (b 250-500, h 300-800) dışında. | ÇAKIŞMAZ |
| 9 | S2 uygunluğu | (1) evet (2Ø14, fy = 550 MPa bildirilmiş); (4) evet (silindir fc, aynı parti); (3) HAYIR: fR1/fR3 ölçülmemiş, yalnız ampirik bağıntıyla hesaplanmış. | **HAYIR** (eksik girdi: ölçülmüş EN 14651/RILEM fR1-fR4) |

---

## C-2. Kumar vd. 2025 (Case Stud. Constr. Mater. 23, e05092)

| # | Madde | Bulgu (sayfa + alıntı) | Durum |
|---|---|---|---|
| 1 | Çelik donatılı mı? | p.4: "Two steel bars were used, with diameters of 10 mm and 12 mm." p.4: "three bare bar samples of each diameter ... were subjected to testing". Table 1 (p.5): Ø10: fy 551, fu 642, Es 195 742 MPa; Ø12: fy 528, fu 750, Es 180 867 MPa. Table 7 (p.9): As 157 mm2 (ρ %0,88-0,92), 226 mm2 (ρ %1,25-1,27). p.8: "each beam was reinforced with steel bars ... no reinforcement present in the compressive zone"; kesme donatısı yok. fy ölçülmüş. | DOĞRULANDI |
| 2 | Lif | p.4: "DRAMIX 4D family", "aspect ratio (lf/df) of this fiber was 80, with a diameter of 0.75 mm"; Table 2 (p.5): uzunluk 60 mm; Table 3: "Steel fiber (Dramix 4D 80/60BGP) 47" kg/m3; Vfb = 0,6 % (Table 7). Üretici adı raporlanmış (Dramix; teşekkür bölümünde Bekaert). | DOĞRULANDI |
| 3 | fR (EN 14651 / RILEM / MC) | Standart: "Model Code 2020" ve "RILEM TC 162-TDF" (p.4, p.6); "EN 14651" adı metinde geçmiyor (grep: 0). Test: p.4 "six SFRC prismatic beam specimens ... (150 × 150) mm, a length of 630 mm, ... mid-span notch ... 25 ± 1 mm deep ... clear span of 500 mm", CMOD kontrollü. Table 5 (p.6), CMOD 0,5/1,5/2,5/3,5 mm, MPa (fR1 / fR2 / fR3 / fR4): P1 8.3 / 13.0 / 11.2 / 10.3; P2 7.8 / 10.5 / 11.5 / 8.8; P3 11.9 / 14.6 / 16.8 / 15.4; P4 8.9 / 11.9 / 12.9 / 12.0; P5 9.3 / 10.7 / 8.8 / 7.8; P6 9.5 / 13.1 / 11.4 / 11.7. Table 6 (p.7) sehim bazlı fR de verilmiş. 6 prizma, aynı karışım. "-layout" çıktısında tablo kolonları kaymıştı; değerler `-raw` çıktısından alındı. | DOĞRULANDI |
| 4 | Basınç dayanımı | p.4: "Concrete sample for strength measurement and all the R/SFRC beams were constructed on the same day"; "150 × 150 × 150 mm cubes, and 150 × 300 mm cylinders". Table 4 (p.6): silindir 28 g 61.4, 85 g 61.9, 136 g 66.3 MPa. Table 7 (p.9): fcyl = 61.8 MPa; metin p.8 "The cylindrical compressive strength of concrete was found as 61.83 MPa." Ölçülmüş, aynı döküm. Deney yaşı ile fc yaşı eşleşmesi metinden net değil ("beam specimens were placed for curing after 107 days of casting", p.4). | DOĞRULANDI (yaş eşleşmesi KISMEN) |
| 5 | Kesit/açıklık/yükleme/göçme | Table 7 (p.9): b ≈ 149-152, h = 148-153, d = 115-121 mm, L = 625-630 mm. p.8: "total length of 630 mm, which included a span of 580 mm and a pure bending zone measuring 300 mm, along with two shear zones of 140 mm each". Dört nokta eğilme (p.9: yükleme çelik kiriş 1200 mm). Göçme modu: BULUNAMADI (metinde tanımlanmıyor). | KISMEN |
| 6 | Ölçülen kapasite, lifsiz referansla | Mu/Pmax sayısal değerleri BULUNAMADI (yalnız moment-eğrilik eğrileri, Fig. 16, 18). Lifsiz referans kiriş BULUNAMADI (tüm 6 kiriş lifli). | BULUNAMADI |
| 7 | Model karşılaştırması | p.15-16: "Model Code 2020 demonstrated better performance with 75 % and 82 % accuracy" (özet, p.1) ve p.16 "Model Code 2020 predicts normalized curvatures (Predicted/Test) with an average accuracy of 75 % and 82 %"; RILEM "59 % and 68 %". Karşılaştırma moment-eğrilik (eğrilik) üzerinedir, taşıma gücü Mu üzerine değil. Tuzak: MC2020 (MC2010 değil). | KISMEN |
| 8 | Örnek 3 aralığı | b ≈ 150, h ≈ 150 mm; Örnek 3 aralığı dışında. | ÇAKIŞMAZ |
| 9 | S2 uygunluğu | (1) evet (fy ölçülmüş), (3) evet (6 prizma fR1-fR4, RILEM/MC; EN 14651 adı geçmiyor), (4) evet (silindir 61.8 MPa, aynı gün döküm). Ancak kesit 150×150 mm (Örnek 3 dışı), Mu/Pmax raporlanmamış, lifsiz referans yok. Ayrıca p.18: "Data will be made available on request." | **KISMEN** (ölçüt 1+3+4 sağlanıyor; eksik: Mu/Pmax sayısal değeri, lifsiz referans, uygun kesit boyutu) |

---

## C-3. Meskenas vd. 2021 (Structures 34, 3363-3375)

| # | Madde | Bulgu (sayfa + alıntı) | Durum |
|---|---|---|---|
| 1 | Çelik donatılı mı? | p.3367: "longitudinal tensile steel bars ... ρ = 1.0, 0.6 and 0.3% for series 1, 2 and 3 beams". p.3368: "Series 1 and 2 beams were reinforced with three bars of 18- and 14-mm diameters, whereas Series 3 beams had two 12 mm bars. All Series had an additional two 6 mm compression reinforcement"; "S500". Table 6 (p.3368): fy S1-PC1 632.3, S1-SFRC 558.7, S2 582.4/563.6, S3 800.0 MPa, Es verilmiş. p.3365: bar çekme deneyi ("Three samples of each variation of reinforcement bar diameter were tested", fy, Es). Etriye Ø6/100. | DOĞRULANDI |
| 2 | Lif | p.3365: Duoloc "1.0 mm diameter (df) and 55 mm length (lf)", lf/df = 55, fy 1020 MPa; Mechel Nemunas lf 50 mm, df 1.0 mm (Table 2: 50, 1, 50, 1100 MPa), kancalı uçlu. Table 1 (p.3365), kg/m3: Duoloc 39.3 / 78.5 / 117.8 (Vf 0,5/1,0/1,5 %); Mechel Nemunas 23.6 / 47.1 (Vf 0,3/0,6 %). Üretici/marka adı raporlanmış. Not: Table 2'deki lf/df ve lf satırı ekstraksiyonda karışık; Mechel için lf = 50 mm olarak okunmuştur (Fig. 1 metni "55 mm length" yazar, çelişki). | KISMEN (Mechel lf çelişkisi) |
| 3 | EN 14651 fR | p.3366: "In accordance with the EN14651 [14] recommendations, the post-cracking behaviour or SFRC was determined experimentally from scaled down standardized beam tests. In total, 26 SFRC beams of 150 × 150 × 600 mm"; "A 25 mm deep and 5 mm wide notch", span 500 mm, 3 nokta, CMOD kontrollü. Table 4 (p.3368), MPa (fR1 / fR2 / fR3 / fR4): SFRC1_0.5 2.85 / 2.82 / 2.71 / 2.55; SFRC1_1.0 4.89 / 4.84 / 4.52 / 4.09; SFRC1_1.5 6.50 / 5.17 / 4.53 / 4.02; SFRC2_0.3 2.14 / 1.73 / 1.62 / 1.43; SFRC2_0.6 4.74 / 5.11 / 4.95 / 4.38 (`-raw` çıktısından; kolon hizası -layout'ta bozuktu). Aynı beton partisinden (p.3366 "5 different concrete batches"). Parti başına prizma sayısı BULUNAMADI (toplam 26, dağılım verilmemiş). Lifsiz (PC1/PC2) partilerin fR değeri tabloda yok (beklenen: lifsiz). | DOĞRULANDI (parti başına n: BULUNAMADI) |
| 4 | Basınç dayanımı | p.3366: "Cylinders of Ø150 mm diameter and two types of cube specimens were produced"; Ec "from the tested Ø150 mm cylinders". Table 3 (p.3366), fc, MPa (28 g): PC1 48.20; SFRC1_0.5 55.62; SFRC1_1.0 47.95; SFRC1_1.5 52.15; PC2 64.47; SFRC2_0.3 65.30; SFRC2_0.6 62.27. p.3368: "The strength of concrete fc represents the cylindrical strength from Ø150 × 300 mm cylinders." Ölçülmüş. Table 6'daki kiriş fc değerleri Table 3 ile aynı (yalnız PC1 için 48.13 vs 48.20). | DOĞRULANDI |
| 5 | Kesit/açıklık/yükleme/göçme | p.3367: "span was chosen as 3000 mm for all beams. The beam cross-sections ... the height at 300 mm and the width at 280 mm". Table 6 (p.3368): h = 300, b = 280, d = 271-280 mm. p.3368: "load was distributed through a supporting 1250 mm length steel beam and applied on two points" (dört nokta). Göçme modu: p.3366 "tested to failure"; "All the charts terminate at the ultimate moment Mu" (p.3369); göçme biçimi (ezilme/akma vb.) metinde BULUNAMADI. | KISMEN |
| 6 | Ölçülen kapasite, lifsiz referansla | Lifsiz referans kirişler var (S1-PC1, S2-PC1, S3-PC2; p.3368 "reference beams were cast without any fibres for each of the beam series"). p.3369: "Since the tests were carried out until failure, ultimate moment Mu values were also obtained." Mu için sayısal tablo BULUNAMADI; yalnız moment-eğrilik grafikleri (Fig. 8, 9, 12) bu yüzden OKUNAMADI (şekilden sayısal okuma yapılmadı). | KISMEN (Mu ölçülmüş ama sayısal değer metin/tabloda yok) |
| 7 | Model karşılaştırması | p.3366: fRi değerleri "employed for constructing the residual stress-strain relations using RILEM TC 162-TDF [13], Model Code 2010 [19], and the Australian Bridge Code AS5100.5". p.3371 ve Sonuçlar (p.3372): RILEM "tends to underestimate the curvature"; MC2010 sınırlı (4 kiriş) analiz, "MC2010 predictions ... similar to the ones by RILEM". Karşılaştırma eğrilik üzerinedir; Mu karşılaştırması BULUNAMADI. | KISMEN |
| 8 | Örnek 3 aralığı | b = 280 mm (250-500 içinde), h = 300 mm (300-800 alt sınırında). | ÇAKIŞIR (h alt sınırda) |
| 9 | S2 uygunluğu | (1) evet (fy ölçülmüş, ρ = %0,3/0,6/1,0), (3) evet (EN 14651, fR1-fR4, aynı parti), (4) evet (Ø150×300 silindir fc, aynı parti). Kiriş boyutu Örnek 3 ile çakışıyor. Eksik: kiriş başına sayısal Mu (yalnız grafik), parti başına prizma sayısı. | **EVET** (ölçüt 1+3+4 sağlanıyor; eksik girdi: Mu sayısal değeri tabloda yok, grafikten okunmalı veya yazarlardan istenmeli) |

---

## C-4. Costa vd. 2025 (Structures 71, 108068)

| # | Madde | Bulgu (sayfa + alıntı) | Durum |
|---|---|---|---|
| 1 | Çelik donatılı mı? | Kirişler fiziksel olarak üretilmemiş; yalnız tasarlanmış ve sayısal modellenmiş. Özet p.1: "The structural members are also numerically simulated". p.11: "the beams were designed for an ultimate limit state load of ... = 123 kN and serviceability limit state load of ... = 82 kN". p.11: referans kiriş "yield strength of 600 MPa (for rebars with diameter of 5.0) and 500 MPa (for all other rebars)" (tasarım değeri, ölçüm değil). Boyuna donatı: "all scenarios adopted 2Ø16.0 steel bars" (p.12; Ø işareti ekstraksiyonda "216.0"). | HAYIR (kiriş deneyi yok; fy ölçülmedi) |
| 2 | Lif | p.2: "commercially-available Dramix 80/60 BG, with 60 mm length and an aspect ratio of 80"; "fiber contents were 20, 35, and 50 kg/m3 ... 0.25%, 0.44%, and 0.63%". İndüktif testle gerçek lif içeriği ölçülmüş (p.4-5, "slightly lower than expected"). Üretici adı raporlanmış. | DOĞRULANDI |
| 3 | EN 14651 fR | p.3: "Three-point bending tests (3-PBT) on prismatic beams ... span length of 500 mm. A notch of 25 mm deep ... according to EN 14651 [28]"; prizma boyutu basılı haliyle "550 × 150 × 1150 mm3" (ekstraksiyonda bozuk, OKUNAMADI kısmen). p.3: "four prismatic specimens were cast" (RA'sız), "five" (RA'lı). Table 6 (p.7), (limit of proportionality; fR1; fR2; fR3; fR4, MPa; sembol harfleri çıkarmada düşmüş, sütun sırası başlığa göre): 0 kg/m3, %0 RA: 5.11; 0.34; 0.02; -; -. 20 kg/m3: %0 RA 4.67; 1.70; 1.93; 1.86; 1.74. 35 kg/m3: %0 RA 3.81; 3.57; 3.99; 3.91; 3.61. (20 ve 50 % RA ve 50 kg/m3 satırları da tabloda; burada yalnız %0 RA verilmiştir.) Aynı karışımdan prizmalar. | DOĞRULANDI (fR, ama yalnız prizma) |
| 4 | Basınç dayanımı | p.2-3: "All tests were performed using cylindrical specimens with a diameter of 10 cm and a height of 20 cm"; Table 4 (p.5): 0 kg/m3 %0 RA 45.6 (±1.92), 20 kg/m3 45.4, 35 kg/m3 45.3, 50 kg/m3 46.1 MPa. Silindir, ölçülmüş. Kiriş yok, dolayısıyla "aynı döküm kiriş" yok. | DOĞRULANDI (kirişe bağlı değil) |
| 5 | Kesit/açıklık/yükleme/göçme | Kiriş geometrisi yalnız Fig. 15'te (şekil; metinde sayısal boyut BULUNAMADI); p.11: "The setup, geometry, boundary conditions and load considered in this work are the same as those studied by Trindade et al. [39]". Göçme modu: sayısal (Fig. 19-21: "Crack propagation pattern for a displacement equal to 12 mm"). Deneysel kiriş deneyi yok. | BULUNAMADI (b, h, d, açıklık metinde yok) |
| 6 | Ölçülen kapasite, lifsiz referansla | Ölçülen Pmax/Mu BULUNAMADI (kiriş deneyi yok). Sayısal: Fig. 21 "Numerical results of force versus displacement curves for reference beam (REF) and beams"; Sonuç p.15: "adding fibers causes a slight increase in beam bearing capacity". | BULUNAMADI (deneysel) |
| 7 | Model karşılaştırması | p.11-13: kirişler fib Model Code 2010'a göre tasarlanmış (rijit-plastik ve doğrusal model, fFts, fFtu); sayısal sonuçlarla karşılaştırılmış. Deneysel kiriş yok. | KISMEN (MC2010 evet; deneyle karşılaştırma yok) |
| 8 | Örnek 3 aralığı | Kiriş boyutu metinde BULUNAMADI. | OKUNAMADI (Fig. 15, sayısal boyut yok) |
| 9 | S2 uygunluğu | (3) evet (EN 14651, fR1-fR4, prizma), (4) evet (silindir fc), fakat (1) HAYIR: kiriş deneyi yok, kirişler tasarım+FEM; ölçülmüş donatılı kiriş kapasitesi yok. | **HAYIR** (eksik girdi: deneysel çelik donatılı SFRC kiriş eğilme deneyi) |

---

## Genel not (olgu)

- C-3 üç ölçütü (EN 14651 prizma fR1-fR4 + silindir fc + çelik donatılı kiriş) aynı beton partisinden birlikte raporlayan tek makaledir; sayısal Mu tabloda yoktur, yalnız moment-eğrilik grafiklerinde (Fig. 8, 9, 12) bulunur.
- C-2 de üç ölçütü sağlar, ancak kiriş 150×150 mm, lifsiz referans ve Mu/Pmax sayısal değeri yoktur.
- C-1 ve C-4 üç ölçütü birlikte sağlamaz (C-1: ölçülmüş fR yok; C-4: kiriş deneyi yok).
- Bu dosya PDF'lerde değişiklik yapmamıştır; yalnız `01_Literature/S2_FULLTEXT/` altına yeni dosyalar yazılmıştır.
