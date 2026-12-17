# Critic incelemesi: sinirlamalarin Sonuc bolumune tasinmasi (2026-12-14)

Kapsam: `05_Drafts/Paper1/` 04_Discussion, 05_Conclusions, 02_Methods (satir 185), 03_Results (satir 31, 77), EN ve TR; onceki surum `99_Archive/05_Drafts/Paper1/pre_limitations_move_20261214/`. `MANUSCRIPT_EN.md` ile karsilastirildi (yalniz okundu; Bolum 4.1-4.3 ve 5 ayni metin, 651 satir). Hicbir dosya degistirilmedi.

## Karar: KOSULLU ONAY

Kritik bulgu yok. Eski 4.1-4.5 icerigi (iki bilincli cikarma disinda) Sonuc'ta eksiksiz var; yasak iddiaya kayma yok; EN/TR paragraf yapisi birebir esdeger. Asagidaki orta bulgular (ozellikle 1-4) duzeltilmeden IA'ya "tamam" denmemeli.

## 1. Kayip kontrolu (EN ve TR ayri)

- Eski 4.1 (ETABS lifi icermez, Excel ikinci uygulama; V3-B3 aciklamasi: tek yerçekimi birlesimi, cevrimdisi kopya, etriye sarilma siniri; SCWB: neden ayristirilmadi, kume dondurulmasi, iddia edilmez; (iii) kolon/birlesim kesmesi; T-kesit, sehim, V3-N, kapsam disi bilesenler, lif icerigi): Sonuc 05:15-23. Dusen yok.
- Eski 4.2 (Eq. 20 sinanmadi, tek veri kumesi, diger seriler eksik, guvenlik katsayisi 1/ortalama girdi/fR karakteristik degil, Ornek 3 araligi): Sonuc 05:27. Dusen yok. Eski 4.2'nin ilk iki cumlesi bilincli cikarildi (bkz. 8).
- Eski 4.3 (global optimum yok, 10 000 FE, kosu kayitlari, post hoc kararlar (i)-(iii), lif verisi/fiyati): Sonuc 05:29-37. Dusen yok. Tablo 18 Tartisma 4.3'te kaldi.
- Eski 4.4 (kod tabani, ACI/TS 500, taslak belgeler, s_rm, 0,2h, Vc=0 grup duzeyi, sarilma bolgesinde lif 0): 05:39-41. Dusen yok.
- Eski 4.5 (Ornek 1 ve 2): 05:43-45. Dusen yok.
- Eski 4.6 ic listesi: 05:49 (genisletilmis).
- Yontem satir 185 (EN/TR): "sinirlama olarak belirtilir (Bolum 4.4)" cumlesi ve "ACI-TS 500 etkisi incelenmedi" cumlesi cikarildi; icerik 05:39'da var.
- Yeni Sonuc 05:25'teki IA paragrafi, cikarilan iki ilk cumlenin ("tam dogrulanmadi" + "girdileri birlikte veren deney bulunamadi") ilkini tam karsiliyor; ikincisini kismen (bkz. bulgu 8).

## 2. Numarali bulgular

1. [orta] `05_Conclusions_EN.md:13` / `_TR.md:13`. Giris cumlesi "sinirlamalar su dortturdur... Her biri asagida belirtilir" diyor (lifli model/tek veri, ureticiden fR, ETABS'in uretmedigi kontroller, sonradan alinan kararlar). Asagida bunlardan baska sinirlar da var (ACI-TS 500 ve taslak kod sapmasi, lif fiyati, global optimum/butce, Ornek 1-2'ye ozgu varsayimlar). Liste eksik ve "her biri" vaadi tutmuyor. Oneri: listeyi kaldir ya da "baslica sinirlamalar" de ve kod tabani, fiyat, arama sonucu, Ornek 1-2 varsayimlarini ekle.

