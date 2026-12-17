# 3. Bulgular

[İSKELET. Bu dosyada sayısal bulgu yoktur. Her başlık eklenecek çizelge veya şekli, kaynak dosyasını (proje köküne göre) ve içeriğin metne girmeden önce geçmesi gereken kapıları listeler. [SONUÇ BEKLİYOR] kapılar geçildikten sonra yazılacak cümleyi işaretler. Bu paragraf birleştirmede kaldırılır.]

## 3.1 İstatistiksel işlemler

Gruplar arası karşılaştırma Mann-Whitney U testi (Mann ve Whitney, 1947) ile yapılır; çoklu karşılaştırma Holm yöntemiyle (Holm, 1979) düzeltilir ve etki büyüklüğü olarak Vargha-Delaney A12 (Vargha ve Delaney, 2000) verilir. Farklı algoritmalar ve farklı arama uzayları rastgele sayı akışlarını paylaşmadığından tohuma göre eşleştirilmiş test kullanılmaz. Test ailesi, bir örnekte tek bir karşılaştırma için yapılan karşılaştırmalar kümesidir (örneğin bir yöntemin bir koldaki lifsiz-lifli karşılaştırması); Holm düzeltmesi her aile içinde uygulanır ve aile her çizelgede adlandırılır. Her p değeriyle birlikte yüzde olarak medyan fark verilir. Sonuçlar algoritmaların sıralaması olarak yorumlanmaz.

Her koşu serisi, uygun koşular üzerinden nihai maliyetin en iyi, ortalama, en kötü ve standart sapma değerleriyle ve koşu sayısıyla tanımlanır (Bölüm 2.3.4).

Aramalar bağımsızdır: üç yöntemin sonuçlarının aralığı raporlanır; oturma, yakınsama veya optimumluk iddia edilmez. Ortak başvuru olarak, bir örnek için bu çalışmanın tüm kolları, yöntemleri ve bütçelerinde bulunan en düşük uygun maliyet en iyi bilinen başvuru değeri olarak verilir (etiket: sonradan belirlenmiş; optimum değildir) ve her seri ayrıca bu değerin üzerindeki yüzde olarak ifade edilir. [SONUÇ BEKLİYOR: örnek başına en iyi bilinen maliyet; kaynak: `04_Results/` altındaki koşu dosyaları; V5, Critic, IA kapıları.]

Lif bulgularının okunması. Lifli arama uzayı lifsiz tasarımı (sıfır doz) içerir; bu nedenle lifli senaryodaki bir koşu her lifsiz tasarıma ulaşabilir. İki senaryo arasındaki fark bu yüzden lifin etkisini daha büyük bir uzaydaki arama verimliliğiyle karıştırır (Örnek 3 için 24 yerine 32 değişken) ve bu koşular ikisini ayıramaz. Lifli senaryo koşularında pozitif doz seçen koşu oranı bilgi olarak raporlanır; lifin ekonomik olduğu veya olmadığı yargısı olarak okunmaz. Makalenin sorusu, lifin hangi fiyat ve tasarım koşullarında seçildiğidir.

## 3.2 Örnek 1: iki boyutlu, üç katlı çerçeve

### 3.2.1 Lifsiz tasarımlar

[SONUÇ BEKLİYOR: yöntem başına en iyi lifsiz tasarım (grup başına kesit boyutları, maliyet, TL); Çizelge 7 (kalem bazında maliyet, TL = miktar × birim fiyat, formüllü) ve Çizelge 8 (YAKO, BTO ve ATO için lifsiz ve lifli senaryolarda en iyi, ortalama, en kötü, standart sapma ve uygun koşu sayısı).]

- Çizelge 7 kaynağı: `04_Results/Maliyet_Metraj.xlsx` (formüllü; Örnek 1 için üretilecek) ve `04_Results/ex2_stats_campaign4.md`, `04_Results/ex2_analysis_campaign4.md`.
- Çizelge 8 kaynağı: `04_Results/ex2_stats_campaign4.md`; sehim varsayımına duyarlılık olarak kampanya 1-3: `04_Results/ex2_stats.md`, `ex2_stats_campaign2.md`, `ex2_stats_campaign3.md`.
- Kapılar: Çizelge 8 ve kampanya 1-4'ün birlikte raporlanması için Critic; IA onayı; tasarımların ETABS'te yeniden analizi (Bölüm 3.6).

### 3.2.2 Lifli senaryo (90 TL/kg)

