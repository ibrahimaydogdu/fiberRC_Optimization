# Ö3 V3a: v5_gate_table.py çıktısı (GATES_V5 TASLAK; koşu)

Etiket: İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. **TASLAK, DONDURULMADI.** Hiçbir sayı makale bulgusu değildir; "doğrulandı" yok. Sütunlar: A: kampanya konfigürasyonu (NoNonSwayExemption AÇIK, ACI kesme d); B: ETABS-hizalı (bayrak AÇIK; kesme: ETABS sabitleri + Vu uç, post-processing); X: BİLGİ (ACI-muafiyetli tek-FE yeniden değerlendirme).

Eşikler: `THR` sabiti (betik başı), kuru koşudan önce yazıldı; **"n1–n9'dan türetildi, post-hoc kalibre"** etiketli olanlar bağımsız sınama sayılmaz. Dolu/boş: her kapı satırı "dolu/boş" sayısını yazar; boş geçiş "GEÇTİ" sayılmaz.

| Tasarım | PatLLF | Kapı | Sütun | Oturum | Ölçülen | Durum | dolu/boş |
|---|---|---|---|---|---|---|---|
| N2-B | P00 | V5-B1 üst | A=B | G | min 1.0000 (E39), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-B | P00 | V5-B1 alt | A=B | G | min 1.0000 (E39), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-B | P00 | V5-B1 üst | A=B | W | min 0.9989 (E32), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-B | P00 | V5-B1 alt | A=B | W | min 0.9986 (E32), max 1.0000 (E38); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-B | P00 | V5-B1b | A=B | G+W | max 1.000002 (E27 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| N2-B | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9429 (E33), max 0.9664 (E21); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| N2-B | P00 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999666 (E27), max 0.999854 (E21); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | GEÇTİ | 6/18 |
| N2-B | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| N2-B | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| N2-B | P00 | V5-T-AL | A=B | W | min 0.9971, max 0.9971; band dışı 0 | GEÇTİ | 4/20 |
| N2-B | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 347 (ETABS D/C > 0,3); min 0.982, maks 1.443; <0,95: 0; kritik satır 1.086 | BİLGİ | 347/67 |
| N2-B | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 347; min 0.982, maks 1.472; <0,95: 0; kritik satır program/ETABS 1.113; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 116; işaret: program>ETABS 330 / <ETABS 17 | KALDI | 347/0 |
| N2-B | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | KALDI | 347/0 |
| N2-B | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.5925; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-B | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 64 (ETABS D/C > 0,3); min 0.988, maks 1.489; <0,95: 0; kritik satır 1.045 | BİLGİ | 64/44 |
| N2-B | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6841; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-B | P75 | V5-B1 üst | A=B | G | min 1.0000 (E39), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-B | P75 | V5-B1 alt | A=B | G | min 0.7141 (E21), max 0.9401 (E31); band dışı 24; sentinel 0 | KALDI | 24/0 |
| N2-B | P75 | V5-B1 üst | A=B | W | min 0.9989 (E32), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-B | P75 | V5-B1 alt | A=B | W | min 0.9986 (E32), max 1.0000 (E38); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-B | P75 | V5-B1b | A=B | G+W | max 1.307313 (E27 alt); tolerans dışı 4 yüz | KALDI | 48/0 |
| N2-B | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 4 yüz, ≈ 22.17 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| N2-B | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9429 (E33), max 0.9664 (E21); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| N2-B | P75 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999666 (E27), max 0.999854 (E21); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BİLGİ(GEÇTİ) | 6/18 |
| N2-B | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| N2-B | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| N2-B | P75 | V5-T-AL | A=B | W | min 0.9971, max 0.9971; band dışı 0 | GEÇTİ | 4/20 |
| N2-B | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 347 (ETABS D/C > 0,3); min 0.982, maks 1.443; <0,95: 0; kritik satır 1.086 | BİLGİ | 347/67 |
| N2-B | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.5925; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-B | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 64 (ETABS D/C > 0,3); min 0.988, maks 1.489; <0,95: 0; kritik satır 1.045 | BİLGİ | 64/44 |
| N2-B | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6841; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-D | P00 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-D | P00 | V5-B1 alt | A=B | G | min 1.0000 (E39), max 1.0094 (E34); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-D | P00 | V5-B1 üst | A=B | W | min 0.9987 (E38), max 1.0000 (E36); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-D | P00 | V5-B1 alt | A=B | W | min 0.9983 (E38), max 1.0234 (E25); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-D | P00 | V5-B1b | A=B | G+W | max 1.000002 (E21 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| N2-D | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9501 (E28), max 0.9583 (E21); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 4/20 |
| N2-D | P00 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999723 (E28), max 0.999789 (E21); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BOŞ-GEÇİŞ | 4/20 |
| N2-D | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| N2-D | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| N2-D | P00 | V5-T-AL | A=B | W | min 0.9972, max 0.9972; band dışı 0 | GEÇTİ | 4/20 |
| N2-D | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 279 (ETABS D/C > 0,3); min 0.951, maks 1.485; <0,95: 0; kritik satır 1.016 | BİLGİ | 279/135 |
| N2-D | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 279; min 0.975, maks 1.512; <0,95: 0; kritik satır program/ETABS 1.073; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 106; işaret: program>ETABS 264 / <ETABS 15 | GEÇTİ | 279/0 |
| N2-D | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | GEÇTİ | 279/0 |
| N2-D | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6726; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-D | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 58 (ETABS D/C > 0,3); min 0.978, maks 1.518; <0,95: 0; kritik satır 1.005 | BİLGİ | 58/50 |
| N2-D | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7757; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-D | P75 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-D | P75 | V5-B1 alt | A=B | G | min 0.7699 (E27), max 0.9561 (E34); band dışı 24; sentinel 0 | KALDI | 24/0 |
| N2-D | P75 | V5-B1 üst | A=B | W | min 0.9987 (E38), max 1.0000 (E36); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-D | P75 | V5-B1 alt | A=B | W | min 0.9983 (E38), max 1.0234 (E25); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-D | P75 | V5-B1b | A=B | G+W | max 1.252241 (E21 alt); tolerans dışı 2 yüz | KALDI | 48/0 |
| N2-D | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 2 yüz, ≈ 16.00 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| N2-D | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9501 (E28), max 0.9583 (E21); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 4/20 |
| N2-D | P75 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999723 (E28), max 0.999789 (E21); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BİLGİ(BOŞ-GEÇİŞ) | 4/20 |
| N2-D | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| N2-D | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| N2-D | P75 | V5-T-AL | A=B | W | min 0.9972, max 0.9972; band dışı 0 | GEÇTİ | 4/20 |
| N2-D | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 279 (ETABS D/C > 0,3); min 0.951, maks 1.485; <0,95: 0; kritik satır 1.012 | BİLGİ | 279/135 |
| N2-D | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6726; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-D | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 58 (ETABS D/C > 0,3); min 0.978, maks 1.518; <0,95: 0; kritik satır 1.005 | BİLGİ | 58/50 |
| N2-D | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7757; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-F | P00 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E41); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-F | P00 | V5-B1 alt | A=B | G | min 1.0000 (E39), max 1.0320 (E34); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-F | P00 | V5-B1 üst | A=B | W | min 1.0000 (E39), max 1.0000 (E41); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-F | P00 | V5-B1 alt | A=B | W | min 1.0000 (E40), max 1.0317 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-F | P00 | V5-B1b | A=B | G+W | max 1.000003 (E27 üst); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| N2-F | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9329 (E33), max 0.9751 (E39); band dışı 8 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 8/16 |
| N2-F | P00 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999517 (E40), max 0.999820 (E21); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | GEÇTİ | 8/16 |
| N2-F | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| N2-F | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| N2-F | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 338 (ETABS D/C > 0,3); min 0.925, maks 1.188; <0,95: 38; kritik satır 1.182 | BİLGİ | 338/76 |
| N2-F | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 338; min 0.990, maks 1.230; <0,95: 0; kritik satır program/ETABS 1.228; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 100; işaret: program>ETABS 326 / <ETABS 12 | KALDI | 338/0 |
| N2-F | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | KALDI | 338/0 |
| N2-F | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6034; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-F | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 78 (ETABS D/C > 0,3); min 0.910, maks 1.230; <0,95: 7; kritik satır 1.211 | BİLGİ | 78/30 |
| N2-F | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7518; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-F | P75 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E41); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-F | P75 | V5-B1 alt | A=B | G | min 0.7605 (E27), max 0.9913 (E35); band dışı 18; sentinel 0 | KALDI | 24/0 |
| N2-F | P75 | V5-B1 üst | A=B | W | min 1.0000 (E39), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-F | P75 | V5-B1 alt | A=B | W | min 1.0000 (E40), max 1.0317 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| N2-F | P75 | V5-B1b | A=B | G+W | max 1.314885 (E27 alt); tolerans dışı 4 yüz | KALDI | 48/0 |
| N2-F | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 4 yüz, ≈ 26.85 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| N2-F | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9329 (E33), max 0.9751 (E39); band dışı 8 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 8/16 |
| N2-F | P75 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.999517 (E40), max 0.999820 (E21); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BİLGİ(GEÇTİ) | 8/16 |
| N2-F | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| N2-F | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| N2-F | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 338 (ETABS D/C > 0,3); min 0.925, maks 1.188; <0,95: 38; kritik satır 1.182 | BİLGİ | 338/76 |
| N2-F | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.6034; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-F | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 78 (ETABS D/C > 0,3); min 0.910, maks 1.230; <0,95: 7; kritik satır 1.211 | BİLGİ | 78/30 |
| N2-F | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7518; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| big | P00 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E41); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| big | P00 | V5-B1 alt | A=B | G | min 1.0000 (E39), max 1.0144 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| big | P00 | V5-B1 üst | A=B | W | min 1.0000 (E40), max 1.0000 (E38); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| big | P00 | V5-B1 alt | A=B | W | min 1.0000 (E40), max 1.0204 (E25); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| big | P00 | V5-B1b | A=B | G+W | max 1.000001 (E28 üst); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| big | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | Av,min üstü eleman yok | BİLGİ(BOŞ-GEÇİŞ) | 0/12 |
| big | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| big | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| big | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 18 (ETABS D/C > 0,3); min 0.992, maks 1.031; <0,95: 0; kritik satır 0.995 | BİLGİ | 18/396 |
| big | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 18; min 0.992, maks 1.061; <0,95: 0; kritik satır program/ETABS 0.995; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 0; işaret: program>ETABS 4 / <ETABS 14 | GEÇTİ | 18/0 |
| big | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | GEÇTİ | 18/0 |
| big | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.3424; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| big | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 11 (ETABS D/C > 0,3); min 1.055, maks 1.453; <0,95: 0; kritik satır 1.055 | BİLGİ | 11/97 |
| big | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.3409; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| big | P75 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| big | P75 | V5-B1 alt | A=B | G | min 0.8025 (E27), max 0.9816 (E31); band dışı 20; sentinel 0 | KALDI | 24/0 |
| big | P75 | V5-B1 üst | A=B | W | min 1.0000 (E40), max 1.0000 (E38); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| big | P75 | V5-B1 alt | A=B | W | min 1.0000 (E40), max 1.0204 (E25); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| big | P75 | V5-B1b | A=B | G+W | max 1.000001 (E28 üst); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| big | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 0 yüz, ≈ 0.00 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| big | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | Av,min üstü eleman yok | BİLGİ(BOŞ-GEÇİŞ) | 0/12 |
| big | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| big | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| big | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 18 (ETABS D/C > 0,3); min 0.992, maks 1.031; <0,95: 0; kritik satır 0.995 | BİLGİ | 18/396 |
| big | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.3424; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| big | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 11 (ETABS D/C > 0,3); min 1.055, maks 1.453; <0,95: 0; kritik satır 1.055 | BİLGİ | 11/97 |
| big | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.3409; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| mid | P00 | V5-B1 üst | A=B | G | min 0.9990 (E25), max 1.0000 (E41); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| mid | P00 | V5-B1 alt | A=B | G | min 0.9985 (E25), max 1.0056 (E32); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| mid | P00 | V5-B1 üst | A=B | W | min 0.9986 (E38), max 1.0000 (E28); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| mid | P00 | V5-B1 alt | A=B | W | min 0.9981 (E38), max 1.0255 (E25); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| mid | P00 | V5-B1b | A=B | G+W | max 1.000000 (E21 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| mid | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9408 (E27), max 1.0000 (E25); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 14/10 |
| mid | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| mid | P00 | V5-T-AL | A=B | G | min 0.9967, max 0.9967; band dışı 0 | GEÇTİ | 4/20 |
| mid | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| mid | P00 | V5-T-AL | A=B | W | min 0.9967, max 0.9967; band dışı 0 | GEÇTİ | 4/20 |
| mid | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 349 (ETABS D/C > 0,3); min 0.939, maks 1.144; <0,95: 14; kritik satır 0.993 | BİLGİ | 349/65 |
| mid | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 349; min 0.977, maks 1.173; <0,95: 0; kritik satır program/ETABS 1.065; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 12; işaret: program>ETABS 332 / <ETABS 17 | GEÇTİ | 349/0 |
| mid | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | GEÇTİ | 349/0 |
| mid | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8304; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| mid | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 74 (ETABS D/C > 0,3); min 0.939, maks 1.229; <0,95: 2; kritik satır 0.992 | BİLGİ | 74/34 |
| mid | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.9122; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| mid | P75 | V5-B1 üst | A=B | G | min 0.9990 (E26), max 1.0000 (E41); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| mid | P75 | V5-B1 alt | A=B | G | min 0.7666 (E27), max 0.9577 (E32); band dışı 24; sentinel 0 | KALDI | 24/0 |
| mid | P75 | V5-B1 üst | A=B | W | min 0.9986 (E38), max 1.0000 (E28); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| mid | P75 | V5-B1 alt | A=B | W | min 0.9981 (E38), max 1.0255 (E25); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| mid | P75 | V5-B1b | A=B | G+W | max 1.287642 (E21 alt); tolerans dışı 2 yüz | KALDI | 48/0 |
| mid | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 2 yüz, ≈ 23.67 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| mid | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9408 (E27), max 1.0000 (E25); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 14/10 |
| mid | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| mid | P75 | V5-T-AL | A=B | G | min 0.9967, max 0.9967; band dışı 0 | GEÇTİ | 4/20 |
| mid | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| mid | P75 | V5-T-AL | A=B | W | min 0.9967, max 0.9967; band dışı 0 | GEÇTİ | 4/20 |
| mid | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 349 (ETABS D/C > 0,3); min 0.939, maks 1.144; <0,95: 14; kritik satır 0.993 | BİLGİ | 349/65 |
| mid | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8304; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| mid | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 74 (ETABS D/C > 0,3); min 0.939, maks 1.229; <0,95: 2; kritik satır 0.992 | BİLGİ | 74/34 |
| mid | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.9122; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| min | P00 | V5-B1 üst | A=B | G | min 0.9994 (E32), max 2.4802 (E33); band dışı 2; sentinel 4 | KALDI | 20/4 |
| min | P00 | V5-B1 alt | A=B | G | min 0.2748 (E27), max 1.0084 (E31); band dışı 4; sentinel 0 | KALDI | 24/0 |
| min | P00 | V5-B1 üst | A=B | W | min 0.9993 (E36), max 2.0004 (E21); band dışı 2; sentinel 0 | KALDI | 24/0 |
| min | P00 | V5-B1 alt | A=B | W | min 0.9989 (E32), max 1.0137 (E25); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| min | P00 | V5-B1b | A=B | G+W | max 3.199641 (E27 alt); tolerans dışı 4 yüz | KALDI | 24/0 |
| min | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9428 (E39), max 1.0114 (E37); band dışı 8 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 24/0 |
| min | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 18/6 |
| min | P00 | V5-T-AL | A=B | G | min 0.9969, max 0.9987; band dışı 0 | GEÇTİ | 18/6 |
| min | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 12/12 |
| min | P00 | V5-T-AL | A=B | W | min 0.9969, max 0.9984; band dışı 0 | GEÇTİ | 12/12 |
| min | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 387 (ETABS D/C > 0,3); min 0.993, maks 1.159; <0,95: 0; kritik satır 1.127 | BİLGİ | 387/27 |
| min | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 1.3555; program D/C > 1: 98 | GEÇTİ | 1/0 |
| min | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 105 (ETABS D/C > 0,3); min 1.006, maks 1.139; <0,95: 0; kritik satır 1.103 | BİLGİ | 105/3 |
| min | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 1.3386; program D/C > 1: 20 | GEÇTİ | 1/0 |
| min | P75 | V5-B1 üst | A=B | G | min 0.9994 (E31), max 2.4802 (E33); band dışı 2; sentinel 4 | KALDI | 20/4 |
| min | P75 | V5-B1 alt | A=B | G | min 0.2748 (E27), max 0.9571 (E37); band dışı 24; sentinel 0 | KALDI | 24/0 |
| min | P75 | V5-B1 üst | A=B | W | min 0.9993 (E32), max 2.0004 (E21); band dışı 2; sentinel 0 | KALDI | 24/0 |
| min | P75 | V5-B1 alt | A=B | W | min 0.9989 (E32), max 1.0137 (E25); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| min | P75 | V5-B1b | A=B | G+W | max 3.199641 (E27 alt); tolerans dışı 4 yüz | KALDI | 24/0 |
| min | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 4 yüz, ≈ 238.61 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| min | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9428 (E39), max 1.0114 (E38); band dışı 8 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 24/0 |
| min | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 18/6 |
| min | P75 | V5-T-AL | A=B | G | min 0.9969, max 0.9987; band dışı 0 | GEÇTİ | 18/6 |
| min | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 12/12 |
| min | P75 | V5-T-AL | A=B | W | min 0.9969, max 0.9984; band dışı 0 | GEÇTİ | 12/12 |
| min | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 387 (ETABS D/C > 0,3); min 0.993, maks 1.159; <0,95: 0; kritik satır 1.127 | BİLGİ | 387/27 |
| min | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 1.3555; program D/C > 1: 98 | GEÇTİ | 1/0 |
| min | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 105 (ETABS D/C > 0,3); min 1.006, maks 1.139; <0,95: 0; kritik satır 1.103 | BİLGİ | 105/3 |
| min | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 1.3386; program D/C > 1: 20 | GEÇTİ | 1/0 |
| n1 | P00 | V5-B1 üst | A=B | G | min 1.0000 (E33), max 1.0000 (E35); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n1 | P00 | V5-B1 alt | A=B | G | min 1.0000 (E34), max 1.0328 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n1 | P00 | V5-B1 üst | A=B | W | min 1.0000 (E28), max 1.0000 (E36); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n1 | P00 | V5-B1 alt | A=B | W | min 1.0000 (E26), max 1.0374 (E23); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n1 | P00 | V5-B1b | A=B | G+W | max 1.000001 (E22 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| n1 | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9580 (E28), max 0.9600 (E21); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 4/20 |
| n1 | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n1 | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n1 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 345 (ETABS D/C > 0,3); min 0.948, maks 1.115; <0,95: 11; kritik satır 0.993 | BİLGİ | 345/69 |
| n1 | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 345; min 0.977, maks 1.171; <0,95: 0; kritik satır program/ETABS 1.051; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 0; işaret: program>ETABS 330 / <ETABS 15 | GEÇTİ | 345/0 |
| n1 | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | GEÇTİ | 345/0 |
| n1 | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8382; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n1 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 80 (ETABS D/C > 0,3); min 0.930, maks 1.240; <0,95: 1; kritik satır 0.990 | BİLGİ | 80/28 |
| n1 | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.9482; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n1 | P75 | V5-B1 üst | A=B | G | min 1.0000 (E33), max 1.0000 (E35); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n1 | P75 | V5-B1 alt | A=B | G | min 0.7442 (E27), max 1.0030 (E31); band dışı 20; sentinel 0 | KALDI | 24/0 |
| n1 | P75 | V5-B1 üst | A=B | W | min 1.0000 (E28), max 1.0000 (E36); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n1 | P75 | V5-B1 alt | A=B | W | min 1.0000 (E26), max 1.0374 (E23); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n1 | P75 | V5-B1b | A=B | G+W | max 1.343693 (E27 alt); tolerans dışı 4 yüz | KALDI | 48/0 |
| n1 | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 4 yüz, ≈ 32.50 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| n1 | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9580 (E28), max 0.9600 (E21); band dışı 4 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 4/20 |
| n1 | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n1 | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n1 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 345 (ETABS D/C > 0,3); min 0.948, maks 1.115; <0,95: 11; kritik satır 0.993 | BİLGİ | 345/69 |
| n1 | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8382; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n1 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 80 (ETABS D/C > 0,3); min 0.930, maks 1.240; <0,95: 1; kritik satır 0.990 | BİLGİ | 80/28 |
| n1 | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.9482; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n2 | P00 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E42); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n2 | P00 | V5-B1 alt | A=B | G | min 1.0000 (E39), max 1.0341 (E32); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n2 | P00 | V5-B1 üst | A=B | W | min 1.0000 (E39), max 1.0000 (E41); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n2 | P00 | V5-B1 alt | A=B | W | min 1.0000 (E40), max 1.0385 (E23); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n2 | P00 | V5-B1b | A=B | G+W | max 1.000002 (E27 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| n2 | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9390 (E33), max 0.9651 (E22); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| n2 | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n2 | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n2 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 347 (ETABS D/C > 0,3); min 0.901, maks 1.172; <0,95: 38; kritik satır 1.030 | BİLGİ | 347/67 |
| n2 | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7083; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n2 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 89 (ETABS D/C > 0,3); min 0.922, maks 1.190; <0,95: 6; kritik satır 1.123 | BİLGİ | 89/19 |
| n2 | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8363; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n2 | P75 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E42); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n2 | P75 | V5-B1 alt | A=B | G | min 0.7859 (E28), max 1.0003 (E31); band dışı 20; sentinel 0 | KALDI | 24/0 |
| n2 | P75 | V5-B1 üst | A=B | W | min 1.0000 (E39), max 1.0000 (E37); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n2 | P75 | V5-B1 alt | A=B | W | min 1.0000 (E40), max 1.0385 (E19); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n2 | P75 | V5-B1b | A=B | G+W | max 1.272415 (E27 alt); tolerans dışı 4 yüz | KALDI | 48/0 |
| n2 | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 4 yüz, ≈ 27.01 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| n2 | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9390 (E33), max 0.9651 (E22); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| n2 | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n2 | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n2 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 347 (ETABS D/C > 0,3); min 0.901, maks 1.172; <0,95: 38; kritik satır 1.030 | BİLGİ | 347/67 |
| n2 | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7083; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n2 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 89 (ETABS D/C > 0,3); min 0.922, maks 1.190; <0,95: 6; kritik satır 1.123 | BİLGİ | 89/19 |
| n2 | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8363; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n5 | P00 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E41); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n5 | P00 | V5-B1 alt | A=B | G | min 1.0000 (E40), max 1.0305 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n5 | P00 | V5-B1 üst | A=B | W | min 1.0000 (E28), max 1.0000 (E36); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n5 | P00 | V5-B1 alt | A=B | W | min 1.0000 (E39), max 1.0335 (E19); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n5 | P00 | V5-B1b | A=B | G+W | max 1.000001 (E21 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| n5 | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9384 (E33), max 0.9650 (E22); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| n5 | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n5 | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n5 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 353 (ETABS D/C > 0,3); min 0.929, maks 1.143; <0,95: 26; kritik satır 1.006 | BİLGİ | 353/61 |
| n5 | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7499; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n5 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 89 (ETABS D/C > 0,3); min 0.951, maks 1.168; <0,95: 0; kritik satır 1.029 | BİLGİ | 89/19 |
| n5 | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8786; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n5 | P75 | V5-B1 üst | A=B | G | min 1.0000 (E40), max 1.0000 (E41); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n5 | P75 | V5-B1 alt | A=B | G | min 0.7726 (E27), max 1.0075 (E31); band dışı 20; sentinel 0 | KALDI | 24/0 |
| n5 | P75 | V5-B1 üst | A=B | W | min 1.0000 (E28), max 1.0000 (E36); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n5 | P75 | V5-B1 alt | A=B | W | min 1.0000 (E39), max 1.0335 (E19); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n5 | P75 | V5-B1b | A=B | G+W | max 1.294256 (E27 alt); tolerans dışı 4 yüz | KALDI | 48/0 |
| n5 | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 4 yüz, ≈ 27.18 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| n5 | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9384 (E33), max 0.9650 (E22); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| n5 | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n5 | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n5 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 353 (ETABS D/C > 0,3); min 0.929, maks 1.143; <0,95: 26; kritik satır 1.006 | BİLGİ | 353/61 |
| n5 | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7499; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n5 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 89 (ETABS D/C > 0,3); min 0.951, maks 1.168; <0,95: 0; kritik satır 1.029 | BİLGİ | 89/19 |
| n5 | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8786; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n6 | P00 | V5-B1 üst | A=B | G | min 0.9989 (E29), max 1.0000 (E32); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n6 | P00 | V5-B1 alt | A=B | G | min 1.0000 (E39), max 1.0321 (E33); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n6 | P00 | V5-B1 üst | A=B | W | min 0.9989 (E42), max 1.0000 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n6 | P00 | V5-B1 alt | A=B | W | min 0.9985 (E42), max 1.0320 (E19); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n6 | P00 | V5-B1b | A=B | G+W | max 1.000002 (E22 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| n6 | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9426 (E33), max 0.9663 (E22); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| n6 | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| n6 | P00 | V5-T-AL | A=B | G | min 0.9971, max 0.9971; band dışı 0 | GEÇTİ | 4/20 |
| n6 | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| n6 | P00 | V5-T-AL | A=B | W | min 0.9972, max 0.9972; band dışı 0 | GEÇTİ | 4/20 |
| n6 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 365 (ETABS D/C > 0,3); min 0.905, maks 1.153; <0,95: 55; kritik satır 0.905 | BİLGİ | 365/49 |
| n6 | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8354; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n6 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 91 (ETABS D/C > 0,3); min 0.912, maks 1.161; <0,95: 14; kritik satır 0.914 | BİLGİ | 91/17 |
| n6 | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.9611; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n6 | P75 | V5-B1 üst | A=B | G | min 0.9989 (E29), max 1.0000 (E32); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n6 | P75 | V5-B1 alt | A=B | G | min 0.7687 (E27), max 1.0057 (E31); band dışı 18; sentinel 0 | KALDI | 24/0 |
| n6 | P75 | V5-B1 üst | A=B | W | min 0.9989 (E42), max 1.0000 (E35); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n6 | P75 | V5-B1 alt | A=B | W | min 0.9985 (E42), max 1.0320 (E23); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n6 | P75 | V5-B1b | A=B | G+W | max 1.196929 (E22 alt); tolerans dışı 2 yüz | KALDI | 48/0 |
| n6 | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 2 yüz, ≈ 13.68 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| n6 | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9426 (E33), max 0.9663 (E22); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| n6 | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| n6 | P75 | V5-T-AL | A=B | G | min 0.9971, max 0.9971; band dışı 0 | GEÇTİ | 4/20 |
| n6 | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| n6 | P75 | V5-T-AL | A=B | W | min 0.9972, max 0.9972; band dışı 0 | GEÇTİ | 4/20 |
| n6 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 365 (ETABS D/C > 0,3); min 0.905, maks 1.153; <0,95: 55; kritik satır 0.905 | BİLGİ | 365/49 |
| n6 | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8354; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n6 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 91 (ETABS D/C > 0,3); min 0.912, maks 1.161; <0,95: 14; kritik satır 0.914 | BİLGİ | 91/17 |
| n6 | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.9611; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n7 | P00 | V5-B1 üst | A=B | G | min 1.0000 (E33), max 1.0000 (E35); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n7 | P00 | V5-B1 alt | A=B | G | min 1.0000 (E40), max 1.0321 (E32); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n7 | P00 | V5-B1 üst | A=B | W | min 0.9989 (E42), max 1.0000 (E35); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n7 | P00 | V5-B1 alt | A=B | W | min 0.9985 (E42), max 1.0343 (E23); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n7 | P00 | V5-B1b | A=B | G+W | max 1.000002 (E22 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| n7 | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9418 (E33), max 0.9661 (E22); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| n7 | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n7 | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| n7 | P00 | V5-T-AL | A=B | W | min 0.9971, max 0.9971; band dışı 0 | GEÇTİ | 4/20 |
| n7 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 355 (ETABS D/C > 0,3); min 0.910, maks 1.163; <0,95: 56; kritik satır 0.920 | BİLGİ | 355/59 |
| n7 | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8006; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n7 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 90 (ETABS D/C > 0,3); min 0.935, maks 1.174; <0,95: 3; kritik satır 0.964 | BİLGİ | 90/18 |
| n7 | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.9192; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n7 | P75 | V5-B1 üst | A=B | G | min 1.0000 (E33), max 1.0000 (E35); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n7 | P75 | V5-B1 alt | A=B | G | min 0.7743 (E27), max 1.0023 (E35); band dışı 18; sentinel 0 | KALDI | 24/0 |
| n7 | P75 | V5-B1 üst | A=B | W | min 0.9989 (E42), max 1.0000 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n7 | P75 | V5-B1 alt | A=B | W | min 0.9985 (E42), max 1.0343 (E19); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n7 | P75 | V5-B1b | A=B | G+W | max 1.200423 (E21 alt); tolerans dışı 2 yüz | KALDI | 48/0 |
| n7 | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 2 yüz, ≈ 13.84 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| n7 | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9418 (E33), max 0.9661 (E22); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| n7 | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n7 | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| n7 | P75 | V5-T-AL | A=B | W | min 0.9971, max 0.9971; band dışı 0 | GEÇTİ | 4/20 |
| n7 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 355 (ETABS D/C > 0,3); min 0.910, maks 1.163; <0,95: 56; kritik satır 0.920 | BİLGİ | 355/59 |
| n7 | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8006; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n7 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 90 (ETABS D/C > 0,3); min 0.935, maks 1.174; <0,95: 3; kritik satır 0.964 | BİLGİ | 90/18 |
| n7 | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.9192; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n9 | P00 | V5-B1 üst | A=B | G | min 1.0000 (E34), max 1.0000 (E32); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n9 | P00 | V5-B1 alt | A=B | G | min 1.0000 (E21), max 1.0323 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n9 | P00 | V5-B1 üst | A=B | W | min 0.9987 (E42), max 1.0000 (E36); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n9 | P00 | V5-B1 alt | A=B | W | min 0.9985 (E42), max 1.0342 (E19); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n9 | P00 | V5-B1b | A=B | G+W | max 1.000002 (E21 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| n9 | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9425 (E33), max 0.9662 (E22); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| n9 | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n9 | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| n9 | P00 | V5-T-AL | A=B | W | min 0.9971, max 0.9971; band dışı 0 | GEÇTİ | 4/20 |
| n9 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 353 (ETABS D/C > 0,3); min 0.910, maks 1.134; <0,95: 52; kritik satır 0.918 | BİLGİ | 353/61 |
| n9 | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7852; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n9 | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 85 (ETABS D/C > 0,3); min 0.933, maks 1.145; <0,95: 4; kritik satır 0.961 | BİLGİ | 85/23 |
| n9 | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.9087; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n9 | P75 | V5-B1 üst | A=B | G | min 1.0000 (E34), max 1.0000 (E32); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n9 | P75 | V5-B1 alt | A=B | G | min 0.7422 (E28), max 1.0019 (E31); band dışı 18; sentinel 0 | KALDI | 24/0 |
| n9 | P75 | V5-B1 üst | A=B | W | min 0.9987 (E42), max 1.0000 (E36); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n9 | P75 | V5-B1 alt | A=B | W | min 0.9985 (E42), max 1.0342 (E19); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| n9 | P75 | V5-B1b | A=B | G+W | max 1.200089 (E21 alt); tolerans dışı 2 yüz | KALDI | 48/0 |
| n9 | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 2 yüz, ≈ 13.80 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| n9 | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9425 (E33), max 0.9662 (E22); band dışı 6 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 6/18 |
| n9 | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| n9 | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | GEÇTİ | 4/20 |
| n9 | P75 | V5-T-AL | A=B | W | min 0.9971, max 0.9971; band dışı 0 | GEÇTİ | 4/20 |
| n9 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 353 (ETABS D/C > 0,3); min 0.910, maks 1.134; <0,95: 52; kritik satır 0.918 | BİLGİ | 353/61 |
| n9 | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7852; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n9 | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 85 (ETABS D/C > 0,3); min 0.933, maks 1.145; <0,95: 4; kritik satır 0.961 | BİLGİ | 85/23 |
| n9 | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.9087; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| ort | P00 | V5-B1 üst | A=B | G | min 1.0000 (E32), max 1.0000 (E33); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| ort | P00 | V5-B1 alt | A=B | G | min 1.0000 (E19), max 1.0041 (E31); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| ort | P00 | V5-B1 üst | A=B | W | min 1.0000 (E32), max 1.0000 (E34); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| ort | P00 | V5-B1 alt | A=B | W | min 1.0000 (E36), max 1.0215 (E29); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| ort | P00 | V5-B1b | A=B | G+W | max 1.000000 (E27 alt); tolerans dışı 0 yüz | GEÇTİ | 48/0 |
| ort | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9495 (E22), max 0.9495 (E21); band dışı 2 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 2/18 |
| ort | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| ort | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| ort | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 301 (ETABS D/C > 0,3); min 0.971, maks 1.346; <0,95: 0; kritik satır 1.002 | BİLGİ | 301/113 |
| ort | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 301; min 0.997, maks 1.362; <0,95: 0; kritik satır program/ETABS 1.052; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 92; işaret: program>ETABS 286 / <ETABS 15 | GEÇTİ | 301/0 |
| ort | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | GEÇTİ | 301/0 |
| ort | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7565; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| ort | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 56 (ETABS D/C > 0,3); min 0.955, maks 1.383; <0,95: 0; kritik satır 0.999 | BİLGİ | 56/52 |
| ort | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8160; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| ort | P75 | V5-B1 üst | A=B | G | min 1.0000 (E32), max 1.0000 (E33); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| ort | P75 | V5-B1 alt | A=B | G | min 0.7489 (E27), max 0.9592 (E37); band dışı 24; sentinel 0 | KALDI | 24/0 |
| ort | P75 | V5-B1 üst | A=B | W | min 1.0000 (E32), max 1.0000 (E34); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| ort | P75 | V5-B1 alt | A=B | W | min 1.0000 (E36), max 1.0215 (E29); band dışı 0; sentinel 0 | GEÇTİ | 24/0 |
| ort | P75 | V5-B1b | A=B | G+W | max 1.335224 (E27 alt); tolerans dışı 4 yüz | KALDI | 48/0 |
| ort | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 4 yüz, ≈ 32.96 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| ort | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 0.9495 (E22), max 0.9495 (E21); band dışı 2 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(KALDI) | 2/18 |
| ort | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| ort | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/24 |
| ort | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 301 (ETABS D/C > 0,3); min 0.971, maks 1.346; <0,95: 0; kritik satır 1.002 | BİLGİ | 301/113 |
| ort | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.7565; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| ort | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 56 (ETABS D/C > 0,3); min 0.955, maks 1.383; <0,95: 0; kritik satır 0.999 | BİLGİ | 56/52 |
| ort | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8160; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| n1 | P00 | V5-KESME | B (hesap yeniden üretimi; Vu uç) | G | E21 9 satır, 1 tekil eleman: 0.999590-0.999800 (formül(ETABS sabitleri, Vu uç)/ETABS; hesap yeniden üretimi) | BOŞ-GEÇİŞ | 9/0 |
| n1 | P00 | V5-KESME | A (Vu(d); BİLGİ, beklenen < 1) | G | E21 9 satır (tekil değer ≈ 4–5): 0.8986-0.9405 | BİLGİ | 9/0 |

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
