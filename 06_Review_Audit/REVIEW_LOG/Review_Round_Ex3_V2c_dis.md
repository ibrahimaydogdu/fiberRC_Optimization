# Review Round Ö3 V2c: Bağımsız dış hakem raporu (2026-11-23)

**Rol:** Bağımsız dış hakem (yapısal mühendislik, betonarme çerçeve optimizasyonu, ETABS/OAPI doğrulama). İç Critic raporunu (`_ic.md`) ayrı yazdım; burada aynı kanıtı (V2C_REPORT, GATES_V3, V2C_GATES, `torsion_envelope.csv`, `Ex3Torsion.vb`, PCR kayıtları, V2b hakem turları) kendi gözümle okuyorum. ETABS çalıştırılmadı.

## 0. Hüküm

**KÜÇÜK REVİZYON (tanı turu olarak), BÜYÜK REVİZYON (herhangi bir "doğrulama" çıkarımı için).** Tur V2b hakem sorularını ciddiyetle yanıtlıyor. En değerli bulgu "kod hatası yok" eleme deneyi; en tehlikeli yorum, ETABS'in burulma boyuna donatısını talep olarak okumak. Pilot öncesi zorunlu iki şey: burulmanın ACI minimumlarıyla birlikte kodlanması ve D/C ≈ 1'de uygun tasarım(lar).

## 1. B1/B1b ve PatLLF (soru 1)

- Kök neden iddiası **alt yüz için** kanıtlı (PatLLF 0'da moment ve As eşit). Tüm B1 için değil: mid P00'da B1 hâlâ KALDI (burulma).
- "PatLLF payı doğrusal" sözü raporun kendi tablosuyla çelişir: 0,75 ve 1,0 payları 21,37/38,03 (G01) ve 10,76/19,09 (G02), oran 0,56 = 0,75². Pay yaklaşık PatLLF² ile ölçekleniyor (3 nokta; ÇIKARIM). Tüm-yüklü G01'de de +%37 pay görülmesi, payı "desen" diye adlandırmayı sorunlu kılar. ETABS mekanizması BİLİNMİYOR; "çift sayım" yazılmamalı.
- **PatLLF = 0 kuralı olmalı mı?** Mühendislik olarak savunulabilir **yalnız şartla:** kombinasyon kümesi ACI 318-14 6.4.3.2 desenlerini eksiksiz içermeli (açıklık momenti: dönüşümlü; mesnet momenti: bitişik iki açıklık). ETABS'in 0,75'i ACI'nin gerektirmediği iç bir kural olabilir ama bilinmiyor. Post-hoc riski: kural kapıyı geçirmek için seçilmiş görünür. Çözüm: iki koşu birden (P00 birincil / P75 eşlik), kural koşudan önce yazılı, ikisi de raporlanır. Aksi halde hakem "ETABS'in daha az konservatif ayarını seçtiniz" der.
- PatLLF 0,75 ≠ "ACI desen yüklemesi"; ETABS tasarım tercihidir. ETABS kılavuzundan alıntı olmadan bu cümle kurulmaz (bulunamazsa DOĞRULANAMADI).
- B1b mid P00 GEÇTİ'si burulma açığını **grup max'i** ile gizliyor: B1 yüz bazlı 0,44–1,03 KALDI iken B1b 1,0000. Nihai mid donatısı yeterli, eleman-bazlı hesap yetersiz; B1b tautolojik.

## 2. Burulma: T1 mi, kısıt mı? (soru 2)

**En önemli teknik gözlem (kendi hesabım; ÇIKARIM, yüksek olasılık).** f'c = 30 MPa (eşik değerinden geri çözüldü), Tu = 3,04 kN·m, 300×350 için talep-bazlı A_l ≈ 100 mm²; ETABS'in 459 mm²'si ise ACI 9.6.4.3 minimumuna (≈ 0,42√f'c·A_cp/f_y − 0,125·p_h ≈ 457 mm²) karşılık geliyor. ETABS, Tu ≥ φT_th olunca **minimum burulma donatısı** koyuyor: eşiği %5 aşan tasarım +%35–40 boyuna donatı alıyor. Bu bir basamaktır. Raporun T1 tarifi (talep-bazlı A_l) tek başına ETABS'i **yakalamaz**; 9.6.4.2 ve 9.6.4.3 minimumları kodlanmalı.

