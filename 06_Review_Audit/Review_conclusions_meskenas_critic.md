# Critic incelemesi: Conclusions sınırlama paragrafı (Meskenas et al. 2021 geçişi)

Tarih: 2026-12-15. Hedef: `05_Drafts/Paper1/05_Conclusions_EN.md` satır 13 (TR karşılığı aynı satır). Kanıt: `04_Results/s2_meskenas/` (REPORT, s2_results, s2_inputs), `04_Results/s2_conforti/REPORT.md`, `01_Literature/S2_FULLTEXT/GRUP1_C1-C4.md` C-3, `S2_SEARCH_REPORT.md`, REFERENCES_ALL, Supplementary S-20.

**Hüküm: CONDITIONAL.** Sayılar büyük ölçüde kayıtla uyuşuyor ve yasak iddia yok. Bir yön hatası (B1) ve bir iç çelişki (B2) düzeltilmeden onay verilmez; B3-B4 aynı turda kapatılmalı.

## 1. Sayı denetimi (dosyalara karşı)

| Sayı | Durum |
|---|---|
| 0,68 / 0,99 / 1,02 | DOĞRU değerler (0,682; 0,995; 1,024; s2_results ANA). **Ancak yön ve etiket yanlış, bkz. B1.** |
| %21-32 (Seri 1) | DOĞRU. R = 0,68-0,79; 4 kirişin 4'ü (3 lifli + 1 lifsiz). Seri 1 ρ = %0,97, en yüksek oran. |
| 1,02-1,19 | DOĞRU ve yalnız Seri 2 ve 3 lifli kirişleri için (S2: 1,02-1,10; S3: 1,16-1,19). Cümle "diğer iki seride" diyerek bunu doğru sınırlıyor. |
| 8 / 8 lif artışı | DOĞRU (ΔMmodel/ΔMexp 0,07-0,81, hepsi < 1). |
| 11 kiriş, 3 lifsiz + 8 lifli; 280 × 300 | DOĞRU (b = 280, h = 300). |
| okuma belirsizliği ~1 kN·m | KISMEN: ön kayıtta ±1 kN·m çizgi kalınlığından kabul edilmiş değerdir, ölçülmüş belirsizlik değildir. "assumed from the line width" denmeli. |
| Conforti "5-15%" | KABA: tek tek kirişlerde ≈ %6-14; çift ortalamalarında %8-11 (REPORT §3). Kayıtla birebir "about 6-14%" veya "8-11% (pair means)". |
| Conforti "all fibre beams failed by crushing" | `S2_SEARCH_REPORT.md:109` (Tab.5) ile destekli; `s2_conforti/REPORT.md` içinde yok. Kaynak atfı kayıtta zayıf, kabul edilebilir. |

## 2. Bulgular (ağırlık sırasıyla)

**B1 (YÜKSEK) Oran yönü ters etiketlenmiş.** EN 13: "model-to-test ratios 0.68, 0.99 and 1.02"; TR 13: "model/deney oranları". Kayıtta R = Mexp/Mmodel (83,4/122,29 = 0,682; REPORT: "R > 1 modelin Mexp'i düşük hesapladığını gösterir"). Model/deney 1,47 olurdu. Bu hata aynı cümlenin sonundaki "ratios 1.02-1.19 ... underestimated" ile de çelişir (model/deney > 1 ise fazla hesaplama demek olurdu). Düzeltme: "test-to-model ratios (measured/computed moment) of 0.68, 0.99 and 1.02" ; TR "deney/model oranları (ölçülen/hesaplanan moment)". İkinci ve sonraki oranlar için de aynı tanım: "1.02-1.19 (measured/computed)".

