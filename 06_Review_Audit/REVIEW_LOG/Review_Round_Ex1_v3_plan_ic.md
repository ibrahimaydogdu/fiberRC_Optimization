# Review_Round_Ex1_v3_plan_ic.md — İç Critic, Ö1 V3 planı (`03_Code_Execution/EX1_V3_PLAN.md`)

Tarih: 2026-11-21 · Rol: kıdemli iç hakem · Kapsam: plan belgesi; ETABS koşusu yok. Karşılaştırılan: `EX2_V3_PLAN.md`, `EX2_VALIDATION_REPORT.md` §8–§11, `04_Results/VALIDATION_REPORT.md`, `phase3_stats.md`, `phase2/` ve `phase3/` koşu dosyaları (ham CSV betikle tarandı; T = 0 olan 964 dosya).

## KARAR: REVİZYON (küçük-orta). Aşağıdaki D1–D6 plana işlenmeden ETABS'e geçilmez. D7–D14 pilot öncesi/sırasında kapanır.

Plan yapı olarak iyi (Ö2 derslerinin çoğu taşınmış, etiketler, yasak iddialar, eşiklerin sonuçtan önce dondurulması). Ancak bir madde güncel V2 bulgusuyla çelişiyor, iki seçim cherry-picking riskli, bir kapı Ö2'de öğrenilen en önemli ders olmadan kurulmuş.

## 1. Tasarım adayları: dosya doğrulaması ve seçim riski

