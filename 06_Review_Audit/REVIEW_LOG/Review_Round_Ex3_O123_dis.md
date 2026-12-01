# Review_Round_Ex3_O123_dis.md — Bağımsız dış hakem: Ö3 açık maddeleri O-1/O-2/O-3 ve prereg [P] maddeleri

**Tarih:** 2026-11-22. **Rol:** bağımsız dış hakem (yapısal betonarme / hesaplamalı optimizasyon, *Structures* tipi dergi bakışı). İç Critic raporu (`Review_Round_Ex3_O123_ic.md`) bu raporun **sonunda** karşılaştırıldı, bulgular ondan türetilmedi. **Okunan:** aynı belge seti (WP1 incelemesi, prereg v0.1, AXES, DESIGN_NOTE, SPEC v0.4) ve `CODE_PROVISIONS_EVIDENCE.md` A26–A28, A58. **Okunmadı:** ACI PDF'i, Ex3/Ö2 kaynak kodu; hiçbir sayı yeniden hesaplanmadı. Etiketler: ÖNERİ / DOĞRULANAMADI.

## Hüküm
**KÜÇÜK-ORTA REVİZYON.** Ö3 ikincil örnek olduğundan çözümün ön kayıtlı, tutarlı ve savunulabilir olması yeterli; mükemmel olması gerekmez. O-1'de hakem olarak asıl itirazım: bir hakem "aynı kombinasyonda iki farklı rijitlik" ifadesini görürse makaleyi geri çevirir. O-2 ve O-3 kabul. Prereg'de yöntem-düzeyi bir eksik: **tahmin edilen nicelik (estimand)** ve sansürlü koşu tanımı.

