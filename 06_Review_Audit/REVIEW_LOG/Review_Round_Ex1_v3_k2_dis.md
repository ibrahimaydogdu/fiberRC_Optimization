# Dış hakem raporu: Ö1 V3 takip testleri (A–D, V3-REP, ACT1) (2026-11-22)

Hakem: bağımsız dış hakem (RC çerçeve, ACI 318-14 Bölüm 18, ETABS, SFRC, metaheuristik optimizasyon; Structures düzeyi).
Okunan: `04_Results/ex1_v3/followup_etabs/REPORT.md`, `03_Code_Execution/EX1_V3_PLAN.md` §12.4, `Review_Round_Ex1_v3_k1_dis.md`. ETABS çalıştırılmadı, dosya değiştirilmedi. Ham günlük/CSV dosyalarını açmadım; yalnız rapordaki sayılara dayanıyorum. Lif fR verisi tedarikçi verisi olarak anılır, firma adı yazılmaz.

## KARAR: BÜYÜK REVİZYON (mevcut "ETABS ile doğrulanmış uygunluk" sunumu için); KÜÇÜK REVİZYON (daraltılmış "kimlik/yeniden üretim + KALDI bulguları" sunumu ve (d)'deki işlerle)

Takip testleri k1'deki üç KALDI kapısı için hipotezden bulguya geçti; bu önemli ilerleme. B3 ve B2(i) büyük ölçüde ölçüm tabanı/birim farkına indirgendi, ama bir gerçek program kusuru (grup düzeyi Vc = 0) ve açıklanamamış ΣMnc farkı kaldı. Kapıları geçmiş göstermek mümkün değil; geçmesi de gerekmiyor.

## (a) Grup düzeyi Vc = 0 ve 0,33–0,50 oranları: iddialara etkisi, seçenekler

Okuma: Program, grubun en büyük Ve'li kirişi için ZeroVc kararını tüm gruba uyguluyor; ETABS ise sargı bölgesi gerekli Av/s'sini kiriş bazında hesaplıyor. Ölçülen: program/ETABS 0,33 (Bx_S12), 0,49 (Bx_S34, By_S34); P2_A 0,31–0,72; ACT1_A 0,33–0,96. Yön güvensiz (program talebi düşük). Koruma yalnız tasarım detay kuralından (min(d/4, 6db, 150 mm)) geliyor; sağlanan Av/s ETABS gereksiniminin ≥ 1,6 katı (B2b ≤ 0,62).

Makale iddialarına etkisi:
1. "Maliyet optimumu": Optimizasyon programının kapasite-kesmesi gerekliliği bu 8 tasarımda bağlayıcı değil (detay kuralı baskın), dolayısıyla bu tasarımlar için maliyet büyük olasılıkla etkilenmez (ÇIKARIM: düzeltilmiş talep ≈ ETABS değeri ≤ 0,62 × sağlanan). Ancak bu yalnız 8 tasarım için bilinen bir şeydir. 1 050 koşuluk kampanyanın tamamı için "kesme bağlayıcı olmadı" iddiası, havuz yeniden değerlendirilmeden yapılamaz: kesme talebinin küçük hesaplandığı yerde değerlendirici uygunsuz tasarımları uygun sayıyor olabilir; en ucuz T = 0 tasarım, bu yanlılığın seçtiği tasarım olabilir (kazananın laneti). Kanıt bu kez lehte (8/8 güvende) ama örneklem seçilmiş.
2. "ETABS ile doğrulanmış uygunluk": SCWB (6/6 lifsiz KALDI), B3 (8/8 KALDI), B2(i) (7/8 KALDI) mevcut haliyle bu cümleyi yasaklıyor. Düzeltme yapılsa bile ETABS-doğrudan kapasite kesmesi kapısı ancak geçişe dönüşür; hiçbir durumda "bağımsız doğrulama" olmaz.
3. SFRC iddiası: Ö1'de lif etkisi (lif > 0 yalnız 7/180) ve kesmede lifin rolü bu bulgudan bağımsız; k1 raporundaki kısıtlar geçerli.

