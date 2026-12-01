# Review_Round_Ex3_code_ic.md — İç Critic: Ö3 FEM kodu (WP-3/4/5), spec v0.5, ön kayıt v0.2

**Tarih:** 2026-11-22 · **Rol:** İç Critic (CRITIC_PROMPT; kıdemli hakem, sürecin içinden) · **Kapsam:** `program_work/Ex3Model/` (Frame3D, Combos3D, Design3D, Ex3Evaluator, Ex3Problem, Ex3Spec), `Ex3Runner`, `Ex3Model.Tests`, `EX3_SPEC.md` v0.5, `EX3_CAMPAIGN_PREREG.md` v0.2, `Ex3_DESIGN_NOTE.md`, `Ex3_AXES.md`, `EX3_WP1_CODE_REVIEW.md`.
**Yöntem:** kaynak satır satır okundu; hiçbir dosya değiştirilmedi; ETABS kullanılmadı. Üç kontrol çalıştırması yapıldı (mevcut derlenmiş ikililer, salt okuma, çıktı yazılmadı): `Ex3Model.Tests.exe` (73 PASS / 0 FAIL yeniden üretildi) ve `Ex3Runner.exe --evalonly` ile üç sabit x vektörü (mid, big, min). Bunlar **[ÖN]** tanı değeridir, makale bulgusu değildir. Kaynak ve DLL SHA'ları `Ex3_DESIGN_NOTE.md` §4/§6 kaydıyla **birebir eşleşti** (FemCore 8da9dfd2…, RcCore 14f84b75…, FemRcModel c1a95951…, Ex2Model f7207d66…, Ex3Model.dll 30fecbc4…, altı Ex3 kaynağı).
**Not (adlandırma):** spec'te **g5 = sehim**, **g9 = üst kat ötelenme (rapor)**; görev metnindeki "g9 sehim" bu numaralamaya göre g5'tir. Aşağıda spec numaraları kullanılır.

## KARAR: REVİZYON TALEBİ (FEM çekirdeği sağlam; pilot, kural dondurma ve V1/V2-a öncesi **5 YÜKSEK madde** kapanmadan ilerlenmez)

Yapı olarak iyi: alan korunumu, eksen/yönelim, sagging işareti, rüzgâr toplamları bağımsız (denge/ETABS V0c) kanıtlarla sınanmış; D-9 (A), O-1, O-2, O-3, g10 kararları belgelenmiş ve geri alınabilir etiketli. Sorunlar (a) kolon ikinci mertebe zincirinin spec'ten ve Ö2'den ayrışması, (b) birim testlerin kritik zincirleri (Q/δs, kombinasyon katsayıları, g10 d kayması, kiriş çekmesi, sehim) hiç sınamaması, (c) bir kısıtın (g8) yapısal olarak "baskın kısıt" günlüğünü kirletmesi, (d) ön kayıt ile kod/spec arasındaki tutarsızlıklar.

## Doğrulanan (olumlu) kalemler
| # | Kalem | Kanıt |
|---|---|---|
| + | Alan korunumu D-9 (A): panel 30,0 = 2·8,75 + 2·6,25; Dead levha 1 227,6 kN, Live 576,00 kN (mesnet tepkisi, bağımsız denge); orta hat kirişi 17,5 / 12,5 | `Frame3D.vb` 67–114; T3 (tolerans 1e-9) |
| + | Rüzgâr kat kuvvetleri 49,875 / 59,85 kN, %25/50/25, merkez-tek-yük eşdeğerliği (rijit diyafram çalışıyor) | `Frame3D.vb` 116–127, 206–238; T4 |
| + | Q formülü birimleri (ΣPu kN, Δ m, V = n−k+1 kN, lc m) tutarlı; HX/HY toplamı kat başına 1 kN | `Design3D.vb` 247–269 |
| + | Orta nokta sehim işaret zinciri (X kirişi `−θy`, Y kirişi `+θx`) elle türetmeyle tutarlı (δ'(0)=θy, δ'(0)=−θx) | `Design3D.vb` 554–559 (türetme yapıldı; **test yok**) |
| + | İstasyon eksenel kuvveti "çekme +" (`FemDesignDriver.vb` 21); `GroupTension` ile aynı işaret | kaynak okuma |
| + | Bağ kolu eşlemesi (Legs(0)=nB ↔ Vu2/X doğrultusu) doğru; e_min eksen başına ayrı (dEm = max(yalnız M3, yalnız M2), test bağımsız e3/e2 ile) | `Design3D.vb` 429–457; T8 |
| + | Havuz sayıları 391 910 400 / 783 820 800 kodla uyumlu | T11 |

