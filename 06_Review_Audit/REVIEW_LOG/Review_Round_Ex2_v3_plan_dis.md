# Dış hakem raporu — Ö2 V3 planı (`03_Code_Execution/EX2_V3_PLAN.md`, 2026-11-20 taslağı)

Hakem: bağımsız dış hakem (Structures; SFRC/RC çerçeve optimizasyonu, ETABS doğrulaması). İç Critic raporu okunmadı. Salt-okunur inceleme; ETABS koşulmadı.
Okunanlar: `EX2_V3_PLAN.md`; `EX2_SPEC.md` §10, §11.1–11.5, §12, §13; `EX2_VALIDATION_REPORT.md` §0, §3, §7 (grep); `04_Results/ex2/campaign4/runs.csv` (270 satır, PowerShell ile süzüldü); `ex2_stats_campaign4.md`, `ex2_analysis_campaign4.md` (ilgili satırlar); `analysis4/F90_evalonly.txt`, `F0Z_evalonly.txt`, `PY_evalonly.txt` (başlıklar).

**Sonuç: REVİZYON.** Plan yapısı doğru (rol ayrımı ETABS ↔ bağımsız Excel, N/A yasağı, yasak cümleler). Ancak ETABS model ayarları V2-a'dan (PCR-25 öncesi) kopyalanmış: **desenli hareketli yük ve ötelenmeli kat (δs) ETABS'te yok**, program ise ikisiyle tasarlıyor. Bu hâliyle V3-3…V3-6 kapıları ve Excel'e giden Vu/Mu programın tasarım zarfıyla aynı yükü görmez; kapı geçse de anlamı zayıf, kalsa da yanlış nedene bağlanır. Düzeltmesi kolay (yeni ETABS koşusu gerekmeden plan metni), bu yüzden BÜYÜK değil.

---

## S-A) 90 TL/kg lifli senaryoda ana metinde hangi tasarım gösterilmeli ve V3'e ne girmeli

### runs.csv doğrulaması (fibre_fp90, 90 koşu)

| Yöntem | En iyi (TL) | Medyan (TL) | En iyiye ulaşan koşu | Lif > 0 koşu |
|---|---|---|---|---|
| YAKO | 237 799,80 (run 14, lif 0) | 240 757,50 | 1/30 | 4/30 |
| BTO | 236 456,22 (run 15, lif 0) | 236 468,59 | 10/30 | 0/30 |
| ATO | 236 456,22 (run 19, lif 0) | 236 456,22 | 25/30 | 0/30 |

- Lif içeren 4 koşu (hepsi YAKO): run 7 242 093,21 TL / 40 kg (B_S2 4D/20); run 26 244 093,97 / 50 kg; run 3 244 968,15 / 70 kg; run 23 246 140,59 / 48 kg. Plan §2'deki düzeltilmiş Y90 değeri (242 093,21; 40 kg) **doğru**.
- Run 7 − P = 5 636,99 TL (%2,38). Lif bedeli 40 × 90 = 3 600 TL; geri kalan **2 037 TL kesit farkından** (B_S1 250×600 ↔ 250×550, B_S2 250×500 ↔ 250×600, B_S3 250×550 ↔ 250×600, kolon C_Edge_S1, C_Inter_S1/S2 farklı). Run 7, lif çıkarılsa bile P'den pahalı kalır (≥ 238 493 TL, lif dışı kalemler). Yani bu tasarım bir **YAKO yerel sonucu**dur, "lifli tasarım"ın temsilcisi değildir; dozu da aralığın alt ucu (4D/20).
- fp90 hücresinin en iyisi (BTO run 15, ATO run 19) etkin tasarım olarak **P'nin aynısı**: `F90_evalonly.txt` ve `PY_evalonly.txt` maliyet, beton m³, boyuna/etriye kg ve stabilite satırları bire bir aynı (ATO vektöründe B_S1 lif tipi geni 1, dozu 0: lif yok).
- Y90n (YAKO run 14, 237 799,80, lif 0) P'den +1 343,58 TL (%0,57); B_S2 250×550, C_Edge_S3 250×300, C_Inter_S2 250×400 ile P'den farklı lifsiz yerel sonuç.

### Karar

