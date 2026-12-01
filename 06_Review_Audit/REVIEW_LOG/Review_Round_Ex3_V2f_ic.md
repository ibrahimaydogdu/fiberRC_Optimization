# İç Critic (kıdemli hakem): Ö3 V2f turu (2026-11-23)

**KARAR: KOŞULLU ONAY (tanı turu olarak).** V2f, V2e'nin açık uçlarını ucuz ve izlenebilir biçimde daralttı; errata dürüst ve ham veriyle tutarlı. Sayıların hepsi yeniden üretildi, sapma yok. Zayıf noktalar: (i) "dd kapsaması 1,000" büyük olasılıkla tanım gereği; (ii) kolon "talep kapandı/kapasite farkı" 3 satır, tek kesit tipi (4Ø20), D/C 0,47–0,84 aralığında; (iii) P75 modelinin "4 tahmin tuttu" cümlesi zayıf test; (iv) bayrak kararı ile GATES_V5 taslağındaki varsayılan çelişiyor. N2 henüz BAŞLATILAMAZ; GATES_V5 dondurulabilir ama önce §D sırası tamamlanmalı. Pilot (WP-8) DLL kararından sonra, N2'den bağımsız başlayabilir; kampanya (WP-9) N2 sonrası.

## A. Bağımsız yeniden hesap (ham dosyadan)

