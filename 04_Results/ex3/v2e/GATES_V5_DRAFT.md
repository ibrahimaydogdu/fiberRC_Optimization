# Ö3 kapı dosyası sürüm 5: TASLAK (GATES_V5_DRAFT), 2026-11-23

**Etiket:** İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. **DURUM: TASLAK, DONDURULMADI.** Bu dosya N2 koşusundan ÖNCE yazıldı ve SHA-256'sı `04_Results/ex3/v2f/SHA256SUMS.txt` dosyasına girer (harici zaman damgası yok; commit Gemini'de; "ön kayıtlı" denmez). Dondurma = IA kararları (§0) + `v5_gate_table.py` yazılması + üçlü SHA'nın "Kayıt" tablosuna (§9) basılması; o zamana kadar bu dosya `GATES_V5.md` değildir. **GATES_FROZEN, GATES_V3, GATES_V4 baytlarına DOKUNULMADI; bu dosya onların yerine geçmez, salt-eklemelidir.** Hiçbir sonuç makale bulgusu değildir. Kaynak: `Review_Round_Ex3_V2e_ic.md` §B(6), `_dis.md` §2(6), `N2_PLAN.md` §6, V2F_REPORT.

## 0. Dondurmadan önce IA kararı gereken kalemler

| # | Karar | Taslak değer (çalışma kararı; geri alınabilir) |
|---|---|---|
| K1 | ph/8 etriye aralığı | AÇIK (ACI 9.7.6.3.3); kapalı varyant yalnız ek materyal |
| K2 | `NoNonSwayExemption` | Kampanya/N2 DLL'inde **varsayılan KAPALI** (ACI 6.2.5 muafiyeti uygulanır); bayrak aynı DLL'de duyarlılık modu. **Bu taslakta DLL'e girmedi:** bayrak yalnız ayrı kopyada (`Ex3ModelT2N`, V2F_REPORT §4) kodlandı. Karar IA'da. |
| K3 | `ShearAtFace` / T2-1b | **KODLANMAZ**; Vu karşılaştırması post-processing ile iki sütun (§3, V-KESME) |
| K4 | F642 dd varyantı (df ∪ dd) | AÇIK karar (taslak kodlama V2F_REPORT §5: kombinasyon 23 → 43, maliyet etkisi +%0,02–0,03 sabit x). Evet ise DLL'e girer ve bit-bit regresyon (kapalı = T2) tekrarlanır. |
| K5 | max(program, ETABS) | `MAX_RULE.md` (raporlama/telafi; optimum denmez) |
| K6 | 2^8 tüm-desen | FEM'e EKLENMEZ; ek materyal duyarlılığı |
| K7 | DLL SHA-256 | (beklemede; K2/K4 kararına bağlı) |

## 1. Sürekli kurallar (V4'ten aynen: R-PAT P00 birincil / P75 zorunlu eşlik, R-TOL, R-SINIF, R-LIF)

