# Ö1 V3 kapı tablosu — O1-X0 ()
Kaynak günlük: `F:\My Drive\MyProjects\Makale Çalışmaları\2027\SedaDoktora3\04_Results\ex1_v3\pilot_X0\console_all.txt` · eşikler EX1_V3_PLAN.md §3 (donmuş) · üretim: tools/ex1_v3_gate_table.ps1

| Kapı | Ölçüm | Eşik | Durum | Not |
|---|---|---|---|---|
| V3-FE1 | max |dT| 0.182 % (12 mod) | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-FE2 | max |d| 0.194 % | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-FE3 | max |d| 0.103 % (8 değer) | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-FE4 statik | max dM3 0.039 % (en büyük M3'ün yüzdesi) | <= 0,1 | **GEÇTİ** | yalnız M3 yüzdesi günlükte; P/V mutlak fark kN |
| V3-FE4 RS | max dM3/dV2 0.192 % | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-G | - | <= 0,1 | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-ORD | Joint check not done 0; N/A 0; ETABS ERROR (SetDiaphragm dışı) 0; 'provided to ETABS' satırı 8 | 0; 0; 0; > 0 | **GEÇTİ** | SetDiaphragm ret=1 x6: D1 yeni modelde zaten var (diag_diaph.txt), zararsız |
| V3-CD1 | ETABS D/C > 1 ve program ≤ 1: 0 satır (240 kolon×birleşim); ETABS D/C>1 toplam 0 | = 0 | **GEÇTİ** | O/S durumu (sınır aşımı) bu günlükte ayrı satır değil: ETABS PMM oranı okunur |
| V3-CD2 | program/ETABS min 0.987 max 1.470 medyan 1.109 (ETABS D/C>0,02 satır 240) | >= 0,95 (üst sınır bilgi) | **GEÇTİ** |  |
| V3-CD3 | U1: ETABS 0.268 prog 0.298 (-11.2 %) | E411_X+0.3Y: ETABS 0.246 prog 0.356 (-44.7 %) | E412_X+0.3Y: ETABS 0.185 prog 0.272 (-47.0 %) | E411_0.3X+Y: ETABS 0.253 prog 0.369 (-45.8 %) | E412_0.3X+Y: ETABS 0.198 prog 0.285 (-43.9 %) | güvensiz yön <= 5 % | **GEÇTİ** | pozitif % = ETABS kritik D/C programdan büyük |
| V3-REP D/C bandı | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.268 | rapor | **BİLGİ** | tip eşlemesi kolon adından (konum/kat) türetilir |
| V3-B1 | program/ETABS gerekli As min 1.000 max 1.048 (5 birleşim) | 0,98–1,10 | **GEÇTİ** |  |
| V3-B2 (i) | gravite U1 Av/s program/ETABS min 1.000 max 1.000 | 0,98–1,02 | **GEÇTİ** |  |
| V3-B3 | deprem birleşimleri Av/s (kapasite kesmesi) program/ETABS min 0.893; max 3.425 | >= 0,95 | **KALDI** | Av/s oranı: programın kapasite-kesmesi formülü (ETABS donatı zarfından) ↔ ETABS gereksinimi |
| V3-B1b | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-B2b | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-N | - |  | **ÖLÇÜLEMEDİ** | GATE satırı yok |
| V3-CV | program/ETABS kolon kesmesi min 1.000 medyan 3.521 max 7.247 (n=48) | >= 1,000 | **GEÇTİ** |  |
| V3-JT | program/ETABS - 1: min -2.49% max 0.00% (n=48 birleşim) | ±%5 | **GEÇTİ** |  |
| V3-SCWB | program/ETABS - 1 (güvensiz yön = +): max 2.44% min 1.98% | <= +%2 (güvensiz yön) | **KALDI** | x/y eşlemesi: ETABS ilk = program x varsayımı (günlük biçimi); marj için JOINTSUM |
| V3-DR | - |  | **ÖLÇÜLEMEDİ** |  |
| V3-Q | - |  | **ÖLÇÜLEMEDİ** |  |
