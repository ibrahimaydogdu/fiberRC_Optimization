# Anti-AI değişiklik raporu: Paper1 (SFRC çerçeve optimizasyonu)

Tarih: 2026-12-17. Girdi: `05_Drafts/Paper1/MANUSCRIPT_EN.md/.docx` ve `SUPPLEMENTARY_EN.md`. Orijinallere dokunulmadı.

## 1. Çıktılar (bu klasörde)

- `MANUSCRIPT_EN_antiai.md`: düzenlenmiş metin.
- `MANUSCRIPT_EN_antiai_HIGHLIGHTED.docx`: orijinal docx üzerinde yalnız değişen yerler sarı vurgulu (denklem, tablo, şekil ve alanlar değişmedi).
- `MANUSCRIPT_EN_antiai_CLEAN.docx`: aynı değişiklikler, vurgusuz.
- `edits.json`: 21 düzeltmenin önce/sonra listesi (yeniden uygulanabilir).
- Supplementary için düzenleme yapılmadı (bkz. §5).

## 2. Skor kartı (önce → sonra)

| Ölçüt | Önce | Sonra |
|---|---|---|
| Kelime / cümle | 14.226 / 485 | 14.094 / 495 |
| AI izi skoru (1.000 kelimede) | 8,2 | 7,7 |
| Ortalama cümle uzunluğu | 29,2 | 28,3 |
| K5 (tekrar eden cümle çifti) | 3 | 0 |
| Giriş parantez yoğunluğu (K7) | 3,6 | 3,5 (atıf kaynaklı, bkz. §4) |
| Geçiş ifadesi, uzun tire, olumsuz paralellik | 0,4 / 0 / 0 | aynı |

## 3. Yapılan 21 düzeltme

Sayı, denklem, atıf ve bilimsel içerik değişmedi. Tamamı cümle bölme, tekrar silme veya ifade sadeleştirmedir.

- **Tekrar silme (K5), 6 yer:**
  - Giriş P1'de Kaveh ve Sabzi cümlesi (aynı bilgi paragrafın ilk cümlesinde var).
  - Yöntem 2.1 sonunda "ACI 318-14 + fib MC2010" cümlesi (2.2.3 ve 2.2.4'te var).
  - 2.3.1'de Maguiña Molina ve Olarte Navarro karşılaştırması (Girişte var).
  - 3.1'de "bağımsız aramalar, aralık raporlanır, 10.000 FE" cümlesi (2.3.2'de var).
  - 3.1'de "makalenin sorusu…" cümlesi (özet, giriş ve sonuçta var).
  - 4.2'de "hesaplanan moment artışı sekiz kirişin hepsinde ölçülenden küçük" cümlesi (aynı paragrafta bir sonraki cümlede var).
- **Girişte özet tekrarı (K5):** Özet ile aynı olan "Section capacities follow…" cümlesi yeniden ifade edildi.
- **Olumsuz-paralel kalıp:** "not whether fibre is economical in general but under which…" sadeleştirildi. Genel ekonomi iddiası olmadığı Sonuç bölümünde zaten yazılı.
- **Depo kalıntısı (W10):** "in the project files they carry the Turkish abbreviations YAKO, BTO and ATO" notu silindi.
- **Dil tutarlılığı:** "Kaynakça / References" başlığı "References" oldu.
- **Uzun cümle bölme, 12 yer:** Özet, Giriş (3), 2.3.1, 2.3.2 (TSA), 2.3.4 (dört kol), 2.4.2, 3.4.1, 4.2 (2), Sonuç ilk cümle. Giriş boşluk cümlesi ("we did not find a study…") üç özellik olarak açıldı; kapsam sınırı ("limited search", "mainly at title level") korundu.
- Kontrol: 30 kg/m³ × 90 TL/kg = 2.700 TL; 2.700 / 3.649,35 = %74 (sayı aynı).

## 4. Bilerek değiştirilmeyenler

