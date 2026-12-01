# EX3_CAMPAIGN_PREREG.md — Ö3 kampanya ön kayıt belgesi (WP-0)

**Sürüm:** **v0.2 (2026-11-22, Claude Code fork, otomatik mod: [P] maddeleri ve O-1/O-2/O-3 iç Critic + dış hakem ortak kararlarıyla ÇALIŞMA KARARI olarak kapatıldı; her biri "İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir" etiketlidir; IA onayı yerine geçmez).** Önceki: v0.1 TASLAK-HAZIR (2026-11-22). **Türetildiği kaynak:** `EX3_SPEC.md` v0.5 (öncesinde v0.4) §11, §11.1, §5.4, §12, §13, §17, §18 (IA onayları 2026-11-22: "kalan önerileri onaylıyorum", "ö3 hakem önerisini onaylıyorum", "ağırlık 25 alınsın").
**Kural dondurma tarihi: AÇIK. Pilot başlangıcında bu satıra yazılır** (spec §11.1 madde 6). Bu tarihe kadar yalnız tarihli ve gerekçeli değişiklik yapılabilir (aşağıda §10 kayıt tablosu); sonrası post-hoc etiketlidir.
**Durum:** Ex3 FEM kodu yazıldı ve yalnız birim testleri çalıştırıldı (`EX3_SPEC.md` §19); pilot/kampanya başlamadı, hiçbir optimizasyon sonucu yok. Bu belge bir sonuç içermez ve makale bulgusu değildir.

**Madde etiketleri.** **[S]** = EX3_SPEC'ten (v0.4 IA onaylı; v0.5 maddeleri çalışma kararı) aynen veya özetle taşındı; **[P]** = bu belgeyle tanımlanan işlevsel madde: v0.2'de iç Critic + dış hakem ortak kararıyla çalışma kararı olarak kabul edildi (İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir); kural dondurmadan önce IA geri alabilir/değiştirebilir. Spec ile bu belge çelişirse spec geçerlidir.

## 1. Kapsam ve rol
- [S] Ö3, makalede **ikincil** örnektir: "3B yerçekimi + rüzgâr, deprem yok". Kaynaktan (Negrin & Chagoyén 2022) yalnız geometri, yük büyüklükleri, kesit aralığı, grup yapısı alınır; sonuçlar yalnız bizim modelimizle; N&C ile sayısal kıyas ve tezin Ö3 tasarım sonuçlarının raporlanması/kıyası yoktur (§11.1 madde 5).
- [S] Ö3, algoritma yarıştırması değildir; YAKO/BTO/ATO birbirinin kalite çapraz teyididir (AGENTS kural 8, kullanıcı kararı 2026-11-03).

## 2. Ana model (dondurulacak) [S §11.1 madde 1, §1–§5]
1. Tam 3B, altı DOF etkin (D-8 i); rijit diyafram (kat başına UX, UY, RZ bağlı; FEM = ETABS aynı işlem; D-3); kiriş çizgisel yük (alan nesnesi yok).
2. Yerçekimi yük yolu: D-9 (A): iki yönlü alan koruyan paylaşım (6 m kirişe trapez, 5 m kirişe üçgen; orta hat kirişlerinde iki panel payı). Alan korunumu: Live 576,00 kN; Dead levha 1 227,6 kN (birim test kabulü).
3. Rüzgâr: N&C Tablo 1 basınçları × tributary kat kuvveti, +X ve +Y (D-2); elle: Wx 32,20 + 17,68 = 49,88 kN; Wy 38,64 + 21,21 = 59,85 kN. EDB vektörü duyarlılıktır.
4. Kombinasyonlar: N&C Denk. 1–4 (1,2D + 1,6L; 1,2D + 0,8W; 1,2D + 1,4W + 0,5L; 0,9D + 1,4W). "ACI uyumlu" denmez.
5. Beton birim ağırlığı **25 kN/m³** (IA 2026-11-22). 23,563 yalnız duyarlılık.
6. Malzeme: fy = 420 MPa, Es = 200 GPa, Ec = 4700 √fc'; kiriş fc' ana seride {30, 40}; kolon fc' {25, 30, 35, 40}, lifli ve lifsiz senaryoda aynı.
7. Kısıtlar g1–g10 (spec §5 tablosu); **g9 (üst kat yanal ötelenme) raporlanır, kısıt değildir** (kaynaktan bilinçli sapma). Rapor eşiği Δ_üst/H ≤ 1/500 (H = 7,0 m → 14 mm), servis rüzgârı 1,0D + 1,0W (VARSAYIM). **Eskalasyon kuralı (tanım netleştirildi, 2026-11-22):** eşik pilotta (veya V3 temsilci tasarımlarında) **UYGUN (T = 0) bir tasarımda** (kısıt dışı g9 hariç tüm kısıtları sağlayan) aşılırsa g9, kampanya başlamadan önce kısıt olur; kampanya başladıktan sonra değişmez. Günlük: `driftFeasibleMaxRatio`, `driftFeasibleOverH500` (yalnız uygun FE). **Ön ölçüm kaydı [ÖN]:** kutu tabanına yakın esnek tasarımda Y ötelenmesi 13,2 mm (eşik 14 mm; %94, iç Critic C-6/4; bu turda ölçülmedi); W × 1,5 duyarlılığında aşılır.
8. Sehim: ℓ/480, ACI 6.4 panel desenli L, kiriş grubu başına en küçük Ie/Ig zarfı (PCR-26b biçimi), kesme deformasyonsuz tanım ana.
9. Ön tasarım (FSD/warm-start) ve ABC kutusu **yok**; kolon kapasite tasarımı (Bölüm 18) yok; TBDY yok.
10. Fiyat: ÇŞİDB 2026 (`01_Literature/PRICES_2026.md`); lif ana senaryoda **90 TL/kg**; 0 TL/kg yalnız ek materyal. Katalog/fiyat kampanya ortasında değişmez (AGENTS kural 7).

