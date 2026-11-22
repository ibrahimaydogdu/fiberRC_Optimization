# Ö3 V0b — tez EDB yapısı: mesnet, diyafram, kesit–yön (2026-11-21, Claude Code; ETABS-DOĞRUDAN OKUMA; taslak)
Kaynak ve araç V0a ile aynı (kopya `o3_rc.EDB`, SHA-256 `cab4bb9e…1f54`; `Release_p6 --thesis=`); ham: `04_Results/ex3/v0b/console.txt`. Bu TEZİN modelidir (N&C SAP2000 modeli değil).

| Bulgu | ETABS okuması | Sonuç |
|---|---|---|
| Mesnet | Z = 0 düğümleri (9 adet: 19–27) restraint 111111; üst düğümler 000000 | kolon alt uçları ankastre |
| Diyafram | 27 düğümün hepsi "FromShellObject", alan nesnesi 0 | **rijit diyafram atanmamış** (kabuk yok) → kirişlerde rüzgâr/deprem eksenel kuvveti **oluşabilir**; spec D-3'teki "diyafram eksenel ~0" kabulü bu tez modeli için geçerli değil; FEM ve ETABS aynı (diyaframsız) işlemi yapmalı |
| Kiriş yönü | çerçeve 1–12: X doğrultusu (6 m) BEAM35X20 (h 350, b 200); çerçeve 13–24: Y doğrultusu (5 m) BEAM30X20 (h 300) | N&C Tablo 9 L/h = 17 → 6000/350 = 17,1: 6 m kirişler h = 350 (çıkarım doğrulandı) |
| Kolonlar | çerçeve 25–26 (x2): COLUMN25X25; 27–42 (x16): COLUMN25X30; hepsi localAngle 0°; T3 = 250 mm, T2 = 300 mm (25×30 kesit) | ETABS varsayılanında düşey çubuğun local 2 ekseni global X ile hizalıdır; bu durumda 25×30 kolonda 300 mm X, 250 mm Y doğrultusunda (ETABS konvansiyonu; ayrıca bir `GetLocalAxes` vektör testiyle teyit edilmeli) |
| Kolon düzeni | 9 kolon sütun hattı (3×3); 2 adet 25×25 kolon (çerçeve 25 ve 26: orta hat 5–14, 19–5) | orta kolon 25×25; çevre/diğerleri 25×30 |
| Kat yüksekliği | Z = 3,5 / 7,0 m | doğrulandı |
**Sınırlar:** tezin modeli; N&C'nin kendi diyafram ve mesnet kabulü DOĞRUDAN doğrulanamadı. Kolon yönelimi için vektör testi AÇIK. Rüzgâr öğe düzeyi (hangi kirişe/düğüme hangi değer) V0a'daki özet liste düzeyindedir; öğe öğe eşleme tablosu henüz çıkarılmadı.


