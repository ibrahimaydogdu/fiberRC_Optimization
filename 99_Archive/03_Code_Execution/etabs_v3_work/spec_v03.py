p = r'f:\My Drive\MyProjects\Makale Çalışmaları\2027\SedaDoktora3\03_Code_Execution\EX3_SPEC.md'
s = open(p, encoding='utf-8').read()


def rep(old, new, cnt=1):
    global s
    assert s.count(old) == cnt, (old[:40], s.count(old))
    s = s.replace(old, new)


rep("**Sürüm:** v0.2 TASLAK (2026-11-21, Claude Code fork; v0.1'in hakem düzeltmeli hâli).",
    "**Sürüm:** v0.3 TASLAK (2026-11-22, Claude Code fork; v0.2'ye V0d kanıtı ve D-8 hakem turu işlendi; **hakem kararları IA onayı bekler**, aşağıda her biri \"İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler\" etiketlidir). v0.2 (2026-11-21, v0.1'in hakem düzeltmeli hâli).")
rep("IA onayı yok; kodlama, ETABS koşusu ve kampanya başlamadı.",
    "IA onayı yok; kodlama ve kampanya başlamadı (yalnız tezin EDB kopyalarında salt okuma ETABS: V0a–V0d).")

rep("**Geri hesap ve yük okumalarının karşılaştırması (hakem R1; elle hesap, ÇIKARIM):**",
    "**V0d DÜZELTMESİ (2026-11-22; `04_Results/ex3/v0d/V0D_FINDINGS.md`; ETABS-DOĞRUDAN):** yukarıdaki \"alan × 2,5 m çizgisel yük\" yorumu **yanlıştı**. `GetLoadDistributed`: 12,00 / 13,58 ve 10,00 / 2,00 kN/m, tüm 24 kirişte (X ve Y) **trapez (6 m) ve üçgen (5 m) yükün tepe ordinatıdır** (q × 2,5 m; iki yönlü 45° paylaşımı), düzgün yük değil. Her kiriş **yalnız bir panelin** payını taşır; orta hat kirişleri (X: y = 5; Y: x = 6) kenar kirişlerle aynı tek taraflı yükü taşır (ikinci panel yok). Toplam: Live 432,00 kN = ETABS taban FZ (576,00 kN alan korunumunun **%75,0**'ı); Dead levha payı 915,24 kN (1 227,6 kN'un %74,6'sı; Dead FZ 1 218,15 = 915,24 + öz ağırlık 302,91). Anomali: çatı Dead ordinatı yalnız çerçeve 11'de 12,000 (diğerleri 13,575). Birim ağırlık C30/C40 = 23,563 kN/m³ (B-2). **Aşağıdaki \"Okuma B\" satırı tez modelinin betimi değildir** (tez modeli = Okuma A geometrisi, orta kirişlerde tek taraf); üç okuma tablosu yalnız talep/kapasite ölçek bilgisidir. İç/dış hakemin \"yük yalnız X kirişlerinde (36 m)\" mekanizması çürütüldü (432 = X + Y yüklerinin toplamı, sayı tesadüfen aynı).\n\n**Geri hesap ve yük okumalarının karşılaştırması (hakem R1; elle hesap, ÇIKARIM):**")

rep("- **Ön kayıt (sonuç görülmeden):** **ana seri = EDB desenleri** (V0b'de okunduktan sonra), EDB ile spec kuralı kat kesmesi farkı ne olursa olsun.",
    "- **v0.3 REVİZYON ÖNERİSİ — İÇ+DIŞ HAKEM ÖNERİSİ, IA onay bekler (D-2):** ana seri = N&C Tablo 1 basınçları × tributary kat kuvveti (aşağıdaki \"Yedek\" kural, her iki eksen, +W; elle: Wx 32,20 + 17,68 = 49,88 kN; Wy 38,64 + 21,21 = 59,85 kN); EDB vektörü (Wx 56,10; Wy 67,29 kN) **duyarlılık noktasıdır** (+%12,5 farkla %5 eşiği V0c ile aşıldı; Wy EDB'de etkisiz). Değişiklik kampanya/pilot/kural dondurma **öncesi**, sonuç görülmeden, tarihli ve gerekçeli; post-hoc değildir (§16). IA onaylamadıkça aşağıdaki v0.2 ön kaydı (\"ana seri = EDB\") sürürlüktedir ama Wy için uygulanamaz (tez DOF kısıtı).\n- **Ön kayıt (v0.2; sonuç görülmeden; yukarıdaki öneriyle IA kararı bekliyor):** **ana seri = EDB desenleri** (V0b'de okunduktan sonra), EDB ile spec kuralı kat kesmesi farkı ne olursa olsun.")

