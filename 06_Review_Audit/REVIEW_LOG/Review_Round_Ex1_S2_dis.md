# Review_Round_Ex1_S2_dis.md: Dış hakem (Structures tarzı), S2 lif modeli deneysel kıyası

Tarih: 2026-11-25. Rol: kuşkucu dış hakem (SFRC / fib MC2010 / meta-sezgisel optimizasyon). Bağımsızlık: iç hakem çıktısı okunmadı. Okunan: `Papers/1-s2.0-S1359836813001352-main.pdf` (Conforti vd. 2013) ve `Papers/materials-14-06752.pdf` (Pająk & Wandzik 2021) PDF'leri doğrudan (`pdftotext`, düz ve `-layout`); `01_Literature/S2_SEARCH_REPORT.md` yalnız bağlam için (alt ajan çıkarımına güvenilmedi, aşağıdaki her sayı PDF'ten bu turda yeniden okundu veya yeniden hesaplandı). `RcCore/SfrcBeam.vb` (programın lif eğilme rutini) okundu; program çalıştırılmadı. Aşağıdaki "hakem hesabı" `scratchpad/s2rev.py` ile yapılmış el-yeniden-yapımıdır (programın kodunu okuyup Python'da taklit eder), programın kendi çıktısı DEĞİLDİR.

## 0. KARAR

**KÜÇÜK REVİZYON (koşullu).**
- "Kısmi, sınırlı, yayımlanmış verilerle **tutarlılık kontrolü**" olarak sunulması kabul edilebilir; "model deneyle doğrulandı" iddiası **RED** (n etkin = 4 lif koşulu, derinlik/lif/ρ kapsamı dar, Pająk'ta fy ve d yok).
- Makalenin ana sınırlama cümlesi yine de "lif katkısı Ö1 kiriş aralığında doğrudan deneyle doğrulanmamıştır" olmalıdır. Kısmi kıyas bu cümleyi **silmez**, yalnız yumuşatır.
- Kabul bandı veri görülmeden donmazsa ve model konfigürasyonu (özellikle lcs kuralı) ön kayıtsız seçilirse karar **BÜYÜK REVİZYON**'a döner (aşağıda neden: sonuç lcs'ye çok duyarlı).

## 1. Kaynakları yeniden okuyarak: ne var, ne yok

### 1.1 Conforti, Minelli & Plizzari (2013), Composites B 51:282-290

Okunan: Tab.1 (geometri), Tab.3 (malzeme), Tab.5-6 (sonuçlar), metin §2.2, §3.
- Kirişler: W750 ve W1000, h = 250, d = 210 mm, ρ = %1,02 / %1,05, 8Ø16 / 11Ø16, açıklık 2050, a = 525 mm (a/d = 2,5), dörtlü eğilme. Ölçülmüş çelik: Ø16 fy = 537, fu = 630 MPa (metin).
- Beton: fcm (silindir, = 0,83 × küp Rcm) = 40,5 (PC-MSR), 38,0 (FRC25), 36,9 MPa (FRC35). C30-C40 penceresi: evet.
- Lif: 50/0,8 kancalı, 25 ve 35 kg/m³ (Vf %0,32 / %0,45): Ö1'in 4D/5D 20-40 kg/m³ aralığına yakın (bu, işe yarar yanı).
- fR (EN 14651, Tab.3, **parti ortalaması**): FRC25 fR1 = 3,01, fR3 = 2,99; FRC35 fR1 = 3,52, fR3 = 3,62 MPa. Bireysel prizma sayısı ve saçılma metinde okunmadı; yalnız Şekil 3 eğrileri var. fL ayrıca verilmiyor (fR1/fL kontrolü yapılamaz).
- Eğilme göçmesi veren seri: MSR (minimum etriyeli, lifsiz) 4 kiriş, FRC25 4 kiriş, FRC35 4 kiriş; düz betonlar kesmede göçtü (Mu/Mu,fl = 0,70-0,76, kıyasa alınamaz).
- Mu = Vu·a (Vu öz ağırlığı içerir; Tab.6). Mu,fl'yi **yazarlar** MC2010 ile (fFtu = fR3/3) hesaplamıştır.

**Hakem bağımsız yeniden-hesabı (rijit-plastik fib, 0,8x blok, η = 1, fcm, fy ölçülen, γ = 1):**
W750 FRC25: x = 44,6 mm, Mu,fl = 185,9 kN·m (yazar 186); W750 FRC35: 188,8 (yazar 189); W750 düz: 168,2 (yazar 169). Yani yazarın "Mu,fl"i elle ve birebir yeniden üretilebilir (<%1). Sonuç: yazarın Mu/Mu,fl = 0,97-1,05 değerleri **bizim modelimizin doğruluğu değildir**; bunlar yazarın kendi modelinin deneye oranıdır ve tek başına kaynak olarak "doğrulama" diye sunulamaz. Bizim programın hesabı ayrıca koşulmalı.

**Gözlenen oranlar (hakem hesabı; Mu_deney = iki kirişin ortalaması):**

| Durum | Mu,deney | rijit-plastik (fib bloğu) | ACI bloğu | doğrusal, lcs = 100 | doğrusal, lcs = 200 |
|---|---|---|---|---|---|
| W750 MSR (lifsiz) | 176,5 | 1,063 | 1,058 | 1,058 | 1,058 |
| W750 FRC25 | 191,0 | 1,054 | 1,046 | 1,025 | 1,037 |
| W750 FRC35 | 191,5 | 1,042 | 1,034 | 1,012 | 1,023 |
| W1000 MSR | 238,0 | 1,045 | 1,040 | 1,040 | 1,040 |
| W1000 FRC25 | 257,0 | 1,038 | 1,030 | 1,010 | 1,020 |
| W1000 FRC35 | 264,5 | 1,054 | 1,045 | 1,024 | 1,034 |

(Hücre = Mu,deney / Mu,model; > 1 modelin muhafazakâr olduğunu gösterir.) Ölçülen lif artışı (FRC/MSR): W750 +%8,2 / +%8,5; W1000 +%8,0 / +%11,1. Model artışı ≈ +%9-12. Yani Conforti'de program-benzeri model **muhafazakâr (+%1-6) ve lif artışının mertebesini tutturuyor**, ama lifsiz referans da zaten +%4-6 muhafazakâr: yani modelin "lif" bileşeni, lifsiz modelin kendi bias'ı ile ayrılamıyor. Kayda değer: 25 → 35 kg/m³ arasında fR3 %21 artarken deneysel Mu artışı ≈ 0 (191,0 → 191,5); model +%1-2 öngörüyor. Bu doz-yanıt "ayrımı" deneyde görünmüyor (saçılma içinde); model lif dozunun marjinal etkisini doğrulayamaz.

**Etkin örneklem büyüklüğü:** 12 kiriş görünürken lif malzemesi açısından yalnız **2 bağımsız fR koşulu** (FRC25, FRC35 parti ortalaması; iki genişlik aynı beton partilerini paylaşıyor gibi görünüyor, bu metinde "each casting" ifadesinden çıkarım, kesin değil) var. İki kiriş/tür aynı fR'yi paylaşır; kiriş tekrarları fR belirsizliğini azaltmaz.

### 1.2 Pająk & Wandzik (2021), Materials 14:6752

Okunan: §2.1-2.2, Tab.1-7, §3, §4 tam metin.
- fcm (150×300 silindir): 31,36 / 31,76 / 30,82 MPa (C-0, FRC-0,5, FRC-1,0): C30 penceresi, ölçülmüş silindir, **iyi**.
- fR (EN 14651, 4 prizma/karışım, Tab.6): FRC-0,5: fL 3,26, fR1 2,02, fR3 1,43, fR4 1,18; FRC-1,0: fL 3,42, fR1 2,99, fR3 2,43, fR4 1,71 (oranlar metindeki ile tutarlı: 1,43/2,02 = 0,71 vb.). Aynı döküm, "all specimens were cast in one concreting": parti-içi karışıklık yok (iyi yan).
- Lif: **geri dönüşümlü lastik teli**, düzensiz, boy ~2-50 mm, Ø 0,15 mm, çekme dayanımı 2850 MPa, 39,25 ve 78,5 kg/m³ (%0,5 / %1,0). Endüstriyel kancalı lif değil; Ö1 dozlarının 2-4 katı.
- Kiriş (Tab.4, Tab.7): 2Ø6 alt donatı, ρ = %0,32, örtü 15 mm, açıklık 1,6 m, dörtlü eğilme. **fy ve fu verilmemiş** (metni `yield|MPa|B500|fy` ile taradım: donatı için tek bir dayanım sayısı yok). d verilmemiş (örtü 15 + Ø4 etriye + Ø6/2 → d ≈ 175-182 mm **türetilir**, yazar vermiyor).
- Boyut notu (önemli düzeltme): metin "yükseklik ve genişlik 100 ve 200 mm" der (sıra belirsiz). `S2_SEARCH_REPORT.md` b×h = 200×100 olarak okumuş; bu **tutarsızdır**: (i) b = 200, h = 100 ile 2Ø6 ρ = %0,32 vermez (d ≈ 82 → ρ ≈ %0,34-0,35) ve en önemlisi RC kirişin ölçülen 6,31 kN·m momentine fy = 650 MPa bile yetmez (h = 100'de Mu ≤ ~3 kN·m); (ii) FRC-yalnız kirişlerde tepe moment 1,95 kN·m, b = 100, h = 200'de çatlama gerilmesi σ = M/W = 1,95e6/(100·200²/6) = 2,93 MPa ≈ fL (3,26 / 3,42; EN 14651 prizma 150 derinlikte); b = 200, h = 100'de 5,85 MPa çıkardı (imkânsız). Bu yüzden **b = 100, h = 200** olarak okurdum; bu bir **çıkarım**, yazar tarafından doğrulanmadı. Kıyasa girmeden önce yazara teyit gerekli.
- Mu: Tab.7 yük × 0,275 m (6,31/22,93 = 0,2752; 6,83/24,84 = 0,2750; 7,64/27,77 = 0,2751): yük aralığı a = 0,55 m türetilir; "maximum total load" öz ağırlığı (~0,5 kN/m, orta moment ≈ 0,16 kN·m ≈ %2,5 Mu) içermiyor görünüyor: küçük ama sistematik.
- Artışlar (Tab.7): RC 22,93 → FRC-RC-0,5 24,84 (+%8,3), FRC-RC-1,0 27,77 (+%21,1; metin "%20"). Tab.7'deki parantez içi CV'ler %1-5: n = 3 kiriş/seri için +%8,3 artış ~ 2σ düzeyinde, +%21 anlamlı.
- FRC-yalnız kirişler (7,09 vs 7,26 kN; 1,95 vs 2,00 kN·m): iki doz arasında tepe yük özdeş (çatlama yükü), çünkü fR1/fL < 1 (yumuşama). fR1 %48 farklı olduğu halde tepe değişmiyor: lif parametresi ile kiriş tepe yükü arasında beklenen basit orantı yoktur; bu, fL/çatlama kontrollü davranışı olan bir veri.

**Hakem hesabı (Pająk, b = 100, h = 200, d = 177 mm, As = 56,5 mm², rijit-plastik fR3/3):**
Lifsiz RC'yi 6,31 kN·m'ye eşleyen etkin çelik gerilmesi fs ≈ 657 MPa (fy bilinmediği için **kalibrasyon**, bağımsız doğrulama değil; bu değer olası Ø6 çekme dayanımı mertebesinde ama kaynakta yok). Bu fs ile model: FRC-0,5 → 7,13 (deney 6,83; oran 0,959, model %4 iddialı), FRC-1,0 → 7,66 (deney 7,64; oran 0,997). Doğrusal (üretim) model: lcs = 100 → 6,94 / 7,79 (oran 0,985 / 0,98); lcs = 200 → 6,49 / 6,68 (oran 1,052 / **1,144**).
Göreli artış duyarlılığı (fy = 550-700, rijit-plastik): öngörülen artış +%12-16 (0,5 %) ve +%20-26 (1,0 %) vs deneysel +%8,3 / +%21,1: yön ve mertebe tutuyor, 0,5 %'te **model abartıyor**.

## 2. Sorulara yanıtlar

### 2.1 Bu çalışma yeterli bir "kısmi deneysel karşılaştırma" mı?

Conforti tek başına: **kısmi karşılaştırma olarak kabul edilebilir, doğrulama olarak değil.** Gerekçeler:
1. Tam girdi var (fcm, fy, d, fR1-fR4, ölçülmüş), model hesabı el ile yeniden üretilebiliyor: kıyas **tekrarlanabilir** ve bunu hakem de yaptı.
2. Ama (a) etkin n = 2 lif koşulu (fR parti ortalaması, saçılma yok); (b) fibre artışı (%8-11) model bias'ının (lifsizde +%4-6) büyüklüğünde: **ayırt edici gücü zayıf**; (c) fcm küp-türevi (0,83 Rcm) ve h = 250 / ρ = %1 / geniş-sığ kesit; (d) doz-yanıt (25 → 35 kg/m³) deneyde görünmüyor.
3. Pająk, Conforti'nin eksik yönlerini kısmen kapatan **bağımsız ikinci kaynak** (silindir fcm, 4 prizmalı fR, tek döküm, düşük ρ, lif etkisi büyük), ama fy ve d yok, lif geri dönüşümlü, doz Ö1'in dışında.
Birlikte: 4 bağımsız lif koşulu, iki laboratuvar, iki lif türü. Bu "bir tutarlılık kontrolü" için makul; "model doğrulaması" için yetersiz. Dürüst ifade: **"sınırlı bir tutarlılık kontrolü yapılmış, lif katkısı Ö1 aralığında deneyle doğrulanmamıştır"** (iki cümle birlikte).

### 2.2 Pająk & Wandzik (Tab.7, +%21) göreli yön kıyası için kullanılabilir mi?

Evet, **yalnız "göreli büyüklük" olarak ve zarfla**; "yön" tek başına bilgi taşımaz (pozitif fR'li her model artış öngörür), bu yüzden kıyas büyüklük üzerinden yapılmalıdır:
- Kullanılabilir: ΔM/M (FRC-RC / RC) iki doz için, fy ve d bilinmediği için **zarf** (fy = 500-700 MPa, d = 170-182 mm) üzerinden; model artışı zarfı deneysel artışı kapsıyor mu bakılır. Ön kayıt bu zarfı baştan tanımlar.
- Kullanılamaz: fy'yi RC referansından geri hesaplayıp aynı serinin FRC sonuçlarını "mutlak tahmin" gibi sunmak (döngüsel; yukarıdaki 0,997 oranı bu tür bir kalibrasyondur ve **raporlanmamalı**, ya da yalnız "kalibre edilmiş" etiketiyle ek materyalde).
- Dikkat: Tab.7'deki +%21'in doğrulaması yukarıda yapıldı (27,77/22,93 = 1,211), metindeki "%20" yuvarlamadır. FRC-0,5 için +%8,3 bu karşılaştırmada **modelin abarttığı** nokta (öngörülen +%12-16); bu sonuç sınırlama bölümünde saklanmamalı.
- Lif türü farkı: fib MC2010 yaklaşımının varsayımı kıyası fR üzerinden yapmaktır, bu yüzden lastik lifle kıyas biçimsel olarak izinli; ama lifin yönelimi/ankrajı kiriş (100 mm genişlik, duvar etkisi) ile EN 14651 prizması (150 × 150) arasında farklı olabilir; modelde yönelim katsayısı yok. Bu bir sınırlama olarak yazılır.

### 2.3 Ö1 kirişleri için aktarılabilirlik

(Ö1 kesit boyutları dosyadan bu turda kontrol edilmedi; tipik 3B konut çerçevesi kirişleri varsayıldı; boyutlar yazarlarca doğrulanmalı.)
| Boyut | Conforti | Pająk | Ö1 (varsayım) | Aktarılabilirlik |
|---|---|---|---|---|
| fc (silindir) | 37-40 MPa | 31 MPa | C30-C40 | iyi |
| Lif / doz | 50/0,8 kancalı, 25-35 kg/m³ | geri dönüşümlü, 39-79 kg/m³ | 4D/5D, 20-40 kg/m³ | Conforti yakın, Pająk uzak |
| ρ | %1,0 | %0,32 | tipik %0,7-1,5 | Conforti iyi, Pająk düşük uç |
| h | 250 | 200 | tipik 450-600 | **zayıf**: boyut etkisi, çatlak genişliği ve lcs; fR EN 14651'in 150 mm derinliğinden kiriş derinliğine ölçeklenir |
| b/d | 3,6-4,8 | ≈ 0,56 (100/177) | ≈ 0,5-0,6 | kesit eğilmede b/d önemsiz (çelik ve lif katkısı b ile orantılı); kesme ve çatlak yayılımında önemli |
| fR3 aralığı | 3,0-3,6 MPa | 1,4-2,4 MPa | düşük-orta dozda ~1-2,5 MPa (kataloğa göre) | düşük fR'de katkı deney saçılması içinde kalır |
| Çalışma biçimi | Monotonik, yük kontrollü | Monotonik | Sismik, plastik mafsal | **hiç kapsanmıyor**: süneklik / dönme / tekrarlı yük / sarılma |
En önemli aktarılamayan eksenler: (1) derinlik (h = 500+) ve lcs; (2) sismik plastik mafsal bölgesindeki davranış (programın sarılma bölgesinde lif katkısı 0 aldığı kararı korunur; bu karar deneyle de sınanmaz); (3) kirişin sistem içindeki rolü (kesme, mafsal, birleşim). Bu yüzden kıyasın hedefi "Ö1 kapasitesi doğrulandı" değil "kesit eğilme rutini yayımlanmış kiriş eğilme verileriyle gözle görülür biçimde çelişmiyor" olabilir, daha fazla değil.

### 2.4 Önerilen ek analiz ve donma kuralı

Makul ve savunulabilir (ucuz): Conforti'nin 8 FRC + 4 MSR eğilme kirişini ve Pająk'ın 3 serisini **programın kendi `SfrcBeam.Flexure` rutini** ile hesaplamak. Önkoşullar (veri görülmeden, SHA-256'lı ön kayıt dosyası):
1. **Girdi tablosu** iki kişi tarafından sayfa/tablo atıflı çift okunur (Conforti Tab.1, 3, 6; Pająk Tab.5-7). Bu raporda yaptığım okumayı hakem olarak referans alabilirler ama kendileri yeniden yapar.
2. **Model konfigürasyonu = üretim konfigürasyonu** (Ö1'de kullanılan Linear/rijit-plastik seçimi, εFu = %2, wu üst sınırı 2,5 mm, ACI bloğu), γ = φ = 1, **ortalama** ölçülmüş girdiler (fR parti ortalaması, fcm, fy). Programın girdisi "karakteristik" fRk bekler: ortalamayı bilerek girmek bir sapmadır, açıkça beyan edilir.
3. **lcs kuralı ve fy/d zarfı baştan sabit**: yukarıdaki hesapta Pająk FRC-1,0 oranı lcs = 100'de 0,98, lcs = 200'de 1,14 çıktı (doğrusal üretim modeli, w > wu bölgesi sıfır katkı kuralı küçük c'li, düşük ρ'lu kesitlerde lifin büyük kısmını kesiyor). Sonuç lcs'ye bu kadar duyarlıyken lcs sonradan seçilirse kıyas keyfi olur. lcs, programın üretimde kullandığı kural neyse o kullanılır (lcs'yi kıyas sonrası ayarlamak yasak).
4. **Birincil çıktı**: her kiriş için R = Mu,deney / Mu,model; lifsiz (MSR, RC) ve lifli için ayrı ortalama, CoV, min, maks; ikincil çıktı: ölçülen ve öngörülen lif artışı (ΔM/M) ve farkı; Pająk için fy ∈ {500, 550, 600, 650, 700} ve d ∈ {170, 177, 182} zarfı.
5. **Kabul bandı (veri görülmeden)** örnek öneri (kendi gerekçenizle onaylayın, rakamları verilerden değil RC kesit model belirsizliği literatüründen türetin): (a) tek-yönlü "aşırı tahmin yok" ölçütü: ortalama R_FRC ≥ 0,95 ve hiçbir kirişte R < 0,90; (b) lif artışı bozulmuyor: |ortalama R_FRC − ortalama R_lifsiz| ≤ 0,05; (c) Pająk göreli artış zarfı deneysel ΔM/M'yi kapsıyor. Bandın çıkış kaynağı (örn. "lifsiz RC için yayımlanmış CoV") atıflanır ve kıyas öncesi donar; bu rapordaki hesap, bandı ayarlamak için **kullanılamaz** (ben sonuçları gördüm, bu yüzden bu rapor veri-körü değildir).
6. Başarısız olan kıyas da raporlanır (özellikle Pająk 0,5 % için aşırı tahmin). Başarısızlık "model kalibre edilir" sonucunu doğurmaz; model sabit kalır, sınırlama güncellenir.
7. Ek: Pająk için yazara fy ve d (ve b/h sırası) talebi (taslak mevcut, gönderilmedi) gönderilmeli; Conforti için fR bireysel prizma verisi talebi isteğe bağlı. Cevap gelmezse Pająk kıyası yalnız göreli/zarflı kalır.
8. Dürüst ek yan sonuç: Conforti'nin lifsiz MSR kirişlerinde bile model +%4-6 muhafazakârdır; bu bias lif katkısının "doğrulaması" ile karıştırılmamalı.

Yapılmaması gerekenler: fR-3 → fR-1 gibi model parametrelerini kıyas sonucuna göre ayarlamak, yalnız uyuşan kirişleri raporlamak, Pająk'ı yalnız +%21 noktasından anmak.

### 2.5 Yasak ve serbest cümleler

**Yasak:**
- "Lif katkısı modeli deneysel olarak doğrulanmıştır / validated against experiments."
- "Model, literatürdeki kirişlerin kapasitesini %X doğrulukla öngörmektedir" (n = 4 koşul ve lifsiz bias ayrılmadan).
- "Yazarların Mu/Mu,fl = 0,97-1,05 değeri modelimizin doğruluğunu gösterir" (yazarın kendi hesabı; hakem yeniden-hesabı ile aynı sayıyı verdiği gösterildi).
- "Lif modeli Ö1 kirişleri için / C30-C40 lifli kirişler için doğrulandı" (h = 250 / 200 vs Ö1 derinliği; sismik kapsam yok).
- "Sonuçlar lif dozunun etkisini doğrulamaktadır" (Conforti 25 → 35 kg/m³ deneyde ayrışmıyor; Pająk 0,5 % abartılıyor).
- "ETABS'le doğrulandı" lif katkısı için (ETABS lif modeli içermez; lif katkısı programın dışı hesaptır).
- Sünekliği, dönme kapasitesini, sarılma bölgesinde lif katkısını veya sismik davranışı "doğrulanmış" diye anmak.
- "Kabul kriteri sağlandı" (band donmadan veya sonuç görüldükten sonra seçilmişse).
- "İki bağımsız çalışmada doğrulandı" (4 koşul, fy/d eksik, bir çalışmada geri dönüşümlü lif).

**Serbest (örnek):**
- "Programın lif eğilme rutini, iki yayımlanmış deney serisinden (Conforti vd., 2013; Pająk ve Wandzik, 2021) ölçülmüş malzeme özellikleriyle sınırlı bir tutarlılık kontrolüne tabi tutulmuştur; sonuçlar Ek X'te verilmiştir."
- "Conforti vd. kirişlerinde model, ölçülen eğilme momentini %1-6 muhafazakâr öngörmüştür; lifsiz referans kirişlerde de benzer bir muhafazakârlık görülmüştür, dolayısıyla lif bileşeninin doğruluğu ayrıca ayırt edilememiştir."
- "Pająk ve Wandzik kirişlerinde çelik akma dayanımı raporlanmadığından kıyas yalnız göreli artış üzerinden ve bir fy zarfı ile yapılmıştır."
- "Lif katkısı modeli, Ö1 kirişlerinin derinliği (h ≈ …), lif türü/dozu ve sismik plastik mafsal davranışı için doğrudan deneyle doğrulanmamıştır; bu kapsamda sonuçlar fib MC2010 hükümlerinin uygulanmasına dayanır."

## 3. Bulgu özeti (numaralı)

1. (Orta) Etkin n = 4 bağımsız lif koşulu (2 + 2); kiriş sayısı yanıltıcıdır (12 + 9).
2. (Orta) Conforti'de lif artışı (%8-11) ≈ lifsiz model bias'ı (+%4-6): ayırt edici güç zayıf.
3. (Orta) Pająk fy, d ve (muhtemelen) b×h sırası eksik/belirsiz; `S2_SEARCH_REPORT.md`'deki b×h = 200×100 okuması tutarsız (fiziksel olarak b = 100, h = 200); yazara teyit.
4. (Yüksek) Sonuç lcs kuralına çok duyarlı (Pająk 1,0 % için R = 0,98 ↔ 1,14); lcs ve model modu ön kayıtlı olmalı.
5. (Orta) Pająk 0,5 % noktasında model +%4 abartıyor; raporlanmalı.
6. (Orta) Derinlik/sismik/ductility aktarılamıyor; sınırlama cümlesi şart.
7. (Düşük) Pająk Mu öz ağırlığı içermiyor (~%2,5); fL ile boyut çıkarımı (b, h) doğrulaması yazarlarca.
8. (Düşük) fR girdisi ortalama, program karakteristik bekler; sapma beyan edilmeli.
9. (Süreç) Bu hakem sonuçları gördü; bant bu rapordan alınırsa veri-körü sayılmaz.

## 4. Karar tekrar

**KÜÇÜK REVİZYON.** Koşullar: (i) "doğrulama" dili yerine "sınırlı tutarlılık kontrolü"; (ii) ön kayıt (girdi tablosu, üretim konfigürasyonu, lcs ve fy/d zarfı, kabul bandı) kıyas öncesi SHA-256 ile mühürlenir; (iii) Pająk'ta fy/d/b×h teyidi istenir, gelmezse yalnız zarflı göreli; (iv) başarısız noktalar (Pająk 0,5 %) dahil tüm sonuçlar Ek materyalde; (v) ana metindeki sınırlama cümlesi korunur. Bu şartlardan biri sağlanmazsa BÜYÜK REVİZYON.
