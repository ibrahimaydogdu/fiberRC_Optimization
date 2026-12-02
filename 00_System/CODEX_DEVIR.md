# CODEX_DEVIR.md: Claude Code → Codex görev devri (2026-12-02)

IA (Prof. Dr. İbrahim Aydoğdu) 2026-12-02: "Etabs görüntüsü elzem değil. Bu arada kotan dolmak üzere, göreve Codex devam etsin." Bu belge Codex'in kaldığı yerden devam etmesi içindir. Önce `AGENTS.md`, `MEMORY.md`, `00_System/HANDOFF.md` (özellikle girişler (141)–(170)) ve `00_System/TASKS.md` oku. Tek yazar kuralı: Claude bu belgeyi yazdıktan sonra çalışmayı bırakır; Codex yazarken Claude/Gemini aynı dosyada çalışmasın. Git: commit/push yalnız IA (Gemini ile); Codex da commit etmez, dosyaları HANDOFF'ta listeler.

## 1. Proje özeti
Çelik lifli betonarme (SFRC) kirişli çerçevelerin maliyet optimizasyonu (kendi 3B FE çözücüsü + ETABS-OAPI ile YENİDEN ANALİZ; ETABS döngü içinde değil), ACI 318-14 + fib MC2010, ABC/BBO/TSA (TR: YAKO/BTO/ATO). Hedef dergi *Structures*, makale İngilizce, Türkçe sürüm paralel. Yazarlar: İbrahim Aydoğdu (IA, danışman), Seda Turan (ST), Engin Emsen (EE). Makalede örnek numaraları: 2B 21 elemanlı = Örnek 1, 3B 42 elemanlı = Örnek 2, 3B 116 elemanlı = Örnek 3 (proje kodları: Ö2, Ö3, Ö1; eşleştirme Ek Tablo S0).

## 2. Makale taslağı durumu (`05_Drafts/Paper1/`)
Kaynak dosyalar (EN/TR birebir): `00_Title_Abstract`, `01_Introduction`, `02_Methods`, `03_Results` (İSKELET, bulgu yok), `04_Discussion`, `05_Conclusions`, `06_DataAvailability`, `07_Declarations`, `05_Supplementary`, `REFERENCES_ALL.md`, `REFERENCES_WORKNOTES.md`, `figures/` (Şekil 1–5 şematik matplotlib, 6–7 boş şablon; betikler `figures/_src/`), `DUZELTME_KAYDI.md` (21 madde). Derleme: `python -I -X utf8 05_Drafts/Paper1/assemble.py all` → `MANUSCRIPT_EN/TR.md/.docx`, `SUPPLEMENTARY_*`. Hakem turu raporları: `06_Review_Audit/REVIEW_LOG/Review_Round_Paper1_taslak_ic.md` (REVİZYON TALEBİ) ve `_dis.md` (BÜYÜK REVİZYON).

