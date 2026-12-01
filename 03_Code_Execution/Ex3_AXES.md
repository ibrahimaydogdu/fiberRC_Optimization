# Ex3_AXES.md — Ö3 eksen ve yönelim belgesi (V0c; WP-2)

**Sürüm:** v0.1 (2026-11-22, Claude Code fork). **Kaynaklar:** `04_Results/ex3/v0b/V0B_FINDINGS.md` (V0b ve V0c ek), `04_Results/ex3/v0c/v0c_log.txt` (ETABS 22.6.0, tezin EDB kopyası, salt okuma), Ö1 `FemRcModel/RcFrameBuilder.vb` ve `ColumnDesign.vb` kaynak okuması, ön kontrol (aşağıda). **Etiketler:** [E-D] ETABS-DOĞRUDAN okuma; [KOD] kaynak okuma; [ÖN] bu oturumda donmuş DLL ile çalıştırılan küçük kontrol (makale bulgusu değildir, birim testi yerine geçmez); DOĞRULANAMADI.

## 1. Global eksenler ve geometri (EDB eksen adlandırması esas)
- X = 12 m (2 açıklık × 6 m), Y = 10 m (2 açıklık × 5 m), Z yukarı; kat kotları 0 / 3,5 / 7,0 m. 27 düğüm, 42 çerçeve (18 kolon + 24 kiriş) [E-D V0a].
- Mesnet: z = 0 düğümleri (9 adet) ankastre [E-D V0b]. Bizim modelde: aynı (VARSAYIM, spec §1).
- **N&C Şekil 1 ile eksen adı (x/y) eşleşmesi DOĞRULANAMADI.** Eksen adı yalnız kolon "x"/"y" etiketini ve rüzgâr cephe genişliğini etkiler (spec §0.2). Hat adları (A/B/C, 1/2/3) EDB'de okunmadı; koordinat düzeyinde yazılır.
- Rüzgâr: +X yönünde cephe genişliği = Y uzunluğu 10 m; +Y yönünde 12 m (spec §3.1). X rüzgârı kolonda **M3** (XZ düzlemi), Y rüzgârı **M2** (YZ düzlemi) üretir (V0c log §E kolon uç kuvvetleri: Wx → V2/M3, Wy → V3/M2 [E-D]).

## 2. Kolon
| Öğe | Kural | Kanıt |
|---|---|---|
| Yerel 1 | +Z (i = alt düğüm, j = üst düğüm) | [E-D] 18 kolonun tümü; [KOD] `SetAxes` |
| Yerel 2 | +X | [E-D] `GetTransformationMatrix` (localAngle = 0); [KOD] |
| Yerel 3 | +Y (= yerel 1 × yerel 2) | [E-D]; [KOD] |
| Spec "x × y" boyutu | x = **X doğrultusu**, y = **Y doğrultusu** boyutu; örn. 25×30 = 250 mm X, 300 mm Y | [E-D] V0c: T3 = 250, T2 = 300; I33 = 3,9063e-4 m⁴ = T2·T3³/12, I22 = 5,6250e-4 m⁴ |
| ETABS tanımı | `T3` = yerel 2 (X) doğrultusu boyutu (derinlik), `T2` = yerel 3 (Y) doğrultusu boyutu | [E-D] (ETABS adı: I33 yerel 3 etrafında; X boyutu küp alınır) |
| Ö1 FEM eşlemesi | `MakeSection(name, bMm, hMm, …)`: **h = yerel 2 (X)**, **b = yerel 3 (Y)**; I33 = b h³/12 (M3, XZ düzlemi), I22 = h b³/12 (M2, YZ düzlemi) | [KOD] `RcFrameBuilder.MakeSection`, `HalfColumn` (Depth, yerel 2/X boyunca) |
| **Ö3 dönüşümü** | **b = y, h = x** (kod: `Ex3Axes.ColumnBH`) | spec 250×300 için [ÖN]: `MakeSection(…, b = 300, h = 250)` → I33 = 3,9063E-004, I22 = 5,6250E-004 (ETABS V0c ile aynı) |
| ETABS yazma (WP-6) | `SetRectangle(T3 = h, T2 = b)` aynı eşleme; yazma yönü V1'de ETABS'ten geri okuma ile sınanır | DOĞRULANAMADI (yalnız okuma yapıldı) |
| P-M eğrileri | M3 eğrisi `ColumnDesign.MakeSection(b, h, …)` (derinlik h = X); M2 eğrisi `MakeSection(h, b, …, transposed:=True)` (derinlik b = Y); bar düzeni `PerimeterCounts` ile iki yönde aynı fiziksel çubuk kümesi | [KOD]; [ÖN]: 250×300, 8 çubuk → kenar sayıları 3 + 3, perimeter 2(3+3) − 4 = 8 |
| Kuvvet dizini | `FaceForce`: i ucu (P, V2, V3, T, M2, M3), j ucu (aynı); M2 = indeks 4/10, M3 = indeks 5/11 | [KOD] `ColumnDesign.CheckGroup` |

