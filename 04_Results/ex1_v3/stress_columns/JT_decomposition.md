# V3-JT güvensiz fark: kök neden ayrıştırması (ETABS'siz; mevcut çıktılarla)

Tarih 2026-11-22 · Claude Code (fork) · Program, donmuş DLL, eşik ve kapı betiği DEĞİŞMEDİ; ETABS açılmadı. Girdi: `SC1–SC7/A/console_all.txt`, `../R10/R01–R12/A/console_all.txt` (19 tasarım × 48 birleşim = **912 birleşim**), `Evidence/DesignGuides/CFD-ACI-318-14.pdf` §3.6, `Evidence/ETABS_Help/ACI 318M_14.pdf` §18.8.4. Araçlar: `03_Code_Execution/tools/ex1_v3_jt_decomp/*.py` (Python; `PYTHONPATH` bu klasör).

Etiketler: **ETABS-DOĞRUDAN** (ETABS çıktısından okunan), **PROGRAM** (program kaynağı/günlüğü), **ELLE** (bu çalışmada Python ile bağımsız yeniden hesap), **ÇIKARIM** (uyum/ters çözümden; ETABS belgesinde yazmayan).

## 0. Sonuç (özet)

1. **Sapma tek nedene bağlı değil ve "kolon kesmesi 2×" hipotezi ÇÜRÜTÜLDÜ** (ELLE). Program birleşim oranı ETABS'in altında kalıyorsa, ELLE ters çözüme göre **iki bağımsız mekanizma** (artı küçük bir katsayı sapması) var:
   - **(a) Sınırlandırma (confinement) sınıfı, φVn tarafı:** PROGRAM, "karşıt iki yüzü kuşatılmış" durumunu (`faceCountX = 2 OrElse faceCountY = 2`) **kayma yönünden bağımsız** olarak her iki yöne uygular (Vn katsayısı 1,2). ETABS-DOĞRUDAN çıktısı, yön bazında ayrı ayrı okunabildiği çatıdaki 228 birleşimde (456 yön değeri) yalnız **kayma yönündeki kirişlere** bakan okumayla ±%0,2 içinde birebir uyuşuyor (§3). Kayma yönündeki kirişler kuşatmıyorsa ETABS 1,0 kullanıyor, program 1,2.
   - **(b) Kolon kesmesi, Vu tarafı:** PROGRAM Vkol = ΣMpr,kiriş/H. ELLE ters çözüm, ETABS'in non-çatı birleşimlerde Vkol'ü **min(ΣMpr,kiriş ; ΣMnc,kolon)/H** gibi (kolon kapasitesiyle sınırlı) hesapladığını gösteriyor (ÇIKARIM; ETABS belgesi bunu yazmıyor, §4). Kolon zayıfsa (SCWB kaldıysa) ETABS Vkol'ü daha küçük, Vu'yu daha büyük alır.
   - **(c) Katsayı ölçeği (küçük):** ETABS 12/15/20 (ABD birimi, CFD §3.6.3) → SI'da 0,996/1,246/1,661; program 1,0/1,2/1,7 (ACI 318M-14 Tablo 18.8.4.1). Bu, program/ETABS'e sınıfa göre **+%3,8 (1,2 sınıfı)** ve **−%2,3 (1,7 sınıfı)**, 1,0 sınıfında −%0,3 ekler. Gate'te görülen +%3,8 üst uç tam olarak budur.
