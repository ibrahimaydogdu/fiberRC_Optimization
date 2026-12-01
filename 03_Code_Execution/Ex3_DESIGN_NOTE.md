# Ex3_DESIGN_NOTE.md — `Ex3Model` iskeleti: tasarım notu ve dosya planı (WP-3)

**Sürüm:** v0.1 (2026-11-22, Claude Code fork). **Girdi:** `EX3_SPEC.md` v0.4 §1–§5, §9, §18; `EX3_WP1_CODE_REVIEW.md`; `Ex3_AXES.md`. **Durum:** yalnız **iskelet** yazıldı ve derlendi; analiz, kısıt, maliyet, optimizasyon ve ETABS kodu **yok**; hiçbir sonuç üretilmedi. Mevcut `program_work/*`, `ex2_work/*` kaynak dosyalarına, donmuş ikililere ve katalog/fiyatlara dokunulmadı (`git status`: yalnız yeni `program_work/Ex3Model/` klasörü).

## 1. Çözüm yapısı
`03_Code_Execution/program_work/Ex3Model/` (yeni klasör; Ex2 deseni: yalıtım, proje referansı yok, donmuş DLL'ler dosya referansı). Hedef: net472, `Deterministic`, `OptionStrict Off` (Ö1/Ö2 projeleriyle aynı), kök ad `Ex3Model`.

### 1.1 Yazılan iskelet dosyaları
| Dosya | İçerik | Durum |
|---|---|---|
| `Ex3Model.vbproj` | net472; referanslar §3'te | derlenir (0 uyarı, 0 hata, `dotnet build -c Release`, SDK 10.0.401) |
| `Ex3Spec.vb` | `FrameSpec3D` (geometri 2×2 açıklık × 2 kat, 6/5/3,5 m; birim ağırlık 25; Tablo 1 yükleri; rüzgâr basınçları; `RigidDiaphragm`, `RigidEndZones`; düğüm/kolon/kiriş sayısı özellikleri), `Ex3Groups` (C1/C2/C3, BG1/BG2 adlandırma), `Ex3Axes.ColumnBH` (b = y, h = x) | yalnız sabit ve ad kuralı |
| `Ex3Builder.vb` | `RcFrameBuilder3D.Build`, `RcCombos3D.MainCombos` imza yer tutucuları (`NotImplementedException`) | kod yok |

### 1.2 Sonraki dosyalar (WP-3 devamı ve WP-4/5/6; **yazılmadı**)
| Dosya | Sınıf/modül | Ö2 karşılığı | WP |
|---|---|---|---|
| `Frame3D.vb` | `FrameModel3D`, `RcFrameBuilder3D.Build`, desen kurucu | `Frame2D.vb` | 3 |
| `Combos3D.vb` | `RcCombos3D` (ana, panel, kat-arası, servis), `Analysis3D` | `Frame2D.vb` | 3 |
| `BeamDesign3D.vb` | eğilme zarfı, kesme (Q17), eksenel çekme AF, g10 sığma | `GravityDesign.vb` | 4 |
| `ColumnCheck3D.vb` | iki eksenli D/C, δns/δs, 6.2.6, e_min | `GravityDesign.vb` | 4 |
| `Stability3D.vb`, `Deflection3D.vb` | Q (x, y), Ie zarfı, orta nokta sehim | `Serviceability2D.vb` | 4 |
| `Ex3Problem.vb`, `Ex3Evaluator.vb` | 12 (+ lif) değişken, maliyet, ceza F(1 + T)² | `Ex2Problem/Evaluator.vb` | 4 |
| `../Ex3Runner/`, `../Ex3Model.Tests/`, `../EtabsEx3/` | koşucu (`--evalonly`, günlük, SHA), birim testleri, OAPI kurucu | Ex2 karşılıkları | 4, 5, 6 |
Bu dosyalar ayrı klasörlerde (`Ex3Runner`, `Ex3Model.Tests`, `EtabsEx3`) açılır; hiçbiri mevcut proje klasörlerine yazmaz.

## 2. Tasarım kararları (iskelete yansıyan veya sonraki adım)
### 2.1 Düğüm/eleman düzeni
Ö1 `FrameModel.NodeAt(i, j, k) = (k (Ny + 1) + j)(Nx + 1) + i`; k = 0 mesnet (ankastre), k ≥ 1 diyafram (`Diaphragm = k − 1`). Önce kolonlar sonra kirişler (X sonra Y, her katta). Toplam: 27 düğüm, 18 kolon + 24 kiriş = 42 eleman (`FrameSpec3D` özelliklerinden; spec §1 ve EDB V0a ile aynı sayılar).

### 2.2 Yükler (D-9 A, D-2) — `RcFrameBuilder3D`
- **Panel birim yükleri:** kat başına 4 panel (2 × 2); her panel için birim alan yükü q = 1 kN/m²: panelin 4 kenar kirişine 45° çizgilerle paylaşım (6 m kenar: trapez, tepe q·2,5 = 2,5 kN/m, uç rampaları 2,5 m, ortada 1 m düz; 5 m kenar: üçgen, tepe 2,5 kN/m). Orta hat kirişleri iki komşu panelden yük alır (D-9 A). `FemDistLoad` parçalı doğrusal (trapez 3 parça, üçgen 2 parça). Birim durumlar: 4 panel × 2 kat = 8 (`Q_P(k, f)`); D ve L kombinasyonları bu durumların üst üste bindirilmesidir (spec §5.2, Ö2 yöntemi).
- **Ölü yük (G):** Tablo 1 alan yükü (4,80 kat / 5,43 çatı) × tüm paneller; kiriş/kolon öz ağırlığı ayrı SW deseni (birim ağırlık 25). "D döşeme + kaplama içerir" VARSAYIM (spec §3.1).
- **Alan korunumu kabulü (WP-5 birim testi):** Live 576,00 kN (4,00 × 120 + 0,80 × 120); Dead levha 1 227,6 kN (4,80 × 120 + 5,43 × 120). Yerleştirme (kat başına 120 m² = 12 × 10 m) spec §3'ten.
- **Rüzgâr (D-2):** kat kuvveti = basınç × tributary yükseklik × rüzgâra dik cephe genişliği; kat 1: 0,92 × 3,5 × cephe, çatı: 1,01 × 1,75 × cephe; +X cephe 10 m: 32,20 + 17,68 = 49,88 kN; +Y cephe 12 m: 38,64 + 21,21 = 59,85 kN. **Uygulama noktası (O-2, ÖNERİ, spec yazmıyor):** rüzgâr-yüzü kolon düğümlerine tributary cephe payıyla (X rüzgârı: y = 0, 5, 10 → %25/%50/%25; Y rüzgârı: x = 0, 6, 12 → %25/%50/%25); rijit diyaframda toplam etkisi kat kuvvetidir, dağılım yerel kolon uç kuvvetlerini etkiler; FEM = ETABS aynı vektör (V2-a kapısı).
- Eksenel/ötelenme için P-Δ çözücü kullanılmaz; δs Q'dan. **[2026-11-22 DÜZELTME]** 'Ö2 yaklaşımı aynen' YANLIŞTI: Ö2 sway katta M = |M_ns + δs·M_s| (ayrı `SwayFace`, braced analiz) kullanır; Ö3 ilk kodu tüm momenti δs·δns ile büyütüyordu (daha kaba). Düzeltildi: Ö3'te M_s = kombinasyondaki rüzgâr terimi, M_ns = kalan (spec §12 viii; `Analysis3D.SwayPart`). Ö2'den fark: M_s'nin kaynağı (Ö2 braced çerçeve farkı; Ö3 rüzgâr deseni) ve gravite kombinasyonlarında M_s = 0.

### 2.3 Model rejimi
- **Rijit diyafram:** açık (D-3 onaylı), `FrameSpec3D.RigidDiaphragm = True`.
- **Rijit uç bölgeleri (O-3, ÖNERİ):** yok (Ö2 gibi; Ö1'de var; spec sessiz) → `RigidEndZones = False`; ETABS'te End Length Offset = 0. IA geri alabilir; kod bayrağı bunun için vardır.
- **Çatlamış rijitlik (O-1, ÖNERİ; spec'te açık değil, bkz. `EX3_WP1_CODE_REVIEW.md` R1):** gravite kuvvetleri brüt kesit, rüzgârlı kombinasyonlar ve Q çatlamış (0,70 Ig kolon, 0,35 Ig kiriş) modelde; iki model (Ö1 `Gross/Cracked` yapısı). Pilot öncesi spec'e işlenmeli ve Critic'e sorulmalı.
- Mesnet: ankastre (spec §1).

### 2.4 Kombinasyonlar — `RcCombos3D`
Ana: N&C Denk. 1–4 (+X ve +Y; ±W duyarlılık). Denk. 1'de 1,6L panel desenli (spec §5.2: kat başına tüm paneller; 2 dama; tek panel (4); bitişik panel çifti (X sırası 2 + Y sırası 2) = 11; diğer kat tüm yüklü; kolonlar için kat-arası 2 durum; toplam ≈ 24); Denk. 3'te 0,5L tüm panellerde (VARSAYIM). Servis: 1,0D + 1,0L (sehim), 1,0D + 1,0W (ötelenme).

### 2.5 Kısıt eşlemesi (g1–g10)
Spec §5 tablosu ve `Ex3_AXES.md` doğrultusunda: g1 kolon iki eksenli radyal D/C (`ColCurve`, `RadialDcr`, `DcrWithEffects`, çekme dalı, e_min her eksende ayrı); g2 ρ 1–4 %; g3/g8 kiriş As,min/εt/eğilme D/C (desenli zarf, eksenel çekme); g4 kesme (Q17, Av,min); g5 sehim ℓ/480 (desenli, grup Ie zarfı); g6 6.2.6 her eksen; g7 Q her yönde; g9 raporlanır (kısıt değil, eşik 14 mm, eskalasyon kuralı); g10 sığma (en çok iki sıra; yeni).

### 2.6 Değişken kodlaması (`Ex3Problem`; ÖNERİ)
12 ayrık değişken (spec §4): x1–x4 kiriş (h, b) × 2 grup (BG1: h 300–600, b 200–400; BG2: h 250–500, b 200–400; 50 mm); x5–x10 C1x, C1y, C2x, C2y, C3x, C3y (250–500, 50 mm); x11 kiriş fc' {30, 40}; x12 kolon fc' {25, 30, 35, 40}; lifli senaryoda grup başına (tip, doz) 4 ek değişken (Ö2 `RepairDose`/`FibreTable` yapısı); donatı türetilir (Ö2 ρ ızgarası biçimi). Sıra `Ex3_AXES.md` §4 ile aynıdır.

## 3. Bağımlılık kararı
Üç çekirdek DLL ve `Ex2Model.dll` **salt-okunur dosya referansı** (`..\..\phase3_bin\*`, `..\..\ex2_campaign4_bin\Ex2Model.dll`); `Private = true` ile derleme çıktısına kopyalanır (kaynak klasörlere yazılmaz). 2B'ye bağlı Ö2 modülleri kopya + uyarlama (kopya anındaki kaynak SHA'sı kayda geçer). Gerekçe ve risk: `EX3_WP1_CODE_REVIEW.md` §3. İskelet `Ex2Model.dll`'i henüz kullanmaz (referans çözümlenir).

## 4. SHA-256 kaydı (2026-11-22)
| Dosya | SHA-256 |
|---|---|
| `phase3_bin/FemCore.dll` (= `ex2_work/ref`, `ex2_campaign4_bin`) | `8da9dfd2e9d6f74e992c0ccbf4dbc5b742500ba1876725623db4503a11c9c0c8` |
| `phase3_bin/RcCore.dll` (= `ex2_work/ref`, `ex2_campaign4_bin`) | `14f84b7552de4020dd653cde19a5e7ccf258b0afa491f6f0be476751a6bdbeef` |
| `phase3_bin/FemRcModel.dll` (= `ex2_work/ref`, `ex2_campaign4_bin`) | `c1a95951560715777d137be63ebf313102f69dd6e772265eb42ff850b228f5a9` |
| `ex2_campaign4_bin/Ex2Model.dll` | `f7207d660edbf8f1542d2671bc0b9b33ee72d2ba83bc9f21cb122fcf23c666bb` |
| `program_work/Ex3Model/Ex3Model.vbproj` | `4b3568e39818174e721ba8ad2a68ebc2efd090189ab143d6c48cdbc8138ee6bf` |
| `program_work/Ex3Model/Ex3Spec.vb` | `fbd06c7c6ba77d6c0bdf44852b6a433e04cc4970f1da23f13c0011f2b53d3e23` |
| `program_work/Ex3Model/Ex3Builder.vb` | `91483bae1b0cb68bdd0038533085bdfbfe21e08812d8287d0e69b48fdd495472` |
| `program_work/Ex3Model/bin/Release/net472/Ex3Model.dll` (iskelet derlemesi; sonraki derlemelerde değişir) | `1c08aac3c05b551f11da2c5bd1de89a3cb48bb01ae292b565a42ab09e0bd0314` |
Üç çekirdek DLL için eşitlik `sha256sum` ile bu oturumda doğrulandı; `Ex2Model.dll` ve çekirdek SHA'ları `SHA256SUMS_ex2_campaign4_2026-11-19.txt` ile örtüşür.

## 5. Kurallar ve kabul
- Sonraki kod yalnız `Ex3*` klasörlerine yazılır; `program_work/{FemCore,RcCore,FemRcModel,...}`, `ex2_work/*`, `*_bin/` salt-okunur (`git status` kontrolü her oturum sonu).
- Kopya sürüm kaydı: kopyalanan her Ö2 dosyası için kaynak SHA'sı + uyarlama listesi bu belgeye eklenir.
- **Iskelet kabulü (yapıldı):** `dotnet build` 0 hata/0 uyarı. **WP-3 tam kabulü** (derlenir ve D-9 A yük birim testi geçer) WP-4/5'te; bu oturumda **analiz çalıştırılmadı**, doğruluk iddiası yoktur.
- Açık ÖNERİ maddeleri (spec'e işlenmedi, IA/Critic kararı gerekir): O-1 çatlamış rijitlik rejimi, O-2 rüzgâr uygulama noktası, O-3 rijit uç bölgesi yok, değişken sırası, e_min 15,24 notu.

## 6. Kod uygulaması kaydı (v0.2, 2026-11-22, Claude Code fork; EX3_SPEC v0.5 §19; ETABS kullanılmadı, sonuç/kampanya yok)
`Ex3Builder.vb` yer tutucusu kaldırıldı (kendi iskeletimiz); yerine `Frame3D.vb` (`FrameModel3D`, `RcFrameBuilder3D`: D-9 A panel yükleri, tributary rüzgâr %25/50/25, HX/HY birim yanal yük, rijit diyafram), `Combos3D.vb` (`RcCombos3D`, `Analysis3D`: Denk. 1-4, 23 + 6 kombinasyon, brüt/çatlamış iki model), `Design3D.vb` (`BarFit`, `BeamDesign3D`, `BeamShear3D`, `Stability3D`, `ColumnCheck3D`, `Deflection3D`), `Ex3Evaluator.vb`, `Ex3Problem.vb`; yeni klasörler `program_work/Ex3Runner/` ve `program_work/Ex3Model.Tests/` (73 kontrol geçti, 0 başarısız). Mevcut `program_work/{FemCore,RcCore,FemRcModel,...}`, `ex2_work/*`, `*_bin/` kaynakları/ikilileri değişmedi (SHA'lar aşağıda yeniden hesaplandı; Ö2 modülleri kopya + uyarlama, kopya anındaki kaynak: `ex2_work/Ex2Model/{Frame2D,GravityDesign,Serviceability2D,Ex2Evaluator,Ex2Problem}.vb`).

| Dosya | SHA-256 |
|---|---|
| `phase3_bin/FemCore.dll` / `RcCore.dll` / `FemRcModel.dll` / `ex2_campaign4_bin/Ex2Model.dll` | §4 ile aynı (8da9dfd2…c0c8 / 14f84b75…eef / c1a95951…f5a9 / f7207d66…66bb) |
| `Ex3Model/Frame3D.vb` | `4f84e6641d223fc5e2c85894896f7f5bb707a4d6d1b86e20c61ae2416c66c2ee` |
| `Ex3Model/Combos3D.vb` | `c021c3d2ef11a33063f1f2cabc37c7d5c68012ae6fa9224acc3e27193b913d27` |
| `Ex3Model/Design3D.vb` | `a0adc8e07f69a3cf006e18c24cb4976dd28f6ea0d094f7628b8b888e836c1301` |
| `Ex3Model/Ex3Evaluator.vb` | `71aa2170e8174815f63b8476f6853615682fae10fabbc48fcf3a34842d034ed6` |
| `Ex3Model/Ex3Problem.vb` | `e0de7f911f8f652d66486e668cbdd28550e1a6e59c8fe394a072bf0b0af5e28c` |
| `Ex3Model/Ex3Spec.vb` | `fbd06c7c6ba77d6c0bdf44852b6a433e04cc4970f1da23f13c0011f2b53d3e23` (değişmedi) |
| `Ex3Model.Tests/Program.vb` | `ad356d3f6727a8f53c486c3cf17e22a518b29c32826da111e3ce4a807db3dae2` |
| `Ex3Runner/Program.vb` | `65db20506c268e661d4f2ba9549d7c7b9b61a6c01baa6fa0eada36f709f10003` |
| `Ex3Model/bin/Release/net472/Ex3Model.dll` (bu derleme; kampanya ikilisi DEĞİL) | `30fecbc4fc3053e3a30cea57163239f6c7773f679a987f5b3863b5e5df65df03` |
§2.3'teki üç ÖNERİ (O-1, O-2, O-3) EX3_SPEC v0.5'te çalışma kararı oldu (§5, §3.1); iskelette `RigidEndZones = False` korunur. Değişken sırası `Ex3_AXES.md` §4 ile aynı (x1-x4 kiriş h, b; x5-x10 C1x, C1y, C2x, C2y, C3x, C3y; x11 kiriş fc'; x12 kolon fc'; x13-x16 lif). Çatlamış model yalnız rüzgârlı kombinasyonlar ve Q için; brüt model yalnız rüzgârsız kombinasyonlar için kullanılır.


## 7. WP-7 kayıt notu (2026-11-22)
Kutu fizibilitesi (FEM) bitti: `04_Results/ex3/feasibility/feasibility_report.md`; karar kuralı 4(a) → kutu tavanında uygun çözüm var, Ö3 ek materyale gitmez, pilot başlatılabilir (başlatılmadı). Kullanılan ikili: Ex3Model.dll `0379101b7c167f3b3273fb51111a9167cc6b15f58441994490c99c94ec2a8bd6`, Ex3Feas.exe `20b62367f34fae8ab69cd9f692594717fc65f8a7d14f2bd9e4cdba4beea35cf2`. Kural dondurma tarihi AÇIK. Lif = 0 riski ve "lif ekonomik değil" yasağı EX3_SPEC §18.1'de.
