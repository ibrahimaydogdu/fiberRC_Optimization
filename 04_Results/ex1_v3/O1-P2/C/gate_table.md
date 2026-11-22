# Ö1 V3 kapı tablosu — O1-P2-C (ETABS-DOĞRUDAN, δns kapalı)
Kaynak günlük: `F:\My Drive\MyProjects\Makale Çalışmaları\2027\SedaDoktora3\04_Results\ex1_v3\O1-P2\C\console_design.txt` · eşikler EX1_V3_PLAN.md §3 (donmuş) · üretim: tools/ex1_v3_gate_table.ps1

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
| V3-CD2 | program/ETABS min 0.990 max 1.470 medyan 1.123 (ETABS D/C>0,02 satır 240) | >= 0,95 (üst sınır bilgi) | **GEÇTİ** |  |
| V3-CD3 | U1: ETABS 0.403 prog 0.402 (+0.2 %) | E411_X+0.3Y: ETABS 0.327 prog 0.356 (-8.9 %) | E412_X+0.3Y: ETABS 0.215 prog 0.263 (-22.3 %) | E411_0.3X+Y: ETABS 0.341 prog 0.382 (-12.0 %) | E412_0.3X+Y: ETABS 0.240 prog 0.281 (-17.1 %) | güvensiz yön <= 5 % | **GEÇTİ** | pozitif % = ETABS kritik D/C programdan büyük |
| V3-REP D/C bandı | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.403 | rapor | **BİLGİ** | tip eşlemesi kolon adından (konum/kat) türetilir |
| V3-B1b | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-B2b | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-N | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-CV | program/ETABS kolon kesmesi min 1.000 medyan 2.087 max 3.360 (n=48) | >= 1,000 | **GEÇTİ** |  |
| V3-JT | program/ETABS - 1: min -0.53% max 0.00% (n=48 birleşim) | ±%5 | **GEÇTİ** |  |
| V3-SCWB | program/ETABS - 1 (güvensiz yön = +): max 2.47% min 1.05% | <= +%2 (güvensiz yön) | **KALDI** | x/y eşlemesi: ETABS ilk = program x varsayımı (günlük biçimi); marj için JOINTSUM |
| V3-DR | - |  | **ÖLÇÜLEMEDİ** |  |
| V3-Q | - |  | **ÖLÇÜLEMEDİ** |  |
