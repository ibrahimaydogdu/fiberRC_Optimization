# Review Round Ö3 V1/V2-a: iç Critic raporu (2026-11-22)

**Okunan:** `04_Results/ex3/v2a/{V2A_REPORT,GATES_FROZEN,gate_table}.md`, `EX3_SPEC.md` §10 ve §18.2, `EX1_V3_PLAN.md` (§12.2, SetDiaphragm), `mid/stdout.txt` (TANI ve GATE satırları). ETABS çalıştırılmadı.

## Karar: KOŞULLU ONAY (V2-a statik/modal tutarlılık kabul; V1-GEO kapısı KALDI olarak kalır)

## 1. V1-GEO sorusu
**Kapı tanımını şimdi "analiz öncesi sayı" yapmak post-hoc eşik oynatmadır.** GATES_FROZEN açıkça "eşikler sonradan değiştirilmez" der ve eşik koşudan önce yazılmıştır. Kapı metni "ETABS nokta sayısı 27" idi; zamanı belirtmiyordu, ölçüm analizden sonra yapıldı, sonuç 29 çıktı. Bu bilgi görüldükten sonra tanımı 27'yi geçirecek biçimde daraltmak, sonucu bilen birinin ölçütü değiştirmesidir; niyet dürüst olsa bile (Ö1 Faz 2/3 hakem çizgimiz: kampanya sonrası kural eklenmez, post-hoc etiketlenir).

**Kanıt durumu:**
- Güçlü: analiz öncesi 27 (günlükte `TANI` satırı, 8/8 koşu), çerçeve 42, koordinat farkı 0, fazla iki nokta kat planı merkezinde ((6; 5; 3,5) ve (6; 5; 7,0)), hiçbir çerçeveye bağlı değil, statik/modal kapılar 1e-4 düzeyinde geçti.
- Zayıf: "diyafram merkezi" **çıkarım**; ETABS'ten doğrudan okunmadı (rapor da bunu söylüyor). Kat merkezi koordinatı ile kütle/geometrik merkez örtüşmesi de sayısal olarak kaydedilmemiş (plan 12 x 10 m ise geometrik merkez (6;5) tutar, ama kütle merkezi simetrik değilse kayar; rijit diyafram noktası kütle merkezinde oluşur). Yani koordinatın uyumu desteklidir, kanıtlayıcı değildir.
- Ö1 emsali: `SetDiaphragm ret=1` kök nedeni belgelendi (D1 zaten var), ama Ö1 V3 planında nokta-sayısı kapısı bulamadım (arama sonucu yok; "yok" demiyorum, yalnız bulamadım). Dolayısıyla Ö1'de eşik oynatma emsali yok; emsal olarak yalnız "davranışsal sonuç ile zararsız" kaydı var. Ö1 emsali burada kapı gevşetmeyi meşrulaştırmaz.

**Önerilen dürüst kayıt (seçenek: KALDI kalır + tarihli AÇIKLANDI notu; revizyon değil):**
1. `gate_table.md` ve rapor: V1-GEO satırları **KALDI olarak değişmeden** kalır. Raporun ana özetinde "KALDI (açıklanmış), kapı dondurulan haliyle başarısız" yazılır; "GEÇTİ" ya da "yeniden tanımla-geçti" denmez.
2. Kural dondurma kaydına tarihli not (2026-11-22, "post-hoc açıklama"): dondurulan kapı değişmedi; ek gözlemler: analiz öncesi 27, analiz sonrası 29, iki ek nokta merkezde ve bağlantısız.
3. **Yeni, ayrı** ve "post-hoc, açıklayıcı" etiketli kapı V1-GEO-b eklenir (dondurulanın yerine geçmez): "FEM'deki 27 düğümün hepsi ETABS'te aynı koordinatta bulundu (eşleme 27/27, fark 0); ETABS'e ait fazlalık nokta kümesi = tam olarak kat sayısı kadar, her biri hiçbir çerçeveye bağlı değil". Bu zaten ölçülmüş verinin yeniden ifadesidir.
4. Çıkarımı kanıta çevirmek için ucuz bir kontrol önerilir (D/C turunun ilk işi): aynı modeli diyafram ataması olmadan (veya yalnız bir katta) kurup analizden sonra nokta sayısını okumak; 27 (veya 28) dönerse "29 = diyafram merkez noktaları" ETABS-DOĞRUDAN olur. Bu sonuç yine açıklayıcı etiket taşır.
5. Makalede V1-GEO "geçti" olarak sayılmaz; ek materyalde dürüst anlatım yeterli, ana metinde yer gerektirmez.

