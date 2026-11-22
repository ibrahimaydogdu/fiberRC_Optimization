# Ö1 V3 takip analizi — O1-P2 (günlük: F:\My Drive\MyProjects\Makale Çalışmaları\2027\SedaDoktora3\04_Results\ex1_v3\followup_etabs\P2_A\console_all.txt)
Üretici: ex1_v3_followup_analyze.ps1. Etiketler: PROGRAM / ETABS-DOĞRUDAN / ELLE / ÇIKARIM. BEAMROW satırı sayısı: 340.

## C. Kiriş × birleşim: Av/s (mm²/mm). ETABS-DOĞRUDAN = VareaE (istasyon zarfı); PROGRAM = pV (program formülü, ETABS donatısıyla); ELLE = bu betik; prod = programın üretim tasarımı (grup maksimumu)
- **E411_X+0.3Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.697 medyan 1.896 max 3.504; < 0,95 olan kiriş 10; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000
- **E412_X+0.3Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.595 medyan 0.961 max 0.976; < 0,95 olan kiriş 34; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000
- **E411_0.3X+Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.670 medyan 1.830 max 3.504; < 0,95 olan kiriş 10; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000
- **E412_0.3X+Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.592 medyan 0.961 max 0.976; < 0,95 olan kiriş 34; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000

### En düşük 6 oran (PROGRAM/ETABS) — birleşim, kiriş
| birleşim | kiriş | grup | fc | b | ln mm | vg kN | Ve_ELLE kN | Av/s ETABS | Av/s PROGRAM | Av/s ELLE | PROGRAM/ETABS | ELLE/ETABS | ETABS Av,min'de |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| E412_0.3X+Y | Bx024 | Bx_S34 | 30 | 250 | 4575 | 18.45 | 33.76 | 0.6241 | 0.3696 | 0.3696 | 0.592 | 0.592 | 0 |
| E412_0.3X+Y | Bx204 | Bx_S34 | 30 | 250 | 4575 | 18.45 | 33.76 | 0.6241 | 0.3696 | 0.3696 | 0.592 | 0.592 | 0 |
| E412_0.3X+Y | Bx224 | Bx_S34 | 30 | 250 | 4575 | 18.45 | 33.76 | 0.6241 | 0.3696 | 0.3696 | 0.592 | 0.592 | 0 |
| E412_0.3X+Y | Bx004 | Bx_S34 | 30 | 250 | 4575 | 18.45 | 33.76 | 0.6241 | 0.3696 | 0.3696 | 0.592 | 0.592 | 0 |
| E412_0.3X+Y | Bx104 | Bx_S34 | 30 | 250 | 4550 | 18.42 | 33.81 | 0.6231 | 0.3701 | 0.3701 | 0.594 | 0.594 | 0 |
| E412_0.3X+Y | Bx124 | Bx_S34 | 30 | 250 | 4550 | 18.42 | 33.81 | 0.6231 | 0.3701 | 0.3701 | 0.594 | 0.594 | 0 |

### 0,92–0,95 bandındaki oranlar (V3-B2(i) satırlarının kaynağı): birleşim, kiriş
| birleşim | kiriş | grup | Av/s ETABS | Av/s PROGRAM | PROGRAM/ETABS | ETABS Av,min'de | gravite vg kN |
|---|---|---|---|---|---|---|---|

## C2. ETABS Av/s ↔ ELLE varyantları (ETABS-DOĞRUDAN = VareaE). Varyantlar: H1 = ETABS TopArea/BotArea (gerekli alan zarfı) ile Mpr, Vc = 0 (araçtaki PROGRAM); H2 = SAĞLANAN grup As (SetRebarBeam girdisi) ile Mpr, Vc = 0; H3 = SAĞLANAN As, ACI 18.6.5.2 kuralı: Vp ≥ 0,5·Ve ise Vc = 0, değilse Vc = 0,17√f'c·b·d; fyt = 420 (a) ve 413,69 MPa = 60 ksi (b). Oran = ELLE / ETABS.
| birleşim | n | H1 med (min–max) | H2a med (min–max) | H3a med (min–max) | H3b med (min–max) | H3a, |oran−1| ≤ %1 olan kiriş | H3b, ≤ %1 |
|---|---|---|---|---|---|---|---|
| E411_X+0.3Y | 68 | 1.896 (0.697–3.504) | 2.152 (0.965–3.530) | 0.978 (0.927–1.000) | 0.993 (0.942–1.007) | 12 | 37 |
| E412_X+0.3Y | 68 | 0.961 (0.595–0.976) | 0.981 (0.970–0.985) | 0.981 (0.970–0.985) | 0.996 (0.985–1.000) | 0 | 54 |
| E411_0.3X+Y | 68 | 1.830 (0.670–3.504) | 2.152 (0.965–3.530) | 0.978 (0.927–1.000) | 0.993 (0.942–1.007) | 12 | 37 |
| E412_0.3X+Y | 68 | 0.961 (0.592–0.976) | 0.981 (0.970–0.985) | 0.981 (0.970–0.985) | 0.996 (0.985–1.000) | 0 | 54 |

