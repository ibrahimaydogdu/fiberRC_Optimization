# Materyal ve Metot Bölümü Revizyon Notları (Ses Kaydı Düzenlemesi)

### Genel ve Kritik Uyarılar (Tüm Metin İçin Geçerli)
1. **Yapay Zeka ve Taslak Notlarının Temizlenmesi:** Metin içerisinde parantez içinde veya cümle aralarında yer alan *"yazarların sayısal sınırıdır, Model Code'da yoktur"*, *"[DOĞRULANAMADI — kaynak?]"*, *"muhafazakâr bir kabuldür, kabulün literatür dayanağı yok"*, *"IA/Critic kararı"* gibi bizim kendi aramızda konuştuğumuz özel notlar ve yapay zeka uyarıları metinden tamamen arındırılmalıdır. Bunların hakem tarafından görülmesi çok amatör ve hoş olmayan bir görüntü oluşturur. Metin nihai ürün (makale) diline uygun, temiz bir hale getirilmelidir. Bir kabul yaptıysak *"bu şekilde kabul edilmiştir/alınmıştır"* denilip geçilmeli, olumsuz veya savunmacı ifadeler kaldırılmalıdır.
2. **Sürekli "Örnek 1, Örnek 2" Vurgusunun Kaldırılması:** Metnin ilk kısımlarında (Bölüm 2.1, 2.2 ve 2.3'te) daha örnekler tanıtılmadan sürekli *"Örnek 1'de şöyle yapıldı, Örnek 2 ve 3'te bu uygulanmadı"* şeklinde atıflar yapılması anlatım akışını ciddi şekilde bozmakta ve kafa karıştırmaktadır. Sanki her örnek için ayrı bir metodoloji varmış gibi bir algı oluşuyor. Bunun yerine tasarım kriterleri genel kurallar olarak anlatılmalı (örneğin: *"Deprem yükü uygulanan durumlarda/örneklerde şu kriterler kullanılmış, yalnızca düşey yük ve rüzgâr yükü olan benchmark örneklerinde ise şu kapsamlar ihmal edilmiştir"* denilmeli). Hangi örnekte hangi kuralların devre dışı bırakıldığı detayı, sadece Bölüm 2.5'teki örnek tanıtımlarında verilmelidir.
3. **Görsellerin (Figürlerin) Durumu:** PDF içerisinde yer alan şekiller (Şekil 1, 2, 3, 4) gri kutu (yer tutucu) olarak çıkmış, resimler görünmüyor. Bu görsellerin metni düzenleyen yapay zeka/kişi tarafından oluşturulup metnin içerisine düzgünce gömülmesi gerekmektedir. Görseller görünmediği için içlerindeki akış bozuklukları şu an kontrol edilememektedir.

---

### Bölüm 2.1: Problem Tanımı

* **1. Paragraf (Giriş ve Bölüm Tanıtımı):**
  * İlk cümledeki özne-yüklem kayması düzeltilmeli: *"Çalışmada geliştirilen algoritma, çelik lifli betonarme (SFRC) kirişli ve lifsiz betonarme çerçevelerin toplam maliyetini en aza indirecek şekilde ayrık tasarım değişkenlerini belirlemeyi amaçlamaktadır."*
  * İkinci cümle şu şekilde revize edilmeli: *"Algoritma; aynı arama uzayı, aynı kısıtlar ve aynı ceza fonksiyonu içerisinde hem lifli hem de lifsiz senaryolar için kullanılmıştır."*
  * Üçüncü cümlede "arama uzayı" yerine "parametreler" vurgusu yapılmalı: *"Lifli senaryoda, lifsiz tasarım parametrelerine ek olarak kiriş grubu başına lif tipi ve lif dozajı parametreleri eklenmektedir. Lif dozajının sıfır olması durumu ise lifsiz (standart) betonarme kirişe karşılık gelmektedir."*
  * Paragrafın sonundaki *"Üç optimizasyon örneği ve bir doğrulama örneği Bölüm 2.5’te tanıtılır."* cümlesi orada çok sırıtmış ve akışı bozmuş. Bunun yerine, Bölüm 2'nin genel organizasyonunu tanıtan kapsayıcı bir cümle yazılıp ana paragraf olarak bağlanmalı: *"Genel problemin tanımı Bölüm 2.1'de, oluşturulan kesit ve tasarım modeli Bölüm 2.2'de, optimizasyon mekanizması ve kullanılan üç optimizasyon yöntemi Bölüm 2.3'te, ETABS ile yapılan doğrulama adımları Bölüm 2.4'te (veya ek materyalde) ve incelenen yapısal örnekler ise Bölüm 2.5'te tanıtılmıştır."*

* **2. ve 3. Paragraf (Amaç Fonksiyonu ve Birim Fiyatlar):**
  * Metindeki *"amaç işlevi"* ifadesi *"amaç fonksiyonu"* olarak değiştirilmeli (İngilizceye çevrilirken zaten *objective function* olacak ancak Türkçe metinde fonksiyon demek daha doğru). *"Problemdeki amaç fonksiyonu; beton, kalıp, donatı ve lif maliyetlerinin toplamı olarak tanımlanmıştır (Denklem 1)."* denilebilir. Kalıp alanı ve beton hacmi hesap detayları mevcut haliyle kalabilir.
  * 3. paragraftaki *"Lif terimi yalnız kirişlerde sıfırdan farklı olabilir."* ifadesi yerine *"Lif terimi yalnızca kiriş tasarımı/hesabı için geçerlidir."* denilmesi daha şık olur.
  * Birim fiyatların Çizelge 1'de Türk Lirası (TL) cinsinden verildiği açıkça belirtilmeli (şimdilik TL kalsın, hakemlerden eleştiri gelirse dolara çeviririz).
  * **Organizasyon Hatası (Paragraf Taşıma):** Bölüm 2.1'in en sonunda (Çizelge 2'nin altında) yer alan *"Fiyatlar Çevre, Şehircilik ve İklim Değişikliği Bakanlığı 2026 birim fiyat listesindendir..."* diye başlayan paragraf bulunduğu yerde çok sırıtmış. Bu paragraf yukarıya, doğrudan **Çizelge 1'in hemen altına** taşınmalıdır. Ayrıca işçilik ve diğer fiyat noktalarının ek materyalde sunulduğu burada belirtilmelidir.

