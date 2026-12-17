# Review_split_paragraph_critic.md
Tarih: 2026-12-16. Rol: Critic (salt okunur; hiçbir taslak dosya değiştirilmedi). Kapsam: Conclusions EN/TR paragraf bölünmesi, Intro satır 21, Supplementary S5/S7/S-19/S-20, Meskenas künyesi.

## VERDICT: REVISE (1 kırmızı çizgi + 3 yüksek; hepsi küçük düzeltme, sayılar doğru)

Sayısal doğrulama: Meskenas rakamlarının tümü REPORT.md / s2_results.md / PREREG ile uyuşuyor (G0 R = 0,682 / 0,995 / 1,024, bant 0,93-1,07; Seri 1 %21-32 altında; R 1,02-1,10 ve 1,16-1,19; ΔM oranı 0,07-0,81 → sekiz kirişte de model artışı küçük; açıklık 3000 mm; Şekil 8 raster 300 ppi PREREG §2; öz ağırlık varyantı +2,36 kN·m, G0 1/3; hiçbir varyantta G0 geçmedi). Scopus: 16 sorgu, sorgu başına ilk ≤50 atıf-sıralı kayıt, 46 aday (tabloda C-11, A-5, B-16, D-9, E-5 = 46), 11 tam metin (GRUP1-3 = C-1..C-11), 2026-12-15 doğru. Meskenas künyesi REFERENCES_ALL.md:68 ve MANUSCRIPT_*.md:595 aynı, APA 7 biçimi diğer girişlerle tutarlı (dergi italik, cilt italik, DOI https). Metin içi "Meskenas et al., 2021" / "Meskenas vd., 2021" Conforti ile aynı biçimde.

## Bulgular

### 1. KIRMIZI ÇİZGİ (numaralama çelişkisi): Ek Materyalde iki "S7"
- `05_Supplementary_EN.md:130` "S7. Derivation of reinforcement ... (pseudo-code)" ve `:180` "S7. Notes on the comparison ... Meskenas". TR aynı (`_TR.md:130`, `:180`).
- `02_Methods_EN.md:33` ve `02_Methods_TR.md:33` "Section S7 / Bölüm S7" = sözde-kod. Buna karşılık S5 paragrafı (`_EN.md:121`, `_TR.md:121`) "Section S7 / Bölüm S7" ile Meskenas'ı kastediyor. Aynı atıf iki farklı bölüme gidiyor. Ayrıca Meskenas bölümü S6 (Conforti) ile ilişkili olduğu halde sözde-koddan sonra (sıra bozuk).
- Düzeltme: Meskenas bölümünü S8 yap (EN+TR başlık `:180`), S5 atıfını "Section S8 / Bölüm S8" yap (`:121`), S-19/S-20 öğe satırlarında "Section S8" ekle. S7 (sözde-kod) kalır; Methods atıfı değişmez. Alternatif: Meskenas'ı S6'nın altına alıp S7'yi S8 yapmak Methods atıflarını bozar, önerilmez. S7 içindeki "Section S6" atfı (Conforti) doğru.

