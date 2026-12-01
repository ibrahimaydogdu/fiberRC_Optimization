# Paper1 Methods antiai denetim raporu (2026-12-01)

Kapsam: `02_Methods_EN_antiai.md`, `02_Methods_TR_antiai.md`, `*_tasinan.md`. Docx yeniden derlenmedi (sizin işiniz; aşağıdaki düzeltmelerden sonra derlenmeli). Düzeltmeler `<mark>` ile işaretlenmedi, aşağıda listelendi. Git'e yazılmadı, `Sources/` değişmedi.

## 1. kullanici.md madde madde kontrol

Durum: U = uygulandı, K = kısmen/sapmalı (gerekçeli), A = açık.

| # | Not | Durum | Bulgu |
|---|---|---|---|
| G1 | İç not/yapay zekâ uyarılarının temizliği | U | Kara liste ve iç not taraması temiz (bkz. §4). Kalan: Şekil alt yazılarında "yer tutucu" ibaresi, "(ABC in the project files)" ifadesi (A5, yazar kararı). |
| G2 | Örnek 1/2/3 vurgusunun 2.1–2.3'ten kaldırılması | U | Rejim ifadeleri ("Where seismic provisions apply" vb.). Kalan örnek numarası kullanımı yalnız Çizelge 2 başlığı, 2.1 ceza paragrafı ("22 types in Example 1"), 2.2.4 Q cümlesi, 2.3.3–2.3.4 (ön tasarım ve kollar, örneğe özgü olduğu için gerekli). |
| G3 | Şekillerin gömülmesi | A | Şekil 1–5 yer tutucu PNG; Şekil 1 ve 2 aynı dosyayı gösteriyor (`figures/Sekil1_akis_yer_tutucu.png`). Yazar/ST işi (B7). |
| 2.1-P1 | Üç cümle + kapsayıcı organizasyon cümlesi | U / K | Cümle 2 "aynı arama uzayı" yerine A6 uyarınca "aynı temel kesit kataloğu, kısıtlar, ceza" (gerekçeli sapma). Organizasyon cümlesi var, bölüm numaraları yeni yapıya göre (ETABS çapraz kontrol 2.3'te, örnekler 2.4). |
| 2.1-P2/3 | amaç fonksiyonu; "yalnızca kiriş tasarımı"; Çizelge 1 TL; fiyat paragrafı Çizelge 1 altına; işçilik ve diğer fiyat noktaları ek materyalde | U | Hepsi var ("including fibre and labour price points ... Supplementary Material"). SM'de işçilik fiyat noktası tablosu henüz yok (SM dizinine bkz. §6). |
| 2.1-P4 | Tasarım değişkenleri 3 adım | U | Var (geometrik/malzeme, ayrık-indeksli, türetilmiş donatı, havuz sınırları 2.4'te). |
| 2.1-P5/6 | Kısıt grupları → normalizasyon → ceza; T=0 ayrıntısı yok | U (bu turda tamamlandı) | EN'de "kısıt sayısı örnekten örneğe değişir" cümlesi eksikti (TR'de vardı); EN'e eklendi. 9 aile Çizelge 2'de (yalnız Ö1, 22 tür) ve diğer örnekler Çizelge 6'da. |
| 2.1-P7 | Kapasite tasarımı geçişi; Bölüm 18 genelleştirmesi | K | Kullanıcı "g8, g9" demişti; metin g4, g7, g8 (g9 sürüklenme/stabilite, kapasite tasarımı değil; kodla doğrulandı: g9 = drift + Q). Gerekçeli sapma doğru. |
| 2.2-başlık | "Tasarım modeli" + üç alt başlık | U | 2.2.1 lifsiz kiriş, 2.2.2 kolon, 2.2.3 lifli kiriş, 2.2.4 çerçeve kontrolleri. |
| 2.2-formül | E_c, V_c, V_s, M2,min, SCWB ve birleşim kesmesi ayrı denklem | U | Denk. 5–12, 20. Eksik tanımlar bu turda eklendi (λ = 1,0; M2,min birimleri). |
| 2.2-düzeltmeler | Q genelleştirmesi; l_cs ve f_R cümleleri; sarılma bölgesi lif katkısı | K / U | Q: "diğer durumlarda ihmal edilir" bilerek yazılmadı (Ö3'te rüzgârlı Q ≤ 1/3 kısıtı var; doğru karar). l_cs "alt sınır 0,2h", f_R "karakteristik kabul" düz cümle; sarılma bölgesi net kabul. |
| 2.3-P1 | "mekanizma/platform"; FemCore yok; kullanıcının platform paragrafı | U / K | Var. "Kaynak kod ve veriler Veri Paylaşımı'nda paylaşılacaktır" cümlesi çıkarıldı (B4, karar bekliyor; kullanıcı notunda vardı, yazar kararı). |
| 2.3-formüller + akış diyagramı | μ_i, λ_i denklem; üçlü akış şeması | K | Denk. 26–27 var; şema yer tutucu (Şekil 2, metinde çağrılıyor). |
| 2.3-BTO/ATO | Savunmacı paragraf tek cümleye | U | İki kısa cümle; sonradan-karar bağı ("ilk aşama sonuçları görüldükten sonra") korundu. |
| 2.3-ön tasarım | Gerekçe; iç notlar temiz | K | A4 uyarınca gerekçe "yalnız sismik örnekte arama yönlendirme"ye indirildi (kullanıcının "çözüm süresi kısa" gerekçesi ölçümsüz, KAYIT'a göre indirgendi). Kutu kapsama testi cümlesi duruyor (aşağıda açık madde). |
| 2.3-istatistik | Mann-Whitney/Holm/Wilcoxon paragrafı Bulgular'a | U | `tasinan.md` Bölüm B. |
| 2.4 | ETABS kapıları ana metinden çıksın; tek cümle atıf | U | Ek A; ana metinde 2.3.1 ve 2.4.3'te atıf. |
| 2.5-giriş | "üç optimizasyon örneği ... Çizelge" ; atıflar | U | Çizelge 5 (yeni numara), Duysak vd., Negrin ve Chagoyén. |
| 2.5-olumsuz ifadeler | Pozitif çerçeve; DOĞRULANAMADI notları | U / A | Pozitif çerçeve var. Çatı yükü "varsayılmıştır" biçiminde; gerçek değer teyidi açık (A3, ✱). |
| 2.5.4 | Doğrulama örneği kaldırılsın | U | Metin ve Çizelge 5'ten çıkarıldı. |
| 2.6 | Sınırlamalar kaldırılsın | U | İçerik Tartışma taslağında (`tasinan.md` C). |

Kullanıcı notundan sapmalar (üçü de gerekçeli ve doğru): g4/g7/g8; Q "ihmal edilir" yok; arama uzayı cümlesi.

## 2. Codex bulguları (#1–#25; dosyada 25 madde var, 24 değil)

| # | Konu | Durum | Not |
|---|---|---|---|
| 1 | Çatı ek ölü yükü 2,5 kN/m² | Yazar kararı bekliyor (A3 ✱) | Metin "varsayılmıştır" (kesin girdi gibi değil). EX1_SPEC: ≈ 2,5, etiket [VARSAYIM], kalınlıklar kaynaksız; koşuda kullanılan değerin teyidi yapılmadı. "Kat ve çatı yük varsayımları ek materyalde" cümlesi: ek materyalde bu çizelge henüz yok (EX1_SPEC yük tablosu kaynak olabilir). |
| 2 | ETABS doğrulama kapsamı | Uygulandı | "re-analysed"; "verified/optimum" yok. Ek A'da sonuç-bazlı özet isteniyorsa yazar işi. |
| 3 | Ö1 ana seri kolları | Yazar kararı bekliyor (A1 ✱) | **Bu turda yer tutucu eklendi** (2.3.4, EN ve TR). |
| 4 | Post-hoc bağlar | Uygulandı | BTO/ATO tek boyutlu, lifli ön tasarım, sehim kısıtı, seçim kuralı. |
| 5 | Ön tasarım gerekçesi | Uygulandı (A4) | |
| 6 | Ö3 kapı eşikleri | Uygulandı (kısmen) | Ek A: "kapı planı yazılı olarak sabitlenir"; A2'ye göre V3/V4 donmuş, V5 taslak, kampanya yok. Sürüm/hash Ek A'ya yazılmadı (isteğe bağlı). |
| 7 | ETABS uyum sınırı, taban ucu | Uygulandı | C bölümü. |
| 8 | Tartışma'da üç yöntem sınırı | Uygulandı | C bölümü (bildiri, rijit uç, bütçe). |
| 9 | 0,2h, f_R, üretici anonimliği | Uygulandı | C bölümü; ana metinde düz kabul cümlesi (kullanıcı notu). |
| 10 | Kalıp kuralı, C25 fiyatı | Uygulandı | Kalıp: Ö1 (b+2(h−t_s))L, Ö2–3 (b+2h)L. C25: 15.150.1005 = 3.524,35 TL/m³ **teyit edildi** (PRICES_2026.md "Kullanıcı kararları" 1; `RcCore/Cost.vb` satır 8). Çizelge 1'de var. |
| 11 | Q ≤ 0,05 kapsamı | Uygulandı | Ö1'de Q ≤ 0,05 kısıtı **kodla teyit edildi** (`Ex1Evaluator.vb:226`); Ö2/3'te sınıflama 0,05, kısıt 1/3. |
| 12 | "beam-element", OAPI, veri paylaşımı | Uygulandı / yazar kararı | beam-element geri kondu; paylaşım cümlesi çıkarıldı (B4 ✱). |
| 13 | Ö1 yük varsayımı ve seçim betiği izi | Yazar kararı bekliyor | Seçim kuralının post-hoc olduğu yazıldı; SM'de yük/betik çizelgesi yok (A7). |
| 14 | "aynı arama uzayı" | Uygulandı (A6) | |
| 15 | Şekil 1–5 yer tutucu | Uygulanmadı (✱ ST/IA, B7) | |
| 16 | Kaynakça künyeleri | Uygulanmadı (B5) | Karaboga/Simon/Kiran künyeleri projede kaynağa bağlı değil; uydurulmadı. |
| 17 | "Numerical verification uses ETABS ..." | Bilerek uygulanmadı (C3) | |
| 18 | Taşınan bulguların onay durumu | Yazar kararı bekliyor | Conforti raporu ve Ö1 B3/SCWB Critic+IA onaylı değil; C başlığında yorum notu var. |
| 19 | Tablo S1 ve V3-G atfı | Uygulandı (bu turda tamamlandı) | Ana metne "(gate V3-G, Supplementary Table S1)" eklendi. |
| 20 | A11 tanımı, λ, d_b, M2,min birimi | Uygulandı (bu turda tamamlandı) | A11 ilk geçişte tanımlı; λ = 1,0 ve M2,min birimleri eklendi; d_b zaten "20 mm varsayıldı" cümlesiyle bağlı. |
| 21 | Örnek numarası, "method difference" tekrarı | Uygulandı | |
| 22 | Savunmacı/mekanik ifadeler | Uygulandı | "not ranked", "To stay close", "selected optimum" yok. Kalan: Ek B'nin son cümlesi "The results are not interpreted as a ranking of the methods." (savunmacı, yazar tercihi). |
| 23 | Teknik tekrarlar | Uygulandı | |
| 24 | Kısaltmalar, ABC kolu çakışması | Kısmen (A5 ✱) | EN'de algoritma ABC/BBO/TSA, kol adları "PD-box (ABC)"; "(ABC in the project files)" ve Çizelge 4'ün "PD-box (ABC)" satırı hâlâ algoritma kısaltmasıyla çakışıyor. Öneri: Çizelge 4 ve 2.3.4'te "(ABC)" kodunu kaldırıp yalnız "PD-box" kullanmak (IA onayı). |
| 25 | Atıf kesinliği | Uygulandı (bu turda tamamlandı) | Çizelge 3'te "Section 2.3" → "Section 2.3.2"; Çizelge 6'ya Ö3 koşullu sürüklenme kuralı atfı eklendi; "their Table 1"; Şekil 2 çağrısı var. |

yazar_sorulari.md: KAYIT etiketli A6, B2, B3, A4, B1 doğrulandı ve metinde zaten uygulanmıştı (A4 indirgenmiş biçimde, B1 fiyat teyitli). Yeni uygulanan: yalnız yukarıdaki tamamlayıcı düzeltmeler. [✱] etiketli A1, A3, A5, B4, B5, B6, B7'ye dokunulmadı; yalnız A1 için yer tutucu eklendi.

## 3. Numaralama ve atıf taraması

- EN ve TR: 104 paragraf, 27 denklem bloğu, 6 çizelge, 5 görsel, 16 başlık (aynı). Denklem sırası 1–27 ardışık; metin içi tüm "Eq./Denklem" atıfları doğru denkleme gidiyor (Ve = 21, SCWB = 11, birleşim = 12, drift = 24, Q = 25, l_cs = 20, μ/λ = 26/27, lif denklemleri 13–19, 22–23). Çizelge atıfları 1–6 sıralı ve doğru; Şekil 1–5 metinde çağrılıyor (2, 3, 4, 5 dahil).
- Bölüm atıfları: "Section 2.3" yanlış hedef (Çizelge 3) düzeltildi. "Section 2.5/2.6", "Table 7", "PCR" kalıntısı yok.
- Yeni denklem blokları EN↔TR yalnız yerel simge adlarında ayrışıyor (w_fib/w_lif, s_conf/s_sar, V_col/V_kol, M_pr üst/alt); içerik aynı.
- Sayı karşılaştırması (metin içi, ondalık biçimi normalize): EN↔TR tüm sayılar eşleşiyor; kalan farklar yalnız biçim (3 sayı).

## 4. Kara liste, iç not, yasak iddia taraması

- SYSTEM_RULES §1 kara listesi (delve ... revolutionary; Türkçe karşılıklar): EN ve TR'de 0 eşleşme.
- PCR, DOĞRULANAMADI, FemCore, IA/Critic: ana metinde 0. "doğrulandı/verified/optimum", "kampanya etkilenmedi", "S2 kapandı", lif ekonomik/pahalı: 0.
- Tek iç not kalıntısı sınıfı: "(ABC in the project files)", "YAKO/BTO/ATO ... in the project files" (A5), Şekil yer tutucu alt yazıları, "recorded in each run log" (yöntem kaydı, kabul edilebilir).
- HTML yorumları: yalnız dosya başı birer blok (durum/numaralama notu). Yayın içeriğini etkilemiyor; içerikte PCR/IA yok. Docx'e geçmiyorsa temizlemeye gerek yok; geçiyorsa silinmeli (md2docx'i kontrol edin).

## 5. Sayısal doğruluk örneklemesi (22 öğe; hepsi kaynakla uyumlu)

| # | Öğe (makale) | Kaynak | Sonuç |
|---|---|---|---|
| 1 | S_DS 0,718; S_D1 0,226; DD-1 1,336/0,435 | EX1_SPEC §Deprem, AFAD_MURATPASA | Uyumlu |
| 2 | T_B = 0,315 s, T_A = 0,063 s, T_L = 6 s | EX1_SPEC; hesap 0,226/0,718 = 0,3148; 0,2·T_B = 0,063 | Uyumlu |
| 3 | R = 8, D = 3, DTS = 2, BKS = 3, BYS = 6 | EX1_SPEC, MEMORY 3e | Uyumlu |
| 4 | Hareketli 2,0; kar 0,75 kN/m²; normal kat 3,12; dış duvar 5,6; döşeme 150 mm; 25 kN/m³ | EX1_SPEC yük tablosu | Uyumlu; çatı 2,5 [VARSAYIM] |
| 5 | Ö1: 116 eleman (48+68), 17 kiriş/kat, 10 grup | EX1_SPEC | Uyumlu |
| 6 | Ö1 havuz: 9^12·132^4 ≈ 8,6×10^19 (9 değer/kolon boyutu, 6×11×2 = 132 kiriş) | EX1_SPEC havuz; hesap 8,575×10^19 | Uyumlu |
| 7 | Ö1 değişken sayıları 24 / 32 | PCR-8/11, PREDESIGN_PROTOCOL §8 | Uyumlu (Çizelge 4 "44" için bkz. §7) |
| 8 | 22 kısıt türü, 9 aile, Çizelge 2 içeriği | `Ex1Evaluator.vb` satır 204–226 (10 + 12 = 22; aile dağılımı g1:4, g2:2, g3:1, g4:3, g5:4, g6:2, g7:2, g8:2, g9:2) | Uyumlu |
| 9 | Ceza T = Σ max(0, max g); F(1+T)², NaN ihlal | `RcCore/Penalty.vb` | Uyumlu |
| 10 | YAKO N=100, limit 50; BTO N=100, mutasyon 0,1, μ_i=(N−i)/N, λ_i = 1−μ_i; ATO N=20, ST 0,5, 2–5 tohum | `Optimizers.vb` (Abc/Bbo/Tsa) | Uyumlu |
| 11 | FSD tetikleyici 0,85 kolon, 0,7 kiriş; kutu −2/+3 | `PreDesign.vb`, PREDESIGN_PROTOCOL | Uyumlu |
| 12 | Lifli ön tasarım ızgarası: 2 tip × 5 pozitif doz + lifsiz = 11 aday | PCR-13 | Uyumlu |
| 13 | MC2010: 0,45 f_R1; f_Ftu; CMOD3 = 2,5; ε_Fu = 0,02; γ_F = 1,5; w üst sınır 2,5 mm; w_u = 1,5 mm (kesme) | `SfrcBeam.vb` | Uyumlu |
| 14 | l_cs = max(h−c, 0,2h); sismik l_cs = 0,7h, γ_F = 1 | `BeamDesign.vb` satır 51, 59, 115 | Uyumlu |
| 15 | V_c = 0,17λ√f'c b_w d; V_s ≤ 0,66√f'c b_w d; φ_v = 0,75 | `AciBeam.vb`, `BeamDesign.vb` | Uyumlu (kodda √f'c ≤ 8,3 MPa sınırı var; fc' ≤ 40 için etkisiz, Denk. 6'da yok; bkz. §7) |
| 16 | s_conf ≤ min(d/4, 6d_b, 150), d_b = 20 mm; s_mid ≤ min(d/2, 300); etriye Ø10 iki kollu | `BeamDesign.vb` satır 108–109, 152, 157 | Uyumlu |
| 17 | Ö2: 5-6-5 m, 3,3 m, G=30, Q=20 kN/m, 24 desen + 2 ana birleşim, b 250–450 (5), h 300–600 (7), 18/24 değişken | EX2_SPEC (§PCR-14, PCR-25) | Uyumlu |
| 18 | Ö2 sehim: ℓ/480, ξ = 2,0, desenli L, zarf I_e; kampanya 1–4 | EX2_SPEC §11.4 | Uyumlu |
| 19 | Ö3: 4,80/5,43; 4,00/0,80; 0,92/1,01 kN/m²; 49,88/59,85 kN; 4 birleşim | EX3_SPEC §3 | Uyumlu |
| 20 | Ö3 havuz 35·30·6^6·2·4 = 391 910 400; 12 değişken | EX3_SPEC §4 | Uyumlu (hesap doğrulandı) |
| 21 | Ö3 üst kat sürüklenme eşiği 1/500, koşullu (uygun tasarımda aşılırsa kısıt, kampanyadan önce) | EX3_CAMPAIGN_PREREG madde 7 | Uyumlu |
| 22 | Çizelge 1 fiyatları (9 satır) | PRICES_2026.md, `Cost.vb` | Uyumlu (C25 dahil) |

Uyumsuzluk olarak düzeltilen sayı yok; düzeltmeler tutarlılık/eksik tanım türünde.

## 6. EN ↔ TR eşdeğerlik

Paragraf (104/104), denklem (27/27, içerik eşdeğer), çizelge (6/6; satır ve değerler aynı), görsel (5/5), başlık (16/16). `tasinan.md` EN/TR: 17/17 paragraf, tüm sayılar eşleşiyor. Bilinçli farklar: algoritma kısaltmaları (EN ABC/BBO/TSA, TR YAKO/BTO/ATO), kol adları, simge etiketleri. EN'deki "Turkish abbreviations ... in the project files" cümlesinin TR karşılığı yok (gerekmez). `<mark>` sayısı 82 / 83 (TR'de bir ek vurgu; içerik farkı değil).

## 7. Yapılan düzeltmeler (antiai dosyalarında; `<mark>` yok)

1. EN 2.1: "The number of constraints varies from example to example." cümlesi eklendi (TR ile eşitlendi; kullanıcı notu Adım 1).
2. EN ve TR Çizelge 3: "Section 2.3" / "Bölüm 2.3" → "2.3.2" (iki hücre her dilde).
3. EN ve TR 2.4.3: "(V3-G)" → "(gate V3-G, Supplementary Table S1)" / "(V3-G kapısı, Ek Çizelge S1)".
4. EN ve TR 2.2.1: "λ normal ağırlıklı beton için 1,0" tanımı eklendi (Denk. 6).
5. EN ve TR 2.2.2: Denk. 10 için "P_u N, h mm cinsinden" birim notu.
6. EN ve TR Çizelge 6: Ö3 sürüklenme satırına "koşullu kural Bölüm 2.4.2'de" atfı.
7. EN ve TR 2.3.4: Ö1 ana seri kolları için `[✱ IA/ST: ...]` yer tutucusu (A1).
8. EN ve TR `tasinan.md` Ek A: "Doğrulama ... geçilmesi gereken kapılar / gates that must be passed before a result is reported" → "her kapı eşiğine göre değerlendirilir, geçilemeyen kapı geçilemedi olarak raporlanır". Gerekçe: V3-B3 ve V3-SCWB Ö1'de KALDI ve IA kararıyla KALDI etiketiyle raporlanıyor (B6); eski cümle bununla çelişiyordu.

## 8. Açık yazar kararları ve dikkat noktaları

- A1 Ö1 ana seri kolları (yer tutucu konuldu; öneri: A ve C ana, PD-box ve R kontrol/duyarlılık).
- A3 çatı ek ölü yükü: koşuda kullanılan değer teyit edilmedi; ±%20 ölü yük duyarlılığı için metinde "hesaplanır" yazıyor, ancak sonucu gösteren bir dosya bulunamadı (EX1_SPEC'te yalnız plan). Ya sonuç ek materyale bağlanmalı ya da "planlanmıştır" denmeli.
- A5 kol adı "ABC" ↔ algoritma ABC çakışması (Çizelge 4, 2.3.4, `tasinan` başlığı) ve "in the project files" ifadesi.
- B4 kod/veri paylaşımı ve lif test raporu erişimi; B5 Karaboga/Simon/Kiran/Duysak künyeleri; B7 gerçek şekiller (Şekil 1 ve 2 aynı PNG).
- B6/Codex #18 Conforti ve Ö1 B3/SCWB sonuç raporlarının Critic+IA onayı (Tartışma C'ye taşınmadan önce).
- Çizelge 4 "Legacy (R): 44": 44 tam vektör boyutudur (lif değişkenleri dahil, `Ex1Problem.vb`); lifsiz R için değişken sayısı 36 mı 44 mü kodda kesinleşmedi; "lifsiz / lifli" sütun başlığıyla tek sayı uyumsuz görünebilir. Yazar teyit etsin.
- Eq. 6: kodda √f'c ≤ 8,3 MPa sınırı var (ACI 22.5.3.1); havuzda fc' ≤ 40 MPa olduğundan etkisiz. İsteğe bağlı dipnot.
- 2.3.3 "kutu kapsama testi" cümlesi (en iyi 10 çözümden 9'undan azı) hâlâ savunmacı/iç kayıt tonunda; kullanıcı notu (Genel 1) bunu kaldırmayı ister, ancak ABC kutusunun doğrulanmamış olması dürüstlük gereği korunmuştur. Karar IA'da.
- Ek Materyal için eksik parçalar: yük/duvar/çatı varsayımı çizelgesi, işçilik fiyat noktaları, seçim betiği kayıtları (A7).
- Docx dosyaları bu düzeltmelerden önce derlenmiş; yeniden derleme gerekli.
