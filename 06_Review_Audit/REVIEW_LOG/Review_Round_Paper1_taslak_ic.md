# İç Critic raporu: Paper 1 birleşik taslak (Structures)

**Tarih:** 2026-12-01 · **Rol:** İç Critic (CRITIC_PROMPT, AUDIT_CHECKLIST, SYSTEM_RULES §1, AGENTS) · **Denetlenen:** `05_Drafts/Paper1/MANUSCRIPT_EN.md`, `MANUSCRIPT_TR.md`, `SUPPLEMENTARY_EN.md`, `SUPPLEMENTARY_TR.md`, `REFERENCES_ALL.md` (kaynak bölüm dosyaları yalnız karşılaştırma için). Hiçbir içerik dosyası düzeltilmedi; git'e yazılmadı.
**Bağımsızlık notu:** `Review_Round_Paper1_taslak_dis.md` dosyasının yalnız ilk ~40 satırı (karar + M1–M8 başlıkları) göz ucuyla görüldü; bulguların büyük bölümü kaynak dosyalardan önce/bağımsız çıkarıldı. Örtüşenler: ETABS-entegre başlığı (H2), Ö3 koşulmadı (H1), yöntemler arası fark/oturma (I-5), sonuca bağlı seçim (I-6). Geri kalan bulgular dış raporda yer almıyorsa bu raporun katkısıdır.
**Kapsam:** Bulgular bölümü yer tutucudur (Çizelge 7–17, Şekil 6–7 iskelet olarak beklenir); değerlendirme yöntem, iddia disiplini, atıf, kaynakla doğruluk ve EN↔TR eşdeğerliği üzerinedir.

## KARAR: REVİZYON TALEBİ

Gerekçe tek cümlede: taslak iddia disiplini bakımından olağan dışı dürüsttür ve sayısal sızıntı/kara liste ihlali yoktur, ama (i) özet/sonuç henüz koşulmamış Örnek 3'ü çözülmüş gibi sunuyor, (ii) Yöntem yapılmamış analizleri şimdiki zamanla anlatıyor, (iii) lif verisinin kaynağı kayıtlarla çelişiyor, (iv) kaynakça ile metin arasında bir eksik atıf ve bir madde numarası çelişkisi var; bunlar bulgular yazılmadan önce kapanmalıdır. RED değildir; kritik bulgular belge düzeyinde kapanabilir.

Özet sayım: kritik 3 (B-1, E-2, H1), büyük 17, küçük 20.

---

## A. Numaralama (denklem, çizelge, şekil, bölüm)