**Ana metin tasarımı:** 90 TL/kg için ayrı bir "lifli tasarım" gösterilmez. Hücrenin bu çalışmada bulunan en ucuz uygun çözümü 236 456,22 TL'dir, lif dozu 0'dır ve P ile aynıdır; ana metin bunu söyler. Run 7 yalnız sayısal olarak (maliyet, kg, grup, kaç koşuda) bir cümlede geçer; kesit/donatı tablosu **ek materyalde**. Y90n ana metinde geçmez (yöntem bazlı en iyiler tablosu ek materyalde).

**V3 kapsamı:**
- Kademe 1: **P** (fp90 BTO/ATO en iyilerini de kapsar; bunu raporda `F90_evalonly` ↔ `PY_evalonly` özdeşliğiyle belgeleyin) ve **F0** (ek materyalde "uygun" denen tek lifli tasarım; lif eğilme kredisi en büyük, Excel'in asıl sınavı).
- **Y90 (run 7):** Kademe 1'e alın ama gerekçesi "ana metin lifli tasarımı" değil, "lif içeren tek fp90 tasarımı; ana metinde adı geçtiği için uygunluğu bağımsız kontrol edilir" olsun. ETABS lifsiz bacak + Excel (B_S2 eğilme ve kesme). Ucuzdur (tek lifli grup). Run 7 için `--evalonly`, `--zerofibre` ve `--marginal` çıktıları henüz yok (`analysis4/` içinde run 7 dosyası bulunamadı); V3'ten önce üretilmeli.
- F0Z: referans olarak kalsın (T = 0, 237 504,92 TL; `F0Z_evalonly.txt`). Değeri şu: F0 kesitlerinin **tamamen ETABS ile doğrulanabilen** lifsiz karşılığı; F0 ↔ F0Z ETABS gerekli As farkı lif kredisini doğrudan gösterir. "Rapor tasarımı değil, referans" etiketiyle.
- Y90n ve kalan yöntem en iyileri (fp0 YAKO run 4: 234 655,82 dahil): Kademe 2. Spec §10 "her senaryo × yöntem en iyisi" der; Kademe 2 yapılmazsa bu sapma raporda yazılmalı.

**Yazılabilir cümleler (rejim kaydıyla, spec §11.1 kural 1):**
- "At a fibre price of 90 TL/kg, the cheapest feasible design found (236 456.22 TL; reached in 10/30 BTO and 25/30 ATO runs) contained no fibre and was identical to the plain design P."
- "Fibre was selected in 4 of the 90 runs, all by YAKO; the cheapest of these (242 093.21 TL, 40 kg, beam group B_S2 at 20 kg/m³) was 2.38 % more expensive than P, of which 3 600 TL was the fibre cost and the rest came from different member sizes."
- "Under these assumptions the search did not select fibre at 90 TL/kg; the section-fixed break-even estimate is a lower bound (5–14 TL/kg)."

**Yasak cümleler:**
- 237 799,80 TL'yi "lifli tasarım/lifli en iyi" diye sunmak (lif 0).
- Run 7'yi "lifli optimum", "lifli tasarım", "the fibre-reinforced solution" olarak sunmak; "lif maliyeti %2,38 artırır" (farkın %36'sı kesit farkı; nedensel değil).
- "Lifli ve lifsiz optimumlar aynıdır" ("optimum" yok; "en ucuz bulunan çözümler aynı" denir).
- "Lif 90 TL/kg'da ekonomik değildir / pahalıdır" (spec §12 madde 4–5); "başabaş X TL/kg" tek sayı.
- fp90 ↔ plain Mann–Whitney farkını lif etkisi diye yorumlamak (YAKO medyan farkı arama verimliliğidir).

**Düzeltilmesi gereken mevcut hatalar:**
1. `EX2_V3_PLAN.md` §4 madde 5 ve §9 madde 2 hâlâ Y90 = 237 799,80 TL yazıyor; §2 düzeltmesiyle çelişiyor. §9 madde 2'deki soru yanlış tasarıma işaret ediyor.
2. `04_Results/ex2_analysis_campaign4.md` satır 151: "YAKO 4/30 koşuda lif seçti ve bu tasarımlar daha pahalı (en düşük 237 799,80 TL)" **yanlış**; lif içeren en düşük 242 093,21 TL'dir. 237 799,80 lif 0'dır. Ana metne bu satırdan sayı taşınmadan düzeltilmeli.