**B2 (YÜKSEK) "not interpreted" ile yorum aynı paragrafta.** "so the comparison for the fibre beams is not interpreted" sonrasında "the model underestimated the measured moment of the fibre beams ... and the measured fibre increment" yazılı. Ön kayıt kuralı FRC yorumunu yasaklar (REPORT §2). Düzeltme: "so the fibre-beam results are reported descriptively and are not read as a test of the fibre model" ve sonraki cümleyi "the measured moment exceeded the computed one for the fibre beams of Series 2 and 3 (measured/computed 1.02-1.19), and the computed fibre increment was below the measured one in all eight fibre beams; the cause could not be separated" yapın. "underestimated" yerine bu betimleme; 1,02 oranı ±%1 okuma ve lifsiz kiriş saçılması (0,99-1,02) içinde olduğundan "underestimated" bu satır için fazla okuma.

**B3 (ORTA) G0 sonucu okuyucuya yanlış izlenim veriyor.** "did not pass the pre-registered criterion for the three plain beams (0.68, 0.99, 1.02)": üçünden ikisi bantta (0,93-1,07), biri (0,68) dışında. Kapı "üçü de" bandı gerektiriyordu. Düzeltme: "the pre-registered criterion required each of the three plain beams to lie within 0.93-1.07 (measured/computed); one did not (0.68; the others 0.99 and 1.02)". Ayrıca G1c (CoV %18) ve G2b (4/8) kapılarının da kaldığını tek ibareyle ekleyin ("the criteria on the scatter and on the fibre increment were also not met"). Aksi halde "kalan" yalnız tek kirişe indirgenir.

