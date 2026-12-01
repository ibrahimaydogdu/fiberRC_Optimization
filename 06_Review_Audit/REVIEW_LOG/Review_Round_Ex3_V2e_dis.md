# Review Round Ö3 V2e: Bağımsız dış hakem raporu (2026-11-23)

**Rol:** Structures dış hakemi (betonarme/ACI 318, ETABS çapraz doğrulama, optimizasyon). Okunan: V2E_REPORT, V2E_TABLES, V2D_ERRATA, N2_PLAN, PCR-Ö3-T2 taslağı, Review_Round_Ex3_V2d_dis. ETABS çalıştırılmadı, ham CSV açılmadı; yalnız rapor tablolarındaki sayılar ve kendi aritmetiğim kullanıldı. Etiketler: ETABS-DOĞRUDAN / HESAP / ÇIKARIM (benim) / AÇIK.

## 0. Hüküm

- **Tanı (teşhis) turu: KABUL.** V2d'nin üç açık sorusundan ikisi (B2, CD2) mekanizma düzeyinde kapandı; kesme formülünün ETABS Av/s'ini ≤ 1,3e-5 hatayla yeniden üretmesi güçlü, bağımsız bir sonuç. Errata (16 madde) dürüst ve yeterli. Küçük düzeltme: aşağıda §P75'teki doğrusallık gözlemi rapora eklenmeli.
- **"Doğrulama" çıkarımı: hâlâ BÜYÜK REVİZYON.** P75 AÇIK, T2 kararları verilmedi, n1/mid ayar için kullanıldı, N2 koşulmadı, lifli kesit ETABS'te yok. Bu turdan "doğrulandı" sonucu çıkmaz; raporun kendisi de böyle diyor, katılıyorum.

## 1. Önem sıralı riskler

