# Dış hakem raporu: Ö1 V3 kolon zorlama testi (SC1–SC7) + R10 + V3-PAT (2026-11-22)

Hakem: bağımsız dış (yapısal betonarme / deprem mühendisliği, ETABS doğrulama). Okunan: `stress_columns/REPORT.md`, `R10/R10_summary.md`, `V3_PAT_note.md`, `followup_etabs/REPORT.md`, `EX1_V3_PLAN.md` (kapı tanımları), SC4 `gate_table.md`. Ham `console_all.txt` satırlarını kendim yeniden hesaplamadım; aşağıdaki değerlendirme raporlanan sayılara dayanır. Hiçbir dosya değiştirilmedi.

## KARAR: KÜÇÜK REVİZYON (daraltılmış sunumla); "ETABS ile doğrulanmış" iddiası için hâlâ BÜYÜK REVİZYON düzeyinde eksik

Test tasarımı doğru yönde ve dürüst raporlanmış (uygunluk iddiası yok, T>0 etiketi, yasak listesi). Ama sonuç, doğrulama iddiasını güçlendirmek yerine **iki ayrı güvensiz yönlü fark** (JT, SCWB) ve bir açık kesme-detayı sorunu ortaya koyuyor. Bunlar doğrulama değil, "karakterize edilmiş sapma" olarak sunulabilir.

## 1. Ne kanıtlıyor

1. **Kolon P-M-M için yalnız tek bir bant gözlemi:** 15 bağımsız satır (C111/C211 simetrik çiftler, U1, iki E411), D/C 0,8–1,3. Bu bantta program(üretim)/ETABS 0,98–1,13 (medyan 1,12), CD1–CD3 7/7. Yani: *1. kat iç kolon, tek kolon tipi, bu yük birleşimlerinde, program ETABS'in yaklaşık %0–13 üstünde D/C veriyor* (muhafazakâr yönde; dikdörtgende %1–2 altta). Bu, daha önceki "kısıt hiç sınanmadı" durumunu "tek tipte sınandı" durumuna getiriyor; bu gerçek bir ilerleme.
2. **Dikdörtgen yönelim duyarlılığı yok** (SC4 ↔ SC5 ters çevirmede aynı 0,982/0,980) → eksen/b-h karışması olasılığını azaltır.
3. **D/C > 1 bölgesinde program da > 1** (2 satır): "ETABS ihlal, program etmez" yönünde karşı örnek yok. İki satır istatistik değil, ama kayda değer.
4. **FE (ΣFz, yer değiştirme, mod), CD1–CD3, CV, N, ORD** zorlanmış kesitte de tutuyor; hesap zinciri küçük kolonda dağılmıyor. R10'da 12 farklı tasarımda FE1–FE3 ≤ %0,33, maliyet eşleşmesi 12/12: **model kurulumu ve maliyet kalemlemesi** tasarım havuzu boyunca tutarlı.
5. **R10 tabakalı örnekleme**: kampanya optimumlarına bağımlı olmayan bir 12'lik örneklem; sonuçların "yalnız O1-P'ye özgü" olmadığını gösterir (JT 10/12, CD 12/12).

## 2. Ne kanıtlamıyor