**B4 (ORTA) Gönderme ve tutarlılık eksikleri.**
- Paragraf "This comparison is reported in the Supplementary Material" diyor; S-20 satırı var (`05_Supplementary_EN.md:61`) ama S6 notlarında Meskenas bölümü yok, tablo sırası S-20 önce S-19 sonra. Ek ekleyin (S6'ya Meskenas alt bölümü) ve satırı S-19'dan sonra alın; satıra "S-20" atfı Conclusions'ta parantezle verilsin.
- Conforti cümlesinde sonuç yok ve Ek Materyal atfı (S-15, S-18) yok. Meskenas'ın başarısızlığı yazılıp Conforti'nin sonucu (kapıların hepsi geçti, R 1,00-1,07, hesaplanan kapasite ölçülenin altında) verilmezse okuyucu dengeli bir tablo göremez. Tek cümle ekleyin: "in that series the pre-set bands were met and the computed moments were below the measured ones (measured/computed 1.00-1.07; Supplementary S-15)".
- `04_Discussion_EN.md:19` (§4.2) yalnız Conforti'yi anıyor ve "[RESULT PENDING]" taşıyor; Meskenas Tartışmada yok. Sonuç bölümü Tartışmada olmayan bir bulguyu ilk kez veriyor. En az bir cümle Tartışma §4.2'ye taşınmalı (veya Conclusions'ta "Section 4.2" atfı kaldırılmalı).
- Giriş satır 21: "Scopus and Web of Science were not searched". Oysa 2026-12-15'te Scopus Search API ile başlık düzeyinde tarama yapıldı (`01_Literature/SCOPUS_SEARCH_PROTOCOL.md`; Meskenas PDF'i `Papers/Scopus_C_adaylari`). Aynı ifade Supplementary S5'te de duruyor. İfade "Web of Science was not searched; Scopus was queried at title level on 2026-12-15 (Supplementary S5)" olarak güncellenmeli; yoksa Conclusions'taki "other published beam series that were screened" ile Giriş çelişir. Bu "screened" ifadesinin kaynağı da (S2_SEARCH_REPORT) Ek Materyalde dizinlenmeli.

**B5 (DÜŞÜK) Eksik kapsam cümleleri.** (a) Göçme biçimi yalnız Seri 1 için "bildirilmemiş" deniyor; ön kayıtta tüm seriler için bilinmiyor ("göçme biçimi bilinmiyor"). "the failure mode is not reported for any series" daha doğru. (b) "In this comparison the safety factors were set to 1..." ve "was not run separately in this comparison" (Eq. 20 cümlesi) artık iki karşılaştırma var; "In these comparisons" / "was not run separately in either comparison" yazın. Meskenas'ta da lcs = 0,7h (210 mm) kullanıldı. (c) Kapsam sınırı (h = 300, fc 48-65 MPa, iki kancalı lif tipi, pozitif monotonik eğilme, kesme/sismik yok) yalnız Conforti için yazılmış; Meskenas için "does not cover shear, seismic detailing or the concrete classes of Example 3" cümlesi aynen geçerli, "Both comparisons do not cover..." olarak birleştirin.

## 3. Yasak iddia taraması
"model validated", "S2 closed", "iki bağımsız çalışma doğruluyor", genelleme, "lif pahalı/ekonomik": paragrafta YOK. Ek koruma: "In this series the model errs on the conservative side" gibi genelleme yok; iyi. "The fibre-related cost differences should therefore be read as model-based" cümlesinde "therefore" Meskenas bağlantısını güçlendiriyor; kalabilir, ama Conforti sonucu eklenirse "therefore" yerine "In both series" kullanın.

## 4. Dil ve okunabilirlik
- Paragraf yaklaşık 2 700 kelimelik tek blok. Meskenas + Conforti bölümü ayrı bir paragraf olmalı ("Comparison with published beam tests."). Bu SYSTEM_RULES §1'in "tek mekanizma" ilkesine de uyar.
- Conforti cümlesi ≈ 90 kelime, noktalı virgüllerle tek cümle; 3 cümleye bölün (geometri/doz; girdi kabulleri; sonuç/kapsam). Meskenas cümlesi "in the series with the highest reinforcement ratio ... in the other two series ... and, in all eight fibre beams, the measured fibre increment" yapısı ayrıştırılmalı (eşgüdümlü "and" kafa karıştırıyor: "all eight" Seri 1'i de kapsıyor).
- Kara liste sözcüğü yok. "explanatory reconstruction", "would be overestimated" vb. mevcut cümleler değişmedi. Zaman: karşılaştırma sonuçları geçmiş, kapsam şimdiki zaman; tutarlı.
- Gelecek çalışma: "a reinforced beam test with complete input data and a reported failure mode" artık Meskenas'ın eksiğini (göçme biçimi, sayısal Mu) yansıtıyor; iyi. "Experimental confirmation on reinforced steel fibre reinforced concrete beams is recommended" cümlesi, iki seri RC lifli kiriş olduğundan, "with complete input data" ile birleştirilip yinelemesi kaldırılabilir.

## 5. Kaynakça ve metin
REFERENCES_ALL.md:68 Meskenas girdisi (Structures 34, 3363-3375, doi:10.1016/j.istruc.2021.09.070) GRUP1 C-3 künyesi ile birebir. Metinde "Meskenas et al., 2021" atfı biçimi tutarlı. Yazar listesi 5 yazar ve eksiksiz.

## 6. EN/TR eşliği
İçerik birebir eşleşiyor; TR'deki "model/deney oranları" B1 hatasını taşıyor. Yukarıdaki tüm düzeltmeler iki dilde yapılmalı. TR "Taranan diğer yayımlanmış kiriş serilerinde..." EN ile eşdeğer. İki dilde de Conforti sonucu ve S-15/S-20 atıfı eklenince eşlik korunmalı.

## 7. Öneri özeti (uygulama sırası)
1. B1 oran tanımını düzelt (EN+TR). 2. B2 "not interpreted" çelişkisini gider. 3. B3 G0 ifadesini "bir kiriş bant dışı" olarak yaz, G1c/G2b'yi ekle. 4. B4: Supplementary S6'ya Meskenas bölümü, S-19/S-20 sırası, Discussion §4.2'ye bir cümle, Giriş + S5 Scopus ifadesi. 5. Paragrafı bölüp uzun cümleleri ayır. Bunlardan sonra tekrar bakışa gerek yok (mikro düzeltme), yalnız B4 Giriş/S5 kararı IA'ya aittir.
