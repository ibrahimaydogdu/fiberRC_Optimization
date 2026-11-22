# Ö1 V3 Kademe 1 — dış hakem (`Review_Round_Ex1_v3_k1_dis.md`) takibi, ETABS'siz kısım (2026-11-22, Claude Code fork; TASLAK; yorum Critic/IA onayı bekler)

Etiketler: **PROGRAM** (donmuş DLL, ETABS yok), **ETABS-DOĞRUDAN** (mevcut `O1-*/A/console_all.txt` satırı), **ÇIKARIM** (iki kaynaktan hesap/okuma; neden kanıtı değil). Hiçbir araç/eşik/kapı dosyası değişmedi; ETABS açılmadı. Aktif-kısıt tablosu ayrı: `active_constraints.md`.

## 1. Güçlü kolon (V3-SCWB: program/ETABS − 1 = +%1,05…+%2,47; eşik +%2)
**Veri (ETABS-DOĞRUDAN; `JOINT` satırları, 48 birleşim × 2 doğrultu, `console_all.txt`):** ETABS her birleşim için iki ΣMnc/ΣMnb verir; program x ve y verir. Eşleme "ETABS ilk = program x" iken fark: P x +%1,25…+%2,37, y +%1,24…+%2,38; P2 x +%1,14…+%2,17, y +%1,05…+%2,47; L0 x +%1,25…+%2,37, y +%1,25…+%2,38; Z1 x +%1,36…+%2,34, y +%1,34…+%2,43; **F1 x +%1,36…+%2,34, y −%9,69…+%2,35**. Ters eşleme (ETABS ilk = program y) aynı verilerde −%77…+%346 saçılıyor; yani x/y eşlemesi **veriyle destekleniyor** (ÇIKARIM), hakemin "eşleme belirsizliği" endişesi bu veri düzeyinde kapanıyor (kanıt: `GetLocalAxes` değil, sayısal tutarlılık).
- **İşaret sistematik:** her birleşimde program oranı ETABS'ten yüksek (güvensiz yön); fark birkaç %1'lik dar bantta.
- **F1'in −%9,69'u:** F1'de program ΣMnb lifli kiriş mukavemetini içerir, ETABS lif katkısızdır → program oranı ETABS'ten düşük çıkar. Aynı kesitlerin lifsiz hâli Z1 (+%1,34…+%2,43) bantta, yani fark lif katkısıyla uyumlu (ÇIKARIM; ETABS-LİF-KATKISIZ).
- **Mutlak oran (ETABS-DOĞRUDAN, `JOINTSUM`):** min ETABS ΣMnc/ΣMnb: P 1,206; F1 1,455; P2 1,242; Z1 1,455; L0 1,206 (program: 1,226; 1,405; 1,266; 1,488; 1,226). Beş tasarımda ETABS oranı ≥ 1,2 (P ve L0 için 1,206 ile sınırda).
- **Program tarafı ayrık (PROGRAM; `margins/O1-P.txt`):** P'de en kritik birleşim J204x: ΣMrc 175,4 kNm, ΣMrb 143,1 kNm, oran 1,226 (g = 1,2·143,1/175,4 − 1 = −0,0212). **ETABS tarafında ΣMnc ve ΣMnb ayrı okunamıyor**: günlükte yalnız oran var; ayrı karşılaştırma yeni ETABS okumasıyla (aşağıda test A) yapılabilir.
- **Sonuç (ÇIKARIM):** sistematik +%1,1…+%2,5 farkla, programda SCWB marjı < ~%1,2…2,5 olan bir tasarımda ETABS oranı 1,2'nin altında kalır. Kampanyada (863 T = 0 tasarım) program marjı < 0,0125 olan **56**, < 0,025 olan **194** tasarım var (`all_T0_margins.csv`). Hakemin "ETABS'te ihlal olabilir" kaygısı sayısal olarak desteklenir; kök neden (Mn tanımı, Pu seçimi, φ, doğrultu) AÇIK.

## 2. Av/s: V3-B3 (≥ 0,95; ölçüm 0,59–0,74) ve V3-B2(i) (0,93–0,94)
**Gravite (B2 i; ETABS-DOĞRUDAN):** fc = 40 MPa gruplarında ETABS minimum Av/s 0,2380, program 0,2334 (0,981); fc = 30 MPa'da 0,2083 = 0,2083 (1,000). Fark yalnız minimum kesme donatısı formülü (0,062√f'c·bw/fyt; program 0,2334 = 0,062·√40·250/420, ETABS 0,2380 bunun %1,97 üstü; nedeni AÇIK). F1/P2/L0'daki 0,93–0,94 değerleri `SUMMARY U1` satırında var (F1 0,940; P2 0,930; L0 0,939) ama konsola yalnız ilk 14 kiriş/birleşim yazıldığı için **hangi kirişin 0,93–0,94 verdiği günlükten okunamıyor** (eksik; test C).

