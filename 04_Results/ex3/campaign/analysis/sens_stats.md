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

## 3. Critic notlari (elle eklendi, betik ciktisi DEGIL; 2026-12-13)

Kaynak: `06_Review_Audit/Review_sens_critic.md` K1-K4 (KOSULLU ONAY). Bu bolum `ex3_sens_stats.py` tarafindan uretilmedi; betik yeniden calistirilirsa bolum 1-2 yeniden uretilir, bu bolum elle korunmalidir. Yukaridaki sayilar degismedi.

- (K1) fR x2 icin okuma: 40 TL/kg ve altinda lif secildi (40'ta 10/10 lif>0); daha yuksek fiyat test edilmedi. "x2 icin esik 40 ustunde" bir ongoru, olcum degildir. Sabit-kesit break-even ile ayni mertebe yalniz fR x1 icin gecerlidir (x2: sabit kesit 23,6-26,4 TL/kg, aramada 40'ta lif secildi).
- (K2) p-degerleri betimseldir; lifsiz referans 30/30 sifir varyanslidir, bu yuzden Mann-Whitney p'leri (1e-5 mertebesi) anlam tasimaz. Raporlanacak olcu: "n/10 kosu lifsiz referansin altinda; medyan fark %". p'ler yalniz ek tabloda, "betimsel, aile disi" etiketiyle.
- (K3) fR x2 yalniz "duyarlilik noktasi, kaynaga baglanmamis" olarak anilir (`FibreTable.vb:55-62`: fR1 ve fR3 birlikte carpilir, fR3/fR1 orani sabit kalir; fR2/fR4, fc, doz, fiyat, tip carpilmaz). Fiziksel/ongorulen bir malzeme degildir.
- (K4a) Holm ailesi (8 test) on kayitta tanimli degildir (PREREG: ek materyal duyarlilik aile disi betimsel); bu betigin post-hoc ekidir, daha muhafazakar olsa da on kayitli degildir.
- (K4b) On kayit 5-6 fiyat noktasi ongorur; burada 4 fiyat (40/20/10/0) + kampanya 90 TL/kg. fR x2 icin 90 ve 60 TL/kg noktalari yoktur; CSIDB 90 TL/kg + x2 sonucu bilinmiyor.
- (K4c) fp20/fR x1'de lif secen 2 kosunun maliyeti (456 403) lifsizden (456 329) +74 TL pahalidir: bu "lif>0" gecisi maliyet avantaji degil arama gurultusudur; avantaj 10 TL/kg'da baslar. "Lif secimi 20 TL/kg'da basliyor" yazilmaz.
- (K4d) fR x2/fp40'ta sabit-kesit (lifli pahali, +%0,91...+%1,73) ile arama (-%0,46) celismez: arama kesiti degistirir (en iyi x vektoru kampanya ortak noktasindan farkli; ilk ve yedinci degisken). Maliyetin hangi bilesenden (kalip, beton, donati, kolon) geldigi olculmedi; ayristirma yapilmadi (DOGRULANAMADI).
- Ek: fp0 satirlari fiziksel senaryo degil "lif bedava" sinir durumudur; makalede kullanilirsa "kazanc tavani" etiketi sart. `price_fr_fixedsection.md` UTF-8 degil (Windows-1252 baytlari); ekine konmadan once kodlamasi duzeltilmeli (dusuk oncelik).
- Yasak (Critic): "lif pahali/ekonomik degil", "lifli >= lifsiz", tek esik fiyat, "optimum", 0 TL/kg'i kazanc diye sunmak, mekanizma iddiasi, fR x2 icin 90/60 TL/kg yorumu.
