# V3 kapi tablosu: SON-ISLEM raporu (BULGU DEGIL; Critic + IA onayi bekler)

Kaynak: `gate/v5_gate_summary.csv` (dondurulmus `v5_gate_table_v2.py` ciktisi, DEGISMEDI), `etabs/*` ham ciktilar, `gate/inputs/` (FEM-only colnoex/beamvu; ETABS SONRASI uretildi; A sutunu hold-out degil, post-hoc tani). Bu rapor betik ciktisini degistirmez; yalniz etiketleri duzeltir ve eksikleri ayri yazar. Betigin kendi basligindaki 'V3a TASLAK' adi eski betik adidir; bu rapor V3 verisinin son-islemidir.

## 1. Yeniden etiketlenmis ozet (P00 karar hucreleri)

Kural: BOS-GECIS 'GECTI' sayilmaz; CD3 'B' satiri A'nin kopyasidir (ayri kanit degil, atlanir); KESME 'A' (Vu(d)) satiri BILGI; X sutunu BILGI. CD3 'GECTI/KALDI' tek basina ayirt edici degildir (bolum 2).

| Tasarim | Kapi | Oturum | Betik durumu | Raporlama etiketi | dolu/bos |
|---|---|---|---|---|---|
| V3-1 | V5-B1 üst | G | GECTI | GECTI | 24/0 |
| V3-1 | V5-B1 alt | G | GECTI | GECTI | 24/0 |
| V3-1 | V5-B1 üst | W | GECTI | GECTI | 24/0 |
| V3-1 | V5-B1 alt | W | GECTI | GECTI | 24/0 |
| V3-1 | V5-B1b | G+W | GECTI | GECTI | 48/0 |
| V3-1 | V5-KESME | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 4/20 |
| V3-1 | V5-T-ENV | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/24 |
| V3-1 | V5-T-ENV | W | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/24 |
| V3-1 | V5-CD3 | G | GECTI | GECTI (yonlu; esleme kaniti DEGIL) | 347/0 |
| V3-1 | V5-CD1 | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/1 |
| V3-1 | V5-CD1 | W | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/1 |
| V3-2 | V5-B1 üst | G | GECTI | GECTI | 24/0 |
| V3-2 | V5-B1 alt | G | GECTI | GECTI | 24/0 |
| V3-2 | V5-B1 üst | W | GECTI | GECTI | 24/0 |
| V3-2 | V5-B1 alt | W | GECTI | GECTI | 24/0 |
| V3-2 | V5-B1b | G+W | GECTI | GECTI | 48/0 |
| V3-2 | V5-KESME | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 4/20 |
| V3-2 | V5-T-ENV | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/24 |
| V3-2 | V5-T-ENV | W | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/24 |
| V3-2 | V5-CD3 | G | GECTI | GECTI (yonlu; esleme kaniti DEGIL) | 327/0 |
| V3-2 | V5-CD1 | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/1 |
| V3-2 | V5-CD1 | W | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/1 |
| V3-3 | V5-B1 üst | G | GECTI | GECTI | 24/0 |
| V3-3 | V5-B1 alt | G | GECTI | GECTI | 24/0 |
| V3-3 | V5-B1 üst | W | GECTI | GECTI | 24/0 |
| V3-3 | V5-B1 alt | W | GECTI | GECTI | 24/0 |
| V3-3 | V5-B1b | G+W | GECTI | GECTI | 48/0 |
| V3-3 | V5-KESME | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 4/20 |
| V3-3 | V5-T-ENV | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/24 |
| V3-3 | V5-T-ENV | W | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/24 |
| V3-3 | V5-CD3 | G | GECTI | GECTI (yonlu; esleme kaniti DEGIL) | 322/0 |
| V3-3 | V5-CD1 | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/1 |
| V3-3 | V5-CD1 | W | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/1 |
| V3-4 | V5-B1 üst | G | GECTI | GECTI | 24/0 |
| V3-4 | V5-B1 alt | G | GECTI | GECTI | 24/0 |
| V3-4 | V5-B1 üst | W | GECTI | GECTI | 24/0 |
| V3-4 | V5-B1 alt | W | GECTI | GECTI | 24/0 |
| V3-4 | V5-B1b | G+W | GECTI | GECTI | 48/0 |
| V3-4 | V5-KESME | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 4/20 |
| V3-4 | V5-T-ENV | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/24 |
| V3-4 | V5-T-ENV | W | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/24 |
| V3-4 | V5-CD3 | G | GECTI | GECTI (yonlu; esleme kaniti DEGIL) | 241/0 |
| V3-4 | V5-CD1 | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/1 |
| V3-4 | V5-CD1 | W | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/1 |
| V3-5 | V5-B1 üst | G | GECTI | GECTI | 24/0 |
| V3-5 | V5-B1 alt | G | GECTI | GECTI | 24/0 |
| V3-5 | V5-B1 üst | W | GECTI | GECTI | 24/0 |
| V3-5 | V5-B1 alt | W | GECTI | GECTI | 24/0 |
| V3-5 | V5-B1b | G+W | GECTI | GECTI | 48/0 |
| V3-5 | V5-KESME | G | GECTI | GECTI | 6/18 |
| V3-5 | V5-T-ENV | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/24 |
| V3-5 | V5-T-ENV | W | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/24 |
| V3-5 | V5-CD3 | G | KALDI | KALDI: kritik satir ust bant 1,10 asildi; karar agaci = BILGI + sinirlama, program degismez | 300/0 |
| V3-5 | V5-CD1 | G | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/1 |
| V3-5 | V5-CD1 | W | BOS-GECIS | BOS-GECIS (GECTI sayilmaz) | 0/1 |

