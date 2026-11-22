# Review_Round_Ex3_spec_dis.md — Dış hakem: EX3_SPEC.md v0.1 (Örnek 3, N&C 2022, 3B 42 eleman)

**Tarih:** 2026-11-21. **Rol:** dış hakem (yapısal mühendislik, betonarme çerçeve optimizasyonu, ETABS). **Girdi:** `03_Code_Execution/EX3_SPEC.md`, `01_Literature/THESIS_EXAMPLE_DATA.md`. Kaynak PDF ve EDB bu turda açılmadı; aşağıdaki sayılar spec'teki verilerden yapılmış kaba mühendislik çıkarımıdır (ÇIKARIM etiketli), bulgu değildir.

## KARAR: KÜÇÜK REVİZYON

Spec disiplinli (kanıt tablosu, etiketler, yasaklar, ön kayıt). Kodlamaya geçmeden önce aşağıdaki R1–R3 kapatılmalı; geri kalanı V0 sonrası netleşebilir.

---

## 1. Taslak kurallar (rüzgâr, diyafram, mesnet, ±W, servis sınırı) ve duyarlılık

**En sonuç-belirleyici belirsizlik rüzgâr değil, Tablo 1 yüklerinin yorumudur (R1).** Spec D, L değerlerini kN/m² alan yükü sayıp iki yönlü üçgen/trapez eşdeğeriyle kirişe aktarıyor. Kaba kontrol (ÇIKARIM): q_u = 1,2·4,8 + 1,6·4,0 ≈ 12,2 kN/m²; 5×6 m panelde 6 m'lik iç kirişe iki taraftan ≈ 40–47 kN/m gelir, mesnet momenti ≈ 200 kN·m mertebesi. N&C Tablo 4 kesiti B1 = 200×350 bununla uyuşmaz (kapasite sınırında veya altında); yükler kiriş üzerinde çizgisel (kN/m) verilmişse moment ≈ 4 kat küçük ve 200×350 makul. İki okuma arasında kiriş talebi ~4 kat farklıdır; bu, kiriş grubu optimumunu, kutu tavanına (h ≤ 600, b ≤ 400) yaklaşmayı, lif/sehim sonuçlarını doğrudan belirler. Rüzgâr ise: toplam kat kesmesi ≈ 60 kN, devrilme momenti ≈ 280 kN·m, toplam yerçekimi ≈ 1 800 kN; yanal talep gravitenin %5'i mertebesinde. Beklenti: g7 (Q) ve g9 pasif, rüzgâr yalnız 1,2D+1,4W+0,5L ve 0,9D+1,4W ile kolon eğilmesine ve kolon ucu çekmesine hafif katkı verir.