---

## S-B) Bağımsız lifli Excel ve ETABS sehim bacağı: aynı oturum mu ayrı mı

**Karar: ayrı iş paketleri, sıralı; aynı gün yapılabilir ama ayrı EDB, ayrı çıktı dosyası, ayrı rapor alt bölümü.**

Sıra:
1. **V3-a ETABS tasarım bacağı** (lifsiz kesit, düzeltmesiz, aşağıdaki desen/δs düzeltmeleriyle): P, F0, F0Z, Y90. Çıktı: kuvvetler, D/C, gerekli As, Av/s, kritik kesit Vu/Mu/Nu.
2. **V3-b bağımsız Excel (lif):** girdi olarak V3-a'nın ETABS kuvvetlerini **ve** programın zarfını ayrı sütunlarda alır. Excel V3-a bitmeden başlanamaz (Vu kaynağı); bu yüzden "aynı oturumda paralel" seçeneği zaten yoktur.
3. **V3-c sehim bacağı:** tasarım EDB'sinin "farklı kaydet" kopyasında. Özellik düzenleyicileri (Ie/Ig) ve ek D/L desen durumları tasarım modeline **asla** girmemeli; girerse kuvvet dağılımı (dolayısıyla V3-1 ve D/C kapıları) bozulur ve hangi koşunun hangi modelden geldiği izlenemez. Ie'nin bağımsız Excel kontrolü (Mcr, Icr, Ma; ACI 24.2.3.5) V3-b dosyasında ayrı sayfa olarak yapılır, V3-c'den önce.

Gerekçe: üç bacağın kanıt türü farklıdır ve karışırsa makale "ETABS'te doğrulandı" cümlesini lifli tasarım ve sehim için de taşır (spec §12 madde 12 ihlali).

**Etiket şeması (zorunlu, her CSV satırında ve raporda sütun olarak):**
- `PROGRAM` — Ex2Model `--evalonly` çıktısı.
- `ETABS-DOĞRUDAN` — ETABS'in kendi tasarımı, lifsiz kesit, düzeltme yok.
- `ETABS-LİF-KATKISIZ` — lifli tasarımın ETABS'te lifsiz okunan değeri (kapı dışı, bilgi).
- `ETABS-EŞLEMELİ` — sehim bacağı: Ie programdan girdi, ETABS yalnız doğrusal çözüm yapar; **doğrulama değil, varsayım eşleşme kontrolü**.
- `BAĞIMSIZ-HESAP` — Excel (lif Mn, lif kesme, Ie, maliyet).
Rapor başlıkları da bu ayrımı taşımalı: "V3-a ETABS yeniden analizi (lifsiz kesitler)", "V3-b Bağımsız hesap (lif katkısı, Ie)", "V3-c Sehim varsayım eşlemesi". Makalede yalnız V3-a için "re-analysed in ETABS" denir.

Risk: Excel'de ETABS Vu ile program Vu farklı kritik kesitte (AÇIK-14: düğümden d ↔ ETABS istasyonu) okunursa D/C sütunları karışır; Excel'de iki Vu ayrı sütun, D/C her ikisiyle verilmeli, kapı hangisiyle ise başlıkta yazılmalı (öneri: program kuralı + ETABS kuvveti).

---

## Metodoloji bulguları

**M1 (büyük, kapıları geçersiz kılar) — desenli hareketli yük ETABS'te yok.** Plan §3: "tek yük deseni, PatLLF = 0, yalnız U1 ve U2". Bu V2-a ayarıdır (2026-11-16, PCR-25 öncesi; `EX2_VALIDATION_REPORT.md` §0). Kampanya 4 programı 26 kombinasyonlu desenli zarfla tasarlar (spec §11.2 PCR-25). V2-a §3 notu, ETABS'in kendi PatLLF'siyle açıklık momentinin 114,5 → 174,8 kN·m çıktığını gösteriyor: etki küçük değil. Sonuç: (i) ETABS gerekli As programınkinden **düşük** çıkar, V3-5 "0,98–1,10" bandı kıyas değil, yük farkını ölçer; (ii) Excel'e giden ETABS Vu desenli zarftan küçüktür, lif kesme D/C'si güvensiz yönde iyimser olur. Düzeltme: `RcCombos2D.PatternCombos`'un 24 desenini ETABS'te açık yük durumu + kombinasyon olarak tanımlayın (PatLLF = 0 kalır, ETABS'in kendi yaklaşığı kullanılmaz), tasarım kombinasyonu listesi 26 olsun; V3-1 kuvvet kapısını en az U1, U2 ve iki desen için uygulayın.