rep("### 5.1 Diyafram ve kiriş eksenel çekme (D-3; Z-4)\n",
    "### 5.1 Diyafram ve kiriş eksenel çekme (D-3; Z-4)\n**v0.3 REVİZYON ÖNERİSİ — İÇ+DIŞ HAKEM ÖNERİSİ, IA onay bekler (D-3 ve D-8):** ana model **tam 3B (altı DOF etkin)** ve **rijit diyafram** (kat başına UX, UY, RZ bağlı; FEM = ETABS aynı işlem); kiriş çizgisel (trapez/üçgen) yük korunur (alan nesnesi yok); diyaframsız varyant ek materyal. Gerekçe: gerçek RC döşeme diyaframdır; diyaframsız 3B'de rüzgâr/Q yük yolu belirsizdir; tez EDB'sinin diyaframsızlığı artık uyum gerekçesi değildir (tez modeli 3B değildi, V0c–V0d). Kiriş eksenel çekmesi ≈ 0 beklenir (PCR-24 kodlu kalır). **V2-a kapısı:** ETABS `Analyze.GetActiveDOF` altısı **True** (FEM'de aynı; kayıtlı kanıt). Aşağıdaki v0.2 metni (\"diyaframsız\" önerisi) IA onayına kadar taslak olarak kalır, onaydan sonra çıkarılır.\n\n")

rep("| D-8 | Aktif DOF / Wy (V0c) | AÇIK: tez EDB'sinde UY, RX, RZ kapalı; tezin Wy'li sonuçları geçersiz olabilir (kontrol edilmedi); FEM/ETABS ana modelin 3B/X–Z kararı IA/hakem onayı bekler |",
    "| D-8 | Aktif DOF / Wy (V0c, V0d) | **İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler:** seçenek (i) tam 3B DOF (altısı etkin) + Wy etkin; (ii) tez gibi X–Z **reddedildi** (iki hakem; kaynak 3B ve x–y rüzgâr, kısıtlı DOF bilinen kusur). V0d ile genişledi: kusur yerçekimini de etkiliyor (Y kirişleri ankastre, kolon M2 = 0,00; DOĞRULANDI). Tez EDB'si **validasyon aracı değildir**; FEM doğrulaması FEM ↔ yeni kurulacak ETABS modeli (V2-a). İsteğe bağlı: tezin X–Z hatları düzlem çerçeve olarak yeniden çözümü ek bağlam. Durum: AÇIK (IA kararı) |\n| D-9 | Yerçekimi yük yolu (YENİ, V0d) | **İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler:** (A) iki yönlü alan koruyan yük: 6 m kirişe trapez, 5 m kirişe üçgen, **orta hat kirişlerinde iki panel payı** (çift taraf); veya (B) tek yönlü (yük yalnız 6 m kirişlere). Hakem önerisi **A** (denge; tezin trapez/üçgen geometrisiyle aynı, fark: orta kirişlerde ikinci panel). Alan korunumu birim testi (Live 576,00 kN; Dead levha 1 227,6 kN). Beklenen risk: talep N&C B1 kesit kapasitesinin 1,7–2,3 katı (spec §3 elle) → kutu fizibilitesi pilotun ilk sorusu; post-hoc kutu genişletme yok. (B) ve tezin yük yolu (tek taraflı, %75) duyarlılık/ek materyal olabilir. Durum: AÇIK (IA kararı); V0d bulgusu (§3 düzeltmesi) sonrası seçilebilir |")
rep("| D-2 | Rüzgâr | KARAR: EDB birincil",
    "| D-2 | Rüzgâr | **v0.3 İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler:** ana seri = N&C Tablo 1 × tributary kat kuvveti (§3.1), EDB vektörü duyarlılık; v0.2 kaydı: KARAR: EDB birincil")