**Hangisi savunulabilir?**
- *ACI 22.7.3.3 azaltması:* Tu'yu en çok φT_cr = 11,50 kN·m'ye indirir; Tu = 3,04 zaten altında → azaltma bağlayıcı değil; "uyumluluk burulması" ifadesi burulmayı ihmal etmeye **yetmez**. İhmal için Tu ≤ φT_th (22.7.4.1) gerekir. Eşiğin altına inmek için çatlamış burulma rijitliği modellenebilir; hem FEM hem ETABS'te uygulanmalı, kimlik baz çizgisini yeniden kurar, ACI atfı doğrulanmadı: şimdilik **duyarlılık** olarak ek materyal.
- *Eşik aşımını kısıt yapmak:* ACI'de böyle bir gereklilik yok; arama uzayını yapay daraltır (BG2 şişer). Yalnız kampanya dışı tanı için kabul.
- *T1:* doğru yol. Kapsam: eşik testi, minimum + talep (max), üst/alt dağıtım, etriyeye A_t/s, birleşik kesme-burulma kesit sınırı (22.7.7.1), Tu azaltması yok (muhafazakâr beyan). Lifin burulma katkısı sıfır.
- *Optimizer etkisi:* basamak maliyet yüzeyinde süreksizlik yaratır; meta-sezgiseller kaldırır, ama makale anlatmalı. Optimizer'ın BG2'yi eşik altında tutma eğilimi gerçek mühendislik davranışıdır; T1'siz program yapay ucuz, ETABS'te yetersiz tasarım üretir.
- **Önemli eksik:** burulma zarfı yalnız gravite oturumunda (96 satır = 4×24×G). Rüzgârda burulma ve eşik aşımı bilinmiyor; "big aşmıyor" W için bilinmez. T1 öncesi W zarfı çıkarılmalı.
- ETABS tasarım Tu'su doğrudan okunmadı; "ETABS Tu ≈ FEM Tu" ÇIKARIMDIR.
- **Tavsiye:** T1 uygulansın, tek DLL = J + T1; sonra V2a/COMBO bit-bit kuvvet regresyonu ve V2b-B1/B1b/B2 yeniden.

## 3. J düzeltmesi (soru 3)

- Düzeltme küçük (%0,2) ve tek amaçlı (FEM↔ETABS kimliği); FE4 farklarını ~100 kat düşürmesi V2b'nin "J müdahale deneyi" bulgusunu doğruluyor.
- 1,00208 sabiti empirik; ETABS 22.6.0'a özgü, ETABS J'si sayısal olabilir. "Bağımsız kontrol" aynı yazılım ve kesit ailesinden: **iç tutarlılık** kontrolüdür. ETABS eşleşmesi için yeterli; "FEM J doğrudur" için değil: Saint-Venant serisi referanstır, 1,00208 onu %0,2 saptırır, açıkça yazılmalı. Eşik yakınında (Tmax/eşik ≈ 1 ± %0,5) kararı çevirebilir: bu tasarımlar sayılmalı.
- Makalede: "ETABS 22.6.0 ile model uyumu için burulma sabiti 1,0021 ile ölçeklendi; fark ≤ %0,012 (24 kesit); tasarım kuvvetlerine etkisi ≤ %0,5." Sürüm bağımlılığı beyan edilir.
- "DLL değişimi sonrası eski GEÇTİ yerine geçmez" kuralı doğru ve gerekli; J+T1 DLL'sinde yeniden uygulanır. Koşu günlüğü üçlü SHA taşır (kapı, DLL, tasarım).
- 1e-9 toleransı (EK-2) ETABS tablo duyarlığına (1 mm²) uymaz (1,000001; 1,00000077). Geçmişe dönük değiştirmek kural esnetmesi sayılır; **ileriye dönük** yuvarlama-duyarlı tolerans yeni kapı dosyasında yazılır; eski sonuçlar gürültü notuyla kalır.