## Bulgular (öncelik: Y = pilot/dondurma öncesi şart, O = orta, D = düşük)

### C-1 [Y] Sway katta δs'nin TÜM kolon momentine uygulanması: "muhafazakâr zarf" kanıtsız, δns ile ÇİFT büyütme, g6 oranını şişirir, Ö2'den ayrışır
- **Kod:** `Design3D.vb` 384–402: sway katta `m3use = dSx·m3` (tüm moment) ve ayrıca `d3 = DeltaNsNoExemption`; `ColumnDesign.DcrWithEffects` momenti `d3·max(m3use, e3)` ile çarpar (FemRcModel `ColumnDesign.vb` 176–183). Sonuç: **M = δns · δs · M_toplam**. Spec §12 (viii) yalnız "δs ile büyütülür" der; δns'nin ayrıca bindiği yazılmamış.
- **Muhafazakârlık kanıtlı değil:** gerçek denklem M = M_ns + δs·M_s. Üst sınır |M_ns + δs M_s| ≤ δs·|M_ns + M_s| **işaret karşıtı** durumda (M_ns = 10, M_s = −10 → gerçek 10(δs−1) > 0 iken δs·|M1| = 0) sağlanmaz. Pratikte fark küçük olabilir ama "zarf" iddiası kanıtsız; "muhafazakâr" kelimesi ölçülmeden yazılamaz (yasak liste mantığı: "etkilemez/muhafazakâr" ölçümsüz yasak).
- **g6 etkisi:** `Ratio626Of(d3, m3, m3use, e3)` ≈ δns·δs olur; gerçek 6.2.6 oranı M_ns baskınsa δs içermez. [ÖN] mid tasarımda C1 `ratio626` = 1,366 (limit 1,4): kısıt değerinin bir kısmı yöntem artefaktıdır.
- **Ö2'den ayrışma:** Ö2 `GravityDesign.vb` 545–560 sway katta M = |M_ns + δs·M_s| (ayrı `SwayFace`) kullanır. `Ex3_DESIGN_NOTE.md` §2.2 ve `EX3_WP1_CODE_REVIEW.md` R6 "Ö2 yaklaşımı aynen" der → **yanlış**; Ö3 farklı ve daha kaba.
- **Öneri (kod değişmeden önce karar):** (i) Ms = kombinasyondaki rüzgâr terimi (`Terms("WX"/"WY")` × faktör; ayrı desen zaten var), M_ns = kalan; gravite kombinasyonlarında (rüzgârsız) δs = 1 (desen asimetrisi sway'i beyan edilir) veya HX temelli ayrıştırma; **ya da** (ii) mevcut kural korunur ama spec §12 (viii) "δns·δs ikisi birden tüm momente uygulanır; g6 oranı artefakt içerir" diye düzeltilir ve pilot öncesi FEM-yalnız ölçüm (aynı 3–5 tasarım: mevcut kural / ayrıştırılmış) raporlanır. (i) tercih edilir (V2-a'da ETABS ile eşleme de kolaylaşır, bkz. C-9).

