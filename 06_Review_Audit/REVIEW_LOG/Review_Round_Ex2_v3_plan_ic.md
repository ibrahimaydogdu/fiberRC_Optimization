# Review_Round_Ex2_v3_plan_ic.md — İç Critic: Ö2 V3 planı (EX2_V3_PLAN.md, 2026-11-20 taslak)

Tarih: 2026-11-20 · Rol: iç Critic (`06_Review_Audit/CRITIC_PROMPT.md`) · Salt-okunur; ETABS, git, program çalıştırılmadı. Yalnız `runs.csv` Python ile okundu (betik çıktısı aşağıda özetlenmiştir).
İncelenen: `03_Code_Execution/EX2_V3_PLAN.md`; `EX2_SPEC.md` §10, §11.4–11.5, §12, §13; `EX2_VALIDATION_REPORT.md` §7; `04_Results/ex2/campaign4/runs.csv` (270 satır); `04_Results/ex2_stats_campaign4.md`; `04_Results/ex2_analysis_campaign4.md`.

**Karar: REVİZYON (küçük).** Dayanım bacağı (Kademe 1: P, F0, F0Z) aşağıdaki R1–R4 düzeltildikten sonra başlayabilir; yeni hakem turu gerekmez, düzeltmeleri Critic kontrol eder. Sehim bacağı R5–R7 düzeltilmeden koşulmaz.

---

## 0. runs.csv bağımsız kontrolü (betikle; elle değil)

| Hücre × yöntem | En iyi (TL) | lif (kg) | Etkin tasarım | Not |
|---|---|---|---|---|
| plain YAKO/BTO/ATO | 236 456,22 | 0 | P | üç yöntem aynı vektör |
| fibre_fp90 BTO / ATO | 236 456,22 | 0 | **P ile birebir aynı etkin tasarım** (`effective_design` dizgisi eşit) | x vektöründe tip ≠ 0, doz = 0 genleri var; etkin tasarım lifsiz. P'ye ulaşan koşu: BTO 10/30, ATO 25/30 |
| fibre_fp90 YAKO | 237 799,80 (run 14) | 0 | P'den farklı lifsiz yerel optimum (Y90n) | YAKO fp90'da hiçbir koşu P'ye ulaşmadı |
| fibre_fp90 YAKO, lif > 0 | 242 093,21 (run 7) en ucuzu | 40 (yalnız B_S2 4D/20) | Y90 | lif > 0 olan 4 koşu sıralamada **22., 28., 29., 30.** (30 içinde); medyan 240 757,50 |
| fibre_fp0 BTO / ATO | 234 190,76 | 256 | F0 | |
| fibre_fp0 YAKO | 234 655,82 (run 4) | 231 | F0'dan farklı (B 5D/35, C_Inter_S1 400×300) | |

- fibre_fp90: 90 koşunun **86'sında lif = 0**; lifli 4 koşunun tamamı YAKO.
- Y90 (run 7) vektörü ve maliyeti planla eşleşir. Y90, P'den 5 636,99 TL (%2,38) pahalı; 40 kg × 90 TL/kg = 3 600 TL lif bedeli çıkarılsa bile 238 493,21 TL > P. Yani Y90'ın pahalılığı lif bedelinden değil, kesit/donatı seçiminden (daha kötü yerel optimum) gelir.
- **Farklı etkin tasarım sayısı (9 hücre × yöntem en iyisi):** yalnız 4 (P, Y90n, F0, F0-YAKO run 4). Spec §10 V3 ("her senaryo × yöntem en iyi çözümü") bu 4 tasarımla tam karşılanır.

---

## S-A. "Y90" kaynağı: ana metne hangi lifli-senaryo tasarımı?

**Öneri: (iii) = (ii)'nin düzeltilmiş hali.** Ana metindeki 90 TL/kg lifli senaryo sonucu **P'nin kendisidir** (BTO/ATO hücre en iyisi; etkin tasarım P ile birebir aynı). Ek ETABS koşusu gerekmez; V3'te P'nin sonucu iki satırda kullanılır. Ana metinde ayrı "lifli tasarım" yer almaz.

