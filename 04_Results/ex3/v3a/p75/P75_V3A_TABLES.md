# V3a (3): P75 ucuz testleri (ETABS-DOGRUDAN Mu; n1 G01, tek tasarim, tek kiris seti; genelleme YOK)

Etiket: ETABS-DOGRUDAN (Mu), HESAP (K olcegi: farklar), CIKARIM (yorum). "G01 E21'de desteklenmedi" dili; "mekanizma bilindi / ETABS cift sayiyor" YASAK. Canli yuk terim carpani: v2f = 1,6 (taban; scale 1); v3a: `--lscale` x terim carpani -> etkin canli yuk faktoru 1,6 x lscale (DIKKAT asagida).

NOT (arguman anlami): `--lscale s` canli yuk (QP) terimlerinin kombinasyon carpanini s ile CARPAR; DLL kombinasyonundaki carpan 1,6 icerir. Yani s = 1,0 -> etkin 1,6 (taban, v2f ile ayni), s = 0,625 -> 1,0, s = 0,3125 -> 0,5. V3a kosulari: `--lscale 1.0` (etkin 1,6: tekrar = ETABS tekrarlanabilirlik/taban dogrulamasi), `0.625` (etkin 1,0), `0.5` (etkin 0,8), `0.3125` (etkin 0,5). Tablo etkin faktoru yazar.

### G01 E21 Middle alt yuz Mu (kN·m)

| etkin L faktoru | PatLLF 0 | 0,45 | 0,5 | 1,0 | K = Mu(1,0) - D0 (D0 = 1,2D, bkz.) | Mu(0,5) - Mu(0) | Mu(1)-Mu(0) |
|---|---|---|---|---|---|---|---|
| 1.6 (v2f) | 96.6710 | 98.1338 | 103.6671 | 159.0005 | - | 6.9961 | 62.3295 |
| 1.6 (v3a) | 96.6710 | - | 103.6671 | 159.0005 | - | 6.9961 | 62.3295 |
| 1.0 (v3a) | 78.5446 | - | 82.9171 | 117.5005 | - | 4.3725 | 38.9559 |
| 0.8 (v3a) | 72.5024 | - | 76.0005 | 103.6671 | - | 3.4981 | 31.1647 |
| 0.5 (v3a) | 63.4392 | - | 65.6255 | 82.9171 | - | 2.1863 | 19.4779 |

### G01 E27 Middle alt yuz Mu (kN·m)

| etkin L faktoru | PatLLF 0 | 0,45 | 0,5 | 1,0 | K = Mu(1,0) - D0 (D0 = 1,2D, bkz.) | Mu(0,5) - Mu(0) | Mu(1)-Mu(0) |
|---|---|---|---|---|---|---|---|
| 1.6 (v2f) | 54.9381 | 57.1468 | 60.4801 | 93.8134 | - | 5.5420 | 38.8753 |
| 1.6 (v3a) | 54.9381 | - | 60.4801 | 93.8134 | - | 5.5420 | 38.8753 |
| 1.0 (v3a) | 44.5163 | - | 47.9801 | 68.8134 | - | 3.4638 | 24.2971 |
| 0.8 (v3a) | 41.0424 | - | 43.8134 | 60.4801 | - | 2.7710 | 19.4377 |
| 0.5 (v3a) | 35.8315 | - | 37.5634 | 47.9801 | - | 1.7319 | 12.1486 |

Okuma (yorumsuz): Mu(PL 0) = kombinasyon momenti (1,2D + L_etkin x panel desenleri); Mu(1,0) ve Mu(0,5) L olcegiyle degisimi asagida HESAP: D0 sabit (48,33; L bagimsiz) varsayimiyla K(L) = Mu(1,0) - 48,33; K(L)/K(1,6) orani L orani (0,5 = 0,8/1,6) ile karsilastirilir.

| etkin L | Mu(1,0) | K = Mu(1,0) - 48,33 | K / K(1,6) | L / 1,6 | (L/1,6)^2 |
|---|---|---|---|---|---|
| 1.6 (v2f) | 159.0005 | 110.6705 | 1.000 | 1.000 | 1.000 |
| 1.6 (v3a) | 159.0005 | 110.6705 | 1.000 | 1.000 | 1.000 |
| 1.0 (v3a) | 117.5005 | 69.1705 | 0.625 | 0.625 | 0.391 |
| 0.8 (v3a) | 103.6671 | 55.3371 | 0.500 | 0.500 | 0.250 |
| 0.5 (v3a) | 82.9171 | 34.5871 | 0.313 | 0.312 | 0.098 |

