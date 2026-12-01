# Dış hakem raporu: Ö1 open4b, dört karar (2026-11-25)

Rol: Structures bağımsız dış hakemi. Salt okuma; uygulama, git, ETABS ve internet yok. Karar IA'dadır. Okunan: `open4/B3_REPORT.md`, `SCWB_REPORT.md`, `scwb_abs_table.md`, `regression_phase2_phase3/REGRESSION_REPORT.md`, `phase3_stats.md`, `PREDESIGN_PROTOCOL.md` §10–12, `Review_Round_Faz3c_dis.md`, `Review_Round_Ex1_open4_dis.md`, `S2_SEARCH_REPORT.md`, `PROJECT_STATE.md`. Ham CSV yeniden hesaplanmadı; sayılar belgelerden. `GATES_V3.md` yok (kapılar `EX1_V3_PLAN.md`): DOĞRULANAMADI. O1-ACT1 tasarımının kampanyadaki kökeni (hangi koşu, hangi DLL) belgelerde yalnız "pcr28 günlüğü": DOĞRULANAMADI.

Ortak ilke: kampanya ve kod değişmez; sapma karakterize edilip beyan edilir; "doğrulandı/uyuştu" yalnız ölçülen yerde; seçim kuralları veri görülmeden yazılır ya da post-hoc diye etiketlenir.

---

## 1) BTO/ATO ana seri

**Tavsiye: (a), yani ikisi de tüm-boyut ana seri; tek-boyut ek materyalde "tek-boyut hamle varyantı (PCR-12), post-hoc" etiketiyle.** (b)'yi önermem.

**Gerekçe:**
- (b) tek ilkeyle savunulamaz: BTO'da "zararlı bulundu, kaldırıldı", ATO'da aynı yönde veri (5/6 Holm anlamlı, %0,3–3,6) görüldükten sonra "iyi ise kalsın" denmiş. Bu, sonuca bağlı seçimdir; §11 dürüst kaydı bunu zaten söylüyor. Makalede "iki seri ana tabloda" bile olsa okuyucu ATO için tek-boyutu varsayılan sanar.
- (a) tek cümleyle savunulur: "yöntemler orijinal operatör tanımlarıyla koşuldu; sapma (PCR-12) ek materyaldedir". Algoritma üstünlüğü iddiası zaten yok; bu nedenle (a) ek maliyet getirmez.
- V3'e giden en iyiler (BTO run29, ATO run17) tüm-boyut serisinden (Faz 3 kaydı; tek tek dosya DOĞRULANAMADI); ana seri tüm-boyut olunca ETABS'e giden tasarımlar ana tabloyla tutarlı olur.
- ATO farkı küçük (lifsiz C anlamsız); bu "tek-boyut yeterli" kanıtı değil, 30 koşuda %0,3 ayırt edecek güç yok.

**Regresyon etkisi (36/36 bit-bit):** Faz 2 ↔ Faz 3 farkı DLL sürümünden değil `--onedim` bayrağından gelir; DLL karıştırıcısı bu 36 noktada (BTO/ATO × lifsiz/lifli × A/C/ABC × tohum 1001–1003) kapandı. Sınırlar, makalede aynen yazılmalı: yalnız 3 tohum; `phase2_bin` yeniden koşulmadı (referans arşiv CSV, `--dop 8`); YAKO ve ETABS yolu kapsam dışı. Bu yüzden "tek-boyut ↔ tüm-boyut farkı yalnız hamle kuralından gelir" yerine "DLL farkı bu 36 noktada sonucu değiştirmedi" yazılır.
**Kapanmayan karıştırıcı (önemli):** `--fibrex0` hücreler arasında tutarsız. Faz 3c ATO lifli C/ABC ve BTO lifli ABC `--fibrex0 1` (363 FE); Faz 3 BTO lifli C `--fibrex0` yok (44 FE). x0 maliyeti aynı (1 664 921) ama arama FE'si 319 az (%3,2); yörünge etkisi ölçülmedi (AÇIK). Lifli/lifsiz karşılaştırması ve lifli hücreler arası karşılaştırma bu farkı sınırlama olarak taşır. Ucuz kapanış: BTO lifli C ve ATO lifli C/ABC için aynı tohumla tam bütçe `--fibrex0 0/1` (regresyon raporundaki AÇIK madde); sonuç gelmeden "fibrex0 etkisiz" yazılmaz.
**Ek not:** ATO ABC medyanı = kutu tabanı (1 424 611; lifsiz ve lifli birebir aynı): ABC kolunda tüm-boyut ↔ tek-boyut farkı (%2,6–3,6) saf operatör etkisi değil, kutu tavanıdır; ana yorum A ve C kollarıyla yapılır.

