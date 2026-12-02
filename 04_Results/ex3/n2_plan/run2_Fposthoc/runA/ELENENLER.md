# ELENENLER.md: N2 aday uretimi (FEM-only; ETABS GORULMEDEN; uretici cikti, elle duzenlenmez)

Etiket: Ex3PlanN2 ciktisi. Hicbir sayi makale bulgusu degil; 'N2 dogrulama sonucu' degil. Elenenler SILINMEZ: tam tablo `ELENENLER_FULL.csv` (SHA-256 `f8ff623734002669f828bff59a0b3f890f5ea65314586eb48df9a0eaf9909d8a`), her aday x her sinif durumu. n1-n9 ve V2d/V2e/V2f ETABS ciktilari secimde kullanilmadi (yalniz n1-n9 x vektorleri Hamming icin).

**POST-HOC ETIKETI:** N2-F kurali (`--fRule posthoc`: etriye araligi belirleyici = `strength` VEYA `smax(Av/s by strength)`) havuz sonuclari gorulduktan sonra secildi (IA karari 2026-12-02). Onceki (varsayilan) kuralla N2-F bos. B ve D secimleri bu kuraldan etkilenmez (ardisik atama; F son sinif).

## Havuz
| Kaynak | Deger |
|---|---|
| Havuz A kosulari | YAKO r1 tohum 8001 (FE 1500, uygun FE 685, benzersiz uygun x 531, hata 0, ozellik hatasi 0), YAKO r2 tohum 8002 (FE 1500, uygun FE 664, benzersiz uygun x 530, hata 0, ozellik hatasi 0), YAKO r3 tohum 8003 (FE 1500, uygun FE 602, benzersiz uygun x 477, hata 0, ozellik hatasi 0), YAKO r4 tohum 8004 (FE 1500, uygun FE 730, benzersiz uygun x 596, hata 0, ozellik hatasi 0), BTO r1 tohum 8001 (FE 1500, uygun FE 1095, benzersiz uygun x 1031, hata 0, ozellik hatasi 0), BTO r2 tohum 8002 (FE 1500, uygun FE 1089, benzersiz uygun x 1020, hata 0, ozellik hatasi 0), BTO r3 tohum 8003 (FE 1500, uygun FE 995, benzersiz uygun x 931, hata 0, ozellik hatasi 0), BTO r4 tohum 8004 (FE 1500, uygun FE 1050, benzersiz uygun x 992, hata 0, ozellik hatasi 0), ATO r1 tohum 8001 (FE 1500, uygun FE 997, benzersiz uygun x 960, hata 0, ozellik hatasi 0), ATO r2 tohum 8002 (FE 1500, uygun FE 891, benzersiz uygun x 874, hata 0, ozellik hatasi 0), ATO r3 tohum 8003 (FE 1500, uygun FE 979, benzersiz uygun x 946, hata 0, ozellik hatasi 0), ATO r4 tohum 8004 (FE 1500, uygun FE 930, benzersiz uygun x 901, hata 0, ozellik hatasi 0) |
| Havuz A benzersiz uygun x (aramadan, FE-basina akis R-1) | 9640 |
| Tek-degisken azaltma inisi (tohum 8242, 12 baslangic) ek benzersiz x | 51 |
| Havuz B (tohum 8500, ilk 2000 ornek) uygun (T = 0) | 557 (havuza eklenen benzersiz: 557) |
| Havuz B genisletme (2001..6000) kullanildi mi | EVET (E ve/veya F bos kaldi; yalniz E/F icin; uygun 1217, eklenen 1217) |
| Toplam havuz (benzersiz x) | 11465 |

