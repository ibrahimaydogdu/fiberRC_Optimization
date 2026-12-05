# Critic raporu: Ö3 (makalede Örnek 2, 3B 42 eleman) V3 hold-out ETABS kapı tablosu

Tarih: 2026-12-05. Rol: Critic Agent (salt-okunur; dosya değiştirilmedi, git yazılmadı, ETABS/kampanya başlatılmadı; tek yeni dosya bu rapor). Kendi yeniden hesaplamalarım scratchpad betikleriyle yapıldı (projeye yazılmadı).

**KARAR: KOŞULLU ONAY.** Kapı tablosu GATES_V5 kurallarına uygun ve ham ETABS çıktılarıyla tutarlı okunmuş; ancak (a) makaleye yalnız betimsel ve sınırlı cümleler girebilir (§5), (b) aşağıdaki 6 koşul yerine gelmeden "bulgular" bölümüne alınamaz (§6), (c) IA onayı (AGENTS kural 10) ayrı kapıdır.

Kanıt notasyonu: `T:n` = `04_Results/ex3/v3_plan/gate/V5_GATE_TABLE.md` satır n; `E:` = `04_Results/ex3/v3_plan/etabs/<tag>/`; `G5` = `04_Results/ex3/v2e/GATES_V5.md`; `S` = `03_Code_Execution/tools/v5_gate_table_v2.py`.

---

## 1. Kapı tablosu GATES_V5'e göre doğru okunmuş mu?

**Genel: EVET (kural uygulaması doğru), ETİKETLEME'de 4 kusur var.**

Doğrulananlar:
- Betik/kapı/ikili bütünlüğü: 10 koşunun hepsinde `stdout.txt` başlığı aynı GATES SHA (`c7ee72df…d258`, 8294 bayt), aynı `EtabsEx3Dg.exe` SHA (`c5e651cc…1757`, bat `EXPECT_EXE` ile aynı), ETABS.exe 22.6.0.4035, `Ex3Model.dll` `8ddbb862…` (T1; G5 §11'de beyanlı). `S` SHA `2c8181a4…7362` = G5 §10 kaydı (sha256 ile yeniden ölçtüm, eşit). `gate/SHA256SUMS.txt` 12/12 dosya eşleşiyor.
- Hücre bütünlüğü: her tasarımda P00 = 15 satır, P75 = 14 satır (5 tasarımda aynı); beklenen B/P00 KESME-B ve A/P00 CD3-A hücreleri 5/5 tasarımda mevcut (T:15,19; 44,48; 73,77; 102,106; 131,135). Eksik girdiyle sessiz atlanma yok (bkz. §4: betik V3 için uyarı vermez ama burada girdiler eksiksiz).
- **BOŞ-GEÇİŞ'ler "GEÇTİ" sayılmamış (doğru):**
  - KESME-B: V3-1..4 dolu 4 < 6 → BOŞ-GEÇİŞ (T:15, 44, 73, 102); V3-5 dolu 6 → GEÇTİ (T:131). Dolu elemanları yeniden saydım: V3-1/3/5'te Av,min üstü eleman E21,E22,E27,E28 (V3-5'te ayrıca E33,E34); sayı tabloyla aynı. Eşik `THR['KESME_MIN_DOLU_ELEMAN']=6` betikte "n1–n9'dan türetildi, post-hoc kalibre" etiketli (S:26); V3-5 eşiğe tam eşitlikle (6) geçiyor; bu bir kararlılık kanıtı değildir.
  - T-ENV: 5/5 tasarımda ve G+W'de 0/24 → BOŞ-GEÇİŞ (T:16-17 vd.). Yeniden hesap: ETABS burulma > 0 ve FEM `prog_t_req > 0` eleman sayısı her tasarımda 0. T-AL/T-AT/T-DUY satırları hiç üretilmemiş (betik yalnız "her ikisi dolu" ise T-AL üretir; S:227-230) → bunlar "ÖLÇÜLEMEDİ (boş)" olarak yazılmalı, tabloda yok.
  - CD1: 5/5 BOŞ-GEÇİŞ (T:21, 23, 50, 52 vd.). Neden: ETABS kolon D/C en çok G 0,6416/0,6043/0,5994/0,5627/0,6294 ve W 0,7630/0,7520/0,6957/0,6811/0,7805 (T:21-23 …137-139); dolu eşiği 0,97 (S:27). Yani kolonlar hiçbir tasarımda sınırın yakınında değil; CD1 "güvensiz yön" sınaması yüksek kullanım rejiminde yapılmamıştır.
