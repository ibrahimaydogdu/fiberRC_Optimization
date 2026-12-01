# Review Round Ö3 V2d: Bağımsız dış hakem raporu (2026-11-23)

**Rol:** Dış hakem (betonarme/ACI 318, FE-ETABS, meta-sezgisel). Okunan: V2D_REPORT, GATES_V4, SELECTED_DESIGNS, design_classes.csv, regress/REGRESS_RESULT, gate_table (B2/CD2/CD2b satırları örneklendi), v2d_p75_eksik.csv, PCR-T1 kaydı, EX3_SPEC §21, V2c dış raporu. ETABS çalıştırılmadı; kapı tablosu satırlarından örnekleme yapıldı (mid B2 min 0,9408; n2/n5 0,939; CD2 min n2 0,901; P75 eksik çelik listesi rapordaki sayılarla uyumlu).

## 0. Hüküm

- **Tanı (kimlik/uygulama testi) olarak: KABUL, küçük düzeltmelerle (KÜÇÜK REVİZYON sınırında).** Kapılar koşudan önce yazıldı, eşik oynatılmadı, KALDI'lar saklanmadı, V2c hakem tavsiyeleri (min burulma, W zarfı, P00/P75, R-TOL, SHA günlüğü) uygulanmış. En değerli sonuç: T-ENV durum uyuşmazlığı 0/36 ve W zarfının varlığı gerekçesi.
- **"Doğrulama" çıkarımı için: BÜYÜK REVİZYON.** B2 (8/9), CD2 (8/9, 0,901), CD2b (7/9), P75-B1 (10/10) kapıları KALDI; raporun kendisi "doğrulandı" cümlesini yasaklıyor, ben de aynı şeyi söylüyorum. Ayrıca kapı geçişinin gücü sınırlı (bkz. §5).

## (a) Minimum burulma + W zarfı + Tu azaltması yok + ph/8

