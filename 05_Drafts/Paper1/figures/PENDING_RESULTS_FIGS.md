# Bekleyen sonuç şekilleri (6 ve 7): şablon durumu

Şablonlar: `figures/Fig06_fibre_threshold_TEMPLATE_{EN,TR}`, `figures/Fig07_cost_vs_FE_TEMPLATE_{EN,TR}` (üretici: `figures/_src/make_fig06_07_templates.py`). Hiçbir veri çizilmemiştir; eksen sınırları ve tikler (7a ve 7b'nin FD ekseni hariç) boş bırakılmıştır; sentetik veri yok.

| Şekil | Çizilecek veri | Kaynak (proje köküne göre) | Açılış kapıları |
|---|---|---|---|
| 6 | Kesite göre lif birim fiyat eşiği (TL/kg), Örnek 1, kesit sabit | `04_Results/fibre_breakeven/fibre_breakeven.csv`, `fibre_breakeven.md`; ayrıca `04_Results/ex2/analysis4/`, `04_Results/ex2_analysis_campaign4.md` | Critic; eşik "hesabın alt sınırı" olarak anlatılır (03_Results_EN.md §3.2.3). Eşik değerleri ve (isteniyorsa) 90 TL/kg ana senaryo referans çizgisi csv'den okunur, elle yazılmaz |
| 7(a) | FD'ye göre ortanca en iyi maliyet; kollar (A, C, PD-kutu) × yöntem × senaryo; n = 30; ≤ 10 000 FD; ön tasarım FD'leri dahil | `04_Results/phase2/` (koşu günlükleri), `04_Results/phase3/`; özet: `04_Results/phase2_stats.md`, `04_Results/phase3_stats.md` | Critic + IA; hangi kolların ana sonuç, hangilerinin kontrol/duyarlılık kolu olduğu yazar kararı (Yöntem §2.3.4, [IA/ST]) |
| 7(b) | 10 000 / 20 000 / 30 000 FD kontrol noktaları, n = 10 (YAKO; ATO varsa) | `04_Results/phase3/maxfe_decision_20k.txt`, `04_Results/phase3_stats.md` (Bölüm 1) | Critic + IA; n = 10 serisi n = 30 serisiyle aynı panelde verilmez (bu yüzden ayrı panel); "düzleşme/oturma/optimum" iddiası yok |

Çizim kuralları (kapılar açıldığında): veriler yalnız betikle csv/günlükten okunur (elle yazım yok); birim başlıkta (TL, FD); renk körü paleti ve gri tonlama okunurluğu; koşu kaydındaki program sürümü ve tohum aralığı alt yazı notunda; `make_fig06.py`/`make_fig07.py` (şablon betiğinden türetilecek) girdi dosyalarının SHA-256 değerlerini günlüğe yazar. Şablon dosya adlarındaki `_TEMPLATE` eki gerçek şekillerde kalkar (`Fig06_fibre_threshold_EN` vb.).
