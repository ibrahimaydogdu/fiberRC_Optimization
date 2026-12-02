# T5_REPORT: T-5 seçenek b + c uygulaması (2026-12-02)

**Etiket:** Claude Code alt ajanı. IA gerçek kullanıcı kararı (2026-12-02): T-5 için **seçenek b VE c ONAYLI** (a: karar verilmedi; öneri 1 = giriş düzeni değişmez, betik düzeni sabit kalır). **ETABS kullanılmadı, git'e yazılmadı, kampanya koşulmadı, `GATES_V5.md` OLUŞTURULMADI, DONDURULMADI.** Hiçbir sayı makale bulgusu değildir; sentetik dosyalar kanıt değildir. "T-1…T-5 çözüldü" denmez (a açık; b ve c uygulandı, ETABS gerçek verisiyle sınanmadı).

## 1. (b) N2 tasarımları için `colnoex` dosyaları (FEM-only, ETABS'ten önce)

**Hangi tasarımlar.** `run2_Fposthoc/runA|runB/N2_CANDIDATES.csv` (iki bağımsız çalıştırma bayt aynı) ve `run1` = `run2`'deki B, D ile aynı x'ler:

| Tasarım | x | Not |
|---|---|---|
| N2-B | `3,0,2,2,2,2,4,0,1,3,0,0` | varsayılan kural |
| N2-D | `4,0,3,0,2,1,1,1,2,1,1,2` | varsayılan kural |
| N2-F | `5,0,3,0,3,3,1,0,1,0,0,1` | **POST-HOC** (IA 2026-12-02; `--fRule posthoc`) |

