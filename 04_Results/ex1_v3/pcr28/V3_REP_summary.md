# V3-REP özeti: düzeltilmiş program ↔ ETABS, O1-P dışı tasarımlar (2026-11-22, Claude Code)

**Kapsam ve dil.** V3-REP (tekrarlanabilirlik/temsil) kalemi YALNIZ aşağıda koşulan tasarımlar için kapanır: O1-P2, O1-ACT1, O1-Z1, O1-L0 (A modu) ve O1-P (C modu). Bu "tüm optimumlar" veya "doğrulandı" anlamına gelmez; yalnız kapı sonuçları verilir. Eşikler EX1_V3_PLAN.md §3 (DONMUŞ), kapı betiği `03_Code_Execution/tools/ex1_v3_gate_table.ps1` değişmedi (yalnız `-ExecutionPolicy Bypass` ile çağrıldı).

## 1. Yöntem
- Araç: `03_Code_Execution/program_work/EtabsEx1_V3fix/EtabsEx1V3fix.exe`; program DLL = FemRcModelFix 687cb60d… (PCR-28a+29a; ayrı kopya, üretim/kampanya ikilisi değil). FemCore 8da9dfd2…, RcCore 14f84b75… donmuş. Her günlüğün 2. satırı `…\Release_v3fix\FemRcModelFix.dll` gösterir (5/5).
- ETABS 22, tek örnek; koşu öncesi başka ETABS/EtabsEx1V3fix süreci yoktu (tasklist). Betik: `program_work/EtabsEx1_V3fix/run_vrep.sh` (A: `--mode=all`; C: `--mode=design --nomag=1`; hepsi `--fibre=0`, fiyat 90). Zaman damgaları: `pcr28/vrep_progress.txt` (P2 19:09, ACT1 19:18, Z1 19:27, L0 19:37, O1-P C 19:40 UTC; A ≈ 9 dk, C ≈ 3,5 dk).
- Her tasarım için PROGRAM satırı (maliyet, T, Q) kayıtlı beklenen değerle (`expected_cost_T.txt`/eski günlük) aynıdır: P2 1 410 278,23; ACT1 1 456 817,10; Z1 1 432 683,02; L0 1 393 165,18; P 1 386 277,29 (T = 0 hepsi).
- Çıktı dizinleri: `pcr28/etabs_O1P2/A`, `etabs_O1ACT1/A`, `etabs_O1Z1/A`, `etabs_O1L0/A`, `etabs_O1P/C` (her birinde `gate_table.md`, `SHA256SUMS.txt`, ham günlükler).
- ESKİ tablo = Kademe 1 (donmuş DLL) `ex1_v3/O1-*/A|C/gate_table.md`. **O1-ACT1 için eski ETABS tablosu YOKTUR** (ACT1 ilk kez ETABS'te koşuldu; yan yana karşılaştırma yapılamaz, yalnız yeni tablo ve O1-P kalıbıyla karşılaştırma).

## 2. Kapı durumu matrisi (hücre = durum; ok = eski→yeni değişti)
Not: O1-P(A) sütunu `etabs_O1P/A` (önceki oturum) içindir. Hücrede ok yoksa eski ve yeni durum aynıdır; O1-ACT1'de "-→" eski tablo olmadığı içindir. O1-P(C)'de FE1–FE4/G/B1b/B2b/N/DR/Q "ÖLÇÜLEMEDİ" ve B1/B2(i)/B3 "-": `design` modu bu karşılaştırmaları üretmez (eski C tablosunda da aynı).

| Kapı | O1-P(A) | O1-P(C) | O1-P2(A) | O1-ACT1(A) | O1-Z1(A) | O1-L0(A) |
|---|---|---|---|---|---|---|
| V3-FE1 | GEÇTİ | ÖLÇÜLEMEDİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-FE2 | GEÇTİ | ÖLÇÜLEMEDİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-FE3 | GEÇTİ | ÖLÇÜLEMEDİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-FE4 statik | GEÇTİ | ÖLÇÜLEMEDİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-FE4 RS | GEÇTİ | ÖLÇÜLEMEDİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-G | GEÇTİ | ÖLÇÜLEMEDİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-ORD | GEÇTİ | GEÇTİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-CD1 | GEÇTİ | GEÇTİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-CD2 | GEÇTİ | GEÇTİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-CD3 | GEÇTİ | GEÇTİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-REP D/C bandı | BİLGİ | BİLGİ | BİLGİ | -→BİLGİ | BİLGİ | BİLGİ |
| V3-B1 | GEÇTİ | - | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-B2 (i) | GEÇTİ | - | KALDI | -→KALDI | KALDI | KALDI |
| V3-B3 | KALDI | - | KALDI | -→KALDI | KALDI | KALDI |
| V3-B1b | GEÇTİ | ÖLÇÜLEMEDİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-B2b | GEÇTİ | ÖLÇÜLEMEDİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-N | GEÇTİ | ÖLÇÜLEMEDİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-CV | GEÇTİ | GEÇTİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-JT | GEÇTİ | GEÇTİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-SCWB | KALDI | KALDI | KALDI | -→KALDI | KALDI | KALDI |
| V3-DR | GEÇTİ | ÖLÇÜLEMEDİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |
| V3-Q | GEÇTİ | ÖLÇÜLEMEDİ | GEÇTİ | -→GEÇTİ | GEÇTİ | GEÇTİ |

**Eski ↔ yeni:** hiçbir kapının durumu DEĞİŞMEDİ. P2, Z1, L0 (A) ve O1-P (C) için TÜM kapı ölçüm metinleri eski tabloyla birebir aynıdır; O1-P (A) için tek fark V3-B2b'de en kötü kirişin adıdır (By102→By112, eşit değerli bağ kırma; değer aynı). Yani bu tasarımlarda 28a/29a, ETABS↔program kapı ölçümlerini değiştirmedi (28a'nın etkisi grup gereksinimi düzeyindedir, bkz. PCR28_29a_report.md; burada ölçülmedi).

