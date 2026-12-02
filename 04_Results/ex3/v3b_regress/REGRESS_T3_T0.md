# T3 (bayraklar kapalı) ↔ T0 regresyonu: ölçüm ve fark açıklaması (2026-12-01)

**Etiket: FEM-ONLY ÖLÇÜM, TASLAK. Dondurma/onay/doğrulama iddiası YOK.** Yazar: Claude Code alt ajanı. ETABS kullanılmadı; üretim ikilileri ve `program_work/Ex3RunnerT3` DEĞİŞTİRİLMEDİ (ikililer kopyalanıp scratchpad'de çalıştırıldı; git'e yazılmadı). Her koşu `--dop 1`. Hiçbir sayı makale bulgusu değildir.

## 1. Sonuç (kısa)
- **T3 (bayraklar kapalı) ↔ T0: bit-bit AYNI DEĞİL.** `PREREG:88` ölçütü (T0 ile bit-bit) **sağlanamaz ve beklenmez**: T0 ile T3 arasında iki kasıtlı kod değişikliği vardır (J düzeltmesi, T1 burulma tasarımı). 18 koşuda (3 yöntem × 2 senaryo × 3 tohum, 200 FE) 0/18 dosya aynı; 3 koşuda en iyi x aynı, maliyet farkı ≈ 1 TL (J).
- **Fark kaynakları koddan ve parçalı ölçümden gösterildi** (§3, §4): (a) J düzeltmesi: aynı x'te maliyet farkı ≤ 0,7 TL (≤ %0,00015); (b) T1 burulma tasarımı: burulma gerektiren tasarımlarda donatı artar (6 tasarımın 3'ünde ≈ +24 200 TL, ≈ +%5,1–5,2). **Beklenmeyen fark bulunmadı** (T1 ↔ T3-kapalı 6/6 tasarımda tam çıktı bayt eşit; T3-kapalı ↔ T2 20/20: V3a kaydı).
- Çalıştırma kendi içinde **tekrarlanabilir** (aynı ikili, aynı tohum, `--dop 1`: 9/9 koşu ikinci çalıştırmada aynı; §5).
- Önerilen v0.3 biçimi: bayrak/runner PCR'ları için ölçüt "T3-kapalı ile bit-bit" (T0'ya karşı değil): `EX3_CAMPAIGN_PREREG_v0.3_DRAFT.md` §5.

