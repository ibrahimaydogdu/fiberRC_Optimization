# EX3_SPEC.md — Örnek 3 (Negrin & Chagoyén 2022'den uyarlanmış): 3B, 2 kat × (2 × 2) açıklık, 42 eleman, yerçekimi + rüzgâr

**Sürüm:** **v0.5 (2026-11-22, otomatik mod çalışma kararları, bkz. aşağıdaki v0.5 notu).** Önceki: **v0.4 (2026-11-22, Claude Code fork): hakem kararları ONAYLANDI olarak işlendi** (aşağıdaki "Onay kaydı"). v0.3 TASLAK (2026-11-22, Claude Code fork; v0.2'ye V0d kanıtı ve D-8 hakem turu işlendi; **hakem kararları IA onayı bekler**, aşağıda her biri "İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler" etiketlidir). v0.2 (2026-11-21, v0.1'in hakem düzeltmeli hâli). **Durum:** iç Critic KOŞULLU ONAY (`Review_Round_Ex3_spec_ic.md`, Z-1…Z-10) ve dış hakem KÜÇÜK REVİZYON (`Review_Round_Ex3_spec_dis.md`, R1–R3) işlendi (§15 kayıt). Kanıt: V0a (`04_Results/ex3/v0a/V0A_FINDINGS.md`, ETABS-DOĞRUDAN okuma; tezin EDB'si). IA onayı yok; kodlama ve kampanya başlamadı (yalnız tezin EDB kopyalarında salt okuma ETABS: V0a–V0d). Program/DLL/katalog/fiyat değişmedi. Hiçbir sayı makale bulgusu değildir.
**Onay kaydı (v0.4):** IA, 2026-11-22'de gerçek kullanıcı mesajlarıyla iki kez onay verdi: "kalan önerileri onaylıyorum" ve "ö3 hakem önerisini onaylıyorum". İkinci mesaj **açık onaydır** (kapsam yorumu gerekmez): `Review_Round_Ex3_D8_ic/dis` önerilerinin tamamı ONAYLANDI: D-8 (i) tam 3B DOF + etkin Wy, D-2 (ana seri N&C Tablo 1 × tributary; EDB vektörü duyarlılık), D-3 (rijit diyafram ana; diyaframsız ek materyal), D-9 (A), V2-a GetActiveDOF kapısı, §11.1 ön kayıt (duyarlılıklar, lif = 0 riski, çıkış kuralı), tez bulgusunun makalede olgusal yazımı, ST/IA'ya özel not. **Birim ağırlık ayrı kararla KAPANDI (IA 2026-11-22: "ağırlık 25 alınsın"): 25 kN/m³; EDB'deki 23,563 yalnız tez modeli notu/duyarlılık.** Onay kapsamına girmeyenler (§17 "hâlâ bekleyen"): lif tedarikçi fiyatı, BTO/ATO tek-boyut kararı, yazar adı/D1–D8, PCR-28, PCR-29a, PCR-27 (ertelenmiş EI ±%5 duyarlılığı). Önceki "onay bekler" etiketleri "ONAYLANDI (IA, 2026-11-22)" ile değiştirilmiştir. Kod yazımı/pilot hâlâ başlamadı (§18).
**v0.5 (2026-11-22, Claude Code fork, otomatik mod):** iç Critic (`Review_Round_Ex3_O123_ic.md`) ve dış hakemin (`_dis.md`) ortak kararları **ÇALIŞMA KARARI** olarak işlendi; her biri "İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir" etiketlidir (IA'nın kalıcı otomatik-mod talimatı; bu kararlar IA onayı yerine geçmez, IA geri alabilir). İşlenenler: O-1 rijitlik rejimi (kombinasyon başına tek model), O-2 rüzgâr uygulama noktası + tributary konvansiyonu, O-3 rijit uç bölgesi yok, ön kayıt [P] maddeleri (`EX3_CAMPAIGN_PREREG.md` v0.2), ACI 6.6.4.5.4 düzeltmesi (A58), ACI 25.2.1/25.2.2/25.2.3 alıntıları (A65-A67, DOĞRULANDI), g10 etkin d kuralı. **Kural dondurma tarihi hâlâ AÇIK.** Ayrıca WP-3/4/5 kodu `program_work/Ex3Model/` içinde yazıldı ve birim testleri geçti (§19; sonuç/kampanya yok). Önceki sürüm notu: v0.4 aşağıda.
**Yasaklar (Ö1/Ö2'den devam):** "optimum", "lif pahalı/ekonomik değil", "MaxFE yeterli", algoritma üstünlüğü, "benchmark", "ETABS lifli kirişi doğruladı", "ACI uyumlu", "bağımsız doğrulandı", "lifli ≥ lifsiz"; N&C sonuçları geçiş kapısı değildir. **Ö3'e özgü eklemeler (hakem):** "N&C optimumuna kıyasla ucuz/pahalı", "N&C yeniden üretildi", "N&C problemi bire bir çözüldü", "N&C hatalı/yetersiz", USD ↔ TL maliyet kıyası, "algoritma N&C'nin BBO'sundan üstün", "rüzgâr varsayımı sonucu etkilemez" (pilotta ölçülmeden); **v0.3 (hakem):** "tezin modeli hatalıdır / yanlıştır" (olgusal dil kullanılır), tezin Ö3 tasarım sonuçlarının raporlanması veya kıyası, "N&C ile aynı yük yolu" (DOĞRULANAMADI).
**Etiketler:** DOĞRULANDI / KISMEN / DOĞRULANAMADI / ÇIKARIM (kaynaktan veya elle hesaptan dolaylı) / KARAR (Claude yetkisi, IA'nın 2026-10-30 "S ile alacağın kararları onaylıyorum" yetkisi; gerekçeli, IA geri alabilir) / VARSAYIM.

---

## 0. Kaynak belge (kanıt; AGENTS kural 11)

Kaynak: Negrin, I. A. & Chagoyén, E. L. (2022). *Structures*, 38, 64–75 (`Sources/tez_sonuç tablo grafik/Referans örneklerin makaleleri/2022_referans örnek_3.pdf`, 2 919 438 bayt, SHA-256 76f7e35b15cfb7392b631c24b104fd7b704df3c56c78b086843a6591bc27747a [bu oturumda yeniden hesaplandı]; 12 sayfa; PDF 2 = basılı s.65). Metin `pdftotext -layout` ile çıkarıldı (tablo/şekil düzenini bozar; Tablo 2 ve Tablo 4 sütunları karışık). Şekil 1 metne dökülemedi.

| # | Parametre | Kaynakta yazan (≤ 25 kelime) | Sayfa | Durum |
|---|---|---|---|---|
| 0.1 | Sistem | "tri-dimensional skeletal RC structure (see Fig. 1a), conformed by elements with rectangular cross-sections" | 65 | DOĞRULANDI |
| 0.2 | Geometri | Şekil 1 okunmadı. **Tezin EDB'si (V0a, ETABS-DOĞRUDAN):** 27 düğüm, X = 0/6/12 m, Y = 0/5/10 m, Z = 0/3,5/7 m, 42 çerçeve. v0.1'deki "x 5 m, y 6 m" (THESIS_EXAMPLE_DATA görüntü okuması) EDB ile çelişir → **EDB eksen adlandırması esas: X 6 m, Y 5 m** (düzeltme). Çapraz kanıt: rüzgâr basıncı "at 7 m" = 2 × 3,5 m | 65 | KISMEN (EDB tez modeli; N&C Şekil 1 ile eksen adının aynı olduğu DOĞRULANAMADI; eksen adı yalnız kolon x/y etiketini ve rüzgâr cephe genişliğini etkiler) |
| 0.3 | Yükler (Tablo 1) | 4,80 / 5,43 kN/m² ölü (kat / çatı); 4,00 / 0,80 hareketli; rüzgâr "0.92 kN/m² 0-5 m", "1.01 kN/m² at 7 m" | 65 | KISMEN (Tablo 1 düzeni metin çıkarımında karışık). **Birim yorumu:** V0a + §3 |
| 0.4 | Kombinasyonlar (Denk. 1–4) | "1.2D + 1.6L; 1.2D + 0.8W; 1.2D + 1.4W + 0.5L; 0.9D + 1.4W" | 65 | DOĞRULANDI |
| 0.5 | Rüzgâr yönleri | "extreme wind loads in both 'x' and 'y' axis directions, thus there are six combinations involving these actions" | 65 | DOĞRULANDI (3 denklem × 2 eksen = 6; **± ayrımı kaynakta yok**: tez EDB'si yalnız + yönlü; ±W bizim ek kapsamımız, "N&C ile aynı kapsam" denmez) |
| 0.6 | Şartname | "ACI 318-14 Code and Cuban Standards requirements" | 66 | DOĞRULANDI (Küba standartları kullanılmaz) |
| 0.7 | Çatlamış rijitlik, ikinci mertebe | "reduction of elements' stiffness by cracking and second order analysis of structures, are included" | 65 | DOĞRULANDI (katsayı DOĞRULANAMADI; bizimki §5'te) |
| 0.8 | Malzeme | Tablo 2 notu "fy = 420 MPa, E = 220 GPa" | 66 | DOĞRULANDI (E = 220 GPa bizim modelde kullanılmaz; §2) |
| 0.9 | Değişkenler (Tablo 3) | B1,B2: h 300–600, b 200–400; B3,B4: h 250–500, b 200–400; C1–C3 x,y 250–500; fc' kiriş ve kolon 25–40; 5 cm kat | 66 | DOĞRULANDI |
| 0.10 | Değişken sayısı | "12 discrete variables with 784 million of possible solutions approximately" | 66 | DOĞRULANDI; hesap (§4): (7·5)·(6·5)·6⁶·4·4 = 783 820 800 ≈ 784 M |
| 0.11 | Kesit grupları | Tablo 9 dipnotu: "Interior and exterior beams of each group get the same cross section" | 68 | DOĞRULANDI (B1=B2 grup 1, B3=B4 grup 2) |
| 0.12 | Grup 1 = hangi yön | Tablo 4: B1 20×35, B3 20×30; Tablo 9 L/h = 17 → 6/0,35 = 17,1; 5/0,30 = 16,7. **EDB:** 12 kiriş 350×200 + 12 kiriş 300×200 (sayı doğrulandı); X 6 m / Y 5 m | 67–68 | ÇIKARIM: grup 1 (B1,B2 = 20×35) = 6 m kirişler (EDB'de global X yönündeki hatlar), grup 2 = 5 m kirişler; sağ-yön eşlemesi V0b'de kesit–çerçeve listesinden teyit |
| 0.13 | Kolon grupları | Tablo 9: "Interior (C1), Exterior (C2), Corner (C3)" | 68 | DOĞRULANDI (3 × 3 ağ: C1 1 + C2 4 + C3 4 = 9/kat → 2 + 8 + 8) |
| 0.14 | Servis kısıtları | "some constraints are deflections in beams or limit displacement at the top of the building" | 66 | KISMEN: **sınır değerleri yok** (DOĞRULANAMADI); üst kat ötelenmesi kaynakta **kısıt** → §5 g9 ve §12 kaynaktan sapma beyanı |
| 0.15 | Algoritma/bütçe | BBO; bütçe/tohum bu metinde yok | 67–68 | DOĞRULANAMADI (gerekmiyor) |
| 0.16 | Referans sonuç (bilgi) | Tablo 4: B1,B2 20×35; B3,B4 20×30; C1 25×35 (x×y); C2,C3 30×25; Tablo 8 maliyet 2 631,70 $. **Tablo 9, "Mo. cost" satırı (R = 0,72):** kiriş fc' **25 MPa**, kolon fc' **30 MPa** (v0.1'deki "Tablo 9 fc' 30" yalnız kolon içindi: düzeltme) | 67–68 | DOĞRULANDI (yalnız bilgi; USD ve SAP2000) |
| 0.17 | Birim fiyatlar (Tablo 2) | Kalıp 6,29 $/m²; beton 25/30/35/40 MPa: 49,05 / 52,27 / 55,04 / 68,99 $/m³; yerleştirme 9,40 $/m³; çelik (G-60): **0,42 $/kg** (v0.1 §6'daki "3,03 $/kg" yanlıştı) | 66 | ÇIKARIM (Tablo 2 sütunları pdftotext'te karışık; çelik 0,42'nin dayanağı: Tablo 9 "R = ratio between the costs of 100 kg of steel to 1 m³ of concrete" ve 100·0,42/(49,05 + 9,40) = 0,7186 ≈ 0,72; 3,03 ile 5,18 çıkar) |

**Tezle çelişki (THESIS_EXAMPLE_DATA, tez s.47–48):** (i) kaynak "Tapao vd. 2017" → **Negrin & Chagoyén (2022)**; (ii) kat yüksekliği 3,3 m → **3,5 m** (EDB doğruladı); (iii) tez grupları "B1,B3 orta; B2,B4 kenar" (4 kiriş kesiti), N&C'de B1=B2, B3=B4 (2 kesit) → **KARAR D-1: N&C**; (iv) tez kiriş aralığı (b 200–600 / h 250–600), N&C Tablo 3 farklı → **N&C aralığı esas**; (v) tezin EDB'sindeki kolonlar (2 adet 250×250, 16 adet 250×300) N&C Tablo 4 kolonlarından (C1 25×35, C2/C3 30×25) farklıdır: EDB **tezin kendi tasarımıdır**, N&C Tablo 4 değil.

---

## 1. Geometri ve grup yapısı

- 2 kat, kat yüksekliği 3,5 m (7,0 m); X yönünde 2 açıklık × 6 m (12 m), Y yönünde 2 açıklık × 5 m (10 m) [EDB, ETABS-DOĞRUDAN]; 3 × 3 = 9 kolon/kat.
- **Eleman sayısı 42** = 18 kolon + 24 kiriş (2 kat × 12) [EDB: 42 çerçeve, DOĞRULANDI].
- **Gruplar (KARAR D-1, N&C esas):** kiriş grup 1 = 6 m hatlar (X yönü, 12 eleman; B1 orta hat + B2 kenar hatlar), grup 2 = 5 m hatlar (12 eleman; B3, B4); C1 (2 adet), C2 (8), C3 (8); iki katta aynı grup.
- Mesnet: temel seviyesinde ankastre (VARSAYIM; N&C bildirmiyor; hakem: makul, duyarlılığı sınırlı, tek cümle beyan). EDB mesnet tipini V0b okur.
- **Döşeme:** EDB'de **alan nesnesi 0** (V0a). Yük yolu kiriş çizgisel yüküdür. Final ETABS modeli de **kiriş çizgisel yükü** kullanır (dış hakem önerisi: yük yolu belirsizliğini kaldırır; FEM ↔ ETABS aynı); alan yükü + membran döşeme varyantı ek materyal kontrolü olabilir (KARAR D-3).
- **Eksen/yönelim belgesi** (`Ex3_AXES.md`, iş 4): kolon "x" boyutu = global X'e paralel boyut; kiriş h düşey; eksen adı N&C Şekil 1 ile eşleşmesi DOĞRULANAMADI (V0b).

## 2. Malzeme

- Beton: fc' 25/30/35/40 MPa (Tablo 3); Ec = 4700√fc' (ACI 19.2.2.1; Ö2 ile aynı). Birim ağırlık **25 kN/m³ (KARAR, IA 2026-11-22: "ağırlık 25 alınsın"; EDB 23,563 yalnız tez modeli notu/duyarlılık)** (EDB'nin D "öz ağırlık çarpanı 1,00" hangi birim ağırlığı kullandığını V0b okur).
- Donatı: fy = 420 MPa (B420C eşdeğeri), Es = 200 GPa (N&C'nin 220 GPa'ı kullanılmaz; sapma makalede beyan).
- Çelik lif (lifli senaryo): yalnız kirişlerde; `FibreTable` (C30/C40; 4D 20–40, 5D 25–35 kg/m³; gizli tedarikçi verisi, ad paylaşılmaz); fR karakteristik/ortalama statüsü DOĞRULANAMADI (Ö2 §5.2 beyanı).

## 3. Yükler — V0a ile kapatılan yük yorumu (R1 / Z-1)

**V0a bulgusu (ETABS-DOĞRUDAN okuma; tezin EDB'si; ham: `04_Results/ex3/v0a/console.txt`):** Dead kiriş yayılı yükü 12,00 ve 13,58 kN/m = 4,80 × 2,5 ve 5,43 × 2,5 → Tablo 1 **alan yükü × 2,5 m (tek taraflı tributary)** çizgisel yüke çevrilmiş; Live 10,00 ve 2,00 kN/m = 4,00 × 2,5 ve 0,80 × 2,5; Dead desenin öz ağırlık çarpanı **1,00** (kiriş/kolon öz ağırlığı ayrıca modelden); Alan nesnesi 0; rüzgâr: Wx, wy kiriş yayılı yükü (2,30/4,60 ve 2,76/5,52 kN/m = basınç × 2,5 m ve × 5 m) + düğüm yükleri (Wx 2,53, 5,05; wy 3,03, 6,03 kN); desen tipleri Dead/Live/Wind; kombinasyonlar N&C Denk. 1–4 (yalnız +W).

| Yük | Değer (Tablo 1) | Yorum |
|---|---|---|
| D kat / çatı | 4,80 / 5,43 kN/m² | **kiriş çizgisel: 12,00 / 13,58 kN/m** (alan × 2,5 m, tez yorumu; D öz ağırlık ayrıca) |
| L kat / çatı | 4,00 / 0,80 kN/m² | 10,00 / 2,00 kN/m; ACI 6.4 desenleri (§5, D-4) |
| W | 0,92 (0–5 m), 1,01 (7 m) kN/m² | EDB rüzgâr desenleri (birincil, §3.1) |

**V0d DÜZELTMESİ (2026-11-22; `04_Results/ex3/v0d/V0D_FINDINGS.md`; ETABS-DOĞRUDAN):** yukarıdaki "alan × 2,5 m çizgisel yük" yorumu **yanlıştı**. `GetLoadDistributed`: 12,00 / 13,58 ve 10,00 / 2,00 kN/m, tüm 24 kirişte (X ve Y) **trapez (6 m) ve üçgen (5 m) yükün tepe ordinatıdır** (q × 2,5 m; iki yönlü 45° paylaşımı), düzgün yük değil. Her kiriş **yalnız bir panelin** payını taşır; orta hat kirişleri (X: y = 5; Y: x = 6) kenar kirişlerle aynı tek taraflı yükü taşır (ikinci panel yok). Toplam: Live 432,00 kN = ETABS taban FZ (576,00 kN alan korunumunun **%75,0**'ı); Dead levha payı 915,24 kN (1 227,6 kN'un %74,6'sı; Dead FZ 1 218,15 = 915,24 + öz ağırlık 302,91). Anomali: çatı Dead ordinatı yalnız çerçeve 11'de 12,000 (diğerleri 13,575). Birim ağırlık C30/C40 = 23,563 kN/m³ (B-2). **Aşağıdaki "Okuma B" satırı tez modelinin betimi değildir** (tez modeli = Okuma A geometrisi, orta kirişlerde tek taraf); üç okuma tablosu yalnız talep/kapasite ölçek bilgisidir. İç/dış hakemin "yük yalnız X kirişlerinde (36 m)" mekanizması çürütüldü (432 = X + Y yüklerinin toplamı, sayı tesadüfen aynı).

**Geri hesap ve yük okumalarının karşılaştırması (hakem R1; elle hesap, ÇIKARIM):** 6 m iç kiriş, 2 eş açıklık, kat düzeyi, N&C Denk. 1 (1,2D + 1,6L), moment wL²/8 (kolon yarı-ankastrelik ve moment yeniden dağılımı yok sayılır):

| Okuma | w_u (kN/m) | Mdest (kN·m) | N&C Tablo 4 B1 kesitinin (20×35, üst 4Ø22, fc' 25, d ≈ 300 mm) kapasitesine oran |
|---|---|---|---|
| A: alan yükü, iki yönlü trapez, iki taraf (≈ 3,84 q) | 48,8 | 219,6 | 1,7 (φ = 0,9: 129 kN·m) … 2,3 (φ = 0,658: 94 kN·m) |
| **B: tez/EDB (alan × 2,5 m çizgisel)** | **32,5** | **146,2** | **1,13 … 1,55** |
| C: Tablo 1 değerleri doğrudan kN/m | 14,3 | 64,2 | 0,50 … 0,68 |

(Kesit: As = 1 521 mm², a = 150 mm, Mn = 143,6 kN·m, εt = 0,0021 → φ = 0,658; φMn = 94,4 kN·m; φ = 0,9 varsayımıyla 129,2 kN·m.) Yorum (sınırlı): B okuması, N&C Tablo 4 kesitine en yakın talep/kapasite oranını verir (1,13–1,55; süreklilik ve moment yeniden dağılımı bu oranı düşürür), A okuması kesiti ≥ 1,7 kat aşırı yükler, C okuması ≈ yarı yüklenmiş bırakır. **Bu bir doğrulama değildir:** (i) N&C'nin kendi yük yolu DOĞRULANAMADI (Şekil 1 okunmadı); (ii) N&C Küba standardı ve SAP2000 ile tasarlamıştır; (iii) bu elle hesap B1'in ACI 9.3.3.1 (εt ≥ 0,004) koşulunu **sağlamadığını** gösterir (εt = 0,0021): N&C Tablo 4 tasarımı ACI altında uygun olmayabilir (bilgi). **Sınırlama (makalede):** "yük yolu, tezin ETABS modelinin yorumudur (alan yükü × 2,5 m); N&C ile aynı olduğu DOĞRUDAN doğrulanamadı". Sezgisel **kutu fizibilite testi** pilotun ilk sorusudur (§11).

**N&C Tablo 8 maliyetinden hacim/çelik geri hesabı (hakem R1; ÇIKARIM):** Tablo 4 + 7 + 9 değerleriyle (kiriş fc' 25, kolon fc' 30, 12 kiriş 6 m 20×35, 12 kiriş 5 m 20×30, kolon C1 2 × 25×35, C2/C3 16 × 30×25, H = 3,5 m):

| Kalem | Değer |
|---|---|
| Beton hacmi: kiriş 8,640 m³; kolon 4,8125 m³ | beton + yerleştirme maliyeti: kiriş 505,0 $ + kolon 296,8 $ = **801,8 $** |
| Boyuna donatı (Tablo 7 ρ, brüt kesit, tam boy varsayımı) | ≈ 2 825 kg → 0,42 $/kg ile ≈ 1 186 $ (etriye hariç, +%5–9) |
| Kalıp: kiriş (b + 2h)·L 112,8 m²; yalnız kiriş yanları 86,4 m²; kolon 70,0 m² | 6,29 $/m² |

| Kalıp kuralı | Toplam (etriyesiz) | N&C 2 631,70 $'a göre |
|---|---|---|
| kiriş (b + 2h) + kolon | 3 138 $ | +%19 |
| yalnız kiriş (b + 2h) | 2 698 $ | +%2,5 |
| yalnız kiriş yanları | 2 532 $ | −%3,8 |

**Sonuç: geri hesap benzersiz değil (DOĞRULANAMADI).** Kalıp ve donatı sonlandırma kuralı kaynakta yok; Tablo 2 kolon kalıbını da listeler (o zaman toplam +%19 fazla). Tablo 8'i ±%4 içinde veren kurallar vardır (kolon kalıbı hariç) ama bu, kuralın N&C'nin kuralı olduğunu göstermez. Maliyet kıyası yasaktır (§12). Öğrenilen: çelik 0,42 $/kg (R = 0,72 aritmetiği), Tablo 9 kiriş fc' = 25 MPa.

### 3.1 Rüzgâr (D-2; Z-3)
- **Birincil:** EDB rüzgâr desen yükleri (kiriş yayılı + düğüm), V0b'de **öğe düzeyinde** okunur (çerçeve adı, konum, değer; toplam kat kesmesi ve taban kesmesi hesaplanır; V0a yalnız özet sayıları verdi). **Yedek:** EDB okunamazsa spec kuralı: p × kat yüksekliği payı (1. kat 3,5 m; çatı 1,75 m) × rüzgâra dik cephe genişliği. EDB eksenleriyle (X = 12 m, Y = 10 m): +X rüzgârında cephe = Y uzunluğu 10 m: F₁ₓ = 0,92·3,5·10 = 32,20 kN, F₂ₓ = 1,01·1,75·10 = 17,68 kN; +Y rüzgârında cephe 12 m: F₁ᵧ = 38,64 kN, F₂ᵧ = 21,21 kN (v0.1'deki x/y cephe genişlikleri geometri düzeltmesiyle yer değiştirdi).
- **ONAYLANDI (IA, 2026-11-22; v0.4) — D-2:** ana seri = N&C Tablo 1 basınçları × tributary kat kuvveti (aşağıdaki "Yedek" kural, her iki eksen, +W; elle: Wx 32,20 + 17,68 = 49,88 kN; Wy 38,64 + 21,21 = 59,85 kN); EDB vektörü (Wx 56,10; Wy 67,29 kN) **duyarlılık noktasıdır** (+%12,5 farkla %5 eşiği V0c ile aşıldı; Wy EDB'de etkisiz). Değişiklik kampanya/pilot/kural dondurma **öncesi**, sonuç görülmeden, tarihli ve gerekçeli; post-hoc değildir (§16). Onay verildiği için aşağıdaki v0.2 ön kaydı ("ana seri = EDB") **geçersizdir** (yalnız tarihsel kayıt).
- **Ön kayıt (v0.2; GEÇERSİZ, v0.4 ile ana seri tributary; tarihsel kayıt):** **ana seri = EDB desenleri** (V0b'de okunduktan sonra), EDB ile spec kuralı kat kesmesi farkı ne olursa olsun. Fark %5'i aşarsa spec kuralı bir duyarlılık noktası olarak ek materyale girer (hangisinin ana seri olduğu bu cümleyle şimdi sabitlenmiştir). EDB okunamazsa yedek kural ana seridir ve bu "KURAL-YEDEK" etiketli yazılır.
- **Duyarlılık (ek materyal, tek tablo):** W × {0,5; 1,0; 1,5} ve "net basınç" (rüzgâr + emme) varyantı (emme oranı VARSAYIM, ASCE/ACI değil; kuvveti ~1,3–1,6 kat artırır); sınırlayıcı kısıtın veya optimumun değişip değişmediği raporlanır; ±W ek kapsam (tek tablo).
- **Uygulama noktası (O-2; KARAR, İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir):** kat kuvvetleri rüzgâr yüzündeki kolon düğümlerine cephe boyunca tributary payla (%25/%50/%25) uygulanır; rijit diyaframda kuvvet **bileşkesinin konumu** (simetrik plan: merkez) kolon ve kiriş kuvvetlerini belirler, dağılımın kendisi belirlemez; bu, WP-5 birim testinde sınanmıştır (diyafram merkezine tek yük karşılaştırması, kuvvet farkı ≤ %0,1; sonuç §19 T4: fark 0,0). Aynı yük vektörü FEM = ETABS (V2-a kapısı). **Tributary konvansiyonu:** kat-1 düğümü 1,75-5,25 m, çatı 5,25-7,0 m yüksekliğini toplar; 0-1,75 m'nin yükü doğrudan mesnede gider ve Σ düğüm kuvvetine dahil değildir; N&C Tablo 1'in 0,92 kN/m² basıncı (0-5 m için verilmiştir) kat-1 payına 5,25 m'ye kadar uygulanır (0,25 m fark; etkisi ölçülmedi). Makalede 'rüzgâr taban kesmesi' yerine **'düğüm kat kuvvetleri toplamı (49,88 / 59,85 kN)'** yazılır. Kolon üzerindeki kat arası yerel rüzgâr eğilmesi modellenmez; dış merkezlik (ASCE 7 tipi %75/%25) yok, burulma sınırlaması makalede tek cümle.
- **Pilot raporu:** rüzgârlı kombinasyonların hangi eleman için bağlayıcı olduğu (kolon ve kiriş **ayrı** bayraklar). **[2026-11-22 DÜZELTME] 'Büyük olasılık pasif' beklentisi ÖLÇÜMLE ÇÜRÜTÜLDÜ:** [ÖN] üç sabit tasarımda kolon için rüzgâr bağlayıcı (big tasarım: DC_wind 0,84 > DC_grav 0,68); kirişte gravite deseni bağlayıcı. Bu nedenle O-1 rejim duyarlılığı kural dondurmadan ÖNCE ölçüldü (`04_Results/ex3/code_fixes.md` §D-1); beklenti makalede yazılamaz.
- **Öz ağırlık:** D'nin döşeme + kaplama içerdiği VARSAYIM (EDB: D öz ağırlık çarpanı 1,00, yani kiriş/kolon öz ağırlığı modelden ayrıca gelir). Duyarlılık: D ± %10 ve beton birim ağırlığı (ek materyal).

## 4. Kesit havuzu / tasarım değişkenleri

12 ayrık değişken (N&C Tablo 3, D-1):

| # | Değişken | Aralık |
|---|---|---|
| x1, x2 | kiriş grup 1 (6 m) h, b | h 300–600 (50), b 200–400 (50) |
| x3, x4 | kiriş grup 2 (5 m) h, b | h 250–500 (50), b 200–400 (50) |
| x5–x10 | C1, C2, C3: x ve y | 250–500 (50) |
| x11 | fc' kiriş | N&C 25–40; **ana seri {30, 40}** (lif verisi C30/C40; D-5) |
| x12 | fc' kolon | 25–40 (4 değer), **lifli ve lifsiz senaryoda aynı** (kolonda lif yok) |

**Havuz büyüklükleri (hesap; Z-2):**
- **N&C kutusu (lifsiz, kiriş fc' 25–40):** 35·30·6⁶·4·4 = **783 820 800** (≈ 784 M, kaynakla uyumlu).
- **Ana seri lifsiz (kiriş fc' {30, 40}):** 35·30·6⁶·2·4 = **391 910 400** (N&C'nin yarısı).
- **Ana seri lifli:** lifsiz havuz × lif seçenekleri (grup başına tip × doz; her iki kiriş grubu bağımsız): C30'da 9 (0 + 4D: 5 + 5D: 3), C40'ta 8 (4D 20–35: 4; 5D 3; 0 → 8) seçenek varsayımıyla üst sınır 35·30·6⁶·4·(9² + 8²) = 2,84 × 10¹⁰ idi (**ESKİ, kodla uyuşmuyordu**). **[2026-11-22 KOD DÜZELTMESİ, C-13]** Kodlama: grup başına 2 tip × 6 doz indeksi = 12 kodlanan seçenek (doz indeksi 0 iken tip anlamsız = kopya); ayrık seçenek = 1 + 2·5 = 11 (kopyalar çıkınca); `Ex2Problem.RepairDose` ızgara eşlemesi bazı dozları aynı değere çevirdiği için (ör. 5D: indeks 1 ve 2 → 25 kg/m³) gerçek ayrık sayı daha da küçüktür (ölçüm: `fibre_dose_scan.md`). Lifli havuz üst sınırı (kodlanan): lifsiz 391 910 400 × 144 = **5,64 × 10¹⁰**; kopyasız (11²): **4,74 × 10¹⁰**; Doz-eşleme sonrası ayrık sayı kod çıktısıyla pilotta yazılır (`Ex3Problem.FibrePoolSizeDistinct/Coded`; birim testle sınandı).
- Makalede "N&C ile aynı 784 M havuz" denmez; her senaryonun havuzu bu tabloyla yazılır; lifsiz tam kutu (kiriş fc' 25–40, 783,8 M) **ek kol** (ek materyal; N&C ile bağlam kıyası bu kolla yapılır, daraltılmış kolla değil).
- Donatı (çap, adet) tasarımdan **türetilir** (Ö1/Ö2 yöntemi). Ön tasarım (FSD/warm-start) bu örnekte **yok** (Ö1'den farkı makalede beyan).
- **Lif tasarım uzayı:** Ö2 §8 ile aynı yapı (tip × doz; Q17 kuralı; fR ızgarası; fR × 0,8 ve MC2010-yerel duyarlılığı); kiriş fc' yalnız 30/40.

## 5. Kısıtlar ve kod hükümleri (ACI 318-14; deprem yok)

Rejim: rüzgâr + yerçekimi; **ACI Bölüm 18 uygulanmaz** (Ö2 [K f] ile aynı); TBDY yok. Kombinasyonlar **N&C Denk. 1–4** (D-6). N&C'nin 1,4W/0,8W ve 0,5L katsayıları ACI 318-14 Tablo 5.3.1'de bu biçimde yoktur (ACI: W = 1,0; 0,9D + 1,0W; L katsayısı 0,5 / 1,0 farkı) → "ACI uyumlu" denmez; ACI varyantı (W = 1,0; 0,5L farkı dahil) ek materyal duyarlılığı.

| # | Kısıt | Madde | Ö2'den taşıma / yenilik |
|---|---|---|---|
| g1 | Kolon **iki eksenli** P-M D/C ≤ 1 (radyal; `AciColumn.BiaxialDcr`), δns; ötelenmeli katta δs | ACI 22.4, 6.6.4.5, 6.6.4.6 | Ö2 tek eksen; **iki eksen** (açıklıklar farklı). **Min. moment** M2,min = Pu (15,24 + 0,03h) mm **her eksende ayrı** (ACI 318M-14 6.6.4.5.4: "about each axis separately", `CODE_PROVISIONS_EVIDENCE.md` A58 DOĞRULANDI; kodun sabiti 15,24 mm = 0,6 in dönüşümü, ACI 318M 15 mm, fark 0,24 mm muhafazakâr; Ö2 PCR-1 ile aynı). 'Eksenlerde aynı anda uygulanmaz' cümlesi A58'de bulunmadığından **çıkarıldı** (davranış: kod her eksen için ayrı değerlendirir; birim testle sınandı §19) [İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir]. **Çekme dalı** (0,9D + 1,4W): P-M eğrisi çekme kolu −As·fy'ye kadar; kodda var mı **kod incelemesi (iş 0)**; yoksa eklenir ve birim testle sınanır |
| g2 | Kolon ρ 1–4 % | 10.6.1.1 | aynen |
| g3 | Kiriş As ≥ As,min; εt ≥ 0,004 | 9.6.1.2, 9.3.3.1 | aynen |
| g4 | Kiriş kesme (lifli: Q17 ΔVF; Av,min tüm kirişlerde) | 22.5, 9.6.3.3 | Ö2 §5.2 aynen; **eksenel çekme AF** FEM'de kiriş eksenel kuvvetinden (§5.1) |
| g5 | Sehim ℓ/480 (ξ·δD + δL), ACI 6.4 desenli L (§5.2), **Ie zarfı** (§5.3) | Tablo 24.2.2, 24.2.3.5 | Ö2 kampanya-4 kuralı **baştan**; tanım **B (Ö2 ile aynı)**: uç dönmeleri Timoshenko FEM'den, açıklık-içi kesme terimi yok (**'kesme deformasyonsuz' değil**); B ile Euler sanal-iş integrali arasındaki fark birim testle ölçüldü (BG1 %2,0; BG2 %3,0); kesme-dahil (A) raporda (Ö2 V3 §11) |
| g6 | M₂ ≤ 1,4 M₁ **her eksende ayrı** | 6.2.6 | aynen, iki eksen |
| g7 | Kat Q ≤ 1/3, **x ve y yönünde ayrı** | 6.6.4.6.2 | Q faktörlü kombinasyondan; rüzgâr kat kesmesi Vus küçük olduğundan Q ağırlıklı olarak yerçekimi asimetrisinden (desenler) gelir; beyan |
| g8 | Kiriş eğilme D/C ≤ 1 (desenli zarf, eksenel çekme) | 9.5.1, 22.2, 6.4 | Ö2 PCR-23/24/25 baştan |
| g9 | Rüzgâr yanal ötelenme (üst kat) | N&C: "limit displacement at the top" | **KARAR D-7 + ön kayıt:** §5.4 |
| g10 | Donatı sığması (kiriş b = 200 mm, kolon 250 mm) | ACI 25.2.1, 25.2.2, 25.2.3 (A65-A67, DOĞRULANDI) | Ö2'de yok (kod incelemesi) → **Ö3'e yeni kısıt** (§5.5); etkin d sıra ağırlık merkezinden (Ö2'den kasıtlı sapma, §12); Ö2'ye yansımaz (Ö2 donmuş) |

- **Kolon kapasite tasarımı (Bölüm 18) yok:** güçlü kolon, birleşim kesmesi, Mpr kesmesi, sarılma bölgesi uygulanmaz (beyan).
- **Rijitlik rejimi (O-1; KARAR, İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir; ACI Tablo 6.6.3.1.1(a) A26; ACI 6.6.3.1 giriş kapsamının birinci mertebe dayanım analizine uygulanıp uygulanmadığı kanıt dosyasında YOKTUR, bu nedenle ACI 'dayanak' olarak gösterilmez, rejim tasarım kararıdır):** her kombinasyon **TEK** modelde çözülür; rüzgâr içermeyen kombinasyonlar (Denk. 1 ve panel/kat-arası desenleri) **brüt** kesitli modelde (Ö2 ile aynı); rüzgâr içeren kombinasyonlar (Denk. 2-4) ve Q/δs **çatlamış** modelde (kolon 0,70 Ig, kiriş 0,35 Ig) D, SW, L ve W durumlarının tümüyle birlikte; **farklı rijitlik modellerinin sonuçları aynı kombinasyonda toplanmaz** (süperpozisyon yok; kodda `Combo3D.Gross` bayrağı; birim test T6). Servis ötelenmesi (g9 raporu) 1,4 × çatlamış I (≤ Ig; kolon 0,98, kiriş 0,49 Ig; ACI 6.6.3.2.2, `CODE_PROVISIONS_EVIDENCE.md` A28, **KISMEN**: Tablo (b) ara denklemleri okunmadı). Bilinen sınırlama (makalede beyan): Denk. 1 ile Denk. 2-4 arasında rejim kırılması vardır (aynı D için iki farklı moment alanı); Ö2'nin ETABS V2-a/V3 doğrulaması brüt/offsetsiz rejim içindi, rejim değiştiği için 'yöntem Ö2'de doğrulandı' denmez. **Basit alternatif (reddedilmedi; IA isterse seçilir):** tüm kombinasyonlar tek rejimde (hepsi çatlamış), tek ETABS modeli; ek materyal duyarlılığı ('tek rejim'). ETABS tarafı: iki model dosyası (G: değiştirici 1,0; W: 0,70/0,35), kombinasyonlar her modelde tanımlanır, D/C ve kuvvet kıyası kombinasyon başına kendi modelinde (V2-a). **Pilot ölçümü (kural değiştirmez, ek materyal):** aynı tasarımlar için (a) bu rejim, (b) tüm-brüt, (c) tüm-çatlamış ile W'li kombinasyonların en büyük D/C farkı. N&C'nin katsayısı DOĞRULANAMADI → fark makalede beyan; duyarlılık ±%5 EI ek materyal (PCR-27 türü, Ö2 §10.4 ile; ertelenmiş).
- **Rijit uç bölgesi (O-3; KARAR, İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir):** tanımlanmaz (Ö2 ile aynı; ETABS End Length Offset = 0; kodda `RigidEndZones = False`, offset 0, birim test T1); kiriş tasarım kesitleri Ö2'deki yüz momenti/kritik kesit kuralıyla (aynı Ö2 skaler fonksiyonları `BeamDesignGravity.RequiredFace/FaceDc`; birim test T13: tek sıralı yerleşimde aynı girişle aynı As ve D/C), kolon kesitleri düğüm merkezi kuvvetleriyle değerlendirilir. Rijit uç bölgeli varyant (`RigidEndZones = True`) ek materyal duyarlılığıdır; **yön ve büyüklük ölçülmeden 'muhafazakâr' ya da 'etkilemez' denmez** (genel beklenti: ötelenme/Q/sehim için muhafazakâr yönde; ölçülmedi: DOĞRULANAMADI).
- **Burulma (R2):** kiriş çizgisel yük kullanıldığından eşitlik burulması oluşmaz; uyumluluk burulması ACI 22.7.4.1 ile ihmal; ETABS'te burulma tasarımı kapalı; dış merkezlik yok → makalede açık beyan.
- **Bar yerleşimi (R2):** kolonda çevre dağılımı Ö1/Ö2'nin `PerimeterCounts` kuralı (nB, nH) ile **FEM ve ETABS'te aynı** (ETABS `SetRebarColumn` aynı sayılar; V2-a'da D/C kıyasının anlamlı olması için şart); kolon min. 4 bar.

### 5.1 Diyafram ve kiriş eksenel çekme (D-3; Z-4)
**ONAYLANDI (IA, 2026-11-22; v0.4) — D-3 ve D-8:** ana model **tam 3B (altı DOF etkin)** ve **rijit diyafram** (kat başına UX, UY, RZ bağlı; FEM = ETABS aynı işlem); kiriş çizgisel (trapez/üçgen) yük korunur (alan nesnesi yok); diyaframsız varyant ek materyal. Gerekçe: gerçek RC döşeme diyaframdır; diyaframsız 3B'de rüzgâr/Q yük yolu belirsizdir; tez EDB'sinin diyaframsızlığı artık uyum gerekçesi değildir (tez modeli 3B değildi, V0c–V0d). Kiriş eksenel çekmesi ≈ 0 beklenir (PCR-24 kodlu kalır). **V2-a kapısı:** ETABS `Analyze.GetActiveDOF` altısı **True** (FEM'de aynı; kayıtlı kanıt). Aşağıdaki V0b/v0.2 "diyaframsız ana model" önerisi **geri alınmıştır** (tarihsel kayıt; aşağıda korunur).

**V0b düzeltmesi (2026-11-21; `04_Results/ex3/v0b/V0B_FINDINGS.md`; ETABS-DOĞRUDAN OKUMA):** tezin EDB'sinde alan nesnesi yok ve **rijit diyafram atanmamış** (27 düğümün hepsi "FromShellObject"); mesnetler ankastre (Z = 0, 9 düğüm). Bu nedenle aşağıdaki "rijit diyaframda eksenel ≈ 0" beklentisi tez modeli için geçerli değildir: rüzgâr yüklerinde kirişlerde eksenel kuvvet **oluşabilir** ve PCR-24 etkin olabilir. **Karar önerisi (D-3 revize, hakem/IA onayı ister):** FEM ve ETABS ana modelde **diyaframsız** aynı işlemi yapar (tez modeliyle uyumlu); rijit diyaframlı varyant ek materyal duyarlılığıdır. N&C'nin SAP2000 modelinin diyafram kabulü DOĞRULANAMADI (yalnız tezin modeli okundu). **V0c (2026-11-22; `04_Results/ex3/v0b/V0B_FINDINGS.md` v0c bölümü; ETABS-DOĞRUDAN):** (i) 25×30 kolonlarda **250 mm X, 300 mm Y** (önceki "300 mm X" varsayımı yanlıştı; yerel 2 = X, yerel 3 = Y; I33 = 3,906e-4, I22 = 5,625e-4 m⁴); (ii) rüzgâr yükü yalnız kolon + çatı düğümlerinde (Wx x = 0 hattı, toplam 56,10 kN = ETABS taban kesmesi; Wy y = 0 hattı, toplam 67,29 kN); (iii) **aktif DOF = UX, UZ, RY (UY, RX, RZ kapalı)** → EDB 2B X–Z analizi; Wy etkisiz (ETABS FY = −19,32 kN ≠ 67,29 kN). Bu nedenle tez EDB'si ile FEM'in Wy kıyası yapılamaz; Wy için DOF/diyafram kararı IA'dadır (§13 D-2, D-3, D-8).

v0.1'deki "rüzgârda kirişlerde eksenel çekme beklenir" cümlesi **çıkarıldı**: rijit diyaframda kiriş eksenel kuvveti çoğunlukla ≈ 0'dır (iç Critic Z-4). Karar: PCR-24 formülü (Ms = Mu − Nt(d − h/2); As = As_b(Ms) + Nt/(0,9 fy)) **kodlanır** (FEM kiriş eksenel kuvvetini hesaplar), ama beklenti "≈ 0, diyafram işlemine bağlı". EDB'de diyafram atamasını V0b okur (`PointObj.GetDiaphragm`). **FEM ve ETABS aynı diyafram işlemini yapar** (V2-a kapısı). Pilot: kirişlerde azami Pt/(φ·fy·As) raporlanır; ≤ %2 ise "ihmal edilebilir" etiketi (eşik hakem önerisi, Ö1 ile ortak); aksi hâlde AF kuralı kampanyaya girer.

### 5.2 Desenli hareketli yük (D-4; Z-5)
- Her kiriş hattı 2 açıklık içerir; v0.1'deki "komşu açıklık çifti" deseni "tümü yüklü" ile aynıdır → **ayrı sayılmaz**. Hat başına anlamlı desen: {tümü, yalnız açıklık 1, yalnız açıklık 2}.
- **Hatları bağımsız desenlemek fiziksel olarak tutarsızdır** (iki yönlü panelden x ve y kirişlerine yük birlikte gelir). **Panel tabanlı kural:** her katta 2 × 2 = 4 panel; birim yük durumları Q_P(k, f) (panel k = 1..4, kat f = 1..2) = 8 durum; kombinasyonlar süperpozisyonla (Ö2 yöntemi): kat başına panel desenleri {tüm paneller; 2 dama deseni (A–D / B–C); tek panel (4); bitişik panel çifti: X sırası (2) + Y sırası (2)} = 11, diğer kat tüm yüklü (kirişler ve ilgili kolonlar için); kolonlar için ek: **kat-arası desen** (yalnız bir kat yüklü, diğer kat yüksüz) 2 durum; toplam ≈ 24 desen kombinasyonu (kodda tekrarsız **23**: tümü-tümü iki katta tekrar sayılmaz) × (Denk. 1 için 1,6L faktörü). **Denk. 3 (1,2D + 1,4W + 0,5L):** 0,5L tüm panellerde yüklü (VARSAYIM: patterning yalnız 1,6L'li Denk. 1'de; etkisi pilotta ölçülür, ihlal olursa duyarlılık).
- **L/D muafiyeti (hakem):** kat için 1,6L = 6,40 > 0,75·1,2D = 4,32 (muaf değil); çatı için 1,28 ≤ 4,89 (muafiyet koşulu sağlanır). **KARAR:** muhafazakâr, çatıda da desen uygulanır (muafiyetin formal geçerliliği ve madde numarası DOĞRULANAMADI → `CODE_PROVISIONS_EVIDENCE.md`'de Ö2'de kaydedilen biçimle taşınır; "çatı muaf olabilir" ek bilgi).
- **FE maliyeti:** 8 birim yük durumu + SW + G + 4 rüzgâr = ~14 birim çözüm + kombinasyon süperpozisyonu; FE başına süre pilotta ölçülür (zamanlama kararı için).

### 5.3 Servis kombinasyonları ve 3B Ie zarfı (Z-7)
- **Sehim:** 1,0D + 1,0L (servis; desenli) — dAfter = ξ·δD + δL (Ö2). **Ötelenme:** 1,0D + 1,0W (servis rüzgâr). N&C'nin servis kombinasyonları DOĞRULANAMADI → bu tanım **VARSAYIM** (ön kayıt; ek materyalde ACI Tablo 5.3.1 varyantıyla birlikte).
- **Ie zarfı (3B):** kiriş **grubu** (grup 1: 12 eleman; grup 2: 12 eleman) başına tek Ie/Ig = tüm D+L desen durumları üzerinde grup içi **en küçük** Ie (Ö2 PCR-26b); rüzgâr servis momentleri Ie'ye girmez (sehim gravite durumu). Orta nokta sehim eşlemesi: kiriş orta noktası, kolon kısalması ihmal, aynı diyafram işlemi.

### 5.4 Üst kat yanal ötelenme (D-7; Z-6) — kaynaktan sapma beyanı
N&C üst kat ötelenmesini kısıt olarak anar (s.66), sınırı vermez. **Kaynaktan bilinçli sapma:** ana kampanyada g9 **raporlanır, kısıt değildir**; bu sapma §12'de beyan edilir. **Ön kayıtlı rapor eşiği:** Δ_üst/H ≤ 1/500 (H = 7,0 m → 14 mm) servis rüzgârında (VARSAYIM, N&C değil). **Eskalasyon kuralı (kampanya öncesi sabit):** pilotta (veya V3 temsilci tasarımlarında) bu eşik **herhangi bir tasarımda** aşılırsa g9 **kampanya başlamadan önce** kısıt olur; kampanya başladıktan sonra değişmez (post-hoc zincirini önler). Beklenti: 2 kat, ~1 kN/m² → pasif (ölçülmeden iddia yok). mm ↔ m çift kontrol (AGENTS kural 4). **Servis rijitliği (O-1):** 1,0D + 1,0W, 1,4 × çatlamış I ≤ Ig (kolon 0,98, kiriş 0,49; A28 KISMEN); brüt/çatlamış arasındaki farkın eşik sonucuna etkisi pilotta ölçülür (ön kayıt: rapor değeri bu rijitlikle yazılır, hangi rijitliğin kullanıldığı her tabloda belirtilir).

### 5.5 Donatı sığması (g10; R2) — ACI 25.2.1/25.2.2/25.2.3 DOĞRULANDI (A65-A67, PDF 413 / basılı 411)
Kiriş: b = 200 mm, örtü 40 mm, etriye Ø10 → tek sıra için kullanılabilir genişlik b − 100 (b = 200: 100 mm); net aralık ≥ max(25 mm, db, 4/3·dagg) (25.2.1; dagg = 20 mm VARSAYIM → 26,7 mm): örn. 3Ø19 tek sırada 3·19 + 2·26,7 = 110 > 100 → **tek sıraya sığmaz**; sıralar arası net ≥ 25 mm (25.2.2); **en çok iki sıra** (bizim KARAR'ımız, ACI'den değil; `BarFit`: Ø12-Ø25 en küçük çaptan başlayıp önce tek sıra, sonra iki sıra aranır; sığmazsa g10 ihlali: As / (iki sıraya sığan en büyük As) − 1). **Etkin d (KARAR, İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir; Ö2'den kasıtlı sapma):** iki sıra gerektiğinde d, çubuk sıralarının **ağırlık merkezinden** hesaplanır (d = h − 60 − kayma, kayma = n2/n · (db + 25) mm; güvenli yön); Ö2 sabit d = h − 60 mm kullanmıştır (iki sıralı düzende kapasiteyi fazla tahmin ederdi). As ↔ d döngüsü tekrarlanarak çözülür (d yalnız azalır). Tek sıralı yerleşimde sonuç Ö2 ile birebir aynıdır (birim test T13). Kolon: net aralık ≥ max(40 mm, 1,5 db, 4/3 dagg) (25.2.3); `PerimeterCounts` düzeni ile bar merkezleri arası − db; sığmazsa ihlal (g10 kolon).

## 6. Maliyet

- Beton, kalıp (kiriş (b + 2h)·L; kolon 2(b + h)·L), boyuna donatı, etriye, lif: Ö2 §5.4 kurallarıyla.
- Birim fiyat: ÇŞİDB 2026 (`01_Literature/PRICES_2026.md`); lif 90 TL/kg ana; 0 TL/kg ve başa-baş eğrisi ek materyal (IA 2026-11-19 konumlandırması Ö3'e de uygulanır: 0 TL/kg ana metinde yok). **N&C birim fiyatları (Tablo 2, USD; çelik 0,42 $/kg, kalıp 6,29 $/m², beton 49,05–68,99 $/m³) kullanılmaz** (v0.1'deki "çelik 3,03 $/kg" düzeltildi).
- Maliyet = `Miktar × Birim fiyat` Excel formülleri (`04_Results/Maliyet_Metraj.xlsx`; AGENTS kural 2; V5).

## 7. Kaynak makalenin sonuçları (bilgi; geçiş kapısı değil)

N&C Tablo 4 tasarımı bizim modelde V2-b'de **"varsayımlar altında yeniden değerlendirme"** etiketiyle (D/C, gerekli donatı, sehim; hangi kısıt belirleyici) değerlendirilebilir; "kaynak hatalıdır" hükmü verilmez (Küba standardı + SAP2000 + E = 220 GPa farkı; elle hesap B1'in εt koşulunu aşmadığını gösterdi, §3). Kesit boyutu örüntüleri (kiriş h/L; C1 < C2 < C3 sırası) niteliksel kıyaslanır. N&C maliyeti (2 631,70 $) bizim TL maliyetiyle kıyaslanmaz; N&C'nin 2B satırları (Tablo 4 "(2D)") kullanılmaz (makalede belirtilir).

## 8. Lif tasarım uzayı

Ö2 §8 ile aynı (§4). Lif katkısı ETABS'te yok (V3 etiketi: ETABS-LİF-KATKISIZ). Ö3'te lifin yalnız kesme tarafında işleyeceği (kirişlerde gravite/sehim belirleyici; Av,min egemen) beklenir → **lif = 0'a yapışma olasılığı yüksek** (Ö1 Faz 3c: 173/180); §11'de raporlama zorunlu.

## 9. Program: yeni çözüm mü, Ex2Model uzantısı mı?

**Onaylı öneri (iç Critic: ONAY):** yeni ayrı çözüm `Ex3Model`. Gerekçe: Ex2Model 2B'ye özgüdür (`FrameSpec2D`, `RcFrameBuilder2D`, `Serviceability2D`) ve **donmuştur**; Ö1 yığını (`FemCore`, `RcCore`, `FemRcModel`) 3B + diyafram + kolon iki eksenli kapasite sağlar ama TBDY/RS/Mpr bağlıdır ve donmuştur. Koşul: ortak çekirdeğe dokunulmuyorsa regresyon gerekmez; kod kopyalanıyorsa "kopya sürüm + SHA" kaydı; Ex2 ikilileri salt-okunur.

| # | İş | Kaynak | Not |
|---|---|---|---|
| 0 | **Kod incelemesi:** `AciColumn` çekme dalı, e_min iki eksen, bar sığması (Ö2'de var mı), diyafram işlemi | Ö1/Ö2 kodu | v0.2 yeni (Z-8, R2) |
| 1 | `FrameSpec3D` (6/5 m, 3,5 m, 2×2 açıklık, grup eşlemesi) | Ö1 `FrameSpec` + Ö2 `FrameSpec2D` | yeni |
| 2 | `RcFrameBuilder3D` (kiriş çizgisel yük, panel birim desenleri, rüzgâr yükleri, diyafram) | Ö1 `RcFrameBuilder` | RS/modal çıkarılır |
| 3 | `RcCombos3D` (N&C Denk. 1–4; panel desen kombinasyonları; servis kombinasyonları) | Ö2 `RcCombos2D` | yeni |
| 4 | Kolon iki eksen: δns, δs, 6.2.6 ve Q her yönde; **eksen/yönelim belgesi `Ex3_AXES.md`** | `AciColumn.BiaxialDcr` + Ö2 `GravityDesign` | yeni (Z-8) |
| 5 | Kiriş: eğilme D/C (desen zarf, eksenel çekme), kesme (Q17), sehim ℓ/480 (3B Ie zarfı), sığma g10 | Ö2 `GravityDesign`, `Serviceability2D` | 3B'ye uyarlama |
| 6 | `Ex3Evaluator`, `Ex3Problem` (12 + lif değişkenleri; ceza F(1+T)²) | Ö2 `Ex2Evaluator/Problem` | yeni |
| 7 | `Ex3Runner` (`--evalonly`, günlük, SHA) | Ö2 `Ex2Runner` | yeni |
| 7b | **Birim testleri** (`Ex3Model.Tests`; elle doğrulanan: yük aktarımı, kat rüzgâr kuvveti, kombinasyon/desen sayısı, iki eksenli kolon D/C, maliyet kalemleri; kabul eşiği: tümü geçer) ve **regresyon/SHA kaydı** (Ex2 ikilileri bit-bit dokunulmadı; Ex3 kopya çekirdek SHA) | `Ex2Model.Tests` | v0.2 ayrı kalem (Z-10) |
| 8 | `EtabsEx3` (OAPI: model, rüzgâr, panel desenleri/kombinasyonlar, eşleme; V0b EDB öğe düzeyi okuma) | `EtabsEx2_V3` (`--thesis=`) | yeni |
| 8b | **V1/V2-a sayısal kontrol noktaları** (önceden yazılmış): yük toplamı = elle toplam; rüzgârda taban kesmesi; tek kolonun M-N-D/C; kiriş uç momentleri; yük vektörü eşitliği FEM = ETABS | Ö2 V1-b | v0.2 (Z-10) |
| 9 | **Kampanya ön kaydı** (§11; **pilottan önce**), V0–V5, pilot, zamanlama, kampanya, analiz | Ö2 süreci | — |
| 10 | **V5 Excel** (`Maliyet_Metraj.xlsx`, formüllü) ve **sonuç sonrası hakem turu** (iç + dış) | — | v0.2 (Z-10) |

**Süre (ÖNGÖRÜ, kanıtsız; pilotla güncellenir):** spec + hakem turu (bitti) ; V0b 0,5 gün; kod (iş 0–7b) ~1,5–2 hafta; V1/V2-a ETABS ~3–5 gün; pilot ve FE süresi ölçümü 1–2 gün; kampanya (toplam ≈ **1,8 M FE**: 3 yöntem × 2 senaryo × 30 koşu × 10 000 FE + rastgele taban; süre pilotta ölçülür); V3 + sonuç sonrası hakem + post-hoc düzeltme turu payı. **Gerçekçi aralık ~4–6 hafta** (2–3 hafta tahmini iyimserdi; hakem Z-10) **+ post-hoc düzeltme payı ayrı**; IA'ya iyimser sayı olarak sunulmaz.

## 10. Doğrulama planı (sıra: hakem önerisi)

**V0a (yapıldı, §3) → V0b → kod → birim testi + Ex2 regresyonu → V1 → V2-a → pilot/fizibilite → kampanya → V3 → V5 → hakem.** (V4 ötelenme V2-a içinde.)
- **V0b (ETABS okuma; kopya çalışma klasöründe; Sources salt-okunur):** rüzgâr desenlerinin **öğe düzeyi** okuması (toplam kat/taban kesmesi), diyafram ataması, mesnet tipi, malzeme E/birim ağırlık, kesit–çerçeve yön eşlemesi (0.12 teyidi), `sfrc/…EDBbest.EDB` ayrıca (lifli tezin tasarımı bilgi). Araç: `EtabsEx2_V3/bin/Release_p6 --thesis=` genişletilir (öğe listesi).
- **V1:** geometri/yönelim, reaksiyon toplamı = ΣD,L,W elle toplamı.
- **V2-a:** kuvvetler (FEM ↔ ETABS ≤ %0,1 statik), D/C (CD1 = 0, CD2 ≥ 0,95), kiriş As (0,98–1,10), kolon iki eksenli D/C, rüzgâr kat kesmesi/ötelenme; **kiriş yük aktarımı için ayrı tolerans** (çizgisel yük iki tarafta aynı olduğundan fark beklenmez; alan yükü varyantı ek kontrol); kolon donatı yerleşimi iki tarafta aynı.
- **V3:** Ö2 V3 etiketleri (PROGRAM / ETABS-DOĞRUDAN / ETABS-LİF-KATKISIZ / ETABS-EŞLEMELİ / UYGULAMA-BAĞIMSIZ); R8 ölçek/eşik testi; sehim bacağı (B/A/V tanımları); δns/Pc OAPI'den okunamaz → beyan.
- **V4:** üst kat ötelenmesi servis rüzgârında; mm ↔ m çift kontrol. **V5:** formüllü Excel; amaç ↔ Excel ≤ %0,5. **S2 (SFRC deney kıyası):** Ö1/Ö2 ile ortak açık iş.

## 11. Koşu protokolü ve kampanya (ön kayıt taslağı; pilottan önce IA'ya sunulur)

- **Yöntemler:** YAKO / BTO / ATO, 30 koşu, 10 000 FE tavan, lifsiz ve lifli; ABC kutusu yok (ön tasarım yok). BTO/ATO **tüm-boyut** (tek-boyut PCR-12 kullanılmaz; Ö1 Faz 3c). **Aynı bütçede rastgele arama tabanı** (cross-check, rakip değil). Mann–Whitney U + Holm. Düzleşme/"yeterli"/"optimum" iddiası yok.
- **Ö1 Faz 3c hakem kuralları (Z-9; aynen taşınır):** YAKO 20k/30k kontrol noktası (n = 10) ile BTO/ATO 10k (n = 30) **aynı panelde verilmez**; bütçe ifadesi "10 000 FE üst sınır; YAKO 20k/30k kontrol noktası"; lifli senaryoda **lif = 0 koşu oranı** raporlanır; 0 TL/kg ve fiyat/fR duyarlılığı (fiyat taraması 90 → 0 TL/kg, 5–6 nokta; başa-baş eğrisi; zorunlu-lif kolu doz ≥ alt sınır) ek materyal; "lif pahalı/ekonomik" ve "lifli ≥ lifsiz" yasak; kampanya sonrası kural eklenmez, kutu genişletme ancak yeni etiketli seri.
- **Pilot:** 100 FE (günlük + SHA + süre) + **fizibilite çıkış kriteri** (kutu içi tüm kısıtları sağlayan çözüm bulundu mu; kutu kenarına yapışma var mı; rüzgâr bağlayıcı mı; kiriş eksenel çekme oranı; üst kat ötelenme eşiği) → IA'ya tek sayfa → kampanya. Kutu tavanı/tabanı sıkışırsa raporlanır; post-hoc genişletme ayrı etiketli ek seri.
- **Ek kollar (ek materyal):** lifsiz tam kutu (kiriş fc' 25–40); W × {0,5; 1; 1,5} ve net basınç; D ± %10 / birim ağırlık; ACI Tablo 5.3.1 W = 1,0 varyantı; ±W; EI ± %5.
- **Ön kayıt belgesi** (`EX3_CAMPAIGN_PREREG.md`): hipotez/ölçütler (lif=0 oranı dahil), durma kuralları, kural dondurma tarihi → **pilottan önce yazılır** (iş 9).
- Post-hoc kural değişikliği Ö2 gibi etiketlenir.

### 11.1 Ön kayıt v0.4 (ONAYLANDI, IA 2026-11-22; tarihli, gerekçeli; `EX3_CAMPAIGN_PREREG.md` bundan türetilir, pilottan önce)
**Kesinleşme (2026-11-22):** aşağıdaki 6 madde, hiçbir Ö3 pilot/kampanya sonucu görülmeden, IA'nın "kalan önerileri onaylıyorum" sözüyle (üst "Onay kaydı") ön kayıt olarak sabitlenmiştir; gerekçe: hakem turu D-8 (iç KOŞULLU ONAY, dış KÜÇÜK-ORTA REVİZYON, aynı yönde) ve V0c–V0d ETABS-DOĞRUDAN bulguları. **Sonradan değişiklik:** yalnız kural dondurma tarihinden (pilot başlangıcı) önce ve tarihli; sonrası post-hoc etiketli. Kural dondurma tarihi: pilot başlangıcında bu satıra yazılır (şimdi: AÇIK). Birim ağırlık: 25 kN/m³ KARARLI (IA 2026-11-22), duyarlılık 23,563 §11.1 madde 2.
1. **Ana model (D-8, D-2, D-3, D-9 ONAYLI):** tam 3B (altı DOF), rijit diyafram, D-9 (A) yük yolu, N&C Tablo 1 × tributary rüzgâr (+W, her iki eksen), N&C Denk. 1–4; g9 raporlanır (eşik 14 mm; eskalasyon kuralı §5.4).
2. **Duyarlılıklar (ek materyal; ana seri değil):** W × {0,5; 1,0; 1,5}; EDB rüzgâr vektörü (Wx 56,10; Wy 67,29 kN); net basınç; D ± %10 ve birim ağırlık (25 ↔ 23,563 kN/m³); D-9 seçenek B (tek yönlü) ve tezin yük yolu (tek taraflı, %75); diyaframsız varyant; ACI Tablo 5.3.1 W = 1,0; ±W; EI ± %5; lifsiz tam kutu (kiriş fc' 25–40); fiyat taraması 90 → 0 TL/kg (5–6 nokta).
3. **Lif = 0 riski:** lifli senaryoda lif = 0 koşu oranı raporlanır (Ö1 Faz 3c: 173/180; Ö3'te gravite/sehim ve Av,min belirleyici olabilir); "lif ekonomik/pahalı" ve "lifli ≥ lifsiz" yasak; lif yalnız pozitifse (ve kaç koşuda) betimsel.
4. **Çıkış kuralı (şimdi yazıldı, post-hoc olmasın):** V0d + pilot sonrası (a) **kutu fizibilitesi yoksa** (kutu içi tüm kısıtları sağlayan çözüm bulunamıyorsa) veya (b) **toplam süre 6 haftayı aşıyorsa** (kod + V1/V2-a + pilot + kampanya, IA onayından itibaren; pilotla güncellenir) Ö3 makaleden **ek materyale** taşınır; post-hoc kutu genişletme yok (yalnız yeni, etiketli seri).
5. **Rol ve dil:** Ö3 makalede **ikincil** örnek ("3B yerçekimi + rüzgâr, deprem yok"); kaynaktan yalnız geometri, yük büyüklükleri, kesit aralığı, grup yapısı; sonuçlar yalnız bizim modelimizle; N&C ile sayısal kıyas ve tezin Ö3 tasarım sonuçlarının raporlanması/kıyası **yok**. Tez bulgusu (DOF kısıtı, orta kirişte tek taraflı yük) makalede **yalnız olgusal ve yöntem düzeyinde**: "model altı serbestlik derecesi etkin olacak biçimde kurulmuştur; sonuçlar yeniden hesaplanmıştır"; "tezin modeli hatalıdır" cümlesi makaleye yazılmaz. Tez (Turan, yıl) kaynak verinin türetildiği çalışma olarak atıf alır. Tezdeki sayıların başka yayında kullanılıp kullanılmadığı ST'ye sorulur; bulgu ST'ye ve IA'ya kanıtla özel iletilir (HANDOFF iç not).
6. **Kural dondurma:** pilottan önce; sonrasında kural eklenmez (Ö1 Faz 3c / Ö2 kuralı).
7. **[P] maddeleri (v0.5; İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir; ayrıntı `EX3_CAMPAIGN_PREREG.md` v0.2 §5-§6):** birincil ölçü = koşu başına en iyi uygun maliyet; uygun çözüm bulamayan koşu **+∞ (sağdan sansürlü)** sıralanır (medyan ve Mann-Whitney sıralarla; ortalama/Std yalnız uygun koşulardan, n yazılarak); Holm ailesi = 3 test (yöntem başına lifli-lifsiz); yönlü hipotez yok; lif = 0 koşularında bağlar raporlanır; süre sayacı başlangıcı **2026-11-22** (takvim, IA bekleme günleri düşülmez, ayrı raporlanır); günlük alanları önceden yazılı.

## 12. Makale yazımı: kapsam ve yapılamaz iddialar

Kaynak N&C 2022 (Tapao değil); kat yüksekliği 3,5 m; N&C yük yolu, rüzgâr ve kombinasyon varsayımları, Küba standardı/SAP2000/E = 220 GPa farkı beyan; **N&C problemi bire bir yeniden üretilmedi**; "N&C sonuçları yeniden üretildi" iddiası yok; N&C ile maliyet kıyası yok; N&C'nin 2B satırları kullanılmadı; tez ETABS dosyaları yalnız yük/grup/geometri teyidi için ve **tezin tasarımıdır, N&C Tablo 4 değil**; lif katkısı ETABS'te yok; ACI uygunluğu iddiası yok. **Kaynaktan sapmalar (beyan):** (i) üst kat ötelenmesi kaynakta kısıt, burada raporlanır (§5.4; eskalasyon kuralı); (ii) kiriş fc' ana seride {30, 40} (kaynak 25–40; ek kol); (iii) ±W ek kapsam; (iv) desenli yük ve ACI'ye özgü kısıtlar (sehim, εt, sığma) kaynakta yok; (v) ön tasarım ve ABC kutusu yok (Ö1'den fark); (vi) **kiriş etkin d iki sıralı düzende sıra ağırlık merkezinden hesaplanır; Ö2'de sabit d = h − 60 mm kullanıldı (Ö2'den kasıtlı sapma, Ö2 donmuş)**; (vii) rijitlik rejimi iki rejimli (§5, O-1); Ö2'nin doğrulaması bu rejimi kapsamaz; (viii) sway katta (Q > 0,05, x ve y ayrı) kolon momenti **M = M_ns + δs·M_s** (ACI 6.6.4.6.1): M_s = kombinasyondaki rüzgâr teriminin (WX/WY × kombinasyon çarpanı, çatlamış model) kolon uç momenti, M_ns = kalan; rüzgârsız (gravite) kombinasyonlarda M_s = 0 (desen asimetrisinin yol açtığı yanal etki büyütülmez, beyan); sway katta δns muafiyetsizdir (PCR-22). **Önceki kural (tüm moment × δs, ayrıca δns) 2026-11-22'de KALDIRILDI:** 'muhafazakâr zarf' iddiası kanıtsızdı (M_ns = 10, M_s = −10 için üst sınır değildir), δns ile çift büyütme g6 oranını şişiriyordu ve Ö2'den ayrışıyordu [iç C-1 / dış D-2 düzeltmesi]. **ACI 6.7 ikinci mertebe elastik (P-Δ) alternatifi değerlendirildi, SEÇİLMEDİ:** gerekçe (i) FemPDelta'nın 3B + rijit diyafram + 29 kombinasyonla çağrısı bu projede doğrulanmadı (DOĞRULANAMADI), kombinasyon başına yinelemeli çözüm FE süresini artırır (ölçülmedi); (ii) 6.7 sürekli yük için rijitlik azaltma kuralları (βdns) ek madde okuması gerektirir; (iii) büyütme yöntemi Ö2 ile aynı yapıdadır. ETABS eşlemesi (C-9): V2-a'da ETABS P-Δ'lı sway kombinasyonlarında δs = 1 alır → FEM `--swayrule 2` (δs kapalı, δns sway-kat kuralı) ile karşılaştırılır; ana kural (swayrule 0) V2-a'da yalnız Q ≤ 0,05 temsilcilerde ETABS ile birebir örtüşür, Q > 0,05 temsilciler etiketli. **Q = 0,05 eşiği kısıt yüzeyinde SÜREKSİZLİK üretir** (δs ve δns muafiyeti birlikte değişir); ACI'nin kendi eşiğidir; sıçrama büyüklüğü ve esik bandındaki FE oranı ölçülür/günlüğe yazılır (`04_Results/ex3/code_fixes.md`, günlük `sway_summary`) [IA'ya raporlanır, geri alınabilir]. (ix) g10 kiriş: iterasyon (≤ 6) sabit noktaya ulaşmazsa g10 ihlali sayılır (güvenli yön); bar ağırlık merkezi sabit 60 mm (Ø20 varsayımı; Ø12/Ø25'te gerçek 56/62,5 mm, d ±~2,5 mm); düğümde kiriş-kolon donatı geçişi/çakışması modellenmez (g10 iyimser olabilir); çubuk çapı en küçük çaptan başlayarak seçilir (çap maliyeti değiştirmez, d'yi değiştirir). (x) g5 sehim tanımı **B (Ö2 ile aynı)**: uç dönmeleri Timoshenko FEM'den, açıklık-içi kesme terimi yok; 'kesme deformasyonsuz' ifadesi TAM değildir; kirişin kendi uç düğümlerini birleştiren korda göre (kolon kısalması ve uç düşey ötelenme farkı dahil değil).

## 13. Açık kalemler

| # | Karar/boşluk | Durum |
|---|---|---|
| D-1 | Kiriş grupları N&C (12 değişken) | KARAR (kaynakla tutarlı; iç Critic ONAY) |
| D-2 | Rüzgâr | **ONAYLANDI (IA, 2026-11-22; v0.4):** ana seri = N&C Tablo 1 × tributary kat kuvveti (§3.1), EDB vektörü duyarlılık; v0.2 kaydı: KARAR: EDB birincil (V0b öğe düzeyi), yedek spec kuralı; ana seri ön kayıtlı = EDB; duyarlılık ek materyal. **V0c (2026-11-22) revize önerisi, onay bekler:** öğe/düğüm eşlemesi çıkarıldı (kolon + çatı düğümü; Wx 56,10 kN, Wy 67,29 kN); EDB'de UY/RX/RZ kapalı olduğundan **Wy etkisiz** (taban FY 19,32 kN) → Wy için EDB birincil kaynak olamaz; Wx EDB ile tutarlı |
| D-3 | Diyafram/döşeme | **ONAYLANDI (IA, 2026-11-22; v0.4):** ana model rijit diyafram (3B, altı DOF), diyaframsız varyant ek materyal (§5.1); v0.2 kaydı: KARAR (V0b ile revize, onay bekler; V0c: tez EDB'si aktif DOF yalnız UX/UZ/RY = X–Z düzlem analizi, Wy için 3B sorusu D-8'de açık): ETABS kiriş çizgisel yük; **diyafram yok** (tez EDB'si; V0b: 27 düğüm FromShellObject, alan nesnesi 0); FEM = ETABS aynı işlem; rijit diyafram varyantı ek materyal |
| D-4 | Desen | KARAR: panel tabanlı (§5.2) |
| D-5 | Kiriş fc' | KARAR: ana {30, 40}; lifsiz 25–40 ek kol; kolon fc' 25–40 her ikisinde |
| D-6 | W katsayıları | KARAR: N&C esas; ACI varyantı ek materyal |
| D-7 | Üst kat ötelenme | KARAR + ön kayıt (§5.4) |
| B-1 | Şekil 1 okunamadı | KISMEN: EDB geometrisi (V0a); kolon yönelimi V0c ile kesinleşti (250 mm X / 300 mm Y); hat adı (A/B/C) eşleşmesi DOĞRULANAMADI |
| B-2 | Mesnet, birim ağırlık, öz ağırlık | VARSAYIM + duyarlılık; EDB D öz ağırlık çarpanı 1,00 (V0a); **V0d:** EDB beton γ = 23,563 kN/m³ (C30/C40), spec varsayımı 25 kN/m³; **KARAR (IA 2026-11-22, "ağırlık 25 alınsın"): bizim modelde 25 kN/m³; 23,563 yalnız tez modeli notu ve duyarlılık**; çatı Dead çerçeve 11 anomalisi (12,000 ↔ 13,575) ST'ye sorulacak |
| B-3 | İki hakem turu | YAPILDI (§15); kod öncesi ikinci tur kampanya ön kaydında |
| B-4 | N&C Tablo 8 maliyet geri hesabı | YAPILDI, benzersiz değil (DOĞRULANAMADI; §3) |
| D-8 | Aktif DOF / Wy (V0c, V0d) | **ONAYLANDI (IA, 2026-11-22; v0.4): (i) tam 3B.** Hakem gerekçesi: seçenek (i) tam 3B DOF (altısı etkin) + Wy etkin; (ii) tez gibi X–Z **reddedildi** (iki hakem; kaynak 3B ve x–y rüzgâr, kısıtlı DOF bilinen kusur). V0d ile genişledi: kusur yerçekimini de etkiliyor (Y kirişleri ankastre, kolon M2 = 0,00; DOĞRULANDI). Tez EDB'si **validasyon aracı değildir**; FEM doğrulaması FEM ↔ yeni kurulacak ETABS modeli (V2-a). İsteğe bağlı: tezin X–Z hatları düzlem çerçeve olarak yeniden çözümü ek bağlam. Durum: KAPALI (karar verildi) |
| D-9 | Yerçekimi yük yolu (YENİ, V0d) | **ONAYLANDI (IA, 2026-11-22; v0.4): seçenek (A).** Hakem gerekçesi: (A) iki yönlü alan koruyan yük: 6 m kirişe trapez, 5 m kirişe üçgen, **orta hat kirişlerinde iki panel payı** (çift taraf); veya (B) tek yönlü (yük yalnız 6 m kirişlere). Hakem önerisi **A** (denge; tezin trapez/üçgen geometrisiyle aynı, fark: orta kirişlerde ikinci panel). Alan korunumu birim testi (Live 576,00 kN; Dead levha 1 227,6 kN). Beklenen risk: talep N&C B1 kesit kapasitesinin 1,7–2,3 katı (spec §3 elle) → kutu fizibilitesi pilotun ilk sorusu; post-hoc kutu genişletme yok. (B) ve tezin yük yolu (tek taraflı, %75) duyarlılık/ek materyal olabilir. Durum: KAPALI (A seçildi) |
| B-5 | ACI 6.4.3 / 6.6.4.5.4 madde alıntıları | 6.6.4.5.4: **A58 DOĞRULANDI** (v0.5 düzeltmesi); 6.4.3: A59 (DOĞRULANDI, metin katmanı); 25.2.1-25.2.3: **A65-A67 DOĞRULANDI** (v0.5) |
| O-1 | Çatlamış rijitlik rejimi | **KARAR (İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir)**: kombinasyon başına tek model (rüzgârsız brüt; rüzgârlı + Q/δs çatlamış 0,70/0,35); servis ötelenmesi 1,4 × çatlamış I ≤ Ig; ETABS iki model; basit alternatif 'tek rejim' ek materyal duyarlılığı (§5) |
| O-2 | Rüzgâr uygulama noktası | **KARAR (İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir)**: windward kolon düğümlerinde %25/50/25; bileşke konumu belirler; birim test (merkez tek yük ≤ %0,1: geçti); tributary konvansiyonu (§3.1) |
| O-3 | Rijit uç bölgesi | **KARAR (İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir)**: yok (Ö2 gibi); `RigidEndZones = True` ek materyal duyarlılığı (§5) |
| O-4 | g10 etkin d | **KARAR (İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir)**: sıra ağırlık merkezinden (güvenli yön); Ö2'den kasıtlı sapma (§5.5, §12) |

## 14. Hakem turu kaydı

İç Critic: `Review_Round_Ex3_spec_ic.md` — KOŞULLU ONAY (Z-1…Z-10). Dış hakem: `Review_Round_Ex3_spec_dis.md` — KÜÇÜK REVİZYON (R1–R3). İkisi 2026-11-21'de parent tarafından çalıştırıldı.

**D-8 turu (2026-11-22):** `Review_Round_Ex3_D8_ic.md` — KOŞULLU ONAY; `Review_Round_Ex3_D8_dis.md` — KÜÇÜK-ORTA REVİZYON (parent tarafından çalıştırıldı). İkisi aynı yönde: D-8 (i), D-2 ana seri tributary, D-3 rijit diyafram, D-9 (A), Ö3 ikincil. **IA onayı: 2026-11-22 (v0.4).**

## 15. Revizyon kaydı v0.1 → v0.2 (hakem maddesi → ne yapıldı)

| Madde | Ne yapıldı | Yer |
|---|---|---|
| iç Z-1 (Şekil 1/EDB; 3,5 m; 42; grup–yön) | V0a: EDB geometrisi (X 6 / Y 5 / Z 3,5; 42; 12+12 kiriş); v0.1 x/y yön hatası düzeltildi; grup–yön eşlemesi V0b'ye | §0.2, §0.12, §1 |
| iç Z-2 / dış 4.8 (havuz, kolon fc') | 783 820 800; 391 910 400; lifli üst sınır 2,84×10¹⁰; kolon fc' lifli/lifsiz aynı; "784 M aynı havuz" yasak | §4 |
| iç Z-3/3b (rüzgâr) | EDB birincil, yedek kural, ana seri ön kayıtlı, iki sınır duyarlılığı, uygulama noktası FEM = ETABS, pilot raporu; cephe genişlikleri EDB eksenine göre düzeltildi | §3.1 |
| iç Z-4 (diyafram, eksenel çekme) | "eksenel çekme beklenir" cümlesi çıkarıldı; PCR-24 kodlanır, beklenti ≈ 0, eşik %2, FEM = ETABS diyafram | §5.1 |
| iç Z-5 (desen) | 2 açıklık düzeltmesi, panel tabanlı kural, kolon kat-arası, 0,5L kararı, L/D muafiyeti | §5.2 |
| iç Z-6 (D-7 sapma) | kaynaktan sapma beyanı, ön kayıtlı eşik Δ/H ≤ 1/500, eskalasyon kuralı | §5.4, §12 |
| iç Z-7 (servis kombinasyonları, Ie 3B) | tanım ve grup başına Ie zarfı | §5.3 |
| iç Z-8 / dış R2 (3B kolon) | iki eksenli e_min (her eksen ayrı), çekme dalı, δs/Q iki yön, 6.2.6 iki eksen, yönelim belgesi, bar yerleşimi | §5 g1, g6, g7, §1 |
| iç Z-9 / dış R3 (Faz 3c kuralları, fiyat taraması, lif = 0, tam kutu, rastgele taban) | aynen taşındı; ek kollar; rastgele taban | §11 |
| iç Z-10 (iş kırılımı, süre) | iş 0, 7b, 8b, 10; ön kayıt pilottan önce; 4–6 hafta + post-hoc payı | §9 |
| dış R1 (yük yorumu, Tablo 8 geri hesabı, kutu fizibilitesi) | V0a EDB: alan × 2,5 m çizgisel; üç okuma kapasite karşılaştırması; Tablo 8 geri hesabı benzersiz değil; kutu fizibilitesi pilot çıkış kriteri | §3, §11 |
| dış R2 (kolon bar yerleşimi, burulma, sığma, çatlamış rijitlik) | `PerimeterCounts` FEM = ETABS; burulma beyanı; g10 yeni; 0,70/0,35 Ig | §5, §5.5 |
| dış R3 (§11 ek maddeler, yasak liste) | fiyat taraması, lif = 0 oranı, tam kutu, rastgele taban; yasaklara N&C maddeleri | §11, üst |
| iç öneri: N&C 2B satırları kullanılmaz | beyan | §7, §12 |
| iç öneri: ACI 0,5L farkı W varyantına | eklendi | §5 (giriş) |
| **Yeni (bu tur):** çelik 0,42 $/kg; Tablo 9 kiriş fc' = 25; EDB kolonları tezin tasarımı; N&C B1 εt = 0,0021 | düzeltme/bilgi | §0.16–0.17, §3 |

## 16. Revizyon kaydı v0.2 → v0.3 (2026-11-22; hakem maddesi → ne yapıldı)

| Madde | Ne yapıldı | Yer | Durum |
|---|---|---|---|
| iç+dış D-8 (i) tam 3B DOF + etkin Wy; tez EDB validasyon aracı değil | öneri olarak işlendi; V2-a kapısı "GetActiveDOF altısı True" | §5.1, §13 D-8 | İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler |
| iç+dış D-2 (ana seri N&C Tablo 1 × tributary; EDB duyarlılık; ön kayıt değişikliği dondurma öncesi) | öneri olarak işlendi; v0.2 "ana seri = EDB" kaydı IA kararına kadar yerinde (Wy için uygulanamaz) | §3.1, §13 D-2 | İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler |
| iç+dış D-3 (rijit diyafram ana; diyaframsız ek materyal; V0b "diyaframsız" önerisinin geri alınması) | öneri olarak işlendi | §5.1, §13 D-3 | İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler |
| iç+dış D-9 yeni (alan koruyan yük A/B) | yeni açık kalem; V0d ile düzeltildi (tez modeli trapez/üçgen, orta kirişte tek taraf) | §3 düzeltme notu, §13 D-9 | İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler |
| iç+dış iddia A (DOF yerçekimini de etkiler) | V0d: DOĞRULANDI | `04_Results/ex3/v0d/V0D_FINDINGS.md` §3 | kanıt (ETABS-DOĞRUDAN) |
| iç+dış iddia B (432 kN yalnız X kirişi yüküyle) | V0d: mekanizma çürütüldü (X trapez + Y üçgen), sayı doğru | V0D §1, §4 | kanıt |
| iç+dış iddia C (alan yükü ≈ %75) | V0d: DOĞRULANDI (Live %75,0; Dead levha %74,6); neden: orta kirişte tek taraf | V0D §2 | kanıt |
| V0d yeni bulgu: çatı Dead çerçeve 11 = 12,000 (diğerleri 13,575); EDB γ = 23,563 | B-2 ve §3 notuna eklendi; ST'ye sorulacak | §13 B-2 | açık |
| iç+dış çıkış kuralı (kutu fizibilitesi yok veya > 6 hafta → ek materyal) | ön kayıt taslağı madde 4 | §11.1 | İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler |
| iç+dış rol (ikincil örnek; tez sonuçları raporlanmaz; olgusal dil; ST atıfı) | ön kayıt taslağı madde 5; yasak listesi | üst, §11.1 | İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler |
| iç+dış ön kayıt (duyarlılıklar, lif = 0) | ön kayıt taslağı madde 2–3 | §11.1 | taslak |
| iç iş 5 (kat kuvveti birim testi 49,88 / 59,85 kN) | iş 7b'ye bağlandı (§3.1 rakamları) | §3.1, §9 iş 7b | kodlamada |
| B-5 (ACI 6.4.3, 6.6.4.5.4 A-satırları) | değişmedi | §13 | açık |

## 17. Revizyon kaydı v0.3 → v0.4 (2026-11-22) ve "hâlâ bekleyen" liste

**Onay işleme:** D-8 (i), D-2, D-3, D-9 (A), V2-a GetActiveDOF kapısı, §11.1 ön kayıt (6 madde), rol/dil kuralları = **ONAYLANDI (IA, 2026-11-22, kalan önerileri / ö3 hakem önerisini onaylıyorum); birim ağırlık 25 kN/m³ KARARLI (IA, ağırlık 25 alınsın)**. v0.2'nin "ana seri = EDB" ve "diyaframsız ana model" kayıtları geçersiz, tarihsel. Hiçbir sayı/pilot/kod değişmedi.

**KARARLI (hâlâ bekleyenlerden çıkarıldı):** beton birim ağırlığı 25 kN/m³ (IA 2026-11-22).

**Hâlâ bekleyen (onay kapsamı dışı):**
| # | Kalem | Durum / not |
|---|---|---|
| W-2 | Lif tedarikçi fiyatı | Tedarikçi yanıtı bekleniyor; yoksa ÇŞİDB 90 TL/kg + duyarlılık (mevcut karar; Ö3'te de 90 TL/kg ana) |
| W-3 | BTO/ATO tek-boyut kararı (IA "ATO kalsın" notu ↔ hakemler) | IA'da; Ö3 ön kaydı tüm-boyutla yazıldı (§11); tek-boyut kararı çıkarsa Ö3 etkilenmez, ek kol olur |
| W-4 | Yazar adı Tura/Turan; D1–D8 genel kararları | MEMORY'de "Seda Turan" kararı var; TASKS B listesi ayrıca izlenir |
| W-5 | PCR-28 (Ö1 kiriş kesmesi), PCR-29a (JT) | Ayrıca ele alınıyor; bu görevde dokunulmadı |
| W-6 | PCR-27 (EI ± %5 duyarlılığı, ertelenmiş) | Program değişikliği; Ö3'te yalnız ek materyal duyarlılığı olarak listede |
| W-7 | ST'ye sorular: çatı Dead çerçeve 11 anomalisi (12,000 ↔ 13,575); tezdeki Ö3 sayılarının başka yayında kullanımı | ST'ye iletilecek |
| W-8 | B-5: ACI 6.4.3 / 6.6.4.5.4 / 25.2.x madde alıntıları | **KAPANDI (v0.5)**: A58, A59, A65-A67 |
| W-9 | Kural dondurma tarihi (§11.1) ve `EX3_CAMPAIGN_PREREG.md` yazımı | prereg v0.2 yazıldı; **dondurma tarihi hâlâ AÇIK** (pilot başlangıcı) |

## 18. Sonraki somut adım: Ö3 iş paketi (WP) listesi ve kutu fizibilitesi planı (YALNIZ PLAN; uygulama başlamadı)

Sıra §10 ile uyumludur; "§9 iş" sütunu §9 iş numaralarına eşler. Program/DLL/katalog/fiyat bu planda değişmez; yeni kod ayrı çözümde (`Ex3Model`, §9).

| WP | İçerik | Girdi | Çıktı / kabul | §9 iş |
|---|---|---|---|---|
| WP-0 | `EX3_CAMPAIGN_PREREG.md` yazımı (§11.1; birim ağırlık 25 kN/m³), kural dondurma tarihi; pilot öncesi | v0.4 | tarihli belge; IA bilgilendirme | 9 |
| WP-1 | Kod incelemesi: `AciColumn` çekme dalı, e_min iki eksen, bar sığması, diyafram işlemi, Ö1 çekirdeğinin 3B'de yeniden kullanılabilirliği, birim ağırlığın kodda 25 olması | Ö1/Ö2 kodu | inceleme raporu (kopya mı, referans mı kararı) | 0 |
| WP-2 | `Ex3_AXES.md` (kolon x/y, kiriş h, hat adı; N&C Şekil 1 eşleşmesi DOĞRULANAMADI notu) | V0b/V0c | belge | 4 |
| WP-3 | `Ex3Model` iskeleti: `FrameSpec3D`, `RcFrameBuilder3D` (D-9 A trapez/üçgen + orta hatta iki panel, tributary rüzgâr, rijit diyafram, tam 3B DOF), `RcCombos3D` (Denk. 1–4, panel ve kat-arası desen kombinasyonları) | WP-1/2 | derlenir | 1–3 |
| WP-4 | Kolon iki eksen, kiriş (eğilme, kesme Q17, eksenel çekme, sehim, 3B Ie zarfı), g10 sığma; `Ex3Evaluator/Problem`, `Ex3Runner` | WP-3 | `--evalonly` çalışır | 4–7 |
| WP-5 | Birim testleri (`Ex3Model.Tests`): alan korunumu (Live 576,00 kN; Dead levha 1 227,6 kN), kat rüzgâr 49,88/59,85 kN, desen sayısı, iki eksenli kolon D/C, maliyet kalemleri; Ex2/Ö1 ikili SHA regresyonu | WP-4 | tümü geçer | 7b |
| WP-6 | ETABS kurucu `EtabsEx3`; V1 (geometri, reaksiyon toplamı), V2-a kapıları (GetActiveDOF altısı True, kuvvet ≤ %0,1, D/C, Av/As, kat kesmesi, yük vektörü FEM = ETABS) | WP-5, ETABS 22 | kapı tablosu | 8, 8b |
| WP-7 | Kutu fizibilitesi testi (aşağıda) | WP-5 (FEM yeterli; ETABS gerekmez) | fizibilite raporu | 9 |
| WP-8 | Pilot 100 FE + zamanlama (çıkış kriterleri §11.1 madde 4) → IA'ya tek sayfa | WP-7 | pilot raporu | 9 |
| WP-9 | Kampanya (3 yöntem × lifsiz/lifli × 30 × 10 000 FE + rastgele taban), ardından V3, V5 Excel, sonuç sonrası hakem turu | WP-8 + IA onayı | — | 9, 10 |

**WP durumu (v0.5, 2026-11-22):** WP-1 (kod incelemesi: `EX3_WP1_CODE_REVIEW.md`), WP-2 (`Ex3_AXES.md`), WP-3 (`Frame3D.vb`, `Combos3D.vb`), WP-4 (`Design3D.vb`, `Ex3Evaluator.vb`, `Ex3Problem.vb`, `program_work/Ex3Runner/`) ve WP-5 (`program_work/Ex3Model.Tests/`: 73 kontrol geçti, 0 başarısız) **FEM tarafında tamamlandı, ETABS'siz**; WP-6 (EtabsEx3, V1/V2-a) ve WP-7 (kutu fizibilitesi) **yapılmadı**; koşu/kampanya/pilot yok, hiçbir sayı makale bulgusu değildir.

**WP-7 Kutu fizibilitesi testi planı (FEM, ETABS'siz; kural dondurmadan önce yapılır, kural değiştirmez):**
1. Amaç: N&C kutusunda (lifsiz, kiriş fc' 25–40 ve ana seri {30, 40}; D-9 A yükü; N&C Denk. 1–4 + panel desenleri; g1–g10) kısıtları sağlayan çözüm var mı? Beklenen risk: talep ≈ 1,7–2,3 × N&C B1 kapasitesi (§3 elle), yani fizibilite sınırda olabilir.
2. Dört kesin nokta: (a) kutu tavanı (tüm kesitler üst sınır, fc' 40/40), (b) kutu tabanı (ceza ölçeği), (c) N&C Tablo 4 tasarımı (V2-b "varsayımlar altında yeniden değerlendirme", yalnız bilgi), (d) orta nokta; her biri için kısıt başına D/C ve baskın kısıt (g1/g8/g5/g4/g10).
3. Örnekleme: 2 000 rastgele nokta (sabit tohum; rastgele arama tabanı değil, yalnız fizibilite ölçümü), uygun çözüm oranı ve en ucuz uygun maliyet; ayrıca tavan noktasından kısıt-kısıt gevşetme (hangi kısıt kapatılırsa fizibilite doğuyor).
4. Karar kuralı (önceden): uygun çözüm bulunursa kutu korunur ve pilot başlar; tavanda dahi uygun çözüm yoksa §11.1 madde 4(a) çıkış kuralı işler (Ö3 ek materyale), post-hoc kutu genişletme yok; yalnız ayrı, etiketli seri. Kutu kenarına yapışma pilotta raporlanır.
5. Çıktı: `04_Results/ex3/feasibility/` (günlük, SHA, program sürümü); IA'ya tek sayfa. Hiçbir sayı makale bulgusu değildir.

## 19. Kod uygulaması ve birim testleri (WP-3/4/5; v0.5, 2026-11-22; ETABS kullanılmadı, sonuç/kampanya yok)

**Konum:** `03_Code_Execution/program_work/Ex3Model/` (`Frame3D.vb`: 3B model, D-9 (A) panel yükleri, rüzgâr, HX/HY; `Combos3D.vb`: Denk. 1-4, 23 + 6 kombinasyon, iki model (brüt/çatlamış), `Analysis3D`; `Design3D.vb`: g10 `BarFit`, kiriş eğilme/kesme, `Stability3D` (Q x/y, g9 raporu), `ColumnCheck3D` (iki eksenli D/C, e_min, δns, 6.2.6, bağlar), `Deflection3D` (g5 desenli, Ie zarfı); `Ex3Evaluator.vb`; `Ex3Problem.vb`), `program_work/Ex3Runner/` (`--evalonly`; koşu modu yazıldı ama çalıştırılmadı), `program_work/Ex3Model.Tests/`. Donmuş DLL'ler (`phase3_bin`, `ex2_campaign4_bin/Ex2Model.dll`) dosya referansıdır; SHA-256'ları değişmedi (`Ex3_DESIGN_NOTE.md` §4 ile aynı, bu oturumda yeniden hesaplandı). Ex2 `GravityDesign/Serviceability2D` mantığı kopya + uyarlama (3B); Ex2Model.dll skaler fonksiyonları çağrıldı.

**Birim testleri (derlendi ve çalıştırıldı: 73 geçti, 0 başarısız):** T1 geometri/diyafram/rijit uç yok/grup sayıları; T2 kolon 250 (X) × 300 (Y) → I33 3,9063e-4, I22 5,6250e-4 m⁴, yerel eksenler, M3/M2 derinlikleri; T3 alan korunumu (panel 30,0 = 6 × 5; Dead levha 1 227,6 kN; Live 576,00 kN; SW; orta hat kirişi iki panel 17,5 / 12,5); T4 rüzgâr (kat kuvvetleri 32,20 + 17,675 = 49,875 ≈ 49,88; Wy 59,85 kN; %25/50/25; merkez tek yük ile uç kuvvet farkı 0,0; WX → M3, WY → M2); T5 sagging işareti X ve Y kirişinde aynı; T6 kombinasyon sayıları ve O-1 (W'li kombinasyon = çatlamış model desen toplamı); T7 kolon çekme dalı (φPn(0) = −950,0 kN; D/C(−50 kN) = 50/950); T8 e_min her eksende ayrı (D/C = 0,2066 ≈ WP-1 [ÖN] 0,207); T9 sığma; T10 sabit uçlu orta çökme: `UFix` ↔ FEM (iki elemanlı Euler), bağıl fark ≤ 1,2e-7; T11 havuz (391 910 400; 783 820 800) ve Decode; T12 değerlendirici sağlamlık (sonlu, deterministik, lifli/lifsiz); T13 O-3 (Ex3 As = Ö2 RequiredFace). **Bunlar kod doğruluğu kontrolleridir; hiçbiri ETABS doğrulaması veya makale bulgusu değildir.**

**Bilinen sınırlamalar / açık (kodda) [2026-11-22 güncel; (1) düzeltildi, bkz. §19.1]:** (1) ~~sway katta kolon momentlerinin tamamı δs ile büyütülür~~ → KALDIRILDI: M = M_ns + δs·M_s (§12 viii); (2) g10 kiriş: bar çapı seçimi basit kural (en küçük çaptan başla), As sürekli kalır (çubuk yuvarlaması maliyette yok, Ö2 ile uyumlu); (3) kiriş orta nokta çökmesi sabit-uçlu yük terimi + uç dönmeleri (Ö2 formülü, 3B); (4) ETABS'te karşılığı (EtabsEx3) yazılmadı; (5) `±W`, W × {0,5; 1,5}, net basınç, D ± %10, diyaframsız, `RigidEndZones = True` duyarlılıkları için kod bayrakları yalnız kısmen var (`Ex3Options.BothWindSigns`; diğerleri sonraki iş); (6) pilot/FE süresi: ilk ölçüm mid tasarımda ≈ 0,09 s/FE (tek iş parçacığı; yalnız bilgi; pilotla yeniden ölçülür).

### 19.1 Kod düzeltme turu (2026-11-22; iç Critic REVİZYON TALEBİ C-1…C-13 + dış hakem D-1…D-11; ETABS kullanılmadı; kampanya/pilot yok)

**Ayrıntı ve ölçümler:** `04_Results/ex3/code_fixes.md`. Özet (spec ↔ kod karşılığı):
| Madde | Yapılan |
|---|---|
| C-1 / D-2 | M = M_ns + δs·M_s (§12 viii); `Analysis3D.SwayPart` (rüzgâr terimi), `ColumnCheck3D.SwayMoment`, `--swayrule 0/1/2` (ana / eski / δs kapalı); gravite kombinasyonlarında M_s = 0 |
| C-2 / D-3 | Q = 0,05 süreksizliği: `Stability3D` `QMaxAll/SwayCount/NearThreshold`, `--qclass 0/1/2`; günlük `sway_summary`; sıçrama ölçüldü |
| C-3 / D-4 | Birim testleri 73 → **119** (46 yeni; bağımsız referanslı): Denk. 1–4 katsayıları, SwayPart, Q/ΣPu elle, δs, SwayMoment (işaret karşıtı), ayrıştırma davranışı, kiriş çekme işareti (FEM) ve `GroupTension`, BarFit/DesignFace elle (2 sıra, d = 416,5), maliyet miktarları elle, `MidDeflection` sanal iş integrali, SHA-256 (4 donmuş DLL), Parallel bit-bit, baskın kısıt, kutu tabanı istisnasızlığı, lifli havuz. Tautolojik testler (T12 toplam, T13) 'tutarlılık/izlenebilirlik' diye yeniden adlandırıldı; T7/T8 gevşek/dairesel etiketlendi |
| C-4 / D-5 | `Governing` g8 hariç (g8 yalnız > 1e−3 ihlalde aday); `GoverningRaw` ham; günlükte tüm FE ve yalnız uygun FE için ayrı sayım; rüzgâr bağlayıcı kolon/kiriş ayrı |
| C-5 / D-5 | Günlük: `bestFeasible_x` (en iyi UYGUN tasarım; V3 buradan), kısıt vektörü, bağlayıcı bayrakları, sway ve sürüklenme özetleri |
| C-6 / D-9 | Rastgele arama tabanı kodlandı (`--method RAND`, aynı `FeBudget`, aynı tohum kuralı); `VersionLine` MathNet.Numerics ve Runner exe SHA'sını da yazar; ön kayıt tutarsızlıkları düzeltildi (prereg v0.3) |
| C-7 | `DesignFace` yakınsama bayrağı (ConvTop/ConvBot; yakınsamazsa g10 ihlali); diğer sınırlamalar §12 (ix) beyan |
| C-8 | g5 tanım metni düzeltildi (B = Ö2); kod yorumu düzeltildi (kordaya göre; kolon kısalması dahil değil) |
| C-10 | FE başına try/catch (ErrPenalty 1e12, `errors` sayacı), koşu düzeyi try/catch (`.ERROR.txt`), `PrintResult` Nothing koruması; günlük başlığına OneDimMove vb. |
| C-11 / D-1 | O-1 rejim duyarlılığı 3 sabit + 2 000 rastgele noktada ölçüldü; sonuç `code_fixes.md` §D-1 |
| C-12 | ±W: beklenti (simetri → zarf aynı) yazıldı, ölçülmedi; 'etkisiz' denmez; düşük öncelik |
| C-13 / D-6 | Lifli havuz: kodlanan 12 / ayrık 11 / RepairDose sonrası daha az; sabit tasarımda lif doz taraması (`fibre_dose_scan.md`) |
| C-9 | ETABS eşleme notları §12 (viii) ve `code_fixes.md` §C-9 (V1/V2-a öncesi; WP-6'da karara bağlanacak) |


### 18.1 WP-7 durumu (2026-11-22; kutu fizibilitesi YAPILDI; FEM, ETABS yok; pilot/kampanya başlamadı)
Rapor: `04_Results/ex3/feasibility/feasibility_report.md` (ikili: Ex3Model.dll `0379101b…`, Ex3Feas.exe `20b62367…`; 9 216 FE; tohum 20261122; SHA: `SHA256SUMS.txt`). **Karar kuralı 4(a) (önceden yazılı) sonucu:** kutu tavanında uygun çözüm VAR (T = 0, 724 315 TL; PLAIN_main, FIBRE_main ve PLAIN_fullbox tavanı) → kutu korunur, **Ö3 ek materyale GİTMEZ (fizibilite gerekçesiyle)**, pilot (WP-8) **başlatılabilir**; post-hoc kutu genişletme yok. Rastgele 2 000 noktada uygun oranı %29,6-%30,4 (betimsel; tek tohum; optimum/kesin fizibilite sınırı değil). Kutu tavanı ile en ucuz uygun nokta arasında %34 maliyet farkı var (724 315 ↔ 475 210 TL): optimum tavana yapışık değil; kutu kenarına yapışma pilotta raporlanır. Baskın kısıtlar (rastgele noktalarda): g5 sehim, g2 ρ ≥ %1, g3 kiriş kesit/εt, g6, g10 kiriş sığma; tavan g2 marjı −0,0053 (sınırda). N&C Tablo 4 tasarımı bu çerçevede uygun DEĞİL (T = 2,14; yalnız FEM bilgisi, ETABS/V2-b değil; "N&C hatalı" iddiası yok).
**Açık kalanlar / riskler (yasak iddialar korunur):** (i) **kural dondurma tarihi AÇIK** (EX3_CAMPAIGN_PREREG; pilot başlangıcında yazılır); (ii) **lif = 0 riski:** lif > 0 uygun nokta var (577/592 rastgele uygun; tavanda 140/144), ama düz kolun en ucuz 21 tabanında lifli kombinasyon her seferinde +%1,4…+%3,0 daha pahalı (90 TL/kg; sabit kesitte lif eklemeli prob) → kampanyada lif = 0'a yapışma beklenir (Ö1 Faz 3c: 173/180); **"lif ekonomik değil/pahalı" iddiası YASAK** (fiyat ve fR duyarlılığı yok; yalnız betimleme), "lifli ≥ lifsiz" da yasak; (iii) FIBRE_main rastgele CSV'de 527/2 000 satırda T = ∞ (lifli kirişte As sonlu değil), uygunluk sayımı etkilenmez, T ortalaması hesaplanamaz; (iv) hiçbir sayı makale bulgusu değildir.

### 18.2 WP-6 durumu (2026-11-22): V1 + V2-a statik/modal tutarlılık YAPILDI (ETABS 22.6.0); D/C kapıları YAPILMADI
`04_Results/ex3/v2a/` (`V2A_REPORT.md`, `gate_table.md`, `GATES_FROZEN.md`): 4 tasarım (mid/big/min/ort) x 2 model (G brüt, W çatlamış) = 8 koşu, 15 desen. **Geçti:** GetActiveDOF altısı True, kesit/yönelim (kolon 250 X / 300 Y dahil; `ort`ta X ≠ Y), diyafram, mesnet, yük toplamları (elle), ΣFz, taban kesmesi, periyot (≤ %0,021), yer değiştirme (≤ %0,074), uç kuvvetleri (≤ %0,082), ara istasyon (≤ %0,090; eşik %0,1, dar marj). **KALDI: V1-GEO (8/8), nokta sayısı 29 ≠ 27** (analizden önce 27; fazla iki nokta bağsız, ÇIKARIM: diyafram merkez noktaları); eşik değiştirilmedi, karar IA/hakemde. **Yapılmadı:** CD1-CD3, B1-B2, kombinasyonlar, δs = 1 (P-Δ) eşlemesi; C-9 ETABS notları `V2A_REPORT.md` §3. Kimlik testidir; makale bulgusu değildir.

### V2b durumu (2026-11-23, §18 eki)
V2b (ETABS D/C turu) koşuldu ve raporlandı: `04_Results/ex3/v2b_dc/V2B_REPORT.md`, `gate_table.md`. EK-2 eşikleri değişmeden: 78 GEÇTİ, 21 KALDI (CD2, B1, B1b, B2); CD1 = 0, CD3 ve V2b-DS geçti. KALDI nedenleri çözülmedi; kapı tanımı/eşik oynatılmadı. SDC = A ↔ D duyarlılığı BİLGİ. Etiket: ETABS-EŞLEMELİ, "bağımsız doğrulama" değil. V2-a post-hoc (V1-GEO-b, J düzeltme deneyi) `v2a/V2A_REPORT.md` §5.

## 20. V2c tanı turu (2026-11-23; V2b hakem turu sonrası; ETABS 22.6.0; hiçbir sonuç makale bulgusu değildir)

- **B1/B1b tanısı:** ETABS tasarım momentini programın `RequiredFace`'ine verince gerekli As aynı (oran 0,9988–1,0014): As formülü/d/φ/min As kod hatası değil. Alt yüz farkı ETABS ACI 318-14 tercih 16 **PatLLF** (varsayılan 0,75; orta pozitif tasarım momentine kendi desen payı ekler; PatLLF = 0'da ETABS = FEM momenti). Kalan fark **burulma boyuna donatısı** (ETABS TLngRebar yarı üst yarı alt; programda burulma tasarımı yok). §5.5/R2 ifadesi ("ETABS'te burulma tasarımı kapalı", "ihmal ACI 22.7.4.1") düzeltilir: ETABS burulma tasarlar; ihmal yalnız Tu ≤ φ·eşik iken geçerlidir (mid BG2 E25/26/29/30 Tmax 3,043 > 2,892 kN·m). PCR-Ö3-T1 önerildi (uygulanmadı). Karşılaştırma kuralı (post-hoc, IA onayı bekliyor): ETABS PatLLF = 0 (`GATES_V3.md`).
- **SDC × çerçeve tipi 2×2 (mid):** ETABS kritik D/C değişimi yalnız SDC'den; çerçeve tipi/Ds atamasının etkisi yok. CD2b (D/C ≥ 0,5×kritik): mid G KALDI 0,939.
- **J düzeltmesi:** `Ex3ModelJ` (PCR-Ö3-J), DLL `fea9969f…`; V2a/V2b kapıları `-J` kimlikleriyle GEÇTİ, FE4 ≤ %0,0016; ayrıntı ve sınırlar `04_Results/ex3/v2c_diag/V2C_REPORT.md`.
- Kapı dosyaları bundan sonra salt-eklemeli/sürümlü: `04_Results/ex3/v2c_diag/GATES_V3.md`; `GATES_FROZEN.md` SHA `fa3d1d2f…`, `104234048fc5…` AÇIK-kaynak belirsiz.

## 21. V2d turu (2026-11-23; V2c hakem turu sonrası; İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir; hiçbir sonuç makale bulgusu değildir)

- **Kayıt kapanışı:** `104234048fc5…` **KAPATILDI: kaynak belirlenemedi, hiçbir hesaba bağlanamaz, kullanılmaz** (silinmedi; "aktarma hatası" varsayılmadı). Makalede yalnız `fa3d1d2f…` ve "harici zaman damgası yok" beyanı. `GATES_V3.md`/`GATES_FROZEN.md` baytları değişmedi; kapanış `04_Results/ex3/v2d/GATES_V4.md` §1'de.
- **GATES_V4** (`04_Results/ex3/v2d/GATES_V4.md`; koşudan ÖNCE yazıldı; SHA-256 `72ebb1e4…a82a`, koşu günlüklerinde): R-PAT (P00 birincil, P75 zorunlu eşlik; PatLLF tanımı `CFD-ACI-318-14.pdf` s. 23, elle kombinasyonlardaki etkisi BİLİNMİYOR), R-TOL (ileriye dönük 1 mm² yuvarlama toleransı), R-SINIF (U/K/M), kapılar V4-B1, B1b, B2, B2b, CD1–CD3, CD2b, T-ENV (G ve W ayrı), T-AL, T-AT, T-DUY, DESEN, P75-EKSİK, REG, UNIT; kimlikler yeni.
- **PCR-Ö3-T1 UYGULANDI** (§5.5/R2 "ETABS'te burulma tasarımı kapalı" ifadesi V2c'de düzeltilmişti): `program_work/Ex3ModelT`; DLL (J + T1) SHA-256 `8ddbb86216b210d6129d5bef18ce81b9fa97f0b6febc70656de1df42dc52dfd9`; Tu = grup × G+W × istasyon zarfı; eşik φTth; Tu azaltması YOK (22.7.3.3 bağlayıcı değil); A_l = max(talep, ACI 9.6.4.3 min) üst/alt yarı yarıya; (Av + 2At)/s (9.6.4.2); 22.7.7.1 birleşik sınır; T1-EK 9.7.6.3.3 (s ≤ ph/8); lifin burulma katkısı 0. Testler 168/168 (eski 140 + 28), J↔T kuvvet dökümü 10/10 bit-bit aynı. Ayrıntı: `PROGRAM_CHANGE_REQUESTS.md` "PCR-Ö3-T1 UYGULAMA KAYDI".
- **ETABS (P00 ve P75; 10 tasarım: mid, big, ort, min + n1, n2, n5, n6, n7, n9; 20/20 koşu):** P00'da B1/B1b 9/9 kapı taşıyan tasarımda GEÇTİ; T-ENV (G ve W) durum uyuşmazlığı 0; T-AL 0,9967–0,9987, T-AT 0,9943–0,9986 (±%2 GEÇTİ). **KALDI:** V4-B2 (8/9; iç aks kirişleri, program 0,938–1,000; T1 ile ilgisiz; neden BİLİNMİYOR), V4-CD2 (8/9; min 0,901) ve CD2b (7/9), P75'te B1 alt yüz (10/10) ve B1b (8/9; ETABS-P75 en çok +%34). CD1/CD3 GEÇTİ. "ETABS ile doğrulandı" yazılamaz.
- **Desen tamlık (V4-DESEN):** program zarfı tüm-desen üst sınırını kapsamıyor (M3(+) 0,963–0,970; T 0,59–0,67); ACI eşdeğerliği DOĞRULANAMADI; sınırlama beyan edilir.
- **W zarfı bulgusu:** burulma eşiği G ve W oturumlarında farklı elemanlarda aşılır (mid: G 4 + W 4 kiriş); V2c yalnız G'yi hesaplamıştı.
- Rapor: `04_Results/ex3/v2d/V2D_REPORT.md`; kapı tablosu `gate_table.md`.

## 22. V2e turu (2026-11-23; V2d hakem turu sonrası; İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir; hiçbir sonuç makale bulgusu değildir)

- **Teşhis (ETABS 22.6.0.4035, n1 ve mid; hold-out'a dokunulmadı; rapor `04_Results/ex3/v2e/V2E_REPORT.md`):** (a) PatLLF 0, 0,25, 0,35, 0,4 → P00 ile aynı; 0,5, 0,75, 1,0 → alt yüz As artar (n1 G01 E21: 696,8 / 750,8 / 970,4 / 1 200,2 mm²); üst yüz ve Av/s etkilenmez; (b) ETABS tasarımda ek/adı konmuş kombinasyon eklemiyor (23 → 23), P75 artışı tek bir kombinasyondan gelmiyor, mekanizma **AÇIK**; (c) kesme: d = h − girilen örtü, Vu = uç istasyon (d'ye indirilmez), fyt = min(girilen fy; 413,685 MPa), Vc ≈ 0,1661√f'c b d; formül ETABS Av/s'ini ≤ 1,3e-5 hatayla yeniden üretir; B2 KALDI'sı ACI sabitleri ↔ ETABS sabitleri farkıdır (program/ETABS 0,926–0,966), **d farkı değildir**; (d) C2/kat-2 kolon: V2E_REPORT §5.
- **PCR-Ö3-T2 TASLAK:** kesme d'si bağlanmadı (teşhis d'yi doğrulamadı); ph/8 ayrı bayrak `program_work/Ex3ModelT2` (ayrı kopya; T1 DLL `8ddbb862…` değişmedi; T2 DLL `f4f8ab4c…`; 175/175 test; ph/8 açık = T1 bit-bit 20/20 dosya; kapalı: yalnız burulmalı tasarımlarda fark). IA kararı bekler; kampanyada kullanılmaz.
- **Desen:** ACI 318M-14 6.4.2 / 6.4.3.3 madde metni bulundu (PDF s. 71); V2d'deki "6.4.3.2" atfı yanlış (`V2D_ERRATA.md` #2). FEM: program zarfı F642 (diğer kat tam yüklü) ailesini kapsıyor; diğer kat yüksüz varyantta M3(+) %0,7–1,6 açık; 2^8 sınırı 0,963–0,970. "Tüm-desen" seçeneği taslak, kodlanmadı.
- **ERRATA:** `04_Results/ex3/v2d/V2D_ERRATA.md` (16 madde; V2D_REPORT değiştirilmedi). **N2:** `04_Results/ex3/v2d/N2_PLAN.md` (ön yazılı hold-out tanımı; N2 ETABS koşusu YAPILMADI; kapı mimarisi V5 taslağı).
- Yasak iddialar değişmedi: "program ETABS'le doğrulandı", "kurallar donduruldu", "PatLLF çift sayım", "ACI 6.4.x eşdeğerliği doğrulandı".

## 23. V2f turu (2026-11-23; V2e hakem turu sonrası; İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir; hiçbir sonuç makale bulgusu değildir)

- Rapor `04_Results/ex3/v2f/V2F_REPORT.md`; düzeltme `04_Results/ex3/v2e/V2E_ERRATA.md` (14 madde; V2E_REPORT baytları değişmedi). Kural/plan taslakları: `v2e/MAX_RULE.md` (max(program, ETABS) telafi, iki maliyet, optimum denmez), `v2e/GATES_V5_DRAFT.md` (iki sütun A/B, iki yönlü CD3, CD1 boş-geçiş, dörtlü SHA; DONDURULMADI), `v2e/N2_PLAN_v2.md` (N2-E, N2-F). N2 ETABS koşusu yapılmadı.
- Kararlar (çalışma, geri alınabilir): ph/8 açık; 2^8 FEM'e eklenmez; T2-1b kodlanmaz (Vu iki sütun post-processing); `NoNonSwayExemption` ve F642-dd yalnız ayrı kopyada (`Ex3ModelT2N`, `Ex3ModelT2D`; kapalı = T2 20/20), DLL'e girmedi.
- Bulgular (tanı): kolon kalan fark kapasite tarafında (program D/C ETABS PMM verisiyle 1,023–1,069 kat); P75: ETABS Mu = max(M_komb, D0 + K·p) (n1 G01 E21; 4 ön yazılı tahmin tuttu), p = 1,0 Mu 2^8 desen sınırının %50 üstü; mekanizma AÇIK. Yasak iddialar değişmedi.

## 24. V3a turu (2026-11-23; V2f hakem turu sonrası; İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir; hiçbir sonuç makale bulgusu değildir)

- Rapor `04_Results/ex3/v3a/V3A_REPORT.md` (etiketli; yapılabilir/yapılamaz listesi), düzeltme `04_Results/ex3/v3a/V2F_ERRATA.md` (10 madde; V2F_REPORT, GATES_V5_DRAFT, N2_PLAN_v2 baytları değişmedi).
- Kod: **T3 DLL** (`Ex3ModelT3`; PCR-Ö3-T3 taslağı): iki çalışma-zamanı bayrağı, varsayılan False = T2 bit-bit (20/20); bayrak açıkken farklar beklenen yerlerde; FE süresi dd +%33,8 (K4(b) %10 eşiği AŞILDI: IA kararı). `tools/v5_gate_table.py` yazıldı (eşikler kuru koşudan ÖNCE sabit; "n1–n9'dan türetildi, post-hoc kalibre" etiketli; V2d/V2e/V2f verisiyle kuru koşu V4 ile 120/120 durum aynı, V2E CD3 sayıları 4/4 yeniden üretildi). **GATES_V5 DONDURULMADI** (taslak kalır), N2 koşulmadı, pilot (WP-8) yok.
- ETABS (tek örnek, seri; 22.6.0.4035): P75 ucuz testler (L çarpanı taraması, basit 1/2 açıklık kiriş) ve kolon örtü/donatı düzeni duyarlılığı; bulgu tanı düzeyindedir (V3A_REPORT).
