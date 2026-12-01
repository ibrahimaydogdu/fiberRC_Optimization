# Ö1 V3-B3 teşhis raporu (open4, madde 1) — 2026-11-24, Claude Code (alt ajan)

**Statü:** TASLAK; Critic + IA onayı yok; makale bulgusu DEĞİL. IA kararı (HANDOFF 145): V3-B3 KALDI olarak raporlanır, B2b güvenlik kapısı + sınırlama, program DEĞİŞMEZ, ucuz teşhis yapılır. Donmuş DLL'ler (FemRcModel `c1a95951…`, FemCore `8da9dfd2…`, RcCore `14f84b75…`), kapı eşikleri, kataloglar, GATES/EX1_V3_PLAN değişmedi; **ETABS bu turda açılmadı** (tüm ETABS sayıları mevcut günlüklerin yeniden okunmasıdır); git yok; PCR kodlanmadı.
**Etiketler:** ETABS-DOĞRUDAN (günlük satırı) · PROGRAM (donmuş DLL/araç çıktısı) · HESAP (bu turdaki çevrimdışı yeniden hesap; ACI 318M-14 formülleri, aynı yazar, bağımsız doğrulama DEĞİL) · ÇIKARIM · AÇIK/DOĞRULANAMADI.
**Araçlar:** `03_Code_Execution/tools/ex1_open4_b3.py`, `ex1_open4_b3_vc.py`, `ex1_open4_gates.py` (girdi: `followup_etabs/P_rep|P2_A|ACT1_A/console_all.txt`, `R10/Rxx/A/`, `stress_columns/SCx/A/`; SHA `SHA256SUMS.txt`). Ham: `O1-P_B3_rows.csv` (272 satır), `O1-P_B3_beams.md` (68 kirişlik tablo), `O1-P_B3_summary.md`, `b3_metrics.tsv`, `vc_sensitivity.md`.

## 1. Bulgu özeti (kapı bazlı)
| Kapı | Durum | Not |
|---|---|---|
| V3-B3 (≥ 0,95) | **KALDI** (O1-P min 0,735; 28 tasarımın hepsi KALDI) | Kapının payı programın ÜRETİM Av/s'si DEĞİL, aracın kiriş-bazlı el formülüdür (§2). Kapı yeniden tanımlanmadı, eşik donuk. |
| V3-B2b (≤ 1) | **GEÇTİ**, 28/28 tasarım | maks 0,4191 … 0,8084 (en yüksek R01); §6 |
| V3-B1b (≤ 1) | F1 1,0505, BTO1D 1,0001, R04 1,0001, R12 1,0571 KALDI; diğerleri 1,0000 | bu turun konusu değil; yalnız tabloya girdi |

**Sebep (ÇIKARIM; çevrimdışı hipotez sınaması, ETABS kaynağı okunmadı):** B3'ün tek nedeni grup-ZeroVc DEĞİLDİR; ama "28a sonrası KALDI sürüyor ⇒ ikinci bir üretim kusuru var" çıkarımı da yapılamaz, çünkü **kapının payı 28a'nın değiştirdiği koddan geçmez**. Üç katman ayrıştı:
1. **Ölçüm aracı (kapı):** `EtabsEx1_V3b/DesignBeam.vb` içinde `pV` her kiriş için ETABS'in *gerekli* alan zarfından (`r.TopArea/BotArea`) Mpr kurar ve Vc = 0 alır; üretim programı (`BeamShear.DesignGroup`) ise Mpr'yi *sağlanan* grup donatısından kurar (`MrOf(r, r.AsTop, …)`), ETABS de sağlanan donatıdan çalışır. E412'de gerekli alan sağlanandan küçük olduğundan araç Av/s'i düşük kurar. Mpr kaynağı değişince E412 oranı 0,735 → 0,971 (HESAP; §3 ablasyon iii). `pcr28/V3_REP_summary.md` aynı noktayı kaynak okumasıyla yazmıştı (28a araç tarafını etkilemez); bu tur sayısal olarak doğruladı.
2. **Üretim grup kuralı (donmuş DLL):** ZeroVc kararı grubun en büyük Ve'li kirişi için verilip tüm gruba uygulanıyor (28a ile kiriş bazlı yapılmıştı; 28a çevrimdışı yeniden üretimi aşağıda).
3. **Gravite birleşimi (hem donmuş DLL hem 28a):** üretim kuralı Vdy'yi yalnız `(1+ez)G + Q + 0,2S` (E411 türü) ile kurar. ETABS E412 türü (daha küçük gravite) birleşimi de değerlendirir; E412'de **68 kirişin 68'inde** Vp ≥ 0,5·Ve (Vc = 0), E411'de yalnız 38/68. Kuralı iki gravite birleşiminin zarfı olarak kurunca (hipotez H-ENV) 68 kirişin hepsinde ETABS'e **0,971–1,257 (fyt 420) / 0,986–1,276 (fyt 413,69)** oranı çıkıyor (§4); yalnız E411 gravitesiyle S34 gruplarında 0,889–0,890 kalıyor.

