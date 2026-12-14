# Program δns (F-NE / F-NS) ↔ ETABS büyütmesi (2026-12-13; betimsel)

Ön kayıt: `DELTANS_PREREG.md` (SHA-256 `8860e5d39a4e…`). Araç `Ex3DeltaNsChk` (donmuş T3 DLL; Ex2Model f7207d66…). ETABS büyütmesi = PMM zarfı momenti (Top/Bottom büyüğü) / girilen moment; βdns = 0, fc 40, lu girdi.

| vaka | eksen | P kN | lu m | ETABS büyütme | F-NE δ | F-NE sapma % | F-NS δ | lu/r | M1/M2=0 sınırı | not |
|---|---|---|---|---|---|---|---|---|---|---|
| 3 | M3 | 0.0 | 3 | 1.0000 | 1.0000 | +0.000 | 1.0000 | 33.3 | 34 |  |
| 4 | M3 | 368.7 | 3 | 1.0592 | 1.0592 | +0.000 | 1.0000 | 33.3 | 34 |  |
| 6 | M3 | 368.7 | 3 | 1.0592 | 1.0592 | -0.000 | 1.0000 | 33.3 | 34 |  |
| 6 | M2 | 368.7 | 3 | 1.0592 | 1.0592 | +0.000 | 1.0000 | 33.3 | 34 |  |
| 8 | M3 | 92.2 | 3 | 1.0142 | 1.0142 | -0.000 | 1.0000 | 33.3 | 34 |  |
| 20 | M3 | 421.7 | 3 | 1.0579 | 1.0579 | -0.000 | 1.0000 | 33.3 | 34 |  |
| 21 | M2 | 421.7 | 3 | 1.0419 | 1.0419 | -0.000 | 1.0000 | 28.6 | 34 |  |
| 3 | M3 | 0.0 | 4 | 1.0000 | 1.0000 | +0.000 | 1.0000 | 44.4 | 34 |  |
| 4 | M3 | 368.7 | 4 | 1.1102 | 1.1102 | +0.000 | 1.1102 | 44.4 | 34 |  |
| 6 | M3 | 368.7 | 4 | 1.1102 | 1.1102 | -0.000 | 1.1102 | 44.4 | 34 |  |
| 6 | M2 | 368.7 | 4 | 1.1102 | 1.1102 | -0.000 | 1.1102 | 44.4 | 34 |  |
| 8 | M3 | 92.2 | 4 | 1.0255 | 1.0255 | -0.000 | 1.0255 | 44.4 | 34 |  |
| 20 | M3 | 421.7 | 4 | 1.1079 | 1.1079 | +0.000 | 1.1079 | 44.4 | 34 |  |
| 21 | M2 | 421.7 | 4 | 1.0770 | 1.0770 | -0.000 | 1.0770 | 38.1 | 34 |  |
| 3 | M3 | 0.0 | 5 | 1.0000 | 1.0000 | +0.000 | 1.0000 | 55.6 | 34 |  |
| 4 | M3 | 368.7 | 5 | 1.1836 | 1.1836 | +0.000 | 1.1836 | 55.6 | 34 |  |
| 6 | M3 | 368.7 | 5 | 1.1836 | 1.1836 | -0.000 | 1.1836 | 55.6 | 34 |  |
| 6 | M2 | 368.7 | 5 | 1.1836 | 1.1836 | -0.000 | 1.1836 | 55.6 | 34 |  |
| 8 | M3 | 92.2 | 5 | 1.0404 | 1.0404 | +0.000 | 1.0404 | 55.6 | 34 |  |
| 20 | M3 | 421.7 | 5 | 1.1794 | 1.1794 | +0.000 | 1.1794 | 55.6 | 34 |  |
| 21 | M2 | 421.7 | 5 | 1.1258 | 1.1258 | +0.000 | 1.1258 | 47.6 | 34 |  |
| 10 | M3 | 553.0 | 4 | 1.1750 | 1.1750 | +0.000 | 1.1750 | 44.4 | 34 |  |
| 11 | M3 | 1198.2 | 4 | 1.4765 | 1.4765 | -0.000 | 1.4765 | 44.4 | 34 | SINIR DIŞI (O/S, δ>1,4) |
| 10 | M3 | 553.0 | 5 | 1.3033 | 1.3033 | -0.000 | 1.3033 | 55.6 | 34 |  |
| 11 | M3 | 1198.2 | 5 | 2.0171 | 2.0171 | -0.000 | 2.0171 | 55.6 | 34 | SINIR DIŞI (O/S, δ>1,4) |

**F-NE ≤ %0,1 ölçütü:** 25/25 hücre. **F-NS (muafiyetli)** F-NE'den farklı olan hücreler (muafiyet devrede, δ = 1): vaka 4 lu 3 M3, vaka 6 lu 3 M3, vaka 6 lu 3 M2, vaka 8 lu 3 M3, vaka 20 lu 3 M3, vaka 21 lu 3 M2.

Sınır: yalnız bu hücreler (C1/C2, fc 40, βdns = 0, Cm = 1, tek uç momenti); iki taraf aynı ACI 6.6.4.5 formülünü uygular → bağımsız doğrulama değil, uygulama tutarlılık kontrolü. Yasak çıkarımlar: DELTANS_PREREG §4.

**Hücre sayımı notu:** 25 hücrenin 3'ü vaka 3 (P = 0; δ = 1 trivial); anlamlı hücre 22 (T5: 18, T5b: 4). Ön kayıttaki "14 hücre" sayısı yanlıştı, `DELTANS_PREREG.md` §5'te düzeltildi. ETABS'e göre en büyük sapma ≈ %0,0002 (çözünürlük sınırı; ETABS PMM 4 ondalık).

**F-NS (muafiyetli) — Critic K1 DÜZELTMESİ:** yukarıdaki tablodaki F-NS sütunu mA = 0, mB = M varsayımıyla (M1/M2 = 0, sınır 34) hesaplandı; bu varsayım ETABS tek-kolon geometrisini (sabit moment, M1/M2 = −1, program sınırı 22) TEMSİL ETMEZ. Gerçek uç-moment oranıyla (`deltans_output_mAmB.csv`, SHA `456182c1…`) F-NS = F-NE 25/25 hücrede (lu/r ≥ 28,6 > 22; muafiyet devreye girmez). Dolayısıyla "lu = 3 m'de F-NS δ = 1" yalnız seçilen varsayımın sonucudur. F-NS'nin ETABS'ten ayrıştığı yer (lu/r ≤ 22 ya da farklı uç-moment oranları) bu araçla SINANMADI. **V3'teki %3,1–4,8 farkın muafiyetten kaynaklandığı bu araçla sınanmadı** (H1/H3 lu ve uç momentleri araçta yok; ETABS'siz H1/H3 gerçek uç momentleriyle F-NS hesabı açık iş).

**Ön kayıt SHA notu (K3):** başlıktaki `8860e5d3…` §5 öncesi sürümdür; güncel `4ed9895b…` (§5 sonrası, kurallar aynı). "Koşudan önce yazıldı" beyan edilir, kanıtlanamaz. Ek materyal cümlesi (Critic K5): "DLL'deki F-NE, ACI 318-14 6.6.4.5 (Cm = 1, βdns = 0) ile 22 hücrede ETABS 22 büyütmesiyle çözünürlük sınırında (≤ %0,0003) aynıdır; C1/C2, fc 40, sabit moment geometrisi." Bağımsız doğrulama değil; F-NS kapsam dışı.
