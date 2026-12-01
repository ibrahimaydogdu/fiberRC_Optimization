# Ö3 V1 / V2-a kapı eşikleri (ETABS koşusundan ÖNCE donduruldu; 2026-11-22)

**Kaynak:** `03_Code_Execution/EX3_SPEC.md` §10 (V2-a: "kuvvetler FEM ↔ ETABS ≤ %0,1 statik"), §5.1 (V2-a kapısı "GetActiveDOF altısı True"), §18 WP-6; sayısal eşikler `03_Code_Execution/VALIDATION_SPEC.md` "V2 alt kapıları" (FE1 ≤ %0,5; FE2 ≤ %0,5; FE3 ≤ %0,5; FE4 statik ≤ %0,1) ve Ö1 V3 planı (`EX1_V3_PLAN.md` V3-G ΣFz ≤ %0,1; FE1 uyarı %0,3). Bu dosya koşudan önce yazıldı; **eşikler sonradan değiştirilmez**. Yazan ve uygulayan aynı ajan (bağımsız onay: Critic/IA).

| Kapı | Ölçüt | Eşik |
|---|---|---|
| V1-DOF | `Analyze.GetActiveDOF`: UX, UY, UZ, RX, RY, RZ altısı True (her iki model) | altısı True |
| V1-GEO | ETABS nokta sayısı 27, çerçeve sayısı 42; her çerçevenin uç koordinatları FEM düğümleriyle | sayılar eşit; koordinat farkı ≤ 1e-6 m |
| V1-SEC | her çerçeve için ETABS kesit boyutları (T3 = yerel-2 boyutu = Depth, T2 = Width) = FEM; GetSectProps I33, I22 = FEM; GetTransformationMatrix yönlendirme kosinüsleri = FEM `Axes` (yerel 1, 2, 3); kolon 250 mm X / 300 mm Y (C2/C3 gibi dikdörtgen gruplar yönelimi) | boyut ≤ 1e-9 m; I ≤ %0,01; kosinüs ≤ 1e-6 |
| V1-DIA | kat düğümleri (k ≥ 1) kat diyaframına (D1, D2) atanmış, rijit (semi-rigid = False); taban düğümleri diyaframsız | tüm düğümlerde eşit |
| V1-RES | taban 9 düğümde altı DOF tutulu; diğerlerinde serbest | eşit |
| V1-LOAD | ETABS taban reaksiyon toplamı ile ELLE kapalı form: QPk_f (q = 1) 30,0 kN (panel alanı); G1 = 4,8 x 120 = 576,0 kN; G2 = 5,43 x 120 = 651,6 kN; SW = 25 x Σ(b h L); WX ΣFx = 32,20 + 17,675 = 49,875 kN (negatif reaksiyon); WY ΣFy = 38,64 + 21,21 = 59,85 kN; HX, HY ΣF = 2,0 kN | ≤ %0,1 (bağıl) |
| V2a-G | ΣFz reaksiyon toplamı ETABS ↔ FEM (SW, G1, G2, QPk_f; her iki model) | ≤ %0,1 |
| V2a-FE1 | periyotlar (kütle DOF sayısı kadar mod; her iki model) FEM ↔ ETABS | ≤ %0,5 (uyarı %0,3) |
| V2a-FE2 | taban kesmesi (WX → ΣFx, WY → ΣFy; HX, HY) ETABS ↔ FEM | ≤ %0,1 (statik) |
| V2a-FE3 | düğüm yer değiştirmeleri (U1-U3 ve R1-R3 ayrı) ETABS ↔ FEM: en büyük farkın aynı desendeki en büyük bileşene oranı | ≤ %0,5 |
| V2a-FE4 | çubuk uç kuvvetleri (P, V2, V3, T, M2, M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM: en büyük fark / aynı desen ve aynı tür (kuvvet veya moment) en büyük değeri | ≤ %0,1 |
| V2a-FE4st | aynı karşılaştırma, ara istasyonlar (ETABS çıkış istasyonlarında; kirişlerde ≥ 9 istasyon istenir) | ≤ %0,1 |
| Taban kuralı | referans en büyüğü < 0,01 (kN veya kN·m) ise bağıl oran yerine mutlak fark ≤ 1e-3; yerleşim verisi 0 olan bileşenler "≈ 0" yazılır, N/A yok | |

**Bu turda kapsam dışı (YAPILMADI; kapı satırı olarak "YAPILMADI" yazılır, geçti sayılmaz):** CD1/CD2/CD3 (kolon iki eksenli D/C), B1/B2 (kiriş gerekli As, Av/s), δns/δs eşlemesi, ETABS kombinasyon/tasarım koşusu. Gerekçe: bu tur V2-a'nın statik tutarlılık bölümüdür; ETABS kombinasyon tanımı, tasarım tercihleri, sway/non-sway ve P-Δ (C-9) kararları ayrı bir tur gerektirir (aşağıdaki C-9 notları).

---

## EK-1 (2026-11-22, V2-a hakem turu sonrası): V1-GEO için post-hoc açıklama ve V1-GEO-b

**Dondurulan V1-GEO kapısı DEĞİŞMEDİ; sonucu KALDI olarak kalır** (iç Critic + dış hakem: kapı tanımı sonuç görüldükten sonra daraltılmaz). Açıklama notu (post-hoc, 2026-11-22): analizden önce ETABS nokta sayısı 27 (günlükte `TANI`, 8/8 koşu), analizden sonra 29; fazla iki nokta kat planı merkezinde ve hiçbir çerçeveye bağlı değil. "Rijit diyafram merkez noktası" önceden ÇIKARIM idi; EK-1'deki V1-GEO-b ölçümü bunu ETABS'ten doğrudan okur. Rapor ve `gate_table.md` satırlarında V1-GEO "KALDI (açıklanmış)" yazılır; "GEÇTİ" yazılmaz.

**V1-GEO-b (post-hoc, AÇIKLAYICI alt kapı; V1-GEO'nun yerine geçmez).** Bu kapı sonuç (29 nokta) bilinirken ve `geo_mid` "diyaframlı" çıktısının (fazla noktaların D1/D2 diyaframına atandığı satırı) görülmesinden sonra yazılmıştır; **diyaframsız model sonucu görülmeden önce** dondurulmuştur. Ölçütler (hepsi aynı anda sağlanmalı):

| Ölçüt | Eşik |
|---|---|
| (a) FEM'in 27 düğümü ETABS'te aynı koordinatta bulundu (eşleme sayısı) | 27/27; fark ≤ 1e-6 m |
| (b) ETABS'e ait fazlalık nokta kümesi (analiz sonrası nokta − çerçeve ucu olan nokta) | sayı = kat sayısı (2); her birinin `GetConnectivity` bağlı nesne sayısı 0 |
| (c) fazlalık noktaların (x, y) konumu ↔ ETABS "Centers of Mass and Rigidity" XCM/YCM (kat başına) | ≤ 1e-3 m |
| (d) (c)'deki kütle merkezi ↔ ELLE (ETABS'ten bağımsız; eleman öz ağırlığı + G yayılı yük bileşkeleri) kütle merkezi | ≤ 1e-3 m; plan merkezi (6; 5) ile örtüşme ayrıca kaydedilir |
| (e) KONTROL: aynı model diyafram atamasız (SetDiaphragm ve PointObj.SetDiaphragm yok) kurulup analizden sonra nokta sayısı | = 27 ise "29 = diyafram noktaları" ETABS-DOĞRUDAN; ≠ 27 ise açıklama KANITLANAMADI (rapor eder) |

Etiket: AÇIKLAYICI, POST-HOC. Makalede V1-GEO "geçti" sayılmaz. İleride V3/kampanya için yeni kapı kimliği (V1-GEO-2: "analiz öncesi nokta = FEM; analiz sonrası fazlalık bağlantısız ve kat sayısı kadar") tarihli yazılacaktır.

## EK-2 (2026-11-22, V2b D/C turu): yeni kapılar, koşudan ÖNCE donduruldu

Kaynak/emsal: Ö1 V3 kapıları (`EX1_V3_PLAN.md` §3: V3-CD1/CD2/CD3, V3-B1, V3-B1b, V3-B2, V3-B2b) ve V2 hakem turları. Bu EK `v2b_dc` koşusundan önce yazıldı (kod: `EtabsEx3Dc --mode dc`); **eşikler sonradan değiştirilmez**; geçmeyen kapı KALDI yazılır, eşik oynatılmaz, çözüm uydurulmaz. Yazan ve uygulayan aynı ajan (bağımsız onay: Critic/IA). Tasarımlar: mid, big, min, ort (V2a ile aynı; hepsi lifsiz). İki oturum/tasarım: G (brüt; gravite kombinasyonları) ve W (çatlamış 0,70/0,35; rüzgâr kombinasyonları): FEM rejimiyle aynı (`Analysis3D` rejim 0).

**Eşleme kuralları (kapı değil; atanan ve geri okunan ETABS tercihleri, her tasarım/oturumda `V2b-PREF` ile geri okunur):**
1. Tasarım kodu ACI 318-14. **SDC = A (tercih 5 = 1; ETABS-DOĞRUDAN: 1 = A ... 6 = F, tablo geri okundu)**: Ö3 depremsizdir; ETABS varsayılanı SDC = D, Sds = 0,5 gelir ve Bölüm 18 hükümlerini devreye sokabilir. A ataması Ö3'ün kapsamıyla (yalnız Bölüm 9-22) uyumludur. Etkisi ayrıca ölçülür (V2b-SDC, BİLGİ): `mid` tasarımı varsayılan (SDC = D) ve atanmış (A) ile koşulur; fark raporlanır.
2. **Çerçeve tipi anlamı (ETABS-DOĞRUDAN okundu, 2026-11-22, `v2b_dc/prefs_probe_stdout.txt`):** SetOverwrite(1, v): 0 = Program Determined, 1 = Sway Special, 2 = Sway Intermediate, 3 = Sway Ordinary, 4 = Non Sway (tabloda metin olarak geri okundu). V2a'daki "framing = 1 (program determined)" okuması bu nedenle yorumlanmaz; **V2a'da çerçeve tipi atanmamıştı**. D/C turunda açıkça atanır, programın kat/yön sınıflamasıyla (Q ≤ 0,05 → non-sway) aynı: tüm katlar non-sway ise 4 (Non Sway); sway kat varsa o katın kolonlarında 3 (Sway Ordinary) ve Ds (item 11, 12) = programın δs'i (1/(1−Q); major = M3 = X yönü, minor = M2 = Y yönü).
3. Kolon: K = 1 (item 5, 6), net yükseklik oranı lu/L (item 3, 4, ACI 6.2.5.1; FEM `ClearHeight` ile aynı kural); Cm ve Dns **program belirler** (programın δns'i Cm = 0,6 + 0,4 M1/M2 kullanır; eşleşme CD2 ile ölçülür); e_min: ETABS tercih 3 = açık (varsayılan; M_min = Pu(15,24 + 0,03h), iki eksen ayrı; FEM ile aynı).
4. Kolon donatısı (programın `NBars` / `PerimeterCounts`) ETABS'e Ø20 boyuna, Ø10 etriye, bağ temiz örtüsü 40 mm (bar merkezi 60 mm), R420 (fy 420 MPa) olarak atanır (Ö1 DesignProbe düzeni). Kiriş: bar merkezi 60 mm (üst ve alt), sağlanan As = programın grup As'ı.
5. Kombinasyonlar: FEM `Analysis3D.Combos` (gravite: 1,2D + 1,6L panel desenleri; rüzgâr: Denk. 2-4, yalnız +W) ETABS'te `G##` / `W##` adlarıyla tanımlanır (eşleme tablosu `combo_map.csv`).

**Yeni kapılar (her tasarım × oturum için; hepsi ETABS-EŞLEMELİ, "bağımsız doğrulama" DEĞİL):**

| Kapı | Ölçüt | Eşik |
|---|---|---|
| V2b-PREF | atanan tercihler ve overwrite'lar geri okunur (SDC, çerçeve tipi, K, lu oranı, Ds) | atanan = geri okunan (hepsi) |
| V2b-COMBO-DEF | ETABS'te tanımlı kombinasyon sayısı ve her terimin (ad, çarpan) geri okuması (`GetCaseList`) | FEM ile eşit (oturum başına FEM kombinasyon sayısı; toplam 29 = 23 + 6 beklenir) |
| V2b-COMBO-FZ | her kombinasyonun taban ΣFz'si ETABS ↔ Σ(çarpan × FEM desen reaksiyonu); rüzgâr kombinasyonlarında ΣFx/ΣFy ayrıca | ≤ %0,1 |
| V2b-COMBO-FE4 | kombinasyon uç kuvvetleri (P, V2, V3, T, M2, M3; ilk/son istasyon; 42 eleman) ETABS ↔ FEM `Analysis3D.Face` (aynı kombinasyon, aynı tür en büyük değere göre; taban kuralı V2a ile aynı) | ≤ %0,1 |
| V2b-CD1 | ETABS kolon P-M-M D/C > 1 olup programın D/C'si ≤ 1 olan kolon × kombinasyon sayısı (ETABS: radyal OL/OC; program: `ColumnDesign.DcrWithEffects`, δns / δs / e_min dahil; kolon iki eksenli) | = 0 |
| V2b-CD2 | program/ETABS D/C oranı (ETABS D/C > 0,02 satırlar; tüm kolon × kombinasyon) | en küçük oran ≥ 0,95; en büyük oran BİLGİ (aşırı büyük = ayrı model farkı işareti) |
| V2b-CD3 | kritik D/C (tasarım × oturum maks): (ETABS − program)/ETABS | ≤ %5 (güvensiz yön; güvenli yönde fazlalık BİLGİ) |
| V2b-B1 | kiriş gerekli As (üst, alt) program/ETABS; ETABS gerekli (strength) As > 50 mm² olan kirişler; kombinasyon zarfı üzerinden; program: `BeamDesignGravity.RequiredFace` (eksenel çekme dahil; d = h − 60 mm tek sıra, ETABS bar merkezi 60 mm ile aynı) | 0,98 ≤ oran ≤ 1,10 |
| V2b-B1b | ETABS gerekli As ÷ programın SAĞLADIĞI grup As'ı (her kiriş, üst ve alt, kombinasyon zarfı) | ≤ 1 (Ö1 tautoloji uyarısı: programın As'ı sürekli gerekli As'tır; "marj var" yazılamaz) |
| V2b-B2 | gravite Av/s: ETABS sabitleriyle üretilen program formülü (Vu = ETABS gibi uç istasyon maks; Vc = 0,17(1 + N/3,5Ag)√f′c b d; Av,min kuralı Vu > 0,5 φ Vc) ÷ ETABS ham gereksinimi; gravite kombinasyonları (G oturumu), her kiriş, kombinasyon zarfı | 0,98 ≤ oran ≤ 1,02 |
| V2b-B2b | ETABS ham Av/s gereksinimi ÷ programın sağladığı Av/s (üretim kuralı: Vu(d), grup) | ≤ 1 (ETABS özetinde istasyon ayrılamaz; BİLGİ) |
| V2b-DS | δs eşlemesi: ETABS P-Δ'lı yanal yük durumunda (önyük 1,2D + 1,6L tüm paneller, ardından HX / HY; doğrusal olmayan statik, P-Δ) kat öteleme büyütmesi ↔ programın 1/(1 − Q) (Q: programın kat stabilite indeksi; sway olsun olmasın her kat × 2 yön) | mutlak fark ≤ 0,02. BİLGİ (kapı değil): non-sway sınıflı katlarda programın kullandığı δs = 1,0 ile ETABS büyütmesinin farkı raporlanır (≤ %5,3 beklenir, ACI 6.6.4.3 sınıf eşiği) |

**Karşılıksız / sınırlı bileşenler (baştan etiket; kapı yok, "geçti" sayılmaz, N/A yok):**
- **g10 iki sıralı d** (programın iki sıra boyuna donatıda d'yi küçültmesi): ETABS karşılığı yok (tek d girişi). B1 tek sıra d = h − 60 üzerinden eşlenir; üretim farkı B1b'de görünür. Etiket: UYGULAMA-BAĞIMSIZ.
- **Kiriş eksenel çekme AF:** programın `BeamAxial` çekme terimi ETABS kiriş tasarımında karşılıksız olabilir; B1 satırlarında çekmesiz (nt = 0) program değeri de raporlanır; kapı üretim (nt dahil) değerine uygulanır; fark çekmeye atfedilmez (ÇIKARIM).
- **Kolon kapasite kesmesi, SCWB, birleşim (Bölüm 18):** SDC = A altında devreye girmez; ETABS karşılığı yok (Ö3 depremsiz).
- **Rijit uç bölgesi yok** (iki tarafta): "ETABS ile aynı modelleme kabulü".
- **J = 1,0** (burulma rijitliği değiştiricisi, iki tarafta aynı; çatlamış burulma ölçülmedi).
- **Cm / δns:** ETABS tarafı program belirlemeli; ETABS'ten doğrudan okunamaz (yalnız D/C üzerinden CD2 ile dolaylı).
- **FEM ↔ ETABS aynı kabuller:** kimlik/uygulama testi; makalede "bağımsız doğrulama" denmez.

**EK-2 düzeltme notu (2026-11-22, `v2b_dc` koşusundan önce):** V2b-DS satırı ilk yazımda "non-sway kat: 1,0" ile karşılaştırıyordu; bu, Q = 0,03-0,05 olan katlarda 1/(1 − Q) − 1 > 0,02 nedeniyle kapıyı tanım gereği geçilemez kılıyordu (sınıf kuralı ≠ büyütme formülü). Satır, hiçbir D/C veya P-Δ sonucu görülmeden, yukarıdaki biçime ayrıştırıldı (formül eşlemesi kapı; sınıf tutarlılığı BİLGİ). Diğer EK-2 satırları değişmedi.
