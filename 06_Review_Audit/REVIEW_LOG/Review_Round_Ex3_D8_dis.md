# Review_Round_Ex3_D8_dis.md — Bağımsız dış hakem: Ö3 (D-8 DOF/Wy, D-2, D-3, makaledeki rol)

**Tarih:** 2026-11-22 · **Rol:** bağımsız dış hakem (iç Critic raporu görülmeden yazıldı) · **Girdi:** `EX3_SPEC.md` v0.2, `V0B_FINDINGS.md` (v0b + v0c), `v0c_log.txt`. Yeni analiz koşulmadı; yeni sayılar log'dan elle türetildi (ÇIKARIM).
**Hüküm: KÜÇÜK-ORTA REVİZYON.** D-8 için (i) uygun. Ancak log'un kendisi, ekibin henüz yazmadığı iki ek sorunu gösteriyor (yerçekimi yük yolu ve DOF'un yerçekimine etkisi). Bunlar çözülmeden Ö3 sonuçları, hakem gözünde yük yolu belirsiz bir problem üzerine kurulmuş olur.

---

## 1. Mühendislik değerlendirmesi

**1.1 Tezin EDB'si 3B model değil.** UX, UZ, RY açık, geri kalanı kapalı: her X hattı bağımsız bir düzlem çerçevedir. Bu durum Wy'yi etkisiz kılmakla kalmaz; RX kapalı olduğu için Y kirişleri uçlarında dönmesi sıfır (ankastre) çalışır ve kolonlara moment vermez; kolonlarda Y doğrultusunda eğilme yerçekimi altında da yoktur. Yani "iki eksenli kolon tasarımı" tezde fiilen tek eksenlidir ve 5 m kirişlerin tasarım momentleri (wL²/12) çerçeve davranışından değil kısıttan gelir. V0c sonuç bölümü bunu yalnız "Wy geçersiz olabilir" diye yazıyor; kapsam daha geniş (ÇIKARIM; ETABS'te kiriş uç momentleri ve kolon M2'nin yerçekimi altında okunmasıyla doğrulanır).

**1.2 Yerçekimi yük yolu sorunu (en önemli yeni bulgu).** Log: Live FZ = 432,00 kN. Kat 10,00 ve çatı 2,00 kN/m çizgisel yükleri yalnız X doğrultulu kirişlere (36 m/kat) uygulanırsa 36·10 + 36·2 = 432 kN eder: birebir. Alan yükü korunsaydı 120 m² × (4,00 + 0,80) = 576 kN olurdu. Modelde yük %25 eksik; 5 m kirişlerde yük yok gibi görünüyor, orta X hattında ise 5 m yerine 2,5 m tributary uygulanmış görünüyor. Dead için aynı oran (≈ %72–75). Bu yorum, kiriş başına yük okuması yapılana kadar hipotezdir; ama basit aritmetikle tek tutarlı açıklamadır. Sonuç: N&C'nin üç boyutlu iki yönlü bir sistemi (L/h = 17 her iki grupta, Tablo 9: iki kiriş grubunun da yük taşıdığına işaret) tezin modelinde bire bir betimlenmemiş. Spec'teki "Okuma B" tezin modelini betimliyor olabilir, ama **hakem "tez modeli = denge-tutarlı örnek" varsayımını kabul etmez.**

**1.3 Rüzgâr vektörü.** Wx: 2,30/4,60 = 0,92 × 2,5/5; düğüm 2,53/5,05 = 1,01 × 2,5/5. Yani 5–7 m bandı yalnız ≈ 1 m yükseklik kadar uygulanmış; toplam 56,10 kN, tam cephe (0,92·5 + 1,01·2) × 10 m = 66,2 kN'un %85'i; spec'in kat kuvveti kuralıyla 49,88 kN'un %112,5'i. Üç farklı "doğru" toplam var; hakem "hangi kural, neden" diye soracaktır. Ayrıca rüzgâr yalnız rüzgâr-yüzlü kolonlara uygulanmış, emme yok, diyafram yok. Wy için EDB zaten anlamsız.

**1.4 Basit ters kontroller (iyi haber).** Kolon yönelimi (I33 ile T2·T3³/12 ve uç kuvvetlerinde Wx → V2/M3) ve Wx taban kesmesi = uygulanan toplam, V0c'nin okumasının güvenilir kısımlarıdır. Eksen adlandırması (B-1) arama uzayını değiştirmez (C1–C3 x, y aralıkları aynı).

---

## 2. Kararlar

