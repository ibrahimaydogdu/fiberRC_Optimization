# GATES_V5_READY_TO_FREEZE.md: dondurmaya hazır sürüm adayı (2026-12-02)

**DURUM: DONDURULMUŞ DEĞİL.** Bu dosya `GATES_V5_DRAFT.md` + K1–K7 (IA onaylı 2026-12-02) + T-1…T-5 düzeltmelerinin birleşik metnidir; `GATES_V5.md` değildir. `GATES_V5_DRAFT.md`, `GATES_V5_FREEZE_RECORD_DRAFT.md`, `N2_PLAN_v2.md`, `v5_gate_table.py` baytlarına DOKUNULMADI. Dondurma yalnız IA-7 (AGENTS kural 10 açık onayı) + Gemini commit hash'i ile olur. IA'nın "K1–K7 onaylıyorum" mesajı **dondurma onayı değildir**. "Kurallar donduruldu", "ön kayıtlı", "N2 başladı" denmez. Hiçbir sonuç makale bulgusu değildir.

## 0. K1–K7 (IA onaylı 2026-12-02; K2 tutarsızlığı kapatıldı)

| # | Karar | Değer |
|---|---|---|
| K1 | ph/8 | AÇIK (ACI 318M-14 9.7.6.3.3); kapalı varyant yalnız ek materyal |
| K2 | `NoNonSwayExemption` | **AÇIK** (kampanya/N2/V3 konfigürasyonu `--noex 1`). Eski GATES_V5_DRAFT §0 "varsayılan KAPALI" ifadesi geçersiz; AÇIK = ACI 6.2.5 muafiyeti uygulanmaz (ETABS davranışı), makalede sapma olarak beyan |
| K3 | `ShearAtFace` / T2-1b | KODLANMAZ; Vu karşılaştırması post-processing iki sütun |
| K4 | `IncludeDD` | **KAPALI** (`--dd 0`); dd yalnız nihai/V3 tasarımlarda tek-FE |
| K5 | max(program, ETABS) | `MAX_RULE.md` aynen |
| K6 | 2^8 tüm-desen | FEM'e eklenmez; ek materyal |
| K7 | DLL | T3 `Ex3Model.dll` `0828f28fe8f91e9227ea211b805605fb2530d25c5554ff40fd02a3e181a23477` |

## 1. Sürekli kurallar
`GATES_V4.md` §2 aynen (R-PAT P00 birincil / P75 zorunlu eşlik, R-TOL, R-SINIF, R-LIF) + GATES_V5_DRAFT §1 eklemeleri: her kapıda "dolu / boş geçiş" ayrı yazılır, boş geçiş "GEÇTİ" sayılmaz; her tasarım "n1–n9 = bir kez ayar için kullanıldı, hold-out değil" etiketi taşır; iki/üç sütun kuralı (§2).

## 2. Sütunlar (T-1, T-2 düzeltmesi: `v5_gate_table.py:30` tanımıyla hizalı, betik değişmez)

| Sütun | Tanım |
|---|---|
| **A: kampanya** | kampanya konfigürasyonu (K2 AÇIK, K4 KAPALI): programın kampanyada çalıştığı davranış; eşik gevşetilmez |
| **B: ETABS-hizalı** | kesme: ETABS sabitleri (κ = 0,1661; fyt = min(fy; 413,685)) ve Vu uç istasyonu, post-processing; Av,min bölgesi ETABS 420 MPa. Yalnız tanı/kimlik, kampanya sonucu değil |
| **X: ACI-muafiyetli** | δns muafiyeti uygulanan (ACI 6.2.5) tek-FE yeniden değerlendirme; **BİLGİ**, kapı değil |

Bayrak AÇIK iken kalan fark gerçek artıktır; "bilinen sebepli" yalnız sebebi ETABS-DOĞRUDAN + HESAP ile gösterilmişse sayılır (δns: V2E §5; kesme sabitleri: V2E §3). Eşik her sütunda aynıdır.

## 3. Kapılar
GATES_V5_DRAFT §3 tablosu aynen (V5-PREF, COMBO-DEF/FZ/FE4, REG, UNIT, B1/B1b, KESME (B2), CD1, CD3 iki yönlü, CD2/CD2b, CD-KAP, T-ENV/AL/AT/DUY, P75, MAX, BOŞ) ile şu değişiklikler:
- **V5-REG:** kapalı bayraklar = **T3-kapalı ≡ T1 ≡ T2** bit-bit (V3a 20/20; `REGRESS_T3_T0.md` T1↔T3-kapalı 6/6); T0 ile bit-bit aranmaz.
- **V5-DESEN (T-4):** K4 KAPALI olduğundan dd kapsaması kampanya DLL'i için **BİLGİ**; dd yalnız nihai/V3 tasarımlarda `--dd 1` tek-FE sonucuyla raporlanır. "Kampanya tüm desenlerde uygun" denmez.
- Eşikler: B1 0,98–1,10; B1b ≤ 1 + R-TOL; KESME B 0,98–1,02, A BİLGİ; CD1 = 0 (boş-geçiş uyarısı); CD3 alt ≥ 0,95, üst ≤ 1,10, ek ≥ 0,90; CD2/CD2b ≥ 0,95. Hiçbiri gevşetilmez.