* **4. Paragraf (Tasarım Değişkenleri - Çizelge 1'in altı):**
  * Mevcut paragrafın ilk iki cümlesi (*"Tasarım değişkenleri ayrık ve indekslidir..."*) çok yavan kalmış ve akış problemi var. Şu mantıkla yeniden kurgulanmalı:
  * Önce tasarım değişkenleri gruplandırılarak tanıtılmalı: *"Tasarım değişkenleri; geometrik değişkenler (kolon grupları için kesit boyutları $b$ ve $h$; kiriş grupları için gövde genişliği $b_w$ ve yükseklik $h$) ile malzeme değişkenlerinden (beton sınıfı, kirişlerde lif tipi ve lif dozajı) oluşmaktadır."*
  * Ardından ayrık (discrete) olma durumu açıklanmalı: *"Donatı detaylarını sürekli değişken olarak aramamak adına tüm tasarım değişkenleri ayrık tutulmuş; her bir değişken oluşturulan kesit ve malzeme kataloğundan seçilmiştir."*
  * Sonrasında donatıların nasıl bulunduğu bağlanmalı: *"Boyuna donatı miktarları ve etriye aralıkları bir tasarım değişkeni olarak alınmamış; tasarım kurallarından ve minimum donatı koşullarından türetilen çıktılar olarak elde edilmiştir (Bölüm 2.2). Örneklere özgü tasarım havuzu sınırları ise Bölüm 2.5'te verilmiştir."*

* **5. ve 6. Paragraf (Kısıtlar ve Ceza Fonksiyonu):**
  * Buradaki anlatım sırası çok karışık, şu sırayla yeniden yazılmalı:
  * **Adım 1 (Kısıt Grupları):** Önce tasarımdaki kısıt sayısının örnekten örneğe değiştiği, ancak temel olarak 9 ana grupta (ailede) toplandığı ve detayların Çizelge 2'de verildiği söylenmeli.
  * **Adım 2 (Normalizasyon):** Ardından bu kısıtları genelleştirmek için talep ($D$) ve kapasite ($C$) sınırlarına bağlı olarak normalize edilerek kısıt fonksiyonuna dönüştürüldüğü ve genel gösterimin Denklem 2'de verildiği belirtilmeli (Bölüm 2.2'deki kapasite hesaplarına burada atıf yapılabilir). Bu kısım burada bitirilmeli.
  * **Adım 3 (Ceza Hesabı - Yeni Paragraf):** Alt paragrafta ceza fonksiyonuna geçilmeli. *"Kısıtları sağlamayan tasarımlar, amaç fonksiyonu cezalandırılarak büyütülür."* denilmeli. Ceza miktarının Denklem 3'e göre bulunduğu, burada tüm kısıtların değil, her bir kısıt ailesi/türü ($j$) içerisindeki en kritik (maksimum) ihlallerin alınıp toplandığı (toplam 22 kısıt türü üzerinden) açıklanmalı.
  * Denklem 4 anlatılırken *"T=0 ise ceza uygulanmaz ve Fp=C olur"* gibi gereksiz detaylara girilmemeli; zaten formülde $T=0$ olduğunda ceza fonksiyonu ile amaç fonksiyonunun eşit olduğu açıkça görülmektedir.

