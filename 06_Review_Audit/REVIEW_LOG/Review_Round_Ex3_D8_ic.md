# Review_Round_Ex3_D8_ic.md — İç Critic: Ö3 D-8 (aktif DOF / Wy), D-2, D-3 ve Ö3'ün makaledeki rolü

**Tarih:** 2026-11-22 · **Rol:** iç Critic (dış hakem raporunu görmeden yazıldı) · **Girdi:** `EX3_SPEC.md` v0.2 (§5.1, D-2, D-3, D-8), `04_Results/ex3/v0b/V0B_FINDINGS.md` (v0b + v0c), `04_Results/ex3/v0c/v0c_log.txt`. Yeni ETABS koşusu yapılmadı; aşağıdaki yeni sayılar log'daki sayılardan elle türetilmiştir (ÇIKARIM, V0d ile doğrulanmalı).
**Hüküm: KOŞULLU ONAY.** D-8 için seçenek (i) önerilir, ama V0c'nin sınırlı okuması gerçek kapsamı eksik gösteriyor (aşağıda 1.2, 1.3). D-2 ve D-3 v0.2'deki biçimleriyle onaylanmaz; revize edilmelidir. Kampanya, pilot ve kodlama IA onayı olmadan başlamaz (AGENTS kural 10).

---

## 1. Kanıt okuması ve eksik kalan noktalar

### 1.1 V0c'nin doğru bulduğu
- Aktif DOF UX, UZ, RY; UY/RX/RZ kapalı (log "ACTIVE DOF = True,False,True,False,True,False"). Wy taban kesmesi FY = −19,32 kN, uygulanan 67,29 kN'un %28,7'si. Bu denge ihlali DOF kısıtının doğrudan belirtisidir; tutarlı.
- Kolon yönelimi: 25×30 kolonda 250 mm global X, 300 mm global Y (I33 = T2·T3³/12 ile tutarlı); V0b'deki "300 mm X" düzeltmesi doğru.
- Wx taban kesmesi −56,10 kN = uygulanan toplam. Wx tarafı kendi içinde tutarlı.

### 1.2 V0c'nin eksik bıraktığı: kusur yalnız Wy'yi etkilemiyor (ÇIKARIM, V0d gerekir)
RX ve UY kapalıyken ETABS bu serbestlik derecelerini tutulu sayar. Sonuçlar:
- Y doğrultulu kirişler (çerçeve 13–24) düşey düzlemdeki uç dönmeleri (RX) sıfır olduğundan **iki ucu ankastre** davranır; kolonlara moment aktarmazlar (RX dengesi zorlanmaz).
- Kolonlarda Y doğrultusunda eğilme (global X ekseni etrafında) yerçekimi altında da oluşmaz; kolon pratikte yalnız X–Z eğilmesi + eksenel yük görür. Tezin "iki eksenli" kolon tasarımı fiilen tek eksenlidir.
- Dolayısıyla tezin yalnız Wy'li değil, **yerçekimi** sonuçları da (5 m kirişler, kolon Y-moment) etkilenmiş olabilir. V0c bunu "tezin hangi sonuçlarının Wy ile belirlendiği kontrol edilmedi" diye daralttı; kontrol kapsamı yerçekimini de içermeli.

### 1.3 Yeni ve daha ağır işaret: tezin yerçekimi yük yolu alan yükünü korumuyor olabilir (ÇIKARIM)
Log §C: Live FZ = 432,00 kN, Dead FZ = 1 218,15 kN. Elle kontrol:
- Live: kiriş çizgisel yükleri 10,00 (kat) ve 2,00 (çatı) kN/m. **Yalnız X doğrultulu kirişlere** (kat başına 3 hat × 2 açıklık × 6 m = 36 m) uygulanırsa 36·10 + 36·2 = **432 kN**: logla birebir. Tüm kirişlere (66 m/kat) 792 kN, yalnız Y kirişlerine (30 m) 360 kN verirdi. Tek tutarlı okuma: **Y kirişlerinde alan yükü yok**.
- Plan alanı 12 × 10 = 120 m²; alan yükü korunsaydı Live = 120·(4,00 + 0,80) = **576 kN**. Model 432 kN taşıyor (%75). Dead için de aynı oran (kiriş/kolon öz ağırlığı ≈ 330 kN çıkarılınca ≈ 890 kN levha yükü; alan karşılığı 1 228 kN; ≈ %72).
- Ek olarak orta X hattında (y = 5) tributary 5 m olması gerekirken tek bir 2,5 m değeri (12,00 / 10,00 kN/m) kullanılmış görünüyor (V0a yalnız tek değer listeledi).
- Sonuç: spec §3 "Okuma B" (alan × 2,5 m) tez modelinin bire bir betimlemesi olarak doğru olabilir, ama bir **denge-tutarlı yük yolu** değildir. Bunu bu oturumda doğrulayamadık (kiriş başına yük okunmadı) → V0d.

