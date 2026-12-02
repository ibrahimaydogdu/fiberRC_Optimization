# PCR-Ö3-AX: kodlama, birim test, bit-bit regresyon ve ölçülebilirlik (2026-12-02)

**Etiket: FEM-ONLY ÖLÇÜM. ETABS KULLANILMADI. Hiçbir sayı makale bulgusu değildir; "optimum", "doğrulandı", "kurallar donduruldu" denmez.** Yazar: Claude Code alt ajanı. Git'e yazılmadı (Gemini commit eder). IA onayı: IA-3, 2026-12-02 (gerçek kullanıcı mesajı, görev metninde iletildi). Tüm koşular `--dop 1` (regresyon) ve `--dop 2` (ölçüm); çekirdek sınırı aşılmadı.

## 1. Ne yapıldı (kapsam)
- **Yalnız koşucu günlüğü.** DLL (`Ex3Model.dll` T3 `0828f28f…3477`) ve çekirdek DLL'ler bayt aynı; hesap, rastgele sayı akışı, arama akışı değişmedi.
- **Kaynak konumu (açık beyan):** mevcut `program_work/Ex3RunnerT3/` ve üretim ikilileri **DEĞİŞTİRİLMEDİ** (`Ex3RunnerT3/Program.vb` SHA-256 `1635f0cd…70fa` öncesi/sonrası aynı). Değişiklik **yeni kopya klasörde**: `program_work/Ex3RunnerT3AX/` (`Program.vb` = `Ex3RunnerT3/Program.vb` + günlük alanları; yeni `AxRatio.vb`; DLL'ler pilot `bin/` ile SHA eşit). Nihai kaynak değişikliği Ex3RunnerT3 içinde DEĞİLDİR; kampanya koşucusu olarak `Ex3RunnerT3AX` kopyası önerilir (IA-4/IA-7 ile). Geri alma: `Ex3RunnerT3AX`, `Ex3RunnerT3AX.Tests`, `04_Results/ex3/v3c_ax`, `wp8_official` silinir.
- **Tanım (PCR metni aynen):** `axRatio_g = NtMax_g / (0,9 · fy · (AsTop_g + AsBot_g))`; fy = `BeamDesignGravity.Fy` = 420 MPa (kodda sabit, test AX0); NtMax N, As mm² (grup tasarımının sağladığı donatı, burulma `AlHalf` dâhil); eşik **%2** (`> 0,02` ihlal; tam 0,02 ihlal sayılmaz, test AX3a). As sonlu değil / ≤ 0 (kesit yetersiz) ise oran tanımsız (NaN), özetlere girmez; `undefinedGroupFE` sayacında raporlanır.
- **Günlük alanları (PCR "Ne ölçülür" i–v):**
  - `beamAxial_summary,...`: `axMaxFeasible` (i, grup + max; yalnız T = 0 FE), `axMaxAll` (ii, tüm FE), `NtMaxKN_all` (iii, kN), `feasibleOver2pct` (iv, uygun FE'lerde herhangi bir grupta oran > 0,02), `undefinedGroupFE`, `axLogFail` (günlük hesabı istisna sayacı; arama akışına yayılmaz, `Try/Catch`).
  - `bestFeasible_axRatio,BG1=...(NtMaxKN=...),BG2=...` (v, en iyi uygun tasarım).
  - `--evalonly` çıktısında `beamAxial,<grup>,NtMaxKN,..,AsTop,..,AsBot,..,axRatio,..,over2pct,..` satırı.
  - Başlık: `# ...; axRatioLog=PCR-AX` (seçenek satırına eklendi).

## 2. Eksenel çekme işaret kuralı: koddan gösterim (uydurma yok)
1. `FemCore/FemDesignDriver.vb:20-21` yorumu: istasyon kuvvetleri "rows N **(tension +)**, V2, V3, T, M2, M3"; `Res(j) = {SF(0), …}` ile `SF(c) = -f(c)` (kesilen parçanın I-ucu dengesi).
2. `Ex3ModelT3/Design3D.vb:83-91` `GroupTension`: `nt = Math.Max(nt, s(0) * 1000.0)`; başlangıç 0 ⇒ yalnız **çekme (N > 0)** birikir, basınç yok sayılır; kN → N (×1000).
3. **Birim test (Ex3RunnerT3AX.Tests, `unit_tests_AX.txt`): 12 PASS, 0 FAIL.** AX1a: tek elemanlı çubuk, serbest uçta +X (uzaklaşan) 100 kN ⇒ 9 istasyonun tümünde N = +100 (çekme +); AX1b: −60 kN (basınç) ⇒ N = −60. AX2a: sahte `Analysis3D` (T18b yöntemi): BG1'de +100 kN ve −80 kN ⇒ `GroupTension` = 100 000 N; yalnız −5 kN ⇒ 0. AX2b: 100 000 / (0,9 · 420 · 1500) = 0,176367 (elle). AX2e: As sonsuz/0 ⇒ NaN. AX3a–c: eşik ve "yalnız uygun FE" birikimi. AX4: gerçek `Ex3Problem.Evaluate(xMid)` sonucunda her grup için oran fonksiyonu = elle formül (xMid'te NtMax = 0 ⇒ oran 0). İşaret yorumu `Ex3ModelT3.Tests` T18a/T18b ile bağımsız olarak da kayıtlıdır (182 PASS).
4. Sınırlama: sentetik testler işaret kuralını ve oran formülünü doğrular; gerçek çerçevede çekme kuvveti oluşup oluşmadığı §5 ölçümüyle (aşağıda) görülür.

## 3. Bit-bit regresyon (yeni koşucu ↔ AX'siz T3-kapalı)
- Referans: pilotun `Ex3RunnerT3.exe` `d5b1fb9b…0383` (AX'siz), yeni: `Ex3RunnerT3AX.exe` `8bcc277f…62e1`; ikisi de DLL'ler `bin_ref/` ve `bin_ax/` (SHA tabloları aşağıda). Bayraklar kapalı (`--noex 0 --dd 0`; PREREG v0.3 §4(d) referansı), `--dop 1`, YAKO/BTO/ATO × lifsiz/lifli × `--runs 3 --seed0 3000` (tohum 3001–3003) × 200 FE = **18 koşu / taraf**. Koşu: 11:52:42Z–11:56:31Z (`regress_start.txt`, `regress_end.txt`).
- Karşılaştırma (`cmp_ax.py`, çıktı `cmp_ax_output.txt`): başlık (`#`) satırları, `method,…wallSeconds,…secPerFE,…` süre alanları ve YENİ alan satırları (`beamAxial_summary`, `bestFeasible_axRatio`) hariç **tüm satırlar** (`Fpen`, `cost`, `x`, `maxG`, `bestFeasible_*`, `feas_summary`, `sway_summary`, `errors`, `violation_counts`, `governing_counts*`, `feasible_history`, tam `history_FE` dizisi) normalize SHA-256 özetiyle karşılaştırıldı.
- **Sonuç: 18/18 koşu AYNI, 0 fark.** Yeni alan satırı AX tarafında her dosyada 1 kez var, referansta 0 (karşılaştırma önemsiz-eşit değildir). Hata sayacı (`errors`) hepsinde aynı; `axLogFail` = 0.
- `--evalonly` (v3b_regress `designs/d1…d6`, `ev_ref/` `ev_ax/`): `#`, `wallSeconds` ve yeni `beamAxial,` satırları hariç çıktı **6/6 aynı**.
- Sınırlamalar: 200 FE ve 3 tohum (PCR/PREREG ölçütü ≥ 3 tohum); `--dop 2` altında paralel koşuda bayt eşitliği ayrıca denenmedi (`--dop 1` ölçütü); `Deterministic=true` derlemesi aynı kaynak + aynı yolda aynı SHA verir, farklı yolda verebilir (kampanya ikilisi dondurma commit'inden alınır).

## 4. SHA-256 kayıtları
| Öğe | SHA-256 |
|---|---|
| `Ex3RunnerT3AX.exe` (Release net472, UseAppHost=false, `Deterministic`) | `8bcc277ff906fab3dc1666d74f9f407553f648af8898e9238a6f76fa1b8362e1` |
| `Ex3Model.dll` (T3, değişmedi) | `0828f28fe8f91e9227ea211b805605fb2530d25c5554ff40fd02a3e181a23477` |
| `FemCore.dll` / `RcCore.dll` / `FemRcModel.dll` / `Ex2Model.dll` / `MathNet.Numerics.dll` / `System.ValueTuple.dll` | `8da9dfd2e9d6f74e992c0ccbf4dbc5b742500ba1876725623db4503a11c9c0c8` / `14f84b7552de4020dd653cde19a5e7ccf258b0afa491f6f0be476751a6bdbeef` / `c1a95951560715777d137be63ebf313102f69dd6e772265eb42ff850b228f5a9` / `f7207d660edbf8f1542d2671bc0b9b33ee72d2ba83bc9f21cb122fcf23c666bb` / `85cbaa2c0a37b8d5517c33930027be26c53df056abc89bf6e7718693720ba254` / `ad95c2b972a0bdd45513e26813ecd397b9cc557e66e9fe26ce5633a695c41d1a` |
| Referans `Ex3RunnerT3.exe` (pilot, AX'siz; değişmedi) | `d5b1fb9b417f00aacf70c9eeb9b00031374e39ffb9c84b2b71479dbaf6970383` |
| `Ex3RunnerT3AX/Program.vb` | `84b64a8a89235470c902f2878efe28d7816ee281e5d805d00950792a51efc54b` |
| `Ex3RunnerT3AX/AxRatio.vb` | `796feceed204a3073459ae84e243ed54c739b9e40da1c8c08832ec7eb2c5188a` |
| `Ex3RunnerT3AX/Ex3RunnerT3AX.vbproj` | `3e9e9067fe279e44f1ffe87e6c22d7e96a44ade8e4d4a7c369b3fa00e106ae04` |
| `Ex3RunnerT3AX.Tests/Program.vb` | `a50b31399671b87abf601959432a65bfb6e1fe6fc97e8e02a7c48c3d6d29b38a` |

Tam dosya listesi: `bin_ax_SHA256SUMS.txt`. Kaynak farkı (`diff`, CRLF normalize): 23 satır eklenir/değişir, hepsi günlük (RunLog alanı + `AxGroups`, `PrintResult` satırı, iki çıktı satırı, seçenek satırı eki, yorum satırı); optimizasyon/yörünge kodu aynı.

## 5. Pilot çıkış kriteri "kiriş eksenel çekme oranı" artık ölçülebiliyor mu? EVET (ölçüm; resmî WP-8 DEĞİL)
- Kısa koşu: `Ex3RunnerT3AX.exe --method YAKO|BTO|ATO --fibre 0|1 --runs 2 --fes 100 --seed0 6000 --dop 2 --noex 1 --dd 0` (K2 AÇIK/K4 KAPALI; tohum 6001–6002, resmî kümeler ile ayrık), 12 koşu, 1 200 FE, çıktı `measure/`. **Bu bir ölçüm denemesidir; resmî WP-8 (IA-5, tohum 4001–4010, dondurulmuş ikili) değildir, kayıt sayılmaz.**
- Ölçüm: 12/12 koşuda `axMaxFeasible` BG1 = BG2 = 0, `axMaxAll` = 0, `NtMaxKN_all` = 0 (tüm FE'lerde), `feasibleOver2pct` = 0; `bestFeasible_axRatio` BG1 = BG2 = 0 (NtMaxKN = 0); `axLogFail` 0. `undefinedGroupFE` 14–36 (As sonlu olmayan, kesit yetersiz grup-FE; oran tanımsız ve hariç).
- Yorum sınırı: bu örneklemde (12 × 100 FE, 6 tohum çifti; ve `--evalonly` 6 tasarım) çekme > 0 hiç oluşmadı ⇒ ölçülen oran 0 ≤ %2. **Bu "ihmal edilebilir" etiketi için pilot kriterinin ölçümüdür, genelleme değildir:** resmî WP-8 turunda (dondurulmuş ikili, 80 koşu) aynı alanlar yeniden raporlanır. Günlük N'nin tam 0 mı yoksa basınç mı olduğunu ayırt etmez (yalnız çekme tutulur); sert diyafram beklentisi (`EX3_SPEC.md` §5.1) ve FEM `NtMax` ↔ ETABS kiriş eksenel kuvveti karşılaştırması ETABS oturumu işidir (PCR test planı madde 5, kapsam dışı).
- Pilot kriterinde bu ölçüm "çekme oranı ≤ %2 ⇒ ihmal edilebilir, aksi hâlde AF kuralı" kararını mümkün kılar; karar IA'dadır.

## 6. Yapılabilir / yapılamaz
| Yapılabilir (FEM, etiketli) | Yapılamaz |
|---|---|
| "AX günlüğü, DLL ve arama akışını değiştirmeden, T3-kapalı ile 18/18 koşuda bayt eşit" | "AX kampanya sonucunu hiç etkilemez" (yalnız 200 FE, 3 tohum, `--dop 1` ölçüldü) |
| "kısa ölçümde uygun FE'lerde en büyük oran 0" | "kiriş eksenel çekmesi ihmal edilebilir" (resmî WP-8 ve ETABS V2-a öncesi) |
| "işaret kuralı (çekme +) FEM ve `GroupTension` düzeyinde birim testle gösterildi" | "ETABS ile uyumludur" |

## 7. Dosyalar (`04_Results/ex3/v3c_ax/`)
`bin_ref/`, `bin_ax/`, `bin_ax_SHA256SUMS.txt`, `run_regress.sh`, `out_ref/`, `out_ax/`, `cmp_ax.py`, `cmp_ax_output.txt`, `ev_ref/`, `ev_ax/`, `measure/` + `measure_stdout.txt`, `unit_tests_AX.txt`, `stdout_*.txt`, `stderr_*.txt` (boş), `regress_*.txt`. Kaynak: `03_Code_Execution/program_work/Ex3RunnerT3AX/`, `…/Ex3RunnerT3AX.Tests/`.
