# Ö1 V3 takip analizi — O1-ACT1 (günlük: F:\My Drive\MyProjects\Makale Çalışmaları\2027\SedaDoktora3\04_Results\ex1_v3\followup_etabs\ACT1_A\console_all.txt)
Üretici: ex1_v3_followup_analyze.ps1. Etiketler: PROGRAM / ETABS-DOĞRUDAN / ELLE / ÇIKARIM. BEAMROW satırı sayısı: 340.

## C. Kiriş × birleşim: Av/s (mm²/mm). ETABS-DOĞRUDAN = VareaE (istasyon zarfı); PROGRAM = pV (program formülü, ETABS donatısıyla); ELLE = bu betik; prod = programın üretim tasarımı (grup maksimumu)
- **E411_X+0.3Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.662 medyan 0.976 max 3.353; < 0,95 olan kiriş 14; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000
- **E412_X+0.3Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.581 medyan 0.940 max 0.974; < 0,95 olan kiriş 46; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000
- **E411_0.3X+Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.694 medyan 0.976 max 3.280; < 0,95 olan kiriş 14; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000
- **E412_0.3X+Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.593 medyan 0.940 max 0.974; < 0,95 olan kiriş 46; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000

### En düşük 6 oran (PROGRAM/ETABS) — birleşim, kiriş
| birleşim | kiriş | grup | fc | b | ln mm | vg kN | Ve_ELLE kN | Av/s ETABS | Av/s PROGRAM | Av/s ELLE | PROGRAM/ETABS | ELLE/ETABS | ETABS Av,min'de |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| E412_X+0.3Y | By314 | By_S34 | 30 | 250 | 4575 | 18.45 | 33.76 | 0.6362 | 0.3696 | 0.3696 | 0.581 | 0.581 | 0 |
| E412_X+0.3Y | By014 | By_S34 | 30 | 250 | 4575 | 18.45 | 33.76 | 0.6362 | 0.3696 | 0.3696 | 0.581 | 0.581 | 0 |
| E412_X+0.3Y | By304 | By_S34 | 30 | 250 | 4575 | 18.45 | 33.76 | 0.6362 | 0.3696 | 0.3696 | 0.581 | 0.581 | 0 |
| E412_X+0.3Y | By004 | By_S34 | 30 | 250 | 4575 | 18.45 | 33.76 | 0.6362 | 0.3696 | 0.3696 | 0.581 | 0.581 | 0 |
| E412_0.3X+Y | By004 | By_S34 | 30 | 250 | 4575 | 18.45 | 34.46 | 0.6362 | 0.3773 | 0.3773 | 0.593 | 0.593 | 0 |
| E412_0.3X+Y | By014 | By_S34 | 30 | 250 | 4575 | 18.45 | 34.46 | 0.6362 | 0.3773 | 0.3773 | 0.593 | 0.593 | 0 |

### 0,92–0,95 bandındaki oranlar (V3-B2(i) satırlarının kaynağı): birleşim, kiriş
| birleşim | kiriş | grup | Av/s ETABS | Av/s PROGRAM | PROGRAM/ETABS | ETABS Av,min'de | gravite vg kN |
|---|---|---|---|---|---|---|---|
| E412_X+0.3Y | Bx212 | Bx_S12 | 0.6107 | 0.5739 | 0.940 | 0 | 38.13 |
| E412_0.3X+Y | Bx212 | Bx_S12 | 0.6107 | 0.5739 | 0.940 | 0 | 38.13 |
| E412_X+0.3Y | Bx012 | Bx_S12 | 0.6107 | 0.5739 | 0.940 | 0 | 38.13 |
| E412_0.3X+Y | Bx012 | Bx_S12 | 0.6107 | 0.5739 | 0.940 | 0 | 38.13 |
| E412_X+0.3Y | Bx202 | Bx_S12 | 0.5698 | 0.5379 | 0.944 | 0 | 31.15 |
| E412_0.3X+Y | Bx202 | Bx_S12 | 0.5698 | 0.5379 | 0.944 | 0 | 31.15 |
| E412_0.3X+Y | Bx222 | Bx_S12 | 0.5698 | 0.5379 | 0.944 | 0 | 31.15 |
| E412_X+0.3Y | Bx222 | Bx_S12 | 0.5698 | 0.5379 | 0.944 | 0 | 31.15 |
| E412_X+0.3Y | Bx002 | Bx_S12 | 0.5698 | 0.5379 | 0.944 | 0 | 31.15 |
| E412_X+0.3Y | Bx022 | Bx_S12 | 0.5698 | 0.5379 | 0.944 | 0 | 31.15 |
| E412_0.3X+Y | Bx022 | Bx_S12 | 0.5698 | 0.5379 | 0.944 | 0 | 31.15 |
| E412_0.3X+Y | Bx002 | Bx_S12 | 0.5698 | 0.5379 | 0.944 | 0 | 31.15 |
| E412_0.3X+Y | Bx211 | Bx_S12 | 0.6064 | 0.5739 | 0.946 | 0 | 38.13 |
| E412_X+0.3Y | Bx211 | Bx_S12 | 0.6064 | 0.5739 | 0.946 | 0 | 38.13 |

