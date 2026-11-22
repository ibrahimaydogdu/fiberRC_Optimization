# Ö1 V3 takip analizi — O1-P (günlük: F:\My Drive\MyProjects\Makale Çalışmaları\2027\SedaDoktora3\04_Results\ex1_v3\followup_etabs\P_rep\console_all.txt)
Üretici: ex1_v3_followup_analyze.ps1. Etiketler: PROGRAM / ETABS-DOĞRUDAN / ELLE / ÇIKARIM. BEAMROW satırı sayısı: 340.

## C. Kiriş × birleşim: Av/s (mm²/mm). ETABS-DOĞRUDAN = VareaE (istasyon zarfı); PROGRAM = pV (program formülü, ETABS donatısıyla); ELLE = bu betik; prod = programın üretim tasarımı (grup maksimumu)
- **E411_X+0.3Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.779 medyan 2.501 max 3.274; < 0,95 olan kiriş 10; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000
- **E412_X+0.3Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.735 medyan 0.973 max 0.983; < 0,95 olan kiriş 34; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000
- **E411_0.3X+Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.779 medyan 2.474 max 3.274; < 0,95 olan kiriş 10; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000
- **E412_0.3X+Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.735 medyan 0.973 max 0.983; < 0,95 olan kiriş 34; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000

### En düşük 6 oran (PROGRAM/ETABS) — birleşim, kiriş
| birleşim | kiriş | grup | fc | b | ln mm | vg kN | Ve_ELLE kN | Av/s ETABS | Av/s PROGRAM | Av/s ELLE | PROGRAM/ETABS | ELLE/ETABS | ETABS Av,min'de |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| E412_X+0.3Y | Bx224 | Bx_S34 | 40 | 250 | 4575 | 18.99 | 43.15 | 0.5478 | 0.4029 | 0.4029 | 0.735 | 0.735 | 0 |
| E412_0.3X+Y | Bx204 | Bx_S34 | 40 | 250 | 4575 | 18.99 | 43.15 | 0.5478 | 0.4029 | 0.4029 | 0.735 | 0.735 | 0 |
| E412_0.3X+Y | Bx224 | Bx_S34 | 40 | 250 | 4575 | 18.99 | 43.15 | 0.5478 | 0.4029 | 0.4029 | 0.735 | 0.735 | 0 |
| E412_X+0.3Y | Bx204 | Bx_S34 | 40 | 250 | 4575 | 18.99 | 43.15 | 0.5478 | 0.4029 | 0.4029 | 0.735 | 0.735 | 0 |
| E412_X+0.3Y | Bx004 | Bx_S34 | 40 | 250 | 4575 | 18.99 | 43.15 | 0.5478 | 0.4029 | 0.4029 | 0.735 | 0.735 | 0 |
| E412_X+0.3Y | Bx024 | Bx_S34 | 40 | 250 | 4575 | 18.99 | 43.15 | 0.5478 | 0.4029 | 0.4029 | 0.735 | 0.735 | 0 |

### 0,92–0,95 bandındaki oranlar (V3-B2(i) satırlarının kaynağı): birleşim, kiriş
| birleşim | kiriş | grup | Av/s ETABS | Av/s PROGRAM | PROGRAM/ETABS | ETABS Av,min'de | gravite vg kN |
|---|---|---|---|---|---|---|---|

## C2. ETABS Av/s ↔ ELLE varyantları (ETABS-DOĞRUDAN = VareaE). Varyantlar: H1 = ETABS TopArea/BotArea (gerekli alan zarfı) ile Mpr, Vc = 0 (araçtaki PROGRAM); H2 = SAĞLANAN grup As (SetRebarBeam girdisi) ile Mpr, Vc = 0; H3 = SAĞLANAN As, ACI 18.6.5.2 kuralı: Vp ≥ 0,5·Ve ise Vc = 0, değilse Vc = 0,17√f'c·b·d; fyt = 420 (a) ve 413,69 MPa = 60 ksi (b). Oran = ELLE / ETABS.
| birleşim | n | H1 med (min–max) | H2a med (min–max) | H3a med (min–max) | H3b med (min–max) | H3a, |oran−1| ≤ %1 olan kiriş | H3b, ≤ %1 |
|---|---|---|---|---|---|---|---|
| E411_X+0.3Y | 68 | 2.501 (0.779–3.274) | 2.643 (0.971–3.548) | 0.981 (0.938–3.279) | 0.988 (0.952–3.329) | 10 | 26 |
| E412_X+0.3Y | 68 | 0.973 (0.735–0.983) | 0.983 (0.971–0.985) | 0.983 (0.971–0.985) | 0.998 (0.986–1.000) | 0 | 58 |
| E411_0.3X+Y | 68 | 2.474 (0.779–3.274) | 2.643 (0.971–3.548) | 0.981 (0.938–3.279) | 0.988 (0.952–3.329) | 10 | 26 |
| E412_0.3X+Y | 68 | 0.973 (0.735–0.983) | 0.983 (0.971–0.985) | 0.983 (0.971–0.985) | 0.998 (0.986–1.000) | 0 | 58 |