2. Üç mekanizma birlikte uygulandığında ELLE ETABS-modeli, **912 birleşimin tamamında ETABS'e ±%2,12 içinde** (ortanca %−0,03; |hata| ≤ %1: %92,5) uyuyor. Gate'te raporlanan program/ETABS−1 aralıkları 19 tasarımın tamamında ELLE yeniden üretildi (fark ≤ 0,15 puan, birleşim bazında %1,1 içinde).
3. R11 (−%16,9) ve R12 (−%14,8) **yalnız (a)** ile açıklanıyor; kolon kesmesi/(b) bu iki tasarımda rol oynamıyor (R11'in en kötü birleşimi çatıdır: Vkol = 0 iki tarafta). SC1–SC3, SC6 (300×300 kolonlar, dört yüz kuşatılmış) **yalnız (b)+(c)**; SC4, SC5, SC7 (dikdörtgen kolon, bir yönde kuşatma yok) **(a)+(b)+(c)** → en büyük sapmalar (−%25, −%19, −%23).
4. **Vu ile φVn'nin ETABS'ten ayrı okunması mümkün DEĞİL** (§1). Pay/payda ayrımı bu nedenle ters çözümden gelir (ÇIKARIM) ve her iki tarafta da fark vardır: φVn (a,c), Vu (b).

## 1. Adım 1 — ETABS JOINT çıktısında Vu ve φVn ayrı mı?

- ETABS-DOĞRUDAN: OAPI `DesignConcrete.GetSummaryResultsJoint` yalnız oran döndürüyor (`b1..b4` = JSMaj, JSMin, BCMaj, BCMin; `Design.vb:308–310`). `DISPLAYTABLE Concrete Joint Design Summary` alanları: `Story|Label|UniqueName|DesignSect|Status|BCMajCombo|BCMajRatio|BCMinCombo|BCMinRatio|JSMajCombo|JSMajRatio|JSMinCombo|JSMinRatio|WarnMsg|ErrMsg`; `Concrete Joint Envelope` aynı alanlar (SC4/A/console_all.txt:415, 430). `GetAvailableTables` listesinde başka bir betonarme birleşim tablosu yok (satır 449–450). **Vu, φVn, Aj veya γ alanı döndürülmüyor.** Sonuç: pay/payda ayrımı mevcut çıktıdan okunamaz; bunu ancak ETABS arayüzündeki "Joint Design Details" ya da ek tablo üretimi verirdi (bu görevde ETABS açılmadı).
- ETABS-DOĞRUDAN yön bilgisi: JSMajRatio/JSMinRatio ayrı ayrı döner. Günlük ilk 14 kaydı basar (`Math.Min(nrec,14)`, Design.vb:320), yani her tasarımın 12 çatı + 2 alt kat satırı. Çatı (Story4) için yön bazlı ELLE karşılaştırma mümkün (§3). Kapı (`jsE`) ise `max(JSMaj, JSMin)` ile program `max(x,y)` karşılaştırır (Design.vb:368–369).
- ETABS-DOĞRUDAN (CFD, §3.6.1, s. 3-53): "Vuh = TL + TR − Vu"; "If no column exists at the top of the joint, the shear force from the top of the column is taken as zero." CFD §3.6.1: "The joint analysis is completed in the major and the minor directions of the column." CFD §3.6.3 (s. 3-54): katsayılar 20/15/12 √f'c; "A beam ... is considered ... to provide confinement ... if at least three-quarters of the face of the joint is covered".

## 2. Adım 2 — program günlüğünde T, Vkol, Vu

PROGRAM (Checks.vb, `JointShear.Check`): satır 176 `vkol = mpr12/(StoryH·1000)` (çatıda 0); 177 `Ve = max(1,25·420·as12 − vkol, 0)`; 193–200 sınıf: `faceCountX/Y` ve `coef = 1,7 (nConf=4) / 1,2 (nConf=3 veya faceCountX=2 veya faceCountY=2) / 1,0`; 201 `Limit = 0,85·coef·√fc·bj·hC`. T = 1,25·420·ΣAs (as12 = üst+alt, ters yön durumu), Mpr = As·1,25fy·(d − a/2), d = h − 60 (AciBeam.Flexure, fyp = 525).

**Günlükte T/Vkol/Vu ayrı basılmaz**; yalnız `JOINT … program x`, `SCWBROW` (ΣMc, ΣMb) ve kolon `COLVE` satırları var. Bu çalışma günlükten gruplar (COLGROUP, BEAMGROUP) ve ΣMc'yi alıp bileşenleri ELLE yeniden kurdu. **Program yeniden üretimi:** ELLE hesap, programın birleşim oranını 912 birleşimde ortanca %0,06 sapmayla, en çok %1,09 (As yuvarlaması) ile yeniden üretti; her tasarımın min/max (gate) sapması ≤ 0,15 puan içinde (örn. SC4 gate −24,95 / ELLE −25,03).

**"2×" hipotezi (ÇÜRÜTÜLDÜ).** Hipotez: program kolon kesmesi ETABS'in ≈ 2 katı. Sınama:
- Çatıda Vkol her iki tarafta 0 (CFD s. 3-53 ve program satır 176); R11'in en kötü birleşimi (C114, çatı, −%16,9) ve R10 C114 (−%4,5) kolon kesmesiyle ilgisiz; bunlar tamamen (a).
- Kolon kesmesi sabit çarpan değil: program Vkol / (min ile sınırlı) Vkol oranı SC1 C112'de 111,3/63,3 = 1,76, SC2'de 62,6/54,1 = 1,16, SC3'te 111,3/71,8 = 1,55, SC4'te 111,3/66,7 = 1,67 (SC5 1,10), R-serisinin hiçbir birleşiminde 1'den farklı değil (kolonlar güçlü, sınır etkisiz; 0/36 non-çatı birleşim). 2,0 hiçbir yerde görülmüyor.
- Doğrudan sınama (ELLE, program sınıf kuralı korunarak, 912 birleşim; Vkol çarpanı λ·ΣMpr/H): λ = 0 → ortanca |hata| %12,5; λ = 0,5 → %5,9; λ = 1 (program) → %0,4 (maks %25, yani sapma SC1–SC7 ve R10–R12'ye ait); λ = 2 → **%15,4 (maks %42,7)**. 2× varsayımı ETABS ile uyumu bozuyor; λ = 1 ortancayı doğru yakalıyor, sorun birkaç özel birleşim sınıfındadır. Beam-only Vkol 684 non-çatı birleşimin %75'ini ±%2'de açıklıyor, kalan %25 (hepsi SC1–SC7) kolon kapasite sınırıyla kapanıyor (§4).
- ETABS **kolon tasarım kesmesi** (`COLVE`, kolonun kesme *tasarımı*) ile program Ve oranı 1,0–3,5 (R11: ort. 2,24) arasında değişse de bu büyüklük birleşim kapısına girmiyor (CFD §3.6.1: Vu kiriş kapasitelerinden hesaplanır); "kolon kesmesi" ile "birleşim Vkol" karıştırılmamalı.

## 3. Mekanizma (a): sınırlandırma sınıfı yön bazında (φVn)

Çatı birleşimleri Vkol = 0 olduğundan Vu = 1,25·fy·ΣAs bilinir; ETABS oranı doğrudan φVn'yi (katsayı·Aj) sınar. **ELLE, 228 çatı birleşimi, 19 tasarım:**

| Sınıflama kuralı (ETABS 12/15/20 katsayısıyla) | |hata| ortanca | |hata| maks | ±%1 içinde |
|---|---|---|---|
| PROGRAM kuralı (iki karşıt yüz herhangi bir yönde → 1,2, iki yöne) | %0,04 | %20,1 | %96 |
| **Kayma yönündeki kirişler** (inline) belirler | %0,04 | **%0,1** | **%100** |
| Dik yöndeki kirişler (transverse) belirler | %0,05 | %25,1 | %92 |

Yön bazında (ETABS-DOĞRUDAN JSMajRatio ↔ x, JSMinRatio ↔ y; 456 yön değeri): inline kural ortanca %0,04, **maks %0,2, %100 ±%1**; "major = y" eşlemesi ortanca %25 (reddedilir). Aj (bj·hC, bj = min(bC, bw+hC)), Vu ve 0,85 çarpanı bu 228 birleşimde ETABS ile uyuşuyor: **Aj ve φ tarafında ayrı bir sapma kaynağı yok**.

Etki yönü: kayma yönündeki kirişler kuşatmıyor ama dik yön kirişleri iki karşıt yüzü kuşatıyorsa (kolon 300×400/B ≠ H, bir yön kirişi 250 < 0,75·300 veya 0,75·400) program 1,2, ETABS 1,0. ACI 318M-14 Tablo 18.8.4.1/18.8.4.2 metni "two opposite faces" için kayma yönünü belirtmez (Evidence/ETABS_Help/ACI 318M_14.pdf, s. 287): hangi okumanın şartnameye uygun olduğu bu belgede KARARA BAĞLANMADI; ETABS inline okur, program daha elverişli (yüksek mukavemetli) okuma kullanır.

## 4. Mekanizma (b): kolon kesme sınırı (Vu)

Çatı olmayan 684 birleşim (SC1–SC7 ve R-serisi). ELLE, (a)+(c) uygulanmış ETABS-modelinde Vkol seçenekleri:

| Vkol | |hata| ortanca | maks |hata| | ±%2 içinde |
|---|---|---|---|
| PROGRAM (ΣMpr,kiriş/H) | %0,09 | %11,1 | %79 |
| min(ΣMpr,kiriş ; κ·ΣMnc,kolon)/H, κ = 0,8 | %0,12 | %5,1 | %85 |
| κ = 0,9 | %0,09 | %3,6 | %98 |
| **κ = 1,0** | %0,09 | **%2,1** | **%100** |
| κ = 1,1 | %0,09 | %3,1 | %87 |
| κ = 1,2 | %0,09 | %4,7 | %82 |

ΣMnc = programın `SCWBROW` kolon toplamı (progX/progY_SumMc). Uyum κ = 1,0'da keskin tepe yapıyor. Yorum (ÇIKARIM; CFD bunu yazmıyor): ETABS, joint kolon kesmesini kolon eğilme kapasitesiyle sınırlıyor (ya da eşdeğer bir kurala sahip); kolonlar kirişlerden zayıfken (SCWB kaldı) bu sınır devreye giriyor (SC serisinde 16–32/36 non-çatı birleşim, R-serisinde 0). ETABS'in kendi ΣMnc değeri ile birebir sınanmadı (ETABS-DOĞRUDAN yalnız oran döndürür); alternatif mekanizmalar (ETABS kolon P-M-M kesmesi vb.) bu veriyle dışlanmış değildir.

Ters yön (sözde program daha az güvensiz olduğu yer): Vkol kolon-limitli olduğunda Vu artar; program bunu hesaba katmadığı için φVn'den bağımsız olarak %3–11 daha düşük çıkar.

## 5. Adım 3 — sıralı ayrıştırma ve elle ACI 318M-14 §18.8 hesabı

Her sütun bir önceki satırdaki oranı (program/ETABS − 1) yeni bir mekanizma ekleyerek günceller: S0 = program kuralı; S1 = S0 + yön bazlı sınıf (a); S2 = S1 + ETABS katsayı ölçeği (c); S3 = S2 + kolon kesme sınırı (b). (Sıra bağımlıdır; sırayı değiştirmek payları değiştirir, toplamı değiştirmez.)

**Tüm 912 birleşim** (program/ETABS − 1):

| Adım | min | ortanca | maks | ±%2,15 içinde |
|---|---|---|---|---|
| S0 program kuralı (ELLE) | −%25,0 | −%0,37 | +%3,9 | %75 |
| S1 + yön bazlı sınıf | −%12,2 | −%0,36 | +%3,9 | %77 |
| S2 + katsayı ölçeği | −%11,1 | −%0,04 | +%0,3 | %85 |
| S3 + kolon kesme sınırı | −%1,4 | −%0,03 | +%2,1 | **%100** |

**En kötü birleşim, tasarım başına** (oran: ETABS ↔ S0/S1/S2/S3; parantez program/ETABS−1):

| Tasarım | Birleşim (tip) | ETABS | S0 | S1 | S2 | S3 | Baskın mekanizma |
|---|---|---|---|---|---|---|---|
| SC1 | C112 (iç, 300×300) | 0,754 | 0,662 (−12,2) | 0,662 | 0,677 (−10,1) | 0,746 (−1,0) | b (+c) |
| SC2 | C113 (iç, 300×300) | 0,767 | 0,730 (−4,8) | 0,730 | 0,747 (−2,5) | 0,760 (−1,0) | b küçük (ΣMnc ≈ 0,86·ΣMpr) |
| SC3 | C112 (iç, 300×300) | 0,739 | 0,662 (−10,4) | 0,662 | 0,677 (−8,3) | 0,734 (−0,6) | b (+c) |
| SC4 | C112 (iç, 300×400) | 0,938 | 0,703 (−25,0) | 0,844 (−10,0) | 0,847 (−9,7) | 0,927 (−1,2) | a (+b) |
| SC5 | C113 (iç, 300×400) | 0,947 | 0,770 (−18,7) | 0,924 (−2,4) | 0,928 (−2,1) | 0,937 (−1,0) | a |
| SC6 | C111 (iç, 300×300) | 0,742 | 0,662 (−10,8) | 0,662 | 0,677 (−8,7) | 0,734 (−1,0) | b (+c) |
| SC7 | C112 (iç, 350×300) | 1,050 | 0,804 (−23,5) | 0,964 (−8,1) | 0,968 (−7,8) | 1,063 (+1,2) | a (+b) |
| R10 | C114 (çatı, iç) | 0,661 | 0,631 (−4,5) | 0,658 | 0,661 | 0,661 | a |
| R11 | C114 (çatı, iç, 450×400) | 0,661 | 0,549 (−16,9) | 0,659 | 0,661 | 0,661 | **yalnız a** |
| R12 | C111 (kat 1, iç, 400×600) | 0,479 | 0,408 (−14,9) | 0,478 | 0,479 | 0,479 | **yalnız a** (kolon sınırı etkisiz: ΣMnc ≫ ΣMpr) |

**SC2 → SC4 monoton değil — açıklama (ELLE):** SC2 kolonları 300×300 (dört yüz kuşatılmış, katsayı 1,7: a yok); kolon/kiriş ΣMnc/ΣMpr ≈ 0,86 olduğundan (b) küçük; toplam −%4,8. SC4 kolonu 300×400 ve By kirişleri 250 < 0,75·400: bir yönde kuşatma yok → (a) tek başına −%15 puan (S0 −25,0 → S1 −10,0); ΣMnc/ΣMpr = 0,60 (200/334) → (b) −%9 daha. Dolayısıyla fark "kolon boyutu + kiriş genişliği/kolon boyutu oranı + ΣMnc/ΣMpr" üçlüsünün fonksiyonu; sadece kolon boyutu ya da yalnız kiriş As'ı değil. En kötü birleşimdeki ΣMnc/ΣMpr (ELLE): SC1 0,57 (189,9/333,8), SC2 0,86, SC3 0,65, SC4 0,60, SC5 0,91 (x yönü), SC6 0,64, SC7 0,59.

### 5.1 Bağımsız elle hesap (ACI 318M-14 §18.8.1–18.8.4; fy = 420, fy,pr = 1,25fy, φ = 0,85, d = h − 60)

Bu elle hesap programın belgelenmiş formülasyonunu (IA kararı 2026-10-30: Vu = 1,25·fy·ΣAs − Vkol) bağımsız Python kodlamasıyla yeniden kurar; **formül seçiminden bağımsız değildir** (formül seçimi şartname yorumuyla ilgilidir, §3–4).

**SC4, C112 (kat 2, iç; kolon CInter_S12 300×400 fc 30; Bx_S12 250×600 As 508/508 fc 40; By_S12 250×650 As 555/555), kayma yönü y:**
- T = 1,25·420·(555 + 555) = **582,75 kN**; Mpr,her kiriş = 555·525·(590 − 17,2) = 166,9 kNm; ΣMpr = 333,8 kNm.
- PROGRAM: Vkol = 333,8/3 = 111,3 kN; Vu = 471,5 kN. Aj = bj·hC = min(400; 250+300)·300 = 120 000 mm²; By bw 250 < 0,75·400 = 300 (kuşatmaz), Bx (dik) kirişleri iki karşıt yüzü kuşatır → program 1,2: φVn = 0,85·1,2·√30·120 000 = **670,4 kN**; oran **0,703** (ETABS-DOĞRUDAN 0,938).
- ETABS-uyumlu okuma: kayma yönü kirişleri kuşatmıyor → 1,0·0,9966: φVn = **556,8 kN**; Vkol = min(333,8; ΣMnc,y = 200,2)/3 = 66,7 kN; Vu = 516,0 kN → oran **0,927** (ETABS 0,938; −%1,2).

**R11, C114 (çatı, iç; kolon CInter_S34 450×400 fc 30; Bx_S34 250×400 As 674/378; By_S34 300×450 As 594/390 fc 30), kayma yönü x:**
- T = 1,25·420·(674 + 378) = **552,3 kN**; çatı: Vkol = 0 (ETABS: CFD s. 3-53, program: satır 176); Vu = 552,3 kN.
- Aj = min(450; 250+400)·400 = 180 000 mm²; kayma yönü kirişleri Bx 250 < 0,75·450 = 337,5 (kuşatmaz); By 300 ≥ 0,75·400 = 300 (kuşatır, iki karşıt yüz).
- PROGRAM: 1,2: φVn = 1 005,6 kN → **0,549**. ETABS-uyumlu: 1,0·0,9966: φVn = 835,1 kN → **0,661** (ETABS-DOĞRUDAN **0,661**; fark < %0,1). Fark yalnız φVn (a).

**R12, C111 (kat 1, iç; CInter_S12 400×600 fc 30 bileşimi; Bx_S12 300×550 As 503/490; By_S12 250×650 As 492/492 fc 30), kayma yönü y** (ETABS değeri bu yönde):
- Kolon CInter_S12 400×600 fc 30 (B = 400, H = 600); By_S12 300×700 As 640/640; Bx_S12 350×600 As 630/630 (fibre 0).
- T = 1,25·420·(640 + 640) = **672,0 kN**; Vkol = 138,4 kN (ΣMnc,y = 510 kNm > ΣMpr = 415 kNm; kolon sınırı etkisiz); Vu = 533,6 kN.
- Aj = bj·hC = min(600; 300+400)·400 = 240 000 mm²; φVn(katsayı 1) = 1 117,4 kN. Kayma yönü (y) kirişleri 300 < 0,75·600 = 450 (kuşatmaz); dik (x) kirişleri 350 ≥ 0,75·400 = 300 iki karşıt yüzü kuşatır. PROGRAM 1,2: 533,6/1 340,8 = **0,398** (program en yüksek değeri x yönünde 0,408 verir). ETABS-uyumlu 1,0·0,9966: **0,479** (ETABS-DOĞRUDAN 0,479).

Not: grup geometrisi `R10/R1x/A/console_all.txt` COLGROUP/BEAMGROUP satırlarındadır. R12'nin lifli grubu yalnız Bx_S34'tür (kat 3–4); C111 (kat 1) lifli kirişle ilgili değildir, ancak R12'nin B1b KALDI satırı (lif katkısız) bu belgede ele alınmadı.

## 6. Neden R02–R09'da tutuyor, SC ve R10–R12'de tutmuyor?

ELLE, tasarım başına (|ardışık adımda oran değişimi| > %1 olan birleşim sayısı, n = 48): R02–R09'da (a), (c) ve (b) hepsi **0**; bu tasarımlarda programın kuşatma sınıfı ETABS'inkiyle aynı sonucu veriyor (sınıf 1,0 veya dört yüz) ve kolonlar güçlü. R01'de yalnız (c) (16 birleşim, 1,7 sınıfı). R10/R11/R12'de (a) **4 birleşimde** (kayma yönünde kuşatmayan, dik yönde kuşatan iç birleşimler) ve R12'de ayrıca (c) 8 birleşimde. SC1–SC3, SC6'da (c) 16–32 ve (b) 16–22 birleşimde; SC4, SC5, SC7'de (a) 8, (c) 8–16, (b) 22–28 birleşimde. Yani "uyum" R02–R09'da, bu mekanizmaların hiçbirinin devreye girmediği geometride gözlenmiştir; Kademe 1/2'deki −%0,84…0,00 sonucunun da bu bölgeye ait olması olasıdır (ÇIKARIM; Kademe 1/2 tasarımları bu çalışmada yeniden hesaplanmadı) ve genellenmemelidir.

## 7. İddia sınırları

Yazılabilir (kanıtlı):
- "Program birleşim kesme oranı ETABS'ten, SC1–SC7 ve R11/R12'de %5–25 düşüktür (güvensiz yön); bu sapma bir kolon boyutu etkisi değil, iki ayrı hesap farkına ayrıştırılabildi: kuşatma sınıfının kayma yönü bazında değerlendirilmesi (ETABS) ile yön-bağımsız değerlendirilmesi (program) ve (ÇIKARIM) kolon kesmesinin kolon kapasitesiyle sınırlanması."
- "Ayrıştırılmış model (a+b+c) 19 tasarım, 912 birleşimde ETABS'e ±%2,1 içinde uydu" (ELLE; ETABS ölçümü değildir).
- "Çatı birleşimlerinde ETABS JSMaj/JSMin değerleri 228 birleşimde (456 yön değeri) kayma yönü bazlı kuşatma kuralıyla ±%0,2 içinde yeniden üretildi."

Yazılamaz:
- "JT sapması kolon kesmesinden kaynaklanır" (R11/R12 ve R10 için yanlış; SC'de yalnız bir bileşen).
- "ETABS joint kolon kesmesini kolon kapasitesiyle sınırlar" (belgeli değil; yalnız uyum ÇIKARIM'ı).
- "ETABS Vu/φVn'sini doğruladık / pay şu, payda bu" (ETABS çıktısında yok; ters çözüm).
- "Program ETABS'ten muhafazakârdır / JT sorunu giderildi / ETABS birleşim kesmesini doğruladı".
- "ACI 318M-14 programın kuşatma okumasını (veya ETABS'inkini) gerektirir" (§3: şartname metni yön belirtmiyor; karar verilmedi).

## 8. Öneri ve açık maddeler

1. **Karar IA'da, program değişmez (donmuş DLL):** (i) kuşatma okuması (inline vs her iki yön) ve (ii) kolon kapasite sınırı için bir PCR taslağı gerekirse ayrıca yazılır; bu belge PCR değildir. Kampanya optimumları etkilenir mi bilinmiyor; JT kampanya kısıtında aktif mi, `active_constraints.md`'de ayrıca bakılmalı (burada incelenmedi).
2. Ek (ETABS gerektirir, bu görevde yapılmadı): Joint Design Details/ayrıntı tablosu ile Vu ve φVn'nin birebir okunması; kolon sınırı (b) için tek-birleşim modeli.
3. ELLE sınırı: ΣMnc programın değeri (ETABS'inki değil); program kuşatma eşiğini `0,75·cg.B/H` ile uygular (ACI 18.8.4.2 etkin birleşim genişliği bj değil): bj < kolon boyutu olduğunda farklıdır; bu veri kümesinde ayrıca izole edilmedi.
4. Yön bazlı ETABS karşılaştırması yalnız çatıda (günlük ilk 14 kayıt); alt katlar max(JSMaj, JSMin) ile ters çözülmüştür.
5. R10 ve SC girdileri tek bina geometrisine (3×2 açıklık, 5×5 m, kat 3 m) aittir.