Gerekçe:
1. Hücrenin bulunan en ucuz uygun tasarımı (236 456,22 TL) lif içermez ve P ile aynıdır; bunu raporlamamak sonuca göre seçim olur.
2. (i) Y90'ı (run 7) ana metne "lifli tasarım" diye koymak, hücrenin 30 YAKO koşusu içinde 22. sıradaki bir koşuyu yalnızca lif içerdiği için seçmek demektir. Bu cherry-pick olur. Ayrıca okur bunu "lifli tasarım %2,4 pahalı" diye okur, ki bu §12 madde 4–5 ile yasak. Yukarıdaki hesaba göre fark zaten liften kaynaklanmıyor.
3. Y90n'i (run 14) ana metne koymak da yanlış olur: o tasarım yalnız YAKO'nun daha kötü bir yerel optimumudur, lif içermez ve hücrenin en iyisi değildir.
4. Run 14 ve run 4 spec §10 gereği V3'ün yöntem-en-iyisi kümesine girer. Ek materyalde yöntem tablosunda yer alır.
5. Run 7 isteğe bağlıdır. Ek materyalde yalnız betimleyici olarak verilebilir: "90 TL/kg'da lif içeren en ucuz bulunan tasarım (YAKO, 4/30 lifli koşunun en ucuzu; hücrede 22./30)". Raporlanırsa kural 1 gereği V3 ve bağımsız Excel'den geçmesi zorunludur. Raporlanmazsa V3'e alınmaz.

Yazılabilir etiketler (EN taslak):
- "At 90 TL/kg, the cheapest feasible design found in the fibre scenario contains no fibre and is identical to the plain design P (BTO 10/30 and ATO 25/30 runs reached it; 86 of 90 fibre-scenario runs selected no fibre)."
- Ek materyal: "the cheapest fibre-containing design found (YAKO run 7, 40 kg in B_S2) costs 242 093.21 TL".

Yasak kalan iddialar (kural 11, §12):
- "Lifli senaryo lifsizden %X pahalı" ve "lif 90 TL/kg'da ekonomik değil / pahalı" (§12 madde 4, 5; başabaş yalnız alt sınır 5,15–13,58 TL/kg, 56,64 TL/kg "approximate scale, not a bound").
- "Optimum lifsizdir" ve "lif optimumda yer almaz". Bunlar küresel iddiadır (§12 madde 9); yalnız "bulunan en ucuz uygun tasarım" denebilir.
- "Optimizer lifi pahalı olduğu için seçmedi" (nedensel; uzay kapsama ve algoritma etkisi ayrılamaz; YAKO 4/30 lif seçti).
- Run 7'yi "lifli optimum", "en iyi lifli tasarım" ya da "Y90 = lifli senaryonun sonucu" diye etiketlemek.
- "Lifli tasarım ETABS'te doğrulandı" (§12 madde 12).
- Algoritma kıyası ("BTO/ATO P'yi buldu, YAKO bulamadı → üstün"; kural 8, §12 madde 3). P'ye ulaşan koşu sayıları yalnız betimleyici olarak verilir.

---

## S-B. Bağımsız lifli Excel ile ETABS sehim bacağı: aynı oturum mu, ayrı mı?

**Öneri: aynı V3 kampanyasında yapılabilir, ama sıralı ve ayrı ürünlerle.** Sehim bacağı dayanım koşusunun EDB'sinde ya da çıktı dosyalarında yapılmaz.

Önerilen sıra:
1. **Dayanım V3 (ETABS, değiştirilmemiş model)**, tasarımlar: P, F0, F0Z, Y90n, F0-YAKO. Bitince EDB ve CSV'ler dondurulur ve SHA alınır.
2. **Bağımsız Excel (lifli eğilme, kesme ve maliyet).** Girdi olarak yalnız 1. adımda dondurulan Vu/Mu okunur. Dayanım kapıları geçmeden başlamaz, çünkü Vu ondan gelir. ETABS'e dokunmadığı için aynı gün yapılabilir. Etiket: "independent calculation (not ETABS)". Ayrı dosyada tutulur (`V3_fibre_independent.xlsx`).
3. **Sehim bacağı.** Ayrı EDB kopyası (`*_defl.EDB`) ve ayrı alt klasör (`v3_etabs/defl/`) kullanılır. Özellik düzenleyicileri, D/L desen yük durumları ve 25 desen burada tanımlanır. Etiket: "assumption-matched elastic check (Ie imposed from program)". "ETABS doğrulaması" denmez.
4. **Ie'nin bağımsız Excel kontrolü (ACI 24.2.3.5)** sehim bacağında yapılır. 2. adımdaki dayanım Excel'inden ayrı bir sayfa veya dosya olur.

