# Critic yeniden kontrol turu (tur 2): V3 kolon el hesabı, sürüm 2

**Etiket:** Critic, 2026-12-06. Girdi: `04_Results/ex3/v3_plan/handcalc/` (V3_HANDCALC_REPORT.md sürüm 2, handcalc_results.csv 240 vaka, etabs_single_column_cases.csv 70 vaka), `03_Code_Execution/tools/v3_handcalc_col.py`, HANDOFF (221), SUPPLEMENTARY_INDEX J. Proje dosyasına dokunulmadı, git'e yazılmadı. Hiçbir sayı makale bulgusu değildir. Bağımsız kontrol kodu scratchpad'de (fiber ızgara 2 mm, ayrı yazıldı; kapsam: 1 vaka D/C, T9 εt, 4 kesitte εt taraması).

## 0. Hüküm

**KOŞULLU ONAY.** Önceki 2 kritik + 6 önemli + 5 küçük maddenin 11'i UYGULANDI, 2'si KISMEN (Ö2, Ö3). Rapordaki sayıların büyük çoğunluğu CSV ile birebir tutuyor; ancak (a) T3b P = 0 aralığı yanlış yazılmış (rapor L27 ve HANDOFF 221), (b) yeni T9 vakalarının yarısı (0,40 Pcap) φ rampasında DEĞİL, (c) T4'teki +%0,96 sapma T1'in köşe kesikliği mekanizmasıyla açıklanmıyor, (d) T2 P = 0 vakaları "e_min-baskın" etiketlenmiş (e_min orada sıfır), (e) mid C3 (n = 6) için T2b yanlış gerekçeyle atılmış, (f) ön kaydın V2f dayanağı proje dosyalarından yeniden üretilemiyor. Hepsi küçük metin/liste düzeltmesi; ETABS aracı yazımı bu düzeltmelerle PARALEL başlayabilir, ancak ETABS koşusundan ÖNCE (d), (e), (b), (f) kapanmalı (vaka listesi ve ön kayıt ETABS sonucu görülmeden dondurulmalı).

## 1. Önceki maddeler (rapor sürüm 2)

| Madde | Durum | Not |
|---|---|---|
| K1 (7 puan, yüzey hipotezi) | **UYGULANDI** | §3 L31–35 yeniden yazıldı, çarpımsal/farklı payda notu var, "geri çekildi" yazılı. Çekince: ETABS/fiber-yüzey 1,018–1,035 sayıları yalnız önceki Critic betiğinden geliyor; proje dosyası yok (bkz. Y6). |
| K2 (δns/T5 kapsam dışı) | **UYGULANDI** | L41 cümlesi birebir; L50 (i), (iii) ayrı iş olarak yazıldı. |
| Ö1 (kural tanım-bağlı) | **UYGULANDI** | L25, L9, §6 "tanım-bağlı"; 180/132/87 aşımı yazılı. |
| Ö2 (+%0,93 mekanizması) | **KISMEN** | T1 için doğru. Ama L26 paragrafı "T1 (+%0,93) ve T4 (+%0,96)" sapmalarını tek mekanizmaya bağlıyor; T4 için köşe açıklaması geçerli değil (Y3). T8 eklendi (iyi). |
| Ö3 (T6 yeniden adlandırma, φ rampası vakası) | **KISMEN** | T6 yeniden adlandırıldı; T9 eklendi ama 0,40 Pcap rampada değil (Y2). |
| Ö4 (ETABS yerleşim cümlesi) | **UYGULANDI** | L39. |
| Ö5 (e_min kapsamı / 15,24; betik yorum) | **UYGULANDI** | L10; betik L12–14 yorumu ile kod tutarlı. |
| Ö6 (yük bölgesi sınırı) | **UYGULANDI** | L42; sayılar doğrulandı (61 / 25 / 1,085). |
| Ki1 (bağımsızlık cümlesi) | **UYGULANDI** | L38. |
| Ki2 (e_min diğer eksene) | **UYGULANDI** | L29. |
| Ki3 (etiket "major") | **UYGULANDI** | CSV başlığı "u ekseni, derinlik h / v ekseni, derinlik b"; L49. |
| Ki4 (hassasiyet cümlesi) | **UYGULANDI** | L43. (L38 "4 vaka", L43 "3 vaka": küçük tutarsızlık, yüzey için 3 vaka doğru.) |
| Ki5 (sıra kayması) | **UYGULANDI** | Betik L267–268 assert (indeks, design, group). |
| Yasak/aşırı iddia taraması | **TEMİZ** | "program doğrulandı", "ETABS'ten muhafazakâr", "1,26'nın nedeni kapasite", "ACI uyumlu" yalnız yasak listesinde geçiyor. L34 "yüzey hipotezi ... fazla öngörür" 3 satır/tek tasarım kaydıyla verilmiş; sınırda ama kayıtlı. |

