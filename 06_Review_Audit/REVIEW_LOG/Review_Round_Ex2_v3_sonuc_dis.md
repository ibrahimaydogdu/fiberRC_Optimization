# Review_Round_Ex2_v3_sonuc_dis.md — Dış hakem raporu: Örnek 2 V3 sonuçları (EX2_VALIDATION_REPORT §8–§9, `V3_fibre_independent.xlsx`)

Tarih: 2026-11-20 · Rol: bağımsız dış hakem (Structures; SFRC, ACI 318 / fib MC2010, ETABS OAPI) · İç Critic raporu okunmadı · Salt-okunur inceleme (git, ETABS, program, paket kurulumu yok; yalnız Python ile CSV/xlsx okuma ve kendi hesaplarım).

Hesaplarım: `C:\Users\ADMINI~1\AppData\Local\Temp\claude\5a980cf73dd97c76\8993fd4c-8132-49e6-b264-7752dc4bd1b8\scratchpad\ind.py` (kapasite modeli, sıfırdan), `s2.py`–`s5.py` (duyarlılık, kombinasyon başına D/C, ETABS CSV iç tutarlılık). Proje dosyalarına dokunulmadı.

## KARAR: KÜÇÜK REVİZYON

Teknik hata bulamadım: kitabın tüm kapasite değerlerini (eğilme, ΔVF, Vc,f, φVn) kendi kodumla bire bir yeniden ürettim; Y90 B_S1 0,975 açıklaması doğru; desen kuvvetlerinin ETABS ham çıktısı kendi içinde tutarlı. Revizyon sebepleri **sunuş ve etiketleme** (K1–K5'in "GEÇTİ" ve "BAĞIMSIZ" dili modelin doğrulandığı izlenimi veriyor; K5 maliyet sayfasında elle yazılmış sayılı formül ve program etiketli kalem var; §8 ile §9 arasında düzeltilmemiş bir sayı çelişkisi var). Ana metin için izin verilen cümleler §1'de.

---

## 1. "Lifli en iyi tasarımlar ETABS'te yeniden analiz edildi" beyanı

**Yeterlilik.** Ek materyal için yeterli, ama beyan cümlesi tasarıma göre üçe bölünmeli. Ana metin için "lifli tasarım ETABS'te doğrulandı" **yeterli değil ve yazılamaz**.

**Yazılabilir (ek materyal; ana metinde en fazla bir cümle):**
1. "Altı tasarımın (P, F0, F0Z, Y90, Y90n, F0Y) tüm kiriş desen kombinasyonlarının (24 ACI 6.4.2 deseni + U1/U2) ve reaksiyonların ETABS v22.6 çözümü, tasarım programının FE çözücüsüyle 10⁻⁴ kN / kNm duyarlığında örtüştü." (kendi kontrolüm §3 ve §4'te)
2. "Lifsiz tasarım P için ETABS'in gerekli boyuna donatısı ve etriye aralığı (ETABS sabitleriyle, x = d), sağlanan alanın en fazla %100'ü idi; kolon P-M D/C ve ACI 6.2.6 oranı en çok 0,763 / program ile eşleşmiş." Kapsam beyanı zorunlu: **sürekli (çubuk-ayrıklaştırılmamış) donatı alanı**, tek hat, ETABS'in "gerekli As" çıktısı karşılaştırması (ETABS'e donatı verilip kontrol edilmedi).
3. "Lifli tasarımlarda ETABS yalnız lifsiz kısmı (talep kuvvetleri, kolonlar, lifsiz gereksinim) doğrular; lifin eğilme (fib MC2010 5.6) ve kesme (Eq. 7.7-4 artımı) katkısı, ETABS kuvvetleri kullanılarak ayrı bir çalışma kitabında **yeniden uygulanarak** hesaplandı; oranlar 1,000 civarı çıktı. Bu kontrol kodlama/aritmetik tutarlılığını sınar; lif σ–w modelinin veya fR verisinin doğruluğunu sınamaz."

**Yazılamaz:** "ETABS lifli kirişi doğruladı"; "lifli tasarım bağımsız olarak doğrulandı" (doğrusu: "bağımsız olarak **yeniden uygulandı**"); "tüm optimum tasarımlar ETABS'te yeniden analiz edildi" (kademe 2'den kalanlar koşulmadı; yalnız altı tasarım); "ACI 318 uyumlu"; "kapasite oranları ≤ 1" (çubuk seçimi yok, kalan boşluk sıfır; bkz. §2.4); "lif katkısı fR ×0,8'de de güvenli" (D/C 1,017 > 1); sehim/Ie için "ETABS doğruladı".

**K1–K5 sunuşu dürüst mü?** Metin (§9.3 notları) dürüst; **tablo dili** değil.
- K1 ve K3'ün 1,0000 çıkması kitaptaki notla doğru yorumlanmış. **Aynı yorum K2 ve K4'e de uygulanmalı:** programın "sağlanan As" değeri bir bar kombinasyonu değil, Ms için çözülmüş sürekli köktür (örn. F0 B_S1 üst 1276,6 mm²). Bu yüzden K2'de D/C = Ms_E/φMn = 1,0000 **yapı gereğidir**, bir emniyet payını göstermez; K1 ile K2 aynı testin iki yüzü (talep ETABS'ten ve programdan aynı: fark 0,0000). Yalnız K4'te (kesme) gerçek boşluk bilgisi var (D/C 0,70–0,80).
- K2'de "+0,0005 tolerans" sonradan eklenmiş görünüyor (F0Y 1,0001 > 1). Yuvarlama gerekçesi makul (program 0,01 kNm yazıyor) ama eşiğin ön kayıtlı olmadığı açıkça yazılmalı.
- K5 "bağımsız maliyet": bkz. §7, madde 1 (kısmen program etiketli, elle sayı içeren formül).
- Etiket "BAĞIMSIZ-HESAP" yerine "UYGULAMA-BAĞIMSIZ YENİDEN HESAP" yazılmalı (§9.3'ün ilk cümlesindeki dil bu, ama §9.4 tablosu ve Kapilar sayfası kısaltıyor).

Kendi katkım: kitabın kapattığı K2'den daha güçlü bir sınama yaptım (§3.3): her (eleman, kombinasyon, istasyon) için **eşlenmemiş** Ms ve Nt ile lifli kapasiteyi hesapladım; en büyük D/C 0,976–1,000 (sürekli As). Yani program, grup-en büyük Nt'yi grup-en büyük Mu ile eşleyerek %1,2–2,4 muhafazakâr kalıyor, K2'nin 1,0000'ı tüm sınamayı yansıtmıyor. Bu bilgi §9.1'e eklenmeli (raporda "muhafazakâr eşleme" cümlesi var ama niceliği yok).

---

## 2. Lif kapasite modeli

### 2.1 Eğilme (fib MC2010 5.6 lineer σ–w, γF = 1,5, wu = min(0,02·lcs; 2,5 mm), lcs = max(h − c; 0,2h), ACI blok)
Bilimsel olarak **savunulabilir, muhafazakâr yönde yanlı**; ana kapı için kabul. Gerekçe ve çekinceler:
- Sabit nokta lcs ve σ–w parametreleri MC2010 5.6-3/5.6-4/5.6-6 ile uyumlu (fts = 0,45 fR1; ftu = fts − (wu/CMOD3)(fts − 0,5 fR3 + 0,2 fR1) ≥ 0). Kendi kodumla denge kökü ve φMn kitapla aynı (§3).
- Test edilen kesitlerde wu **her zaman 2,5 mm üst sınırında** (lcs·0,02 = 7,5–9,8 mm > 2,5 mm). Lif bölgesi, NA'dan w = 2,5 mm'ye ulaşılan yu = 106–263 mm'ye kadar ve ötesi katkısız; w/wu = 1,4–4,7. Bu kesim lif katkısını **azaltır**.
- lcs = y (srm ihmali): MC2010'da lcs = min(srm; y). Gerçekçi srm (200–250 mm) ile lcs küçülür ve lif bölgesi uzar; F0 B_S1 üstte lcs = 250 mm sabit alınırsa φMn 218,2 → 239,2 kNm (+%9,6; lif kuvveti 70,5 → 138 kN). Yani srm ihmali **lif aleyhine**; savunulur, ama makalede "ihmal muhafazakârdır" diye yazılabilmesi için bu sayı ek materyale girmeli. 0,2h alt sınırı bu tasarımlarda etkin değil (lcs 377–490 ≫ 100–120).
- Çekince 1 (strain limiti): MC2010'da uç lif birim şekil değiştirmesi εFu = %2 ile sınırlı; kitapta tarafsız eksenden uzak uç lifte w/wu 4,6 (ε ≈ 0,0236 > 0,02, F0 B_S1 alt). Lif stresi zaten wu'dan sonra sıfır olduğundan kapasiteye etkisi küçük, ama bu uyumsuzluk **yöntem sınırlaması** olarak yazılmalı.
- Çekince 2 (karma format): ACI φ = 0,9 ve 0,85 f′c bloğu + MC2010 γF = 1,5 lif katsayısı. Çifte emniyet lehte (muhafazakâr), ama bir yönetmelik dayanağı yok; makalede "yazarların hibrit modeli" denmeli. R26.4.2.1(a)(11) uyarınca ACI lifin eğilme kredisini tanımaz: strictly ACI'ya göre lifsiz kapasite zorunlu.
- Lifin toplam eğilme kredisi küçük: F0 B_S1 üstte fR = 0 ile φMn 210,2 kNm → talep 218,2 kNm ⇒ D/C 1,038. En çok kredilenen yüzde (F0 B_S2 üst; ETABS lifsiz gereksinim/sağlanan 1,065) kredi %6,5. **Bütün lif eğilme katkısı geçersiz çıksa bile en kötü açık %6,5.**

### 2.2 Kesme (Vc,ACI·eksenel çarpan + ΔVF; ΔVF = VRd,F(fFtuk; γc = 1) − VRd,F(0; γc = 1); Eq. 7.7-4/7.7-5; ρl = AsÜst; σcp = 0)
**Savunulabilir, ama formülün kaynağı ve eklemeli kullanımı makalede "yazarın varsayımı" olarak etiketlenmeli.**
- Matematik doğru (kendi hesabımla ΔVF 117,286 / 84,427 kN). Sayısal tesadüf: ρl ≈ %1, d ≈ 490 mm ve f′c = 30 için VRd,c(γc = 1) ≈ 0,93 MPa ≈ 0,17√f′c; yani Vc,f ≈ VRd,F(γc = 1) ≈ **2,0 × Vc,ACI** (F0: 227,9 / 114,1 = 2,0; Y90 B_S2: 184,1 / 102,4 = 1,8).
- Kaynak sınırı (B16, A54 notu): Eq. 7.7-4 "**kayma donatısız** elemanlar" için yazılmış; kitap, ΔVF'yi etriyeli kirişte Vs'ye **ekliyor**. MC2010'da lif + etriye süperpozisyonu için ayrı bir madde/denklem var diye hatırlıyorum, ama kanıt tablosu (taslak Bulletin 56) bunu doğrulamıyor. **Düzeltilmesi gereken kanıt açığı** (§7, madde 5).
- Kritik bulgu: bu tasarımlarda kesme dayanımı lif artımına **çok az** bağlı. Gerekli ΔVF (Vu/φ − Vc·AF − Vs), mevcut ΔVF'nin yüzdesi olarak (kendi hesabım): F0 B_S1 6,8 kN (**%5,8**), B_S2 20,7 kN (%18,2), B_S3 5,1 kN (%4,4); Y90 B_S2 20,4 kN (**%24,1**). Lif kredisinin %76–95'i boşta; ΔVF'yi sıfırlayınca F0 B_S1 D/C 1,028. Yani "ΔVF ACI Vc'ye eklenmesi tehlikeli mi?" sorusunun yanıtı: **bu tasarımlarda tehlikeli değil** (güvenlik etriyeden geliyor), ama "lif kesmeyi karşılıyor" diye de yazılamaz.
- φ = 0,75 ΔVF'ye de uygulanıyor, γc = 1,0: net faktör 1,33 (MC2010 yerel 1,5). Bu, MC2010-yerel varyantta (γc = 1,5, φ yok; D/C 0,758) kitapça zaten sınanmış; ana ve yerel çıktılar %4 içinde.
- **Av,min'in tüm lifli kirişlerde korunması makul** (ACI 318-14 26.4.2.2(d) lif dozu ≥ 60 kg/m³ ile en az etriye yerine geçer; burada doz 20–40 kg/m³ ⇒ lif etriye yerine geçemez). Tehlikeli yön değil, muhafazakâr. Tehlike, ileride "lifle Av,min kaldırılırsa" ortaya çıkar; o zaman ΔVF tek başına yetmez.
- Vs = 131,9 kN bu tasarımlarda etriye aralığı s ≤ d/2'den geliyor (F0 B_S1 s = 245 = d/2); yani etriye **dayanımdan değil kural üst sınırından** belirleniyor; lif etriye tasarrufunu yalnız s ≤ d/2 sınırı içinde etkiliyor (F0 s = 245 / F0Z 233 mm).

### 2.3 fR × 0,8 duyarlılığında eğilme D/C 1,01–1,02 ne demek?
Sağlanan As sürekli ve Ms için tam kök olduğundan **kapasite payı sıfır**; herhangi bir fR azalması D/C'yi 1'in üstüne çıkarır. Büyüklüğü (F0 B_S1 üst, kendi hesabım):

| fR çarpanı | φMn (kNm) | D/C = 218,22/φMn |
|---|---|---|
| 1,0 | 218,232 | 1,0000 |
| 0,8 | 216,145 | 1,0096 |
| 0,7 | 215,208 | 1,0140 |
| 0,6 | 214,334 | 1,0182 |
| 0,5 | 213,518 | 1,0220 |
| 0 (lif katkısı yok) | 210,167 | 1,0383 |

Kitaptaki 1,017 (F0, B_S2 üst) aynı mekanizmadır. Yorum: (i) lif eğilme kredisi toplam kapasitenin %4–6,5'i; %20 fR eksikliği ≈ %0,7–1,7 kapasite; (ii) fR'nin ortalama mı karakteristik mi olduğu belirsiz ("dos/fL" başlığı kaynakta tanımsız; bkz. §7 madde 6); gerçek karakteristik (CoV %20–30) ≈ 0,5–0,7 × ortalama olabilir ⇒ D/C 1,014–1,022; (iii) bu sapma φ = 0,9 ve γF = 1,5 payına karşı küçük, ama "lifli tasarım güvenlidir" iddiası **fR × 1,0'a bağlı** olduğu için bayrak yerinde. Çubuk ayrıklaştırması (tamamlanan donatı daima ≥ sürekli alan) bu %1–2'nin bir kısmını kapatır; ancak program bunu modellemiyor (§2.4).

### 2.4 Genel sınırlama (mühendislik gerçekçiliği)
"Sağlanan As" bir çubuk düzeni değil sürekli alan; maliyet ve D/C buna göre. Çubuk seçimi, ankraj/bindirme, ACI 9.7 detaylandırması, birleşim etriyesi yok (spec zaten beyan ediyor). Makalede "ön tasarım optimumu, detaylandırılmamış" ifadesi kalmalı.

---

## 3. Bağımsız hesaplarım (sıfırdan Python; kitap girdileri: b, h, d, As, Nt, fR1, fR3, s)

### 3.1 Y90 B_S1 alt donatı 0,975 (soru 3)
Veri: `Y90_pattern_forces.csv` (ETABS sütunları), `Y90_beam_groups.csv`; b 250, h 600, d 540, f′c 30, fy 420; φ ACI 21.2.2; Ms = Mu − Nt(d − h/2); As = As_b(Ms) + Nt/(0,9 fy).

| Büyüklük | Benim sonucum | Rapor/CSV | Not |
|---|---|---|---|
| Grup en büyük alt Mu / Nt (ETABS CSV) | 133,268 kNm (E6, PC08, x = 3,0; N = 9,95 kN) / 21,875 kN | 133,27 / 21,87 | farklı kombinasyonlarda |
| Eksenel çekmesiz As_b(133,268) | 681,20 mm² | 681,2 (prog_AsBotReq) | CSV'deki "B1_bot" ham oranın payı |
| Programın eşleşmesi (Mu 133,268 + Nt 21,875) | **711,07 mm²** | 711,1 | muhafazakâr eşleme |
| Kombinasyon başına en büyük gerekli As (tüm eleman, kombinasyon, istasyon) | **698,97 mm²** (E6, PC02, x = 3,0; M 130,993, N 21,875) | ETABS 699,0 | rapor "699,0" ile 0,03 mm² farkla özdeş |
| ETABS gerekli / program sağlanan | 698,97 / 711,07 = 0,983 | 0,983 | ≤ 1 |
| Ham oran | 681,2 / 699,0 = 0,975 | 0,9746 | kuvvet farkı değil tanım farkı |

**Sonuç: §9.2 açıklaması tutarlı ve doğru.** ETABS'in 699,0'ı, eksenel çekmeyi kombinasyon başına hesaba katan ACI 22.2 + PCR-24 biçimiyle yeniden ürettim. "B1 < 0,98" bayrağı yanlış karşılaştırmadandı (ham, eksenel çekmesiz program değeri ile ETABS'in eksenel dahil değeri). **Çekince:** `Y90_beam_groups.csv`'de kalan `prog_AsBot_axialadj` (599,5) ve `B1_bot_axialadj` (0,858) sütunları ne bu 711,1'e ne 699,0'a uyuyor (1. geçiş tek desen, N = 13,19 kN ile hesaplanmış ve tanımı belirsiz görünüyor; ben 599,5'i tekrarlayamadım: Nt = 13,19 için 629,4 / 664,3 / 646,3 adaylarından hiçbiri). Bu sütunlar silinmeli veya tanımlanmalı; aksi halde bir okuyucu "0,858" görüp §9.2'yi çelişkili bulur.

### 3.2 Lif kapasitesi — kitap vs benim kodum
Bağımsızlık sınırı: **aynı denklemler**; bu bir yeniden uygulama kontrolüdür.

| Tasarım / grup / yüz | Büyüklük | Kitap | Benim | Fark |
|---|---|---|---|---|
| F0 B_S1 üst (fR 4,7/5,7) | φMn (kNm), c (mm), lcs (mm) | 218,2324; –; 439,19 | 218,2324; 110,81; 439,19 | 0,0000 |
| F0 B_S1 alt | φMn (kNm), lcs | 126,2928; 487,82 | 126,2928; 487,82 | 0,0000 |
| Y90 B_S2 üst (fR 2,7/3,4) | φMn | 215,2485 | 215,2485 | 0,0000 |
| Y90 B_S2 alt | φMn, ε_t | 127,2411; 0,0164 | 127,2411; 0,0164 | 0,0000 |
| F0 B_S1 kesme | VRd,F(fFtuk,γc = 1) / VRd,F(0) (kN) | 231,128 / 113,842 | 231,128 / 113,842 | 0 |
| | ΔVF (kN) | 117,286 | 117,286 | 0 |
| | Vc,f = Vc·AF + ΔVF (kN) | 227,861 | 227,861 | 0 |
| | φVn (kN) / Vu_d / D/C | 269,856 / 186,96 / 0,6928 | 269,856 / 186,96 / 0,693 | 0 |
| Y90 B_S2 kesme | ΔVF (kN); Vc,f (kN) | 84,427; 184,114 | 84,427; 184,114 | 0 |
| | φVn / D/C (Vu 189,01) | 237,045 / 0,7974 | 237,045 / 0,797 | 0 |

(Bu eşleşme, K1/K3'ün "kodlama hatası yok" iddiasını doğrular; modelin doğruluğunu doğrulamaz.)

### 3.3 Eşlenmemiş kombinasyon başına eğilme D/C (K2'den güçlü; lifli kapasite, sürekli As)
Her (eleman, desen kombinasyonu, istasyon) için kendi M ve N ile Ms ve As_b(N) hesaplandı:

| Tasarım / grup | Üst en büyük D/C (kombinasyon) | Alt en büyük D/C (kombinasyon) |
|---|---|---|
| F0 B_S1 | 0,9873 (E6, PC09, x = 0) | 0,9764 (E6, PC02, x = 3) |
| F0 B_S2 | 0,9904 (E13, PC15) | 0,9843 (E13, PC14) |
| F0 B_S3 | 1,0000 (E20, PC21; N = 0) | 1,0000 (E20, PC20) |
| Y90 B_S1 (lifsiz) | 0,9856 | 0,9822 |
| Y90 B_S2 (lif 4D/20) | 0,9897 | 0,9813 |
| Y90 B_S3 (lifsiz) | 1,0000 | 1,0000 |

Yani eksenel çekmenin olduğu gruplarda program %1,3–2,4 muhafazakâr; B_S3'te (N = 0) 1,0000 (sürekli As). Bu, K2'ye eklenmesi önerdiğim açıklayıcı rakamdır.

### 3.4 Kesmede lif kredisine bağımlılık (kendi hesabım)
| Grup | Vu (kN) | Gerekli ΔVF (kN) | Mevcut ΔVF (kN) | Kullanılan oran | ΔVF = 0'da D/C |
|---|---|---|---|---|---|
| F0 B_S1 | 186,96 | 6,8 | 117,3 | %5,8 | 1,028 |
| F0 B_S2 | 189,48 | 20,7 | 114,2 | %18,2 | ≈ 1,09 |
| F0 B_S3 | 188,34 | 5,1 | 115,9 | %4,4 | ≈ 1,02 |
| Y90 B_S2 | 189,01 | 20,4 | 84,4 | %24,1 | ≈ 1,09 |

(ΔVF = 0 sütunu: Vu/[φ(Vc·AF + Vs)] — lifsiz ETABS kapasitesinden gelen "lif katkısız" 3,3–4,0 kat oranı bu satırlarla çelişmez, çünkü o oran Av,min'e göre idi; §9.3'te düzeltilmiş.)

### 3.5 Lif σ–w duyarlılığı (F0 B_S1 üst, eğilme D/C)
| Varyasyon | φMn (kNm) | D/C |
|---|---|---|
| Ana (lcs = y, γF = 1,5) | 218,23 | 1,000 |
| lcs = 250 mm sabit | 239,17 | 0,912 |
| lcs = 150 mm sabit | 241,88 | 0,902 |
| γF = 1,3 | 220,06 | 0,992 |
| γF = 1,0 | 225,05 | 0,970 |
| fR 0,8 / 0,6 | 216,15 / 214,33 | 1,010 / 1,018 |
| fR = 0 | 210,17 | 1,038 |

(Kesme: ΔVF γc = 1,5 ⇒ D/C 0,777; fR 0,5 ⇒ 0,781; yani fR belirsizliği kesmede ikinci derecede.)

---

## 4. Desen kuvvetleri 3. geçişi (ETABS ↔ FEM fark 0,0000)

**Kod ve çıktı uyumu:** İddia kodla ve çıktıyla uyumlu. `ComparePatternForces` (`Program.vb` 288–345), PC01…PC24 kombinasyonlarını seçer, her kiriş elemanı için ETABS `FrameForce` istasyon değerlerini okur, FEM değerini `a.Fs.StationForces(a.R, q, ei, xs)` ile Σ fac(q) × istasyon kuvveti olarak kurar ve P, V2, M3 farklarının en büyüğünü yazar; `console.txt` ve `raw_patterns_p3/*_pattern_forces.csv` (216 satır grubu/tasarım) bunu gösteriyor: 6 tasarımda maxdiff 0,0000 (4 ondalık ETABS çıktı duyarlığı).

**Bağımsız sınama mı, kendi kendini doğrulayan mantık mı?** **Kısmen ikisi de.**
- *Bağımsız olan:* ETABS çözücüsü ↔ FEM çözücüsü (rijitlik, sınır koşulları, yük atama, birim hareketli yük desenleri, ağırlık). Bu gerçek bir çapraz kontrol.
- *Bağımsız olmayan:* Kombinasyon tanımı. ETABS kombinasyonları (`RespCombo.SetCaseList` ile `cb.FSW`, `cb.FG`, `cb.FQP`, `cb.QOn`) ve FEM tarafındaki faktör vektörü (`a.Factors(pc.Item2)`) **aynı `Combo2D` nesnesinden** üretiliyor. 1,2/1,6 katsayılarının veya hangi kirişin yüklü olduğunun **yanlış** olması iki tarafta da aynı yanlışlıkla çıkardı ve fark 0,0000 görünürdü. Desen kümesinin ACI 6.4.2'ye uygunluğu bu karşılaştırmayla sınanmaz.

**Kendi bağımsız tamamlayıcı sınamam (yalnız ETABS ham CSV'sinden, kodu bilmeden):**
1. Her (eleman, kombinasyon) için ETABS V2'nin x'e göre eğimi dV/dx, **tam olarak** 36 + 1,2·sw (yüksüz) veya 68 + 1,2·sw (yüklü) kN/m (sw = 25·b·h; hareketli yük 20, ölü 30 kN/m ⇒ 1,2(30+sw) + {0, 1,6·20}); Y90, F0 ve P için 216/216 eleman-kombinasyonda sapma 0 (3 ondalık). Yani ETABS çıktısında 1,2/1,6 ve 30/20 gerçekten uygulanmış.
2. dM/dx = ±V trapez integrali: en büyük sapma 0,0003 kNm.
3. Kombinasyon adlarında belirtilen yüklü kiriş sayıları ve konumları (PC01: 13 = E5, E7 × 3 kat vb.; PC02: orta açıklık × 3 kat; PC08: yalnız S1 orta açıklık; PC24: yalnız S3 sağ açıklık) 24/24 kombinasyonda eğimlerden okunan yüklü kirişlerle birebir uyuşuyor. Desen kümesi mantıksal olarak ACI 6.4.2 (bitişik iki açıklık, alternatif açıklıklar, tek açıklık, tüm katlar / kat kat) ile tutarlı.

**Makale cümlesi:** "ETABS ve FE çözücüleri aynı yük kombinasyonları altında özdeş eleman kuvvetleri üretti" — doğru; "ETABS yük kombinasyon setini doğruladı" — yazılamaz (aynı kaynak). Rapor §9.1'in sonuna "kombinasyon tanımı iki tarafta ortak; ETABS ham çıktısından eğimlerle bağımsız teyit" cümlesi eklenmeli.

---

## 5. Kendi bağımsız hesabım — tablo
Bkz. §3.2 (kitap ile 0,0000 farkla örtüşen 10 değer), §3.1 (Y90 B_S1), §3.3 (eşlenmemiş D/C), §3.4–3.5 (duyarlılık). F0 B_S1 üst yüz lifli φMn = 218,232 kNm (kitap 218,2324), F0 B_S1 ΔVF = 117,286 kN (kitap 117,286), Y90 B_S2 kesme φVn = 237,045 kN (kitap 237,0454), Y90 B_S2 alt eğilme φMn = 127,241 kNm (kitap 127,2411).

---

## 6. Sıradaki iş (karar)

**Öncelik (yüksekten düşüğe):**

| Sıra | İş | Yer | Gerekçe |
|---|---|---|---|
| 1 | **(C) Örnek 1 (3B) V3** | **Ana metin** (kural 1: makalede raporlanan her optimum ETABS ile) | En çok boşluk burada; Ö1 ana metin örneği ve deprem + 3B + 116 eleman. Yeni araç (desen karşılaştırması, kitap üreteci) hazır ve taze. Ö1'in lifli bulgusu ancak V3'ten sonra bulgular bölümüne girebilir |
| 2 | **(D) Örnek 3 başlangıcı** | Ana metin | Üç örnek hedefi; zaman çizelgesinde en uzun iş. V3 koşuları arka planda çalışırken kurulum yapılabilir; Ö3 en geç başlarsa makale gecikir |
| 3 | **(E) S2 (SFRC deney karşılaştırması)** — kiriş deneyi bulunamadı; **yayımlı veri ile yap** | Ana metin (kısa bir tablo) veya ek materyal | lif σ–w modelinin gerçek doğrulaması bu; K1–K5 yalnız kodlama. Doz/fR/kiriş yanıtı birlikte raporlanan yayımlı SFRC + donatı kirişleri (çizgi kiriş deneyleri; birkaç kiriş yeter) ile φ'siz Mn ve Vn tahmininin sapması (ortalama, CoV). Kiriş deneyi bulunmazsa: "yaklaşık %X'e kadar sapma" yazılamaz, sınırlama cümlesi şart |
| 4 | **(B) ACI 6.2.6 O/S eşik testi** | Ek materyal | P ve F0'ın 6.2.6 payı yalnız %1,5–2; ETABS O/S işaretlemedi, oran eşleşti (12/12). ×1,03 / ×1,05 testi yeni bilgi vermez, ama 2 ETABS koşusu; yük çarpanı öz ağırlığı da ölçekleyecek şekilde program tanımıyla eşlenmeli |
| 5 | **(A) Sehim bacağı (ETABS EDB)** | Ek materyal, **isteğe bağlı** | ETABS'te I33 = Ie/Ig ile elastik çözüm zaten ETABS = FEM (0,0000); yeni bilgi vermez. Riskli kısım Ie (ACI 24.2.3.5) ve yük modeli (2δD + δL, ξ), ki ETABS bunları hesaplamaz. Daha ucuz ve daha bilgilendirici alternatif: **Ie ve δ'nın bağımsız çalışma kitabında yeniden hesabı** (P ve F0 en kritik kiriş grubu; plan §5'in son maddesi), ETABS koşusu olmadan |

**Sehim bacağı yapılmazsa önerilen cümleler:**
- Ana metin/ek materyal: "Serviceability deflection (ℓ/480, ACI 6.4.2 patterned live load, envelope effective moment of inertia Ie from ACI 24.2.3.5) was evaluated within the optimisation program only. It was not re-analysed in ETABS; the elastic frame forces on which it relies were verified against ETABS (Section X), whereas the Ie and the load-duration assumptions (2δD + δL) were not independently verified. The deflection ratios of the reported designs (P: 0.70; F0: 0.98) are therefore stated under the stated deflection model and may change with other long-term, shrinkage or cracking assumptions."
- Ayrıca: "F0'ın ℓ/480 payı yalnız %1,5; 'F0 sehim sınırını sağlar' yazılamaz."

---

## 7. Makaleye girmeden önce kesinlikle düzeltilmesi gerekenler

1. **K5 / Maliyet sayfası (AGENTS kural 2 ve IA 1.1):** "Kolon donatı + etriye" satırı `=97989.55-(50673.05+13172.43)` (elle yazılmış sayılı formül; P örneği 34 144 TL ≈ toplam maliyetin %14,4'ü) PROGRAM etiketli ve program toplamından çıkarma ile elde ediliyor. Bu, K5'in "bağımsız maliyet farkı ≤ %0,5" iddiasını kısmen döngüsel yapıyor (program toplamının %14'ü dışarıdan alınıyor). Düzeltme: (a) kolon donatı ve etriye için Miktar × Birim fiyat formülü yazın (kolon donatı kg zaten program çıktısı olarak mevcutsa Girdi sayfasına etiketli yerleştirin) veya (b) K5'in adını "kiriş ve kolon beton + kalıp + kiriş donatı + lif" kalemleri olarak daraltın ve kolon donatısını "yeniden hesaplanmadı" yazın. İkisi arasında (b) kabul edilebilir.
2. **K1–K5 dili:** "GEÇTİ" + "BAĞIMSIZ-HESAP" → "uygulama bağımsız yeniden hesap tutarlı"; K2 ve K4'ün yapı gereği ~1,0 / boşluk bilgisi olmadığını (sürekli As) §9.3 notlarına ekleyin. K2'nin +0,0005 toleransı sonradan eklendi (F0Y 1,0001) — belirtin.
3. **§8 ve §9 çelişkisi:** §8'de "3,3–4,0 kat" (Av,min'e göre) hâlâ duruyor; düzeltme yalnız §9.3 notunda. §8'in kendisini düzeltin (ya da "§9.3'te düzeltildi" göndermesi koyun); aksi halde iki sayı dolaşır.
4. **Y90 B_S1 "KISMEN" durumu:** §8 V3-5 satırını "KAPANDI (tanım farkı; §9.2)" olarak güncelleyin, B1 kapısında ham oran yerine **eksenel dahil** program değerini (711,1 / 699,0) kullanın ve `*_axialadj` sütunlarını silin/tanımlayın (§3.1).
5. **Kesme formülünün kaynak sınırı:** Eq. 7.7-4 "kayma donatısız" üyeler için; ΔVF'nin etriyeli kirişte Vs'ye eklenmesi için MC2010/Bulletin 66'daki ilgili maddeyi (lif + kayma donatısı süperpozisyonu) bulun ve kanıt tablosuna (A54 yanına) işleyin; bulunamazsa makalede "yazarların eklemeli uyarlaması" denmeli. Kanıt, taslak Bulletin 56'ya dayanıyor; nihai Bulletin 66 ile karşılaştırma yapılmadı.
6. **fR verisi:** Kaynak sayfadaki "dos/fL" başlığı (5; 5,5; 5,8) tanımsız. Bu değerlerin tedarikçinin **tahmin/tasarım tablosu mu, EN 14651 deneyi mi, ortalama mı, karakteristik mi** olduğu yazılana kadar fR × 1,0 "karakteristik" kabulünü makalede etiketleyin. Venkateshwaran 2018 (C35) ve tedarikçi tablosu (C30) tutarlı görünüyor (40 kg/m³: 4,89 / 4,7 MPa).
7. **Sınırlama cümleleri:** (i) sürekli As, çubuk seçimi yok; (ii) lcs = y ve εFu uyumsuzluğu; (iii) ACI 26.4.2.2(d): doz < 60 kg/m³; (iv) ACI lif eğilme kredisini tanımaz (R26.4.2.1(a)(11)); (v) ETABS'te model rijit bölge ve uç bölgesi yok: düğümden d kesme ve merkez momentleri muhafazakâr; (vi) maliyetin %14'ü program etiketli (madde 1 sonrası).
8. **Tasarım kümesi beyanı:** "Tüm optimum tasarımlar" yerine "altı tasarım (P, F0, F0Z, Y90, Y90n, F0Y)"; F0Y'nin ve Y90n'nin gerekçesi.

## 8. Olumlu bulgular (kayda geçsin)
- Y90 B_S1 0,975 açıklaması doğru ve bağımsız olarak tekrarlanabiliyor (698,97 vs ETABS 699,0).
- ETABS ham desen CSV'si kendi içinde tutarlı (eğim 36/68 + 1,2 sw; dM/dx = ±V).
- Lif kapasite denklemleri kitapta ve kodumda 0,0000 farkla örtüşüyor.
- Lif eğilme ve kesme katkısı bu tasarımlarda küçük ve kesmede neredeyse hiç sınırlayıcı değil; "lifsiz P" ana sonucunun ETABS doğrulaması lif modeline bağımlı değil.
- Düğümden d kritik kesit ve merkez moment (rijit bölge yok) muhafazakâr.
