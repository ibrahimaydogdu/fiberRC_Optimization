# Critic incelemesi: V3 kolon el hesabı, Adım 0 (program ↔ bağımsız el hesabı)

**Etiket:** Critic (kıdemli hakem), 2026-12-06. Girdi: `04_Results/ex3/v3_plan/handcalc/V3_HANDCALC_REPORT.md` (156 vaka), `handcalc_results.csv`, `tests_input.csv`, `tests_out/colcap.csv`, `etabs_single_column_cases.csv`; `03_Code_Execution/tools/v3_handcalc_col.py`; `V3_HANDCALC_PLAN.md`; program (salt-okunur): `program_work/RcCore/AciColumn.vb`, `RcCore/Aci.vb`, `FemRcModel/ColumnDesign.vb`, `Ex3ColCap/Program.vb`; bağlam `v2f/V2F_REPORT.md`, `v3a/V2F_ERRATA.md`, `v3a/V3A_REPORT.md`, `v3a/colsens/PM_ANCHORS_HAND.md`, `01_Literature/CODE_PROVISIONS_EVIDENCE.md` (A58), HANDOFF 218–220. Hiçbir proje dosyasına dokunulmadı; git'e yazılmadı. Hiçbir sayı makale bulgusu değildir.

## 0. Hüküm

**KOŞULLU ONAY.** Adım 0'ın betimsel sonucu (program, kendi D/C tanımının bağımsız koduyla 156 vakada ±%1 içinde örtüşüyor) benim bağımsız yeniden hesabımla da tutuyor. Rapor, çürütülebilir iddialarda büyük ölçüde dikkatli. Ancak (i) "≈ 7 puan" boşluğu yorumu ve "yüzey hipotezi" ETABS verisiyle desteklenmiyor, hatta aşırı öngörüyor; (ii) ön kayıt kuralı ancak bir tanım altında sağlanıyor ve bu söylenmiyor; (iii) T6 "φ geçişi" geçiş bölgesini gerçekte örneklemiyor; (iv) V3-4'teki 1,26'nın büyük olasılıkla baskın bileşeni (δns/talep tarafı) Adım 0 ve önerilen 40 vakalık ETABS turu tarafından hiç sınanmıyor. Bu dört nokta düzeltilmeden ETABS turuna geçilirse tur, asıl sorulan soruyu (neden 1,26) yanıtlamayacaktır. Aşağıda §6'daki ön koşullar.

## 1. Bağımsız yeniden hesap (madde b)

Kendi betiğim (scratchpad `crit_check.py`; `python -I` değil, yerel dosya import için; hesap kodu el hesabı betiğinden ayrı yazıldı): eş-dikdörtgen blok için **ızgara tabanlı** (1,5 mm hücre, kısmi kapsama rampalı) beton integrasyonu (kaynak betik Sutherland-Hodgman çokgen kırpma kullanıyor), ayrı kök bulma, programın D/C tanımı ve e_min varyantları. Ortak olanlar (bağımsız değil): bar yerleşimi (4 köşe, örtü 60 mm), e_min = 15,24 + 0,03 h, D/C tanımı (programın radyal doğrusal toplamı; yüzey için radyal OL/OC). Yani kapasite integrasyonu ve çözücü bağımsız; girdi kabulleri ortak.

| # | Vaka (V3-4 kesiti) | Benim EL-TANIM | CSV EL-TANIM | Benim EL-YÜZEY | CSV EL-YÜZEY | CSV PROGRAM |
|---|---|---|---|---|---|---|
| 1 | T1 C3 300×250 fc40, P = 1 262,586 kN | 0,80000 | 0,80000 | 0,80000 | 0,80000 | **0,80743** |
| 2 | T2a C1 300×300 fc40, P = 368,686, M3 = 46,221 | 0,56849 | 0,56848 | 0,53086 | 0,53067 | 0,56857 |
| 3 | T3 C2 350×300 fc40, P = 421,726, M3 = 39,957, M2 = 35,877 | 0,60749 | 0,60748 | 0,54375 | 0,54332 | 0,60754 |
| 4 | T6 C3 300×250 fc40, P = 78,912, M3 = 45,614 | 0,92142 | 0,92140 | 0,88758 | 0,88685 | 0,92146 |

EL-TANIM: fark ≤ %0,002 (4/4). EL-YÜZEY: +%0,04 … +%0,08 (bağımsız ızgara, kaynak betikten hep biraz yüksek; yüzey için kaynağın "≈ %0,1–0,5" tahmini bu 3 vakada tutuyor, bkz. madde d). Kaynak betiğin T1, T2a, T3, T6'daki sayıları **DOĞRULANDI**. (T2b, T3 diğer gruplar, n = 6 kesitler ve T1'in diğer kesitleri yeniden hesaplanmadı.)

