# 4. Tartışma

[TASLAK. Burada yalnız yeniden analiz ve kesit modeli karşılaştırmasının sonuçları ile kararların sırası verilir; tüm sınırlamalar yalnız bir kez, Bölüm 5'te belirtilir. Bu paragraf birleştirmede kaldırılır.]

## 4.1 ETABS'te yeniden analiz

ETABS ile uyum, yalnızca iki modelde eşdeğer tanımlarla bulunan büyüklükler için değerlendirilir. Tasarımlar ETABS'te yeniden analiz edilmiş olarak tanımlanır.

Örnek 3'ün kapasite tasarımında iki kapı geçilmemiş olarak raporlanır.

(i) Kiriş kapasite kesmesi talebi (V3-B3 kapısı). Kapasite tasarımı kontrolünün (ACI 318M-14 §18.6.5) kesme donatısı talebi, yeniden analiz edilen tasarımlarda ETABS'le önceden belirlenen eşikte (program/ETABS ≥ 0,95) uyuşmamıştır [SONUÇ BEKLİYOR: tasarım sayısı ve en küçük oran; `04_Results/ex1_v3/open4/B3_REPORT.md`, V3-B3 kapısı; Critic, IA]. Kesme kapasite tasarımı talebinin ETABS ile uyumu sağlanmış olarak raporlanmaz.

(ii) Güçlü kolon-zayıf kiriş oranı (V3-SCWB kapısı). Program oranı $\Sigma M_{nc}/\Sigma M_{nb}$ ETABS değerini sistematik olarak aşmıştır; önceden belirlenen kapı yeniden analiz edilen tasarımlar için geçilmemiştir [SONUÇ BEKLİYOR: fark aralığı ve en küçük ETABS oranı; `04_Results/ex1_v3/open4/SCWB_REPORT.md`; Critic, IA]. Bir tasarım (ACT1) başarısız kapı girdileriyle çizelgede tutulur ve optimum olarak adlandırılmaz.

Bu sonuçların açıklamaları ve ETABS karşılaştırmasının dışında kalan kapasite tasarımı bileşenleri Bölüm 5'te verilir.

## 4.2 Lifli kesit modeli: yayımlanmış kirişlerle karşılaştırma

Conforti vd. (2013) deneylerinden eğilmeyle göçen 12 kiriş (4 lifsiz, 8 lifli) ile yapılan karşılaştırma programın kesit rutinini $l_{cs} = 0{,}7h$ karakteristik uzunluğuyla ($M_{pr}$ yolunun değeri) kullanır ve önceden kaydedilmiş bantlarla değerlendirilmiştir; $l_{cs}$ için 100 mm ve 200 mm duyarlılık değerleri de hesaplanmıştır. Sonradan yapılan (ön kayıtlı olmayan) bir duyarlılıkta bu serinin yayımlanmış $f_R$ değerleri 0,8 ve 0,6 ile çarpılmıştır: sekiz lifli kirişte ölçülen momentin hesaplanan momente ortalama oranı $R$ özgün değerlerde 1,028, 0,8'de 1,051 ve 0,6'da 1,075'tir; bu nedenle ortalama için önceden belirlenen 0,95-1,05 bandı 0,8'de 0,001 farkla, tek tek kirişler için 0,90-1,10 bandı ise 0,6'da ayrıca aşılmıştır; model muhafazakâr yöndedir (ölçülen momenti düşük hesaplar). [SONUÇ BEKLİYOR: Conforti karşılaştırmasının sonucu; `04_Results/s2_conforti/REPORT.md`; S2, Critic, IA kapıları.]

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