### D-8: (i) tam 3B DOF + etkin Wy, tez EDB'si yalnız Wx kıyası — ÖNERİ: (i) kabul, "yalnız Wx kıyası" ifadesi daraltılsın
- **Neden (i):** N&C sistemi 3B ve x–y rüzgâr (kaynakla uyum); spec 3B kuruludur; (ii) tek eksenli fiilen bilinen bir modelleme kısıtını yeniden üretir. Hakem (ii)'yi, "kısıtlı DOF'lu modeli neden yeniden ürettiniz" diye reddeder.
- **Daraltma:** tez EDB'sinden Wx kıyası da tek başına temiz değildir, çünkü aynı modelin yerçekimi tarafı DOF'tan etkilenmiştir (1.1) ve yük yolu 1.2'dir. Tez EDB'si **validasyon aracı olmamalı**; FEM'in doğrulaması FEM ↔ yeni, kendimiz kurduğumuz ETABS modeli (V2-a) ve, isteğe bağlı olarak, tezdeki X–Z hatlarının düzlem çerçeve olarak yeniden çözümü (yük okuması V0d'den sonra) ile yapılmalıdır.
- **Risk:** (i) gereği 3B'de rüzgâr yük yolu ve diyafram tanımı yapılmalıdır (D-2/D-3). Çalışan bir 3B modelle tezin Ö3 sayıları uyuşmayacaktır; bu beklenen ve makalede açıklanması gereken bir durumdur (3. bölüm).
- **Doğrulama kapısı:** ETABS tarafında `GetActiveDOF` altı DOF'un tümü True olarak okunmalı (V2-a kapısı); FEM'de aynı. Bu, tezdeki hatanın bu çalışmada tekrarlanmadığının kayıtlı kanıtı olur.

### D-2 (rüzgâr)
- **Öneri:** ana seri = N&C Tablo 1 basınçları × tributary kat kuvvetleri (basit, makalede tek paragrafta yazılabilir, tekrarlanabilir); EDB vektörü duyarlılık noktası; Wy için EDB ana seri olamaz.
- **Gerekçe:** EDB vektörünün toplamı hiçbir yazılı kuralla örtüşmüyor (1.3); kaynak (N&C) yalnız basınç verir, kuvvet vektörü vermez; makale okurunun sayıları yeniden üretebilmesi için kural yazılı olmalı. Spec'teki "ana seri = EDB" ön kaydı **pilot ve kural dondurmadan önce**, V0c kanıtıyla ve tarihle değiştirilirse bütünlük korunur; revizyon kayıtlıdır.
- **Risk:** hakem "neden ön kaydı değiştirdiniz" diyebilir; yanıt: kanıt (Wy etkisiz), sonuç görülmeden, dondurma öncesi. Duyarlılık W × {0,5; 1; 1,5} + EDB vektörü ek materyalde.

