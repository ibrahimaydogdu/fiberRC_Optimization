# EX3_CAMPAIGN_PREREG_v0.3.md: Ö3 kampanya ön kaydı, v0.3 (2026-12-02)

**DURUM: K1–K7 IA onaylı 2026-12-02; DONDURULMADI; IA-2 / IA-3 / IA-5 / IA-6 / IA-7 bekliyor.** Kampanya başlatma YOK. `EX3_CAMPAIGN_PREREG.md` (v0.2) ve `EX3_CAMPAIGN_PREREG_v0.3_DRAFT.md` baytları DEĞİŞTİRİLMEDİ; bu dosya v0.3 taslağındaki K1–K7 önerilerinin IA onayıyla kayda geçmiş halidir. v0.3 ancak IA-2 onayı + Gemini commit hash'i (harici zaman damgası) ile "ön kayıtlı" sayılabilir; o zamana kadar "ön kayıtlı", "kurallar donduruldu" denmez. Hiçbir sayı makale bulgusudur denmez. Yazar: Claude Code.

## 0. Onay kapsamı (yanlış okunmasın)

IA'nın 2026-12-02 gerçek kullanıcı mesajı: "K1–K7 önerilerini onaylıyorum, devam et". Onaylanan YALNIZ `EX3_CAMPAIGN_PREREG_v0.3_DRAFT.md` §3'teki Claude önerileridir (aşağıda §1). **Onaylanmayanlar (bu belgede onaylı yazılmaz):**

| Kalem | Durum |
|---|---|
| IA-2: PCR-Ö3-T3 onayı ve ön kayıt ikili kümesinin T0 → T3 geçişi | **AÇIK.** K7 yalnız T3 `Ex3Model.dll` SHA'sını onaylar; PCR-Ö3-T3'ün kendisi ve ikili kümesi geçişi için ayrı açık onay gerekir |
| IA-3: PCR-Ö3-AX (kiriş eksenel çekme oranı günlüğü) | **AÇIK**, uygulanmadı |
| IA-5: resmî WP-8 turu | **AÇIK** |
| IA-6: N2 kodlama izni, R-1, R-2 | **AÇIK**, kod yazılmadı |
| IA-7: GATES_V5 dondurma (AGENTS kural 10 açık onayı) | **AÇIK**, dondurulmadı |
| Kampanya başlatma | **AÇIK**, yapılmadı |

## 1. K1–K7 kayıt tablosu (IA onaylı 2026-12-02)

