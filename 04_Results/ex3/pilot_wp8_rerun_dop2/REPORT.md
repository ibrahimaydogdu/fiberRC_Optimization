# Ö3 pilot WP-8 yeniden koşu (`--dop 2`): rapor

**Etiket:** ÖN-DONDURMA TEKNİK PİLOTU, FEM-ONLY (ETABS kullanılmadı). Makale bulgusu değildir; kurallar dondurulmamıştır; hiçbir tasarım "optimum" veya "doğrulanmış" değildir. Git'e yazılmadı (Gemini commit eder). Eski klasör `04_Results/ex3/pilot_wp8/` değiştirilmedi.

## 1. Ne koşuldu
- İkili: `pilot_wp8_rerun_dop2/bin/` = `pilot_wp8/bin/` kopyası. `program_work/Ex3RunnerT3/` altında derlenmiş ikili yok (yalnız kaynak + dll klasörü); asıl koşan ikili pilot_wp8/bin idi, o kopyalandı. SHA'lar `pilot_wp8/SHA256SUMS.txt` ile eşleşti (10/10 dosya; `bin_sha_pre.txt` = `bin_sha_post.txt`). Önemli: Ex3Runner T3 d5b1fb9b…0383, Ex3Model.dll (T3) 0828f28f…3477. Koşu günlük başlıkları da aynı SHA'ları yazdı.
- Aşama A: `--method ALL --fibre {0,1} --runs 10 --fes 100 --seed0 1000 --dop 2` (tohum 1001–1010; 80 koşu). Aşama B: `--method {YAKO,BTO,ATO} --fibre {0,1} --runs 3 --fes 1000 --seed0 2000 --dop 2` (tohum 2001–2003; 18 koşu). Komutlar `run_all.sh` içinde; eski koşunun tohum/FE/konfigürasyonuyla aynı, yalnız `--dop 4` → `--dop 2`. (Eski `stageA` komutu eski klasörde kayıtlı değildi; günlük başlığından — 40 koşu/çağrı, 100 FE, tohum dizisi — çıkarıldı; tohumlar ve sonuçlar eşleştiği için doğru çıkarım.)
- Konfigürasyon günlük başlığında eskiyle aynı (NoNonSwayExemption=True; IncludeDD=False; OneDimMove=False; g9Constraint=False; beamAxial/defl=True; 90 TL/kg; fR×1,0).
- Makine bu kez: Intel i5-11400H, 6 çekirdek/12 mantıksal (eski pilot raporundaki Xeon E5-2609/4 çekirdek ile **aynı makine değil**). `--dop 2` uygulandı; tek koşucu süreci.

## 2. Olay kaydı (dürüstlük)
1. İlk başlatmada kabuk komutumdaki yinelenen bir çağrı yüzünden `run_all.sh` iki kez çalıştı (kısa süre 2 süreç, toplam 4 iş parçacığı, ortak günlük). Fark edilir edilmez her ikisi öldürüldü, çıktı `aborted_attempt1_double_launch/` altına **taşındı** (silinmedi; `rm` güvenlik denetimince engellendi), temiz yeniden başlatıldı. Bu klasör analize girmedi. Aynı nedenle `prod_sha_pre.txt` (aynı anda yazan eski bir hash işi yüzünden) bozuk/kısmi yazıldı; 26 geçerli satırın tamamı `prod_sha_post.txt` ile aynı (karşılaştırma aşağıda).
2. Aşama A'da (lifli çağrı) duvar saati ~69 dk atladı (yerel 19:15 → 20:24). İki koşu (ATO fibre run02, YAKO fibre run01) `secPerFE` = 41,75 s/FE (≈ 4 175 s / 100 FE) kaydetti, diğerleri ~0,05 s/FE. Neden bilinmiyor (olası VM/OS duraklaması; kanıt yok). Sonuçlar bit-bit eskiyle aynı kaldı (aşağıda); bu iki koşu süre istatistiğinden çıkarıldı. `stageA_cells.txt` içindeki lifli ATO/YAKO `meanSecPerFE` (4,2) bu yüzden yanıltıcıdır.

