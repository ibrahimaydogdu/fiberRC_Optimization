# max(program, ETABS) raporlama/telafi kuralı (V2f, 2026-11-23): koşudan ÖNCE yazıldı

**Etiket:** İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. Kaynak: `Review_Round_Ex3_V2e_ic.md` §B(5), `_dis.md` §2(5). **Durum: YAZILI KURAL (kodlanmadı, hiçbir tasarıma uygulanmadı).** Harici zaman damgası yok; "ön kayıtlı" denmez, yalnız "koşudan önce depoya yazıldı". Bu kural optimizasyonun parçası DEĞİLDİR; kampanya ve program kodu değişmez.

## 1. Neyi ve neden

P75 (ETABS PatLLF = 0,75) alt yüz gerekli As'ı programınkini aşabiliyor (V2d: ≤ %34); ETABS tarafındaki mekanizma AÇIK (V2E_REPORT §2, V2F_REPORT §3). Bilinmeyen bir mekanizmaya karşı kural **telafidir, açıklama değildir**: nihai ETABS-karşılaştırmalı tasarım, programın ve ETABS'in gerekli donatısının büyüğüyle donatılır ve iki maliyet ayrı yazılır.

## 2. Tanım (grup ve yüz bazında)

Kiriş grubu g, yüz f ∈ {alt (As⁺), üst (As⁻), kesme (Av/s), burulma boyuna (Al), burulma enine (At/s)}.

`A_max(g, f) = max( A_prog(g, f) , A_ETABS(g, f) )`

- `A_prog(g, f)`: programın o grup ve yüz için SAĞLADIĞI donatı (çubuk düzeni yuvarlamasından sonraki gerçek alan; kesmede seçilen etriye/aralıktan gelen Av/s). Gerekli değil, sağlanan alan kullanılır (tautoloji uyarısı: "marj var" yazılmaz).
- `A_ETABS(g, f)`: g grubundaki **tüm elemanların**, **tüm istasyonlarının** ve **tüm kullanılan kombinasyonların** ETABS gerekli değerlerinin en büyüğü; kiriş yüzleri için ETABS-DOĞRUDAN `GetSummaryResultsBeam_2` (TopArea/BotArea; VRebar, TLngRebar, TTrnRebar). Kombinasyon kümesi: **PatLLF = 0 (P00) ve PatLLF = 0,75 (P75) koşularının birleşimi**; iki ayrı sütun hâlinde: `A_max[P00]` ve `A_max[P00 ∪ P75]`.
- Kesme için ETABS sütunu: ETABS'in kendi Av/s değeri (ETABS sabitleri: κ = 0,1661, fyt = min(fy; 413,685), Vu uç istasyonu; V2E_REPORT §3); Av,min bölgesinde ETABS 420 MPa kullanır (ETABS Av,min = 0,35 b/420; V2F_REPORT §2). Programın Av/s'i ACI SI sabitleri ve Vu(d) ile hesaplanır. Max kuralı bu iki değeri doğrudan karşılaştırır, ETABS sabiti programa konmaz.
- Yüz bazı: alt, üst, kesme, burulma ayrı hesaplanır, ayrı raporlanır; yüzler arası telafi yok.
- Kolonlar kapsam dışıdır: ETABS kolon D/C > 1 çıkarsa bu bir BULGUDUR (saklanmaz, kural ile "düzeltilmez"; dış hakem §2(2)).

## 3. Donatının yeniden kurulması (kural zinciri)

1. `A_max(g, f)` bulunur; |A_max − A_prog| ≤ R-TOL (As için 1,0 mm², Av/s için 1e-4 × referans; GATES_V4 R-TOL) ise "max uygulanmadı" yazılır.
2. Fark varsa programın `BeamLayout` kuralı (çubuk çapı kataloğu, en çok 2 sıra, net aralık g10, ACI 25.2) ile yeni çubuk düzeni kurulur; yerleşmezse "YERLEŞMEDİ" yazılır (sessiz gevşetme yok).
3. Minimumlar yeniden uygulanır: As,min (ACI 9.6.1.2), Av,min (ACI 9.6.3.3), Al,min ve At/s,min (ACI 9.6.4.3), ph/8 ve 300 mm etriye aralığı sınırı (ACI 9.7.6.3.3; açık).
4. Kesmede etriye çapı ve aralığı programın seçim kuralıyla yeniden seçilir; aralık yuvarlaması programdaki gibidir.

