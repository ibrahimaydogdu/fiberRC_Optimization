# EX1_V3_PLAN.md — Ö1 V3: 3B, 4 katlı, 116 elemanlı çerçevenin seçilmiş tasarımlarının ETABS yeniden analizi (PLAN v2, hakem düzeltmeleri işlendi, henüz koşulmadı)

Tarih: 2026-11-21 · Yazan: Claude Code (fork, Developer Agent rolü) · Dayanak: `VALIDATION_SPEC.md` V3, `EX1_SPEC.md`, `A11_CONSTRAINTS.md`, `04_Results/VALIDATION_REPORT.md` (V2a/b/c/e/f/h/**i**), `04_Results/phase3_stats.md`, `EX2_V3_PLAN.md` + `EX2_VALIDATION_REPORT.md` §8–§11 (Ö2 V3 deneyimi).
**Durum:** v2 taslak. İç Critic (`06_Review_Audit/REVIEW_LOG/Review_Round_Ex1_v3_plan_ic.md`, REVİZYON) ve dış hakem (`…_dis.md`, KÜÇÜK REVİZYON) turları yürütüldü; düzeltmeler bu belgeye işlendi (kayıt: §11). Hakem maddelerinin doğrulanabilir kısımları kaynak dosyalardan **yeniden kontrol edildi**; yanlış/eksik çıkanlar §11'de işaretli. **Bu planın eşiklerini yazan ve hakem maddelerini işleyen ajan aynıdır; eşiklerin bağımsız onayı Critic/IA'dadır (V2 K10 kuralı).** Onaylanmadan ETABS'e dokunulmaz (IA onayı AGENTS.md kural 10). Plan program, ikili, katalog ve fiyat değiştirmez (yeni araç `EtabsEx1_V3` ayrı klasörde; donmuş DLL'ler salt-okunur). Sonuçlar Critic + IA onayı olmadan ana metnin bulgular bölümüne girmez; ek materyal dizinine (`05_Drafts/SUPPLEMENTARY_INDEX.md` §B/§E) eklenir.

## 1. Amaç ve sınır

V3'ün tek sorusu: **makalede raporlanacak Ö1 tasarımları ETABS'te düzeltmesiz yeniden analiz edildiğinde, ETABS'in ölçebildiği kısıtlar (kolon P-M-M D/C, kiriş eğilme As, gravite Av/s, kapasite kesmesi, kolon kapasite kesmesi, birleşim kesmesi, güçlü kolon oranı, periyot, taban kesmesi, yer değiştirme) programın sonucuyla uyuşuyor mu, ve ETABS'in gerekli donatısı programın sağladığı donatıdan büyük mü (kapasite oranı ≤ 1)?** ETABS'in ölçemediği bileşenler (§5b) açıkça yazılır. ETABS lif katkısını bilmez; lifli tasarımlarda lif etkisi ve lifli kapasite zinciri bağımsız Excel'e kalır (§6).

**Savunma çerçevesi (kazananın laneti; dış hakem S1).** Optimizasyon kısıt değerlendiricisindeki hatalardan iyimser yönde yararlanır; bu yüzden en iyi tasarımlar, değerlendiricinin ETABS'le uyuşmasını sınamak için savunulabilir **ilk örneklemdir**. V3 "optimumları doğruladı" demez; "programın kısıt değerlendiricisi, optimizasyonun en çok sömürdüğü bölgede ETABS'le (şu eşiklerde) uyuştu" der.

**Yasak iddialar:** "ETABS lifli kirişi doğruladı", "ETABS tasarım kapasitesini doğruladı" (lifli kapasite zinciri için), "tüm optimumlar ETABS'te analiz edildi", "optimum", "ACI uyumlu", "lif pahalı/ekonomik", algoritma/yöntem üstünlüğü, "F2 lifli tasarımdır / lif tasarrufu sağlar", "P2 yöntem üstünlüğünü gösterir", "V2 geçişleri bu ikili için de geçerlidir" (V3 kapıları bunu yeniden sınar; ikili farkı §3 tablosunda), "ABC kutusu optimum bölgedir", "lif etkin" (Z sonucu gelmeden), "ETABS kapasite oranları ≤ 1" (V3-B1b/B2b kapıları geçmeden), "ETABS Ö1 kolon/birleşim/kapasite tasarımını doğruladı" (V3-CV/JT/SCWB kapıları tamamlanmadan), "δns/Pc ETABS ile doğrulandı", "ETABS lifli tasarımın D/C ≤ 1 olduğunu gösterdi" (lifli tasarımlarda ETABS lifsiz donatıyla çalışır).

Ö1 V2 (FE1–FE4, B1–B3, CD1–CD3, kolon kesmesi, birleşim, güçlü kolon, S1 geçti; S2 sonuçsuz) **dondurulan ikili `campaign_bin` ile** ve deneme tasarımıyla yapılmıştı (V2i güncel kapı tablosu); üretim ikilileri farklıdır (§2b). V3 **optimum bölgesindeki tasarımlarla ve üretim ikilisiyle** V2 kapılarını yeniden sınar; V2'nin "R2: D/C 0,8–1,2 bandında yalnız 14–16 satır, ikinci yapı yok" kabul edilen riskini sayısal olarak (§3 V3-REP) yeniden ölçer.

## 2. Tasarım kümesi

### 2a. Seçim betiği ve kaydı (D1, D6, §6 hakem)
Vektörler `04_Results/phase2/` ve `phase3/` koşu CSV'lerinden **betikle** çıkarılır: `04_Results/ex1_v3/select_candidates.sh` (proje kökünden `bash`), çıktı `04_Results/ex1_v3/selection/all_runs.csv` (dosya, DLL, yöntem, tohum, FE, lif bayrağı, lif fiyatı, maliyet, T, lif kg, x) ve `selection/summary.txt`. **Tarama sonucu (2026-11-21, betik çıktısı):** toplam **1 050** koşu CSV'si (plandaki "1 040" yanlıştı); **T = 0 olanlar 964**, T ≠ 0 olanlar 86 (uygun olmayan en iyi); DLL dağılımı: `a2b418c2` 540 (Faz 2), `c1a95951` 510 (Faz 3). Seçim sonuca bağlı **post-hoc taramadır** (ölçüt: en ucuz T = 0); bu §2'de açıkça yazılır ve makalede aynen belirtilir. Her vektör donmuş DLL ile yeniden değerlendirilir (T = 0 ve maliyet eşitliği ≤ %0,001); **eşleşmezse eylem §8'dedir.**

Aşağıdaki tüm adaylar: lif fiyatı 90 TL/kg, fR ×1,00, `derivedRho = 1`. "Lif > 0 içeren en ucuz" ifadeleri yalnız **90 TL/kg ve T = 0 filtresiyle** doğrudur; `phase3/fibre_price0` (0 TL/kg; en ucuz 1 392 753 TL, 1 022 kg lif) bu taramanın dışındadır ve ayrı satırda yer alır (ek materyal; ETABS paketine girmez).

| Kademe | Kod | Kaynak koşu | DLL | Maliyet (TL) | Lif (kg) | Neden / etiket |
|---|---|---|---|---|---|---|
| pilot | **O1-X0** | FSD ön tasarım noktası x0 (≈ 1 664 921 TL; `PREDESIGN_PROTOCOL.md`) | c1a95951 | 1 664 921 | 0 | aracın **hata ayıklama vektörü** (D/C marjı geniş, hata kolay ayrılır; dış hakem). Optimum değildir; sonucu ref. olarak raporlanır |
| 1 | **O1-P** | `phase3/bto_alldim/plain_A/BTO_plain_fr1.00_run29.csv` (BTO, tüm-boyut, lifsiz A) | c1a95951 | 1 386 277,29 | 0 | bulunan en ucuz T = 0 tasarım (964 dosya); ana seri; ana metin temsilcisi (IA kararı bekler) |
| 1 | **O1-F1** | `phase3/ato_alldim/fibre_A/ATO_fibre_fr1.00_run17.csv` (ATO, tüm-boyut, lifli A) | c1a95951 | 1 444 923,78 | 158,38 | **"ana seride lif içeren nadir tasarım"**: tüm-boyut lifli 180 koşuda lif > 0 olan 7 koşudan **T = 0 olan 5'inin** (run17, 27, C02, C19, C24) en ucuzu; diğer ikisi (A run04, C run08) T > 0 (betik; iç hakemin "7/180"i T filtresi olmadan doğru). "lifli temsilci" denmez; ana metinde yer alırsa "**model sonucu**" etiketiyle |
| 1 | **O1-Z1** | O1-F1'in kesitleri/donatı geni, **lif = 0** | c1a95951 | betikle | 0 | lifsiz ETABS-DOĞRUDAN kolon/kesit testi (dış hakem Z2); program bunu uygun saymayabilir: kapı seti B1-kimlik + kolon kapıları, **"uygunluk" iddiası yok** (§3 not) |
| 1 | **O1-P2** | `phase3/{20k,30k}/plain_A/YAKO_plain_fr1.00_run07.csv` (YAKO, lifsiz A; 20k ve 30k vektörleri **aynı**) | c1a95951 | 1 410 278,23 | 0 | P ile **farklı kesit kümesi** (betikle doğrulandı: x vektörleri farklı → ayrı etkin tasarım); **yöntem/bütçe karşılaştırması yapılmaz** (YAKO 20k–30k n = 10 ↔ BTO 10k n = 30 aynı panelde verilmez; `phase3_stats.md` hakem kuralı); "yöntem üstünlüğü" iddiası yok |
| 1b | **O1-L0 ≡ O1-Z2** | `phase3/20k/fibre_A/ATO_fibre_fr1.00_run05.csv` (aynı ATO tohum 1005 koşusu, 10 586. FE'den sonra lif geni 0; 30k vektörü aynı) = O1-F2'nin kesitleri, lif = 0 | c1a95951 | 1 393 165,18 | 0 | **tek satır** (iç hakem D1: L0 ile Z2 aynı tasarım; betikle doğrulandı: F2 ve L0 x vektörleri yalnız lif-doz geni 2→0 ile ayrılır; maliyet farkı 28 901,25 = F2'nin `fibreCost` değerine tam eşit). **Tek-boyut (PCR-12) koşudan (`oneDim,1`) geldiği için post-hoc/ek materyal etiketli**; program T = 0 sayar (gerçek lifsiz uygun tasarım): tam lifsiz kapı seti |
| 2 | **O1-F2** | `phase2/fibre_A/ATO_fibre_fr1.00_run05.csv` (ATO, **tek-boyut PCR-12**, lifli A; aynı koşunun 10 000. FE ara görüntüsü, 8 672. FE) | **a2b418c2** (Faz 2) | 1 422 066,43 | 321,13 | "ara kontrol noktası, post-hoc, tek-boyut, ek materyal"; **"lifli tasarım" denmez** (lif dolgudur: lifsiz hâli L0, 28 901,25 TL daha ucuz ve uygun). Yeniden değerlendirme c1a95951 ile; eşleşmezse §8 |
| 2 | **O1-ABC** | ABC kutusu tabanı, maliyet **1 424 611,20**; betik: 52 dosya, **11 farklı x vektörü** (iç hakem 12/59 demişti; betik sayısı geçerli), 31 koşu lifsiz, 21 koşu lifli-doz 0 | c1a95951 | 1 424 611,20 | 0 | kutu tavanı/tabanı ("ABC kutusu optimum bölge" denmez); **vektör kimliği (x) kayda alınır**, maliyet eşitliği aynı tasarım demek değildir; temsilci: en düşük tohumlu `ato_alldim` dosyası, betik seçer |
| 2 | **O1-BTO1D** | `phase2` BTO tek-boyut en iyi lifsiz (post-hoc etiketli) | a2b418c2 | betikle | 0 | PCR-12 ek materyali için tek temsilci |
| 3 | **R10** (zaman varsa) | tüm havuzdan **tabakalı rastgele ≥ 10 uygun tasarım** (yöntem × lifli/lifsiz), tohumlu seçim betiği | karışık | – | – | **yalnız ETABS analiz + kolon tasarımı** (kiriş tasarımı atlanabilir); CD1/CD2/FE kapıları; seçim yanlılığı itirazını kapatır; "tüm optimumlar" iddiasını açmaz |

**Kademe 1 zorunlu (P, F1, Z1, P2); Kademe 1b (L0≡Z2); Kademe 2/3 vakit varsa.** Kademe 1 + 1b ETABS koşu sırası: **X0 (hata ayıklama) → P → F1 → P2 → Z1 → L0 → (F2, ABC, BTO1D, R10)** (dış hakem S5; Z1/Z2 öne alındı).

**Aktif kısıt kontrolü (Kademe 1b, ucuz; dış hakem S1):** her ana kısıt (kolon D/C, güçlü kolon, birleşim kesmesi, Q ≤ 0,05, kiriş kesmesi, boyut/oran) için Kademe 1 tasarımlarının programdaki **en küçük marjı** `Evaluate(x)` çıktısından tablo hâlinde yazılır; hiçbir tasarımda aktif olmayan ana kısıt varsa, o kısıtın aktif olduğu en ucuz T = 0 tasarım Kademe 1'e eklenir.

**Neden hepsi değil.** 1 050 koşu dosyası (964 T = 0) × 116 eleman × ETABS RS + tasarım koşusu kapsamlı değildir (süre tahmini kayıt dışı, makaleye girmez; dış hakem: "pahalı" değil "örnekleme yeterli" gerekçesi) ve her koşu için aynı mühendislik sorusunu tekrarlar; V3 **temsilci** tasarımlarla "değerlendirici ETABS'le uyuşuyor mu?" sorusunu sınar. "Tüm optimumlar ETABS'te analiz edildi" **yapılmaz**.

**Hakem/IA kararı gereken noktalar:** (a) ana metinde "lifli sonuç": Ö2 kararı (IA 2026-11-19: ana metin lifsiz + 90 TL/kg; 0 TL/kg ve lif-içeren-en-ucuz yalnız ek materyal) Ö1'e uygulanırsa ana metin O1-P; **dış hakem önerisi: O1-F1 ana metinde "model sonucu" etiketiyle ETABS-LİF-KATKISIZ + bağımsız hesap satırıyla yer alsın** (aksi hâlde makalenin konusu — SFRC kirişli çerçeve — ETABS doğrulamasından yoksun kalır; karar IA'da). (b) O1-P2: farklı etkin tasarım olduğu doğrulandı (gerekli).

### 2b. İkili ve kaynak kayıt tablosu (kural 7; D6)
| Aşama | İkili klasörü | FemRcModel.dll SHA-256 | FemCore.dll SHA-256 | RcCore.dll SHA-256 | Tarih |
|---|---|---|---|---|---|
| V2 (dondurulan, V2i) | `campaign_bin` | `5287c0c7c5b69f4e8e105f190db0faaf7f053e2ec1b4bd3d244b57b6b98413ad` | `ab10f9265ff83c3f8d87be758cff216c653bec1c35c1b790ca2416369619d053` | `feb73d8d5d8257b7dc0d04e4134c58a52eb5d061909c488fcda6697882cc947c` | 2026-10-30 |
| Faz 2 | `phase2_bin` | `a2b418c286945c1d4e4139884ae05de0650aadf9be947261e4c1972c9984875b` | `bcc9685aa08b69ba44156f2beed353b599a0d65c2389c560ab4eabb1d4d08bfb` | `f4c68bb35d1d9e2e2e027fb68fc61f0239dc4aa47f6bb7c1abf3d764ee60e4cc` | 2026-11-04 |
| Faz 3 (V3 üretim ikilisi) | `phase3_bin` | `c1a95951560715777d137be63ebf313102f69dd6e772265eb42ff850b228f5a9` | `8da9dfd2e9d6f74e992c0ccbf4dbc5b742500ba1876725623db4503a11c9c0c8` | `14f84b7552de4020dd653cde19a5e7ccf258b0afa491f6f0be476751a6bdbeef` | 2026-11-09T05:36:30Z (CSV başlığı) |
(SHA'lar 2026-11-21'de dosyalardan hesaplandı; Ex1Runner: campaign `2081784c…`, phase2 `e35b5f1f…`, phase3 `5be1f2f5…`.)

- **V2 kapıları farklı ikili için geçti** (FemRcModel 5287c0c7). V3 kapıları, c1a95951 için V2'nin **yinelenmesidir**; "V2 geçişleri üretim ikilisi için de geçerli" denmez, V3 sonucu denir.
- **Faz 2 ↔ Faz 3 DLL regresyonu (iç hakem D6a "yapılmadı" iddiası kısmen yanlış):** `04_Results/regression_dll/` (c1a95951 ile, ATO ve BTO × tohum 1001–1003, lifsiz A, `--onedim 1`, `--dop 1`, 10 000 FE) 6/6 koşuda Faz 2 `plain_A` run01/02/03 ile **maliyet ve x vektörü bit-bit aynı** (betik karşılaştırması, 2026-11-21). **Kapsam sınırı:** yalnız lifsiz yol; lifli yol için resmî regresyon yok. Lifli yol için dolaylı kanıt: c1a95951 ile koşan Faz 3 20k ATO tohum 1005 koşusu Faz 2'nin 8 672. FE değerini (1 422 066,4286619541) bit-bit yeniden üretir; bu "regresyon yapıldı" değildir.
- **Kaynak ↔ ikili:** `PROGRAM_REFERENCE.md` satır 10 ("derlenmiş sürümler kaynakla eşleştiği DOĞRULANAMADI") **tez programının** `bin/Debug|Release` klasörleri içindir; Ö1 üretim ikilileri için kaynak snapshot SHA'sı ve ikili ↔ kaynak bağı kayıtlı değil: **AÇIK**. Eylem (pilot öncesi): `program_work/{RcCore,FemCore,FemRcModel}` kaynak SHA-256'ları `04_Results/ex1_v3/SOURCE_SHA256.txt`'e yazılır; yeniden derleme/ikili eşleşmesi deterministik olmayabilir, bu sınırlama olarak yazılır. Rapora tam SHA'lar girer (yukarıdaki tablo).

## 3. ETABS koşusu (her tasarım için)

Araç: V2'nin `program_work/EtabsProbe` (DEĞİŞTİRİLMEZ) ve Ö2 V3'ün `ex2_work/EtabsEx2_V3` yapısı örnek alınarak **`03_Code_Execution/program_work/EtabsEx1_V3/`** (yeni klasör; **araç kaynağı, ikili SHA ve snapshot proje içinde baştan** — `snapshots/` alt klasörüne `.vb.txt` uzantısıyla; kaynak klasörde `.vb` yedeği tutulmaz, derlemeyi bozar). Donmuş DLL SHA'ları (§2b) ve ETABS 22.6.0 her koşu günlüğüne yazılır. Çalışma klasörü yerel ASCII yol (`C:/etabs_v3_work/ex1/`); EDB'ler sonra `04_Results/ex1_v3/edb/`e kopyalanır; iş sonunda `ApplicationExit` ve süreç kalmadığı kontrolü. ETABS paralel kullanılmaz.

Model ayarları V2 son hâliyle aynı (**V2f modelleme + V2i kapasite zinciri**; V2f ayarları — 3B, 116 eleman, 64 düğüm, 4 diyafram, ECC %5 + ek dış merkezlik burulması (`TorsionFromStoryShear`), rijit bölge — ve V2i'nin "donatı analizden önce atanır" kuralı birlikte uygulanır): C30/C40 sınıfları tasarımdan, B420C, ACI 318-14 tasarım kodu, `SetComboStrength` yalnız TBDY kombinasyonları, lu = net yükseklik, Cm = 1, δns ETABS davranışı (PCR-2/PCR-3 tanımları).

**Yeni araç değişiklikleri (yalnız yeni klasörde):** (i) tasarım vektörünü okuyup DLL ile kesit/donatı/etriye/beton sınıfı çıkarmak (`Evaluate(x)`; Ö1 `Ex1Runner`'da evalonly yok → araç içinde); (ii) **kiriş donatısı olarak programın sağlanan (seçilen çubuk) donatısı, `SetRebarBeam` ile analizden ÖNCE** ETABS'e verilir (V2i kök nedeni: analizden sonra çağrılınca `ret=1`, "Joint check not done"); gerekli As ve Av/s ETABS tasarımından okunur; (iii) kolon donatısı üretim düzeniyle (`PerimeterCounts`); (iv) **A/B/C koşu üçlüsü** (A: tüm NonSway; B: program-sway katlarda Sway; C: δns kapalı) **Kademe 1'deki her tasarım için** koşulur (iç hakem D7; Ö2 dış hakem M2 dersi); pilot (X0) 116 elemanlı modelin A/B/C süresini ölçer; süre aşırı ise (> pilotta kararlaştırılan sınır, IA'ya bildirilir) üçlü yalnız O1-P ve O1-F1 için, diğerlerinde A koşusu + sapma yazılır. **Çalıştırma sırası denetimi kapıya bağlıdır** (V3-ORD).

### Kapılar (eşikler ETABS koşusu görülmeden bu belgeyle donduruldu; **yazan ve onaylayan aynı ajandır, bağımsız onay Critic/IA**)

**Kapı öncesi denetim (her iki tarafta eşit olduğu raporlanır; dış hakem S2):** RS birleştirme (CQC), mod sayısı ve kütle katılım oranı (TBDY eşiği), TBDY RS taban kesmesi alt-sınır ölçeklemesi (ESL oranı), çatlamış kesit rijitlik (EI) çarpanları, P-Δ seçeneği, 8 yön/işaret kombinasyonu (±Ex ± 0,3Ey | ±0,3Ex ± Ey; ±ECC). Biri farklıysa FE kapıları yorumlanmaz.

| Kapı | Ölçüt | Not |
|---|---|---|
| V3-FE1 | periyot (12 mod) FemCore ↔ ETABS ≤ %0,5 (**uyarı %0,3**) | V2'de maks %0,164 |
| V3-FE2 | taban kesmesi ≤ %0,5 (uyarı %0,3) | V2'de %0,141/0,144 |
| V3-FE3 | köşe yer değiştirmesi ≤ %0,5 (ECC %5; uyarı %0,3) | V2'de ≤ %0,093 |
| V3-FE4 | çubuk kuvvetleri statik ≤ %0,1, RS ≤ %0,5 (uyarı %0,3) | V2'de %0,002 / %0,3 |
| V3-G | toplam kat ağırlığı FEM ↔ ETABS ≤ %0,1 **ve ΣFz reaksiyon toplamı ≤ %0,1** | alan yükü yerine kiriş yükü eşleştirilir; Ö2'de 0,0000 % |
| V3-ORD | ETABS birleşim/kapasite kesmesi çıktıları dolu: "Joint check not done" yok, N/A yok; `SetRebarBeam` analizden önce (log satırı zorunlu) | V2i kök nedeni; denetim otomatik, kapı |
| V3-CD1 | ETABS D/C > 1 veya O/S olup programı ≤ 1 olan kolon×birleşim = 0 | tüm 48 kolon, TBDY birleşimleri |
| V3-CD2 | program/ETABS ≥ 0,95 (radyal + e_min + δns tanımı); **üst sınır bilgi olarak raporlanır** (güvenli yönde aşırı fark ayrı bir model farkı işareti) | V2'de 0,961–1,005 |
| V3-CD3 | kritik D/C: **güvensiz yönde ≤ %5 (kapı, V2i güncel tablosu)**; güvenli yönde fazlalık bilgi | V2i: −%1,0 (plandaki "kapı değil" ifadesi V2i ile uyumsuzdu, düzeltildi) |
| V3-B1 | kiriş gerekli As (üst/alt) **sürekli gerekli As üzerinden** program/ETABS 0,98–1,10 | alt/üst %50 kuralı program tarafında; min-As ve smax ile belirlenen kirişler ayrı etiketli |
| **V3-B1b** | **ETABS gerekli As (eksenel terimle) / programın sağladığı As ≤ 1** (üst ve alt, her kiriş) | **kapasite oranı kapısı (iç hakem D5)**; yalnız lifsiz tasarımlarda ETABS-DOĞRUDAN etiketi; lifli tasarımlarda "ETABS-LİF-KATKISIZ", kapı dışı (§3 not) |
| V3-B2 | gravite Av/s: iki sütun — (i) ETABS sabitleriyle üretilen formül ↔ ETABS 0,98–1,02; (ii) ham ETABS gereksinimi / programın sağladığı Av/s | Ö2'de ETABS 0,166√f′c ve fyt 413,7 MPa, program 0,17√f′c ve 420 → ham oran 1,014–1,035. **Ö1 programı da Vc = 0,17λ√f′c** (`AciBeam.vb`:65), Fy = 420; V2c'de oran 1,000 (VALIDATION_REPORT V2c: "Vc ve min Av/s formülleri ETABS ile aynı") → sabit farkı Ö1 probe'unda görülmedi; **pilot ETABS'in sabitlerini ölçer** |
| **V3-B2b** | ham ETABS Av/s gereksinimi ≤ programın sağladığı Av/s (ETABS-DOĞRUDAN, x = d enterpolasyonu ve düğüm istasyonu ayrı sütunlar: **Vu istasyonu eşlemesi kapı tanımındadır**, iç hakem D14) | "ETABS-DOĞRUDAN kapasite ≤ 1" yalnız ham sütun ≤ 1 ise yazılır |
| V3-B3 | kapasite kesmesi program/ETABS ≥ 0,95 (ETABS Mpr sağlanan donatıdan) | V2i: 0,96–0,99; V2c'deki "6 kirişte ETABS yalnız Av,min verdi, açıklanamayan" eski (V2c, donatı-sırası hatası öncesi) bir bulgudur; ~~pilot bu davranışın V2i düzeltmesiyle kaybolduğunu doğrular~~ **[ÇÜRÜTÜLDÜ 2026-11-22, §12.4: Kademe 1+2'de ETABS gerekli Av/s, gravite U1'de 57–68/68 kirişte ve E411'de 6–27/68 kirişte tam Av,min değerinde; davranış V2i sonrası da sürüyor]** |
| **V3-CV** | kolon kapasite kesmesi program ≥ ETABS (min 1,000; hiçbir kolonda ETABS'in altında değil) | V2i'de min 1,000, ort. 2,32 (zemin ucu ve grup maksimumu farkı; muhafazakâr) |
| **V3-JT** | birleşim kesmesi Vu/φVn program ↔ ETABS ±%5 | V2i +%3,8 maks |
| **V3-SCWB** | ΣMnc/ΣMnb: program oranı ETABS'ten güvensiz yönde ≤ %2 yüksek değil; **marj raporlanır** (oran 1,2'ye yakın tasarımlar) | V2i +%1,8 (sınırda); optimum bölgesinde geçmeyebilir: geçmezse BULGU, program/kampanya değişmez |
| V3-DR | ETABS ötelenme ↔ program: **tanım:** Δ/h oranı = λ·(R/I)·δ_max/h (λ = Sae(T1, DD-3)/Sae(T1, DD-2); R/I program ile aynı; limit 0,008·κ, κ = 1; TBDY Denk. 4.33/4.34a; `Checks.vb`:Drift), δ_max = en kötü kat ve yön; ETABS RS bağıl kat yer değiştirmesinden sonradan işlenir. **Eşik: ETABS-işlenmiş oran ↔ program oranı ≤ %0,5 (V3-FE3 ile aynı) ve her ikisi ≤ 0,008** | UYGULAMA-BAĞIMSIZ etiketi; ETABS yalnız yer değiştirme verir |
| V3-Q | Q = ΣPu Δo/(Vus lc) ≤ 0,05 (ACI 6.6.4.3): **ETABS'te Q yok**; ETABS ΣPu, Δo (D = 3 ile büyütülmüş, program tanımı) ve Vus çıktılarından sonradan işlenir; program Q ↔ ETABS-işlenmiş Q ≤ %1 | UYGULAMA-BAĞIMSIZ; Ö2 AÇIK-19 dersi |
| **V3-N** | **kiriş eksenel çekmesi:** pilotta tüm kiriş × birleşim için ETABS N okunur; en büyük çekme Pt için Pt/(φ fy As,sağlanan) **≤ %2 ise "ihmal edilebilir"**; aşılırsa B1/B1b sapması eksenel/eğilme ayrıştırılır ve **BULGU olarak yazılır — kapı yumuşatılmaz, "ayrı sütun" ile geçiştirilmez** | **Ö1 programı kiriş eksenel kuvvetini kullanmaz** (`BeamDesign.Demands` yalnız M3 uçları ve orta nokta; doğrulandı); Ö2'deki bayat `axialadj` hatası tekrarlanmaz: kuvvetler **tüm tasarım kombinasyonlarından** okunur |
| V3-REP | **raporlama:** her kapının dağılımı (medyan, %95, maks; tek maksimum yetmez); D/C 0,8–1,0 (ve 0,8–1,2) bandında kaç **bağımsız** (kolon tipi × birleşim) satır elde edildi; en az pilotta bir **tekrar koşu** (aynı vektör iki kez, çıktı aynı mı) | V2 R2 riskini (14–16 satır) kapatır |
| V3-N/A | hücre boş/N/A yok | yoksa `ANALİZ ÇALIŞTIRILAMADI` + gerekçe |

**Not (lifli tasarımlar; dış hakem Z2).** O1-F1 (ve O1-F2) için **programın kiriş Mpr'si lif katkılıdır (γF = 1), ETABS'inki lifsiz sağlanan donatıdandır.** Bu yüzden kolon kesmesi, ΣMnb, birleşim kesmesi için ETABS ≤ program çıkması beklenir ve **bu doğrulama değildir**. Lifli tasarımlarda kiriş gerekli As > program boyuna donatısı da beklenir (ETABS lif eğilme kredisini bilmez): "ETABS-LİF-KATKISIZ" sütunu olarak raporlanır (N/A değil), kapı Excel'dedir (§6). **ETABS-DOĞRUDAN etiketi yalnız lifsiz tasarımlara (P, P2, L0≡Z2, X0) verilir**; lifli kesitlerin ETABS-DOĞRUDAN testi **O1-Z1** (aynı kesitler, lif = 0) ile yapılır. O1-Z1 programca uygun sayılmayabilir (kirişler lifsiz yetersiz kalabilir); bu yüzden Z1 için kapılar "kiriş gerekli As: program lifsiz formülü ↔ ETABS" (V3-B1 kimlik testi) ve kolon kapıları (CD1/CD2/CD3) ile sınırlıdır, **V3-B1b ve "uygunluk" iddiası Z1'de yoktur**.

## 4. Ö2'den taşınan dersler (Ö1'e uyarlama)

| Ö2'de öğrenilen | Ö1'de karşılığı | Eylem |
|---|---|---|
| Desenli hareketli yük (ACI 6.4.2; PatLLF = 0 tek desen yetmedi) | Ö1 programı hareketli yükü desenlemiyor; ETABS V2'de PatLLF = 0 | **Önce sayı (V3-PAT, ön adım):** (1) program çıktısından, kaç kirişte **gravite birleşiminin (1,2D+1,6L / TBDY gravite) deprem birleşiminden büyük** As veya Av/s istediği sayılır; hepsinde deprem belirleyici ise desen etkisi tasarımı belirlemez (sayıyla yazılır). (2) Gravite-belirleyici kiriş varsa P ve F1 için ETABS'te **ACI 6.4.2 (a)/(b) kat bazlı sade desenler** tanımlanır; gerekli As, Av/s ve kolon D/C değişimi; **etki > %5 ise tek-desen (tam yüklü) varsayımı makalede açık sınırlama**. (3) **ACI 6.4.3.2 L ≤ 0,75D muafiyeti kullanılamaz** (iç hakem D12'nin "muafiyeti sayıyla göster" önerisi kısmen yanlış): proje kanıtı A59 (`CODE_PROVISIONS_EVIDENCE.md`, PDF 71/69; Ö2 PCR-25) muafiyetin **6.4.3 / iki doğrultulu döşeme sistemleri** kapsamında olduğunu, kiriş/tek doğrultulu (6.4.2) için muafiyetin **BULUNAMADIĞINI** kaydeder; Ö1 yapısı kiriş-çerçevedir. Bilgi için L/D (kiriş öz ağırlığı hariç): normal kat 2,0/(3,75 + 3,12) ≈ 0,29; çatı 0,75/(3,75 + 2,5) ≈ 0,12 (EX1_SPEC; çatı G [VARSAYIM]) — **bu oranlar muafiyet iddiası değildir**. Madde numarası (A59) Evidence'tan; dış hakemin "hatırdan yazdım, doğrula" notu bu kaydı işaret eder |
| Kiriş eksenel çekme (PCR-24; ETABS kombinasyon başına çekmeyi katıyor) | Ö1 kirişleri deprem birleşiminde eksenel kuvvet taşır; **program kullanmıyor (doğrulandı)** | V3-N kapısı (yukarıda), BULGU kuralı |
| Sehim (ℓ/480; kesme dahil/değil, kimlik testi vs bağımsız doğrulama) | **Ö1'de sehim kısıtı yok** | Kapsam dışı beyan: Ö1 için hizmet sınır durumu (sehim) **kontrol edilmedi**; makalede bu cümle yazılır (IA onayı: §9 madde 4) |
| δns/EI/βdns/Pc ara değerleri ETABS OAPI'den okunamaz (Ö2 §10.3) | Ö1'de aynı tablolar; V2e'de δns ETABS ile U1'de %0,1–0,5 uyumlu | Ara değer karşılaştırması AÇIK; "δns/Pc doğrulandı" denmez; D/C 0,8–1,0 bandında O/S ve D/C üzerinden "eşik düzeyinde tutarlı" |
| Gravite ölçek testi R8 (O/S eşiği) | Ö1 optimumunda kolon D/C ve δns marjı bilinmiyor | **Marj tanımı:** kolon D/C marjı = 1 − D/C_ETABS (en büyük) ve O/S bayrağı; ölçek testi **isteğe bağlı, yalnız marj < %5 ise** (D/C > 0,95) |
| "Program ↔ ETABS aynı çözücü" karşılaştırması kimlik testidir | FE1–FE4 aynı | Rapor etiketi: "FemCore ↔ ETABS aynı model ve yük girdileri; kimlik/yeniden üretim testi" |
| Bağımsız Excel "uygulama bağımsızlığı"dır | Ö1 lifli tasarımlar (F1, F2) | `V3_fibre_independent_Ex1.xlsx` (§6) |
| p3→p4 kaynak farkı git'te izlenmiyordu | `EtabsEx1_V3` | araç kaynağı, ikili SHA, snapshot proje içinde baştan (§3) |
| Hakem düzeltmeleri sonradan HANDOFF'a yazıldı, hatalar kaldı (K1 "%3–4") | — | sayılar yalnız ham CSV'den betikle; rapor ham dosyadan üretilir; plan sayıları da `selection/` betiğinden |

## 5. ETABS ile karşılaştırılan ve karşılaştırılamayan bileşenler

### 5a. ETABS-DOĞRUDAN karşılaştırılan (V2i; V3'te kapı)
1. Kolon P-M-M D/C (radyal + e_min + δns tanımı): V3-CD1/CD2/CD3.
2. Kiriş gerekli As (eksenel terimle), gravite Av/s, kapasite kesmesi: V3-B1/B1b/B2/B2b/B3.
3. **Kolon kapasite (tasarım) kesmesi:** V3-CV. **Birleşim kesmesi:** V3-JT. **Güçlü kolon–zayıf kiriş (ΣMnc/ΣMnb):** V3-SCWB. (V2i: **donatı analizden önce atanınca ETABS bu üçünü hesaplar**; plan v1'deki "ETABS'te devreye girmedi / OAPI'de çalışmıyor" ifadesi V2h'ye aitti ve V2i'de **geri alınmıştır**.)
4. Periyot, taban kesmesi, köşe yer değiştirmesi, çubuk kuvvetleri, kat ağırlığı, ΣFz: V3-FE1–FE4, V3-G.

### 5b. Gerçekten karşılaştırılamayan (rapora ve makaleye sınırlama olarak yazılır)
1. **Zemin ucu kolon kesmesi ve grup maksimumu tasarımı:** ETABS zemin ucunu hesaba katmaz, program Mpr,kolon kullanır; program grup maksimumu ile tasarlar → alt katlarda program 2–4 kat büyük (V2i: ort. 2,32); bu muhafazakâr fark "ETABS ile tutarlı" kanıtı değildir.
2. **Sarılma bölgesi etriye yerleşimi** (ACI 18.7.5.4, Tablo): ETABS gerekli Av/s verir; Ash/s ETABS kolon tasarım çıktısında okunabiliyorsa pilotta karşılaştırılır, okunamıyorsa bağımsız hesap (§6).
3. **Lif katkısı** (eğilme, kesme, Mpr): ETABS bilmez; yalnız Excel (§6).
4. **TBDY boyut-oran sınırları** ve açık adlandırma: ACI 18.7.2.1(b) b/h ≥ 0,4; ACI 18.8.2.3 kolon boyutu ≥ 20 db; ACI 18.7.5.2(e)/(f) hx; TBDY 7.3/7.4; program kontrolleridir (g1–g9); ETABS sınamaz. **Q ≤ 0,05** ve **ötelenme**: ETABS'te Q yok; V3-Q ve V3-DR yalnız yer değiştirme/kuvvet çıktısından **UYGULAMA-BAĞIMSIZ** sonradan işlenir.
5. **δns ara değerleri (EI, βdns, Pc):** OAPI'den okunamaz (Ö2 §10.3); **P-Δ varsayımı** (ETABS sway P-Δ ↔ program δns/Q) ve kat kütle eşlemesi (alan yükü ↔ kiriş yükü) ayrı kalemlerdir.
6. **Hareketli yük desenlemesi:** V3-PAT ön adımı ve duyarlılık dışında kalan kısım; **kiriş-döşeme T-kesit etkisi yok** (V2c sınırı): döşeme donatısının kirişi güçlendirmesi ACI 18.7.3.2 gerçek davranışında **güçlü kolon–zayıf kiriş yönünde güvensiz** olabilir (ΣMnb'yi gerçekte büyütür); makalede açık sınırlama.
7. **Burulma / ek dış merkezlik farkı** (V2'de FemCore burulmayı ETABS'ten %40–70 büyük hesapladı → V2f'de düzeltildi) ve **TBDY 7.2.4 TS 500 sapması:** ETABS ACI 318-14 koduyla çalışır; V3 raporu "ACI 318-14 ve ETABS ACI menüsü" ifadesiyle bağlanır; TS 500 kontrol hesabı ayrı iş.
8. **Tek donatılı dikdörtgen kesit, burulma yok** (V2c sınırları) sürer.

## 6. Lif katkısı ve kapasite zinciri: bağımsız formüllü Excel (O1-F1; O1-F2 yapılırsa)

`04_Results/ex1_v3/V3_fibre_independent_Ex1.xlsx`; her hücre **formül**, girdiler görünür (kural 2, IA 1.1); Ö2 `V3_fibre_independent.xlsx` ve `tools/ex2_v3_fibre_excel.py` yapısı örnek (araç `tools/ex1_v3_fibre_excel.py`). **Girdi = ETABS'ten dondurulmuş çıktı** (kombinasyon başına Mu, Vu, Pu, kesit, donatı); **hesap = FemRcModel'den bağımsız yazılmış uygulama** (ACI 318-14 madde numaralarından; her satır madde ve kaynak taşır; FemRcModel'i çağıran betik "bağımsız" değildir). İçerik: (i) lifli kirişin Mn'i (MC2010 σ–ε, program ile ≤ %1), kesme (Vc,f ve ΔVF, Av,min), D/C ≤ 1, maliyet ≤ %0,5; (ii) **kapasite zinciri sayfası (dış hakem Z2): lifli Mpr ile** kiriş Mpr → Ve → etriye; kolon Ve; ΣMnc/ΣMnb; birleşim Vu/φVn; sarılma Tablo 18.7.5.4 (a)–(c) ↔ sağlanan; **kapsam: tüm 68 kiriş ve en az kritik 12 kolon/birleşim (en küçük marjlı)**; (iii) **sarılma bölgesinde lif katkısı 0** (konservatif; `MEMORY.md` 3f; **bu kabulün kaynak atfı hâlâ eksik** — bulgular bölümüne girmeden kapanmalı) ve Vc = 0 anahtarı TBDY'deki gibi; (iv) bayraklı varyantlar (fR ×0,8; MC2010-yerel kesme). **Kalibrasyon:** aynı bağımsız hesap lifsiz tasarımlarda (P, P2, L0, Z1) ETABS ile de karşılaştırılır (bağımsız hesap ETABS-DOĞRUDAN veriyle kalibre olur). "Bağımsız" yalnız **uygulama bağımsızlığıdır** (aynı fR verisi, aynı model denklemleri); fR karakteristik durumu DOĞRULANAMADI; S2 (lifli kiriş deney kıyası) **sonuçsuz** (adaylar `01_Literature/S2_CANDIDATES.md`, okunmadı) → lifli Ö1 sonuçları "model sonucu" etiketiyle sunulur. Lif=0 koşu oranı raporlanır (tüm-boyut lifli 180 koşuda lif > 0: 7, T = 0 olanlar 5); fiyat/fR duyarlılığı olmadan "lifli ekonomik/pahalı" yazılmaz.

## 7. Çıktılar ve kayıt

`04_Results/ex1_v3/` (selection/, raw, summary_*.csv, edb/, console, SHA256SUMS, SOURCE_SHA256.txt), `EX1_V3_REPORT.md` (V3 raporu; mevcut `04_Results/VALIDATION_REPORT.md` korunur), `SUPPLEMENTARY_INDEX.md` §B/§E satırı, HANDOFF, PROJECT_STATE. Her koşu: ETABS 22.6.0, ikili SHA'ları (§2b), araç SHA'ları, tasarım vektörü ve kaynak koşu dosyası + SHA. **Etiketler her satırda:** PROGRAM / ETABS-DOĞRUDAN / ETABS-LİF-KATKISIZ / ETABS-EŞLEMELİ / UYGULAMA-BAĞIMSIZ (Excel veya sonradan işlenen). "ETABS'te yeniden analiz edildi" yalnız §3 kapıları için. Git: Gemini.

## 8. Başarısızlık durumları ve kararları

| Durum | Eylem |
|---|---|
| Vektörün DLL ile yeniden değerlendirmesi kaynak koşuyla eşleşmiyor (maliyet > %0,001 veya T ≠ 0) — özellikle **O1-F2 (a2b418c2)** | tasarım ETABS paketinden **çıkarılır**; BULGU (DLL/regresyon), IA'ya bildirilir; kampanya sonuçları "yeniden üretilemedi" notu alır; program değişmez |
| V3-ORD ihlali (Joint check not done / N/A) | koşu geçersiz; donatı ataması sırası düzeltilir ve yeniden koşulur (araç hatası, kampanyayı etkilemez) |
| Kolon D/C > 1 veya O/S ETABS'te (program ≤ 1) | kapı KALDI; BULGU; program/kampanya değişmez; "uygun" iddiası çekilir; IA'ya seçenekler: sınırlama beyanı veya ayrı PCR |
| FE1–FE4 > eşik | model eşlemesi (rijit bölge, ECC, yük aktarımı, kapı öncesi denetim) kontrol; çözülmezse ilgili sonuç "doğrulanamadı" |
| Kiriş B1 < 0,98 veya > 1,10; B1b > 1 | **BULGU** (eksenel/eğilme ayrıştırılır; kapı yumuşatılmaz) |
| V3-N: Pt/(φ fy As) > %2 | **BULGU**; B1/B1b sapması eksenel/eğilme ayrıştırılır; "Ö1 programı eksenel çekmeyi kullanmıyor" sınırlaması yazılır |
| V3-SCWB, V3-JT, V3-CV eşik dışı | **BULGU**; V2i marjları referans; optimum bölgesinde oran sınıra yakınsa marj raporlanır |
| ETABS yalnız Av,min verirken program büyük Av/s | nedeni araştırılır (V2i sonrası beklenmez); açıklanamazsa sınırlama |
| ETABS lifsiz kesit D/C > 1 (lifli tasarım) | beklenen; Excel kapısı belirler |
| Excel lifli Mn/Vn ↔ program > %1 | BULGU; lifli sonuç ek materyalden de çekilir; PCR gerekebilir |
| Model açılamıyor (Google Drive/Türkçe yol) | ASCII yola taşı; olmazsa `ANALİZ ÇALIŞTIRILAMADI` |
| Süre aşımı (116 elemanlı ETABS RS + tasarım koşusu) | koşu başına zaman günlüğe; IDE açık kalır; sürekli izleme (Monitor); A/B/C üçlüsü azaltma kuralı (§3 iv) |

## 9. IA kararları (onay istenen)

1. **Kapsam:** Kademe 1 (P, F1, Z1, P2) + 1b (L0≡Z2) zorunlu; Kademe 2/3 vakit varsa. Ö2'de Kademe 2'nin spec gereği zorunlu çıktığı hatırlanmalı.
2. **Konumlandırma:** Ö2 kararı Ö1'e uygulanır mı? Plan bu varsayımla yazıldı; **dış hakem önerisi: O1-F1 ana metinde "model sonucu"** etiketiyle ETABS-LİF-KATKISIZ + bağımsız hesap satırı olarak yer alsın.
3. Yeni araç `EtabsEx1_V3` ve ETABS'in bu makinede çalışması, IDE/makinenin açık kalması onayı (V2 gibi).
4. Ö1 için **sehim kapsam dışı beyanı** ve **tek-desen varsayımı** (V3-PAT sonucuna bağlı) kabulü.
5. **(2026-11-22, hakem turu k1 sonrası; öneri, karar IA'da)** (a) **B koşusu sapması** (B ≡ A varsayımı; ETABS çerçeve tipi doğrulanmadı) kabulü veya B'nin kurulması; (b) §12.4 F: ETABS testleri A–D, aday run03 koşusu, zorlama (küçültme) testi, R10 — hangileri yapılacak/sırası; (c) B3 (E412'de program kapasite-kesmesi %26–41 düşük) için PCR adayı açılıp açılmayacağı (kampanya değişmez); (d) "aktif kısıt" eşiği tanımı (öneri: marj < 0,05 ya da D/C ≥ 0,8); (e) Ö1'in makaledeki rolü: iki hakem de Ö1'de SFRC iddiası taşıyacak tasarım olmadığını (F1/F2'de ETABS lif bilmez; Z1/L0 aynı kesitlerde lifsiz uygun) belirtti → SFRC doğrulama yükü Ö2 ve bağımsız Excel'e kaydırılır mı, Ö1 lifsiz+model sonucu olarak mı sunulur; (f) V3 sonuçlarının ana metindeki yeri (yalnız sınırlamalar paragrafı + ek materyal; bulgular bölümüne giriş IA onayı ister).
6. **(2026-11-22, hakem turu k2 sonrası; öneri, karar IA'da)** **PCR-28** (kiriş bazlı ZeroVc vb.; `PROGRAM_CHANGE_REQUESTS.md` taslak) onayı: düzeltme AYRI kopyada (`program_work/Ex1ShearFix/`), 863 T = 0 tasarımın çevrimdışı yeniden değerlendirmesi; sonuç kötüyse kısmi yeniden koşu (A/ABC, 30 koşu) ayrıca IA kararı; SCWB eşik payı (×1,04) duyarlılık koşusu.

Tahmini iş (kayıt dışı, makaleye girmez): araç + pilot (X0, P) yarım–bir gün; Kademe 1 + 1b ETABS koşuları iki gün civarı; Excel (kapasite zinciri sayfası dahil) ve rapor bir–iki gün.

## 10. Hakem turu (TAMAMLANDI, 2026-11-21)

Bu plan için iç Critic (`Review_Round_Ex1_v3_plan_ic.md`, REVİZYON, D1–D14) ve dış hakem (`Review_Round_Ex1_v3_plan_dis.md`, KÜÇÜK REVİZYON, Z1–Z2 + S1–S5) turları yürütüldü. Hakemlerin sorularına yanıt: (i) tasarım kümesi: temsilci; savunma "kazananın laneti" üzerinden, ek: aktif kısıt kontrolü, R10; (ii) kapı eşikleri makul, eksik kapılar (B1b, B2b, CV, JT, SCWB, ORD, N, Q, REP) eklendi, DR/G sayısallaştırıldı; (iii) §5 listesi V2i'ye göre yeniden yazıldı; (iv) sehim/desen: sehim kapsam dışı; desen için V3-PAT ön adımı ve duyarlılık; (v) koşu yükü: pilot ölçer.

## 11. Hakem turu düzeltmeleri (hangi madde → ne yapıldı; doğrulama notları)

| Hakem maddesi | Doğrulama (kaynakla) | Plana ne yapıldı |
|---|---|---|
| İç **D1** (F2/L0 cherry-picking; L0 ≡ Z2; F2 = 10k ara görüntü; "tüm kampanyalarda lif>0 en ucuz" yalnız 90 TL/kg + T = 0) | **DOĞRULANDI** (betik): F2 ve L0 aynı ATO tohum 1005 koşusu; x yalnız lif-doz geni 2→0 ile ayrılır; maliyet farkı 28 901,25 = fibreCost; F2 8 672. FE, L0 10 586. FE (history). **Ek bulgu (hakem söylemedi):** L0'ın kaynağı (`phase3/20k` ATO, `oneDim,1`) de **tek-boyut** koşu; L0 de post-hoc/ek materyal etiketli | §2 tablo: L0 ≡ Z2 tek satır (Kademe 1b), F2 Kademe 2 "ara kontrol noktası", lif>0 ifadesi 90 TL/kg ve T = 0 ile sınırlı, fibre_price0 ayrıca anıldı; seçim betiği + çıktı kayda alındı |
| İç **D2** + dış **Z2** (Z1'i Kademe 1'e al; F1 için lif=0 testi) | **DOĞRULANDI** (tüm-boyut lifli 180 koşuda lif > 0: 7; **T = 0: 5**) | O1-Z1 Kademe 1; F1 "lif içeren nadir tasarım" |
| İç **D3** (P2 gerekçesi, farklı bütçe) | **DOĞRULANDI**; P2 vektörü P'den **farklı** (betik); YAKO 20k = 30k vektörü | P2 rapor kuralı: yöntem/bütçe karşılaştırması yok, aynı panelde verilmez |
| İç **D4**, dış **S1** (savunma çerçevesi, kazananın laneti, aktif kısıt, R10) | — | §1 savunma çerçevesi; §2 aktif kısıt kontrolü ve R10 (Kademe 3) |
| İç **D5** (kapasite oranı kapısı yok) | **DOĞRULANDI** (planda B1 yalnız program/ETABS oranıydı) | V3-B1b, V3-B2b eklendi; "ETABS kapasite oranları ≤ 1" yasak (kapı geçmeden) |
| İç **D6** (DLL/ikili uyumu) | **KISMEN DOĞRU:** F2 DLL a2b418c2 ✓, V2 ikilisi ≠ üretim ✓ (SHA'lar §2b); **"regresyon yapılmadı" KISMEN YANLIŞ:** `regression_dll` 6/6 bit-bit (lifsiz yol; betikle kontrol edildi); lifli yol için resmî regresyon yok; `PROGRAM_REFERENCE.md` satır 10 **tez programı** içindir, Ö1 üretim ikilisi kaynak bağı kaydı yok (AÇIK) | §2b tablo ve notlar; §8 başarısızlık eylemi (F2 tutmazsa çıkar); SOURCE_SHA256.txt eylemi; "V2 geçişleri bu ikili için de geçerli" yasak |
| İç **D7** (A/B/C üçlüsü atlanıyor) | **DOĞRU** (plan §3 iv üçlüyü atlıyordu) | Kademe 1 için A/B/C üçlüsü; süre aşımında yalnız P ve F1 |
| İç **D8**, dış S2 (V3-DR/V3-G eşiksiz) | **DOĞRU**; program tanımı koddan okundu (`Checks.vb`: λ·(R/I)·δ/h, limit 0,008κ) | V3-DR tanım + eşik (≤ %0,5; ≤ 0,008); V3-G %0,1 + ΣFz; V3-Q eklendi |
| İç **D9**, dış **Z1** (§5 madde 1–3 V2i ile çelişiyor) | **DOĞRULANDI** (`VALIDATION_REPORT.md` V2i: "V2h'deki ETABS ile doğrulanamadı ifadesi geri alınır"; birleşim +%3,8; ΣMnc/ΣMnb +%1,8; kolon kesmesi min 1,000) | §5 a/b'ye bölündü; V3-CV, V3-JT, V3-SCWB, V3-ORD eklendi; §1 ve §8 düzeltildi |
| İç **D10/D13**, dış S4 (eksenel çekme) | **DOĞRULANDI:** `BeamDesign.Demands` yalnız M3 kullanıyor | V3-N kapısı; BULGU kuralı; eşik %2 |
| İç **D11**, dış S2 (R2 bandı, dağılım, CD2 üst sınır) | — | V3-REP, CD2 üst sınır bilgi |
| İç **D12** (ACI 6.4.3.2 L ≤ 0,75·1,2D muafiyeti sayıyla göster) | **KISMEN YANLIŞ:** proje kanıtı A59 muafiyeti **iki doğrultulu döşeme sistemleri (6.4.3)** kapsamında gösterir, kiriş için (6.4.2) **BULUNAMADI**; dış hakem de madde numarasının "hatırdan, doğrulanmalı" olduğunu yazdı | §4 desen satırı: gravite-belirleyici kiriş sayımı + ETABS 6.4.2 sade desen duyarlılığı; L/D sayıları bilgi (muafiyet iddiası değil) |
| İç **D14** (Vu istasyonu) | — | V3-B2b'de istasyon eşlemesi (x = d ve düğüm ayrı sütun) |
| İç §3 (liste eksik: Q, δns, boyut-oran, P-Δ, kütle) | **DOĞRU** | §5b maddeleri |
| İç §4 (yasak iddia eklemeleri) | — | §1 yasak iddia listesi genişletildi |
| İç §6 (1 040 ↔ 964, V2f/V2i ilişkisi, sehim cümlesi) | **DOĞRULANDI:** betik: 1 050 CSV, 964 T = 0, 86 T ≠ 0; plandaki "1 040" yanlıştı. ABC 52 dosya / 11 vektör (iç hakem 12/59 → betik sayısı geçerli) | §2a düzeltildi; §3 V2f + V2i ilişkisi tek cümle; §4 sehim cümlesi |
| Dış **S2** (FE uyarı %0,3; kapı öncesi denetim; B1 sürekli As; B2/B3 iki sütun; B3 Av,min pilot) | — (Ö2 K1 sabit farkı Ö1'de görülmedi: V2c oran 1,000; Ö1 programı 0,17λ√f′c, Fy 420) **[ÇÜRÜTÜLDÜ 2026-11-22: V3 ölçümünde fc = 40 MPa gruplarında ETABS min Av/s 0,2380, program 0,2334 (ETABS/program 1,0197, +%1,97); fc = 30'da 0,2083 = 0,2083; bkz. §12.4]** | §3 kapı öncesi denetim, FE uyarı, B1 sürekli As, B2 iki sütun, B3 pilot notu |
| Dış **S3** (bağımsız kapatma: girdi ETABS, hesap bağımsız, kalibrasyon) | — | §6 genişletildi (kapasite zinciri sayfası, 68 kiriş + 12 kritik, lifsiz kalibrasyon) |
| Dış **S5** (öncelik; X0 ile hata ayıklama; ABC önemli) | — | §2 sıra; X0 pilot |
| Dış eksik riskler 1–10 | 1 (bit-bit marj eşleşmesi: eşleşme kuralı §2a/§8), 2 (V3-ORD), 3 (T-kesit güvensiz yön §5b.6), 5 (eşik sahipliği §başlık), 7 (tekrar koşu V3-REP), 8 (TS 500/ACI bağı §5b.7), 9 (dağılım V3-REP) işlendi; 4 (kazananın laneti) §1; 6, 10 mevcut | işlendi |

**Hâlâ açık (plan düzeyinde):** (1) ikili ↔ kaynak bağı (SOURCE_SHA256.txt, deterministik derleme garantisi yok); (2) lifli yol için resmî DLL regresyonu yok; (3) sarılma bölgesinde lif=0 kabulünün kaynak atfı; (4) fR karakteristik durumu ve S2; (5) ETABS kolon Ash/s çıktısının okunabilirliği (pilot); (6) A/B/C süre kararı (pilot); (7) IA kararları §9; (8) eşiklerin bağımsız onayı (Critic/IA).

## 12. Pilot O1-X0 durumu (2026-11-21, Claude Code fork; ham: `04_Results/ex1_v3/pilot_X0/`)

**Araç:** `03_Code_Execution/program_work/EtabsEx1_V3/` (EtabsProbe kopyası; EtabsProbe ve FemRcModel/FemCore/RcCore kaynakları değişmedi). DLL'ler donmuş `phase3_bin` kopyalarına `frozen/` üzerinden bağlanır (FemRcModel `c1a95951…`, FemCore `8da9dfd2…`, RcCore `14f84b75…`; SHA'lar `snapshots/SNAPSHOT_SHA256.txt`, derleme çıktısındaki DLL'ler aynı). Kaynak snapshot: `snapshots/*.vb.txt`. Kullanım: `EtabsEx1V3.exe --xfile=<44 tamsayı csv> --mode=evalonly|fe|design|beam|all --work=<ASCII dizin> --out=<dizin> [--fibre=1 --fibreprice=90 --fr=1.0 --nomag=1]`. Değişiklikler (EtabsProbe'a göre): vektör → `Ex1Problem.Decode` → `Ex1Evaluator.Evaluate` (türetilmiş rho/sınıf, programın kiriş donatısı, `V3Fibs`); kolon çubuk sayısı grup bazlı rho; kiriş donatısı programdan (`SetRebarBeam` analizden önce, log satırı); `fa` = Evaluate'in analizi.

**X0 (kaynak: `04_Results/phase2/plain_ABC/predesign_plain.txt` x0, `x0.csv`):** evalonly maliyet 1 664 920,8975715379 TL, T = 0, Q = 0,04989, driftG = −0,73689 (kaynak dosyadaki maliyetle aynı, tüm basamaklar). `evalonly_all.txt`.

**ETABS koşusu (mode=all, ≈ 9 dk; ETABS 22, iki oturum FE + iki tasarım + iki kiriş; ham `console_all.txt`)**, yalnız pilot/hata ayıklama, eşik yorumu yok:
- FE: statik G/Q/S (gross ve cracked) kuvvet farkı ≤ %0,039; periyot farkı 12 modda −%0,007…−%0,182; taban kesmesi Fx −%0,194, Fy −%0,187; köşe yer değiştirmesi ≤ %0,103; 116 eleman RS: EX ΔM3 %0,124 / ΔV2 %0,192, EY %0,077 / %0,076. (V3-FE kapı eşikleriyle bu belgede karşılaştırma yapılmadı; V3-G ve ΣFz için araç satırı henüz yok.)
- Kolon D/C: program/ETABS U1 ortalama 1,040 (min 0,988, maks 1,366); deprem birleşimlerinde min 1,038, maks 1,472. Joint/kolon kesmesi: JOINTSUM ETABS 0,427 ↔ program 0,418; ΣMnc/ΣMnb min ETABS 1,216 ↔ program 1,244; COLVESUM min 1,000.
- Kiriş: gerekli As program/ETABS üst 1,000–1,001, alt 1,000–1,048; Av/s deprem birleşimlerinde min 0,893 (!), maks 3,425.
- V3-ORD: "Joint check not done"/N/A sayısı 0; `SetDiaphragm ret=1` satırı her ETABS oturumunda var (toplam 6; V2i günlüklerinde de aynı, davranışı etkilemiyor görünüyor, **nedeni doğrulanmadı**).

**Henüz uygulanmayan/AÇIK (araç):** A/B/C üçlüsü (yalnız varsayılan V2i yolu ve `--nomag` C'ye karşılık gelen anahtar var; B için ETABS çerçeve tipi sabitleri doğrulanmadı), V3-G/ΣFz, V3-DR/V3-Q sonradan işleme, V3-N kiriş eksenel çekme, V3-B1b/B2b ETABS-DOĞRUDAN kapasite satırları, V3-REP tekrar koşusu, bant sayımı, kapı tablosunun betikle üretimi. Av/s min 0,893 (program < ETABS) incelenmeli (V3-B2b adayı). Süre: tam paket ≈ 9 dk/tasarım → Kademe 1 tüm tasarımlar için süre sorunu beklenmiyor.

### 12.2 Araç tamamlama, SetDiaphragm incelemesi ve Kademe 1 koşusu (2026-11-21/22, Claude Code fork; ham: `04_Results/ex1_v3/<kod>/{A,C}/`, `pilot_X0/run2/`, `diag/`)

**Araç v3 (`bin/Release_v3`, SHA-256 `a28e30c0…c58`; kaynak snapshot `snapshots/*_v3.vb.txt`, `SNAPSHOT_SHA256_v3.txt`; DLL'ler donmuş c1a95951/8da9dfd2/14f84b75):** eklenenler `Gates.vb` (V3-G kütle tablosu, V3-DR, V3-Q), `DesignBeam.vb` (her kiriş × birleşim için V3-B1b, V3-B2b, V3-N satırları, `VatMin` bayrağı), `--diag=diaph`; kapı tablosu betiği `tools/ex1_v3_gate_table.ps1` (eşikler §3'ten, değiştirilmedi), koşu zinciri `run_ex1_v3_kademe1.sh`, vektör betiği `04_Results/ex1_v3/make_vectors.sh`. X0 pilotu `Release_v2` (v3'ten yalnız `VatMin`/`atMin` günlük alanı eksik) ile koşuldu; X0 ilk koşu (v1) ↔ ikinci koşu (v2) aynı vektör: GUID ve simetrik eşit "worst" etiketi dışında tüm sayısal satırlar aynı (V3-REP tekrar koşusu **geçti**, yalnız X0 için).

**`SetDiaphragm ret=1` kök nedeni (`04_Results/ex1_v3/diag/diag_diaph.txt`):** yeni ETABS modelinde `D1` adlı diyafram zaten var (`GetNameList` n=1, "D1"); `SetDiaphragm("D1", False)` var olan ada çağrıldığı için 1 döner, D2–D4 ret=0, sonuç D1–D4 dördü de rijit (`semiRigid=False`). Davranışı etkilemiyor: FE kapıları (periyot, taban kesmesi, ΣFz) geçti. Hata kodunun resmî OAPI açıklaması okunmadı (davranışsal sonuç).

**Vektörler ve maliyet eşleşmesi (evalonly, program = kaynak CSV, tüm basamaklar):** P 1 386 277,2947 · F1 1 444 923,7820 (lif 158,38 kg) · P2 1 410 278,2311 · L0 1 393 165,1787 · **Z1** (F1 kesitleri, lif = 0) **T = 0**, maliyet 1 432 683,0196, yani lifsiz Z1 programca uygun ve F1'den ucuzdur (**DÜZELTİLDİ 2026-11-22:** önceki "F1'de lif dolgudur" ifadesi geçersiz. F1'de lif eğilme As'ını düşürüyor (By_S34 üst As 754,0 → 717,7 mm², −%4,8; Z1 ↔ F1, `O1-F1/A/console_all.txt`) ve çelik 10 619,55 → 10 590,33 kg (−29,22 kg); lif 158,38 kg × 90 TL/kg = 14 254,20 TL; net F1 − Z1 = 1 444 923,78 − 1 432 683,02 = **+12 240,76 TL** (`O1-F1/evalonly_stdout.txt`, `O1-Z1/evalonly_stdout.txt`). Bu tek tasarım, tek fiyat (90 TL/kg), tek fR için model sonucudur; "lif pahalı/ekonomik değil" iddiası **yasak**).

**A/B/C:** A (varsayılan, δns tüm kolonlarda) ve C (`--nomag=1`, yalnız kolon tasarımı) 5 tasarımın hepsinde koşuldu. **B kurulmadı:** B "program-sway katlarda Sway" idi; uygun (T = 0) tüm tasarımlarda Q ≤ 0,05 kısıtı programda sway kat bırakmaz, dolayısıyla B ≡ A olurdu; ETABS çerçeve tipi sabitlerinin `GetOverwrite` doğrulaması yapılmadı (tahmin yok).

**Kapı tabloları (`gate_table.md`, her tasarımın `A/` klasöründe; C için `C/`):** FE1–FE4, G (ΣFz), ORD, CD1, CD2, CD3, B1, B1b, B2b, N, CV, JT, DR, Q **5/5 tasarımda GEÇTİ** (O1-F1'de B1b ve V3-B2(i) aşağıda). **KALDI:** V3-SCWB (program ΣMnc/ΣMnb ETABS'ten +%2,35…+%2,47 yüksek, eşik +%2; **lifsiz 4/4 tasarımda KALDI (P, P2, Z1, L0); F1 satırı BİLGİ (lif katkısız ETABS, kapı dışı; plan §3 notu)**; marj raporlanır, plana göre BULGU, program/kampanya değişmez), V3-B3 (Av/s program/ETABS min P 0,735 · F1 0,634 · P2 0,592 · Z1 0,634 · L0 0,683, eşik 0,95) ve V3-B2(i) (gravite U1 Av/s: F1 0,940, P2 0,930, Z1 0,940, L0 0,939; P 0,981 geçti; eşik 0,98–1,02). **O1-F1 V3-B1b KALDI (max 1,0505, U1 By103): F1 lifli, ETABS-LİF-KATKISIZ, kapı dışı (§3 not); aynı kesitler lifsiz (Z1) B1b 1,0000 GEÇTİ.** CD3: ETABS kritik D/C programdan büyük değil (U1'de ±%1 içinde, deprem birleşimlerinde program daha yüksek).
| Tasarım | ETABS maks kolon D/C | B1b maks | B2b maks | SCWB program/ETABS−1 maks | DR fark | Q fark |
|---|---|---|---|---|---|---|
| O1-P | 0,457 | 1,0000 | 0,607 | +%2,38 | −%0,048 | +%0,014 |
| O1-F1 (lif katkısız) | 0,352 | 1,0505 | 0,618 | +%2,35 | −%0,053 | +%0,011 |
| O1-P2 | 0,403 | 1,0000 | 0,513 | +%2,47 | −%0,047 | +%0,013 |
| O1-Z1 | 0,352 | 1,0000 | 0,618 | +%2,43 | −%0,053 | +%0,011 |
| O1-L0 | 0,458 | 1,0000 | 0,576 | +%2,38 | −%0,056 | +%0,031 |

**Kapıların anlamı ve sınırları (iddia yok, BULGU/AÇIK):**
- **V3-REP bandı elde edilemedi:** ETABS maks D/C 0,35–0,46; 0,8–1,0 ve 0,8–1,2 bandında **0** bağımsız (tip × birleşim) satır (V2 R2 riski kapanmadı). "Kolon D/C kapıları optimum bölgeyi sınadı" yazılamaz; programda P-M kısıtı bu tasarımlarda aktif değil.
- **V3-N:** kiriş eksenel çekmesi 5 tasarımda tüm kiriş × birleşimde 0,00 kN (rijit diyafram; en büyük çekme sıfır) → ≤ %2 ihmal edilebilir. ETABS çıktısı "max P = 0,00" (0,01 kN altı), bu bir ölçüm çözünürlüğü.
- **V3-B2b istasyon eşlemesi ayrı sütun olarak ölçülemedi:** ETABS özet çıktısı istasyon bazında maksimumu verir (x = d / düğüm istasyonu ayrılamaz). B2b'nin "hepsi < 1" hükmü sağlanan Av/s'nin (sıklaştırma bölgesi aralığından) ETABS gereksiniminin 1,6–2,0 katı olduğunu gösterir; ETABS kapasite kesmesi bazı birleşimlerde yalnız Av,min verirse (VatMin) kapı o birleşim için ölçülemedi sayılır. **DÜZELTİLDİ 2026-11-22 (iç Critic §1b, ham `GATE-B` satırlarından yeniden sayıldı):** günlükteki `VatMin` bayrağı 5 tasarım × 5 birleşim × 68 kirişin hepsinde 0 yazıyor, **ama bayrak çalışmıyor** (`r.VMin` alanı OAPI'den dolmuyor; neden doğrulanmadı): ETABS `VreqETABS` değeri tam Av,min değerinde (0,23802 fc = 40; 0,20833 fc = 30) olan kiriş sayısı §12.4 tablosundadır (ör. P: U1'de 68/68, E411'de 27/68). Önceki "hepsinde ETABS Av,min'den büyük Av/s üretti" ve "V2c anomalisi kayboldu" ifadeleri **yanlıştı**; anomali sürüyor. B2b'nin "ETABS kapasite kesmesini üretti" okuması bu kirişler için geçersizdir.
- **V3-B3 / Av/s farkının olası nedeni (doğrulanmadı):** ETABS kapasite kesmesinin gravite bileşeni birleşimin G katsayısına bağlı görünmüyor; programın formülü TBDY gravite kısmını (1+ez)G + Q + 0,2S (E411) ve (0,9−ez)G (E412) ile kurar. Bu, ETABS/program oranının E411 ve E412'de farklı çıkmasıyla tutarlıdır ama ETABS içindeki yük birleşimi kuralı okunmadı; **DÜZELTİLDİ 2026-11-22 (iç Critic §1b, dış hakem (b)):** önceki "program tarafında risk değildir" cümlesi fazla güçlüydü. E412'de program kapasite-kesmesi gereksinimi ETABS'ten %26–41 düşük (güvensiz yön); sağlanan Av/s'nin ETABS gereksinimini aşması (B2b ≤ 0,62) bu 5 tasarımda kesme kısıtının aktif olmamasından, yani aralık/minimum detay kurallarından geliyor. "Bu 5 tasarımda aktif değil" doğrudur; "program formülü doğru/güvenli" yazılamaz (PCR adayı §12.4). Kapı eşiği değiştirilmedi; KALDI olarak kayıtlıdır.
- **V3-SCWB +%2,4:** program ΣMnc/ΣMnb ETABS'ten tutarlı biçimde ~%2,4 yüksek (satır min +%1,0, X0'da +%2,44); program oranının güvensiz yönde yüksekliği eşiği aşıyor; programın marj hesabı için bu fark makalede beyan edilir (düzeltme yok).
- **Etiketler:** P, P2, L0, Z1 = ETABS-DOĞRUDAN (lifsiz); F1 = ETABS-LİF-KATKISIZ (CV, SCWB, JT, B1b bilgi; doğrulama değildir). V3-DR/Q = UYGULAMA-BAĞIMSIZ. V3-G'nin kütle-tablosu karşılaştırması (X0: ETABS 7 456,726 kN ↔ FemCore TotalMass 7 319,794 kN, +%1,87; P: 6 843,626 ↔ 6 762,372 kN, +%1,2016, `O1-P/A/console_all.txt:1072`) **kapı değil**. "FemCore TotalMass mesnet düğümü kütlesini dışlar" açıklaması ÇIKARIM'dır (doğrulanmadı; dış hakem: etkin modal kütle ↔ FemCore dinamik kütle %0,1 içinde gösterilmedikçe "kütle uyuştu" yazılamaz). **ΣFz (G, Q, S) farkı 0,00000 % tautolojiktir** (aynı kiriş yükleri ETABS'e girildi; kimlik testi, bağımsız doğrulama değil).
- **Kademe 2/3 (F2, ABC, BTO1D, R10), R10, aktif kısıt marj tablosu ve V3-PAT (desenli yük) koşulmadı.**

### 12.3 Kademe 2 ham özet (2026-11-21, Claude Code fork; yorum yok; ham: `04_Results/ex1_v3/{O1-F2,O1-ABC,O1-BTO1D}/{A,C}/`, `gate_table.md`, `SHA256SUMS.txt`)
Araç/eşik/kapı betiği Kademe 1 ile aynı (v3, donmuş DLL'ler c1a95951 / 8da9dfd2 / 14f84b75; `tools/ex1_v3_gate_table.ps1` değişmedi). Koşucu: `03_Code_Execution/run_ex1_v3_kademe2.sh` (A: `mode=all`, C: `mode=design --nomag=1`; B kurulmadı, gerekçe §12). Vektör: `04_Results/ex1_v3/make_vectors_k2.sh`.

| Kod | Kaynak (SHA-256 `source.txt`) | Etiket | Program maliyeti (evalonly, c1a95951) ↔ kaynak CSV | T |
|---|---|---|---|---|
| O1-F2 | `phase2/fibre_A/ATO_fibre_fr1.00_run05.csv` (a2b418c2) | ETABS-LİF-KATKISIZ | 1 422 066,4286619541 = 1 422 066,4286619541 (**fark 0**; lif 321,13 kg) | 0 |
| O1-ABC | `phase3/ato_alldim/plain_ABC/ATO_plain_fr1.00_run01.csv` (c1a95951; en düşük tohumlu dosya; aynı maliyetli `fibre_ABC` run01 lif bayrağı 1, doz 0) | ETABS-DOĞRUDAN | 1 424 611,1976880247 = 1 424 611,1976880247 (**fark 0**) | 0 |
| O1-BTO1D | `phase2/plain_A/BTO_plain_fr1.00_run08.csv` (a2b418c2; phase2 en ucuz T = 0 lifsiz BTO) | ETABS-DOĞRUDAN | 1 437 114,7717251587 = 1 437 114,7717251587 (**fark 0**) | 0 |
F2 ve BTO1D phase2 (a2b418c2) kaynaklıdır; c1a95951 ile yeniden değerlendirme maliyeti bit-bit verdi (üç tasarım için sapma yok; yalnız bu üç vektörün maliyeti, lifli yol genel regresyonu değildir).

Kapı sonuçları (A koşusu; ölçüm sayıları dosyadan):
| Kapı | O1-F2 | O1-ABC | O1-BTO1D |
|---|---|---|---|
| FE1 / FE2 / FE3 (max, %) | 0,193 / 0,204 / 0,146 GEÇTİ | 0,151 / 0,196 / 0,125 GEÇTİ | 0,184 / 0,202 / 0,148 GEÇTİ |
| FE4 statik dM3 / RS (%) | 0,018 / 0,216 GEÇTİ | 0,014 / 0,184 GEÇTİ | 0,026 / 0,186 GEÇTİ |
| G (ΣFz), ORD, CD1, CD2, CD3, B1, B1b*, B2b, N, CV, JT, DR, Q | GEÇTİ (G 0,00000 %; CD2 min 0,982; B1b 1,0000) | GEÇTİ (CD2 min 0,984; B1b 1,0000) | GEÇTİ, **B1b KALDI** (1,0001, U1, By113) |
| V3-B2 (i) gravite Av/s program/ETABS | **KALDI** min 0,939 | **KALDI** min 0,939 | **KALDI** min 0,932 |
| V3-B3 deprem Av/s program/ETABS | **KALDI** min 0,683 (max 3,349) | **KALDI** min 0,679 (max 3,548) | **KALDI** min 0,599 (max 3,546) |
| V3-SCWB (+ güvensiz; eşik +%2) | **KALDI** max +2,38 % (min +0,56) | **KALDI** max +2,39 % (min +1,26) | **KALDI** max +2,54 % (min +1,40) |
| V3-CD3 U1 (ETABS ↔ program D/C) | 0,458 ↔ 0,454 | 0,379 ↔ 0,378 | 0,465 ↔ 0,463 |
| V3-REP bandı | ETABS maks kolon D/C 0,458; 0,8–1,0 bandında satır 0 | 0,379; 0 | 0,465; 0 |
| V3-B2b max / V3-N max | 0,5756 / 0,0000 | 0,5104 / 0,0000 | 0,5740 / 0,0000 |
| V3-JT (program/ETABS − 1) | −0,84…−0,26 % | −0,55…0,00 % | −0,53…−0,21 % |
| V3-DR fark / V3-Q fark | −0,056 % / 0,031 % | −0,049 % / 0,013 % | −0,052 % / 0,025 % |
(*) F2 ve ABC'de B1b = 1,0000 (kapı ≤ 1 → GEÇTİ), BTO1D'de 1,0001 (KALDI; sınırda, 1 ± yuvarlama düzeyi; kök neden incelenmedi). C koşuları (δns kapalı) için `C/gate_table.md`: FE ve gravite-tabanlı satırları ÖLÇÜLEMEDİ (mode=design), CD1–CD3, CV, JT, SCWB, ORD A ile aynı eğilimde. Kalan: aktif kısıt marj tablosu, V3-PAT, R10, V3-REP bandı (ETABS maks D/C bu tasarımlarda < 0,5), V3-B2b istasyon eşlemesi. Hakem turu k1 (iç/dış) tamamlandı; düzeltmeler §12.4'te; eşik değiştirilmedi.

### 12.4 Hakem turu k1 düzeltmeleri, Kademe 1+2 birleşik ham özet, iddia listeleri, açık işler (2026-11-22, Claude Code fork; belge düzeltmesi, ETABS/araç/eşik değişmedi)

**Dayanak:** iç Critic `06_Review_Audit/REVIEW_LOG/Review_Round_Ex1_v3_k1_ic.md` (**KOŞULLU ONAY**), dış hakem `…_k1_dis.md` (**BÜYÜK REVİZYON** "doğrulama" sunumu için; daraltılmış iddia + ek testlerle KÜÇÜK REVİZYON), `04_Results/ex1_v3/active_constraints.md`, `k1_followup.md`, §12.2–12.3 ham günlükleri. Bu bölümdeki sayılar `04_Results/ex1_v3/<kod>/A/console_all.txt` satırlarından **bu belgeyi yazan ajan tarafından yeniden sayıldı** (Python `-I`, `JOINT`, `GATE-B`, `SUMMARY`, `JOINTSUM` satırları); Critic'in sayılarıyla P/P2/Z1/L0/F1 için birebir eşleşti. Hakem kararları IA onayı yerine geçmez; ana metin bulgularına giriş yok (kural 10).

**Düzeltmeler (nerede ne değişti):** (1) §12.2'de "F1'de lif dolgudur" → net +12 240,76 TL, As −%4,8 (§12.2 vektörler paragrafı). (2) "VatMin/atMin = 0, V2c anomalisi kayboldu" → yanlış; bayrak çalışmıyor, anomali sürüyor (§12.2 B2b maddesi; §3 V3-B3 notu; aşağıdaki Av,min tablosu). (3) "V3-B3 farkı risk değildir" → "bu 5 tasarımda aktif değil; program formülü doğru/güvenli yazılamaz". (4) F1 SCWB/B1b/JT/CV satırları BİLGİ (kapı dışı); SCWB KALDI sayısı lifsiz tasarımlarla sayılır. (5) B1b = 1,0000 ve ΣFz = 0,00000 % tautolojik (aşağıda). (6) §3 V3-B2 / §11 "sabit farkı Ö1'de görülmedi" → fc = 40 MPa'da +%1,97. (7) Dış hakemin "F1'de lif dolgu" ifadesi ham veriyle uyuşmuyor (lif işlevsel: üst As −%4,8; net maliyet artıyor); iki hakem arasındaki bu fark iç Critic'in sayısal kontrolüyle çözüldü.

**A. V3-SCWB eşik aşım sayımı (program ΣMnc/ΣMnb ÷ ETABS − 1 > +%2; n = 48 birleşim × 2 doğrultu = 96; ETABS ilk = program x eşlemesi; ETABS-DOĞRUDAN `JOINT` satırları)**
| Tasarım | Etiket | > +%2 (n/96) | maks | min | medyan | ETABS min ΣMnc/ΣMnb (JOINTSUM) | program min |
|---|---|---|---|---|---|---|---|
| O1-P | lifsiz | 24 | +%2,38 | +%1,24 | +%1,63 | 1,206 | 1,226 |
| O1-P2 | lifsiz | 34 | +%2,47 | +%1,05 | +%1,78 | 1,242 | 1,266 |
| O1-Z1 | lifsiz | 64 | +%2,43 | +%1,34 | +%2,15 | 1,455 | 1,488 |
| O1-L0 | lifsiz | 24 | +%2,38 | +%1,25 | +%1,78 | 1,206 | 1,226 |
| O1-ABC | lifsiz | 80 | +%2,39 | +%1,26 | +%2,30 | 1,247 | 1,263 |
| O1-BTO1D | lifsiz | 38 | +%2,54 | +%1,40 | +%1,80 | 1,223 | 1,243 |
| O1-F1 | **BİLGİ** (lif katkısız ETABS) | 40 | +%2,35 | −%9,69 | +%1,83 | 1,455 | 1,405 |
| O1-F2 | **BİLGİ** (lif katkısız ETABS) | 20 | +%2,38 | +%0,56 | +%1,57 | 1,206 | 1,226 |
Lifsiz 6/6 tasarımda KALDI (eşik +%2, güvensiz yön); lifsiz tasarımların hepsinde min fark pozitif (sistematik, program oranı ETABS'ten yüksek). ETABS mutlak oranı 8/8 tasarımda ≥ 1,20 (en küçük 1,206, 1,2'ye +%0,5). Kampanya geneli (PROGRAM; `active_constraints.md` §2): 863 T = 0 tasarımda program SCWB marjı < 0,0125 olan 56, < 0,025 olan 194 (`all_T0_margins.csv`); bu, sistematik +%1,05…+%2,54 farkla ETABS'te < 1,2 çıkabilecek tasarımların var olduğunu gösterir (ÇIKARIM, ETABS'te sınanmadı). Bağlayıcı birleşimler çatı (kat 4) birleşimleridir (iç Critic §1a; `Checks.vb:115` çatı muafiyeti kapatılmış); çatı muafiyeti kaynak maddesi DOĞRULANAMADI.

**B. Av/s kapıları: ölçüm (SUMMARY satırları, ETABS-DOĞRUDAN + PROGRAM formülü) ve ETABS gerekli Av/s'nin tam Av,min olduğu kiriş sayısı (`GATE-B`, `VreqETABS` = 0,23802 fc 40 / 0,20833 fc 30; n = 68 kiriş/birleşim)**
| Tasarım | B2(i) U1 min (eşik ≥ 0,98) | B3 min E411/E412 (eşik ≥ 0,95) | Av,min kiriş: U1 | E411 (her yön) | E412 |
|---|---|---|---|---|---|
| O1-P | 0,981 GEÇTİ | 0,779 / 0,735 KALDI | 68/68 | 27/68 | 0/68 |
| O1-F1 | 0,940 KALDI | 0,692–0,710 / 0,634 KALDI | 61/68 | 10/68 | 4/68 |
| O1-P2 | 0,930 KALDI | 0,670–0,697 / 0,592–0,595 KALDI | 58/68 | 6/68 | 0/68 |
| O1-Z1 | 0,940 KALDI | 0,692–0,695 / 0,634 KALDI | 61/68 | 10/68 | 0/68 |
| O1-L0 | 0,939 KALDI | 0,734 / 0,683 KALDI | 61/68 | 14/68 | 0/68 |
| O1-F2 | 0,939 KALDI | 0,734 / 0,683 KALDI | 61/68 | 14/68 | 0/68 |
| O1-ABC | 0,939 KALDI | 0,729–0,737 / 0,679 KALDI | 61/68 | 16/68 | 0/68 |
| O1-BTO1D | 0,932 KALDI | 0,674–0,706 / 0,599–0,606 KALDI | 57/68 | 6/68 | 0/68 |
B2(i) 7/8, B3 8/8 tasarımda KALDI. **Kiriş başına sayım (eşik altı kaç kiriş) hesaplanamadı:** konsola yalnız ilk 14 kiriş satırı basılıyor, `GATE-B` satırlarında programın formül Av/s'si yok; yalnız SUMMARY min/max var (araç sınırı; yeni ETABS koşusu/araç sürümü gerektirir, A–D testleri, C). Min-Av/s sabit farkı: fc = 40'ta ETABS 0,2380 ↔ program 0,2334 (+%1,97; program/ETABS 0,9807, P eşiği 0,98'i 0,0007 farkla geçiyor), fc = 30'da 0,2083 = 0,2083 (`k1_followup.md` §2; Critic §1c). B3 min değerleri E412 birleşimlerinde, program kapasite-kesmesi talebi ETABS'ten %26–41 düşük (güvensiz yön); program ZeroVc = False gruplarda Vc kredisi veriyor, ETABS deprem Av/s'si Vc = 0 değerine yakın (ÇIKARIM; kök neden AÇIK; hakem hipotezleri: gravite katsayısı, Vc = 0 kuralı, Mpr donatısı, ℓn, istasyon, φ).

**C. Kademe 1+2 birleşik ham sonuç özeti (8 tasarım; etiket: PROGRAM = donmuş DLL, ETABS-DOĞRUDAN = ETABS çıktısı satırı, ÇIKARIM = iki kaynaktan okuma, BİLGİ = kapı dışı/kapıya katılmaz)**
| Kapı/konu | Sonuç (8 tasarım: P, F1, P2, Z1, L0 + F2, ABC, BTO1D) | Etiket / yorum sınırı |
|---|---|---|
| Program maliyeti ↔ kaynak CSV | 8/8 tüm basamaklar aynı, T = 0 | PROGRAM (kimlik; bağımsız değil) |
| FE1–FE4 (periyot, taban kesmesi, köşe yer değ., eleman kuvvetleri) | 8/8 GEÇTİ (8 tasarımda aralık, `gate_table.md`: FE1 0,142–0,193, FE2 0,165–0,205, FE3 0,121–0,148, FE4 statik dM3 ≤ 0,026, FE4 RS 0,156–0,216 %) | ETABS-DOĞRUDAN; **kimlik/yeniden üretim testi** (aynı model, aynı yük), "bağımsız doğrulama" denmez |
| V3-G ΣFz | 8/8 fark 0,00000 % | **tautolojik** (aynı yük girildi); BİLGİ |
| V3-G kütle tablosu | P +%1,2016 (6 843,626 ↔ 6 762,372 kN); X0 +%1,87 | BİLGİ, kapı dışı; mesnet düğümü kütlesi açıklaması ÇIKARIM |
| V3-ORD | 8/8 GEÇTİ (SetDiaphragm ret=1 zararsız; D1 var olan ad) | ETABS-DOĞRUDAN |
| V3-CD1, CD2, CD3 (kolon D/C) | GEÇTİ; ETABS maks D/C 0,352–0,465 (P 0,457, F1/Z1 0,352, P2 0,403, L0 0,458, F2 0,458, ABC 0,379, BTO1D 0,465) | ETABS-DOĞRUDAN; **kısıt aktif değil**, V3-REP 0,8–1,0 ve 0,8–1,2 bandında **0 satır** |
| V3-CV (kolon kesmesi program/ETABS) | min 1,000 (F1 1,089), medyan 2,000–2,212, maks 2,748–3,360 (n = 48/tasarım) | ETABS-DOĞRUDAN; program ETABS'in ~2 katı (muhafazakâr tanım farkı), "doğruladı" denemez; F1 BİLGİ |
| V3-JT (birleşim kesmesi program/ETABS − 1) | lifsiz 6 tasarımda −%0,55…0,00; F1 −%1,72…0,00, F2 −%0,84…−%0,26 (BİLGİ) | ETABS-DOĞRUDAN |
| V3-B1 (gerekli As program/ETABS) | P 1,000–1,024; Kademe 1 oran 1,000–1,049 | ETABS-DOĞRUDAN |
| V3-B1b (ETABS gerekli As ÷ sağlanan) | lifsiz tasarımlarda maks 1,0000 (GEÇTİ), BTO1D 1,0001 (KALDI, sınırda) | **tautolojik, sıfır marj**: programın sağladığı As çubuk seçimi değil, sürekli gerekli As (S34 gruplarında sağlanan = gerekli; S12'de minimum-As tabanı); "kapasite ≤ 1/marj var" yazılamaz. F1 1,0505: lif kredisi (üst As 754,0 → 717,7), BİLGİ |
| V3-B2b (ETABS gerekli Av/s ÷ sağlanan) | maks 0,510–0,618 | ETABS-DOĞRUDAN; sağlanan Av/s detay (aralık) kurallarından; U1'de ETABS Av,min (tablo B); "ETABS kesme kapasitesini üretti" okunamaz |
| V3-SCWB | tablo A | lifsiz 6/6 KALDI; F1/F2 BİLGİ |
| V3-B2 (i), V3-B3 | tablo B | KALDI (7/8, 8/8); kök neden AÇIK |
| V3-N | 8/8 Pt = 0,00 kN (≤ 0,01 kN çözünürlük) | ETABS-DOĞRUDAN; modelde rijit diyafram var |
| V3-DR, V3-Q | |fark| ≤ %0,056 (DR), ≤ %0,031 (Q); P: Q 0,04946 (ETABS) ↔ 0,04945 (program) | **UYGULAMA-BAĞIMSIZ** etiketi: aynı ETABS çıktısı + program tanımı; ETABS'te Q çıktısı yok; bağımsız doğrulama değil; Q limite %1,1 marj (P) |
| V3-REP | tekrar koşusu yalnız X0 (2 koşu aynı); Kademe 1/2'de yok; bağımsız satır bandı 0 | AÇIK |
| A/B/C | A ve C koşuldu; **B kurulmadı** | sapma (aşağıda) |

**D. Savunulabilir cümleler (iki hakem raporunun kesişimi; daraltılmış; her biri etiket + sayı + "kimlik/yeniden üretim" sınırı ile)**
1. "FemCore ve ETABS aynı modelde, aynı yük girdisiyle: periyot en çok %0,193, taban kesmesi (FE2) en çok %0,205, köşe yer değiştirmesi en çok %0,148, eleman kuvvetleri (RS) en çok %0,216 farkla uyuşuyor" (8 tasarım; kimlik testi; kaynak: `gate_table.md` FE1–FE4).
2. "Bu 8 tasarımda ETABS'te kolon P-M-M D/C ≤ 0,47; kısıt aktif değil." (aktif olmadığı da yazılır.)
3. "Lifsiz tasarımlarda ETABS gerekli kiriş As'ı programınkine eşit (oran 1,000–1,049); sağlanan As bu nedenle ETABS gereksinimini aşmıyor (B1b ≤ 1,0000, tautolojik sınır)" — "marj var" olmadan.
4. "Program ΣMnc/ΣMnb oranı ETABS'ten sistematik olarak +%1,05…+%2,54 yüksek (güvensiz yön; eşik +%2 aşıldı: BULGU); ETABS mutlak oranı ≥ 1,206."
5. "Program Av/s, E412 birleşimlerinde ETABS'in %59–74'ü (güvensiz yön); bu tasarımlarda kesme kısıtı aktif olmadığından sağlanan Av/s detay sınırından ETABS gereksiniminin ≥ 1,5 katı ve elle Vc = 0 gereksiniminin ≥ 1,2 katıdır." **[§12.5 düzeltmesi, 2026-11-22: "≥ 1,6 kat" geri alındı (iç Critic k2 §1d); kök neden: grup düzeyi Vc = 0 kusuru (PCR-28 taslağı) + ETABS 413,69 MPa eşdeğeri; "ölçüm tabanı farkı" cümlesi geri alındı]**
6. "Birleşim kesmesi program/ETABS −%0,55…0,00 (lifsiz 6 tasarım); DR ve Q post-process farkları ≤ %0,06 / %0,03 (UYGULAMA-BAĞIMSIZ, aynı ETABS çıktısı)."
7. "Kiriş eksenel çekmesi ETABS'te 0,00 kN (rijit diyaframlı model)."
8. "V3-REP tekrar koşusu yalnız X0 için tutarlı; D/C bandı elde edilemedi."
9. "Ö1'de uygun 863 tasarımın hiçbirinde program P-M D/C 0,547'yi geçmiyor (program marjı ≥ 0,453)" (PROGRAM, `active_constraints.md` §2).
10. Etkin bağımsız tasarım sayısı 5–8'den çok daha küçük (P ve L0/F1/Z1/F2 aynı kesit ailesi; hakem "2–3" diyor, bu sayı doğrulanmadı).

**E. Yasak iddialar (§1 listesine ek/teyit; iki hakem + `Review_Round_Ex1_v3_k1_*`)**
"ETABS Ö1 optimumlarını/tasarımlarını doğruladı", "tüm tasarımlar/optimumlar ETABS'te analiz edildi", "ETABS kolon P-M-M kısıtını (optimum bölgesinde) doğruladı/sınadı", "ETABS kiriş kesme tasarımını veya kapasite kesmesini doğruladı", "program formülü (Av/s) doğrulandı/güvenli", "ETABS kapasite oranları ≤ 1" ve B1b/B2b'den marj iddiası, "ETABS lifli tasarımı doğruladı" (F1/F2: ETABS lif bilmez), "lif dolgudur" ve "lif pahalı/ekonomik değil", "Ö1'de SFRC iddiası", "Q ≤ 0,05 / ötelenme ETABS'le bağımsız doğrulandı", "kütle ETABS'le uyuştu", "ΣFz ağırlığı doğruladı", "V2'de kapanan Av,min anomalisi çözüldü", "V3 R2 riskini kapattı", "program SCWB'yi ETABS'le uyuşturdu", "kazananın laneti kapatıldı", "V2 geçişleri bu ikili için de geçerli", herhangi bir algoritma/yöntem üstünlüğü, "optimum", "ACI uyumlu".

**F. Açık işler ve sapma listesi (öneri; hiçbiri IA kararı olmadan başlatılmış sayılmaz — çoğu mevcut "otomatik ilerle" yetkisi kapsamında ETABS'siz/ETABS'li ek teknik iş olarak önerilir, IA onayı gereken noktalar §9'a eklendi)**
1. **B koşusu yapılmadı** (gerekçe: uygun tüm tasarımlarda Q ≤ 0,05 ⇒ program-sway kat yok ⇒ B ≡ A; ETABS çerçeve tipi `GetOverwrite` doğrulaması yapılmadı). Plan D7 "A/B/C üçlüsü" Kademe 1 için kapıydı → **gerekçeli sapma, IA'ya bildirilecek**; dış hakem: ETABS'in kendi sway/non-sway sınıflandırması gösterilmedi.
2. **V3-REP:** tekrar koşusu yalnız X0; Kademe 1 (en az P) tekrar koşusu önerilir; SCWB, B1, B3, CD2 için dağılım (medyan, %95) tabloları eksik.
3. **V3-PAT:** desenli yük sayımı (gravite birleşiminin deprem birleşiminden büyük As/Av/s isteyen kiriş sayısı) ETABS'siz yapılabilir (`GATE-B` U1 ↔ E411/E412); yapılmadı.
4. **`SOURCE_SHA256.txt`** (ikili ↔ kaynak bağı) `04_Results/ex1_v3/` altında yok: AÇIK; lifli yol DLL regresyonu yok; sarılma bölgesinde lif = 0 kaynak atfı yok.
5. **Bağımsız lifli Excel** (`V3_fibre_independent_Ex1.xlsx`, kapasite zinciri sayfası) yok → F1/F2 için bağımsız hesap satırı yasak.
6. **ETABS testleri A–D (yapılmadı; sıra Kademe 2 sonrası):** A: ΣMnc ve ΣMnb ayrı okuma + mutlak ETABS oranı + elle Mnb (program/ETABS/el üç sayı); B: gravite sıfırlı deprem koşusu (P) + 3 kirişlik elle Ve tablosu (Mpr, wu, ℓn, Vc, φ); C: tüm kirişlerin Av/s satırlarını yaz (araç sürümü/SHA değişir, eşik değişmez; VatMin düzeltmesi ya da "bayrak güvenilmez" notu); D: Z1 için min Av/s formül kontrolü (0,2380 ↔ 0,2334; +%1,97).
7. **Aday tasarım ETABS koşusu:** `phase3/20k/plain_A/ATO_plain_fr1.00_run03.csv` (1 456 817,10 TL; program marjları: birleşim kesmesi 0,0937, SCWB 0,0095, Q 0,0013, P-M 0,4746; `active_constraints.md` §3). Plan §2a kuralı (kolon D/C 5/5 tasarımda aktif değil) tetiklendi; kampanya verisinde P-M, ötelenme, kesme ezilmesi kısıtının aktif olduğu tasarım **yok** (en küçük marjlar 0,453 / 0,545 / 0,629 / 0,413) → aday bulunamadı, bu bulgunun kendisi ("P-M kısıtı optimumda bağlayıcı değil") makalede yazılabilir; "aktif" eşiği planda tanımsızdı (öneri: marj < 0,05 ya da D/C ≥ 0,8).
8. **Zorlama (küçültme/stres) testi (tanı, uygunluk iddiası yok):** kolonları küçülten vektörler ya da gravite ölçeği (R8 mantığı ×1,5–2) ile D/C 0,8–1,3 bandında ≥ 30 bağımsız (tip × birleşim) satır; V2 R2 riskini kapatan tek yol (dış hakem). Q ≥ 0,045 ve SCWB ≈ 1,2 tasarımlarında ETABS P-Δ açık/kapalı ile bağımsız Q kontrolü.
9. **R10** (tabakalı rastgele ≥ 10 uygun tasarım; yalnız FE + kolon + SCWB + Q) seçim yanlılığı itirazının tek cevabı; Kademe 1+2 aynı kesit ailesinde olduğundan öncelikli.
10. **V3-B2b istasyon eşlemesi** ayrı sütun olarak ölçülemedi (ETABS özeti istasyon maksimumu).
11. **B3 için PCR adayı:** E412'de program Ve < ETABS (%26–41); "ETABS'in farklı yorumu" diye kapatılmaz; kampanya değişmez, ileriki model düzeltmesi olarak IA'ya sunulur (PCR yalnız IA onayıyla).
12. Sınırlamalar paragrafı için ayrı maddeler: T-kesit yok (SCWB güvensiz yön), desenli yük yok, sehim yok, TS 500/TBDY 7.2.4 sapması, Q ETABS'te yok, B ≡ A varsayımı.
13. Eşikleri yazan ajan ile onaylayan aynı; bağımsız onay Critic/IA (§başlık): iç Critic bu turda eşikleri değiştirmeden raporlanmasını olumlu buldu, bağımsız onay yine IA'dadır.

### 12.5 Hakem turu k2 düzeltmeleri, iddia listelerinin yeniden kesişimi, PCR-28 yönlendirmesi (2026-11-22, Claude Code fork; belge işi; ETABS/araç/eşik/program değişmedi)

**Dayanak:** iç Critic `06_Review_Audit/REVIEW_LOG/Review_Round_Ex1_v3_k2_ic.md` (**KOŞULLU ONAY**), dış hakem `…_k2_dis.md` (**BÜYÜK REVİZYON** "ETABS ile doğrulanmış uygunluk" sunumu için; **KÜÇÜK REVİZYON** daraltılmış "kimlik/yeniden üretim + belgelenmiş KALDI bulguları" sunumu ve kalan işlerle), `04_Results/ex1_v3/followup_etabs/REPORT.md` (k2 düzeltmeleri işlendi), `scwb_comp_steel_check.md`.

**Düzeltmeler (§12.4'e göre değişenler):**
| Eski ifade | Yeni durum | Kaynak |
|---|---|---|
| "fark ΣMnc tarafındadır" | **kanıtlanmadı, yasak**: ELLE ΣMnb = programın kendi formülü; ×1,2 testi sabit seviye farkını ayırt etmez; 10 çatı satırı (ölçekli/taban 1,032–1,051; J104/J124/J204/J224 bağlayıcı) çıkarımı çürütür; basınç donatısı katkısı +%1,35…+%3,89 (B1) aynı mertebede ama satır deseni uymuyor (bağlayıcı çatı satırlarında aşırı açıklıyor) | Critic §4; `scwb_comp_steel_check.md` |
| "V3-B3 KALDI'nın büyük kısmı ölçüm tabanı farkı" | **geri alındı**: yalnız aracın elle formülü (gerekli As) için; üretim programının grup Av/s'si ayrı kusur; P2_A 0,58–0,59 = grup-zarf kusuru | Critic §3 |
| "sağlanan Av/s ETABS gereksiniminin ≥ 1,6 katı" | **ETABS gereksinimine göre en az 1,53; elle Vc = 0 gereksinimine göre ≥ 1,2 (ikisi birlikte yazılır)**: sağlanan ≥ 157,08/120 = 1,309 mm²/mm (`BeamDesign.vb:152`, Ø20/Ø10 varsayım sabitleri); maks ETABS 0,794–0,858, maks ELLE 0,959 (P) / 1,081 (P2_A) / 1,090 (ACT1_A) | Critic §1d |
| "ETABS 60 ksi kullanıyor" (hiç yazılmadı ama aday) | **yasak**; **serbest:** "ETABS davranışı 413,69 MPa eşdeğeri" (H3b, gravite = 0: 0,9995–0,9999, 136/136 satır; tek parametreli post-hoc uyum; fyt ile Mpr'deki fy ayrışmıyor) | Critic §3; dış hakem (b) |
| Grup Vc = 0 "değerlendirme tercihi" | **program (tasarım kuralı) hatası, güvensiz yönlü** (ACI 318M-14 18.6.5.2 eleman bazlı; `BeamDesign.vb:136–144` grubun en büyük Ve'li kirişi için tek bool); bu kampanyada bağlayıcı değil (detay sınırı); 863 tasarım için etki kanıtlanamaz → PCR-28 taslağı | Critic §1; dış hakem (a) |
| "kampanya etkilenmedi" | **yasak**: yalnız beş-sekiz tasarımda ve ezilme sınırı içinde sınandı | Critic §1f |

**Savunulabilir cümleler (iki k2 raporunun kesişimi; §12.4 D'yi daraltır/günceller):** §12.4 D 1–4, 6–10 aynen; D5 yukarıdaki biçimde; ek: (11) "V3-REP O1-P için tekrarlandı: 27 satırın 17'si birebir, kalanı etiket farkı; sayısal değerler aynı (yalnız O1-P)"; (12) "gravite = 0 koşusunda aracın elle formülü (sağlanan As, Vc = 0, fyt eşdeğeri) ETABS Av/s ile 0,9995–0,9999 (68 kiriş × 2 birleşim; kök neden AÇIK)"; (13) "min Av/s fc = 40: ETABS ↔ program +%1,97, ABD biçimli ACI ifadesinin 60 ksi'ye dönüşümüyle %0,0 (fc = 30'da fark yok; B2(i) fc = 30 satırlarının nedeni AÇIK)"; (14) "program kiriş Vc = 0 kararını grup düzeyinde, en büyük Ve'li kiriş için verir; ACI 318M-14 18.6.5.2 eleman bazlıdır; beş ETABS tasarımında sağlanan etriye ETABS gereksiniminin ≥ 1,5 katı ve elle Vc = 0 gereksiniminin ≥ 1,2 katıdır" (sınırlama, nedeni belli).

**Yasak (§12.4 E listesine ek; kesişim):** "Av/s doğrulandı/güvenli", "ETABS kesme dayanımı 60 ksi/413,69 MPa kullanıyor", "fark ölçüm tabanından ibaret", "SCWB farkı ΣMnc tarafındadır / basınç donatısından kaynaklanır", "ETABS ΣMnb ELLE ile uyuştu", "SCWB'yi sağlayan optimumlar", "grup Vc = 0 kararı kampanya sonuçlarını etkilemedi", "≥ 1,6 kat güvenli", "detay kuralı gerçek donatıyı temsil eder", "kampanya etkilenmedi", "ETABS ile doğrulanmış uygunluk"; algoritma/yöntem üstünlüğü, "optimum", "ACI uyumlu".

**KÜÇÜK REVİZYON için kalan zorunlu işler (dış hakem (d); durum):** (1) 863 T = 0 havuzunun düzeltilmiş kesme değerlendiricisiyle çevrimdışı yeniden değerlendirmesi + düzeltilmiş O1-P'nin ETABS tablosu → **PCR-28 taslağı** (`PROGRAM_CHANGE_REQUESTS.md`), IA onayı bekler; (2) kolon D/C aktif tasarım/zorlama testi (≥ 30 satır, 0,8–1,3 bandı) veya "bağlayıcı değil, sınanmadı" beyanı → açık; (3) R10 → açık; (4) V3-PAT → açık (ETABS'siz sayım yapılabilir); (5) B koşusu/V3-REP → sapma/sınırlama (REP yalnız O1-P); (6) etiket disiplini → §12.4 + bu bölüm; (7) sınırlamalar paragrafı → §12.4 F12 (+ T-kesit yok, sehim yok, desen yok, TBDY 7.2.4/TS 500, Q ETABS'te yok, ETABS birleşim/kapasite kesmesi OAPI'den doğrudan değil, lif ETABS'te modellenmiyor). KABUL için ek: S2 sonucu temiz, kolon P-M aktif testi, ΣMnc/ΣMnb farkı nedeninin ayrıştırılması (hâlâ AÇIK).

**SCWB duyarlılık (dış hakem (c), kalibrasyon değil):** program ΣMnc ETABS'e kalibre edilmez; SCWB eşiğine ~%4 pay (1,20 → 1,248) uygulayan **duyarlılık koşusu** önerilir (gerekçe adayı: PMM ayrıştırması/basınç donatısı; neden AÇIK iken pay tavsiyesi); PCR-28 kapsamı dışı, IA kararı §9'a eklendi.

### 12.5 JT çevrimdışı yeniden değerlendirme (2026-11-22, Claude Code fork; PCR-29 taslağı girdisi)
863 T = 0 tasarım, donmuş ikili (c1a95951…) ile program JT oranı ve ETABS-uyumlu okuma (a: yön-bazlı kuşatma, b: min(ΣMpr;ΣMnc)/H [ÇIKARIM], c: katsayı ölçeği) yeniden hesaplandı (PROGRAM/ELLE; ETABS açılmadı). Sonuç: T > 0 olan 0/863; maks oran P 0,9643, ABC 0,9676; min marj 0,0357 / 0,0324; JT hiçbir tasarımda en dar kısıt değil (Q 784, SCWB 79); maliyet değişmez. "JT doğrulandı" yazılamaz (ETABS karşılaştırması yenilenmedi). Ham: `04_Results/ex1_v3/jt_offline/` (`JT_offline_report.md`, `jt_offline_863.csv`, SHA256SUMS.txt); araç `program_work/Ex1JtOffline/`; talep `PROGRAM_CHANGE_REQUESTS.md` PCR-29.

## IA ONAYI — Ö1 V3 (2026-11-22, gerçek kullanıcı mesajı: "ö1v3 ü onaylıyorum")
- Kapsam yorumu: Ö1 V3 doğrulama turunun (Kademe 1/2, zorlama SC1–SC7, R10, JT ayrıştırması/çevrimdışı, V3-PAT) **daraltılmış sunumla** kabulü; dış hakem KÜÇÜK REVİZYON (yalnız daraltılmış sunum), iç Critic KOŞULLU ONAY (stress_columns/REPORT.md düzeltmeleriyle).
- Değişmeyenler: "ETABS ile doğrulanmış uygunluk", "tüm optimumlar doğrulandı", "JT/kolon P-M-M/SCWB/B3 doğrulandı", "lifli tasarımı ETABS doğruladı" iddiaları hâlâ YASAK; lifli tasarımlar için ETABS lif katkısı yok. Bulgular bölümüne giriş S2 (SFRC deney verisi) ve açık kalemlerle birlikte kapanır; açık: V3-REP (P2/ACT1/Z1), B koşusu sapması, bağımsız lif Excel'i, SOURCE_SHA256.txt, PCR-27, hakem maddeleri (JT Vu/φVn, SCWB ΣMnc, lifli ayrı sınıf, güvenli/güvensiz işaret sütunu).
- Sunum: PCR-28/29a uygulandıktan sonra sürüm SHA'larıyla sınırlama paragrafı; 29b/29c yalnız beyan.
