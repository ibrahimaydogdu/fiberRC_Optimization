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

**Ö2 min Av/s SI ↔ ETABS US-eşdeğeri kontrolü (2026-11-22; ek materyal adayı, ana metne giriş yok; IA onayı bekler):** `04_Results/ex2/minAvs_check.md` (PROGRAM/ELLE; ETABS çalıştırılmadı): fc = 30 sabit → Av,min 0,35·b/fyt terimi, ETABS eşdeğeriyle aynı; +%1,98 duyarlılığında min Av/s s'yi belirleyen grup 0/810; en iyiler P ve F0 etkilenmez.

**Ö1 PCR-28a / PCR-29a ayrı kopya ve 863 tasarım yeniden değerlendirmesi (2026-11-22; ek materyal adayı, ana metne giriş yok; IA onayı alındı, Critic bekler):** `04_Results/ex1_v3/pcr28/` (`PCR28_29a_report.md` + İngilizce sınırlama metni, `r_*.csv` 5 varyant, `analysis_output.txt`, `SHA256SUMS_pcr28.txt`); kod `03_Code_Execution/program_work/Ex1ShearFix/`. Sonuç: T>0 yok, maliyet değişmedi, JT maks. 0,9643; kısmi yeniden koşu önerilmez; ETABS yeniden tablosu yapılmadı. **Hakem düzeltmeleri ve çevrimdışı sınır testleri (2026-11-22):** `04_Results/ex1_v3/pcr28/bounds/BOUNDS_report.md` (+ `bounds_groups.csv`, `bounds_per_design.csv`, `jt_upper_bound_per_design.csv`, `SHA256SUMS_bounds.txt`; kod `program_work/Ex1ShearBounds/`): 863 tasarımda birleşik sınır sargı etriyesi u maks. 0,962, JT 0,988, T > 0 yok, marj ince; yalnız kayıtlı noktalar; PCR28_29a_report.md §5 yasak iddia listesiyle revize.

**PCR-28/29a ETABS O1-P yeniden tablosu (2026-11-22):** `04_Results/ex1_v3/pcr28/etabs_O1P/gate_table.md` (eski ↔ yeni yan yana, donmuş eşikler; kapı durumları değişmedi; 28a grup Av/s oranları 0,973/0,982/0,889/0,890), `rebar_material_note.md` + `rebar_material_readback.txt` (OAPI: kiriş R420 Fy 420 MPa; 413,685 yalnız varsayılan A615Gr60), `SHA256SUMS.txt`; araçlar `program_work/EtabsEx1_V3fix/`, `EtabsRebarMat/`. Yalnız O1-P, mod A; 'JT/B3 doğrulandı' yazılmaz.

