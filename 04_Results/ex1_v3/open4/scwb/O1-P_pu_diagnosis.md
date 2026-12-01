# SCWB Pu/PMM teşhisi (O1-P; PROGRAM-tarafı döküm + ima edilen ETABS ΣMnc; ETABS bu turda AÇILMADI)

Yöntem: (1) `Ex1ScwbPu` (donmuş FemRcModel c1a95951…, FemCore 8da9dfd2…, RcCore 14f84b75…; maliyet 1 386 277,2947439728 TL = kayıtlı; yeni araç, programa dokunmaz) her birleşim için programın kullandığı eksenel aralığı (min/maks Nd, deprem birleşimleri), uçlardaki Mr ve Mr(P) eğimini yazar. (2) ima edilen ETABS ΣMnc = ETABS oranı × ΣMnb; ΣMnb bilinmediğinden iki varsayım: A = programın tek-donatılı elle ΣMnb (SCWB_separation), B1 = basınç donatılı (scwb_comp_steel_check). (3) Programın Mr(P) eğimiyle doğrusal ters çözüm: ima edilen ΣMnc'yi veren ortak ΔP (kN) = (ΣMc,ima − ΣMc,program)/Σeğim. ÇIKARIMdır (ETABS Pu ve Mn okunmadı); ΔP < 0, "ETABS daha düşük eksenel yükte Mn okuyor gibi" demektir ve Pu seçimi ile PMM ayrıklaştırmasını AYIRMAZ.

| kat | satır (birleşim×yön) | kolon/birleşim | ima ΣMc/program ΣMc, A (min / med / maks) | B1 (min / med / maks) | ΔP A (kN) | ΔP B1 (kN) |
|---|---|---|---|---|---|---|
| 1 | 24 | 2 | 0.981 / 0.986 / 0.987 | 0.997 / 1.004 / 1.010 | -33.5 / -21.5 / -21.1 | -4.0 / 5.2 / 15.7 |
| 2 | 24 | 2 | 0.979 / 0.985 / 0.985 | 0.995 / 1.002 / 1.008 | -27.8 / -21.8 / -21.7 | -6.2 / 2.5 / 12.4 |
| 3 | 24 | 2 | 0.964 / 0.986 / 0.993 | 0.978 / 1.005 / 1.031 | -44.9 / -18.8 / -10.3 | -27.6 / 6.3 / 45.7 |
| 4 | 24 | 1 | 0.963 / 0.984 / 0.996 | 0.977 / 1.004 / 1.034 | -44.1 / -20.3 / -5.6 | -27.4 / 5.3 / 46.5 |

Çatı (kat 4; tek kolon) en düşük 12 satır (ima/program A):

| birleşim | yön | grup | program Mc kNm | ima Mc A | ima Mc B1 | ΔP A kN | ΔP B1 kN | programın Nd min / maks (kN) |
|---|---|---|---|---|---|---|---|---|
| J004 | y | CCorner_S34 | 200.0 | 192.7 | 195.5 | -44.1 | -27.4 | 32 / 66 |
| J024 | y | CCorner_S34 | 200.0 | 192.7 | 195.5 | -44.1 | -27.4 | 32 / 66 |
| J304 | y | CCorner_S34 | 200.0 | 192.7 | 195.5 | -44.1 | -27.4 | 32 / 66 |
| J324 | y | CCorner_S34 | 200.0 | 192.7 | 195.5 | -44.1 | -27.4 | 32 / 66 |
| J114 | y | CInter_S34 | 185.3 | 181.5 | 188.6 | -27.9 | +24.1 | 139 / 214 |
| J214 | y | CInter_S34 | 185.3 | 181.5 | 188.6 | -27.9 | +24.1 | 139 / 214 |
| J224 | y | CEdge_S34 | 175.4 | 172.6 | 175.1 | -20.3 | -2.2 | 67 / 116 |
| J104 | x | CEdge_S34 | 175.4 | 172.6 | 179.3 | -20.3 | +27.5 | 67 / 116 |
| J124 | x | CEdge_S34 | 175.4 | 172.6 | 179.3 | -20.3 | +27.5 | 67 / 116 |
| J204 | x | CEdge_S34 | 175.4 | 172.6 | 179.3 | -20.3 | +27.5 | 67 / 116 |
| J224 | x | CEdge_S34 | 175.4 | 172.6 | 179.3 | -20.3 | +27.5 | 67 / 116 |
| J104 | y | CEdge_S34 | 175.4 | 172.6 | 175.1 | -20.3 | -2.2 | 67 / 116 |

Kat 1–3: ima/program A 0.964 / 0.985 / 0.993; B1 0.978 / 1.003 / 1.031; ΔP A -44.9 / -21.8 / -10.3 kN.

OKUMA (yalnız ÇIKARIM): ΔP programın kendi Nd aralığı ve ΣMnb varsayımıyla birlikte okunur; A ve B1 arasındaki fark, ETABS ΣMnb'sinin bilinmemesinin belirsizliğidir. ΔP tek bir mekanizmayı (Pu seçimi / PMM ayrıklaştırma / φ / poligon yaklaşımı) sınamaz.
