# Review Round Ö3 V2b: İç Critic raporu (2026-11-23)

**Rol:** İç Critic (CRITIC_PROMPT). **Kapsam:** `04_Results/ex3/v2b_dc/` (V2B_REPORT.md, gate_table.md, gate_summary.csv, ham `dc_beams_*`, `dc_columns_*`, `console_dc_*`), `v2a/GATES_FROZEN.md` (EK-1/EK-2), `v2a/posthoc/FE4_DIAG.md` §11, `v2a/V2A_REPORT.md` §5, `EX3_SPEC.md` §18, `Ex3Model/Design3D.vb`. ETABS kullanılmadı; ham CSV'ler yeniden okundu (Python); yalnız rapor yazıldı.
**Etiketler:** GÖZLEM = dosyadan yeniden hesaplandı; ÇIKARIM = yorum, kanıtı yok; BİLİNMİYOR.

## 0. Karar

**REVİZYON TALEBİ (koşullu devam).** V2b dürüst yazılmış, eşik oynatılmamış, "bağımsız doğrulama" denmemiş bir kimlik/uygulama turudur; kombinasyon tanımı, kuvvet aktarımı, kolon güvenlik kapısı (CD1 = 0) ve P-Δ eşlemesi için yeterli kanıt verir. Ancak **kiriş gerekli As grubu (B1, B1b) güvensiz yönde, büyüklüğü %30'a varan ve nedeni bilinmeyen bir farkı gösteriyor; bu kampanya öncesi kapatılmadan WP-8 (pilot) açılmamalıdır.** CD2 ve B2 makalede sınırlama olarak kalabilir. Dondurma bütünlüğünde (soru 4) kanıt kopukluğu var; manipülasyon kanıtı yok, ancak "önceden kayıtlı" ifadesi kullanılamaz.

## 1. 21 KALDI: sınıflama (soru 1)

Sayım doğrulandı: CD2 5 (mid G/W, ort G, mid_sdcD G/W), B1 8 (mid G/W, big G, min G/W, ort G, mid_sdcD G/W), B1b 4 (mid, min, ort, mid_sdcD), B2 4 (mid G, min G, ort G, mid_sdcD G) = 21; 78 + 21 = 99; `gate_summary.csv` ile tutarlı.

| Grup | Yön | Büyüklük | Önem (yerinde) | Nedeni bilinen mi | Karar |
|---|---|---|---|---|---|
| CD2 | Güvensiz (program < ETABS) | ≥ 0,936 (en çok %6,4) | **Düşük.** GÖZLEM: ihlal satırlarının hepsi ETABS D/C 0,20–0,49 aralığında ve yalnız E11/E17 (mid, sdcD) ile E4 (ort) kolonlarında; kritik D/C 0,83/0,91, CD3 geçti | BİLİNMİYOR (olası: Cm/δns/βdns "program determined"; ÇIKARIM) | Makalede sınırlama; kampanya öncesi kapatma şart değil |
| B1 (alt yüz, G) | **Güvensiz** | oran 0,50 (mid), 0,75 (ort), 0,80 (big); W'de 0,44 (mid) | **Yüksek.** | BİLİNMİYOR | **Kampanya öncesi tanı şart** |
| B1b | **Güvensiz** (ETABS gerekli > sağlanan) | mid 1,304, ort 1,335 (GERÇEK aritmetik: 777,0/595,6 ve 748,7/560,7) | **Yüksek.** Optimum tasarım ETABS'te sağlamayabilir | BİLİNMİYOR | **Kampanya öncesi tanı şart** |
| B1 / B1b min | Karışık | 683 960 sentinel, 3,64 | Bilgi dışı, kapı olarak geçersiz (aşağıda) | Kısmen açıklanabilir | Kapı tanım hatası, min dışarı |
| B2 | Mixed: min'de program daha muhafazakâr (4,73), mid/ort'ta %2–6 güvensiz | küçük | Düşük–orta | min: Av,min kuralı farkı (ÇIKARIM, ETABS eşiği okunmadı) | Sınırlama; B2'de eşik yorumu ayrı not |

**Program hatası mı, ETABS tanım/eşleme farkı mı?** Hiçbiri için kanıt yok; V2B_REPORT bunu doğru olarak "BİLİNMİYOR" yazıyor. Ham veriden ek GÖZLEMLER:

