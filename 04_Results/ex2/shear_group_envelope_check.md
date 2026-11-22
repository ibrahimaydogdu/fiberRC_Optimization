# Ö2 kiriş kesmesi: Ö1'deki grup-zarf `ZeroVc` kusuru Ö2'de var mı? (2026-11-22, Claude Code fork; KAYNAK OKUMA, ETABS yok; taslak: Critic + IA onayı bekler)
Kaynak: `03_Code_Execution/ex2_work/Ex2Model/GravityDesign.vb` (donmuş; değiştirilmedi). Karşılaştırma: Ö1 `FemRcModel/BeamDesign.vb:136–144` (`ZeroVc = Vseis ≥ 0,5·Ve`, grup en büyük Ve'li kiriş → tüm grup), ACI 318M-14 18.6.5.2.

## Sonuç
**Ö1'deki kusur Ö2'de yoktur ve uygulanamaz.** Ö2'de Vc = 0 kararı (sismik Vc = 0 kuralı) hiç kodlanmamıştır. Yeniden değerlendirme (`Ex2ShearFix`) gerekmedi ve yapılmadı.

## Kanıt (satır atfı, GravityDesign.vb)
1. Ö2 kesme tasarımı Bölüm 18 kurallarını kasıtlı olarak taşımaz: satır 7–8 ("gravity-regime member design, ACI 318M-14 without Chapter 18 (no capacity design, no confinement zones, no joint checks, no TBDY)"; Ö1 sınıfları `BeamDesign`/`BeamShear` çağrılmaz). Satır 299–300: "Other Ö1 shear rules (Mpr capacity shear, Vc = 0 zones, 2h confinement, middle-zone d/2 <= 300) are regime rules and are NOT carried over."
2. `ZeroVc`, `Vseis`, "0,5·Ve" ya da 18.6.5.2 atfı dosyada yoktur (`grep -n -i "ZeroVc\|Vseis\|18\.6\.5"` yalnız satır 300 yorumunu ve PCR-24 22.5.7.1 satırlarını verir).
3. Beton kesme dayanımı her zaman pozitif: `DesignGroup` (satır 390–431 civarı; Vc satırları 394–400): `vc0 = AciBeam.Vc(...)` (ACI 22.5.5.1 basit denklem), `VcPlain = vc0·AxialFactor` (PCR-24, 22.5.7.1; AxialFactor ∈ [0,1], ek çekme yoksa tam 1), `Vcf = model.ConcreteShear(...) − dVcAxial`. Yük zarfı yalnız gravite kombinasyonları (`a.Combos(ci).Main`, satır 378); deprem/Mpr yok.
4. Kesme talebi grup düzeyinde **en büyük** değerdir: `DemandAtD` (satır 371–386) grubun tüm elemanları, tüm ana kombinasyonlar, x = d ve L − d kesitlerinde |V|'nin maksimumunu alır; `DesignGroup` (satır 392) bunu grubun her elemanına uygular. Bu, grup-zarf bir tasarımdır ama **muhafazakâr yöndedir** (her kirişe grubun en büyük Vu'su). Ö1'de kusur, grup-zarf kararının Vc'yi **sıfırlayan** (talebi küçülten, güvensiz) yönde bir bool'u en büyük Ve'li kirişten tüm gruba taşımasıdır; Ö2'de böyle bir bool yoktur.
5. Sargı bölgesi (2h) ve orta bölge ayrımı Ö2'de yok (satır 299–300 ve 7–8); Vc = 0 bölgesi kavramı gravite rejiminde geçerli değildir. Av,min eşiği `Vu > 0,5·φ·Vc,plain` (satır 408) ACI 9.6.3.1 (kiriş) koşuludur, 18.6.5.2'nin Vseis ≥ 0,5·Ve koşulu değildir; Vseis kavramı Ö2'de tanımlı değildir (deprem yok).
6. Kolon bağları (`Ties`, satır 601–): Vc = 22.5.6.1/22.5.7.1 (en küçük basınçla); Vc = 0 kararı yok.

## Etki
Yok (kural koda girmediği için). Kampanya 4 en iyileri (P 236 456,22 TL; F0 234 190,76 TL) için kiriş bazlı karar yeniden değerlendirmesi anlamsızdır. Ö2'nin kesme sonuçlarının **ETABS ile** kıyası (ETABS-DOĞRUDAN Av/s) EX2_VALIDATION_REPORT §8–§9'dadır; Ö1'in ETABS Av/s tabanı bulguları (fyt eşdeğeri 413,69 MPa, min Av/s birim dönüşümü) Ö2'ye aktarılmaz çıkarımı **yapılmaz**: Ö2 min Av/s'si de `AciBeam.AvMinPerS` (satır 409; RcCore/AciBeam.vb:79-80: max(0,062√fc·b/fyt; 0,35·b/fyt), SI biçimi, fyt = 420) kullandığından fc = 40'ta ETABS ile ~%2 fark olasılığı Ö2 tasarım dosyalarında ayrıca kontrol edilmelidir (ÇIKARIM; bu kontrol yapılmadı).

## Sınırlar
- Bu kaynak okumadır; Ö2 kampanya çıktıları (270 koşu) taranmadı.
- Ö2'de gravite kesmesi grup en-büyük-talep ile tasarlanır; bu kural Ö1'dekinden farklı bir tasarım tercihidir ve ETABS karşılaştırması (V3) ile ayrıca sınanmıştır (§8–§9).
- Yasak iddialar korunur: "ETABS kesme tasarımını doğruladı", "program muhafazakâr" (kaynakta yalnız grup-zarf talep için söylenebilir, genel olarak değil).
