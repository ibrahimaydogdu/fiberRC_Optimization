# IA onayı / kararı bekleyen maddeler (2026-12-06, Claude Code derlemesi)

Kaynaklar: CLOSURE_CHECKLIST.md, HANDOFF (205)–(217), önceki oturum kayıtları. Bu liste yeni karar değildir; durum kayıtlarının derlemesidir. Güncel durum kayıtlarla çelişirse kayıt geçerlidir.

## 1. Bu oturumda doğan, onayını bekleyen
| # | Konu | Ne isteniyor | Not |
|---|---|---|---|
| 1 | V3 hold-out sonucu (10/10 koşu, kapı tablosu, CD2/CD2b) | Makaleye girişe onay (ek materyal / ana metin) | Critic: KOŞULLU ONAY. Yasak: "optimum ETABS ile doğrulandı", "kolon D/C eşleşti", "CD3 4/5 geçti", "CD2 çözüldü", "kesme/burulma kapısı geçti". Ayrıntı HANDOFF (206),(209),(210) |
| 2 | Duyarlılık (fiyat × fR; sens + sens2, 100 koşu) | Ek materyal olarak girişe onay | Critic: KOŞULLU ONAY (Review_sens_critic, Review_sens2_critic). Post-hoc, n=10; Holm ailesi etiketli (2/10) |
| 3 | fp yeniden maliyet (30 tasarım; maks p* = 47,64 TL/kg) | Ek materyal olarak girişe onay | Critic: KOŞULLU ONAY (Review_fp_recost_critic). p* aramanın eşik fiyatı değildir |
| 4 | Ö3 sonuç turu (iç Critic + dış hakem) | Turun başlatılması (CLOSURE A8) | Konular: lif = 0 aynı 12 değişkende lifsizle aynı; ortak yakınsama ≠ optimum; ERROR olay notu; Ex3AsDump |
| 5 | Yeni koşu önerileri | KARAR VERİLDİ: 40–60 TL/kg ek koşu (b) gerekmiyor; (a) yeniden maliyet yapıldı | Kayıt: HANDOFF (216),(217) |

## 2. Daha önceden açık, IA kararı bekleyen
| Kod | Konu | Karar gereken |
|---|---|---|
| A7 | V3 hold-out ölçütü | BTO/ATO 30/30 aynı tasarıma indi; "≥ 3 gerçek optimum" ölçütü nasıl karşılanacak (CLOSURE A7 seçenekleri). V3 koşuldu; ölçüt yorumunun kaydı IA onayına bağlı |
| C5 | Ö1 BTO/ATO ana seri | "ATO tek boyutta kalsın" notu hakemlerce sonuca bağlı seçim sayıldı; Ö1 için ana seri kararı yazılı olmalı |
| D4 | ACI/TS 500 kontrol hesabı (Ö1 final optimum), ±%20 ölü yük, ACI rüzgâr varyantı | Yapılacak mı? Yapılırsa Yöntem güncellenir |
| E6 | Yazar kararları | Başlık, yazar sırası, çıkar çatışması, YZ beyanı, finansman, teşekkür |
| E7 | Veri erişimi | Depo adresi, lisans, CSV paylaşımı (sahte URL yazılmadı) |
| E8 | Çatı yükü kaynağı (Ö1) | "Varsayılmıştır" biçimi mi, kaynak mı |
| D1 | S2 (SFRC deney kıyası) | Karar günü 2026-12-08, kapanış 2026-12-15; kapanmazsa sınırlama cümlesi (S2_SEARCH_REPORT §5) |
| D2 / A9 / B3 | Maliyet_Metraj.xlsx (V5): formüllü, IA kontrolü | AGENTS kural 2: Excel IA'nın kontrolüne sunulur (Ö3, Ö2, Ö1 satırları) |
| D3 | Tüm sonuçlar için iç + dış hakem, sonra IA onayı | AGENTS kural 10: Critic onayı tek başına yetmez |
| Ö2 | Ana metin konumlandırma | IA kararı kayıtlı (HANDOFF/MEMORY 3l: lifsiz P + 90 TL/kg ana; 0 TL/kg ve F0 yalnız ek materyal). Yeni karar gerekmiyor |

## 3. Süreç notları (karar değil, bilgi)
- Git: yalnız Gemini commit eder. Commit bekleyenler: ex3_sens2_stats.py, ex3_fp_recost.py, sens2/ (out + logs), analysis/sens2_stats.md, analysis/fp_recost_fr2.md, Review_sens2_critic.md, Review_fp_recost_critic.md, SUPPLEMENTARY_INDEX, HANDOFF (211)–(217), bu dosya.
- Hiçbir sonuç, Critic + IA onayı olmadan bulgular bölümüne girmez (AGENTS kural 10).
- Açık teknik işler (karar değil): `.Y_` stderr kök nedeni, `SetDiaphragm D1` ETABS ERROR etkisi, V3'te bulunmayan kapılar (REG/UNIT/CD-KAP/MAX/DESEN/T-AT/T-DUY) için kanıt veya sınırlama cümlesi, V3-2 seçiminin kampanya CSV'sinden doğrulanamaması, sens_stats.md'ye Critic K2–K4 notlarının işlenmesi.
