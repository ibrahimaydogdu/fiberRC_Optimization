# Review Round Ö3 V2f: Bağımsız dış hakem raporu (2026-11-23)

**Rol:** Structures dış hakemi (betonarme/ACI 318, ETABS çapraz doğrulama, optimizasyon). Okunan: V2F_REPORT, V2E_ERRATA, MAX_RULE, GATES_V5_DRAFT, N2_PLAN_v2, Review_Round_Ex3_V2e_dis. ETABS çalıştırılmadı, ham CSV açılmadı, dışarıya veri gönderilmedi; yalnız rapor sayıları ve kendi aritmetiğim. Etiketler: ETABS-DOĞRUDAN / FEM / HESAP / ÇIKARIM (benim) / AÇIK.

## 0. Hüküm (tanı ile doğrulama çıkarımı ayrı)

- **Tanı turu (V2f): KABUL.** Errata dürüst; FEM-only ayrıştırmalar (δns, kapasite, Vu, dd) doğru kurgulanmış ve bayrak kapalıyken bit-bit regresyon korunmuş. P75 modeli ETABS Mu çıktısını niceliğe çevirmiş: bu gerçek ilerleme.
- **Doğrulama çıkarımı: hâlâ BÜYÜK REVİZYON** (V2e ile aynı). Kurallar donmadı, N2 koşulmadı, P75 mekanizması AÇIK, kapasite farkının nedeni AÇIK, n1/mid ayar verisi, lifli kesit ETABS'te yok. Bu turdan "doğrulandı" çıkmaz; rapor da böyle diyor, katılıyorum.

## 1. Önem sıralı riskler

