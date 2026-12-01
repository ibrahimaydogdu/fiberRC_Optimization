# Dış hakem (rol-oyunu): PCR-30 taslağı ve iç Critic raporu (2026-11-23)

Not: bu rapor aynı model/oturum tarafından yazılmış bir ROL-OYUNUdur; gerçek bağımsız hakem değildir. İç Critic (`Review_Round_PCR30_ic.md`) sonrasında ardışık yazıldı.

## KARAR: KÜÇÜK-ORTA REVİZYON (30a mantıklı; sunum ve iddia disiplini düzeltilecek)

## Görüşler
1. **Seçenek sıralaması: 30a > 30b > 30c.** Tolerans, optimizasyon döngüsüne sınırlama bilgisini en ucuz getiren yoldur (yeniden FE maliyeti yok; ETABS çağrısı yok). Onarım döngüsü (30b) seçim-sonrası yanlılık getirir ve B3 kapanmadıkça yakınsamaz. ETABS-in-the-loop (30c) maliyet açısından (≈ 24–62 gün/koşu) uygulanamaz: karar doğru.
2. **Mühendislik yorumu:** Bir FEM modelinin ETABS ile kimlik testinden çıkan sapmaları "model belirsizliği payı" olarak kısıta eklemek yaygın uygulamadır. Ancak bu payın, sapmanın nedeni bilinmeden (SCWB: neden incelenmedi) ampirik olduğu açıkça yazılmalı; bir "güvenlik katsayısı" gibi sunulmamalı. Tek çarpan tüm tasarım bölgesine genellenemez; makalede "Ö1'in 5 tasarımında ölçülen sapmaya dayalı" denmeli.
3. **Hakem risk listesi (önem sırasıyla):** (a) *Genelleme:* 5 tasarım, tek yük kurgusu; (b) *Döngüsellik/hold-out:* ön kayıtsız tol ayarı "kapıyı geçene kadar tol büyüt" tuzağıdır; tol ve başarı ölçütü koşudan önce dondurulmalı, tek deneme hakkı; (c) *Lifli kol:* ETABS lifi okumaz; "lifli tasarım ETABS ile doğrulandı" yazılamaz; lifli/lifsiz karşılaştırması aynı tol ile yapılsa bile lifli kol doğrulanmamış kalır; (d) *Etki ölçümü:* %0,43 artış kayıtlı havuz içindir; kampanya yeniden koşusundan sonra gerçek farkı raporlanır; (e) *Av/s, B3, CD2, B1b çevrimdışı ölçülmedi:* tablo eksik; önerilen Av/s 0,075 maliyet etkisi bilinmeden IA'ya "ucuz" denmemeli.
4. **Hangi seçenek, hangi sırayla:**
   1. Hemen: tolerans tablosu + ön kayıt metni (Ö3: kampanya öncesi; SCWB/Q/JT/Av-s). Kod yok.
   2. Çevrimdışı eksik ölçümler (Av/s, CD2 etkisi; ayrı kopya araç, program değişmez).
   3. Ö3: tolerans ön kayıtlı koşusu (yeniden koşu yok) + hold-out V3 (≈ 4 dk/tasarım). Bu, tolerans fikrinin ilk gerçek testi olur ve Ö1'in donmuş kampanyalarına dokunmadan sonuç verir.
   4. Ö1: yalnız (3) başarılıysa ve IA onaylarsa yeniden kampanya (Faz 2 matrisi ≈ 80 saat + Faz 3b/3c ≈ 2 gün; bu sayılar kayıtlardan).
   5. 30b: B3 açık kaldıkça yapma; B3 kök neden (PCR-28 (b)–(d)) çözülünce.
5. **Sıra gerekçesi:** Ö3'ü önce denemek hem maliyetsizdir hem de Ö1 yeniden koşusu için kanıt (hold-out) üretir; Ö1'i doğrudan yeniden koşmak, kanıtsız tol ile birkaç yüz saatlik koşu demektir.
6. **Makale diline etki:** B3 ve (Ö3) B1/B1b açık sınırlama olarak kalır; "ETABS doğrulama sorunları çözüldü" cümlesi yasak. Kabul edilebilir cümle: "FEM kısıtlarına, ETABS ile ölçülen sapmaya dayalı, kısıt bazlı tolerans eklenmiş; sonuçlar hold-out tasarımlarda ETABS ile yeniden analiz edilmiştir (lifsiz-eşdeğer)."
7. **Kabul edilemeyen:** tolerans değerlerini V3 kapı eşikleriyle birlikte oynatmak; tolerans sonrası kampanyanın eski sonuçlarla "eşit" ilan edilmesi; tek tasarımdan türetilen (JT +%2,75, Ö3 mid_sdcD) tol'lerin güçlü kanıt gibi sunulması.

## Sonuç
Kabul: 30a (kısıt bazlı, ön kayıtlı, Ö3 önce), 30b ertele, 30c kayıt olarak kal. İç Critic ile fark: dış hakem Ö3'ü Ö1'den ÖNCE koşmayı (hold-out üretimi) açıkça sıralamıştır.
