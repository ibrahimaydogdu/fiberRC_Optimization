# S2_MESKENAS_PREREG.md: Ön kayıt (hesaptan ÖNCE; mühürlenir)

Tarih: 2026-12-15. Yazan: Claude Code. Onay: IA, "Meskenas karşılaştırmasını başlat" (2026-12-15). Statü: ikinci kısmi karşılaştırma adayı; ek materyal adayı; ana metne giriş yok; Critic + IA bekler. **"S2 kapandı" ve "model doğrulandı" denmez.** Kaynak: Meskenas, A., Ramanauskas, R., Sokolov, A., Bacinskas, D., Kaklauskas, G. (2021). *Structures*, 34, 3363–3375, doi:10.1016/j.istruc.2021.09.070 (`Papers/Scopus_C_adaylari/1-s2.0-S2352012421009176-main.pdf`, SHA-256 `d344124c28d574cf1eca327ac94bdf26fdef63fc3550601f50fd7657bf331857`). Okuma notu: `01_Literature/S2_FULLTEXT/GRUP1_C1-C4.md` (C-3).

## 1. Kirişler (11)
Dört noktalı eğilme (açıklık 3000 mm, üç eşit parça), 3 lifsiz referans (PC) ve 8 lifli kiriş: Seri 1 (ρ = %1,0; 3Ø18) ve Seri 2 (ρ = %0,6; 3Ø14) lif tipi 1 (Vf 0,5/1,0/1,5 %), Seri 3 (ρ = %0,3; 2Ø12) lif tipi 2 (Vf 0,3/0,6 %). Kesit b = 280, h = 300 mm. Göçme biçimi metinde BULUNAMADI; "tested to failure" ve "All the charts terminate at the ultimate moment Mu" (s.3369). Tüm 11 kiriş hesaba alınır; çıkarma yoktur.

## 2. Girdiler
Makine okunur tablo: `s2_inputs.csv` (SHA-256 `SHA256SUMS_prereg.txt`). Birimler mm, MPa, kN·m.
- b, h, d, As1, fc, fy: Tablo 6 (s.3368), kiriş başına yayınlanan değerler (alıntı: "Main characteristics of the test beams"; fc "represents the cylindrical strength from Ø150 × 300 mm cylinders"). Basınç donatısı (2Ø6, As2 = 57 mm²) modele girmez (program basınç donatısını ihmal eder; Conforti karşılaştırmasıyla aynı).
- fR1, fR3: Tablo 4 (s.3368), seri-doz bazında; Tablo 4 başlığı "The residual flexural tensile strength parameters fRi"; ortalama olduğu belirtilmemiştir, **ortalama kabul edilir** (programın beklediği karakteristik fRk değildir; sapma beyan edilir). EN 14651 kaynağı: s.3366 "In accordance with the EN14651 [14] recommendations ... 26 SFRC beams of 150 × 150 × 600 mm". fR2, fR4 kullanılmaz.
- Mexp (ölçülen Mu): sayısal tablo YOKTUR; Şekil 8'deki ("From strains", yeşil) moment-eğrilik eğrisinin son noktası okunmuştur (yazarlar: "moment–curvature results estimated from the average strains will be used in further analysis", s.3369). **Okuma kuralı (hesaptan önce sabit):** Şekil 8 gömülü raster görüntüsü (PDF görüntü nesnesi, 300 ppi) çıkarılır; eksen kalibrasyonu ızgara çizgilerinin piksel satırlarından; her yeşil eğri bileşeninin en sağdaki 5 sütunundaki piksel merkezinin momenti Mexp olarak alınır, 0,1 kN·m'ye yuvarlanır (betik: `digit.py`; görüntü ve betik mühürlenir). Çizgi kalınlığı 0,7–1,9 kN·m olduğundan **okuma belirsizliği ±1 kN·m** (≈ ±%1) kabul edilir; panel b'de iki eğri (S2-SFRC1_0.5 ve _1.0) neredeyse çakışık sonlanır (81,7 ve 81,6), eşleştirme etiket çizgisine göredir.
- Açıklama: Mexp, şekil momentinin kendi tanımıdır. Şekildeki momentin öz ağırlığı içerip içermediği metinde BULUNAMADI (yük ölçümü dinamometre; "500 kN dynamometer"). Öz ağırlık momenti (g = 25 kN/m³, b×h = 0,28×0,30 m, açıklık 3 m; orta açıklıkta wL²/8) ≈ 2,36 kN·m.

