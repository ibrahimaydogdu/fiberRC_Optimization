# CLOSURE_CHECKLIST.md: Makale kapanış kontrol listesi (2026-12-05, Claude Code)

**Amaç:** "Analiz ne zaman biter, makale ne zaman gönderilir?" sorusuna tek bakışta cevap. `TASKS.md` 27 Ekim'den kalmadır; güncel iş listesi budur.
**Kaynak ve güven düzeyi:** Durumlar HANDOFF (148–202), `PROJECT_STATE.md`, `MEMORY.md`, `05_Drafts/Paper1/03_Results_EN.md` (yer tutucular), `ANTIAI_DENETIM_RAPORU.md` ve `DUZELTME_KAYDI.md` dosyalarından okunmuştur. **Süreler benim tahminimdir, ölçülmüş değildir.** "TEYİT YOK" yazan satırları kayıtlarda bulamadım; IA doğrulasın.
**Durum:** ✅ bitti · 🔄 sürüyor · ⬜ açık · ❓ karar/teyit gerekir
**Makale numaralaması ↔ proje:** Makale Örnek 1 = Ö2 (2B, 21 eleman) · Örnek 2 = Ö3 (3B, 42 eleman) · Örnek 3 = Ö1 (3B, 4 katlı, 116 eleman). Bu liste proje adlarını (Ö1/Ö2/Ö3) kullanır.

**Kapanış kuralı (öneri):** Yeni analiz yalnız makalede yazılacak ya da yasaklanacak bir cümleyi doğrudan destekliyorsa açılır. "İlginç olur" analizi açılmaz. Hiçbir sonuç Critic + IA onayı olmadan bulgular bölümüne girmez (AGENTS kural 10).

---

## A. Ö3 (makale Örnek 2): kampanya sonrası

| # | İş | Sorumlu | Durum | Süre (tahmin) | Bağımlılık / not |
|---|---|---|---|---|---|
| A1 | Kampanya 240/240 CSV | IA (diğer PC) | ✅ | — | HANDOFF 196–197; 2 ERROR.txt olay notu |
| A2 | Betimsel analiz (hücre özeti, Holm 3 test, çapraz yöntem) | Claude | ✅ | — | `04_Results/ex3/campaign/analysis/campaign_stats.md` |
| A3 | Critic: lif = 0 ve g6 soruları, As/MinAs dökümü | Claude (Critic alt ajanı) | ✅ | — | HANDOFF 198–200 |
| A4 | Fiyat × fR duyarlılığı, sabit kesit kısmı | Claude | ✅ | — | `analysis/price_fr_fixedsection.md` |
| A5 | Fiyat × fR duyarlılığı, arama kısmı (80 koşu, ATO lifli) | IA (bu PC) | 🔄 | ≈ 5 saat | Başlatıldı 2026-12-05; IDE açık, makine uyanık kalmalı; kesilirse bat yeniden çalıştırılır |
| A6 | A5 sonuç analizi + `SUPPLEMENTARY_INDEX.md` girişi (kampanya, As/MinAs, fiyat/fR) | Claude | ⬜ | ½ gün | A5 bitince |
| A7 | **V3 hold-out:** kampanya optimumlarından ≥ 3 tasarımın ETABS yeniden analizi | IA (ETABS oturumu) + Claude (bat, analiz) | ⬜ | 1–2 gün | ❓ **Karar gerekir:** BTO/ATO 30/30 aynı tasarıma indi (tek ayrı nokta). "≥ 3 gerçek optimum" ölçütü nasıl karşılanacak? Seçenekler: ortak nokta + YAKO'nun farklı 2 sonucu + lifli RAND en iyisi gibi "en iyi bilinen farklı tasarımlar", ya da ölçütü kayıtlı gerekçeyle "ortak nokta + 2 farklı tasarım" olarak yazmak. Ön kayıt `EX3_CAMPAIGN_PREREG_v0.3_FINAL.md` §V3. "Optimum ETABS ile doğrulandı" yalnız V3 sonrası ve lifsiz kapasite için yazılabilir |
| A8 | Ö3 sonuç turu: iç Critic + dış hakem | Claude (alt ajanlar) | ⬜ | 1–2 gün | A6 ve A7 sonrası; konular: "lif = 0 aynı 12 temel değişkende lifsizle aynı", ortak yakınsama noktası ≠ optimum, ERROR olay notu, `Ex3AsDump` aracı |
| A9 | `Maliyet_Metraj.xlsx`: Ö3 sonuç satırları, formüllü (Miktar × Birim Fiyat), V5 | Claude (IA kontrol eder) | ⬜ | 1 gün | AGENTS kural 2; N/A yok |
| A10 | Bağımsız yeniden üretim (BTO run23, RAND run24 tohumdan) | Claude | ⬜ isteğe bağlı | ≈ 10 dk | Yalnız Critic isterse (HANDOFF 196) |
| A11 | Makale §3.3: Tablo 11–12 doldurulur | Stylist | ⬜ | ½–1 gün | A8 ve A9 sonrası; yazılabilir/yasak cümleler HANDOFF 197, 199, 200 |