1. **B1 farkı yalnız alt yüzde ve gravite oturumunda.** Üst yüzde oran tüm elemanlarda 1,000 (program ETABS ile birebir); alt yüzde farklı. Bu, çarpan/φ/d/min-As kodlamasının ortak bir hatasını (üst yüzü de bozardı) zayıflatır; fark **alt yüze özgü bir moment veya istasyon farkına** işaret eder (ÇIKARIM).
2. **ETABS alt gerekli As'ı birçok kombinasyonda sabit.** mid E27: ETABS alt 777,0 mm², 23 kombinasyonun en az 19'unda aynı değer (üst yüz kombinasyonla değişiyor: 956, 839, 959); program alt 554–596 arası değişiyor. big E27 512,3, ort E27 748,7 için aynı örüntü. Bu GÖZLEM, ETABS alt değerinin ya (a) kombinasyondan bağımsız bir kuralla (min As, 4/3 kuralı vb.) ya da (b) zarf-türü bir tablodan geldiğini düşündürür. Eğer (b) ise kapının "kombinasyon zarfı" karşılaştırması geçerli kalır, ama "program alt As'ı hangi istasyondan alıyor" sorusu açık. ÇIKARIM; ayrıştırılmadı.
3. **Programın gerekli alt As'ı, grubun belirleyici elemanında sağlanan As'a eşit** (mid E27: 595,6 = prov; ort E27 560,7 = prov). Bu tasarım gereği (grup As'ı = grup içi maksimum) beklenir; B1b'nin "program kendi üretimine karşı" tautolojisini değil, ETABS'in ek talebini ölçtüğünü doğrular. B1b farkı bu nedenle B1'in doğrudan sonucudur ve ikinci bir bağımsız bulgu değildir.
4. **Gizli program hatası mümkün ve dışlanmadı.** `BeamDesign3D.DesignGroup` (Design3D.vb) alt moment zarfını `a.Station` istasyonlarından (`m3 = s(5)·1e6`, `MuBot = max(m3)`) alıyor. İstasyon konumları (`StationLocations`) ETABS'in çıkış istasyonlarıyla aynı mı, ve açıklık ortası desenli yük pozitif momenti istasyonlar tarafından yakalanıyor mu? Kodda doğrulanmadı. V2a FE4st (ara istasyon kuvvetleri ≤ %0,09) geçtiği için moment değerleri ETABS ile aynı; fark o hâlde **momentten sonraki adımda** (kesit tasarımı, d, As formülü, φ, desen zarfı seçimi) olmalı. Bu önemli bir ayrım: FE4st geçtiği için "program yanlış moment hesaplıyor" olasılığı büyük ölçüde elenmiştir; kalan aday ETABS'in kendi tasarım momentini (pattern zarfı, kolon yüzü momenti, kesit değiştirilmiş zarf) farklı bulması veya As formülü.
5. **Kapanış deneyi (ETABS gerekir; bu rapor çalıştırmaz):** E27 gibi bir elemanda ETABS'in **tasarım momentini** (Concrete Beam design-forces tablosu, istasyon × kombinasyon) oku; aynı Mu'yu `RequiredFace`'e ver. İki sonuç: (i) ETABS As(Mu_ETABS) = programın RequiredFace(Mu_ETABS) ise fark moment/istasyon farkıdır (hangi tarafın yanlış olduğu FE4st'e bakılarak karara bağlanır); (ii) farklı ise As formülü/φ/d/Ac farkıdır (program hatası adayı). Maliyeti bir ETABS koşusu; kampanya (≥ 540 koşu) maliyetine göre ihmal edilebilir.

**Kampanya öncesi kapatılmalı mı?** B1/B1b için **evet**: güvensiz yön + optimizasyon tasarımı minimum maliyete sürüklediği için bu yöndeki sapmayı optimizer **kullanır** (düşük gerekli As = ucuz tasarım); V3'te ETABS aynı tasarımı yeniden analiz edince alt donatıyı %30 yetersiz bulabilir. Bu durumda "optimum tasarım ETABS'te doğrulandı" iddiası kurulamaz. CD2/B2 için hayır (sınırlama).

