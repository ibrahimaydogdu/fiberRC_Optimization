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
| `Ex3PlanN2.exe` (varsayılan kural; `run1/`, `run2/`) | `70abe00bab4f0b479c36f1de4e59dee3bca6b8038fd94839f529d0130eeb6898` | — | önceki derleme; bayt kopyası `04_Results/ex3/n2_plan/prev_exe/Ex3PlanN2.exe`; kaynak `Classify.vb` `aebf90d2…69e2`, `Program.vb` `08262f07…61a4` (2026-12-02 güncellemesi, §6) |
| `Ex3PlanN2.exe` (`--fRule posthoc` bayrağı eklenmiş; `run2_Fposthoc/`) | `a4ca235fe2b25860e47e09df569ec55ca302d8a9d5c39391abf8440362807bb4` | — | kaynak `Classify.vb` `967787c4…8020`, `Program.vb` `a7be061c…44c1`, `Features.vb` `5b99c891…e4ab` (değişmedi), `Ex3PlanN2.Tests/Program.vb` `47bf712f…c171`; 92/92 PASS |
| `N2_CANDIDATES.csv` run1 = run2 (varsayılan kural) | `4dbe456eb3852087b194ef88cfe6603c54fa260f4a541c1a694b018341602c6a` | — | yalnız B, D; `ELENENLER_FULL.csv` `525bcdf2…b1d187` |
| `N2_CANDIDATES.csv` run2_Fposthoc (POST-HOC F) | `cb1f5939915a7c5a511466925679308c729d2df428560adca715ad2cf63ba2ed` | — | B, D, F; `ELENENLER_FULL.csv` `f8ff623734002669f828bff59a0b3f890f5ea65314586eb48df9a0eaf9909d8a` |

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
| Koşucu SHA-256 | `Ex3RunnerT3AX.exe` `8bcc277ff906fab3dc1666d74f9f407553f648af8898e9238a6f76fa1b8362e1` (IA-3 onaylı, uygulandı; `v3c_ax/REGRESS_AX.md`) |
| `Ex3PlanN2` SHA-256 | yazıldı: bkz. §1 ve §6 (iki derleme: varsayılan `70abe00b…6898`; `--fRule posthoc` `a4ca235f…7bb4`); Gemini commit sonrası commit hash'i eklenecek |
| Gemini commit hash'i | (beklemede) |
| IA açık onayı (tarih) | (beklemede) |

## 5. Dondurma sonrası dörtlü SHA günlüğü (GATES_V5_DRAFT §6)
Her ETABS koşu günlüğünün başı: (1) DLL + EXE + tasarım x SHA; (2) `GATES_V5.md` SHA + bayt; (3) `v5_gate_table.py` SHA; (4) `ETABS.exe` + `ETABSv1.dll` SHA + sürüm; PatLLF argümanı.

## 6. Yapılamaz iddialar
GATES_V5_DRAFT §7 listesi aynen; ek: "T-1…T-5 çözüldü" (IA onaylamadan), "betik N2 verisiyle sınandı" (yalnız --dry kuru koşu yapıldı, V3A_REPORT §5).

## 6. Güncelleme 2026-12-02 (N2 kodu, post-hoc F, SHA kaydı; DONDURULMADI)

**Kaynaklar:** IA gerçek kullanıcı kararları (2026-12-02): A1/A2 "ARANDI, BULUNAMADI" kalır; N2-F "etriye aralığı belirleyici" = `strength` veya `smax(Av/s by strength)` (**POST-HOC**, havuz görüldükten sonra); atama kuralı sıralı kalır; IA-4 ve IA-7 onaylı (IA-7: dondurma Gemini commit sonrası SHA ile). T-5 ONAYLANMADI.

