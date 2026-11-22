# Ö1 V3 kapı tablosu — O1-ABC-C (ETABS-DOĞRUDAN, δns kapalı)
Kaynak günlük: `04_Results\ex1_v3\O1-ABC\C\console_design.txt` · eşikler EX1_V3_PLAN.md §3 (donmuş) · üretim: tools/ex1_v3_gate_table.ps1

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
| V3-CD2 | program/ETABS min 0.988 max 1.515 medyan 1.115 (ETABS D/C>0,02 satır 240) | >= 0,95 (üst sınır bilgi) | **GEÇTİ** |  |
| V3-CD3 | U1: ETABS 0.379 prog 0.378 (+0.3 %) | E411_X+0.3Y: ETABS 0.312 prog 0.345 (-10.6 %) | E412_X+0.3Y: ETABS 0.204 prog 0.258 (-26.5 %) | E411_0.3X+Y: ETABS 0.316 prog 0.357 (-13.0 %) | E412_0.3X+Y: ETABS 0.214 prog 0.270 (-26.2 %) | güvensiz yön <= 5 % | **GEÇTİ** | pozitif % = ETABS kritik D/C programdan büyük |
| V3-REP D/C bandı | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.379 | rapor | **BİLGİ** | tip eşlemesi kolon adından (konum/kat) türetilir |
| V3-B1b | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-B2b | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-N | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-CV | program/ETABS kolon kesmesi min 1.000 medyan 2.212 max 3.329 (n=48) | >= 1,000 | **GEÇTİ** |  |
| V3-JT | program/ETABS - 1: min -0.55% max 0.00% (n=48 birleşim) | ±%5 | **GEÇTİ** |  |
| V3-SCWB | program/ETABS - 1 (güvensiz yön = +): max 2.39% min 1.26% | <= +%2 (güvensiz yön) | **KALDI** | x/y eşlemesi: ETABS ilk = program x varsayımı (günlük biçimi); marj için JOINTSUM |
| V3-DR | - |  | **ÖLÇÜLEMEDİ** |  |
| V3-Q | - |  | **ÖLÇÜLEMEDİ** |  |
