# SCOPUS_SEARCH_PROTOCOL.md

**Tarih:** 2026-12-15 · **Arayüz:** Scopus Search API (`/content/search/scopus`, standart görünüm) · **Hesap anahtarı:** kayda yazılmadı.
**Durum:** Başlık/künye düzeyinde tarama. Özet (`dc:description`) standart görünümde dönmedi; hiçbir kaydın tam metni ya da özeti okunmadı. Sonuçlar hakkında içerik hükmü verilmemiştir.

## Yöntem

- Her sorguya `AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` eklendi (2000–2026, İngilizce). Scopus'a yalnız konu sözcükleri gönderildi.
- Sıralama `citedby-count` azalan; sayfa başına 25 kayıt; en çok 2 sayfa (ilk ≤50 kayıt) alındı. Toplam, Scopus'un `opensearch:totalResults` değeridir.
- Alınan alanlar: dc:title, dc:creator (ilk yazar), prism:coverDate, prism:publicationName, prism:doi, citedby-count.
- Betik: oturum geçici klasörü (`scopus_run.py`), proje dizinine kopyalanmadı. Atıf sayıları 2026-12-15 anındaki Scopus değerleridir.
- Sınırlama: sorgu varyantları bilinçli geniştir; E1–E3 ve A1 gürültülü (yapısal tasarımla ilgisiz FRP/UHPC/sürdürülebilirlik kayıtları). Yalnız ilk 50 atıf-sıralı kayıt incelendi; düşük atıflı yeni yayınlar kaçmış olabilir.

## Sorgular ve toplamlar

