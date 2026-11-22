# İç Hakem (Critic) Turu: Ö2 V3, R8 gravite ölçek testi (`EX2_VALIDATION_REPORT.md` §10)

Tarih: 2026-11-20. Denetlenen: §10 ve `04_Results/ex2/v3_etabs/r8_gscale/s<k>/` (P_/F0_columns_*.csv, console.txt), `EtabsEx2_V3/Program.vb` (`--gscale`). Dosyalar değiştirilmedi.

## KARAR: KOŞULLU ONAY (ek materyal için; ana metne giriş yok)

Sayılar ham veriyle birebir; yorum doğru ama dar tutulmalı. Üç küçük düzeltme sonrası ek materyale girebilir.

## (1) Sayılar CSV'lerle birebir mi? EVET

Tüm 6 ölçek x {P, F0} x 4 CSV türü (A, B, C_nomag, A_vs_noex) için azami `ETABS_PMM` ve `ETABS_status` betikle yeniden çıkarıldı:
- Azami PMM (A ve B aynı; 4 hane): P 0,7622 / 0,7877 / 0,7919 / 0,7962 / 0,8005 / 0,8047; F0 0,7558 / 0,7810 / 0,7852 / 0,7894 / 0,7936 / 0,7979. Tablo ile aynı.
- O/S: P için k = 1,040, 1,045, 1,050'de yalnız E2 (PC03) ve E3 (PC04), C_Inter_S1, "Bottom"; F0 için yalnız k = 1,050'de aynı iki kolon/kombinasyon. k <= 1,035 (P) ve <= 1,045 (F0) hepsi "ok". Tablo ile aynı.
- Azami PMM her zaman E2/E3 değeri; yani O/S durumundaki sütunda tabloda verilen sayı O/S kolonun kendi D/C'sidir (rapor bunu sınırlama (ii) ile zaten uyarıyor).
- Adım artışı ≈ %0,53/0,005 (örn. 0,7877→0,7919): "≈ %0,5" doğru. O/S noktasında sıçrama yok: doğru.

## (2) Yorum ham veriyle desteklenir mi? EVET, ama iddia sınırı daraltılmalı

Destekleniyor: P eşiği (1,035; 1,040] aralığında, programın 1,0375'ini içerir; F0 (1,045; 1,050], 1,0467'yi içerir; sıralama (P F0'dan önce) ve sınırlayıcı kolon/kombinasyon aynı. C_nomag (büyütmesiz) kontrolü hiçbir ölçekte O/S vermiyor; yani bayrak büyütmeden geliyor (iyi bir iç kontrol, rapora eklenebilir).

Fazla iddia / eksik uyarı:
- a) "Programın δns kararı ETABS ile tutarlı" ifadesi eşik konumu için doğru, ama kanıt iki ikili bilgidir (ok/O/S) ve 0,005 genişliğinde iki aralıktır. ETABS'in δns değeri CSV'de yok (`ETABS626_in_implied` ve `_out_implied` sütunları tüm satırlarda 0,0000; çıkarılmamış). Program δns = 1,3800 (P) / 1,3755 (F0) ölçeksiz ve ölçeklenmiş dosyalarda aynı kalıyor (prog626_code ölçekten bağımsız; program tarafı bu koşuda yeniden hesaplanmadı). Yani "iki tarafın eşiği" karşılaştırması, programın önceden hesaplanmış kritik çarpanı (analysis4 §12) ile ETABS ölçeklemesi arasındadır; bu zaten §10'da yazılı, ama "tutarlı" sözcüğüne "(yalnız eşik aralığında; EI, βdns, Pc eşleşmesi gösterilmedi)" eklenmeli. Mevcut metin Z1'i AÇIK bırakıyor: yeterli.
- b) Eşiğin tesadüfen örtüşme olasılığı: aralık genişliği ≈ %0,5; programın tahmini eşik konumu ±%0,5 içinde olduğundan tutarlılık makul ama "doğrulama" değil, "çelişki yok" düzeyindedir. Metinde "doğruladı/doğrulandı" yok: iyi.
- c) ETABS O/S kriteri ETABS'in kendi EI/βdns varsayımına bağlıdır; ETABS ayarının (EI faktörü, βdns tanımı) ölçekte sabit kaldığı log'dan okunamadı. Öneri: bir cümleyle "tasarım tercihleri (DumpDesignSettings) tüm ölçeklerde aynı" ise `etabs_ex2_log.txt` ile teyit edip yazın, değilse belirtin.

## (3) Ölçek tüm kombinasyonlara uygulandı mı? EVET (kod + log), bir etiket uyarısı