- **R1 (zorunlu, V0'ın ilk adımı):** EDB'den yük tipi (alan yükü/çizgisel, birim) okunur; ek olarak N&C Tablo 4 kesitleri + Tablo 8 maliyeti (hacim/çelik geri-hesabı, birim fiyat Tablo 2) ve Tablo 4 kesitlerinin bizim modelde D/C'si okumayı çapraz teyit eder. Okuma "alan yükü" çıkarsa, kutunun fizibilitesi (tek bir kutu içi tasarım tüm kısıtları sağlıyor mu) pilotun ilk sorusu olur; kutu tavanı sıkışırsa (Ö1 ABC dersi) bu raporlanır, post-hoc genişletme ayrı etiketli ek koşu olur.
- **Rüzgâr kat kuvveti (D-2):** Taslak (kat payı 3,5 m / 1,75 m, basınç 0,92/1,01, rüzgâra dik cephe) mantıklı ve kendi içinde tutarlı. Sınırlar: (a) 0,92 "0–5 m" bandı 1. kat paylaşımının (0–5,25 m) hemen hepsini kapsar, sorun yok; (b) basıncın yalnız rüzgâr yüzü mü, net (rüzgâr yüzü + emme) mü olduğu belli değil; net okuma kuvveti ~1,3–1,6 kat artırabilir. V0'da EDB değeri yoksa duyarlılık: W × {0,5; 1,0; 1,5} ve "net basınç" varyantı, optimumda sınırlayıcı kısıtın değişip değişmediği tek tabloyla (ek materyal). Rüzgâr pasifse bu tablonun mesajı "sonuç rüzgâr varsayımına duyarsız" olur ve bu da yeterlidir.
- **Dış merkezlik:** yok kabulü, simetrik plan ve diyafram merkezi için makul; burulma yalnız yük dağıtımı simetrisi bozulursa görünür. Makalede tek cümle.
- **Diyafram (D-3):** rijit diyafram + membran döşeme makul. Ancak FEM (kiriş yükü eşdeğeri) ile ETABS (alan yükü + diyafram) yük yolu farkı, V2-a'da kolon eksenel/moment ve kiriş mesnet reaksiyonunda sistematik fark yaratır (özellikle üçgen/trapez eşdeğerinin süreklilik etkisini ihmal etmesi). V2-a toleransı kiriş yük aktarımı için ayrı belirlenmeli ve sapma beyan edilmeli. Önerim: ETABS final modelde de kiriş çizgisel yükü kullanmak (Ö2 ile uyumlu, yük yolu belirsizliğini kaldırır), alan yükü varyantı ek kontrol.
- **Mesnet:** ankastre makul (N&C temel bildirmiyor; SAP2000 çerçeve modellerinde alışılmış). Duyarlılık sınırlı (yalnız alt kat kolon momenti ve δs); tek cümle beyan yeterli, ayrı koşu gerekmez.
- **±W (D-6'yla birlikte):** 4 yön dahil etmek doğru; simetrik planda ± farkı yok ama maliyeti düşük. Not: N&C 1,2D+0,8W ve 0,9D+1,4W ACI 318-14 Tablo 5.3.1'de bu biçimde yoktur (ACI: 1,0W servis düzeyi, 0,9D+1,0W). N&C katsayıları esas kalsın (kaynak sadakati), ACI varyantı ek materyal: kabul. Ancak "1,4W" ACI 318-14 ile uyumlu olduğu iddia edilmemeli (yasak listesindeki "ACI uyumlu" ile tutarlı).
- **Servis ötelenme sınırı (D-7):** raporla, kısıt yapma; kabul. Üst kat Δ/H değerini ve H/400–H/500 gibi yaygın eşiklere kıyasını raporda ver (kısıt değil, bağlam). Rüzgâr zaten küçük olduğu için sınır bağlayıcı olmayacak; tersine eşik koyup "sağlandı" demek sahte güvence verir.
- **Çatlamış rijitlik (0.7):** N&C "reduction by cracking" diyor, katsayı bilinmiyor. Bizim modelin kullandığı katsayıyı (ACI 6.6.3.1.1 mi, Ie mi) spec'e yaz; N&C'den farkı beyan et. Rüzgâr pasif olsa da δs ve g7 bundan etkilenir.
- **Sıralama (duyarlılık önceliği):** 1) yük yorumu (R1), 2) beton birim ağırlığı/öz ağırlık içeriği, 3) rüzgâr net basınç/çarpan, 4) çatlamış rijitlik, 5) mesnet, 6) ±W.

## 2. ACI 318-14 + MC2010 ile tasarım ve N&C kıyası (iddia sınırı)