## 3. O1-P kalıbına uyum (B3 KALDI, SCWB KALDI, JT GEÇTİ)
Kalıp 5/5 koşuda (A: P2, ACT1, Z1, L0, ve P) sürdü; O1-P(C)'de B3 ölçülmediği için kalıbın yalnız SCWB ve JT ayağı gözlendi:

| Tasarım | B3 (min; max) | SCWB max / min (%) | JT min / max (%) |
|---|---|---|---|
| O1-P (A, önceki) | 0,735; 3,274 KALDI | +2,38 / +1,24 KALDI | -0,43 / -0,27 GEÇTİ |
| O1-P (C) | ölçülmedi | +2,38 / +1,24 KALDI | -0,43 / -0,27 GEÇTİ |
| O1-P2 | 0,592; 3,504 KALDI | +2,47 / +1,05 KALDI | -0,53 / 0,00 GEÇTİ |
| O1-ACT1 | 0,581; 3,353 KALDI | +2,46 / +1,21 KALDI | -0,54 / +2,75 GEÇTİ |
| O1-Z1 | 0,634; 3,287 KALDI | +2,43 / +1,34 KALDI | -0,54 / 0,00 GEÇTİ |
| O1-L0 | 0,683; 3,349 KALDI | +2,38 / +1,25 KALDI | -0,42 / -0,21 GEÇTİ |