| # | Karar | Onaylanan değer | Gerekçe ve kaynak | Sınırlama (makalede) |
|---|---|---|---|---|
| K1 | ph/8 etriye aralığı | **AÇIK** (ACI 318M-14 9.7.6.3.3). Kapalı varyant yalnız ek materyal duyarlılığı | PCR-Ö3-T2 "Önerilen karar"; iç + dış hakem | Kapalı varyanta göre maliyet yüksek, ayrı satır; maliyet yüzeyinde süreksizlik notu |
| K2 | `NoNonSwayExemption` | **AÇIK** (kampanya ETABS-hizalı; `--noex 1`) | PCR-Ö3-T3; pilot AÇIK koştu; V2E §5 muafiyet farkı ETABS-DOĞRUDAN. GATES_V5_DRAFT §0 "KAPALI" ifadesi **eski/hatalıydı**; `GATES_V5_READY_TO_FREEZE.md` AÇIK yazar (T-1 kapandı) | ACI 6.2.5 muafiyeti uygulanmaz: sapma olarak beyan; muafiyetli tek-FE yeniden değerlendirme nihai optimumda raporlanır; "ACI uyumlu" denmez |
| K3 | `ShearAtFace` / T2-1b | **KODLANMAZ**; Vu karşılaştırması post-processing iki sütun | GATES_V5_DRAFT §0, §3 V-KESME | Kesme iki sütunla (A/B) raporlanır |
| K4 | `IncludeDD` (F642 dd) | **KAPALI** (`--dd 0`); dd kontrolü yalnız nihai/V3 tasarımlarda tek-FE (`--dd 1`) | V3a: dd FE süresini +%33,8 artırır (eşik %10 aşıldı); sabit x'te maliyet etkisi +%0,02–0,03 (V2F_REPORT §5) | Kısıt kümesi dd desenini kapsamaz; "kampanya tüm desenlerde uygun" denmez |
| K5 | max(program, ETABS) | `MAX_RULE.md` aynen (raporlama/telafi; "optimum" denmez) | GATES_V5_DRAFT §0 | — |
| K6 | 2^8 tüm-desen | FEM'e EKLENMEZ; ek materyal duyarlılığı | GATES_V5_DRAFT §0 | — |
| K7 | DLL SHA-256 | **T3 `Ex3Model.dll` `0828f28fe8f91e9227ea211b805605fb2530d25c5554ff40fd02a3e181a23477`** (IA bu SHA'yı onayladı) | `PILOT_STATUS` §9, `SHA256SUMS.txt` | PCR-Ö3-T3 onayı (IA-2) ve Gemini commit hash'i olmadan dondurma geçersiz |

## 2. T3 ikili kümesi (K7; v0.2 §10 "ikili SHA-256 kümesi"nin v0.3 yerine geçecek hali; geçiş IA-2 onayına bağlı)

| Bileşen | SHA-256 | Not |
|---|---|---|
| `Ex3Model.dll` (T3) | `0828f28fe8f91e9227ea211b805605fb2530d25c5554ff40fd02a3e181a23477` | K7, IA onaylı |
| `FemCore.dll` | `8da9dfd2…` | tam SHA pilot `SHA256SUMS.txt` |
| `RcCore.dll` | `14f84b75…` | aynı |
| `FemRcModel.dll` | `c1a95951…` | aynı |
| `Ex2Model.dll` | `f7207d66…` | aynı |
| `MathNet.Numerics.dll` | `85cbaa2c…` | aynı |
| `System.ValueTuple.dll` | `ad95c2b9…` | aynı |
| Koşucu `Ex3RunnerT3.exe` | pilot sürümü `d5b1fb9b417f00aacf70c9eeb9b00031374e39ffb9c84b2b71479dbaf6970383`; PCR-Ö3-AX (IA-3) uygulanırsa **yeni SHA** | Koşucu SHA'sı dondurmada yazılır; "gemini commit sonrası doldurulacak" |

Çalışma-zamanı bayrakları (günlük başlığında yazılı olmak zorunda): `NoNonSwayExemption = True` (`--noex 1`), `IncludeDD = False` (`--dd 0`), `Ph8Enabled = True` (varsayılan). Yan DLL SHA'larının tamı dondurmada `SHA256SUMS.txt`'ten yeniden ölçülerek yazılır. T0 (`0379101b…`) kampanya ikilisi DEĞİLDİR (IA-2 onayı gelince).

## 3. v0.2 → v0.3 değişiklik özeti (v0.3 taslağı §1'in IA onaylı kısmı)

1. İkili kümesi T0 → T3 (IA-2 bekler; K7 SHA onaylı).
2. Regresyon ölçütü T3-kapalı bazlıdır (§4).
3. `NoNonSwayExemption` AÇIK ve `IncludeDD` KAPALI kampanya konfigürasyonu yazılı (§1 K2, K4).
4. Günlük alanları: + `axRatio` (PCR-Ö3-AX; IA-3 onayı gelirse); günlük başlığında bayraklar.
5. Tohum kuralı (v0.3 taslağı §2 aynen): `seed = 5000 + n`, n = 1…30 ⇒ 5001–5030; kullanılmış ayrık kümeler: pilot A 1001–1010, pilot B 2001–2003, T3↔T0 regresyonu 3001–3003, resmî WP-8 (öneri) 4001–4010, N2 havuz 8001–8004, 8242, 8500. Tohum kuralı koşudan sonra değiştirilmez.
6. Süre: dop 2 ve dd KAPALI için ≈ 0,27 s/FE/iş parçacığı (pilot makinesi) ⇒ 67 / 90 saat; bu makine ≈ 0,03–0,055 s/FE (200 FE ölçümü); kampanya makinesinde ≥ 1 000 FE ölçümü olmadan çizelgede kullanılmaz (IA-4).
7. Sayaç 2026-11-22 + 42 gün = 2027-01-03 (hesaplanmış); IA bekleme günleri ayrı raporlanır.

Değişmeyenler (v0.2 aynen): model, kombinasyonlar, kısıtlar g1–g10, g9 raporlanır/kısıt değil, fiyat 90 TL/kg, Holm ailesi 3 test, +∞ sansür kuralı, lif = 0 raporlaması, yasak iddialar, duyarlılıklar, doğrulama kapıları, sınırlamalar.

## 4. Regresyon ölçütü (PREREG:88 yerine, T3-kapalı bazlı)

Kaynak: `04_Results/ex3/v3b_regress/REGRESS_T3_T0.md`. Ölçülen: T3-kapalı ↔ T0 bit-bit DEĞİL (0/18 koşu); fark kasıtlı iki değişiklikten gelir (J düzeltmesi, aynı x'te ≤ 0,7 TL; T1 burulma tasarımı, burulma gerektiren 3/6 tasarımda ≈ +%5,1–5,2). T1 ↔ T3-kapalı 6/6 tasarımda tam çıktı bayt eşit; T3-kapalı ↔ T2 20/20 (V3a). Beklenmeyen kaynak bulunmadı. Aynı ikili/tohum/`--dop 1`: 9/9 yeniden koşu aynı.

**Yeni ölçüt:** (a) **T3-kapalı ≡ T1 ≡ T2** (davranış) temel alınır; **T0 ile bit-bit aranmaz** ve T0 sonuçlarıyla T3 sonuçları birleştirilmez. (b) Bayrak/runner PCR'ı (PCR-30 EK-1 tolerans bayrağı, PCR-Ö3-AX günlüğü vb.) onaylanırsa: bayrak kapalı/yalnız günlük = **T3-kapalı** çıktısıyla bit-bit aynı, ≥ 3 tohum, `--dop 1`; DLL değişirse DLL SHA, runner değişirse yalnız yeni alan satırları hariç. (c) Karşılaştırılan satırlar: `Fpen`, `cost`, `x`, `maxG`, `bestFeasible_*`, `feas_summary`, `sway_summary`, `errors` (süre/başlık/SHA satırları hariç). (d) Referans "T3-kapalı" çıktısı `--noex 0 --dd 0` ile üretilir (bayraklar kapalı); kampanya konfigürasyonu (`--noex 1 --dd 0`) ayrıca günlüklenir, regresyon referansı değildir. (e) Sınırlama: J ve T1'in yörünge etkisi ayrı ayrı ölçülmedi (yalnız `--evalonly`).

## 5. PILOT_STATUS §6 engelleri: güncel durum

| Engel | Durum |
|---|---|
| 1 K1–K7 | **Kapandı** (IA 2026-12-02) |
| 2 T3 onayı, ikili kümesi T0 → T3 | **AÇIK** (IA-2; yalnız K7 SHA onaylı) |
| 3 Gemini commit | Önceki commit a215e46 mevcut; bu belgeler ve karar kaydı yeni commit bekler (Gemini) |
| 4 Regresyon, PCR-AX, N2/GATES_V5 | Regresyon yapıldı; PCR-AX uygulanmadı (IA-3); N2 kodlanmadı (IA-6); GATES_V5 dondurulmadı (IA-7) |
| 5 N2 ETABS, V3 hold-out | IA/ETABS oturumu; N2 kapsamı için §6 |
| 6 Resmî WP-8 | IA-5 açık |

## 6. N2 ve V3 kapsam ayrımı (yanlış anlama önlemi)

- **N2** = 7 sınıf-tasarımı (N2-A1, A2, B, C, D, E, F) için FEM üretimli adayların **hold-out kapı/sınıf kapsama kontrolü** (V5 kapı tablosu, program ↔ ETABS karşılaştırması). **N2, kampanya optimumlarının doğrulaması DEĞİLDİR.** Gerçek optimumlar N2'ye karıştırılmaz (`N2_PLAN_v2.md` §1 md 6).
- **Optimum doğrulaması = V3 hold-out** (kampanya optimumları ETABS'te yeniden analiz; ≥ 3 gerçek optimum). Makalede "optimum ETABS ile doğrulandı" iddiası yalnız V3 sonrası ve lifsiz kapasite için kurulabilir.
- N2 ETABS koşusu tamamlansa dahi "program ETABS ile doğrulandı" denmez (GATES_V5 §7).

## 7. Hâlâ AÇIK
W-2 lif fiyatı (90 TL/kg ÇŞİDB kalır), PCR-30 (tolerans) askıda, PCR-27, N2 koşusu (ETABS), ≥ 3 gerçek optimum (V3), GATES_V5 dondurma, kural dondurma tarihi, 2026-12-15 karar günü (`04_Results/ex3/IA_ACTION_LIST.md`).

## 8. Dondurma kaydı (doldurulacak)

| Öğe | Değer |
|---|---|
| IA K1–K7 | onaylı 2026-12-02 (§1) |
| IA-2 (PCR-Ö3-T3 + ikili kümesi) | (beklemede) |
| T3 `Ex3Model.dll` | `0828f28f…3477` (IA onaylı) |
| Koşucu SHA-256 | Gemini commit sonrası doldurulacak |
| `EX3_CAMPAIGN_PREREG_v0.3.md` SHA-256 + bayt | Gemini commit sonrası doldurulacak |
| Gemini commit hash'i | Gemini commit sonrası doldurulacak |