## O-1 Çatlamış rijitlik
**Karar önerisi: tek tutarlı model ilkesi.** Seçenekler ve benim sıralamam:
1. **(Tercih) İki rejim, kombinasyon başına tek model:** rüzgârsız kombinasyonlar brüt (Ö2 ile aynı), rüzgârlı kombinasyonlar (Denk. 2–4) ve Q çatlamış modelde, o kombinasyonun D, SW, L, W durumlarının hepsi çatlamış modelden. Ek çözüm az (D, L-tümü, Wx, Wy). Karşılığı ETABS'te iki model (G, W).
2. **(Basit alternatif) Tüm kombinasyonlar tek rejim (çatlamış)**, sehim ayrı Ie zarfıyla: tek ETABS modeli, en düşük açıklama yükü; Ö2'den gravite momentlerinde sapar (brüt → çatlamış), bu Ö3 için ayrı beyan gerektirir. Ö2 ile bire bir tutarlılık yoksa makalede iki örnek arasındaki fark kaydedilir.
3. **Reddedilen:** gravite brüt + rüzgâr çatlamış, modeller arası süperpozisyon. Gerekçe: tek yapının çözümü değildir; ETABS'te yeniden üretilemez; hakem savunması yok.
Neden (1) ve neden (2) değil: Ö1/Ö2 tutarlılığı ve Ö2'nin ETABS V2-a/V3 doğrulamasının (brüt, offsetsiz) aynen taşınabilmesi. (2) seçilirse Ö2 doğrulamasına dayanılarak "yöntem Ö2'de doğrulandı" denemez, çünkü rejim değişmiştir.
**ACI dayanağı:** kanıt dosyası yalnız Tablo 6.6.3.1.1(a)/(b) değerlerini (A26–A28) içeriyor; kuralın **birinci mertebe dayanım momentleri için** geçerliliğini yazan giriş metni (6.6.3.1) yok. Bu bir doğrulama kapısıdır: A-satırı eklenmeden "ACI böyle ister" denmez. Bu hakem de ACI PDF'ini okumadı: DOĞRULANAMADI.
**Ek hakem notu (spec'te eksik):** g9 raporu (servis rüzgârı, 1,0D + 1,0W) hangi rijitlikle yapılıyor? Kanıt: A28 (6.6.3.2.2, 1,4 × I, ≤ Ig, "KISMEN"). Sessiz bırakılırsa eşik 14 mm iki farklı sonuç verir (brüt vs çatlamış arasında yaklaşık 1,4–2 katı fark beklenir, ölçülmedi). Ön kayda yazılmalı; ölçüm pilotta.
**Spec/prereg cümlesi (tek yer: spec §5 "Çatlamış rijitlik" ve prereg §2 madde 7):**
> "Her kombinasyon tek bir rijitlik modelinde çözülür: rüzgâr içermeyen kombinasyonlar brüt kesitli, rüzgâr içerenler çatlamış (kolon 0,70 Ig, kiriş 0,35 Ig) modelde. Q/δs çatlamış modelden; servis ötelenmesi 1,4 × çatlamış I (≤ Ig). Bu rejim bir tasarım kararıdır ve ACI 6.6.3.1'in birinci mertebe dayanım analizi için bağlayıcı olduğu iddia edilmez (kapsam metni kanıt dosyasında yoktur)."
**Risk:** (a) Denk. 1 ile Denk. 2–4 arasında rejim kırılması: aynı D için iki farklı moment alanı; bu bilinen ve beyan edilir. (b) ETABS'te iki model, V2-a kapıları iki kez. (c) Pilot ölçümü (tüm-brüt / önerilen / tüm-çatlamış karşılaştırma) sonucu rejim değişikliği önermez; yalnız ek materyal.

## O-2 Rüzgâr uygulama noktası
**Kabul.** Rijit diyaframda bileşke konumu belirleyicidir, dağılım değil; plan ve kesitler simetrik olduğundan bileşke merkezde. Dikkat edilecekler:
- Bu bir **varsayım değil, bir mekanik sonuç**; ama ölçülmeden yazılmamalı. Birim test (diyafram master noktasına tek yük ↔ %25/50/25 düğüm payı, kolon kuvvet farkı ≤ %0,1) bu kanıtı üretir. Test sapma verirse (örn. kolon yüz yükü yerel etkisi) nedeni araştırılır; kural testten önce donmaz.
- **Konvansiyon:** tributary kat-1 düğümü 1,75–5,25 m, çatı 5,25–7,0 m yüksekliğini toplar; 0–1,75 m yük doğrudan mesnede gider. Taban kesmesi 49,88/59,85 kN bu konvansiyonun toplamıdır, N&C'nin Tablo 1 basıncının tüm yüksekliğe integrali değil. Makalede "rüzgâr taban kesmesi" yerine "düğüm kat kuvvetleri toplamı" yazılmalı. Ayrıca kat-1 payında 0,92 kN/m² 0–5 m aralığı için verilmiş, tributary yüksekliği 5,25 m'ye çıkıyor (0,25 m fark): etkisi küçük, ama prereg'e "N&C Tablo 1 basıncı kat-1 payına 5,25 m'ye kadar uygulanır" cümlesi eklenir; yönü ölçülmedi.
- Burulma: ASCE 7 tipi tesadüfi dış merkezlik (rüzgârda %75/%25 durumları) yok; spec "dış merkezlik yok" diyor, makalede açık beyan (sınırlama).
**Spec/prereg cümlesi:** İç Critic'in önerdiği cümle yeterli; ek olarak: "Rüzgâr kuvveti düğüm kat kuvvetleri toplamıdır (49,88 / 59,85 kN); mesnetlere doğrudan giden 0–1,75 m payı dahil değildir."
**Risk:** düşük.

## O-3 Rijit uç bölgeleri yok
**Kabul.** Offsetsiz eksen-eksen model Ö2 ile aynı; Ö2'de ETABS V2-a de offsetsiz kuruldu (kayıt: EX2_CODE_LOG AÇIK-3), yani doğrulama zinciri korunur. Önemli koşul: yüz momenti kuralı Ö2'deki fonksiyonlarla aynı çağrılmalı (`FaceDc/RequiredFace`); yeni kodda kesit okuma noktası (merkez mi yüz mü) değişirse g8 ve g4 farklı sonuç verir. Bu 3B kopyasında bir **birim test kabul maddesi** olmalı: Ö2'nin 2B örneğinde aynı girişle iki fonksiyon aynı D/C verir.
Yön: genel beklenti ötelenme, Q, sehim ve kolon momentleri için muhafazakâr; kiriş yüz momenti için de aynı. **Ölçülmedi:** DOĞRULANAMADI. `RigidEndZones = True` duyarlılığı ek materyalde.
**Spec cümlesi:** iç Critic'in cümlesi yeterli. Ek olarak hakem notu: "Rijit uç bölgesi tanımlanmamıştır; bu yaklaşım yüz yüze açıklıktan daha esnek bir model üretir ve ötelenme/Q için genel olarak muhafazakâr yönde olması beklenir (pilot tasarımlarında ölçülür)" cümlesinde "beklenir" yerine ölçüm sonrasında sonuç yazılır.
**Risk:** düşük.

## Prereg [P] maddeleri
1. **Birincil ölçü:** "en iyi uygun amaç değeri" kabul. Eksik: **sansürlü koşu**. Ö1'de uygunsuz koşu +∞ olarak sıralanıyordu; aynısı yazılmalı (yoksa "çıkarılmaz ama sayılır" ifadesi istatistikte ne yapıldığını söylemez). Ortalama/Std yalnız uygun koşularda, n yazılarak; medyan/Mann–Whitney sıralara göre. Ayrıca **tahmin edilen nicelik** yazılmalı: "aynı bütçede (10 000 FE) bir yöntemin en iyi uygun maliyetinin koşular arası dağılımı". Kampanya tek bir tasarım optimumu iddiası değildir.
2. **Yönlü hipotez yok:** kabul. Karşılaştırma ailesini (Holm) sabitle: 3 yöntem × lifli–lifsiz = 3 test; ek materyal duyarlılıkları aile dışı betimsel. Lif = 0 koşularında lifli ve lifsiz tasarım aynı olduğundan eşit değerler raporlanmalı (bağlar, etki büyüklüğü); %lif=0 yüksekse lifli–lifsiz testi anlamsız olacaktır ve önceden bu yazılırsa post-hoc değildir.
3. **Süre sayacı:** "IA'nın WP-4 başlangıç onayı" tarihi zayıf. Önerim: sayaç spec v0.4'ün IA onayından (2026-11-22) başlasın ve takvim zamanıyla, IA bekleme günleri **düşülmeden** ölçülsün (düşmek keyfi). Bekleme günleri raporlanır. Karar çıkış kuralının amacı Ö3'ü ek materyale almak olduğundan sayaç açık ve denetlenebilir olmalı. Ayrıca kural "6 haftayı aşıyorsa" der; **kimin ölçtüğü** ve **hangi tarihte karar verildiği** de yazılmalı (pilot sonrası ilk IA toplantısında).
4. **Günlük biçimi:** Ö2 günlüğü 2B'ye özgü sütun içeriyorsa alan listesi önceden yazılmalı: baskın kısıt kimliği, rüzgâr bağlayıcı bayrağı ve lif = 0 bayrağı zorunlu, çünkü pilot çıkış kriterleri onlardan okunur. Bunlar olmadan "rüzgâr bağlayıcı mı" sorusu günlükten cevaplanamaz.
5. **Tohum kuralı:** kabul.
**Bu turda prereg'e eklenmesi önerilen genel cümle:** "Birincil ölçü: koşu başına en iyi uygun maliyet; uygun çözüm bulamayan koşu +∞ (sağdan sansürlü); Holm ailesi 3 test (yöntem başına lifli–lifsiz); lif = 0 koşularında eşit değerler (bağlar) raporlanır."

## ACI alıntıları
- **6.6.4.5.4:** kanıt dosyasında A58 DOĞRULANDI (PDF 78/76; "about each axis separately"); spec/WP-1 "DOĞRULANAMADI" kaydı güncel değil. Spec'teki "eksenlerde aynı anda uygulanmaz" alıntısı A58'de yok; çıkarılmalı ya da kaynak eklenmeli. e_min sabiti: "15 + 0,03h" yerine kodun kullandığı "15,24 + 0,03h" (0,6 in) yazılmalı.
- **25.2.1/25.2.2:** kanıt dosyasında yok. Sığma kuralının alıntısı olmadan "ACI uyumlu" değil "KURAL (alıntı bekler)". Bu hakem de PDF'i okumadı: net aralık ifadesi DOĞRULANAMADI.
- **g10 mantığı (hakem bulgusu, kapsam dışı ama önemli):** iki sıralı donatıda d = h − 60 mm sabit tutulursa kapasite fazla tahmin edilir (güvensiz). İki sıra gerekirse ya d ağırlık merkezinden alınmalı ya da kural tek sıra olmalı; ön kayıtta sabitlenir. Ö2'den kasıtlı sapma olarak §12'ye eklenir.

## Makale düzeyi riskler (hakem gözüyle)
- "ACI uyumlu" denmiyor, iyi. Ama rejim kararı ve 15,24 sabiti gibi çok sayıda kod-içi seçim varsa makalede tek "Varsayımlar" tablosu (değer, madde, gerekçe, duyarlılık) gerekir; Ö1 için zaten karar var (3f), Ö3'e de uygulanmalı.
- Ö3 ikincil olduğu için bu maddelerin makalede uzun yer tutmaması gerekir; ek materyale gönderilmeli.

## İç Critic raporuyla karşılaştırma (yazım sonrası)
Aynı yönde: O-1 modeller arası süperpozisyon kabul edilemez; O-2 ve O-3 kabul; sansürlü koşu tanımı; 6.6.4.5.4 alıntısı mevcut; 25.2.1 eksik; d sabitliği sorunu; sayaç başlangıcı. Fark: iç Critic ek olarak A28 için 1,4 çarpanını ve ETABS'te iki model düzenini ayrıntılandırdı; bu rapor "tek tutarlı model" ilkesini ve Ö2 doğrulamasının rejim değişince devredilemeyeceği noktasını vurguluyor, ve bir basit alternatif (tüm-çatlamış) sunuyor. Karar IA'da.
