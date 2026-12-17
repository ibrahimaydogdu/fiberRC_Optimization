---
title: "Çelik lifli kirişli betonarme çerçevelerin maliyet optimizasyonu: ETABS-OAPI ile yeniden analizli meta-sezgisel arama"
---

[✱ Başlık öneridir (kısaltıldı, 2026-12-02); nihai başlık yazarların kararıdır.]

**Özet**

Çelik liflerin bir betonarme çerçevenin maliyetini düşürüp düşürmediği kesit boyutlarına, beton sınıfına, lif dozuna ve birim fiyatlara bağlıdır; bu nedenle soru, lifin hangi koşullarda seçildiğidir. Bu çalışmada lifsiz ve çelik lifli betonarme (SFRC) kirişli çerçevelerin maliyet enküçüklenmesi, lif tipi ve dozunun tasarım değişkeni olduğu ayrık bir optimizasyon problemi olarak kurulmuştur; lifli senaryo, sıfır doz olarak lifsiz tasarımı içerir. Diğer değişkenler kiriş ve kolon gruplarının kesit boyutları ile beton sınıflarıdır; boyuna donatı ve etriye tasarımdan türetilir. Kesit kapasiteleri ACI 318-14'e göre, lif katkısı ise lif üreticisinin sağladığı artık eğilme dayanımlarıyla fib Model Code 2010'a göre hesaplanmıştır. Maliyet beton, kalıp, donatı ve lifi içerir; birim fiyatlar resmî inşaat birim fiyat listesinin 2026 değerleridir. Optimizasyon döngüsü yazarların yazdığı bir sonlu eleman çözücüsünde çalışır; ETABS-OAPI modellerin kurulması ve seçilen tasarımların yeniden analizi için kullanılır. Yapay arı kolonisi (YAKO), biyocoğrafya tabanlı optimizasyon (BTO) ve ağaç-tohum algoritması (ATO) aynı bütçe, kesit havuzu ve ceza altında bağımsız aramalar olarak koşturulmuştur. Örnekler yerçekimi yüklü, 21 elemanlı iki boyutlu üç katlı çerçeve; yerçekimi ve rüzgâr yüklü, 42 elemanlı üç boyutlu iki katlı çerçeve; deprem yüklü (TBDY-2018), 116 elemanlı üç boyutlu dört katlı konut çerçevesidir. [SONUÇ BEKLİYOR: 42 elemanlı örneğin (Örnek 2) optimizasyonu henüz koşulmamış bir kampanyaya bağlıdır; tamamlanana kadar özet iki optimize edilmiş örnek ile ETABS kayıtlı bir modeli belirtir.] İstatistik, bağımsız koşular, Holm düzeltmeli Mann-Whitney U testi ve Vargha-Delaney etki büyüklüğü ile yapılmıştır. [SONUÇ BEKLİYOR: lifsiz ve lifli senaryo maliyet karşılaştırması; kaynak 04_Results/ex2_stats_campaign4.md, 04_Results/phase3_stats.md; kapılar V3 ETABS, S2, Critic, IA.] [SONUÇ BEKLİYOR: ETABS yeniden analiz sonucu; kaynak 04_Results/ex1_v3/, 04_Results/ex2/v3_etabs/, 04_Results/ex3/v3a/; kapılar V3, Critic, IA.]

**Anahtar kelimeler:** çelik lifli beton; çerçeve optimizasyonu; meta-sezgisel yöntemler; ETABS OAPI; ACI 318-14; fib Model Code 2010; maliyet enküçüklenmesi


<!--
DURUM: TASLAK (2026-12-01), Literature Analyst + Academic Stylist. Numaralama: bu bölüm denklem/çizelge/şekil içermez; Yöntem (2.x) numaralarına dokunulmaz.
Atıf kuralı: yalnız REFERENCES_ALL.md'de DOĞRULANDI/KISMEN olan kaynaklar. Her cümlenin kaynak dayanağı 01_Literature/LITERATURE_REVIEW_NOTES.md'de.
Paragraf eşleşmesi: 01_Introduction_EN.md ile birebir (9 paragraf).
-->

# 1. Giriş

Kaveh ve Sabzi (2011), betonarme (BA) düzlem çerçevenin maliyetini tüm elemanların beton, kalıp ve donatı çeliği maliyetlerinin toplamı olarak tanımlamış ve bu maliyeti ACI 318-08 altında ayrık eleman boyutları üzerinden en aza indirmiştir. Betonarme çerçevelerin maliyet minimizasyonu sonrasında genetik algoritmalar (Rajeev ve Krishnamoorthy, 1998; Camp vd., 2003; Govindaraj ve Ramasamy, 2007), benzetimli tavlama (Paya vd., 2008), armoni araması (Akin ve Saka, 2015), büyük patlama-büyük çöküş (Camp ve Huq, 2013) ve yapay arı kolonisi algoritması (Tapao ve Cheerarot, 2017) ile ele alınmıştır. Kaveh ve Sabzi (2011) çalışmasında tasarım değişkenleri ayrık eleman boyutlarıdır ve kısıtlar tasarım yönetmeliğinden gelir.

Negrin ve Chagoyén (2022), betonarme optimizasyon çalışmalarının çoğunun tekil elemanlar veya düzlem çerçeveler üzerinde yapıldığını, üç boyutlu betonarme binaların ise az incelendiğini belirtmiş; üç boyutlu bir çerçeveyi maliyet, gömülü enerji ve CO₂ salımı için biyocoğrafya tabanlı optimizasyonla optimize etmiştir. Duysak vd. (2023) iki boyutlu bir betonarme çerçeveyi çiçek tozlaşma algoritmasıyla optimize etmiştir. Üç yeni çalışma optimizasyon algoritmasını bir analiz programına bağlamaktadır. Maguiña Molina ve Olarte Navarro (2026) üç boyutlu çerçeveler için genetik ve parçacık sürüsü algoritmalarını CSi API üzerinden ETABS'e bağlamıştır, yani ETABS onların optimizasyon döngüsünün içinde çalışır; Güldal vd. (2026) Jaya ve Rao algoritmalarını bir matris yer değiştirme analiziyle kullanmış; Phan ve Phan (2026) ise Jaya algoritmasını ve bir genetik algoritmayı ETABS-OAPI üzerinden ETABS'e bağlayan bir Python programı geliştirmiş ve TCVN 5574:2018'e göre tasarlanan üç ve altı katlı üç boyutlu betonarme çerçevelerin beton ve donatı maliyetini en aza indirmiştir. Bir optimizasyon algoritmasının ETABS'e bağlanması bu nedenle yerleşik bir uygulamadır; okuduğumuz özetlerde ve başlıklarda, Phan ve Phan'ın (2026) ise tam metninde, bu çalışmaların hiçbirinde lif bir tasarım değişkeni değildir.

ACI 318M-14, şerhinde "yönetmeliğin yalnızca süreksiz deformasyonlu çelik liflerin kesmeye karşı kullanımını ele aldığını" belirtir (ACI Committee 318, 2014, R26.4.2.1(a)(11)); dolayısıyla çelik liflerin kirişlerdeki eğilme katkısı başka bir belgeden alınmalıdır. fib Model Code 2010 bu katkıyı, çentikli prizmaların üç noktalı eğilme deneyinde 0,5 mm ve 2,5 mm çatlak ağzı açıklığı (CMOD) değerlerinde elde edilen artık eğilme çekme dayanımları $f_{R1k}$ ve $f_{R3k}$ üzerinden verir (fib, 2012a; European Committee for Standardization [CEN], 2007). Aynı belge, $f_{R1k}/f_{Lk} > 0{,}4$ ve $f_{R3k}/f_{R1k} > 0{,}5$ koşulları sağlandığında, lifin taşıma gücü sınır durumunda geleneksel donatının yerini alabileceğini kabul eder; burada $f_{Lk}$ orantılılık sınırının karakteristik değeridir (fib, 2012a).

Çelik lifli betonarme kirişlerde yapılan deneyler, bu ikamenin yan etkisiz olmadığını göstermektedir. Meda vd. (2012) üç lif içeriğine sahip yedi gerçek ölçekli kirişi denemiş; yeterli miktarda lifin göçmeyi beton ezilmesinden çelik kopmasına kaydırdığını bildirmiş ve liflerin betonarme elemanların dönme kapasitesini azaltabileceği kaygısını tartışmıştır. Dancygier ve Berkover (2016), donatı oranı %0,5'in altındaki lifli kirişlerde süneklik oranlarını, lifsiz kontrol kirişlerine göre %50-80 daha düşük ölçmüştür. 30 veya 60 kg/m³ çelik lif içeren iki açıklıklı kirişlerde Mahmood vd. (2018) daha yüksek yük kapasitesi, daha küçük aralıklı daha fazla çatlak ve moment yeniden dağılımı için yeterli dönme kaydetmiştir. Çelik lifli betonarme elemanlarda daha dar ve daha sık çatlaklar Tiberti vd. (2015) tarafından da bildirilmiş; Pająk ve Wandzik (2021) boyuna donatının bir bölümünün geri dönüştürülmüş çelik liflerle değiştirilmesini denemiştir. Az donatılı sığ SFRC kirişlerin sünekliği Nogales vd. (2025) tarafından, Model Code 2020 çerçevesinde ise Colombo vd. (2023) tarafından incelenmiştir.

Donatılı ve donatısız çelik lifli betonun (SFRC) eğilme davranışı için analitik modeller bulunmaktadır (van Zijl ve Mbewe, 2013; de Montaignac vd., 2012); ancak doğrulukları aynı düzeyde değildir. Foster ve Parvez (2019), betonarme kirişlerde çelik lifin dayanım katkısı için çok sayıda model geliştirildiğini, güvenilirlikleri üzerine ise az çalışma yapıldığını belirtir. Tasarım optimizasyonu için bu, lif teriminin kapasite hesabına bir model belirsizliğiyle birlikte girdiği ve kapasite kontrolünün mühendislerin kullandığı bir tasarım programında yeniden üretilebilir olması gerektiği anlamına gelir.

Liflerin bir çerçevenin toplam maliyetini düşürüp düşürmediği aynı zamanda ekonomik bir sorudur. Çevre, Şehircilik ve İklim Değişikliği Bakanlığı'nın 2026 birim fiyatlarıyla (ÇŞİDB, 2026), 90 TL/kg fiyatlı 30 kg/m³ iki ucu kancalı çelik lif, 1 m³ betonda 2 700 TL tutar; bu tutar C30/37 betonun birim fiyatının (3 649,35 TL/m³) %74'üne eşittir. Lif, deneylerde donatı kütlesini, etriye ihtiyacını veya kiriş derinliğini azaltabilmektedir; bir çerçevede bunu yapıp yapmadığı bu çalışmanın sınadığı sorudur ve olası tasarruflar söz konusu maliyetle tartılmalıdır. Çerçevede denge yalnız kirişe bağlı değildir: kiriş rijitliğindeki değişim eleman kuvvetlerini yeniden dağıtır, kat ötelemesini değiştirir ve kolon taleplerini etkiler. Bu nedenle denge, lifsiz ve lifli tasarım için aynı kısıtlar altında çerçeve düzeyinde aranmalıdır. Bu makalenin sorusu bu nedenle lifin genel olarak ekonomik olup olmadığı değil, hangi fiyat ve tasarım koşullarında seçildiğidir.

Lif içeren betonla çerçeve optimize eden çalışmalar tarandı (Ek Materyal Bölüm S5). Gencturk (2013), yaşam döngüsü maliyetiyle bir optimizasyon çerçevesinde betonarme ve mühendislik çimentolu kompozit (ECC) çerçeveleri karşılaştırmıştır; buradaki çimentolu kompozit çelik lifli beton değildir. Mendiburu Alván vd. (2024) tek açıklıklı, tek katlı bir SFRC portal çerçeveye benzetimli tavlama uygulamış, 20 kg/m³ optimum lif dozajı bildirmiş ve tasarımı ETABS'te kontrol etmiştir. fib Model Code 2010'un kendisi çerçeve optimizasyonunda geleneksel betonarme deprem tasarımı için yer almıştır (Mergos, 2017). Bu sınırlı taramada (ağırlıklı olarak başlık düzeyinde) incelenen kayıtlar arasında, çok katlı çerçevelerin kirişlerinde çelik lif tipi ve dozajını ayrık tasarım değişkenleri arasına alan, tasarım kapasitelerini fib Model Code 2010'a göre hesaplayan ve sonucu aynı katalog, kısıt ve ceza altında elde edilen lifsiz betonarme tasarımla karşılaştıran bir çalışma bulamadık.

Bu çalışma böyle bir çerçeve geliştirmektedir. Tasarım vektörü, kiriş ve kolon grupları için kesit boyutlarını ve beton sınıflarını, lifli senaryoda ise kiriş grubu başına bir lif tipi ve dozajını içerir; sıfır dozaj lifsiz betonu temsil eder. Kesit kapasiteleri ACI 318-14'e, kirişlerde lif katkısı lif üreticisinin sağladığı artık dayanımlarla fib Model Code 2010'a göre hesaplanır. Çerçeve analizi optimizasyon döngüsünün içinde çalışan bir sonlu eleman çözücüsüyle yapılır. ETABS döngünün parçası değildir: modeller, çözücünün okuyabilmesi için ETABS'te Açık Uygulama Programlama Arayüzü (OAPI) üzerinden oluşturulur ve seçilen tasarımlar ETABS'te yeniden analiz edilir. Bu, ETABS'i döngünün içinde çalıştıran Maguiña Molina ve Olarte Navarro (2026) çalışmasından farklıdır. Maliyet fonksiyonu, 2026 ÇŞİDB birim fiyatlarıyla beton, kalıp, donatı ve lif maliyetlerinden oluşur. Yapay arı kolonisi (Karaboga, 2005; Karaboga & Başturk, 2007), biyocoğrafya tabanlı optimizasyon (Simon, 2008) ve ağaç tohum (Kiran, 2015) algoritmaları bağımsız aramalar olarak kullanılmış; sonuçlarının aralığı raporlanmıştır.

Boyutu artan üç çerçeve incelenmiştir: yerçekimi yüklü, 21 elemanlı, iki boyutlu, üç katlı çerçeve (Örnek 1), düşey yük ile rüzgâr yüklü, 42 elemanlı, üç boyutlu, iki katlı çerçeve (Örnek 2) ve deprem yüklü, 116 elemanlı, üç boyutlu, dört katlı konut çerçevesi (Örnek 3). [SONUÇ BEKLİYOR: Örnek 2'nin optimizasyonu henüz koşulmamış bir kampanyaya bağlıdır; tamamlanmazsa optimizasyon iddiası Örnek 1 ve 3'ü kapsar, Örnek 2 ETABS kayıtlı bir model olarak verilir (IA kararı 2026-12-01).] Optimize edilen her örnekte lifsiz ve lifli senaryo özdeş koşullarda koşulmuş, seçilen tasarımlar ETABS'te yeniden analiz edilir.