Ek çapraz kontrol (rapora girmeyen, V2f verisiyle; madde f): ETABS PMM kuvvetleri (`v2f/colcap/colcap.csv`, e_min zaten içinde) ile benim doğrusal toplamım programı 4 hanede yeniden üretti (0,4800 / 0,7908 / 0,7907 vs program 0,4801 / 0,7909 / 0,7907) ve fiber yüzey şu değerleri verdi:

| Satır | program | benim yüzey | ETABS ratio | program/yüzey | **ETABS/yüzey** |
|---|---|---|---|---|---|
| mid E17 üst (C2 300×300 fc30) | 0,4801 | 0,4493 | 0,4650 | 1,069 | **1,035** |
| mid E15 üst | 0,7909 | 0,7267 | 0,7400 | 1,088 | **1,018** |
| n1 E13 üst (350×300) | 0,7907 | 0,7360 | 0,7510 | 1,074 | **1,020** |

## 2. Madde madde durum

| Madde | Durum | Gerekçe |
|---|---|---|
| a) Betik ACI 318-14'e doğru kodlanmış mı | **KISMEN (esas olarak DOĞRULANDI; üç çekince)** | φ (Tablo 21.2.2: 0,65 / doğrusal / 0,90; εty = fy/Es = 0,0021, üst 0,005; bağlı etriye): doğru, programla aynı. β1 (Tablo 22.2.2.4.3): doğru. εcu = 0,003: doğru. Po (22.4.2.2) ve φPn,max = 0,65·0,80 Po (Tablo 22.4.2.1): doğru. Net beton alanı düzeltmesi (basınç bloğu içindeki bar için −0,85 fc): doğru. Fiber integrasyon + eğik tarafsız eksen: kendi ızgara kodumla ±%0,1 içinde yeniden üretildi. Bar yerleşimi: kaynak betik programın `PerimeterCounts`/`MakeSection` mantığını birebir kopyalıyor (n = 4 köşe, n = 6'da 3+3); M2 için `sy` nesnesi (satır 251) tanımlı ama **kullanılmıyor** (`dcr_def(s, s, …)`), fiziksel yerleşimde 'v' ekseni kullanılıyor, bu doğru ve programın `transposed` yerleşimiyle denk. Çekinceler: (1) e_min tabanı 15,24 mm; ACI 318M-14 6.6.4.5.4 SI formu 15 + 0,03 h, 15,24 ABD birimi dönüşümü (`CODE_PROVISIONS_EVIDENCE` A58 zaten not etmiş). Betiğin başlık yorumu "15 + 0,03 h" diyor, kod 15,24 kullanıyor: tutarsız. (2) 6.6.4.5.4 ACI'de δns büyütme maddesinin içinde (ötelemesiz büyütme, A32/A58); "tüm kolonlara e_min" ETABS'in davranışı ve programın seçimi, ACI zorunluluğu değil. Rapor "ACI 318M-14 22.2/22.4.2.1/21.2.2 ile" diyor ve e_min'i ayrı sınırda belirtmiyor. (3) T6'nın φ geçişini gerçekten sınadığı iddiası geçersiz (madde g/Önemli-3). Programla ortak yanlış anlama: yerleşim, e_min tabanı, "her kolonda e_min", radyal-doğrusal toplam tanımı ortak kabullerdir; bunlar ACI'den türemiş "doğruluk" değil, programa uyum kabulüdür. |
| b) ≥ 5 vaka bağımsız yeniden hesap | **DOĞRULANDI (4 vaka + 3 ETABS-kuvvetli satır)** | §1. |
| c) +%0,93 açıklaması yeterli mi | **YETERSİZ; mekanizma bulundu ve doğrulandı (aşağıda)** | Bkz. §3. |
| d) Ön kayıt kuralı post-hoc mü; yüzey yorumu eşik/hassasiyet dayanaklı mı | **KISMEN** | Bkz. §4. |
| e) Yasak iddia kontrolü | **KISMEN (yasak sonuç ima edilmiyor; iki sınır eksik, bir ima sınırda)** | Bkz. §5. |
| f) 1,26 − 1,179 ≈ 7 puan | **YANLIŞ KURULMUŞ (iddianın biçimi HATA; 1,260 sayısı DOĞRULANDI)** | Bkz. §5-f. |
| g) Birim, kayma, N/A, kaynaksız sayı | **KISMEN** | Bkz. §7. |
| h) 40 vakalık ETABS seti yeterli mi | **YETERSİZ** | Bkz. §8. |