- **Yaklaşım savunulabilir ve muhafazakâr.** V2c'de önerdiğim ETABS-uyumlu basamak (9.6.4.2/9.6.4.3 minimumları) 459 ↔ 457,6 mm² ile yakalandı; A_l/At kimlik oranları 0,994–0,999. Tu azaltması yok: doğru (22.7.3.3 bağlayıcı değil, ETABS de azaltmıyor; "uyumluluk burulması" sözü yasak kalmalı).
- **ph/8 (9.7.6.3.3): doğru bir ACI zorunluluğu**, hakem listesinde olmaması sorun değil; ama (i) ETABS bu aralık sınırını uygular mı bilinmiyor, yani program T1'i ETABS'ten *daha katı* olabilir ve B2/B2b karşılaştırmasını bulandırabilir (aralık Av/s'i değil seçilen etriye aralığını etkiler; kapı Av/s'te olduğu için kapıyı etkilemez, ama maliyet ve "ETABS ile aynı" cümlesini etkiler); (ii) mid'de maliyet +%3,8 içinde ph/8 payı ayrıştırılmamış. **İstek:** ph/8'li ve ph/8'siz maliyet farkı tek satır, makalede "ACI 9.7.6.3.3 gereği, ETABS karşılaştırmasında değil" notu.
- **Açık kalan eksikler (makalede beyan):** 9.7.5.x boyuna donatı aralığı/çap ve çevre dağılımı yapılmadı (burulma boyuna donatısı üst/alt yarı yarıya, yan yüzlere dağıtım yok); eşik eksenel terimi yok (kirişte küçük ama basınçlı kirişlerde eşiği *yükseltir* → program Tu'yu daha çok "gerekli" sayar, muhafazakâr yön; yine de ETABS ile uyuşmazlığı sıfır kalması bunu destekliyor); Tu eleman×istasyon yerine grup zarfı (muhafazakâr).
- **Lifli kiriş:** lif burulma katkısı 0 ve ETABS'te lif yok: lifli senaryoda burulma tasarımı hiç ETABS'e bağlanmıyor. Makalede "lifli kesitte burulma lifsiz kapasiteyle" cümlesi gerekir; aksi halde lifli/lifsiz maliyet karşılaştırması burulma basamağında lifsiz lehine/aleyhine sapabilir (zarar: lif eşiği değiştirmiyor, 22.7.4.1 lifsiz hesap).
- Bir uyarı: min burulma basamağı maliyet yüzeyinde süreksizlik üretir; kampanyada hakem soracaktır, kısa bir paragraf hazır olsun.

## (b) P00 birincil / P75 eşlik; P75'te alt yüz B1 KALDI 10/10

- **P00 birincil seçimi savunulabilir YALNIZ şu şartla:** programın gravite kombinasyonları ACI 6.4.3.2 desenlerini kapsıyor olmalı. Bu şart **sağlanmıyor** (§d: M3(+) 0,963–0,970, T 0,59–0,67). Yani "P00 = ACI'ye uygun" denemez; "P00 = ETABS'in açık desen kombinasyonlarıyla kimlik testi" denebilir.
- **P75'te 10/10 güvensiz (alt yüz, G):** v2d_p75_eksik.csv: 28 (eleman, yüz) satırı, hepsi *alt yüz*, iç aks kirişleri (E21/22, E27/28), eksik 143–551 mm² (big hariç), min tasarımı dışarıda 14–33 kg/tasarım. Bu, B2 başarısızlığının görüldüğü *aynı* iç aks kirişleri: iki bulgu büyük olasılıkla tek kök nedenden (iç açıklıkta ETABS'in daha büyük alt moment/kesmesi: PatLLF ile ölçeklenen yük payı veya kesit konumu) geliyor. Bu birleştirme ÇIKARIMdır; test önerisi (g) 1.
- **Makalede raporlama (öneri):** (1) Ana metin: kimlik testi P00'da, "PatLLF = 0 ile açık ACI 6.4.3.2 kombinasyonları" olarak; (2) P75 sonucu ana metinde *bir cümle + sayı* ile açıkça: "ETABS varsayılan PatLLF = 0,75 ile 10 tasarımın hepsinde program alt yüz donatısı ETABS gereksiniminin %0,74–1,0'ı kadardır (güvensiz yön, ≤ %34 eksik)"; (3) tablo ek materyalde. Bunu gizlemek hakem için en kötü senaryo; sınırlama bölümüne girmeli; (4) "PatLLF çift sayım" ve "ETABS varsayılanı yanlış" asla yazılmaz. (5) Ø: ya program desen kümesi genişletilip P75 yeniden koşulur (tercihim, §d) ya da son tasarım maliyeti `max(program, ETABS-P75)` ile yeniden hesaplanarak raporlanır (V3 sonuç tasarımı için zaten gerekli).
- Not: P75'te B1b GEÇTİ yalnız big (D/C yakın değil, alt yüz kritik değil) → kapı gücü sıfıra yakın.

## (c) B2 8/9, CD2 8/9 (0,901), CD2b 7/9

Üç ayrı bulgu, üç ayrı karar:
1. **B2 (Av/s, iç aks kirişleri, program %0,5–6,2 düşük):** Tolerans değil. ±%2 bandı koşudan önce yazıldı; band dışı 4–8 kiriş. Önce *teşhis*: ETABS Vu'yu hangi kesitte alıyor (mesnet yüzü mü, d mi) ve Vc için hangi d. Yüksek olasılıkla kritik kesit/d farkı; tahmin etmeyin, ETABS tablosundaki Vu istasyonuyla program Vu(face) ve Vu(d) karşılaştırması yapın (zaten FE4 uç kuvvetleri eşit, yani fark *tasarım yorumunda*). Teşhis sonucuna göre: fark kaynağı yorum ise program ETABS yorumuna *muhafazakâr yönde* hizalanmalı (PCR; kesme maliyette ikinci derece). Düzeltme tek DLL gerektirir ve V2d kimlikleri yeniden koşulur. Teşhis edilemezse: sınırlama beyanı + son tasarımda `max(program, ETABS)` Av/s.
2. **CD2 (D/C program/ETABS, min 0,901):** 0,95 eşiği, ETABS'in Cm/δns/βdns otomatiğine bağlı kolon hesabını FEM'de yeniden kurmanın sınırı. V2c'de önerdiğim dil geçerli: "kritik satırda uyumlu; kritik olmayan satırlarda program en çok %10 düşük; kapasite iddiası ETABS D/C'sine dayanır". Düzeltme ancak neden bulunursa (1 test: tek kolon, tek kombinasyon, tüm ara değerler yazdırılır). **Program düzeltmesi bu turda gerekmiyor**, sınırlama beyanı + ETABS D/C nihai tasarım kapısıdır. Dikkat: CD3 (kritik D/C ±%5) GEÇTİ ve en önemli olan o; ancak CD3 "ETABS − program ≤ +%2,55" iken CD2 min 0,901 aynı tasarımda: tutarsız görünür, ikisi birlikte sunulmalı.
3. **CD2b 7/9:** CD2'nin ağırlıklı alt kümesi olduğundan aynı karar; ayrıca eşik 0,95 koşudan önce yazılı, yumuşatılamaz. KALDI olarak kalır. ("ETABS D/C ≥ 0,5×kritik" satırlarında min oran 0,901 → kritik 0,9–1,0 tasarımlarda %10 güvensiz fark kapasiteyi gerçekten abartabilir; program kolon D/C'si genelde ETABS'ten büyük olduğu için *pratikte* genelde muhafazakâr, ama *min* oran güvensiz yönde ve ETABS kritik D/C 0,91–0,96 olan n1/n7/n9'da bu fark önemli.)