## 2. Sayı çapraz kontrolü (rapor ↔ handcalc_results.csv, 240 satır, python ile yeniden sayıldı)

DOĞRULANDI: §2 tablosundaki tüm 9 vaka türü aralıkları (3 oran sütunu + V3-4 alt küme + n); PROGRAM/EL-TANIM −%0,43 (0,9957) … +%0,96 (1,0096), > %1 yok; PROGRAM/EL-YÜZEY 1,0000–1,6612; %1/%5/%10 aşımı 180/132/87; D/C ≥ 0,9 → 61, ≥ 1,0 → 25, en büyük 1,0853 (ort C3 T9; rapor "1,085" doğru, ama "en büyüğü ... T9" ile uyumlu).

**HATA (Y1, kritik değil, düzeltilmeli): rapor L27 ve HANDOFF (221):** "T3b: P = 0'da 1,42–1,66; yüzey D/C'si 0,42–0,49" yanlış. CSV'de P = 0 T3b 12 satırın program/yüzey oranı **1,2507–1,6612** (mid C3, n = 6: 1,2507; yüzey D/C 0,5597; C3 300×250: 1,4199, 0,4930). Yüzey D/C aralığı **0,4214–0,5597**, program D/C 0,70000–0,70004. 1,42–1,66 yalnız n = 4 ve ort/big tasarımları için doğru (mid C3 hariç). Düzeltme: "P = 0'da 1,25–1,66 (n = 4: 1,42–1,66; n = 6 mid C3: 1,25); yüzey D/C 0,42–0,56".

## 3. Betik incelemesi (`v3_handcalc_col.py`)

