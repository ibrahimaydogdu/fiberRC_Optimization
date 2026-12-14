# Critic: H1/H3 δns muafiyeti ↔ V3 farkı (ETABS'siz), 2026-12-14

**Karar: KOŞULLU ONAY** (ek materyal için, düzeltmelerle; ana metne giremez). Sayılar bağımsız yeniden hesaplandı; hesap hatası yok. Sorunlar yorum dilinde ve iki eksik/yanlış gerekçede.

## Yeniden doğrulananlar
- in.csv, günlükteki PROG-COL-DBG (H1/H3 console_t2diag_*.txt) ile birebir: P, m3, m2 (Nmm), βdns, lu = 2900. Doğru.
- Eksen eşlemesi doğru. GravityDesign.vb:551/558'de M3 için `DeltaNsNonSway(fc, h, b, ...)` (depth = h), M2 için `(fc, b, h, ...)`. H1 C3 b300 h250: M3 depth 250 width 300, M2 depth 300 width 250. H3 C2 b350 h300: M3 depth 300 width 350. ColCap kesit çıktısı (b/h) buna uyuyor.
- δ değerlerini ACI 6.6.4.5 formülüyle (Ec = 4700√fc', EI = 0,4EcIg/(1+β), β∈[0,1], Cm = 1, Pc = π²EI/lu²) Python'da bağımsız hesapladım. Altı δ da 16 basamağa kadar tutuyor (1,03079 / 1,02118 / 1,02677 / 1,01844 / 1,03428 / 1,03286). H3 için tabloda "–" olan δ2 = 1,0250 (alt) ve 1,0239 (üst) olarak çıkıyor.
- Büyütülmüş momentler (m·δ) doğru: 14,50877 / 17,32557 / 12,55880 / 15,53485 / 46,53639 / 41,33972.
- MMajor→M3, MMinor→M2 eşlemesi doğru (Ex3ColCap Program.vb: `DcrWithEffects(cvx, cvy, pu, m3, m2, 1, 1)`).
- H1'de e_min etkisiz: Pu·e_min = 1,39 / 1,48 kN·m (alt), 1,21 / 1,29 (üst); M = 12–17 kN·m. İki varyantın ikincisi hiç devreye girmez.
- Program / DLL değişmemiş: git'te izlenen program dosyası değişmemiş, FemRcModel c1a95951… ve Ex2Model f7207d66… iki araçta aynı. Ancak K5'e bak.
- HANDOFF (244) ile SUPPLEMENTARY_INDEX son J satırı tutarlı (aynı sayılar, aynı yasaklar, aynı "Critic'e gitmedi").

## Bulgular

**K1 (orta, yanlış gerekçe) — H3 farkının açıklaması eksik/yanlış.**
Tablo satırı 10–11 ve satır 13. "colcap_in'de M2 = 0" bırakıldığında ColCap kendi e_min sarmasını **d2 = 1** ile uygular. ETABS'in H3 MMinor'u (3,8414 alt / 3,5434 üst) e_min momentinin δ2'yle büyütülmüş halidir, rastgele bir moment değildir.
Kontrol: 145,6058 kN × (15,24 + 0,03·350) mm = 3,7479 kN·m; × δ2 1,0250 = 3,8416 ≈ 3,8414. Üst uçta 3,464 × 1,0239 = 3,547 ≈ 3,543.
Ex3ColCap'i kendim çalıştırdım (scratchpad, proje dosyasına yazmadan):

| H3 alt, M3 = 46,5364 | D/C |
|---|---|
| M2 = 0 (tablodaki) | 0,60103 |
| M2 = 3,7479 | 0,60103 (aynı: e_min sarması zaten bunu yapıyor) |
| M2 = 3,8416 (e_min × δ2) | 0,60237 |
| ETABS PMM kuvvetleri (46,54; 3,84) | 0,60241 |

Yani alt satırdaki 0,6010 ↔ 0,6024 (%0,23) farkının nedeni δ2'nin e_min momentine uygulanmamasıdır. Dosya bunu açıklamıyor, yalnızca "≤ %0,25" diyor. Düzeltme: satır 13'e bu açıklama eklensin; H3 için δ2 hesaplanıp e_min'e uygulanmış varyant raporlansın (alt 0,6024).

**K2 (orta, üst satırdaki uyum kısmen tesadüf).**
H3 üstte 0,5270 ↔ 0,5272 uyumu iki hatanın birbirini götürmesiyle oluşuyor. δ2'siz e_min eksik (−), program üst-uç βdns 0,948 ETABS'inkinden büyük (+). ETABS M3 = 41,2828; program-β'lı δ·m = 41,3397 (+%0,14, ETABS'in 4 ondalık hassasiyetinin çok üstünde). δ2'li e_min ile ColCap 0,5282 verir (ETABS-kuvvetli 0,5271), yani doğru bütün düzeltme yapılınca fark ters yönde açılır. "H3 ≤ %0,25 uyar" cümlesi bu yüzden iyimser; "H3'te %0,04–0,23 fark kalır, nedeni δ2'siz e_min ve uç-başına βdns farkıdır" yazılmalı.

