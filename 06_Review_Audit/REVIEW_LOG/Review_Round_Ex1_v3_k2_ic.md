# İç Critic: Ö1 V3 takip testleri (Kademe 2 takibi, A–D/REP/ACT1) — Review_Round_Ex1_v3_k2_ic (2026-11-22)

**Karar: KOŞULLU ONAY.** Ham veri ve sayılar yeniden hesaplandı ve tutuyor; SHA256SUMS.txt `sha256sum -c` ile OK. Yorum katmanında dört düzeltme zorunlu (§1d, §3, §4, §5). Ana metne giriş yok (kural 10). Kod, sonuç ve ETABS'e dokunulmadı.

Yöntem: `followup_etabs/{P_rep,P2_A,ACT1_A,P_gzero}/analysis.csv` ve `analysis.c2.csv`, `SCWB_separation.csv`, `BeamDesign.vb:93–167`, `Ex1Evaluator.vb:189,221`, `EtabsEx1_V3/Design.vb:88–89` Python (-I) ile yeniden okundu; yazan ajanın tablolarına başvurulmadı.

## 1. Grup düzeyi Vc = 0 kararı

**(a) Kod gerçekte ne yapıyor.** `BeamDesign.vb:136–144`: gruptaki tüm kirişler gezilir, `vdy + vs` en büyük olan seçilir (`worst`), `Ve/Vseis` yalnız o kirişten alınır; `o.ZeroVc = o.Vseis >= 0.5 * o.Ve` (satır 144) tek bool olarak tüm gruba uygulanır; `vcConf` (148) ve buradan `AvConfPerS` (150) ve `G_Crush` (149) bu bool'a bağlıdır. Rapordaki tarif doğru.

