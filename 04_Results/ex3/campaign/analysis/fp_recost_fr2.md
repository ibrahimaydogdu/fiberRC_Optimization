# Ex3 sens: arama sonucu tasarimlarin yeniden maliyetlenmesi (YENI ARAMA YOK; betimsel; EK MATERYAL; bulgu degil)

Yontem: donmus `Ex3RunnerT3AX.exe --evalonly` (SHA listesi bat'lardakiyle ayni), `--fibre 1 --fr 2.00 --noex 1 --dd 0`. Her CSV'nin `x` vektoru kendi fiyatinda ve 0 TL/kg'da tek degerlendirme ile maliyetlenir. Lifsiz referans 456328.855 TL. Baglanma fiyati p* = (C_lifsiz - C_lifdisi)/kg, yalniz O sabit tasarim icindir; aramanin esik fiyati DEGILDIR.

| fR | Fiyat | Koşu | CSV maliyet | Yeniden maliyet | fark | T | Lif kg | Lif dışı TL (fiyatta) | Lif dışı TL (0 TL/kg) | Lif dışı eşit | Tasarım baglanma p* (TL/kg) | Lifsize göre % (kendi fiyatında) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| x2.00 | 40 | 1 | 454219.9388 | 454219.9388 | +0.0000 | 0 | 384.0 | 438859.94 | 438859.94 | evet | 45.49 | -0.46 |
| x2.00 | 40 | 2 | 454219.9388 | 454219.9388 | +0.0000 | 0 | 384.0 | 438859.94 | 438859.94 | evet | 45.49 | -0.46 |
| x2.00 | 40 | 3 | 454219.9388 | 454219.9388 | +0.0000 | 0 | 384.0 | 438859.94 | 438859.94 | evet | 45.49 | -0.46 |
| x2.00 | 40 | 4 | 454219.9388 | 454219.9388 | +0.0000 | 0 | 384.0 | 438859.94 | 438859.94 | evet | 45.49 | -0.46 |
| x2.00 | 40 | 5 | 454219.9388 | 454219.9388 | +0.0000 | 0 | 384.0 | 438859.94 | 438859.94 | evet | 45.49 | -0.46 |
| x2.00 | 40 | 6 | 455044.8662 | 455044.8662 | +0.0000 | 0 | 168.0 | 448324.87 | 448324.87 | evet | 47.64 | -0.28 |
| x2.00 | 40 | 7 | 454219.9388 | 454219.9388 | +0.0000 | 0 | 384.0 | 438859.94 | 438859.94 | evet | 45.49 | -0.46 |
| x2.00 | 40 | 8 | 454582.6410 | 454582.6410 | +0.0000 | 0 | 384.0 | 439222.64 | 439222.64 | evet | 44.55 | -0.38 |
| x2.00 | 40 | 9 | 454219.9388 | 454219.9388 | +0.0000 | 0 | 384.0 | 438859.94 | 438859.94 | evet | 45.49 | -0.46 |
| x2.00 | 40 | 10 | 454219.9388 | 454219.9388 | +0.0000 | 0 | 384.0 | 438859.94 | 438859.94 | evet | 45.49 | -0.46 |
| x2.00 | 20 | 1 | 445953.3410 | 445953.3410 | +0.0000 | 0 | 420.0 | 437553.34 | 437553.34 | evet | 44.70 | -2.27 |
| x2.00 | 20 | 2 | 445953.3410 | 445953.3410 | +0.0000 | 0 | 420.0 | 437553.34 | 437553.34 | evet | 44.70 | -2.27 |
| x2.00 | 20 | 3 | 445953.3410 | 445953.3410 | +0.0000 | 0 | 420.0 | 437553.34 | 437553.34 | evet | 44.70 | -2.27 |
| x2.00 | 20 | 4 | 445953.3410 | 445953.3410 | +0.0000 | 0 | 420.0 | 437553.34 | 437553.34 | evet | 44.70 | -2.27 |
| x2.00 | 20 | 5 | 445953.3410 | 445953.3410 | +0.0000 | 0 | 420.0 | 437553.34 | 437553.34 | evet | 44.70 | -2.27 |
| x2.00 | 20 | 6 | 445953.3410 | 445953.3410 | +0.0000 | 0 | 420.0 | 437553.34 | 437553.34 | evet | 44.70 | -2.27 |
| x2.00 | 20 | 7 | 445953.3410 | 445953.3410 | +0.0000 | 0 | 420.0 | 437553.34 | 437553.34 | evet | 44.70 | -2.27 |
| x2.00 | 20 | 8 | 445974.4115 | 445974.4115 | +0.0000 | 0 | 444.0 | 437094.41 | 437094.41 | evet | 43.32 | -2.27 |
| x2.00 | 20 | 9 | 445953.3410 | 445953.3410 | +0.0000 | 0 | 420.0 | 437553.34 | 437553.34 | evet | 44.70 | -2.27 |
| x2.00 | 20 | 10 | 445953.3410 | 445953.3410 | +0.0000 | 0 | 420.0 | 437553.34 | 437553.34 | evet | 44.70 | -2.27 |
| x2.00 | 10 | 1 | 441377.6109 | 441377.6109 | +0.0000 | 0 | 480.0 | 436577.61 | 436577.61 | evet | 41.15 | -3.28 |
| x2.00 | 10 | 2 | 441377.6109 | 441377.6109 | +0.0000 | 0 | 480.0 | 436577.61 | 436577.61 | evet | 41.15 | -3.28 |
| x2.00 | 10 | 3 | 441377.6109 | 441377.6109 | +0.0000 | 0 | 480.0 | 436577.61 | 436577.61 | evet | 41.15 | -3.28 |
| x2.00 | 10 | 4 | 441377.6109 | 441377.6109 | +0.0000 | 0 | 480.0 | 436577.61 | 436577.61 | evet | 41.15 | -3.28 |
| x2.00 | 10 | 5 | 441377.6109 | 441377.6109 | +0.0000 | 0 | 480.0 | 436577.61 | 436577.61 | evet | 41.15 | -3.28 |
| x2.00 | 10 | 6 | 441377.6109 | 441377.6109 | +0.0000 | 0 | 480.0 | 436577.61 | 436577.61 | evet | 41.15 | -3.28 |
| x2.00 | 10 | 7 | 441377.6109 | 441377.6109 | +0.0000 | 0 | 480.0 | 436577.61 | 436577.61 | evet | 41.15 | -3.28 |
| x2.00 | 10 | 8 | 441377.6109 | 441377.6109 | +0.0000 | 0 | 480.0 | 436577.61 | 436577.61 | evet | 41.15 | -3.28 |
| x2.00 | 10 | 9 | 441377.6109 | 441377.6109 | +0.0000 | 0 | 480.0 | 436577.61 | 436577.61 | evet | 41.15 | -3.28 |
| x2.00 | 10 | 10 | 441596.5404 | 441596.5404 | +0.0000 | 0 | 456.0 | 437036.54 | 437036.54 | evet | 42.31 | -3.23 |

## Özet (fiyat basina; koşu medyani/aralık)

| Fiyat | n | Lif kg (min–medyan–maks) | Baglanma p* (min–medyan–maks) TL/kg | Lif dışı eşit | maks fark yeniden-CSV TL | x = bestFeasible_x ve feasible |
|---|---|---|---|---|---|---|
| 40 | 10 | 168–384–384 | 44.5–45.5–47.6 | 10/10 | 0.0000 | 10/10 |
| 20 | 10 | 420–420–444 | 43.3–44.7–44.7 | 10/10 | 0.0000 | 10/10 |
| 10 | 10 | 456–480–480 | 41.1–41.1–42.3 | 10/10 | 0.0000 | 10/10 |

Anlamli buyukluk zarftir, medyan degil: **maks p* = 47.64 TL/kg** (30 tasarim). Bu, en az bir arama sonucu tasarimin o fiyatta lifsizden ucuz kaldigini gosteren VARLIK kaniti/alt sinirdir; ustten sinir bilgisi vermez. Ayni fiyat ve tohumlarda tasarim cesitliligi var (ornegin fp40'ta bir kosu 168 kg'lik, digerlerinden pahali bir tasarimda kalmis); ATO 10 000 FE sonunda ayni tasarima yakinsamamistir, bu 'optimum' dilini yasak tutar.

## Okuma siniri

- Bu tablo YENI ARAMA degildir; yalniz arama sonucu sabit tasarimlarin yeniden maliyetidir. p*, o tasarim kesit/sinif sabitken lifsiz referansla maliyet-esitlik fiyatidir; aramanin esik fiyati, optimum veya 'lif ekonomik/pahali' hukmu degildir.
- 'Lif dışı eşit' sutunu YALNIZ lif disi maliyetin ve T'nin fiyattan bagimsizligini sinar (fiyatta ve 0 TL/kg'da). kg = fibre/fiyat tanimi geregi kg x fiyat dogrusalligini AYRICA sinamaz; HAYIR cikarsa p* kullanilmaz.
- fp0 hucreleri haric: fiyat 0'da kg = fibre/fiyat tanimsiz (p* hesaplanamaz). CPLAIN (456328,855) sabit kodludur (kampanya lifsiz ATO 30/30 ayni deger; asdump_opt.csv 456328,86).
- fR x2 kaynaksiz bir duyarlilik olcegidir; maliyet yalniz program maliyetidir (ETABS dogrulamasi yok); n=10/hucre; fR x1 hesaba alinmadi.
- 'Yeniden maliyet = CSV maliyet' kontrolu donmus ikilinin ayni tasarimi yeniden urettigini gosterir (farklilik varsa DLL/ayar uyumsuzlugu).
- fR x2.00 ve bu fiyatlar disina genelleme yok; lifsiz referans 456328,855 TL kampanya degeridir.