## 4. Tasarım sınıfları ve N2 (T-3 düzeltmesi)
`v5_gate_table.py` **yazıldı** (V3a; yalnız `--dry` kuru koşu sınandı, gerçek mod N2 verisiyle sınanmadı: T-5). SHA dondurmada yeniden ölçülür ve P00 koşusu başladıktan sonra dosya düzenlenmez.

**N2 kapsamı (net):** N2 = 7 sınıf-tasarımı (A1, A2, B, C, D, E, F) için FEM-only üretimli adayların hold-out sınıf-kapsama ve kapı kontrolüdür. **N2 optimum doğrulaması değildir.** Gerçek optimumlar N2'ye karıştırılmaz; optimum doğrulaması V3 hold-out'tur (≥ 3 gerçek optimum, ETABS yeniden analiz). `Ex3PlanN2` kodu YAZILMADI (IA-6).

## 5. ELENENLER, 6. Koşu günlüğü (dörtlü SHA), 7. Yasak iddialar, 8. Kullanım sınırı
GATES_V5_DRAFT §5–§8 aynen. Yasak ek: "T-1…T-5 dondurulmuş metinde çözüldü" (IA-7 öncesi), "betik N2 verisiyle sınandı", "N2 optimumları doğruladı".

## 9. T-1…T-5 durumu

| # | Tutarsızlık | Durum |
|---|---|---|
| T-1 | K2 KAPALI ↔ AÇIK | **Kapatıldı (belgede):** IA K2 = AÇIK onayladı; bu dosya AÇIK yazar. `GATES_V5_DRAFT` baytları değişmedi (eski sürüm) |
| T-2 | Sütun tanımı (2 ↔ 3 sütun) | **Kapatıldı:** §2 betikle hizalı |
| T-3 | Eskimiş "yazılmadı" cümleleri | **Kapatıldı:** §4 |
| T-4 | V5-DESEN / K4 | **Kapatıldı:** §3 (dd BİLGİ) |
| T-5 | Betik gerçek modda N2 dizin düzeniyle sınanmadı (R-4) | **AÇIK:** N2 öncesi boş deneme (hata testi) gerekir; yapılmadı |

Not: "kapatıldı" bu hazır-sürüm metninde demektir; resmî kapanış IA-7 dondurmasıdır.

## 10. Dondurma adımları (FREEZE_RECORD §3'e göre güncel)

| Adım | Sorumlu | Durum |
|---|---|---|
| 1 K1–K7 yazılı karar | IA | **YAPILDI** (2026-12-02) |
| 2 PCR-Ö3-T3 onayı; PCR-Ö3-AX kararı | IA | **AÇIK** (IA-2, IA-3) |
| 3 T3↔T0 / T3↔T2 regresyonu; PCR-AX uygulanırsa runner bit-bit regresyonu | Claude | T3↔T0 YAPILDI; PCR-AX bekler |
| 4 `GATES_V5.md` yazımı (bu dosya + IA-7 sonrası son düzeltmeler) | Claude | Hazır sürüm bu dosya; donmuş `GATES_V5.md` IA-7 sonrası |
| 5 Gemini commit (GATES_V5.md, betik, T3 klasörleri vb.); hash = zaman damgası | Gemini | Bekliyor |
| 6 Kayıt tablosu doldurulur; sonra düzenlenmez | Claude → Gemini | Bekliyor |
| 7 `Ex3PlanN2` + ELENENLER şablonu; IA açık onayı | Claude/IA | Bekliyor (IA-6) |
| 8 N2 ETABS koşusu (P00 sonra P75, tek örnek, 22.6.0.4035) | IA/ETABS | Bekliyor |

## 11. Kayıt tablosu

| Öğe | Değer |
|---|---|
| IA kararı K1 | AÇIK (onaylı 2026-12-02) |
| IA kararı K2 | AÇIK (onaylı 2026-12-02) |
| IA kararı K3 | KODLANMAZ (onaylı 2026-12-02) |
| IA kararı K4 | KAPALI (onaylı 2026-12-02) |
| IA kararı K5 | `MAX_RULE.md` aynen (onaylı 2026-12-02) |
| IA kararı K6 | FEM'e eklenmez (onaylı 2026-12-02) |
| IA kararı K7 (DLL SHA-256) | `0828f28f…3477` (onaylı 2026-12-02) |
| `v5_gate_table.py` SHA-256 | aday `e7ff2e71…c378`; Gemini commit sonrası doldurulacak (dondurma anında yeniden ölçülür) |
| `GATES_V5.md` SHA-256 + bayt | Gemini commit sonrası doldurulacak |
| Koşucu SHA-256 | Gemini commit sonrası doldurulacak (PCR-AX kararına bağlı) |
| `Ex3PlanN2` SHA-256 | yazılmadı |
| Gemini commit hash'i | Gemini commit sonrası doldurulacak |
| **IA dondurma onayı (IA-7, AGENTS kural 10)** | **BEKLEMEDE (verilmedi)** |
