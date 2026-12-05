# Ex3 sens2: ATO lifli, fR x2 icin lif fiyati 90 ve 60 TL/kg (betimsel; EK MATERYAL; POST-HOC; bulgu degil)

Kaynak: `04_Results/ex3/campaign/sens2/out` (20 CSV; beklenen 20), baglam `04_Results/ex3/campaign/sens/out`, referans kampanya `04_Results/ex3/campaign/out`. 10 kosu/hucre, tohum 5001-5010, 10 000 FE, ATO, ayni donmus ikili. Bu iki ayar `ex3_sens_stats.py` ailesine ON KAYITLI DEGILDI (post-hoc eklenti); baska duzeye genelleme yok.

Butunluk: FE != 10000 veya uygunsuz kosu: 0; ERROR dosyasi: 0; kosu/hucre: fr2-fp60=10, fr2-fp90=10.

Referans: lifsiz ATO ayni 10 tohum medyani **456329** TL (kampanya n=30 medyani 456329). Lifsiz referansin 10 kosusu ayni degerde ise varyans sifirdir; Mann-Whitney p'leri BILGI niteligindedir, ana okuma lif>0 kosu sayisi ve medyan farkidir.

## 1. Hucre ozeti (once n/10; sonra maliyet)

| fR | Fiyat TL/kg | n | Lif>0 kosu (n/10) | Lif=0 kosu | Medyan TL | En iyi | Kotu | Medyan vs lifsiz % | A12 (P lifli<lifsiz) | U p (ham) | Holm p (aile 2) | Holm p (aile 10) | Kaynak |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| x2 | 90 | 10 | 0/10 | 10 | 456329 | 456329 | 456329 | +0.00 | 0.50 | 1 | 1 | 1 | sens2 (YENI, post-hoc) |
| x2 | 60 | 10 | 0/10 | 10 | 456329 | 456329 | 456329 | +0.00 | 0.50 | 1 | 1 | 1 | sens2 (YENI, post-hoc) |

Baglam (ayni fR x2; onceki `sens/out`, ayni tohumlar, DEGISMEDI):

| fR | Fiyat TL/kg | n | Lif>0 kosu (n/10) | Lif=0 kosu | Medyan TL | En iyi | Kotu | Medyan vs lifsiz % | A12 (P lifli<lifsiz) | U p (ham) | Holm p (aile 2) | Holm p (aile 10) | Kaynak |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| x2 | 40 | 10 | 10/10 | 0 | 454220 | 454220 | 455045 | -0.46 | 1.00 | 3.32e-05 | - | 0.000219 | sens (onceki) |
| x2 | 20 | 10 | 10/10 | 0 | 445953 | 445953 | 445974 | -2.27 | 1.00 | 2.43e-05 | - | 0.000219 | sens (onceki) |
| x2 | 10 | 10 | 10/10 | 0 | 441378 | 441378 | 441597 | -3.28 | 1.00 | 2.43e-05 | - | 0.000219 | sens (onceki) |
| x2 | 0 | 10 | 10/10 | 0 | 436578 | 436578 | 437094 | -4.33 | 1.00 | 2.43e-05 | - | 0.000219 | sens (onceki) |

Aile 10 = sens (8 hucre) + sens2 (2 hucre); onceki rapordaki Holm p (aile 8) bu rapordaki aile-10 degerleriyle ayni degildir; makalede bir aile secilip etiketlenir.

## 2. Okuma siniri

- 'fR x2 icin esik fiyat', mekanizma (hangi bilesen: x2 fR mi, fp40 mi) veya 'lif ekonomik/pahali' hukmu cikarilmaz; yalniz bu noktalarda ATO'nun buldugu sonuclar raporlanir.
- Fiyat 0 TL/kg kazanc olarak sunulmaz. 90/60 TL/kg ayarlari sabit tek fR x2 noktasindadir; baska fR duzeyine genelleme yok.
- Hucre basina 10 kosu; yalniz ATO; yontemler arasi p verilmez. Lifsiz referans sifir varyansli olabilir (bkz. ustte).
- Sabit-kesit break-even (`price_fr_fixedsection.md`) ile bu arama sonucu ayri tutulur.