### C-2 [Y] Q = 0,05 sınıflama eşiği tasarım uzayının içinde ve süreksizlik üretir
- [ÖN] mid tasarım (x = 2,2,2,2,1,1,1,1,1,1,0,1): **Qy(kat 1) = 0,0509**, Qx(1) = 0,0475 → sway/non-sway sınırında. big tasarım: Q = 0,020–0,031 (non-sway); min tasarım: 0,094–0,129.
- Sınıf değişince: δs 1 → 1/(1−Q) ≈ 1,054 **ve** δns muafiyeti (`DeltaNsNonSway` ↔ `DeltaNsNoExemption`, PCR-22) birlikte değişir; ikinci etki ≥ %20–30 olabilir (kısa kolonlarda muafiyet 1,0 → ~1,3). ACI'nin kendisinde de bu eşik vardır (sınıf farkı kodun doğası), ama **göz ardı edilen kısım:** kampanya süreksiz bir yüzeyde arayacak ve pilot bunu raporlamıyor.
- **Öneri:** pilot çıkış kriterlerine "sway sınıflı kat oranı (Q > 0,05, x ve y ayrı)" ve "sınıf geçişinde g1/g6 sıçraması" eklenir; spec'e "Q eşiği süreksizdir" tek cümle.

### C-3 [Y] Birim testlerin yakalamadığı zincirler ve tautolojik testler
Spec §9 iş 7b kabul eşiği "elle doğrulanan: … maliyet kalemleri" vardı; karşılanmadı. Ayrıntı (mutasyon bakışı: aşağıdaki hatalar mevcut 73 testi geçer):
| Hata (mutasyon) | Mevcut test yakalar mı? |
|---|---|
| Denk. 1'de 1,6L → 1,4L veya 1,2D → 1,4D | **Hayır** (T6 yalnız Denk. 3'teki 0,5L ve Denk. 4'ü sınar; Denk. 1 ve Denk. 2 (0,8W) katsayıları sınanmaz) |
| ΣPu, Q, δs, `DeltaSX` hesabı (ör. Vus yanlış) | **Hayır** (T12 yalnız `QX(1) ≥ 0`) |
| Sway dalı (`stab` ≠ Nothing) çıktısı | **Hayır** (hiçbir test sway kolonu bilinen cevapla sınamaz) |
| `GroupTension` işareti / PCR-24 AF | **Hayır** (kiriş eksenel kuvveti için test yok) |
| `DesignFace` d kayması (ağırlık merkezi) uçtan uca | **Hayır** (T9 yalnız `BarFit.Fit` Shift > 0; T13 tek sıralı durumda aynı fonksiyonu aynı girdiyle çağırır = **tautoloji**: kodun kullandığı `RequiredFace` ile karşılaştırılıyor, bağımsız referans yok; iki sıralı dal hiç sınanmıyor) |
| Maliyet kalemleri (hacim × fiyat) | **Hayır** (T12 "Total = Concrete + Rebar + Formwork + Fibre" **özdeşlik**; miktarlar elle doğrulanmıyor) |
| Sehim: `MidDeflection`, `RatioOf`, Ie zarfı | **Hayır** (T10 yalnız `UFix` ↔ iki elemanlı Euler FEM; son birleşim sınanmaz) |
| Kiriş kesmesi (`DemandAtD`, `Design`), kolon bağları, `DeriveRho` | **Hayır** |
| Ex2/Ö1 ikili SHA regresyonu | **Hayır:** WP-5 tablosu ve `EX3_WP1_CODE_REVIEW.md` §3 "SHA koruma testi WP-5'e eklenir" der; `Program.vb` içinde yok. (SHA'ları ben elle doğruladım: eşit; test olarak kodlanmadı.) |
| Çok iş parçacığı belirlenimciliği (Parallel koşucu) | **Hayır** (T12 aynı iş parçacığında bit-bit eşitlik) |
Zayıf/dairesel: T7 "capT < CapM(100 kN)·3" gevşek; T8 "0,207 (WP-1 ön kontrolü)" aynı koddan çıkmış değerle (%1) karşılaştırır (dairesel); T4 Wy toleransı 5e-4 (Wx 1e-9) neden gevşek, 59,85 tam eşit olmalıdır.
**Öneri (kapsam, pilot öncesi):** Denk. 1–4 katsayı testi (tüm terimler); tek kat portal çerçeve elle Q ve δs; sway dalı için enjekte `StoreyStability3D` ile M = δ·M elle; eksenel çekme testi (düğüm yükü ile kirişe çekme); iki sıralı kiriş için elle As/D/C (d = h − 60 − kayma); maliyet elle (en az bir kolon + bir kiriş); `MidDeflection` kapalı form (iki açıklıklı sürekli kiriş veya sabit uçlu + dönme); SHA testi; aynı x'in Parallel altında bit-bit eşitliği.

### C-4 [Y] g8 yapısal olarak her zaman ≈ −1e−6: "baskın kısıt" günlüğü ve pilot çıkış ölçütü kirleniyor
- `DcFlex` As, D/C = 1 olacak biçimde seçildiği için `g8 = DcFlex − (1 + DcTol)` = −1e−6 her uygun tasarımda (Ö2 mirası). [ÖN] big tasarım: tüm kısıtlar ≤ −0,025 iken `governing = g8` (−0,000001); mid'de de DcFlex = 1,0000.
- `Ex3Result.Governing` ve `RunLog.Gov` = en büyük g → **uygun her tasarımda "g8 baskın"** çıkar; ön kayıt §4/§6 "baskın kısıt kimliği" ve pilot çıkış kriteri bilgisiz olur (gerçek sınırlayıcı kısıt g1/g5/g6 gizlenir).
- **Öneri:** `Governing` ve günlükten g8'i (ve vacuous g3) hariç tut veya "en büyük g (g8 hariç)" yaz; ön kayda tanım olarak işle (dondurma öncesi, tarihli).

### C-5 [Y] Kampanya günlüğü "en iyi uygun tasarım x"ini yazmıyor; V3 için eksik
- `Ex3Runner` `x,` satırı `res.BestX` (min F = (1+T)²·maliyet) yazar; birincil ölçü "koşu başına en iyi **uygun** maliyet" (prereg §5.4) ve `feasible_history` yalnız maliyet tutar. AGENTS kural 1: raporlanan optimum tasarım ETABS'te yeniden analiz edilmelidir → **en iyi uygun x** günlükte yok; BestX uygun olmayabilir (küçük T, düşük maliyet).
- **Öneri:** `bestFeasibleX` ve karşılık gelen kısıt vektörünü yaz; `ev` (yeniden değerlendirme) hem BestX hem bestFeasibleX için.

### C-6 [Y] Ön kayıt tutarlılığı (spec v0.5 ↔ prereg v0.2 ↔ kod)
1. **W-8:** spec §17/§13 "KAPANDI (A58, A59, A65-A67)"; prereg §10 "Hâlâ bekleyen: W-8 ACI 6.4.3 / 6.6.4.5.4 A-satırları" → çelişki.
2. **Beyan edilecek sapmalar:** spec §12 (i)–(viii); prereg §9 yalnız (i)–(v). (vi) g10 etkin d, (vii) iki rejimli rijitlik, (viii) δs tüm momente: prereg'de **yok**. Prereg "spec ile çelişirse spec" der ama makale beyan listesi prereg'den türetilirse eksik kalır.
3. **Rastgele arama tabanı** spec §11 ve prereg §4'te zorunlu; `Optimizers.Run` yalnız YAKO/BTO/ATO bilir, `Ex3Runner` karşılığı yok → tanımlı ama uygulanmamış; pilot öncesi kodlanır ve dondurma SHA'sına girer.
4. **g9 eskalasyon kuralı** ("herhangi bir tasarımda aşılırsa") belirsiz (tüm değerlendirmeler mi, yalnız uygunlar mı?). [ÖN] x_min (kutu tabanına yakın en esnek tasarım): üst kat ötelenmesi X 9,21 mm, Y **13,20 mm** (eşik 14 mm; %94). Yani kutu içinde kural büyük olasılıkla tetiklenemez; ama marj %6: W × 1,5 duyarlılığında (19,8 mm) aşılır. Kural "yalnız T = 0 (uygun) tasarımlar" olarak yazılmalı ve bu ön ölçüm kayda geçmeli.
5. **Dondurulacak içerik** tanımsız: ikili SHA (Ex3Model + Runner + üç çekirdek + Ex2Model + MathNet), spec/prereg sürümleri, tohum kuralı, fiyat, `FibreTable` verisi SHA'sı. `VersionLine()` MathNet.Numerics ve Runner exe'sini hashlemiyor.
6. Spec §11.1 madde 7 "günlük alanları önceden yazılı" ↔ günlükte "lif = 0 bayrağı" ve "rüzgâr bağlayıcı" yalnız BestX için; "koşu başına" bilgisi bestFeasible için de gerekir (C-5).

### C-7 [O] g10 kiriş: iterasyon ve geometri sınırları
- `DesignFace` 6 iterasyon sonunda yakınsamazsa sessizce çıkar; son `asOut` bir önceki d'ye ait olabilir (monoton güvenli yön değil). Yakınsama bayrağı yok.
- `CentroidBase = 60` sabit (Ø20 varsayımı); Ø22/Ø25'te gerçek 61–62,5 mm, Ø12'de 56 mm → d ±2,5 mm (kapasitede ≈ %1 mertebesi); spec "etkin d ağırlık merkezinden" derken bu terim sabit kalıyor.
- 3B birleşimde X ve Y kirişlerinin boyuna donatısı ve kolon donatısı geçişi (aynı düğümde çubuk çakışması) modellenmiyor → g10 iyimser olabilir; makalede tek cümle beyan.
- `BarFit.Fit` önce tek sıra için **en küçük çap** seçer (çap monoton küçükten büyüğe); maliyet sürekli As ile hesaplandığından çap seçimi maliyeti etkilemez, fakat Fits/Shift ve dolayısıyla d etkilenir; seçim kuralı spec §5.5'te tek cümleyle yazılmalı.
- **Test yok** (C-3). `AsCap` "iki sıraya sığan en büyük As" olarak d etkisini yok sayar; g10 büyüklüğü "kapasiteye göre oran" olarak yorumlanamaz (yalnız ihlal işareti anlamlı).

### C-8 [O] Sehim tanımı karışık ve kolon kısalması ifadesi çelişik
- Spec g5: "kesme deformasyonsuz (B) ana". Kodda sabit uçlu terim Euler (EI), dönmeler ise `As2 = As3 = 5/6·bh` içeren FEM'den gelir (T10 testi bu yüzden `As2 = 0` ile kurulmuş). Üretimdeki sonuç B ile A/V karışımıdır.
- `Deflection3D` üst yorum: "kolon kısalması modelin kendi sonucu"; spec §5.3: "kolon kısalması ihmal". Kod kirişin **kirişe göre (chord'a göre)** orta noktasını hesaplar (uç düşey ötelenme farkı yok) → spec ifadesi doğru, kod yorumu yanlış; tek taraf düzeltilmeli. İç kolon kısalması iki katta küçük ama işaretli; pilotta ölçülüp beyan edilmeli.

### C-9 [Y/ETABS öncesi] V1/V2-a öncesi eksikler (WP-6 başlamadan karara bağlanmalı)
1. **δs/δns eşlemesi tanımsız:** Ö1 notu: ETABS δns'yi gravite kombinasyonuna uygular, P-Δ'lı sway kombinasyonlarında δs = 1. Ex3 FEM sway katta tüm kombinasyonlara δs·δns uygular → V2-a "CD2 ≥ 0,95" kapısı, ETABS'te aynı sway/P-Δ ayarı seçilmedikçe karşılanamaz (özellikle Q > 0,05 katlarında). Karar: FEM'e "δs kapalı" bayrağı + ETABS "non-sway/P-Δ yok" ile eşleme **veya** FEM'de ACI 6.7 ikinci mertebe (FemPDelta var, kullanılmıyor).
2. **ETABS tasarım tercihleri** (ACI 318-14 çerçeve tipi, e_min, φ, patterned live) spec'te yok; Ö2 V2-a'dan taşınmalı ve kayda geçmeli. Bölüm 18 tetiklenmemeli ("Ordinary").
3. **İki ETABS modeli (G: 1,0; W: 0,70/0,35)** ve kombinasyonların modele atanması; 23 + 6 kombinasyon + panel desenleri (8 birim durum) kurulum maliyeti; kombinasyon başına tek model kuralı OAPI tarafında sınanmalı.
4. **J (burulma sabiti) çarpanı:** FEM `Modifier = {1,1,1,1,f,f,1,1}` (J = 1,0); ETABS'te aynı değer elle ayarlanmalı, yoksa 3B kiriş-kolon burulma rijitliği ayrışır.
5. **g10 d kayması ETABS'te doğrulanamaz:** ETABS sabit örtüyle çalışır (d = h − 60); iki sıralı tasarımlarda FEM ↔ ETABS As farkı beklenir. V2-a temsilci tasarımları tek sıralı seçilmeli; iki sıralı dal "UYGULAMA-BAĞIMSIZ/ETABS'te karşılığı yok" etiketi alır.
6. **Kiriş eksenel çekme (PCR-24)** ETABS'te yok (V2-a Av/As toleransına yansır); `NtMax` ≈ 0 olduğu pilotta gösterilmeden "ihmal edilebilir" denmez.
7. Rüzgâr yük vektörü, diyafram ataması, `GetActiveDOF` altısı: kapı tanımlı (iyi). Yön eşlemesi (T3 = X boyutu) V1'de geri okuma ile sınanacak (AXES §2 notu).

### C-10 [O] Sağlamlık
- `Ex3Runner` `Parallel.ForEach` içinde `Evaluate` istisnasını yakalamaz; tek FE'de `InvalidOperationException` (çözüm başarısız) tüm kampanyayı düşürür. FE başına try/catch → büyük ceza + günlük sayacı.
- `--evalonly`: [ÖN] min tasarımda `PrintResult` `LayTop.Rows` üzerinde **NullReferenceException** (DesignFace ilk iterasyonda `req = ∞` ise `lay = Nothing`). Evaluate etkilenmez ama tanı aracı çöker; `Nothing` durumunda yazdırma korumalı olmalı.
- `Optimizers.OneDimMove` statik küresel; Runner kampanya modunda set ediyor, `--evalonly` yolunda değil (etkisiz). İzlenebilir değil: günlük başlığına `OneDimMove=False` yazılmalı.

### C-11 [O] Ö3 beklentisi ölçümle çelişiyor: rüzgâr bağlayıcı
Spec §3.1 pilot beklentisi "rüzgârlı kombinasyonlar büyük olasılık pasif". [ÖN] üç tasarımın üçünde `windBinding = True`; big tasarımda kolon `DC_wind = 0,84 > DC_grav = 0,68`. Beklenti yanlış çıkıyor (kolonlar için); bu, O-1 rejiminin (rüzgârlıda çatlamış, gravitede brüt) sonucu **doğrudan belirlediği** anlamına gelir → rejim duyarlılığı (a/b/c ölçümü) pilotta değil, **kural dondurmadan önce** yapılmalıdır (pilot başlangıcı = dondurma tarihi; "pilot ölçümü kural değiştirmez" cümlesi bu yüzden anlamsız).

### C-12 [O] ±W
Yapı ve gruplar x ve y'de simetrik; −W tepkisi + W'nin aynadaki yansımasıdır, zarf aynı çıkar (desen/gruplama bunu bozmaz). `BothWindSigns` 6 → 12 kombinasyon (FE süresi) ekler ve ek materyal tablosunda "etki yok" dışında bilgi vermez. Ölçülene kadar "etkisiz" denmez; ama beklenti belgelenip düşük öncelikli seçilebilir.

### C-13 [D] Diğer
- `PrintResult` ve günlükte g8 satırı −0,000001 (bkz. C-4).
- Lifli kodlama: 2 tip × 6 doz = 12 seçenek/grup (indeks 0 doz = tip alanı gereksiz) → kopya kodlamalar; spec 2,84e10 üst sınırı kodlama uzayıyla uyuşmuyor, `PlainPoolSize` yalnız lifsiz; prereg §3 "kodlama sabitlenince yeniden hesaplanır" notu iş olarak açık.
- Kolon boyuna çapı sabit Ø20 (g10 kolon, ρ ızgarası), çubuk yuvarlaması maliyette yok; Ö1/Ö2 ile uyumlu, beyan.
- `DeriveRho` ikili aramada monotonluk varsayar (D/C ρ'ya göre azalır); g6 ρ'dan bağımsız (δns EI = 0,4 Ec Ig): ρ yükseltmek g6'yı çözmez; boyut (b·h, fc) tek çözümdür.

## Yasak iddia taraması (spec/prereg/DESIGN_NOTE)
- "Muhafazakâr zarf" (spec §12 viii, kod yorumu) → kanıtsız (C-1); "muhafazakâr/etkilemez ölçülmeden yazılmaz" kuralıyla çelişir.
- "Ö2 yaklaşımı aynen" (DESIGN_NOTE §2.2, WP1 R6) → yanlış (C-1).
- "rüzgâr büyük olasılık pasif" (spec §3.1) → ölçümle çelişiyor (C-11); makalede yazılamaz.
- "73 kontrol geçti" doğru; ama "birim testleri kod doğruluğu kontrolleridir" cümlesi kapsam yanılgısı yaratır: C-3 listesi test dışıdır.
- Prereg/spec "ACI uyumlu", "N&C ile aynı" gibi yasak ifadeleri doğru biçimde dışlıyor (olumlu).

## Öncelikli eylem listesi (sıra)
1. C-1 + C-2: sway/δs kuralını karara bağla (ayrıştırma önerisi) ve FEM-yalnız ölçümü yap; spec §12 (viii) düzelt.
2. C-11: rejim duyarlılığı (a/b/c) **dondurmadan önce** ölç; karar sonra.
3. C-3: eksik birim testleri (Denk. 1–2 katsayıları, Q/δs, sway dalı, çekme işareti, iki sıralı d, maliyet, sehim, SHA, Parallel).
4. C-4, C-5, C-6: günlük (bestFeasibleX, g8 hariç baskın kısıt), prereg düzeltmeleri (W-8, §9, g9 kural tanımı, rastgele taban kodu, dondurma içeriği).
5. C-9: ETABS eşleme kararları (δs/P-Δ, tasarım tercihleri, J, iki sıralı donatı) V1/V2-a planına yaz; WP-6'dan önce.
6. C-7, C-8, C-10, C-12, C-13: orta/düşük.

## Sınırlar
Çalıştırmalar yalnız üç x vektörü ve test çalıştırmasıdır; sonuç değil. `ColCurve`, `AciBeam`, `BeamDesignGravity`, `FibreTable`, `Optimizers` iç kodu bu turda okunmadı (donmuş, Ö1/Ö2'de doğrulanmış varsayıldı: DOĞRULANAMADI bu tur için). Kombinasyon/kısıt "g1 D/C ≤ 1" tanımı N&C/ACI ile eşleşmesi ayrıca dış hakem raporundadır.
