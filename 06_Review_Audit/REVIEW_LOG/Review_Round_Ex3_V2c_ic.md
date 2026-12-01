# Review Round Ö3 V2c: İç Critic raporu (2026-11-23)

**Rol:** İç Critic (CRITIC_PROMPT). **Kapsam:** `04_Results/ex3/v2c_diag/` (V2C_REPORT, GATES_V3, V2C_GATES, V2C_J_TABLE, `torsion_envelope.csv`, `v2c_cd2_2x2.csv`), `EX3_SPEC.md` §20 (+ §5.5/R2 satır 141), `PROGRAM_CHANGE_REQUESTS.md` PCR-Ö3-J/T1, `Ex3ModelJ/Ex3Torsion.vb`, `Review_Round_Ex3_V2b_ic/_dis`. ETABS kullanılmadı; yalnız dosyalar okundu, aritmetik yeniden hesaplandı. **Etiketler:** GÖZLEM (dosyadan yeniden hesaplandı), ÇIKARIM, BİLİNMİYOR.

## 0. Karar

**KOŞULLU ONAY (tanı turu olarak), REVİZYON TALEBİ (kampanya/pilot kapısı için).** V2c iyi iş: B1/B1b'nin iki katmanını (ETABS PatLLF + burulma boyuna donatısı) ayırdı, "kod hatası yok" eleme deneyini yaptı (ETABS Mu → program As, oran 0,9988–1,0014), negatifleri sakladı, "bağımsız doğrulama değildir" dedi. Ancak (a) PatLLF "kök neden" sözü kanıtın ötesine geçiyor ve raporun kendi tablosuyla çelişen bir "doğrusal" ifadesi var; (b) burulma tanısı doğru yönde ama **mekanizma yanlış okunmuş olabilir**: ETABS'in +230 mm²'si talep-bazlı değil, **minimum burulma donatısı basamağıdır** (§2); (c) burulma zarfı yalnız G oturumunda hesaplanmış; (d) D/C ≈ 1 civarında hiç uygun tasarım yok. Pilot/kampanya başlatılamaz.

## 1. B1/B1b: PatLLF gerçekten kök neden mi? (soru 1)

**Doğrulananlar (GÖZLEM).** PatLLF = 0'da ETABS orta tasarım momenti = FEM analiz momenti (57,54 = 57,54; G02 43,15 = 43,15; G04 45,18 = 45,18) ve big/ort alt yüz B1 kapıları GEÇTİ; B1b mid 1,3044 → 1,0000. Yani PatLLF **alt yüz farkının ETABS-tarafı kaynağıdır** (müdahale deneyi; kabul).

**Kanıtın aşırı okunduğu yerler.**
1. **"Doğrusal" ifadesi yanlış.** Raporun kendi tablosundan: G01 ek pay 21,37 (PatLLF 0,75) ve 38,03 (1,0): oran 0,562; G02 10,76 ve 19,09: oran 0,564; 0,75² = 0,5625. Pay PatLLF ile doğrusal değil, **yaklaşık karesel** (3 noktalı veri; ÇIKARIM; 0,5 noktası yok). ETABS iç formülü BİLİNMİYOR; V2C_REPORT'taki "PatLLF ile doğrusal" cümlesi düzeltilmeli.
2. **G01 (tüm panel yüklü, desen değil) de 57,54 → 78,91 artıyor (+%37).** Tüm açıklıkları yüklü kombinasyonda "desen payı" eklenmesi, payın desen-yükü artışı olarak adlandırılmasını sorunlu kılar; G01 − G02 farkı (25,00) analiz farkıyla (14,39) uyuşmaz; G06 (26,72) hiç değişmiyor. **"Çift sayım" makul ama kanıtlanmadı** (ÇIKARIM). ETABS ACI 318-14 kılavuzundan PatLLF tanımı alıntılanmadı (kural 11: DOĞRULANAMADI).
3. **"Kök neden" ≠ "ETABS karşılaştırma kuralı".** PatLLF = 0'da FEM momentinin ETABS'te yeniden üretilmesi, programın ACI 6.4.3.2 desenlerini **tam** içerdiğini göstermez. G02–G22 kümesi için tamlık testi yok (kritik açıklık momenti: dönüşümlü açıklıklar; mesnet: bitişik iki açıklık; 3B çerçevede her kiriş hattı için); testi yaz.
4. **Post-hoc seçim riski gerçek ama yönetilebilir.** Savunma: (i) mekanizma kanıtı (Mu eşitliği), (ii) P75 yerine geçmeden yanında raporlanıyor, (iii) kural V3 optimum koşularından **önce** yazılıyor (henüz kampanya yok). (iii) için karar şimdi dondurulmalı.

