# REPORT.md: S2 Conforti vd. (2013) sınırlı tutarlılık kontrolü (2026-11-26)

Statü: ek materyal adayı; ana metne giriş yok; Critic + IA bekler. **"S2 kapandı" ve "model doğrulandı" denmez.** Ön kayıt: `S2_CONFORTI_PREREG.md` (SHA-256 `fc5098ca15cb26880fde28bd7de1065301152ebc07ab569451657aaaa06dc595`, mühür `SHA256SUMS_prereg.txt`, hesaptan önce alındı). Bant, girdi, konfigürasyon ve varyantlar mühürden sonra değiştirilmedi; kalibrasyon yok. Sonuçlar bantlara bakılmaksızın aynen aşağıdadır.

## 1. Yöntem ve kimlik
- Programın **gerçek** `RcCore.SfrcBeam.Flexure` rutini (dondurulmuş `RcCore.dll`, SHA-256 `14f84b7552de4020dd653cde19a5e7ccf258b0afa491f6f0be476751a6bdbeef`; kaynak `SfrcBeam.vb` SHA-256 `335187be24750b9db69b6d31a15bb1f8611bfb2ab8c886bfe3ab04e43431bf58`; kaynak ve DLL değiştirilmedi). Sürücü: `03_Code_Execution/program_work/S2Conforti/` (`Program.vb` SHA-256 `0c6ab80677aade277730549a37fddac03506956e657c1dda42f95ec46c687d46`, `S2Conforti.exe` `1e8cbb4d8380a8b69cd555bede775011eaa2cedeb45b8974cbc8cdc01b9ee372`; DLL kopyası özeti yukarıdakiyle aynı, çalıştırma sonrası da doğrulandı); kopyası bu klasörde `S2Conforti_Program.vb`.
- Girdiler: `s2_inputs.csv` (12 kiriş; PDF'ten Tab.1/3/6 ve §2.2 görüntü + metinle yeniden okundu; alt ajan çıkarımıyla birebir uyumlu). Ham model çıktısı: `s2_model_raw.csv` (80 satır). Bant değerlendirmesi: `s2_analyze.py` (Python 3.11, yalnız csv okur; modeli yeniden uygulamaz) çıktısı `s2_results.md`.
- γc = γs = γF = 1, φ = 1 (Mn); ortalama ölçülmüş girdiler (fR1/fR3 parti ortalaması; programın beklediği karakteristik fRk değil, bilerek). fc = Tab.3 fcm (küp × 0,83 kaynakta yapılmış, ek dönüşüm yok). fy = 537 MPa, d = 210 mm (yayınlanan tek değer). Basınç donatısı (MSR Ø8) ihmal; Mexp = Tab.6 Mu (= Vu·a, öz ağırlık düzeltmesi yok).
- **ANA = V-A:** Linear = True, EpsFu 0,02, wu = min(lcs·εFu; 2,5), lcs = 0,7·h = 175 mm (üretimdeki kapasite değeri). Duyarlılık: V-lcs100, V-lcs200, V-RP (rijit-plastik). Hiçbiri sonradan "ana" yapılmadı.

## 2. Özet (bantlar donmuş; satır satır)
| Kapı | V-A (ANA) | V-lcs100 | V-lcs200 | V-RP |
|---|---|---|---|---|
| G0 (4 MSR, R ∈ [0,93; 1,07]) | GEÇTİ 4/4 (R 1,013–1,066) | GEÇTİ 4/4 | GEÇTİ 4/4 | GEÇTİ 4/4 |
| G1a (8 FRC her biri R ∈ [0,90; 1,10]) | GEÇTİ 8/8 (1,002–1,061) | GEÇTİ 8/8 (0,995–1,053) | GEÇTİ 8/8 (1,005–1,063) | GEÇTİ 8/8 (1,016–1,075) |
| G1b (ortalama R ∈ [0,95; 1,05]) | GEÇTİ (1,0282) | GEÇTİ (1,0202) | GEÇTİ (1,0310) | GEÇTİ (1,0414) |
| G1c (CoV ≤ %5) | GEÇTİ (%2,15) | GEÇTİ (%2,15) | GEÇTİ (%2,15) | GEÇTİ (%2,14) |
| G2a (lifli |R−1| < lifsiz-referans) | GEÇTİ (0,0282 vs 0,1534) | GEÇTİ (0,0218 vs 0,1534) | GEÇTİ (0,0310 vs 0,1534) | GEÇTİ (0,0414 vs 0,1534) |
| G2b (4 koşulda ΔMmodel/ΔMexp ∈ [0,5; 1,5]) | GEÇTİ 4/4 (1,04–1,39) | GEÇTİ 4/4 (1,11–1,49) | GEÇTİ 4/4 (1,01–1,36) | GEÇTİ 4/4 (0,91–1,22) |
| G2c (ek koşul, veri görülmüş sonrası etiketli) |ΔR| ≤ 0,05 | GEÇTİ (0,0203) | GEÇTİ (0,0283) | GEÇTİ (0,0176) | GEÇTİ (0,0072) |
| G3 işaret: ort R(MSR) / ort R(FRC) | 1,0485 (+%4,85) / 1,0282 (+%2,82) | 1,0485 / 1,0202 (+%2,02) | 1,0485 / 1,0310 (+%3,10) | 1,0485 / 1,0414 (+%4,14) |

Her sürümde (ve ayrıca her kirişte) R > 1 olan kiriş sayısı: V-A 12/12; V-lcs100'de iki FRC kirişi R < 1 (W750 FRC35-1: 0,9988; W1000 FRC35-1: 0,9948); V-lcs200 ve V-RP 12/12 R > 1. R > 1 modelin Mexp'i düşük hesapladığını gösterir (muhafazakâr yön); G3 geçti/kaldı değildir.

## 3. Okunacak yerler ve sınırlar (olduğu gibi)
- **Lifsiz referans modeli de muhafazakârdır** (MSR ortalama R +%4,85): lif artışı (ölçülen +%8–11) model yanlılığıyla aynı büyüklüktedir; lif bileşeni lifsiz yanlılıktan **tam ayrılmaz** (dış hakem bulgusu 2, 8 ile tutarlı). Lifli modelin R sapması MSR'den küçüktür (+%2,0–4,1 vs +%4,85), yani lif artışı ölçülenden bir miktar **fazla** hesaplanıyor (V-A: birleşik oran 1,158; V-RP 1,015), hesaplanan kapasite yine de ölçülenin altındadır.
- Lifsiz-referans modeli FRC kirişleri için R0 = 1,127–1,199 verir (ort. 1,153; G1a bandını aşar), yani fR = 0 modeli lifli kirişleri %13–20 düşük hesaplar; kapı G2a bunu ayırt eder.
- Hiçbir varyantta fibre-sınırı (FibreLimited) FRC kirişlerinde tetiklenmedi (V-lcs200 MSR satırlarındaki True yalnız fR = 0 kirişler için anlamsızdır).
- Doz-yanıt (FRC25 → FRC35) ölçülmüş Mexp'te ayrışmıyor (W750 191,0 → 191,5; W1000 259,5 → 264,5) ve model her varyantta küçük bir artış verir (V-A W750 +3,0 kN·m, W1000 +3,9 kN·m); doz-yanıt doğrulaması iddia edilmez.
- Kapsam: tek veri kümesi, tek lif (50/0,8 kancalı, 25/35 kg/m³), h = 250 mm geniş-sığ kiriş, ρ ≈ %1, pozitif monotonik eğilme, ortalama dayanımlar, γ = 1; Ö1'in h = 500–800 mm, C40, kesme, sarılma/sismik, negatif moment ve çerçeve davranışını sınamaz. Etkin bağımsız lif koşulu 2 (FRC25, FRC35; iki genişlik aynı partiyi paylaşıyor olabilir). Test yaşı yok, kiriş başına fc/fy yok, Mu'da ≈ %1–2 öz ağırlık/yük belirsizliği.
- Sonuç dili (G0–G2 hepsi geçti): "tek veri kümesiyle uyumlu (kısmi karşılaştırma)". Serbest cümleler dış hakem §2.5; yasak cümleler PREREG §7.

## 4. Dış hakemin Python yeniden yapımı ile karşılaştırma notu (programın çıktısı değil, el taklidi)
Çift ortalamaları (Mexp/Mmodel) bu sürücüde (V-A=lcs175, lcs100, lcs200; ACI bloğu, hakem tablosu "ACI bloğu"/"doğrusal lcs" sütunları): W750 MSR 1,0576 (hakem 1,058); W750 FRC25 lcs100 1,0254 / lcs200 1,0370 (hakem 1,025 / 1,037); W750 FRC35 1,0120 / 1,0226 (1,012 / 1,023); W1000 MSR 1,0395 (1,040); W1000 FRC35 1,0238 / 1,0339 (1,024 / 1,034); W1000 FRC25 1,0196 / 1,0304 (hakem 1,010 / 1,020: **fark nedeni hakemin Mexp'i 257,0 almasıdır; Tab.6 çift ortalaması (262 + 257)/2 = 259,5'tir**; 257/254,50 = 1,0098 hakemin değeriyle aynı). Yani dış hakemin yeniden yapımı programın DLL çıktısını ≤ %0,1 içinde yeniden üretti; tek fark girdi okumasındadır. Hakemin "ACI bloğu" (rijit-plastik lif) sütunu bu sürücünün V-RP'siyle örtüşür (W750 FRC25 1,046 / 1,0463; W750 FRC35 1,034 / 1,0338; W1000 FRC35 1,045 / 1,0454; W1000 FRC25 1,030 / 1,0400, aynı Mexp = 257 farkı); hakemin "rijit-plastik fib bloğu" sütunu (FRC için 1,038–1,054) farklı blok tanımı kullandığından V-RP ile karşılaştırılamaz.

## 5. Kısıtlar ve kayıt
- Pająk & Wandzik: hesap yapılmadı (fy, d yok, b×h belirsiz).
- Bu rapor "model doğrulandı" iddiası değildir; yazarların Mu/Mu,fl'si bağımsız kanıt olarak kullanılmadı.
- Dosyalar: `S2_CONFORTI_PREREG.md`, `SHA256SUMS_prereg.txt`, `s2_inputs.csv`, `S2Conforti_Program.vb`, `S2Conforti.vbproj`, `s2_model_raw.csv`, `s2_analyze.py`, `s2_results.md` (tam kiriş tabloları, tüm varyantlar), `SHA256SUMS.txt`.
