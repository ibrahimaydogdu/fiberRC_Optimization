# PCR-28 (28a) ve PCR-29a: ayrı kopyada uygulama, regresyon ve 863 tasarımın çevrimdışı yeniden değerlendirmesi

Tarih 2026-11-22 · Claude Code (fork) · Etiket: PROGRAM (analiz kopyası); ETABS kullanılmadı; optimizasyon yeniden koşulmadı; ana metne giriş yok (IA onayı ve Critic gerekir).

## 0. Onaylar (yorum notu)
- **PCR-28:** IA, 2026-11-22 mesajıyla ("PCR r 28'deki önerilerini uyuyorum") önerileri onayladı. **Bu cümle onay olarak YORUMLANDI** (yazım hatalı; "uyuyorum" = "uygun buluyorum/onaylıyorum" okuması). Kapsam yalnız PCR-28'in önerdiği/planladığı işlerdir: 28a uygulanır; 28b (ETABS gravite kesmesi tanımı kaynağı AÇIK: yalnız kaynak atfıyla değişir), 28c (fyt eşdeğeri) ve 28d (Mpr için sağlanan As) için PCR-28'in kendi önerisi "program değişikliği yok, makalede beyan" olduğundan **kodlanmadı**.
- **PCR-29:** IA ek onayı (2026-11-22, "pcr 29'da etabs okumasına geçmiş olacak, kalan önerileri onaylıyorum"): 29a (yön-bazlı kuşatma sınıfı, ETABS okuması) uygulanır; 29b ve 29c için PCR-29 önerisi "kodlama yok, makale beyanı" idi ve onaylandı. PCR-29'un başka maddesi yoktur.

## 1. Uygulama (ayrı kopya; donmuş ikililer ve kaynaklar değişmedi)
Kopya: `03_Code_Execution/program_work/Ex1ShearFix/` (PCR-28 planındaki ad; 28a önceki turda kuruldu, 29a aynı kopyaya ayrı bayrakla eklendi). `phase3_bin` (FemRcModel c1a95951…f5a9, FemCore 8da9dfd2…, RcCore 14f84b75…), `phase2_bin` (a2b418c2…) ve `program_work/{FemRcModel,FemCore,RcCore}` kaynakları değişmedi (kaynak karşılaştırması: kopyada yalnız `BeamDesign.vb`, `Checks.vb`, `Ex1Evaluator.vb` farklı; diğer 9 dosya `cmp` ile aynı).

| Madde | Bayrak (kopyada) | Varsayılan | Değişiklik | Diff |
|---|---|---|---|---|
| 28a | `BeamShear.LegacyGroupZeroVc` | False (kiriş bazlı) | ZeroVc her kiriş için `Vseis_i ≥ 0,5 Ve_i`; grup Av/s ve ezilme g = kiriş en büyüğü | `SHAFIX_DIFF.txt` |
| 29a | `JointShear.LegacyConfinementClass` | False (ETABS okuması) | Kuşatma sınıfı kayma yönündeki kirişlerden: 4 yüz 1,7; 3 yüz veya kayma yönünde 2 yüz 1,2; aksi 1,0 | `SHAFIX_DIFF_PCR29a_Checks.txt` (10 satır) |
| tanı | `Ex1Result.JtMaxRatio` | yalnız çıktıya yazılır | Birleşim kesmesi en büyük oranı; maliyeti/T'yi etkilemez | `SHAFIX_DIFF_PCR29a_Ex1Evaluator.txt` (4 satır) |

**Bayrak terminolojisi (netleştirme, hakem düzeltmesi):** "bayrak kapalı = donmuş" ifadesi YANLIŞ okunabilir. Kopyada `LegacyGroupZeroVc` ve `LegacyConfinementClass` bayraklarının **varsayılanı False = DÜZELTİLMİŞ davranış**; donmuş (kayıtlı kampanya) davranışı yalnız bayraklar **True (legacy)** iken ve yalnız donmuş DLL ile birebir karşılaştırılmış alanlarda (maliyet, T, ihlal listesi, grup Av/s dizgisi) elde edilir. Doğru ifade: "legacy bayrak True = donmuş kural (regresyon modu); varsayılan False = düzeltilmiş kural". Kopya kampanya ikilisi değil, analiz kopyasıdır.

Kodlanmayan: 28b, 28c, 28d, 29b, 29c (yukarıda). 28 (e) ETABS yeniden tablosu bu görevde yapılmadı (aşağıda §6).