**Ana metin PCR-12 beyanı (5 cümle, İngilizce, öneri):** (1) After Phase 1, the BTO and ATO moves were restricted to one design variable per move (PCR-12) in the expectation of increased exploitation. (2) This decision was taken after observing Phase 1 results and the step size was not tuned. (3) A later control with all-variable moves (n = 30, 10 000 FE) gave lower median cost than the one-variable moves in all BTO cells (3.5–11.6%) and in all but one ATO cell (0.3–3.6%; fibre-free C not significant), so the expectation was not supported. (4) The main series therefore uses the all-variable moves as in the original operator definitions; one-variable results are reported in the Supplementary Material as a post-hoc variant. (5) Limitations: the ABC box acts as a lower bound in some cells, the Phase 2 and Phase 3 binaries differed (bit-identical on 36 checked runs, seeds 1001–1003), and the fibre-seeded pre-design was not used uniformly across cells.

**Riskler:** IA §11'i geri alır; geri alma kaydı ve gerekçe `PREDESIGN_PROTOCOL.md` §13 olarak eklenmeli (append-only). Faz 2 sayılarına dayanan eski metin/ tablolar etiketlenmeli. YAKO 30k (n = 10) ile BTO/ATO 10k (n = 30) aynı panelde verilmez.
**IA'nın onaylayacağı tek cümle:** "BTO ve ATO ana serisi tüm-boyut hamleli olsun; tek-boyut (PCR-12) sonuçlar ek materyalde post-hoc varyant olarak, 5 cümlelik beyanla birlikte verilsin."
**Yasak iddialar:** "ATO tek-boyut üstündür / yeterlidir"; "BTO/ATO/YAKO'dan üstün"; "yöntemler aynı optimuma yakınsadı / global optimum"; "tüm 30 koşu bit-bit aynı" (yalnız 3 tohum); "fibrex0 sonuçları etkilemedi"; "MaxFE = 10 000 yeterli/düzleşme"; "lifli pahalı/ekonomik" (lif 173/180 = 0).

---

## 2) O1-ACT1 (ETABS SCWB 1,192 < 1,20)

**Tavsiye: sunumdan ÇIKARMA; KALDI sütunuyla kalsın, tek tabloda.** Çıkarmak, kapıyı geçmeyeni gizleyip kalanı "temizlemektir": 21 tasarımın 20'si ≥ 1,20 görünür, oysa gerçek, kapı eşiğiyle ETABS mutlak oranı arasındaki fark sistematik ve güvensiz yöndedir (+%1,05…+%3,32; 21/21 KALDI). ACT1 bu farkın somut kanıtıdır (program 1,212 ≥ 1,2 iken ETABS 1,192, 4 birleşim < 1,20).

