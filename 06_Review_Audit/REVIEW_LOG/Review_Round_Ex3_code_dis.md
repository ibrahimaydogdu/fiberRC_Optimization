# Review_Round_Ex3_code_dis.md — Dış hakem: Ö3 FEM kodu, spec v0.5 ve ön kayıt v0.2

**Tarih:** 2026-11-22 · **Rol:** bağımsız dış hakem (Structures tipi dergi bakışı; proje içi kararlara bağlı değil). Aynı oturumda iç Critic raporundan **sonra** yazıldı (`Review_Round_Ex3_code_ic.md`); aşağıda yalnız hakemin kendi gözlemi ve iç rapordan ayrışan/öne çıkan noktalar yer alır, örtüşmeler "(iç C-n ile örtüşür)" ile işaretlidir.
**Kaynak:** `Ex3Model/*.vb`, `Ex3Runner`, `Ex3Model.Tests`, `EX3_SPEC.md` v0.5, `EX3_CAMPAIGN_PREREG.md` v0.2, `Ex3_DESIGN_NOTE.md`, `Ex3_AXES.md`; mevcut ikililerle salt okuma tanı çalıştırmaları (73 test PASS yeniden üretildi; üç sabit x vektörü `--evalonly`). Dosya değiştirilmedi, ETABS kullanılmadı. Tanı değerleri **[ÖN]** etiketlidir, bulgu değildir.

## KARAR: KÜÇÜK-ORTA REVİZYON (yapılan iş savunulabilir; üç yöntem noktası pilot/dondurma ve V1/V2-a öncesi kapanmalı)

Hakem değerlendirmesi: Ö3'ün makaledeki rolü (ikincil, "3B yerçekimi + rüzgâr, deprem yok", N&C ile sayısal kıyas yok) ve yasak iddia listesi doğru kurulmuş; D-9, diyafram, kombinasyonlar ve onay/geri alma etiketleri izlenebilir. Ancak şu hâliyle üç noktada raporlanacak sayılar **modelleme kuralının artefaktı** olabilir: kolon ikinci mertebe zinciri, iki rijitlik rejimi ve süreksiz sway sınıflaması. Bunlar sonuç yazılmadan önce değil, **kural dondurmadan önce** çözülmelidir.

## Numaralı maddeler