## 3. Bit-bit karşılaştırma (eski `dop 4` ↔ yeni `dop 2`)
`compare.py` (çıktı `compare_output.txt`): wallSeconds, secPerFE ve derleme zamanı satırı dışındaki tüm satırlar (Fpen, x, bestFeasible, maxG, governing sayıları, feas/sway özetleri) karşılaştırıldı.

**98/98 dosya birebir aynı** (80 Aşama A + 18 Aşama B); en iyi uygun maliyet dizgesi 98/98 aynı. Fark yok, bu yüzden açıklanacak bir fark da yok. Dop'un sonucu değiştirmediği bu 98 koşu için gözlenmiştir (dop 2 ve 4; `--dop 1` denenmedi; genelleme yok).
- Üretim ikilileri: `Ex3Runner/bin/Release` ve `phase2_bin`, `phase3_bin` SHA'ları öncesi/sonrası aynı (26/26 geçerli ön kayıt satırı eşleşti; bkz. 2.1); koşucu kopyası `bin/` öncesi=sonrası.

## 4. Çıkış kriterleri (`PREREG:56`) yeniden
Sonuçlar eski koşuyla aynı olduğundan (bit-bit) maddeler 1–3, 5, 6 eskiyle aynıdır; yeni dosyalardan (`stageA_cells.txt`, `stageB_cells.txt`) yeniden hesaplandı:

| # | Kriter | Sonuç (yeni koşu) |
|---|---|---|
| 1 | Kutu içi uygun çözüm | VAR, 98/98 koşuda; A: 80/80, B: 18/18 |
| 2 | Kenara yapışma | Eski `edge_adherence.txt` ile aynı (CSV'ler aynı, yeniden türetilmedi); kural değiştirmez |
| 3 | Rüzgâr bağlayıcı mı | Kolon: tüm hücrelerde bağlayıcı; kiriş: bağlayıcı FE = 0 (windBindBeamAny 0) |
| 4 | Kiriş eksenel çekme oranı | **HÂLÂ ÖLÇÜLEMEDİ** (günlükte alan yok; kod/PCR gerekir; AF kuralı karar bekliyor) |
| 5 | Üst kat ötelenme (uygun FE) | En büyük oran 8,3e-4 (B; A: 6,8e-4), eşik 2,0e-3; H/500 aşımı 0; g9 tetiklenmedi |
| 6 | FE hatası | 0 (98/98) |
| 7 | FE başına süre | aşağıda |

## 5. FE başına süre (`--dop 2`, iş parçacığı başına, bu makine)
- Aşama B (1 000 FE, 18 koşu, temiz): ortalama 0,041 s/FE (lifsiz 0,029–0,046, ort. 0,040; lifli 0,031–0,047, ort. 0,041).
- Aşama A (100 FE, 78 temiz koşu; 2 duraklama koşusu hariç): ortalama 0,054 s/FE (kısa koşuda başlatma payı daha büyük).
- Karşılaştırma için eski: 0,22–0,31 s/FE (`dop 4`, Xeon). Süre farkı **makine farkıyla karışıktır**; dop etkisi bu iki koşudan ayrıştırılamaz (aynı makinede dop 2 ↔ 4 ölçülmedi). Toplam hız (dop 2): ≈ 2 / 0,041 ≈ 49 FE/s; B (18 000 FE) duvar saati 7 dk 40 s (17:26:46Z → 17:34:26Z). Kampanya 1,8 M FE (3 yöntem × 2 × 30 × 10 000): ≈ 10 saat (dop 2, bu makine, RAND'sız), 2,4 M için ≈ 13,5 saat; bu **hesaplanmış tahmindir** (FE süresi kampanya x dağılımında değişebilir; makine bağımlı).

## 6. Dosyalar
`run_all.sh`, `bin/`, `stageA/`, `stageB/`, `stageA_summary.csv`, `stageB_summary.csv`, `stageA_cells.txt`, `stageB_cells.txt`, `compare.py`, `compare_output.txt`, `logs/`, `bin_sha_pre/post.txt`, `prod_sha_pre/post.txt`, `aborted_attempt1_double_launch/` (analiz dışı), `SHA256SUMS.txt`.
