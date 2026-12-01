# PCR-28e — E412 çevrimdışı ölçümü (2026-11-25; TASLAK, Critic + IA onayı yok; makale bulgusu değil)
Tam tablolar: `analysis_output.md`. Araç: `03_Code_Execution/tools/ex1_pcr28e_analyze.py`; program kopyası `program_work/Ex1B3E412/` (FemRcModelE412.dll cabfdc9f…; FemCore 8da9dfd2…, RcCore 14f84b75… donmuş dizinle aynı). ETABS açılmadı; ETABS sayıları mevcut B3 günlüklerinden yeniden okundu. Üretim programı, kapı eşiği, donmuş DLL'ler değişmedi. Eski B3 KALDI sonuçları korunur; düzeltilmiş hesap yalnız yan sütunda açıklayıcı varyant.
Varyantlar: V0 grup kuralı+E411 (taban), V1 kiriş kuralı+E411, V2 grup kuralı+E412 zarfı, V3 kiriş kuralı+E412 zarfı (`--jt legacy`). V0 ↔ donmuş DLL: 863 tasarımda 0 fark.
## Ölçülenler (863 tasarım)
- Maliyet Δ = 0 TL (863/863, tüm varyantlar); sargı aralığı 3 452 grupta değişmedi; ezilme g en büyük −0,543.
- Vc=0 grubu: E411 ile 484/3 452, E412 ile 3 452/3 452 (karar 2 968 grupta farklı). Gereksinim artışı V3/V0 medyan 1,94×, maks 3,18×; aralık sabit → donatıya yansımıyor.
- B3 oranı 863 için ölçülemez (ETABS gereksinimi yok). Kampanya yeniden koşulmadı; "kampanya etkilenmedi" yazılamaz.
## 22 ETABS tasarımı (tasarım içi en küçük grup Av/s oranı, dört birleşim)
V0 0,308 (R06) · V1 0,377 (R05) · V2 0,814 (SC1) · V3 0,939 (SC1). O1-P: V0 0,332 → V3 0,973. Kiriş düzeyi V3: 0,937–0,971 (B3_REPORT §4 H-ENV ile aynı yazarın iki gerçeklemesi, bağımsız değil).
ETABS ham Av/s ÷ sağlanan (sargı): 0,419–0,808 → sağlanan ≥ 1,24 kat; koruma dayanımdan değil detay aralığından (B2b ≤ 0,81). Lifli 6 tasarımda ETABS lif katkısını bilmez.
## Sınırlar
"Üretim Vc=0 kararı yalnız E411" kod okumasıdır; ETABS kuralı doğrulanmadı. Kalan %3–6 fark (Vc 0,1661, fyt 413,69) kaynaksız. Varyantlı arama koşulmadı (AÇIK). Orta bölge, JT, SCWB, kolon, 18.6.5.2 kapsam dışı.
Yasak: "kampanya etkilenmedi", "B3 çözüldü/geçti", "program ETABS ile uyuşuyor", "ETABS bu kuralı uyguluyor".
