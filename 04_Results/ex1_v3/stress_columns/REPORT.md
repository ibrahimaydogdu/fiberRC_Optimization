# Ö1 V3 — Kolon P-M-M zorlama testi (SC1–SC7), R10 ve V3-PAT (2026-11-22; taslak, Critic bekliyor)

Kaynak: fork ae8be115 raporu (Claude Code); araç `program_work/EtabsEx1_V3c/` (EtabsEx1_V3b kopyası + `--derive=0`: kolon rho ve beton sınıfı vektörden okunur). Eşikler, kapı betiği ve donmuş DLL'ler değişmedi. Yük ölçeği kullanılmadı; yalnız kesit/rho küçültüldü. Varsayılan mod O1-P için V3 `evalonly` ile satır satır aynı (regresyon). Tüm SC tasarımları T > 0: **uygunluk iddiası yok**, yalnız kapı/duyarlılık sınaması.

## 1) Zorlama testi
| Kod | Kolonlar | Program maliyeti (TL) | ETABS maks kolon D/C |
|---|---|---|---|
| SC1 | 300×300, rho 1 % | 1 129 921 | 1,106 |
| SC2 | 300×300, rho 1 %, küçük kirişler | 1 044 118 | 1,087 |
| SC3 | 300×300, rho 2 % | 1 197 312 | 1,054 |
| SC4 | 300×400, rho 1 % | 1 172 981 | 0,841 |
| SC5 | 400×300, rho 1 % | 1 174 750 | 0,831 |
| SC6 | S12 300×300, S34 350×350 | 1 150 999 | 1,092 |
| SC7 | 300×350, rho 1 % | 1 151 135 | 0,953 |

- ETABS D/C 0,8–1,3 bandında 30 kolon×birleşim satırı; hepsi C111/C211 (1. kat iç kolonlar, simetrik çift), U1 ve iki E411. **Bağımsız satır 15**; E412 ve diğer kolon tipleri banda girmedi.
- CD1–CD3 7/7 geçti. Bant içi program(üretim)/ETABS: min 0,980, medyan 1,122, maks 1,132; bantta < 0,95 yok. Dikdörtgen kolonlarda program ETABS'in %1–2 altında (SC4 0,982, SC5 0,980, SC7 0,990), yönelimden bağımsız (SC4 ↔ SC5).
- Çıplak radyal D/C ETABS'in 0,81–0,94 katı (medyan 0,83); fark üretim e_min ve δns ile kapanıyor. **"Program radyal D/C ETABS ile uyuşuyor" denmez.**
- **DÜZELTME (Critic, ham veriden):** ETABS D/C > 1 olan satır **8** (SC1, SC2, SC3, SC6 × C111/C211 = 4 bağımsız nokta), hepsi U1 (gravite). Üretim D/C 8/8'de > 1; **radyal** D/C yalnız SC1 (1,012) ve SC6 (1,001) için > 1, SC2 (0,983) ve SC3 (0,930) için < 1 iken ETABS 1,087 ve 1,054. Yani kısıtta radyal nicelik kullanılırsa "ETABS ihlal eder, program etmez" durumu **gözlendi**; kısıt niceliği belirtilmeden "gözlenmedi" yazılamaz. (Önceki "yalnız 2 satır" ifadesi yanlıştı.)
- **Rejimler:** program/ETABS oranı U1'de 0,98–1,01, E411'de 1,12–1,13: iki rejim, "medyan 1,122" tek sayı olarak yanıltıcı. SC tasarımları zayıf-kolon rejiminde (ΣMnc/ΣMnb 0,44–0,61, birleşim oranı 1,0–1,17, Q 0,10–0,22): sonuç optimum bölgesine (D/C ≤ 0,5) aktarılamaz. Bağımsız satır "≥ 30" hedefi karşılanmadı (≈ 6 geometri, tek kolon tipi); sismik P-M-M sınanmadı.
- FE1–FE4, ΣFz, ORD, B1b, B2b, N, CV 7/7 geçti. V3-B3 7/7 KALDI (0,696–0,712). V3-B1 6/7 KALDI (0,932–0,979; yalnız küçük kolon + yüksek Q, neden açık). V3-Q 7/7 KALDI (tasarımlar zaten Q ≤ 0,05 değil; ETABS-işlenmiş ↔ program ≤ %0,012).
- **V3-JT (açık, güvensiz yönde):** program birleşim kesme oranı ETABS'in altında: SC4 −%24,9, SC7 −%23,4, SC5 −%18,7, SC1 −%12,2, SC6 −%10,8, SC3 −%10,4, SC2 −%4,8. Kök neden kanıtlanmadı. Hipotez (ÇIKARIM, sınanmadı): program kolon kesmesi ETABS'in ≈ 2 katı → Vu = T − V_kolon küçülüyor.

