# S2_SEARCH_REPORT.md: SFRC kiriş eğilme deneyi aranması (IA kararı 2026-11-24: 2 hafta sınırlı arama)

Hazırlayan: Literature Analyst (Claude), 2026-11-24 (1. gün). Kural: `.agents/rules/anti_hallucination_evidence.md`. Arama sorguları yalnız genel akademik terimlerdir (proje/kişi/firma/program adı kullanılmadı). Makale metnine hiçbir şey yazılmadı.
**Sonuç (dürüst):** 1. günde EN 14651 fR + silindir fc + donatı + kiriş yükünü **aynı çalışmada** veren ve C30–C40 penceresine düşen **tek yeni aday** bulundu (Pająk & Wandzik 2021), fakat (i) PDF Papers/'a alınamadı (PMC reCAPTCHA/403), tüm sayılar WebFetch özetleyicisinin çıktısıdır = **birebir doğrulanmadı**, (ii) d, fy, yük aralığı kaynakta yok, (iii) kiriş 100×200 mm, ρ=%0,32, geri dönüşümlü (lastik) lif: Ö1 kirişlerine temsil gücü düşük. S2 şimdilik **KAPANMADI**.

## 1. Daha önce bilinenler (özet; ayrıntı `SFRC_BEAM_TESTS.md`, `S2_CANDIDATES.md`)
Tam girdi veren yalnız Nogales 2025 (9 kiriş; fc 64–68 MPa, pencere dışı; d boş) ve Buttignol 2018 (3 kiriş; fc, fy, d yok). Meda 2012 / Dancygier 2016 / Zijl 2013: fc silindir + EN 14651 birlikte yok. Foster & Parvez 2019: kiriş bazlı tablo yok (yalnız kaynak yönlendirmesi).

## 2. Aday tablosu (2026-11-24)
Durum kodları: DOĞRULANDI / KISMEN / DOĞRULANAMADI / BULUNAMADI / ERİŞİLEMEDİ.