**Geçti.** Denklemler 1–27 sıralı ve tekrarsız (EN ve TR'de 27 görüntülenen denklem); metinde 1–27'nin hepsine atıf var (1–4, 5–10, 11–12, 13–15, 16–19, 20, 21–23, 24–25, 26–27). Yöntem çizelgeleri 1–6, Bulgular çizelgeleri 7–17 (sıra: 3.2.1→7,8; 3.2.2→9; 3.2.3→10; 3.3→11,12; 3.4.1→13; 3.4.3→14; 3.4.4→15; 3.5→16; 3.6→17) süreklidir. Şekil 1–7 sürekli. Bölüm atıfları (2.1→2.4, 2.3.2, 2.3.4, 3.6→4.1, 3.2.2→4.2, 3.4.3→4.3) tutarlı. EN ve TR'de çizelge/şekil/denklem sayıları ve 22 yer tutucu birebir eşit.

| # | Şiddet | Bulgu | Kanıt | Düzeltme |
|---|---|---|---|---|
| A1 | büyük | **Örnek numaralama sıralaması okuyucuyu yanıltıyor.** Giriş, Özet ve Çizelge 5 Örnek 1 = 3B 116 eleman diyor; Yöntem 2.4 ve Bulgular 3.2–3.4 ise Ö2 → Ö3 → Ö1 sırasıyla anlatıyor. Örnek 1, Bölüm 2.1–2.2'de (Çizelge 2, 22 kısıt, kapasite tasarımı) 2.4.3'te tanımlanmadan çok önce kullanılıyor. Giriş son paragrafı "boyutu artan üç çerçeve" diyor ama listelenen 116 → 21 → 42. | MANUSCRIPT_EN.md:38, 299, 311, 338, 361–363 | Örnekleri bölüm sırasına göre yeniden numaralamak (2B 21 = Örnek 1; 3B 42 = Örnek 2; 3B 116 = Örnek 3) ya da bölümleri Ö1 → Ö2 → Ö3 sırasına çevirmek; "boyutu artan" ifadesini sırayla düzeltmek. |
| A2 | küçük | Şekil 1, 2, 6, 7 yer tutucuları aynı dosyaya (`Sekil1_akis_yer_tutucu.png`) bağlı; dosya adları (Sekil2 = Şekil 3, Sekil3 = Şekil 4, Sekil4 = Şekil 5) şekil numarasıyla kayık. | MANUSCRIPT_EN.md:231, 260, 303, 315, 342, 388, 416 | Dosya adlarını şekil numarasına eşitlemek; her şekle ayrı yer tutucu. |
| A3 | küçük | Metin içinde "Table 18.7.5.4", "Table 21.2.2", "Table 22.4.2.1", "Table 24.2.2" yazımı, makalenin kendi Çizelge 18/21/22/24'ü ile karışabilir (kendi çizelgeleri 1–17). | MANUSCRIPT_EN.md:89, 111, 139, 307 | Her seferinde "ACI Table …" yazmak. |
| A4 | küçük | Yol haritası cümlesi (SYSTEM_RULES §1 yasağı): "Section 2.1 defines the problem, Section 2.2 the design model, ..." ve 3.2 başında "The subsections follow the order of Section 2.4". | MANUSCRIPT_EN.md:45, 363 | Silmek. |
| A5 | küçük | Kural 3.3 (SYSTEM_RULES §3): belirsiz kısaltma. Çizelge 5'te "C30 / C40", "beams C30/C40; columns C25-C40". Çizelge 2 ve 6'da düz metin Σ, ρ, Δ (kural 3.5 yalnız OMML'ye izin verir). | MANUSCRIPT_EN.md:95–103, 295–297, 336 | "Kirişler: C30 veya C40; kolonlar: C25–C40" biçimi; Σ, ρ, Δ'yı `$…$` içine almak. |

## B. Atıf ↔ kaynakça birebirliği

**Geçti.** Metinde geçen 37 atıfın 36'sı kaynakçada var; kaynakçadaki tüm maddeler metinde kullanılmış; mükerrer kayıt yok. REFERENCES_ALL durum etiketleri (DOĞRULANDI/KISMEN) metin kullanımıyla çelişmiyor: Giriş'te kullanılan kaynakların hiçbiri DOĞRULANAMADI etiketli değil, yalnız ÇŞİDB (2026) başlık düzeyinde DOĞRULANAMADI.

| # | Şiddet | Bulgu | Kanıt | Düzeltme |
|---|---|---|---|---|
| B-1 | **kritik** | **Metinde atıf var, kaynakçada kayıt yok:** "Conforti et al. (2013)" (4.2) kaynakça listesinde değil; yalnız "metinde atıfsız ama önceki kaynakçada olan öğeler" notunda ve o notta "02_Methods_EN.md içinde atıf yok" deniyor (güncel taslakta yanlış). Ayrıca "Bulletin 66" (4.4) anılıyor ama kaynakçada yok. | MANUSCRIPT_EN.md:468, 482 ↔ 524–598, 646 | Conforti vd. (2013, Compos. B 51, 282–290, doi 10.1016/j.compositesb.2013.03.033; REFERENCES_ALL'da DOĞRULANDI) ve fib Bulletin 66'yı kaynakçaya eklemek ya da Bulletin 66 atfını kaldırmak. |
| B-2 | büyük | **Aynı ACI hükmüne iki farklı madde numarası.** Giriş "R26.4.2.1(a)(11)" diyor (doğru; CODE_PROVISIONS_EVIDENCE A62: alıntı PDF 460, "R26.4.1.5 değil"). Tartışma 4.4 "ACI 318M-14 R26.4.1.5 uyarınca lif yalnız kesmede kod kapsamındadır" yazıyor. A62 R26.4.1.5'in yalnız geometri/korozyon notu verdiğini kaydediyor. | MANUSCRIPT_EN.md:26 ↔ 482; MANUSCRIPT_TR.md:26 ↔ 482; CODE_PROVISIONS_EVIDENCE.md:140 | 4.4'te R26.4.2.1(a)(11) yazmak (EN ve TR). Dozaj sınırı için 26.4.2.2(d) doğru (PDF 462: "at least 60 kg of deformed steel fibers per cubic meter"). |
| B-3 | büyük | **Kaynakça girdilerinde çalışma yer tutucuları var:** ÇŞİDB girdisi "[DOĞRULANAMADI: ... yalnız dosya adı bilinir: CSIDB_BirimFiyatlar_2026_v20260119.pdf]"; Duysak girdisi "[DOI: BULUNAMADI]" ve Türkçe başlık İngilizce çevirisiz "[Bildiri]"; Holm "[JSTOR 4615733]". Kaynakçanın altına Türkçe "Doğrulama tablosu", yerel dosya yolları ve "Aday" listesi gövdeye gömülü kalıyor. | MANUSCRIPT_EN.md:536, 542, 558, 600–654 | Yayın sürümüne gitmeden önce temizlemek; APA 7'de Türkçe kaynaklara [English translation] eklemek (TBDY, TS 498, ÇŞİDB, Duysak). ÇŞİDB için resmî başlık/künye IA/ST'den istenmeli (açık). |
| B-4 | büyük | **Kaynak içeriği yalnız künye düzeyinde olan atıflar iddia taşıyor.** Maguiña Molina ve Olarte Navarro (2026) için Girişte "genetic and particle swarm algorithms to ETABS through the CSi API for three-dimensional frames" deniyor; doğrulama tablosunda yalnız yayıncı sayfası özeti var, "üç boyutlu" ifadesi tablodaki kanıt alıntısında yok (LITERATURE_REVIEW_NOTES:10'da var, özet düzeyinde). Güldal vd. (2026) "none treats the fibre as a design variable" cümlesi iki ÖZET-düzeyi kaynağa dayanıyor. | MANUSCRIPT_EN.md:24; REFERENCES_ALL.md:113, 108 | "(based on the abstract)" notu ya da tam metin okuması; "none treats the fibre" cümlesini "in the abstracts we read" ile sınırlamak. |
| B-5 | küçük | Wilcoxon testi (3.1) ve "Vargha-Delaney" dışında istatistik atfı yok: Wilcoxon (1945) atıfsız. Sonuç yönünden önemsiz. | MANUSCRIPT_EN.md:357 | Atıf eklemek ya da testi "signed-rank test" diye adlandırıp standart bir kaynak vermek. |
| B-6 | küçük | f_Lk (orantılılık sınırı) Girişte tanımlanmadan geçiyor. | MANUSCRIPT_EN.md:26 | Tanım ekle. |
| B-7 | küçük | "TBDY Eqs. 4.32–4.34" (2.2.4); EX1_V3_PLAN V3-DR satırı "TBDY Denk. 4.33/4.34a" diyor. | MANUSCRIPT_EN.md:213; EX1_V3_PLAN.md:87 | TBDY PDF'inden madde numarasını yeniden teyit et. |

## C. Yasak iddialar ve kara liste

**Geçti (sızıntı yok).** EN ve TR'de şu ifadeler aranıp bulunmadı: "optimum" (kendi tasarımı için), "doğrulandı/validated" (kendi sonucu için), "lif ekonomik/pahalı", "X algoritması üstün", "tasarruf %X", "S2 kapandı", "ETABS lifli kirişi doğruladı", "ACI uyumlu", "kampanya etkilenmedi", "program ETABS ile doğrulandı". Kara liste kelimeleri (delve, pivotal, holistic, seamless, state-of-the-art, groundbreaking …) yok. "Optimum" yalnız atıf yapılan çalışmaların başlıklarında/bildirimde ("report an optimum fibre dosage of 20 kg/m³", Mendiburu) ve negatif bağlamda ("a global optimum is not claimed"; "O1-ACT1 … is not called an optimum") geçiyor; kabul. Olumlu: 4.1–4.3 beyanları (ETABS lifi içermez; V3-B3 ve V3-SCWB geçilmedi; "yöntemler sıralanmaz").

| # | Şiddet | Bulgu | Kanıt | Düzeltme |
|---|---|---|---|---|
| C1 | büyük | **"Verification" sözcüğü Ek Materyalin başlığında ve gövdesinde, kapıları geçmeyen bir çalışma için fazla güçlü.** Başlık "ETABS-OAPI verification"; TR'de "Doğrulama sıralı kapılardan oluşur". Ana metinde 2.3.1 "the verification procedure is given in the Supplementary Material", 2.4.3 "verification procedure". SYSTEM_RULES/AGENTS: "ETABS ile doğrulandı" ve "ETABS lifli kirişi doğruladı" yasak; Örnek 1'de iki kapı geçilmedi. | SUPPLEMENTARY_EN.md:1, 3; MANUSCRIPT_EN.md:229, 350; SUPPLEMENTARY_TR.md:3 | "ETABS cross-check" / "ETABS karşılaştırma kapıları" ve "re-analysis procedure" terimini kullanmak. |
| C2 | büyük | **"Campaign optima" ifadesi.** Ek Materyal "before the campaign optima are analysed" ve TR "kampanya optimumları" diyor. Ana metin "optimum" demiyor, Ek Materyal diyor. | SUPPLEMENTARY_EN.md:33; SUPPLEMENTARY_TR.md:33 | "best designs found in the campaign". |
| C3 | küçük | "Example 1 is the original three-dimensional residential frame" / TR "özgün üç boyutlu konut çerçevesi": SYSTEM_RULES "kanıtsız öncelik iddiası ('özgün')" yasağını çağrıştırır, her ne kadar "kendi tanımladığımız" anlamında olsa da. | MANUSCRIPT_EN.md:289; MANUSCRIPT_TR.md:289 | "a residential frame defined in this study". |
| C4 | küçük | Özet birinci cümlesi ("Steel fibres can replace part of the shear reinforcement") atıfsız ve çalışmanın kendi modeliyle çelişir: Yöntem 2.2.3 tüm lifli kirişlerde Av,min'in aranmasını ve 20–40 kg/m³'ün ACI'nin 60 kg/m³ muafiyet sınırının altında olduğunu söyler; Ö2'de 90 TL/kg'da BTO/ATO 0/30, YAKO 4/30 koşuda lif > 0 (04_Results/ex2_stats_campaign4.md §2). | MANUSCRIPT_EN.md:9, 201 | Cümleyi atıflı hâle getirmek ve "in tests" biçimine çevirmek; açılış paragrafını fib MC2010'un öngördüğü ikameye bağlamak. |

## D. Sonuç sızıntısı

Özet, Giriş ve Yöntem'de kapıları geçmemiş sayısal bulgu yok. Özette hiçbir sonuç sayısı yok. Giriş'teki 2 700 TL ve %74 girdi fiyatlarından hesaplanan bir bağlam büyüklüğüdür (bulgu değil; bkz. E-1). Sızıntıya yakın iki nokta:

| # | Şiddet | Bulgu | Kanıt | Düzeltme |
|---|---|---|---|---|
| D1 | küçük | Yöntem 2.3.3 bir **sonuç** içeriyor ("fewer than 9 of the best 10 solutions lay inside the box ... the PD-box arm is reported as a control arm"). Bu bulgu sayısal olarak da zayıf anlatılmış (bkz. E-3). | MANUSCRIPT_EN.md:268 | Bu cümleyi Bulgular 3.4.1'e taşımak. |
| D2 | küçük | Yöntem 2.4.2/2.4.1 karar kronolojisi ("The deflection constraint was made binding in a later campaign stage ...") ve 2.3.2 son paragraf (tek-boyut varyantı "after the first-stage results had been seen") yöntem içinde kampanya geçmişi anlatıyor. İçerik doğru ve dürüst; yalnız yerleşimi sonuç yönlü. | MANUSCRIPT_EN.md:262, 307 | 4.3'teki kronoloji bölümüne tek referansla (kısa) bağlamak. |

## E. Kaynakla doğruluk (≥ 20 sayı/cümle; 24 kalem karşılaştırıldı)

| # | Sayı/cümle (EN satır) | Kaynak | Sonuç |
|---|---|---|---|
| 1 | 30 kg/m³ × 90 TL/kg = 2 700 TL/m³ (32) | hesap; PRICES_2026 P-FB 90,00 | DOĞRU |
| 2 | %74 (2 700 / 3 649,35) (32) | hesap: %73,99 | DOĞRU |
| 3 | C25/30–C40/50 fiyatları 3 524,35; 3 649,35; 3 836,85; 3 961,85 (59–62) | PRICES_2026 P-D30…P-D40; UNIT_PRICE_EVIDENCE:54 | DOĞRU |
| 4 | Donatı 24,20 TL/kg; işçilik 46 482,43 ve 44 681,18 TL/ton; kalıp 873,03 TL/m² (63–66) | PRICES_2026 P-S1, P-L1, P-L2, P-F1 | DOĞRU |
| 5 | Lif poz 10.300.4014, 90,00 TL/kg (67) | PRICES_2026 P-FB | DOĞRU |
| 6 | Havuz 9¹²·132⁴ ≈ 8,6×10¹⁹ (344) | hesap: 8,575×10¹⁹ | DOĞRU |
| 7 | Ö3 havuzu 35·30·6⁶·2·4 = 391 910 400 (319) | EX3_SPEC:115 | DOĞRU |
| 8 | Ö3 rüzgâr 49,88 / 59,85 kN; EDB'den %12,5 farklı (317, 490) | EX3_SPEC:94 (56,10/49,88 = 1,125) | DOĞRU |
| 9 | Ö3 yükleri 4,80/5,43; 4,00/0,80; 0,92/1,01 kN/m² (317) | EX3_SPEC:19, 60–62 | DOĞRU |
| 10 | Eleman sayıları 116 (48+68), 21 (12+9), 42 (18+24); 17 kiriş/kat (295–297, 340) | EX1_SPEC:6; kendi hesabım | DOĞRU |
| 11 | Değişken sayısı Ö1 24/32, R kolu 36/44; Ö2 18/24 (274, 305) | EX2_SPEC:184; PREDESIGN §7 | DOĞRU |
| 12 | Algoritma parametreleri: SN=100, limit=50; N=100, mutasyon 0,1; 20 ağaç, ST=0,5, 2–5 tohum (241–242, 258) | `FemRcModel/Optimizers.vb` 73, 133, 186, 196 | DOĞRU |
| 13 | μ_i = (N−i)/N, λ_i = 1−μ_i (251–255) | Optimizers.vb:132 | DOĞRU |
| 14 | Ceza F·(1+T)², T = Σ_j max_i max(0,g_ij) (82, 86) | `RcCore/Penalty.vb`:6 (ε = 2: Ex3Evaluator.vb:8) | DOĞRU |
| 15 | T_A = 0,063; T_B = 0,315; SDS 0,718; SD1 0,226; R = 8, D = 3; DTS 2, BYS 6 (346) | EX1_SPEC:14, 37; TA = 0,2·SD1/SDS = 0,063 | DOĞRU |
| 16 | Kar 0,75 kN/m², TS 498 Çizelge 6'dan 2,0 kN/m², ek ölü 3,12 ve 5,6 kN/m (348) | EX1_SPEC:17–30 | DOĞRU; **çatı 2,5 kN/m² için EX1_SPEC:31 "kalınlıklar kaynak girilene dek makaleye alınmaz" diyor** (bkz. E-5) |
| 17 | Ön tasarım FE'leri +319 FE (476) | fibrex0_fullbudget/REPORT.md:13; REGRESSION_REPORT (363−44) | DOĞRU |
| 18 | ACI 26.4.2.2(d): ≥ 60 kg/m³ (201, 482) | ACI 318M-14 PDF 462 (okundu) | DOĞRU |
| 19 | Kaveh ve Sabzi: ACI 318-08; beton+kalıp+donatı (22) | Papers/Kaveh2011.pdf (okundu) | DOĞRU |
| 20 | Meda: yedi tam ölçekli kiriş, üç lif içeriği, dönme kapasitesi kaygısı (28) | Papers/Meda2012.pdf (okundu) | DOĞRU |
| 21 | Mahmood: 30/60 kg/m³, daha çok çatlak, yük kapasitesi artışı, dönme (28) | Papers/Mahmood2018.pdf (okundu); not: "altı kirişten dördü lifli" | DOĞRU |
| 22 | Mendiburu: 20 kg/m³, tek açıklık/tek kat, ETABS (34) | Papers/Mendiburu2024 (okundu) | DOĞRU |
| 23 | Ek Çizelge S1 eşikleri (FE1 0,5 %, CD2 ≥ 0,95, B1 0,98–1,10, B3 ≥ 0,95, CV ≥ 1,00, JT ±5 %, SCWB ≤ 2 %, DR/Q, N) | EX1_V3_PLAN.md:62–88 | DOĞRU |
| 24 | S-1…S-16 kaynak dosya/dizinleri | 33/33 yol mevcut | DOĞRU (yalnız `04_Results/Maliyet_Metraj.xlsx` yok) |

Aşağıdakiler karşılaştırmada sapma/eksik buldu:

| # | Şiddet | Bulgu | Kanıt | Düzeltme |
|---|---|---|---|---|
| E-1 | büyük | **Maliyet Excel'i yok.** Çizelge 16 ve Çizelge 7 kaynağı olarak `04_Results/Maliyet_Metraj.xlsx` gösteriliyor ("the file is produced and checked by IA"); dosya mevcut değil. AGENTS kural 2 ve V5 kapısı bu dosya olmadan Bulgular çizelgelerini yazdırmaz. | `ls 04_Results` (dosya yok); MANUSCRIPT_EN.md:369, 436 | İskelet olarak kabul; Bulgular yazımından önce üretilmeli ve IA'ya sunulmalı. |
| E-2 | **kritik** | **Lif veri kaynağı kayıtlarla çelişiyor.** Taslak: "The fibre data were taken from an EN 14651 test report of a manufacturer" ve Data availability aynı. Kayıt: `Evidence/CMOD_test_verileri.xlsx` 3D/4D/5D sayfalarında "VENKATESHWARAN ET AL." notu var (yayınlanmış kaynak olabilir; DOĞRULANAMADI); UNIT_PRICE_EVIDENCE §5 "kırmızı bayrak" diyor; MEMORY 3c "lif verisi: yayınlanmış Venkateshwaran 2018 + Chen 2021" diyor. Kaynağın ne olduğu çözülmeden makale tek taraflı bir köken beyanı yapıyor ve Anti-Hallucination (kural 11) "tahmin yok" ilkesiyle çatışıyor; ayrıca fR değerleri paylaşılmayacaksa tekrarlanabilirlik zayıflar (H3). | MANUSCRIPT_EN.md:478, 512; UNIT_PRICE_EVIDENCE.md:47–54 | Önce IA/ST'den veri köken beyanını almak; üretici verisi ise "kişisel iletişim/ticari gizlilik" ve çapraz doğrulama; yayınlanmışsa atıf. fR değerlerini Ek Materyalde çizelge olarak vermek. |
| E-3 | büyük | **Kapsama testi sonucu hafife alınmış.** Taslak "fewer than 9 of the best 10 ... lay inside the box". Kayıt: HANDOFF (71)–(72): kapsama 0/10 ve 0/30; PREDESIGN §7: kapsama "başarısız". "9'dan az" gerçeğin teknik olarak doğru ama yanıltıcı yumuşatılmış hâlidir. | MANUSCRIPT_EN.md:268; HANDOFF.md:140–141; PREDESIGN_PROTOCOL.md:70 | Gerçek sayıyı yazmak (0/10, protokol eşiği ≥ 9/10) ve testin hangi çözüm kümesiyle yapıldığını belirtmek; `04_Results/box_coverage_baselineA.txt` farklı bir test (LOO, ilk-10 kutusu) olduğundan ayrı etiketlemek. |
| E-4 | büyük | **"ABC" adı iki anlamda.** Algoritma "ABC" (arı kolonisi) ve kol adı "ABC" (ön tasarım kutusu; kodda `ABC` kolu). Taslakta "arms A, C and PD-box (ABC)" (3.4.1) ve "in the ABC control repeats, one of 40 runs did not repeat exactly" (4.3). Kayıt (Review_Round_Faz3c_ic:21): "lifli ABC YAKO 1/40" = **kol ABC × algoritma YAKO × lifli**. EN okuyucu bunu "arı kolonisi algoritması" diye okur. | MANUSCRIPT_EN.md:285, 402, 410, 476 | EN'de kolu "PD-box" diye adlandırmak, "ABC" yalnız algoritma için kalsın; cümleyi "the YAKO (artificial bee colony) runs of the fibre PD-box arm" diye açmak. |
| E-5 | büyük | **Yapılmamış analizler şimdiki zamanla anlatılıyor.** (a) "the effect of the difference between ACI and TS 500 on the design is examined with a separate check calculation" (2.2.4): böyle bir hesap yok (`04_Results/` altında TS 500 kontrolü yok; VALIDATION_REPORT Z6 "Yapılmadı… Açık"; TASKS S-2). (b) "A ±20% sensitivity analysis of the dead load is planned" (2.4.3): S-1…S-16'da yok; EX1_SPEC:57 "G ±%20 duyarlılık" yalnız plan. (c) "a variant in which the wind factors follow the ACI form is included in the sensitivity analysis" (2.4.2): Ö3 kampanyası koşulmadı, duyarlılık yok. (d) "the roof additional dead load ... assumed 2.5 kN/m²" EX1_SPEC:31'de "kalınlıklar kaynak girilene dek makaleye alınmaz" kaydıyla duruyor. | MANUSCRIPT_EN.md:223, 317, 348 | (a)–(c) için "planned" ibaresi ve gerekçe, ya da analizler yapılana kadar cümlelerin silinmesi; (d) için kaynak/kalınlık girdisi IA'dan. Yöntem bölümü "planned" ile bitemez. |
| E-6 | büyük | **S2 Conforti karşılaştırmasının l_cs varsayımı Yöntem'le örtüşmüyor.** 4.2 "uses the actual section routine of the program" diyor. REPORT.md: ana varyant l_cs = 0,7·h ("üretimdeki kapasite değeri"), duyarlılık 100/200 mm. Yöntem Denk. 20: l_cs = max(h−c, 0,2h) yinelemeli; `BeamDesign.vb:51` bunu yapıyor, 0,7·h yalnız Mpr ve `EpsT` yolunda (BeamDesign.vb:59). Yani S2 ana varyantı, üretimdeki tasarım yolundaki l_cs kuralı değil. | MANUSCRIPT_EN.md:189, 195, 468; 04_Results/s2_conforti/REPORT.md §1; `FemRcModel/BeamDesign.vb:51,59` | 4.2'ye "l_cs = 0,7h (Mpr yolu) ana; l_cs = 100/200 mm duyarlılık; Denk. 20'nin yinelemeli kuralı ayrıca çalıştırılmadı" cümlesini eklemek; ya da Denk. 20 kuralıyla bir varyant çalıştırmak. |
| E-7 | büyük | **Ek Materyal "eşikler hiçbir zaman gevşetilmedi" cümlesi fazla mutlak.** "The gate thresholds were frozen in writing before the ETABS run concerned was seen; a threshold is not relaxed afterwards." EX1_V3_PLAN: eşikleri "yazan ve onaylayan aynı ajan; bağımsız onay Critic/IA", V3-CD3 satırı sonradan "düzeltildi" ("plandaki 'kapı değil' ifadesi V2i ile uyumsuzdu"), V3-B3 notu "[ÇÜRÜTÜLDÜ 2026-11-22]". Ana metin 4.1(ii) ise "whether the set was frozen before the ETABS readings could not be documented" diyor; iki beyan arasında gerilim var. | SUPPLEMENTARY_EN.md:3; MANUSCRIPT_EN.md:460; EX1_V3_PLAN.md:62, 80–81, 343 | Cümleyi "eşikler ... önce yazıldı; yazan ve onaylayan aynı kişi/ajandı; V3-CD3 tanımı V2i sonrası düzeltildi" biçiminde dürüstçe nitelemek; Ö2/Ö3 için ayrı dondurma kayıtlarını anmak. |
| E-8 | küçük | Kontrol noktaları (n = 10; 20k ve 30k) yalnız YAKO için yazılmış; `phase3_stats.md` Part 1'de ATO'nun 6 hücresi de 30k'ya çıkmış ve 2 hücresi 20k'da oturmuş sayılmış. | MANUSCRIPT_EN.md:285, 410 ↔ phase3_stats.md Part 1 | "YAKO and ATO" yazmak. |
| E-9 | küçük | Çizelge 1'de fiyatlar TL/kg, TL/ton ve TL/m³ karışık; donatı için Denk. 1'de kullanılan birleşik p_s (24,20 + 46,482/1000 = 70,68 TL/kg; 24,20 + 44,681/1000 = 68,88 TL/kg) verilmiyor. Fiyat tarihi (Ocak 2026 resmî ÇŞİDB; Mayıs listesi resmî değil, yaklaşık %8 daha yüksek) çizelge başlığında yok. | MANUSCRIPT_EN.md:53–69; UNIT_PRICE_EVIDENCE.md:64 | Birleşik donatı fiyatı satırı ve "01.01.2026" etiketi. |
| E-10 | küçük | Ö1 yük varsayımları (çatı 2,5; duvar kalınlıkları [K]) "Supplementary Material'de verilir" deniyor; S-1…S-16'da bu yük tablosuna ayrı kalem yok. | MANUSCRIPT_EN.md:348; SUPPLEMENTARY_EN.md:39–56 | S-n kalemi eklemek. |

## F. EN ↔ TR eşdeğerliği

**Geçti.** Satır-satır karşılaştırma: aynı satır sayısı (654); sayıların tamamı eşit (yalnız ondalık/binlik ayırıcı farkı: 0,17 ↔ 0.17; 2 700 ↔ 2,700); 22 yer tutucu, 9 ✱ işareti, 27 denklem, 6+11 çizelge, 7 şekil eşit; cümle sayısı farkı ≥ 2 olan paragraf yok; Ek Materyal sayıları eşit. TR'de "Örnek 1'in ... özgün" ve Ek Materyalde "kampanya optimumları" EN'dekilerle birebir (C2/C3 her ikisinde de düzeltilmeli).

| # | Şiddet | Bulgu | Kanıt | Düzeltme |
|---|---|---|---|---|
| F1 | küçük | **Kısaltma kayması.** EN'de Yöntem, Tartışma ve Özet ABC/BBO/TSA kullanıyor; Sonuçlar (5), Bulgular yer tutucuları ve 3.4.3 "YAKO, BTO and ATO" yazıyor. TR tek tip (YAKO/BTO/ATO). | MANUSCRIPT_EN.md:402, 410, 420, 495 | EN'de tümünü ABC/BBO/TSA yapmak (2.3.2'deki proje-kısaltması notu kalsın). |
| F2 | küçük | EN 2.3.4 "Control points ... for ABC"; TR "YAKO için". Eşdeğer (bkz. E-8, her ikisi de eksik). | MANUSCRIPT_EN.md:285; MANUSCRIPT_TR.md:285 | E-8'e göre. |

## G. Giriş boşluk iddiasının dürüstlüğü

**Büyük ölçüde geçti.** "Taramamızda ... bulamadık" biçimi kullanılıyor; "ilk/özgün/yok" ifadesi yok; Mendiburu (tek açıklık, tek kat, SA, ETABS'te kontrol, 20 kg/m³; konferans), Gencturk 2013 (ECC, çelik lifli beton değil), Mergos 2017 (lif yok; yalnız fib MC2010) ve Maguiña Molina 2026 (ETABS'e CSi API; geleneksel BA) ayrımları kaynak kayıtlarıyla uyumlu; Mergos hakkındaki MakaleMetni hatası (lifli diye anılması) düzeltilmiş.

| # | Şiddet | Bulgu | Kanıt | Düzeltme |
|---|---|---|---|---|
| G1 | büyük | **Tarama yöntemi çoğaltılabilir değil ve dar.** "Crossref bibliographic queries and web searches, 2026; search strings in the review notes of the project" Structures hakemi için yetersiz (Scopus/WoS yok; tarih aralığı yok; proje içi not hakeme görünmez). Boşluk cümlesi dört koşulun kesişimi (çok katlı + lif tipi/doz ayrık değişken + fib MC2010 kapasite + aynı katalogla lifsiz karşılaştırma); okuyucu bunu ayarlanmış dar bir boşluk olarak okuyabilir. | MANUSCRIPT_EN.md:34 | Arama dizeleri, veri tabanları ve tarihlerini Ek Materyale koymak; Scopus/WoS sorgusu eklemek; tek elemanlı SFRC kiriş/döşeme maliyet optimizasyonu literatürünü (çerçeve olmayan) ayrıca taramak ve atıflamak. |
| G2 | küçük | Phan ve Van Phan (2026) "aday" listesinde DOĞRULANAMADI olarak duruyor ve ETABS-OAPI + Jaya/GA bildirimi var; Girişte atıf yok. Eğer doğrulanırsa "Two recent studies couple the optimiser to an analysis program" cümlesi eksik olur. | REFERENCES_ALL.md:140; MANUSCRIPT_EN.md:24 | Yayın öncesi Springer sayfasından teyit; ya da cümleye "(among those we could verify)" eklemek. |
| G3 | küçük | "Fibres can lower the reinforcement mass, the stirrup demand or the beam depth" ve "whether fibres reduce the total cost ... is an economic question" kaynaksız. | MANUSCRIPT_EN.md:32 | Meda/Dancygier dışında maliyet etkisi hakkında atıf ya da cümlenin kaynağı "this is the question the study tests". |

## H. Structures dergisi uygunluğu

| # | Şiddet | Bulgu | Kanıt | Düzeltme |
|---|---|---|---|---|
| H1 | **kritik** | **Özet, başlık dışı bölümler ve Sonuç, koşulmamış Ö3'ü çözülmüş sayıyor.** Özet "Three examples are examined ... The problem is solved with ABC, BBO and TSA"; Sonuç "solved it with YAKO, BTO and ATO in three examples"; 3.3 ise Ö3 kampanyasının koşulmadığını ve bitmezse "optimisation claim of the paper is limited to Examples 1 and 2" olduğunu söylüyor (IA 2026-12-01 kabul). Kampanya yok; mevcut `04_Results/ex3/` dosyaları kod/ETABS kayıtlarıdır. | MANUSCRIPT_EN.md:9, 38, 295–297, 396, 495 | Ö3 koşulana kadar özet, Giriş son paragrafı, Çizelge 5, Sonuç ve başlıkta "Ö3 optimizasyonu" iddiasını koşula bağlamak (yer tutucu); alternatif metin hazır tutulmalı. |
| H2 | büyük | **"ETABS-OAPI ile entegre" iddiası başlık ve özette yanıltıcı olabilir.** Optimizasyon döngüsü kendi 3B kiriş-elemanlı FE çözücüsünde koşuyor; ETABS model kurma ve seçilmiş tasarımların yeniden analizinde. Giriş, yakın çalışmalardan farkını "bir analiz programına bağlama" üzerinden anlatıyor; bu çalışma optimizasyonu ETABS'e bağlamıyor. | MANUSCRIPT_EN.md:2, 24, 229, 236 | Başlıkta "with ETABS-OAPI re-analysis" ya da "FE-based ... with ETABS cross-check"; 2.3.1'de "integrated" yerine kesin akış cümlesi. |
| H3 | büyük | **Data availability eksik ve çekirdek girdi paylaşılamaz.** Depo, lisans, zamanlama ✱ açık; fR değerleri tablosu "in the paper or SM" açık; EN 14651 ham raporu paylaşılamaz. Elsevier/Structures veri beyanı için fR girdi çizelgesi (tip × sınıf × doz) ana veya ek materyalde zorunlu olmalı; aksi hâlde SFRC modeli yeniden üretilemez. | MANUSCRIPT_EN.md:506–512 | fR çizelgesini Ek Materyale koymak; depo kararı IA'dan. |
| H4 | büyük | **Zorunlu beyanlar yok:** CRediT yazar katkısı, çıkar çatışması, finansman, teşekkür, üretken YZ kullanım beyanı (Anti-AI denetim raporu ve ajanlı süreç düşünülürse dürüst beyan gerekli), vurgular (highlights), anahtar kelime sayısı 7 (sınır içinde). | MANUSCRIPT_EN.md:506–513 (hiçbiri yok) | Dergi şablonunun güncel rehberine göre eklemek (rehber bu denetimde elle doğrulanmadı). |
| H5 | büyük | **Uzunluk ve odak.** Özet ≈ 274 sözcük (yer tutucular hariç; çoğu Elsevier dergisinde sınır 250 civarıdır; Structures rehberinde teyit edin). Gövde sonuçlar boşken ≈ 10 800 sözcük: Yöntem ≈ 5 100, 27 denklem, 6 yöntem çizelgesi; Bulgular dolunca ≈ 13–15 bin sözcüğe gider. Ö1'in dört kolu (R/A/C/PD-box), PCR-12 hamle kuralı, FSD ön tasarımı ve lif modeli aynı makalede. | MANUSCRIPT_EN.md:9; sözcük sayımı | Özeti kısaltmak; ön tasarım ve kol ayrıntısını ek materyale almak; tek makalede taşınmıyorsa iki makale (lif modeli + Ö2; Ö1 ön tasarım + ETABS karşılaştırması) kararı IA'da. |
| H6 | küçük | Gövdede iç yol/kapı/IA-ST işaretleri duruyor: `[RESULT PENDING ...]` 22 adet, `✱ IA/ST` 9 adet, dosya yolu madde işaretleri, HTML yorumları (Türkçe), şekil yer tutucuları. İskelet için beklenen; ancak gönderim öncesi temizlik listesi gerek. | MANUSCRIPT_EN.md:14–18, 367–447, 515–520 | Gönderim öncesi kontrol listesine eklemek. |
| H7 | küçük | Şekil kalitesi: yedi şeklin yedisi de yer tutucu; Şekil 3–5 ETABS ham görüntüsünden aks/ızgara temizliği (SYSTEM_RULES §3.4) bekliyor. | MANUSCRIPT_EN.md:231–416 | Çizim işi; Şekil 2 ve 1 ayrı çizilmeli. |

## I. Hakem gözüyle en zayıf 10 nokta ve kapatma önerisi

1. **Özet ve sonuç henüz yapılmayan Ö3 kampanyasını anlatıyor (H1).** Kapatma: iddiayı koşullandır; Ö3'ü "model + ETABS kayıtları" olarak ayır; kampanya ön kaydının dondurulmasını (açık) tamamla.
2. **Lif verisinin kaynağı belirsiz ve paylaşılamaz (E-2, H3).** Çekirdek girdi tek bir kaynaktan, kökeni çelişkili. Kapatma: köken beyanı, fR çizelgesi, yayınlanmış veri setiyle (Venkateshwaran 2018, Chen 2021) çapraz sınama, fR × 0,8 duyarlılık.
3. **ETABS "entegrasyonu" başlıkta, ama döngü ETABS'te değil (H2), ve Ö1 için iki kapı geçilmiyor (V3-B3, V3-SCWB; 4.1).** Kapatma: başlık/özet dili; Ö1'i "ETABS karşılaştırmasında kapıları geçmeyen" diye açık yazmak; SCWB farkının nedenini ayrıştırmak (açık iş).
4. **Lif seçilmiyor, makale lifin etkisini araştırıyor (C4, 3.4.4, 4.3).** Tüm-boyut lifli 180 koşuda lif yalnız 7'sinde > 0; Ö2'de 90 TL/kg'da BTO/ATO 0/30, YAKO 4/30. Başlıktaki "plain and fibre-reinforced scenarios" vaadi, "lif seçilmedi" bulgusuyla örtüşmeli. Kapatma: özetin açılış cümlesini ve makalenin sorusunu "lif hangi koşulda seçilir (fiyat eşiği)" olarak yeniden kurmak; başabaş fiyat (fibre_breakeven) ve 0 TL/kg duyarlılığı ana metne girmeli mi, IA kararı.
5. **Yöntemler arası fark "çapraz teyit" söylemiyle uyuşmuyor (dış raporun M5'iyle örtüşür).** BTO tüm-boyut 10k medyanı (≈ 1,40 M) ATO/YAKO 30k medyanından ucuz; tek-boyut→tüm-boyut farkı BTO %3,5–11,6; YAKO 25k→30k hâlâ azalıyor (phase3_stats Part 1–2). Kapatma: "çapraz teyit" yerine "bağımsız aramalar; sonuçların aralığı raporlanır"; oturma/yakınsama iddiasından kaçınma zaten var, söylemi buna hizalamak.
6. **Sonuca bağlı seçimler yığılıyor (4.3; dış raporun M6'sıyla örtüşür).** Tek-boyut → tüm-boyut dönüşü, lifli ön tasarım, ℓ/480'in bağlayıcı yapılması, ETABS seçim kuralı post hoc. Dürüstçe beyan edilmiş; ancak ana seri "orijinal yapı" diye sunulurken gerçek kronolojinin (önce tek-boyut koşuldu) ana metinde bir tablo/zaman çizelgesiyle verilmesi gerekir. Kapatma: Ek Materyale kronoloji çizelgesi; ana metinde tek paragraf.
7. **ACI kapasitesi + fib lif katkısı + TBDY yük/spektrum karışımı (karma kod tabanı).** TBDY 7.2.4 TS 500 öngörür; makale ACI kullanır; fark için "separate check calculation" cümlesi yapılmamış bir hesaba atıf (E-5a). Kapatma: ya hesabı yapmak (Ö1 final tasarımına TS 500 Mr/Vc kontrolü; MEMORY 3f'de zaten karara bağlı) ya da cümleyi sınırlama olarak yazmak.
8. **SFRC modelinin deneysel doğrulaması tek veri kümesine dayanıyor ve l_cs varyantı Denk. 20 değil (E-6, 4.2).** Kapsam Ö1'e uzak (h = 250 mm, ρ ≈ %1, 25/35 kg/m³). Kapatma: E-6 düzeltmesi; "tek veri kümesiyle uyumlu, kısmi" dili korunmalı; yayınlanmış başka kiriş verileri (Buttignol 2018 kaynakçada aday) ile genişletme.
9. **Yöntem uzunluğu ve çoklu çerçeve (H5).** Kapatma: ön tasarım + kol yapısını ek materyale; ya da iki makale.
10. **Tarama ve atıf titizliği (G1, B-1, B-3).** Tarama dizeleri görünmez; Conforti kaynakçada yok; Bulletin 66 anılıp atıfsız; ACI madde numarası tutarsız. Kapatma: belge düzeyi, hızlı.

---

## IA'nın onaylayacağı tek-cümle maddeleri

1. Başlıktaki "integrated with ETABS-OAPI" ifadesini, "ETABS-OAPI model creation and re-analysis" anlamına gelecek biçimde değiştirmeyi onaylıyor musun? (H2)
2. Ö3 kampanyası koşulana kadar özet, Giriş son paragrafı, Çizelge 5 ve Sonuç'taki üç-örnek optimizasyon iddiasını koşullu/yer tutucu yapmayı onaylıyor musun? (H1)
3. Lif fR verisinin kökeni için hangi beyan doğru: (a) üretici verisi (kişisel iletişim, gizli), (b) Venkateshwaran 2018 / Chen 2021 yayınlanmış veri, (c) ikisi birlikte? fR çizelgesi Ek Materyale konsun mu? (E-2, H3)
4. Yöntem'deki "planlanan/incelenen" analizler (ACI–TS 500 kontrolü, ±%20 ölü yük, Ö3 ACI rüzgâr varyantı) için: yapılsın mı, yoksa cümleler sınırlama olarak yeniden yazılsın mı? (E-5)
5. Çatı ek ölü yükü 2,5 kN/m² için kalınlık/kaynak girdisi verilene dek makaleden çıkarılsın mı? (E-5d)
6. Örnekleri bölüm sırasına göre yeniden numaralayalım mı (2B 21 = Örnek 1; 3B 42 = Örnek 2; 3B 116 = Örnek 3), yoksa bölüm sırası Ö1 → Ö2 → Ö3 yapılsın mı? (A1)
7. Ek Materyal ve ana metinde "verification/doğrulama" yerine "cross-check/karşılaştırma" terimine geçmeyi onaylıyor musun? (C1)
8. Ek Materyaldeki "eşikler dondurulmuştu" cümlesi, "yazan ve onaylayan aynı ajandı; V3-CD3 tanımı sonradan düzeltildi" ifadesiyle nitelensin mi? (E-7)
9. Kapsama testi cümlesi gerçek sayıyla (0/10) yazılsın ve Bulgular 3.4.1'e taşınsın mı? (E-3, D1)
10. Kaynakçaya Conforti vd. (2013) eklensin; Bulletin 66 ya eklensin ya da atıf kaldırılsın mı? Tartışma 4.4'teki "R26.4.1.5", "R26.4.2.1(a)(11)" yapılsın mı? (B-1, B-2)
11. CRediT, çıkar çatışması, finansman ve üretken YZ kullanım beyanı yazarlarca doldurulsun mu (içerik IA/ST'den)? (H4)
12. Tarama dizeleri ve Scopus/WoS sorgusu Ek Materyale eklensin mi? (G1)

## Kapı durumu

Aşama kapısı: **KAPALI** (REVİZYON TALEBİ). Kritik 3 (B-1, E-2, H1) belge düzeyinde kapanabilir; IA yanıtı gereken maddeler yukarıda. Bulgular bölümü yazımı, V3 ETABS ve S2 kapıları ile `Maliyet_Metraj.xlsx` üretimi bu rapordan bağımsız olarak açık.
