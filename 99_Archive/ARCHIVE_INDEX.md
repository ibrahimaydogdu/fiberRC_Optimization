# 99_Archive: arşiv dizini (2026-12-14, Claude Code, IA talimatı)

Silinen dosya yok. Dosyalar özgün göreli yollarıyla buraya taşındı; geri almak için `99_Archive/` ön ekini kaldırıp aynı yola taşıyın.

| Özgün yol | Neden arşivde |
|---|---|
| `Prompt_Chat.txt` | Gönderim için gerekmez |
| `__pycache__/`, `05_Drafts/Paper1/__pycache__/` | Derleme artığı |
| `05_Drafts/Paper1/04_Discussion_EN_draft.md`, `_TR_draft.md` | `04_Discussion_*.md` ile değiştirildi |
| `05_Drafts/Paper1/02_Methods_EN_antiai_yazar_sorulari.md`, `kullanici.md` | Tamamlanmış anti-AI turunun ara notları (sonuç `ANTIAI_DENETIM_RAPORU.md`, `DUZELTME_KAYDI.md`) |
| `00_System/GEMINI_TASK_*.md` (3 dosya) | Tamamlanmış Gemini görevleri |
| `03_Code_Execution/etabs_v3_work`, `etabs_v3_work2`, `etabs_v3_work3` | ETABS V3 ham çalışma dizinleri (git'e girmemiş; özetler `04_Results/ex3/v3*` altında) |

Yeniden üretim, veri erişilebilirliği ve denetim için gereken her şey yerinde kaldı: `03_Code_Execution` (kaynak, ikili, betikler, spesifikasyon), `04_Results`, `06_Review_Audit`, `01_Literature`, `Evidence`, `Papers`, `Sources`.

## Ek taşıma (2026-12-17, Claude Code, IA talimatı)
Silinen dosya yok; özgün göreli yollarla taşındı.

| Özgün yol | Neden arşivde |
|---|---|
| `05_Drafts/Paper1/02_Methods_EN.docx`, `02_Methods_TR.docx` | Eski bölüm docx; `MANUSCRIPT_*.docx` ile değiştirildi |
| `05_Drafts/Paper1/02_Methods_REFS.md` | Methods atıf ara notu; `REFERENCES_ALL.md` kullanılır |
| `05_Drafts/Paper1/_stats_para_EN.md`, `_TR.md` | İstatistik paragrafı ara taslağı (metne işlendi) |
| `05_Drafts/Paper1/ANTIAI_DENETIM_RAPORU_2026-12-01.md` | Methods turu raporu |
| `05_Drafts/Paper1/ANTIAI_DENETIM_RAPORU_2026-12-17.md` | Claude'un yanlışlıkla yaptığı anti-AI taraması; IA anti-AI işini Claude dışında yürütür, rapor kullanılmaz |
| `05_Drafts/SEDA_PAKET.rar` | 14 Aralık paketi; güncel dosyalar `05_Drafts/SEDA_PAKET/` klasöründe |
| `01_Literature/S2_FULLTEXT/_*.txt` (4 dosya) | PDF'ten ham metin çıkarımı (alt ajan ara dosyası); özetler `GRUP*.md` |
| `06_Review_Audit/EXTERNAL_REVIEW_BRIEF_meskenas.md`, `EXTERNAL_REVIEW_PROMPTS_round2.md` | Tamamlanmış dış hakem istemleri (raporlar ve `_MERGED` dosyaları yerinde) |

## Paper1 sadeleştirme (2026-12-17, Claude Code, IA talimatı)
`05_Drafts/Paper1/` içinde yalnız İngilizce tam metin kaldı: `MANUSCRIPT_EN.md/.docx`, `SUPPLEMENTARY_EN.md/.docx` ve `figures/` (yalnız `*_EN.png`; md bu yolları kullanır). Geri kalan her şey `99_Archive/05_Drafts/Paper1/` altına özgün adlarıyla taşındı: bölüm dosyaları (00-07, EN ve TR), `MANUSCRIPT_TR`/`SUPPLEMENTARY_TR`, `REFERENCES_ALL.md`, `REFERENCES_WORKNOTES.md`, `DUZELTME_KAYDI.md`, `OPEN_ITEMS_REPORT.md`, `assemble.py`, tam `figures/` (SVG, TR, taslak şekiller). Türkçe sürüm IA tarafından en son çeviriyle hazırlanacaktır.
Yeniden derleme gerekirse: bu dosyaları `05_Drafts/Paper1/` içine geri taşıyın (assemble.py yola göreli çalışır) ve `python -I -X utf8 05_Drafts/Paper1/assemble.py all` çalıştırın. Bundan sonraki düzeltmeler doğrudan `MANUSCRIPT_EN.md` üzerinde yapılır ve docx buna göre yeniden üretilmelidir (md2docx).

