# EX3_CAMPAIGN_PREREG_v0.3_DRAFT.md: Ö3 kampanya ön kaydı, v0.3 TASLAĞI (2026-12-01)

**DURUM: TASLAK, IA ONAYI BEKLER. Kural dondurma YOK, kampanya başlatma YOK.** `EX3_CAMPAIGN_PREREG.md` (v0.2) baytları DEĞİŞTİRİLMEDİ; bu dosya onun **eki/yerine geçecek adaydır**. Onaylanırsa v0.2 §10 değişiklik kaydına "v0.3" satırı eklenir (Gemini commit = harici zaman damgası; commit olmadan "ön kayıtlı" denmez). Hiçbir sayı makale bulgusu değildir. Yazar: Claude Code alt ajanı. Kaynaklar: `PREREG` v0.2, `04_Results/ex3/pilot_wp8/PILOT_STATUS.md` (§2, §6, §9), `04_Results/ex3/v2e/GATES_V5_DRAFT.md` §0, `PROGRAM_CHANGE_REQUESTS.md` (PCR-Ö3-T3, PCR-Ö3-AX taslağı), `04_Results/ex3/v3b_regress/REGRESS_T3_T0.md`.

## 1. v0.2 → v0.3 değişiklik özeti (hepsi IA onayı bekler)

