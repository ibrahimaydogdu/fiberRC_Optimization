# N2_CODE_REPORT: Ex3PlanN2 kodlandı, FEM-only aday üretimi (2026-12-02)

**Etiket:** Claude Code alt ajanı. IA gerçek kullanıcı mesajı (2026-12-02): "N2 kodunu şimdi başlat", N2 kampanyadan ÖNCE, R-1 ve R-2 için Claude önerileriyle (geri alınabilir). **Bu belge bir N2 doğrulama sonucu DEĞİLDİR; ETABS kullanılmadı; git'e yazılmadı; kampanya/WP-8 koşulmadı; GATES_V5 DONDURULMADI.** Hiçbir sayı makale bulgusu değildir. N2 adayı seçiminde n1–n9 ve V2d/V2e/V2f ETABS çıktıları kullanılmadı (yalnız n1–n9 x vektörleri Hamming için).

## 1. Ne kodlandı
Yeni klasörler (mevcut `Ex3RunnerT3AX`, `Ex3RunnerT3`, üretim ikilileri DEĞİŞMEDİ; DLL'ler T3 kopyası, bayt aynı, `Ex3Model.dll` `0828f28f…3477`):
- `03_Code_Execution/program_work/Ex3PlanN2/`: `Classify.vb` (sınıf tanımları A1, A2, B, C, D, E, F + seçim motoru; saf mantık, DLL/ETABS bağımlılığı yok), `Features.vb` (Ex3Result → FEM özellikleri), `Program.vb` (havuz üretimi, çıktılar), `Ex3PlanN2.vbproj`, `dll/`.
- `Ex3PlanN2.Tests/`: 86 birim testi, **86/86 PASS** (`04_Results/ex3/n2_plan/unit_tests_output.txt`): sentetik sınıflandırıcı (sınır değerleri: 0,974 RED / 0,975 KABUL vb.), Hamming, seçim sırası ve tek-atama, A2 ayrışma, boş sınıf "ARANDI, BULUNAMADI" (kural gevşemez), Ext adayların yalnız E/F'ye girmesi, boş havuz; DLL tabanlı: 3 tasarımda bağımsız elle Av/s yeniden hesabı, burulma bayrağı ↔ Tu/φTth ≥ 1 tutarlılığı, iç aks 8 kiriş, marj ≥ 1, belirlenimlilik; Av/s elle hesap (b300 h500 fc30 Vu 200 kN → 0,805276).
- Kurallar (v1 §3 + v2 §3): seçim sırası A1, A2, B, C, D, E, F; T = 0; Hamming ≥ 4 (n1–n9 + `V2D_ERRATA` §6'daki n3/n4/n8 ve "aday #9" x'leri; ayrıca N2 içi ikişer ikişer); sıralama: sınıf anahtarı, sonra maliyet, sonra x sözlük sırası; seçilen aday sonraki sınıflara atanamaz (ardışık seçim, bkz. §5 açık nokta 4).
- Havuz: YAKO/BTO/ATO × 4 × 1 500 FE (tohum 8001–8004, lifsiz, `--noex 1 --dd 0`, ph/8 AÇIK, tüm-boyut hamle), tek-değişken azaltma inişi (tohum 8242, 12 başlangıç = her koşunun en iyi uygun x'i, Ex3DumpT `descent` mantığı), havuz B (tohum 8500; ilk 2 000, E/F boş kalırsa dizinin devamı 2 001–6 000, yalnız E/F için; kullanıldı ve ELENENLER'e yazıldı). ReportDrift kapalı (T/maliyet/özellikleri etkilemez). `--dop` ≤ 2 (koda sınır konuldu).

## 2. R-1 kararı (FE-başına x akışı)
**Öneri/uygulama:** koşucu günlüğü DEĞİŞTİRİLMEDİ. Ayrı ince host (`Ex3PlanN2`), `Optimizers.Run`'ı koşucuyla aynı konfigürasyonla (noex=1, dd=0, OneDimMove=False, tohum seed0+n) çağırır; amaç fonksiyonu içinde her uygun (T = 0) FE'nin x'i ve FEM özellikleri toplanır (koşu başına benzersiz). Gerekçe: koşucu SHA'sı/dondurma etkilenmez (PCR gerekmez), geri alınabilir (klasör silinir). Sınırlama: aranan yol koşucuyla aynı optimizasyon çekirdeğidir ama koşucu ikilisi çalıştırılmadı; "koşucu günlüğüyle birebir aynı yol" ancak host ↔ koşucu `bestFeasible_x` karşılaştırmasıyla gösterilir (yapılmadı; açık nokta 6).

## 3. R-2 kararı (N2-E "alt yüz marjı")
**Öneri:** marj = AsBot (sağlanan, grup) / (Asreq,alt(eleman) + Al/2); Asreq,alt(eleman) = `BeamDesignGravity.RequiredFace(MuBot_eleman, NtMax_grup, b, h, DBot_grup, fc, Nothing, True)`; MuBot_eleman = elemanın tüm kombinasyon (G+W) × istasyon alt yüz momenti zarfı; iç aks = X kirişi için 1 ≤ lineJ ≤ Ny−1, Y kirişi için 1 ≤ lineI ≤ Nx−1 (iki kat; 8 eleman). N2-E koşulu (i): aynı grupta `LayBot.Rows = 2` ve alt yüz Asreq > As,min; (ii): o grubun ≥ 1 iç aks elemanında marj ≤ 1,10; (iii) kolon D/C maks ∈ [0,80; 1,00]. Sıra: en küçük marj, sonra maliyet. **Gerekçe:** ETABS tasarımı eleman bazlı, program grup zarfı bazlı sağlar; P75 mekanizmasında ETABS'in artışı marjı aşabileceğinden "sağlanan/gerekli" ETABS'in kıyasına en yakın FEM karşılığı eleman düzeyinde gerekli As'tır; Al/2 ETABS T1 tasarımıyla (`prog_bot_t1`) tutarlıdır. Geri alınabilir: yalnız `Features.vb` marj satırı ve `Classify.vb` E dalı.
Not (R-3): N2-F Av/s ETABS sabitleriyle (κ = 0,1661; fyt = min(420; 413,685); d = h−60; G oturumu; uç istasyonlar; Av,min 420 MPa) tek kaynak `N2Features.AvsEtabs`'te.

## 4. Sonuç: aday listesi (ETABS görülmeden; iki bağımsız çalıştırma bayt aynı)
`04_Results/ex3/n2_plan/run1/` (dop 2, 527,8 s) ve `run2/` (dop 1, 726,4 s, ayrı süreç): `N2_CANDIDATES.csv`, `N2_CANDIDATES_SHA256.txt`, `ELENENLER.md`, `ELENENLER_FULL.csv`, `N2_POOL_FEATURES.csv`, `N2_SELECTION_LOG.txt` altı dosya için `cmp` = **bayt aynı**. Süre dosyası (`N2_RUNTIME.txt`) karşılaştırma dışı.

| Sınıf | Sonuç | Not |
|---|---|---|
| A1, A2 | **ARANDI, BULUNAMADI** | Havuzda kolon D/C maks ∈ [0,975; 1,000] olan 98 aday var; **hepsinde kritik kolonda W oturumu G'den büyük** (K2 AÇIK, muafiyetsiz), "G oturumu belirleyici" sağlanmıyor. Kural gevşetilmedi |
| B | seçildi: `3,0,2,2,2,2,4,0,1,3,0,0`, maliyet 526 187,78 TL, eleman E32 Tu/φTth = 1,0500 (A/YAKO/r3/FE1297) | 440 aday özellik tuttu |
| C | **ARANDI, BULUNAMADI** | W/G ≥ 1,10 ve D/C(W) ≥ 0,90: 1 098 aday; ama **11 465 adayın hiçbirinde rüzgâr kiriş moment zarfını belirlemiyor** (`WindGoverns`) |
| D | seçildi: `4,0,3,0,2,1,1,1,2,1,1,2`, 498 895,03 TL, üst yüz FaceDc = 1,000 (BTO/r2/FE1039) | 1 246 aday özellik tuttu |
| E | **ARANDI, BULUNAMADI** (6 000'e genişletme kullanıldı) | **Havuzda alt yüz iki sıra olan kiriş grubu hiç yok** (BG1/BG2 alt `Rows` = 1, 11 465/11 465) |
| F | **ARANDI, BULUNAMADI** | Program etriye belirleyicisi hiçbir adayda "strength" değil (hepsi smax-sınırlı); bkz. açık nokta 2 |

Havuz: A 9 640 + iniş 51 + B 557 + B-genişleme 1 217 = 11 465 benzersiz uygun x. `N2_CANDIDATES.csv` SHA-256 `4dbe456eb3852087b194ef88cfe6603c54fa260f4a541c1a694b018341602c6a`. **ETABS oturumu için hazır adaylar: N2-B ve N2-D (2 tasarım).** "7 tasarım, kapsama" iddiası bu havuzla kurulamaz; boş sınıflar ELENENLER'de. Kural gevşetme IA kararı ve yeni yazılı karar ister (AGENTS 10; N2_PLAN v2 §3).

## 5. Açık noktalar (IA/Critic kararı)
1. **A1/A2:** K2 AÇIK ile D/C ≥ 0,975 bölgesinde W belirleyici. Seçenek (yalnız IA kararıyla, yeni yazılı kural): "G oturumu belirleyici" koşulunu kaldırmak ya da "W/G oturumu belirleyici" olarak yazmak. Yapılmadı.
2. **F yorumu:** "etriye aralığı belirleyici" = `StirrupGov = "strength"` olarak okundu (Av/s talebi aralığı smax'tan küçük tutuyor). Bu okumayla F boş. Alternatif okuma "smax(Av/s by strength)" da kabul (aralığı smax belirliyor, ph/8 değil) ile havuzda 2 804 aday (iki grupta Av/s ≥ 1,15 Av,min, burulmasız) var. Hangi okumanın amaçlandığı IA'dan teyit edilmeli; sonuç görülmüş olduğundan bu karar "sonuç görüldükten sonra" etiketli olur.
3. **C ve E:** havuz özellik boş (rüzgâr kirişi belirlemiyor; alt yüz tek sıra). Daha geniş havuz (ör. daha çok FE, başka kutu bölgesi) bir plan değişikliğidir; yapılmadı.
4. **Atama kuralı yorumu:** "bir aday ilk uygun sınıfa gider" ardışık seçim (seçilen sonraki sınıflara atanamaz; seçilmeyen uygunlar sonraki sınıflarda yarışır) olarak uygulandı. Katı okuma (uygun olan ama seçilmeyen de atanmış sayılır) B/D seçimini değiştirebilir.
5. **n1–n9 x kaynağı:** n9 için `SELECTED_DESIGNS` ile `V2D_ERRATA` §6 "aday #9" farklı yazılmış; ikisi de dışlama kümesinde. mid/big/ort/min dışlama kümesinde DEĞİL (plan yalnız n1–n9 der).
6. Host ↔ koşucu `bestFeasible_x` regresyon karşılaştırması yapılmadı (R-1 sınırlaması).
7. Ph8, noex, dd: K1/K2/K4 konfigürasyonu günlüğe yazılı (`N2_SELECTION_LOG.txt`).

## 6. T-5 (v5_gate_table.py boş deneme; SENTETİK, kanıt değil)
`04_Results/ex3/n2_plan/T5_SENTETIK/` (`SENTETIK_NOTICE.md`, `make_synthetic.py`, `root/`, `root_partial/`, `out_*`): uydurma yuvarlak sayılarla N2 adları (`N2-A1`, `N2-B`; P00/P75; G/W) ve betiğin gerçek (`--dry` olmayan) modu: **hatasız çalıştı** (tam düzen 50 satır; eksik düzen — yalnız G oturumu, P75 yok — 7 satır, çökme yok). Betik SHA-256 önce/sonra `e7ff2e71…` (değişmedi). Bulgular (betik değişmedi; dondurmadan önce IA/Critic kararı):
- **a)** Betik giriş kökünü `<ROOT>/v2d/etabs/<tasarım>_<P00|P75>/dc_{beams,columns}_<tag>_<G|W>.csv` olarak sabit okur; N2 ETABS çıktıları bu düzende yerleştirilmeli (ya da betik yeni sürüm olmalı).
- **b)** A/P00 kolon CD3 karar hücresi `v2e/colnoex/colnoex_<tasarım>.csv` ister (muafiyetsiz FEM D/C); N2 tasarımları için bu dosya yoksa bu hücre ÜRETİLMEZ (sessizce atlanır). Sentetik dosyayla hücre üretildi.
- **c)** **V5-KESME B/P00 (kimlik) karar hücresi gerçek modda yalnız `v2f/vu/VU_TWO_COLUMNS.md` (n1 E21) kaynağından üretilir; N2 tasarımları için yalnız A sütunu (BİLGİ) çıkar. N2'de KESME-B kimlik hücresi betikle ÜRETİLMİYOR.** Dondurmadan önce giderilmesi gerekebilir (IA-7 öncesi).
- **d)** Tire içeren tasarım adları sorunsuz.

