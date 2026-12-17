# S2 Tam Metin Okuma, Grup 3 (C-9, C-10, C-11)

Kural: AGENTS.md kural 11 (birebir alıntı <= 25 kelime + sayfa; tahmin yok). Hüküm/öneri yok; olgu ve alıntı. Sayfa no = dergi basılı sayfa numarası (C-9: dergi sayfa 1–15; C-10: 491–503; C-11: 135–147). PDF'ler `Papers/Scopus_C_adaylari/` altında, değiştirilmedi. Metin çıkarma: `pdftotext -layout`. Alıntılarda özel karakter (±, ≥ vb.) çıkarımda bozulduğu için sadeleştirildi.

Ölçüt kısaltmaları: (1) çelik donatılı kiriş; (3) EN 14651 fR değerleri; (4) silindir fc; hepsi aynı kirişte/karışımda.

---------------------------------------------------------------------

## C-9: Mandala & Khan (2024), Structures

**Dosya:** `1-s2.0-S2352012424018320-main.pdf` · SHA-256 `5a389d44046ee8b0600682d1d0e9b4744d04608011b9274c81d7f42c3108e07a` · 4 314 278 bayt
**Künye (s.1'den doğrulandı):** Venugopal Mandala, Mohd Ataullah Khan. "Experimental investigations on layered functionally graded fiber-reinforced concrete". *Structures* 70 (2024) 107679. DOI 10.1016/j.istruc.2024.107679. (Received 23 May 2024; Accepted 27 October 2024.)

| # | Madde | Durum | Sayfa + alıntı |
|---|---|---|---|
| 1 | Çelik donatılı kiriş? | **BULUNAMADI** (donatısız numuneler) | s.4: "a total of 48 notched beams were tested using a three-point bending test"; s.4: "all specimens have dimensions of 150x150x700 mm with a notch size to beam depth ratio of 0.16". Donatı, etriye, fy için metinde ifade yok (pdftotext taramasında "rebar/stirrup/reinforcing bar" geçmiyor). Numuneler EN 14651 çentikli prizma; yapısal kiriş değil. |
| 2 | Lif türü/doz/boyut/üretici | Tür, doz, boyut VAR; üretici BULUNAMADI | s.2: "Cold-drawn hooked-end steel fibers were used"; Tablo 2 (s.2): boy 50 mm, çap 1 mm, narinlik 50, çekme dayanımı 1200 MPa. Doz hacimce: s.3: "0.14 %, 0.28 %, 0.42 %, 0.8 %, 1 %, 1.2 %, and 1.6 %" (kg/m3 verilmemiş). Üretici adı yok. Katmanlı (FGFRC) karışımlar da var. |
| 3 | EN 14651 artık dayanımlar | VAR (fR1–fR4), aynı karışımdan; n=3 | s.4: "The test was performed as per EN 14651"; s.4: "residual flexural tensile strengths at CMODs of 0.5 mm, 1.5 mm, 2.5 mm, and 3.5 mm". Tablo 6 (s.14): FRC 1.2 %: fcc 8.32, fR1 7.68, fR2 7.94, fR3 7.52, fR4 6.56 MPa; FRC 0.42 %: 5.45; 2.82; 2.87; 2.59; 2.43; FRC 1.6 %: 8.78; 8.16; 7.33; 6.40; 5.28 MPa. Numune sayısı: s.5: "performed on a set of three samples for each of the mixes". PC için fR "NA" (s.14: "Only flexural strength was measured for the plain concrete specimens"). |
| 4 | Basınç dayanımı | VAR; küp, ölçülmüş, aynı karışım | s.4: "load-controlled compression tests on three 150 x 150 x 150 mm-sized cube specimens". Tablo 4 (s.7): PC 50; FRC 1.2 % 58; FRC 0.42 % 54.5; FRC 1.6 % 56 MPa. Silindir basınç yok (silindir yalnız yarma çekme: s.4 "three cylindrical specimens with 150 mm diameter and 300 mm depth"). Aynı döküm/aynı prizma setinden olduğuna dair açık ifade yok; fc küplerden, fR prizmalardan (karışım kodu aynı). |
| 5 | Kesit, açıklık, yükleme, göçme | Kesit/yükleme VAR; kiriş değil | s.4: "150x150x700 mm", çentik/derinlik 0.16; 3 nokta eğilme (CONTROLS 200 kN), CMOD kontrollü, 4 mm'ye kadar. Açıklık L: sayısal değer metinde okunamadı (Fig. 2b çizimde; OKUNAMADI). b=150, h=150 mm, d verilmemiş (donatı yok). Göçme: çentikli prizma eğilme-çatlak (CMOD), yapısal göçme modu tanımı yok. |
| 6 | Ölçülen Mu/Pmax + lifsiz referans | Pmax VAR (prizma); Mu yok | Ek Tablo 7 (s.16): PC ort. tepe yük 14.67 kN; FRC 1.6 % 27.43 kN; FRC 1.2 % 26.00 kN; FRC 0.8 % 18.00 kN. Eğilme dayanımı Tablo 4: PC 4.80, FRC 1.2 % 8.32 MPa. Bunlar çentikli lifli beton prizmasıdır; yapısal Mu değil. |
| 7 | MC2010 / RILEM σ-ε hesabı | KISMEN (yalnız RILEM TC162 fR formülü; kesit modeli yok) | s.4: "As per the guidelines set by RILEM TC 162-TDF [55] and EN 14651, the following formulas are used to find the residual flexural tensile strengths". s.4–5: fib MC2010 yalnız FRC sınıflandırması için anılır. MC2010 σ-ε / kesit momenti hesabı yok. Regresyon: s.13 Denk. (4) ve (5) lif faktörüne uydurma. |
| 8 | Örnek 3 aralığı (b 250–500, h 300–800) | **ÇAKIŞMAZ** | 150x150 mm prizma; b ve h aralığın altında. |
| 9 | S2 uygunluğu | **HAYIR** | (1) yok: s.4 numuneler donatısız prizma; (3) VAR (EN 14651 fR1–fR4, n=3); (4) KISMEN: küp (silindir yok), ölçülmüş. Eksik girdi: çelik donatılı kiriş ve kiriş Mu; silindir fc. Mu için kullanılamaz (kiriş eğilme kapasitesi ölçülmemiş). fR1–fR4 aynı karışımda raporlanıyor: bu yönden madde 3 için malzeme verisi kaynağıdır. |

---------------------------------------------------------------------

## C-10: Ortiz-Navas, Navarro-Gregori, Leiva & Serna (2020), Struct. Eng. Mech.

**Dosya:** `sem7604005.pdf` · SHA-256 `c1d603c5d7afb9ca0903287f3a3de2a3d44fcc0525a3e45b5797d8f7d836bdc9` · 1 854 532 bayt
**Künye (s.491'den doğrulandı):** Francisco Ortiz-Navas, Juan Navarro-Gregori, Gabriel Leiva, Pedro Serna. "Comparison of macrosynthetic and steel FRC shear-critical beams with similar residual flexure tensile strengths". *Structural Engineering and Mechanics* 76(4) (2020) 491–503. DOI 10.12989/sem.2020.76.4.491. (Received 11 Oct 2019; Accepted 14 Jul 2020.)

| # | Madde | Durum | Sayfa + alıntı |
|---|---|---|---|
| 1 | Çelik donatılı kiriş? | VAR; fy ölçüldü; etriyeli ve etriyesiz | s.492: "The bottom longitudinal reinforcement was constituted by steel bars of 20 mm and 25 mm"; "longitudinal reinforcement ratio going from 1.43% to 1.91%" (Tablo 1, s.493: 1.68 %, 2.23 %). s.493: "Yielding stress fy and ultimate stress fu of the rebars were: 518MPa and 660MPa for the 8 mm bar ... 579 and 662 for the 20 mm bar". Etriye: s.492 "Stirrups of 8 mm"; Tablo 1: 8@330 / 8@300; etriyesiz seri (öneki 0) var. Not: metindeki ratio sayıları s.492 (1.43–1.91 %) ve Tablo 1 (1.68, 2.23 %) arasında tutarsız görünüyor; okunduğu gibi verildi. |
| 2 | Lif türü/doz/boyut/üretici | VAR; üretici BULUNAMADI | s.493: "Double hooked-end steel cold-drawn fibres were used at a dose of 30 kg/m3 in the SFRC elements. Fibres were 0.9 mm in diameter and 60 mm long"; çekme dayanımı "2.300 MPa" (metinde). Ayrıca PP makrosentetik lif 48 mm, 10 kg/m3 (Vf=1.1 %), çelik lif Vf=0.38 % (Tablo 2, s.494). Üretici adı metinde yok. |
| 3 | EN 14651 artık dayanımlar | KISMEN: yalnız karakteristik fR1k, fR3k sayısal; fR2, fR4 ve ortalamalar BULUNAMADI | s.493: "fRj corresponding to crack openings of 0.5, 1.5, 2.5 and 3.5 mm"; EN 14651 atfı s.494. s.495: "The characteristic values of fR,1 and fR,3 were 1.70 MPa and 2.28 MPa for SFRC". Ortalama eğri Fig. 3 (s.494, grafik; sayısal tablo yok). Metin "Table 3 lists the mechanical properties" diyor, ancak PDF'de Tablo 3 bulunamadı (metin ve s.494 sayfa görüntüsünde yok; taranmış yalnız s.4 render). Numune sayısı: s.493 "eighty-two 150x150x600 mm prismatic samples" (üç betonun toplamı; tür başına sayı BULUNAMADI). |
| 4 | Basınç dayanımı | VAR; silindir, ölçülmüş | s.493: "Seventy-two cylindrical samples of 150x300 mm"; s.494: "average compression strengths were 40.56 MPa for RC, 39.74MPa for SFRC and 43.6MPa for MSFRC"; fck 36.54 MPa (SFRC). Kirişlerle aynı karışım ve aynı tesis (s.493: "cured indoors under similar conditions to those of the beams"); aynı döküm açıkça belirtilmemiş. |
| 5 | Kesit, açıklık, yükleme, göçme | VAR | Tablo 1 (s.493): b=305 (A) / 229 (B), h=552, d=472.5 mm; açıklık 3660 / 4570 mm (toplam boy 5060 / 5970). s.493: "Beams were subjected to a three-point bending test"; a/d = 3.87 ve 4.84. Göçme: s.496: "all the beams containing fibres ... mode of failure ... diagonal tension (DT), except for beam 0AS2 that failed in shear-compression (VC)". Etriyeli+lifli bazı kirişler FC (AS1, BP2) (s.496). Kesme kritik. |
| 6 | Ölçülen Mu / Pmax + lifsiz referans | VAR (Pu, Mu/Mu,cal), lifsiz RC referanslı | Tablo 4 (s.498): Pu örn. 0A1 (RC) 312.11 kN, 0AP1 446.68, 0AS1 466.47; A1 (etriyeli RC) 472.71, AS1 682.20 kN. Mu/Mu,cal: s.496 "coefficient Mu/Mu,cal came close to 1 for those beams for which stirrups and fibres were combined"; Tablo 4: 0.51–1.00. Mu,cal = "theoretical flexural strength" (s.502 sembol listesi: "Mu,cal theoretical flexural strength"), hesap yöntemi metinde okunamadı/belirsiz. |
| 7 | MC2010 / RILEM σ-ε hesabı | KISMEN: yalnız MC2010 sınıflandırma | s.495: "post-cracking strength of SFRC and MSFRC was classified as 3d and 3e according to MC2010". Mu,cal'ın MC2010 σ-ε ile mi hesaplandığı belirtilmemiş. |
| 8 | Örnek 3 aralığı | **KISMEN** | b=229–305 mm (250–500 ile kısmen: 305 içinde, 229 altında); h=552 mm (300–800 içinde). |
| 9 | S2 uygunluğu | **KISMEN** | (1) VAR (donatılı, fy ölçülmüş); (4) VAR (silindir, ölçülmüş); (3) KISMEN: fR1k=1.70, fR3k=2.28 MPa karakteristik (SFRC), fR2/fR4 ve ortalama değerler ve numune sayısı metinde yok (Tablo 3 PDF'de bulunamadı). Eksik girdi: fR1–fR4 ortalama/tam set; kesme-kritik kirişlerde (Mu/Mu,cal 0.47–1.00) eğilme kapasitesi yalnız FC modlu kirişlerde (AS1, BP2; Tablo 4 sütun eşleşmesi pdftotext çıktısında kaymış, kiriş başına Mu/Mu,cal değeri doğrulanmalı) kullanılabilir; çoğu kiriş eğilme dayanımına ulaşmamış (DT/VC). Mu hesabı yöntemi doğrulanamadı. |

---------------------------------------------------------------------

## C-11: Cuenca, Echegaray-Oviedo & Serna (2015), Composites Part B

**Dosya:** `1-s2.0-S1359836815000542-main.pdf` · SHA-256 `806fea68992c1ce6443eef9fb4765470acb20c10433ed8133b673d5a9a97ddd6` · 3 308 877 bayt
**Künye (s.135'ten doğrulandı):** E. Cuenca, J. Echegaray-Oviedo, P. Serna. "Influence of concrete matrix and type of fiber on the shear behavior of self-compacting fiber reinforced concrete beams". *Composites Part B* 75 (2015) 135–147. DOI 10.1016/j.compositesb.2015.01.037. (Received 5 Sep 2014; Accepted 26 Jan 2015.)

| # | Madde | Durum | Sayfa + alıntı |
|---|---|---|---|
| 1 | Çelik donatılı kiriş? | KISMEN: boyuna donatı oranı VAR; fy ve donatı detayı BULUNAMADI | s.139: "All the beams had basic reinforcement as shown in Fig. 4, with no stirrups in one of the shear spans"; s.142: "the reinforcement ratio was always 3.72%". fy ölçümü ve çap/adet metinde yok (Fig. 4 çizimde; metne çıkmıyor: OKUNAMADI). Etriye: test edilmeyen kesme açıklığında var, test açıklığında yok. |
| 2 | Lif türü/doz/boyut/üretici | Tür, doz, boy VAR; çap sınırlı; üretici BULUNAMADI | s.135 (özet): "All the beams had the same geometry and fiber content (50 kg/m3)"; s.136: "normal strength low carbon fibers (BN) with a tensile strength equal to 1225 MPa, or high strength high carbon (BP) with a tensile strength of 3070 MPa"; 5 lif tipi: 45/50BN, 65/40BN, 80/50BN, 80/30BP, 80/40BP (narinlik/boy mm; çap metinden türetilir, Fig. 1 çizimde). Üretici adı yok. |
| 3 | EN 14651 artık dayanımlar | VAR (fct,l, fR1–fR4, ortalama + CoV); n >= 3 | s.136: "flexural tensile strength (EN 14651) tests were carried out"; s.137: "All the mechanical values were obtained as the average of at least three specimens 28 days after casting the beams". Tablo 2/3 (s.137): örn. HSC H-65/40BN: fcm 84.88, fR1 7.28, fR2 7.44, fR3 5.94, fR4 4.85 MPa; MSC M-80/30BP: fR1 6.83, fR2 7.49, fR3 6.03, fR4 5.06 MPa (lif tipi etiketi tablo düzeninde kaymış olabilir; sütun-satır eşleşmesi pdftotext çıktısında kesin değil: OKUNAMADI/doğrulanmalı). Tablo 2/3'te lifsiz M-0, H-0 için fR "e" (yok). Not: s.136 "flexural tensile strength (EN 14651) tests were carried out on 150 x 300 mm cylinder specimens" ifadesi metindeki gibi; EN 14651 prizma ister, ifade tuhaf ama alıntı budur. |
| 4 | Basınç dayanımı | VAR; silindir (150x300), ölçülmüş, CoV'lu | s.136: "Compressive strength (EN 12390-3) and flexural tensile strength (EN 14651) tests were carried out on 150 x 300 mm cylinder specimens". Tablo 2/3 fcm: MSC 39.58–51.03 MPa; HSC 83.60–96.34 MPa (lifsiz M-0 50.48; H-0 92.90). Aynı karışım serisi; aynı döküm açıkça belirtilmemiş. |
| 5 | Kesit, açıklık, yükleme, göçme | VAR; I-kesit, kesme göçmesi | s.139: "12 beams were 2400 mm long with a I-type cross-section 350 mm high and web width equal to 90 mm"; s.139: "distance between the supports was 1800 mm and the shear span/depth ratio (a/d) was 3"; tek noktadan yük (orta). b_f (flanş genişliği), d: sayısal metinde yok (Fig. 4). Göçme: s.139: "All the beams suffered shear failure by three different diagonal tension failures modes"; s.142: "a clear shear failure before the yielding of longitudinal rebars". |
| 6 | Ölçülen Mu/Pmax + lifsiz referans | Pmax (yük-sehim) VAR ama sayısal tablo metinde BULUNAMADI; Mu YOK | s.140–141: yük-sehim eğrileri Fig. 8–9 (grafik); lifsiz M-0 ve H-0 referans kirişleri var ("one beam without fibers was used as a reference", s.136). Vtest sayısal tablo bulunamadı. Kesme göçmesi: Mu raporlanmamış. |
| 7 | MC2010 / RILEM σ-ε hesabı | KISMEN: kesme formülleri (MC2010, EC2+RILEM); eğilme σ-ε yok | s.142 Tablo 4: MC2010 ve RILEM kesme formülleri; s.142: "fFtuk = fR3/3 (Rigid plastic model of MC2010)"; s.143–145: güvenlik marjı SM = Vtest/Vtheo. Eğilme kapasitesi hesabı yok. |
| 8 | Örnek 3 aralığı | **ÇAKIŞMAZ** | I-kesit, b_w=90 mm (gövde), h=350 mm; b aralığın (250–500) altında. |
| 9 | S2 uygunluğu | **HAYIR** | (1) KISMEN (donatılı, ρ=3.72 %, fy yok); (3) VAR (fR1–fR4, n >= 3, lif başına); (4) VAR (silindir, ölçülmüş); fakat kirişler kesme ile göçmüş (s.139) ve Mu raporlanmamış; I-kesit b_w=90 mm. Eğilme kapasitesi (Mu) için kullanılamaz. Eksik girdi: fy, Mu veya eğilme göçmeli kiriş. |

---------------------------------------------------------------------

## Özet (9. madde)

- **C-9 (Mandala 2024):** HAYIR. EN 14651 fR1–fR4 (n=3, 7 doz) var, fc küp; numuneler donatısız çentikli 150x150x700 prizma, kiriş Mu yok.
- **C-10 (Ortiz-Navas 2020):** KISMEN. Donatılı (fy ölçülmüş), silindir fc var; yalnız karakteristik fR1k=1.70/fR3k=2.28 MPa (SFRC) metinde, Tablo 3 PDF'de yok; çoğu kiriş kesme göçmeli (yalnız AS1, BP2 eğilme-basınç).
- **C-11 (Cuenca 2015):** HAYIR. fR1–fR4 + silindir fc (n >= 3) var; I-kesit b_w=90 mm, kesme göçmesi, fy ve Mu yok.