1. **P75 mekanizması AÇIK ve fiziksel üst sınırı aşıyor (en yüksek).** p = 1,0'da Mu = 159,0 > 2^8 üst sınırı 106,08 (+%50). Aynı faktörlü yüklerin hiçbir deseni bunu üretemez. Bu, ETABS PatLLF mekanizmasının ACI desen kümesinin dışında bir hesap olduğu anlamına gelir (ÇIKARIM); "ETABS yanlış" demek değildir ama max kuralı, bilinmeyen/fiziksel olmayabilecek bir talebe donatı eklemeyi kurumsallaştırır.
2. **Seçim yanlılığı (winner's curse).** Optimizasyon, programın kısıtını en az muhafazakâr olduğu yerde sınırdan geçirir; tam bu noktalar programın ETABS'ten saptığı yerler olur. N2'nin elle seçilmiş 7 tasarımı bu etkiyi taşımaz. Belirleyici sınav, dondurulmuş DLL ile koşulmuş **gerçek optimumların** ETABS'teki kapıları (V3/pilot).
3. **Kural-zinciri kayması sürüyor.** Bayrak kararları (δns, dd), gate betiği ve DLL SHA'sı donmadan N2 koşulursa her değişiklik N2'yi yakar.
4. **İki zıt işaretli sapma birbirini götürebilir** (muafiyetli: talep −%2,3…6,5, kapasite +%2,3…6,9 → 0,993). A sütununda CD3 "geçti" eşleşme kanıtı değildir; ER #11 bunu zaten söylüyor, kapı tasarımı buna göre ağırlıklandırılmalı (aşağıda 4).
5. **max kuralının ETABS yeniden kontrolü büyük ölçüde totolojik** (aşağıda 2).
6. **P75 modelinin kanıt gücü sınırlı:** tek tasarım (n1), tek kiriş seti; 2 parametre 3 noktadan uydurulmuş; 4 "tutan tahminden" yalnız 0,48 bilgilendirici (0,35/0,40/0,42 "değişmez" tahminleri eşik altında zayıf test).
7. Lifli kesit ETABS'te yok; ETABS sürümü (22.6.0.4035) dışında genellenemez.

## 2. Sorulara yanıtlar

### (1) δns bayrağı, dd varyantı, iki sütunlu kapı

- **δns (`NoNonSwayExemption`):** DLL'e **çalışma-zamanı bayrağı olarak girsin, varsayılan KAPALI (ACI 6.2.5 muafiyeti uygulanır).** Kalıcı hizalama yok (ACI'den sapma, tasarım uzayını gereksiz daraltır). Maliyet etkisi küçük (8/10 aynı; 2/10 +%2,2–2,5; 16 yerel inişte değişmedi) ama bu **kampanya optimumu için kanıt değildir** (yerel iniş tek-değişken azaltma, global optimum değil; kampanya bayrakla koşulmadı: rapor bunu doğru yazıyor). Öneri: kampanya muafiyetli koşulsun; **her nihai optimum için bayrak açık tek-FE yeniden değerlendirmesi** (ucuz, FEM-only) zorunlu rapor olsun. Bayrak açıkta kolon D/C > 1 çıkan optimum varsa bu bir bulgudur (ek materyal), bayrak açık kısa yerel onarım isteğe bağlı. Kampanyayı bayrak açık yeniden koşmak ancak nihai optimumların ETABS'te kolon D/C > 1 vermesi hâlinde gerekir.
- **dd (F642 df ∪ dd):** **girsin.** ACI 6.4.1'in ilk seçeneği, maliyet +%0,02–0,03, M3(+) ve T kapsamasını 1,000'e getiriyor, kapalı = T2 20/20. İki koşul: (i) gravite kombinasyonu 23 → 43 FE süresine ne kadar yazdığı ölçülsün (kampanya bütçesi: süre artışı büyükse dd yalnız nihai optimum kontrolü olarak kalır); (ii) bayrak kararı tek DLL'de, bit-bit regresyon (kapalı = T2) yeniden koşulsun. Varsayılanı AÇIK yapmayı öneririm (ACI'nin kendi izinli kümesi; "kapsama" iddiasını dd'siz kuramazsınız), ama bu IA kararı; açık varsayılan ise T2'den farklı yeni bir "T3 referansı" ve yeni SHA gerekir. "ACI 6.4.1/6.4.2 eşdeğerliği" iddiası yine yok (panel-açıklık eşlemesi yorum).
- **İki sütunlu kapı yeterli mi:** yapı doğru ama **yeterli değil**, üç eksik: (a) **hangi hücre karar verir yazılmalı** (tasarım × G/W × P00/P75 × A/B × dd açık/kapalı çoğaldıkça "garden of forking paths"): birincil = B/P00 (kimlik) ve A/P00 (gerçek kullanım); gerisi BİLGİ; (b) **A sütununda CD3 "geçti" kimlik sayılmaz** (iki zıt sapma götürme riski): A için kapı yönlü raporlanır (hangi işaret, kaç satır), eşleşme iddiası yalnız B'den; (c) eşikler (0,95; 1,10) n1/mid gözlemlerinden sonra seçildi (post-hoc), N2'de ilk kez sınanır: bunu yazın. Ayrıca V4 kuralı korunmuş: eşik gevşetilmez. Üst bant 1,10, V2e'de gözlenen 1,173 satır maksimumunu kapsamıyor (kritik satır değil); "ETABS D/C ≥ 0,5 × kritik satırlar için ≥ 0,90" yalnız alt taraf, üst taraf için de aynı satırlarda ≤ 1,15 gibi bir BİLGİ sınırı ekleyin.

### (2) P75 raporlaması ve max(program, ETABS) kuralı

**Bulgu (tanı):** ETABS-DOĞRUDAN: Mu(p) = max(M_komb, 48,33 + 110,67 p); eşik p0 ≈ 0,437; p = 1'de 159,0. FEM karşılaştırması: D0 ≈ FEM 1,2D (%0,6 fark: tam eşit değil; ek bir terim ya da farklı istasyon olabilir) ve K ≈ 1,92 × (1,6L pairY1 artışı) = 1,2 × 1,6 × 57,62.
**ÇIKARIM (kanıt değil):** 57,62 zaten 1,6 içerdiği için K, 1,6L'nin kombinasyon çarpanından **iki kez** geçmiş (1,2 × 1,6 × (1,6L)) gibi görünüyor; yani PatLLF desen yükü, birleşik kombinasyon çarpanlarını (1,2 ve/veya 1,6) bir kez daha uyguluyor olabilir. Bunun yönü ("ETABS çift sayıyor") hâlâ yasak; ama **en ucuz belirleyici test** budur: (i) aynı kombinasyonda L çarpanını 1,6 → 1,0 → 0,5 değiştirip K'nın çarpana göre ölçeğini (lineer mi kare mi) okumak; (ii) tek açıklık, elle çözülür basit kiriş modelinde PatLLF = 1 ile ETABS Mu'sunu hesapla karşılaştırmak (model-bağımsız). Gözlem: G02 E21'in p = 1,0 değeri G01 p = 0,5 değeriyle aynı (103,667) → K kombinasyonun canlı yük kümesine/çarpanına bağlı; (i) bunu doğrudan açar. CSI belgelerinin PatLLF tanımı genel düzeyde kontrol edilebilir (proje verisi dışarı gitmeden); rapora yazılsa bile "mekanizma bilindi" yalnız (i) ve (ii) bu tutarlılığı ETABS'te gösterirse ve yalnız bu sürüm için denebilir.