**Karar özeti:** tolerans gevşetilmez; B2 için teşhis + olası PCR; CD2/CD2b için sınırlama beyanı + nihai tasarım ETABS D/C ile; her ikisinde V3'te nihai optimum ETABS'te yeniden analiz edilir ve maliyet `max(program, ETABS)` donatısıyla yeniden hesaplanır.

## (d) Desen tamlığı (M3(+) 0,963–0,970; T 0,59–0,67)

- Tüm 2^8 panel durumunun *doğrusal süperpozisyon* üst sınırı ACI 6.4.3.2'nin gerektirdiğinden katıdır; dolayısıyla "ACI ihlali" değil, ama **"ACI eşdeğeri" de değil**: program kümesi ACI (a) ve (b) desenlerinin tümünü içeriyor mu? Önce bu test: ACI'nin tanımladığı (açıklık momenti için dönüşümlü, mesnet momenti için bitişik iki açıklık, tüm-açıklık D) desenlerinin tam listesine karşı program zarfı oranını ayrıca verin. Mevcut 2^8 sınırı gevşek bir sınırdır; 0,96–0,97 değeri ACI-tamlık için *kanıt değil, ipucu*.
- **M3(+) %3,7 eksik:** küçük ama güvensiz; M3(−) ≥ 0,993 ve V2 ≥ 0,997 iyi. Gerekli: ACI 6.4.3.2 tam desen kümesi eklenir (alt-küme: bitişik iki açıklık yüklü + diğerleri alternatif; 3D'de iki yönlü panel olduğundan bazı ACI desenleri *panel bazlı* tanımlanır, ETABS'in kendi desenleri de tam bu değil).
- **Burulma (T 0,59–0,67):** ACI'de burulma için desen tanımı yok; ETABS Tu'yu kendi kombinasyonundan alır (P00: açık desen kombinasyonları). Sınır, ETABS'in *kullandığı* kümeyle kıyaslanmalı: Tu için hedef program zarfı ≥ ETABS Tu zarfı (T-ENV zaten durum uyumu gösteriyor, ama T-AL/AT tam eleman uyumu 0,994–0,999 → program Tu zarfı ETABS'inkine eşit). Yani **ETABS-eşdeğerliği için yeterli, ACI-eşdeğerliği için değil.** Makalede iki ayrı ifade: "ETABS ile aynı kombinasyon kümesi" vs "ACI tüm-desen sınırının %59–67'si". Burulma için bu durum *güvensiz yön* olabilir ve ACI'de ihmal edilemez bir risk.
- **Gerekli (en küçük):** desen kümesini 2^8'e (veya yalnız ACI desenlerine) genişletmek mühendislik olarak ucuzdur (doğrusal süperpozisyon, 256 kombinasyon FEM'de ucuz). Önerim: kampanyada *tüm-desen üst sınırı* (2^8) doğrudan FEM'de kullanılsın: ACI 6.4.3.2 için muhafazakâr üst sınır ve eşdeğerlik tartışması biter; ETABS karşılaştırması P00'da açık ACI desenlerine, P75'te varsayılana, program tarafında ise tüm-desen sınırına karşı yapılır (ek kapı: program ≥ ETABS her yüzde).