- Çerçeve: "N&C'nin **problem tanımı** (geometri, yük, değişken kutusu, kombinasyonlar) alındı; tasarım hükümleri ACI 318-14 + fib MC2010; sonuçlar farklı tasarım bazının ürünüdür." Karşılaştırma **doğrulama değil, bağlam**: N&C optimumu ile bizimkinin kesit ve maliyet eğilimleri yönce tartışılır.
- Yapılabilir: (a) N&C Tablo 4 tasarımının bizim program ve ETABS'te değerlendirilmesi (D/C, gerekli donatı, sehim) "yeniden değerlendirme, varsayımlar altında" etiketiyle; sonuç "bizim kısıt setimizde sağlıyor/sağlamıyor" biçiminde ve hangi kısıtın belirleyici olduğu ile; (b) kesit boyutu örüntüleri (kiriş h/L, kolon C1<C2<C3 sırası) niteliksel; (c) göreli sonuç (lifli/lifsiz fark) kendi içinde.
- Yapılamaz: "N&C hatalıdır/yetersizdir", "N&C optimumu bizimkinden pahalı/ucuz", USD ↔ TL maliyet kıyası, "N&C sonuçları yeniden üretildi", "algoritma N&C'nin BBO'sundan üstün". Birim fiyat, standart, yazılım (SAP2000 ↔ ETABS/kendi FEM), E = 220 GPa ve katsayı farkı birlikte sistematik fark üretir; ayrıştırılamaz. Bu yüzden **N&C sonuçları kapı değildir** (spec doğru).
- Kuba standardı: "uygulanmadı" beyanı yeterli; ACI Tablo 5.3.1 farkı R1'deki beyanla birlikte.
- Lif tarafında N&C'de lif yok; lif katkısı yalnız bizim ekimizdir (MC2010 + gizli tedarikçi fR). Bu bölümde tek ham sayı olarak N&C'ye atıf verilmemeli.

## 3. Ö2 bulguları Ö3'te tekrar eder mi; yeni riskler

**Beklenti:** evet, daha güçlü. Gerekçe: lif katkımız kesme (Q17 ΔVF) tarafında; kirişler yerçekimi ağırlıklı eğilme/sehim ile belirleniyor, etriye çoğu yerde Av,min. Lifin işleyebileceği alan dar; 90 TL/kg'da lif=0'a yapışma (Ö1 Faz 3c: 173/180) Ö3'te de büyük olasılıkla görülecek. Sonuç: Ö2'deki gibi bir **fiyat eşiği** ifadesi ("eşik altında lif tercih edilir/edilmez") raporlanır; "lif ekonomik değil" yargısı yasak kalır.
Lifli ≥ lifsiz sorunu: lifli kutu lifsizin üst kümesi olduğundan lif=0'a düşen lifli koşular fark değil arama gürültüsü ölçer; (i) lifli senaryoda lif=0 koşu oranını raporla, (ii) fiyat taraması (90 TL/kg'dan 0'a kadar, 5–6 nokta) ile başa-baş eğrisi, (iii) zorunlu-lif kolu (doz ≥ alt sınır) ek materyal.
Yeni riskler:
1. **Yük yorumu** (R1) en büyüğü.
2. **Kutu tavanı/tabanı:** alan yükü okumasında grup 1 kirişleri h = 600/b = 400'e yapışabilir; yük çizgisel çıkarsa kolon ve kiriş tabana (250×200) yapışabilir; her iki durumda "optimum" değil "kutu kenarı".
3. **İki eksenli kolon:** biaxial D/C donatı yerleşimine (her yüzdeki çubuk sayısı, köşe çubukları) bağlı; Ö2 tek eksenli idi. Yerleşim kuralı sabitlenmeli ve beyan edilmeli; ETABS'te aynı yerleşim (Section Designer ya da kolon donatı düzeni) verilmeli yoksa V2-a'da D/C kıyası anlamsız.
4. **Burulma:** 3B'de kenar kirişlerde burulma; kiriş çizgisel yük kullanıldığında equilibrium torsion yok, uyumluluk burulması ACI 22.7.4.1 ile ihmal edilir; makalede açık beyan ve ETABS'te burulma tasarımının kapalı olduğu not edilmeli.
5. **Kiriş-kolon birleşimi ve donatı sığma:** 200 mm kiriş, 250 mm kolonda çubuk aralığı/örtü sığması; türetilmiş donatının b'ye sığması (net aralık ≥ ACI 25.2.1) kısıt veya kontrol olarak dahil edilmeli (Ö2'de varsa taşı).
6. **δs/6.2.6 iki eksen:** rüzgâr küçük olduğu için δs ≈ 1; M₂ ≤ 1,4 M₁ iki eksende ayrı uygulanacağını açık yaz.
7. **Desen yükü FE maliyeti:** 12 hat × 2 kat × 3 desen = 72 yük durumu; FE süresi pilotta ölçülmeden kampanya takvimi (1–3 gün) güvenilmez.
8. **Beton sınıfı kısıtı:** kiriş fc' {30,40} lifsizde N&C kutusunu daraltıyor (D-5). Kabul, ama lifsiz tam kutu (25–40) kolunun ek materyalde olması şart (N&C ile bağlam kıyası bu kolla yapılmalı, daraltılmış kolla değil).