1. **P75 mekanizması AÇIK (en yüksek).** Program ETABS varsayılanında alt yüzde ≤ %34 eksik; neden bilinmiyor. Bilinmeyen bir mekanizmaya karşı "max" kuralı yalnız bir telafi.
2. **Kural-zinciri kayması.** V2e üç yeni program/ETABS fark kaynağı buldu (δns muafiyeti, Vu kesiti, kesme sabitleri) ve her biri için "program ACI'de mi kalsın, ETABS'e mi hizalansın" kararı bekliyor. N2'den önce karar verilmezse N2 bir sonraki değişiklikte yanar (N2 planı bunu zaten söylüyor).
3. **Kapatılmamış kalıntı.** Muafiyetsiz varyantta kritik satırda program/ETABS 1,051–1,065 (program daha yüksek D/C), minimum 0,977: iki zıt işaretli farkın birbirini götürmesi mümkün. "CD2 çözüldü" denemez; "δns farkı ölçüldü, kalan açık" denir.
4. **Ayar verisi kirlenmesi.** n1 V2d'de, V2e'de mid + n1 teşhis için kullanıldı; ikisi de hold-out değil. Doğru kabul edilmiş (N2'nin gerekçesi); makalede n1–n9 hiçbir yerde "bağımsız doğrulama" diye geçmez.
5. **Lifli kesit ETABS'te yok** (makalenin asıl iddiası SFRC): ETABS-kimlik sonucu yalnız lifsiz kapasiteye ait.
6. **ETABS'in iç davranışına dair bilgi AÇIK kalemleri** (PatLLF, kapasite tarafı farkı) ETABS sürümüne bağlı; 22.6.0.4035 dışında genellenemez.

## 2. Sorulara yanıtlar

### (1) ph/8 etriye kuralı: açık kalsın
- ACI 318M-14 9.7.6.3.3 burulma etriye aralığını ≤ ph/8 ve 300 mm ile sınırlar; zorunlu. ETABS'te uygulanmaması programı ETABS'ten daha katı yapar, ama bu bir hata değil, ETABS'in sınırlaması. Kapalı varyant ACI'den uzaklaştırır: **açık kalsın** (PCR taslağındaki öneriye katılıyorum).
- ph/8 yalnız seçilen aralığı/maliyeti etkiler, Av/s kapısını etkilemez; bu V2e'de bit-bit gösterildi (açık = T1 20/20). Yani karşılaştırma kapılarını bulandırmıyor; "ETABS ile aynı tasarım" cümlesini ise bulandırır, o cümle zaten yasak.
- Makalede: "ph/8 ACI gereği; ETABS karşılaştırmasında yok; maliyet payı ayrı satır (mid %25, n6/n7/n9 %37 burulma artışının)". Kapalı varyant yalnız ek materyal duyarlılığı.
- Bir not: maliyet payı yüksek (burulma artışının üçte biri). Optimizasyon yüzeyindeki süreksizliği (eşik + ph/8 basamağı) kampanya kısa paragrafında anın.

### (2) Narinlik muafiyeti (δns): ACI'de kalsın, ama hizalı tanı varyantı ayrıca koşulsun
- ACI 6.2.5/6.6.4.5 non-sway kolonda kℓu/r ≤ 34 + 12(M1/M2) (≤ 40) iken narinlik ihmal edilir; programın uygulaması ACI'ye uygun. ETABS'in muafiyetsiz δns'i (ETABS-DOĞRUDAN + HESAP, 1,0604 elle yeniden üretildi) **daha muhafazakâr**; ETABS'in reddettiği bir kolon ACI ihlali değildir.
- Programı ETABS'e hizalamak (kalıcı) tasarım uzayını gereksiz daraltır (optimum maliyet artar, ACI'ye göre) ve "ACI'ye göre optimizasyon" iddiasını zayıflatır. **Kalıcı hizalama önermem.**
- Ama kimlik testinin keskinliği için `NoNonSwayExemption` bayrağı **aynı DLL'de, varsayılan kapalı** olmalı; V5 kapıları iki sütunla (ACI varsayılan, ETABS-hizalı) raporlanır. Bayrak açıkken kalan 0,977 farkı gerçek artıktır; ACI varsayılanında kalan fark "bilinen sebepli" sayılır. Aynı DLL ile iki mod, SHA tek, N2 tek koşu.
- Makale: "Program ACI 6.2.5 muafiyetini uygular; ETABS uygulamaz; ETABS D/C'si bu kolonlarda programdan %5'e kadar yüksek olabilir. Nihai tasarımlar ETABS D/C ≤ 1 kapısından geçirilir." Muafiyet kullanılan optimumda ETABS D/C > 1 çıkarsa bu bir bulgudur, saklanmaz.
- Dikkat (§1.3): muafiyetsiz kritik satırda program ETABS'ten %5–6,5 yüksek: kapasite tarafında (φ geçişi, çubuk düzeni, Pn/Mn eğrisi) ayrı bir fark var. Bunu "AÇIK" bırakmayın; tek kolon, tek kombinasyon, P–M noktası ara değerleri (V2d'de önerdiğim test) bir sonraki küçük işte yapılsın.