## B. Ö2 (makale Örnek 1)

| # | İş | Sorumlu | Durum | Süre | Not |
|---|---|---|---|---|---|
| B1 | Kampanyalar 1–4 (270 koşu/kampanya), konumlandırma kararı (IA 2026-11-19: 0 TL/kg ve F0 yalnız ek materyal) | Claude | ✅ | — | `04_Results/ex2_stats_campaign4.md` |
| B2 | **V3 ETABS** (P ve F0 tasarımları) | IA + Claude | ⬜ | ≈ 1 gün | Plan `03_Code_Execution/EX2_V3_PLAN.md` (+ hakem düzeltmeleri §10) |
| B3 | Maliyet_Metraj.xlsx Ö2 satırları (V5) | Claude | ⬜ | ½ gün | Tablo 7–10 kaynağı |
| B4 | Makale §3.2: Tablo 7–10 doldurulur | Stylist | ⬜ | ½–1 gün | B2, B3 ve Critic sonrası |

## C. Ö1 (makale Örnek 3)

| # | İş | Sorumlu | Durum | Süre | Not |
|---|---|---|---|---|---|
| C1 | Faz 1–3c koşuları, istatistik, iç Critic + dış hakem (KÜÇÜK REVİZYON / REVİZYON TALEBİ) | Claude | ✅ | — | `04_Results/phase3_stats.md`, `Review_Round_Faz3c_*` |
| C2 | Hakem istekleri: fiyat/fR duyarlılığı (lif 173/180 = 0), bütçe ifadesi, YAKO 30k (n = 10) ayrı panel | Claude | ⬜ TEYİT YOK | belirsiz | Kayıtlarda yapıldığını bulamadım |
| C3 | Faz 2 ↔ 3 DLL regresyonu | Claude | 🔄 | — | HANDOFF 148: 36/36 bit-bit (BTO/ATO); YAKO/yörünge etkisi AÇIK |
| C4 | V3 ETABS final doğrulama (Ö1) | IA + Claude | ⬜ TEYİT YOK | belirsiz | `PROJECT_STATE.md` "Açık: V3" yazıyor; güncel durumunu bulamadım |
| C5 | ❓ IA kararı: "ATO tek boyutta kalsın" notu (hakemler sonuca bağlı seçim saydı) | IA | ❓ | — | Ö3'te tüm-boyut ana seri olarak kullanıldı; Ö1 için ana seri kararı yazılı olmalı |
| C6 | Makale §3.4: Tablo 13–17, Şekil 7, best-known referansı | Stylist | ⬜ | 1–2 gün | C2, C4, C5 sonrası |

## D. Ortak kapılar (üç örnek)

| # | İş | Sorumlu | Durum | Süre | Not |
|---|---|---|---|---|---|
| D1 | S2 (SFRC deney kıyası): C30 adayı Pająk & Wandzik 2021, yazar verisi talebi; karar 2026-12-08, kapanış 2026-12-15 | IA + Claude | ⬜ | ≈ 10 gün (takvim) | Kapanmazsa sınırlama cümlesi (`01_Literature/S2_SEARCH_REPORT.md` §5) |
| D2 | V5: üç örnek için formüllü Excel, IA kontrolü (AGENTS kural 2) | Claude + IA | ⬜ | A9, B3 ve Ö1 satırları ile birlikte | `Maliyet_Metraj.xlsx` (Ö3, Ö2 satırları henüz yok) |
| D3 | Tüm sonuçlar için iç + dış hakem turu, sonra IA onayı | Claude + IA | ⬜ | 2–3 gün | AGENTS kural 10 |
| D4 | ACI/TS 500 kontrol hesabı (Ö1 final optimum), ±%20 ölü yük, ACI rüzgâr varyantı | Claude | ⬜ ❓ | belirsiz | `DUZELTME_KAYDI.md` açık madde 6; yapılacaksa Yöntem güncellenir |

