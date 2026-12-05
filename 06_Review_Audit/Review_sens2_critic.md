# Critic incelemesi: sens2 (ATO lifli, fR x2, 90 ve 60 TL/kg, 20 koşu) ve 40-60 TL/kg ek koşu önerisi

Tarih 2026-12-06. Salt-okunur inceleme; program, veri, bat, git değiştirilmedi. İncelenen: `04_Results/ex3/campaign/analysis/sens2_stats.md`, `03_Code_Execution/tools/ex3_sens2_stats.py`, `sens2/out` (20 CSV), `sens/out` (80 CSV), `out/` (plain ATO), `RUN_EX3_SENS2_FR2_P90_P60.bat`, `RUN_EX3_SENS_PRICE_FR.bat`, `analysis/price_fr_fixedsection.md`, `Review_sens_critic.md`, HANDOFF (211)-(214).

## GENEL KARAR: KOŞULLU ONAY (ek materyal olarak; ana metne yalnız aşağıdaki sınırlı dille)

Sayılar bağımsız yeniden hesapta birebir doğru; betikte sayısal hata yok; bat önceki sens ile aynı dondurulmuş ikili ve ayarları kullanıyor. Koşullar: (K1) "lif seçilen en yüksek fiyat 40 TL/kg" cümlesi "denenen ızgarada" sınırıyla yazılacak; (K2) Holm ailesi seçimi tek ve açık etiketlenecek (aile 10 raporda fR x1 hücrelerini göstermiyor); (K3) lif=0 sonuçlarının "ATO lifsiz optimumu yeniden buldu" olarak okunması, "lif ekonomik değil" olarak değil; (K4) bat başlığındaki bayat "IA onayı YOK" notu izlenebilirlik için düzeltilmeli/ HANDOFF'a bağlanmalı.

## 1. Bulgular (önem sırasıyla)