**Makalede nasıl raporlanır:** (a) Ana metinde tek paragraf ve bir tablo satırı: "ETABS'in varsayılan desen yük faktörü (0,75) alt yüz gerekli donatıyı, açık ACI desen kombinasyonlarına göre ≤ %X artırdı; bu artış ETABS'in dahili desen hesabından geliyor ve açık kombinasyon kümesinin üst sınırını (2^8) aştı; nedeni bu çalışmada çözülemedi; sonuçlar PatLLF = 0 (açık desen kombinasyonları) birincil, 0,75 eşlik olarak sunulur." (b) Fiziksel üst sınır karşılaştırması (159,0 vs 106,08) **ek materyalde** ve tek tasarım etiketiyle. (c) "ETABS varsayılanı programa göre %Y fazla donatı ister" biçimi, "program yetersiz" ya da "ETABS hatalı" değil. (d) Birincil sütun seçimi gerekçesi (ACI kirişte %75 tanımlamaz; 6.4.3.3 döşeme kuralı) yazılır; ETABS'in hangi ACI maddesini taklit ettiği iddia edilmez.

**max kuralı yeterli mi:** raporlama/telafi aracı olarak makul, ama şu eksikler var:
1. **ETABS yeniden kontrolü kirişte totolojik.** ETABS kiriş gerekli As ve Av/s'i, sağlanan donatıdan bağımsız hesaplar (kesit, yük, örtü sabit). V5-MAX'te "gerekli ≤ sağlanan" kontrolü `A_max` tanımından zaten sağlanır; bilgi taşımaz. Ancak yeniden kurulan düzen (iki sıra → d değişimi, çubuk sığmaması "YERLEŞMEDİ") kirişte anlamlıdır, ve kolonlar için D/C anlamlıdır. Sonuç tablosunda kirişte "tautoloji; karşılaştırma gerçek bir test değildir" yazılsın.
2. **C_max bir üst sınırdır, optimum değil** (MAX_RULE bunu yazıyor) ve P75 modeli pozitif sapmayı p0 eşiğinden sonra **doğrusal** büyütüyor: ΔC'nin küçük/büyük çıkması ETABS'in hesap biçimini ölçer, tasarımın zayıflığını değil. ΔC raporu yüz bazında ayrıştırma ve "P75 modeline göre tahmin vs ETABS" sütunu içersin.
3. **Kısıtı döngüye almak ayrı bir iştir:** kampanya P75 kısıtıyla optimize edilmedi; makalede "ETABS-telafili tasarım programın optimumunun ETABS-uyumlu karşılığıdır" denmez.
4. Kolonlar kapsam dışı: kolon D/C > 1 bulgu olarak yazılır (kural doğru). Ek: PatLLF kolon tasarımında devrede mi, bayrak açık/kapalı ETABS kolon sonuçları PL 0 ile 0,75 arasında karşılaştırılmadı; tek satırlık kontrol yapın ki "kolon etkilenmedi" ÇIKARIM kalmasın.
5. Kural dondurulmadan önce **bir kuru koşu** (V2d/V2e tasarımlarından birine betik uygula, elle hesapla karşılaştır) yapılsın; betik yazılmadı, kural "yalnız metin".

### (3) Kapasite farkı (1,023–1,069)