### (3) Vu kesiti
- ACI 318M-14 9.4.3.2: kritik kesit mesnet yüzünden d uzaklığındadır, koşullarla: (a) mesnet reaksiyonu kesme doğrultusunda basınç yaratır, (b) yük kiriş üst yüzüne veya yakınına uygulanır, (c) yüz ile d arasında tekil yük yoktur. Gravite ve rüzgâr altında kolon-kiriş çerçevesinde koşullar genelde sağlanır (kolon basınç mesnedi; program `DemandAtD` kullanıyor). ETABS uç istasyon (yüz) kullanır: daha muhafazakâr (%2,6 örnek).
- ACI'den ödün vermeden: **program d'de kalsın (ACI izinli), ama `ShearAtFace` bayrağı aynı DLL'de varsayılan kapalı olarak bulunsun**; kapı tablosunda "ACI-varsayılan" ve "ETABS-hizalı (yüz, ETABS sabitleri)" iki sütun. Bu, B2'nin üç kaynağını (sabitler %3,4–7,4; Vu(d) %2,6; d'nin kendisi 0) ayrı gösterir ve "program ETABS'ten %9 düşük olabilir" ÇIKARIMINI sayı yapar.
- Uyarı: Vu(d) hesabında grup zarfı hangi kombinasyondan ve yayılı yük azaltmasıyla alınıyor, tek satırda kayıtlı olmalı; 9.4.3.2 koşulu (c) sağlanmayan kirişlerde (ör. tekil kolon yükü/mesnet yakını yük yok ama olası) otomatik kontrol (koşulu doğrulayan bayrak) gerekir. Burulma için de ACI 9.4.4.1 d'de izin verir; program Tu'yu zarfta yüzden alıyorsa muhafazakâr, açıkça yazılsın.
- Sabitler: Vc 0,17 (ACI SI yuvarlaması) vs ETABS 0,1661 (2√f'c psi'nin tam dönüşümü) ve fyt: ACI 20.2.2.4 SI'da 420 MPa'a izin verir; ETABS 60 ksi = 413,685 kullanır. Program ACI SI değerlerini kullanıyor: doğru. **ETABS sabiti programa konmaz**; ETABS tarafı muhafazakâr ve bu fark sayısal olarak (%3,4–7,4) açıklandı. Bu, B2'yi "program hatası" olmaktan çıkarır; "ETABS'in Av/s'i ACI SI'dan %2–7 büyük, nedeni ETABS sabitleri" cümlesi ETABS-DOĞRUDAN + HESAP ile kurulabilir.

### (4) Desen kümesi
- **Tüm-desen 2^8'i varsayılan yapmayın.** ACI 6.4.2 (açık + alternatif açıklıklar; mesnet için bitişik açıklıklar) ve 6.4.1 (yalnız ilgili kat) izinli kümelerdir; 2^8 ACI'nin istediğinden fazlası, FEM'de 11× uzun, T kümesini (n7: 4 → 8 kiriş) süreksiz büyütür ve kampanya yüzeyini bozar. V2d'de önerdiğim "2^8 doğrudan FEM'de" tavsiyemi geri alıyorum: V2e'nin ALL ≈ F642(df) bulgusu (0,963–0,970 aynı) 2^8'in ACI 6.4.2 ailesine göre eğilmede ek bir şey katmadığını gösteriyor.
- **Ekleyin:** F642 ailesinin **dd** (diğer kat yüksüz, 6.4.1) varyantı; M3(+) %0,7–1,6 açığını kapatır, ucuzdur ve ACI'nin ilk seçeneğidir. Program zarfı = df ∪ dd.
- 2^8: ek materyalde üst sınır duyarlılığı (As ≤ %3,5–3,9; T n7 etkisi) olarak kalsın; "program ACI 6.4.2 ailesini kapsar" cümlesi panel-açıklık eşlemesi benim/sizin YORUMUNUZ olduğundan "kapsar (FEM karşılaştırması; eşleme yorumu)" etiketi taşır.
- **Burulma:** ACI burulma deseni tanımlamaz; T/ALL = 0,58–0,67 ACI-eşdeğerliği iddiası için bir sınır değil, duyarlılık. Burulma kümesi "ETABS ile aynı kombinasyonlar" diye tanımlanır. n7'de eşiğe (1,010) yakınlık: kampanya burulma eşiği sürekli değil, optimumun n7 gibi eşik yakını çıkması durumunda ek raporlama.
- ETABS tarafında 256 kombinasyon tanımlamak gereksiz; kapı "program ≥ ETABS" biçimindeyse mevcut 23 kombinasyon yeterli.

### (5) P75 ve max(program, ETABS)
- **Gözlemim (ÇIKARIM; V2E_TABLES §A'dan, ETABS'te sınanmadı; rapora eklensin):** alt yüz As, PatLLF'in 0,5 → 0,75 → 1,0 değerlerinde yaklaşık **doğrusal** (G01 E21: 750,8 → 970,4 → 1200,2; farklar 219,6 / 229,8; G01 E27: 501,0 → 651,7 → 809,3; G02 E21: 540,2 → 644,5 → 750,8). Bu doğruyu geriye uzatıp temel değerle (P00) kestirince **kesişim PatLLF ≈ 0,37–0,44** çıkıyor (G01 E21 ≈ 0,44; G02 E21 ≈ 0,37; G01 E27 ≈ 0,42), yani raporun gözlediği "0,4 etkisiz, 0,5 etkili" eşiğiyle uyumlu. Bu, ETABS'in tasarımda `max(kullanıcı kombinasyonları, PatLLF ile ölçeklenen içsel bir desen kombinasyonu)` kullandığı hipotezini güçlendirir (içsel kombinasyon API'de görünmez; kullanıcı dışı kombinasyon sayısı 0 ölçümüyle çelişmez). Bunun G05/G11 E21'de hiç etkisiz olması (kirişi yükleyen canlı yük deseni yok) da uyumlu. Bu bir hipotezdir; "çift sayım" demeyin.
- **En küçük test (FEM-only, ETABS gerekmez):** G01 E21 için açıklık ortası M+ değerini 1,2D + 1,6L(açıklık) + p·1,6L biçiminde (p = 0,5; 0,75; 1,0) kurup As'a çevirin; ETABS sayılarıyla (750,8; 970,4; 1200,2) karşılaştırın. Uyum çıkarsa mekanizma "ETABS'in 1,6L üzerine ek p·1,6L yüklemesi" olarak yazılabilir (ya da çıkmazsa hipotez düşer). Bir ETABS koşusu (PatLLF = 0,44 ve 0,45 gibi ince tarama) kesişimi doğrular.
- **max(program, ETABS) kuralı makul, ama şu sınırlarla:** (i) bu bir *raporlama/telafi kuralıdır*, optimizasyonun içinde değildir; "optimum" değil "ETABS ile telafi edilmiş maliyet" denir; (ii) iki maliyet yan yana verilir: program maliyeti, max-maliyet, fark %; (iii) max grup düzeyinde (grup içindeki en yüksek ETABS As) alınır ve yüz bazında (alt/üst/kesme/burulma) ayrı; (iv) çubuk düzeni ve minimumlar yeniden uygulanır, sonuç yeniden ETABS'e verilip D/C ≤ 1 doğrulanır; (v) PatLLF = 0 (P00) birincil, P75 eşlik: ikisi de her nihai tasarım için raporlanır.
- Makale cümlesi: "ETABS varsayılan desen yük faktörü (0,75) ile alt yüz donatı gereksinimi programınkini aştı (≤ %34); neden ETABS içinde tam çözülmedi; nihai tasarımlar ETABS donatısıyla maliyetlendirildi (+%X)." "ETABS yanlış" ya da "program yetersiz" denmez.
- ACI açısından: 6.4.3.3 %75 kuralı iki yönlü döşeme için; kiriş için 6.4.2. ETABS'in 0,75 faktörü hangi maddeyi taklit ediyor, V2e'de açıklanmamış; makalede "ETABS bu faktörü hangi ACI maddesine göre uygular" iddia edilmez.

### (6) N2 planı
- **Plan kendi başına sağlam** (sınıflar, tohumlar, kural gevşetmeme, elenenler tablosu, DLL/betik SHA). **5 tasarım istatistik değil kapsama**: kapı geçişi "kanıt değil, tutarlılık" sayılır; "5/5 geçti" denmez.
- Eksikler: (a) N2'de yalnız aranan değil kampanyanın gerçek optimumları (YAKO/BTO/ATO) da olmalı (pilot = V3 hold-out); N2 ayırıcı tasarım seti, V3 optimum tasarımları ayrı; (b) sınıf-D (kiriş D/C yüksek) ve sınıf-B (burulmalı, eşik yakını) iyi; ekleyin: **P75 öncelikli sınıf** (alt yüz iç aks kiriş ve iki sıra donatı) ve **kesme Av,min üstü baskın** sınıf (B2'nin keskin sınanması için; mid/n1'de zaten dolu satır); (c) kapı sayısına göre "boş geçiş" zaten yazılı: iyi.
- **Pilota ne zaman geçilir:** (i) IA şu üç bayrak kararını verir: `NoNonSwayExemption`, `ShearAtFace`, ph/8; hepsi **tek DLL, tek SHA**, varsayılanlar ACI; (ii) desen dd varyantı programa eklenir ve bit-bit regresyon (T2 ↔ yeni) geçer; (iii) P75 için ya mekanizma testi sonuçlanır ya da kapı "yalnız rapor + max-kuralı" olarak GATES_V5'e yazılır; (iv) `GATES_V5.md` + betik SHA; (v) ELENENLER yazılı. Bunlar bitmeden N2'yi koşmayın (bir sonraki değişiklik N2'yi yakar). Pilot = ≥ 3 gerçek optimum + N2 koşusu; ayrı sıra.
- N2'de kapıları (CD2 0,95 vb.) bayrak kapalı/açık iki sütunla önceden yazın; eşik gevşetilmez.

### (7) "Doğrulama" için kurulabilen / kurulamayan iddialar

**Kurulabilir (etiketli):**
- "ETABS kesme Av/s formülü yeniden üretildi (d = h − örtü; Vu uç istasyon; fyt = min(fy; 413,685); Vc = 0,1661√f'c b d; hata ≤ 1,3e-5)": ETABS-DOĞRUDAN + HESAP. B2'nin V2d'deki farkı bu sabit farklarıyla açıklanır (ACI SI yuvarlaması ve 420/413,685).
- "ETABS non-sway δns'i muafiyetsiz uygular; E17 için 1,0604 elle yeniden üretildi; muafiyetsiz FEM varyantı < 0,95 satırlarını (mid 14, n1 11) sıfırlar": ETABS-DOĞRUDAN + HESAP (FEM).
- "Program kombinasyon zarfı F642 (df) ailesini kapsar (FEM); dd varyantında M3(+) %0,7–1,6 açık": FEM, yorum etiketi ile.
- "ETABS PatLLF ≥ 0,5'te alt yüz As'ını artırır; PatLLF ≤ 0,4 etkisiz; adı konmuş kombinasyon yok": ETABS-DOĞRUDAN (n1).
- Kuvvet/burulma kimliği (V2d kurulabilirleri) geçerli.

**Kurulamaz:** "program ETABS ile doğrulandı"; "P75 mekanizması bilindi" (benim doğrusallık hipotezim dahil; test sonrası bile ETABS içsel davranışı API'den görülmez); "ETABS varsayılanı çift sayım/yanlış"; "CD2 çözüldü, kalan fark bilindi"; "program ACI 6.4.2/6.4.3.3'e eşdeğer"; "ph/8 ETABS ile aynı"; "lifli kesit ETABS ile doğrulandı"; "N2/V3 tasarım seti optimumu temsil eder"; "kurallar donduruldu". "Doğrulama" yalnız V3'te (gerçek optimumlar + N2) ETABS yeniden analizinden sonra ve yalnız **lifsiz kapasite** için, "kimlik testi / ETABS yeniden analizi" başlığıyla.

## 3. Net tavsiyeler (sıralı)

1. T2: ph/8 açık; `NoNonSwayExemption` ve `ShearAtFace` **aynı DLL'de varsayılan kapalı bayrak** (ACI varsayılan, ETABS-hizalı tanı modu); ETABS sabitleri programa konmaz.
2. Desen: dd varyantını ekleyin (F642 df ∪ dd); 2^8 yalnız ek materyal duyarlılığı.
3. P75: FEM-only doğrusallık/kesişim testi (yukarıda) + (isteğe bağlı) PatLLF 0,40–0,50 ince ETABS taraması; nihai tasarımda max-kuralı, iki maliyet yan yana; mekanizma çözülmüş denmez.
4. CD2 kalıntısı (muafiyetsiz 1,05–1,065 ve min 0,977): tek kolon tek kombinasyon P–M ara değerleri; çözülmeden "kapandı" denmez.
5. N2'ye iki sınıf ekleyin (P75-öncelikli iç aks/iki sıra; Av,min üstü kesme baskın) ve gerçek optimumları ayrı pilot olarak koşun; N2 yalnız yukarıdaki tek-DLL ve GATES_V5 SHA'ları kaydedildikten sonra.
6. Makalede "9/9" ve "36/36" sayıları, "doğrulandı", "ön kayıtlı" kullanılmaz; sınırlama bölümü: lifli yok, burulma lifsiz, P75 AÇIK, δns/Vu farkları ve ETABS sürüm bağımlılığı.

**Hükümler:** V2e tanı turu = **KABUL (küçük düzeltme: doğrusallık gözlemi ve CD2 kalıntısının "açık" etiketi)**; "doğrulama" çıkarımı = **BÜYÜK REVİZYON** (V3 hold-out + N2 sonrası yeniden bakılır).
