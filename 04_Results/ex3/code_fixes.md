# Ö3 kod düzeltme turu (2026-11-22): iç Critic C-1…C-13 + dış hakem D-1…D-11

Kapsam: FEM; ETABS, kampanya, pilot, optimizasyon YOK. Hiçbir sayı makale bulgusu değildir. Donmuş DLL'ler ve Ö1/Ö2 kaynakları değişmedi (SHA testi T22). Etiket: "İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir".
Yeni ikili: Ex3Model.dll `0379101b7c167f3b…c2a8bd6` (öncekinden farklı; dondurulmadı). Tüm SHA: `04_Results/ex3/code_fixes/SHA256SUMS_after_fixes.txt`. Derleme 0 hata; **birim testleri 119 geçti, 0 başarısız** (73 + 46 yeni).

## Yapılan değişiklikler
| Madde | Durum | Not |
|---|---|---|
| C-1 | YAPILDI | M = M_ns + δs·M_s; M_s = kombinasyondaki rüzgâr terimi (`Analysis3D.SwayPart`), gravite kombinasyonunda M_s = 0; δns×δs çift çarpımı yok. ACI 6.7 P-Δ: değerlendirildi, seçilmedi (spec §12 viii gerekçe: FemPDelta 3B/diyaframla doğrulanmadı, süre ölçülmedi). C-9 notu: ETABS P-Δ (δs = 1) ↔ FEM `--swayrule 2` |
| C-2 | YAPILDI | Q süreksizliği günlükte (`sway_summary`: sway FE, Q-bant FE, QmaxSeen); sıçrama ölçüldü (aşağıda) |
| C-3 | YAPILDI | 46 yeni test, bağımsız referanslar (aşağıda); tautolojik T12/T13 etiketlendi, T7/T8 gevşek/dairesel etiketli; T4 Wy toleransı 5e-4 → 1e-9 (geçti) |
| C-4 | YAPILDI | `Governing` g8 hariç (g8 yalnız > 1e-3'te aday), `GoverningRaw`; günlükte tüm FE + yalnız uygun FE |
| C-5 | YAPILDI | `bestFeasible_x`, kısıt vektörü, bağlayıcı bayrakları; BestX ayrıca durur |
| C-6 | YAPILDI | W-8 çelişkisi, prereg §9 (vi)–(x), g9 kuralı "yalnız uygun tasarım", rastgele taban kodlandı (`--method RAND`), dondurma SHA kümesi (MathNet + Runner dahil), eşli tasarım yok notu |
| C-7 | KISMEN | Yakınsama bayrağı + g10 ihlali eklendi. Sabit 60 mm bar merkezi, düğüm çakışması, çap seçim kuralı değiştirilmedi (ETABS d = h−60 ile uyum); beyan spec §12 (ix) |
| C-8 | YAPILDI | Tanım B = Ö2 (Timoshenko dönmeleri + Euler yük terimi, açıklık-içi kesme yok); kod yorumu düzeltildi (korda göre). Ölçüm: B ↔ Euler sanal-iş integrali BG1 %2,0, BG2 %3,0 (D deseni, mid tasarım) |
| C-9 | NOT | Spec §12 (viii) ve burada; ETABS karşılıkları WP-6'da karara bağlanır (J çarpanı, iki sıralı d "ETABS karşılığı yok", çekme AF ETABS'te yok, tasarım tercihleri/Ordinary çerçeve). ETABS'e dokunulmadı |
| C-10 | YAPILDI | NullReference (PrintResult Nothing korumalı; kutu-tabanı değerlendirme testi), FE başına try/catch (ErrPenalty 1e12, `errors` sayacı), koşu düzeyi try/catch (`.ERROR.txt`), günlük başlığında OneDimMove/swayRule/qclass/regime. Hata yolu birim testle doğrudan sınanmadı (enjeksiyon yok); 250-FE duman testi (4 yöntem, 0 hata) yalnız yazma/akışı doğrular |
| C-11 / D-1 | ÖLÇÜLDÜ | aşağıda; rejim değiştirme kararı verilmedi (IA/hakem) |
| C-12 | ÖLÇÜLDÜ (3 nokta) | ±W: mid/big/min'de maliyet, T, g1/g6/g7 bit-bit özdeş; 2 000 noktada ölçülmedi |
| C-13 | YAPILDI | `FibrePoolSizeCoded/Distinct`; spec 2,84e10 eski → 5,64e10 (kodlanan) / 4,74e10 (kopyasız); doz taraması |
| D-6 | ÖLÇÜLDÜ | aşağıda |

## Yeni testler (bağımsız referans)
Denk. 1 (1,2D+1,6L; kat 6,4, çatı 1,28), Denk. 2/3/4 tüm katsayılar ve terim sayıları; SwayPart = faktör×WX/WY yüzü; tek kat 1×1 çerçeve: ΣPu elle (910,68 kN, 1e-9), Q elle (rijit kiriş, fark %0,13–0,16), δs = 1/(1−Q); SwayMoment (M_ns=10, M_s=−10 → 1; M_s=0 → δs uygulanmaz); CheckGroup üzerinden gravite D/C δs'den etkilenmez, eski kural büyütür; FEM istasyon çekme işareti (+100 kN) ve GroupTension (kN→N, basınç yok sayılır); BarFit elle (b=200, As=1500 → 4Ø22, 2 sıra, kayma 23,5); DesignFace uçtan uca (d=416,5; As kapalı form farkı 1,5e-16, εt ≥ 0,005 elle); maliyet: hacim 20,61 m³, kalıp 214,8 m², beton/kalıp TL, boyuna ve etriye kütlesi, donatı TL, toplam, lif TL (hepsi elle ≤ 1e-9); MidDeflection sanal iş integrali (≤ %5; ölçülen %2,0/%3,0); SHA 4 donmuş DLL; Parallel(4) = sıralı bit-bit; kutu tabanı istisnasız; lifli havuz.