## (e) "Doğrulama" çıkarımı: kurulabilir / kurulamaz

**Kurulabilir (sayı ve kapı hükmü ile, "ETABS-eşlemeli kimlik testi" etiketiyle):**
- Kuvvet kimliği: kombinasyon taban ΣF ve uç kuvvetleri ≤ %0,001–0,00022 (COMBO-FZ/FE4 40/40).
- Burulma durum uyumu 0/36; A_l ve At/s ±%0,6'ya karşı ETABS; T1 basamağının kimliği (459 ↔ 457,6).
- P00'da gerekli boyuna donatı B1/B1b 9/9 (R-TOL içinde); kolon kritik D/C (CD3) 18/18.
- J DLL ↔ T DLL kuvvet dökümü 10/10 bit-bit aynı (T1 yalnız donatı tarafını değiştirdi).

**Kurulamaz:** "program ETABS ile doğrulandı"; "program ETABS'ten güvenli/güvensiz"; "P75'te de uyumlu"; "ACI 6.4.3.2 desen yüklemesi karşılandı"; "burulma tasarımı ACI'ye uygun"; "lifli kesit doğrulandı" (ETABS'te lif yok); "tasarım seti optimumu temsil eder"; "kolon D/C yakın"; "iç aks kesme tasarımı uyumlu". Ayrıca *güç sınırı*: 9 "kapı taşıyan" tasarımın ikisi (mid, ort) sınıf K (programın kendi g5/g6'sı ihlalli, yani programa göre *uygun değil*), big kolon D/C ≤ 0,49 (kısıttan uzak), n1/n2/n5 aynı ailede (x vektörleri yakın) → bağımsız tasarım sayısı ~5–6; "9/9" yanıltıcıdır. Kimlik kapısı geçişi *kanıt değil, tutarlılık* olarak sunulmalı; "doğrulama" kelimesi yalnız V3'te hold-out optimum tasarımlar ETABS'te yeniden analiz edilince, tablo başlığı "ETABS yeniden analizi" ile kullanılır.

## (f) Pilot (WP-8) ve kural dondurma için ek koşullar

1. B2 teşhisi (iç aks kirişleri) ve (varsa) PCR + CD2 için tek-kolon izleme testi; yeni DLL ile V4 yeniden.
2. Desen kümesi genişletmesi (veya tüm-desen üst sınırı) ve P75 yeniden koşusu: P75'te B1 alt yüz sıfır güvensiz satır hedefi (kural dondurmadan önce kriter yazılı).
3. Kural dondurma *ileriye dönük* ve tek yönlü: şu an PatLLF, tolerans ve kapı eşikleri yazılı; pilot sonucuna göre oynatılmaz. Yeni kapı gerekiyorsa yeni dosya (V5).
4. Pilot = *V3 hold-out*: kampanya optimumları (V2d seçim araması değil, gerçek YAKO/BTO/ATO çıktıları) ETABS'te yeniden analiz; ≥ 3 bağımsız optimum, en az biri kolon D/C 0,95+, en az biri burulma gerektiren kiriş içeren, en az biri W tarafından belirlenen. Maliyet `max(program, ETABS)`; fark %'si ana sonuç.
5. Pilotta lifli senaryo ETABS'e bağlanamaz; lifli doğrulama ya lif katkısının donatı tarafından sıfırlandığı kesit kıyası (lifsiz-eşdeğer kesitte) ya da ayrı yapısal deney referansı gerektirir. Ön kayıt: "lifli ETABS karşılaştırması yapılmadı" cümlesi.
6. Tasarım seti çeşitliliği: n1/n2/n5 benzeri bir aileyi azaltıp bağımsız, farklı baskın-kısıtlı tasarım ekleyin (ör. g5 ve g2 baskın birer tane daha); kısa arama kampanya optimumu değildir.
7. Koşu günlüğü SHA'ları iyi; harici zaman damgası (Gemini commit) kapı dosyası için istenir; "kapılar önceden kaydedildi" yalnız commit sonrası.

## (g) En önemli 5 risk ve en küçük test