2. [orta] Sonuc bolumunun kendi icinde tekrar. (a) "tek veri kumesi / dogrulanmadi" 05:13, 05:25, 05:27'de uc kez. (b) "fR ureticiden, karakteristik, istatistiksel dayanak belgesiz" 05:29 ve 05:41'de (ve 05:13'te). (c) "optimum iddiasi yok / yontemler siralanmaz" 05:31 ve 05:49. Oneri: 05:25 ile 05:27'yi tek paragrafta birlestir; 05:41'deki fR cumlesini 05:29'a kat; 05:49 ic liste zaten birlesimde silinecek.

3. [orta] Sinirlama metni baska bolumlerde hala duruyor (IA talimati "baska bolumlerde tekrarlanmasin"):
   - `02_Methods_EN.md:151` (TR esdegeri): "fR karakteristik, ureticiden, istatistiksel dayanak belgelenmemis, gizli" cumlesi Sonuc 05:29/05:41 ile ayni sinirlamadir. Yontem'de yalniz "fR x0,8/x0,6 duyarlilik uygulanir" kalmali.
   - `02_Methods_EN.md:224` (post hoc tek boyutlu varyant; Tablo 18 atfi) ve `03_Results_EN.md:11` ("yakinsama/optimumluk iddiasi yok"), `03_Results_EN.md:67` ("10 000 FE ust sinir, yakinsama noktasi degil"): Sonuc 05:31 ve 05:33 ile ayni. Bulgular'daki kisim istatistik okuma kilavuzu sayilabilir, ama IA'nin kurali sert yorumlanirsa buradan da cikar; karar IA'da.
   - `03_Results_EN.md:31` ve `:77` ("tek veri kumesiyle karsilastirildi", "yalniz belirli tohumlar") "Gates" satirlari; yer tutucu notlari olduklari icin gecici, ancak sinirlama olgusunu tasiyorlar. Birlesimde yer tutucu ile birlikte silinecekse sorun yok.
   - `04_Discussion` Tablo 18 "Sonuc" sutunu ("the set is a selected set", "PD-box arm reported as a control arm", "campaign not run") sinirlama niteligi tasiyor. Tablo kayit olarak kalabilir ama Sonuc'ta bir cumleyle (Tablo 18'e atifla) ozetlenmeli; 05:33 (i)-(iii) tabloyu tam kapsamiyor (ETABS yeniden analiz kumesi secimi 05:19'da var, Ornek 2 on kayit donmamasi hicbir Sonuc paragrafinda yok). Bkz. bulgu 9.
   - `06_DataAvailability_EN.md:7` gizlilik beyani veri beyani olarak makul; muaf tutulabilir.

4. [orta] Bolum 5 yapisi. Basligin altinda alt baslik yok: once uc-dort [RESULT PENDING] sonuc cumlesi, sonra 05:13'ten itibaren ~15 uzun paragraf sinirlama, sonra gelecek calisma. Etiketler satir icinde ("Beam capacity-shear demand.") ve alt baslik yok. Oneri: "5.1 Conclusions" / "5.2 Limitations" (veya yalniz "Limitations" ara baslik) ve 05:13 gecis cumlesi. AGENTS/SYSTEM_RULES bir alt baslik yasagi koymuyor; sema 2'de "Sonuc (cikarim + gelecek oneriler)" tek blok; IA bunu degistirmek isteyebilir, sorulmali. Birlesimde ek yazar karari: bolum "Conclusions" mi "Conclusions and limitations" mi.

5. [orta] `03_Results_EN.md:100` / `_TR.md:100`: "failed gate entries ... are explained in Section 4.1". 4.1 artik aciklamayi Bolum 5'e birakiyor (04:15). Oneri: "Sections 4.1 and 5" / "Bolum 4.1 ve 5".

6. [kucuk-orta] `05_Conclusions_EN.md:25` ve `_TR.md:25` sonundaki "[IA decision 2026-12-15 ...]" notu: tarih bugunun (2026-12-14) ve dosya zamaninin ilerisinde; tarih yazim hatasi olabilir. Not bracket icinde oldugu icin birlesimde silinmeli; assemble.py'nin bu satirin sonundaki satir-ici bracket'i sildigini dogrula (yalniz paragraf-basi bracket'lari siliyorsa not metinde kalir ve yazar-onayi eksikligi okura gorunur). Ayrica "ST teyidi istendi, yanit gelmedi" bilgisi HANDOFF'ta tutulmali, makale metninde degil.

7. [kucuk] Baglam kaybi (cumle kopyalaniyor ama baglayicisi eski bolumde kaldi):
   - `05_Conclusions_EN.md:19` "The cause of the offset" ve TR "Farkin nedeni": "offset/fark" artik Sonuc'ta tanimli degil (Tartisma 4.1(ii)'de var, uzakta). Oneri: "the cause of the difference between the program and ETABS ratios".
   - `05:23` "gate V3-N" hicbir yerde tanimli degil (eski metinde de yoktu). Oneri: "(gate V3-N tests this effect)" -> kisa tanim ya da kaldir.
   - `04_Discussion_EN.md:19` "the model errs on the conservative side (it underestimates the measured moment)": tek seri, 8 kiris; sinirlama artik yalnizca Bolum 5'te. Oneri: "in this series" ekle ve "(single series; Section 5)" atfi ver. Yasak iddia degil ama "dogrulandi"ya komsu bir okuma riski var.
   - `02_Methods_EN.md:185`: ACI-TS 500 sapmasi artik Yontem'de isaretsiz. Oneri: "(see Section 5)" atfi, yoksa yontem sapmayi sessizce gecmis gorunur.
   - "Example 1" (21 elemanli, ort. cumle: sehim) ile "Example 3" (116 eleman) paragraflarinin sirasi (Ornek 3 once, sonra 1, sonra 2) numaralamaya aykiri degil ama okuma sirasi kopuk; kucuk.
   - Denklem/atif dogrulugu: Denk. 20 (l_cs) dogru (Yontem satir 151); "Table 18 (Section 4.3)" dogru; Sonuc 05:37 ile Tartisma 04:23 cift atif (ikisi de ayni cumleyi kuruyor; biri yeterli). Tartisma Tablo 18 satir 3 "(see below)": bir sonraki satira gonderiyor, tutarli.

8. [orta] Cikarilan iki cumlenin yeterliligi. IA paragrafi (05:25) "model tabanli, tek seri, C30-C40 hedef araliginda ayni beton icin fR+silindir birlikte rapor eden deney yok, deneysel teyit onerilir" diyor; "ilk cumle" (dogrulanmadi) tam karsilaniyor. "Girdileri birlikte veren deney bulunamadi" cumlesinin ayrintisi (fc, fR, donati/akma, etkin yukseklik, geometri, olculen moment) yalniz 05:27'de ("diger seriler... silindir, etkin yukseklik, artik dayanim birlikte") dolayli duruyor ve Conforti serisinin kendi sinirlari hicbir yerde yok. S2 raporuna gore (`04_Results/s2_conforti/REPORT.md` kapsam satiri): tek lif (25/35 kg/m3), h = 250 mm, fc kup x 0,83 donusumuyle (silindir olculmemis), d tek yayimlanmis deger, kiris basina fc/fy yok, bagimsiz lif durumu 2. 05:25 "silindir basinc dayanimi... rapor edilmemis" derken Conforti'nin kendisi icin ayni eksigi (fc donusturulmus) soylemiyor; hakem bunu soracaktir. Oneri: 05:27'ye bir cumle: "In the Conforti series the cylinder strength is derived from cube tests, a single effective depth is published and the fibre content is 25 and 35 kg/m3 at h = 250 mm." (Dogrulamasi Developer/Results'tadir; ben sayilari kaynaktan dogrulamadim.) Ayrica "hedef aralik (C30-C40)" ibaresi Conforti'nin beton sinifiyla karsilastirilmadan okuru yanlis yonlendirebilir; Conforti sinifini yaz veya ibareyi sil. Sonuc: iki cumlenin yerini IA paragrafi buyuk olcude tutuyor, bu ek cumleyle yeterli olur.

