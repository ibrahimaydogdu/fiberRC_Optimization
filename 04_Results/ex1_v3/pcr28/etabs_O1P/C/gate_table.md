# V3-REP kapı tablosu: O1-P · mod C (δns kapalı; `--mode=design --nomag=1`)

Program FemRcModelFix 687cb60d… · ETABS 22 · eşikler DONMUŞ · üretim `tools/ex1_v3_gate_table.ps1` (değişmedi) · tasarım lifsiz (ETABS-LİF-KATKISIZ: lif yok). Tasarım modu: FE karşılaştırma (FE1–FE4, G, DR, Q) ve B-kapıları ÖLÇÜLEMEDİ/yok (mod `design` bunları üretmez; eski C tablosunda da aynıdır). Günlük: `C/console_design.txt`. Yalnız kapı sonucu.

| Kapı | Ölçüm | Eşik | Durum | Not |
|---|---|---|---|---|
| V3-FE1 | - | <= 0,5 | **ÖLÇÜLEMEDİ** | mod tablosu yok |
| V3-FE2 | - | <= 0,5 | **ÖLÇÜLEMEDİ** |  |
| V3-FE3 | - | <= 0,5 | **ÖLÇÜLEMEDİ** |  |
| V3-FE4 statik | - | <= 0,1 | **ÖLÇÜLEMEDİ** |  |
| V3-FE4 RS | - | <= 0,5 | **ÖLÇÜLEMEDİ** |  |
| V3-G | - | <= 0,1 | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-ORD | Joint check not done 0; N/A 0; ETABS ERROR (SetDiaphragm dışı) 0; 'provided to ETABS' satırı 8 | 0; 0; 0; > 0 | **GEÇTİ** | SetDiaphragm ret=1 x2: D1 yeni modelde zaten var (diag_diaph.txt), zararsız |
| V3-CD1 | ETABS D/C > 1 ve program ≤ 1: 0 satır (240 kolon×birleşim); ETABS D/C>1 toplam 0 | = 0 | **GEÇTİ** | O/S durumu (sınır aşımı) bu günlükte ayrı satır değil: ETABS PMM oranı okunur |
| V3-CD2 | program/ETABS min 0.988 max 1.476 medyan 1.116 (ETABS D/C>0,02 satır 240) | >= 0,95 (üst sınır bilgi) | **GEÇTİ** |  |
| V3-CD3 | U1: ETABS 0.457 prog 0.456 (+0.2 %) | E411_X+0.3Y: ETABS 0.375 prog 0.401 (-6.9 %) | E412_X+0.3Y: ETABS 0.241 prog 0.286 (-18.7 %) | E411_0.3X+Y: ETABS 0.377 prog 0.405 (-7.4 %) | E412_0.3X+Y: ETABS 0.247 prog 0.302 (-22.3 %) | güvensiz yön <= 5 % | **GEÇTİ** | pozitif % = ETABS kritik D/C programdan büyük |
| V3-REP D/C bandı | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.457 | rapor | **BİLGİ** | tip eşlemesi kolon adından (konum/kat) türetilir |
| V3-B1b | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-B2b | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-N | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-CV | program/ETABS kolon kesmesi min 1.000 medyan 2.000 max 2.748 (n=48) | >= 1,000 | **GEÇTİ** | lifli: ETABS lif katkısız; doğrulama değil |
| V3-JT | program/ETABS - 1: min -0.43% max -0.27% (n=48 birleşim) | ±%5 | **GEÇTİ** |  |
| V3-SCWB | program/ETABS - 1 (güvensiz yön = +): max 2.38% min 1.24% | <= +%2 (güvensiz yön) | **KALDI** | x/y eşlemesi: ETABS ilk = program x varsayımı (günlük biçimi); marj için JOINTSUM |
| V3-DR | - |  | **ÖLÇÜLEMEDİ** |  |
| V3-Q | - |  | **ÖLÇÜLEMEDİ** |  |
