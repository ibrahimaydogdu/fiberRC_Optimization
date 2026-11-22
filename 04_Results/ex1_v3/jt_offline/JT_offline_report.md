# Ö1 birleşim kesmesi (JT): ETABS-uyumlu okumayla 863 T = 0 tasarımın çevrimdışı yeniden değerlendirmesi (PCR-29 taslağının girdisi)

Tarih 2026-11-22 · Claude Code (fork) · **Taslak; bulgu değildir; ana metne giriş yok.** Program (`FemRcModel` c1a95951…f5a9, `FemCore` 8da9dfd2…, `RcCore` 14f84b75…), eşikler ve kapı betikleri DEĞİŞMEDİ. ETABS açılmadı, optimizasyon yeniden koşulmadı. Kural 7 gereği donmuş DLL'ler `program_work/EtabsEx1_V3/frozen/` kopyasından bağlandı.

Etiketler: **PROGRAM** (donmuş ikili ile değerlendirme), **ELLE** (yeni araçta bağımsız yeniden kodlama), **ÇIKARIM** (ETABS'e uyumdan; belgesiz). "JT doğrulandı" yazılamaz: ETABS ile yeniden karşılaştırma bu görevde yapılmadı; ETABS tarafı yalnız önceki `JT_decomposition.md` uyumuna dayanır.

## 1. Yöntem

- Araç: `03_Code_Execution/program_work/Ex1JtOffline/` (yeni; yalnız donmuş DLL'lere referans verir). Girdi: `04_Results/ex1_v3/selection/all_runs.csv`, T = 0 satırları, (lif bayrağı, lif fiyatı, x) bazında tekilleştirilmiş = **863 tasarım** (= `margins/all_T0_margins.csv` satır sayısı; her satır ile dosya + maliyet bazında 863/863 eşleşti).
- Her tasarım donmuş değerlendiriciyle çözülür (`Ex1Evaluator.Evaluate`), `JointShear.Check` ve `Checks.StrongColumn` çalıştırılır; ardından aynı birleşim döngüsü (48 birleşim × yön; `Checks.vb:150–205`) araçta yeniden kurulur ve dört varyantta oran Vu/(φVn) hesaplanır:

| Kod | Varyant | Vkol | Kuşatma sınıfı | Katsayı |
|---|---|---|---|---|
| P | program | ΣMpr/H (çatıda 0) | iki yön bağımsız (`faceCountX=2 OrElse faceCountY=2`) | 1,0 / 1,2 / 1,7 |
| A | 29a | ΣMpr/H | kayma yönündeki kirişler (4 yüz → 1,7; 3 yüz veya kayma yönünde 2 yüz → 1,2; aksi 1,0) | 1,0 / 1,2 / 1,7 |
| AC | 29a + 29c | ΣMpr/H | A | 0,9966 / 1,2457 / 1,6609 |
| ABC | 29a + 29b + 29c | min(ΣMpr ; ΣMnc,kolon)/H (**ÇIKARIM**) | A | 0,9966 / 1,2457 / 1,6609 |

- **Regresyon (PROGRAM ↔ ELLE):** araçtaki P oranı `JointShear.Check` G+1 ile 863/863 tasarımda aynı (maks. bağıl fark 2,2e-16); kaynak CSV maliyeti ile değerlendirme maliyeti 863/863 aynı; T_eval = 0 863/863. ΣMnc değeri programın `Checks.StrongColumn` çıktısıdır (ETABS'in kendi ΣMnc'si değil).
- Çıktılar: `jt_offline_863.csv` (tasarım başına maks. oran: P, A, AC, ABC; en kritik birleşim; ihlal sayıları), `analysis_output.txt` (analiz ham çıktısı), `SHA256SUMS.txt`. Araç: `Ex1JtOffline/Program.vb`; analiz: `tools/ex1_v3_jt_decomp/jt_offline_analyze.py`.

## 2. Sonuçlar (863 tasarım; her sayı tasarım başına maksimum oranın dağılımıdır)

| Varyant | min | ortanca | maks | oran > 1 olan tasarım | oran > 0,95 | oran > 0,90 |
|---|---|---|---|---|---|---|
| P (program) | 0,394 | 0,727 | 0,9643 | **0** | 1 | 3 |
| A | 0,394 | 0,730 | 0,9643 | 0 | 1 | 4 |
| AC | 0,396 | 0,730 | 0,9676 | 0 | 2 | 4 |
| ABC | 0,396 | 0,730 | **0,9676** | **0** | 2 | 4 |

1. **T > 0 olan tasarım: 0/863 (tüm varyantlarda).** İhlal eden (birleşim × yön) sayısı P, A, AC, ABC için 0.
2. **Minimum JT marjı** (1 − maks. oran): program 0,0357, ETABS-uyumlu (ABC) **0,0324**; lifsiz (408 tasarım) 0,0469, lifli (455) 0,0324. Marj < 0,02 olan tasarım yok; < 0,05 olan 1 (P) / 2 (ABC). Aralık: 1/maks. oran = 1,033 (JT'yi 1'e getirmek için tüm ABC oranlarını ≥ %3,3 büyütmek gerekir).
3. **En kritik tasarım:** `phase2/fibre_A/ATO_fibre_fr1.00_run25.csv` (maliyet 1 439 302,74 TL, lifli), birleşim J114x (çatı), P 0,9643 → ABC 0,9676 (yalnız katsayı ölçeği 29c). İkinci: `phase2/plain_A/YAKO_plain_fr1.00_run25.csv` P 0,9498 → ABC 0,9531.
4. **JT kısıtı kampanyada aktif mi?** Hayır, kayıtlı optimumlarda bağlayıcı değil. Programın kayıtlı kısıt marjlarına göre (`all_T0_margins.csv`: PM, SCWB, JS, DR, Q, BSH, CSH; B/A tipi boyut ve donatı kısıtları ayrı tabloda) en dar marj **Q (784 tasarım)** ve **SCWB (79 tasarım)**; JS hiçbirinde en dar değil (ne P ne ABC ile). Medyan JS marjı 0,273 (P) / 0,270 (ABC); SCWB marjı < 0,05 olan 447 tasarım, JS marjı < 0,05 olan 1–2. JS ile `1 − ratioP` farkı ≤ 5e-5 (CSV yuvarlaması).
5. **Maliyet:** değişmez. JT kısıtı yalnız uygunluğu etkiler; 863 tasarımın tamamı ABC kuralıyla da uygun; en ucuz uygun tasarım lifsizde 1 386 277,29 TL (`phase3/bto_alldim/plain_A/BTO_plain_fr1.00_run29.csv`, P 0,736 → ABC 0,738), lifli 1 392 753,22 TL (`phase3/fibre_price0/fibre_A/BTO_fibre_fr1.00_run10.csv`, 0 TL/kg etiketli; P 0,725 → ABC 0,727). Kampanya sıralaması, tasarım uygunluğu ve en iyiler JT'den dolayı değişmez. Her `ratioABC ≤ 1` doğrulaması **tek tek tasarımın JT kapısı için geçerlidir; optimizasyonun yeniden koşusu başka bir optimum bulabilir (aşağıda sınırlama 1).**
6. **Mekanizma etkileri (ABC/P oran, tasarım bazında maksimum oranlar):** aralık 0,963–1,204. 37 tasarımda artış > %1 (hepsi mekanizma a: kayma yönünde kuşatmayan, dik yönde 2 yüz kuşatan birleşim; J111x, J114x, J114y; 22 lifli, 15 lifsiz); en büyük çarpan 1,204 = 1,2 / (1,0 · 0,9966). 25 tasarımda ABC/P < 0,99 (katsayı 1,7 sınıfı −%2,3). Bunlar hiçbiri 1,0'ı aşmadı: en büyük ABC değeri bu 37 tasarım arasında 0,933 (`phase2/fibre_A/YAKO_fibre_fr1.00_run12.csv`, J114y, P 0,775 → ABC 0,933). Not: P > 0,83 olan 109 tasarımın ayrı bir üst sınır denemesi (×1,204) değildir; bu varsayımsal çarpan çoğu tasarımda ilgili birleşime uygulanmaz.
7. **Mekanizma b (kolon kesme sınırı):** 863 tasarımın 11'inde (24 birleşimde) ΣMnc < ΣMpr (kolon zayıf, `nCapActive`); etkisi bu veri kümesinde ihmal edilebilir (ABC ≠ AC yalnız 1 tasarımda). Kayıtlı optimumlar SCWB kısıtıyla güçlü kolon bölgesinde kalır, bu yüzden SC1–SC7'deki (zayıf kolon, −%25) fark burada görünmez. Bu, JT_decomposition §6 ile uyumludur (ÇIKARIM).
8. **Birleşim konumu:** en kritik JT birleşimi P'de 840/863, ABC'de 845/863 tasarımda çatıdadır (kat 4: J104x, J114x, J014y, J114y; Vkol = 0); non-çatı en kritik birleşim P'de 23, ABC'de 18 tasarımda (J011y, J101x, J111x/y, J012y). Kampanyada JT oranı çoğunlukla Vu = 1,25·fy·ΣAs / φVn ile belirlenir; Vkol terimi (b) belirleyici değildir.

## 3. Sınırlamalar ve iddia sınırları

1. **Yalnız kayıtlı son tasarımlar değerlendirildi;** arama sırasında ziyaret edilen noktalar ve bir ETABS-uyumlu JT kuralıyla yeniden koşulmuş bir optimizasyon değerlendirilmedi. JT marjı kayıtlı optimumlarda ≥ 0,032 olduğundan kısıt aktifleşme olasılığı düşüktür, ama "optimum değişmez" iddiası bu veriyle yazılamaz (kısmi yeniden koşu gerekmedikçe karar IA'da).
2. ABC, `JT_decomposition.md` §4'te 19 stres/R-serisi tasarıma uydurulmuş bir ters çözümdür: (b) belgeli değildir (ÇIKARIM; ACI 318M-14 18.8.2 ile ilişki PCR-29 b'de), ΣMnc programın değeridir. (a) ve (c) çatı birleşimlerinde ETABS-DOĞRUDAN çıktıya ±%0,2 uyar (228 birleşim); alt katlarda ters çözümdür.
3. ETABS'in Vu ve φVn'si ayrı okunamaz (OAPI yalnız oran); bu çalışma ETABS verisi üretmedi.
4. Yazılabilir: "Kayıtlı 863 uygun tasarımın tamamında program JT oranı ≤ 0,964 ve ETABS-uyumlu çevrimdışı okumada ≤ 0,968 (PROGRAM/ELLE; ETABS ölçümü değildir); JT bu tasarımlarda bağlayıcı kısıt değildir (en dar marj Q ve SCWB)."
5. **Yazılamaz:** "JT doğrulandı", "program ETABS ile uyumlu/muhafazakâr", "JT sorunu kampanya optimumunu etkilemedi" (yalnız kayıtlı noktalar için), "ETABS Vkol'ü kolon kapasitesiyle sınırlar" (belgesiz), "(b) ETABS'te doğrulandı".
