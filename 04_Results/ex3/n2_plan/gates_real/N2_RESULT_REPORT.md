# N2 ETABS sonucu: kapı sayıları ve sınırlamalar (2026-12-03)

**Etiket:** betimsel kapı raporu; **doğrulama DEĞİLDİR**, makale bulgusu değildir (AGENTS kural 1, 10; GATES_V5 §7–§8). N2 = 3 tasarım (B, D, F-post-hoc), lifsiz kapasite, ETABS 22.6.0.4035, K2 AÇIK, K4 KAPALI. A1, A2, C, E "ARANDI, BULUNAMADI". Hiçbir tasarım, program veya eşik ETABS sonucuna göre değiştirilmedi. Kapı betiği `v5_gate_table_v2.py` v2.1 SHA `2c8181a4…7362`, `GATES_V5.md` SHA `c7ee72df…d258` (koşu günlüklerinin başında kayıtlı; hepsi 6 koşuda aynı), ETABS.exe `e672b6a1…be3a` 22.6.0.4035, ETABSv1.dll `1c7ade5f…1e63`. Koşucu `EtabsEx3Dh.exe` `c5e651cc…1757`, T1 `Ex3Model.dll` `8ddbb862…dfd9` (bilinen not). 6/6 koşu çıkış kodu 0, DONE var. Çıktı SHA'ları: `N2_ETABS_OUTPUTS_SHA256SUMS.txt`, `GATES_OUTPUT_SHA256SUMS.txt`.

## 1. Altı karar hücresi (P00; P75 yalnız BİLGİ eşlik)
| Tasarım | KESME-B / B-P00 | CD3-A / A-P00 (G oturumu) |
|---|---|---|
| N2-B | **GEÇTİ**: oran 0,99967–0,99985; band dışı 0; Av,min üstü dolu 6 eleman | **KALDI**: alt 0,982 (≥ 0,95 sağlandı); **üst: kritik satır program/ETABS = 1,113 > 1,10**; maks 1,472 |
| N2-D | **BOŞ-GEÇİŞ**: oran 0,99972–0,99979; dolu 4 eleman < 6 ⇒ "GEÇTİ" yazılmaz | **GEÇTİ**: alt 0,975; kritik satır 1,073 ≤ 1,10; maks satır 1,512 (kritik değil) |
| N2-F | **GEÇTİ**: oran 0,99952–0,99982; band dışı 0; dolu 8 eleman | **KALDI**: alt 0,990; **kritik satır 1,228 > 1,10**; maks 1,230 |

Toplam: KESME-B 2 GEÇTİ + 1 BOŞ-GEÇİŞ; CD3-A 1 GEÇTİ + 2 KALDI. "3/3", "6/6" veya "program ETABS ile doğrulandı" denmez.

## 2. Diğer kapılar (N2, P00)
- **V5-B1 / B1b (eğilme):** 3 tasarımda GEÇTİ (band dışı 0; oran 0,9983–1,0320; B1b max 1,000002–1,000003). Not: N2-F alt yüz oranı 1,032, N2-D 1,023 (üst bant 1,10'un içinde).
- **V5-CD1:** 3 tasarımda **BOŞ-GEÇİŞ** (ETABS D/C > 1 olan kolon satırı yok; ETABS kritik D/C 0,59–0,78). "Kolon D/C > 1 tarafı sınandı" denmez.
- **V5-T-ENV:** N2-B W oturumu GEÇTİ (dolu 4); N2-D W GEÇTİ (4); N2-F her iki oturumda BOŞ-GEÇİŞ; G oturumları BOŞ-GEÇİŞ. V5-T-AL (W): B ve D GEÇTİ (dolu 4), F için hücre yok.
- **V5-KESME A sütunu (Vu(d), BİLGİ):** oran 0,93–0,975 (beklenen < 1); B 6, D 4, F 8 satır "band dışı", yalnız bilgi.
- **X sütunu (ACI muafiyetli, BİLGİ):** kritik satır G: B 1,086; D 1,016; F 1,182; alt eşiğin altı satır: F'de 38 (G) ve 7 (W), B ve D'de 0.

## 3. Yorum sınırları
1. **CD3 KALDI yönü:** alt bant sağlandı (program D/C ETABS'ten düşük değil); kalan, üst bant (program/ETABS 1,113 ve 1,228): program kolon D/C'yi ETABS'ten **yüksek** (muhafazakâr) hesaplıyor. Bu yön güvenli tarafta olsa da kapı eşiği gevşetilmez; "KALDI" olarak raporlanır. Nedeni (K2 AÇIK ile δns muafiyeti vb.) bu raporda **açıklanmadı**; N2-F'de 1,228 ile fark büyük ve sınıf post-hoc seçildi.
2. **Küçük örnek:** her kapı için 3 tasarım; istatistik veya genelleme yok. Kapıların eşiklerinden biri (KESME_MIN_DOLU_ELEMAN = 6) n1–n9'dan türetilmiş, post-hoc kalibre (betik başı etiketi); N2-D'nin BOŞ-GEÇİŞ'i bu eşiğe bağlıdır (4 dolu eleman).
3. **KESME-B B sütunu** hesap yeniden üretimidir (FEM uç Vu + ETABS sabitleri ↔ ETABS Av/s); ETABS Vu'su okunmadı (IA kararı 1). Oranlar ≈ 1 beklenen yeniden-üretim özdeşliğini gösterir, bağımsız doğrulama değildir.
4. **stderr:** 6 koşunun hepsinde 132 bayt, aynı iki satır: `Cannot open file ... BufferFileIn::BufferFileIn() fileName = .Y_`. ETABS'in dahili geçici dosya mesajı olabilir; kökeni ve sonuca etkisi **doğrulanmadı** (çıkış kodu 0, sonuç dosyaları tam). Açık madde.
5. **Eksenel çekme "0 / tanımsız" ayrımı:** bu koşularda ETABS tarafında ayrıca teyit edilmedi (açık madde, WP-8 notu).
6. N2-F post-hoc seçildi (IA 2026-12-02). Lifli kesit ETABS'te yok. V3 hold-out (gerçek optimumlar) yapılmadı.