---
# V0c ek (2026-11-22, Claude Code; kolon yönelimi, rüzgâr öğe eşlemesi, aktif DOF)
Araç: `03_Code_Execution/tools/ex3_v0c/` (yeni, yalnız okuma; program DLL'leri kullanılmadı); exe `C:\etabs_v3_work\ex3_v0c_bin\Ex3V0c.exe`; ETABS 22.6.0; kopya `o3_rc.EDB` (SHA-256 `cab4bb9e…1f54`, 340005 bayt) → `C:\etabs_v3_work\o3_v0c\thesis_copy\o3_v0c.EDB`; orijinal değişmedi; başlatmadan önce çalışan ETABS süreci yoktu. Tam ham çıktı: `04_Results/ex3/v0c/v0c_log.txt` (42 çerçeve yönelim satırı, rüzgâr yük satırları, düğüm yükleri, reaksiyonlar, yer değiştirmeler, kolon uç kuvvetleri). Etiketler: [E-D] = ETABS-DOĞRUDAN (OAPI okuması), [ÇIK] = ÇIKARIM.

## A. Kolon yönelimi (V0b'deki "25×30'da 300 mm X" ifadesi DÜZELTİLDİ)
- [E-D] `FrameObj.GetTransformationMatrix` (dizi sütun-ana: `[l1x,l2x,l3x,l1y,l2y,l3y,l1z,l2z,l3z]`; kiriş 1 ve 13 ile doğrulandı: yerel 1 = çubuk ekseni, yerel 2 = +Z, yerel 3 = l1×l2). 25×25 ve 25×30 tüm 18 kolonda: **yerel 1 = (0,0,1); yerel 2 = global X; yerel 3 = global Y**; localAngle = 0.
- [E-D] Kesit: T3 = 250 mm, T2 = 300 mm; ETABS I33 = 3,9063e-4 m⁴ = T2·T3³/12, I22 = 5,6250e-4 m⁴ = T3·T2³/12. I33 yerel 3 ekseni etrafındaki atalet olduğundan yerel 2 (= X) doğrultusundaki boyut 250 mm, yerel 3 (= Y) doğrultusundaki boyut 300 mm. **Sonuç: 25×30 kolonlarda 250 mm global X, 300 mm global Y** (V0b'deki "300 mm X" yanlıştı). X-yönü yanal esnekliği I33 (zayıf yön), Y-yönü I22 ile; kolon uç kuvvetlerinde Wx → V2/M3, Wy → V3/M2 (log §E) bu eşlemeyle tutarlı.
- 25×25 kolonlar (2 adet; çerçeve 25 üst kat z 3,5–7,0; çerçeve 26 alt kat z 0–3,5; ikisi de x = 6,0, y = 5,0 m, yani orta/iç hat): 250 × 250 (X × Y).
- 25×30 kolonlar (16 adet), (x;y) metre: alt kat (z 0–3,5): çerçeve 27 (0;0), 28 (6;0), 29 (12;0), 30 (0;5), 31 (12;5), 32 (0;10), 33 (12;10), 42 (6;10); üst kat (z 3,5–7,0): 34 (0;0), 35 (6;0), 36 (12;0), 37 (0;5), 38 (12;5), 39 (0;10), 40 (6;10), 41 (12;10). Hat adı (A/B/C, 1/2/3) EDB'de okunmadı; N&C Şekil 1 ile eşleşme DOĞRULANAMADI (koordinat düzeyinde yazıldı).
- Kirişler [E-D]: çerçeve 1–12 (X doğrultusu, 6 m): derinlik 350 mm düşey, genişlik 200 mm (Y); çerçeve 13–24 (Y doğrultusu, 5 m): derinlik 300 mm düşey, genişlik 200 mm (X).

## B. Rüzgâr yükü öğe/düğüm eşlemesi (kN, kN/m; Global; tür = kuvvet)
Yükler **yalnız kolonlarda ve çatı düğümlerinde**; kirişlerde rüzgâr yükü yok [E-D]. Kolon yayılı yükü alt katta boyun tamamında (0–3,5 m), üst katta yalnız alt 1,5 m'sinde (z 3,5–5,0; bağıl 0–0,43) uygulanmış [E-D]; çatı düğümleri (z = 7,0) tekil yüke sahip.

**Wx (yön 4, global X) — yalnız x = 0 hattı kolonları:**

| Kolon (çerçeve; konum x;y) | w kN/m | Alt kat (3,5 m) kN | Üst kat (1,5 m) kN | Çatı düğümü F1 kN |
|---|---|---|---|---|
| 27 / 34; (0;0) | 2,30 | 8,05 | 3,45 | düğüm 10: 2,53 |
| 30 / 37; (0;5) | 4,60 | 16,10 | 6,90 | düğüm 13: 5,05 |
| 32 / 39; (0;10) | 2,30 | 8,05 | 3,45 | düğüm 16: 2,53 |

Toplam: alt 32,20 + üst 13,80 + düğüm 10,10 = **56,10 kN**. Diğer kolonlarda Wx yok.

**Wy (yön 5, global Y) — yalnız y = 0 hattı kolonları:**

| Kolon (çerçeve; konum x;y) | w kN/m | Alt kat kN | Üst kat kN | Çatı düğümü F2 kN |
|---|---|---|---|---|
| 27 / 34; (0;0) | 2,76 | 9,66 | 4,14 | düğüm 10: 3,03 |
| 28 / 35; (6;0) | 5,52 | 19,32 | 8,28 | düğüm 11: 6,03 |
| 29 / 36; (12;0) | 2,76 | 9,66 | 4,14 | düğüm 12: 3,03 |

Toplam: alt 38,64 + üst 16,56 + düğüm 12,09 = **67,29 kN**.
- [E-D] Wx taban kesmesi (ETABS BaseReact, kopyada RunAnalysis ret 0): **FX = −56,10 kN = uygulanan toplam** (tutarlı; 9 mesnet reaksiyonu −3,55…−13,77 kN, log).
- [ÇIK] Düğüm yükleri 2,53 / 5,05 / 6,03 / 3,03, yayılı w değerlerinin ≈ 1,10 m ile çarpımına eşit (parapet/çatı bandı); N&C tablosu ile eşleme DOĞRULANAMADI.

## C. YENİ KRİTİK BULGU: tez modelinde aktif DOF yalnız UX, UZ, RY (2B X–Z analizi)
- [E-D] `Analyze.GetActiveDOF` = **UX=True, UY=False, UZ=True, RX=False, RY=True, RZ=False**.
- [E-D] **Wy modelde etkisizdir:** tüm düğümlerde Uy = 0 (Wy); ETABS taban kesmesi **FY = −19,32 kN** (uygulanan 67,29 kN'un %28,7'si). 19,32 = alt kat kolon uç kesmeleri toplamı (4,83 + 9,66 + 4,83; her biri w·H/2 = ankastre-ankastre uç kesmesi); üst kat ve çatı düğüm yükleri tabana aktarılmıyor (denge ihlali, DOF kısıtının doğrudan belirtisi). y = 5 ve 10 hatlarında Wy kuvveti 0.
- [E-D] UY, RX, RZ kapalı: model pratikte **X–Z düzlem çerçevesi** olarak çözülüyor; Y doğrultulu kirişlerin (13–24) düzlem dışı davranışı kapalı. Dead FZ = 1218,15 kN, Live FZ = 432,00 kN okundu (uygulanan yüklerle karşılaştırılmadı).
- [ÇIK] Tezdeki Wy kombinasyonlarının (1,2D+0,8Wy; 1,2D+1,4Wy+0,5L; 0,9D+1,4Wy) kuvvetleri geçersiz olabilir; Wx kombinasyonları X–Z çerçevesi için tutarlı. Tezin hangi sonuçlarının Wy ile belirlendiği kontrol edilmedi. N&C'nin SAP2000 modelinin DOF'u DOĞRULANAMADI.
- Öneri (hakem/IA onayı ister): tez EDB'siyle FEM'in Wy kıyası yapılamaz; (i) FEM ve final ETABS modelinde tam 3B DOF + Wy etkin, tez EDB'si yalnız Wx için kıyas, veya (ii) tez gibi X–Z. `EX3_SPEC.md` D-2, D-3 ve yeni D-8 buna göre işaretlendi (karar bekler).

## Sınırlar
Yalnız tezin EDB'si okundu (N&C modeli değil). "250 mm X" sonucu I33 tanımına (yerel 3 etrafında) dayanır; ikinci teyit: kolon uç kuvvetlerinde Wx → V2/M3 eşlemesi (log). Hat adı (A/B/C) ve N&C Şekil 1 eşlemesi yapılmadı. "N&C ile uyumlu" ifadesi yasak.