Gerekçe:
- **Karıştırma riski.** Dayanım EDB'sine Ie/Ig düzenleyicisi girerse kuvvet dağılımı değişir. Sonuçta V3-1 (≤ %0,1) ve D/C kapıları sessizce bozulur. Ayrı dosya, ayrı klasör ve ayrı etiket şarttır. Özet CSV'lerde `source` sütunu bulunur: ETABS / ETABS+imposed-Ie / Excel-independent / program.
- **Bağımlılık.** Excel'deki kesme D/C hesabı ETABS'ten Vu ister. Sehim bacağı ise programdan Ie ister, ETABS'ten değil. İki bacak birbirine bağlı değildir, ama ikisi de dayanım koşusuna bağlıdır.
- **Kapsam.** Sehim bacağı yalnız ek materyaldeki F0 (ve karşılaştırma için P, F0Z) içindir. Ana metindeki tek tasarım P'dir ve P'nin marjı geniştir (≤ 0,94 tüm varyantlarda). Bu nedenle sehim bacağı ana metin kapısı değildir ve ertelenebilir. Dayanım ve Excel ana metin ile ek materyal için zorunludur.

---

## Plan bulguları (madde madde)

**R1 — Tutarsız sayı (zorunlu).** §2'de Y90 düzeltilip 242 093,21 olmuş. Ama §4 madde 5 ("Y90: 237 799,80") ve §9 madde 2 ("en iyi YAKO lifli 90 TL/kg tasarımı (237 799,80)") hâlâ eski değeri taşıyor. 237 799,80 lifsiz Y90n'dir. S-A kararına göre §4.5 ve §9.2 yeniden yazılmalı. Y90 satırındaki "lif içeren tek ana-metin tasarımı" ifadesi çıkarılmalı.

**R2 — Aynı hata analiz dosyasında (zorunlu, Results Analyst).** `04_Results/ex2_analysis_campaign4.md:151` şöyle diyor: "YAKO 4/30 koşuda lif seçti ve bu tasarımlar daha pahalı (en düşük 237 799,80 TL)". Bu yanlış. Lifli koşuların en ucuzu 242 093,21 TL'dir (run 7), 237 799,80 TL ise lif = 0 olan run 14'tür. `ex2_stats_campaign4.md:56` doğru. Düzeltilmezse hata makaleye taşınır.

**R3 — Kademe 2'nin "isteğe bağlı" olması spec §10 ile çelişiyor.** Spec "her senaryo × yöntem en iyi çözümü" der; kural 1'e göre de raporlanan her optimum V3'ten geçer. Farklı etkin tasarım yalnız 4 tanedir (§0). Kademe 1 + 2 = P, F0, F0Z (ref.), Y90n (run 14), F0-YAKO (run 4) ve raporlanırsa run 7. Ek iş yalnız 2–3 ETABS koşusudur. Kademe 2 zorunlu yapılmalı ve küme `effective_design` dizgisiyle tekilleştirilmeli; x vektörüyle tekilleştirme yapılmamalı, çünkü fp90 BTO/ATO x'leri P'den farklıdır ama etkin tasarımları aynıdır.

**R4 — Lifli vektör okuması (zorunlu kontrol).** "Tip ≠ 0, doz = 0" genleri lifsiz kiriş olarak eşlenmelidir. Bunun birim kontrolü yapılmalı: fp90 BTO/ATO vektörleri araçta P'nin kesit ve donatısını vermeli. Yedek "ara dosya" yolu elle değil betikle üretilmeli ve SHA'sı alınmalı.

**R5 — Sehim kabul eşiği marjdan büyük (zorunlu; eşik hatası).** §5'teki ETABS ↔ program "≤ %2" eşiği, F0'ın ℓ/480 marjından (1 − 0,9847 = %1,53) büyüktür. ETABS F0 için %1,6–2 daha büyük sehim verse kapı yine GEÇER, ama ETABS-temelli oran 1'i aşar. Bu durumda kapı, F0 hakkındaki sonucu değiştirebilecek bir farkı onaylamış olur. Öneri: (a) eşik V2-a kuvvet kapısıyla aynı düzeye (≤ %0,1) indirilmeli; aynı Ie, aynı FE ve aynı desen verildiğinde beklenen fark ~0'dır. (b) Ek koşul: ETABS sehimiyle hesaplanan ℓ/480 oranı ayrıca raporlanmalı ve bu oran > 1 ise sonuç BULGU sayılmalı.

