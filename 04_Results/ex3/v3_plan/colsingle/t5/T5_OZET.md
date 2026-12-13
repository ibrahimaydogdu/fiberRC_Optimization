# T5 (narin kolon) ETABS turu: betimsel özet (2026-12-13)

Kaynak: `colsingle/t5/lu3,lu4,lu5` (IA, 2026-12-08 16:17–16:25, ETABS 22.6.0.4035). Büyütme = ETABS PMM zarfı momenti (Top/Bottom büyüğü) / girilen moment; ETABS D/C = `etabs_ratio_R`; lu = 1 m referansı `colsingle/full` (vaka 4, 6, 8, 20, 21: kısa kolon, δns payı ≈ %0–1,2).
Yorum yasağı: sonuç görüldükten sonra yazılmıştır; 'beklentiyle uyuştu' denmez (V3_HANDCALC_REPORT §6b). Betimseldir; havuzlanmış hüküm yok.

| vaka | tür | P kN | M3 gir | M2 gir | lu m | büyütme M3 | büyütme M2 | diğer eksen PMM momenti (e_min·δ; vaka 21'de M3, diğerlerinde M2) kN·m | ETABS D/C | D/C lu=1 m |
|---|---|---|---|---|---|---|---|---|---|---|
| 3 | T2a | 0.0 | 28.32 | 0.00 | 3 | 1.000 | – | 0.00 | 0.5043 | 0.5043 |
| 4 | T2a | 368.7 | 46.22 | 0.00 | 3 | 1.059 | – | 9.47 | 0.5703 | 0.5406 |
| 6 | T3 | 368.7 | 36.98 | 27.73 | 3 | 1.059 | 1.059 | – | 0.6318 | 0.5968 |
| 8 | T6 | 92.2 | 59.27 | 0.00 | 3 | 1.014 | – | 2.27 | 0.9075 | 0.8942 |
| 20 | T2a | 421.7 | 49.95 | 0.00 | 3 | 1.058 | – | 11.31 | 0.5424 | 0.5149 |
| 21 | T2b | 421.7 | 0.00 | 59.80 | 3 | – | 1.042 | 10.81 | 0.5323 | 0.5117 |
| 3 | T2a | 0.0 | 28.32 | 0.00 | 4 | 1.000 | – | 0.00 | 0.5043 | 0.5043 |
| 4 | T2a | 368.7 | 46.22 | 0.00 | 4 | 1.110 | – | 9.92 | 0.5989 | 0.5406 |
| 6 | T3 | 368.7 | 36.98 | 27.73 | 4 | 1.110 | 1.110 | – | 0.6657 | 0.5968 |
| 8 | T6 | 92.2 | 59.27 | 0.00 | 4 | 1.025 | – | 2.29 | 0.9193 | 0.8942 |
| 20 | T2a | 421.7 | 49.95 | 0.00 | 4 | 1.108 | – | 11.69 | 0.5687 | 0.5149 |
| 21 | T2b | 421.7 | 0.00 | 59.80 | 4 | – | 1.077 | 11.33 | 0.5516 | 0.5117 |
| 3 | T2a | 0.0 | 28.32 | 0.00 | 5 | 1.000 | – | 0.00 | 0.5043 | 0.5043 |
| 4 | T2a | 368.7 | 46.22 | 0.00 | 5 | 1.184 | – | 10.58 | 0.6382 | 0.5406 |
| 6 | T3 | 368.7 | 36.98 | 27.73 | 5 | 1.184 | 1.184 | – | 0.7143 | 0.5968 |
| 8 | T6 | 92.2 | 59.27 | 0.00 | 5 | 1.040 | – | 2.32 | 0.9351 | 0.8942 |
| 20 | T2a | 421.7 | 49.95 | 0.00 | 5 | 1.179 | – | 12.22 | 0.6041 | 0.5149 |
| 21 | T2b | 421.7 | 0.00 | 59.80 | 5 | – | 1.126 | 12.06 | 0.5778 | 0.5117 |

Gözlemler (betimsel): (1) P = 0 vakasında (3) büyütme 1,000 ve D/C lu'dan bağımsız (0,50429). (2) Diğer vakalarda büyütme lu ile artar; en büyüğü P = 369–422 kN vakalarında lu = 5 m'de 1,13–1,18. (3) Tek eksenli M3 vakalarında ETABS'in PMM zarfında ikinci eksende moment görünür (vaka 4: 9,47 / 9,92 / 10,58 kN·m; P·e_min = 8,94 kN·m'ın δns ile büyütülmüş hali), yani δns e_min momentine de uygulanıyor. (4) Küme düşük P/Pc'lidir (δ ≤ ≈1,2); δns'nin hızlandığı bölge (P/0,75Pc ≥ 0,5) ve D/C > 1 bu turda sınanmadı. (5) önceki Critic turunun (`Review_v3_cleanroom_t5_critic.md` B1; sonuç görüldükten sonra yazılmış, bu yüzden post-hoc) formül hesabı vaka 4 için (δ ≈ 1,06 / 1,10 / 1,18; βdns = 0) bu tablodaki 1,059 / 1,110 / 1,184 ile aynı mertebededir; karşılaştırma sonuç görüldükten sonradır, 'formülle tutarlı' hükmü sonraki ön kayıtlı tura (vaka 11, T9) bırakılır.
