# Ö1 kiriş kesmesi: kiriş bazlı ZeroVc ile 863 T = 0 tasarımın ETABS'siz yeniden değerlendirmesi (2026-11-22; Claude Code fork; taslak, bulgu değildir)

**Etiket:** PROGRAM (düzeltilmiş analiz kopyası `FemRcModelFix`; donmuş DLL'ler ve `program_work/{RcCore,FemCore,FemRcModel}` kaynakları değişmedi). ETABS kullanılmadı. PCR-28 taslağı IA onayı bekler; bu dosya o taslağın girdisidir, karar değildir. Ana metne giriş yok.

## 1. Değişiklik (yalnız `BeamShear.DesignGroup`, kopyada)
`03_Code_Execution/program_work/Ex1ShearFix/SHAFIX_DIFF.txt` (36 satır; orijinal `FemRcModel/BeamDesign.vb` ↔ `FemRcModelFix/BeamDesign.vb`). Eski kural: `ZeroVc` grubun **en büyük Ve'li tek kirişi** için belirlenip tüm gruba uygulanır (`BeamDesign.vb:136–144`). Yeni kural (`LegacyGroupZeroVc = False`): ACI 318M-14 18.6.5.2'ye göre **her kiriş için** `Vseis_i ≥ 0,5·Ve_i` ise o kirişte Vc = 0; grup Av/s = grup içi en büyük kiriş gereksinimi; grup ezilme kapısı G_Crush = kiriş en büyüğü. Orta bölge ve rapor edilen Ve/Vdy/Vseis/Ln hâlâ en büyük Ve'li kirişten. Lifli grupta Vc/VRdF kredisi mantığı aynı (`VcOf`; sargı bölgesinde Vc = 0 olduğunda lif katkısı da 0).
**Uygulanmayan:** 18.6.5.2'nin kiriş eksenel koşulu (Pu < Ag·f'c/20): programda kiriş eksenel kuvveti tasarıma girmez (`BeamDesign.Demands`); ETABS V3-N satırları 0,00 kN. Kapı ve eşik değiştirilmedi.
Kopya kaynak SHA'ları: `Ex1ShearFix/snapshots/ORIGINAL_SOURCE_SHA256.txt`, `FIXED_SHA256.txt`, `TOOLS_SHA256.txt`. Çalıştırıcı: `Ex1ShearFixRun` (düzeltilmiş kopya), `Ex1ShearFixRunFrozen` (aynı `Program.vb`, donmuş `FemRcModel.dll` c1a95951… ile derlenir; `#If FROZEN`).

## 2. Regresyon (a): eski kural = donmuş DLL
863 vektör için (a) donmuş DLL ile ve (b) düzeltilmiş kopyada `LegacyGroupZeroVc = True` ile değerlendirme: maliyet (R biçimi), T, ihlal listesi, grup Av/s, SConf, Ve, ezilme g'si **birebir aynı** (`cmp`; tek fark yalnız çıktıdaki NZero sütunu, donmuş tarafta yok). Donmuş DLL çıktısındaki maliyet kaynak CSV'deki maliyetle 863/863 satırda aynı (`cost_src` ↔ `cost_eval`), T_eval = 0 863/863. Bu, kopyanın (diff dışında) donmuş değerlendirici ile uyumlu olduğunu gösterir; kaynak ↔ ikili bağı için tek başına kanıt değildir.

## 3. Yeniden değerlendirme (b): kiriş bazlı kural, 863 tasarım
Dosyalar: `reeval_863.csv` (düzeltilmiş), `reeval_863_frozen_legacy.csv`, `reeval_863_fixlib_legacy.csv`, `kademe_list.csv`, `kademe_legacy.csv`, `kademe_member.csv`, `SHA256SUMS_shearfix.txt`. Her çıktı tek iş parçacığıyla bir kez yazıldı; satır sayısı 864 (başlık + 863), alan sayısı 13 (hatalı satır 0). Örneklem: `selection/all_runs.csv`'deki 964 T = 0 satır, (lif bayrağı, lif fiyatı, x) bazında tekilleştirilmiş 863 vektör (59 vektör tekrar ediyor, 101 fazladan satır); lif fiyatı satırdaki değer (90 veya 0 TL/kg).

| Ölçüt | Sonuç |
|---|---|
| Yeni kuralda T_eval > 0 olan tasarım | **0 / 863** |
| Maliyet değişimi (cost_eval ↔ cost_src) | **0 / 863** (hiçbirinde değişmedi) |
| Etriye aralığı SConf değişimi (3 452 kiriş grubu) | **0 / 3 452** |
| Sargı bölgesi Av/s gereksinimi artan grup | 2 825 / 3 452 |
| Yeni gereksinim / eski gereksinim, en büyük oran | 3,18 |
| En büyük kullanım Av/s_gereken·SConf/Av_sağlanan (sağlanan 2 kol Ø10 = 157,08 mm²) | eski kural 0,839; yeni kural 0,839 (>1 olan grup 0; > 0,8 olan 3 grup) |
| En büyük ezilme g (C1e) | eski −0,629; yeni −0,594 (< 0 uygun) |

Yöntem × lifli/lifsiz (yeni kural; tekil vektör sayısı):

