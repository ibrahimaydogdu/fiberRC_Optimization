# Critic raporu: sınırlılıkların Bölüm 5'te tek paragrafta toplanması (2026-12-15)

**Kapsam.** `05_Drafts/Paper1/` altında `01_Introduction`, `02_Methods`, `03_Results`, `04_Discussion`, `05_Conclusions` (EN ve TR). Referans: `99_Archive/05_Drafts/Paper1/pre_limitations_move_20261214/` (Methods, Results, Discussion, Conclusions; Introduction arşivde yok, `git diff HEAD` ile karşılaştırıldı). Hiçbir dosya değiştirilmedi. Okunamayan dosya yok (sürücü kopmadı). Conforti PDF'i `pdftotext` ile okundu.

**Karar: KOŞULLU ONAY.** Yapı IA'nın kurallarına büyük ölçüde uyuyor; yasak iddia yok; EN↔TR eşdeğer; atıflar doğru. Kapanması gerekenler: (K1) kayıp 4 bilgi, (K2) paragraf dışında kalan savunmacı/tekrar cümleleri, (K3) V3-B2(i) kapısının hiçbir yerde raporlanmaması (önceki sürümden devralınan, ama şimdi görünür), (K4) Conforti cümlesinde iki sözcük düzeltmesi. Bunlar giderilmeden "ONAY" verilmez.

---

## 0. Özel iki nokta (kontrol listesi 7)

### 7a. Conforti vd. (2013), Compos. B 51:282–290 (PDF: `Papers/1-s2.0-S1359836813001352-main.pdf`)