**M2 (büyük) — ötelenmeli kat sınıflaması ETABS'te yok.** Plan §3 "NonSway". runs.csv: P'de 2 kat (S1 Q = 0,0636, S2 0,0817), F0'da 3 kat, Y90'da 3 kat **sway**; program bu katlarda δs uygular (PCR-22). V2-a §7 bunu koşu A (NonSway), B (Q > 0,05 katlarında Sway Ordinary), C (δ = 1) ile çözmüştü. V3'te de aynı üçlü zorunlu; kolon kapısı (V3-3) koşu B ile, e_min/P-M kontrolü koşu C ile yapılır. Yalnız NonSway ile kolon kapısının geçmesi sonuç kanıtı olmaz.

**M3 — 6.2.6 sınırı.** P ve F0 oranı 1,3800 / 1,3755 (marj %1,5–2). Kapı yalnız "O/S" bayrağına bakmamalı: ETABS'in δns, EI (βdns, 0,4EcIg ya da 0,25EcIg seçimi), Pc ve Cm değerleri satır satır okunup programla yan yana konmalı; ETABS "Delta_ns exceeds 1.4" mesajı ayrı sütun. Aksi hâlde %2'lik fark EI tanımından gelebilir ve "BULGU" yanlış nedene bağlanır.

**M4 — başarısızlık eylemi çelişkili.** §8 satır 1 "IA'ya PCR seçeneği (kampanya 5)" diyor; spec §13 IA kararı "kampanya 5 yapılmaz; PCR yok". Ön kayıtta önceden ne yapılacağı yazılmalı (öneri: tasarımın "uygun" iddiası çekilir, en yakın uygun komşu `--evalonly` ile değil ETABS ile raporlanır, kampanya yok). Ayrıca eksik satırlar: (a) **P** için ETABS lifsiz kiriş eğilme/kesme D/C > 1 (P ana metin tasarımı; en kritik başarısızlık, tabloda yok); (b) Excel lif kesme D/C > 1 (ETABS Vu ile); (c) maliyet Excel ↔ program > %0,5; (d) ETABS Vu > program zarf Vu (kritik kesit farkı dışında).

**M5 — Excel eğilme sayfası D/C vermiyor.** §4.2 yalnız "Excel Mn ↔ program Mn ≤ %1". Bu, programın MC2010 uygulamasının yeniden üretimidir, tasarım kontrolü değil. Eklenmeli: φMn,f (Excel) ≥ Mu (ETABS, desenli zarf) ve PCR-24 eksenel çekme düzeltmesi (Nt(d − h/2), Nt/(φfy)); D/C ≤ 1 kapı. Raporda "independent re-computation of the fibre model; model validity (MC2010 σ–ε, karma γF + φ formatı) not verified" cümlesi şart.

**M6 — kesme kaynak atfı.** §4.3 "ΔVF (MC2010 Denk. 5.6-8; A63)": 5.6-8 lcs bağıntısıdır (spec §11.5); lif kesme artımı spec §10'da Eq. 7.7-4. Atıf düzeltilmeli. Excel'de Vc de ACI 22.5.7.1 eksenel çekme terimiyle (PCR-24) hesaplanmalı; aksi hâlde program Vc'sinden sistematik sapma çıkar.

