# N2 planı, revizyon 2 (v2): sınıf ekleri ve önkoşul güncellemesi (2026-11-23)

**Etiket:** İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. **DURUM: YAZILI PLAN. N2 için ETABS koşusu YAPILMADI; FEM adayı da üretilmedi.** `04_Results/ex3/v2d/N2_PLAN.md` baytları DEĞİŞTİRİLMEDİ; bu dosya onu **revize eder**, okurken birlikte okunur (çelişirse bu dosya geçerlidir). Dayanak: `Review_Round_Ex3_V2e_ic.md` §B(6), `_dis.md` §2(6). Koşudan önce depoya yazıldı; "ön kayıtlı" denmez. N2 sonucu program/kural ayarında kullanılmaz; N2'den sonra herhangi bir program değişikliği N3 gerektirir.

## 1. Değişenler (v1 → v2)

| # | Değişiklik | Gerekçe |
|---|---|---|
| 1 | **Yeni sınıf N2-E: P75-öncelikli iç aks kirişi** (aşağıda §3) | P75 mekanizması AÇIK ve alt yüzde iç aks/iki sıra donatılı kirişlerde en belirgin (n1, G01 E21: 696,8 → 970,4 mm², +%39,3 ETABS-DOĞRUDAN; program açığı V2d'de ≤ %34); max(program, ETABS) kuralının keskin sınanması |
| 2 | **Yeni sınıf N2-F: Av,min üstü kesme baskın** | V5-KESME (B2) yalnız Av,min üstü satırlarda sınanır; V2d/V2e'de dolu satır azdı; B2'nin keskin sınanması |
| 3 | İki yönlü CD3 bandı (alt ≥ 0,95; üst ≤ 1,10) + iki sütun (A ACI-varsayılan, B ETABS-hizalı) | GATES_V5_DRAFT §2–3 |
| 4 | Önkoşullar: K1–K7 IA kararı (GATES_V5_DRAFT §0), `v5_gate_table.py` + GATES_V5 SHA, ELENENLER | v1 §1 + dış hakem §2(6) |
| 5 | Dil: N2 = **"7 tasarım, kapsama"** (A1, A2, B, C, D, E, F); istatistik veya genelleme yok; "7/7 geçti" denmez | iç hakem §B(6)(iv), dış hakem |
| 6 | **Gerçek optimumlar (YAKO/BTO/ATO) ayrı pilot sırası** (V3 hold-out): N2'ye karıştırılmaz | dış hakem §2(6)(a) |
| 7 | Aday üretimi **bayrak kararından sonra**: A1/A2 aralığı (program D/C ∈ [0,975; 1,000]) `NoNonSwayExemption` durumuna bağlıdır; DLL kararı → aday | iç hakem §B(6)(i) |
| 8 | `Ex3PlanN2` sınıflandırıcısı yazılmadı; SHA `§9`'a girer | v1 §9 |

## 2. Sınıf özeti (v1 sınıfları değişmez)

N2-A1, N2-A2 (kolon D/C yüksek), N2-B (burulmalı), N2-C (W-hâkim), N2-D (kiriş D/C yüksek, iki sıra): `N2_PLAN.md` §3 tanımları aynen. Seçim sırası: **A1, A2, B, C, D, E, F**; aday ilk uygun sınıfa gider.

## 3. Yeni sınıflar (FEM-only özellikler; ETABS çıktısına bakılmaz)

| Kod | Sınıf | Zorunlu özellik (program, FEM; T = 0) | Seçim sırası (eşitlikte) |
|---|---|---|---|
| N2-E | **P75-öncelikli iç aks kirişi** | (i) iç aksta (iki yanında panel) en az bir kiriş yüzünde alt yüz donatısı **iki sıra** (`BeamLayout.Rows` = 2) **ve** alt yüz As'ı eğilme talebi belirleyici (As > As,min); (ii) programın **alt yüz marjı** (sağlanan/gerekli, FEM) ≤ 1,10 olan kiriş sayısı ≥ 1 (P75'te ETABS'in artışı marjı aşabilecek); (iii) kolon D/C maks ∈ [0,80; 1,00] | alt yüz marjı küçükten büyüğe (1,00'a yakın); sonra maliyet küçükten büyüğe |
| N2-F | **Av,min üstü kesme baskın** | ≥ 2 kiriş grubunda **hesaplanan Av/s ≥ 1,15 × Av,min** (G oturumu, grup zarfı, **ETABS sabitleriyle formül**, V5-KESME B sütunu tanımı); etriye aralığı belirleyici (ph/8 değil); burulma gerekmeyen kirişlerde (Tu < φTth) | Av/s'in Av,min'e oranı büyükten küçüğe; sonra maliyet |