9. [kucuk] Eksik olabilecek tek madde (dusmedi, ama Sonuc'ta hic yok): Tablo 18 son satiri "Campaign rules of Example 2 not frozen/not run" ve "rule for designs re-analysed in ETABS: selected set" yalniz tabloda. 05:19 ikincisini kismen veriyor; Ornek 2 kampanya yer tutucusu 05:5 ve 05:45'te var. Kayip yok, ama Tablo 18 satirlarini Sonuc'ta atifla ozetlemek tutarliligi guclendirir (bulgu 3 ile birlikte).

## 3. Yasak iddia taramasi

Tartisma (04): yalniz sonuc (kapi gecilmedi, ACT1 optimum denmiyor, Conforti R degerleri, Tablo 18). "program dogrulandi", "ACI uyumlu", "optimum ETABS ile dogrulandi", "lif pahali/ekonomik", "lifli >= lifsiz", "S2 kapandi", "yontem X ustundur", "10 000 FE yeterli" yok. Conforti R sayilari (1,028/1,051/1,075) dogrulama dili tasimiyor; "pre-set band exceeded" durust. Tek dikkat noktasi bulgu 7 ("errs on the conservative side").
Sonuc (05) sinirlama paragraflari yasak iddialara dokunmuyor; tersine 05:49 listesi dogru. 05:29 "no general statement is made on whether fibres are economical" ve 05:31 uygun. 05:25 "fibre-related cost differences should be read as model-based" uygun.

## 4. Bicim (AGENTS.md / SYSTEM_RULES)

- Anti-AI kara listesi: ihlal yok. Yol haritasi cumlesi yok; 04:15 "explanations ... given in Section 5" yol haritasi degil, atif.
- Birimler: yeni paragraflarda tutarli (TL/kg, kg/m3, FE, MPa); 05:39'daki "60 kg/m3" ve "20-40 kg/m3" dogru.
- Cumle uzunlugu: 05:25-27 ve 05:39-45 uzun paragraflar; tek tek cumleler ~30 kelimeyi gecmiyor (05:23 ikinci/ucuncu cumle sinirda). Ortalama kabul.
- Koseli parantez notlari: 04:3 ve 05:3 "Remove at assembly" isaretli; 05:25 satir-ici not ve 05:47 "[✱ IA/ST: ...]" ve 05:49 "[Internal list, remove at assembly.]" isaretli ama 05:25'teki satir-ici nota "remove" etiketi yok (bulgu 6).
- APA atif: Conforti et al. (2013), Duysak et al. (2023), Negrin and Chagoyen (2022), fib 2012b: metin ici bicim dogru; kaynakca eslesmesi bu incelemenin kapsami disinda (kaynakca dosyasina bakilmadi).
- EN/TR: Tartisma 37/37, Sonuc 49/49 satir; paragraf ve tablo yapisi (| sayisi) ayni; TR 05:13 virgullu uzun cumle ("Calismanin sinirlamalari, ..., kararlardir") okunurlugu zayif ama esdeger.

## 5. Sonuc bolumunun birlesimle tutarliligi

`MANUSCRIPT_EN.md` (651 satir): 4.1 (456), 4.2 (468), 4.3 (472), Bolum 5 (491-537) ayni metin; "Further limitations of Example 3" ve "all limitations are stated once" birer kez; Yontem 264, Bulgular 379/425/448 atiflari "Section 5"/"Section 4.1" olarak yeni dosyalarla ayni. MANUSCRIPT dosyalari kaynak dosyalardan 15 sn sonra uretilmis. Beklenen tek sorun: Bulgular 448 (bulgu 5).
