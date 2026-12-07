# V3 kolon el hesabı: Adım 0 (program ↔ el hesabı; ETABS turu BEKLİYOR). BULGU DEĞİL; Critic + IA onayı bekler.

**Sürüm 2 (2026-12-06, Critic `06_Review_Audit/Review_v3_handcalc_critic.md` KOŞULLU ONAY sonrası).** Sürüm 1 (156 vaka) `../handcalc_v1_adim0/` altında saklıdır. Sürüm 2: 240 vaka (156 + 84 yeni), düzeltilmiş cümleler, tanım-bağlı ön kayıt, yenilenmiş ETABS vaka listesi (70 vaka), ETABS ön kaydı (§6).

Üreten: `03_Code_Execution/tools/v3_handcalc_col.py`; veri: `handcalc_results.csv` (240 vaka), `tests_input.csv`, `tests_out/colcap.csv` (program), `probe_out/`, `run_log_v2.txt`. Program tarafı: mevcut `Ex3ColCap.exe` (V2f aracı; program kodu DEĞİŞMEDİ). Plan: `03_Code_Execution/V3_HANDCALC_PLAN.md` (§3b, Adım 0).

## 1. Yöntem
- 4 tasarım (V3-4 `6,0,3,0,1,1,1,2,0,1,1,3`; `mid`; `big`; `ort`) × 3 kolon grubu (C1–C3) = 12 kesit (b×h, fc, N çubuk, Ø programın ColCap çıktısından). Tasarım havuzunda çubuk sayısı 4 veya 6'dır (N = 8 bu tasarımlarda yok). Yük şiddetleri el hesabı kapasitesine oranlıdır.
- Üç D/C: **PROGRAM** (Ex3ColCap, δ = 1, e_min dahil); **EL-TANIM** (programın D/C tanımı: iki eksenli doğrusal toplam, radyal ölçek; ACI 318M-14 22.2 / 22.4.2.1 / 21.2.2 ile bağımsız Python kodu); **EL-YÜZEY** (gerçek P-Mu-Mv yüzeyi, fiber integrasyon, eğik tarafsız eksen, radyal OL/OC; ETABS tanımına yakın).
- e_min tabanı 15,24 mm (programla aynı; ACI 318M SI formu 15 mm). e_min'in tüm kolonlara uygulanması ETABS/program davranışıdır, ACI zorunluluğu olarak sunulmaz (ACI'de madde δns büyütme hesabının içindedir).

## 2. Sonuçlar (betimsel; 240 vaka)
| Vaka | n | PROGRAM / EL-TANIM | PROGRAM / EL-YÜZEY | EL-TANIM / EL-YÜZEY | PROGRAM / EL-YÜZEY, yalnız V3-4 kesitleri |
|---|---|---|---|---|---|
| T1 saf eksenel (e_min) | 36 | 1,0000–1,0093 | 1,0000–1,0093 | 1,0000 | 1,0000–1,0093 (n=9) |
| T2a tek eksenli M3 | 36 | 0,9976–1,0019 | 1,0000–1,1675 | 1,0000–1,1673 | 1,0000–1,1595 (n=9) |
| T2b tek eksenli M2 | 36 | 0,9976–1,0017 | 1,0000–1,1735 | 1,0000–1,1729 | 1,0000–1,1735 (n=9) |
| T3 çift eksenli (M3:M2 = 4:3) | 24 | 1,0001–1,0015 | 1,0625–1,1794 | 1,0622–1,1791 | 1,1168–1,1794 (n=6) |
| T3b çift eksenli 1:1 (P = 0 ve 0,2 Pcap) | 24 | 1,0000–1,0002 | 1,0676–**1,6612** | 1,0673–1,6612 | 1,1213–1,6554 (n=6) |
| T4 küçük M (0,05 kap., 0,3 Pcap) | 12 | 1,0002–1,0096 | 1,0109–1,0642 | 1,0013–1,0635 | 1,0162–1,0380 (n=3) |
| T6 gerilme-kontrollü yüksek M (φ = 0,90 plato; 0,05 ve 0,12 Pcap) | 24 | 1,0000–1,0001 | 1,0282–1,1104 | 1,0282–1,1103 | 1,039–1,108 (n=6) |
| T8 yüksek eksenel (0,65–0,80 Pcap) + M (0,5 kap.) | 24 | 1,0000–1,0011 | 1,1107–1,1556 | 1,1104–1,1552 | 1,121–1,1454 (n=6) |
| T9 φ rampası içi (0,30–0,40 Pcap, M = 0,9 kap.) | 24 | 0,9957–1,0022 | 1,0104–1,1060 | 1,0103–1,1059 | 1,0118–1,106 (n=6) |

