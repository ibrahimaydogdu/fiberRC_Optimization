# Resmî WP-8 turu: hazırlık notu (2026-12-02; HAZIRLANDI, KOŞULMADI)

**Durum: betik hazır, resmî tur koşulmadı.** Dayanak: IA-5 onaylı (IA, 2026-12-02) ve `EX3_CAMPAIGN_PREREG_v0.3.md` (dondurulmadı). Resmî tur, ikili kümesi **Gemini commit'iyle dondurulduktan SONRA** koşulur (IA-5 + prereg v0.3); IA-7 (GATES_V5 dondurma) ve IA-4 (kampanya makinesi) bu tur için ön koşul değildir ama aynı commit'e girmesi önerilir. Hiçbir sayı makale bulgusu değildir; bu klasörde henüz sonuç yok. Yazar: Claude Code alt ajanı.

## 1. Koşu tanımı (`run_wp8_official.sh`)
- 100 FE; YAKO, BTO, ATO, RAND (`--method ALL`) × lifsiz (`--fibre 0`) / lifli (`--fibre 1`) × 10 koşu; tohum `--seed0 4000` ⇒ 4001–4010 (prereg v0.3 §3 madde 5: resmî WP-8 öneri kümesi; pilot A 1001–1010, B 2001–2003, regresyon 3001–3003, AX ölçümü 6001–6002 ile ayrık). Toplam 80 koşu, 8 000 FE.
- `--dop 2` (çekirdek kuralı: yarıyı aşmaz; ek paralellik yok). `--noex 1` (K2 AÇIK), `--dd 0` (K4 KAPALI), `Ph8Enabled` varsayılan (K1), 90 TL/kg, fR ×1,0 (varsayılanlar; günlük başlığı bayrakları yazar).
- Koşucu: `Ex3RunnerT3AX.exe` (PCR-Ö3-AX günlüğü; `v3c_ax/bin_ax`) + T3 DLL kümesi. ETABS kullanılmaz. Süre tahmini: 8 000 FE, dop 2, bu makinede ≈ 0,03–0,055 s/FE ⇒ ≈ 2–4 dakika; pilot makinesi hızında (≈ 0,27 s/FE) ≈ 18 dakika (hesaplanmış; ölçülmedi).
- Çıktı: `out/` (CSV), `logs/` (`start/end`, `frozen_commit.txt`, `csv_SHA256SUMS.txt`). Resmî turun tek sayfa özeti (pilot çıkış kriterleri: kutu içi uygun çözüm, kenara yapışma, rüzgâr bağlayıcı, **kiriş eksenel çekme oranı (PCR-AX alanı)**, üst kat ötelenme, FE süresi) tur bittikten sonra yazılır; önceki teknik pilot (tohum 1001–1010 / 2001–2003, `pilot_wp8*`) kayıt olarak ikame edilmez.

## 2. Koşmadan önce gerekli ön koşullar (betik bir kısmını zorlar)
| # | Ön koşul | Nasıl doğrulanır |
|---|---|---|
| 1 | IA-2 onayı (PCR-Ö3-T3 + ikili kümesi T0 → T3): **verildi 2026-12-02** | `IA_ACTION_LIST.md` |
| 2 | IA-3 (PCR-Ö3-AX): **verildi 2026-12-02; uygulandı** | `v3c_ax/REGRESS_AX.md` |
| 3 | IA-5: **verildi 2026-12-02** | `IA_ACTION_LIST.md` |
| 4 | **Gemini commit hash'i** (ikili kümesi + prereg v0.3 + bu betik + `v3c_ax/bin_ax` dondurma commit'inde) | `FROZEN_COMMIT=<hash> bash ./run_wp8_official.sh`; betik `git cat-file -e` ile commit varlığını (salt okunur) kontrol eder; hash verilmezse çıkar (denendi: reddeder) |
| 5 | İkili SHA-256'ları `EXPECTED_SHA256.txt` ile aynı | betik her dosyayı doğrular; uyumsuzlukta DURUR |
| 6 | Koşu sırasında IDE açık, makine uyumaz (HANDOFF "Operasyon notu 2026-11-10") | elle |

## 3. Gerekli SHA'lar (T3 + AX; `EXPECTED_SHA256.txt`, dondurma kaydına yazılacak)
| Bileşen | SHA-256 |
|---|---|
| `Ex3RunnerT3AX.exe` (**yeni koşucu SHA'sı**; prereg v0.3 §2 "Koşucu" satırının değeri) | `8bcc277ff906fab3dc1666d74f9f407553f648af8898e9238a6f76fa1b8362e1` |
| `Ex3Model.dll` (T3, K7 IA onaylı) | `0828f28fe8f91e9227ea211b805605fb2530d25c5554ff40fd02a3e181a23477` |
| `FemCore.dll` | `8da9dfd2e9d6f74e992c0ccbf4dbc5b742500ba1876725623db4503a11c9c0c8` |
| `RcCore.dll` | `14f84b7552de4020dd653cde19a5e7ccf258b0afa491f6f0be476751a6bdbeef` |
| `FemRcModel.dll` | `c1a95951560715777d137be63ebf313102f69dd6e772265eb42ff850b228f5a9` |
| `Ex2Model.dll` | `f7207d660edbf8f1542d2671bc0b9b33ee72d2ba83bc9f21cb122fcf23c666bb` |
| `MathNet.Numerics.dll` | `85cbaa2c0a37b8d5517c33930027be26c53df056abc89bf6e7718693720ba254` |
| `System.ValueTuple.dll` | `ad95c2b972a0bdd45513e26813ecd397b9cc557e66e9fe26ce5633a695c41d1a` |

Notlar: (a) prereg v0.3 §2'de koşucu olarak yazılı `Ex3RunnerT3.exe` (`d5b1fb9b…`, AX'siz) artık **koşucu olarak yeni `Ex3RunnerT3AX.exe` ile değişir** (PCR-AX uygulandı); `EX3_CAMPAIGN_PREREG_v0.3.md` baytları bu çalışmada DEĞİŞTİRİLMEDİ, güncelleme dondurma kaydına/v0.3 son metnine Gemini commit sonrası yazılır (C-2). (b) `Deterministic=true` derlemesi yol/SDK farkında farklı SHA verebilir: dondurulan SHA, commit'teki ikilinin SHA'sıdır; ikili yeniden derlenirse SHA yeniden ölçülür ve bu dosya güncellenir. (c) `EXPECTED_SHA256.txt` ikili klasöründen (`v3c_ax/bin_ax`) üretilmiştir; `.pdb`/`.config` kapsam dışıdır.

## 4. Gemini'ye talep (git yalnız Gemini)
`03_Code_Execution/program_work/Ex3RunnerT3AX/` (kaynak; `bin/`, `obj/` hariç), `…/Ex3RunnerT3AX.Tests/` (kaynak), `04_Results/ex3/v3c_ax/` (ikili + regresyon), `04_Results/ex3/wp8_official/`, değişen `PROGRAM_CHANGE_REQUESTS.md`, `IA_ACTION_LIST.md`, `HANDOFF.md`, ve (önceki) v0.3 dosyaları aynı dondurma commit'ine alınır; commit hash'i `FROZEN_COMMIT` olarak iletilir. Hash gelince: `cd 04_Results/ex3/wp8_official && FROZEN_COMMIT=<hash> bash ./run_wp8_official.sh` (Claude koşar; IA-5 onaylı).
