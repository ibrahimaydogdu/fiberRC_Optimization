# T5b (yüksek P/Pc) ETABS turu: sonuç (2026-12-13)
Kaynak: `colsingle/t5b/lu4, lu5` (IA, 2026-12-13 13:25–13:27; ETABS 22.6.0.4035; exe SHA-256 daf46105…89d3c4; çıkış kodu 0, EXCEPTION yok, 'BITTI: 2 vaka'). Ön kayıt: `V3_HANDCALC_REPORT.md` §6b (T5b nicel ön kaydı; koşudan önce yazıldı). Büyütme = ETABS PMM momenti (Top = Bottom) / girilen M3.

| vaka | tür | P kN | lu m | öngörü δ | ETABS büyütme | sapma | ETABS D/C | D/C lu=1 m | ETABS uyarısı |
|---|---|---|---|---|---|---|---|---|---|
| 10 | T9 | 553,0 | 4 | 1,175 | 1,1750 | ≤ %0,001 | 1,2009 | 1,0387 | yok |
| 10 | T9 | 553,0 | 5 | 1,303 | 1,3033 | ≤ %0,001 | 1,3596 | 1,0387 | yok |
| 11 | T8 | 1198,2 | 4 | 1,476 | 1,4765 | ≤ %0,001 | 0,9971 (SINIR DIŞI, O/S; tasarım sonucu değil) | 0,7776 | "Delta_ns exceeds 1.4 (ACI 318-14 6.2.6, 6.6.4.5.1)" |
| 11 | T8 | 1198,2 | 5 | 2,017 | 2,0171 | ≤ %0,001 | 1,3255 (SINIR DIŞI, O/S; tasarım sonucu değil) | 0,7776 | "Delta_ns exceeds 1.4 (ACI 318-14 6.2.6, 6.6.4.5.1)" |

Sonuç (ön kayıtlı kabul bandı ±%10): dört hücrede de ETABS büyütmesi formül değerinden ≤ %0,001 farklıdır (Critic bağımsız hesabı) → ön kayda göre **"formülle tutarlı"**. İkinci eksen momenti e_min·δ ile uyumludur (vaka 11, lu 5: 58,586 kN·m = 1198,231 kN × 24,24 mm × 2,017). Overwrites tablosunda DnsMajor/CmMajor = 0 ('Program Determined'; βdns = 0 ile formül tutuyor).
**İzin verilen:** ETABS 22'nin bu 4 koşuda (C1 300×300, fc 40, tek tasarım) δns'si ACI 318-14 6.6.4.5 formülüyle (Cm = 1, EIeff = 0,4·Ec·Ig, βdns = 0) %0,001 içinde uyuşur; ETABS δns'yi e_min momentine de uygular. **Verilmeyen:** "program δns'yi ETABS ile doğruladı" (program DeltaNs'i bu turda sınanmadı), 1,26'nın nedeni δns'dir (H1 kısa kolondur), genelleme (yalnız 4 hücre, tek kesit/βdns = 0).
Bulgu kaydı: ETABS vaka 11'de lu = 4 m (δ = 1,476) ve lu = 5 m'de (δ = 2,017) 'Delta_ns exceeds 1.4' uyarısı verdi ve yine de D/C hesapladı (0,9971 ve 1,3255); ACI 6.6.4.5.1 ve 6.2.6 sınırı δns ≤ 1,4'tür, bu iki vaka sınırın dışındadır. Vaka 10 (δ ≤ 1,303) uyarısızdır.

**Sınır dışı etiketi (Critic, `Review_v3_t5b_critic.md`):** vaka 11, lu = 4 ve 5 m hücrelerinde ETABS PMM tablosunda Status = O/S ve RatioRebar boştur (lu = 1 m'de boş değildi); 'Delta_ns exceeds 1.4' uyarısı vardır. Bu hücrelerin D/C değerleri (0,9971 ve 1,3255) tasarım sonucu değil, sınır dışı (ACI 6.6.4.5.1/6.2.6, δns > 1,4) çıktısıdır ve D/C olarak raporlanmaz/yorumlanmaz; büyütme oranı (1,4765; 2,0171) ölçüm olarak geçerlidir. Vaka 10 (δ ≤ 1,303) sınır içidir.
**Ön kayıt zamanı:** ön kayıt §6b'de, koşudan önce yazıldı (bat 13:22, koşu 13:25–13:27), ancak ayrı bir dosya/commit ile mühürlenmedi; bağımsız zaman kanıtı yoktur (dolaylı: dosya zamanları). Öngörü formülü şartnamedir ama T5'te (vaka 4) sonuçlarla uyuşması görüldükten sonra seçilmiştir; bu tur doğrulama değil kapsam genişletmesidir (daha yüksek P/Pc).
