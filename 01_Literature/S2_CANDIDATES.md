# S2 aday kaynaklar (SFRC eğilme deneyi: EN 14651 fR + silindir fc + kiriş kapasitesi) — 2026-11-21, Claude Code

**Durum: DOĞRULANAMADI / ERİŞİLEMEDİ (arama notu).** Web araması (standart mod) yapıldı; PDF'ler `Evidence/Papers/` altına alınmadı, sayı alıntısı yok (kural 11). Hiçbir sayı makaleye girmez.

| Aday | Not | Durum |
|---|---|---|
| Fall, Rempling, Jansson, Lundgren, FraMCoS-8 (Chalmers, `publications.lib.chalmers.se/records/fulltext/174997/local_174997.pdf`) | 3 SFRC kiriş, 4 nokta eğilme, lif %0,0/0,18/0,45; **malzeme tek eksenli çekmeyle karakterize** (EN 14651 fR raporu görülmedi) → S2 için uygun değil | okundu (metin çıkarımı kaba), UYGUN DEĞİL |
| Cattaneo ve ark., Politecnico di Milano (kesme-eğilme, 36 kiriş, fR1/fR3 EN 14651) `re.public.polimi.it/bitstream/11311/1010108/4/...Cattaneo.pdf` | fR1/fR3 raporlanıyor (arama özeti); odak kesme-eğilme; fc ve kapasite karşılaştırması okunmadı | ADAY, okunmadı |
| Colombo ve ark. 2023, Structural Concrete (MC2020 süneklik) | Sığ SFRC kiriş/döşeme; MC2020 odaklı | ADAY, okunmadı |
| DOI 10.1002/suco.201800090 (RC-SFRC kiriş eğilme model hatası, MC2010) | Model hatası verisi; erişim ve içerik doğrulanmadı | ADAY, okunmadı |

**Sıradaki adım (Literature Analyst):** adayları tam metin olarak `Evidence/Papers/` altına SHA-256 ile alıp fR1/fR3 (EN 14651), fc (silindir/küp), kiriş geometrisi/donatı ve ölçülen eğilme kapasitesini birebir alıntıyla çıkarmak; programın SFRC eğilme fonksiyonuyla (`SfrcBeam`) kıyas.