P75 (zorunlu es-lik; karar hucresi DEGIL): betikte ham KALDI gorunen B1/B1b satirlari **BILGI (P75 eksik As)** diye okunur, program/kural ayari yok:

| Tasarim | Kapi | Oturum | Betik durumu | Raporlama etiketi |
|---|---|---|---|---|
| V3-1 | V5-B1 alt | G | KALDI | BILGI (P75 eksik As) |
| V3-1 | V5-B1b | G+W | KALDI | BILGI (P75 eksik As) |
| V3-2 | V5-B1 alt | G | KALDI | BILGI (P75 eksik As) |
| V3-2 | V5-B1b | G+W | KALDI | BILGI (P75 eksik As) |
| V3-3 | V5-B1 alt | G | KALDI | BILGI (P75 eksik As) |
| V3-3 | V5-B1b | G+W | KALDI | BILGI (P75 eksik As) |
| V3-4 | V5-B1 alt | G | KALDI | BILGI (P75 eksik As) |
| V3-4 | V5-B1b | G+W | KALDI | BILGI (P75 eksik As) |
| V3-5 | V5-B1 alt | G | KALDI | BILGI (P75 eksik As) |
| V3-5 | V5-B1b | G+W | KALDI | BILGI (P75 eksik As) |

## 2. CD3 dagilim tablosu (G oturumu, P00; ETABS D/C > 0,3 satirlari; oran = program(muafiyetsiz, bayrak ACIK) / ETABS)

Makalede bu dagilim verilir; '4/5 gecti' denmez. Oranlar program>ETABS yonune (muhafazakar) kaymistir; bunun nedeni ACIK (hipotez, kanitlanmadi).