| Kontrol | Sonuç |
|---|---|
| P75: Mu = max(M_komb; 48,33 + 110,67 p) | p = 0,45 → 98,1315 (ETABS 98,1338); 0,48 → 101,4516 (ETABS 101,4538; As 733,66); 0,50 → 103,665 (103,6671); 1,0 → 159,00 (159,0005). Eşik (96,671 − 48,33)/110,67 = 0,437. **Doğru.** Yorum aşağıda (B3). |
| E27 (ayrı eleman, rapor kullanmamış) | 0,45/0,5/1,0'dan K = 66,67 (iki aralıkta aynı), D0 = 27,15 → eşik 0,417, Mu(0,42) = 55,15 (ETABS 55,147). **Model ikinci elemanda onset'i de tutturuyor** (raporda yok; gerçek bir test: yalnız 3 noktadan, 0,42'de ölçüsüz çıkarım). K_E27/K_E21 = 0,60. |
| 159,0 / 106,08 | 1,499 (%50). Doğru; ama 106,08 programın FEM modelindeki 2^8 zarfı. |
| Av/s PL 1,0 (errata #1) | `diag_beams` n1_PL0 ↔ PL1: 288 anahtarda Av/s değişen 24 = 12 tekil × 2 oturum; PL 0,45/0,48/0,5'te 0; üst yüz 0 değişim. **Doğru.** |
| NoNonSwayExemption maliyeti | 485 296,5 − 473 575,2 = 11 721,3 (%2,475, n1); mid 552 559,2 − 540 837,8 = 11 721,4 (%2,167). Doğru. **Ama mid, ort, min T > 0 (uygunsuz):** 7 uygun tasarımda artış 1/7 (n1), "8/10 aynı" ifadesi 3 uygunsuz tasarımı sayıyor. |
| Yerel iniş | 16/16 aynı son x ve maliyet; açık kolon D/C maks 0,96–0,99 (kolon bağlayıcı hale geliyor). Tek tohum, global değil (rapor beyan ediyor). |
| colcap oranları | 0,48013/0,465 = 1,0325; 0,48738/0,47658 = 1,0227; 0,79091/0,74 = 1,0688; 0,88461/0,83036 = 1,0653; 0,79074/0,751 = 1,0529; 0,88073/0,83823 = 1,0507. Aralık 1,023–1,069 **doğru**. Hepsi nbars = 4, bardia = 20, üç kolon; ETABS D/C 0,47–0,84 (kritik 1,0 civarı değil). |
| Vu iki sütun | Vu(d)/Vu(uç) = 101,19/104,86 = 0,965 doğru. **Fakat** 9 satırın 3'ü aynı değer (G02/G03/G08 J), G01 ≈ G15: ≈ 4–5 bağımsız değer. Ek: Vu uç − Vu(d) = 3,67 kN / 0,39 m = 9,4 kN/m, oysa uç kesmelerden w ≈ 2·116,5/6 ≈ 39 kN/m çıkar → yük açıklıkta düzgün değil (noktasal/istasyon örnekleme). Vu(d) çarpanı bu yük dağılımına bağlı; ACI 9.4.3.2 koşulu (d içinde tekil yük yok) kanıtlanmadı. |
| dd tablosu | maliyet +126,4 TL (%0,027) … +%0,021; big/min 0. Sayılar doğru. |

## B. Bulgular (önem sırası)

1. **YÜKSEK: dd "kapsama 1,000" muhtemelen tanım gereği.** Program zarfı = df ∪ dd yapıldığında program/F642dd ≥ 1,000 kaçınılmazdır (kapalıda df için de tam 1,0000 idi). Bu bir test değil, kimlik. Bağımsız bilgi yalnız program/ALL: M3(+) 0,969–0,977 (hâlâ < 1) ve **T 0,59–0,67 hiç değişmedi**. "dd varyantı kapsamayı 1,000'e getirir" ancak F642dd'nin programdan bağımsız üretildiği gösterilirse kullanılır; aksi halde yalnız "maliyet +%0,02–0,03; ALL oranı +0,5–1,4 puan" yazılır. Burulma 2^8 boşluğu (T 0,59–0,67) raporda hiç yorumlanmamış; ek materyalde beyan şart.
2. **YÜKSEK: "talep tarafı kapandı" aşırı.** 3 satır, tek kesit/donatı düzeni (4Ø20), D/C ≪ 1. Kapasite farkı örtü/d′ varsayımı (çubuk merkezi 60 mm) ile açıklanabilir; ucuz FEM-only test: örtüyü ETABS'in ayarına çekip oranı yeniden hesapla (nedeni bilmeden "AÇIK" doğru). Muafiyetli varyanttaki 0,993 **iki zıt sapmanın götürmesi**; CD3'ün geçmesi eşleşme kanıtı değil (rapor bunu söylüyor, doğru).
3. **ORTA: P75 "4 tahmin tuttu" zayıf.** 0,35/0,40/0,42 düz (max'ın alt kolu) ve 0,48, uydurma noktaları (0,45–0,5) arasında; doğrusallığı yalnız 0,03'lük aralıkta sınar. Gerçek sınama E27 onset'i (A tablosu). Metin "model üç noktaya uydu; 0,48 ara değer ve E27 onset'i tutarlı" demeli. Ayrıca "hiçbir ACI deseninin elde edemeyeceği düzeyde" → "programın 2^8 FEM zarfının %50 üstünde" olmalı. "Dış hakem hipotezi DÜŞTÜ" → "G01 E21'de desteklenmedi". K ≈ 1,92 × 57,62 rastlantı olabilir (dürüstçe yazılmış). Ucuz ve karar verici sonraki adım: CSI "ACI 318-14 Concrete Frame Design" kılavuzunda Pattern Live Load Factor tanımı (okuma, ETABS koşusu değil).
4. **ORTA: bayrak varsayılanı çelişkisi.** GATES_V5_DRAFT K2: kampanya DLL'inde varsayılan KAPALI (muafiyet uygulanır) ve A sütunu = muafiyetli. V2e iç hakem (3): V3/N2 hattı bayrak AÇIK. Veri: açıkken kolon D/C maks 0,96–0,99, program/ETABS ≈ 1,02–1,07 → program D/C ≤ 1 iken ETABS ≈ 0,93–0,98 (V3'te geçme marjı); muafiyetli hatta kritik oran 0,993 → program 1,0'da ETABS ≈ 1,0, saçılmayla V3'te KALDI riski. Maliyet: 16 iniş ve 7 uygun tasarımda ≈ 0 (1/7: +%2,5).
5. **ORTA: eşiklerin kaynağı döngüsel.** B2 0,98–1,02, CD3 bandı 1,10, "≥ 0,90" satır kuralı, 0,975–1,000 A1/A2 aralığı aynı n1–n9/mid verisinden türedi; N2 hold-out DEĞİL. Etiket: "kalibre kapı; bağımsız sınama yalnız V3 gerçek optimumlar". "≥ 0,90 / ETABS ≥ 0,5×kritik" kuralı hiç denenmedi.
6. **DÜŞÜK:** Vu 9 satır "n" olarak sunulmasın (tekil 4–5, tek kesit BG1, E27 yok). "Vu(d)" için yük düzgünsüzlüğü açıklanmalı. ETABS tablo ratio'ları 2–3 hane (E15: 0,74 → ±%0,07 belirsizlik) not edilmeli.
7. **DÜŞÜK:** GATES_V5 "kurallar donduruldu" denmiyor (doğru); "harici zaman damgası yok" doğru ama çözümü var (D5).

## C. Kararlar

| Kalem | Karar |
|---|---|
| K1 ph/8 | **AÇIK kalsın** (ACI 9.7.6.3.3 gereği; kapalı varyant yalnız ek materyal; maliyet payı ≈ %1–2). |
| K2 NoNonSwayExemption | **DLL'e GİRSİN** (tek birleşik T3). DLL varsayılanı False (T2 bit-bit regresyonu için). **Kampanya, N2, V3 koşuları bayrak AÇIK (muafiyetsiz) ile** yapılır, koşu günlüğüne yazılır. Gerekçe: ACI muafiyeti "izin"dir, vazgeçmek uyumlu ve muhafazakâr; talep tarafı ETABS ile aynı; V3'te marj +%2–7; sabit x/yerel inişte maliyet ≈ 0. GATES_V5 sütunları buna göre yeniden tanımlanır: ana sütun A = kampanya konfigürasyonu (bayrak AÇIK); muafiyetli varyant BİLGİ sütunu. Makalede "kampanya maliyeti değişmez" denmez; bayrak kapalı kısa duyarlılık ek materyalde (isteğe bağlı, kapı değil). |
| K3 T2-1b | **KODLANMAZ**, onay. Şart: Vu(d) uygunluğu (ACI 9.4.3.2: d içinde tekil yük yok) programda nasıl denetleniyor, D1 maddesi; açıksa iki sütun kalır. |
| K4 dd | **DLL'e girsin** (T3'te, bayrak varsayılan False; kampanya AÇIK). Gerekçe: ACI güvenliği yönünde, maliyet +%0,02–0,03. Şartlar: (a) F642dd'nin df ∪ dd'den bağımsız üretildiği doğrulanır (B1), değilse "kapsama" dili düşer; (b) gravite kombinasyonu 23 → 43 FE süresini artırıyor mu ölçülür (pilot); %10'dan fazla ise IA'ya sorulur. "ACI 6.4.x eşdeğerliği" iddiası yok. |
| K5 max kuralı | **KABUL** (raporlama/telafi, iki maliyet, "optimum" yok). Ek: PatLLF = 0'ın seçim gerekçesi makalede tek paragraf ve P75 sonucu (≤ +%39 As) açıkça beyan; aksi halde "ayara uygun seçim" izlenimi. |
| K6 2^8 | **FEM'e eklenmez**, onay; T oran 0,59–0,67 ve M3(+) 0,97 ek materyalde beyan. |
| K7 DLL SHA | T3 (T2 + N + D bayrakları; kapalı = T2 20/20; yeni açık referans) derlenip regresyon sonrası basılır. |

## D. GATES_V5 dondurma zamanı ve N2 başlatma

**Dondurma sırası (hepsi N2 aday üretiminden ve ETABS N2 koşusundan önce):**
1. IA K1–K7 onayı (yazılı).
2. T3 DLL + regresyon + SHA.
3. `v5_gate_table.py` yazılır; **eşikler kuru koşudan ÖNCE sabit**, V2d/V2f verisinde kuru koşu yalnız betik hatası için; eşik değişimi yok (değişirse etiket "kalibre").
4. B1–B6 düzeltmeleri GATES_V5'e işlenir (bayrak varsayılanı, kalibre etiketi, dd dili, boş-geçiş).
5. SHA üçlüsü §9'a basılır; **Gemini'ye commit yaptırılıp commit hash'i §9'a yazılır** (tek harici zaman damgası; Claude git'e yazmaz).
6. Sonra aday sınıflandırıcı (`Ex3PlanN2`) yazılıp SHA'lanır, ELENENLER ön yazımı, N2 FEM adayları (bayrak AÇIK durumuna göre A1/A2 aralığı), IA onayı (kural 10), ETABS 22.6.0.4035 kilidi.

**N2 koşulları:** yukarıdakilerin tümü + N2 yalnız "7 tasarım kapsama"; sonuçla program/kural ayarı yok, ayar gerekirse N3 + yeni dondurma. N2 DLL'i değiştirirse pilot zamanlaması yeniden koşulur.

**Pilot (WP-8):** FEM-only, ETABS gerektirmez; ama **T3 DLL ve regresyon sonrası** başlar (DLL'den önceki pilot geçersiz), N2'den bağımsız yürüyebilir (ETABS ile aynı anda değil: zamanlama kirlenir). Çıkış: IA tek sayfa. **Kampanya (WP-9) N2 sonucundan sonra**; N2 DLL değiştirirse kampanya başlamaz. Fizibilite sonucu (kutu tavanında uygun çözüm var) pilotu engellemiyor.

## E. Yapılabilir / yapılamaz iddialar

| Yapılabilir | Yapılamaz |
|---|---|
| "n1 G01 E21'de ETABS Mu(p) = max(M_komb; 48,33 + 110,67 p) 3 noktaya uydu; 0,48 ve E27 onset'i (0,417) tutarlı" | "P75 mekanizması bilindi/doğrulandı"; "ETABS çift sayıyor"; "hiçbir ACI deseni üretemez" |
| "p = 1,0 Mu = 159,0, programın 2^8 zarfının (106,08) %50 üstü (n1 E21)" | genel oran/eşik; "program P75'te güvenli" |
| "3 kolon satırında (4Ø20), ETABS (P,M) programa verilince D/C 1,023–1,069 kat" | "CD2 çözüldü"; "talep tarafı kapandı"; "kolon D/C ETABS ile doğrulandı"; kapasite nedeni |
| "NoNonSwayExemption açık: 7 uygun tasarımda 1'inde +%2,5; 16 yerel inişte maliyet aynı" | "bayrak kampanya maliyetini etkilemez"; "optimum" |
| "dd: sabit x maliyet +%0,02–0,03; program/ALL M3(+) 0,969–0,977, T değişmedi 0,59–0,67" | "kapsama 1,000" (bağımsızlık gösterilmeden); "ACI 6.4.x eşdeğerliği"; "2^8 gereksiz" |
| "n1 E21'de Vu(d) formülü ETABS Av/s'in 0,90–0,94'ü (4–5 tekil değer)" | "program kesmesi %9 düşük"; genel kesme uyumu |
| "GATES_V5 taslak, kalibre eşikler" | "kurallar donduruldu"; "ön kayıtlı"; "N2 başladı"; "C_max optimumdur"; "ETABS ile doğrulandı" |

## F. Net tavsiyeler (sırayla)
1. dd tanımsal-kimlik kontrolü (F642dd üretim kodu; 15 dk); sonuca göre V2F §2(d) ve GATES_V5 V5-DESEN dili.
2. Kolon kapasite farkı için örtü/d′ duyarlılığı (FEM-only) ve ≥ 1 farklı donatı düzeni (8Ø) ile satırlar.
3. CSI Pattern Live Load Factor tanımı okuması (ETABS'siz); P75 modeline "0,48 ara değer + E27 onset" dili.
4. Vu(d) yük düzgünsüzlüğü ve ACI 9.4.3.2 koşulunun programda denetimi.
5. Bayrak varsayılanı: kampanya AÇIK; GATES_V5 A sütunu buna göre.
6. T3 DLL → regresyon → betik → dondurma (§D) → Gemini commit → N2 adayları → IA onayı → ETABS N2; paralelde pilot (ETABS kapalıyken).
7. V2F_REPORT'ta §B3 ve §B1'deki cümleler V2E_ERRATA'ya #15–#17 olarak eklensin (baytlar değişmeden yeni dosya).