- **V3-5 CD3 A/P00 KALDI (üst bant): karar ağacının doğru dalı uygulanmış.** Kritik satır program/ETABS 1,159 > 1,10 (T:135); yeniden hesap: G10..G04/E10 kritik satır ETABS 0,6294, program 0,7297, oran 1,1594; 300/300 satırda program > ETABS; >1,15 satır 66; en yüksek satır 1,1636. G5 karar ağacı satır "A/P00 kolon CD3 üst bant (>1,10) → BİLGİ + muhafazakâr yön, program değişmez, sınırlama bölümüne" (T:179). DURDUR dalı (B/P00 KALDI veya CD1 KALDI) tetiklenmiyor; B/P00 hücreleri (B1, B1b, KESME-B, T-ENV) KALDI değil.
- P75 hücreleri BİLGİ: G5 §karar hücreleri (T:172) "P75 tüm hücreler BİLGİ (zorunlu eşlik)". Tablodaki P75 satırları bu çerçevede okunmuş.

Etiketleme kusurları (sayıları değil, okunuşu etkiler; düzeltilmeli):
- **K1.** P75 B1 alt ve B1b satırları ham `KALDI` yazıyor (T:25, 28, 54, 57, 83, 86, 112, 115, 141, 144) oysa P75 KESME satırları `BİLGİ(...)` ön ekli (T:30-31). Karar hücresi olmayan satırın "KALDI" görünmesi, mekanik okuyucuda DURDUR dalını tetikler. `BİLGİ(KALDI)` yazılmalı.
- **K2.** V3-5 CD3 "B (ETABS-hizalı…)" satırı `KALDI` (T:136) ve A satırının kopyası ("A ile aynı"). G5 §karar hücreleri CD3 B=A tekrarını BİLGİ sayar. B/P00 sütunu "kimlik" sütunu olduğundan "B/P00 KALDI" görüntüsü yanıltıcı; durum `BİLGİ(KALDI; A ile aynı)` olmalı. Aynı satır GEÇTİ olanlarda da çift sayım izlenimi veriyor (5 tasarımda 5 ek "GEÇTİ").
- **K3.** KESME A satırı `BİLGİ(KALDI)`, "band dışı 4/6" (T:14, 43, 72, 101, 130): beklenen (Vu(d) < Vu uç) olduğundan KALDI sözcüğü yanlış izlenim verir; "BİLGİ (beklenen < 1)" yeterli.
- **K4.** Başlık "Ö3 V3a: … TASLAK, DONDURULMADI … (GATES_V5 TASLAK; koşu)" (T:1,3) V3 hold-out tablosuna eski V3a taslak adıyla çıkıyor; GATES_V5 artık dondurma sürümü. Başlık "V3 hold-out, GATES_V5 (SHA …)" olmalı; boş "Kuru koşu çapraz kontrolü" bölümü (T:155) silinmeli veya "yok" yazılmalı.

**CD3 kapısının ayırt ediciliği zayıf (önemli):** V3-4 GEÇTİ (kritik satır 1,070) iken tek satır değil dağılım bakıldığında en kötü durum V3-4'te (maks 1,260; >1,15 satır 112/241, T:106); V3-5 KALDI iken maks 1,164 (T:135). Kapı yalnız "ETABS D/C'si en yüksek tek satır"a bakıyor; bu satır sınırdan uzak (0,56–0,63). GEÇTİ/KALDI ayrımı bu nedenle V3-4 ile V3-5'i anlamlı ayırmıyor. Makalede kritik satır oranı değil **dağılım** (min/medyan/maks, işaret sayıları) verilmeli; "4/5 tasarımda CD3 geçti" cümlesi YASAK.

"(nedeni AÇIK)" notu: N2 teşhisi (`n2_plan/diag_cd3/…`, HANDOFF satır 507) biaksiyel doğrusal toplam ↔ SRSS hipotezi veriyor, ama kendi ifadesiyle "HESAP, yaklaşık" ve "ETABS biaksiyel yüzey tanımı doğrulanmadı". G5 §2 "bilinen sebepli yalnız ETABS-DOĞRUDAN + HESAP ile gösterilmişse sayılır". Dolayısıyla V3 için neden **DOĞRULANAMADI**; makalede "hipotez" olarak yazılır.

