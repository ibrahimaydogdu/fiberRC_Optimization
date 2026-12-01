# Ö3 V3a raporu: T3 DLL, dd bağımsızlık, P75 ucuz testleri, kolon kapasite duyarlılığı, v5_gate_table.py (2026-11-23)

**Etiket:** İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. Girdi: `Review_Round_Ex3_V2f_ic.md`, `_dis.md`, `04_Results/ex3/v2e/*`, `v2f/*`. **Bu tur tanıdır: "doğrulandı" denmez, GATES_V5 DONDURULMADI (taslak kalır), N2 ETABS koşusu YAPILMADI, pilot (WP-8) yok, hiçbir sayı makale bulgusudur denmez.** Git yok. Donmuş dosyalar/DLL'ler (GATES_FROZEN/V3/V4, T1 `8ddbb862…`, T2 `f4f8ab4c…`, çekirdek DLL'ler, v2d/v2e/v2f ham sonuçlar, V2F_REPORT, GATES_V5_DRAFT, N2_PLAN_v2) **değişmedi** (SHA'lar `SHA256SUMS.txt`). ETABS 22.6.0.4035, **tek örnek, seri** (başka ETABS süreci yoktu; iş bitince 0 süreç). Etiketler: **ETABS-DOĞRUDAN / FEM / HESAP / ÇIKARIM / AÇIK**.

**Çalışma kararları (görev metninden):** K1 ph/8 açık; K2 `NoNonSwayExemption` + dd tek DLL'e çalışma-zamanı bayrağı, DLL varsayılanı kapalı, kampanya/N2/V3 = bayrak AÇIK (A sütunu); K3 T2-1b kodlanmadı; K4 dd şartlı; K5 max kabul; K6 2^8 eklenmedi; K7 SHA T3 regresyonundan sonra.

## 0. Özet

| Görev | Sonuç | Etiket |
|---|---|---|
| (1) T3 DLL | `Ex3ModelT3`: iki bayrak, 182/182 test, bayraklar kapalı = T2 **20/20 bit-bit**; açıkken farklar beklenen yerlerde; **FE süresi dd +%33,8 (K4(b) eşiği %10 AŞILDI → IA'ya sorulur)**, noex +%5,0 | FEM |
| (2) dd bağımsızlık | ayrı kodlu zarf (ham desen kuvvetleri + Python): program/ALL **V2f ile 0,00 farkla aynı**; program/F642dd ≥ 1 **yapı gereği** (kimlik); "kapsama 1,000" dili düştü | FEM + HESAP |
| (3) P75 | basit 2 açıklıklı kirişte PatLLF = 1 Mu **elle desen değerinin %16 üstü**; L faktörü taraması: Mu(p, L) **p·L çarpımına** bağlı (K ∝ L, kare değil); E27 onset tutarlı; **mekanizma AÇIK** | ETABS-DOĞRUDAN + HESAP |
| (4) Kolon | uç noktalar (Po, φPn,max, φMn(P=0)) elle = program; programın D/C'si bağımsız elle kodla 4 hane yeniden üretildi (**doğrusal-toplam biaksiyel**); ETABS aynı P–M için N = 4'te program/ETABS 1,02–1,07, **N = 8'de 0,998–1,014**; tek d′ hepsini kapatmıyor; **neden AÇIK** | ETABS-DOĞRUDAN + FEM + HESAP |
| (5) v5_gate_table.py | yazıldı; eşikler kuru koşudan önce sabit; V2d/V2e/V2f verisiyle kuru koşu: V4 ile **120/120** durum aynı, V2E CD3 sayıları **4/4** yeniden üretildi | HESAP |
| (6) V2F_ERRATA | 10 madde | belge |
| (7) kayıtlar | HANDOFF, EX3_SPEC §24, PROJECT_STATE, PCR-Ö3-T3 | belge |

## 1. T3 DLL (Ex3ModelT3; PCR-Ö3-T3 taslağı)

- **Kaynak:** `program_work/Ex3ModelT3/` = `Ex3ModelT2` + `Design3D.vb` (`ColumnCheck3D.NoNonSwayExemption`, `Ex3ModelT2N`'den) + `Combos3D.vb` (`RcCombos3D.IncludeDD`, `Ex3ModelT2D`'den); diğer 5 kaynak dosya T2 ile **bayt aynı**. `Ex3ModelT3.Tests` (T2 testleri + `T3Tests.vb` 7 yeni), `Ex3DumpT3` (env `NOEX=1`, `DD=1`; `time` modu). **Ex3Model.dll (T3) SHA-256 `0828f28fe8f91e9227ea211b805605fb2530d25c5554ff40fd02a3e181a23477`**; T2 `f4f8ab4c…` ve T1 `8ddbb862…` bu turda yeniden hesaplandı, değişmedi.
- **Birim testler (`tests_exT3.txt`):** 182 PASS, 0 FAIL (T3a varsayılanlar False; T3c bayrak kapalı tekrar değerlendirme bit-bit; T3d muafiyetsiz maliyet ≥; T3e T değişmez; T3f dd kombinasyon sayısı 23 → 43 → 23; T3g dd maliyet ≥).
- **Regresyon (`regress/REGRESS_TABLE.md`; 10 tasarım: mid, big, min, ort, n1, n2, n5, n6, n7, n9; forces + summary = 20 dosya):**

| T3 kolu | forces T2 ile aynı | summary T2 ile aynı | not |
|---|---|---|---|
| bayraklar kapalı | 10/10 | 10/10 | **= T2, 20/20 dosya bayt-bayt aynı** |
| yalnız NoNonSwayExemption | 10/10 | 1/10 | farklar yalnız `col` (21), `maxG` (13), `cost` (2 tasarım) satırlarında; v2f `noex/on` (T2N) ile **20/20 aynı** |
| yalnız dd | 0/10 | 0/10 | kombinasyon 23 → 43 (beklenen); v2f `dd/on` (T2D) ile **20/20 aynı** |
| ikisi açık | 0/10 | 0/10 | yeni referans (V3a `regress/t3_both`) |

- **FE süresi (`time/TIME_TABLE.md`; 10 tasarım, 7 tekrar medyan, 2 tur, ETABS çalışmıyorken):** kapalı 663,0 ms/10 tasarım; noex 695,9 (**+%5,0**); dd 886,9 (**+%33,8**); ikisi 954,6 (+%44,0). **K4(b) eşiği (≤ %10) dd için aşıldı.** IA'ya soru: kampanyada dd kapalı (yalnız nihai optimum kontrolünde) mi, açık (bütçe ≈ 1/3 azalır) mı? Dış hakem seçeneği: "dd yalnız nihai optimum kontrolü". DLL varsayılanı kapalıdır; kampanya konfigürasyonu IA kararına kadar **noex AÇIK, dd KAPALI** olarak yazılabilir (bu bir öneridir; N2/kampanya bu turda yok). Etiket: FEM-SÜRE, tek makine, FE süresi kampanyadaki x dağılımında değişebilir.
- **Kampanya konfigürasyonu kaydı (öneri):** `NoNonSwayExemption = True`; ACI-muafiyetli tek-FE yeniden değerlendirme her nihai optimum için raporlanır (BİLGİ sütunu X).

## 2. dd bağımsızlık kontrolü (`dd_indep/DD_INDEP_TABLE.md`; yorumsuz tablo)

- **Yöntem:** VB aracı `Ex3DdIndepDump` yalnız **ham desen kuvvetlerini** (D: 1,2 × (SW+G); C: 1,6 L × QP, kat × panel × istasyon; aile/zarf kodu YOK) yazar. `tools/v3a_dd_indep.py` F642 ailesini (ACI 318M-14 6.4.2: alternatif açıklık + mesnet komşu iki açıklık) ve zarfı **ayrı kodla** üretir; **programın zarfı** T3 dökümlerinin gerçek gravite kombinasyonu istasyon kuvvetlerinden (`regress/t3_off|t3_dd`) yeniden kurulur.
- **Küme karşılaştırması (2×2 panel, tek kat):** F642 (ayrı kod) 9 farklı alt-küme; programın 11 dd durumu; F642 alt-kümeleri **programın durum listesinin alt-kümesi** (fark yok); programın F642'de olmayan 2 durumu (dama A/B). **Sonuç: F642dd'ye karşı program oranı ≥ 1 yapı gereğidir**; bağımsız bilgi yalnız program/ALL.
- **Sayılar (10 tasarım; eleman minimumu; Ex3PatAciD oran tanımı):** program/ALL M3(+) kapalı 0,963–0,970 → dd açık **0,969–0,977**; M3(−) 0,993–1,000 (değişmedi); V2 0,997–1,000; **T 0,581–0,667 (değişmedi)**. Ayrı-kod ↔ V2f raporu farkı: **0,00e+00**.
- **"Elle 2–3 kiriş"** yerine tüm 24 kirişin ayrı kodla yeniden üretimi yapıldı (daha güçlü ve otomatik); el hesabı (kâğıt) yapılmadı: dürüst not. ("kapsama 1,000" dili kullanılmaz.)

## 3. P75 ucuz testleri (ETABS tek örnek, seri; `p75/P75_V3A_TABLES.md`; **mekanizma AÇIK**)

### 3a. L çarpanı taraması (n1 G01 E21 Middle alt yüz Mu; kN·m; ETABS-DOĞRUDAN)

| etkin L faktörü (1,6 × lscale) | PatLLF 0 | 0,5 | 1,0 | K = Mu(1,0) − 48,33 | K / K(1,6) | L/1,6 |
|---|---|---|---|---|---|---|
| 1,6 (V2f ve V3a tekrarı: **aynı**) | 96,6710 | 103,6671 | 159,0005 | 110,6705 | 1,000 | 1,000 |
| 1,0 | 78,5446 | 82,9171 | 117,5005 | 69,1705 | **0,625** | 0,625 |
| 0,8 | 72,5024 | 76,0005 | 103,6671 | 55,3371 | **0,500** | 0,500 |
| 0,5 | 63,4392 | 65,6255 | 82,9171 | 34,5871 | **0,313** | 0,3125 |

- **Okuma (HESAP; ÇIKARIM yorum):** (i) D0 = 48,33 sabit varsayımıyla K, L faktörüyle **doğrusal** ölçekleniyor (kare değil: 0,391/0,250/0,098 olurdu). (ii) **Mu yalnız p × L çarpımına bağlı:** (L = 1,6, p = 0,5) = (L = 0,8, p = 1,0) = **103,6671**; (L = 1,0, p = 0,5) = (L = 0,5, p = 1,0) = **82,9171** (4 hane). (iii) Aynı E27 için ölçek aynı (Mu(1,0) 93,813 / 68,813 / 60,480 / 47,980). Bu "çarpan bir kez uygulanıyor" ile tutarlıdır; **"çift sayım / ETABS yanlış" DENMEZ** (bu bir çarpım bağımlılığı gözlemidir; mekanizma okunmadı). Tek tasarım, tek eleman çifti.
- **PL 0 satırı** L ile değişir (kombinasyon momenti; 1,2D + 1,6·L_etkin deseni): kontrol: V2f PL 0, 0,5, 1,0 değerleri bu turdaki L = 1,6 tekrar koşusuyla **4 hanede aynı** (ETABS tekrarlanabilirliği, 3 nokta; ham stdout karşılaştırması).

### 3b. E27 onset testi (V2f ETABS verisi; model iç hakem hesabından)

Model `max(M_komb; 27,15 + 66,67 p)` (0,45/0,5/1,0'dan; eşik 0,417): G01 E27 Middle **0,42'de ETABS 55,1468 vs model 55,1514** (M_komb 54,9381'in üstünde: onset 0,42'de başlamış); 0,45: 57,1468 vs 57,1515; 0,5: 60,4801 vs 60,4850; 1,0: 93,8134 vs 93,8200. Yalnız 0,42 modelin **dışı örnek (out-of-sample)** noktasıdır ve tutuyor (fark 0,0046 kN·m); iç hakem hesabının kaydı olduğundan ön yazım değildir. **"G01 E21'de desteklenmedi" (dış hakem hipotezi) dili korunur**; E27'de de ek "1,2D + 1,6L + p·1,6L" hipotezi sınanmadı (yalnız onset).

### 3c. Elle çözülür basit kiriş (b = 250, h = 450, C30, 6 m açıklık, wd = 20, wl = 15 kN/m, özağırlık 0; U1 = 1,2D + 1,6L; **canlı yük tüm açıklıklarda**; SDC A; ETABS-DOĞRUDAN `Concrete Beam Flexure Envelope`)

| model | PatLLF | ETABS Mu(+) Middle | elle tüm-yüklü M+ | elle desen M+ (canlı yalnız 1. açıklık) | ETABS/elle desen |
|---|---|---|---|---|---|
| 1 açıklık (basit mesnet) | 0 ve 1 | 216,000 (iki PatLLF'de aynı) | 216,000 | 216,000 | 1,000 |
| 2 açıklık | 0 | 121,827 | 121,500 | 142,594 | 0,854 |
| 2 açıklık | 0,5 | 121,827 (değişmedi) | | | 0,854 |
| 2 açıklık | 0,75 | 138,932 | | | 0,974 |
| 2 açıklık | **1,0** | **165,200** | | | **1,159** |
| 2 açıklık, wl = 30 | 0 / 1 | 182,740 / **272,450** | 182,250 | 225,000 | 0,812 / **1,211** |
| 2 açıklık, wl = 7,5 | 1 | 112,682 | 91,125 | 101,531 | **1,110** |

- **Elle hesap (Euler–Bernoulli; HESAP):** 2 eşit açıklık, tüm-yüklü M+ = 9/128 w L² = 121,5; mesnet = wL²/8 = 216; canlı yalnız 1. açıklık M+ = 142,594 (x = 2,625 m). ETABS PL 0: 121,827 (+%0,27; kayma deformasyonu, h/L = 1/13) ve mesnet 215,129 (−%0,4): **ETABS kombinasyon değeri elle ile uyumlu**.
- **Bulgu (ETABS-DOĞRUDAN + HESAP):** 1 açıklıkta PatLLF etkisiz; 2 açıklıkta PL 0,5'te etkisiz (onset > 0,5), 0,75'te +%14, 1,0'da +%36. **PL = 1,0'da ETABS Mu(+) elastik desen üst sınırının (142,6; hiçbir canlı yük deseni bunu aşamaz) %16 (wl = 15), %11 (wl = 7,5), %21 (wl = 30) üstünde.** Model `Mu = max(M_komb; D0 + K·p)` ile D0 = 60,91 (= 1,2D orta momenti, ETABS PL-0 değerinin yarısı) sabit, K = 104,29 (p = 1,0'dan) ile **p = 0,75 tahmini 139,13 vs ETABS 138,93 (−%0,14)**; K (wl = 30) / K (wl = 15) = 2,03 (≈ 2). Bu, n1 G01 E21 gözlemiyle aynı yönde ve **model-bağımsız basit geometride** de gözlendi (2 açıklık). K ≈ 0,97 × (1,6 wl L²/8 = 108) olduğu not edilir (ÇIKARIM; mekanizma iddiası YOK).
- **Yapılamaz:** "ETABS yanlış / çift sayım"; "P75 mekanizması bilindi"; "ETABS'in ACI 6.4.3.3 yorumu"; CSI belgesinin PatLLF tanımı bu turda **okunmadı** (AÇIK; iç hakem tavsiyesi 3 ayrı iş).

## 4. Kolon kapasite duyarlılığı (3 kolon / 6 satır; mid E17 (kat 2), mid E15, n1 E13; hepsi C2 = 4Ø20; tek tasarım; **genellenmez**)

### 4a. Örtü / d′ duyarlılığı (FEM-only; `colsens/colsens.csv`)

Program D/C ÷ ETABS ratio (V2f PMM verisi; d′ = bar merkezi mesafesi):

| satır | d′ 45 | 50 | 55 | 60 (program) | 65 | 70 | oranın 1,000 olduğu d′ (doğrusal) |
|---|---|---|---|---|---|---|---|
| mid E17 G01 üst | 0,935 | 0,968 | 1,001 | 1,033 | 1,063 | 1,093 | **54,9 mm** |
| mid E17 G01 alt | 0,925 | 0,958 | 0,991 | 1,023 | 1,055 | 1,096 | **56,4** |
| mid E15 G11 üst | 0,988 | 1,016 | 1,043 | 1,069 | 1,093 | 1,116 | **47,2** |
| mid E15 G11 alt | 0,986 | 1,013 | 1,040 | 1,065 | 1,089 | 1,111 | **47,6** |
| n1 E13 G10 üst | 0,985 | 1,009 | 1,032 | 1,053 | 1,072 | 1,089 | **48,2** |
| n1 E13 G10 alt | 0,984 | 1,008 | 1,030 | 1,051 | 1,070 | 1,087 | **48,4** |

**Tek d′ altı satırı birden kapatmıyor** (55–56 mm: E17 satırları; 47–48 mm: E15/E13). Yön: program ETABS'ten yüksek (muhafazakâr).

### 4b. ETABS tarafı duyarlılık (ETABS-DOĞRUDAN; mid; PatLLF 0; `colsens/COL_ETABS_SENS.md`; ETABS `SetRebarColumn` cover 30/50 ve N = 8 (3+3 yüz çubuk)) ↔ program (eşleme ÇIKARIM: ETABS cover c ↔ d′ = c + 20)

| kolon, uç | ETABS ratio taban (cover 40, N = 4) | cover 30 | cover 50 | **N = 8** | program/ETABS (taban) | cover 30 | cover 50 | **N = 8** |
|---|---|---|---|---|---|---|---|---|
| E17 üst | 0,465 | 0,423 | 0,507 | **0,400** | 1,033 | 1,064 | 1,003 | **1,013** |
| E17 alt | 0,477 | 0,435 | 0,520 | **0,413** | 1,022 | 1,050 | 1,005 | **1,014** |
| E15 üst | 0,740 | 0,702 | 0,773 | **0,552** | 1,069 | 1,071 | 1,068 | **1,002** |
| E15 alt | 0,830 | 0,789 | 0,867 | **0,612** | 1,066 | 1,067 | 1,064 | **0,998** |

- Talep (P, MMajor, MMinor) 3 koşuda **birebir aynı** (ETABS: rebar talebi değiştirmiyor; beklenen). **ETABS As geri okuma:** 4 köşe çubuğu (`BarAs` 314 mm², `As` 1 257 mm²); N = 8'de ETABS NR3 = NR2 = 3 kabul edildi.
- **Okuma:** E15 satırlarında program/ETABS cover 30/40/50'de **sabit ≈ 1,065–1,071** (ETABS ve program d′ ile aynı hızda değişiyor) → **d′ farkı bu satırlarda nedeni değil**; E17'de program/ETABS cover ile değişiyor (ETABS ratio hızı programdan büyük). **N = 8'de program/ETABS 0,998–1,014**: fark donatı düzenine bağlı (N = 4'te 1,02–1,07). Bu, kapasite farkının **donatı düzeni / biaksiyel yüzey** ile ilgili olduğuna işaret eder (ÇIKARIM); nedeni **AÇIK**. N = 8'de program ETABS'e **eşit (E15 alt 0,998 < 1: program %0,2 düşük)**: "program her zaman muhafazakâr" denmez.

### 4c. Elle P–M üç çapa noktası ve radyal D/C (`colsens/PM_ANCHORS_HAND.md`; bağımsız Python, program kodu kullanılmadı; HESAP + FEM + ETABS)

| kesit (b × h, 4Ø20, d′ 60) | Po (kN) elle = program | φPn,max (kN) elle = program | φMn(P = 0) (kN·m) elle = program | dengeli φMn: elle / program |
|---|---|---|---|---|
| 300 × 300 | 2 790,743 | 1 451,187 | 54,133 | 81,607 / 80,574 (−%1,3: yalnız φ(εt = εy) kesişimi; program 0,65, elle 0,658) |
| 350 × 300 (M3 / M2) | 3 173,243 | 1 650,087 | 55,622 / 66,008 | 90,619 / 89,472; 111,737 / 110,322 |

**Üç çapa (Po, Pn,max, φMn(P=0)) elle ile program arasında birebir (≤ 1e-3 bağıl); dengeli noktada %1,3 fark yalnız φ tanımından (εt = εy anında).** ETABS'ten bu çapa noktaları **doğrudan okunamadı** (ETABS OAPI'de P–M yüzey tablosu bu turda bulunamadı: AÇIK); yerine altı ETABS ratio'sunun **radyal kapasite noktaları** kullanıldı (ÇIKARIM).

Radyal D/C (HESAP; ETABS tablosundaki M zaten e_min içerir):

| satır | ETABS ratio | elle uniaksiyel (baskın yön) | elle biaksiyel **doğrusal toplam** (programın RadialDcr tanımı, ayrı kod) | program D/C | ETABS/elle-uni | program/elle-doğrusal |
|---|---|---|---|---|---|---|
| mid E17 üst | 0,4650 | 0,4118 | 0,4800 | 0,4801 | 1,129 | 1,000 |
| mid E17 alt | 0,4766 | 0,4201 | 0,4873 | 0,4874 | 1,134 | 1,000 |
| mid E15 üst | 0,7400 | 0,7255 | 0,7908 | 0,7909 | 1,020 | 1,000 |
| mid E15 alt | 0,8304 | 0,8144 | 0,8845 | 0,8846 | 1,020 | 1,000 |
| n1 E13 üst | 0,7510 | 0,7358 | 0,7907 | 0,7907 | 1,021 | 1,000 |
| n1 E13 alt | 0,8382 | 0,8213 | 0,8807 | 0,8807 | 1,021 | 1,000 |

- **Programın D/C'si ayrı kodla 4 hanede yeniden üretildi (HESAP):** programın değeri **doğrusal toplam** biaksiyel kuralının sonucudur; ETABS ratio'su uniaksiyel elle değerin yalnız ×1,02 (baskın-M satırlar) ve ×1,13 (E17: küçük M2/M3 karışımı) üstünde. **Bu, program/ETABS farkının (N = 4) büyük kısmının biaksiyel birleştirme kuralından geldiğine işaret eder (ÇIKARIM)**; ancak N = 8'de program (doğrusal toplam) ≈ ETABS (0,998–1,014) olduğundan, **ETABS biaksiyel cezası donatı düzenine bağlı görünüyor (4 köşe çubuğu: küçük; 8 çubuk: doğrusal toplama yakın)**. ETABS biaksiyel yüzey tanımı dokümandan/API'den **doğrudan okunmadı**; "kapasite farkının nedeni bilindi" DENMEZ. **Yön:** N = 4'te program D/C ETABS'ten yüksek (muhafazakâr); N = 8'de ≈ eşit; 3 kolon/tek tasarım, genellenmez.
- **Önceki "aday nedenler"in durumu (dış hakem §2(3)):** (ii) basınç donatısı altı beton alanı ve (i) φ/Pn,max: **program = elle** (çapalarda; elenmedi ama program hatası bulunmadı); (iii) örtü/d′: tek değer hepsini kapatmıyor; (iv) radyal/biaksiyel tanım: **program doğrusal-toplam**, ETABS yüzeyi AÇIK; (v) yuvarlama ihmal edilebilir.

## 5. `tools/v5_gate_table.py` (GATES_V5 TASLAK ile; **DONDURULMADI**)

- **Eşikler (betik başı `THR`; kuru koşudan ÖNCE sabit; kuru koşu sırasında DEĞİŞTİRİLMEDİ):** B1 0,98–1,10; B1b ≤ 1 + R-TOL; KESME-B 0,98–1,02; KESME min dolu eleman 6 ve CD1 dolu 0,97 ve **CD3 iki yönlü 0,95–1,10**, satır ≥ 0,90, üst BİLGİ 1,15, CD2 0,95. **Köken etiketi: "n1–n9'dan türetildi, post-hoc kalibre"** (B1/B1b/T tanımları V4'ten aynen); N2 hold-out DEĞİL.
- **Sütunlar:** A = kampanya (NoNonSwayExemption AÇIK; ACI kesme d); B = ETABS-hizalı (kesme: ETABS sabitleri + Vu uç, "**hesap yeniden üretimi**"); X = BİLGİ (muafiyetli). **Karar hücreleri: B/P00 (kimlik) ve A/P00 (kullanım)**; gerisi BİLGİ. **CD3 A sütununda GEÇTİ eşleşme kanıtı sayılmaz** (yönlü işaret sayıları yazılır). **V5-MAX = BİLGİ** (kirişte yeniden kontrol totolojik; betik V5-P75'i BİLGİ yazar). Her satır **dolu/boş** sayısı yazar; boş geçiş "GEÇTİ" değildir. **Durdurma/karar ağacı taslağı** betik çıktısının sonunda (B/P00 KALDI → DUR + PCR + N3; A/P00 CD1 KALDI → DUR; CD3 üst bant → BİLGİ; BOŞ-GEÇİŞ → "ölçülemedi"; ayar yok, N3 + yeni dondurma).
- **Kuru koşu (`gates_dry/V5_GATE_TABLE_DRY.md`, `v5_gate_summary_dry.csv`; V2d/V2e/V2f verisi, N2 DEĞİL):** (a) V4 özeti ile B1, B1b ve KESME-A(=V4-B2) durumları **120/120 aynı**; (b) V2E_REPORT §5 kritik-satır oranları (muafiyetli → muafiyetsiz) mid 0,993 → 1,065, n1 0,993 → 1,051, ort 1,002 → 1,052, big 0,995 → 0,995: **4/4 yeniden üretildi** (3 hane); (c) `V5-KESME B` yalnız n1 E21 için (`v2f/vu`): 9 satır, 1 tekil eleman, 0,999590–0,999800 → **BOŞ-GEÇİŞ** (eşik 6 eleman); `V5-KESME A (Vu(d))` BİLGİ 0,8986–0,9405; V2d CSV'sinde Vu(uç) yok → V2d tasarımlarında B sütunu üretilemedi (A olarak etiketlendi). Betik hataları (dolu-eleman tanımı, sütun etiketi) 2 düzeltme turunda giderildi; **`THR` değerleri değişmedi**.
- **Sınırlamalar:** kuru koşu ayar verisidir (hold-out değil); V2d tasarımlarında kolon A sütunu yalnız G oturumu P00 (colnoex verisi); W oturumu için A yok; P75 BİLGİ.

## 6. V2F_ERRATA (`V2F_ERRATA.md`, 10 madde)

(1) "talep tarafı kapandı" → 3 kolon/6 satır/4Ø20; (2) "hiçbir ACI deseni" → programın 2^8 FEM zarfının %50 üstü; (3) "tuttu" → 3 noktaya uydu, 0,48 ara değer; E27 onset tutarlı; "DÜŞTÜ" → "G01 E21'de desteklenmedi"; (4) "kapsama 1,000" kaldırıldı (yapı gereği; bağımsız: program/ALL); (5) "8/10" → uygun 7 tasarımda 1/7; (6) Vu "9 satır" ≈ 4–5 değer, ACI 9.4.3.2 kanıtsız, yük düzgün değil; (7) K2 varsayılan çelişkisi; (8) CD3-A kimlik değil, V5-MAX BİLGİ, KESME-B yeniden üretim, eşik kökeni; (9) K7 SHA; (10) dd bayrağı şartı (süre).

## 7. Yapılabilir / yapılamaz iddialar

| Yapılabilir (etiketli) | Yapılamaz |
|---|---|
| "T3 DLL, bayraklar kapalıyken T2 ile forces+summary 20/20 bayt-bayt aynı; bayrak açıkken farklar yalnız kolon/maxG/maliyet (noex) ve kombinasyon kümesi (dd) (FEM)" | "bayrak kampanya maliyetini değiştirmez"; "optimum" |
| "dd: FE süresi +%33,8 (10 tasarım, FEM-SÜRE); sabit x maliyet +%0,02–0,03 (V2f); program/ALL M3(+) 0,969–0,977, T 0,58–0,67 değişmedi" | "dd kapsama 1,000"; "ACI 6.4.x eşdeğerliği"; "2^8 gereksiz" |
| "ETABS 22.6.0.4035, n1 G01 E21 ve E27'de Mu(p, L) yalnız p × L çarpımına bağlı, K ∝ L (4 L değeri; ETABS-DOĞRUDAN)" | "ETABS çift sayıyor / yanlış"; "mekanizma bilindi"; genel K/D0 değerleri |
| "2 açıklıklı basit kirişte ETABS PatLLF = 1 Mu(+) elastik desen üst sınırının %11–21 üstünde; 1 açıklıkta etkisiz; PL 0,5'te etkisiz (tek ETABS sürümü, tek geometri)" | "program P75'te güvenli/yeterli"; "ETABS ACI 6.4.3.3'ü böyle uyguluyor" |
| "3 kolon/6 satır, 4Ø20: program D/C ETABS PMM ratio'sunun 1,02–1,07 katı (N = 4), N = 8'de 0,998–1,014 (mid E15, E17)" | "CD2 çözüldü"; "kolon D/C ETABS ile doğrulandı"; "kapasite farkının nedeni bilindi"; "program her zaman muhafazakâr" |
| "program D/C'si bağımsız elle kodla (doğrusal-toplam biaksiyel) 4 hane yeniden üretildi; Po, φPn,max, φMn(P=0) elle = program" | "ETABS biaksiyel yüzeyi doğrusal toplam değildir" (dokümandan okunmadı; çıkarım) |
| "v5_gate_table.py V2d/V2e/V2f verisiyle V4 durumlarını 120/120, V2E CD3'ü 4/4 yeniden üretti (kuru koşu)" | "kurallar donduruldu"; "ön kayıtlı"; "N2 başladı"; "ETABS ile doğrulandı"; eşik bağımsız sınandı |

## 8. IA kararı / açık kalemler

1. **dd FE süresi +%33,8 (eşik %10):** kampanyada dd kapalı (nihai optimum kontrolü) mi, açık mı? (Öneri: kapalı + nihai optimumda bayrak AÇIK kontrolü.)
2. K1–K7 yazılı onayı (iç hakem §D adım 1); GATES_V5 dondurma önkoşulları: T3 DLL SHA ve regresyon **hazır**, `v5_gate_table.py` **hazır**; kalan: IA onayı, **Gemini commit hash'i** (tek harici zaman damgası) §9'a, `Ex3PlanN2` yazımı, ELENENLER, IA onayı (kural 10), ETABS kilidi; N2 DLL'i değiştirirse pilot zamanlaması yeniden.
3. Kolon: N = 4 ↔ N = 8 farkının nedeni (ETABS biaksiyel yüzey tanımı; CSI "ACI 318-14 Concrete Frame Design" kılavuzu okuması + gerekirse ETABS Section Designer ile yüzey noktası) AÇIK.
4. P75: CSI PatLLF tanımı okuması (ETABS'siz); basit 2 açıklık ek geometri (3 açıklık) isteğe bağlı.
5. Pilot (WP-8) T3 DLL ve regresyondan sonra başlayabilir (FEM-only; ETABS ile aynı anda değil); bu turda YOK.

## 9. Dosyalar

`04_Results/ex3/v3a/{V3A_REPORT.md, V2F_ERRATA.md, SHA256SUMS.txt, tests_exT3.txt, regress/, time/, dd_indep/, colsens/, p75/, gates_dry/, etabs/}`; kaynaklar `program_work/{Ex3ModelT3, Ex3ModelT3.Tests, Ex3DumpT3, Ex3DdIndepDump, Ex3ColSens, EtabsEx3Dh}`; araçlar `tools/{v5_gate_table.py, v3a_regress_compare.py, v3a_dd_indep.py, v3a_time_table.py, v3a_pm_hand.py, v3a_col_etabs.py, v3a_p75_tests.py}`; kayıtlar `PROGRAM_CHANGE_REQUESTS.md` (PCR-Ö3-T3), `EX3_SPEC.md` §24, `00_System/{HANDOFF.md, PROJECT_STATE.md}`.
