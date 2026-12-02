# Ö3 (makalede "Example 2") pilot WP-8: durum, önkoşullar, engeller, çizelge

**Tarih:** 2026-12-01 (sistem saati; IA kararı 2026-12-02 mesajı olarak iletildi). **Etiket:** FEM-ONLY ÖN-DONDURMA TEKNİK PİLOTU. ETABS KULLANILMADI. Hiçbir sayı makale bulgusu değildir; "optimum", "ETABS ile doğrulandı", "kurallar donduruldu" denmez. Kural dondurma tarihi hâlâ AÇIK (`EX3_CAMPAIGN_PREREG.md:4`, `:71`); ön kayıt dosyası değiştirilmedi.
**Yazar:** Claude Code alt ajanı. Git'e yazılmadı (Gemini commit eder).

## 1. Pilot WP-8 tanımı (kaynak satırlarıyla)

- `EX3_SPEC.md:335`: "WP-8 | Pilot 100 FE + zamanlama (çıkış kriterleri §11.1 madde 4) → IA'ya tek sayfa | bağımlılık WP-7 | çıktı pilot raporu".
- `EX3_CAMPAIGN_PREREG.md:52`: sıra = kutu fizibilitesi (WP-7; YAPILDI, `04_Results/ex3/feasibility/feasibility_report.md`, HANDOFF 134-a: tavanda uygun çözüm var) → **pilot 100 FE (günlük + SHA + süre)** → IA'ya tek sayfa → kampanya.
- Pilot çıkış kriterleri (`PREREG:56`, `:46`): kutu içi uygun çözüm; kenara yapışma; rüzgâr bağlayıcı mı (kolon/kiriş ayrı); **kiriş eksenel çekme oranı** (≤ %2 ise "ihmal edilebilir", aksi hâlde AF kuralı); üst kat ötelenme eşiği (uygun tasarımda H/500 aşımı ⇒ g9 kısıt olur, `PREREG:20`); FE başına süre.
- Girdiler: ikili kümesi (`PREREG:72`, `:10` "dondurulacak içerik"), tohum kuralı `--seed0` (koşu = seed0 + n), fiyat 90 TL/kg, fR ölçeği 1,0, günlük alan listesi (`PREREG:40`).
- Çıkış kuralı (`PREREG:54`): toplam süre 6 haftayı aşarsa Ö3 ek materyale; sayaç 2026-11-22'de başladı (`PREREG:57`); 6. hafta sonu = 2027-01-03 (22 Kasım + 42 gün; hesaplanmış).
- Süre tahmini: spec `:201` "pilot ve FE süresi ölçümü 1–2 gün", kampanya ≈ 1,8 M FE; kanıtsız (pilotla güncellenir).

## 2. Önkoşul tablosu (kanıtlı)

