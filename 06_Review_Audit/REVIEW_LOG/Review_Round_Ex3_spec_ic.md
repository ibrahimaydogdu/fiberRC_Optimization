# Review_Round_Ex3_spec_ic.md — İç Critic denetimi: `EX3_SPEC.md` v0.1 (Örnek 3, N&C 2022, 3B 42 eleman)

**Tarih:** 2026-11-21 · **Denetleyen:** iç Critic (alt ajan) · **Denetlenen:** `03_Code_Execution/EX3_SPEC.md` v0.1 · **Kaynak çapraz kontrolü:** `Sources/tez_sonuç tablo grafik/Referans örneklerin makaleleri/2022_referans örnek_3.pdf` (SHA-256 76f7e35b15cfb7392b63… = spec'teki değerle başlangıç eşleşti; tam hash yeniden hesaplanmadı), `pdftotext -layout` çıktısı bu turda yeniden üretildi; `01_Literature/THESIS_EXAMPLE_DATA.md`; `EX2_SPEC.md`; `EX1_SPEC.md`. Hiçbir dosya değiştirilmedi (bu rapor hariç); git kullanılmadı.

## KARAR: KOŞULLU ONAY

Kaynak tablosu dürüst ve büyük ölçüde doğru; uydurma sayı bulunmadı. Kodlamaya geçmeden önce aşağıdaki **zorunlu (Z)** maddeler spec'e işlenmeli; **öneri (Ö)** maddeleri V0 sonrası kapanabilir.

---

## 1. Kaynak tablosu (§0) çapraz kontrolü

| Kalem | Bulgu |
|---|---|
| 0.1, 0.3 (Tablo 1), 0.4 (Denk. 1–4), 0.5, 0.6, 0.7, 0.8, 0.9 (Tablo 3), 0.10, 0.14, 0.15 | PDF metninde **teyit edildi**; sayfa numaraları (65/66/67/68) sayfa altbilgi işaretleriyle uyumlu. Alıntılar ≤ 25 kelime ve metinle aynı. |
| 0.5 "altı kombinasyon" | Kaynak: "Expressions (2)(3)(4) … in both x and y … six combinations" = 3 denklem × 2 eksen. **Kaynakta ± ayrımı yok** (spec bunu dürüstçe yazmış). Spec'in ±x/±y dört durumu kaynaktan geniştir; sorun değil, ama "N&C ile aynı kapsam" denmemeli (bkz. 3.5). |
| 0.3 Tablo 1 | pdftotext tabloyu karıştırıyor (etiket/değer sütunları ayrışmış; "Dead load on first floor 0.92 kN/m² 0-5 m" satırı çıkarım artefaktı). Spec "KISMEN" demiş; **doğru etiket**. 0.92 = 0–5 m bandı, 1.01 = 7 m: kat 1 (3,5 m) ve çatı (7 m) için okuma uyumlu. |
| 0.11 (Tablo 9 dipnotu) | Metinde bire bir var ("Interior and exterior beams of each group get the same cross section", s.68). Tablo 4'te B1=B2 ve B3=B4 kesitleri aynı (20×35, 20×30); dolayısıyla D-1 N&C kararı kaynakla tutarlı. |
| 0.12 (grup 1 = 6 m) | ÇIKARIM etiketi doğru. Ek destek: Tablo 3'te grup 1 h aralığı (300–600) grup 2'den (250–500) büyük; L/h 6/0,35 = 17,1 ve 5/0,30 = 16,7 tutarlı. Hâlâ V0 ile teyit şart. |
| 0.16 | Tablo 4 değerleri ve Tablo 8 "2631.70" metinde var. Spec'in "Tablo 9 fc' 30 MPa" ifadesi bu turda ayrıca doğrulanmadı (Tablo 9 ayrıştırılamadı) → sayfa/etiket kontrolü V0 öncesi yapılmalı. |
| 0.2 | Şekil 1 metinde yok; kat yüksekliği 3,5 m yalnız THESIS_EXAMPLE_DATA'daki görüntü okumasına ve "7 m" çıkarımına dayanıyor. KISMEN etiketi yerinde. Bu turda şekil görüntüsü **yeniden okunmadı**; V0'da şekil + EDB ile kanıtlanmalı (**Z-1**). |
| Ek gözlem | N&C aynı çalışmada "central plane frame" (2B) çözümü de verir (Tablo 4 "(2D)" satırları). Spec bunu anmıyor; Ö3 yalnız 3B olduğundan sorun değil, ama makalede N&C 3B tasarımı ile kıyas yaparken 2B satırlarının kullanılmadığı belirtilmeli (Ö). |
| Uydurma | Bulunmadı. Spec'te ÇIKARIM/VARSAYIM/KARAR etiketleri tutarlı. |

## 2. Değişkenler ve 783 820 800

Doğrulandı: grup 1 h (300–600, adım 50) = 7, b (200–400) = 5 → 35; grup 2 h (250–500) = 6, b = 5 → 30; 6 kolon boyutu × 6 değer = 6⁶ = 46 656; fc' kiriş ve kolon 4 × 4 = 16. 35 × 30 × 46 656 × 16 = **783 820 800** ✓ (≈ 784 M, kaynakla uyumlu). 12 değişken: 4 kiriş + 6 kolon + 2 fc' ✓.

**Not (Z-2):** D-5 kararı (kiriş fc' ∈ {30, 40}) ana seride havuzu 783 820 800 → 2 × 2 × ... = **391 910 400**'e (kiriş fc' 4 → 2) indirir; spec bu sayıyı hiçbir yerde vermiyor ve lifli seride lif tipi/doz değişkenleri havuzu daha da büyütür. Makalede "N&C ile aynı 784 M havuz" denmemeli; her senaryo için havuz büyüklüğü (lifsiz/lifli) tabloda hesaplanarak yazılmalı. Ayrıca lifsiz serinin kiriş fc'sini 25–40 yerine {30, 40} ile kısıtlamak, N&C kutusunu bilerek daraltır; bu, "lifli/lifsiz aynı koşul" için gerekçeli ama **N&C ile kıyas yapılıyorsa beyan edilmeli**; lifsiz 25–40 ek kolu spec'te "ek materyal" diye var (iyi).

## 3. Kararlar D-1…D-7 ve Ö2'den taşınan kurallar

3.1 **D-1** (N&C, 12 değişken): gerekçeli ve kaynağa dayalı; ONAY. Tezle çelişki beyanı doğru.

3.2 **D-2 (rüzgâr kuralı), güvenli yol (istenen madde 6):** Spec'in taslak kuralı (rüzgâr yüzü basıncı × kat payı × cephe genişliği, 1. kat payı 3,5 m, çatı 1,75 m) aritmetik olarak tutarlı (0,92·3,5·12 = 38,64; 1,01·1,75·12 = 21,21; 0,92·3,5·10 = 32,20; 1,01·1,75·10 = 17,68 doğru). Ancak: (a) taban payı (zemin–kat 1 orta noktası) ve kat-1 payının "3,5 m" olması yalnız 0–5 m bandının sabit 0,92 olduğu varsayımına dayanır; (b) emme (leeward) yüzü dahil mi bilinmiyor; kaynakta tek bir "wind load" basıncı var. **Güvenli yol (Z-3):** (i) V0'da EDB'deki rüzgâr desen yüklerini (kat düğüm/alan yükü, yön, toplam taban kesmesi) birincil kaynak yap; spec kuralı yalnız EDB okunamazsa devreye girsin; (ii) EDB ile spec kuralı arasında kat kesmesi farkı > %5 ise **hangisinin ana seri olduğu** sonuç görülmeden yazılı kararlaştırılsın (ön kayıt); (iii) iki sınır duyarlılığı (yalnız rüzgâr yüzü = alt sınır; basınç × (1 + emme oranı) = üst sınır, emme oranı kaynaklı olmadığından "VARSAYIM, ACI/ASCE değil" etiketiyle) ek materyalde, ana seri yalnız birinden; (iv) rüzgârın tasarımı yönetip yönetmediği kontrolü: ilk pilotta D+L kombinasyonlarının mi (1,2D+1,6L) rüzgârlı kombinasyonların mı bağlayıcı olduğu raporlanmalı — rüzgâr hiçbir kolonda/kirişte bağlayıcı değilse (2 katlı, ~1 kN/m²: büyük olasılık) rüzgâr varsayımı sonucu etkilemez ve duyarlılık yük bindirmez. Ayrıca kuvvetlerin diyafram merkezine mi kolon düğümlerine mi uygulanacağı (dış merkezlik 0) ETABS ve FEM'de **aynı** olmalı (**Z-3b**).

3.3 **D-3 (diyafram):** Gerekçe eksik. Rijit diyafram **iki iddiayı birbirine bağlar**: spec §5 "3B'de diyafram ve rüzgârda kirişlerde eksenel kuvvet beklenir" diyor; fakat ETABS'te rijit diyaframda kiriş eksenel deformasyonu bastırılır ve kiriş eksenel kuvveti çoğunlukla ~0'dır (Ö2'de eksenel çekme 2B diyaframsız çerçeveden geldi: PCR-24). Yani "eksenel çekme AF faktörü rüzgârda geçerli" iddiası **doğrulanmamış varsayım**. FEM ve ETABS aynı diyafram işlemini yapmazsa V2-a eşleşmez. **Z-4:** diyafram kuralı (rijit / yarı rijit / yok), FEM karşılığı ve kiriş eksenel kuvvetinin beklenen büyüklüğü V0'da EDB'den okunup yazılsın; "eksenel çekme beklenir" cümlesi çıkarılsın veya kanıtla bağlansın.

3.4 **D-4 (desen yükü) — teknik hata içerir:** (i) Her kiriş hattı yalnız **2 açıklık** içerir (2×2 açıklık). Spec'in "(c) komşu açıklık çifti" deseni iki açıklıkta "tüm açıklıklar" ile aynıdır; ayrı sayılmamalı. Hat başına anlamlı desen: {tüm yüklü, yalnız açıklık 1, yalnız açıklık 2} = 3 (sayı doğru, tanım yanlış). (ii) **Hatları bağımsız desenlemek fiziksel olarak tutarsız:** iki yönlü döşeme panelinden x ve y kirişlerine yük bir arada gelir; panel yüklü iken x kirişi yüklü, y kirişi yüksüz modelleme imkânsız. Panel tabanlı desen (4 panel/kat) veya hat desenlerini panel desenine indirgeyen açık bir kural gerekir (**Z-5**). (iii) Kolonlar için kat-arası (alternatif kat) ve iki yönlü kolon momenti desenleri anılmıyor; Ö2'de "kat başına ve tüm katlar" vardı. (iv) ACI 6.4.3.2 L ≤ 0,75D muafiyeti: kat için L/D = 4,0/4,8 = 0,83 > 0,75 (muaf değil); çatı için 0,8/5,43 = 0,15 (iki doğrultulu döşemeye ait muafiyetle ilgili); Ö2 PCR-25'te "kirişlere uygulanmaz" kararı alınmış, taşımak yeterli ama Ö3'te döşeme **iki doğrultulu** olduğu için ACI 6.4.3.2 formal olarak çatı için uygulanabilir olabilir → Ö2 kararı "döşeme sistemi iki doğrultulu çerçeve kirişli değil" gerekçesiyle aynı yöne mi gider, açık yazılsın (Ö). (v) Denk. 3'teki 0,5L için desen uygulanıp uygulanmadığı belirtilmemiş (Z-5). (vi) Desen sayısı FE maliyetini ve ETABS iş yükünü artırır; spec "§9" diyor ama FE başına süre tahmini yok (pilotta ölçülecek, uygun).

3.5 **D-6 (W katsayıları):** N&C 1,4/0,8 esas, ACI Tablo 5.3.1 varyantı ek materyal: yerinde. Not: ACI 318-14 Tablo 5.3.1'de W katsayısı 1,0 (spec doğru); ACI 318-14 Denk. 5.3.1.f L için 1,0 yerine 0,5 (rüzgâr) farkı da var; yalnız "W katsayısı" değil **0,5L / 1,0L** farkı da varyantta yer almalı (Ö).

3.6 **D-7 (üst kat yanal ötelenme):** N&C açıkça "limit displacement at the top of the building" kısıtını anıyor (s.66); spec onu "raporla, kısıt yapma" yapıyor. Bu, kaynaktan **bilinçli sapmadır** ve §12'de beyan listesine girmeli (şu an yok). Sınır değeri kaynakta yok (doğru). Öneri: Δ/H ≤ 1/500 gibi bir değer **ön kayıtlı rapor eşiği** olarak belirlensin ve "ihlal çıkarsa kısıt yapılır" kuralı sonuç görülmeden yazılsın (Z-6); aksi halde sonradan eklemek Ö2'deki post-hoc zincirini (PCR-23/24/25/26b) tekrarlar.

3.7 **Ö2'den taşınan kurallar:**
- *Tutarlı lcs (PCR-23), eksenel çekme (PCR-24), desen (PCR-25), ℓ/480 Ie zarfı (PCR-26b), δns net yükseklik, Av,min, φ, lif kuralı:* numaralar Ö2'de mevcut (EX2_SPEC §A.6, §11.2, §11.4); taşıma mantığı doğru ve "post-hoc yerine baştan" yaklaşımı doğru yönde. **Ancak 3B karşılıklarının tanımı yok:** Ie zarfı iki katın 24 kirişinde hangi servis kombinasyonuyla hesaplanacak? N&C "unfactored" servis kombinasyonları var ama listesi yok; spec yalnız "ξ·δD + δL" diyor. Servis kombinasyonları (D+L, D+W, D+0,5L+W?) kaynaktan DOĞRULANAMADI → V0/EDB'den okunmalı veya VARSAYIM olarak ön kayıt (Z-7).
- *Kolon:* iki eksenli P-M ve δns doğru fikir; ancak 3B için **iki eksenli minimum moment** (ACI 6.6.4.5.4; e = 15 + 0,03h her eksen), **kolon eksenel çekme dalı** (0,9D + 1,4W, 2 katta olası düşük ama P-M eğrisinin çekme kolu kodda var mı), **δs** (ötelenmeli kat Q > 0,05; iki yön) ve **bükülme eksenlerinin kesit yönelimi** (kolon x-boyutu global X mi; Ö2 §1.1 "kesit yönelimi" karşılığı) spec'te yok veya belirsiz (Z-8). Özellikle C2 (kenar) kolonların 90° döndürülüp döndürülmeyeceği (N&C C2 30×25 x×y) sonuçları ve ETABS eşlemesini doğrudan etkiler.
- *Bar yerleşimi:* kiriş genişliği 200 mm ve örtü/etriye ile tek sıra bar sayısı sınırı (ACI 25.2.1, 25.2.3 net aralık), kolonda minimum 4 bar ve aralık kısıtı spec'te anılmıyor; Ö2 §5'te vardıysa "aynen" denmeli, yoksa eksiktir (Ö; Ö2 spec'te arama yapıldı, "aralık/katman" için eşleşme bulunamadı → **muhtemelen eksik**).
- *g7 Q ≤ 1/3 iki yönde:* tanımlı, ancak ACI 6.6.4.4.1'deki Q'nun faktörlü kombinasyon üzerinden hesaplandığı ve rüzgârın kat kesmesi Vus küçük (kN) olduğundan Q'nun yerçekimi asimetrisinden (desenler) geldiği not edilmeli; "burulma / kaza dışmerkezliği" 3B'de yok (rüzgâr dış merkezlikle uygulanmıyor) → sınırlama olarak beyan (Ö).
- *Sehim tanımı* "kesme deformasyonsuz (B) ana": Ö2 V3 dersi taşınmış, iyi; 3B'de kirişin iki ucunun düğüm dönmesi/diyafram etkisiyle ETABS'ten okunan sehim ↔ FEM sehim eşlemesi (kiriş orta nokta, kolon kısalması ihmali) ayrıca tanımlanmalı (Ö).

3.8 **D-5:** kiriş fc' ∈ {30, 40} makul (fR verisi C30/C40). Kolon fc' 25–40 tüm değerler serbest; lifli ve lifsizde kolon serbestliği aynı mı? Spec bunu yazmıyor (**Z-2** ile birlikte yazılsın). Ekstrapolasyon yok kuralı doğru.

## 4. Yasak iddialar

§0 (üst bilgi) ve §12 yasak listesiyle uyumlu: "optimum", "lif ekonomik değil", "algoritma üstünlüğü", "benchmark", "ETABS lifli kirişi doğruladı", "ACI uyumlu" yasak; N&C sonuçları geçiş kapısı değil. İhlal yok. Eksikler: (i) "N&C aynı problemi çözdü" ifadesi — Ö3 N&C'nin (fc' 25–40, Küba standardı, 220 GPa, SAP2000, kendi rüzgâr kuralı) bire bir problemi **değildir**; §12'ye "N&C problemi bire bir yeniden üretilmedi" eklensin; (ii) "ABC kutusu yok / ön tasarım yok" bilinçli; makalede bunun Ö1'den farkı beyan edilsin; (iii) "ETABS-LİF-KATKISIZ" etiketi korunuyor: iyi; (iv) §11 "YAKO/BTO/ATO" listesinde YAKO'nun tüm-boyut/tek-boyut durumu belirtilmemiş; BTO/ATO tüm-boyut kuralı (Ö1 Faz 3c) doğru; YAKO 30k kontrol noktası ve BTO/ATO 10k aynı panelde verilmez kuralı (Ö1 Faz 3c hakem sonucu) bu spec'e **aynen taşınmalı** (Z-9); (v) lif katkısı sıfır çıkarsa "lif ekonomik değil" yasağı ve fiyat/fR duyarlılığı zorunluluğu (Ö1 Faz 3c: 173/180 koşuda lif = 0) §11/§12'de yok → Ö3'te de lifli 0 sonucu olasılığı için "lif=0 çözüm oranı" raporlama ve 0 TL/kg ek materyal kuralı açık yazılmalı.

## 5. Program önerisi ve iş kırılımı

**Ayrı çözüm "Ex3Model":** gerekçe sağlam (Ex2Model 2B'ye özgü ve donmuş; Ö1 yığını TBDY/RS bağlı); ONAY. Koşul: `run_dll_regression.sh` benzeri bir **Ex2 bit-bit regresyon** (Ex3 ortak çekirdeğe dokunmuyorsa gerekmez; ortak kod kopyalanıyorsa "kopya sürüm + SHA" kaydı) ve Ex2 ikililerinin salt-okunur kalması.

9 kalemlik liste: kod bölümü gerçekçi ama **eksik kalemler (Z-10):**
1. **V0 öncesi/V0 çıktıları** ayrı kalem değil (iş 9'a gömülü); EDB okuma aracı (`ReadThesisEdb`) Ö3'e uyarlanması kod işi.
2. **Birim testleri:** Ö2'deki `Ex2Model.Tests` benzeri (hesapla doğrulanan örnekler: yük aktarımı trapez/üçgen toplamı, rüzgâr kat kuvveti, kombinasyon sayısı, iki eksenli kolon D/C, maliyet kalemleri) kalem 7'ye tek satır; ayrı kalem ve kabul eşiği gerekir.
3. **FEM ↔ elle hesap (V1-b) ve FEM ↔ ETABS (V2-a)** için 3B'ye özgü sayısal kontrol noktaları (reaksiyon toplamı; rüzgârda taban kesmesi; tek kolonun M-N-D/C; kiriş uç momentleri) önceden yazılmalı.
4. **Kesit yönelimi/eksen konvansiyonu** belgesi (Ö2 §1.1 karşılığı).
5. **Kampanya tasarımı ön kaydı** (hipotezler, istatistik, durma kuralları, rapor edilecek ölçütler, lif=0 oranı) pilottan **önce** yazılmalı; spec §11 kısa ve Ö1 Faz 3c/Ö2 kampanya 1–4 derslerini tam taşımıyor.
6. **FE maliyeti ve ETABS desen sayısı:** hat/panel desen sayısı, servis kombinasyonları ve Ie zarfı çarpanı ile 10 000 FE süresi kanıtsız; pilot 100 FE doğru, ama zamanlama kararı (ve 30 koşu × 3 yöntem × 2 senaryo × 10 000 FE ≈ 1,8 M FE toplam) IA'ya sayısal verilmeli.
7. **Maliyet/Excel (V5)** ve **ETABS-FİB sınırlama beyanı** iş listesinde yok.
8. **Hakem turları** (iç + dış, kod öncesi ve sonuç sonrası) zaman çizelgesinde var (§13 B-3) ama sonuç sonrası tur için süre ayrılmamış.
9. **Süre tahmini** (2–3 hafta) iyimser: Ö2'de 2B için 26 PCR ve 4 kampanya turu gerekti; Ö3'te 3B + desen + iki yön + diyafram + Ie zarfı yeni; gerçekçi aralık ilk tam kampanya için ~4–6 hafta ve **post-hoc düzeltme turu payı** ayrı. Spec "ÖNGÖRÜ, kanıtsız" demiş, bu dürüst; yine de IA'ya iyimser sayı olarak sunulmamalı.

## 6. Zorunlu (Z) madde özeti (kodlamadan önce spec'e işlenecek)

Z-1 Şekil 1 + EDB ile geometri/3,5 m/42 eleman/grup–yön eşlemesi V0'da kanıtlansın. Z-2 Havuz büyüklükleri (lifsiz/lifli; kiriş fc' {30,40}) hesapla yazılsın, "784 M" cümlesi sınırlansın; kolon fc' lifli/lifsiz aynı mı yazılsın. Z-3/3b Rüzgâr: EDB birincil; sapma eşiği ve ana seri kararı ön kayıt; sınır duyarlılıkları; uygulama noktası ETABS=FEM; rüzgârın bağlayıcılığı pilotta raporlansın. Z-4 Diyafram ve kiriş eksenel çekme beklentisi kanıtla bağlansın. Z-5 Desen kuralı panel tutarlı, 2 açıklık düzeltmesi, Denk. 3 + kolon desenleri. Z-6 Üst kat ötelenme için ön kayıtlı eşik ve eskalasyon kuralı; §12'ye "kaynak kısıtından sapma" beyanı. Z-7 Servis kombinasyonları tanımı. Z-8 İki eksenli minimum moment, çekme dalı, δs/Q iki yön, kolon kesit yönelimi. Z-9 Ö1 Faz 3c hakem kuralları (YAKO/BTO/ATO panel ayrımı, lif=0 raporu, 0 TL/kg ek materyal) taşınsın. Z-10 İş kırılımına birim test, regresyon, kontrol noktaları, yönelim belgesi, kampanya ön kaydı, V5 eklensin.

## 7. Kısa sonuç

Kaynak katmanı sağlam, aritmetik doğru, yasak iddia yok, "Ex3Model" ayrı çözüm önerisi onaylanır. Kodlama öncesi eksikler: desen yükü kuralının fiziksel tutarlılığı, rüzgâr kuralı için ön kayıtlı güvenli yol, diyafram/eksenel çekme iddiası, 3B'ye özgü kolon kuralları (iki eksenli minimum moment, δs, yönelim), servis kombinasyonları ve üst kat ötelenmesinin kaynaktan sapma olarak ön kayıtlı işlenmesi.