## Sinif ozeti
| Sinif | Ozellik tutan | Hamming elemesi | A1'den ayrismama | daha iyi sirali aday var | onceki sinifa atandi | Sonuc |
|---|---|---|---|---|---|---|
| A1 | 0 | 0 | 0 | 0 | 0 | ARANDI, BULUNAMADI |
| A2 | 0 | 0 | 0 | 0 | 0 | ARANDI, BULUNAMADI |
| B | 440 | 31 | 0 | 408 | 0 | SECILDI: x=3,0,2,2,2,2,4,0,1,3,0,0 (idx 1453, A/YAKO/r3/FE1297) |
| C | 0 | 0 | 0 | 0 | 1 | ARANDI, BULUNAMADI |
| D | 1246 | 223 | 0 | 1021 | 1 | SECILDI: x=4,0,3,0,2,1,1,1,2,1,1,2 (idx 3775, A/BTO/r2/FE1039) |
| E | 0 | 0 | 0 | 0 | 2 | ARANDI, BULUNAMADI |
| F | 2804 | 279 | 0 | 2524 | 2 | SECILDI: x=5,0,3,0,3,3,1,0,1,0,0,1 (idx 2962, A/BTO/r1/FE1265) |

## Sinif basina siralanmis ozellik tutan adaylar (ilk 25; secilmeyenlerin elenme nedeni)

### N2-A1
Ozellik tutan aday yok: ARANDI, BULUNAMADI (kural gevsetilmedi).

### N2-A2
Ozellik tutan aday yok: ARANDI, BULUNAMADI (kural gevsetilmedi).