**R6 — Kayma şekil değiştirmesi ve eğilme ekseni (zorunlu kontrol).** ETABS çubuk elemanı kayma deformasyonunu varsayılan olarak hesaba katar. 250×550 kesit ve 5–6 m açıklıkta bu katkı yüzde birkaç mertebesinde olabilir, yani F0 marjıyla aynı büyüklüktedir. Plan, programın sehim formülasyonunun bu konudaki varsayımını yazmıyor. ETABS'te kesme alanı düzenleyicisinin buna göre eşlenmesi gerekir ve bu eşleme açıkça kaydedilmeli. Ayrıca plan "I22 = Ie/Ig" diyor. Kirişin düşey düzlemdeki eğilmesi ETABS yerel eksenlerinde genellikle I33'tür. V2-a modelinin kesit yönelimiyle (spec §1.1) doğrulanmalı. Yanlış eksene atanan düzenleyici sessizce etkisiz kalır ve sonuç "eşleşti" görünür. Bu yüzden negatif kontrol öneriliyor: düzenleyici atandıktan sonra sehim beklenen oranda (≈ Ig/Ie) artmalıdır.

**R7 — Sehim etiketinin kapsamı.** §5'teki "program sehimi hesabının yeniden üretildiği söylenir" ifadesi daraltılmalı: "aynı Ie ve aynı yük desenleri verildiğinde elastik sehim hesabı ETABS ile tutarlıdır". Ie'nin kendisi yalnız bağımsız Excel'le kontrol edilir. 2δD + δL ise ETABS dışında yapılan bir sonradan işlemedir. Bu bacak ℓ/480 öncülünü, ψ, Bischoff ve ani D seçimlerini doğrulamaz (§11.5 tablosu sürer).

**R8 — Excel kapıları eksik.** §3 kapı tablosunda lifli kirişler için kapı satırı yok. Şunlar eklenmeli:
- V3-8: lifli Mn, Excel ↔ program ≤ %1 (S1)
- V3-9: Vc,f + Vs, Excel ↔ program ≤ %1
- V3-10: Excel D/C = Vu(ETABS)/[φ(Vc,f + Vs)] ≤ 1
- V3-11: maliyet ≤ %0,5

Ayrıca §4.3 için not: Vu'nun ETABS'te hangi istasyonda okunduğu (düğümden d) ETABS istasyon ızgarasıyla eşlenmeli. Eşleşmiyorsa ara değerleme yöntemi yazılmalı (AÇIK-14).

**R9 — R8/ACI 6.2.6 yük ölçeği.** ×1,03 ve ×1,05 testinde öz ağırlığın ölçeklenip ölçeklenmediği programın §11.5 tanımıyla aynı olmalı; plan bunu belirtmiyor. Yalnız bilgi amaçlı bir eşik sınamasıdır. Bulgu çıkarsa (ör. ETABS ×1,03'te O/S) BULGU olarak kaydedilir.

**R10 — Yasak iddia listesine eklenecekler.** Planın §1 listesine şunlar eklenmeli:
- "V3 geçti → tasarım güvenli / optimum / ACI'ye uygun"
- "ETABS lifli kesmeyi kontrol etti"
- "ETABS sehimi doğruladı"
- "lifli senaryo lifsizden pahalı" (S-A)

**R11 — Sorunsuz bulunanlar (bilgi).** Şunlar `runs.csv` ve spec ile tutarlı: P vektörü ve maliyeti, F0 vektörü ve maliyeti, Y90 (run 7) vektörü ve maliyeti; T = 0 (270/270); V3-1…V3-7 eşiklerinin V2-a ile aynı olması (CD2 ≥ 0,95, CD3 ≤ %5, B2 1,00 ± 0,02); "lif katkısız" sütunu (N/A değil); ASCII çalışma yolu; ApplicationExit; SHA kaydı. Bir sınırlama: S3 Q (0,0522) ETABS'le doğrulanamıyor ve bu sınırlama olarak doğru yazılmış.

---

## Özet
- **S-A:** Ana metindeki lifli (90 TL/kg) sonuç = **P** ("bulunan en ucuz uygun tasarım lif içermez, P ile aynıdır"). Run 7 yalnız ek materyalde betimleyici olarak yer alabilir (raporlanırsa V3 + Excel zorunlu). Run 14 yalnız yöntem tablosunda. "Lifli pahalı" ve "optimum lifsiz" yasak.
- **S-B:** Sıra: dayanım ETABS → Excel (dondurulmuş Vu ile) → sehim (ayrı EDB ve klasör, "imposed-Ie" etiketi). Ana metin için sehim bacağı kapı değildir.
- **Karar:** REVİZYON (küçük): R1–R4 dayanım bacağından önce, R5–R7 sehim bacağından önce, R8–R10 rapor öncesi.
