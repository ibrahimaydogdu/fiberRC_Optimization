# Review Round Ex1 open4 (iç Critic) — 2026-11-24

Kapsam: Ö1 açık dört madde (B3, SCWB, S2, BTO ana seri). Salt-okunur okuma; uygulama, DLL/kapı/PCR değişikliği ve git yok. Karar IA'dadır. Sayılar kaynaktan doğrulandı; bulunamayan "DOĞRULANAMADI" yazıldı.
Okunan ana kaynaklar: `04_Results/ex1_v3/stress_columns/REPORT.md`, `R10/R10_summary.md`, `pcr28/V3_REP_summary.md`, `pcr28/PCR28_29a_report.md`, `k1_followup.md`, `pcr30/PCR30_ex1_offline_report.md`, `margins`/`active_constraints.md`, `EX1_V3_PLAN.md` §3/§12.4, `Review_Round_Ex1_v3_k2_dis.md`, `01_Literature/S2_CANDIDATES.md`, `SFRC_BEAM_TESTS.md`, `04_Results/phase3_stats.md`, `PREDESIGN_PROTOCOL.md` §11, `PROGRAM_CHANGE_REQUESTS.md` PCR-30, `Review_Round_Faz3c_ic/dis.md`.
Not: `GATES_V3.md` Ö1 için yok (yalnız `04_Results/ex3/v2c_diag/GATES_V3.md`); Ö1 kapı tanımları `EX1_V3_PLAN.md` §3'tedir.

---

## 1. V3-B3 (deprem kapasite kesmesi Av/s, program/ETABS ≥ 0,95)

**Doğrulanan durum.** SC1–SC7: 7/7 KALDI, 0,696–0,712. R10: 12/12 KALDI, 0,525 (R09) – 0,792 (R05). Önceki 8 tasarım (P, F1, P2, Z1, L0, F2, ABC, BTO1D): 8/8 KALDI, min 0,581–0,735. **PCR-28a (kiriş bazlı ZeroVc) + 29a'lı düzeltilmiş DLL ile ETABS'te yeniden koşulan P2/ACT1/Z1/L0 hâlâ KALDI (0,581–0,683; max 3,287–3,504)**: yani grup-ZeroVc kusuru B3'ün tek nedeni değil. Gravite B2b (ETABS ham gereksinim ≤ sağlanan Av/s) SC'de GEÇTİ (SC1 maks 0,5589), R10'da 12/12 GEÇTİ; önceki 5 tasarımda ≤ 0,62. 863 T = 0 tasarımın hiçbirinde T > 0 yok (PCR-28/29a çevrimdışı).

**Neden (kanıt düzeyi).**
- Ölçülen: program kapasite-kesme talebi E412'de ETABS'ten %26–41 düşük (güvensiz yön); ETABS deprem Av/s'i program ZeroVc = False gruplarda Vc = 0 değerine yakın (ÇIKARIM: P Bx_S12 program 0,2334 = Av,min; Vc = 0 olsaydı 0,7785; ETABS 0,7030). Vc = 0 grup/kiriş farkı 28a ile giderildi, B3 kalktı değil → ikinci/üçüncü neden var.
- Aday açıklamalar (hepsi sınanmadı): ETABS'in gravite katsayısı (E412'de (0,9−ez)G ↔ ETABS'in kullandığı), ETABS Mpr'yi gerekli As'tan, programın sağlanan As'tan alması, ℓn/istasyon, fyt 413,69 eşdeğeri (PCR-28c, ETABS malzeme okuması AÇIK), φ.
- **Tanım belirsizliği (DOĞRULANAMADI):** `k1_followup.md` §2 tablosunda grup Av/s ↔ ETABS maks oranları 0,33–0,99 aralığında hesaplanabilirken (örn. 0,2334/0,7030) kapı min'i P için 0,735; kapının min/max'ı hangi eleman/birleşim ve hangi taraf (grup zarfı mı, kiriş mi) ile eşlediği kapı betiğinden doğrulanmadı. `GATE-B` satırlarında programın formül Av/s'si yok; kiriş başına sayım yapılamadı (araç sınırı).
- Güvenlik okuması: kapı, programın **talep formülünü** ETABS gereksinimiyle kıyaslar; sağlanan donatı ETABS gereksinimini aşıyor (B2b ≤ 0,62). Neden: aralık/Av,min detay kuralları baskın (3 452 grubun tamamında sargı aralığı ACI üst sınırında; sağlanan Av/s ≥ gerekli × 1,19). Bu "program formülü doğru" demek değildir; kesme kısıtı bu tasarımlarda bağlayıcı olmadığından görünmez.

