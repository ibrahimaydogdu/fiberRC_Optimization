# Ek Materyal

## S1. ETABS-OAPI karşılaştırması ve yeniden analiz

Program çıktıları ETABS (sürüm 22.6.0) ile OAPI üzerinden karşılaştırılır. Karşılaştırma sıralı kapılardan oluşur (V0-V5); her kapı eşiğine göre değerlendirilir ve geçilemeyen kapı geçilemedi olarak raporlanır. Eşikler ilgili ETABS okumasından önce yazılmıştır. Eşikleri aynı ajan (yazarların kullandığı bir yapay zekâ asistanı) yazmış ve onaylamıştır; bağımsız inceleme iç Critic ve kıdemli yazar tarafından sonradan yapılmıştır. V3-CD3 kapısının tanımı V2i adımından sonra düzeltilmiştir: plan onu kapı değil olarak tanımlıyordu ve bu V2i çizelgesiyle uyumsuzdu. Eşik, bir tasarımı geçirmek için gevşetilmez.

V0 ortam kapısı ETABS ve OAPI sürümünü, derleme ortamını ve kaynak koddan derlemenin başarısını, ayrıca kullanılan ikililerin SHA-256 özetlerini kayda alır. V1 model kapısı geometri, yük, kombinasyon, malzeme ve grup tanımlarının kaynak belgeye ve makale tanıtımına karşı kontrolüdür. V2 kapısı program ile ETABS'in aynı model ve yükle ürettiği sonuçların (periyot, taban kesmesi, yer değiştirme, çubuk kuvvetleri, kolon talep/kapasite oranı, kiriş donatısı) eşikler içinde örtüşmesini sınar. V3 kapısı, makalede raporlanan tasarımların ETABS'e yazılıp düzeltmesiz yeniden analiz edilerek tasarım kapasite oranlarının okunmasını kapsar. V4 kapısı ötelenme birim zincirinin elle kontrolüdür. V5 kapısı maliyet tablosunun formüllü Excel ile ve programın amaç değeriyle uyumunu sınar (≤ %0,5).

Örnek 3 için V3 kapıları Çizelge S1'de özetlenmiştir. ETABS lifin kesit dayanımına ve kapasite kesmesine katkısını içermez; bu nedenle lifli tasarımlarda ETABS'in sonucu lifsiz donatıyla çalışır ve "ETABS lif katkısız" olarak etiketlenir. Lifli kesitlerin doğrudan ETABS testi, aynı kesitlerin lif sıfır alınmış varyantıyla yapılır. Lif katkısı ve kapasite zinciri, yazarlarca yazılmış, formüllü ikinci uygulama Excel hesabıyla ayrıca denetlenir; her hücre bir formüldür ve girdiler ETABS'ten alınmış dondurulmuş değerlerdir.

Table: Çizelge S1. Örnek 3 ETABS karşılaştırma kapıları (eşikler ETABS okumalarından önce yazılmış)

| Kapı | Ölçüt | Eşik |
|:---|:---|:---|
| V3-FE1 | Periyotlar (12 mod), program ↔ ETABS | ≤ %0,5 |
| V3-FE2 | Taban kesmesi | ≤ %0,5 |
| V3-FE3 | Köşe yer değiştirmesi (ek dış merkezlik %5) | ≤ %0,5 |
| V3-FE4 | Çubuk kuvvetleri: statik; mod birleştirmeli | ≤ %0,1; ≤ %0,5 |
| V3-G | Toplam kat ağırlığı ve reaksiyon toplamı | ≤ %0,1 |
| V3-CD1 | ETABS D/C > 1 iken programda ≤ 1 olan kolon × birleşim sayısı | 0 |
| V3-CD2 | Kolon D/C, program / ETABS | ≥ 0,95 |
| V3-CD3 | Kritik kolon D/C, güvensiz yönde fark | ≤ %5 |
| V3-B1 | Kiriş gerekli $A_s$, program / ETABS | 0,98-1,10 |
| V3-B1b | ETABS gerekli $A_s$ / programın sağladığı $A_s$ (lifsiz tasarımlar) | ≤ 1 |
| V3-B2 / B2b | Gravite $A_v/s$, program / ETABS; ham ETABS gereksinimi / sağlanan | 0,98-1,02; ≤ 1 |
| V3-B3 | Kapasite kesmesi, program / ETABS | ≥ 0,95 |
| V3-CV | Kolon kapasite kesmesi, program ≥ ETABS | ≥ 1,00 |
| V3-JT | Birleşim kesmesi oranı, program ↔ ETABS | ±%5 |
| V3-SCWB | $\Sigma M_{nc}/\Sigma M_{nb}$, program ETABS'ten güvensiz yönde yüksek olmamalı | ≤ %2 |
| V3-DR; V3-Q | Ötelenme ve stabilite indeksi (ETABS çıktısından sonradan işlenir) | ≤ %0,5; ≤ %1 |
| V3-N | Kiriş eksenel çekmesi $P_t/(\phi f_y A_s)$ | ≤ %2 (ihmal edilebilir) |

