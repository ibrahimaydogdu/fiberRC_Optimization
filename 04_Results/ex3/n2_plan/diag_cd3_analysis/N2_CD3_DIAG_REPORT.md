# N2 CD3 üst-bant teşhisi (post-hoc; 2026-12-03)

**Etiket:** teşhis; doğrulama değildir, makale bulgusu değildir. Program, eşikler, kapılar DEĞİŞMEDİ (program değişikliği N3 gerektirir). 6/6 `t2diag` koşusu çıkış 0, DONE (`../diag_cd3/`; SHA: `DIAG_OUTPUTS_SHA256SUMS.txt`). stderr her koşuda aynı 66 bayt `Cannot open file ... fileName = .Y_` (N2 koşusundaki mesajın aynısı; etkisi doğrulanmadı). Kolon verisi ETABS-DOĞRUDAN (`Concrete Column PMM Envelope`, `Design Summary`, `Overwrites`); kapasite karşılaştırması **HESAP** (aşağıdaki elle betik, yaklaşık).

## 1. Bulgu
| Satır | Kesit, donatı | ETABS P (kN) | M major / minor (kN·m) | ETABS D/C | Program D/C | Program/ETABS | Elle doğrusal toplam | Elle SRSS |
|---|---|---|---|---|---|---|---|---|
| N2-B C3 E10 G02 | 400×300, 4Ø20 | 79,5 | 33,0 / 25,8 | 0,548 | 0,774 | **1,41** | 0,79–0,82 | 0,56–0,60 |
| N2-D C3 E12 G03 | 300×350, 4Ø20 | 75,7 | 33,4 / 21,4 | 0,492 | 0,721 | **1,47** | 0,81–0,84 | 0,57–0,62 |
| N2-F C3 E18 G07 | 250×300, 4Ø20 | 69,6 | 23,8 / 17,3 | 0,603 | 0,713 | **1,18** | 0,79–0,82 | 0,56–0,60 |
| N2-B C2 E13 G20 | 250×450, 4Ø20 | 140,5 | 73,2 / 3,4 | 0,593 | 0,643 | 1,09 | 0,73–1,37* | 0,67–1,34* |
| N2-D C2 E15 G11 | 300×300, 4Ø20 | 141,1 | 50,2 / 3,6 | 0,673 | 0,683 | 1,02 | 0,82 | 0,77 |
| N2-F C2 E13 G10 | 250×300, 4Ø20 | 140,4 | 40,8 / 3,5 | 0,594 | 0,578 | 0,97 | 0,71–0,87* | 0,64–0,81* |
(*) eksen eşleşmesi belirsiz: iki seçenek aralığı; C2 satırlarında tek eksen baskın.

## 2. Yorum (HESAP düzeyi; ETABS yüzey tanımı doğrulanmadı)
- Program/ETABS oranı, **iki eksende de anlamlı moment** olan satırlarda (C3: M major ≈ 1,3–1,4 × M minor) büyük, tek eksen baskın satırlarda (C2: M minor ≈ %3–5) ≈ 1. Rüzgâr oturumunda (tek eksen baskın) fark 1,0–1,05.
- Programın biaksiyel kuralı **doğrusal toplam** (V3A_REPORT: bağımsız kodla 4 hane yeniden üretildi). Elle hesapta doğrusal toplam programın D/C'sine yakın (0,79–0,82 ↔ 0,774; N2-D'de programdan %10 yüksek: elle kapasite yaklaşıktır), SRSS ise ETABS'e yakın (0,56–0,60 ↔ 0,548; N2-F 0,56–0,60 ↔ 0,603). İki eşit eksen için doğrusal toplam/SRSS = √2 ≈ 1,41: gözlenen 1,41 ve 1,47 bu sınırla uyumlu.
- Önceki "kalan %2–7 kapasite farkı" ve "ETABS/elle-uni ×1,02" (V3a) tek eksen baskın satırlar içindi; bu bulgu o aralığın dışında kalan biaksiyel satırları açıklar. Bu, V3A_REPORT §açık madde "ETABS biaksiyel yüzey tanımı"na kısmi katkıdır, onu kapatmaz.
- ETABS Overwrites: Non Sway, Dns/Cm = 0, MinEcc "Program Determined", LLRF 0; K = 1. Minimum eksantrisitenin ETABS'te uygulanıp uygulanmadığı bu çıktıdan **doğrulanmadı**.

## 3. Sınırlar
Elle kapasite: dikdörtgen gerilme bloğu, yalnız 4 köşe donatısı, bar merkezi 60 mm, φ ACI 21.2.2 deformasyona bağlı, eksen eşleşmesi iki seçenekle denendi; ETABS PMM yüzeyi ile birebir karşılaştırma yapılmadı. 3 C3 satırı + 3 kontrol satırı; istatistik/genelleme yok; yalnız G oturumu, P00, lifsiz. Yüzey tanımını doğrulamak için ETABS Section Designer yüzey noktası veya CSI doküman okuması gerekir (yapılmadı).

## 4. Sonuç ve karar noktası
CD3-A KALDI (N2-B, N2-F) **güvenli (muhafazakâr) yönde**, nedeni büyük olasılıkla biaksiyel doğrusal-toplam kuralı (HESAP). Kapı gevşetilmez, program değiştirilmez. Seçenekler IA'da: (a) makalede "KALDI, program muhafazakâr; neden biaksiyel kural farkı (HESAP)" sınırlaması; (b) N3: biaksiyel kuralın yüzey/SRSS tabanlı alternatifi (program değişikliği, yeni regresyon, kampanya sonrasına kalır). Öneri (a); (b) kampanyayı geciktirir ve ön kayıt gerektirir.