## E. Metin ve teslim

| # | İş | Sorumlu | Durum | Süre | Not |
|---|---|---|---|---|---|
| E1 | Anti-AI düzeltmesi: Yöntem | ST/IA + Claude | 🔄 | — | `ANTIAI_DENETIM_RAPORU.md`; docx yeniden derleme IA işi |
| E2 | Anti-AI düzeltmesi: Bulgular, Tartışma, Sonuç, Özet | Stylist | ⬜ TEYİT YOK | 1–2 gün | Bulgular yer tutucuları dolunca |
| E3 | Şekil 1–7 (Şekil 1 ve 2 aynı yer tutucu dosya) | ST/başka ajan | ⬜ | 2–3 gün | `ANTIAI_DENETIM_RAPORU.md` G3, B7 |
| E4 | Tablo 7–17 yer tutucuları, denklem/Çizelge/Şekil numaralaması, metin içi atıflar, OMML | Stylist + Critic | ⬜ | 1–2 gün | AGENTS kural 5; T1.2, T1.3 |
| E5 | APA 7 kaynakça, metin ↔ liste eşleşmesi; ÇŞİDB künyesi; Phan ve Phan (2026) tam metin; SedaDoktora2 atfı | Stylist + Literature | ⬜ | 1 gün | `DUZELTME_KAYDI.md` açık madde 5 |
| E6 | Yazar kararları ✱: başlık, yazar sırası, çıkar çatışması, YZ beyanı, finansman, teşekkür | IA/ST | ❓ | — | `DUZELTME_KAYDI.md` açık madde 3 |
| E7 | Veri erişimi: depo adresi, lisans, CSV paylaşımı | IA | ❓ | — | `DUZELTME_KAYDI.md` açık madde 4; sahte URL yazılmadı |
| E8 | Çatı yükü kaynağı (Ö1; "varsayılmıştır" biçiminde yazıldı) | IA | ❓ | — | `ANTIAI_DENETIM_RAPORU.md` Codex #1, A3 |
| E9 | *Structures* şablonu, son İngilizce okuma, gönderim paketi | Stylist + IA | ⬜ | 1–2 gün | Tüm kapılardan sonra |

---

## Kritik yol (tahmin)

**Ö3 hattı:** A5 (5 saat) → A6 (½ gün) → A7 (1–2 gün; karar A7 önce) → A8 (1–2 gün) → A9 (1 gün) → A11 (½–1 gün) = yaklaşık **6–9 iş günü**.
**Paralel yürüyenler:** Ö2 (B2–B4) ≈ 2–3 gün; Ö1 kalanları (C2–C6) süresi belirsiz, en büyük belirsizlik bu hat; S2 takvimi (D1) 2026-12-15'e bağlı; metin işleri (E3, E5, E6, E7) bu analizlerden bağımsız.
**Genel tahmin:** analiz tarafı **2–3 hafta**; belirsizlik payı yüksek (her kapı yeni bir soru çıkardı). Gönderim (E9) en erken D1, D3 ve tüm V3'ler kapandıktan sonra.

## IA'nın önümüzdeki günlerde vermesi gereken kararlar (sırayla)
1. **A7:** V3 hold-out'ta "≥ 3 gerçek optimum" ölçütünün Ö3 için karşılanışı (yukarıdaki seçenekler).
2. **C5:** Ö1 için BTO/ATO ana serisi (tüm-boyut mu, tek-boyut mu).
3. **D4:** ACI/TS 500 kontrol hesabı ve ±%20 ölü yük yapılacak mı.
4. **E6, E7:** başlık, yazar sırası, YZ beyanı, veri erişimi.
5. **Ö1 C2/C4:** bu satırların güncel durumunun teyidi (kayıtlarda bulamadım).