## 2. colnoex / beamvu ETABS'ten SONRA üretildi: geçerlilik sorunu mu?

**Hayır, doğrudan geçerlilik sorunu değil; ama sınırlama ve kanıt eksikliği var.**

Gerekçe (kanıtla):
- Her iki girdi de FEM-only, x'in deterministik fonksiyonu; ETABS çıktısını okumuyor (HANDOFF (206): `Ex3ColNoExT3.exe --campaign`). Sonuçlara bakarak aracın ayarlanması mümkün olabilirdi ama ayar sabit: K2 (`--campaign`, bayrak AÇIK) G5 §0'da önceden onaylı, formül sabitleri (κ = 0,1661; fyt = min(fy; 413,685); d = h − 60) betikte dondurulmuş (S:186-189) ve betik SHA'sı değişmedi.
- Bağımsız tutarlılık sınaması (benim): 5 tasarımın hepsinde `gate/inputs/colnoex_V3-x.csv` içindeki `prog_dcr` (muafiyetli program sütunu) ile ETABS koşusunun `dc_columns_*_P00_G.csv` `prog_dcr` sütunu 414/414 satırda eşit (|fark| ≤ 1e-6; eksik anahtar 0). Yani colnoex aracı gerçekten aynı x'i üretiyor. Ayrıca ETABS koşusunun yazdığı `PROGRAM: maliyet` değeri kampanya maliyetiyle eşit (456 329/456 328,86; 457 459/457 459,26; 461 219/461 218,90; 469 193/469 192,81): ETABS kurucusu (T1 DLL) ile kampanya (T3 DLL) aynı donatı/kesit düzeyinde (maliyet eşliği; donatı satır farkı V3 için ölçülmedi, N2 için 0/414 idi).
- Sıra ihlali yalnız "kural koyucu"nun sonuca göre davranabilmesi ihtimalini artırır; bu ihtimal hiçbir kayıtla ne doğrulanıyor ne çürütülüyor. Bu yüzden "önce üretildi" yerine "sonra üretildi, dolayısıyla A sütunu hold-out olarak değil, post-hoc uygulanmış tanı olarak" okunmalı.

Eksik/DOĞRULANAMADI:
- `gate/SHA256SUMS.txt` colnoex/beamvu CSV'lerini kapsıyor, ama onları üreten `Ex3ColNoExT3.exe` SHA'sı ve tam komut satırı `v3_plan/` altında kayıtlı değil (yalnız HANDOFF (206) metninde `1fe5daa7…efe`; dosya içinde kanıt yok → DOĞRULANAMADI).
- ETABS ham çıktıları (`etabs/*/`) için SHA listesi yok (§4).

Önerilen sınırlama cümlesi (ek materyal + yöntem sınırlamaları):
"V3 kapı girdilerinden `colnoex` (ACI 6.2.5 muafiyetsiz kolon D/C) ve `beamvu` (kiriş uç kesme) dosyaları, programın FEM çekirdeğiyle yalnız tasarım vektörlerinden üretilmiştir ve ETABS analizlerinden sonra hesaplanmıştır; hesap ETABS çıktısından bağımsızdır ve dondurulmuş kapı ayarlarıyla (K2 açık) yapılmıştır, ancak sıra N2'dekinden farklı olduğu için kolon karşılaştırması (CD3-A) ön kayıtlı bağımsız bir sınama olarak değil, post hoc bir tanı olarak sunulmaktadır."

## 3. Seçim kaydı koşudan önce commit edilmedi: zaman damgası + SHA ikamesi yeterli mi?

**KISMEN yeterli (zayıf-orta). "Ön kayıtlı" veya "dondurulmuş" denemez; "seçim kuralı koşudan önce yazıldı, kampanya verisinden yeniden türetilebilir" denebilir.**

