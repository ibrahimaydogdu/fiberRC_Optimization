# V4-REG: J DLL (fea9969f...) <-> T DLL (8ddbb862...) bit-bit regresyon (2026-11-23)

Kuvvet dokumu = Analysis3D butun kombinasyon x eleman x istasyon (6 bilesen), Face, SwayPart, Sustained ("R" bicimi, SHA-256). Ozet = Ex3Result (maliyet, T, MaxG, kiris As/Av-s, kolon D/C).

| tasarim x | kuvvet dokumu J=T | ozet J=T | kuvvet SHA (ilk 12) | ozet SHA J | ozet SHA T |
|---|---|---|---|---|---|
| 3_1_3_0_1_1_1_2_0_0_0_1 | BIT-BIT AYNI | AYNI | 142c303412dc | 7ff6493eee81 | 7ff6493eee81 |
| 4_0_3_0_0_5_0_1_0_0_0_1 | BIT-BIT AYNI | FARKLI (beklenen: burulma gerekli tasarim) | f7f6daf60d84 | c3a982057aa8 | 30d6c5263dab |
| 4_0_3_0_1_1_0_1_0_0_0_1 | BIT-BIT AYNI | FARKLI (beklenen: burulma gerekli tasarim) | 3a1b53dc5057 | 013997ccd8f1 | 537e30fa3fc3 |
| 4_0_3_0_1_1_1_0_0_0_0_2 | BIT-BIT AYNI | AYNI | d68ecd02a091 | e67b83b2e868 | e67b83b2e868 |
| 4_0_3_0_1_1_1_1_0_0_0_0 | BIT-BIT AYNI | AYNI | b03d45f01db8 | 6b0dda3f005e | 6b0dda3f005e |
| 4_0_3_0_1_2_0_1_0_0_0_0 | BIT-BIT AYNI | FARKLI (beklenen: burulma gerekli tasarim) | 0b223208b03e | c4f81692ed05 | 132cfb0c844e |
| big | BIT-BIT AYNI | AYNI | d56765e3fbf2 | 529c05bd3e46 | 529c05bd3e46 |
| mid | BIT-BIT AYNI | FARKLI (beklenen: burulma gerekli tasarim) | e93ec68d1491 | e577824fbf4e | bf4a95ff0ae6 |
| min | BIT-BIT AYNI | FARKLI (beklenen: burulma gerekli tasarim) | 560fe2ed300c | 9a47b50d9e51 | 4f5fbf54009e |
| ort | BIT-BIT AYNI | AYNI | f882fa80ab8f | 18d51e5c1017 | 18d51e5c1017 |
