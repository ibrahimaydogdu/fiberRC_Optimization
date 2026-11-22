# EX3_SPEC.md — Örnek 3 (Negrin & Chagoyén 2022'den uyarlanmış): 3B, 2 kat × (2 × 2) açıklık, 42 eleman, yerçekimi + rüzgâr

**Sürüm:** v0.3 TASLAK (2026-11-22, Claude Code fork; v0.2'ye V0d kanıtı ve D-8 hakem turu işlendi; **hakem kararları IA onayı bekler**, aşağıda her biri "İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler" etiketlidir). v0.2 (2026-11-21, v0.1'in hakem düzeltmeli hâli). **Durum:** iç Critic KOŞULLU ONAY (`Review_Round_Ex3_spec_ic.md`, Z-1…Z-10) ve dış hakem KÜÇÜK REVİZYON (`Review_Round_Ex3_spec_dis.md`, R1–R3) işlendi (§15 kayıt). Kanıt: V0a (`04_Results/ex3/v0a/V0A_FINDINGS.md`, ETABS-DOĞRUDAN okuma; tezin EDB'si). IA onayı yok; kodlama ve kampanya başlamadı (yalnız tezin EDB kopyalarında salt okuma ETABS: V0a–V0d). Program/DLL/katalog/fiyat değişmedi. Hiçbir sayı makale bulgusu değildir.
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

- Beton: fc' 25/30/35/40 MPa (Tablo 3); Ec = 4700√fc' (ACI 19.2.2.1; Ö2 ile aynı). Birim ağırlık 25 kN/m³ (VARSAYIM; EDB'nin D "öz ağırlık çarpanı 1,00" hangi birim ağırlığı kullandığını V0b okur).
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
- **v0.3 REVİZYON ÖNERİSİ — İÇ+DIŞ HAKEM ÖNERİSİ, IA onay bekler (D-2):** ana seri = N&C Tablo 1 basınçları × tributary kat kuvveti (aşağıdaki "Yedek" kural, her iki eksen, +W; elle: Wx 32,20 + 17,68 = 49,88 kN; Wy 38,64 + 21,21 = 59,85 kN); EDB vektörü (Wx 56,10; Wy 67,29 kN) **duyarlılık noktasıdır** (+%12,5 farkla %5 eşiği V0c ile aşıldı; Wy EDB'de etkisiz). Değişiklik kampanya/pilot/kural dondurma **öncesi**, sonuç görülmeden, tarihli ve gerekçeli; post-hoc değildir (§16). IA onaylamadıkça aşağıdaki v0.2 ön kaydı ("ana seri = EDB") sürürlüktedir ama Wy için uygulanamaz (tez DOF kısıtı).
- **Ön kayıt (v0.2; sonuç görülmeden; yukarıdaki öneriyle IA kararı bekliyor):** **ana seri = EDB desenleri** (V0b'de okunduktan sonra), EDB ile spec kuralı kat kesmesi farkı ne olursa olsun. Fark %5'i aşarsa spec kuralı bir duyarlılık noktası olarak ek materyale girer (hangisinin ana seri olduğu bu cümleyle şimdi sabitlenmiştir). EDB okunamazsa yedek kural ana seridir ve bu "KURAL-YEDEK" etiketli yazılır.
- **Duyarlılık (ek materyal, tek tablo):** W × {0,5; 1,0; 1,5} ve "net basınç" (rüzgâr + emme) varyantı (emme oranı VARSAYIM, ASCE/ACI değil; kuvveti ~1,3–1,6 kat artırır); sınırlayıcı kısıtın veya optimumun değişip değişmediği raporlanır; ±W ek kapsam (tek tablo).
- **Uygulama noktası FEM = ETABS:** kuvvetler kat düğümlerine / EDB'deki gibi kiriş çizgisel + düğüm yükü olarak uygulanır; aynı yük vektörü iki tarafta (V2-a kontrol noktası); dış merkezlik yok (simetrik plan; burulma sınırlaması makalede tek cümle).
- **Pilot raporu:** rüzgârlı kombinasyonların hiçbir eleman için bağlayıcı olup olmadığı (2 kat, ~1 kN/m²: büyük olasılık "pasif"; ölçülmeden "sonucu etkilemez" denmez).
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
- **Ana seri lifli:** lifsiz havuz × lif seçenekleri (grup başına tip × doz; her iki kiriş grubu bağımsız): C30'da 9 (0 + 4D: 5 + 5D: 3), C40'ta 8 (4D 20–35: 4; 5D 3; 0 → 8) seçenek varsayımıyla üst sınır 35·30·6⁶·4·(9² + 8²) = **2,84 × 10¹⁰** (ÇIKARIM: `FibreTable` doz sayıları kodda sabitlenir; kodlama biçimi Ö2 ile aynı yapı).
- Makalede "N&C ile aynı 784 M havuz" denmez; her senaryonun havuzu bu tabloyla yazılır; lifsiz tam kutu (kiriş fc' 25–40, 783,8 M) **ek kol** (ek materyal; N&C ile bağlam kıyası bu kolla yapılır, daraltılmış kolla değil).
- Donatı (çap, adet) tasarımdan **türetilir** (Ö1/Ö2 yöntemi). Ön tasarım (FSD/warm-start) bu örnekte **yok** (Ö1'den farkı makalede beyan).
- **Lif tasarım uzayı:** Ö2 §8 ile aynı yapı (tip × doz; Q17 kuralı; fR ızgarası; fR × 0,8 ve MC2010-yerel duyarlılığı); kiriş fc' yalnız 30/40.

## 5. Kısıtlar ve kod hükümleri (ACI 318-14; deprem yok)

Rejim: rüzgâr + yerçekimi; **ACI Bölüm 18 uygulanmaz** (Ö2 [K f] ile aynı); TBDY yok. Kombinasyonlar **N&C Denk. 1–4** (D-6). N&C'nin 1,4W/0,8W ve 0,5L katsayıları ACI 318-14 Tablo 5.3.1'de bu biçimde yoktur (ACI: W = 1,0; 0,9D + 1,0W; L katsayısı 0,5 / 1,0 farkı) → "ACI uyumlu" denmez; ACI varyantı (W = 1,0; 0,5L farkı dahil) ek materyal duyarlılığı.

| # | Kısıt | Madde | Ö2'den taşıma / yenilik |
|---|---|---|---|
| g1 | Kolon **iki eksenli** P-M D/C ≤ 1 (radyal; `AciColumn.BiaxialDcr`), δns; ötelenmeli katta δs | ACI 22.4, 6.6.4.5, 6.6.4.6 | Ö2 tek eksen; **iki eksen** (açıklıklar farklı). **Min. moment** e_min = 15 + 0,03h **her eksende ayrı** (ACI 6.6.4.5.4; Ö2 PCR-1 ile aynı; eksenlerde aynı anda uygulanmaz: madde alıntısı DOĞRULANAMADI bu oturumda → `CODE_PROVISIONS_EVIDENCE.md`'ye A-satırı gerekir). **Çekme dalı** (0,9D + 1,4W): P-M eğrisi çekme kolu −As·fy'ye kadar; kodda var mı **kod incelemesi (iş 0)**; yoksa eklenir ve birim testle sınanır |
| g2 | Kolon ρ 1–4 % | 10.6.1.1 | aynen |
| g3 | Kiriş As ≥ As,min; εt ≥ 0,004 | 9.6.1.2, 9.3.3.1 | aynen |
| g4 | Kiriş kesme (lifli: Q17 ΔVF; Av,min tüm kirişlerde) | 22.5, 9.6.3.3 | Ö2 §5.2 aynen; **eksenel çekme AF** FEM'de kiriş eksenel kuvvetinden (§5.1) |
| g5 | Sehim ℓ/480 (ξ·δD + δL), ACI 6.4 desenli L (§5.2), **Ie zarfı** (§5.3) | Tablo 24.2.2, 24.2.3.5 | Ö2 kampanya-4 kuralı **baştan**; tanım: kesme deformasyonsuz (B) ana, kesme-dahil (A/V) raporda (Ö2 V3 §11) |
| g6 | M₂ ≤ 1,4 M₁ **her eksende ayrı** | 6.2.6 | aynen, iki eksen |
| g7 | Kat Q ≤ 1/3, **x ve y yönünde ayrı** | 6.6.4.6.2 | Q faktörlü kombinasyondan; rüzgâr kat kesmesi Vus küçük olduğundan Q ağırlıklı olarak yerçekimi asimetrisinden (desenler) gelir; beyan |
| g8 | Kiriş eğilme D/C ≤ 1 (desenli zarf, eksenel çekme) | 9.5.1, 22.2, 6.4 | Ö2 PCR-23/24/25 baştan |
| g9 | Rüzgâr yanal ötelenme (üst kat) | N&C: "limit displacement at the top" | **KARAR D-7 + ön kayıt:** §5.4 |
| g10 | Donatı sığması (kiriş b = 200 mm, kolon 250 mm) | ACI 25.2.1 net aralık, 25.6/25.7 | Ö2 spec'inde eşleşme bulunamadı (hakem: muhtemelen eksik) → **Ö3'e yeni kısıt** (§5.5); Ö2'ye yansımaz (Ö2 donmuş) |

- **Kolon kapasite tasarımı (Bölüm 18) yok:** güçlü kolon, birleşim kesmesi, Mpr kesmesi, sarılma bölgesi uygulanmaz (beyan).
- **Çatlamış rijitlik (R2):** ACI 6.6.3.1.1: kolon 0,70 Ig, kiriş 0,35 Ig (Ö2 EX2_SPEC "Ötelenmesiz kabul ve Q" ile aynı); N&C'nin katsayısı DOĞRULANAMADI → fark makalede beyan; duyarlılık ±%5 EI ek materyal (PCR-27 türü, Ö2 §10.4 ile).
- **Burulma (R2):** kiriş çizgisel yük kullanıldığından eşitlik burulması oluşmaz; uyumluluk burulması ACI 22.7.4.1 ile ihmal; ETABS'te burulma tasarımı kapalı; dış merkezlik yok → makalede açık beyan.
- **Bar yerleşimi (R2):** kolonda çevre dağılımı Ö1/Ö2'nin `PerimeterCounts` kuralı (nB, nH) ile **FEM ve ETABS'te aynı** (ETABS `SetRebarColumn` aynı sayılar; V2-a'da D/C kıyasının anlamlı olması için şart); kolon min. 4 bar.

### 5.1 Diyafram ve kiriş eksenel çekme (D-3; Z-4)
**v0.3 REVİZYON ÖNERİSİ — İÇ+DIŞ HAKEM ÖNERİSİ, IA onay bekler (D-3 ve D-8):** ana model **tam 3B (altı DOF etkin)** ve **rijit diyafram** (kat başına UX, UY, RZ bağlı; FEM = ETABS aynı işlem); kiriş çizgisel (trapez/üçgen) yük korunur (alan nesnesi yok); diyaframsız varyant ek materyal. Gerekçe: gerçek RC döşeme diyaframdır; diyaframsız 3B'de rüzgâr/Q yük yolu belirsizdir; tez EDB'sinin diyaframsızlığı artık uyum gerekçesi değildir (tez modeli 3B değildi, V0c–V0d). Kiriş eksenel çekmesi ≈ 0 beklenir (PCR-24 kodlu kalır). **V2-a kapısı:** ETABS `Analyze.GetActiveDOF` altısı **True** (FEM'de aynı; kayıtlı kanıt). Aşağıdaki v0.2 metni ("diyaframsız" önerisi) IA onayına kadar taslak olarak kalır, onaydan sonra çıkarılır.

**V0b düzeltmesi (2026-11-21; `04_Results/ex3/v0b/V0B_FINDINGS.md`; ETABS-DOĞRUDAN OKUMA):** tezin EDB'sinde alan nesnesi yok ve **rijit diyafram atanmamış** (27 düğümün hepsi "FromShellObject"); mesnetler ankastre (Z = 0, 9 düğüm). Bu nedenle aşağıdaki "rijit diyaframda eksenel ≈ 0" beklentisi tez modeli için geçerli değildir: rüzgâr yüklerinde kirişlerde eksenel kuvvet **oluşabilir** ve PCR-24 etkin olabilir. **Karar önerisi (D-3 revize, hakem/IA onayı ister):** FEM ve ETABS ana modelde **diyaframsız** aynı işlemi yapar (tez modeliyle uyumlu); rijit diyaframlı varyant ek materyal duyarlılığıdır. N&C'nin SAP2000 modelinin diyafram kabulü DOĞRULANAMADI (yalnız tezin modeli okundu). **V0c (2026-11-22; `04_Results/ex3/v0b/V0B_FINDINGS.md` v0c bölümü; ETABS-DOĞRUDAN):** (i) 25×30 kolonlarda **250 mm X, 300 mm Y** (önceki "300 mm X" varsayımı yanlıştı; yerel 2 = X, yerel 3 = Y; I33 = 3,906e-4, I22 = 5,625e-4 m⁴); (ii) rüzgâr yükü yalnız kolon + çatı düğümlerinde (Wx x = 0 hattı, toplam 56,10 kN = ETABS taban kesmesi; Wy y = 0 hattı, toplam 67,29 kN); (iii) **aktif DOF = UX, UZ, RY (UY, RX, RZ kapalı)** → EDB 2B X–Z analizi; Wy etkisiz (ETABS FY = −19,32 kN ≠ 67,29 kN). Bu nedenle tez EDB'si ile FEM'in Wy kıyası yapılamaz; Wy için DOF/diyafram kararı IA'dadır (§13 D-2, D-3, D-8).

v0.1'deki "rüzgârda kirişlerde eksenel çekme beklenir" cümlesi **çıkarıldı**: rijit diyaframda kiriş eksenel kuvveti çoğunlukla ≈ 0'dır (iç Critic Z-4). Karar: PCR-24 formülü (Ms = Mu − Nt(d − h/2); As = As_b(Ms) + Nt/(0,9 fy)) **kodlanır** (FEM kiriş eksenel kuvvetini hesaplar), ama beklenti "≈ 0, diyafram işlemine bağlı". EDB'de diyafram atamasını V0b okur (`PointObj.GetDiaphragm`). **FEM ve ETABS aynı diyafram işlemini yapar** (V2-a kapısı). Pilot: kirişlerde azami Pt/(φ·fy·As) raporlanır; ≤ %2 ise "ihmal edilebilir" etiketi (eşik hakem önerisi, Ö1 ile ortak); aksi hâlde AF kuralı kampanyaya girer.

### 5.2 Desenli hareketli yük (D-4; Z-5)
- Her kiriş hattı 2 açıklık içerir; v0.1'deki "komşu açıklık çifti" deseni "tümü yüklü" ile aynıdır → **ayrı sayılmaz**. Hat başına anlamlı desen: {tümü, yalnız açıklık 1, yalnız açıklık 2}.
- **Hatları bağımsız desenlemek fiziksel olarak tutarsızdır** (iki yönlü panelden x ve y kirişlerine yük birlikte gelir). **Panel tabanlı kural:** her katta 2 × 2 = 4 panel; birim yük durumları Q_P(k, f) (panel k = 1..4, kat f = 1..2) = 8 durum; kombinasyonlar süperpozisyonla (Ö2 yöntemi): kat başına panel desenleri {tüm paneller; 2 dama deseni (A–D / B–C); tek panel (4); bitişik panel çifti: X sırası (2) + Y sırası (2)} = 11, diğer kat tüm yüklü (kirişler ve ilgili kolonlar için); kolonlar için ek: **kat-arası desen** (yalnız bir kat yüklü, diğer kat yüksüz) 2 durum; toplam ≈ 24 desen kombinasyonu × (Denk. 1 için 1,6L faktörü). **Denk. 3 (1,2D + 1,4W + 0,5L):** 0,5L tüm panellerde yüklü (VARSAYIM: patterning yalnız 1,6L'li Denk. 1'de; etkisi pilotta ölçülür, ihlal olursa duyarlılık).
- **L/D muafiyeti (hakem):** kat için 1,6L = 6,40 > 0,75·1,2D = 4,32 (muaf değil); çatı için 1,28 ≤ 4,89 (muafiyet koşulu sağlanır). **KARAR:** muhafazakâr, çatıda da desen uygulanır (muafiyetin formal geçerliliği ve madde numarası DOĞRULANAMADI → `CODE_PROVISIONS_EVIDENCE.md`'de Ö2'de kaydedilen biçimle taşınır; "çatı muaf olabilir" ek bilgi).
- **FE maliyeti:** 8 birim yük durumu + SW + G + 4 rüzgâr = ~14 birim çözüm + kombinasyon süperpozisyonu; FE başına süre pilotta ölçülür (zamanlama kararı için).

### 5.3 Servis kombinasyonları ve 3B Ie zarfı (Z-7)
- **Sehim:** 1,0D + 1,0L (servis; desenli) — dAfter = ξ·δD + δL (Ö2). **Ötelenme:** 1,0D + 1,0W (servis rüzgâr). N&C'nin servis kombinasyonları DOĞRULANAMADI → bu tanım **VARSAYIM** (ön kayıt; ek materyalde ACI Tablo 5.3.1 varyantıyla birlikte).
- **Ie zarfı (3B):** kiriş **grubu** (grup 1: 12 eleman; grup 2: 12 eleman) başına tek Ie/Ig = tüm D+L desen durumları üzerinde grup içi **en küçük** Ie (Ö2 PCR-26b); rüzgâr servis momentleri Ie'ye girmez (sehim gravite durumu). Orta nokta sehim eşlemesi: kiriş orta noktası, kolon kısalması ihmal, aynı diyafram işlemi.

### 5.4 Üst kat yanal ötelenme (D-7; Z-6) — kaynaktan sapma beyanı
N&C üst kat ötelenmesini kısıt olarak anar (s.66), sınırı vermez. **Kaynaktan bilinçli sapma:** ana kampanyada g9 **raporlanır, kısıt değildir**; bu sapma §12'de beyan edilir. **Ön kayıtlı rapor eşiği:** Δ_üst/H ≤ 1/500 (H = 7,0 m → 14 mm) servis rüzgârında (VARSAYIM, N&C değil). **Eskalasyon kuralı (kampanya öncesi sabit):** pilotta (veya V3 temsilci tasarımlarında) bu eşik **herhangi bir tasarımda** aşılırsa g9 **kampanya başlamadan önce** kısıt olur; kampanya başladıktan sonra değişmez (post-hoc zincirini önler). Beklenti: 2 kat, ~1 kN/m² → pasif (ölçülmeden iddia yok). mm ↔ m çift kontrol (AGENTS kural 4).

### 5.5 Donatı sığması (g10; R2)
Kiriş: b = 200 mm, örtü 40 mm, etriye Ø10 → tek sıra için kullanılabilir genişlik 100 mm; net aralık ≥ max(25 mm, db, 4/3·d_agg [d_agg = 20 mm → 26,7 mm]) (ACI 25.2.1): örn. 3Ø19 tek sırada 3·19 + 2·26,7 = 110 > 100 → **tek sıraya sığmaz**; en çok **iki sıra** (sıralar arası net 25 mm), etkin d azalması Ö2'deki sabit d = h − 60 mm kabulüyle yakalanamaz → **KARAR:** Ö2'nin d = h − 60 mm kuralı korunur, ek olarak **sığma kontrolü** (gerekli çubukların ≤ 2 sırada sığması; aksi infeasible/ceza) uygulanır; Ö2'de eşleşme bulunamadı (kod incelemesinde teyit; Ö2 donmuş, değişmez). Kolon: min. 4 bar, çevre aralığı ACI 25.7.2/25.2.3 ve `PerimeterCounts`; sığmazsa infeasible.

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

### 11.1 Ön kayıt taslağı v0.3 (İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler; `EX3_CAMPAIGN_PREREG.md` bundan türetilir, pilottan önce)
Hiçbir madde IA onayı gibi okunmamalıdır; onaydan sonra tarihli ön kayda geçer.
1. **Ana model:** tam 3B (altı DOF), rijit diyafram, D-9 (A) yük yolu, N&C Tablo 1 × tributary rüzgâr (+W, her iki eksen), N&C Denk. 1–4; g9 raporlanır (eşik 14 mm; eskalasyon kuralı §5.4).
2. **Duyarlılıklar (ek materyal; ana seri değil):** W × {0,5; 1,0; 1,5}; EDB rüzgâr vektörü (Wx 56,10; Wy 67,29 kN); net basınç; D ± %10 ve birim ağırlık (25 ↔ 23,563 kN/m³); D-9 seçenek B (tek yönlü) ve tezin yük yolu (tek taraflı, %75); diyaframsız varyant; ACI Tablo 5.3.1 W = 1,0; ±W; EI ± %5; lifsiz tam kutu (kiriş fc' 25–40); fiyat taraması 90 → 0 TL/kg (5–6 nokta).
3. **Lif = 0 riski:** lifli senaryoda lif = 0 koşu oranı raporlanır (Ö1 Faz 3c: 173/180; Ö3'te gravite/sehim ve Av,min belirleyici olabilir); "lif ekonomik/pahalı" ve "lifli ≥ lifsiz" yasak; lif yalnız pozitifse (ve kaç koşuda) betimsel.
4. **Çıkış kuralı (şimdi yazıldı, post-hoc olmasın):** V0d + pilot sonrası (a) **kutu fizibilitesi yoksa** (kutu içi tüm kısıtları sağlayan çözüm bulunamıyorsa) veya (b) **toplam süre 6 haftayı aşıyorsa** (kod + V1/V2-a + pilot + kampanya, IA onayından itibaren; pilotla güncellenir) Ö3 makaleden **ek materyale** taşınır; post-hoc kutu genişletme yok (yalnız yeni, etiketli seri).
5. **Rol ve dil:** Ö3 makalede **ikincil** örnek ("3B yerçekimi + rüzgâr, deprem yok"); kaynaktan yalnız geometri, yük büyüklükleri, kesit aralığı, grup yapısı; sonuçlar yalnız bizim modelimizle; N&C ile sayısal kıyas ve tezin Ö3 tasarım sonuçlarının raporlanması/kıyası **yok**. Tez bulgusu (DOF kısıtı, orta kirişte tek taraflı yük) makalede **yalnız olgusal ve yöntem düzeyinde**: "model altı serbestlik derecesi etkin olacak biçimde kurulmuştur; sonuçlar yeniden hesaplanmıştır"; "tezin modeli hatalıdır" cümlesi makaleye yazılmaz. Tez (Turan, yıl) kaynak verinin türetildiği çalışma olarak atıf alır. Tezdeki sayıların başka yayında kullanılıp kullanılmadığı ST'ye sorulur; bulgu ST'ye ve IA'ya kanıtla özel iletilir (HANDOFF iç not).
6. **Kural dondurma:** pilottan önce; sonrasında kural eklenmez (Ö1 Faz 3c / Ö2 kuralı).

## 12. Makale yazımı: kapsam ve yapılamaz iddialar

Kaynak N&C 2022 (Tapao değil); kat yüksekliği 3,5 m; N&C yük yolu, rüzgâr ve kombinasyon varsayımları, Küba standardı/SAP2000/E = 220 GPa farkı beyan; **N&C problemi bire bir yeniden üretilmedi**; "N&C sonuçları yeniden üretildi" iddiası yok; N&C ile maliyet kıyası yok; N&C'nin 2B satırları kullanılmadı; tez ETABS dosyaları yalnız yük/grup/geometri teyidi için ve **tezin tasarımıdır, N&C Tablo 4 değil**; lif katkısı ETABS'te yok; ACI uygunluğu iddiası yok. **Kaynaktan sapmalar (beyan):** (i) üst kat ötelenmesi kaynakta kısıt, burada raporlanır (§5.4; eskalasyon kuralı); (ii) kiriş fc' ana seride {30, 40} (kaynak 25–40; ek kol); (iii) ±W ek kapsam; (iv) desenli yük ve ACI'ye özgü kısıtlar (sehim, εt, sığma) kaynakta yok; (v) ön tasarım ve ABC kutusu yok (Ö1'den fark).

## 13. Açık kalemler

| # | Karar/boşluk | Durum |
|---|---|---|
| D-1 | Kiriş grupları N&C (12 değişken) | KARAR (kaynakla tutarlı; iç Critic ONAY) |
| D-2 | Rüzgâr | **v0.3 İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler:** ana seri = N&C Tablo 1 × tributary kat kuvveti (§3.1), EDB vektörü duyarlılık; v0.2 kaydı: KARAR: EDB birincil (V0b öğe düzeyi), yedek spec kuralı; ana seri ön kayıtlı = EDB; duyarlılık ek materyal. **V0c (2026-11-22) revize önerisi, onay bekler:** öğe/düğüm eşlemesi çıkarıldı (kolon + çatı düğümü; Wx 56,10 kN, Wy 67,29 kN); EDB'de UY/RX/RZ kapalı olduğundan **Wy etkisiz** (taban FY 19,32 kN) → Wy için EDB birincil kaynak olamaz; Wx EDB ile tutarlı |
| D-3 | Diyafram/döşeme | **v0.3 İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler:** ana model rijit diyafram (3B, altı DOF), diyaframsız varyant ek materyal (§5.1); v0.2 kaydı: KARAR (V0b ile revize, onay bekler; V0c: tez EDB'si aktif DOF yalnız UX/UZ/RY = X–Z düzlem analizi, Wy için 3B sorusu D-8'de açık): ETABS kiriş çizgisel yük; **diyafram yok** (tez EDB'si; V0b: 27 düğüm FromShellObject, alan nesnesi 0); FEM = ETABS aynı işlem; rijit diyafram varyantı ek materyal |
| D-4 | Desen | KARAR: panel tabanlı (§5.2) |
| D-5 | Kiriş fc' | KARAR: ana {30, 40}; lifsiz 25–40 ek kol; kolon fc' 25–40 her ikisinde |
| D-6 | W katsayıları | KARAR: N&C esas; ACI varyantı ek materyal |
| D-7 | Üst kat ötelenme | KARAR + ön kayıt (§5.4) |
| B-1 | Şekil 1 okunamadı | KISMEN: EDB geometrisi (V0a); kolon yönelimi V0c ile kesinleşti (250 mm X / 300 mm Y); hat adı (A/B/C) eşleşmesi DOĞRULANAMADI |
| B-2 | Mesnet, birim ağırlık, öz ağırlık | VARSAYIM + duyarlılık; EDB D öz ağırlık çarpanı 1,00 (V0a); **V0d:** EDB beton γ = 23,563 kN/m³ (C30/C40), spec varsayımı 25 kN/m³; bizim model için karar bekler; çatı Dead çerçeve 11 anomalisi (12,000 ↔ 13,575) ST'ye sorulacak |
| B-3 | İki hakem turu | YAPILDI (§15); kod öncesi ikinci tur kampanya ön kaydında |
| B-4 | N&C Tablo 8 maliyet geri hesabı | YAPILDI, benzersiz değil (DOĞRULANAMADI; §3) |
| D-8 | Aktif DOF / Wy (V0c, V0d) | **İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler:** seçenek (i) tam 3B DOF (altısı etkin) + Wy etkin; (ii) tez gibi X–Z **reddedildi** (iki hakem; kaynak 3B ve x–y rüzgâr, kısıtlı DOF bilinen kusur). V0d ile genişledi: kusur yerçekimini de etkiliyor (Y kirişleri ankastre, kolon M2 = 0,00; DOĞRULANDI). Tez EDB'si **validasyon aracı değildir**; FEM doğrulaması FEM ↔ yeni kurulacak ETABS modeli (V2-a). İsteğe bağlı: tezin X–Z hatları düzlem çerçeve olarak yeniden çözümü ek bağlam. Durum: AÇIK (IA kararı) |
| D-9 | Yerçekimi yük yolu (YENİ, V0d) | **İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler:** (A) iki yönlü alan koruyan yük: 6 m kirişe trapez, 5 m kirişe üçgen, **orta hat kirişlerinde iki panel payı** (çift taraf); veya (B) tek yönlü (yük yalnız 6 m kirişlere). Hakem önerisi **A** (denge; tezin trapez/üçgen geometrisiyle aynı, fark: orta kirişlerde ikinci panel). Alan korunumu birim testi (Live 576,00 kN; Dead levha 1 227,6 kN). Beklenen risk: talep N&C B1 kesit kapasitesinin 1,7–2,3 katı (spec §3 elle) → kutu fizibilitesi pilotun ilk sorusu; post-hoc kutu genişletme yok. (B) ve tezin yük yolu (tek taraflı, %75) duyarlılık/ek materyal olabilir. Durum: AÇIK (IA kararı); V0d bulgusu (§3 düzeltmesi) sonrası seçilebilir |
| B-5 | ACI 6.4.3 / 6.6.4.5.4 madde alıntıları | `CODE_PROVISIONS_EVIDENCE.md` A-satırı bekler (DOĞRULANAMADI) |

## 14. Hakem turu kaydı

İç Critic: `Review_Round_Ex3_spec_ic.md` — KOŞULLU ONAY (Z-1…Z-10). Dış hakem: `Review_Round_Ex3_spec_dis.md` — KÜÇÜK REVİZYON (R1–R3). İkisi 2026-11-21'de parent tarafından çalıştırıldı.

**D-8 turu (2026-11-22):** `Review_Round_Ex3_D8_ic.md` — KOŞULLU ONAY; `Review_Round_Ex3_D8_dis.md` — KÜÇÜK-ORTA REVİZYON (parent tarafından çalıştırıldı). İkisi aynı yönde: D-8 (i), D-2 ana seri tributary, D-3 rijit diyafram, D-9 (A), Ö3 ikincil. **IA onayı yok.**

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
