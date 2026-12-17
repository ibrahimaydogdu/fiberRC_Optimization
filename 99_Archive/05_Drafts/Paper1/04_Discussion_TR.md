# 4. Tartışma

[TASLAK. Burada yalnız yeniden analiz ve kesit modeli karşılaştırmasının sonuçları ile kararların sırası verilir; tüm sınırlamalar yalnız bir kez, Bölüm 5'te belirtilir. Bu paragraf birleştirmede kaldırılır.]

## 4.1 ETABS'te yeniden analiz

ETABS ile uyum, iki modelde eşdeğer tanımı olan büyüklükler için değerlendirilir. Tasarımlar ETABS'te yeniden analiz edilmiş olarak etiketlenir.

Örnek 3'ün kapasite tasarımında üç kapı geçilmemiştir: yeniden analiz edilen tüm tasarımlarda V3-B3 ve V3-SCWB, beş tasarımın dördünde (P2, ACT1, Z1, L0) V3-B2(i) (yerçekimi kesme donatısı talebinde program/ETABS oranı en az 0,930; önceden belirlenen eşik 0,98) [SONUÇ BEKLİYOR: değerleri doğrula; `04_Results/ex1_v3/pcr28/V3_REP_summary.md` §2-§3; Critic, IA]. Bu sapmalar yeniden analiz edilen beş tasarım için geçerlidir.

(i) Kiriş kapasite kesmesi talebi (V3-B3 kapısı). Kapasite tasarımı kontrolünün (ACI 318M-14 §18.6.5) kesme donatısı talebi, yeniden analiz edilen tasarımlarda ETABS'le önceden belirlenen eşikte (program/ETABS ≥ 0,95) uyuşmamıştır [SONUÇ BEKLİYOR: tasarım sayısı ve en küçük oran; `04_Results/ex1_v3/open4/B3_REPORT.md`, V3-B3 kapısı; Critic, IA].

(ii) Güçlü kolon-zayıf kiriş oranı (V3-SCWB kapısı). Program oranı $\Sigma M_{nc}/\Sigma M_{nb}$ ETABS değerini sistematik olarak aşmıştır; önceden belirlenen kapı yeniden analiz edilen tasarımlar için geçilmemiştir [SONUÇ BEKLİYOR: fark aralığı ve en küçük ETABS oranı; `04_Results/ex1_v3/open4/SCWB_REPORT.md`; Critic, IA]. Bir tasarım (ACT1) başarısız kapı girdileriyle çizelgede tutulur.

Bu sonuçların açıklamaları ve ETABS karşılaştırmasının dışında kalan kapasite tasarımı bileşenleri Bölüm 5'te verilir.

## 4.2 Lifli kesit modeli: yayımlanmış kirişlerle karşılaştırma

Conforti vd. (2013) deneylerinden eğilmeyle göçen 12 kiriş (4 lifsiz, 8 lifli) ile yapılan karşılaştırma programın kesit rutinini $l_{cs} = 0{,}7h$ karakteristik uzunluğuyla ($M_{pr}$ yolunun değeri) kullanır ve önceden kaydedilmiş bantlarla değerlendirilmiştir; $l_{cs}$ için 100 mm ve 200 mm duyarlılık değerleri de hesaplanmıştır. Sonradan yapılan (ön kayıtlı olmayan) bir duyarlılıkta bu serinin yayımlanmış $f_R$ değerleri 0,8 ve 0,6 ile çarpılmıştır: sekiz lifli kirişte ölçülen momentin hesaplanan momente ortalama oranı $R$ özgün değerlerde 1,028, 0,8'de 1,051 ve 0,6'da 1,075'tir; bu nedenle ortalama için önceden belirlenen 0,95-1,05 bandı 0,8'de 0,001 farkla, tek tek kirişler için 0,90-1,10 bandı ise 0,6'da ayrıca aşılmıştır; ana konfigürasyonda 12 kirişin tümünde hesaplanan moment ölçülenin altında kalmıştır. [SONUÇ BEKLİYOR: Conforti karşılaştırmasının sonucu; `04_Results/s2_conforti/REPORT.md`; S2, Critic, IA kapıları.]

İkinci seri (Meskenas vd., 2021) aynı kesit rutini, aynı $l_{cs} = 0{,}7h$ karakteristik uzunluğu ve model koşturulmadan önce kaydedilmiş aynı bantlarla değerlendirilmiştir; ölçülen momentler yayımlanmış moment-eğrilik şekillerinden okunmuştur. Üç lifsiz kirişten biri, ölçülen momentin hesaplanan momente oranı için 0,93-1,07 bandının dışında kalmıştır (0,682, 0,995 ve 1,024); bu nedenle lifli kirişler raporlanmış, lif modelinin sınanması olarak okunmamıştır. Lifli kirişlerde oran 0,76 ile 1,19 arasındadır, oranın değişim katsayısı %5'lik sınıra karşı %18,2 olmuştur ve aynı serinin lifsiz kirişine göre hesaplanan moment artışı sekiz kirişin tümünde ölçülen artıştan küçüktür; en yüksek donatı oranlı seride dört kirişin tümünde ölçülen momentler hesaplanan eğilme kapasitelerinin %21-32 altındadır. Göçme biçimi üç seride de bildirilmemiştir. Moment oranı bantları iki karşılaştırmada aynıydı; lifsiz referansa göre moment artışı ölçütü Conforti serisinde dört genişlik-doz grubuna, Meskenas serisinde sekiz tekil kirişe uygulanmıştır; Meskenas'ta hesaplanan artış sekiz kirişin tümünde ölçülenden küçüktür ve yalnız dördünde ölçüt bandı içindedir. Duyarlılık varyantları (Bölüm S8) bu sonucu değiştirmemiştir. İki seri birleştirilmemiştir. Conforti serisi tek lif tipli geniş ve sığ kirişlerle sınırlıdır, Meskenas serisi ise önceden belirlenen koşulları karşılamamıştır; bu nedenle hiçbiri lif modelinin doğruluğu hakkında Örnek 3'ün aralığında bir ifadeyi desteklemez. [SONUÇ BEKLİYOR: Meskenas karşılaştırması; `04_Results/s2_meskenas/REPORT.md`; Critic, IA kapıları.]

## 4.3 Sonuçlar görüldükten sonra alınan kararlar

Çizelge 18, sonuçlar görüldükten sonra alınan kararları alındıkları sırayla listeler.

Çizelge 18. Sonuçlar görüldükten sonra alınan kararlar (tarihler proje kaydındandır)

| Adım | Tarih | Karardan önce görülen sonuç | Sonuç |
|:---|:---|:---|:---|
| Ön tasarım protokolü ve kapsama eşiği (10'da en az 9; marj -2/+3) | 2026-11-02 | evet (360 koşuluk önceki kampanya ve kutunun kapsama ölçümü, 2026-11-01) | kutu 2026-11-03'te testi geçmedi (10'da 0); ÖT-kutu kolu kontrol kolu olarak raporlandı |
| İlk aşama, 1 000 FE, R, A, C, ÖT-kutu kolları | 2026-11-03 ile 2026-11-04 | kısmen (2 tohumluk pilotun ve başarısız kapsama testinin sonuçları görüldü; ablasyon protokolü koşulardan önce donduruldu) | A ve C kolları sürdürüldü |
| BTO ve ATO için tek boyutlu hamle (k = 1), ikinci aşama, 10 000 FE'de 540 koşu | 2026-11-04 ile 2026-11-09 | evet (ilk aşama sonuçları) | ana seri için sonradan geri alındı (aşağıda) |
| Lifli kapasiteli ön tasarım (lif tipi ve doz ızgarası) | 2026-11-09 | evet (ikinci aşama sonuçları) | ön tasarım protokolü §9'da kayıtlı |
| 20 000 ve 30 000 FE kontrol noktaları (YAKO, ATO; n = 10) | yaklaşık 2026-11-09 ile 2026-11-13 (tarihler bir gün belirsiz) | evet | bütçe üst sınır olarak belirtildi |
| BTO ve ATO için tüm-boyut hamleye ana seri olarak dönüş (üçüncü aşama, 10 000 FE'de 240 koşu) | koşular 2026-11-13'te kararlaştırıldı; ana seri statüsü 2026-11-16'da; bitiş 2026-11-15 | evet (tek boyutlu sonuçlar) | tek boyutlu seri sonradan seçilmiş varyanttır (Ek Materyal) |
| Örnek 1'de sehim kısıtının bağlayıcı yapılması; kampanyalar 1-4 | kampanya 3 2026-11-18'de, kampanya 4 2026-11-19'da bitti | evet (önceki kampanyalar ve dış değerlendirme) | kampanyalar 1-4 birlikte raporlanır |
| ETABS'te yeniden analiz edilen tasarımların seçim kuralı | Örnek 1: 2026-11-20; Örnek 3: 2026-11-21 (ikisi de optimizasyon sonuçlarından sonra) | evet | küme seçilmiş bir kümedir |
| Örnek 2 kampanya kuralları (ön kayıt) | dondurulmadı; dondurma tarihi açık | kampanya koşulmadı | kampanya koşulmadı |
