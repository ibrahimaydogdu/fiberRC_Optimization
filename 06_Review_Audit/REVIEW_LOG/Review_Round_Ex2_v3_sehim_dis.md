# Dış hakem turu: Ö2 V3 sehim bacağı (kesme deformasyonu bulgusu)

Tarih: 2026-11-20. Rol: dış hakem (betonarme çerçeve, ACI 318-14 sehim, ETABS OAPI). Girdi: EX2_VALIDATION_REPORT §11, EX2_V3_PLAN §5, `04_Results/ex2/v3_etabs/deflection/*.csv` (F0 örnek satırlar incelendi), ex2_analysis_campaign4 §12 ve §11.4 formül notu.

**KARAR: KÜÇÜK REVİZYON.** Bulgu dürüstçe raporlanmış ve doğru yerde (yalnız ek materyal) duruyor. Ek kampanya gerekmez. Aşağıdaki cümle düzeltmeleri ve iki küçük hesap gerekir.

## Notlar ve kaynak durumu
Aşağıdaki ACI/literatür beyanları hakemin bilgisine dayanır; bu turda şartname metni açılıp sayfa/madde alıntısı yapılmadı (kural 11): durum **KISMEN / ALINTI GEREKİR**. Yazara: ACI 318-14 24.2.3 ve R24.2 metni, ACI 435R ve Branson/Ie kaynakları `Evidence/` altına konup birebir alıntıyla bağlanmadan aşağıdaki (1) yanıtı makaleye girmez.

## (1) ACI 318-14 24.2 elastik sehimde kesme deformasyonu dahil edilir mi?
- ACI 318-14 24.2.3 anlık sehimin "elastik sehim yöntem veya formülleriyle", çatlamış/çatlamamış rijitliği (Ie, 24.2.3.5) hesaba katarak bulunmasını ister. Madde kesme deformasyonu hakkında **bir şey söylemez**; ne ister ne yasaklar. Yerleşik uygulama (el formülleri, Branson Ie, ACI 435R tipi hesaplar, çoğu analiz yazılımı eğilme-rijitlikli çubuk modeliyle) yalnız eğilme sehmidir. Kesme deformasyonu ACI sehim geleneğinde, derin kiriş/kısa açıklık hariç, ihmal edilir.
- h/ℓ ≈ 1/10 (açıklık/derinlik ≈ 10–12) için ihmalin gerekçesi: kesme terimi/eğilme terimi oranı kabaca (h/ℓ)² mertebesinde ve G/E, 5/6 faktörü ile ≈ %3–5 (sizin çıktınız: %3,0–4,0). Bu, Timoshenko-Euler farkının bilinen mertebesidir; tutarlılık kontrolü olarak iyidir.
- **Önemli çekince (sizin lehinize değil, yöntem tutarsızlığı):** ETABS-A, çatlamamış G·As ile hesaplanmış kesme terimini, çatlamış Ie ile ölçeklenen eğilme terimine ekler. Çatlamış betonda kesme rijitliği de düşer (ve etriyeli kirişte çatlak eğimine bağlıdır); ACI bunun için hiçbir azaltma tanımlamaz. Yani A tanımı ne "ACI'nin istediği" ne de "gerçek davranışın" iyi bir tahminidir; yalnız "ETABS'in default Timoshenko çözümü" tanımıdır. Ayrıca dAfter = 2·δD + (δDL − δD) formülü uzun süreli çarpanı kesme teriminin D kısmına da uyguluyor (λ yalnız eğilme sünmesi için türetilmiştir); A tanımının mutlak değeri bu yüzden hafif şişmiş olabilir. Sayısal etkisi küçük ama yazılmalı.
- Sonuç: kesme dahil sayı ACI uygunluk hesabı değil, **duyarlılık/üst-sınır göstergesidir**. "Program tanımı ACI'nin yaygın uygulamasıyla aynıdır" yazılabilir (alıntı bağlandıktan sonra); "ACI kesme dahil ister" yazılamaz.

## (2) F0 ve P için anlamı; yazılabilir / yazılamaz
**F0 (0 TL/kg lifli, ek materyal):** program tanımında 0,9847, ETABS-A 1,0125, B 0,9847. Marj zaten %1,5; kampanya 4 §12'de net açıklık 1,037, Bischoff 1,057, ψ 0,25 → 1,080, ani D 1,287 alternatifleri de > 1. Yani kesme bulgusu **yeni bir yön göstermiyor, F0'ın ℓ/480 uygunluğunun model-bağımlılığını bir varsayım daha ekleyerek teyit ediyor**. F0 için sehim uygunluğu "kanıtlanmış" değil, "belirtilen modelde marjinal" kalır; kampanyada F0 aslında sınırda bir noktadır (sınıra yapışık en iyi bulunması beklenen davranış). Dolayısıyla F0'ın **sehimi geçtiği** sonucu ek materyalde bile ancak şu biçimde yazılabilir.

Yazılabilir:
- "Under the program's deflection definition (flexural, Ie-based, ACI 24.2.3), F0's worst ratio is 0.985; an ETABS mid-node definition including uncracked-stiffness shear deformation gives 1.013."
- "The shear-deformation term is analytically reproduced to 5e-8 mm; the program definition omits it, consistent with common ACI practice."
- "F0 is not shown to satisfy L/480 under all plausible deflection models (Table X lists seven alternatives, four of which exceed 1)."

