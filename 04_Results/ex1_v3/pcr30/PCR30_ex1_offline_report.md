# PCR-30 çevrimdışı tolerans analizi, Ö1 (863 kayıtlı T = 0 tasarım) — 2026-11-23

Etiket: PROGRAM (çevrimdışı değerlendirme); ETABS kullanılmadı; optimizasyon yeniden koşulmadı; donmuş ikililer/kaynaklar değişmedi. Girdi: iç Critic (`Review_Round_PCR30_ic.md`) madde 4 ve dış hakem görüş 3(e). Çıktı kayıtlı havuz içindir: **"tolerans maliyeti %X artırdı" cümlesi YASAK**; yalnız "kayıtlı 863 tasarım içinde en ucuz kalan tasarımın maliyeti" denir (yeniden arama sonucu bilinmez, düşük de olabilir).

## 1. "Marj" tanımı kodda doğrulandı (iç Critic madde 4)
- `margins/all_T0_margins.csv` sütunları `Ex1Margins` (`program_work/Ex1Margins/Program.vb`, `batch/run_one.sh`) çıktısının 5. alanıdır: **marj = −g** (`(-mx.Item2)`), g = en kritik öğenin HAM göreli kısıt değeri.
- SCWB: `Checks.vb` satır 19 ve 115: **g = 1,2 ΣMb / ΣMc − 1** (göreli). JT: g = Ve/Limit − 1 (satır 207). Q: g = Q/0,05 − 1 (`Ex1Margins`). Yani marjlar GÖRELİDİR ve V3 sapmasıyla aynı ölçektedir; v1 tarama doğru ölçeği kullanmıştı.
- **İnce fark (düzeltme):** V3 SCWB sapması δ = program/ETABS − 1, ORAN ΣMc/ΣMb üzerindedir (g'nin tersi, 1,2 çarpanı hariç). Program oranı ETABS'ten (1+δ) kat büyükse ETABS geçişi için gerekli program marjı **δ/(1+δ)**'dir; v1 betiği (ve PCR-30a metni) `marj ≥ tol` kullanıyordu (tol = 0,03 ⇒ 0,0300; kesin form 0,0291). v1 biçimi **biraz muhafazakârdır** (fark ≈ tol²/(1+tol) ≈ 0,0009). İki biçim birlikte verildi: **FORM A (marj ≥ tol, PCR-30a metni), FORM B (marj ≥ tol/(1+tol), kesin)**. Bu bir ÇIKARIMdır (V3'te sapma işaret/ölçek tanımı `V3_REP_summary` satır 95: "program/ETABS − 1, güvensiz yön +"; ΣMnc/ΣMnb); ETABS tarafı bu görevde yeniden okunmadı.
- Q'nun V3 sapması göreli yüzdedir (0,011–0,031 %; `V3_REP_summary` satır 97), marj göreli: tol = 0,0005 ≈ 1,6 × maks. gözlem (tutarlı). JT'nin `JS` sütunu **donmuş (legacy) JT tanımıdır**, PCR-29a okumasından ayrıdır.
- Araç: `tools/pcr30_tol_offline_v2.py` (yeni; v1 `pcr30_tol_offline.py` kayıtlı SHA ile bırakıldı). Çıktı: `scwb_js_q_scan.csv`.

## 2. SCWB / JT / Q taraması (v2; FORM A / FORM B)
Maliyet sütunu: tolerans uygulanınca kayıtlı havuzda KALAN tasarımların en ucuzu (TL) ve taban en ucuzuna göre artış. Taban: lifsiz 408 tasarım 1 386 277,29 TL; lifli senaryo 455 tasarım 1 392 753,22 TL.
| Senaryo | Lifsiz kalan (A / B) | Lifsiz en ucuz; Δ% | Lifli kalan (A / B) | Lifli en ucuz; Δ% |
|---|---|---|---|---|
| SCWB 0,03 | 303 / 306 | 1 392 240,35; +0,43 | 324 / 327 | 1 392 753,22; 0,00 |
| SCWB 0,05 (duyarlılık) | 193 / 219 | 1 400 374,39; +1,02 | 223 / 246 | A: 1 398 569,72 (+0,42); B: 1 392 753,22 (0,00) |
| JT 0,03 | 408 / 408 | aynı; 0 | 455 / 455 | aynı; 0 |
| Q 0,0005 | 390 | aynı; 0 | 442 | aynı; 0 |
| **ÖNERİLEN: SCWB 0,03 + JT 0,03 + Q 0,0005** | 293 / 294 | 1 392 240,35; +0,43 | 314 / 317 | 1 392 753,22; 0,00 |
| Üst duyarlılık SCWB 0,05 + JT 0,05 + Q 0,01 | 79 / 94 | 1 400 374,39; +1,02 | 108 / 126 | 1 398 569,72; +0,42 |
Okuma (ÇIKARIM): iki biçim arasında en ucuz kalan tasarım değişmez (yalnız eleme sayıları birkaç tasarım değişir). v1 ile çelişki yok. Lifli senaryo sütununun lifli/lifsiz yorumu YAPILAMAZ (Faz 3: lif çoğunlukla 0).