Bu yol hem donma kuralına uyar hem de kapıyı kullanışlı kılar; ileride kapı tanımı (örn. Ö3 kampanya ve V3 için) ancak **yeni** kapı kimliğiyle ve "analiz öncesi + analiz sonrası fazla nokta bağlantısız" iki ölçüt halinde, tarihli yazılır.

## 2. V2-a sonuçlarının yeterliliği
- Kabul: 112 kapı hücresi geçti; FE1 en büyük %0,021, FE3 %0,074, FE4 %0,082, FE4st %0,090. Kimlik/yeniden üretim testi olarak yeterli; "bağımsız doğrulama" denmemesi doğru.
- **Uyarı 1 (marj):** FE4st %0,090 ve FE4 %0,082 eşiğin (%0,1) yaklaşık %10-20 altında ve G model %0,04-0,06 iken W model %0,07-0,09. Kaynağı bilinmiyor. G/W farkı çatlamış değiştirici ile ilgili görünüyor (olası ETABS iç sayısal ya da çıktı basamağı); D/C turunda çatlamış model kapılar için kritik. Bir kereden fazla tasarım üzerinde (4 tasarım) tutarlı olduğu için tesadüf değil; kök neden ya da en azından "yük deseni QP0/QP2 (kare olmayan referans?)" tanısı yapılmadan eşik yakın "geçti" güvenli sayılmaz. Gerek yoksa eşik değiştirilmez.
- **Uyarı 2:** FE4 normalizasyonu "aynı desen ve aynı tür en büyük değeri" ile; küçük bileşenlerin (taban kuralı 0,01 altı) maskelenme riski var. D/C'yi etkileyen bileşenler (kolon M2/M3, P) için ayrıca bileşen bazlı en büyük fark raporu iyi olur.
- **Uyarı 3:** Dört tasarımın üçü (mid, big, min) kare kolonlu; yönelim yalnız `ort` ile sınandı, `ort`ta FE4 farkı çok küçük (0,004-0,010 %); bu da farkın kare kolonlu/QP desenli modellerde çıkmasına ipucu veriyor (kare olmayanda küçük) ama nedeni aranmadı.
- Yazan ve uygulayan aynı ajan: GATES_FROZEN bunu belirtiyor; bağımsız onay Critic/IA'da (bu rapor).

## 3. D/C turu öncesi eksikler (kapsam sınırı doğru; liste)
1. **ETABS tasarım tercihleri:** SDC = 4 ve Sds = 0,5 varsayılan geldi; Ö3 depremsiz ama SDC 4, ACI Bölüm 18 özel detay kurallarını devreye sokabilir (kolon Mpr kesmesi, SCWB, minimum boyutlar). Açık atama (SDC, çerçeve tipi) + hangi hükümlerin çalıştığının ETABS-DOĞRUDAN okunması gerekir. "Framing type = 1" anlamı doğrulanmadı.
2. **Sway/non-sway ve δns/δs:** ETABS'te P-Δ'sız durumlar; FEM `--swayrule` eşlemesi (δs = 1 / Q ≤ 0,05 koşulu) sınanmadı. K, Cm, lu açık atanmalı (Ö1 `Design.vb` deseni). Aksi halde CD1-CD3 farkı nedeni belirsiz olur.
3. **Kombinasyonlar:** 29 kombinasyon ETABS'te tanımlı değil; desenli kiriş yükleri (QPk panel desenleri) ve rüzgâr ± yönleri; zarf karşılaştırması.
4. **Kolon donatı ataması** (`PerimeterCounts`) ve ETABS kolon eğrisi (radyal/iki eksenli, e_min = 1, Phi değerleri); CD1-CD3, B1-B2 kapı eşikleri D/C koşusundan **önce** `GATES_FROZEN`'a yazılmalı (bu turdaki gibi); beklenen eşleme "ETABS-EŞLEMELİ" etiketi.
5. **g10 (iki sıralı d) ve kiriş eksenel çekme AF** ETABS karşılıksız: V3 etiketi "UYGULAMA-BAĞIMSIZ/ETABS karşılıksız" olarak baştan beyan.
6. **J çarpanı, rijit uç yok, brüt/çatlamış** kabulleri iki tarafta aynı: makalede "ETABS ile aynı modelleme kabulü" sınırlaması; çatlamış burulma varyantı ölçülmedi.
7. V1-GEO nokta kapısı notu (bölüm 1) ve FE4 marj tanısı.

## 4. Sonuç
V2-a kimlik testi olarak KABUL; V1-GEO KALDI (açıklanmış) olarak kalır, eşik/tanım değiştirilmez, ek tarihli açıklayıcı kapı eklenir. D/C turuna geçiş IA onayı ile; kapı eşikleri D/C koşusundan önce donmuş olmalı. Pilot/kampanya yok; kural dondurma tarihi hâlâ AÇIK.