### E27 onset testi (G01 E27 Middle; V2f verisi; tahmin: iç hakem hesabi 0,45/0,5/1,0 -> K = 66,67, D0 = 27,15, esik 0,417)

| PatLLF | ETABS Mu (kN·m) | model max(M_komb 54,938; 27,15 + 66,67 p) |
|---|---|---|
| 0.0 | 54.9381 | 54.9381 |
| 0.42 | 55.1468 | 55.1514 |
| 0.45 | 57.1468 | 57.1515 |
| 0.5 | 60.4801 | 60.4850 |
| 1.0 | 93.8134 | 93.8200 |

### Elle cozulur basit kiris (b = 250, h = 450, C30, L = 6 m/aciklik, wd = 20 kN/m, wl = 15 kN/m, ozagirlik 0; U1 = 1,2D + 1,6L; PatLLF)

Hesap (elastik, Euler-Bernoulli, esit EI): 1 aciklik Mu = 48 x 36/8 = 216,000; 2 acikliklik surekli: tum-yuklu max M+ = 9/128 w L² = 121,500 (3L/8 yani x = 2,25 m), mesnet M = wL²/8 = 216,000; canli yuk yalniz 1. aciklikta (desen) M+ = 142,594 (x = 2,625 m; Middle x = 3 m istasyonunda 141,75); ETABS kiris elemani kayma deformasyonlu (h/L = 1/13): %0,3-0,4 sapma beklenir.

| model | PatLLF | yuk (wd/wl) | ETABS Mu(+) Middle | ETABS Mu(-) mesnet | elle tum-yuklu M+ | elle desen M+ | ETABS/elle desen |
|---|---|---|---|---|---|---|---|
| 1 aciklik (simple_S1_PL0) | 0.0 | 20/15.0 | 216.0000 | 0.0000 | 216.000 | 216.000 | 1.000 |
| 1 aciklik (simple_S1_PL1) | 1.0 | 20/15.0 | 216.0000 | 0.0000 | 216.000 | 216.000 | 1.000 |
| 2 aciklik (simple_S2_PL0) | 0.0 | 20/15.0 | 121.8267 | -215.1287 | 121.500 | 142.594 | 0.854 |
| 2 aciklik (simple_S2_PL05) | 0.5 | 20/15.0 | 121.8267 | -215.1287 | 121.500 | 142.594 | 0.854 |
| 2 aciklik (simple_S2_PL075) | 0.75 | 20/15.0 | 138.9315 | -215.1287 | 121.500 | 142.594 | 0.974 |
| 2 aciklik (simple_S2_PL0_wl30) | 0.0 | 20/30.0 | 182.7401 | -322.6931 | 182.250 | 225.000 | 0.812 |
| 2 aciklik (simple_S2_PL1) | 1.0 | 20/15.0 | 165.1997 | -215.1287 | 121.500 | 142.594 | 1.159 |
| 2 aciklik (simple_S2_PL1_wl30) | 1.0 | 20/30.0 | 272.4497 | -322.6931 | 182.250 | 225.000 | 1.211 |
| 2 aciklik (simple_S2_PL1_wl75) | 1.0 | 20/7.5 | 112.6815 | -161.3465 | 91.125 | 101.531 | 1.110 |

Okuma (yorumsuz): 1 aciklikli basit kirişte PatLLF Mu'yu degistirmedi (216,000). 2 aciklikta PatLLF 0 -> Mu = tum-yuklu degere yakin; PatLLF 1 -> Mu elle desen degerinin (142,6; yalniz birinci aciklik canli yuklu) UZERINDE (ETABS/elle > 1). Bu, tek ETABS surumu (22.6.0.4035) ve tek basit geometri icin gozlemdir; "mekanizma bilindi", "ETABS cift sayiyor/yanlis" DENMEZ; ETABS PatLLF tanimi (CSI belgesi) okunmadi (AÇIK).