- e_min yorumu (L12–14, L204): kod 15,24 + 0,03 h; yorum "ACI 318M SI formu 15 + 0,03 h" ile uyumlu açıklama. DOĞRU.
- assert (L267–268): çalışıyor, doğru alanları denetliyor (`label` indeksi, design, group). P/M değerlerini denetlemiyor (yeterli).
- `sy`: Sec içindeki kullanılmayan nesne kalktı; `dcr_def(sx, sy, ...)` imzasındaki `sy` hâlâ var ve her çağrıda `s, s` verilmiş (ölü parametre; küçük, çalışmayı etkilemez).
- **T3b P = 0 → program D/C 0,70 beklenen mi:** EVET. P = 0'da e_min = 0, doğrusal toplam 0,35 + 0,35 = 0,70 (CSV 0,70000–0,70004).
- **Yüzey D/C 0,42–0,56 makul mu:** EVET (bağımsız kontrol). C1 300×300, fc 40, 4Ø20, P = 0: tek eksenli φMn = 56,63 kN·m (CSV M3 = 0,35 × 56,63 = 19,82 ✓); benim 2 mm ızgara konturumda 45° yarıçapı 64,30 kN·m (bileşen başına 0,80 Mu, elipsin 0,707'sinden biraz dışta, yani dışbükey kontur), D/C = hypot(0,35, 0,35)·Mu / 64,30 = **0,4359** (CSV 0,43831; fark −%0,55, benim 2 mm ızgaramın üst hata sınırı düzeyinde; kaynak betik 72 açı, ben 144 açı kullandım). Doğrusal toplam (0,70) bu konturdan çok uzakta olduğundan program/yüzey 1,6'ya varıyor: fiziksel olarak tutarlı.
- **T9 (Y2, önemli):** yorum (L243) "0,0021 < εt < 0,005 yaklaşık P/Pcap 0,2–0,5" yanlış. Bağımsız εt (uniaxial u ekseni, nominal nokta φPn = P; ızgara basamağı etkisi c'de ±2,6 mm ≈ ±0,0001 εt):

| Kesit | 0,20 | 0,25 | 0,30 | 0,35 | 0,40 | 0,45 |
|---|---|---|---|---|---|---|
| C1 300×300 n4 fc40 | 0,00639 | 0,00521 | **0,00397** | 0,00245 | **0,00184** | 0,00147 |
| C2 350×300 n4 fc40 | 0,00690 | 0,00552 | **0,00434** | 0,00279 | **0,00189** | 0,00155 |
| C3 300×250 n4 fc40 | 0,00492 | 0,00350 | **0,00238** | 0,00184 | **0,00149** | 0,00123 |
| mid C3 300×300 n6 fc30 | 0,00492 | 0,00392 | **0,00273** | 0,00198 | **0,00173** | 0,00146 |

  φ rampası εt ∈ (0,0021; 0,005). 0,30 Pcap dört kesitte de rampada (C3'te sınıra yakın: 0,00238). **0,40 Pcap dört kesitte de rampa dışı** (εt 0,0015–0,0019 < 0,0021, φ = 0,65 platosu). Yani T9'un yarısı (4 kesit × 1 yük = 12 tasarım-grup vakasının 0,40'ları) rampayı örneklemiyor; rampa yaklaşık 0,22–0,37 Pcap (C1), 0,23–0,31 (C3). Düzeltme: T9 yükleri 0,25 ve 0,30 Pcap (C3 için 0,22/0,27) ya da kesit başına rampa içinden seç; rapor L23 satırı "0,30–0,40" ve betik yorumu düzeltilmeli. ETABS turunda T9'un 0,40 vakaları rampa değil plato vakası olarak etiketlenmeli.
- **T8:** 0,65–0,80 Pcap'te `uni_cap > 0` koşulu 24/24 sağlandı (hiçbiri atlanmadı). Yük tanımı mantıklı. **Etiket sorunu (Y4):** C3 300×250, 0,80 Pcap: M3 = 27,81 kN·m < e_min momenti 1262,6 × (15,24 + 0,03·250) = 28,71 kN·m → e_min baskın, ama CSV "kapasite" (program D/C 0,97304 ≈ 0,8 / 0,8·1,0...). Diğer T8 vakalarında M > e_min M (C1 40,1 > 35,7; C2 45,9 > 40,9; mid C3 34,9 > 30,6).
- **T4:** 0,3 Pcap, M = 0,05 kap. mantıklı; e_min baskın (ör. C1: e_min M = 553 × 24,24 mm = 13,4 vs M3 = 5,07). Etiket doğru.

## 4. `etabs_single_column_cases.csv` (70 vaka)

- Yineleme yok (anahtar: tasarım+grup+tür+P+M3+M2); T1'de 0,2 Pcap atlanmış (0,5 ve 0,8 var): DOĞRU. Sayılar rapor §5 ile uyumlu (8/12/6/8/8/4/8/8/8 = 70). Sütun başlıkları doğru; kesit etiketi ↔ P değerleri tutarlı (T1 C3: 0,5 Pcap 789,1; 0,8 Pcap 1262,6 → Pcap 1578,2).
- **Y5 (önemli): T2b dedupe kısmen yanlış.** T2b yalnız 350×300 ve 300×250 için var (6 vaka); `mid` C3 300×300 **n = 6 (3 + 3 bar)** için atılmış, gerekçe "kare kesitte T2b ≡ T2a". n = 6'da bar yerleşimi iki eksende simetrik değil (3 bar v yönünde sıralı): M3 ve M2 kapasiteleri farklı (T3b mid C3 P = 0: M3 26,680 ≠ M2 26,778). T2b mid C3 (3 vaka) geri eklenmeli: bu, çubuk-sayısı etkisinin ETABS'te iki eksende sınandığı tek vaka. (C1 300×300 n = 4 için dedupe doğru.)
- **Y4 (önemli): `rol` sütunu.** T2a/T2b P = 0 vakaları (6 vaka) "emin-baskin" etiketli; P = 0'da e_min = 0 (program `pu > 0` koşulu), bu vakalar tersine e_min'den arınmış saf eğilmedir. Rapor L48 "T2 P = 0: ETABS'te e_min kapatılamaz" cümlesi de yanlış sınıflandırma. Düzeltme: "saf-egilme (e_min = 0)" etiketi; T8 C3 0,80 → "emin-baskin". Bu etiket ön kaydın alt-küme raporlamasını doğrudan etkiliyor (§6 "e_min-baskın alt küme ayrıca işaretlenir").

## 5. Rapor §6 ETABS ön kaydı

Olumlu: sonuçtan bağımsız yazılmış (ETABS sonucu yok), vaka başına iki ayrı eşik, "ayrıştırılamadı" kategorisi, alt küme ayrı raporlama, p-değeri yok, yasaklar listesi. Karar kuralı büyük ölçüde testle çürütülebilir.

Eksik/açık nokta (ETABS koşusundan önce kapatılmalı):
1. **Y6 (önemli): "bekleyiş [1,00; 1,05]" V2f'ye dayanıyor mu.** V2f dosyalarında (`v2f/V2F_REPORT.md`, `colcap/colcap.csv`) yalnız program/ETABS oranı var (1,023–1,069); ETABS/fiber-yüzey 1,018–1,035 sayıları önceki Critic'in scratchpad betiğinden; **projede dosya yok**, ve üç satır P ≈ 140–160 kN (düşük eksenel, εt büyük). Bekleyiş [1,00; 1,05] bu üç satırın 1,018–1,035 aralığına ±çevre eklenerek kurulmuş; "yüksek eksenli" vakalar için (T1, T8, T9; ön kayıt metni "tek eksenli/yüksek eksenli") V2f verisi yok. Düzeltme: ya yüzey hesabını betik+CSV olarak projeye koy (V2f satırları için ETABS/yüzey; `colcap.csv` + `v3_handcalc_col.py` yüzey fonksiyonu ile üretilebilir) ya da bekleyişi "yalnız düşük eksenel (P ≤ 0,2 Pcap) tek eksenli" ile sınırla; T1/T8/T9 için bekleyiş yazılmaz.
2. **Kesin karar kuralı boşlukları:** (i) hem ETABS≈program hem ETABS≈yüzey sağlanırsa (program ≈ yüzey olan T1/T2 P = 0 vakaları) ne denir yazılmamış ("her ikisi de" kategorisi); (ii) ETABS ratio'su hassasiyeti (4–5 hane) ön kayıtta değil, L50'de açık iş; hane sayısı yetmezse (≤ 3 hane, D/C 0,3'te ±%0,17) karar eşiği etkilenebilir: kural "ratio 4 hane verilemezse |fark| ≤ %1 yerine ≤ %1 + yuvarlama" gibi ön kayıtlı olmalı; (iii) δns = 1'in ETABS'te nasıl sağlandığı (Sway/Non-sway, lu, PatLLF, k, Cm) ve doğrulanması (ETABS'in raporladığı δns/etkin e_min) ön kayıtta bir ön koşul olarak yazılmalı; sağlanamayan vaka "ayrıştırılamadı"ya değil "geçersiz kurulum"a düşmeli; (iv) tek eksenli P > 0 vakalarda programın e_min'i tek eksende (max) ETABS'in iki eksende eşzamanlı uygulaması ETABS/PROGRAM'ı bilinçli olarak 1'den ayıracaktır: yönü ve beklenen büyüklüğü (minör ≈ P·24,24 mm) önceden yazılmalı ki sapma post-hoc "e_min" ile açıklanmasın.
3. **Toplulaştırma/kapsam:** T1–T9 rol sütunu Y4 düzeltilmeden alt küme raporu hatalı sınıflanır.
4. Post-hoc'a açık nokta: "ayrıştırılamadı" sonucu "sonuç tanımı/ETABS ayarlarına bırakılır" diyor; bu boşluk dolduracak açıklamalar sonuçtan sonra üretilirse post-hoc olur. Önerilen: açıklama adaylarını (φ tanımı, bar konumu/örtü, e_min eşzamanlılığı, PMM interpolasyonu, yüzey ayrıklaştırma) şimdiden listele; sonuç sonrası yalnız o liste sınanır.

## 6. HANDOFF (221) ve SUPPLEMENTARY_INDEX J

- SHA'lar `sha256sum` ile DOĞRULANDI: rapor v2 2d9ab151…4612a ✓, handcalc_results.csv 09e4e89e…6d2526 ✓, etabs_single_column_cases.csv 72cf4c29…3e ✓, betik 1f6c52c6…4272f ✓; sürüm 1 rapor f56a1eb0…bf84 ✓ ve CSV 2c55e3b9…e858 ✓ (handcalc_v1_adim0/).
- Metin uyumu: HANDOFF (221) sayıları CSV ile uyumlu (−%0,43…+%0,96; 1,000–1,661; 180/132/87) **Y1 hariç** (T3b P = 0 1,42–1,66 / 0,42–0,49 yanlış). HANDOFF (220) ve J'nin eski (v1) satırı düzeltilmiş iddiaları taşıyor ("kalan ≈ 7 puan", "ön kayıt eşiği sağlandı") ve "YERİNE GEÇİLDİ" notu yok; küçük: (220) ve J satırı 76'ya "sürüm 2 ile geçersiz kılındı" eklensin. J satırı 77 rapor/CSV/SHA ile uyumlu; Y1'i taşımıyor.

## 7. Yeni bulgular (önem sırası, satır numaralı düzeltme)

### Önemli
- **Y2.** T9 0,40 Pcap rampa dışı (§3 tablo). Rapor L23, L28 ("T6 ve T9 ile ... boşluk kısmen kapandı" cümlesi yalnız 0,30 için geçerli), betik L243 yorumu; CSV T9 yükleri. Düzelt: 0,25/0,30 (C3 için 0,22/0,27) veya her kesite rampadan 2 nokta; "T9 yarısı plato" notu.
- **Y3.** T4'ün +%0,96 sapması köşe mekanizması değil (T4 P = 0,3 Pcap, φPn,max'tan uzak; sapma kesite göre değişiyor: 0,0002–0,0096, ort C2 / big en büyük). Neden doğrulanmadı (aday: ColCurve doğrusal enterpolasyonunun φ rampası kıvrımı/εt = 0,0021 civarı, T9 tablosuna göre 0,3 Pcap rampa içinde/yakın). Rapor L26: "en büyük sapmalar T1 ve T4" cümlesinden sonra mekanizma paragrafını yalnız T1'e bağla; T4'ü "açıklanmadı" yaz.
- **Y4.** `rol` etiketleri (T2 P = 0 yanlış "emin-baskin"; T8 C3 0,80 "kapasite" yerine e_min-baskın). Rapor L48; CSV `rol` sütunu 6 + 1 satır.
- **Y5.** mid C3 n = 6 için T2b'yi (3 vaka) geri ekle; rapor L47 gerekçesini "yalnız n = 4 kare kesitte" yap. Toplam 73 vaka.
- **Y6.** ETABS/yüzey bekleyişi dosyasız ve düşük-eksenel üç satıra dayalı (§5-1).

### Küçük
- **Y1.** L27 ve HANDOFF (221) T3b P = 0 aralığı (§2).
- L38 "4 vaka" / L43 "3 vaka" tutarsızlığı (yüzey için 3).
- Betik `dcr_def(sx, sy, ...)` ölü `sy` parametresi.
- Yeni T3b/T9/T8/T4 ayrıntıları için bağımsız kontrolüm kapsamı dar: 1 D/C (yüzey, −%0,55 sapma) ve T9 εt (4 kesit × 6 yük); EL-TANIM için bu turda yeniden hesaplama yapmadım (önceki tur 4 vaka ±%0,002 geçerli); T9/T8/T3b EL-TANIM sayıları kaynak betikten (programla ±%1) olduğu için ayrıca kanıtlanmış değil.

## 8. ETABS aracı yazımına geçilebilir mi

**Evet, paralel başlanabilir; ETABS koşusu (IA oturumu) öncesinde Y2, Y4, Y5, Y6 ve §5-2 maddeleri kapatılıp vaka listesi + ön kayıt dondurulmalı.** Araç yazımı (OAPI tek çubuk, uç kuvvet, ratio 4–5 hane, ayar dökümü) bu düzeltmelerden bağımsızdır. IA onayı olmadan ETABS turuna geçilmez (kural 10).

Kısa özet: hüküm KOŞULLU ONAY. En önemli bulgular: T9 0,40 Pcap rampa dışı; T3b P = 0 aralığı (1,25–1,66, yüzey 0,42–0,56) yanlış yazılmış; T4 sapması köşe mekanizması değil; `rol` etiketi (P = 0 e_min yok) ve mid C3 T2b eksik; ETABS/yüzey bekleyişi proje dosyasına bağlı değil.
