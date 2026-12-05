# Critic incelemesi: Ö3 (makalede Örnek 2) fiyat x fR duyarlılık analizi (ATO lifli, 80 koşu)

Tarih 2026-12-05. İncelenen: `03_Code_Execution/tools/ex3_sens_stats.py`, `04_Results/ex3/campaign/analysis/sens_stats.md`, `sens/out/` (80 CSV), `out/` (kampanya), `price_fr_fixedsection.md`, `ASDUMP_REPORT.md`, `RUN_EX3_SENS_PRICE_FR.bat`, `EX3_CAMPAIGN_PREREG.md` (madde 5-6), HANDOFF (207). Program kodu, veri, git değiştirilmedi.

## KARAR: KOŞULLU ONAY (ek materyal olarak; ana metne yalnız aşağıdaki sınırlı dille)

Sayılar doğru ve yeniden üretildi. Betikte sayısal hata yok. Koşullar: (K1) HANDOFF (207) "eşik" yorumunun yumuşatılması, (K2) p-değerlerinin değil sayımların (10/10) öne çıkarılması, (K3) fR x2 için "duyarlılık noktası" dili, (K4) rapora iki eksik notun eklenmesi (aşağıda).

## 1. Betik doğruluğu

Kendi yeniden hesabım (ayrı betik, kendi ayrıştırıcım; 80 + 30 + 30 CSV) hücre özetiyle birebir örtüştü:

| Ayar (fR, TL/kg) | Benim: benzersiz en iyi değerler | fibreZero | Rapor |
|---|---|---|---|
| 1, 0 | 449 588 (10/10) | hepsi False | uyuyor |
| 1, 10 | 454 033 / 454 149 | hepsi False | uyuyor |
| 1, 20 | 456 329 / 456 403 | karışık (2 True değil, 8 True) | uyuyor (8/2) |
| 1, 40 | 456 329 | hepsi True | uyuyor |
| 2, 0 / 10 / 20 / 40 | 436 578-437 094 / 441 378-441 597 / 445 953-445 974 / 454 220-455 045 | hepsi False | uyuyor |

