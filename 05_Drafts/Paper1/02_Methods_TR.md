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

Karakteristik uzunluk $l_{cs}$, tarafsız eksen ile çekme lifi arasındaki uzaklık $h - c$ olarak alınır ve yineleme sırasında önceki adımın değeriyle güncellenir; alt sınır $0{,}2h$ olarak alınmıştır (Denklem 20). Donatısız kesit için Model Code $l_{cs} = \min(s_{rm}, y)$ tanımını verir; bu çalışmada ortalama çatlak aralığı $s_{rm}$ ihmal edilir. Rijit-plastik bünye yasası ($f_{Ftu} = f_{R3}/3$, $w_u = \mathrm{CMOD}_3$) yalnız duyarlılık hesabında kullanılır. Girdi olarak verilen $f_{R1}$ ve $f_{R3}$ değerleri lif üreticisinin sağladığı karakteristik değerlerdir; istatistiksel dayanakları belgelenmemiştir. Değerler ticari olarak gizlidir ve yeniden üretilmemiştir; sonuçlar bu nedenle $f_R \times 0{,}8$ ve $\times 0{,}6$ duyarlılığıyla (eğilme ve kesmeye birlikte uygulanarak) raporlanır.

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

Kesit kapasitesi ACI 318-14'e dayanır; TBDY-2018 7.2.4 ise kesit hesabında TS 500 kabullerini öngörür. ETABS de ACI 318-14 koduyla çalıştırılır. ACI ile TS 500 arasındaki farkın tasarıma etkisi bu çalışmada incelenmemiştir (Örnek 3'ün nihai tasarımı için TS 500 kontrolü planlanmıştır) ve sınırlama olarak belirtilir (Bölüm 4.4). Donatı sınıfı B420C ($f_y = 420$ MPa) alınır ve TBDY 7.2.5.1 uyarınca C25'ten düşük beton sınıfı kullanılmaz.

## 2.3 Optimizasyon mekanizması

### 2.3.1 Analiz ve yazılım platformu

Çalışmada çerçeve analizleri, yazarlarca yazılmış ve optimizasyon döngüsü içerisinde çalışan üç boyutlu çubuk elemanlı bir sonlu elemanlar çözücüsü ile gerçekleştirilmiştir; optimizasyon döngüsü ETABS'i çağırmaz. ETABS iki amaçla kullanılır. İncelenen örneklerin modelleri ETABS'te oluşturulmuş, OAPI (Open Application Programming Interface) arayüzü üzerinden çalıştırılarak sonlu elemanlar çözücüsünün okuyabileceği hale getirilmiştir ve optimizasyondan sonra seçilen tasarımlar ETABS'te yeniden analiz edilmiştir (yeniden analiz prosedürü ek materyalde verilmiştir). Bu bakımdan çalışma, ETABS'i döngünün içinde çalıştıran Maguiña Molina ve Olarte Navarro (2026) çalışmasından farklıdır. Program VB.NET (.NET Framework 4.7.2) ile yazılmıştır. Bir fonksiyon değerlendirmesi (FE), bir tasarım vektörünün tam analizini, tüm üyelerin tasarımını, maliyetin ve kısıtların hesabını içerir. Her algoritma aynı FE sayacını, aynı sınırları ve aynı ceza fonksiyonunu (Denklem 4) kullanır; akış Şekil 1'de gösterilmiştir.

![Optimizasyon ve yeniden analiz akışı. Kesikli çerçevenin içinde her fonksiyon değerlendirmesi (FD) bir tasarım vektörünü çözer, çerçeveyi yazarların üç boyutlu çubuk-elemanlı sonlu eleman (SE) çözücüsüyle analiz eder, tüm elemanları tasarlar, maliyeti ve kısıt cezasını $F_p$ (Denk. 4) hesaplar ve arama algoritmasına döndürür; ETABS döngü içinde çağrılmaz. Örneklerin ETABS modelleri Open Application Programming Interface (OAPI) ile bir kez kurulur ve SE çözücüsü tarafından okunur. Ön tasarım başlangıcı yalnız Örnek 3'te kullanılır. Optimizasyondan sonra seçilen tasarımlar ETABS-OAPI ile yeniden analiz edilir ve tasarım kapasite oranları ETABS'ten okunur. Şema program aracılığıyla (Python/matplotlib) çizilmiştir; betik yapay zekâ desteğiyle (Claude Code, Anthropic) yazılmıştır.](figures/Fig01_workflow_TR.png)

