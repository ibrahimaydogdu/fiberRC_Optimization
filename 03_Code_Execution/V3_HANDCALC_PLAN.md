# V3-4 kolon el hesabı planı (üçlü karşılaştırma: el hesabı / program / ETABS)

Hazırlayan: Claude Code, 2026-12-06 (IA: "V3-4'teki kolonu elle hesaplayıp planla. Önce programımızdan emin olmayız"). Durum: PLAN; el hesabı henüz yapılmadı. Sonuç betimsel; Critic + IA onayı olmadan makaleye girmez.

## 1. Amaç
V3 kolon D/C oranlarındaki program/ETABS farkının nedenini ayırmak. Üç aday neden: (a) programdaki hata, (b) ETABS'in farklı varsayımı/ayarı, (c) iki tarafın farklı tanımı (örn. D/C ölçüsü). El hesabı, programdan ve ETABS'ten bağımsız üçüncü referanstır.

## 2. Seçilen üç eleman (V3-4, P00, G oturumu; veri: `gate/inputs/colnoex_V3-4.csv`, `etabs/V3-4_P00/dc_columns_V3-4_P00_G.csv`)
| # | Eleman | Neden seçildi | ETABS D/C | Program D/C (muafiyetsiz) | Oran | Kesit |
|---|---|---|---|---|---|---|
| H1 | G13 / E10 (C3, kat 2) | en büyük oran (CD3 KALDI satırı); program daha muhafazakâr | 0,4242 | 0,5343 | 1,260 | 300×250, fc 40, ρ 0,01, 4 çubuk |
| H2 | G01 / E5 (C1, kat 1) | en küçük oran (CD2 min); program ETABS'ten düşük = güvensiz yön | 0,4296 | 0,4191 | 0,975 | 300×300, fc 40, ρ 0,01, 4 çubuk |
| H3 | G11 / E15 (C2, kat 2) | ETABS kritik kolon (en büyük ETABS D/C) | 0,5627 | 0,6024 | 1,070 | 350×300, fc 40, ρ 0,01, 4 çubuk |
H2 önceliklidir (güvensiz yön); H1 en büyük sapmayı açıklar.

## 3. Zaten bilinenler (kayıtlardan)
- Uç kuvvetler: `combo_fe4_V3-4_P00_G.csv` (46 satır), program FEM ile ETABS arasındaki en büyük bağıl fark ≤ %0,0005 (F) ve ≤ %0,0041 (M). Tablonun kolon uçlarını kapsayıp kapsamadığı ADIM 1'de doğrulanır. Kapsıyorsa fark analiz aşamasında değil, tasarım/talep büyütme/kapasite aşamasındadır.
- V3-4: tüm katlarda non-sway (δs = 1,0); PatLLF argümanı 0; kolon ρ = 0,0100 (alt sınır), 4 çubuk; lu 2900–3200 mm.
- ETABS kolon kapı değerleri P-M-M (PMM) oranıdır; programın değeri radyal D/C (`ColumnDesign.ColCurve/RadialDcr`). Tanım farkı ADIM 3'te ayrıca test edilir.

