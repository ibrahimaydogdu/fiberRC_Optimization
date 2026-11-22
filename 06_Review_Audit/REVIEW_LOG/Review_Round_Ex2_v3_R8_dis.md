# Dış hakem turu: Ö2 V3, R8 gravite ölçek testi (2026-11-20)

Rol: dış hakem (yapısal / betonarme çerçeve optimizasyonu, ACI 318-14, ETABS OAPI). Girdiler: `EX2_VALIDATION_REPORT.md` §8–§10, `EX2_V3_PLAN.md`, `r8_gscale/s*/` (P ve F0 için `*_columns_A_nonsway_vs_code.csv`, `console.txt`, `tables_*`). Yalnız okundu; başka dosya değiştirilmedi.

**KARAR: KÜÇÜK REVİZYON** (ek materyal düzeyinde). R8 değerli ve yeterince ince bir "eşik konumu" kanıtıdır; ancak iddia daraltılmalı, iki eksik (program tarafının aynı k ile yeniden çalıştırılmaması, tek kolon/tek eşik) kapatılmalı ya da açıkça yazılmalıdır.

## (1) R8, ACI 6.2.6 kararı için yeterli bağımsız tutarlılık kanıtı mı?

Kısmen. Güçlü yanı: P için ETABS eşiği (1,035; 1,040] aralığında, program kritik çarpanı 1,0375; F0 için (1,045; 1,050] aralığında, program 1,0467. Her iki durumda program değeri ETABS aralığının içinde, aynı kolon (C_Inter_S1, E2/E3) ve aynı kombinasyonlar (PC03/PC04) sınırlayıcı. Sınır konumunun dar bir aralıkta tutması şundan dolayı anlamlıdır: δns = 1/(1 − Pu/0,75Pc) ve program oranı 1,38 iken eşik, Pu/(0,75Pc) = 0,2754'ten 0,2857'ye (1,4 sınırı) k ≈ 1,0375 ile çıkar. ETABS eşiğinin ±%0,25 içinde aynı k'yı vermesi, o kolon ve kombinasyon için Pu/(βdns-EI'den gelen Pc) oranının iki tarafta ~%0,3 içinde uyuştuğunu gösterir. Bu, Z1'in "boş eşleşme" eleştirisini (12/12, ETABS O/S yok) büyük ölçüde giderir: artık O/S bilgisi içeren bir sınama var.

Sınırları (rapora yazılmalı):
- **a) Program tarafı k ile yeniden hesaplanmadı.** `s*/…_columns_A_nonsway_vs_code.csv` içinde `prog626_code` k = 1,00'dan 1,05'e değişmeden 1,3800 (P) ve 1,3755 (F0) kalıyor; yani program 1,0375/1,0467 değerleri, `analysis4` §12.3'teki ayrı bir hesaptan (doğrusal çarpan) geliyor. Karşılaştırma "ETABS ölçek koşusu ↔ programın k = 1,0 oranından çıkarılmış çarpan" biçimindedir. Bu geçerli bir karşılaştırma (δns, k ile Pu üzerinden tam hesaplanır), ama tabloda bu sütunun sabit kalması okuru yanıltır; 10/12 "agreement" satırının (k = 1,04 P) neden 10/12'ye düştüğü (ETABS O/S, program 1,38 < 1,4) de metinde açıklanmalı: o satır, eşik aralığında beklenen ve çelişki olmayan sonuçtur. Önerim: program tarafını her k için gerçekten yeniden çalıştırıp (ya da programın δns'ini k'nın fonksiyonu olarak raporlayıp) `agreement` sütununu ona göre yeniden üretmek.
- **b) Tek eşik noktası.** O/S ikilidir; δns eğrisinin yalnız 1,4 düzeyini sınar. 1,4 dışındaki δns büyüklükleri (ör. 1,2 ya da 1,3) ve eşik dışındaki kolonlar sınanmadı. Etkiler birbirini götürebilir (Pu ve Pc/EI/βdns farkı); eşik konumu tek bir birleşik niceliği ölçer.
- **c) Yalnız bir kolon ve iki kombinasyon.** Eşik ilk aşan kolon tarafından belirlenir; diğer kolonların ETABS marjı bilinmiyor.
- **d) Aralık genişliği ±%0,25–0,5.** 0,005'lik adım yeterli ayrımcılık sağlıyor ama "1,0375 doğrulandı" ifadesi yazılamaz.
- **e) ETABS D/C O/S'de sayı üretmeyi sürdürdüğü için** (adım düzgün), D/C O/S durumunda kanıt sayılmaz (zaten raporda var).
- **f) Aynı ETABS yorumu üzerine kurulu.** ETABS'in Cm, βdns (sürekli yük oranı) ve EI (0,4EcIg/(1+βdns)) varsayımları programın kodlanmış kuralıyla aynı çıkıyor olabilir; ölçek testi bunları ayrıştırmaz (hepsi k ile birlikte ölçeklenir, βdns k'dan bağımsız).