**Deprem (B3; PROGRAM + ETABS-DOĞRUDAN):** grup başına programın kapasite-kesme Av/s'si (`Ex1Margins`; sınırlayıcı eleman) ve ETABS gereksinimi (`GATE-B`, deprem birleşimleri, grup içi min…maks):

| Tasarım / grup | Program Ve (kN) / Vseis (kN) / ZeroVc | Program Av/s (sarılma) | ETABS Av/s (maks) |
|---|---|---|---|
| P Bx_S12 | 132,4 / 61,5 / False | 0,2334 (= minimum) | 0,7030 |
| P By_S12 | 145,1 / 73,4 / True | 0,7806 | 0,7948 |
| P Bx_S34 | 106,3 / 38,5 / False | 0,3522 | 0,7124 |
| P By_S34 | 106,0 / 38,2 / False | 0,3493 | 0,7091 |
| P2 Bx_S12 | 136,1 / 64,3 / False | 0,2083 (= minimum) | 0,6621 |
| P2 By_S12 | 137,3 / 66,1 / False | 0,2083 (= minimum) | 0,6709 |
| P2 Bx_S34 | 104,3 / 37,4 / False | 0,5877 | 0,8185 |
| P2 By_S34 | 105,6 / 37,9 / False | 0,4313 | 0,7084 |

