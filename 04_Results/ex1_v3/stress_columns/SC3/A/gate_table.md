# Ö1 V3 kapı tablosu — SC3 ()
Kaynak günlük: `../../../04_Results/ex1_v3/stress_columns/SC3/A/console_all.txt` · eşikler EX1_V3_PLAN.md §3 (donmuş) · üretim: tools/ex1_v3_gate_table.ps1

| Kapı | Ölçüm | Eşik | Durum | Not |
|---|---|---|---|---|
| V3-FE1 | max |dT| 0.061 % (12 mod) | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-FE2 | max |d| 0.067 % | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-FE3 | max |d| 0.061 % (8 değer) | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-FE4 statik | max dM3 0.006 % (en büyük M3'ün yüzdesi) | <= 0,1 | **GEÇTİ** | yalnız M3 yüzdesi günlükte; P/V mutlak fark kN |
| V3-FE4 RS | max dM3/dV2 0.065 % | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-G | max |d| 0.00000 % (SumFz G; SumFz Q; SumFz S) | <= 0,1 | **GEÇTİ** | BİLGİ: kütle tablosu x g ↔ FemCore TotalMass farkı 0.557 % (FemCore mesnet düğümü kütlesini dışlar; kapı ΣFz ile) |
| V3-ORD | Joint check not done 0; N/A 0; ETABS ERROR (SetDiaphragm dışı) 0; 'provided to ETABS' satırı 8 | 0; 0; 0; > 0 | **GEÇTİ** | SetDiaphragm ret=1 x6: D1 yeni modelde zaten var (diag_diaph.txt), zararsız |
| V3-CD1 | ETABS D/C > 1 ve program ≤ 1: 0 satır (240 kolon×birleşim); ETABS D/C>1 toplam 2 | = 0 | **GEÇTİ** | O/S durumu (sınır aşımı) bu günlükte ayrı satır değil: ETABS PMM oranı okunur |
| V3-CD2 | program/ETABS min 0.980 max 1.173 medyan 1.114 (ETABS D/C>0,02 satır 240) | >= 0,95 (üst sınır bilgi) | **GEÇTİ** |  |
| V3-CD3 | U1: ETABS 1.054 prog 1.053 (+0.1 %) | E411_X+0.3Y: ETABS 0.899 prog 1.009 (-12.2 %) | E412_X+0.3Y: ETABS 0.555 prog 0.622 (-12.1 %) | E411_0.3X+Y: ETABS 0.898 prog 1.012 (-12.7 %) | E412_0.3X+Y: ETABS 0.574 prog 0.645 (-12.4 %) | güvensiz yön <= 5 % | **GEÇTİ** | pozitif % = ETABS kritik D/C programdan büyük |
| V3-REP D/C bandı | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 2; 0,8–1,2: 3; ETABS maks D/C: 1.054 | rapor | **BİLGİ** | tip eşlemesi kolon adından (konum/kat) türetilir |
| V3-B1 | program/ETABS gerekli As min 0.932 max 1.024 (5 birleşim) | 0,98–1,10 | **KALDI** |  |
| V3-B2 (i) | gravite U1 Av/s program/ETABS min 0.981 max 0.981 | 0,98–1,02 | **GEÇTİ** |  |
| V3-B3 | deprem birleşimleri Av/s (kapasite kesmesi) program/ETABS min 0.696; max 3.235 | >= 0,95 | **KALDI** | Av/s oranı: programın kapasite-kesmesi formülü (ETABS donatı zarfından) ↔ ETABS gereksinimi |
| V3-B1b | max 1.0000 (U1, Bx113); medyan 0.6436; %95 1.0000; n=68 kiriş/birleşim | <= 1 | **GEÇTİ** |  |
| V3-B2b | max 0.5589 (E411_X+0.3Y, By011); medyan 0.1818; %95 0.5589; n=68 kiriş/birleşim | <= 1 | **GEÇTİ** |  |
| V3-N | max 0.0000 (E411_0.3X+Y, ); medyan 0.0000; %95 0.0000; n=68 kiriş/birleşim | <= 0,02 (ihmal edilebilir; aşılırsa BULGU) | **GEÇTİ** |  |
| V3-CV | program/ETABS kolon kesmesi min 1.000 medyan 1.299 max 2.000 (n=48) | >= 1,000 | **GEÇTİ** |  |
| V3-JT | program/ETABS - 1: min -10.42% max 3.84% (n=48 birleşim) | ±%5 | **KALDI** |  |
| V3-SCWB | program/ETABS - 1 (güvensiz yön = +): max 1.80% min -13.15% | <= +%2 (güvensiz yön) | **GEÇTİ** | x/y eşlemesi: ETABS ilk = program x varsayımı (günlük biçimi); marj için JOINTSUM |
| V3-DR | ETABS 0.003196 program 0.003198 fark -0.061 % | |fark| <= 0,5 % ve ikisi <= 0,008 | **GEÇTİ** | UYGULAMA-BAĞIMSIZ |
| V3-Q | ETABS-işlenmiş 0.13428 program 0.13427 fark 0.007 % | |fark| <= 1 % (Q <= 0,05) | **KALDI** | UYGULAMA-BAĞIMSIZ |
