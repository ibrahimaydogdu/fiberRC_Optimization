# Review_Round_Ex1_S2_ic.md — iç Critic, S2 (SFRC lif modeli deneysel doğrulaması) kapanış değerlendirmesi (2026-11-25)

Kapsam: salt-okunur; kod, kapı, eşik, git ve `Papers/` değişikliği yok; makale metnine yazılmadı. Karar IA'dadır.
Etiketler: ÖLÇÜM (PDF'ten kendim okudum) · ÇIKARIM (benim hesabım/yargım) · DOĞRULANAMADI.
Yöntem: alt ajan çıkarımına (`S2_PDF_EXTRACT.md`, `S2_SEARCH_REPORT.md` Tur 2) güvenilmedi; `pdftotext -layout` ile Conforti ve Pająk PDF'leri baştan okundu, Conforti Tab.6 ve Pająk Tab.7 sayfa görüntüsünden de okundu (metin çıkarımında sütun kayması var; görüntüyle teyit edildi). SHA-256 (yeniden hesaplandı): Conforti `9df57f5d…ced74d`, Pająk `f95c5ef3…bbaa6fa`; `S2_SEARCH_REPORT` T2.1 ile aynı. De Montaignac ve Colombo yeniden açılmadı; elenmeleri alt ajanın tablosuna ve açık nedenlere (sayısal fR yok; küp 68–80 MPa) dayanır, bu iki satır benim doğrulamam değildir.

## HÜKÜM: KOŞULLU ONAY

Taslak öneri (Conforti çekinceli "kısmi deneysel karşılaştırma", "S2 kapandı" denmesin, Pająk yalnız göreli yön, De Montaignac/Colombo elenir) **büyük ölçüde doğru**; üç düzeltme ve bir zorunlu koşul ekliyorum: (1) durum etiketi "KAPANDI" değil **"KISMEN KARŞILANDI"**, (2) kabul, hesap yapılmadan önce yazılı **ön kayıtlı** bir karşılaştırma protokolüne bağlanır (aşağıda §5), (3) üretim modeli (doğrusal σ–w) ile yazarların rijit-plastik modeli ayrı raporlanır, (4) Ö1 aktarılabilirliği için ek yasak cümleler.

## (a) Kapanış ölçütü karşılandı mı?

Ölçüt: "C30–C40'ta tam girdili en az 1 çalışma".

**ÖLÇÜM (Conforti vd. 2013).** Tab.1: span 2050, a = 525, h = 250, d = 210, b = 750/1000, 8Ø16 (1608 mm², %1,02) / 11Ø16 (2212 mm², %1,05). Tab.3: Rcm 48,8/45,8/44,5; fcm 40,5/38,0/36,9 MPa, "fcm = 0.83Rcm"; FRC25: fR1–fR4 = 3,01/3,20/2,99/2,69; FRC35: 3,52/3,87/3,62/3,24 MPa (EN 14651). §2.2: Ø16 akma 537, çekme 630 MPa; lif 50/0,8 mm kancalı, 1100 MPa, 25 ve 35 kg/m³. Tab.6 (görüntüde): FRC kirişlerde Mu = 187/195/189/194 (W750), 262/257/257/272 (W1000); Mu,fl = 186/186/189/189 ve 262/262/266/266; oran 0,97–1,05. Tüm 8 FRC kirişi eğilmede, beton ezilmesiyle göçtü (Tab.5; çelik kopması yok). PDF'te okunan her değer alt ajanın tablosuyla birebir eşleşti. Alt ajanın sayısal çıkarımında hata bulmadım.

**Ek bulgular (alt ajan raporunda yok veya zayıf):**
- Test yaşı (gün) Conforti'de **yazılı değil** (metinde "days"/"28" geçmiyor): BULUNAMADI.
- Küp sayısı ve fy için örnek sayısı belirtilmemiş; fcm parantezleri küp standart sapmasıdır, kiriş başına fc yok.
- Tab.6'daki Mu = Vu·a; yazarlar "Vu dış yük + öz ağırlık" der. Örnek: 692/2 = 346 kN, Vu = 356 kN: fark 10 kN, 0,75×0,25×2,5 m×25 kN/m³ = 11,7 kN'un yarısı (5,9 kN) ile **tam örtüşmüyor**; ≈ 4 kN fark (yük aktarma kirişi olabilir) açıklanamadı. Etkisi Mu'da ≈ %1–2; ölçüm belirsizliği olarak kayda geçer.
- Aynı gruptaki ikili kirişlerin Mu farkı %4,2'ye kadar (187/195; 262/257 vs 272) = ölçüm saçılması ≈ lif etkisinin yarısı.

**Hüküm.** Ölçüt **sayısal girdi düzeyinde (parti ortalamasıyla) karşılanıyor, kiriş-başına girdi düzeyinde karşılanmıyor**; fc ölçülmüş silindir değil hesaplanmış; yaş yok. fcm 36,9–38,0 MPa, EN anlamında fck ≈ 29–30 = **C30/37 penceresi içinde** (ÇIKARIM; fcm−8). "Tam girdi" ifadesi "kiriş başına fc, fy, d…" biçiminde okunursa (T2.2 başlığı böyle okuyor) ölçüt **karşılanmamıştır**; "ortalama değerlerle hesap yapılabilir" biçiminde okunursa karşılanmıştır. Tek çalışma, tek laboratuvar, tek lif, 4 konfigürasyon × 2 kiriş. **Etiket: "S2 KISMEN KARŞILANDI (Conforti 2013, parti ortalamaları)". "S2 kapandı" denmez.** Kapanış kararı IA'nındır; yalnız §5 hesabı ön kayıtla yapılıp raporlandıktan sonra, "kısmi deneysel karşılaştırma" statüsüyle.

**Pająk & Wandzik 2021 (ÖLÇÜM).** Tab.5 fc silindir 31,36/31,76/30,82 MPa (yaş yok); Tab.6 fR1–fR4 (FRC-1,0: 2,99/2,70/2,43/1,71); Tab.7 görüntüde: RC 22,93 kN, 6,31 kN·m; FRC-RC-0,5 24,84, 6,83; FRC-RC-1,0 27,77, 7,64; FRC-1,0 yalnız 7,26 kN, 2,00 kN·m. Kesit **b = 200, h = 100 mm**, 2Ø6 (ρ %0,32), örtü 15 mm, açıklık 1,6 m, etriye Ø4/70; lif geri dönüşümlü lastik teli (RSF), %0,5–1,0 hacim (39–78,5 kg/m³). **fy ve d metinde yok** (fy için "yield" yalnız süneklik tartışmasında; çelik sınıfı yazılı değil). Göreli kıyas: 7,64/6,31 = 1,211; yazarlar metinde "%20" yazıyor. **Aritmetik DOĞRULANDI.** Önemli ek bulgu: RC → FRC-RC-1,0 artışı 1,33 kN·m iken yalnız-lifli FRC-1,0 kirişin kendisi 2,00 kN·m taşıyor: **toplam, katkıların toplamı değil** (süperpozisyon yok); göreli "+%21" lif modelinin test edilmesi için fy/d olmadan kullanılamaz ve ρ %0,32 çok düşük donatı rejimi (lif baskın), Ö1 rejiminden (ρ ≥ %1, lif ikincil) farklı. Lif tipi (RSF, 39–78 kg/m³) Ö1 aralığıyla (4D/5D, 20–40 kg/m³) **uyumsuz**.

## (b) Hangi iddia kurulabilir, hangisi yasak?

**Kurulabilir (yalnız §5 ön kayıtlı hesap tamamlanıp sonuç yazıldıktan sonra ve yalnız sonuca uygun olanı):**
1. "Bu çalışmada kullanılan fib MC2010 tabanlı kesit modeli, ortalama malzeme özellikleriyle, Conforti vd. (2013)'nin 8 geniş-sığ SFRC kirişinin (h = 250 mm, ρ ≈ %1, 25–35 kg/m³ kancalı lif, fcm ≈ 37–38 MPa, beton ezilmesiyle göçen) ölçülen taşıma momentini X–Y% aralığında (işaretli) hesapladı; bu, tek bir veri kümesine dayanan kısmi karşılaştırmadır."
2. "Karşılaştırma yalnız pozitif eğilme kapasitesini, ortalama (karakteristik olmayan) dayanımlarla ve kısmi güvenlik katsayısız sınar; kesme, süneklik, sarılma bölgesi, negatif moment, çevrimsel yük, döşeme-kiriş ve sistem davranışını sınamaz."
3. "Yazarların aynı kirişler için bildirdiği Mu/Mu,fl (0,97–1,05) kendi MC2010 hesaplarıdır (bağımsız doğrulama değildir)."
4. Ek materyal: Pająk Tab.7 için "lif katkısıyla taşıma momenti RC kirişe göre %21 yüksek (Tab.7'den hesaplandı; yazarlar %20 der); donatı akma dayanımı ve d bildirilmediği için model hesabı yapılamadı."
5. Sınırlama beyanı: lif modeli ancak kısmen deneyle karşılaştırıldı; sonuçlar "model-koşullu".

**Yasak (mevcut listeye ek, kalın = yeni):** "SFRC modeli doğrulandı / validated"; "S2 kapandı"; "lif katkısı %X doğrulandı"; "lifli kiriş ekonomik/pahalı"; "tasarruf %X"; **"model C30–C40 SFRC kirişleri için doğrulandı" (tek çalışma, geniş-sığ, tek lif)**; **"Ö1 kirişleri/çerçevesi deneyle doğrulandı"**; **"lif kesme/süneklik/sarılma modeli doğrulandı"**; **"Conforti'nin Mu/Mu,fl değerleri modelimizi doğrular"**; **"Pająk deneyi modeli doğruluyor" (fy, d yok)**; **"lif katkısı güvenli tarafta" (işaret raporlanmadan)**; **"lifli ≥ lifsiz" veya "lif seçilmedi, çünkü ekonomik değil" (model hatasının işareti bilinmeden: model lif faydasını eksik hesaplıyorsa 173/180'lik lif = 0 sonucu model artefaktı olabilir)**.

## (c) Ö1 kiriş geometrisine aktarılabilirlik

| Boyut | Conforti | Ö1 (EX1_SPEC.md) | Hüküm |
|---|---|---|---|
| Kesit | 750–1000 × 250 mm, b/d 3,5–4,5 | bw 250–500, h 300–800 mm, b/d ≈ 0,5–1,2 (ÇIKARIM) | Düzlem kesit eğilme modeli genişlikten bağımsız; ama h = 250, Ö1 aralığının altında; **h 500–800 mm için kanıt yok** (çatlak genişliği–lcs–wu ilişkisi derinlikle değişir; üretim modeli doğrusal σ–w ve wu = min(lcs·εFu; 2,5) kullanıyor, `SfrcBeam.vb:9,15`) |
| ρ | %1,02–1,05, tek sıra alt donatı | Ö1 kirişleri farklı; çift sıra, üst donatı, negatif moment | Kısmen aktarılabilir (çekme kontrollü, aynı rejim); negatif moment ve basınç donatısı sınanmadı |
| Yükleme | basit mesnetli, 4 nokta, monotonik | sürekli çerçeve, deprem + yerçekimi, plastik mafsal | Yalnız monotonik pozitif moment; **sismik mafsal bölgesinde lif katkısı zaten 0 alındığı için** Ö1'in kritik bölgesi bu karşılaştırmayla sınanmıyor |
| Lif | 50/0,8 kancalı, 1100 MPa, 25/35 kg/m³ | 4D/5D 65/60 BG, fu 1600/2300 MPa, 20–40 kg/m³ | Aynı lif ailesi (kancalı, ≈ 60–65 görünüm oranı); dozaj aralığı örtüşüyor; fR değer aralığı (≈ 3–3,9 MPa) Ö1 fR1 (2,7–4,7) ile benzer. **En iyi eşleşen boyut** |
| Beton | fcm 37–38 (C30/37) | C30/C40 | C30'a iyi, C40'a kısmen (extrapolasyon) |
| Kesme | FRC kirişler eğilmeyle göçtü; PC kirişler kesmeyle (Mu/Mu,fl 0,70–0,76) | lifli VRd,F kesme modeli kullanılıyor | Kesme için yalnız **tek yönlü alt sınır** (FRC kirişlerde Vu ≥ ölçülen) elde edilir; kesme modeli doğrulanmış sayılmaz; geniş-sığ kiriş kesmede ayrıca avantajlı (yazarlar: PC'de %20–25 ek dayanım) |
| Ölçüm kayması | Mu saçılması ± %4 | — | fibre etkisi (≈ %8–10) saçılmanın 2 katı: tek tek kirişte değil, ortalamada ayırt edilebilir |

**Önemli ÇIKARIM (kendi hesabım, bağımsız el hesabı, mertebe kontrolü):** ρ ≈ %1'de eğilme **donatı akmasıyla belirleniyor**; W750 PC için As·fy = 863,5 kN, a = 33 mm, M ≈ 167 kN·m (yazarlar 169). fc'nin ±%10 değişmesi M'yi < %1 oynatır. Bu yüzden (i) "fc silindirden değil küpten hesaplandı" çekincesi Mu karşılaştırması için **önemsiz**, (ii) test **fy ve d'ye çok duyarlı** (fy parti ortalaması ve d nominal; ±%2 fy ≈ ±%2 M), (iii) deney esas olarak kol ve lif çekme bloğunu sınıyor. Rijit-plastik fR3/3 ile W750-FRC25 için kaba hesap (ACI bloğu, β1 = 0,78) M ≈ 182 kN·m; ölçülen 187/195. Mertebe tutarlı, ama bu el hesabı **ön kayıtlı hesap değildir** ve sonuç olarak raporlanmaz.

Sonuç: Conforti, Ö1'in lifli kirişi için **yalnız sağ-tarafı "kesit eğilme + kancalı lif + 25–35 kg/m³ + C30"** alt kümesini besler. Ö1'in lif katkısının **gerçekte kullanıldığı** (sarılma dışı, orta bölge pozitif moment) rejimle en yakın; Ö1'in baskın riskleri (sismik, kesme, C40, derin kiriş) kapsam dışıdır.

## (d) Bu kabul sonuca bağlı seçim riski taşıyor mu?

**Evet, kontrol altına alınabilir ama şu an açıktır.**
1. **Ölçüt önceden yazılmış ve ölçüt dışı gevşetme yapılmamış (olumlu):** "C30–C40, tam girdi, ≥ 1 çalışma" 2026-11-24'te tanımlandı; Conforti bu pencerede sonradan seçilmedi, 4 adaydan 1'i, elenenler gerekçeli (fR yok; küp 68–80; fy, d yok). Seçim yöntemi sonuca bakmadan yapılmış (model henüz Conforti ile hesaplanmadı).
2. **Risk 1, ölçütün yorumunun esnetilmesi:** "tam girdi" kiriş-başına okunursa Conforti elenir; parti-ortalaması okunursa girer. Tek aday kalınca ölçütün **adaya göre** yorumlanması klasik seçim yanlılığıdır. Çare: yorum şimdi yazılsın (§5, madde 0) ve makalede "parti ortalaması girdili kısmi karşılaştırma" diye açıkça belirtilsin; kapanış etiketi kullanılmasın.
3. **Risk 2, hesap serbestlik dereceleri:** üretim modeli (doğrusal σ–w, wu = min(lcs·εFu; 2,5), lcs seçimi) mi, rijit-plastik (yazarların fR3/3) mi; ACI dikdörtgen blok mu, MC2010 parabol-dikdörtgen mi; fy ortalama mı nominal 500 mi; fcm mi fck mi; fR ortalama mı karakteristik; εcu. Sonuç görüldükten sonra bunlardan biri seçilirse sonuca bağlı seçim olur. Çare: hepsi önceden listelenir, tamamı raporlanır, birincil varyant = üretim modeli (Ö1'de çalışan).
4. **Risk 3, yön:** model lif faydasını **eksik** hesaplıyorsa (muhafazakâr; doğrusal σ–w, sarılma bölgesinde 0, fR3/3), "lifli senaryoda lif seçilmedi (173/180)" bulgusu model artefaktı olabilir; **fazla** hesaplıyorsa güvensiz yönde. Bu yüzden ölçüt iki yönlü ve işaretli olmalı; "güvenli taraf" yalnız işaret gösterilince söylenir.
5. **Risk 4, "bağımsızlık":** yazarların Mu,fl'si aynı fR3/3 formülü; bizim rijit-plastik varyantın tutması beklenen, düşük bilgi içerikli sonuçtur; doğrusal σ–w (üretim) varyantının tutması esas bilgi.
6. **Risk 5, çoklu karşılaştırma değil ama küçük örnek:** 8 kiriş = 4 bağımsız konfigürasyon, tek parti/laboratuvar; istatistik anlamlılık iddiası yok.

## (e) Ek analiz önerilir mi? Evet, §5 ön kaydıyla

**Öneri: ÇEVRİMDIŞI** hesap (program salt-okunur; PCR gerekmez; AGENTS kural 7). `RcCore/SfrcBeam.vb` DLL'i bir test projesinden çağrılabilir, ya da bağımsız Python; tercihen **ikisi** (çapraz kontrol: V3 deseni). Üretim DLL'i değişmez; SHA-256 kaydedilir.

### §5. Ön kayıtlı karşılaştırma protokolü (hesaptan ÖNCE `03_Code_Execution/S2_CONFORTI_PREREG.md` olarak yazılıp IA onayına sunulur)

0. **Ölçüt yorumu:** parti ortalaması girdili (fc, fy parti/çap ortalaması; d = 210 nominal), yaş bilinmiyor; durum etiketi "KISMEN KARŞILANDI".
1. **Veri:** Conforti Tab.1/3, §2.1–2.2, Tab.5/6. Girdiler tablosu (değer, sayfa, ≤ 25 sözcük alıntı), bu raporun §a değerleriyle. Hiç parametre kalibre edilmez/ayarlanmaz.
2. **Model varyantları (hepsi raporlanır):** V1 üretim modeli (doğrusal σ–w, wu = min(lcs·εFu; 2,5); lcs tanımı Ö1'deki gibi); V2 rijit-plastik fR3/3 (yazarlar); V3 lifsiz referans (fR = 0). Basınç: Ö1'deki ACI bloğu (birincil); duyarlılık: fy nominal 500 / ölçülen 537; fcm ±%5; d ±5 mm. Güvenlik katsayısı yok (γc = γs = γF = 1; φ = 1), ortalama dayanımlar.
3. **Hesaplanan:** her 12 eğilmeyle göçen kiriş (8 FRC + 4 MSR) için Mmodel; oran R = Mexp/Mmodel; MSR kirişleri **önce** (lifsiz kısım kapısı).
4. **Kabul bantları (hesaptan önce sabit, sonradan değişmez):**
   - **G0 (lifsiz taban):** 4 MSR kirişi, V3 için R ∈ [0,93; 1,07] (yazarlar 1,00–1,05; Tab.6). G0 başarısızsa FRC karşılaştırması yorumlanamaz (donatı/beton tarafı hatalı).
   - **G1 (FRC, birincil V1):** 8 kirişin her biri R ∈ [0,90; 1,10]; ortalama R ∈ [0,95; 1,05]; değişim katsayısı ≤ %5.
   - **G2 (ayırt edicilik):** V1'in ortalama |R−1| değeri V3'ten küçük; ve ölçülen lif artışı (FRC ortalaması − MSR ortalaması: W750 ≈ +14,8 kN·m; W1000 ≈ +24 kN·m; ÇIKARIM, Tab.6'dan) model artışının [0,5; 1,5] katı. Not: ±%10 bandı lifsiz modeli (R ≈ 1,13–1,14, ÇIKARIM) ancak sınırda reddeder; bu yüzden G2 şarttır.
   - **G3 (işaret):** ortalama R > 1 ise model muhafazakâr (güvenli), < 1 ise güvensiz; işaret ve büyüklük makalede açıkça yazılır.
5. **Sonuç dili:** G0–G2 geçti → "tek veri kümesiyle uyumlu (kısmi karşılaştırma)", yasak liste aynen geçerli; biri kaldı → sonuç **olduğu gibi** raporlanır, bant revize edilmez, Ö1 lifli sonuçları "model-koşullu, deneyle uyuşmadı" etiketiyle ve işarete göre duyarlılık (fR ± hata) eklenir.
6. **Kayıt:** program DLL SHA-256, hesap betiği SHA-256, girdi tablosu; sonuç `04_Results/s2_conforti/`; ek materyal dizinine (`SUPPLEMENTARY_INDEX.md`) satır.
7. **Pająk:** hesap yapılmaz (fy, d eksik; tahmin yasak). Yalnız Tab.7 oranlarının ek materyalde "yazar verisi, model karşılaştırması yok" biçiminde sunumu. fy ve d için yazar talebi (`S2_AUTHOR_REQUEST_DRAFT.md`) yalnız yazara özel, firma/proje bilgisi içermeyen biçimde, IA/ST adresinden; yanıt gelirse ayrı bir ek karşılaştırma.

## Madde madde bulgu (denetçi notu)

| # | Bulgu | Önem | Durum |
|---|---|---|---|
| 1 | Alt ajanın Conforti sayısal çıkarımı PDF'le birebir (Tab.1, 3, 5, 6; fy; lif) | — | ÖLÇÜM, hata yok |
| 2 | Test yaşı Conforti'de yok (T2.2/T2.4'te belirtilmemiş) | Düşük | Rapora ekle |
| 3 | Vu − P/2 = 10 kN ≠ öz ağırlık/2 ≈ 5,9 kN; ≈ 4 kN açıklanamadı | Düşük (Mu'da ≈ %1–2) | DOĞRULANAMADI |
| 4 | Üretim modeli doğrusal σ–w; yazarların Mu,fl'si rijit-plastik | Yüksek | Her iki varyant raporlanmalı |
| 5 | fc önemsiz, fy/d belirleyici (ρ ≈ %1) | Bilgi | "fc küpten türetildi" çekincesi etkisiz; fy parti ortalaması asıl çekince |
| 6 | Pająk: RC→FRC-RC-1,0 artışı < yalnız-FRC taşıması (süperpozisyon yok), ρ %0,32 lif baskın rejim | Orta | Yalnız yön; model testi değil |
| 7 | 173/180 lif = 0 bulgusu model işaretine duyarlı | Yüksek | G3 işaret şartı |
| 8 | Ölçüt yorumu (kiriş-başına vs parti ortalaması) aday sonrası esnetilmesin | Orta | Madde 0'da yazılı |

## Tek kullanıcı-onay cümleleri (IA'nın onaylayacağı)

1. **"Conforti vd. (2013) S2 için 'kısmen karşılanan' tek veri kümesi olarak kabul edilsin; 'S2 kapandı' denmesin; Pająk yalnız göreli yön olarak ek materyale; De Montaignac ve Colombo elensin; hesap, bu raporun §5 ön kaydı IA onayıyla `S2_CONFORTI_PREREG.md` olarak yazıldıktan sonra çevrimdışı (program ve DLL değişmeden) koşulsun ve sonuç bantlara bakılmaksızın aynen raporlansın."**
2. (İsteğe bağlı, bağımsız) **"Pająk ve Wandzik'e fy ve d için, yalnız bu kalemleri isteyen, firma/proje bilgisi içermeyen tek yazarlık bir talep IA/ST adresinden gönderilsin; yanıt yoksa karşılaştırma yapılmasın."**

## Özet tablo

| Soru | Hüküm |
|---|---|
| (a) Ölçüt karşılandı mı? | KISMEN (parti-ortalama girdi düzeyinde; kiriş-başına değil; fc hesaplanmış; yaş yok). "S2 kapandı" denmez |
| (b) İddia | Yalnız pozitif eğilme, tek veri kümesi, işaretli sapma; model doğrulandı yasak |
| (c) Ö1 aktarılabilirlik | Lif tipi/dozajı/C30/pozitif eğilme için iyi; h 500–800, C40, kesme, sismik, negatif moment için yok |
| (d) Seçim riski | Var; ön kayıt, çoklu varyant raporu ve işaret şartıyla kontrol edilir |
| (e) Ek analiz | Evet, çevrimdışı, §5 bantlarıyla; Pająk için hesap yok |
| Karar | **KOŞULLU ONAY** |