## 3b. IA önerisi (2026-12-06): küçük test örnekleri önce, ek materyal
IA: "küçük test örnekleri ile yaparsak daha hızlı oluruz; bunu ek materyale koyarız." KABUL; plan şöyle değişir: Adım 0 (küçük test seti) eklenir, V3-4 kolonları (H1–H3) bunun TEYİT adımı olur. Gerekçe: tek-kolon testinde değişkenler tek tek açılıp kapanır, ETABS turu dakikalar sürer, nedeni ayrıştırma V3-4'e göre çok kolaydır; sonuç "program kolon kontrolünün bağımsız doğrulaması" olarak ek materyal olur.
**Adım 0 — Küçük test seti (tek kolon, bilinen Pu/Mux/Muy; ETABS'te tek çubuk eleman, uçlara kuvvet uygulanır).** Vaka sırası (her adım bir etkiyi ayırır): T1 saf eksenel (Pu, M = 0); T2 tek eksenli eğilme (Pu + Mux); T3 çift eksenli (Pu + Mux + Muy); T4 minimum dış merkezlik devrede (küçük M); T5 narin kolon, non-sway (δns, Cm, EI); T6 gerilme/basınç kontrolü geçişi (φ değişimi, düşük Pu); T7 ρ ve çubuk yerleşimi (4 çubuk ρ = 0,01 ve 8 çubuk) ve T8 V3-4 kesitleri (C1 300×300, C2 350×300, C3 300×250; fc 40, ρ 0,01). Her vaka için: el hesabı (ACI 318-14) / program (`ColumnDesign`, mevcut ikili ile tek-FE veya testten) / ETABS D/C; ilk sapma gösteren vaka nedeni verir. Mevcut doğrulama örneği (`EX0_SPEC_2D_validation.md`, FEM↔ETABS) ve birim testleri (V4-UNIT) önce okunur; tekrarlanan vaka yeniden kurulmaz.
Kabul/ön kayıt: vaka başına el ≈ program ≤ %1 → program sağlam; el ≈ ETABS ≤ %1 → ETABS uyumu; ayrışırsa Adım 3 kuralı. Sonuçlar ek materyal bölüm J'ye ("kolon kontrolü bağımsız doğrulaması; küçük test seti") girer; ana metne giriş IA + Critic onayına bağlı. Program kodu değişmez; programın ara değerleri için salt-okunur dump gerekirse PCR + IA onayı.

## 4. Adımlar
**Adım 1 — Girdilerin toplanması (salt-okunur).** H1–H3 için: kesit (b,h), fc, fy, örtü, çubuk çapı/yerleşimi, lu, k, Cm, EI varsayımı; kombinasyondaki Pu, Mux, Muy (program FEM'den; ETABS tasarım kuvvetleri `combo_map` ile eşlenir); ETABS tasarım tercihleri (φ, minimum dış merkezlik, narinlik/δns tercihi, PatLLF). Eksik veri (ETABS tasarım kuvvetleri/tercihleri) için IA'nın ETABS oturumunda okuma aracı gerekir (§6).
**Adım 2 — Bağımsız el hesabı (ACI 318-14; kodla paylaşım yok).** Ayrı Python betiği (`tools/v3_handcalc_col.py`, program DLL'i çağırmaz): (i) Pu, Mux, Muy'dan başlayarak ACI 6.6.4.5 moment büyütme (non-sway δns, Cm, Pc, EI), minimum dış merkezlik (6.6.4.5.4); (ii) kesit P-M-M kapasitesi (22.4: eş-dikdörtgen gerilme bloğu, β1, εcu 0,003, φ 21.2.2 gerilme kontrolü geçişi); (iii) talep/kapasite oranı iki tanımla: radyal (programın tanımı) ve PMM-oran (ETABS tanımına yakın). Excel kontrol kopyası da yazılır (formüllü; IA elle doğrular).
**Adım 3 — Üçlü karşılaştırma ve ayrıştırma.** Her eleman için tablo: Pu/Mux/Muy; δns ve büyütülmüş momentler; φ ve kapasite noktası; D/C (el / program / ETABS). Ayrıştırma sırası: talep (Mu büyütme) → kapasite (P-M yüzeyi, φ) → D/C tanımı. Karar kuralı (ÖN KAYIT; sonuç görülmeden yazıldı): el ≈ program (≤ %1) ve ETABS farklı ise fark ETABS tarafı varsayımıdır (ADIM 4); el ≈ ETABS (≤ %1) ve program farklı ise program ŞÜPHELİ → PCR ile düzeltme önerilir (IA onayı); üçü de farklı ise tanım farkı/ek varsayım araştırılır, sonuç "ayrıştırılamadı" yazılır.
**Adım 4 — ETABS varsayım dökümü.** Fark ETABS tarafında çıkarsa: ETABS tasarım tercihlerinin (ACI 318-14: φ, Cm, k, minimum dış merkezlik, narinlik etkisi, PatLLF) API ile dökümü ve kılavuzla karşılaştırması; gerekirse H1–H3'ün ETABS'te tek-eleman yeniden kontrolü.
**Adım 5 — Raporlama.** `04_Results/ex3/v3_plan/gate/V3_HANDCALC_REPORT.md` (elle hesap tablosu + sonuç + sınırlama); HANDOFF girişi; SUPPLEMENTARY_INDEX bölüm J. Yasak: "program doğrulandı" (3 eleman programı doğrulamaz), "ETABS'ten muhafazakâr", "hata yok".

## 5. Çıktı ve kabul ölçütleri
- Her eleman için el hesabı, programın ara değerleriyle (Mu büyütme, φ, Pn/Mn noktası) satır satır eşleşir ya da ayrıldığı adım belirlenir.
- "Doğrulandı" iddiası yalnız bu üç eleman ve bu kombinasyonlar için; genelleme için örneklem 3 elemandır (sınırlama cümlesi şart).

## 6. İzinler ve riskler
- Program kodu DEĞİŞTİRİLMEZ. Programın ara değerleri `Ex3Runner --evalonly ... ` çıktısından (kolon satırları: b, h, rho, DC, DC_grav) okunur. Ara değer dökümü için yeni araç (DLL'i çağıran salt-okunur dump) gerekirse PCR kuralı gereği IA onayı alınır.
- ETABS tasarım kuvvetleri ve tercihleri için IA'nın ETABS oturumu gerekir (V3 ETABS 22.6.0.4035; ≈ 3,5 dk/tur).
- Birleşim/kolon kapasite kesmesi (V3 çıktısında yok; HANDOFF 218) ayrı iştir; bu plan yalnız kolon P-M-M D/C'sini kapsar.
- Risk: ETABS iç ayrıntıları (P-M yüzeyi noktaları, narinlik işlemi) görünmez; "el hesabı ≈ ETABS" tam eşleşme olmayabilir. Bu durumda "ayrıştırılamadı" yazılır, SE (Safety Error) tartışması IA kararıdır.
- Yeni arama/koşu YOK.

## 7. Sıra
1) Adım 1 (veri toplama, bu PC; Claude) → 2) Adım 2 betik + Excel (Claude; IA Excel'i kontrol eder) → 3) Adım 3 (Claude) → 4) gerekirse Adım 4 (IA ETABS oturumu) → 5) Critic turu → IA onayı.