**B1 min'deki 683 960 sentinel:** GERÇEK DEĞİL bir oran. GÖZLEM: min E27 üst yüzü için program 1e9 (ham CSV `prog_top_nt = 1e9`, `prov_top = Infinity`), ETABS 1 462 mm² (sonlu) verir; oran = 1e9/1462 = 683 960. Anlamı: program "kesit tek sıralı eğilmede yetersiz/uygulanamaz" der, ETABS ise (muhtemelen basınç donatılı) sonlu As üretir. `console_dc_min.txt` programın kendi çıktısında da `AsTop Infinity` ve kolon D/C 1,53 yazıyor: **min tasarımı programın kendi kıstasına göre uygun olmayan bir tasarımdır (kutu tabanı)**. Bu nedenle (i) min için B-grubu kapıları tanım gereği bilgi vermez; (ii) kapı betiği sentinel'i oran gibi hesaplamamalıdır (rapor bunu zaten "yorumlanmaz" diyor, ama KALDI sayısına sentinel dahil edilmiştir: min B1 G KALDI hükmü sentinel'den bağımsız olarak da geçerli: oran 0,275 alt uçta); (iii) min'deki 3,64 B1b de ETABS'in 3 460 mm² (E27 alt) talebi uygun olmayan bir kesitte oluşmuştur (ETABS'in basınç-donatı taşımalı tasarımı; ÇIKARIM), saf bir "program eksik donatı" kanıtı değildir.

**B1b %30–34 gerçek mi?** Evet aritmetik olarak gerçek ve kesin; yorumu (program hatası mı, tanım farkı mı) açık. mid ve ort **uygun tasarımlardır** (program SectionOk); big'de sıfır (aynı tasarımda B1 G 0,80 KALDI yine de B1b 1,000; yani big'de sağlanan As ETABS gerekli As'ı karşılıyor; nedeni (min-As, grup zarfı, yuvarlama) ayrıştırılmadı: ÇIKARIM). Not: big'in B1b geçmesi, mid/ort'un tersine, farkın tasarım-bağımlı olduğunu (grup içi baskın elemanın program ve ETABS için farklı olabileceğini) gösterir.

## 2. CD2 SDC = D'de 14 → 26 ve SDC / çerçeve tipi karışması (soru 2)

