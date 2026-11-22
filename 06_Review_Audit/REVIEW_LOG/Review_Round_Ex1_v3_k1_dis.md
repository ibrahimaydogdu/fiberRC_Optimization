# Dış hakem raporu: Ö1 V3 Kademe 1 sonuçları (2026-11-22)

Hakem: bağımsız dış hakem (RC çerçeve, ETABS/ACI 318-14, TBDY-2018, SFRC, metaheuristik optimizasyon; Structures düzeyi).
Okunan: `03_Code_Execution/EX1_V3_PLAN.md` (§1, §3, §11, §12–12.2), `04_Results/ex1_v3/{O1-P,O1-F1,O1-P2,O1-Z1,O1-L0}/A/gate_table.md`, `pilot_X0/run2/gate_table.md`. ETABS çalıştırılmadı, dosya değiştirilmedi. Lif fR verisi tedarikçi verisi olarak anılır; firma adı yazılmaz.

## KARAR: BÜYÜK REVİZYON (V3'ün "doğrulama" olarak sunulması bakımından)

Hesap altyapısı (FE1–FE4, G, ORD, CV, JT, DR, Q, N) iyi kurulmuş ve dürüstçe raporlanmış. Ancak (i) optimumun gerçekte bağlayıcı olduğu kısıtların çoğu sınanmadı, (ii) üç KALDI kapısının kök nedeni bilinmiyor, (iii) SFRC'ye özgü hiçbir şey ETABS'le sınanmadı. Bu hâliyle V3, "değerlendirici ETABS'le iki ucu da uyuşuyor" değil, "değerlendirici model-kimlik düzeyinde ETABS'i yeniden üretiyor; kısıt-bağlayıcı bölgede doğrulama eksik" diyebilir. Kapsam daraltılmış iddia ve aşağıdaki ek testlerle KÜÇÜK REVİZYON düzeyine inilebilir.

## (a) Savunulabilir ve savunulamaz cümleler