## Ölçümler (FEM; sonuç değil; `04_Results/ex3/code_fixes/`)
Tanımlar: mid = {2,2,2,2,1,1,1,1,1,1,0,1}; big = {6,4,5,4,3,3,3,3,3,3,0,1}; min = {0,2,0,2,0,0,0,0,0,0,0,0} (iç Critic'in min'i değil, kendi tanımım). 2 000 rastgele nokta, tohum 20261123, kutu içinde tek tip. Ham: `regime_points.csv`, özet `regime_summary.md`.

**D-1 / C-11 rejim (ana = gravite brüt, rüzgâr çatlamış):**
- Uygun oranı: ana 614/2000 (%30,7); hepsi brüt 614 (%30,7); hepsi çatlamış 596 (%29,8). Ana uygun olup çatlamışta olmayan 24; tersi 6; brütte fark yok.
- Maliyet farkı (ikisi de uygun): brüt−ana medyan 0 (min −%1,95, P95 0); çatlamış−ana medyan −%0,68 (−%1,96…+%2,35, n=590).
- g1 farkı: brüt−ana medyan −0,080 (−0,27…+0,26); çatlamış−ana medyan +0,018 (−0,27…+0,19). Fark g1'de büyük, uygunluk/maliyette küçük (bu kutuda).
- Rüzgâr kolon zarfını belirliyor: ana rejimde %99,6 (uygun noktaların 614/614'ü); kirişte %0 (kiriş zarfı gravite desenlerinden). Hepsi brüt/çatlamış rejimde mid/big'de kolon için rüzgâr bağlayıcı değil (rejim farkının doğrudan sonucu).
- Okuma: rejim seçimi kolon g1'ini ve "rüzgâr bağlayıcı" bayrağını belirliyor; uygunluk oranını ve maliyeti 2 000 noktada az değiştiriyor; kampanya optimum bölgesindeki etkisi ölçülmedi (DOĞRULANAMADI). Hakem önerisi (tek rejim: hepsi çatlamış) kararı IA'da.

**C-1 sway kuralı (sway sınıflı 348 nokta, %17,4):** eski−ana g1 medyan +0,014 (P95 +0,057, max +0,091, min −0,26); g6 medyan 0 (max +0,061). δs kapalı−ana: g1 medyan −0,004, g6 ≤ 0. Uygunluk bayrağı üç kuralda 2 000 noktanın hepsinde aynı. min tasarım: eski g1 0,621 vs yeni 0,528.

**C-2 Q = 0,05 süreksizliği (QMax ∈ [0,04; 0,06] bandı 599/2000 = %30):** sınıf geçişi (hepsi non-sway → hepsi sway) g1 sıçraması medyan +0,018 (P95 +0,054, max +0,112, min −0,27), g6 medyan +0,004 (max +0,098); ρ türetimi nedeniyle maliyet sıçraması medyan 0, P95 %1,5, max %5,3. Uygunluk bayrağı değişen nokta 0. mid tasarımı QMax 0,0509 (eşik üstünde). Q medyanı 0,036, P95 0,064: eşik kutunun içinde. Kampanya süreksiz yüzeyde arar (beyan).

**D-6 lif doz taraması** (`fibre_dose_scan.md/csv`; 3 sabit tasarım, kiriş fc' 30/40, 4D/5D, iki gruba aynı doz, 90 TL/kg): lifsiz kalemler en çok ~%1,0 azaldı, lif maliyeti toplamı %5–17 artırdı; hiçbir durumda toplam maliyet düşmedi. Sabit tasarımda lif = 0 maliyetçe baskın (ön tarama; optimumda değil; "lif ekonomik değil" iddiası yapılamaz). `RepairDose` eşlemesi yinelenen doz verir (5D idx1=idx2=25; 4D idx4=idx5=35). Lifli kolu ek materyale taşıma kuralı: karar IA/hakem.

## Açık / yapılmadı
- Kutu fizibilitesi (WP-7) yeniden üretilmedi. Eski `feasibility/` çıktıları geçersiz işaretlendi (`GECERSIZ_kod_duzeltmesi_oncesi.md`); `Ex3Feas.exe` (PID 10008) çalışıyordu, sonlandırma izni verilmedi.
- C-7: 60 mm sabit merkez, düğüm çakışması değişmedi. C-9: ETABS tarafı yapılmadı (ETABS yasak).
- ACI 6.7 P-Δ ve ±W 2 000 nokta ölçülmedi. M_s gravite kombinasyonundaki yanal etkiyi büyütmez (beyan).
- Spec §19 üst satırı hâlâ "73 test" der; güncel sayı §19.1'dedir.