**Seçenekler.**
- (a) KALDI olarak raporla, sınırlama + B2b ile tamamla; PCR yok; ucuz teşhis yapılır, sonuç ek materyale.
- (b) Hemen PCR (28b: gravite katsayısı / ETABS kaynak), kampanyayı yeniden koş. Yüksek maliyet, kaynak (ETABS CFD maddesi) AÇIK; B3'ün nedeni bilinmeden kod değiştirmek yeni kusur riski.
- (c) Eşiği gevşet / toleransla "geçir". Reddedilir: PCR-30 kendisi B3 için skaler tolerans uygun değil diyor (1/0,581 = 1,72).

**Hakem tavsiyesi (tek net): (a).** Gerekçe: güvenlik ETABS-doğrudan B2b ile 12 rastgele + 7 zorlama + 8 aday tasarımda gösteriliyor; B3'ün nedeni belirsizken PCR hedefsiz; kampanya/DLL donmuş kalır. PCR yalnız teşhis, ETABS'in daha sıkı gereksinim verdiği ve sağlanan donatının aştığı OLMAYAN bir tasarım bulursa gerekir (şimdiye dek yok).

**Ucuz teşhis (ETABS tek oturum, O1-P; kod/kapı değişmeden, ayrı araç).** 68 kirişin tamamı için tek tabloda: Ve, Vseis/Ve, ZeroVc, programın formül Av/s'si, ETABS gerekli Av/s (E411/E412), Mpr (sağlanan/gerekli As), gravite katsayısı. Sonra çevrimdışı 3 ablasyon: (i) Vc = 0 zorla, (ii) gravite katsayısı 1,2/1,0 yerine (1+ez)/(0,9−ez), (iii) Mpr gerekli As'tan. Hangisi oranı ≥ 0,95'e çeker bakılır; tek bir değişken sonuçlandırırsa PCR taslağı yazılır, IA onayına sunulur. Maliyet: bir oturum + betik.

**Makalede nasıl:** gate tablosunda KALDI satırı ve "ETABS ham gereksinimi ≤ sağlanan donatı (B2b maks 0,56–0,62; n = 68 kiriş/birleşim)" yan yana; sınırlama: "program kapasite-kesme talebi E412'de ETABS'ten %26–41 düşük olabilir; neden kesinleştirilemedi; bu tasarımlarda sağlanan donatı detay kurallarıyla belirlendi."

