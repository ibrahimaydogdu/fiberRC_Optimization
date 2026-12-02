# Ö3 V3a: v5_gate_table.py çıktısı (GATES_V5 TASLAK; koşu)

Etiket: İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. **TASLAK, DONDURULMADI.** Hiçbir sayı makale bulgusu değildir; "doğrulandı" yok. Sütunlar: A: kampanya konfigürasyonu (NoNonSwayExemption AÇIK, ACI kesme d); B: ETABS-hizalı (bayrak AÇIK; kesme: ETABS sabitleri + Vu uç, post-processing); X: BİLGİ (ACI-muafiyetli tek-FE yeniden değerlendirme).

Eşikler: `THR` sabiti (betik başı), kuru koşudan önce yazıldı; **"n1–n9'dan türetildi, post-hoc kalibre"** etiketli olanlar bağımsız sınama sayılmaz. Dolu/boş: her kapı satırı "dolu/boş" sayısını yazar; boş geçiş "GEÇTİ" sayılmaz.

| Tasarım | PatLLF | Kapı | Sütun | Oturum | Ölçülen | Durum | dolu/boş |
|---|---|---|---|---|---|---|---|
| N2-B | P00 | V5-B1 üst | A=B | G | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-B | P00 | V5-B1 alt | A=B | G | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-B | P00 | V5-B1 üst | A=B | W | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-B | P00 | V5-B1 alt | A=B | W | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-B | P00 | V5-B1b | A=B | G+W | max 0.980392 (E1 üst); tolerans dışı 0 yüz | GEÇTİ | 16/0 |
| N2-B | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 1.0000 (E2), max 1.0000 (E2); band dışı 0 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(GEÇTİ) | 6/2 |
| N2-B | P00 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 1.000000 (E2), max 1.000000 (E2); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | GEÇTİ | 6/2 |
| N2-B | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/8 |
| N2-B | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/8 |
| N2-B | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 3 (ETABS D/C > 0,3); min 1.000, maks 1.000; <0,95: 0; kritik satır 1.000 | BİLGİ | 3/0 |
| N2-B | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 3; min 1.000, maks 1.000; <0,95: 0; kritik satır program/ETABS 1.000; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 0; işaret: program>ETABS 0 / <ETABS 0 | GEÇTİ | 3/0 |
| N2-B | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | GEÇTİ | 3/0 |
| N2-B | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8000; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-B | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 3 (ETABS D/C > 0,3); min 1.000, maks 1.000; <0,95: 0; kritik satır 1.000 | BİLGİ | 3/0 |
| N2-B | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8000; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-B | P75 | V5-B1 üst | A=B | G | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-B | P75 | V5-B1 alt | A=B | G | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-B | P75 | V5-B1 üst | A=B | W | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-B | P75 | V5-B1 alt | A=B | W | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-B | P75 | V5-B1b | A=B | G+W | max 0.980392 (E1 üst); tolerans dışı 0 yüz | GEÇTİ | 16/0 |
| N2-B | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 0 yüz, ≈ 0.00 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| N2-B | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 1.0000 (E2), max 1.0000 (E2); band dışı 0 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(GEÇTİ) | 6/2 |
| N2-B | P75 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 1.000000 (E2), max 1.000000 (E2); band dışı 0; Nt>0 satır 0 (formülde Vc düşürür) | BİLGİ(GEÇTİ) | 6/2 |
| N2-B | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/8 |
| N2-B | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/8 |
| N2-B | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 3 (ETABS D/C > 0,3); min 1.000, maks 1.000; <0,95: 0; kritik satır 1.000 | BİLGİ | 3/0 |
| N2-B | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8000; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-B | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 3 (ETABS D/C > 0,3); min 1.000, maks 1.000; <0,95: 0; kritik satır 1.000 | BİLGİ | 3/0 |
| N2-B | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8000; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-D | P00 | V5-B1 üst | A=B | G | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-D | P00 | V5-B1 alt | A=B | G | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-D | P00 | V5-B1 üst | A=B | W | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-D | P00 | V5-B1 alt | A=B | W | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-D | P00 | V5-B1b | A=B | G+W | max 0.980392 (E1 üst); tolerans dışı 0 yüz | GEÇTİ | 16/0 |
| N2-D | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 1.0000 (E2), max 1.0000 (E2); band dışı 0 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(GEÇTİ) | 6/2 |
| N2-D | P00 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.952381 (E2), max 0.952381 (E6); band dışı 6; Nt>0 satır 0 (formülde Vc düşürür) | KALDI | 6/2 |
| N2-D | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/8 |
| N2-D | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/8 |
| N2-D | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 3 (ETABS D/C > 0,3); min 1.000, maks 1.000; <0,95: 0; kritik satır 1.000 | BİLGİ | 3/0 |
| N2-D | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 3; min 1.000, maks 1.000; <0,95: 0; kritik satır program/ETABS 1.000; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 0; işaret: program>ETABS 0 / <ETABS 0 | GEÇTİ | 3/0 |
| N2-D | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | GEÇTİ | 3/0 |
| N2-D | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8000; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-D | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 3 (ETABS D/C > 0,3); min 1.000, maks 1.000; <0,95: 0; kritik satır 1.000 | BİLGİ | 3/0 |
| N2-D | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8000; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-D | P75 | V5-B1 üst | A=B | G | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-D | P75 | V5-B1 alt | A=B | G | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-D | P75 | V5-B1 üst | A=B | W | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-D | P75 | V5-B1 alt | A=B | W | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-D | P75 | V5-B1b | A=B | G+W | max 0.980392 (E1 üst); tolerans dışı 0 yüz | GEÇTİ | 16/0 |
| N2-D | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 0 yüz, ≈ 0.00 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| N2-D | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 1.0000 (E2), max 1.0000 (E2); band dışı 0 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(GEÇTİ) | 6/2 |
| N2-D | P75 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | min 0.952381 (E2), max 0.952381 (E6); band dışı 6; Nt>0 satır 0 (formülde Vc düşürür) | BİLGİ(KALDI) | 6/2 |
| N2-D | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/8 |
| N2-D | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/8 |
| N2-D | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 3 (ETABS D/C > 0,3); min 1.000, maks 1.000; <0,95: 0; kritik satır 1.000 | BİLGİ | 3/0 |
| N2-D | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8000; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-D | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 3 (ETABS D/C > 0,3); min 1.000, maks 1.000; <0,95: 0; kritik satır 1.000 | BİLGİ | 3/0 |
| N2-D | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8000; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-F | P00 | V5-B1 üst | A=B | G | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-F | P00 | V5-B1 alt | A=B | G | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-F | P00 | V5-B1 üst | A=B | W | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-F | P00 | V5-B1 alt | A=B | W | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-F | P00 | V5-B1b | A=B | G+W | max 0.980392 (E1 üst); tolerans dışı 0 yüz | GEÇTİ | 16/0 |
| N2-F | P00 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 1.0000 (E2), max 1.0000 (E2); band dışı 0 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(GEÇTİ) | 6/2 |
| N2-F | P00 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | beamvu dosyasında olmayan ETABS elemanı: 1 (E7...); hücre ÜRETİLEMEDİ | GİRDİ-EKSİK | 0/8 |
| N2-F | P00 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/8 |
| N2-F | P00 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/8 |
| N2-F | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 3 (ETABS D/C > 0,3); min 1.000, maks 1.000; <0,95: 0; kritik satır 1.000 | BİLGİ | 3/0 |
| N2-F | P00 | V5-CD3 | A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL) | G | satır 3; min 1.000, maks 1.000; <0,95: 0; kritik satır program/ETABS 1.000; ETABS>=0,5xkritik satırlarda <0,90: 0, >1,15 (BİLGİ): 0; işaret: program>ETABS 0 / <ETABS 0 | GEÇTİ | 3/0 |
| N2-F | P00 | V5-CD3 | B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı) | G | A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından | GEÇTİ | 3/0 |
| N2-F | P00 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8000; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-F | P00 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 3 (ETABS D/C > 0,3); min 1.000, maks 1.000; <0,95: 0; kritik satır 1.000 | BİLGİ | 3/0 |
| N2-F | P00 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8000; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-F | P75 | V5-B1 üst | A=B | G | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-F | P75 | V5-B1 alt | A=B | G | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-F | P75 | V5-B1 üst | A=B | W | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-F | P75 | V5-B1 alt | A=B | W | min 1.0000 (E1), max 1.0000 (E1); band dışı 0; sentinel 0 | GEÇTİ | 8/0 |
| N2-F | P75 | V5-B1b | A=B | G+W | max 0.980392 (E1 üst); tolerans dışı 0 yüz | GEÇTİ | 16/0 |
| N2-F | P75 | V5-P75 (rapor) | X | G+W | P75 eksik: 0 yüz, ≈ 0.00 kg (üst sınır kütle; ETABS iç mekanizma AÇIK) | BİLGİ |  |
| N2-F | P75 | V5-KESME | A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ) | G | min 1.0000 (E2), max 1.0000 (E2); band dışı 0 (beklenen < 1: Vu(d) < Vu uç) | BİLGİ(GEÇTİ) | 6/2 |
| N2-F | P75 | V5-KESME | B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2) | G | beamvu dosyasında olmayan ETABS elemanı: 1 (E7...); hücre ÜRETİLEMEDİ | GİRDİ-EKSİK | 0/8 |
| N2-F | P75 | V5-T-ENV | A=B | G | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/8 |
| N2-F | P75 | V5-T-ENV | A=B | W | durum uyuşmazlığı 0; eşik-yakını muaf 0 | BOŞ-GEÇİŞ | 0/8 |
| N2-F | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | G | satır 3 (ETABS D/C > 0,3); min 1.000, maks 1.000; <0,95: 0; kritik satır 1.000 | BİLGİ | 3/0 |
| N2-F | P75 | V5-CD1 | X (muafiyetli program sütunu) | G | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8000; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |
| N2-F | P75 | V5-CD3 | X (muafiyetli, BİLGİ) | W | satır 3 (ETABS D/C > 0,3); min 1.000, maks 1.000; <0,95: 0; kritik satır 1.000 | BİLGİ | 3/0 |
| N2-F | P75 | V5-CD1 | X (muafiyetli program sütunu) | W | ETABS D/C > 1 ve program ≤ 1: 0 satır; ETABS kritik 0.8000; program D/C > 1: 0 | BOŞ-GEÇİŞ | 0/1 |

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


Betik SHA-256: `5cddd468b28750289d40a674c5e7589d762eba11b9033c77a8b2f8ce98c41d63` (bu çalıştırmadaki dosya)
