# Critic incelemesi: fp_recost_fr2 (arama sonucu tasarımların `--evalonly` yeniden maliyeti)

Tarih: 2026-12-06 · Rol: Critic Agent (salt-okunur; proje dosyası değiştirilmedi, arama/koşu yok; yalnız tek-değerlendirme `--evalonly`, geçici dosyalar scratchpad'de).
Denetlenen: `04_Results/ex3/campaign/analysis/fp_recost_fr2.md` (SHA-256 `03a79471…100f`, HANDOFF ile aynı, doğrulandı) ve `03_Code_Execution/tools/ex3_fp_recost.py` (SHA-256 `d325fc00…3494`, aynı, doğrulandı).

## GENEL KARAR: KOŞULLU ONAY (yalnız ek materyal)

Sayılar ve hesap doğru; betikte sayıyı bozan hata yok. Koşullar yorum dilindedir: rapordaki özet (medyan p*) yanıltıcı seçilmiş, "doğrusallık denetlendi" iddiası betiğin yaptığından geniş, ve HANDOFF (216)'daki "doğrulandı / çelişmez" ifadeleri sınırlandırılmalı. Makale ana metnine giriş yok.

## Bulgular (önem sırası)

**B1. Özet istatistiği (medyan/min p*) yanlış büyüklüğü öne çıkarıyor; yararlı olan zarf (maks p*) ve bir VARLIK kanıtı.**
Tasarım başına maliyet doğrusu C_i(p) = lif_dışı_i + kg_i·p. Lifsiz referans yatay (456 328,855). En az bir lifli tasarımın lifsizden ucuz olduğu fiyatlar kümesi p < max_i p*_i = **47,64 TL/kg** (fp40 koşu 6, 168 kg). Medyan 45,5 veya fp10 için 41,1 bu açıdan anlamsız (fp10/fp20 tasarımları düşük fiyat için seçilmiş, p*'ları sistematik düşük). Doğru ve sağlam cümle bir VARLIK ifadesidir: "fR×2'de, `fp40_run06` x vektörü (168 kg) 47 TL/kg'da lifsizden ucuzdur (bağımsız hesap: 456 220,87 < 456 328,86 TL)". Bu bir alt sınırdır; üst sınır bilgisi yoktur (aramalar 60 ve 90'da lifsiz buldu, ama ATO global optimum garantisi vermez).
Ek kanıt: 168 kg tasarım ile 384 kg tasarım 43,82 TL/kg'da eşit maliyetlidir (hesap: (448 324,866 − 438 859,939)/(384−168)); 40 TL/kg'da 384 kg olan daha ucuzdur (454 220 vs 455 045). Yani fp40 koşu 6 daha kötü (≈ %0,18) bir tasarımda kalmış: 10 000 FE'de ATO aynı tasarıma yakınsamıyor (9 koşu 384 kg, bunların biri farklı: koşu 8 = 454 582). Bu, "optimum" dilinin yasak kalmasının somut gerekçesi ve raporda belirtilmeli.

**B2. Betiğin "doğrusallık denetimi" iddiası tautolojik; boşluk bu incelemede kapatıldı.**
Betik `kg = fibre/fiyat` hesaplar (satır 52); sonra p*'ı bu kg ile kurar. Yani "kg × fiyat doğrusal" varsayımı betikte HİÇ sınanmıyor; sınanan yalnız lif dışı maliyetin ve T'nin fiyat 0 ile kendi fiyatı arasında aynı olması (iki nokta). Rapordaki "(30/30 eşit → kg × fiyat doğrusallığı denetlendi)" (HANDOFF 216) fazla geniş. Bağımsız kontrol: 30 tasarımın hepsini 25, 50, 90 TL/kg ve p*'ta da değerlendirdim; maliyet = lif_dışı + kg·p ile mutlak sapma 0,0000 TL; p*'ta C(p*) − 456 328,855 = 0,0 (30/30). Doğrusallık bu 30 tasarımda fiilen sağlandı; ama kanıt rapora değil bu incelemeye ait. Absolü kg değerinin (hacim × doz) elle bağımsız hesabı DOĞRULANAMADI (yalnız fiyattan bağımsız sabit olduğu gösterildi).

**B3. Bağımsız yeniden hesap: 30/30 uyuşuyor.**
Kendi betiğimle (`bestFeasible_x` satırı, `--evalonly --fibre 1 --fr 2.00 --fibreprice P --noex 1 --dd 0`):
- Yeniden maliyet = CSV `bestFeasible cost` = Fpen: 30/30 birebir (fark 0,0000; Fpen = cost → tasarımlar uygun).
- Lif kg: fp40 {384 ×8 (run 1–5, 7, 9, 10), 168 (run 6), 384 (run 8)}; yani 9×384 + 1×168; fp20 420 ×9 + 444 (run 8); fp10 480 ×9 + 456 (run 10). Rapordaki tabloyla aynı.
- Lif dışı: 438 859,939 (fp40, 9 koşu), 448 324,866 (run 6), 439 222,641 (run 8); fp20 437 553,341 / 437 094,412; fp10 436 577,611 / 437 036,540. Tablo ile aynı; 0 TL/kg değerleri aynı.
- p*: 45,492; 47,643 (run 6); 44,547 (run 8); 44,704; 43,321; 41,148; 42,308. Rapor ile aynı (2 ondalık).
- Lifsiz referans: 456 328,85515 (kampanya ATO lifsiz, 30/30 koşuda aynı, `out/EX3_ATO_plain_*` ile doğrulandı; ayrıca fp60/fp90 sens2 20/20 koşuda aynı). `asdump_opt.csv` 456 328,86 ile uyumlu. Formül p* = (456 328,855 − lif dışı)/kg doğru.
- Donmuş ikili: 8 dosyanın SHA-256'sı `RUN_EX3_SENS_PRICE_FR.bat` listesiyle ve `bin_ax` içeriğiyle birebir (Ex3RunnerT3AX.exe `8bcc277f…62e1`, FemRcModel `c1a95951…f5a9`, RcCore `14f84b75…beef`, Ex3Model `0828f28f…3477`, Ex2Model `f7207d66…66bb`, FemCore `8da9dfd2…c0c8`, MathNet `85cbaa2c…a254`, System.ValueTuple `ad95c2b9…1d1a`).
Not: "yeniden maliyet = CSV maliyet" kontrolü aynı ikiliyle aynı tasarımın belirlenimciliğini gösterir; modelin doğruluğunu veya ETABS uyumunu göstermez (rapor bunu zaten ikili yeniden üretimi olarak adlandırıyor, doğru).

**B4. Betik okuma riski: sonuca etkisi yok, ama dokümante edilmeli.**
- `x` satırı: betik `x,` satırını okur (satır 49), `bestFeasible_x` değil. 30/30 CSV'de `x == bestFeasible_x` (kontrol ettim), CSV `cost` = `Fpen` satırından alınıyor (= bestFeasible maliyeti). Güvenli ama betik bunu denetlemiyor; bir infeasible-son-x durumunda yanlış okuma riski. Öneri: betiğe `x == bestFeasible_x` ve `feasible,True` kontrolü.
- Lif dışı = concrete + rebar + formwork: stdout'taki 2 ondalıklı yuvarlanmış değerlerin toplamı. `cost − fibre` ile fark ≤ ~0,015 TL; p*'a etkisi ~1e-4. Tanım doğru (kalem sayısı ve şablon `asdump_opt.csv` ile uyumlu: beton + donatı + kalıp + lif).
- Fiyat 0 değerlendirmesi: `--fibreprice 0` kabul ediliyor ve lif maliyeti 0, T ve lif dışı maliyet aynı; kg bu çağrıdan değil kendi fiyat çağrısından türetiliyor (doğru, 0'da kg tanımsız).
- fp0 hücreleri hariç: nedeni (kg = fibre/0 tanımsız) betik içinde yalnız `if pr else nan` ile, raporda ise HİÇ açıklanmamış. fp0 tasarımları (ör. fr2 fp0 koşularında 4,0,3,0,1,1,1,1,0,0,0,3,0,5,0,5; lif dışı 436 577,6) başka bir fiyatta değerlendirilip kg çıkarılabilirdi; zarf (B1) bunlarla da hesaplanabilir. Eksiklik, hata değil; raporda gerekçe yazılmalı.
- `CPLAIN` sabit kodlu (456 328,855); dosyalardan okunmuyor. Değer doğru (fark 1,5e-4 TL; p*'a etkisi ihmal edilebilir). Kaynak yorumu betikte var; rapora da eklenmeli.
- Ekle: rapor, dil olarak "Lifsize göre %" gibi ASCII/aksan karışık; UTF-8 sorunu yok. Ekstra: fR×1 hücreleri bilinçli dışarıda, raporda yazılı.

**B5. HANDOFF (216) ve rapordaki yorumlar: üç ifade fazla.**
1. "Critic'in tahmini (≈ 45–48) doğrulandı": Review_sens2_critic'te 45–48 sabit-kesit varsayımıyla bir TAHMİN idi, doğrulama aracı bu değildi (aynı belgede sabit-kesit break-even 23,6–26,4). Değer aralıkla uyumlu çıktı; "doğrulandı" yerine "aralıkla uyumlu çıktı" yazılmalı. Üstelik aralık, medyanlarla değil B1 zarfıyla (maks 47,64) karşılaştırılmalı.
2. "30 tasarımın hiçbirinde p* ≥ 47,7 değil": çift olumsuz ve içerikçe yalnız "maks p* = 47,64" demenin dolambaçlı hali; "aramanın eşik fiyatı bu değil" kuralıyla birlikte okununca yanıltıcı. Sadeleştir: "incelenen 30 tasarımda p* en çok 47,64". Kapsam yalnız fp40/20/10 aramalarının bulduğu tasarımlar; seçilim yanlılığı var (düşük fiyatlı aramalar lif-yoğun tasarımı tercih eder).
3. "60 ve 90'da 10/10 lif=0 ile çelişmez ... tutarlıdır": yön doğru (30 tasarımın hepsi 60'ta lifsizden pahalı; ör. 384 kg tasarım 461 899,9 TL) fakat bu, 60/90 aramalarının sonucunu açıklamaz veya bağımsız desteklemez; yalnız ele alınan tasarımların 60'ta rakip olmadığını söyler. 60/90'da arama farklı (düşük kg, yüksek p*) bir tasarım bulabilirdi; bulunamadığı arama sonucudur. "Çelişmez" kabul, "destekler/doğrular/açıklar" yasak. Kabul edilebilir sürüm: "30 tasarımın maliyet doğruları 60 ve 90 TL/kg'da lifsiz referansın üstündedir; bu, sens2 sonucuyla çelişen bir tasarım olmadığı anlamına gelir; mekanizma kanıtı değildir."
4. "p* ... aramanın eşik fiyatı DEĞİLDİR" doğru ve korunmalı; ancak B1'deki alt sınır ifadesi (varlık kanıtı) bununla çelişmez, tamamlar: p*_maks bir TASARIMA ait; global eşik için yalnız alt sınır verir.

**B6. Eksik uyarılar (rapor "Okuma sınırı" bölümüne eklenmeli).**
- fR×2 ölçeği kaynaksız duyarlılık noktasıdır (`FibreTable.vb` fR1 ve fR3'ü birlikte çarpar; Review_sens_critic K3). p* yalnız bu nokta için; fR×1 ve ×0,5 için p* yok, genelleme yok.
- Tek model/ikili/yük durumu (Ö3, fp ızgarası {10,20,40}); n=10 koşu/hücre; aynı ATO kuralı.
- Tasarımlar ETABS'te yeniden doğrulanmamış (V3 yalnız P/A tasarımları); p* program (FEM) maliyetidir.
- Tabloda lifli kesit/sınıf değişimi (donatı tasarrufu mu, kesit küçülmesi mi) ayrıştırılmadı; "fp40'ta 384 kg, sabit kesit adayları 254–509 kg" karşılaştırması mekanizma değildir.

## Yapılamaz iddialar

- Aramanın veya optimumun eşik fiyatı (ör. "eşik ≈ 45–48", "40 ile 60 arasında 47 civarı"); yalnız "bir tasarım 47 TL/kg'da lifsizden ucuz" (varlık, alt sınır) yazılabilir.
- "Lif ekonomik değil/pahalı" ve "lif ekonomik" (fiyat-fR noktasına bağlı; fR×2 kaynaksız).
- "Lifli ≥ lifsiz" ve "lifli < lifsiz" genel cümleleri; 0 TL/kg'ı kazanç olarak sunmak.
- Mekanizma (fR×2 mi, fp40 mi, kesit küçülmesi mi) iddiası.
- "Critic tahmini doğrulandı", "60/90 sonucu açıklandı/doğrulandı", "doğrusallık denetlendi" (betikte tautolojik).
- "Optimum", "ATO aynı tasarıma yakınsadı" (fp40 koşu 6 ayrı tasarımda).
- p*'ı medyan veya aralıkla "bağlanma fiyatı" diye genelleştirmek.

## Makaleye / ek materyale giriş koşulları

Ana metin: giriş YOK. Ek materyal (bölüm J devamı): KOŞULLU, aşağıdaki düzeltmelerle.
1. Raporda özet, medyan yerine (veya yanında) maks p* = 47,64 ve 168 kg tasarımın x vektörü; "alt sınır, varlık kanıtı" etiketi.
2. fp0 hariç tutma gerekçesi ve fR×1 hariç tutma cümlesi.
3. Doğrusallık cümlesi düzelt: "lif dışı maliyet ve T fiyattan bağımsız (2 nokta); kg×fiyat bağımsız olarak 25/50/90 TL/kg ve p*'ta sınandı (Critic, 30/30)" veya betiğe bu kontrol eklenip yeniden koşulur (yeni arama değildir, SHA yenilenir).
4. Betiğe `x == bestFeasible_x` ve `feasible,True` kontrolü; CPLAIN kaynağı rapora yazılsın.
5. HANDOFF (216) cümleleri B5'e göre yumuşatılsın ("doğrulandı" → "aralıkla uyumlu", "çelişmez" kapsamlı).
6. Etiketler: "post-hoc, betimsel, fR×2 kaynaksız ölçek, n=10, program maliyeti; ETABS ile doğrulanmadı".
7. Makaleye girişte Critic + IA onayı; eşik fiyat/mekanizma/ekonomi hükmü yasak kalır.

Doğrulanamayanlar: kg'ın hacim × doz ile elle bağımsız çıkarımı (DOĞRULANAMADI); p*'ın ETABS ile doğrulanmış tasarım maliyeti olduğu (DEĞİL, yalnız program maliyeti); 40–60 TL/kg arasında arama davranışı (veri yok).