## 3. Madde c: +%0,93 (T1) açıklaması

Rapor: "Pn,max sınırına yakın örnekleme aralığı olabilir, DOĞRULANMADI". CSV'den şu görülüyor: T1'de PROGRAM/EL-TANIM oranı **P'den bağımsız sabit** (C3 için 0,2/0,5/0,8 Pcap'in üçünde 1,0093; mid C3 1,0091; ort C1 ve C3 1,0024), kesit başına sabit, 12 kesitin 6'sında > 1,000, hepsi aynı işaret. Bu bir "aralık gürültüsü" imzası değil, deterministik bir sapmadır. Mekanizmayı programın `ColCurve` yapısını Python'da birebir kopyalayarak doğruladım (160 noktalı c ızgarası c0 = 0,5 … 20 H, `pp ≥ PCap` olunca çıkış):

| Kesit (V3-4 C3, 4Ø20, fc40) | programın son eğri noktası M | gerçek köşe (φPn = φPn,max) M | e_min · φPn,max |
|---|---|---|---|
| 300×250, derinlik h = 250 (M3) | 33,44 kN·m | 36,78 kN·m | 35,89 kN·m |
| 250×300, derinlik 300 (M2) | 41,79 | 45,28 | 38,26 |

Program, φPn,max'a ilk ulaştığı c adımında (adım ≈ %4,6) durup köşe momentini **%9 düşük** kaydediyor. T1'de ışın (e_min eğriliği) köşeye çarpıyorsa (h = 250 yönü: 33,44 < 35,89 < 36,78) program köşe yerine moment bacağına düşüp D/C'yi P/φPn,max'ın %0,93 üstüne çıkarıyor; el hesabı köşeyi tam çözdüğü için 1,0000 veriyor. Işının köşeye göre konumu P'ye bağlı olmadığından sapma P'den bağımsız sabit çıkıyor. Bu, kaynak raporun sorusunu kapatır: sapma **program eğri örneklemesinin köşe kesikliğidir, muhafazakâr yönlüdür**.

Sonuçlar: (1) "örnekleme aralığı olabilir, DOĞRULANMADI" cümlesi yükseltilmeli; bu doğrulanmış bir program ayrıntısıdır (HESAP + program kodu okuması). (2) "> %1 sapma yok" bu 12 kesit için doğru, genel değil: köşe kesikliği, kesit/ρ ve fc'ye göre %9'a varan moment kaybı; ışının köşeye göre konumuna bağlı olarak D/C sapması %1'i aşabilir (üst sınır bu verilerle bilinmiyor). (3) Negatif uç (−%0,24; T2a/T2b, 7 vaka) doğrusal enterpolasyonun φ rampasındaki dışbükey kıvrım ve yuvarlama düzeyi, kaynak eşiğin altında kalıyor. (4) Test kümesi, köşenin etkili olduğu bölgeyi (moment varken 0,5–0,8 Pcap) hiç yüklemiyor (T2/T3 en çok 0,5 Pcap; 0,8 Pcap yalnız T1'de ve moment = e_min), yani programın en zayıf örneklenen bölgesi kapsam dışı. Bu, adım 0 için asıl eksik vakadır.

## 4. Madde d: ön kayıt kuralı