### 2. YÜKSEK: TR Sonuçlar paragraf bölünmesi tutarsız (EN ile eş değil)
- `05_Conclusions_TR.md:13` içinde "Her iki karşılaştırmada güvenlik katsayıları 1 alınmış, ortalama ölçülmüş girdiler kullanılmıştır ve kesit rutinine karşılık gelen $f_R$ girdileri karakteristik değildir." cümlesi hâlâ sınırlama paragrafında, "ETABS okumasını içermez" cümlesinden sonra duruyor. Karşılaştırmalar artık yalnız satır 15'te tanıtıldığı için "Her iki karşılaştırmada" öncülsüz (antecedent kaybı).
- `05_Conclusions_TR.md:15` EN'de bulunan "Denklem 20 ayrıca koşturulmadı" cümlesini içermiyor; güvenlik katsayıları cümlesi de yok. Yani TR'de Denk. 20 uyarısı Sonuç'tan tamamen kaybolmuş (S6/S7'de var, ana metinde yok).
- TR `:15` sonunda "Taranan diğer yayımlanmış kiriş serilerinde girdiler eksiktir..." cümlesi duruyor; görev tanımına göre kaldırılmış olmalıydı (EN'de kaldırılmış). Bu cümle ayrıca arama kapsamını belirsiz bırakıyor ("taranan").
- "Lifle ilişkili maliyet farkları bu nedenle model tabanlı okunmalı" (TR `:15`) şu an Meskenas betimsel cümlesinden ve "Bu karşılaştırma Ek Materyal'de verilmiştir"den önce; "bu nedenle" bağlanacak sebep (güvenlik katsayıları, ortalama girdiler) TR'de başka paragrafta.
- Düzeltme (TR `:15` sonu, EN `:15` ile eşleştir): "... Göçme biçimi üç seride de bildirilmemiştir ve neden ayrıştırılamaz. Bu karşılaştırma Ek Materyal'de verilmiştir. Programın üretim tasarım yolunun kullandığı yinelemeli $l_{cs} = \max(h - c, 0{,}2h)$ kuralı (Denklem 20) bu karşılaştırmalarda ayrıca koşturulmamıştır; bunlar o kuralı sınamaz. $0{,}2h$ alt sınırı bu çalışmada benimsenmiş sayısal bir sınırdır, Model Code'da yoktur ve ortalama çatlak aralığı $s_{rm}$ ihmal edilmiştir. Her iki karşılaştırmada güvenlik katsayıları 1 alınmış ve ortalama ölçülmüş girdiler kullanılmıştır; kesit rutinine karşılık gelen $f_R$ girdileri karakteristik değil, deney ortalamasıdır. Lifle ilişkili maliyet farkları bu nedenle model tabanlı okunmalı, pratik uygulamadan önce donatılı çelik lifli betonarme kirişlerde deneysel teyit önerilir." ve `:13`'ten ilgili cümleyi sil. "Taranan diğer ... eksiktir" cümlesini sil.

### 3. YÜKSEK: Ana metin Meskenas karşılaştırmasını sadece Sonuçlar'da taşıyor
- Sonuç paragrafı (EN/TR `:15`) Meskenas verilerini (R değerleri, G0 kalması) veriyor, fakat `04_Discussion_EN.md:19` / `_TR.md:19` (Bölüm 4.2) yalnız Conforti'yi anlatıyor ve başlığı "comparison with published beams". Methods'ta Meskenas yok. Sonuçlar'a Tartışma'da olmayan bir bulgu giriyor; bu kırmızı çizgi 8/11 sınırında (özetlenmemiş sayı). Ayrıca Conforti sayıları (%8-11, tüm lifli kirişler ezilmeyle göçmüş) da Sonuçlar'da bulunup Tartışma'da yok.
- Düzeltme: Bölüm 4.2'ye Meskenas için 3 cümlelik kısa paragraf ekle (ön kayıtlı bant, G0 sonucu, "lifli kiriş karşılaştırması yorumlanamaz", ayrıntı Ek S8) ve Sonuç `:15` başına "(Section 4.2; Supplementary Material S6 and S8)" atfı koy. Mevcut "[RESULT PENDING: outcome of the Conforti comparison ...]" işaretçisi (`04_Discussion_EN.md:19`) kalmalı ama Meskenas sonucunun artık belirli (G0 kaldı) olduğu "S2 closed/validated denmez" notuyla birlikte yazılsın. Sonuç `:13` baştaki "[Sonuçlar ... YAPI]" notu ile `:15` paragrafı kendi içinde artık kesin sonuç bildiriyor; paragrafa "[Critic/IA kapısı bekler]" işareti konmalı (kapı 10: IA onayı yok).

### 4. YÜKSEK: Sonuç `:13` ile `:15` arasında f_R karakteristik/ortalama çelişkisi (EN)
- EN `:13`: "residual flexural strengths ... are characteristic values supplied by the fibre manufacturer". EN `:15`: "the f_R inputs corresponding to the section routine are not characteristic values". Okuyucu çelişki görür (örneklerde karakteristik, karşılaştırmalarda ortalama). Düzeltme: `:15` cümlesini "in both comparisons the f_R inputs are test means (batch means for Conforti et al.; Table 4 values assumed to be means for Meskenas et al.), not characteristic values" yap. Meskenas'ta "ortalama kabul edilir" PREREG §2'de beyan edilmiş; Sonuç bunu açık söylemiyor.

### 5. ORTA: EN `:13` akış
Madde 1'de istenen kontrol: "The residual flexural strengths ... manufacturer" şimdi lif dozu cümlesinden ("All re-analysed Example 3 designs have a fibre dose of zero ... [RESULT PENDING]") sonra geliyor. Öncül kaybı yok ("The residual flexural strengths" yeni konu, tanımlı). Ancak "so no ETABS reading of a fibre section is part ..." ile "The residual flexural strengths ..." arasında konu geçişi sert. Öneri: araya "The fibre inputs have a further limitation." koy (anti-AI listesinde değil). Çift/çelişki yok. Önemli içerik kaybı yok (EN). Anti-AI: yeni metinde kara liste ifadesi bulunmadı; "Descriptively" ve "should therefore be read" nötr. Tek cümlede çok sayıda parantez içi ölçü var (Conforti cümlesi, EN `:15` ilk cümle ~95 kelime): iki cümleye böl.

### 6. ORTA: S5 içeriği kendi içinde çelişkili ve eksik
- `05_Supplementary_EN.md:121` / `_TR.md:121`: "Studies of single-element SFRC beam or slab cost optimisation (not frames) were not searched separately." Oysa Scopus A2 ("optimum design" + SFRC + beam) ve A3 (SFRC beam + optimisation + reinforcement) tam olarak bunu taradı. Düzeltme: "... were searched only through Scopus queries A2 and A3 and the Crossref queries on beams; they were not screened further."
- Sorgular atıf sayısıyla sıralanmış (ilk 50); düşük atıflı yeni yayınlar kaçmış olabilir (protokolün kendi sınırlaması). S5 bunu söylemiyor. Ekle: "Because records were ranked by citation count, recent, little-cited studies may have been missed (A1, A3, B1, B2, E1-E3 returned more than 50 records)." Toplam sayılar protokolde: A1 78, A3 98, B1 185, B2 61, E1 752, E2 230, E3 199.
- Aday tablosunun sadece başlık/künye düzeyinde değerlendirildiği söyleniyor (doğru); ama A ve B grubunda içerik okunmadan "did not find" denmesi Intro'da zayıf (bkz. 7).
- S-19 satırında kaynak yalnız `LITERATURE_REVIEW_NOTES.md`; `01_Literature/SCOPUS_SEARCH_PROTOCOL.md` ve `SCOPUS_CANDIDATES.md` eklenmeli. Satır 39 (EN) ve TR `:39`: "Items S-1 to S-19" / "S-1 ile S-19" → S-20 olmalı (S-20 tabloda var).

### 7. ORTA: Intro satır 21 ve yokluk iddiaları
- Ana metinde başka yokluk/yenilik iddiası bulunmadı: "Scopus|Web of Science|to our knowledge|no study|first|novel" taraması yalnız `01_Introduction_EN.md:21` son cümlesini ve TR karşılığını buldu; Methods/Discussion/Conclusions/Abstract temiz. MANUSCRIPT_EN/TR.md (birleştirilmiş kopya) Scopus içermiyor: yeniden birleştirilmemiş, ama içeriği Intro cümlesi aynı; birleştirmede senkronize edilecek.
- Son cümle ("In our search we did not find ...") taramanın gerçek kapsamıyla uyumlu bir yokluk ifadesi (bulamadık, yok demiyor), kabul edilebilir. Fakat "the search protocol is given in the Supplementary Material" kapsamı gizliyor: tarama kapsamı Crossref + açık web + Scopus (başlık düzeyi, atıf sıralı ilk 50); WoS ve Google Scholar yok. Önerilen ifade (Intro, ilk cümle): "We searched Crossref, the open web and Scopus (title-level screening; Web of Science was not searched) for studies that optimise frames with fibre-containing concrete; the protocol is given in Supplementary Section S5." Son cümle aynı kalabilir: "In this search we did not find ..." (TR: "Bu taramada ... bulamadık"). "Taramamızda" yerine "Bu taramada" kapsamı cümleye bağlar.
- WoS kararı IA'da (SCOPUS_SEARCH_PROTOCOL.md son madde); gönderimden önce WoS tekrarı S5'te öneriliyor; kabul. Bu öneri hakem-yüzlü ek materyalde "recommended before submission" bırakmak yerine gönderimden önce kaldırılmalı (iç talimat sızıntısı); işaretleyip ✱ IA notu ile işaretle.

### 8. DÜŞÜK
- S7 (Meskenas) şunu eklemeli: Mexp okumaları (Şekil 8) ön kayıttan önce yapıldı, model sonuçları sonra (REPORT.md başı). Şu an "bands were pre-registered before the model was run" doğru ama okumanın önceliği beyan edilmemiş; şeffaflık için bir cümle.
- S7: "fR ... measured for the same concrete batches" PREREG'e göre seri-doz bazında Tablo 4; "ortalama olduğu belirtilmemiş, ortalama kabul edilir" notu S7'de yok. Ekle.
- S7 duyarlılık listesinde "measured moment ±1 kN·m and with the self-weight moment added (2.36 kN·m)" değeri yazılabilir. G0 öz ağırlıklı varyantta 1/3'e düştü (sonucu değiştirmedi, evet; ama "no variant changed this outcome" cümlesi "G0 in no variant was passed (best 2/3)" biçiminde daha kesin).
- S-20 durum alanı "DRAFT, awaiting Critic": bu rapor sonrası güncellenecek.
- EN `:15` "Descriptively" ve TR "Betimsel olarak" tutarlı.

## Özet tablo
| # | Önem | Dosya:satır | Eylem |
|---|---|---|---|
| 1 | Kırmızı | Suppl EN/TR :130, :180, :121; Methods :33 | Meskenas → S8, S5 atfı S8 |
| 2 | Yüksek | Conclusions_TR :13, :15 | Güvenlik katsayısı + Denk. 20 cümlelerini :15'e taşı; "Taranan diğer ..." sil |
| 3 | Yüksek | Discussion 4.2 :19; Conclusions :15 | Meskenas'ı 4.2'ye ekle; atıf ver |
| 4 | Yüksek | Conclusions_EN :13 vs :15 | f_R karakteristik/ortalama ayrımı |
| 5 | Orta | Conclusions_EN :13, :15 | geçiş ve uzun cümle |
| 6 | Orta | Suppl :121, :39, S-19 | S5 çelişkisi, atıf sıralama sınırı, S-20 sayısı |
| 7 | Orta | Intro :21 | kapsam cümlesi |
| 8 | Düşük | S7 | okuma-ön kayıt sırası, ortalama-kabul |
