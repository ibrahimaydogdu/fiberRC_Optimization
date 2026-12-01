# Ö3 V2d raporu: PCR-Ö3-T1 DLL'si, GATES_V4, P00/P75 kimlik kapıları (2026-11-23)

**Etiket:** İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. Dayanak: `06_Review_Audit/REVIEW_LOG/Review_Round_Ex3_V2c_ic.md` ve `_dis.md` ortak tavsiyeleri. **Bu tur ETABS-EŞLEMELİ kimlik/uygulama testidir; "bağımsız doğrulama" DEĞİLDİR; "doğrulandı" denmez; hiçbir sayı makale bulgusu değildir.** Geçmeyen kapı KALDI yazıldı; eşik oynatılmadı. Etiketler: ETABS-DOĞRUDAN, PROGRAM, ÇIKARIM, BİLİNMİYOR.

## 0. Araç, kapı ve ETABS kaydı (üçlü SHA günlüğü)

| Öğe | SHA-256 / sürüm |
|---|---|
| **Kod:** `Ex3Model.dll` (J + T1; kaynak `program_work/Ex3ModelT`) | `8ddbb86216b210d6129d5bef18ce81b9fa97f0b6febc70656de1df42dc52dfd9` |
| J DLL (korundu; regresyon referansı) | `fea9969f95f2fca09a5a27ebd4b9f1c900d76a452b2345be2351d73b84187e41` |
| Eski DLL (korundu) | `0379101b7c167f3b3273fb51111a9167cc6b15f58441994490c99c94ec2a8bd6` |
| `EtabsEx3De.exe` (koşu aracı; `Dc2.vb`'de T1 sütunları, `Program.vb`'de `x:` tasarım ve SHA günlüğü; V2b/V2c araçları DEĞİŞMEDİ) | `5ad033cf…cc542c` (günlükte tam) |
| **Kapı dosyası:** `GATES_V4.md` (koşudan ÖNCE yazıldı, SHA koşu günlüklerinde `GATES SHA-256`) | `72ebb1e483a5afa9335bf7046c5abf7d51f2df1f09024b826016bf96ac32a82a`, 9 430 bayt |
| **ETABS:** `ETABS.exe` 22.6.0.4035; `ETABSv1.dll` 2.8.0.0 | `e672b6a1d375c5053dc840f73cd0894bcd1ead48e8bbe541225353aef51ebe3a`; `1c7ade5ffef67267265c4f582e4698137761fb9c3094cec2d3c60b97302d1e63` |
| Tasarım x vektörleri (SHA-256 günlükte) | `SELECTED_DESIGNS.md`, `design_classes.csv` |

Her koşu günlüğü (`etabs/<tasarım>_<P00|P75>/console_dc_*.txt` ve `stdout.txt`) bu üçlüyü ve PatLLF argümanını koşu başında yazar. Harici zaman damgası yok (commit Gemini'de; Claude git'e yazmaz). Donmuş FemCore/RcCore/FemRcModel/Ex2Model, V2a/V2b/V2c ham sonuçları, `GATES_FROZEN.md`, `GATES_V3.md`, Ex3Model/Ex3ModelJ kaynakları DEĞİŞMEDİ.

## 1. Kayıt kapanışı (görev madde 1)

`104234048fc5…`: **KAPATILDI: kaynak belirlenemedi, hiçbir hesaba bağlanamaz, kullanılmaz** (silinmedi; "aktarma hatası" varsayılmadı; IA yanıtı olgu kanıtı sayılmadı). Kayıt `GATES_V4.md` §1'e ve `EX3_SPEC.md` §21'e yazıldı. `GATES_V3.md` ve `GATES_FROZEN.md` baytları DEĞİŞTİRİLMEDİ (görev metninde "GATES_V3 DEĞİŞMEZ" ve "GATES_V3/EX3_SPEC'te kapat" çelişir: kapanış yeni dosyada ve EX3_SPEC'te yapıldı; GATES_V3 §1'deki AÇIK satırı tarihsel kayıt olarak kalır, GATES_V4 onu kapatır).

## 2. PCR-Ö3-T1 (görev madde 3): kod, ACI maddeleri, doğrulama durumu

