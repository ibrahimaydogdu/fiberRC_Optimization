# Ö2 minimum kesme donatısı Av/s: SI (0,062√f'c·b/420) ↔ ETABS US-eşdeğeri (0,75√f'c(psi)·b/60 ksi) (2026-11-22; ETABS çalıştırılmadı; taslak: Critic + IA onayı bekler)
Etiketler: PROGRAM (donmuş DLL/kod çıktısı), ELLE (bu kontrolün hesabı), ETABS-DOĞRUDAN (mevcut V3 ham dosyalarından okunan ETABS değeri; bu turda yeni ETABS ölçümü yok). Program, DLL ve eşikler değişmedi.

## Sonuç
**Ö2'de fark yok ve tasarımı/maliyeti değiştirmez.** Gerekçe iki bağımsız adımdır.
1. **Fark Ö2'de oluşmaz (ELLE):** Ö1'deki ~%2 fark fc = 40'ta SI terimi (0,062√f'c) bağlayıcı olduğunda doğar. Ö2'de beton C30 sabittir (EX2_SPEC Q5/PCR-16). fc = 30, b = 250: 0,062√30·250/420 = 0,20214 < 0,35·250/420 = 0,20833; yani `AciBeam.AvMinPerS` (RcCore/AciBeam.vb:79–80) her b'de **0,35·b/fyt terimini** seçer (b = 250…450: 0,20833…0,37500). ETABS'in US-eşdeğeri bu terim için 50 psi·b/60 ksi'dir (0,75√4351 = 49,5 psi < 50 psi); 50 psi/60 ksi = 0,34474 MPa/413,69 MPa, oran 0,98497 ↔ 0,35/420 için 413,69/420 = 0,98498: iki ifade 5 haneye kadar aynıdır (%0,001). ETABS-DOĞRUDAN: Ö1 Test D'de fc = 30'da ETABS = ELLE = 0,20833 (Bx_S12, b = 250; `04_Results/ex1_v3/followup_etabs/REPORT.md` Test D). Ö2 V3 ham dosyalarında program `prog_AvS_min` = 0,20833 (F0, F0Z, Y90, P); ETABS-DOĞRUDAN `ETABS_VMin` OAPI'den 0 döndüğü için (Ö1 Test D ile aynı) Ö2'de min zemini ETABS'ten ayrıca ölçülmedi; **Ö2 için "ETABS min Av/s = 0,20833" ETABS-DOĞRUDAN değil, Ö1 Test D'den taşınan ÇIKARIMdır (b = 250, fc = 30 yalnız Ö1'de ölçüldü; b = 300 Ö2'de ölçülmedi).**
2. **Fark olsaydı da (duyarlılık, ELLE) bağlayıcı olmaz:** Ö2'de etriye Ø10 iki kollu (Av = 157,08 mm²); aralık s = min(Av/(Av/s gerekli), smax), smax = d/2 ≤ 300 mm (d/4 ≤ 300 mm). Av/s ≥ 157,08/300 = 0,524 ≥ en büyük min Av/s (b = 450: 0,375). Min Av/s hiçbir b için s'i belirlemez. Kampanya 4 `runs.csv` (270 koşu, 810 kiriş grubu; kiriş b yalnız 250 ve 300): min Av/s'yi +%1,98 büyüttüğümüzde (Ö1'deki fark yönü ve büyüklüğü) `Av/min < smax` olan grup sayısı 0. Yani gerekli Av/s kısıtının sağlanan Av/s'ye, s'ye, tel/etriye metrajına ve maliyete etkisi sıfırdır.

## En iyi tasarımlarda min Av/s durumu (PROGRAM, `04_Results/ex2/v3_etabs/evalonly/`)
| Tasarım | Grup | Av/s dayanım | Av/s min | Av/s gerekli | Av/s sağlanan | s, smax (mm) | Min bağlayıcı mı |
|---|---|---|---|---|---|---|---|
| P (lifsiz, 236 456,22 TL) | B_S1 | 0,67058 | 0,20833 | 0,67058 | 0,67058 | 234,2 / 245 | hayır (dayanım) |
| P | B_S2 | 0,54459 | 0,20833 | 0,54459 | 0,58178 | 270 / 270 | hayır (dayanım; smax) |
| P | B_S3 | 0,53680 | 0,20833 | 0,53680 | 0,58178 | 270 / 270 | hayır (dayanım; smax) |
| F0 (lifli, 0 TL/kg, 234 190,76 TL) | B_S1 | 0,10406 | 0,20833 | 0,20833 | 0,64114 | 245 / 245 | gerekli değeri min belirler, **sağlananı smax belirler** |
| F0 | B_S2 | 0,20831 | 0,20833 | 0,20833 | 0,71400 | 220 / 220 | aynı |
| F0 | B_S3 | 0,10277 | 0,20833 | 0,20833 | 0,64114 | 245 / 245 | aynı |
F0 (ek materyal konumlu): gerekli Av/s'yi min belirler, ancak sağlanan Av/s'yi smax = d/2 belirler: min'i %2 değiştirmek (0,20833 → 0,2125) s ve maliyeti değiştirmez (Av/s,min'de s = 739 mm ≫ smax). F0Z ve Y90 (lifli) için aynı kalıp (min 0,20833; sağlanan 0,58–0,71).

## ETABS-DOĞRUDAN karşılaştırma notu (F0, `v3_etabs/raw/F0_beam_groups.csv`)
ETABS gereksinimi x = d'de 0,680/0,838/0,689 (ETABS sabitleriyle), sağlanan 0,641/0,714/0,641: oran 1,06–1,17 (EX2_VALIDATION_REPORT §8). Bu oran min Av/s farkından değil lifsiz kesme dayanımı ile lif artımı (ΔVF) ayrımından gelir; min Av/s'nin 1,98 % farkı bu oranları değiştirmez (min 0,208 ≪ 0,64).

## Kolonlar
Kolon bağı min Av/s `GravityDesign.vb:616` aynı fonksiyonla (fc = 30). Aynı gerekçe: 0,35 terimi, ETABS ile eşit; kolon bağı aralığı ayrıca `Ties` kurallarından gelir (Av/s etkisi irdelenmedi; yalnız b ≤ 450'de min ≤ 0,375).

## Sınırlar / yasaklar
- ETABS çalıştırılmadı; Ö2 için min Av/s ETABS-DOĞRUDAN ölçümü yoktur (VMinE = 0, Ö1'den taşınan ÇIKARIM). "Ö2 min Av/s ETABS ile doğrulandı" denmez.
- Kontrol kampanya 4 (270 koşu) `effective_design` girdilerinin b/h'sine ve kodun sabitlerine dayanır; kampanya 1–3 aynı kodu/sabitleri kullanır (b ≤ 450, C30, Ø10), dosyaları ayrıca taranmadı (aynı sınır geçerli, ELLE çıkarımı).
- Fark yalnız fc > ~33,5 MPa için oluşur (0,062√f'c > 0,35 → √f'c > 5,645): Ö2'de fc sabit 30 olduğundan geçerli değil; fc değişkeni eklenirse yeniden bakılır.
- Yasak: "doğrulandı", "ETABS ile uyuştu (min Av/s)", "Ö1'deki %2 farkın Ö2'de karşılığı vardır".