- Plan §3b: "vaka başına el ≈ program ≤ %1 → program sağlam"; Adım 2(iii): D/C iki tanımla (radyal = programın tanımı; PMM-oran, ETABS'e yakın). Eşik ve iki tanım sonuç görülmeden yazılmış: **post-hoc eşik değil**.
- Ancak rapor "≤ %1 ön kayıt eşiği sağlandı" derken yalnız EL-TANIM (programın kendi tanımının yeniden kodu) için sağlandığını söylemiyor. EL-YÜZEY'e göre aynı eşik **96/156 vakada aşılıyor** (> %5: 70; > %10: 44; CSV'den sayıldı). Plan "el" ile hangi D/C tanımını kastettiğini kuralda belirtmemiş; raporun seçimi (kuralı EL-TANIM'e bağlamak) makul ama bir tanım daraltmasıdır ve açıkça yazılmalı. Doğru dil: "program, kendi D/C tanımını %1 içinde yerine getiriyor (kodlama doğrulaması); tanımın kendisi (doğrusal toplam) fiber yüzeye göre %0–18 muhafazakâr (bu test kümesinde)".
- Yüzey hassasiyeti "≈ %0,1–0,5 (HESAP tahmini, ölçülmedi)": benim bağımsız ızgara kodum 3 vakada kaynak yüzeyle +%0,04…+%0,08 farklı. Tahmin bu 3 vakayla **destekleniyor** (yeterli dayanak değil, tahmin olarak kalabilir). Ancak yüzeyin kaynak betikte 72 açıyla örneklenmesi "kutupsal yarıçap interpolasyonu" yapıyor; yüzeyin üstüne konulmuş "1,000–1,179" aralığının üst ucu ±%0,1–0,5 hassasiyetle okunmalı.

## 5. Madde e ve f: yasak/yapılamaz iddialar, 1,26 yorumu

**e) Rapor "ACI uyumlu", "program doğrulandı", "program ETABS'ten muhafazakâr", "kolon D/C eşleşti" demiyor.** §3 sınırları (bağımsızlık, ETABS D/C yok, T5/T7, 156 ≠ 156 kanıt) doğru ve yeterli düzeyde. Eksik sınırlar:
1. **e_min kapsamı** ACI zorunluluğu değil, ETABS/program uyumu (§2-a çekince 2); T1/T2 sonuçları bu kabule dayanıyor.
2. **Test yük bölgesi:** D/C ≤ 0,965; D/C ≥ 0,9 yalnız 24 vaka, ≥ 1,0 yok; moment varken > 0,5 Pcap yok; T6 φ rampasının içini örneklemiyor (Önemli-3). "Program tüm kapasite bölgesinde ±%1" ima edilebilir; edilmemeli.
3. **Eski bağımsız çapa kaydı** (`v3a/colsens/PM_ANCHORS_HAND.md`, Po, φPn,max, dengeli nokta; ETABS kapasite noktası ↔ el eğrisi) yeni raporda anılmıyor; bu iş onun genişletmesi. Bu kayıtta ETABS'in kapasite momenti el eğrisinin %92–98,5'i çıkmıştı; yeni rapor bunu "ETABS yüzeyi fiber yüzeye eşit mi" sorusuna bağlamıyor.
4. **ETABS yerleşimi:** rapor L25 "ETABS'in kullandığı yerleşimle aynı olduğu V2f/V3a'da okunmuştur" diyor; okunan yalnız çubuk sayısı ve alanı (`BarAs` 314, `As` 1 257 mm²; V2F_ERRATA #1). Çubuk konumu/örtü ETABS'ten geri okunmadı; cover eşlemesi (ETABS cover c ↔ d′ = c + 20) V3a'da ÇIKARIM etiketli. Cümle fazla.
5. "Program yüzey D/C'sine eşit ya da büyük (1,000–1,179)" doğru; ancak "1,000" alt sınırı P = 0 ve e_min'siz vakalardan geliyor ve yorumda "program her zaman muhafazakâr" gibi okunabilir. V3A_REPORT §4b'de N = 8'de program/ETABS 0,998–1,002 (programın ETABS'ten düşük olduğu satırlar) var: genel muhafazakârlık söylenemez.

