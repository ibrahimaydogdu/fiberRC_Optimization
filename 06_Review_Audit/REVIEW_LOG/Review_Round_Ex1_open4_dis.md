# Dış hakem raporu: Ö1 dört açık madde (2026-11-24)

Rol: Structures bağımsız dış hakemi. Salt okuma; uygulama, git ve ETABS koşusu yok. Karar IA'dadır. Dayanak: `04_Results/ex1_v3/stress_columns/REPORT.md`, `pcr28/PCR28_29a_report.md`, `k1_followup.md`, `EX1_V3_PLAN.md` §3/§12.4, `phase3_stats.md`, `PREDESIGN_PROTOCOL.md` §11, `Review_Round_Faz3c_ic/_dis.md`, `Review_Round_Ex1_v3_stress_dis.md`, `VALIDATION_REPORT.md` S2. `GATES_V3.md` dosyası YOK (kapılar `EX1_V3_PLAN.md` §3'te): DOĞRULANAMADI olarak not edildi. Ham CSV yeniden hesaplanmadı; sayılar proje belgelerinden alındı.

Genel hüküm: dört maddede de tek tutarlı ilke öneriyorum: **kampanya ve kod değişmez; sapma karakterize edilip beyan edilir; "doğrulandı/uyuştu" dili yalnız ölçülen yerde kullanılır.**

---

## 1) V3-B3 KALDI (kapasite kesmesi Av/s, program/ETABS ≥ 0,95; ölçüm 0,52–0,79)