## 3. IA'nın verdiği ve uygulanmış kararlar (özet; ayrıntı HANDOFF 156–169)
- ETABS başlıkta "model kurma ve yeniden analiz"; Phan & Phan (2026) tam metin okundu: ETABS-OAPI ile optimizasyon bağlantısı yerleşik; fark = lifin ayrık tasarım değişkeni + fib MC2010.
- Ö3 (makalede Örnek 2, 3B 42) kampanyası varsayılan koşulmaz; FEM-only pilot WP-8 paralel; bitiş tarihi **2026-12-15** (pilot + GATES_V5 dondurma tamam değilse Örnek 2 optimizasyon iddiası makaleden çıkar; metin koşullu).
- Lif fR verisi = üretici karakteristik değerleri; GİZLİ. fR değeri, aralık, tablo, türetilmiş sütun, firma/marka adı, 4D/5D hiçbir yayın dosyasında yok ("fibre type 1/2"). Paylaşılamaz; "editör/hakeme sağlanır" vaadi yok.
- Kod paylaşılabilir; veri setleri paylaşılamaz; koşu CSV'leri yalnız hakemler için, genel yayından önce silinir (reviewer_only/, .gitignore'da varsayılan hariç).
- Ana seri Ö1(=Örnek 3): A ve C kolları; PD-box (ABC kolu) kontrol; R ablasyon. BTO/ATO tüm-boyut ana seri; tek-boyut ek materyalde post-hoc.
- Lif fiyatı: ÇŞİDB 2026, 90 TL/kg (tedarikçi yanıtı gelmedi); 0 TL/kg ve başa-baş duyarlılığı yalnız ek materyal.
- Ö1 SCWB/B3: yeniden koşu YOK; KALDI olarak raporlanır, ×1,04 duyarlılık ek materyalde; PCR-30 askıda.
- S2: Conforti (2013) "kısmen karşılanan" tek veri seti, tek veri kümesiyle uyumlu (kısmi karşılaştırma); "S2 kapandı/model doğrulandı" yasak; Pająk yanıtsız (karar günü 2026-12-08; yalnız Tab.7 oranı ek materyalde); Buttignol ikinci veri seti değil; fR×0,8/0,6 post-hoc ek.
- CRediT/YZ beyanı (Claude Code + Gemini/Antigravity; Codex eklenecek ✱), yazar sırası IA, ST, EE; sorumlu yazar IA. Başlık kısaltıldı.
- ETABS ekran görüntüsü şekilleri ELZEM DEĞİL (IA): `00_System/GEMINI_TASK_FIGURES.md` isteğe bağlı, şimdilik yapılmayacak.
- ST'ye Mergos düzeltmesini IA bildirdi; görev kapandı.

