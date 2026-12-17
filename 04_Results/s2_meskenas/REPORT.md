# REPORT.md: S2 Meskenas vd. (2021) kısmi karşılaştırma (2026-12-15)

Statü: ek materyal adayı; ana metne giriş yok; Critic + IA bekler. **"S2 kapandı" ve "model doğrulandı" denmez.** Ön kayıt: `S2_MESKENAS_PREREG.md` (SHA-256 `2e8cf881fc9fb0787c26b05d8887f05e2a750310bce572d9c56d9e629f8a72ae`, mühür `SHA256SUMS_prereg.txt`). Mexp (Şekil 8'den okuma) ön kayıttan önce yapıldı; model sonuçları ön kayıttan sonra üretildi. Bantlar ve konfigürasyon sonradan değiştirilmedi.

## 1. Yöntem
Programın gerçek `RcCore.SfrcBeam.Flexure` rutini (dondurulmuş `RcCore.dll`, SHA-256 `14f84b7552de4020dd653cde19a5e7ccf258b0afa491f6f0be476751a6bdbeef`, çalışma kopyası aynı özet); sürücü `S2Meskenas_Program.vb`; γ = φ = 1; ANA = Linear, lcs = 0,7h = 210 mm; girdiler `s2_inputs.csv` (Tablo 3/4/6, Mexp Şekil 8). Çıktılar: `s2_model_raw.csv`, `_fr0.8.csv`, `_fr0.6.csv`; analiz `s2_analyze.py` → `s2_results.md` (tüm varyantlar, satır satır).

## 2. Özet (ANA: V-A, fR ×1,0, Mexp okunan)
| Kapı | Sonuç |
|---|---|
| G0 (3 PC, R ∈ [0,93; 1,07]) | **KALDI** (2/3): S1-PC1 R = 0,682; S2-PC1 0,995; S3-PC2 1,024 |
| G1a (8 FRC her biri R ∈ [0,90; 1,10]) | **KALDI** (3/8; R 0,763–1,193) |
| G1b (ortalama R ∈ [0,95; 1,05]) | geçti (0,986), ama Seri 1'deki R ≈ 0,76–0,79 ile Seri 3'teki R ≈ 1,16–1,19 birbirini götürür |
| G1c (CoV ≤ %5) | **KALDI** (%18,2) |
| G2a (lifli |R−1| < lifsiz-referans) | geçti (0,153 vs 0,163) |
| G2b (8 kirişte ΔMmodel/ΔMexp ∈ [0,5; 1,5]) | **KALDI** (4/8; oranlar 0,07–0,81) |
| G3 (işaret) | ort R(PC) = 0,900 (−%10,0); ort R(FRC) = 0,986 (−%1,4) |

G0 kalmıştır; ön kayıt kuralı gereği **FRC karşılaştırması yorumlanamaz**. Varyantlarda (lcs 100/200, rijit-plastik, fR ×0,8/×0,6, Mexp ±1 ve +2,36 kN·m) G0 hiçbirinde geçmedi (en iyi 2/3, öz ağırlık eklenmiş varyantta 1/3); G1c ve G2b hiçbir varyantta geçmedi.

## 3. Okunacak yerler (olduğu gibi)
- **Seri 1 (ρ = %1,0, fy = 559–632 MPa):** ölçülen Mu (83–106 kN·m) modelin eğilme kapasitesinin (122–134 kN·m) %21–32 altındadır (R = 0,68–0,79). Elle kontrol: As·fy·(d − a/2) ≈ 755 mm² × 632 MPa × ≈0,256 m ≈ 122 kN·m (model bunu yeniden üretir). Okunan Mexp'i açıklayan olası bir neden metinde BULUNAMADI: göçme biçimi (eğilme/kesme) raporlanmamış; Şekil 8'de eğri akma platosu göstermeden son bulur. Kirişlerin donatı akmasıyla eğilme kapasitesine ulaştığı **doğrulanamadı**; bu nedenle Seri 1 için R, modelin hatası olarak da yorumlanamaz.
- **Seri 2 ve 3:** lifsiz kirişlerde R = 0,995 ve 1,024 (G0 bandında). Lifli kirişlerde R = 1,02–1,10 (Seri 2) ve 1,16–1,19 (Seri 3): model ölçülen momenti **düşük** hesaplar (muhafazakâr yön); lifsiz-referans modeli (fR = 0) R0 = 1,14–1,22 verir, yani lif terimi farkın bir kısmını kapatır.
- **Lif artışı:** modelin ΔM'si ölçülen ΔM'nin 8 kirişin 8'inde altındadır (oran 0,07–0,81; 0,5 altında 4 kiriş). Seri 3'te (fiber tipi 2, ρ = %0,3) oran 0,07 ve 0,27'dir. Bu, modelin ölçülen lif artışını bu seride **düşük** hesapladığını gösterir; nedeni (fR ortalama/karakteristik farkı, okuma belirsizliği, lif–donatı etkileşimi) ayrıştırılamaz.
- **Okuma belirsizliği:** Mexp ±1 kN·m kaydırması R'yi ±%1 değiştirir ve G0/G1c sonucunu değiştirmez.
- **Kapsam:** tek veri kümesi (iki lif tipi, kancalı), h = 300 mm, b = 280 mm, fc 48–65 MPa, pozitif monotonik eğilme; kesme, sarılma, sismik ve çerçeve davranışı sınanmaz; Mu'nun şekilden okunması ve fR'nin ortalama kabulü belirtilmiştir.
- Sonuç dili: "bu veri kümesiyle ön kayıtlı bantlarla uyum gösterilemedi; Seri 1'de ölçülen Mu modelin eğilme kapasitesinin altındadır (göçme biçimi raporlanmamış), Seri 2 ve 3'te lifli kirişlerde model ölçülenden düşüktür". Yasak cümleler PREREG §7.

## 4. Makaleye ilişkin not (uygulanmadı; IA kararı)
Sonuç bölümündeki "kesit modeli ... eğilme deneyiyle karşılaştırılmamıştır" cümlesi bu çalışma sonrası yeniden yazılmalıdır (Meskenas 2021 karşılaştırması yapıldı, G0 geçmedi); metne giriş Critic ve IA onayı sonrasıdır.

## 5. Dosyalar
`S2_MESKENAS_PREREG.md`, `SHA256SUMS_prereg.txt`, `s2_inputs.csv`, `digit.py`, `fig/f8-001.png`, `fig/p-07.png`, `fig/p-08.png`, `S2Meskenas_Program.vb`, `S2Meskenas.vbproj`, `s2_model_raw*.csv`, `s2_analyze.py`, `s2_results.md`, `SHA256SUMS.txt`.