## C2. ETABS Av/s ↔ ELLE varyantları (ETABS-DOĞRUDAN = VareaE). Varyantlar: H1 = ETABS TopArea/BotArea (gerekli alan zarfı) ile Mpr, Vc = 0 (araçtaki PROGRAM); H2 = SAĞLANAN grup As (SetRebarBeam girdisi) ile Mpr, Vc = 0; H3 = SAĞLANAN As, ACI 18.6.5.2 kuralı: Vp ≥ 0,5·Ve ise Vc = 0, değilse Vc = 0,17√f'c·b·d; fyt = 420 (a) ve 413,69 MPa = 60 ksi (b). Oran = ELLE / ETABS.
| birleşim | n | H1 med (min–max) | H2a med (min–max) | H3a med (min–max) | H3b med (min–max) | H3a, |oran−1| ≤ %1 olan kiriş | H3b, ≤ %1 |
|---|---|---|---|---|---|---|---|
| E411_X+0.3Y | 68 | 0.976 (0.662–3.353) | 0.989 (0.959–3.361) | 0.976 (0.935–0.992) | 0.991 (0.949–1.007) | 2 | 34 |
| E412_X+0.3Y | 68 | 0.940 (0.581–0.974) | 0.982 (0.968–0.985) | 0.982 (0.968–0.985) | 0.997 (0.982–1.000) | 0 | 62 |
| E411_0.3X+Y | 68 | 0.976 (0.694–3.280) | 0.989 (0.959–3.361) | 0.976 (0.935–0.992) | 0.991 (0.949–1.007) | 2 | 34 |
| E412_0.3X+Y | 68 | 0.940 (0.593–0.974) | 0.982 (0.968–0.985) | 0.982 (0.968–0.985) | 0.997 (0.982–1.000) | 0 | 62 |

En sapan 8 kiriş×birleşim (H3b ↔ ETABS): 
| birleşim | kiriş | grup | ETABS Av/s | H3b/ETABS | H3a/ETABS | Vp/Ve |
|---|---|---|---|---|---|---|
| E411_0.3X+Y | Bx003 | Bx_S34 | 0.3193 | 0.949 | 0.935 | 0.435 |
| E411_X+0.3Y | Bx003 | Bx_S34 | 0.3193 | 0.949 | 0.935 | 0.435 |
| E411_0.3X+Y | Bx023 | Bx_S34 | 0.3193 | 0.949 | 0.935 | 0.435 |
| E411_X+0.3Y | Bx023 | Bx_S34 | 0.3193 | 0.949 | 0.935 | 0.435 |
| E411_0.3X+Y | Bx203 | Bx_S34 | 0.3193 | 0.949 | 0.935 | 0.435 |
| E411_X+0.3Y | Bx223 | Bx_S34 | 0.3193 | 0.949 | 0.935 | 0.435 |
| E411_0.3X+Y | Bx223 | Bx_S34 | 0.3193 | 0.949 | 0.935 | 0.435 |
| E411_X+0.3Y | Bx203 | Bx_S34 | 0.3193 | 0.949 | 0.935 | 0.435 |

## B. Üç kirişlik elle Ve tablosu (birleşim başına en düşük oran, en yakın 0,93 ve en yüksek oran)

**E411_X+0.3Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| By014 | 75.3 | 16.47 | 28.36 | 44.83 | 44.83 | 0.4907 | 0.4907 | 0.7416 | 0.662 |
| Bx222 | 229.6 | 51.88 | 53.25 | 105.13 | 105.13 | 0.6811 | 0.6811 | 0.7182 | 0.948 |
| Bx212 | 241.8 | 53.15 | 70.04 | 123.19 | 123.19 | 0.7981 | 0.7981 | 0.2380 | 3.353 |

**E412_X+0.3Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| By314 | 70.0 | 15.31 | 18.45 | 33.76 | 33.76 | 0.3696 | 0.3696 | 0.6362 | 0.581 |
| Bx212 | 229.6 | 50.46 | 38.13 | 88.58 | 88.58 | 0.5739 | 0.5739 | 0.6107 | 0.940 |
| By302 | 409.3 | 90.45 | 34.66 | 125.11 | 125.11 | 0.6206 | 0.6206 | 0.6371 | 0.974 |

**E411_0.3X+Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| By004 | 85.2 | 18.62 | 28.36 | 46.98 | 46.98 | 0.5143 | 0.5143 | 0.7416 | 0.694 |
| Bx222 | 229.6 | 51.88 | 53.25 | 105.13 | 105.13 | 0.6811 | 0.6811 | 0.7182 | 0.948 |
| Bx012 | 229.6 | 50.46 | 70.04 | 120.50 | 120.50 | 0.7807 | 0.7807 | 0.2380 | 3.280 |

