# Ö3 WP-7 kutu fizibilitesi raporu (FEM, ETABS yok; kampanya/pilot yok)

**Tarih:** 2026-11-22 (başlangıç 19:43 UTC, bitiş 19:50 UTC; 9 216 FE, ≈ 0,19 s/FE, 8 iş parçacığı). **Hiçbir sayı makale bulgusu değildir** (EX3_SPEC §18 WP-7 madde 5).
**İkili (düzeltilmiş kod):** Ex3Model.dll `0379101b7c167f3b3273fb51111a9167cc6b15f58441994490c99c94ec2a8bd6` (derleme 2026-11-22T19:26:41Z; 119 birim testi geçti, `code_fixes.md`); Ex3Feas.exe `20b62367f34fae8ab69cd9f692594717fc65f8a7d14f2bd9e4cdba4beea35cf2` (kaynak `program_work/Ex3Feas/Program.vb`, değiştirilmedi, yeniden derlendi); Ex2Model.dll `f7207d66…c666bb`; FemRcModel.dll `c1a95951…f5a9`; RcCore.dll `14f84b75…beef`; FemCore.dll `8da9dfd2…c0c8`. Donmuş DLL'ler ve Ö1/Ö2 kaynakları değişmedi. Tam SHA: `feas_summary.txt` 1. satır; çıktı SHA'ları `SHA256SUMS.txt`.
**Ayarlar:** 90 TL/kg lif, fR ölçeği 1,0, kesme biçimi "delta", g9 kısıt değil (yalnız rapor), kiriş eksenel açık, sehim (g5, desenli, Ie zarfı) açık, ana rejim (M_ns + δs·M_s; çatlamış/brüt ayrışık). Rastgele: 2 000 nokta/kol, tohum 20261122 (her kolda aynı Random(seed)), `System.Random` .NET Framework 4.7.2. Kollar: PLAIN_main (lifsiz, kiriş fc' {30,40}), FIBRE_main (aynı + lif tipi/doz, 16 değişken), PLAIN_fullbox (kiriş fc' 25–40, tam N&C aralığı; bilgi).
Önceki (kod düzeltmesi öncesi, 30fecbc4… ikilisi) yarım çıktılar `GECERSIZ_eski_*` adıyla ve `GECERSIZ_kod_duzeltmesi_oncesi.md` ile korunmuştur; **kullanılamaz**.

## 1. Karar kuralı çıktısı (önceden yazılmış kural: EX3_SPEC §11.1 madde 4(a), §18 WP-7 madde 4)

**Kural:** tavanda dahi uygun çözüm yoksa → Ö3 ek materyale; uygun çözüm varsa → kutu korunur, pilot başlayabilir; post-hoc kutu genişletme yok.

**SONUÇ: tavanda uygun çözüm VAR → kural "kutu korunur; Ö3 ek materyale GİTMEZ (fizibilite gerekçesiyle)". Pilot (WP-8) başlatılabilir; bu raporla başlatılmadı.**
- PLAIN_main tavan x=[6 4 5 4 5 5 5 5 5 5 1 3]: uygun (T=0), 724 315 TL. FIBRE_main tavan (lif 0): aynı. PLAIN_fullbox tavan: aynı maliyet, uygun.
- Rastgele 2 000 noktada uygun oran: PLAIN_main 608 (%30,40), FIBRE_main 592 (%29,60), PLAIN_fullbox 592 (%29,60). En ucuz uygun: 475 210 TL (PLAIN_main ve fullbox), FIBRE_main 486 147 TL. Uygun maliyet medyanı 559 426 / 600 201 / 557 241 TL. Yani fizibilite bölgesi küçük değil; "sınırda" riski gerçekleşmedi.
- **Uyarı (dürüstlük):** kutu tavanı uygun olsa da bu, tek başına kutunun "N&C kutusu" amacına uygunluğunu kanıtlamaz; fizibilite yalnız ceza toplamı sıfır olan nokta var mı sorusunu yanıtlar. Tavan ile en ucuz uygun nokta arasında %34 maliyet farkı var (724 315 vs 475 210); optimum tavana yapışık değil (kutu kenarına yapışma pilotta raporlanır).