Örnek 3'teki kolon P-M-M kapasite oranı, kiriş gerekli donatısı, gravite ve kapasite kesmesi donatısı, kolon kapasite kesmesi, birleşim kesmesi ve güçlü kolon oranı ETABS çıktılarıyla karşılaştırılan bileşenlerdir. Sarılma bölgesi etriye yerleşimi, TBDY boyut-oran sınırları ve ACI 18.7.2.1(b) gibi program kontrolleri, stabilite indeksi $Q$ (ETABS'te hesaplanmaz) ve ara büyütme değerleri ($EI_{eff}$, $\beta_{dns}$, $P_c$; OAPI'den okunamaz) ETABS ile doğrudan karşılaştırılamaz. Bu bileşenler için ETABS'ten kuvvet ve yer değiştirme çıktıları alınıp sonradan işlenir veya bağımsız hesapla denetlenir ve her satır PROGRAM, ETABS-DOĞRUDAN, ETABS-LİF-KATKISIZ, ETABS-EŞLEMELİ veya UYGULAMA-BAĞIMSIZ etiketlerinden biriyle işaretlenir.

Örnek 1 ve 2 için karşılaştırma aynı kapı düzenini izler; kısıt kümesi farkından dolayı kapılar bu örneklere özgü planlarda tanımlanmıştır (kuvvet karşılaştırması, kolon ve kiriş talep/kapasite oranları, sehim bacağı, lif katkısının Excel'de denetimi). Örnek 1 için eşikler ilk ETABS geçişinden önce 2026-11-20'de yazılmış ve V2-a adımından itibaren değiştirilmemiştir. Örnek 2 için kapı planı dondurulmamış bir taslaktır (dondurma tarihi açıktır) ve kampanya koşulmamıştır; eşikleri, kampanyada bulunan en iyi tasarımlar analiz edilmeden önce yazılı olarak sabitlenecektir. ETABS'te yeniden analiz edilen tasarımları seçen kural sonuçlar görüldükten sonra tanımlanmıştır; kural ve seçim betikleri kayıtlıdır.

## Ek materyal öğeleri

S-1 ile S-20 arasındaki öğeler Ek Materyal için hazır test, karşılaştırma ve duyarlılık sonuçlarını listeler. Tüm öğeler taslaktır; hiçbiri Critic ve IA kapıları geçilmeden ana metne alınmaz. (S-n öğe etiketleri, lifli kesit modelinin deneylerle karşılaştırılması olan S2 kapısından farklıdır.)

| No. | Öğe | Kaynak (proje köküne göre) | Durum |
|:---|:---|:---|:---|
| S-1 | Örnek 1 model birim testleri (T1-T27) | `03_Code_Execution/ex2_work/Ex2Model.Tests/Program.vb` | TASLAK, Critic bekler |
| S-2 | Lifsiz yol bit düzeyi regresyonu (PCR-23) | `03_Code_Execution/ex2_work/regression_pcr23/` | TASLAK, Critic bekler |
| S-3 | Örnek 3 ikili regresyonu (Faz 2 ↔ Faz 3) | `04_Results/regression_dll/; 04_Results/regression_phase2_phase3/` | TASLAK, Critic bekler |
| S-4 | Bayat-lcs denetimi | `04_Results/ex2/o1_required_audit.md` | TASLAK, Critic bekler |
| S-5 | Örnek 1 ETABS V1/V2-a kayıtları | `03_Code_Execution/EX2_VALIDATION_REPORT.md; 04_Results/ex2/v1_v2a_etabs/` | TASLAK, Critic bekler |
| S-6 | Örnek 1 ETABS yeniden analizi (dayanım, desenler, sehim) ve bağımsız lifli Excel | `04_Results/ex2/v3_etabs/; EX2_VALIDATION_REPORT.md §8-§11` | TASLAK, Critic bekler |
| S-7 | Örnek 1 kampanyaları 1-4 (istatistik ve analizler) | `04_Results/ex2_stats*.md; 04_Results/ex2_analysis*.md` | TASLAK, Critic bekler |
| S-8 | Örnek 1 deterministik araçlar ve duyarlılıklar; lif fiyatı sıfır sonucu ve F0 tasarımı, sehim varsayımı çizelgesiyle | `04_Results/ex2/analysis2/; 04_Results/ex2/analysis4/sensitivity_defl/; 04_Results/ex2/price0_check/` | TASLAK, Critic bekler |
| S-9 | Lif fiyatı eşiği (başabaş) | `04_Results/fibre_breakeven/` | TASLAK, Critic bekler |
| S-10 | Örnek 3 kampanyaları (Faz 0-3, tek-boyut BTO/ATO serisi sonradan seçilmiş varyant olarak) | `04_Results/campaign_stats.md; ablation_stats.md; phase2_stats.md; phase3_stats.md` | TASLAK, Critic bekler |
| S-11 | Örnek 3 lif fiyatı sıfır ve ön tasarım bayrağı kontrolü | `04_Results/phase3/fibre_price0/; 04_Results/fibrex0_fullbudget/REPORT.md` | TASLAK, Critic bekler |
| S-12 | Örnek 3 ETABS yeniden analizi, kapı çizelgeleri ve aktif kısıt marjları | `04_Results/ex1_v3/; 03_Code_Execution/EX1_V3_PLAN.md §12` | TASLAK, Critic bekler |
| S-13 | Örnek 3 çevrimdışı yeniden değerlendirmeler (JT, PCR-28/29a, sınırlar, E412) | `04_Results/ex1_v3/jt_offline/; pcr28/; pcr28/bounds/; open4/pcr28e/` | TASLAK, Critic bekler |
| S-14 | Örnek 1 min Av/s birim sistemi kontrolü | `04_Results/ex2/minAvs_check.md` | TASLAK, Critic bekler |
| S-15 | Conforti vd. (2013) sınırlı tutarlılık kontrolü | `04_Results/s2_conforti/` | TASLAK, Critic bekler |
| S-16 | Örnek 2 ETABS yeniden analiz kayıtları | `04_Results/ex3/v3a/; 04_Results/ex3/v2a/ ve v2b_dc/` | TASLAK, Critic bekler |
| S-17 | Örnek 3 ek yük varsayımları (Çizelge S3) | `03_Code_Execution/EX1_SPEC.md` (yük çizelgesi) | TASLAK, Critic bekler |
| S-18 | Conforti vd. (2013) $f_R$ çarpanı duyarlılığı (sonradan yapılmış) | `04_Results/s2_conforti/addendum_fr_sensitivity/` | TASLAK, Critic bekler |
| S-19 | Literatür tarama protokolü (Bölüm S5) | `01_Literature/LITERATURE_REVIEW_NOTES.md; SCOPUS_SEARCH_PROTOCOL.md; SCOPUS_CANDIDATES.md` | TASLAK, Critic bekler |
| S-20 | Meskenas vd. (2021) kiriş karşılaştırması (Bölüm S8; ön kayıtlı; lifsiz kiriş kapısı geçilmedi) | `04_Results/s2_meskenas/` | TASLAK, Critic bekler |

## S2. Örnek numaralarının proje kodlarıyla eşleşmesi

Örnekler bu makalede artan boyuta göre numaralanmıştır. Bu belgede anılan proje dosyaları, sonuç klasörleri ve kaynak yolları proje kodlarını kullanır.

Çizelge S0. Makale örnek numaraları ve proje kodları

| Makale | Sistem | Proje kodu | Ana klasörler |
|:---|:---|:---|:---|
| Örnek 1 | 2B, 3 kat, 21 eleman, düşey yük | Ö2 (EX2) | `04_Results/ex2/`, `04_Results/ex2_stats*.md` |
| Örnek 2 | 3B, 2 kat, 42 eleman, düşey ve rüzgâr yükü | Ö3 (EX3) | `04_Results/ex3/` |
| Örnek 3 | 3B, 4 kat, 116 eleman, deprem yükü | Ö1 (EX1) | `04_Results/ex1_v3/`, `04_Results/phase2_stats.md`, `04_Results/phase3_stats.md` |

## S3. Ön tasarım ve koşu kolları (ayrıntı)

Örnek 3'ün ön tasarımı. İlk aşamada (yönlendirmeli ölçekleme) geniş bir başlangıç tasarımı, ötelenme veya stabilite ihlali varsa ilgili katın kolon ve kirişleri, başka bir ihlal varsa tüm gruplar bir adım büyütülerek uygun hale getirilir. İkinci aşamada (tam gerilmeli tasarım, FSD) kirişler kolonlardan önce olmak üzere, kullanım oranı tetikleyicinin altındaki gruplar birer adım küçültülür (kolon talep/kapasite oranı 0,85, kiriş donatı oranı 0,7); çerçeve uygun kalıyorsa adım korunur, aksi halde geri alınır ve grup dondurulur. Çıktı, başlangıç tasarımı $\mathbf{x}_0$ ile değişken başına arama kutusudur: kutu, ön tasarım indeksinin 2 adım altı ile 3 adım üstü arasındadır ve havuz sınırlarına kırpılır. Beton sınıfı, lif tipi ve lif dozu kutuda daraltılmaz. Ön tasarımın fonksiyon değerlendirmeleri toplam bütçeye dahildir; aramaya kalan bütçe, toplam FE'den ön tasarım FE'sinin çıkarılmasıyla bulunur ve her koşu günlüğüne kaydedilir.

Lifli senaryo. Ön tasarım, lifli kapasite modeliyle ve dört kiriş grubunda aynı (lif tipi, doz) çiftiyle yinelenir: iki lif tipi ile beş pozitif doz değeri ve lifsiz aday bir ızgara oluşturur ve en düşük cezalı maliyetli aday başlangıç tasarımı olur. Bu adayların tümünün FE'si bütçeye dahildir. Lifsiz senaryoda ön tasarım lifsiz kapasite modeliyle yapılır. Lifli senaryonun ön tasarımı, ilk aşama sonuçları görüldükten sonra devreye alınmıştır (makalenin Çizelge 18'i).

Koşu kolları. Eski düzen kolu (kod adı R), değişken türetmesi ve ön tasarımın bulunmadığı eski düzendir (tasarım vektöründe 44 değişken; bunların lifsiz senaryoda 36'sı değişir; rastgele başlangıç, tam havuz). Türetilmiş kol (A), kolon donatı oranı ve kolon beton sınıfını tasarım kurallarından türeterek değişken sayısını 24'e (lifli senaryoda 32'ye) düşürür. ÖT-başlangıç kolu (C), türetilmiş kola ön tasarım başlangıç noktasını ekler; ÖT-kutu kolu, ÖT-başlangıç koluna ön tasarım kutusunu ekler.

## S4. Sonuçlar görüldükten sonra alınan kararların kronolojisi

Çizelge S2. Sonuçlar görüldükten sonra alınan kararlar, proje kaydıyla

| Adım | Tarih | Karardan önce görülen sonuç | Proje kaydı |
|:---|:---|:---|:---|
| Ön tasarım protokolü ve kapsama eşiği | 2026-11-02 | evet (360 koşuluk önceki kampanya ve kutu kapsama ölçümü, 2026-11-01; `00_System/HANDOFF.md` madde 68) | `03_Code_Execution/PREDESIGN_PROTOCOL.md` §6 |
| Ön tasarım kutusunun kapsama testi (10'da 0, 30'da 0) | 2026-11-03 | hayır | `00_System/HANDOFF.md` madde 71-72 |
| İlk aşama, 1 000 FE | 2026-11-03 ile 2026-11-04 | kısmen (2 tohumluk pilot ve başarısız kapsama testi görüldü; protokol koşulardan önce donduruldu) | `04_Results/ablation_stats.md` |
| BTO ve ATO için tek boyutlu hamle (ikinci aşama, 540 koşu, 10 000 FE) | 2026-11-04 ile 2026-11-09 | evet | `04_Results/phase2_stats.md`; protokol §8 |
| Lifli kapasiteli ön tasarım | 2026-11-09 | evet | protokol §9 |
| 20 000 ve 30 000 FE kontrol noktaları | yaklaşık 2026-11-09 ile 2026-11-13 (bir gün belirsiz) | evet | `04_Results/phase3_stats.md` Bölüm 1 |
| Ana seri olarak tüm-boyut hamle (üçüncü aşama, 240 koşu) | koşular 2026-11-13'te kararlaştırıldı; ana seri statüsü 2026-11-16; bitiş 2026-11-15 | evet | `04_Results/phase3_stats.md` Bölüm 2 |
| Örnek 1'de sehim kısıtı, kampanyalar 1-4 | 2026-11-18 ve 2026-11-19 | evet | `04_Results/ex2_stats_campaign4.md` |
| ETABS'te yeniden analiz edilen tasarımların seçim kuralı | Örnek 1: 2026-11-20; Örnek 3: 2026-11-21 | evet | `04_Results/ex1_v3/` |
| Örnek 2 kampanya kuralları | dondurulmadı | kampanya koşulmadı | `03_Code_Execution/EX3_CAMPAIGN_PREREG.md` |

Çizelge S3. Örnek 3 ek yük varsayımları (kalınlıklar varsayımdır; bunlar için kaynak girilmemiştir)

| Kalem | Türetme | Değer | Dayanak |
|:---|:---|:---|:---|
| Betonarme birim hacim ağırlığı | 24 + 1 | 25 kN/m³ | EN 1991-1-1 Tablo A.1; TS ISO 9194 Ek A |
| Döşeme öz ağırlığı | 0,150 m × 25 | 3,75 kN/m² | döşeme kalınlığı 150 mm (yazar kararı); program hesaplar |
| Şap, normal kat | 21 kN/m³ × 0,05 m | 1,05 kN/m² | birim ağırlık TS ISO 9194; kalınlık varsayım |
| Zemin kaplaması | 24 kN/m³ × 0,02 m | 0,48 kN/m² | birim ağırlık TS ISO 9194; kalınlık varsayım |
| Tavan sıvası | 19 kN/m³ × 0,015 m | 0,29 kN/m² | EN 1991-1-1 Tablo A.1; kalınlık varsayım |
| İç bölme duvarı (8,5 cm yatay delikli tuğla, sıvalı) | 1,50 kN/m² duvar × 2,5 m × 0,35 m/m² | 1,3 kN/m² | birim ağırlık aralığı TS ISO 9194; plandaki duvar yoğunluğu varsayım |
| Normal kat ek ölü yükü (toplam, öz ağırlık hariç) | 1,05 + 0,48 + 0,29 + 1,3 | 3,12 kN/m² | |
| Dış duvar (13,5 cm yatay delikli tuğla, sıvalı), kirişlerde çizgisel yük | 2,23 kN/m² × 2,5 m | 5,6 kN/m | duvar kalınlıkları (yazar kararı) |
| Çatı ek ölü yükü (eğim ve koruma şapı, yalıtım, tavan sıvası) | yaklaşık 0,10 m × 21 kN/m³ = 2,1; yalıtım ve su yalıtımı yaklaşık 0,15; sıva 0,29 | yaklaşık 2,5 kN/m² | tabaka kalınlıkları varsayım; kaynak girilmemiş |
| Kat hareketli yükü | | 2,0 kN/m² | TS 498:2021 Çizelge 6; hareketli yük azaltması yok |
| Çatı kar yükü | | 0,75 kN/m² | TS 498:2021, kar bölgesi 1, 0-200 m; şekil katsayısı 1 |

## S5. Literatür tarama protokolü

Lif içeren betonla çerçeve optimize eden çalışmaların taraması (Giriş) 2026-12-01'de aşağıdaki kaynaklarla yapılmıştır. Crossref bibliyografik sorguları (`query.bibliographic`): "steel fibre reinforced concrete frame structure optimum design cost fibre volume fraction metaheuristic"; "optimization of fiber reinforced concrete beam cross-section and fiber content minimum cost design code"; "celik lifli betonarme cerceve optimizasyon meta sezgisel maliyet"; "multi-objective optimization steel fibre reinforced concrete structural elements cost carbon fibre dosage"; "structural optimization fibre reinforced concrete frames seismic steel fibers reduced reinforcement cost comparison"; "life cycle cost steel fibre reinforced concrete beams replacing stirrups cost saving optimisation"; "optimum design steel fiber reinforced concrete beams genetic algorithm cost"; "cost optimization of steel fibre reinforced concrete beams flexure shear metaheuristic"; "steel fiber reinforced concrete beams optimum design harmony search"; "reinforced concrete frame optimization ETABS OAPI metaheuristic"; "ETABS API integration optimization reinforced concrete building metaheuristic". Web aramaları: "steel fiber OR steel fibre reinforced concrete frame structure cost optimization metaheuristic fiber content design variable ETABS"; "optimum design of steel fiber reinforced concrete frame structures metaheuristic cost optimization fibre dosage beams"; "optimization of reinforced concrete beams with steel fibers minimum cost fibre dosage genetic algorithm OR harmony search OR particle swarm fib Model Code".

Kullanılan veri tabanları Crossref, açık web ve 2026-12-15'te Scopus'tur. Scopus taraması (lifli betonla çerçeve optimizasyonu, meta-sezgisel betonarme çerçeve optimizasyonu, SFRC kesit modelleri ve SFRC kiriş deneyleri üzerine 16 sorgu; başlık, özet ve anahtar sözcük alanları, 2000-2026, İngilizce, sorgu başına en çok atıf alan 50 kayıt) 46 aday kayıt vermiştir; bunlar yalnız başlık ve bibliyografik veriyle değerlendirilmiştir; 11 kiriş deneyi adayının tam metni eleme sonrası okunmuştur (Bölüm S8'deki karşılaştırma bunlardan birini kullanır) (`01_Literature/SCOPUS_SEARCH_PROTOCOL.md`; `SCOPUS_CANDIDATES.md`). Web of Science, Google Scholar ve yayıncı platformlarında tam metin araması kullanılmamıştır. Türkçe literatür (DergiPark, ulusal tez veri tabanı) yalnız bir Crossref sorgusuyla taranmıştır ve yeterli değildir. Crossref ve açık web aramalarında tarih filtresi uygulanmamıştır; Scopus araması 2000-2026 ve sorgu başına en çok atıf alan 50 kayıtla sınırlandırılmıştır. Tek elemanlı SFRC kiriş veya döşeme maliyet optimizasyonu çalışmaları (çerçeve olmayan) Crossref ve açık web'de ayrıca taranmamıştır. Scopus kayıtları atıf sayısına göre sıralandığından, az atıf almış yeni çalışmalar eksik olabilir. Aramanın Web of Science'ta tekrarlanması gönderimden önce önerilir.

## S6. Conforti vd. (2013) kiriş deneyleriyle karşılaştırmaya ilişkin notlar

Karşılaştırma, $l_{cs} = 0{,}7h$ karakteristik uzunluğuyla (programın $M_{pr}$ yolunda kullanılan değer), 100 mm ve 200 mm $l_{cs}$ değerleriyle ve rijit-plastik yasayla duyarlılık varyantları olarak koşturulmuştur. Programın üretim tasarım yolunun kullandığı yinelemeli kural (Denklem 20, $l_{cs} = \max(h - c, 0{,}2h)$) ayrıca koşturulmamıştır; karşılaştırma bu nedenle o kuralı sınamaz. Yayımlanmış $f_R$ değerleri üzerindeki çarpan duyarlılığı (0,8 ve 0,6) sonradan yapılmıştır ve ön kayıtlı değildir (öğe S-18): sekiz lifli kirişte ölçülen momentin hesaplanan momente ortalama oranı $R$, 1,0; 0,8 ve 0,6 çarpanlarında sırasıyla 1,028, 1,051 ve 1,075'tir.

Başka bir deney serisine ilişkin yönsel not: Pająk ve Wandzik (2021) çalışmasında Tablo 7'deki oran yazarların belirttiği %20 yerine +%21,1'dir; bu verilerle hesap yapılmamıştır ve yazara yöneltilen soru yanıtlanmamıştır (karar günü 2026-12-08).


## S7. Donatının tasarım değişkenlerinden türetilmesi (sözde-kod)

Kaynak: `FemRcModel/Ex1Evaluator.vb`, `BeamDesign.vb`, `ColumnDesign.vb`, `RcCore/AciBeam.vb`, `Cost.vb`, `Penalty.vb` (Örnek 3); `Ex2Model/GravityDesign.vb`, `Ex2Evaluator.vb` ve `Ex3Model/Design3D.vb`, `Ex3Evaluator.vb` (Örnek 1 ve 2). Sözde-kod koda uyar; sabitler kodunkilerdir (N, mm, MPa; $f_y = f_{yt} = 420$ MPa). Kirişlerde donatı çap ve adet olarak seçilmez: gerekli donatı alanları sürekli büyüklüklerdir ve maliyet alan, boy ve yoğunluğun çarpımıyla hesaplanır. Kolon donatısı 20 mm çubukla sayılır; etriye ve çirozlar 10 mm'dir ve kirişte iki kollu, kolonda çevredeki her çubuğu tutacak biçimdedir.

Algoritma S7-1. Bir tasarım vektörünün değerlendirilmesi (Örnek 3)

```
Girdi: tasarım vektörü x (grup kesitleri, kiriş beton sınıfı, kiriş grubu başına lif tipi ve dozu)
1  x'i kolon gruplarına (b, h) ve kiriş gruplarına (bw, h, sınıf, lif veya yok) çöz.
   Türetilmiş kollarda (A, C, ÖT-kutu) kolon rho ve kolon sınıfı x'te YOKTUR.
2  Kolon sınıfı: her kolon grubunu C30 yap.
3  Çerçeveyi çöz (brüt kesitler; örneğin yük birleşimleri).
4  Her kolon grubu g için: C30'da rho = %4 iken P-M talep/kapasite oranı > 1 ise g'nin sınıfını C40 yap
   ve "değişti" işaretle. Değiştiyse çerçeveyi yeniden çöz.
5  Kirişler, her kiriş grubu için (grubun tüm elemanlarının zarfı):
   5a  d = h - 60 ;  Mu_üst, Mu_alt = tüm birleşimlerde negatif / pozitif moment zarfı
   5b  As_ger = phi*Mn >= Mu veren donatı alanı (lifsiz: ACI kapalı form ve phi yinelemesi;
       lifli: As üzerinde ikiye bölme, 60 adım, karakteristik uzunluk l_cs = max(h - c, 0,2 h) yinelemeli)
   5c  As_min = max( ACI 9.6.1.2 alt sınırı , 0,8 f_ctd / (f_y/1,15) * bw * d )
   5d  As_üst = max(As_ger_üst, As_min) ;  As_alt = max(As_ger_alt, As_min, 0,5 As_üst)
   5e  kısıtlar: As <= 0,02 bw d ;  sağlanan alanda eps_t >= 0,004
6  Kolon rho (türetilmiş kollar): her kolon grubu g için
   6a  rho_i = %1 + %0,25 * i, i = 0..12 ; D/C(rho) rho ile artmaz
   6b  D/C(rho_0) <= 1 ise i = 0; D/C(rho_12) > 1 ise i = 12; değilse D/C <= 1 veren en küçük i için ikiye bölme
   6c  en çok 13 geçiş: her birleşimde güçlü kolon koşulunu (ACI 18.7.3.2) değerlendir;
       sağlamayan her birleşimde o birleşime gelen her kolon grubunun i değerini bir adım artır (i <= 12);
       hiçbir birleşim grup yükseltmiyorsa dur
   6d  çubuk sayısı N = ceil(rho b h / A_çubuk), en az 4, çift yapılır (A_çubuk = pi 20^2 / 4);  As_kol = N A_çubuk
7  Kolon etriyeleri (sarılma bölgesi uzunluğu L_k, aralıklar S_sar ve S_orta), her doğrultu d için:
   Ash/s = bc * max( 0,3 (Ag/Ach - 1) f'c/f_yt , 0,09 f'c/f_yt , Pu yüksekse eksenel terim )  (ACI Tablo 18.7.5.4)
   Av/s (kesme) = max(Ve/phi - Vc, 0) / (f_yt d_eff), Ve olası moment dayanımlarından (kapasite tasarımı)
   S_sar = max(50, min( s_lim , kol * A_etr / max(Ash/s, Av/s) )),  s_lim = min(en küçük boyut/4, 6 db, s_o)
   S_orta = min(6 db, 150, kol * A_etr / (sarılma bölgesi dışında Av/s))
8  Kiriş etriyeleri: Ve = (Mpr_üst + Mpr_alt)/ln + düşey yük kesmesi (Mpr: 1,25 f_y, phi = 1)
   Ve'nin deprem payı >= Ve/2 ise sarılma bölgelerinde Vc = 0 (ACI 18.6.5.2); lif payı da 0
   Av/s_sar = max( (Ve/phi - Vc_sar)/(f_yt d), Av,min/s );  S_sar = max(50, min(Av/(Av/s_sar), d/4, 6 db, 150))
   S_orta = max(50, min(Av/(Av/s_orta), d/2, 300)), etkiyen Vc (lifsiz) veya lifli kesme dayanımı ile
9  Eleman başına miktarlar: beton b*h*net boy; kalıp (kolon 2(b+h) L, kiriş (b + 2 max(h - döşeme, 0)) L);
   boyuna donatı A_s * yoğunluk * eksenden eksene boy; etriye/çiroz = takım sayısı * takım boyu * alan * yoğunluk
   (takım sayısı bölge boylarından ve aralıklardan; eleman başına bir ek takım; kanca başına 12 d_etr)
10 Maliyet = elemanlar üzerinde Cost.Member toplamı (sınıf fiyatı * hacim + kalıp + donatı + lif dozu * hacim * fiyat)
   (Çizelge 1 fiyatları; etriye/çiroz kütlesi küçük çap fiyatıyla, boyuna kütle büyük çap fiyatıyla)
11 Kısıtlar g_j (22 tür); grup ihlali = max(0, elemanlar üzerinde max g); T = grup ihlallerinin toplamı;
   F_ceza = F (1 + T)^2 ; T = 0 ise F_ceza = F
```

Örnek 1 ve 2'de farklar (düşey yük rejimi, Bölüm 18 olmadan ACI 318M-14; `Ex2Evaluator.vb`, `Ex3Evaluator.vb`): 6c, 7 ve 8. adımlar şöyle değişir. Kolon rho: 6b adımındaki aynı ızgara ve ikiye bölme, güçlü kolon geçişi olmadan. Kiriş donatısı: As_alt = max(As_ger_alt, As_min) (%50 kuralı ve %2 sınırı yok); grupta eksenel çekme varsa eklenir; lifli kirişte kapasite karakteristik uzunluğun sabit noktasıdır. Kiriş etriyesi: grup başına tek aralık, Av/s = max((Vu/phi - Vc,f)/(f_yt d), Vu > 0,5 phi Vc ise Av,min/s), S = min(Av/(Av/s), s_maks); s_maks = d/2 (600 mm), Vs > 0,33 sqrt(f'c) bw d ise d/4 (300 mm) (ACI Tablo 9.7.6.2.2); Vu mesnet yüzünden d uzaklıkta. Kolon etriyesi: tek aralık, s <= min(16 db, 48 d_etr, en küçük boyut) (ACI 25.7.2.1(b)), Av,min ve kesme kirişteki gibi, Vc ACI 22.5.6.1 veya 22.5.7.1'den. Örnek 1'de kolon sınıfı C30 sabittir; Örnek 2'de tasarım değişkenidir.

Kodun miktarları etkileyen varsayımları (kodda varsayım olarak işaretlidir): çubuk ağırlık merkezine pas payı 60 mm (pas payı 40 mm, etriye 10 mm, 20 mm çubuğun yarısı); etriye ekseni 45 mm; boyuna çubuklar bindirme ve kenetlenme boyu olmadan eksenden eksene boyda uzanır; kanca boyu 12 d_etr; 6 db aralık sınırında ve birleşim genişliği koşulunda kiriş çubuk çapı 20 mm; birleşimde etriye miktarında azaltma yok. Maliyet bu nedenle bu detaylandırma varsayımları altında bir malzeme ve kalıp miktar maliyetidir; ayrıntılı bir donatı listesi değildir.

## S8. Meskenas vd. (2021) kiriş deneyleriyle karşılaştırmaya ilişkin notlar

Seri, dört noktalı eğilmede (açıklık 3000 mm) denenmiş, üç donatı oranında 280 × 300 mm boyutunda 11 kirişten (üç lifsiz, sekiz lifli) oluşur. EN 14651 artık dayanımları ve silindir dayanımı aynı beton partileri için ölçülmüştür. Ölçülen moment kapasitesinin sayısal değerleri yayında tablo hâlinde verilmez; moment-eğrilik grafiklerinden okunmuştur (Şekil 8, 300 ppi görüntü, çizgi kalınlığından varsayılan ±1 kN·m okuma belirsizliği). Moment değerleri ön kayıt mühürlenmeden önce okunmuş, bantlar model koşturulmadan önce, Bölüm S6'daki karşılaştırmayla aynı sınırlarla ön kaydedilmiştir; yayındaki $f_R$ değerleri bildirildiği gibi ve deney ortalaması olarak kullanılmıştır (`04_Results/s2_meskenas/S2_MESKENAS_PREREG.md`).

Momentler, Şekil 8'den okunan eğrilerin son noktalarıdır. Üç lifsiz kirişte ölçülen momentin hesaplanan momente oranı 0,682, 0,995 ve 1,024'tür (bant 0,93-1,07); lifli kirişlerin ölçütleri yalnız bu bant sağlanırsa yorumlanacaktı ve sağlanmamıştır. Duyarlılık varyantları ($l_{cs}$ 100 ve 200 mm, rijit-plastik yasa, $f_R$ çarpanları 0,8 ve 0,6, ölçülen moment ±1 kN·m ve öz ağırlık momenti eklenmiş hâli) bu sonucu değiştirmemiştir. En yüksek donatı oranlı seride ölçülen momentler hesaplanan eğilme kapasitesinin %21-32 altındadır ve yayın göçme biçimini bildirmez. Denklem 20 kuralı ayrıca koşturulmamıştır. Ayrıntı: `04_Results/s2_meskenas/REPORT.md` (öğe S-20).

Çizelge S8-1. Meskenas vd. (2021), ana konfigürasyon ($f_R \times 1{,}0$, $l_{cs} = 0{,}7h = 210$ mm): ölçülen moment (Şekil 8'den okunmuş, varsayılan ±1 kN·m), hesaplanan moment ve ölçülen/hesaplanan moment oranı; PC = lifsiz kiriş, SFRC = lifli kiriş. Kaynak: `04_Results/s2_meskenas/s2_results.md`.

| Kiriş | Ölçülen moment (kN·m) | Hesaplanan moment (kN·m) | Oran (ölçülen/hesaplanan) |
|---|---|---|---|
| S1-PC1 | 83,4 | 122,29 | 0,682 |
| S1-SFRC1_0,5 | 98,5 | 125,99 | 0,782 |
| S1-SFRC1_1,0 | 100,5 | 131,67 | 0,763 |
| S1-SFRC1_1,5 | 105,6 | 133,78 | 0,789 |
| S2-PC1 | 70,0 | 70,34 | 0,995 |
| S2-SFRC1_0,5 | 81,7 | 74,51 | 1,097 |
| S2-SFRC1_1,0 | 81,6 | 79,68 | 1,024 |
| S2-SFRC1_1,5 | 86,2 | 79,80 | 1,080 |
| S3-PC2 | 50,2 | 49,02 | 1,024 |
| S3-SFRC2_0,3 | 59,2 | 49,61 | 1,193 |
| S3-SFRC2_0,6 | 59,9 | 51,62 | 1,161 |

Duyarlılık varyantlarının hiçbirinde lifsiz kiriş ölçütü karşılanmamıştır.
