# Seda'ya gönderilecek örnek yazı: Maliyet_Metraj.xlsx kontrolü (TASLAK; IA gönderir)

**Konu:** Maliyet_Metraj.xlsx kontrolü (makale maliyet tabloları için)

Seda merhaba,

Makaledeki maliyet tablolarının kaynağı olacak `Maliyet_Metraj.xlsx` dosyasını (`04_Results/Maliyet_Metraj.xlsx`, üretim tarihi 2026-12-01) senin kontrol etmeni istiyorum. Amaç: her maliyet satırının `Miktar × Birim fiyat` formülüyle üretildiğini, birim fiyatların ÇŞİDB 2026 (Ocak) pozlarıyla ve Yöntem Çizelge 1 ile aynı olduğunu, tablolarda boş/hatalı hücre olmadığını teyit etmek.

**Dosya yapısı (6 sayfa):** README (kapsam ve yöntem sınırı), Birim_Fiyat (girdi), Girdi_Program (program çıktısı, mavi = girdi), Metraj_Maliyet (formüller), Ozet (kontroller), Uretilemeyen (üretilemeyen satırlar, gerekçeli). Kapsam: 7 tasarım (Örnek 1 için 1, Örnek 3 için 6; ETABS V3 kümesi).

**Senden istediğim kontroller**
1. Birim_Fiyat: her fiyatı ÇŞİDB 2026 poz numarasıyla karşılaştır (beton C30/37 15.150.1006 = 3 649,35; C40/50 15.150.1008 = 3 961,85; donatı malzeme 24,2 TL/kg; donatı işçilik 15.160.1003/1004; kalıp 15.180.1002 = 873,03; çelik lif 10.300.4014 = 90 TL/kg). Poz listesi: `01_Literature/PRICES_2026.md`.
2. Metraj_Maliyet: `Tutar` sütununun her satırda `Miktar × Birim fiyat` formülü olduğunu (F sütunu; elle yazılmış hücre olmamalı) ve birim fiyatın Birim_Fiyat sayfasına bağlandığını bak.
3. Ozet: "Fark kontrolü" ve "Lif kontrolü" sütunları hepsinde TAMAM mı; "Beton başına TL/m³" ve "Çelik kg/m³" bilgi sütunları makul mü (≈ 20–23 bin TL/m³; 135–165 kg/m³).
4. Makale tablolarındaki rakamlar bu dosyayla birebir aynı mı (sonuç tabloları bu dosyadan alınmalı, elle yazılmamalı).
5. Her tabloda birim başlıkta yazılı mı (TL, kg, m³, m²); "N/A" yok mu.

**Dikkat etmeni istediğim durumlar (şüphelerim)**
- **Miktarlar geri çözülmüş, bağımsız değil.** Program koşu dosyaları C30/C40 hacmini, etriye/boyuna donatı kütlesini ve kalıp alanını ayrı yazmıyor; bu miktarlar toplam hacim, toplam kg ve TL'den cebirsel olarak geri çözülüyor. Bu yüzden "kalem toplamı = program maliyeti" uyumu bağımsız bir doğrulama DEĞİL (README'de de yazılı). Bağımsız olan tek kontrol: lif TL = lif kg × 90. Makalede kalem kalem miktar iddiası için programdan eleman bazlı metraj raporu (yeni araç, ayrı onay) gerekir. Bu sınırı tabloların altına not düşmek gerekebilir.
- **Örnek numaralaması tutarsız olabilir.** Dosyada 2B 21 elemanlı örnek "Örnek 1 (proje kodu Ö2)", 3B 116 elemanlı örnek "Örnek 3 (proje kodu Ö1)" diye geçiyor; 3B 42 elemanlı örnek ("Örnek 2", Ö3) hiç üretilmemiş (Uretilemeyen sayfası). Makaledeki Örnek 1/2/3 numaralarıyla eşleşmesini sen kontrol et.
- **Lifli karşılaştırma eksik.** Örnek 1 için lifli tasarım yok (90 TL/kg'da lif seçilmedi); Örnek 3'te lifli tasarımlar yalnız 2 tane (ATO tüm-boyut F1 ve tek-boyut F2), lifsiz karşılaştırması farklı yöntem/koşu satırlarıyla yapılıyor. Lifli/lifsiz maliyet farkı bu tabloda tek başına yorumlanamaz ("lif pahalı/ekonomik" denemez).
- **Program sürümleri karışık.** Girdi_Program'da iki farklı FemRcModel.dll var (a2b418c2: Faz 2; c1a95951: Faz 3 ve Örnek 1). Tek-boyut satırları (F2, BTO1D) post-hoc etiketli.
- **Çelik lif fiyatı ile lif verisi aynı ürün mü?** Fiyat pozu 10.300.4014 (0,90 × 60 mm), fR değerleri ise üreticiden gelen ve paylaşılamayan bir lif tipine ait. Poz geometrisinin kullanılan lifle örtüştüğünü teyit etmek gerek (yazar/üretici bilgisi sende olabilir).
- **Beton sınıfı ve fiyatı.** Dosya yalnız C30/37 ve C40/50 fiyatını içeriyor; tasarımların kullandığı sınıfların bu ikisiyle sınırlı olduğunu teyit et.
- **Tarih.** Dosya 2026-12-01 tarihli; sonraki koşular/ETABS turları dosyaya girmedi. Makale tabloları güncel koşuları kullanıyorsa dosyanın yeniden üretilmesi gerekir.
- Lif ve fR değerleri dosyada bilerek yok (gizlilik); bunları makale tablosuna kendi elinle yazma.

Bulduğun her farkı hücre adresiyle (örn. Metraj_Maliyet!F12) ve beklenen değerle yaz; dosyayı sen değiştirme, ben yeniden üreteyim.

Teşekkürler,
İbrahim
