# Faz 2 (phase2_bin) ↔ Faz 3 (phase3_bin) bit-bit regresyon (2026-11-24, Claude Code)

Etiketler: ÖLÇÜM = bu oturumda koşuldu/okundu; ÇIKARIM = ölçümden mantıksal sonuç; AÇIK = ölçülmedi.

## Kurulum (ÖLÇÜM)
- İkili: `phase3_bin` kopyası (FemRcModel c1a95951…f5a9, FemCore 8da9dfd2…, RcCore 14f84b75…; SHA256SUMS bu dizinde). Donmuş dizinler değişmedi (kopyadan çalıştırıldı; kopya DLL başlığındaki `built=` tarihi kopya zamanıdır, SHA aynı, `cmp` aynı).
- Koşu: `run_reg.sh 3`: `--onedim 1 --dop 1 --runs 1 --seed0 1000+k --fes 10000 --fr 1.0`, BTO ve ATO × {lifsiz, lifli} × {A, C, ABC} × tohum 1001–1003 = **36 koşu** (flag'ler Faz 2 `run_phase2.sh` ile aynı: A `--derive 1`; C `--predesign 1 --usebox 0`; ABC `--predesign 1 --usebox 1`; `--fibrex0` YOK).
- Referans: arşivlenmiş Faz 2 CSV'leri (`04_Results/phase2/<senaryo>_<kol>/`, tohuma göre eşlenir). `phase2_bin` bu oturumda yeniden KOŞULMADI (kopyası `bin2` hazırlandı, kullanılmadı); referans arşiv CSV'dir, `--dop 8` ile üretilmiş. 16 Kasım regresyonu (`regression_dll`, 6 koşu A lifsiz) phase2_bin'i yeniden koşmadan aynı yolu izlemişti.
- Karşılaştırma (`compare.py`, çıktı `compare_output.txt`): DLL başlık satırı hariç tüm satırlar (meta, maliyet/bileşenler, x vektörü, feas_summary, violation_counts, tam feasible_history) metin olarak eşit; yalnız `run,N` etiketi normalize edildi.

## Sonuç 1: DLL/rho-sınıf/onedim regresyonu (ÖLÇÜM)
**36/36 koşu birebir aynı**: FE sayısı, en iyi maliyet (tam çift duyarlık), x vektörü, ihlal sayıları ve tüm iyileşme geçmişi. Hücreler: BTO/ATO × lifsiz/lifli × A/C/ABC × 3 tohum. Ön tasarım FE'si de aynı (lifsiz 33, lifli 44).
- ÇIKARIM: `--onedim 1` ve `--fibrex0` kapalıyken Faz 3 DLL seti (FemRcModel + FemCore + RcCore) Faz 2 çıktısını bu 36 noktada üretiyor; rho/sınıf türetmesi, PCR-12 modu ve ön tasarım yolu DLL sürümünden etkilenmemiş. Fark yok, dolayısıyla daraltılacak bileşen yok.
- Kapsam dışı: YAKO (koşulmadı; BTO/ATO ana-seri kararı için gerekli değil), 3 tohum dışı tohumlar, ETABS yolu, `--dop 8` ile `--dop 1` eşitliği yalnız bu 36 + önceki 6 noktada dolaylı doğrulandı.

## Sonuç 2: `--fibrex0` kurulum farkı (ÖLÇÜM, tohum 1001, 1 000 FE bütçeli kısa koşu, tüm-boyut hamle, `fx0/`)
| Yöntem | Kol | fibrex0 | ön tasarım FE | x0 maliyeti | koşu FE |
|---|---|---|---|---|---|
| BTO, ATO | C, ABC | 0 | 44 | 1 664 921 | 956 |
| BTO, ATO | C, ABC | 1 | 363 | 1 664 921 | 637 |
- 8/8 koşuda x0 maliyeti aynı (1 664 920,8975715379; ilk uygun FE'de aynı geçmiş girdisi): lifli-kapasiteli ön tasarım yeni bir x0 üretmedi (PCR-13 test bulgusuyla uyumlu).
- Fark yalnızca bütçe: `--fibrex0 1` ön tasarıma **363 − 44 = 319 FE** harcatıyor (önceki notlardaki "~330" yaklaşık; ölçülen 319). 10 000 FE bütçede aranan FE: 9 637 vs 9 956 (%3,2).
- Kayıt: Faz 3 stage 3 BTO lifli C `--fibrex0` yok (44 FE); Faz 3c ATO lifli C/ABC ve BTO lifli ABC `--fibrex0 1` (363 FE). Kapanış kaydı burada ve `PREDESIGN_PROTOCOL.md` eki. Ölçüm, 30 koşuluk hücrelerin sonuç düzeyindeki etkisini (arama yörüngesi) ölçmez: bunun için aynı tohumla tam bütçe koşusu AÇIK.

## Yapılabilir iddialar
1. Faz 3 DLL seti, `--onedim 1` + `--fibrex0` kapalıyken, BTO/ATO × lifsiz/lifli × A/C/ABC × tohum 1001–1003 için Faz 2 arşiv çıktılarını bit-bit (FE, maliyet, x, geçmiş) yeniden üretir (36/36).
2. Faz 2 (tek-boyut) ↔ Faz 3 (tüm-boyut) farkı DLL sürümünden değil `--onedim` bayrağından gelir (A lifsiz için önceki 6/6 ile birlikte).
3. `--fibrex0 1` bu problemde x0'ı değiştirmedi (maliyet düzeyinde), yalnız 319 FE tükettirdi.

## Yapılamaz iddialar
- "Tüm 30 koşu/tohum bit-bit aynı" (yalnız tohum 1001–1003 ölçüldü).
- "phase2_bin yeniden koşuldu" (referans arşiv CSV).
- "fibrex0 sonuçları etkilemedi" (yörünge/medyan etkisi ölçülmedi; yalnız x0 ve FE sayısı).
- YAKO için regresyon; ETABS yolu için regresyon.
- x0 *vektörü* eşitliği doğrudan karşılaştırılmadı (maliyet + ilk geçmiş girdisi aynı; vektör CSV'de x0 olarak kayıtlı değil).

## AÇIK
Aynı tohumla tam bütçe `--fibrex0 0/1` yörünge karşılaştırması (lifli C, ATO/BTO); gerekirse phase2_bin'in 36 noktada yeniden koşusu (≈ 3,5 saat).
