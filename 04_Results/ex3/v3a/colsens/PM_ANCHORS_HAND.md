# V3a (4): P-M uc capa noktasi, elle / program / ETABS (6 radyal kapasite noktasi; 3 kolon, tek tasarim; genellenmez)

Etiket: HESAP (elle, bagimsiz Python), FEM (program `colsens/anchors.csv`), ETABS-DOGRUDAN (6 ratio) + CIKARIM (radyal kapasite noktasi, ikincil moment yok sayilir). Yon: program D/C ETABS'ten **yuksek** (muhafazakar). Hicbiri makale bulgusu degildir.

## 1. Capa noktalari (kesit, 4 kose cubugu Ø20, f'c 30, d' = 60 mm bar merkezi)

| kesit (b x h) | Po (kN) elle | Po program | φPn,max elle | φPn,max program | φMn(P=0) elle (kN·m) | φMn(P=0) program | dengeli φPn elle | dengeli φMn elle | dengeli φMn program |
|---|---|---|---|---|---|---|---|---|---|
| 300 x 300 (M3 (major)) | 2790.743 | 2790.743 | 1451.187 | 1451.187 | 54.133 | 54.133 | 552.622 | 81.607 | 80.574 |
| 300 x 300 (M2 (minor)) | 2790.743 | 2790.743 | 1451.187 | 1451.187 | 54.133 | 54.133 | 552.622 | 81.607 | 80.574 |
| 350 x 300 (M3 (major)) | 3173.243 | 3173.243 | 1650.087 | 1650.087 | 55.622 | 55.622 | 651.654 | 90.619 | 89.472 |
| 350 x 300 (M2 (minor)) | 3173.243 | 3173.243 | 1650.087 | 1650.087 | 66.008 | 66.008 | 694.598 | 111.737 | 110.322 |

Not: program ColCurve P=0 noktasini 160 noktali egrinin dogrusal enterpolasyonu ile verir (elle: 1 %% adimli tarama); fark ≤ enterpolasyon duzeyindedir.

## 2. ETABS radyal kapasite noktalari ↔ elle egri (baskin yon; ÇIKARIM)

| satir | P talep (kN) | M baskin (kN·m) | ETABS ratio | ETABS kapasite noktasi P (kN) | M (kN·m) | elle φMn(P_cap) | M_cap(ETABS)/elle | program D/C ÷ ETABS (V2f) |
|---|---|---|---|---|---|---|---|---|
| mid E17_G01_top (C2) | 152.9 | 36.17 (M minor (derinlik b)) | 0.46500 | 328.7 | 77.79 | 84.37 | 0.922 | 1.0325 |
| mid E17_G01_bottom (C2) | 162.3 | 37.12 (M minor (derinlik b)) | 0.47658 | 340.6 | 77.88 | 85.35 | 0.913 | 1.0227 |
| mid E15_G11_top (C2) | 140.2 | 52.60 (M major (derinlik h)) | 0.74000 | 189.5 | 71.08 | 72.16 | 0.985 | 1.0688 |
| mid E15_G11_bottom (C2) | 149.7 | 58.33 (M major (derinlik h)) | 0.83036 | 180.3 | 70.25 | 71.30 | 0.985 | 1.0653 |
| 3,1,3, E13_G10_top (C2) | 138.9 | 54.40 (M major (derinlik h)) | 0.75100 | 185.0 | 72.43 | 73.57 | 0.985 | 1.0529 |
| 3,1,3, E13_G10_bottom (C2) | 149.9 | 60.23 (M major (derinlik h)) | 0.83823 | 178.9 | 71.85 | 72.99 | 0.984 | 1.0507 |

Okuma (yorumsuz): oran M_cap(ETABS)/elle > 1 ise ETABS aynı P'de elle (d' = 60 mm, 4Ø20) egrisinden daha YUKSEK moment kapasitesi veriyor (ikincil moment yok sayildi: ETABS biaksiyel, elle uniaksiyel -> elle degerler biaksiyel etkiyi icermez). Program D/C ÷ ETABS > 1 satirlariyla yon tutarli ise "program muhafazakar" okunur; nedeni (d', cubuk yerlesimi, phi, radyal tanim) AÇIK.

## 3. Radyal D/C: elle (uniaksiyel baskin yon; biaksiyel dogrusal toplam) <-> ETABS <-> program (HESAP, ayri kodla; ETABS tablosundaki moment zaten e_min icerir)

| satir | ETABS ratio | elle uniaksiyel radyal D/C | elle biaksiyel DOGRUSAL toplam radyal D/C | program D/C (V2f colcap) | ETABS/elle-uni | program/elle-lin |
|---|---|---|---|---|---|---|
| mid E17_G01_top | 0.46500 | 0.4118 | 0.4800 | 0.4801 | 1.129 | 1.000 |
| mid E17_G01_bottom | 0.47658 | 0.4201 | 0.4873 | 0.4874 | 1.134 | 1.000 |
| mid E15_G11_top | 0.74000 | 0.7255 | 0.7908 | 0.7909 | 1.020 | 1.000 |
| mid E15_G11_bottom | 0.83036 | 0.8144 | 0.8845 | 0.8846 | 1.020 | 1.000 |
| 3,1,3, E13_G10_top | 0.75100 | 0.7358 | 0.7907 | 0.7907 | 1.021 | 1.000 |
| 3,1,3, E13_G10_bottom | 0.83823 | 0.8213 | 0.8807 | 0.8807 | 1.021 | 1.000 |

Okuma (yorumsuz): "elle biaksiyel dogrusal" sutunu programin RadialDcr tanimini (lam P noktasinda M3/phiMn3 + M2/phiMn2 = 1) bagimsiz kodla yeniden uretir; son sutun ~ 1 ise program D/C bu tanimdan gelir. ETABS/elle-uni 1,0x ise ETABS ratio uniaksiyel hesaba yakin, programin dogrusal toplami kadar yukseltmemis. ETABS biaksiyel yuzey tanimi dogrudan okunmadi: CIKARIM; "kapasite farkinin nedeni bilindi" DENMEZ; yon: program muhafazakar.
