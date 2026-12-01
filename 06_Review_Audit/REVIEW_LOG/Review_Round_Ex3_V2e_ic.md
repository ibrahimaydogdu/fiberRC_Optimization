# İç Critic (kıdemli hakem): Ö3 V2e turu (2026-11-23)

**KARAR: KOŞULLU ONAY (teşhis olarak).** V2e, B2 (kesme) farkını doğru ve güçlü biçimde çözdü; CD2 için talep tarafı mekanizmasını gösterdi; P75 çözülmedi (dürüstçe beyan). Yetersiz olduğu yerler: "CD2 nedeni bulundu" (kısmi), PatLLF özet tablosu ve "değişmez" cümleleri (ham veriyle çelişiyor), desen §4(iii) eşitliği (T için yanlış). "Program ETABS ile doğrulandı", "kurallar donduruldu", "N2 başlayabilir" denemez.

## A. Bağımsız yeniden hesap (ham CSV'den; betik kendi yazdığım)

| Kontrol | Sonuç |
|---|---|
| PatLLF taraması (n1; `diag_beams_n1_PL*.csv`; alt yüz max) | **Büyük ölçüde yeniden üretildi**: G01 E21 696,8 (0–0,4) / 750,8 / 970,4 / 1 200,2; G10 E21 764,4/764,4/970,4/1 200,2; G05 E21 304,2 sabit; G01 E27 452,2/501,0/651,7/809,3. **Fakat** (i) PL 0,35 ve 0,4 koşularında yalnız 4 kombinasyon var (G01, G02, G05, G10; G11 yok; PL0'da 8). Raporun §2 özet satırı "0/0,25/0,35/0,4" altında G11 E21 = 273,0 yazıyor: 0,35/0,4 için veri yok (V2E_TABLES §A 0,35'te "-" diyor, özet tablo bunu kapatıyor). (ii) "üst yüz ve kesme Av/s değişmez" **YANLIŞ**: PL 1,0'da 12/144 anahtarda Av/s değişti (G01 E21 x=0: 0,3169 → 0,3711; x=0,75: 0,2394 → 0,2937; G01 E27 0,2970 → 0,3229); PL 0,75 koşusunda istasyon kümesi farklı (162 vs 144 anahtar). Üst yüz As PL 0,5/1,0'da aynı kaldı. |
| Kesme formülü yeniden üretimi (n1_PL0, G01 E21) | **Doğrulandı (HESAP)**. Uç istasyonlar x=0 (Vu 104,858 kN) ve x=6 (128,192 kN): Av/s farkı ETABS 0,50972 − 0,31688 = 0,19284; formül (128 192 − 104 858)/0,75/(413,685·390) = 0,19284. Vc = 88,7 kN → b = 250, f'c = 30 ile 0,1661√f'c b d = 88,7 kN (tutarlı). Yani d = 390, Vu = uç, fyt = 413,685 tutarlı. **Ek bulgu (raporda yok):** ETABS Av,min = 0,20833 = 0,35·250/**420**; yani Av,min'de fyt = 420, dayanım teriminde 413,685. Av,min üstü istasyon seçimi bu yüzden sorunsuz, ama "fyt = min(fy; 413,685)" cümlesi yalnız dayanım terimi için. |
| δns muafiyetsiz bulgusu (`colnoex_mid/big/ort.csv`) | Dosyalar tutarlı: muafiyetsiz D/C ≥ muafiyetli D/C her satırda (414/414 satırda sapma yok; 0 satırda küçük). Min oranlar 0,939 → 0,977 (mid): güvensiz sapma %6,1 → %2,3 (rapordaki sayı doğru). E17: ETABS D/C 0,47658; program 0,4476 → 0,4874; **program artık ETABS'in %2,3 üstünde**, E15'te %6,5 üstünde. Yani muafiyet kaldırılınca farkın işareti döndü: talep tarafı açıklandı, **D/C eşleşmedi**. |
| ph/8 maliyet payı | Doğru: mid 4 980/19 826 = %25,1; n6 9 106/24 160 = %37,7; toplam maliyetin ≈ %0,9–1,8'i (mid 4 980/540 838 = %0,9; n6 9 106/494 017 = %1,8). |
| Desen §4 | Tablo ile metin çelişiyor: "F642df/ALL = program/ALL" yalnız M3(+) için doğru; T için F642df/ALL 0,326–0,626, program/ALL 0,581–0,667 (n5 sınıfı: 0,326 vs 0,643); V2 0,996 vs 0,999. Madde (iii) T için yanlış. |

## B. Kararlar (istenen 1–8)

**(1) ph/8: AÇIK kalsın.** ACI 9.7.6.3.3 zorunlu; kapalı varyant programı ACI'den uzaklaştırır. Toplam maliyet etkisi küçük (%0,9–1,8) ama maliyet yüzeyinde süreksizlik yaratır; makalede ayrı satır; kapalı varyant yalnız ek materyal duyarlılık. ETABS karşılaştırmasında ph/8 ETABS'te yok (alan değil aralık): B1/B2 kapılarını etkilemez, ama maliyet karşılaştırması "ETABS'e göre" yazılamaz.

**(2) T2-1b: şimdi kodlama, bayrak EKLEME.** Program ACI 9.4.3.2'de d'de kesit alıyor (mesnet koşulları programda kontrollü mü, ayrıca doğrulanmalı: yük d içinde mi, mesnet basınç mı). Karşılaştırma tarafında "ETABS-biçimli" sütun zaten uç Vu kullanıyor; programın gerçek Av/s'i ile ETABS farkı post-processing ile (kod değişikliği olmadan) iki sütunda raporlanır (ACI-sabit/Vu(d) program, ETABS-sabit/uç Vu). Nihai tasarım max(program, ETABS) kuralı (5) bunu kapsar. "%9 düşük" ifadesi ÇIKARIM kalır, kullanılmaz.

**(3) T2-3: seçenek 2, ama ölçüm sonrası.** `NoNonSwayExemption` bayrağı kodlansın (ayrı kopya; bayrak kapalı = T2 bit-bit; birim test). ACI muafiyeti "izin" verir, δns uygulamak ACI'ye aykırı değil, muhafazakâr. Önerilen: ETABS-uyumlu hattı (V3, N2) bayrak AÇIK, muafiyetli varyant duyarlılık. **Fakat kod öncesi** mid/n1/min/n7 için FEM-only maliyet ve kolon-D/C etkisi ölçülmeli (kolon g6 sınırlayıcıysa maliyet artar; kampanya sonuçları muafiyetli koşulduysa uyumsuz). Sınırlama: muafiyetsizde program/ETABS bandı 0,977–1,173'e genişledi (alt taraf kapandı, üst taraf %6–17 açıldı: aşırı muhafazakârlık nedeni AÇIK); "CD2 çözüldü" denmez, "talep tarafı mekanizması ve alt sınır sapması azaldı" denir.

**(4) 2^8 tüm-desen: HAYIR.** Maliyet/yarar zayıf: F642df ≈ ALL yalnız M3(+)'ta; kazanç ≤ %3,5; T için ACI'de desen tanımı yok (burulma kümesi n7'de 4 → 8 grup); ~11× tasarım döngüsü. Ek materyal duyarlılık (yalnız FEM) olarak kalsın; dd varyantı (M3+ %0,7–1,6) beyan edilir.

**(5) P75: max(program, ETABS) EVET, ama kuralı baştan yaz.** (a) kural koşudan önce yazılı: nihai tasarım = grup başına max(program As, ETABS As[P00, P75 zarfı]); (b) iki maliyet ayrı yazılır: program optimumu ve max-kuralı sonrası tasarım; ikincisine "optimum" denmez (yeniden optimize edilmemiş); (c) PatLLF = 0'ı "ETABS varsayılanı" diye adlandırma; P00 birincil seçim gerekçesi (P75 ETABS'in kombinasyon dışı davranışı) yazılı olsun; (d) ETABS varsayılan Pattern LL faktörü ile tasarlanmış gibi sunmak istenmiyorsa makalede açık beyan.

**(6) N2 planı: yapı yeterli, BAŞLATILAMAZ (önkoşullar açık).** §9 kayıt tümü "beklemede": T2 kararı (3), DLL SHA, GATES_V5 + betik SHA, ELENENLER. Eksikler: (i) **sıra**: A1/A2 aralığı (program D/C ∈ [0,975; 1,0]) muafiyet bayrağına bağlı; DLL kararı → aday üretimi (plan bunu yazıyor, doğru). (ii) V5-CD3-S yalnız alt taraf (≥ 0,95); muafiyetsiz üst taraf %6–17 açık olabilir → **iki yönlü bant** (örn. 0,95–1,10) veya üst taraf BİLGİ olarak yazılmalı, koşudan önce. (iii) Av,min bölgesinde B2 karşılaştırması hariç ve "dolu satır sayısı" raporlanır. (iv) N2'nin her sınıfı 1 tasarım: istatistik değil, "5 tasarım" dili. (v) PatLLF ince tarama (0,4–0,5) ve G11 eksik koşuları n1 üzerinde tamamlanmadı; N2'de P75 yalnız eşlik. (vi) N2 B/C sınıflarının boş kalma riski: "ARANDI, BULUNAMADI" kuralı iyi. (vii) V2e teşhis koşuları n1/mid üzerinde; N2 sonuçlarıyla ayar yapılmaz kuralı korunuyor.

**(7) Ucuz sonraki testler (ETABS'siz veya ≤ 20 dk):**
- **Kalan %2,3 (CD2):** ETABS "PMM Envelope" (P, M2, M3) çıktısını (zaten colC_* tablolarında) programın kapasite fonksiyonuna ver: program kapasite D/C(ETABS talebi) ↔ ETABS D/C. Talep farkını kapasiteden ayırır (φ geçişi, çubuk düzeni, e_min); E17/E15/E13 üç satır yeter, FEM-only. İkinci: ETABS'e Dns/Cm overwrite (yalnız tek kolon) ile δns = 1 zorla, muafiyetli program D/C ile karşılaştır.
- **P75 mekanizması:** n1, PatLLF {0,4; 0,45; 0,5; 1,0}, G01 için ETABS'in kiriş tasarım **moment** tablosunu (Mu / design M3 + istasyon) kuvvet çıktısıyla yan yana oku: Mu analiz kuvvetinden büyükse ETABS tasarımda ek (desen) momenti üretiyor; eşitse As hesabı farklı. Aynı koşuda yalnız tek canlı yük deseni içeren bir kombinasyon (G05'e benzer) ve PatLLF'in canlı bileşeni ölçekleyip ölçeklemediği (G05 sabit, G01 değişiyor) kontrol edilir. Ayrıca PL ≥ 0,5'te Av/s'nin de değiştiği (PL 1,0) not edilmeli.

**(8) Yasak/aşırı iddia ihlalleri.**
1. V2E §0(a) ve §2: "üst yüz, kesme Av/s değişmez" ve özet tabloda G11 değerleri 0,35/0,4 için: ham veriyle çelişir. Düzelt.
2. §7: "kombinasyon-bağımsız artmış taban As" ve §2(iii) "değişim kombinasyona bağlı": kendi içinde çelişik; G05/G11 E21 hiç artmıyor. "Bazı kombinasyonlarda" yaz.
3. §4(iii): "F642df/ALL = program/ALL" T ve V2 için yanlış.
4. V2D_ERRATA #16 "Nedeni bulundu" ve V2E §5 "çözdü (HESAP düzeyinde)": talep tarafı için kabul, D/C eşleşmedi (program %2,3–6,5 üstte) → "kısmen açıklandı".
5. V2E §3 "Hipotez çürütüldü": tek tasarım/tek kesit (b = 250, f'c = 30, d = 390) için; "bu geometri için" ekle; genel d iddiası yapılamaz.
6. "Yeni kesin bilgi" (P75 eşiği 0,4–0,5): tek tasarım, tek kiriş seti, 7 PatLLF; "n1'de gözlendi" yaz; "ölçek basamağı" ÇIKARIM kalsın.
7. Başlık/etiketlerde "ön kayıtlı" geçmiyor (grep temiz); "ön yazılı" sorun değil. "DOĞRULANDI" kullanımı yok.

## C. Yapılabilir / yapılamaz

| Yapılabilir | Yapılamaz |
|---|---|
| "ETABS Av/s: d = h − örtü, Vu uç, fyt = min(fy; 413,685) (dayanım terimi), Av,min'de 420; formül ≤ 1,3e-5 (n1, b = 250, f'c = 30)" | "program kesme tasarımı ETABS ile eşleşiyor"; "d farkı yok" (genel) |
| "ETABS non-sway δns'i muafiyetsiz uygular (E17 ×1,0604); program muafiyetli; muafiyetsizde < 0,95 satır 14/11 → 0" | "CD2 çözüldü"; "kolon D/C ETABS ile doğrulandı"; "kalan %2,3 bilindi" |
| "n1'de ETABS PatLLF ≥ 0,5'te bazı kombinasyonlarda alt yüz As'ı artırıyor; eşik 0,4–0,5; mekanizma AÇIK" | "PatLLF çift sayım"; "program P75'te güvenli"; "ETABS varsayılanı yanlış" |
| "Program zarfı F642 (df) ailesini kapsıyor (M3+, V2); dd'de %0,7–1,6 açık" | "ACI 6.4.2 eşdeğerliği doğrulandı"; "tüm-desen gerekli/gereksiz" (T için) |
| "ph/8 açık: ACI gereği; maliyet payı mid %25, n6/n7/n9 %37 (T1 artışının); toplamın ≈ %1–2'si" | "ph/8 ETABS ile aynı"; "burulma etkisi ihmal edilebilir" |

## D. Net tavsiyeler (sırayla)
1. V2E_REPORT/ERRATA'ya düzeltme notu: A tablosundaki dört madde (G11 0,35/0,4, Av/s PL1,0, kombinasyon-bağımsız, F642df/ALL T). Dosya baytı değişmeden ayrı "V2E_ERRATA" olarak.
2. ph/8 açık; T2-1b kodlanmaz (post-processing iki sütun); 2^8 hayır.
3. `NoNonSwayExemption` FEM-only maliyet/D-C etki ölçümü → IA kararı → kod + regresyon.
4. P75 için max kuralı yazılı + iki maliyet; mekanizma testi (kiriş Mu tablosu, PL 0,45).
5. CD2 kapasite/talep ayrıştırması (ucuz, FEM-only).
6. N2: önkoşullar + iki yönlü CD3 bandı tamamlanana dek başlatma; IA onayı şart (kural 10).
