# V2e tablolari (betik: `03_Code_Execution/tools/v2e_analyze.py`; hiçbiri makale bulgusu değildir)

## A. PatLLF taraması (n1, G oturumu; ETABS-DOĞRUDAN; alt yüz gerekli As, mm², eleman içi en büyük istasyon değeri)

| PatLLF | G01 E21 / E27 | G02 E21 / E27 | G05 E21 / E27 | G10 E21 / E27 | G11 E21 / E27 |
|---|---|---|---|---|---|
| 0 | 696.8 / 452.2 | 513.1 / 332.1 | 304.2 / 347.9 | 764.4 / 332.1 | 273.0 / 332.1 |
| 0,25 | 696.8 / 452.2 | 513.1 / 332.1 | 304.2 / 347.9 | 764.4 / 332.1 | 273.0 / 332.1 |
| 0,35 | 696.8 / 452.2 | 513.1 / 332.1 | 304.2 / 347.9 | 764.4 / 332.1 | - / - |
| 0,5 | 750.8 / 501.0 | 540.2 / 356.3 | 304.2 / 356.3 | 764.4 / 356.3 | 273.0 / 356.3 |
| 0,75 | 970.4 / 651.7 | 644.5 / 427.9 | 304.2 / 427.9 | 970.4 / 427.9 | 273.0 / 427.9 |
| 1,0 | 1200.2 / 809.3 | 750.8 / 501.0 | 304.2 / 501.0 | 1200.2 / 501.0 | 273.0 / 501.0 |

Kontrol eden kombinasyon adı (BotCombo) tüm PatLLF değerlerinde seçili kombinasyonun kendisidir; ETABS özeti ayrı bir "desen kombinasyonu" adı vermez. state 1 (varsa ETABS ekli kombinasyonları kapatma): ETABS StartDesign sonrası kullanıcı dışı kombinasyon sayısı günlükte (`DIAG-B2`).

## C. ETABS kesme tasarımı: formül yeniden üretimi (HESAP ↔ ETABS-DOĞRUDAN)

Formül: Av/s = (Vu/φ − Vc) / (fyt · d); φ = 0,75; d = h − örtü(girilen); Vu = ETABS kuvvet çıktısı uç istasyonu (x = 0 ve x = L; yük kombinasyonu seçili); Vc = κ √f'c b d, κ = 2√f'c(psi) dönüşümüyle 0.1661; fyt = min(girilen fy; 413,685 MPa = 60 ksi) (üçüncü sütun: fyt = 420 sabit). Hata = formül / ETABS − 1, yalnız Av,min üstü istasyonlar.

| Koşu | örtü (mm) | fy girişi (MPa) | d = h − örtü (mm) | n istasyon | maks |hata| fyt = min(giriş; 413,685) | maks |hata| fyt=420 (κ=0,1661) | ACI sabitleriyle (0,17; 420) oran aralığı |
|---|---|---|---|---|---|---|---|
| n1_cov50 | 50 | 420 | 400 | 7 | 1.2e-05 | 1.5e-02 | 0.929–0.958 |
| n1_PL0 | 60 | 420 | 390 | 9 | 1.2e-05 | 1.5e-02 | 0.934–0.960 |
| n1_cov70 | 70 | 420 | 380 | 8 | 1.1e-05 | 1.5e-02 | 0.934–0.961 |
| n1_fy500 | 60 | 500 | 390 | 5 | 1.2e-05 | 1.5e-02 | 0.934–0.960 |
| n1_fy400 | 60 | 400 | 390 | 5 | 1.1e-05 | 4.8e-02 | 0.903–0.928 |
