# EX3_WP1_CODE_REVIEW.md — Ö3 için mevcut FEM/Ö1/Ö2 kodunun yeniden kullanılabilirlik incelemesi (WP-1, spec §9 iş 0)

**Sürüm:** v0.1 (2026-11-22, Claude Code fork). **Kapsam:** `program_work/{FemCore,RcCore,FemRcModel}` (Ö1, donmuş: `phase3_bin`) ve `ex2_work/Ex2Model` (Ö2, donmuş: `ex2_campaign4_bin`). Hiçbir mevcut kaynak dosya değiştirilmedi.
**Yöntem ve etiketler:** [KOD] = kaynak okuma; [ÖN] = donmuş `FemCore/RcCore/FemRcModel` DLL'lerine bağlı geçici bir konsol aracıyla (scratchpad, projeye girmedi) yapılan küçük çalıştırma, makale bulgusu değildir ve birim testi yerine geçmez; ÖNERİ = Claude önerisi, IA/Critic geri alabilir; DOĞRULANAMADI. Kod incelemesi kapsamlıdır ama satır satır denetim değildir: aşağıda okunmayan modül açıkça belirtilmiştir.

## 1. Spec §18 WP-1 maddeleri ve sonuçları
| # | Soru | Sonuç | Kanıt |
|---|---|---|---|
| 1 | `AciColumn` çekme dalı var mı? | **Var.** `ColCurve` eğrisi saf çekme noktasından başlar (P(0) = −fy·Ast·0,9 = **−950,0 kN**, 8Ø20 örnek), c = 0,5 mm'den geometrik örnekler; `RadialDcr` pu < 0 için `lamCap = P(0)/pu` kullanır. Çekme dalında e_min uygulanmaz (`pu > 0` koşulu). **Sayısal birim testi yok** (Ö1/Ö2 testleri çekme dalını hedeflemez [KOD: `Ex2Model.Tests` kontrol listesi okunmadı]); N&C Denk. 4 (0,9D + 1,4W) için WP-5'e test eklenir. | [KOD] `ColumnDesign.ColCurve`, `RadialDcr`; [ÖN] 8Ø20 (300×250, fc' 30): pu = −200 kN için φMn = 60,97 kN·m, pu = −50 kN, M = 0 için D/C = 0,053 (= 50/950); eğri süreklidir (P: −950,0 → −947,1 → −947,0 kN) |
| 2 | e_min iki eksende | **Var, her eksende ayrı.** `DcrWithEffects` iki koşuyu karşılaştırır (e_min yalnız M3'te; yalnız M2'de) ve büyüğünü alır; yalnız `pu > 0` iken. **Küçük spec–kod farkı:** kod `EminBase = 15,24 mm` (= 0,6 in; ETABS ile eşleme için Ö1 PCR-1'den) kullanır, spec §5 g1 "15 + 0,03h" yazar. ACI 318M-14 6.6.4.5.4 madde alıntısı hâlâ DOĞRULANAMADI (spec B-5/W-8). | [KOD] `ColumnDesign.EminBase`, `DcrWithEffects`; [ÖN]: pu = 300 kN, M = 0 → D/C = 0,207 (e_min tek başına belirleyici); e_min,M3 = 6,82 kN·m (h = 250), M2 = 7,27 kN·m (h = 300) |
| 3 | Bar sığması (g10) Ö2'de var mı? | **Yok** (Ö2 kaynağında net aralık/sıra/sığma kontrolü bulunmadı; `Ex2Model` içinde "25.2", "sığ", "layers" eşleşmesi yok). Ö1'de `Cover = 60 mm` ve `BarSpacing = 150 mm` varsayımları var, kiriş için yok. Spec §5.5 g10'un **yeni kısıt** olması doğrulandı; Ö2'ye yansımaz (donmuş). ACI 25.2.1 alıntısı DOĞRULANAMADI (A-satırı gerekir). | [KOD] `grep` (`Ex2Model/*.vb`) |
| 4 | Diyafram işlemi | `FemStatic` kat başına rijit diyaframı **destekler** (master UX, UY, RZ, merkez noktada; slave DOF indirgemesi); Ö1 `RcFrameBuilder` her üst düğüme `Diaphragm = k − 1` atar. Ö2 2B'dir (`DiaphragmCount = 0`, düzlem dışı DOF tutulu). Ö3 D-3 için Ö1 yaklaşımı aynen uygulanır. ETABS tarafında eşdeğeri `GetActiveDOF` altısı True kapısıdır (V2-a). | [KOD] `FemStatic.vb` satır 43–90; `RcFrameBuilder.Build`; `Frame2D.vb` satır 82–87 |
| 5 | Ö1 çekirdeği 3B'de yeniden kullanılabilir mi? | **Çekirdek evet, Ö1 modelleri ve Ö2 2B modülleri hayır** (§2, §3). | §2 |
| 6 | Birim ağırlık 25 | Ö1 `FrameSpec.ConcreteUnitWeight = 25,0` ve Ö2 `FrameSpec2D.ConcreteUnitWeight = 25,0` (varsayılan); `Ex3Model.FrameSpec3D` varsayılanı 25,0'dır. EDB'deki 23,563 yalnız duyarlılık. Kodda 25 olması **kaynak okumasıyla** doğrulandı; ETABS modelinde malzeme birim ağırlığı V1'de okunacak (WP-6). | [KOD]; [ÖN] `FrameSpec` varsayılanı = 25 |

## 2. Yeniden kullanım matrisi
| Bileşen | Kaynak (donmuş) | Ö3 için karar | Gerekçe/sınır |
|---|---|---|---|
| 3B doğrusal statik çözücü, çok desen, rijit diyafram, istasyon kuvvetleri | `FemCore` (`FemStatic`, `StaticResults`, `FemModel`, `StationForces/StationLocations`) | **Referans (DLL)** | Çözücü TBDY'den bağımsız; Ö1 3B'de ETABS'e karşı doğrulandı (V2); Ö2 çoklu desen üst üste bindirme yöntemi aynı çağrılarla çalışıyor [KOD]. `FemModal/FemSeismic/FemPDelta` kullanılmaz |
| ACI eğilme, kesme, kolon P-M, SFRC (fib MC2010) | `RcCore` (`Aci`, `AciBeam`, `AciColumn`, `SfrcBeam`) | **Referans** | TBDY-bağımsız |
| Maliyet, ceza, fiyat kümesi | `RcCore` (`Cost`, `Penalty`, `PriceSet`) | **Referans** | Ö2 ile aynı kullanım |
| Kolon kesit/eğri/D/C yardımcıları | `FemRcModel.ColumnDesign` (`MakeSection`, `PerimeterCounts`, `BarCount`, `ColCurve`, `RadialDcr`, `DcrWithEffects`, `DeltaNs`) | **Referans** | `CheckGroup` Ö1 TBDY/`FrameAnalysis` bağlıdır → **çağrılmaz**; yerine yeni `ColumnCheck3D` (Ö2 `ColumnDesignGravity.CheckGroup`'un 3B uyarlaması) |
| Kesit üretimi | `FemRcModel.RcFrameBuilder.MakeSection` (FemSection: Ec = 4700√fc', G = E/2,4, J, çatlamış çarpan) | **Referans** | `Build` (4 katlı, 5×5 m, TBDY yükleri) kullanılamaz |
| Lif tablosu, `BeamFibre` | `FemRcModel.FibreTable` | **Referans** | gizli tedarikçi verisi: kodla birlikte (ad paylaşılmaz) |
| YAKO/BTO/ATO | `FemRcModel.Optimizers` | **Referans** (Ex2Runner gibi); tüm-boyut modu kullanılır | PCR-12 tek-boyut anahtarı kapalı |
| Ö2 skaler yardımcılar (kiriş eğilme sabit nokta, kesme modelleri, Ie, δns/6.2.6 yardımcıları) | `Ex2Model.dll` (ex2_campaign4_bin) | **Referans** (yalnız skaler fonksiyonlar: `BeamDesignGravity.FlexFixed/RequiredFace/FaceDc/BendingSteel/PhiMn`, `ShearModels.ByName`, `Deflection2D.Ie`, `ColumnDesignGravity.DeltaNsNoExemption/DeltaNsNonSway/Ratio626Of`) | 2B'ye bağlı olmayan, imzası skaler olan fonksiyonlar |
| Ö2 `Analysis2D` parametreli modüller (`BeamDesignGravity.DesignGroup`, `BeamShearGravity`, `ColumnDesignGravity.CheckGroup`, `Stability2D`, `Deflection2D.Report/PatternedEnvelope`) | `Ex2Model` | **Kopya + uyarlama** (Analysis3D) | 2B tipine bağlı (`FrameModel2D`, düzlem varsayımı); **kopya sürüm + SHA kaydı** (kopya anındaki kaynak SHA'sı yazılır) |
| `Ex2Evaluator/Ex2Problem/Ex2Runner` | `ex2_work` | **Kopya + uyarlama** (`Ex3Evaluator/Problem/Runner`) | değişken seti, kombinasyonlar ve günlük farklı |
| Ö1 `RcCombos`, `Checks.Stability`, `Checks.Drift`, `ColumnShear`, `BeamShear`, `PreDesign` | `FemRcModel` | **Kullanılmaz** | TBDY/Bölüm 18/ön tasarım bağlı |
| `Ex1Problem`, `Ex1Evaluator` | `FemRcModel` | **Kullanılmaz** | Ö1'e özgü |

## 3. Referans mı kopya mı? (karar)
**ÖNERİ (WP-3'te uygulandı, geri alınabilir):** üç çekirdek DLL (`phase3_bin` = `ex2_work/ref`, SHA aşağıda) ve `Ex2Model.dll` (skaler yardımcılar) **salt-okunur dosya referansı**; 2B'ye bağlı Ö2 modülleri **kopya + uyarlama**. Gerekçe: çekirdekte değişiklik yok → Ex2/Ö1 regresyonu gerekmez (spec §9 koşulu); kopya yalnız 3B'ye geçmesi şart olan parçalar. Risk: `Ex2Model.dll`'e bağımlılık, Ö2'nin donmuş ikilisinin yolunu sabitler (SHA koruma testi WP-5'e eklenir: derleme çıktısındaki DLL SHA'ları `Ex3_DESIGN_NOTE.md` §4 kaydıyla eşit olmalı). Alternatif (kopya): ~6 skaler fonksiyon kopyalanır; bağımsızlık artar, sürüklenme riski artar; Ex2 kodu değişmediği (donmuş) için fark küçüktür.

## 4. Yeni yazılacak modüller ve ÖNGÖRÜ (kanıtsız)
| Modül | İçerik | Ö2'ye kıyasla yenilik |
|---|---|---|
| `FrameSpec3D`, `Ex3Groups`, `Ex3Axes` | geometri, grup adı, eksen dönüşümü | **iskelet yazıldı** (`program_work/Ex3Model/`) |
| `RcFrameBuilder3D` | 27 düğüm, 42 eleman; D-9 (A) trapez/üçgen + orta hatta iki panel yük desenleri (`FemDistLoad` parçalı doğrusal: 3 parça trapez, 2 parça üçgen); tributary rüzgâr; rijit diyafram; panel birim yükleri (8) + SW + G + rüzgâr 2 | yeni (Ö1 `AddTriangular` özel; yeniden yazılır) |
| `RcCombos3D` | N&C Denk. 1–4, panel ve kat-arası desen kombinasyonları (≈ 24), servis kombinasyonları | yeni |
| `Analysis3D` | gross ve (rüzgâr/Q için) çatlamış model; desen başına istasyon kuvvetleri | 2B'den uyarlama |
| `ColumnCheck3D` | iki eksenli D/C, δns her eksen, δs her yön, 6.2.6 her eksen, e_min | 2B'den uyarlama + iki eksen |
| `BeamDesign3D` | eğilme (desenli zarf), kesme (Q17), eksenel çekme AF, 3B Ie zarfı, g10 sığma | uyarlama + g10 yeni |
| `Stability3D` | ACI 6.6.4.4.1 Q, x ve y ayrı, diyafram merkez ötelenmesi, çatlamış rijitlik | yeni (Ö1 `Stability.MaxQ` TBDY bağlı, kopya değil) |
| `Ex3Evaluator/Problem/Runner`, `Ex3Model.Tests`, `EtabsEx3` | spec §9 iş 6–8b | uyarlama / yeni |
Ö2 `Ex2Model` ≈ 1 598 satır (+ Runner/Tests); 3B uyarlamanın bunun **kabaca 1,5–2 katı** olması beklenir (**ÖNGÖRÜ**, kanıtsız; spec §9'un "1,5–2 hafta" kod süresi öngörüsüyle aynı yönde, pilotla güncellenir).

## 5. Kapsam ve risk listesi
| # | Risk | Etki | Önlem |
|---|---|---|---|
| R1 | **Çatlamış rijitlik rejimi spec'te kesin değil:** §5 "kolon 0,70 Ig, kiriş 0,35 Ig (Ö2 ile aynı)" der; Ö2 kodu gravite kuvvetlerini **brüt** kesitle, Q analizini çatlamışla çözer (`Serviceability2D` sat. 10–21; `Frame2D` MakeSections brüt). Ö3'te rüzgâr kombinasyonu kesit kuvvetlerinin hangi rijitlikle hesaplanacağı yazılı değil | rüzgârlı kombinasyonlarda M ve δs değişir | **ÖNERİ:** gravite = brüt (Ö2 gibi), Q ve rüzgâr kombinasyonları = çatlamış model (Ö1 `Gross/Cracked` yapısı); pilot öncesi spec'e işlenir ve Critic'e sorulur; ETABS'te aynı özellik değiştirici (WP-6) |
| R2 | Rijit uç bölgeleri: Ö1 var (`OffsetI/J`, RigidZone = 1), Ö2 yok; spec sessiz | kolon boyu, kiriş momenti, ETABS ↔ FEM eşlemesi | **ÖNERİ:** yok (Ö2 gibi; `FrameSpec3D.RigidEndZones = False`), ETABS'te End Length Offset = 0; açık madde O-3 |
| R3 | Yük yolu D-9 (A): orta hat kirişlerinde iki panel payı; talep ≈ 1,7–2,3 × N&C B1 kapasitesi (spec §3 elle) | kutu fizibilitesi riski (çıkış kuralı 4a) | WP-7 ilk iş; kutu genişletme yok |
| R4 | FE başına maliyet: ≈ 14 birim çözüm (8 panel + SW + G + 4 rüzgâr; çatlamış model için ek çözümler) + ColCurve (n = 160) | kampanya süresi (≈ 1,8 M FE) | pilot 100 FE ile ölçülür; **kanıtsız öngörü yapılmaz** |
| R5 | `BiaxialDcr/RadialDcr` doğrusal toplam muhafazakâr; ACI 318-14'te iki eksenli formül yok (Ö1 A20–A21 BULUNAMADI notu) | ETABS yüzeyiyle fark | V2-a kapısında D/C kıyası; yöntem kaynağı literatür atfı gerektirir (W-8 benzeri) |
| R6 | δs yalnız Q'dan (ACI 6.6.4.6.2), P-Δ çözücü kullanılmaz; ETABS'te P-Δ ayarı ve kat-başına Q okuması farklılık gösterebilir | V2-a kat kesmesi/ötelenme kıyası | ~~Ö2 yaklaşımı aynen~~ **[2026-11-22: YANLIŞ; Ö3 farklıydı ve düzeltildi, spec §12 viii / DESIGN_NOTE §2.2]**; kıyasta fark beyan |
| R7 | e_min sabiti 15,24 (kod, ETABS) ↔ 15 (spec metni) | ihmal edilebilir, ama belge tutarsızlığı | spec'te "15,24 mm (= 0,6 in; ETABS ile eşleme, Ö1 PCR-1)" düzeltmesi önerilir; kod değişmez |
| R8 | g10 sığma kuralı ve ACI 25.2.1 alıntısı yok | yeni kısıt, kanıt eksik | `CODE_PROVISIONS_EVIDENCE.md` A-satırı (W-8); alıntı olmadan "ACI 25.2.1'e göre" yazılmaz |
| R9 | Çekme dalı birim testi yok | 0,9D + 1,4W kombinasyonunda köşe kolon kalkması | WP-5 testi (ön kontrol [ÖN] eğrinin makul çalıştığını gösterdi, test değildir) |
| R10 | Ö1/Ö2 ve Ö3 aynı DLL'leri paylaşır; Ö1/Ö2 donmuş kaynaklarına yazılmaz | regresyon | SHA koruma testi (§3); `git status` yalnız yeni klasörü göstermelidir |

## 6. Kapsam dışı / okunmadı
Okunmadı veya yalnız başlıklarıyla incelendi: `FemModal.vb`, `FemSeismic.vb`, `FemChain.vb`, `FemDesign.vb`, `FemEvaluator.vb` (çelik tasarım yolu; Ö3'te kullanılmaz), `Optimizers.vb`/`PreDesign.vb` içeriği (yalnız sınıf adları), `SfrcBeam.vb` ve `AciBeam.vb` formül düzeyi, Ö2 `Ex2Model.Tests`. Bunlara dayanan hiçbir doğruluk iddiası bu belgede yoktur.

## 7. Sonuç
Ö3 için yeni çözüm `Ex3Model` (spec §9 ile uyumlu) **uygulanabilir**: çözücü, ACI/SFRC çekirdeği, kolon P-M yardımcıları ve optimizasyon yöntemleri referans olarak yeniden kullanılır; 3B'ye özgü yük/kombinasyon/D/C/Q/Ie/sığma modülleri yeni veya Ö2'den uyarlanır. Çatlamış rijitlik rejimi (R1) ve rijit uç bölgeleri (R2) spec'te açık değildir ve pilottan önce kayda geçirilmelidir; spec'e işlenmemiştir (EX3_SPEC dokunulmadı).
