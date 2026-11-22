# Ek materyal (Supplementary Material) dizini — test, doğrulama ve duyarlılık sonuçları

**Durum:** taslak dizin (2026-11-19, Claude Code). IA kararı (2026-11-19): "yaptığımız tüm test sonuçları ek materyalde sunulabilir". Buradaki hiçbir sonuç, Critic + IA onayı, V3 ETABS ve S2 kapıları geçilmeden ana metnin bulgular bölümüne girmez; ek materyalde yer alması da hakem/IA onayı ister. Yasak iddialar: "lif pahalı/ekonomik değil", "optimum", "MaxFE yeterli", algoritma üstünlüğü, "benchmark", "Duysak ile doğrulandı".

Tüm yollar proje köküne göredir. Her koşu dosyası program sürümünü (DLL SHA-256) başlığında taşır.

## A. Birim ve regresyon testleri
| Konu | Dosya | Sonuç |
|---|---|---|
| Ö2 model birim testleri (T1–T27) | `03_Code_Execution/ex2_work/Ex2Model.Tests/Program.vb` (çalıştır: `Ex2Model.Tests.exe`) | 129/129 geçti (2026-11-19) |
| PCR-23 bit-bit regresyon (lifsiz yol) | `03_Code_Execution/ex2_work/regression_pcr23/` (`regression_vs_campaign1.txt`) | 9/9 |
| Ö1 DLL regresyonu (Faz 2 `a2b418c2` ↔ Faz 3 `c1a95951`) | `04_Results/regression_dll/` | bkz. dosya |
| Ö1 bayat-lcs denetimi | `04_Results/ex2/o1_required_audit.md`, `.csv` | etki küçük; Ö1 dondurulmuş |

## B. ETABS doğrulaması (V1, V2-a)
| Konu | Dosya |
|---|---|
| Ö2 V1/V2-a raporu (CD1–CD3, B1, B2, ACI 6.2.6, BULGU-1/2) | `03_Code_Execution/EX2_VALIDATION_REPORT.md` |
| ETABS ham çıktıları ve modeller | `04_Results/ex2/v1_v2a_etabs/`, `04_Results/ex2/v2a_etabs_rerun/` (ASCII yoldan yeniden koşu) |
| Pilot koşular | `04_Results/ex2/v2a_pilot/`, `v2a_pilot2/` |
| Ö1 doğrulama raporu | `04_Results/VALIDATION_REPORT.md` |

V3 (Ö2 en iyi tasarımların ETABS yeniden analizi): plan `03_Code_Execution/EX2_V3_PLAN.md` (+ hakem düzeltmeleri §10; raporlar `06_Review_Audit/REVIEW_LOG/Review_Round_Ex2_v3_plan_ic.md`, `_dis.md`); **dayanım bacağı koşuldu 2026-11-20** (6 tasarım, iki geçiş: tek desen / 24 desenli): `04_Results/ex2/v3_etabs/` (+ SHA256SUMS_v3_etabs.txt), rapor `EX2_VALIDATION_REPORT.md` §8; araç `03_Code_Execution/ex2_work/EtabsEx2_V3/`. **3. geçiş + bağımsız lifli Excel 2026-11-20:** `04_Results/ex2/v3_etabs/raw_patterns_p3/` (ETABS ↔ FEM 24 desen kuvvetleri, fark 0,0000), `V3_fibre_independent.xlsx` (K1–K5 geçti; fR × 0,8 ve MC2010-yerel bayraklı), rapor `EX2_VALIDATION_REPORT.md` §9, araç `tools/ex2_v3_fibre_excel.py`, SHA `SHA256SUMS_v3_pass3_excel.txt`. R8 gravite ölçek testi: `04_Results/ex2/v3_etabs/r8_gscale/` (rapor §10; ETABS O/S eşiği programın kritik çarpanlarıyla aynı aralıkta). Sehim bacağı koşuldu: `04_Results/ex2/v3_etabs/deflection/` (rapor §11; ETABS-B program tanımında 0,6962/0,9847/0,9548 ile birebir; ETABS-A orta düğüm kesme dahil F0 1,0125).