Ortak koşullar (v1 §3): Hamming ≥ 4 (n1–n9 ve N2 içinde ikişer ikişer); T = 0; sınıf boşsa "ARANDI, BULUNAMADI" yazılır, **kural gevşetilmez**. Havuz: v1 §2 (YAKO/BTO/ATO × 4 × 1 500 FE, tohum 8001–8004; iniş 8242; havuz B 8500) + **N2-E ve N2-F için havuz B örnek sayısı 2 000'den 6 000'e çıkarılabilir** (aynı tohum dizisinin devamı; yalnız boş kalma riskine karşı; çıkarılırsa ELENENLER'e yazılır).

## 4. Kapı mimarisi

`GATES_V5_DRAFT.md` (iki sütun; V5-CD3 iki yönlü; V5-CD1 boş-geçiş; V5-KESME; V5-MAX; V5-BOŞ). N2-E ve N2-F için ek rapor: P75 alt yüz marjı aşımı (kaç kiriş yüzü), Av,min üstü dolu satır sayısı.

## 5. ETABS koşu protokolü (v1 §5 aynen; ek)

Koşu sırası sabit: A1, A2, B, C, D, E, F; her biri P00 sonra P75. Her nihai tasarım için `MAX_RULE.md` §4 ETABS yeniden kontrolü ayrı turdur (kuralın uygulanması N2 kapı sayısını değiştirmez). Tek ETABS örneği, seri. Hiçbir tasarım ETABS sonucuna göre değiştirilmez.

## 6. Sınırlamalar (makale için yazılı)

Lifli kesit ETABS'te yok (lifsiz kapasite); burulma lifsiz; P75 mekanizması AÇIK; δns ve Vu farkları kural/bayrak kararına bağlı; ETABS sürümü 22.6.0.4035 dışında genellenemez; n1–n9 ayar için kullanıldı; N2 yedi tasarım.

## 7. Reddedilen/yapılmayan

n1–n9 ve V2d/V2e/V2f ETABS çıktıları N2 adayı seçiminde kullanılmaz. N2 koşusu tetiklenmedi. 2^8 tüm-desen FEM'e eklenmedi.

## 8. Önkoşul kontrol listesi (N2 aday üretimi öncesi)

- [ ] IA: K1–K7 (GATES_V5_DRAFT §0) ve tek DLL SHA-256
- [ ] `Ex3PlanN2` yazıldı, SHA'lı
- [ ] `v5_gate_table.py` yazıldı; GATES_V5.md donduruldu; ikisinin SHA-256'sı kayıtta
- [ ] `ELENENLER.md` şablonu hazır (aday üretimi sırasında doldurulur)
- [ ] IA açık onayı (AGENTS kural 10)

## 9. Kayıt (N2 başlamadan önce doldurulur)

| Öğe | Değer |
|---|---|
| IA kararı (K1–K7) | (beklemede) |
| DLL SHA-256 | (beklemede) |
| `Ex3PlanN2` SHA-256 | (beklemede) |
| `GATES_V5.md` SHA-256 | (beklemede) |
| `v5_gate_table.py` SHA-256 | (beklemede) |
| Aday listesi SHA-256 | (beklemede) |
