# Ex3PlanN2: gereksinim listesi, KOD YAZILMADI (2026-12-01)

**DURUM: GEREKSİNİM TASLAĞI. `Ex3PlanN2` yazılmadı; N2 aday üretimi, ETABS koşusu YAPILMADI.** `N2_PLAN.md` (v2d) ve `N2_PLAN_v2.md` baytlarına dokunulmadı; çelişirse `N2_PLAN_v2.md` geçerli, bu dosya yalnız uygulamanın (sınıflandırıcının) gereksinimlerini listeler. Yazar: Claude Code alt ajanı. IA onayı bekleyen noktalar §7'dedir. Hiçbir sonuç makale bulgusu değildir.

## 1. Amaç ve sınır
`Ex3PlanN2`: FEM-only aday üretici ve sınıflandırıcı (ETABS çıktısına BAKMAZ). Girdi: arama/örnekleme havuzları; çıktı: 7 tasarımlık N2 listesi (N2-A1, A2, B, C, D, E, F; seçim sırası bu sırayla, aday ilk uygun sınıfa gider; `N2_PLAN_v2.md` §2–3) ve `ELENENLER.md`. Tasarımlar lifsizdir. **Gerçek optimumlar (YAKO/BTO/ATO V3 hold-out) N2'ye karıştırılmaz** (`N2_PLAN_v2.md` §1 md 6). N2'den sonra program değişikliği N3 gerektirir.

## 2. Girdiler (kod yazılmadan önce tanımlı olması gerekenler)
| # | Girdi | Gereksinim |
|---|---|---|
| I-1 | DLL | Tek, SHA'lı DLL: K7 (aday T3 `0828f28f…3477`); bayraklar K2/K4 kararındaki konfigürasyon (öneri: `NoNonSwayExemption` AÇIK, `IncludeDD` KAPALI) ve **günlük başlığında yazılı** |
| I-2 | Havuz A | YAKO, BTO, ATO × 4 koşu × 1 500 FE, lifsiz, tohum 8001–8004; tek-değişken azaltma inişi tohum 8242 (`N2_PLAN.md` §2). Aday toplamak için mevcut `Ex3Runner*` koşucusu **yeni günlük değil**, **her uygun FE'nin x'ini** vermelidir: mevcut günlük yalnız `bestFeasible_x` yazar (tek x/koşu); havuz A için FE-başına x akışı (ya da yeniden değerlendirme) gerekir → bkz. §6 (R-1) |
| I-3 | Havuz B | tohum 8500, kutuda 2 000 düzgün rastgele x (E ve F için 6 000'e çıkarılabilir; `N2_PLAN_v2.md` §3, ELENENLER'e yazılır); yalnız T = 0 tutulur |
| I-4 | n1–n9 | Hamming mesafesi için n1–n9 x vektörleri (kayıtlı: V2d `design_classes.csv`); N2 içi ikişer ikişer Hamming ≥ 4 |
| I-5 | Havuz içi çoğaltma | aynı x bir kez sayılır |

