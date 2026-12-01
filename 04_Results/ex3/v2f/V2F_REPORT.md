# Ö3 V2f raporu: ucuz FEM/ETABS testleri, ERRATA, max kuralı, GATES_V5 taslağı, N2 v2 (2026-11-23)

**Etiket:** İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. Girdi: `Review_Round_Ex3_V2e_ic.md`, `_dis.md`, V2e çıktıları. **Bu tur teşhistir: "doğrulandı" denmez, kurallar donmadı, N2 ETABS koşusu YAPILMADI, hiçbir sayı makale bulgusu değildir.** Git yok. Donmuş dosyalar (GATES_FROZEN/V3/V4, T1 DLL 8ddbb862…, T2 DLL f4f8ab4c…, çekirdek DLL'ler, V2E_REPORT/TABLES, V2d dosyaları) DEĞİŞMEDİ; yeni iş ayrı kopya/yeni dosya. Etiketler: ETABS-DOĞRUDAN, FEM, HESAP, ÇIKARIM, AÇIK.

**Çalışma kararları (hakemlerin ortak görüşü):** ph/8 AÇIK; 2^8 FEM'e eklenmez (ek materyal duyarlılığı); T2-1b KODLANMAZ (Vu iki sütun, post-processing); max(program, ETABS) yalnız raporlama/telafi, iki maliyet ayrı, "optimum" denmez.

## 0. Özet

| Görev | Sonuç | Etiket |
|---|---|---|
| (1) ERRATA | `v2e/V2E_ERRATA.md`, 14 madde (Av/s PL 1,0'da 12/144 arttı; G11 0,35/0,4 verisi yoktu, 273,0 teyit; istasyon düzeyinde PL ≤ 0,4 etkili; "kombinasyon-bağımsız" yanlış; F642df/ALL T için yanlış; Av,min'de 420; "çürütüldü" tek geometri; "çözdü" → kısmen) | ETABS-DOĞRUDAN, FEM |
| (2a) NoNonSwayExemption maliyeti | 10 V2d tasarımı sabit x: maliyet 8/10'da aynı; mid ve n1'de +11 721 TL (+%2,2 / +%2,5; kolon donatı sayısı artıyor); T değişmedi; kolon D/C maks 0,97–0,99'a çıkıyor, uygun kalıyor. 16 başlangıçlı yerel inişte maliyet değişmedi | FEM |
| (2b) ETABS (P, M) → program kapasitesi | program D/C, ETABS ratio'sunun **1,023–1,069 katı** (6 satır): kalan fark kapasite tarafında | ETABS-DOĞRUDAN + FEM |
| (2c) P75 | ETABS Mu(PatLLF) modeli kuruldu ve ön yazılı tahminler tuttu (0,42, 0,48, 0,40, 0,35); mekanizma AÇIK | ETABS-DOĞRUDAN + ÇIKARIM |
| (2d) F642 dd | taslak kodlama (kopya): M3(+) ve T kapsaması 1,000'e çıktı; maliyet +%0,02–0,03 (sabit x); kapalı bayrak = T2 20/20 | FEM |
| (3) MAX_RULE | `v2e/MAX_RULE.md` | belge |
| (4) GATES_V5 taslağı, N2 v2 | `v2e/GATES_V5_DRAFT.md`, `v2e/N2_PLAN_v2.md` (N2-E, N2-F sınıfları) | belge |

## 1. Araç ve kayıt

Yeni kopyalar (hiçbiri donmuş kaynağı değiştirmedi): `program_work/Ex3ModelT2N` (+`Ex3DumpT2N`; bayrak `ColumnCheck3D.NoNonSwayExemption`, varsayılan False), `Ex3ModelT2D` (+`Ex3DumpT2D`, `Ex3PatAciD`; `RcCombos3D.IncludeDD`, varsayılan False), `Ex3ColCap`, `EtabsEx3Dg` (EtabsEx3Df kopyası + `--beamtab`; zincir `run_v2f.sh`). Betikler: `tools/v2f_errata_check.py`, `v2f_vu_two_columns.py`, `v2f_p75_mu.py`. DLL ve EXE SHA-256'ları `SHA256SUMS.txt`. ETABS 22.6.0.4035, tek örnek, seri; tasarım n1 (hold-out değil) ve mid.

## 2. FEM-only ve ETABS-çıktılı ayrıştırmalar

**(a) NoNonSwayExemption (`noex/NOEX_TABLE.md`).** Bayrak kapalı = T2 ile 20/20 dosya bayt-bayt aynı. Bayrak açık: kolon D/C maks ör. n1 C2 0,972 → 0,733 (donatı artınca), diğerlerinde 0,90–0,94 → 0,95–0,99; g1/g6 uygun kalır. Maliyet etkisi yalnız mid ve n1'de (+11 721 TL), çünkü kolon çubuk sayısı artıyor. Yerel iniş (tek-değişken azaltma, tohum 7242, **global optimum değil**; V2d tohumu bilinmediği için V2d sonuçlarıyla aynı değil): 16 başlangıçta son x ve maliyet açık/kapalı aynı (en iyi 461 899,4 TL). Sınırlama: kampanya (YAKO/BTO/ATO) bu bayrakla koşulmadı; optimum maliyetteki etki bilinmiyor. "Kampanya maliyeti değişmez" denmez.

**(b) Talep/kapasite (`colcap/colcap.csv`).** ETABS PMM Envelope (P, MMajor, MMinor; δns ve e_min dahil) programın `DcrWithEffects` (d = 1) fonksiyonuna verildi. Program D/C ÷ ETABS ratio: mid E17 alt 1,023, üst 1,033; mid E15 alt 1,065, üst 1,069; n1 E13 alt 1,051, üst 1,053. Değerler muafiyetsiz `colnoex` sütunuyla aynı (0,4874; 0,8846; 0,8807) → muafiyetsiz varyanttaki kalan fark **tamamen kapasite tarafıdır**; talep tarafı kapandı. Muafiyetli varyantta kritik satır oranı 0,993: talep eksikliği (−%2,3…6,5) ile kapasite fazlası (+%2,3…6,9) birbirini götürüyor (ÇIKARIM). Kapasite farkının nedeni (φ geçişi, çubuk yerleşimi/örtü, Pn,max, radyal D/C tanımı) **AÇIK**, 3 kolon/6 satır, tek tasarım. ETABS tablo ratio'su 3 hane yuvarlı (üst uç).

**(c) Kesme Vu iki sütun (`vu/VU_TWO_COLUMNS.md`, kod yok).** n1 E21, Av,min üstü 9 uç satırı: formül(ETABS sabitleri, Vu uç) ÷ ETABS Av/s = 0,9996–0,9998; formül(Vu x = d'de) ÷ ETABS = **0,899–0,941**. Vu(d)/Vu(uç) = 0,965–0,971. Yalnız BG1 (b = 250, h = 450), grup zarfı yok. E27 (BG2) bu betikte yok.

**(d) F642 dd (`dd/DD_TABLE.md`).** `IncludeDD` açık: gravite kombinasyonu 23 → 43. Program/F642dd min oranı: M3(+) 0,984–0,993 → 1,000; T 0,916–0,999 → 1,000–1,018; program/F642df ≥ 1,000 korunur; program/ALL M3(+) 0,963–0,970 → 0,969–0,977. Sabit x maliyet +%0,021–0,027 (8/10 tasarım; big ve min aynı); mid T 0,1631 → 0,1657 (g5 cezası; uygunsuz sınıf). Kapalı = T2 20/20. DLL'e girmedi; karar K4 IA'da.

## 3. P75 (ETABS, n1, 8 kombinasyon, PatLLF 0, 0,35, 0,40, 0,42, 0,45, 0,48, 0,50, 1,0; `p75/P75_MU_TABLE.md`)

ETABS "Concrete Beam Flexure Envelope" Mu: PL 0'da G01 E21 Middle Mu = 96,671 kN·m = FEM istasyon momentiyle birebir (ETABS-DOĞRUDAN + FEM). PL arttıkça ETABS **tasarım momentini kombinasyon momentinin üstüne çıkarıyor**:

| PatLLF | 0–0,42 | 0,45 | 0,48 | 0,50 | 1,0 |
|---|---|---|---|---|---|
| G01 E21 Mu orta (kN·m) | 96,671 | 98,134 | 101,454 | 103,667 | 159,000 |
| As (mm²) | 697 | 708 | 734 | 751 | 1 200 |
| ön yazılı tahmin | 96,671 | 98,132 | 101,452 | 103,665 | 159,000 |

- **Model (ÇIKARIM, uyum ETABS-DOĞRUDAN):** `Mu(p) = max(M_komb, D0 + K·p)`, D0 = 48,33, K = 110,67 kN·m (0,45/0,5/1,0'dan uydurma); 0,48'de tahmin tuttu (fark 0,002), 0,35/0,40/0,42'de değişmez tahmini tuttu. Eşik p0 = 0,437 (G01 E21 orta). Eşik eleman/yüze bağlı: G01 E27 orta 0,42'de zaten artıyor (54,938 → 55,147), G02 E21 0,45'te.
- **FEM karşılaştırması:** D0 ≈ FEM 1,2D orta momenti (48,06; fark %0,6). K ≈ **1,92 × (FEM 1,6L'nin pairY1 deseni artışı, 57,62)** = 110,64 (fark %0,03); 1,92 = 1,2 × 1,6 sayısal rastlantı olabilir, **neden AÇIK**. Uç bölgede (End-I alt) aynı kalıp (ΔM doğrusal, eğim 41,1) var ama FEM deseniyle işaret/desen eşlemesi kurulmadı.
- **Dış hakemin "1,2D + 1,6L + p·1,6L" hipotezi (G01 üstüne ek) DÜŞTÜ:** Mu(0,5) − Mu(0) = 6,99 kN·m; ek yük hipotezi 0,5 × 48,6 ≈ 24 verirdi, ve artış 0,437'ye kadar sıfır (eklemeli değil, max-yapılı).
- **p = 1,0'da Mu = 159,0, FEM'deki 2^8 tüm-desen üst sınırından (106,08) %50 büyük** (program 105,41); p = 0,75 için model 131,3 (As 970,4 ile uyumlu; +%24). Yani ETABS'in PatLLF momenti, aynı faktörlü yüklerin hiçbir ACI deseninin elde edemeyeceği düzeyde (FEM ↔ ETABS-DOĞRUDAN). Bu "ETABS yanlış/çift sayım" demek **değildir**; ETABS'in ACI 6.4.3.3 yorumu ve mekanizma AÇIK.
- G10 E21 orta (zaten desen kombinasyonu) 0,5'e kadar 105,409 sabit, 1,0'da 159,0; G05, G11 hiç değişmez (kirişi yükleyen canlı desen yok, ÇIKARIM). G02 E21 p = 1,0 değeri (103,667) G01'in p = 0,5 değeriyle aynı: K kombinasyonun canlı yük kümesine bağlı.
- İstasyon düzeyinde PL ≤ 0,4'te değişim (V2E_ERRATA #3) bu modelle tutarlı (`M_D(x) + pK(x)` küçük M_komb(x) olan istasyonlarda erken baskın; ÇIKARIM).
- G11 E21 (273,0) ve G05 E21 (304,2) PL 0,35 ve 0,40'ta (8 kombinasyonla) teyit edildi.
- Av/s: PL 1,0'da 12/144 anahtarda arttı (ERRATA #1).
- Sınırlama: tek tasarım, tek kiriş seti (E21 ana), ETABS 22.6.0.4035. **Mekanizma bilindi denmez.**

## 4. max kuralı, GATES_V5 taslağı, N2 v2

`MAX_RULE.md` (grup × yüz; P00 ve P00 ∪ P75 iki sütun; ETABS yeniden kontrolü; C_prog / C_max ayrı, "optimum" yok; kolonlar kapsam dışı). `GATES_V5_DRAFT.md`: iki sütun (A ACI-varsayılan, B ETABS-hizalı), CD3 iki yönlü (≥ 0,95 ve ≤ 1,10, satır eşlemeli), CD1 boş-geçiş uyarısı, V5-KESME, V5-MAX, V5-BOŞ, dörtlü SHA (kod, GATES_V5, **gate betiği**, ETABS), ELENENLER; **dondurulmadı** (K1–K7 IA kararı, betik yazılmadı). `N2_PLAN_v2.md`: N2-E (P75-öncelikli iç aks, iki sıra, alt yüz marjı ≤ 1,10), N2-F (Av,min üstü kesme baskın), 7 tasarım "kapsama" dili, önkoşul listesi. v2d/N2_PLAN.md baytları değişmedi. N2 adayı üretilmedi, ETABS N2 koşulmadı.

## 5. Yapılabilir / yapılamaz

| Yapılabilir | Yapılamaz |
|---|---|
| "ETABS PatLLF > 0'da tasarım momentini kombinasyon momentinin üstüne çıkarıyor; n1 G01 E21 orta için Mu = max(M, 48,33 + 110,67 p) 4 ön yazılı tahmini tuttu" | "P75 mekanizması bilindi"; "ETABS çift sayıyor/yanlış"; "program P75'te güvenli" |
| "p = 1,0 Mu'su 2^8 desen üst sınırını aştı (159,0 vs 106,08, n1 E21)" | genel bir oran/eşik (tek tasarım) |
| "ETABS PMM (P, M) programın kapasitesine verilince program D/C ETABS'in 1,023–1,069 katı; muafiyetsiz kalan fark kapasite tarafı" | "CD2 çözüldü"; "kolon D/C ETABS ile doğrulandı"; kapasite farkının nedeni |
| "Vu(d) ile formül Av/s'i ETABS'in 0,90–0,94'ü (n1 E21, 9 satır)" | "program kesmesi ETABS'ten %9 düşük" (grup zarfı yok) |
| "NoNonSwayExemption açık: sabit x maliyet 8/10 aynı, 2/10 +%2,2–2,5; yerel inişte değişmedi" | "bayrak kampanya maliyetini değiştirmez" |
| "dd varyantı M3(+) ve T kapsamasını 1,000'e getirir; sabit x +%0,02–0,03" | "ACI 6.4.1/6.4.2 eşdeğerliği doğrulandı" |
| "max kuralı ve iki maliyet yazılı; GATES_V5 taslak" | "kurallar donduruldu"; "N2 başladı"; "C_max optimumdur"; "ETABS ile doğrulandı" |

## 6. Açık kalanlar / IA kararları

K1–K7 (GATES_V5_DRAFT §0): özellikle `NoNonSwayExemption` DLL'e girsin mi, dd varyantı girsin mi; kampanya duyarlılığı (bayrak açık YAKO/BTO/ATO) istenirse ayrı iş; kolon kapasite farkı nedeni; PatLLF K'nın FEM karşılığı; `v5_gate_table.py`; N2 aday üretimi (IA onayı, kural 10).

## 7. Dosyalar

`04_Results/ex3/v2f/{V2F_REPORT.md, noex/, dd/, colcap/, vu/, p75/, etabs/, SHA256SUMS.txt}`; `04_Results/ex3/v2e/{V2E_ERRATA.md, MAX_RULE.md, GATES_V5_DRAFT.md, N2_PLAN_v2.md}`; kaynak ve araçlar §1.
