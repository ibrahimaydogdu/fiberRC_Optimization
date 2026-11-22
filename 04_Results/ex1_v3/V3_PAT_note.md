# V3-PAT ön adım: gravite birleşimi mi deprem birleşimi mi belirleyici? (2026-11-22; ETABS çıktısından sayım, yeni ETABS koşusu yok)
Etiket: **ETABS-DOĞRUDAN (tek desen, tam yüklü)**; desenli yük ETABS'te veya programda modellenmedi. Kaynak: `followup_etabs/{P_rep,P2_A,ACT1_A}/console_all.txt` BEAMROW satırları (68 kiriş; birleşimler U1, E411_X+0.3Y, E412_X+0.3Y, E411_0.3X+Y, E412_0.3X+Y). Yöntem: kiriş başına U1'in ETABS gerekli üst As (`TopReqE`), alt As (`BotReqE`) ve Av/s (`VareaE`) değerini, dört deprem birleşimi içindeki en büyüğüyle karşılaştır (komut: awk, bu dosyanın altındaki betik).

| Tasarım | U1 > deprem: üst As | alt As | Av/s | herhangi biri | en büyük U1/deprem oranı (üst / alt / Av/s) |
|---|---|---|---|---|---|
| O1-P (P_rep) | 14 / 68 | 48 / 68 | 0 / 68 | 48 / 68 | 1,138 / 1,420 / 0,398 |
| O1-P2 (P2_A) | 20 / 68 | 44 / 68 | 0 / 68 | 44 / 68 | 1,159 / 1,394 / 0,512 |
| O1-ACT1 (ACT1_A) | 16 / 68 | 48 / 68 | 0 / 68 | 48 / 68 | 1,152 / 1,409 / 0,529 |

**Okuma (yalnız sayı):**
- Kesme (Av/s) hiçbir kirişte gravite belirleyici değil (0/68; deprem kapasite kesmesi U1'den ≥ 1,9 kat büyük). Desenli yükün kesme tasarımına etkisi bu tasarımlarda bağlayıcı değil.
- Eğilme: alt donatıda 44–48 kirişte gravite (U1) belirleyici (U1/deprem en çok 1,39–1,42), üstte 14–20 kirişte (en çok 1,14–1,16). Yani desenli hareketli yükün (ACI 6.4.2) en çok etkileyeceği donatı alt As ve açıklık momentidir ve bu kirişlerin çoğunda gravite birleşimi belirleyicidir.
- Bu sayım, PLAN §2'deki V3-PAT ön adımının "(1) kaç kirişte gravite birleşimi belirleyici" kısmını yanıtlar. **Gravite-belirleyici kiriş vardır** (alt As); bu yüzden PLAN'ın (2) adımı (ACI 6.4.2 (a)/(b) desenli yük ile ETABS karşılaştırması, etki > %5 ise açık sınırlama) **açık kalır, koşulmadı.** Sonucu "desen etkisi tasarımı belirlemez" biçiminde yazmak YASAK; makalede yapılabilecek ifade: "tek-desen (tam yüklü) varsayımı kullanıldı; alt As 44–48/68 kirişte gravite birleşimi belirleyici; desenli yük etkisi sınanmadı (sınırlama)".
- Sayım ETABS gerekli donatısı üzerindendir; programın kendi gravite/deprem karşılaştırması (PLAN 'program çıktısından') ayrıca çıkarılmadı. ETABS-DOĞRUDAN etiketi bu yüzden eşdeğer değildir.
- Ö2'de 24 desenli yük değerlendirmesi vardır (PCR-25, Ö2 kampanya 2–4); Ö1'e aktarılmadı.

Betik: `03_Code_Execution/tools/ex1_v3_pat_count.sh <console_all.txt>` (çıktısı yukarıdaki tablodur; P_rep için yeniden çalıştırıldı, aynı sayılar).