**Critic düzeltmeleri (JT/Q):** yönetici (maks) birleşim oranı 7/7 SC tasarımında uyuşuyor (−%0,7…+%3,8); −%25 sapmalar yönetmeyen birleşimlerde. R11'de yönetici birleşimin kendisi −%17 (ETABS oranı 0,66, bağlayıcı değil). Başarısızlar simetrik çift ve katsayı gibi: R11 0,661/0,549 = 1,204 ≈ 1,2 → ACI 18.8.4 birleşim sınıfı/γ farkı olabilir (ÇIKARIM, sınanmadı). "Kolon kesmesi ≈ 2×" hipotezi CV'den türemiş; CV tasarım kesmesi, birleşim Vu'sundaki analiz kesmesi değil → hipotez zayıf. V3-Q plan tanımına göre uyum kapısıdır (≤ %1); fark ≤ %0,012 → **GEÇTİ**; "KALDI" Q ≤ 0,05 uygunluğunun karışmasından (R02 0,05001 ↔ 0,05000 yuvarlama). **R12 lifli (144,55 kg): JT/B1b/B1 satırları plan kuralıyla KALDI değil BİLGİ**; R11 lif 0 kg → KALDI geçerli. "Kademe JT GEÇTİ, JT genel uyuşuyor" yasak (Kademe tek kesit ailesi).

## 2) R10 (12 tasarım, T = 0, seed 20261122, 6 tabaka × 2)
- Maliyet eşleşmesi 12/12 (`R10/check.csv`). Lif: fibre bayraklı 6 tasarımın yalnız R12'sinde (144,55 kg).
- FE1–FE3, FE4, ΣFz, ORD, CD1–CD3, CV, B2b, N, DR 12/12 GEÇTİ. FE en büyük %0,327 (R12 FE1; uyarı eşiği %0,3 R02 ve R12'de aşıldı, kapı %0,5 geçti).
- V3-B3 12/12 KALDI (0,525–0,792). V3-SCWB 12/12 KALDI (program +%2,37…+%3,32 yüksek). V3-B2(i) 10/12 KALDI (0,929–0,939). V3-JT 10/12 GEÇTİ; KALDI R11 (−%16,9), R12 (−%14,8) — Kademe 1/2 ile çelişir. V3-B1b KALDI R04 (1,0001), R12 (1,0571, lif katkısız). V3-B1 KALDI R12 (0,964). V3-Q R02: 0,05001 (yuvarlama düzeyi).
- Kolon D/C ETABS maks 0,247–0,462: R10 kolon P-M kısıtını sınamıyor.

## 3) V3-PAT (ETABS'siz, tek desen) — `../V3_PAT_note.md`
U1 gerekli As, dört deprem birleşimi en büyüğüne karşı: alt As'ta gravite 44–48/68 kirişte belirleyici (O1-P 48, P2 44, ACT1 48); üst As 14–20/68; Av/s 0/68. Desenli ETABS adımı koşulmadı: "desen etkisi tasarımı belirlemez" yazmak yasak.

## Yasak iddialar (bu bölüm için)
"ETABS kolon P-M-M'yi doğruladı", "program radyal D/C ETABS ile uyuşuyor", "birleşim kesmesi doğrulandı", "tüm optimumlar doğrulandı", "kolon kısıtı aktif/pasif" (yalnız zorlama koşulunda ve tek kolon tipinde gözlem).

## Açık
JT kök nedeni; kolon bandı tek tip/kat; V3-B1 sapması; PAT adım 2; R11/R12 JT KALDI nedeni.