## 3. Model konfigürasyonu
Conforti karşılaştırmasıyla aynı: programın gerçek `RcCore.SfrcBeam.Flexure(b, h, d, As, fc, fy, p, lcs).Mn`, dondurulmuş `RcCore.dll` (SHA-256 `14f84b7552de4020dd653cde19a5e7ccf258b0afa491f6f0be476751a6bdbeef`), kaynak ve DLL değişmez; γc = γs = γF = 1, φ = 1; ANA = Linear = True, EpsFu 0,02, wu = min(lcs·εFu; 2,5 mm), lcs = 0,7·h = 210 mm; ACI 318M-14 basınç bloğu. fc ve fy kiriş başına Tablo 6 değeri olduğu gibi (karakteristik indirgeme yok).

## 4. Hesaplanan büyüklükler
Her kiriş için Mmodel, R = Mexp/Mmodel; lifsiz referans model (fR1 = fR3 = 0) FRC kirişleri için R0; lif artışı her FRC kirişi için ΔMexp = Mexp(FRC) − Mexp(aynı serinin PC'si), ΔMmodel = Mmodel(FRC) − Mmodel(aynı serinin PC'si) (PC ile FRC'nin fc/fy farkı modelde de yer alır).

## 5. Kabul bantları (donmuş; Conforti ön kaydıyla aynı değerler; yalnız ANA konfigürasyona uygulanır)
- **G0 (lifsiz taban; önce):** 3 PC kirişinin her biri R ∈ [0,93; 1,07]. G0 KALIRSA FRC karşılaştırması yorumlanamaz.
- **G1:** 8 FRC kirişinin her biri R ∈ [0,90; 1,10]; 8'in ortalaması R ∈ [0,95; 1,05]; CoV ≤ %5.
- **G2:** (a) 8 FRC kirişinde ortalama |R − 1| lifli model için lifsiz-referans modelinkinden (ortalama |R0 − 1|) küçük; (b) 8 FRC kirişinin her birinde ΔMmodel/ΔMexp ∈ [0,5; 1,5].
- **G3 (işaret; geçti/kaldı değil):** ort R(PC), ort R(FRC), kiriş başına R − 1; R > 1 = model Mexp'i düşük hesaplar (muhafazakâr).
- Sonuç dili: G0–G2 geçerse "bu veri kümesiyle uyumlu (kısmi karşılaştırma)"; biri kalırsa olduğu gibi raporlanır; bant ve konfigürasyon revize edilmez; kalibrasyon yoktur.

## 6. Duyarlılık varyantları (önceden listelenir; hepsi raporlanır; hiçbiri "ana" seçilmez)
- Model: V-lcs100 (lcs = 100 mm), V-lcs200 (lcs = 200 mm), V-RP (Linear = False).
- fR ölçeği: ×0,8 ve ×0,6 (Tablo 4 değerlerinin ortalama olup olmadığı belirsiz; ANA'da ×1,0).
- Mexp: (i) Mexp − 1 kN·m, (ii) Mexp + 1 kN·m (okuma belirsizliği), (iii) Mexp + 2,36 kN·m (öz ağırlık eklenmiş).
Her varyant için aynı bantlar ve G3 satırları bilgi için satır satır raporlanır.

## 7. Yasak ve serbest cümleler
Yasak: "model doğrulandı"; "S2 kapandı"; "lif ekonomik/pahalı"; "Mu şekilden hassas okundu"; Örnek 1–3 için doğrulama; "lifli ≥ lifsiz"; "iki bağımsız çalışmada doğrulandı" (Conforti ile birlikte bile). Serbest: bantlar ve varyantlar satır satır; tek tek veri kümesi ve yöntem sınırları.

## 8. Sınırlar (olduğu gibi)
Mexp şekilden okunmuştur (±1 kN·m); fR ortalama kabulü; göçme biçimi bilinmiyor; tek yazar grubu; iki lif tipi (kancalı, 55 ve 50 mm); h = 300 mm Örnek 3 aralığının alt sınırıdır (b = 280 mm içindedir); Seri 3'te fy = 800 MPa; pozitif monotonik eğilme; kesme, sarılma, sismik ve çerçeve davranışı sınanmaz; Örnek 3 beton sınıfı (C30/C40) kapsamı: fc 48–65 MPa.

## 9. Mühür
Bu dosya, `s2_inputs.csv`, `digit.py` ve `fig/f8-001.png` hesaptan önce SHA-256'lanır (`SHA256SUMS_prereg.txt`); sürücü ve çıktılar mühürden sonra üretilir.