**Seçim ölçütü riski:** "ETABS mutlak ≥ 1,20 olanlar sunulur" kuralı veri görüldükten sonra konursa sonuca bağlı seçimdir; ayrıca n = 21 kümeden "optimum" cümlesi kurulamaz. Öneri:
- Sunulacak tasarım kümesi (kayıtlı 8, R10 12, ACT1) ve neden bu kümenin seçildiği (kaynak: kampanya en iyileri + V3 planı) açıkça yazılır; seçim ölçütü "kampanya maliyet sırası, ETABS sonucuna bakılmadan" ise öyle yazılır, değilse "post-hoc" etiketi.
- Tabloya ETABS mutlak oran sütunu + "ETABS ≥ 1,20 (evet/hayır)" + kapı KALDI sütunu girer; ACT1 "hayır" olarak kalır.
- Başlık "optimum" yerine "ETABS'te yeniden analiz edilen tasarımlar" olur; "optimum" yalnız ETABS'te her kapıyı geçen tasarım için (şimdilik yok) kullanılır.
- O1-P, L0, F2 eşiğe %0,5 yakın (1,206); ETABS ΣMnb basınç donatısı/φ/Pu ayrışmadı (DOĞRULANAMADI). Bunlar "sağlandı" değil, "ölçülen ETABS oranı ≥ 1,20, marj dar" diye yazılır.
- ×1,04 duyarlılığı (O1-P elenir; 1 394 414,83 TL, +%0,59) ek materyaldedir; "tolerans maliyeti" diye yazılmaz (yeniden arama yok). Eşik oynatılmaz, kampanya yeniden koşulmaz.
- İsteğe bağlı ve ucuz: ×1,04 sonrası gelen tasarım için tek ETABS koşusu (ETABS mutlak oranı bilinmiyor); IA isterse ayrı karar, bu tur için şart değil.