- **YAML başlık `---` satırları (L1, L3):** pandoc ön madde ayracı; tarayıcı yanlış alarmı.
- **"Foster" uyarısı:** yazar adı (Foster & Parvez), fiil değil.
- **Giriş parantez yoğunluğu:** parantezlerin çoğu APA atfı.
- **K1 "we did not find":** kapsamı ve sınırı belirtilmiş gerçek bir boşluk ifadesi. Savunma kalıbı değil.
- **40 kelimeyi aşan diğer cümleler:** denklem sembolleri içerenler, iki nokta üstüste ile sıralı liste kuranlar, tablo hücreleri ve RESULT PENDING blokları. Bunlarda kesin bir eşik yok; yazarların cümle yapısını değiştirmedim.
- **Şekil başlıklarındaki "script was written with AI assistance (Claude Code)" cümlesi (Şekil 1–5):** AI beyanı paragrafı bu başlıklara atıf yapıyor ("see the figure captions"). Silinirse beyan boşa düşer. Dergi kuralına göre karar yazarlarda.

## 5. Supplementary taraması

- Tarama: AI izi 4,3 / 1.000 kelime (düşük), geçiş ifadesi 1,1, uzun tire yok.
- K5 uyarısı yanlış alarm: iki "Notes on the comparison with the beam tests of …" başlığı.
- 40 kelimeyi aşan ≈ 15 cümle var. Çoğu Crossref/Scopus sorgu listeleri ve kod varsayımı listeleridir; bunları bölmek veri bütünlüğünü bozar. Bu yüzden düzenleme yapılmadı.
- İçerik notu (AI izi değil, beyanla ilişkili): S1'de "The same agent (an AI assistant used by the authors) wrote and approved them; the independent review by an internal critic and the senior author followed" yazıyor. İç süreç anlatımı dergi metni için olağandışı; yazarlar tutmak isteyip istemediklerine karar vermeli.

## 6. Yazarların kararını bekleyen açık maddeler (silinmedi)

1. **RESULT PENDING blokları** (özet, Giriş, 2.4, 3.1–3.6, 4.1, 4.2, Sonuç): Sonuçlar bölümünün tamamı henüz yazılmamış. Örnek 2 kampanyası koşulmamış; yazarların kararı özet ve Girişte iki seçenekle tutuluyor.
2. **✱ notları:** başlık önerisi, Data availability (PLACEHOLDER ve kod deposu adresi, CSV paylaşımı), yazar sırası, Funding, Acknowledgements, rekabet beyanı, AI beyanındaki model sürümleri, gelecek çalışma cümlesi.
3. **İç süreç anlatımı ana metinde:**
   - Kapı adları (V3-B3, V3-SCWB, V3-G…).
   - "Critic, IA" onay notları, dosya yolları (`04_Results/…`) ve bölüm sonlarındaki Source/Gates madde işaretleri.
   - Tablo 18'deki proje günlüğü tarihleri.
   - "wording approved by IA, 2026-12-02" ve "IA decision 2026-12-15" gibi notlar.
   - Bunlar taslak iskeleti olabilir; gönderim öncesi ayıklanmalı. Tablo 18'in kendisi (sonuçlar görüldükten sonra alınan kararlar) ön kayıt dürüstlüğü açısından değerli; ayıklanırken bu tablo ve ilgili ifadeler korunmalı.
4. **Tabloların biçimi:** "Table:" ve "Table 18." başlık biçimleri karışık; docx üretiminde tutarlı hale getirilmeli.

## 7. Yapısal öneriler (uygulanmadı; yazarların tasarım kararıyla çelişebilir)

- **Sonuç (Section 5) bölümü** yaklaşık 2.500 kelimelik sınırlılık paragrafları içeriyor. AGENTS.md'ye göre "tüm sınırlılıklar bir kez, Bölüm 5'te" tasarım kararı; dergi okuru açısından bunlar Tartışma'da "Limitations" alt başlığına ait. Sonuç bölümü bulgu cümleleri ve gelecek çalışma ile bitmeli. Taşıma, bölüm sırası ve atıf numaralarını etkiler (Bölüm 5'e çok yerde atıf var), bu yüzden onay almadan yapmadım.
- **3.1 İstatistiksel işlem** ve **3.4.1 kapsama testi** yöntem niteliğinde (Yöntem 2.3.4'e ait). **4.1 ve 4.2** sonuç raporluyor (Sonuçlar'a ait). Bu, sonuç yazıldıktan sonra topluca düzenlenmeli.
- **Yöntem:** 2.4 örneklerde geometri, yük, kısıt anlatımı sıralı ve tutarlı; K37–K42 açısından ciddi bir kusur görmedim.


