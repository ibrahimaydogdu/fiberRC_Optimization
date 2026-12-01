# Review_Round_Ex1_open4b_ic.md — iç Critic, dört karar (2026-11-25)

Kapsam: salt-okunur okuma; uygulama, git, DLL/kapı/eşik değişikliği yok. Karar IA'dadır. Etiketler: ÖLÇÜM (rapordan okundu) · ÇIKARIM · DOĞRULANAMADI. Okunan: REGRESSION_REPORT, PREDESIGN_PROTOCOL §10–12, B3_REPORT, SCWB_REPORT, scwb_abs_table, B2b_all_designs, vc_sensitivity, S2_SEARCH_REPORT, S2_AUTHOR_REQUEST_DRAFT, Review_Round_Ex1_open4_ic.md, PCR-28/30 kayıtları, HANDOFF 137–139. `phase3_stats.md`, `Review_Round_Faz3c_*.md` ve `Review_Round_Ex1_open4_dis.md` bu turda yalnız `open4_ic.md` içindeki aktarımlarıyla kullanıldı (kendileri baştan okunmadı); EX1_V3_PLAN okunmadı.

---

## 1. BTO/ATO ana seri

**Tavsiye: (a).** BTO ve ATO ana seri = tüm-boyut; tek-boyut (PCR-12) ek materyalde "post-hoc hamle-kuralı duyarlılık deneyi" etiketiyle. IA'nın §11 ATO kararı geri alınır; §11 silinmez, PREDESIGN_PROTOCOL'e append-only "§13: §11 yürürlükten kalktı (IA, tarih)" notu eklenir.

