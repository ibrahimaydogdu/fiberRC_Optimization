# Review Round Ö3 V1/V2-a: bağımsız dış hakem raporu (2026-11-22)

Not: bu rapor, iç Critic raporundan ayrı bir rol olarak yazıldı; aynı ajan tarafından üretildiği için gerçek bağımsızlık sınırlıdır (IA bilmeli). Yalnız `V2A_REPORT.md`, `GATES_FROZEN.md`, `gate_table.md` ve kısa SPEC/Ö1 kayıtlarına dayanır; ETABS çalıştırılmadı.

## Öneri: KÜÇÜK REVİZYON

## 1. V1-GEO: kapı tanımını değiştirmek kabul edilebilir mi?
Kısa yanıt: **kapıyı geriye dönük yeniden tanımlamayın; KALDI olarak bırakıp gerekçeli notla açıklayın.**

Gerekçem, kapının amacına ve dondurma kuralına dayanır:
- Kapı bir **topoloji eşitliği** testidir: ETABS modeli FEM ile aynı düğüm/çerçeve kümesi mi? Ölçülen: çerçeve 42 = 42, tüm FEM düğümlerinin koordinat farkı 0, analiz öncesi nokta sayısı 27. Yani kapının amacı karşılanmış görünüyor. Ama kapı metni (27 nokta, zaman belirtmeden) bunu söylemiyordu; sonuç görüldükten sonra "analiz öncesi" demek, eşiği sonuca uydurmaktır. Hakem gözüyle bu, küçük bir fark olsa bile, değişmezlik iddiasına gölge düşürür; "KALDI + açıklama" tamamen savunulabilir ve daha ucuzdur (bir satırlık bedel).
- Dondurma kuralı değer taşır çünkü sonuç iyi görünmeyince eşik oynanmaz. Bu rapor (V2A_REPORT) eşiği değiştirmeyerek doğru davrandı; aynı çizgi korunmalı. Tarihli kapı revizyonu **ileriye dönük** (D/C turu ve sonrası için) yapılabilir ama V2-a satırlarını GEÇTİ'ye çevirmez.
- Kanıt eksikleri: "diyafram merkezi" çıkarımı doğrudan doğrulanmamış. Merkez koordinatı (6; 5; z) ve bağlantısızlık güçlü ipucu, ama ETABS'in otomatik diyafram noktasını başka bir nesneden (ör. ek kat düğümü, "Mass" noktası) ayırt eden bir ölçüm yok. Ucuz doğrulama: diyaframsız model kurup analiz sonrası nokta sayısını okumak (27 beklenir), veya nokta adlarına/nesne türüne bakmak. Bu yapılırsa açıklama ETABS-DOĞRUDAN olur.
- Ö1 emsali: Ö1'de `SetDiaphragm ret=1` kök nedeni (D1 zaten var) davranışsal olarak belgelendi ve zararsız bulundu; ama bu **ayrı bir olgu** (hata kodu), nokta sayısı kapısıyla ilgili bir emsal değil. Ö1 V3'te nokta sayısı kapısı bulamadım. Emsal olarak "belgelenmiş davranışsal inceleme + eşik oynatmama" çizgisi uyar.

**Önerilen kayıt:** (a) V1-GEO = KALDI (dondurulan kapıya göre), tablo satırı değişmez. (b) Aynı satırın yanına "post-hoc açıklama, 2026-11-22" notu: analiz öncesi 27, sonrası 29, fazlalık = kat sayısı kadar bağlantısız nokta, merkezde; yöntem çıkarım. (c) Ayrı açıklayıcı alt kapı V1-GEO-b (FEM düğümleri 27/27 eşleşti; fazlalık düğümler çerçevesiz) "post-hoc" etiketli. (d) Diyaframsız kontrol yapılırsa sonuç eklenir. (e) İleride yeni kapı: "analiz öncesi sayı = FEM sayısı ve analiz sonrası fazlalık bağlantısız ve kat sayısı kadar", tarihli, yeni kimlikle.

## 2. V2-a yeterliliği
- 112 kapı hücresinin geçmesi, kimlik testi olarak ikna edici (statik, modal, uç ve ara istasyon kuvvetleri, 4 tasarım x G/W). Rapor aşırı iddia etmiyor ("bağımsız doğrulama denmez").
- **Çözülmesi gereken:** FE4/FE4st eşik marjı %10-20; W modelde G'den sistematik yüksek (0,07-0,09 vs 0,04-0,06); `ort`ta çok düşük. Kök nedeni "bilinmiyor" diye bırakmak sorun değil, ama D/C turunda aynı kaynak kolon/kiriş kuvvetlerine girdiğinde çözüm oranlarının marjını yer. Öneri: farkın hangi bileşen/desen/elemanda doğduğunu (örn. QP0_2 ve QP3_2: panel desenleri, kare kolonlu tasarımlar) bir tabloda kayda geçirin; gerekirse hata kaynağı (ETABS çıktı yuvarlama basamağı, dönme vs yük sayısı, trapez integrasyon) için tek bir deney.
- Normalizasyon (aynı desende en büyük değere oran) D/C-kritik küçük bileşenleri maskeleyebilir; bileşen bazlı mutlak fark ek olarak verilmeli.
- Modal: yalnız yanal kütle, 6 mod, P-Δ yok. Rüzgârlı tasarım için yeterli; ama ETABS δs ile eşleme ayrı.

## 3. D/C turu öncesi eksikler
1. Tasarım tercihleri: SDC = 4, Sds = 0,5 varsayılanları ve ACI Bölüm 18 etkisi; Ö3 depremsiz olduğundan ETABS'in özel detay (SCWB, Mpr kesmesi, boyut sınırları) uygulamayacağı şekilde açıkça atanmalı ve etkisi ETABS-DOĞRUDAN okunmalı. Aksi halde CD1-CD3 farkı FEM kodundan mı ETABS tercihinden mi belirsiz kalır.
2. "Framing type = 1" yorumu; sway/non-sway; K, Cm, lu ve P-Δ'lı rüzgâr; δs eşlemesi (FEM `swayrule`).
3. 29 kombinasyon (Denk. 1-4, panel desenleri, ±W) ETABS'te kurulmalı; zarf kıyası.
4. D/C ve As kapı eşikleri (CD1-CD3, B1-B2) koşudan **önce** dondurulmalı; "kural dondurma tarihi" kaydı.
5. Karşılıksız bileşenler (g10 iki sıralı d, kiriş eksenel çekme AF) için etiket ve makalede sınırlama.
6. Aynı modelleme kabulleri (rijit uç yok, J = 1,0, çatlamış değiştirici) iki tarafta: makalede ETABS "bağımsız doğrulama" değil "kimlik/uygulama" doğrulaması olarak anılmalı.
7. Hiçbir sayı makale bulgusu değil; pilot/kampanya hâlâ başlamadı, ön kayıtla uyumlu.

## 4. Sonuç
V2-a: KABUL (kimlik testi). V1-GEO: eşik/tanım oynatılmaz, KALDI + tarihli "açıklandı" notu; ek ETABS-doğrudan kontrol önerilir. D/C turu yukarıdaki kapı donmasıyla başlayabilir (IA onayı).