| # | v0.2 yeri | v0.3 önerisi | Gerekçe |
|---|---|---|---|
| 1 | §10 "ikili SHA-256 kümesi", `PREREG:72`, `:88` (T0 `0379101b…`) | Kampanya ikilisi **T3** (`Ex3Model.dll` `0828f28f…3477`) + T3 kopya koşucu (PCR-AX'li sürüm; SHA dondurmada) | T0 ile bit-bit aynılık artık sağlanamaz: J düzeltmesi (`Ex3Torsion.MakeSection`) ve T1 burulma tasarımı kasıtlı değişikliklerdir (`REGRESS_T3_T0.md`). Doğru regresyon zinciri T3-kapalı ↔ T2 (20/20 bit-bit, V3a) ve T3-kapalı ↔ T0 "beklenen/beklenmeyen fark" tablosudur. |
| 2 | `PREREG:88` ("bayrak kapalı = 0379101b… bit-bit") | "bayrak kapalı = T3-kapalı (T2) bit-bit; T0'dan farkı `REGRESS_T3_T0.md` açıklar" | Aynı |
| 3 | §2 madde 14 / §2 yeni | `NoNonSwayExemption` (K2), `IncludeDD` (K4) kampanya konfigürasyonu yazılır (bkz. §3) | Çalışma kararı HANDOFF (144) ve pilot (`NoNonSwayExemption=True; IncludeDD=False`) yazılı kayda geçmedi |
| 4 | §4 günlük alanları | + `axRatio` alanları (PCR-Ö3-AX); + günlük başlığında `NoNonSwayExemption`, `IncludeDD` | Pilot kriteri `PREREG:46` ölçülemedi (`PILOT_STATUS` §9 md 4) |
| 5 | §10 tohum kuralı | Tohum bloğu ve ayrık kümeler (§2) | Pilot/regresyon/N2 tohumlarıyla çakışma olmasın |
| 6 | §6 süre | dop 2 ve dd KAPALI için güncellenmiş süre tahmini (§4) | Pilot ölçümü |
| 7 | §6 çıkış kuralı / sayaç | Sayaç 2026-11-22 + 42 gün = **2027-01-03** (hesaplanmış) yazılı; IA bekleme günleri ayrı raporlanır (v0.2 kuralı aynen) | `PILOT_STATUS` §1 |

Değişmeyenler (v0.2 aynen): model, kombinasyonlar, kısıtlar g1–g10, g9 raporlanır/kısıt değil, fiyat 90 TL/kg, Holm ailesi 3 test, +∞ sansür kuralı, lif = 0 raporlaması, yasak iddialar, duyarlılıklar, doğrulama kapıları, sınırlamalar.

## 2. Tohum kuralı (öneri)

- Koşu `n` (1…30) için `seed = seed0 + n`; yöntem ve senaryo (lifsiz/lifli) için **aynı seed0 = 5000** ⇒ kampanya tohumları 5001–5030. "Aynı tohum eşleme anlamına gelmez" (v0.2 §10) aynen.
- **Ayrık kümeler (kullanılmış):** pilot A 1001–1010; pilot B 2001–2003; T3↔T0 regresyonu 3001–3003 (`v3b_regress`); N2 havuz tohumları 8001–8004 (`N2_PLAN_v2.md` §3 ve v2 havuz) ve 8242/8500 (iniş/havuz B). **5001–5030 bunlarla kesişmez** (hesaplanmış, çakışma yok). Resmî WP-8 yeniden turu (öneri) tohum 4001–4010. RAND tabanı aynı seed0 (5001–5030), tek tohumlu `System.Random`.
- Tohum kuralı koşudan sonra değiştirilmez; yeni tohum ancak yeni etiketli seri olur.

## 3. K1–K7: Claude önerileri (hepsi **IA onayı bekliyor**; gerekçeler kayıtlı kaynaklardan)

| # | Karar | Claude önerisi | Gerekçe ve kaynak | Risk / not |
|---|---|---|---|---|
| K1 | ph/8 etriye aralığı | **AÇIK** (ACI 318M-14 9.7.6.3.3); kapalı varyant yalnız ek materyal duyarlılığı | `PROGRAM_CHANGE_REQUESTS.md` PCR-Ö3-T2 "Önerilen karar": ACI zorunlu, iç + dış hakem; ph/8 payı T1 maliyet artışının ≈ %25–37'si | Kampanya maliyeti kapalı varyanta göre yüksek (ayrı satır raporlanır); maliyet yüzeyinde süreksizlik notu |
| K2 | `NoNonSwayExemption` | **AÇIK** (kampanya ETABS-hizalı) | PCR-Ö3-T3: "kampanya/N2/V3 konfigürasyonu `NoNonSwayExemption` AÇIK"; pilot AÇIK koştu; V3 kapısında FEM ↔ ETABS tutarlılığı (V2E §5: muafiyet farkı ETABS-DOĞRUDAN) | **TUTARSIZLIK:** `GATES_V5_DRAFT.md` §0 K2 "varsayılan KAPALI" yazıyor; PCR-T3 ve HANDOFF (144) AÇIK. IA tek satırla netleştirir; GATES_V5 metni dondurmada buna göre düzeltilir. AÇIK = ACI 6.2.5 muafiyeti uygulanmaz (ETABS davranışı): makalede sapma olarak beyan; muafiyetli tek-FE yeniden değerlendirme nihai optimumda raporlanır; "ACI uyumlu" denmez |
| K3 | `ShearAtFace` / T2-1b | **KODLANMAZ** (taslakla aynı) | GATES_V5_DRAFT §0, §3 V-KESME: post-processing iki sütun | — |
| K4 | `IncludeDD` (F642 dd) | **KAPALI** (kampanyada); dd kontrolü yalnız nihai/V3 tasarımlarda tek-FE (`--dd 1`) olarak raporlanır | V3a: dd FE süresini **+%33,8** artırır (K4(b) eşiği %10 AŞILDI, `PCR-Ö3-T3` kaydı); kampanya süresi ≈ 1,34 katına çıkar; maliyet etkisi sabit x'te +%0,02–0,03 (V2F_REPORT §5) | dd kapalıyken kısıt kümesi F642 dd desenini kapsamaz; bir optimumda dd ihlali çıkarsa raporlanır, "kampanya tüm desenlerde uygun" denmez |
| K5 | max(program, ETABS) | `MAX_RULE.md` aynen (raporlama/telafi; "optimum" denmez) | GATES_V5_DRAFT §0 | — |
| K6 | 2^8 tüm-desen | FEM'e **EKLENMEZ**; ek materyal duyarlılığı | GATES_V5_DRAFT §0 | — |
| K7 | DLL SHA-256 | **T3 `Ex3Model.dll` 0828f28f…3477** (K2/K4 yukarıdaki gibi çalışma-zamanı bayrağıyla) + T3 koşucu (PCR-AX uygulanmış, SHA dondurmada yazılır); yan DLL'ler: FemCore `8da9dfd2…`, RcCore `14f84b75…`, FemRcModel `c1a95951…`, Ex2Model `f7207d66…`, MathNet `85cbaa2c…`, System.ValueTuple `ad95c2b9…` (tam SHA'lar pilot `SHA256SUMS.txt`) | `PILOT_STATUS` §9, `SHA256SUMS.txt` | **Önkoşul:** PCR-Ö3-T3 IA onayı + `REGRESS_T3_T0.md` sonucu; T3 klasörleri git'te izlenmiyor (`??`): Gemini commit hash'i yoksa dondurma kaydı geçersizdir |

