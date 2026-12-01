# Ö3 kapı dosyası sürüm 3 (GATES_V3): V2c tanı turu ve J düzeltmeli kimlik kapıları (2026-11-23)

**Kural (iç Critic §4 madde 3, dış hakem §4; 2026-11-23):** Bu tarihten sonra kapı dosyaları **salt-eklemeli ve sürümlüdür**: `v2a/GATES_FROZEN.md` (sürüm 1 + EK-1 + EK-2) **bundan sonra değiştirilmez**; yeni kapılar, yeni eşikler ve yeni açıklamalar yeni dosyaya (bu dosya = sürüm 3; sonraki: GATES_V4.md ...) yazılır; eski dosya baytları korunur. Her koşu günlüğüne koşu başında bu dosyanın SHA-256'sı yazılmalıdır (V2c koşularında günlüğe yazılmadı: **bu dosya koşulardan sonra hash'lenip `SHA256SUMS.txt`'ye girdi; koşu öncesi kayıt YOK**, yalnız dosya zaman damgası). Harici zaman damgası için commit Gemini'dedir (Claude git'e yazmaz).

## 1. EK: GATES_FROZEN.md SHA kaydı ve AÇIK-kaynak belirsiz not

| Kayıt | Değer | Durum |
|---|---|---|
| `v2a/GATES_FROZEN.md` mevcut SHA-256 (yeniden hesaplandı, 2026-11-23) | `fa3d1d2f5fd6668b9016cafbaf1c79a4f11e0662ddbe5a49336e7a5403f21b02`; 12 701 bayt; mtime 2026-11-22 23:49:14 | KAYIT (V2b koşusu sonrası kayıt; koşu öncesi hash yok) |
| `v2a/TOOL_SHA256.txt` kaydı (V2a koşusu sonrası, 23:25:51) | `6ddba60bc05b1ec41c7c62e1e9cd8ab914e0e9dc401d133ccf21697c9284cc63` (EK-1 ve EK-2 eklenmeden önceki sürüm) | KAYIT; bu sürümün baytları **korunmadı** (yeniden üretilemez) |
| Görevde belirtilen `104234048fc5…` | kaynağı belgelenmemiş: hiçbir hash kaydında, hiçbir günlükte yok; mevcut dosyanın başlık sınırlarındaki öneklerinden de üretilemiyor (iç Critic §4) | **AÇIK — kaynak belirsiz** (aktarma/bellek hatası mı, belgelenmemiş ara durum mu: BİLİNMİYOR). IA'ya tek soru: bu değer hangi hesaptan geldi? "Hesap yok" yanıtı gelirse kayıt kapatılır. |
| Dondurulan metindeki "aşağıdaki C-9 notları" göndermesi | dosyada C-9 bölümü yok (notlar `V2A_REPORT.md` §3'te) | AÇIK — ilk sürümde bölüm var mıydı bilinmiyor |

**Makalede V2 kapıları "önceden kayıtlı (pre-registered)" diye sunulmaz;** "koşudan önce depoya yazıldı; harici zaman damgası yok" yazılır. EK-1 zaten post-hoc beyanlıdır.

## 2. V2c: çalışma kuralları ve kimlikler (bu dosya `v2c_diag` koşularından SONRA yazıldı; eşikler V2b EK-2 ile AYNI, oynatılmadı)

**Kimlik katmanları:** (i) **P75** = V2b ham verisi (ETABS varsayılan PatLLF = 0,75; donmuş, değişmedi); (ii) **P00** = V2c koşusu (ETABS PatLLF = 0, aynı Ex3Model.dll `0379101b…`, aynı model); (iii) **J** = J düzeltmeli Ex3Model.dll `fea9969f…` ile yeniden koşulan kapılar (`-J` ekli kimlik).

**PatLLF = 0 kuralı (post-hoc, tanı kanıtına dayalı):** ETABS ACI 318-14 tercih 16 (PatLLF, Pattern Live Load Factor, varsayılan 0,75; tablo adı `PatLLF`): tanı koşusunda (`bdiag_mid*`) PatLLF = 0 iken ETABS kiriş orta (positive) tasarım momenti FEM analiz momentine eşit (57,5434 ↔ 57,5445 kN·m) ve gerekli alt As programınkiyle aynıdır (554,0 ↔ 554,0 mm²); PatLLF > 0 iken ETABS **kendi desen yükü payını** orta momente ekler. Programın kombinasyonları desen yüklerini açıkça içerdiği (G02–G22) için ETABS'te PatLLF = 0 "açık desen" karşılaştırmasıdır; varsayılan 0,75 ek (çift sayım olabilen) bir ETABS iç kuralıdır. Seçim **tanı sonrası** yapıldı (post-hoc); P75 sonuçları da yanında raporlanır, yerine geçmez.

| Kapı | Ölçüt | Eşik | Not |
|---|---|---|---|
| V2c-B1 | gerekli As, program/ETABS, zarf (ETABS As > 50 mm²), **yüz bazlı (üst/alt)**, yön etiketi (< 0,98 = GÜVENSİZ; > 1,10 = GÜVENLİ) | 0,98–1,10 | **Sentinel ayrı sınıf:** program ≥ 1e8 → "program uygulanamaz" (oran hesabına girmez, sayılır). **Yalnız programın kendi kıstasına göre uygun tasarımlar** kapı sayılır (SectionOk ve kolon D/C ≤ 1: mid, big, ort); min bilgi amaçlıdır (referans değil). |
| V2c-B1b | ETABS gerekli As ÷ programın sağladığı As (G+W zarfı), sentinel hariç | ≤ 1 | tautoloji uyarısı geçerli; B1'in doğrudan sonucudur (bağımsız ikinci bulgu değil) |
| V2c-CD2b | kolon D/C satırlarından ETABS D/C ≥ 0,5 × oturum kritik ETABS D/C olanlarda program/ETABS | ≥ 0,95 | iç Critic §5 madde 3 önerisi ("CD2b: ETABS D/C ≥ 0,5 × kritik"); V2c betiğinde sonuçlara bakılmadan sabitlendi; CD2 (ağırlıksız) KALDI olarak kalır |
| SDC × çerçeve tipi 2×2 | mid: (SDC A, D) × (çerçeve tipi atanmış, program belirler); CD1/CD2/CD2b/CD3 | BİLGİ | iç Critic §2 |
| V2a-*-J, V2b-*-J | V2a (FE1–FE4st, V1-*) ve V2b (PREF, COMBO-DEF/FZ/FE4, CD1–CD3, B1, B1b, B2, B2b) kapıları, J düzeltmeli DLL ile, kimlik sonuna `-J` | EK-2 / V2a ile AYNI | **eski GEÇTİ/KALDI hükümlerinin yerine geçmez**; ileriye dönük kimlik; DLL değişimi sonrası yeni baz çizgisi |
| J-PROBE | ETABS `GetSectProps` J'si ↔ DLL J'si (mid/big/min/ort tasarım kesitleri; kalibrasyonda kullanılmayan big/ort bağımsız) | BİLGİ (≤ %0,05 hedef) | `jprobe/jprobe.csv` |

Araç/DLL SHA'ları: `v2c_diag/SHA256SUMS.txt` ve `V2C_REPORT.md` §0. Betik: `03_Code_Execution/tools/v2c_diag_tables.py`.

## 3. Gelecek kapı dosyaları

Pilot/kampanya kural dondurması (WP-0, `EX3_CAMPAIGN_PREREG.md`): kural + eşik + araç/DLL/betik SHA'ları tek sürümlü dosyada, **pilot başlamadan, Gemini'nin git commit'i ile**; koşu günlüğü kapı dosyası SHA'sını taşır. Bu dosya (V3) kampanya kuralı değildir.