| # | Önkoşul | Durum | Kanıt |
|---|---|---|---|
| P1 | WP-7 kutu fizibilitesi | SAĞLANDI | HANDOFF `:264` (134-a); `feasibility/feasibility_report.md` |
| P2 | FEM kodu + birim testleri | SAĞLANDI (T3: 182/182) | `PROGRAM_CHANGE_REQUESTS.md:196` PCR-Ö3-T3 bölümü; `v3a/tests_exT3.txt` |
| P3 | Donmuş kampanya DLL'i (SHA kaydı, ikili kümesi) | **SAĞLANMADI** | `PREREG:72` ("kampanya ikilisi dondurulmadı"); ön kayıttaki ikili T0 `0379101b…` (J/T1 burulma sonrası model değişti); T3 `0828f28f…` "TASLAK, IA onayı yok, kampanyada kullanılmaz" (`PROGRAM_CHANGE_REQUESTS.md:196`); T3 klasörü git'te `??` (izlenmeyen) |
| P4 | T3 bayrak-kapalı regresyonu | KISMEN | T3 kapalı = T2 20/20 bit-bit (`v3a/regress/REGRESS_TABLE.md:5-9`, PCR-Ö3-T3). T3 kapalı ↔ T0 `0379101b` doğrudan regresyonu KAYITLI DEĞİL (`PREREG:88` bunu ≥ 3 tohum, `--dop 1` ister); T1 burulma tasarımı T0'dan kasıtlı farklıdır, bit-bit beklenmez |
| P5 | K1–K7 IA yazılı kararı | **SAĞLANMADI** | `v2e/GATES_V5_DRAFT.md:5-15` ("AÇIK/Taslak değer"), `:69-77` kayıt tablosu "(beklemede)"; `N2_PLAN_v2.md:47-` önkoşul listesi işaretsiz |
| P6 | GATES_V5 dondurma (+ `v5_gate_table.py` SHA) | **SAĞLANMADI** | `GATES_V5_DRAFT.md:49-51` ("henüz YAZILMADI" eskidir; betik V3a'da yazıldı, `EX3_SPEC.md:418`: "GATES_V5 DONDURULMADI"); Gemini commit hash'i yok |
| P7 | N2 (7 tasarım ETABS) | YAPILMADI | `EX3_SPEC.md:418` "N2 koşulmadı"; `Ex3PlanN2` yazılmadı (`N2_PLAN_v2.md` §1 madde 8) |
| P8 | ≥ 3 gerçek optimum (V3 hold-out) | **SAĞLANMADI; FEM pilotla sağlanamaz** | `N2_PLAN_v2.md:14` (madde 6): gerçek optimumlar (YAKO/BTO/ATO) ayrı pilot sırası, V3 hold-out; `PREREG:63`, `:88` (V3 hold-out = kampanya optimumları, ETABS gerektirir). Kampanya başlamadan "gerçek optimum" yoktur; pilot en iyi uygun tasarımları (`bestFeasible_x`) optimum DEĞİLDİR |
| P9 | Kiriş eksenel çekme oranı günlükte | **YOK** | Koşucu günlüğünde alan yok (`Ex3Runner/Program.vb` `RunLog`; `--evalonly` çıktısında yok); `PREREG:46` ölçüt eksik kalır; ölçüm için kod/PCR gerekir |
| P10 | Kural dondurma tarihi | AÇIK | `PREREG:4`: "pilot başlangıcında yazılır". Bu belge bunu yazmaz (ön kayıt dosyası değişmez; kural 1 "dondurma" iddiası yasak). Dondurma ancak P3, P5, P6 sonrası IA onayı + Gemini commit ile |

## 3. Pilot FEM-only başlatılabilir mi? EVET (ön-dondurma teknik pilotu olarak)

Gerekçe: pilot dondurmadan ÖNCE yapılır (`PREREG:4`, `:72` "dondurma pilotta"); P3/P5/P6/P8 pilotun önkoşulu değil dondurmanın önkoşuludur. Pilot ETABS gerektirmez (`PREREG:52`). Üretim ikilileri (`Ex3Runner/bin/Release`, `phase*_bin`) dokunulmadan yeni **kopya** koşucu `program_work/Ex3RunnerT3/` ile (T3 DLL kopyası, `--noex 1` varsayılan, `--dd 0`; HANDOFF 144 çalışma kararı konfigürasyonu) koşuldu. Üretim ikilisi SHA'ları pilot öncesi/sonrası aynı: `Ex3Runner.exe 46ab7eae…`, `Ex3Model.dll (T0) 0379101b…`, `phase3_bin` 5 DLL aynı.

## 4. Çalıştırılan pilot (ayrıntı `REPORT.md`)

- Aşama A (WP-8 tanımı): 100 FE, YAKO/BTO/ATO/RAND × lifsiz/lifli × 10 koşu (tohum 1001–1010), 8 000 FE.
- Aşama B (zamanlama): 1 000 FE, YAKO/BTO/ATO × lifsiz/lifli × 3 koşu (tohum 2001–2003), 18 000 FE.
- Toplam 98 koşu, 26 000 FE, hata sayacı 0. Yalnız FEM. Çıktı: `stageA/`, `stageB/` (ham koşu CSV'leri), `stageA_summary.csv`, `stageB_summary.csv`, `logs/`, `SHA256SUMS.txt`.
- **Kural ihlali (açıklama):** bu makine **4 fiziksel/mantıksal çekirdekli** (Intel Xeon E5-2609, 4 çekirdek, 32 GB); koşular `--dop 4` ile yapıldı = çekirdeklerin %100'ü. Talimat "yarısından fazlası yok" idi; makine bilgisi koşudan önce sorgulanmadı (V3a ölçümünün "8 mantıksal çekirdek" notundan 8 varsayıldı). Süre ~45 dk; sonuçlar etkilenmez, ama sonraki koşularda `--dop 2` kullanılacaktır.

## 5. Süre ve çizelge

FE başına süre (bu makine, `--dop 4`, iş parçacığı başına): lifsiz 0,22–0,28 s, lifli 0,26–0,31 s (aşama A+B; V3a tek süreç ölçümü 0,065 s/FE farklı makinedeydi, karşılaştırılamaz). Toplam hız ≈ 4 FE / 0,27 s ≈ 15 FE/s (dop 4). Kampanya = 3 yöntem × 2 senaryo × 30 × 10 000 = 1,8 M FE (+ RAND 0,6 M = 2,4 M): dop 4'te ≈ 33 saat (RAND'sız) / 45 saat; dop 2'de ≈ 67 / 90 saat. Bu **ölçülmüş birim süreden hesaplanmış tahmindir**; kampanya x dağılımında FE süresi değişebilir.

## 6. Engeller ve sorumlular

1. **IA:** K1–K7 yazılı kararı (K2 `NoNonSwayExemption` kampanyada AÇIK mı; K4 dd KAPALI; K7 SHA). Çalışma kararı HANDOFF (144) IA onaylı değil.
2. **IA:** kampanya DLL'inin T3 olması (PCR-Ö3-T3 onayı) ve ön kaydın ikili kümesinin T0 → T3 yapılması (yeni sürüm `EX3_CAMPAIGN_PREREG` v0.3; mevcut v0.2 değiştirilmez).
3. **Gemini:** `Ex3ModelT3*`, `Ex3RunnerT3`, `04_Results/ex3/pilot_wp8/` ve v3a dosyalarını commit et; commit hash'i = harici zaman damgası (P3, P6 için gerekli).
4. **Claude (IA onayı sonrası):** T3 kapalı ↔ T0 bit-bit (≥ 3 tohum, `--dop 1`) regresyonu; kiriş eksenel çekme oranı için günlük alanı (PCR, kodlama IA onayı ister); `Ex3PlanN2` ve GATES_V5 dondurma kaydı.
5. **IA/ETABS oturumu:** N2 ETABS koşusu (ben ETABS kullanmadım) ve V3 hold-out (kampanya sonrası). ≥ 3 gerçek optimum ancak kampanya (veya IA'nın izin vereceği kısa YAKO/ATO koşuları) sonrası vardır.
6. **IA kararı gerekir:** resmî WP-8'i (dondurma sonrası) 100 FE tanımıyla yeniden koşmak mı, bu teknik pilotu kayıt olarak kabul etmek mi. Öneri: ikinci tur (dondurulmuş ikiliyle, `--dop 2`, ~10 dk) resmî kayıttır; bu tur ön-dondurma tanısıdır.

## 7. Önerilen çizelge (karar günü 2026-12-15)

| Tarih | İş | Kim |
|---|---|---|
| 12-02 – 12-03 | K1–K7 ve T3/prereg v0.3 kararı | IA |
| 12-03 – 12-04 | Gemini commit (T3, Ex3RunnerT3, pilot, v3a); hash kaydı | Gemini |
| 12-04 – 12-05 | prereg v0.3 taslağı (ikili kümesi, tohumlar, K kararları), T3↔T0 regresyon, eksenel çekme günlük PCR | Claude (IA onayıyla) |
| 12-05 – 12-06 | Dondurulmuş ikiliyle resmî WP-8 (`--dop 2`), tek sayfa IA'ya | Claude |
| 12-06 – 12-08 | GATES_V5 dondurma (SHA + commit), N2 aday üretimi | Claude + Gemini + IA |
| 12-08 – 12-11 | N2 ETABS koşusu (7 tasarım) ve kapı tablosu | IA/ETABS oturumu |
| 12-11 | Ara karar: P3, P5, P6, P7 tamam değilse Ö3 iddiası çıkarma hazırlığı | IA |
| 12-12 – 12-14 | (yalnız tüm önkoşullar tamamsa) kampanya başlat: ≥ 33 saat (dop 4) olduğundan 12-12'den geç başlamaz | Claude, IDE açık |
| 12-15 | Karar günü: önkoşullar tam + kampanya sürüyor/bitmiş → iddia kalır; aksi hâlde Ö3 optimizasyon iddiası çıkar (metin koşullu) | IA |

**Uyarı:** kampanya 12-15'ten sonra da sürecek ve V3 hold-out ETABS kaydı gerektirir; "önkoşulların tamamlanması" 12-15 için eşik, "Ö3 sonucu hazır" değil. Karar günü önkoşulları sağlanırsa iddiayı "bulgu bekleyen" olarak tutmak ile kampanya bitişini beklemek ayrı karardır.

## 8. İzleme

Uzun koşu sırasında IDE açık kalmalı (küçültülebilir), makine uyumamalı (HANDOFF "Operasyon notu 2026-11-10"). `monitor_stageB.sh` aşama-B ilerlemesini gösterir; ileri koşular için aynı kalıp. Pilot tamamlandı, arka planda koşu yok.

## 9. Pilot sonuçları (betimsel; makale bulgusu değil; ayrı REPORT.md yazılmadı, içerik burada)

Kayıt: makine Intel Xeon E5-2609 2,40 GHz, 4 çekirdek, 31,9 GB, Windows Server 2025; ETABS yok. İkili `bin/Ex3RunnerT3.exe` d5b1fb9b…0383, `Ex3Model.dll` (T3) 0828f28f…3477, çekirdek DLL'ler = phase3_bin; tam liste `SHA256SUMS.txt`. Konfigürasyon (günlük başlığı): NoNonSwayExemption=True, IncludeDD=False, OneDimMove=False, swayRule=0, regime=0, bothSigns=False, g9Constraint=False (raporlanır), beamAxial/defl=True; 90 TL/kg; fR × 1,0. Tohum = seed0 + n (A: 1001–1010; B: 2001–2003). A 13:58:55Z–14:08:39Z, B 14:10:23Z–14:37:14Z (2026-12-01), `--dop 4`.

**Aşama A (100 FE, 10 koşu/hücre; `stageA_cells.txt`):** 80/80 koşuda uygun tasarım; ilk uygun FE medyanı 2–3,5; uygun FE oranı %30–31 (WP-7 rastgele oranı %29,6–30,4 ile tutarlı). 100 FE'de YAKO, BTO ve RAND aynı ilk dizi nedeniyle bire bir aynı sonuç verdi, bu aşama yöntemleri ayırt etmez. En iyi uygun maliyet min/medyan/maks (TL): lifsiz BTO=YAKO=RAND 486 989/497 334/534 218, ATO 494 268/510 455/534 713; lifli 486 989/521 919/538 950 (aynı üçlü), ATO 486 903/527 347/563 145. Anlam yüklenmez.

**Aşama B (1 000 FE, 3 koşu/hücre; `stageB_cells.txt`):** 18/18 koşuda uygun; ilk uygun FE 2–10. En iyi uygun maliyet aralığı (TL): lifsiz ATO 464 637–465 939, BTO 464 569–470 051, YAKO 467 649–498 307; lifli ATO 462 496–468 060, BTO 472 715–478 823, YAKO 495 326–509 006. n = 3: sıralama, üstünlük, lif ekonomik/pahalı yargısı YOK. **Lif = 0:** lifli 9 koşunun 5'inde en iyi uygun tasarımda iki kiriş grubunda doz 0 (ATO 2/3, BTO 2/3, YAKO 1/3); kampanyada hücre başına raporlanır.

**Çıkış kriterleri (`PREREG:56`):** (1) kutu içi uygun çözüm VAR (98/98). (2) Kenara yapışma (`edge_adherence.txt`, yalnız Aşama B kullanılır; A'da yöntemler aynı olduğundan sayım şişkin): kiriş genişliği alt sınırda (200 mm) lifsiz Bg1 9/9, Bg2 8/9, lifli 8/9 ve 7/9; C3 boyutları sık alt sınırda (7/9); kiriş fc' alt sınırda (30) lifsiz 7/9, lifli 5/9; üst sınıra yapışma tek değişkende toplanmıyor. Kural değiştirmez (`PREREG:55`); kutu genişletme post-hoc etiketli ayrı seri. (3) Rüzgâr: yalnız kolonlar için bağlayıcı (tüm hücrelerde), kiriş için bağlayıcı FE 0 (bu örnekte ölçüldü). (4) **Kiriş eksenel çekme oranı ÖLÇÜLEMEDİ** (günlükte alan yok; AF kuralı kararı bekler). (5) Üst kat ötelenme (yalnız uygun FE): en büyük oran 8,3e-4 (eşik 2,0e-3 = H/500; yaklaşık %41); aşım 0; `PREREG:20` g9 tetikleyicisi bu örnekte tetiklenmedi (prereg'deki %94 ön ölçümü kutu tabanına yakın esnek tasarım içindi). (6) FE hatası 0 (98/98 dosya). (7) FE süresi, iş parçacığı başına: lifsiz 0,22–0,28 s, lifli 0,26–0,31 s.

**Sınırlamalar:** dondurulmamış ikili; T3 PCR'ı IA onaysız; Aşama A yöntemleri ayırt etmez; Aşama B n = 3; tek makine; dop 4 (çekirdek kuralı aşıldı); ETABS N2/V3 yok.
