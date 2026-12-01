# DUZELTME_KAYDI.md: Paper 1 taslak düzeltmeleri (2026-12-02)

Rol: Academic Stylist & Writer. Girdi: `06_Review_Audit/REVIEW_LOG/Review_Round_Paper1_taslak_ic.md` ve `_dis.md`; IA onayları (2026-12-01/02) ve koordinatör düzeltmeleri (fR gizliliği, lif tipi etiketi, veri erişimi, Bulletin 66, Phan ve Phan, yazar/CRediT). Düzenlenen kaynaklar: `00_Title_Abstract`, `01_Introduction`, `02_Methods`, `03_Results`, `04_Discussion`, `05_Conclusions`, `05_Supplementary`, `06_DataAvailability` (EN ve TR eşzamanlı), yeni `07_Declarations_EN/TR.md`, `REFERENCES_ALL.md`, `assemble.py`. Yeniden derlendi: `MANUSCRIPT_EN/TR.md/.docx`, `SUPPLEMENTARY_EN/TR.md/.docx`. Git'e yazılmadı; Sources/, program, DLL, ön kayıtlı dosyalar değişmedi. Özgün kaynak dosyaların yedeği oturum scratchpad'indedir.

## Örnek numaralama eşleştirmesi (madde 6)
Yalnız makale metninde; proje kodları, yollar ve şekil dosya adları değişmedi.

| Makalede (yeni) | Sistem | Proje kodu (eski numara) |
|---|---|---|
| Örnek 1 | 2B, 3 kat, 21 eleman, düşey yük | Ö2 (EX2) |
| Örnek 2 | 3B, 2 kat, 42 eleman, düşey + rüzgâr | Ö3 (EX3) |
| Örnek 3 | 3B, 4 kat, 116 eleman, deprem | Ö1 (EX1) |

Yöntem: tek geçişli regex (eski 1→3, 2→1, 3→2; "Örnek 2 ve 3" → "Örnek 1 ve 2" gibi bileşikler sıralanarak; Türkçe ek uyumu: 3'te/ün, 2'de/nin, 1'de/in). Sonra taramayla doğrulandı (EN ve TR'de "Example/Örnek N" satır satır). Tablo 5 satırları ve alt bölüm sırası (2.4.1 Ö1 → 2.4.3 Ö3; Bulgular 3.2–3.4) artan karmaşıklığa göre. Ek Çizelge S0 eşleştirme tablosu eklendi. `O1-ACT1` tasarım etiketi metinde `ACT1` yapıldı.

