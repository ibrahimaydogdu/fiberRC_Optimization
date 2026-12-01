# İç Critic: PCR-30 taslağı (FEM ceza/kısıtına ETABS-kalibreli tolerans; 2026-11-23)

Kapsam: `03_Code_Execution/PROGRAM_CHANGE_REQUESTS.md` PCR-30; `04_Results/ex1_v3/pcr28/V3_REP_summary.md`; `active_constraints.md`; `ex1_v3/margins/all_T0_margins.csv`; `ex3/v2b_dc/V2B_REPORT.md`; `tools/pcr30_tol_offline.py` ve çıktısı. Rol: iç Critic (rol-oyunu; bağımsız hakem değildir, aynı yazar/oturum).

## KARAR: KOŞULLU ONAY (30a kısmen; 30b ertele; 30c kabul)

## Maddeler
1. **Yön doğru, ama "tolerans her şeyi çözer" değil.** Önerilen tolerans yalnız SCWB, Q, JT, Av/s (ve Ö3'te CD2) için savunulabilir. B3 (oran 0,581–3,504) ve Ö3 B1/B1b (1,00–3,64) skaler tolerans kabul etmez; bunlar KALDI kalır. Makale ve IA'ya "ETABS sorunları çözüldü" denmemeli; "SCWB/Q/Av-s sorunları hedeflenir, B3 açık".
2. **Kanıt gücü etiketleri yerinde, bir eksik:** SCWB 5/5 işaret tutarlı ama 5 tasarım tek bölge/yük/aynı DLL; sapmanın NEDENİ bilinmiyor. Nedeni bilinmeyen sapmaya tolerans koymak ampirik yamadır; bu açıkça "ampirik kalibrasyon" yazılmalı, "ETABS uyumu sağlandı" yazılmamalı.
3. **Döngüsellik:** tol'ler V3'te ölçülen aynı 5 tasarımdan çıkıyor; yeniden koşu sonrası V3 hold-out tasarımlar (yeni optimumlar) olacak: bu doğru. Ancak başarı kriteri ön kayıtlı olmalı (öneri: hold-out ≥ 4/5 tasarımda SCWB ve Av/s kapısı GEÇTİ; yoksa tolerans başarısız ilan edilir, tol büyütülüp tekrar denenmez ya da tekrar "post-hoc" etiketlenir).
4. **Çevrimdışı tarama (863 tasarım): yöntem ve sınır.** Sayılar (SCWB 0,03: lifsiz en ucuz +%0,43; lifli değişmez; üst duyarlılık +%1,02/+%0,42) kaydedilmiş uygun tasarımlar içindir; yeni optimum aramada farklı olabilir. "Maliyet %0,4 artar" cümlesi YASAK; "kayıtlı havuzda alt sınır tahmini" denir. CSV'de Av/s, B3, CD2, B1b yok: 0,075 toleransın maliyeti ölçülmedi. Marj tanımının (göreli) CSV'de program tarafından yazıldığı `active_constraints.md`'den teyitlidir ama SCWB marjı ile ETABS "+%2,47" sapmasının aynı ölçekte olduğu bir ÇIKARIMdır (g tanımı kaynaktan satır satır doğrulanmadı): uygulamadan önce kodda doğrulanmalı.
5. **Lifli kol:** ETABS lifi modellemez; tol lifsizden türetilir. Lifli/lifsiz eşit tol uygulansa da lifli tasarımın ETABS kanıtı "lifsiz-eşdeğer" kalır. Faz 3 bulgusu (lifli kampanyada lif çoğunlukla 0) nedeniyle tolerans etkisi lifli/lifsiz karşılaştırmasında yorumlanamaz; mevcut yasaklar sürer.
6. **Kural 7/8:** Ö1 yeniden koşusu donmuş kampanyaların yerine yeni bir sürüm üretir; eski sonuçlar ek materyalde "tolerans yok" olarak saklanmalı (silinmez). İstatistik aynı kalır (≥ 30 koşu, Mann–Whitney U + Holm).
7. **Ö3'te en ucuz yol:** kampanya yok, ön kayıt ile tol'u doğrudan koymak yeniden koşu gerektirmez. Ancak Ö3 tol'leri (CD2 0,07; Av/s 0,075) ZAYIF (2 bağımsız tasarım, min tasarımında Av,min kural farkı). Ön kayıtta "zayıf kanıt" etiketi şart.
8. **30b:** B3 5/5 KALDI iken tetikleyici hep çalışır; ertelenmesi doğru. **30c:** sayılar kayıttan (9 dk, 3,5 dk, 3,9 dk, 0,19 s/FE); yıllık ölçek aritmetiktir; kabul.

## Sıra önerisi (iç Critic)
(1) Tolerans tablosunu IA'ya sun, Av/s/B3/CD2 için çevrimdışı ölçümü (ETABS'siz) tamamla; (2) Ö3 ön kayıt; (3) Ö1 yeniden koşu kararı (SCWB, Q, JT, Av/s) hold-out kriteri ön kayıtlı; (4) 30b en sona.

## Beklenen kapanış koşulları
Kodda g/marj tanımı doğrulanır; bayrak-kapalı bit-bit regresyon (≥ 3 tohum); hold-out V3 ölçütü ön kayıt; makale beyanı (B3 açık, sebep bilinmiyor, ampirik kalibrasyon).