### 2.3.2 Optimizasyon algoritmaları

Üç meta-sezgisel algoritma kullanılır: yapay arı kolonisi (YAKO), biyocoğrafya tabanlı optimizasyon (BTO) ve ağaç-tohum algoritması (ATO). Algoritmalar (Karaboga, 2005; Karaboga & Başturk, 2007; Simon, 2008; Kiran, 2015) tam sayı tasarım vektörleri üzerinde yeniden yazılmıştır; parametreleri Çizelge 3'te verilmiştir. Üç algoritma farklı karakterde bağımsız aramalardır; sonuçlarının aralığı raporlanır, yakınsama, oturma veya optimumluk iddiası yapılmaz. Algoritmaların akışı Şekil 2'de gösterilmiştir.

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

Kısıt kümesi Çizelge 6'da verilmiştir; sehim kısıtı ACI Tablo 24.2.2'nin $\ell/480$ sınırıdır ve ACI 6.4.2 desenli hareketli yük ile kiriş grubu başına en küçük $I_e/I_g$ zarfı altında hesaplanır. Sonraki sehim $\delta_{sonra} = \xi\,\delta_D + \delta_L$ ($\xi = 2{,}0$, $\delta_L = \delta_{D+L} - \delta_D$) ile bulunur; lifin sertliğe katkısı ihmal edilir. Sehim kısıtı, önceki kampanyaların sonuçları görüldükten sonraki bir kampanya aşamasında bağlayıcı hale getirilmiştir; kampanyalar 1-4 birlikte raporlanır ve önceki kampanyalar bu öncüle duyarlılık olarak verilir.

Lifli senaryoda lif tipi (tip 1, tip 2) ve dozajı (0, 20, 25, 30, 35, 40 kg/m³) kiriş grubu başına seçilir. C30 için üretici verisi bulunan dozlar tip 1'de 20-40, tip 2'de 25-35 kg/m³'tür; bu aralıkların dışına ekstrapolasyon yapılmaz. Ana senaryo dışındaki lif fiyatı senaryoları (ana senaryoda 90 TL/kg), sıfır fiyat senaryosu dahil, ek materyalde verilmiştir. Lif etkisi ayrıca kesit sabitken, lifsiz en iyi çözümlerde kiriş gruplarına sırayla lif uygulanıp kalem bazında beton, boyuna donatı, etriye, kalıp ve lif maliyetinin değişimi hesaplanarak raporlanır.

### 2.4.2 Örnek 2: üç boyutlu, iki katlı, 42 elemanlı çerçeve

Örnek 2, Negrin ve Chagoyén (2022) çalışmasının üç boyutlu çerçevesinin geometrisini, yük büyüklüklerini, kesit aralığını ve grup yapısını kullanır. Kat yüksekliği 3,5 m (toplam 7 m), x yönünde 2 açıklık × 6 m, y yönünde 2 açıklık × 5 m'dir; 9 kolon/kat ve 24 kirişle 42 eleman bulunur (Şekil 4). Mesnetler temel seviyesinde ankastre varsayılır. Yük yolu, rüzgâr uygulaması ve servis kombinasyonları bu çalışmada tanımlanmıştır. Bu örneğin optimizasyonu henüz koşulmamış bir kampanyaya bağlıdır (Bölüm 3.3).

