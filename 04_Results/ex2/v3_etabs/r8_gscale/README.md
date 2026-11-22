# R8 gravite ölçek testi (ETABS) — uyarılar
- `s<k>/` her klasör: tüm gravite kombinasyon katsayıları k ile çarpılmış ETABS koşusu (P ve F0). Araç: `03_Code_Execution/ex2_work/EtabsEx2_V3/bin/Release_p4` (`--patterns --gscale=k`); ETABS 22.6.0.
- Yalnız `ETABS_*` sütunları ölçeğe duyarlıdır. `program_*`, `prog626_*`, `ratio_prog_ETABS`, `ETABS626_*_implied` sütunları ölçeksiz programdan gelir veya çıkarılmamıştır (0,0000); bu klasörde karşılaştırma için kullanılmaz.
- Yorum sınırı: `03_Code_Execution/EX2_VALIDATION_REPORT.md` §10 ve §10.1. Yalnız ek materyal.