**Not (ETABS adlandırması):** `T3` etiketi "yerel 3 doğrultusu" gibi okunur; V0c okuması tersini gösterir (T3 boyutu X'te). Bu yüzden bu belge **boyutu doğrultu adıyla** (X, Y) yazar; ETABS alan adı kullanılmaz.

## 3. Kiriş
| Öğe | Kural | Kanıt |
|---|---|---|
| Yerel 1 | i → j (düşük → yüksek koordinat): X kirişinde +X, Y kirişinde +Y | [KOD]; [E-D] çerçeve 1 ve 13 |
| Yerel 2 | +Z (düşey) | [E-D]; [KOD] (düşey olmayan çubuklarda `ax2 = (0,0,1)`) |
| Yerel 3 | yerel 1 × yerel 2: X kirişinde **−Y**, Y kirişinde **+X** | [KOD] hesap; [E-D] "yerel 3 = l1×l2" |
| Kesit | **h = düşey boyut (yerel 2)**, **b = yatay boyut (yerel 3)**; I33 = b h³/12 | [KOD]; [E-D] 350×200: derinlik 350 düşey |
| Moment/kesme | düşey yük: M3 ve V2 (eğilme düzlemi 1–2) | [KOD] |
| İşaret | yerel (1, 2, 3) her iki yönde sağ-el ve 2 yukarı → sagging işareti X ve Y kirişinde aynı | [KOD] çıkarım; **birim testle sınanır (WP-5)** |

## 4. Gruplar (spec D-1) ve EDB eşleşmesi
| Grup | Üyeler (2 kat × …) | Boyut değişkenleri | EDB |
|---|---|---|---|
| BG1 (N&C B1 + B2) | X yönü, 6 m: y = 0, 5, 10 hatları × 2 açıklık × 2 kat = **12 eleman** | h 300–600, b 200–400 (x1, x2) | çerçeve 1–12: 350 × 200 [E-D] |
| BG2 (N&C B3 + B4) | Y yönü, 5 m: x = 0, 6, 12 hatları × 2 açıklık × 2 kat = **12 eleman** | h 250–500, b 200–400 (x3, x4) | çerçeve 13–24: 300 × 200 [E-D] |
| C1 (iç) | (6; 5) × 2 kat = 2 | x, y 250–500 | 25×25 kolonlar çerçeve 25, 26 (x = 6, y = 5) [E-D] (tezin tasarımı, N&C Tablo 4 değil) |
| C2 (kenar) | (6; 0), (0; 5), (12; 5), (6; 10) × 2 kat = 8 | x, y 250–500 | tezde 25×30 kolonlar arasında [E-D konum listesi] |
| C3 (köşe) | (0; 0), (12; 0), (0; 10), (12; 10) × 2 kat = 8 | x, y 250–500 | 25×30 [E-D] |
- Kiriş grup 1 = 6 m kirişler eşlemesi: N&C Tablo 9 L/h = 17 (6/0,35 = 17,1) [ÇIKARIM, spec §0.12; EDB'de sayı ve yön doğrulandı].
- **Değişken sırası (ÖNERİ, WP-4'te sabitlenir):** x5–x10 = C1x, C1y, C2x, C2y, C3x, C3y; her kiriş grubunda (h, b); iki katta aynı kesit.
- Kat grubu yok: her grup iki katta aynı kesit (spec §1).

## 5. Birim test kabul maddeleri (WP-5'e girdi)
1. 250 (X) × 300 (Y) kolon: I33 = 3,9063e-4 m⁴ ve I22 = 5,6250e-4 m⁴ (ETABS V0c ile aynı; [ÖN] sonucu tekrarlanır).
2. Kolon ve kiriş yerel eksen vektörleri (kolon: (0,0,1), (1,0,0), (0,1,0); X kirişi: (1,0,0), (0,0,1), (0,−1,0); Y kirişi: (0,1,0), (0,0,1), (1,0,0)).
3. Aynı düşey yük altında X ve Y kirişinde sagging işareti aynı; kolon M3 yalnız X rüzgârında, M2 yalnız Y rüzgârında.
4. Eğilme düzlemi başına derinlik: M3 eğrisi derinliği = X boyutu, M2 eğrisi derinliği = Y boyutu.
5. ΣFz = uygulanan toplam (Live 576,00 kN; Dead levha 1 227,6 kN); rüzgâr taban kesmesi = 49,88 / 59,85 kN.

## 6. Sınırlar
- Eksen adının N&C Şekil 1 ile eşleşmesi DOĞRULANAMADI; "N&C ile aynı yönelim" denmez.
- Bu belge tezin EDB'sinin okunmasına ve Ö1 kod okumasına dayanır; Ex3 FEM ve ETABS kurucuları yazılmadığından yazma yönü ve ETABS ↔ FEM yönelim eşleşmesi henüz sınanmadı (V1/V2-a kapısı).