| # | Aday | Erişim | fc (silindir) | fR (EN 14651) | Donatı, fy, d | Kiriş yükü/Mu | Durum / karar |
|---|---|---|---|---|---|---|---|
| A1 | Pająk & Wandzik (2021), *Materials* 14(22):6752, doi 10.3390/ma14226752 (PMC8619042) | PMC sayfası okundu (WebFetch özeti); PDF indirilemedi (PMC PDF 200/1817 bayt = doğrulama sayfası) | Tab.5: C-0 31,36; FRC-0,5 31,76; FRC-1,0 30,82 MPa (150×300 silindir) | Tab.6 (ortalama): FRC-0,5: fR1 2,02; fR2 1,86; fR3 1,43; fR4 1,18; FRC-1,0: 2,99; 2,70; 2,43; 1,71 MPa; fL 3,26 / 3,42 | 2 alt ø6 (ρ = %0,32), üst ø6 yalnız mesnet; ø4/70 mm etriye; örtü 15 mm; **fy YOK; d YOK** | Tab.7 (seri ortalaması): RC 22,93 kN / 6,31 kN·m; FRC-RC-0,5 24,84 / 6,83; FRC-RC-1,0 27,77 / 7,64 | **KISMEN.** b×h = 200×100 mm, açıklık 1,6 m, dörtlü eğilme; yük aralığı metinde yok (momentlerden a≈0,275 m türetilebilir, doğrulanmadı); lif: geri dönüşümlü lastik teli, 39,25 ve 78,5 kg/m³ (Ö1 lifi değil). fR-modeli çapraz kıyası için C30 penceresinde tek veri; fy ve d için yazara başvuru gerekir (taslak: `S2_AUTHOR_REQUEST_DRAFT.md`). PDF'i kurum erişimi/elle indirme ile Papers/'a koyma gerekli (kullanıcı eylemi) |
| A2 | Gorino & Fantilli (2020), *Materials* 13(22):5166 (PMC7696657) | PMC özeti | silindir ölçülmüş ama **sayı yok** | **fR YOK** (yalnız P-δ eğrileri) | 1ϕ6, fy 527 MPa; 150×150 mm, 3 nokta eğilme; d yok | Yalnız Pu (Tab.4); moment yok | ELENDİ (fR BULUNAMADI; fc sayısı yok; 3 nokta, ρ çok düşük) |
| A3 | Abid & Franzén (2011), Chalmers Yüksek Lisans tezi 2011:62 (`publications.lib.chalmers.se/records/fulltext/146607.pdf`) | PDF indirildi (1 926 518 bayt, SHA-256 `eafbd3f9993483c222815251f4aea1c012dc0c31c9a574f3edaa74114dcf420c`; yerel kopya `Papers/S2_dl/Chalmers146607.pdf`) | küp 36–47 MPa (silindir = 0,8×küp: 29–38) | **Wedge splitting (WST), EN 14651 değil** | 3ϕ6 / 3ϕ8; fy kaynakta okunmadı | Deney verisi ikincil (Gustafsson & Karlsson 2006'dan) | ELENDİ (EN 14651 yok; ikincil veri) |
| A4 | De Montaignac, Massicotte & Charron (2012), *Mater. Struct.* 45(4):623–636, doi 10.1617/s11527-011-9785-y; De Montaignac tezi 2011 (PolyPublie 548) | Tez PDF'i bot koruması (Incapsula) arkasında; aşılmadı | BULUNAMADI | (önceki not: EN 14651, 7 dikdörtgen kiriş, ρ=%0,33, fy 450) okunamadı | okunamadı | okunamadı | **ERİŞİLEMEDİ.** En umut verici hedef: 7 kiriş + EN 14651. Kurum erişimiyle (DOI) elle indirme önerilir |
| A5 | Cattaneo vd. (Polimi, `re.public.polimi.it/bitstream/11311/1010108/4/...`) | HTTP 403 | BULUNAMADI | (arama özeti: fR1/fR3) okunamadı | okunamadı | kesme-eğilme odaklı | **ERİŞİLEMEDİ** |
| A6 | Colombo vd. (2023), *Struct. Concr.* 24(4):4406–4423, doi 10.1002/suco.202300114 | Polimi sunucusu 403 | BULUNAMADI | okunamadı | okunamadı | okunamadı | **ERİŞİLEMEDİ**; MC2020 süneklik odaklı, sığ kiriş/döşeme; kiriş dolu girdi içeriği doğrulanamadı |
| A7 | Conforti, Minelli & Plizzari (2013), *Compos. B* 51:282–290, doi 10.1016/j.compositesb.2013.03.033 | Yalnız özet düzeyi | — | — | geniş-sığ kiriş (kesme+eğilme) | — | ERİŞİLEMEDİ; ayrıca geometri (geniş-sığ) Ö1 ile uyumsuz |
| A8 | Foster & Parvez (2019), doi 10.1002/suco.201800090 | Papers/ içinde (önceki tur) | — | — | — | Kiriş tablosu yok | BULUNAMADI (kiriş bazlı veri); veritabanı kaynak listesi yönlendirici (de Montaignac 2012, Conforti 2013, Minelli 2014, Ning 2015, Dinh 2010) |
| A9 | Materials 2020 "Residual flexural stiffness of SFRC beams with steel reinforcement" (PMC7344988) | reCAPTCHA | — | — | — | — | ERİŞİLEMEDİ; içerik bilinmiyor (yalnız başlık; 3B FE odaklı olduğu aramada belirtildi) |

Notlar: (a) A1'deki tüm sayılar bir özetleyici modelin sayfa çıktısıdır; kural 11 gereği makaleye ve bir kıyasa girmeden önce PDF üzerinde elle doğrulanmalı (Tab.5, Tab.6, Tab.7, §2). (b) Scribd/ResearchGate/yansı siteleri kullanılmadı. (c) Bot korumalı sitelerde otomatik indirme aşılmaya çalışılmadı.

## 3. A1 için Ö1 lifli kapasite modeline girdi eksiksizliği (fib MC2010)
| Girdi | Durum |
|---|---|
| fcm silindir | VAR (Tab.5, doğrulama bekler) |
| fR1, fR3 (ve fR2, fR4) | VAR (Tab.6, ortalama; karakteristik fRk YOK, 6 numune ayrı değerler yok) |
| b, h | VAR (200×100) |
| d | **EKSİK** (15 mm örtü + ϕ6 + etriye ϕ4 → 82–85 mm türetilebilir; ρ=%0,32 ile tutarlılık kontrolü d≈88 mm verir; kaynakta yazmaz, DOLDURULMAZ) |
| As, fy | As = 2ϕ6 (56,5 mm², türetme); **fy EKSİK** |
| Mexp | VAR ama seri ortalaması; bireysel kiriş yok |
| Yük düzeni | açıklık 1,6 m VAR; yük aralığı EKSİK |
Sonuç: fy ve d olmadan akma-sınırlı kesit modeli sınanamaz; yazar verisi veya PDF'te Fig/Tab (okunmadı) gerekir.

## 4. Kabul edilebilir alternatifler (öncelik sırası)
1. **A1'i PDF'ten doğrulamak + yazar talebi (d, fy, yük aralığı, bireysel sonuçlar)**, ardından 6–7 kN·m mertebesinde lifli/lifsiz **göreli** kıyas (RC → FRC-RC-1,0: +%21 Mmax; Tab.7 değerleri üzerinden, doğrulama bekler).
2. **De Montaignac (2012/2011 tezi)** ve **Cattaneo**, **Colombo** metinlerini kurum erişimiyle elle indirip SHA-256 ile Papers/'a koymak (IA/ST eylemi; Claude otomatik indiremedi).
3. **Yazara ham veri talebi:** Buttignol (fc, fy, d), Nogales (d), Pająk (fy, d). Taslak: `S2_AUTHOR_REQUEST_DRAFT.md` (GÖNDERİLMEDİ).
4. **Bağımsız kesit analizi (kaynak verisi eksiksiz olmadan):** Meda 2012 / Dancygier 2016 verileriyle (fc küp, UNI 11039 / RILEM eğrisi) fR'ye dönüştürme gerektirir; dönüştürme varsayımı yeni belirsizlik getirir, yalnız duyarlılık analizi olarak.
5. **Göreli lifli/lifsiz kıyas** (Pająk Tab.7, Dancygier lifli/lifsiz serileri): mutlak kapasite değil, lif artışı mertebesi (ör. +%21...) → modelin yönsel doğrulaması.
6. Hiçbiri tamamlanmazsa sınırlama beyanı (§5).

## 5. Sınırlama cümlesi (İngilizce taslak; IA kararı 2026-12-15: sonuç bölümüne EKLENDİ → `05_Drafts/Paper1/05_Conclusions_EN.md`/`_TR.md`; yazar teyidi istendi, yanıt gelmedi; S2 bu cümleyle kapatıldı, 'S2 doğrulandı' denmez)
"The contribution of steel fibres to the flexural capacity of the beams was computed with the fib Model Code 2010 rigid-plastic stress block using residual strengths (fR1, fR3) from notched-prism tests reported in the literature; it was not validated against a flexural test of a reinforced beam in which the EN 14651 residual strengths and the cylinder compressive strength were reported for the same concrete in the target strength range (C30–C40). The fibre-related cost savings should therefore be regarded as model-based estimates, and experimental confirmation on reinforced SFRC beams is recommended before practical application."
(Kısa alternatif: "Fibre contribution was not experimentally verified for the strength range considered here.")

## 6. İki haftalık takvim önerisi (1. gün = 2026-11-24)
| Gün | İş | Sahip |
|---|---|---|
| 1 (bugün) | Arama turu 1; A1 bulundu; rapor + talep taslağı | Literature Analyst |
| 2–3 | IA/ST kurum erişimiyle A1, A4, A5, A6 PDF'lerini `Papers/`'a koyar; Claude tablo/Fig değerlerini birebir çıkarır, A1 doğrular | IA/ST + Claude |
| 4–5 | Yazar talepleri (IA onayı ile) gönderilir (Pająk, Buttignol, Nogales) | IA |
| 6–9 | Arama turu 2 (kurum erişimi gerektirmeyen): Dinh 2010 (ACI SJ, ASTM C1609: fR yok, eşdeğer dönüşüm gerekir), Ning 2015, Minelli 2014, Vandewalle, açık depolar (UPCommons, Chalmers, Polimi) | Claude |
| 10–11 | Her bulunan satır CSV'ye (`SFRC_BEAM_TESTS.csv`), Ö1 lifli kapasite modeliyle kıyas (Method/Results işi, PCR gerekmeden çevrimdışı) | Claude |
| 12 | Yazar yanıtı bekleme sınırı; yanıt yoksa A1 yalnız göreli kıyas | |
| 14 (2026-12-08) | Karar: ya S2 kapanır (≥ 1 çalışma, C30–C40, tam girdi) ya "lif katkısı deneyle doğrulanmadı" sınırlaması | IA |

## 7. Kaynakça (APA 7; yalnız doğrulananlar künye düzeyinde)
- Pająk, M., & Wandzik, G. (2021). Laboratory tests of concrete beams reinforced with recycled steel fibres and steel bars. *Materials, 14*(22), 6752. https://doi.org/10.3390/ma14226752 (künye arama sonuçlarından; PDF alınamadı)
- Gorino, A., & Fantilli, A. P. (2020). Scaled approach to designing the minimum hybrid reinforcement of concrete beams. *Materials, 13*(22), 5166. (ELENDİ)
- Abid, A., & Franzén, K. B. (2011). *Design of fibre reinforced concrete beams and slabs* (Master's thesis 2011:62). Chalmers University of Technology. (ELENDİ)
- De Montaignac, R., Massicotte, B., & Charron, J.-P. (2012). Design of SFRC structural elements: Flexural behaviour prediction. *Materials and Structures, 45*(4), 623–636. https://doi.org/10.1617/s11527-011-9785-y (erişilemedi)
- Colombo, I. G., Conforti, A., di Prisco, M., Leporace-Guimil, B., Plizzari, G., & Zani, G. (2023). The basis for ductility evaluation in SFRC structures in MC2020: An investigation on slabs and shallow beams. *Structural Concrete, 24*(4), 4406–4423. https://doi.org/10.1002/suco.202300114 (erişilemedi; yazar sırası arama sonucundan)

---

## Tur 2 (2026-11-25, PDF okuma)

Hazırlayan: Literature Analyst (Claude). Yöntem: 5 PDF `Papers/` altında `pdftotext -layout` + PyMuPDF ile açıldı; kritik tablolar (Conforti Tab.1/3/5/6, Pająk Tab.7, De Montaignac tezi Şekil 3.6 ve Şekil A.27) sayfa görüntüsü olarak da okunup metin çıkarımıyla karşılaştırıldı. SHA-256 `sha256sum` ile (Get-FileHash ile aynı özet). Ayrıntılı alıntılar: `01_Literature/S2_PDF_EXTRACT.md`. Makale metnine hiçbir şey yazılmadı. **"S2 kapandı" / "model doğrulandı" hükmü verilmedi**; karar IA + Critic'tedir.

### T2.1 Dosya künyesi
| # | Dosya (`Papers/`) | Bayt | SHA-256 |
|---|---|---|---|
| 1 | materials-14-06752.pdf (Pająk & Wandzik 2021, 17 s.) | 7 794 849 | f95c5ef36071b7f1b41be3bda0e5905b4aa2e3b68bd5b706ff96b829bcbaa6fa |
| 2 | s11527-011-9785-y.pdf (De Montaignac vd. 2012, 14 s.) | 1 009 549 | 0f476d20c9eceaf2ae4eb94ee9cc14c658fddfe4a45238095dc9877510265ab2 |
| 3 | 2011_RenaudDeMontaignacdeChauvance.pdf (Ph.D. tezi, 277 PDF sayfası) | 17 136 607 | 2f100a4715572d605da0fd5835f79a094bf9f2f898f22e1c9989103b829cbf98 |
| 4 | Structural Concrete - 2023 - Colombo ... MC2020 ... .pdf (18 s.) | 11 837 430 | 883ecda136dcc5466728d8556c7cdf1f447572b1eeb944760b19ca7315a753f9 |
| 5 | 1-s2.0-S1359836813001352-main.pdf (Conforti vd. 2013, 9 s.) | 4 473 956 | 9df57f5d99f04d0b7072ebda0b5ba3df6b49b2f68d77dad55045671890ced74d |

### T2.2 Kapanış ölçütü karşısında özet (C30–C40; kiriş başına fc, fy, d, b, h, donatı, EN 14651 fR1–fR4 veya σ–ε, ölçülen moment/yük–sehim)
| Girdi | Pająk 2021 | De Montaignac 2012 / tez 2011 | Colombo 2023 | Conforti 2013 |
|---|---|---|---|---|
| fc (silindir) ve pencere | DOĞRULANDI: 31,36 / 31,76 / 30,82 MPa (150×300 silindir, ort.; yaş belirtilmemiş). fcm≈31 MPa; EN 1992 anlamında fck≈23 olur: "C30" yalnız fc' = ölçülen ortalama okunursa | DOĞRULANDI: f'c 46,9 (F35) – 63,2 (F60-1.0) MPa (150 mm silindir, 28 g.). **Yalnız F35-1.0 (46,9) pencerenin üst sınırında**, diğerleri dışında | DOĞRULANDI: **yalnız küp**, 67,8–79,5 MPa, **pencere dışı** | DOĞRULANDI: fcm (=0,83·Rcm, küpten hesap) 40,5 (PC) / 38,0 (FRC25) / 36,9 (FRC35) MPa, **pencere içinde**; silindir ölçümü değil, hesap |
| fy | **BULUNAMADI** | DOĞRULANDI (tez Tab. A-8, çubuk başına): 10M 440–464, 15M 460–469, 25M 446–470 MPa | DOĞRULANDI: Ø10 544,4; Ø12 488,4 MPa (ort.) | DOĞRULANDI: Ø16 için akma 537 MPa (ort., çap başına) |
| d | **BULUNAMADI** (yalnız örtü 15 mm; türetme yapılmadı) | DOĞRULANDI: 120 / 250 / 540 mm (tez §3.x ve Tab. 5.3; makale Tab.3'te 120/250/540) | KISMEN: "centre of conventional reinforcement ... 30 mm" ile d=90 mm türetme | DOĞRULANDI: d = 210 mm (Tab.1) |
| b, h | DOĞRULANDI: 200×100 mm | DOĞRULANDI (tez Şekil 3.6): b 400/400/500, h 150/300/600 mm (makalede b yok) | DOĞRULANDI: 0,6 m × 0,12 m | DOĞRULANDI: 750 veya 1000 × 250 mm (geniş-sığ) |
| As / ρ | KISMEN: 2Ø6, ρ=%0,32 (As sayısı yok) | DOĞRULANDI: 200/400/1000 mm², ρ=%0,33 | DOĞRULANDI: Tab.6 (ρ %0,29/%0,56) | DOĞRULANDI: 1608 / 2212 mm², ρ %1,02 / %1,05 |
| EN 14651 fR1–fR4 | DOĞRULANDI (ort.; Tab.6) | **BULUNAMADI** (sayısal fR yok; EN 14651 yalnız yük–sehim eğrisi Şekil 4.7; σ–w eğrileri Şekil 4.6, grafik) | DOĞRULANDI (Tab.4, parti ort.) ama küp ~75 MPa beton | DOĞRULANDI (Tab.3, FRC25 / FRC35 ort.) |
| Ölçülen moment/yük | KISMEN: seri ortalaması Tab.7 (kiriş bazlı yok) | KISMEN: yalnız grafik (Şekil A.27–A.30; M–wmax A.34–36); her konfigürasyonda tek kiriş; sayısal tablo yok | DOĞRULANDI: Pmax kiriş bazlı (Tab.7) | DOĞRULANDI: Pmax kiriş bazlı (Tab.5), Mu kiriş bazlı (Tab.6) |
| Yük–sehim (sayısal) | DOĞRULANAMADI (yalnız grafik, Şekil 15–18) | DOĞRULANAMADI (grafik) | DOĞRULANAMADI (grafik, Şekil 7) | DOĞRULANAMADI (grafik, Şekil 9) |

### T2.3 Pająk Tab. 7 "FRC-RC-1.0 Mmax +%21" doğrulaması
- **Tab. 7 (s.10/17) PDF'te okundu; sayılar önceki WebFetch özetiyle birebir aynı:** RC 22,93 kN / 6,31 kN·m; FRC-RC-0.5 24,84 / 6,83; FRC-RC-1.0 27,77 / 7,64.
- Hesap: 7,64/6,31 = 1,211 (+%21,1); 27,77/22,93 = 1,211 (+%21,1). **+%21, Tab.7 sayılarından aritmetik olarak DOĞRULANDI.** Yazarların kendi metni "%20" der (s.13: "the maximum load was 20% higher than for the RC series"). Makalede "+%21" yazılırsa "Tab.7'den hesaplandı" diye etiketlenmeli; yazar ifadesi %20.
- Önceki raporda hata düzeltmesi: Tab.7 başlığı "Maximum Total Load" (toplam yük); iki yük noktası P/2 olduğundan kol a = M/(P/2) = 6,31/(22,93/2) = **0,55 m** (türetme, metinde yazılı değil; FRC-0.5 için 1,95/(7,09/2) = 0,55 tutarlı). Önceki "a≈0,275 m" ifadesi yanlıştı (yük noktası başına yük varsayımı).
- Tab.7 parantez içi sayılar ("22,93 (5)") tabloda tanımlı değil, yorumlanmadı. Tab.7'nin 4. sütunu "Deflection Corresponding to the εc = 0.2‰" (önceki raporda atlanmıştı).
- Tab.5 (fc) ve Tab.6 (fL, fR1–fR4) PDF'ten teyit edildi (S2_PDF_EXTRACT.md). fy ve d PDF'te yok.

### T2.4 Kapanış ölçütüyle ilgili bulgu
**Ölçütü sayısal girdi düzeyinde (harfiyen) karşılayan aday: Conforti, Minelli & Plizzari (2013), *Composites Part B* 51:282–290** (kiriş başına Pmax ve Mu; parti başına fcm 36,9–38,0 MPa; fy 537 MPa; d 210 mm; b/h/As; EN 14651 fR1–fR4; hepsi PDF'te basılı). Bu cümle bir "kapandı" hükmü değildir; IA + Critic şu çekinceleri tartmalıdır:
1. Geniş-sığ kiriş (b/d ≈ 3,5 ve 4,5; h=250 mm), a/d=2,5, ρ %1,02–1,05: Ö1 kirişlerinden geometrik olarak farklı; kesit eğilme modelini sınar, kiriş-sistem davranışını değil.
2. fc silindir ölçümü değil, küp ortalamasından 0,83 ile hesaplanmış; parti ortalaması (kiriş başına ayrı fc yok; her parti birkaç kirişe karşılık gelir).
3. fy çubuk çapı başına ortalama (kiriş başına ayrı değil).
4. fR değerleri parti ortalamasıdır (karakteristik fRk yok). Mu = Vu·a (Vu öz ağırlığı içerir; Tab.6); Mu/Mu,fl'yi yazarlar MC2010 (fFTu = fR3/3) ile kendileri hesaplamıştır (Tab.6: FRC kirişlerde 0,97–1,05, PDF'ten okundu); bu bizim modelimizin bağımsız doğrulaması değildir, bizim hesabımız ayrıca yapılmalıdır.
5. FRC kirişlerin etriyesiz olduğu Şekil 2/§2.1'den çıkarılabiliyor ama açık cümleyle yazılı değil (yalnız MSR kirişlerde Ø6/150 etriye tanımlı); doğrulanmalı.
6. Tüm FRC kirişler eğilmede beton ezilmesiyle göçtü (Tab.5); lif katkısı küçük (W750: FRC25/35 Mu 187–195 kN·m, MSR 176–177 kN·m).
Pająk (fy, d yok; geri dönüşümlü lastik teli; fcm≈31 MPa) ve De Montaignac (sayısal fR yok; tek kiriş/konfigürasyon; f'c ≥ 46,9 MPa) ölçütü karşılamıyor; Colombo pencere dışı (küp 68–80 MPa). Bunlar yardımcı/göreli kıyas adayıdır.

### T2.5 Kalem kalem durum özeti
| Kalem | Pająk | De Montaignac (makale/tez) | Colombo | Conforti |
|---|---|---|---|---|
| fc | DOĞRULANDI | DOĞRULANDI (sınır/dışı) | DOĞRULANDI (yalnız küp; dışı) | DOĞRULANDI (hesaplanmış silindir) |
| fy | BULUNAMADI | DOĞRULANDI (tez Tab.A-8) | DOĞRULANDI | DOĞRULANDI |
| d | BULUNAMADI | DOĞRULANDI | KISMEN (türetme) | DOĞRULANDI |
| b | DOĞRULANDI | KISMEN (tez Şekil 3.6; makalede yok) | DOĞRULANDI | DOĞRULANDI |
| As | KISMEN | DOĞRULANDI | DOĞRULANDI | DOĞRULANDI |
| fR1–fR4 | DOĞRULANDI (ort.) | BULUNAMADI | DOĞRULANDI (ort.) | DOĞRULANDI (ort.) |
| Mexp / Pmax kiriş bazlı | KISMEN (seri ort.) | KISMEN (grafik) | DOĞRULANDI | DOĞRULANDI |
| Yük–sehim sayısal | DOĞRULANAMADI | DOĞRULANAMADI | DOĞRULANAMADI | DOĞRULANAMADI |

### T2.6 Eksikler / sonraki adım önerisi
- Conforti: FRC kirişlerin etriyesiz olduğunun metinle teyidi; Şekil 9 yük–sehim eğrisinin sayısallaştırılması (yalnız yük–sehim gerekiyorsa; sayısallaştırma belirsizliği getirir); kiriş başına fc için yazar talebi (isteğe bağlı).
- Pająk: fy, d, bireysel kiriş sonuçları için yazar talebi (`S2_AUTHOR_REQUEST_DRAFT.md`, gönderilmedi).
- De Montaignac tezi: sayısal fR yok; σ–w (Şekil 4.6) ve Mexp grafik okuması "σ–ε yolu" ile mümkün, dijitalleştirme belirsizliği getirir (IA kararı).
- Lif uyumu: Ö1 lif aralığı 20–40 kg/m³; Conforti 25/35 kg/m³ (kanca uçlu 50/0,8) uyumlu; Pająk (geri dönüşümlü, 39,25/78,5 kg/m³) ve De Montaignac (60–100 kg/m³) uyumsuz.
- Kapanış kararı (≥1 çalışma, C30–C40, tam girdi) IA'dadır; öneri: Critic'e T2.4 çekincelerini sorun.

---

## Tur 3 (2026-11-26, append-only): Pająk & Wandzik (2021) kesit boyutu belirsizliği ve S2 Conforti sonucu
- **Pająk b×h belirsizliği (DOĞRULANAMADI; ÇIKARIM yazara teyit edilecek):** metin (s.4): "The height and the width of the beam was equal to 100 mm and 200 mm, respectively" = lafzen h = 100, b = 200 mm (önceki Tur 2 okuması b×h = 200×100 buna dayanır). Dış hakem (`Review_Round_Ex1_S2_dis.md` §1.2) fiziksel tutarlılıkla b = 100, h = 200 mm okur: (i) b = 200, h = 100'de d ≈ 82 mm, 2Ø6 (As ≈ 56,5 mm²) ile RC kirişin ölçülen 6,31 kN·m momentine fy = 650 MPa bile yetmez (Mu ≲ 3 kN·m, hakem hesabı); (ii) FRC-yalnız kirişin tepe momenti 1,95 kN·m'nin b = 100, h = 200 için σ = M/W ≈ 2,93 MPa ≈ fL (3,26 / 3,42 MPa), b = 200, h = 100 için ≈ 5,85 MPa (olanaksız). Bu **çıkarım**dır; lafız ile fiziksel akıl yürütme çelişiyor (yazar yazım hatası olasılığı). Çözüm: yalnız yazara teyit. Hesap yapılmadı (fy, d de yok).
- **S2 Conforti ön kayıtlı çevrimdışı sonucu:** `04_Results/s2_conforti/REPORT.md`; 4 varyantın hepsinde G0–G2 GEÇTİ, işaret muhafazakâr (R > 1); "S2 kapandı/model doğrulandı" denmez.
- **Yazar talebi:** `S2_AUTHOR_REQUEST_DRAFT.md` Pająk için yalnız b×h, fy, d isteyen tek talebe güncellendi (GÖNDERİLMEDİ).