### D-1 [YÜKSEK] İki rijitlik rejimi (O-1) ana serinin sonucunu belirliyor; ölçüm dondurmadan sonraya bırakılmış
- Kod: Denk. 1 ve tüm gravite desenleri brüt (1,0 Ig), Denk. 2–4 çatlamış (0,70/0,35). Aynı D ve L için iki farklı moment alanı; zarf iki farklı yapısal modelin birleşimi. Spec bunu açıkça beyan ediyor (olumlu) ve ACI 6.6.3.1 kapsamının birinci mertebe dayanım analizine uygulanıp uygulanmadığının kanıt dosyasında **olmadığını** da yazıyor (dürüst).
- [ÖN] üç tasarımın üçünde rüzgâr bağlayıcı; big tasarımda kolon D/C rüzgârda 0,84, gravitede 0,68. Yani spec'in "rüzgâr büyük olasılık pasif" beklentisi ölçümle çelişiyor ve rejim seçimi doğrudan kolon boyutlarını/kolon fc'sini belirler.
- Spec pilotta "(a) bu rejim, (b) tüm-brüt, (c) tüm-çatlamış" ölçümünü yapıp "kural değiştirmez" diyor; ama dondurma tarihi **pilot başlangıcı** olduğundan ölçüm kararı etkileyemez.
- **Öneri:** ölçüm, FEM-yalnız ve ucuz olduğundan, dondurmadan **önce** 5–10 temsilci tasarımda yapılsın; fark büyükse ana seri tek rejim (hepsi çatlamış; ETABS'te tek model, V2-a da yarıya iner) olarak seçilir, mevcut rejim ek kol olur. Aksi hâlde hakem "sonuç, rejim seçiminin ürünü" diyecektir. (iç C-11 ile örtüşür.)

### D-2 [YÜKSEK] Sway kat işlemi ACI 6.6.4.6 veya ETABS ile eşlenmiyor; "muhafazakâr" nitelemesi kanıtsız
- Kod, Q > 0,05 katta kolon uç momentinin **tamamını** δs ile ve ayrıca δns (muafiyetsiz) ile çarpıyor; gravite kombinasyonları dahil. Bu, M = M_ns + δs·M_s ayrışmasından farklıdır, işaret karşıtı durumda üst sınır bile değildir, ve ACI 6.2.6 (≤ 1,4) oranını δns·δs'ye şişirir (iç C-1 ile örtüşür).
- Bağımsız ek not: ayrışma için bu kodda zaten gerekli veri var — rüzgâr durumu ayrı desen (WX/WY) ve gravite rüzgârsız. M_s ≈ rüzgâr terimi, M_ns ≈ kalan; gravite kombinasyonlarında desen asimetrisinin sway'i küçük ve beyanla bırakılır. Alternatif, daha temiz yol: ACI 6.7 ikinci mertebe elastik analiz (P-Δ; FEM'de `FemPDelta` ve ETABS'te P-Δ seçeneği var) — hem δs'yi hem ETABS eşleme sorununu ortadan kaldırır, fakat FE süresini artırır.
- ETABS tarafı: Ö1 deneyimine göre ETABS δns'yi gravite kombinasyonuna uygular ve P-Δ'lı sway kombinasyonlarında δs = 1 alır; FEM'deki mevcut kural ile V2-a D/C kapısı (CD2 ≥ 0,95) **kural gereği** karşılanamaz (Q > 0,05 katlarda). Karar V1/V2-a'dan önce yazılmalıdır.
- Yasak-iddia riski: "muhafazakâr zarf" ifadesi ölçülmeden makaleye giremez.

### D-3 [YÜKSEK] Amaç/kısıt yüzeyi Q = 0,05'te süreksiz; kampanya bunu bilmeden arıyor
- [ÖN] mid x vektöründe Qy(1) = 0,0509 (sway), Qx(1) = 0,0475; big'de 0,02–0,03; min'de 0,09–0,13. Plausibl bölgenin bir kısmı eşiğin hemen yakınında. Sınıf değişimi δs ve δns muafiyetini birlikte değiştirir.
- ACI'nin kendisi de eşikli olduğundan bu bir hata değil, ama (i) pilot raporu bunu ölçmüyor, (ii) YAKO/BTO/ATO'nun "yakınsama" yorumu süreksiz yüzeyde zayıflar.
- **Öneri:** pilot çıkış kriterlerine sway-kat oranı ve sınıf geçişinde kısıt sıçraması; makalede tek cümle (kısıt yüzeyi süreksizdir; algoritma karşılaştırması yapılmaz).

### D-4 [ORTA-YÜKSEK] Birim testler, güvenilirlik iddiasının taşıdığı yükü taşımıyor
- 73 test geçiyor ve kimi testler gerçekten bağımsız (alan korunumu, rüzgâr tepkileri, I33/I22 = ETABS V0c, sagging işareti). Ancak mutasyon bakışıyla Denk. 1'de 1,6L → 1,4L, Q/δs formülü, sway dalı, kiriş çekme işareti, iki sıralı d kayması, maliyet miktarları, sehim birleşimi ve SHA koruma hatalarının hiçbiri testle yakalanmıyor; T13 ve "Total = parçaların toplamı" testleri kendi çıktısıyla karşılaştırıyor (iç C-3 ile örtüşür).
- Spec/AGENTS "önce doğrulama, sonra yazım" (V0–V5) ilkesinde, "birim testler geçti" bir **kod doğruluğu** kanıtı olarak sunulduğu anda bu boşluk eleştiri konusu olur. Makalede yalnız "ETABS V2-a/V3 kapıları" anılmalı; birim test sayısı kanıt olarak değil, süreç kaydı olarak.

### D-5 [ORTA-YÜKSEK] "Baskın kısıt" ve "rüzgâr bağlayıcı" günlük alanları bilgi taşımıyor
- g8 (kiriş eğilme D/C ≤ 1), As D/C = 1 olacak biçimde seçildiğinden her uygun tasarımda −1e−6 ve `Governing` = g8 oluyor ([ÖN] big tasarım); ön kayıtlı "baskın kısıt kimliği" istatistiği boş olur. g8 hariç tanım şart (iç C-4).
- Günlük en iyi **uygun** x'i yazmıyor (iç C-5); bu hâliyle "raporlanan optimum ETABS'te yeniden analiz" kuralı (AGENTS 1) uygulanamaz.
- "Rüzgâr bağlayıcı" kolon ve kiriş için ayrı yazılmalı ([ÖN] kirişlerde `windGoverns = False`, kolonlarda True: kiriş zarfı gravite deseninden, kolon rüzgârdan geliyor).

### D-6 [ORTA] Lifli kol: bilgilendirici mi, ve karşılaştırma neyi ölçüyor?
- Ö1'de lif 173/180 koşuda 0 çıktı; Ö3'te kiriş kesmesi Av,min'le yönetiliyor (kod: Av,min tüm kirişlerde) ve eğilme/sehim lifsiz formülle; lif yalnız Vcf ve kesme tarafında girdiğinden **lif = 0'ın baskın olması beklenir**. Spec bunu biliyor (§8, §11.1 madde 3) ama bilgilendirici olmayabilecek kolu aynı FE bütçesiyle (30 × 3 yöntem × 10 000) çalıştırmayı planlıyor.
- Karıştırıcı faktör: lifli arama uzayı 16 değişkenli ve kopya kodlamalı (2 tip × 6 doz; doz indeksi 0 iken tip anlamsız), lifsiz 12 değişkenli; lifli − lifsiz fark, "lif" etkisi değil **arama uzayının büyümesi** olabilir. Prereg bunu "lif = 0 oranı yüksekse test anlamsız" cümlesiyle kısmen ele alıyor; uzay boyutu karışımı yazılmamış.
- ACI 318-14'ün çelik lifi minimum kesme donatısı yerine saymaya izin verip vermediği (ve bunun Ö3'te Av,min varsayımını değiştirip değiştirmediği) kanıt dosyasında **DOĞRULANAMADI**; hakem bu soruyu soracaktır.
- **Öneri:** pilotta sabit en iyi lifsiz tasarımın üzerine lifli doz taraması (tek tasarım, 12 doz) ile "lif herhangi bir koşulda maliyet düşürüyor mu" ön tarama; sonuç 0 ise lifli kol ek materyale taşınır (çıkış kuralına eklenir, dondurma öncesi).