rep("| D-3 | Diyafram/döşeme | KARAR (V0b ile revize",
    "| D-3 | Diyafram/döşeme | **v0.3 İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler:** ana model rijit diyafram (3B, altı DOF), diyaframsız varyant ek materyal (§5.1); v0.2 kaydı: KARAR (V0b ile revize")
rep("| B-2 | Mesnet, birim ağırlık, öz ağırlık | VARSAYIM + duyarlılık; EDB D öz ağırlık çarpanı 1,00 (V0a) |",
    "| B-2 | Mesnet, birim ağırlık, öz ağırlık | VARSAYIM + duyarlılık; EDB D öz ağırlık çarpanı 1,00 (V0a); **V0d:** EDB beton γ = 23,563 kN/m³ (C30/C40), spec varsayımı 25 kN/m³; bizim model için karar bekler; çatı Dead çerçeve 11 anomalisi (12,000 ↔ 13,575) ST'ye sorulacak |")

add = """### 11.1 Ön kayıt taslağı v0.3 (İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler; `EX3_CAMPAIGN_PREREG.md` bundan türetilir, pilottan önce)
Hiçbir madde IA onayı gibi okunmamalıdır; onaydan sonra tarihli ön kayda geçer.
1. **Ana model:** tam 3B (altı DOF), rijit diyafram, D-9 (A) yük yolu, N&C Tablo 1 × tributary rüzgâr (+W, her iki eksen), N&C Denk. 1–4; g9 raporlanır (eşik 14 mm; eskalasyon kuralı §5.4).
2. **Duyarlılıklar (ek materyal; ana seri değil):** W × {0,5; 1,0; 1,5}; EDB rüzgâr vektörü (Wx 56,10; Wy 67,29 kN); net basınç; D ± %10 ve birim ağırlık (25 ↔ 23,563 kN/m³); D-9 seçenek B (tek yönlü) ve tezin yük yolu (tek taraflı, %75); diyaframsız varyant; ACI Tablo 5.3.1 W = 1,0; ±W; EI ± %5; lifsiz tam kutu (kiriş fc' 25–40); fiyat taraması 90 → 0 TL/kg (5–6 nokta).
3. **Lif = 0 riski:** lifli senaryoda lif = 0 koşu oranı raporlanır (Ö1 Faz 3c: 173/180; Ö3'te gravite/sehim ve Av,min belirleyici olabilir); "lif ekonomik/pahalı" ve "lifli ≥ lifsiz" yasak; lif yalnız pozitifse (ve kaç koşuda) betimsel.
4. **Çıkış kuralı (şimdi yazıldı, post-hoc olmasın):** V0d + pilot sonrası (a) **kutu fizibilitesi yoksa** (kutu içi tüm kısıtları sağlayan çözüm bulunamıyorsa) veya (b) **toplam süre 6 haftayı aşıyorsa** (kod + V1/V2-a + pilot + kampanya, IA onayından itibaren; pilotla güncellenir) Ö3 makaleden **ek materyale** taşınır; post-hoc kutu genişletme yok (yalnız yeni, etiketli seri).
5. **Rol ve dil:** Ö3 makalede **ikincil** örnek ("3B yerçekimi + rüzgâr, deprem yok"); kaynaktan yalnız geometri, yük büyüklükleri, kesit aralığı, grup yapısı; sonuçlar yalnız bizim modelimizle; N&C ile sayısal kıyas ve tezin Ö3 tasarım sonuçlarının raporlanması/kıyası **yok**. Tez bulgusu (DOF kısıtı, orta kirişte tek taraflı yük) makalede **yalnız olgusal ve yöntem düzeyinde**: "model altı serbestlik derecesi etkin olacak biçimde kurulmuştur; sonuçlar yeniden hesaplanmıştır"; "tezin modeli hatalıdır" cümlesi makaleye yazılmaz. Tez (Turan, yıl) kaynak verinin türetildiği çalışma olarak atıf alır. Tezdeki sayıların başka yayında kullanılıp kullanılmadığı ST'ye sorulur; bulgu ST'ye ve IA'ya kanıtla özel iletilir (HANDOFF iç not).
6. **Kural dondurma:** pilottan önce; sonrasında kural eklenmez (Ö1 Faz 3c / Ö2 kuralı).

"""
rep("## 12. Makale yazımı: kapsam ve yapılamaz iddialar", add + "## 12. Makale yazımı: kapsam ve yapılamaz iddialar")