Yazılamaz:
- "ETABS confirmed that F0 satisfies L/480" veya "serviceability verified in ETABS" (ETABS çatlamış rijitlik hesaplamaz; Ie ve λ programın girdisi; zaten B için fark ≈ 0 çünkü aynı Ie).
- "F0 is deflection-compliant" koşulsuz; "the shear term is negligible" (F0'ı eşiğin üstüne çıkarıyor).
- "Program deflection is conservative" (sizin §11.4 O2 notunuzla uyumlu: toplam yanlılık belirsiz).
- F0 lehine tek sayı seçmek (0,9847) ya da A'yı "ETABS gerçeği" ilan etmek.

**P (lifsiz, ana metin):** 0,6962 → 0,7216; marj %28. Hiçbir makul alternatifte (kesme dahil, ani D sayılırsa §12 P ≤ 0,94) 1'e yaklaşmıyor. Kesme bulgusu P'nin sonucunu değiştirmez.

## (3) P için ana metinde "ETABS ile tutarlı" denebilir mi?
Kısmen. Denebilir: "Midspan deflection computed from ETABS nodal rotations with the same Ie and load patterns reproduces the program value (max difference 4e-9 mm); an ETABS mid-node Timoshenko deflection is 3.6–4.0 % larger, worst ratio 0.696 vs 0.722, both well below 1." Denemez: "ETABS verified the serviceability check" (kuvvet/tasarım kapasitesi doğrulaması ETABS-DOĞRUDAN, sehim ise **ETABS-EŞLEMELİ** ve Ie/λ bağımsız doğrulanmadı). B tanımındaki 0,0000 % uyum bir doğrulama değil, aynı formülün tekrarıdır (yani yapı bütünlüğü/geometri/yük deseni testi). Metinde bu ayrım açıkça yazılmalı; "consistent" yerine "reproduced" tercih edilir.
- Açık kalan gerçek doğrulama boşluğu: Ie/Ig oranları (Icr, Mcr, Branson) için bağımsız Excel kontrolü **yapılmadı** (kendi sınırlamanız i). Sehim bacağının asıl zayıf noktası kesme terimi değil, burasıdır. P'nin ana metne giren sehim cümlesi bu kontrol olmadan "program tanımıyla ETABS düğüm dönmelerinden yeniden üretildi" düzeyinde kalmalıdır.

## (4) Ek analiz gerekir mi?
- **Yeni kampanya: hayır** (karar 2026-11-19 korunur; F0 ek materyalde, P marjlı; kesme dahil kısıtla yeniden optimizasyon P için sonucu değiştirmez, F0 için ana metne girmeyecek).
- **Hesap-yalnız duyarlılık (ek materyal, ucuz, önerilir):** (a) §12 duyarlılık tablosuna "kesme dahil (uncracked GAs)" satırı: P 0,7216, F0 1,0125, F0Z 0,9826; (b) kesme terimi için λ'nın yalnız eğilme kısmına uygulandığı varyant (A'nın şişkinliğinin sınırı); (c) P ve F0 için Icr/Mcr/Ie bağımsız Excel kontrolü (açık madde i); (d) F0 için kesme dahil kısıtla en iyi tasarımın aynı kampanya verisi içinde kalan uygun adaylarla (arşiv/popülasyon) yeniden filtrelenmesi: yalnız "F0 sehimi bu tanımda sağlayan çözüm kalıyor mu" bilgisi; yeni FE koşulmaz.
- Dosya kayıtları: p4→p5 diff'inin git'te izlenmemesi (sınırlama v) kayıt eksikliğidir; yedek `Program_p4_backup.vb` yalnız bu oturumda ise kalıcı klasöre alınmalı (SHA-256 ile).

## Küçük düzeltmeler
1. §11 madde 2'de "ACI 24.2 ... kanıtlanmadı" cümlesi doğru ama belirsiz; yukarıdaki (1) çerçevesiyle (ACI sessiz; yaygın uygulama yalnız eğilme; alıntı bağlanacak) değiştirilmeli.
2. "(A − B) ↔ analitik kesme terimi ≤ 4,5e-8 mm" tablo başlığı, A'nın ETABS-DOĞRUDAN olduğunu ve kesme teriminin çatlamamış G·As ile olduğunu belirtmeli.
3. F0'ın "marjinal" niteliği (§12 alternatiflerinin çoğu > 1) özet cümleye girmeli; "F0 ETABS-A'da < 1 değildir" yeterince açık, ancak "F0 uygun" okunabilecek hiçbir başlık/özet kalmamalı.
4. Etiket: sehim bacağı kapsamlı olarak **ETABS-EŞLEMELİ (B)** ve **ETABS-DOĞRUDAN (A, kesme rijitliği çatlamamış)**; P için "ETABS-DOĞRUDAN" etiketi sehime kullanılmamalı.

## Kapı özeti
| Kapı | Durum |
|---|---|
| B tanımı ≤ %0,1 | GEÇTİ (kimlik testi; doğrulama değil) |
| A tanımı oran ≤ 1 | P GEÇTİ, F0 GEÇMEDİ (açık, ek materyalde beyanlı) |
| Ana metne P sehim cümlesi | Koşullu: "reproduced" dili + Icr/Mcr kontrolü sonrası "consistent" |
| F0 ana metin | YASAK (karar sürer) |