| Tasarim | n | min | medyan | p95 | maks | < 0,95 | > 1,10 | > 1,15 | program>ETABS | kritik satir oran (combo/eleman) | betik durumu |
|---|---|---|---|---|---|---|---|---|---|---|---|
| V3-1 | 347 | 0.977 | 1.096 | 1.140 | 1.155 | 0 | 148 | 4 | 332 | 1.083 (G10/E13) | GECTI |
| V3-2 | 327 | 0.977 | 1.095 | 1.141 | 1.142 | 0 | 134 | 0 | 312 | 1.094 (G10/E13) | GECTI |
| V3-3 | 322 | 0.990 | 1.120 | 1.148 | 1.173 | 0 | 268 | 14 | 308 | 1.086 (G11/E15) | GECTI |
| V3-4 | 241 | 0.975 | 1.144 | 1.259 | 1.260 | 0 | 182 | 112 | 226 | 1.070 (G11/E15) | GECTI |
| V3-5 | 300 | 1.056 | 1.122 | 1.163 | 1.164 | 0 | 180 | 66 | 300 | 1.159 (G04/E10) | KALDI |

## 3. ETABS oturumu stdout kapilari (`GATE|` satirlari; betik tablosunda yok)

| Kapi | GECTI | diger | toplam satir |
|---|---|---|---|
| V4-COMBO-DEF | 20 | - | 20 |
| V4-COMBO-FE4 | 20 | - | 20 |
| V4-COMBO-FZ | 20 | - | 20 |
| V4-PREF | 20 | - | 20 |

Bu kapilar kombinasyon tanimi / taban kuvveti / uc kuvvet okumasi farkini sinar (ETABS-FEM); program dogrulamasi degildir.

## 4. Tabloda ve stdout'ta BULUNMAYAN kapilar

- V5-REG: V3 kaniti BULUNAMADI
- V5-UNIT: V3 kaniti BULUNAMADI
- V5-CD-KAP: V3 kaniti BULUNAMADI
- V5-MAX: V3 kaniti BULUNAMADI
- V5-DESEN: V3 kaniti BULUNAMADI
- V5-CD2: **URETILMEDI** (GATES_V5 §3 ile §11 tutarsiz; betik degistirilmeden ayri etiketli betik gerekir; o zamana dek 'URETILMEDI')
- V5-CD2b: **URETILMEDI** (GATES_V5 §3 ile §11 tutarsiz; betik degistirilmeden ayri etiketli betik gerekir; o zamana dek 'URETILMEDI')
- V5-T-AT: V3 kaniti BULUNAMADI
- V5-T-DUY: V3 kaniti BULUNAMADI
- V5-T-AL: satir yok (burulma dolu 0 oldugundan satir uretilmedi)

## 5. Program maliyeti (ETABS kosusundaki 'PROGRAM: maliyet') ve P75 eksik As

| Tasarim | ETABS'e giden program maliyeti TL (lifsiz-esdeger) | PatLLF arg | P75 eksik yuz (G+W) | P75 ust sinir kutle kg |
|---|---|---|---|---|
| V3-1 | 456329 | 0 | 4 | 26.30 |
| V3-2 | 457459 | 0 | 4 | 27.93 |
| V3-3 | 461219 | 0 | 4 | 25.69 |
| V3-4 | 469193 | 0 | 4 | 22.10 |
| V3-5 | 467435 | 0 | 4 | 35.87 |

ETABS lif katkisini okumaz; V3-5 icin V3_SELECTION_RECORD'daki lifli maliyet ile yukaridaki lifsiz-esdeger maliyet FARKLIDIR. P75'te ETABS gerekli As, saglananin ustunde (4 kiris alt yuzu/tasarim); ETABS varsayilan PatLLF degeri DOGRULANAMADI.

## 6. stderr ve ETABS ERROR satirlari

- stderr: 1 farkli metin; dagilim: 10x 'Cannot open file / BufferFileIn::BufferFileIn():  / fileName = .Y_ / Cannot open file / BufferFileIn::BufferFileIn():  / fileName = .Y_'
- stdout 'ETABS ERROR' satirlari: 20x 'ETABS ERROR ret=1 in SetDiaphragm D1' (N2 ve n1 kosularinda da ayni satir var; etkisi incelenmedi).
- `.Y_` iletisinin kok nedeni BILINMIYOR; sinirlama cumlesi veya Process Monitor izi gerekir.