**(b) ACI 318M-14 18.6.5.2 ile uyum.** Madde, her elemanın uç bölgesi (2h) için ayrı ayrı uygulanır: o elemandaki deprem kaynaklı kesme, o elemandaki maksimum gerekli kesmenin yarısını ve üstünü oluşturuyorsa (ve Pu < Ag·f'c/20) o elemanda Vc = 0. Grup tasarımında doğru muhafazakâr kural, grubun gereksinimini üyelerin kendi gereksinimlerinin zarfı yapmaktır. Program ise grubun gereksinimini "en büyük Ve'li kirişin" Vc kredisiyle verir. Bu zarfı garanti etmez: en büyük Ve'li kiriş eşiğin altında kalıp başka bir kiriş üstünde kalabilir. Sonuç, madde ile uyumsuz ve güvensiz yönlü. Önceki Critic turu (`Review_Round_V2h.md:29`, "Vc=0 koşulu ✓ 18.6.5.2") eşiği doğru yazılmış saymış, grup-zarf sorusunu sormamıştı; bu düzeltme önceki onayı daraltır.

**(c) Sayıyla (P_rep, ETABS E412 satırları, 4 kombinasyondan; program grup değerleri `prodAvConf`, `prodZeroVc`):**
- Bx_S12: program Vseis/Ve = 61 491,7 / 132 352,3 = **0,4646** → ZeroVc=0 → Av/s = 0,2334 (= Av,min tabanı). Vc=0 olsaydı (Ve/φ)/(fyt·d) = 132 352/0,75/(420·540) = **0,778**. Oran 3,3.
- By_S12: 73 406,2 / 145 079,9 = **0,5060** → ZeroVc=1 → 0,7806.
- Yani Av/s gereksinimi Vseis/Ve = 0,4646 ile 0,5060 arasında 0,23 → 0,78 sıçrıyor (kesintili, 3,3 katlık bir uçurum).
- Gruplar içi tutarsızlık (aracın kiriş bazlı vp/Ve'si, E412): P_rep Bx_S12 36/36, Bx_S34 36/36, By_S34 32/32 kirişte vp/Ve ≥ 0,5 iken program grubu ZeroVc=0 vermiş; P2_A'da 4 grubun hepsi (136/136); ACT1_A'da 104/136. Ancak aracın vp/Ve'si ile programın grup oranı aynı tanım değil: araç gravite kesmesi 54,88 kN (ETABS), programın Vdy'si 70,86 kN ((1+ez)G+Q+0,2S). Karar eşik civarında ve gravite tanımına duyarlı (0,46 ↔ 0,53); bu, düzeltme PCR'ında ayrıca ele alınmalı.
- Program grup Av/s'si, ETABS gereksiniminin %95'inin altında kalan kiriş sayısı (E412): P_rep 104/136, P2_A 136/136, ACT1_A 104/136 (E411: 58, 68, 48 / 136). ETABS/program oranı Bx_S34, By_S34 için 0,58–0,83 (P2_A'da en düşük 0,581–0,592).
- Hem E411 hem E412'de gözlenen fark tek nedene indirgenemez (gravite tanımı, Mpr donatısı, fyt eşdeğeri de katkı veriyor, §3); ama grup-zarf kusuru yönü ve büyüklüğü açıklayan baskın aday.

**(d) "Üretim tasarımı güvenliği yalnız detay aralığı sınırına mı dayanıyor?" Evet; ama rapordaki "≥ 1,6 kat" ifadesi iyimser.**
- `BeamDesign.vb:152`: sLimConf = min(d/4, 6·20 mm, 150 mm) ≤ 120 mm; av = 2·π·10²/4 = 157,08 mm² → sağlanan Av/s ≥ 157,08/120 = **1,309** mm²/mm (tüm gruplarda; d küçüldükçe artar). `LongBarDia = 20` ve `StirrupDia = 10` varsayım sabitleridir (satır 108–109), gerçek çubuk seçimi değil.
- Rapordaki 1,6 kat, ETABS gereksinimine göredir (maks ETABS 0,794 / 0,818 / 0,858 → 1,309/0,858 = 1,53 en az; ≈ 0,64 oranı). Elle Vc = 0 kapasite-kesmesi taleplerine (ELLE) göre ise `analysis.csv` maks AvS_ELLE = 0,959 (P), 1,081 (P2_A), **1,090 (ACT1_A)** → sağlanan/elle gereksinim ≥ 1,309/1,090 = **1,20**. Yani sınır "≥ 1,6 kat" değil "≥ 1,2 ile 1,5 kat arası". Bu tasarımlar yine uygun, ancak "güvende" cümlesi bu iki sayıyla birlikte verilmelidir.
- Boşluk: bu yalnız beş (ACT1 dahil üç ETABS'te okunmuş) tasarım için ölçüldü; 863 T=0 tasarım için değil.

**(e) Program hatası mı, değerlendirme tercihi mi?** **Program (tasarım kuralı) hatası**, güvensiz yönlü, ancak bu kampanyada bağlayıcı olmayan. Gerekçe: ACI madde eleman bazlı; grup-zarf alınmadığı için bir ACI 18.6.5.2 ihlali söz konusu; "tercih" denemez. Etkisi: gerekli Av/s düşük hesaplanır; sağlanan Av/s sınır kuralıyla zaten bunun üstündedir.

**(f) 10 000 FE kampanyalarına (Faz 2/3) etkisi.**
- Maliyet: etriye maliyeti `Ex1Evaluator.vb:189` SConf/SMid'den gelir; SConf = max(50, min(av/AvConfPerS, sLimConf)). Gereksinim ≤ 1,309 ise SConf sınır değerinde kalır ve maliyet etkilenmez. Beş ETABS tasarımında elle Vc=0 gereksinimi ≤ 1,09 → maliyet etkisi yok (ÇIKARIM, bu beş tasarım için).
- Uygunluk yönü: `G_Crush` (149) de Vc kredisine bağlı (Vc=0 → daha sıkı). Kampanya genelinde en küçük ezilme marjı 0,6289 (`active_constraints.md` §2; yani Vc kredili oran ≈ 0,371). Vc = 0 ezilme oranına en fazla 0,17√f'c·bw·d / (0,66√f'c·bw·d) ≈ +0,258 ekler (düz beton) → ≈ 0,629 < 1: ezilme kapısı yine geçer; **uygunluk bu yolla bozulmaz** (düz beton için sınır hesabı; lifli VRdF için bu sınır sınanmadı).
- Av/s'nin sınırı aşması için gereken eşik: b=250, f'c=40 → oran > 0,53; f'c=30 → > 0,61 (hesap: 0,66√f'c·b/420 oran başına 2,48 / 2,15; sınır 1,309). Kampanyadaki en kötü oran (≈0,629) bu eşiği geçer. Dolayısıyla **kampanyanın hiçbir tasarımında maliyet/SConf etkisi olmadığı kanıtlanamaz**; kanıtlanabilen, beş ETABS tasarımında ve ezilme sınırı içinde olduğudur. Çözüm yolu ETABS'siz: 863 T=0 tasarımı düzeltilmiş kuralla yeniden değerlendirmek (§2).
- Lifli senaryo: grup Vc kredisi lifli kirişte VRdF'yi içerir (`VcOf`, satır 163–166), yani sapma lifli grupta daha büyük olabilir (Vc kredisi büyük). Bu, "lifli ≥ lifsiz" gibi bir karşılaştırmaya kayma kaynağı olabilir, ancak karşılaştırma iddiaları zaten yasak (Faz 3 hakem sonuçları) ve burada ölçülmedi.

## 2. PCR ve donmuş sonuçlara ne yazılmalı

1. **PCR gerekir** (güvensiz yönlü, ACI maddesiyle uyumsuz kural): (i) `ZeroVc` grup zarfı: gruptaki herhangi bir üye eşiği geçiyorsa grup Vc = 0 (veya gereksinim = üye bazlı max); (ii) gravite tanımı (Vdy'nin (1+ez)G+Q+0,2S ↔ ETABS 54,88 kN) kararı ayrı madde olarak PCR'a yazılsın; (iii) fyt eşdeğeri ve Mpr için sağlanan As, ayrı PCR maddeleri (IA kararı); program değişikliği yalnız IA onayıyla (AGENTS kural, Developer Agent). Bu PCR yazılmadan kod değişmez.
2. **Kampanyalar yeniden koşulmaz**, ilk adım ETABS'siz çevrimdışı yeniden değerlendirme: 863 T=0 tasarım düzeltilmiş `BeamShear.DesignGroup` ile (yeni, ayrı klasör; donmuş DLL'ler ve sonuçlar bozulmaz) değerlendirilir; çıktı: kaç tasarımda SConf<sınır / G_Crush>0, en ucuz uygun tasarım ve sırası değişiyor mu. Sonuç "etkilenmedi" ise yalnız sınırlama beyanı; "etkilendi" ise IA kararı (yeniden koşu ya da yeni sürüm etiketi). Kural 7: kampanya ortasında kod değişmez; yeni sürüm yeni ikili/SHA ile ayrı kayıt.
3. **Donmuş sonuçlara şu beyan eklenir** (ek materyal + sınırlama): "Kampanya (program c1a95951, FemCore 8da9dfd2, RcCore 14f84b75) kiriş sargı-bölgesi Vc = 0 kararını grup düzeyinde, en büyük Ve'li kiriş için vermiştir; ACI 318M-14 18.6.5.2 eleman bazlıdır. Beş ETABS tasarımında sağlanan etriye Av/s, detay sınırı nedeniyle ETABS gereksiniminin ≥ 1,5 katı, elle Vc = 0 gereksiniminin ≥ 1,2 katıdır; 863 tasarım için etki çevrimdışı yeniden değerlendirmeyle belirlenmiştir/belirlenecektir."

## 3. fyt = 413,69 MPa eşdeğeri ve min Av/s birim dönüşümü

**Destekleniyor (kısmen).**
- P_gzero (G/Q/S=0): H3b/ETABS oranı E411 ve E412'nin 136'şar satırının tamamında 0,9995–0,9999 (rapor "0,999–1,000"; doğru). H1 (gerekli alan) 0,636–0,982: sağlanan As ve fyt eşdeğeri 0,98→1,000 farkını kapatıyor. Bu, rastlantı olamayacak kadar sıkı (136/136, ±%0,05).
- Bağımsız ikinci yol: Test D. 0,35·b/420 = 50 psi·b/60 ksi = b/1200 → 0,20833 (fc=30, iki birim sistemde de aynı); 0,75√f'c(psi)/60 ksi ile fc=40 → 0,23802 (ETABS ile oran 1,0000); fark %1,98 = %1,52 (413,69↔420) + %0,44 (0,062↔0,0623). Aritmetik yeniden hesaplandı: tutuyor. İki bağımsız gözlem (kapasite kesmesi ve min Av/s) aynı "60 ksi" kaynağına işaret ediyor.
- Model girdisi 420 MPa (`Design.vb:89`, `SetORebar_1(…420000, 500000, 462000, 550000…)`); girdide 413,69 yok → fark ETABS içi ABD-birim dönüşümüdür (ÇIKARIM; OAPI'den okunmadı: rapor da "AÇIK" diyor, doğru).

**Çıkarımın sınırları (düzeltme):**
- "fyt = 413,69" tek parametreli post-hoc uyum (H3b, H1/H2a/H3a görüldükten sonra seçildi). Mpr (1,25 fy) de aynı fy'ye bağlı olabilir; fyt ve fy ayrıştırılamaz, yalnız Av/s ∝ Ve/fyt bileşkesi. Bu yüzden "ETABS kesme dayanımı 413,69 MPa eşdeğeri davranıyor" yazılabilir; "ETABS fyt = 60 ksi kullanıyor" yazılamaz.
- Test yalnız gravite=0'da sıkı: orada vp/Ve = 1,000 (Vc = 0 tetikli); Vc kuralının ve gravite kesmesinin davranışı bu testle sınanmadı. Gravite açıkken E412'de H3b 0,986–0,9999 (116/136 ±%1), E411'de 52/136 ±%1 (geri kalan satırlarda ETABS Av,min tabanında: H3b maks 3,33).
- "V3-B3 KALDI'nın büyük kısmı ölçüm tabanı farkı" cümlesi yalnız aracın elle formülü için (gerekli As) doğru; üretim programının grup Av/s'si (`prodAvConf`) bunun dışında ayrı bir kusur taşır (§1). İkisi karıştırılırsa P2_A'daki 0,58–0,59 değerleri ölçüm farkı sanılır; oysa `prodAvConf`/ETABS değerleri 0,581–0,592'dir (P2_A Bx_S34/By_S34, ACT1_A By_S34) ve neden grup-zarf kusuru.
- B2(i) fc=30 satırlarında (U1 ETABS 0,2241/0,2870 > Av,min 0,2083/0,2698) fark min Av/s birim dönüşümüyle açıklanamıyor (0,2083 ETABS ile aynı tabanda): raporun "yanlış olan yok" cümlesi Test D kapsamı (fc=40, Bx_S12) için doğru, B2(i) fc=30 için kök neden AÇIK kalır (rapor da öyle yazıyor, §Test C; iki bölümü birlikte okumak şart).

## 4. SCWB ΣMnc tarafı çıkarımı ve 10 çatı satırı

**Çıkarım gerekçesi yetersiz; "fark ΣMnc tarafındadır" yazılamaz.**
1. ΣMnb "ELLE" (φ=1, fy=420, d=h−60, dikdörtgen blok) programın kendi formülüyle aynıdır (96/96 %0,1 içinde). Bu bağımsız bir ETABS ΣMnb ölçümü değil. Ratio ETABS = ΣMnc,E/ΣMnb,E; ΣMnb,E bilinmeden ΣMnc ayrıştırılamaz.
2. ×1,2 ölçek testi ΣMnb ölçeğini doğrular (oran 0,84 ≈ 1/1,19), ama **sabit seviye farkını** ayırt etmez: ETABS ΣMnb'si ELLE'nin %1,5 üstünde olsa (ör. basınç donatısı katkısı: ELLE ihmal ediyor, ETABS dahil ediyorsa tipik %1–2) implied ΣMnc ELLE oranının sabit kalmasıyla aynı sonucu verir. Gözlenen program/ETABS +%1,05…+%2,54 ve implied ΣMnc/PROGRAM medyan 0,985 bu alternatifle de uyumlu.
3. 10 çatı satırı bu çıkarımı çürütüyor. `SCWB_separation.csv`: scaled/base ≠ 1 olan tam 10 satır, hepsi kat 4 (J014, J104, J114 ×2, J124, J204, J214 ×2, J224, J314); scaled/base 1,0322–1,0506, ETABS BC oranı ölçekleme 0,8675–0,883 (1/1,19 = 0,840 beklenir). Bu satırlar arasında **bağlayıcı birleşimler** var: J104, J124, J204, J224 (ETABS BC taban 1,206 = P'nin min oranı). Yani marjı belirleyen satırlarda ΣMnc sabit değil ya da ETABS ΣMnb ölçek davranışı ELLE'den farklı (≈ 1,134–1,150 yerine 1,19). Hangi taraf olduğu açık değil; çatıda yalnız alt kolon bulunması (ΣMnc'nin Pu'ya duyarlılığı, ETABS'in çatıda uç momentini farklı seçmesi) iki aday, hiçbiri sınanmadı.
4. Dolayısıyla marj iddiası "ETABS min 1,206, sınıra +%0,5" ETABS-DOĞRUDAN doğrudur; ona yön/neden atfı (ΣMnc'de program %0,7–3,8 yüksek, güvensiz) ÇIKARIM olarak kalır ve çatı satırlarında kanıtla çelişir.
5. Mevcut KALDI durumu değişmez (lifsiz 6/6 eşik aşımı); çatı muafiyeti kaynağı DOĞRULANAMADI (plan §12.4 A).

## 5. Yapılabilir / yasak iddialar

**Yapılabilir (etiketle):**
- "P_rep, O1-P gate_table ile 27 satırın 17'sinde birebir, geri kalanında etiket farkı; sayısal değerler aynı" (V3-REP yalnız O1-P).
- "Kapasite kesmesi: sağlanan As, Vc=0 ve fyt≈413,69 MPa alınınca ETABS Av/s, 68 kirişin tamamında 0,9995–0,9999 (G/Q/S=0)." Kök neden AÇIK etiketiyle.
- "Min Av/s'de ETABS/program farkı (fc=40: +%1,97) ABD birimli ACI ifadesinin 60 ksi'ye dönüşümü ile %0,0'ye iner."
- "Programın kiriş sargı-bölgesi Vc=0 kararı grup düzeyinde; ACI eleman bazlıdır; beş tasarımda sağlanan etriye detay sınırından dolayı ETABS gereksiniminin ≥ 1,5 katı ve elle Vc=0 gereksiniminin ≥ 1,2 katıdır" (sınırlama; kök neden net).
- "Kolon P-M ve ETABS maks D/C ≤ 0,53 (ACT1_A), kısıt aktif değil."

**Yasak:**
- "Program formülü (Av/s) doğrulandı/güvenli", "ETABS kapasite kesmesini doğruladı", "ETABS kesme dayanımı 60 ksi/413,69 MPa kullanıyor" (okunmadı), "fark ölçüm tabanından ibaret" (grup-zarf kusuru ayrı).
- "SCWB farkı ΣMnc tarafındadır", "ETABS ΣMnb ELLE ile uyuştu" (ELLE = programın kendi formülü), "program SCWB'yi ETABS'le uyuşturdu".
- "Grup Vc=0 kararı kampanya sonuçlarını/maliyetini etkilemedi" (yalnız beş tasarımda ve ezilme sınırı içinde sınandı; 863 için çevrimdışı yeniden değerlendirme gerekir).
- "≥ 1,6 kat güvenli" (yalnız ETABS'e göre; elle talebe göre 1,2).
- "Detay kuralı gerçek donatıyı temsil eder" (LongBarDia = 20, StirrupDia = 10 varsayım).
- Algoritma/yöntem üstünlüğü, "optimum", "ACI uyumlu", lifli-lifsiz karşılaştırma yargısı (plan §12.4 E listesi geçerli).

## 6. Kapanış koşulları (ONAY için)
1. Rapora §1d düzeltmesi (1,2–1,5 kat, ELLE/ETABS ayrımı) ve §4 düzeltmesi (ΣMnc çıkarımı kanıtlanmadı; çatı satırları karşıt) işlenir.
2. 863 tasarımlık çevrimdışı yeniden değerlendirme için IA onayıyla PCR yazılır (kod değişimi ayrı klasörde, donmuş sonuçlar bozulmaz).
3. ΣMnb'yi ETABS'ten bağımsız ayırmak için (OAPI sınırı) elle Mn'de basınç donatısı katkısı hesabıyla %1–2'lik fark nicel sınanır (ETABS çalıştırma gerekmez; yalnız elle hesap).
