# Diğer ajan için devir notu (Paper1, Anti-AI + yapı turu, 2026-12-17)

Hazırlayan: Claude (AntiAI projesi). Hedef: SedaDoktora3 projesinde çalışan ajan (Gemini/Antigravity). Bu not git'e yazılmaz; git işlemleri projenin kuralına göre yalnız sizdedir.

## 1. Ne yapıldı
Girdiler `05_Drafts/Paper1/` içinde ve **değiştirilmedi**. Tüm çıktılar `06_Review_Audit/ANTIAI_2026-12-17/` altındadır:

| Dosya | İçerik |
|---|---|
| `MANUSCRIPT_EN_antiai.md` | Nihai ana metin: 21 yazım düzeltmesi + bölüm yeniden yapılandırma + süreç notlarının çıkarılması |
| `MANUSCRIPT_EN_antiai_RESTRUCTURED.docx` | Nihai md'den üretilmiş Word (md2docx.py; etiketler "Table/Figure") |
| `SUPPLEMENTARY_EN_antiai.md` / `.docx` | Süreç içeriği çıkarılmış Supplementary, bölümler yeniden numaralandı |
| `AUTHOR_NOTES_Paper1.md` | Çıkarılan tüm süreç/yazar notları, birebir. Metindeki [A#] işareti buradaki aynı numaralı kayda gider |
| `MANUSCRIPT_EN_antiai_HIGHLIGHTED.docx`, `_CLEAN.docx` | Yalnız 1. tur (21 düzeltme), orijinal docx üzerinde; yapı değişikliği YOK |
| `ANTIAI_DEGISIKLIK_RAPORU.md` | Türkçe rapor: önce→sonra, korunanlar, Codex denetimi (§9), süreç notları turu (§10) |
| `edits.json`, `*_r1_before_restructure.md`, `*_r2_before_notes_extract.md` | Geri dönüş ve denetim kayıtları |

## 2. Yeni kural (kullanıcı kararı, 2026-12-17): süreç notları makalede olmaz
Makale ve Supplementary yalnız bilimsel içerik taşır. Şunlar metinde **bulunmaz**: karar kronolojisi/tablosu ("şu karar şu tarihte"), `IA decision`, `Gates: Critic, IA`, `Source: 04_Results/...` dosya yolları, `[RESULT PENDING …]`, `✱` açık-karar notları, ajan–kullanıcı yazışması niteliğindeki cümleler. Bunlar ayrı bir notlar dosyasına taşınır; metinde yalnız küçük `[A#]` işareti kalır. Yazarın yapacağı iş o dosyada listelenir.
**Önerim:** projenin `AGENTS.md`/`CLAUDE.md` dosyasına bu kuralı siz ekleyin (ben proje kural dosyalarına yazmadım). Kaynak taslakta (`MANUSCRIPT_EN.md`) bu notlar hâlâ metin içinde; yeni bölüm yazarken `[A#]` + `AUTHOR_NOTES` düzenini kullanın.

## 3. Yapısal değişiklikler (eski → yeni)
- Eski 3.1 istatistik paragrafı → yeni **2.3.5 Statistical treatment**; eski 3.1 kalanı → **3.1 Reading the results**. Sonradan (kullanıcı onayıyla): "best-known reference" tanımı §3.1'den **§2.3.5**'in sonuna; PD-box kapsama testi protokolü (en iyi 10/30, 360 koşu, eşik ≥ 9/10, ön kayıt tarihleri, leave-one-out açıklaması) §3.4.1'den **§2.3.3**'e taşındı. §3.4.1'de yalnız sonuç (0/10, 0/30), eşiğe atıf ve leave-one-out bulgusu kaldı.
- Eski 4.1 gövdesi → **3.6** sonuna; eski 4.2 → **3.7**.
- Eski 4.3 (Tablo 18, karar kronolojisi) ve eski 4.1 başlığı → **makaleden çıkarıldı**, `AUTHOR_NOTES` §2'de.
- Eski Section 5 sınırlılıklar → yeni **4. Discussion** (alt başlıksız; atıflar "Section 4"). Conclusions'ta sınırlılık tekrarı yok.
- Supplementary: öğe listesi (S-1…S-20), proje kodları bölümü (S2, Tablo S0) ve karar kronolojisi (S4, Tablo S2) çıkarıldı. Yeni sıra: S1 ETABS, S2 pre-design, S3 ek yükler (Tablo S2), S4 literatür, S5 Conforti, S6 sözde-kod (Algorithm S6-1), S7 Meskenas (Tablo S7-1). Ana metin atıfları güncellendi.

## 4. Sizden beklenenler / dikkat
1. **`AUTHOR_NOTES` içindeki yazar işleri** (sonuç tabloları, ✱ kararları, kaynak kodu adresi, fon, teşekkür, AI beyanı model sürümleri) projedeki gerçek durumla eşleştirilmeli; benim erişimim yalnız dosyalarla sınırlıydı.
2. **Post hoc bildirimleri:** Karar kronolojisi çıkarıldığı için şu iki olgu makalede yalnız notlarda duruyor: lifli ön tasarımın (fibre-scenario pre-design) ilk aşama sonuçları görüldükten sonra eklenmesi; Örnek 1 sapma kısıtının önceki kampanya ve harici değerlendirme sonrası bağlayıcı yapılması. Yazarlar isterse Yöntem'de tarafsız tek cümleyle yazılabilir. Metinde kalanlar: "best-known reference (label: post hoc)", tek boyutlu hareket varyantı ve ETABS seçim kuralının sonradan tanımlandığı.
3. **Çelişki (düzeltilmedi):** eski Supplementary S3 ön tasarımın "birinci aşama" sonuçları sonrasında getirildiğini söylüyordu; Tablo 18 (şimdi notlarda) "ikinci aşama" diyordu. Hangisinin doğru olduğunu projenin kayıtlarından siz doğrulayın.
4. **Word üretimi:** `md2docx.py` içindeki Lua süzgeci başlık etiketlerini sabit "Tablo/Figür" yazar. Çıktıda etiket metni sonradan "Table/Figure" yapıldı. Süzgeçte etiketin parametre olması iyi olur.
5. Kalan açık gözlemler: Discussion'da bulguların literatürle yorumlanan alt bölümü yok; 55–89 sözcüklük birkaç uzun cümle; protokol tarihleri (2026-11-02/03) §2.3.3'te bırakıldı (ön kayıt kanıtı sayıldı).
6. Orijinal `05_Drafts/Paper1` dosyalarını bu çıktılarla **otomatik değiştirmeyin**; kullanıcı onayı gerekir.

## 5. İkinci Codex denetimi sonrası (2026-12-18)
- Ana metinde işaretler A1–A44, Supplementary'de A45 (S1, Örnek 2 kapı planı durumu).
- Supplementary'den ayrıca dosya yolları, kaynak-kod dosya adları, 'item S-20' atfı, 'author decision' ve yanıtlanmamış yazar sorgusu ifadeleri çıkarıldı; `AUTHOR_NOTES` §4'te.
- **Açık yazar işi:** ana metin Supplementary'de olmayan içeriğe yönlendiriyor: fiyat duyarlılığı/sıfır ve başa baş fiyat, tek boyutlu BBO/TSA varyantı, R kolu ablasyonu, ETABS seçim kuralının içeriği. Ya yazılmalı ya yönlendirme kaldırılmalı. Fig06/Fig07 görselleri `RESULT PENDING` filigranı taşıyan şablon; gerçek şekillerle değiştirilmeli.
- P2/ACT1/Z1/L0 tasarım kimlikleri ve V3-B3/V3-SCWB/V3-B2(i) kodları ana metinde tanımsız; Tablo S1 etiketleriyle hizalanmalı.
