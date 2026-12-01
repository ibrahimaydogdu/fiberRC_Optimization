# Ö3 kapı dosyası sürüm 4 (GATES_V4): V2d, PCR-Ö3-T1 DLL'si ile P00/P75 kimlik kapıları (2026-11-23)

**Etiket:** İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. Kaynak: `06_Review_Audit/REVIEW_LOG/Review_Round_Ex3_V2c_ic.md` ve `_dis.md` ortak tavsiyeleri (PatLLF kuralı, T1, ileriye dönük yuvarlama toleransı, GATES_V4 koşudan önce, üçlü SHA günlüğü).

**Salt-eklemeli kural.** `v2a/GATES_FROZEN.md` (sürüm 1 + EK-1 + EK-2) ve `v2c_diag/GATES_V3.md` (sürüm 3) bu dosyayla DEĞİŞTİRİLMEZ; baytları korunur. Bu dosya V2b/V2c eşiklerini yeniden yazmaz, aşağıda açıkça belirtilen yeni kimliklere uygular. **Bu dosya ETABS koşusundan ÖNCE yazıldı ve SHA-256'sı koşu günlüğüne (`GATES SHA-256` satırı) ve `SHA256SUMS.txt`'ye yazılır; harici zaman damgası yok (commit Gemini'de; Claude git'e yazmaz).** Eşikler koşu sonuçlarına bakılarak oynatılmaz; geçmeyen kapı KALDI yazılır. Yazan ve uygulayan aynı ajan (bağımsız onay: Critic/IA).

## 1. Kayıt kapanışları (GATES_V3 §1 açık kayıtları; iç Critic §6 madde 3, dış hakem §6 madde 3)

