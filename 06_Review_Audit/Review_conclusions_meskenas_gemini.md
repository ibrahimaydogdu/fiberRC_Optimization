# Dış Hakem Görüşü (Gemini): Sonuç Bölümü Sınırlama Paragrafı ve Meskenas Karşılaştırması

**Kapsam:** `05_Drafts/Paper1/05_Conclusions_EN.md:13` ve `05_Conclusions_TR.md:13` metinlerinin `04_Results/s2_meskenas/` ve `04_Results/s2_conforti/REPORT.md` kanıtlarıyla denetimi.

## Bulgular (Önem Sırasıyla)

### 1. YÜKSEK — Oran Yönü Ters Etiketlenmiş (Soru 2)
- **Konum:** `05_Conclusions_EN.md:13` ("model-to-test ratios 0.68, 0.99 and 1.02") ve `05_Conclusions_TR.md:13` ("model/deney oranları 0,68, 0,99 ve 1,02").
- **Sorun:** Kanıt dosyalarında (`s2_meskenas/REPORT.md:11`, `s2_results.md:5-15`) oran `R = Mexp / Mmodel` (ölçülen / hesaplanan) olarak tanımlıdır. `0.68`, `0.99`, `1.02` ve `1.02–1.19` değerleri **deney/model** oranlarıdır. Metinde "model-to-test" yazılıp hemen ardından `1.02–1.19` için "model underestimated" denmesi matematiksel olarak çelişir.
- **Düzeltme (EN):** `"test-to-model ratios (measured/computed moment) of 0.68, 0.99 and 1.02"` ve `"measured/computed ratios 1.02–1.19"`.
- **Düzeltme (TR):** `"deney/model oranları (ölçülen/hesaplanan moment) 0,68, 0,99 ve 1,02"` ve `"ölçülen/hesaplanan oranları 1,02–1,19"`.

### 2. YÜKSEK — "Yorumlanmadı" İfadesi ile Sonraki Yorum Çelişiyor (Soru 3)
- **Konum:** `05_Conclusions_EN.md:13` ("so the comparison for the fibre beams is not interpreted. ... the model underestimated the measured moment ... and, in all eight fibre beams, the measured fibre increment").
- **Sorun:** Ön kayıt kuralı (`s2_meskenas/REPORT.md:19`) gereği G0 geçilmediği için FRC karşılaştırması model testi olarak yorumlanamaz; ancak sonraki cümle "underestimated" diyerek yorum yapmaktadır.
- **Düzeltme (EN):** `"so the fibre-beam comparison is not interpreted as a test of the fibre model. Descriptively, in the series with the highest reinforcement ratio..."` ve `"in the other two series the measured moments of the fibre beams exceeded the computed ones (measured/computed 1.02–1.19), and in all eight fibre beams the computed fibre increment was below the measured increment; the cause cannot be isolated."` (TR'de aynı yönde `"betimsel olarak"` ve `"hesaplanan ... ölçülenin altında kalmıştır"` biçimine çevrilmelidir.)

### 3. ORTA — Sayısal ve Belirsizlik İfadelerindeki Küçük Sapmalar (Soru 1 & 7)
- **Konum:** `05_Conclusions_EN.md:13` / `05_Conclusions_TR.md:13`.
- **Durum:** `0.68/0.99/1.02`, `%21–32` (`R = 0.68–0.79`), `1.02–1.19` (Seri 2: `1.02–1.10`, Seri 3: `1.16–1.19`), `8/8` (`0.07–0.81`) sayıları `s2_meskenas/REPORT.md` ve `s2_results.md` ile uyuşmaktadır.
- **Düzeltmeler:**
  - `"reading uncertainty about 1 kN·m"`: Ölçülmüş değil, ön kayıtta çizgi kalınlığından varsayılan değerdir; `"assumed reading uncertainty of ±1 kN·m"` yazılmalıdır.
  - Conforti `"about 5-15%"`: `s2_conforti/REPORT.md:26` çift ortalamalarında `%8–11` vermektedir (tekil kirişlerde ~%6–14). `"about 8–11% (pair means)"` daha doğrudur.
  - Seri 1 yorumu (`"21–32% below ... failure mode is not reported"`): Temkinli ve doğrudur (`s2_meskenas/REPORT.md:22`); ancak göçme biçiminin yalnızca Seri 1'de değil tüm serilerde raporlanmadığı belirtilmelidir.

### 4. ORTA — Okunabilirlik, Paragraf Yapısı ve Ağırlık (Soru 5 & 6)
- **Konum:** `05_Conclusions_EN.md:13` (~2 700 kelimelik tek blok).
- **Görüş:** Tek blok hâliyle okunabilirliği düşüktür. Kiriş karşılaştırmalarını (Conforti + Meskenas) Sonuç içinde ayrı bir kısa paragrafa almak (veya tek blokta 3–4 cümleye indirip ayrıntıyı Ek Materyal'e bırakmak) uygundur. Meskenas'ta G0 geçilmediği için ana metinde yalnız 2–3 cümlelik özet ve neden yorumlanmadığı verilmeli, sayısal ayrıntılar Ek Materyal'de (S-20) kalmalıdır.

### 5. DÜŞÜK — Yasak İddialar (Soru 4)
- "Model doğrulandı", "S2 kapandı", "iki bağımsız çalışma teyit etti", genelleme veya "lif pahalı/ekonomik" iddiaları metinde **yoktur**.

---
**Karar:** **REVİZYON** (Bulgu 1 ve 2 düzeltilmeden onaylanamaz).
