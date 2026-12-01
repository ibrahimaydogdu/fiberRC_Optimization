# PCR-28/29a sonrası çevrimdışı sınır testleri: 863 tasarım (2026-11-22)

Etiket: PROGRAM (çevrimdışı değerlendirme); ETABS kullanılmadı; optimizasyon yeniden koşulmadı; donmuş ikililer ve kaynaklar değişmedi; ana metne giriş yok (Critic + IA onayı gerekir). Girdi: iç Critic ve dış hakem Review_Round_PCR28_29a (öncelik 2). Çıktı bir **kayıtlı 863 nihai tasarım** için üst-sınır değerlendirmesidir; arama yeniden koşulsaydı sonuç bilinmez; "optimum değişmez" yazılamaz.

## 1. Yöntem
- Araç: `03_Code_Execution/program_work/Ex1ShearBounds/` (yeni klasör; `Ex1ShearFix/bin/Run/FemRcModelFix.dll` salt-okunur başvuru, yani 28a + 29a varsayılan; kopya değişmedi). Aynı 863 vektör (`selection/all_runs.csv`, T = 0 alt kümesi, tekilleştirilmiş), 3 452 kiriş grubu.
- Kullanım u = (gerekli Av/s) / (sağlanan Av/s). Sağlanan = 2 kol Ø10 (157,08 mm²) / **kayıtlı tasarımın** seçilmiş aralığı (sargı ve orta bölge ayrı). u > 1, yeni bir kayma ihlali (T > 0) demektir; ezilme g = (Ve/φ - Vc)/(0,66 √f'c bw d) - 1 > 0 ihlal.
- Çıktı BASE satırı, `shearfix/reeval_summary.md` ile aynı en büyük kullanımı verir (0,839): araç tutarlı.

| Varyant | Tanım |
|---|---|
| BASE | 28a (kiriş bazlı ZeroVc), gravite (1+ez)G+Q+0,2S |
| VC0 | Vc = 0 her kirişte. **Sargı bölgesi:** ACI 18.6.5.2 kapsamı. **Orta bölge:** Vc = 0 ACI'de bir gereklilik değil, kapsam dışı uç sınır; yalnız "bölgeden bağımsız üst sınır" istendiği için gösterilir |
| GRAV | Gravite 1,2G + 1,0Q + 0,2S (ZeroVc yine kiriş bazlı) |
| SC | BASE gereksinimi ÷ 0,889 (O1-P'de ETABS/program Av/s oranlarının en küçüğü 0,889; ölçek varsayımı, ETABS tanımı doğrulanmadı) |
| ALL | Sargıda Vc = 0 her kirişte, orta bölgede Vc korunur, gravite 1,2/1,0/0,2, ÷ 0,889 (birleşik, ACI'ye uygun en kötü kombinasyon) |

## 2. Sonuçlar (863 tasarım; tasarım başına en büyük u; `bounds_per_design.csv`, `bounds_groups.csv`)

| Varyant | Sargı u maks. | Sargı u > 1 | Orta bölge u maks. | Orta u > 1 | Ezilme g maks. | Ezilme g > 0 |
|---|---|---|---|---|---|---|
| BASE | 0,839 | 0/863 | 0,655 | 0/863 | -0,594 | 0 |
| VC0 (sargı + orta Vc = 0) | 0,839 (BASE ile aynı) | 0/863 | 1,929 (kapsam dışı uç) | 863/863 (3 452 grup) | -0,356 | 0 |
| GRAV 1,2/1,0/0,2 | 0,855 | 0/863 | 0,663 | 0/863 | -0,586 | 0 |
| SC (÷ 0,889) | 0,944 | 0/863 | 0,737 | 0/863 | -0,594 | 0 |
| **ALL (birleşik)** | **0,962** | **0/863** | **0,746** | **0/863** | -0,340 | 0 |

- **Sargı bölgesinde Vc = 0 her kirişte:** 0,839 en büyük u (en kötü grup `phase2/plain_C/YAKO_plain_fr1.00_run01.csv`, By_S12; VC0 değeri BASE ile aynı: sargı bölgesi en kötü grubunda BASE zaten Vc = 0 veya etriye aralığı detay sınırıyla belirleniyor, nedeni ayrıştırılmadı), 863 tasarımın hiçbirinde T > 0 yok. Sonuç eşik tanımından (28b, gravite kesmesi, 0,46-0,53 eşik duyarlılığı) bağımsızdır: ZeroVc'nin tüm kirişlerde tetiklendiği en kötü durumu kapsıyor. Yani 28b'ye bağımlılık ortadan kalktı (yalnız sargı bölgesi için).
- **Orta bölgede Vc = 0 uç sınırı** her tasarımda u > 1 verir (maks. 1,93); bu ACI 18.6.5.2'nin gerektirdiği bir durum değildir (Vc = 0 yalnız plastik mafsal bölgesinde, 2h uzunlukta), "tüm kirişte her yerde Vc = 0" bir güvenlik sınırı olarak yorumlanmamalıdır. ACI uyumlu birleşik sınır ALL'dır.
- **ALL (birleşik, ETABS ölçekli):** sargı bölgesi en büyük u = 0,962 (lifsiz 0,962; lifli 0,956); orta bölge 0,746; ezilme g maks. -0,340. Ölçek ÷ 0,889 en küçük O1-P oranıdır; tek bir tasarım (O1-P) için türetilmiş yaklaşık sınırdır, genel değildir. Marj ≈ %3,8 (1 - 0,962). İç Critic'in elle sınırı (0,944) ile uyumludur; GRAV ve Vc = 0 eklenince 0,962.
- **Kampanya en iyileri (BASE → ALL, sargı / orta u):** lifsiz BTO tüm-boyut A run29 (O1-P): 0,596 → 0,684 / 0,438 → 0,493; lifli ATO tüm-boyut A run17: 0,599 → 0,687 / 0,462 → 0,550; lifli 0 TL/kg BTO run10: 0,602 → 0,693 / 0,492 → 0,584. T = 0 korunur.
- Hiçbir varyantta u > 1 yok (VC0 orta bölge uç sınırı dışında) → T > 0 üreten tasarım yok.

## 3. Birleşim kesmesi (JT) üst sınırı
`jt_offline/jt_offline_863.csv` (ETABS-uyumlu ABC varyantı, ELLE yeniden kodlama; ABC 19 stres tasarımına uydurulmuş ters çözümdür, ÇIKARIM) 863 tasarımın tamamında en büyük oran **0,9676** (`phase2/fibre_A/ATO_fibre_fr1.00_run25.csv`, J114x). ELLE hatası ±%2,12 uygulanınca üst sınır 0,9676 × 1,0212 = **0,9881** (lifli); lifsizde 0,9733. n > 1: 0/863; > 0,98: 1; > 0,95: 3 tasarım. Marj ≈ %1,2: kuşatma sınıfı (29a), kolon kesmesi sınırı ve katsayı ölçeği birlikte alınmış olsa da JT oranı < 1 kalır, **ama marj ince**. Bu sınır yine kayıtlı noktalar içindir; (b) ΣMnc sınırı ETABS'te belgelenmemiş bir çıkarımdır ve ETABS ile yeniden doğrulanmadı. Dosya: `jt_upper_bound_per_design.csv`.

## 4. Okuma ve sınırlar
- Kayıtlı 863 nihai tasarım için tüm sınır varyantlarında T > 0 yok; en dar marjlar: JT ≈ %1,2 (üst sınır), sargı etriyesi ≈ %3,8 (ALL).
- Bu sınırlar yalnız modellenen mekanizmaları kapsar: ÷ 0,889 O1-P tek tasarımından, gravite 1,2/1,0/0,2 tek alternatif tanım, ELLE JT hatası 19 tasarımlık uydurmadan. ETABS'te gerçek değerler farklı olabilir; ETABS yeniden tablosu (O1-P) yapılmadı.
- Mpr (28d: sağlanan As) ve fyt (28c) farkları ayrıca kapsanmadı (÷ 0,889 oranı fyt farkını örtük içerir, ayrıştırılmaz).
- Kiriş eksenel koşulu (18.6.5.2) kodlanmadı; Vc = 0 sınırı bunu zaten muhafazakâr yönde kapsar.
- Koşu başına tek nihai nokta; arama yolu, 86 uygunsuz biten koşu ve Faz 1 kapsam dışı.
- "Bağımsız doğrulama" denmez: aynı program ailesi (FemRcModelFix), aynı okuma.

## 5. Dosyalar
`bounds_groups.csv` (17 260 satır: 863 tasarım × 4 grup × 5 varyant), `bounds_per_design.csv`, `jt_upper_bound_per_design.csv`, `analysis_output.txt`, `analyze_bounds.py`, `SHA256SUMS_bounds.txt`. Kod: `03_Code_Execution/program_work/Ex1ShearBounds/` (`Program.vb`, `Ex1ShearBounds.vbproj`; derleme `dotnet build -c Release -o bin`; çalıştırma `bin/Ex1ShearBounds.exe --list 04_Results/ex1_v3/selection/all_runs.csv --out 04_Results/ex1_v3/pcr28/bounds/bounds_groups.csv --dop 6`).