### D-7 [ORTA] Rüzgâr modeli ve beyanları
- Yalnız rüzgâra bakan yüzde net basınç; emme/arka yüz yok; dış merkezlik/burulma yok; kat-1 payına 0,92 kN/m²'nin 5,25 m'ye uygulanması; N&C yük yolu doğrulanamadı. Hepsi beyan edilmiş ve duyarlılıkta (net basınç, W × 0,5/1,5) listelenmiş; yeterli. **Eksik:** [ÖN] x_min'de Y ötelenme 13,2 mm (14 mm eşiğin %94'ü) → W × 1,5 duyarlılığında g9 eşiği kutu tabanında aşılır; g9 eskalasyon kuralı "herhangi bir tasarım" ifadesi belirsiz (iç C-6/4). Ön kayıt kuralını "uygun tasarımlar" olarak netleştir ve bu ön ölçümü kayda al.
- ±W (iç C-12): yapı ve gruplar simetrik olduğundan zarf aynı olmalı; ek kapsam "etkisiz" çıkacaktır; ölçülene kadar böyle yazılmaz ama tabloya güç katmaz.

### D-8 [ORTA] g10 (donatı sığması) yeni kısıt olarak savunulabilir; ancak
- Etkin d'nin sıra ağırlık merkezinden alınması doğru yön; Ö2'den kasıtlı sapma olarak beyan edilmiş (olumlu). Sınırlar: d için sabit 60 mm merkez (Ø22/25'te 61–62,5), yakınsama bayrağı yok, düğümde çubuk geçişi/kolon donatısı çakışması modellenmedi, iki sıralı dalın hiçbir testi yok, ETABS'te karşılığı yok (sabit örtü). Makalede "kiriş donatı sığması yerleşim kuralı tabanlıdır; ETABS'te iki sıralı d kayması doğrulanmadı" ifadesi şart (iç C-7, C-9/5).

### D-9 [ORTA] İstatistik ve ön kayıt planı
- Plan (30 koşu, Mann–Whitney + Holm = 3 test, sağdan sansürlü +∞, yönlü hipotez yok, 10 000 FE "üst sınır") makul ve Ö1 Faz 3c dersleriyle uyumlu.
- Eksikler: rastgele arama tabanı kodlanmamış (iç C-6/3); dondurma içeriği tanımsız (SHA kümesi, FibreTable verisi, tohumlar); lifli ve lifsiz farklı boyutta olduğundan ortak rastgele sayı/eşli tasarım yok → eşlemesiz Mann–Whitney doğru, ama "aynı tohum" ifadesi eşleme anlamına gelmemeli (spec/prereg bunu yazmalı).
- W-8 ve §9 tutarsızlıkları (iç C-6/1–2) hakemin "belge sürümleri birbirini tutmuyor" eleştirisini davet eder.

### D-10 [ORTA] ETABS V1/V2-a planında kapanması gereken eşlemeler (iç C-9 ile örtüşür; hakem sırası)
1. δs/δns/P-Δ davranışı (D-2). 2. ETABS tasarım tercihleri ve çerçeve tipi (Bölüm 18 tetiklenmemeli). 3. İki model ve kombinasyon–model ataması. 4. J çarpanı. 5. İki sıralı g10 dalı ETABS'siz. 6. Kiriş çekme (PCR-24) ETABS'te yok. 7. Temsilci tasarımlar: kolon sway/non-sway her iki sınıftan, tek sıralı kirişler. Eksik kalan bu eşlemelerle V2-a "kapı geçti" demek yanıltıcı olur.

### D-11 [DÜŞÜK] Dil ve yasak iddia
- "Muhafazakâr zarf" (D-2), "rüzgâr pasif" beklentisi (D-1), "Ö2 yaklaşımı aynen" (iç C-1) düzeltilmeli. "ACI uyumlu", "N&C ile aynı", maliyet kıyası yasakları doğru; "birim testler geçti" kanıt değil süreç kaydı (D-4).
- Spec adlandırma: sehim = g5, ötelenme = g9; metinlerde karıştırılmasın.

## Bu turda hakemin onayladığı (olumlu) noktalar
Alan korunumu ve yük yolu D-9 (A) kodu spec ile birebir; eksen/yönelim tablosu ETABS V0c ile tutarlı; tributary rüzgâr toplamları; e_min eksen başına ayrı; çekme dalının varlığı; kombinasyon sayıları (23 + 6); program/DLL SHA'ları kayıtla eşit; Ö3'ün rolü ve yasak listesi; sansürlü sıralama planı; çıkış kuralı (kutu fizibilitesi / 6 hafta).

## Öncelikli eylemler (hakem sırası)
1. D-1 ölçüm (dondurma öncesi) + rejim kararı. 2. D-2 sway kuralı + ETABS eşleme kararı. 3. D-4 test kapsamı. 4. D-5 günlük (bestFeasibleX, g8 hariç baskın kısıt, rüzgâr bağlayıcı kolon/kiriş ayrı). 5. D-6 lifli ön tarama + uzay boyutu karışımı. 6. Prereg düzeltmeleri (W-8, §9 (vi)–(viii), g9 kuralı, rastgele taban, dondurma içeriği). 7. D-3, D-7, D-8, D-10 betimsel/ek.

## Sınırlar
Bu tur kod okuması ve üç sabit x ile tanı çalıştırmasıdır; optimizasyon sonucu veya ETABS verisi yoktur. Donmuş çekirdek (`ColCurve`, `AciBeam`, `Optimizers`, `FibreTable`) doğru kabul edildi; ayrıca denetlenmedi. N&C ve ACI madde numaralarının bağımsız teyidi bu turda yapılmadı (kanıt dosyasındaki A-satırlarına güvenildi).
