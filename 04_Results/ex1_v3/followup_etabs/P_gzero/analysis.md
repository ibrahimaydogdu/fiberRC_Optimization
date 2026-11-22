# Ö1 V3 takip analizi — O1-P-gzero (günlük: F:\My Drive\MyProjects\Makale Çalışmaları\2027\SedaDoktora3\04_Results\ex1_v3\followup_etabs\P_gzero\console_beam.txt)
Üretici: ex1_v3_followup_analyze.ps1. Etiketler: PROGRAM / ETABS-DOĞRUDAN / ELLE / ÇIKARIM. BEAMROW satırı sayısı: 272.

## C. Kiriş × birleşim: Av/s (mm²/mm). ETABS-DOĞRUDAN = VareaE (istasyon zarfı); PROGRAM = pV (program formülü, ETABS donatısıyla); ELLE = bu betik; prod = programın üretim tasarımı (grup maksimumu)
- **E411_X+0.3Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.636 medyan 0.982 max 0.982; < 0,95 olan kiriş 34; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000
- **E412_X+0.3Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.636 medyan 0.982 max 0.982; < 0,95 olan kiriş 34; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000
- **E411_0.3X+Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.636 medyan 0.982 max 0.982; < 0,95 olan kiriş 34; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000
- **E412_0.3X+Y**: kiriş sayısı 68; PROGRAM/ETABS Av/s min 0.636 medyan 0.982 max 0.982; < 0,95 olan kiriş 34; ETABS değeri kendi Av,min'inde olan kiriş 0; ELLE/PROGRAM max |fark| 0.00E+000

### En düşük 6 oran (PROGRAM/ETABS) — birleşim, kiriş
| birleşim | kiriş | grup | fc | b | ln mm | vg kN | Ve_ELLE kN | Av/s ETABS | Av/s PROGRAM | Av/s ELLE | PROGRAM/ETABS | ELLE/ETABS | ETABS Av,min'de |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| E411_0.3X+Y | Bx224 | Bx_S34 | 40 | 250 | 4575 | 0 | 24.16 | 0.3667 | 0.2334 | 0.2334 | 0.636 | 0.636 | 0 |
| E411_0.3X+Y | Bx223 | Bx_S34 | 40 | 250 | 4575 | 0 | 24.16 | 0.3667 | 0.2334 | 0.2334 | 0.636 | 0.636 | 0 |
| E411_0.3X+Y | Bx024 | Bx_S34 | 40 | 250 | 4575 | 0 | 24.16 | 0.3667 | 0.2334 | 0.2334 | 0.636 | 0.636 | 0 |
| E411_X+0.3Y | Bx224 | Bx_S34 | 40 | 250 | 4575 | 0 | 24.16 | 0.3667 | 0.2334 | 0.2334 | 0.636 | 0.636 | 0 |
| E412_X+0.3Y | Bx223 | Bx_S34 | 40 | 250 | 4575 | 0 | 24.16 | 0.3667 | 0.2334 | 0.2334 | 0.636 | 0.636 | 0 |
| E411_0.3X+Y | Bx023 | Bx_S34 | 40 | 250 | 4575 | 0 | 24.16 | 0.3667 | 0.2334 | 0.2334 | 0.636 | 0.636 | 0 |

### 0,92–0,95 bandındaki oranlar (V3-B2(i) satırlarının kaynağı): birleşim, kiriş
| birleşim | kiriş | grup | Av/s ETABS | Av/s PROGRAM | PROGRAM/ETABS | ETABS Av,min'de | gravite vg kN |
|---|---|---|---|---|---|---|---|

## C2. ETABS Av/s ↔ ELLE varyantları (ETABS-DOĞRUDAN = VareaE). Varyantlar: H1 = ETABS TopArea/BotArea (gerekli alan zarfı) ile Mpr, Vc = 0 (araçtaki PROGRAM); H2 = SAĞLANAN grup As (SetRebarBeam girdisi) ile Mpr, Vc = 0; H3 = SAĞLANAN As, ACI 18.6.5.2 kuralı: Vp ≥ 0,5·Ve ise Vc = 0, değilse Vc = 0,17√f'c·b·d; fyt = 420 (a) ve 413,69 MPa = 60 ksi (b). Oran = ELLE / ETABS.
| birleşim | n | H1 med (min–max) | H2a med (min–max) | H3a med (min–max) | H3b med (min–max) | H3a, |oran−1| ≤ %1 olan kiriş | H3b, ≤ %1 |
|---|---|---|---|---|---|---|---|
| E411_X+0.3Y | 68 | 0.982 (0.636–0.982) | 0.985 (0.984–0.985) | 0.985 (0.984–0.985) | 1.000 (0.999–1.000) | 0 | 68 |
| E412_X+0.3Y | 68 | 0.982 (0.636–0.982) | 0.985 (0.984–0.985) | 0.985 (0.984–0.985) | 1.000 (0.999–1.000) | 0 | 68 |
| E411_0.3X+Y | 68 | 0.982 (0.636–0.982) | 0.985 (0.984–0.985) | 0.985 (0.984–0.985) | 1.000 (0.999–1.000) | 0 | 68 |
| E412_0.3X+Y | 68 | 0.982 (0.636–0.982) | 0.985 (0.984–0.985) | 0.985 (0.984–0.985) | 1.000 (0.999–1.000) | 0 | 68 |