# 2. Materyal ve Metot

## 2.1 Problem tanımı

Çalışmada geliştirilen algoritma, çelik lifli betonarme (SFRC) kirişli ve lifsiz betonarme çerçevelerin toplam maliyetini en aza indirecek şekilde ayrık tasarım değişkenlerini belirlemeyi amaçlamaktadır. Lifsiz ve lifli senaryo aynı temel kesit kataloğunu, aynı kısıtları ve aynı ceza fonksiyonunu paylaşır. Lifli senaryoda, lifsiz senaryonun tasarım parametrelerine ek olarak kiriş grubu başına lif tipi ve lif dozajı parametreleri eklenmektedir; lif dozajının sıfır olması durumu lifsiz (standart) betonarme kirişe karşılık gelmektedir.

Amaç fonksiyonu, çerçevenin beton, kalıp, donatı ve lif maliyetlerinin toplamıdır (Denklem 1). Beton hacmi ve kalıp alanı eleman eksenleri arasındaki net boydan, donatı kütlesi eksen boyundan hesaplanır. Kalıp alanı kirişlerde Örnek 3'te döşeme kalınlığı $t_s$ düşülerek $(b + 2(h - t_s))L$, Örnek 1 ve 2'de düşüm yapılmadan $(b + 2h)L$ ile; kolonlarda çevre uzunluğundan $2(b + h)L$ ile hesaplanır. Döşeme betonu ve döşeme donatısı tasarım değişkeni olmadığından maliyete katılmaz.

$$
C(\mathbf{x}) = \sum_{i}\left[V_i\,p_{c}(f'_{c,i}) + A_{f,i}\,p_{f} + m_{s,i}\,p_{s} + w_{lif,i}\,V_i\,p_{lif}\right]
$$

Denklem 1'de $\mathbf{x}$ tasarım vektörünü, $V_i$ eleman $i$'nin beton hacmini (m³), $p_c$ beton sınıfına bağlı birim fiyatı (TL/m³), $A_{f,i}$ kalıp alanını (m²), $p_f$ kalıp birim fiyatını (TL/m²), $m_{s,i}$ boyuna ve enine donatı kütlesini (kg), $p_s$ donatı malzeme ve işçilik bedelinin toplamını (TL/kg), $w_{lif,i}$ lif dozajını (kg/m³) ve $p_{lif}$ lif birim fiyatını (TL/kg) gösterir. Lif terimi yalnızca kiriş tasarımı için geçerlidir. Ana senaryonun birim fiyatları Çizelge 1'de Türk Lirası (TL) cinsinden verilir ve bir koşu serisi içinde değişmez; fiyat duyarlılığı ek materyalde verilir.

Table: Maliyet hesabında kullanılan birim fiyatlar (ÇŞİDB 2026 fiyat listesi, Ocak 2026; TL)

| Kalem | Poz | Birim | Fiyat |
|:---|:---|:---|---:|
| Yerinde beton C25/30 | 15.150.1005 | TL/m³ | 3 524,35 |
| Yerinde beton C30/37 (pompa ve döküm dahil) | 15.150.1006 | TL/m³ | 3 649,35 |
| Yerinde beton C35/45 | 15.150.1007 | TL/m³ | 3 836,85 |
| Yerinde beton C40/50 | 15.150.1008 | TL/m³ | 3 961,85 |
| Donatı malzemesi (nervürlü, Ø8-32) | 10.130.1704, 1705 | TL/kg | 24,20 |
| Donatı işçiliği Ø8-12 | 15.160.1003 | TL/ton | 46 482,43 |
| Donatı işçiliği Ø14-28 | 15.160.1004 | TL/ton | 44 681,18 |
| Donatı, malzeme artı işçilik, Ø8-12 (türetilmiş: 24,20 + 46,48) | türetilmiş | TL/kg | 70,68 |
| Donatı, malzeme artı işçilik, Ø14-28 (türetilmiş: 24,20 + 44,68) | türetilmiş | TL/kg | 68,88 |
| Ahşap düz yüzeyli kalıp | 15.180.1002 | TL/m² | 873,03 |
| Çelik lif (tutkallı, iki ucu kancalı, 0,90 × 60 mm) | 10.300.4014 | TL/kg | 90,00 |

Fiyatlar Çevre, Şehircilik ve İklim Değişikliği Bakanlığı 2026 birim fiyat listesindendir (ÇŞİDB, 2026). Donatı bedeli, malzeme fiyatı ile çapa bağlı işçilik fiyatının toplamıdır; etriye Ø8-12 sınıfında, boyuna donatı Ø14-28 sınıfında fiyatlandırılır. Lifli betonda yalnız lif bedeli eklenir; listede lifli beton için ayrı bir fark kalemi bulunmadığından beton fiyatı lifsiz betonla aynıdır. Ana senaryoda lif fiyatı 90 TL/kg'dır; diğer fiyat noktaları, lif ve işçilik fiyat noktaları dahil, ek materyalde verilmiştir.

Tasarım değişkenleri; geometrik değişkenler (kolon grupları için kesit boyutları $b$ ve $h$; kiriş grupları için gövde genişliği $b_w$ ve yükseklik $h$) ile malzeme değişkenlerinden (beton sınıfı ve kirişlerde lif tipi ile lif dozajı) oluşmaktadır. Tüm tasarım değişkenleri ayrık ve indekslidir; donatı detayları sürekli değişken olarak aranmaz ve her değişken oluşturulan kesit ve malzeme kataloğundan seçilir. Elemanlar tasarım gruplarına bağlanır ve aynı gruptaki elemanlar aynı kesit, malzeme ve (kirişlerde) lif tanımını paylaşır. Boyuna donatı oranı ve etriye aralığı tasarım değişkeni değil; tasarım kurallarından ve minimum donatı koşullarından türetilen çıktılardır (Bölüm 2.2); türetme adımları Ek Materyalde (Bölüm S7) sözde-kod olarak verilmiştir. Örneklere özgü havuz sınırları Bölüm 2.4'te verilmiştir.

Kısıt sayısı örnekten örneğe değişir. Deprem tasarımında 22 kısıt türü dokuz ailede toplanır (Çizelge 2); diğer örneklerin kısıt kümeleri Çizelge 6'da verilmiştir. Her kısıt, talep $D$ ve kapasite veya sınır değeri $C$ ile normalize edilerek (kapasite hesapları Bölüm 2.2'de) Denklem 2'deki kısıt fonksiyonuna dönüştürülür; $g_{ij} \le 0$ kısıtın sağlandığını gösterir.

$$
g_{ij} = \frac{D_{ij}}{C_{ij}} - 1
$$

Kısıtları sağlamayan tasarımlar, amaç fonksiyonu büyütülerek cezalandırılır. Ceza Denklem 3'e göre hesaplanır: her kısıt türü $j$ için (Örnek 3'te 22 tür) eleman veya grup düzeyindeki en kritik ihlal alınır ve türlerin ihlalleri toplanır. Cezalı amaç fonksiyonu Denklem 4'te verilmiştir. Hesaplanamayan bir kısıt (NaN) ihlal edilmiş sayılır. Çarpımsal biçim, maliyetin para birimi veya ölçeği değişse de en iyi tasarımın değişmemesini sağlar.

$$
T = \sum_{j} \max\!\left(0,\ \max_{i}\ g_{ij}\right)
$$

$$
F_p(\mathbf{x}) = C(\mathbf{x})\,\bigl(1 + T\bigr)^{2}
$$

Çizelge 2'deki g4, g7 ve g8 kısıt aileleri, süneklik düzeyi yüksek çerçevenin kapasite tasarımına dayanır. Kapasite tasarımı zinciri ACI 318M-14 Bölüm 18'e göre kurulmuştur: kiriş tasarım kesmesi $V_e$ olası moment dayanımlarından (Denklem 21), kolon tasarım kesmesi sınırlayan kirişlerin olası dayanımlarından, güçlü kolon koşulu 18.7.3.2'den (Denklem 11), birleşim kesmesi 18.8.4'ten (Denklem 12) ve sarılma donatısı ACI Tablo 18.7.5.4'ten gelir. TBDY-2018 yalnız yük, spektrum, boyut ve oran sınırları, göreli kat ötelemesi ve taşıyıcı sistem sınıfı (süneklik düzeyi yüksek çerçeve, A11) için esas alınır. Tüm örneklerde kesit kapasitesi ACI 318-14, lifli kirişte lif katkısı fib Model Code 2010 ile hesaplanır.

Table: Örnek 3 kısıt aileleri (22 kısıt türü; her tür için $g \le 0$ aranır)

