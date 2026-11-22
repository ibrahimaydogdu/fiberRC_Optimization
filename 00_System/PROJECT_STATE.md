# 📍 PROJECT_STATE.md

**Güncel durum (2026-11-22, oturum 120):** **Ö3** (3B, 42 eleman, Negrin & Chagoyén 2022): `EX3_SPEC.md` **v0.3** TASLAK; V0a–V0d (tezin EDB kopyası, ETABS-DOĞRUDAN, salt okuma) bitti; kodlama/pilot/kampanya başlamadı; tez EDB'si 2B X–Z (aktif DOF UX, UZ, RY), Y kirişleri ankastre, kolon M2 = 0, orta kirişlerde tek taraflı trapez/üçgen yük (Live 432/576 = %75; V0D_FINDINGS), tez EDB'si validasyon aracı değil. İç+dış hakem (`Review_Round_Ex3_D8_ic/_dis.md`) ortak önerisi: D-8 (i) tam 3B DOF, D-2 ana seri N&C Tablo 1 × tributary, D-3 rijit diyafram, D-9 (A) alan koruyan yük, Ö3 ikincil + çıkış kuralı (kutu fizibilitesi yok veya > 6 hafta → ek materyal); **hepsi IA onayı bekliyor** (spec'te "İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler"). **Ö1 V3** (116 eleman): kolon zorlama SC1–SC7, R10, V3-PAT bitti (CD1–CD3 geçti; V3-JT ve R10'da SCWB/B3/B2(i)/JT KALDI); JT kök neden (3 mekanizma) ve PCR-29 DRAFT + 863 tasarım çevrimdışı JT yeniden değerlendirmesi (T > 0: 0/863) hazır, PCR-29 kararı IA'da (HANDOFF 116–118). Ö2 V3 durumu aşağıda. **Önceki kayıt (2026-11-20):** V3 sehim bacağı (ETABS-EŞLEMELİ; P 0,6962→0,7216, F0 0,9847→1,0125 kesme dahil; hakemler KOŞULLU ONAY/KÜÇÜK REVİZYON, rapor §11–§11.2). Ö2 V3 ETABS dayanım bacağı (2 geçiş) + 3. geçiş (24 desen kuvvetleri, fark 0) + bağımsız lifli Excel + R8 gravite ölçek testi (ETABS O/S eşiği P (1,037; 1,038], F0 (1,046; 1,047]; program 1,0375/1,0467) bitti, hakemler KOŞULLU ONAY/KÜÇÜK REVİZYON (yalnız ek materyal); sehim bacağı çalışıyor (fork); açık: Z1 ara değerler, EI ±%5 / düzlem dışı k, S2, Ö1/Ö3 V3 (bkz. HANDOFF 92–95, EX2_VALIDATION_REPORT §8–§10). **Önceki kayıt (2026-11-17):** Ö1 (3B 116 eleman) kampanyaları Faz 1–3c bitti (`04_Results/phase3_stats.md`); fiyat=0 deneyi bitti. **Ö2 (2B 21 eleman, yalnız yerçekimi)** ayrı çözümde (`03_Code_Execution/ex2_work/`): spec v2.3 (`EX2_SPEC.md`), ETABS V1/V2-a geçti (`EX2_VALIDATION_REPORT.md`), kampanya 1 (post-hoc öncesi) + **kampanya 2** (PCR-23/24/25, ikili `ex2_campaign2_bin`, 270/270) bitti; analiz `04_Results/ex2_stats_campaign2.md`, `ex2_analysis_campaign2.md`. **Sehim kararı (IA 2026-11-18): A** — ℓ/480 bağlayıcı kısıt g5 (PCR-26, EX2_SPEC §11.3); **kampanya 3** (270 koşu, `ex2_campaign3_bin`, `04_Results/ex2/campaign3/`) bitti (22:12); en iyi tasarımlar kampanya 2 ile aynı, desenli ℓ/480 aşımı sürüyor → IA 'Ie env' dedi: PCR-26b, kampanya 4 (`ex2_campaign4_bin`, `04_Results/ex2/campaign4/`) 2026-11-19'da bitti (270/270; en iyiler lifsiz 236 456,22, lifli0 234 190,76 TL; `ex2_stats_campaign4.md`); sıradaki: Critic + dış hakem turu; ek materyal dizini `05_Drafts/SUPPLEMENTARY_INDEX.md`. Açık: V3 ETABS (Ö1, Ö2), S2, Ö3 spec (Negrin & Chagoyén 2022), Ö1 bayat-lcs PCR kararı, Maliyet_Metraj.xlsx, makale metni. Bulgular bölümüne giriş için Critic + IA onayı yok. Aşağıdaki başlıklar eski kayıtlardır.