**E412_0.3X+Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| By004 | 73.3 | 16.01 | 18.45 | 34.46 | 34.46 | 0.3773 | 0.3773 | 0.6362 | 0.593 |
| Bx212 | 229.6 | 50.46 | 38.13 | 88.58 | 88.58 | 0.5739 | 0.5739 | 0.6107 | 0.940 |
| By302 | 409.3 | 90.45 | 34.66 | 125.11 | 125.11 | 0.6206 | 0.6206 | 0.6371 | 0.974 |

## D. Minimum Av/s: ETABS-DOĞRUDAN (VminE) ↔ ELLE ACI 318M-14 9.6.3.3: max(0,062√f'c·b/fyt ; 0,35·b/fyt), fyt = 420
| grup | fc | b | VminE | Av,min ELLE (0,062) | VminE/ELLE | ima edilen katsayı k = VminE·fyt/(b√fc) | 0,0625 ile |
|---|---|---|---|---|---|---|---|
| Bx_S12 | 40 | 250 | 0.00000 | 0.23341 | 0.0000 | 0.00000 | 0.23529 |
| By_S12 | 30 | 300 | 0.00000 | 0.25000 | 0.0000 | 0.00000 | 0.24452 |
| Bx_S34 | 30 | 250 | 0.00000 | 0.20833 | 0.0000 | 0.00000 | 0.20377 |
| By_S34 | 30 | 250 | 0.00000 | 0.20833 | 0.0000 | 0.00000 | 0.20377 |

## A. Güçlü kolon–zayıf kiriş: PROGRAM ΣMnc, ΣMnb (kN·m) ↔ ETABS oranı (ETABS-DOĞRUDAN yalnız ORAN; ΣMnc ve ΣMnb OAPI'de ayrı okunamıyor)
ELLE kiriş Mn (kN·m, φ=1): 

ELLE ΣMnb denetimi: programın 96 ΣMnb değerinden 96 tanesi, ELLE grup Mn kombinasyonlarından (Mt+Mb ya da max(Mt,Mb)) %0,1 içinde eşleşti; en kötü en yakın-eşleşme sapması 0.042 %. (ÇIKARIM: eşleşme ΣMnb tarafında fark olmadığını gösterir ancak ETABS'in kendi ΣMnb'si okunamadığı için ETABS tarafı DOĞRULANAMADI.)

| birleşim | ETABS BC maj | ETABS BC min | PROGRAM ΣMc x | ΣMb x | oran x | ΣMc y | ΣMb y | oran y | min(oran x,y) / min(ETABS) | ÇIKARIM: ETABS ΣMc = BC_min×ΣMb (kN·m) ↔ PROGRAM ΣMc |
|---|---|---|---|---|---|---|---|---|---|---|
| J124 | 1.192 | 2.158 | 177.8 | 146.8 | 1.212 | 203.6 | 92.3 | 2.205 | 1.016 | — |
| J204 | 1.192 | 2.158 | 177.8 | 146.8 | 1.212 | 203.6 | 92.3 | 2.205 | 1.016 | — |
| J104 | 1.192 | 2.158 | 177.8 | 146.8 | 1.212 | 203.6 | 92.3 | 2.205 | 1.016 | — |
| J224 | 1.192 | 2.158 | 177.8 | 146.8 | 1.212 | 203.6 | 92.3 | 2.205 | 1.016 | — |
| J114 | 1.244 | 1.266 | 184.8 | 146.8 | 1.259 | 184.8 | 144.1 | 1.282 | 1.013 | — |
| J214 | 1.244 | 1.266 | 184.8 | 146.8 | 1.259 | 184.8 | 144.1 | 1.282 | 1.013 | — |
| J112 | 2.161 | 1.265 | 431.6 | 195.8 | 2.204 | 431.6 | 334.6 | 1.290 | 1.020 | — |
| J212 | 2.161 | 1.265 | 431.6 | 195.8 | 2.204 | 431.6 | 334.6 | 1.290 | 1.020 | — |
| J111 | 2.361 | 1.382 | 469.7 | 195.8 | 2.399 | 469.7 | 334.6 | 1.404 | 1.016 | — |
| J211 | 2.361 | 1.382 | 469.7 | 195.8 | 2.399 | 469.7 | 334.6 | 1.404 | 1.016 | — |
| J014 | 1.876 | 1.383 | 177.8 | 93.1 | 1.911 | 203.6 | 144.1 | 1.413 | 1.022 | — |
| J314 | 1.876 | 1.383 | 177.8 | 93.1 | 1.911 | 203.6 | 144.1 | 1.413 | 1.022 | — |

Tüm 48 birleşim: PROGRAM min-oran / ETABS min-oran − 1 (%): min 1.27, medyan 2.02, max 2.24.
