# N2: yeni hold-out tasarım seti, ÖN YAZILI TANIM (2026-11-23)

**Etiket:** İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. **DURUM: YAZILI PLAN. N2 için ETABS koşusu YAPILMADI; FEM adayları da henüz üretilmedi.** Bu dosya, N2 adayları üretilmeden ve hiçbir ETABS çıktısı görülmeden önce yazılmıştır (harici zaman damgası yok; commit Gemini'de; "ön kayıtlı" denmez, yalnız "koşudan önce depoya yazıldı"). Dayanak: `Review_Round_Ex3_V2d_ic.md` §D.4 ve `_dis.md` §(f), (g) satır 3. Hiçbir sonuç makale bulgusu değildir.

## 0. Neden N2 gerekli

n1–n9 V2d'de bir kez kullanıldı. B2/CD2/P75 için T2 düzeltmesi (V2E_REPORT; PCR-Ö3-T2 taslağı) yapılırsa n1–n9 **hold-out olmaktan çıkar** (iç hakem). V2d tasarımlarının sınırları: n2, n5, n6, n7, n9 `x[0..3] = 4,0,3,0` ortak (tek bölgenin komşuları); sınıf-U tasarımlarda ETABS kritik kolon D/C en çok 0,961 (D/C ≥ 0,97 hiç sınanmadı); CD1 boş-geçiş; ayırt edici bağımsız tasarım sayısı ~5–6. N2 bunları kapatmak içindir. **N2 sonuçları kod/kural ayarında kullanılmaz; N2'den sonra herhangi bir program değişikliği N3 gerektirir.**

## 1. Önkoşullar (N2 aday üretiminden önce tamamlanır)

1. IA, T2 kararını verir (ph/8 açık/kapalı; kesme için ETABS uyum bayrağı olup olmadığı) ve N2'de kullanılacak **tek DLL**'in SHA-256'sı bu dosyaya "§9 Kayıt" olarak yazılır. DLL, N2 koşusu başladıktan sonra değişmez.
2. `GATES_V5.md` (yeni dosya; GATES_FROZEN/V3/V4 baytlarına dokunulmaz) ve **kapı değerlendirme betiği** (`tools/v5_gate_table.py`) birlikte yazılır; **iki dosyanın SHA-256'sı** koşu günlüklerinin başında basılır (V4'te betik kapı dosyasıyla donmamıştı: V2D_ERRATA §8). Betik P00 koşusu başladıktan sonra düzenlenmez; düzenlenirse tüm koşu geçersiz sayılır ve yeniden yapılır.
3. Kolon C2/kat-2 farkının (CD2/CD2b) teşhis sonucu V2E_REPORT'ta kayıtlıdır (kök neden bulundu ya da "bulunamadı, sınırlama beyanı" kararı). Kök neden bulunup düzeltilirse düzeltme T2'ye girer ve N2 o DLL ile koşar.
4. Tasarımlar lifsizdir (ETABS'te lif karşılığı yok; "lifli kesit ETABS'te doğrulanmadı" sınırlaması geçerli).

## 2. Aday üretimi (yalnız FEM; ETABS çıktısına bakılmaz)

- Araç: `Ex3RunnerT` (veya T2 DLL'li kopyası) ve yeni `Ex3PlanN2` sınıflandırıcısı (yazılacak; SHA'sı §9'a girer). Sınıflandırıcı her aday için FEM-only özellikleri üretir: program kolon D/C maks (G ve W ayrı; kritik kolon grubu/kat), burulma gerekli kiriş sayısı (G+W zarfı) ve en küçük Tu/φTth oranı, W baskınlık oranı, kiriş yüz D/C (`BeamDesignGravity.FaceDc`, sağlanan As ile), kiriş donatı sırası (`BeamLayout.Rows`), baskın kısıt, n1–n9'a Hamming uzaklığı.
- **Havuz A (arama):** YAKO, BTO, ATO × 4 koşu × 1 500 FE, lifsiz, tohum **8001–8004** (V2d: 7001–7004; farklı), tek-değişken azaltma inişi tohum **8242**.
- **Havuz B (örnekleme):** tohum **8500** ile kutuda 2 000 düzgün rastgele x; yalnız FEM uygun (T = 0) olanlar tutulur. (Burulmalı ve W-hâkim sınıfları aramadan gelmezse havuz B'den çıkar.)
- Havuz içi çoğaltma kuralı: aynı x bir kez sayılır.

## 3. Seçim kuralları (deterministik; ETABS görülmeden)

Tasarım sınıfları (N2-A, N2-B, N2-C, N2-D) ve ortak koşullar:

| Kod | Sınıf | Zorunlu özellik (FEM, program) | Seçim sırası (eşitlikte) |
|---|---|---|---|
| N2-A1, N2-A2 | Kolon D/C yüksek (ETABS hedefi ≥ 0,97) | T = 0; program kolon D/C maks ∈ [0,975; 1,000], G oturumu belirleyici; **A1 ve A2'nin kritik kolon grubu ya da baskın kısıtı farklı** (C2/C3 ya da g5/g6/g2) | program kolon D/C maks büyükten küçüğe; sonra maliyet küçükten büyüğe; sonra x sözlük sırası |
| N2-B | Burulmalı | ≥ 1 kiriş grubunda Tu ≥ φTth (G+W zarfı) ve en az bir elemanda Tu/φTth ∈ [1,00; 1,15]; T = 0; kolon D/C maks ∈ [0,85; 1,00] | yakınlık: Tu/φTth'nin 1,05'e uzaklığı küçükten büyüğe; sonra maliyet |
| N2-C | W-hâkim | kritik kolon D/C(W) / D/C(G) ≥ 1,10 ve D/C(W) ≥ 0,90; ≥ 1 kiriş grubunda rüzgâr belirleyici (`WindGoverns`); T = 0 | D/C(W)/D/C(G) büyükten küçüğe; sonra maliyet |
| N2-D | Kiriş D/C yüksek | ≥ 1 kiriş yüzünde eğilme talebi belirleyici (As > As,min), `FaceDc` ≥ 0,95 ve donatı **iki sıra** (`Rows` = 2); T = 0; kolon D/C maks ∈ [0,85; 1,00] | `FaceDc` büyükten küçüğe; sonra maliyet |

Ortak koşullar:
- **Çeşitlilik:** seçilen 5 tasarım ve n1–n9 arasında ikişer ikişer en az **4** karar değişkeninin indeksi farklı (Hamming uzaklığı ≥ 4). n1–n9 ile bire bir aynı x veya Hamming < 4 adaylar elenir ve elenenler tablosuna yazılır.
- **Kısıt:** T = 0 (programın kendi kısıtlarına göre uygun).
- Bir sınıf için aday yoksa sınıf boş kalır, "ARANDI, BULUNAMADI" yazılır ve kural gevşetilmez (gevşetme yeni yazılı karar ve IA onayı ister).
- Sınıf A1 ve A2, sınıf B, C, D kuralları aynı adayı birden çok sınıfa atamaz: sıra A1, A2, B, C, D; bir aday ilk uygun sınıfa gider.
- **Hedef (başarı ölçütü DEĞİL):** A1/A2 için ETABS kritik kolon D/C ≥ 0,97 beklenir. Program D/C ile ETABS D/C farkı V2d'de ±%2,6 (CD3), bazı satırlarda −%9,5 idi; hedef tutmazsa bu **sonuç olarak** yazılır (tasarım değiştirilmez, yeni aday aranmaz).

## 4. Elenenler tablosu (ETABS görülmeden doldurulur; tüm elenenler yazılır)

| Aday x | Havuz | Elenme nedeni (kural no) | Program özellikleri |
|---|---|---|---|
| (N2 aday üretiminde doldurulur) | | | |

Şablon alanları: aday x; havuz (A/B); nedeni: `Hamming<4 (n#)`, `sınıf özelliği tutmadı`, `sınıfta daha iyi sıralı aday var`, `ortak koşul`. Tablo `04_Results/ex3/v2e/n2/ELENENLER.md` olarak, ilk ETABS koşusundan önce yazılır ve SHA'lanır. (V2d dersi: n3, n4, n8'in elenme gerekçesi kayıtlı değildi: V2D_ERRATA §6.)

## 5. ETABS koşu protokolü (N2 aday seçimi bittikten ve §1 önkoşulları tamamlandıktan sonra)

- ETABS 22.6.0.4035 (tek örnek; aynı anda tek ETABS); P00 birincil (PatLLF = 0) ve P75 eşlik; G ve W oturumları; araç `EtabsEx3De`-türevi (yeni kopya, SHA günlükte).
- Her koşu başında: DLL SHA, EXE SHA, ETABS SHA, `GATES_V5.md` SHA, `v5_gate_table.py` SHA, tasarım x SHA (V2d günlük biçimi korunur).
- Koşu sırası önceden sabit: N2-A1, N2-A2, N2-B, N2-C, N2-D; her biri P00 sonra P75.
- Ham CSV (kolon × kombinasyon; kiriş × kombinasyon) saklanır; kapılar yalnız CSV'den betikle hesaplanır.

## 6. Kapı mimarisi (GATES_V5.md'ye yazılacak taslak; değerler dosya yazılırken donar)

| Kapı | Tanım | Not |
|---|---|---|
| V5-CD3-S (satır düzeyi) | ETABS kritik satırı (ETABS D/C en büyük satır) için program D/C / ETABS D/C ≥ 0,95; ek olarak ETABS D/C ≥ 0,5 × kritik olan her satırda ≥ 0,90 | V4-CD3 yalnız maksimumları karşılaştırıyordu; V2d'de n6 G kritik satırı −%9,5 iken GEÇTİ. Satır eşlemesi (kombinasyon × eleman) şart. |
| V5-CD2 / CD2b | V4 ile aynı eşikler (0,95; yumuşatılmaz) | |
| V5-CD1 (boş-geçiş uyarısı) | ETABS D/C > 1 satırı **ve** program D/C > 1 satırı yoksa durum `BOŞ-GEÇİŞ`; "GEÇTİ" yazılmaz. ETABS kritik D/C ≥ 0,97 olan tasarımlarda dolu sayılır | V4-CD1 boştu (ETABS D/C en çok 0,961) |
| V5-B1/B1b, B2, T-ENV/AL/AT | V4 tanımları + T2 kararına göre güncellenen B2 (kesme sabitleri; V2E_REPORT §3) | Durum sayıları "dolu oturum / boş oturum" ayrı raporlanır (36/36 hatası: V2D_ERRATA §3) |
| V5-P75 | Eşlik raporu (ETABS varsayılanı); alt yüz eksik As ve **kütle üst sınır** etiketli | V2D_ERRATA §10 |
| V5-DESEN | Program zarfı ↔ ACI 6.4.2/6.4.3.3 aileleri ↔ 2^8 sınırı (V2E_REPORT §4) | BİLGİ |
| V5-BOŞ | Her kapı için "dolu / boş" satırı; boş geçiş "GEÇTİ" diye sayılmaz | |

## 7. Kullanım sınırı

N2 tamamlanınca bile "program ETABS ile doğrulandı" cümlesi kurulamaz (N2 beş tasarım ve lifsiz). N2 sonucu: "N2 hold-out ETABS yeniden analizi: kapı sayıları ve sınırlamalar" olarak raporlanır. Kapıları geçmeyen tasarım saklanmaz (KALDI yazılır). Makale metnine giriş kapıları değişmedi (AGENTS kural 1, 10).

## 8. Reddedilen/yapılmayan

- n1–n9 ve V2d ETABS çıktıları N2 adayı seçiminde kullanılmaz (hold-out olmaktan çıkma kuralı).
- N2 koşusu bu planda tetiklenmedi (görev kapsamı dışı).

## 9. Kayıt (N2 başlamadan önce doldurulur)

| Öğe | Değer |
|---|---|
| T2 kararı (IA) | (beklemede) |
| DLL SHA-256 | (beklemede) |
| `Ex3PlanN2` SHA-256 | (beklemede) |
| `GATES_V5.md` SHA-256 | (beklemede) |
| `v5_gate_table.py` SHA-256 | (beklemede) |
| Aday listesi SHA-256 (`04_Results/ex3/v2e/n2/CANDIDATES.csv`) | (beklemede) |
