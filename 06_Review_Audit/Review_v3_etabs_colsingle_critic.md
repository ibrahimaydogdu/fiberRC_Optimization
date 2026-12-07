# Critic incelemesi: V3 ETABS tek-kolon turu (71 vaka listesi, 69 geçerli)

Tarih 2026-12-07. Salt-okur inceleme. Girdiler: `handcalc/V3_HANDCALC_REPORT.md` (§4, §6), `etabs_single_column_cases.csv` (SHA-256 fd75cb1d…29 log ile eşleşiyor), `colsingle/full/*`, `colsingle/smoke/*`, `tools/v3_etabs_classify.py`, `EtabsColSingle/Program.vb`. Elle/ayrı betikle yeniden hesap yapıldı (aşağıda).

## Bulgular (önem sırasıyla)

### B1 (YÜKSEK) ETABS bu turda kısa kolonda da δns uyguluyor; rapordaki "δns ihmal / δns = 1" varsayımı yanlış
- Rapor §5, §6 ("tur δns'yi sınamaz; lu = 1 m kısa kolon") ve `Program.vb` satır 12–14 ("delta_ns=1: kısa kolon") δns = 1 varsayar. Sözü verilen doğrulama (tasarım bilgi tablosu) **yapılamadı**: "Concrete Column Design Information" ve "Summary" tabloları 140 kez "okunamadi/bos" (console_colsingle.txt). Overwrite tablosunda CmMajor/Minor = 0, DnsMajor/Minor = 0 (= program belirler), yani ETABS kendi δns'sini hesaplıyor.
- Kanıt PMM tablosundaki kuvvetlerde (girilen M3'e karşı):
  - Vaka 4 (P 368,7): 46,221 → 46,5096 (×1,0062). Vaka 5 (P 921,7): 47,635 → 48,3857 (×1,0158). Vaka 8 (P 92,2): 59,266 → 59,3581 (×1,0016). Büyütme P ile doğrusal.
  - Bağımsız kontrol: C1 (300×300, fc 40) için Ec = 4700√40, EIeff = 0,4·Ec·Ig, Pc = π²EIeff/lu² ≈ 79 200 kN; δns = 1/(1 − P/(0,75 Pc)) → P = 921,7'de 1,0158; P = 1474,7'de 1,0255 (vaka 12 PMM 41,1444 / girilen 40,123 = 1,0255). Vaka 68 (fc 30, N=6): hesap 1,0252, PMM 35,7637/34,885 = 1,0252. Dört hane uyum: ETABS ACI 6.6.4.4.4 (βdns = 0, Cm ≥ 1) uyguluyor, ≈ %0,2–2,6 talep büyütmesi.
  - e_min de aynı kanıtla netleşti: T1'de ETABS PMM momenti ÷ δns ÷ P = 24,24 mm (vaka 1: 22,6945/1,0158/921,716) = programın 15,24 + 0,03h değeri. e_min tabanı programla birebir; "ETABS e_min'i farklı uyguluyor" aday açıklaması (c) T1'de ETABS/program farkı için e_min tabanı yönünden dışlanır (eşzamanlı ikinci eksen ekleme ise doğrulandı).
- Sonuç: ETABS/PROGRAM ve ETABS/YÜZEY oranlarının içinde bir δns bileşeni var (program ve el yüzeyi δ = 1). Bu, ön kaydın aday (f)'si ("tek eleman δns/e_min") kapsamındadır; yeni aday değil. Ama ön kayıt "δ = 1 doğrulanacak" diyordu ve doğrulama başarısız; tersi gözlendi. Bu açıkça yazılmalı; §5/§6 cümlesi ve `Program.vb` yorumu düzeltilmeli (kod değişikliği gerekmez, yorum/rapor).
- Sınıflandırmaya etkisi: P = 0 tek eksenli vakalarda δns = 1 ve e_min yok; "üç yöntem örtüşür" (5 vaka) yalnız bu rejimde çıkıyor (ETABS/yüzey 1,002–1,012). P > 0'da ETABS/yüzey 1,01–1,04'e çıkıyor; bunun ne kadarının δns olduğu ölçülebilir (bkz. Öneri 1). "ETABS yüzeyi yüzeyden farklı" (aday a) ile δns şu an ayrıştırılamaz; ikisini ayırmak için kapasiteyi ETABS'in kendi (büyütülmüş) PMM kuvvetlerinde karşılaştırmak gerekir.

### B2 (ORTA) Sınıflandırma betiği ön kayıt eşiğini 1 % yerine 0,8 % ile uyguluyor ve bunu belirtmiyor
- `v3_etabs_classify.py` satır 15: `abs(r-1)<=0.008` → "≤1"; ön kayıt "≤ %1"; "sınırda" aralığı (0,8; 1,2). Ön kayıt kendi içinde örtüşüyor (0,8–1,0 hem "≤%1" hem "sınırda"); betik muhafazakâr okumayı seçti ama bunu md/py içinde yazmıyor.
- Yeniden sınıflandırma (ayrı betik, vaka 68 dahil 70 satır; 68 `ayrıştırılamadı` çıkıyor, onu düşünce betikle birebir): betik eşiği (0,008): 3-yöntem 5, ETABS≈program 4, sınırda 10, ayrıştırılamadı 50, ETABS≈yüzey 0 (betik raporuyla aynı). Harfi harfine ≤ %1: 3-yöntem 7, ETABS≈program 5, **ETABS≈yüzey; program farklı 1 (vaka 15, T4: E/Y 1,0091, E/P 0,972)**, sınırda 6, ayrıştırılamadı 50. Yani eşik okuması 69 vakanın 6'sının etiketini değiştiriyor; ana bulguyu değiştirmiyor.
- Pratik sonuç: "ETABS ≈ yüzey; program muhafazakâr" durumu betikte **0 vaka**; ön kayıt bu durumu tanım gereği var diye öngörmüştü ve literal eşikte 1 vaka (15) bu etikete düşer. Rapor bunu "0" diye yazarsa eşik seçimine bağımlı olduğu söylenmeli; iki eşikli tablo (0,8 ve 1,0) verilmeli.
- Kod notları: `ap`, `asf`, `E_D` kullanılmıyor; EL-TANIM oranı md özetinde yok (ön kayıt üç ETABS/X'i rapor ister; csv'de var). Etiket `'ETABS~yuzey; program farkli'` yalnız `ss=='<=1'` iken atanıyor; `sp=='sinir'` iken de aynı etiket çıkardı (program "farklı" değil "sınırda"). Bu yol bu veride boş, ama mantık hatası. "ayrıştırılamadı" ile "sınırda" ayrımı: kodun sırası (sinir dahilse "sınırda", yoksa "ayrıştırılamadı") ön kayda uygun; ±%0,2 belirsizlik betikte ayrıca modellenmedi (R biçimi tam hassasiyetli olduğundan ETABS tarafı için gereksiz; belirsizlik yüzey D/C'sindedir, ≈ %0,1–0,5, ve eşik kararlarında 1,0 ± birkaç binde olan vakalar: 3, 15, 33, 1, 2, 16 sınırda okunmalı).

### B3 (ORTA) Program/ETABS işareti T1, T4, T9 ve P = 0 tek eksenli vakalarda "program ETABS'ten düşük"; "program muhafazakâr" yasağı bu veriyle de destekleniyor
- ETABS/PROGRAM > 1 olan 19/69 vaka: T1 (8/8: 1,010–1,026), P = 0 tek eksenli T2 (7/7: 1,002–1,012), T9 (4/6: 1,008–1,014). ETABS/PROGRAM < 1: T3b (0,626–0,929), T3, T8, T2 (P > 0), T6.
- En büyük ETABS/PROGRAM sapması T3b P = 0: 0,626 (vaka 31), 0,657 (13), 0,724 (50), 0,823 (69). Bu doğrusal toplamın çapraz eğilmede ETABS'e göre de aşırı muhafazakâr olduğunu gösterir, ama tek yönlü değildir: T1'de program ETABS'in altında.
- T1 için ayrıştırılmış nedenler: ETABS/PROGRAM = 1,010–1,014 (N = 4 kareye yakın, N=6) ve 1,024–1,026 (C3, 300×250). Programın kendi köşe kesikliği (+%0,93, rapor §2) ve ETABS δns (≤%1,6) birlikte okunabilir; ayrıştırılmadı, "hipotez" etiketi gerekli.

### B4 (ORTA) PMM tablosu ↔ R biçimi farkı raporlanmadı
- Ön kayıt §6 bunu ister. Betik/md yok. Ben hesapladım: 69 vakanın tamamında |R − PMM(3 hane)| ≤ 0,0005 (yani yalnız 3 haneye yuvarlama); sistematik fark yok. Bu cümle rapora girmeli. Ayrıca PMM tablosu Top/Bottom'da minör moment işareti değişebiliyor (vaka 68, 20, 26…): geçerli vakalarda da var; anormal değil.
- Kuvvet geri okuması: 69 vakada uç kuvvetler girdiyle birebir (maks fark 0,0000; kendi hesabımla doğrulandı).

### B5 (DÜŞÜK-ORTA) Vaka 68 ve 71 dışlaması
- **71:** `ObjectDisposedException … 'mdiMainForm'` (SetOverwrite, Program.vb satır 155), ETABS çökmesi/kapanması, sonuç değil altyapı hatası; kuvvet girişi yapılmış, tasarım hiç çalışmamış. Dışlama doğru; sonuç yok.
- **68:** `ETABS ERROR ret=1 in RunAnalysis`, FEM-KUVVET satırı yok (geri okuma boş), bu yüzden protokol gereği (kuvvet girdiyle birebir doğrulanamadı) geçersiz saymak **doğru**. Ancak dolaylı kanıt, değerin büyük olasılıkla doğru olduğunu gösteriyor: PMM tablosundaki P = 1264,064, MMajor = 35,7637 (= 34,885 × δns 1,0252), MMinor = 31,4127 (= P·24,24 mm·δns); ETABS/yüzey 1,020 (T8 aralığı 1,017–1,037), ETABS/PROGRAM 0,918 (T8: 0,888–0,925). "Güvenilmez" yerine "doğrulanamadı; PMM kuvvetleri beklenenle uyumlu" yazın. Değeri yine de tablolara katmayın.
- 68 ve 71 yalnız `mid` C3 (N = 6) vakaları; T8 n = 7 ve T4 n = 3 olarak kalır, N = 6'nın T4 sütunu sıfır. Sonuçlar bu iki alt kümede ince kanıta dayanıyor.

### B6 (DÜŞÜK) Ön kayıt uyumu ve sonradan eklenen açıklamalar
- Ön kaydın aday listesi (a–f) dışında etiketli yeni "açıklama" md çıktısında yok (classify.md yalnız betimsel). Bu inceleme iki sonradan bilgi ekliyor (δns ölçümü, e_min tabanı eşleşmesi): bunlar aday listesindeki (f) ve (c) için **ölçüm**dür, yeni aday değil; ama "ölçülmüş" ile "hipotez" ayrımı korunmalı: δns büyütmesi ölçüldü (PMM kuvvetleri), D/C'ye katkısı henüz hesaplanmadı.
- Alt küme raporlaması (tür ve rol, min/medyan/maks, p yok) ön kayda uygun. Rol "emin-baskin" (12) ve "emin-yan" (46) etiketleri ETABS δns'yi içermiyor; yalnız program-e_min'e göre.

### B7 (DÜŞÜK) Akıl yürütme notları
- ETABS/yüzey her vakada ≥ 1,002 (1,002–1,049), ETABS/yüzey ≥ 1 olması ETABS'in yüzeyden "az kapasiteli ya da çok talepli" okuması demektir; δns bileşeni (≤ %2,6 moment) ve yüzey örneklemesi (72 açı) bu farkı kısmen veya tamamen açıklayabilir. "ETABS hep yüzeyin %0–5 üstünde" cümlesi betimsel olarak doğru; "ETABS yüzeyi muhafazakâr" demek ayrıştırma yapılmadan gerekçesizdir.

## Elle yeniden hesaplanan 5 vaka (CSV girdileri; betik çıktısıyla kıyas)
| Vaka | ETABS (R) | Program | Yüzey | E/P | E/Y | classify.csv | uyum |
|---|---|---|---|---|---|---|---|
| 13 (T3b P=0) | 0,45983 | 0,7000 | 0,4383 | 0,657 | 1,049 | aynı | evet |
| 22 (T2a) | 0,6695 | 0,7462 | 0,6495 | 0,897 | 1,031 | aynı | evet |
| 34 (T1, C3) | 0,5166 | 0,5046 | 0,5000 | 1,024 | 1,033 | aynı | evet |
| 52 (T4) | 0,3095 | 0,3099 | 0,3000 | 0,999 | 1,032 | ETABS≈program | evet |
| 66 (T9) | 1,0265 | 1,0308 | 1,0101 | 0,996 | 1,016 | ETABS≈program | evet |
Ek bağımsız kontroller: 69 vakanın tamamında kuvvet geri okuma farkı 0; PMM ↔ R farkı ≤ 0,0005; δns/e_min kontrolü (B1) vakalar 1, 4, 5, 8, 12, 68'de yapıldı. Sınıf etiketleri bu 5 vakada ön kayıt kuralının (0,8 eşikli okuma) çıktısıyla örtüşüyor.

## Yasaklar ve yapılabilir cümleler
**Yasak (ön kayıt + bu inceleme):** "program doğrulandı"; "ETABS ≈ fiber yüzey" (genel); "program ETABS'ten muhafazakâr" (T1, T4, T9, P = 0'da program ETABS'in altında); "1,26'nın nedeni kapasite tarafıdır"; "ETABS tek-kolon turu δns'den arındırılmıştır"; "ETABS yüzeyi fiber yüzeyden X % farklıdır" (δns ayrıştırılmadan); 68/71'i tablolarda kullanma.
**Yapılabilir:**
1. "Bu tek-kolon turunda (69/71 geçerli; 4 kesit, N = 4 ve 6, lu = 1 m) uç kuvvetler ETABS'ten girdiyle birebir geri okundu."
2. "P = 0 tek eksenli yüklemelerde (7 vaka; δns ve e_min yok) ETABS, program ve el fiber yüzeyi 0,2–1,2 % içinde örtüşür (ETABS/yüzey 1,002–1,012)." (en temiz sonuç; N = 4 ve 6, üç kesit)
3. "ETABS bu modelde kısa kolonda da ACI δns büyütmesi uyguluyor (δns = 1,002–1,026, ölçüldü); program ColCap δ = 1 kullanır; ETABS/program karşılaştırması bu bileşeni içerir."
4. "ETABS e_min'i programla aynı taban değerle (15,24 + 0,03h mm) uyguluyor ve ikinci eksene eşzamanlı ekliyor (ölçüldü)."
5. "Çift eksenli 1:1 yüklemede (P = 0; 4 vaka) programın doğrusal toplam D/C'si ETABS'ten 18–37 % yüksektir (ETABS/program 0,63–0,82)." (tanım-bağlı, bu kesitlerde)
6. "T1/T4/T9 vakalarında program, ETABS'in 0–2,6 % altında (T1/T9) ya da %0–3 üstünde (T4) kalıyor; sürüm δns içerir."
7. "ETABS/yüzey oranı 69 vakada 1,002–1,049; nedenler (δns, ETABS yüzeyi, bar konumu) ayrıştırılmadı."

## Koşullar ve öneriler
1. **Rapor §5/§6 ve Program.vb yorumunu düzeltin**: δns = 1 doğrulaması başarısız; ETABS δns uygular (B1). Raporlanacak: δns değerleri (PMM kuvvetlerinden) ve ETABS/program tablosunun δns içerdiği.
2. **Öneri (hesap, ETABS gerekmez):** ETABS'in kendi PMM kuvvetlerinde (Top satırı P, MMajor, MMinor) program (ColCap) ve el yüzey D/C'sini yeniden hesaplayıp ETABS D/C ile oranlayın (V2f yöntemi). Bu, δns ve e_min bileşenini talep tarafından çıkarır; kapasite tarafı farkını (aday a, b, d, e) ayrıştırır. Sonuç raporda "ölçüm" olarak, ön kaydın (f) çözümlemesi diye etiketlenir.
3. Betik: eşiği (0,8 ve 1,0) iki sütunla verin, EL-TANIM oranını md'ye ekleyin, kullanılmayan değişkenleri/etiket yolunu temizleyin, 3-ondalıklı PMM ile R farkını tabloya yazın.
4. 68/71: **yeniden koşu şart değil** (açıklayıcı/ek materyal düzeyinde 69 vaka yeterli ve dürüst biçimde "n = 69" ile raporlanabilir); ama (i) 68 ve 71 listede açıkça "geçersiz, yeniden koşu bekliyor" yazılmalı, (ii) ana metne herhangi bir N = 6 T4/T8 cümlesi girecekse yeniden koşu yapılmalı. Bat hazır olduğundan yeniden koşu ucuzdur; tercih edilir.
5. SUPPLEMENTARY_INDEX'e yalnız bu çerçevede girilsin: ana metne giriş kapıları (V3, IA onayı) değişmez.

## Sonuç
Sınıflandırma kuralı özünde ön kayda uyuyor (eşik okuması 0,8 vs 1,0 belirtilmeli), 5 vaka elle doğrulandı, 68/71 dışlaması doğru. Ana sorun: δns varsayımı ölçümle çürütüldü ve rapor bunu henüz yansıtmıyor; "P = 0 örtüşme" dışındaki hiçbir ETABS/yüzey ya da ETABS/program farkı kapasite tarafına atfedilemez.

KARAR: KOŞULLU ONAY