### 1.4 Rüzgâr vektörü: ön kayıt eşiği zaten tetikleniyor (ÇIKARIM)
- Wx tributary: 2,30 = 0,92·2,5; 4,60 = 0,92·5; düğüm 2,53 = 1,01·2,5; 5,05 = 1,01·5. Düğüm yükleri 5–7 m bandı için 2 m yerine ≈ 1 m yükseklik karşılığıdır (Wx etkin yükseklik 3,5 + 1,5 + 1,0 = 6,0 m; tam cephe 7 m için 0,92·5 + 1,01·2 = 6,62 kN/m → 66,2 kN). Wy düğümü 6,03, 1,01·6 = 6,06 ile %0,5 farklı (küçük, not).
- Spec §3.1 yedek kuralı (kat kuvveti) F = 32,20 + 17,68 = **49,88 kN**; EDB 56,10 kN: fark **+%12,5**. Spec'in kendi cümlesi: fark %5'i aşarsa kural duyarlılık noktasıdır. Eşik aşıldı; "ana seri = EDB" ön kaydı bu durumda zaten çifte ana seri riski taşıyor.
- Wy için EDB geçerli bir ana seri olamaz (etkisiz); yani ön kayıtlı kural Wy'de **uygulanamaz**.

### 1.5 Yönelim notu
Spec C1–C3 aralıkları x ve y için aynıdır (250–500); eksen adlandırması (N&C "x×y" ↔ global X/Y, B-1) arama uzayını değiştirmez, yalnız yasak olan N&C kıyasını etkiler. B-1 bu yüzden engel değildir.

---

## 2. Kararlar

### D-8: (i) tam 3B DOF + etkin Wy — ÖNERİ: (i), koşulları ile
**Gerekçe:**
1. N&C kaynağı "tri-dimensional" ve "extreme wind loads in both x and y ... six combinations" der (spec 0.1, 0.5). (ii) kaynağın açık tanımına ters düşer; (i) uyumludur.
2. Spec zaten 3B kuruludur (FrameSpec3D, g1 iki eksenli, g6/g7 her eksen). (ii) uygulanırsa FEM'e özel bir "DOF kapat" kipi yazmak ve iki eksenli kolon kısıtını fiilen tek eksene indirmek gerekir; kendi spec'imizle çelişir.
3. Tez EDB'sindeki DOF kısıtı bir modelleme yan etkisi olarak okunuyor (kasıt kanıtı yok); onu yeniden üretmek bilinen bir kusuru yeniden üretmektir. Bu, Anti-hallucination ruhuna (kural 11) ve "tez kodu şüpheli → doğrulama zorunlu" kullanıcı kararına (MEMORY 3b) aykırıdır.
4. ETABS'in varsayılanı zaten 6 DOF'tur; doğrulamada ek çaba yok.