**Yasak iddialar:** "kapasite kesmesi/B3 doğrulandı", "program kesme formülü ETABS ile uyuşuyor/güvenli", "B3 farkı yalnız ETABS yorum farkı", "ZeroVc düzeltmesi B3'ü çözdü", "kesme kısıtı optimumda aktif/pasif (genel)", "B2b geçti ⇒ tasarım ACI kesme kapasitesi yeterli" (ETABS Vc/fyt sabitleri ve lif ETABS'te yok).

**IA'nın onaylayacağı cümle:** "B3 KALDI olarak, B2b sonucu ve sınırlama beyanıyla raporlansın; PCR açılmasın; O1-P için 68 kirişlik teşhis tablosu ve çevrimdışı ablasyon yapılsın."

**Riskler:** nedeni bilinmeyen güvensiz yön farkı; hakem "kesme kısıtı bağlayıcı olsaydı?" der; R10/SC tasarımları kesme-bağlayıcı bölgeyi sınamıyor (ETABS gerekli oranı ≤ 0,62).

---

## 2. V3-SCWB (ΣMnc/ΣMnb; program ETABS'ten yüksek, eşik +%2)

**Doğrulanan durum.** R10: 12/12 KALDI, program +%2,37 … +%3,32 (R06 maks 3,32; R07 2,88; R05 2,48; R06 min 1,72). Önceki 5 lifsiz tasarım: maks +%2,38…+2,47, min +%1,05…+1,34 (işaret tutarlı, güvensiz yön). 8 tasarımda ETABS mutlak oranı ≥ 1,20 (en küçük 1,206). **R10 tasarımlarında ETABS mutlak oranı: bu kaynaklarda bulunamadı → DOĞRULANAMADI.**
**"Aktif kısıt 79 tasarımda" ifadesi doğrulanamadı.** Kaynaktaki sayılar (863 T = 0 tasarım, program SCWB marjı): < 0,0125: 56; < 0,02: 112; < 0,025: 194; en küçük 0,0003. Bağlayıcı birleşimler çatı (kat 4) birleşimleridir (çatı muafiyeti kaynağı DOĞRULANAMADI). "79" bir eşik/alt kümeden geliyorsa kaynak gösterilsin.

**Neden.** Fark ΣMnc tarafında (ΣMnb elle %0,049 içinde aynı; ×1,2 donatı deneyiyle ima edilen ΣMnc 86/96 satırda aynı). Adaylar (sınanmadı): Pu seçimi (ACI 18.7.3.2 en düşük Mn veren yük), PMM ayrıklaştırması (çatıda Pu küçük, +%3,2–5,1), φ (tek başına açıklamaz), doğrultu eşlemesi. Kesin neden DOĞRULANAMADI.

**Seçenekler.**
- (a) Eşik +%2 donuk; KALDI raporlanır; sınırlama beyanı; ETABS mutlak oranı sütunu eklenir.
- (b) Eşiği +%3,5'a çek / tolerans: yasak (kapıyı geçmek için ayarlamak). PCR-30a SCWB tol = 0,03 önerisi **R10 hold-out'ta çürüdü**: R06 +%3,32 > 0,03. PCR-30 zaten askıda (IA 2026-11-23).
- (c) PCR: ΣMnc'yi ETABS'e kalibre et: yanlılık, kalibrasyon reddedilir (dış hakem k2).
- (d) Nedeni teşhis (Pu/PMM): aynı birleşimde program Pu ↔ ETABS Pu, çatı birleşiminde Mn(P) eğrisi karşılaştırması (ETABS tek oturum, kod yok); sonra gerekirse PCR.
- (e) Duyarlılık: eşik ×1,04 (1,20 → 1,248) ile kayıtlı havuz çevrimdışı yeniden değerlendirilir, "en ucuz kalan" raporlanır (dış hakem önerisi); kampanya yeniden koşulmaz.

**Hakem tavsiyesi (tek net): (a) + (d) + (e).** Eşik değişmez; KALDI açık yazılır; teşhis ucuz; (e) için PCR-30 çevrimdışı tablosu var: SCWB %3 ile lifsiz en ucuz kalan 1 392 240,35 TL (+%0,43, taban 1 386 277,29), lifli kalan en ucuz 0,00 %; ancak "tolerans maliyeti %X" cümlesi yasak (kayıtlı havuz; yeniden arama bilinmez). %3 duyarlılık bandı R06'yı (+%3,32) kapsamadığından duyarlılık %4'e (×1,04) çıkarılmalı.

**Kapı eşiği/PCR/beyan.** Eşik: değişmez. PCR: yalnız teşhis (d) bir mekanizma bulursa. Beyan: "Program ΣMnc/ΣMnb, ETABS'ten sistematik +%1–3,3 yüksektir (güvensiz yön); program-uygun tasarımların SCWB'yi ETABS'te sağladığı genellenemez; ETABS mutlak oranı yalnız sınanan tasarımlarda ≥ 1,206."

**Yasak iddialar:** "SCWB doğrulandı / SCWB'yi sağlayan optimumlar", "fark gürültüdür", "tolerans 0,03 R10'u kapatır", "kolon kapasitesi ETABS ile uyuşuyor", "T-kesit/döşemeli modelde de geçerli" (T-kesit/döşeme yok, SCWB güvensiz yön).

**IA'nın onaylayacağı cümle:** "SCWB eşiği +%2 donuk kalsın, KALDI ve sistematik güvensiz fark beyan edilsin; Pu/PMM teşhisi ve ×1,04 çevrimdışı duyarlılık yapılsın; PCR-30 askıda kalsın."

**Riskler:** havuzda ETABS'te < 1,20 çıkabilecek tasarımlar (program marjı < 0,025: 194) var; ana optimum bunlardan biri olabilir; O1-P ETABS oranı ≥ 1,20 olsa da tek tasarımdır.

---

## 3. S2 (SFRC deneysel doğrulama: EN 14651 fR + silindir fc + eğilme kapasitesi)

**Doğrulanan durum.** `SFRC_BEAM_TESTS.md`: hedef (≥ 3 çalışma, 15–25 kiriş, fc 25–60 MPa) karşılanamadı; tam girdi veren yalnız 2 çalışma / 12 kiriş: Nogales vd. (2025, 9 kiriş, fc 60,6–67,9 MPa; üst sınırın üstünde; kiriş 400×1000×3000, ρ %0,12–0,15, öz ağırlık dahil değil, ft/fy = 1,28 pekleşme) ve Buttignol vd. (2018, 3 kiriş; fR1/fR3 var, **fc ve fy yok**: kullanılamaz, yazarlara başvuru önerilir). Elenenler: Lehmann & Głodkowska (lif 94 kg/m³, kesit yalnız şekilde), Zhi vd. (fR yok). `S2_CANDIDATES.md`: Fall vd. (tek eksenli çekme, EN 14651 yok: uygun değil), Cattaneo vd. (kesme-eğilme, fR1/fR3, okunmadı), Colombo vd. 2023, DOI 10.1002/suco.201800090 (okunmadı). Hiçbirinin tam metni `Evidence/Papers/`'a alınıp fc/fR/kapasite birebir çıkarılmadı: **DOĞRULANAMADI/ERİŞİLEMEDİ.**

**Arama stratejisi.** (i) Yazarlara doğrudan başvuru (Buttignol fc/fy; Cattaneo'dan kiriş + prizma verisi); (ii) Nogales'i fc penceresi dışı + ρ düşük "ek" olarak, program kapsamında kalan yalnız donatılı hibrit 7 kirişle kullan (öz ağırlık ve ft/fy düzeltmesi önceden belirtilerek, ön kayıtlı karşılaştırma); (iii) Cattaneo/Colombo/suco.201800090'ı tam metin okuyup SHA'lı al; (iv) MC2010 kiriş deneyleri veri tabanı/derlemeleri (model-hata istatistiği veren) için ikincil kaynak; (v) fR yerine kiriş-yanındaki 3NB/4NB test sonucu veren çalışma ara kategorisi olarak ayrı etiketle.

**Kabul edilebilir alternatifler.** A) ≥ 2 çalışma ve ≥ 10 kirişte fR1/fR3 + fc + ölçülen Mu: programın SFRC eğilme fonksiyonuyla model-hata dağılımı (ortalama/CV) — "deneysel kıyas". B) Yalnız tek çalışmayla "örnek kıyas" (kuvvetli sınırlama). C) Tekrarlı hesapsal çapraz kontrol: bağımsız MC2010 el hesabı (programdan ayrı), ETABS lifi bilmediğinden bu deneysel doğrulama sayılmaz, ayrı etiket "bağımsız hesap kontrolü".

