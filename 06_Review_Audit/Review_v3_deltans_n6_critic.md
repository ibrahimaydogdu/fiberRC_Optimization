# Critic incelemesi: program δns ↔ ETABS büyütmesi (DeltaNs aracı) ve N=6 temiz-oda (2026-12-13)

**Karar: KOŞULLU ONAY.** Sayısal sonuçlar yeniden üretildi ve doğru. Ancak F-NS (muafiyetli) yorumu, ön kaydın uç-momenti varsayımı yüzünden ETABS test konfigürasyonuyla çelişiyor; "V3'teki %3,1–4,8 farkın kaynağı" ifadesi dayanaksız. Bunlar düzeltilmeden sonuç yalnız F-NE satırıyla ek materyale girer. Ana metne giriş kapısı açılmaz (aşağıda §5).

Salt-okuma denetimi; yalnız bu rapor yazıldı. Yeniden hesaplamalar scratchpad'de (proje dışı) yapıldı.

## Bağımsız yeniden hesap (özet)
- δns = 1/(1 − Pu/(0,75·Pc)), Pc = π²·0,4·Ec·Ig/lu², Ec = 4700√40, Cm = 1, βdns = 0 (ayrı Python kodu; ETABS PMM Top/Bottom ve girilen momentler `colsingle/t5`, `t5b` ve `etabs_single_column_cases.csv`'den yeniden okundu).
- 25 hücrenin hepsinde benim δ'm = `deltans_output.csv` F-NE (fark ≤ 4,4e-16, yani bit düzeyinde aynı). ETABS'e göre göreli fark en çok ≈ 0,0002 % (≤ 2e-6); "< %0,001" ifadesi doğru ve tabloyla tutarlı (tablodaki ±0,000 yuvarlama).
- Hücre sayımı doğru: 25 = T5 (vaka 3/4/6×2 eksen/8/20/21 × 3 lu = 21 satır, bunun 3'ü vaka 3) + T5b 4; anlamlı 22 (T5: 18, T5b: 4).
- Eksen eşlemesi doğru: 350×300 (b = 350, h = 300): M3 → depth 300, width 350 (vaka 20); M2 → depth 350, width 300 (vaka 21). `deltans_input.csv` bununla uyumlu. İkisi de ETABS'le 1e-6 içinde eşleşiyor, yani eşleme tersi olsaydı tutmazdı.
- DLL'ler: `Ex3DeltaNsChk/dll/*` ve `bin/Release/net472/*` yedi dosyanın hepsinde `Ex3ColNoExT3/dll/*` ile bayt aynı (Ex2Model f7207d66…, FemRcModel c1a95951…, Ex3Model 0828f28f…); exe 8e544b3e… HANDOFF ile uyumlu. Program/DLL değişmemiş.

## Bulgular

**K1 (YÜKSEK) — F-NS muafiyet analizi ETABS test geometrisiyle çelişen bir uç-momenti varsayımına dayanıyor.**
`DELTANS_PREREG.md:§2` ("ucun biri 0, diğeri girilen moment; M1/M2 = 0 → sınır 34") ve `deltans_input.csv` (mA = 0, mB = M) tek-uç-momenti varsayar. Oysa tek-kolon ETABS modeli "tepe ucunda yerel moment, kolon boyunca sabit moment" (`V3_HANDCALC_REPORT.md:48`), ve `colsingle/t5/lu*/etabs_single_col_tables.csv` Top ve Bottom PMM momentleri aynı büyüklükte (ör. vaka 4 lu 3: 48,9553 / 48,9553). Bu, M1/M2 = −1 (tek eğrilik, program kuralında oran +1) demektir. `GravityDesign.vb:587` `NonSwayLimit` ile sınır = 34 − 12·(+1) = **22**, 34 değil. lu = 3 m'de lu/r = 28,6–33,3 > 22 olduğundan gerçek uç momentleriyle F-NS muafiyeti hiçbir hücrede devreye girmez ve F-NS = F-NE olur (25/25). `DELTANS_SONUC.md` son paragrafı ("lu = 3 m'de F-NS δ = 1 verir, ETABS 1,014–1,059 büyütür"; 6 hücre listesi) bu yüzden gerçek konfigürasyonun değil, seçilen varsayımın sonucudur. Aynı Cm = 1 de sabit moment için ACI'nin gerçek değeridir (Cm = 0,6 − 0,4(−1) = 1); bu nedenle Cm = 1 eşleşmesi "ETABS Cm = 1 kullanır" kanıtı değil, bu geometriye özgüdür.
Düzeltme: (a) `DELTANS_SONUC.md` ve §6c'deki F-NS cümlelerini kaldır veya "mA = 0 varsayımı altında, ETABS test geometrisini temsil etmez" etiketiyle dar tut; (b) istenirse mA = mB (oran +1) ile yeniden koş (sınır 22, FEM-only, ETABS gerekmez) ve F-NS = F-NE sonucunu yaz; (c) F-NS'nin ETABS muafiyetsizliğinden ayrıştığı yer ancak lu/r ≤ 22 (ör. lu = 1 m referansı; T5 `colsingle/full`, δns payı %0–1,2) ve farklı uç-moment oranlı vakalarda sınanabilir; bu henüz sınanmadı.

**K2 (YÜKSEK) — "V3'teki %3,1–4,8 farkın muafiyet kaynaklı olduğu (tutarlı)" ifadesi aşırı yorum.**
`DELTANS_PREREG.md:§3.2` bunu kural içine parantezle gömmüş; HANDOFF (242) "ayrıca doğrulanmış sayılmaz, yalnız tutarlı" diyor. Bu araç V3 H1/H3 tasarımının kolon uzunluğunu, uç momentlerini ve M1/M2'sini içermiyor; ölçtüğü 25 hücre lu = 3–5 m, sabit moment geometrisi. H1/H3'ün δ = 1 (t2diag) ↔ muafiyetsiz farkı (`V3_HANDCALC_REPORT.md:79`) bu testle ne doğrulanır ne çürütülür; K1 gereği lu = 3 m hücrelerinde muafiyet bile devreye girmiyor. Düzeltme: "tutarlı" kelimesini ve §3.2'deki parantezi kaldır; yerine "bu araçla sınanmadı; H1/H3 uç momenti ve lu ile ayrıca (FEM-only) hesaplanabilir" yaz. Bu hesap (H1/H3 gerçek uç momentleriyle F-NS) 5 dakikalık, ETABS'siz bir iştir ve yapılırsa gerçek kanıt olur.

**K3 (ORTA) — Ön kayıt SHA'sı ve sıra kanıtı.**
`DELTANS_SONUC.md` ön kaydı "SHA-256 8860e5d39a4e…" olarak gösteriyor; dosyanın şimdiki SHA'sı `4ed9895b…` (HANDOFF'ta da bu). Fark §5 (sayı düzeltmesi) eklenmesinden kaynaklanıyor; yani SONUC, ön kaydın §5'siz sürümüne atıf yapıyor ve bu belgelenmemiş. Dosya zamanları (PREREG 22:28:20, SONUC 22:28:20, exe 22:27:27, output 22:27:27) ön kaydın koşudan önce yazıldığını kanıtlamıyor; "koşudan önce yazıldı" iddiası yalnız Claude Code'un beyanıdır, git/SHA mührü yok (PREREG kendisi de bunu kabul ediyor, uygun). Düzeltme: SONUC ve §6c'ye "8860e5d3… = §5 öncesi sürüm; 4ed9895b… = §5 sonrası; ön kayıt metni kuralları aynı" notunu ekle; "koşudan önce yazıldı" yerine "koşudan önce yazıldığı beyan edilir, kanıtlanamaz" de.

**K4 (ORTA) — Ön kayıtta yuvarlama gerekçesi yanlış.**
`DELTANS_PREREG.md:§3.1` "T5 büyütmeleri 3 ondalıkta yuvarlı" der; ETABS PMM tablosu 4 ondalıklı (48,9553), girilen momentler 3 ondalıklı (46,221). Araç tablodan okuduğu için sonuç etkilenmedi (gerçek çözünürlük ≈ 1e-5–2e-4 %). Düzeltme: gerekçeyi "ETABS PMM 4 ondalık, girilen moment 3 ondalık; çözünürlük ≈ %0,0002" olarak düzelt. Bu, "< %0,001" ifadesinin kendisinin çözünürlük sınırında olduğunu da dürüstçe söylemeyi gerektirir ("≤ %0,001" yerine "çözünürlük içinde, ≤ %0,0003" yazılabilir).

**K5 (ORTA) — Yasak iddia sızıntısı denetimi.**
"Program δns'yi ETABS ile doğruladı" / "program doğrulandı" ifadeleri PREREG, SONUC, §6c, indeks (satır 86), HANDOFF (242) içinde yasak olarak anılıyor, olumlu iddia olarak yok: TEMİZ. Uygulama tutarlılık kontrolü ayrımı korunmuş: TEMİZ. Kalan risk: PREREG §4'teki "izin verilen en çok" cümlesi "ETABS 22'nin δns büyütmesini ≤ %0,1 ile yeniden üretti" der ve "Ex3 DLL'indeki F-NE" yazar; bu, sonuçta "ETABS δns'si ACI formülüne uyar" ile eş değer (formülü bizim kod da uyguluyor), "program ETABS'e uyar" değil. Ek materyalde kullanılacak cümle şu olsun: "DLL'deki F-NE fonksiyonu, ACI 318-14 6.6.4.5 (Cm = 1, βdns = 0) ile 22 hücrede ETABS 22 büyütmesiyle çözünürlük sınırında (≤ %0,0003) aynıdır; C1/C2, fc 40, sabit moment geometrisi." "Yeniden üretti" yerine "aynı" kelimesi tercih edilir; kod tarafı aynı formülü seçmiş olduğu için bu bir bağımsız doğrulama değildir ve F-NS kapsam dışıdır.

**K6 (DÜŞÜK) — Kayıt tutarsızlıkları.**
(a) `00_System/PROJECT_STATE.md` en üst girdi (satır 3) hâlâ "Açık: DeltaNs aracı, N=6 temiz-oda" diyor; HANDOFF (242) sonuçlarını içermiyor. (b) §6c'de "ilk koşuda tuttu" yerine bkz. K8. (c) HANDOFF (242) "exe 8e544b3e…, v3_deltans_chk.py 77bc27e5…, deltans_output 8960a582…, SONUC 4fbbda5e…, n6.py 6f24e179…, N6 csv e9385449…" sayılarının hepsi dosyalarla BİREBİR eşleşti (sha256sum). Sorun yok. (d) Ek: `V3_HANDCALC_REPORT.md:§7` madde 4 "Programın DeltaNs'ini çağıran salt-okunur araç için IA onayı hâlâ verilmedi" eski; §6c ile çelişiyor (güncelle).

### N = 6 temiz-oda
**K7 (bilgi, doğrulandı) — Yerleşim ve oranlar.**
`PerimeterCounts` (`FemRcModel/ColumnDesign.vb:46`) ve `v3_handcalc_col.py:perimeter_counts`: N = 6 → s = 5; kare 300×300 için nShort = ⌊s·0,5 + 0,5⌋ = 3, nLong = 2; sideA ≤ sideB → (nA, nB) = (3, 2); `MakeSection` ile 3 çubuk B (genişlik) boyunca, 2 sıra H (derinlik) boyunca. `v3_cleanroom_fiber_n6.py` u = ±90 (iki sıra, derinlik h), v = −90/0/+90 (üç çubuk): programla uyumlu. Betik yalnız 300×300 için assert ile kodlu (53–71 hepsi 300×300; kapsam dışı kesit sessizce üretilemez, iyi). CSV oranları yeniden doğrulandı: oran_T 1,00000–1,00011 (en büyük vaka 68 ve 71), oran_Y 1,00000–1,00030 (vaka 67); "1,0000–1,0001 / 1,0000–1,0003" ifadesi doğru. Betik tüm girdilerle yeniden koşuldu: çıktı SHA-256 `e9385449…` ile **bayt bayt aynı** (tekrar üretilebilirlik doğrulandı). Eski `v3_cleanroom_fiber.py` SHA `c434502b…` değişmemiş (sha256sum).
**K8 (ORTA) — "ilk koşuda tuttu / sürüm döngüsü olmadı" kanıtlanamaz.**
Elde yalnız son CSV ve betik var; koşu günlüğü yok, dosya zamanları (betik 22:28:00, CSV 22:28:10) tek dakikalık bir pencere gösterir ama önceki denemeleri dışlamaz. Bu bir yanlış iddia olmasa da kanıtlanamaz; "önceden denenip ayarlanmadı" Critic'in K3 türü şeffaflığı için "beyan edilir, kanıtlanamaz" etiketini ister. Önceki n=4 sürümünün e_min unutulması geçmişi (PROJECT_STATE) varken bu önem kazanır.
**K9 (ORTA) — N = 6 kapsam sınırları.**
(a) "Bağımsız doğrulama değil" ayrımı korunmuş (§6c). (b) Kapsam yalnız 300×300 fc 30 (vaka 53–71); N = 6'nın V3 optimumundaki gerçek kesit/fc kombinasyonlarını (ör. 350×300) kapsadığı gösterilmedi. (c) Oranın 1,0000–1,0003 olması, aynı yazar tarafından aynı şartname girdisiyle (Ø20, örtü 60, φ, ε_cu) yazılmış iki kodun aynı sonucu vermesidir; ağ (GRID) çözünürlüğü ve eksen-yöndeşlik hataları yakalanır, şartname/yorum hataları yakalanmaz. İfade §6c'de zaten var; ana metinde de korunmalı.

## 5. Ana metne giriş için koşullar (Critic + AGENTS kural 10; şu an ek materyal)
Yazılabilir (ek materyalde, K1–K5 düzeltmelerinden sonra):
- "DLL'deki muafiyetsiz δns fonksiyonu (F-NE), ACI 318-14 6.6.4.5 formülü (Cm = 1, βdns = 0, EI = 0,4EcIg) ile ETABS 22 büyütmesini 22 hücrede (C1 300×300, C2 350×300, fc 40, lu 3–5 m, sabit moment geometrisi) çözünürlük sınırında (≤ %0,0003) aynı verir; 2 hücre (vaka 11) ETABS'te sınır dışı."
- "N = 6 / fc 30 / 300×300 için 19 vakada temiz-oda lif-yüzey hesabı betik hesabıyla ≤ %0,03 içinde aynı; bu bir bağımsız doğrulama değildir."
Yazılamaz:
- "Program δns'yi ETABS ile doğruladı", "program doğrulandı", "program ETABS ile uyumlu" (genel); muafiyetli yolun (F-NS) ETABS ile sınandığı; V3 farkının muafiyetten kaynaklandığı (K2); βdns ≠ 0, Cm ≠ 1 (çift eğrilik), sway çerçeve, farklı kesit/fc için herhangi bir iddia; vaka 11 hücrelerinin D/C'sinin tasarım sonucu olduğu; "ön kayıt kördü" (ETABS değerleri önceden görülmüştü).
Giriş için gerekenler: K1–K5 düzeltmeleri; IA onayı; sonuçlar için "uygulama tutarlılık kontrolü" etiketi; (isteğe bağlı güçlendirme) H1/H3 gerçek uç momentleriyle F-NS hesabı ve mA = mB koşusu.

## Özet (≤ 10 satır)
1. Karar KOŞULLU ONAY; 25/25 hücrenin δ'sı bağımsız hesapla ve ETABS'le (≈ 0,0002 %) aynı; sayım, eksen eşlemesi, SHA/DLL tutarlılığı doğru.
2. K1: PREREG'in "tek uç momenti, sınır 34" varsayımı, ETABS'in sabit-moment geometrisiyle (M1/M2 = −1, sınır 22) çelişiyor; lu = 3 m'deki F-NS "muafiyet" bulgusu varsayım ürünü, gerçek uç momentleriyle F-NS = F-NE.
3. K2: "%3,1–4,8 farkın muafiyet kaynaklı" ifadesi bu araçla dayanaksız; kaldır veya H1/H3 gerçek uç momentleriyle ayrı hesapla.
4. K3: SONUC'taki ön kayıt SHA'sı (8860e5d3…) §5 öncesi sürüm; güncel 4ed9895b…; "koşu öncesi yazıldı" kanıtlanamaz, beyan olarak etiketle.
5. K4: T5 ETABS verisi 4 ondalıklı (3 değil); "< %0,001" çözünürlük sınırında.
6. N=6: yerleşim PerimeterCounts ile uyumlu, oran aralıkları doğru, betik yeniden koşuldu bayt-bayt aynı çıktı verdi, eski betik SHA'sı değişmemiş; "ilk koşuda tuttu" kanıtlanamaz (K8), kapsam 300×300 fc 30 (K9).
7. Yasak iddialar sızmamış; PROJECT_STATE ve §7 madde 4 güncel değil (K6). Ana metne giriş: şimdi hayır; ek materyal: K1–K5 sonrası evet.