**B1. Bağımsız yeniden hesap: rapor doğru (DOĞRULANDI).** Kendi ayrıştırıcımla (`feasible_history` min, `fibreZero`, `FEs`, `T`, `seed`) 20 + 80 CSV okundu:
- sens2: fR 2 / fp60 ve fp90: her ikisi 10 CSV, tohum tam 5001-5010, FE=10000, T=0, `fibreZero=True` 10/10, benzersiz en iyi değer yalnız 456329 (456 328,855). Rapordaki medyan/en iyi/kötü 456329, lif>0 0/10, medyan farkı +0,00 %: eşleşiyor.
- Bağlam (sens, fR 2): fp40 en iyiler {454220, 454583, 455045}, fp20 {445953, 445974}, fp10 {441378, 441597}, fp0 {436578, 437094}; hepsi `fibreZero=False` 10/10: rapor ile eşleşiyor. Başlık satırları 1-2 (DLL SHA, bayraklar) sens fp40 ve sens2 fp60 dosyalarında birebir aynı (diff boş).
- Referans: plain ATO (kampanya `out/`, fr1.00_fp90) 30 CSV, tek değer 456 328,86, tohumlar 5001-5030; p10 = run 1-10 = tohum 5001-5010. Doğru.
- ERROR dosyası: 0; stderr dosyaları boş (HANDOFF 214'ün beyanı; ben `sens2/logs` içinde stderr dosyalarının varlığını gördüm, bayt sayısını ayrıca ölçmedim: DOĞRULANAMADI).

**B2. Betik mantığı doğru (DOĞRULANDI), iki sunum eksiği var.**
- Holm (`ex3_sens2_stats.py:50-58`): artan sıralı, kümülatif maksimum, `min(1,...)`: doğru. Aile 10 (satır 62-64: sens 8 hücre + sens2 2 hücre) elle denetlendi: en küçük p 1,59e-5 x10 = 1,59e-4; 2,43e-5 x9 = 2,19e-4 (rapordaki 0,000219 ile aynı); fp40/fR2 için 3,32e-5 x5 < önceki -> 2,19e-4. Tutarlı. Aile 2: iki testin ikisi p=1: önemsiz (Holm yalnız biçimsel).
- A12 (satır 46-47): "P(lifli < lifsiz) + 0,5 bağ"; iki sabit küme -> 0,50. Doğru. U p = 1: doğru.
- Eksik 1: Aile 10'un içindeki fR x1 hücreleri raporda görünmüyor (yalnız fR x2 bağlamı basılıyor); okuyucu 0,000219'u yeniden üretemez. Aile bileşimi (8 + 2) metinde sayılsa da hangi 10 hücre olduğu tablo olarak verilmeli (K2).
- Eksik 2: lifsiz referans sıfır varyanslı olduğundan MWU p'leri (2,4e-5 vb.) anlamsızca küçük; önceki Critic K2 uygulanmış (n/10 önde). Yeterli.
- Kırılganlık: `load()` `L[2]`, `L[3]` satır indeksine bağlı (önceki raporda da belirtildi); bu 200+ dosyada doğru.

**B3. Bat önceki sens ile aynı (DOĞRULANDI).** Koşu satırı (bat satır 75) iki bat'ta aynı: `--method ATO --fibre 1 --fr %1 --fibreprice %2 --runs 10 --fes 10000 --seed0 5000 --dop 2 --noex 1 --dd 0`; 8 dosya SHA listesi aynı (Ex3RunnerT3AX 8bcc277f...62e1, FemRcModel c1a95951...f5a9 vb.); yalnız döngü kümesi (sens: fR {1,2} x fiyat {40,20,10,0}; sens2: fR {2} x fiyat {90,60}), OUT/LOGS klasörleri ve başlık yorumu farklı. Tohum 5001-5010 CSV'lerde doğrulandı. Not: koşu içindeki CSV başlığı `OneDimMove=False`, `IncludeDD=False`: tüm-boyut ve DD kapalı, bat ile uyumlu. Tahmini süre 1,5 s idi, gerçekleşen 1 s 37 dk (HANDOFF 214): uyumlu.
- Küçük: bat satır 4-5 ve 7'deki "IA onayı YOK / BEKLER" notları artık bayat (HANDOFF 211 IA onayını kaydediyor). Kanıt zinciri için başlık yorumuna dokunulmadan HANDOFF (211)'e atıf yeterli; bat dondurulmuş artefakt olduğundan değiştirilmesi önerilmez (K4).

**B4. 10/10 lif=0 okuması: HANDOFF (214) sınırı büyük ölçüde yeterli, bir cümle fazla (KOŞULLU).**
- Yapısal doğrulama: 20 sens2 CSV'nin 12 boyutlu kesit/sınıf vektörü (`x,5,0,3,0,1,1,2,1,0,0,0,1`) 30 plain ATO CSV'sindeki vektörle birebir aynı; fibre'e ait 4 ek gen (type/doz) lif=0 iken tailde 4 farklı kombinasyon gösteriyor (nötr genler). Dolayısıyla maliyetin 456329 çıkması beklenen: lif=0 iken maliyet fiyat parametresinden bağımsız, aynı kesit aynı maliyet. 456329'un tüm koşularda birebir eşit olması "fiyat etkisi yok"u değil "arama lifsiz optimuma indi"yi gösterir; sıfır varyans plain referans için de geçerli (30/30).
- Yönetici kısıt: lif=0 çözümlerinde `governing` = g6 (kolon ikinci mertebe, ACI 6.2.6); fp40/fR2 lif>0 çözümlerinde g1 (kolon biaksiyal P-M) ve bir koşuda g5. Bu bir yorum notudur, mekanizma iddiası değildir; makalede "lif donatıyı düşürmüyor" ya da "g6 sınırlıyor" nedensel cümlesi kurulamaz (nedensellik testi yok).
- Sabit-kesit tablosu (`price_fr_fixedsection.md` satır 52-67): fR x2 için sabit-kesit break-even 23,6-26,4 TL/kg; @60 net +%2,03...+%3,28, @40 +%0,91...+%1,33. Aramanın fp40'ta -%0,46 bulması sabit-kesit hesabın ötesinde (kesit/sınıf değişimi), yani "break-even = arama eşiği" eşdeğerliği YOK; sens2 sonucu ile sabit-kesit hesabı tutarlı yönde (60 ve 90'da sabit kesitte lif zaten pahalı) ama ikisi birbirinin kanıtı değil.
- Fazla/zayıf cümle: HANDOFF (214) "ATO'nun lif seçtiği en yüksek fiyat 40 TL/kg". Denenen ızgara {0,10,20,40,60,90} (fR x2) olduğundan cümle yalnız "ızgarada" doğrudur; 40-60 arası veri yok, ayrıca 10 koşu/tek arama kuralı: "ATO lif seçmedi" = "bu 10 tohumlu 10 000 FE aramada lif>0 en iyi bulunamadı"; lif>0 daha ucuz bir tasarımın var olmadığını göstermez (fp20/fR1'de 8/10 lif=0 + 2 koşu lif>0 ama daha pahalı olan önceki gözlem, aramanın kararsız olabildiğini gösteriyor). Cümle bu haliyle ana metne girmemeli; "denenen fiyatlarda, 10 ATO koşusunun 10'unda lif seçilmedi" biçiminde yazılmalı.
- 90 TL/kg ana serisi (fR x1, n=30, 30/30 lif=0) ile tutarlı; fR x2 / 90'ın da lif=0 olması ana seriyi destekler ama fR x2 ayrı bir malzeme değeri değil, kaynağa bağlı olmayan duyarlılık noktasıdır (`price_fr_fixedsection.md` satır 68).

**B5. Post-hoc etiketleme (DOĞRULANDI/EKSİK DEĞİL).** Rapor başlığı ve satır 3 "POST-HOC, ön kayıtsız" diyor; kapsam sınırı iyi: eşik/mekanizma/ekonomik hükmü yasak, 0 TL/kg kazanç olarak sunulmaz. Ek not: PREREG'in "aile dışı betimsel" ibaresi (önceki rapor K4a) hâlâ geçerli; raporda p'lerin aile dışı/betimsel olduğu açıkça yazılmıyor (rapor "BİLGİ niteliğinde" diyor: kabul edilebilir).

**B6. Kodlama/biçim (düşük).** `sens2_stats.md` ASCII (Türkçe karaktersiz): okunur. `price_fr_fixedsection.md`'nin Windows-1252 kodlama notu önceki raporda vardı; sens2 için yeni sorun yok.

## 2. Yapılamaz iddialar (sens2 için)

1. "fR x2 için eşik fiyat 40-60 TL/kg arasındadır" veya herhangi bir eşik sayısı.
2. "Lif 60 TL/kg üstünde ekonomik değildir/pahalıdır" ve tersi; "lifli >= lifsiz".
3. Mekanizma: "x2 fR mi, fp40 mi belirleyici", "g6 lif katkısını kısıtlıyor".
4. "ATO'nun lif seçtiği en yüksek fiyat 40 TL/kg" mutlak biçimde (yalnız "denenen ızgarada").
5. Fiyat 0 TL/kg sonuçlarının kazanç/senaryo olarak sunulması; fR x2'nin gerçek malzeme değeri gibi sunulması.
6. Mann-Whitney p'lerinin (sıfır varyanslı referans) kanıt gibi kullanılması; algoritmalar arası kıyas.
7. "Optimum" iddiası (ATO'nun lifsiz çözümü 30/30 aynı değere indi; bu çözümün global optimum olduğu kanıtlanmadı, DOĞRULANAMADI).

## 3. Makaleye / ek materyale giriş koşulları

- Ana metin: yalnız ek materyale atıf; en fazla bir cümle: "fR x2 duyarlılık noktasında, 90 ve 60 TL/kg için 10 ATO koşusunun 10'unda lif seçilmedi (n=10, post-hoc)".
- Ek materyal: tablo sütun sırası (n/10 lif>0, sonra maliyet) korunur; fR x1 ve x2 tüm 10 hücre (90 x1 ana seri n=30 dahil) tek tabloda; Holm ailesi seçilir ve etiketlenir (öneri: Holm hiç raporlanmasın veya yalnız aile 10 olarak, "aile dışı, betimsel").
- Bit-bit izlenebilirlik: koşu SHA listesi (8 dosya), tohum 5001-5010, `--dop 2`, `--noex 1 --dd 0`; sens2 stats ve betik SHA'ları (HANDOFF 214'te var).
- Bayat kayıt düzeltmesi: bat başlığındaki "IA onayı yok" notuna HANDOFF (211) onayı açıkça bağlanmalı.
- IA onayı olmadan ana metne giriş yok (AGENTS kural 10).

## 4. KONU 2: 40-60 TL/kg arası ek koşu önerisi

**KARAR: KOŞULLU.** Gerekçe:

1. Bilimsel gereklilik: İzin verilen hiçbir iddia (yukarıda 1-7) ek noktaya bağlı değil; "eşik fiyat" iddiası zaten yasak ve ek nokta bunu açmaz (10 koşu, tek kural, ayrışmamış bileşen). Ek koşu iddiayı genişletmez; yalnız ızgara boşluğunu (40 -> 60) doldurup tabloyu daha pürüzsüz yapar. Bu açıdan GEREKSİZ.
2. Yine de okuyucu sorusu: "40'ta lif>0 var, 60'ta yok; 50'de ne oluyor?" Ek materyal tablosu fiyat ekseninde çizilecekse tek eksik nokta 50 TL/kg olur: bu durumda KOŞULLU gerekli (tek nokta).
3. Daha ucuz ve çoğu zaman yeterli alternatif: sabit-kesit yeniden maliyetleme. fp40 optimumunun (maliyet 454 220; x = `4,0,3,0,1,1,1,1,0,0,0,3,1,3,1,4` ve varyantları) lif kütlesi CSV'de yazılı değil (DOĞRULANAMADI); `--evalonly` ile tek değerlendirme (saniyeler) veya mevcut ASDUMP/`price_fr_fixedsection` yöntemiyle lif kg bulunursa fiyat ekseninde maliyet doğrusaldır: C(p) = 454 220 + kg x (p - 40); lifsiz 456 329'a eşitleme p* = 40 + 2109/kg. Sabit-kesit tablosundaki x2 lif kütleleri 254-445 kg aralığında; bu kütle varsayımıyla p* yaklaşık 44,7-48,3 TL/kg (hesap, ölçüm değil; bu tahmin DOĞRULANAMADI, çünkü fp40 çözümünün gerçek kg'ı bilinmiyor). Bu, "o tasarımın" break-even'idir; arama daha yüksek fiyatta başka bir tasarım bulabilir, dolayısıyla eşik iddiası yine yasak, ama okuyucuya fp40->60 aralığında lif>0 çözümün kendi başına neden elenmiş olabileceğini deterministik gösterir. Bu yolla yeni arama koşusu gerekmez (yalnız tek değerlendirme; IA'ya bildirilmesi yeterli, kampanya sayılmaz).
4. Koşu yapılacaksa öneri: tek nokta 50 TL/kg, aynı ikili, tohum 5001-5010, 10 koşu (~45-50 dk), `RUN_EX3_SENS3_*.bat` ayrı klasör. Üç nokta (55,50,45) önerilmez: ek materyal için orantısız, post-hoc aile 13'e büyür ve "eşik" imasını güçlendirir. 45 noktası yalnız evalonly p* < 45 çıkarsa anlamlıdır; p* > 50 çıkarsa 50 noktasında lif>0 beklenir ve sonuç beklenen yöndedir (bilgi kazancı küçük).
5. Etiketleme: "post-hoc, ön kayıtsız, n=10, ATO, tek fR x2 noktası, betimsel"; Holm ailesi büyütülürse (11) rapor edilen aile açıkça belirtilir ya da Holm hiç rapor edilmez; n/10 lif>0 ve medyan farkı öne çıkarılır; 50'de karışık sonuç (örneğin 4/10 lif>0) "aramanın bu noktada kararsız olduğu" şeklinde okunur, "eşik burada" diye değil. 0/10 de "50'de de seçilmedi" demektir, eşiğin 40-50 arasında olduğu kanıtı değildir.
6. Ön koşul ve onay: yeni koşudur; IA onayı + Critic'e sonuçlar sonrası sunum gerekir. Önerim sırası: (i) evalonly ile p* bandı (ücretsiz), (ii) IA ek materyal grafiğinde fiyat ekseni isterse tek nokta 50. Aksi halde koşu yapılmamalıdır; mevcut 6 fiyat noktası (0,10,20,40,60,90) ek materyal için yeterlidir.

## 5. Özet

Karar: KOŞULLU ONAY (sens2); Konu 2: KOŞULLU (tek nokta 50 TL/kg, yalnız IA ızgara isterse; önce evalonly/sabit-kesit yeniden maliyetleme).
