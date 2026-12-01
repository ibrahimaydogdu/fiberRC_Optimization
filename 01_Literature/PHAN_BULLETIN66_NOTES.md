# PHAN_BULLETIN66_NOTES.md: Phan ve Van Phan (2026) ve fib Bulletin 66 / Model Code 2020 künye doğrulaması (2026-12-01)

Gizlilik: dış aramalara lif tedarikçisi, e-posta, proje bilgisi girmedi; yalnız yayınlanmış başlık/DOI/yazar adları sorgulandı.

## 1. Phan ve Van Phan (2026)
**Künye (APA 7):** Phan, H. D., & Phan, S. V. (2026). Material cost optimization in the structural design of three-dimensional reinforced concrete building frames using evolutionary algorithms. *Innovative Infrastructure Solutions, 11*(4), Article 215. https://doi.org/10.1007/s41062-026-02619-9

Not: Yazar sırası Crossref'te "Hao Dinh Phan, Sang Van Phan"; kısa atıf biçimi "Phan ve Phan (2026)" olmalı ("Phan ve Van Phan" soyadı yanlış bölünmüş: "Van" ikinci yazarın göbek adıdır). Çevrimiçi yayın 1 Nisan 2026.
**Doğrulama:** Künye DOĞRULANDI (Crossref API, `https://api.crossref.org/works/10.1007/s41062-026-02619-9`: başlık, iki yazar, dergi, cilt 11, sayı 4, makale no 215, 2026). **İçerik DOĞRULANAMADI / ERİŞİLEMEDİ:** Springer sayfası kimlik doğrulama yönlendirmesi (303) verdi; Crossref kaydında özet yok; web aramasında özet/tam metin çıkmadı. Tam metin `Papers/`'a indirilemedi (SHA-256/bayt yok). Düzey: **yalnız başlık + künye**. REFERENCES_ALL.md satır 141'deki "ETABS-OAPI + Jaya/GA" ifadesi bu kaynaktan değil, aynı yazarların önceki makalesinden (aşağıda) gelmiş olabilir; 2026 makalesi için DOĞRULANAMADI.
**Yakın önceki iş (yalnız arama özeti, KISMEN):** Phan, H. D., & Phan, S. V. (2024). Cost optimization in structural design for reinforced concrete frames using Jaya algorithm. *Journal of Science and Technology in Civil Engineering (HUCE)*. https://stce.huce.edu.vn/index.php/en/article/view/3100 . Arama özeti: 3B BA çerçeve, malzeme maliyeti minimum, ETABS Python ile bağlı, 3 katlı bina, Jaya, %33,67 maliyet azalması, lif yok (sayfa içeriği bu oturumda okunmadı; sayı ve künye çift kontrol gerekir).

**Bizim çalışmadan fark (5 cümle; başlığa ve 2024 arama özetine dayalı, tam metin okunmadan; DOĞRULANAMADI etiketli):**
1. Phan ve Phan (2026) başlığına göre 3B betonarme bina çerçevelerinde malzeme maliyetini evrimsel algoritmalarla enküçültür; başlıkta lif, SFRC veya fib MC2010 geçmez.
2. Aynı yazarların 2024 çalışması ETABS'i Python ile optimizasyon döngüsüne bağlar; 2026 makalesinin de aynı yapıyı kullandığı varsayılabilir ama doğrulanmadı.
3. Bu çalışma ise lif tipi ve dozunu ayrık tasarım değişkeni yapar, kiriş kapasitesini MC2010 ile hesaplar ve lifli/lifsiz senaryoyu aynı koşullarda kıyaslar; bu bileşenler Phan ve Phan'ın başlığında yoktur.
4. Optimizasyon döngüsü bizde kendi 3B kiriş-elemanlı FE çözücüsünde koşar ve ETABS yalnız model kurma ve seçilmiş tasarımların çapraz kontrolü için kullanılır; dolayısıyla "ETABS ile döngüde entegrasyon" bizim ayırt edici iddiamız olamaz (dış hakem M1 ile uyumlu).
5. Atıf önerisi: Phan ve Phan (2026), Girişte "3B BA çerçevelerde evrimsel algoritmalı maliyet optimizasyonu, lif içermeyen" şeklinde en fazla başlık düzeyinde anılabilir; içerik ifadeleri (algoritma, bina sayısı, tasarım yönetmeliği, tasarruf yüzdesi) tam metin okunmadan yazılmaz. Tam metne IA/üniversite aboneliği ile erişilirse Papers/'a SHA-256 ile konup bu not güncellenmelidir.

## 2. fib Bulletin 66 / Model Code 2020
**Bulgu: "Bulletin 66" Model Code 2020 değildir.** fib Bulletin 66, **Model Code 2010**'dur (final draft, 2. cilt). Model Code 2020 farklı bir yayındır.
- **fib Bulletin 66:** fib. (2012). *fib Bulletin 66: Model Code 2010 – Final draft, Volume 2*. fib. The International Federation for Structural Concrete. https://doi.org/10.35789/fib.bull.0066 (Crossref: başlık "fib Bulletin 66. Model code 2010", yayıncı fib, 2012, ISBN 9782883941069). DOĞRULANDI (Crossref). Cilt numarası (Vol. 2) Crossref başlığında yok, bilgi birikimimden; basılı kapaktan teyit edilmeli (KISMEN).
- **fib Model Code 2010 (cilt/yayın):** fib. (2013). *fib Model Code for Concrete Structures 2010*. Ernst & Sohn / Wiley. https://doi.org/10.1002/9783433604090 (Crossref: Wiley, 2013, ISBN 9783433030615). DOĞRULANDI. Bu proje için MC2010'a atıf bu Wiley künyesi (veya Bulletin 65/66) üzerinden yapılmalı; hangi yayın seçilirse metin ↔ kaynakça tek biçim.
- **Model Code 2020:** fib. (2024). *fib Model Code for Concrete Structures 2020*. fib / Ernst & Sohn. fib site listesinde "N° 2020. fib Model Code for Concrete Structures (2020)" olarak yer alır; yalnız basılı sürüm (fib sitesi arama özeti). Yayıncı: fib; yıl ve DOI bu oturumda DOĞRULANAMADI (Crossref sorgusunda MC2020 kaydı çıkmadı; "10.35789/fib.BULL.0105" bulunamadı). İlgili ancak ayrı: **fib Bulletin 105** (Fibre reinforced concrete, State-of-the-art report, Kasım 2022, 446 s., ISBN 978-2-88394-161-8; fib site listesi; DOI doğrulanamadı) — lifli betonla en ilgili fib belgesi budur.
**Öneri:** Makalede "fib Model Code 2010" (Wiley 2013 veya Bulletin 65/66) ile "fib Model Code 2020" ayrı ayrı anılmalı; "Bulletin 66 / Model Code 2020" ikilisi künye hatasıdır. Colombo vd. (2023) "MC2020" ifadesini kullanır (REFERENCES_ALL.md satır 20, 99), program MC2010 uygular.

## 3. Kanıt URL
- Crossref Phan: https://api.crossref.org/works/10.1007/s41062-026-02619-9 (Springer link: https://link.springer.com/10.1007/s41062-026-02619-9, erişilemedi)
- Crossref Bulletin 66: https://api.crossref.org/works/10.35789/fib.bull.0066
- Crossref MC2010 Wiley: https://api.crossref.org/works?query.bibliographic=fib+Model+Code+for+Concrete+Structures+2010
- fib bülten listesi: https://fib-international.org/publications/fib-bulletins.html
- Önceki Phan 2024: https://stce.huce.edu.vn/index.php/en/article/view/3100
