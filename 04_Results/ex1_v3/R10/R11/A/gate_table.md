# Ö1 V3 kapı tablosu — R11 ()
Kaynak günlük: `../../../04_Results/ex1_v3/R10/R11/A/console_all.txt` · eşikler EX1_V3_PLAN.md §3 (donmuş) · üretim: tools/ex1_v3_gate_table.ps1

| Kapı | Ölçüm | Eşik | Durum | Not |
|---|---|---|---|---|
| V3-FE1 | max |dT| 0.156 % (12 mod) | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-FE2 | max |d| 0.206 % | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-FE3 | max |d| 0.126 % (8 değer) | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-FE4 statik | max dM3 0.027 % (en büyük M3'ün yüzdesi) | <= 0,1 | **GEÇTİ** | yalnız M3 yüzdesi günlükte; P/V mutlak fark kN |
| V3-FE4 RS | max dM3/dV2 0.200 % | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-G | max |d| 0.00000 % (SumFz G; SumFz Q; SumFz S) | <= 0,1 | **GEÇTİ** | BİLGİ: kütle tablosu x g ↔ FemCore TotalMass farkı 1.450 % (FemCore mesnet düğümü kütlesini dışlar; kapı ΣFz ile) |
| V3-ORD | Joint check not done 0; N/A 0; ETABS ERROR (SetDiaphragm dışı) 0; 'provided to ETABS' satırı 8 | 0; 0; 0; > 0 | **GEÇTİ** | SetDiaphragm ret=1 x6: D1 yeni modelde zaten var (diag_diaph.txt), zararsız |
| V3-CD1 | ETABS D/C > 1 ve program ≤ 1: 0 satır (240 kolon×birleşim); ETABS D/C>1 toplam 0 | = 0 | **GEÇTİ** | O/S durumu (sınır aşımı) bu günlükte ayrı satır değil: ETABS PMM oranı okunur |
| V3-CD2 | program/ETABS min 0.990 max 1.497 medyan 1.107 (ETABS D/C>0,02 satır 240) | >= 0,95 (üst sınır bilgi) | **GEÇTİ** |  |
| V3-CD3 | U1: ETABS 0.347 prog 0.346 (+0.3 %) | E411_X+0.3Y: ETABS 0.285 prog 0.352 (-23.5 %) | E412_X+0.3Y: ETABS 0.193 prog 0.262 (-35.8 %) | E411_0.3X+Y: ETABS 0.296 prog 0.374 (-26.4 %) | E412_0.3X+Y: ETABS 0.211 prog 0.283 (-34.1 %) | güvensiz yön <= 5 % | **GEÇTİ** | pozitif % = ETABS kritik D/C programdan büyük |
| V3-REP D/C bandı | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.347 | rapor | **BİLGİ** | tip eşlemesi kolon adından (konum/kat) türetilir |
| V3-B1 | program/ETABS gerekli As min 1.000 max 1.048 (5 birleşim) | 0,98–1,10 | **GEÇTİ** |  |
| V3-B2 (i) | gravite U1 Av/s program/ETABS min 0.939 max 1.000 | 0,98–1,02 | **KALDI** |  |
| V3-B3 | deprem birleşimleri Av/s (kapasite kesmesi) program/ETABS min 0.685; max 3.515 | >= 0,95 | **KALDI** | Av/s oranı: programın kapasite-kesmesi formülü (ETABS donatı zarfından) ↔ ETABS gereksinimi |
| V3-B1b | max 1.0000 (U1, Bx113); medyan 0.6633; %95 0.9999; n=68 kiriş/birleşim | <= 1 | **GEÇTİ** |  |
| V3-B2b | max 0.5558 (E411_X+0.3Y, Bx121); medyan 0.1910; %95 0.5558; n=68 kiriş/birleşim | <= 1 | **GEÇTİ** |  |
| V3-N | max 0.0000 (E411_0.3X+Y, ); medyan 0.0000; %95 0.0000; n=68 kiriş/birleşim | <= 0,02 (ihmal edilebilir; aşılırsa BULGU) | **GEÇTİ** |  |
| V3-CV | program/ETABS kolon kesmesi min 1.000 medyan 2.309 max 3.465 (n=48) | >= 1,000 | **GEÇTİ** |  |
| V3-JT | program/ETABS - 1: min -16.94% max -0.26% (n=48 birleşim) | ±%5 | **KALDI** |  |
| V3-SCWB | program/ETABS - 1 (güvensiz yön = +): max 2.46% min 1.31% | <= +%2 (güvensiz yön) | **KALDI** | x/y eşlemesi: ETABS ilk = program x varsayımı (günlük biçimi); marj için JOINTSUM |
| V3-DR | ETABS 0.002188 program 0.002189 fark -0.051 % | |fark| <= 0,5 % ve ikisi <= 0,008 | **GEÇTİ** | UYGULAMA-BAĞIMSIZ |
| V3-Q | ETABS-işlenmiş 0.04992 program 0.04991 fark 0.021 % | |fark| <= 1 % (Q <= 0,05) | **GEÇTİ** | UYGULAMA-BAĞIMSIZ |