Lehte:
- Seçim, git'te commit'li kampanya CSV'lerinin (commit `616c4e5`) saf fonksiyonu; **benim yeniden türetmem**: RAND lifsiz en düşük = run09, 461 218,897 TL, x = 5,0,3,0,0,3,2,1,0,0,1,3 (V3-3 ile aynı); RAND lifsiz medyan 469 222,960, en yakın run02 469 192,806, x = 6,0,3,0,1,1,1,2,0,1,1,3 (V3-4 ile aynı); RAND lifli en düşük run22, 474 337,162, x16 = 4,0,3,0,5,1,4,0,0,0,0,3,0,0,0,1 (V3-5 ile aynı); YAKO lifsiz run01 = V3-1'in ortak noktası (x aynı). V3-2 (YAKO run14) yeniden türetilmedi → DOĞRULANAMADI (bu okumada).
- 10/10 koşunun tamamı raporlanmış; hiçbir tasarım çıkarılmamış (seçici raporlama yok). Her koşu günlüğünde tasarım x SHA'sı var ve kayıtla uyuşuyor (V3-1 `2f6a891b` ve V3-3 `ec1527b9` = ilgili x metninin SHA-256'sı, ben hesapladım).
- Kayıt SHA'sı HANDOFF (205)'te yazılı ve dosyanın SHA'sı şimdi aynı (`bb469ab9…db5dd`; bat `a6af2c5f…ac46`; yeniden ölçtüm).

Aleyhte:
- Dosya zamanları (09:18; ilk ETABS çıktısı 09:52) yazılabilir bir Google Drive dosya sisteminde, üçüncü taraf zaman damgası değil. HANDOFF (205) de commit'siz (`git status`: `M 00_System/HANDOFF.md`, `?? 04_Results/ex3/v3_plan/`); yani "SHA HANDOFF'ta önceden yazıldı" iddiası da bağımsız değil.
- Diğer PC'de fiilen çalışan bat'ın bu SHA ile aynı olduğu doğrulanmadı (HANDOFF (205) kendisi de yazıyor). Bunu kısmen telafi eden: her koşunun `stdout.txt`'si tasarım x SHA, `--patllf` ve GATES/exe SHA'sını yazıyor; bat'ın kendisi sonucu değiştirmiyor.
- Ön kayıttan sapma (`EX3_CAMPAIGN_PREREG_v0.3.md` md. 77 "en az 3 gerçek optimum") kayıtta dürüstçe etiketli; ancak V3-1 ile V3-2 tek değişkenle (x7: 2 → 3; fark 1 130 TL) ayrışıyor ve aynı 4 kesme-dolu elemanı paylaşıyor (E21,E22,E27,E28): bağımsız tasarım sayısı pratikte 4 komşuluk (V3-1/2, V3-3, V3-4, V3-5), 5 değil. V3-3/4/5 rastgele aramanın tasarımlarıdır (maliyet %1,0–3,9 üstü; 461–474 k TL).

Koşullar: (i) Gemini bu dosyaları şimdi commit etsin ve commit hash'i "koşu sonrası commit" olarak etiketlensin; (ii) ek materyalde yukarıdaki yeniden türetme (komut + CSV SHA) verilsin; (iii) "hold-out" yerine "kampanya örneklemi tasarımları üzerinde dondurulmuş kapılarla ETABS yeniden analizi" denmeli.

## 4. Ham ETABS çıktılarıyla tutarlılık; stderr `.Y_`; CD2 satırı

**Sayılar tutarlı.** Yeniden hesapladığım hücreler (ham `dc_beams_*`, `dc_columns_*`, `colnoex_*` üzerinden, betikten bağımsız yeniden yazılmış kodla):

| Hücre | Tablo | Benim sonucum |
|---|---|---|
| V3-1 P00 B1 üst G | 1,0000/1,0000, band dışı 0 (T:9) | min 0,9999978, maks 1,0000020, 24 yüz, band dışı 0 |
| V3-1 P00 B1 alt G | 1,0000/1,0272 (T:10) | min 0,9999977, maks 1,02722, band dışı 0 |
| V3-1 P75 B1 alt G | min 0,7581 (E28), band dışı 20 (T:25) | min 0,75808 (E28), band dışı 20 |
| V3-3 P75 B1 alt G | min 0,7464 (E27), 20 (T:83) | min 0,74642 (E27), 20 |
| V3-5 P75 B1 alt G | min 0,7082 (E21), maks 0,9934, 20 (T:141) | min 0,70820 (E21), maks 0,99341, 20 |
| KESME dolu eleman | 4/4/4/4/6 | V3-1/3: 4 (E21,E22,E27,E28); V3-5: 6 |
| Burulma dolu | 0/24 | 0 (ETABS tlng/ttrn = 0; FEM t_req = 0) |
| V3-1 CD3 A | n 347; kritik 1,083; >1,15: 0 | n 347; 1,0835; 0; maks 1,1553 |
| V3-3 CD3 A | n 322; 1,086; 14; maks 1,173 | n 322; 1,0862; 14; maks 1,1726 |
| V3-5 CD3 A | n 300; 1,159; 66; maks 1,164 | n 300; 1,1594; 66; maks 1,1636 |
| CD1 ETABS kritik (G) | 0,6416 / 0,5994 / 0,6294 | 0,64158 / 0,59943 / 0,62939 |