Gözlemler (yalnız ölçüm): (i) SCWB'nin max'ı her tasarımda +%2,38…+2,47 (eşik +%2; hepsi eşiği 0,38–0,47 puan aşıyor), min'i +1,05…+1,34 (güvensiz yön, program ETABS'ten büyük); sistematik sapma gibi duruyor, nedeni bu çalışmada incelenmedi. (ii) JT ±%5 içinde; O1-ACT1'de max +%2,75 (diğerlerinden farklı, işaret pozitif), sınır içinde. (iii) B3 min 0,581–0,735 (eşik 0,95) hepsinde altında; B3 O1-P'ye özgü değil, bu 5 tasarımda hepsinde KALDI.
**Kalıba UYMAYAN ek madde:** V3-B2 (i) (gravite U1 Av/s program/ETABS, eşik 0,98–1,02) O1-P'de GEÇTİ (0,981) iken P2 (min 0,930), ACT1 (0,931), Z1 (0,940), L0 (0,939) tasarımlarında KALDI (max: P2 1,000; ACT1 1,000; Z1 0,981; L0 1,000); yani B2(i) tasarımdan tasarıma değişen bir kapıdır, O1-P'nin GEÇTİ'si temsili değildir. Z1 ve L0'ın eski tablolarında da KALDI idi (durum değişmedi).
Diğer kapılar (FE1–FE4, G, ORD, CD1–CD3, B1, B1b, B2b, N, CV, DR, Q): 4 A-modu tasarımın hepsinde GEÇTİ; CD3 ölçümleri (ETABS kritik D/C ↔ program, güvensiz yön ≤ %5 eşiği): en büyük sapmalar Z1'de E412_X+0.3Y −%33,2 ve E411_X+0.3Y −%23,8; GEÇTİ sonucu kapı betiğinin işaret kuralından gelir, burada yeniden yorumlanmadı (ayrıntı §7).