| Olgu (Conclusions cümlesi) | PDF kanıtı (birebir) | Durum |
|---|---|---|
| Kunye Compos. B 51:282–290 | sayfa üstbilgisi "Composites: Part B 51 (2013) 282–290" | DOĞRULANDI |
| Genişlik 750 ve 1000 mm | "two beams with different widths were cast: 750 mm (series W750 …) and 1000 mm (beams W1000 …)"; Tablo 1 "Width (mm) 750 / 1000" | DOĞRULANDI |
| Toplam yükseklik 250 mm | Özet "all 250 mm deep"; Tablo 1 "Total depth (mm) 250 250" | DOĞRULANDI |
| Lif 25 ve 35 kg/m³, tek lif tipi | "0 (PC samples), 25 (FRC25 samples) and 35 kg/m3 (FRC35 samples)"; "Hooked end steel fibres having a length of 50 mm, a diameter of 0.8 mm … were adopted for all FRC samples" | DOĞRULANDI |
| Silindir dayanımı küp dayanımından hesaplanmış, fcm = 0,83·Rcm | "from which the cylinder compressive strength was analytically calculated (fcm = 0.83Rcm)"; küpler: "150 mm cubes were employed" | DOĞRULANDI |
| Artık dayanımlar parti ortalaması | "Table 3 lists the average mechanical properties of concrete for each batch: … residual flexural strengths fR,1…" | DOĞRULANDI |
| Çelik akma dayanımı "parti ortalaması" | PDF yalnız "the yielding and ultimate tensile strength of the longitudinal rebars … were: … 537 MPa and 630 MPa for Ø16 bars" der; ortalama/numune sayısı belirtilmemiş | DOĞRULANAMADI ("ölçülmüş değer" yazılmalı; bkz. K4) |
| Tüm lifli kirişler beton ezilmesiyle göçtü | Tablo 5, 8 lifli satırın hepsi: W750 FRC25-1/-2, FRC35-1/-2 ve W1000 FRC25-1/-2, FRC35-1/-2 = "Progressive concrete crushing with stable softening" (W1000 FRC25-2 ve FRC35-2'de "…and crack localization"). Hem W750 hem W1000 satırları okundu. | DOĞRULANDI |
| "lif katkısı küçük kaldı" | Makalede bu ifade yok. Makale tersini vurgular: "the addition of steel fibres, even in small amount, provides a greater flexural bearing capacity". Tablo 5: Pmax W750 MSR 652/657 kN, FRC 692–724; W1000 MSR 908/861, FRC 959–1013 (yaklaşık +5…+15 %). `04_Results/s2_conforti/REPORT.md` bunu "ölçülen +%8–11" yazar. | DOĞRULANAMADI (yazarların modele dair çıkarımı; Conforti'ye atfedilir görünüyor) |

Ek not: makalede düz betonlu (PC) kirişlerin hepsi kesmeyle göçmüştür; karşılaştırmadaki "4 lifsiz" kiriş aslında minimum etriyeli (MSR) kirişlerdir. Discussion 4.2 ve Conclusions "plain" der; MSR belirtilmesi doğru olur.

### 7b. "Örnek 3 kesit aralığındaki donatılı kirişle karşılaştırma yapılmadı"

Manuscript'te Örnek 3 = 116 elemanlı 3B (Methods §2.4.3; proje kodu "Ö1").
- Methods EN `02_Methods_EN.md:302`: "the beam width is 250-500 mm and the depth 300-800 mm (50 mm steps)". `03_Code_Execution/EX1_SPEC.md:45`: "kiriş bw = 250–500, h = 300–800 mm". Kısıtlar: `h ≥ 300`, `h ≤ 3,5 bw`, `bw ≤ h + bc` (TBDY 7.4.1.1).
- Üretilmiş en iyi tasarımlarda (`04_Results/ex1_v3/O1-P/evalonly_stdout.txt:32-34`): BEAMGROUP B=250, H=400…650 mm.
- Conforti kirişleri: genişlik 750 / 1000 mm (Örnek 3 üst sınırı 500'ün 1,5–2 katı), yükseklik 250 mm (alt sınır 300'ün altında), b/h = 3–4 (Örnek 3'te b ≤ 500, h ≥ 300).
- `04_Results/s2_conforti/REPORT.md:30` aynı sonuca varır ("Ö1'in h = 500–800 mm … sınamaz"; not: oradaki 500–800, Methods'taki 300–800 ile uyuşmuyor; muhtemelen en iyi tasarımların aralığı, `REPORT.md`'de açıklığa kavuşturulmalı).

**Durum: DOĞRULANDI.** Aralıklar çakışmaz. Ayrıca Örnek 1 (b 250–450, h 300–600) ve Örnek 2 (b 200–400, h 250–600) da 750/1000 mm genişliğe ulaşmaz; cümle "üç örneğin hiçbirinin kesit aralığında" diye genişletilebilir (isteğe bağlı).

---

## 1. Kayıp (eski sürüm `pre_limitations_move_20261214` ↔ yeni paragraf)

Taşınan ve paragrafta bulunan: ETABS lif katkısını içermez; Excel ikinci uygulama; Vc=0 tek birleşim; çevrimdışı kopya; etriye aralık sınırı; SCWB nedeni ayrıştırılmamış; tasarım kümesi donma belgesi; SCWB sağlandığı gösterilmemiş; kolon kesmesi/birleşim ETABS atama koşulu; zemin ucu kesmesi; Örnek 3 T-kesit/sehim/eksenel/çatı yükü; ETABS dışı bileşen listesi; lif dozu; Conforti tek seri; l_cs kuralı sınanmadı; diğer seriler eksik girdi; γ=1, ortalama girdi; fR üretici/gizli/×0,8/×0,6; fiyat; pozitif doz payı; arama uzayı; global optimum yok; bütçe; yöntem sıralaması yok; (i)–(iii) kararlar ve Çizelge 18; bit düzeyi regresyon; PD-box tabanı; fibrex0 kontrolü; 20k/30k; fib Bulletin 56; ACI R26.4.2.1; 60 kg/m³; TS 500; ±%20 ve rüzgâr varyantı; grup düzeyi Vc=0; sarılma bölgesi lifi; Örnek 1 karma güvenlik; lif rijitliği; sehim varsayımları; Duysak; eklenen kısıtlar; Örnek 2 ACI 6.6.3.1.1; rijit uç; rüzgâr %12,5; burulma; Negrin & Chagoyén.

**Eksik kalanlar (eski sürümde vardı, yeni paragrafta/Bölüm 1–4'te yok):**

| # | Eski yer | Birebir eski metin | Şimdi |
|---|---|---|---|
| K1-a | `Discussion 4.4` (eski satır 53) | "In the characteristic length of the fibre model the mean crack spacing $s_{rm}$ is neglected. The lower limit of $0.2h$ for $l_{cs}$ is a numerical bound adopted in this study and is not in Model Code." | Paragrafta yok. Yalnız Methods'ta (`02_Methods_EN.md:151`, "the lower limit is $0.2h$, a numerical bound adopted in this study … the mean crack spacing $s_{rm}$ is neglected") duruyor. Methods'ta tanım olarak kalması kabul edilebilir; ama "Model Code'da yoktur" parçası düştü. Paragrafa tek cümle eklenmeli. |
| K1-b | eski `4.2` | "The comparison does not cover the range of Example 3 (section depth, concrete class, shear, seismic detailing)." | Yeni cümle yalnız "kesit aralığı + EN 14651/silindir birlikte ölçümü" der; **kesme, sismik detay, beton sınıfı** (Conforti C30–C34; Örnek 3 C30/C40) düştü. `s2_conforti/REPORT.md:30` bunları sayar (kesme, sarılma/sismik, negatif moment, çerçeve davranışı). Eklenmeli. |
| K1-c | eski `4.1 (iii)` | "(gate V3-N tests this effect)" (kiriş eksenel kuvveti) | Düştü; yalnız Supplementary'de kapı satırı var. Önemsiz; isteğe bağlı. |
| K1-d | eski `4.2` | "A beam test that gives all required inputs together … could not be found." | Yeni "other published series … lack complete inputs" cümlesi aynı bilgiyi taşır. Kayıp sayılmaz. |
| K1-e | eski `4.1 (ii)` | "One design (ACT1) … is not called an optimum" | Discussion 4.1'de ACT1 cümlesi kaldı, "optimum denmez" kısmı düştü; "global optimum yok" cümlesi genel olarak kapsıyor. Önemsiz. |

**Kayıt ↔ metin tutarsızlığı (önceki sürümden devralınmış, ama kritik):**
K3. `04_Results/ex1_v3/pcr28/V3_REP_summary.md` §2 ve §3 ek madde: **V3-B2 (i) (gravite U1 Av/s program/ETABS, eşik 0,98–1,02) P2 (min 0,930), ACT1 (0,931), Z1 (0,940), L0 (0,939) tasarımlarında KALDI**; §5: "B3, SCWB KALDI ve B2(i) tasarım-bağımlı KALDI durumları … çözülmedi; nedenleri incelenmedi". Discussion 4.1 (`04_Discussion_EN.md:9`): "For the capacity design of Example 3 two gates are reported as not passed", Results `03_Results_EN.md:124`: "(Example 3: V3-B3 and V3-SCWB in all re-analysed designs)". Üçüncü başarısız kapı (B2(i), beş tasarımın dördünde) ne Bölüm 4.1'de ne Bölüm 5'te var. Ayrıca V3_REP §5 "Programın ETABS'e göre sapmaları yalnız bu 5 tasarım içindir; başka optimumlara genellenemez" ve CD3'te −%33,2 sapmanın "GEÇTİ"nin işaret kuralından geldiği notu da hiçbir yerde yok. Öneri: 4.1'de "two gates" yerine "gates V3-B3 and V3-SCWB in all re-analysed designs and V3-B2(i) in four of five", ve paragrafa "the deviations hold for the five designs re-analysed and are not generalised to other designs" eklenmesi (kapı: V3, Critic, IA). Bu yeni bir bulgu değil, kayıtta duran bir olgunun metne taşınmamasıdır.

---

## 2. Tekrar ve paragraf dışı olumsuz/savunmacı cümleler

Aynı sınırlılık paragrafla birlikte başka yerde de geçiyor:

| # | Dosya:satır | Birebir alıntı | Sorun |
|---|---|---|---|
| T1 | `03_Results_EN.md:13` (TR `03_Results_TR.md:~21`) | "these runs cannot separate the two" (lif etkisi ↔ arama verimliliği) | Paragrafta da var ("a difference between the scenarios mixes the fibre effect with the search efficiency"). Tekrar. |
| T2 | `03_Results_EN.md:31` / TR :40 | "(the fibre section model is compared with one dataset only, Section 5)" | Tekrar (Conforti tek seri). |
| T3 | `03_Results_EN.md:96` / TR :96 | "covers specific seeds only (Section 5)" | Tekrar (bit düzeyi regresyon kısmi). |
| T4 | `03_Results_EN.md:44,46,48` | "campaign has not been run", "reduced to the model description…, and the optimisation claim of the paper is limited to Examples 1 and 3" | Örnek 2 durumu hem Results hem Methods (`02_Methods_EN.md:~275`: "depends on a campaign that has not been run") hem Intro (`01_Introduction_EN.md:25`) hem Conclusions'ta. Köşeli iskelet notlarıdır; birleştirmede silinecekse sorun değil, ama Methods ve Intro cümleleri köşeli değil. |
| T5 | `02_Methods_EN.md:265` | "The deflection constraint was made binding in a later campaign stage, after the results of the earlier campaigns were available; campaigns 1-4 are reported together" | Karar (iii) tekrarı (Conclusions + Çizelge 18). |
| T6 | `01_Introduction_EN.md:21` | "Scopus and Web of Science were not searched" | Literatür taraması sınırı; paragrafta yok. Paragrafa girmeli ya da Intro'da kalması bilinçli karar olarak not edilmeli. Önceki sürümde de Intro'daydı, kayıp değil. |
| T7 | `04_Discussion_EN.md:7` | "Agreement with ETABS is assessed only for quantities available under equivalent definitions in both models. Designs are described as re-analysed in ETABS." | Savunmacı çerçeve cümlesi (IA kuralı: "alınmış karar" biçiminde yazılmalı). Örn. "Agreement is assessed for quantities with equivalent definitions in both models; designs are labelled re-analysed in ETABS." |
| T8 | `04_Discussion_EN.md:11` | "Agreement of the shear capacity-design demand with ETABS is reported as not established." | Olumsuz/savunmacı; sonuç cümlesine çevrilebilir ("The program/ETABS ratio is X…") ya da kaldırılabilir (önceki cümle zaten eşiğin geçilmediğini söyler). |
| T9 | `04_Discussion_EN.md:15` | "The explanations of these results and the parts … are given in Section 5." | Yönlendirme, zararsız. |
| T10 | `04_Discussion_EN.md:19` | "the pre-set band … was exceeded by 0.001 at 0.8 …; in this series the model errs on the conservative side" | Sonuç cümlesi, kabul. |
| T11 | `02_Methods_EN.md:151` | "a numerical bound adopted in this study"; "here the mean crack spacing is neglected" | Varsayım beyanı, Methods için uygun; ancak K1-a ile birlikte "paragrafta olsun, Methods yalnız formülü versin" kararı verilmeli. |
| T12 | `02_Methods_EN.md:~420` | "assumed to be 2.5 kN/m² from assumed layer thicknesses" | Paragrafta da "assumed layer thicknesses without a source"; Methods'ta "assumed" tekrarı. Zararsız. |
| T13 | `03_Results_EN.md:95` ve `:31` | "implementation-independent", "independent Excel check" | Paragraf "aynı yazarlarca yazılmış ikinci uygulama, dış doğrulama değil" der. "independent" etiketi bunu zayıflatır; Ek Materyal `05_Supplementary_EN.md:9` "written independently of the program" paragrafla aynı. Etiketleri "second-implementation Excel check" yapın. |

EN ↔ TR için aynı arama TR'de yapıldı ("iddia edilmez", "yorumlanmaz", "değildir", "bulgu değildir"): TR Methods/Results/Discussion'da eski sürümdeki "iddia edilmez / yorumlanmaz / ekonomik … yargısı olarak okunmaz" cümleleri kaldırılmış; paragraf dışında kalan savunmacı sözcük yalnız T1–T3, T7–T8 düzeyinde (TR karşılıkları: `04_Discussion_TR.md:7` "Tasarımlar … yeniden analiz edilmiş olarak tanımlanır", `:11` "sağlanmış olarak raporlanmaz").

Bölüm 5'te alt başlık yok: DOĞRULANDI. Paragraf dışında sınırlılık metni: yalnız köşeli iç liste (`05_Conclusions_EN.md:15`, TR :15), birleştirmede silinecek.

---

## 3. EN ↔ TR eşdeğerliği

Paragraf cümle cümle karşılaştırıldı: tüm cümleler ve sayılar (750/1000/250 mm; 25/35; 0,83; 12 çift; 40 koşudan 1; +319 FE; 90 TL/kg; 3,50/4,75 $/kg; %12,5; 0,6/0,8) eşleşiyor. Kayıp cümle yok. Farklar:
- E1: TR `05_Conclusions_TR.md:13` "Rüzgâr yükü tributary kat kuvvetinden" ("tributary" Türkçeleştirilmemiş; EN "tributary storey force"). Öneri: "yük alanına bağlı kat kuvveti".
- E2: Kısaltma tanımı geç: EN "ABC (artificial bee colony)" ve TR "YAKO (yapay arı kolonisi)" paragrafın ortasında ve ilk kullanımdan sonra veriliyor (ilk kullanım 1. paragraf). "PD-box"/"ÖT-kutu" Conclusions'ta tanımsız (Methods'ta tanımlı). 1. paragrafta aç, ortadaki parantezi sil.
- E3: EN `04_Discussion_EN.md:3` "Remove this paragraph at assembly" ile TR eşleşiyor. Tamam.
- Word sayısı: EN paragraf 1825 sözcük (wc), TR 1336.

---

## 4. Çapraz atıflar

- "Table 18 (Section 4.3)" / "Çizelge 18 (Bölüm 4.3)": DOĞRULANDI. Çizelge 18 `04_Discussion_*.md` §4.3'te; Results'ta Tablo 15–17'nin ardından geliyor (8 geçiş); numaralama sürekli.
- Results `:31`, `:96`, `:124` ve TR karşılıkları "Section 5" / "Section 4.1 … Section 5": DOĞRULANDI. Eski "Section 4.2/4.3/4.4" atıfı kalmadı (taranan dosyalar: Intro, Methods, Results, Discussion, Conclusions, Supplementary, Declarations, Abstract, MANUSCRIPT_*).
- "Eq. 20" (l_cs): Methods `:151` Denklem 20; "Eq. 21" yanındaki denklem. DOĞRULANDI.
- Discussion 4.1 son cümlesi "Section 5": DOĞRULANDI.
- `MANUSCRIPT_EN.md/TR.md` (08:26:36) yeni içeriği taşıyor; `.docx` dosyaları bu denetimde okunmadı: OKUNMADI (md'den yeniden üretildiği varsayılmamalı; birleştirmeden sonra kontrol edilmeli).

---

## 5. Yasak iddialar

Taranan terimler: verified/validated/compliant/agree/economical/superior/better/converge/sufficient/independent/clean-room/optimum (EN) ve doğrulan/uyumlu/ekonomik/üstün/yakınsa/yeterli/bağımsız (TR). Sonuç: **yasak iddia yok.** "Program doğrulandı", "ACI uyumlu", "optimum ETABS ile doğrulandı", "lif pahalı/ekonomik", "lifli ≥ lifsiz", "S2 kapandı", "yöntem X üstündür", "10 000 FE yeterli/yakınsama", "bağımsız temiz-oda doğrulama": hiçbiri olumlu iddia olarak geçmiyor; paragraf hepsini olumsuz biçimde dışlıyor. Yalnız T13 ("independent Excel check", "implementation-independent") dikkat gerektirir. Intro `:19` "not whether fibre is economical in general but under which price …" çerçeve cümlesi, kabul.

---

## 6. Okunabilirlik ve somut öneri (uygulanmadı)

Sorunlar:
1. Tek cümle olarak okunamayan yer tutucular: "The fibre content of all re-analysed Example 3 designs is [RESULT PENDING: fibre dose …], so no ETABS reading …" (cümle bozuk). Kayıt (`V3_REP_summary.md` §4): beş tasarımın tümünde lif dozu 0 (P, P2, ACT1, Z1, L0); lifli F1/F2 yalnız eski Kademe 1–2'de koşuldu. Öneri: "All re-analysed Example 3 designs have a fibre dose of zero [RESULT PENDING: confirm for every design listed in Table 17; `V3_REP_summary.md` §4], so no ETABS reading of a fibre section is part of the re-analysis." Yer tutucu cümleyi bozmaz.
2. "…sensitivity [RESULT PENDING: …]." ve "[RESULT PENDING: share of runs …]" cümle ortasında; cümleler "sonuç sayısı sonra eklenecek" biçiminde kurulduğunda anlaşılır kalıyor; ancak üç yer tutucu ardışık değil, paragrafa dağınık. Öneri: yer tutucuları cümle sonuna taşıyın.
3. Konu sırası: ETABS bloğu (Ex3) → Conforti → fR/fiyat → arama/bütçe → kararlar → kayıtlar → kod esası → Ex1 → Ex2. Mantıklı, ama üç dağınık parça var: (a) "±20 % ölü yük (Ex3)" kod esası bloğunda; Ex3 bloğuna alın. (b) "ACI rüzgâr katsayısı varyantı (Ex2)" Ex2 bloğuna. (c) "Vc=0 grup düzeyi" ve "sarılma bölgesi lif katkısı sıfır" ETABS/Vc=0 cümlesinin yanına.
4. Kısaltma (somut, ~%20–25 azalma, bilgi kaybı yok):
   - "The fibre contribution … is a model-based estimate." cümlesini silin; iki cümle sonra "should therefore be read as model-based" aynı işi yapar.
   - Excel "ikinci uygulama, dış doğrulama değil" ile çevrimdışı kopya "açıklayıcı yeniden kuruluş, bağımsız doğrulama değil" iki cümleyi tek cümlede birleştirin ("Both the Excel calculation and the offline copy were written by the authors and are second implementations, not external verifications").
   - Conforti cümlesi (~120 sözcük): tek veri kümesi + tek lif tipi + iki doz + dört parametre; "Compared in this comparison safety factors set to 1…" cümlesini bununla birleştirip "residual strengths and yield strength are measured values" yazın (K4).
   - "global optimum … claimed" + "budget … not a convergence or sufficiency point" + "no settling … not ranked": tek cümlede ("The reported designs are the cheapest feasible solutions found; no optimality, convergence or ranking is claimed, and 10,000 FE is an upper limit.").
   - "Rigid end zones … neither conservative nor negligible" ve "Torsion" cümleleri Ex2 sonuna taşınıp kısaltılabilir.
   - Fiyat/lif bloğu: "The fibre prices in the thesis (3.50 and 4.75 $/kg) could not be linked to a source and are not used" tezin fiyatlarını gösteriyor; Ek Materyal'e taşınabilir (IA kararı).
5. Paragraf sonundaki iki köşeli not (`[✱ IA/ST …]`, `[IA decision …]`) birleştirmede kalkacağı için okunabilirliği etkilemez.

---

## Kırmızı çizgiler (AUDIT özeti)

1. Excel'e bağlı olmayan tablo: Çizelge 18 elle yazılı kronoloji tablosu (maliyet tablosu değil, kabul). 8. numaralama/atıf çelişkisi: YOK. 11. özet↔bulgular: bu denetimin kapsamı dışı (Abstract okunmadı). 3. N/A hücre: yok. Diğerleri bu değişiklikten etkilenmedi.

## Yapılacaklar (öncelik sırası)

1. K3: V3-B2(i) kapısını 4.1'e ve Results `:124`'e ekleyin; "yalnız bu beş tasarım için, genellenmez" cümlesi.
2. K1-a, K1-b: paragrafa (a) "$0.2h$ is not in Model Code", (b) "kesme, sismik detay, beton sınıfı" ekleyin.
3. K4 / 7a: "small fibre contribution" cümlesini model tabanlı yazın ("the model gives a small fibre contribution to the moment; the measured peak loads of the fibre beams exceeded those of the plain beams with minimum stirrups by about 5-15 %"), "steel yield strength … batch means" yerine "measured values".
4. T1–T3, T7–T8, T13: paragraf dışındaki tekrar/savunmacı cümleleri kaldırın veya sonuç cümlesine çevirin.
5. Yer tutucu cümlelerini (lif dozu = 0) yukarıdaki biçime getirin; E1–E2 EN/TR düzeltmeleri.
6. İstenirse paragraf kısaltması (bkz. §6).

Kapı durumu: Critic bu aşama için KOŞULLU ONAY verir; IA onayı olmadan sonraki aşamaya geçilmez.
