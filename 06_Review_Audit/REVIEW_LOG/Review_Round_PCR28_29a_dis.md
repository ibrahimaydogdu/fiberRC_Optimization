# Dış hakem raporu: Ö1 kiriş kesmesi ve birleşim kesmesi düzeltmeleri (PCR-28a, PCR-29a; 2026-11-22)

Not: bu rapor iç Critic metni görülmeden, yalnız proje dosyalarından yazılmıştır.

## KARAR: KÜÇÜK REVİZYON (kodlama kabul; iddia dili ve doğrulama kapsamı revize)

## Değerlendirme
1. **Yön ve ACI sadakati (28a).** Her kirişte `Vseis_i >= 0,5 Ve_i` için Vc = 0 uygulaması ACI 318M-14 18.6.5.2'nin eleman bazlı okumasıdır; grup Av/s ve ezilme kapısı kiriş zarfından alınıyor: doğru ve muhafazakâr. Eksenel koşulun atlanması (kirişte Pu = 0) güvenli yönde. Kabul.
2. **ETABS sadakati (29a).** ACI Tablo 18.8.4.1 "karşıt iki yüz" için kayma yönünü belirtmez; yön-bazlı okuma muhafazakâr ve çatıdaki 228 birleşimde ETABS ile ±%0,2 örtüşüyor. İç katlarda bu ayrım ETABS çıktısından okunamıyor. İfade "ETABS'in okumasını izler" değil "çatı birleşimlerinde ETABS'le örtüşen okuma" olmalı. Kod mantık ve yön açısından hatasız; oranı yalnız artırabiliyor.
3. **Birleşim kesmesi hâlâ ETABS'in altında kalabilir.** 29a, ETABS ile %5-25 farkın yalnız bir bileşenini (sınıf) kapatıyor. Kolon kesme sınırı (29b) ve katsayı ölçeği (29c) kodlanmadı; ELLE modelde ABC oranı P'den %20,4'e kadar yüksek, maks. 0,9676, ELLE hatası ±%2,1 ile ≈ 0,988. Hiçbir tasarım 1'i geçmiyor, ama bu "birleşim kesmesi program tarafında ETABS ile uyumlu" demeyi haklı çıkarmaz. Makale yalnız "çevrimdışı kontrol; ETABS yeniden doğrulaması yapılmadı" diyebilir.
4. **Regresyon.** Değerlendirici regresyonu (863 vektör, donmuş ↔ kopya bayrak legacy, maliyet/T/ihlal birebir) bu kapsamda kabul edilebilir. Arama regresyonunun yokluğu, arama yeniden koşulmadığı sürece sorun değil; makale metninde "kampanyalar yeniden üretildi" ya da "kopya ile aynı sonuç" denmemeli. Kopyanın varsayılanının düzeltilmiş mod olması ve ikilinin üretim ikilisi olmaması açık yazılmış; uygun.
5. **"Kısmi yeniden koşu gerekmez" gerekçesi.** Dar anlamda savunulabilir: 863 nihai tasarım için maliyet, T ve etriye aralığı değişmedi; hiçbir kullanım 0,84'ü geçmiyor. Genel anlamda savunulamaz: yalnız koşu sonu noktaları (koşu başına bir) değerlendirildi; arama yolu, ceza yüzeyi, uygunsuz biten 86 koşu ve Faz 1 kapsam dışı. "Kısıt kayıtlı çözümlerde bağlayıcı değil" bir gözlemdir, optimumun korunduğunun kanıtı değil. Kararın "gerekmez" yerine "bu kanıt düzeyinde önerilmez; sonuçlar kayıtlı noktalarla sınırlıdır" biçiminde yazılması gerekir.
6. **Kalan fark: etriye gereksinimi.** Düzeltme sonrası bile program Av/s'si ETABS'in %1,8-11 altında (O1-P). En büyük etriye kullanımı 0,839 → ETABS ölçeğiyle ≈ 0,94-0,96: hâlâ < 1 ama düşük marj; raporda yok, "marj ince" cümlesiyle eklenmeli. 413,69 MPa = 60 ksi tam eşitliği, ETABS modelindeki donatı malzeme tanımıyla doğrudan sınanabilir; sınanmadan "tek parametreli post-hoc uyum" yeterli teşhis değil. Doğrulanırsa boyuna fy de etkilenir ve Ö1 ETABS doğrulamasının kapsamı genişler.
7. **Sınırlama paragrafı ve beyanlar.** Dürüst ve sürüm SHA'lı; iki düzeltme: "the code applies it to each beam" belirsiz (ACI mi program mı); birleşim paragrafı yalnız 0,964 veriyor (0,968 ve ELLE sapma eklenmeli). Beyan 2 okunamaz; beyan 3 SI katsayılarını doğru veriyor ama ETABS belgesi (12/15/20, ABD birimi) atıf olarak gösterilmeli; beyan 4 doğru etiketli çıkarım.
8. **Yasak iddialar:** optimum/yeniden koşu gereksizliği (genel); "doğrulandı" (JT, kiriş kesmesi); "ETABS 60 ksi"; "bağımsız" jt_offline (aynı kişi/aynı DLL/aynı okuma: yalnız ikinci uygulama); bit-bit kampanya; ACI 18.6.5.2'ye tam uyum; lif/lifsiz sıralamasının "korunduğu" genel iddiası (yalnız kayıtlı noktalar).
9. **Gravite kesmesi (28b).** ZeroVc eşik duyarlı ve ETABS tanımı açık; kodlanmaması kabul, ama çevrimdışı üst sınır testi (Vc = 0 her kirişte) iddiayı bu bağımlılıktan kurtarır.

## Kalan işlerin önceliği
1. ETABS donatı malzemesi (fy/fyt) doğrudan okuma (ucuz, yüksek bilgi değeri).
2. 863'te çevrimdışı sınır: Vc = 0 her yerde; ETABS ölçekli Av/s (÷0,889) ve JT ABC; marjın < 1 kalıp kalmadığı.
3. Metin düzeltmeleri ve yasak iddiaların taslağa kilitlenmesi.
4. ETABS O1-P yeniden tablosu (28 (e), 29 (c)): kodlanan düzeltmelerin asıl doğrulaması.
5. Elle ZeroVc birim testi; arama regresyonu yalnız kopya ile arama yapılacaksa.