[SONUÇ BEKLİYOR: yöntem başına en iyi lifli tasarım, kiriş grubu başına lif tipi ve dozu; Çizelge 9: 90 TL/kg'da lifsiz ve lifli senaryoların yan yana verilmesi, Mann-Whitney U, Holm düzeltmeli p ve A12 ile.]

- Kaynak: `04_Results/ex2_stats_campaign4.md`, `04_Results/ex2_analysis_campaign4.md` (sehim varsayımı duyarlılığı için §12).
- Lif fiyatı sıfır sonucu ve F0 tasarımı yalnız Ek Materyalde, sehim varsayımı çizelgesiyle birlikte yer alır (IA kararı 2026-11-19; `05_Drafts/SUPPLEMENTARY_INDEX.md` §D).
- Kapılar: S2 (lifli kesit modeli yalnız tek veri kümesiyle karşılaştırıldı, Bölüm 5), lif katkısının bağımsız Excel kontrolü (`04_Results/ex2/v3_etabs/V3_fibre_independent.xlsx`), Critic, IA.

### 3.2.3 Kesit sabitken lif etkisi ve lif fiyatı eşiği

[SONUÇ BEKLİYOR: Çizelge 10: lifin en iyi lifsiz çözümlerin kiriş gruplarına sırayla uygulanması; beton, boyuna donatı, etriye, kalıp ve lif maliyetindeki değişim, kalem kalem (TL). Şekil 6: kesite göre lif birim fiyatı eşiği.]

- Kaynak: `04_Results/fibre_breakeven/fibre_breakeven.md`, `fibre_breakeven.csv`; `04_Results/ex2/analysis4/`; `04_Results/ex2_analysis_campaign4.md`.
- Kapılar: Critic. Eşik, hesabın alt sınırı olarak verilir; kanıtlanmış sınır olarak verilmez.

![Örnek 1 için kesit sabitken kesite göre lif birim fiyat eşiği (TL/kg). *Yalnız şablon; veri çizilmemiştir.*](figures/Fig06_fibre_threshold_TEMPLATE_TR.png)

## 3.3 Örnek 2: üç boyutlu, iki katlı çerçeve

[SONUÇ BEKLİYOR, henüz koşulmamış bir kampanyaya bağlı: Çizelge 11 (en iyi tasarımlar ve kalem bazında maliyet, TL) ve Çizelge 12 (YAKO, BTO ve ATO için lifsiz ve lifli senaryolarda koşu istatistikleri; BTO ve ATO için tüm-boyut hamle).]

- Kaynak: `04_Results/ex3/` altındaki Örnek 2 kampanya dosyaları. İskelet yazıldığında kampanya koşulmamıştı; kurallar `03_Code_Execution/EX3_CAMPAIGN_PREREG.md` dosyasındadır. `04_Results/ex3/` altındaki mevcut dosyalar (v0a-v0d, v2a-v2f, v3a) kod ve ETABS yeniden analiz kayıtlarıdır, kampanya sonucu değildir.
- Kapılar: ön kayıtlı kampanya kurallarının dondurulması (dondurma tarihi ön kayıtta açıktır), V3 ETABS (`04_Results/ex3/v3a/V3A_REPORT.md`, kapı planı donmuş), Critic, IA.
- Kampanya gönderimden önce tamamlanmazsa bu alt bölüm model tanımına ve yeniden analiz kayıtlarına indirgenir, makalenin optimizasyon iddiası Örnek 1 ve 3 ile sınırlanır. (IA kararı 2026-12-01: kabul edildi.)

## 3.4 Örnek 3: üç boyutlu, dört katlı konut çerçevesi

### 3.4.1 Koşu kolları

[SONUÇ BEKLİYOR: Çizelge 13: YAKO, BTO ve ATO için lifsiz ve lifli senaryolarda A, C ve ÖT-kutu kollarının 10 000 FE'de, n = 30, nihai maliyet istatistikleri; ilk aşamanın başvurusu olarak eski kol R.]

- Kaynak: `04_Results/ablation_stats.md` (ilk aşama, 1 000 FE), `04_Results/phase2_stats.md` (ikinci aşama, 10 000 FE), `04_Results/phase3_stats.md` (BTO ve ATO tüm-boyut hamle, Bölüm 2).
- Ana seri: A ve C kolları (IA kararı 2026-12-01); ÖT-kutu kolu kontrol kolu, eski düzen kolu R ablasyon koludur.
- Kapılar: Critic, IA. Kollar arası fark ifadeleri yalnız Holm düzeltmeli test sonuçlarına dayanır.

ÖT-kutunun kapsama testi. Ön tasarımın ürettiği kutu, önceki kampanyanın (360 koşu, eski düzen) en iyi uygun çözümlerine karşı sınanmıştır: en iyi 10 ve en iyi 30 çözümün hiçbiri kutunun içinde kalmamıştır (10'da 0 ve 30'da 0); önceden belirlenen eşik 10'da en az 9'dur (protokol 2026-11-02'de donduruldu; test 2026-11-03'te koşuldu). Kutu bu nedenle önceki en iyi çözümlerin bölgesini kapsamaz ve ÖT-kutu kolu, sonuçları kutu tanımına bağlı bir kontrol kolu olarak raporlanır. En iyi 10 veya en iyi 30 önceki çözümden doğrudan kurulan kutular üzerinde (marj -2/+3) yapılan ayrı bir birini-dışarıda-bırak testi 10'da 9 ile 10'da 10 arasında kapsama vermiştir; bu farklı bir kutuyu sınar ve ön tasarım kutusunun testi değildir. (Kaynak: `03_Code_Execution/PREDESIGN_PROTOCOL.md` §5 ve §8; `00_System/HANDOFF.md` madde 71-72; `04_Results/box_coverage_baselineA.txt`.)

### 3.4.2 Bütçe kontrol noktaları

[SONUÇ BEKLİYOR: Şekil 7: kollar için fonksiyon değerlendirme sayısına (ön tasarım FE'si dahil) karşı medyan en iyi maliyet; YAKO ve ATO için 20 000 ve 30 000 FE'de 10 koşuluk kontrol noktaları, 30 koşuluk 10 000 FE serisinden ayrı verilir.]

- Kaynak: `04_Results/phase3/maxfe_decision_20k.txt`, `04_Results/phase3_stats.md` (Bölüm 1), `04_Results/phase2_stats.md`.
- 10 000 FE bütçesi üst sınır olarak belirtilir; makale yakınsama veya yeterlilik noktası belirtmez. Kontrol noktaları (n = 10) ve 10 000 FE serisi (n = 30) aynı panelde yer almaz.
- Kapılar: Critic, IA.

![Örnek 3'te ortanca en iyi maliyetin fonksiyon değerlendirmesi sayısına göre değişimi. (a) 10 000 FD'ye kadar 30 koşu, ön tasarım FD'leri dahil; (b) 10 000, 20 000 ve 30 000 FD'deki 10 koşuluk kontrol noktaları, 30 koşuluk seriden ayrı gösterilir. *Yalnız şablon; veri çizilmemiştir.*](figures/Fig07_cost_vs_FE_TEMPLATE_TR.png)

### 3.4.3 BTO ve ATO hamle kuralı

[SONUÇ BEKLİYOR: Çizelge 14: kol ve senaryo başına BTO ve ATO'nun tüm-boyut (ana seri) ve tek-boyut (sonradan seçilmiş varyant) hamleleri, medyan fark ve Holm düzeltmeli p ile.]

- Kaynak: `04_Results/phase3_stats.md` Bölüm 2; tek-boyut serisi Ek Materyale konur (`05_Drafts/SUPPLEMENTARY_INDEX.md` §G).
- Kapılar: Critic, IA. İki kampanya ikilisinin bit-bit karşılaştırması (`04_Results/regression_dll/`, `04_Results/regression_phase2_phase3/`) yalnız belirli tohumları kapsar (Bölüm 5).

### 3.4.4 Lifsiz ve lifli senaryolar

[SONUÇ BEKLİYOR: Çizelge 15: yöntem ve kol başına lifsiz ve lifli senaryoların nihai maliyet istatistikleri (n = 30), Mann-Whitney U, Holm düzeltmeli p ve A12; lifli senaryoda pozitif lif dozlu koşu sayısı.]

- Kaynak: `04_Results/phase3_stats.md`, `04_Results/phase2_stats.md`. Lif dozu sayısı 2026-12-02'de koşu CSV dosyalarından yeniden sayılmıştır (A, C ve ÖT-kutu kollarında tüm-boyut BTO ve ATO koşuları: 180 koşunun 7'sinde pozitif doz; önceki kayıtla uyumludur; hücre başına sayılar `05_Drafts/Paper1/DUZELTME_KAYDI.md` içindedir); değerler yalnız kapılardan sonra metne girer. Sayı bilgidir, ekonomiye ilişkin bir bulgu değildir. Duyarlılık: `04_Results/phase3/fibre_price0/` ve `04_Results/fibrex0_fullbudget/REPORT.md` (yalnız Ek Materyal).
- Kapılar: S2, Critic, IA. Lifin ekonomikliğine ilişkin cümle yazılmaz.

## 3.5 Örnekler arası lifsiz ve lifli senaryolar

[SONUÇ BEKLİYOR: Çizelge 16: her örnek için en iyi bilinen başvuru (sonradan belirlenmiş etiket), lifsiz ve lifli senaryolarda bulunan en düşük uygun maliyet, kalem bazında maliyet değişimi (beton, boyuna donatı, etriye, kalıp ve lif; TL) ve kullanılan birim fiyatlar. Excel dosyasında her satır bir formüldür.]

- Kaynak: `04_Results/Maliyet_Metraj.xlsx` (formüllü; dosya üretilir ve IA tarafından kontrol edilir, AGENTS kural 2).
- Kapılar: IA'nın Excel kontrolü, V5 kapısı (maliyet çizelgesinin program amaç değeriyle uyumu, ≤ %0,5), Critic.

## 3.6 ETABS'te yeniden analiz

[SONUÇ BEKLİYOR: Çizelge 17: yeniden analiz edilen her tasarım için ETABS talep/kapasite oranları ve donmuş eşiklere göre kapı durumları; her satırın etiketi (PROGRAM, ETABS doğrudan, ETABS lif katkısız, ETABS eşlenmiş, uygulamadan bağımsız). Tam kapı çizelgeleri Ek Materyaldedir (Çizelge S1 ve tasarım listesi).]

- Kaynak, Örnek 3: `04_Results/ex1_v3/O1-*/gate_table.md`, `04_Results/ex1_v3/pcr28/V3_REP_summary.md`, `04_Results/ex1_v3/active_constraints.md`.
- Kaynak, Örnek 1: `04_Results/ex2/v3_etabs/` (dayanım ve sehim bacakları), `03_Code_Execution/EX2_VALIDATION_REPORT.md` §8-§11.
- Kaynak, Örnek 2: `04_Results/ex3/v3a/V3A_REPORT.md`.
- Tasarımlar "ETABS'te yeniden analiz edildi" diye tanımlanır. Başarısız kapı girdileri (Örnek 3: yeniden analiz edilen tüm tasarımlarda V3-B3 ve V3-SCWB) durumlarıyla çizelgede kalır ve Bölüm 4.1'de raporlanır ve Bölüm 5'te açıklanır.
- Kapılar: V3 ETABS, Critic, IA.

## 3.7 Bu bölümün kapı çizelgesi

[İskelet çizelgesi, başlıksız; birleştirmede kaldırılır.]

| Alt bölüm | İçerik | V3 ETABS | S2 | Excel (V5) | Critic | IA |
|:---|:---|:---|:---|:---|:---|:---|
| 3.1 | İstatistiksel işlemler | gerekmez | gerekmez | gerekmez | bekliyor | bekliyor |
| 3.2.1 | Örnek 1 lifsiz tasarımlar | bacak 2026-11-20'de koşuldu, rapor bekliyor | gerekmez | bekliyor | bekliyor | bekliyor |
| 3.2.2 | Örnek 1 lifli tasarımlar | bacak 2026-11-20'de koşuldu, rapor bekliyor | tek veri kümesi karşılaştırması, rapor bekliyor | bekliyor | bekliyor | bekliyor |
| 3.2.3 | Lif etkisi, fiyat eşiği | gerekmez | bekliyor | bekliyor | bekliyor | bekliyor |
| 3.3 | Örnek 2 | kapı planı donmuş, tasarımlar bekliyor | bekliyor | bekliyor | bekliyor | bekliyor |
| 3.4.1 | Örnek 3 kolları | kayıtlar var, kapılar başarısız veya açık (Bölüm 3.6) | gerekmez | bekliyor | bekliyor | bekliyor |
| 3.4.2 | Bütçe kontrol noktaları | gerekmez | gerekmez | gerekmez | bekliyor | bekliyor |
| 3.4.3 | BTO ve ATO hamle kuralı | gerekmez | gerekmez | gerekmez | bekliyor | bekliyor |
| 3.4.4 | Örnek 3 lifsiz ve lifli | kayıtlar var, kapılar başarısız veya açık (Bölüm 3.6) | bekliyor | bekliyor | bekliyor | bekliyor |
| 3.5 | Örnekler arası çizelge | bekliyor | bekliyor | bekliyor | bekliyor | bekliyor |
| 3.6 | ETABS yeniden analiz | sürüyor | gerekmez | gerekmez | bekliyor | bekliyor |
