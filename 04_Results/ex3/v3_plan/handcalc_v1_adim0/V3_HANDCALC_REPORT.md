# V3 kolon el hesabı: Adım 0 (program ↔ el hesabı; ETABS turu BEKLİYOR). BULGU DEĞİL; Critic + IA onayı bekler.

Üreten: `03_Code_Execution/tools/v3_handcalc_col.py`; veri: `handcalc_results.csv` (156 vaka), `tests_input.csv`, `tests_out/colcap.csv` (program), `probe_out/`. Program tarafı: mevcut `Ex3ColCap.exe` (V2f aracı; program kodu DEĞİŞMEDİ). Plan: `03_Code_Execution/V3_HANDCALC_PLAN.md` (§3b, Adım 0).

## 1. Yöntem
- 4 tasarım (V3-4 `6,0,3,0,1,1,1,2,0,1,1,3`; `mid`; `big`; `ort`) × 3 kolon grubu (C1–C3) = 12 kesit (b×h, fc, N çubuk, Ø programın ColCap çıktısından). 156 vaka: T1 saf eksenel (e_min devrede), T2a/T2b tek eksenli M3/M2, T3 çift eksenli, T6 φ geçişi (M ≈ 0,9 kapasite). Yük şiddetleri el hesabı kapasitesine oranlı.
- Üç D/C: **PROGRAM** (Ex3ColCap, δ = 1, e_min dahil); **EL-TANIM** (programın D/C tanımı: iki eksenli doğrusal toplam, radyal ölçek; ACI 318M-14 22.2 / 22.4.2.1 / 21.2.2 ile bağımsız Python kodu); **EL-YÜZEY** (gerçek P-Mu-Mv yüzeyi, fiber integrasyon, eğik tarafsız eksen, radyal OL/OC; ETABS tanımına yakın).

## 2. Sonuçlar (betimsel)
| Vaka | n | PROGRAM / EL-TANIM | PROGRAM / EL-YÜZEY | EL-TANIM / EL-YÜZEY |
|---|---|---|---|---|
| T1 saf eksenel (e_min) | 36 | 1,0000–1,0093 | 1,0000–1,0093 | 1,0000 |
| T2a tek eksenli M3 | 36 | 0,9976–1,0019 | 1,0000–1,1675 | 1,0000–1,1673 |
| T2b tek eksenli M2 | 36 | 0,9976–1,0017 | 1,0000–1,1735 | 1,0000–1,1729 |
| T3 çift eksenli | 24 | 1,0001–1,0015 | 1,0625–1,1794 | 1,0622–1,1791 |
| T6 φ geçişi | 24 | 1,0000–1,0001 | 1,0282–1,1104 | 1,0282–1,1103 |

- **Program ↔ el hesabı (programın kendi tanımıyla):** 156 vakanın hepsinde fark −%0,24 … +%0,93 (≤ %1 ön kayıt eşiği; > %1 sapma 0). En büyük sapma +%0,93 (T1, C3; Pn,max sınırına yakın örnekleme aralığı olabilir, DOĞRULANMADI).
- **Program ↔ gerçek yüzey:** program her vakada yüzey D/C'sine eşit ya da büyük (1,000–1,179). Fark iki eksenli yüklerde (T3: 1,06–1,18) ve tek eksenli yükte e_min'in diğer eksene eklendiği durumda (T2: ≤ 1,17) ortaya çıkıyor. V3-4 kesitleri alt kümesi: T3 EL-TANIM/EL-YÜZEY 1,117–1,179 (n = 6), T2a 1,000–1,159 (n = 9).
- **Okuma:** programın iki eksenli doğrusal toplamı, fiber yüzeyine göre muhafazakâr yönde ve bu test kesitlerinde %18'e kadar. Bu, V3'te gözlenen program > ETABS yönlü farkın bir bileşenini açıklayabilir (hipotez; ETABS'in yüzeyinin burada kullanılan fiber yüzeye eşit olduğu DOĞRULANMADI). V3-4'teki en büyük oran 1,26 bu testlerdeki en büyük orandan (1,179) büyük: kalan kısım (≈ 7 puan) bu testlerle açıklanmadı (δns/e_min kombinasyonu, ETABS tasarım tercihleri, ETABS yüzeyi olabilir).
- **e_min mekaniği:** program e_min'i bir eksende, tek tek uygular (max(a, b)); tek eksenli talepte diğer eksene e_min momenti ekleyen varyant (b) iki eksenli doğrusal toplamla birleşir. PROGRAM ile EL-TANIM bunu aynı üretiyor (T2: 0,9976–1,0019).

## 3. Sınırlar (yapılamaz iddialar)
- "Program doğrulandı" DENMEZ. Bağımsızlık sınırı: el hesabı betiğini programın kaynağını okuduktan sonra aynı ajan yazdı; φ eğrisi, β1, εcu, Pn,max, e_min ACI maddelerinden kodlandı, ancak ortak yanlış anlama riski vardır. Azaltıcılar: IA'nın Excel/el kontrolü, ETABS tek-kolon turu.
- Bar yerleşimi (örtü 60 mm bar ağırlık merkezine, çevre deseni) programın kuralıyla aynı alındı; girdi kabulüdür, hesap değildir. ETABS'in kullandığı yerleşimle (ETABS NR3/NR2 = 2) aynı olduğu V2f/V3a'da okunmuştur (4 köşe çubuğu).
- Bu raporda ETABS D/C YOKTUR. "Program ETABS'ten muhafazakâr" veya "farkın nedeni budur" denmez; ETABS yüzeyiyle karşılaştırma Adım 0'ın ETABS turudur (`etabs_single_column_cases.csv`, 40 vaka; IA'nın ETABS oturumu).
- T5 (narin kolon, δns) ve T7 (farklı çubuk sayısı, ayrıca) kapsanmadı; ColCap δ = 1 kullanıyor. Tasarım havuzundan yalnız 4 tasarımın kesitleri; keyfi kesit/ρ taranmadı.
- Fiber yüzey 72 açı örneklemesi, radyal ölçek bisection 26 adım; yüzey D/C hassasiyeti ≈ %0,1–0,5 (HESAP tahmini, ayrıca ölçülmedi).
- 156 vaka bağımsız 156 kanıt değildir (aynı 12 kesit; yükler orantılı).

## 4. Sıradaki adımlar
1. Critic turu (bu rapor + betik); IA'nın Excel/el kontrolü (3–4 vaka).
2. ETABS tek-kolon turu: `etabs_single_column_cases.csv` (40 vaka; V3-4 kesitleri + mid C2). Araç yazımı (ETABS OAPI, tek çubuk eleman, uç kuvvet) program kodunu değiştirmez; IA oturumu gerekir.
3. ETABS ile fark çıkarsa: ETABS tasarım tercihleri dökümü (φ, e_min, PatLLF), ETABS yüzeyi ↔ fiber yüzey.
4. Programa "Safety Error" ya da yüzey tabanlı kapasite (PCR) kararı IA'nındır; bu rapordan otomatik çıkmaz.