rep("\"rüzgâr varsayımı sonucu etkilemez\" (pilotta ölçülmeden).",
    "\"rüzgâr varsayımı sonucu etkilemez\" (pilotta ölçülmeden); **v0.3 (hakem):** \"tezin modeli hatalıdır / yanlıştır\" (olgusal dil kullanılır), tezin Ö3 tasarım sonuçlarının raporlanması veya kıyası, \"N&C ile aynı yük yolu\" (DOĞRULANAMADI).")

rep("## 15. Revizyon kaydı v0.1 → v0.2",
    "**D-8 turu (2026-11-22):** `Review_Round_Ex3_D8_ic.md` — KOŞULLU ONAY; `Review_Round_Ex3_D8_dis.md` — KÜÇÜK-ORTA REVİZYON (parent tarafından çalıştırıldı). İkisi aynı yönde: D-8 (i), D-2 ana seri tributary, D-3 rijit diyafram, D-9 (A), Ö3 ikincil. **IA onayı yok.**\n\n## 15. Revizyon kaydı v0.1 → v0.2")

s = s.rstrip('\n') + """

## 16. Revizyon kaydı v0.2 → v0.3 (2026-11-22; hakem maddesi → ne yapıldı)

| Madde | Ne yapıldı | Yer | Durum |
|---|---|---|---|
| iç+dış D-8 (i) tam 3B DOF + etkin Wy; tez EDB validasyon aracı değil | öneri olarak işlendi; V2-a kapısı "GetActiveDOF altısı True" | §5.1, §13 D-8 | İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler |
| iç+dış D-2 (ana seri N&C Tablo 1 × tributary; EDB duyarlılık; ön kayıt değişikliği dondurma öncesi) | öneri olarak işlendi; v0.2 "ana seri = EDB" kaydı IA kararına kadar yerinde (Wy için uygulanamaz) | §3.1, §13 D-2 | İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler |
| iç+dış D-3 (rijit diyafram ana; diyaframsız ek materyal; V0b "diyaframsız" önerisinin geri alınması) | öneri olarak işlendi | §5.1, §13 D-3 | İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler |
| iç+dış D-9 yeni (alan koruyan yük A/B) | yeni açık kalem; V0d ile düzeltildi (tez modeli trapez/üçgen, orta kirişte tek taraf) | §3 düzeltme notu, §13 D-9 | İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler |
| iç+dış iddia A (DOF yerçekimini de etkiler) | V0d: DOĞRULANDI | `04_Results/ex3/v0d/V0D_FINDINGS.md` §3 | kanıt (ETABS-DOĞRUDAN) |
| iç+dış iddia B (432 kN yalnız X kirişi yüküyle) | V0d: mekanizma çürütüldü (X trapez + Y üçgen), sayı doğru | V0D §1, §4 | kanıt |
| iç+dış iddia C (alan yükü ≈ %75) | V0d: DOĞRULANDI (Live %75,0; Dead levha %74,6); neden: orta kirişte tek taraf | V0D §2 | kanıt |
| V0d yeni bulgu: çatı Dead çerçeve 11 = 12,000 (diğerleri 13,575); EDB γ = 23,563 | B-2 ve §3 notuna eklendi; ST'ye sorulacak | §13 B-2 | açık |
| iç+dış çıkış kuralı (kutu fizibilitesi yok veya > 6 hafta → ek materyal) | ön kayıt taslağı madde 4 | §11.1 | İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler |
| iç+dış rol (ikincil örnek; tez sonuçları raporlanmaz; olgusal dil; ST atıfı) | ön kayıt taslağı madde 5; yasak listesi | üst, §11.1 | İÇ+DIŞ HAKEM ÖNERİSİ — IA onay bekler |
| iç+dış ön kayıt (duyarlılıklar, lif = 0) | ön kayıt taslağı madde 2–3 | §11.1 | taslak |
| iç iş 5 (kat kuvveti birim testi 49,88 / 59,85 kN) | iş 7b'ye bağlandı (§3.1 rakamları) | §3.1, §9 iş 7b | kodlamada |
| B-5 (ACI 6.4.3, 6.6.4.5.4 A-satırları) | değişmedi | §13 | açık |
"""
open(p, 'w', encoding='utf-8').write(s)
print('ok')