## C. Ö2 optimizasyon kampanyaları (270 koşu / kampanya; 30 tohum; 10 000 FE)
| Kampanya | Kural seti | Yol | İstatistik |
|---|---|---|---|
| 1 | ön kayıtlı (PCR-14…22) | `04_Results/ex2/campaign/` | `04_Results/ex2_stats.md`, `ex2_analysis.md` |
| 2 | + PCR-23/24/25 (tutarlı lcs, kiriş eksenel çekme, desenli yük) | `04_Results/ex2/campaign2/` | `04_Results/ex2_stats_campaign2.md`, `ex2_analysis_campaign2.md` |
| 3 | + PCR-26 (g5: tüm-yüklü ℓ/480) | `04_Results/ex2/campaign3/` | `04_Results/ex2_stats_campaign3.md` — **sonuç:** en iyiler kampanya 2 ile aynı, desenli aşım sürdü |
| 4 | + PCR-26b (g5: desenli yük, Ie zarfı) | `04_Results/ex2/campaign4/` (bitti 2026-11-19 16:08; 270/270) | `04_Results/ex2_stats_campaign4.md` — en iyiler: lifsiz 236 456,22; lifli 90 TL/kg 236 456,22; lifli 0 TL/kg 234 190,76 TL (lifsize göre %0,958; ℓ/480 desenli altında) |

## D. Ö2 deterministik araçlar ve duyarlılık (`04_Results/ex2/analysis2/`, 61 dosya + SHA256SUMS)
Komşuluk taraması (tek ve iki koordinat; yalnız çapraz teyit), desenli sehim (`*_deflection_patterned.txt`; F0 ℓ/480 oranı 1,0379), marjinal maliyet tablosu (ana format / MC2010-yerel / Ö1 formülü / fR ×0,6–1,2), lif başa-baş (break-even) tablosu (`04_Results/fibre_breakeven/`, alt sınır ≈ 8,1–15,7 TL/kg), fiyat=0 kontrolü (`04_Results/ex2/price0_check/`), PCR-23/24/25 yeniden değerlendirme (`04_Results/ex2/reeval_pcr23_25/reeval_summary.md`). Araçlar: `03_Code_Execution/tools/ex2_*`, `fibre_breakeven.ps1`, `price0_summary.py`.

Kampanya 4 deterministik analizi (PCR-26b; `04_Results/ex2/analysis4/` + SHA256SUMS_analysis4.txt, özet `04_Results/ex2_analysis_campaign4.md`): evalonly, tek/iki koordinatlı tarama, desenli ℓ/480 (zarf ve durum-başına Ie; hepsi ≤ 1, F0 0,9847), marjinal maliyet, lif sıfırlama, fR/format/fiyat duyarlılığı, başabaş alt sınırı (fR ×1,0: 9,81 TL/kg), kampanya 2↔4 ve 3↔4 karşılaştırması. Araçlar: `tools/ex2_analysis4_run.sh`, `ex2_analysis4_extra.ps1`, `ex2_compare_campaigns_c4.py`.

Hakem turu k4 sonrası duyarlılıklar (2026-11-19; `04_Results/ex2/analysis4/sensitivity_defl/` + SHA256SUMS_hakem_k4.txt; özet `04_Results/ex2_analysis_campaign4.md` §12): F0/P/F0Z/F0_c2 için ℓ/480 oranı varsayım duyarlılığı (net açıklık, ψ = 0,25/0,5, ani D, Bischoff, durum-başına Ie, Ie = Ig sınırı), kod ↔ araç eşleşmesi (4/4, fark 0), R8 gravite yükü ×0,95/1,00/1,05 ve kritik çarpanlar (ACI 6.2.6: P ×1,0375, F0 ×1,0467), lcs 0,2 h alt sınırı (F0'da etkin değil), başabaş kaba ölçeği (m_min 40 kg → 56,64 TL/kg; kanıtlanmış üst sınır değil). Regresyon: `04_Results/ex2/regression_pcr26/` (K3/K4 ikilileri `--deflcheck 0` ile K2'yi 54/54 dosyada bit-bit üretir). Kanıt satırları: `01_Literature/CODE_PROVISIONS_EVIDENCE.md` §2c (A62 ACI R26.4.2.1(a)(11) PDF 460; A63 MC2010 Denk. 5.6-8). Araçlar: `03_Code_Execution/tools/ex2_analysis4_hakem_k4.ps1`, `regression_pcr26.sh`. Hakem raporları: `06_Review_Audit/REVIEW_LOG/Review_Round_Ex2_k4_ic.md`, `_dis.md`.

