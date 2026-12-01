# GEMINI_TASK_FIGURES.md: ETABS ekran görüntüsü gerektiren isteğe bağlı şekil (2026-12-02)

Kullanıcı tek komut verir: **"FIG-ETABS"**. Önce `GEMINI.md` commit adımlarını uygula (bekleyen Claude dosyaları: `05_Drafts/Paper1/figures/` altındaki Fig01-Fig07 PNG/SVG, `_src/*.py`, `CAPTIONS_*.md`, `PENDING_RESULTS_FIGS.md`, bu dosya).

## Durum
Makale şekilleri 1-7 matplotlib ile şematik üretildi; ETABS ekran görüntüsü gerekmez. Bu görev yalnız **isteğe bağlı** bir ek-materyal şekli içindir: Örnek 3'ün (3B, 116 elemanlı) IA tarafından seçilen **final tasarımının** ETABS 3B modeli ("Fig S-ETABS"). Kapı: IA'nın raporlanacak tasarımı seçmesi (seçim kuralı Ek Materyal'de) ve V3 ETABS yeniden analizi. Bu kapı açılmadan görev başlatılmaz.

## Girdi (yalnız okuma; modeli değiştirme, yeniden analiz çalıştırma, kaydetme)
- Model dosyası: **[DOLDURULACAK]** seçilen tasarım için ETABS V3 koşusunun `.EDB` dosyası (Örnek 3 = proje kodu Ö1; üretici program `03_Code_Execution/program_work/EtabsEx1_V3fix/`, çıktı klasörü `04_Results/ex1_v3/`). Kontrol (2026-12-02): bu klasörde `.EDB` yok; dosya yoksa görev **ERİŞİLEMEDİ** olarak raporlanır, model uydurulmaz.
- ETABS v22 (2022); yalnız okuma amaçlı açılış, "Save" yok.

## Görünüm ve katmanlar
1. 3B izometrik görünüm, çatı seviyesi dahil tüm çerçeve; **aks/grid çizgileri KAPALI** (View > Show Grid Lines kaldır); eksen simgesi küçük veya kapalı.
2. Yalnız taşıyıcı çerçeve: kolon ve kirişler; döşeme/membran, yük okları, etiketler, atama simgeleri (end offsets, releases) görünmesin. Ankastre mesnetler görünür kalsın.
3. Renklendirme: ETABS "Section" renklendirmesiyle 10 tasarım grubu ayırt edilsin (kolon: köşe/kenar/iç × 1-2 ve 3-4. katlar; kiriş: x/y × 1-2 ve 3-4. katlar); renkler gri tonlamada ayırt edilebilir olmalı. Olmuyorsa tek renk kullanılır; gruplar Fig05'te gösterilmiştir.
4. Arka plan beyaz; gölge/ışıklandırma kapalı.

## Çıktı
- `05_Drafts/Paper1/figures/FigS_etabs_example3_final.png` (yalnız PNG), **en az 2400 px genişlik** (190 mm'de ≈ 300 dpi), kırpılmış; yanında `FigS_etabs_example3_final.txt`: model dosya adı, SHA-256, bayt, ETABS sürümü, görünüm ayarları, tarih.
- Görüntüde ve dosya adlarında firma/marka adı, lif tipi adı, fR değeri yok (gizlilik: genel "fibre type 1/2").
- Şekle metin etiketi eklenmez (etiketleri Claude ekler); 90/190 mm'ye küçültülünce eleman çizgileri ayırt edilebilir olmalı.

## Yapılmayacaklar
Program/DLL değiştirme, modeli yeniden analiz etme veya kaydetme, `Sources/` dosyalarına yazma. Sonuç ve durum etiketi (`TAMAMLANDI / ERİŞİLEMEDİ`) `00_System/HANDOFF.md`'ye yazılır.