**Sürüm kaydı (`snapshots/PCR28_29a_SHA256.txt`):**
- `FemRcModelFix/Checks.vb` 98806a7e…91d6; `Ex1Evaluator.vb` 9cbe74c5…8b2d; `BeamDesign.vb` d05753a8…df45; `Ex1ShearFixRun/Program.vb` 8769986a…7abb
- Yeni DLL `bin/Run/FemRcModelFix.dll` **687cb60d6fa1fd516edb0b1179fd779d9deae44137a2bd53c5ac9bc57da6ac7b** (yalnız 28a içeren önceki derleme 1b7ac09f…, `bin/FemRcModelFix/` altında)
- `bin/Run/Ex1ShearFixRun.exe` 2949ddda…777abb (SHA dosyasında tam); donmuş referans `bin/RunFrozen/FemRcModel.dll` = c1a95951…f5a9
- FemCore 8da9dfd2…, RcCore 14f84b75… (kopyada da aynı ikili).

## 2. Regresyon
(a) Donmuş DLL (`Ex1ShearFixRunFrozen`) ↔ kopya iki bayrak da legacy: 863/863 tasarımda maliyet, T, ihlal listesi **birebir aynı** (`r_frozen.csv` ↔ `r_fix_legacy_legacy.csv`; bayrakların etkisiz olduğu yollar bit-bit). Tek sütun farkı yeni `jt_max_ratio` ve NZero tanılarıdır.
(b) 28a yeniden derlemesi ↔ önceki `shearfix/reeval_863.csv`: maliyet, T, ihlal, grup Av/s dizgisi 863/863 aynı.
(c) İkinci uygulama ile çapraz teyit (aynı yazar, aynı okuma, aynı DLL; "bağımsız doğrulama" DEĞİL; yalnız aktarım doğruluğu): kopyadaki JT oranı (legacy) ↔ `jt_offline` ELLE yeniden kodlaması P: maks. bağıl fark 2,2e-16; kopyada 29a açık ↔ `jt_offline` varyantı A: 2,2e-16 (863/863 anahtar eşleşti). Yani 29a kodu, ikinci uygulamayla aynı sayıları verir (formülün veya ETABS uyumunun doğruluğunu göstermez).
Not: ≥ 3 tohumlu optimizasyon regresyonu bu görevde yapılmadı (arama koşulmadı; değerlendirici düzeyinde 863 vektör kullanıldı, bu üç tohumlu koşu regresyonundan daha güçlü bir değerlendirici regresyonudur, ama arama yolu (Optimizers) regresyonu değildir; Optimizers.vb kopyada değişmedi, `cmp` aynı).

## 3. 863 T = 0 tasarımın yeniden değerlendirmesi (`r_*.csv`, `analysis_output.txt`)

