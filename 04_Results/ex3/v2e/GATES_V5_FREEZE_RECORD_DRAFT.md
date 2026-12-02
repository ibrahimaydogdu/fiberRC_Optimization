# GATES_V5 dondurma kaydı: TASLAK (2026-12-01)

**DURUM: TASLAK. DONDURULMADI. K1–K7 IA kararları "beklemede".** Bu dosya `GATES_V5_DRAFT.md` §9 "Kayıt" tablosunun doldurulacağı biçimi ve dondurma adımlarını yazar; `GATES_V5_DRAFT.md`, `N2_PLAN_v2.md`, `v5_gate_table.py` baytlarına DOKUNULMADI. Yazar: Claude Code alt ajanı. Bu kayıt harici zaman damgası değildir; zaman damgası = Gemini commit hash'i (HANDOFF kuralı). "Kurallar donduruldu", "ön kayıtlı", "N2 başladı" denmez (GATES_V5_DRAFT §7).

## 1. Dondurulacak dosyalar ve ölçülen SHA-256 (2026-12-01 anında; bayt sayıları dosyadan)

| Dosya | SHA-256 (ölçüldü) | Bayt | Not |
|---|---|---|---|
| `04_Results/ex3/v2e/GATES_V5_DRAFT.md` | `c3028d0bd2493ab7ee4986a8e3c257cad344370cb5f6b5b8559f1504dea5e8d3` | 8 298 | V2F `SHA256SUMS.txt:156` ile aynı; donmuş sürüm `GATES_V5.md` ayrı dosya olacak (aşağıda §3 adım 4) |
| `03_Code_Execution/tools/v5_gate_table.py` | `e7ff2e712138080503bf2636f0bc56e80742479dd4df07b1cc7acf19dae7c378` | 22 310 | Eşikler betik başı `THR` (kuru koşudan önce sabit; V3A_REPORT §5). Git'te `git status` temiz (izlenen) |
| `04_Results/ex3/v2e/N2_PLAN_v2.md` | `d3b99b7ecb7f40ca3f938a9990d3e68f574cfd294da73451e2a7bbce9f34a5e9` | 5 502 | V2F `SHA256SUMS.txt:157` ile aynı |
| `Ex3Model.dll` (T3) | `0828f28fe8f91e9227ea211b805605fb2530d25c5554ff40fd02a3e181a23477` | (dondurmada) | K7; T3 IA onayı + Gemini commit gerekir |
| T3 koşucu `Ex3RunnerT3.exe` | pilot: `d5b1fb9b417f00aacf70c9eeb9b00031374e39ffb9c84b2b71479dbaf6970383` | (dondurmada) | PCR-Ö3-AX uygulanırsa SHA değişir; dondurma o sürümle |
| `Ex3PlanN2` ve aday listesi | (yazılmadı) | — | gereksinimler: `N2_PLAN_v3_REQUIREMENTS.md` |

## 2. Dondurma öncesi çözülmesi gereken tutarsızlıklar (kod/belge okumasından; düzeltme dondurma sürümünde yapılır, taslak bayt değişmez)

| # | Tutarsızlık | Yer | Çözüm önerisi (IA onayı) |
|---|---|---|---|
| T-1 | **K2 varsayılanı:** GATES_V5_DRAFT §0 K2 "kampanya DLL'inde varsayılan KAPALI"; PCR-Ö3-T3 ve pilot (`NoNonSwayExemption=True`) kampanya konfigürasyonunu AÇIK yazar; `v5_gate_table.py:30` A sütununu "kampanya konfigürasyonu (NoNonSwayExemption AÇIK)" tanımlar (V2F_ERRATA madde 7 aynı çelişkiyi kayda geçirmişti) | `GATES_V5_DRAFT.md:10`, `PROGRAM_CHANGE_REQUESTS.md` PCR-Ö3-T3, `v5_gate_table.py:30` | K2 = AÇIK (v0.3 önerisi); GATES_V5 §0 ve §2'deki "A: ACI-varsayılan (muafiyet uygulanır)" tanımı, betikteki tanımla (A: kampanya = noex AÇIK; X: ACI-muafiyetli BİLGİ) hizalanır |
| T-2 | **Sütun tanımı:** GATES_V5_DRAFT §2 "A: ACI-varsayılan, B: ETABS-hizalı (noex AÇIK)"; betik "A: kampanya, B: ETABS-hizalı, X: ACI-muafiyetli BİLGİ" (3 sütun) | `GATES_V5_DRAFT.md:25-28`, `v5_gate_table.py:30` | Dondurma metni betiğin 3 sütunlu tanımını yazar; betik değişmez |
| T-3 | **Eskimiş cümle:** GATES_V5_DRAFT §4 "`v5_gate_table.py` henüz YAZILMADI" ve §9 "(yazılmadı)" | `GATES_V5_DRAFT.md:51`, `:75` | Dondurma sürümünde "yazıldı (V3a), SHA §1" |
| T-4 | **ETABS/dd kapsamı:** K4 kapalıysa V5-DESEN "dd kapsaması aranır" kapısı kampanya DLL'inde dd'siz FEM için BİLGİ olarak yazılmalı | `GATES_V5_DRAFT.md` §3 V5-DESEN | K4 kararına göre satır güncellenir |
| T-5 | **Betik yolu:** betik `04_Results/ex3` altında `v2d`, `v2e`, `v2f` dizinlerini ve ETABS CSV adlarını varsayar (`--dry` modu); N2 girdisi için (V3a sonrası) yeni dizin düzeni (ör. `n2/`) tanımsız | `v5_gate_table.py` başlık yorumu | N2 çıktı düzeni `N2_PLAN_v3_REQUIREMENTS.md` §4'te; betik gerçek (--dry olmayan) modda sınanmadı: N2 öncesi boş bir deneme koşusu (hata testi) gerekir |

