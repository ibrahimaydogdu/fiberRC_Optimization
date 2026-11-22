# Ö1 V3 takip analizi — O1-P-asscale1.2 (günlük: F:\My Drive\MyProjects\Makale Çalışmaları\2027\SedaDoktora3\04_Results\ex1_v3\followup_etabs\P_asscale_1.2\console_design.txt)
Üretici: ex1_v3_followup_analyze.ps1. Etiketler: PROGRAM / ETABS-DOĞRUDAN / ELLE / ÇIKARIM. BEAMROW satırı sayısı: 0.

## A. Güçlü kolon–zayıf kiriş: PROGRAM ΣMnc, ΣMnb (kN·m) ↔ ETABS oranı (ETABS-DOĞRUDAN yalnız ORAN; ΣMnc ve ΣMnb OAPI'de ayrı okunamıyor)
ELLE kiriş Mn (kN·m, φ=1): 

ELLE ΣMnb denetimi: programın 96 ΣMnb değerinden 96 tanesi, ELLE grup Mn kombinasyonlarından (Mt+Mb ya da max(Mt,Mb)) %0,1 içinde eşleşti; en kötü en yakın-eşleşme sapması 0.049 %. (ÇIKARIM: eşleşme ΣMnb tarafında fark olmadığını gösterir ancak ETABS'in kendi ΣMnb'si okunamadığı için ETABS tarafı DOĞRULANAMADI.)

| birleşim | ETABS BC maj | ETABS BC min | PROGRAM ΣMc x | ΣMb x | oran x | ΣMc y | ΣMb y | oran y | min(oran x,y) / min(ETABS) | ÇIKARIM: ETABS ΣMc = BC_min×ΣMb (kN·m) ↔ PROGRAM ΣMc |
|---|---|---|---|---|---|---|---|---|---|---|
| J124 | 1.049 | 1.657 | 175.4 | 143.1 | 1.226 | 175.4 | 87.7 | 2.001 | 1.169 | — |
| J224 | 1.049 | 1.657 | 175.4 | 143.1 | 1.226 | 175.4 | 87.7 | 2.001 | 1.169 | — |
| J104 | 1.049 | 1.657 | 175.4 | 143.1 | 1.226 | 175.4 | 87.7 | 2.001 | 1.169 | — |
| J204 | 1.049 | 1.657 | 175.4 | 143.1 | 1.226 | 175.4 | 87.7 | 2.001 | 1.169 | — |
| J314 | 1.635 | 1.056 | 175.6 | 88.9 | 1.975 | 175.6 | 141.9 | 1.237 | 1.171 | — |
| J014 | 1.635 | 1.056 | 175.6 | 88.9 | 1.975 | 175.6 | 141.9 | 1.237 | 1.171 | — |
| J214 | 1.129 | 1.139 | 185.3 | 143.1 | 1.295 | 185.3 | 141.9 | 1.306 | 1.147 | — |
| J114 | 1.129 | 1.139 | 185.3 | 143.1 | 1.295 | 185.3 | 141.9 | 1.306 | 1.147 | — |
| J012 | 3.151 | 1.320 | 430.0 | 112.6 | 3.819 | 430.0 | 268.8 | 1.600 | 1.212 | — |
| J312 | 3.151 | 1.320 | 430.0 | 112.6 | 3.819 | 430.0 | 268.8 | 1.600 | 1.212 | — |
| J212 | 1.740 | 1.458 | 475.5 | 225.2 | 2.112 | 475.5 | 268.8 | 1.769 | 1.213 | — |
| J112 | 1.740 | 1.458 | 475.5 | 225.2 | 2.112 | 475.5 | 268.8 | 1.769 | 1.213 | — |

Tüm 48 birleşim: PROGRAM min-oran / ETABS min-oran − 1 (%): min 14.67, medyan 21.23, max 21.99.