* **7. Paragraf ve Çizelge 2'nin Altı (Kapasite Tasarımı Geçişi):**
  * Ceza fonksiyonundan hemen sonra *"Süneklik düzeyi yüksek çerçevenin kapasite tasarımı zinciri..."* diye başlayan paragrafa geçiş çok sert olmuş. Buraya bir geçiş cümlesi/bağlaç eklenmeli veya alt başlık yapılmalı. Çizelge 2'deki $g_8, g_9$ gibi kapasite tasarımına dayalı kısıt ailelerine referans verilerek bağlantısı kurulmalı.
  * Çizelge 2'nin altındaki *"Örnek 2 ve örnek 3'te Bölüm 18 hükümleri uygulanmaz..."* paragrafında yine örnek numaralarına referans verilmemeli. *"Deprem yükü içermeyen, yalnızca düşey yük ve rüzgâr yükü altındaki benchmark örneklerinde süneklik düzeyi yüksek çerçeve hükümleri (Bölüm 18) uygulanmamıştır; ilgili kısıt kümeleri Bölüm 2.5'te detaylandırılmıştır."* denilip geçilmeli.

---

### Bölüm 2.2: Kesit Modeli (veya Tasarım Modeli)

* **Başlık ve Yapısal Organizasyon:**
  * *"Kesit modeli"* başlığı biraz zayıf kalmış; *"Tasarım Modeli"* veya *"Betonarme ve Lifli Betonarme Yapı Elemanlarının Tasarımı"* şeklinde güncellenebilir.
  * İçerikte önce lifsiz kirişler, sonra kolonlar, sonra lifli kirişler, ardından tekrar kolon kesmesi gibi dağınık bir akış var. İstenirse burası; **(1) Standart (Lifsiz) Kirişlerin Dayanımı, (2) Kolonların Dayanımı, (3) Çelik Lifli Kirişlerin Dayanımı** şeklinde üç alt gruba/başlığa ayrılabilir.