**Güvenle yapılabilecek iddia:** "ACI 6.2.6 narinlik sınırı (δns ≤ 1,4) için, P ve F0'da kritik kolon C_Inter_S1'de ETABS ile programın eşik yük çarpanı ±%0,5 içinde uyuşur (P: ETABS 1,035–1,040, program 1,0375; F0: ETABS 1,045–1,050, program 1,0467)."

**Yapılamayacak iddialar:** "δns/Pc/EI/βdns ETABS ile doğrulandı"; "programın narinlik büyütmesi doğrulandı" (genel); "tüm kolonlar için tutarlı"; "marj %4–5 ETABS'le doğrulandı" (yalnız eşik konumu, tek kolon); lifli kirişin ETABS'le doğrulandığı (R8 lif katkısı içermez). F0'daki 6.2.6 eşleşmesi yalnız kolon/gravite tarafıdır, lifle ilgisi yoktur.

## (2) Z1 hâlâ gerekli mi? OAPI'den ara değerler nasıl okunur?

**Zorunlu değil (ek materyal için); ana metin için "doğrulandı" ifadesi aranırsa gerekli.** R8 Z1'in amacını (kararın ETABS ile tutarlılığı) ana hatlarıyla karşılar. Satır satır karşılaştırma (δns, Pc, βdns, EI, Cm) ek kanıt değeri taşır yalnız bir kolon için bile ise; ucuza yapılabilirse yapılmalı, yapılamazsa R8'in yeterli olduğunu yazıp kapatılmalı.