![Örnek 2: 42 elemanlı (18 kolon, 24 kiriş), üç boyutlu, iki katlı çerçeve (x yönünde 6,0 m'lik iki, y yönünde 5,0 m'lik iki açıklık; kat yüksekliği 3,5 m; ankastre mesnetler). (a) Eğik görünüş; (b) plan, iki katta aynıdır. Kiriş grupları: B1 (x yönü, 6 m, 12 eleman) ve B2 (y yönü, 5 m, 12 eleman). Kolon grupları: C1 iç (2 eleman), C2 kenar (8) ve C3 köşe (8); iki katta aynı grup. Şema program aracılığıyla (Python/matplotlib) çizilmiştir; betik yapay zekâ desteğiyle (Claude Code, Anthropic) yazılmıştır.](figures/Fig04_example2_TR.png)

Yükler Negrin ve Chagoyén (2022, Tablo 1)'den alınır: ölü yük kat ve çatıda 4,80 ve 5,43 kN/m²; hareketli yük 4,00 ve 0,80 kN/m²; rüzgâr basıncı 0-5 m için 0,92 kN/m² ve 7 m için 1,01 kN/m². Yerçekimi yükü, iki yönlü paylaşımla alanı koruyacak biçimde kirişlere trapez (6 m kiriş) ve üçgen (5 m kiriş) yük olarak aktarılır; döşeme nesnesi tanımlanmaz. Rüzgâr, kat yüksekliği payına göre kat kuvvetine çevrilir ve +x ile +y yönünde uygulanır (x yönü 49,88 kN, y yönü 59,85 kN toplam); rijit diyafram ve altı serbestlik derecesi etkindir. Tasarım birleşimleri Negrin ve Chagoyén'in $1{,}2D + 1{,}6L$; $1{,}2D + 0{,}8W$; $1{,}2D + 1{,}4W + 0{,}5L$ ve $0{,}9D + 1{,}4W$ birleşimleridir. Rüzgâr katsayıları ACI 318-14 Tablo 5.3.1'dekilerden farklıdır; rüzgâr katsayılarının ACI biçimine göre değişen varyantı koşturulmamıştır ve kampanya yürütülürse duyarlılık analizi olarak planlanmıştır.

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

Düşey yükler Türk standartlarından türetilmiştir. Konut döşemesi hareketli yükü 2,0 kN/m²'dir (TS 498:2021 Çizelge 6; TSE, 2021) ve hareketli yük azaltması uygulanmaz. Çatıda kar yükü kar bölgesi 1 ve 0-200 m rakım için 0,75 kN/m²'dir, şekil katsayısı $\mu = 1$ alınmıştır. Betonarme birim hacim ağırlığı 25 kN/m³'tür; döşeme kalınlığı 150 mm'dir. Normal kat ek ölü yükü 3,12 kN/m²'dir (şap, zemin kaplaması, tavan sıvası ve iç bölme duvarının toplamı); dış duvar kirişlerde 5,6 kN/m çizgisel yük olarak uygulanır. Ölü yük için ±%20 duyarlılık analizi bu çalışmada yapılmamıştır; nihai tasarımlar için planlanmıştır. Çatı ek ölü yükü (eğim ve koruma şapı, yalıtım ve tavan sıvası) 2,5 kN/m² varsayılmıştır; bu değerin ardındaki tabaka kalınlıkları için kaynak girilmemiştir, varsayımdır ve tabaka çizelgesi ek materyalde verilmiştir (Çizelge S3). Optimizasyon modeli yükleri kirişlere çizgisel olarak aktarır; ETABS modelinde alan yükü, membran döşeme ve rijit diyafram kullanılır ve iki modelin toplam kat ağırlığı eşitlenir (V3-G kapısı, Ek Çizelge S1).

Örnek 3 için kısıt kümesi Çizelge 2'de, kapasite tasarımı zinciri Bölüm 2.2'de verilmiştir. Seçilmiş tasarımlar ETABS'te yeniden analiz edilir; seçim kuralı, veriler görüldükten sonra tanımlanmıştır ve yeniden analiz prosedürü ile birlikte ek materyalde verilmiştir.
