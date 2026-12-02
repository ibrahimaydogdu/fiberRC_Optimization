# GATES_V5_READY_TO_FREEZE.md: dondurmaya hazır sürüm adayı (2026-12-02)

**DURUM: DONDURULMUŞ DEĞİL** (IA-7 onayı verildi 2026-12-02 ama geçerlilik koşulu: `GATES_V5.md` yazımı, T-5 kararı, Gemini commit hash'i). Bu dosya `GATES_V5_DRAFT.md` + K1–K7 (IA onaylı 2026-12-02) + T-1…T-5 düzeltmelerinin birleşik metnidir; `GATES_V5.md` değildir. `GATES_V5_DRAFT.md`, `GATES_V5_FREEZE_RECORD_DRAFT.md`, `N2_PLAN_v2.md`, `v5_gate_table.py` baytlarına DOKUNULMADI. Dondurma yalnız IA-7 (AGENTS kural 10 açık onayı) + Gemini commit hash'i ile olur. IA'nın "K1–K7 onaylıyorum" mesajı **dondurma onayı değildir**. "Kurallar donduruldu", "ön kayıtlı", "N2 başladı" denmez. Hiçbir sonuç makale bulgusu değildir.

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
`v5_gate_table.py` **yazıldı** (V3a; yalnız `--dry` kuru koşu sınandı, gerçek mod N2 verisiyle sınanmadı: T-5); T-5c ile `v5_gate_table_v2.py` v2.1 (N2 VU okuyucusu + eksik-girdi stderr uyarısı; yalnız sentetik denendi) aday. SHA dondurmada yeniden ölçülür ve P00 koşusu başladıktan sonra dosya düzenlenmez.

**N2 kapsamı (net):** N2 = 7 sınıf-tasarımı (A1, A2, B, C, D, E, F) için FEM-only üretimli adayların hold-out sınıf-kapsama ve kapı kontrolüdür. **N2 optimum doğrulaması değildir.** Gerçek optimumlar N2'ye karıştırılmaz; optimum doğrulaması V3 hold-out'tur (≥ 3 gerçek optimum, ETABS yeniden analiz). `Ex3PlanN2` kodu YAZILDI (IA-6, 2026-12-02; `n2_plan/N2_CODE_REPORT.md`): FEM-only aday kümesi B, D (+ post-hoc okumayla F); A1, A2, C, E "ARANDI, BULUNAMADI" (IA kararı: tanımlar değişmez). N2 ETABS koşusu yapılmadı.

## 5. ELENENLER, 6. Koşu günlüğü (dörtlü SHA), 7. Yasak iddialar, 8. Kullanım sınırı
GATES_V5_DRAFT §5–§8 aynen. Yasak ek: "T-1…T-5 dondurulmuş metinde çözüldü" (IA-7 öncesi), "betik N2 verisiyle sınandı", "N2 optimumları doğruladı".

## 9. T-1…T-5 durumu

| # | Tutarsızlık | Durum |
|---|---|---|
| T-1 | K2 KAPALI ↔ AÇIK | **Kapatıldı (belgede):** IA K2 = AÇIK onayladı; bu dosya AÇIK yazar. `GATES_V5_DRAFT` baytları değişmedi (eski sürüm) |
| T-2 | Sütun tanımı (2 ↔ 3 sütun) | **Kapatıldı:** §2 betikle hizalı |
| T-3 | Eskimiş "yazılmadı" cümleleri | **Kapatıldı:** §4 |
| T-4 | V5-DESEN / K4 | **Kapatıldı:** §3 (dd BİLGİ) |
| T-5 | Betik gerçek modda N2 dizin düzeniyle sınanmadı (R-4) | **KAPANDI (b + c + IA kararları 1-4, 2026-12-02; FEM-only, ETABS'siz): ETABS oturumu için hazır; gerçek ETABS verisiyle sınanmadı.** (b) `colnoex_N2-{B,D,F}.csv` + `beamvu_N2-{B,D,F}.csv` üretildi (`n2_plan/colnoex_n2/`, SHA `T5_REPORT.md` §1; kopya `v2e/colnoex/`, `v2e/beamvu/`). (c) `tools/v5_gate_table_v2.py` (v2.1, SHA `2c8181a45caba8d740a069474c0a41510e09b87bfa16a64388c7b3fcc3447362`; önceki v2 `5cddd468…1d63` SUPERSEDED; eski `e7ff2e71…c378` bayt aynı; yalnız ekleme, 0 satır silindi; mevcut girdilerde çıktı eşit: `n2_plan/T5_REGRESS/`). Sentetik dry-run (SENTETİK, kanıt değil: `T5_SENTETIK_v2`) tam+kısmi düzen hatasız; kısmi düzende eksik dosya hücreyi sessizce ÜRETMİYOR (6 beklenen N2/P00 hücresi sayılmalı). Kararlar: (1) FEM uç Vu + `etabs_av_s` yeterli; (2) N2 çıktıları `v2d/etabs/N2-X_P00/`; (3) ETABS kurucusu T1 DLL'li, yalnız not (üç tasarımda donatı aynı, 0/414; T3'lü kurucu yapılmaz); (4) stderr uyarısı eklendi (v2.1). Rapor: `n2_plan/T5_REPORT.md`; **GATES_V5.md yazılmadı** |

Not: "kapatıldı" bu hazır-sürüm metninde demektir; resmî kapanış IA-7 dondurmasıdır.

## 10. Dondurma adımları (FREEZE_RECORD §3'e göre güncel)

| Adım | Sorumlu | Durum |
|---|---|---|
| 1 K1–K7 yazılı karar | IA | **YAPILDI** (2026-12-02) |
| 2 PCR-Ö3-T3 onayı; PCR-Ö3-AX kararı | IA | **YAPILDI** (IA-2, IA-3 onaylı 2026-12-02) |
| 3 T3↔T0 / T3↔T2 regresyonu; PCR-AX uygulanırsa runner bit-bit regresyonu | Claude | **YAPILDI** (T3↔T0; `v3c_ax/REGRESS_AX.md` 18/18) |
| 4 `GATES_V5.md` yazımı (bu dosya + IA-7 sonrası son düzeltmeler) | Claude | Hazır sürüm bu dosya; donmuş `GATES_V5.md` IA-7 sonrası |
| 5 Gemini commit (GATES_V5.md, betik, T3 klasörleri vb.); hash = zaman damgası | Gemini | İkili kümesi/WP-8 betiği/`Ex3PlanN2` commit'i YAPILDI (`bcff70a4004540f146dc5392a8da6f6f279772b0`); `GATES_V5.md` commit'i bekliyor |
| 6 Kayıt tablosu doldurulur; sonra düzenlenmez | Claude → Gemini | Bekliyor |
| 7 `Ex3PlanN2` + ELENENLER şablonu; IA açık onayı | Claude/IA | **YAPILDI** (IA-6; `run1`/`run2`, `run2_Fposthoc` iki bağımsız çalıştırma; N2 doğrulaması değil) |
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
| `v5_gate_table.py` SHA-256 | **aday (T-5c + b3, IA onaylı): `v5_gate_table_v2.py` v2.1 `2c8181a45caba8d740a069474c0a41510e09b87bfa16a64388c7b3fcc3447362`** (önceki v2 `5cddd468…1d63` SUPERSEDED) (eski `e7ff2e71…c378` bayt aynı, geri dönüş mümkün); Gemini commit sonrası doldurulacak (dondurma anında yeniden ölçülür) |
| `GATES_V5.md` SHA-256 + bayt | Gemini commit sonrası doldurulacak |
| Koşucu SHA-256 | `Ex3RunnerT3AX.exe` `8bcc277ff906fab3dc1666d74f9f407553f648af8898e9238a6f76fa1b8362e1` (IA-3 onaylı) |
| `Ex3PlanN2` SHA-256 | iki derleme: varsayılan kural `70abe00bab4f0b479c36f1de4e59dee3bca6b8038fd94839f529d0130eeb6898`; `--fRule posthoc` bayraklı `a4ca235fe2b25860e47e09df569ec55ca302d8a9d5c39391abf8440362807bb4` (N2 aday listeleri: FREEZE_RECORD_DRAFT §1) |
| Gemini commit hash'i | ikili kümesi/WP-8 hazırlığı: `bcff70a4004540f146dc5392a8da6f6f279772b0`; `GATES_V5.md` dondurma commit'i: doldurulacak |
| **IA dondurma onayı (IA-7, AGENTS kural 10)** | **ONAYLI (IA 2026-12-02): dondurma Gemini commit sonrası SHA ile; T-5 kararlarını KAPSAMAZ; dosya hâlâ DONDURULMADI** |