## 2. Tutarsızlığın çözümü: k1_followup (0,2334 / 0,7030) ↔ kapı min'i (0,735)
Üç ayrı "program" büyüklüğü ve iki ayrı ETABS büyüklüğü karıştırılmış:
| büyüklük | tanım | O1-P değerleri |
|---|---|---|
| **kapı pV** (V3-B3) | araç içi, kiriş başına, **gerekli** alan Mpr, Vc = 0, aracın kendi vg'si; ETABS = o kirişin istasyon zarfı `VareaE` | min **0,735** (E412, Bx_S34: Bx004/Bx024/Bx204/Bx224, 4 kiriş, Av/s 0,4029 ↔ ETABS 0,5478); maks 3,274 |
| **donmuş üretim** `prodAvConf` | `BeamShear.DesignGroup`, **grup** değeri (en büyük Ve'li kirişte ZeroVc kararı), sağlanan As; k1_followup bunu ETABS **grup maks**'ıyla kıyaslar | Bx_S12: 0,2334 ↔ ETABS maks 0,7030 → **0,332**; Bx_S34 0,3522 ↔ 0,7124 → 0,494; By_S34 0,493; By_S12 0,982 |
| 28a çevrimdışı | kiriş-bazlı ZeroVc, vg = E411 satırı, sağlanan As | 0,973 / 0,890 / 0,982 / 0,889 (PCR-28 raporundaki 0,973/0,982/0,889/0,890 ile aynı küme; HESAP) |
"0,2334 ↔ 0,7030" üretim programının Bx_S12 grubunun **kontrol kirişi Bx011**'in değeridir (Vdy 70,86 kN, Vp/Ve = 0,464 < 0,5 ⇒ ZeroVc = False ⇒ Vc kredisi ⇒ Av/s = Av,min = 0,2334); 0,7030 ise aynı grubun **başka kirişlerinin** (Bx001/Bx101/Bx201, Vdy 54,88 kN, Vp/Ve > 0,5, ZeroVc = True) ETABS değeridir. Kiriş başına eşleştirince Bx011'in kendisi için ETABS 0,2380 (Vc kredisi, Av,min), yani ETABS de o kirişte kredi veriyor; sorun grup kuralının *diğer* kirişlere de uygulanmasıdır. Kapı 0,735 ise bambaşka bir kirişten (Bx_S34, E412) ve aracın formülünden gelir; "program 0,2334 ↔ kapı min'i" ile aynı sayı değildir. **Hangi taraf (uç):** ETABS `VareaE` istasyon zarfıdır (iki uç + orta istasyonlar tek sayı); program formülünde Ve = (Mpr⁺ + Mpr⁻)/ℓn + vg her iki sway yönü ve her iki uç için aynı iki terimli ifadedir; bu veriyle sol/sağ uç ayrılamaz (AÇIK; Vu istasyonu eşlemesi kapı tanımında da yoktu, plan B2b notu).

## 3. O1-P için 68 kirişlik tek tablo ve çevrimdışı ablasyonlar
**Tablo:** `O1-P_B3_beams.md` (68 satır; kiriş, grup, fc, b×h, ℓn, sağlanan As üst/alt, sağlanan Av/s, E411 ve E412 için ETABS Av/s [dört deprem birleşiminin kendi grubunun maks.], kapı pV, donmuş üretim, kiriş-bazlı 18.6.5.2, ZeroVc, B2b). Veri: ETABS-DOĞRUDAN `VareaE`, `TopProv/BotProv/VprovAvS` (GATE-B), PROGRAM `pV/prodAvConf`; kiriş-bazlı sütun HESAP. Ham 272 satır: `O1-P_B3_rows.csv`.

**Ablasyonlar (O1-P, 68 kiriş × 2 yön birleşimi; oran = X/ETABS; min (medyan)):**
| varyant | E411 | E412 | <0,95 kiriş (E411 / E412) |
|---|---|---|---|
| kapı pV (gerekli As, Vc = 0) | 0,779 (2,50) | 0,735 (0,973) | 10 / 34 |
| donmuş üretim grup değeri | 0,332 (0,981) | 0,387 (0,537) | 29 / 52 |
| **(iii) Mpr kaynağı:** sağlanan As (Vc = 0, kiriş bazlı) | 0,971 (2,64)* | 0,971 (0,983) | 0 / 0 |
| **(i) Vc = 0 zorla**, üretim grup Ve'si, sağlanan As; ETABS = grup maks. (Bx_S12 / Bx_S34 / By_S12 / By_S34) | 1,107 / 1,552 / 0,982 / 1,555 | 1,291 / 1,393 / 1,257 / 1,395 | 0 / 0 (grup düzeyi) |
| kiriş-bazlı 18.6.5.2 (Vp ≥ 0,5Ve ⇒ Vc = 0, değilse 0,17√f'c; sağlanan As) | 0,938 (0,981) | 0,971 (0,983) | 7 / 0 |
| aynı, fyt = 413,69 | 0,953 (0,988) | 0,986 (0,998) | 0 / 0 |
| aynı, Vc = 0,1661√f'c (ETABS'in Ö3'te gözlenen Vc'si) | 0,971 | 0,971 | 0 / 0 |
*E411'de 4 kiriş ETABS Av,min (Vc kredisi) verdiği için medyan şişer (§1 iki "Vc = 0 zorla" okuması). Ayrıntı ve P2/ACT1 benzerleri: `O1-*_B3_summary.md`.

- **(i) Vc = 0:** Üretim grup Ve'sinde Vc = 0'ı zorlamak her dört grubu ETABS'in maksimumunun üstüne çıkarır (0,982–1,555; Bx_S12/Bx_S34/By_S34 %11–56 aşırı muhafazakâr, By_S12 zaten ZeroVc = True: 0,982). Yani **grup düzeyinde Vc = 0 tek başına güvensiz yönü kapatır**, ama bu kesin eşleşme değil aşırı muhafazakârlıktır. Kiriş düzeyinde ETABS Vc kredisini Vp/Ve ≈ 0,5 eşiğinde dalgalı verir (By_S12: Vp/Ve = 0,506, araç vg'siyle Vc = 0, ETABS Av,min: ETABS'in gravitesi %0,4–3,6 büyük ⇒ Vp/Ve < 0,5 ⇒ kredi). Bu yüzden "grup-ZeroVc tek neden değil" ifadesi *kapı* için doğrudur (kapı 28a/ZeroVc'den geçmez, §1/1), *üretim değeri* için ZeroVc (+ yalnız E411 gravitesi) başlıca nedendir (§4).
- **(ii) Gravite katsayısı:** ETABS Ve'sinden ima edilen gravite kesmesi / aracın vg'si (Vc = 0 geçerli satırlar): fyt 420 varsayımıyla E411 1,036 (1,019–1,069), E412 1,052 (1,031–1,083); fyt 413,69 varsayımıyla **1,004 / 1,006 (0,984–1,033)**. Yani gravite katsayısı farkı (1,2 ↔ 1+ez, 1,0 ↔ 0,9−ez ≈ %5 ve ≈ %32 farklar) gerekli DEĞİL; tek parametreli fyt-eşdeğeri ile gravite farkı ≤ %0,6 (medyan). Ölçek taraması (s = 1,00…1,06): s ≥ 1,04'te Vc kredi eşiği yüzünden oranlar bozuluyor (`O1-P_B3_summary.md`). Katsayı "kalibrasyonu" yapılmadı ve önerilmez.
- **(iii) Mpr kaynağı:** baskın katman (E412 0,735 → 0,971). Üretim DLL'i zaten sağlanan As kullandığı için bu bir **araç** (kapı sayacı) farkıdır, program hatası DEĞİL.
- **fyt eşdeğeri:** 413,69 MPa'lık eşdeğer (ETABS 60 ksi okuması) tek-parametreli post-hoc uyumdur; "ETABS 60 ksi kullanıyor" yazılamaz (PCR-28c, `rebar_material_note.md`: kök neden AÇIK).

