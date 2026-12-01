# Ö3 V2c tanı raporu: B1/B1b tanısı, SDC × çerçeve tipi 2×2, CD2b, J düzeltmesi (2026-11-23)

**Etiketler:** ETABS-DOĞRUDAN (ETABS'ten okunan), PROGRAM (Ex3Model çıktısı), ÇIKARIM, BİLİNMİYOR. **Bu tur tanıdır; "bağımsız doğrulama" DEĞİLDİR ve hiçbir sayı makale bulgusu değildir.** "Doğrulandı" denmez. Girdi: `06_Review_Audit/REVIEW_LOG/Review_Round_Ex3_V2b_ic.md`, `_dis.md`; V2b ham verisi (`v2b_dc/`, DEĞİŞMEDİ). Yeni kapı kimlikleri ve kurallar: `GATES_V3.md` (bu rapor koşulardan sonra yazıldı; eşikler V2b EK-2 ile aynı, oynatılmadı).

## 0. Araç ve kayıt

| Öğe | SHA-256 |
|---|---|
| Ex3Model.dll eski (donmuş) | `0379101b7c167f3b3273fb51111a9167cc6b15f58441994490c99c94ec2a8bd6` (korundu) |
| Ex3Model.dll J düzeltmeli (YENİ; kaynak `program_work/Ex3ModelJ`) | `fea9969f95f2fca09a5a27ebd4b9f1c900d76a452b2345be2351d73b84187e41` |
| EtabsEx3Dd.exe (eski DLL; tanı/dc PatLLF) | `8000268be085f1281cae2a21627fd494f6e0f90c2ca6a53e718442d29d47d095` |
| EtabsEx3DdJ.exe (J DLL; jprobe, V2b-J) | `ec11f182ffccc1d17fcffda4a8c77b2c17948a5fb03ea1affa4a8eff225a7502` |
| EtabsEx3J.exe (V2a-J) | `5895527285aae4f88a8ff2d4c0636884255e8c6dcec731d298d7cc29430bc79f` |
| Ex3FaceCheck.exe | `534e9c6eb6028cceae68cc93bd43c04d52bf97c6dbe2648f589ebe50890733d3` |

Donmuş FemCore/RcCore/FemRcModel/Ex2Model DLL'leri DEĞİŞMEDİ (`f7207d66…`, `8da9dfd2…`, `14f84b75…`, `c1a95951…`). Kaynak: `Ex3ModelJ` = Ex3Model kaynağı + `Ex3Torsion.vb` + iki çağrı noktası (`RcCombos3D.MakeSections`, `Deflection3D.ServiceModel`). Eski `Ex3Model` dizini dokunulmadı. Testler: `Ex3ModelJ.Tests` = eski 119 test + 21 yeni J testi = **140 geçti, 0 başarısız** (`tests_exJ.txt`).

## 1. B1/B1b tanısı (soru 1)

**Yöntem.** `EtabsEx3Dd --mode bdiag` (V2b DcSession ile aynı model/donatı/kombinasyon/SDC = A/kiriş çerçeve tipi): seçili kombinasyonlarda ETABS "Concrete Beam Flexure Envelope" ve "Design Summary" tabloları (tasarım momenti, istasyon, As, AsMin, TLngRebar) okundu; aynı Mu `RequiredFace`'e (Ex3Model, eski DLL) verildi (`Ex3FaceCheck`, `face_check.csv`). Eleman E27 (BG2, 300×350, d = 290), mid, kombinasyonlar G01, G02, G04, G06 (+ E25 için G03, G06, G10).

**Bulgu 1: As formülü, d, φ, min As, β1 ve istasyon seçimi program ile ETABS'te aynıdır (ETABS-DOĞRUDAN Mu → PROGRAM As).** ETABS'in kendi tasarım momentini programın `RequiredFace` fonksiyonuna verince 944 yüzde (ETABS As > 50 mm²) oran program/ETABS = 0,9988–1,0014 (tablo 1 mm² yuvarlar); ör. Mu 78,9068 kN·m: ETABS 777,0 ↔ program 776,96 mm². (Oran 0,74–0,75 olan satırlar: ETABS tablosunun "AsMin ≤ 4/3 × gerekli" kuralı, Design Summary AsBot; V2b kapısı `GetSummaryResultsBeam_2`'yi okur, o değerde bu kural yoktur: program ile 1,000.) **Kod hatası kanıtı yok:** fark momentten sonraki adımda değil, ETABS'in kullandığı tasarım momentindedir.

**Bulgu 2: B1 alt-yüz sapmasının ana nedeni ETABS tercih 16, PatLLF (Pattern Live Load Factor, varsayılan 0,75).** ETABS orta (Middle) pozitif tasarım momenti, mid E27:

| Kombinasyon | FEM/ETABS analiz momenti x = 2,5 m (kN·m) | ETABS tasarım M(Middle), PatLLF = 0 | 0,75 (varsayılan) | 1,0 |
|---|---|---|---|---|
| G01 (tüm panel L) | 57,54 | 57,54 (As 554,0) | 78,91 (As 777,0) | 95,57 (As 959) |
| G02 (desen A) | 43,15 | 43,15 (As 410) | 53,91 (As 517) | 62,24 (As 602) |
| G04 (tek panel) | 45,18 | 45,18 (As 430) | 53,91 (As 517) | 62,24 (As 602) |
| G06 (tek panel, yan) | 26,72 | 26,72 | 26,72 | 26,72 |

PatLLF = 0 iken ETABS tasarım momenti FEM analiz momentine eşit ve gerekli As programınkiyle aynıdır (554,0 ↔ 554,0). PatLLF > 0 iken ETABS, orta momente **kendi desen-yükü payını** ekler (ETABS iç kuralı; formülü OAPI'de belgelenmedi: BİLİNMİYOR; gözlem: payın kombinasyondan bağımsız bileşeni PatLLF ile doğrusal: G02 ve G04'te aynı 53,91 ve 62,24 veren sabit; G01 − G02 farkı tam 25,00 kN·m (PatLLF 0,75)). Bu, ETABS alt gerekli As'ının birçok kombinasyonda **aynı (777,0) kalması** gözlemini açıklar (iç Critic §1 gözlem 2): pay kombinasyona özgü momentten değil yük büyüklüğünden gelir. Programın kombinasyonları desen yüklerini açıkça içerir (G02–G22; ACI 6.4.3.2) ve FE4/COMBO-FE4 kuvvet kimliği geçti; bu yüzden ETABS'te PatLLF = 0 açık-desen karşılaştırmasıdır; 0,75 ETABS'in ek (çift sayım olabilen, ÇIKARIM) bir payıdır. Üst yüz etkilenmez (üst moment uç istasyonlardadır): bu, iç Critic'in "üst yüzde oran tüm elemanlarda 1,000" sözünü kısmen açıklar; ancak bu söz **yanlıştır**: mid G üst yüzde min oran 0,693 (aşağıda Bulgu 3).

**Bulgu 3: kalan B1 sapması (PatLLF = 0'da bile) burulma boyuna donatısıdır.** `mid` E25, E26, E29, E30 (BG2): ETABS üst ve alt As, kombinasyonlar G03, G06, G10'da programdan yaklaşık 230 mm² (iki yüzde aynı) fazla; ETABS Design Summary `TLngRebar` = 459 mm² (G10), yarısı üst, yarısı alt yüze eklenir: G10 End-J üst 495 (eğilme) + 229,5 = 725,0 mm² (ETABS-DOĞRUDAN 725,0); alt 289 + 229,5 = 518,5 (518,5). Neden: programın kiriş tasarımı burulmayı **tasarlamaz** (EX3_SPEC R2: "uyumluluk burulması ACI 22.7.4.1 ile ihmal"); ancak bu ihmal yalnız Tu ≤ φ·eşik iken geçerlidir. Programın FEM burulma zarfı (`torsion_envelope.csv`, `Ex3FaceCheck tors`): mid E25/26/29/30 Tmax = 3,043 kN·m > φ·0,083λ√f'c·Acp²/pcp = 2,892 kN·m (aşar; φTcr = 11,50 kN·m'nin çok altında); mid'in diğer 20 kirişi aşmıyor; big hiçbirinde aşmıyor (Tmax 3,147 < eşik); min 18 kirişte aşıyor (min zaten uygun değil); ort aşmıyor. ETABS burulma tasarımı kapalı değildir (EX3_SPEC "ETABS'te burulma tasarımı kapalı" ifadesi **yanlış**; OAPI tercih listesinde kapatma anahtarı yok). Bu, program-spec kapsam boşluğudur (kod hatası değil, eksik kontrol): Tu > eşik olan kirişte program burulma donatısı eklemiyor → **güvensiz yön**.

**Hüküm (B1/B1b):** program formülü doğru (Mu aynı → As aynı). Fark iki ETABS-tarafı/kapsam kaynağından gelir: (i) PatLLF payı (alt yüz; kombinasyon kuvvetleri aynı), (ii) burulma boyuna donatısı (üst + alt; Tu > eşik kirişlerde). (i) tercih/karşılaştırma kuralı sorunudur ve PatLLF = 0 ile giderilir; (ii) **programın eksik özelliği**dir (kapsam kararı: aşağıdaki §6 ve PCR notu). Min tasarımındaki sentinel (1e9/1462) program-uygulanamaz sınıfıdır; min uygun tasarım değildir.

### 1.1 V2c-B1 / B1b tablosu (PatLLF = 0, "P00"), uygun tasarımlar mid, big, ort (4. uygun tasarım yoktur: bu 3 tasarımla sınırlıdır)

Ayrıntı: `V2C_GATES.md` §1 (yön etiketli, yüz bazlı, sentinel ayrı); özet:

| Tasarım (uygun) | B1 G üst | B1 G alt | B1 W üst | B1 W alt | B1b (G+W) |
|---|---|---|---|---|---|
| mid | 0,693–1,000 KALDI (burulma; GÜVENSİZ) | 0,603–1,005 KALDI (burulma) | 0,576–1,000 KALDI (burulma) | 0,437–1,025 KALDI (burulma) | max 1,0000 GEÇTİ |
| big | 1,000–1,000 GEÇTİ | 1,000–1,014 GEÇTİ | 1,000–1,000 GEÇTİ | 1,000–1,020 GEÇTİ | 1,0000 GEÇTİ |
| ort | 1,000 GEÇTİ | 1,000–1,004 GEÇTİ | 1,000 GEÇTİ | 1,000–1,022 GEÇTİ | 1,000001 KALDI (4 hane yuvarlak 1,0000; sayısal gürültü, EK-2 toleransı 1e-9 oynatılmadı) |

Karşılaştırma P75 (V2b ham, ETABS PatLLF 0,75): mid G alt 0,502, ort G alt 0,749, big G alt 0,803; B1b mid 1,3044, ort 1,3352. PatLLF = 0 ile big ve ort B1 alt yüz kapıları tamamen GEÇTİ; B1b mid 1,3044 → 1,0000.

## 2. SDC × çerçeve tipi 2×2 ve CD2b (soru 2)

mid, 2 oturum; ETABS kritik D/C (CD2 min oran / CD2b min oran):

| | çerçeve tipi atanmış | "program determined" |
|---|---|---|
| SDC = A | G 0,8304 (0,939/0,939); W 0,9122 (0,940/0,962) | G 0,8304 (0,939/0,939); W 0,9122 (0,940/0,962) |
| SDC = D | G 0,8407 (0,937/0,937); W 0,9234 (0,936/0,962) | G 0,8407 (0,937/0,937); W 0,9234 (0,936/0,962) |

**Okuma:** ETABS kritik D/C'deki değişimi (G 0,8304 → 0,8407; W 0,9122 → 0,9234) yalnız SDC belirler; çerçeve tipi/Ds atamaları kritik D/C, CD2 ve CD3 sayılarını değiştirmedi (satır oranı yüzdelik W'de ≤ 0,012 oynar). İç Critic'in "SDC ile çerçeve tipi karışık" itirazı bu 2×2 ile ayrıştırıldı: etki SDC'dendir (ETABS-DOĞRUDAN, mid). `v2c_cd2_2x2.csv`. **CD2b (ETABS D/C ≥ 0,5 × kritik; eşik 0,95):** mid G KALDI (0,939; satırlar G01 E11/E17 C2, ETABS 0,477/program 0,448; 264 satır), mid W GEÇTİ (0,962), big/min/ort GEÇTİ (0,968–0,999), mid_sdcD G KALDI (0,937). Yani CD2 ihlalleri "yalnız D/C 0,2–0,49 satırları" değildir: mid G'de ihlal ETABS D/C 0,477 satırındadır (kritik 0,83'ün %57'si); hakem sözü ("pratikte zararsız") bu ölçüde desteklenmez. Yön: GÜVENSİZ (program < ETABS), büyüklük ≤ %6,4; CD1 = 0, CD3 geçti. Neden BİLİNMİYOR (Cm/δns/βdns "program determined": ÇIKARIM). Sürekli özet (ETABS D/C > 0,02; program/ETABS p5/p50/p95): mid G 0,952/1,043/1,118; big W 0,997/1,098/1,447 (`V2C_GATES.md` §2).

## 3. J düzeltmesi (soru 3)

**Ne yapıldı.** Yalnız Ex3Model tarafında (donmuş FemRcModel dokunulmadı): kesit J'si `RcFrameBuilder.MakeSection` sonrası `J = EtabsJRatio × J_SaintVenant` ile üzerine yazılır (`Ex3Torsion.vb`). J_SaintVenant = a c³[1/3 − (64/π⁵)(c/a) Σ tanh(nπa/2c)/n⁵] (tek n; 100 terim). **EtabsJRatio = 1,00208 EMPİRİK KALİBRASYONDUR (türetilmedi):** ETABS'in J'si (PropFrame.GetSectProps) seriden 4 kesitte (0,30×0,30; 0,40×0,30; 0,35×0,30; 0,30×0,25) 1,0019763–1,0021936 büyük okundu; ETABS J'si kapalı form değil sayısal görünüyor (ÇIKARIM). Saf Saint-Venant seri tek başına kare kolonda Roark'tan kötüydü (0,22 % ↔ 0,037 %; test başarısızlığı kayıtlı), bu yüzden oran kullanıldı. ETABS'e J değiştiricisi atılmadı (V2b-J koşuları `--jfix` yok).
**Bağımsız doğrulama (kalibrasyonda kullanılmayan big/ort tasarım kesitleri, 20 kesit; `jprobe/jprobe.csv`):** ETABS J / kalibre J = 0,99988–1,00011 (en çok %0,012); Roark ile %0,04–0,69. Tüm 20 kesitte ETABS/seri oranı 1,00196–1,00219.
**Yeni kimlikler (eşik aynı; eski GEÇTİ'lerin yerine geçmez):** V2a-*-J (4 tasarım × G/W) ve V2b-COMBO-*-J, V2b-*-J (4 tasarım). Maksimum bağıl farklar (4 tasarım × G/W; eski → J): V2a FE4 %0,0036–0,081 → %0,00055–0,0014; V2a FE4st %0,0043–0,090 → %0,0005–0,0016; V2a FE3 %0,0067–0,074 → %0,0005–0,0012; V2b-COMBO-FE4 %0,0010–0,0225 → %0,00016–0,00038; periyot farkı (V2a FE1) eski ≤ %0,021 → J ≤ %0,0007. Tüm V2a-J ve V2b-COMBO-J kapıları GEÇTİ (`V2C_J_TABLE.md`, `v2c_j_summary.csv`). V2b-J tam kapı seti (`j_v2b/gate_table.md`): 76 satır karşılaştırıldı, tek hüküm değişimi: big V2b-B1b 1,0000 GEÇTİ → 1,00000077 KALDI (sayısal gürültü, tolerans 1e-9 oynatılmadı); CD3, B1, B1b sayıları ≤ %0,15 oynadı; B1/B1b/CD2/B2 KALDI'ları sürdü (J bunları çözmez, beklenen).
**Sınırlar:** ETABS J'si ile uyum amaçtır (kimlik testi); fiziksel doğruluk iddiası değildir (Saint-Venant ham J'si ETABS'ten %0,2 düşüktür). Kalibrasyon sabiti ETABS 22.6.0'a özgüdür. J düzeltmesi optimum tasarım sonuçlarını değiştirebilir (burulma kuvvetleri ~%0,5'e kadar): kampanya bu DLL ile koşulursa eski DLL sonuçlarıyla (Ö3 henüz kampanya yok) karıştırılmamalıdır.

## 4. Optimizer için kritik mi? (soru 4; PCR benzeri not, KODA UYGULANMADI)

- **PatLLF:** programın gerekli As'ı ETABS-0,75'ten alt yüzde %20–50 düşüktür; optimizer bu düşüklüğü "ucuz" olarak kullanır, V3'te ETABS-0,75 ile yeniden analizde alt donatı %30'a kadar yetersiz bulunabilir. Kod hatası değil; öneri (a) V3 ve rapor kuralında ETABS PatLLF = 0 sabitlenir (ACI 6.4.3.2 açık desen) ve bu, GATES_V3'te post-hoc kuraldır, (b) duyarlılık olarak P75 (PatLLF 0,75) sonucu ek materyalde, yetersizlik varsa "ETABS As ile yeniden maliyet" (max(program, ETABS)) raporlanır. IA kararı (PatLLF 0 mı?) beklemektedir, Claude kararı değildir.
- **Burulma:** **güvensiz yönde ve optimizer için kritik:** minimum maliyet BG2 (kenar kirişi) kesitini küçültürken burulma eşiği (∝ Acp²/pcp) düşer ve ETABS burulma donatısı ister; program istemez. PCR-Ö3-T1 (ÖNERİ): kiriş tasarımına (i) Tu zarfı (FEM istasyon T, zaten `a.Station(..)(3)`), (ii) ACI 22.7.4.1 eşik testi, (iii) eşik üstünde A_l = (A_t/s)·p_h·(f_yt/f_y) boyuna ek (ETABS gibi üst/alt yarı yarıya) ve A_t/s'nin kesme donatısına eklenmesi, (iv) uyumluluk burulmasında Tu ≤ φTcr sınırı (ACI 22.7.3.3: ETABS uygulamıyor; ETABS ile eşleme için uygulanmaz) veya Tu aşırı ise kesit yetersiz. Bu, `Design3D.vb` + evaluator + test değişikliğidir (J'den farklı kapsam; "yalnız J için kodu değiştir" kuralı gereği bu turda yapılmadı). Kampanya öncesi tek DLL revizyonu olarak J + T1 önerilir (iç Critic §3: iki ayrı kimlik kampanyayı karıştırır); alternatif: burulma eşiğini kısıt (g-kapısı) yapıp Tu > eşik kesitleri elemek (donatı eklemeden; muhafazakâr, ek kod küçük).
- Büyük (big) ve ort tasarımlarında PatLLF = 0 ile B1/B1b GEÇTİ: bu tasarımlarda gerekli As kimliği tutuyor (burulma eşik altında).

## 5. GATES_FROZEN SHA (soru 5)

`GATES_FROZEN.md` mevcut SHA-256 `fa3d1d2f5fd6668b9016cafbaf1c79a4f11e0662ddbe5a49336e7a5403f21b02`, 12 701 bayt (yeniden hesaplandı, 2026-11-23; dosya DEĞİŞTİRİLMEDİ). `104234048fc5…` kaynağı belgelenmemiş: **AÇIK — kaynak belirsiz** (GATES_V3.md §1). Bundan sonra salt-eklemeli, sürümlü kapı dosyası kuralı: `GATES_V3.md` (yeni dosya; V2c kapıları ve EK).

## 6. Yapılamayanlar / sınırlamalar

1. Uygun tasarım sayısı 3 (mid, big, ort); hakem ≥ 4 önerdi: yapılmadı (yeni tasarım üretimi optimizer koşusu/uygunluk taraması gerektirir; "YAPILMADI").
2. B1/B1b tanısı mid üzerinde ayrıntılıdır (kombinasyon düzeyinde G01–G10 ve E25/E27); big/ort B1 uyumu envelope düzeyindedir (PatLLF 0 koşusu); lifli kesit yok.
3. PatLLF payının ETABS iç formülü belgelenmedi (BİLİNMİYOR); PatLLF = 0'ın "doğru" karşılaştırma olduğu iddiası programın açık desen kombinasyonlarına dayanır (ÇIKARIM; ETABS kılavuzuna atıf yok).
4. Burulma tanısı mid E25 (G03, G10) için ETABS tablosundan ve tüm tasarımlar için FEM T zarfındandır; ETABS Tu değeri doğrudan okunmadı (ETABS TLngRebar > 0 ve FEM Tmax > eşik tutarlıdır).
5. J: kalibrasyon sabiti ETABS 22.6.0'a özgü; V3'te DLL değişirse yeniden okunur (`jprobe`).
6. Hiçbir V2c sonucu "bağımsız doğrulama" değildir.

## 7. Dosyalar (`04_Results/ex3/v2c_diag/`)

`V2C_REPORT.md`, `GATES_V3.md`, `V2C_GATES.md` + `v2c_gate_summary.csv` + `v2c_cd2_2x2.csv` (betik `tools/v2c_diag_tables.py`), `V2C_J_TABLE.md` + `v2c_j_summary.csv` (`tools/v2c_j_table.py`), `face_check.csv`, `torsion_envelope.csv`, `bdiag_mid*` (ETABS tablo dökümleri), `dc_pat0_{mid,big,ort,min}`, `mid_sdcD_assign`, `mid_sdcA_default`, `j_v2a/`, `j_v2b/`, `jprobe/`, `tests_exJ.txt`, `SHA256SUMS.txt`. Kaynak: `program_work/{Ex3ModelJ, Ex3ModelJ.Tests, EtabsEx3Dd, EtabsEx3J, Ex3FaceCheck, EtabsEx3Dd_dll}`.