| Aile | Kısıt | Madde | Sınır |
|:---|:---|:---|:---|
| g1 | Kolon en küçük kenarı; eksenel yük sınırı; $b/h \ge 0{,}4$; kolon boyutu ≥ 20 $d_b$ (kiriş donatısı) | TBDY 7.3.1.1, 7.3.1.2; ACI 18.7.2.1(b), 18.8.2.3 | ≥ 300 mm; $N_d \le 0{,}40 f_{ck} A_c$ |
| g2 | Kolon boyuna donatı oranı | TBDY 7.3.2.1 | $1\% \le \rho \le 4\%$ |
| g3 | Kolon P-M-M radyal talep/kapasite oranı (δns, $M_{2,min}$ dahil) | ACI 22.4, 6.6.4.5 | ≤ 1 |
| g4 | Kolon kesmesi: $V_s \le 0{,}66\sqrt{f'_c}\,b\,d$; ara bağ mesafesi $h_x$; etriye aralığı alt sınırı | ACI 22.5.1.2, 18.7.5.2(e) | ≤ 1; ≥ 50 mm |
| g5 | Kiriş boyutları: $b_w$, $h$, $h \le 3{,}5\,b_w$, $b_w \le h + b_c$ | TBDY 7.4.1.1 | ≥ 250 mm; ≥ 300 mm |
| g6 | Kiriş çekme donatısı oranı; birim şekil değiştirme | TBDY 7.4.2.4; ACI 9.3.3.1 | $\rho \le 2\%$; $\varepsilon_t \ge 0{,}004$ |
| g7 | Kiriş kesmesi: $V_s \le 0{,}66\sqrt{f'_c}\,b_w d$; sarılma bölgesi etriye aralığı alt sınırı | ACI 22.5.1.2, 18.6.4.4 | ≤ 1; ≥ 50 mm |
| g8 | Güçlü kolon-zayıf kiriş (Denklem 11); birleşim kesmesi (Denklem 12) | ACI 18.7.3.2, 18.8.4 | $\Sigma M_{nc} \ge 1{,}2\,\Sigma M_{nb}$; $V_u \le \phi V_n$ |
| g9 | Göreli kat ötelemesi (Denklem 24); stabilite indeksi (Denklem 25) | TBDY 4.9.1; ACI 6.6.4.3 | ≤ 0,008 κ; $Q \le 0{,}05$ |

Yalnızca düşey ve rüzgâr yükü altındaki (deprem yükü içermeyen) örneklerde süneklik düzeyi yüksek çerçeve hükümleri (Bölüm 18) uygulanmaz; bu hükümlere ait boyut ve oran sınırları da uygulanmaz ve ilgili kısıt kümeleri Bölüm 2.4'te detaylandırılmıştır.

## 2.2 Tasarım modeli

### 2.2.1 Lifsiz kirişler

Lifsiz kirişlerin eğilme dayanımı ACI 318M-14'ün kesit varsayımlarıyla (ACI Committee 318, 2014) hesaplanır: düzlem kesitler düzlemliğini korur, beton basınç birim şekil değiştirmesi 0,003 ile sınırlıdır, betonun çekme dayanımı ihmal edilir ve basınç bölgesi $0{,}85 f'_c$ düzgün gerilmeli eşdeğer bloktur. Dayanım azaltma katsayısı net çekme birim şekil değiştirmesine göre ACI Tablo 21.2.2'den alınır; kirişlerde $\varepsilon_t \ge 0{,}004$ koşulu aranır. Beton elastisite modülü Denklem 5 ile verilir, donatı modülü 200 GPa'dır. Kesme dayanımı beton katkısı (Denklem 6) ile etriye katkısının toplamıdır; etriye katkısı Denklem 7 ile sınırlanır. Kesme için dayanım azaltma katsayısı $\phi = 0{,}75$ alınır. $\lambda$ katsayısı normal ağırlıklı beton için 1,0'dır.

$$
E_c = 4700\sqrt{f'_c}\ \ \text{(MPa)}
$$

$$
V_c = 0{,}17\lambda\sqrt{f'_c}\,b_w d
$$

$$
V_s \le 0{,}66\sqrt{f'_c}\,b_w d
$$

Programda kesme ifadelerindeki $\sqrt{f'_c}$ terimi 8,3 MPa ile sınırlandırılmıştır (ACI 318M-14, 22.5.3.1); sınır, kullanılan beton sınıflarının üst değeri olan $f'_c \le 40$ MPa için etkisizdir.

Etriye aralığı sınırları yükleme rejimine bağlıdır. Deprem hükümlerinin uygulandığı durumlarda (Bölüm 2.4) sarılma bölgesi aralığı Denklem 8 ile, orta bölge aralığı Denklem 9 ile sınırlanır; etriye Ø10 iki kollu, boyuna çubuk çapı sınır hesabında 20 mm alınmıştır. Gravite rejiminde yalnız $d/2$ ve $d/4$ sınırları kullanılır.

$$
s_{sar} \le \min\left(d/4,\ 6 d_b,\ 150\ \text{mm}\right)
$$

$$
s_{orta} \le \min\left(d/2,\ 300\ \text{mm}\right)
$$

### 2.2.2 Kolonlar

Kolonlar için P-M etkileşim eğrisi ACI 22.4 ve 22.2 varsayımlarıyla kurulur; en büyük eksenel dayanım ACI Tablo 22.4.2.1'e göre sınırlanır. Kolon kapasite oranı, yük noktasının orijinden eğriye ölçeklenmesiyle bulunan radyal talep/kapasite oranıdır (ETABS'in kolon tasarımındaki tanımla aynıdır). İkinci mertebe etkileri ACI 6.6.4.5 ve 6.6.4.6'ya göre moment büyütme katsayılarıyla, en küçük moment ise (Denklem 10; $P_u$ N, $h$ mm cinsinden) her eksende ayrı hesaba katılır. Deprem yükünden kaynaklanan ötelenme etkisinin dikkate alındığı durumlarda bu etki stabilite indeksi $Q$ ile sınıflanır. Kolonlarda sarılma bölgesi etriyesi, deprem hükümlerinin uygulandığı durumlarda ACI Tablo 18.7.5.4 ile belirlenir.

$$
M_{2,min} = P_u(15 + 0{,}03h)
$$

Kolon kesme tasarımı bir kapasite tasarımıdır: kolon uç momenti, kolonun $M_{pr}$ değeri ile birleşime gelen kirişlerin $\Sigma M_{pr}$ değerinin yarısından küçük olanıdır; çatıda $\Sigma M_{pr}$'nin tamamı, zemin alt ucunda kolonun $M_{pr}$ değeri kullanılır. Güçlü kolon koşulu Denklem 11 ile, birleşim kesmesi Denklem 12 ile denetlenir; birleşim kesmesi katsayısı $\gamma$ kuşatma durumuna göre 1,7; 1,2 veya 1,0'dır ve $\phi = 0{,}85$ alınır. Güçlü kolon denetiminde $P_u$ deprem birleşimlerindeki en küçük eksenel yüktür ve muafiyet uygulanmaz; lifli kirişin lif katkısı $\gamma_F = 1$ ile dahil edilir.

$$
\sum M_{nc} \ge 1{,}2 \sum M_{nb}
$$

$$
V_u = 1{,}25 f_y\left(A_{s1} + A_{s2}\right) - V_{kol}, \qquad \phi V_n = \phi\,\gamma \sqrt{f'_c}\,A_j
$$

### 2.2.3 Çelik lifli kirişler

Çelik lifli kirişin eğilme kapasitesi, ACI kesit varsayımlarına fib Model Code 2010 çekme bünye yasasının eklenmesiyle hesaplanır. Çekme bölgesindeki çatlak genişliği tarafsız eksenden uzaklıkla doğrusal artar (Denklem 15) ve lif gerilmesi çatlak genişliğinin işlevidir. Denge denklemi tarafsız eksen derinliği $c$ için ikiye bölme yöntemiyle çözülür (Denklem 13); eğilme dayanımı basınç bileşkesine göre moment alınarak hesaplanır (Denklem 14).

$$
0{,}85 f'_c\, b\, a = A_s f_s + b \int_{0}^{h-c} \sigma_f\bigl(w(y)\bigr)\,dy, \qquad a = \min(\beta_1 c,\ h)
$$

$$
M_n = A_s f_s\left(d - \frac{a}{2}\right) + b \int_{0}^{h-c} \sigma_f\bigl(w(y)\bigr)\left(c - \frac{a}{2} + y\right) dy
$$

$$
w(y) = l_{cs}\,\varepsilon_{cu}\,\frac{y}{c}
$$

Lifin çekme gerilmesi için fib Model Code 2010'un (fib, 2012a) doğrusal gerilme-çatlak genişliği modeli kullanılır. Karakteristik artık eğilme çekme dayanımları $f_{R1k}$ ve $f_{R3k}$, EN 14651'e göre üç noktalı eğilme deneyinden elde edilen çatlak ağzı açılma değerlerine (CMOD) bağlıdır. Referans gerilmeler Denklem 16 ve 17 ile, sınır çatlak genişliği Denklem 18 ile, tasarım gerilmesi Denklem 19 ile verilir. Burada $\mathrm{CMOD}_3 = 2{,}5$ mm, $\varepsilon_{Fu} = 0{,}02$ (değişken birim şekil değiştirme dağılımı), $\gamma_F = 1{,}5$ ve çatlak genişliğinin üst sınırı 2,5 mm'dir; $w > w_u$ bölgesi katkı vermez.

$$
f_{Fts,k} = 0{,}45\, f_{R1k}
$$

$$
f_{Ftu,k} = \max\!\left[0,\ f_{Fts,k} - \frac{w_u}{\mathrm{CMOD}_3}\left(f_{Fts,k} - 0{,}5 f_{R3k} + 0{,}2 f_{R1k}\right)\right]
$$

$$
w_u = \min\!\left(l_{cs}\,\varepsilon_{Fu},\ 2{,}5\ \text{mm}\right)
$$

$$
\sigma_f(w) = \frac{1}{\gamma_F}\left[f_{Fts,k} - \bigl(f_{Fts,k} - f_{Ftu,k}\bigr)\frac{w}{w_u}\right] \quad (w \le w_u), \qquad \sigma_f(w) = 0 \quad (w > w_u)
$$

Karakteristik uzunluk $l_{cs}$, tarafsız eksen ile çekme lifi arasındaki uzaklık $h - c$ olarak alınır ve yineleme sırasında önceki adımın değeriyle güncellenir; alt sınır, bu çalışmada benimsenen sayısal bir sınır olarak $0{,}2h$ alınmıştır (Denklem 20). Donatısız kesit için Model Code $l_{cs} = \min(s_{rm}, y)$ tanımını verir; bu çalışmada ortalama çatlak aralığı $s_{rm}$ ihmal edilir. Rijit-plastik bünye yasası ($f_{Ftu} = f_{R3}/3$, $w_u = \mathrm{CMOD}_3$) yalnız duyarlılık hesabında kullanılır. Girdi olarak verilen $f_{R1}$ ve $f_{R3}$ değerleri lif üreticisinin sağladığı karakteristik değerlerdir; lif deney verileri ticari nedenlerle yeniden üretilmemiştir (bkz. Veri erişilebilirliği) ve sonuçlar $f_R \times 0{,}8$ ve $\times 0{,}6$ duyarlılığıyla (eğilme ve kesmeye birlikte uygulanarak) raporlanır.

$$
l_{cs} = \max\left(h - c,\ 0{,}2h\right)
$$

Deprem hükümlerinin uygulandığı durumlarda kirişin olası moment dayanımı $M_{pr}$, $1{,}25 f_y$ ve $\phi = 1$ ile hesaplanır; lif katkısı için $\gamma_F = 1$ ve $l_{cs} = 0{,}7h$ alınır. Kirişin tasarım kesmesi, olası momentlerden ve deprem birleşiminin düşey yük kesmesinden oluşur (Denklem 21). Uç bölgede (2$h$ boyunca) deprem kaynaklı kesme $V_e$'nin yarısına eşit veya büyükse $V_c = 0$ alınır (ACI 18.6.5.2); bu karar grubun en büyük $V_e$ değerine sahip kirişi için verilip gruba uygulanır. Sarılma bölgesinin tamamında lif katkısı sıfır alınmıştır.

$$
V_e = V_{dy} + \frac{M_{pr}^{\ddot{u}st} + M_{pr}^{alt}}{\ell_n}
$$

Lifli kirişin kesme dayanımı için fib Model Code 2010 (First Complete Draft, Bulletin 56; fib, 2010) denklem 7.7-4 kullanılır (Denklem 22). Burada $k = 1 + \sqrt{200/d} \le 2$, $\rho_l = A_{sl}/(b_w d)$, $f_{Ftuk}$ ise $w_u = 1{,}5$ mm ile hesaplanan çekme referans dayanımıdır; denklem 7.7-5'teki alt sınır uygulanır. Bu denklem beton ve lif katkısını tek terimde verir. Yalnızca düşey ve rüzgâr yükü altındaki örneklerde lifin etkisi ACI beton katkısına artım olarak eklenir; böylece lifsiz betonda ACI ile Model Code'un farklı sonuç vermesi lifin katkısı gibi görünmez (Denklem 23). Bu örneklerde güvenlik biçimi $\gamma_c = 1{,}0$ ile $\phi = 0{,}75$'tir. Deprem örneğinde orta bölgede $\gamma_c = 1{,}5$ ile $\phi = 0{,}75$ birlikte kullanılır. Tüm örneklerde minimum kesme donatısı $A_{v,min}$ lifli kirişte de aranır, çünkü kullanılan dozlar (20-40 kg/m³) ACI 26.4.2.2(d)'nin 60 kg/m³ alt sınırının altındadır.

$$
V_{Rd,F} = \left\{\frac{0{,}18}{\gamma_c}\,k\left[100\,\rho_l\left(1 + 7{,}5\frac{f_{Ftuk}}{f_{ctk}}\right) f_{ck}\right]^{1/3} + 0{,}15\,\sigma_{cp}\right\} b_w\, d
$$

$$
V_{c,f} = V_{c} + \Delta V_F, \qquad \Delta V_F = V_{Rd,F}\bigl(f_{Ftuk};\ \gamma_c = 1{,}0\bigr) - V_{Rd,F}\bigl(0;\ \gamma_c = 1{,}0\bigr)
$$

### 2.2.4 Çerçeve düzeyi kontroller ve kod esası

Göreli kat ötelemesi TBDY-2018 Denklem 4.32, 4.33 ve 4.34a'e göre kontrol edilir: azaltılmış yüklerle hesaplanan kat ötelemesi $R/I$ ile büyütülür ve DD-3 ile DD-2 spektral ivmelerinin oranı $\lambda$ ile çarpılır (Denklem 24). Dolgu duvarı bitişik çerçevede sınır $0{,}008\kappa$, $\kappa = 1$'dir. Stabilite indeksi $Q$ ACI 6.6.4.4.1'e göre hesaplanır (Denklem 25). Örnek 3'te 0,05'i aşmamalıdır; Örnek 1 ve 2'de $Q \le 0{,}05$ katı ötelenmesiz olarak sınıflar, $Q \le 1/3$ ise kısıttır (Çizelge 6).

$$
\frac{\lambda\,(R/I)\,\Delta_{i,max}}{h_i} \le 0{,}008\,\kappa
$$

$$
Q = \frac{\sum P_u\,\Delta_o}{V_{us}\,\ell_c} \le 0{,}05
$$

Kesit kapasitesi ACI 318-14'e dayanır; TBDY-2018 7.2.4 ise kesit hesabında TS 500 kabullerini öngörür. ETABS de ACI 318-14 koduyla çalıştırılır. Donatı sınıfı B420C ($f_y = 420$ MPa) alınır ve TBDY 7.2.5.1 uyarınca C25'ten düşük beton sınıfı kullanılmaz. Kod esasının sınırlamaları Bölüm 5'te belirtilir.

## 2.3 Optimizasyon mekanizması

### 2.3.1 Analiz ve yazılım platformu

Çalışmada çerçeve analizleri, yazarlarca yazılmış ve optimizasyon döngüsü içerisinde çalışan üç boyutlu çubuk elemanlı bir sonlu elemanlar çözücüsü ile gerçekleştirilmiştir; optimizasyon döngüsü ETABS'i çağırmaz. ETABS iki amaçla kullanılır. İncelenen örneklerin modelleri ETABS'te oluşturulmuş, OAPI (Open Application Programming Interface) arayüzü üzerinden çalıştırılarak sonlu elemanlar çözücüsünün okuyabileceği hale getirilmiştir ve optimizasyondan sonra seçilen tasarımlar ETABS'te yeniden analiz edilmiştir (yeniden analiz prosedürü ek materyalde verilmiştir). Bu bakımdan çalışma, ETABS'i döngünün içinde çalıştıran Maguiña Molina ve Olarte Navarro (2026) çalışmasından farklıdır. Program VB.NET (.NET Framework 4.7.2) ile yazılmıştır. Bir fonksiyon değerlendirmesi (FE), bir tasarım vektörünün tam analizini, tüm üyelerin tasarımını, maliyetin ve kısıtların hesabını içerir. Her algoritma aynı FE sayacını, aynı sınırları ve aynı ceza fonksiyonunu (Denklem 4) kullanır; akış Şekil 1'de gösterilmiştir.

![Optimizasyon ve yeniden analiz akışı. Kesikli çerçevenin içinde her fonksiyon değerlendirmesi (FD) bir tasarım vektörünü çözer, çerçeveyi yazarların üç boyutlu çubuk-elemanlı sonlu eleman (SE) çözücüsüyle analiz eder, tüm elemanları tasarlar, maliyeti ve kısıt cezasını $F_p$ (Denk. 4) hesaplar ve arama algoritmasına döndürür; ETABS döngü içinde çağrılmaz. Örneklerin ETABS modelleri Open Application Programming Interface (OAPI) ile bir kez kurulur ve SE çözücüsü tarafından okunur. Ön tasarım başlangıcı yalnız Örnek 3'te kullanılır. Optimizasyondan sonra seçilen tasarımlar ETABS-OAPI ile yeniden analiz edilir ve tasarım kapasite oranları ETABS'ten okunur. Şema program aracılığıyla (Python/matplotlib) çizilmiştir; betik yapay zekâ desteğiyle (Claude Code, Anthropic) yazılmıştır.](figures/Fig01_workflow_TR.png)

### 2.3.2 Optimizasyon algoritmaları

Üç meta-sezgisel algoritma kullanılır: yapay arı kolonisi (YAKO), biyocoğrafya tabanlı optimizasyon (BTO) ve ağaç-tohum algoritması (ATO). Algoritmalar (Karaboga, 2005; Karaboga & Başturk, 2007; Simon, 2008; Kiran, 2015) tam sayı tasarım vektörleri üzerinde yeniden yazılmıştır; parametreleri Çizelge 3'te verilmiştir. Üç algoritma farklı karakterde bağımsız aramalardır; sonuçlarının aralığı raporlanır ve her aramanın bütçesi 10 000 FE üst sınırı olarak belirlenmiştir. Algoritmaların akışı Şekil 2'de gösterilmiştir.

Table: Meta-sezgisel algoritmaların parametreleri ve ortak koşullar

| Parametre | YAKO | BTO | ATO |
|:---|:---|:---|:---|
| Popülasyon / besin kaynağı sayısı | 100 | 100 | 20 |
| Algoritma parametresi | gözetim sınırı (limit) = 50 | mutasyon olasılığı = 0,1 | arama eğilimi = 0,5 |
| Hamle | her hamlede tek rastgele boyut | tüm boyutlar (ana seri; Bölüm 2.3.2) | tüm boyutlar (ana seri; Bölüm 2.3.2) |
| Seçim | açgözlü | açgözlü | tohum başına açgözlü |
| Üst FE sınırı (ön tasarım FE'si dahil) | 10 000 | 10 000 | 10 000 |
| Bağımsız koşu sayısı; tohumlar | 30; 1001-1030 | 30; 1001-1030 | 30; 1001-1030 |

YAKO'da işçi, gözcü ve kâşif aşamaları sırayla uygulanır; her aday, komşu kaynakla fark üzerinden tek bir boyutta üretilir ve tam sayı ağda tutulur. BTO'da yaşam alanları maliyete göre sıralanır; sıra $i$'deki yaşam alanının emigrasyon oranı $\mu_i$ ve immigrasyon oranı $\lambda_i$ Denklem 26 ve 27 ile verilir; burada $N$ popülasyon büyüklüğüdür. Kaynak yaşam alanı $\mu$ üzerinden rulet seçimiyle belirlenir, ardından düzgün sıfırlama mutasyonu uygulanır.

$$
\mu_i = \frac{N - i}{N}
$$

$$
\lambda_i = 1 - \mu_i
$$

ATO'da her ağaç 2 ile 5 arasında tohum üretir; tohumun her boyutu, arama eğilimi olasılığıyla en iyi ağaca doğru, aksi halde rastgele bir ağaca doğru hareket eder ve tohumun en iyisi ağacı geçerse yerini alır. YAKO'da (ve BTO ile ATO'nun tek boyutlu varyantında) değeri değiştirmeyen bir hamle, komşu tam sayıya kaydırılır.

![Üç arama algoritmasının uygulandığı hâliyle akışı: yapay arı kolonisi (YAKO), biyocoğrafya tabanlı optimizasyon (BTO) ve ağaç-tohum algoritması (ATO). Parametreler Çizelge 3'tedir (YAKO: 100 besin kaynağı, deneme sınırı 50, hamle başına bir rastgele boyut; BTO: 100 habitat, mutasyon olasılığı 0,1, tüm boyutlar; ATO: 20 ağaç, arama eğilimi 0,5, ağaç başına 2-5 tohum, tüm boyutlar). Tüm yöntemler FD sayacını (üst sınır 10 000 FD), sınırları ve cezalı maliyeti paylaşır. Şema program aracılığıyla (Python/matplotlib) çizilmiştir; betik yapay zekâ desteğiyle (Claude Code, Anthropic) yazılmıştır.](figures/Fig02_algorithms_TR.png)

Ana koşularda özgün güncelleme yapısı izlenmiştir: YAKO'da tek boyutlu, BTO ve ATO'da tüm boyutlarda güncelleme. BTO ve ATO'nun tek boyutlu varyantları, ana seriden önce koşturulmuş ve ilk aşama sonuçları görüldükten sonra seçilmiştir; ek materyalde verilmiştir. Bu kararların sırası Çizelge 18'de verilmiştir (Bölüm 4.3).

### 2.3.3 Ön tasarım

Büyük ölçekli, deprem yüklü modelde (Örnek 3) aramayı iki aşamalı deterministik bir ön tasarım yönlendirir (yönlendirmeli ölçekleme, ardından kullanımı düşük grupları küçülten tam gerilmeli tasarım). Ön tasarım, başlangıç tasarımı $\mathbf{x}_0$ ile bir kol için bunun çevresinde -2/+3 indeks adımlık bir arama kutusu üretir. Ön tasarımın fonksiyon değerlendirmeleri toplam bütçeye dahildir. Lifli senaryoda ön tasarım, lif tipi ve doz ızgarası üzerinde lifli kapasite modeliyle yinelenir. Prosedür, kutu tanımı ve lifli senaryo varyantı ek materyalde anlatılmıştır; kutunun kapsama testi Bölüm 3.4.1'de verilir. Örnek 1 ve 2 ön tasarımsız koşturulur.

### 2.3.4 Koşu kolları ve koşu koşulları

Örnek 3'te başlangıç ve havuz tanımı bakımından dört kol tanımlanmıştır (Çizelge 4): eski düzen kolu R (değişken türetmesi ve ön tasarımın bulunmadığı eski düzen), türetilmiş kol A (kolon donatı oranı ve kolon beton sınıfı tasarım kurallarından türetilir; 24 değişken, lifli senaryoda 32), ÖT-başlangıç kolu C (A koluna ön tasarım başlangıç noktası eklenir) ve ÖT-kutu kolu (C koluna ön tasarım kutusu eklenir). Diğer örnekler yalnız türetilmiş kolla koşturulur (Bölüm 2.4). Örnek 3'ün ana serisi A ve C kollarından oluşur; ÖT-kutu kolu, kutusu kapsama testini geçmediği için kontrol kolu, eski düzen kolu ise Ek Materyal'de ablasyon kolu olarak raporlanır.

Table: Örnek 3 koşu kolları

| Kol | Değişken sayısı (lifsiz / lifli) | Başlangıç | Arama kutusu |
|:---|:---|:---|:---|
| Eski düzen (R) | 36 / 44 | rastgele | tam havuz |
| Türetilmiş (A) | 24 / 32 | rastgele | tam havuz |
| ÖT-başlangıç (C) | 24 / 32 | ön tasarım $\mathbf{x}_0$ | tam havuz |
| ÖT-kutu | 24 / 32 | ön tasarım $\mathbf{x}_0$ | ön tasarım kutusu (−2/+3 adım) |

Her algoritma ve senaryo için en az 30 bağımsız koşu yapılır; koşuların tohumları 1001-1030'dur ve algoritmalar ile senaryolar arasında aynıdır. Her koşunun üst bütçesi 10 000 FE'dir. YAKO ve ATO için 20 000 ve 30 000 FE'de yapılan 10 koşuluk kontrol noktaları 30 koşulu 10 000 FE serisinden ayrı raporlanır. Birincil ölçüt, koşu sonunda bulunan en iyi uygun maliyettir (TL). Uygun çözüm bulamayan koşu sağdan sansürlü sayılır ve sıralamalarda $+\infty$ ile yer alır. En iyi, ortalama, en kötü ve standart sapma yalnız uygun koşular üzerinden, koşu sayısı belirtilerek verilir.

## 2.4 Örnekler

Çalışmada üç örnek incelenmiş olup özellikleri Çizelge 5'te özetlenmiştir. Örnekler artan boyuta göre numaralanmıştır; proje kodlarıyla eşleşme Ek Çizelge S0'da verilmiştir. Örnek 1 ve 2'nin geometri ve yük tanımları yayımlanmış çalışmalardan uyarlanmıştır (Duysak vd., 2023; Negrin ve Chagoyén, 2022); analiz ve tasarımlar ise bu çalışmada geliştirilen model ve Bölüm 2.2'de belirtilen kriterler çerçevesinde gerçekleştirilmiştir. Bu iki örnek geometri ve yük büyüklüklerini ödünç alır ve kaynak çalışmalarla sayısal karşılaştırma için kıyas problemi değildir. Örnek 3, bu çalışmada tanımlanan üç boyutlu bir konut çerçevesidir. Örneklerin tümünde lif yalnız kirişlerde bulunur ve lif geometrisi 65/60 tutkallı kancalı çeliktir; lif verileri Bölüm 2.2.3'te ve aşağıda belirtilir. [SONUÇ BEKLİYOR: Örnek 2'nin optimizasyonu henüz koşulmamış bir kampanyaya bağlıdır (Bölüm 3.3).]

Table: Örneklerin özeti

| Örnek | Sistem | Eleman / grup | Yük | Beton | Kaynak |
|:---|:---|:---|:---|:---|:---|
| Örnek 1 | 2B, 3 kat × 3,3 m; açıklıklar 5-6-5 m | 21 (12 kolon + 9 kiriş); 9 grup | yalnız düşey | C30 | Duysak vd. (2023) geometri ve yükü |
| Örnek 2 | 3B, 2 kat × 3,5 m; x yönü 2 × 6 m, y yönü 2 × 5 m | 42 (18 kolon + 24 kiriş); 5 grup | düşey + rüzgâr | kiriş C30 veya C40; kolon C25-C40 | Negrin ve Chagoyén (2022) geometri, yük, kesit aralığı |
| Örnek 3 | 3B, 4 kat × 3,0 m; x yönü 3 × 5,0 m, y yönü 2 × 5,0 m; perdesiz | 116 (48 kolon + 68 kiriş); 10 grup | düşey + deprem (TBDY-2018, Muratpaşa, ZC, DD-2) | C30 veya C40 | bu çalışmada tanımlandı; yükler TS 498:2021 |

### 2.4.1 Örnek 1: iki boyutlu, üç katlı, üç açıklıklı çerçeve

Örnek 1, Duysak vd. (2023) çalışmasındaki düzlem çerçevenin geometrisini ve yük büyüklüklerini kullanır: kenar açıklıklar 5 m, orta açıklık 6 m, kat yüksekliği 3,3 m, tüm kirişlerde 30 kN/m ölü ve 20 kN/m hareketli yük, tabanlar ankastre. Sistem 12 kolon ve 9 kirişten, yani 21 elemandan oluşur (Şekil 3). Yük birleşimleri, öz ağırlığın sayılma biçimi ve donatı ayrıntısı bu çalışmada tanımlanmıştır (aşağıda ve Bölüm 2.2'de).

![Örnek 1: 21 elemanlı, iki boyutlu, üç katlı, üç açıklıklı çerçeve (açıklıklar 5,0-6,0-5,0 m, kat yüksekliği 3,3 m, ankastre mesnetler). Dokuz tasarım grubu: 1-3. katların kenar kolonları (C1-C3), orta kolonları (C4-C6) ve kirişleri (B1-B3). Grup etiketleri yalnız bu şekilde kullanılır; modeldeki eleman numaraları değildir. Şema program aracılığıyla (Python/matplotlib) çizilmiştir; betik yapay zekâ desteğiyle (Claude Code, Anthropic) yazılmıştır.](figures/Fig03_example1_TR.png)

Kolon ve kiriş öz ağırlığı 25 kN/m³ birim hacim ağırlığıyla ayrıca eklenir; 30 kN/m değerinin döşeme, kaplama ve duvarı içerdiği, kiriş öz ağırlığını içermediği varsayılır. Tasarım birleşimleri $1{,}4D$ ve $1{,}2D + 1{,}6L$'dir. Hareketli yük ACI 6.4.2'ye göre desenlenir (24 desen ve iki ana birleşim). Analiz doğrusal elastik ve brüt kesitlidir. Tasarım değişkenleri dokuz gruba aittir: altı kolon grubu (kenar ve orta × üç kat) ile üç kiriş grubu (kat başına bir). Kolon ve kiriş için $b = 250$-450 mm (50 mm adımla, 5 değer), $h = 300$-600 mm (50 mm adımla, 7 değer), beton sınıfı C30'dur. Lifsiz senaryoda değişken sayısı 18, lifli senaryoda 24'tür.

Kısıt kümesi Çizelge 6'da verilmiştir; sehim kısıtı ACI Tablo 24.2.2'nin $\ell/480$ sınırıdır ve ACI 6.4.2 desenli hareketli yük ile kiriş grubu başına en küçük $I_e/I_g$ zarfı altında hesaplanır. Sonraki sehim $\delta_{sonra} = \xi\,\delta_D + \delta_L$ ($\xi = 2{,}0$, $\delta_L = \delta_{D+L} - \delta_D$) ile bulunur; lifin sertliğe katkısı ihmal edilir. Kampanyalar 1-4 birlikte raporlanır (Çizelge 18).

Lifli senaryoda lif tipi (tip 1, tip 2) ve dozajı (0, 20, 25, 30, 35, 40 kg/m³) kiriş grubu başına seçilir. C30 için üretici verisi bulunan dozlar tip 1'de 20-40, tip 2'de 25-35 kg/m³'tür; bu aralıkların dışına ekstrapolasyon yapılmaz. Ana senaryo dışındaki lif fiyatı senaryoları (ana senaryoda 90 TL/kg), sıfır fiyat senaryosu dahil, ek materyalde verilmiştir. Lif etkisi ayrıca kesit sabitken, lifsiz en iyi çözümlerde kiriş gruplarına sırayla lif uygulanıp kalem bazında beton, boyuna donatı, etriye, kalıp ve lif maliyetinin değişimi hesaplanarak raporlanır.

### 2.4.2 Örnek 2: üç boyutlu, iki katlı, 42 elemanlı çerçeve

Örnek 2, Negrin ve Chagoyén (2022) çalışmasının üç boyutlu çerçevesinin geometrisini, yük büyüklüklerini, kesit aralığını ve grup yapısını kullanır. Kat yüksekliği 3,5 m (toplam 7 m), x yönünde 2 açıklık × 6 m, y yönünde 2 açıklık × 5 m'dir; 9 kolon/kat ve 24 kirişle 42 eleman bulunur (Şekil 4). Mesnetler temel seviyesinde ankastre varsayılır. Yük yolu, rüzgâr uygulaması ve servis kombinasyonları bu çalışmada tanımlanmıştır. Bu örneğin optimizasyonu henüz koşulmamış bir kampanyaya bağlıdır (Bölüm 3.3).

![Örnek 2: 42 elemanlı (18 kolon, 24 kiriş), üç boyutlu, iki katlı çerçeve (x yönünde 6,0 m'lik iki, y yönünde 5,0 m'lik iki açıklık; kat yüksekliği 3,5 m; ankastre mesnetler). (a) Eğik görünüş; (b) plan, iki katta aynıdır. Kiriş grupları: B1 (x yönü, 6 m, 12 eleman) ve B2 (y yönü, 5 m, 12 eleman). Kolon grupları: C1 iç (2 eleman), C2 kenar (8) ve C3 köşe (8); iki katta aynı grup. Şema program aracılığıyla (Python/matplotlib) çizilmiştir; betik yapay zekâ desteğiyle (Claude Code, Anthropic) yazılmıştır.](figures/Fig04_example2_TR.png)

Yükler Negrin ve Chagoyén (2022, Tablo 1)'den alınır: ölü yük kat ve çatıda 4,80 ve 5,43 kN/m²; hareketli yük 4,00 ve 0,80 kN/m²; rüzgâr basıncı 0-5 m için 0,92 kN/m² ve 7 m için 1,01 kN/m². Yerçekimi yükü, iki yönlü paylaşımla alanı koruyacak biçimde kirişlere trapez (6 m kiriş) ve üçgen (5 m kiriş) yük olarak aktarılır; döşeme nesnesi tanımlanmaz. Rüzgâr, kat yüksekliği payına göre kat kuvvetine çevrilir ve +x ile +y yönünde uygulanır (x yönü 49,88 kN, y yönü 59,85 kN toplam); rijit diyafram ve altı serbestlik derecesi etkindir. Tasarım birleşimleri Negrin ve Chagoyén'in $1{,}2D + 1{,}6L$; $1{,}2D + 0{,}8W$; $1{,}2D + 1{,}4W + 0{,}5L$ ve $0{,}9D + 1{,}4W$ birleşimleridir. Rüzgâr katsayıları ACI 318-14 Tablo 5.3.1'dekilerden farklıdır.

Tasarım problemi 12 ayrık değişkenden oluşur: 6 m kirişler (grup 1) ve 5 m kirişler (grup 2) için $h$ ve $b$; üç kolon tipi (iç, kenar, köşe) için x ve y boyutları; kiriş ve kolon beton sınıfı. Kiriş yüksekliği 6 m grupta 300-600 mm, 5 m grupta 250-500 mm, genişlik 200-400 mm, kolon boyutları 250-500 mm'dir (hepsi 50 mm adımlı); kiriş beton sınıfı ana seride {30, 40} MPa, kolon beton sınıfı {25, 30, 35, 40} MPa'dır. Lifsiz havuz bu durumda $35 \cdot 30 \cdot 6^6 \cdot 2 \cdot 4 = 391\,910\,400$ tasarımdır; lifli senaryo lif tipi ve dozu kodlamalarıyla bu uzayı genişletir. Boyuna donatı ve etriye tasarımdan türetilir; ön tasarım ve arama kutusu bu örnekte yoktur.

Kısıtlar Çizelge 6'da verilmiştir. Rijitlik rejimi iki parçalıdır: rüzgârsız birleşimler brüt kesitli, rüzgârlı birleşimler ve kat stabilitesi hesabı çatlamış kesitli modelde (kolon 0,70, kiriş 0,35 $I_g$) çözülür ve farklı rijitlik modellerinin sonuçları aynı birleşimde toplanmaz. Kiriş donatısı sığması ACI 25.2.1-25.2.3'e göre en çok iki sıra için denetlenir ve iki sıra gerektiğinde etkin derinlik sıra ağırlık merkezinden hesaplanır. Üst kat yanal ötelenmesi, servis rüzgârında benimsenen $\Delta/H \le 1/500$ eşiğiyle raporlanan bir ölçüttür; eşiğin uygun bir tasarımda aşılması durumunda kısıta dönüşür ve bu kural kampanyadan önce belirlenmiştir.

Table: Örnek 1 ve örnek 2 kısıtları

| Kısıt | Madde | Örnek 1 | Örnek 2 |
|:---|:---|:---|:---|
| Kolon P-M D/C ≤ 1 (δns; ötelenmeli katta δs) | ACI 22.4, 6.6.4.5, 6.6.4.6 | tek eksen (düzlem içi) | iki eksenli (radyal) |
| Kolon boyuna donatı oranı | ACI 10.6.1.1 | %1-4 | %1-4 |
| Kiriş: $A_s \ge A_{s,min}$; $\varepsilon_t \ge 0{,}004$ | ACI 9.6.1.2, 9.3.3.1 | var | var |
| Kiriş kesmesi: $V_u \le \phi(V_{c,f} + V_s)$; $V_s \le 0{,}66\sqrt{f'_c}\,b_w d$; $A_{v,min}$ | ACI 22.5, 9.6.3.3 | var | var |
| Kiriş eğilmesi D/C ≤ 1 (desenli zarf, eksenel çekme dahil) | ACI 9.5.1, 22.2, 6.4 | var | var |
| Sehim $\ell/480$ (desenli L; zarf $I_e$) | ACI Tablo 24.2.2 | var | var |
| İkinci mertebe moment sınırı $M_2 \le 1{,}4\,M_1$ | ACI 6.2.6 | var | her eksende |
| Kat stabilitesi $Q \le 1/3$ | ACI 6.6.4.6.2 | var | x ve y ayrı |
| Donatı sığması (en çok iki sıra; net aralık) | ACI 25.2.1-25.2.3 | yok | var |
| Üst kat ötelenmesi $\Delta/H \le 1/500$ | benimsenen eşik | yok (yatay yük yok) | yalnız rapor (kısıt değil; koşullu kural Bölüm 2.4.2'de) |

### 2.4.3 Örnek 3: üç boyutlu, dört katlı konut çerçevesi

Örnek 3, perdesiz, düzenli ve simetrik bir betonarme konut çerçevesidir: x yönünde 3 açıklık × 5,0 m, y yönünde 2 açıklık × 5,0 m, 4 kat × 3,0 m (toplam yükseklik 12 m). Çerçeve 116 elemandan (48 kolon, 68 kiriş) oluşur; kat başına 17 kiriş vardır (Şekil 5). Elemanlar on tasarım grubuna ayrılır: altı kolon grubu (köşe, kenar ve iç kolon × 1-2 ve 3-4. katlar) ve dört kiriş grubu (x ve y yönü × 1-2 ve 3-4. katlar). Lif yalnız kirişlerde bulunur ve kiriş grubu başına tip ve doz seçilir.

![Örnek 3: perdesiz, üç boyutlu, dört katlı konut çerçevesi, 116 eleman (48 kolon, 68 kiriş; x yönünde 5,0 m'lik üç, y yönünde 5,0 m'lik iki açıklık; kat yüksekliği 3,0 m; ankastre mesnetler). (a) Her gruptan bir elemanın etiketlendiği eğik görünüş; (b) plan. On tasarım grubu: 1-2. ve 3-4. katlar için köşe (C1, C2), kenar (C3, C4) ve iç (C5, C6) kolonlar ile x yönü (B1, B2) ve y yönü (B3, B4) kirişleri. Koyu tonlar: 1-2. katlar; açık tonlar: 3-4. katlar. Lif yalnız kirişlerdedir. Şema program aracılığıyla (Python/matplotlib) çizilmiştir; betik yapay zekâ desteğiyle (Claude Code, Anthropic) yazılmıştır.](figures/Fig05_example3_TR.png)

Malzemeler: beton C30 veya C40, donatı ve etriye B420C ($f_y = 420$ MPa, $E_s = 200$ GPa), $E_c = 4700\sqrt{f'_c}$. Kolon kesiti $b$ ve $h$ 300-700 mm (50 mm adımla), kiriş genişliği 250-500 mm ve yüksekliği 300-800 mm'dir (50 mm adımla). Kolon boyuna donatı oranı %1-4 aralığında 0,25 adımlı ızgaradan ve kolon beton sınıfı, kesitin C30'da en çok %4 donatıyla yetersiz kalması durumunda C40 olacak biçimde, tasarım kurallarından türetilir. Lifli kirişlerde lif tipi, tip 1 ($f_u = 1600$ N/mm²) veya tip 2 ($f_u = 2300$ N/mm²) ve doz 0, 20, 25, 30, 35, 40 kg/m³'tür; üretici verisi bulunmayan (tip, beton sınıfı, doz) birleşimlerine ekstrapolasyon yapılmaz, doz en yakın tablolanmış değere onarılır. Lifsiz havuzun kodlanan büyüklüğü yaklaşık $9^{12}\cdot 132^{4} \approx 8{,}6\times 10^{19}$'dur.

Deprem etkisi TBDY-2018'e (AFAD, 2018) göre tanımlanır: Antalya Muratpaşa (36,899° K, 30,675° D), zemin sınıfı ZC, DD-2 deprem yer hareketi düzeyi için $S_{DS} = 0{,}718$ ve $S_{D1} = 0{,}226$; köşe periyotları $T_A = 0{,}063$ s, $T_B = 0{,}315$ s ve $T_L = 6$ s'dir. Taşıyıcı sistem süneklik düzeyi yüksek çerçevedir (A11; $R = 8$, $D = 3$); bina önem katsayısı 1, bina kullanım sınıfı 3 (konut), deprem tasarım sınıfı 2 ve bina yükseklik sınıfı 6'dır. Kütle $w_G + 0{,}30\,w_Q$ ile hesaplanır ve çatıda kar yükünün %30'unu içerir. Etkin kesit rijitlikleri kiriş için 0,35, kolon için 0,70'tir. Tasarım birleşimleri TBDY Denklem 4.11 ve 4.12 ile $1{,}4G + 1{,}6Q$'dur; %5 ek dış merkezlik uygulanır. Duyarlılık için DD-1 değerleri ($S_{DS} = 1{,}336$; $S_{D1} = 0{,}435$) ayrıca kullanılır.

Düşey yükler Türk standartlarından türetilmiştir. Konut döşemesi hareketli yükü 2,0 kN/m²'dir (TS 498:2021 Çizelge 6; TSE, 2021) ve hareketli yük azaltması uygulanmaz. Çatıda kar yükü kar bölgesi 1 ve 0-200 m rakım için 0,75 kN/m²'dir, şekil katsayısı $\mu = 1$ alınmıştır. Betonarme birim hacim ağırlığı 25 kN/m³'tür; döşeme kalınlığı 150 mm'dir. Normal kat ek ölü yükü 3,12 kN/m²'dir (şap, zemin kaplaması, tavan sıvası ve iç bölme duvarının toplamı); dış duvar kirişlerde 5,6 kN/m çizgisel yük olarak uygulanır. Çatı ek ölü yükü (eğim ve koruma şapı, yalıtım ve tavan sıvası) 2,5 kN/m² varsayılmıştır; bu değer varsayılan tabaka kalınlıklarına dayanır ve tabaka çizelgesi ek materyalde verilmiştir (Çizelge S3). Optimizasyon modeli yükleri kirişlere çizgisel olarak aktarır; ETABS modelinde alan yükü, membran döşeme ve rijit diyafram kullanılır ve iki modelin toplam kat ağırlığı eşitlenir (V3-G kapısı, Ek Çizelge S1).

Örnek 3 için kısıt kümesi Çizelge 2'de, kapasite tasarımı zinciri Bölüm 2.2'de verilmiştir. Seçilmiş tasarımlar ETABS'te yeniden analiz edilir; seçim kuralı, veriler görüldükten sonra tanımlanmıştır ve yeniden analiz prosedürü ile birlikte ek materyalde verilmiştir.


# 3. Bulgular

## 3.1 İstatistiksel işlemler

Gruplar arası karşılaştırma Mann-Whitney U testi (Mann ve Whitney, 1947) ile yapılır; çoklu karşılaştırma Holm yöntemiyle (Holm, 1979) düzeltilir ve etki büyüklüğü olarak Vargha-Delaney A12 (Vargha ve Delaney, 2000) verilir. Farklı algoritmalar ve farklı arama uzayları rastgele sayı akışlarını paylaşmadığından tohuma göre eşleştirilmiş test kullanılmaz. Test ailesi, bir örnekte tek bir karşılaştırma için yapılan karşılaştırmalar kümesidir (örneğin bir yöntemin bir koldaki lifsiz-lifli karşılaştırması); Holm düzeltmesi her aile içinde uygulanır ve aile her çizelgede adlandırılır. Her p değeriyle birlikte yüzde olarak medyan fark verilir.

Her koşu serisi, uygun koşular üzerinden nihai maliyetin en iyi, ortalama, en kötü ve standart sapma değerleriyle ve koşu sayısıyla tanımlanır (Bölüm 2.3.4).

Aramalar bağımsızdır: üç yöntemin sonuçlarının aralığı raporlanır ve her aramanın bütçesi 10 000 FE üst sınırı olarak belirlenmiştir. Ortak başvuru olarak, bir örnek için bu çalışmanın tüm kolları, yöntemleri ve bütçelerinde bulunan en düşük uygun maliyet en iyi bilinen başvuru değeri olarak verilir (etiket: sonradan belirlenmiş) ve her seri ayrıca bu değerin üzerindeki yüzde olarak ifade edilir. [SONUÇ BEKLİYOR: örnek başına en iyi bilinen maliyet; kaynak: `04_Results/` altındaki koşu dosyaları; V5, Critic, IA kapıları.]

Lif bulgularının okunması. Lifli arama uzayı lifsiz tasarımı (sıfır doz) içerir; bu nedenle lifli senaryodaki bir koşu her lifsiz tasarıma ulaşabilir. İki senaryo arasındaki fark bu yüzden lifin etkisini daha büyük bir uzaydaki arama verimliliğiyle karıştırır (Örnek 3 için 24 yerine 32 değişken). Lifli senaryo koşularında pozitif doz seçen koşu oranı bilgi olarak raporlanır. Makalenin sorusu, lifin hangi fiyat ve tasarım koşullarında seçildiğidir.

## 3.2 Örnek 1: iki boyutlu, üç katlı çerçeve

### 3.2.1 Lifsiz tasarımlar

[SONUÇ BEKLİYOR: yöntem başına en iyi lifsiz tasarım (grup başına kesit boyutları, maliyet, TL); Çizelge 7 (kalem bazında maliyet, TL = miktar × birim fiyat, formüllü) ve Çizelge 8 (YAKO, BTO ve ATO için lifsiz ve lifli senaryolarda en iyi, ortalama, en kötü, standart sapma ve uygun koşu sayısı).]

- Çizelge 7 kaynağı: `04_Results/Maliyet_Metraj.xlsx` (formüllü; Örnek 1 için üretilecek) ve `04_Results/ex2_stats_campaign4.md`, `04_Results/ex2_analysis_campaign4.md`.
- Çizelge 8 kaynağı: `04_Results/ex2_stats_campaign4.md`; sehim varsayımına duyarlılık olarak kampanya 1-3: `04_Results/ex2_stats.md`, `ex2_stats_campaign2.md`, `ex2_stats_campaign3.md`.
- Kapılar: Çizelge 8 ve kampanya 1-4'ün birlikte raporlanması için Critic; IA onayı; tasarımların ETABS'te yeniden analizi (Bölüm 3.6).

### 3.2.2 Lifli senaryo (90 TL/kg)

[SONUÇ BEKLİYOR: yöntem başına en iyi lifli tasarım, kiriş grubu başına lif tipi ve dozu; Çizelge 9: 90 TL/kg'da lifsiz ve lifli senaryoların yan yana verilmesi, Mann-Whitney U, Holm düzeltmeli p ve A12 ile.]

- Kaynak: `04_Results/ex2_stats_campaign4.md`, `04_Results/ex2_analysis_campaign4.md` (sehim varsayımı duyarlılığı için §12).
- Lif fiyatı sıfır sonucu ve F0 tasarımı yalnız Ek Materyalde, sehim varsayımı çizelgesiyle birlikte yer alır (IA kararı 2026-11-19; `05_Drafts/SUPPLEMENTARY_INDEX.md` §D).
- Kapılar: S2 (lifli kesit modeli karşılaştırması, Bölüm 4.2), lif katkısının ikinci uygulama Excel kontrolü (`04_Results/ex2/v3_etabs/V3_fibre_independent.xlsx`), Critic, IA.

### 3.2.3 Kesit sabitken lif etkisi ve lif fiyatı eşiği

[SONUÇ BEKLİYOR: Çizelge 10: lifin en iyi lifsiz çözümlerin kiriş gruplarına sırayla uygulanması; beton, boyuna donatı, etriye, kalıp ve lif maliyetindeki değişim, kalem kalem (TL). Şekil 6: kesite göre lif birim fiyatı eşiği.]

- Kaynak: `04_Results/fibre_breakeven/fibre_breakeven.md`, `fibre_breakeven.csv`; `04_Results/ex2/analysis4/`; `04_Results/ex2_analysis_campaign4.md`.
- Kapılar: Critic. Eşik, hesabın alt sınırı olarak verilir; kanıtlanmış sınır olarak verilmez.

![Örnek 1 için kesit sabitken kesite göre lif birim fiyat eşiği (TL/kg). *Yalnız şablon; veri çizilmemiştir.*](figures/Fig06_fibre_threshold_TEMPLATE_TR.png)

## 3.3 Örnek 2: üç boyutlu, iki katlı çerçeve

[SONUÇ BEKLİYOR, henüz koşulmamış bir kampanyaya bağlı: Çizelge 11 (en iyi tasarımlar ve kalem bazında maliyet, TL) ve Çizelge 12 (YAKO, BTO ve ATO için lifsiz ve lifli senaryolarda koşu istatistikleri; BTO ve ATO için tüm-boyut hamle).]

- Kaynak: `04_Results/ex3/` altındaki Örnek 2 kampanya dosyaları. İskelet yazıldığında kampanya koşulmamıştı; kurallar `03_Code_Execution/EX3_CAMPAIGN_PREREG.md` dosyasındadır. `04_Results/ex3/` altındaki mevcut dosyalar (v0a-v0d, v2a-v2f, v3a) kod ve ETABS yeniden analiz kayıtlarıdır, kampanya sonucu değildir.
- Kapılar: ön kayıtlı kampanya kurallarının dondurulması (dondurma tarihi ön kayıtta açıktır), V3 ETABS (`04_Results/ex3/v3a/V3A_REPORT.md`, kapı planı donmuş), Critic, IA.
- Kampanya gönderimden önce tamamlanmazsa bu alt bölüm model tanımına ve yeniden analiz kayıtlarına indirgenir, makalenin optimizasyon iddiası Örnek 1 ve 3 ile sınırlanır. (IA kararı 2026-12-01: kabul edildi.)

## 3.4 Örnek 3: üç boyutlu, dört katlı konut çerçevesi

### 3.4.1 Koşu kolları

[SONUÇ BEKLİYOR: Çizelge 13: YAKO, BTO ve ATO için lifsiz ve lifli senaryolarda A, C ve ÖT-kutu kollarının 10 000 FE'de, n = 30, nihai maliyet istatistikleri; ilk aşamanın başvurusu olarak eski kol R.]

- Kaynak: `04_Results/ablation_stats.md` (ilk aşama, 1 000 FE), `04_Results/phase2_stats.md` (ikinci aşama, 10 000 FE), `04_Results/phase3_stats.md` (BTO ve ATO tüm-boyut hamle, Bölüm 2).
- Ana seri: A ve C kolları (IA kararı 2026-12-01); ÖT-kutu kolu kontrol kolu, eski düzen kolu R ablasyon koludur.
- Kapılar: Critic, IA. Kollar arası fark ifadeleri yalnız Holm düzeltmeli test sonuçlarına dayanır.

ÖT-kutunun kapsama testi. Ön tasarımın ürettiği kutu, önceki kampanyanın (360 koşu, eski düzen) en iyi uygun çözümlerine karşı sınanmıştır: en iyi 10 ve en iyi 30 çözümün hiçbiri kutunun içinde kalmamıştır (10'da 0 ve 30'da 0); önceden belirlenen eşik 10'da en az 9'dur (protokol 2026-11-02'de donduruldu; test 2026-11-03'te koşuldu). Kutu bu nedenle önceki en iyi çözümlerin bölgesini kapsamaz ve ÖT-kutu kolu, sonuçları kutu tanımına bağlı bir kontrol kolu olarak raporlanır. En iyi 10 veya en iyi 30 önceki çözümden doğrudan kurulan kutular üzerinde (marj -2/+3) yapılan ayrı bir birini-dışarıda-bırak testi 10'da 9 ile 10'da 10 arasında kapsama vermiştir; bu farklı bir kutuyu sınar ve ön tasarım kutusunun testi değildir. (Kaynak: `03_Code_Execution/PREDESIGN_PROTOCOL.md` §5 ve §8; `00_System/HANDOFF.md` madde 71-72; `04_Results/box_coverage_baselineA.txt`.)

### 3.4.2 Bütçe kontrol noktaları

[SONUÇ BEKLİYOR: Şekil 7: kollar için fonksiyon değerlendirme sayısına (ön tasarım FE'si dahil) karşı medyan en iyi maliyet; YAKO ve ATO için 20 000 ve 30 000 FE'de 10 koşuluk kontrol noktaları, 30 koşuluk 10 000 FE serisinden ayrı verilir.]

- Kaynak: `04_Results/phase3/maxfe_decision_20k.txt`, `04_Results/phase3_stats.md` (Bölüm 1), `04_Results/phase2_stats.md`.
- Bütçe 10 000 FE üst sınırı olarak belirlenmiştir. Kontrol noktaları (n = 10) ve 10 000 FE serisi (n = 30) ayrı panellerde raporlanır.
- Kapılar: Critic, IA.

![Örnek 3'te ortanca en iyi maliyetin fonksiyon değerlendirmesi sayısına göre değişimi. (a) 10 000 FD'ye kadar 30 koşu, ön tasarım FD'leri dahil; (b) 10 000, 20 000 ve 30 000 FD'deki 10 koşuluk kontrol noktaları, 30 koşuluk seriden ayrı gösterilir. *Yalnız şablon; veri çizilmemiştir.*](figures/Fig07_cost_vs_FE_TEMPLATE_TR.png)

### 3.4.3 BTO ve ATO hamle kuralı

[SONUÇ BEKLİYOR: Çizelge 14: kol ve senaryo başına BTO ve ATO'nun tüm-boyut (ana seri) ve tek-boyut (sonradan seçilmiş varyant) hamleleri, medyan fark ve Holm düzeltmeli p ile.]

- Kaynak: `04_Results/phase3_stats.md` Bölüm 2; tek-boyut serisi Ek Materyale konur (`05_Drafts/SUPPLEMENTARY_INDEX.md` §G).
- Kapılar: Critic, IA. İki kampanya ikilisinin bit-bit karşılaştırması (`04_Results/regression_dll/`, `04_Results/regression_phase2_phase3/`) Bölüm 5'te verilir.

### 3.4.4 Lifsiz ve lifli senaryolar

[SONUÇ BEKLİYOR: Çizelge 15: yöntem ve kol başına lifsiz ve lifli senaryoların nihai maliyet istatistikleri (n = 30), Mann-Whitney U, Holm düzeltmeli p ve A12; lifli senaryoda pozitif lif dozlu koşu sayısı.]

- Kaynak: `04_Results/phase3_stats.md`, `04_Results/phase2_stats.md`. Lif dozu sayısı 2026-12-02'de koşu CSV dosyalarından yeniden sayılmıştır (A, C ve ÖT-kutu kollarında tüm-boyut BTO ve ATO koşuları: 180 koşunun 7'sinde pozitif doz; önceki kayıtla uyumludur; hücre başına sayılar `05_Drafts/Paper1/DUZELTME_KAYDI.md` içindedir); değerler yalnız kapılardan sonra metne girer. Duyarlılık: `04_Results/phase3/fibre_price0/` ve `04_Results/fibrex0_fullbudget/REPORT.md` (yalnız Ek Materyal).
- Kapılar: S2, Critic, IA. Lifin ekonomikliğine ilişkin cümle yazılmaz.

## 3.5 Örnekler arası lifsiz ve lifli senaryolar

[SONUÇ BEKLİYOR: Çizelge 16: her örnek için en iyi bilinen başvuru (sonradan belirlenmiş etiket), lifsiz ve lifli senaryolarda bulunan en düşük uygun maliyet, kalem bazında maliyet değişimi (beton, boyuna donatı, etriye, kalıp ve lif; TL) ve kullanılan birim fiyatlar. Excel dosyasında her satır bir formüldür.]

- Kaynak: `04_Results/Maliyet_Metraj.xlsx` (formüllü; dosya üretilir ve IA tarafından kontrol edilir, AGENTS kural 2).
- Kapılar: IA'nın Excel kontrolü, V5 kapısı (maliyet çizelgesinin program amaç değeriyle uyumu, ≤ %0,5), Critic.

## 3.6 ETABS'te yeniden analiz

[SONUÇ BEKLİYOR: Çizelge 17: yeniden analiz edilen her tasarım için ETABS talep/kapasite oranları ve donmuş eşiklere göre kapı durumları; her satırın etiketi (PROGRAM, ETABS doğrudan, ETABS lif katkısız, ETABS eşlenmiş, ikinci uygulama). Tam kapı çizelgeleri Ek Materyaldedir (Çizelge S1 ve tasarım listesi).]

- Kaynak, Örnek 3: `04_Results/ex1_v3/O1-*/gate_table.md`, `04_Results/ex1_v3/pcr28/V3_REP_summary.md`, `04_Results/ex1_v3/active_constraints.md`.
- Kaynak, Örnek 1: `04_Results/ex2/v3_etabs/` (dayanım ve sehim bacakları), `03_Code_Execution/EX2_VALIDATION_REPORT.md` §8-§11.
- Kaynak, Örnek 2: `04_Results/ex3/v3a/V3A_REPORT.md`.
- Tasarımlar "ETABS'te yeniden analiz edildi" diye tanımlanır. Başarısız kapı girdileri (Örnek 3: yeniden analiz edilen tüm tasarımlarda V3-B3 ve V3-SCWB, beşin dördünde V3-B2(i)) durumlarıyla çizelgede kalır ve Bölüm 4.1'de raporlanır ve Bölüm 5'te açıklanır.
- Kapılar: V3 ETABS, Critic, IA.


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


# 5. Sonuçlar

Bu çalışmada lifsiz ve çelik lifli kirişli betonarme çerçevelerin maliyet enküçüklenmesi, ACI 318-14 ve fib Model Code 2010 kesit modelleriyle ayrık bir optimizasyon problemi olarak kurulmuş ve Örnek 1 ve 3'te YAKO (yapay arı kolonisi), BTO (biyocoğrafya tabanlı optimizasyon) ve ATO (ağaç tohum algoritması) ile bağımsız aramalar olarak taranmıştır. [SONUÇ BEKLİYOR: 42 elemanlı Örnek 2 bu cümleye yalnız kampanyası tamamlanırsa girer; aksi halde ETABS kayıtlı bir model olarak verilir.]

[SONUÇ BEKLİYOR: her örnek için lifsiz ve lifli senaryolarda bulunan en düşük uygun maliyete ilişkin birer cümle, birim ve çizelge atfıyla; kaynak `04_Results/Maliyet_Metraj.xlsx`, `04_Results/ex2_stats_campaign4.md`, `04_Results/phase3_stats.md`; V5, Critic, IA kapıları.]

[SONUÇ BEKLİYOR: seçilen tasarımların ETABS'te yeniden analizine ilişkin, geçilmeyen kapıları da içeren bir cümle; kaynak `04_Results/ex1_v3/`, `04_Results/ex2/v3_etabs/`, `04_Results/ex3/v3a/`; V3, Critic, IA kapıları.]

[SONUÇ BEKLİYOR: lifli senaryo koşularında lif dozunun pozitif olduğu koşu oranı ve lif fiyatı eşiğine ilişkin, kesit modeli, birim fiyatlar ve arama uzayı çerçevesinde bir cümle; kaynak `04_Results/phase3_stats.md`, `04_Results/fibre_breakeven/`; S2, Critic, IA kapıları.]

Çalışmanın sınırlamaları aşağıda belirtilir. ETABS lifin kesit dayanımına katkısını içermez. ETABS'in lifli tasarım için verdiği kapasite oranları bu nedenle lifin katkısını doğrulamaz; lif katkısı formüllü Excel hesabıyla ayrıca denetlenir. Bu hesap aynı yazarlarca yazılmış ikinci bir uygulamadır ve dış bir doğrulama değildir. Program $V_c = 0$ kararını tek bir yerçekimi birleşiminden verir; ETABS daha hafif bir yerçekimi birleşimini de değerlendirir. Daha hafif birleşimi ekleyen çevrimdışı bir program kopyası yazarlarca aynı formüllerle koşturulmuştur; bu, açıklayıcı bir yeniden kuruluştur ve bağımsız bir doğrulama değildir, ETABS kuralının kendisi incelenmemiştir. Sağlanan etriyeler sarılma bölgesi aralık sınırıyla belirlenir ve ETABS ham gereksinimini aşar. Güçlü kolon-zayıf kiriş oranındaki farkın nedeni ayrıştırılmamıştır. Sunulan tasarım kümesi ETABS'te yeniden analiz edilen her tasarımdır; kümenin ETABS okumalarından önce dondurulup dondurulmadığı belgelenememiştir. Güçlü kolon-zayıf kiriş hükmünün sağlandığı gösterilmemiştir. ETABS'ten sapmalar yeniden analiz edilen beş tasarım için geçerlidir ve başka tasarımlara genellenmez. Kolon kapasite kesmesi, birleşim kesmesi ve güçlü kolon oranı ETABS'te yalnız kiriş donatısı analizden önce atanırsa hesaplanır. ETABS zemin ucu kolon kesmesini ve grup maksimumu tasarımını programdan farklı ele aldığından program alt katlarda daha büyük kesme üretir; bu fark ETABS ile tutarlılık kanıtı sayılmaz. ETABS karşılaştırmasının dışında kalan bileşenler kolon zemin ucu kesmesi ve grup maksimumu tasarımı, sarılma bölgesi etriye yerleşimi, TBDY boyut-oran sınırları, stabilite indeksi, ara büyütme değerleri, hareketli yük desenlemesi ve burulmadır. Yeniden analiz edilen tüm Örnek 3 tasarımlarında lif dozu sıfırdır [SONUÇ BEKLİYOR: Çizelge 17'deki her tasarım için doğrula; `04_Results/ex1_v3/pcr28/V3_REP_summary.md` §4]; bu nedenle Örnek 3'ün yeniden analizi bir lifli kesitin ETABS okumasını içermez.

Artık eğilme dayanımları $f_{R1}$ ve $f_{R3}$, lif üreticisinin sağladığı karakteristik değerlerdir; istatistiksel dayanakları belgelenmemiştir ve ortalama değerden karakteristik değere istatistiksel dönüşüm uygulanmamıştır (Model Code böyle bir dönüşüm vermez). Değerler ticari olarak gizlidir ve yeniden üretilmemiştir; sonuçlar bu nedenle $f_R \times 0{,}8$ ve $\times 0{,}6$ duyarlılığıyla raporlanır [SONUÇ BEKLİYOR: örnekler için duyarlılık sonuçları; Critic, IA]. Sağlanan değerler karakteristik değil ortalama ise lif katkısı olduğundan fazla hesaplanır. Lif birim fiyatı 90 TL/kg ÇŞİDB 2026 pozundandır; tedarikçi teklif vermemiştir ve lif fiyatına duyarlılık analizleri (sıfır fiyat ve başabaş fiyatı dahil) Ek Materyaldedir. Tezdeki lif fiyatları (3,50 ve 4,75 $/kg) kaynağa bağlanamadığından ana senaryoda kullanılmaz. Lifli senaryolarda lif dozunun pozitif olduğu koşu oranı raporlanır [SONUÇ BEKLİYOR: örnek ve yöntem başına lif dozu > 0 olan koşu oranı; koşu dosyalarından yeniden sayım; Critic, IA]. Lifli arama uzayı lifsiz tasarımı içerir; bu nedenle senaryolar arasındaki fark lif etkisini arama verimliliğiyle karıştırır ve pozitif doz payı bilgidir, ekonomiye ilişkin bir bulgu değildir. Sonuçlar kesit modeline, birim fiyatlara ve arama uzayına bağlıdır ve lifin ekonomik olup olmadığı konusunda genel bir hüküm verilmez. Raporlanan tasarımlar bu çalışmada bulunan en ucuz uygun çözümlerdir ve global optimum iddiası yoktur. Bütçe 10 000 FE üst sınırıdır ve bir yakınsama veya yeterlilik noktası değildir. Üç yöntem bağımsız aramalardır; sonuçlarının aralığı raporlanır, oturma, yakınsama veya optimumluk iddiası yoktur ve yöntemler sıralanmaz. Sonuçlar görüldükten sonra kararlar alınmıştır: (i) BTO ve ATO önce özgün tüm-boyut hamlesiyle koşturulmuştur; sonraki aşamada, ilk aşama sonuçları görüldükten sonra hamle başına tek rastgele boyut değiştirilmiştir (k = 1; YAKO ile tutarlılık için seçilmiş, sonuçlara göre ayarlanmamıştır); ardından özgün tüm-boyut hamlesi aynı tohumlar, bütçe ve kollarla yeniden koşturulmuştur. Ana seri tüm-boyut hamlesidir; tek boyutlu seri, veri görüldükten sonra seçilmiş bir varyant olarak Ek Materyalde verilir. [SONUÇ BEKLİYOR: kol başına iki hamle arasındaki medyan maliyet farkı; `04_Results/phase3_stats.md` Bölüm 2; Critic, IA.] (ii) Lifli senaryonun ön tasarımı ((lif tipi, doz) ızgarasından başlangıç tasarımı) ilk kampanya aşamasının sonuçları görüldükten sonra devreye alınmıştır. (iii) Örnek 1'de sehim kısıtı önceki kampanyaların sonuçları ve bir dış değerlendirme görüldükten sonra bağlayıcı hale getirilmiştir. Çizelge 18 (Bölüm 4.3) bu kararları alındıkları sırayla listeler. İki kampanya sürümünün (Faz 2 ve Faz 3) ikilileri arasındaki bit düzeyinde karşılaştırma kısmîdir (belirli tohumlar, belirli kollar); lifli ön tasarım kutulu (ÖT-kutu) kolunun YAKO koşularının tekrarlarında 40 koşudan biri birebir tekrarlanmamıştır ve kök neden araştırılmamıştır. Ön tasarım kutulu kolda arama bazı hücrelerde kutu tabanına yapışmıştır; bu hücrelerde sonuç kutu tanımına bağlıdır. Lifli ön tasarımın kapatıldığı bir kontrol (üç tohum, dört hücre; lifli senaryoda ön tasarım için +319 FE) 12 çiftin hepsinde aynı arama yörüngesini vermiştir ve genel bir hüküm vermeye izin vermez (`04_Results/fibrex0_fullbudget/REPORT.md`). 20 000 ve 30 000 FE'deki 10 koşuluk kontrol noktaları (YAKO ve ATO) 30 koşuluk seriyle birleştirilmez.

Örnek 3'ün diğer sınırlamaları: kiriş-döşeme T-kesit etkisi yoktur ve bu etki güçlü kolon-zayıf kiriş oranı için güvensiz yönde olabilir; sehim kısıtı yoktur ve hizmet sınır durumu kontrol edilmemiştir; kiriş eksenel kuvveti tasarımda kullanılmaz; çatı ek ölü yükü 2,5 kN/m², kaynağı olmayan varsayılmış tabaka kalınlıklarına dayanır. Kesit modeli ACI 318-14 ve fib Model Code 2010'a dayanır; kod hükümlerinin bir kısmı taslak belgelerden alınmıştır. Lifli kesme dayanımı denklemleri fib Bulletin 56 (Model Code 2010, First Complete Draft, Volume 2) metninden alınmıştır ve Model Code 2010'un nihai metniyle (fib Bulletin 66; fib, 2012b) karşılaştırılmamıştır. ACI 318M-14 R26.4.2.1(a)(11) uyarınca lif yalnız kesmede kod kapsamındadır; lifin eğilme katkısı ACI'nin kapsamı dışındadır ve fib Model Code 2010 ile hesaplanır. Kullanılan lif dozları (20-40 kg/m³), ACI 26.4.2.2(d)'nin kesme için gerektirdiği 60 kg/m³ alt sınırının altındadır; bu nedenle ACI'nin lif muafiyetleri kullanılmaz ve lif katkısı ACI'den beyan edilen bir sapmadır. Kesit hesabı ACI 318-14'e göre yapılır; TBDY 7.2.4 ise TS 500 kabullerini öngörür. Bu farkın tasarıma etkisi bu çalışmada incelenmemiştir; Örnek 3'ün nihai tasarımı için TS 500 moment ve kesme kontrolü planlanmıştır. Örnek 3'ün ±%20 ölü yük duyarlılığı ve Örnek 2'nin ACI rüzgâr katsayısı varyantı da bu çalışmada yapılmamıştır; planlanmıştır. Uç bölgede $V_c = 0$ kararı grup düzeyinde verilir; ACI 18.6.5.2 ise eleman bazlıdır. Kirişlerin sarılma bölgesinde lif katkısı sıfır alınır. Örnek 1'de lif katkısı kesme tarafında Model Code artım kuralıyla, eğilme tarafında $\gamma_F = 1{,}5$ ile hesaplanır; kesmede $\gamma_c = 1{,}0$ ve $\phi = 0{,}75$ kullanıldığından karma bir güvenlik biçimi vardır ve bu biçim Örnek 3'tekinden ($\gamma_c = 1{,}5$ ve $\phi = 0{,}75$) farklıdır. Lif sertliği sehim hesabında ihmal edilir. Anlık ölü yük sehmi, sürekli hareketli yük payı ve Bischoff $I_e$ varsayımları sehim oranını 1'in üzerine çıkarabilecek büyüklükte değiştirir; sehim sınırı yalnız belirtilen sehim modeli çerçevesinde sağlanmış sayılır. Örnek 1'in kaynağı ulusal bir kongre bildirisidir (Duysak vd., 2023) ve öz ağırlık, yük birleşimleri ve donatı ayrıntısı vermez. Hareketli yük deseni, sehim kısıtı ve kapasite oranı kısıtı kaynak probleme bu çalışmada eklenmiştir. Örnek 2'de incelenen hükümlerde ACI 6.6.3.1.1'in birinci mertebe dayanım analizine uygulanıp uygulanmadığı belgelenmediğinden iki rejimli rijitlik tercihi bu çalışmaya ait bir tasarım kararıdır. Rijit uç bölgesi tanımlanmaz ve etkisinin yönü ve büyüklüğü ölçülmediğinden bu etki için ne "muhafazakâr" ne de "ihmal edilebilir" denir. Rüzgâr yükü yük alanına bağlı kat kuvvetinden türetilmiş ve tezin ETABS modelindeki vektörden %12,5 farklıdır; ETABS vektörü duyarlılık noktasıdır. Burulma, uyumluluk burulması ACI 22.7.4.1 ile ihmal edildiğinden tasarımda yer almaz. Negrin ve Chagoyén (2022) Küba standartlarını ve SAP2000'i kullanmış ve $E = 220$ GPa almıştır; bu çalışma ACI 318-14, 200 GPa ve kendi modelini kullanır, bu nedenle sonuçlar onlarınkiyle karşılaştırılmaz. [SONUÇ BEKLİYOR: Örnek 2 kampanya sonucu; `03_Code_Execution/EX3_CAMPAIGN_PREREG.md`; V3, Critic, IA kapıları.]

Kesit modeli yayımlanmış iki kiriş serisiyle karşılaştırılmıştır. Birincisinde (Conforti vd., 2013) kirişler geniş ve sığdır (genişlik 750 ve 1000 mm, toplam yükseklik 250 mm) ve tek lif tipi iki dozda (25 ve 35 kg/m³) kullanılmıştır; silindir basınç dayanımı küp dayanımından hesaplanmıştır ($f_{cm} = 0{,}83R_{cm}$), artık dayanımlar parti ortalamasıdır, çelik akma dayanımı ölçülmüş bir değerdir ve lifli kirişlerin tümü beton ezilmesiyle göçmüştür. Referans kirişler minimum etriyeli lifsiz kirişlerdir ve lifli kirişlerin ortalama ölçülen moment kapasiteleri, aynı genişlikteki referans kirişlerinkini her genişlik ve doz için %8-11 aşmıştır. İkinci seri (Meskenas vd., 2021; 280 × 300 mm boyutunda 11 kiriş, üç lifsiz ve sekiz lifli, üç donatı oranı) aynı beton için EN 14651 artık dayanımlarını ve silindir dayanımını verir; ölçülen moment kapasiteleri yayımlanmış moment-eğrilik şekillerinden okunmuştur (okuma belirsizliği çizgi kalınlığından varsayılan ±1 kN·m). Üç lifsiz kirişten biri, ölçülen momentin hesaplanan momente oranı için önceden kaydedilen 0,93-1,07 bandının dışında kalmıştır (0,682, 0,995 ve 1,024); lifli kirişlerin saçılma ve lif artışı ölçütleri de karşılanmamıştır. Bu nedenle lifli kiriş karşılaştırması lif modelinin sınanması olarak okunmamıştır. Betimsel olarak, en yüksek donatı oranlı seride ölçülen momentler hesaplanan eğilme kapasitelerinin %21-32 altındadır; diğer iki seride lifli kirişlerin ölçülen momentleri hesaplananla eşit veya ondan yüksektir (ölçülen/hesaplanan 1,02-1,19) ve sekiz lifli kirişin tümünde, aynı serinin lifsiz kirişine göre hesaplanan moment artışı ölçülen artıştan küçüktür. Göçme biçimi üç seride de bildirilmemiştir ve neden ayrıştırılamaz. Her iki karşılaştırma Ek Materyal'de verilmiştir (Bölüm S6 ve S8). İki karşılaştırma da kesmeyi, sismik detaylandırmayı ve Örnek 3'ün beton sınıflarını kapsamaz. İkisinde de güvenlik katsayıları 1 alınmıştır ve kesit rutininin $f_R$ girdileri deney ortalamalarıdır, karakteristik değerler değildir. Tasarım yolunda kullanılan Denklem 20 kuralı bu karşılaştırmalarda koşturulmamıştır, bu nedenle karşılaştırmalar onu sınamaz. $0{,}2h$ alt sınırı bu çalışmada benimsenen sayısal bir sınırdır ve Model Code'da yoktur, ortalama çatlak aralığı $s_{rm}$ ihmal edilir. Lifle ilişkili maliyet farkları kullanılan kesit modeline ve birim fiyatlara bağlıdır; pratik uygulamadan önce donatılı çelik lifli betonarme kirişlerde deneysel teyit önerilir. Sonraki çalışmalar bu sınırlamalardan çıkar: girdileri eksiksiz ve göçme biçimi bildirilmiş donatılı bir kiriş deneyi, kapasite tasarımı kontrollerinin ETABS ile eşdeğer tanımı ve tedarikçi tekliflerinden veya yayımlanmış bir fiyat taramasından lif birim fiyatı. [✱ IA/ST: gelecek çalışma cümlesinin ifadesi.] [IA kararı 2026-12-15: sınırlama cümlesi Sonuç bölümünde; yazar (ST) teyidi istendi, yanıt gelmedi.]


# Veri erişilebilirliği

[YER TUTUCU. ✱ ile işaretli kararlar açıktır (AGENTS.md).]

Kaynak kod. Optimizasyon programının kaynak kodu [✱ IA kararı: depo adresi ve lisans; yayın zamanı gönderimde veya kabulde] adresinde erişilebilir olacaktır. Rastgele tohumlar (1001-1030) Bölüm 2.3.4'te verilmiştir; program sürümü ve SHA-256 özetleri her koşu dosyasında kayıtlıdır.

Veri. Lif test verileri (artık eğilme dayanımları $f_{R1}$ ve $f_{R3}$) ticari olarak gizlidir ve paylaşılamaz; bu değerlerin geri hesaplanmasına olanak veren türetilmiş çıktılar (kiriş kapasite ve maliyet çizelgeleri) de paylaşılmaz. Koşu çıktı dosyaları (CSV): [✱ IA: koşu çıktılarının paylaşılıp paylaşılmayacağı]. Conforti vd. (2013) verileri ve kullanılan diğer yayımlanmış veriler anılan kaynaklardan erişilebilirdir. Birim fiyatlar ÇŞİDB 2026 fiyat listesindendir (ÇŞİDB, 2026).


# Beyanlar

**CRediT yazar katkısı beyanı.** Yazar sırası: İbrahim Aydoğdu (IA), Seda Turan (ST), Engin Emsen (EE) [✱ nihai sırayı IA teyit eder; sorumlu yazar: IA]. IA: Kavramsallaştırma, Yöntem, Yazılım (ST ile birlikte geliştirilmiştir), Doğrulama, Biçimsel analiz, Kaynaklar, Yazma - ilk taslak, Yazma - gözden geçirme ve düzenleme, Görselleştirme, Danışmanlık, Proje yönetimi. ST: Kavramsallaştırma, Yöntem, Yazılım (IA ile birlikte geliştirilmiştir), Doğrulama, Biçimsel analiz, Araştırma, Veri yönetimi, Yazma - ilk taslak (metin ST'nin doktora tezinden türetilmiştir), Yazma - gözden geçirme ve düzenleme, Görselleştirme. EE: Yöntem (betonarme hükümleri), Yazma - ilk taslak, Yazma - gözden geçirme ve düzenleme, Danışmanlık (betonarme tasarım yönleri). Fon sağlama: [✱ yok veya belirtilecek].

**Çıkar çatışması beyanı.** Lif test verileri bir lif üreticisinden sağlanmıştır; üreticinin çalışmanın tasarımında, analizinde, yazımında veya yayın kararında rolü yoktur (ifade IA tarafından onaylanmıştır, 2026-12-02; yazarlar üç olguyu - mali ilişki yok, taslağın üretici tarafından incelenmemesi, iş ilişkisi yok - gönderimde teyit eder). Yazarlar başka bir çıkar çatışması beyan etmez [✱ yazarlar teyit eder].

**Finansman.** [✱ finansman beyanı veya: bu araştırma kamu, ticari veya kâr amacı gütmeyen kurumlardan özel bir hibe almamıştır.]

**Teşekkür.** [✱ yazarlarca yazılacak.]

**Yazım sürecinde üretken yapay zekâ ve yapay zekâ destekli teknolojilerin kullanımı beyanı.** Bu çalışmanın hazırlanması sırasında yazarlar yapay zekâ asistanlarını, yani Claude Code'u (Anthropic; model sürümleri [✱ yazarlar teyit eder]) ve Gemini/Antigravity'yi (Google; sürüm [✱ yazarlar teyit eder]), metnin taslak yazımı ve düzenlenmesi, literatür taraması, kod incelemesi ve tutarlılık denetimleri, hakem benzetimi ve Şekil 1-7'yi üreten betiklerin hazırlanması için kullanmıştır. Yapay zekâ asistanları yazar değildir. Tüm içerik, hesap, atıf ve şekiller yazarlarca denetlenmiştir; yayının içeriğinin sorumluluğu yazarlara aittir. Şekil 1-5, program aracılığıyla (Python/matplotlib) çizilmiş açıklayıcı şemalardır; betikler yapay zekâ desteğiyle yazılmıştır (bkz. şekil alt yazıları). [✱ gönderim öncesi derginin Yazar Rehberi kontrol edilecek]


<!--
DURUM: TASLAK (2026-12-01). Giriş (01_Introduction_EN/TR) + Yöntem (02_Methods_EN/TR) birleşik kaynakçası, APA 7. Metin içi: İngilizce "et al./and", Türkçe "vd./ve".
Durum kodları: DOĞRULANDI (künye birincil kaynaktan: PDF başlık sayfası ya da Crossref kaydı) · KISMEN (künye Crossref/yayıncı/arama sonucu ile eşleşti, ancak birincil belge görülmedi ya da bir alan ikincil kaynaklıdır) · DOĞRULANAMADI.
"İçerik düzeyi": TAM METİN (PDF okundu) / ÖZET (özet ya da yayıncı sayfası) / YALNIZ KÜNYE (başlık düzeyi; metinde yalnız başlığın desteklediği ifade kurulmuştur).
Crossref = api.crossref.org/works/{DOI} (2026-12-01). PDF'ler Papers/ altındadır.
-->

# Kaynakça / References

ACI Committee 318. (2014). *Building code requirements for structural concrete (ACI 318M-14) and commentary (ACI 318RM-14)*. American Concrete Institute.

AFAD. (2018). *Türkiye Bina Deprem Yönetmeliği (TBDY-2018): Deprem etkisi altında binaların tasarımı için esaslar* [Turkish Building Earthquake Code (TBDY-2018): Principles for the design of buildings under earthquake effects]. Resmî Gazete, 18 Mart 2018, Sayı 30364 (Mükerrer).

Akin, A., & Saka, M. P. (2015). Harmony search algorithm based optimum detailed design of reinforced concrete plane frames subject to ACI 318-05 provisions. *Computers & Structures, 147*, 79-95. https://doi.org/10.1016/j.compstruc.2014.10.003

Camp, C. V., & Huq, F. (2013). CO2 and cost optimization of reinforced concrete frames using a big bang-big crunch algorithm. *Engineering Structures, 48*, 363-372. https://doi.org/10.1016/j.engstruct.2012.09.004

Camp, C. V., Pezeshk, S., & Hansson, H. (2003). Flexural design of reinforced concrete frames using a genetic algorithm. *Journal of Structural Engineering, 129*(1), 105-115. https://doi.org/10.1061/(ASCE)0733-9445(2003)129:1(105)

Colombo, M., Conforti, A., di Prisco, M., Leporace-Guimil, B., Plizzari, G., & Zani, G. (2023). The basis for ductility evaluation in SFRC structures in MC2020: An investigation on slabs and shallow beams. *Structural Concrete, 24*(4), 4406-4423. https://doi.org/10.1002/suco.202300114

Conforti, A., Minelli, F., & Plizzari, G. A. (2013). Wide-shallow beams with and without steel fibres: A peculiar behaviour in shear and flexure. *Composites Part B: Engineering, 51*, 282-290. https://doi.org/10.1016/j.compositesb.2013.03.033

Çevre, Şehircilik ve İklim Değişikliği Bakanlığı. (2026). *Birim fiyatlar, 1 Ocak 2026 tarihinden itibaren geçerli* [Unit prices, valid from 1 January 2026] [Price list]. Yüksek Fen Kurulu Başkanlığı. [✱ IA/ST: the official title of the list and its web address could not be verified (cover page of the copy held carries no title); fill in before submission]

Dancygier, A. N., & Berkover, E. (2016). Cracking localization and reduced ductility in fiber-reinforced concrete beams with low reinforcement ratios. *Engineering Structures, 111*, 411-424. https://doi.org/10.1016/j.engstruct.2015.11.046

de Montaignac, R., Massicotte, B., & Charron, J.-P. (2012). Design of SFRC structural elements: Flexural behaviour prediction. *Materials and Structures, 45*(4), 623-636. https://doi.org/10.1617/s11527-011-9785-y

Duysak, Y., Nigdeli, S. M., & Bekdaş, G. (2023). *2 boyutlu betonarme çerçeve sistemin çiçek tozlaşma algoritması ile optimum tasarımı* [Optimum design of a two-dimensional reinforced concrete frame system with the flower pollination algorithm] [Conference paper]. 23. Ulusal Mekanik Kongresi, Konya Teknik Üniversitesi, 4-8 Eylül 2023.

European Committee for Standardization. (2007). *Test method for metallic fibre concrete: Measuring the flexural tensile strength (limit of proportionality (LOP), residual)* (EN 14651:2005+A1:2007). CEN.

fib. (2010). *fib Model Code 2010: First complete draft, Volume 2* (fib Bulletin 56). International Federation for Structural Concrete.

fib. (2012a). *Model Code 2010: Final draft, Volume 1* (fib Bulletin 65). International Federation for Structural Concrete.

fib. (2012b). *Model Code 2010: Final draft, Volume 2* (fib Bulletin 66). International Federation for Structural Concrete. https://doi.org/10.35789/fib.bull.0066

Foster, S. J., & Parvez, A. (2019). Assessment of model error for reinforced concrete beams with steel fibers in bending. *Structural Concrete, 20*(3), 1010-1021. https://doi.org/10.1002/suco.201800090

Gencturk, B. (2013). Life-cycle cost assessment of RC and ECC frames using structural optimization. *Earthquake Engineering & Structural Dynamics, 42*(1), 61-79. https://doi.org/10.1002/eqe.2193

Govindaraj, V., & Ramasamy, J. V. (2007). Optimum detailed design of reinforced concrete frames using genetic algorithms. *Engineering Optimization, 39*(4), 471-494. https://doi.org/10.1080/03052150601180767

Güldal, E. R., Nigdeli, S. M., Bekdaş, G., & Geem, Z. W. (2026). Parameter-free metaheuristic-based method for reinforced concrete frame cost optimization. *Journal of Composites Science, 10*(5), Article 231. https://doi.org/10.3390/jcs10050231

Holm, S. (1979). A simple sequentially rejective multiple test procedure. *Scandinavian Journal of Statistics, 6*(2), 65-70. https://www.jstor.org/stable/4615733

Karaboga, D. (2005). *An idea based on honey bee swarm for numerical optimization* (Technical Report TR06). Erciyes University, Engineering Faculty, Computer Engineering Department.

Karaboga, D., & Başturk, B. (2007). A powerful and efficient algorithm for numerical function optimization: Artificial bee colony (ABC) algorithm. *Journal of Global Optimization, 39*(3), 459-471. https://doi.org/10.1007/s10898-007-9149-x

Kaveh, A., & Sabzi, O. (2011). A comparative study of two meta-heuristic algorithms for optimum design of reinforced concrete frames. *International Journal of Civil Engineering, 9*(3), 193-206.

Kiran, M. S. (2015). TSA: Tree-seed algorithm for continuous optimization. *Expert Systems with Applications, 42*, 6686-6698. https://doi.org/10.1016/j.eswa.2015.04.055

Maguiña Molina, R., & Olarte Navarro, J. (2026). Metaheuristic cost optimization of reinforced concrete frame superstructures coupled to ETABS with nested reinforcement design. *International Journal of Civil Infrastructure, 9*, 91-103. https://doi.org/10.11159/ijci.2026.010

Mahmood, S. M. F., Agarwal, A., Foster, S. J., & Valipour, H. (2018). Flexural performance of steel fibre reinforced concrete beams designed for moment redistribution. *Engineering Structures, 177*, 695-706. https://doi.org/10.1016/j.engstruct.2018.10.007

Mann, H. B., & Whitney, D. R. (1947). On a test of whether one of two random variables is stochastically larger than the other. *The Annals of Mathematical Statistics, 18*(1), 50-60. https://doi.org/10.1214/aoms/1177730491

Meda, A., Minelli, F., & Plizzari, G. A. (2012). Flexural behaviour of RC beams in fibre reinforced concrete. *Composites Part B: Engineering, 43*(8), 2930-2937. https://doi.org/10.1016/j.compositesb.2012.06.003

Mendiburu Alván, J. O., Pizán García, S. M., Noriega Vidal, E. M., Martell Ortiz, J. C., Herrera Viloche, A. A., & Rodriguez Beltran, E. J. (2024). Optimization of the design of a steel fiber reinforced concrete portal frame using the metaheuristic Simulated Annealing algorithm. *Proceedings of the 22nd LACCEI International Multi-Conference for Engineering, Education, and Technology (LEIRD 2024)*, Paper 724. https://dx.doi.org/10.18687/LEIRD2024.1.1.724

Meskenas, A., Ramanauskas, R., Sokolov, A., Bacinskas, D., & Kaklauskas, G. (2021). Residual stress-strain relations inversely derived from experimental moment-curvature response of RC beams with fibres compared to the recommendations of design codes. *Structures, 34*, 3363-3375. https://doi.org/10.1016/j.istruc.2021.09.070

Mergos, P. E. (2017). Optimum seismic design of reinforced concrete frames according to Eurocode 8 and fib Model Code 2010. *Earthquake Engineering & Structural Dynamics, 46*(7), 1181-1201. https://doi.org/10.1002/eqe.2851

Negrin, I. A., & Chagoyén, E. L. (2022). Economic and environmental design optimisation of reinforced concrete frame buildings: A comparative study. *Structures, 38*, 64-75. https://doi.org/10.1016/j.istruc.2022.01.090

Nogales, A., Galeote, E., Aidarov, S., Quijano, N., & de la Fuente, A. (2025). On the ductility of lightly reinforced steel fibre reinforced concrete shallow beams subjected to flexure: Experimental evidences. *Engineering Structures, 343*, Article 121237. https://doi.org/10.1016/j.engstruct.2025.121237

Pająk, M., & Wandzik, G. (2021). Laboratory tests of concrete beams reinforced with recycled steel fibres and steel bars. *Materials, 14*(22), Article 6752. https://doi.org/10.3390/ma14226752

Paya, I., Yepes, V., González-Vidosa, F., & Hospitaler, A. (2008). Multiobjective optimization of concrete frames by simulated annealing. *Computer-Aided Civil and Infrastructure Engineering, 23*(8), 596-610. https://doi.org/10.1111/j.1467-8667.2008.00561.x

Phan, H. D., & Phan, S. V. (2026). Material cost optimization in the structural design of three-dimensional reinforced concrete building frames using evolutionary algorithms. *Innovative Infrastructure Solutions, 11*(4), Article 215. https://doi.org/10.1007/s41062-026-02619-9

Rajeev, S., & Krishnamoorthy, C. S. (1998). Genetic algorithm-based methodology for design optimization of reinforced concrete frames. *Computer-Aided Civil and Infrastructure Engineering, 13*(1), 63-74. https://doi.org/10.1111/0885-9507.00086

Simon, D. (2008). Biogeography-based optimization. *IEEE Transactions on Evolutionary Computation, 12*(6), 702-713. https://doi.org/10.1109/TEVC.2008.919004

Tapao, A., & Cheerarot, R. (2017). Optimal parameters and performance of artificial bee colony algorithm for minimum cost design of reinforced concrete frames. *Engineering Structures, 151*, 802-820. https://doi.org/10.1016/j.engstruct.2017.08.059

Tiberti, G., Minelli, F., & Plizzari, G. (2015). Cracking behavior in reinforced concrete members with steel fibers: A comprehensive experimental study. *Cement and Concrete Research, 68*, 24-34. https://doi.org/10.1016/j.cemconres.2014.10.011

Türk Standardları Enstitüsü. (2021). *TS 498:2021 Yapı elemanlarının boyutlandırılmasında alınacak yüklerin hesap değerleri* [Design values of loads to be used in the dimensioning of building elements]. TSE.

van Zijl, G. P. A. G., & Mbewe, P. B. K. (2013). Flexural modelling of steel fibre-reinforced concrete beams with and without steel bars. *Engineering Structures, 53*, 52-62. https://doi.org/10.1016/j.engstruct.2013.03.036

Vargha, A., & Delaney, H. D. (2000). A critique and improvement of the "CL" common language effect size statistics of McGraw and Wong. *Journal of Educational and Behavioral Statistics, 25*(2), 101-132. https://doi.org/10.3102/10769986025002101