En sapan 8 kiriş×birleşim (H3b ↔ ETABS): 
| birleşim | kiriş | grup | ETABS Av/s | H3b/ETABS | H3a/ETABS | Vp/Ve |
|---|---|---|---|---|---|---|
| E411_0.3X+Y | By111 | By_S12 | 0.2380 | 3.329 | 3.279 | 0.506 |
| E411_X+0.3Y | By111 | By_S12 | 0.2380 | 3.329 | 3.279 | 0.506 |
| E411_X+0.3Y | By201 | By_S12 | 0.2380 | 3.329 | 3.279 | 0.506 |
| E411_X+0.3Y | By211 | By_S12 | 0.2380 | 3.329 | 3.279 | 0.506 |
| E411_0.3X+Y | By101 | By_S12 | 0.2380 | 3.329 | 3.279 | 0.506 |
| E411_X+0.3Y | By101 | By_S12 | 0.2380 | 3.329 | 3.279 | 0.506 |
| E411_0.3X+Y | By211 | By_S12 | 0.2380 | 3.329 | 3.279 | 0.506 |
| E411_0.3X+Y | By201 | By_S12 | 0.2380 | 3.329 | 3.279 | 0.506 |

## B. Üç kirişlik elle Ve tablosu (birleşim başına en düşük oran, en yakın 0,93 ve en yüksek oran)

**E411_X+0.3Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| Bx224 | 110.5 | 24.16 | 29.18 | 53.34 | 53.34 | 0.4980 | 0.4980 | 0.6393 | 0.779 |
| By011 | 332.8 | 73.15 | 55.69 | 128.84 | 128.84 | 0.6933 | 0.6933 | 0.7153 | 0.969 |
| By101 | 332.8 | 73.15 | 71.67 | 144.82 | 144.82 | 0.7793 | 0.7793 | 0.2380 | 3.274 |

**E412_X+0.3Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| Bx224 | 110.5 | 24.16 | 18.99 | 43.15 | 43.15 | 0.4029 | 0.4029 | 0.5478 | 0.735 |
| By001 | 332.8 | 73.15 | 32.73 | 105.89 | 105.89 | 0.5697 | 0.5697 | 0.5857 | 0.973 |
| Bx112 | 278.8 | 61.28 | 38.67 | 99.95 | 99.95 | 0.5876 | 0.5876 | 0.5978 | 0.983 |

**E411_0.3X+Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| Bx224 | 110.5 | 24.16 | 29.18 | 53.34 | 53.34 | 0.4980 | 0.4980 | 0.6393 | 0.779 |
| By011 | 332.8 | 73.15 | 55.69 | 128.84 | 128.84 | 0.6933 | 0.6933 | 0.7153 | 0.969 |
| By111 | 332.8 | 73.15 | 71.67 | 144.82 | 144.82 | 0.7793 | 0.7793 | 0.2380 | 3.274 |

**E412_0.3X+Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| Bx224 | 110.5 | 24.16 | 18.99 | 43.15 | 43.15 | 0.4029 | 0.4029 | 0.5478 | 0.735 |
| By011 | 332.8 | 73.15 | 32.73 | 105.89 | 105.89 | 0.5697 | 0.5697 | 0.5857 | 0.973 |
| Bx112 | 278.8 | 61.28 | 38.67 | 99.95 | 99.95 | 0.5876 | 0.5876 | 0.5978 | 0.983 |

