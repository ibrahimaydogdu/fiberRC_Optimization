# EX3_CAMPAIGN_PREREG_v0.3_FINAL.md: Ö3 kampanya ön kaydı, v0.3 son metin (2026-12-02)

**DURUM: DONDURULMADI.** Dondurma = Gemini commit hash'i + IA-7 kaydı (aşağıda §3). Bu dosya yazılana kadar dondurma commit'i yalnız `bcff70a4…` ikili kümesini kapsar; bu dosyanın kendisi henüz commit edilmedi. `EX3_CAMPAIGN_PREREG_v0.3.md`, `EX3_CAMPAIGN_PREREG_v0.3_DRAFT.md`, `EX3_CAMPAIGN_PREREG.md` (v0.2) baytları DEĞİŞTİRİLMEDİ; bu dosya v0.3'ün üzerine eklenen kayıtları içerir ve onunla birlikte okunur (v0.3 §0–§7 değişmeden geçerlidir; çakışmada bu dosya §1–§3 geçerlidir). "Ön kayıtlı", "kurallar donduruldu", "N2 doğrulandı", "program ETABS ile doğrulandı" denmez. Hiçbir sayı makale bulgusu değildir. Yazar: Claude Code (alt ajan).

## 1. v0.3'e eklenenler (v0.3 §8 "doldurulacak" satırlarının yerine geçer)