- **Artış bir eşik artefaktıdır, fiziksel bir sıçrama değil.** GÖZLEM: ihlal eden satırlar iki kolondur (E11, E17); ETABS D/C SDC D'de yalnız %0,2 yükselir (0,477 → 0,478; satır bazında D/A 0,9988–1,0127), oran 0,939 → 0,937. Eşik 0,95 ihlal satırlarının hemen üstünde olduğu için binde-birlik bir ETABS kaymasıyla 12 ek satır eşiği geçer. V2B_REPORT §2'nin "CD2 kalmasını belirgin artırır" ifadesi sayım için doğru, anlam için yanıltıcıdır; "belirgin" kaldırılmalı, "eşik artefaktı; en küçük oran 0,939 → 0,937" yazılmalı.
- **Karışma gerçek.** `mid` 132 overwrite ile (SDC = A, çerçeve tipi açıkça atanmış), `mid_sdcD` 72 overwrite ile (SDC = D; çerçeve tipi, Ds/δs overwrite'ları atanmamış, ETABS "program determined"). 60 overwrite farkı iki değişkenin birlikte değiştiğini kanıtlar. Dolayısıyla "SDC = D etkisi" ve "çerçeve tipi/Ds atanması etkisi" ayrılamaz. Rapor bunu §2'de kabul ediyor; ama CD3 farkını (0,65 → 1,88 %; W −4,63 → −3,36) SDC'ye atfetmek mümkün değildir.
- **Eksik kontrol:** dördüncü bir hücre (SDC = A + çerçeve tipi atanmamış veya SDC = D + çerçeve tipi atanmış) yok; ayrıştırma için 2×2 tasarım gerekir. Bu BİLGİ düzeyinde olduğundan kampanya öncesi şart değildir; makale SDC = A tercihini savunuyorsa Ek'te 2×2 yeterli.
- **Kapı hükmü:** SDC = D, hiçbir kapının GEÇTİ/KALDI hükmünü ters çevirmedi (CD1 0, CD3 geçti; B1/B1b/B2 aynı) → SDC = A seçiminin sonuca duyarlılığı bu veriyle "küçük" dır (2 değişken karışık).
- **Yasak yorum:** "ETABS Bölüm 18 kolon dayanımı kuralı büyük etki göstermez" cümlesi (V2B_REPORT §2) yalnız D/C üzerinden okunan P-M-M için geçerli; kapasite kesmesi/SCWB/birleşim okunamadı; cümle bu sınırla birlikte kalmalı.

## 3. J düzeltmesi: FE4 nedensellik iddiası ve Ö3 kodu (soru 3)

**İddia:** FEM–ETABS J (burulma sabiti) tanım farkı FE4 marjını (≤ %0,09) oluşturur.

**Kanıt gücü:** Müdahale deneyi (J değiştiricisi = J_FEM/J_ETABS; mid ve min; G ve W) farkları 1e-2'den 1e-7'ye indirdi; bir önceki adım yalnız-kiriş yük testi (fe4iso) uç kuvvetlerini kapalı formla %0,00000'da tuttu (yük atama/trapez integrasyonu elenmiş). Bu, birlikte, **güçlü** bir nedensellik kanıtıdır (müdahale + dışlama). Zayıf noktalar:
1. big ve ort'ta deney yok. FE4_DIAG ort için "J farkı olmadığı için küçük" diyor, ama ort'un J okuması alınmamış (rapor kendisi "ÇIKARIM" diyor). Ort kolonları 250×300 dikdörtgen; Roark yaklaşımı kare olmayan kesitte farklı sapar; "J farkı yok" önermesi desteksiz; cümle çıkarılmalı veya big/ort'ta `--jfix 1` koşulmalı (1 ETABS koşusu/tasarım).
2. ETABS J'sinin "doğru" olduğu varsayılıyor. Düzeltme FEM'i ETABS'e uydurmaktadır; hangisinin Saint-Venant çözümüne yakın olduğu kontrol edilmedi. Küçük (%0,04–0,69) ve kiriş burulması tasarımı belirlemediği için etkisi ihmal edilebilir; ancak "model düzeltildi" ile "ETABS'e uydurma" ayrımı korunmalı.
3. J = 1,0 değiştirici iki tarafta aynı kaldığı için V2b kapıları bu fark altında koştu; marj sonucu etkilemedi (FE4 ≤ %0,0225 V2b'de).

**Ö3 koduna uygulanmalı mı?** Öneri: **evet, ama pilot öncesi, yeni kimlikle ve PCR ile**, aşağıdaki koşullarla:
- Donmuş V2a/V2b eşikleri ve sonuçları **değişmez**; eski DLL (`0379101b…`) ile elde edilen sonuçlar tarihsel kayıt olarak kalır.
- Düzeltme FEM tarafına Roark yerine ETABS'in kullandığı J'ye eşdeğer (doğrulanmış seri çözüm) olarak yazılır; ETABS tarafında J değiştiricisi kullanılmaz (aksi hâlde ETABS'te kimlik hileye dönüşür, V3'te de aynı değiştirici sürdürülmeli).
- Yeni DLL SHA; Ex3Model.Tests regresyonu; V2a FE4 ve V2b COMBO-FE4 yeni kapı kimliğiyle (ör. `V2a-2`, `V2b-2`; **eşik aynı, 0,1 %**) yeniden koşulur; sonuç "J düzeltmesi sonrası kimlik" olarak raporlanır, eski GEÇTİ'lerin yerine geçmez.
- Etkisi ihmal edilebilir olduğundan düzeltme yapılmamasının makale hükmü yoktur; yapılmazsa "FEM–ETABS J farkı bilinen model farkıdır, uç kuvvet farkı ≤ %0,09" cümlesi yeter. Tek risk: pilot başladıktan sonra DLL değiştirilemez; bu yüzden karar pilot öncesi verilmeli. Önerim: **B1/B1b tanısıyla aynı paket içinde, tek bir DLL revizyonu** (J + varsa B1 düzeltmesi) yapılır; iki ayrı DLL kimliği kampanyayı karıştırır.

## 4. GATES_FROZEN.md SHA uyuşmazlığı (soru 4)

**Bulgular (hepsi GÖZLEM, dosya sistemi ve SHA kayıtları):**
- Mevcut `GATES_FROZEN.md`: SHA-256 `fa3d1d2f5fd6668b9016cafbaf1c79a4f11e0662ddbe5a49336e7a5403f21b02` (yeniden hesaplandı; `v2a/SHA256SUMS.txt` ile aynı), 12 701 bayt, son yazma **2026-11-22 23:49:14**.
- `v2a/TOOL_SHA256.txt` (23:25:51) aynı dosya için **`6ddba60b…`** kaydeder: V2a koşusu bitişi (23:25:14) hemen sonrası; yani **V2a kapıları koşudan önce `6ddba60b…` biçiminde dondurulmuş** (kayıt zamanı tutarlı) ve dosya sonradan EK-1 ve EK-2 ile büyütülmüştür.
- `104234048fc5…` **hiçbir kayıtta yok** (yalnız V2A_REPORT §5 ve HANDOFF (135) "görevde belirtilen" diye uyuşmazlığı not ediyor). Kaynağı belgelenmemiş: Master istemindeki bir değer olarak göründüğü için büyük olasılıkla aktarma/bellek hatası ya da bilinmeyen bir ara durumun hash'i. Dosyanın başlık sınırlarındaki (EK-1 öncesi, EK-2 öncesi) önekleri çeşitli satır sonu ve boşluk varyantlarıyla hash ettim; hiçbiri `104234048fc5…` ya da `6ddba60b…` üretmedi. **Yani ne 1042… ne 6ddb… mevcut içerikten türetilebiliyor.**
- **6ddba60b… sürümünün baytları korunmamış.** Orijinal tablo kısmı "değişmedi" diye raporlanıyor (V2A_REPORT, gate_table), ama bunu doğrulayacak ilk sürüm kopyası yok; git'te dosya izlenmiyor (`04_Results/ex3/v2a/` untracked).
- **Kırık gönderme:** dondurulan metin "aşağıdaki C-9 notları" diyor (satır 21), dosyada C-9 bölümü yok; C-9 notları `V2A_REPORT.md` §3'te. Ya orijinal sürümde C-9 bölümü vardı ve sonra silindi (bu, pre-EK bölümünün **değiştiği** anlamına gelir) ya da gönderme baştan V2A_REPORT'a idi. Dosya sistemi bunu ayırt edemez.
- **EK-2'nin V2b öncesi yazıldığı yönünde sıralama kanıtı vardır:** EK-2 `prefs_probe` çıktısına (23:37) atıf yapıyor (en erken 23:37), dosya son 23:49:14 yazılmış, ilk V2b çıktısı (`combo_map_mid_G`) 23:54:49, DS koşuları 00:15 sonrası. EK-2'nin "DS düzeltme notu" (DS formül/sınıf ayrımı) de 23:49'dan önce, hiçbir DS sonucu yokken yazılmış görünüyor. **Ancak** bu yalnız dosya zaman damgasına dayanır (ajanın kendi makinesi, aynı ajan yazıyor ve koşuyor; zaman damgası dış kanıt değil); koşu öncesi `fa3d1d2f…` kaydı alınmamıştır (bugünkü `SHA256SUMS.txt` 23-Kas 07:56 üretimi). V2b günlükleri `EtabsEx3Dc.exe` ve DLL SHA'sını taşır, **kapı dosyasının SHA'sını taşımaz**.
- **Araç değişikliği sonuç sonrası:** `tools/v2b_gate_table.py` son yazma 07:56:48 (sonuçlar 00:19); DS bölümü ve "|fark|" ayracı sonuç sonrası düzeltilmiş (HANDOFF ve V2B_REPORT bunu açıkça yazıyor; hash `SHA256SUMS`'ta yok). Kapı değeri hesabı değil, okuma ayrıştırması olduğu için kabul edilebilir; yine de betik SHA'sı kayda alınmalı.

**Hüküm:** Dondurma bütünlüğünde **prosedürel zayıflık**, kanıtlanmış bir ihlal değil. Gerekçe: (a) V2a kapıları için koşu-öncesi hash kaydı VAR; (b) V2b (EK-2) için koşu öncesi hash kaydı YOK, yalnız zaman damgası sırası var; (c) uyuşmazlık sayısının kaynağı bilinmiyor ve hash'in iki sürümü de mevcut dosyadan yeniden üretilemiyor; (d) "V2a tablosu değişmedi" iddiasını doğrulayacak ham kopya yok. Dosya içeriği, 23:49'dan beri değişmemiş görünüyor (mtime ve hash kararlı).
**Sonuçlar ve düzeltici adımlar:**
1. Makalede V2 kapılarına "önceden kayıtlı (pre-registered)" denmez; "koşudan önce depoya yazıldı; harici zaman damgası yok" yazılır. EK-1 zaten post-hoc beyanlı (dürüst).
2. `fa3d1d2f…` değeri "kayıt 2026-11-23, koşu sonrası" etiketiyle ve **104234048fc5…'in kaynağının bilinmediği** notuyla `TOOL_SHA256.txt`'e eklenir; uyuşmazlık notu zaten var.
3. Ö3 kampanyasının kural dondurması (WP-0, EX3_CAMPAIGN_PREREG): kural + eşik + araç SHA'ları tek dosyada, **pilot başlamadan, Gemini'nin git commit'i ile** (harici zaman damgası) kaydedilir; kapı dosyaları EK ile büyütülmek yerine **sürümlü ve salt-eklemeli** (her sürüm ayrı dosya, öncekiler değişmez) tutulur. Aynı ajanın hem yazıp hem koşturması kuralı korunuyorsa en azından koşudan önce SHA'sı koşu günlüğüne yazılır.
4. Sorulması gereken (IA'ya): `104234048fc5…` Master'ın hangi hesaplamasından geldi? Cevap "hesap yok" ise kayıt kapatılır.

## 5. V2b'nin pilot öncesi yeterliliği, kural dondurma için eksikler, yasak iddialar (soru 5)

**Pilot (WP-8) öncesi yeterli olanlar:** kombinasyon tanımı/yük aktarımı (COMBO-DEF/FZ/FE4), kolon güvenlik yönü (CD1 = 0, CD3), δs (P-Δ) eşlemesi (≤ 0,0154), kimlik testi sınıfı.
**Yetersiz / açık olanlar (pilot başlamadan):**
1. **B1/B1b tanısı** (yukarıda §1; zorunlu). Uygun bir tasarım (mid veya ort) üzerinde ETABS tasarım momentinin okunması + RequiredFace karşılaştırması.
2. **Uygun olmayan tasarımda (min) B-kapıları anlamsız.** Yeni kapı turunda yalnız programın kendi kıstasına göre uygun tasarımlar kullanılmalı; sentinel (`Infinity` / 1e9) oran hesabına girmemeli, ayrı sınıf olmalı ("program uygulanamaz, ETABS sonlu").
3. **CD2 kapısının tanımı ağırlıksız.** D/C 0,02'nin üzerindeki tüm satırlar eşit ağırlıkta; ihlaller 0,2–0,49'daki iki kolonda. Eşik ve kapsam post-hoc oynatılmaz; yeni kapı kimliği (ör. CD2b: ETABS D/C ≥ 0,5 × kritik) **sonuç yorumuna bakılmadan, bu rapordaki gerekçeyle** ve kampanya öncesi yazılmalı; CD2 KALDI olarak kalır.
4. **Sıfır güvenli yön büyüklük kapısı yok.** CD3 geçtiği için programın aşırı muhafazakârlığı (big W −%44,58) kapıya takılmıyor; bu kampanyada optimizer'ı gerçek ETABS gereksiniminden büyük kolonlara iter (maliyet şişer), V3'te "optimum" tasarım ETABS D/C ≈ 0,34 çıkar. Makalede bu muhafazakârlık (program D/C ≥ ETABS D/C) sınırlama olarak yazılmalı; nedenini (δns/Cm/e_min/radyal eğri) bir tanı adımıyla ayırmak önerilir (önceliği B1'den sonra).
5. **Yalnız lifsiz tasarım.** V2b'de lifli kesit yok; lifli (fib MC2010) kiriş As/Av formülü için ETABS karşılığı olmadığından lifli kiriş kısıtları V3'te doğrulanamaz (EK-2 "karşılıksız"). Pilot lifsiz–lifli karşılaştırmasını içeriyorsa bu sınırlama baştan beyan edilmeli. Ö1 Faz 3c deneyimi (lif = 0'a yapışma) Ö3 için de beklendiğinden önemli: lifli kolun ETABS'te doğrulanmayacağı açık.
6. **big ve ort'ta J deneyi, big/min'de V1-GEO-b yok.** Küçük, ama kayda "YAPILMADI" olarak girmiş durumda (doğru).
7. **Betik/araç SHA ve koşu-öncesi kapı hash'i** (bkz. §4).
8. **DS yalnız W oturumunda ve min için marj dar (0,0154/0,02).** Ö3 optimizasyonu kolon boyutlarını küçültürken Q artar; DS kapısı kampanya optimumlarında (V3) yeniden okunmalı.

**Kural dondurma için gerekli (WP-0):** (i) B1/B1b sonucunun karara bağlanması (program düzeltmesi mi, tanım farkı mı; ikincisinde V3 raporlama kuralı: "ETABS As ile yeniden maliyet" ya da kampanyaya güvenlik çarpanı) ; (ii) J kararı ve tek DLL revizyonu; (iii) CD2b/B-grubu için yeni kapı kimlikleri; (iv) tüm eşikler ve araç/DLL/betik SHA'ları tek bir sürümlü dosyada, git commit'li.

**Yasak iddialar (V2b sonuçlarına dayanarak):** "FEM ETABS ile doğrulandı"; "kirişler ETABS'e göre güvenli"; "program kolon/kirişte ETABS'le uyumlu" (B1 %50'ye varan sapma, CD3'te −%44,58); "SDC = A seçimi sonucu etkilemez" (iki değişken karışık, yalnız mid); "J farkı FE4 marjının nedenidir" (yalnız mid, min'de koşuldu; "mid ve min'de müdahale deneyi marjı sıfırladı" yazılabilir); "Bölüm 18 hükümleri sonucu etkilemez"; "min tasarımında program ETABS'ten düşük As verir" (min uygun değil); "δs formülü ETABS ile aynı" (≤ 0,0154 fark); "program muhafazakâr" genellemesi (B1 güvensiz yönde); herhangi bir V2b sayısı makale bulgusu olarak.

## 6. Diğer bulgular

- V2B_REPORT'ta "5 koşuda KALDI" ifadesi (§6 madde 1) 21 kapı satırı/5 tasarım için kullanılıyor; "5 tasarımda" daha doğru.
- V2B_REPORT §1: "B1: G oturumunda dört tasarımın dördünde" doğru (mid, big, min, ort), tablo ile uyumlu.
- Gate betiğinin B1 ölçümü "ETABS As > 50 mm²" filtresi ve zarf kullanıyor; eşik 0,98–1,10 ama alt-sınır güvenlik tarafı; üst-sınır 1,10 pratikte hiç tetiklenmedi (max 1,025). Kapı simetrik gibi okunmamalı; yön etiketi (güvenli/güvensiz) tabloya eklenmeli.
- DS: "non-sway sınıflı kat-yönlerde ETABS büyütmesi 1,013–1,048 (≤ %5,3)" BİLGİ olarak doğru; yine de δs = 1,0 olan programın kolon momentine bu %5'e kadar farkı dahil etmediği not edilmeli.

## 7. Eylem listesi (öncelik sırasıyla)

| # | Eylem | Şart |
|---|---|---|
| 1 | B1/B1b tanı koşusu (ETABS tasarım momenti → RequiredFace; mid veya ort) | Pilot öncesi, zorunlu |
| 2 | Sonuca göre tek DLL revizyonu (J + varsa B1), yeni SHA, yeni kapı kimlikleri (eşik aynı) | Pilot öncesi |
| 3 | Betik: sentinel sınıfı, yön etiketi, betik SHA | V2b-2 öncesi |
| 4 | WP-0 dondurma: sürümlü salt-eklemeli dosya + git commit (Gemini) | Pilot öncesi |
| 5 | CD2b kapısı (ağırlıklı) ve big/CD3 muhafazakârlık tanısı | Kampanya öncesi, tercih |
| 6 | SDC × çerçeve tipi 2×2 (BİLGİ) | Ek materyal |
| 7 | `104234048fc5…` kaynağı soruşturma | IA'ya tek soru |

*(Bu rapor Ex3Model kodunu değiştirmedi; yalnız `Design3D.vb` okundu. Hiçbir sayı makale bulgusu değildir.)*