**M7 — sehim bacağı eşlemesi.** (a) "I22 = Ie/Ig": XZ düzleminde `SetRectangle(T3 = h, T2 = b)` ile düzlem içi eğilme genelde **I33**'tür; I22 düzlem dışıdır. Yanlış eksene düzenleyici verilirse ETABS sehimi değişmez ve kapı, Ie = Ig sehimiyle "kaldı" diye yanlış bulgu üretir. Geri okuma + tek kirişte kapalı form testi (5wL⁴/384EI) koşudan önce yapılmalı. (b) %2 kabulünün "fark yalnız ayrıklaştırma" gerekçesi ancak şu eşlemelerle geçerli: kayma şekil değiştirmesi (ETABS varsayılan açık; program Euler–Bernoulli ise kesme alanı düzenleyicisi), kolon eksenel kısalması, kolon rijitliği (Ig mi azaltılmış mı), sehim tanımı (mutlak düşey yer değiştirme mi, mesnet kirişine göre göreli mi), D'nin öz ağırlık içeriği. Plan bunları listelemeli. (c) Bu bacağın katma değeri düşüktür: süperpozisyon zaten bağımsız PowerShell aracıyla 4/4 eşleşmiş (spec §11.5). Asıl bağımsız kontrol Ie (Mcr, Icr, Ma) Excel'idir; öncelik ona verilmeli, ETABS sehim bacağı isteğe bağlı ve ek materyal.

**M8 — F0Z.** Rolü doğru ama gerekçesi "aşım lifin mi kesitin mi" yalnız sehim için anlamlı (lif sertliği zaten modelde yok, F0 ve F0Z sehimi yalnız donatı farkından ayrılır: 0,9847 ↔ 0,9548). Raporda bu sınır yazılmalı; F0Z sehim farkından "lif sehimi etkiler" çıkarılamaz (spec §12 madde 7).

**M9 — lif için doğrulama dili.** Plan §1 doğru yasakları koymuş. Ek: Excel aynı kaynak verisini (gizli üretici fR, Q18) ve aynı modeli kullanır; "bağımsız" yalnız **uygulama** bağımsızlığıdır. Makale cümlesi önerisi: "fibre contributions were re-computed in an independent spreadsheet implementation of the same fib MC2010 model; they were not verified by ETABS or by test". fR × 0,8 bayraklı varyant (§4.4) kapı değil bilgi olarak etiketlenmeli; F0'da fR × 0,8 ile D/C > 1 çıkarsa bu sonuç ek materyalde aynı tabloda verilmeli (seçici raporlama yok).

**M10 — ön kayıt.** Plan, kampanya 4 sonuçları görüldükten sonra yazıldı; kapı eşikleri ETABS koşusundan önce dondurulmalı (dosyaya tarih + "V3 koşusu öncesi" satırı, sonrası değişiklik "post-hoc" alt bölümü). V3-5 bandı (0,98–1,10) desenli yük düzeltmesinden (M1) sonra yeniden yazılmalı.

**M11 — kapsam beyanı.** Kademe 2 yapılmazsa spec §10'dan sapma (her senaryo × yöntem en iyisi) raporda açıkça yazılmalı; yöntem en iyileri ek materyal tablosunda "V3 yapılmadı" etiketiyle durur, N/A değil.

**M12 — küçük.** §4.5 maliyet Excel'i AGENTS kural 2'deki `04_Results/Maliyet_Metraj.xlsx` ile bağlanmalı (ayrı dosya olabilir ama aynı birim fiyat sayfasına referansla). §7 "ETABS sürümü 22.6.0.4035" koşu günlüğünden geri okunmalı, plandan kopyalanmamalı.

---

## Özet

| Konu | Karar |
|---|---|
| S-A ana metin | 90 TL/kg en ucuz bulunan çözüm = P (lif 0); ayrı lifli tasarım tablosu yok; run 7 tek cümle, ayrıntı ek materyal |
| S-A V3 | Kademe 1 = P, F0, Y90 (run 7; lif içeren tek fp90 tasarımı), F0Z referans; Y90n ve yöntem en iyileri Kademe 2 |
| S-B | Ayrı paketler, sıralı: ETABS tasarım → Excel (lif + Ie) → sehim (ayrı EDB kopyası, isteğe bağlı); beş etiketli kaynak sütunu |
| Zorunlu düzeltmeler | M1 desenli yük, M2 sway/δs koşu A/B/C, M4 başarısızlık tablosu, M5 Excel D/C, M7 I33 ve eşleme listesi, Y90 tutarsızlıkları (plan §4.5, §9.2; analiz md satır 151) |
| Sonuç | **REVİZYON** |
