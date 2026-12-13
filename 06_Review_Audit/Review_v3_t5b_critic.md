# Critic: T5b (yüksek P/Pc) ETABS turu (2026-12-13)

**KARAR: KOŞULLU ONAY.** Sayısal sonuçlar (4 hücre) doğru ve ham veriyle birebir. Koşullar: (K1) vaka 11 hücreleri "ETABS O/S + δns > 1,4, sınır dışı" olarak etiketlenir, D/C değerleri betimsel bile olsa "tasarım sonucu" sayılmaz; (K2) ön kayıt zamanı iddiası "kanıtlanmış" değil "dolaylı kanıtlı" diye yazılır; (K3) "<%0,05" yerine gerçek sapma verilir. Ana metne girmez (IA onayı + Critic koşulları).

## 1. Ön kaydın zamansal bütünlüğü: KISMEN KANITLI (B0 tekrar etmedi, ama kanıt zayıf)
- Bat: 13:22:29 (dosya zamanı); koşu: lu4/stdout.txt 13:25:11, lu5 DONE 13:27:26; rapor `V3_HANDCALC_REPORT.md` ve HANDOFF son yazım 13:29:42 (koşudan SONRA, çünkü sonuç da aynı dosyada). Ön kayıt maddesi (rapor satır 93) bat SHA-256'sını (0e9122a1…, şimdiki bat ile aynı, doğruladım) içeriyor; yani bat'tan (13:22:29) sonra yazılmış, koşudan (13:25:11) önce olması mümkün ve makul (pencere ≈ 3 dk).
- Ama ispatlayan bağımsız kayıt yok: git'te commit yok (son commit 13:11:40, T5b'den önce; `git status`: bat, t5b/ izlenmiyor, rapor değişik). HANDOFF (237) "rapor SHA-256 6ed0f31b…" diyor; o sürüm ezildi (rapor aynı dosyada sonradan düzenlendi, SHA şimdi farklı; 33af7273… HANDOFF 238), 6ed0f31b…'yi doğrulayacak kopya yok. Yani "koşudan önce yazıldı" iddiası kendi beyanına dayanıyor; (237)'nin HANDOFF'a, koşudan önce yazıldığı da dosya zamanıyla doğrulanamıyor (HANDOFF tek dosya, 13:29:42).
- Zayıf nokta önceki turdakiyle aynı sınıfta: ön kayıt ve sonuç aynı dosyada. Önerilen düzeltme: ön kayıt metninin ayrı dondurulmuş kopyası (ör. `T5B_ONKAYIT.md` + SHA) ya da Gemini'nin commit'i koşudan önce atması; bu tur için geriye dönük yapılamaz, sınırlama cümlesi yazılır (bkz. §Cümleler).
- Risk azaltıcı: öngörü kapalı formüldür (§2), sonuç görülmeden de aynı çıkar; sonuç bilgisiyle "uydurma" ihtimali düşük, ama gerçekçi 'ön kayıt' değeri formül kalibrasyonu kadar.

## 2. Öngörülerin yeniden hesabı: DOĞRU
Ec = 4700·√40 = 29 724,6 MPa, Ig = 6,75·10⁸ mm⁴, Pc = π²·0,4·Ec·Ig/lu²: 4 951 kN (4 m) / 3 168 kN (5 m). δns = 1/(1 − Pu/(0,75Pc)): vaka 10: 1,17501 / 1,30331; vaka 11: 1,47647 / 2,01706. Rapor (1,175/1,303/1,476/2,017) ile uyumlu. Pu: CSV `P_kN` 553,0300 ve 1198,2310 (lu4/lu5 results.csv satır 2-3), ETABS PMM tablosu P = 553,03 / 1198,231 (basınç pozitif okunmuş; FEM kuvvet sütununda −553,03 = basınç): işaret doğru. M3 = 91,219 / 45,623 girilen.

## 3. Ham veri: DOĞRU (dört hücre elle doğrulandı)
PMM MMajor / girilen M3 (Top = Bottom aynı):
- vaka 10 lu4: 107,183 / 91,219 = 1,17500; lu5: 118,8864 / 91,219 = 1,30331.
- vaka 11 lu4: 67,3608 / 45,623 = 1,47647; lu5: 92,0244 / 45,623 = 2,01706.
Gerçek sapma formüle göre ≤ %0,0005 (yuvarlama düzeyi), %0,05 değil.
- D/C (results.csv sütun etabs_ratio_R): 1,20086; 1,35963; 0,99712; 1,32555 → rapor 1,2009/1,3596/0,9971/1,3255 aynı.
- lu = 1 m: `colsingle/full/etabs_single_col_tables.csv` satır 46 (vaka 10: 1,039) ve results.csv/ v3_etabs_classify.csv (1,0387; 0,7776) doğru.
- İkinci eksen: lu5 vaka 11 MMinor 58,5858 = 1198,231 × 0,02424 × 2,0171 = 58,587 ✓. (e_min = 24,24 mm.) Aynı oran lu4 vaka 11 (42,8841/29,046 = 1,4765) ve vaka 10 (15,7515, 17,4714) için de tutuyor; yani δns hem M3'e hem e_min momentine uygulanıyor.
- Overwrites: Dns/Cm = 0, Non Sway; formül βdns = 0, Cm = 1 ile birebir.