## 3. Av/s toleransı (0,075) — ölçüldü (ilk kez)
Araç: `program_work/Ex1ShearTol/` (yeni klasör; `Ex1ShearFix/bin/Run/FemRcModelFix.dll` salt-okunur, **iki legacy bayrağı True = donmuş kural**; `cost_eval` kayıtlı maliyetle 863/863 bit-bit aynı, T_eval = 0). Yöntem: gerekli Av/s × (1+tol) (DEM: yalnız talep kısmı, Av,min tabanı korunur; ALL: Av,min dahil, üst sınır); aralık programın kendi kuralıyla yeniden seçilir (taban 50 mm, ACI sınırları), etriye kütlesi eleman bazında programla aynı formülle yeniden hesaplanır, ΔC = Δkg × RebarPerKg(12); sınır kontrolü: av/Av_req < 50 mm (C1d) T > 0 yapar. Ezilme g tol ile ölçeklenmez.
| Tol | Varyant | maliyeti artan tasarım | maks. ΔC | C1d ihlali (T > 0) |
|---|---|---|---|---|
| 0,05 / 0,075 / 0,10 | DEM ve ALL | **0 / 863** | **0 TL (0,000 %)** | **0 / 863** |
`avs_tol_per_design.csv` (863 satır), `avs_tol_summary.csv`.
**Neden sıfır (ÇIKARIM, kayıttan kontrollü):** 3 452 kiriş grubunun TÜMÜNDE seçilen sargı aralığı ACI üst sınırında (min(d/4, 6 db = 120, 150) ile aynı; talep belirleyici değil). Kullanım `bounds_groups.csv` (28a/29a kopyası, T = 0 üst sınır testi): BASE sargı u maks. 0,839 (⇒ talebe göre sağlanan Av/s ≥ %19,2 fazla), orta bölge 0,655; yani tol ≤ %19 aralık/maliyeti değiştirmez. Eşik tol (u(1+tol) = 1): BASE 0,192 · GRAV 0,169 · SC (÷ 0,889) 0,059 · ALL (birleşik) 0,040 (`avs_tol_feasibility_bound.csv`). 0,075 > 0,059 ve > 0,040 olduğundan SC/ALL varyantlarında 3 grup (sargı bölgesi; hangi tasarımlar olduğu ayrıştırılmadı) u(1+0,075) > 1 olur: bu varyantlar zaten ÷ 0,889 ölçeğini (≈ +%12,5) içerir; **0,889 ölçeği ile 0,075 toleransını üst üste bindirmek aynı sapmayı iki kez saymaktır**, yığılmaz.
**Sonuç/yorum sınırı:** FEM'de Av/s toleransı kayıtlı havuzda maliyet ve uygunluk bakımından görünmezdir; bu, V3-B2(i) (gravite Av/s program/ETABS 0,930–1,000) KALDI durumunu etriye kapasitesi bakımından zaten karşılanmış gösterir (sağlanan Av/s ≥ gerekli × 1,19), ama kapının neyi karşılaştırdığı (gerekli mi sağlanan mı) açık değilse kapı sonucu tolerans ile "geçirilemez". Bu bir tanım/yorum işidir, tolerans işi değildir (PCR-28 (b)–(d) açık). Av/s tol'ü eklemek bu havuzda "ucuz" demek DEĞİL, "etkisiz" demektir.

## 4. Birleşik etki (kayıtlı havuz)
Av/s 0,075 maliyet/uygunluk etkisiz olduğundan SCWB 0,03 + JT 0,03 + Q 0,0005 + Av/s 0,075 birleşimi §2 önerilen satırıyla aynıdır: lifsiz +%0,43 (1 392 240,35 TL), lifli 0,00 (kayıtlı havuz; Faz 3'ün lif = 0 baskınlığı yorumu ayrıca kısıtlar).

## 5. Sınırlar ve yasaklar
- 863 tasarım yalnız optimizasyonun bulduğu noktalardır; tolerans altında yeni arama başka yerde optimum bulabilir (daha ucuz da olabilir); "optimum değişmez / tolerans maliyeti %0,4" YASAK.
- ÷ 0,889 ve δ değerleri 5 tasarımdan türetilmiştir (genel değil); tol, kapı eşiğine göre ayarlanmamıştır.
- B3 (Av/s deprem, 0,581–3,504) tolerans kabul etmez ve KALDI kalır; CD2 Ö1'de tol gerektirmez (0,982–0,996 GEÇTİ).
- Sonuçlar tanım/kimlik testidir (aynı kabuller); "bağımsız doğrulama" değil. Ana metne giriş yok.

## Dosyalar
`scwb_js_q_scan.csv`, `avs_tol_per_design.csv`, `avs_tol_summary.csv`, `avs_tol_feasibility_bound.csv`, `SHA256SUMS.txt`. Araçlar: `tools/pcr30_tol_offline_v2.py`, `program_work/Ex1ShearTol/{Program.vb,Ex1ShearTol.vbproj}` (derleme `dotnet build -c Release -o bin`; çalıştırma `bin/Ex1ShearTol.exe --list 04_Results/ex1_v3/selection/all_runs.csv --out 04_Results/ex1_v3/pcr30/avs_tol_per_design.csv --dop 6`; 863 satır ≈ 1 dk).