**Koşul/risk:** (i) tek başına yeterli değil. Rüzgâr yükünün kirişsiz/diyaframsız yalnız x = 0 kolon hattına uygulanması 3B'de belirsiz bir yük yoludur (yük komşu hatlara zayıf eksenli kiriş eğilmesiyle taşınır). Bu D-3 ile birlikte çözülmelidir (aşağıda). Tez EDB'si bu durumda yalnız **X–Z düzlem referansı** olarak kullanılabilir (Wx kıyası tek başına yeterince temiz değil, çünkü yerçekimi tarafı da DOF'tan etkilenir; 1.2). Kullanım: üç X hattının her biri düzlem çerçevedir; Ex2 (2B) çekirdeği veya Ö3 FEM'in 2B kipi ile Dead/Live/Wx kıyası yapılabilir, ancak ancak V0d kiriş başına yükleri okuduktan sonra. Bu isteğe bağlıdır; V2-a'nın asıl kontrolü FEM ↔ **kendi kurduğumuz yeni ETABS modeli**dir, tez EDB'si değil.
**Alternatif (ii) reddedilir** (gerekçe 1–3); yalnız "tez gibi" kıyas ek materyalde duyarlılık olarak istenirse X–Z kipi ek kol olabilir (öneri: yapılmasın, değer katmaz).

### D-2 (rüzgâr) — REVİZE ÖNERİSİ
- **Ana seri = N&C Tablo 1 basınçları × tributary (kat kuvveti kuralı), her iki eksen, +W**; ±W ek kapsam (aynı).
- **EDB vektörü (Wx 56,10; Wy 67,29 kN)** ana seri değil, **duyarlılık noktası** (ek materyal). Neden: (a) Wy EDB'de etkisiz; (b) EDB vektörü N&C'nin belgelenmiş bir kuralı değil, tezin kolon + çatı-düğümü uygulamasıdır; (c) %12,5 farkla spec'in kendi %5 eşiği tetiklendi; (d) kural tek cümlede yazılabilir (okunabilir, tekrarlanabilir).
- **Ön kayıt değişikliği** biçimi: "ana seri = EDB" cümlesi (spec §3.1) kampanya, pilot ve kural dondurma **öncesi**, V0c kanıtıyla, tarihli ve gerekçeli olarak değiştirilir; post-hoc değildir ve etiketlenmez; ama revizyon kaydı §15'e eklenir. Bu, "sonuç görülmeden" şartını sağlar (hiçbir Ö3 sonucu yok).
- Duyarlılık W × {0,5; 1; 1,5} zaten EDB vektörünü (≈ ×1,125) kapsar. g9 notu: tez EDB'sindeki en büyük üst kat ötelenmesi 8,28 mm (düğüm 13, Wx) iken eşik 14 mm; W × 1,5 → ≈ 12,4 mm, yani eskalasyon eşiğine yakın; küçük kesitli adaylarda aşılması mümkün. Pilotta ölçülür (g9 kuralı değişmez).

### D-3 (diyafram/döşeme) — REVİZE ÖNERİSİ (V0b önerisinin tersi)
- v0.2/V0b önerisi "diyaframsız, tez modeliyle uyumlu" idi. D-8 (i) ile gerekçesi (tez modeliyle uyum) ortadan kalkar: tez modeli 3B değildi. 3B'de kirişlerin eksenel rijitliği diyafram rolü oynar ama Y hattında zayıf-eksen eğilmesiyle, belirsiz biçimde.
- **Öneri:** ana model **rijit diyafram** (FEM ve ETABS aynı; kat başına UX, UY, RZ bağlı), rüzgâr kat kuvvetleri kat kütle merkezine/düğümlere tributary; **diyaframsız** varyant ek materyal. Gerekçe: gerçek RC döşeme diyaframdır; yük yolu iyi tanımlıdır; Ö1 yığını diyaframı zaten destekler; kiriş eksenel çekmesi ≈ 0 olur (PCR-24 kodlu kalır; spec §5.1 orijinal beklentisi geri döner). Kiriş çizgisel yük (alan nesnesi yok) ana model kalır.
- **Yeni açık kalem D-9 (yerçekimi yük yolu):** 1.3'teki bulgu doğrulanırsa tezdeki "alan × 2,5 m çizgisel" yük yolu denge-tutarlı değildir. Ö3 ana modeli için seçenek: (A) **iki yönlü paneller, alan yükünü koruyan** eşdeğer üçgen/yamuk çizgisel yükler (6 m kirişe yamuk, 5 m kirişe üçgen; panel tabanlı desen kuralı D-4 ile doğal uyumlu) veya (B) tek yönlü (levha 5 m açıklıkta, yük yalnız 6 m kirişlere, hat başına 2,5/5/2,5 m). **Öneri A** (denge, ACI geleneksel). Bilinen risk: spec §3 elle hesabı A'nın talebi N&C B1 kesitinin kapasitesinin 1,7–2,3 katı gösteriyor → kutu fizibilite testi pilotun ilk sorusu kalır; sıkışırsa raporlanır, post-hoc kutu genişletilmez. Karar IA'dadır; **V0d** (kiriş başına yük okuması) öncesi seçilmemelidir.

---

## 3. Ö3'ün makaledeki rolü (öneri)

1. **Rol:** "3B yerçekimi + rüzgâr rejiminde (deprem yok) üçüncü uygulama"; kaynaktan alınan: geometri, yük büyüklükleri, kesit aralıkları, birim tipi. **Sonuçlar yalnız bizim modelimizle** (N&C ile karşılaştırma yok; spec yasak listesi korunur: "N&C yeniden üretildi", "ucuz/pahalı", USD ↔ TL).
2. **N&C tutarlılığı:** (i) ile model kaynağın tanımına (3B, x ve y rüzgâr) uyar; sapmalar §12'de beyan edilmeli: E = 200 GPa, ACI 318-14 (Küba standardı yok), kombinasyon katsayıları N&C'ninkiler, kiriş fc' {30, 40} ve ayrıca yerçekimi yük yolu seçimi (D-9).
3. **Tezin geçersiz Wy sonuçları makaleye girmez.** Tezden Ö3 için **yalnız** geometri/yük/grup teyidi kullanılır (zaten spec §12). Tezin Ö3 tasarım sonuçları (kesitler, maliyet) makalede **raporlanmaz ve kıyaslanmaz.**
4. **ST'ye dürüst atıf:** makalede tez, kaynak verinin türetildiği çalışma olarak (Turan, yıl) atıf alır; "tezin modeli hatalıdır" cümlesi makaleye **yazılmaz**; yöntemde nötr beyan: "model, altı serbestlik derecesi etkin olacak biçimde yeniden kurulmuştur; sonuçlar yeniden hesaplanmıştır." Tezin DOF kısıtı bulgusu ST'ye ve IA'ya **özel olarak, kanıtla (log + elle hesap)** iletilir (HANDOFF'a iç not; repoda "hatalı" dili kullanılmaz, "kısıtlı DOF" gibi olgusal dil). Tezin düzeltme/savunma etkisi ST'nin kararıdır.
5. **Beklenti uyarısı:** Ö3'te lifin 0'a yapışma olasılığı yüksek (Ö1 Faz 3c: 173/180); gravite/sehim ve Av,min belirleyici. "Lif ekonomik/pahalı" iddiaları yasak; ana değer: yöntemin 3B + rüzgâr + iki eksenli kolonla çalıştığının gösterimi ve duyarlılık tabloları.
6. **Çıkış kapısı (öneri):** V0d + pilot sonuçlarında kutu fizibilitesi yoksa veya süre 6 haftayı aşıyorsa Ö3 makaleden **ek materyale** düşürülür; kural şimdi yazılır (post-hoc olmasın).