1. **Kolon P-M-M kapasite eşleşmesini kanıtlamıyor.** Çıplak radyal D/C ETABS'in 0,81–0,94 katı; kapanış e_min ve δns ile *sonradan* açıklanmış (post-hoc). Aynı rapor bunu kabul ediyor; "çıplak fark kapanıyor" cümlesi, kapatan terimlerin ayrı ayrı ETABS'ten okunmadığı sürece **uyum değil, telafi** olarak okunur (iki hata birbirini götürebilir). Medyan 1,12 (maks 1,13) ile 0,83 çıplak arasındaki ~%35 kapanış, tek bir kolon tipinde ve üç-dört sabit varsayımla (e_min, δns, Cm=1, lu) yapılıyor; başka tipte aynı kapanışın tutacağı kanıtsız.
2. **Kapı marjı sınırda sınanmadı**: D/C 0,8–1,3 bandında 15 bağımsız satır, hepsi aynı kolon ailesi. Optimizasyonun gerçekten bağladığı koşul (D/C ≈ 1,00) çevresinde yoğunluk yok; ETABS maks D/C 1,106 olan SC1'de bile T>0 (başka kısıtlar ihlalde). "Kolon kısıtı optimumda doğrulandı" yasak.
3. **Sağlanan marjın güvenli yönde olduğunu kanıtlamıyor**: program/ETABS 1,12 medyan iken ihtiyatlı; fakat dağılımın sol kuyruğu (0,98) ve JT/SCWB'deki güvensiz yönlü fark, "program genelde ETABS'ten muhafazakâr" çıkarımına izin vermiyor. Bileşen bazında işaret karışık.
4. **JT: kök neden ve hatta fark mekanizması bilinmiyor.** −%4,8 ile −%24,9 arası, tek yön, güvensiz. R10'da 10/12 geçip (≈0 ile −%4,5), R11 (−%16,9) ve R12 (−%14,8)'de kalması **Kademe 1/2 ve R10'un çoğunda görülen uyumun kolon/birleşim geometrisi ve yükünden bağımsız genelleme olmadığını** gösteriyor. Kademe 1/2 sonuçları ("−%0,84…0,00") artık "küçük kolon, yüksek kiriş donatısı bölgesinde geçerli değil" notuyla okunmalı.
5. **SCWB**: program oranı ETABS'ten +%1,05…+%2,54 yüksek (güvensiz); R10'da 12/12 KALDI (+%2,37…+%3,32). Bu zorlamayla değil, tüm tasarımlarda yapısal bir sapma; ETABS'in gerçek min oranı 1,206 iken program 1,2 sınırına %0,5 marj. Zorlama testi bunu çözmedi.
6. **V3-B3 (kesme Av/s)** 7/7 + 12/12 KALDI (0,525–0,792; en düşük 0,525): bu zorlama testinde de, R10'da da. Hakem notu: ana nedenin "grup-zarf kusuru" (grup düzeyinde Vc = 0 kararı) olduğu `followup_etabs` raporunda zaten bulunmuş; fakat bu, **programın kesme tasarımının ETABS'le uyuşmadığı** gerçeğini değiştirmiyor, yalnız detay sınırı (≥ 1,2 kat) onu maskeliyor. Detay sınırı bağlıyorsa kesme kapısı "doğrulanamayan bir maske ile geçiyor" demektir.
7. **V3-PAT**: tek desen, tam yüklü. Alt As 44–48/68 kirişte gravite belirleyici ve desenli ETABS adımı yok. Ö1'in kiriş donatısı için ACI 6.4.2 etkisi **sınanmadı**; ETABS-DOĞRUDAN etiketli sayım, programın kendi karşılaştırması değil.
8. **Optimum tasarımın ETABS'le uygunluğunu** (T=0 olan tasarımlar için de) kanıtlamıyor: R10 T=0 tasarımlarında B3, B2(i), SCWB hep KALDI, JT 2/12 KALDI, B1b 2/12 KALDI. Yani T=0 programın kendi kısıtlarına göre uygunluktur; ETABS kapı matrisine göre değil.
9. **R10 kolon P-M kısıtını sınamıyor** (ETABS maks D/C 0,25–0,46); zorlama testi ise T>0 tasarımlarla. Aktif kısıt koşulunda **T=0 ve D/C ≈ 1** olan tek bir tasarım yok; bu en önemli eksik halka.
10. R10 örneklemi tabakalı ama 12 noktadır; lif yalnız R12'de (144,55 kg). Lifli kiriş kapasitesi (VRdF katkısı, fR parametreleri) ETABS tarafından hiç modellenemiyor; **lifli tasarımda "ETABS doğrulaması" çerçevenin lifsiz çekirdeğine ilişkindir**. R12'nin B1b = 1,0571 (lif katkısız) bu ayrımın somut örneği.

## 3. JT güvensiz fark ve "kolon kesmesi 2×" hipotezi için en ucuz ayırıcı test