**Tavsiye (karar 1, PatLLF kuralı).** *Birincil* ETABS karşılaştırma ve V3 doğrulama kuralı **P00** (FEM ile aynı kombinasyon kümesi, açık desen). *Zorunlu eşlik:* her V3 optimumu **P75'te de** koşulur ve raporlanır; P75'te D/C > 1 veya As eksik çıkarsa "ETABS varsayılanında yetersiz" etiketiyle ek tabloya girer; "ETABS As ile yeniden maliyet" = max(program, ETABS-P75) **ön kayıtlı** duyarlılık satırıdır. Önşart: desen tamlık testi + ETABS kılavuzundan PatLLF atfı (bulunamazsa DOĞRULANAMADI yazılır). Makale cümlesi: "ETABS 22.6.0, PatLLF = 0 (açık desen kombinasyonları); varsayılan 0,75 ile alt donatı gereksinimi %X daha yüksek". PatLLF = 0,75'in anlamı: ETABS'in otomatik desen-canlı-yük faktörü (varsayılan); elle tanımlı kombinasyonlarda (G01 dahil) etkili olmasının nedeni BİLİNMİYOR.

**B1b sınırı (GÖZLEM).** mid P00'da B1 hâlâ KALDI (0,603–1,005; 0,437–1,025) ama B1b GEÇTİ: grup zarfı donatısı ETABS'in burulmalı talebini karşılıyor. Nihai mid donatısı ETABS'te yeterli; güvensiz olan eleman-bazlı *gerekli* As. B1b tautolojik (grup max) olduğundan "B1b GEÇTİ = program güvenli" okunamaz; optimizer BG2'yi küçültürse grup max burulma payını kapatmayabilir (min: B1b 3,64).

## 2. Burulma (soru 2)

**Yeniden hesap (kendi aritmetiğim; ÇIKARIM).** f'c = 30 MPa (eşik 2,892 kN·m'den geri çözüldü: √f'c = 5,478). Mid BG2 300×350, Tu = 3,043 kN·m için talep-bazlı ACI 22.7.6: A_o = 0,85·A_oh ≈ 46 400 mm², At/s = Tu/(φ·2·A_o·f_yt) ≈ 0,10 mm²/mm, **A_l ≈ At/s·p_h ≈ 100 mm²**. ETABS TLngRebar = **459 mm²** (G10). ACI 9.6.4.3 minimumu: A_l,min = 0,42√f'c·A_cp/f_y − (At/s)·p_h·f_yt/f_y, At/s ≥ 0,175·b_w/f_yt = 0,125: 575 − 0,125·(~930) ≈ **457 mm²** ≈ ETABS 459. Sonuç (yüksek olasılıklı ÇIKARIM): ETABS'in +230 üst/+230 alt mm²'si Tu talebinden değil, **Tu ≥ φT_th olunca devreye giren minimum burulma donatısından** gelir. Sonuçlar: (i) eşik aşımı %5 (3,043/2,892) iken etki +%34–40 donatı: **basamak (cliff)**; (ii) T1 yalnız talep-bazlı A_l, A_t/s olarak yazılırsa ETABS'le **yine eşleşmez** (≈100 vs 459); ACI 9.6.4.2 ve 9.6.4.3 minimumları şart; (iii) B2 (kesme) kıyasında etriye A_t/s etkisi de var (ETABS TTrnRebar okunmadı).

**Savunulabilir seçenek: PCR-Ö3-T1 (kod), aşağıdaki kapsamla; eşik aşımını kısıt yapmak SAVUNULAMAZ.**
- *Kısıt yapmak:* ACI eşik aşımını yasaklamaz; aşıldığında minimum + talep donatısı verilir. Kısıt, optimizer'ı BG2'yi gereksiz büyütmeye iter, "ACI-uyumlu optimum" yerine ACI'nin istemediği ek koşul üretir; makalede gerekçelendirilemez. Yalnız T1 hazır olana dek geçici yedek; kampanyada kullanılmaz.
- *Kompatibilite azaltması (ACI 22.7.3.3):* Tu en çok φT_cr = 11,50 kN·m'ye azaltılabilir; burada Tu = 3,04 < φT_cr: azaltma **bağlayıcı değil**, burulma tasarımını ortadan kaldırmaz. "Uyumluluk burulması olduğu için ihmal" gerekçesi mid BG2 için **geçersiz** (ihmal ancak Tu ≤ φT_th ile). Çatlamış burulma rijitliği (J azaltması) hem FEM hem ETABS'te uygulanırsa Tu düşer; fakat baz çizgisini bozar ve ACI atfı doğrulanmadı (BİLİNMİYOR): kampanya öncesi önerilmez, ek-materyal duyarlılığı olabilir.
- *T1 kapsamı:* Tu zarfı **G ve W** (W eksik, §5), eşik testi φ0,083λ√f'c A_cp²/p_cp, eşik üstünde minimum + talep (max), üst/alt yarı yarıya, etriyeye A_t/s eklenmesi, 22.7.7.1 birleşik kesit sınırı; **Tu azaltılmaz** (muhafazakâr; "22.7.3.3 kullanılmadı" beyanı). Kod değişikliği: IA onayı + PCR.
- *Optimizer etkisi:* eşik ∝ A_cp²/p_cp; BG2 küçüldükçe eşik düşer, Tu kolon-kiriş rijitlik oranından gelir; optimizer minimum burulma basamağından kaçınmak için BG2'yi büyütebilir veya basamağı öder: bu gerçek mühendislik davranışıdır. T1'siz program basamağı hiç görmez, ETABS doğrulamasında sistematik güvensiz sapma üretir. `min` tasarımında 18/24 kiriş eşik üstü (G; uygun olmayan tasarım).
- *Lifli kiriş:* lifin burulma katkısı ETABS'te yok, programda sıfır alınır; beyan edilir.

