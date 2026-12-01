# V2d FEM-only özet (ETABS yok): desen tamlık (V4-DESEN) ve burulma zarfı G/W (V4-T-ENV FEM tarafı)

Araç: `Ex3DumpT.exe patterns|tenv` (T DLL `8ddbb862…`). Etiket: BİLGİ; makale bulgusu değil.

## 1. Desen tamlık (ACI 6.4.3.2; program gravite kombinasyonları zarfı / tüm 2^8 panel yük durumunun kesin üst sınırı)

Kesin sınır = D kısmı + Σ max(0, c_p) (doğrusal superpozisyon; her istasyon). Sınır ACI'nin istediği iki desenden (a, b) KATIDIR; oran < 1 ACI ihlali ANLAMINA GELMEZ. ACI eşdeğerliği: DOĞRULANAMADI.

| Tasarım | bileşen | min oran | 3 en düşük eleman | oran < 0,9999 olan / 24 |
|---|---|---|---|---|
| mid | M3+ | 0.9675 | E33 0.968, E34 0.968, E37 0.969 | 24 |
| mid | M3- | 0.9975 | E29 0.997, E30 0.997, E25 0.997 | 8 |
| mid | V2 | 0.9975 | E25 0.997, E26 0.997, E30 0.997 | 16 |
| mid | T | 0.6030 | E39 0.603, E40 0.603, E33 0.614 | 24 |
| big | M3+ | 0.9702 | E34 0.970, E33 0.970, E37 0.972 | 24 |
| big | M3- | 0.9999 | E24 1.000, E19 1.000, E20 1.000 | 4 |
| big | V2 | 0.9984 | E26 0.998, E30 0.998, E25 0.998 | 12 |
| big | T | 0.6670 | E40 0.667, E39 0.667, E33 0.673 | 24 |
| min | M3+ | 0.9674 | E33 0.967, E34 0.967, E37 0.970 | 24 |
| min | M3- | 0.9988 | E25 0.999, E26 0.999, E30 0.999 | 8 |
| min | V2 | 0.9978 | E29 0.998, E25 0.998, E26 0.998 | 16 |
| min | T | 0.5938 | E39 0.594, E40 0.594, E34 0.594 | 24 |
| ort | M3+ | 0.9631 | E33 0.963, E34 0.963, E31 0.969 | 24 |
| ort | M3- | 0.9931 | E26 0.993, E29 0.993, E25 0.993 | 12 |
| ort | V2 | 0.9968 | E25 0.997, E26 0.997, E29 0.997 | 16 |
| ort | T | 0.6300 | E40 0.630, E39 0.630, E34 0.638 | 24 |

## 2. Burulma zarfı (FEM): G ve W oturumları ayrı; eşik φTth; gerekli kiriş sayısı

| Tasarım | G: Tu ≥ φTth | W: Tu ≥ φTth | G veya W | yalnız W'de | yalnız G'de | grup A_l (mm²) | eleman kümesi |
|---|---|---|---|---|---|---|---|
| big | 0 | 0 | 0 | 0 | 0 | {} |  |
| mid | 4 | 4 | 8 | 4 | 4 | {'BG2': 457.6} | E25, E26, E29, E30, E37, E38, E41, E42 |
| min | 18 | 12 | 18 | 0 | 6 | {'BG1': 388.0, 'BG2': 260.9} | E19, E20, E23, E24, E25, E26, E27, E28, E29, E30 |
| ort | 0 | 0 | 0 | 0 | 0 | {} |  |
| 3_1_3_0_1_1_1_2_0_0_0_1 | 0 | 0 | 0 | 0 | 0 | {} |  |
| 4_0_3_0_0_4_0_1_0_0_0_2 | 0 | 0 | 0 | 0 | 0 | {} |  |
| 4_0_3_0_0_5_0_1_0_0_0_1 | 0 | 4 | 4 | 4 | 0 | {'BG2': 353.5} | E37, E38, E41, E42 |
| 4_0_3_0_1_1_0_1_0_0_0_1 | 0 | 4 | 4 | 4 | 0 | {'BG2': 350.7} | E37, E38, E41, E42 |
| 4_0_3_0_1_1_1_0_0_0_0_2 | 0 | 0 | 0 | 0 | 0 | {} |  |
| 4_0_3_0_1_1_1_1_0_0_0_0 | 0 | 0 | 0 | 0 | 0 | {} |  |
| 4_0_3_0_1_1_2_0_0_0_0_1 | 0 | 0 | 0 | 0 | 0 | {} |  |
| 4_0_3_0_1_2_0_1_0_0_0_0 | 4 | 4 | 8 | 4 | 4 | {'BG2': 349.1} | E25, E26, E29, E30, E37, E38, E41, E42 |
| 4_0_3_0_4_0_1_0_0_0_0_2 | 0 | 0 | 0 | 0 | 0 | {} |  |
