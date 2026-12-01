# Ö3 V2b raporu: ETABS D/C turu (kombinasyonlar, kolon D/C, kiriş As ve Av/s, δs; 2026-11-22/23)

**Etiketler:** PROGRAM = FEM/RcCore çıktısı; ETABS-DOĞRUDAN = ETABS'ten okunan veya ETABS'e atanıp geri okunan değer; ÇIKARIM = yorum, kanıtı yok. **Bu tur bir kimlik/uygulama testidir (ETABS-EŞLEMELİ); "bağımsız doğrulama" DEĞİLDİR** (FEM ve ETABS aynı kabulleri paylaşır: rijit uç yok, brüt/çatlamış 0,70/0,35, J = 1,0 iki tarafta, tek tarafta uygulanan kombinasyonlar). Hiçbir sayı makale bulgusu değildir. "Doğrulandı" denmez. Eşikler `v2a/GATES_FROZEN.md` EK-2'dedir, koşudan önce donduruldu ve **değiştirilmedi**; geçmeyen kapı KALDI yazılmıştır, çözüm uydurulmamıştır.

## 0. Koşu ve araç kaydı
- ETABS 22.6.0; tasarım kodu ACI 318-14; tasarımlar mid, big, min, ort (hepsi lifsiz) ve `mid_sdcD` (mid, SDC = D, çerçeve tipi program belirler). Her tasarım iki oturum: G (brüt; 23 gravite kombinasyonu) ve W (çatlamış 0,70/0,35; 6 rüzgâr kombinasyonu); toplam 29 kombinasyon/tasarım. `ds_*` dört koşu: P-Δ'lı doğrusal olmayan statik (önyük 1,2D + 1,6L, ardından HX/HY).
- Çalıştırıcılar: `run_v2b.sh` (fe4iso, dc x 5, ds x 4; `progress.txt`: ALL_DONE), `run_posthoc.sh`, `run_jfix.sh`.
- **EtabsEx3Dc.exe SHA-256** (üç ayrı derleme; hepsi Ex3Model.dll `0379101b7c167f3b3273fb51111a9167cc6b15f58441994490c99c94ec2a8bd6` ile; dll donmuş):
  - `bin/Release_v2b/` `c3b2badc7e7133876839f356587104afcbd436668b5395b817500fdf95a701a3` (V2-a post-hoc: geo, fe4diag, prefs probe)
  - `bin/Release_v2b_dc/` `39514c9b2115864a64a003928a4fd92a40e37db36c9fc2331f36bcddeeba1526` (fe4iso, dc, ds; bu turun 9 koşu günlüğünde bu hash yazılı)
  - `bin/Release_v2b_j/` `c0e1a77fa4a8282fea2896a34ac5fc553ff492dc42a45b20677a02cb1916ed58` (yalnız J-fix tanı deneyi, `--jfix 1`)
  - Kaynaklar: Program.vb `5c283f2e…`, Dc.vb `41150bd9…`, Dc2.vb `c44178ee…`, Ds.vb `02cac6b5…`, Iso.vb `5c2e4ba4…`, EtabsEx3Dc.vbproj `3d51b4e9…`.
- Kapı tablosu: `gate_table.md` (script `tools/v2b_gate_table.py`; DS bölümü, GATE satırındaki "|fark|" ayraç sorunu giderilerek (regex okuma) script içine alındı), `gate_summary.csv`; ham: `<tasarım>/dc_columns_*`, `dc_beams_*`, `combo_fe4_*`, `combo_map_*`, `console_dc_*`; `SHA256SUMS.txt`.

## 1. Kapı sonuçları (EK-2 eşikleri)
Toplam 99 satır: **78 GEÇTİ, 21 KALDI** (script 95 satır: 74/21; V2b-DS 4/0).

| Tasarım | GEÇEN kapılar | KALAN kapılar |
|---|---|---|
| mid | PREF, COMBO-DEF, COMBO-FZ, COMBO-FE4, CD1, CD3, B2b, DS | CD2 (G, W), B1 (G, W), B2 (G), B1b |
| big | PREF, COMBO-*, CD1, CD2, CD3, B2, B1 (W), B1b, B2b, DS | B1 (G) |
| min | PREF, COMBO-*, CD1, CD2, CD3, B2b, DS | B1 (G, W), B2 (G), B1b |
| ort | PREF, COMBO-*, CD1, CD3, B1 (W), B2b, DS | CD2 (G), B1 (G), B2 (G), B1b |
| mid_sdcD | PREF, COMBO-*, CD1, CD3, B2b | CD2 (G, W), B1 (G, W), B2 (G), B1b |

