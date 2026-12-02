# Resmî WP-8, tek sayfa (2026-12-02; ön-dondurma sonrası resmî tur; makale bulgusu DEĞİL)

**Koşu:** dondurma commit `bcff70a4004540f146dc5392a8da6f6f279772b0`; koşucu `Ex3RunnerT3AX.exe` `8bcc277f…62e1`, T3 `Ex3Model.dll` `0828f28f…3477` (günlük başlığı `EXPECTED_SHA256.txt` ile aynı); 13:12:20Z–13:16:26Z; 80 koşu × 100 FE (YAKO/BTO/ATO/RAND × lifsiz/lifli × 10; tohum 4001–4010); `--dop 2`; K2 AÇIK (noex), K4 KAPALI; 90 TL/kg; fR ×1,0; ETABS yok. stderr boş (0 bayt), 80/80 CSV.
**Çalıştırma notu:** betikteki `git -C "$ROOT"` bu makinede (git-bash, `/g/Drive'ım/...` yolu) çalışmadı (`cannot change to`); betik baytları DEĞİŞTİRİLMEDİ, `git -C` yolunu `cygpath -m` ile çeviren geçici bir kabuk sarmalayıcısıyla koşuldu. Commit varlığı doğrulandı.

**Çıkış kriterleri (PREREG:56; betimsel):**
1. Kutu içi uygun çözüm: 80/80 koşuda uygun (en iyi uygun maliyet 480 699 – 568 646 TL; sıralama/üstünlük yargısı yok).
2. Rüzgâr: kiriş için bağlayıcı FE: 0 dosya (windBindingBeam True yok); kolon için bağlayıcı (örnek dosyada True).
3. **Kiriş eksenel çekme oranı (PCR-AX):** günlük artık ölçüyor, `axLogFail` 0; tüm FE'lerde en büyük oran 0, NtMax 0 kN, eşiği (%2) aşan uygun FE 0. AÇIK NOKTA: oran her yerde tam 0 ve `undefinedGroupFE` 17–49 FE/koşu; günlük "çekme yok" ile "hesaplanmadı/tanımsız" ayrımını yapmıyor. Bu yüzden "ihmal edilebilir" DENMEZ; N2/ETABS tarafında teyit gerekir.
4. FE süresi (iş parçacığı başına): 0,050–0,077 s/FE (bu makine i5-11400H, `--dop 2`). Kampanya 1,8 M FE ≈ 12,5–19 saat (hesaplanmış; ≥ 1000 FE ölçümü yapılmadı).
5. FE hatası: 0.
6. Üst kat ötelenme ve kenara yapışma: bu sayfada TABLOLANMADI (ayrıca çıkarılacak; önceki teknik pilotta 8,3e-4 / H/500 eşiği altında kalmıştı, bu turda doğrulanmadı).