11. [S v0.5, O-1] **Rijitlik rejimi:** her kombinasyon tek modelde çözülür; rüzgârsız (Denk. 1 + desenler) brüt, rüzgârlı (Denk. 2-4) ve Q/δs çatlamış (kolon 0,70 Ig, kiriş 0,35 Ig); modeller arası süperpozisyon yok; g9 raporu 1,4 × çatlamış I ≤ Ig (A28, KISMEN); basit alternatif 'tek rejim' ek materyal duyarlılığı. Ön kayıt: bu rejim ana seridir (İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir).
12. [S v0.5, O-2] **Rüzgâr uygulama noktası:** windward kolon düğümlerinde %25/50/25; bileşke konumu belirler (birim test: merkez tek yük ≤ %0,1; geçti); tributary konvansiyonu (kat-1 düğümü 1,75-5,25 m, çatı 5,25-7,0 m; 0-1,75 m mesnede doğrudan gider; kat-1 payına 0,92 kN/m² 5,25 m'ye kadar uygulanır); makalede 'düğüm kat kuvvetleri toplamı (49,88 / 59,85 kN)'.
13. [S v0.5, O-3] **Rijit uç bölgesi yok** (Ö2 gibi); `RigidEndZones = True` ek materyal duyarlılığı; ölçülmeden 'muhafazakâr/etkilemez' denmez.
14. [S v0.5] **g10:** ACI 25.2.1/25.2.2/25.2.3 (A65-A67, DOĞRULANDI); en çok iki sıra (bizim KARAR'ımız); etkin d iki sıralı düzende sıra ağırlık merkezinden (Ö2'den kasıtlı sapma, `EX3_SPEC.md` §12 vi).

## 3. Tasarım uzayı [S §4]
- 12 ayrık değişken (x1–x4 kiriş grup 1 ve 2 h,b; x5–x10 C1/C2/C3 x,y; x11 kiriş fc'; x12 kolon fc'); lifli senaryoda kiriş grubu başına lif tipi × doz eklenir (Ö2 yapısı).
- Havuz sayıları: lifsiz ana seri 391 910 400; lifli üst sınır 2,84 × 10¹⁰ (kodlama biçimi sabitlendiğinde yeniden hesaplanıp bu belgeye işlenir); lifsiz tam kutu (kiriş fc' 25–40) 783 820 800 yalnız ek kol. "N&C ile aynı 784 M havuz" denmez.
- Donatı (çap, adet) tasarımdan türetilir.

## 4. Koşu protokolü [S §11, §11.1]
- Yöntemler: YAKO / BTO / ATO; lifsiz ve lifli; ABC kutusu yok; BTO ve ATO **tüm-boyut** (tek-boyut PCR-12 kullanılmaz). ATO/BTO tek-boyut sorusu (W-3) IA'dadır; çıkarsa Ö3 ana serisi etkilenmez, ek kol olur.
- 30 bağımsız koşu; **10 000 FE üst sınırdır** (düzleşme/"yeterli"/"optimum" iddiası yok); YAKO 20k/30k kontrol noktası (n = 10) ile BTO/ATO 10k (n = 30) **aynı panelde verilmez**.
- Aynı bütçede rastgele arama tabanı (cross-check, rakip değil).
- Mann–Whitney U + Holm düzeltmesi; algoritmalar ve senaryolar arası aynı MaxFE, kesit havuzu ve ceza (AGENTS kural 8 güncel hâli).
- Her koşu kaydı: program sürümü (derleme tarihi, SHA-256), ETABS sürümü, koşu günlüğü. **[P, v0.2, İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir] Günlük alan listesi (önceden yazılı; Ö2 günlüğü 2B'ye özgüdür, Ö3 için genişletildi; `Ex3Runner` bu alanları yazar):** koşu/tohum, yöntem, senaryo (lifsiz/lifli, fiyat, fR ölçeği), FE sayacı, anlık en iyi uygun maliyet (geçmiş), x vektörü (12 + lifli 4), uygunluk bayrağı (T = 0), kısıt başına en büyük normalize g (g1-g10), **baskın kısıt kimliği** (en büyük g'li kısıt, **g8 hariç**: g8 = D/C − 1 − 1e−6 tasarım gereği ≈ −1e−6; g8 yalnız > 1e−3 ihlalde aday; tüm FE ve yalnız uygun FE için ayrı sayım; dondurma öncesi tarihli tanım, 2026-11-22), **en iyi UYGUN tasarım x'i ve kısıt vektörü** (`bestFeasible_*`; V3 ETABS yeniden analizi buna uygulanır), **sway özeti** (sway sınıflı FE, Q eşik bandı FE, QmaxSeen), **FE hata sayacı**, kiriş/kolon rüzgâr-bağlayıcı ayrı, **rüzgâr-bağlayıcı bayrağı** (rüzgârlı kombinasyon herhangi bir kiriş/kolon zarfını belirliyor mu), **lif = 0 bayrağı**, FE başına süre, program/DLL SHA-256, ETABS sürümü ('kullanılmadı'). Pilot çıkış kriterleri (§6) bu alanlardan türetilir.
- Kampanya sonrası kural eklenmez; kutu genişletme ancak yeni, etiketli seri olarak yapılır.

## 5. Ölçütler ve raporlanacaklar
1. [S] Lifli senaryoda **lif = 0 koşu oranı** (kaç koşuda her iki kiriş grubunda lif = 0) raporlanır (Ö1 Faz 3c referansı: 173/180; Ö3'te gravite/sehim ve Av,min belirleyici olabilir). Lif yalnız pozitifse ve kaç koşuda pozitif olduğu yazılarak betimsel anılır.
2. [S] Yasak: "lif ekonomik/pahalı", "lifli ≥ lifsiz", "optimum", "MaxFE yeterli", algoritma üstünlüğü, "N&C ile aynı yük yolu/problem", N&C maliyet kıyası, USD ↔ TL kıyası (spec üst yasaklar listesi geçerlidir).
3. [S] Pilot raporu: rüzgârlı kombinasyonların hiçbir eleman için bağlayıcı olup olmadığı (ölçülmeden "sonucu etkilemez" denmez); kiriş eksenel çekme oranı (≤ %2 ise "ihmal edilebilir" etiketi, aksi hâlde AF kuralı kampanyaya girer); üst kat ötelenme eşiği.
4. [P, v0.2, İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir] **Birincil ölçü ve tahmin edilen nicelik:** koşu başına **en iyi uygun** (tüm kısıtları sağlayan) amaç değeri (TL; Excel formülüyle üretilen maliyetle ≤ %0,5 uyum, spec §10 V5). Tahmin edilen nicelik: aynı bütçede (10 000 FE üst sınır) bir yöntemin en iyi uygun maliyetinin koşular arası dağılımı; kampanya tek bir tasarım optimumu iddiası değildir. **Uygun çözüm bulamayan koşu +∞ (sağdan sansürlü) olarak sıralanır;** medyan ve Mann-Whitney U sıralara göre hesaplanır; ortalama ve std. sapma yalnız uygun koşulardan, n belirtilerek yazılır; En iyi / Kötü / medyan; uygunsuz koşu sayısı her hücrede verilir (koşu birincil istatistikten çıkarılmaz).
5. [P, v0.2, İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir] **Hipotez durumu:** yönlü hipotez yoktur (lif lehine/aleyhine); betimsel ve tahmin amaçlıdır. **Holm ailesi (önceden tanımlı) = 3 test (yöntem başına lifli-lifsiz: YAKO, BTO, ATO);** yöntemler arası çapraz teyit betimseldir, p-değeri ana tabloda verilmez (AGENTS kural 8); ek materyal duyarlılıkları aile dışı betimseldir. Lifli senaryoda **lif = 0 olan koşularda lifli tasarım lifsizle aynıdır:** lifli-lifsiz karşılaştırmasında bağlar (eşit değerler) raporlanır, lif = 0 oranı her hücrede verilir; oran yüksekse lifli-lifsiz testinin anlamsız olacağı önceden yazılıdır (post-hoc değildir). Yorum 'bu fiyat ve bu fR/doz tablosu altında' biçiminde sınırlanır.
6. [S] Fiyat/fR duyarlılığı ek materyalde: 90 → 0 TL/kg (5–6 nokta), başa-baş eğrisi, zorunlu-lif kolu (doz ≥ alt sınır).

## 6. Pilot ve çıkış kuralları [S §11, §11.1 madde 4, §18 WP-7/8]
- Sıra: kutu fizibilitesi testi (WP-7, FEM; 2 000 rastgele nokta, 4 kesin nokta) → pilot 100 FE (günlük + SHA + süre) → IA'ya tek sayfa → kampanya.
- **Fizibilite karar kuralı (önceden):** kutuda uygun çözüm bulunursa kutu korunur ve pilot başlar; tavan noktasında dahi uygun çözüm yoksa çıkış kuralı 4(a) işler. Beklenen risk: talep ≈ 1,7–2,3 × N&C B1 kapasitesi (spec §3 elle, ÇIKARIM).
- **Çıkış kuralı (ön kayıt):** (a) kutu fizibilitesi yoksa veya (b) toplam süre 6 haftayı aşıyorsa (kod + V1/V2-a + pilot + kampanya; IA onayından itibaren; pilotla güncellenir) Ö3 makaleden **ek materyale** taşınır; post-hoc kutu genişletme yok (yalnız yeni, etiketli seri).
- Kutu tavanı/tabanına yapışma pilotta raporlanır (kural değiştirmez).
- Pilot çıkış kriterleri: kutu içi uygun çözüm bulundu mu; kenara yapışma; rüzgâr bağlayıcı mı; kiriş eksenel çekme oranı; üst kat ötelenme eşiği; FE başına süre (kampanya zamanlaması için).
- [P, v0.2, İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir] **Süre sayacı:** başlangıç = IA'nın spec v0.4 onay tarihi, **2026-11-22**; takvim süresi, IA bekleme günleri **düşülmez** (düşmek keyfi), bekleme günleri ayrı raporlanır. Ölçen: Claude Code (HANDOFF kayıtları); karar tarihi: pilot sonrası ilk IA bilgilendirmesi; kural dondurmada 'kalan tahmini süre' (pilotun FE başına süresinden) kayda alınır. Spec §9 süre öngörüsü kanıtsızdır; pilotla güncellenir.

## 7. Duyarlılıklar (ek materyal; ana seri değil) [S §11.1 madde 2]
W × {0,5; 1,0; 1,5}; EDB rüzgâr vektörü (Wx 56,10; Wy 67,29 kN); net basınç; D ± %10 ve birim ağırlık (25 ↔ 23,563 kN/m³); D-9 seçenek B ve tezin yük yolu (tek taraflı, %75); diyaframsız varyant; ACI Tablo 5.3.1 W = 1,0 varyantı; ±W; EI ± %5 (PCR-27 ertelenmiş, program değişikliği gerektirir); lifsiz tam kutu (kiriş fc' 25–40); fiyat taraması. Her sonuç `05_Drafts/SUPPLEMENTARY_INDEX.md`'ye eklenir. Sınırlayıcı kısıt veya en iyi tasarımın değişip değişmediği raporlanır; "etkilemez" iddiası ölçümsüz yapılmaz.

## 8. Doğrulama kapıları (bulgu yazımından önce) [S §10; AGENTS kural 1]
V0a–V0d (yapıldı: tez EDB'si salt okuma) → birim testleri + Ex2/Ö1 ikili SHA regresyonu → V1 → V2-a (GetActiveDOF altısı True; kuvvet FEM ↔ ETABS ≤ %0,1; D/C; Av/As; kat kesmesi; yük vektörü FEM = ETABS) → pilot → kampanya → V3 (etiketler: PROGRAM / ETABS-DOĞRUDAN / ETABS-LİF-KATKISIZ / ETABS-EŞLEMELİ / UYGULAMA-BAĞIMSIZ) → V5 formüllü Excel → sonuç sonrası hakem turu (iç + dış) → IA onayı (AGENTS kural 10). S2 (SFRC deney kıyası) Ö1/Ö2 ile ortak açık iştir.

## 9. Önceden bilinen sınırlamalar (makalede beyan) [S §12]
Yük yolu tezin ETABS modelinin yorumudur, N&C ile aynı olduğu doğrulanamadı; N&C Küba standardı + SAP2000 + E = 220 GPa farkı; N&C problemi bire bir yeniden üretilmedi; lif katkısı ETABS'te yok; ACI uygunluğu iddiası yok; kaynaktan sapmalar: (i) g9 raporlanır; (ii) kiriş fc' ana seride {30, 40}; (iii) ±W ek kapsam; (iv) desenli yük ve ACI'ye özgü kısıtlar; (v) ön tasarım ve ABC kutusu yok; **(vi) kiriş etkin d iki sıralı düzende sıra ağırlık merkezinden (Ö2'de sabit h − 60); (vii) rijitlik rejimi iki rejimli (O-1; Ö2 doğrulaması kapsamaz); (viii) sway katta M = M_ns + δs·M_s, M_s = rüzgâr terimi, gravite kombinasyonlarında M_s = 0, Q = 0,05 eşiği süreksizdir (spec §12 viii; eski 'tüm moment × δs' kuralı kaldırıldı); (ix) g10 sınırları (sabit 60 mm bar merkezi, düğüm çakışması modellenmez); (x) g5 tanımı B (Ö2 ile aynı; 'kesme deformasyonsuz' değil).** Prereg ile spec çelişirse spec geçerli; makale beyan listesi spec §12'den türetilir. Tez bulgusu (DOF kısıtı, orta kirişte tek taraflı yük) makalede yalnız olgusal ve yöntem düzeyinde yazılır; "tezin modeli hatalıdır" cümlesi yazılmaz.

## 10. Dondurma öncesi kayıt ve açık alanlar
| Alan | Değer |
|---|---|
| Kural dondurma tarihi | **AÇIK** (pilot başlangıcında yazılır) |
| Program sürümü (Ex3 derleme tarihi, SHA-256) | AÇIK (kod yazıldı ve birim testleri geçti; **kampanya ikilisi dondurulmadı**; SHA'lar `Ex3_DESIGN_NOTE.md` §6 kaydı, dondurma pilotta) |
| ETABS sürümü | AÇIK (V0 okumaları ETABS 22.6.0; V2-a'da yeniden kaydedilir) |
| Rastgele tohum kuralı | [P] Ö2 ile aynı (`--seed0`); pilotta sabitlenir. Lifli ve lifsiz farklı boyutta olduğundan **eşli tasarım/ortak rastgele sayı YOK**: 'aynı tohum' eşleme anlamına gelmez; eşlemesiz Mann–Whitney U doğrudur |
| **Dondurulacak içerik (tanım, 2026-11-22)** | (a) ikili SHA-256 kümesi: Ex3Model.dll, Ex3Runner.exe, FemCore/RcCore/FemRcModel/Ex2Model.dll, MathNet.Numerics.dll (`VersionLine` hepsini yazar); (b) spec ve prereg sürüm numaraları; (c) tohum kuralı (`--seed0`, koşu = seed0 + n); (d) birim fiyat kümesi (`PriceSet`, `RcCore.dll` içinde) ve `FibreTable` verisi (`FemRcModel.dll` içinde) = (a)'daki SHA'larla kapsanır; (e) komut satırı seçenekleri (`OneDimMove`, swayRule, qclass, regime, bothSigns, g9; günlük başlığına yazılır) |
| Rastgele arama tabanı | **Kodlandı** (`Ex3Runner --method RAND`; aynı `FeBudget`, aynı sınırlar, tek tohumlu `System.Random`); dondurma SHA'sına dahil; kampanya koşulur (cross-check, rakip değil) |
| [P] maddeleri (§5.4, §5.5, §6 sayaç, §4 günlük) | v0.2'de çalışma kararı (İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir); IA onayı yerine geçmez |
| Birim ağırlık | 25 kN/m³ (kapalı) |
| Hâlâ bekleyen (spec §17) | W-2 lif fiyatı, W-3 BTO/ATO tek-boyut, W-4 yazar adı/D1–D8, W-5 PCR-28/29a, W-6 PCR-27, W-7 ST soruları (**W-8 KAPANDI**: A58, A59, A65-A67; spec §17, 2026-11-22 tutarsızlık düzeltmesi) |

**Değişiklik kaydı (dondurma öncesi, tarihli):**
| Tarih | Madde | Değişiklik | Gerekçe | Onay |
|---|---|---|---|---|
| 2026-11-22 | tümü | v0.1 ilk yazım (spec v0.4'ten türetme) | WP-0 | IA onayı bekler ([P] maddeleri) |
| 2026-11-22 | §2 (madde 11-14), §4 günlük, §5.4, §5.5, §6 sayaç, §10 | v0.2: [P] maddeleri çalışma kararı; rijitlik rejimi (O-1), rüzgâr uygulama noktası (O-2), rijit uç yok (O-3), g10; sansürlü koşu +∞, Holm ailesi = 3 test, lif = 0 bağları, sayaç başlangıcı 2026-11-22, günlük alanları | iç Critic (`Review_Round_Ex3_O123_ic.md`) + dış hakem (`_dis.md`) ortak kararı; IA'nın kalıcı otomatik-mod talimatı | İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir (IA onayı yerine geçmez) |

## 11. TASLAK — IA onayı bekler (tolerans tablosu) [PCR-30 EK-1; kural dondurma YOK]
Durum: **taslak öneri; dondurulmuş kural değildir; §2–§10 ve kampanya ikilisi bu bölümle değişmez.** IA onaylamadan Ö3 kampanya/pilot koduna girmez; onaylanırsa bayrak ayrı PCR ile kodlanır (bayrak kapalı = Ex3Model.dll 0379101b… ile bit-bit aynı; ≥ 3 tohum, `--dop 1`) ve tablo koşudan ÖNCE dondurulur (değer tek seferde, kapıyı geçmek için sonradan büyütülmez; başarısızlık "başarısız" ilan edilir).
| Kısıt (kapı) | Biçim | tol | Kanıt gücü | Çevrimdışı etki (kayıtlı fizibilite havuzu, 2026-11-23) |
|---|---|---|---|---|
| Kolon P-M D/C (CD2, g1) | D/C × (1+tol) ≤ 1 | **0,07** | ZAYIF (Ö3'te mid ve mid_sdcD = aynı geometri; en kötü sapma %6,4; Ö1'de gerekmez) | uygun nokta 608→597 / 592→589 / 592→581; en ucuz uygun nokta değişmez; tavan T = 0 korunur |
| Kiriş Av/s (B2 gravite, g4 aralık) | gerekli Av/s × (1+tol) | **0,075** | ORTA-ZAYIF (Ö1 0,930–1,000, Ö3 0,941–1,000 bandı; Ö3 min tasarımında Av,min KURAL farkı çarpanla kapanmaz) | havuzda etkisiz (tüm uygun noktalarda aralık Smax'ta); maliyet ve uygunluk değişmez |
| Kiriş gerekli As / B1, B1b | **tolerans YOK** | — | Tutarsız (B1b 1,00–3,64; neden bilinmiyor) | duyarlılık (öneri değil): alt As +%30–34 ⇒ en ucuz kayıtlı nokta +%2,5–2,8 |
| SCWB, JT | Ö3'te uygulanmaz | — | SDC = A (SCWB yok), OAPI kısıtı; JT ETABS yok | — |
Başarı ölçütü (öneri; ön kayıt onayıyla): hold-out V3 (kampanya optimumları; ≈ 4 dk/tasarım) tasarımlarında CD2 ve B2 kapılarının ≥ 4/5'i GEÇTİ; aksi hâlde tolerans başarısız ilan edilir, tol büyütülüp tekrar denenmez (yeniden denenirse "post-hoc" etiketlenir). Lifli kol: ETABS lif katkısını okumaz; aynı tol lifsiz/lifli kollara uygulanır (eşit koşul), lifli tasarımın ETABS kanıtı "lifsiz-eşdeğer" kalır. Dil: "ETABS V3 sapmalarına dayalı, kısıt-bazlı ampirik tolerans"; "ETABS uyumu sağlandı / sorunlar çözüldü" YASAK; B1/B1b açık sınırlama. Kaynak: `PROGRAM_CHANGE_REQUESTS.md` PCR-30 + EK-1; `04_Results/ex3/pcr30/PCR30_ex3_offline_report.md`.