## 3. Dondurma adımları (sıra; her adım için sorumlu)

1. **IA:** K1–K7 yazılı kararı (v0.3 taslağı §3; T-1…T-5 çözümü). *(IA)*
2. **IA:** PCR-Ö3-T3 onayı; PCR-Ö3-AX kararı (uygulanacaksa dondurmadan önce). *(IA)*
3. **Claude:** T3 ↔ T0 ve T3 ↔ T2 regresyonu (`v3b_regress/REGRESS_T3_T0.md`) + PCR-AX uygulanırsa runner bit-bit regresyonu. *(Claude, ≥ 3 tohum, `--dop 1`)*
4. **Claude:** `GATES_V5.md` (donmuş sürüm = taslak + T-1…T-5 düzeltmeleri + K1–K7 yazılı değerler) yazılır; `GATES_V5_DRAFT.md` değişmez. *(Claude)*
5. **Gemini:** `GATES_V5.md`, `v5_gate_table.py`, T3 kaynak/ikili klasörleri (şu an git'te `??`), pilot, `v3b_regress` commit; **commit hash'i** = harici zaman damgası. *(Gemini)*
6. **Claude:** §9 kayıt tablosu (aşağı) doldurulur: K kararları, DLL SHA, `v5_gate_table.py` SHA, `GATES_V5.md` SHA ve bayt, commit hash. Tablo doldurulduktan sonra `GATES_V5.md`, `v5_gate_table.py` P00 koşusundan sonra **düzenlenmez** (düzenlenirse tüm koşu geçersiz). *(Claude → Gemini commit)*
7. **Claude:** `Ex3PlanN2` yazımı (SHA) ve ELENENLER şablonu; **IA açık onayı** (AGENTS kural 10); sonra N2 aday üretimi. *(Claude/IA)*
8. **IA/ETABS oturumu:** N2 ETABS koşusu (P00 sonra P75, tek örnek, ETABS 22.6.0.4035). *(IA)*

## 4. §9 Kayıt tablosu (doldurulacak; değerler BEKLEMEDE)

| Öğe | Değer |
|---|---|
| IA kararı K1 | (beklemede) |
| IA kararı K2 | (beklemede) |
| IA kararı K3 | (beklemede) |
| IA kararı K4 | (beklemede) |
| IA kararı K5 | (beklemede) |
| IA kararı K6 | (beklemede) |
| IA kararı K7 (DLL SHA-256) | (beklemede; aday: `0828f28f…3477`) |
| `v5_gate_table.py` SHA-256 | aday: `e7ff2e71…c378` (beklemede: dondurma anında yeniden ölçülür; düzenlenirse değişir) |
| `GATES_V5.md` SHA-256 + bayt | (yazılmadı) |
| Koşucu SHA-256 | (beklemede; PCR-AX kararına bağlı) |
| `Ex3PlanN2` SHA-256 | (yazılmadı) |
| Gemini commit hash'i | (beklemede) |
| IA açık onayı (tarih) | (beklemede) |

## 5. Dondurma sonrası dörtlü SHA günlüğü (GATES_V5_DRAFT §6)
Her ETABS koşu günlüğünün başı: (1) DLL + EXE + tasarım x SHA; (2) `GATES_V5.md` SHA + bayt; (3) `v5_gate_table.py` SHA; (4) `ETABS.exe` + `ETABSv1.dll` SHA + sürüm; PatLLF argümanı.

## 6. Yapılamaz iddialar
GATES_V5_DRAFT §7 listesi aynen; ek: "T-1…T-5 çözüldü" (IA onaylamadan), "betik N2 verisiyle sınandı" (yalnız --dry kuru koşu yapıldı, V3A_REPORT §5).