Doğrulananlar (ham CSV'den):
- O1-P: `phase3/bto_alldim/plain_A/BTO_plain_fr1.00_run29.csv`, cost 1 386 277,29, lif 0, T = 0, DLL c1a95951; 964 dosyanın en ucuzu. **Birebir.**
- O1-F1: `phase3/ato_alldim/fibre_A/ATO_fibre_fr1.00_run17.csv`, 1 444 923,78, lif 158,38 kg, c1a95951; tüm-boyut BTO/ATO hücrelerinde lif > 0 olanların en ucuzu. **Birebir.**
- O1-F2: `phase2/fibre_A/ATO_fibre_fr1.00_run05.csv`, 1 422 066,43, 321,13 kg, tek-boyut. **Rakam birebir, ama DLL a2b418c2 (Faz 2 ikilisi), c1a95951 değil** (bkz. D6).
- O1-L0: `phase3/20k/fibre_A/ATO_fibre_fr1.00_run05.csv`, 1 393 165,18, lif 0. Birebir.
- O1-P2: `phase3/{20k,30k}/plain_A/YAKO_plain_fr1.00_run07.csv`, 1 410 278,23 (run 07; plan "betikle" diyordu). Birebir.
- O1-ABC 1 424 611,20: lif 0, birebir; ancak aynı maliyeti 12 farklı x vektörü veriyor (33/59 koşu aynı baskın vektör; fark yalnız lif tip/doz genlerinde, doz 0). Maliyet eşitliği "aynı tasarım" demek değil; vektör kimliği betikle kaydedilmeli.
- O1-X0 1 664 921: `ablation_stats.md` C kolu BTO/ATO en iyisiyle uyuşuyor (x0 değeri). Tutarlı.

Bulgular:
- **D1 (cherry-picking, F2 ve L0).** F2, tek bir koşunun 10 000. FE ara görüntüsüdür (history'de 8672. FE'de 1 422 066,4286619541). Aynı koşu (`phase3/20k` ve `30k`, tohum 1005) 10 586. FE'de lifi sıfırlayıp 1 393 165'e iniyor. L0 ile F2 yalnız bir genin (lif dozu 2 → 0) farkıyla ayrılıyor; maliyet farkı 28 901,25 = F2'nin fibreCost'u **tam**. Sonuçlar: (i) "O1-Z2" (F2'nin kesitleri, lif 0) ile O1-L0 aynı tasarımdır; Kademe 2'de iki kez koşmak çift sayımdır, tek satır olmalı. (ii) F2'nin "lifli tasarım" olarak sunulması yanıltıcı: kesitler lifsiz olarak daha ucuz ve uygun; lif dolgu. (iii) "tüm kampanyalarda lif içeren en ucuz" ifadesi yalnız **90 TL/kg ve T = 0 filtresiyle** doğru; `phase3/fibre_price0` (0 TL/kg, 1 392 753, 1 022 kg) hariç tutulduğu planda yazılmalı. Seçim ölçütü ("en ucuz lif > 0") sonuca bağlı, post-hoc bir tarama (964 dosya). Öneri: F2'yi Kademe 2'ye al, ana lifli temsilci F1 olsun; F2'nin etiketi "ara kontrol noktası, post-hoc, tek-boyut"; seçim betiğini ve ölçütünü (dosya listesi + sıralama çıktısı) `04_Results/ex1_v3/selection/` altına kaydet.
- **D2 (F1 için aynı soru).** Plan "lif dozu 0'a çekilince uygun mu" testini (Z1) Kademe 2'ye koymuş; F1 de büyük olasılıkla lifsiz kesitle uygun (tüm-boyut lifli 180 koşuda lif yalnız 7'sinde > 0). Z1'i **Kademe 1'e al**: lifin etkin olup olmadığını bilmeden F1 "lifli tasarım" diye ETABS paketine girmemeli (Ö2'de Kademe 2'nin spec gereği zorunlu çıktığı plan §9'da zaten hatırlatılmış).
- **D3 (P2 gerekçesi).** Seçim "farklı yöntem" diye yapılıyor; YAKO 30k (n = 10, 1 410 278) ve BTO 10k (n = 30) farklı bütçe; `phase3_stats` hakem kuralı "aynı panelde verilmez". Tasarım ETABS'e giderken sorun yok, ama raporda yöntem/bütçe karşılaştırması yapılmaz. Plan bunu söylemiyor; ekleyin. P2 kesit kümesi P'den gerçekten farklı mı betikle denetle (aksi hâlde gereksiz).
- **D4 (Kademe 1 boyutu).** P'nin tek başına Ö2 "lifsiz P" benzeri ana metin temsilcisi olması makul; F1, F2, P2 ek materyal. Plan §2 sonunda bu ayrımı IA kararına sunmuş: uygun.

## 2. Kabul kapıları

- **D5 (ana kusur: kapasite oranı kapısı yok).** Ö2 V3'ün asıl sonucu "P için ETABS gerekli As ≤ sağlanan As (D/C ≤ 1)". Ö1 planında B1 yalnız **program/ETABS 0,98–1,10** (yeniden üretim oranı). ETABS'in gerekli As'inin **programın sağlanan** As'ine bölünmesi (≤ 1) ve gravite+deprem kesmesi için ETABS-sabitli Av/s ↔ sağlanan Av/s kapısı yok. "ETABS'te yeniden analiz edildi, kapasite oranları ≤ 1" iddiası bu kapılar olmadan kurulamaz. Ekleyin: V3-B1b (ETABS req As / sağlanan As ≤ 1, üst ve alt, eksenel terimle), V3-B2b (ETABS-DOĞRUDAN ham Av/s oranı; Ö2'de programın 0,17√f′c ve fyt 420 sabitleri ETABS'inkinden (0,166√f′c; 413,7 MPa) farklı olduğundan ham oran 1,014–1,035 çıktı ve "ETABS-DOĞRUDAN kapasite ≤ 1" yazılamadı; Ö1 programında aynı sabit farkı var mı kontrol edilmeli, V2'deki "1,000" ETABS-sabitli formül yoluyla olabilir).
- **D6 (DLL/ikili uyumu, kural 7).** Plan "donmuş DLL c1a95951" diyor; ancak (a) O1-F2 ve Faz 2'nin tümü a2b418c2 ile üretildi; PCR-13/DLL farkı için bit-bit regresyon (`--onedim 1`, ≥ 3 tohum, `--dop 1`) `MEMORY.md` 3k'da açık madde. L0'ın aynı koşunun c1a95951 ile yeniden üretilmiş 8672. FE değerini (1 422 066,4286619541) vermesi lehte bir kanıt ama "regresyon yapıldı" değildir. Plan, yeniden değerlendirmede maliyet eşitliği ≤ %0,001 ve T = 0 koşulunu koyuyor, **başarısızlık eylemi yok** (F2 tutmazsa ne olur?). Ekleyin. (b) V2 geçiş kanıtlarının (V2a–i) ikilisi `campaign_bin` (FemRcModel 5287c0c7…, FemCore ab10f926…, RcCore feb73d8d…, 2026-10-30); üretim ikilisi c1a95951/14f84b75/8da9dfd2'dir. V2 kapıları farklı ikili için geçti; Ö1 V3 bunu "V2 sonuçlarını bu ikili için yineler" diye açıkça belirtmeli. (c) `PROGRAM_REFERENCE.md` s. 10: "derlenmiş sürümler kaynak kodla eşleştiği DOĞRULANAMADI". Kaynak snapshot SHA'sı ve derleme tarihinin (2026-11-09T05:36:30Z) ikiliyle bağı rapora yazılmalı; kural 7 ikili SHA + ETABS sürümünü zorunlu kılıyor, plan SHA'ları kısaltıyor (`c1a95951…`) — tam SHA-256'lar rapora.
- **D7 (A/B/C koşu üçlüsü atlanıyor).** Plan §3 (iv): "A/B/C üçlüsü yerine V2f'nin tanımladığı koşu". Ö2 dış hakem M2 sway/δs için üçlüyü zorunlu kıldı. Ö1 3B sway çerçevesi, δns tüm birleşimlerde, Q ≤ 0,05 programın kısıtı; üçlü atlanırsa δns marjı ve sway/non-sway ayrımı görünmez. En azından O1-P için üçlü koşulmalı veya atlama gerekçesi (V2f ile eşdeğerlik kanıtı) yazılmalı.
- **D8 (V3-DR, V3-G eşiksiz/öncülsüz).** V3-DR'nin sayısal toleransı yok ("↔ program g-ceza değeri"); V3-G, V3-DR V2'de yoktu. "Eşikler sonuç görülmeden donduruldu" iddiası bu iki kapı için boş. Sayısal eşik (örn. ≤ %0,5 yer değiştirme, ≤ %0,1 kütle) yazın ya da bilgi satırı yapın. Ayrıca ETABS'te R = 8 ve D = 3 ile büyütmenin hangi tarafta yapıldığı ve Δ/h oranının hangi kat yüksekliğiyle bölündüğü kapının tanımında olmalı.
- **D9 (V2 kapıları ile uyum).** Güncel V2 kapı tablosunda (V2i) şu kapılar var ve V3 planında **yok**: kolon kapasite kesmesi ≥ ETABS (min 1,000), birleşim kesmesi ETABS ±%5 (+%3,8), güçlü kolon oranı güvensiz yönde ≤ %2 (+%1,8, sınırda). Plan bunları §5'te "ETABS ile doğrulanamaz" listesine koymuş: **bu, VALIDATION_REPORT'un geri aldığı eski ifadedir** ("Joint check not done" kök nedeni bulundu: kiriş donatısı analizden önce atanmalı; V2i'de ETABS bu üçünü hesapladı). Bkz. §3.
- **D10 (B1/B3 eşikleri sonradan gevşetilebilir).** §8: "B1 sapması varsa nedeni ayrı sütunda; program değişmez." Eksenel çekme programda yok (Ö2'de PCR-24 kodla kapatıldı; Ö1 `BeamDesign.vb` taramasında yok). Bu bilinen bir olası sapmadır; kapı eşiğini koruyup başarısızlığı **BULGU** yapın, "ayrı sütun" ile kapıyı yumuşatmayın. Kiriş eksenel çekmesi için ETABS'ten kombinasyon başına N okunup program ↔ ETABS gerekli As farkı eksenel terimle ayrıştırılsın (Ö2 §9.6 uyarısı: `*_axialadj` sütunları yalnız U1/U2'den üretilmişti, bayat; Ö1 aracında aynı hata tekrar edilmemeli: kuvvetler tüm tasarım kombinasyonlarından).
- **D11 (CD1 ve R2 bandı).** V2'de R2 (≥ 20 bağımsız satır, D/C 0,8–1,2) "kabul edilen risk" olarak kaldı. V3 optimum tasarımlarda bu bandı doldurur; plan bunu "fırsat" diye anıyor ama sayısal hedef koymuyor. Raporda bantta kaç bağımsız (kolon tipi × birleşim) satır elde edildiği kapı olarak sayılsın.

## 3. "ETABS doğrulayamaz" listesi (§5)

Eksik ve yanlış maddeler:
- Madde 1–2 (kolon kapasite kesmesi, birleşim kesmesi, güçlü kolon): **YANLIŞ/ESKİ.** VALIDATION_REPORT'un V2i bölümü kök nedeni buldu ve ETABS'in bu üçünü hesapladığını gösterdi (birleşim Vu/φVn +%3,8; ΣMnc/ΣMnb −%2,2/+%1,8; kolon kesmesi program ≥ ETABS). Plan §1 de "kapasite kesmesi"ni ETABS ile ölçülebilir sayıyor; §5 ile iç çelişki. Liste: "OAPI'de donatı analizden önce atanırsa ETABS ölçer; ölçülmeyen kısım: ETABS zemin ucunu hesaba katmıyor (program 2–4 kat büyük; muhafazakâr fark), grup maksimumu tasarımı" şeklinde düzeltilmeli; ayrıca V3'te bu üç ölçüt için kapı ve eşik tanımlanmalı (D9).
- Eksik maddeler: **ACI 6.6.4.3 stabilite indisi Q ≤ 0,05** (ETABS'te Q yok, Ö2'de AÇIK-19; Ö1 programı Q'yu optimizasyon kısıtı yapıyor; deneme tasarımında Q 0,0504 sınırdaydı); **δns ara değerleri** (EI, βdns, Pc; Ö2 §10.3 OAPI'den okunamıyor; plan bunu doğru yazmış ama "δns doğrulandı" yasağı eklenmeli); **ACI 18.8.2.3 kolon boyutu ≥ 20 db**, **18.7.2.1 b/h**, **18.7.5.2(e) hx** gibi boyut/oran kısıtları (madde 4 genel anıyor, açık adlandırın); **TS 500 kontrol hesabı** (madde 7 var); **P-Δ varsayımı** (ETABS sway P-Δ; program δns/Q); **eşdeğer gravite/deprem kütle eşlemesi**.
- Lif katkısı (madde 5) ve desen (madde 6): doğru. Desen için bkz. D12.

## 4. Yasak iddialar

Plan §1 listesi iyi. Eksikler: "ETABS Ö1 kolon/birleşim/kapasite tasarımını doğruladı" (kapı seti tamamlanmadan), "O1-F2 lifli tasarımdır/lifli optimumdur", "F2 lif tasarrufu sağlar", "P2 yöntem üstünlüğünü gösterir", "V2 geçişleri bu ikili için de geçerlidir" (ikili farkı), "lif etkin" (F1/F2 için, Z1 sonucu gelmeden), "ABC kutusu optimum bölgedir" (kutu tabanı = tavan; hakem bulgusu).

## 5. Ö2'den taşınan dersler

Taşınan: etiketler, ETABS-LİF-KATKISIZ, Excel kapıları (Mn/Vn ≤ %1, maliyet ≤ %0,5), δns ara değeri AÇIK, R8 ölçek testi (isteğe bağlı), araç/SHA yedeği, rapor ham dosyadan.
Eksik veya zayıf:
- **D12 (desen).** Plan "Ö1 programı desenlemez, sınırlama" diyor. ACI 318-14 6.4.3.2 desen yükünü, **faktörlü hareketli yük ≤ 0,75 × faktörlü ölü yük** ise atlamaya izin verir. Ö1'de qk = 2,0 kN/m² (EX1_SPEC); ölü yük kirişe bağlı alanlarla hesaplandığında 1,6L ≤ 0,75·1,2D koşulunun sağlandığı **sayıyla gösterilmeli** (kat kat); sağlanıyorsa "sınırlama" değil "ACI 6.4.3.2 ile gerekli değil" yazılır, sağlanmıyorsa sınırlama gerçek ve Ö2'deki "tek desen" etiketi/ek materyal duyarlılığı gerekir. Kar (çatıda hareketli) için de aynı kontrol.
- **D13 (kiriş eksenel çekme).** Plan yalnız "pilotta ilk kontrol" diyor; kapıya ve ayrı sütuna ihtiyaç var (D10). ETABS'in kombinasyon başına çekmeyi katışı Ö2'de BULGU-2 idi.
- **D14 (Vu istasyonu ve kritik kesit).** Ö2: ETABS düğümde de tasarlıyor, kapı x = d enterpolasyonu; ham düğüm oranı 0,69–0,74. Ö1 planı B2 için istasyon eşlemesini belirtmiyor (V2'de "Av/s 1,000" ölçümü hangi kesitle?). Kapı tanımına yazın. Ayrıca Ö2 K1: 0,17√f′c/420 ↔ 0,166√f′c/413,7 sabit farkı (D5).
- Ölçek testi: marj < %5 ise isteğe bağlı kuralı makul; ama marj tanımı (kolon D/C mi δns mi) yazılmalı.

## 6. Sayısal/ifade tutarsızlıkları (küçük)

- Plan §2: "1 040 koşu dosyası" tarandı, ama T = 0 olan 964; fark (infeasible, T ≠ 0 veya başka klasör) belirtilmeli.
- §2 "tüm kampanyalarda lif > 0 en ucuz" için 90 TL/kg ve fibre_price0 hariç notu (D1).
- §3 "V2 son hâliyle aynı (V2f)": hangi rapor bölümü/ikili? Ö1 V2 kayıtları `VALIDATION_REPORT` içinde dağınık (V2a/b/c/e/f/h/i); V2f ile V2i (kapasite zinciri) ilişkisini tek cümleyle sabitleyin.
- §4 sehim: Ö1'de sehim kısıtı yok doğru; ancak makalede Ö1 sonuçları için "hizmet sınır durumu kontrol edilmedi" cümlesi gerekir (kapsam dışı beyanı IA onayına bağlı, §9 madde 4).
- Tahmini süre kayıt dışı, makaleye girmez: uygun.

## 7. Özet kararlar

| Konu | Karar |
|---|---|
| (1) Adaylar dosyalarda ve sayılar | VAR, birebir (F2 ikilisi farklı: D6); ABC/Z2 kopya riskleri notlandı |
| (1) Seçim kriteri | RİSKLİ: F2/L0 (D1), F1 için Z1 Kademe 1'e (D2); seçim betiği kaydı zorunlu |
| (2) Kapılar | Eşikler makul ve dondurulmuş (FE1–FE4, CD1/2, B1–B3); **eksik: kapasite oranı (D5), kolon kesmesi/birleşim/güçlü kolon (D9)**; DR/G eşiksiz (D8); A/B/C üçlüsü (D7) |
| (3) Doğrulanamaz listesi | **Eksik ve kısmen eski** (kolon/birleşim/güçlü kolon ETABS ile ölçülebiliyor; Q, ara değerler eksik) |
| (4) Yasak iddialar | Tamam; §4'teki eklemeler gerekli |
| (5) Ö2 dersleri | Çoğu taşınmış; desen koşulu (ACI 6.4.3.2) sayısal kanıtsız, eksenel çekme kapı değil (D10, D12–D14) |
| (6) İkili/kaynak uyumu | Kısmen: V2 ikilisi ≠ üretim ikilisi, F2 ikilisi ≠ c1a95951, PROGRAM_REFERENCE kaynak eşleşmesi DOĞRULANAMADI (D6); tam SHA'lar |

Sonraki: planı D1–D6'ya göre güncelle (§11'e), D7–D14'ü pilot (O1-P) öncesi çöz; ardından dış hakem. Onay verilmeden ETABS çalıştırılmaz; IA onayı olmadan bulgular bölümüne giriş yok (AGENTS.md kural 10).