Notlar:
- En uç eleman adlarında (E31 ↔ E36 gibi, T:68, 83, 126) ölçülen değerler simetrik elemanlarda tam eşit; hangi elemanın yazıldığı beraberlik bozma kuralına bağlı (benim demetli `max` onu E36 verdi, tablo E31). Sayı doğru; eleman adı keyfi. Makalede eleman adı verilmesin veya "eşit değerli elemanlar" denmeli.
- Kapı tablosunda olmayan ama ETABS stdout'ta bulunan kapılar: `V4-PREF`, `V4-COMBO-DEF`, `V4-COMBO-FZ`, `V4-COMBO-FE4` (G ve W) her koşuda 8 `GATE|` satırı, 80/80, hiçbiri KALDI (grep; FE4 maks bağıl fark %0,00025–0,00033, FZ %0,00000). GATES_V5 §3 bunları zorunlu kapı sayar; V5_GATE_TABLE.md'ye taşınmalı veya "stdout'ta" diye atıfla verilmelidir. `V5-REG`, `V5-UNIT`, `V5-CD-KAP`, `V5-MAX`, `V5-DESEN`, `V5-CD2/CD2b` için V3 çıktısında kanıt **bulunamadı** (BULUNAMADI): bunlar için "GEÇTİ" yazılamaz.
- B1b P00 max 1,000001 (T:13 vd.): sağlanan As, programın kendi gerekli As'ine (sürekli As, çubuk ayrıklaştırması yok) eşit; ETABS gerekli As ile eşit çıkması formül tekrarıdır (G5 satır 170: "kiriş yeniden kontrolü totolojik"). B1/B1b makalede "ETABS ile bağımsız doğrulama" değil "ETABS formülünün yeniden üretimi" diye geçmelidir.
- KESME-B: oran 0,9995–0,9998 (T:15 …131); V3-5 E33'te 0,999548 (T:131) N2'de belgelenen ≤ 1,3e-5 sapmanın (V2E) ~35 katı; band (0,98–1,02) içinde ve kapıyı etkilemiyor, ama neden DOĞRULANAMADI. KESME-B hesabı betiğin kendi yeniden uygulaması (S:177-213); programın kendi kodu değil → "program doğrulaması" DEĞİL (G5 satır 165 ile uyumlu).
- **P75 güvenlik anlamı (önemli):** 5/5 tasarımda 4 yüzde ETABS gerekli As > sağlanan As (B1b maks 1,319; 1,330; 1,340; 1,335; 1,412; T:28, 57, 86, 115, 144), eksik ≈ 22,1–35,9 kg (T:29 vd.). P75 BİLGİ statüsü kural gereği doğru, ancak makale ETABS PatLLF=0,75 altında bu tasarımların 4 kiriş yüzünde yetersiz donatılı olduğunu açıkça yazmak zorunda (ETABS varsayılan PatLLF değerinin ne olduğu bu okumada DOĞRULANAMADI; öğrenilip eklenmeli). `V5-MAX` (max(program, ETABS) ΔC maliyeti) tabloda yok; "ETABS kuralıyla maliyet" cümlesi bu yapılana kadar yasak.
- **V3-5 maliyeti:** kayıtta 474 337,16 TL (lifli x16, fibreZero=False, CSV `…run22.csv`); ETABS'e giden lif bloğuz x12'nin program maliyeti 467 435 TL (E: `PROGRAM: maliyet 467435`). ETABS koşusu lifli tasarım değil; farkın (≈ 6 902 TL) lif maliyeti olduğu yorum, ayrıca doğrulanmadı.
- Betik girdisi eksikken uyarı yalnız `N2-` ön ekinde (S:55): V3 için eşdeğer koruma yok; bu kez eksik yok ama aynı hata sınıfı tekrarlanabilir.