**Aşama (2026-10-30):** 3 — program doğrulama V2 büyük ölçüde tamam (FemCore ↔ ETABS, kolon radyal D/C, kiriş, ACI Bölüm 18 zinciri); **Ö1 kampanyası başladı** (3 algoritma × 30 koşu × 10 000 FE; lifsiz + lifli fR 1,00/0,85/0,70), bkz. `04_Results/VALIDATION_REPORT.md` V2i, `03_Code_Execution/run_campaign.sh`. Açık: S2 (SFRC deney kıyası), R2 (D/C 0,8–1,2 örneklemi, ikinci yapı), Ö2/Ö3, Maliyet_Metraj.xlsx, ETABS final doğrulama (V3), makale metni. Aşağıdaki §1–§4 Aşama 0 envanteridir (eski).

## 1. Kaynak envanteri (`Sources/`, salt-okunur)
| Kaynak | Rol | Durum |
|---|---|---|
| `Makale_Metni/DOKTORA_TEZİM_01_08_2024_st.docx`, `SEDA TURAN_..._imzalı.pdf` | ST doktora tezi | Okunmadı (büyük); Aşama 1–2'de bölüm bölüm okunacak |
| `Makale_Metni/ÇERÇEVE İÇİN.docx` | ST'nin makale metni (eski) | Okundu (özet/giriş); lifsiz/lifli, YAKO/BTO/ATO/VAO/İVAO |
| `Makale_Metni/MakaleMetni.docx` | IA'nın yeniden yapılandırdığı metin | Okundu (yapı): Özet, Giriş, 2.1–2.4, 3.1–3.5, Sonuç, Kaynaklar; Çizelge 1 algoritma parametreleri |
| `Makale_Metni/Yapılacaklar.docx` | IA'nın ST'ye görev listesi | Okundu → `TASKS.md` A |
| `Makale_Metni/Book1.xlsx` | ST'nin tabloları (Sheet1, Sayfa1, Sayfa2) | İçerik okunmadı |
| `tez_sonuç tablo grafik/` | Tez sonuçları: örnek_1/2/3_son (EDB, rc, sfrc), globalbest, metraj, optimizasyon parametreleri, referans PDF'ler | Dosya düzeyinde envanterlendi |
| `Betonarme/Lİfli/v2/` | VB.NET + ETABS OAPI program kaynak kodu | Kod incelenmedi |
| `Betonarme/*.EDB` | 2B Örnek 1, 3B Örnek 2 (Kaveh 2023) ETABS modelleri | Açılmadı |

## 2. Makale iskeleti (mevcut)
Üç örnek: Ö1 2D 2 katlı 6 elemanlı; Ö2 2D 3 katlı 21 elemanlı; Ö3 3D 2 katlı 42 elemanlı. Lifsiz (RC) ve kirişleri lifli (SFRC) tasarım; ACI 318-14 + fib MC2010; EN 14651 CMOD testi; algoritmalar YAKO, BTO, ATO, İVAO. Özette %22–68 donatı azalması, %17–61 maliyet avantajı iddiası var → **DOĞRULANAMADI** (Excel'den yeniden üretilecek).

## 3. IA'nın saptadığı kritik sorunlar
Maliyet tablolarında satır kayması, N/A kapasite oranları, 3D ötelenme birim şüphesi, numaralama/atıf, sembol yazımı. Ayrıntı `TASKS.md` A.

## 4. Riskler
- Programın derlenmiş exe'si ile kaynak kodun eşleşmesi doğrulanmamış; kod 2024-05/2025-04 tarihli.
- ETABS modelleri ve OAPI sürümü bu makinede kullanılabilir mi bilinmiyor.
- Tez metni ile makale arasında sayı tutarlılığı doğrulanmamış.