**K3 (orta, "ETABS βdns programınkine eşit" yanlış/aşırı).**
ETABS PMM momentlerinden β'yı geri çözdüm. H1 alt 14,5087 → β ≈ 0,9968 (program alt 0,9968, uyuyor). H1 üst 12,5581 → β ≈ 0,997 (program üst 1,1441 → 1'e kırpılı → 12,5588; fark 7e-4 kN·m, ETABS 4 ondalık hassasiyetinden büyük). H3 alt 46,54 → β ≈ 0,876 (program 0,8762, uyuyor). H3 üst 41,2828 → β ≈ 0,87 (program üst 0,948 → 41,3397; uymuyor).
Sonuç: ETABS her eleman için **tek bir β** (alt uç değeri) kullanmış görünüyor; programın uç-başına β'sı üst uçta farklı. "ETABS βdns programınkine eşit" yerine "ETABS'in momentleri programın **alt-uç** β'sıyla uyuyor; üst uç β'sı ETABS'inkiyle uyuşmuyor, etkisi D/C'de ≤ %0,2" yazılmalı. Bu, "varsayım" ifadesinin hem doğru yorumu hem de makalede kullanılacak diliyle ilgili önemli bir ayrıntıdır. Tesadüf değil (H1'de β = 0 olsaydı 14,289; kırpılma ve alt-uç uyumu 4 ondalık hassasiyetinde ayırt ediyor), ama dosyadaki tek cümlelik varsayım olarak okunmamalı. T5/T5b'deki βdns = 0 ile bu iki vakanın farkı (V3'te β ≠ 0) ayrıca yazılmalı: farklı yapılandırma, doğrudan karşılaştırılamaz (dosya bunu zaten belirtiyor, doğru).

**K4 (düşük, sözcük) — "bayt hassasiyetinde" yanlış.**
Satır 13 (1). Günlükteki D/C 4 ondalıklı yazılmış (0,5181), ColCap 0,518106 (…0,459223 / 0,574749 / 0,504719). Uyum **4. ondalık yuvarlama düzeyinde** (≤ 5e-5); bayt/bit eşitliği iddia edilemez. "Birebir" de aynı şekilde: "dördüncü ondalığa kadar" yazılmalı. Aynı düzeltme HANDOFF (244) ve indeks satırı için de geçerli ("birebir" H1).

**K5 (düşük, beyan hatası) — "ikisi de donmuş T3 DLL".**
Ex3DeltaNsChk, T3 `Ex3Model.dll` (0828f28f…) kullanıyor. Ex3ColCap/bin ise T1 `Ex3Model.dll` (8ddbb862…, V3 gate Critic'inde "T1" diye kayıtlı) kullanıyor. FemRcModel/Ex2Model/RcCore/FemCore aynı. Kapasite ve δ yolu FemRcModel'den geldiği için sayıları etkilemeyebilir, ama Ex3Model, `Decode/Evaluate` ile nbars ve kesiti belirliyor. Beyan düzeltilmeli ("δ aracı T3, ColCap aracı T1 Ex3Model") ve H1/H3 nbars'ın (4Ø20) T3 ile aynı çıktığı kontrol edilmeli; kontrol edilene kadar "etkisi yok" demeyin.

**K6 (düşük, eksik) — çift eğrilik çıkarımı doğru ama H3 için zayıf.**
Satır 14. d3 = d2 = 1 ⇒ muafiyet çalıştı mantığı doğru, çünkü pu > 0 ve başka yolu yok. H1 M3 için lu/r = 38,67 ⇒ sınır ≥ 38,67 ⇒ M1/M2 ≤ −0,39 (yani gerçekten çift eğrilik dalı). Ama H1 M2 ve H3 M3 (lu/r = 32,22) için yalnızca M1/M2 ≤ +0,148 gerekir; "çift eğrilik" bunlardan çıkarılamaz. Dosya ifadesi "≥ 38,7 dalı çalışmıştır" yalnız H1 M3 için geçerli; H1 M2/H3 için "sınır ≥ 32,2" yazılmalı. Ayrıca günlükteki iki uç momenti (H1 14,075/12,231) farklı kombinasyonlardan gelebilir; işaret düzeni okunmadı beyanı doğru ve korunmalı.

**K7 (düşük, yorum) — "kapasite/D/C tanımı payı bu farka girmez", "nicel olarak uyumludur".**
0,5181 → 0,5343 aynı ColCap kapasite eğrisiyle iki talep arasındaki fark olduğu için ifade tanım gereği doğru; bilgilendirici değil. ETABS'in kendi oranı (0,4242) ile program (0,5343) arasındaki %26 fark bu satırın dışında ve açıklanmadı (dosya bunu belirtiyor, iyi). "Nicel olarak uyumludur" H1 için savunulabilir; H3 için K1–K3 nedeniyle "tutarlıdır, kalan %0,04–0,23 fark nedenleri yukarıdaki gibidir" demek daha doğru. "Muafiyet farkı açıklıyor" gibi nedensel okuma kalmamış (satır 13'te "uyumludur" kullanılmış, iyi).