- **Program ↔ kendi tanımının bağımsız kodu (EL-TANIM):** 240 vakanın hepsinde fark −%0,43 … +%0,96 (≤ %1; > %1 sapma 0). En büyük sapmalar T1 (+%0,93) ve T4 (+%0,96). Bu sonuç yalnız **tanım-eşleşmeli** karşılaştırma içindir (kodlama doğrulaması); "program sağlam" hükmü EL-YÜZEY'e genellenmez.
- **+%0,93/+%0,96 sapmanın mekanizması (Critic doğruladı, HESAP + program kodu okuması):** programın `ColCurve` 160 noktalı c ızgarası φPn,max köşesinde momenti ≈ %9 düşük kaydediyor (V3-4 C3, h = 250: 33,4 vs 36,8 kN·m); e_min ışını köşeye çarptığında D/C, P/φPn,max'ın %0,93 üstüne çıkıyor. Sapma P'den bağımsız ve muhafazakâr yönlüdür. Genel üst sınır bilinmiyor; yeni T4 (+%0,96) ve T8 (≤ +%0,11) vakaları köşe bölgesini kısmen örnekledi.
- **Program ↔ fiber yüzey (EL-YÜZEY):** program her vakada yüzey D/C'sine eşit ya da büyük (1,000–1,661). EL-YÜZEY'e göre %1 eşiği 240 vakanın 180'inde, %5 eşiği 132'sinde, %10 eşiği 87'sinde aşılıyor. Fark iki eksenli yükte ve e_min'in diğer eksene eklendiği durumda ortaya çıkıyor; en büyük fark 1:1 çift eksenli yükte (T3b: P = 0'da 1,42–1,66; programın D/C 0,70'i, yüzey D/C'si 0,42–0,49). Yani programın doğrusal toplamı çapraz eğilmede fiber yüzeye göre belirgin muhafazakârdır (bu test kesitlerinde).
- **Yük bölgesi:** program D/C'si ≥ 0,9 olan vaka 61, ≥ 1,0 olan 25 (en büyüğü 1,085, T9); T6 ve T9 ile Critic'in belirttiği "D/C ≥ 1 ve φ rampası" boşluğu kısmen kapandı.
- **e_min mekaniği:** program e_min'i bir eksende, tek tek uygular (max(a, b)); tek eksenli talepte diğer eksene e_min momenti ekleyen varyant (b) iki eksenli doğrusal toplamla birleşir. PROGRAM ile EL-TANIM bunu aynı üretiyor. ETABS PMM kuvvetlerinde (V2f) ETABS'in de diğer eksene e_min'i eşzamanlı eklediği görülmüştür (minör ≈ 3,7–4,0 kN·m = P·24,24 mm); ACI "her eksen için ayrı" ifadesi bu okumaya izin verir ama belirsizdir.

## 3. V3'teki 1,26 ve yüzey hipotezi (Critic K1 düzeltmesi)
- 1,260 sayısı doğrudur: G13/E10, C3, kat 2; program (muafiyetsiz) 0,53432 / ETABS 0,42419 = 1,2596, aynı kombinasyon ve eleman. Muafiyetli program değeri 0,51811 → 1,2214.
- Bu rapordaki en büyük program/yüzey oranlarıyla (1,179 T3; 1,66 T3b) **çıkarma/karşılaştırma geçerli değildir**: farklı yük, farklı payda (fiber yüzey vs ETABS), oranlar çarpımsaldır. Önceki sürümdeki "≈ 7 puan açıklanmadı" cümlesi geri çekildi.
- V2f'nin ETABS PMM kuvvetli 3 satırında (tek tasarım, tek kesit tipi, neredeyse tek eksenli): program/ETABS 1,03–1,07; ETABS/fiber-yüzey 1,018–1,035; program/fiber-yüzey 1,069–1,088. Yani ETABS yüzeyi fiber yüzeye eşit değildir ve yüzey hipotezi program/ETABS farkını gerçekte olduğundan fazla öngörür. Aynı kuvvetlerde kapasite tarafı fark ≈ 1,07'ye kadar. V3a'da çubuk sayısı N = 4'te program/ETABS 1,02–1,07, N = 8'de 0,998–1,014.
- 1,26 (muafiyetli 1,22), kapasite tarafı farkının (≈ 1,07) çok üstündedir. **ÇIKARIM (Critic, kesin değil):** kalan çarpanın büyük kısmı büyük olasılıkla talep tarafıdır (δns/e_min). G13/E10'un ETABS PMM kuvveti okunmadan ayrıştırılamaz; Adım 0 δ = 1 ile yapıldığından bu bileşene dokunmuyor.

## 4. Sınırlar (yapılamaz iddialar)
- "Program doğrulandı" DENMEZ. Bağımsızlık sınırı: el hesabı betiğini programın kaynağını okuduktan sonra aynı ajan yazdı; φ eğrisi, β1, εcu, Pn,max ACI maddelerinden kodlandı; bar yerleşimi, e_min tabanı, "her kolonda e_min" ve radyal-doğrusal toplam tanımı **programla uyum kabulüdür**, ACI'den türemiş doğruluk değildir. Azaltıcılar: Critic'in bağımsız ızgara integrasyonu (4 vaka: EL-TANIM ±%0,002; EL-YÜZEY +%0,04–0,08; bu kod da ortak kabulleri taşır), IA'nın Excel/el kontrolü, ETABS tek-kolon turu.
- Bar yerleşimi (örtü 60 mm bar ağırlık merkezine, çevre deseni) programın kuralıyla aynıdır (girdi kabulü, hesap değil). ETABS'ten yalnız çubuk sayısı ve alanı geri okunmuştur (4 × 314 mm², V2F_ERRATA #1); çubuk konumu/örtü ETABS'ten okunmamıştır (cover eşlemesi V3a'da ÇIKARIM).
- Bu raporda ETABS D/C YOKTUR. "Program ETABS'ten muhafazakâr" veya "farkın nedeni budur" denmez. Program, fiber yüzeye göre muhafazakârdır (bu testlerde); ETABS'e göre muhafazakârlık (N = 8'de 0,998–1,002 satırları var) genellenemez.
- Kapsanmayanlar: **T5 (narin kolon, δns) kapsam dışı olduğundan Adım 0, V3-4'teki 1,26'nın (muhtemelen) baskın bileşenini sınamaz.** ColCap δ = 1 kullanır. N = 8 çubuk bu tasarımlarda yok (N = 6: `mid` C3, `big`). Çekme (Pu < 0) ve D/C > 1,1 bölgesi yok. Yalnız 4 tasarımın kesitleri; keyfi kesit/ρ taranmadı.
- Test yükleri: 240 vakada D/C ≤ 1,085; D/C ≥ 0,9 olan 61, ≥ 1,0 olan 25. Moment varken 0,65–0,80 Pcap yalnız T8'de (M = 0,5 kap.).
- Fiber yüzey 72 açı örneklemesi, radyal ölçek bisection 26 adım; bağımsız ızgara kodu 3 vakada +%0,04–0,08 farklı çıktı (Critic, 2026-12-06); yüzey D/C hassasiyeti ≈ %0,1–0,5 tahmini bununla desteklenir (yeterli dayanak değil).
- 240 vaka bağımsız 240 kanıt değildir (aynı 12 kesit; yükler orantılı). Eski bağımsız çapa kaydı `04_Results/ex3/v3a/colsens/PM_ANCHORS_HAND.md` (Po, φPn,max, dengeli nokta; ETABS kapasite momenti el eğrisinin %92–98,5'i) bu işin öncülüdür; yüzey/ETABS karşılaştırması ETABS turunda ona bağlanacaktır.

## 5. ETABS tek-kolon turu (vaka listesi: `etabs_single_column_cases.csv`, 70 vaka; sürüm 1'in 40 vakalık listesi `etabs_single_column_cases_v1_40.csv`)
- Kesitler: V3-4 C1 300×300, C2 350×300, C3 300×250 (fc 40, 4 Ø20) ve `mid` C3 300×300 (fc 30, **N = 6**, çubuk sayısı etkisi). Kare kesitte T2b ≡ T2a olduğundan T2b atlandı (6 yinelenen vaka çıkarıldı); T1'de 0,2 Pcap atlandı (0,5 ve 0,8 kaldı).
- Vaka türleri: T1 (8), T2a (12), T2b (6), T3 (8), T3b (8), T4 (4), T6 (8), T8 (8), T9 (8). "rol" sütunu: *emin-baskin* (T1, T4, T2 P = 0: ETABS'te e_min kapatılamaz), *iki-eksen*, *kapasite*.
- Sütun etiketi düzeltildi: M3 = u ekseni (derinlik h), M2 = v ekseni (derinlik b); C3'te h = 250 < b = 300, yani M3 zayıf eksendir.
- **Eksik/ayrı iş:** (i) **T5 δns** (≥ 3 narinlik, lu = 3 000/4 000/5 000 mm, βdns ayarı): programın DeltaNs fonksiyonunu çağıran salt-okunur bir araç gerekir (ColCap δ = 1); bu yeni araç IA onayı ister (program kodu değişmez). (ii) **N = 8** çubuk vakaları: program tarafı (ColCap) tasarımdan geldiği için ColCap ile üretilemez; V3a N = 8 satırları yeniden kullanılabilir (ayrıca planlanmalı). (iii) **G13/E10 (ve H2, H3) gerçek ETABS PMM kuvvetleri**, V2f yöntemiyle okunmalı (IA'nın ETABS oturumu); bunsuz "1,26'nın nedeni" iddiası kurulamaz. (iv) ETABS ratio'su 4–5 ondalıkla alınmalı (3 hane yuvarlama D/C ≈ 0,5'te belirsizlik ≈ %0,1–0,2; ETABS çıktı hassasiyeti teyit edilecek). (v) ETABS ayarları kayda geçecek: Sway/Non-sway, PatLLF, lu faktörü, φ, e_min.

## 6. ETABS turu ÖN KAYDI (ETABS sonuçları görülmeden, 2026-12-06 yazıldı; sonuç görüldükten sonra değiştirilmez)
**Karşılaştırma:** her vaka için ETABS D/C'si (ETABS tek elemanı, uç kuvvet girişi) PROGRAM, EL-TANIM ve EL-YÜZEY ile oranlanır; oran ETABS/X.
**Kararlar (vaka başına, tanım-bağlı):**
- |ETABS/PROGRAM − 1| ≤ %1 → "bu vakada ETABS ≈ program".
- |ETABS/EL-YÜZEY − 1| ≤ %1 → "bu vakada ETABS yüzeyi ≈ fiber yüzey".
- Her ikisi sağlanmazsa → "bu vakada ayrıştırılamadı" (sonuç tanımı/ETABS ayarlarına bırakılır; SE tartışması IA kararıdır).
**Beklenti (V2f, N = 4, neredeyse tek eksenli; yalnız tek eksenli/yüksek eksenli vakalar için):** ETABS/EL-YÜZEY ∈ [1,00; 1,05] (V2f gözlemi 1,018–1,035). İki eksenli (T3, T3b) ve N = 6 vakalar için ETABS/yüzey **beklentisi yazılmaz** (V2f verisi yok); bunlar keşif amaçlıdır.
**Toplulaştırma:** "rol" ve vaka türü alt kümeleri ayrı raporlanır (min/medyan/maks; p-değeri yok). Tüm 70 vaka tek hükümde birleştirilmez. e_min-baskın alt küme ayrıca işaretlenir (ETABS'te e_min kapatılamaz).
**δns:** bu tur δns'yi sınamaz; T5 ayrı turdur ve ayrı ön kayıt ister.
**Yasaklar:** "program doğrulandı", "ETABS ≈ fiber yüzey" (genel), "program ETABS'ten muhafazakâr", "1,26'nın nedeni kapasite tarafıdır".

## 7. Sıradaki adımlar
1. Critic'in yeniden turu (isteğe bağlı: bu sürümün yalnız düzeltme kontrolü); IA'nın Excel/el kontrolü (3–4 vaka).
2. ETABS tek-kolon aracı (OAPI, tek çubuk eleman, uç kuvvet; program kodunu değiştirmez) + IA'nın ETABS oturumu: 70 vaka + G13/E10 (H2, H3) ETABS PMM kuvvetleri.
3. T5 için DeltaNs'li salt-okunur araç (IA onayı).
4. Köşe kesikliği (ColCurve c ızgarasına φPn = φPn,max kök noktası) ve doğrusal toplamın çapraz eğilmede %66'ya varan muhafazakârlığı için PCR / "Safety Error" ya da yüzey tabanlı kapasite kararı IA'nındır; bu rapordan otomatik çıkmaz.