| Öğe | Değer | Kaynak / durum |
|---|---|---|
| Koşucu (kampanya ikilisi) | **`Ex3RunnerT3AX.exe` SHA-256 `8bcc277ff906fab3dc1666d74f9f407553f648af8898e9238a6f76fa1b8362e1`** (v0.3 §2 "Koşucu" satırı; PCR-Ö3-AX; `Ex3RunnerT3.exe` `d5b1fb9b…0383` artık kampanya ikilisi DEĞİL) | `04_Results/ex3/v3c_ax/REGRESS_AX.md` (T3-kapalı çıktısına karşı 18/18 bit-bit aynı, 3 tohum, `--dop 1`); `wp8_official/README.md` |
| T3 `Ex3Model.dll` | `0828f28fe8f91e9227ea211b805605fb2530d25c5554ff40fd02a3e181a23477` (K7, IA onaylı) | resmî WP-8 günlük başlığı ile `EXPECTED_SHA256.txt` aynı |
| Dondurma commit | **`bcff70a4004540f146dc5392a8da6f6f279772b0`** (Gemini oturum 52: PCR-Ö3-AX, resmî WP-8 hazırlığı, `Ex3PlanN2`, kronoloji/Tablo 18) | harici zaman damgası; bu commit `Ex3RunnerT3AX` ikili kümesini ve `wp8_official/` betiğini içerir |
| Resmî WP-8 | koşuldu 2026-12-02 13:12:20Z–13:16:26Z; 80 koşu × 100 FE (YAKO/BTO/ATO/RAND × lifsiz/lifli × 10; tohum 4001–4010); `--dop 2`; stderr 0 bayt; 80/80 CSV; FE hatası 0; 80/80 uygun; kiriş için rüzgâr bağlayıcı FE 0; FE süresi 0,050–0,077 s/FE/iş parçacığı | `04_Results/ex3/wp8_official/WP8_ONE_PAGE.md` (betimsel; üstünlük yargısı yok) |
| WP-8 açık noktaları | (a) eksenel çekme oranı her yerde tam 0 ve `undefinedGroupFE` 17–49 FE/koşu: günlük "çekme yok" ile "hesaplanmadı/tanımsız" ayrımını yapmıyor ⇒ **"kiriş eksenel çekmesi ihmal edilebilir" DENMEZ**; ETABS (N2) tarafında teyit gerekir. (b) Üst kat ötelenme ve kenara yapışma tablolanmadı. (c) Betikteki `git -C "$ROOT"` bu makinede çalışmadı; betik baytları değişmeden geçici kabuk sarmalayıcısıyla koşuldu (`wp8_official/run_wrapper.log`) | `WP8_ONE_PAGE.md` |
| IA-4 (kampanya makinesi ve dop) | **ONAYLI (IA, 2026-12-02): kampanya bu makinede, `--dop 2`.** Süre tahmini hesaplanmış (≈ 12,5–19 saat; WP-8'deki 0,050–0,077 s/FE'ye dayanır, ≥ 1 000 FE ölçümü yapılmadı); kampanya başlamadan ≥ 1 000 FE ölçümü yapılır ve çizelge buna göre yazılır | IA gerçek kullanıcı mesajı (HANDOFF 174) |
| **RAND tabanı bütçesi (IA onaylı 2026-12-03)** | RAND, `Ex3Runner --method RAND` (aynı `FeBudget`, aynı sınırlar, tek tohumlu `System.Random`), kampanyada **lifsiz ve lifli × 30 koşu × 10 000 FE = 60 koşu, 0,6 M FE**; tohum 5001–5030 (yöntemlerle aynı). Kampanya toplamı: YAKO/BTO/ATO 1,8 M FE + RAND 0,6 M FE = **2,4 M FE**. RAND rakip değil, çapraz teyit tabanıdır (v0.2 §Rastgele arama tabanı) | `EX3_CAMPAIGN_PREREG_v0.3_DRAFT.md` süre tahmini satırı ve satır 22; `EX3_CAMPAIGN_PREREG.md` satır 76; IA gerçek kullanıcı mesajı 2026-12-03 ("RAND'i FINAL'e yaz, onaylıyorum"). **Not:** v0.3.md ve bu dosyanın önceki metni RAND sayısını yazmıyordu; bu satır eksikliği kapatır |
| **≥ 1 000 FE süre ölçümü (IA-4 koşulu yerine getirildi)** | `04_Results/ex3/timing_1000fe/`: 8 koşu × 1 000 FE (YAKO/ATO/BTO/RAND × lifsiz/lifli), tohum 9001, `--dop 2 --noex 1 --dd 0`, ETABS yok; 0,039–0,045 s/FE (ortalama lifsiz 0,0420, lifli 0,0445, genel 0,0432). Hesaplanmış süre (`--dop 2`): 1,8 M FE ≈ 10,8 saat; RAND 0,6 M FE ≈ 3,6 saat; **toplam 2,4 M FE ≈ 14,4 saat** (ETABS kapalıyken; hücre başına tek koşu; 10 000 FE'de değişebilir). Gemini commit `746f4d474c43cf416818da06a95602123d7e45d3` | `timing_1000fe/logs/`, HANDOFF 182–183; makale bulgusu değildir |
| IA-7 (GATES_V5 dondurma onayı) | **ONAYLI (IA, 2026-12-02), "dondurma Gemini commit sonrası SHA ile" biçiminde**: dondurma, `GATES_V5.md` (henüz YAZILMADI) + `v5_gate_table.py` + ikili kümesi Gemini tarafından commit edildiğinde ve bu commit'in hash'i ile dosya SHA'ları §3 kayıt tablosuna yazıldığında geçerli olur. Bu onay T-5 kararlarını (madde 4) KAPSAMAZ | HANDOFF 174; `GATES_V5_FREEZE_RECORD_DRAFT.md` §3 |

Çalışma-zamanı bayrakları (v0.3 §2 ile aynı; günlük başlığında yazılı olmak zorunda): `NoNonSwayExemption = True` (`--noex 1`), `IncludeDD = False` (`--dd 0`), `Ph8Enabled = True`.

## 2. N2 durumu (FEM-only aday kümesi; ETABS görülmedi; N2 doğrulaması DEĞİL)

Araç: `Ex3PlanN2` (`04_Results/ex3/n2_plan/N2_CODE_REPORT.md`). Havuz 11 465 benzersiz uygun x. IA kararları (2026-12-02, gerçek kullanıcı mesajı):

1. **A1/A2: "ARANDI, BULUNAMADI" kalır; sınıf tanımı DEĞİŞMEZ.** Havuzda kolon D/C maks ∈ [0,975; 1,000] olan 98 aday var, hepsinde kritik kolonda W oturumu G'den büyük (K2 AÇIK); "G oturumu belirleyici" sağlanmıyor.
2. **N2-F** (post-hoc): "etriye aralığı belirleyici" = program etiketi `strength` **veya** `smax(Av/s by strength)` kabul edilir. **POST-HOC:** bu seçim havuz sonuçları görüldükten sonra yapıldı (önceki okumada F boştu; alternatif okumada 2 804 aday). Önceki kural `Ex3PlanN2` varsayılanı olarak korunur; yeni kural `--fRule posthoc` bayrağıyla.
3. **Atama kuralı sıralıdır** (A1, A2, B, C, D, E, F; seçilen aday sonraki sınıfa gitmez; seçilmeyen uygunlar sonraki sınıflarda yarışır). Aynen kalır.
4. T-5 (üç bulgu: betik giriş düzeni, `colnoex` eksik girişi, V5-KESME B/P00 N2 hücresi) **ONAYLANMADI, IA kararı bekliyor**; seçenekler `04_Results/ex3/v2e/GATES_V5_FREEZE_RECORD_DRAFT.md` §6.

**N2'de ETABS'e hazır adaylar (FEM-only, ETABS görülmeden seçildi):**

| Sınıf | Durum | x | Maliyet (TL) | Not |
|---|---|---|---|---|
| N2-A1 | ARANDI, BULUNAMADI | — | — | IA kararı 1 |
| N2-A2 | ARANDI, BULUNAMADI | — | — | IA kararı 1 |
| N2-B | seçildi | `3,0,2,2,2,2,4,0,1,3,0,0` | 526 187,78 | E32 Tu/φTth = 1,0500 (A/YAKO/r3/FE1297); kural değişmedi |
| N2-C | ARANDI, BULUNAMADI | — | — | rüzgâr kiriş moment zarfını hiçbir adayda belirlemiyor (11 465 aday) |
| N2-D | seçildi | `4,0,3,0,2,1,1,1,2,1,1,2` | 498 895,03 | üst yüz FaceDc = 1,000 (BTO/r2/FE1039); kural değişmedi |
| N2-E | ARANDI, BULUNAMADI | — | — | havuzda alt yüz iki sıra olan kiriş grubu yok (genişletme 6 000'e kadar kullanıldı) |
| N2-F | seçildi, **POST-HOC** | `5,0,3,0,3,3,1,0,1,0,0,1` | 476 320,85 | BTO/r1/FE1265; iki grup Av/s ≥ 1,15 Av,min (BG1 2,706; BG2 2,649), burulmasız, etiket `smax(Av/s by strength)`; sıra 3 (1. ve 2. sıra Hamming < 4: n2, n3) |

**N2 kapsam sınırı:** N2 yalnız **B, D ve (post-hoc okumayla) F** için aday içerir; A1, A2, C, E "ARANDI, BULUNAMADI" (kural gevşetilmedi, IA kararı). N2 sınıf-kapsama kontrolüdür; optimum doğrulaması DEĞİLDİR (v0.3 §6). ETABS koşusu henüz yapılmadı; N2 ETABS koşusu tamamlansa dahi "program ETABS ile doğrulandı" denmez.

**Makalede kapsama boşluğu beyanı (öneri cümle; sınırlama bölümü için):**
- EN: "The FEM-based candidate search for the hold-out check (N2) yielded designs for three of the seven pre-specified classes (torsion-governed beam, face-governed top reinforcement, and, under a post hoc reading of the stirrup criterion, shear-governed stirrup spacing). For the remaining four (two column-capacity classes in which gravity governs, wind-governed beam moment, and a two-layer bottom face near the minimum margin), the search found no candidate under the pre-specified definitions, and the definitions were not relaxed; the corresponding behaviours were therefore not checked against ETABS, and conclusions on them are not drawn."
- TR: "Hold-out denetimi (N2) için FEM tabanlı aday araması, önceden tanımlı yedi sınıftan üçü için tasarım üretmiştir (burulma baskın kiriş, üst yüz donatısı baskın kiriş ve etriye ölçütünün sonradan (post hoc) okunmasıyla kesme baskın etriye aralığı). Kalan dört sınıf için (yerçekimi baskın iki kolon kapasitesi sınıfı, rüzgâr baskın kiriş momenti ve alt yüzde iki sıra donatı marjı) önceden tanımlı koşullarda aday bulunamamış, koşullar gevşetilmemiştir; bu davranışlar ETABS ile denetlenmemiştir ve bunlar hakkında sonuç çıkarılmaz."
(Not: A1/A2 sınıflarının adlandırması ve C/E sınıflarının gerekçeleri `N2_CODE_REPORT.md` §4 ile hizalanmalıdır; cümle taslaktır, Critic/IA onayı yok.)

## 3. Dondurma kaydı (doldurulacak; DONDURULMADI)

| Öğe | Değer |
|---|---|
| IA K1–K7 | onaylı 2026-12-02 |
| IA-2 (PCR-Ö3-T3 + ikili kümesi T0 → T3) | onaylı 2026-12-02 |
| IA-3 (PCR-Ö3-AX) | onaylı ve uygulandı 2026-12-02 |
| IA-4 (kampanya bu makinede, `--dop 2`) | onaylı 2026-12-02 |
| IA-5 (resmî WP-8) | onaylı; koşuldu 2026-12-02 (`WP8_ONE_PAGE.md`) |
| IA-7 (GATES_V5 dondurma onayı, Gemini commit sonrası SHA ile) | onaylı 2026-12-02; **geçerlilik koşulu: Gemini commit + bu tablonun doldurulması** |
| T3 `Ex3Model.dll` | `0828f28f…3477` |
| Koşucu `Ex3RunnerT3AX.exe` | `8bcc277f…62e1` |
| İkili/WP-8 commit (zaman damgası) | `bcff70a4004540f146dc5392a8da6f6f279772b0` |
| `EX3_CAMPAIGN_PREREG_v0.3_FINAL.md` SHA-256 + bayt | Gemini commit sonrası doldurulacak |
| `GATES_V5.md` SHA-256 + bayt | YAZILMADI (T-5 IA kararından sonra) |
| Dondurma Gemini commit hash'i | Gemini commit sonrası doldurulacak |