### D-3 (diyafram/döşeme)
- **Öneri:** V0b'nin "diyaframsız" önerisi **geri alınsın.** 3B modelde ana kabul = **rijit diyafram** (RC döşeme gerçeği; FEM = ETABS); diyaframsız varyant ek materyal. Kiriş çizgisel yükü korunur (alan nesnesi yok), ama yük dağılımı için aşağıdaki D-9.
- **Gerekçe:** diyaframsız 3B'de rüzgâr ve Q (g7) yük yolu belirsizdir (yük zayıf eksenli kiriş eğilmesiyle komşu hatlara geçer); diyaframla kat kesmesi/ötelenme tanımlıdır. Kiriş eksenel çekmesi ≈ 0 olur; PCR-24 kodlu ama pasif beklenir.
- **D-9 (yeni): yerçekimi yük yolu.** 1.2 doğrulanırsa seçenek (A) iki yönlü, alan yükünü koruyan üçgen/yamuk çizgisel yükler (6 m kirişe yamuk, 5 m kirişe üçgen; spec'in panel desenleri D-4 ile uyumlu) veya (B) tek yönlü. **Öneri A.** Beklenen sonuç: talep N&C B1 kesitinin kapasitesinin 1,7–2,3 katı (spec elle hesap); kutu fizibilite testi pilotun ilk soruları arasında kalır. Sonuç ne olursa olsun ana metinde "yük yolu, kaynakta açık olmadığından iki yönlü alan yükü korunumu ilkesiyle kurulmuştur" ifadesi ve (B) için ek materyal duyarlılığı.

---

## 3. Ö3'ün makaledeki rolü

1. **Rol:** "3B yerçekimi + rüzgâr (deprem yok) rejiminde üçüncü örnek", 42 elemanlı; kaynak verisi (geometri, yük büyüklüğü, kesit aralığı, grup yapısı) N&C'den, **sonuçlar tamamen bizim hesabımızdan**; N&C ile sayısal kıyas yok (spec yasakları korunur: "yeniden üretildi", "ucuz/pahalı", USD ↔ TL).
2. **N&C ile tutarlılık:** N&C 3B'dir; bizim model de. Beyan edilecek sapmalar: E = 200 GPa, ACI 318-14 (Küba standardı değil), ACI Tablo 5.3.1'den farklı kombinasyon katsayıları (N&C'ninki), kiriş fc' {30, 40}, yük yolu seçimi (D-9), rijit diyafram, üst kat ötelenmesi kısıt değil rapor (D-7).
3. **Tezin geçersiz Wy sonuçlarının makaleye girmemesi:** Tezin Ö3 tasarım sonuçları (kesitler, maliyet) **makalede yer almaz ve kıyaslanmaz**; tezden yalnız geometri, yük büyüklükleri, grup yapısı teyit verisi alınır. Makalede "tezdeki hatalar düzeltildi" gibi ifade **kullanılmaz** (makalenin konusu bu değil, dahası yazar ST'nin kendi tezi); yöntem bölümünde olgusal cümle yeterlidir: "Model altı serbestlik derecesi etkin olacak biçimde kurulmuştur." Tez ve makale sonuçlarının farklı olması makalede bir cümleyle "yöntem tezden farklıdır (3B tam DOF, rijit diyafram, yeniden kurulan yük yolu)" biçiminde açıklanır.
4. **Seda Turan tezine dürüst atıf:** tez, ilgili veri ve ilk model kaynağı olarak atıf alır (APA 7). Bulgunun kendisi (DOF kısıtı ve yerçekimine etkisi) önce ST'ye ve IA'ya kanıtlarla özel olarak iletilmeli; tezde düzeltme veya erratum kararı ST'nindir ve makale metninin içinde tartışılmaz. Tezdeki sayıların başka yayınlarda kullanılıp kullanılmadığı sorulmalı (varsa ST/IA karar verir).
5. **Beklentiler:** lif = 0 oranı yüksek olabilir (Ö1: 173/180); "lif ekonomik/pahalı" yok. Ö3'ün bilimsel katkısı: yöntemin iki yönlü kolon, desenli yük, rüzgâr ve ACI hükümleri altında 3B'de çalıştığının gösterimi; duyarlılık tabloları. Ö1 de 3B olduğundan, Ö3 farkı rejim (deprem yok, rüzgâr var) ve lif=0 riskidir. Dolayısıyla Ö3 makalenin **ikincil** örneği olarak konumlanmalı.
6. **Çıkış kuralı:** V0d + pilotta kutu fizibilitesi yok veya 6 haftayı aşan işlem süresi varsa Ö3 ek materyale taşınır (şimdi yazılsın).

---

## 4. Yapılacaklar (öncelik sırasıyla)

1. **V0d (salt okuma, yeni ETABS koşusu):** kiriş başına çizgisel yük (X ve Y kirişleri ayrı), yerçekimi altında 5 m kirişlerin uç momentleri (wL²/12 mi), kolon M2; Dead/Live toplamı elle toplam karşılaştırması; 5–7 m rüzgâr bandı yüksekliği.
2. IA kararı: D-8 (i), D-2 revizyonu, D-3 geri alınması (rijit diyafram), D-9 (A/B).
3. Spec v0.3 + revizyon kaydı; ön kayıtta tarihli değişiklik notu.
4. Kod: rijit diyafram (master-slave), kat rüzgâr kuvveti (Wx: 32,20 + 17,68 = 49,88 kN; Wy: 38,64 + 21,21 = 59,85 kN) birim testi; V2-a kapısı "GetActiveDOF = altısı True".
5. ST ve IA'ya özel not (DOF kısıtı, yerçekimine etkisi, kanıt: v0c_log.txt §A ve §C, yük aritmetiği).
6. Ön kayıt: duyarlılıklar (W, EDB vektörü, D ± %10, D-9 B seçeneği, diyaframsız), lif=0 raporu, çıkış kuralı.
7. Kod hükümleri A-satırları (ACI 6.4.3, 6.6.4.5.4; B-5).

**Kalan riskler:** 1.1 ve 1.2 V0d'de yanlışlanabilir (ama aritmetik 432 kN birebir olduğundan olasılığı düşük); A yük yolu kutu fizibilitesini bozabilir; rijit diyafram ve yük yolu değişimi spec'in zamanını (4–6 hafta) uzatabilir; tezin Ö3 sonuçlarıyla farkın ST'ye iletilme biçimi hassas bir insan sorunudur ve IA'nın yönetmesi gerekir.