- Talep tarafı (δns muafiyeti) kapandı (muafiyetsiz sütun programın talebiyle ETABS PMM değerleri birebir): bu güçlü bir bulgu. Kalan fark **kapasite tarafında, programın D/C'si ETABS'inkinden %2,3–6,9 yüksek** (program kapasitesi daha düşük = **program tarafı muhafazakâr**). Makalede bu yön açık yazılsın: bu farkın program lehine bir gizli güvenlik payı olduğu ve ETABS'e göre optimumu kısıtladığı (maliyeti artırdığı) anlamına gelir, tasarım güvenliği için tehdit değil. Ancak mekanizma bilinmiyor; "kolon kapasitesi ETABS ile doğrulandı" denmez.
- **Aday nedenler (ÇIKARIM, sıralı test önerim):** (i) φ ve eksenel sınır: Pn,max ve 0,8 kuralı, ε_t'ye göre φ geçişi; (ii) basınç donatısı altındaki beton alanının çıkarılması (0,85 f'c As') ve gerilme bloğu; (iii) çubuk yerleşimi ve örtü tanımı (merkeze mi yüze mi, etriye/boyuna sırası, 10 mm örtü farkı 400–500 mm kolonda birkaç %); (iv) radyal D/C tanımı (O-L/O-C): programın radyal ışını ETABS'inkiyle aynı orijinden mi, düşük eksenel yükte biaksiyel yüzey ayrıklaştırması (ETABS eğri sayısı); (v) ETABS'te 3 hane yuvarlama (üst uç; ratio 0,49'da ≈ %0,1, ihmal edilebilir).
- **Ayırt edici deney:** aynı kolon kesiti için P–M yüzeyinin **üç çapa noktasını** (saf eksenel Po ve Pn,max; saf eğilme Mn; dengeli nokta) ETABS'ten (arayüzden veya Section Designer ile) ve programdan okuyup elle hesapla karşılaştırmak: fark Po'da ise (i)/(ii), Mn'de ise (iii), yalnız biaksiyel eğimde ise (iv). Üç kolon/altı satır, tek tasarım: ölçüm örneği küçük; sonuca "genel" denmez.

### (4) GATES_V5 K1–K7