En sapan 8 kiriş×birleşim (H3b ↔ ETABS): 
| birleşim | kiriş | grup | ETABS Av/s | H3b/ETABS | H3a/ETABS | Vp/Ve |
|---|---|---|---|---|---|---|
| E411_0.3X+Y | By201 | By_S12 | 0.4010 | 0.999 | 0.984 | 1.000 |
| E411_0.3X+Y | By111 | By_S12 | 0.4010 | 0.999 | 0.984 | 1.000 |
| E411_0.3X+Y | By211 | By_S12 | 0.4010 | 0.999 | 0.984 | 1.000 |
| E411_0.3X+Y | By311 | By_S12 | 0.4010 | 0.999 | 0.984 | 1.000 |
| E411_0.3X+Y | By301 | By_S12 | 0.4010 | 0.999 | 0.984 | 1.000 |
| E412_X+0.3Y | By001 | By_S12 | 0.4010 | 0.999 | 0.984 | 1.000 |
| E412_X+0.3Y | By011 | By_S12 | 0.4010 | 0.999 | 0.984 | 1.000 |
| E411_0.3X+Y | By001 | By_S12 | 0.4010 | 0.999 | 0.984 | 1.000 |

## B. Üç kirişlik elle Ve tablosu (birleşim başına en düşük oran, en yakın 0,93 ve en yüksek oran)

**E411_X+0.3Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| Bx204 | 110.5 | 24.16 | 0.00 | 24.16 | 24.16 | 0.2334 | 0.2334 | 0.3667 | 0.636 |
| Bx111 | 278.8 | 61.28 | 0.00 | 61.28 | 61.28 | 0.3602 | 0.3602 | 0.3670 | 0.982 |
| By101 | 332.8 | 73.15 | 0.00 | 73.15 | 73.15 | 0.3936 | 0.3936 | 0.4010 | 0.982 |

**E412_X+0.3Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| Bx204 | 110.5 | 24.16 | 0.00 | 24.16 | 24.16 | 0.2334 | 0.2334 | 0.3667 | 0.636 |
| Bx111 | 278.8 | 61.28 | 0.00 | 61.28 | 61.28 | 0.3602 | 0.3602 | 0.3670 | 0.982 |
| By101 | 332.8 | 73.15 | 0.00 | 73.15 | 73.15 | 0.3936 | 0.3936 | 0.4010 | 0.982 |

**E411_0.3X+Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| Bx204 | 110.5 | 24.16 | 0.00 | 24.16 | 24.16 | 0.2334 | 0.2334 | 0.3667 | 0.636 |
| Bx111 | 278.8 | 61.28 | 0.00 | 61.28 | 61.28 | 0.3602 | 0.3602 | 0.3670 | 0.982 |
| By101 | 332.8 | 73.15 | 0.00 | 73.15 | 73.15 | 0.3936 | 0.3936 | 0.4010 | 0.982 |

**E412_0.3X+Y**
| kiriş | Mpr_ELLE üst+alt kN·m | Vp = ΣMpr/ln kN | vg kN | Ve_ELLE kN | Ve_PROGRAM kN | Av/s ELLE | Av/s PROGRAM | Av/s ETABS | ELLE/ETABS |
|---|---|---|---|---|---|---|---|---|---|
| Bx204 | 110.5 | 24.16 | 0.00 | 24.16 | 24.16 | 0.2334 | 0.2334 | 0.3667 | 0.636 |
| Bx111 | 278.8 | 61.28 | 0.00 | 61.28 | 61.28 | 0.3602 | 0.3602 | 0.3670 | 0.982 |
| By101 | 332.8 | 73.15 | 0.00 | 73.15 | 73.15 | 0.3936 | 0.3936 | 0.4010 | 0.982 |

## D. Minimum Av/s: ETABS-DOĞRUDAN (VminE) ↔ ELLE ACI 318M-14 9.6.3.3: max(0,062√f'c·b/fyt ; 0,35·b/fyt), fyt = 420
| grup | fc | b | VminE | Av,min ELLE (0,062) | VminE/ELLE | ima edilen katsayı k = VminE·fyt/(b√fc) | 0,0625 ile |
|---|---|---|---|---|---|---|---|
| Bx_S12 | 40 | 250 | 0.00000 | 0.23341 | 0.0000 | 0.00000 | 0.23529 |
| By_S12 | 40 | 250 | 0.00000 | 0.23341 | 0.0000 | 0.00000 | 0.23529 |
| Bx_S34 | 40 | 250 | 0.00000 | 0.23341 | 0.0000 | 0.00000 | 0.23529 |
| By_S34 | 40 | 250 | 0.00000 | 0.23341 | 0.0000 | 0.00000 | 0.23529 |
