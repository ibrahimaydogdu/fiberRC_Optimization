# Ex3 kampanya analizi (betimsel)

Kaynak: `04_Results/ex3/campaign/out` (240 CSV). Birincil olcu: kosu basina en iyi uygun maliyet (TL); uygunsuz kosu +inf. Ustunluk/optimum iddiasi yok.

## 0. Butunluk

- Baslik (DLL/ikili SHA satiri) farkli deger sayisi: **1** (1 olmali).
- FE != 10000 olan kosu: **0**; errors sayaci != 0 olan: **0**.
- Tohum != 5000+kosu: **0**.
- Hucre basina kosu: ATO-fibre=30, ATO-plain=30, BTO-fibre=30, BTO-plain=30, RAND-fibre=30, RAND-plain=30, YAKO-fibre=30, YAKO-plain=30

## 1. Hucre ozeti (TL; En iyi / Medyan / Kotu; ortalama+SS yalniz uygun kosulardan)

| Yontem | Senaryo | n | Uygunsuz | En iyi | Medyan | Kotu | Ort. (uygun) | SS (uygun) | Lif>0 kosu | Sure ort. (s) |
|---|---|---|---|---|---|---|---|---|---|---|
| YAKO | lifsiz | 30 | 0 | 456329 | 456329 | 457459 | 456404 | 287 | - | 619 |
| YAKO | lifli | 30 | 0 | 456329 | 458940 | 464697 | 459138 | 2319 | - | 546 |
| BTO | lifsiz | 30 | 0 | 456329 | 456329 | 456329 | 456329 | 0 | - | 576 |
| BTO | lifli | 30 | 0 | 456329 | 456329 | 456329 | 456329 | 0 | - | 595 |
| ATO | lifsiz | 30 | 0 | 456329 | 456329 | 456329 | 456329 | 0 | - | 618 |
| ATO | lifli | 30 | 0 | 456329 | 456329 | 456329 | 456329 | 0 | - | 542 |
| RAND | lifsiz | 30 | 0 | 461219 | 469223 | 475020 | 469255 | 3940 | - | 543 |
| RAND | lifli | 30 | 0 | 474337 | 487827 | 499813 | 487642 | 5969 | - | 584 |

## 2. Lifli-lifsiz (Holm ailesi = 3: YAKO, BTO, ATO; MWU iki yonlu; A12 = P(lifli < lifsiz))

| Yontem | Medyan lifsiz | Medyan lifli | Fark % (lifli-lifsiz)/lifsiz | U p (ham) | Holm p | A12 | Esit (bag) cift |
|---|---|---|---|---|---|---|---|
| YAKO | 456329 | 458940 | +0.57 | 4.05e-10 | 1.21e-09 | 0.06 | 90 |
| BTO | 456329 | 456329 | +0.00 | 1.00e+00 | 1.00e+00 | 0.50 | 900 |
| ATO | 456329 | 456329 | +0.00 | 1.00e+00 | 1.00e+00 | 0.50 | 900 |

## 3. Yontemler arasi (betimsel, p yok): medyan TL ve RAND'a gore fark %

| Senaryo | YAKO | BTO | ATO | RAND |
|---|---|---|---|---|
| lifsiz | 456329 (-2.7%) | 456329 (-2.7%) | 456329 (-2.7%) | 469223 (+0.0%) |
| lifli | 458940 (-5.9%) | 456329 (-6.5%) | 456329 (-6.5%) | 487827 (+0.0%) |
