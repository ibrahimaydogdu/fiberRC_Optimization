# Ö3 V2e raporu: ucuz ETABS teşhisleri, PCR-Ö3-T2 taslağı, desen kümesi, ERRATA, N2 planı (2026-11-23)

**Etiket:** İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. Girdi: `Review_Round_Ex3_V2d_ic.md`, `_dis.md`, `04_Results/ex3/v2d/*`. **Bu tur teşhistir: "doğrulandı" denmez, "kurallar donduruldu" denmez, hiçbir sayı makale bulgusudur denmez.** Etiketler: **ETABS-DOĞRUDAN** (ETABS çıktısı, ham CSV/günlük var), **HESAP** (betik formülü ETABS çıktısına karşı; ETABS'te sınanan kısım yalnız çıktı), **ÇIKARIM** (benim hesabım/yorumum, ETABS'te sınanmadı), **AÇIK** (neden bilinmiyor). Kurallar: git yok; `Sources/` ve donmuş dosyalar (GATES_FROZEN/V3/V4, FemCore/RcCore/FemRcModel/Ex2Model, Ex3Model/Ex3ModelJ/Ex3ModelT kaynakları ve DLL'leri, phase2/phase3_bin) DEĞİŞMEDİ; yeni dosyalar/ayrı kopyalar. Aynı anda tek ETABS örneği (seri zincir).

## 0. Özet (kapı/madde bazlı)

| Madde | Sonuç | Etiket |
|---|---|---|
| (a) PatLLF taraması (n1) | Alt yüz As: PatLLF 0, 0,25, 0,35, 0,4'te aynı (G01 E21 696,8 mm²); 0,5'te 750,8; 0,75'te 970,4; 1,0'da 1 200,2. Üst yüz, kesme Av/s değişmez. Değişim kombinasyondaki canlı yük desenleri ve kirişe bağlı (G05 E21 ve G11 E21 hiç değişmez: 304,2; 273,0) | ETABS-DOĞRUDAN |
| (b) ETABS'in tasarımda kullandığı kombinasyonlar | StartDesign öncesi ve sonrası 23 kombinasyon (kullanıcı tanımı); **ETABS ek kombinasyon eklemiyor**; kontrol eden kombinasyon adı her satırda seçilen kombinasyonun kendisi. P75'te 970,4 sabit değeri **tek bir kombinasyondan gelmiyor**: G01, G10, G15 (floor-1/2 farklı desenler) aynı 970,4'ü veriyor; mekanizma **AÇIK** (adı konmuş bir kombinasyon yok) | ETABS-DOĞRUDAN (ad/sayı); mekanizma AÇIK |
| (c) Kesme: d ve Vu kesiti | d = h − girilen örtü (50/60/70 mm denendi); Vu = uç istasyon (yüz; x = 0 ve L), d'ye indirilmez; fyt = min(girilen fy; 413,685 MPa); Vc = 0,1661√f'c b d; formül ETABS Av/s'ini yeniden üretir: n1 koşularında hata **≤ 1,3e-5** (ETABS çıktısı yuvarlaması), V2d ham CSV'lerinde 8 tasarımda ≤ 2,3e-6. Hipotez "d ≈ h − 66…68" **çürütüldü** | ETABS-DOĞRUDAN + HESAP |
| (d) Kolon C2/kat 2 (CD2/CD2b) | ETABS tasarım momentini δns ile büyütüyor (E17: ×1,0604, E15: ×1,0555; HESAP aynı), narinlik muafiyeti yok; program ACI muafiyetini uyguluyor (δ = 1,000). Muafiyet kaldırılınca mid/n1'de oran < 0,95 satırı 14 → 0 ve 11 → 0; kritik satır program/ETABS 0,993 → 1,065/1,051 (muhafazakâr) | ETABS-DOĞRUDAN + HESAP (FEM) |
| Desen kümesi (ACI 6.4.2, 6.4.3.3) | Program zarfı ACI 6.4.2 ailesini (diğer kat tam yüklü) kapsıyor (min oran 1,000); diğer kat yüksüz (6.4.1) varyantında M3(+) %0,7–1,6 açık; 2^8 sınırı 0,963–0,970 | FEM, ETABS yok |
| PCR-Ö3-T2 | d bağlama YAPILMADI (teşhis d'yi doğrulamadı); ph/8 ayrı bayrak ayrı kopyada kodlandı (175/175 test; ph/8 açık = T1 bit-bit 20/20 dosya) | PROGRAM |
| ERRATA, N2 planı | `04_Results/ex3/v2d/V2D_ERRATA.md` (16 madde), `N2_PLAN.md` | belge |

## 1. Araç ve kayıt

| Öğe | SHA-256 / sürüm |
|---|---|
| ETABS | `ETABS.exe` 22.6.0.4035 `e672b6a1d375c5053dc840f73cd0894bcd1ead48e8bbe541225353aef51ebe3a`; `ETABSv1.dll` 2.8.0.0 `1c7ade5f…d302d1e63` (günlüklerde tam) |
| Kod (analiz/tasarım): `Ex3Model.dll` (J + T1; **değişmedi**) | `8ddbb86216b210d6129d5bef18ce81b9fa97f0b6febc70656de1df42dc52dfd9` |
| `EtabsEx3Df.exe` (V2d aracı `EtabsEx3De`'nin yeni kopyası; `--mode t2diag`, `Df.vb`; EtabsEx3De DEĞİŞMEDİ) | `bin/Release`: `58e4da7e…159bd` (PatLLF/örtü koşuları); `bin/v2e2`: `6041edf4…c60fd` (+`--fy`); `bin/v2e3`: `18ac215b…d2d5` (+kolon tablo etiket eşlemesi) |
| `Ex3PatAci.exe` (desen aileleri; FEM) | `afd5cd90…7bd5` |
| `Ex3ModelT2` DLL (ph/8 bayrağı; ayrı kopya) | `f4f8ab4cf015a9b1f36664a5a87d45c9fc85fe2f2820bb9c1d414c5a7fc44e58` |
| `Ex3DumpT2.exe` (regresyon) | `1fd0cefb…04f4` |

ETABS koşuları (hepsi G oturumu, SDC 1, aynı kurulum kodu `DcSession` kopyası): `etabs/n1_PL{0,025,035,04,05,075,1}`, `etabs/n1_cov{50,60,70}`, `etabs/n1_fy{400,500}`, `etabs/mid_PL0`, `etabs/mid_colE17G01`, `etabs/mid_colE15G11`, `etabs/n1_colE13G10`, `etabs/colB_*` (tablo dökümlü tekrar). Tasarım: **n1 ve mid** (n1: V2d'de kullanılmış; "hold-out" zaten bir kez kullanıldı; n2/n5…n9 ETABS'te çalıştırılmadı ve ayar için kullanılmadı). Ham: `diag_beams_*.csv`, `stdout.txt`. Tablolar: `V2E_TABLES.md` (betik `03_Code_Execution/tools/v2e_analyze.py`).

## 2. (a) PatLLF taraması ve (b) kombinasyon listesi (ETABS-DOĞRUDAN)

Tablo (n1, alt yüz gerekli As, mm²; satır içi en büyük istasyon değeri): `V2E_TABLES.md` §A. Özet:

| PatLLF | G01 E21 | G02 E21 | G10 E21 | G05 E21 | G11 E21 | G01 E27 | G05 E27 |
|---|---|---|---|---|---|---|---|
| 0 / 0,25 / 0,35 / 0,4 | 696,8 | 513,1 | 764,4 | 304,2 | 273,0 | 452,2 | 347,9 |
| 0,5 | 750,8 | 540,2 | 764,4 | 304,2 | 273,0 | 501,0 | 356,3 |
| 0,75 | 970,4 | 644,5 | 970,4 | 304,2 | 273,0 | 651,7 | 427,9 |
| 1,0 | 1 200,2 | 750,8 | 1 200,2 | 304,2 | 273,0 | 809,3 | 501,0 |

Gözlemler: (i) eşik: PatLLF ≤ 0,4 hiçbir etkisi yok (P00 ile birebir aynı), 0,5'ten itibaren artıyor (0,4 ile 0,5 arasında basamak; ince tarama yapılmadı); (ii) yalnız **alt yüz** (açıklık ortası) etkileniyor; üst yüz ve Av/s etkilenmiyor; (iii) aynı kirişte (E27) G02, G03, G05, G10, G11 gibi farklı kombinasyonlar **aynı** değeri veriyor (0,75: 427,9; 1,0: 501,0) → kombinasyondan bağımsız taban; E21'de G05 ve G11 hiç artmıyor (kirişi yükleyen canlı yük deseni bulunmayan kombinasyonlar: ÇIKARIM); (iv) bir kombinasyonun PatLLF = p'deki değeri başka bir kombinasyonun daha büyük p'deki değeriyle çakışıyor (G01 0,5: 750,8 = G02 1,0: 750,8): değerler bir ölçek basamağı kümesine oturuyor (mekanizma **AÇIK**); (v) ETABS StartDesign öncesi/sonrası 23 kombinasyon (kullanıcı dışı 0), `BotCombo` = seçili kombinasyon, "ek kombinasyonları kapatma" denemesi (state 1) boş küme için trivial: **ETABS'in P75'teki artışı adı konmuş bir kombinasyondan gelmiyor**. "Çift sayım" yazılmaz (yasak liste); PatLLF'in bu elle tanımlı canlı-desen kombinasyonlarında neden etkili olduğu CFD kılavuzunda yok (V2D_REPORT §3 aynı).

**Sonuç (kapı/iddia):** P75 farkının nedeni bu turda çözülmedi. Yeni kesin bilgi: eşik (0,4–0,5), yalnız alt yüz, adı konmuş kombinasyon yok, artış PatLLF ile büyür. Program P75'te ETABS varsayılanında alt yüzde yetersizdir (V2d: ≤ %34); düzeltme için yeni DLL gerekmez, **raporlama + nihai tasarımda `max(program, ETABS)`** (dış hakem). PatLLF = 0 (P00) birincil kalır; "ETABS varsayılanı yanlış/çift sayım" denmez.

## 3. (c) ETABS kesme tasarımı: d, Vu kesiti, sabitler (ETABS-DOĞRUDAN + HESAP)

- **Vu kesiti:** ETABS Av/s satırları x = 0 ve x = L (eleman uçları; `SetEndLengthOffset` 0, yani yüz = düğüm) istasyonunda; bu uçlarda ETABS kuvvet çıktısı V2 (ör. n1 E21 G01: 104,858 / 128,192 kN) formülle birebir eşleşiyor. d uzaklığına indirgeme yok.
- **d:** örtü girişi 50/60/70 mm iken formül d = 400/390/380 mm ile ETABS Av/s'ini yeniden üretiyor (n istasyon 7/9/8; maks göreli hata 1,2e-5, 1,2e-5, 1,1e-5): **d = h − girilen örtü** (h = 450). V2d'deki "iç aks B2" fark nedeni **d değil**; iç hakemin d ≈ h − 66…68 çıkarımı (Vc katsayısı 0,17 ve fyt 420 varsayımıyla) çürütüldü.
- **fyt:** girilen fy 400, 420, 500 MPa için ETABS'in ima ettiği fyt = 400,00; 413,69; 413,69 MPa → **fyt = min(girilen fy; 413,685 MPa = 60 ksi)**. (HESAP: formül `fyt = min(fy; 413,685)` ile hata ≤ 1,2e-5; fy = 400 satırı ayrıca 400,00'ü verdi.)
- **Vc:** ETABS Vc = 2√f'c(psi) dönüşümüyle ≈ 0,1661·√f'c(MPa) b d (ACI SI değeri 0,17).
- **B2 ayrıştırması (HESAP, 9 tasarım, Av,min üstü satırlar, V2d ham CSV):** ACI sabitli (0,17; 420) "ETABS-biçimli" formül / ETABS Av/s = **0,926–0,966**; ETABS sabitleriyle (0,1661; 413,685) = **1,000000–1,000002** (n1, mid, n2, n5, n6, n7, n9, ort). Yani V2d B2 KALDI'sı (8/9) **ACI sabitleri ile ETABS'in sabitleri arasındaki farktır** (büyüklük sırası: Vc %2,3, fyt %1,5; birlikte Av/s'te %3,4–7,4); program formülünde d hatası yok.
- **Ek ÇIKARIM (AÇIK, kodlanmadı):** programın gerçek tasarımı Vu'yu ACI 9.4.3.2'ye göre **d uzaklığında** alıyor (`BeamShear3D.DemandAtD`), ETABS uç istasyonda; V2d aracındaki "program Av/s (ETABS-biçimli)" sütunu uç Vu ile hesaplandığı için bu farkı **içermez**. E21 G01 için elle: uç Vu 128,2 kN; programın grup Vu(d) = 124,9 kN (%2,6 düşük); programın gerçek Av/s'i ETABS'ten ≈ %9 düşük olabilir (0,462 / 0,510; farklı satırlar olabilir). Bu fark bir sonraki V3'te program tasarımıyla ETABS'in karşılaştırılmasını etkiler: PCR T2-1b (IA kararı).

**Sonuç:** T2'de d düzeltmesi **gerekmiyor ve yapılmadı**. B2 kapısı V5'te iki sütunla (ACI sabitli program, ETABS sabitli program) raporlanır; programa ETABS sabiti konmaz (ACI'den sapma).

## 4. Desen kümesi: ACI 318M-14 6.4.2 ve 6.4.3.3 (PDF) ve karşılaştırma (FEM; ETABS yok)

**Kaynak (madde metni bulundu; `Evidence/DesignGuides/ACI 318M_14.pdf`, SHA-256 `d2b49f8827a32fa5979a566ee3d5428d607966cb32c22b264972f152916d037d`; PDF s. 71, basılı s. 69):**

| Madde | Alıntı (≤ 25 kelime) |
|---|---|
| 6.4.2 | "For one-way slabs and beams, it shall be permitted to assume (a) and (b)": "(a) Maximum positive Mu near midspan occurs with factored L on the span and on alternate spans" |
| 6.4.2(b) | "Maximum negative Mu at a support occurs with factored L on adjacent spans only" |
| 6.4.3.2 | "If L is variable and does not exceed 0.75D, … maximum Mu at all sections occurs with factored L applied simultaneously to all panels" |
| 6.4.3.3(a) | "Maximum positive Mu near midspan of panel occurs with 75 percent of factored L on the panel and alternate panels" |
| 6.4.3.3(b) | "Maximum negative Mu at a support occurs with 75 percent of factored L on adjacent panels only" |
| 6.4.1 | "it shall be permitted to assume that live load is applied only to the level under consideration" |

**Yöntem (YORUM; hakemle doğrulanmadı):** `Ex3PatAci` (T DLL, salt-okunur) panel yük desenlerinin doğrusal süperpozisyonuyla (1,2 D + 1,6 L × QP desen kuvveti; 24 kiriş × istasyon) üç aile ve tüm-desen sınırı kurar: **F642** (6.4.2: her hat ve açıklık için açıklık + alternatif açıklıklar, her mesnet için bitişik açıklıklar; panel = açıklığa bitişik paneller; 60 desen), **F6433** (6.4.3.3: panel + damalı alternatif paneller %75, mesnet düğümü bitişik paneller %75, + 6.4.3 alt sınır tüm paneller %100; 28 desen), **ALL** (2^8). Her aile iki varyantta: dd (diğer kat yüksüz, 6.4.1) ve df (diğer kat tam yüklü, programın kombinasyonları gibi). Tablo: `patterns/PATTERN_TABLE.md` (10 tasarım); özet (min oran, 24 kiriş):

| Bileşen | program/F642 dd | program/F642 df | program/F6433 dd | program/F6433 df | program/ALL |
|---|---|---|---|---|---|
| M3(+) | 0,984–0,993 | **1,000** | 1,017–1,024 | 1,004–1,006 | 0,963–0,970 |
| M3(−) | 1,000–1,002 | 1,000 | 1,000–1,002 | 1,000–1,001 | 0,993–1,000 |
| V2 | 1,000 | 1,000 | 1,000 | 1,000 | 0,997–1,000 |
| T | 0,916–1,000 | 1,000–1,006 | 1,017–1,082 | 1,016–1,025 | 0,581–0,667 |

**Okuma:** (i) Program kombinasyon zarfı ACI 6.4.2 ailesini (df) **kapsıyor** (min oran 1,000): program kümesi, diğer kat tam yüklüyken 6.4.2 (a)(b) desenleriyle özdeş zarf veriyor; 6.4.3.3 (%75) ailesinden büyük. (ii) 6.4.1 (diğer kat yüksüz) varyantında program M3(+) bakımından %0,7–1,6 eksik (en kötü ort 0,984) ve T için en çok %8,4 eksik (n1 0,916): **bu açık YORUMA bağlıdır** (6.4.1 "permitted"; programın df seçimi muhafazakâr kabul edilebilir ama M3(+)'ta dd daha büyük çıkıyor). (iii) 2^8 tüm-desen sınırı ACI'nin istediğinden katı: program/ALL M3(+) 0,963–0,970, T 0,58–0,67; ALL ≈ F642df (oran 0,963–0,970 aynı) olduğundan 2^8 sınırı ile 6.4.2 ailesi arasındaki fark sıfıra yakın (F642df/ALL = program/ALL); F6433df/ALL ≤ 0,92. (iv) Burulma: ACI'de burulma için desen tanımı yok (T "6.4.2 ailesi"nin bir türevidir, ACI kapsamı değil).
**Sınırlama:** (1) "ACI 6.4.2 eşdeğerliği" ifadesi panel↔açıklık eşlemesi benim YORUMUMdur; 3B çerçevede kirişin iki yanında panel olduğundan ACI'nin tek yönlü hat tanımı doğrudan uygulanmaz. (2) V2d'deki "ACI 6.4.3.2" atfı yanlıştı (`V2D_ERRATA.md` #2). (3) ETABS tarafı bu aileye karşı sınanmadı.

**"FEM'de tüm-desen (2^8) üst sınırını kullan" seçeneği: maliyet/kısıt etkisi, TASLAK (kodlama YOK):**
- Kapsam: gravite kombinasyonları 23 → 256 sanal kombinasyon (8 desen × 2 durum; doğrusal süperpozisyon; FEM çözümü 8 desen + SW/G için aynı kalır; yalnız birleştirme ve kiriş/kolon tasarım döngüleri ~11× uzar). Optimizasyon FE süresi üzerindeki etkisi **ölçülmedi** (kod yok): ÇIKARIM: kolon P-M-M kontrolü ve kiriş istasyon döngüsü kombinasyon sayısıyla orantılı; yavaşlama bu bileşenlerin payına bağlı.
- Kısıt/maliyet etkisi (ÇIKARIM, `Ex3PatAci` oranlarından): M3(+) alt yüz As ≤ ≈ %3,5–3,9 artar (1/0,963–1/0,970); M3(−), V2 ≤ %0,7; **T**: Tu zarfı program/ALL = 0,58–0,67 → birçok kiriş φTth eşiğini aşar. 10 tasarım sayımı (G+W zarfına tüm-desen T eklenince burulma gerekli kiriş sayısı): mid 8 → 8, min 18 → 18, ort 0, big 0, n1 0, n2 0, n5 0, n6 8 → 8, **n7 4 → 8**, n9 4 → 4 (n9 ALL/φTth en çok 0,984; n7 1,010). Yani bu 10 tasarımda tek tasarımın (n7) burulma kümesi büyür; grup tasarımı At/s, Al'yi Tu grup zarfından aldığı için maliyet etkisi bu örneklemde küçük kalır (mid At/s talebi 0,104 < Atmin 0,125: minimum belirleyici).
- ETABS karşılaştırması: ETABS tarafında 256 kombinasyon tanımlanmalı (koşu süresi ↑) ya da kapı "program ≥ ETABS her yüzde" biçiminde yazılmalı. P00/P75 farkı bununla kapanmaz (P75'te +%34 mekanizması AÇIK).
- Öneri: tüm-desen yerine **F642 ailesi + diğer kat yüksüz (dd) varyantı** programa eklemek 0,984 açığı kapatır; ama dış hakem tüm-desen üst sınırını önermişti: karar IA + hakemde. Bu bölüm IA onayı yoktur, kampanyada kullanılmaz.

## 5. (d) C2 grubu 2. kat kolon: ETABS girdileri ↔ program (CD2/CD2b)

Seçilen satırlar (mid G; V2d'de CD2'yi bozan 14 satır tümü C2/kat 2 idi): **E17 G01** (V2d'deki en düşük program/ETABS oranı 0,939), **E15 G11** (mid ETABS kritik satırı) ve n1 E13 G10 (n1 ETABS kritik satırı). ETABS-DOĞRUDAN çıktı: `etabs/colC_*` (tablo: "Concrete Column PMM Envelope", "Overwrites", "Design Summary"), program ara değerleri `PROG-COL-DBG` satırları.

| Satır | FEM yüz kuvveti P / M (kN, kN·m) | ETABS tasarım momenti (PMM Envelope) | ETABS/FEM moment | ETABS D/C | program D/C | program D/C, muafiyetsiz δns |
|---|---|---|---|---|---|---|
| mid E17 G01 (alt uç) | 162,32 / M2 35,002, M3 0 | MMinor 37,1176; MMajor 4,1724 (= P·e_min·δ) | **1,0604** | 0,47658 | 0,4476 (δ = 1,000) | 0,4874 |
| mid E15 G11 (alt uç) | 149,68 / M3 55,267, M2 0 | MMajor 58,334; MMinor 3,8295 | **1,0555** | 0,83036 | 0,8247 (δ = 1,000) | 0,8846 |
| n1 E13 G10 (alt uç) | 149,94 / M3 57,606 | MMajor 60,2304; MMinor 3,9872 | 1,0456 | 0,83823 | 0,8320 | 0,8807 |

**Neden (ETABS-DOĞRUDAN + HESAP):** (i) ETABS uç kuvvetleri FEM ile aynı (P, V, M ≤ 5 hane; V2d COMBO-FE4 ile tutarlı); (ii) ETABS tasarım momentini **δns ile büyütüyor**: E17'de 37,1176/35,002 = 1,0604. HESAP: Cm = 1, k = 1, lu = 3 100 mm, EIeff = 0,4 Ec Ig/(1 + βdns) (βdns = 0,8796, program değeri), δns = 1/(1 − Pu/(0,75 Pc)) = **1,0604** (ETABS'inkiyle aynı, 4 hane); min eksantrisite momenti de δns ile çarpılıyor (3,9347 × 1,0604 = 4,172). (iii) ETABS kılavuzu (`CFD-ACI-318-14.pdf`, PDF s. 30–31, basılı 3-13/3-14): "The computed moments are further amplified for individual column stability effect (ACI 6.6.4.5.1) by the nonsway moment magnification factor" ve δns ≥ 1; **narinlik sınırı (kℓu/r ≤ 34 + 12 M1/M2) ile muafiyet anılmıyor**. (iv) Program non-sway kolonlarda `DeltaNsNonSway` kullanır: `lu/(0,3 h) ≤ NonSwayLimit(M1, M2)` ise δns = 1,0 (muafiyet; kℓu/r = 34,4 ≤ 40 çift eğrilikte) → programın d = 1,000. Yani CD2'nin **güvensiz yön** farkı bu satırlarda ACI'nin muafiyetinin programda, ETABS'te olmamasıdır (ETABS daha muhafazakâr).

**Hipotez testi (FEM-only, `Ex3ColNoEx`; ETABS yok; muafiyet kaldırılıp `DeltaNsNoExemption` kullanıldı; program değerleri V2d CSV ile bit-bit yeniden üretildi):**

| Tasarım | satır (ETABS D/C > 0,3) | min program/ETABS (mevcut → muafiyetsiz) | < 0,95 olan satır | maks program/ETABS (mevcut → muafiyetsiz) | kritik satır program/ETABS |
|---|---|---|---|---|---|
| mid | 349 | 0,939 → **0,977** | 14 → **0** | 1,144 → 1,173 | 0,993 → 1,065 |
| n1 | 345 | 0,948 → **0,977** | 11 → **0** | 1,115 → 1,171 | 0,993 → 1,051 |
| ort | 301 | 0,971 → 0,997 | 0 → 0 | 1,346 → 1,362 | 1,002 → 1,052 |
| big | 18 | 0,992 → 0,992 | 0 → 0 | 1,031 → 1,061 | 0,995 → 0,995 |

**Okuma:** muafiyetin kaldırılması V2d'nin CD2/CD2b "güvensiz" satırlarını kapatıyor (mid/n1 için eşik 0,95 altı satır sayısı sıfır), ama programı kritik satırlarda %5–6,5 daha muhafazakâr yapıyor (muafiyetsiz program D/C > ETABS: kapasite tarafında program ETABS'ten düşük: φ geçişi/çubuk düzeni **AÇIK**, incelenmedi). Kalan en düşük oran 0,977 (nedeni AÇIK). **Karar IA/hakemde:** (1) ACI'ye uygun muafiyeti korumak ve CD2'yi sınırlama olarak beyan etmek; (2) ETABS-uyumlu muhafazakâr bayrak `NoNonSwayExemption` (T2-3, kodlanmadı); (3) ETABS tarafında Dns/Cm/δ overwrite ile muafiyeti taklit etmek (Dns/Cm "Program Determined"; denenmedi). Bu bölüm CD2/CD2b'nin nedenini **çözdü (HESAP düzeyinde)**; "CD2 zararsız" denmez.

## 6. PCR-Ö3-T2 taslağı

`PROGRAM_CHANGE_REQUESTS.md` sonuna eklendi ("PCR-Ö3-T2 (TASLAK)"): T2-1 (d bağlama) **yapılmadı**; T2-1b (Vu kesiti) AÇIK; T2-2 (ph/8 bayrağı) `Ex3ModelT2` ayrı kopyada: 175/175 test; regresyon: ph/8 açık = T1 forces+summary **20/20 dosya bayt-bayt aynı**; açık ↔ kapalı kuvvetler 10/10 aynı, özet farkı yalnız burulmalı tasarımlar. Maliyet: mid BG2: ph/8 payı 4 980 TL (T1 artışı 19 826 TL'nin %25'i); n6/n7/n9: 9 106 TL (≈ %37); min: 4 763 TL.

## 7. Kapı/iddia bazlı: yapılabilir / yapılamaz

| Kapı/konu | Yapılabilir | Yapılamaz |
|---|---|---|
| P75 alt yüz (V4-B1 P75) | "ETABS PatLLF ≥ 0,5'te alt yüzde kombinasyon-bağımsız artmış taban As üretir; eşik 0,4–0,5; adı konmuş kombinasyon yok (n1)" | "PatLLF çift sayımdır"; "nedeni bilindi"; "program P75'te yeterli" |
| V4-B2 (kesme) | "ETABS Av/s: d = h − örtü, Vu uç istasyon, fyt = min(fy; 413,685), Vc = 0,1661√f'c b d; formül ≤ 1,3e-5 hata; ACI sabitli program/ETABS = 0,926–0,966" | "d farkı neden"; "program ETABS'ten güvenli"; "T1 ile ilgili" |
| Vu kesiti | "ETABS uçta, program d'de" (HESAP/ÇIKARIM) | "programın gerçek Av/s'i ETABS'in ≥ %91'i" (kodlanmadı, satırlar farklı olabilir) |
| Desen | "Program zarfı = F642 (df) ailesini kapsar (FEM); dd varyantında M3(+) %0,7–1,6 açık; 2^8 sınırı 0,963–0,970" | "ACI 6.4.2/6.4.3.3 eşdeğerliği doğrulandı"; "tüm-desen gerekli" |
| ph/8 | "ayrı bayrak; maliyet payı mid %25, n6/n7/n9 %37" | "ph/8 ETABS ile aynı"; "burulma ihmal edilebilir" |
| CD2/CD2b | "C2/kat-2 satırlarında program ETABS'ten düşük kalır çünkü ETABS δns'i narinlik muafiyeti olmadan uygular (E17: 1,0604); muafiyet kaldırılırsa program ≥ 0,977×ETABS" | "CD2 zararsız"; "kolon D/C ETABS'le doğrulandı"; "kalan %2,3'ün nedeni bilindi" |
| Genel | "V2d tanı turu + V2e teşhisi; kapı sayıları sınırlamalarla" | "program ETABS'le doğrulandı"; "kurallar donduruldu"; "pilota koşulsuz geçilir"; "N2 ETABS'te koşuldu" (koşulmadı) |

## 8. Dosyalar

`04_Results/ex3/v2e/`: `V2E_REPORT.md`, `V2E_TABLES.md`, `etabs/*` (ham), `patterns/{aci_patterns_*.csv, PATTERN_TABLE.md}`, `regress/{t2on,t2off}`, `tests_exT2.txt`. `04_Results/ex3/v2d/`: `V2D_ERRATA.md`, `N2_PLAN.md`. Kaynak: `program_work/{EtabsEx3Df, Ex3ModelT2, Ex3ModelT2.Tests, Ex3DumpT2, Ex3PatAci}`, `tools/v2e_analyze.py`. Zincirler: `EtabsEx3Df/run_v2e_diag{,2,3}.sh`.
