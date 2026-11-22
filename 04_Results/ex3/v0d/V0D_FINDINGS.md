# Ö3 V0d — tez EDB'sinde yerçekimi yük yolu ve DOF etkisi (2026-11-22, Claude Code fork; ETABS-DOĞRUDAN OKUMA; taslak)

**Amaç:** `Review_Round_Ex3_D8_ic.md` ve `_dis.md` hakem iddialarını ETABS'ten doğrudan doğrulamak veya çürütmek (iddia A: DOF kusuru yerçekimini de etkiler; iddia B: "Live FZ = 432 yalnız X kirişi yüküyle"; iddia C: alan yükü korunmuyor, ≈ %75).
**Araç/kanıt:** `03_Code_Execution/tools/ex3_v0d/{Ex3V0d.vbproj,Program.vb}` (Ex3V0c şablonu; yalnız okuma; program DLL'leri kullanılmadı); exe `C:\etabs_v3_work\ex3_v0d_bin\Ex3V0d.exe`. Kaynak `C:/etabs_v3_work/o3_rc.EDB` (SHA-256 `cab4bb9e3bc1a741b228a104d723773cbe794c85783845c9661fc80bc55c1f54`, çalıştırma öncesi ve sonrası aynı) → kopya `C:\etabs_v3_work\o3_v0d\thesis_copy\o3_v0d.EDB`; analiz kopyada (RunAnalysis ret 0); orijinal ve `Sources/` değişmedi. ETABS 22.6.0; başlatmadan önce çalışan ETABS süreci yoktu; bitişte süreç kapandı. Ham: `04_Results/ex3/v0d/v0d_log.txt` (tam), toplamlar `GetLoadDistributed` büyüklüklerinin elle toplamından (`/c/etabs_v3_work/parse_v0d.py`, mutlak değer; ETABS dir 6 işareti negatif, dir 10 pozitif döner).
Etiketler: [E-D] ETABS-DOĞRUDAN, [ELLE] log sayılarından elle hesap.

## 1. Kiriş başına uygulanan yük (24 kiriş) [E-D]
`GetLoadDistributed` her kirişte **trapez/üçgen** (iki yönlü, 45° alan paylaşımı) yük döndürür; "12,00 / 13,58 kN/m" (V0a) düzgün çizgisel yükün değil, bu yüklerin **tepe ordinatıdır** (q × 2,5 m).
| Kiriş | Yük şekli (bağıl konum: ordinat) | Kiriş başına toplam (kN) |
|---|---|---|
| X kirişi, 6 m (çerçeve 1–12) | trapez: 0→q·2,5 (0–0,417), düz (0,417–0,583), q·2,5→0 | Live kat 35,0; Live çatı 7,0; Dead kat 42,0; Dead çatı 47,52 |
| Y kirişi, 5 m (çerçeve 13–24) | üçgen: 0→q·2,5 (0–0,5), q·2,5→0 | Live kat 25,0; Live çatı 5,0; Dead kat 30,0; Dead çatı 33,94 |
- Her trapez/üçgen **tek tarafın** (tek panelin) tributary alanıdır (6 m kirişte 2,5·(6−2,5)·q = 35 kN @ q = 4; 5 m kirişte 2,5²·q = 25 kN). **Orta hatlardaki kirişler (X: y = 5, çerçeve 3, 4, 9, 10; Y: x = 6, çerçeve 14, 17, 20, 23 vb.) kenar kirişlerle aynı tek taraflı yükü taşır**; iki komşu panelin payı (çift taraf) uygulanmamış [E-D: çerçeve 1, 3, 13, 14 vb. ordinat/toplam özdeş].
- Düzgün "alan × 2,5 m" yükü (V0a/spec §3 Okuma B) **tez modelinin tanımı değildir**: model Okuma A'nın (iki yönlü, alan koruyan) geometrisini kullanıyor, ancak orta kirişlerde tek taraf.
- **Anomali [E-D]:** çatı Dead ordinatı çerçeve 11'de (X, y = 10, x 0–6) 12,000 kN/m; diğer 11 çatı kirişinde 13,575 kN/m (= 5,43·2,5). Fark 5,52 kN; nedeni bilinmiyor (veri girişi tutarsızlığı olası; tezin diğer sayılarını etkileyebilir, ST'ye sorulacak).
- Düğümlerde Dead/Live tekil yük yok (0,00 kN).