Savunulabilir (kapı + sayı + etiketle):
- FemCore ile ETABS aynı modelde, aynı yük girdisiyle: periyot en çok %0,16, taban kesmesi en çok %0,21, köşe yer değiştirmesi en çok %0,14, RS eleman kuvvetleri en çok %0,20, ΣFz farkı 0,0000 %. Bu bir **kimlik/yeniden üretim testidir**; "bağımsız doğrulama" denmez.
- Beş tasarımın hepsinde ETABS'te kolon D/C ≤ 0,46 (> 1 yok), kolon kesme kapasitesi program ≥ ETABS (min 1,000), birleşim kesmesi ±%0,5 içinde, kiriş eksenel çekmesi 0 kN, ötelenme ve Q post-process farkı ≤ %0,06 / %0,03.
- Lifsiz P, P2, L0, Z1 için ETABS gerekli kiriş As'ı sağlanan As'ı aşmadı (B1b ≤ 1,0000) ve ham Av/s gereksinimi sağlananın 0,51–0,62 katı.
- "Program, ETABS'in güvenli tarafında kalan kolon D/C üretti" (CD3: deprem birleşimlerinde program %6–48 yüksek; gravite U1'de ±%1).

Savunulamaz:
- "ETABS optimum tasarımları doğruladı / tasarım ETABS'e göre uygun" (SCWB, B3 KALDI; tek bir "uygun" cümlesi çürür).
- "ETABS kolon P-M kısıtını doğruladı" (D/C 0,35–0,46; kısıt aktif değil; 0,8–1,2 bandında 0 satır).
- "ETABS kiriş kesme tasarımını doğruladı / kapasite kesmesi uyuşuyor" (B3 min 0,59–0,74; B2(i) 4/5 KALDI). B2b geçişi doğrulama değil, sıkılaştırma bölgesi detay kuralının (aralık) baskınlığıdır.
- "Lifli tasarım ETABS'te doğrulandı" (F1: ETABS lif katkısını bilmez; lif bu tasarımda dolgudur).
- "Q ≤ 0,05 ve ötelenme ETABS'le doğrulandı" (ETABS'te Q yok; post-process aynı ETABS çıktısından, program tanımıyla; ancak "uygulama bağımsız" etiketi iç tutarlılığa işaret eder, bağımsız doğrulamaya değil).
- Kütle: "kütle ETABS'le uyuştu" (%1,2–1,9 fark, bkz. (b)).
- Herhangi bir genelleme: "optimumlar", "tüm tasarımlar", "algoritma", "SFRC çerçeveler için doğrulanmış".

## (b) KALDI kapıları: dürüst raporlama, kök nedenler, ek testler (eşik gevşetmeden)

Raporlama ilkesi: kapıyı geçmiş gösteren hiçbir yeniden tanım yok; tabloda KALDI, ölçülen sayı, yönü (güvenli/güvensiz) ve "program değişmedi" yazılır. Ana metinde bir sınırlamalar paragrafı ve ek materyalde tam tablo.

**V3-SCWB (+%2,35…+%2,47; 5/5 tasarım; P2 min +%1,05, P min +%1,24).** Önemli ayrıntı: min değerler de pozitif; yani program oranı ETABS'ten **her birleşimde** yüksek (sistematik yanlılık, gürültü değil) ve güvensiz yönde. Bu kısıt aynı zamanda optimumun bağlayıcı kısıtlarından biri olabilir (X0'da ETABS min 1,216, program 1,244; bağlayıcı 1,20 civarı). Eğer bir tasarımda program oranı ≈ 1,20 ise ETABS oranı ≈ 1,17 (< 1,2) olur: yani program-uygun tasarım ETABS'te SCWB'yi sağlamıyor olabilir. Bu bir "ETABS tolerans" değil, **ETABS'te ihlal** bulgusudur; mutlak ETABS min oranı tabloya konmalı (rapor yalnız göreli farkı veriyor). Olası kök nedenler ve testler:
1. ΣMnc ve ΣMnb'yi ayrı karşılaştırın (JOINTSUM'dan). Fark hangi tarafta? Yalnız ΣMnc farkı ise ACI 18.7.3.2 "en düşük Mn veren Pu" seçimi: program başka birleşimden/başka Pu'dan, ETABS ise ilgili birleşimde (veya her iki yön toplamını) hesaplar olabilir. Yalnız ΣMnb farkı ise: ETABS Mnb'yi sağlanan donatıdan, basınç donatısı dâhil/dışı, φ = 1 ve d tanımı (örtü + etriye + db/2) farkıyla farklı hesaplayabilir; ~%2,4 sabit fark d'de ~4–6 mm'lik tanım farkıyla uyumlu (h = 500–600 mm civarı, kol kolu 0,9 d).
2. Kapı betiğinde "x/y eşlemesi: ETABS ilk = program x varsayımı" notu gerçek bir belirsizliktir. Doğrultu eşlemesi yanlışsa fark yapay olabilir; eşleme birleşim bazında kanıtlanmalı (x-yönü kirişleri olan düğüm için ETABS'in hangi satırı).
3. Kiriş Mnb için, ETABS'in kiriş Mn'ini programın Mn'iyle aynı kesit/donatı/fy için bağımsız elle (Excel) hesaplayıp üç sayıyı (program, ETABS, el) yan yana verin. Üç sayıdan ikisinin uyuştuğu taraf, farkın kaynağını gösterir.
4. Duyarlılık (tanım gevşetme değil, teşhis): program SCWB oranını ETABS'in Mnb/Mnc'siyle yeniden hesaplatıp hangi tasarımların 1,20'nin altına düştüğü sayılsın.

**V3-B3 (Av/s program/ETABS min 0,59–0,74; max 3,3–3,5).** Dağılım çok geniş (0,59–3,5); tek bir sabit/katsayı farkı bunu açıklamaz, farklı birleşimlerde farklı işaret yapılı fark var (E411/E412 deseni). Plan §12.2'nin hipotezi (gravite katsayısı) makul ama test edilmedi. ACI 318-14 Bölüm 18 yorum farkı adayları:
- Ve = (Mpr,i + Mpr,j)/ℓn ± wu ℓn/2: wu için ETABS ACI 18.6.5.1 gereği 1,2D + 1,0L (+ 0,2S) kullanır; program TBDY gravite kısmı olan (1+ez)G + Q + 0,2S / (0,9−ez)G kurar. Katsayılar farklıysa oran E411'de bir yöne, E412'de ters yöne kayar (gözlenen desen).
- ℓn tanımı (rijit bölge/kolon yüzü) ve Mpr'nin (1,25 fy, φ = 1) hangi donatıdan (sağlanan, uçta üst+alt) alındığı; ETABS Mpr'yi "sağlanan" As ile hesaplıyorsa program sürekli gerekli As'tan hesaplıyor olabilir.
- Vc = 0 koşulu (ACI 18.6.5.2: deprem kaynaklı kesme ≥ Ve/2 ve Pu < Agf′c/20): ETABS bunu elemanın tamamında uygular; program kesit-bazlı yapıyorsa bazı kirişlerde program Vc≠0 (talep düşük) bırakır. 0,59–0,74 bölgesi (program talebi %26–41 düşük) bu mekanizmayla uyumlu olabilir.
- Kritik kesit konumu: ETABS gerekli Av/s'yi istasyon bazında verir; özet maksimum, uç istasyonda (x = 0 düğüm) bile alınabilir; program yüz veya d mesafesi kullanıyorsa fark oluşur.
Kesin ayırt edici test (ucuz, ETABS'te tek koşu): gravite yükünü (D, L) sıfırlayıp yalnız deprem + Mpr'ye kalan Ve ile oranı ölçmek; oran ~1,0'a dönerse fark gravite birleşimi katsayısındandır. Ek olarak ETABS'in raporladığı Mpr⁺, Mpr⁻, Vu, Vc, φ, ℓn değerlerini birkaç kirişte (en küçük ve en büyük oranlı 3'er) okuyup Ve'yi elle yeniden kurun; hangi bileşenin ayrıştığı (M mi, wu mu, ℓn mi, Vc mi) bir tabloda görünsün.
Önemli: B3 farkı güvensiz yöndeki talep hesabına işaret eder (program talebi %26–41 düşük). Tasarımın güvende kalması yalnız detay kuralı baskınlığı (sağlanan Av/s ≈ ETABS ihtiyacının 1,6–2,0 katı) sayesindedir. Yani kapasite kesmesi **bu tasarımlarda aktif kısıt değil**; dolayısıyla "program güvenli" ile "program formülü doğru" ayrı cümleler olarak yazılmalı, ikincisi yazılamaz.

**V3-B2(i) (0,93–0,94, P hariç).** Gravite U1'de program Av/s ETABS'in %6–7 altında; yalnız U1 (1,2D+1,6L) birleşimi. P'de 0,981 (eşik alt ucu), diğerlerinde farklı. Aynı kök (sabitler, Vc ve min Av/s tanımı, istasyon) sınanmalı: 0,17λ√f′c ↔ 0,166√f′c ve fyt 420 ↔ 413,7 (Ö2 deneyimi) bu ölçekte (%1–3,5) yetmez; %6–7 için istasyon (x = d) veya Vu tanımı (ETABS d'den, program yüzden) aday. Kirişlere göre ölçülen dağılım (hangi kirişte 0,93, hangisinde 1,00) verilirse neden ayrışır (kısa açıklık, farklı boyut). Ek olarak plan, B2b'yi (ham gereksinim ≤ sağlanan) bağımsız geçiş olarak kullanıyor; bu doğru bir güvenlik testidir ama formül eşleşmesi kapısını kurtarmaz.

**V3-B1b O1-F1 1,0505.** Lifli tasarımda ETABS lif kredisini bilmez; 1,05 beklenen. Ancak aynı donatı geniyle Z1 1,0000. Z1'in programca yeniden hesaplanan donatısının F1'den büyük olduğu ve maliyetin yine de düşük (1 432 683 < 1 444 924) olması, F1'de lifin donatıdan tasarruf ettiği ama net maliyeti **artırdığı** anlamına gelir; lif bu tasarımda "dolgu"dur. Aşağıda (c) ve (e).

**B1b = 1,0000 doygunluğu.** Her tasarımda max ve %95 değeri tam 1,0000 (P2, L0, Z1, P): n = 68'de dağılım tavanı gibi. Bu, ETABS'in gerekli As'ının sağlanan As'a **eşit** olduğu kirişlerin varlığını gösterir; kesikli çubuk seçiminde bu istatistik olarak olağan değildir. Olasılıklar: (1) min As (ACI 9.6.1.2) iki tarafta aynı formülle hem gerekli hem sağlanan değeri belirliyor (donatı-gereksinimi tabanı); (2) "sağlanan As" kesikli çubuk seçimi değil, sürekli gerekli As'tan türetilmiş (B1 oranı min 1,000, max 1,024 ile uyumlu). (2) doğruysa B1b ≤ 1 testi tautolojiktir. Tabloya birkaç kirişin (gerekli As ETABS, program sürekli, seçilen çubuk n×db, sağlanan As) satırları konmalı; B1b yalnız (1) ise tanım (min-As ayrı etiketli) rapor edilmeli; yalnız eğilme-baskın kirişlerde ayrıca özet verilmeli.

**Kütle +%1,2–1,9 (FemCore TotalMass ↔ ETABS).** ΣFz sıfır fark ve periyot/taban kesmesi %0,2 içinde olduğundan dinamik kütle eşit görünüyor; fark mesnet düğüm kütlesi (zemin kolon yarım boyu). Ancak bu açıklama "doğrulanmadı" olmalı: tasarıma göre değişmesi (X0 1,87, P 1,20, F1 1,36) kolon ağırlığıyla uyumlu (beklenen). Kapıyı ΣFz'ye bağlamak makul, fakat tablodaki kütle sütunu "etkin dinamik kütle (ETABS modal kütle toplamı) ↔ FemCore dinamik kütle" olarak verilmeli ve %0,1 içinde olduğu gösterilmelidir; aksi hâlde "kütle farkı var" itirazı çıkar. Taban kesmesi uyuştuğu için büyük bir risk görmüyorum.

## (c) Kolon kısıtı aktif olmayan tasarımlar ve V3'ün amacı

V3'ün amacı (kazananın laneti: optimizasyon, değerlendirici hatalarını sömürdüğü bölgede doğrulama) bu beş tasarımla **kısmen** karşılanmıştır:
- **Aktif kısıtlar nerede?** ETABS kolon D/C 0,35–0,46, ötelenme 0,0025–0,0028 (limit 0,008), kiriş Av/s sağlanan ≥ 1,6× gereksinim. Q = 0,0495 (P), 0,0479 (F1) ise 0,05'e yakın; yani optimumun sıkıştığı yer büyük ihtimalle **Q ≤ 0,05 (non-sway sınırı), SCWB ≥ 1,2, kolon boyut/oran kuralları ve min donatı**. V3 bunlardan yalnız Q'yu (post-process) ve SCWB'yi (kaldı) sınayabildi. Optimizasyon "iyimser hatayı sömürdüğü" bölge tam olarak bu aktif kısıtlardır. Aktif kısıt marj tablosu (planın Kademe 1b maddesi) yapılmadı; bu, planın kendi yükümlülüğüdür ve (c)'nin çekirdeğidir. Ayrıca Q (ETABS'te bulunmayan) bağlayıcı olduğu için, makale cümlesi "ETABS ile doğrulanmış" değil "ETABS çıktısından post-process" olmak zorundadır.
- D/C 0,8–1,2 bandında 0 satır: P-M kısıtı için "evaluator sınırdaki davranışı ETABS'le uyuşuyor" denemez. CD2 (program/ETABS min 0,984–0,996, max ~1,47) ve CD3'ün deprem birleşimlerindeki yüksek program fazlası (%6–48) ayrıca, değerlendiricinin ETABS'ten %10–47 farklı ve muhafazakâr olduğunu gösteriyor; sınır bölgesinde işaret çevrilebilir. U1 gravite birleşimindeki program/ETABS min 0,984 (P) güvensiz yönde −%1,6 işaret eder: sınırda D/C = 1'de bu fark bir "ETABS ihlali" üretebilir.
Gerekli ek tasarım/test (program/kampanya değişmeden):
1. **Aktif-kısıt tasarımları:** havuzdan program-uygun (T = 0) tasarımlar arasında kolon D/C(program) en yüksek 3–5 tasarım (örn. ≥ 0,8) seçilsin. Böyle tasarım yoksa bu bulgunun kendisidir ("P-M kısıtı optimumda bağlayıcı değil", makalede yazılır).
2. **Stres testi (tanı, uygunluk iddiası yok):** kolon kesitlerini küçülten vektörler (aynı genlerden, kolon grup değerleri alt sınıra yakın), program T≠0 olabilir; amaç program/ETABS D/C oranını 0,8–1,3 bandında 30+ bağımsız (tip × birleşim) satırda ölçmek. Ya da gravite çarpanını R8 mantığıyla (×1,5–2) artırıp aynı tasarımlarda D/C'yi bandın içine çekmek. Bu, V2'nin R2 riskini gerçekten kapatan tek yoldur.
3. **Q ve SCWB için aynı mantık:** Q ≥ 0,045 olan ve SCWB ≈ 1,2 olan tasarımların ETABS'te ayrıca (bağımsız Q hesabı: ETABS P-Δ açık/kapalı yer değiştirme oranı ile) sınanması.
4. **R10** (tabakalı rastgele ≥ 10 uygun tasarım, yalnız FE + kolon + SCWB + Q): seçim yanlılığı itirazını kapatır; sayısı küçük olsa da gerek.
Beş tasarımın aynı yapıdan (kutu tabanı bölgesi) gelmesi nedeniyle bağımsız örneklem sayısı 5'ten çok daha küçük (P ve L0/F1/Z1 aynı kesit ailesi); bunu rapor "etkin bağımsız tasarım 2–3" diye yazmalı.

## (d) Av/s 0,59–0,74 ve SCWB için olası ETABS–ACI 18 yorum farkları (özet)

Av/s: ETABS'in kapasite kesmesi (ACI 18.6.5): (i) wu = 1,2D + 1,0L (+0,2S) sabit; (ii) Mpr = 1,25 fy ile **sağlanan** donatıdan (ucun üst + alt); (iii) ℓn kolon yüzünden, rijit bölge/offset ayarına bağlı; (iv) Vc = 0 kuralı eleman düzeyinde; (v) özet çıktı = istasyon maksimumu, zarf birleşimlerin hepsinden; (vi) ETABS kapasite kesmesi için φ = 0,75, Ve/φ − Vc, program TBDY'ye göre farklı φ/Vc ele alıyor olabilir; (vii) ETABS Av,min (0,062√f′c bw s/fyt ve 0,35 bw s/fyt) ile karşılaştırır. Program eksik Av/s veriyorsa en olası neden (i)+(iv).
SCWB: ACI 18.7.3.2 Mnc için "lowest Mn" Pu, her iki doğrultu için; ETABS joint check iki doğrultuyu tek tek ve kirişlerin eksenine projeksiyonla, kiriş Mnb için döşeme/T-kesit etkisini katmadan; kiriş Mn'i φ = 1, fy = 420 (ACI "nominal"), basınç donatısı katkısı olabilir. Program tarafında farklılık: çubuk seçimi sonrası As, ya da kolon Mn için tek Pu (U1 gibi). Bu iki taraftan hangisinin küçük olduğu JOINTSUM ayrıştırması ile (b)'deki test 1 ile görünür.
Ek: tüm bu farklar **ETABS'in ACI 318-14 menüsü ile programın "ACI 18 + TBDY yük/spektrum" karışımı** arasındaki yorum farkıdır; makalede "ETABS ACI 318-14 koduyla çalıştı, TBDY 7.2.4 TS 500 sapması" sınırlaması sürmeli.

## (e) Structures'ta reddedebileceğim noktalar

1. **SFRC'ye özgü sonuç doğrulanmadı.** Makale başlığı SFRC; Ö1'de lif ETABS'te hiçbir tasarımda doğrulanmadı (ETABS lif bilmez), lif katkılı kapasite zinciri yalnız program ve henüz yazılmamış bağımsız Excel'dedir; S2 (lifli kiriş deneyiyle kıyas) sonuçsuz; fR verisi tedarikçi verisi ve karakteristik durumu doğrulanamadı; sarılma bölgesinde lif=0 kabulünün kaynak atfı yok. En kritik bulgu: Ö1'de tüm-boyut lifli 180 koşuda lif yalnız 7'sinde > 0, T = 0 olanlarda 5; F1'de lif dolgu (aynı kesit, lifsiz Z1 uygun ve daha ucuz). Yani Ö1'de SFRC iddiası yapılacak hiçbir tasarım yok. Makalede "lifli çerçeve optimizasyonu" çerçevesi bu kanıtla taşınmaz; ya Ö2'ye (lif etkin olduğu bölge) dayanın ya da başlık/özet kapsamını daraltın.
2. **Bağlayıcı kısıtlar sınanmadı** (kolon P-M aktif değil; Q ETABS'te yok; SCWB kaldı; kapasite kesmesi formülü uyuşmuyor). "Doğrulama" kelimesi reddedilir.
3. **KALDI kapıları kök nedensiz**: 3 kapı (SCWB, B3, B2(i)) için hipotez var, test yok. Hakem "hipotez ≠ bulgu" der.
4. **Donmuş eşik, aynı ajan yazdı ve onayladı** (plan başlığı bunu itiraf ediyor): bağımsız onay Critic/IA'da; eşiklerin keyfî olmadığı (≈ V2 marjı + pay) belgelenmeli. Bu rapor eşiği gevşetmeyi önermiyor, ama SCWB eşiği +%2'nin kök nedensiz olarak aşılması bir tasarım ihlali olabilir (mutlak ETABS oranı gösterilmeden).
5. **Seçim yanlılığı ve örneklem**: 5 tasarım, 2–3 etkin bağımsız; 1 050 koşuluk havuzdan en ucuz T = 0 (post-hoc). R10 yok. "Kazananın laneti" argümanı doğru ama yalnız aktif kısıt tablosu olursa ikna eder.
6. **B1b doygunluğu ve "ETABS-DOĞRUDAN kapasite ≤ 1"**: sağlanan donatı tanımı tautoloji riski; açıklanmadan "kapasite oranı ≤ 1" yazılamaz.
7. **Q ve ötelenme "uygulama-bağımsız" etiketi**: aynı ETABS çıktısı ve program tanımıyla işlenmiş; bağımsız ölçüt gibi sunulamaz (ETABS'in kendi P-Δ/ikinci mertebe sonucu ile ayrı bir kontrol tavsiye edilir).
8. **B ve ABC/B koşusu ve δns varsayımı**: "B ≡ A" gerekçesi (program-sway kat yok) mantıklı fakat doğrulanmadı; ETABS'in kendi sway/non-sway sınıflandırması (ETABS "Sway Special" çerçeve tipi, δs hesabı) ile uyum denetlenmedi. A tüm kolonlarda δns uyguluyor; C kapalı; ikisi arası fark rapor edilmiş (CD tablosu), ama "sway olmadığı" ETABS'te gösterilmedi.
9. **İkili ↔ kaynak bağı kayıtsız** (SOURCE_SHA256 AÇIK; lifli yol regresyonu yok) ve Faz 2 ↔ Faz 3 DLL farkı; üretim ikilisi kayıtlıdır ama derleme izlenebilirliği zayıf. Dergi "kod/veri kullanılabilirliği" ister.
10. **TBDY 7.2.4 (TS 500) sapması** ve ETABS ACI menüsü: bildirilmesi gereken sınırlama; hakem "ACI mi TBDY mi" sorusunu mutlaka sorar. T-kesit etkisi yok (SCWB güvensiz yönde), sehim kontrolü yok, desenli yük yok (V3-PAT yapılmadı): her biri sınırlamalar paragrafında ayrı madde olmalı.
11. **Ham kütle farkı ve %0,1 ΣFz**: ΣFz = 0,0000 % anlamlı görünmüyor; yük aktarımı "aynı kiriş yükü" ile yapıldığından kimlik kanıtı; yük tanımının bağımsız doğrulanması ayrı (Ö1 yük hesabı TS 498/EN 1991).

## Önerilen işlem sırası (eşiklere dokunmadan)
1. SCWB: ΣMnc/ΣMnb ayrıştırma + mutlak ETABS oranı + doğrultu eşleme kanıtı; mutlak oran < 1,2 olan tasarım varsa makalede açık beyan.
2. B3/B2(i): gravite sıfırlama koşusu (bir tasarım, tek ETABS koşusu) + 3 kirişlik el hesabı tablosu (Mpr, wu, ℓn, Vc, φ).
3. B1b doygunluğu: sağlanan As'ın çubuk seçimi olup olmadığı tablo; min-As etiketli ayrı sütun.
4. Aktif kısıt marj tablosu (Kademe 1b yükümlülüğü), ardından D/C bandı için stres testi veya gravite ölçeği; R10 (en az 10 tasarım, yalnız FE + kolon + SCWB + Q).
5. Lif: Ö1'de F1'in yalnız "model sonucu, lif dolgu; Z1 daha ucuz ve ETABS-doğrudan" olarak, Ö1 için SFRC iddiasından kaçınılması; SFRC doğrulama yükünün Ö2 ve bağımsız Excel'e (S2 sonrası) taşınması.
6. Raporda "etkin bağımsız tasarım sayısı", sınırlamalar paragrafı (T-kesit, desen, sehim, TS 500, Q ETABS'te yok) ve P/P2/L0/Z1/F1 için tüm KALDI satırlarının yönü (güvenli/güvensiz).
