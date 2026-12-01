# V3-REP kapı tablosu: O1-ACT1 · mod A (δns tüm kolonlarda; `--mode=all`)

Program FemRcModelFix 687cb60d… (PCR-28a+29a; ayrı kopya, üretim ikilisi değil) · araç `program_work/EtabsEx1_V3fix/EtabsEx1V3fix.exe` · ETABS 22 · eşikler EX1_V3_PLAN.md §3 DONMUŞ · üretim `03_Code_Execution/tools/ex1_v3_gate_table.ps1` (değişmedi) · etiket ETABS-DOĞRUDAN; tasarımda lif dozu 0 → ETABS-LİF-KATKISIZ (lif katkısı yok; lifli doğrulama değil). Günlük: `A/console_all.txt`. Yalnız kapı sonucu; 'doğrulandı' ifadesi kullanılmaz.

| Kapı | Ölçüm | Eşik | Durum | Not |
|---|---|---|---|---|
| V3-FE1 | max |dT| 0.395 % (12 mod) | <= 0,5 (uyarı 0,3) | **GEÇTİ** | UYARI |
| V3-FE2 | max |d| 0.243 % | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-FE3 | max |d| 0.175 % (8 değer) | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-FE4 statik | max dM3 0.023 % (en büyük M3'ün yüzdesi) | <= 0,1 | **GEÇTİ** | yalnız M3 yüzdesi günlükte; P/V mutlak fark kN |
| V3-FE4 RS | max dM3/dV2 0.246 % | <= 0,5 (uyarı 0,3) | **GEÇTİ** |  |
| V3-G | max |d| 0.00000 % (SumFz G; SumFz Q; SumFz S) | <= 0,1 | **GEÇTİ** | BİLGİ: kütle tablosu x g ↔ FemCore TotalMass farkı 1.440 % (FemCore mesnet düğümü kütlesini dışlar; kapı ΣFz ile) |
| V3-ORD | Joint check not done 0; N/A 0; ETABS ERROR (SetDiaphragm dışı) 0; 'provided to ETABS' satırı 8 | 0; 0; 0; > 0 | **GEÇTİ** | SetDiaphragm ret=1 x6: D1 yeni modelde zaten var (diag_diaph.txt), zararsız |
| V3-CD1 | ETABS D/C > 1 ve program ≤ 1: 0 satır (240 kolon×birleşim); ETABS D/C>1 toplam 0 | = 0 | **GEÇTİ** | O/S durumu (sınır aşımı) bu günlükte ayrı satır değil: ETABS PMM oranı okunur |
| V3-CD2 | program/ETABS min 0.985 max 1.467 medyan 1.103 (ETABS D/C>0,02 satır 240) | >= 0,95 (üst sınır bilgi) | **GEÇTİ** |  |
| V3-CD3 | U1: ETABS 0.531 prog 0.525 (+1.1 %) | E411_X+0.3Y: ETABS 0.433 prog 0.457 (-5.5 %) | E412_X+0.3Y: ETABS 0.262 prog 0.285 (-8.8 %) | E411_0.3X+Y: ETABS 0.441 prog 0.471 (-6.8 %) | E412_0.3X+Y: ETABS 0.271 prog 0.302 (-11.4 %) | güvensiz yön <= 5 % | **GEÇTİ** | pozitif % = ETABS kritik D/C programdan büyük |
| V3-REP D/C bandı | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.531 | rapor | **BİLGİ** | tip eşlemesi kolon adından (konum/kat) türetilir |
| V3-B1 | program/ETABS gerekli As min 1.000 max 1.047 (5 birleşim) | 0,98–1,10 | **GEÇTİ** |  |
| V3-B2 (i) | gravite U1 Av/s program/ETABS min 0.931 max 1.000 | 0,98–1,02 | **KALDI** |  |
| V3-B3 | deprem birleşimleri Av/s (kapasite kesmesi) program/ETABS min 0.581; max 3.353 | >= 0,95 | **KALDI** | Av/s oranı: programın kapasite-kesmesi formülü (ETABS donatı zarfından) ↔ ETABS gereksinimi |
| V3-B1b | max 1.0000 (U1, Bx013); medyan 0.6369; %95 1.0000; n=68 kiriş/birleşim | <= 1 | **GEÇTİ** | ETABS-DOĞRUDAN (lifsiz) |
| V3-B2b | max 0.6558 (E411_X+0.3Y, By112); medyan 0.3423; %95 0.6558; n=68 kiriş/birleşim | <= 1 | **GEÇTİ** | ETABS-DOĞRUDAN (lifsiz) |
| V3-N | max 0.0000 (E411_0.3X+Y, ); medyan 0.0000; %95 0.0000; n=68 kiriş/birleşim | <= 0,02 (ihmal edilebilir; aşılırsa BULGU) | **GEÇTİ** | ETABS-DOĞRUDAN (lifsiz) |
| V3-CV | program/ETABS kolon kesmesi min 1.000 medyan 2.000 max 3.537 (n=48) | >= 1,000 | **GEÇTİ** | lifli: ETABS lif katkısız; doğrulama değil |
| V3-JT | program/ETABS - 1: min -0.54% max 2.75% (n=48 birleşim) | ±%5 | **GEÇTİ** |  |
| V3-SCWB | program/ETABS - 1 (güvensiz yön = +): max 2.46% min 1.21% | <= +%2 (güvensiz yön) | **KALDI** | x/y eşlemesi: ETABS ilk = program x varsayımı (günlük biçimi); marj için JOINTSUM |
| V3-DR | ETABS 0.003234 program 0.003236 fark -0.057 % | |fark| <= 0,5 % ve ikisi <= 0,008 | **GEÇTİ** | UYGULAMA-BAĞIMSIZ |
| V3-Q | ETABS-işlenmiş 0.04995 program 0.04993 fark 0.029 % | |fark| <= 1 % (Q <= 0,05) | **GEÇTİ** | UYGULAMA-BAĞIMSIZ |
