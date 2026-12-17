# Dış ajan kontrolü, 2. tur (2026-12-17): Gemini ve Codex istemleri

Her ajan **ayrı** çalışır, diğerinin raporunu görmez. Rapor dosyaları: `06_Review_Audit/Review_round2_gemini.md` ve `Review_round2_codex.md`. İlk tur raporları (`Review_conclusions_meskenas_*.md`, `_MERGED.md`) ve iç Critic raporları (`Review_split_paragraph_critic.md`, `Review_discussion42_critic.md`) bu turda **okunmaz**; bağımsız görüş istenir.

---

## Ortak istem (Gemini'ye ve Codex'e aynen yapıştır)

Rol: bağımsız hakem (*Structures* dergisi düzeyinde). Dosyaları **değiştirme**, git kullanma, proje bilgilerini dış servislere gönderme. Yalnız aşağıdaki rapor dosyasını yaz. Önce `00_System/SYSTEM_RULES.md` (anti-AI dil kara listesi) ve `06_Review_Audit/CRITIC_PROMPT.md` dosyalarını oku.

Proje kökü: `g:\Drive'ım\MyProjects\Makale Çalışmaları\2027\SedaDoktora3`. Makale: çelik lifli betonarme çerçevelerin ETABS-entegre meta-sezgisel maliyet optimizasyonu; lifli kesit modeli (fib MC2010) iki yayımlanmış kiriş serisiyle karşılaştırıldı (Conforti vd. 2013; Meskenas vd. 2021).

**Denetlenecek metinler (EN ve TR):**
1. `05_Drafts/Paper1/05_Conclusions_EN.md` ve `_TR.md`: satır 13 (ana sınırlama paragrafı) ve satır 15 (kiriş karşılaştırmaları paragrafı).
2. `05_Drafts/Paper1/04_Discussion_EN.md` ve `_TR.md`: Bölüm 4.2 (Conforti ve Meskenas paragrafları).
3. `05_Drafts/Paper1/01_Introduction_EN.md` ve `_TR.md`: satır 21 (tarama cümlesi; kasıtlı olarak veri tabanı adı içermez, ayrıntı Ek'tedir).
4. `05_Drafts/Paper1/05_Supplementary_EN.md` ve `_TR.md`: tablo (S-19, S-20), S5 (arama protokolü), S6, S8 (Meskenas).
5. `05_Drafts/Paper1/REFERENCES_ALL.md`: Meskenas girdisi.

**Kanıt (sayıları buradan doğrula):** `04_Results/s2_meskenas/` (`REPORT.md`, `S2_MESKENAS_PREREG.md`, `s2_results.md`, `s2_inputs.csv`), `04_Results/s2_conforti/REPORT.md`, `01_Literature/SCOPUS_SEARCH_PROTOCOL.md`, `01_Literature/S2_FULLTEXT/GRUP1_C1-C4.md`.

**Sorular:**
1. Her sayı kanıtla uyuşuyor mu? (0,682/0,995/1,024; bant 0,93-1,07; 0,76-1,19; CoV %18,2 / sınır %5; %21-32; 8/8; Conforti %8-11; Scopus: 16 sorgu, 46 aday, 11 tam metin; ±1 kN·m varsayım.)
2. Metin yalnız yayımlanmış verinin ve ön kayıtlı kuralın izin verdiği iddiayı mı yapıyor? Yasak iddialar: "model doğrulandı", "S2 kapandı", "iki bağımsız çalışma teyit etti", genelleme, "lif pahalı/ekonomik". Örtük bir doğrulama izlenimi var mı?
3. Sonuç satır 15, Tartışma 4.2 ve Ek S8 arasında çelişki, kaybolmuş atıf (ör. "bu nedenle", "bu karşılaştırmalar") veya tekrar var mı?
4. Satır 13 ile satır 15 arasındaki bölme okunabilirlik açısından yeterli mi? Hâlâ ağır olan cümle var mı?
5. Giriş satır 21 veri tabanı adı vermiyor. Makalenin başka bir yerinde tarama kapsamıyla çelişen bir özgünlük/yokluk iddiası ("bulunamadı", "ilk", "bilgimiz dâhilinde") var mı?
6. Meskenas kaynakça girdisi APA 7 ve PDF/DOI bilgisiyle uyumlu mu? (Yazarlar: Meskenas, Ramanauskas, Sokolov, Bacinskas, Kaklauskas; *Structures* 34, 3363-3375; doi 10.1016/j.istruc.2021.09.070.)
7. EN/TR eşliği ve anti-AI dil kara listesi ihlalleri.
8. Bir *Structures* hakemi Meskenas karşılaştırmasının ana metinde (Sonuç + Tartışma) bu ağırlıkta olmasına nasıl bakar? Daha az mı, daha fazla mı yer verilmeli?

**Çıktı:** bulgular önem sırasıyla (`dosya:satır`, somut düzeltme metni), sonda karar **ONAY / KOŞULLU / REVİZYON**. En fazla 600 kelime. Kendi okumanı yap; bu istemde verilen sonuçlara değil dosyalara dayan.

---

## Gemini'ye eklenecek satır
Rapor dosyası: `06_Review_Audit/Review_round2_gemini.md`. Not: git işlemi yapma; commit/push bu rapor için istenmiyor.

## Codex'e eklenecek satır
Rapor dosyası: `06_Review_Audit/Review_round2_codex.md`. Not: sayısal denetim için gerekirse `s2_inputs.csv` ve `s2_results.md` değerlerini kendi hesabınla yeniden çıkar; Şekil 8'i yeniden sayısallaştırma.