---

## 4. Yapılacaklar (sıralı; IA onayı sonrası)

| # | İş | Ürün |
|---|---|---|
| 1 | IA'dan D-8 (i), D-2, D-3 revizyonu ve D-9 seçeneği (A/B) için karar | HANDOFF kaydı |
| 2 | **V0d (salt okuma):** kiriş başına çizgisel yük (hangi kiriş, hangi değer), yerçekimi altında Y kirişi uç momentleri ve kolon M2; Dead/Live toplamının elle toplamla karşılaştırması; rüzgâr 5–7 m bandı | `04_Results/ex3/v0d/` |
| 3 | `EX3_SPEC.md` v0.3: §3.1 (D-2), §5.1 (D-3), §13 (D-8, D-9), §15 revizyon kaydı; yasak listesine "tezin Ö3 sonuçları" eklenir | spec |
| 4 | FEM/ETABS: rijit diyafram, GetActiveDOF = 6 DOF kapısı V2-a'ya eklenir (kapı: tümü True) | iş 2, 8, 8b |
| 5 | Wx/Wy kat kuvveti birim testi (49,88 / 59,85 kN elle; Wy cephe 12 m: 38,64 + 21,21 = 59,85) | iş 7b |
| 6 | Kampanya ön kaydı (`EX3_CAMPAIGN_PREREG.md`), W ve D-9 duyarlılıkları, çıkış kapısı kuralı | iş 9 |
| 7 | ST/IA özel notu (DOF kısıtı, yerçekimi etkisi; kanıt dosyaları) | HANDOFF iç not |
| 8 | CODE_PROVISIONS_EVIDENCE A-satırları (B-5) | kod hükümleri |

**Kalan riskler:** V0d bulguları 1.3'ü yanlışlarsa D-9 gereksiz kalır (yük korunuyor demektir); 1.2 doğrulanmazsa tezin etkisi daha dar çıkar; rijit diyafram FEM'de kısıt (master-slave) kodlaması ek iş; A yük yolu kutu fizibilitesini bozabilir.