JT = Vu/φVn. Hipotez (Vu = T − Vkol'da program kolon kesmesi ≈ 2× büyük) tek olasılık değil. Aday nedenler: (a) Vkol tanımı/ölçüsü (iki kolon mu, tek kolon mu, lu mu kat yüksekliği mi; ETABS kapasite-temelli Vkol'u kiriş Mpr'inden mi, analiz kolon kesmesinden mi alıyor), (b) T'nin kiriş donatısı (gerekli vs sağlanan As, 1,25 fy, 413,69 MPa eşdeğeri sapması) tanımı, (c) φVn tarafı: Aj (etkin birleşim genişliği b+h, x-geometrisi), γ sınıflandırması (iç/dış/köşe), fc. SC2'nin −%4,8 ile SC4'ün −%24,9 arasındaki **monoton olmayan** davranış (ör. SC4 300×400 kolon, SC3 rho 2 % → −%10,4) kolon boyutu/yönü ile kiriş donatısı oranının birlikte etkili olduğunu düşündürüyor; hipotezi tek başına yeterli kılmıyor.

**En ucuz ayırıcı (yeni ETABS koşusu gerekmez, mevcut SC4 ve R11/R12 çıktıları + araç günlüğüne alan ekleme):**
1. Mevcut `JOINT` satırlarında (OAPI `GetSummaryResultsJoint`) ETABS'in **Vu ve φVn'yi ayrı** alanlar olarak (VuMajor, VnMajor veya eşdeğeri) ve oranı zaten döndürdüğünü doğrula; döndürüyorsa program/ETABS oranını **pay ve payda için ayrı** hesapla: Δ(Vu) mu, Δ(φVn) mi sapmayı taşıyor? Bu tek adım (mevcut ham dosya, sıfır ETABS maliyeti) hipotezi ikiye böler: payda ise (Aj, γ, fc) kolon kesmesi hipotezi çürür.
2. Pay ise: aynı birleşim için program günlüğüne **T = ΣAs·1,25fy, Vkol (kullanılan), Vu** üçlüsünü yazdır (zaten program tarafında hesaplanıyor), ETABS tarafında kolon kesmesini (ETABS `GetSummaryResultsColumn` veya kolon uç kuvvetlerinden Vkol = ΣMpr/lu elle) al. 2× hipotezi: program Vkol / elle Vkol ≈ 2 ise doğrulandı; ≈ 1 ise T tarafı.
3. Onay testi (ucuz, tek ETABS koşusu): `V3B_GZERO=1`-benzeri bir "ASSCALE" ile kiriş donatısını ×1,2 yapıp JT sapmasının ölçeklenme kalıbına bak (SCWB'de yapılan test gibi): sapma T ile orantılı büyürse T/Mpr tanımı, sabitse Vkol/Aj tarafı. Sınırlama: bu da yalnız ölçek davranışını verir, kök nedeni kesinleştirmez (SCWB'de olduğu gibi); bu yüzden 1. adım tek başına belirleyici olmalı.
4. Hakem önerisi: R11/R12 (−%17/−%15) ve SC4 (−%25), yani **en büyük sapmalı üç birleşim** için elle hesap (ACI 318M-14 Bölüm 18.8: Vu = 1,25 fy ΣAs − Vkol; Vn = 1,7/1,2/1,0 √f'c Aj) yapılıp ETABS ve program ile üçlü karşılaştırma. Elle hesap bağımsız üçüncü taraf olarak hangisinin doğru olduğunu söyler; yalnız program↔ETABS oranı hangisinin güvensiz olduğunu söylemez (ETABS'in kendisi de farklı kabul kullanıyor olabilir).

## 4. Savunulabilir dürüst ifade (öneri)

> "Programın FEM çekirdeği ETABS ile (ΣFz, yer değiştirme, mod, eleman kuvveti) %0,5'in altında uyuştu. Kolon P-M-M kapasite oranı, zorlanmış bir 1. kat iç kolon grubunda (15 bağımsız satır, D/C 0,8–1,3) ETABS'in %0–13 üstünde bulundu; bu eşleşme e_min ve δns terimleriyle sonradan açıklanmış olup başka kolon tiplerinde veya D/C ≈ 1,00 çevresinde sınanmamıştır. Birleşim kesmesi oranı güvensiz yönde ETABS'ten %5–25 düşük (kök neden açık), güçlü kolon–zayıf kiriş oranı +%1–3 yüksek (güvensiz), kesme donatısı gereksinimi ETABS'in elle yeniden ürettiği değerlere göre grup düzeyinde ayrışmaktadır; bu nedenle raporlanan tasarımlar program kısıtlarına göre uygundur, ETABS tasarım kapılarına göre tam uygunluk iddia edilmemektedir. Ö1 sonuçları bu sapmalar bilinerek 'FEM tabanlı ön optimizasyon; son tasarım ETABS'te kontrol edilmelidir' çerçevesinde sunulmuştur."

Makale ana metninde ek olarak: lifsiz çekirdek ↔ lifli kiriş ayrımı (ETABS lif katkısını modellemez); tek desen varsayımı; TBDY 7.2.4 / ACI sapması (zaten kayıtlı).

## 5. Yasak iddialar (mevcut listeye ek/güçlendirme)

- "ETABS kolon P-M-M'yi doğruladı", "program radyal D/C ETABS ile uyuşuyor", "birleşim kesmesi doğrulandı", "tüm optimumlar doğrulandı" (zaten listede; **korunur**).
- "Program ETABS'e göre muhafazakârdır" (JT ve SCWB güvensiz yönde).
- "e_min ve δns farkı kapattı, dolayısıyla P-M-M uyumu doğrulandı" (post-hoc telafi).
- "Kolon kısıtı optimumda aktif/pasif/doğrulandı" ve "kolon kapasitesi sınırda sınandı".
- "R10 tabakalı örneklem tüm tasarım havuzunu temsil eder" (n = 12; havuz 863+).
- "T = 0 tasarımlar ETABS ile uygundur" (R10'da B3/SCWB/B2(i) 12/12 KALDI).
- "JT sapması kolon kesmesinden kaynaklanır" (hipotez sınanmadı), "JT büyük kolonlarda tutuyor, yalnız küçük kolonda kalıyor" (SC2–SC4 monoton değil; R11/R12'nin kolon boyutu raporda yok).
- "Desen etkisi tasarımı belirlemez" (V3-PAT notu zaten yasaklıyor; korunur).
- Lifli tasarım için "ETABS ile doğrulanmış" (lif katkısı ETABS'te yok).
- Algoritma/yöntem üstünlüğü, "optimum", "ACI uyumlu" (önceki turlardan geçerli).

## 6. Numaralı maddeler (revizyon talepleri)

1. **JT ayrıştırma (öncelikli, ucuz):** mevcut ETABS `JOINT` çıktısında Vu ve φVn'yi ayrı karşılaştır; ardından program T/Vkol/Vu üçlüsünü günlüğe al ve SC4, R11, R12 için elle ACI 18.8 hesabı (§3). Sonuç raporlanana kadar JT, ana metinde yalnız "açık, güvensiz yönlü" olarak.
2. **R11/R12 ve SC4 JT KALDI satırlarının hangi birleşim/kolon tipine ait olduğunu** (iç/dış/köşe, kat, kolon b×h, kiriş As) tabloya ekleyin; mevcut "Kademe 1/2 ile çelişir" ifadesi mekanizma içermiyor.
3. **D/C ≈ 1,00 koşulunda T=0 tek tasarım:** kolonları hedefli küçülterek (yalnız P-M-M bağlayıcı, kiriş/kesme/JT/SCWB gevşek) bir aktif-kısıt tasarımı üretin; ETABS D/C 0,95–1,05 bandında ≥ 10 bağımsız satır elde edin ve ≥ 2 kolon tipini (iç + dış/köşe) kapsayın. Bu yapılmadan "kolon kısıtı doğrulandı" yazılamaz.
4. **e_min ve δns kapanışını bileşen bileşen ayırın:** ETABS'ten Pu, Mu(δns'li), e_min etkin momentini okuyup çıplak radyal D/C'yi "ETABS girdisiyle" yeniden hesaplayın; kapanış telafi mi, uyum mu sorusu böylece çözülür.
5. **SCWB:** ΣMnc'yi bağımsız ölçün (ETABS kolon PMM yüzeyinden, `Pu` ile elle okuma) veya iddiayı "oran düzeyinde güvensiz fark +%1–3, nedeni açık" olarak sınırlı tutun; program SCWB marjı < 0,025 olan 194 tasarım için ETABS tabanlı yeniden eleme veya bu tasarımları "marjı belirsiz" olarak etiketleyin.
6. **B3/Av/s:** PCR-28 (eleman bazlı Vc = 0) sonrası R10 + SC koşularını tekrarlayın; o zamana kadar kesme için "sağlanan etriye detay sınırı bağlayıcıdır, dayanım hesabı doğrulanmadı" yazın.
7. **Lifli tasarımlar:** ETABS lif katkısını bilmiyorsa lifli sonuç için ayrı bir doğrulama sınıfı tanımlayın (ETABS'te lifsiz kapasite ↔ program lifsiz kapasite eşleşmesi + lif katkısı yalnız program/elle formül). Aksi halde lifli optimum için "ETABS doğrulamalı" ifadesi yazılmaz.
8. **V3-PAT adım 2** (ACI 6.4.2 desenli yük, ETABS): koşulmadan Ö1 alt As için etki bilinmiyor; makalede açık sınırlama olarak kalmalı.
9. **Kapı eşiklerinin dokümante gerekçesi:** ±%5 JT, ±%2 SCWB eşiklerinin hangi mühendislik toleransına dayandığı yazılmalı; mevcut eşik "program ↔ ETABS farkı" olarak anlamlı, ama güvensiz yönlü farkın eşikten bağımsız olarak makalede açıkça adlandırılması gerekir.
10. **Raporlama disiplini:** tabloda her satır için işaret yönü (güvenli/güvensiz) kolonu olsun; medyan/min/maks yerine oran dağılımı + işaret; "geçti/kaldı" sayıları T=0 tasarım alt kümesi ve T>0 zorlama ayrı raporlansın.

## 7. Özet

Zorlama testi + R10, programın FEM çekirdeğinin ve tek kolon ailesinde P-M-M zincirinin kaba sağlamlığını gösteriyor; **birleşim kesmesi, SCWB ve kesme donatısı için ise ETABS ile uyuşmama güvensiz yönlü ve kök nedenleri açık**. Makale ancak "doğrulama" yerine "kontrollü karşılaştırma ve karakterize edilmiş sapma" diliyle, yukarıdaki yasak listesine uyarak savunulabilir. En ucuz kritik adım: JT'de Vu ile φVn'nin ayrı karşılaştırılması (sıfır ETABS maliyeti), ardından üç en kötü birleşim için elle hesap.
