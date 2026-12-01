# Ö1 V3-SCWB raporu (open4, madde 2) — 2026-11-24, Claude Code (alt ajan)

**Statü:** TASLAK; Critic + IA onayı yok; makale bulgusu DEĞİL. IA kararı (HANDOFF 145): V3-SCWB eşiği (+%2) DONUK, KALDI + sistematik güvensiz fark beyanı, sunulan her optimum için ETABS mutlak SCWB oranı tablosu, Pu/PMM teşhisi, ×1,04 çevrimdışı duyarlılık. Donmuş DLL'ler, kapı eşiği, kataloglar, planlar değişmedi; **ETABS bu turda açılmadı** (mutlak oranlar mevcut `console_all.txt` `JOINT` satırlarının yeniden okunmasıdır; yeniden analiz gerekmedi); git yok; PCR kodlanmadı (PCR-30 askıda).
**Etiketler:** ETABS-DOĞRUDAN · PROGRAM · HESAP (çevrimdışı) · ÇIKARIM · AÇIK/DOĞRULANAMADI.
**Araçlar (SHA: `SHA256SUMS.txt`):** `03_Code_Execution/tools/ex1_open4_scwb.py` (tablolar, havuz, ×1,04, çıkarım); `03_Code_Execution/program_work/Ex1ScwbPu/` (yeni, ETABS'siz program-tarafı döküm; donmuş FemRcModel c1a95951…, FemCore 8da9dfd2…, RcCore 14f84b75… ile derlendi; O1-P maliyeti 1 386 277,2947439728 TL = kayıtlı). Ham: `scwb_abs_table.md`, `scwb/O1-P_scwb_pu.csv`, `scwb/O1-P_pu_inference.csv`, `scwb/O1-P_pu_diagnosis.md`.

## 1. Kapı durumu
V3-SCWB (program/ETABS − 1 ≤ +%2, güvensiz yön = +): **21/21 sunulacak tasarımda KALDI** (kayıtlı 8 + O1-ACT1 + R10 12). Program ΣMnc/ΣMnb oranı ETABS'ten **sistematik olarak +%1,05 … +%3,32 yüksek** (lifsiz tasarımlarda; en büyük R06 +%3,32). F1/F2/R12 lifli: program lif katkısını sayar, ETABS saymaz; fark işaret değiştirebilir (F1 −%9,69; R12 −%9,44). Zorlama SC1–SC7'de kapı sayısal olarak geçer (≤ +%2) ama ETABS oranı 0,46–0,61 (gerçekten SCWB ihlali; program da görür).

## 2. ETABS mutlak ΣMnc/ΣMnb (ETABS-DOĞRUDAN; 48 birleşim × 2 doğrultu; birleşim başına min(ETABS ilk, ikinci))
| tasarım | küme | ETABS min oran | ETABS min birleşimi | program min oran | program/ETABS−1 min…maks | ETABS<1,20 birleşim | ETABS<1,25 birleşim |
|---|---|---|---|---|---|---|---|
| O1-P | kayıtlı8 | 1.206 | C104 | 1.226 | +1.24%…+2.38% | 0 | 6 |
| O1-F1 | kayıtlı8 (lifli) | 1.455 | C104 | 1.405 | -9.69%…+2.35% | 0 | 0 |
| O1-P2 | kayıtlı8 | 1.242 | C014 | 1.266 | +1.05%…+2.47% | 0 | 2 |
| O1-Z1 | kayıtlı8 | 1.455 | C104 | 1.488 | +1.34%…+2.43% | 0 | 0 |
| O1-L0 | kayıtlı8 | 1.206 | C014 | 1.226 | +1.25%…+2.38% | 0 | 6 |
| O1-F2 | kayıtlı8 (lifli) | 1.206 | C014 | 1.226 | +0.56%…+2.38% | 0 | 6 |
| O1-ABC | kayıtlı8 | 1.247 | C114 | 1.263 | +1.26%…+2.39% | 0 | 2 |
| O1-BTO1D | kayıtlı8 | 1.223 | C104 | 1.243 | +1.40%…+2.54% | 0 | 4 |
| O1-ACT1 | kayıtlı+ (pcr28 günlüğü) | **1.192** | C104 | 1.212 | +1.21%…+2.46% | **4** | 6 |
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
| R12 | R10 (lifli) | 1.261 | C011 | 1.205 | -9.44%…+2.46% | 0 | 0 |

Zorlama tasarımları SC1…SC7 (sunulmaz): ETABS min oran 0,458…0,612; ETABS<1,20 birleşim 28…44 (`scwb_abs_table.md`).
**Okuma:** Sunulan 21 tasarımdan **20'sinde ETABS mutlak oranı ≥ 1,20** (en küçük 1,206: O1-P, O1-L0, O1-F2; R02 1,209). **O1-ACT1'de ETABS oranı 1,192 (4 birleşim < 1,20) iken program oranı 1,212 ≥ 1,2**: sistematik fark bir optimumu ETABS'te eşiğin altına itmiştir. O1-P, L0, F2 eşikten yalnız %0,5 uzaktadır. n = 21'lik küme tüm havuzda ETABS ≥ 1,2'yi GÖSTERMEZ (§5). x/y eşlemesi "ETABS ilk = program x" varsayımıdır; ters eşleme −%77…+%346 saçılma verir (k1_followup §1), `GetLocalAxes` ile doğrulanmadı. R12'de ETABS 1,261 lif katkısızdır.

## 3. "Aktif kısıt 79" ve marj sayıları (HESAP; `margins/all_T0_margins.csv`, 863 T = 0 tasarım)
- **56 / 112 / 194 yeniden hesaplandı ve doğrulandı:** program SCWB marjı (= 1 − 1,2/oran) < 0,0125 → **56**; < 0,02 → **112**; < 0,025 → **194** (ek: < 0,0321 → 255; < 0,03846 → 336; < 0,05 → 447).
- **"79" kaynağı bulundu:** `04_Results/ex1_v3/jt_offline/JT_offline_report.md` madde 4: "en dar marj Q (784 tasarım) ve SCWB (79 tasarım)". Yedi marjın (PM, SCWB, JS, DR, Q, BSH, CSH) en küçüğü **SCWB olan tasarım sayısı** = 79 (Q = 784; PM/JS/DR/BSH/CSH = 0; toplam 863; yeniden hesapla birebir). Bu bir "aktif eşik" sayısı DEĞİLDİR. Düzeltilmiş ifade: "7 kısıt marjından en dar olanı 863 kayıtlı tasarımın 79'unda güçlü kolon, 784'ünde Q (stabilite) kısıtıdır; SCWB marjı < 0,025 olan 194 tasarım vardır."

## 4. Pu/PMM teşhisi (O1-P; ÇIKARIM; ETABS açılmadı)
Yöntem: ima edilen ETABS ΣMnc = ETABS oranı × ΣMnb; ΣMnb bilinmediğinden iki varsayım (A: programın tek-donatılı elle ΣMnb; B1: basınç donatılı, `scwb_comp_steel_check.md`); `Ex1ScwbPu` programın kullandığı Nd aralığını ve Mr(P) eğimini verir; ortak ΔP = (ΣMc,ima − ΣMc,program)/Σeğim (doğrusal ters çözüm).
| kat | ima ΣMc/program ΣMc, A (min / med / maks) | B1 | ΔP A (kN) | ΔP B1 (kN) |
|---|---|---|---|---|
| 1 | 0,981 / 0,986 / 0,987 | 0,997 / 1,004 / 1,010 | −33,5 / −21,5 / −21,1 | −4,0 / +5,2 / +15,7 |
| 2 | 0,979 / 0,985 / 0,985 | 0,995 / 1,002 / 1,008 | −27,8 / −21,8 / −21,7 | −6,2 / +2,5 / +12,4 |
| 3 | 0,964 / 0,986 / 0,993 | 0,978 / 1,005 / 1,031 | −44,9 / −18,8 / −10,3 | −27,6 / +6,3 / +45,7 |
| 4 (çatı; tek kolon) | 0,963 / 0,984 / 0,996 | 0,977 / 1,004 / 1,034 | −44,1 / −20,3 / −5,6 | −27,4 / +5,3 / +46,5 |

**Okuma:**
- Kat 1–2'de ima oran A'da ≈ 0,985 (sabit ≈ %1,4 düşük), B1'de ≈ 1,00: fark, ETABS'in ΣMnb'de basınç donatısını sayıp saymamasına duyarlıdır; B1 ile Pu kaydırması gerekmiyor (ΔP ≈ +2…+5 kN, ör. J001: programın Nd aralığı 167–495 kN içinde).
- Fark çatı ve 3. katta saçılıyor (B1: −%2,3 … +%3,4; ΔP −27 … +46 kN) ve **işareti birleşime göre değişiyor** (köşe J004/J024/J304/J324: B1 −27 kN; kenar J104/J124/J204/J224 x: B1 +27 kN). Tek bir ortak Pu kaydırmasıyla açıklanmıyor.
- Çatı köşe birleşimi (J004y): programın Nd aralığı 32–66 kN, Mr(P = 0) = 194,6 kNm, Mr(32 kN) = 200,0 kNm; ima ΣMc A 192,7 / B1 195,5 kNm ⇒ ETABS Mn'si B1'de P ≈ 0–5 kN ile, A'da P < 0 (fiziksel değil, A bu birleşimde zorlanıyor) ile uyumlu: ETABS'in en küçük Pu'su programınkinden (32 kN) küçük olabilir. Hipotezdir; ETABS Pu'su okunmadı.
- **Sonuç: Pu seçimi / PMM ayrıklaştırma / ΣMnb basınç donatısı / φ bu veriyle AYIRT EDİLEMEDİ → DOĞRULANAMADI.** Ayrıştırma için ETABS tek örnek serisinde SCWB birleşimlerindeki kolon uç eksenel yükleri ve ETABS PMM eğrisinden Mn(P) ordinatları okunmalı (araç yazılmadı; bu turda YAPILMADI).

## 5. ×1,04 çevrimdışı duyarlılık (eşik 1,20 → 1,248; program/eşik dosyaları değişmez; HESAP)
Kural: program oranı ≥ 1,248 ⇔ program SCWB marjı ≥ 0,03846. Gözlenen en büyük program/ETABS farkı +%3,32 (R06) ⇒ ETABS ≥ 1,2 için program ≥ 1,2398 ⇔ marj ≥ 0,0321 (255 tasarım elenir); ×1,04 bunu %4'e kadar kapsar (336 elenir). Kayıtlı havuz yeniden ARANMADI.
| | lifsiz havuz (bayrak 0; n = 408) | lifli havuz (bayrak 1; n = 455) |
|---|---|---|
| en ucuz (tüm havuz) | 1 386 277,29 TL (marj 0,0212; O1-P) | 1 392 753,22 TL (marj 0,0485) |
| ×1,04 sonrası kalan n | 247 | 280 |
| ×1,04 ile en ucuz kalan | 1 394 414,83 TL (+%0,59; marj 0,0415) | 1 392 753,22 TL (+%0,00; elenmedi) |
| marj ≥ 0,0321 kapsamasıyla | 1 394 414,83 TL (+%0,59), kalan 294 | aynı, kalan 314 |
Okuma: O1-P bu duyarlılıkta **elenir**; yerine kayıtlı havuzdaki 1 394 414,83 TL'lik tasarım gelir. Bu bir "tolerans maliyeti %0,59" DEĞİLDİR (yeniden arama yok; kayıtlı havuz kısıtlı örnektir; cümle YASAK). Gelen tasarım için ETABS koşusu YOK, ETABS mutlak oranı bilinmiyor. Lifli havuzun en ucuzu zaten ×1,04'ü sağlar; bu "lifli SCWB'de daha güvenli" diye yorumlanmaz (lif katkısını ETABS saymaz).

## 6. Yapılabilir / yapılamaz iddialar
**Yapılabilir:** "V3-SCWB 21/21 sunulan tasarımda KALDI; program ΣMnc/ΣMnb ETABS'ten sistematik +%1–3,3 yüksek (lifsiz)" (ETABS-DOĞRUDAN); "ETABS mutlak oranı 20/21 tasarımda ≥ 1,20, en küçük 1,206; O1-ACT1'de 1,192" (ETABS-DOĞRUDAN); "program SCWB marjı < 0,0125/0,02/0,025 olan 56/112/194 tasarım" (HESAP); "7 marjdan en dar olanı 863'ün 79'unda SCWB, 784'ünde Q" (HESAP); "×1,04 eşiğinde kayıtlı havuzdaki en ucuz lifsiz uygun tasarım 1 394 414,83 TL (O1-P'den +%0,59; yeniden arama yok)" (HESAP).
**Yapılamaz:** "SCWB doğrulandı / SCWB'yi sağlayan optimumlar"; "fark gürültüdür / ihmal edilebilir"; "tolerans 0,03 R10'u kapatır" (R06 +%3,32); "kolon kapasitesi ETABS ile uyuşuyor"; "fark ΣMnc/Pu seçiminden" (ayrılamadı); "aktif kısıt 79" (§3 düzeltmesi dışında); "tolerans/duyarlılık maliyeti %0,59"; "ETABS ≥ 1,2 tüm havuzda"; "T-kesit/döşemeli modelde de geçerli" (T-kesit/döşeme yok); "lifli SCWB'de güvenli".

## 7. Sınırlama beyanı taslağı (İngilizce)
"The strong-column/weak-beam ratio (ACI 318M-14 18.7.3.2) computed by the program was systematically higher than the ETABS value, by 1.05-3.32% for the fibre-free designs re-analysed (unsafe direction). The pre-set tolerance of +2% was exceeded for all 21 designs, so the check is reported as not met. The absolute ETABS ratio was at least 1.20 for 20 of the 21 designs (minimum 1.206) and 1.192 for one design; it cannot be inferred for other designs from the program ratio. The cause of the difference (axial-load selection, discretisation of the P-M surface, treatment of compression reinforcement in the beam strength) could not be separated. Raising the threshold by 4% (1.248) on the recorded pool of designs, without a new search, excludes the least-cost fibre-free design and raises the minimum cost of the pool by 0.59%; this is not an estimate of the cost of the tolerance."

## 8. Açık / DOĞRULANAMADI
ETABS Pu ve Mn(P) okunmadı; ETABS ΣMnb'si (basınç donatısı, φ) OAPI'den okunamıyor; x/y eşlemesi `GetLocalAxes` ile doğrulanmadı; ×1,04 sonrası gelen tasarımın ETABS mutlak oranı bilinmiyor; çatı birleşimlerinin bağlayıcı olmasının nedeni (çatı muafiyeti kaynağı) sınanmadı; F1/F2/R12 lifli: ETABS karşılaştırması lif katkısızdır.