- Program.vb 162-165: PC kombinasyonlarında SW (`cb.FSW*GScale`), G (`cb.FG*GScale`) ve her Q_E deseni (`cb.FQP*GScale`) çarpılıyor. 170-177: U1 ve U2 için `fac(q)*GScale` (SW, G, Q döngüsü). 835: `--gscale=` ayrıştırılıyor ve console'a yazılıyor.
- console.txt: her ölçek klasöründe "R8 gravity scale" 1 kez; "combination PC..." satırı 48 kez (24 kombinasyon x 2 durum P/F0); "design combinations in model: PC01...PC24, U1, U2". Hata/başarısızlık satırı 0.
- Ölçekleme bağımsız doğrulaması yalnız U1/U2 için var: console V1(b) reaksiyon farkı tam olarak %0,0/3,0/3,5/4,0/5,0 (SW, G, Q desen reaksiyonları ölçeksiz 0,0000, çünkü desenler değil kombinasyonlar ölçeklendi). PC01-PC24 katsayıları `GetCaseList` ile loglanmadı; PC ölçeklemesi kodla ve dolaylı kanıtla (PMM'nin artması, O/S'nin PC03/PC04'te çıkması) desteklenir, doğrudan okuma yok. Öneri: rapora "PC katsayıları koddan; U1/U2 reaksiyon farkı ile doğrulandı" yazın; istenirse bir ölçek için `GetCaseList` dökümü ek. (CheckGeometry içindeki "combo ..." dökümü bu çıktılarda görünmüyor.)
- Not: V2/V1 karşılaştırma dosyaları ölçeklenmiş ETABS ile ölçeksiz FEM'i yan yana koyuyor; `Program.vb` 38 yorumuna göre "etiketli". Ölçek klasörlerindeki `ratio_prog_ETABS` (örn. P E2 k=1,04'te NaN) ve `program_DC_code` sütunları ölçeksiz programdan geldiği için okunmamalı; §10 bunları kullanmıyor, ama ek materyal okuyucusu için bir satırlık uyarı ("bu klasörlerdeki program_* sütunları ölçeksizdir") gerekli.

## (4) Yasak iddia ihlali? HAYIR

"ETABS lifli kirişi doğruladı", "bağımsız doğrulandı", "optimum", "kapasite oranları <= 1" ifadelerinin hiçbiri §10'da yok; sınırlama (iv) lif katkısının ETABS'te bulunmadığını açıkça yazıyor. Tek yumuşak nokta: "tutarlı" sözcüğü (bkz. 2a). SUPPLEMENTARY_INDEX satırı ("eşik programın kritik çarpanlarıyla aynı aralıkta") tutarlı ve temkinli.

## (5) Eksik/yanlış etiket ve izlenebilirlik

1. Etiket: §10 başlığında "TASLAK ... yalnız ek materyal" var; doğru. "ETABS-EŞLEMELİ" etiketi (sehim bacağı için kullanılan) burada gerekmiyor; ancak "ölçekli ETABS ile ölçeksiz FEM karşılaştırması geçersizdir" notu klasöre (README veya SHA dosyası yanı) eklenmeli.
2. Araç ikilisi `bin/Release_p4` için SHA-256 / derleme tarihi §10'da yok (AGENTS kural 7: her koşu kaydı program sürümünü taşır). Eklenmeli; "yalnız ölçek seçeneği eklendi; diğer kod değişmedi" iddiası da bu SHA ve Release_p3'e karşı fark (diff) ile desteklenmeli (ben diff çalıştırmadım; doğrulanamadı).
3. ETABS sürümü console'da 22.6.0: rapora yazılmalı.
4. Kapsam sınırı: yalnız kolon PMM/O-S; kiriş eğilme, kesme, sehim yok (sınırlama (iii) bunu belirtiyor, iyi). Test yalnız gravite ölçeğidir; "g6 kısıtının doğrulandığı" gibi genellemeye gitmeyin.
5. Tek 2 kolon (E2, E3) belirleyici; örneklem 12 kolon içinde iki tane. Genelleme için "diğer 10 kolon taramada O/S vermedi" cümlesi doğru ve eklenebilir.

## Önerilen düzeltmeler (özet)

1. "tutarlı" cümlesine: "(yalnız ok/O-S eşik aralığı; δns, EI, βdns, Pc değerleri karşılaştırılmadı; ETABS δns sütunları çıkarılmadı)".
2. PC ölçeklemesinin kanıtını açıkça yaz: kod + U1/U2 reaksiyon farkı; PC katsayıları loglanmadı.
3. `Release_p4` SHA-256/derleme tarihi, ETABS 22.6.0 ekle; kod farkını (Release_p3 → p4, yalnız `GScale`) belirt.
4. r8_gscale klasörüne "program_* sütunları ölçeksiz" uyarısı.
5. İsteğe bağlı: C_nomag kontrolünü (hiçbir ölçekte O/S yok) tek cümleyle rapora ekle.

Ana metne giriş: yok (ek materyal; Z1, Z2-Z4, Z7, Z8 kapanana kadar).