**Hakem tavsiyesi (tek net):** 2 haftalık sınırlı arama (yazar başvurusu + 3 okunmamış aday), hedefe ulaşılmazsa A'nın mevcut hâli (Nogales hibrit 7 kiriş, kısıtlarıyla) **ek materyalde**, ana metinde "lif katkısı deneyle doğrulanmadı" sınırlaması; S2'yi geçilmiş kapı olarak yazma.

**S2 olmadan V3 sonrası iddia edilebilecek:** (1) lifsiz tasarımlar için, listelenen kapılar kapsamında, ETABS ile yeniden analiz/kimlik testi sonuçları ve KALDI bulguları; (2) lifli tasarımda program-içi hesap (FE ve kod formülü) ve ETABS'in lifi bilmediği (BİLGİ); (3) fiyat/duyarlılık sonuçları, program-içi. İddia edilemez: lif katkısının deneyle uyuştuğu, "lifli tasarım ETABS'te doğrulandı", lifin ekonomik/pahalı olduğu.

**Önerilen sınırlama cümlesi (İngilizce, makale):** "The fibre contribution to flexural capacity (fib Model Code 2010 constitutive law, fR1/fR3 of EN 14651) was implemented in the program and was not validated against an experimental dataset in this study; ETABS does not model the fibre contribution, so the ETABS checks apply to the fibre-free reinforcement only."