## 4. CD2b ve CD2 dili (soru 4)

- V2b'de "CD2 pratikte zararsız" demiştim; V2c bunu kısmen çürüttü: ihlal ETABS D/C 0,477'de (kritik 0,83'ün %57'si), yön güvensiz ≤ %6,4. **Geri çekiyorum:** marj > %10 iken geçerli bir söz; kritik D/C ≈ 1 optimumlarda aynı oransal fark kapasiteyi %6 abartabilir.
- 2×2: kritik D/C farkı SDC'den (+%1,2), çerçeve tipi atamasından değil; V2b karışma itirazı kapanmış. Mid tek tasarım, G ve W: genelleme yok.
- Makale dili: "Kolon D/C, kritik satırda ETABS ile uyumlu; kritik olmayan satırlarda program en çok %6,4 düşük; neden çözülmedi (ETABS Cm/δns/βdns otomatik). Nihai doğrulama ETABS D/C'siyle yapılmıştır."
- Eksik: aktif kısıtta (0,9–1,0) uygun tasarım yok; `min` uygun değil. Oran orada bilinmeden "optimum ETABS'te sağlar" denemez.

## 5. Kampanya/pilot öncesi eksikler, yasak iddialar (soru 5)

**Eksikler:** (1) J + T1 tek DLL ve yeni kimlikler; (2) W oturumunda burulma zarfı; (3) ACI 6.4.3.2 desen tamlık testi ve PatLLF kılavuz atfı; (4) ≥ 4 uygun, D/C 0,9–1,0 yakın tasarım + lifli kesit karşılaştırma kuralı; (5) GATES_V4 koşudan önce, harici zaman damgalı (Gemini commit), günlükte kapı/DLL/tasarım SHA'ları; (6) ETABS TTrnRebar / B2'de burulma etkisi; (7) V3 raporlama kuralı: P00 birincil, P75 duyarlılık, max(program, ETABS) yeniden maliyet.

**Yasak iddialar:** ETABS ile (bağımsız) doğrulama; "PatLLF çift sayımdır"; "program güvenlidir"; "burulma ihmal edilebilir" (mid BG2'de eşik aşıldı); "uyumluluk burulması nedeniyle azaltıldı"; "J fiziksel olarak doğrulandı"; "SDC etkisiz"; "CD2 zararsız"; "kapılar önceden kaydedildi"; "B1b GEÇTİ = alt donatı yeterli"; V2c sayılarının makale bulgusu olarak kullanımı.

## 6. IA kararları için tavsiye

1. **PatLLF:** P00 birincil + P75 zorunlu eşlik; kural koşudan önce yazılı; desen tamlık testi önşart.
2. **T1:** uygula (minimum burulma donatısı dahil); tek DLL = J + T1. Eşik-kısıtı yalnız geçici.
3. **`104234048fc5`:** "hesap yok" yanıtı gelirse "KAPATILDI: kaynak belirlenemedi" kaydı yeterli; makalede kullanılmaz, silinmez; "aktarma hatası" varsayılmaz.

## 7. İç Critic ile uyum / ayrışma

- Uyum: PatLLF karesel/doğrusal çelişkisi, burulma basamağı (minimum donatı), W zarfı eksikliği, D/C ≈ 1 eksikliği, üç IA kararı.
- Ayrışma: iç Critic eşik-kısıtını "geçici yedek" kabul ediyor, ben yalnız kampanya dışı tanıda kabul ederim; J modifikatörünü iç Critic "atıf bulunmadan önerilmez" diyor, ben duyarlılık olarak ek materyale uygun görürüm; V2b'deki "CD2 zararsız" yargımı geri çekiyorum.