**Karar 2 (T1) tavsiyesi: EVET; tek DLL revizyonu = J + T1**, kampanya yalnız bu DLL ile. T1 FEM kuvvetlerine dokunmaz: V2a/V2b-COMBO kimlikleri için J DLL çıktılarına karşı **bit-bit kuvvet regresyonu** yeterli; B1/B1b/B2 yeni kimlikle (P00 ve P75) yeniden koşulur. Kabul ölçütü (önceden yaz): mid/ort/big P00 B1 yüz bazlı 0,98–1,10 ve eşik üstü kirişlerde (E25/26/29/30) ETABS TLngRebar ↔ program A_l ±%2.

## 3. J düzeltmesi (soru 3)

- **Kalibrasyon kuralı.** 1,00208, ETABS 22.6.0 GetSectProps'a uydurulmuş ölçek; yazılım-kimliği aracıdır, fiziksel doğruluk değil (rapor söylüyor: iyi). Oran yayılımı ±%0,011 (24 kesit) çok dar: ETABS J'si sabit oranlı sayısal sapma gibi (ÇIKARIM). Kalibrasyon (4 kesit) ve doğrulama (20 kesit) **aynı yazılımdan, aynı boy-oran ailesinden**: "bağımsız fiziksel doğrulama" değil, havuz-içi tutarlılık testi. Pilotta havuz dışı boy-oran çıkarsa jprobe tekrarlanır.
- **Makale dili (öneri):** "Burulma sabiti J, ETABS 22.6.0 ile model eşleşmesi için dikdörtgen Saint-Venant serisinin 1,0021 ile çarpımı olarak alınmıştır (24 kesitte ETABS J'sinden sapma ≤ %0,012); düzeltme fiziksel iyileştirme değil yazılım eşleşmesidir; burulma kuvvetini ≤ %0,5 etkiler." "ETABS'e göre kalibre edildi" yazılır, "doğrulandı" yazılmaz; seri kapalı-form referanstır ve 1,00208 onu %0,2 uzaklaştırır: açık yaz.
- **Bağımsız kontrol yeterli mi?** ETABS eşleşmesi için yeterli, "FEM J doğru" için konu dışı. Burulma eşiği basamak olduğundan Tu'nun ≤ %0,5 oynaması eşik yakınında (Tmax/eşik ∈ [0,995; 1,005]) kararı çevirebilir: pilotta bu tasarımlar sayılıp bildirilir.
- **"DLL değişimi sonrası eski GEÇTİ yerine geçmez":** doğru; **J+T1 DLL'si için tekrar uygulanır** (`-J` kimlikleri yalnız J DLL baz çizgisidir). Güçlendir: koşu günlüğü kapı dosyası + DLL + tasarım dosyası SHA'larını taşır (V2c'de kapı dosyası koşudan sonra yazıldı; V3'te böyle olmamalı).
- big V2b-B1b 1,00000077 ve ort P00 B1b 1,000001 KALDI: ETABS tablosu 1 mm² duyarlıkta, 1e-9 toleransı bu veriye uymaz. **Geçmişe dönük oynatma yok**; GATES_V4'te ileriye dönük yuvarlama-duyarlı tolerans (ör. +%0,1) yazılır; eski KALDI'lar "yuvarlama gürültüsü" notuyla kalır. Oran 1,0000 iken "GÜVENSİZ" etiketi (V2C_GATES §1, ort G+W) yanıltıcı: etiket eşiği de tolerans taşımalı.

## 4. CD2b ve CD2 dili (soru 4)