**Gerekçe.**
- ÖLÇÜM: tüm-boyut tek-boyuttan ucuz: BTO %3,5–11,6 (6/6 hücre Holm p ≈ 3e-10), ATO %0,3–3,6 (5/6 anlamlı; lifsiz C p = 0,395). Tek-boyut kural Faz 1 sonrası "exploitation artar" varsayımıyla eklendi (post-hoc); veri varsayımı çürüttü.
- Seçim kuralı iki yönteme aynı olmalı. (b) altında BTO tüm-boyut / ATO tek-boyut olurdu; ATO seçimi "veri görüldükten sonra" ve hakemlerce sonuca bağlı sayıldı. İki seriyi ana tabloda yan yana vermek (b) algoritma yarışı izlenimi doğurur (AGENTS kural 8: rakip değil doğrulama aracı).
- ATO farkı küçük (%0,3–3,6); tek-boyutu korumanın kazancı yok, savunma maliyeti var.
- Regresyonun etkisi (ÖLÇÜM: 36/36 aynı; BTO/ATO × lifsiz/lifli × A/C/ABC × tohum 1001–1003; referans arşiv Faz 2 CSV'si): (i) Faz 2 ↔ Faz 3 farkı DLL sürümünden değil `--onedim` bayrağından gelir; böylece "tek-boyut ↔ tüm-boyut" kıyası DLL karışıklığından arınır ve tek-boyut ek materyal serisi Faz 3 DLL'iyle yeniden üretilebilir. (ii) Seçim sorununu çözmez: regresyon hangi serinin ana olacağını değil, iki serinin kıyaslanabilirliğini kanıtlar. (iii) Kapsam sınırı: yalnız 3 tohum, phase2_bin yeniden koşulmadı, YAKO ve ETABS yolu yok; "30 koşu bit-bit aynı" yazılamaz. (iv) `--fibrex0` karışıklığı AÇIK: lifli C/ABC için 319 FE fark, x0 maliyeti aynı (1 664 921); yörünge etkisi ölçülmedi, lifli C/ABC BTO/ATO tablosuna dipnot şart.
- Ö1 etkisi: O1-P (1 386 277,29 TL) BTO tüm-boyut A kaynaklı, ana seriyle uyumlu. O1-ACT1 (1 456 817,10) ATO tek-boyut (`phase3/20k/plain_A`; bayrak doğrulanmadı) kaynaklı: ana seri dışında kalır; tabloda kaynak serisi sütunu zorunlu, ACT1 "ek materyal serisi" olarak etiketlenir.

**Ana metin PCR-12 beyanı taslağı (İng., 4 cümle).**
"In the early campaign, the BTO and ATO moves were restricted to a single design variable per move (PCR-12), on the assumption, added after the first-phase results had been seen, that this would favour exploitation. A subsequent all-variable control (180 runs plus the plain-A arm, 10 000 FE each, same pool, penalty and seeds) showed this assumption to be unfounded: all-variable runs were cheaper by 3.5–11.6% (BTO) and 0.3–3.6% (ATO). The main series therefore uses the original all-variable move, chosen after the data were inspected; single-variable results are reported in the Supplementary Material as a post hoc sensitivity analysis. No ranking of the algorithms is claimed, and the 10 000-FE budget is an upper limit, not a convergence point."
(Not: "180 runs plus plain-A arm" sayısı `phase3_stats.md`ten doğrulanıp yazılmadan önce kontrol edilmeli; DOĞRULANAMADI bu turda.)

**Risk.** IA kendi kararını geri alıyor (dürüst kayıt gerekli); Faz 2 lifli/lifsiz kıyası yeniden kurulmalı; ABC kutusu tavanı (ATO ABC medyanı = kutu tabanı) ATO C/ABC yorumunu şişirir.

**IA'nın onaylayacağı cümle.** "BTO ve ATO ana serisi tüm-boyut hamle olsun; §11 ATO kararı yürürlükten kalksın; tek-boyut sonuçlar ek materyalde post-hoc etiketle sunulsun; PCR-12 beyanı ana metne yazılsın."

**Yasak iddialar.** "ATO/BTO tek-boyutta daha iyi/üstündür"; "BTO ATO/YAKO'dan üstündür" (YAKO n = 10 ve 20k–30k, BTO/ATO n = 30 ve 10k, aynı panelde verilmez); "oturma/optimum/MaxFE yeterli"; "tüm 30 koşu bit-bit aynı"; "fibrex0 sonucu etkilemedi"; "lifli pahalı/ekonomik" (lif 173/180 = 0); "exploitation artırır".

---

## 2. O1-ACT1 SCWB (ETABS 1,192; 4 birleşim < 1,20)

**Tavsiye.** Sunumdan ÇIKARILMAZ. KALDI olarak, ETABS mutlak-oran sütunuyla kalır; ana metinde "optimum" sıfatı taşımaz, "program-uygun, ETABS SCWB'de eşik altı" diye etiketlenir. Mutlak ETABS ≥ 1,20 şartı sunum ön koşulu YAPILMAZ.

**Gerekçe.**
- Çıkarmak sonuca bağlı seçimdir (kötü sonuçlu tasarımı atmak); iki hakem turunda bu savunmasız bulundu. ÖLÇÜM: kapı (program/ETABS − 1 ≤ +%2) 21/21'de zaten KALDI; ACT1'i ayıran yalnız mutlak oran (1,192 < 1,20, C104) — bu yönetmelik şartının ETABS'te sağlanmadığı bilgisidir, saklanamaz.
- Ön koşul (mutlak ≥ 1,20) sonradan konan filtredir: 20 tasarım eşik üstünde ama O1-P, L0, F2 yalnız %0,5 (1,206), R02 1,209; ölçüm gürültüsü/eşleme varsayımı ("ETABS ilk = program x", GetLocalAxes ile doğrulanmadı) bu farkı aşabilir. Filtre n = 21 kümesinin "SCWB'yi sağlıyor" okunmasına yol açar; SCWB_REPORT §5 bunu yasaklıyor (havuzda 863 tasarımın yalnız 21'i ETABS'te okundu).
- ACT1'in kaynağı (ATO tek-boyut) karar 1 (a) ile zaten ana seri dışı; çıkarma gerekçesi "seri" olmalı, SCWB olmamalı — ama seri gerekçesi de çıkarmayı gerektirmez: ek materyalde tablo satırı olarak kalır.

**Yazım (seçimin sonuca bağlı olmaması için).** Küme tanımı kuralla: "Sunulan tasarımlar = ETABS'te analiz edilen tüm kayıtlı tasarımlar (kayıtlı 8 + ACT1 + R10 12 hold-out); hiçbiri ETABS sonucu görülerek eklenmedi/çıkarılmadı; 21/21 SCWB kapısında KALDI; ETABS mutlak ΣMnc/ΣMnb ≥ 1,20 olan 20, 1,192 olan 1." Küme ETABS okumasından önce mi donduruldu: DOĞRULANAMADI (`scwb_abs_table` yeniden okuma, "yeni ölçüm değildir"); bu belirsizlik metne yazılır, "önceden donduruldu" denmez. R10 hold-out'un ETABS'te ikinci bir bağımsız kümesi olduğu belirtilir. ×1,04 çevrimdışı duyarlılığı (en ucuz kalan +%0,59 lifsiz / +%0,00 lifli, yalnız kayıtlı havuz) ek materyalde.

**Risk.** Hakem "ACT1 yönetmeliği sağlamıyor, neden sunuldu" diyebilir: cevap küme kuralı ve açık KALDI. Eşik %4'e çekilemez/tolerans yok (PCR-30 askıda).

**IA'nın onaylayacağı cümle.** "ACT1 sunumda KALDI satırı olarak kalsın (ETABS 1,192, 4 birleşim); sunum kümesi ETABS'te analiz edilen tüm tasarımlardır, mutlak ≥ 1,20 ön koşul olmasın; ACT1 ek materyal ATO tek-boyut serisi olarak etiketlensin."

**Yasak iddialar.** "SCWB sağlandı/doğrulandı"; "sunulan optimumlar ETABS'te SCWB'yi sağlıyor"; "fark gürültüdür"; "toleransla kapanır"; "tolerans maliyeti %X"; "ACT1 hatalı seçildi" (nedeni ölçülmedi); "n = 21 havuzu temsil eder".

---

## 3. PCR-28b (Vc = 0 kararının E412 türüne genişletilmesi)

**Önce adlandırma çakışması (ÖLÇÜM):** PCR-28 kaydında 28b/28c/28d zaten tanımlı ve "kodlanmadı/değişiklik önerilmez, makale beyanı" kararıyla anılıyor (PROGRAM_CHANGE_REQUESTS satır 43); B3_REPORT §5 yeni bir "PCR-28b" yazmış. Tavsiye: yeni öneri **PCR-28e** olarak yeniden adlandırılsın.

**Tavsiye (ayrı ayrı).**
1. **Üretim kuralı: KODLANMASIN.** Sınırlama beyanı yazılır.
2. **Kapı aracı: düzeltilmesin** (pV'yi "sağlanan As"a çevirme). Kapı eşiği ve tanımı donuk; KALDI sonucu görüldükten sonra aracı değiştirmek sonuca bağlı olur. Bunun yerine B3_REPORT (iii) ablasyonu ("sağlanan As: E412 0,971") açıklayıcı varyant olarak, KALDI satırı değişmeden, yan yana raporlanır; "araç farkı, program hatası değil" etiketiyle.
3. **İsteğe bağlı, ucuz:** PCR-28 §10 protokolü zaten 863 tasarımın çevrimdışı yeniden değerlendirmesini kapsıyor; E412 zarfı aynı araçla eklenirse (ETABS'siz, ayrı kopya) etki ölçülür. Kod değişikliği değil, ayrı kopya analizi.

**Gerekçe.**
- ÇIKARIM: etki muhtemelen maliyete yansımaz. ÖLÇÜM: B2b'de ETABS ham gereksinimi sağlanan Av/s'nin %48–81'i (R01 0,8084 en kötü); PCR-30 EK-1: Av/s tol 0,075 → 0 TL maliyet artışı, 3 452 grubun tümünde sargı aralığı ACI üst sınırında (detay belirleyici). E412'de program talebi ETABS'ten %26–41 düşük olsa da sağlanan donatı ETABS gereksiniminin üstünde kalıyor; yani optimumlar değişmesi beklenmez. Bu ÇIKARIM'dır; 863'lük çevrimdışı ölçüm yapılana kadar "etkilenmedi" yazılamaz (§10 iddia sınırı).
- Kampanya yeniden koşusu: gerekmez; karar kuralı §10: etkilenen yok/ihmal → yalnız beyan. Yine de gerekirse kapsam §10'daki kısmi yeniden koşu (A, ABC × lifsiz/lifli × 30 × 10 000 FE) ve YAKO hariç tutulursa BTO+ATO için 240 koşu mertebesi; Faz 3b/3c'nin 240 koşusu "2 gün çok değil" ile geçti (HANDOFF/MEMORY 3k, ≈ 2 gün, ÖLÇÜM değil kayıt). V3 ETABS yeniden koşu süresi/tasarım: DOĞRULANAMADI bu turda. Bu maliyet yalnız ölçüm "en iyiler uygunsuz/sıra kayıyor" derse gündeme gelir.
- Mekanizma kanıt düzeyi zayıf: "hipotez 22 tasarımda uyum, nedensellik değil"; ETABS'in gravite birleşimini tek tek açıp kapatma testi YAPILMADI; ETABS kuralı OAPI'den okunmadı; ACI 318M-14 18.6.5.1/18.6.5.2'nin E412 (daha küçük gravite) birleşimini bağlayıcı kıldığı bu turda doğrulanmadı: DOĞRULANAMADI (A64 satırı yalnız 18.6.5.2'nin eleman bazlı olduğunu kanıtlıyor). Üretim kuralını ETABS davranışına uydurmak, kod okumasıyla değil ETABS uyumuyla gerekçelendirilmiş olur.
- PCR-30 çelişkisi: doğrudan yok (28e tolerans değil, kural değişikliği), ama ilkesel gerilim var: IA PCR-30'u (ETABS-kalibreli tolerans) askıya aldı; 28e kodlanırsa "ETABS'e kalibre" ikinci kapıdan girer ve SCWB/JT için aynı talep gelir. Tutarlılık için ikisi birlikte askıda tutulur.

**Risk.** Hakem "B3 KALDI ve neden bilinmiyor" diyebilir; cevap: mekanizma adayı + detay-sınır koruması (B2b ≤ 0,81) + sınırlama.

**Beyan taslağı (İng.).** "Beam capacity-shear demand was evaluated with a single gravity combination for the Vc = 0 decision (ACI 318M-14 §18.6.5.2); ETABS evaluates it per beam and per gravity combination, and on 68 beams the program demand was 26–41% below the ETABS value for the lighter gravity combination. The provided stirrup area, governed by detailing limits, exceeded the ETABS raw requirement in all analysed designs (ratio ≤ 0.81); the discrepancy was not resolved and is reported as a limitation."

**IA'nın onaylayacağı cümle.** "Yeni öneri PCR-28e adıyla kodlanmasın; kapı aracı ve eşiği değişmesin; E412 etkisi çevrimdışı ayrı kopyada ölçülsün; makalede sınırlama beyanı yazılsın."

**Yasak iddialar.** "ETABS bu kuralı uyguluyor" (kanıtsız); "B3 giderildi/PCR-28 ile kapandı"; "kampanya etkilenmedi" (§10 ölçümü yapılmadan); "kapı 0,971 geçti" (aracı değiştirerek); "Vc katsayısı 0,1661/fyt 413,69 ETABS kuralıdır" (kaynak yok).

---

## 4. S2 (karar tarihi 2026-12-08; bugün 13 gün önce)

**Tavsiye (verim sırasıyla).**
1. **Pająk & Wandzik 2021 PDF'ini IA/ST kurum erişimiyle veya tarayıcıdan elle indirip `Papers/`'a koy (SHA-256 + bayt).** Materials/MDPI açık erişimlidir; engel PMC bot koruması (Claude'un). Bu bir kullanıcı eylemi, 1. gün işi. Ardından Tab.5–7 ve yük aralığı birebir doğrulanır (şimdiki tüm sayılar özetleyici çıktısı, DOĞRULANAMADI).
2. **De Montaignac 2012 (DOI 10.1617/s11527-011-9785-y) kurum erişimiyle elle indir** (7 kiriş + EN 14651; en umut verici, hâlâ ERİŞİLEMEDİ). Aynı gün Cattaneo/Colombo için de dene; hepsi "dene, olmazsa bırak".
3. **Yazar talebi GÖNDERİLSİN, ama daraltılmış:** Pająk & Wandzik (fy, d, yük aralığı, tek tek yük/fR) ve PDF alınamazsa De Montaignac. Buttignol/Nogales kalemleri düşük öncelik: Nogales fc 64–68 MPa (pencere dışı), Buttignol d/fy/fc eksik; ek bir kırmızı değil ama yanıt süresi 14 günde bitmez; taslağın tek mektupta 3 yazarı birleştiren yapısı bölünmeli (her yazara ayrı, yalnız kendi kalemi). 12. gün yanıt bekleme sınırı korunur.
4. Arama turu 2 (Dinh 2010, Ning 2015, Minelli 2014, açık depolar) Claude işi, ancak ASTM C1609 → fR dönüşümü yeni belirsizlik getirir; yalnız duyarlılık.

**Gizlilik.** Taslak okundu (ÖLÇÜM): proje, firma, program adı, bizim sonuçlarımız yok; yalnız fib MC2010 kapsam cümlesi ve talep edilen yayın verileri. Gönder: IA/ST kendi kurumsal adresiyle (adresi Claude eklemez); "sonuçlarımızı paylaşırız" cümlesi kalabilir (taahhüt verir; paylaşılacak olan yalnız yayımlanabilir karşılaştırma). Uygulanan firma/tedarikçi fR verisi (kırmızı bayrak, MEMORY 3c) mektupta ve ekinde kesinlikle geçmez.

**S2 olmadan kurulabilen lif iddiaları (V3 sonrası).**
- "fib MC2010 rijit-plastik gerilme bloğu ve literatürdeki fR1/fR3 ile lif katkısı model-tabanlı hesaplandı; makale tek başına bir deneyle doğrulanmadı." (taslak sınırlama S2_SEARCH_REPORT §5 yeterli).
- Kalite: "FEM↔ETABS V3 ile lifsiz donatı/beton tarafı doğrulandı" (R10, B2b vb.); lif katkısı ETABS'te yoktur (ETABS lif bilmez; F1/F2/R12 satırları lifli-katkısız etiketli).
- Duyarlılık: fiyat (90 TL/kg ÇŞİDB, tezdeki 3,50/4,75 $/kg) ve fR duyarlılığı altında "lifli senaryoda lif kullanılıp kullanılmadığı" gözlemi (173/180 koşuda lif = 0) model+fiyat koşullu bir gözlem olarak. 
- Göreli yönsel kıyas: Pająk Tab.7 doğrulanırsa lif ile Mmax artışı (RC → FRC-RC-1,0 ≈ +%21, doğrulama bekliyor) yalnız "yön ve mertebe" olarak; geri-dönüşümlü lastik lifi, ρ = %0,32, 100×200 mm → Ö1 (çelik lif, kiriş 250 mm genişlik) için temsil gücü düşük.

**Risk.** Structures hakemi lif modelinin doğrulanmamasını ret/büyük revizyon nedeni sayabilir (open4_ic §3). S2'nin kapanma ihtimali düşüktür (tek aday, KISMEN; fy, d eksik); beklenti sınırlama + ek materyal olmalıdır.

**IA'nın onaylayacağı cümle.** "Pająk PDF'i ve De Montaignac DOI'si bu hafta kurum erişimiyle indirilsin; yazar talebi yazar başına ayrı, firma/proje bilgisi içermeyen biçimde IA/ST adresinden gönderilsin; 2026-12-08'de tam girdili C30–C40 çalışma yoksa lif modeli 'deneyle doğrulanmadı' sınırlamasıyla sunulsun."

**Yasak iddialar.** "SFRC modeli doğrulandı/deneyle uyuşuyor"; "lif katkısı X% doğrulandı"; "lifli kiriş ekonomik/pahalı"; "tasarruf %X" (S2 olmadan); Pająk sayılarının "doğrulanmış" olarak kullanılması (PDF okunana kadar); firma/tedarikçi fR verisinin kaynağının ima edilmesi; "lifsiz tasarım fib/ETABS'te lif katkısı içeriyor".

---

## Özet

| Karar | Tavsiye | PCR | Yeni iş |
|---|---|---|---|
| 1 BTO/ATO | (a) ikisi tüm-boyut ana; tek-boyut ek materyal post-hoc | yok; protokol §13 notu | seri sütunu, PCR-12 beyanı, fibrex0 dipnotu |
| 2 ACT1 | kalsın, KALDI + ETABS sütunu; mutlak ≥ 1,20 ön koşul değil | yok | küme kuralı metni |
| 3 PCR-28b→28e | kodlama yok, kapı değişmez, beyan; E412 çevrimdışı ölçüm | 28e kodlanmaz | 863 yeniden değerlendirme (ayrı kopya) |
| 4 S2 | PDF + DOI elle, yazar başına talep, 12. gün sınır | yok | IA/ST eylemi |
