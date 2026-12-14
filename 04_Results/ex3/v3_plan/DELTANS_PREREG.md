# Program δns fonksiyonu ↔ ETABS büyütmesi: ön kayıt (2026-12-13; koşudan ÖNCE yazıldı)

**Etiket:** IA onayı 2026-12-13 ("onaylıyorum"; salt-okunur δns aracı, K1.1). Program/DLL/PCR değişmez; araç yeni bir kopyadır (`program_work/Ex3DeltaNsChk`), FEM-only, ETABS gerekmez.

**Dürüstlük notu (okunmadan önce):** ETABS büyütme değerleri T5 (`colsingle/t5/T5_OZET.md`) ve T5b (`colsingle/t5b/T5B_SONUC.md`) olarak ZATEN görülmüştür. Bu nedenle bu bir "kör ön kayıt" değildir; sınıflandırma ölçütü ve karşılaştırma kuralı sonuç hesaplanmadan sabitlenir. Ön kaydın ayrı commit'i yoktur (Gemini koşu öncesi commit edemedi); zaman kanıtı dosya zamanları ve HANDOFF (242) kaydıdır.

## 1. Test edilen fonksiyonlar (donmuş T3 DLL: Ex2Model `f7207d66…`, FemRcModel `c1a95951…`, Ex3Model `0828f28f…`)
- **F-NE:** `ColumnDesignGravity.DeltaNsNoExemption(fc, depth, width, lu, pu, βdns)` (kampanya konfigürasyonu K2 AÇIK: muafiyetsiz).
- **F-NS:** `ColumnDesignGravity.DeltaNsNonSway(fc, depth, width, lu, pu, βdns, mA, mB)` (muafiyetli; programın eski/standart yolu).

## 2. Girdiler
T5: vaka 3, 4, 6, 8, 20, 21 × lu 3/4/5 m; T5b: vaka 10, 11 × lu 4/5 m. fc = 40 MPa, βdns = 0 (ETABS Overwrite DnsMajor = 0), pu = vakanın P'si (N). Eksen: M3 → depth = h, width = b; M2 → depth = b, width = h; kesit C1 300×300, C2 b = 350, h = 300 (ETABS büyütmesiyle tutarlılığı sonradan bakılır, girdi seçimi bu ön kayıtta sabittir). Muafiyet için uç momentleri: ucun biri 0, diğeri girilen moment (ucuna yük uygulanan ankastre kolon; M1/M2 = 0 → sınır 34).

## 3. Karşılaştırma ve karar kuralı
ETABS büyütmesi (T5_OZET/T5B_SONUC'taki "büyütme" sütunu; PMM zarfı momenti / girilen moment, Top/Bottom büyüğü) ile fonksiyon çıktısı karşılaştırılır; yalnız M ≠ 0 olan eksenler (P = 0 vakası 3: δ = 1 beklenir, bilgi).
1. **F-NE** için kabul: |δ_F − δ_ETABS| / δ_ETABS ≤ %0,1 (ETABS PMM tablosu 4 ondalık, girilen moment 3 ondalık; gerçek çözünürlük ≈ %0,0002) → "F-NE, bu hücrelerde ETABS büyütmesini yeniden üretir". Hücre başına rapor edilir; havuzlanmaz.
2. **F-NS** için beklenti sınıflandırması (kabul/ret değil, betimsel): muafiyet devreye girdiği hücrelerde (lu/(0,3·depth) ≤ 34) δ = 1 → ETABS büyütmesinden FARKLI; (Critic K2: V3'teki %3,1–4,8 farkın kaynağı bu araçla SINANMADI; H1/H3 gerçek uç momentleri ve lu ile ayrıca hesaplanabilir.)
3. Vaka 11 (lu 4 ve 5 m) hücreleri ETABS'te **SINIR DIŞI** (O/S, δns > 1,4): yalnız δ'nin formül eşleşmesi raporlanır, D/C yorumu yapılmaz.
4. Tolerans aşılırsa: sonuç olduğu gibi raporlanır, nedeni aranır (tolerans değiştirilmez).

## 4. Yasak çıkarımlar
"Program δns'yi ETABS ile doğruladı" (genel), "program doğrulandı", "program ETABS ile uyumlu" (genel). İzin verilen en çok: "Ex3 DLL'indeki F-NE, 14 hücrede ETABS 22'nin δns büyütmesini ≤ %0,1 ile yeniden üretti (C1/C2, fc 40, βdns = 0, Cm = 1)". βdns ≠ 0, Cm ≠ 1, sway çerçeve ve farklı kesit/fc test edilmedi. İki taraf da aynı ACI 6.6.4.5 formülünü uyguladığından, bu bir bağımsız doğrulama değil, uygulama tutarlılık kontrolüdür.

## 5. Düzeltme notu (koşu sonrası, 2026-12-13)
§4'teki "14 hücre" sayısı yanlıştı (koşudan önce yanlış sayılmıştı). Gerçek hücre sayısı 25: T5 vaka 4/6(2 eksen)/8/20/21 × lu 3/4/5 = 18 + T5b 4 + vaka 3 (P = 0, δ = 1 beklenir) × 3 = 3 önemsiz hücre → anlamlı hücre 22. Kural (§3) değişmedi; yalnız sayı düzeltildi.

## 6. Critic düzeltmeleri (`06_Review_Audit/Review_v3_deltans_n6_critic.md`, KOŞULLU ONAY; 2026-12-13)
- **K1:** §2'deki "ucun biri 0, diğeri girilen moment (M1/M2 = 0, sınır 34)" varsayımı ETABS tek-kolon geometrisini (sabit moment; Top = Bottom PMM momenti) temsil ETMEZ. Gerçek geometri M1/M2 = −1 → program sınırı 22; lu/r ≥ 28,6 olduğundan F-NS = F-NE (25/25; `deltans_output_mAmB.csv`, SHA `456182c1…`). Ek (post-hoc) koşu; ilk koşu (mA = 0) yalnız varsayım duyarlılığı olarak kalır.
- **K3:** `DELTANS_SONUC.md` §5 öncesi sürümün SHA'sına (`8860e5d3…`) atıf yapar; güncel SHA `4ed9895b…` (§5 sonrası; kurallar aynı). "Koşudan önce yazıldı" Claude Code'un BEYANIDIR, kanıtlanamaz (git/SHA mührü yok).
- **K4:** §3.1 yuvarlama gerekçesi yukarıda düzeltildi; "< %0,001" yerine "çözünürlük içinde (≤ %0,0003)".
