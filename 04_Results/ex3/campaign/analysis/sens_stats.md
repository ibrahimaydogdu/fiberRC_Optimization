# Ex3 duyarlilik analizi: ATO lifli, fR olcegi x lif fiyati (betimsel; EK MATERYAL, bulgu degil)

Kaynak: `04_Results/ex3/campaign/sens/out` (80 CSV) ve kampanya `04_Results/ex3/campaign/out`. 10 kosu/hucre, tohum 5001-5010 (kampanya kosu 1-10 ile ayni tohumlar), 10 000 FE, ATO. Yalnizca bu iki fR olcegi ve dort fiyat; baska duzeye genelleme yok.

Butunluk: FE != 10000 veya uygunsuz kosu: 0. Kosu sayisi/hucre: fr1-fp0=10, fr1-fp10=10, fr1-fp20=10, fr1-fp40=10, fr2-fp0=10, fr2-fp10=10, fr2-fp20=10, fr2-fp40=10.

Referans (kampanya): lifsiz ATO medyan **456329** (n=30), ayni 10 tohum medyani **456329**; lifli fp90 fr1.0 medyan **456329** (n=30), ayni 10 tohum **456329**; lifli fp90'da lif=0 kosu: 30/30.

## 1. Hucre ozeti

| fR olcegi | Fiyat TL/kg | n | Medyan TL | En iyi | Kotu | Medyan vs lifsiz (ayni 10 tohum) % | Lif=0 kosu | Lif>0 kosu | A12 (P lifli<lifsiz) | U p (ham) | Holm p |
|---|---|---|---|---|---|---|---|---|---|---|---|
| x1 | 40 | 10 | 456329 | 456329 | 456329 | +0.00 | 10 | 0 | 0.50 | 1 | 1 |
| x1 | 20 | 10 | 456329 | 456329 | 456403 | +0.00 | 8 | 2 | 0.40 | 0.167 | 0.335 |
| x1 | 10 | 10 | 454033 | 454033 | 454149 | -0.50 | 0 | 10 | 1.00 | 2.43e-05 | 0.00017 |
| x1 | 0 | 10 | 449588 | 449588 | 449588 | -1.48 | 0 | 10 | 1.00 | 1.59e-05 | 0.000128 |
| x2 | 40 | 10 | 454220 | 454220 | 455045 | -0.46 | 0 | 10 | 1.00 | 3.32e-05 | 0.00017 |
| x2 | 20 | 10 | 445953 | 445953 | 445974 | -2.27 | 0 | 10 | 1.00 | 2.43e-05 | 0.00017 |
| x2 | 10 | 10 | 441378 | 441378 | 441597 | -3.28 | 0 | 10 | 1.00 | 2.43e-05 | 0.00017 |
| x2 | 0 | 10 | 436578 | 436578 | 437094 | -4.33 | 0 | 10 | 1.00 | 2.43e-05 | 0.00017 |

Fiyat 0 TL/kg satirlari: lif maliyetsiz oldugundan lifli uzay lifsiz uzayi kapsar; fark yalniz aramanin lifli degiskenlerle bulabildigini gosterir (ATO 10 000 FE, arama gurultusu dahil).

## 2. Okuma siniri

- Hucre basina 10 kosu; Holm ailesi 8 test; yontemler arasi p verilmez (yalniz ATO).
- Sabit-kesit break-even (`price_fr_fixedsection.md`) lif maliyetinin dogrusal oldugunu varsayar; burada arama kesiti degistirebilir. Iki sonuc ayri tutulur.
- 'Lif pahali/ekonomik' veya 'lifli >= lifsiz' hukmu bu tablodan cikarilmaz; yalniz bu fiyat/fR noktalarinda ATO'nun buldugu sonuclar raporlanir.