**Yasak iddialar:** "lif katkısı deneyle doğrulandı", "model deneylerle uyumlu" (veri 2 çalışma/12 kiriş, fc penceresi dışı), "ETABS lifli tasarımı doğruladı", Buttignol'dan türetilmiş fc.

**IA'nın onaylayacağı cümle:** "S2 için 2 haftalık sınırlı arama yapılsın; sonuç yetersizse makalede lif katkısı deneyle doğrulanmadı sınırlaması yazılsın ve Nogales kıyası ek materyale konsun."

**Riskler:** hakem Structures için SFRC modelinin doğrulanmamasını ret nedeni sayabilir; Nogales'in düşük ρ ve yüksek fc'si programın tasarım rejimini (kiriş 250 mm genişlik, tipik ρ) temsil etmez.

---

## 4. BTO ana seri: tüm-boyut mu, tek-boyut (PCR-12) mu

**Doğrulanan durum (`phase3_stats.md` Bölüm 2; 30/30 koşu, 10 000 FE, uygunsuz 0).** BTO tüm-boyut tek-boyuttan %3,5–11,6 ucuz (lifli A 1 406 575 ↔ 1 590 540; lifsiz A 1 400 709 ↔ 1 503 872; 6/6 hücre Holm m = 12 p ≈ 3,0e-10). ATO tüm-boyut %0,3–3,6 ucuz (5/6 Holm anlamlı; lifsiz C anlamsız, p = 0,395). BTO'nun Faz 2 kötülüğü rho/sınıf türetmesinden değil tek-boyut kuralından. Hem iç Critic (Faz 3c) hem dış hakem (KÜÇÜK REVİZYON) ana seri = tüm-boyut dedi. Ö1'in V3'te doğrulanan en iyi lifsiz tasarımı (O1-P, 1 386 277,29 TL) BTO tüm-boyut A run29'dan; tek-boyut ana seri olursa V3 tasarımı ana serinin dışında kalır. `PREDESIGN_PROTOCOL.md` §11: IA ATO için "tek boyut kalsın" dedi; BTO kapsam dışı, ayrı karar bekliyor.
Eski ek: ATO ACT1 (1 456 817,10) `phase3/20k/plain_A` ATO (tek-boyut seri; bayrak doğrulanmadı) kaynaklıdır: V3 tasarımları iki seriyi karıştırır.

**Seçenekler.** (a) BTO ana = tüm-boyut; tek-boyut ek materyalde post-hoc etiketli. (b) BTO ana = tek-boyut: reddedilir (orijinal BBO tanımını bozar; veri zararlı gösteriyor; "sonuca bağlı seçim" riski tersine döner). (c) iki seri ana tabloda yan yana: "algoritma yarışı" izlenimi riski.

