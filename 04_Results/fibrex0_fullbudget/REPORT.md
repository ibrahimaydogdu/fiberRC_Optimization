# `--fibrex0 0` ↔ `--fibrex0 1` aynı tohum, tam bütçe (10 000 FE) karşılaştırması (2026-11-25, Claude Code)

Etiketler: ÖLÇÜM = bu oturumda koşuldu; ÇIKARIM = ölçümden mantıksal sonuç; AÇIK = ölçülmedi.

## Kurulum (ÖLÇÜM)
- İkili: `phase3_bin` kopyası `bin3` (FemRcModel c1a95951…f5a9, FemCore 8da9dfd2…, RcCore 14f84b75…, Ex1Runner 5be1f2f5…; `SHA256_bin.txt`). Donmuş dizin değişmedi.
- Komut (`run_fx.sh`): `--method {BTO,ATO} --fibre 1 --runs 1 --fes 10000 --fr 1.0 --dop 1 --seed0 1000+k --derive 1 --predesign 1 --usebox {0:C,1:ABC} --fibrex0 {0,1}`; **`--onedim` yok** (tüm-boyut, Faz 3c ana serisi ile aynı bayraklar).
- Kapsam: BTO, ATO × lifli × C, ABC × tohum **1001–1003** × 2 bayrak = **24 koşu** (planlanan 5 tohum/40 koşu, 35 dk/koşu ölçümüyle ≈ 6 saat çıktığı için 3 tohuma indirildi; 1004–1005 koşulmadı). 4 paralel, ETABS yok.
- Çıktı: `out/`, `paired_final.csv`, `fe_median_curves_totalFE.csv`, `fe_median_curves_searchFE.csv`, `summary.txt`, `traj_check_output.txt`, `SHA256SUMS`.

## Sonuç 1: arama yörüngesi (ÖLÇÜM)
- 12/12 çiftte (4 hücre × 3 tohum) `--fibrex0 1` iyileşme geçmişi, `--fibrex0 0` geçmişinin arama-FE 9 637'de kesilmiş haline **birebir eşit** (`traj_check.py`). Ön tasarım x0 maliyeti de aynı (1 664 921).
- ÇIKARIM (yalnız bu 12 çift): iki bayrak aynı arama yörüngesini üretir; fark yalnız arama bütçesinin 9 956 → 9 637 FE'ye (−319) düşmesidir. Toplam FE her iki kolda 10 000 (ön tasarım 44 vs 363).

## Sonuç 2: nihai maliyet farkı, eşli tohum (ÖLÇÜM; fark = (fx1−fx0)/fx0)
| Yöntem | Kol | n | fx1 daha pahalı | eşit | fx1 daha ucuz | eşli fark medyanı % (min–maks) |
|---|---|---|---|---|---|---|
| BTO | C | 3 | 3 | 0 | 0 | 0,284 (0,264–0,391) |
| BTO | ABC | 3 | 0 | 3 | 0 | 0,000 (0,000–0,000) |
| ATO | C | 3 | 2 | 1 | 0 | 0,087 (0,000–0,664) |
| ATO | ABC | 3 | 1 | 2 | 0 | 0,000 (0,000–0,218) |
Tek tek değerler `paired_final.csv`. n=3 ile istatistiksel test yapılmadı (anlamlılık iddiası yok). Hiçbir çiftte fx1 fx0'dan ucuz değil (0/12); 6/12 çiftte fx1 daha pahalı (+0,087…+0,664 %), 6/12 eşit.

## Sonuç 3: FE-medyan eğrisi (toplam-FE ekseni, ön tasarım FE'si dahil; `fe_median_curves_totalFE.csv`) (ÖLÇÜM, n=3 medyan)
Toplam FE 1 000 / 3 000 / 5 000 / 9 637 / 10 000'de medyan fark % (fx1 vs fx0):
- BTO C: 0,000 / 1,875 / 0,000 / 0,000 / 0,264
- BTO ABC: 0,037 / 0,970 / 0,042 / 0,084 / 0,000
- ATO C: 0,000 / 0,000 / 0,298 / 0,079 / 0,046
- ATO ABC: 3,079 / 0,041 / 0,501 / 0,000 / 0,000
Erken/orta bütçede fx1 geride kalma yönü tutarlı (319 FE gecikmesi), 10 000'e doğru fark küçülüyor ya da sıfırlanıyor; n=3 medyanıdır, eğri biçimi kesin değildir. Arama-FE ekseninde (`..._searchFE.csv`) yörüngeler özdeş olduğundan fark yoktur.

## +319 FE yükünün etkisi (ÇIKARIM, ölçülen 12 çift)
Etki, aranan FE'nin 9 956 → 9 637'ye düşmesinden ibaret; bu, 12 çiftin 6'sında nihai maliyeti +%0,087…+0,664 artırdı, 6'sında değiştirmedi. C kolunda 6 çiftin 5'inde fark var (BTO 3/3, ATO 2/3), ABC kolunda 6 çiftin 1'inde (BTO 0/3, ATO 1/3).

## Yapılabilir iddialar
1. Ölçülen 12 çiftte (BTO/ATO × C/ABC × tohum 1001–1003, lifli, tüm-boyut, 10 000 FE) `--fibrex0` yalnız arama bütçesini 319 FE kısaltmıştır; arama yörüngesi bire bir aynıdır.
2. Bu 12 çiftte nihai maliyet farkı 0 ile +%0,664 arasındadır (fx1 hiçbirinde daha ucuz değil).

## Yapılamaz iddialar
- Tohum 1004+ ve 30 koşuluk hücrelerin tamamı için etki (yalnız n=3 tohum, 1001–1003).
- Medyan/istatistik anlamlılık iddiası (n=3, test yok); Faz 3c hücre sonuçlarına doğrudan sayısal düzeltme (Faz 3c'de fibrex0 kullanılan hücreler: ATO lifli C/ABC, BTO lifli ABC; BTO lifli C `--fibrex0` yoktu).
- `--onedim 1` yolu, YAKO, ETABS.
- Yörünge özdeşliği tohum 1001–1003 ve bu kollar için ölçüldü; genel bir yasa olarak yazılmaz.

## AÇIK
Tohum 1004–1005 (≈ 2 saat/4 paralel) ya da 30 tohumlu eşli koşu gerekirse IA kararı; BTO lifli C (Faz 3c'de bayraksız) ile diğer hücreler arasındaki 319 FE farkı dipnotta kalır.