**Yeni SHA'lar:** §1 tablosu (Ex3PlanN2 iki derleme, N2_CANDIDATES run1/run2 ve run2_Fposthoc). Dondurma commit (ikili kümesi + WP-8 betiği): `bcff70a4004540f146dc5392a8da6f6f279772b0`; `Ex3RunnerT3AX` `8bcc277f…62e1`. **Uyarı:** `--fRule posthoc` bayrağını içeren `Ex3PlanN2` kaynak/derleme `bcff70a`'dan SONRA yazıldı; bayraklı sürüm Gemini commit'ine girene kadar zaman damgası yoktur. `Ex3PlanN2` ve aday listeleri `GATES_V5.md` dondurmasının dosya kümesi DEĞİLDİR (N2 araç/aday kaydı ayrı tutulur); IA/Critic farklı isterse bu satır güncellenir.

**T-5, üç bulgu için seçenekler (karar IA'da; betik ve `GATES_V5.md` DEĞİŞTİRİLMEDİ; `v5_gate_table.py` SHA `e7ff2e71…c378` aynı):**

| Bulgu | Seçenek | Etki | Claude önerisi |
|---|---|---|---|
| **a) Giriş düzeni** (betik `<ROOT>/v2d/etabs/<tasarım>_<P00|P75>/dc_{beams,columns}_<tag>_<G|W>.csv` okur) | 1: N2 ETABS çıktıları bu düzende yerleştirilir (betik/SHA değişmez) | en az risk; klasör adı `v2d` N2 için yanıltıcı, README ile açıklanır | **1** |
|  | 2: betiğe `--root/--layout` bayrağı (yeni sürüm, yeni SHA, yeniden sentetik + gerçek deneme) | düzen temiz; dondurma kümesi ve P00 öncesi tarih değişir | — |
|  | 3: `n2/` düzeni için ayrı ince dönüştürücü betik (kapı betiği aynı kalır) | kapı betiği SHA korunur; ek kod dondurulmalı | alternatif |
| **b) `v2e/colnoex/colnoex_<tasarım>.csv` eksik** (A/P00 kolon CD3 karar hücresi dosya yoksa sessizce üretilmiyor) | 1: N2 tasarımları (B, D, F) için muafiyetsiz FEM D/C dosyaları ETABS'ten ÖNCE üretilir (kampanya konfigürasyonu `--noex 1` zaten muafiyetsiz; mevcut `colnoex` üretim aracıyla) ve dondurma kaydına SHA'sıyla yazılır | hücre üretilir, kapı gevşemez; ek bir ön adım | **1** |
|  | 2: dosya yoksa hücre "ÜRETİLMEDİ" olarak raporlanır ve bu GATES_V5'e yazılır (CD3 A/P00 N2'de karar hücresi yok) | kapsam boşluğu; kapı tanımı fiilen daralır, Critic gerekçe ister | — |
|  | 3: betiğe eksik-giriş uyarısı (stderr) ekle | sessiz atlama kalkar; yeni SHA | alternatif (1'e ek) |
| **c) V5-KESME B/P00 (kimlik) hücresi N2'de üretilmiyor** (gerçek modda yalnız `v2f/vu/VU_TWO_COLUMNS.md` (n1 E21) kaynağından; N2 için yalnız A sütunu BİLGİ) | 1: kapsam boşluğu beyanı: KESME-B kimlik hücresi yalnız n1 E21 (V2f) için karar hücresi, N2'de BİLGİ; `GATES_V5.md`'ye yazılır | kapı gevşemez; N2'de kesme kimliği ölçülmez (N2-F'nin amacı Av,min üstü kesme olduğundan zayıf) | — |
|  | 2: betiğe N2 için VU girdi okuyucusu (ETABS Vu uç istasyonu) ekle; dondurmadan ÖNCE; yeni SHA; sentetik + gerçek deneme | N2-F için KESME-B kimliği ölçülür; en kapsamlı | **2** (N2-F seçildiği için) |
|  | 3: dondurmadan sonra, ETABS koşusu sonrası "post-hoc, etiketli" hücre üret | zaman damgası dışı; sonradan eklenen kural; denetim zayıf | önerilmez |

**Not:** a ve b için öneri (1) betiği değiştirmez; c için öneri (2) betiği değiştirir ⇒ IA-7 dondurma anından önce karar gerekir. IA-7 onayı T-5'i kapsamaz. "T-1…T-5 çözüldü" denmez.

## 7. Güncelleme 2026-12-02 (T-5 b + c: IA onaylı, UYGULANDI; DONDURULMADI)

**Kaynak:** IA gerçek kullanıcı kararı (2026-12-02): T-5 seçenek **b VE c ONAYLI** (a karar bekliyor; öneri 1). Rapor: `04_Results/ex3/n2_plan/T5_REPORT.md`. `GATES_V5.md` OLUŞTURULMADI; ETABS/git/kampanya yok. "T-1…T-5 çözüldü" denmez.

| Öğe | Durum | SHA-256 |
|---|---|---|
| (b) `colnoex_N2-B.csv` (x `3,0,2,2,2,2,4,0,1,3,0,0`) | UYGULANDI, FEM-only; araç `Ex3ColNoExT3 --campaign` (T3 DLL `0828f28f…3477`, K2 AÇIK K4 KAPALI); mevcut ikililere dokunulmadı | `026d3d09…fe74` |
| (b) `colnoex_N2-D.csv` (x `4,0,3,0,2,1,1,1,2,1,1,2`) | aynı | `4970c0a9…2600` |
| (b) `colnoex_N2-F.csv` (x `5,0,3,0,3,3,1,0,1,0,0,1`, POST-HOC) | aynı | `3620eeb0…867c` |
| (c) `beamvu_N2-{B,D,F}.csv` (okuyucu girdisi, FEM uç Vu) | UYGULANDI | `1c026eb8…85ba`, `9d4457c1…6c37`, `f8e5d67f…2bda6` (tam SHA: `colnoex_n2/SHA256SUMS.txt`) |
| (c) `tools/v5_gate_table_v2.py` **v2.1** (T5-c + T5-b3 stderr uyarısı; IA karar 4) | UYGULANDI (eski betiğe göre yalnız ekleme: 0 silindi, 52 eklendi; `n2_plan/v5_gate_table_v1_v2.diff`); mevcut girdilerde (`--dry` ve gerçek mod) çıktı CSV eski betik ve önceki v2 ile bayt aynı, stderr boş (`T5_REGRESS/new3*`); sentetik dry-run tam+kısmi çıktı önceki v2 ile aynı, eksik girdi stderr'de görünür (`T5_SENTETIK/out_root_v2*_b3*`) | `2c8181a45caba8d740a069474c0a41510e09b87bfa16a64388c7b3fcc3447362` (27 206 bayt) |
| Önceki v2 (ilk T5-c sürümü; Gemini commit 83fe9d5'te) | **SUPERSEDED** (baytlar `n2_plan/prev_script/v5_gate_table_v2_SUPERSEDED_5cddd468.py`) | `5cddd468b28750289d40a674c5e7589d762eba11b9033c77a8b2f8ce98c41d63` (26 016 bayt) |
| Eski `tools/v5_gate_table.py` | DEĞİŞMEDİ | `e7ff2e71…c378` |

**Dondurma kaydında `v5_gate_table.py` adayı = `v5_gate_table_v2.py` v2.1 (`2c8181a4…7362`)**; önceki v2 (`5cddd468…1d63`) SUPERSEDED; eski `v5_gate_table.py` (`e7ff2e71…c378`) geri dönüş.

**IA kararları 1-4 (gerçek kullanıcı onayı, 2026-12-02), ONAYLANDI:** (1) FEM uç Vu + ETABS `etabs_av_s` yolu yeterli (ETABS uç V2 ek turu yok); (2) N2 ETABS çıktıları `04_Results/ex3/v2d/etabs/N2-X_P00/` (ve `_P75`) altında; (3) **ETABS kurucusu `EtabsEx3Dh` T1 DLL'li (`8ddbb862…`); yalnız not, T3 DLL'li kurucu YAPILMAZ.** Not: dondurma kaydındaki "ETABS yazan araç" T1 DLL, program/kampanya T3 DLL'dir; N2-B, N2-D, N2-F üç tasarımda donatı bayraktan (NoNonSwayExemption) bağımsız aynıdır (`prog_dcr_noexempt` bayrak KAPALI ↔ AÇIK: 0/414 satır fark), dolayısıyla T1'li kurucunun ürettiği model T3'lü olanla aynıdır; bu, `GATES_V5` ETABS-oturum sütununa not olarak yazılır; (4) eksik-girdi stderr uyarısı EKLENDİ (v2.1). **Kalan:** gerçek ETABS verisiyle sınanmadı; Gemini commit (v2.1 + yeni kayıtlar) ve IA'nın `GATES_V5.md` yazım kaydı; **`GATES_V5.md` OLUŞTURULMADI, DONDURULMADI.**

## 7. Gemini commit hash'i işlendi (2026-12-02; DONDURULMADI, `GATES_V5.md` OLUŞTURULMADI)

Hash kullanıcı mesajında yazılı gelmedi; `git log` (salt-okunur) ile okundu, çalışma ağacı temiz (`git status` boş).

| Öğe | Değer |
|---|---|
| v2.1 + T-5 kayıtları commit'i | `f1d0a0f11039fb92ef53e57990024f532f481521` (2026-12-02 18:48:32 +03:00) |
| HANDOFF (54) commit'i | `2c73a5bff9a5390689d832041d24479655d4a5b5` (18:49:00 +03:00) |
| Önceki commit'ler | WP-8 dondurma `bcff70a4004540f146dc5392a8da6f6f279772b0`; N2 kodu/T5 `83fe9d54c0885d22291a641c6b068a77ad083aa5` |
| `v5_gate_table_v2.py` SHA-256 (commit sonrası ölçüldü) | `2c8181a45caba8d740a069474c0a41510e09b87bfa16a64388c7b3fcc3447362` (önceki kayıtla aynı) |
| `v5_gate_table.py` SHA-256 | `e7ff2e712138080503bf2636f0bc56e80742479dd4df07b1cc7acf19dae7c378` (değişmedi) |

K1–K7 IA kararları (K1 ph/8 AÇIK; K2 NoNonSwayExemption AÇIK; K3 ShearAtFace kodlanmaz; K4 IncludeDD KAPALI; K5 MAX_RULE aynen; K6 2^8 desen eklenmez; K7 DLL `0828f28f…3477`) §4 tablosuna `GATES_V5.md` yazılırken işlenecek. Kalan: IA'nın `GATES_V5.md` yazım kaydı onayı ve IA açık onayı (AGENTS kural 10).

## 8. `GATES_V5.md` yazıldı (2026-12-02, IA kayıt onayı sonrası)
`04_Results/ex3/v2e/GATES_V5.md` oluşturuldu (SHA-256 ve bayt: bu bölümün altındaki satır). Dondurma = Gemini commit hash'i; ETABS P00 öncesi commit zorunlu. Dosya P00 sonrası düzenlenmez.
GATES_V5.md SHA-256 c7ee72df603861fcb3903b5505acbbe30e348c578ed86a858914b571c33cd258, 8294 bayt

## 9. DONDURMA KAYDI (2026-12-02)
`GATES_V5.md` commit hash'i: `834989e7ad310001f87422bd69682481d3e3897e` (2026-12-02 19:46:55 +03:00); HANDOFF (56) commit'i `5799d372a72522acae0712f0b7407f1341d80485`. Depodaki bayt (`git show`) ile çalışma kopyası SHA-256 eşit: `c7ee72df603861fcb3903b5505acbbe30e348c578ed86a858914b571c33cd258`. Çalışma ağacı temiz. Dondurma zaman damgası = bu commit hash'i; ETABS P00 öncesi koşul sağlandı. `GATES_V5.md` bundan sonra düzenlenmez.