**Geçen bileşenler (PROGRAM ↔ ETABS-DOĞRUDAN, kimlik testi):**
- V2b-PREF: atanan = geri okunan (overwrite sayısı 132/114/150/114/72; fark 0; SDC mid 1 (A), mid_sdcD 4 (D)).
- V2b-COMBO-DEF (23 + 6 = 29 kombinasyon, terim sayısı 197 + 40), V2b-COMBO-FZ (ΣFz ve ΣFh fark %0,00000), V2b-COMBO-FE4 (uç kuvvetleri en büyük bağıl fark %0,0010-0,0225; eşik %0,1; marj V2a'dan geniş çünkü kombinasyonlarda panel-yük desenleri karışıyor; en büyük fark W06).
- V2b-CD1: ETABS D/C > 1 olup program ≤ 1 olan kolon x kombinasyon sayısı **0** (5 tasarım x G/W, 414 + 108 satır/tasarım).
- V2b-CD3: kritik D/C farkı (ETABS − program)/ETABS: mid G %0,65, W −%4,63; big −%10,97/−%44,58; min −%12,69/−%10,28; ort −%0,03/−%11,44; mid_sdcD %1,88/−%3,36. Negatif = program daha yüksek (güvenli yön). **Güvenli yöndeki büyük fark (big W −%44,58) BİLGİ; "program ETABS'e uyuyor" değil, programın farklı (muhafazakâr) olduğunu gösterir.** Neden incelenmedi (δns/Cm/e_min veya radyal eğri farkı olabilir: ÇIKARIM yok, BİLİNMİYOR).
- V2b-B2b: ETABS ham Av/s ÷ programın sağladığı Av/s en çok 0,5178-0,7892 (eşik ≤ 1; istasyon ayrılamaz, BİLGİ).
- V2b-DS: ETABS P-Δ büyütmesi ↔ 1/(1 − Q), her kat x 2 yön: mid 0,00591, big 0,00167, min 0,01538, ort 0,00402 (eşik ≤ 0,02; min için marj dar: 0,01538).

**KALAN kapılar (KALDI; eşik oynatılmadı):**
- **V2b-CD2** (program/ETABS D/C en az 0,95): mid G 0,939 (G01 E11; 14 satır < 0,95), mid W 0,940 (W05 E11; 2 satır), ort G 0,944 (G11 E4; 1 satır), mid_sdcD G 0,937 (26 satır), W 0,936 (2 satır). big, min geçti (≥ 0,955). İhlaller küçüktür (en kötü %6,4 düşük; ≥ 0,936) ve **güvensiz yöndedir** (program < ETABS), ancak CD1 (güvenlik kapısı) 0 ve CD3 geçti. Ratio en büyük değerleri 1,14-1,46 (BİLGİ; program daha muhafazakâr).
- **V2b-B1** (kiriş gerekli As, program/ETABS 0,98-1,10): G oturumunda dört tasarımın dördünde, W'de mid ve min'de KALDI. En küçük oranlar: mid 0,502 (G), 0,437 (W); big 0,803 (G); ort 0,749 (G); min 0,275 (G), 0,643 (W). **min tasarımında "en büyük oran 683960" bir sentinel**: program, E27 üst yüzünde 1e9 (kesit yetersiz/uygulanamaz işareti) döndürür; ratio olarak yorumlanmaz. Örüntü: üst yüzlerin çoğunda oran 1,000 (aynı değer); sapma ağırlıkla **alt yüz (açıklık, desenli canlı yük) gravite oturumunda** (ör. mid G E27 alt: ETABS 777,0 mm² ↔ program 595,6 mm² [=sağlanan]; mid G E25 üst: ETABS 725,0 ↔ program 502,3). **Neden BİLİNMİYOR** (olası ama doğrulanmadı: ETABS'in desen zarfı/istasyon seçimi, kiriş kolon-yüzü kesit momenti farkı). Rapora "program ETABS'ten düşük gerekli As verir" bulgusu yazılabilir, ancak neden iddia edilemez.
- **V2b-B1b** (ETABS gerekli As ÷ programın sağladığı As, ≤ 1): mid max 1,3044 (E27 alt; 8 yüz > 1), ort 1,3352 (E27 alt; 6 yüz), min 3,6386 (4 yüz), mid_sdcD 1,3044 (8 yüz); big 1,0000 (0 yüz). **Anlamı: bu tasarımlarda ETABS'in istediği alt donatı programın sağladığından % 30 kadar fazla olabilir.** (Ö1 tautoloji uyarısı geçerli: program As'ı sürekli gerekli As'tır; bu kapıdaki aşım program ile ETABS arasında gerçek bir gerekli-As farkıdır.)
- **V2b-B2** (gravite Av/s, program formülü ÷ ETABS, 0,98-1,02): mid 0,941-1,000, min 0,943-4,730, ort 0,949-0,981 KALDI; big 1,000 GEÇTİ. min E37'de ETABS 0,053 ↔ program 0,25 mm²/mm: program Av,min kuralını uyguluyor, ETABS uygulamıyor (Vu > 0,5 φ Vc eşiğinin iki tarafta farklı yorumu: ÇIKARIM; kodlardaki eşik ETABS-DOĞRUDAN okunmadı).

## 2. SDC = A (atanan) ↔ SDC = D (ETABS varsayılanı) duyarlılığı (V2b-SDC, BİLGİ; yalnız `mid`)
- Karşılaştırma: `mid` (SDC = A; çerçeve tipi programın sınıflamasıyla atanmış: Non Sway veya Sway Ordinary + Ds) ↔ `mid_sdcD` (SDC = D, çerçeve tipi program belirler).
- ETABS kolon D/C: kritik D/C G 0,8304 → 0,8407, W 0,9122 → 0,9234; satır bazında D/A oranı G 0,9988-1,0127, W 0,9471-1,0131 (tüm 414 + 108 satırın değeri değişir, en büyük mutlak fark 0,0104 G, 0,0153 W). **Programın D/C değerleri SDC'den bağımsızdır (fark 0, beklenen).** ETABS'te kolon D/C'nin SDC ile değişmesi (hem artış hem azalış) ETABS'in kapsamı değişen bir kontrol uyguladığını gösterir (ÇIKARIM: çerçeve tipi atamasının farkı ve/veya SDC'ye bağlı Φ ve e_min kuralları); hangisi olduğu ayrıştırılmadı (iki değişken aynı anda değişti: SDC ve çerçeve tipi).
- Kiriş gerekli As/Av/s: ETABS değerleri 32 (G) ve 18 (W) satırda farklı (en büyük 92,1 mm² G, 31,4 mm² W; program değişmez).
- Kapı sonuçları: CD1 0, CD3 geçti; CD2 G'de ihlal sayısı 14 → 26, W'de 2 → 2 (min oran 0,939 → 0,937, 0,940 → 0,936); B1, B1b, B2 aynı sonuç (KALDI). Yani SDC = D, kapı hükümlerini değiştirmez ama CD2 kalmasını belirgin artırır.
- **Bölüm 18 etkisi:** SDC = A altında ETABS Bölüm 18 kolon/kiriş kapasite kontrolleri (güçlü kolon/zayıf kiriş, özel sarılma, kapasite kesmesi) devreye girmez (EK-2 karşılıksız bileşen listesi). SDC = D koşusunda ETABS D/C farkları yüzde birkaç mertebesindedir (G'de ±%1,3; W'de alt sınır −%5,3), yani OAPI üzerinden okunan P-M-M D/C'de ek bir Bölüm 18 kolon dayanımı kuralı büyük etki göstermez; **ancak ETABS OAPI'de kolon kapasite kesmesi/SCWB kontrolleri okunmadı, bu bileşenler "ETABS ile doğrulanamadı" (V2 Ö1 sınırlaması ile aynı)**. ACI 318-14 SDC kategorileri: A-B sıradan (Bölüm 1-17), C orta (18.4), D-F özel (18.2, 18.6-18.8); Ö3 depremsiz olduğu için SDC = A atamasının gerekçesi kapsamdır (EK-2 madde 1), ETABS varsayılanı SDC = D'nin Ö3 yükleme kapsamı ile örtüşmemesi nedeniyle D/C'ye yanlışlıkla Bölüm 18 sınırlarının girmesi yalnız yukarıdaki yüzde birkaçlık fark kadardır (BİLGİ).

## 3. δs eşlemesi (V2b-DS, ETABS-DOĞRUDAN)
ETABS P-Δ büyütmesi (Δ_PD/Δ_lin) ↔ 1/(1 − Q): mid 1,041-1,048 (fark ≤ 0,0059; programın kat 1 Y sway δs = 1,05365, diğer üç kat-yön non-sway), big 1,013-1,017 (**fark ≤ 0,0017**; hepsi non-sway), min 1,093-1,116 (≤ 0,0154; hepsi sway: 1,084-1,131), ort 1,031-1,033 (≤ 0,0040). (Satır değerleri `ds_<tasarım>/console_ds_<tasarım>.txt`'te; özet `gate_table.md` DS bölümünde.) **Eşleme: ETABS büyütmesi 1/(1 − Q)'dan en çok 0,0154 (min kat 1 Y) farklıdır; "δs formülü ETABS ile aynı" denmez, "kapı eşiği ≤ 0,02 içinde" denir.** BİLGİ: non-sway sınıflı kat-yönlerde programın δs = 1,0 ve ETABS büyütmesi 1,013-1,048 (≤ %5,3 beklenen; ACI 6.6.4.3 sınıf eşiği) → sınıf kuralı büyütmeyi %5'e kadar yok sayar. Çerçeve tipi: tüm katları non-sway → ETABS "Non Sway" (4), sway kat varsa "Sway Ordinary" (3) ve Ds = programın δs'i.

## 4. Karşılıksız / sınırlı bileşenler (etiket; geçti sayılmaz)
- g10 iki sıralı d (ETABS karşılığı yok): UYGULAMA-BAĞIMSIZ; B1 tek sıra d = h − 60 üzerinden eşleniyor; farkı B1b'de görünür.
- Kiriş eksenel çekme AF: B1'de nt = 0 değeri de raporlandı (mid G, ort W vb.'de nt = 0 ve nt dahil min/max aynı: bu tasarımlarda çekme etkisi görülmedi; neden atfı yok).
- Kolon kapasite kesmesi, SCWB, birleşim (Bölüm 18): SDC = A'da devrede değil; SDC = D koşusunda da OAPI ile okunamadı.
- Rijit uç yok; J = 1,0 (burulma değiştiricisi; J-fix tanısı için §5); Cm/δns ETABS'te "program determined" (yalnız CD2 ile dolaylı).
- FEM ↔ ETABS aynı kabuller: kimlik testi, "bağımsız doğrulama" değil.

## 5. V2-a FE4 marj tanısı (J düzeltme deneyi): bkz. `v2a/posthoc/FE4_DIAG.md` Bölüm 11
J(ETABS) ile J(FEM, Roark) farkı kiriş kesitlerinde %0,037-0,69; J düzeltmesi (J değiştiricisi = J_FEM/J_ETABS, yalnız tanı) altında FE4 farkları 1e-6 ve altına iner. Bu yüzden V2a/V2b'deki 0,001-0,09 % bağıl FE4 farkları J (burulma) uyumsuzluğundan doğru gibi görünür, ancak yalnız mid ve min'de denendi.

## 6. Sınırlamalar ve yapılmayanlar
1. 5 koşuda KALDI kapıları (CD2, B1, B1b, B2) giderilmedi; kapı tanımı/eşik oynatılmadı; neden analizi yapılmadı (BİLİNMİYOR).
2. V2b-SDC iki değişkeni (SDC, çerçeve tipi) birlikte değiştirdi.
3. DS yalnız W oturumunda (P-Δ ön yük 1,2D + 1,6L tüm paneller).
4. Lifli kesit, kampanya, pilot yok; tüm tasarımlar lifsiz.
5. Hiçbir sonuç "bağımsız doğrulama" değildir; makale bulgusu değildir.