**Riskler:** hakem "optimumlar kolon-kiriş kuralını sağlamıyor" der; cevap dürüst beyan + mutlak ETABS oranı tablosu. Marjı < 0,025 olan 194 tasarımın ETABS'te < 1,20 olabileceği ÇIKARIMDIR, ölçülmedi.
**IA'nın onaylayacağı tek cümle:** "ACT1 dahil tüm ETABS'te analiz edilen tasarımlar, ETABS mutlak SCWB oranı ve KALDI kapı sütunuyla tek tabloda sunulsun; eşik ve kampanya değişmesin; kümenin seçim ölçütü (ETABS'ten önce/sonra) tabloda açıkça yazılsın."
**Yasak iddialar:** "SCWB doğrulandı / sağlandı"; "20/21 geçti" (kapı 21/21 KALDI; 20/21 yalnız mutlak oran ≥ 1,20); "fark ihmal edilebilir/gürültü"; "program muhafazakâr"; "ETABS ≥ 1,2 tüm havuzda"; "kolon kapasitesi ETABS ile uyuşuyor"; "×1,04 maliyeti %0,59"; "lifli SCWB'de güvenli"; "aktif kısıt 79" (§3 düzeltmesiyle yalnız "en dar marjı SCWB olan 79 tasarım").

---

## 3) PCR-28b (Vc = 0 kararını E412 türüne genişletme)

**Tavsiye: şimdi kodlama YOK, kampanya yeniden koşusu YOK. Sınırlama beyanı + kapı aracının AYRI kopyada düzeltilmesi (ek kapı "B3-v2", eski B3 KALDI satırı değişmez).** Üretim kuralı ve kapı aracı ayrı karar tutulur:
- **Kapı aracı:** Mpr'yi gerekli As yerine sağlanan As'tan kurmak programın kendi tanımına uygunluğu sağlar (O1-P E412 0,735 → 0,971). Bu bir araç tanım düzeltmesidir, eşik (≥ 0,95) donuk kalır; sonuç "B3-v2 (post-hoc araç düzeltmesi)" etiketiyle ek satır olur; B3 KALDI silinmez, "B3 geçti" yazılmaz. Düzeltilen araçla E411/E412 zarfı yeniden ölçülmeden (ETABS'te) bu bir ETABS ölçümü değil çevrimdışı HESAP'tır.
- **Üretim kuralı (28b):** Kanıt çevrimdışı hipotezdir (aynı yazar, el kodu; ETABS'in kuralı OAPI'den okunmadı; "ETABS bu kuralı uyguluyor" doğrulanmadı). Kuralın kampanya optimumlarını etkileyip etkilemediği §10 mantığıyla (863 T = 0 vektör + kayıtlı en iyiler, ETABS yok, ayrı kopya, donuk DLL ile bit-bit regresyon) çevrimdışı ölçülürse karar verilir: en iyiler korunuyor ve kısıt aktifleşmiyorsa yalnız beyan; 28a'da maliyet/T değişmedi, Av/s artışı aralık detay sınırıyla bastırıldığı için (B2b ≤ 0,81) etki küçük beklenir ama bu beklentidir, ölçüm değil. En iyiler uygunsuz çıkarsa kısmi yeniden koşu (A, ABC; lifsiz + lifli; 30 koşu) ayrı IA kararıyla.
- Güvenlik göstergesi B3 değil ETABS-DOĞRUDAN B2b (28/28 GEÇTİ, ≤ 0,81): ana metin bunu kullanır; sınırlama: B2b detay (aralık) sınırından gelir, çap Ø10 iki kollu varsayım, lif ETABS'te yok.

**Riskler:** kuralı koda alıp kalibre etmek (fyt 413,69, Vc 0,1661, gravite) kök neden bilinmeden uydurmadır; kampanyayı geçersiz kılar. Grup düzeyi Vc = 0 zorlaması aşırı muhafazakârdır (%11–56). "28a/28b B3'ü kapattı" kanıtsız: ETABS'te düzeltilmiş değerlendirici ölçülmedi (28e tek tasarım karakterizasyonu isteğe bağlı).
**IA'nın onaylayacağı tek cümle:** "PCR-28b kodlanmasın ve kampanya yeniden koşulmasın; V3-B3 KALDI olarak sınırlama beyanıyla raporlansın; kapı aracı ayrı kopyada sağlanan As ile düzeltilip B3-v2 post-hoc ek satır olarak sunulsun; kayıtlı en iyilerde çevrimdışı yeniden değerlendirme sonucu belirleyici olursa ayrıca karar verilsin."
**Yasak iddialar:** "kesme tasarımı ETABS ile doğrulandı/uyuştu"; "B3 geçti / çözüldü"; "program muhafazakâr"; "ETABS 60 ksi kullanıyor"; "gravite katsayısı farkı sebep" (çürüdü ≤ %0,6); "kampanya/optimumlar etkilenmedi" (ölçülmeden); "ACI 18.6.5.2'ye tam uyum"; "B2b geçti ⇒ ACI kesme kapasitesi yeterli".

---

## 4) S2 (karar günü 2026-12-08)

**Gerçek durum:** C30–C40 penceresinde tek aday Pająk & Wandzik 2021: KISMEN; sayılar özetleyici çıktısı (birebir DOĞRULANMADI); fy ve d YOK; seri ortalaması (bireysel kiriş yok); kiriş 100×200 mm, ρ = %0,32, geri dönüşümlü lastik lif (Ö1 lifi/kesiti değil). De Montaignac (en umut verici, 7 kiriş + EN 14651), Cattaneo, Colombo ERİŞİLEMEDİ. Takvimde gün 4–5 yazar talebi görünüyor; gönderildiği DOĞRULANAMADI (taslak "GÖNDERİLMEDİ").

**Adımlar (tavsiye, sırayla):**
1. IA/ST kurum erişimiyle Pająk PDF (ve A4 De Montaignac, A5, A6) elle indirilir, SHA-256 + bayt ile `Papers/`'a konur (kural 11). Claude Tab.5/6/7 ve §2'yi birebir alıntıyla doğrular.
2. Yazar talebi (Pająk: fy, d, yük aralığı, bireysel sonuçlar; Buttignol: fc, fy, d; Nogales: d) IA onayıyla en geç 2026-11-27'ye kadar gönderilir; talep metni yalnız genel akademik içerik taşır (proje, program, firma, tedarikçi bilgisi YOK). Yanıt sınırı 12. gün (2026-12-05).
3. Veri görülmeden önce kabul bandı donsun: model/deney Mu oranı için bir bant ve "lifsiz kontrol kirişleri de aynı sapmayı gösteriyorsa sapma lif modelinden değil veri/model tabanındandır" kuralı. Nogales'te lifsiz kontroller de 0,60–0,63 çıktığı için (statik denge tutarsızlığı) bu ayrım zorunludur.
4. Kapanış ölçütü (değişmez): ≥ 1 çalışma, C30–C40, fc + fR1/fR3 + As + fy + d + geometri + Mexp tam girdi. Pająk yalnız fy ve d yazardan gelirse ve PDF doğrulanırsa KISMEN kapanır: yalnız lifli/lifsiz **göreli** kapasite artışı (+%21 Mmax, doğrulama bekler) ile yönsel kıyas; mutlak model doğrulaması ve "S2 kapandı" denmez (temsil gücü düşük: geri dönüşümlü lif, ρ ve ölçek farklı).
5. 2026-12-08'de ölçüt sağlanmadıysa S2 "gelecek çalışma/sınırlama" olur; S2'ye bağlı hiçbir bulgu gövdeye girmez. Süre uzatılmaz (post-hoc kovalamaca riski).

**S2 yokken kurulabilecek lif iddiaları:** (i) lif katkısı fib MC2010 rijit-plastik σ–w modeli ve bildirilen fR1/fR3 girdileriyle HESAPLANMIŞTIR (model sonucu); (ii) programın içsel tutarlılığı (S1: aynı modeli sınar, modelin kendisini sınamaz); (iii) lifsiz kısımda ETABS çapraz kontrolü, etiketli ve sınırlı kapılarla; (iv) "bu model, bu girdiler, bu fiyat ve bu arama uzayında lifli ek getirisi görülmedi/nadir (tüm-boyut lifli 180 koşuda 7)", fR ve fiyat duyarlılığıyla birlikte; (v) yöntem (ön tasarım + metasezgisel) çerçevesi; (vi) ETABS'in lif katkısını bilmediği (F1/F2/R12 karşılaştırmaları lif katkısızdır). Sınırlama cümlesi `S2_SEARCH_REPORT.md` §5'teki gibi; "model-based estimates" dili korunur.
**Yapılamaz:** lifin gerçekte donatıyı azalttığı; lifli tasarımın deneysel güvenliği; lifli/lifsiz ekonomisi; fib MC2010 modelinin bu kirişlerle sınandığı; ETABS'in lifli kesiti doğruladığı.
**Riskler:** hakem lifli bölümü ek materyale itebilir; Ö1 ana bulguları lifli iddiaya bağlanmamalı. Pająk sayılarının özetleyiciden gelmesi: doğrulanmadan kıyasa girmez.
**IA'nın onaylayacağı tek cümle:** "S2 2026-12-08'e kadar (yazar talepleri 27 Kasım'a kadar gönderilerek) aranacak; kapanış ölçütü tam girdili ≥ 1 C30–C40 çalışmasıdır; sağlanmazsa lif katkısı doğrulanmamış model sonucu olarak sınırlamayla verilecek ve S2 'gelecek çalışma' olacaktır."
**Yasak iddialar:** "deneysel olarak doğrulandı"; "fib MC2010 modeli sınandı"; "S2 kapandı" (Pająk yalnız göreli ise); "ETABS lifli kirişi doğruladı"; "lif donatı/maliyet azaltır"; "lif pahalı/ekonomik"; "lifli ≥ lifsiz"; yazar yanıtı gelmeden "yazar verisiyle doğrulandı".

---

## Özet tablo
| Karar | Tavsiye | Değişen kod/kampanya |
|---|---|---|
| 1 BTO/ATO | (a) ikisi tüm-boyut ana; tek-boyut ek, post-hoc; 5 cümle beyan; fibrex0 tutarsızlığı sınırlama | yok (yeni koşu isteğe bağlı: fibrex0 yörünge) |
| 2 ACT1 | tabloda kalır, KALDI + ETABS mutlak oran; seçim ölçütü yazılır | yok |
| 3 PCR-28b | kodlama yok; beyan + B3-v2 araç düzeltmesi (ayrı kopya, ek satır); çevrimdışı reeval belirleyici | yok |
| 4 S2 | 12/08 sabit; PDF + yazar talebi 11/27; kabul bandı önceden; sınırlama yedeği | yok |
