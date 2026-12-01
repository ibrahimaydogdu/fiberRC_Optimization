# V2d: tasarim seti (ETABS kosusundan ONCE yazildi; 2026-11-23)

Kural: GATES_V4.md R-SINIF. Mevcut tasarimlar mid, big, ort, min (V2a/V2b/V2c ile ayni x). Yeni tasarimlar (kisita yakin, T = 0, T1 DLL `Ex3Model.dll` SHA-256 `8ddbb86216b210d6129d5bef18ce81b9fa97f0b6febc70656de1df42dc52dfd9`):

1. Kisa FEM aramasi (Ex3RunnerT; lifsiz; YAKO/BTO/ATO x 4 kosu x 1 500 FE; tohum 7001-7004 (seed0 = 7000); cikti `search/EX3_*.csv`; en iyi uygun x'ler `bestFeasible_x`). BU ARAMA OPTIMUM ARAMA DEGILDIR (makale bulgusu degil); yalniz kisita yakin tasarim ureten bir arac.
2. Her baslangic x icin tek-degisken azaltma inisi (Ex3DumpT `descent`, tohum 4242): kesit/fc indeksini rastgele sirayla 1 azalt, T = 0 korundukca kabul -> uygun bolgenin siniri (`search/descent.csv`).
3. Secim olcutu: T = 0 ve kolon D/C maks in [0,90; 1,00]; baskin kisit cesitliligi (g5, g6, g2) ve burulma gerektiren kiris icerenler (n6, n7, n9); en cok 6 yeni tasarim (ETABS suresi). Secim sonuc (ETABS) gorulmeden yapildi.

| ad | x (12 degisken) | sinif | kolon D/C maks | baskin kisit | burulma gerekli (program, G+W zarfi) |
|---|---|---|---|---|---|
| n1 | 3,1,3,0,1,1,1,2,0,0,0,1 | U | 0,972 | g5 | 0 |
| n2 | 4,0,3,0,1,1,1,0,0,0,0,2 | U | 0,939 | g6 | 0 |
| n5 | 4,0,3,0,1,1,1,1,0,0,0,0 | U | 0,910 | g6 | 0 |
| n6 | 4,0,3,0,1,2,0,1,0,0,0,0 | U | 0,937 | g5 | 8 kiris |
| n7 | 4,0,3,0,1,1,0,1,0,0,0,1 | U | 0,932 | g5 | 4 kiris |
| n9 | 4,0,3,0,0,5,0,1,0,0,0,1 | U | 0,927 | g2 | 4 kiris |

Siniflar `design_classes.csv`. Yeni tasarimlar lifsizdir (ETABS'te lif karsiligi yok).