**stderr `.Y_` iletisi:** 10/10 koşuda aynı 132 bayt (E: `*/stderr.txt`: "Cannot open file / BufferFileIn::BufferFileIn() / fileName = .Y_", iki kez = G ve W oturumu), N2'de de aynı (HANDOFF 495, 507). Etki göstergesi yok: exitcode 0, `tables applied: fatal=0 errors=0 warnings=0`, 8/8 `V4-*` kapı GEÇTİ, kombinasyon kuvvetleri FEM ile %3e-4 içinde. Öneri: (1) bir koşuyu tek başına, stderr + Process Monitor (dosya açma izi) ile yeniden çalıştır; ETABS 22.6'nın başlangıçta aradığı `.Y_` uzantılı yardımcı dosyaysa "ETABS dahili, sonucu etkilemiyor" denebilir; (2) o zamana kadar yöntem sınırlamasına "ETABS 22.6.0.4035 her oturumda tanımlanmamış bir stderr iletisi yazdı; çıktı dosyaları eksiksizdir ve kombinasyon/kuvvet kapıları geçmiştir; iletinin kök nedeni belirlenmemiştir" yazılsın. `SetDiaphragm ret=1` (stdout, her oturumda 2) HANDOFF (109)'daki "D1 zaten var" açıklamasıyla aynı sınıf; ayrı bir satır olarak not edilsin.

**CD2 satırı:** G5 §3 V5-CD2/CD2b ≥ 0,95 der; G5 §11 ise "6 hücre beklenir (3 KESME-B + 3 CD3-A)" der: dondurma metni kendi içinde tutarsız ve betikte `CD2_LO` sabiti tanımlı ama kullanılmıyor (S:31). Öneri: betik DEĞİŞTİRİLMESİN (SHA bozulur); aynı girdilerle ayrı, etiketli bir son-işlem betiği ("post-hoc ek, eşik değişmedi") V3 için CD2 = A/P00 satır alt sınırı (<0,95 satır sayısı; mevcut tabloda A'da 0, X W V3-4'te 1) üretsin; o zamana kadar CD2 için "ÜRETİLMEDİ" yazılsın, "CD2 çözüldü" yasak (G5 satır 63 yasağı).

## 5. Makalede neler söylenebilir, neler YASAK

**Söylenebilir (koşullar §6 tamamlandıktan ve IA onayından sonra, sayılarla):**
1. "Kampanyanın en iyi bilinen (V3-1, V3-2) ve rastgele arama örneklemi (V3-3, V3-4, V3-5; V3-5 lifsiz-eşdeğer) beş tasarımı ETABS 22.6.0.4035'te, ACI 318-14 kiriş ve kolon tasarımı ile yeniden analiz edilmiş ve D/C ve gerekli donatı okunmuştur."
2. "Kiriş eğilme donatısı: ETABS gerekli As ile programın gerekli As'i, düşük yük deseni (P00) altında 5 tasarımın 24 üst ve 24 alt yüzünde 0,98–1,10 bandındadır (maks 1,0335); sağlanan As, ETABS gerekli As'i P00'da 1,000001 oranı içinde karşılar." (formül yeniden üretimi diye etiketle).
3. "Kesme: ETABS sabitleriyle yeniden hesaplanan Av/s, ETABS'inkiyle 0,9995–0,9998 oranında uyuşur; ancak Av,min'in üstündeki eleman sayısı 4–6 olduğundan bu karşılaştırma sınırlı örnekle (V3-5 hariç eşik altı) yapılmıştır." Programın kendi kesme sonucu (A) ETABS'in %3,8–6,8 altındadır (oran 0,932–0,962; T:14, 43, 72, 101, 130), kaynak ACI sabit ve Vu istasyon farkıdır (V2E §3).
4. "Burulma kapıları bu tasarımlarda ÖLÇÜLEMEDİ (hiçbir elemanda burulma gerekmiyor)"; "kolon kapasitesi hiçbir tasarımda sınırlayıcı değil (ETABS D/C ≤ 0,78)."
5. "Kolon D/C: program, ETABS'e göre tüm tasarımlarda ortalamada muhafazakârdır (program > ETABS satır oranı 226–332/241–347 satır; V3-5'te 300/300); ETABS'ten düşük satırlarda oran ≥ 0,975 (V3-4 X sütunu W'de 0,940 bilgi satırı hariç); en yüksek satır oranları 1,155–1,260. V3-5'te kritik satır oranı 1,159 olup frekans-önceden belirlenen 1,10 üst bandını aşmıştır; neden hipotez düzeyindedir (iki eksenli birleştirme farkı), doğrulanmamıştır."
6. P75: "ETABS'in desenli yük mekanizması (PatLLF = 0,75) altında 5 tasarımın hepsinde 4 kiriş alt yüzünde gerekli As sağlanandan %31,9–41,2 fazladır (≈ 22–36 kg); program bu mekanizmayı kapsamamaktadır."
7. Seçim: "V3 tasarımları kampanya CSV'lerinden kurala göre seçilmiştir; ön kayıttaki 'en az üç gerçek optimum' koşulu sağlanamamıştır (BTO/ATO 60/60 aynı tasarım)."