**V3-REP (2026-11-22; ek materyal adayı, ana metne giriş yok; yalnız koşulan 5 koşu için kapanır):** düzeltilmiş program (FemRcModelFix 687cb60d…) ↔ ETABS 22 kapı tabloları: O1-P2, O1-ACT1, O1-Z1, O1-L0 (A modu) ve O1-P (C modu). Birleşik özet `04_Results/ex1_v3/pcr28/V3_REP_summary.md`; dizinler `pcr28/etabs_O1P2|O1ACT1|O1Z1|O1L0/` ve `etabs_O1P/C/` (gate_table.md, SHA256SUMS). Sonuç: hiçbir kapı durumu eski tabloya göre değişmedi; B3 KALDI, SCWB KALDI, JT GEÇTİ kalıbı 5 koşuda sürdü (O1-P C'de B3 ölçülmedi); V3-B2(i) O1-P'de GEÇTİ ama P2/ACT1/Z1/L0'da KALDI (tasarım-bağımlı). Tüm tasarımlarda lif dozu 0 (ETABS-LİF-KATKISIZ); O1-ACT1'in eski ETABS tablosu yok. 'Doğrulandı'/'tüm optimumlar' iddiası yok.

## F. Hakem ve denetim kayıtları
`06_Review_Audit/REVIEW_LOG/` (Review_Round_Ex2_spec/oneriler/acik/sonuc/k2 × ic/dis; Faz 3 turları). Kod şartname kanıtları: `01_Literature/CODE_PROVISIONS_EVIDENCE.md` (A1–A61).

## G. Ana metin için ayrılacak yöntem notları
PCR-12 (BTO/ATO tek-boyut) ek materyalde post-hoc etiketli; ana seri tüm-boyut. Ö1 koşu ve ikili sürümleri: `00_System/PROGRAM_REFERENCE.md`.

## H. Ö1 açık-4 çevrimdışı ölçümleri (2026-11-25; TASLAK, Critic/IA bekler)
PCR-28e E412 çevrimdışı ölçümü: `04_Results/ex1_v3/open4/pcr28e/REPORT.md`. S2 PDF okuma: `01_Literature/S2_SEARCH_REPORT.md` Tur 2, `S2_PDF_EXTRACT.md`. Sınırlama taslağı: `05_Drafts/EX1_LIMITATIONS_DRAFT.md`.

## I. S2 Conforti vd. (2013) sınırlı tutarlılık kontrolü (2026-11-26; ek materyal adayı, ana metne giriş yok; Critic + IA bekler)
`04_Results/s2_conforti/` (`S2_CONFORTI_PREREG.md` hesaptan önce mühürlü, `REPORT.md`, `s2_results.md` tam kiriş tabloları, `s2_model_raw.csv`, `s2_inputs.csv`, `S2Conforti_Program.vb`, `s2_analyze.py`, `SHA256SUMS.txt`; sürücü `03_Code_Execution/program_work/S2Conforti/`, dondurulmuş `RcCore.dll` 14f84b75…). Programın gerçek `SfrcBeam.Flexure` rutini, 12 eğilme kirişi (4 MSR + 8 FRC), ortalama girdiler, γ = φ = 1; ana = üretim (Linear, lcs = 0,7h); varyantlar lcs100/lcs200/rijit-plastik hepsi raporlandı. Sonuç: G0–G2 (ve ek koşul G2c) dört varyantta da GEÇTİ; işaret muhafazakâr (ort R MSR 1,049; FRC 1,020–1,041). Lifsiz yanlılık lif artışıyla aynı büyüklükte (ayrım zayıf). "S2 kapandı / model doğrulandı" denmez; Ö1 aralığı (h 500–800, C40, kesme, sismik) için doğrudan deney yok. Pająk için hesap yok; yazar talebi taslağı (`01_Literature/S2_AUTHOR_REQUEST_DRAFT.md`, gönderilmedi; b×h belirsizliği `S2_SEARCH_REPORT.md` Tur 3).

## Makale 1 ek materyali: S7 donati turetme sozde-kodu (2026-12-01, Claude Code)
`05_Drafts/Paper1/05_Supplementary_EN.md` ve `_TR.md` Bolum S7: Ornek 3 icin Algoritma S7-1 (kodu birebir izler: Ex1Evaluator, BeamDesign, ColumnDesign, AciBeam, Cost, Penalty) ve Ornek 1-2 farklari (Ex2Model, Ex3Model). Lif tipi etiketi genel; fR degeri/marka yok.

## J. Ö3 (makalede Örnek 2) kampanya, As/MinAs ve fiyat/fR duyarlılığı (2026-12-05; ek materyal adayı, ana metne giriş yok; Critic + IA bekler)
`04_Results/ex3/campaign/analysis/`: `campaign_stats.md` (240/240 kampanya), `ASDUMP_REPORT.md` + `asdump_*.csv` (kiriş As/MinAs dökümü), `price_fr_fixedsection.md` (sabit kesit, kg × fiyat doğrusal), `sens_stats.md` (arama temelli: ATO lifli, fR ×1,0/×2,0 × lif fiyatı 40/20/10/0 TL/kg, 10 koşu/hücre, 80 CSV; betik `03_Code_Execution/tools/ex3_sens_stats.py`). V3 hold-out ETABS kapı tablosu: `04_Results/ex3/v3_plan/gate/` (BULGU DEĞİL; seçim kaydı ve sapma notu HANDOFF 204–206). Okuma sınırı: yalnız bu fiyat/fR noktaları; "lif pahalı/ekonomik" ve "lifli ≥ lifsiz" hükmü çıkarılmaz.
- J (devam, 2026-12-06): `04_Results/ex3/campaign/analysis/sens2_stats.md` (SHA-256 b8bb1698…cce85): fR ×2 için 90 ve 60 TL/kg, ATO lifli, 10 koşu/hücre (post-hoc eklenti; ön kayıtlı değil), `sens2/out` 20/20 CSV, ERROR 0. Betimsel; lif>0 koşu 0/10 (her iki ayarda); ana metne giriş yok; Critic + IA bekler.
- J (devam, 2026-12-06): `04_Results/ex3/campaign/analysis/fp_recost_fr2.md` (SHA-256 03a79471f8608fb2a24fefffbff50d035104b00927c8c2c463fc0e78ef27100f; betik `ex3_fp_recost.py` d325fc000ba9d9d729ce1f53943078265b3d6bc7ad195348e025001ecb123494): fR ×2, fp40/20/10 arama sonucu 30 tasarımın donmuş ikiliyle `--evalonly` yeniden maliyeti (YENİ ARAMA YOK; Critic Review_sens2_critic Konu 2). Tasarım başına lifsiz referansla bağlanma fiyatı p* (yalnız o sabit tasarım için; eşik fiyat değil). Betimsel; ana metne giriş yok; Critic + IA bekler.
