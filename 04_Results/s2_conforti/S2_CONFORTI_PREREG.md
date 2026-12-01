# S2_CONFORTI_PREREG.md: Ön kayıt (hesaptan ÖNCE; mühürlenir)

Tarih: 2026-11-26. Yazan: Claude Code (IA onaylı görev). Statü: **KISMEN KARŞILANDI** adayı; "S2 kapandı" ve "model doğrulandı" denmez. Kaynaklar: `06_Review_Audit/REVIEW_LOG/Review_Round_Ex1_S2_ic.md` §5 ve `_dis.md` §2.4–2.5; girdiler bu turda PDF'ten (`Papers/1-s2.0-S1359836813001352-main.pdf`, SHA-256 `9df57f5d99f04d0b7072ebda0b5ba3df6b49b2f68d77dad55045671890ced74d`) sayfa görüntüsü ve `pdftotext` ile yeniden okunmuştur (alt ajan çıkarımına güvenilmedi). Bu dosya mühürlendikten sonra **hiçbir bant, girdi, konfigürasyon veya varyant değişmez; kalibrasyon yoktur.** Bu belgeyi yazarken model hiç çalıştırılmamıştır (hakemlerin el hesapları hariç; onlar bandı ayarlamak için kullanılmadı: bantlar iç hakem §5'ten alınmıştır, dış hakemin yalnız ek koşulu işaretli biçimde eklenmiştir).

## 1. Kirişler (12)
Eğilmeyle göçen 12 kiriş (Tab.5/6: "Flexure"): 4 MSR (lifsiz, minimum etriyeli) ve 8 FRC. Kesmeyle göçen PC kirişleri (W750 PC-1, W1000 PC-1/PC-2) **hesaba alınmaz** (Mu/Mu,fl 0,70–0,76; eğilme kapasitesi sınanmıyor).

## 2. Girdiler (ortalama ölçülmüş değerler; kaynak sayfa = dergi sayfası)
Makine okunur tablo: `s2_inputs.csv` (SHA-256 aşağıda). Birimler: mm, mm², MPa, kN·m.

| Girdi | Değer | Yer | Alıntı (≤ 25 sözcük) |
|---|---|---|---|
| h, d | 250, 210 mm (iki genişlik) | Tab.1, s.284 | "Total depth (mm) 250 250 ... Effective depth d (mm) 210 210" |
| b | W750: 750; W1000: 1000 mm | Tab.1, s.284 | "Width (mm) 750 1000" |
| As | W750: 1608 mm² (8Ø16); W1000: 2212 mm² (11Ø16) | Tab.1, s.284 | "Reinforcement area (mm2) 1608 2212" |
| fcm (silindir, 0,83 Rcm) | PC-MSR 40,5; FRC25 38,0; FRC35 36,9 MPa | Tab.3, s.284 | "(fcm = 0.83Rcm)" ; "from which the cylinder compressive strength was analytically calculated" |
| fR1, fR3 (EN 14651, parti ort.) | FRC25: 3,01 / 2,99; FRC35: 3,52 / 3,62 MPa | Tab.3, s.284 | "fR,1 (MPa) – 3.01 3.52" ; "fR,3 (MPa) – 2.99 3.62" |
| fy | 537 MPa (Ø16, ölçülmüş) | §2.2, s.284 | "537 MPa and 630 MPa for Ø16 bars" |
| Mexp (kN·m) | W750: MSR 176, 177; FRC25 187, 195; FRC35 189, 194. W1000: MSR 244, 232; FRC25 262, 257; FRC35 257, 272 | Tab.6, s.289 (görüntüden teyit) | "Mu (kN m)" sütunu; Mu = Vu·a |

Kullanılmayanlar: fR2, fR4 (program yalnız fR1, fR3 kullanır), fctm, Ecm, MSR basınç Ø8 donatısı (programda basınç donatısı ihmal edilir). Bulunamayan: test yaşı (BULUNAMADI), kiriş başına fc/fy, bireysel prizma fR. Belirsizlik notu: Mu = Vu·a ve Vu öz ağırlığı içerir; Vu − P/2 farkının ≈ 4 kN'si açıklanamadı (Mu'da ≈ %1–2; DOĞRULANAMADI), düzeltme **yapılmaz**.