- **Örüntü (ÇIKARIM):** ZeroVc = False olan her grupta program Av/s (0,21–0,59) ETABS'in deprem değerinden (0,66–0,82) belirgin düşük; ZeroVc = True olan P By_S12'de ikisi uyumlu (0,7806 ↔ 0,7948). Program ZeroVc = False iken Vc kredisi veriyor: P Bx_S12 için Ve/φ − Vc(0,17√f'c·bw·d = 145,2 kN) = 31 kN → Av/s 0,138 < minimum, bu yüzden 0,2334 (= minimum) çıkıyor. Vc = 0 olsaydı Av/s = 132,4e3/0,75/(420·540) = 0,7785; ETABS'in 0,7030'u bu Vc = 0 değerinin %90'ı. Yani **ETABS sarılma bölgesinde Vc kredisi vermiyor gibi görünür** (ÇIKARIM; ETABS'in Vc = 0 testinin sonucu ve Ve'si okunmadı).
- **Ayrı duyarlılık:** P Bx_S12'de Vseis/Ve = 61,5/132,4 = 0,465 (< 0,5); ZeroVc eşiğine yakın. Eşik sonucu tek bir ölçüt (Vseis ≥ Ve/2) ile değişiyor → Av/s farkı büyük çıkar. Gravite yükü katsayısı (programın Vdy'si (1+ez)·G + Q + 0,2·S, ez = 0,3·(2/3)·SDS; ETABS'in kullandığı gravite katsayısı bu çalışmada okunmadı) etkisi yön olarak tahmin edilmedi.
- **Kapasite açısından (ETABS-DOĞRUDAN, V3-B2b):** sağlanan Av/s'nin ETABS gereksinimine oranı ≤ 0,62 (P) olarak kapıdan geçiyor; tasarımın kesme güvenliği programın hesabından değil, detay (minimum, aralık sınırı) kurallarından geliyor (hakem bulgusuyla uyumlu; ÇIKARIM).
- **Per-eleman satırlar (console `SUMMARY` min 0,735 / maks 3,274):** program ETABS donatı zarfı üzerinde yeniden hesaplandığı için grup-düzeyi program değerinden farklı (örn. P satırı Bx011: ETABS 0,2380, program 0,7768 (3,264)); iki yönde sapma var (0,735 ve 3,274). Bu per-eleman eşlemenin kök nedeni bu çalışmada **belirlenmedi**.

## 3. B1b doygunluğu (max 1,0000): min-As tabanı mı, tautoloji mi?
**Veri (ETABS-DOĞRUDAN `GATE-B` + PROGRAM):** B1b = ETABS gerekli As / programın sağladığı As (`DesignBeam.vb:174–206`). 1,0000 çıkan satırlar yalnız **S34 gruplarında** (Bx_S34, By_S34) ve **U1 (gravite) birleşiminde**: P'de By_S34 `TopReqETABS 644,0 / TopProv 644,0; Bot 391,1 / 391,1` (4 kiriş), Bx_S34 `642,4 / 653,8` (3 kiriş, maks 1,0000 bot 390,5/390,5). S12 gruplarında B1b ≤ 0,94 (maks P: Bx_S12 0,9271; By_S12 0,8262).
- **Programın kuralı (PROGRAM; `BeamDesign.vb:63–94`):** `AsTop = max(gerekli(MuTop), AsMin)`, `AsBot = max(max(gerekli(MuBot), AsMin), 0,5·AsTop)`. S12 gruplarında sağlanan As = AsMin (P: Bx_S12 508,2 = AsMin 508,2; By_S12 555,3 = AsMin) → ETABS gereksinimi 297–396 mm² ≪ minimum, B1b ≤ 0,94: **minimum-As tabanı bu gruplarda belirleyici**. S34 gruplarında sağlanan As = programın **gerekli** As'ı (AsMin 320,0 ≪ 653,8): sağlanan = gerekli kuralı.
- **Yorum (ÇIKARIM):** 1,0000 "min-As tabanı" değil, "program boyutlandırması gerekli As'a tam eşit, ETABS bağımsız hesabı aynı gerekli As'ı (0,1 mm² içinde) veriyor" anlamına geliyor: ETABS ve programın eğilme gereksinimi birleşim-düzeyinde uyuşuyor (V3-B1 oranı 1,000…1,024 ile uyumlu). Ancak **kapı tek yönlü**: sağlanan As gerekli As'a eşit olduğu için B1b ≤ 1 yapıya bağlı olarak sınırda çıkar; "kapasite oranı ≤ 1, marj var" iddiası **yapılamaz** (hakem uyarısıyla uyumlu). Tautoloji değil (ETABS gereksinimi ETABS momentlerinden bağımsız), ama gevşek bir güvence.
- **O1-F1 (1,0505; `By103…By213` 4 kiriş):** ETABS (lif katkısız) gerekli üst As 753,9, programın lifli sağladığı 717,7 → 1,0505. Aynı kesitlerin lifsiz hâli Z1'de program 754,0 sağlıyor, B1b 1,0000. Program lifli üst As'ı lifsize göre 36,3 mm² (%4,8) düşürüyor (Z1 By_S34 754,0 ↔ F1 717,7); yani 1,0505 lif katkısının yapısal sonucudur, ETABS'te lif yok (ETABS-LİF-KATKISIZ). Lifli kısmın doğrulaması ETABS'ten gelmez; bağımsız lifli Excel gerekir (Ö2 yolu).

## 4. ETABS'i yeniden çalıştırmayı gerektiren testler (HENÜZ YAPILMADI; sıra Kademe 2 sonrası)
| Test | Amaç | Not |
|---|---|---|
| A. ETABS ΣMnc ve ΣMnb ayrı okuma (kolon/kiriş Mn tablosu ya da birleşim tasarım tablosu) | SCWB farkını kolon mu kiriş mi taşıyor | günlükte yalnız oran var |
| B. Gravite yükü sıfırlanmış deprem koşusu (tek tasarım, P) + 3 kirişlik elle Ve tablosu (Bx_S12, By_S12, Bx_S34) | Av/s farkında gravite katsayısı mı Vc = 0 testi mi (hakem testi) | ETABS'in Ve ve Vc = 0 sonucu doğrudan okunabilirse ZeroVc eşiği açık |
| C. Per-kiriş Av/s satırlarının tamamını yaz (konsol 14 satırla kısıtlı; `GATE-B`'de program Av/s yok) | B2(i) 0,93–0,94 ve B3 0,735 satırlarının hangi kirişten geldiğini göstermek | araç değişikliği = yeni sürüm/SHA; eşik değişmez |
| D. Z1 için yalnız gravite U1 koşusu ile kiriş minimum Av/s formül kontrolü (0,2380 ↔ 0,2334) | %1,97 farkın nedeni (ETABS fyt/√f'c yuvarlama) | küçük |

## 5. Dosyalar
`margins/` (O1-*.txt, all_margins.csv, SHA256SUMS_margins.txt, `batch/` ham toplu koşu: `run_one.sh`, `results.csv`, `final.csv`), `all_T0_margins.csv` (863 satır; SHA-256 `371b541c…fcd37`), `SHA256SUMS_margins_v2.txt`; araç `03_Code_Execution/program_work/Ex1Margins/` (yeni, ayrı klasör). Toplu koşuda paralel yazım 49 satırı bozdu; bozuk satırlar atılıp 45 tasarım seri yeniden koşuldu, 863/863 geçerli satır (`batch/final.csv`).