## 4. Uyarı ve D/C yorumu: ÖNEMLİ EKSİK
- console_colsingle.txt: lu4 satır 45 ve lu5 satır 45 (vaka 11) `warn[Delta_ns exceeds 1.4 (ACI 318-14 6.2.6, 6.6.4.5.1).]`; vaka 10 satırları (21) `warn[]`. Rapor ile uyumlu.
- **Rapor/özette olmayan bulgu:** `etabs_single_col_tables.csv` vaka 11 PMM satırlarında (Top/Bottom, lu4 ve lu5) RatioRebar BOŞ ve Status = **O/S** (overstressed), oysa lu = 1 m'de oran 0,778 ve Status boş (full tablo satır 51). Yani vaka 11'de ETABS tasarımı "geçersiz/aşırı gerilmiş" işaretlemiş; D/C 0,9971 (lu4) API'den geldi, ama ETABS tablosunda boş. 0,9971 < 1 olması "uygun" demek DEĞİLDİR; T5B_SONUC.md bunu yazmıyor, "yine de D/C hesapladı" cümlesi yanıltıcı.
- ACI 6.2.6/6.6.4.5.1: δns > 1,4 sınırı aşılmış → hücreler "kapsam dışı" etiketlenmeli (bu iki hücre: vaka 11 lu4 δ = 1,476; lu5 δ = 2,017). Büyütme tutarlılığı (formül) bu hücrelerde de geçerli, ama D/C yorumu geçersiz. Vaka 10 (≤ 1,303) sınır içinde, D/C > 1 (1,2009; 1,3596) yorumlanabilir: moment büyütmesi D/C'yi lu = 1 m'ye göre %15 / %31 artırıyor (δ ile aynı mertebe).
- Vaka 11 D/C'leri lu = 1 m'de 0,7776, lu4'te 0,9971 (+%28), lu5'te 1,3255 (+%70) < δ artışı (1,476 / 2,017): doğrusal olmayan PMM yüzeyi nedeniyle; yorumsuz bırakılmalı.

## 5. İddialar
- "ETABS δns'si ACI formülüyle <%0,05 uyuşur": doğru ama eksik tanımlı (gerçekte ≤ %0,0005; 4 hane yuvarlaması). Önerilir: "≤ %0,001 (dört ondalık yuvarlaması içinde)". Gevşek bant ±%10 ile "formülle tutarlı" hükmü ön kayda göre doğru; bandın bu kadar geniş olması bilgi taşımaz, ama hükmü bozmaz.
- Bağımsızlık: ön kayıt T5 sonuçlarından (vaka 4 uyuşması) sonra, aynı formülle yazıldı; formül şartname (ACI 6.6.4.5) olsa da öngörü "kör" değil, T5'te ETABS'in bu formülü uyguladığı zaten görülmüştü. Not düşülmeli: T5b doğrulama değil, formülün yüksek P/Pc'ye (δ ≤ 2,0) genişlemesi.
- Yasak ifadeler: T5B_SONUC.md ve rapor "program δns'yi ETABS ile doğruladı", "1,26'nın nedeni δns'dir", genelleme DEMİYOR; açıkça "Verilmeyen" listesinde. Sızıntı yok. ✓
- Bat: önceki turun açıkları kapanmış: SHA kontrolü (shabad), exe SHA beklenen daf46105… (konsolda aynı exe; ben doğruladım rapor değeriyle aynı), EXCEPTION, sonuç CSV var denetimi, `ANAL` denetimi, 'BITTI: 2 vaka', exit code. Bu turda EXCEPTION/ANAL yok. Hâlâ sadece ayrı ETABS kullanıyor (`pause` + tasklist uyarısı). Küçük: `findstr ANAL` "ANALİZ ÇALIŞTIRILAMADI"nin ASCII kısmına bakıyor, UTF-8'de İ kodu aksan kayması riski var (ANAL öncesi harf yok, güvenli). Kapılar gevşetilmedi; yeni PCR/araç yok (HANDOFF 237-238: program DeltaNs aracı onaysız) ✓.

## Yapılması gerekenler
1. T5B_SONUC.md ve rapor §6b'ye vaka 11 için "PMM tablosu Status = O/S, RatioRebar boş; δns > 1,4 sınır dışı" ekle; D/C 0,9971 ve 1,3255 "tasarım sonucu değil, betimsel API değeri" etiketle.
2. "<%0,05"yi gerçek sapmayla değiştir; "formülle tutarlı" hükmüne "bant ±%10, gözlenen ≤ %0,001" ekle.
3. Ön kayıt zaman iddiası: "kendi beyanı + bat SHA'sı + dosya saatleri; bağımsız commit yok" yaz; bundan sonra ön kayıtları ayrı dosya + SHA, Gemini commit koşudan önce.
4. T5'ten sonra yazıldığı notu; "doğrulama" değil "kapsam genişletme".

## Rapora işlenebilir
- "ETABS 22 (4 koşu, tek kolon 300×300, fc = 40 MPa, βdns = 0, Cm = 1) δns değerleri ACI 318-14 6.6.4.5 formülüyle dört ondalık yuvarlaması içinde uyuşur (δ = 1,175–2,017); e_min momenti de büyütülür."
- "Vaka 10 (δ ≤ 1,303) ETABS sınırı içinde; D/C lu = 1 m'ye göre %15 ve %31 artar."
## İşlenemez
- "Program δns'yi doğruladı"; "ETABS D/C = 0,997 ve 1,326 vaka 11 için tasarım sonucudur"; "δns = 1,26'nın nedenidir"; "formül her kesit/βdns için geçerli"; "ön kayıt koşudan önce bağımsız olarak kaydedildi".