OAPI okuma yolu (belirsiz; doğrulayın, ben ETABS 22.6 şemasını görmedim):
- `s*/tables_*_A/Concrete_Column_Overwrites_-_ACI_318-14.csv` yalnız **girdi/overwrite** sütunlarını taşır (LLRF, LMajor/LMinor, KMajor/KMinor, CmMajor/CmMinor, DnsMajor…; 0 = program belirler). δns/Pc sonucu içermez; bu tablodaki `Dns*` bir sonuç değil, overwrite'dır.
- `Concrete_Column_Design_Summary`, `PMM_Envelope`, `Shear_Envelope`, `Joint_Envelope` da sonuç olarak δns/Pc vermez.
- Öneri: `DatabaseTables.GetAvailableTables` listesini (zaten `Program.vb` 632'de çağrılıyor) "Column" + ("Design" | "Details" | "Magnif" | "PDelta") süzgeciyle tarayıp çıktıyı kaydedin; ETABS arayüzündeki "Design Details → Moment Magnification" bloğu (Cm, δns, EI, Pc) bir veritabanı tablosu olarak yayımlanıyorsa (ör. "Concrete Column Design Details…" benzeri bir anahtar) oradan; yoksa OAPI sonuç alma yolu yoktur. Bu durumda **GUI'den tek kolon (C_Inter_S1, PC03, alt uç) için ekran görüntüsü/elle kayıt** yeter ve "elle okundu, tek kolon" olarak etiketlenir.
- Tablo yoksa dolaylı yol: lu (KMajor/LMajor overwrite) ya da Cm overwrite'ını değiştirerek eşik çarpanını yeniden bulun. Beklenen: Pc ∝ 1/(k·lu)², yani eşik çarpanı bilinen şekilde kayar; program aynı kaymayı vermelidir. Bu ikinci bir noktada δns eğrisinin biçimini ve lu atamasını (net yükseklik) sınar ve görece ucuzdur (6–8 ETABS koşusu).
- Dar eşik için ikiye bölme: P için 1,035–1,040 ve F0 için 1,045–1,050 aralığını 0,001'e kadar inceltmek 4 koşuyla sonuç verir (±%0,05).

## (3) İş sırası önerisi

1. **Önce** R8'in küçük düzeltmeleri (program tarafı k ile yeniden çalıştırma / sütun açıklaması, iddia metni, eşik inceltme). Yarım gün.
2. **Sehim bacağı** (P, F0, F0Z; etiket ETABS-EŞLEMELİ). Ö2'de g5 bağlayıcı kısıt (ℓ/480, Ie zarfı) ve kampanya 4 sonuçlarını belirleyen kısıt olduğu için, ETABS ile dayanım bacağı kadar önemli; sehim bacağı yoksa "P ETABS'te yeniden analiz edildi" cümlesi eksik kalır. ETABS kiriş sehimi (çatlamış kesit Ie, desenli yük, uzun süreli çarpan) ile program tanımı arasında mutlaka bir model farkı çıkacağından, ne tür karşılaştırma yapıldığı (ETABS lineer elastik + Ie(Branson) elle uygulanmış mı, ETABS "cracked" kesit özellik çarpanları mı) baştan tanımlanmalı.
3. **S2** (deney / fR verisi). Lif tarafının asıl boşluğu bu; Ö2'de zaten ek materyal olduğu için ana metni geciktirmez ama Ö1 ve Ö3'ün lifli iddiaları buna bağlı; S2 sonuçsuzsa Ö1/Ö3 lifli tasarımlar "model çıktısı" olarak etiketlenir.
4. **Ö1 V3**: ana metin örneği (3B, 116 eleman, deprem); ETABS kuvvetleriyle doğrulama burada en kritik; Ö2'de edinilen dersler (desen kuvvetleri, 6.2.6, çubuk seçimi, kesme kritik kesiti) doğrudan taşınır. Ö3 (rüzgâr, yalnız gravite+rüzgâr) daha basittir; ana metinde ağırlığı ve Ö1'in riski düşünülürse Ö1 V3 Ö3'ten önce yapılmalı.
5. **Ö3 V3** en sonda.

## (4) Ek duyarlılık gerekli mi?

Gerekli olanlar (ucuz):
- R8 eşik inceltmesi (±%0,05) ve ikinci nokta (lu veya EI ±%5 ya da Cm değişimi). EI ±%5 duyarlılığı `analysis4`'te "araçta yok" diye açık; R8'e eklenebilir: ETABS'te `DnsMajor/DnsMinor` overwrite'ı ya da modifier ile.
- P ve F0 için 6.2.6 marjı küçük (%4–5); EI ±%5 ve düzlem dışı k = 1,2 duyarlılığı yapılmalı, çünkü kampanya 4'ün en iyileri g6 sınırına yakın ve bu marjın EI varsayımıyla sıfırlanması mümkün (EI %5 düşse Pc %5 azalır, δns eşiği ≈ %5 yakın k kayar). Bu sonuç program tasarım kararına (en iyilerin geçerliliği) etki eder; bu nedenle ek materyalde "6.2.6 marjı EI ±%5'e duyarlıdır" yazılmalıdır.
- Kesme/eğilme/sehim ölçek testi (rapor §10 sınırlama iii) yapılmadı; sehimin g'ye lineer duyarlılığı bilindiğinden gereksiz, yazmak yeter.

Gerekli olmayanlar: ölçek adımını 0,005'ten aşağı sonsuza inceltmek; tüm kolonlar için ayrı eşik ölçmek (yalnız en kritik 2 kolon yeterli).

## Madde madde zorunlu düzeltmeler (KÜÇÜK REVİZYON)

| No | Düzeltme |
|---|---|
| R1 | §10'a "program tarafı k ile yeniden hesaplanmadı; 1,0375/1,0467 `analysis4` §12.3'ten" açıkça yazılsın; CSV `prog626_code` k'dan bağımsız (1,3800/1,3755). |
| R2 | İddia cümlesi daraltılsın: "eşik çarpanı konumunda ±%0,5 tutarlı; tek kolon; δns/Pc ara değerleri karşılaştırılmadı". "doğrulandı" kullanılmasın. |
| R3 | Z1 durumu: R8 sonrası "KISMEN KAPANDI (eşik konumu)"; satır satır karşılaştırma ana metin için hâlâ tercih edilir; OAPI tablo anahtarı taraması sonucu kaydedilsin (var/yok). |
| R4 | 10/12 ve 12/12 "agreement" sütunu k = 1,04/1,05 satırlarında okuyucuya açıklansın veya yeniden tanımlansın (eşik aralığında beklenen ayrışma). |
| R5 | Eşik inceltme ve ikinci nokta (lu veya EI) yapılsın ya da sınırlama olarak yazılsın. |
| R6 | EI ±%5 duyarlılığı: 6.2.6 marjı %4–5 olduğundan ek materyale bir cümle/satır (ya da koşu) eklensin. |
| R7 | Ana metin yasakları değişmedi: "ETABS δns'i doğruladı", "ETABS lifli kirişi doğruladı", "ACI uyumlu", "tüm optimumlar ETABS'te analiz edildi" yazılamaz. |
