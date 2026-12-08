# Critic incelemesi tur 2: V3 ETABS tek-kolon turu, koşul 1–4 uygulaması

Tarih 2026-12-07. Salt-okur. Girdiler: `handcalc/V3_HANDCALC_REPORT.md` (SHA 1aa76f00…), `tools/v3_etabs_pmm_recompute.py`, `tools/v3_etabs_classify.py`, `colsingle/full/*`, `EtabsColSingle/Program.vb`, HANDOFF (224), `SUPPLEMENTARY_INDEX.md`. Önceki tur: `Review_v3_etabs_colsingle_critic.md` (KOŞULLU ONAY).

## Bulgular (önem sırasıyla)

### K1 (YÜKSEK) T1/T4 "(B) < 1" sonucu betik artefaktıdır; "φPn,max hipotezi" ve "eşzamanlı e_min doğrulanmadı: 3 vaka" yanlış çerçeve
- `with_emin` (`v3_handcalc_col.py` satır 203–207) iki varyantın büyüğünü alır: e_min ana eksende (m2 gerçek) ve e_min ikinci eksende (m3 gerçek). ETABS PMM satırı bu iki varyantın kritik olanını ZATEN seçmiştir. Satırda diğer eksen momenti 0 ise `with_emin` ikinci varyantı üstüne ekler ve ETABS'in hesaplamadığı iki eksenli e_min talebi yaratır. Betiğin "idempotans" sayacı (`M3<e3*0.999 or M2<e2*0.999 and M2>0`) M2 = 0 satırlarını `M2>0` koşuluyla hariç tutar; bu yüzden 3 değil 11 vaka etkilenir.
- Kanıt (CSV'den yeniden hesaplandı): P > 0 ve PMM satırında bir eksen momenti < P·e_min olan vaka 11: 1, 2, 16, 17, 34, 35, 53, 54 (T1) ve 15, 33, 52 (T4). Bu 11 vaka **tam olarak** (B) ETABS/YÜZEY < 1 (0,930–0,972) ve ETABS/PROGRAM 0,836–0,871 çıkan vakalardır; başka hiçbir vakada ETABS/YÜZEY < 1 yok. Örnek vaka 1: ETABS satırı M3 = 22,69, M2 = 0; program D/C girdi kuvvetiyle 0,500, ETABS kuvvetleriyle `with_emin` sonrası 0,594 (+%19, δns'nin 1,6 %'sinden çok büyük); ETABS D/C = 0,505 ≈ 0,500 × δns 1,0158 = 0,508. (A)'da T1 ETABS/PROGRAM 1,010–1,026: ETABS bu vakalarda programla δns kadar farklı, yani tek-eksen e_min ile tutarlı.
- Sonuç: rapor §6a'daki "Hipotez: T1/T4'te ETABS'in D/C'yi φPn,max ile sınırlı bir ölçüyle okuması" gereksizdir; basit açıklama betikteki çifte e_min'dir. Hipotez etiketi doğru (doğrulanmadı) ama yanlış nedeni öne sürüyor. §6a "e_min notu" yalnız 15/53/54'ü sayıyor; T1/T4'ün 8 ek vakası atlanmış; "(B) T1/T4 0,930–0,972" raporda ETABS'e dair bulgu gibi duruyor, oysa betik hatasıdır. HANDOFF (224) aynı sayıyı ("T1/T4 (B)'de 0,930–0,972") taşıyor.
- Etki: (B) sınıf sayılarındaki 11 vaka ("ayrıştırılamadı" içinde) geçersiz; (B) alt küme tablosu T1/T4/emin-baskin satırları geçersiz. T2a–T9 (P = 0 dahil) etkilenmez (satırlarda e_min zaten her iki eksende ≥ gerekli ya da P = 0).
- Gerekli: (B) hesabında `with_emin` kullanılmasın (ETABS kuvvetleri doğrudan `fn`'e verilsin) ya da yalnız yükü P·e_min altında kalan eksen için değil hiç sarma yapılmasın; T1/T4 yeniden hesaplansın; 3 vakalık not yerine 11 vaka ve mekanizma yazılsın; φPn,max hipotezi kaldırılsın. ETABS gerekmez.

### K2 (ORTA) "eşzamanlı e_min" ifadesi hâlâ fazla güçlü
- §2 son madde ve §6a ilk madde ("ETABS e_min diğer eksene eşzamanlı eklendi"): veri iki okumaya izin verir. emin-yan vakalarında satır (M3 gerçek, M2 ≈ P·e_min) hem "eşzamanlı" hem "eksen başına ayrı e_min, diğer eksen gerçek momentiyle" ile tutarlı; saf eksenel T1'de satır tek eksenli (M2 = 0) ve eşzamanlı iki-eksen e_min'e AYKIRI. İkinci okuma (ACI per-axis) tüm veriyle uyumlu; "eşzamanlı" cümlesi "ölçüldü" diye yazılmamalı. (Önceki tur "eşzamanlı doğrulandı" demişti; bu turda T1 satırlarıyla geri çekilmesi gerekir. Program bu okumayı zaten uygulayan `with_emin` varyantlarıyla aynıdır.)

### K3 (ORTA) "Sapma talep tarafından değil kapasite/D/C tanımı tarafından gelir" fazla güçlü
- (B) ETABS/YÜZEY T2a–T9 aralığı 1,002–1,049 doğru ve (A) ile min–maks aynı (1,002–1,049) ama tür bazında değişiyor: T2a maks 1,038 → 1,025, T6 1,035 → 1,030, T8 1,037 → 1,029, T9 1,032 → 1,020, T3b aynı (P = 0). Yani talep bileşeni (δns) yaklaşık 0,5–1,3 puan açıklıyor; kalan 0–3 puan kapasite/D/C tanımında. "Yalnız kapasite tarafı" değil; "kalan fark ETABS'in kendi kuvvetlerinde de sürüyor (0–5 %); δns payı tür bazında 0,5–1,3 puan; kalanın nedeni (aday a, b, d, e) ayrıştırılmadı" yazılmalı. "ETABS/YÜZEY 1,002–1,049 A ile aynı aralık" cümlesi yanıltıcıdır (min–maks tesadüfü).

### K4 (ORTA) Rapor/HANDOFF'ta sayı karışıklığı ve tek hatalı yön ifadesi
- §6a "Yasak" satırı "ETABS/program 0,625–1,026; 19/69 > 1" (A kümesi), aynı bölümün önceki satırı "ETABS/PROGRAM 0,625–1,012" (B). Birebir doğru (A: 0,6255–1,026, 19 vaka; B: 0,6255–1,0125, 10 vaka) ama hangi küme olduğu belirtilmemiş. HANDOFF "0,625–1,026" yalnız A'dır.
- "T3b P = 0'da programın doğrusal toplamı ETABS'ten 18–37 % yüksek": ETABS/PROGRAM P = 0 T3b vakalarında 0,626–0,823 (vaka 31, 13, 50, 69); (1 − 0,823) = %18 ve (1 − 0,626) = %37 ETABS'in programın ALTINDA olduğu paydası programdır. "Program ETABS'ten %18–37 yüksek" ifadesi programı payda alınca yanlış (program/ETABS = 1,22–1,60, yani 22–60 % yüksek). Doğrusu: "ETABS D/C'si programınkinden %18–37 düşük" veya "program/ETABS 1,22–1,60". Önceki turdaki taslak cümlesinden devralınmış; düzeltilmeli.
- §3 (satır 36) hâlâ "kalan çarpanın büyük kısmı büyük olasılıkla talep tarafıdır (δns/e_min)" ÇIKARIMI taşıyor. §6a ile gerilim var (ölçülen δns payı ≤ %2,6; 1,26 vs kapasite farkı ≈ 1,07 hesabı G13/E10 için kuvvet okunmadan açık). §3'e "§6a'ya göre δns ≤ %2,6; ÇIKARIM zayıflar" notu düşülmeli.

### K5 (DÜŞÜK) Koşul 1 (δns ifadeleri; Program.vb)
- δns = 1 ifadesi: §5 (araç satırı: "ETABS yine de δns uyguladı") düzeltilmiş; §1, §2, §4 ve §7'deki "δ = 1" ifadeleri programın ColCap girdisini tanımlar (ETABS için değil), doğru. §6 satır 64 ("tur δns'yi sınamaz (lu = 1 m; kısa kolon)") ön kayıt metni olarak duruyor, §6a ile düzeltilmiş; kabul. §6 değişmedi mi: önceki sürüm dosyası olmadığından (rapor tek commit 8f94446 içinde, working copy = HEAD) bire bir diff YAPILAMADI; §6 metni önceki turda alıntılanan içerikle ve kendi içinde tutarlı, "değiştirilmedi" ibaresi üzerinde duruyor (doğrulanamadı, itiraz yok).
- Program.vb: yorum satırları 12 ve 14 düzeltilmiş (grep); kod satırlarında "delta" izi yok. "Yalnız yorum" iddiası git diff ile doğrulanamaz (dosya tek commit'te, HEAD = çalışma kopyası; önceki sürüm yok). SHA 3425af7c… HANDOFF'la tutarlı (çalışma kopyası). Ek not: SUPPLEMENTARY_INDEX satır 78 hâlâ eski SHA'ları taşıyor (rapor 5ac624b7… ≠ güncel 1aa76f00…; Program.vb 6871aed9… ≠ 3425af7c…; "ETABS ile henüz denenmedi" eskimiş). Satır 79 SHA vermiyor.

### K6 (DÜŞÜK) Koşul 4 (68/71)
- Yeniden koşu yapılmadı; "n = 69", "69/71 geçerli", "iki vaka tablolara katılmaz", "bat hazır, KOŞULMADI" rapor ve HANDOFF'ta açık. classify.md "Geçersiz/eksik vaka: 68, 71 (69 geçerli)" yazıyor. Uygun. Eksik: ana metne N = 6 T4/T8 girecekse yeniden koşu şartı HANDOFF'ta var, rapor §6a'da yok (düşük).

## Koşul 2 ve 3 teknik denetimi
- PMM Top satırı: (P, |MMajor|, |MMinor|, RatioRebar) doğru indeksle (v[5], v[6], v[7], v[9]) okunuyor; P işareti basınç pozitif (CSV P = girdi P, vaka 22/27/66 kontrol). MMajor = M3 → ColCap `MMajor` = h derinlik ekseni: vaka 34 (C3, h = 250) M3 = 18,37 ≈ P·(15,24 + 0,03·250) = 17,94 × δns; h eşlemesi doğru. ColCap girdisi (P, M3, M2, etabs_ratio = 1, group) uyumlu; tasarım/etiket `assert` ile eşleştiriliyor.
- Bağımsız kontrol (5+2 vaka): 13 (T3b): girdi = PMM satırı (19,821/19,821), A ve B program 0,7000/0,7000, E/P 0,6569 her ikisinde; 22: M3 53,775 → 54,606 (×1,0155), M2 0 → 27,44 (≈ P·e_min·δ; A prog 0,746 → B 0,754); 27, 40, 44, 60, 66 benzer şekilde δns/e_min büyütmesi tutarlı (B prog / A prog = 1,005–1,016). Sapma yok. Vaka 1: yukarıdaki K1 artefaktı.
- Sayısal cümleler CSV/md ile: ETABS/YÜZEY 1,002–1,049 (T2a–T9) ✓; T1/T4 0,930–0,972 ✓ (artefakt); ETABS/PROGRAM (B) 0,6255–1,0125 ✓; T3b 0,6255–0,9245 ✓; T1/T4 0,836–0,871 ✓; sınıf sayıları dar/literal (A ve B) classify.md ile birebir ✓ (46/11/5/4/3; 46/8/7/5/3; 50/11/5/0/3; 50/7/7/1/4). R–PMM farkı 0,0005 ✓.
- Betik `v3_etabs_classify.py`: iki eşik (0,8 / 1,0), sınır bandı (eşik; 1,2) ve etiket mantığı ön kayıt §6 ile uyumlu; ETABS≈yüzey etiketi artık `ss=='y' and sp=='n'` (sinir yolu temizlenmiş); EL-TANIM sütunları md'de; PMM–R farkı md'de; md betik çıktısı (kod md'yi yazıyor, SHA df08ea86…). Vaka 15 literal eşikte "ETABS≈yüzey; program farklı" (ETABS/yüzey 0,952 için DEĞİL; (B)'de 0,952 > %1 farklı → sınıfa düşmez; (A)'da 1,009) tutarlı. Sınıflama (B) T1/T4 için K1 yüzünden geçersiz.
- SHA tutarlılığı (HANDOFF 224): Program.vb 3425af7c ✓, recompute.py 7626d9ad ✓, recompute.csv be701e21 ✓, classify.py 5ba6ad42 ✓, classify.md df08ea86 ✓.

## Yasaklar ve yapılabilir
- Yasak ihlali YOK: "program doğrulandı", "ETABS≈fiber yüzey (genel)", "program ETABS'ten muhafazakâr", "1,26'nın nedeni kapasite tarafıdır", "tur δns'den arındırılmış" ifadeleri yasak listesinde, kullanılmıyor. İhlale yakın: K3 ("talep tarafından değil") ve K1 (T1/T4 ETABS bulgusu gibi sunuluyor).
- Yapılabilir (ek): "P = 0 tek eksenli ve ETABS kuvvetleriyle yeniden hesap: ETABS/YÜZEY 1,002–1,012 (δns yok)"; "T3b P = 0'da ETABS D/C'si program D/C'sinden %18–37 düşük (program/ETABS 1,22–1,60)".

## Koşullar (ONAY için)
1. (B) hesabından `with_emin` sarmasını kaldırıp 11 vakayı (1, 2, 15, 16, 17, 33, 34, 35, 52, 53, 54) yeniden hesaplayın; classify (B) yeniden üretin; §6a "e_min notu", T1/T4 hipotezi ve 0,930–0,972 cümleleri düzeltilsin (HANDOFF dahil). ETABS gerekmez.
2. "Eşzamanlı e_min" ifadesini "eksen başına ayrı (diğer eksen gerçek moment)" okumasıyla uyumlu yazın; T1 satırları eşzamanlıya karşı.
3. K3 cümlesini yumuşatın (δns payı 0,5–1,3 puan); K4: hangi küme (A/B) belirtilsin, "%18–37" yönü düzeltilsin, §3 ÇIKARIM notu.
4. SUPPLEMENTARY_INDEX satır 78'in SHA'ları güncellensin ya da "güncel değil, satır 79" notu.

Sonuç: Koşul 1, 3 ve 4 büyük ölçüde uygulandı; koşul 2'nin hesabı T2a–T9 için doğru ama T1/T4'te betik artefaktı rapora bulgu olarak girmiş ve yanlış hipotezle açıklanmış.

KARAR: KOŞULLU ONAY
