# Ö1 V3 kapı tablosu — O1-BTO1D-C (ETABS-DOĞRUDAN, δns kapalı)
Kaynak günlük: `04_Results\ex1_v3\O1-BTO1D\C\console_design.txt` · eşikler EX1_V3_PLAN.md §3 (donmuş) · üretim: tools/ex1_v3_gate_table.ps1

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
| V3-CD2 | program/ETABS min 0.991 max 1.492 medyan 1.129 (ETABS D/C>0,02 satır 240) | >= 0,95 (üst sınır bilgi) | **GEÇTİ** |  |
| V3-CD3 | U1: ETABS 0.464 prog 0.463 (+0.2 %) | E411_X+0.3Y: ETABS 0.379 prog 0.409 (-7.9 %) | E412_X+0.3Y: ETABS 0.236 prog 0.278 (-17.8 %) | E411_0.3X+Y: ETABS 0.381 prog 0.414 (-8.7 %) | E412_0.3X+Y: ETABS 0.248 prog 0.280 (-12.9 %) | güvensiz yön <= 5 % | **GEÇTİ** | pozitif % = ETABS kritik D/C programdan büyük |
| V3-REP D/C bandı | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.464 | rapor | **BİLGİ** | tip eşlemesi kolon adından (konum/kat) türetilir |
| V3-B1b | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-B2b | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-N | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-CV | program/ETABS kolon kesmesi min 1.000 medyan 2.033 max 3.153 (n=48) | >= 1,000 | **GEÇTİ** |  |
| V3-JT | program/ETABS - 1: min -0.53% max -0.21% (n=48 birleşim) | ±%5 | **GEÇTİ** |  |
| V3-SCWB | program/ETABS - 1 (güvensiz yön = +): max 2.54% min 1.40% | <= +%2 (güvensiz yön) | **KALDI** | x/y eşlemesi: ETABS ilk = program x varsayımı (günlük biçimi); marj için JOINTSUM |
| V3-DR | - |  | **ÖLÇÜLEMEDİ** |  |
| V3-Q | - |  | **ÖLÇÜLEMEDİ** |  |