| Yöntem/senaryo | Tasarım | Grup | Av/s artan grup | ≥ 1,5× artan | En büyük oran | En büyük kullanım |
|---|---|---|---|---|---|---|
| ATO lifli | 170 | 680 | 565 | 379 | 3,17 | 0,774 |
| ATO lifsiz | 146 | 584 | 477 | 301 | 3,15 | 0,793 |
| BTO lifli | 171 | 684 | 550 | 399 | 3,16 | 0,788 |
| BTO lifsiz | 155 | 620 | 503 | 344 | 3,18 | 0,790 |
| YAKO lifli | 114 | 456 | 374 | 257 | 3,18 | 0,834 |
| YAKO lifsiz | 107 | 428 | 356 | 225 | 3,15 | 0,839 |

**Okuma (PROGRAM, kapsam sınırlı):** kiriş bazlı kuralda gereksinim 3 katına kadar artıyor ama üretim etriye aralığı programın detay sınırlarıyla (d/4, 6 db, 150 mm; `sLimConf`) hep daha sıkı seçildiğinden hiçbir grupta aralık, maliyet veya uygunluk (T) değişmiyor; sağlanan Av/s gereksinimin en az 1/0,839 = 1,19 katı. Yani bu 863 tasarım **bu değerlendirici içinde** etkilenmiyor. Bu, ETABS'in kapasite kesmesi (fyt eşdeğeri 413,69 MPa, gravite kesmesi tanımı, sağlanan As'tan Mpr) farklarını kapsamaz; yalnız ZeroVc'nin grup/kiriş bazlı olması farkını ölçer. 863'ün kampanya tasarımlarının tümünü temsil ettiği (1 050 koşu dosyasının T = 0 alt kümesi) ve "uygun tasarım" tanımı programın kendi kısıtlarıdır; "optimum", "etkilenmedi" (genel) veya "güvenli" iddiası yapılmaz.

## 4. Kampanya en iyileri (Kademe 1/2; `kademe_*.csv`)
Hepsi yeni kuralda T = 0, maliyet aynı (O1-Z1 maliyeti kaynak dosyada yok; `cost_src` 0 yazıldı, `cost_eval` 1 432 683,0196 TL = `EtabsEx1_V3` ile aynı).

| Tasarım | Kaynak | Maliyet (TL) | T (yeni) | Sargı Av/s eski → yeni (Bx_S12, By_S12, Bx_S34, By_S34) |
|---|---|---|---|---|
| O1-P | phase3 bto_alldim plain_A run29 | 1 386 277,29 | 0 | 0,2334→0,6841; 0,7806→0,7806; 0,3522→0,6337; 0,3493→0,6308 |
| O1-F1 | phase3 ato_alldim fibre_A run17 | 1 444 923,78 | 0 | bkz. `kademe_member.csv` |
| O1-P2 | phase3 20k plain_A YAKO run07 | 1 410 278,23 | 0 | bkz. `kademe_member.csv` |
| O1-ABC | phase3 ato_alldim plain_ABC run01 | 1 424 611,20 | 0 | bkz. `kademe_member.csv` |
| O1-BTO1D | phase2 plain_A BTO run08 | 1 437 114,77 | 0 | bkz. `kademe_member.csv` |
| O1-F2 | phase2 fibre_A ATO run05 | 1 422 066,43 | 0 | bkz. `kademe_member.csv` |
| O1-Z1 | O1-F1 kesitleri, lif 0 | 1 432 683,02 | 0 | bkz. `kademe_member.csv` |
| O1-L0 | F2 kesitleri, lif 0 | 1 393 165,18 | 0 | bkz. `kademe_member.csv` |

O1-P'de yeni kural Av/s'yi ETABS'in raporladığı değerlere yaklaştırıyor (ETABS: Bx_S12 0,7030, By_S12 0,7948, Bx_S34 0,7124, By_S34 0,7091; program/ETABS 0,973/0,982/0,889/0,890; `followup_etabs/REPORT.md`; H1 satırı ile uyumlu). Bu yakınlık ETABS'in tanımını doğrulamaz (AÇIK).

## 5. Sınırlar ve açık işler
- Düzeltme yalnız ZeroVc kuralını kapsar. Gravite kesme tanımı, fyt eşdeğeri, Mpr için sağlanan As (ETABS) ↔ gerekli As (program) farkları, SCWB ΣMnc farkı bu çalışmada ele alınmadı.
- Lifli gruplarda Vc/VRdF kredisi mantığı değişmedi; lifli kirişte sargı bölgesinde lif katkısı 0 kuralının kaynak atfı hâlâ AÇIK.
- 18.6.5.2 eksenel koşulu uygulanmadı (yukarıda).
- Kampanyaların yeniden koşulması gerekip gerekmediği IA kararıdır; bu çıktı 863 vektör için "maliyet, T ve aralık değişmedi" sonucunu verir, tek başına kampanya yeniden koşusunu gereksiz kılmaz (aynı düzeltilmiş kuralla yapılacak bir optimizasyon aramasının farklı vektörlere gidebileceği, bu çevrimdışı yeniden değerlendirmeyle ölçülmez).
- `Ex1ShearFixRun` ETABS açmaz; `EtabsEx1_V3`/`V3b`, eşikler ve kapı betiği değişmedi. Git kullanılmadı.