| Kayıt | Karar | Durum |
|---|---|---|
| Görevde belirtilen `104234048fc5…` | **KAPATILDI: kaynak belirlenemedi, hiçbir hesaba bağlanamaz, kullanılmaz.** Silinmez; "aktarma hatası" varsayılmaz. IA yanıtı ("hesap yok / bilmiyorum") olgu kanıtı sayılmaz. Makalede yalnız `fa3d1d2f5fd6668b9016cafbaf1c79a4f11e0662ddbe5a49336e7a5403f21b02` ve "harici zaman damgası yok" beyanı geçer. | KAPATILDI (V2d, otomatik mod; GATES_V3 baytları DEĞİŞMEDİ, kapanış bu dosyada ve EX3_SPEC §21'de) |
| "C-9 notları" göndermesi (GATES_FROZEN) | Değişmedi: AÇIK (ilk sürümde bölüm var mıydı bilinmiyor). | AÇIK |

## 2. Karşılaştırma kuralları (koşudan önce yazıldı)

**R-PAT (PatLLF kuralı; iki katmanlı, iç Critic §1 tavsiyesi).** ETABS ACI 318-14 tercih 16 (PatLLF): **P00 (PatLLF = 0, açık desen kombinasyonları) BİRİNCİL** kimlik/doğrulama kuralıdır; **P75 (PatLLF = 0,75, ETABS varsayılanı; açıkça atanır) ZORUNLU EŞLİK** (her tasarım iki PatLLF değeriyle koşulur ve ikisi de raporlanır; P75 P00'ın yerine geçmez). Her iki durumda kapı tablosu ayrı sütunlarla verilir. Kural bu kapı dosyasında koşudan ÖNCE sabitlenmiştir (V2c'deki post-hoc seçim değil, kampanya öncesi ileriye dönük kural). PatLLF'in anlamı (kaynak: `Evidence/DesignGuides/CFD-ACI-318-14.pdf`, SHA-256 `6e9e44322cbc5bc8125ed8c63e28268c818741100b01f1b19f21c63357e689eb`, 3 086 351 bayt, PDF s. 23, bölüm 3.2): "PL is the live load multiplied by the Pattern Live Load Factor. The Pattern Live Load Factor can be specified in the Preferences." (varsayılan kombinasyonda 1,2D + 1,6(0,75 PL) + 0,5Lr, ACI 5.3.1b, 6.4). Kılavuz PatLLF'in elle tanımlı kombinasyonlarda (PL yük durumu içermeyen; bizim G01...) neden etkili olduğunu **belgelemiyor** → **AÇIK/BİLİNMİYOR**; "çift sayım" yazılmaz.
**P75 eşlik raporu (ön kayıtlı duyarlılık):** P75'te ETABS gerekli As > programın sağladığı As + tolerans ise "ETABS varsayılanında yetersiz" etiketiyle ek tabloya girer; "ETABS As ile yeniden donatı" = max(program, ETABS-P75) farkı (kg çelik) BİLGİ olarak raporlanır (V4-P75-EKSİK).

**R-TOL (ileriye dönük yuvarlama-duyarlı tolerans; yalnız V4 kimliklerinde; eski GEÇTİ/KALDI hükümleri "yuvarlama gürültüsü" notuyla KALIR, geçmişe dönük oynatılmaz).** ETABS gerekli As ve Av/s değerleri tek duyarlıklı sayısal gürültü taşır (V2b-J: 1,00000077, 1,000001; ETABS tablosu 1 mm² çözünürlüklü). Tolerans: |program − ETABS| ≤ **1,0 mm²** (As, mm²) veya ≤ 1e-4 × referans (hangisi büyükse); Av/s için ≤ 1e-4 × referans veya ≤ 1e-3 mm²/mm. Yalnız "≤ 1" türü ve eşik-yakını sınıflandırmalarda uygulanır; oran bantlarının (0,98–1,10) kendisi değişmez. GÜVENSİZ/GÜVENLİ etiketi ratio < 0,98 / > 1,10 iken ve |fark| tolerans dışındayken verilir ("oran 1,0000 iken GÜVENSİZ" yazılmaz).

**R-SINIF (tasarım sınıfları).** Kapı taşıyan: **sınıf U** = programın kendi kıstasına göre uygun (T = 0, T1 DLL ile, tüm g ≤ 0) ve **sınıf K** (V2c kıstası: kesit uygun ve kolon D/C ≤ 1; g5 ihlali olabilir; mid, big, ort bu sınıfta olabilir: sınıf Ö3 raporunda tasarım başına yazılır). Kapı taşımayan, bilgi amaçlı: **sınıf M** (min; kutu tabanı, programın kıstasına göre uygun değil; sentinel ayrı sınıf). Yeni tasarımlar (N1...) Ex3Runner (T1 DLL; kısa FEM araması: YAKO/BTO/ATO) en iyi uygun çözümlerinden seçilir ve kısıta yakınlık ölçütü: kolon D/C en az bir grupta ∈ [0,90; 1,00] (program, T1 DLL); seçilen x vektörleri koşudan önce yazılır (`v2d/SELECTED_DESIGNS.md` ve `v2d/design_classes.csv`).

**R-LIF.** ETABS'te lif karşılığı yoktur; tüm tasarımlar lifsiz. Lifli kesit karşılaştırma kuralı (ETABS = lifsiz kapasite varsayımıyla programın lifli kesitinin yalnız etriye/boyuna donatı gereksinimi) bu dosyada kapı DEĞİLDİR; lifli senaryo bu turda doğrulanmaz ("YAPILMADI").

## 3. Kapılar (kimlikler YENİ; her tasarım × oturum (G, W) × PatLLF (P00, P75); eşikler V2b EK-2 ile aynı, aksi belirtilmedikçe)

| Kimlik | Ölçüt | Eşik / kural | Not |
|---|---|---|---|
| V4-PREF, V4-COMBO-DEF, V4-COMBO-FZ, V4-COMBO-FE4 | EK-2 ile aynı (T1 DLL; kuvvetler J DLL ile bit-bit aynı olduğu ayrıca V4-REG ile sınanır) | EK-2 | koşu günlüğünde GATE satırı |
| V4-REG | J DLL (`fea9969f…`) ↔ T DLL: Analysis3D istasyon/yüz kuvvetleri, SwayPart, Sustained (tüm kombinasyon × eleman × istasyon) dökümü; mid, big, min, ort + yeni tasarımlar | **bit-bit aynı (SHA-256 eşit)**; ayrıca burulma gerekmeyen tasarımlarda Ex3Result özeti bit-bit aynı | FEM-only, `v2d/regress/` |
| V4-UNIT | Ex3ModelT.Tests | eski 140 test geçer (0 başarısız) + yeni T1 testleri geçer | `tests_exT.txt` |
| V4-B1 | gerekli As program/ETABS, zarf (ETABS As > 50 mm²), yüz bazlı (üst/alt), yön etiketli; program = **T1'li** eleman×kombinasyon gerekli As (eğilme RequiredFace + Al/2; eleman×kombinasyon Tu'sundan, ETABS gibi) | 0,98–1,10; |fark| ≤ R-TOL ise geçer sayılır | sentinel (program ≥ 1e8) ayrı sınıf; yalnız sınıf U ve K kapı; P00 birincil, P75 eşlik |
| V4-B1b | ETABS gerekli As ÷ programın SAĞLADIĞI grup As'ı (T1'li; üst ve alt, zarf) | ≤ 1 + R-TOL | tautoloji uyarısı: "marj var" yazılmaz; B1'in doğrudan sonucu |
| V4-B2 | gravite Av/s: program formülü (ETABS sabitleriyle; burulma gerekliyse VRebar anlamı: Av = max(kesme, min − 2 At/s)) ÷ ETABS VRebar | 0,98–1,02 | CFD s.3-50: "Av/s is increased to satisfy this condition"; G oturumu |
| V4-B2b | ETABS (VRebar + 2 TTrnRebar) ÷ programın sağladığı Av/s (etriye) | ≤ 1 + R-TOL | BİLGİ (ETABS özetinde istasyon ayrılamaz) |
| V4-CD1, V4-CD2, V4-CD3 | EK-2 ile aynı | CD1 = 0; CD2 min ≥ 0,95 (ağırlıksız); CD3 ≤ %5 güvensiz | CD2 KALDI olarak kalabilir (V2c) |
| V4-CD2b | ETABS D/C ≥ 0,5 × oturum kritik ETABS D/C olan satırlarda program/ETABS | ≥ 0,95 | V3 CD2b ile aynı |
| V4-T-ENV | FEM burulma zarfı (kiriş elemanı, tüm istasyon) **G ve W oturumları AYRI** + toplam; eşik φTth, φTcr (Ex3Dump `tenv`) ↔ ETABS: elemanın TLngRebar > 0 durumu | durum uyuşmazlığı (FEM Tu ≥ φTth, ETABS TLng = 0 veya tersi) = **0**; muaf: eşik-yakını |Tu/φTth − 1| ≤ %2 (sayılır, raporlanır); ETABS eşiğinin eksenel kuvvet terimi (Tablo 22.7.4.1c) ve etriye eksen ofseti 44,45 mm farkı program T1'inde YOK (bilinen fark) | G ve W ayrı satır |
| V4-T-AL | ETABS TLngRebar ÷ program Al (eleman zarfı; her ikisi > 0) | 0,98 ≤ program/ETABS ≤ 1,02 (iç Critic: ±%2) | Al = max(talep, ACI 9.6.4.3 min); ETABS 459 mm2 (mid BG2, V2c) ↔ hesap ≈ 457,5 |
| V4-T-AT | ETABS TTrnRebar ÷ program At/s (talep) (her ikisi > 0) | 0,98–1,02 | |
| V4-T-DUY | |Tu/φTth − 1| ≤ %0,5 olan tasarım×eleman sayısı | BİLGİ (J ±%0,5 kuvvet duyarlığı; karar çevirebilir) | |
| V4-DESEN | ACI 6.4.3.2 desen tamlık testi (FEM): program gravite zarfı ↔ tüm 2^8 panel yük durumunun kesin üst sınırı (M3 ±, V2, T) | BİLGİ; oran program/sınır raporlanır; ACI eşdeğerliği ayrıca DOĞRULANAMADI | `v2d/patterns/` |
| V4-P75-EKSİK | P75'te ETABS As > program sağlanan As + R-TOL olan (eleman, yüz) sayısı ve eksik çelik kütlesi (kg) | BİLGİ ("ETABS varsayılanında yetersiz" etiketi) | |

**Yasak iddialar (V2c hakem listesi aynen geçerli; ek):** "ETABS ile doğrulandı / bağımsız doğrulama"; "PatLLF çift sayımdır"; "program ETABS'ten güvenli"; "burulma ihmal edilebilir"; "uyumluluk burulması nedeniyle Tu azaltıldı"; "kapılar önceden kaydedildi" (yalnız: koşudan önce depoya yazıldı, harici zaman damgası yok); herhangi bir V2d sayısı makale bulgusu; "T1 ETABS'le eşleşti" (yalnız kapı hükmü ve sayı).

## 4. Koşu günlüğü (üçlü SHA)

Her ETABS koşusu günlüğüne şunları yazar: (1) kod: `Ex3Model.dll` SHA-256, `EtabsEx3De.exe` SHA-256, tasarım x vektörü SHA-256; (2) kapı dosyası: bu dosyanın SHA-256 ve bayt sayısı (`--gates`); (3) ETABS: `ETABS.exe` ve `ETABSv1.dll` SHA-256 + dosya sürümü, `GetVersion`; PatLLF argümanı. Tüm çıktı dosyalarının SHA'sı `SHA256SUMS.txt`.