## 2. Yöntem
İkili çiftleri (yan DLL'ler aynı: FemCore `8da9dfd2…`, RcCore `14f84b75…`, FemRcModel `c1a95951…`, Ex2Model `f7207d66…`, MathNet `85cbaa2c…`):

| Ad | Ex3Model.dll SHA-256 | Koşucu |
|---|---|---|
| T0 | `0379101b7c167f3b3273fb51111a9167cc6b15f58441994490c99c94ec2a8bd6` | `Ex3Runner.exe` `46ab7eae…228c` (`program_work/Ex3Runner/bin/Release/net472`) |
| J | `fea9969f95f2fca09a5a27ebd4b9f1c900d76a452b2345be2351d73b84187e41` | T0 koşucusu + J DLL (yalnız `--evalonly`) |
| T1 | `8ddbb86216b210d6129d5bef18ce81b9fa97f0b6febc70656de1df42dc52dfd9` | T0 koşucusu + T1 DLL (yalnız `--evalonly`) |
| T3 | `0828f28fe8f91e9227ea211b805605fb2530d25c5554ff40fd02a3e181a23477` | `Ex3RunnerT3.exe` `d5b1fb9b…0383` (pilot kopyası), `--noex 0 --dd 0` (bayraklar kapalı) |

Koşucu farkı (kaynak karşılaştırması, `diff`): `Ex3RunnerT3/Program.vb` yalnız iki satır ekler (`NoNonSwayExemption`, `IncludeDD` argümanları) ve günlük başlığına bu iki alanı yazar; optimizasyon/yörünge kodu aynı. Karşılaştırılan satırlar: `Fpen, cost, x, maxG, bestFeasible_x, bestFeasible, bestFeasible_maxG, feas_summary, sway_summary, errors` (başlık, SHA, süre satırları hariç; araç `cmp.py`).
Koşular: (A) `--evalonly`, 6 tasarım (`designs/d1…d6.txt`, V3a regresyon tasarımlarının x vektörleri), lifsiz; (B) YAKO/BTO/ATO × lifsiz/lifli × `--runs 3 --seed0 3000` (tohum 3001–3003) × 200 FE × `--dop 1` (iki ikili için ayrı).

## 3. Bölüm A: aynı x, `--evalonly` (maliyet TL; çıktılar `ev_t0/ ev_tj/ ev_tt1/ ev_t3/`)

| Tasarım | T0 | J | T1 | T3-kapalı | T0→J | J→T1 | T1 ↔ T3-kapalı |
|---|---|---|---|---|---|---|---|
| d1 | 473 575,325 | 473 575,169 | 473 575,169 | 473 575,169 | −0,16 TL | 0 | bayt aynı |
| d2 | 471 704,836 | 471 704,228 | 496 004,536 | 496 004,536 | −0,61 TL | **+24 300 TL (+%5,2)** | bayt aynı |
| d3 | 467 991,151 | 467 990,477 | 492 144,989 | 492 144,989 | −0,67 TL | **+24 154 TL** | bayt aynı |
| d4 | 463 626,823 | 463 626,235 | 463 626,235 | 463 626,235 | −0,59 TL | 0 | bayt aynı |
| d5 | 464 988,419 | 464 988,056 | 464 988,056 | 464 988,056 | −0,36 TL | 0 | bayt aynı |
| d6 | 469 857,998 | 469 857,307 | 494 017,063 | 494 017,063 | −0,69 TL | **+24 160 TL** | bayt aynı |

"Bayt aynı" = başlık ve `wallSeconds` hariç tüm çıktı satırlarının SHA-256 özeti aynı (6/6). T0 ↔ J: tüm tasarımlarda fark ≤ 0,7 TL (≤ %0,00015) ve kısıt değerlerinde 5.–6. ondalıkta farklar (örn. d1 g1 −0,028086 → −0,028091). J, T1 ve T3-kapalı arasında burulma gerekmeyen tasarımlarda (d1, d4, d5) tam çıktı bayt eşit; fark yalnız burulma gerektiren tasarımlarda (d2, d3, d6).

## 4. Fark nedeni (koddan; uydurma yok)
`diff --strip-trailing-cr -w` ile `Ex3Model` (T0) → `Ex3ModelJ` → `Ex3ModelT` → `Ex3ModelT2` → `Ex3ModelT3` kaynakları:
1. **T0 → J** (`PCR-Ö3-J`): `Combos3D.vb:125` ve `Design3D.vb:579-580` içinde `RcFrameBuilder.MakeSection` çağrıları `Ex3Torsion.MakeSection` ile değiştirildi; yeni kesit burulma sabiti `J = 1,00208 × Saint-Venant serisi` (`Ex3Torsion.vb`, EtabsJRatio), eskisi Roark J. Burulma rijitliği değişir ⇒ **her tasarımda** kuvvetler (ve maliyetin donatı kalemi) ~1e-6 göreli kayar. Bit-bit olması bu yüzden beklenmez; ölçülen sapma bu mertebede (§3 T0→J).
2. **J → T1** (`PCR-Ö3-T1`): `Ex3Torsion.vb`'ye `BeamTorsion` (ACI 22.7) eklendi; `Design3D.vb`'de grup burulma zarfı `GroupEnvelope` hesaplanır, `Required = Tu ≥ φTth` iken: her yüze `Al/2` boyuna donatı (`DesignFace(…, alHalf)`), `(Av + 2At)/s`, `sMax ≤ min(ph/8, 300)`, Av,min uygulaması (`o.AvMinApplied … OrElse tors`), 22.7.7.1 birleşik sınır. Burulma gerekmiyorsa (`Required = False`) `AlHalf = 0` ve ek kural yok ⇒ J ile aynı çıktı (§3: d1/d4/d5). Gerekiyorsa donatı artar (örn. d2 `BG2`: `AsTop` 852,5 → 1107,9 mm², üst sıra sayısı 1 → 2, `g4` etriye aralığı değeri −0,705882 → −0,523810; `ev_t0/d2.txt` ↔ `ev_t3/d2.txt`).
3. **T1 → T2** (`PCR-Ö3-T2`): `Ex3Torsion.vb`'de `Ph8Enabled` bayrağı, varsayılan `True` = T1 davranışı; `Design3D.vb`'de kaynak farkı yok (`diff`).
4. **T2 → T3** (`PCR-Ö3-T3`): `Design3D.vb` (6 satır) `NoNonSwayExemption` ve `Combos3D.vb` (11 satır) `IncludeDD`: varsayılan False = T2 (V3a: forces + summary 20/20 bayt eşit; bu çalışmada T1 ↔ T3-kapalı 6/6 tam çıktı eşit).

Dolayısıyla **T3-kapalı ≡ T1 ≡ T2 (davranış), T0 ≠ T3-kapalı** ve fark = J + T1 burulma tasarımı. Bu iki değişiklik V2c/V2d'de kasıtlı, kayıtlı PCR'lardır (`PROGRAM_CHANGE_REQUESTS.md:158-163`); beklenmeyen bir kaynak gösterilmedi. **Sınırlama:** J'nin ve T1'in yörünge etkisi ayrı ayrı yörünge düzeyinde ölçülmedi (yalnız `--evalonly`).

## 5. Bölüm B: yörünge karşılaştırması (200 FE; `tr_t0/`, `tr_t3/`; özet `cmp.py` çıktısı)
- Aynı tohum ve ayrıntılı günlük: **0/18 koşu tüm satırlarda aynı**. 15/18 koşuda son en iyi x (`x`, `bestFeasible_x`) farklı; 3/18 (BTO lifsiz run02, YAKO lifli run02, YAKO lifsiz run02) x aynı ama `bestFeasible` maliyeti ≈ 1 TL farklı (örn. 499 179,38 ↔ 499 178,31): §3'teki J etkisiyle aynı büyüklükte.
- Yörünge ayrışması beklenir: maliyet/kısıt değerleri ~1e-6 göreli kayınca kabul/ret sırası ve uygun-FE sayısı farklılaşabilir; burulma gerektiren bölgelerde fark ≈ %5 mertebesindedir. En iyi uygun maliyetler iki yönde de farklıdır (örn. YAKO lifli run01 506 746 → 535 128; ATO lifsiz run02 513 815 → 495 452) ⇒ **T0 ve T3 koşuları aynı istatistik popülasyondan sayılamaz; T3 pilot/kampanya sonuçları T0 sonuçlarıyla birleştirilmez**.
- **Tekrarlanabilirlik (aynı ikili, aynı tohum, `--dop 1`):** YAKO lifsiz 3 tohum × T0 ve × T3, BTO lifsiz 3 tohum × T3 yeniden koşuldu (`det_t0/ det_t3/ det_t3b/`): 9/9 koşu ilk çalıştırmayla karşılaştırılan tüm satırlarda aynı. Fark çalıştırma gürültüsü değildir.
- **Anomali:** T3 BTO lifsiz run02 (ilk çalıştırma) `wallSeconds` = 4 185 s (diğerleri 7–11 s); yeniden koşuda aynı sonuç (det_t3b). Neden araştırılmadı (olası: makine/Drive/askı); süre ölçümüne bu koşu alınmaz.

## 6. Süre notu (kampanya çizelgesi için, bu makinede ölçüm)
Bu makine: Intel Core i5-11400H, 6 çekirdek / 12 mantıksal, Windows Server 2022 (pilotun makinesi: E5-2609, 4 çekirdek, `PILOT_STATUS` §9). `--dop 1`, 200 FE: **T3 ≈ 0,033 s/FE (lifli), lifsiz 7,5–11 s/200 FE ≈ 0,04–0,055 s/FE** (anomali koşu hariç); pilot makinesinde 0,22–0,31 s/FE. Aralık ≈ 5–7 kat. **Kampanya süre tahmini (33–90 saat) makineye bağlıdır; 200 FE'lik kısa koşular ilk FE'lerin maliyetini temsil etmeyebilir;** kampanya makinesinde ≥ 1 000 FE'lik ölçüm yapılmadan çizelgede kullanılmaz (`IA_ACTION_LIST.md`).

## 7. Yapılabilir / yapılamaz iddialar

| Yapılabilir (etiketli, FEM) | Yapılamaz |
|---|---|
| "T3 (bayraklar kapalı) ↔ T0 bit-bit aynı değildir; fark J düzeltmesi ve T1 burulma tasarımıdır (altı tasarımda `--evalonly` ile ayrıştırıldı)" | "T3 T0 ile uyumlu/regresyon geçti"; "bayrak kampanya sonucunu değiştirmez" |
| "T1 ↔ T3-kapalı 6/6 tasarımda tam çıktı eşit" | "T3 doğrulandı"; "kurallar donduruldu" |
| "aynı ikili/tohum/`--dop 1`: 9/9 yeniden koşu aynı" | "T0 ve T3 sonuçları birleştirilebilir" |
| "FE başına süre bu makinede ≈ 0,03–0,055 s (200 FE)" | "kampanya X saat sürer" (kampanya makinesinde ölçülmeden) |

## 8. Dosyalar (`04_Results/ex3/v3b_regress/`)
`designs/`, `ev_t0|ev_tj|ev_tt1|ev_t3/` (evalonly), `tr_t0|tr_t3/` (yörünge CSV), `det_t0|det_t3|det_t3b/` (tekrar), `*_stdout.txt`, `start.txt`, `ev_end.txt`, `end.txt`, `det_end.txt`, `cmp.py` (`python -I -X utf8 cmp.py`, bu klasörde), `REGRESS_T3_T0.md`. Ham günlüklerde `ETABS=not used`. İkili kopyaları scratchpad'de (projeye konmadı). Not: `start.txt`/`end.txt` yeniden başlatmadan sonraki koşuyu gösterir; `end.txt` zaman damgası anomali koşu nedeniyle ≈ 74 dk sonradır.
