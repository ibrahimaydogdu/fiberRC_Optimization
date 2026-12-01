# PCR-28 (28a) + PCR-29a sonrası O1-P ETABS kapı tablosu (yan yana)

Tarih 2026-11-22 · Claude Code (fork) · Tasarım O1-P (vektör `x.csv`, SHA-256 6fb7bdd0…02e338 = eski O1-P vektörü; lifsiz; maliyet 1 386 277,2947 TL, T = 0) · mod `all` (A: δns tüm kolonlarda) · ETABS 22 · eşikler EX1_V3_PLAN.md §3 DONMUŞ, değişmedi · kapı betiği `tools/ex1_v3_gate_table.ps1` değişmedi. Etiketler: PROGRAM = FemRcModelFix 687cb60d… (28a+29a, ayrı kopya; üretim/kampanya ikilisi değil), ETABS-DOĞRUDAN = ETABS çıktısı, ETABS-LİF-KATKISIZ = yok (lifsiz tasarım). 'JT doğrulandı' / 'B3 doğrulandı' ifadesi KULLANILMAZ; yalnız kapı sonucu.

> NOT (2026-11-22, V3-REP oturumu): Bu dosya V3-REP betiğiyle yanlışlıkla üzerine yazıldı ve aynı oturumda, önceki çıktıdan (konuşma kaydı) yeniden yazıldı. İçerik aynıdır ancak bayt düzeyinde özgün dosya DEĞİLDİR; `SHA256SUMS.txt` içindeki özgün hash (ee97c4db…) artık eşleşmez, güncel hash `SHA256SUMS.txt` ve `V3_REP_summary.md` §6'dadır. Kapı satırlarının doğrulanabilir kaynağı değişmeden `A/console_all.txt` ve `A/gate_table_ps1_output.md`'dir.

Araç: `program_work/EtabsEx1_V3fix/` = `EtabsEx1_V3` kaynakları (5 dosya, değişmeden kopya) + yalnız FemRcModel yerine FemRcModelFix.dll referansı (RootNamespace/kod aynı); FemCore 8da9dfd2…, RcCore 14f84b75… donmuş. Konsol ilk satır: `FemRcModel.dll …\EtabsEx1_V3fixin\Release_v3fix\FemRcModelFix.dll`.

## 1. Kapı tablosu, eski ↔ yeni (donmuş eşikler)