## 4. Kampanya ve doğrulama sırası

- **Değişkenler:** 12 + lif (2 grup × tip, doz = 4) = 16; lifsiz 12. Arama uzayı 784 M × lif çarpanı; 10 000 FE tavan makul. Ön kayıt: yönteme göre BTO/ATO tüm-boyut, YAKO; 30 koşu; Mann–Whitney U + Holm; eşit FE; "optimum/yeterli/düzleşme" yok. Ö1 dersiyle uyumlu.
- **Ek öneri:** aynı bütçede rastgele arama tabanı (cross-check, rakip değil); en iyi bulunan, tüm yöntemlerin birleşik en iyisi ve yöntemler arası yayılım birlikte; yöntemler arası fark yorumlanırken Ö1 bulgusuna bağlı kalınır (yöntem bazında değişir).
- **Pilot:** 100 FE yeterli süre ölçümü için; ayrıca fizibilite sorusu (kutu içi uygun çözüm bulundu mu, kutu kenarında mı) pilotun çıkış kriteri olsun; IA'ya tek sayfa.
- **Sıra önerisi:** V0a (yük yorumu: EDB + N&C Tablo 8 geri-hesabı; **R1**) → V0 (grup, rüzgâr, diyafram, E, mesnet) → kod → birim testleri + Ö2 regresyonu (Ex2 donuk, dokunulmaz) → V1 (reaksiyon toplamı elle) → V2-a (FEM ↔ ETABS: statik ≤ %0,1; D/C; iki eksen kolon yerleşimi aynı) → pilot ve fizibilite → kampanya → V3 → V5 → hakem. V4 (ötelenme) V2-a içine alınabilir çünkü rüzgâr küçüktür; mm↔m çift kontrol zorunlu (AGENTS kural 4).
- **V3:** Ö2 etiketleri korunsun; "ETABS lifli kirişi doğruladı" yasak; ETABS-LİF-KATKISIZ etiketi.
- Kampanya sonuçları görüldükten sonra kural eklenmez; kutu genişletme gerekirse yeni, etiketli seri.

## 5. Zorunlu düzeltmeler (kodlama öncesi)

- **R1:** Yük yorumu (alan vs çizgisel, kN/m² vs kN/m) V0a ile kapatılsın; spec §3'teki "alan yükü" satırı bu okumaya bağlı bir VARSAYIM olarak etiketlensin; kutu fizibilite testi eklensin.
- **R2:** İki eksenli kolon donatı yerleşim kuralı, burulma ve donatı sığma kontrolü §5'e eklensin; çatlamış rijitlik katsayısı yazılsın.
- **R3:** §11'e fiyat taraması, lif=0 oranı raporu, lifsiz tam-kutu (25–40) kolunu ve rastgele arama tabanını ekle; yasak listesine "N&C optimumuna kıyasla ucuz/pahalı" ekle.

## 6. Özet

Karar **KÜÇÜK REVİZYON**. Spec'in rüzgâr, diyafram, mesnet ve servis sınırı taslakları makul; rüzgâr kısa ve pasif olacağı için duyarlılık tek tabloyla yeter. Asıl risk Tablo 1 yükünün alan mı çizgisel mi okunmasıdır (kiriş talebinde ~4 kat fark); V0'da EDB ve Tablo 8 geri-hesabıyla önce kapatılmalı. N&C kıyası bağlamsaldır, doğrulama değildir. Ö2'deki lif bulgusunun (fiyat eşiği, lif=0 yapışması) Ö3'te de beklenmeli; kampanya tasarımı uygun, pilot fizibilite ve süre ölçümü içermeli.