- **K1 ph/8:** açık kalsın (V2e kararı; açık = T1 20/20). Katılıyorum.
- **K2 δns:** bayrak, varsayılan kapalı, tek DLL (yukarıda). Nihai optimumlara bayrak açık yeniden değerlendirme.
- **K3 T2-1b:** kodlanmasın (iki sütun post-processing). Katılıyorum. Uyarı: V5-KESME B sütunu "formül(ETABS sabitleri, Vu uç) ÷ ETABS" bir **hesaplama tekrar üretimidir, program doğrulaması değildir** (sabitleri ETABS'ten aldınız); makalede "ETABS kesme formülü yeniden üretildi (hata ≤ 1,3e-5)" denir, "program kesme tasarımı ETABS ile doğrulandı" denmez. A sütunu "BİLGİ (beklenen < 1)" de yeterli, ama Av,min üstü dolu satır sayısı düşükse (n1 E21: 9 satır) kapı "BOŞ-GEÇİŞ" yazılmalı; tek grup zarfı yok (E27 yok): grup zarfı karşılaştırmasını N2-F'ye taşıyın.
- **K4 dd:** evet (yukarıda).
- **K5 max kuralı:** metin olarak kabul; kirişte yeniden kontrol totolojik (yukarıda), "V5-MAX" kapısı bunu "BİLGİ" yapmalı, "kapı" değil.
- **K6 2^8:** ek materyal; katılıyorum. Ek: p = 1,0'da ETABS Mu'sunun 2^8'i %50 aşması dikkate alınınca 2^8 de "ETABS'in talebinin üst sınırı" değildir; ek materyalde iki ayrı karşılaştırma (2^8, ETABS PatLLF) ayrı kalsın.
- **K7 SHA:** kampanya DLL'i, EXE, gate betiği, GATES_V5 ve ETABS dörtlüsü: yeterli. Ekleyin: koşu günlüğüne **PatLLF değeri, ETABS kombinasyon sayısı ve combo kümesinin SHA'sı**.
- **Eksik kalemler:** (a) **durdurma/karar ağacı** (N2'de hangi kapı başarısızlığı program değişikliğine, hangisi sınırlamaya yol açar; kaç düzeltmeden sonra N3 ve sayaç) önceden yazılmalı; (b) **P75 için önceden yazılı tahmin kuralı** (aşağıda 5); (c) kapı eşiklerinin kökeni (post-hoc n1/mid); (d) hücre çokluğu için birincil/ikincil ayrımı.

### (5) N2_PLAN_v2 yeterliliği, zamanlama, pilot ve dondurma önşartları

**Yeterlilik:** sınıf yapısı (A1–F), kural gevşetmeme, ELENENLER, dil ("7 tasarım, kapsama") sağlam; **yeterli değil** şu noktalarda:
1. **P75 sınıfı (N2-E) en değerli yer: modelin out-of-sample testi.** Koşudan önce P75 modelini FEM'de (D0 = FEM 1,2D, K = FEM-formülü) her N2-E kirişi için **tahmin olarak yazın** ve ETABS'le karşılaştırın; K'nın geometri/yüke genelleştiği ya da genellemediği ilk kez görünür. Bu olmadan N2-E yalnız "P75 farkı var mı" der.
2. **N2 gerçek optimumları temsil etmez** (risk 2). N2 yalnız kimlik/kapsama; makale iddiası pilot/V3'tedir. N2 sonuçları "ETABS ile doğrulandı" diye değil, "kapı sayıları ve sınırlamalar" olarak.
3. N2-E/F sınıf özellikleri FEM'den okunuyor (iyi), ama E (ii) "marj ≤ 1,10" eşik P75 modelindeki p0 ile ilişkilendirilmeli: eşik altındaki bir kirişte ETABS'te P75 farkı beklenmez; bu da yazılı tahmin olsun.
4. Boş sınıf kuralı (ARANDI, BULUNAMADI) iyi; E/F için örnek sayısını 6 000'e çıkarmak ELENENLER'e yazılsın.
5. Hamming ≥ 4 ve n1–n9 dışlama doğru; N2 koşusundan sonra herhangi bir değişiklik N3 gerektirir (yazılı): kabul.

**Ne zaman başlatılır:** hemen değil. Sıra (benim önerim):
1. IA: K1–K7 kararları, tek DLL (bayrak + dd) ve bit-bit regresyon.
2. `v5_gate_table.py` ve `Ex3PlanN2` **yazılsın ve V2d/V2e/V2f verileri üzerinde kuru koşuda bilinen sayıları yeniden üretsin** (hold-out olmayan veri; betik hatası N2'yi yakmasın).
3. GATES_V5, MAX_RULE ve N2_PLAN_v2 dondurulur; dörtlü SHA basılır; karar ağacı ve P75 tahmin kuralı eklenir.
4. N2 ETABS koşusu (A1, A2, B, C, D, E, F; her biri P00 sonra P75), tek örnek, seri.
5. N2 sonucu program değişikliği gerektirirse N3 (yeni SHA); aksi hâlde **üretim kampanyası** (veya zaten koşulmuşsa gerçek optimumlar) V3'e.

**Pilot (WP-8):** pilot, **dondurulmuş DLL** ile en az 3 gerçek optimum (farklı yöntem/tohum) üzerinde yapılmalı ve **kural değiştirme hakkı olmayan** tek bir tur olmalı (değiştirirse pilot yanar). N2'den önce ya da sonra olması: kampanya DLL'i N2'den sonra değişebiliyorsa, pilot N2'den **sonra** (aksi hâlde yeniden koşu); kampanya zaten donmuş DLL ile koşulmuşsa pilot N2 ile paralel olabilir ama ayrı sıra. Pilotun ETABS kapıları N2 ile aynı V5 kapıları ve aynı eşiklerdir.

**Dondurma önşartları (kontrol listesi):** K1–K7 IA kararı; tek DLL SHA ve regresyon (kapalı = T2); gate betiği ve kuru koşu; GATES_V5 + MAX_RULE + N2_PLAN_v2 SHA; ELENENLER şablonu; karar ağacı ve durdurma kuralı; P75 tahmin kuralı; hücre/birincil kapı tanımı; ETABS sürümü ve PatLLF tanımı pin; IA açık onayı (AGENTS kural 10). Henüz hiçbiri tamamlanmadı.

### (6) Hangi iddialar kurulabilir

**Kurulabilir (etiketli):**
- "ETABS PatLLF > 0'da n1 G01 E21 orta tasarım momentini kombinasyon momentinin üstüne çıkarıyor; Mu(p) = max(M, 48,33 + 110,67 p) 4 ön yazılı tahminden birini (0,48) bilgilendirici olarak tuttu": ETABS-DOĞRUDAN + ÇIKARIM; tek tasarım/kiriş.
- "p = 1,0 Mu'su 2^8 desen üst sınırını %50 aştı": FEM ↔ ETABS-DOĞRUDAN; "ETABS hatalı" yok.
- "δns muafiyeti maliyet etkisi sabit x'te 8/10'da yok, 2/10'da +%2,2–2,5; yerel inişte değişmedi (16 başlangıç, global değil)": FEM.
- "ETABS PMM (P, M) programın kapasitesine verildiğinde program D/C ETABS'inkinin 1,023–1,069 katı (3 kolon/6 satır, tek tasarım); muafiyetsiz kalan fark kapasite tarafında; nedeni AÇIK": ETABS-DOĞRUDAN + FEM.
- "ETABS kesme formülü Av,min üstü n1 E21 9 satırda yeniden üretildi (0,9996–0,9998); Vu(d) ile formül ETABS'in 0,899–0,941'i": HESAP/FEM, grup zarfı yok.
- "dd varyantı M3(+) ve T kapsamasını 1,000'e getirir; sabit x +%0,02–0,03": FEM.
- "max kuralı ve iki maliyetin yazılı tanımı; GATES_V5/N2_v2 taslak": belge.

**Kurulamaz:** "program ETABS ile doğrulandı"; "kolon D/C ETABS ile eşleşti/doğrulandı"; "CD2 çözüldü"; "P75 mekanizması bilindi" (tahmin tutuşu ≠ mekanizma); "ETABS çift sayıyor/yanlış"; "program P75'te güvenli"; "bayrak kampanya maliyetini değiştirmez"; "C_max optimumdur"; "ACI 6.4.1/6.4.2/6.4.3.3 eşdeğerliği"; "max kuralı ACI gereği"; "lifli kesit ETABS ile doğrulandı"; "kurallar donduruldu"; "N2 başladı"; "N2/V3 seti optimumu temsil eder"; genelleştirilmiş eşik/oran (tek tasarım); "ön kayıtlı".

## 3. Net tavsiyeler (sıralı)

1. **P75 tanısını bitirin, üçüncü bir model eklemeden:** L çarpanı 1,6 → 1,0 → 0,5 taraması (K ölçeği) ve tek açıklık elle çözülür modelde PatLLF = 1; sonuç "çarpan çift uygulanıyor" yönündeyse bile makalede yalnız "tutarlı" denir.
2. **Bayraklar:** δns bayrağı (varsayılan kapalı) ve dd (IA kararı; ben açık öneririm) **tek DLL**'e; kapalı = T2 regresyonu; kampanya muafiyetli kalır; nihai optimumlara bayrak açık tek-FE yeniden değerlendirmesi zorunlu rapor.
3. **GATES_V5:** birincil kapı hücrelerini (B/P00 kimlik, A/P00 kullanım) ve karar ağacını yazın; A sütununda CD3 yönlü rapor; K3 sabitleriyle kesmeyi "yeniden üretim" diye adlandırın; V5-MAX'i BİLGİ yapın (kiriş totolojisi); eşiklerin post-hoc kökenini yazın.
4. **MAX_RULE:** C_max "üst sınır/telafi", kirişte yeniden kontrol totolojik uyarısı; kolonlarda PatLLF etkisi tek satırlık kontrol; kuru koşu.
5. **N2_PLAN_v2:** N2-E için P75 tahminini FEM'den yazılı ön tahmin yapın; N2'yi yukarıdaki sırayla (K kararları → betik kuru koşu → dondurma → N2 → [N3] → kampanya/V3) başlatın; pilot dondurulmuş DLL ile ≥ 3 gerçek optimum, kural değiştirme hakkı yok.
6. **Makale:** P75 tek paragraf + tablo satırı; ayrıntı ek materyal; kapasite farkı yönü (program muhafazakâr) açık yazılsın; sınırlamalar bölümü: lifli yok, burulma lifsiz, P75 ve kapasite farkı AÇIK, δns/Vu/sabit farkları, tek ETABS sürümü, n1/mid ayar verisi, N2 kapsama.
7. Errata disiplini: V2e'de 14 düzeltme gerekti; N2 raporundan önce "yapılabilir/yapılamaz" cümleleri ham tablodan elle çapraz kontrol edilsin (otomatik iddia kontrol betiği iyi olur).

**Hükümler:** V2f tanı turu = **KABUL (küçük düzeltme: P75 modelinin kanıt gücü sınırlarının yazılması, V5-MAX totolojisi, kapasite farkı yönü)**; "doğrulama" çıkarımı = **BÜYÜK REVİZYON** (N2 + pilot/V3 sonrası yeniden bakılır).