### N2-B
| sira | idx | x | havuz/kaynak | maliyet TL | ozellik | durum |
|---|---|---|---|---|---|---|
| 1 | 1453 | 3,0,2,2,2,2,4,0,1,3,0,0 | A/YAKO/r3/FE1297 | 526187.7848035444 | elem=E32(1.0500412309510831) | SECILDI |
| 2 | 9324 | 4,0,3,2,1,1,1,0,1,0,0,2 | A/ATO/r4/FE988 | 509480.76648781821 | elem=E30(1.050083796228209) | Hamming<4 (n2) |
| 3 | 6620 | 4,0,3,0,5,1,0,3,1,1,1,2 | A/ATO/r1/FE967 | 502346.77661266195 | elem=E37(1.0500955703604109) | sinifta daha iyi sirali aday var (sira 3) |
| 4 | 602 | 2,3,2,2,2,3,1,1,0,4,0,2 | A/YAKO/r2/FE262 | 575645.83501729183 | elem=E32(1.0501320406068948) | sinifta daha iyi sirali aday var (sira 4) |
| 5 | 5645 | 4,0,3,1,2,4,1,1,1,4,0,1 | A/BTO/r4/FE1033 | 563036.25374926114 | elem=E26(1.0501940422739071) | sinifta daha iyi sirali aday var (sira 5) |
| 6 | 5428 | 4,2,2,1,1,1,1,1,2,0,0,1 | A/BTO/r4/FE745 | 516436.63762549625 | elem=E38(1.0502451375572381) | sinifta daha iyi sirali aday var (sira 6) |
| 7 | 2707 | 4,0,5,1,5,5,1,1,1,3,0,3 | A/BTO/r1/FE929 | 532494.37832402484 | elem=E37(1.0497300357373245) | sinifta daha iyi sirali aday var (sira 7) |
| 8 | 5786 | 4,1,5,1,1,1,1,0,1,2,1,1 | A/BTO/r4/FE1227 | 564084.918653693 | elem=E37(1.0497114109277996) | sinifta daha iyi sirali aday var (sira 8) |
| 9 | 10017 | 3,2,2,1,0,5,0,0,4,0,0,2 | B/1166 | 573421.21523151023 | elem=E20(1.0504829227090156) | sinifta daha iyi sirali aday var (sira 9) |
| 10 | 7275 | 4,0,3,2,0,4,1,0,1,1,0,3 | A/ATO/r2/FE610 | 515372.79386393423 | elem=E26(1.0494215619912404) | sinifta daha iyi sirali aday var (sira 10) |
| 11 | 9278 | 4,2,3,2,5,0,1,0,2,0,1,2 | A/ATO/r4/FE920 | 540745.54863719689 | elem=E38(1.0507279888144907) | sinifta daha iyi sirali aday var (sira 11) |
| 12 | 6800 | 5,0,3,1,1,1,2,0,2,2,0,3 | A/ATO/r1/FE1242 | 516278.54970957863 | elem=E35(1.0507317728547452) | sinifta daha iyi sirali aday var (sira 12) |
| 13 | 3744 | 3,1,3,0,1,1,0,1,0,1,1,3 | A/BTO/r2/FE995 | 499473.96768216079 | elem=E41(1.0507870175849858) | sinifta daha iyi sirali aday var (sira 13) |
| 14 | 10100 | 2,4,4,0,5,3,1,2,4,5,0,0 | B/1505 | 636163.10563525569 | elem=E36(1.049129058845274) | sinifta daha iyi sirali aday var (sira 14) |
| 15 | 2726 | 4,2,3,1,1,4,2,0,4,0,1,1 | A/BTO/r1/FE950 | 540905.60396230023 | elem=E37(1.0489213458695987) | sinifta daha iyi sirali aday var (sira 15) |
| 16 | 8807 | 6,0,3,0,1,4,0,1,1,1,0,1 | A/ATO/r4/FE150 | 500823.3913289847 | elem=E38(1.0510787721359283) | sinifta daha iyi sirali aday var (sira 16) |
| 17 | 7446 | 2,3,2,3,2,1,5,4,0,5,0,0 | A/ATO/r2/FE914 | 593434.32958273776 | elem=E38(1.0511858871555146) | sinifta daha iyi sirali aday var (sira 17) |
| 18 | 8850 | 5,0,5,1,2,1,0,0,0,4,0,2 | A/ATO/r4/FE221 | 548032.18654030433 | elem=E36(1.0513445372725003) | sinifta daha iyi sirali aday var (sira 18) |
| 19 | 5848 | 4,0,3,0,1,1,1,0,1,1,0,3 | A/BTO/r4/FE1314 | 495347.87348479 | elem=E37(1.0485731382869252) | Hamming<4 (n2) |
| 20 | 6134 | 4,0,5,1,5,4,0,3,0,5,0,1 | A/ATO/r1/FE251 | 539109.40683805221 | elem=E26(1.05142687854115) | sinifta daha iyi sirali aday var (sira 20) |
| 21 | 8723 | 4,0,3,1,0,4,0,1,0,0,0,3 | A/ATO/r3/FE1454 | 494113.71217215096 | elem=E25(1.0515185245722511) | Hamming<4 (n4) |
| 22 | 3046 | 4,0,5,1,1,2,1,0,1,0,0,0 | A/BTO/r1/FE1383 | 511510.9161476742 | elem=E42(1.0482666602198867) | Hamming<4 (n9-ERRATA#9) |
| 23 | 2113 | 2,3,3,1,5,4,0,2,0,3,1,1 | A/YAKO/r4/FE1470 | 556501.24159216974 | elem=E25(1.0519904809348362) | sinifta daha iyi sirali aday var (sira 23) |
| 24 | 6921 | 3,1,3,0,2,1,0,1,0,1,1,2 | A/ATO/r1/FE1453 | 508523.83070061787 | elem=E38(1.0520439868788063) | sinifta daha iyi sirali aday var (sira 24) |
| 25 | 6321 | 3,1,4,0,0,4,1,1,1,3,0,3 | A/ATO/r1/FE520 | 509614.62350858044 | elem=E38(1.0520828905509458) | sinifta daha iyi sirali aday var (sira 25) |

### N2-C
Ozellik tutan aday yok: ARANDI, BULUNAMADI (kural gevsetilmedi).

### N2-D
| sira | idx | x | havuz/kaynak | maliyet TL | ozellik | durum |
|---|---|---|---|---|---|---|
| 1 | 3775 | 4,0,3,0,2,1,1,1,2,1,1,2 | A/BTO/r2/FE1039 | 498895.02968274633 | face=BG2/ust;FaceDc=1.0000000000000002 | SECILDI |
| 2 | 6608 | 4,0,5,0,2,2,0,0,0,5,0,3 | A/ATO/r1/FE944 | 545111.86779654992 | face=BG1/ust;FaceDc=1.0000000000000002 | sinifta daha iyi sirali aday var (sira 2) |
| 3 | 9690 | 4,0,3,0,4,0,2,1,0,0,0,2 | A/descent/ATO/r4/step1 | 460120.03441829013 | face=BG1/ust;FaceDc=1 | Hamming<4 (n3) |
| 4 | 9668 | 5,0,3,0,1,1,1,2,0,0,0,1 | A/descent/BTO/r1/step2 | 460410.40565503179 | face=BG1/ust;FaceDc=1 | Hamming<4 (n1) |
| 5 | 9568 | 4,0,4,0,2,1,2,1,0,0,0,3 | A/ATO/r4/FE1382 | 460978.01448407304 | face=BG1/ust;FaceDc=1 | sinifta daha iyi sirali aday var (sira 5) |
| 6 | 9405 | 4,0,4,0,4,0,1,1,0,0,0,3 | A/ATO/r4/FE1127 | 461681.2618216066 | face=BG1/ust;FaceDc=1 | Hamming<4 (n3) |
| 7 | 9570 | 4,0,3,0,2,2,1,1,0,0,1,3 | A/ATO/r4/FE1389 | 462245.90131190536 | face=BG1/ust;FaceDc=1 | sinifta daha iyi sirali aday var (sira 7) |
| 8 | 6827 | 5,0,4,0,1,2,1,0,0,0,0,3 | A/ATO/r1/FE1291 | 462416.83069910924 | face=BG1/ust;FaceDc=1 | sinifta daha iyi sirali aday var (sira 8) |
| 9 | 8661 | 5,0,3,0,3,1,0,1,0,0,0,3 | A/ATO/r3/FE1352 | 462559.36223974405 | face=BG1/ust;FaceDc=1 | Hamming<4 (n7) |
| 10 | 9283 | 4,0,4,0,5,0,1,1,0,0,0,3 | A/ATO/r4/FE925 | 462744.58194294904 | face=BG1/ust;FaceDc=1 | sinifta daha iyi sirali aday var (sira 10) |
| 11 | 4033 | 5,0,3,0,2,1,0,2,0,0,0,2 | A/BTO/r2/FE1385 | 462827.12046561192 | face=BG1/ust;FaceDc=1 | sinifta daha iyi sirali aday var (sira 11) |
| 12 | 6712 | 4,0,3,0,2,2,0,2,0,0,0,2 | A/ATO/r1/FE1112 | 463091.26620557671 | face=BG1/ust;FaceDc=1 | Hamming<4 (n4) |
| 13 | 8539 | 5,0,4,0,4,0,1,1,0,0,0,3 | A/ATO/r3/FE1139 | 463278.40890881151 | face=BG1/ust;FaceDc=1 | sinifta daha iyi sirali aday var (sira 13) |
| 14 | 2124 | 4,0,3,0,1,3,1,3,0,0,0,1 | A/YAKO/r4/FE1484 | 463380.75894074992 | face=BG1/ust;FaceDc=1 | Hamming<4 (n2) |
| 15 | 3120 | 4,0,3,0,1,1,3,1,1,0,0,3 | A/BTO/r1/FE1482 | 463519.38674873242 | face=BG1/ust;FaceDc=1 | Hamming<4 (n5) |
| 16 | 9662 | 4,0,3,0,1,3,1,3,0,0,0,0 | A/descent/YAKO/r4/step1 | 463607.123659828 | face=BG1/ust;FaceDc=1 | Hamming<4 (n2) |
| 17 | 9478 | 4,0,4,0,0,4,2,2,0,0,0,3 | A/ATO/r4/FE1234 | 464177.84497783729 | face=BG1/ust;FaceDc=1 | sinifta daha iyi sirali aday var (sira 17) |
| 18 | 8675 | 5,0,4,0,1,1,1,3,0,0,0,0 | A/ATO/r3/FE1373 | 464272.94266987295 | face=BG1/ust;FaceDc=1 | Hamming<4 (n5) |
| 19 | 3596 | 4,0,3,0,1,3,2,2,0,0,1,2 | A/BTO/r2/FE803 | 464293.46690752462 | face=BG1/ust;FaceDc=1 | sinifta daha iyi sirali aday var (sira 19) |
| 20 | 7691 | 4,0,3,0,0,4,2,2,0,0,1,2 | A/ATO/r2/FE1326 | 464421.07600250386 | face=BG1/ust;FaceDc=1 | Hamming<4 (n4) |
| 21 | 9308 | 4,0,4,0,5,0,3,1,0,0,0,2 | A/ATO/r4/FE962 | 464431.19168835081 | face=BG1/ust;FaceDc=1 | sinifta daha iyi sirali aday var (sira 21) |
| 22 | 5837 | 4,0,3,0,2,1,1,2,1,0,0,2 | A/BTO/r4/FE1297 | 464485.10016811412 | face=BG1/ust;FaceDc=1 | Hamming<4 (n2) |
| 23 | 9437 | 4,0,4,0,2,1,2,0,0,0,0,3 | A/ATO/r4/FE1179 | 464609.11200691294 | face=BG1/ust;FaceDc=1 | Hamming<4 (n8) |
| 24 | 7554 | 5,0,4,0,4,0,1,2,0,0,0,3 | A/ATO/r2/FE1082 | 464820.00326428865 | face=BG1/ust;FaceDc=1 | sinifta daha iyi sirali aday var (sira 24) |
| 25 | 6791 | 4,0,4,0,0,5,1,2,0,0,0,2 | A/ATO/r1/FE1229 | 464930.47239405819 | face=BG1/ust;FaceDc=1 | sinifta daha iyi sirali aday var (sira 25) |

### N2-E
Ozellik tutan aday yok: ARANDI, BULUNAMADI (kural gevsetilmedi).

### N2-F
| sira | idx | x | havuz/kaynak | maliyet TL | ozellik | durum |
|---|---|---|---|---|---|---|
| 1 | 9420 | 4,0,3,0,4,3,1,0,0,0,0,1 | A/ATO/r4/FE1148 | 472181.89203801024 | minAvsRatio=2.6618408434464418 | Hamming<4 (n2) |
| 2 | 9651 | 5,0,3,0,4,2,1,0,0,0,0,1 | A/descent/YAKO/r2/step5 | 472007.74168197496 | minAvsRatio=2.6520997033280214 | Hamming<4 (n3) |
| 3 | 2962 | 5,0,3,0,3,3,1,0,1,0,0,1 | A/BTO/r1/FE1265 | 476320.85213299643 | minAvsRatio=2.6489187884446603 | SECILDI |
| 4 | 9653 | 4,0,3,0,3,2,1,0,0,0,0,1 | A/descent/YAKO/r2/step7 | 469881.2545746715 | minAvsRatio=2.6457243631675498 | Hamming<4 (n2) |
| 5 | 9652 | 5,0,3,0,3,2,1,0,0,0,0,1 | A/descent/YAKO/r2/step6 | 470957.88198744564 | minAvsRatio=2.6439221195650515 | sinifta daha iyi sirali aday var (sira 5) |
| 6 | 3077 | 4,0,3,0,2,3,1,0,1,0,0,1 | A/BTO/r1/FE1426 | 474109.55116095976 | minAvsRatio=2.6417925314211579 | sinifta daha iyi sirali aday var (sira 6) |
| 7 | 9654 | 4,0,3,0,2,2,1,0,0,0,0,1 | A/descent/YAKO/r2/step8 | 466007.8742738351 | minAvsRatio=2.6354229805199476 | Hamming<4 (n2) |
| 8 | 8711 | 5,0,3,0,3,4,1,0,0,0,0,2 | A/ATO/r3/FE1435 | 473345.98946745507 | minAvsRatio=2.6340039550180574 | Hamming<4 (n2) |
| 9 | 6848 | 5,0,3,0,2,5,1,0,0,0,0,2 | A/ATO/r1/FE1324 | 473319.78434156568 | minAvsRatio=2.6324596391550146 | Hamming<4 (n2) |
| 10 | 6300 | 5,0,3,0,5,3,1,0,1,1,0,2 | A/ATO/r1/FE485 | 484898.55656020809 | minAvsRatio=2.6274831306368682 | sinifta daha iyi sirali aday var (sira 10) |
| 11 | 9655 | 4,0,3,0,2,1,1,0,0,0,0,1 | A/descent/YAKO/r2/step9 | 464903.40356088377 | minAvsRatio=2.6217592310611715 | Hamming<4 (n2) |
| 12 | 6719 | 5,0,3,0,2,3,1,0,0,0,0,2 | A/ATO/r1/FE1124 | 470957.3542665838 | minAvsRatio=2.618611763638143 | Hamming<4 (n2) |
| 13 | 8674 | 5,0,3,0,3,4,1,0,0,0,0,3 | A/ATO/r3/FE1372 | 473104.9432696444 | minAvsRatio=2.61138055394661 | sinifta daha iyi sirali aday var (sira 13) |
| 14 | 6639 | 4,0,3,0,1,3,1,0,0,0,0,2 | A/ATO/r1/FE1001 | 465953.49373502168 | minAvsRatio=2.60896271551849 | Hamming<4 (n2) |
| 15 | 4011 | 4,0,3,0,3,1,1,0,1,0,0,2 | A/BTO/r2/FE1359 | 469888.26503229071 | minAvsRatio=2.605222892407852 | Hamming<4 (n2) |
| 16 | 9678 | 4,0,3,0,4,0,1,0,0,0,0,2 | A/descent/BTO/r3/step5 | 465685.60037821787 | minAvsRatio=2.6037134501519859 | Hamming<4 (n2) |
| 17 | 2895 | 4,0,3,0,1,1,1,0,1,0,0,1 | A/BTO/r1/FE1174 | 467951.3494778563 | minAvsRatio=2.6020162049386895 | Hamming<4 (n2) |
| 18 | 4035 | 4,0,3,0,3,2,1,0,0,0,0,3 | A/BTO/r2/FE1387 | 469132.66513072874 | minAvsRatio=2.5983146851201426 | Hamming<4 (n2) |
| 19 | 4096 | 4,0,3,0,3,1,1,0,0,0,0,3 | A/BTO/r2/FE1463 | 465355.37134563853 | minAvsRatio=2.5876233188303157 | Hamming<4 (n2) |
| 20 | 8643 | 5,0,3,0,1,3,1,0,0,0,0,3 | A/ATO/r3/FE1315 | 466991.35076840181 | minAvsRatio=2.5859463582588562 | Hamming<4 (n2) |
| 21 | 9673 | 4,0,3,0,1,1,1,0,0,0,0,2 | A/descent/BTO/r2/step2 | 463626.234595542 | minAvsRatio=2.5828364187481778 | Hamming<4 (n2) |
| 22 | 9672 | 5,0,3,0,1,1,1,0,0,0,0,2 | A/descent/BTO/r2/step1 | 464866.20385237096 | minAvsRatio=2.5806203736848352 | Hamming<4 (n2) |
| 23 | 5914 | 4,0,3,0,2,1,1,0,0,0,0,3 | A/BTO/r4/FE1395 | 464341.99431894341 | minAvsRatio=2.5769820288458094 | Hamming<4 (n2) |
| 24 | 9425 | 3,1,3,0,1,5,1,0,0,0,0,3 | A/ATO/r4/FE1157 | 488165.8465294101 | minAvsRatio=2.5685815032682666 | Hamming<4 (n1) |
| 25 | 5423 | 4,0,3,0,5,3,2,0,2,0,0,3 | A/BTO/r4/FE738 | 482585.68789701327 | minAvsRatio=2.5554289940764474 | sinifta daha iyi sirali aday var (sira 25) |