* **Metin İçine Gömülü Formüllerin Ayrılması:**
  * İlk paragrafta metnin içerisine gömülmüş olan elastisite modülü ($E_c = 4700\sqrt{f'_c}$), beton kesme dayanımı ($V_c$) ve etriye kesme dayanımı ($V_s$) ifadeleri metin içinden çıkarılıp ayrı ayrı numaralandırılmış denklemler (formüller) halinde yazılmalıdır. ($\phi = 0,75$ gibi sabit katsayıları ayrı formül yapmaya gerek yoktur).
  * İkinci paragraftaki $M_{2,min} = P_u(15+0,03h)$ ve ilerleyen paragraflardaki (Denklem 12'nin üstü ve altı) metin içine gömülü matematiksel ifadeler de numaralı denklem haline getirilirse metnin okunabilirliği ve akışı çok daha iyi olacaktır.
* **Paragraf İçi Düzeltmeler:**
  * 2. paragrafın sonundaki *"Örnek 1'de ötelenme etkisi..."* ifadesi *"Deprem yükü/ötelenme etkisi dikkate alınan durumlarda stabilite indeksi Q ile sınıflandırılır, diğer durumlarda ihmal edilir."* şeklinde genelleştirilmeli.
  * Karakteristik uzunluk ($l_{cs}$) anlatılırken parantez içinde yazılan *"(yazarların sayısal sınırıdır; Model Code'da yoktur)"* ve *"bu kabul doğrulanamamıştır"* gibi ifadeler kesinlikle silinmeli. Doğrudan *"Alt sınır $0,2h$ olarak alınmıştır."* ve *"Girdi olarak verilen $f_{R1}$ ve $f_{R3}$ değerleri karakteristik değer olarak kabul edilmiştir."* denilip geçilmeli.
  * Denklem 12'nin hemen üstündeki *"Sarılma bölgesinde lif katkısının sıfır alınması muhafazakâr bir kabuldür; kabulün literatür dayanağı [DOĞRULANAMADI — kaynak?]"* cümlesi tamamen kaldırılmalı. Varsa literatür kaynağı eklenmeli, yoksa *"Uç (sarılma) bölgelerinde lif katkısı sıfır alınmıştır."* denilerek net bir kabul olarak yazılmalı.

---

### Bölüm 2.3: Optimizasyon Yöntemi

* **1. Paragraf (Terminoloji ve Yazılım Platformu):**
  * Burada "optimizasyon yöntemi" yerine **"optimizasyon mekanizması"**, **"optimizasyon algoritması"** veya **"analiz platformu"** ifadeleri kullanılmalı ("yöntem" denildiğinde akla meta-sezgisel metodoloji geliyor). İstenirse burası *2.3.1. Analiz ve Yazılım Platformu* ve *2.3.2. Optimizasyon Yöntemleri* olarak iki alt başlığa ayrılabilir.
  * Metinde *"FemCore"* gibi özel dosya/kod isimleri yazılmasına gerek yoktur. Şu şekilde anlatılmalı: *"Çalışmada çerçeve analizleri, optimizasyon döngüsü içerisinde çalışan üç boyutlu özel bir sonlu elemanlar çözücüsü ile gerçekleştirilmiştir. İncelenen örneklerin modelleri ETABS platformunda oluşturulmuş, OAPI arayüzü üzerinden çalıştırılarak sonlu elemanlar çözücüsünün okuyabileceği hale getirilmiş ve optimizasyon işlemi bu çözücü üzerinden yürütülmüştür. Optimizasyon tamamlandıktan sonra elde edilen optimum sonuçların doğrulaması tekrar ETABS üzerinden yapılmıştır. Geliştirilen programın kaynak kodları ve ilgili veriler 'Veri Paylaşımı (Data Availability)' kısmında paylaşılacaktır."*
* **Meta-Sezgisel Yöntemler ve Akış Diyagramı:**
  * YAKO, BTO ve ATO yöntemlerinin anlatımında metin içindeki $\mu_i$ ve $\lambda_i$ gibi formüller numaralı denklem olarak yazılabilir.
  * Hakemlerin isteyebileceği göz önünde bulundurularak, bu üç optimizasyon yönteminin çalışma mantığını gösteren **üçlü yan yana bir akış diyagramı (flowchart)** eklenmesi anlaşılırlığı çok artıracaktır.
* **BTO ve ATO Hamle Yapısı Paragrafı (4. Paragraf):**
  * *"BTO ve ATO hamle yapısı hakkında kayıt: (i)... (ii)... (PCR-12)..."* şeklinde başlayan uzun ve savunmacı paragrafa hiç gerek yoktur, çok gereksiz detay verilmiş.
  * Bu paragraf tamamen silinip tek bir net cümleye indirilmeli: *"Orijinal algoritmalara bağlı kalmak amacıyla YAKO'da güncellemeler tek boyutlu olarak yapılırken, BTO ve ATO'da tüm boyutlarda değişkenlik gösterilmiş; ayrıca yöntemlerin tek boyutlu varyantları da üretilerek ek materyalde sunulmuştur."*
* **Ön Tasarım (Pre-design) Kısmı:**
  * Burada yine *"Örnek 1'de deterministik bir ön tasarım uygulanır... Örnek 2 ve 3'te yoktur"* karmaşası var. Neden sadece Örnek 1'de kullanıldığı mantıklı bir gerekçeye bağlanmalı: *"Çalışmada arama uzayını yönlendirmek ve özellikle deprem yükü içeren büyük ölçekli modellerde (Örnek 1) çözüm süresini ve iterasyon sayısını makul seviyede tutmak amacıyla iki aşamalı deterministik bir ön tasarım prosedürü geliştirilmiştir. Çözüm süresi kısa olan diğer örneklerde ise ön tasarım uygulanmamıştır."* (İstenirse Ön Tasarım ayrı bir alt başlık olarak verilebilir).
  * Metindeki *"doğrulanmamış kutu olarak etiketlenir"*, *"protokol değişikliğidir (PCR-13)"*, *"[DOĞRULANAMADI — IA/Critic kararı]"* gibi laboratuvar/kodlama jargonu ve iç yazışma notları tamamen temizlenmeli, sade ve akademik bir dille sadece yapılan işlem anlatılmalıdır.
* **Son Paragraf (İstatistiksel Testler):**
  * Bölüm 2.3'ün sonundaki Mann-Whitney U testi, Holm yöntemi, Wilcoxon testi gibi gruplar arası karşılaştırma ve istatistiksel testlerin anlatıldığı paragraf bu bölüme ait değildir. Bu paragraf buradan alınıp **Bulgular / Test Sonuçları** (veya Örneklerin değerlendirildiği) bölüme taşınmalıdır.

---

### Bölüm 2.4: ETABS-OAPI Doğrulama Kapıları

* **Bölümün Tamamen Ek Materyale Taşınması:**
  * Bölüm 2.4 (V0-V5 kapıları, SHA-256 özetleri, Çizelge 5 vb.) makalenin ana konusuyla doğrudan ilgili değildir ve ana metinde yer alması akışı bozmaktadır.
  * **Bu bölüm ana metinden tamamen çıkarılmalı ve Ek Materyale (Supplementary Material) taşınmalıdır.** Ana metinde (Bölüm 2.3'te) sadece *"Elde edilen sonuçların ETABS ile çapraz doğrulaması yapılmış olup, doğrulama prosedürü ve sonuçları Ek Materyalde sunulmuştur."* şeklinde tek cümlelik bir atıf yapılması yeterlidir. (Ek materyale taşınırken de içindeki *[DOĞRULANAMADI]* gibi notlar mutlaka temizlenmelidir).

---

### Bölüm 2.5: Örnekler

* **Genel Giriş:**
  * Önceki bölümlerdeki gereksiz örnek atıfları temizlendikten sonra, örneklerle ilk kez burada karşılaşılacağı için giriş kısmının akışı düzelecektir. *"Çalışmada üç optimizasyon örneği incelenmiş olup özellikler Çizelge 6'da özetlenmiştir."* şeklinde girilmeli.
  * Literatürden uyarlanan örneklerin (Duysak vd., 2023; Negrin ve Chagoyén, 2022) yanlarına referansları düzgünce eklenmeli.
* **Olumsuz İfadelerin Temizlenmesi:**
  * Örnek 2 ve Örnek 3 anlatılırken yazılan *"kaynak sonuçları yeniden üretilmez, kıyaslama veya doğrulama olarak kullanılmaz"*, *"tasarımların ACI birleşimlerine uygun olduğu iddia edilmez"* gibi negatif ve savunmacı ifadeler çıkarılmalıdır. Bunun yerine *"Örneklerin geometri ve yük tanımları ilgili çalışmalardan uyarlanmış, analiz ve tasarımlar ise bu çalışmada geliştirilen model ve Bölüm 2.2'de belirtilen kriterler çerçevesinde gerçekleştirilmiştir."* şeklinde pozitif ve akademik bir dil kullanılmalıdır.
  * Örnek 1'in içindeki *"[DOĞRULANAMADI — çatı tabaka kalınlıkları...]"* gibi notlar temizlenip net değer neyse o yazılmalıdır.
* **Bölüm 2.5.4 (Doğrulama Örneği - Tez Örneği):**
  * *"Doğrulama örneği, tezdeki iki katlı..."* diye başlayan **Bölüm 2.5.4 tamamen kaldırılmalıdır.** Bir makalede "tezdeki örnek" diye bir ifade kullanılmaz, üstelik içinde doğrulanmamış yükler ve yapılmamış analiz notları var. Çok anlamsız duruyor; Çizelge 6'dan ve metinden tamamen çıkarılmalıdır.

---

### Bölüm 2.6: Sınırlamalar

* **Bölümün Tamamen Kaldırılması:**
  * Materyal ve Metot bölümünün altında **"2.6 Sınırlamalar"** diye bir bölüm kesinlikle olmaz. Üstelik bu bölümde çalışmayı sürekli kötüleyen, *"deneylerle doğrulanmamıştır"*, *"kök neden araştırılmamıştır"*, *"farkın nedeni ayrıştırılmamıştır"* gibi hakeme doğrudan makaleyi reddetmesi için koz veren son derece tuhaf ve gereksiz ifadeler yer almaktadır.
  * **Bölüm 2.6 komple silinmelidir.** (Eğer çalışmanın metodolojik bir kabulü veya kapsam sınırı vurgulanmak isteniyorsa, bu durum ilgili bölümde tek bir pozitif cümleyle "kabul" olarak verilir ya da makalenin en sonunda, Sonuçlar/Tartışma bölümünde gelecek çalışmalara öneri olarak kısaca bahsedilir).