Kod: `program_work/Ex3ModelT` (Ex3ModelJ kopyası + `Ex3Torsion.vb` içinde `BeamTorsion`; `Design3D.vb` bağlantıları: `BeamResult3D.Torsion/AlHalf`, `DesignFace(…, alHalf)`, kesmede (Av + 2At)/s, ph/8 aralığı, birleşik kesit sınırı `g4`'e). **Tek DLL = J + T1.** Tu azaltması YOK; eşik-kısıtı YOK; lifin burulma katkısı 0 (lifli kirişler dahil).

| Madde (ACI 318M-14; `Evidence/DesignGuides/ACI 318M_14.pdf`, SHA-256 `d2b49f8827a32fa5979a566ee3d5428d607966cb32c22b264972f152916d037d`, 8 906 558 bayt) | PDF s. | Alıntı (≤ 25 kelime) | Durum |
|---|---|---|---|
| 22.7.4.1, Tablo 22.7.4.1(a): Tth = 0,083λ√f'c Acp²/pcp | 376 | "Threshold torsion Tth shall be calculated in accordance with Table 22.7.4.1(a) for solid cross sections" | DOĞRULANDI (satır (c) eksenel terim programda YOK: bilinen fark) |
| 22.7.6.1: Tn = 2 Ao At fyt cotθ/s ve 2 Ao Al fy cotθ/ph | 377 | "Tn shall be the lesser of (a) and (b)" | DOĞRULANDI |
| 22.7.6.1.1: Ao = 0,85 Aoh | 377 | "it shall be permitted to take Ao equal to 0.85Aoh" | DOĞRULANDI |
| 22.7.6.1.2: θ = 45° | 378 | (45° seçildi) | DOĞRULANDI |
| 9.6.4.2: (Av + 2At)/s ≥ max(0,062√f'c; 0,35) bw/fyt | 142 | "minimum transverse reinforcement (Av + 2At)min/s shall be the greater of (a) and (b)" | DOĞRULANDI |
| 9.6.4.3: Al,min = lesser of (a), (b); (b) 0,175 bw/fyt | 142 | "minimum area of longitudinal reinforcement Al,min shall be the lesser of (a) and (b)" | DOĞRULANDI |
| 22.7.7.1(a): birleşik kesit sınırı | 379 | "Cross-sectional dimensions shall be selected such that (a) or (b) is satisfied" | DOĞRULANDI |
| 9.7.6.3.3: s ≤ min(ph/8; 300 mm) (T1-EK; hakem listesinde yoktu) | 149 | "Spacing of transverse torsional reinforcement shall not exceed the lesser of ph/8 and 300 mm" | DOĞRULANDI |
| 22.7.3.3 Tu azaltması (kullanılmadı; φTcr > Tu, bağlayıcı değil) | 375 | — | KULLANILMADI |
| ETABS davranışı: Tu eleman×istasyon×kombinasyonda, azaltma yok, Aoh ofseti 1,75 in, Av artırılır (`CFD-ACI-318-14.pdf`, SHA `6e9e4432…689eb`, PDF s. 61–66, basılı 3-43…3-50) | 61–66 | "However, the program does not try to redistribute the internal forces and to reduce Tu." | DOĞRULANDI (ETABS davranışı) |

**Bilinen farklar (ETABS ↔ program T1):** (i) ETABS eşiği eksenel kuvvet terimi içerir (Tablo 22.7.4.1c), program içermez; (ii) ETABS etriye eksen ofseti 44,45 mm, program 45 mm; (iii) ETABS Tu'yu eleman/istasyon/kombinasyonda, program A_l'yi grup zarfında (güvenli yön) hesaplar; V4 kapıları karşılaştırmayı eleman × kombinasyon düzeyinde yapar; (iv) 9.7.5.x boyuna donatı aralığı/çap kuralları ve burulma boyuna donatısının çevre dağılımı YAPILMADI; (v) Vu–Tu birleşik sınırında zarf–zarf (muhafazakâr).

**Birim testleri (madde 4):** `Ex3ModelT.Tests`: eski 140 test AYNEN geçer + **28 yeni T1 testi = 168 geçti, 0 başarısız** (`tests_exT.txt`). Yeni testler: elle hesap (φTth = 2,8915 kN·m; φTcr = 11,4985; At/s talep 0,1042 mm²/mm; Al,min 457,5 mm²), ETABS-DOĞRUDAN V2c değeri (TLngRebar 459 mm²: fark %0,33), basamak (eşiğin %0,01 altı Al = 0; üstü > 400 mm²), birleşik sınır, G/W zarfı, mid/big davranışı.
**Bit-bit regresyon (madde 4):** `regress/REGRESS_RESULT.md`: J DLL ↔ T DLL, 10 tasarım (mid, big, min, ort, n1, n2, n5, n6, n7, n9): Analysis3D kuvvet/yüz/sway/sürekli dökümü **10/10 BİT-BİT AYNI**; Ex3Result özeti burulma gerekmeyen tasarımlarda (big, ort, n1, n2, n5) bit-bit aynı, burulma gerektirenlerde (mid, min, n6, n7, n9) beklendiği gibi farklı (V4-REG GEÇTİ).
**Etki (mid):** BG2 üst As 964 → 1 193 mm² (+%24), alt 596 → 824 mm², etriye aralığı 145 → 117,5 mm, maliyet 521 012 → 540 838 TL (+%3,8); big, ort, n1, n2, n5 değişmedi.

## 3. Desen tamlık testi ve PatLLF kılavuz atfı (madde 5)

`FEM_SUMMARY.md` §1 (`Ex3DumpT patterns`): program gravite kombinasyonları zarfı ↔ tüm 2^8 panel yük durumunun kesin üst sınırı (doğrusal superpozisyon; sınır ACI 6.4.3.2 (a) ve (b) desenlerinden KATIDIR). mid/big/min/ort: M3(−) ≥ 0,993; V2 ≥ 0,997; **M3(+) 0,963–0,970** (en çok %3,7 eksik; E33/E34 ve yakınları); **T 0,59–0,67** (program zarfı tüm-desen sınırının %59–67'si: dengesiz panel yüklemesi burulmayı artırır). **Sonuç:** program desen kümesi tüm-desen üst sınırını KAPSAMIYOR; bu ACI 6.4.3.2 ihlali anlamına GELMEZ (sınır daha katı); ACI desen eşdeğerliği **DOĞRULANAMADI**; burulma için ACI desen tanımı yoktur: "program Tu zarfı tüm-desen sınırının altındadır" sınırlaması beyan edilir (V4-DESEN, BİLGİ).

PatLLF atfı: `Evidence/DesignGuides/CFD-ACI-318-14.pdf`, PDF s. 23: "PL is the live load multiplied by the Pattern Live Load Factor. The Pattern Live Load Factor can be specified in the Preferences." (varsayılan kombinasyon 1,2D + 1,6(0,75 PL) + 0,5Lr; ACI 5.3.1b, 6.4); s. 12: desenli yük için kullanıcı kombinasyon tanımlar. **KISMEN DOĞRULANDI:** PatLLF'in tanımı bulundu; **PL yük durumu içermeyen elle tanımlı kombinasyonlarda neden etkili olduğu kılavuzda YOK → BİLİNMİYOR**; "çift sayım" yazılmaz.

## 4. Tasarım seti (madde 7; R-SINIF)

`SELECTED_DESIGNS.md`, `design_classes.csv`: mid (K), big (U), ort (K), min (M, kapı taşımaz) + 6 yeni tasarım n1, n2, n5, n6, n7, n9 (sınıf U: T = 0; kolon D/C maks 0,91–0,97 program; kısa FEM araması `search/` + tek-değişken azaltma inişi `search/descent.csv`; seçim ETABS sonucu görülmeden). **Uyarı:** arama optimum arama değildir. Program kolon D/C 0,91–0,97 iken ETABS kritik D/C 0,71–0,96 (aşağıda CD3): program kısıtı ETABS'te aynı oranda aktif değildir (program kolon D/C ETABS'ten büyük; muhafazakâr yön).

## 5. ETABS kapı sonuçları (görev madde 6, 7; ham: `etabs/<tasarım>_<P00|P75>/`, tablo: `gate_table.md`, `v2d_gate_summary.csv`, betik `03_Code_Execution/tools/v4_gate_table.py`)

20 koşu (10 tasarım × {P00, P75}) 20/20 tamamlandı; 40 oturum (G ve W); EXCEPTION 0; her günlükte aynı kapı SHA'sı (`72ebb1e4…`), aynı DLL/EXE/ETABS SHA'ları. Kapı taşıyan sınıflar U ve K (9 tasarım: mid, big, ort, n1, n2, n5, n6, n7, n9); `min` (M) bilgi amaçlıdır. Hücre = P00 / P75; "tüm oturumlar birlikte".

| Kapı | mid (K) | big (U) | ort (K) | min (M, bilgi) | n1 (U) | n2 (U) | n5 (U) | n6 (U) | n7 (U) | n9 (U) |
|---|---|---|---|---|---|---|---|---|---|---|
| V4-B1 | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | KALDI / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI |
| V4-B1b | GEÇTİ / KALDI | GEÇTİ / GEÇTİ | GEÇTİ / KALDI | KALDI / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI | GEÇTİ / KALDI |
| V4-B2 | KALDI / KALDI | GEÇTİ / GEÇTİ | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI | KALDI / KALDI |
| V4-T-ENV (G, W ayrı) | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ |
| V4-T-AL | GEÇTİ / GEÇTİ | (burulma yok) | (burulma yok) | GEÇTİ / GEÇTİ | (yok) | (yok) | (yok) | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ |
| V4-T-AT | GEÇTİ / GEÇTİ | (yok) | (yok) | GEÇTİ / GEÇTİ | (yok) | (yok) | (yok) | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ | GEÇTİ / GEÇTİ |
| V4-CD1 | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ |
| V4-CD2 | KALDI | GEÇTİ | KALDI | GEÇTİ | KALDI | KALDI | KALDI | KALDI | KALDI | KALDI |
| V4-CD2b | KALDI | GEÇTİ | GEÇTİ | GEÇTİ | KALDI | KALDI | KALDI | KALDI | KALDI | KALDI |
| V4-CD3 | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ | GEÇTİ |

Kolon kapıları (CD*) PatLLF'ten etkilenmez (P00 = P75). V4-PREF, V4-COMBO-DEF, V4-COMBO-FZ, V4-COMBO-FE4: **40/40 GEÇTİ** (her oturum).

**Okuma (yalnız kapı hükmü; "doğrulandı" yazılmaz):**
1. **V4-B1 / V4-B1b (P00, birincil):** 9 kapı taşıyan tasarımın hepsinde GEÇTİ (B1 oranı 0,998–1,038; yüz bazlı; sentinel 0; B1b max 1,000002, R-TOL içinde). V2c'de mid P00 B1 KALDI'ydı (burulma); T1 ile mid de GEÇTİ. `min` (kapı taşımaz) B1/B1b KALDI: program sentinel/uygulanamaz ve ETABS gerekli As > sağlanan (3,2×). Yuvarlama gürültüsü nedeniyle V2c'de KALDI olan ort/big B1b 1,000001 değerleri bu dosyada R-TOL (ileriye dönük) ile GEÇTİ; V2b/V2c hükümleri DEĞİŞMEDİ.
2. **V4-B1 / B1b (P75, zorunlu eşlik):** B1 KALDI 10/10 tasarımda (yalnız G-alt yüzü: program/ETABS 0,742–1,008, yön GÜVENSİZ; üst yüzler ve W alt yüzler GEÇTİ). B1b KALDI 8/9 tasarımda (yalnız big GEÇTİ): ETABS-P75 gerekli As, programın sağladığından en çok +%34 fazla (n1; ort +%33,5). **"ETABS varsayılanında (PatLLF 0,75) yetersiz"** etiketi (ek tablo): P75'te eksik alt donatı yüz sayısı 2–4/tasarım, çelik kütlesi 13,7–33,0 kg (big 0; `v2d_p75_eksik.csv`; min 238,6 kg bilgi). **PatLLF = 0 seçiminin gerekçesi bu dosyada ileriye dönük sabittir; ancak ETABS varsayılanı (0,75) ile program donatısı alt yüzde yetersizdir ve bu açıkça raporlanmalıdır.** Kılavuz PatLLF'in G01… tipi elle kombinasyonlarda neden etkili olduğunu belgelemez (BİLİNMİYOR).
3. **V4-T-ENV (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; G ve W ayrı):** 36/36 kapı taşıyan oturum GEÇTİ: durum uyuşmazlığı **0**. G ve W kümeleri farklıdır: mid'de G'de 4 (E25/26/29/30), W'de başka 4 (E37/38/41/42) kiriş eşik üstü; n6'da 4 + 4; n7 ve n9'da yalnız W'de 4. **W zarfı olmasaydı (V2c) n7/n9 ve mid'in W elemanları görülmezdi.** Eşik-yakını (±%0,5) yalnız n9 W'de 2 kiriş (V4-T-DUY BİLGİ); ETABS ile durum uyumu orada da korundu.
4. **V4-T-AL / V4-T-AT:** program A_l / ETABS TLngRebar **0,9967–0,9987** (kapı taşıyan 0,9967–0,9972); program At/s (talep) / ETABS TTrnRebar **0,9943–0,9986**; tümü ±%2 bandında GEÇTİ. Fark kaynakları (BİLİNMİYOR/ÇIKARIM): ETABS ofsetinin 44,45 mm olması, 5√f'c psi dönüşümü; eksenel terim eşik yakınında etkili değil (state uyuşmazlığı 0).
5. **V4-B2 KALDI (8/9; yalnız big GEÇTİ):** program(T1)/ETABS Av/s 0,938–1,000 (P00 = P75); sorun yalnız iç aks kirişlerinde (BG1 E21/E22, BG2 E27/E28; ETABS %2–6 daha yüksek). **T1 ile ilgisi yok** (burulması olmayan elemanlar da; V2b'de de B2 KALDI idi). Neden çözülmedi (ETABS Vu kesit konumu / Vc d'si: BİLİNMİYOR); program yönü GÜVENSİZ ≤ %6,2. V4-B2b (VRebar + 2TTrn)/sağlanan ≤ 0,73 (BİLGİ).
6. **V4-CD2 KALDI 8/9; V4-CD2b KALDI 7/9; V4-CD3 GEÇTİ 18/18 oturum; V4-CD1 GEÇTİ:** CD2 KALDI olan oturumlarda min oran 0,901–0,948 (en kötü n2 G 0,901; yön GÜVENSİZ ≤ %10); CD2b yalnız big ve ort GEÇTİ. CD3 (kritik D/C): ETABS − program en çok +%2,55 (n6 W, program düşük; ≤ %5 GEÇTİ); çoğunda program ETABS'ten büyük (muhafazakâr yön). Kısıta yakınlık (ETABS kritik D/C ∈ [0,90; 1,00], W oturumu): mid 0,912, n1 0,948, n6 0,961, n7 0,919, n9 0,909 (n5 0,879, n2 0,836, big 0,34, ort 0,816). Yani **≥ 4 sınıf-U tasarımda (n1, n6, n7, n9) ETABS kritik D/C 0,90–0,96**; ancak program kolon D/C'si ETABS'ten genelde %1–12 büyüktür.
7. **ETABS-doğrudan T1 kanıtı özeti:** ETABS TLngRebar mid BG2'de 459 mm²; program Al 457,6 mm² (min); ETABS TTrnRebar 0,10 mm²/mm (talep) — T1 basamağı ve talep terimleri ETABS ile eşleşti (kimlik testi).

**Sınırlamalar / yapılamayanlar:** (i) lifli senaryo yok (ETABS'te lif karşılığı yok; R-LIF); (ii) program Tu'su grup zarfında, ETABS eleman/kombinasyonda: A_l grup düzeyinde güvenli yönde; (iii) eşik eksenel terimi ve 44,45 mm ofseti T1'de yok; (iv) burulma boyuna donatısı aralık/çap (9.7.5.x) YAPILMADI; (v) desen tamlık: M3(+) 0,963–0,970, T 0,59–0,67 (§3); (vi) ETABS B2, CD2 farklarının nedeni çözülmedi; (vii) bu 9 tasarımın hiçbiri tüm kapıları geçmez (B2, CD2 KALDI): **"program ETABS'le doğrulandı" cümlesi kurulamaz**; (viii) hiçbir V2d sayısı makale bulgusu değildir; (ix) tasarım seti kısa aramadan ve inişten türetilmiştir (kampanya optimumu DEĞİL; V3'te hold-out olarak yeniden doğrulanmalı).

## 6. Dosyalar (`04_Results/ex3/v2d/`)

`GATES_V4.md` (+ `gates_v4_sha_at_run_start.txt`), `V2D_REPORT.md`, `gate_table.md`, `v2d_gate_summary.csv`, `v2d_p75_eksik.csv`, `SELECTED_DESIGNS.md`, `design_classes.csv`, `FEM_SUMMARY.md`, `tests_exT.txt`, `regress/` (j/, t/, `REGRESS_RESULT.md`), `patterns/`, `tenv/`, `search/` (kısa arama, iniş, tenv), `etabs/<tasarım>_<P00|P75>/` (ham CSV + günlük), `progress.txt`, `SHA256SUMS.txt`. Kaynak: `program_work/{Ex3ModelT, Ex3ModelT.Tests, Ex3Dump, Ex3RunnerT, EtabsEx3De, EtabsEx3De_dll}`, `tools/v4_gate_table.py`, `EtabsEx3De/run_v2d.sh`.