| Kapı | Eşik | ESKİ ölçüm (donmuş DLL, Kademe 1) | YENİ ölçüm (28a+29a) | Durum eski → yeni |
|---|---|---|---|---|
| V3-FE1 | <= 0,5 (uyarı 0,3) | max \|dT\| 0.159 % (12 mod) | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-FE2 | <= 0,5 (uyarı 0,3) | max \|d\| 0.165 % | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-FE3 | <= 0,5 (uyarı 0,3) | max \|d\| 0.121 % (8 değer) | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-FE4 statik | <= 0,1 | max dM3 0.007 % (en büyük M3'ün yüzdesi) | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-FE4 RS | <= 0,5 (uyarı 0,3) | max dM3/dV2 0.156 % | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-G | <= 0,1 | max \|d\| 0.00000 % (SumFz G; SumFz Q; SumFz S) | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-ORD | 0; 0; 0; > 0 | Joint check not done 0; N/A 0; ETABS ERROR (SetDiaphragm dışı) 0; 'provided to ETABS' satırı 8 | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-CD1 | = 0 | ETABS D/C > 1 ve program ≤ 1: 0 satır (240 kolon×birleşim); ETABS D/C>1 toplam 0 | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-CD2 | >= 0,95 (üst sınır bilgi) | program/ETABS min 0.984 max 1.476 medyan 1.098 (ETABS D/C>0,02 satır 240) | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-CD3 | güvensiz yön <= %5 | U1 +0,2 %; E411_X+0.3Y -5,8 %; E412_X+0.3Y -16,3 %; E411_0.3X+Y -6,0 %; E412_0.3X+Y -19,8 % (ETABS kritik D/C ↔ program) | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-REP D/C bandı | rapor | bağımsız (kolon tipi × birleşim) satır: 30; ETABS maks D/C 0,8–1,0: 0; 0,8–1,2: 0; ETABS maks D/C: 0.457 | aynı | **BİLGİ** → **BİLGİ** |
| V3-B1 | 0,98–1,10 | program/ETABS gerekli As min 1.000 max 1.024 (5 birleşim) | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-B2 (i) | 0,98–1,02 | gravite U1 Av/s program/ETABS min 0.981 max 0.981 | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-B3 | >= 0,95 | deprem birleşimleri Av/s (kapasite kesmesi) program/ETABS min 0.735; max 3.274 | aynı | **KALDI** → **KALDI** |
| V3-B1b | <= 1 | max 1.0000 (U1, Bx013); medyan 0.6511; %95 1.0000; n=68 kiriş/birleşim | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-B2b | <= 1 | max 0.6072 (E411_X+0.3Y, By102); medyan 0.2031; %95 0.6072; n=68 kiriş/birleşim | max 0.6072 (E411_X+0.3Y, By112); medyan 0.2031; %95 0.6072; n=68 kiriş/birleşim | **GEÇTİ** → **GEÇTİ** |
| V3-N | <= 0,02 (ihmal edilebilir; aşılırsa BULGU) | max 0.0000 (E411_0.3X+Y, ); medyan 0.0000; %95 0.0000; n=68 kiriş/birleşim | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-CV | >= 1,000 | program/ETABS kolon kesmesi min 1.000 medyan 2.000 max 2.748 (n=48) | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-JT | ±%5 | program/ETABS - 1: min -0.43% max -0.27% (n=48 birleşim) | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-SCWB | <= +%2 (güvensiz yön) | program/ETABS - 1 (güvensiz yön = +): max 2.38% min 1.24% | aynı | **KALDI** → **KALDI** |
| V3-DR | \|fark\| <= 0,5 % ve ikisi <= 0,008 | ETABS 0.002461 program 0.002463 fark -0.048 % | aynı | **GEÇTİ** → **GEÇTİ** |
| V3-Q | \|fark\| <= 1 % (Q <= 0,05) | ETABS-işlenmiş 0.04946 program 0.04945 fark 0.014 % | aynı | **GEÇTİ** → **GEÇTİ** |

Ölçüm metni FARKLI olan kapı: V3-B2b. Fark yalnız en kötü kirişin adında (By102 → By112, eşit değerli kirişler arası bağ kırma sırası); sayısal değer aynıdır. **Hiçbir kapının durumu değişmedi:** V3-B3 KALDI (min 0,735), V3-SCWB KALDI (+%2,38), V3-JT GEÇTİ (−%0,43…−%0,27), diğerleri GEÇTİ/BİLGİ.

**Neden B3/JT satırları değişmedi (kaynak okumasıyla, ÇIKARIM):** (i) V3-B3 araç tarafında programın kapasite-kesmesi Av/s'si `DesignBeam.vb` içinde kiriş-kiriş (ETABS gerekli As'ten Mpr, Vc = 0) ayrı hesaplanır; `BeamShear.DesignGroup`'taki 28a değişikliğinden (grup gereksinimi) etkilenmez. (ii) V3-JT'de program tarafı DLL'deki `JointShear.Check`tir (Design.vb:354), yani 29a bu yolu değiştirir; ancak O1-P'de 29a hiçbir birleşimin oranını değiştirmedi (çevrimdışı `jt_max_ratio` donmuş / 29a / 28a+29a = 0,73598, üçü de aynı; 863 tasarımın yalnız 37'sinde oran değişmişti, O1-P bunlar arasında değil), bu yüzden ETABS karşılaştırması da aynı. Yani bu tablo O1-P için 28a/29a'ya DUYARSIZ çıktı (JT: kod yolu duyarlı, O1-P'de etki yok; B3: kod yolu duyarsız); 28a'nın gerçek etkisi §2'dedir.

## 2. 28a etkisi: grup başına programın gerekli sargı bölgesi Av/s'si ↔ ETABS gerekli Av/s (O1-P)

Birim mm²/mm. PROGRAM = `Ex1ShearFixRun` (donmuş DLL: `pcr28/r_frozen.csv` satır 807; düzeltilmiş: `pcr28/r_28a_29a.csv` satır 807; aynı tasarım, maliyet 1386277,29). ETABS-DOĞRUDAN = bu koşunun `GATE-B` satırlarındaki `VreqETABS`, deprem birleşimleri (E411/E412, iki yön) ve grubun tüm kirişleri üzerinden en büyük (ETABS özeti istasyon maksimumudur; x = d / düğüm istasyonu ayrılamaz). Oran = program gerekli / ETABS gerekli (< 1: program ETABS'in altında).

| Grup | ETABS maks Av/s (birleşim, kiriş) | Program ESKİ (donmuş) | Program YENİ (28a) | Oran ESKİ | Oran YENİ | ETABS'in altında (YENİ) |
|---|---|---|---|---|---|---|
| Bx_S12 | 0.70296 (E411_X+0.3Y, Bx001) | 0.2334 | 0.6841 | 0.332 | 0.973 | %2.7 |
| By_S12 | 0.79483 (E411_X+0.3Y, By102) | 0.7806 | 0.7806 | 0.982 | 0.982 | %1.8 |
| Bx_S34 | 0.71237 (E412_X+0.3Y, Bx013) | 0.3522 | 0.6337 | 0.494 | 0.890 | %11.0 |
| By_S34 | 0.70912 (E412_X+0.3Y, By103) | 0.3493 | 0.6308 | 0.493 | 0.890 | %11.0 |

Düzeltmeden sonra program gereksinimi ETABS'in **%1,8–11,0 altında** kalır (oranlar 0,973 / 0,982 / 0,889 / 0,890); eski kuralda 0,332 / 0,982 / 0,494 / 0,493 idi (grup-zarf ZeroVc yanlış sınıflaması). Eşik 0,95 (V3-B3 ölçütü) bu grup-gereksinim oranına UYGULANMADI (kapı tanımı kiriş bazlı §1 satırıdır); oran bilgi olarak verilir: 2 grup (Bx_S34, By_S34) 0,95'in altındadır. Kalan fark nedeni AÇIK (PCR-28 (b)-(d): ETABS gravite kesmesi tanımı, fyt eşdeğeri 413,69 MPa, Mpr için sağlanan As ↔ ETABS gerekli As); doğrulanmadı. Sağlanan etriye (2 kol Ø10, s = 120 / 85 mm → 1,309 / 1,848 mm²/mm) her grupta hem programın hem ETABS'in gereksiniminin üstündedir (V3-B2b max 0,6072).

## 3. Donatı malzemesi OAPI okuması (ETABS-DOĞRUDAN; hakem önerisi)

Ham: `rebar_material_readback.txt`; araç `program_work/EtabsRebarMat/` (kopyalanmış `ex1_v2c_cracked.EDB`, bu koşunun kayıtlı modeli; ayrı bir ETABS oturumunda `PropMaterial.GetORebar_1`; aynı oturum değil, çünkü koşucu kapanmıştı).

| Malzeme (OAPI) | Fy (MPa) | Fu (MPa) | eFy (MPa) | eFu (MPa) | Kullanım |
|---|---|---|---|---|---|
| R420 | 420,000 | 500,000 | 462,000 | 550,000 | kiriş boyuna VE etriye (`GetRebarBeam`: longMat = confMat = R420, 4 kiriş grubu) |
| A615Gr60 | 413,685 | 620,528 | 455,054 | 682,581 | ETABS varsayılan; kolon özellikleri (`CCorner/CEdge/CInter`: A615Gr60) |

**Bulgu (ETABS-DOĞRUDAN):** modeldeki kiriş etriye malzemesi 420 MPa'dır; 413,69 MPa (= 60 ksi = 413,685) yalnız ETABS'in varsayılan A615Gr60 malzemesidir. Yani önceki 'fyt eşdeğeri 413,69 MPa' bulgusu (136/136 satır, 0,9995–0,9999) model malzemesi R420'den KAYNAKLANMIYOR; ETABS kesme tasarımı etriye akma dayanımını tanımlanan R420'den değil, A615Gr60 değeri 413,685 ile aynı bir değerden alıyor gibi görünür (ÇIKARIM, tek parametreli uyum + bu okuma; ETABS'in hangi tasarım tercihinden okuduğu OAPI'den okunamadı: `ACI318_14.GetPreference` 1–18 yalnız sayısal tercihleri verir, malzeme adı/akma dayanımı içermez). 'ETABS 60 ksi kullanıyor' ifadesi YAZILMAZ; yazılabilen: 'ETABS kiriş kesme çıktısı, model malzemesi 420 MPa iken, 413,69 MPa ile yeniden üretilir; model malzemesi 420 MPa olarak okundu'. Not: kayıtlı model tasarımdan önce kaydedilir; tasarım kodu o dosyada 'ACI 318-19' okundu, koşucu tasarım için `SetCode("ACI 318-14")` çağırır (Design.vb:139), bu okuma tasarım sırasındaki kodu YANSITMAZ.
