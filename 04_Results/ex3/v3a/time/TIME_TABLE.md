# V3a: FE (Ex3Problem.Evaluate) sure olcumu (FEM; tek makine, tek surec, 8 mantiksal cekirdek; 7 tekrar medyan, 1 isinma; 2 tur)

Etiket: FEM-SURE. Betik `tools/v3a_time_table.py`; ham `time/<kol>/time_r{1,2}.csv`. Olcum sirasinda baska agir surec (ETABS) calismiyordu. Kampanya butce karari K4(b) icin.

| tasarim | bayrak kapali (= T2) | NoNonSwayExemption | IncludeDD | ikisi acik | dd/kapali | noex/kapali |
|---|---|---|---|---|---|---|
| mid | 86.4 ms | 108.0 ms | 122.2 ms | 158.0 ms | 1.41 | 1.25 |
| big | 66.8 ms | 64.1 ms | 86.9 ms | 84.4 ms | 1.30 | 0.96 |
| min | 58.8 ms | 55.9 ms | 79.1 ms | 81.5 ms | 1.34 | 0.95 |
| ort | 64.5 ms | 66.7 ms | 84.8 ms | 85.9 ms | 1.31 | 1.03 |
| 3_1_3_0_1_1_1_2_0_0_0_1 | 64.6 ms | 85.8 ms | 83.5 ms | 114.3 ms | 1.29 | 1.33 |
| 4_0_3_0_0_5_0_1_0_0_0_1 | 64.9 ms | 63.2 ms | 84.9 ms | 84.5 ms | 1.31 | 0.97 |
| 4_0_3_0_1_1_0_1_0_0_0_1 | 65.7 ms | 63.8 ms | 85.4 ms | 86.1 ms | 1.30 | 0.97 |
| 4_0_3_0_1_1_1_0_0_0_0_2 | 63.7 ms | 64.1 ms | 86.4 ms | 86.2 ms | 1.36 | 1.01 |
| 4_0_3_0_1_1_1_1_0_0_0_0 | 64.4 ms | 64.4 ms | 86.0 ms | 85.3 ms | 1.33 | 1.00 |
| 4_0_3_0_1_2_0_1_0_0_0_0 | 63.3 ms | 60.0 ms | 87.8 ms | 88.4 ms | 1.39 | 0.95 |
| **toplam (10 tasarim)** | 663.0 ms | 695.9 ms | 886.9 ms | 954.6 ms | **1.338** | **1.050** |

Toplam oranlar: dd/kapali = 1.338 (+%33.8), noex/kapali = 1.050 (+%5.0), ikisi/kapali = 1.440 (+%44.0). Tur 1 ve tur 2 toplamlari ayri: off r1 661.6 ms; off r2 664.3 ms; noex r1 692.1 ms; noex r2 699.7 ms; dd r1 900.8 ms; dd r2 873.1 ms; both r1 947.5 ms; both r2 961.6 ms

**K4(b) esigi (hakem): FE suresi artisi <= %10.** Olcum: dd +%33.8 -> esigi ASIYOR; karar IA'ya sorulur (kampanya butcesi; dd yalniz nihai optimum kontrolu olarak da kullanilabilir: hakem V2f dis §2(1)). noex +%5.0 (<= %10).

Sinirlama: kampanya FE suresi Analysis3D + Ex3Evaluator toplamidir; kampanyada rastgele x ve G/W oturumlari ve kolon/kiris tasarimi ayni; olcum 10 tasarimda, yalniz bu makinede. FE basina sure kampanyada (YAKO/BTO/ATO) farkli x dagiliminda degisebilir.