## 2. Dört kesin nokta (lifsiz ve lifli kollar; g ≤ 0 uygun)
| Nokta | PLAIN_main | FIBRE_main (lif 0 / tip-doz orta) | PLAIN_fullbox |
|---|---|---|---|
| Tavan | uygun, 724 315 TL (baskın g2 ρ ≥ %1, marj −0,0053; g8 = 0,000 özdeğer: tasarım D/C=1'e boyutlanır, ihlal değil) | uygun, 724 315 TL | uygun, 724 315 TL |
| Taban | UYGUN DEĞİL, T=3,421 (g3 As sonsuz, g3 εt, g1 +0,66, g6 +0,69, g4 etriye aralığı…), 397 720 TL | UYGUN DEĞİL, T=3,421 | UYGUN DEĞİL, T=3,271, 390 300 TL |
| N&C Tablo 4 (geometri; kiriş fc' 30 / 25, kolon fc' 30) | UYGUN DEĞİL, T=2,140, 370 390 TL: g3 kiriş kesit kapasitesi (As sonlu değil) ve εt ≥ 0,004 ihlali (g=+1,0), g6 +0,140 | — (yalnız lifsiz) | UYGUN DEĞİL, T=2,137, 370 693 TL (aynı kümeler) |
| N&C Tablo 4 (kiriş fc' 40) | UYGUN DEĞİL, T=3,766 (g10 kiriş çubuk sığması baskın) | — | — |
| Orta | UYGUN, 561 227 TL | UYGUN, 604 157 TL | UYGUN, 559 400 TL |
Ayrıntılı kısıt-başına D/C: `feas_summary.txt` §A, `feas_fixed_points.csv`. N&C Tablo 4 tasarımının bu çerçevede (ACI + D-9 A yükü + 25 kN/m³) kapasite açısından yetersiz çıkması beklenen risk (talep ≈ 1,7–2,3 × N&C B1) ile uyumludur; **bu bir ETABS/V2-b yeniden değerlendirmesi değil, yalnız FEM bilgisidir** ve tezdeki tasarımın hatalı olduğu iddiası değildir (şartname/yük/varsayım farkları).
Tavan komşuları (her değişken bir adım aşağı, 3 kol × 12): hepsi uygun (§B).

## 3. Lifli kol: lif > 0 uygun nokta var mı?
- Tavan × 144 (tip, doz): 144/144 uygun; lif > 0 olanlardan 140/140 uygun, lif = 0 olanlardan 4/4. Lifli-tavanın en ucuzu 724 315 TL (lif = 0).
- FIBRE_main rastgele: 592 uygun, bunların **577'si lif > 0**, 15'i lif = 0; en ucuz lif > 0 uygun 509 707 TL (en ucuz uygun 486 147 TL).
- Lif probu (düz kolun en ucuz 20 uygun noktası + tavan, her biri 144 kombinasyon, 3 024 FE): 3 024/3 024 uygun (lif > 0: 2 940). Düz tabana göre en ucuz lifli kombinasyon her 21 tabanda da **daha pahalı** (+%1,4 … +%3,0; 90 TL/kg). Bu, bu tabanlarda lifin donatıyı yeterince azaltmadığını betimler; **"lif pahalıdır/ekonomik değildir" iddiası değildir** (yalnız sabit kesitte lif eklemeli prob; EX3_CAMPAIGN_PREREG lif = 0 riski; fiyat/fR duyarlılığı yok). Lif > 0 uygun nokta varlığı: EVET (fizibilite açısından lifli kol sağlıklı).
- Not: FIBRE_main rastgele CSV'de 527/2 000 satırda T = Infinity (lifli kirişte As sonlu değil); ceza ölçeği zaten kısıtlı değerlendirmede böyle; uygunluk sayımı etkilenmez (T=0 sınaması), ancak T dağılım istatistikleri (ortalama) bunlarla hesaplanamaz, medyan 0,326 hesaplandı.

## 4. Kısıt-kısıt gevşetme (rastgele 2 000 nokta; tek kısıt yok sayılırsa uygun sayısı; taban 608 / 592 / 592)
- **PLAIN_main:** g5 sehim 967 (aile g5), g6 (ACI 6.2.6) 792, g3 ailesi 905 (εt tek başına 618, As-sonlu tek başına 608), diğerleri değişmez (g1, g7, g2, kolon kesme/bağ, g8, g4, g10: 608). En etkili ikili {g6, g5}: 1 283; {g3 εt, g5}: 977.
- **FIBRE_main:** g5 988, g6 768, g3 ailesi 677; en etkili ikili {g6, g5}: 1 306.
- **PLAIN_fullbox:** g5 912, g6 766, g3 ailesi 935.
- Baskın kısıtlar (rastgele noktalarda): g5 sehim (498/536/436 nokta), g2 ρ ≥ %1 (467/450/454), g3 kiriş kesit (424/598/530), g6 (327/328/319), g10 kiriş sığma (164/29/145). Tavanda ihlal eden kısıt yok (0) → "tavan tek-kısıt gevşetme" gerekmedi.
- Yorum: kutu fizibilitesini sınırlayan kısıtlar sehim (g5), ikinci mertebe (g6) ve kiriş kesit kapasitesi/εt; rüzgâr kolonlarda bağlayıcı (kolonlarda ~%100), kirişte g8 zarfını rüzgârlı kombinasyon belirler. Q (g7) hiç bağlayıcı değil (sway Q=0,05 süreksizliği `regime_summary.md` C-2'de ölçüldü, burada tekrarlanmadı; bu raporda sınıf değiştirme uygunluğu bozan nokta yok varsayımı o rapordan alınır, burada yeniden test edilmedi).

## 5. Kısıtlar ve sınırlamalar
- g8 maxG = 0,000: kiriş eğilme D/C'si As boyutlandırmasıyla 1'e eşitlenir; ihlal göstergesi değil (D/C > 1 durumları g3 "As sonlu değil" ile yakalanır).
- Tavan g2 marjı −0,0053 (ρ ≥ %1 sınırına yakın): tavan noktası ρ eşiğine çok yakındır; kolon boyut ızgarasının üst ucunda ρ alt sınırı bağlayıcı.
- 2 000 nokta, 12 (16) boyutlu uzayın küçük örneğidir; uygun oranları (≈ %30) betimsel, optimum/kesin fizibilite sınırı değildir. Tek tohum.
- code_fixes.md ölçümleri (regime_summary.md, fibre_dose_scan.md) yeniden üretilmedi; lif doz taraması bu raporda yalnız tavan ve en ucuz 20 uygun nokta üzerinde 144 kombinasyonla yapıldı (farklı örnekleme).
- ETABS kullanılmadı; V3 doğrulaması yok.

## 6. Dosyalar
`feas_summary.txt` (tam metin), `feas_stdout.log`, `feas_stderr.log` (boş), `feas_fixed_points.csv` (kesin noktalar + tavan komşuları + lifli tavan 144), `feas_random_{PLAIN_main,FIBRE_main,PLAIN_fullbox}.csv` (2 000 satır, tohum 20261122), `feas_fibre_probe.csv` (3 024 FE), `SHA256SUMS.txt`.
