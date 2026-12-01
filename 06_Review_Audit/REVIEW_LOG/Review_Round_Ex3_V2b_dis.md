# Review Round Ö3 V2b: Bağımsız dış hakem raporu (2026-11-23)

**Rol:** Bağımsız dış hakem (yapısal mühendislik, betonarme çerçeve optimizasyonu, ETABS/OAPI doğrulama). İç Critic raporunu (`Review_Round_Ex3_V2b_ic.md`) ayrı bir değerlendirme olarak yazdım; burada aynı kanıtı (V2b rapor/tablolar, ham CSV, GATES_FROZEN, FE4_DIAG §11, Design3D.vb) bir hakem gözüyle okuyorum ve yer yer iç Critic'ten ayrışıyorum. ETABS çalıştırılmadı; ham CSV'ler yeniden okundu.

## 0. Hüküm

**KÜÇÜK-ORTA REVİZYON (V2b için), BÜYÜK REVİZYON (V2b'den "doğrulama" çıkarımı yapılırsa).** Tur iyi yapılandırılmış, negatif sonuçlarını saklamıyor ve kapsamını doğru adlandırıyor (kimlik/uygulama testi). Güçlü yanı: kuvvetler, kombinasyonlar ve P-Δ büyütmesi ETABS'le neredeyse birebir. Zayıf yanı: **kiriş alt-yüz gerekli donatısı güvensiz yönde ve açıklanamamış**; bu kapanmadan "ETABS'le doğrulanmış optimum" cümlesi kurulamaz. Dondurma bütünlüğü konusunda mühendislik açısından kabul edilebilir, yayın açısından zayıf kanıt (aşağıda).

## 1. Soru 1: 21 KALDI

**Hakem okuması.** Kapıları üç sınıfa ayırıyorum:

1. **Ölçek/ağırlık sorunu olan, güvenliği belirlemeyen (CD2).** İhlal satırlarının tamamı ETABS D/C 0,20–0,49'da ve iki kolonda (E11/E17; ort'ta E4). Yapısal olarak bu D/C düzeyinde %6'lık fark kapasite marjını (%50–80 boş) etkilemez; kritik D/C'de program ETABS'e eşit veya daha yüksektir (CD3). Bu kapı mühendislik açısından "güvensiz yönde" olsa da pratikte zararsız; makalede tek cümlelik sınırlama yeter. Ben bunu kampanya engeli saymam.
2. **Tasarım-anlamlı ve güvensiz (B1/B1b, mid/ort/big).** Programın gerekli alt donatısı ETABS'ten %20–50 düşük (oran 0,50, 0,75, 0,80), sağlanan alt donatı ETABS'in istediğinden %30 az (1,30; 1,34). Kiriş açıklık donatısı betonarmede asıl maliyet kalemlerinden biridir; maliyet minimizasyonu bu farktan **sistematik** biçimde yararlanır. Bu, "kampanya öncesi kapatılmalı" sınıfıdır.
3. **Kapı tanım/uygulanabilirlik sorunu (min'in B1/B1b/B2'si).** `min` tasarımı programın kendi çıktısına göre uygun değil (kolon D/C 1,53; BG1/BG2 üst yüz `Infinity`). Bu tasarımda ETABS ile program farklı rejimlerde: program tek sıra donatılı çekme kontrollü kesit sınırını aşınca "uygulanamaz" der, ETABS basınç donatısı ekleyerek sonlu As verir. 683 960 oranı bir sentinel (1e9/1 462), 3,64 ise ETABS'in basınç donatısı dahil toplam talebi; ikisi de "program eksik donatı veriyor" bulgusu değildir. Ben bu üç kapı satırını V2b'nin **tasarımsal hatası** sayıyorum: referans noktası olarak uygun olmayan tasarım seçilmiş. Bunun kendisi bir bulgu: kutu tabanı bir kimlik testi için yanlış örnek; mid/ort/big yeterliydi.