**f) "≈ 7 puan" yorumu.**
- 1,260 sayısı **DOĞRULANDI**: `colnoex_V3-4.csv` G13/E10 `prog_dcr_noexempt` = 0,53432 ve `dc_columns_V3-4_P00_G.csv` G13/E10 `etabs_dcr` = 0,42419 → 1,2596; aynı kombinasyon (G13, `etabs_pmm_combo` G13), aynı eleman, aynı kesit (C3, kat 2). Muafiyetli program değeri 0,51811 → 1,2214; yani δns "muafiyeti" yalnız 3 puan. Uç kuvvet eşleşmesi (FEM ↔ ETABS ≤ %0,004) kombinasyon düzeyinde, istasyon/uç eşlemesi yok.
- "1,26 − 1,179" **çıkarma geçersiz**: 1,179, T3'ün (P = 0,5 Pcap, M3:M2 = 0,4:0,3 kapasite, δ = 1, e_min pasif) en büyük program/EL-YÜZEY oranı; 1,26 ise gerçek yükte (bilinmeyen P/M açısı, δns dahil) program/ETABS. Farklı yükler, farklı payda (fiber yüzey vs ETABS). Oranlar çarpımsal (1,260/1,179 = 1,069), "puan" farkı değil.
- Daha önemlisi **fiber-yüzey hipotezi ETABS verisiyle sınanabilir ve aşırı öngörüyor**: yukarıdaki üç V2f satırında program/yüzey = 1,069–1,088 iken program/ETABS = 1,033 / 1,069 / 1,053 (n1 satırında 1,051–1,053); yani ETABS fiber yüzeyin **%1,8–3,5 üstünde** (daha az kapasite). ETABS yüzeyi = fiber yüzey değil; fark %2–3,5 düzeyinde ETABS'e özgü. Bu 3 satır neredeyse tek eksenli (ikincil = e_min ≈ 4 kN·m), yani en gevşek durum; iki eksenli yüklerde ETABS/yüzey bilinmiyor. "Hipotez; DOĞRULANMADI" ifadesi doğru, ama rapor eldeki ETABS verisiyle zaten sınanabilecek hipotezi sınamadan bırakmış.
- V3A_REPORT §4b: aynı ETABS kuvvetlerinde program/ETABS N = 4'te 1,02–1,07, N = 8'de 0,998–1,014. Kapasite tarafındaki fark, aynı kuvvetlerle en çok ≈ 1,07. V3-4 G13/E10'daki 1,26 (muafiyetli 1,22) bu kapasite farkının (≈ 1,07 çevresi) çok üstünde. **ÇIKARIM:** kalan ≥ 1,14–1,18 çarpanı büyük olasılıkla talep tarafı (programın δns/e_min'i vs ETABS'in), yani Adım 0'ın δ = 1 ile hiç dokunmadığı yer. Bu çıkarımın kendisi kesin değildir (V2f satırları mid/n1 tasarımları; V3-4 G13/E10'un ETABS PMM kuvveti okunmadı). Sonuç: "≈ 7 puan açıklanmadı" cümlesi eksik; asıl açıklanmayan şey ≈ 18 puandır ve ETABS PMM kuvvetleri okunmadan (V2f yöntemi) ayrıştırılamaz.

## 6. Bulgular (önem sırası) ve düzeltilecek cümleler

Satır numaraları `V3_HANDCALC_REPORT.md`'ye göredir.

### Kritik
**K1. "≈ 7 puan" ve yüzey-hipotezi (L20).** Sorun: §5-f. Düzeltme: "V3-4'teki en büyük oran 1,26 bu testlerdeki en büyük orandan büyük: kalan kısım ≈ 7 puan açıklanmadı" cümlesini şununla değiştir: "Karşılaştırma geçerli değildir (farklı yük, farklı payda; oranlar çarpımsal). V3-4 G13/E10 için ETABS PMM kuvvetleri okunmadan talep/kapasite ayrıştırılamaz. V2f satırlarında (ETABS kuvvetleriyle) program/ETABS 1,02–1,07 ve ETABS/fiber-yüzey 1,02–1,035; yani ETABS yüzeyi fiber yüzeye eşit değil." "Bu, V3'te gözlenen program > ETABS yönlü farkın bir bileşenini açıklayabilir" cümlesi korunacaksa bu sayılarla birlikte ve "kapasite tarafındaki fark bu veriyle en çok ≈ 1,07" kaydıyla.

**K2. Adım 0 ve ETABS turu 1,26'nın büyük olasılıkla baskın bileşenine (δns/talep) dokunmuyor (L27, L33–35, `etabs_single_column_cases.csv`).** T5 kapsam dışı ve ETABS turunda da yok; mevcut 40 vaka yalnızca kapasite (φ, yüzey, yerleşim) karşılaştırır. Bu haliyle tur "1,26'nın nedeni" sorusunu yanıtlayamaz, yalnızca kapasite tarafının payını (≤ ≈ 1,07 beklentisi) kapatır. Düzeltme: L27'ye "T5 kapsam dışı olduğundan Adım 0 V3-4'teki 1,26'nın (muhtemelen) baskın bileşenini sınamaz" cümlesini ekle ve sıradaki adımlara (L33–35) T5 ve G13/E10 gerçek kuvvetleriyle ayrıştırmayı ekle (§8).

### Önemli
**Ö1. Ön kayıt kuralının hangi tanım altında sağlandığı (L18, başlık).** "≤ %1 ön kayıt eşiği; > %1 sapma 0" → "program, kendi D/C tanımının bağımsız koduyla ±%1 içinde (EL-TANIM). Aynı eşik EL-YÜZEY'e göre 96/156 vakada aşılır (> %5: 70, > %10: 44); eşik tanım-eşleşmeli karşılaştırma için geçerlidir ve 'program sağlam' hükmü EL-YÜZEY'e genellenmez."

**Ö2. +%0,93 açıklaması (L18).** "Pn,max sınırına yakın örnekleme aralığı olabilir, DOĞRULANMADI" → "Program ColCurve'ün 160 noktalı c ızgarası φPn,max köşesinde M'yi ≈ %9 düşük kaydediyor (V3-4 C3, h = 250: 33,4 vs 36,8 kN·m; Python'da yeniden üretildi); e_min ışını köşeye çarptığında D/C P/φPn,max'ın %0,93 (V3-4 C3) üstüne çıkıyor; sapma P'den bağımsız ve her zaman muhafazakâr. Genel üst sınır bilinmiyor." Ayrıca "moment varken 0,5–0,8 Pcap" vakaları ekle (§3-4).

**Ö3. T6 "φ geçişi" etiketi yanlış (L6, L16).** V3-4 C3 (300×250, fc40) için M = %90 kapasite noktasında εt = 0,00791 (P = 0,05 Pcap) ve 0,00643 (0,12 Pcap): **φ = 0,90 platosu**, geçiş rampası değil (benim hesabım). Rampa içi (0,0021 < εt < 0,005) yaklaşık 0,2 < P/Pcap < 0,5 aralığına düşüyor ve hiçbir vakada yok (T2'de 0,2 Pcap εt ≈ 0,0050 sınırında, 0,5 Pcap'de φ = 0,65). Düzeltme: T6 "gerilme-kontrollü yüksek M" olarak yeniden adlandır; φ rampası için P/Pcap = 0,30–0,40 vakaları ekle (programın doğrusal enterpolasyonunun dışbükey kıvrımı ve ETABS'in φ tanımı için en bilgilendirici bölge).

**Ö4. ETABS yerleşim cümlesi (L25).** "aynı olduğu … okunmuştur" → "ETABS'te çubuk sayısı ve alanı geri okundu (4 × 314 mm²); çubuk konumu/örtü ETABS'ten okunmadı (cover eşlemesi V3a'da ÇIKARIM)".

**Ö5. e_min kapsamı ve 15,24 mm (L20–21, betik başlığı).** Rapora sınır ekle: "e_min tabanı programla aynı 15,24 mm (ACI 318M SI: 15 mm); e_min'in tüm kolonlara uygulanması ETABS/program davranışıdır (ACI 6.6.4.5.4, büyütme maddesi içindedir)". Betik L1/L202 yorum–kod uyumsuzluğu düzeltilmeli (yorum 15 + 0,03 h, kod 15,24).

**Ö6. Test yük bölgesi sınırı (L24–29).** "Test yükleri D/C ≤ 0,965; ≥ 0,9 yalnız 24 vaka; moment varken > 0,5 Pcap yok; D/C ≥ 1 bölgesi yok" cümlesi ekle.

### Küçük
**Ki1.** Bağımsızlık cümlesi (L24): "φ eğrisi, β1, … ACI maddelerinden kodlandı" doğru; "fiber integrasyon yalnız kısmen bağımsız (aynı ajan, program kaynağı okunduktan sonra); iki bağımsız kod (Critic ızgara kodu) bu 4 vakada ±%0,002 (tanım) / ±%0,08 (yüzey) tuttu" eklenebilir (Critic kodu da ortak kabuller taşıdığını belirtmek şartıyla).
**Ki2.** L21 "program e_min'i bir eksende, tek tek uygular (max(a, b))": doğru; ayrıca ETABS PMM kuvvetlerinde ETABS'in diğer eksene e_min'i eş zamanlı eklediği V2f satırlarında görülüyor (minör ≈ 3,7–4,0 kN·m = P·24,24 mm). Bu, program varyant (b) ile aynı davranış; ACI A58 "about each axis separately" ifadesi bu okumaya izin verir ama belirsizdir: not ekle.
**Ki3.** `etabs_single_column_cases.csv` sütun adı "M3_kNm(major,depth h)": C3 300×250 için h = 250 < b = 300, yani M3 zayıf eksen; "major" etiketi yanıltıcı. "M3 (derinlik h), M2 (derinlik b)" yaz.
**Ki4.** L28: "yüzey D/C hassasiyeti ≈ %0,1–0,5 (HESAP tahmini, ayrıca ölçülmedi)" → "bağımsız ızgara integrasyonu 3 vakada +%0,04–0,08 farklı (Critic, 2026-12-06)".
**Ki5.** `run_exe` kodunda `capture_output=True` ve `check=True`: program hatası sessiz kalmaz; fakat `tests_input.csv` etiketi "i|tag" biçimindedir ve program çıktısı satır sırasıyla eşleniyor (`res[i]`); sıra kayması koruması yok (etiket eşleşme kontrolü eklenmeli). 156 satırda etiket sırası doğru (kontrol edildi, ilk/son satırlar).

## 7. Madde g: birim, kayma, N/A, kaynaksız sayı

- Birimler: CSV başlıkları birimli (`P_kN`, `M3_kNm`, `M2_kNm`), D/C boyutsuz; betikte N, mm, MPa → kN, kN·m çevrimi doğru (P/10³; M/10⁶). **DOĞRULANDI.**
- Sütun kayması: `handcalc_results.csv` 13 sütun, 156 satır, tutarlı; `tests_input.csv` ve `colcap.csv` satır sırası eşleşiyor. N/A: yok.
- Rapordaki tüm aralıklar (−%0,24…+%0,93; tablo §2'deki 15 aralık; V3-4 alt küme T3 1,117–1,179 n = 6, T2a 1,000–1,159 n = 9) CSV'den yeniden üretildi: **DOĞRULANDI**. "1,000" değeri T2a V3-4 alt kümesinde P = 0 vakalarının tanım gereği 1,0000 olmasından gelir (alt küme "aralığı" bilgilendirici değil).
- Kaynaksız sayı: ETABS D/C yok; 0,4242/0,5343/1,260 plandan geliyor ve CSV'lerle çakışıyor. "≈ %0,1–0,5" hassasiyet tahmini (Ki4). Kural 11 (anti-hallucination): rapordaki sayılar ya CSV'den ya da betikten; ACI madde numaraları (22.2, 22.4.2.1, 21.2.2, 6.6.4.5.4) `CODE_PROVISIONS_EVIDENCE.md`'de DOĞRULANDI etiketli (A58 alıntı + sayfa).

## 8. Madde h: ETABS tek-kolon turu için 40 vaka

**YETERSİZ**, şu nedenlerle:
1. **Çift sayım:** C1 (300×300) ve mid C2 (300×300) kare olduğundan T2a ≡ T2b (vaka 1/2, 3/4, 5/6; 31/32, 33/34, 35/36): 6 yinelenen vaka; etkin ≈ 34.
2. **Eksik vakalar:** (i) **T5 δns** (K2): ETABS'te "non-sway" tek kolon, programın DeltaNs(lu/r > 22, Cm = 1, βdns) ile aynı lu, uç momentler; en az 3 narinlik (lu = 3 000, 4 000, 5 000 mm) ve βdns ayarı. (ii) **T7 çubuk sayısı** (N = 8; 3+3): V3a'da program/ETABS N = 4'te 1,02–1,07 iken N = 8'de 0,998–1,014: yerleşim, bilinen en iyi ayırt edici değişken, 40 vakanın hepsi N = 4. (iii) **T1 saf eksenel / Pn,max** (0,5 ve 0,8 Pcap; ETABS φPn,max ve e_min davranışı; köşe bölgesi: Ö2/§3). (iv) **φ rampası içi** (P/Pcap ≈ 0,30–0,40; Ö3). (v) **Moment varken yüksek eksenel** (0,5–0,8 Pcap). (vi) **Gerçek V3-4 G13/E10 kuvvetleri** (H1 plan §2; ETABS PMM kuvvet okuma, V2f yöntemi): 1,26'nın tek doğrudan sınaması. (vii) **T3 farklı açı** (M3:M2 yalnız 4:3; ETABS yüzeyine karşı doğrusal toplam farkı 1:1'de en büyük; P = 0'da iki eksenli vaka yok). (viii) **T4 küçük M** (e_min tek başına) ve çekme (Pu < 0).
3. **Ayrıştırma kuralı için kontrol koşulları:** ETABS tek elemanda δns ve e_min **kapatılamaz**; vaka kümesi, e_min'in baskın olmadığı (T2 P = 0, T6, T3) ve δns'nin 1 olduğu (kısa lu) alt kümeyi açıkça işaretlemeli; ETABS'te ayarlar (Sway/Non-sway, PatLLF, lu faktörü) kayda geçmeli. ETABS ratio 3 hane yuvarlıysa (V2F_ERRATA) D/C ≈ 0,5'te belirsizlik ≈ %0,1–0,2: ≤ %1 karar eşiği için yeterli, ama vaka başına ratio ondalıkları (4–5 hane) tercih edilmeli (ETABS çıktı hassasiyeti teyit edilmeli).
4. **Karar eşiği:** ETABS'e karşı ayrıştırma kuralı (plan §4 Adım 3) "el ≈ ETABS ≤ %1": ETABS yüzeyi fiber yüzeyden ≥ %2 farklı çıkacağı bilindiğinden (§5-f), EL-YÜZEY'e karşı %1 eşiği ETABS turunda büyük olasılıkla aşılacak; ön kayıtta "ETABS/EL-YÜZEY ≤ ?" için beklenen aralık (V2f'den 1,018–1,035) şimdi yazılmalı, tur sonucu görülmeden.

## 9. ETABS turuna geçmeden önce yapılması gerekenler

1. L18, L20, L25, L27–28 ve başlık cümlelerini §6'ya göre düzelt; özellikle K1 ("≈ 7 puan" çıkarması kaldırılsın, V2f ETABS/yüzey sayıları eklensin).
2. Raporda ve ek materyalde ön kayıt kuralının tanım-bağlı olduğunu yaz (Ö1); EL-YÜZEY için "program sağlam" denmez.
3. 40 vakalık listeyi güncelle: yinelenen kare-kesit vakalarını çıkar; T1 (0,5/0,8 Pcap), moment + 0,5–0,8 Pcap, φ rampası (0,30–0,40 Pcap), N = 8 (T7), T3 farklı açı (1:1, P = 0 dahil), T5 (≥ 3 lu); T6'yı yeniden adlandır.
4. Ön kayıt (ETABS sonuçları görülmeden): (a) ETABS ≈ program ≤ %1 ve ETABS ≈ EL-YÜZEY ≤ %1 için beklenti (V2f'ten ETABS/yüzey 1,018–1,035, N = 4); (b) hangi sonuç hangi karara gider (δns payı ayrı).
5. G13/E10 (ve H2, H3) gerçek ETABS PMM kuvvetleri V2f yöntemiyle okunmadan (araç, IA oturumu) "1,26'nın nedeni" iddiası kurulmaz.
6. Betik: 15,24 yorum–kod tutarsızlığı; sıra/etiket eşleştirme kontrolü; `sy` kullanılmayan nesnenin kaldırılması (çalışmayı değiştirmez, okunabilirlik).
7. Program kodu değişmez; köşe kesikliği için PCR önerisi (ColCurve c ızgarasına φPn = φPn,max kök noktasını eklemek) IA kararıdır; bu rapor otomatik tetiklemez.

## 10. Yapılabilir / yapılamaz (bu tur için)

| Yapılabilir | Yapılamaz |
|---|---|
| "Programın kolon D/C'si, kendi tanımının bağımsız koduyla (4 vaka Critic ızgara kodu dahil) ±%1 içinde; T1'deki +%0,93 program eğri örneklemesinin köşe kesikliğidir, muhafazakâr yönlüdür" | "Program doğrulandı"; "kolon kapasitesi ACI ile doğrulandı"; "ön kayıt eşiği sağlandı" (tanım belirtilmeden) |
| "Programın doğrusal toplamı fiber P-Mu-Mv yüzeyine göre bu test kesitlerinde %0–18 muhafazakâr" | "ETABS yüzeyi = fiber yüzey"; "fark nedenini açıkladı"; "7 puan kaldı" |
| "ETABS PMM kuvvetleriyle (V2f, 3 satır): program/ETABS 1,03–1,07, ETABS/fiber-yüzey 1,02–1,035" (tek tasarım, tek kesit tipi, neredeyse tek eksenli) | "program ETABS'ten muhafazakâr"; "1,26'nın nedeni kapasite tarafıdır" |
| "Adım 0 δ = 1 ile yapıldı; T5 ve T7 kapsam dışı" | "T6 φ geçişini doğruladı" |

## 11. Kontrol listesi (AUDIT_CHECKLIST kırmızı çizgileri, bu iş için)

Tablo bütünlüğü (Excel): bu rapor ek materyal, makale tablosu değil [uygulanmaz]. N/A hücre: [HAYIR, yok]. Birim: [EVET]. ETABS'te doğrulanmamış optimum: [uygulanmaz; optimum yok]. Koddan farklı formülasyon: [HAYIR; el kodu programın tanımıyla örtüşüyor, ortak kabuller listelendi]. Kaynaksız sayı: [Ki4 dışında HAYIR]. Numaralama/atıf: [uygulanmaz]. Düz sayı tutarlılığı (özet ↔ tablo): [EVET].

**Son hüküm: KOŞULLU ONAY.** ETABS turu, §9 madde 1–4 ve 5'in planı yapılmadan başlamamalı; IA onayı olmadan sonraki aşamaya geçilmez (kural 10).