Seçenekler (maliyet/risk):
- S1. Yalnız sınırlama beyanı + duyarlılık. Maliyet: düşük (gün). Risk: hakem "bilinen kusurlu değerlendiriciyle 1 050 koşu yaptınız" der; "program düzeltilmeden raporlandı" Structures'ta ret nedeni olabilir. Önerilmez, tek başına yeterli değil.
- S2. Havuzu çevrimdışı yeniden değerlendir (optimizasyon tekrar koşulmadan). Düzeltilmiş (kiriş bazlı ZeroVc, sağlanan As ile Mpr, fyt eşdeğeri) kapasite-kesmesi değerlendiricisini 863 T = 0 tasarıma uygula; kaç tasarım uygunsuz kalıyor, en ucuz uygun tasarım değişiyor mu? Maliyet: orta (günler, ETABS gerekmez, yalnız FEM/kesit hesabı). Risk: düşük; sonuç ya "etkilenmedi" (güçlü, kampanya korunur) ya da "ucuz uygun tasarım X TL'ye kayar" (dürüst, düzeltilebilir). **Önerilen birincil yol.**
- S3. Programı düzelt (PCR), kampanyaların tamamını yeniden koş (Faz 2/3/3b/3c + Ö1 tüm hücreler). Maliyet: yüksek (hafta; 540 + 180 + … koşu, ayrıca DLL sürüm kayması riski yeni regresyon gerektirir). Risk: orta (yeni hata, tohum/yöntem karşılaştırmaları bozulur). Yalnız S2 havuzda kayda değer uygunsuzluk veya optimum kayması gösterirse gerekli; en az yeni bir "optimum" bölgesi için yeniden koşu (kısmi: ABC/A kolları, 30 koşu) yeter.
- S4. S2 + yalnızca son optimumun ETABS'te yeniden doğrulaması (V3-P için düzeltilmiş tasarım). Orta.

Öneri: S2'yi zorunlu yapın. S2 sonucuna göre: etkilenmediyse S1 metni (sınırlama + S2 sonucu) yeterli; etkilendiyse S3'ün kısmi koşusu. Düzeltme PCR'ı IA onayıyla yazılmalı; donmuş eşikler değişmez, düzeltilen değerlendiricinin kapı sonuçları yeni etiketli koşu olarak raporlanır (eski KALDI satırları silinmez).