| Kod | Konu | Toplam sonuç | İncelenen | Sorgu dizesi |
|---|---|---:|---:|---|
| A1 | A: Çelik lifli betonarme çerçeve/kiriş optimizasyonu | 78 | 50 | `TITLE-ABS-KEY(("steel fibre" OR "steel fiber" OR SFRC OR "fibre reinforced concrete" OR "fiber reinforced concrete") AND (frame OR "beam-column" OR "building") AND optimi*ation AND (cost OR metaheuristic OR "genetic algorithm" OR "harmony search")) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| A2 | A: Çelik lifli betonarme çerçeve/kiriş optimizasyonu | 7 | 7 | `TITLE-ABS-KEY(("steel fibre" OR "steel fiber" OR SFRC) AND ("reinforced concrete" ) AND (beam OR frame) AND "optimum design") AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| A3 | A: Çelik lifli betonarme çerçeve/kiriş optimizasyonu | 98 | 50 | `TITLE-ABS-KEY(("fibre reinforced concrete" OR "fiber reinforced concrete" OR SFRC) AND beam AND (optimi*ation OR "minimum cost") AND (reinforcement OR "reinforcing bar" OR "rebar")) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| B1 | B: Betonarme çerçeve meta-sezgisel maliyet optimizasyonu, ETABS/SAP2000 API | 185 | 50 | `TITLE-ABS-KEY(("reinforced concrete" AND frame*) AND (metaheuristic* OR "harmony search" OR "genetic algorithm" OR "teaching-learning" OR jaya OR "big bang" OR "biogeography" OR "tree seed") AND (cost OR weight) AND optimi*ation) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| B2 | B: Betonarme çerçeve meta-sezgisel maliyet optimizasyonu, ETABS/SAP2000 API | 61 | 50 | `TITLE-ABS-KEY(("reinforced concrete" AND (frame* OR building)) AND optimi*ation AND (ETABS OR SAP2000 OR "OAPI" OR "open application programming interface" OR "application programming interface")) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| B3 | B: Betonarme çerçeve meta-sezgisel maliyet optimizasyonu, ETABS/SAP2000 API | 22 | 22 | `TITLE-ABS-KEY(("reinforced concrete" AND frame*) AND ("seismic" OR "earthquake") AND (metaheuristic* OR "harmony search" OR "genetic algorithm") AND "cost" AND ("ACI 318" OR "Eurocode" OR "TBDY" OR "ductil*")) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| C1 | C: Donatılı SFRC kiriş deneyi, EN 14651 fR + silindir fc (S2 boşluğu) | 22 | 22 | `TITLE-ABS-KEY(("steel fibre" OR "steel fiber") AND ("reinforced concrete" OR "conventional reinforcement" OR "rebar") AND beam AND ("EN 14651" OR "residual flexural" OR CMOD OR "crack mouth opening") AND ("flexural" OR "bending") AND ("cylinder" OR "compressive strength")) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| C2 | C: Donatılı SFRC kiriş deneyi, EN 14651 fR + silindir fc (S2 boşluğu) | 11 | 11 | `TITLE-ABS-KEY(("steel fibre" OR "steel fiber" OR SFRC) AND ("reinforced beam" OR "RC beam" OR "reinforced concrete beam" OR "R/SFRC") AND ("EN 14651" OR "residual flexural tensile strength" OR fR1 OR fR3 OR "fR,3")) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| C3 | C: Donatılı SFRC kiriş deneyi, EN 14651 fR + silindir fc (S2 boşluğu) | 4 | 4 | `TITLE-ABS-KEY(("steel fibre" OR "steel fiber") AND beam AND ("longitudinal reinforcement" OR "rebar" OR "reinforcing bars") AND ("three-point bending" OR "notched prism" OR "notched beam") AND ("four-point" OR "flexural capacity" OR "moment capacity")) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| C4 | C: Donatılı SFRC kiriş deneyi, EN 14651 fR + silindir fc (S2 boşluğu) | 2 | 2 | `TITLE-ABS-KEY(("fibre reinforced concrete" OR "fiber reinforced concrete") AND "reinforced concrete beams" AND ("Model Code 2010" OR "fib") AND ("EN 14651") AND ("experimental" OR "test")) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| D1 | D: fib MC2010 / RILEM TC 162-TDF σ–ε, SFRC kesit analizi | 47 | 47 | `TITLE-ABS-KEY(("Model Code 2010" OR "fib Model Code" OR "RILEM TC 162-TDF" OR "RILEM TC162") AND ("stress-strain" OR "stress strain" OR "constitutive") AND ("fibre reinforced" OR "fiber reinforced" OR SFRC OR FRC) AND (beam OR "sectional analysis" OR "bending")) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| D2 | D: fib MC2010 / RILEM TC 162-TDF σ–ε, SFRC kesit analizi | 19 | 19 | `TITLE-ABS-KEY(("sectional analysis" OR "moment-curvature" OR "moment curvature" OR "cross-section analysis") AND ("fibre reinforced concrete" OR "fiber reinforced concrete" OR SFRC) AND ("conventional reinforcement" OR "reinforced" OR rebar) AND ("Model Code" OR "RILEM")) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| D3 | D: fib MC2010 / RILEM TC 162-TDF σ–ε, SFRC kesit analizi | 28 | 28 | `TITLE-ABS-KEY(("RILEM TC 162-TDF" OR "RILEM TC162-TDF" OR "Vandewalle") AND ("steel fibre" OR "steel fiber") AND (design OR "stress-strain")) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| E1 | E: Çelik lif maliyet / yaşam döngüsü / çevresel maliyet | 752 | 50 | `TITLE-ABS-KEY(("steel fibre" OR "steel fiber" OR "fibre reinforced concrete" OR "fiber reinforced concrete") AND ("life cycle" OR "life-cycle" OR "environmental impact" OR "carbon" OR "embodied" OR "cost") AND ("structural design" OR "optimi*ation") AND ("reinforced concrete" OR beam OR frame OR slab)) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| E2 | E: Çelik lif maliyet / yaşam döngüsü / çevresel maliyet | 230 | 50 | `TITLE-ABS-KEY(("steel fibre" OR "steel fiber" OR SFRC) AND ("cost analysis" OR "cost-effective" OR "cost comparison" OR "economic") AND ("reinforcement" OR "rebar" OR "stirrups" OR "shear reinforcement") AND (beam OR "structural")) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |
| E3 | E: Çelik lif maliyet / yaşam döngüsü / çevresel maliyet | 199 | 50 | `TITLE-ABS-KEY(("fibre reinforced concrete" OR "fiber reinforced concrete" OR SFRC) AND ("life cycle assessment" OR LCA OR "CO2") AND ("structural element" OR beam OR "building" OR "design")) AND PUBYEAR > 1999 AND PUBYEAR < 2027 AND LANGUAGE(english)` |

**Toplam:** 16 sorgu; sonuç sayıları toplamı 1765 (sorgular arası mükerrer içerir).

## Gözlemler (yalnız sayısal/başlık düzeyi)

- C1–C4 (donatılı kiriş + EN 14651 fR + silindir fc) toplamı 22, 11, 4 ve 2: dar. Başlıktan, aynı betonda fR (EN 14651) ve silindir fc verip donatılı kiriş eğilme deneyi bildirdiği anlaşılabilecek yayınlar SCOPUS_CANDIDATES.md C bölümünde listelenmiştir; hepsi için tam metin gerekli.
- Tarama WoS'u kapsamaz; Giriş'teki 'Scopus ve Web of Science taranmadı' notuna dokunulmamıştır (karar IA'da).