- Başlık/sonuç ayrıştırma: `kv()` (ex3_sens_stats.py:9-10) çift-çift anahtar-değer okur; `L[2]` başlık, `L[3]` sonuç satırı. Dosyada satır 1-2 DLL SHA ve bayrak, 3 `method,...`, 4 `Fpen,...` olduğundan (CSV incelemesi) indeksler doğru. Kırılgan (satır numarasına bağlı) ama bu 110 dosyada doğru. Not: satır 1-2 (DLL SHA'ları ve bayraklar) 80 sens CSV'de tek tip (2 benzersiz satır) ve kampanya `EX3_ATO_plain_fr1.00_fp90_run01.csv` ile md5 olarak aynı. Yani aynı donmuş ikili/ayarlar (bat ile tutarlı).
- best = `feasible_history` min (satır 15): kendi hesabımda `min(hv)` her 80 koşuda sonuç satırındaki `Fpen`/`cost` ile eşit (Fpen != best sayısı 0). Yani en iyi = final; sorun yok. T=0 ve FE=10000 bütünlük kontrolü (satır 28) doğru.
- fibreZero okuma (satır 17: `r.get("fibreZero")=="True"`) doğru; benim sayımla aynı.
- Tohum eşleştirme: sens tohumları 5001-5010; kampanya plain koşu 1-10 tohumları 5001-5010 (CSV başlığı `seed`). Eşleştirme nominal; lifsiz referansın tüm değerleri aynı olduğundan (aşağıda) eşleştirmenin sonuca etkisi yok. `p10 = [plain[i] for i in 1..10]` doğru.
- MWU: `alternative="two-sided"` (satır 39). Holm (satır 42-43): bağlı p'lerde `holm[pv]` sözlüğü aynı anahtarı üzerine yazar; sıralı artan olduğundan bağ grubuna en büyük (muhafazakâr) değer atanır. Elle doğruladım: p sırası 1.59e-5, 4x 2.43e-5, 3.32e-5, 0.167, 1; Holm = 8x1.59e-5=1.27e-4; 7x2.43e-5=1.70e-4; 3.32e-5 için 6'lı çarpan 1.99e-4 DEĞİL, sıralı konumuna göre ... (cumulative max uygulaması 1.70e-4'te kalıyor; raporda 0.00017). Dikkat: 3.32e-5 beşinci sırada (i=5), çarpan 3 -> 1.0e-4 < önceki 1.70e-4 -> 1.70e-4. Rapor ile tutarlı. Sonuç: Holm doğru uygulanmış.
- A12 (satır 40): "P(lifli < lifsiz) + 0,5 bağ"; etikete uygun, yön doğru (maliyette küçük iyi). x1/fp20: 8 bağ (0,5x80/100=0,40) + 2 koşu lifsizden pahalı (456 403 > 456 329): 0,40 doğru.
- Lifsiz referansın 30 koşuda tek değere (456 328,855) düşmesi: kendi hesabımla doğrulandı (30/30, benzersiz değer 1). Sorunlar:
  1. MWU bu durumda neredeyse "sabite karşı işaret testi"ne dönüşür (bağlarla asimptotik tahmin; p=2.43e-5, tam permütasyon p'si ~1.1e-5 mertebesinde, sonuç sınıfı aynı). p-değerinin sayısal hassasiyeti (1e-5 mertebesi) anlam taşımaz; "10 koşunun 10'u lifsiz sabit değerin altında" ifadesi daha dürüst ve yeterlidir. (K2)
  2. Referansın sıfır varyanslı olması 10 tohumlu ATO'nun lifsiz için aynı çözüme yakınsadığını gösterir; bu o çözümün "optimum" olduğunu göstermez. Lifli kolun lifsiz uzayı kapsayıp daha ucuz noktalar bulması (fp0, fr1: 449 588 < 456 329) lifsiz ATO yanıtının uzay içindeki gerçek en iyi olmadığını gösterir, ya da lifli kolda farklı kombinatoryal yollar açıldığını. Hangisi olduğu DOĞRULANAMADI (lifsiz uzay x lifli uzayda aynı değişkenlere eşlenip lifli çözümün lif=0'a projeksiyonu uygun mu, test edilmedi).
- Önkayıt uyumu: PREREG satır 48: "ek materyal duyarlılıkları aile dışı betimseldir". Betik 8 testli Holm ailesi kurmuş ve Holm p'si yazmış. Bu önkayıttan sapma değil (daha muhafazakâr) ama "aile dışı betimsel" ile çelişmesin diye rapora "p'ler betimsel, aile dışı, ön kayıt dışı Holm 8" notu eklenmeli (K4a). PREREG satır 49: "90 -> 0 TL/kg (5-6 nokta)": burada 4 fiyat (40/20/10/0) + kampanya 90; fR x2 için 90 ve 60 noktası yok (K4b).
- İkincil: `ex3_sens_stats.py` rapor metni ASCII; sens_stats.md UTF-8 geçerli. `price_fr_fixedsection.md` UTF-8 değil (Windows-1252 baytları, örn. satır 3 "donat?"); okuma sorunu çıkarır, makale ekine konmadan önce kodlama düzeltilmeli (düşük öncelik).

## 2. 90 TL/kg ana serisi ile ilişki; fp0 satırları; sabit-kesit tutarlılığı

- Ana seri (90 TL/kg, fR x1): lifli ATO 30/30 koşuda lif=0 ve 456 329 TL (kendi hesabım: fp90 fibre 30 koşu, fibreZero hepsi True, tek değer 456 329). Duyarlılık bunu değiştirmez; yalnız "lif seçimi 90 TL/kg'da değil, bu aramada x1'de 20 TL/kg ve altında başlıyor, x2'de 40 TL/kg'da bile var" sonucunu ek olarak verir. İlişkilendirme önerisi: ana seri = ÇŞİDB 90 TL/kg, x1 (tek ana sonuç); duyarlılık = aynı ikili, aynı ATO, aynı 10 tohum, fiyat/fR ekseninde 8 nokta; tek tabloda "90 (ana seri, n=30)" satırıyla birlikte, dil: "bu aramada, bu noktalar".
- fp0 satırları ("lifli uzay lifsiz uzayı kapsar") doğru: doz=0 seçeneği vardır ve fp40/fr1'de 10/10 koşu lifsiz değeri (456 329) birebir veriyor; yani lifli kol lif=0'da lifsizi yeniden üretiyor. Yazım doğru. Eksik not: bu yalnız kolun lif=0 kolunda aynı tasarımı üretebildiğini, fp0 sonucunun (-%1,48 / -%4,33) fiziksel bir senaryo değil "lif bedava" sınır durumu olduğunu belirtmek gerekir. Fp0 makalede kullanılırsa "alt sınır/üst kazanç tavanı" etiketi şart.
- Sabit kesitle tutarlılık (price_fr_fixedsection.md ile kıyas):
  - fR x1, fp40 ve fp20: sabit kesitte net maliyet +%1,67-+%3,40 (fp40), +%0,55-+%1,17 (fp20) (lifli pahalı). Aramada fp40: 10/10 lif=0, fp20: 8/10 lif=0 ve lif seçen 2 koşuda maliyet 456 403 > 456 329 (daha pahalı). Tutarlı.
  - fR x1, fp10: sabit kesit break-even 9,5-10,8 (net ~0, -%0,05...+%0,06); arama -%0,50 ve 10/10 lif>0. Arama sabit-kesit hesabın ötesinde (~%0,5) kazanç buldu; bu fark kesit/sınıf değişkeninden gelir (aşağıda). Tutarsızlık değil, ama sabit-kesit break-even "eşik"i tek başına açıklamaz.
  - fR x2, fp40: sabit kesitte net +%0,91...+%1,73 (lifli pahalı; break-even 23,6-26,4 TL/kg, yani 40 üstünde), aramada -%0,46, 10/10 lif>0. Bu sabit-kesit sonucuyla ÇELİŞKİLİ GÖRÜNÜR ama çelişki değil: arama kesiti değiştiriyor. Kanıt: bu hücrede en iyi `x` vektörü `4,0,3,0,1,1,1,1,0,0,0,3,1,3,1,4/5` (EX3_ATO_fibre_fr2.00_fp40_run03.csv, satır x), kampanya ortak noktası `5,0,3,0,1,1,2,1,0,0,0,1` (ASDUMP_REPORT.md Tasarım satırı) ile farklı (ilk ve yedinci değişken küçük). Yani lifli kol bu fiyatta farklı bir kesite gidiyor; sabit-kesit break-even eşiği bu durumda "lif seçilir" için ölçüt DEĞİL. HANDOFF (207) "sabit kesit break-even ile aynı büyüklük mertebesi" ifadesi fR x1 için kabul edilebilir (10 vs 20-10 arası), fR x2 için DESTEKLENMİYOR (sabit break-even ~24-26; aramada 40'ta lif seçiliyor).
  - Kesit/sınıf değişiminin hangi bileşenden (kalıp, beton, donatı, kolon) kazanç getirdiği ölçülmedi; maliyet ayrıştırması sens koşuları için yapılmadı. DOĞRULANAMADI.

## 3. fR ölçeğinin uygulanışı ve savunulabilirliği

- Uygulama: `FibreTable.vb:55-62` `MakeBeamFibre(..., fRScale)` tablo fR1 ve fR3'ü `fRScale` ile çarpar (`FR1 = a*fRScale, FR3 = b*fRScale`); `Ex3Problem.vb:89` bunu kiriş lifine uygular. Kod açıklaması: "sheet values are test means, not verified characteristic values: sensitivity factor". fR2/fR4 (varsa), fc, doz, fiyat ve tipin kendisi çarpılmıyor; yani yalnız fR1, fR3 birlikte ölçekleniyor; fR3/fR1 oranı sabit kalıyor (fiziksel olarak lif tipi/doz değişimi bu oranı da değiştirir).
- x1: yayınlanmış ham veri ortalamaları (Venkateshwaran 2018 + Chen 2021; ana seri). Test ortalaması karakteristik değil: EN 14651 karakteristik fR (%5 fraktil) ortalamadan genellikle düşüktür, yani x1 bile iyimser kenar olabilir; bu x1'in kendisinin "gerçekçi/iyimser" olduğuna dair kanıt yok.
- x2: fiziksel olarak kaynağa bağlı DEĞİL (price_fr_fixedsection.md satır 68). Aynı doz ve tipte fR1/fR3'ün iki katı, bir tip/doz hattının makul sınır değeri değil (lif tipi/doz arttıkça fR gerçekten artar ama bu doz ekseninde zaten ayrı değişken; doz sınırları 20-40/25-35). Savunulabilirlik: yalnız "daha etkili lif/daha verimli matriks" varsayımı; verisi yok. Yani x2 = duyarlılık noktası, öngörü/gerçekçi senaryo değil. Önerilen dil: "fR değerleri tablodaki değerin 2 katına çıkarıldığında (kaynaklı bir malzemeye karşılık gelmeyen, duyarlılık amaçlı bir nokta)..." ve "hangi fR/fiyat bileşiminde lifin seçileceği için bir yön gösterimi, bir tasarım önerisi değil".

## 4. Makalede yazılabilir ve YASAK

Yazılabilir (kanıtı var):
- "Bu çerçevede (Ö3), ATO ile 10 000 FE'de, fR x1 ve 90 TL/kg'da lifli arama 30/30 koşuda lif=0'a indi; maliyet lifsizle aynı (456 329 TL)." (kendi hesabım: out/ fp90 fibre 30/30 fibreZero True)
- "Fiyat 40 → 0 TL/kg ve fR x1 ve x2 için, aynı 10 tohumlu ATO sonuçları: x1'de 40 TL/kg: 10/10 lif=0 (eşit maliyet); 20 TL/kg: 8/10 lif=0 ve lif seçen 2 koşu lifsizden daha pahalı; 10 TL/kg: 10/10 lif>0, medyan -%0,50; 0 TL/kg: -%1,48. x2'de 40 TL/kg dâhil dört fiyatın hepsinde 10/10 lif>0, medyan -%0,46…-%4,33." Her hücre n=10, tek ATO, tek tohum seti.
- "Sabit kesit analizine göre (fR x1) lif gerekli boyuna donatıyı %1-9 azaltıyor; sabit kesitte break-even 9,5-10,8 TL/kg (ASDUMP_REPORT.md Bulgu 2-3; price_fr_fixedsection.md)." Bu, arama sonuçlarından AYRI bir hesap olarak sunulmalı.
- Seçili aramada "lif=0" ile "lif>0" geçişinin fiyat bandı x1'de 20-10 TL/kg arasında gözlendi (iki ardışık nokta; ara fiyat, 15 TL/kg gibi, koşulmadı).

YASAK / DOĞRULANAMADI:
- "Lif pahalı/ekonomik değil", "lif 90 TL/kg'da ekonomik değildir" (genel). Yalnız x1/ATO/10-30 koşu/bu çerçeve için "bu aramada lif seçilmedi" yazılabilir. x2 için 90 ve 60 TL/kg'da test yok; ÇŞİDB 90 TL/kg + x2 sonucu bilinmiyor (HANDOFF 207 de bunu belirtiyor, doğru).
- "Lifli ≥ lifsiz" veya "lifli lifsizden daha ucuz/ekonomik olabilir" genel anlamda: x2 ve düşük fiyatlar varsayımsal noktalar; bunlar bir ekonomik sonuç değil.
- "Eşik fiyat" tek bir değer olarak (ör. "break-even ≈ 10 TL/kg" aramanın eşiği gibi) veya "fR x2 için eşik 40 TL/kg üstünde" gibi nicel eşik: aramada yalnız dört nokta var; eşik aralığı bile iki nokta arasında (x1) veya bilinmiyor (x2: 40 hep lif>0, daha yukarısı koşulmadı). "Lif seçimi fiyat eşiğinin altında başlıyor" ifadesi HANDOFF (207)'de x1 için kabul edilebilir bir betimleme; x2 için "eşik 40 üzerinde" bir ÖNGÖRÜDÜR, ölçüm değil (40 > ölçülen en yüksek fiyat, değerin üstü koşulmadı).
- "Optimum", "global en iyi", "ATO lifsiz çözümü optimumdur" (sıfır varyans optimum kanıtı değil; yukarı §1).
- "Lif maliyet azaltır/lifli tasarım %4,33 ucuz" 0 TL/kg satırı için: bedava lif varsayımı; makalede yalnız "kazanç tavanı".
- Lif katkısının mekanizması (donatı mı, kesit mi, beton sınıfı mı): sens koşularında ayrıştırma yok; "lif kesit küçültüyor/ kalıp tasarrufu" yazılamaz (DOĞRULANAMADI; yalnız x vektörünün farklı olduğu gözlendi).
- Önceki Faz 3 dersleri: YAKO/BTO için bu duyarlılık yok; "yöntemler arası" yorum yok.

## 5. HANDOFF (207) yorumunun değerlendirmesi

"Lif seçimi bu aramada fiyat eşiğinin altında başlıyor (fR x1 için ~20→10 TL/kg arası, fR x2 için 40 TL/kg üstünde)":
- x1 kısmı: kanıtlı (fp20: 2/10 lif>0 ama daha pahalı; fp10: 10/10 lif>0 ve medyan -%0,50). Ancak fp20'deki 2 koşu lif seçmiş ve maliyeti 456 403 (lifsizden +74 TL): yani "lif>0" geçişi maliyet avantajı değil arama gürültüsü; avantaj gerçekten 10 TL/kg'da başlıyor. "Başlıyor" kelimesi fp20 için yanıltıcı.
- x2 kısmı: "40 TL/kg üstünde" ölçümsüz bir kestirim; ölçülen: 40'ta bile -%0,46. Bu aşırı yorum; "40 TL/kg ve altında lif seçiliyor, üstü test edilmedi" yazılmalı. Ayrıca fR x2 kaynağa bağlı değil.
- "Sabit kesit break-even ile aynı büyüklük mertebesi": x1 için doğru, x2 için yanlış (sabit break-even 23,6-26,4; aramada 40'ta lif seçiliyor). Düzeltilmeli.
- "90 TL/kg kampanya ana serisi kararını değiştirmez": doğru (x1'de 90'da lif=0; duyarlılık yalnız x1'in altındaki fiyatlarda değişim gösteriyor).
- "Hepsi Holm p ≤ 1,7e-4": doğru ama bu p'ler sabit sıfır-varyans referansa karşı; bilgi içeriği "10/10 koşu referansın altında".

## 6. Koşullar (K) özeti

K1. HANDOFF (207) ve sens_stats.md okuma bölümüne: x2 için "eşik 40 üstünde" yerine "40 TL/kg'da bile lif seçildi; daha yüksek fiyat test edilmedi"; "sabit break-even ile aynı mertebe" yalnız x1 için.
K2. Makalede p yerine "n/10 koşu lifsiz referansın altında; medyan fark %" sunulsun; p'ler yalnız ek tabloda, "betimsel, aile dışı" etiketiyle. Sıfır varyanslı referans notu rapora.
K3. fR x2 yalnız "duyarlılık noktası, kaynaksız malzeme değil" diliyle; fR3/fR1 oranının sabit kalması beyan edilsin.
K4. sens_stats.md'ye ekle: (a) Holm ailesi 8 ön kayıtta tanımlı değil (PREREG: ek materyal aile dışı); (b) PREREG "5-6 fiyat noktası" yerine 4+1; x2'de 90 ve 60 TL/kg yok; (c) fp20/x1'de lif seçen 2 koşunun lifsizden pahalı olduğu; (d) sabit-kesit ve arama sonuçlarının çelişki gibi görünen x2/fp40 durumunun kesit değişiminden kaynaklandığı (en iyi x vektörü farklı) ve ayrıştırmanın yapılmadığı.

İsteğe bağlı güçlendirme (zorunlu değil, onay gerekir): fR x2 için 90 ve 60 TL/kg noktaları (20 koşu, ~1 saat/koşu-grubu cinsinden bat benzeri), ya da bulunan x2/fp40 en iyisinin maliyet bileşen ayrıştırması (Ex3AsDump ile). Bunlar yapılmadan "kesit mi, donatı mı" yorumu YASAK.

## 7. DOĞRULANAMADI listesi
- Lifli kolun lif=0'a projeksiyonunda lifsiz ATO optimumundan daha ucuz noktaların varlığının nedeni (lifsiz arama yetersizliği mi, lifli uzayın farklı kombinasyonları mı).
- x2/fp40 kazancının bileşen kaynağı.
- x2'de 90 ve 60 TL/kg sonucu.
- Fiyat eşiğinin x1'de 20-10 aralığındaki tam yeri.
- Önkayıt PREREG "madde 5-6" sayfa/alıntı eşleşmesi: istenen "§5.6" başlığı bu dosyalarda aynı numarayla bulunamadı; ilgili hüküm PREREG.md satır 48-49 (madde 5 ve 6) olarak okundu.