En sapan 8 kiriş×birleşim (H3b ↔ ETABS): 
| birleşim | kiriş | grup | ETABS Av/s | H3b/ETABS | H3a/ETABS | Vp/Ve |
|---|---|---|---|---|---|---|
| E411_0.3X+Y | By214 | By_S34 | 0.3052 | 0.942 | 0.927 | 0.422 |
| E411_0.3X+Y | By114 | By_S34 | 0.3052 | 0.942 | 0.927 | 0.422 |
| E411_X+0.3Y | By114 | By_S34 | 0.3052 | 0.942 | 0.927 | 0.422 |
| E411_X+0.3Y | By214 | By_S34 | 0.3052 | 0.942 | 0.927 | 0.422 |
| E411_0.3X+Y | By104 | By_S34 | 0.3052 | 0.942 | 0.927 | 0.422 |
| E411_X+0.3Y | By204 | By_S34 | 0.3052 | 0.942 | 0.927 | 0.422 |
| E411_0.3X+Y | By204 | By_S34 | 0.3052 | 0.942 | 0.927 | 0.422 |
| E411_X+0.3Y | By104 | By_S34 | 0.3052 | 0.942 | 0.927 | 0.422 |

## B. Üç kirişlik elle Ve tablosu (birleşim başına en düşük oran, en yakın 0,93 ve en yüksek oran)

**E411_X+0.3Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| Bx204 | 82.9 | 18.13 | 28.36 | 46.49 | 46.49 | 0.5089 | 0.5089 | 0.7296 | 0.697 |
| By301 | 289.9 | 63.71 | 55.69 | 119.40 | 119.40 | 0.6424 | 0.6424 | 0.6709 | 0.958 |
| By202 | 289.9 | 65.14 | 71.19 | 136.33 | 136.33 | 0.7335 | 0.7335 | 0.2093 | 3.504 |

**E412_X+0.3Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| Bx124 | 70.4 | 15.47 | 18.42 | 33.88 | 33.88 | 0.3709 | 0.3709 | 0.6231 | 0.595 |
| Bx011 | 289.9 | 63.01 | 39.34 | 102.35 | 102.35 | 0.5507 | 0.5507 | 0.5729 | 0.961 |
| Bx111 | 289.9 | 63.01 | 39.34 | 102.35 | 102.35 | 0.5507 | 0.5507 | 0.5642 | 0.976 |

**E411_0.3X+Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| Bx204 | 74.6 | 16.31 | 28.36 | 44.67 | 44.67 | 0.4890 | 0.4890 | 0.7296 | 0.670 |
| By301 | 289.9 | 63.71 | 55.69 | 119.40 | 119.40 | 0.6424 | 0.6424 | 0.6709 | 0.958 |
| By202 | 289.9 | 65.14 | 71.19 | 136.33 | 136.33 | 0.7335 | 0.7335 | 0.2093 | 3.504 |

**E412_0.3X+Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| Bx024 | 70.0 | 15.31 | 18.45 | 33.76 | 33.76 | 0.3696 | 0.3696 | 0.6241 | 0.592 |
| Bx011 | 289.9 | 63.01 | 39.34 | 102.35 | 102.35 | 0.5507 | 0.5507 | 0.5729 | 0.961 |
| Bx111 | 289.9 | 63.01 | 39.34 | 102.35 | 102.35 | 0.5507 | 0.5507 | 0.5642 | 0.976 |