GÖZLEM: CD2b mid G KALDI (0,939; ETABS D/C 0,477, program 0,448; kritik 0,830'un %57'si), mid_sdcD G KALDI (0,937), mid W GEÇTİ (0,962), diğerleri GEÇTİ. 2×2: kritik D/C'yi yalnız SDC değiştirir (G 0,8304 → 0,8407, +%1,2); çerçeve tipi ataması etkisiz → V2b "karışma" itirazı **kapandı**.
- **Yorum.** İhlaller kritik satırlarda değil, yön güvensiz ≤ %6,4. Ancak optimum tasarım D/C ≈ 1'e oturur; önemli olan 0,9–1,0 aralığıdır. Elimizde yalnız mid W (0,91; CD2b 0,962) ve uygun olmayan `min` (1,36) var: **aktif kısıtta program/ETABS D/C uyumunun üst sınırı örneklenmedi**.
- **Makale sınırlama dili (öneri):** "Kolon D/C, ETABS ile kritik satırda uyumlu (CD3), kritik olmayan satırlarda program D/C ETABS'ten en çok %6,4 düşük bulundu; neden çözülmedi (ETABS Cm, δns, βdns 'program determined'). Nihai tasarımlar ETABS'te yeniden analiz edilmiştir ve raporlanan D/C ETABS D/C'sidir." "CD2 zararsız" ve "SDC etkisiz" yazılmaz.
- **Önlem:** ETABS D/C ≤ 1 nihai kapı; program kısıtına güvenlik payı (ör. D/C ≤ 0,94) yalnız aktif-kısıt pilotu gerekçelendirirse (ön kayıtlı yedek).

## 5. Pilot/kampanya öncesi eksikler, yasak iddialar (soru 5)

**Eksikler (öncelik sırasıyla):**
1. **Burulma zarfı yalnız G oturumunda** (`torsion_envelope.csv`: 96 satır = 4 tasarım × 24 kiriş × G). W oturumunda burulma/eşik aşımı hesaplanmadı; "big hiçbirinde aşmıyor" yalnız G için. W B1 alt 0,437 buna bağlı olabilir. T1'den önce W zarfı gerekir.
2. **J + T1 tek DLL**, ardından kimlikler (P00 ve P75) yeniden.
3. **Desen tamlık testi** (ACI 6.4.3.2) ve PatLLF kılavuz atfı.
4. **Uygun tasarım sayısı 3**, hiçbiri aktif kısıtta değil. ≥ 4–6 uygun, D/C 0,9–1,0 yakın tasarım (ölçekleme/seçimle) + lifli kesit karşılaştırma kuralı (ETABS'te lif yok).
5. **Kapı dosyası:** GATES_V4 koşudan önce, Gemini commit'iyle; günlükte SHA.
6. ETABS TTrnRebar/B2'de burulma etkisi ve ETABS Tu'nun doğrudan okunması yapılmadı.

**Yasak iddialar:** "ETABS ile doğrulandı / bağımsız doğrulama"; "PatLLF çift sayımdır"; "program ETABS'ten güvenli/muhafazakâr"; "burulma ihmal edilebilir / ACI 22.7.4.1 ile ihmal" (mid BG2'de eşik aşıldı); "ETABS'te burulma tasarımı kapalı" (yanlış, düzeltildi); "uyumluluk burulması nedeniyle Tu azaltıldı" (azaltma bağlayıcı değil); "J fiziksel olarak doğrulandı"; "SDC etkisizdir"; "CD2 zararsızdır"; "kapılar önceden kaydedildi"; "B1b GEÇTİ = alt donatı yeterli"; herhangi bir V2c sayısı makale bulgusu.

## 6. IA'ya kalan 3 karar: net tavsiye

1. **PatLLF kuralı:** P00 birincil (kimlik + açık desen), **P75 zorunlu eşlik** ve ön kayıtlı duyarlılık (max(program, ETABS-P75) yeniden maliyet); önşart desen tamlık testi; karar V3 koşusundan önce GATES_V4'e dondurulur.
2. **T1:** EVET; tek DLL = J + T1; minimum burulma donatısı ve W zarfı dahil; Tu azaltması yok; eşik-kısıtı yalnız geçici yedek.
3. **`104234048fc5`:** "hesap yok / bilmiyorum" yanıtı yeterli; kayıt **"KAPATILDI: kaynak belirlenemedi, hiçbir hesaba bağlanamaz, kullanılmaz"** diye kapatılır (silinmez). Makalede yalnız `fa3d1d2f…` ve "harici zaman damgası yok" beyanı geçer. IA yanıtı olgu kanıtı sayılmaz; "aktarma hatası" varsayılmaz.