## 4. Sebebin daraltılması (zarf testi H-ENV; HESAP/ÇIKARIM)
Hipotez: ETABS kapasite kesmesi kiriş başına, her gravite birleşimi için ACI 18.6.5.2 ile ayrı ayrı değerlendirilir ve zarf alınır; üretim kuralı yalnız E411 türü gravite kullanır. Sınama (sağlanan As, kiriş-bazlı Vc kararı, E411 ve E412 vg'leri ayrı):
| tasarım | kiriş zarfı oranı min (fyt 420 / 413,69) | grup düzeyi H-ENV min | grup 28a (yalnız E411 vg) min | donmuş grup min |
|---|---|---|---|---|
| O1-P | 0,971 / 0,986 | 0,973 | 0,889 | 0,332 |
| O1-P2 | 0,965 / 0,980 | 0,968 | 0,882 | 0,311 |
| O1-ACT1 | 0,959 / 0,974 | 0,959 | 0,878 | 0,325 |
| R01…R12 (12) | 0,956…0,971 / 0,970…0,986 | 0,962…0,982 | 0,870…0,890 (R05, R07: 0,377: bir grubun E412 gereksinimi E411 kuralıyla görülemiyor) | 0,308…0,609 |
| SC1…SC7 (zorlama) | 0,937…0,958 / 0,952…0,973 | 0,939…0,967 | 0,511…0,887 | 0,318…0,498 |
(`b3_metrics.tsv`.) Zarf kuralı 22 tasarımın hepsinde ETABS Av/s'ine ≥ %93,7 (fyt 420) / ≥ %95,2 (fyt 413,69) yaklaşır; kalan ≤ %4–6 fark Vc katsayısı (0,1661 ↔ 0,17; E411 min 0,938 → 0,971) ve fyt-eşdeğerine bağlıdır (`vc_sensitivity.md`: 0,1661 + 413,69 ile 15 tasarımda kiriş zarfı min 0,970–0,986). Z1/L0'da kiriş-başı satır yok (günlükte `BEAMROW` yok); R12 lifli olabilir (etiket ETABS-LİF-KATKISIZ): çevrimdışı hesap lif katkısını içermez, R12 satırı muhafazakârdır/belirsizdir.
**Sınırlar (zorunlu):** aynı yazar, el kodu; ETABS'in kuralı OAPI'den/CFD'den okunmadı; "ETABS bu kuralı uyguluyor" ancak ETABS'te gravite birleşimi tek tek açılıp kapatılarak (tek örnek, seri) doğrulanır — YAPILMADI. Hipotez veriyi 22 tasarımda yakalar; bu bir uyum, nedensellik kanıtı DEĞİL.
**Bulunamayan:** ETABS'in Vc katsayısı (0,1661) ve fyt eşdeğeri (413,69) için kaynak; ETABS'in E411'de Vp/Ve ≈ 0,5 eşiğindeki kararı (4 kiriş) ETABS içinden doğrulanamadı → **DOĞRULANAMADI**.

## 5. PCR taslağı (KODLANMADI; IA onayı yok; mekanizma bulundu)
**PCR-28b (TASLAK; 28a'nın devamı).** Sorun: üretim kapasite kesmesi yalnız `(1+ez)G+Q+0,2S` ile Vc = 0 kararı verir; ETABS daha küçük gravite birleşiminde Vc = 0 gerektirir. Öneri: `BeamShear.DesignGroup` içinde Ve, ZeroVc ve Av/s'yi iki gravite birleşimi için ayrı hesaplayıp kiriş-bazlı zarf al. Kanıt: §4 (HESAP; ETABS-tarafı doğrulama yok). Risk: kampanya yeniden koşulmadan kayıtlı optimumlarda Av/s artar; eşiği etkilemez ama kısıt aktifleşebilir (863 tasarım için çevrimdışı yeniden değerlendirme `shearfix/reeval_summary.md` mantığıyla yapılabilir, YAPILMADI). **Kapı aracı** (ayrı karar, program DEĞİL): `pV` gerekli-As yerine sağlanan As kullansa kapı E412'de 0,971'e çıkar; kapı tanımı/eşik donuk olduğundan değişiklik IA kararıdır.

## 6. V3-B2b: sunulacak tüm tasarımlar (ETABS ham gereksinim / sağlanan Av/s)
`B2b_all_designs.md` (kaynak: `gate_matrix_open4.md`; tabloda 27 satır, ACT1 aşağıda elle eklendi). Özet: **O1-P 0,6072; O1-ACT1 0,6558 (pcr28 DLL; B2b, B3 0,581, B1b 1,0000, SCWB +1,21…+2,46 %); F1 0,6178; P2 0,5126; Z1 0,6178; L0 0,5756; F2 0,5756; ABC 0,5104; BTO1D 0,5740; R10 (12): 0,4783 … 0,8084 (R01); SC (7, zorlama): 0,4191 … 0,6059.** Hepsi ≤ 1 (GEÇTİ). Okuma: ETABS ham gereksinimi sağlanan Av/s'nin (sargı aralığı 120 mm/85 mm, Ø10 iki kollu varsayım) **%48–81'i** (en kötü R01: 1,24 kat marj). Koruma dayanım hesabından değil, **detay (aralık) sınırından** geliyor; çubuk çapları varsayım. F1/F2/R12 lifli: ETABS lif katkısını bilmediği için B2b bu tasarımlarda lifsiz donatı için geçerlidir.

## 7. Yapılabilir / yapılamaz iddialar
**Yapılabilir (kaynak etiketiyle):**
- "V3-B3 KALDI (28 tasarım; O1-P min 0,735), kapının payı aracın kiriş-bazlı formülüdür" (ETABS-DOĞRUDAN + PROGRAM).
- "Kapı numeratöründe Mpr gerekli As'tan kuruluyor; sağlanan As'la E412 oranı 0,971 (O1-P)" (HESAP).
- "ETABS ham kesme gereksinimi sağlanan Av/s'nin ≤ %81'i (28 tasarım)" (ETABS-DOĞRUDAN, B2b).
- "Sağlanan Av/s detay aralığı sınırından geliyor; kesme kısıtı bu tasarımlarda bağlayıcı değil" (ÇIKARIM; tasarım-özel).
- "Üretim kuralı Vc = 0 kararını yalnız E411 türü gravite ile veriyor; zarf kuralı ETABS'e 22 tasarımda ≥ %94–95 yaklaşıyor" (HESAP; hipotez).
**Yapılamaz:** "B3 doğrulandı / program kesme formülü ETABS ile uyuşuyor / güvenli"; "28a B3'ü çözdü" (28a kapıyı etkilemez); "B3 farkı yalnız ETABS yorum farkıdır"; "ETABS 60 ksi kullanıyor"; "gravite katsayısı farkı sebep" (çürüdü: ≤ %0,6); "kesme kısıtı optimumda pasif (genel)"; "B2b geçti ⇒ ACI kesme kapasitesi yeterli" (ETABS Vc/fyt sabitleri, lif ETABS'te yok); "kampanya optimumları kesmede güvenli".

## 8. Makale için sınırlama beyanı taslağı (İngilizce)
"The shear-reinforcement demand of the capacity-design check (ACI 318M-14 18.6.5) did not agree with ETABS to the pre-set tolerance (V3-B3 failed for all 28 re-analysed designs; ratio min 0.52–0.79). The gate numerator is a per-beam hand formula built on the required reinforcement area, not on the provided area used in the program's design; with the provided area and with both gravity combinations considered, an offline reconstruction reproduces the ETABS demand to within about 3–6% for 22 designs (not an independent validation). The stirrup reinforcement provided in all re-analysed designs, which is governed by the confinement-zone spacing limit and assumed Ø10 two-leg stirrups, exceeds the ETABS-computed demand (raw demand/provided ≤ 0.81, V3-B2b). The agreement of the shear capacity-design demand with ETABS is therefore reported as not established."

## 9. Açık / DOĞRULANAMADI
- ETABS'in gravite birleşimine göre Vc = 0 kararı (E411 eşik kirişleri), Vc katsayısı 0,1661, fyt 413,69 eşdeğeri: kaynak ve ETABS-içi doğrulama YOK.
- Vu istasyonu / uç eşlemesi (sol–sağ): `VareaE` zarfı; ayrılamadı.
- Z1/L0 ve diğer 8 kayıtlı tasarım için kiriş-başı analiz (günlükte BEAMROW yok); kayıtlı 863 tasarım için H-ENV etkisi çevrimdışı YAPILMADI.
- Lifli tasarımlar (F1, F2, R12): ETABS lif katkısız; Av/s karşılaştırması bu tasarımlar için ek belirsizlik taşır.