Değişmedi: `GATES_V4.md` §2. Eklemeler: (i) her kapı satırı **"dolu / boş geçiş"** sayısını ayrı yazar (V2D_ERRATA #3: 36/36 hatası); boş geçiş "GEÇTİ" olarak sayılmaz; (ii) her tasarım "n1–n9 = bir kez ayar için kullanıldı, hold-out değil" etiketi taşır; N2 tasarımları da N2 sonrası program değişirse hold-out sayılmaz; (iii) **iki sütun kuralı** (§2).

## 2. İki sütun: ACI-varsayılan ve ETABS-hizalı

Her karşılaştırma kapısı iki sütunla raporlanır; eşik **her iki sütunda aynıdır** (gevşetilmez):

| Sütun | Tanım |
|---|---|
| **A: ACI-varsayılan** | programın kendi ACI davranışı (muafiyet uygulanır, Vu(d), ACI SI sabitleri). DLL bayrakları varsayılan. |
| **B: ETABS-hizalı** | kolon: δns muafiyetsiz (`NoNonSwayExemption` açık; FEM-only veya ETABS tarafı değişmeden); kesme: ETABS sabitleri (κ = 0,1661; fyt = min(fy; 413,685)) ve **Vu uç istasyonu**, post-processing (kodlanmaz); Av,min bölgesi ETABS 420 MPa. B sütunu ACI'den sapmadır, yalnız tanı/kimlik içindir, kampanya sonucu değildir. |

Bayrak AÇIK iken kalan fark **gerçek artıktır**; A'da kalan fark "bilinen sebepli" yalnız sebebi ETABS-DOĞRUDAN + HESAP ile gösterilmişse sayılır (δns muafiyeti: V2E §5; kesme sabitleri: V2E §3).

## 3. Kapılar (kimlikler V5-; her tasarım × oturum (G, W) × PatLLF (P00, P75) × sütun (A, B))

| Kimlik | Ölçüt | Eşik / kural | Not |
|---|---|---|---|
| V5-PREF, V5-COMBO-DEF/FZ/FE4, V5-REG, V5-UNIT | V4 ile aynı; V5-REG: **kapalı bayraklar = T2** bit-bit (20/20 dosya); DLL'e dd girerse yeni regresyon | V4 | koşu günlüğünde GATE satırı |
| V5-B1 / B1b | V4 tanımı (T1/T2'li program; ETABS As > 50 mm²; yüz bazlı) | B1: 0,98–1,10; B1b: ≤ 1 + R-TOL | P00 birincil; P75 eşlik, kapı değil |
| **V5-KESME (B2)** | A: program Av/s (ACI sabitleri, Vu(d)) ÷ ETABS Av/s; B: formül(ETABS sabitleri, Vu uç) ÷ ETABS Av/s | **B: 0,98–1,02** (V2E: ≤ 1,3e-5); **A: BİLGİ** (beklenen < 1; V2F n1/E21 9 satır: 0,90–0,94) | Av,min bölgesi satırları hariç (ETABS 420) ve **"Av,min üstü dolu satır sayısı"** raporlanır; Av,min'de B2 karşılaştırması yapılmaz |
| V5-CD1 | ETABS D/C > 1 satırı için program D/C ≥ 0,95 | CD1 = 0 | **BOŞ-GEÇİŞ UYARISI:** ETABS D/C > 1 satırı **ve** program D/C > 1 satırı yoksa durum `BOŞ-GEÇİŞ`; "GEÇTİ" yazılmaz; ETABS kritik D/C ≥ 0,97 olan tasarımda dolu sayılır |
| **V5-CD3** (iki yönlü, satır düzeyi) | ETABS kritik satırı (D/C en büyük; kombinasyon × eleman eşlemeli) için program/ETABS | **alt: ≥ 0,95; üst: ≤ 1,10 (BAND)**; ek: ETABS D/C ≥ 0,5 × kritik her satırda **≥ 0,90** | V4-CD3 yalnız alt tarafı sınadı; muafiyetsiz varyantta üst taraf %5–17 açıldı (V2E §5) ve kapasite tarafında program, aynı P–M için %2,3–6,9 daha yüksek D/C veriyor (V2F §2): iki işaretli sapma birbirini götürebilir, bu yüzden **üst bant ve satır eşlemesi şart**. Üst bant aşımı BİLGİ + "aşırı muhafazakâr (nedeni AÇIK)" etiketi; alt bant aşımı KALDI |
| V5-CD2 / CD2b | V4 eşikleri (≥ 0,95; yumuşatılmaz) | A sütunu KALDI olabilir (δns muafiyeti); B sütunu **≥ 0,95 aranır, 0,977 altı "artık" yazılır** | |
| V5-CD-KAP | ETABS PMM (P, Mmajor, Mminor) ↔ programın kapasite fonksiyonu (talep/kapasite ayrıştırması; V2F §2) | BİLGİ (yeni tasarımlarda en az 3 satır) | tek kolon/kombinasyon |
| V5-T-ENV / T-AL / T-AT / T-DUY | V4 tanımları (G ve W ayrı) | V4 | durum sayıları "dolu oturum / boş oturum" ayrı |
| V5-DESEN | program zarfı ↔ F642 (df, dd) ↔ 2^8 sınırı | BİLGİ; K4'e göre dd kapsaması aranır | |
| V5-P75 (rapor) | P75'te ETABS gerekli As > program sağlanan As + R-TOL: (eleman, yüz) sayısı, **üst sınır kütle** (V2D_ERRATA #10), `MAX_RULE.md` uygulaması | BİLGİ; max kuralı iki maliyet | "ETABS varsayılanında yetersiz" etiketi, nedeni AÇIK |
| V5-MAX | `MAX_RULE.md` §4: max-donatı ile ETABS yeniden kontrolü; ΔC iki maliyet | ETABS D/C ≤ 1, gerekli As ≤ sağlanan As (+R-TOL) | C_max "optimum" değildir |
| V5-BOŞ | her kapı için dolu/boş satır sayısı | rapor zorunlu | |

## 4. Tasarım sınıfları ve N2

N2 sınıfları `N2_PLAN_v2.md` (V2F ile birlikte); **N2 koşusu bu taslakta YAPILMADI, aday da üretilmedi**. Kapı değerlendirme betiği `03_Code_Execution/tools/v5_gate_table.py` **henüz YAZILMADI**; yazıldığında bu dosya ile birlikte SHA'lanır ve **P00 koşusu başladıktan sonra düzenlenmez** (düzenlenirse tüm koşu geçersiz).

## 5. ELENENLER tablosu (zorunlu çıktı)

N2 ve her aday seçimi için `04_Results/ex3/v2e/n2/ELENENLER.md`: aday x, havuz, elenme nedeni (kural no: `Hamming<4 (n#)`, `sınıf özelliği tutmadı`, `sınıfta daha iyi sıralı aday var`, `ortak koşul`), programın özellikleri. İlk ETABS koşusundan önce yazılır ve SHA'lanır. Elenenler silinmez, hepsi yazılır.

## 6. Koşu günlüğü (dörtlü SHA)

Her koşu günlüğünün başı: (1) `Ex3Model.dll` SHA-256, EXE SHA-256, tasarım x SHA-256; (2) **bu dosyanın (GATES_V5) SHA-256 ve bayt sayısı**; (3) **`v5_gate_table.py` SHA-256**; (4) `ETABS.exe`, `ETABSv1.dll` SHA-256 + sürüm. PatLLF argümanı. Tüm çıktı dosyalarının SHA'sı `SHA256SUMS.txt`.

## 7. Yasak iddialar (V4 listesi aynen; ek)

"program ETABS ile doğrulandı"; "kurallar donduruldu" (dondurma §0 ve §9 tamamlanana kadar); "N2 başladı/koştu"; "kolon D/C ETABS ile eşleşti" (B sütunu artığı ve üst bant ayrı yazılmadan); "CD2 çözüldü"; "PatLLF çift sayım / ETABS yanlış"; "ph/8 ETABS ile aynı"; "lifli kesit ETABS ile doğrulandı"; "9/9", "36/36"; "ön kayıtlı"; max-sonrası maliyete "optimum"; herhangi bir V2d/V2e/V2f sayısı makale bulgusu.

## 8. Kullanım sınırı

N2 beş tasarım, lifsiz, ETABS 22.6.0.4035: sonuç "kapı sayıları ve sınırlamalar" olarak raporlanır; "doğrulama" yalnız V3'te (gerçek optimumlar + N2) ve lifsiz kapasite için. Makale metnine giriş kapıları değişmedi (AGENTS kural 1, 10).

## 9. Kayıt (dondurma için doldurulur)

| Öğe | Değer |
|---|---|
| IA kararı K1–K7 | (beklemede) |
| DLL SHA-256 | (beklemede) |
| `v5_gate_table.py` SHA-256 | (yazılmadı) |
| GATES_V5.md SHA-256 (donmuş sürüm) | (beklemede; bu taslağın SHA'sı: V2F SHA256SUMS) |