## 4. Lif etiketi
Beş tasarımın tümünde lif dozu 0'dır (P, P2, ACT1, Z1: lifsiz kampanya/vektör; L0: lifli senaryo kampanyasından gelen vektör ama tüm kiriş gruplarında `fibre=0`, `fibreKg=0,00`; koşu `--fibre=0`). Bu nedenle etiket: **ETABS-LİF-KATKISIZ (BİLGİ)**: ETABS'te lif katkısı modellenmemiştir (OAPI'de yok) ve bu koşularda lif zaten 0'dır; bu tablolar lifli bir tasarımın doğrulaması DEĞİLDİR. Dozu > 0 olan lifli bir tasarım bu V3-REP kapsamında koşulmadı (F1/F2 eski Kademe 1–2'de koşuldu).

## 5. Sınırlamalar / açık
- O1-ACT1: eski ETABS tablosu yok. C modu yalnız O1-P için koşuldu (P2/ACT1/Z1/L0 için C koşulmadı). O1-P(C)'de B3 ölçülemedi (design modu).
- B3, SCWB KALDI ve B2(i) tasarım-bağımlı KALDI durumları bu çalışmada çözülmedi; nedenleri incelenmedi (PCR-28 (b)–(d) açık maddeleri geçerli).
- Programın ETABS'e göre sapmaları yalnız bu 5 tasarım içindir; başka optimumlara genellenemez.
- Kaza kaydı: oturum sırasında `etabs_O1P/gate_table.md` (O1-P A tablosu, §2–§3 dahil) betik hatasıyla üzerine yazıldı ve önceki çıktıdan aynı içerikle yeniden yazıldı (başa not eklendi; `|`→`\|` kaçışı farkı; özgün SHA ee97c4db… artık eşleşmez; yeni SHA 3822873ce91f5f4d755018ef04e436b270fc9569a0069e5d9dd2be26f7baa4cf). Kapı verisinin kaynağı (`A/console_all.txt`, `A/gate_table_ps1_output.md`) etkilenmedi. Yeniden üretim denemesi (2026-11-22, HANDOFF 133): `ex1_v3_gate_table.ps1` (ExecutionPolicy Bypass) `A/console_all.txt` girdisinden yeniden çalıştırıldı; çıktı `A/gate_table_ps1_output.md` ile bayt düzeyinde AYNI (SHA-256 3e50c089…b979). Ancak özgün `gate_table.md` (ee97c4db…) betik çıktısı değil, betik çıktısı + elle/oturumda eklenen §1 (eski↔yeni yan yana), §2 (28a etkisi), §3 (donatı malzemesi) bileşik belgeydi; betik yalnız tek tablo üretir, bu yüzden ee97c4db… bayt düzeyinde yeniden üretilemez ve geri konamaz. Satır satır karşılaştırma: 23 kapı satırının tamamında ölçüm metni ve durum yeniden üretimle aynı (yalnız biçim farkları: `|`→`\|` kaçışı, V3-CD3 kısaltması, diakritik/ASCII, 'aynı' kısaltması, V3-B2b ESKİ sütununda By102 / YENİ'de By112 = betik çıktısıyla uyumlu). §2–§3 betikle üretilemez; kaynakları `pcr28/r_28a_29a.csv`, `r_frozen.csv`, `rebar_material_readback.txt`. Elle yazılmış dosya olduğu gibi kalır (güncel SHA 3822873c…, SHA256SUMS ile eşleşir); hiçbir kapı sonucu değişmedi.

## 6. Dosyalar
`pcr28/etabs_O1P2|O1ACT1|O1Z1|O1L0/{A,gate_table.md,SHA256SUMS.txt,x.csv}`, `pcr28/etabs_O1P/C/…` (+ `etabs_O1P/SHA256SUMS.txt` yenilendi), `pcr28/build_vrep.py`, `pcr28/vrep_progress.txt`, `program_work/EtabsEx1_V3fix/run_vrep.sh`. Ara dosyalar: `pcr28/_vrep_matrix.md`, `_vrep_tables.md` (build_vrep.py çıktısı).

## 7. Tasarım başına kapı tablosu (YENİ ölçüm; ESKİ durum ile)

### O1-P — mod A

| Kapı | ESKİ durum | YENİ durum | YENİ ölçüm |
|---|---|---|---|
| V3-FE1 | GEÇTİ | GEÇTİ | max \|dT\| 0.159 % (12 mod) |
| V3-FE2 | GEÇTİ | GEÇTİ | max \|d\| 0.165 % |
| V3-FE3 | GEÇTİ | GEÇTİ | max \|d\| 0.121 % (8 değer) |
| V3-FE4 statik | GEÇTİ | GEÇTİ | max dM3 0.007 % (en büyük M3'ün yüzdesi) |
| V3-FE4 RS | GEÇTİ | GEÇTİ | max dM3/dV2 0.156 % |
| V3-G | GEÇTİ | GEÇTİ | max \|d\| 0.00000 % (SumFz G; SumFz Q; SumFz S) |
| V3-ORD | GEÇTİ | GEÇTİ | Joint check not done 0; N/A 0; ETABS ERROR (SetDiaphragm dışı) 0; 'provided to ETABS' satırı 8 |
| V3-CD1 | GEÇTİ | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır (240 kolon×birleşim); ETABS D/C>1 toplam 0 |
| V3-CD2 | GEÇTİ | GEÇTİ | program/ETABS min 0.984 max 1.476 medyan 1.098 (ETABS D/C>0,02 satır 240) |
| V3-CD3 | GEÇTİ | GEÇTİ | U1: ETABS 0.457 prog 0.456 (+0.2 %) \| E411_X+0.3Y: ETABS 0.379 prog 0.401 (-5.8 %) \| E412_X+0.3Y: ETABS 0.24 |
| V3-REP D/C bandı | BİLGİ | BİLGİ | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.457 |
| V3-B1 | GEÇTİ | GEÇTİ | program/ETABS gerekli As min 1.000 max 1.024 (5 birleşim) |
| V3-B2 (i) | GEÇTİ | GEÇTİ | gravite U1 Av/s program/ETABS min 0.981 max 0.981 |
| V3-B3 | KALDI | KALDI | deprem birleşimleri Av/s (kapasite kesmesi) program/ETABS min 0.735; max 3.274 |
| V3-B1b | GEÇTİ | GEÇTİ | max 1.0000 (U1, Bx013); medyan 0.6511; %95 1.0000; n=68 kiriş/birleşim |
| V3-B2b | GEÇTİ | GEÇTİ | max 0.6072 (E411_X+0.3Y, By112); medyan 0.2031; %95 0.6072; n=68 kiriş/birleşim |
| V3-N | GEÇTİ | GEÇTİ | max 0.0000 (E411_0.3X+Y, ); medyan 0.0000; %95 0.0000; n=68 kiriş/birleşim |
| V3-CV | GEÇTİ | GEÇTİ | program/ETABS kolon kesmesi min 1.000 medyan 2.000 max 2.748 (n=48) |
| V3-JT | GEÇTİ | GEÇTİ | program/ETABS - 1: min -0.43% max -0.27% (n=48 birleşim) |
| V3-SCWB | KALDI | KALDI | program/ETABS - 1 (güvensiz yön = +): max 2.38% min 1.24% |
| V3-DR | GEÇTİ | GEÇTİ | ETABS 0.002461 program 0.002463 fark -0.048 % |
| V3-Q | GEÇTİ | GEÇTİ | ETABS-işlenmiş 0.04946 program 0.04945 fark 0.014 % |


### O1-P — mod C

| Kapı | ESKİ durum | YENİ durum | YENİ ölçüm |
|---|---|---|---|
| V3-FE1 | ÖLÇÜLEMEDİ | ÖLÇÜLEMEDİ | - |
| V3-FE2 | ÖLÇÜLEMEDİ | ÖLÇÜLEMEDİ | - |
| V3-FE3 | ÖLÇÜLEMEDİ | ÖLÇÜLEMEDİ | - |
| V3-FE4 statik | ÖLÇÜLEMEDİ | ÖLÇÜLEMEDİ | - |
| V3-FE4 RS | ÖLÇÜLEMEDİ | ÖLÇÜLEMEDİ | - |
| V3-G | ÖLÇÜLEMEDİ | ÖLÇÜLEMEDİ | - |
| V3-ORD | GEÇTİ | GEÇTİ | Joint check not done 0; N/A 0; ETABS ERROR (SetDiaphragm dışı) 0; 'provided to ETABS' satırı 8 |
| V3-CD1 | GEÇTİ | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır (240 kolon×birleşim); ETABS D/C>1 toplam 0 |
| V3-CD2 | GEÇTİ | GEÇTİ | program/ETABS min 0.988 max 1.476 medyan 1.116 (ETABS D/C>0,02 satır 240) |
| V3-CD3 | GEÇTİ | GEÇTİ | U1: ETABS 0.457 prog 0.456 (+0.2 %) \| E411_X+0.3Y: ETABS 0.375 prog 0.401 (-6.9 %) \| E412_X+0.3Y: ETABS 0.24 |
| V3-REP D/C bandı | BİLGİ | BİLGİ | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.457 |
| V3-B1b | ÖLÇÜLEMEDİ | ÖLÇÜLEMEDİ | - |
| V3-B2b | ÖLÇÜLEMEDİ | ÖLÇÜLEMEDİ | - |
| V3-N | ÖLÇÜLEMEDİ | ÖLÇÜLEMEDİ | - |
| V3-CV | GEÇTİ | GEÇTİ | program/ETABS kolon kesmesi min 1.000 medyan 2.000 max 2.748 (n=48) |
| V3-JT | GEÇTİ | GEÇTİ | program/ETABS - 1: min -0.43% max -0.27% (n=48 birleşim) |
| V3-SCWB | KALDI | KALDI | program/ETABS - 1 (güvensiz yön = +): max 2.38% min 1.24% |
| V3-DR | ÖLÇÜLEMEDİ | ÖLÇÜLEMEDİ | - |
| V3-Q | ÖLÇÜLEMEDİ | ÖLÇÜLEMEDİ | - |


### O1-P2 — mod A

| Kapı | ESKİ durum | YENİ durum | YENİ ölçüm |
|---|---|---|---|
| V3-FE1 | GEÇTİ | GEÇTİ | max \|dT\| 0.142 % (12 mod) |
| V3-FE2 | GEÇTİ | GEÇTİ | max \|d\| 0.177 % |
| V3-FE3 | GEÇTİ | GEÇTİ | max \|d\| 0.128 % (8 değer) |
| V3-FE4 statik | GEÇTİ | GEÇTİ | max dM3 0.025 % (en büyük M3'ün yüzdesi) |
| V3-FE4 RS | GEÇTİ | GEÇTİ | max dM3/dV2 0.188 % |
| V3-G | GEÇTİ | GEÇTİ | max \|d\| 0.00000 % (SumFz G; SumFz Q; SumFz S) |
| V3-ORD | GEÇTİ | GEÇTİ | Joint check not done 0; N/A 0; ETABS ERROR (SetDiaphragm dışı) 0; 'provided to ETABS' satırı 8 |
| V3-CD1 | GEÇTİ | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır (240 kolon×birleşim); ETABS D/C>1 toplam 0 |
| V3-CD2 | GEÇTİ | GEÇTİ | program/ETABS min 0.990 max 1.470 medyan 1.108 (ETABS D/C>0,02 satır 240) |
| V3-CD3 | GEÇTİ | GEÇTİ | U1: ETABS 0.403 prog 0.402 (+0.2 %) \| E411_X+0.3Y: ETABS 0.330 prog 0.356 (-7.9 %) \| E412_X+0.3Y: ETABS 0.21 |
| V3-REP D/C bandı | BİLGİ | BİLGİ | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.403 |
| V3-B1 | GEÇTİ | GEÇTİ | program/ETABS gerekli As min 1.000 max 1.046 (5 birleşim) |
| V3-B2 (i) | KALDI | KALDI | gravite U1 Av/s program/ETABS min 0.930 max 1.000 |
| V3-B3 | KALDI | KALDI | deprem birleşimleri Av/s (kapasite kesmesi) program/ETABS min 0.592; max 3.504 |
| V3-B1b | GEÇTİ | GEÇTİ | max 1.0000 (U1, Bx013); medyan 0.6731; %95 1.0000; n=68 kiriş/birleşim |
| V3-B2b | GEÇTİ | GEÇTİ | max 0.5126 (E411_X+0.3Y, By001); medyan 0.2478; %95 0.5126; n=68 kiriş/birleşim |
| V3-N | GEÇTİ | GEÇTİ | max 0.0000 (E411_0.3X+Y, ); medyan 0.0000; %95 0.0000; n=68 kiriş/birleşim |
| V3-CV | GEÇTİ | GEÇTİ | program/ETABS kolon kesmesi min 1.000 medyan 2.087 max 3.360 (n=48) |
| V3-JT | GEÇTİ | GEÇTİ | program/ETABS - 1: min -0.53% max 0.00% (n=48 birleşim) |
| V3-SCWB | KALDI | KALDI | program/ETABS - 1 (güvensiz yön = +): max 2.47% min 1.05% |
| V3-DR | GEÇTİ | GEÇTİ | ETABS 0.002758 program 0.002760 fark -0.047 % |
| V3-Q | GEÇTİ | GEÇTİ | ETABS-işlenmiş 0.04981 program 0.04981 fark 0.013 % |


### O1-ACT1 — mod A

| Kapı | ESKİ durum | YENİ durum | YENİ ölçüm |
|---|---|---|---|
| V3-FE1 | eski tablo yok | GEÇTİ | max \|dT\| 0.395 % (12 mod) |
| V3-FE2 | eski tablo yok | GEÇTİ | max \|d\| 0.243 % |
| V3-FE3 | eski tablo yok | GEÇTİ | max \|d\| 0.175 % (8 değer) |
| V3-FE4 statik | eski tablo yok | GEÇTİ | max dM3 0.023 % (en büyük M3'ün yüzdesi) |
| V3-FE4 RS | eski tablo yok | GEÇTİ | max dM3/dV2 0.246 % |
| V3-G | eski tablo yok | GEÇTİ | max \|d\| 0.00000 % (SumFz G; SumFz Q; SumFz S) |
| V3-ORD | eski tablo yok | GEÇTİ | Joint check not done 0; N/A 0; ETABS ERROR (SetDiaphragm dışı) 0; 'provided to ETABS' satırı 8 |
| V3-CD1 | eski tablo yok | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır (240 kolon×birleşim); ETABS D/C>1 toplam 0 |
| V3-CD2 | eski tablo yok | GEÇTİ | program/ETABS min 0.985 max 1.467 medyan 1.103 (ETABS D/C>0,02 satır 240) |
| V3-CD3 | eski tablo yok | GEÇTİ | U1: ETABS 0.531 prog 0.525 (+1.1 %) \| E411_X+0.3Y: ETABS 0.433 prog 0.457 (-5.5 %) \| E412_X+0.3Y: ETABS 0.26 |
| V3-REP D/C bandı | eski tablo yok | BİLGİ | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.531 |
| V3-B1 | eski tablo yok | GEÇTİ | program/ETABS gerekli As min 1.000 max 1.047 (5 birleşim) |
| V3-B2 (i) | eski tablo yok | KALDI | gravite U1 Av/s program/ETABS min 0.931 max 1.000 |
| V3-B3 | eski tablo yok | KALDI | deprem birleşimleri Av/s (kapasite kesmesi) program/ETABS min 0.581; max 3.353 |
| V3-B1b | eski tablo yok | GEÇTİ | max 1.0000 (U1, Bx013); medyan 0.6369; %95 1.0000; n=68 kiriş/birleşim |
| V3-B2b | eski tablo yok | GEÇTİ | max 0.6558 (E411_X+0.3Y, By112); medyan 0.3423; %95 0.6558; n=68 kiriş/birleşim |
| V3-N | eski tablo yok | GEÇTİ | max 0.0000 (E411_0.3X+Y, ); medyan 0.0000; %95 0.0000; n=68 kiriş/birleşim |
| V3-CV | eski tablo yok | GEÇTİ | program/ETABS kolon kesmesi min 1.000 medyan 2.000 max 3.537 (n=48) |
| V3-JT | eski tablo yok | GEÇTİ | program/ETABS - 1: min -0.54% max 2.75% (n=48 birleşim) |
| V3-SCWB | eski tablo yok | KALDI | program/ETABS - 1 (güvensiz yön = +): max 2.46% min 1.21% |
| V3-DR | eski tablo yok | GEÇTİ | ETABS 0.003234 program 0.003236 fark -0.057 % |
| V3-Q | eski tablo yok | GEÇTİ | ETABS-işlenmiş 0.04995 program 0.04993 fark 0.029 % |


### O1-Z1 — mod A

| Kapı | ESKİ durum | YENİ durum | YENİ ölçüm |
|---|---|---|---|
| V3-FE1 | GEÇTİ | GEÇTİ | max \|dT\| 0.163 % (12 mod) |
| V3-FE2 | GEÇTİ | GEÇTİ | max \|d\| 0.205 % |
| V3-FE3 | GEÇTİ | GEÇTİ | max \|d\| 0.141 % (8 değer) |
| V3-FE4 statik | GEÇTİ | GEÇTİ | max dM3 0.024 % (en büyük M3'ün yüzdesi) |
| V3-FE4 RS | GEÇTİ | GEÇTİ | max dM3/dV2 0.202 % |
| V3-G | GEÇTİ | GEÇTİ | max \|d\| 0.00000 % (SumFz G; SumFz Q; SumFz S) |
| V3-ORD | GEÇTİ | GEÇTİ | Joint check not done 0; N/A 0; ETABS ERROR (SetDiaphragm dışı) 0; 'provided to ETABS' satırı 8 |
| V3-CD1 | GEÇTİ | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır (240 kolon×birleşim); ETABS D/C>1 toplam 0 |
| V3-CD2 | GEÇTİ | GEÇTİ | program/ETABS min 0.996 max 1.469 medyan 1.100 (ETABS D/C>0,02 satır 240) |
| V3-CD3 | GEÇTİ | GEÇTİ | U1: ETABS 0.352 prog 0.355 (-0.9 %) \| E411_X+0.3Y: ETABS 0.290 prog 0.359 (-23.8 %) \| E412_X+0.3Y: ETABS 0.1 |
| V3-REP D/C bandı | BİLGİ | BİLGİ | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.352 |
| V3-B1 | GEÇTİ | GEÇTİ | program/ETABS gerekli As min 1.000 max 1.049 (5 birleşim) |
| V3-B2 (i) | KALDI | KALDI | gravite U1 Av/s program/ETABS min 0.940 max 0.981 |
| V3-B3 | KALDI | KALDI | deprem birleşimleri Av/s (kapasite kesmesi) program/ETABS min 0.634; max 3.287 |
| V3-B1b | GEÇTİ | GEÇTİ | max 1.0000 (U1, Bx113); medyan 0.6782; %95 1.0000; n=68 kiriş/birleşim |
| V3-B2b | GEÇTİ | GEÇTİ | max 0.6178 (E411_X+0.3Y, By102); medyan 0.2435; %95 0.6178; n=68 kiriş/birleşim |
| V3-N | GEÇTİ | GEÇTİ | max 0.0000 (E411_0.3X+Y, ); medyan 0.0000; %95 0.0000; n=68 kiriş/birleşim |
| V3-CV | GEÇTİ | GEÇTİ | program/ETABS kolon kesmesi min 1.000 medyan 2.000 max 3.117 (n=48) |
| V3-JT | GEÇTİ | GEÇTİ | program/ETABS - 1: min -0.54% max 0.00% (n=48 birleşim) |
| V3-SCWB | KALDI | KALDI | program/ETABS - 1 (güvensiz yön = +): max 2.43% min 1.34% |
| V3-DR | GEÇTİ | GEÇTİ | ETABS 0.002830 program 0.002831 fark -0.053 % |
| V3-Q | GEÇTİ | GEÇTİ | ETABS-işlenmiş 0.04790 program 0.04789 fark 0.011 % |


### O1-L0 — mod A

| Kapı | ESKİ durum | YENİ durum | YENİ ölçüm |
|---|---|---|---|
| V3-FE1 | GEÇTİ | GEÇTİ | max \|dT\| 0.193 % (12 mod) |
| V3-FE2 | GEÇTİ | GEÇTİ | max \|d\| 0.204 % |
| V3-FE3 | GEÇTİ | GEÇTİ | max \|d\| 0.146 % (8 değer) |
| V3-FE4 statik | GEÇTİ | GEÇTİ | max dM3 0.018 % (en büyük M3'ün yüzdesi) |
| V3-FE4 RS | GEÇTİ | GEÇTİ | max dM3/dV2 0.216 % |
| V3-G | GEÇTİ | GEÇTİ | max \|d\| 0.00000 % (SumFz G; SumFz Q; SumFz S) |
| V3-ORD | GEÇTİ | GEÇTİ | Joint check not done 0; N/A 0; ETABS ERROR (SetDiaphragm dışı) 0; 'provided to ETABS' satırı 8 |
| V3-CD1 | GEÇTİ | GEÇTİ | ETABS D/C > 1 ve program ≤ 1: 0 satır (240 kolon×birleşim); ETABS D/C>1 toplam 0 |
| V3-CD2 | GEÇTİ | GEÇTİ | program/ETABS min 0.982 max 1.475 medyan 1.109 (ETABS D/C>0,02 satır 240) |
| V3-CD3 | GEÇTİ | GEÇTİ | U1: ETABS 0.458 prog 0.454 (+0.9 %) \| E411_X+0.3Y: ETABS 0.375 prog 0.398 (-6.1 %) \| E412_X+0.3Y: ETABS 0.23 |
| V3-REP D/C bandı | BİLGİ | BİLGİ | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.458 |
| V3-B1 | GEÇTİ | GEÇTİ | program/ETABS gerekli As min 1.000 max 1.048 (5 birleşim) |
| V3-B2 (i) | KALDI | KALDI | gravite U1 Av/s program/ETABS min 0.939 max 1.000 |
| V3-B3 | KALDI | KALDI | deprem birleşimleri Av/s (kapasite kesmesi) program/ETABS min 0.683; max 3.349 |
| V3-B1b | GEÇTİ | GEÇTİ | max 1.0000 (U1, By103); medyan 0.6571; %95 1.0000; n=68 kiriş/birleşim |
| V3-B2b | GEÇTİ | GEÇTİ | max 0.5756 (E411_X+0.3Y, By101); medyan 0.2473; %95 0.5756; n=68 kiriş/birleşim |
| V3-N | GEÇTİ | GEÇTİ | max 0.0000 (E411_0.3X+Y, ); medyan 0.0000; %95 0.0000; n=68 kiriş/birleşim |
| V3-CV | GEÇTİ | GEÇTİ | program/ETABS kolon kesmesi min 1.000 medyan 2.000 max 2.889 (n=48) |
| V3-JT | GEÇTİ | GEÇTİ | program/ETABS - 1: min -0.42% max -0.21% (n=48 birleşim) |
| V3-SCWB | KALDI | KALDI | program/ETABS - 1 (güvensiz yön = +): max 2.38% min 1.25% |
| V3-DR | GEÇTİ | GEÇTİ | ETABS 0.002658 program 0.002660 fark -0.056 % |
| V3-Q | GEÇTİ | GEÇTİ | ETABS-işlenmiş 0.04959 program 0.04957 fark 0.031 % |