## 4. ETABS yeniden kontrolü (zorunlu, kuralın parçası)

Nihai (max) donatı ile tasarım **yeniden ETABS'e verilir** (aynı model, aynı kombinasyonlar, P00 ve P75):
- kirişte: ETABS gerekli As ≤ sağlanan As (+R-TOL), her yüz için (V4-B1b mantığı, **zarf düzeyinde**; "marj var" yazılmaz);
- kolonlarda: ETABS D/C ≤ 1 (CD1; boş-geçiş uyarısı GATES_V5_DRAFT.md);
- sonuç tablosunda "dolu/boş" satırı: max-kuralı gerçekten bir şey değiştirdi mi (fark sayısı, TL).
ETABS'te D/C > 1 veya gerekli As > sağlanan As kalırsa durum `KALDI` yazılır; kural ikinci kez uygulanmaz (yeni döngü yok, yeni yazılı karar ve IA onayı ister).

## 5. İki maliyet (ayrı satır, ayrı ad)

| Büyüklük | Ad | Tanım |
|---|---|---|
| C_prog | **Program optimumu / program tasarımı maliyeti** | programın sağladığı donatı, program maliyet fonksiyonu ve fiyat seti |
| C_max | **ETABS-telafili maliyet** (max-kuralı sonrası) | `A_max` donatısı, AYNI maliyet fonksiyonu ve fiyat seti, aynı beton/kalıp/kolon |
| ΔC | fark | `C_max − C_prog` (TL ve %); yüz bazında ayrıştırma (alt, üst, kesme, burulma; çelik kg ve TL) |

- C_max'a **"optimum" denmez**: yeniden optimize edilmemiş, programın amaç fonksiyonunun minimumu değildir.
- Her satır Excel formülüyle üretilir (AGENTS kural 2): `Miktar × Birim Fiyat`; kaynak `04_Results/Maliyet_Metraj.xlsx` düzeni. Elle yazılmış hücre yok.
- İki sütun: `[P00]` ve `[P00 ∪ P75]`.

## 6. PatLLF adlandırma ve gerekçe

- PatLLF = 0'a "ETABS varsayılanı" denmez (varsayılan 0,75'tir). P00 = "desen yük faktörü sıfır, açık desen kombinasyonları". Birincil seçim gerekçesi: P75'te ETABS'in alt yüz gereksinimi kullanıcı kombinasyonlarının dışında bir iç mekanizmadan geliyor (adı konmuş kombinasyon yok; V2F_REPORT §3); bu mekanizma API'de görünmediği için programın açık kombinasyon kümesiyle karşılaştırılabilir değildir (AÇIK).
- Nihai tasarımların hiçbiri "ETABS varsayılan desen yük faktörüyle tasarlanmış" diye sunulmaz, `A_max[P00 ∪ P75]` sütunu bu iddiayı taşımaz; yalnız "ETABS PatLLF 0,75 koşusunun gerekli donatısı da karşılandı (telafi)" denir.

## 7. Yapılamaz iddialar

"program P75'te güvenli/yeterli"; "ETABS varsayılanı yanlış/çift sayım"; "C_max optimumdur"; "max-kuralı ACI gereğidir"; "P75 mekanizması bilindi"; "ETABS ile doğrulandı" (yalnız V3'te ve lifsiz kapasite için, "ETABS yeniden analizi" başlığıyla).

## 8. Kayıt

| Öğe | Değer |
|---|---|
| Bu dosyanın SHA-256 | `V2F_REPORT.md` ile birlikte `04_Results/ex3/v2f/SHA256SUMS.txt` |
| Uygulama betiği | YAZILMADI (kural önce, betik GATES_V5 ile birlikte) |
| Uygulandığı tasarım | YOK |