**Program hatası / ETABS farkı / yön.**
- Program hatası olduğu **kanıtlanmadı** (V2a FE4st ≤ %0,09 geçtiği için moment değerleri ETABS ile aynı). Bu çok önemli bir eleme: fark **momentten sonra** (kesit tasarımı, d, φ, As formülü, tasarım momentinin seçimi) ya da ETABS'in tasarım momentini kendi zarfından/istasyonundan almasından geliyor.
- Üst yüzde program/ETABS = 1,000 (tüm tasarımlar) olması, φ, fy, f'c, β1, min-As ve d kodlamasının ortak bir hatasını güçlü biçimde zayıflatır. Alt yüze özgü olması dikkat çekici: pozitif moment ve desenli canlı yük. Hakem olarak en olası aday: **ETABS tasarım zarfında açıklık pozitif momentine desen yüklemeyi kendi `PatLLF`(desen çarpanı, tablo okumasında 0,75) ve kendi pattern kombinasyon mantığıyla uygulaması** ya da kirişin **kolon yüzünde** (rijit uç yok) tasarlanmasıyla farklı istasyon seçimi. İkisi de ÇIKARIM; tanıya muhtaç. Dikkat: ETABS tercihleri arasında `PatLLF = 0,75` var (günlükte PREF 17 = 1, tablo "PatLLF 0.75"): ETABS'in desen yük faktörü ve bizim kombinasyonlar çift sayım yaratabilir (ETABS kombinasyonlarımızı zaten desen olarak içeriyor; PatLLF yalnız ETABS'in kendi otomatik desen kombinasyonlarına uygulanır, bizim elle tanımlı kombinasyonlarda etkisiz olmalı; doğrulanmadı). Bunu tanı listesine koyuyorum.
- Gözlem: ETABS alt gerekli As'ı (ör. mid E27 777,0) 23 kombinasyonun en az 19'unda **aynı** kalıyor, üst yüz değişiyor. Bu, alt değerin kombinasyona özgü olmadığını, ETABS'in tablosunun zarf/pattern-sonrası bir satır olarak döndüğünü düşündürür. Eğer öyleyse, bizim "kombinasyon × kiriş" eşlememizde ETABS zarfına ait alt değeri her kombinasyona yazmış olabiliriz; zarf karşılaştırması bu nedenle yine doğru olur (max/max), ama bu durumda programın **zarfına dahil olmayan bir pattern** (ETABS'in kendi `Auto-pattern`) ETABS tarafında zarfa girmiş olabilir. Doğrulama: ETABS'in "Design Combinations" listesinde yalnız G## adlarının bulunduğunun okunması (COMBO-DEF bunu 23 = 23 ile kanıtladı; yani ETABS'te fazladan kombinasyon yok). Bu olasılığı kısmen zayıflatıyor.