## 3. Model konfigürasyonu
- Rutin: programın gerçek `RcCore.SfrcBeam.Flexure(b, h, d, As, fc, fy, p, lcs).Mn` (N·mm; φ uygulanmaz). Çevrimdışı; kaynak ve DLL değişmez.
- γc = γs = γF = 1; φ = 1: `SfrcParams.GammaF = 1,0` (üretimde 1,5; Mpr/Mn hesaplarında `BeamShear.MrOf` da GammaF = 1,0 kullanır). fR1, fR3 **ortalama** değerlerdir (program karakteristik fRk bekler; bilerek ortalama girilir ve sapma beyan edilir).
- **Üretim (ANA) konfigürasyonu:** `Linear = True` (doğrusal σ–w, MC2010 5.6-5/6), `EpsFu = 0,02`, `WMaxLimit = 2,5 mm`, `Cmod3 = 2,5 mm`, `WuOverride = 0` (SfrcParams varsayılanları), ACI 318M-14 basınç bloğu (εcu = 0,003, β1 ACI Tablo 22.2.2.4.3, Es = 200 000 MPa) ve **lcs = 0,7·h = 175 mm** (üretimde verilen kesitin kapasitesi için kullanılan değer: `BeamDesign.StrainOk`, `BeamShear.MrOf`, `Checks` kiriş Mr; `FemRcModel/BeamDesign.vb` satır 59, 116 ve `Checks.vb` 100–101). (Üretimdeki ayrı bir yol, donatı belirleme `Required`, lcs'yi h − c ile yineler; bu varyantta ayrıca raporlanmaz, çünkü bu karşılaştırmada As verilmiştir.)
- fc: Tab.3'teki fcm **olduğu gibi** f′c yerine kullanılır (küp×0,83 dönüşümü kaynakta yapılmıştır; ek dönüşüm, "−8 MPa" veya karakteristik indirgeme yapılmaz). Gerekçe: bu ortalama dayanım karşılaştırmasıdır. Etkisi küçüktür (iç hakem: fc ±%10 → M < %1), ayrı varyant yoktur.
- fy ve d "zarf" kuralı: **kiriş başına yayınlanan ortalama değer** (fy = 537 MPa, d = 210 mm); tahmin, ayar, zarf, aralık yoktur (Conforti'de tek değer vardır).
- Kod/DLL kimliği:
  - `03_Code_Execution/program_work/RcCore/SfrcBeam.vb` SHA-256 `335187be24750b9db69b6d31a15bb1f8611bfb2ab8c886bfe3ab04e43431bf58`.
  - `RcCore.dll` (dondurulmuş; `03_Code_Execution/program_work/EtabsEx1_V3/frozen/RcCore.dll`, `EtabsEx1_V3fix/dll/RcCore.dll`; ağaçtaki 89 kopya aynı özet) SHA-256 `14f84b7552de4020dd653cde19a5e7ccf258b0afa491f6f0be476751a6bdbeef`. Sürücü bu DLL'in birebir kopyasını `program_work/S2Conforti/dll/` altından çağırır; kopya özeti sürücü çıktısında yeniden doğrulanır.
  - Sürücü (`program_work/S2Conforti/Program.vb`) hesaptan sonra yazılan, yalnız `s2_inputs.csv` okuyup `Flexure` çağıran küçük bir araçtır; SHA-256 REPORT.md ve SHA256SUMS'ta kayıtlıdır.
- Girdi dosyası `s2_inputs.csv` SHA-256: bkz. `SHA256SUMS_prereg.txt`.

## 4. Hesaplanan büyüklükler
Her 12 kiriş için Mmodel (kN·m), R = Mexp/Mmodel. Lifsiz-referans modeli (aynı kiriş, fR1 = fR3 = 0) FRC kirişleri için de hesaplanır (Mmodel,0, R0). Lif artışı: her koşul (W750/W1000 × FRC25/FRC35) için ΔMexp = ortalama Mexp(FRC çifti) − ortalama Mexp(aynı genişliğin MSR çifti); ΔMmodel = Mmodel(FRC, lifli) − ortalama Mmodel(aynı genişliğin MSR çifti). Ayrıca ΔM/M raporlanır. Standart sapma örnek (n − 1) olup CoV = SD/ortalama.

## 5. Kabul bantları (donmuş; yalnız ANA konfigürasyona uygulanır, varyantlarda da aynı bantlar bilgi için satır satır raporlanır, hiçbiri "ana" yapılmaz)
- **G0 (lifsiz taban; önce):** 4 MSR kirişinin her biri R ∈ [0,93; 1,07]. G0 KALIRSA FRC karşılaştırması yorumlanamaz (donatı/beton tarafı).
- **G1 (FRC):** 8 kirişin her biri R ∈ [0,90; 1,10]; 8'in ortalaması R ∈ [0,95; 1,05]; CoV ≤ %5.
- **G2 (ayırt edicilik):** (a) 8 FRC kirişinde ortalama |R − 1|, lifli model için lifsiz-referans modelinkinden (|R0 − 1| ortalaması) **küçük**; (b) hesaplanan lif artışı ΔMmodel her dört koşulda ölçülen ΔMexp'in [0,5; 1,5] katı (bantlar koşul başına uygulanır; birleşik oran bilgi için ayrıca verilir); (c) **ek koşul (dış hakem, veri görülmüş SONRASI eklenmiştir; yalnız ek koşul olarak etiketli):** |ortalama R(8 FRC) − ortalama R(4 MSR)| ≤ 0,05. G2 GEÇTİ = (a) ve (b); (c) ayrı satırdır ve (a)(b) sonucunu değiştirmez, yalnız "ek koşul" olarak raporlanır.
- **G3 (işaret):** ortalama R(MSR), ortalama R(FRC) ve kiriş başına R − 1 işaretle raporlanır; R > 1 = model Mexp'i **düşük** hesaplar (muhafazakâr), R < 1 = **yüksek** hesaplar (güvensiz). Geçti/kaldı değil, açıklayıcı.
- Sonuç dili: G0–G2 geçerse "tek veri kümesiyle uyumlu (kısmi karşılaştırma)"; biri kalırsa sonuç olduğu gibi raporlanır, bant ve konfigürasyon revize edilmez, kalibrasyon yoktur.

## 6. Duyarlılık varyantları (ÖNCEDEN listelenir; hepsi raporlanır; hiçbiri "ana" seçilmez)
- **V-A (ANA, üretim):** Linear = True, lcs = 175 mm (0,7·h).
- V-lcs100: Linear = True, lcs = 100 mm (dış hakemin "doğrusal, lcs = 100" sütunu).
- V-lcs200: Linear = True, lcs = 200 mm.
- V-RP: Linear = False (rijit-plastik fR3/3, yazarların Mu,fl modeline karşılık gelen mod; wu = CMOD3).
Her varyant için aynı üç bant ve G3 satırları aynı çıktıda yer alır. Dış hakemin Python yeniden yapımı (`_dis.md` §1.1 tablosu, çift ortalamalar) yalnız **karşılaştırma notu** olarak eklenir; dış hakemin tablosu ACI veya fib bloğu ve el yapımı kod taklidi olduğundan programın kendi çıktısı değildir.

## 7. Yasak ve serbest cümleler
Yasak: "model doğrulandı"; "S2 kapandı"; "lif ekonomik/pahalı"; "Mu/Mu,fl bizim modelimizin doğruluğudur"; "tasarruf %X"; Ö1 kirişleri/C40/kesme/sarılma/sismik için doğrulama; "lifli ≥ lifsiz"; "iki bağımsız çalışmada doğrulandı". Serbest: dış hakem `_dis.md` §2.5 cümleleri (tutarlılık kontrolü, işaretli muhafazakârlık, Ö1 aralığında doğrudan deneyle doğrulanmamıştır).

## 8. Mühür
Bu dosya ve `s2_inputs.csv` hesaptan önce SHA-256'lanır (`SHA256SUMS_prereg.txt`); sürücü ve çıktılar mühürden sonra üretilir.