## 4. PILOT_STATUS §6 engelleriyle uyum

| Engel (`PILOT_STATUS` §6) | v0.3'te karşılığı |
|---|---|
| 1 K1–K7 | §3 (öneriler, IA onayı bekler) |
| 2 T3 onayı ve ikili kümesi T0 → T3 | §1 #1–2; PCR-Ö3-T3 onayı IA'dadır |
| 3 Gemini commit | v0.3 + T3 + pilot + `v3b_regress` dosyaları commit edilir; hash dondurma kaydına (§10 tablosu) yazılır |
| 4 Claude: regresyon, eksenel çekme PCR, N2/GATES_V5 | Regresyon: `04_Results/ex3/v3b_regress/REGRESS_T3_T0.md` (ölçüldü: bit-bit değil, fark J + T1 burulma tasarımı); PCR-Ö3-AX taslağı; GATES_V5 dondurma kaydı ve N2 gereksinimleri ayrı taslaklar (`04_Results/ex3/v2e/GATES_V5_FREEZE_RECORD_DRAFT.md`, `04_Results/ex3/v2e/N2_PLAN_v3_REQUIREMENTS.md`) |
| 5 IA/ETABS: N2, V3 hold-out | Bu belgenin kapsamı dışı; `04_Results/ex3/IA_ACTION_LIST.md` |
| 6 Resmî WP-8 turu | Öneri: dondurulmuş ikili + `--dop 2` + tohum 4001–4010, 100 FE; bu teknik pilot ön-dondurma tanısıdır |

**Pilot bulgularından gelen ön kayıt notları (betimsel, bulgu değil):** (i) g9 eskalasyonu pilotta tetiklenmedi (en büyük uygun-FE oranı 8,3e-4, eşik 2,0e-3; `PILOT_STATUS` §9); `PREREG:20` kuralı değişmez. (ii) Kenara yapışma (kiriş genişliği alt sınır 200 mm sık, kolon C3 sık): kutu kuralı değişmez, genişletme yalnız post-hoc etiketli ayrı seri (`PREREG:55`). (iii) Lifli 9 koşunun 5'inde bazı gruplarda doz 0: `PREREG` §5.1 ve §5.5 (lif = 0 bağları) geçerli. (iv) Rüzgâr yalnız kolonlar için bağlayıcı: yorum "pilot konfigürasyonunda" ile sınırlı.

**Süre tahmini (ölçülmüş birim süreden hesaplanmış, `PILOT_STATUS` §5):** ≈ 0,27 s/FE/iş parçacığı; 1,8 M FE (+0,6 M RAND). dop 4: 33 / 45 saat; **dop 2: 67 / 90 saat**; dd AÇIK olsaydı ×1,34 (K4 gerekçesi). Pilot makinesi 4 çekirdekli; "çekirdeklerin yarısından fazlası yok" kuralıyla kampanya dop 2 ile ≈ 2,8–3,8 gün sürer. **PILOT_STATUS §7 çizelgesi dop 4 (33 saat) varsayar; dop 2 için kampanya en geç başlama tarihi öne çekilir** (bkz. `04_Results/ex3/IA_ACTION_LIST.md`). Kampanya makinesi/dop IA kararıdır.

## 5. Regresyon ölçütü (PREREG:88'in v0.3 biçimi)

Bir PCR (ör. PCR-30 EK-1 tolerans bayrağı, PCR-Ö3-AX runner günlüğü) onaylanırsa: bayrak kapalı/yalnız günlük = **T3-kapalı** çıktısıyla bit-bit aynı (≥ 3 tohum, `--dop 1`; DLL değişirse DLL SHA, runner değişirse yalnız yeni alan satırları hariç). Karşılaştırma satırları: `Fpen`, `cost`, `x`, `maxG`, `bestFeasible_*`, `feas_summary`, `sway_summary`, `errors` (süre/başlık/SHA satırları hariç). T0'a karşı bit-bit aranmaz.

## 6. Hâlâ AÇIK (v0.3'ün de çözmediği)
W-2 lif fiyatı (tedarikçi yanıtı yok → 90 TL/kg ÇŞİDB), PCR-30 (tolerans) askıda, PCR-27, N2 koşusu (ETABS), ≥ 3 gerçek optimum (V3 hold-out), GATES_V5 dondurma, kural dondurma tarihi (bu dosya yazmaz), 2026-12-15 karar günü (`04_Results/ex3/IA_ACTION_LIST.md`).