**YASAK (bu kanıtla):**
- "V3 optimumu / optimum tasarım ETABS ile doğrulandı", "programın optimumu ETABS'te güvenli", "ACI uyumlu", "lifli tasarım ETABS ile doğrulandı" (V3-5 lif bloğu ETABS'e verilmedi; ETABS lif katkısını okumuyor), "optimum" sözcüğü V3 tasarımları için.
- "Program/kapılar ETABS ile doğrulandı", "kolon D/C ETABS ile eşleşti", "CD3 4/5 tasarımda geçti", "CD2 çözüldü", "V3 hold-out ön kayıtlı/dondurulmuş seçim", "N2'de belirlenen kapılar bağımsız doğrulandı" (eşiklerin bir kısmı n1–n9'dan post hoc türetildi: S:19).
- "Kesme kapısı geçti" (4/5 tasarım BOŞ-GEÇİŞ), "burulma doğrulandı", "kolon güvenli marj kanıtlandı" (CD1 BOŞ), "P75/ETABS tüm desenleri karşılıyor" (karşılamıyor), "V5-MAX/ΔC maliyeti" (hesaplanmadı), "stderr iletisi zararsız" (kök neden bilinmiyor).
- Sayı ve birim: tabloda ETABS kolon D/C sayıları birimsizdir, As mm², kütle kg; AGENTS kural 4'e göre başlıkta birim yazılacak (şu an "≈ 26.30 kg" gibi satır metninde, sütun başlığında yok).

## 6. Koşullar (KOŞULLU ONAY'ın kaldırılması için)

1. Etiketleme düzeltmeleri K1–K4 (§1); yeni sürüm tablo üretilirse betik SHA'sı değişmeyecek biçimde yalnız son-işlem/biçim katmanı olmalı.
2. Seçim kaydı + bat + HANDOFF commit'i (Gemini) ve "koşu sonrası commit" etiketi; seçim yeniden türetme komutu ve V3-2 türetmesi ek materyale.
3. `etabs/` ham çıktıları için SHA256 listesi; `Ex3ColNoExT3.exe` SHA ve komut satırı `v3_plan/` altına kaydı; `gate/SHA256SUMS.txt` göreli yola çevrilsin (şu an yazarın makine yolları mutlak).
4. Stdout kapılarını (V4-PREF/COMBO-DEF/FZ/FE4) tabloya ya da ek materyale al; REG/UNIT/CD-KAP/MAX/DESEN/CD2 için "ÜRETİLMEDİ/BULUNAMADI" satırları açıkça yaz.
5. CD3 için dağılım tablosu (min, medyan, maks, işaret sayısı, W oturumu) ve nedenin hipotez olduğu yazımı; P75 için ETABS varsayılan PatLLF değeri ve V5-MAX ΔC maliyeti (veya "hesaplanmadı" beyanı).
6. IA onayı ve Critic'in nihai metin turu (AGENTS kural 10); makaleye giriş yalnız §5 cümleleriyle.

## 7. DOĞRULANAMADI listesi

- V3-2 seçiminin (YAKO run14) yeniden türetilmesi.
- `Ex3ColNoExT3.exe` SHA'sı (`1fe5daa7…efe`) dosya kanıtıyla.
- ETABS varsayılan PatLLF değeri.
- `.Y_` iletisinin kök nedeni ve etkisizliği.
- V3 tasarımlarında T1 ↔ T3 DLL donatı eşliğinin satır düzeyinde doğrulaması (yalnız maliyet eşliği doğrulandı).
- KESME-B sapmasının V3-5'te neden ~4,5e-4 olduğu.
- CD3 üst bant nedeni (iki eksenli birleştirme hipotezi V3 için sınanmadı).
- Tablonun `dolu/boş` sütununun P75 satırlarında boş bırakılma nedeni (V5-P75 BİLGİ; kozmetik).