| # | Risk | Etki | En küçük test |
|---|---|---|---|
| 1 | **P75 alt yüz güvensiz (10/10) ve B2 iç aks (8/9) aynı kirişlerde: tek kök neden, program iç açıklıkta eksik yük/kesme** | Optimum ETABS varsayılanında yetersiz | E21/E27 tek kirişte ETABS Vu/M3 (alt) ile program (P00, P75, tüm-desen) istasyon karşılaştırması; PatLLF ile ölçek (0 / 0,5 / 0,75 / 1,0) tablosu |
| 2 | **Desen eksikliği (M3(+) %3,7, T %33–41)** | ACI 6.4.3.2 eşdeğerliği yok; güvensiz yön | ACI 6.4.3.2 desenlerini ayrı listeleyip program zarfı ↔ ACI desen zarfı oranı; tüm-desen sınırını programa koyup mid/n1 yeniden koş (yüz/Av/s kapı sonuçları) |
| 3 | **Kapı gücü zayıf: sınıf K tasarımlar, kısıttan uzak big, ilişkili n1/n2/n5; 9/9 "bağımsız" sayılmaz** | "Doğrulama" iddiası şişer | Bağımsız tasarım sayısını (farklı baskın kısıt) hesapla; yeni 2 hold-out tasarım (D/C 0,95+, W-hâkim) ETABS'te koş |
| 4 | **CD2 min 0,901 güvensiz ve nedeni bilinmiyor (Cm/δns/βdns)** | Kritik D/C ≈ 1'de kapasite %6–10 abartılabilir | En kötü kolon (n2 G, 0,901 satırı) için ETABS P-M noktası, Mu, δns, Cm okuması ↔ program ara değerleri; fark hangi terimde |
| 5 | **Lifli senaryo ETABS'te yok + burulma lifsiz; V3 "doğrulama" lifli bulgulara genelleştirilir** | Makalenin asıl iddiası (SFRC) doğrulanmamış kalır | Lifli optimumun donatı tarafını lifsiz-eşdeğer kesitle ETABS'e koş (sınır beyanı); "ETABS = lifsiz kapasite varsayımı" cümlesi tablo altına |

Ek (küçük): ph/8 payını maliyet farkından ayır; `min` tasarımı (3,2× eksik, sentinel) tabloda M sınıfı olarak ayrı ve kapı sayımına girmediği açık yazılsın; GATES_V3 §1'deki AÇIK satırı tarihsel kalır, V4 kapatır: bu tutarlılık doğru ama bayt değişmezliği SHA ile gösterilmeli.

## Kullanıcıya net tavsiyeler

1. T1 DLL'ini ve V4 tanı turunu **kabul edin**; burulma yaklaşımı (min + talep, W zarfı, Tu azaltması yok) ve ph/8 doğru. ph/8 payını maliyette ayrı gösterin.
2. P00'u birincil tutun; **P75 sonucunu (alt yüz 10/10, ≤ %34 eksik) sınırlama bölümüne açıkça yazın**, gizlemeyin; "ACI uyumlu" demeyin.
3. Pilottan önce **tek teşhis seti**: iç aks kirişi (E21/E27) için ETABS ↔ program Vu/M3/PatLLF ölçeği (B2 + P75 aynı kök neden mi?). Bulunursa tek PCR (yeni DLL, V4 yeniden); bulunmazsa sınırlama beyanı + nihai tasarımda `max(program, ETABS)` donatısı.
4. **Desen kümesini ACI 6.4.3.2 tam kümesine (veya 2^8 üst sınırına) genişletin**; bu ucuz ve desen/ACI eşdeğerliği tartışmasını bitirir.
5. CD2/CD2b için eşiği gevşetmeyin; sınırlama beyanı ve nihai tasarımda ETABS D/C kapısı.
6. Tasarım setine bağımsız 2 hold-out ekleyin (D/C ≥ 0,95, W-hâkim); "9/9" sayısını makalede kullanmayın.
7. Makalede kelime: "ETABS-eşlemeli kimlik testi / ETABS yeniden analizi"; "doğrulandı" yalnız V3 hold-out ETABS yeniden analizinden sonra ve yalnız lifsiz kapasite için.

**Hükümler:** Tanı turu = **KABUL (küçük düzeltmelerle)**; "doğrulama" çıkarımı = **BÜYÜK REVİZYON**.