Ek: ETABS Vc = 0 istisnası (By_S12'nin 4 kirişinde ETABS Vc kredisi, Vp/Ve = 0,506) program kuralıyla ELLE uyuşmuyor (program 0,78, ETABS 0,238). Eşik 0,5 sınırına çok yakın (0,506); bu, kuralın eşiğindeki sayısal/tanım farkı olabilir ya da ETABS'in Ve'yi sağlanan donatıdan bulmasından gelir. Dikkat: "Vc = 0 grup düzeyinde" ile "ETABS kiriş düzeyinde Vc" farkı ayrı iki kusurdur; düzeltmede kiriş bazlı ve ETABS davranışına göre test edilmeli.

## (b) fyt 413,69 MPa eşdeğeri ve min Av/s birim farkı: bilgim

- Doğrulanmış kısım (raporun kendi verisiyle): P_gzero koşusunda fyt = 413,69 MPa ile H3b 68 kirişte, dört birleşimde 0,999–1,000; fc = 40, b = 250 min Av/s oranı ABD biçimiyle 1,0000. Yani ETABS davranışı 60 ksi (= 413,69 MPa) ile tutarlı. Bu iki farklı ölçüm aynı sonuca işaret ediyor; bulgu sağlam.
- Bilmediğim: ETABS'in 413,69 MPa'yı nasıl ürettiğini (kesme donatısı için ACI 318-14 20.2.2.4 sınırı 420 MPa'dır; ETABS'in kesme fyt'sini 60 ksi'ye sabitlediğini, malzeme girdisi 420 MPa'yı ksi'ye yuvarlayıp kullandığını ya da kod sabitinde saklandığını belgeden doğrulayamıyorum). Bilmediğim ayrıca: ETABS ACI 318-14 uygulamasında Mpr/Vc/Ve'nin sağlanan As'tan mı gerekli As'tan mı hesaplandığı. REPORT.md bunun "gerekli alan" ile "sağlanan" arasında ELLE test edilen bir çıkarım olduğunu söylüyor; bu OAPI'den doğrudan okunmadı. Tahmin yürütmüyorum; CSI ETABS ACI 318-14 Concrete Frame Design teknik notu (Shear Design bölümleri) ve OAPI `GetSummaryResultsBeam` çıktı açıklamaları okunmalı, bulunan madde atıf olarak eklenmeli.
- Birim farkı: %1,98 = %1,52 (413,69 ↔ 420) + %0,44 (0,062 ↔ 0,0623 yuvarlaması) hesabı aritmetik olarak tutarlı. Hangi sürümün "doğru" olduğu bir yorum değil kod sabiti meselesi: ACI 318M-14 9.6.3.3 SI biçimi 0,062√f'c b s/fyt yazar; ETABS'in ABD biçimini çevirmesi yanlış değildir. Makalede "ETABS'in dönüştürme farkı; tasarım ACI SI biçimiyle yapıldı; fark %2 altı" yazılabilir. Bu fark program lehine bir hata değildir ama P'nin B2(i) 0,981 geçişi eşiğe 0,0007 yakın; bu yüzden "geçti" sunumu kırılgandır. Not: Test D fc = 30'da farkın sıfır olması (0,20833 ETABS = ELLE) taban değerinin 0,35 b s/fyt kolundan geldiğini gösteriyor; bunu ayrı bir satır olarak yazın, aynı fark değil.

## (c) SCWB: program ΣMnc ETABS'ten %0,7–3,8 yüksek

Kanıt durumu: ETABS ΣMnc/ΣMnb'yi ayrı vermiyor; ΣMnb elle %0,1 içinde program ile aynı (en kötü %0,049); ×1,2 donatı deneyinde ima edilen ΣMnc iki koşuda 96 satırın 86'sında aynı (0,9995–1,0002). Bu iyi, ters çözümlü ve tutarlı bir tanı: fark ΣMnc tarafında, kiriş tarafında değil. Ancak "ima edilen ΣMnc" ETABS oranı × elle ΣMnb'dir; elle ΣMnb'nin ETABS'inkinden farklı olması (örneğin ETABS kirişte basınç donatısı katkısı) farkı kolona yükleyebilir; ×1,2 deneyi bunu kısmen ayırır (basınç donatısı da ölçeklendiği için tam ayırmaz). Yorum adayları (bilgi seviyesi: aday, doğrulanmadı):
1. Pu seçimi: ACI 18.7.3.2 "ele alınan doğrultuda en düşük Mn veren faktörlü eksenel kuvvet". Program başka birleşim/başka Pu (örn. tüm birleşimlerin minimumu yerine tek senaryo) kullanıyorsa program Mnc yüksek çıkar; yön uyuyor (program yüksek). En olası aday. Test: aynı birleşimde program Pu ve ETABS'in kullandığı Pu (ETABS çıktısında "PuMin"/ilgili birleşim) yan yana.
2. φ: ACI 18.7.3.2'de Mnc nominal; ETABS φ uygularsa Mnc düşük çıkar. Program φ = 1 ise program yüksek, ETABS φ içeriyorsa fark %10 mertebesi olurdu; gözlenen %0,7–3,8 φ'den küçük, yani φ tek başına açıklamaz.
3. PMM yüzeyi: ETABS kolon Mn'i PMM yüzeyini çok-parçalı (çokgen) yaklaşımla, eğik eksenle ve 8–16 eğri ile kesiyor olabilir; program kapalı-form/kafes. Birkaç %'lik fark bu ayrıklaştırmayla uyumlu (çatı birleşimlerinde, Pu küçük, M-P eğrisinin hızlı değiştiği bölgede 1,032–1,051'e çıkması bu yorumu destekler: yatay bölgede Pu hassasiyeti yüksek). Bu en olası ikinci aday.
4. Doğrultu: x/y eşlemesi "ETABS ilk = program x" varsayımına dayanıyor; iki doğrultuda iki ayrı oran ölçüldüğünden eşleme yanlışsa fark yapay olurdu. Fark dağılımının dar (%0,7–3,8) olması eşlemenin büyük olasılıkla doğru olduğunu gösterir; yine de en az bir düğümde doğrulama gerekir.
5. Kolon boyuna donatı ölçeği, örtü/etriye tanımı (d), beton gerilme bloğu β1 ve sınırlanma (ε_cu = 0,003); küçük farklar.

Dürüst raporlama (eşik değişmez): tabloya KALDI, program/ETABS farkı, ETABS mutlak min oran (1,206; 1,2'ye %0,5), "güvensiz yön" yazılır. Ek olarak: 863 T = 0 tasarımda program marjı < 0,025 olan 194 tasarım, farkın +%2,5'a kadar çıktığı düşünülürse ETABS'te < 1,2 olabilir; bunlar ETABS'te sınanmadı. Bu nedenle "SCWB'yi sağlayan optimumlar" cümlesi yasak; "program SCWB'yi ≥ 1,20 değerlendirdi; ETABS oranı sistematik %0,7–3,8 düşük, sınırda (0,5 %) marj" yazılır. Optimum tasarım için ETABS oranı ≥ 1,20 ise bu tek tasarım için bulgu; genellenemez. Düzeltme isteyen adım: programın ΣMnc'ini ETABS'e (ters çözülmüş) kalibre etmek değil (kalibrasyon yanlılığı), farkın nedeni belirlenene kadar tasarım SCWB eşiğine güvenlik payı (1,20 → 1,20×1,04) uygulayan bir duyarlılık koşusu yapılmalı; fark nedeni PMM ayrıklaştırması ise payın gerekçesi bu olur.

## (d) KÜÇÜK REVİZYON için kalan zorunlu işler (daraltılmış soru: "kısıt değerlendiricisi ETABS ile uyuşuyor mu")

Zorunlu:
1. **S2 havuz yeniden değerlendirmesi** ((a)); düzeltilmiş kesme değerlendiricisiyle T = 0 havuzunda kaç tasarım uygunsuz, optimum kayıyor mu. Düzeltilen değerlendiricinin tek bir tasarımı (O1-P) ETABS ile yeniden tablo (B3 oranları ≥ 0,95'e dönmeli ya da kalan fark etiketlenmeli).
2. **Kolon D/C aktif tasarım ve stres testi:** ACT1 de kolon P-M kısıtını aktif yapmıyor (ETABS maks 0,531; 0,8–1,0 bandında satır yok). Kolon kısıtı için "uyuşuyor" cümlesi yazılamaz. Ya (i) gravite çarpanı ×1,5–2 ya da küçük kolon kesitli vektörlerle program T ≠ 0 olan tasarımlar üzerinde ≥ 30 bağımsız (tip × birleşim) satır, program/ETABS D/C oranı 0,8–1,3 bandında; ya da (ii) makalede "P-M kısıtı optimumda bağlayıcı değil, uyuşma sınırda sınanmadı" yazılır. En az (ii) şart, (i) tercih edilir. Ayrıca CV (program ETABS'in ~2 katı) muhafazakâr tanım farkı olarak ve CD3'ün %6–48 program fazlası aynı bölümde rapor edilmeli.
3. **R10:** tabakalı rastgele ≥ 10 uygun tasarım (yalnız FE, kolon D/C, SCWB, Q, kesme-Av/s); seçim yanlılığını kapatır, etkin bağımsız tasarım sayısı 2–3'ten yukarı çıkar. Ucuz tasarım yerine rastgele tasarımlarda B3/SCWB dağılımı ölçülmeli: aynı ~ %26–74 farkın rastgele tasarımlarda da görülmesi ya da kesmenin bağlayıcı olduğu tasarımlarda daha kötü olması mümkün; önemli bilgi.
4. **V3-PAT (desenli yük):** yapılmadı; sınırlamalar paragrafına açık madde ve en azından O1-P için tek kontrol (kiriş momentinin pozitif deseni). Zorunlu değilse beyanla sınırlanır, sınır "ETABS kombinasyonu ile program kombinasyonu zaten desen içermiyor"dur.
5. **B koşusu (ETABS sway sınıflandırması):** B kurulmadı; "B ≡ A" gerekçesi doğrulanmadı. Sınırlama maddesi yeterli, tercihen A/C farkı tablosu.
6. **Q ve DR "uygulama-bağımsız" etiketi**: ETABS P-Δ açık/kapalı ayrı koşu yoksa makalede "ETABS çıktısından post-process, program tanımıyla" kalmalı.
7. **V3-REP:** yalnız O1-P için geçti; P2/ACT1/Z1'de tekrar yok. En az bir ek tasarımda bit-bit tekrar (ETABS sürüm/ikili SHA-256 ile) ya da sınırlama.
8. **ΣMnc farkının nedeni:** kök neden en az bir aday için (Pu seçimi) test edilmeli ya da "AÇIK" olarak ek materyalde kalmalı; aday nedenlerin ayrıştırılması K. revizyon için tercih, zorunlu değil.
9. **B1b/ΣFz tautolojik**: ana tabloda kapı olarak sunulmaz; ΣFz BİLGİ, B1b "tautolojik, sıfır marj" olarak etiketli.
10. **Sınırlamalar paragrafı:** T-kesit/döşeme yok (SCWB güvensiz), sehim yok, desenli yük yok (PAT yoksa), TBDY 7.2.4 TS 500 sapması, ETABS ACI menüsü ile program ACI 18+TBDY yük karışımı, Q ETABS'te yok, ETABS kapasite kesmesi/birleşim OAPI ile devreye girmiyor, lif ETABS'te modellenmiyor (F1/F2 BİLGİ).

Bunlar yapılırsa, ve savunulan cümleler plan §12.4 D listesindeki daraltılmış sürümlerde kalırsa, V3 "kimlik/yeniden üretim testi + belgelenmiş KALDI bulguları" olarak KÜÇÜK REVİZYON düzeyine iner. KABUL için S2 sonucunun temiz olması, kolon P-M aktif testinin yapılması ve SCWB nedeninin ayrıştırılması gerekir.

## Ek uyarılar (hakem, önceki rapora ek)
- Bilgi etiketi: rapor "hipotez/ÇIKARIM/AÇIK" etiketlerini dürüst kullanıyor; ana metne yalnız ELLE/ETABS-DOĞRUDAN etiketli sayılar geçsin.
- P2_A ve ACT1_A'da FE1 %0,142/%0,395: ACT1_A %0,395 uyarı bandı; açıklama (sağlanan kesit/donatı farkı, mod şekli) kayda geçmeli.
- Aynı yapı ailesi (kutu tabanı) nedeniyle etkin bağımsız tasarım sayısı küçük kalmaya devam ediyor (P, L0, F2 aynı oran satırları).
- Ö1'de SFRC iddiası: k1 raporundaki sonuç değişmedi.