**Neden (belgelenen):** program grup düzeyinde tek ZeroVc kararı veriyordu (ACI 18.6.5.2'de karar kiriş başınadır); ZeroVc=False çıkan gruplarda Vc kredisi verip Av/s'yi minimuma indiriyor, ETABS sarılma bölgesinde Vc vermiyor görünür (ÇIKARIM). PCR-28a ayrı kopyada bunu düzeltti: 863 T=0 tasarımda 2825/3452 grupta Av/s arttı (×3,18'e kadar), aralık, maliyet, T değişmedi, çünkü aralık detay sınırıyla belirleniyor. Ek bileşenler: E412'de program %26–41 düşük, fyt 420 ↔ ETABS ≈ 413,69 eşdeğeri (post-hoc uyum, malzeme okunmadı), Mpr için sağlanan As ↔ ETABS gerekli As (uzlaştırılmadı).
**Önemli:** B3'ün düzeltilmiş değerlendiriciyle ETABS'te yeniden ölçümü (PCR-28e) YAPILMADI; "28a B3'ü kapattı" kanıtsızdır.

**Seçenekler:** (a) yalnız beyan; (b) beyan + tek ETABS yeniden tablosu (28e, tek tasarım, yeni PCR yok); (c) programı ETABS'e uydurma PCR'ı (Vc, fyt, E412 gravite katsayısı).
**Tavsiye: (b).** (c) yapılmaz: ETABS kuralının kaynağı okunmadı, "uydurma" kök nedeni bilmeden kalibrasyondur (ceza yüzeyi değişir, kampanya geçersizleşir). 28a zaten ayrı kopyada ve kayıtlı tasarımlarda etkisiz. Güvenlik göstergesi olarak B3 değil, ETABS-DOĞRUDAN B2b (sağlanan Av/s'ye karşı ETABS gereksinimi ≤ 0,62 raporlandı) kullanılır; B3 farkı "güvenlik detay (min/aralık) kurallarından geliyor, program kesme formülünden değil" diye dürüstçe yazılır (hakem bulgusuyla uyumlu).
**Gerekçe:** kapı eşiği oynatılmaz; ETABS B2b ölçümü doğrudan; program formülü doğrulanmış sayılmaz.
**Riskler:** kayıtlı tasarımlar dışındaki (kampanya içi, 86 uygunsuz son, ara) çözümlerde kesme kısıtı gevşek kalmış olabilir; optimum bölgesi arama yolu etkilenmiş olabilir (28a ile yeniden koşu yapılmadı).
**Makalede raporlama:** Yöntem sınırlaması paragrafı (PCR28 raporu §5 metni) + tablo: B3 aralığı, B2b maks., "program Av/s ETABS gereksinimini sistematik düşük öngörür; sağlanan donatı detay sınırlarıyla belirlenir".
**IA tek cümle:** "B3 KALDI olarak, nedeni ve sınırlamasıyla raporlansın; program değişmesin; tek bir ETABS yeniden tablosu (28e) yalnız karakterizasyon için çalıştırılsın."
**Yasak iddialar:** "kesme tasarımı ETABS ile doğrulandı/uyuştu", "program muhafazakâr", "28a B3'ü giderdi" (28e olmadan), "optimum/kampanya etkilenmedi" (genel), "ETABS fy=60 ksi", "ACI 18.6.5.2'ye tam uyum" (eksenel koşul kodlanmadı).

---

## 2) V3-SCWB: program ΣMnc/ΣMnb ETABS'ten +%2,37…+%3,32 yüksek (R10 12/12, eşik +%2; kampanya genelinde +%1,05…+%2,54)

**Durum:** fark güvensiz yönde ve sistematik; ETABS oranı en az 1,206 (1,2'ye +%0,5); kampanyada program marjı < 0,0125 olan 56, < 0,025 olan 194 tasarım var → ETABS'te < 1,2 çıkabilecek tasarım var (ÇIKARIM, ETABS'te sınanmadı). Kök neden (Mn tanımı, Pu seçimi, φ, doğrultu) AÇIK; ΣMnc/ΣMnb ayrı okuması (test A) yapılmadı.

**Seçenekler:** (a) yalnız beyan; (b) beyan + makalede raporlanan her nihai tasarım için ETABS SCWB oranını ölçüp tabloya koymak (ihlal varsa BULGU); (c) PCR ile program eşiğini ×1,035–1,04'e çekmek.
**Tavsiye: (b), (c) yok.** (c) kök neden bilinmeden güvenlik payı ekler ve kampanyayı yeniden koşturmayı gerektirir; eşik de post-hoc olur. (b) planın zaten öngördüğü yoldur (plan: "geçmezse BULGU, program/kampanya değişmez"). İsteğe bağlı: marjı < 0,025 olan 194 tasarım "ETABS marjı belirsiz" etiketlenir (çevrimdışı, ETABS gerekmez).
**Eşik:** kapı eşiği +%2 AYNEN kalır ve KALDI diye yazılır. Makale kriteri ayrı ve mutlaktır: raporlanan tasarımın **ETABS** SCWB oranı ≥ 1,2 mi? Ölçülen 8/8'de evet (≥ 1,206, plan kaydı); R10 12 tasarım için ETABS mutlak oranı bu incelemede DOĞRULANAMADI (belgede yok).
**Gerekçe:** güvenlik sorusu mutlak ETABS oranıyla cevaplanır, program-ETABS farkıyla değil; fark karakterize edilir.
**Riskler:** dar marjlı başka tasarımlar ETABS'te < 1,2 olabilir; optimum bölgesi kolon/kiriş dengesi iyimser olabilir; kök neden bilinmediğinden gelecekteki örneğe aktarım yok.
**IA tek cümle:** "SCWB, +%2,4–3,3 sistematik güvensiz fark olarak KALDI raporlansın; eşik ve program değişmesin; makalede sunulan her optimum için ETABS SCWB oranı tabloya konsun."
**Yasak iddialar:** "program SCWB'si ETABS ile uyuşuyor", "SCWB tüm optimumlarda sağlandı" (yalnız ETABS ölçülenler için), "fark ihmal edilebilir", "program muhafazakâr".

---

## 3) S2: SFRC deney doğrulaması (fR + fc birlikte kiriş deneyi) bulunamadı

**Mevcut durum (kayıt):** S2 SONUÇSUZ; 2 çalışmadan 12 kiriş, `d` yok, Nogales vd. 9 kiriş modelle 0,60–0,63 (lifsiz kontrol kirişleri de aynı → açık lif modelinden değil, veri tutarsızlığından: statik denge uyuşmuyor). Ö1'de lif nadiren seçiliyor (tüm-boyut lifli 180 koşuda 7).
**Arama stratejisi (proje/kişi/firma adı kullanmadan):** (i) "steel fibre reinforced concrete beams with conventional reinforcement flexural test" × "EN 14651" × "fR1 fR3" × "four-point bending"; (ii) "database" + "RC-SFRC beams" + "flexural design models" (derleme makaleleri ham tablo verir); (iii) fib MC2010 / RILEM TC 162-TDF değerlendirme makaleleri; (iv) açık veri depoları (Zenodo, Mendeley Data, üniversite repoları) ve tez arşivleri; (v) bulunan makalede eksik `d`, Pmax, fR için yazara veri talebi. Türkçe/İspanyolca/Portekizce yayınlar da taranmalı (EN 14651 kullanan bölgesel çalışmalar).
**Genel aramada (tek standart arama, yüzeysel) görülen aday türler (ikincil kaynak; her biri DOĞRULANAMADI, doğrudan makale okunmadı):** Chalmers'ten bir deneysel + FE çalışması (MC2010 hesaplarının muhafazakâr olduğu bildiriliyor), Structural Concrete'te RC-SFRC eğilme için tasarım modeli veritabanı (DOI 10.1002/suco.201800090, yalnız Scribd kopyasıyla görüldü), kesme için 80–93 kirişlik veritabanları (eğilme değil, S2 için doğrudan uygun değil), EN 14651 + MC2010 uygulayan bir IBRACON makalesi. Bu aday listesi bağlanmış alıntı değildir; Literature Analyst PDF + SHA-256 + sayfa ile doğrulamalıdır.
**Kabul edilebilir alternatifler (zayıftan güçlüye değil, kanıt türüne göre):** (A) yayınlanmış veritabanından uygun alt küme (fR1/fR3, fc, d, As, Mexp birlikte olan kirişler; veritabanı kendi hesaplarını yayınlıyorsa model-veri kıyası); (B) yazarlardan ham veri; (C) bağımsız model karşılaştırması: fib MC2010 örnek hesapları / bağımsız kesit-fibre analizi (S1 zaten; bu deney değildir, "uygulama doğrulaması"dır); (D) lifsiz-kontrol olan kiriş serilerinin göreli (lifli/lifsiz) kapasite artışıyla kıyası (mutlak veriden daha az eksik girdi ister). (E) Kendi deneyi: kapsam dışı.
**Makalede lif katkısı dili:** "Lif katkısı, fib MC2010 rijit-plastik σ–w modeline ve bildirilen fR1/fR3 girdilerine göre HESAPLANMIŞTIR; model-deney kıyası (S2) tamamlanmamıştır; ETABS lif katkısını bilmez, bu nedenle lifli kirişlerin kesit kapasitesi bağımsız VB/Python entegrasyonuyla (S1: aynı modeli sınar, modelin kendisini sınamaz) hesaplanmıştır. Sonuçlar model sonucudur ve fR girdisine duyarlıdır (lifsiz ve fR duyarlılığı raporlanır)."
**V3 sonrası S2 olmadan kurulabilecek iddialar:** programın içsel tutarlılığı (S1); lifsiz kısımda ETABS çapraz kontrolü (etiketli, sınırlı kapılar); "bu modelle ve bu girdilerle, bu fiyatta, arama uzayında lifli ek getirisi görülmedi/azdı (7/180)"; yöntem (ön tasarım + metasezgisel) bir çerçeve olarak sunulması; fR/fiyat duyarlılığı. **Kurulamaz:** lifin gerçekte donatıyı azalttığı, lifli tasarımın deneysel güvenliği, lifli/lifsiz ekonomisi, ETABS'in lifli kesiti doğruladığı.
**Tavsiye (tek):** Literature Analyst ile sınırlı bir süre (ör. 1–2 hafta) (A)+(B) denensin; sonuç gelmezse makale lif katkısını "model sonucu" olarak sınırlamayla sunsun ve S2 "gelecek çalışma/sınırlama" olsun; S2'ye bağlı hiçbir bulgu gövdede yazılmasın.
**Riskler:** hakem "lifli hesaplar doğrulanmamış" itirazıyla lif bölümünü ek materyale itebilir; lif seçimi zaten nadir olduğundan Ö1 ana bulguları lifli iddiaya bağlı olmamalı.
**IA tek cümle:** "S2 sınırlı süreyle veritabanı/ham veri yoluyla aranacak; bulunamazsa lif katkısı doğrulanmamış model sonucu olarak sınırlamayla verilecek."
**Yasak iddialar:** "deneysel olarak doğrulandı", "fib MC2010 modeli bu kirişlerle sınandı" (S2 yok), "ETABS lifli kirişi doğruladı", "lif donatı/maliyet azaltır", "lif pahalı/ekonomik", "lifli ≥ lifsiz".

---

## 4) BTO ana seri (tüm-boyut ↔ tek-boyut), ATO ile tutarlılık, PCR-12 beyanı

**Veri:** BTO tüm-boyut tek-boyuttan %3,5–11,6 ucuz (Holm p ~ 3e-10); ATO %0,3–3,6 (5/6 anlamlı, lifsiz C değil; ABC hücreleri kutu tavanıyla şişik). BTO tüm-boyut orijinal BBO tanımına uygun; tek-boyut göç/mutasyonu seyreltiyor. Karıştırıcılar: PCR-13 lifli x0 (363 FE) yalnız bazı lifli hücrelerde; BTO ve ATO lifli C aynı kurulum değil; Faz 2 (a2b418c2) ↔ Faz 3 (c1a95951) DLL farkı, bit-bit regresyon yapılmadı. PCR28 raporuna göre V3'te ETABS'e giden en iyiler (BTO run29, ATO run17) zaten tüm-boyut serilerindendir (kayıt okuması, tek tek dosya DOĞRULANAMADI).

**Seçenekler:** (a) BTO tüm-boyut ana, ATO tek-boyut ana (mevcut §11); (b) ikisi de tüm-boyut ana, tek-boyut ek materyal; (c) iki seri de ana tabloda.
**Tavsiye: (b).** (a) iç tutarlılığı yok: BTO'da zararlı bulunup kaldırıldı, ATO'da "iyi" denip bırakıldı; veri ATO'da da aynı yönü gösterdi (hem iç hem dış hakem bunu sonuca bağlı seçim sayıyor). §11 IA kararı gerçek kullanıcı mesajıyla alınmıştır; geri almak IA'ya aittir ve post-hoc olduğunu dürüstçe kayda geçirmelidir. IA (a)'da ısrar ederse asgari koşul: (c) (iki seri etiketli, seçim gerekçesi "veri görüldükten sonra IA kararı").
**Gerekçe:** orijinal operatör tanımı; V3 doğrulanan tasarımlarla uyum; algoritma karşılaştırması iddiası olmadığından seçim tek ilkeyle ("yöntemler orijinal tanımlarıyla") yapılabilir. YAKO tek-boyut doğasında kalır (açıkça yazılır).
**PCR-12 beyanı (ana metin, 5 cümle, öneri):** (1) Faz 1 sonrası BTO/ATO hamlesi tek boyuta indirildi (PCR-12) "exploitation'ı artırır" varsayımıyla; (2) bu karar post-hoc, Faz 1 gözleminden sonra alındı, ayarlanmış k yok; (3) tüm-boyut kontrolü (BTO, ATO, 30 koşu, 10 000 FE) tek-boyuttan BTO'da %3,5–11,6, ATO'da %0,3–3,6 ucuz sonuç verdi, varsayım doğrulanmadı; (4) bu nedenle ana seri tüm-boyuttur, tek-boyut sonuçlar ek materyaldedir (varyant etiketiyle); (5) ABC kutusu tavan etkisi ve Faz 2/3 arası DLL farkı sınırlamadır.
**Önkoşullar:** Faz 2 ↔ Faz 3 DLL için bit-bit regresyon (`--onedim 1`, ≥ 3 tohum, `--dop 1`); yoksa Faz 2/3 tek-boyut/tüm-boyut karşılaştırması "doğrulanmış" yazılmaz. YAKO 30k (n=10) ile BTO/ATO 10k (n=30) aynı panelde verilmez; bütçe ifadesi "üst sınır, düzleşme/optimum iddiası yok".
**Riskler:** hakem "ATO kararı geri alındı, seçim sonuca bağlı" diyebilir (beyanla azalır); BTO'nun tüm-boyut medyanı en düşük olduğundan "BTO üstün" okuması (yasak).
**IA tek cümle:** "BTO ve ATO ana seride tüm-boyut orijinal tanımla verilsin, tek-boyut (PCR-12) post-hoc beyanla ek materyalde olsun; §11 ATO kararı buna göre geri alınsın."
**Yasak iddialar:** "BTO/ATO/YAKO üstündür", "tek-boyut exploitation artırır" (çürütüldü), "ATO tek-boyut iyi olduğu için seçildi", "optimum/yakınsadı/MaxFE yeterli", "lifli pahalı/ekonomik/≥ lifsiz", "Faz 2 ↔ Faz 3 doğrulanmış karşılaştırma" (regresyon olmadan), YAKO 30k ile 10k aynı panelde.

---

## Genel hüküm
Karar sırası önerisi: (4) ve (2) IA kararı hemen verilebilir (maliyet yok); (1) tek ETABS karakterizasyon koşusu; (3) sınırlı süreli arama. Bu rapor ETABS, kod veya veri çalıştırmamıştır; ham CSV doğrulaması yapılmamıştır.
