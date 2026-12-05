# Ö3 V3a: v5_gate_table.py çıktısı (GATES_V5 TASLAK; koşu)

Etiket: İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. **TASLAK, DONDURULMADI.** Hiçbir sayı makale bulgusu değildir; "doğrulandı" yok. Sütunlar: A: kampanya konfigürasyonu (NoNonSwayExemption AÇIK, ACI kesme d); B: ETABS-hizalı (bayrak AÇIK; kesme: ETABS sabitleri + Vu uç, post-processing); X: BİLGİ (ACI-muafiyetli tek-FE yeniden değerlendirme).

Eşikler: `THR` sabiti (betik başı), kuru koşudan önce yazıldı; **"n1–n9'dan türetildi, post-hoc kalibre"** etiketli olanlar bağımsız sınama sayılmaz. Dolu/boş: her kapı satırı "dolu/boş" sayısını yazar; boş geçiş "GEÇTİ" sayılmaz.

| Tasarım | PatLLF | Kapı | Sütun | Oturum | Ölçülen | Durum | dolu/boş |
|---|---|---|---|---|---|---|---|
| V3-1 | P00 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-1 | P00 | V5-B1 alt | A=B | G | min 1.0000 (E39), max 1.0272 (E32); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-1 | P00 | V5-B1 üst | A=B | W | min 1.0000 (E28), max 1.0000 (E42); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-1 | P00 | V5-B1 alt | A=B | W | min 1.0000 (E26), max 1.0296 (E19); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-1 | P00 | V5-B1b | A=B | G+W | max 1.000001 (E27 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| V3-1 | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9590 (E27), max 0.9596 (E21); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 4/20 |
| V3-1 | P00 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999795 (E27), max 0.999801 (E21); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BOŞ-GEÇİŞ | 4/20 |
| V3-1 | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-1 | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-1 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 347 (ETABS D/C > 0,3); min 0.977, maks 1.141; <0,95: 0; kritik satır 1.038 | BİLGİ | 347/67 |
| V3-1 | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 347; min 0.977, maks 1.155; <0,95: 0; kritik satır program/ETABS 1.083; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 0; işaret: program>ETABS 332 / <ETABS 15 | GEÇTİ | 347/0 |
| V3-1 | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | GEÇTİ | 347/0 |
| V3-1 | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6416; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-1 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 77 (ETABS D/C > 0,3); min 0.984, maks 1.353; <0,95: 0; kritik satır 1.083 | BİLGİ | 77/31 |
| V3-1 | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7630; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-1 | P75 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-1 | P75 | V5-B1 alt | A=B | G | min 0.7581 (E28), max 1.0078 (E32); band dışı 20; sentinel 0 | KALDI | 24/0 |
| V3-1 | P75 | V5-B1 üst | A=B | W | min 1.0000 (E28), max 1.0000 (E42); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-1 | P75 | V5-B1 alt | A=B | W | min 1.0000 (E26), max 1.0296 (E19); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-1 | P75 | V5-B1b | A=B | G+W | max 1.319118 (E27 alt); tolerans dışı 4 yüz | KALDI | 48/0 |
| V3-1 | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 4 yüz, ≈ 26.30 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| V3-1 | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9590 (E27), max 0.9596 (E21); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 4/20 |
| V3-1 | P75 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999795 (E27), max 0.999801 (E21); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BİLGİ(BOŞ-GEÇİŞ) | 4/20 |
| V3-1 | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-1 | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-1 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 347 (ETABS D/C > 0,3); min 0.977, maks 1.141; <0,95: 0; kritik satır 1.038 | BİLGİ | 347/67 |
| V3-1 | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6416; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-1 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 77 (ETABS D/C > 0,3); min 0.984, maks 1.353; <0,95: 0; kritik satır 1.083 | BİLGİ | 77/31 |
| V3-1 | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7630; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-2 | P00 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-2 | P00 | V5-B1 alt | A=B | G | min 1.0000 (E39), max 1.0270 (E32); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-2 | P00 | V5-B1 üst | A=B | W | min 1.0000 (E28), max 1.0000 (E21); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-2 | P00 | V5-B1 alt | A=B | W | min 1.0000 (E26), max 1.0281 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-2 | P00 | V5-B1b | A=B | G+W | max 1.000001 (E27 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| V3-2 | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9582 (E22), max 0.9585 (E28); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 4/20 |
| V3-2 | P00 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999789 (E22), max 0.999792 (E28); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BOŞ-GEÇİŞ | 4/20 |
| V3-2 | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-2 | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-2 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 327 (ETABS D/C > 0,3); min 0.977, maks 1.142; <0,95: 0; kritik satır 1.060 | BİLGİ | 327/87 |
| V3-2 | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 327; min 0.977, maks 1.142; <0,95: 0; kritik satır program/ETABS 1.094; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 0; işaret: program>ETABS 312 / <ETABS 15 | GEÇTİ | 327/0 |
| V3-2 | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | GEÇTİ | 327/0 |
| V3-2 | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6043; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-2 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 72 (ETABS D/C > 0,3); min 0.998, maks 1.389; <0,95: 0; kritik satır 1.081 | BİLGİ | 72/36 |
| V3-2 | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7520; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-2 | P75 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-2 | P75 | V5-B1 alt | A=B | G | min 0.7520 (E27), max 1.0066 (E31); band dışı 20; sentinel 0 | KALDI | 24/0 |
| V3-2 | P75 | V5-B1 üst | A=B | W | min 1.0000 (E28), max 1.0000 (E21); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-2 | P75 | V5-B1 alt | A=B | W | min 1.0000 (E26), max 1.0281 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-2 | P75 | V5-B1b | A=B | G+W | max 1.329726 (E27 alt); tolerans dışı 4 yüz | KALDI | 48/0 |
| V3-2 | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 4 yüz, ≈ 27.93 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| V3-2 | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9582 (E22), max 0.9585 (E28); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 4/20 |
| V3-2 | P75 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999789 (E22), max 0.999792 (E28); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BİLGİ(BOŞ-GEÇİŞ) | 4/20 |
| V3-2 | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-2 | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-2 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 327 (ETABS D/C > 0,3); min 0.977, maks 1.142; <0,95: 0; kritik satır 1.060 | BİLGİ | 327/87 |
| V3-2 | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6043; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-2 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 72 (ETABS D/C > 0,3); min 0.998, maks 1.389; <0,95: 0; kritik satır 1.081 | BİLGİ | 72/36 |
| V3-2 | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7520; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-3 | P00 | V5-B1 üst | A=B | G | min 1.0000 (E39), max 1.0000 (E42); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-3 | P00 | V5-B1 alt | A=B | G | min 1.0000 (E39), max 1.0274 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-3 | P00 | V5-B1 üst | A=B | W | min 1.0000 (E28), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-3 | P00 | V5-B1 alt | A=B | W | min 1.0000 (E20), max 1.0288 (E19); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-3 | P00 | V5-B1b | A=B | G+W | max 1.000001 (E21 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| V3-3 | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9489 (E28), max 0.9500 (E22); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 4/20 |
| V3-3 | P00 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999716 (E28), max 0.999724 (E22); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BOŞ-GEÇİŞ | 4/20 |
| V3-3 | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-3 | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-3 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 322 (ETABS D/C > 0,3); min 0.990, maks 1.144; <0,95: 0; kritik satır 1.050 | BİLGİ | 322/92 |
| V3-3 | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 322; min 0.990, maks 1.173; <0,95: 0; kritik satır program/ETABS 1.086; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 14; işaret: program>ETABS 308 / <ETABS 14 | GEÇTİ | 322/0 |
| V3-3 | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | GEÇTİ | 322/0 |
| V3-3 | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.5994; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-3 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 66 (ETABS D/C > 0,3); min 0.963, maks 1.351; <0,95: 0; kritik satır 1.031 | BİLGİ | 66/42 |
| V3-3 | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6957; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-3 | P75 | V5-B1 üst | A=B | G | min 1.0000 (E39), max 1.0000 (E42); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-3 | P75 | V5-B1 alt | A=B | G | min 0.7464 (E27), max 1.0075 (E31); band dışı 20; sentinel 0 | KALDI | 24/0 |
| V3-3 | P75 | V5-B1 üst | A=B | W | min 1.0000 (E28), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-3 | P75 | V5-B1 alt | A=B | W | min 1.0000 (E20), max 1.0288 (E19); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-3 | P75 | V5-B1b | A=B | G+W | max 1.339727 (E27 alt); tolerans dışı 4 yüz | KALDI | 48/0 |
| V3-3 | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 4 yüz, ≈ 25.69 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| V3-3 | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9489 (E28), max 0.9500 (E22); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 4/20 |
| V3-3 | P75 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999716 (E28), max 0.999724 (E22); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BİLGİ(BOŞ-GEÇİŞ) | 4/20 |
| V3-3 | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-3 | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-3 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 322 (ETABS D/C > 0,3); min 0.990, maks 1.144; <0,95: 0; kritik satır 1.050 | BİLGİ | 322/92 |
| V3-3 | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.5994; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-3 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 66 (ETABS D/C > 0,3); min 0.963, maks 1.351; <0,95: 0; kritik satır 1.031 | BİLGİ | 66/42 |
| V3-3 | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6957; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-4 | P00 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-4 | P00 | V5-B1 alt | A=B | G | min 1.0000 (E39), max 1.0265 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-4 | P00 | V5-B1 üst | A=B | W | min 1.0000 (E34), max 1.0000 (E36); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-4 | P00 | V5-B1 alt | A=B | W | min 1.0000 (E39), max 1.0364 (E32); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-4 | P00 | V5-B1b | A=B | G+W | max 1.000001 (E27 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| V3-4 | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9444 (E21), max 0.9470 (E27); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 4/20 |
| V3-4 | P00 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999679 (E21), max 0.999700 (E27); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BOŞ-GEÇİŞ | 4/20 |
| V3-4 | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-4 | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-4 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 241 (ETABS D/C > 0,3); min 0.956, maks 1.221; <0,95: 0; kritik satır 1.021 | BİLGİ | 241/173 |
| V3-4 | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 241; min 0.975, maks 1.260; <0,95: 0; kritik satır program/ETABS 1.070; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 112; işaret: program>ETABS 226 / <ETABS 15 | GEÇTİ | 241/0 |
| V3-4 | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | GEÇTİ | 241/0 |
| V3-4 | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.5627; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-4 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 50 (ETABS D/C > 0,3); min 0.940, maks 1.323; <0,95: 1; kritik satır 1.013 | BİLGİ | 50/58 |
| V3-4 | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6811; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-4 | P75 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-4 | P75 | V5-B1 alt | A=B | G | min 0.7491 (E27), max 1.0071 (E31); band dışı 20; sentinel 0 | KALDI | 24/0 |
| V3-4 | P75 | V5-B1 üst | A=B | W | min 1.0000 (E34), max 1.0000 (E36); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-4 | P75 | V5-B1 alt | A=B | W | min 1.0000 (E39), max 1.0364 (E32); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-4 | P75 | V5-B1b | A=B | G+W | max 1.335023 (E27 alt); tolerans dışı 4 yüz | KALDI | 48/0 |
| V3-4 | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 4 yüz, ≈ 22.10 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| V3-4 | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9444 (E21), max 0.9470 (E27); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 4/20 |
| V3-4 | P75 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999679 (E21), max 0.999700 (E27); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BİLGİ(BOŞ-GEÇİŞ) | 4/20 |
| V3-4 | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-4 | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-4 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 241 (ETABS D/C > 0,3); min 0.956, maks 1.221; <0,95: 0; kritik satır 1.021 | BİLGİ | 241/173 |
| V3-4 | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.5627; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-4 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 50 (ETABS D/C > 0,3); min 0.940, maks 1.323; <0,95: 1; kritik satır 1.013 | BİLGİ | 50/58 |
| V3-4 | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6811; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-5 | P00 | V5-B1 üst | A=B | G | min 1.0000 (E39), max 1.0000 (E38); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-5 | P00 | V5-B1 alt | A=B | G | min 1.0000 (E39), max 1.0335 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-5 | P00 | V5-B1 üst | A=B | W | min 1.0000 (E39), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-5 | P00 | V5-B1 alt | A=B | W | min 1.0000 (E20), max 1.0281 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-5 | P00 | V5-B1b | A=B | G+W | max 1.000001 (E27 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| V3-5 | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9323 (E33), max 0.9623 (E22); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| V3-5 | P00 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999548 (E33), max 0.999822 (E22); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | GEÇTİ | 6/18 |
| V3-5 | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-5 | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-5 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 300 (ETABS D/C > 0,3); min 0.983, maks 1.121; <0,95: 0; kritik satır 1.107 | BİLGİ | 300/114 |
| V3-5 | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 300; min 1.056, maks 1.164; <0,95: 0; kritik satır program/ETABS 1.159; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 66; işaret: program>ETABS 300 / <ETABS 0 | KALDI | 300/0 |
| V3-5 | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | KALDI | 300/0 |
| V3-5 | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6294; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-5 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 63 (ETABS D/C > 0,3); min 0.975, maks 1.438; <0,95: 0; kritik satır 1.138 | BİLGİ | 63/45 |
| V3-5 | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7805; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-5 | P75 | V5-B1 üst | A=B | G | min 1.0000 (E39), max 1.0000 (E38); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-5 | P75 | V5-B1 alt | A=B | G | min 0.7082 (E21), max 0.9934 (E32); band dışı 20; sentinel 0 | KALDI | 24/0 |
| V3-5 | P75 | V5-B1 üst | A=B | W | min 1.0000 (E39), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-5 | P75 | V5-B1 alt | A=B | W | min 1.0000 (E20), max 1.0281 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| V3-5 | P75 | V5-B1b | A=B | G+W | max 1.412021 (E21 alt); tolerans dışı 4 yüz | KALDI | 48/0 |
| V3-5 | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 4 yüz, ≈ 35.87 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| V3-5 | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9323 (E33), max 0.9623 (E22); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| V3-5 | P75 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999548 (E33), max 0.999822 (E22); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BİLGİ(GEÇTİ) | 6/18 |
| V3-5 | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-5 | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| V3-5 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 300 (ETABS D/C > 0,3); min 0.983, maks 1.121; <0,95: 0; kritik satır 1.107 | BİLGİ | 300/114 |
| V3-5 | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6294; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| V3-5 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 63 (ETABS D/C > 0,3); min 0.975, maks 1.438; <0,95: 0; kritik satır 1.138 | BİLGİ | 63/45 |
| V3-5 | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7805; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |

## Kuru koşu çapraz kontrolü (betik hatası içindir; eşik değişimi YOK)


## Karar hücreleri (birincil)

Birincil: **B/P00** (kimlik: eğilme B1/B1b, KESME-B, burulma) ve **A/P00** (kullanım: kampanya konfigürasyonunun ETABS'e karşı kolon CD3 yönlü durumu). Diğer tüm hücreler (P75, W oturumu, X sütunu, V5-CD3 B=A tekrarı, V5-P75, V5-MAX) **BİLGİ**. "CD3 A sütununda GEÇTİ" eşleşme kanıtı sayılmaz (iki zıt işaretli sapma birbirini götürebilir); yönlü sayı (program>ETABS / <ETABS) yazılır.

| Kapı | Karar hücresi | Rol |
|---|---|---|
| V5-B1 / B1b (üst, alt) | B/P00 (A=B) | KİMLİK |
| V5-KESME | B/P00 | KİMLİK = hesap yeniden üretimi (program doğrulaması DEĞİL) |
| V5-T-ENV / T-AL / T-AT | B/P00 | KİMLİK |
| V5-CD1 / CD2 | A/P00 | KULLANIM (boş-geçiş yazılır) |
| V5-CD3 | A/P00 | KULLANIM, yönlü; eşleşme iddiası YOK |
| V5-KESME A (Vu(d)) | A/P00 | BİLGİ (beklenen < 1) |
| V5-P75, V5-MAX | - | BİLGİ (kiriş yeniden kontrolü totolojik; max kuralı ΔC raporu) |
| V5-DESEN | - | BİLGİ |
| P75 tüm hücreler | - | BİLGİ (zorunlu eşlik) |

## Durdurma / karar ağacı (TASLAK; N2 başlamadan önce dondurulur; IA onayı)

| Durum (karar hücresi) | Eylem | Sayaç |
|---|---|---|
| B/P00 KALDI (B1 / B1b / KESME-B / T-ENV): program formül/kod farkı | DURDUR; PCR taslağı (kod hatası mı, ETABS sabit mi: ayrıştırma); N2 sonucu program/kural ayarında kullanılmaz; düzeltme sonrası N3 + yeni SHA | N3 sayacı +1; N3 sonrası ikinci KALDI = sınırlama beyanı, IA kararı |
| A/P00 kolon CD3 üst bant (>1,10) veya satır alt sınır (<0,90) | BİLGİ + "aşırı muhafazakâr/güvensiz (nedeni AÇIK)"; program değişmez; sınırlama bölümüne | - |
| A/P00 kolon CD1 KALDI (ETABS D/C > 1, program ≤ 1) | DURDUR (güvensiz yön); PCR taslağı (kapasite/talep ayrıştırma V2f); N3 | N3 +1 |
| BOŞ-GEÇİŞ (dolu < eşik) | GEÇTİ yazılmaz; "ÖLÇÜLEMEDİ (boş)" ve sınıf eksikliği N3 tasarım adayı olarak not; program değişmez | - |
| P75 eşlik: ETABS As > program (eksik) | BİLGİ; max(program, ETABS) raporu (MAX_RULE); program/kural ayarı YOK | - |
| Ham veri / betik hatası | koşu geçersiz; betik düzeltilir; yeni SHA; koşu tekrarı | N2 tekrarı yazılır |

Kural: N2 sonucu program/kural ayarında kullanılmaz; ayar gerekirse N3 + yeni dondurma. Kapıda eşik gevşetilmez. Eşiklerin kökeni: bkz. betik başı etiketleri.


Betik SHA-256: `2c8181a45caba8d740a069474c0a41510e09b87bfa16a64388c7b3fcc3447362` (bu çalıştırmadaki dosya)