## 2. Toplam yük ↔ alan yükü karşılaştırması [E-D + ELLE]
Plan 12 m × 10 m = 120 m². Alan yükü korunumu: kat Live 4,00·120 = 480, çatı Live 0,80·120 = 96 → **576,00 kN**; Dead (levha + kaplama, öz ağırlık hariç) kat 4,80·120 = 576, çatı 5,43·120 = 651,6 → **1 227,6 kN**.
| Kalem | Modelde (kiriş yükü toplamı) | Alan korunumu | Oran |
|---|---|---|---|
| Live toplam (kiriş yükleri) | 432,00 | 576,00 | **%75,0** |
| Live ETABS taban reaksiyonu FZ | **432,00** | — | birebir eşit |
| Live kat | 210,0 + 150,0 = 360,0 | 480,0 | %75,0 |
| Live çatı | 42,0 + 30,0 = 72,0 | 96,0 | %75,0 |
| Dead kiriş yükleri toplamı | 915,24 | 1 227,6 | %74,6 |
| Dead kat | 252,0 + 180,0 = 432,0 | 576,0 | %75,0 |
| Dead çatı | 279,6 + 203,64 = 483,24 | 651,6 | %74,2 (çerçeve 11 anomalisi dahil) |
- Dead FZ (ETABS) = **1 218,15 kN** = kiriş çizgisel yükleri 915,24 + öz ağırlık 302,91 (ETABS Dead deseni öz ağırlık çarpanı 1,00 [E-D]); kesit alanı × L × γ tahmini 312,86 kN (fark %3,3 / 9,95 kN; nedeni araştırılmadı, muhtemelen uç ofset/örtüşme).
- Eksik yük (Live 144 kN; kat: orta X kirişlerinin ve orta Y kirişlerinin ikinci tarafı: 2·35 + 2·25 = 120 kN kat başına 4 kN/m²'de, çatı ölçekli) tam olarak "orta kirişlerde ikinci panel yok" ile açıklanır [ELLE: 480 − 360 = 120].
- **Malzeme birim ağırlığı [E-D]:** C30 ve C40 γ = **23,563 kN/m³** (4000Psi aynı; 150 pcf); spec varsayımı 25 kN/m³ idi → B-2'nin birim ağırlık kalemi kapanır: tez EDB'si 23,563 kullanıyor, bizim modelimiz için karar ayrı (VARSAYIM: 25 kN/m³; duyarlılık).

## 3. Y kirişi uç momentleri ve kolon M2 [E-D]
- Aktif DOF yeniden okundu: `UX=True, UY=False, UZ=True, RX=False, RY=True, RZ=False` (V0c ile aynı).
- **Y kirişleri (5 m) ankastre-ankastre davranır** [E-D + ELLE]: çerçeve 13 (kat 1) Live: ETABS açıklık ortası M3 = +7,81 kN·m; üçgen yük (tepe w = 10 kN/m, L = 5 m) için basit mesnet M0 = wL²/12 = 20,83, tam ankastre uç momenti 5wL²/96 = 13,02, dolayısıyla beklenen açıklık ortası M0 − M_uç = 7,81: **birebir**. Dead (tepe 12 kN/m + kiriş öz ağırlığı 0,30·0,20·23,563 = 1,414 kN/m): beklenen açıklık ortası 12·25/12 − 5·12·25/96 + 1,414·25/24 = 25,0 − 15,63 + 1,47 = 10,84; ETABS +10,85: **birebir**. Uç momentleri logda −11,17 (Live) ve −15,87 (Dead): bunlar kolon yüzündeki değerlerdir (uç ofsetli; 13,02 − 12,47·0,15 m ≈ 11,2); ETABS açıklık-ortası değeri tam ankastre uç kabulünü kanıtlar. RX kapalı olduğundan Y kirişlerinin uçları düşey düzlemde dönemez.
- **Kolon M2 (Y yönünde eğilme) Dead ve Live altında 0,00** (18 kolonun tamamında, tüm istasyonlar; en büyük |M2| = 0,00 kN·m, Y kirişlerinde en büyük |M2| = 0,02). Kolonlarda yalnız M3 (X–Z düzlemi) ve eksenel yük vardır. Uç kolon (x = 0) Dead M3 = −4,3 / +7,3 (alt kat), −18,1 / +19,7 (üst kat); iç kolon (x = 6) M3 ≈ 0 (simetri).
- Yerçekimi altında Y kirişi uç dönmeleri sıfır olduğundan kolonlara Y-moment aktarılmaz: **iki eksenli kolon tasarımı tezde fiilen tek eksenlidir** (yerçekimi).

## 4. Hakem iddialarının sonucu
| İddia | Sonuç | Kanıt |
|---|---|---|
| A: DOF kusuru yerçekimini de etkiler (Y kirişleri ankastre, kolon M2 = 0) | **DOĞRULANDI** | §3: Y kirişi uç M3 ≈ tam ankastre değeri, tüm kolonlarda M2 = 0,00 [E-D] |
| B: "Live FZ = 432 yalnız X kirişi yüküyle (36 m × 10 + 36 m × 2)" | **MEKANİZMA ÇÜRÜTÜLDÜ; sayı doğru** | 432 = X trapezleri (210 + 42) + Y üçgenleri (150 + 30); Y kirişlerinde de yük var; 36·10 + 36·2 = 432 bir tesadüf (eşdeğer sayısal sonuç) |
| C: alan yükü korunmuyor, ≈ %75 | **DOĞRULANDI (mekanizma farklı)** | Live 432/576 = %75,0; Dead levha payı 915,24/1 227,6 = %74,6; neden: orta kirişlerde tek taraflı tributary [E-D] |
| C': orta X hattında 2,5 m yerine 5 m gerekir | **DOĞRULANDI (biçim farkıyla)** | orta kirişler kenar kirişle aynı tek taraflı trapez/üçgen; ikinci taraf yok |
| Ek bulgu | çatı Dead çerçeve 11'de 12,000 (diğerleri 13,575) | §1 |
**Sonuç:** Hakemlerin yük yolu yorumu (düzgün 2,5 m yük, Y kirişlerinde yük yok) yanlıştı; doğru betimleme **tek taraflı trapez/üçgen**. Etkisi aynı yönde: tezin yerçekimi talebi alan korunumunun %75'i. EX3_SPEC §3'teki "Okuma A/B/C" tablosu ve "tez/EDB (alan × 2,5 m çizgisel) = B" cümlesi **düzeltilmelidir** (v0.3 §3 notu). D-9'un seçenek A'sı (iki yönlü, alan koruyan trapez/üçgen, orta kirişlerde iki taraf) tezin **niyetlenen** yük yolu ile aynı geometridir; tezin hatası orta kirişlerde ikinci panelin atlanmasıdır (ÇIKARIM: kasıt kanıtı yok).

## Sınırlar
Rüzgâr tarafı bu oturumda yeniden okunmadı (V0c). Tezin hangi tasarım sonuçlarının (kesit, maliyet) bu yük yolundan etkilendiği hesaplanmadı. "Tezin modeli hatalıdır" dili kullanılmaz (olgusal: aktif DOF kısıtlı; orta kirişlerde tek taraflı yük). ST'ye özel not HANDOFF'ta. 25 kN/m³ ↔ 23,563 kN/m³ farkı kendi modelimiz için karar bekler. Hat adı (A/B/C) eşlemesi ve N&C Şekil 1 yük yolu DOĞRULANAMADI.