## 3. Sınıf başına hesaplanacak FEM-only özellikler (her aday için)
| Sınıf | Özellik (kaynak `N2_PLAN.md` §3, `N2_PLAN_v2.md` §3) | Evaluator'dan nereden okunur / eksik mi |
|---|---|---|
| A1, A2 | program kolon D/C maks, G ve W ayrı; kritik kolon grubu/kat; baskın kısıt (A1 ≠ A2) | `Ex3Result.ColRes` (grup D/C `DC`, `DC_grav`, `DC_wind`); kat bilgisi: **doğrulanmalı** (kolon grup-kat eşlemesi sonuçta var mı) |
| B | Tu ≥ φTth olan kiriş grubu sayısı; elemanda Tu/φTth ∈ [1,00; 1,15]; **eleman düzeyi** Tu | `BeamTorsion.ElementEnvelope`/`GroupEnvelope` (T1+): eleman Tu mevcut; φTth grup kesitinden `BeamTorsion.Design` |
| C | D/C(W)/D/C(G) ≥ 1,10 ve D/C(W) ≥ 0,90 (kritik kolon); ≥ 1 kiriş grubunda `WindGoverns` | `ColRes`, `BeamRes` (`windGoverns` günlükte var) |
| D | kiriş yüz `FaceDc` ≥ 0,95, `Rows` = 2, As > As,min | `BeamDesignGravity.FaceDc`, `BeamLayout.Rows`, `BeamResult3D.AsMin` |
| E | iç aks kirişi, alt yüz iki sıra (`Rows` = 2) ve As > As,min; alt yüz marjı (sağlanan/gerekli) ≤ 1,10 olan kiriş sayısı ≥ 1; kolon D/C maks ∈ [0,80; 1,00] | **iç aks ayrımı ve yüz marjı**: kiriş grubu (BG1/BG2) ile iç/dış aks eşlemesi gerekir; marj tanımı (gerekli As'ın nereden alındığı) **kodda doğrudan alan olarak yok**, R-2 |
| F | ≥ 2 kiriş grubunda Av/s ≥ 1,15 × Av,min (G oturumu, grup zarfı, **ETABS sabitleriyle formül**: κ = 0,1661; fyt = min(fy; 413,685); V5 B sütunu); aralık belirleyici (ph/8 değil); burulma gerekmeyen kirişler (Tu < φTth) | V5-KESME B formülü `v5_gate_table.py` içinde post-processing; FEM tarafı **ETABS sabitli Av/s'yi hesaplayan** bir fonksiyon yok, R-3 |
| tümü | maliyet; T = 0; baskın kısıt; Hamming (n1–n9 ve N2 içi) | mevcut |

## 4. Çıktılar (biçim ve SHA)
- `04_Results/ex3/v2e/n2/ELENENLER.md`: her aday (x, havuz A/B, elenme nedeni kodu: `Hamming<4 (n#)`, `sınıf özelliği tutmadı`, `sınıfta daha iyi sıralı aday var`, `ortak koşul`, program özellikleri); **elenenler silinmez**; ilk ETABS koşusundan önce yazılır ve SHA'lanır.
- `n2/N2_CANDIDATES.csv`: 7 tasarım (x, sınıf, seçim sırası değerleri, FEM özellikleri); `n2/N2_CANDIDATES_SHA256.txt`; sınıf boşsa "ARANDI, BULUNAMADI", kural gevşetilmez.
- `n2/N2_SELECTION_LOG.txt`: sınıflandırıcı sürümü (SHA), DLL SHA, bayraklar, tohumlar, havuz boyutları, süre.
- Dosya adları `v5_gate_table.py`'nin gerçek (--dry olmayan) modunun beklediği düzenle **uyuşturulmalı** (R-4; betik şu an `v2d/etabs/<tasarım>_<P00|P75>/…` düzenini kuru koşu için varsayar).

## 5. Doğrulanabilirlik gereksinimleri
- **Determinizm:** aynı DLL + tohumlar + havuz → aynı aday listesi (bayt bayt); iki bağımsız çalıştırma karşılaştırılır (`--dop 1`).
- **ETABS'siz:** sınıflandırıcı hiçbir ETABS çıktısını okumaz (kod incelemesinde `ETABS`/`OAPI` bağımlılığı yok).
- **Birim testleri (kod yazılırken; her sınıf için):** (i) bilinen sentetik/kayıtlı tasarımda özelliğin elle hesabı ile uyum (örn. E ve F için tek tasarım elle); (ii) Hamming; (iii) seçim sırası (A1 → F) ve "bir aday tek sınıf"; (iv) sınıf boşsa kural gevşemez.
- **Regresyon:** `Ex3PlanN2` DLL'i değiştirmez; yalnız çağırır (DLL SHA öncesi/sonrası aynı).

## 6. Bilinen boşluklar (kod yazılmadan önce kapanmalı)
| # | Boşluk | Etki |
|---|---|---|
| R-1 | Koşucu günlüğü FE-başına x'i yazmıyor (yalnız `bestFeasible_x`); havuz A için uygun adaylar yeterli çeşitlilikte olmayabilir | Aday toplama için ya yeni "uygun FE x akışı" (koşucu/PCR) ya da koşu sonrası yeniden değerlendirme gerekir; DLL değişmez ama koşucu değişirse SHA/dondurma etkilenir |
| R-2 | N2-E "alt yüz marjı" ve iç-aks eşlemesi evaluator alanı olarak yok | `BeamResult3D`'den türetme tanımı IA/Critic onayı ister; tanım sınıf kuralıdır, koşudan önce yazılı olmalı |
| R-3 | N2-F için ETABS sabitleriyle Av/s FEM'de hesaplanmıyor | Fonksiyon sınıflandırıcıda (DLL dışında) yazılırsa V5-KESME B ile aynı formül tek kaynaktan (iki kopya sapar) |
| R-4 | `v5_gate_table.py` gerçek modda N2 dizin düzeniyle sınanmadı | N2 öncesi boş kuru deneme gerekir (hata testi; eşik değişmez) |
| R-5 | Süre: havuz B 6 000 FE + havuz A 12 koşu × 1 500 FE ≈ 24 000 FE ≈ 0,27 s/FE ile ≈ 1,8 saat (dop 1) (hesaplanmış, `PILOT_STATUS` §5) | Küçük; kampanyadan bağımsız koşulabilir |
| R-6 | K2/K4 kararı aday kümesini değiştirir (A1/A2 aralığı muafiyet durumuna bağlı; `N2_PLAN_v2.md` §1 md 7) | Önce K2/K4 |

## 7. IA kararı gereken noktalar
(a) K1–K7 ve tek DLL (`GATES_V5_FREEZE_RECORD_DRAFT.md`); (b) R-1 için koşucu değişikliği (PCR) mi yeniden değerlendirme mi; (c) R-2 marj tanımı; (d) N2 tarihleri (`IA_ACTION_LIST.md`); (e) `Ex3PlanN2` kodlama izni.

## 8. Önkoşul kontrol listesi (`N2_PLAN_v2.md` §8'e eklenen)
- [ ] K1–K7 yazılı + tek DLL SHA
- [ ] `GATES_V5.md` + `v5_gate_table.py` donduruldu (kayıt: `GATES_V5_FREEZE_RECORD_DRAFT.md`)
- [ ] R-1…R-4 kapandı ya da IA "sınırlama olarak yazılsın" dedi
- [ ] `Ex3PlanN2` yazıldı + SHA + iki bağımsız çalıştırma bayt aynı
- [ ] `ELENENLER.md` ilk ETABS koşusundan önce yazıldı + SHA
- [ ] IA açık onayı (AGENTS kural 10)