**Hakem tavsiyesi (tek net): (a), ve ATO için de aynısı (tutarlılık).** BTO ve ATO ana serisi tüm-boyut; YAKO doğası gereği ayrı; PCR-12 tek-boyut ek materyalde "hamle kuralı duyarlılık deneyi (post-hoc)". ATO'da §11 IA kararı (tek-boyut ana) iki hakem tarafından "sonuca bağlı seçim" sayıldı; tutarlılık için ATO'yu ana serilerde tüm-boyuta almak önerilir. IA ATO'da tek-boyutu korumak isterse BTO ile farklı kural (BTO tüm-boyut, ATO tek-boyut) sorgulanacak; en azından makalede iki seri etiketli ve seçim gerekçesi ("IA kararı, a priori değil, veri görüldükten sonra") yazılmalı.

**PCR-12 beyanı (ana metin, 3–5 cümle; hakem dili).** PCR-12 (BTO/ATO hamle başına tek boyut) Faz 1 sonrası, tek-boyut yapısının exploitation'ı artıracağı varsayımıyla eklendi (post-hoc); tüm-boyut kontrolü (Faz 3b/3c, 180 koşu + A kolu) bu varsayımı çürüttü: BTO %3,5–11,6, ATO %0,3–3,6 ucuz; bu nedenle ana seri orijinal tanımlı tüm-boyut hamledir; tek-boyut sonuçlar ek materyaldedir. Karar sonuç görüldükten sonra alınmıştır. "Exploitation artırır" cümlesi yazılmaz.

**Yasak iddialar:** "BTO ATO/YAKO'dan üstündür / en iyisidir" (YAKO n = 10 ve 30k, BTO/ATO n = 30 ve 10k; aynı panel verilmez); "oturma/optimum/MaxFE yeterli" (bütçe: 10 000 FE üst sınır, YAKO 20k/30k kontrol noktası); "ATO tek-boyut üstündür / tek boyutta iyi"; "lifli pahalı/ekonomik" ve "lifli ≥ lifsiz" (tüm-boyut lifli 180 koşuda lif yalnız 7'sinde > 0, 173/180 = 0); "ABC kutusu optimum bölgedir" (kutu tavanı 1 424 611); "Faz 2 tek-boyut BTO kötülüğü rho/sınıf türetmesinden" (ayrıştırma ancak tüm-boyut karşılaştırmayla desteklenir).

**Açık madde (DOĞRULANAMADI):** Faz 2 (a2b418c2) ↔ Faz 3 (c1a95951) DLL bit-bit regresyonu (`--onedim 1`, ≥ 3 tohum, `--dop 1`) ve lifli C/ABC `--fibrex0` (363 FE) ↔ BTO lifli C (44 FE) kurulum farkı için kapanış kaydı bulunamadı; lifli BTO/ATO C karşılaştırması bu yüzden karışık.

**IA'nın onaylayacağı cümle:** "BTO (ve tutarlılık için ATO) ana serisi tüm-boyut hamle olsun; PCR-12 tek-boyut sonuçları post-hoc etiketle ek materyalde sunulsun; PCR-12 beyanı ana metinde 3–5 cümle yazılsın."

**Riskler:** ATO'da tek-boyut seri üzerinde tasarlanmış Ö1 ATO tasarımları (ACT1) ana seri dışında kalır; Faz 2 lifli/lifsiz kıyası yeniden kurulmalı; kutulu (A/C/ABC) ATO kıyası tavan etkisiyle şişer.

---

## Özet tablo
| Madde | Tavsiye | PCR | Yeni iş |
|---|---|---|---|
| B3 | KALDI + B2b + sınırlama | yok (teşhis sonrası) | 68 kirişlik ETABS tablosu + çevrimdışı ablasyon |
| SCWB | eşik donuk, KALDI, sınırlama | yok (PCR-30 askıda) | Pu/PMM teşhisi; ×1,04 çevrimdışı duyarlılık |
| S2 | 2 hafta sınırlı arama; sonra sınırlama + ek materyal | yok | yazar başvurusu, 3 aday tam metin |
| BTO | tüm-boyut ana; ATO tutarlı | yok | PCR-12 beyan metni, regresyon kaydı |
