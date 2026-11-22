# Ö1 V3 test A — SCWB ΣMnc / ΣMnb ayrımı (kiriş donatısı ×1.2)
Girdi: taban F:\My Drive\MyProjects\Makale Çalışmaları\2027\SedaDoktora3\04_Results\ex1_v3\followup_etabs\P_rep\console_all.txt ; ölçekli F:\My Drive\MyProjects\Makale Çalışmaları\2027\SedaDoktora3\04_Results\ex1_v3\followup_etabs\P_asscale_1.2\console_design.txt. ETABS-DOĞRUDAN yalnız ETABS ORANI (BC = ΣMnc/ΣMnb); ΣMnb ELLE (φ=1, fy=420, d = h − 60, ACI dikdörtgen blok); ΣMnc ima edilen değer = ÇIKARIM.

Eşleşen (birleşim × yön) sayısı: 96 (48 birleşim).
- ELLE ΣMnb ölçek oranı (ölçekli/taban), min / medyan / max: 1.1882 / 1.1937 / 1.1938
- ETABS BC oranı ölçekli/taban, min / medyan / max: 0.8373 / 0.8403 / 0.8830   (ETABS ΣMnb ≈ ELLE ise bu değer ≈ 1 / Mb_ratio olur)
- İma edilen ETABS ΣMnc (ölçekli) / (taban), min / medyan / max: 0.9995 / 0.9996 / 1.0506   (1,000 ⇒ ETABS ΣMnb, ELLE ΣMnb ile aynı ölçeklenir ⇒ taban farkı ΣMnc tarafında)
- İma edilen ETABS ΣMnc (taban) / PROGRAM ΣMnc, min / medyan / max: 0.9631 / 0.9851 / 0.9959   (ETABS ΣMnb = ELLE varsayımıyla; 1,000'dan sapma = ΣMnc farkı)

| birleşim | eşleme | BC taban | BC ölçekli | ELLE ΣMb taban kN·m | ELLE ΣMb ölçekli | ima ΣMc taban | ima ΣMc ölçekli | PROGRAM ΣMc | ölçekli/taban | ima(taban)/PROGRAM |
|---|---|---|---|---|---|---|---|---|---|---|
| J324 | maj=y | 2.198 | 1.850 | 87.7 | 104.2 | 192.7 | 192.7 | 200.0 | 1.0002 | 0.9631 |
| J304 | maj=y | 2.198 | 1.850 | 87.7 | 104.2 | 192.7 | 192.7 | 200.0 | 1.0002 | 0.9631 |
| J004 | maj=y | 2.198 | 1.850 | 87.7 | 104.2 | 192.7 | 192.7 | 200.0 | 1.0002 | 0.9631 |
| J024 | maj=y | 2.198 | 1.850 | 87.7 | 104.2 | 192.7 | 192.7 | 200.0 | 1.0002 | 0.9631 |
| J003 | maj=y | 4.537 | 3.819 | 87.7 | 104.2 | 397.7 | 397.8 | 412.7 | 1.0002 | 0.9637 |
| J303 | maj=y | 4.537 | 3.819 | 87.7 | 104.2 | 397.7 | 397.8 | 412.7 | 1.0002 | 0.9637 |
| J114 | maj=y | 1.290 | 1.139 | 143.1 | 170.2 | 184.6 | 193.9 | 185.3 | 1.0503 | 0.9959 |
| J214 | maj=y | 1.290 | 1.139 | 143.1 | 170.2 | 184.6 | 193.9 | 185.3 | 1.0503 | 0.9959 |
| J113 | maj=y | 2.722 | 2.288 | 143.1 | 170.2 | 389.6 | 389.4 | 392.4 | 0.9996 | 0.9927 |
| J213 | maj=y | 2.722 | 2.288 | 143.1 | 170.2 | 389.6 | 389.4 | 392.4 | 0.9996 | 0.9927 |