## Madde madde
| # | Ne değişti | Dosya | Kalan |
|---|---|---|---|
| 1 | Başlık: "ETABS-OAPI ile entegre" → "meta-sezgisel ... ve ETABS-OAPI ile yeniden analizi"; Özet, Giriş, Yöntem 2.3.1: döngü yazarların FE çözücüsünde, ETABS model kurma + yeniden analiz; Maguiña Molina ve Olarte Navarro (2026) ile fark açık yazıldı | 00, 01, 02 (EN/TR) | Başlık yazar kararı [✱] |
| 2 | Ö3 (42 eleman, yeni Örnek 2) kampanyası koşulana kadar Özet, Giriş son paragrafı, Çizelge 5 (Yöntem 2.4 girişi), Bulgular 3.3, Sonuç: koşullu [SONUÇ BEKLİYOR] yer tutucu; alternatif metin (iki optimize örnek + ETABS kayıtlı model) yazıldı | 00, 01, 02, 03, 05 | Kampanya koşulur mu: IA |
| 3 | fR kökeni: "üretici sağladığı karakteristik değerler; istatistiksel dayanağı belgelenmemiştir; ticari gizli, yeniden üretilmemiştir; ×0,8 ve ×0,6 duyarlılığı". fR sayısı, aralık, örnek değer, tablo, türetilmiş sütun, "editör/hakemlere sağlanır" vaadi hiçbir yerde yok (IA 2026-12-02 düzeltmesi önceki talimatın yerine geçti). Venkateshwaran/Chen kullanılmadı. Lif tipi 4D/5D → "tip 1 / tip 2" (fu 1600/2300 N/mm² korundu); marka adı yok; etiket-ürün eşleştirme tablosu yok | 02, 04, 06, Supp | ×0,8/×0,6 sonuçları [SONUÇ BEKLİYOR] (Tartışma 4.3) |
| 4 | ACI–TS 500 kontrolü, ±%20 ölü yük, Ö3 (yeni Örnek 2) ACI rüzgâr varyantı: "bu çalışmada yapılmamıştır; planlanmıştır" sınırlaması (Yöntem 2.2.4, 2.4.2, 2.4.3; Tartışma 4.4) | 02, 04 | Analizler yapılırsa metin güncellenir |
| 5 | Çatı 2,5 kN/m²: varsayım; "kaynak girilmemiştir" yazıldı; tabaka çizelgesi Ek Çizelge S3 (EX1_SPEC yük tablosundan; Ek S-17) | 02, Supp | Kalınlık kaynağı IA/ST |
| 6 | Örnek yeniden numaralama (yukarıda) | tüm bölümler | — |
| 7 | verification/doğrulama → comparison/re-analysis/karşılaştırma/yeniden analiz (Ek Materyal başlığı, Çizelge S1, S-6/S-16, Yöntem 2.3.1, 2.4.3, Şekil 1 alt yazısı). Kalan "verify/doğrula" yalnız olumsuz bağlamda (lifi doğrulamaz; model doğrulanmamıştır) | 02, 03, Supp | — |
| 8 | Eşik dondurma cümlesi: "eşikler ETABS okumasından önce yazıldı; yazan ve onaylayan aynı ajandı; V3-CD3 tanımı V2i sonrası düzeltildi" (EX1_V3_PLAN: kapılar başlığı, V3-CD3 satırı, madde 13). Yeni Ö2 (EX2): eşikler 2026-11-20'de ETABS koşusundan önce (EX2_V3_PLAN:98). Yeni Ö2'ye karşılık gelen Ö3 (EX3): kapı planı taslak, dondurulmamış (HANDOFF 143, EX3_CAMPAIGN_PREREG §10) | Supp | Ö3 dondurma tarihi açık |
| 9 | Kapsama testi: Yöntem 2.3.3'teki yumuşatılmış cümle kaldırıldı; Bulgular 3.4.1'e gerçek sonuç: en iyi 10'da 0, en iyi 30'da 0 (eşik ≥ 9/10; protokol 2026-11-02, test 2026-11-03; PREDESIGN_PROTOCOL §5/§8, HANDOFF 71–72). Ayrı LOO testi (9/10–10/10, marj −2/+3; `box_coverage_baselineA.txt`) farklı kutuyu sınadığı için ayrı etiketli. TEYİT: HANDOFF 71–72 "0/10, 0/30" ile uyumlu | 02, 03 | Sayılar bulgular kapısına bağlı |
| 10 | Conforti, Minelli ve Plizzari (2013) kaynakçaya eklendi (başlık/yazarlar Papers PDF'inden: "Wide-shallow beams with and without steel fibres..."). Bulletin 66 = Model Code 2010 Final draft Vol. 2 (doi 10.35789/fib.bull.0066): fib (2012b) olarak künyelendi, Bulletin 65 fib (2012a) oldu (metin içi atıflar güncellendi). Tartışma 4.4: R26.4.1.5 → R26.4.2.1(a)(11). Phan ve Phan (2026) künyesi eklendi. Kaynakça iç notları (doğrulama tablosu, aday listesi) `REFERENCES_WORKNOTES.md`'ye taşındı; Duysak/Holm/ÇŞİDB/AFAD/TSE kayıtları temizlendi | REFERENCES_ALL, 01, 02, 04 | ÇŞİDB resmî künyesi [✱]; APA 7 Türkçe kaynak çevirileri eklendi (ÇŞİDB, AFAD, TSE, Duysak) |
| 11 | `07_Declarations_EN/TR.md`: CRediT (IA/ST/EE rolleri koordinatör listesine göre), çıkar çatışması (lif verisi üreticiden; rolü yok [✱ teyit]), finansman/teşekkür yer tutucu, YZ beyanı taslağı. `assemble.py`'ye eklendi; taslak notu birleşik metinde çıkarılır | 07, assemble.py | Yazar sırası, YZ beyanı ve araç adları IA/ST [✱] |
| 12 | Ek S5 "Literature search protocol": Crossref dizeleri, web aramaları, tarih 2026-12-01; Scopus/WoS KULLANILMADI; tekrar önerisi | Supp | Scopus/WoS sorgusu yazarlarca |
| 13 | l_cs tutarsızlığı: Conforti karşılaştırması l_cs = 0,7h (Mpr yolu) + 100/200 mm duyarlılık; Denk. 20 yinelemeli kuralı ayrıca koşturulmadı; "actual routine" ifadesi kaldırıldı (Tartışma 4.2, Ek S6) | 04, Supp | — |
| 14 | Wilcoxon "paired seeds" kaldırıldı; farklı algoritma/uzaylar için Mann–Whitney U + Holm; aile tanımı ve "her çizelgede aile adlandırılır" (Bulgular 3.1) | 03 | — |
| 15 | "Çapraz teyit" dili: "bağımsız aramalar; sonuçların aralığı raporlanır; oturma/yakınsama/optimumluk iddiası yok" (Giriş, 2.3.2, Tartışma 4.3). Best-known referansı (post hoc etiketli) yer tutucusu Bulgular 3.1 ve Çizelge 16 | 01, 02, 03, 04 | Değer bulgular kapısında |
| 16 | Post-hoc kronoloji: Çizelge 18 (Tartışma 4.3) ve Ek Çizelge S2 (proje kaydı sütunuyla). Tarihler HANDOFF/PREDESIGN_PROTOCOL/MEMORY'den; "ETABS seçim kuralı" için yalnız "Kasım 2026" yazıldı | 04, Supp | **Doğrulanacak:** ETABS seçim kuralı tarihi, Faz 1/Faz 2 başlangıç-bitiş günleri (±1 gün). Çizelge 18 şimdilik düz metin başlıklı ("Table 18."): Bulgular Çizelge 7–17 gerçek `Table:` başlıklarıyla girince Lua numaralaması 18'i verir; o zaman başlığı `Table:` biçimine çevirin |
| 17 | Lif bulgusu çerçevesi: Bulgular 3.1 "Lif bulgularının okunması" (lifli uzay lifsizi kapsar; arama verimliliği ile lif etkisi ayrılamaz; pozitif doz oranı bilgi; "lif ekonomik değil" yok); Özet açılışı "lifin hangi koşullarda seçildiği"; Giriş sonu ve Tartışma 4.3 | 00, 01, 03, 04 | — |
| 18 | EN'de ABC/BBO/TSA tutarlı (Bulgular, Tartışma, Sonuç, Ek); Yöntem 2.3.2'deki Türkçe kısaltma notu bilerek kaldı. Kol adı EN "PD-box", TR "ÖT-kutu"; "(ABC)" kol etiketi yok; Tartışma'daki "ABC control repeats" cümlesi "ABC (artificial bee colony) runs of the fibre PD-box arm" olarak açıldı | 03, 04, 05, Supp | TR'de YAKO/BTO/ATO |
| 19 | Lif sayısı koşu CSV'lerinden yeniden sayıldı (aşağıda); tüm-boyut BTO+ATO, A/C/ABC: **7/180** kayıtla uyumlu. Bulgular 3.4.4 kaynak notuna yazıldı; makale metnine değer kapı sonrası girer | 03 | — |
| 20 | Özet ≤ 250 sözcük (EN 246, yer tutucular hariç; TR 199). Yöntem 2.3.3 ve 2.3.4 yarım sayfaya indirildi; ayrıntı Ek S3'e taşındı (içerik kaybı yok) | 00, 02, Supp | Yer tutucular dolunca özet yeniden sayılmalı |
| 21 | Olgusal düzeltmeler: A3 "ACI Table ..." öneki; A4 yol haritası cümleleri silindi; A5 Σ, ρ OMML ve "C30 veya C40"; B-6 f_Lk tanımı; B-7 TBDY Denk. 4.32/4.33/4.34a TBDY PDF'inden teyit edildi (Eşitlikler 4.32 azaltılmış, 4.33 etkin, 4.34a sınır); C2 "campaign optima"; C3 "original/özgün"; E-8 kontrol noktaları YAKO ve ATO; E-9 birleşik donatı fiyatı (70,68 ve 68,88 TL/kg) ve "Ocak 2026" etiketi; G1; G2; G3; ABC kolu/algoritma ayrımı (E-4); Duysak/Holm/ÇŞİDB kaynakça iç notları | çeşitli | Aşağıdaki açık kalanlar |

Koordinatör eklemeleri: veri erişilebilirliği (kod paylaşılabilir; fR veri setleri paylaşılmaz; koşu CSV'leri için [✱ IA] yer tutucusu; "will be shared" benzeri cümle Yöntem'de yok); Mergos (2017) Giriş'te zaten "geleneksel betonarme, EC8 ve MC2010" olarak; Pająk yalnız Ek S6'da yönsel not (hesap yok); Buttignol (2018) ikinci veri seti olarak kullanılmadı ("model yalnız bir deney serisiyle karşılaştırıldı" sınırlaması); Conforti fR çarpanı duyarlılığı (R 1,028 / 1,051 / 1,075; G1b ×0,8'de 0,001 farkla, G1a+G1b ×0,6'da kaldı) Tartışma 4.2 ve Ek S6'da post hoc etiketli; SedaDoktora2 makalesine atıf **eklenmedi** (kaynakça kaydı/künyesi verilmedi; "under review" atfı için künye gerekir); şekil yer tutucu dosya adları değişmedi.

## Lif dozu yeniden sayımı (koşu CSV `fibreKg > 0`, 2026-12-02; 90 TL/kg)
| Kaynak | Hücre | Pozitif doz / koşu |
|---|---|---|
| Faz 2 (tek-boyut) A | YAKO / BTO / ATO | 25/30, 22/30, 8/30 |
| Faz 2 C | YAKO / BTO / ATO | 14/30, 13/30, 9/30 |
| Faz 2 ABC kutu | YAKO / BTO / ATO | 14/30, 24/30, 6/30 |
| Faz 3 tüm-boyut A | BTO / ATO | 0/30, 3/30 |
| Faz 3 tüm-boyut C | BTO / ATO | 0/30, 4/30 |
| Faz 3 tüm-boyut ABC kutu | BTO / ATO | 0/30, 0/30 |
| Faz 3 tüm-boyut toplam (BTO+ATO) | | **7/180** |
| Faz 3 kontrol noktaları (n = 10), 20k: YAKO A / ABC; ATO A / ABC | | 5/10, 3/10; 1/10, 1/10 |
| Faz 3 kontrol noktaları (n = 10), 30k: YAKO A / ABC; ATO A / ABC | | 1/10, 3/10; 0/10, 0/10 |

Faz 2 hücreleri tek-boyut BTO/ATO içerir (ana seri değildir).

## Gizlilik taraması
fR gizliliği taraması: temiz. Kalıntı sayısı (md + docx, EN/TR; `05_Drafts` içinde): 4D/5D = 0, marka adı (Dramix/Bekaert/Dramik) = 0, fR sayısı/ aralığı/ tablosu = 0, Venkateshwaran/Chen = 0 (düzeltme öncesi `02_Methods_*.docx` bayat kopyalarında 4D/5D vardı; yeniden üretildi; `02_Methods_EN_antiai_yazar_sorulari.md`'deki eski "Venkateshwaran/Chen" önerisi IA kararına göre güncellendi). Kasıtlı olarak kalanlar: fu = 1600/2300 N/mm², "65/60" geometri, ÇŞİDB poz adı (0,90 × 60 mm), doz ızgarası (20–40 / 25–35 kg/m³). `05_Drafts` dışında (Evidence/, 03_Code_Execution/, 01_Literature/, programdaki FibreTable.vb) fR sayıları ve 4D/5D vardır; bu dizinler kapsam dışıdır ve Sources/program salt-okunurdur.

## Numaralama taraması (assemble.py, EN ve TR özdeş)
Denklem blok 27 (atıflar 1–26 görünür; Denk. 17 "Eqs. 16 and 17" biçiminde, tarayıcı yakalamıyor: önceki tur gibi); Şekil 7 (1–7 sürekli); Yöntem çizelgeleri 1–6 gerçek başlıklı, Çizelge 7–17 Bulgular yer tutucuları, Çizelge 18 düz başlıklı (yukarıda); bölüm başlığı 38; [SONUÇ BEKLİYOR] yer tutucusu 28 (önce 22), [✱] 13 (EN = TR). Yöntem ↔ Bulgular ↔ Tartışma çapraz atıfları (2.3.2→Çizelge 18/Bölüm 4.3; 2.3.3→3.4.1; 4.4→Ek S3) kontrol edildi. Ek Materyal: Çizelge S0–S3, S-1…S-19.

## Açık kalanlar (karar/iş gerektirir)
1. Ö3 (yeni Örnek 2) kampanyası: koşulmazsa Özet/Giriş/Sonuç alternatif cümleye geçer; koşulursa 2.4.2 yeniden yazılır.
2. Çizelge 18 / S2 tarihleri (özellikle "ETABS seçim kuralı" ve Faz 1–2 gün sınırları) HANDOFF'tan teyit edilmeli; Çizelge 18 başlığı `Table:` biçimine çevrilecek.
3. Başlık, yazar sırası, çıkar çatışması, YZ beyanı ve araç adları, finansman, teşekkür [✱].
4. Veri erişimi: depo adresi/lisans/zaman, koşu CSV'leri paylaşılacak mı [✱ IA]. Sahte URL yazılmadı.
5. ÇŞİDB resmî künyesi; Phan ve Phan (2026) tam metin [LİT]; SedaDoktora2 "under review" atfı için künye.
6. Çatı tabaka kalınlıkları için kaynak; ACI–TS 500 kontrolü, ±%20 ölü yük, ACI rüzgâr varyantı (yapılırsa 4.4/Yöntem güncellenir).
7. Bulgular yer tutucuları: Çizelge 7–17, best-known referansı, fR ×0,8/×0,6 sonuçları, Conforti sonucu için kapılar (V3, S2, V5, Critic, IA). Maliyet_Metraj.xlsx hâlâ yok (E-1).
8. Dış hakem büyük işleri (IA önerime uydu): Ö1/Ö3 SCWB-B3 yeniden koşu YOK; sınıflandırma ve "×1,04" duyarlılığı Ek Materyalde ve şekil işleri ayrı ajanda; kod akışı sözde-kodu (donatı türetme kuralı) Yöntem'de hâlâ yok: Ek Materyal'e yazılmalı (dış hakem §2.1).
9. Şekil 1–7 görselleri (başka ajan); Şekil yer tutucu dosya adları dokunulmadı.
10. Eski numaralı çalışma dosyaları (`04_Discussion_*_draft.md`, `_stats_para_*.md`, `02_Methods_EN_antiai_yazar_sorulari.md`) birleştirmeye girmez; eski numaralamayı korur.