**Konumlandırma kararı (IA 2026-11-19, seçenek 1):** 0 TL/kg lifli sonucu (K4 234 190,76 TL) ve F0 tasarımı yalnız ek materyalde yer alır; yanında sehim-varsayımı tablosu (`sensitivity_defl/`, analiz §12) zorunlu. Ana metin: lifsiz P + 90 TL/kg lifli (lif BTO/ATO 0/60, YAKO 4/30) + başabaş alt sınırı.

## E. Ö1 (3B, 116 eleman) kampanyaları
`04_Results/campaign_stats.md` (Faz 0), `ablation_stats.md` (Faz 1, 720 koşu), `phase2_stats.md` (Faz 2, 540), `phase3_stats.md` (Faz 3/3b/3c; BTO/ATO tek-boyut ↔ tüm-boyut), `04_Results/phase3/fibre_price0/` (fiyat=0), `S2_SFRC_comparison_raw.txt` (SFRC deney kıyası; sonuçsuz).

**Ö1 V3 (ETABS yeniden analizi; ham, yorumsuz; 2026-11-22; ana metne giriş yok, IA onayı bekler):** plan ve ham özet `03_Code_Execution/EX1_V3_PLAN.md` §12–§12.4; araç `03_Code_Execution/program_work/EtabsEx1_V3/` (donmuş DLL'ler; SHA `snapshots/SNAPSHOT_SHA256*.txt`); pilot `04_Results/ex1_v3/pilot_X0/`; Kademe 1 `04_Results/ex1_v3/{O1-P,O1-F1,O1-P2,O1-Z1,O1-L0}/`, Kademe 2 `{O1-F2,O1-ABC,O1-BTO1D}/` (A/ ve C/ `console_all.txt`, `gate_table.md`, `SHA256SUMS.txt`); aktif-kısıt marj tablosu `04_Results/ex1_v3/active_constraints.md` (+ `margins/`, `all_T0_margins.csv`, araç `program_work/Ex1Margins/`); ETABS'siz takip `04_Results/ex1_v3/k1_followup.md`; hakem raporları `06_Review_Audit/REVIEW_LOG/Review_Round_Ex1_v3_k1_ic.md` (KOŞULLU ONAY), `…_k1_dis.md` (BÜYÜK REVİZYON, doğrulama sunumu için).

**Ö1 JT çevrimdışı yeniden değerlendirme (2026-11-22; ek materyal adayı, ana metne giriş yok; IA onayı bekler):** `04_Results/ex1_v3/jt_offline/` (`JT_offline_report.md`, `jt_offline_863.csv`, `analysis_output.txt`, SHA256SUMS.txt); 863 T = 0 tasarım için program ve ETABS-uyumlu (PCR-29 a+b+c) JT oranı: T > 0 olan 0, maks oran 0,9643 / 0,9676, JT bağlayıcı değil (PROGRAM/ELLE; ETABS ölçümü değil). Talep: `03_Code_Execution/PROGRAM_CHANGE_REQUESTS.md` PCR-29.

## F. Hakem ve denetim kayıtları
`06_Review_Audit/REVIEW_LOG/` (Review_Round_Ex2_spec/oneriler/acik/sonuc/k2 × ic/dis; Faz 3 turları). Kod şartname kanıtları: `01_Literature/CODE_PROVISIONS_EVIDENCE.md` (A1–A61).

## G. Ana metin için ayrılacak yöntem notları
PCR-12 (BTO/ATO tek-boyut) ek materyalde post-hoc etiketli; ana seri tüm-boyut. Ö1 koşu ve ikili sürümleri: `00_System/PROGRAM_REFERENCE.md`.