## 8. Yapısal yeniden düzenleme (ikinci tur, uygulandı)

Önceki hâl: `MANUSCRIPT_EN_antiai_r1_before_restructure.md`. Yeni hâl: `MANUSCRIPT_EN_antiai.md` ve `MANUSCRIPT_EN_antiai_RESTRUCTURED.docx` (projenin `md2docx.py` aracıyla üretildi; bu docx'te sarı vurgu yoktur, vurgulu sürüm yalnız 1. tur içindir). Metin, sayı ve denklemler taşınırken değişmedi.

| Önce | Sonra |
|---|---|
| 2.3.4'ün ardı | **2.3.5 İstatistiksel işlem** (eski 3.1 Mann-Whitney/Holm/A12 paragrafı) |
| 3.1 İstatistiksel işlem | **3.1 Sonuçların okunması** (en iyi bilinen referans tanımı ve "fibre sonuçlarını okuma" notu) |
| 3.6 ETABS yeniden analiz | 3.6'ya eski **4.1** gövdesi eklendi (başarısız kapılar V3-B3, V3-SCWB, V3-B2(i)) |
| 4.2 Lif kesit modeli karşılaştırması | **3.7** (Sonuçlar'a taşındı) |
| 4.3 Sonuçlar görüldükten sonra kararlar (Tablo 18) | **4.1** |
| 5. Sonuç içindeki üç sınırlılık paragrafı ve kesit modeli kısıtları | **4.2 Limitations** (Tartışma) |
| 5. Sonuç | İlk cümle (iki cümleye bölünmüş), üç RESULT PENDING cümlesi, "sınırlılıklar 4.2'de", deneysel doğrulama önerisi ve gelecek çalışma cümlesi (✱ ve IA notlarıyla) |

Güncellenen çapraz atıflar: Table 18 (Bölüm 4.3 → 4.1, iki yer), "Section 5" → "Section 4.2" (2.2.4, 3.4.3, 3.6 maddesi, 3.6 gövdesi), gate S2 "Section 4.2" → "3.7", Tartışma [DRAFT] notu yeni içeriğe göre yeniden yazıldı. Metinde başka eski bölüm atfı kalmadı (tarandı).

Düzeltmem gereken önceki öneri: 3.4.1 kapsama testini Yöntem'e taşımayı önermiştim. Test sonucu (0 / 10) bir bulgu olduğundan Sonuçlar'da bıraktım; yalnız eşik ve protokol Yöntem niteliğinde ve zaten 2.3.3'te anılıyor.

Kontrol: taramada W10 (yer tutucu), K1 ("we did not find") ve K7 dışında yeni uyarı yok. Docx'te 7 şekil, 220 denklem ve yeni başlıklar mevcut.

Yazarların bilmesi gerekenler:
- Sonuçlar'da artık 3.6 ve 3.7'de gerçek bulgu metni (4.1/4.2'den gelen) var; diğer alt bölümler hâlâ RESULT PENDING.
- Tartışma'da yorum/karşılaştırma yazılacaksa (literatürle kıyas, uygulama etkisi) 4.1 ile 4.2 arasına yeni bir alt bölüm gerekir; şu an yok.
- Supplementary'deki ana metin bölüm atıfları (Section 3.x, 4.x, 5) tarandı; ilgili atıf bulunmadı.

## 9. Bağımsız denetim (Codex) sonrası ek kayıtlar

Codex 12 bulgu raporladı; her biri kaynakta kontrol edildi. Metin düzeltmesi gerektiren bulgu çıkmadı; Word etiket hatası düzeltildi.

**Kapsam notu (bulgu 1–5).** «Sayı, denklem, atıf ve bilimsel içerik değişmedi» ifadesi şöyle okunmalıdır: ölçüm, formül, tablo hücresi ve sonuç değerleri değişmedi; yalnızca tekrar eden ifadeler çıkarıldı. Çıkarılan tekrarlar:
- Giriş: Kaveh ve Sabzi (2011) cümlesi (ayrık boyut ve yönetmelik bilgisi aynı paragrafta duruyor).
- 2.3.1: Maguiña Molina ve Olarte Navarro (2026) karşılaştırma cümlesi.
- 2.1: «ACI 318-14 ve fib Model Code 2010 tüm örneklerde» cümlesi (standartlar başka yerde var).
- 3.1: «10,000 FE» tekrarı ve «en iyi/ortalama/en kötü/SS ve koşu sayısı raporlanır» cümlesi (2.3.4'te duruyor).
- Giriş: lifin genel ekonomik olup olmadığı kapsam sınırı kaldırıldı; sınır artık §4.2'de.

Yapısal turda eklenen bağlayıcı cümleler: §2.3.5'te «The best-known reference and the percentage above it…» cümlesi; §3.1'de §2.3.4–2.3.5'e yönlendiren cümle; §4.2 başında «The limitations are stated here once…» cümlesi; Table 18 atıflarında Section 4.3 → 4.1.

**Düzeltilen (bulgu 6).** Yeniden üretilen Word'de başlıklar «Tablo 1–6 / Figür 1–7» çıkmıştı (proje biçim filtresi Türkçe etiketi sabit yazıyor). Çıktıdaki görünen etiketler «Table / Figure» yapıldı. Aynı filtreyle yeniden üretim yapılırsa bu adım tekrarlanmalıdır.

**Yazarlara açık (düzeltilmedi).**
- Bulgu 8: Supplementary S3 (satır 80) lifli ön tasarımın «birinci aşama sonuçları» görüldükten sonra getirildiğini söylüyor; Table 18 aynı kararı «ikinci aşama sonuçları» olarak kaydediyor. Hangisinin doğru olduğunu yazarlar bilir; Supplementary'ye dokunulmadı.
- Bulgu 7: Table 18 başlığı düz metin; Tablo 1–6 gibi otomatik numaralı başlık değil. Orijinalde de böyleydi.
- Bulgu 9: §3.1 en iyi bilinen referans tanımı ve §3.4.1 protokol ayrıntıları Sonuçlar'da kaldı; isterseniz Yöntem'e taşınabilir (bilinçli bırakıldı).
- Bulgu 10–12: Tartışmada yorum alt bölümü yok (§8'de belirtilmişti); tekrarlar ve 55–89 sözcüklük cümleler (özellikle post hoc duyarlılık cümlesi ≈89 sözcük) yazarların kararına bırakıldı.

## 10. Süreç notlarının makaleden ayrılması ve tekrar temizliği (kullanıcı kararı, 2026-12-17)

Kural: makale ve Supplementary yalnız bilimsel içerik taşır; süreç, karar, kapı ve dosya yolu notları `AUTHOR_NOTES_Paper1.md` dosyasına birebir taşındı, metinde [A#] işareti kaldı (K43, RULES_INDEX).

**Ana metin (`MANUSCRIPT_EN_antiai.md`):**
- 44 işaret [A1–A44]. Taşınan: tüm RESULT PENDING blokları, ✱ ve IA decision notları, "Source/Gates" madde işaretleri (Sonuçlar bölümü), HTML taslak yorumları, [DRAFT] notu, dosya yolu parantezleri (örn. §3.4.1 "Source: …"), şekil altındaki "Template only" uyarısı.
- Eski 4.1 "Decisions taken after results were seen" + Tablo 18 tümüyle çıkarıldı; 4.2'deki (i)–(iii) karar cümleleri çıkarıldı. Tartışma alt başlıksız; "Section 4.2" → "Section 4".
- Tablo başlıkları: Tablo 18 kalktığı için tüm başlıklar aynı biçimde (otomatik numaralı).
- Silinen tekrarlar: 2.3.2'de "(upper limit 10,000 FE)"; 2.4.3'te yeniden-analiz cümlesi kısaltıldı; 3.6'da "labelled as re-analysed in ETABS" ve "deviations hold for the five designs" (Tartışmada var); Tartışmada 10,000 FE üst sınırı, kontrol noktası, "fibre search space contains the plain design" (3.1'de var) ve "independent searches" cümlesi birleştirildi; Sonuç'ta "depend on the section model and unit prices" yarım cümlesi (Tartışmada var).
- Supplementary: öğe listesi, proje kodları, karar kronolojisi, "AI asistanı yazdı ve onayladı" cümlesi, V3-CD3 düzeltme cümlesi, dosya yolları çıkarıldı; bölümler yeniden numaralandı.

**Not:** Karar kronolojisi çıktığı için iki post hoc olgu yalnız notlarda duruyor (lifli ön tasarımın sonradan eklenmesi, Örnek 1 sapma kısıtının sonradan bağlayıcı yapılması). Yazarlar isterse Yöntem'e tarafsız tek cümle ekler.

**Ek (kullanıcı onayı):** "En iyi bilinen referans" tanımı §3.1'den §2.3.5'in sonuna taşındı (§3.1'deki paragraf yalnız [A#] işaretiyle kaldı; 2.3.5'teki "Section 3.1'de tanımlıdır" yönlendirmesi kalktı). PD-box eşik/protokol taşıması yapılmadı.
**Ek 2 (kullanıcı onayı):** PD-box kapsama testinin protokolü (en iyi 10/30 çözüm, 360 koşu, eşik ≥ 9/10, tarihler, leave-one-out açıklaması) §3.4.1'den §2.3.3'e taşındı; §3.4.1'de sonuç (0/10, 0/30), karşılaştırılan eşik (≥ 9/10), kontrol kolu sonucu ve leave-one-out bulgusu kaldı.

## 11. İkinci bağımsız denetim (Codex, 13 bulgu) ve sonuçları
Doğrulanıp düzeltilenler: (3) §2.4.1'deki kalan «(Table 18)» atfı çıkarıldı; (4) Supplementary «(item S-20)» atfı ve (5) kalan dosya yolları/kaynak-kod adları çıkarıldı, «author decision» → «assumed», yanıtlanmamış yazar sorgusu notlara taşındı; (1) iki şekil uyarısı `AUTHOR_NOTES` §4'e eklendi; (2) Fig06/Fig07 görsellerindeki `RESULT PENDING` filigranı yazar işi olarak kaydedildi (görselleri ben üretmem); (10) Tartışma'daki «or sufficiency point» niteliği geri eklendi; (12) §2.3.2'deki 10,000 FE tekrarı ve Tartışma'daki Meskenas tekrarı silindi; (11) devir notu ve rapor güncellendi.
Yazara bırakılanlar: (8) ana metnin Supplementary'ye yönlendirdiği ama içeriği olmayan konular (fiyat duyarlılığı, tek boyutlu varyant, R kolu ablasyonu, ETABS seçim kuralı) ve (7) tasarım kimlikleri `AUTHOR_NOTES` §4'e yazar işi olarak yazıldı. Bilimsel bağlamlı tarihli ifadeler (6), yönlendirme belirsizliği (9) ve uzun cümleler (13) bilinçli bırakıldı.


## 12. S8–S11'in eklenmesi ve yönlendirmelerin bağlanması (2026-12-18)

- `SUPPLEMENTARY_EN_antiai.md` içine S8–S11 eklendi (taslaktan, metin değişmeden; başlık satırı ve üst not alınmadı). Önceki hâl: `SUPPLEMENTARY_EN_antiai_before_S8S11.md`. Ana metin yedeği: `MANUSCRIPT_EN_antiai_r3_before_S8S11_links.md`.
- Ana metindeki 9 "Supplementary Material" yönlendirmesine bölüm numarası eklendi: fiyat duyarlılığı → S8 (3 yer + sıfır fiyat), yeniden analiz → S1 ve S11, tek boyutlu hareket → S9 ve S10, ön tasarım kutusu → S2, R kolu → S10, seçim kuralı → S11.
- **Tek içerik değişikliği:** "other price points, including fibre and labour price points" → "other fibre price points, including the zero price" (§2.1). Neden: S8 işçilik fiyatı duyarlılığını içermiyor; olmayan içeriğe yönlendirme yapılmadı. İşçilik duyarlılığı varsa yazarlar ayrıca ekler.
- Docx'ler yeniden üretildi: ana metin 220 oMath, 7 şekil, 33 tablo, 0 "Tablo/Figür"; Supplementary 23 oMath, 8 tablo (3 eski + S8-1, S8-2, S8-3, S9-1, S10-1).
- A46–A52 işaretleri artık Supplementary içinde; notlar `AUTHOR_NOTES_Paper1.md` §5'te karşılıklarıyla duruyor (52/52 işaret eşleşmesi).
- Hâlâ açık: S8–S11 sayıları Critic + IA onayı bekliyor; Örnek 2 kampanya durumu ve "dondurulmuş kural" çelişkisi (notlar §5).