## D. Minimum Av/s: ETABS-DOĞRUDAN (VminE) ↔ ELLE ACI 318M-14 9.6.3.3: max(0,062√f'c·b/fyt ; 0,35·b/fyt), fyt = 420
| grup | fc | b | VminE | Av,min ELLE (0,062) | VminE/ELLE | ima edilen katsayı k = VminE·fyt/(b√fc) | 0,0625 ile |
|---|---|---|---|---|---|---|---|
| Bx_S12 | 40 | 250 | 0.00000 | 0.23341 | 0.0000 | 0.00000 | 0.23529 |
| By_S12 | 40 | 250 | 0.00000 | 0.23341 | 0.0000 | 0.00000 | 0.23529 |
| Bx_S34 | 40 | 250 | 0.00000 | 0.23341 | 0.0000 | 0.00000 | 0.23529 |
| By_S34 | 40 | 250 | 0.00000 | 0.23341 | 0.0000 | 0.00000 | 0.23529 |

## A. Güçlü kolon–zayıf kiriş: PROGRAM ΣMnc, ΣMnb (kN·m) ↔ ETABS oranı (ETABS-DOĞRUDAN yalnız ORAN; ΣMnc ve ΣMnb OAPI'de ayrı okunamıyor)
ELLE kiriş Mn (kN·m, φ=1): 

ELLE ΣMnb denetimi: programın 96 ΣMnb değerinden 96 tanesi, ELLE grup Mn kombinasyonlarından (Mt+Mb ya da max(Mt,Mb)) %0,1 içinde eşleşti; en kötü en yakın-eşleşme sapması 0.049 %. (ÇIKARIM: eşleşme ΣMnb tarafında fark olmadığını gösterir ancak ETABS'in kendi ΣMnb'si okunamadığı için ETABS tarafı DOĞRULANAMADI.)

| birleşim | ETABS BC maj | ETABS BC min | PROGRAM ΣMc x | ΣMb x | oran x | ΣMc y | ΣMb y | oran y | min(oran x,y) / min(ETABS) | ÇIKARIM: ETABS ΣMc = BC_min×ΣMb (kN·m) ↔ PROGRAM ΣMc |
|---|---|---|---|---|---|---|---|---|---|---|
| J104 | 1.206 | 1.969 | 175.4 | 143.1 | 1.226 | 175.4 | 87.7 | 2.001 | 1.016 | — |
| J224 | 1.206 | 1.969 | 175.4 | 143.1 | 1.226 | 175.4 | 87.7 | 2.001 | 1.016 | — |
| J204 | 1.206 | 1.969 | 175.4 | 143.1 | 1.226 | 175.4 | 87.7 | 2.001 | 1.016 | — |
| J124 | 1.206 | 1.969 | 175.4 | 143.1 | 1.226 | 175.4 | 87.7 | 2.001 | 1.016 | — |
| J014 | 1.943 | 1.217 | 175.6 | 88.9 | 1.975 | 175.6 | 141.9 | 1.237 | 1.016 | — |
| J314 | 1.943 | 1.217 | 175.6 | 88.9 | 1.975 | 175.6 | 141.9 | 1.237 | 1.016 | — |
| J214 | 1.279 | 1.290 | 185.3 | 143.1 | 1.295 | 185.3 | 141.9 | 1.306 | 1.012 | — |
| J114 | 1.279 | 1.290 | 185.3 | 143.1 | 1.295 | 185.3 | 141.9 | 1.306 | 1.012 | — |
| J012 | 3.763 | 1.576 | 430.0 | 112.6 | 3.819 | 430.0 | 268.8 | 1.600 | 1.015 | — |
| J312 | 3.763 | 1.576 | 430.0 | 112.6 | 3.819 | 430.0 | 268.8 | 1.600 | 1.015 | — |
| J112 | 2.078 | 1.741 | 475.5 | 225.2 | 2.112 | 475.5 | 268.8 | 1.769 | 1.016 | — |
| J212 | 2.078 | 1.741 | 475.5 | 225.2 | 2.112 | 475.5 | 268.8 | 1.769 | 1.016 | — |

Tüm 48 birleşim: PROGRAM min-oran / ETABS min-oran − 1 (%): min 1.25, medyan 1.62, max 2.36.