## 4. Çalışan/yarım kalan arka plan işleri (Claude'un son durumu)
Claude oturumu kapanınca bu alt ajanlar sonuç yazmadan kalmış olabilir; durumlarını dosya sisteminde kontrol et:
1. **Yayın deposu klasörü** (dış): `F:\My Drive\MyProjects\Makale Çalışmaları\2027\fiberRC_Optimization_Publish\` (yoksa proje içi `07_Publish\fiberRC_Optimization_Publish\`). Beklenen: `src/` (REDACT edilmiş kaynak; DLL/exe/bin/obj YOK; fR/4D/5D/marka kalıntısı 0), `data/public/`, `reviewer_only/` (.gitignore'da hariç), README, LICENSE yer tutucu, PUSH_CHECKLIST, PROVENANCE, PUBLISH_SCAN_REPORT.md. Yarım ise brief: Claude'un görev metni HANDOFF (167)'de özetli; lifsiz derleme+100 FE koşusu denenecek. Push IA/Gemini.
2. **Ö3 pilot WP-8 (TAMAMLANDI, teknik pilot, betimsel, bulgu değil):** `04_Results/ex3/pilot_wp8/PILOT_STATUS.md` (§2 önkoşullar, §6 engeller, §9 sonuçlar; REPORT.md yazılamadı). FEM-only, 98 koşu, 26 000 FE, FE hatası 0, 98/98 uygun tasarım; rüzgâr yalnız kolon için bağlayıcı; kiriş genişliği alt sınırda; lifli 9 koşunun 5'inde bazı gruplarda doz 0; kampanya tahmini 1,8 M FE ≈ 33 saat (dop 4). Önkoşullar SAĞLANMAMIŞ: donmuş kampanya DLL'i (T0 0379101b… ön kayıtlı; T3 0828f28f… TASLAK, onaysız), T3↔T0 ≥3 tohum regresyonu, K1–K7 IA yazılı kararı, GATES_V5 dondurma (SHA + Gemini commit hash), N2, ≥3 gerçek optimum. Kural ihlali notu: pilot `--dop 4` (4 çekirdekli makinede çekirdeklerin %100'ü); sonraki koşularda `--dop 2`. Çizelge önerisi (karar günü 12-15): 12-02–03 K1–K7 + T3 kararı (IA); 12-03–04 Gemini commit; 12-04–05 ön kayıt v0.3 + regresyon + eksenel çekme günlük PCR'ı; 12-05–06 resmî WP-8 (`--dop 2`, ~10 dk); 12-06–08 GATES_V5 dondurma + N2 aday; 12-08–11 N2 ETABS; 12-11 ara karar; 12-12 kampanya en geç başlar (≥33 saat); 12-15 karar günü. Önkoşul tamamlanması eşiktir, Ö3 sonucunun hazır olması değil. FEM-only, ETABS yok, donmuş ikililer dokunulmaz.
3. Hiçbir alt ajan git'e yazmadı.

## 5. Açık kararlar (IA'dan; Codex karar vermez, sorar)
Koşu CSV'lerinin hakem klasörüne konup konmayacağı (lifli CSV'ler fR'ye bağlı → Claude önerisi: yalnız lifsiz CSV hakem klasörüne, lifli talep üzerine); depo adı/lisans/zamanlama (MIT önerisi; fR içeren `FibreTable` kaynağı redact); finansman, teşekkür, YZ araç sürümleri, çıkar çatışması olgularının teyidi; Özet son hali (sonuçlar sonrası); Pająk (2026-12-08); Örnek 2 kampanya kararı (2026-12-15); Ö3 sonuçları için GATES_V5 dondurma (Gemini commit hash'i + IA K1–K7).

## 6. Sıradaki işler (öncelik sırasıyla)
1. Yukarıdaki arka plan işlerinin çıktılarını doğrula; eksikse tamamla (gizlilik taraması zorunlu).
2. Hakem turu bulgularından kalan: donatı türetme kuralının pseudo-kodu (Ek Materyal), kronoloji (Tablo 18) tarihlerinin HANDOFF/PREDESIGN_PROTOCOL ile teyidi, ÇŞİDB resmî atıf, SedaDoktora2 "under review" kaynakça girişi (bu proje dışı makale; atıf bilgisi IA'dan), `Maliyet_Metraj.xlsx` (formüllü maliyet Excel'i; AGENTS kural 2; bulgular için zorunlu), 7/180 lif sayısı metne yalnız kapılardan sonra.
3. Bulgular bölümü: yalnız V3 ETABS, S2, Critic ve IA onayı sonrası yazılır; Tablo 7–17 ve Şekil 6–7 veri hazır olunca; best-known referansı (post-hoc etiketli), Mann–Whitney U + Holm.
4. Tüm yeni sonuçlar `05_Drafts/SUPPLEMENTARY_INDEX.md`'ye işlenir.
5. Oturum sonu: HANDOFF ve PROJECT_STATE güncellenir.

## 7. Yasak iddialar (kümülatif; ihlal = durdur)
"lif pahalı/ekonomik değil", "optimum", "MaxFE yeterli", algoritma üstünlüğü, "benchmark", "ETABS lifli kirişi doğruladı", "ACI uyumlu/tam ACI uyumu", "tüm optimumlar ETABS'te doğrulandı", "program ETABS ile doğrulandı", "model doğrulandı", "S2 kapandı", "kurallar donduruldu", "kampanya etkilenmedi", "tasarruf %X", "B3/SCWB çözüldü", "fibrex0 etkisiz", "ön kayıtlı" (GATES_FROZEN/V4/V5 için), "pre-registered" S2 Conforti dışında. SYSTEM_RULES kara liste geçerli. Gizlilik: firma/marka adı, e-posta, kişisel yollar dış servislere ve yayın dosyalarına girmez; kullanıcı e-postası özeldir.

## 8. Teknik notlar
- Dondurulmuş ikililer: `phase3_bin` (FemRcModel c1a95951…, FemCore 8da9dfd2…, RcCore 14f84b75…), `phase2_bin` a2b418c2…; kapı dosyaları (GATES_FROZEN, GATES_V3/V4) append-only; program/DLL/katalog/fiyat değişikliği yalnız PCR + IA onayı.
- ETABS tek örnek; uzun koşular için IDE/makine açık kalmalı (nohup işleri IDE kapanınca ölür).
- Google Drive üzerinde `find` yavaş (>2 dk); Glob/Grep kullan veya hedefli dizin.
- Windows Python için `/tmp` yolu çalışmaz; betikleri scratchpad veya proje altına yaz.
- Alt ajan raporları KANIT değildir; sayıları dosya/koda karşı örnekle doğrula.