## D. Minimum Av/s: ETABS-DOĞRUDAN (VminE) ↔ ELLE ACI 318M-14 9.6.3.3: max(0,062√f'c·b/fyt ; 0,35·b/fyt), fyt = 420
| grup | fc | b | VminE | Av,min ELLE (0,062) | VminE/ELLE | ima edilen katsayı k = VminE·fyt/(b√fc) | 0,0625 ile |
|---|---|---|---|---|---|---|---|
| Bx_S12 | 30 | 250 | 0.00000 | 0.20833 | 0.0000 | 0.00000 | 0.20377 |
| By_S12 | 30 | 250 | 0.00000 | 0.20833 | 0.0000 | 0.00000 | 0.20377 |
| Bx_S34 | 30 | 250 | 0.00000 | 0.20833 | 0.0000 | 0.00000 | 0.20377 |
| By_S34 | 30 | 250 | 0.00000 | 0.20833 | 0.0000 | 0.00000 | 0.20377 |

## A. Güçlü kolon–zayıf kiriş: PROGRAM ΣMnc, ΣMnb (kN·m) ↔ ETABS oranı (ETABS-DOĞRUDAN yalnız ORAN; ΣMnc ve ΣMnb OAPI'de ayrı okunamıyor)
ELLE kiriş Mn (kN·m, φ=1): 

ELLE ΣMnb denetimi: programın 96 ΣMnb değerinden 96 tanesi, ELLE grup Mn kombinasyonlarından (Mt+Mb ya da max(Mt,Mb)) %0,1 içinde eşleşti; en kötü en yakın-eşleşme sapması 0.066 %. (ÇIKARIM: eşleşme ΣMnb tarafında fark olmadığını gösterir ancak ETABS'in kendi ΣMnb'si okunamadığı için ETABS tarafı DOĞRULANAMADI.)

| birleşim | ETABS BC maj | ETABS BC min | PROGRAM ΣMc x | ΣMb x | oran x | ΣMc y | ΣMb y | oran y | min(oran x,y) / min(ETABS) | ÇIKARIM: ETABS ΣMc = BC_min×ΣMb (kN·m) ↔ PROGRAM ΣMc |
|---|---|---|---|---|---|---|---|---|---|---|
| J014 | 2.261 | 1.242 | 203.7 | 88.2 | 2.310 | 177.9 | 140.6 | 1.266 | 1.019 | — |
| J314 | 2.261 | 1.242 | 203.7 | 88.2 | 2.310 | 177.9 | 140.6 | 1.266 | 1.019 | — |
| J114 | 1.320 | 1.501 | 187.6 | 139.9 | 1.341 | 215.0 | 140.6 | 1.529 | 1.016 | — |
| J214 | 1.320 | 1.501 | 187.6 | 139.9 | 1.341 | 215.0 | 140.6 | 1.529 | 1.016 | — |
| J124 | 1.423 | 1.995 | 203.4 | 139.9 | 1.453 | 177.6 | 87.4 | 2.033 | 1.022 | — |
| J224 | 1.423 | 1.995 | 203.4 | 139.9 | 1.453 | 177.6 | 87.4 | 2.033 | 1.022 | — |
| J104 | 1.423 | 1.995 | 203.4 | 139.9 | 1.453 | 177.6 | 87.4 | 2.033 | 1.022 | — |
| J204 | 1.423 | 1.995 | 203.4 | 139.9 | 1.453 | 177.6 | 87.4 | 2.033 | 1.022 | — |
| J222 | 1.785 | 3.834 | 429.5 | 237.0 | 1.812 | 461.9 | 118.5 | 3.899 | 1.015 | — |
| J202 | 1.785 | 3.834 | 429.5 | 237.0 | 1.812 | 461.9 | 118.5 | 3.899 | 1.015 | — |
| J122 | 1.785 | 3.834 | 429.5 | 237.0 | 1.812 | 461.9 | 118.5 | 3.899 | 1.015 | — |
| J102 | 1.785 | 3.834 | 429.5 | 237.0 | 1.812 | 461.9 | 118.5 | 3.899 | 1.015 | — |

Tüm 48 birleşim: PROGRAM min-oran / ETABS min-oran − 1 (%): min 1.17, medyan 1.65, max 2.17.