**Güvensiz yön:** CD2 (küçük), B1/B1b (büyük), B2 mid/ort (%2–6, küçük). Güvenli yön: min B2 4,73 (program Av,min uygular, ETABS uygulamaz; ACI 318-14 9.6.3.1 Vu ≤ 0,5φVc'de min yok; program hükmü muhafazakâr), CD3'ün negatif değerleri, B2b.

**Kampanya öncesi mi, makalede sınırlama mı?** B1/B1b: kampanya öncesi tanı + gerekirse düzeltme. CD2, B2: sınırlama. min'in B grubu: kapı tanım hatası olarak kayda geç, düzeltme gerekmez.

**B1 min sentinel ve B1b %30–34:** sentinel gerçek bir oran değil (yukarıda); %30–34 gerçek aritmetik (mid 777,0/595,6 = 1,3045; ort 748,7/560,7 = 1,335) ve uygun tasarımlarda, yani anlamlı. Ancak B1b'nin B1'in doğrudan sonucu olduğunu belirtmek gerekir (grup As'ı = grup içi program maksimumu); bağımsız ikinci bulgu sayılmamalı.

## 2. Soru 2: CD2 14 → 26 ve SDC/çerçeve tipi karışması

- 14 → 26 artışı eşik artefaktıdır: ETABS D/C'si SDC = D'de en çok %1,3 değişiyor, oran 0,939 → 0,937. 0,95 eşiğine yakın yığılmış satırlar eşiği geçiyor. Bu, kapı tasarımının zayıflığıdır (bir sürekli değişkene sert eşik, ihlal sayımı da bilgi taşımaz). Rapordaki "belirgin artış" sözü yanıltıcı.
- SDC ile çerçeve tipi karışıyor: `mid` 132 overwrite, `mid_sdcD` 72; fark 60 overwrite, yani çerçeve tipi / Ds atamaları SDC = D koşusunda yapılmadı. Fark "SDC etkisi" diye okunamaz. Ayrıştırmak için 2×2 gerekir (BİLGİ düzeyi, ek materyal).
- Mühendislik beklentisi: ACI 318-14'te SDC D, kolonda Φ'yi (kesme 0,60, birleşim 0,85) ve Bölüm 18 kapasite kontrollerini devreye alır; P-M-M D/C'si ise Bölüm 22 Φ'leri ile hesaplandığından SDC'den çok az etkilenir. %0,2'lik değişim bu beklentiyle tutarlı. Yani SDC = A tercihinin kolon D/C sonucuna etkisi küçük; ancak kesme ve birleşim kontrolleri (Bölüm 18) okunamadı ve zaten Ö3 kapsamı dışı.

## 3. Soru 3: J-fix FE4 nedensellik iddiası

Kanıt zinciri sağlam: (i) tek kiriş kapalı form %0,00000 (yük atama elendi), (ii) J değiştiricisi ile farklar 1e-2 → 1e-7, (iii) J farkı ölçülmüş (%0,037–0,69). Bu, bir **müdahale deneyi**dir ve "ÇIKARIM" etiketi gereğinden mütevazı; "mid ve min'de FE4 marjının nedeni J farkıdır" demek meşru. Sınırlar: big/ort denenmedi (ort için açıklama desteksiz), J'nin hangi tarafın doğru olduğu bilinmiyor.

**Mühendislik yorumu:** Roark yaklaşımı dikdörtgen kesitte %0,04–0,7 sapma verir; ETABS yaklaşık J'ye sahiptir. Burulma bu çerçevede dengelenme (equilibrium) burulması değil uyumluluk burulması olduğundan tasarım üzerindeki etkisi kuvvetlerin binde birleri düzeyindedir. **Ö3 koduna uygulama:** tasarım sonuçlarına etkisi ihmal edilebilir, ama bilinen bir model farkını kampanyaya taşımak gereksiz; pilot öncesi, tek bir DLL revizyonunda ve yeni kimlikle (donmuş kapı eşiği 0,1 % **aynı kalır**, sonuç eski GEÇTİ'lerin yerine geçmez, ileriye dönük) düzeltilmesini öneririm. Doğru düzeltme FEM'in J formülünü ETABS'in yaklaşımıyla örtüşen daha doğru bir seriye çekmektir; ETABS'e değiştirici atmak V3'te kimliği yapaylaştırır. Alternatif: değiştirme, farkı "bilinen model farkı (≤ %0,09 FE4)" olarak beyan et. Hakem olarak ikisini de kabul ederim, tek koşul pilot sonrası DLL'nin değişmemesi.

## 4. Soru 4: GATES_FROZEN.md SHA uyuşmazlığı

**Kanıt değerlendirmesi:**
- Güncel SHA `fa3d1d2f…`; V2a koşusu sonrası kayıt (TOOL_SHA256, 23:25:51) `6ddba60b…` (EK'siz sürüm). Ajanların yazdığı `104234048fc5…` hiçbir kayıtta yok; dosyanın mantıklı önek varyantlarından da üretilemiyor. En olası açıklama: istemdeki hash'in yanlış aktarılması ya da hiç belgelenmemiş bir ara durumun hash'i. **Hangisi olduğu BİLİNMİYOR**; dosyanın 23:49'dan beri değişmediği mtime ve hash kararlılığıyla görülüyor.
- EK-2'nin V2b öncesi yazıldığı yönünde sıralama kanıtı: dosya mtime 23:49:14 < ilk V2b çıktısı 23:54:49 ve prefs probe 23:37 < 23:49. **Ancak** bu yalnız yerel dosya sistemi zaman damgasıdır; koşu öncesi `fa3d1d2f…` hash'i hiçbir günlüğe yazılmamıştır; V2b günlükleri DLL ve exe SHA'sını taşır, kapı dosyasının SHA'sını taşımaz. V2a'nın orijinal (6ddb…) baytları korunmamış; "V2a eşikleri değişmedi" iddiasını bağımsız olarak doğrulayamıyorum. Dondurulan metindeki "aşağıdaki C-9 notları" göndermesi dosyada karşılıksız; ya baştan V2A_REPORT'a gönderme idi ya da bölüm silindi; ikincisi pre-EK bölümünün değiştiği anlamına gelir. Dosya sistemi ayırt edemiyor.
- Yazan ve koşan aynı ajan (dosyada da belirtilmiş) ve kapı dosyası salt-eklemeli değil, yerinde genişletilmiş.

**Hakem hükmü:** Mühendislik açısından (sonuç bozulmuş mu?) bir bulgu yok: kapı eşikleri EK-2'de makul, sonuçlar eşiği oynatmadan raporlanmış ve KALDI'lar KALDI yazılmış (bu, sonuçları kendine yontan bir sürecin davranışı değil). Yayın açısından (önceden kayıt iddiası): **zayıf**. Dondurma bütünlüğü sorunudur, ama "ihlal" değil "kanıtlanamaz" sınıfındadır. Makalede bu kapılar "pre-registered" diye sunulmamalı. Dış bir okuyucu, değiştirilebilir yerel dosya ve zaman damgası temelli bir dondurmayı ciddiye almaz; bu yüzden **Ö3 kampanya kural dondurmasında** (WP-0) git commit (Gemini) ve araç SHA'ları dışarıdan zaman damgalı olmalıdır. V2b için "hukuki" bir düzeltme yok; yapılabilecek olan, açık beyan ve bundan sonraki kapıların sürümlü olmasıdır.

## 5. Soru 5: Pilot öncesi yeterlilik, dondurma için eksikler, yasak iddialar

**Pilot öncesi yeterli mi?** Kısmen. Yeterli olanlar: kuvvet/kombinasyon aktarımı, P-Δ, kolon CD1/CD3. Eksik: B1/B1b tanısı (zorunlu).

**Kural dondurma için eksikler:**
1. B1/B1b sonucu (program düzeltmesi veya tanım farkı belgesi) ve buna bağlı V3 raporlama kuralı: kampanya optimumları ETABS'te alt donatıyı %30 yetersiz bulabilir; V3'te bu durumda "ETABS As'ına göre yeniden maliyet" mi yoksa tasarımı reddetme mi kuralı önceden yazılmalı.
2. Min/uygun olmayan tasarımın kapı referansı olmaması; uygun tasarımlarla (mid-benzeri, birden çok) tekrar. En az 4 uygun tasarım ve lifli kesitler için **ETABS'te bulunmayan** lif katkısı ayrı beyan edilmeli.
3. CD2 için ağırlıklı yeni kapı (CD2b) ve sürekli (eşiksiz) özet istatistikleri (ör. D/C farkı dağılımı). Kapılar sonuç görülmeden önce yazılmalı.
4. Kolon muhafazakârlığının (big W: ETABS 0,34 ↔ program 0,49) nedeni: maliyet optimizasyonunda büyük kolon seçimine yol açar; makalede yalnız "muhafazakâr" değil, kaç %'ye kadar olduğu ve optimumdaki etkisi (ör. V3 D/C ETABS ≈ 0,3x) açıkça beyan edilmeli.
5. DS: min'de marj 0,0154/0,02; V3 optimumlarında yeniden okunmalı.
6. Dondurma kaydı: sürümlü dosya + git commit (Gemini); koşu günlüğünde kapı dosyası SHA'sı.

**Yasak iddialar:** "ETABS ile doğrulandı/bağımsız doğrulama"; "kirişler ETABS'e göre güvenli"; "FEM-ETABS uyumu sağlandı" (genel); "SDC etkisizdir" (karışık, tek tasarım); "J nedeniyle FE4 marjı" big/ort için; "Bölüm 18 etkisizdir"; "program ETABS'ten daima muhafazakâr" (B1 güvensiz); min tasarımı üzerinden herhangi bir donatı yeterlilik iddiası; "kapılar önceden kaydedildi (pre-registered)"; herhangi bir V2b sayısının makale bulgusu olarak kullanımı. Kabul edilebilir cümle örneği: "Kombinasyon kuvvetleri, taban reaksiyonları ve P-Δ büyütmesi ETABS 22.6.0 ile %0,02'ye (kuvvet) ve 0,016'ya (büyütme) kadar örtüştü; kiriş açıklık donatısında ETABS gerekli donatısı programınkinden %30'a kadar yüksek çıktı, bu fark çözülmedi/çözüldü."

## 6. İç Critic ile ayrışma / uyum

- Uyum: B1/B1b kampanya öncesi zorunlu; CD2 sınırlama; min sentinel kapı hatası; J düzeltmesi tek DLL revizyonunda yeni kimlikle; SHA sorunu kanıtlanamaz-zayıflık sınıfı.
- Ayrışma: dış hakem olarak **min tasarımının referans seçimi hatasını** V2b'nin metodolojik kusuru sayıyorum (iç Critic bunu kapı tanım hatası olarak yazdı; ikimiz aynı yöne bakıyoruz ama ben tasarım seçimini de eleştiriyorum); ayrıca ETABS `PatLLF` ve desen mantığını B1 tanı listesine koyuyorum (iç Critic'te yok).
- Hakemin uyarısı: B1'in nedenini yalnız ETABS Mu okuması ile ayırmak yetmeyebilir; ETABS'in tasarım istasyonlarını (kolon yüzünden kayık mı, rijit uç) da loglamak gerekir.

## 7. Öneri özeti

1. Pilot öncesi B1/B1b tanısı (ETABS tasarım momenti, istasyonlar, PatLLF).
2. Tek DLL revizyonu (J + gerekirse B1) ve eşik-sabit yeni kapı kimlikleri.
3. Uygun tasarımlarla V2b-2 turu; sentinel ve yön etiketleri; CD2b.
4. WP-0 dondurma git commit'li ve sürümlü.
5. V2b sonuçları makale bulgusu değil, Ek materyal (SUPPLEMENTARY_INDEX) kaydı olarak.