| Varyant | T > 0 | Maliyet değişen | JT oranı maks. (tasarım başına maks.'ın maks.) | JT > 1 | JT medyan |
|---|---|---|---|---|---|
| donmuş eşdeğer (legacy/legacy) | 0/863 | 0/863 | 0,9643 | 0 | 0,7272 |
| yalnız 28a | 0/863 | 0/863 | 0,9643 | 0 | 0,7272 |
| yalnız 29a | 0/863 | 0/863 | 0,9643 | 0 | 0,7296 |
| 28a + 29a | 0/863 | 0/863 | 0,9643 | 0 | 0,7296 |

- Maliyet 5 varyantta 863/863 aynı. Minimum JT marjı 0,0357.
- 29a ile JT oranı 37 tasarımda artıyor (en çok ×1,200; 35 tasarımda > %1), azalan yok; hiçbiri 1,0'a yaklaşmıyor (en büyük 0,9643, 29a'dan önce de aynıydı). Lifsiz (408) maks. 0,9498, lifli (455) maks. 0,9643; ikisinde T > 0 yok.
- **Kampanya en iyileri:** lifsiz BTO tüm-boyut A run29 1 386 277,29 TL, lifli ATO tüm-boyut A run17 1 444 923,78 TL, lifli 0 TL/kg BTO run10 1 392 753,22 TL: T = 0, maliyet aynı, JT oranı 0,736 / 0,668 / 0,725 (29a ile değişmedi). En ucuz uygun tasarım: lifsiz 1 386 277,29; lifli (90 TL/kg) 1 393 165,18 (`phase3/20k` ATO run05); lifli 0 TL/kg 1 392 753,22 TL: sıralama değişmedi.
- 28a ayrıntıları (Av/s artışı 2 825/3 452 grupta, ×3,18'e kadar; etriye aralığı detay sınırıyla belirlendiği için 0/3 452 grupta aralık değişimi): `04_Results/ex1_v3/shearfix/reeval_summary.md`.
- Ö2: PCR-28 Ö2 için uygulanmaz (Ö2 `GravityDesign.vb` sismik Vc = 0 ve grup-zarf ZeroVc içermiyor); `04_Results/ex2/shear_group_envelope_check.md`.

## 4. Kısmi yeniden koşu koşulu (PCR-28 (c) karar kuralı)
Koşul (iii) "en iyiler uygunsuz çıkıyor veya sıra anlamlı değişiyor" **sağlanmıyor**: T > 0 yok (0/863), maliyet değişimi yok, kayıtlı en iyiler ve sıralama korunuyor. **"Kısmi yeniden koşu gerekmez" ifadesi YALNIZ "kayıtlı 863 nihai tasarım için" geçerlidir** (iç Critic ve dış hakem: koşullu onay). Optimumun, kampanyanın, arama yolunun, ceza yüzeyinin, 86 uygunsuz biten koşunun veya Faz 1'in etkilenmediği anlamına gelmez; kısıtın kayıtlı çözümlerde bağlayıcı olmaması bir gözlemdir, optimumun korunduğunun kanıtı değildir. Bu kanıt düzeyinde kısmi yeniden koşu (A, ABC; lifsiz + lifli; 30 koşu; 10 000 FE) **önerilmez ve ÇALIŞTIRILMADI**. Çevrimdışı sınır testleri (§8; `bounds/BOUNDS_report.md`) kayıtlı 863 tasarımda T > 0 üretmedi; marj ince (JT yaklaşık %1,2, sargı etriyesi yaklaşık %3,8). Kalan risk (AÇIK): düzeltilmiş kurallarla yeniden koşulmuş bir arama başka bir optimum bulabilir; "optimum değişmez" iddiası yazılamaz. **IA karar önerisi:** yeniden koşu yok; sınırlama beyanı yeterli. IA tersini isterse karar IA'dadır (hafta ölçeği, yeni ikili/SHA gerekir).

## 5. Makale için metin (İngilizce; ek materyal + yöntem sınırlaması; donmuş sürüm SHA'larıyla; hakem düzeltmeleri işlendi 2026-11-22)

**Limitations paragraph (Methods/Discussion):**
"The reported Example 1 optimisation campaigns were run with the frozen analysis library (FemRcModel SHA-256 c1a95951…f5a9 for Phase 3; a2b418c2…875b for Phase 2; FemCore 8da9dfd2…; RcCore 14f84b75…). Two modelling choices in that version differ from the ETABS design reading and were checked afterwards on a separate analysis copy of the code, without altering the campaigns. (i) ACI 318M-14 18.6.5.2 sets Vc = 0 in the beam hinge regions for each beam whose earthquake-induced shear is at least half of its own design shear; the frozen code decided this once per beam group from the beam with the largest design shear. Re-evaluating the 863 recorded feasible designs with the member-wise rule raised the required hinge-region shear reinforcement in 2825 of 3452 beam groups (up to 3.2 times) but changed neither the stirrup spacing (governed by the detailing limits), the cost, nor the feasibility of any design. The axial-force condition (Pu < Ag f'c/20) of that clause is not evaluated; the beam axial force is taken as zero, which is conservative. (ii) The joint-confinement class (ACI 318M-14 Table 18.8.4.1) was taken from either direction; the ETABS output reproduces the class from the beams in the shear direction only on the roof joints (228 joints, agreement within +-0.2 %), and the interior joints could not be separated. Re-evaluation with this reading changed the joint-shear ratio of 37 of 863 designs (by up to 20 %) but left the maximum program ratio at 0.964 and no design infeasible. Two components of the ETABS joint-shear calculation (a column-shear limit and the coefficient scale) and the ETABS stirrup-requirement scale (program/ETABS between 0.889 and 0.982 for the one design compared) were not coded; an offline bound with the coefficient scale and the stated reproduction error gives a maximum joint-shear ratio of about 0.99 (0.9676 x 1.0212), and a combined bound for the beam shear (Vc = 0 in the hinge zone of every beam, gravity combination 1.2D + 1.0L + 0.2S, requirement divided by 0.889) gives a maximum stirrup utilisation of about 0.96; the ETABS ratios may therefore be higher than the program ratios and the margins are small. These are static re-evaluations of the recorded final designs only; the ETABS check of the corrected evaluators was not performed, a search rerun with the revised rules might reach a different optimum, and no statement of optimality, or of an unchanged fibre/plain ranking beyond the recorded points, is made."

**Declarations (no code change, PCR-28c/28d/29b/29c; each labelled):**
1. (OPEN: ETABS material read pending.) The program uses fyt = 420 MPa; the ETABS beam shear output is reproduced with a 413.69 MPa equivalent (136/136 rows, ratio 0.9995-0.9999). This is a post-hoc one-parameter fit that does not separate fyt from fy; if the ETABS model carries a Grade 60 rebar definition, the longitudinal fy (Mpr, flexure) would be affected as well. The material definition of the ETABS model has not been read; "ETABS uses 60 ksi" must not be written.
2. The program computes the joint-shear force and the capacity-design moments from the reinforcement area provided in each beam group (Mpr = 1.25 fy As,provided). The offline comparison variant that reproduced the ETABS values used the reinforcement area that ETABS reports as required. The two area definitions were not reconciled, so the program/ETABS difference in these quantities cannot be attributed to either.
3. (Source AÇIK: ETABS design-manual/CFD citation to be added before use.) ETABS joint shear uses coefficients 12/15/20 sqrt(f'c) in US units (0.9966/1.2457/1.6609 in SI) against 1.0/1.2/1.7 in ACI 318M-14 Table 18.8.4.1 (program/ETABS +3.8 % and -2.3 %). The coefficient values come from the fit and the ETABS output; the ETABS documentation reference has not been cited.
4. ETABS appears to limit the column shear in the joint force balance by the column flexural capacity (INFERENCE from a fit, +-2.1 % over 684 non-roof joints; not documented; not coded).

**Forbidden claims (hakem listesi; makalede, özette, yanıt mektubunda yazılmaz):**
- "the optimum is unchanged / unaffected" or "the campaigns are unaffected" (general); "a partial rerun is unnecessary" (general; only "for the recorded 863 final designs").
- "joint shear verified" / "beam shear verified" / "the program agrees with ETABS" / "the program reproduces ETABS" (only: "on the roof joints this reading reproduces the ETABS output").
- "ETABS uses 60 ksi".
- "independent verification" for the offline joint tool (it is a second implementation of the same reading by the same author with the same library).
- "bit-for-bit campaign regression" or "the campaigns were reproduced with the copy" (only the evaluator on 863 vectors; the search was not rerun).
- "full compliance with ACI 318M-14 18.6.5.2" (axial condition not evaluated).
- "the fibre/plain comparison is unaffected" (only for the recorded points).
- "the margins are comfortable" (about 1 % for the joint shear and about 4 % for the stirrups in the bound tests).

Türkçe özet kayıt: yukarıdaki iki düzeltme çevrimdışıdır; ETABS yeniden doğrulaması (V3) bu görevde yapılmadı.

## 6. Açık işler
1. ETABS O1-P yeniden tablosu (PCR-28 (e), PCR-29 (c)): düzeltilmiş değerlendiriciyle B3/JT oranlarının ETABS ile yeniden karşılaştırılması ETABS gerektirir; yapılmadı (IA onayı ve ETABS oturumu).
2. PCR-28 Ö2 min Av/s birim biçimi: ayrı açık madde (`04_Results/ex2/minAvs_check.md`).
3. Kiriş eksenel koşulu (Pu < Ag f'c/20) kodlanmadı (programda kiriş Pu yok).
4. 3 kirişlik elle Ve/Av/s tablosu birim testi yazılmadı; yerine 863 vektörlük regresyon + bağımsız ELLE çapraz teyit (jt_offline) kullanıldı.
5. Hakem turu yapıldı (iç: KOŞULLU ONAY; dış: KÜÇÜK REVİZYON; `06_Review_Audit/REVIEW_LOG/Review_Round_PCR28_29a_*.md`); düzeltmeler §4, §5, §8. Kalan: ETABS donatı malzemesi fy/fyt okuması (ETABS oturumu, başka fork), ETABS O1-P yeniden tablosu.
6. Kopya DLL'i yalnız çevrimdışı analiz içindir; üretim/kampanya ikilisi değildir.

## 7. Dosyalar
`04_Results/ex1_v3/pcr28/`: `r_frozen.csv`, `r_fix_legacy_legacy.csv`, `r_28a.csv`, `r_29a.csv`, `r_28a_29a.csv`, `log_*.txt`, `run_pcr28.sh`, `analyze_pcr28.py`, `analysis_output.txt`, `SHA256SUMS_pcr28.txt`. Kod: `03_Code_Execution/program_work/Ex1ShearFix/` (`SHAFIX_DIFF*.txt`, `snapshots/PCR28_29a_SHA256.txt`).

## 8. Çevrimdışı sınır testleri (2026-11-22, hakem önceliği 2)
`bounds/BOUNDS_report.md` (araç `program_work/Ex1ShearBounds/`; csv + `bounds/SHA256SUMS_bounds.txt`). 863 tasarımda: sargı bölgesinde Vc = 0 her kirişte u maks. 0,839; gravite 1,2/1,0/0,2: 0,855; Av/s ÷ 0,889: 0,944; birleşik (Vc = 0 sargıda + gravite + ÷ 0,889): **0,962**; orta bölge birleşik 0,746; JT üst sınırı 0,9676 x 1,0212 = **0,988**. T > 0 üreten tasarım yok. Orta bölgede Vc = 0 (ACI kapsamı dışı uç) 863/863'te u > 1 verir; bu bir güvenlik sınırı olarak yorumlanmaz. Sınırlar kayıtlı noktalar içindir, ÷ 0,889 tek tasarımdan türetilmiştir, marj ince.