## 7. Kayıt (N2_PLAN_v2 §9 alanları; Gemini commit hash'i bekler)
| Öğe | Değer |
|---|---|
| DLL SHA-256 (`Ex3Model.dll` T3) | `0828f28fe8f91e9227ea211b805605fb2530d25c5554ff40fd02a3e181a23477` |
| `Ex3PlanN2.exe` derleme SHA-256 | `70abe00bab4f0b479c36f1de4e59dee3bca6b8038fd94839f529d0130eeb6898` |
| `Classify.vb` | `aebf90d2dfd10ed44cdae01d2543b41177cf5f8efbae1c5164fc8d52906169e2` |
| `Features.vb` | `5b99c8911f6841087e095d5d54274b5f59e07938f333d45e78bb3c27ae70e4ab` |
| `Program.vb` | `08262f07c50794678831e37756149c48b1ea39cf498fca4fd18e5739a72761a4` |
| `Ex3PlanN2.vbproj` | `678cbb4f07d628e242e05ef71bcc8eb821e18faa6cb3fb8ab81cc2db399da448` |
| `Ex3PlanN2.Tests/Program.vb` / `.vbproj` | `f3427826…178d` / `800321f9…6653` (`Ex3PlanN2.Tests.exe` `dabcb6f8…6019`) |
| Aday listesi `N2_CANDIDATES.csv` SHA-256 | `4dbe456eb3852087b194ef88cfe6603c54fa260f4a541c1a694b018341602c6a` |
| `ELENENLER_FULL.csv` SHA-256 | `525bcdf2b69467ba15d95f3527f98b8141cd8153d7bbc5d9b53a4a4ba4b1d187` |
| `v5_gate_table.py` SHA-256 (aday) | `e7ff2e71…c378` (değişmedi) |
| `GATES_V5.md` | DONDURULMADI |

Çalıştırma: `04_Results/ex3/n2_plan/run_two_independent.sh` (iki süreç). Yasak ifadeler: "N2 doğrulandı", "7/7", "kurallar donduruldu", "betik N2 verisiyle sınandı" (yalnız sentetik biçim denemesi).
