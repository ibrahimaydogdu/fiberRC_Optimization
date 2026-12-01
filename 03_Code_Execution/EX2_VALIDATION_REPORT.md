# EX2_VALIDATION_REPORT.md — Ö2 V1 ve V2-a (FEM ↔ ETABS 22)

Tarih: 2026-11-16 · Yazan: Claude Code (Developer Agent) · Spec: `EX2_SPEC.md` v2.1 §10, `VALIDATION_SPEC.md` V2 alt kapıları.
**Bulgular bölümüne girmez** (doğrulama kaydı). Git kullanılmadı. `program_work/`, `phase2_bin/`, `phase3_bin/`, `ex2_work/ref/` ve mevcut `ex2_work` kaynakları değiştirilmedi; Ex2 kodunda bulunan hatalar `EX2_CODE_LOG.md` §5d'ye **BULGU** olarak yazıldı.

## 0. Ortam ve girdiler

| Kalem | Değer |
|---|---|
| ETABS | 22.6.0 (build 22.6.0.4035), OAPI `ETABSv1.dll`; iş sonunda kapatıldı (`ApplicationExit`) |
| Yeni araç | `03_Code_Execution/ex2_work/EtabsEx2/` (`Program.vb` SHA-256 `9395c0cd…5716`, `summarize.py` `531f479f…ecc3`, `EtabsEx2.exe` `7e6d29ac…b0b0`). `Ex2Model.dll` ve donmuş DLL'lere **dosya referansı**; `program_work/EtabsProbe` yalnız okundu, OAPI kalıpları uyarlandı |
| DLL SHA-256 (koşu günlüğü) | Ex2Model `b30a2aad…e998` (pilot ile aynı), FemCore `8da9dfd2…c0c8`, RcCore `14f84b75…beef`, FemRcModel `c1a95951…f5a9` |
| Tasarımlar | **T1** = kaynak Tablo 1 kesitleri (5 grup; yalnız kuvvet/reaksiyon); **PILOT** = Q20 pilotu (`04_Results/ex2/v2a_pilot/v2a_design_x.txt`, 239 057,11 TL, T = 0); **K1** = kontrol tasarımı: pilot kolonları + kirişler 250×500 (`04_Results/ex2/v1_v2a_etabs/k1_design_x.txt`, `--evalonly` ile 240 522,97 TL, T = 0, etriye aralığını **dayanım** belirliyor, s = 203,7 mm) |
| ETABS modeli | 2B, XZ düzlemi; taban ankastre; diğer düğümlerde U2, R1, R3 tutulu (FEM ile aynı); **rijit bölge yok** (`SetEndLengthOffset(False, 0, 0, 0)`); kesit `SetRectangle(T3 = h, T2 = b)`; C30, E = 4700√30 MPa, ν = 0,2, γ = 25 kN/m³; desenler SW (öz ağırlık çarpanı 1), G (0), Q (0); U1 = 1,4(SW + G), U2 = 1,2(SW + G) + 1,6Q; modal kapalı |
| ETABS tasarım | ACI 318-14; yalnız U1 ve U2; kolon donatısı programdaki adet ve yerleşimle (Ø20, NR3/NR2 = `PerimeterCounts`, net örtü 40 mm, etriye Ø10 → ağırlık merkezi 60 mm), **kontrol** modu; kiriş örtüsü ağırlık merkezine 60 mm (d = h − 60). **Hareketli yük düzenleme katsayısı (PatLLF, tercih 16) = 0** ([K b]: ETABS'te de tek desen); framing NonSway (4); kolonlarda lu oranı 1, K = 1, Cm = 1 (program PCR-2 ile aynı), δ program-belirlemeli |
| Ham çıktılar | `04_Results/ex2/v1_v2a_etabs/raw/` (istasyon kuvvetleri, uç kuvvetleri, reaksiyonlar, geometri, kiriş istasyon/grup, kolon koşuları A/B/C/D/S, ETABS tasarım tabloları `tables_*`, `console.txt`, `etabs_ex2_log.txt`); özetler `summary_*.csv`, `summary_stdout.txt`; modeller `edb/ex2_T1.EDB`, `ex2_PILOT.EDB`, `ex2_K1.EDB` |

## 1. Kapı durumları

| Kapı | Ölçüt (kaynak) | Sonuç | Durum |
|---|---|---|---|
| **V1 (a)** geometri | düğüm/eleman, uzunluk, mesnet, yönelim (§1.1) | 16 düğüm, 21 eleman; koordinat farkı ≤ 1,3×10⁻¹⁵ m; ETABS T3 = h, T2 = b, kolon yerel 2 = global X (düzlem içi) | **GEÇTİ** |
| **V1 (b, c)** reaksiyon | FEM ↔ ETABS ≤ %0,1; T1'de U2 = 3 506,010 kN | T1: SW 201,675; G 1 440,000; Q 960,000; U1 2 298,345; **U2 3 506,010 kN** (ETABS = FEM = el hesabı; fark 0,0000 %). PILOT U2 3 580,305; K1 U2 3 562,305 kN (fark 0,0000 %) | **GEÇTİ** |
| V1 (d) tez EDB | bilgi | §5 | bilgi |
| **V2-a kuvvet (FE4)** | statik ≤ %0,1 | 3 tasarım × 5 durum × {kolon, kiriş} × {N, V2, M3}, tüm istasyonlar: en büyük fark %9,7×10⁻⁴ (yuvarlama; T1 SW kiriş V2); uçlarda bağıl fark 0 | **GEÇTİ** |
| **V2-a CD1** | ETABS D/C > 1 veya O/S iken program ≤ 1 olan kolon = 0 | PILOT ve K1'de **2** (E9, E10 = C_Inter_S2): ETABS "O/S — Delta_ns exceeds 1.4 (ACI 318-14 6.2.6; 6.6.4.5.1)"; program D/C 0,974 / 0,984 (uygun) | **KALDI** (BULGU-1) |
| V2-a CD2 | program/ETABS ≥ 0,95 (O/S dışı) | üretim modu (kat Q sınıflaması) 0,981–1,140 (PILOT), 0,980–1,146 (K1); büyütmesiz (C) 0,992–1,115 / 0,992–1,134 | GEÇTİ |
| V2-a CD3 | güvensiz yönde ≤ %5 | maks. D/C ETABS 0,788 / 0,896, program 0,974 / 0,984 → güvenli yönde | GEÇTİ |
| **V2-a B1** | gerekli As program/ETABS 0,98–1,10 | üst 0,982–1,000; **alt 0,966–1,000** (S1, S2 grupları 0,966–0,971) | **KISMEN** (BULGU-2: kiriş eksenel çekmesi) |
| **V2-a B2** | gravite Av/s 0,98–1,02 | kritik kesitte (x = d) 0,965 (PILOT), 0,969 (K1); ETABS sabitleri programa uygulandığında **1,0000**; düğümde 0,708 / 0,751 | **KISMEN** (fark ETABS'in US sabitleri ve kesit konumu; §3) |
| **V2-a toplam** | | kuvvetler birebir; P-M + e_min, eğilme ve kesme formülleri ETABS ile açıklanabilir biçimde tutarlı; **ACI 6.2.6 (δ ≤ 1,4) sınırı programda yok** → ETABS'in yetersiz saydığı kolon program tarafından uygun sayılıyor | **KALDI** |

Kaynak makale kesitleriyle (T1) D/C karşılaştırması yapılmadı (spec §10 V2-a, [K e]); T1 yalnız V1 ve kuvvetler için kullanıldı.

## 2. Kuvvetler (V1 b, V2-a FE4)

| Tasarım | Durum | ETABS ΣFz (kN) | FEM (kN) | Fark |
|---|---|---|---|---|
| T1 | SW / G / Q | 201,675 / 1 440,000 / 960,000 | aynı | 0,0000 % |
| T1 | U1 / U2 | 2 298,345 / **3 506,010** | aynı | 0,0000 % |
| PILOT | U1 / U2 | 2 385,023 / 3 580,305 | aynı | 0,0000 % |
| K1 | U1 / U2 | 2 364,023 / 3 562,305 | aynı | 0,0000 % |

İstasyon kuvvetleri (kN, kN·m) `raw/*_station_forces.csv`, uçlar `raw/*_end_forces.csv`, özet `summary_V2a_forces.csv`. En büyük değerler (U2): T1 N 1 249,95 kN, V2 216,38 kN, M3 207,71 kN·m; PILOT N 1 286,65, V2 216,38, M3 210,08. Rijit bölgesiz modelde ETABS ve FemCore aynı işaret kuralını (N çekme +, M3 sarkma +) ve aynı istasyonları kullanır.

## 3. Kirişler (B1, B2) ve açık sorular

### 3.1 Sayısal tablo (ana koşu, PatLLF = 0; tüm değerler mm²/mm veya mm²)

| Tasarım | Grup | As,üst program / ETABS | B1 üst | As,alt program / ETABS | B1 alt | Av/s program (x = d) | ETABS x = d | B2 (d) | ETABS düğüm | B2 (düğüm) | Uyumlu sabitlerle B2 | Etriye belirleyici |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| PILOT | B_S1 | 1 237,1 / 1 255,5 | 0,985 | 646,2 / 666,4 | 0,970 | 0,6186 | 0,6411 | 0,965 | 0,8736 | 0,708 | 1,000 | smax (s = 245) |
| PILOT | B_S2 | 1 201,8 / 1 223,6 | 0,982 | 678,6 / 702,3 | 0,966 | 0,6186 | 0,6411 | 0,965 | 0,8736 | 0,708 | 1,000 | smax |
| PILOT | B_S3 | 1 204,7 / 1 204,7 | 1,000 | 675,9 / 675,9 | 1,000 | 0,6186 | 0,6411 | 0,965 | 0,8736 | 0,708 | 1,000 | smax |
| K1 | B_S1 | 1 406,0 / 1 424,7 | 0,987 | 722,3 / 743,6 | 0,971 | 0,7710 | 0,7958 | 0,969 | 1,0270 | 0,751 | 1,000 | **dayanım** (s = 203,7) |
| K1 | B_S2 | 1 374,4 / 1 397,1 | 0,984 | 750,4 / 775,9 | 0,967 | 0,7710 | 0,7958 | 0,969 | 1,0270 | 0,751 | 1,000 | dayanım |
| K1 | B_S3 | 1 377,8 / 1 377,8 | 1,000 | 747,4 / 747,4 | 1,000 | 0,7710 | 0,7958 | 0,969 | 1,0270 | 0,751 | 1,000 | dayanım |

### 3.2 ETABS'in Vc denklemi (AÇIK-18) — çözüldü
48 (PILOT) ve 54 (K1) istasyonda (Av/s > Av,min) Vu/φ = Vc + (Av/s)·fyt·d doğrusal uydurması artık ≤ 0,0012 kN ile tam tutar:
- **Vc = 111,426 kN** (PILOT) / 100,055 kN (K1) = **2√f′c[psi]·bw·d** (= 0,166√f′c[MPa]·bw·d). Program ACI 318M-14 22.5.5.1 SI biçimi 0,17√f′c bw d = 114,063 / 102,424 kN (ETABS'ten %2,3 büyük).
- **fyt = 413,69 MPa** (60 ksi; ETABS ACI 20.2.2.4 üst sınırını US biriminde uygular); program 420 MPa (ACI 318M sınırı).
- d = h − 60 (ETABS ile aynı); Av,min = 0,35 bw/fy (fy = 420 ile, ikisinde aynı); eksenel kuvvet kesmede kullanılmıyor (ETABS tercihi IgnorePu = Yes; aynı Vu'da basınçlı çatı ve çekmeli kat kirişleri aynı Av/s'yi veriyor); Vc ayrıntılı (Tablo 22.5.5.1) form değil.
- Sonuç: B2 farkı (≈ %3,5) tamamen bu iki sabitten gelir; ETABS sabitleri program formülüne konunca B2 = 1,0000. Program kesme formülünü ACI 318M (SI) katsayılarıyla uygular; ETABS biraz daha muhafazakârdır (yalnız SI/US dönüşüm farkı). (2026-11-17 notu: bu cümle yalnız kesme formülü içindir; tasarımların ACI 318-14'e bütünüyle uygun olduğu anlamına gelmez — kampanya 1 kural setinde desenli yük ve kiriş eksenel kuvveti yoktu, PCR-24/25.)

### 3.3 Kesme istasyonu ve kesit yüzü (AÇIK-14)
- ETABS **tüm çıktı istasyonlarında** (0,5 m aralık, x = 0 düğüm dahil) tasarlar ve ACI 9.4.3.2 "yüzden d" indirimi uygulamaz; rijit bölgesiz modelde ETABS'in "yüz"ü düğümdür → ETABS'in kiriş grubu en büyük Av/s'si düğümdedir (PILOT 0,8736; K1 1,0270).
- Program kritik kesiti **düğümden d** alır (IA kararı). Bu yüzden program/ETABS(düğüm) = 0,708 / 0,751 (kapı dışı); karşılaştırma ETABS'in x = d'ye doğrusal enterpolasyonuyla yapıldı (§3.1).
- ACI 9.4.3.2 kritik kesiti **mesnet yüzünden** d tanımlar; gerçek yüz düğümden hc/2 uzaktadır (pilotta hc = 300–350 mm → 150–175 mm). Program düğümden d kullandığı için gerçek kurala göre **muhafazakâr**dır (Vu yüzden d'de ≈ w·hc/2 = 72,1 kN/m × 0,15 ≈ 10,8 kN daha küçük olurdu). ETABS'le birebir eşleşme için ya ETABS'e rijit uç/uç ofseti verilmeli ya da ETABS düğüm değeri raporlanmalıdır; V3 Excel'i program kuralını (düğümden d) kullanmalıdır. AÇIK-14 kararı IA'da kalır; ETABS davranışı artık belgeli.

### 3.4 Eğilme (B1)
- **Üst**: ETABS gerekli üst donatısı FEM momentinden + N·(d − h/2) ile türetilmiş: çekmeli S1/S2 kirişlerinde (N = 13–18,7 kN çekme) ETABS momentin eksenel çekmeyi de içerdiği görülür (fark 3,9–4,1 kN·m → N(d − h/2) eklenince ≤ 0,57 kN·m). Basınçlı çatı kirişlerinde (N = −38…−47 kN) ETABS = FEM (basınç yok sayılıyor). B1 üst 0,982–1,000 → kapı içinde.
- **Alt**: aynı neden (çekme) alt donatıda 0,966–0,971 verir (S1, S2); çatıda 1,000. Program kiriş eksenel kuvvetini eğilmede ve kesmede (ACI 22.5.7.1) yok sayar → **BULGU-2** (küçük, güvensiz yönde %1,5–3,4 As).
- **ETABS varsayılanı PatLLF = 0,75** ile alt donatı oranı 0,63–0,67'ye düşer (ETABS kendi yaklaşık hareketli yük düzenlemesini ekler; açıklıkta sarkma momenti 114,5 → 174,8 kN·m, açıklık ortası kesmesi 0 → 108 kN). Spec [K b] gereği ETABS'te de kapatıldı; bu, desenli yük ihmalinin etkisinin (ETABS yaklaşımıyla) büyük olduğunu gösterir: alt donatı ≈ %50 artar. Bilgi; makalede sınırlama cümlesine kanıt olarak eklenebilir (`--patterns` aracıyla birlikte).
- SDC = B (varsayılan D yerine) hiçbir sonucu değiştirmedi (koşu S).

### 3.5 Pilotta smax notu ve kontrol tasarımı
Pilotta etriye aralığını smax = d/2 = 245 mm belirler; ancak **gerekli** Av/s dayanımdan gelir (0,6186 > Av,min 0,2083), bu yüzden B2 pilotta da dayanım formülünü sınar. Aralık kuralının dayanımla bağlayıcı olduğu durum için K1 kontrol tasarımı (kirişler 250×500, kod değiştirilmeden `--evalonly`) koşuldu: etriye belirleyicisi "strength", s = 203,7 mm < smax 220 mm; sonuç pilotla aynı (B2(d) 0,969; uyumlu sabitlerle 1,000). ETABS'in x = d gereksinimi / program sağlanan Av/s: PILOT 1,000, K1 1,032; ETABS gerekli As / program sağlanan As (eğilme D/C vekili): alt ≤ 1,035, üst ≤ 1,018 (S1, S2 grupları; eksenel çekme etkisi) (ETABS sabitleriyle K1 kirişleri kesmede %3 eksik kalır; ACI 318M ile D/C = 1,000).

## 4. Kolonlar (CD1–CD3) ve açık sorular

### 4.1 Koşular
| Koşu | ETABS ayarı | Program modu | PILOT CD1 / CD2 min / CD3 | K1 CD1 / CD2 min / CD3 |
|---|---|---|---|---|
| A | NonSway, lu oranı 1, K = 1, Cm = 1, δ program-belirlemeli | üretim (kat Q sınıflaması) | **2** / 0,981 / güvenli | **2** / 0,980 / güvenli |
| A | aynı | tümü ötelenmesiz | 2 / **0,940** / güvenli | 2 / 0,941 / güvenli |
| B | Q > 0,05 katlarında Sway Ordinary | üretim | A ile birebir aynı | A ile aynı |
| C | NonSway, δns = δs = 1 | büyütmesiz | **0** / 0,992 (maks 1,115) / güvenli | 0 / 0,992 (maks 1,134) / güvenli |
| D | ETABS varsayılanları (lu, K, Cm, δ) | tümü ötelenmesiz | 2 / 0,986 / güvenli | 2 / 0,991 / güvenli |
| S | A + SDC B | tümü ötelenmesiz | A ile aynı | A ile aynı |

Eleman bazında: `summary_V2a_columns.csv`, `raw/*_columns_*.csv` (ETABS durumu ve mesajı, programın kullandığı en büyük δ düzlem içi/dışı dahil).

### 4.2 Bulgular
- **P-M etkileşimi + e_min** (koşu C): program her kolonda ETABS'e eşit veya daha muhafazakâr (0,992–1,134). Formül düzeyinde doğrulandı.
- **ACI 6.2.6 (BULGU-1)**: "Unless slenderness effects are neglected as permitted by 6.2.5, … Mu including second-order effects shall not exceed 1.4Mu due to first-order effects." (ACI 318M-14, PDF 67 / basılı 65). C_Inter_S2 (250×300, E9/E10) düzlem dışı tutulu kabulde yalnız e_min momentiyle lu/r = 3 300/(0,3·250) = 44 > 22 (M1/M2 = 1) → narinlik ihmal edilemez; programın kendi δ değerleri **δ2 = 1,949** (PILOT; K1 1,929) ve üretim modunda düzlem içi δ3 = 1,51 (Q > 0,05 katı, sınır 22) → ikisi de 1,4'ü aşar. ETABS aynı δ'yı hesaplar (U1'de δ2 = 21,05/12,55 = 1,677 = program formülü, βdns = 1) ve kolonu O/S işaretler; program 1,4 sınırını kontrol etmediği için D/C 0,974 ile uygun sayar. Pilot ve K1 bu nedenle ACI'ye göre uygun **değildir**. Kod değiştirilmedi (`EX2_CODE_LOG` §5d).
- **Ötelenmesiz ihmal sınırı**: ETABS NonSway'de 6.2.5(b) muafiyetini uygulamaz, δns'yi hep hesaplar (Cm = 1 ile). Program muafiyeti uygular → "tümü ötelenmesiz" modda E2/E3 (C_Inter_S1) program/ETABS 0,940 (güvensiz yönde %6; CD2 < 0,95). Üretim modunda S1 katı Q = 0,076 > 0,05 olduğu için sınır 22 ve δ3 = 1,397 uygulanır → 0,981. Muafiyet ACI'ye uygundur; fark ETABS'in muhafazakâr basitleştirmesidir (bilgi).
- **Q > 0,05 (AÇIK-19)**: ETABS'te Sway Ordinary ile NonSway gravite kombinasyonlarında aynı sonucu verir (koşu B = A): ETABS δs'yi P-Δ analizine bırakır, δns'yi her iki tipte uygular. ETABS Q indeksini hesaplamaz; programın kat Q sınıflaması ETABS'le doğrulanamaz (yalnız etkisi: sway katında programın δ3'ü ETABS'e yaklaşır). Sway katlarında δs uygulanmaması program ve ETABS'te ortaktır (simetrik yükte M2s ≈ 0).
- **Kolon lu (AÇIK-15)**: ETABS'in program-belirlemeli "unbraced length ratio" değeri **1,0** (koşu D ayar dökümü): rijit bölgesiz modelde ETABS de lu = eksen boyu 3,3 m kullanır. Program ile aynı; ACI 6.2.5'in net boy tanımına göre ikisi de muhafazakâr.
- ETABS βdns: U1'de 1 (program ile aynı, E9 δ2 birebir); Cm program-belirlemeli (koşu D) 0,6 + 0,4M1/M2 → D koşusunda ETABS biraz daha düşük D/C verir.

## 5. V1 (d) tez EDB (bilgi; kopya üzerinde okundu, `Sources/` dokunulmadı)
`Sources/tez_sonuç tablo grafik/örnek_2/rc/Örnek2_28_05_24_2Boyutlu_(gebrail_niğdeli_2023).EDB` (217 960 bayt) yerel kopyası: 16 düğüm, 21 çubuk; **X = 0, 5, 10, 15 m (açıklıklar 5-5-5)**, Z = 3,3 m kat; Dead 30 kN/m ve Live 20 kN/m tüm kirişlerde; Dead öz ağırlık çarpanı 1; kombinasyon "1,4D+1,6Q" = 1,4 Dead + 1,6 Live. Tezin modeli kaynağın 5-6-5 m geometrisiyle **çelişir** (spec §1 "TEZ PDF 60 tüm açıklıklar 5 m" çelişkisi EDB ile DOĞRULANDI). Kesitler o dosyadaki tez çözümüne aittir (ör. kolon 100×60, 80×60, 35×45; kiriş 100×45, 50×35, 40×40 cm); makaleye girmez.

## 6. Açık kalanlar (IA / Method Architect)
1. **BULGU-1** (ACI 6.2.6, δ ≤ 1,4) programa kısıt olarak eklenmeli mi? Eklenmezse V2-a CD1 kapısı kalır ve kampanya optimumları ETABS'te O/S çıkabilir. Düzlem dışı tutulu + e_min kabulünde 250 mm genişlikli kolonlar bu sınıra takılır.
2. **BULGU-2** (kiriş eksenel çekmesi, eğilme ve ACI 22.5.7.1 kesme): küçük; kapsam kararı.
3. B2 kapısının yorumu: ETABS US sabitleri (0,166; 60 ksi) nedeniyle 0,98 alt sınırı ACI 318M'ye doğru uygulanan programda sağlanamaz; "uyumlu sabitlerle 1,00 ± 0,02" ölçütü önerilir.
4. AÇIK-14 (yüz konumu) IA kararı; ETABS düğümü yüz sayar ve d indirimi yapmaz (belgelendi).
5. Desenli yük (PatLLF) etkisinin makaledeki sınırlama metnine eklenmesi.
6. V2-b, V2-c, V3 bu oturumda yapılmadı.

---

## 7. V2-a yeniden doğrulama (2026-11-16, paket 3 sonrası: PCR-20/21/22; pilot 2 + K1)

Yazan: Claude Code (Developer Agent). Spec: `EX2_SPEC.md` v2.2 §10. **Bulgular bölümüne girmez.** Git kullanılmadı; `program_work/`, `phase2_bin/`, `phase3_bin/`, `ex2_work/ref/`, `ex2_bin/` ve Ex2 kaynakları değiştirilmedi. §1–§6 (ilk tur) olduğu gibi korunur; aşağıdaki kapılar onların yerine geçmez, yeni ikiliyle yeniden yapılan karşılaştırmadır.

### 7.0 Ortam
| Kalem | Değer |
|---|---|
| ETABS | 22.6.0 OAPI; iş sonunda `ApplicationExit` ile kapatıldı (süreç kalmadı) |
| Program | **donmuş** `03_Code_Execution/ex2_bin/Ex2Model.dll` `d0514e2f…c6b3` (pilot 2 ile aynı); FemCore `8da9dfd2…c0c8`, RcCore `14f84b75…beef`, FemRcModel `c1a95951…f5a9` |
| Araç | `ex2_work/EtabsEx2_rerun/` (ilk araç `EtabsEx2/` değiştirilmedi; bu onun kopyası): `Program.vb` `a9c9a7c6…4697`, `EtabsEx2Rerun.vbproj` `d35a15ad…69f9`, `summarize_rerun.py` `948268b9…2876`, `EtabsEx2Rerun.exe` `c3b053a2…8c2c`. Değişiklikler: (i) kolon "unbraced length ratio" (major ve minor) = `ColumnDesignGravity.ClearHeight`/L atanır ve geri okunur; (ii) program kolon kontrolü eleman bazında `CheckGroup`'un (PCR-20/21/22) birebir aynası; ek "noex" modu (δns muafiyetsiz, iki düzlem; ETABS NonSway davranışı); (iii) ETABS PMM zarfındaki tasarım momentlerinden ETABS-örtük 6.2.6 oranı = M(tasarım)/max(M(1. mertebe), Pu·e_min); (iv) kirişte ham ve ETABS-uyumlu sabitlerle (Vc = 2√f′c[psi]·bw·d = 0,16607√f′c·bw·d; fyt = 60 ksi = 413,685 MPa) oran; (v) BULGU-2 tanısı: M + N_t(d − h/2) |
| Tasarımlar | **PILOT2** = `04_Results/ex2/v2a_pilot2/v2a_design_x.txt` (239 557,02 TL, T = 0; S1/S2 ötelenmeli Q = 0,0795/0,0849); **K1** = `04_Results/ex2/v1_v2a_etabs/k1_design_x.txt` (eski pilot kolonları + kirişler 250×500): yeni programla 240 522,97 TL, **T = 0,0935** (g6: C_Inter_S2 250×300 6.2.6 oranı 1,531 > 1,4) → K1 bu turda 6.2.6 uyuşmasının **negatif kontrolü** olarak da işlev görür |
| ETABS ayarları | §0 ile aynı (rijit bölge yok, tek desen, PatLLF = 0, K = 1, Cm = 1, δ program-belirlemeli); koşu A: tümü NonSway; B: Q > 0,05 katlarında Sway Ordinary; C: δns = δs = 1 |
| Çıktılar | `04_Results/ex2/v2a_etabs_rerun/`: `raw/` (konsol, istasyon/uç kuvvetleri, reaksiyonlar, geometri, `*_columns_{A_nonsway_vs_code, A_nonsway_vs_noex, B_swayQ_vs_code, C_nomag}.csv`, `*_beam_stations.csv`, `*_beam_groups.csv`, ETABS tablo dökümleri `tables_*`), `summary_V2a_rerun_columns.csv`, `summary_V2a_rerun_beams.csv`, `summary_stdout.txt`, `edb/ex2_PILOT2.EDB` (`9d3f3c42…fa16`), `edb/ex2_K1.EDB` (`35340174…7188`) |
| Not | İlk deneme ETABS analizinde "Go_Model_Read() failed" verdi (EDB çalışma klasörü Türkçe karakterli Google Drive yolundaydı); çalışma klasörü yerel ASCII yola alındı, EDB'ler sonra `edb/`ye kopyalandı. Başarısız denemenin dosyaları yeni koşuyla üzerine yazıldı |

### 7.1 Kapılar
| Kapı | Ölçüt | PILOT2 | K1 | Durum |
|---|---|---|---|---|
| V1 (b) reaksiyon (tekrar) | ≤ %0,1 | U2 3 565,830 kN, fark 0,0000 % | U2 3 562,305 kN, 0,0000 % | GEÇTİ |
| V2-a kuvvet (FE4) | ≤ %0,1 | tüm durum/istasyonlarda en büyük fark 0,0000 % | aynı | GEÇTİ |
| **lu ataması** | ETABS lu = program lu | 3 025 / 2 775 / 2 800 mm; geri okunan oran × L − program lu = **0,00 mm** (12 kolon) | 3 050 / 2 800 / 2 800 mm; 0,00 mm | GEÇTİ (AÇIK-15 ETABS tarafı kapandı) |
| **CD1** | ETABS D/C > 1 veya O/S iken program "uygun" (D/C ≤ 1 **ve** 6.2.6 oranı ≤ 1,4) olan kolon = 0 | **0** (ETABS O/S 0; en büyük ETABS D/C 0,878) | **0**: ETABS E9/E10 O/S "Delta_ns exceeds 1.4 (ACI 318-14 6.2.6; 6.6.4.5.1)"; program aynı kolonları 6.2.6 oranı 1,531 ile uygunsuz sayıyor (g6). Yalnız D/C ölçütüyle (eski program) sayılsaydı 2 olurdu | **GEÇTİ** (BULGU-1 ETABS ile kapandı) |
| **CD2** | program/ETABS ≥ 0,95 (O/S dışı) | koşu A üretim modu **0,976–1,155**; "noex" modu 0,976–1,155; büyütmesiz (C) 0,992–1,123 | 0,976–1,140; C 0,992–1,134 | GEÇTİ |
| **CD3** | güvensiz yönde ≤ %5 | maks. D/C ETABS 0,8779 (E15/E18, C_Edge_S3) / program 0,8762 → **%0,19** | ETABS 0,8850 / program 0,9051 → güvenli yön | GEÇTİ |
| **6.2.6 (ETABS'te hiçbir kolon O/S olmamalı)** | PILOT2'de ETABS O/S = 0; ek olarak O/S ↔ program oranı > 1,4 eşleşmesi | **O/S 0**; eşleşme 12/12 (koşu A ve B) | O/S 2 (beklenen; program da uygunsuz); eşleşme 12/12 (A, B) | **GEÇTİ** |
| **B1** | gerekli As program/ETABS 0,98–1,10 | üst 0,987–1,000; **alt 0,972–1,000** (B_S1 0,972, B_S2 0,974) | üst 0,984–1,000; **alt 0,967–1,000** | **KISMEN** (yalnız BULGU-2; §7.3) |
| **B2** | Av/s, **ETABS sabitleriyle 1,00 ± 0,02** (x = d) | **1,0000** (üç grup); ham 0,965–0,969 | **1,0000** (üç grup); ham 0,969 | **GEÇTİ** |
| **V2-a toplam** | | kuvvet, lu, P-M + e_min + δ, 6.2.6 ve kesme formülleri ETABS ile tutarlı | | **GEÇTİ** (B1 KISMEN: kiriş eksenel çekmesi, kapsam kararı IA'da) |

Ham değerlerin yanında uyumlu-sabit değerleri her grup için `summary_V2a_rerun_beams.csv`'de (`B2_at_d_raw`, `B2_at_d_ETABSconst`; düğümde ham `B2_node_raw` 0,708–0,751, AÇIK-14 bilgisi) verildi.

### 7.2 Kolonlar: ayrıntı
- **δ ve 6.2.6 oranı birebir**: ETABS-örtük 6.2.6 oranları programla aynı (PILOT2: C_Inter_S1 düzlem içi 1,3164 = 1,3164; C_Edge_S1 düzlem dışı 1,3105 = 1,3105; C_Inter_S2 1,2074 = 1,2074; C_Edge_S2 1,1551 = 1,1551; C_Inter_S3 dışı 1,1144 = 1,1144). Net lu atanınca ETABS ile programın δns'si aynı olur.
- **Ötelenmesiz katta muafiyet** (bilgi; S3, Q = 0,048): ETABS NonSway'de 6.2.5(b) muafiyetini uygulamaz; program uygular. C_Edge_S3 düzlem içinde program δ = 1, ETABS 1,035 → program/ETABS D/C 0,998 (CD2 içinde). "noex" modunda (muafiyetsiz) program 6.2.6 oranı 1,0347 = ETABS-örtük 1,0347.
- **CD2 alt ucu** (0,976, C_Inter_S1): δ iki tarafta eşit (1,3164); fark P-M yüzeyinden (program radyal D/C ↔ ETABS etkileşimi). Büyütmesiz koşu C'de aynı kolon 0,992.
- **Koşu B** (Q > 0,05 katlarında Sway Ordinary) koşu A ile birebir (ETABS gravitede δs'yi P-Δ'ya bırakır; simetrik yükte M2s = 0, program Ms,max = 0 raporluyor).
- K1 E9/E10 için ETABS'in zarf satırındaki (Bottom, U1) örtük oran 1,411; program en büyük oranı başka uç/kombinasyonda 1,531 buluyor; ikisi de > 1,4 (aynı karar).
- e_min: program 15,24 + 0,03h mm (US dönüşümü), ACI 318M 6.6.4.5.4 15 + 0,03h (A58); ETABS-örtük oranların programla aynı çıkması ETABS'in de 15,24 kullandığıyla tutarlı (çıkarım). Program 0,24 mm muhafazakâr; bilgi.

### 7.3 Kiriş eksenel çekmesi (BULGU-2, ayrı rapor)
| Tasarım | Grup | N_t,maks (kN) | B1 üst ham / eksenel düzeltmeli | B1 alt ham / eksenel düzeltmeli |
|---|---|---|---|---|
| PILOT2 | B_S1 | 13,20 | 0,987 / 1,002 | **0,972** / 0,998 |
| PILOT2 | B_S2 | 14,19 | 0,988 / 1,002 | **0,974** / 0,999 |
| PILOT2 | B_S3 | 0 (basınç) | 1,000 / 1,000 | 1,000 / 1,000 |
| K1 | B_S1 | 15,57 | 0,987 / 1,003 | **0,971** / 0,998 |
| K1 | B_S2 | 18,73 | 0,984 / 1,003 | **0,967** / 0,998 |
| K1 | B_S3 | 0 | 1,000 / 1,000 | 1,000 / 1,000 |

Eksenel düzeltmeli sütun programın kodu değil; tanı amaçlı olarak program formülüne istasyon ve kombinasyon bazında M + N_t(d − h/2) verilerek hesaplandı (`*_beam_stations.csv`, `prog_*Req_axialadj_mm2`). Düzeltme sonrası 0,998–1,003: B1 farkı tamamen kiriş eksenel çekmesinden gelir; program bunu yok sayar (güvensiz yönde ≈ %2,7–3,4 alt, %1,2–1,7 üst donatı). Kesmede ETABS de eksenel kuvveti yok sayar (IgnorePu), B2 bundan etkilenmez. Kod değiştirilmedi; kapsam kararı (kısıta eklemek ya da sınırlama olarak beyan) Method Architect/IA'da. **2026-11-17 (PCR-24):** program bu kuralı uygular (As = As(Mu − Nt(d − h/2)) + Nt/(φfy)); aynı tasarımlarda program/ETABS B1 = 1,0000 (`04_Results/ex2/campaign2_prep/b1_pcr24.csv`; ETABS yeniden koşulmadı, mevcut `v2a_etabs_rerun` çıktısı kullanıldı) → BULGU-2 kodda KAPANDI.

### 7.4 Açık kalanlar
1. BULGU-2 kapsam kararı (B1 KISMEN'in tek nedeni).
2. AÇIK-14 (kesme kritik kesiti; düğümden d) değişmedi; ETABS düğümde tasarlar (ham düğüm oranı 0,708–0,751).
3. Ötelenmeli katta 6.6.4.6.3 (kirişlerin büyütülmüş kolon momentleriyle tasarımı) programda yok; gravitede M2s = 0 olduğundan bu örnekte etkisiz (A57).
4. Bu tur ikili `ex2_bin` (d0514e2f…) için V2-a kapısını sağlar; kampanya ikilisi kararı IA'da.

---

## 8. V3 — kampanya 4 en iyi tasarımlarının ETABS yeniden analizi, dayanım bacağı (2026-11-20)

Yazan: Claude Code (Developer Agent). Plan: `EX2_V3_PLAN.md` (+ §10 hakem düzeltmeleri; iç REVİZYON küçük, dış REVİZYON). **Bulgular bölümüne girmez** (V3'ün Excel ve sehim bacakları yapılmadı; Critic + IA ve S2 yok). Git kullanılmadı. Program/ikili/katalog/fiyat değişmedi.

**Ortam.** ETABS 22.6.0; ikili `ex2_campaign4_bin` (Ex2Model f7207d66…, FemCore 8da9dfd2…, RcCore 14f84b75…, FemRcModel c1a95951…); araç `ex2_work/EtabsEx2_V3/` (V2-a aracının kopyası; kopyada: campaign-4 kural seti, vektör dosyası okuma, `--patterns`). Çıktılar: `04_Results/ex2/v3_etabs/` (`raw/` = 1. geçiş, `raw_patterns/` = 2. geçiş, `x/` vektörler, `SHA256SUMS_v3_etabs.txt`, araç SHA'ları `*/tool_sha.txt`). Çalışma klasörü yerel ASCII yol.

**İki geçiş (etiket zorunlu).**
- **1. geçiş — TEK DESEN** (PatLLF = 0; yalnız U1/U2; P, F0, F0Z, Y90): ETABS programın 26 kombinasyonlu zarfını sınamaz. Beklendiği gibi grup-düzeyi B1 oranı (program/ETABS) 1,03–1,23 çıktı (program desenli zarfı içerir). Kolonlar: ETABS O/S 0, CD1 = 0. Yalnız bilgi.
- **2. geçiş — DESENLİ** (dış hakem M1): 24 hareketli yük deseni ETABS'te açık yük durumu (`Q_E<n>`) ve `PC01…PC24` kombinasyonları (1,2SW + 1,2G + 1,6 Σ Q_E) olarak tanımlı ve tasarımda; U1, U2 ile birlikte. Tasarımlar: P, F0, F0Z, Y90 (run 7), Y90n (run 14), F0Y (F0 hücresinin YAKO en iyisi, run 4). **Kapılar bu geçişe göre değerlendirilir.**

**Kapılar (2. geçiş; eşikler V2-a ile aynı, sonuç görülmeden donduruldu).**
| Kapı | Sonuç | Durum |
|---|---|---|
| V3-1 reaksiyon (ΣFz U2) | 6 tasarımda ETABS = FEM, fark 0,0000 % | eşik içinde |
| V3-3 CD1 (ETABS O/S veya D/C > 1 iken program uygun) | 0, tüm tasarımlar; en büyük ETABS kolon D/C 0,763; 6.2.6 O/S ↔ program oranı eşleşmesi 12/12 (6 tasarım) | **AÇIK (Z1):** CD1 = 0 ve ETABS O/S yok; ancak "12/12" boş eşleşmedir (ETABS O/S vermedi, program oranı < 1,4; P marjı %1,4). Plan §10 satır satır δns/EI/βdns/Pc karşılaştırması yapılmadı |
| V3-4 CD2 (program/ETABS ≥ 0,95) | koşu A: P 1,035–1,162; F0/F0Z 1,035–1,160; Y90 **0,979**–1,161; Y90n **0,971**–1,160; F0Y **0,979**–1,159; büyütmesiz (C) en düşük 0,986 | eşik içinde |
| V3-4 CD3 (güvensiz yönde ≤ %5) | A: 0,00–0,89 %; C: 0,00–1,94 % | eşik içinde |
| V3-5 kiriş eğilmesi B1 (program/ETABS gerekli As, 0,98–1,10) | P 0,995–1,000; F0 0,997–1,000; F0Z 0,997–1,000; Y90n 0,984–1,000; F0Y 0,989–1,000; **Y90 B_S1 alt 0,975 (<0,98)** | AÇIKLANDI (§9.2; ham karşılaştırma tanımı): Y90 B_S1 alt donatı %2,5 ETABS'in gerisinde; neden araştırılmadı (açık) |
| V3-6 B2 (Av/s, ETABS sabitleriyle 1,00 ± 0,02, x = d) | **1,0000, tüm grup ve tasarımlarda**; ham oran 0,962–1,004 | eşik içinde (lifsiz formül yolu) |
| V3-7 N/A | yok | eşik içinde |

**Lifsiz P — D/C (ETABS gerekli As / program sağlanan As).** Üst 0,990–1,000, alt 0,984–1,000: tüm gruplarda ≤ 1 → **P'nin eğilme ve (ETABS-sabitli) kesme kapasitesi ETABS ile uyumlu**. Bu, P için "ETABS'te yeniden analiz edildi, kapasite oranları ≤ 1" ifadesinin dayanağıdır; kapsam: tek hat, ETABS'in sabitleriyle (0,166√f′c, 60 ksi), net kolon boyu ataması ve desenli zarf, düğümden d kesme kuralı (AÇIK-14), BULGU-2'nin kodda kapalı olması.

> **Düzeltme (2026-11-20, hakem turu Z2/Z3):** (i) ETABS-sabitli kesme 1,0000 yalnız programın formülü ETABS sabitleriyle (0,166√f′c; fyt 413,7 MPa) çalıştırıldığında çıkar; ham ETABS gereksinimi (x = d) sağlanan etriyeye göre P B_S1 1,014, F0Z 1,035, Y90n 1,021 (>1: programın 0,17√f′c ve fyt 420 sabitleri ETABS'inkinden farklı). Bu yüzden P kesmesi için "ETABS-DOĞRUDAN kapasite oranı ≤ 1" **yazılamaz**; "ETABS sabitleriyle yeniden üretilen formül yolu eşleşir" yazılabilir. (ii) P alt eğilme oranı alt sınırı 0,984 değil 0,979 olarak okunmalı. (iii) Eğilme oranları "sürekli gerekli As" üzerindendir (çubuk seçimi yok).

**Lifli tasarımlar — ETABS-LİF-KATKISIZ sütunu (beklenen, kapı dışı; N/A değil).**
- F0 eğilme (ETABS gerekli As / program sağlanan As): üst B_S1 1,030, B_S2 **1,065**, B_S3 1,042; alt B_S1 0,993, B_S2 1,016, B_S3 1,021. MC2010 lif eğilme kredisi ETABS'te yok; aynı kesitlerle lifsiz F0Z'de oranlar ≤ 1 (0,989–1,000).
- F0 kesme: program Av/s gereksinimi = 0,2083 (Av,min); sağlanan 0,641 / 0,714 / 0,641 mm²/mm (s ≤ d/2); ETABS-sabitli lif katkısız gereksinim x = d'de 0,680 / 0,838 / 0,689 → Av,min'e göre 3,3–4,0 kat, **sağlanana göre 1,06–1,17 kat (doğru payda budur; hakem turu düzeltmesi)**. Lifli kirişin kesme dayanımı tamamen lif artımına (Q17: Vc,ACI + ΔVF) bağlı. F0Y'de aynı (0,3023–0,3053 oran). Y90 B_S2 (lif 4D/20, Av/s 0,3674): 0,4401 oran (Av,min'e göre 2,27 kat; sağlanana göre ≈ 1,17).
- Bu satırlar ETABS'in lif katkısını doğrulamadığını gösterir; **doğrulama bağımsız Excel'e kalır** (§EX2_V3_PLAN §4; henüz yapılmadı). Lifli tasarım için "ETABS doğruladı" yazılamaz.

**Kaynak etiketleri (dış hakem).** P: ETABS-DOĞRUDAN (eğilme, kesme, kolon, reaksiyon). F0, Y90: kolon, reaksiyon = ETABS-DOĞRUDAN; kiriş = ETABS-LİF-KATKISIZ + UYGULAMA-BAĞIMSIZ YENİDEN HESAP (§9.3). Sehim: bu rapora dahil değil.

**Sınırlamalar.** (i) Kiriş eğilmesinde 1. geçiş tek desenli ve yalnız bilgi. (ii) Kesme kritik kesiti: ETABS düğümde de tasarlar (ham düğüm oranı 0,69–0,74 program/ETABS); kapı x = d enterpolasyonuyla. (iii) ETABS Q indeksi yok (AÇIK-19); F0 S3 Q = 0,0522 ETABS'le doğrulanamaz. (iv) 6.2.6 marjı P/F0'da %1,5–2; ETABS O/S işaretlemedi ve oranlar eşleşti. (v) Y90 B_S1 alt 0,975 açıklanmadı. (vi) Bağımsız Excel (lif Mn/Vn, maliyet ≤ %0,5), sehim eşlemesi ve R8 yük ölçeği ETABS testi yapılmadı. (vii) Kademe 2'den kalan: lifsiz YAKO/BTO/ATO ve lifli-90 BTO/ATO en iyileri P ile aynı etkin tasarım olduğundan ayrı koşulmadı (iç Critic önerisi: `effective_design`'a göre tekilleştirme).


## 9. V3 — 3. geçiş (ETABS desen kuvvetleri) ve bağımsız lifli çalışma kitabı (2026-11-20, Claude Code; TASLAK: iç Critic + dış hakem + IA onayı bekler)

IA 2026-11-20: "ikinci komuta kadar otomatik ilerle, hakemlere sor". Bu bölüm §8'in açık bıraktığı iki bacağı (bağımsız Excel; Y90 B_S1 0,975) ve §8'in bilinmeyenini (desenli kuvvetlerin ETABS ↔ FEM eşleşmesi) kapatır. Sehim bacağı yapılmadı.

### 9.1 3. geçiş: ETABS ↔ FEM desen kuvvetleri
- Araç: `EtabsEx2_V3` + `ComparePatternForces` (yalnız ek; 2. geçiş davranışı değişmedi; ikili `bin/Release_p3`, SHA `raw_patterns_p3/tool_sha.txt`). Aynı 6 tasarım, `--patterns`.
- Her kiriş elemanında 24 ACI 6.4.2 desen kombinasyonu (PC01–PC24) için istasyon kuvvetleri ETABS ↔ FEM karşılaştırıldı (`raw_patterns_p3/*_pattern_forces.csv`, `console.txt`). **P, F0, F0Z, Y90, Y90n, F0Y: M3, V2 ve P için en büyük fark 0,0000** (M3 en büyük mutlak 220,5–221,8 kNm). §8'de yalnız temel durumlar (SW, G, Q, U1, U2) karşılaştırılmıştı; desenli zarf bundan sonra ETABS ile de eşleşmiş.
- Sonuç: programın desenli tasarım zarfı (Mu, Nt, Vu) ETABS kuvvetleriyle aynıdır; bu, program ↔ ETABS kuvvet farkının sıfır olduğu anlamına gelir (kapasite/gereksinim farkları kuvvet farkından değil kapasite modelinden gelir).

### 9.2 Y90 B_S1 alt donatı oranı 0,975 — AÇIKLANDI (kuvvet farkı değil, karşılaştırma tanımı)
- `B1_bot` ham oranı programın **eksenel çekmesiz** gerekli As'ını (681,2 mm², MuBot 133,27 kNm) ETABS'in gerekli As'ıyla (699,0 mm²) kıyaslar. ETABS kiriş tasarımı eksenel çekmeyi hesaba katar (BULGU-2 / PCR-24). ETABS desen kuvvetlerinden (3. geçiş) ACI 22.2 + PCR-24 biçimiyle yeniden hesap: kombinasyon başına gerekli As, en büyük **699,0 mm²** (E6, PC02, x = 3,0 m; M = 130,99 kNm, N = 21,87 kN çekme) — ETABS'in rapor ettiği değerle özdeş.
- Program tasarımı grup en büyük Nt'yi (21,87 kN) grup en büyük Mu'ya (133,27 kNm) eşler (muhafazakâr eşleme): sağlanan As = 711,1 mm² ≥ 699,0 (ETABS gerekli / program sağlanan = 0,983 ≤ 1). **Kalan: program tasarımında bir eksiklik yok; "B1 < 0,98" bayrağı ham karşılaştırmanın tanımından.** Aynı etki F0Y (0,989), Y90n (0,984) ve F0'da (0,997) görülür. İlgili satırlar `Y90_pattern_forces.csv`.

### 9.3 Bağımsız lifli çalışma kitabı `04_Results/ex2/v3_etabs/V3_fibre_independent.xlsx`
Araç: `03_Code_Execution/tools/ex2_v3_fibre_excel.py` (yalnız girdi yerleştirir ve formül yazar; tüm hesap hücreleri Excel formülüdür; Excel COM ile yeniden hesaplanıp değerleriyle kaydedilmiştir; hata hücresi 0). SHA: `SHA256SUMS_v3_pass3_excel.txt`. "Bağımsız" = yalnız **uygulama bağımsızlığı** (kod yeniden kullanılmadı; aynı fR verisi, aynı model denklemleri; tedarikçi fR verisi gizli, karakteristik olduğu DOĞRULANAMADI).
Kaynak etiketleri: talep (Mu, Nt, Vu) = ETABS-DOĞRUDAN (24 desen + U1/U2 kuvvetleri); kapasite = UYGULAMA-BAĞIMSIZ YENİDEN HESAP (program kodu yeniden kullanılmadı; aynı denklemler, aynı fR verisi); PROGRAM değerleri yalnız karşılaştırma için.

| Kapı | Ölçüt | F0 | F0Y | Y90 | Sonuç |
|---|---|---|---|---|---|
| K1 | φMn bağımsız / Ms program (çift yüz × grup), eşik 0,99–1,01 | 1,0000–1,0001 | 0,9999–1,0000 | 1,0000 | eşik içinde |
| K2 | D/C eğilme (ETABS Mu, Nt) en büyük, eşik ≤ 1 (+0,0005: programın As 0,1 mm² ve Mu 0,01 kNm yuvarlaması) | 1,0000 | 1,0001 | 1,0000 | eşik içinde |
| K3 | Vc,f bağımsız / program, eşik 0,99–1,01 | 1,0000 | 1,0000 | 1,0000 | eşik içinde |
| K4 | D/C kesme (ETABS Vu x = d), eşik ≤ 1 | 0,730 | 0,698 | 0,9999 (lifsiz B_S1/B_S3 grupları) | eşik içinde |
| K5 | maliyet bağımsız ↔ program, eşik ≤ %0,5 | +%0,0006 | −%0,0002 | +%0,0001 | eşik içinde (P +%0,0005; F0Z −%0,0006; Y90n +%0,0002) |

Notlar:
- K1/K3'ün 1,0000 olması beklenir: program ve kitap aynı denklemleri uygular; kapı bir kodlama/aritmetik hatasını (kesit integrali, lcs sabit noktası, ΔVF, eksenel çarpan) dışlar, **modelin doğruluğunu doğrulamaz** (lif σ–w bağıntısı ve fR verisi her ikisinde aynıdır).
- Lif bölgesi sınırı: alt lifte w/wu 1,4–4,7 > 1 (kesit tabanında lif katkısı wu'dan sonra kesilir; muhafazakâr, program ile aynı); lcs 377–490 mm.
- D/C kesme F0'da 0,73: lifsiz ETABS gereksinimi sağlanan etriyeyi %6–17 aşıyor (ETABS Av/s(x = d) 0,680/0,838/0,689 ↔ sağlanan 0,641/0,714/0,641 mm²/mm); fark ΔVF (117 / 114 / 116 kN) tarafından karşılanıyor. **Düzeltme (§8):** "3,3–4,0 kat" oranı programın Av,min'ine (0,2083) göre idi; sağlanan etriye s ≤ d/2 ile 0,64–0,71 mm²/mm'dir (ETABS gereksinimi sağlananın 1,06–1,17 katı).
- **BAYRAKLI duyarlılık (kapı değil):** fR × 0,8 → eğilme D/C en büyük F0 1,017, F0Y 1,009, Y90 1,008 (sağlanan donatı sabit; >1 BAYRAK); kesme D/C ≤ 1 (F0 0,761; Y90 0,99997 çünkü kesme lifsiz gruplarda belirleyici). MC2010-yerel kesme biçimi (ΔVF γc = 1,5, ayrı φ yok): F0 0,758, F0Y 0,724, Y90 0,99997 (≤ 1). Lifli eğilme kapasitesi fR'ye ~%1–2 duyarlıdır; fR × 0,8'de D/C > 1 olduğundan fR karakteristik doğrulanamadığı sürece "lifli tasarım yeterlidir" iddiası fR × 1,0 varsayımına bağlıdır ve **yazılamaz** (hakem: ×0,6'da 1,032; lifin eğilme kredisi ≈ %3–6,5).

### 9.4 Kaynak etiketli sonuç özeti (P, F0, F0Z, Y90, Y90n, F0Y; sehim hariç)
| Bileşen | Etiket | Durum |
|---|---|---|
| Reaksiyon, temel durum + 24 desen kuvvetleri (kiriş), kolon (D/C, 6.2.6) | ETABS-DOĞRUDAN | §8 + §9.1 |
| P kiriş eğilme/kesme, kapasite oranları ≤ 1 | ETABS-DOĞRUDAN (desen kuvvetleri: ETABS çözücüsü ↔ FE çözücüsü eşleşmesi; kombinasyon tanımı ikisinde de aynı `Combo2D`, kombinasyon setini doğrulamaz) | §8 |
| Lifli kiriş eğilme/kesme kapasitesi | BAĞIMSIZ-HESAP (uygulama bağımsızlığı) | §9.3 K1–K4 |
| Lifli kiriş: ETABS lifsiz gereksinim ↔ sağlanan | ETABS-LİF-KATKISIZ (bilgi; lif kredisi göstergesi) | `Egilme!T`, §8 |
| Maliyet | UYGULAMA-BAĞIMSIZ YENİDEN HESAP (kiriş kalemleri, kolon beton + kalıp); kolon donatı + etriye PROGRAM etiketli (toplam − kiriş) | K5 |

### 9.5 Sınırlamalar (§9)
(i) Sehim/Ie bağımsız kontrolü yapılmadı. (ii) Kolon donatı/etriye maliyeti bağımsız değil (PROGRAM etiketli). (iii) Lif σ–w modeli ve fR verisi iki hesapta aynıdır; model doğruluğu bu çalışmayla sınanmadı (S2 ve deney verisi gerekir; S2 sonuçsuz). (iv) Vu x = d enterpolasyonu (0,5 m istasyonlar; tek düzgün yükte tam). (v) Ana metin yasakları değişmedi: "ETABS lifli kirişi doğruladı", "ACI uyumlu", "lifli optimum", "lif tasarrufu" yazılamaz.

### 9.6 Hakem turu (2026-11-20) sonrası kayıt — `Review_Round_Ex2_v3_sonuc_ic.md` (KOŞULLU ONAY, ek materyal düzeyinde), `_dis.md` (KÜÇÜK REVİZYON)
Uygulanan düzeltmeler: §8 kesme oranı paydası, P kesme etiketi (Z2), V3-3 6.2.6 "AÇIK" (Z1), "GEÇTİ/BAĞIMSIZ" dili, `OkuBeni`/`Girdi` etiketleri, K5 kolon donatısı girdi hücreleri (artık sayılı formül değil), K2 toleransının gerçek gerekçesi, "engel değil" cümlesinin kaldırılması. Ayrıca: K1 ≈ K2 (aynı testin iki yüzü; yeni kanıt değil); programın "sağlanan As" değeri sürekli köktür; desen kuvveti eşleşmesi kombinasyon setini doğrulamaz (hakem: ETABS ham V eğimi 216/216 eleman-kombinasyonda yüklü kiriş konumlarıyla tutarlı).
Kayıt düzeltmeleri: `raw_patterns/*_beam_groups.csv` içindeki `*_axialadj` ve `N_tension_max_kN` sütunları **yalnız U1/U2'den** üretilmiştir (desenler yok; Y90 B_S1 Nt 13,19, desenli 21,87) — **bayat/yanlış etiketli; kullanılmaz** (aracın Program.vb 554–568'i; bu paket aracı değiştirmedi). V3 EDB dosyaları `v3_etabs/edb/` altına kopyalanmadı (çalışma klasörleri `C:\etabs_v3_work*`); sway B koşusu raporda ayrı gösterilmedi (A = B özdeş).
**Açık (sıradaki iş, hakem sırası):** Z1 6.2.6 δns/EI/βdns/Pc satır satır karşılaştırması; R8 gravite ölçeği (P ve F0 için ×1,0/1,03/1,035/1,04/1,045/1,05; kritik çarpan P 1,0375, F0 1,0467); sehim bacağı (P, F0, F0Z; ek materyal; etiket ETABS-EŞLEMELİ); sonra S2 ve Ö1 V3. Ana metne "P ETABS'te yeniden analiz edildi" ancak Z1–Z4, Z7, Z8 kapandıktan sonra girer. "ETABS yük kombinasyon setini doğruladı", "bağımsız doğrulandı", "tüm optimumlar ETABS'te analiz edildi", "kapasite oranları ≤ 1" (çubuk seçimi yok) yazılamaz.

## 10. V3 — R8 gravite ölçek testi (2026-11-20, Claude Code; TASLAK: iç Critic + dış hakem + IA onayı bekler; yalnız ek materyal)

**Yöntem.** ETABS modelinde tüm gravite kombinasyon katsayıları (U1, U2, PC01–PC24; SW, G, Q birlikte) k ile çarpıldı (`--gscale=k`, araç `EtabsEx2_V3/bin/Release_p4`, yalnız ölçek seçeneği eklendi; diğer kod değişmedi). P ve F0, k = 1,000 / 1,030 / 1,035 / 1,040 / 1,045 / 1,050. Tasarım: ACI 318-14, tüm elemanlar NonSway (A) ve program-sway (B) ayarları. Ham çıktı: `04_Results/ex2/v3_etabs/r8_gscale/s<k>/`.

**Sonuç (ETABS kolon durumu; "O/S" = ETABS'in kolon narinlik/büyütme sınırını aştığı bildirimi).**

| k | P: azami PMM D/C | P: durum | F0: azami PMM D/C | F0: durum |
|---|---|---|---|---|
| 1,000 | 0,7622 | ok | 0,7558 | ok |
| 1,030 | 0,7877 | ok | 0,7810 | ok |
| 1,035 | 0,7919 | ok | 0,7852 | ok |
| 1,040 | 0,7962 | O/S (C_Inter_S1, E2 PC03, E3 PC04, alt uç) | 0,7894 | ok |
| 1,045 | 0,8005 | O/S (aynı) | 0,7936 | ok |
| 1,050 | 0,8047 | O/S (aynı) | 0,7979 | O/S (C_Inter_S1, E2 PC03, E3 PC04) |

**Yorum (sınırlı).** Programın hesapladığı kritik çarpanlar (P 1,0375; F0 1,0467; `analysis4` §12) ile ETABS'in O/S eşiği aynı aralıkta: P için 1,035–1,040, F0 için 1,045–1,050. Aynı kolon (C_Inter_S1) ve aynı kombinasyonlar (PC03/PC04) iki tarafta da sınırlayıcı. Bu, programın ACI 6.2.6 büyütme sınırı (δns) kararının ETABS ile **eşik konumunda tutarlı** olduğunu gösterir; ETABS'in δns/βdns/Pc ara değerleri satır satır karşılaştırılmadı (Z1 hâlâ AÇIK). Eşik aralığı 0,005 ölçek adımıyla bulundu; kesin çarpan (örn. 1,0375) ETABS için bu adımdan daha ince çözülmedi.

**Sınırlamalar.** (i) Ölçek öz ağırlığı, G ve Q'yu birlikte çarpar (programdaki tanımla aynı). (ii) PMM D/C ölçekle düzgün artıyor (≈ %0,5/%0,5 adım), O/S noktasında sıçrama yok: ETABS O/S'de sayı üretmeye devam ediyor, bu nedenle D/C değeri O/S durumunda güvenilir kabul edilmez. (iii) Kesme, eğilme ve sehim ölçek testine dahil değil. (iv) "ETABS lifli kirişi doğruladı" iddiası yine yasak (ETABS lif katkısı içermez).

### 10.1 R8 hakem turu düzeltmeleri (iç Critic KOŞULLU ONAY, dış hakem KÜÇÜK REVİZYON; `Review_Round_Ex2_v3_R8_ic.md`, `_dis.md`)
- **Kapsam cümlesi (bağlayıcı):** "tutarlı" yalnız şu anlamdadır: ACI 6.2.6 δns ≤ 1,4 sınırı için kritik kolonda (C_Inter_S1, PC03/PC04) eşik yük çarpanı ETABS ile program arasında aralık düzeyinde (≈ ±%0,5) uyuşmaktadır. **δns, EI, βdns, Pc karşılaştırılmadı**; ETABS δns sütunları (`ETABS626_in/out_implied`) bu klasörde 0,0000 (çıkarılmadı). O/S ikili bilgidir; tek kolon; farklar birbirini götürebilir. "δns/Pc doğrulandı", "tüm kolonlar", "1,0375 doğrulandı" yazılamaz. Z1: KISMEN KAPANDI (ek materyal için yeterli; ana metinde "doğrulandı" denecekse ara değer karşılaştırması gerekir).
- **Program tarafı ölçeklenmedi:** `r8_gscale/*/` CSV'lerindeki `program_*`, `prog626_*` ve `ratio_prog_ETABS` sütunları ölçeksiz programdan gelir (k'dan bağımsız: 1,3800 / 1,3755). Program kritik çarpanları (1,0375 / 1,0467) `analysis4` §12.3'ten alınmıştır; bu klasörde yeniden hesaplanmadı. Yalnız ETABS sütunları (`ETABS_PMM`, `ETABS_status`) ölçeğe duyarlıdır.
- **Ölçeğin uygulanışı:** kodda (Program.vb, kombinasyon kurulumu) tüm PC01–PC24 (SW, G, Q_E) ve U1/U2 katsayıları k ile çarpılır. Konsolda her koşuda 48 "combination PC" satırı, hata yok; U1/U2 reaksiyonları k ile orantılı (bağımsız kanıt). PC katsayıları `GetCaseList` ile geri okunmadı; kanıt koddur ve dolaylıdır (PMM artışı, PC03/PC04'te O/S). C_nomag kontrolünde hiçbir ölçekte O/S yok.
- **Araç kaydı (kural 7):** `EtabsEx2_V3/bin/Release_p4/EtabsEx2V3.exe` SHA-256 `597a318d7ca4fdfa0493c08c74cc9bfcb6b4f8197765c7a2adebae9bed1d9424`, derleme 2026-11-20 18:25; `Program.vb` SHA-256 `b79e562ee9fc27892c0f458d855c2b2571c3d0238057151ec00284bd378db342`; ETABS 22.6.0. Kaynak klasör git'te izlenmediği için p3↔p4 diff'i otomatik gösterilemez; p3'ten p4'e yapılan değişiklik yalnızca `GScale` değişkeni, `--gscale=` argümanı ve üç katsayı çarpanıdır (oturum kaydı). Diff doğrulaması: AÇIK.
- **Ek koşular:** eşik 0,001 adımla inceltildi (§10.2, bekleyen); EI ±%5 ve düzlem dışı k = 1,2 duyarlılığı ek iş olarak planlandı.

### 10.2 R8 ince eşik (0,001 adım; 2026-11-20)
k = 1,036–1,039 (P ve F0) ve 1,046–1,049 (P ve F0) ek koşuldu (`r8_gscale/s1.03xx`, `s1.04xx`; SHA `SHA256SUMS_r8.txt` yeniden üretildi). İlk O/S (C_Inter_S1, E2 PC03 ve E3 PC04, alt uç):
- **P:** k = 1,037 ok, **1,038 O/S** → ETABS eşiği (1,037; 1,038]; program kritik çarpanı 1,0375 bu aralıkta.
- **F0:** k = 1,046 ok, **1,047 O/S** → ETABS eşiği (1,046; 1,047]; program kritik çarpanı 1,0467 bu aralıkta.
Aralık genişliği 0,001 (≈ %0,1). Yorum sınırı §10.1 ile aynıdır (yalnız δns ≤ 1,4 sınırı, tek kolon; δns/EI/βdns/Pc karşılaştırılmadı; program çarpanı ölçeksiz CSV'den değil `analysis4` §12.3'ten). Açık: EI ±%5 ve düzlem dışı k = 1,2 duyarlılığı (dış hakem), sehim bacağı.

## 11. V3 — sehim bacağı (2026-11-20, Claude Code; TASLAK: iç Critic + dış hakem + IA onayı bekler; yalnız ek materyal; etiket ETABS-EŞLEMELİ / ETABS-DOĞRUDAN)

**Yöntem (EX2_V3_PLAN §5).** Ayrı mod `--deflection` (`EtabsEx2_V3/bin/Release_p5`; tasarım ve kuvvet karşılaştırması yok; diğer modlar değişmedi). Program tarafı (donmuş DLL `Deflection2D`) adım adım aracın içinde yeniden üretildi ve `Deflection2D.PatternedEnvelope` ile karşılaştırıldı: fark ≤ 2,2·10⁻¹⁶ (P 0,6962; F0 0,9847; F0Z 0,9548). Her kiriş ETABS'te orta noktada ayrılan iki çerçeve nesnesi olarak kuruldu; kiriş I33 değiştiricisi = grubun Ie/Ig oranı (D durumu: rD, SD = SW+G; zarf: rEnv, SV00 = SW+G+Q ve SV01–SV24 = SW+G+Q_E desenleri, 25 durum); kolonlar brüt; kesme alanı ETABS varsayılanı (5/6 A; Timoshenko, FemCore ile aynı). Sehim sonradan işlenir: dAfter = 2·δD + (δDL − δD) (λ = 2, ρ′ = 0), ETABS bunu hesaplamaz. İki tanım: **B** = programın tanımı (`MidspanDeflection`: L/8·(θi − θj) − w·L⁴/(384·E·Ie), ETABS düğüm dönmeleriyle); **A** = ETABS orta düğüm U3'ünün uç düğüm kirişine göre farkı (açıklık içi kesme deformasyonu w·L²/(8·G·As) dahil; ETABS-DOĞRUDAN).

**Sonuçlar (en kötü ℓ/480 oranı; 9 kiriş × 25 durum; ham: `04_Results/ex2/v3_etabs/deflection/<tasarım>_deflection.csv`).**

| Tasarım | Program | ETABS-B (program tanımı) | ETABS-A (orta düğüm, kesme dahil) | B ↔ program azami fark | (A − B) ↔ analitik kesme terimi |
|---|---|---|---|---|---|
| P | 0,6962 | 0,6962 | 0,7216 | 4,0·10⁻⁹ mm (%0,0000) | ≤ 4,5·10⁻⁸ mm |
| F0 | 0,9847 | 0,9847 | **1,0125** | 5,0·10⁻⁹ mm (%0,0000) | ≤ 4,9·10⁻⁸ mm |
| F0Z | 0,9548 | 0,9548 | 0,9826 | 4,9·10⁻⁹ mm (%0,0000) | ≤ 4,9·10⁻⁸ mm |

En kötü kiriş E13 (B_S2, 6 m), desen PAT14 (F0: 12,308 mm; sınır 12,5 mm). Negatif kontrol (D analizi, tanım A): yalnız I22 değiştiricisi sehimi değiştirmedi (≤ 4,4·10⁻¹⁶ mm); I33 = rD değiştiricisi D sehimini P'de %36–68, F0'da %55–90, F0Z'de %54–85 değiştirdi (kontrol geçti). Araç: ETABS 22.6.0; `EtabsEx2V3.exe` SHA-256 `2c314c86dcdba5e921178b86c0a282b8fd15b6c80da08ee8f07dfc768d1a7208` (2026-11-20), `Program.vb` SHA-256 `ca2c36dc12672ab332619ad47b3f402e521d4855fbdfbd2f8509e248bdd64c6e`; DLL'ler dondurulmuş `ex2_campaign4_bin` (Ex2Model f7207d66…, FemCore 8da9dfd2…, RcCore 14f84b75…, FemRcModel c1a95951…); SHA listesi `SHA256SUMS_deflection.txt`.

**Yorum (sınırlı).**
1. **Kabul kapısı (≤ %0,1) B tanımında geçti** (fark ≈ 0): "aynı Ie, aynı desen ve aynı sehim tanımıyla elastik sehim ETABS düğüm dönmeleriyle program ile tutarlı". Bu, ETABS'in kendi başına bir sehim doğrulaması değildir (Ie ve λ programın girdisidir; ETABS çatlamış rijitliği hesaplamaz; ETABS yalnız elastik çözücüdür).
2. **Yeni bulgu (açık madde): programın sehim tanımı açıklık içi kesme deformasyonunu içermez.** ETABS orta düğüm sehimi (tanım A) P'de %3,6–4,0, F0'da %3,0–3,8 daha büyük (azami +0,35 mm dAfter'da); fark analitik w·L²/(8·G·As) terimiyle 5·10⁻⁸ mm'ye kadar örtüşüyor. Bu terimle **F0'ın en kötü ℓ/480 oranı 0,9847 → 1,0125 (> 1)**, F0Z 0,9548 → 0,9826, P 0,6962 → 0,7216. F0 için ETABS-A < 1 değildir. ACI 24.2 hesabının kesme deformasyonunu içermesi gerekip gerekmediği (ACI 318-14 24.2.3 ve R24.2 elastik sehim tanımı; yaygın uygulama yalnız eğilme) **kanıtlanmadı**; bu yüzden F0'ın ℓ/480 uygunluğu "program tanımında 0,9847; ETABS orta düğüm tanımında 1,0125" olarak iki sayıyla verilir, birine indirgenmez. F0 zaten yalnız ek materyalde (0 TL/kg senaryosu) olduğundan ana metin etkilenmez; P için marj yeterli.
3. Yasak iddialar sürer: "ETABS lifli kirişi doğruladı", "ℓ/480 doğru sınırdır", "optimum".

**Sınırlamalar / açık.** (i) Ie/Ig oranları programdan alınır (rD ve rEnv; çatlamış Icr ve Mcr bağımsız Excel kontrolü yapılmadı: açık). (ii) Plandaki iki kapı: B tanımı ≤ %0,1 GEÇTİ; "ETABS sehminden hesaplanan oran ≤ 1" kapısı A tanımında F0'da GEÇMEDİ (1,0125), B tanımında geçti. (iii) Kayma deformasyonlu ETABS-A'nın lif ve uzun süreli (λ) etkisi dışarıda. (iv) Lif rijitliği ihmal (program varsayımı). (v) Araç Program.vb'ye yalnız ekleme yapıldı (`--deflection`, `RunDeflection`, `BuildEtabsDefl`, `ReadJoints`); mevcut modlar kodu değişmedi ancak p4→p5 diff'i git'te izlenmediği için otomatik gösterilemez (yedek: `C:\etabs_v3_work\Program_p4_backup.vb`, yalnız bu oturumda).

### 11.1 Sehim bacağı dış hakem düzeltmeleri (`Review_Round_Ex2_v3_sehim_dis.md`, KÜÇÜK REVİZYON; iç Critic bekler)
- **Etiketler:** ETABS-B (programın tanımı; aynı Ie ve λ) bir **kimlik/yeniden üretim testidir**, bağımsız doğrulama değildir; etiket ETABS-EŞLEMELİ. ETABS-A (orta düğüm; kesme dahil, çatlamamış G·As + çatlamış Ie eğilme) ETABS-DOĞRUDAN etiketlidir ama tek başına ACI sehim sayısı sayılmaz; sehim için "ETABS-DOĞRUDAN" tek başına kullanılmaz. Cümle: "P için ETABS sehimi program ile tutarlı (reproduced)".
- **Kesme terimi:** ACI 318-14 24.2.3 kesme deformasyonu konusunda sessiz; yaygın uygulama yalnız eğilme sehmi. h/ℓ ≈ 1/10 için %3–5 beklenir; bulunan %3,0–4,0 bu mertebede. ETABS-A çatlamamış kesme rijitliğini çatlamış eğilmeyle toplar (tutarsız birleşim) ve λ'yı kesme kısmına da uyguladığı için A'yı biraz şişirir. Kesme dahil sayı ACI uygunluğu değil **duyarlılık göstergesi**dir. Madde alıntıları hakem bilgisine dayanır, `Evidence/`e bağlı değil (kural 11): KISMEN.
- **F0:** yeni bir yön göstermez; §12 alternatiflerinin yanına bir varsayım daha ekler. F0 "marjinal, modele bağımlı"; yalnız ek materyal. **Yazılamaz:** "ETABS sehimi doğruladı", "F0 uygun", "kesme ihmal edilebilir", "program muhafazakâr". P: 0,6962 → 0,7216 (marj %28).
- **Yapılacak (hesapla, FE yok):** kesme-dahil satırı (§12 tablosu), λ'yı yalnız eğilmeye uygulayan varyant, Icr/Mcr/Ie bağımsız Excel kontrolü (P ve F0 kritik grup), F0 için kampanya arşivinde kesme-dahil yeniden filtre. **Kampanya 5 yok.**
- **Kaynak kaydı:** `EtabsEx2_V3/snapshots/Program_p5_snapshot.vb.txt` + `SNAPSHOT_SHA256.txt` (p5 ikili ve kaynak SHA-256) alındı. p4 kaynağı ayrıca yedeklenmemişti (`snapshots/Program_p4_backup.vb.txt` yok); p3→p4→p5 farkı kaynak git'te izlenmediğinden gösterilemiyor: AÇIK.

### 11.2 Sehim bacağı iç Critic düzeltmeleri (`Review_Round_Ex2_v3_sehim_ic.md`, KOŞULLU ONAY) — §11 ve HANDOFF (96) bu düzeltmelerle okunur
- **K1 (sayısal düzeltme):** "A, B'den P'de %3,6–4,0, F0'da %3,0–3,8 büyük" ifadesi yanlıştı. Doğrusu: kiriş başına en kötü oranda A−B farkı **P %3,7–4,8, F0 %2,8–4,1**; tek yük durumunda dAfter farkı P %7,9, F0 %5,4, F0Z %5,5'e çıkar. HANDOFF (96)'daki "%3–4" aynı hatayı taşır; bu satır geçersizdir.
- **K2:** "en kötü kiriş E13, PAT14" yalnız F0 ve F0Z için doğrudur; **P'de en kötü kiriş E6, PAT08**.
- **K3:** B ↔ program ≈ 0, çözücü eşdeğerliğidir (aynı DLL formülü, aynı Ie ve λ, aynı Timoshenko kabulü); sehim formülünün veya Ie'nin bağımsız doğrulaması **değildir**.
- **K4 (etiket):** A ve B ikisi de **ETABS-EŞLEMELİ** (girdi programın Ie'si ve λ'sı); "ETABS-DOĞRUDAN" etiketi sehim için kullanılmaz (§11.1'deki ETABS-DOĞRUDAN ifadesi bununla değiştirilmiştir).
- **K5 (sınırlama):** ETABS kesme rijitliği (5/6·A brüt) çatlamaya göre azaltılmadı.
- **Yorum cümlesi (eklendi):** sınıra yakın tasarımlarda (F0, F0Z) ℓ/480 sonucu sehim **tanımına duyarlıdır** (eğilme-yalnız 0,9847 / kesme-dahil 1,0125); P'de sorun yok (0,7216; sehim bağlayıcı değil). Kesme-dahil sayı duyarlılık göstergesidir.
- **E1:** §11 sınırlama (v) "diff izlenmiyor" yerine: p5 kaynak ve p4 yedeği proje içinde (`EtabsEx2_V3/snapshots/Program_p5_snapshot.vb.txt`, `snapshots/Program_p4_backup.vb.txt`, `SNAPSHOT_SHA256.txt`); p3 kaynağı yedeklenmemişti, p3→p4 farkı gösterilemez.
- **E2:** `deflection/SHA256SUMS_deflection_tool.txt` p5 ikilisi, p5 kaynağı ve p4 yedeğinin özetlerini içerir (DLL özetleri `console.txt` başlığında); `console.txt` ve `etabs_ex2_log.txt` aynı içeriktir.
- **E3:** F0Z = F0'ın lif dozu sıfırlanmış (lif = 0) varyantı (`x/F0Z.txt`; V3 planı §2). **E5:** Icr/Mcr/Ie bağımsız Excel kontrolü **hâlâ AÇIK**; B ↔ program ≈ 0 "Ie doğru" anlamına gelmez.

### 11.3 Ie/Icr/Mcr bağımsız kontrol — D durumu (2026-11-20; UYGULAMA-BAĞIMSIZ; taslak, hakem onayı bekler)
Araç: `03_Code_Execution/tools/ex2_v3_ie_check.ps1`; çıktı `04_Results/ex2/v3_etabs/deflection/Ie_independent_D.csv`. Girdi: **ETABS** SW + G istasyon momentleri (`raw_patterns_p3/*_station_forces.csv`, grup içi en büyük hogging ve sagging), kesit/donatı değerleri `deflection/console.txt` (As 0,1 mm² yuvarlak). Ayrı yazılmış Mcr = 0,62√fc′·Ig/(h/2), n = Es/Ec, yarılmış kesit (b x²/2 = n As (d − x)), Ie = (Mcr/Ma)³ Ig + [1 − (Mcr/Ma)³] Icr, Ie/Ig = ½(Ie,üst + Ie,alt)/Ig. Sonuç: 9 grup (P, F0, F0Z × B_S1–B_S3) için Ie/Ig(D) konsoldaki programın değerleriyle **en çok 1,6·10⁻⁵ (bağıl)** farklı (örn. F0 B_S1 0,563584 ↔ 0,563575; P B_S2 0,642422 ↔ 0,642423); fark As ve moment yuvarlamasıyla açıklanır.
**Sınır:** yalnız D durumu; zarf (envelope) Ie'si 24 desenin birim-desen momentlerini gerektirir (ETABS'ten yalnız tüm-yüklü Q ve PC kombinasyonları alınmış, faktörsüz desen kuvvetleri yok) ve **bağımsız doğrulanmadı**. Aynı ACI 24.2.3.5 denklemi kullanıldığı için formülün şartname uygunluğu bu testle kanıtlanmaz (E5 kısmen kapandı: D-durumu hesap bağımsızlığı; zarf Ie ve şartname madde bağlantısı AÇIK).

### 11.4 Kesme-dahil sehim: λ varyantı (2026-11-20; hesap, FE/ETABS koşusu yok; ETABS-EŞLEMELİ; yalnız ek materyal)
`deflection/deflection_variants.csv` (en kötü ℓ/480 oranı, 24 desen + tüm-yüklü): **B** (programın tanımı, kesme yok), **A** (ETABS orta düğüm, kesme dahil, λ=ξ=2 kesmeye de uygulanmış), **V** (kesme toplamı bir kez, büyütülmeden: dAfter,V = dAfter,B + (dDL,A − dDL,B)).
| Tasarım | B | A | V |
|---|---|---|---|
| P | 0,6962 | 0,7216 | 0,7118 |
| F0 | 0,9847 | 1,0125 | **1,0018** |
| F0Z | 0,9548 | 0,9826 | 0,9719 |
Yorum: λ'yı yalnız eğilmeye uygulayınca F0 oranı 1,0125 → 1,0018 (hâlâ marjinal olarak > 1); yani F0'ın ℓ/480 sonucu kesme-dahil varsayımda sınırın **birkaç binde bir** üstünde kalır. Bu sayı da ACI uygunluğu değil duyarlılık göstergesidir (çatlamamış G·As + çatlamış Ie birleşimi). P için sonuç değişmez (marj ≥ %28). F0 yalnız ek materyalde; sehim varsayımı tablosuna (§12) bu üç satır eklenebilir.

### 10.3 Z1: ETABS OAPI'den δns/Pc/EI okunabilir mi? (2026-11-20)
`DumpConcreteTables` ETABS'in `GetAvailableTables` listesindeki tüm "Concrete*", "*Overwrites*" ve "*Preferences*" tablolarını yazar (`raw_patterns_p3/tables_*_A|B|C/`). Kolon için bulunan tablolar: Concrete Column Design Summary, PMM Envelope, Shear Envelope, Overwrites (Dns/Cm girdisi), Design Preferences; **hiçbiri δns, βdns, EI veya Pc sonucu içermez**. Bu nedenle ACI 6.2.6 ara değerlerinin satır satır karşılaştırması OAPI ile yapılamıyor; seçenekler (i) GUI "Design Details" ekranından tek kolon için elle okuma (etiket: ELLE, tek kolon), (ii) lu/EI overwrite'ı değiştirip R8 eşiğini yeniden bulma (Pc ∝ 1/(klu)² sınaması; ek ETABS koşusu). Z1 durumu: **KISMEN KAPANDI** (R8 eşik tutarlılığı); ara değer karşılaştırması OAPI ile **yapılamaz**, ana metinde "δns/Pc ETABS ile doğrulandı" denmez.

### 10.4 EI ±%5 ve düzlem dışı k = 1,2 duyarlılığı: durum (2026-11-21)
Programın ACI 6.6.4.4.4 (EI = 0,4 Ec Ig / (1 + βdns)) ve k = 1 / düzlem dışı kabulü donmuş DLL'de sabit kodlu (`RcCore`/`GravityDesign`; parametre yok). Ec'yi değiştirmek FEM rijitliğini de değiştirir (aynı deneme değildir). Bu nedenle bu duyarlılık **yalnız analiz amaçlı ayrı bir yapı (PCR-27, kampanya DLL'i değişmez)** ile yapılabilir. Karar: ana akış (S2, Ö1/Ö3 V3) önce; PCR-27 ek materyal işi olarak ertelendi. R8 eşik sonuçları (§10.2) EI/k duyarlılığının yerine geçmez; bu sınırlama §10.1'e eklenmiş sayılır.


## 12. Ö1 PCR-28 (grup-zarf Vc = 0) kapsam notu — Ö2 (2026-11-22, Claude Code fork; KAYNAK OKUMA)
Ö1 V3 hakem turunda bulunan grup-zarf `ZeroVc` kusuru (Ö1 `BeamDesign.vb:136-144`, ACI 318M-14 18.6.5.2) Ö2 `GravityDesign.vb`te yoktur: Ö2 kesme tasarımı Bölüm 18 kurallarını taşımaz (satır 7-8, 299-300), Vc her zaman pozitiftir (satır 390-431), grup kesme talebi en büyük değerdir (satır 371-392, muhafazakar yön). Ayrıntı ve satır atfı: `04_Results/ex2/shear_group_envelope_check.md`. Ö2 sonuçları için PCR-28 uygulanmaz; yeniden değerlendirme yapılmadı. Ayrı açık madde: Ö2 min Av/s SI biçimi (fc = 40 için ETABS ile ~%2 olası fark) Ö2 dosyalarında kontrol edilmedi.

**Not (2026-11-22, min Av/s kontrolü; ETABS'siz):** yukarıdaki "Ö2 min Av/s SI biçimi (fc = 40 için ~%2 olası fark) kontrol edilmedi" maddesi kapatıldı: Ö2'de fc = 30 sabit olduğundan Av,min'i 0,35·b/fyt terimi belirler (ETABS US-eşdeğeriyle 5 hane aynı; Ö1 Test D fc = 30'da ETABS = ELLE = 0,20833); fark yalnız fc > ~33,5 MPa'da doğar. +%1,98 duyarlılığında kampanya 4'te (270 koşu, 810 grup) min Av/s s'yi belirleyen grup 0; tasarım/maliyet etkisi yok (PROGRAM/ELLE; Ö2 için ETABS-DOĞRUDAN min ölçümü yok, Ö1'den taşınan ÇIKARIM). Ayrıntı: `04_Results/ex2/minAvs_check.md`.