**K8 (düşük) — yasaklar ve etiket.**
Yasaklı iddialar sızmamış (satır 15, 14 ve HANDOFF'ta açıkça yasak). Post-hoc / ön kayıtsız / Critic'e gitmedi etiketleri var ve yeterli. Eksik: (a) H3 satırında δ2 "–" bırakılmış (yukarıda K1 ile hesaplanır, boş bırakmayın, N/A yasağı); (b) tabloda başlık birim ekleyin (kN·m yalnızca son sütunda); (c) "H1 birebir" yerine yukarıdaki dil.

## Ana metne / ek materyale giriş
- **Ana metin: hayır.** İki eleman, tek tasarım, post-hoc, ETABS βdns okunmadı (geri çözümle yaklaşık), V3'teki ETABS oran farkının (≈1,26) kaynağı açıklanmıyor. Ana metne girmek için: ön kayıtlı bir eleman kümesi (≥ 10 kolon, farklı lu/P·Pc), ETABS βdns'in doğrudan okunması (veya sabitlenmesi), uç-başına işaretli moment ve e_min×δ2 düzeltmesi gerekir.
- **Ek materyal: yazılabilir (K1–K5 düzeltilince).** Yazılabilir: "H1 E10 ve H3 E15'te programın günlükteki birinci mertebe D/C'si ColCap ile 4 ondalığa kadar yeniden üretildi; programın muafiyetsiz δ'sı (alt-uç βdns) uygulanınca D/C, ETABS-kuvvetli değerlere H1'de 4. ondalığa kadar, H3'te %0,04–0,23 içinde yaklaştı; bu, V3'teki program ↔ ETABS-kuvvetli D/C farkının bu iki elemanda δns muafiyetiyle tutarlı olduğunu gösterir (nedensel kanıt değil)." Yazılamaz: "program δns'yi ETABS ile doğruladı", "ETABS βdns programınkine eşittir", "fark tüm kolonlarda muafiyetten", "1,26 farkının nedeni δns", "bayt hassasiyetinde".

## Özet (≤ 10 satır)
1. Karar: KOŞULLU ONAY; hesaplar doğru (δ, m·δ, eksen eşlemesi, in.csv bağımsız tutuyor), yorum ve gerekçe düzeltmeli.
2. K1: H3'teki ETABS MMinor e_min×δ2'dir; ColCap M2 = 0'da e_min'i δ2 = 1'le uyguluyor; 0,6010 ↔ 0,6024 farkını bu açıklıyor (0,60237 ile doğrulandı); δ2 hesaplanmalı.
2. K2: H3 üst 0,5270 ↔ 0,5272 uyumu iki hatanın götürmesi (δ2'siz e_min ↔ program üst β 0,948).
3. K3: ETABS tek β (alt-uç) kullanıyor görünüyor; "ETABS βdns programınkine eşit" yanlış, uç-başına eşit değil.
4. K4: "bayt hassasiyetinde" yanlış; 4. ondalık yuvarlama düzeyi.
5. K5: ColCap aracı T1 Ex3Model.dll (8ddbb862) kullanıyor, T3 (0828f28f) değil; "ikisi de T3" beyanı düzeltilmeli.
6. K6: d3 = d2 = 1 çıkarımı doğru ama "çift eğrilik" yalnız H1 M3 için; diğerleri için sınır ≥ 32,2.
7. K7/K8: "kapasite payı girmez" tanım gereği; "nicel uyumlu" H3'te yumuşatılmalı; N/A (δ2 "–") doldurulmalı.
8. HANDOFF (244) ve indeks tutarlı; program/DLL değişmemiş (K5 hariç beyan).
9. Ana metin: hayır; ek materyal: K1–K5 sonrası, betimsel tutarlılık dilinde.