**Nasıl üretildi.** Mevcut `colnoex` üretim aracı `program_work/Ex3ColNoEx` (V2e; T1 DLL `8ddbb862…`) idi. **Mevcut ikililere dokunulmadı**; `program_work/Ex3ColNoExT3/` yeni kopya (Program.vb orijinalle başlangıçta bayt aynı `213287b0…`; vbproj `DllDir=dll`, T3 DLL kopyası `Ex3Model.dll` `0828f28f…3477`, diğer DLL'ler `Ex3PlanN2/dll` ile bayt aynı). Kopyada üç ekleme: (i) `ad=x` adlandırma (dosya adı/design sütunu `N2-B`), (ii) `--campaign` (K2/K4: `NoNonSwayExemption` AÇIK, `IncludeDD` KAPALI; `prob.Opts` `Ex3PlanN2` ile aynı), (iii) `--campaign` iken ek çıktı `beamvu_<ad>.csv` (aşağıda §2). Ek tanı bayrağı `--flagonly` (yalnız bayrak; üretimde kullanılmaz). `--dop` kavramı yok: araç tek iş parçacıklı, yarım saniye.

Komut: `04_Results/ex3/n2_plan/colnoex_n2/run_colnoex_n2.sh` = `Ex3ColNoExT3.exe files "N2-B=…" "N2-D=…" "N2-F=…" --campaign`. Çıktı: `colnoex_n2/files/`; yeni dosyalar ayrıca betiğin beklediği yola **kopyalandı** (yalnız yeni dosya; mevcut `colnoex_*.csv` ve `v2e/SHA256SUMS.txt` doğrulaması bozulmadı): `04_Results/ex3/v2e/colnoex/colnoex_N2-{B,D,F}.csv`, `04_Results/ex3/v2e/beamvu/beamvu_N2-{B,D,F}.csv`.

**SHA-256** (hepsi `colnoex_n2/SHA256SUMS.txt`'te):

| Dosya | SHA-256 |
|---|---|
| `colnoex_N2-B.csv` | `026d3d090a27c9d21ee71aa3eefe88d12672af7c673560f45cff7431bd59fe74` |
| `colnoex_N2-D.csv` | `4970c0a94264c83d94b694869b0aa1afffb74db796063580710150a1d2792600` |
| `colnoex_N2-F.csv` | `3620eeb01f9782fc2bf377a0f6af531f665377159113c52ac93781285c27867c` |
| `beamvu_N2-B.csv` | `1c026eb837fc6768e33eafebeac94d8675cda50a2d123d1cd5e503c257c985ba` |
| `beamvu_N2-D.csv` | `9d4457c15232830913bfa3935251efd06bfe4d54bb10f78b1077ace4b76d6c37` |
| `beamvu_N2-F.csv` | `f8e5d67f93af2df3ff12c56f594d3f7a063965904edc8fbb0ab47342a4e2bda6` |
| `Ex3ColNoExT3/Program.vb` | `031e1c3f261670cf2f2de90c6e7be6ca6b3ea212459986e534d654928941492b` |
| `Ex3ColNoExT3.vbproj` | `d942c858bbb3141d59bbcbcb456c952d53b601445987f60f8f788072e805369f` |
| `Ex3ColNoExT3.exe` | `1fe5daa76db887144ef504c4d50ab9a32052792dc540f5d9d067d339fbe2cfef` |

**Doğrulamalar (FEM-only; kanıt değil, tutarlılık):**
1. **Regresyon, varsayılan mod:** kopya + T3 DLL, bayrak yok → mevcut `v2e/colnoex/colnoex_{mid,big,ort,n1}.csv` ile **4/4 bayt aynı** (T1 → T3 DLL değişimi, kolon D/C'yi değiştirmedi; `colnoex_n2/regress_default/`).
2. **Muafiyetsiz sütun ↔ bağımsız N2 sınıflandırıcısı:** üç tasarımda `max(prog_dcr_noexempt)` = `N2_CANDIDATES.csv` `critDcG` (B 0,80484025827717; D 0,73606994791345; F 0,74066032381549) **14 hane aynı**; iki bağımsız kod yolu (Ex3PlanN2 `Features` ↔ ColNoEx kopyası).
3. **Belirlilik:** ikinci çalıştırma altı dosyada bayt aynı.
4. **Bayrak duyarlılığı (BULGU):** `--campaign` (bayrak AÇIK), mid ve n1'de eski dosyalardan **farklı** (184/414 satır; yalnız bayrak da aynı sonucu verdi: `--flagonly`), big ve ort'ta aynı. Sebep: bayrak kolon donatısı seçimini değiştirir. **N2-B/D/F için fark yok** (bayrak KAPALI ↔ AÇIK `prog_dcr_noexempt` 0/414 satır farklı; `colnoex_n2/diag_defaultflag/`). Sonuç: N2'de bayrak durumu bu üç tasarımın kolon hücresini etkilemiyor.
5. **ETABS oturumu için uyarı (IA'ya):** mevcut ETABS kurucu `EtabsEx3Dh` (V3a) **T1 DLL `8ddbb862…`** ile derlenmiş ve bayrak/NOEX seçeneği yok (`Ex3DumpT3` NOEX/DD env'i var, ETABS kurucuda yok). B/D/F için donatı aynı kaldığından modeller aynı çıkar (madde 4), ama dondurma kaydındaki "ETABS yazan araç" T3 DLL ile uyuşmaz; bu sapma `GATES_V5` ETABS-oturum sütununa yazılmalı ya da kurucu T3 DLL'e taşınmalı (IA kararı; yapılmadı).

## 2. (c) Betik v2: N2 için V5-KESME B/P00 (VU okuyucusu)

**Dosyalar.** Eski `03_Code_Execution/tools/v5_gate_table.py` **bayt aynı** (`e7ff2e71…c378`, 22 310 bayt). Yeni `03_Code_Execution/tools/v5_gate_table_v2.py`: SHA-256 **`5cddd468b28750289d40a674c5e7589d762eba11b9033c77a8b2f8ce98c41d63`**, 26 016 bayt. Fark `n2_plan/v5_gate_table_v1_v2.diff` (**yalnız ekleme: 0 satır silindi, 44 eklendi**: 6 satır başlık yorumu + 38 satır `T5-c` bloğu; `THR`, diğer tüm kod aynı).

**Okuyucu neye bağlı.**
- ETABS tarafı: mevcut ETABS-DOĞRUDAN çıktı `v2d/etabs/<tasarım>_<P00|P75>/dc_beams_<tag>_G.csv` sütunları `element`, `group`, `etabs_av_s` (eleman zarfı, G oturumu). Yeni ETABS çıktısı yok.
- FEM tarafı: yeni `v2e/beamvu/beamvu_<tasarım>.csv` (`design;combo;element;group;b_mm;h_mm;fc_MPa;vu_end_N;nt_max_N`); `vu_end_N` = G (Gross) kombinasyonda eleman uç istasyonları (x = 0, L) `|V2|` maksimumu; `combo` G01… = Gross kombinasyonların sıra numarası (`EtabsEx3Dg/Dc2.vb` `cname` ile aynı sayaç).
- Formül (Features.vb `AvsEtabs` ile aynı, GATES_V5_READY §2): d = h − 60; Vc = 0,1661·min(√f'c; 8,3)·b·d·max(0; 1 − Nt/(3,5 b h)); φ = 0,75; fyt = 413,685; Av,min = max(0,062√f'c; 0,35)·b/420; Vu ≤ 0,5φVc ise 0, aksi halde max((Vu/φ − Vc)/(fyt d); Av,min). Kombinasyon bazında hesap, eleman zarfı (max) ETABS `etabs_av_s` zarfıyla oranlanır; kapı eski eşik `KESME_B_LO/HI` = 0,98–1,02; Av,min üstü eleman sayısı < 6 ise BOŞ-GEÇİŞ (eski tanım). Hücre: `V5-KESME`, sütun "B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2)", P00 = karar; P75 = `BİLGİ(...)`. Eleman eşleşmezse `GİRDİ-EKSİK` (GEÇTİ sayılmaz).
- **Çapraz kontrol:** beamvu'dan bağımsız Python hesabı ile grup zarfı Av/s ÷ Av,min, `N2_CANDIDATES.csv` `BG1/BG2_avsRatioG` ile **7 hane aynı** (B 3,314824/1,467517; D 2,380553/1,817105; F 2,705988/2,648919).

**Yorum belirsizliği (IA'ya sorulur, seçilmedi uydurulmadı).** V2F n1 E21'de "Vu uç" FEM istasyon kuvvetiydi ve ETABS uç V2 ile birebir olduğu ETABS çıktısından ayrıca gösterilmişti. N2'de aynı eşitlik **ölçülmeden** varsayılıyor; oran ≈ 1 çıkarsa bu dolaylı sınanmış olur, çıkmazsa neden ayrıştırılamaz (Vu mu, sabit mi). Alternatifler: (1) **uygulanan:** FEM uç Vu + ETABS `etabs_av_s` (ek ETABS çıktısı gerekmez); (2) ETABS uç V2'yi doğrudan okuyup formüle vermek (`EtabsEx3Dg --beamtab 1`/`t2diag` benzeri ek tur, N2 için bağımsız bir "Vu" ölçümü sağlar, daha güçlü ama ek ETABS çıktısı ve oturum süresi). IA seçimi: 1 yeterli mi?

**Regresyon (eski ↔ v2, mevcut girdiler):** `T5_REGRESS/`: `--dry` ve gerçek mod, kök `04_Results/ex3`: `V5_GATE_TABLE(_DRY).md` ve `v5_gate_summary(_dry).csv` Betik SHA satırı hariç **aynı**; özet CSV bayt aynı (276 satır); kuru koşu çapraz kontrolleri (V4 ile aynı durum, V2E CD3 sayıları) aynı. (stdout'ta yalnız yazılan yol adı farklı.)

## 3. Sentetik dry-run (T5_SENTETIK_v2; SENTETİK, KANIT DEĞİL)

`T5_SENTETIK/make_synthetic_v2.py`; `root_v2/` (tam), `root_v2_partial/` (kısmi); çıktılar `out_root_v2/`, `out_root_v2_partial/`. Uydurma yuvarlak sayılar; ETABS çıktısı değildir.
- **Tam** (N2-B/D/F × P00/P75 × G/W, colnoex + beamvu var): hatasız; KESME-B: N2-B GEÇTİ (oran 1,000000), N2-D KALDI (oran 0,952381; ETABS Av/s kasıtlı %5 yüksek), N2-F GİRDİ-EKSİK (beamvu'da bir eleman kasıtlı yok); P75 satırları `BİLGİ(...)` önekli; `V5-CD3` A/B hücreleri üretildi. Karar ağacı satırı "B/P00 KALDI → DURDUR" tetiklenebilir (betik yalnız tabloyu yazar, durdurma kararı insan/Critic).
- **Kısmi** (yalnız G/P00): N2-B beamvu yok → **KESME-B hücresi sessizce ÜRETİLMİYOR**; N2-D colnoex yok → **CD3 A/P00 hücresi sessizce ÜRETİLMİYOR**; çökme yok. Bu, (b) dosyalarının zorunlu olduğunu gösterir; gerçek koşuda beklenen hücre sayısı sayılmalı: **her N2 tasarımı için P00'da 1 KESME-B + 1 CD3-A satırı** (3 + 3 = 6). Eksikse koşu "tamam" sayılmaz (b3 uyarı seçeneği uygulanmadı, IA isterse eklenir; yeni SHA).

## 4. Dondurma kaydı için yeni SHA'lar ve durum

`v5_gate_table.py` adayı **değişti: aday artık `v5_gate_table_v2.py` `5cddd468…1d63`** (IA onaylarsa; eski `e7ff2e71…c378` baytları korunmuştur ve v2 ile mevcut girdilerde çıktı aynıdır). Dondurmadan önce kalan: a kararı (öneri 1; N2 ETABS çıktıları `v2d/etabs/N2-X_P00/` düzeninde), yorum seçimi (§2), ETABS kurucu DLL notu (§1 madde 5), Gemini commit.

**Yasak ifadeler:** "T-5 çözüldü", "betik N2 verisiyle sınandı" (yalnız sentetik; gerçek ETABS verisi yok), "N2 doğrulandı", "KESME-B GEÇTİ" (gerçek veri yok).

## 5. ETABS oturumu için IA'ya gerekenler

- **Tasarımlar:** N2-B, N2-D, N2-F (A1, A2, C, E: ARANDI, BULUNAMADI; ETABS'e gitmez). Sıra B, D, F; her biri P00 sonra P75 (N2_PLAN_v2 §8).
- **Çıktı biçimi (betik v2 için):** her tasarım ve PatLLF için `04_Results/ex3/v2d/etabs/<N2-B|N2-D|N2-F>_<P00|P75>/` altında `dc_beams_<tag>_G.csv`, `dc_beams_<tag>_W.csv`, `dc_columns_<tag>_G.csv`, `dc_columns_<tag>_W.csv` (V2d/V3a ile aynı sütunlar; `Dc2.vb` üretir). Kombinasyon adları `G01…` (G oturumu, Gross; W oturumu `W01…`). `combo_map_*` dosyaları beklenir (eşleme kanıtı).
- **Kurucu araç:** mevcut `EtabsEx3Dh` T1 DLL ile (bayrak yok); N2-B/D/F'de donatı aynı çıktığı için model aynı; ya IA bunu kabul edip kayda yazar ya da T3 DLL'li kurucu yapılır.
- **Betik:** `v5_gate_table_v2.py <04_Results/ex3> <çıktı dizini>` (gerçek mod, `--dry` değil); ETABS görülmeden önce bu betik SHA'sı dondurma kaydına girmeli. Karar: ETABS ek tur (alternatif 2) gerekli mi?
