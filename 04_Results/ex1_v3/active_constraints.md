# Ö1 V3 — Kademe 1b aktif-kısıt marj tablosu (ETABS'siz; 2026-11-22, Claude Code fork; TASLAK, Critic/IA onayı yok)

**Etiket:** tüm sayılar PROGRAM (donmuş `phase3_bin` DLL: FemRcModel `c1a95951…`, FemCore `8da9dfd2…`, RcCore `14f84b75…`; `EtabsEx1_V3/frozen/`). ETABS açılmadı. **Marj = −g** (g ≤ 0 uygun; marj 0 = sınırda; 0,05 altı "aktif" okunur). Plan §2a "aktif kısıt kontrolü" yükümlülüğünün karşılığıdır; eşik/kapı dosyaları değişmedi.

**Araç ve neden yeni:** `EtabsEx1_V3 --mode evalonly` yalnız grup ihlalini yazar (`VIOL`; `Penalty.GroupViolation` ile 0'a kırpılmış) → marj vermez. Bu yüzden yeni, ayrı klasörde `03_Code_Execution/program_work/Ex1Margins/` (`Program.vb`, SHA-256 `2efbb36b…f267`; ikili `bin/Release/Ex1Margins.exe` `f430f374…d110`) donmuş DLL'leri aynı çağrı sırasıyla (`Ex1Evaluator.Evaluate` + `ColumnShear/BeamShear/Checks/JointShear/Stability`) yeniden çalıştırır ve ham g'yi yazar. **Doğrulama:** beş tasarımın maliyet ve T değerleri kaynak CSV ile tüm basamaklarda aynı (P 1386277,2947439728; F1 1444923,7820063266; P2 1410278,2310778257; L0 1393165,1786619541; Z1 1432683,0195813044 = evalonly çıktısı). Ham dosyalar: `margins/<kod>.txt`, `margins/all_margins.csv`, `margins/SHA256SUMS_margins.txt`.

## 1. Kademe 1 tasarımları: kısıt marjları (en kritik eleman/grup/birleşim)
| Kısıt | O1-P | O1-F1 | O1-P2 | O1-Z1 | O1-L0 | Durum |
|---|---|---|---|---|---|---|
| ACI 18.8.2.3 kolon boyutu ≥ 20 db (kiriş donatısı) | 0,0000 | 0,0000 | 0,0000 | 0,0000 | 0,0000 | **sınırda (5/5)** |
| B1 kiriş bw ≥ 250 mm | 0,0000 | 0,0000 | 0,0000 | 0,0000 | 0,0000 | **havuz alt sınırı (bw = 250)** |
| ACI 6.6.4.3 stabilite Q ≤ 0,05 (Q değeri) | 0,0109 (0,04945) | 0,0421 | 0,0039 | 0,0421 | 0,0086 | **aktif (P, P2, L0)** |
| A5 güçlü kolon ΣMnc ≥ 1,2 ΣMnb | 0,0212 | 0,1459 | 0,0518 | 0,1937 | 0,0212 | **aktif (P, L0); F1/Z1 değil** |
| A3 kolon ρ ≥ %1 | 0,1943 | 0,0053 | 0,0451 | 0,0053 | 0,0451 | F1/Z1'de sınıra yakın |
| C1a kolon etriye aralığı ≥ 50 mm | 0,2071 | 0,0900 | 0,0647 | 0,0900 | 0,0647 | orta |
| C1f birleşim kesmesi | 0,2640 | 0,3317 | 0,2210 | 0,3317 | 0,2520 | aktif değil |
| P-M iki eksenli D/C − 1 | 0,5442 | 0,6406 | 0,5977 | 0,6406 | 0,5458 | **aktif değil (D/C ≤ 0,46)** |
| C2 ötelenme (drift) | 0,6922 | 0,6461 | 0,6551 | 0,6461 | 0,6675 | aktif değil |
| C1e kiriş kesme ezilmesi | 0,6858 | 0,6846 | 0,7269 | 0,6846 | 0,6589 | aktif değil |
| C1c kolon kesme ezilmesi | 0,6003 | 0,6012 | 0,5807 | 0,6012 | 0,6153 | aktif değil |
| ACI 18.7.5.2(e) kolon hx | 0,5286 | 0,4571 | 0,2000 | 0,4571 | 0,2000 | aktif değil |
| A2 kolon eksenel Nd/(0,4 fck Ac) | 0,3997 | 0,5433 | 0,4835 | 0,5433 | 0,4005 | aktif değil |
| B7 kiriş ρ ≤ %2 | 0,6154 | 0,4747 | 0,4512 | 0,4747 | 0,6064 | aktif değil |
| B2 h ≥ 300 / h ≤ 3,5 bw / bw ≤ h + bc; kolon A1 ve en-boy | ≥ 0,14 | ≥ 0,14 | ≥ 0,14 | ≥ 0,14 | ≥ 0,20 | aktif değil |
İkili kısıtlar (B7 ε_t ≥ 0,004; C1d etriye aralığı ≥ 50 mm): 5/5 tasarımda sağlanıyor (−1); marj tanımsız.

**Okuma (ÇIKARIM):** Kademe 1'de **sınırı belirleyen** kısıtlar Q, güçlü kolon (P, L0), kolon boyutu ≥ 20 db ve havuz alt sınırlarıdır. Kolon P-M kısıtı, birleşim kesmesi, ötelenme ve kesme ezilmesi **aktif değildir**; kolon boyutları kesit dayanımıyla değil boyut/birleşim/Q kuralları ile belirleniyor.

## 2. Kampanya geneli (863 T = 0 tasarım; `all_T0_margins.csv`, SHA-256 `371b541c…fcd37`)
`selection/all_runs.csv` içindeki T = 0 koşuların tekil (fibre, x) vektörleri (863) c1a95951 ile yeniden değerlendirildi (Faz 2 vektörleri dahil; 10 `fibre_price0` dosyası fiyat 90 TL/kg ile değerlendirildiği için maliyet sütunu dosya maliyetinden farklıdır; marjlar fiyattan bağımsız). **Dikkat:** havuz-içi tüm uygun tasarımlar değil, yalnız optimizasyonların bulduğu tasarımlardır.

| Kısıt | en küçük marj (863 tasarım) | Yorum |
|---|---|---|
| P-M D/C | 0,4530 (maks 0,7114) | **hiçbir tasarımda D/C 0,547'yi geçmiyor** |
| Ötelenme | 0,5453 | aktif değil |
| Kiriş kesme ezilmesi | 0,6289 | aktif değil |
| Kolon kesme ezilmesi | 0,4134 | aktif değil |
| Birleşim kesmesi | 0,0357 (3 tasarım < 0,10) | az sayıda tasarımda aktif |
| Q | 0,0000 (485 tasarım < 0,01) | çoğu tasarımda aktif |
| Güçlü kolon | 0,0003 (112 tasarım < 0,02; 56 < 0,0125; 194 < 0,025) | sık aktif |

## 3. Plan §2a kuralı: "aktif olmayan ana kısıt varsa, aktif olduğu en ucuz T = 0 tasarımı ekle"
| Kısıt | Aday | Durum |
|---|---|---|
| Birleşim kesmesi (marj < 0,10) | en ucuz **lifsiz**: `phase3/20k/plain_A/ATO_plain_fr1.00_run03.csv`, **1 456 817,10 TL**, JS 0,0937 (aynı zamanda SCWB 0,0095, Q 0,0013; P-M 0,4746). Lifli en ucuz: `phase2/fibre_A/ATO_fibre_fr1.00_run25.csv`, 1 439 302,74 TL, JS 0,0357 (SCWB 0,0320, Q 0,0031). Lifsiz ikinci: `phase2/plain_A/YAKO_plain_fr1.00_run25.csv`, 1 477 549,08 TL, JS 0,0502 | **aday listesi; ETABS koşusu yapılmadı** (öneri: `ATO run03` lifsiz + gerekirse lifli run25) |
| Güçlü kolon (marj < 0,01) | ATO run03 (yukarıdaki; marj 0,0095), Q ve SCWB birlikte | aynı aday |
| P-M D/C, ötelenme, kiriş/kolon kesme ezilmesi | **kampanya verisinde böyle tasarım yok** (en küçük marjlar 0,453 / 0,545 / 0,629 / 0,413) | aday **bulunamadı**; sınamak için kolonları/kirişleri küçülten zorlama testi gerekir (ayrı PCR/stres kampanyası; "uygunluk" iddiası olmadan). Kampanya verisiyle bu kısıtların V3'te sınanamayacağı makalede açıkça yazılır |

**Sınırlar:** program-içi marjlar; ETABS-doğrudan değildir. Kısıt grubu içi tek en kötü eleman gösterilir. Q ETABS'te doğrudan çıktı değil (V3-Q: ETABS çıktısından son-işlem). Bu tablo "kısıtlar ETABS'te de aktiftir" demez.
