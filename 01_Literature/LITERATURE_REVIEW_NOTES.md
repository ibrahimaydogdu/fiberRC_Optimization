# LITERATURE_REVIEW_NOTES.md: Giriş (Paper 1) kaynak notları ve boşluk analizi

Hazırlayan: Literature Analyst (Claude), 2026-12-01. Kural: `.agents/rules/anti_hallucination_evidence.md`. Kaynakça ve durumlar: `05_Drafts/Paper1/REFERENCES_ALL.md`. Dış aramalarda proje, firma, kişi adı kullanılmadı; yalnız genel akademik terimler. Bu dosya makale metni değildir.

## 1. Kaynak başına notlar (Giriş atıfları)
- **Kaveh & Sabzi (2011)**: BA düzlem çerçevede HBB-BC ve HPSACO; amaç = beton + kalıp + donatı maliyeti; ACI 318-08. Destek: Giriş §1 (maliyet yapısı, ayrık boyutlar). PDF okundu.
- **Rajeev & Krishnamoorthy (1998), Camp vd. (2003), Govindaraj & Ramasamy (2007), Paya vd. (2008), Akin & Saka (2015), Camp & Huq (2013), Tapao & Cheerarot (2017)**: yalnız Crossref künyesi/başlığı; Giriş §1'de "şu yöntem BA çerçevelere uygulanmıştır" ifadesine destek, başka içerik iddiası yok. PDF alınmadı (özet/başlık düzeyi).
- **Negrin & Chagoyén (2022)**: giriş bölümü "tri-dimensional RC buildings are barely studied"; BBO, 3B çerçeve; maliyet/EE/CO₂. PDF okundu. Destek: §2.
- **Duysak vd. (2023)**: 2B BA çerçeve, çiçek tozlaşma algoritması (başlıktan). Yalnız künye.
- **Maguiña Molina & Olarte Navarro (2026)**: ETABS'e CSi API ile bağlı GA/PSO, 3B BA çerçeve (yayıncı sayfası özeti). Destek: §2 "analiz programına bağlama" ifadesi; makalede "ETABS-OAPI entegrasyonu özgündür" yazılamaz.
- **Güldal vd. (2026)**: Jaya/Rao, ACI 318-25, matris yer değiştirme analizi (Crossref özeti). Destek: §2.
- **ACI 318M-14 R26.4.2.1(a)(11)**: "the Code only addresses ... discontinuous deformed steel fibers in resisting shear" (PDF 460). Destek: §3 (eğilmede lif katkısı ACI dışı).
- **fib (2012) §5.6**: fRj, CMOD1 0,5 / CMOD3 2,5 mm; ikame koşulları fR1k/fLk > 0,4, fR3k/fR1k > 0,5. EN 14651 (CEN 2007): metalik lifli beton, LOP ve artık eğilme çekme dayanımı (katalog). Destek: §3.
- **Meda vd. (2012)**: 7 kiriş, 3 lif içeriği, 2 donatı oranı; yeterli lif göçmeyi ezilmeden çelik kopmasına kaydırır; dönme kapasitesi kaygısı. PDF okundu. Destek: §4.
- **Dancygier & Berkover (2016)**: ρ < %0,5 lifli kirişlerde süneklik oranı kontrole göre %50-80 azalmış. PDF okundu. Destek: §4.
- **Mahmood vd. (2018)**: 6 iki açıklıklı kiriş, 30/60 kg/m³ lif; yük kapasitesi artışı, daha çok çatlak, daha küçük aralık, yeterli dönme. PDF okundu. Destek: §4.
- **Tiberti vd. (2015)**: lifle daha dar ve sık çatlak. **Pająk & Wandzik (2021)**: boyuna donatının bir kısmının geri dönüştürülmüş lifle ikamesi. **Nogales vd. (2025)**: az donatılı sığ SFRC kiriş sünekliği (9 kiriş, `SFRC_BEAM_TESTS.md`). **Colombo vd. (2023)**: MC2020 süneklik, döşeme/sığ kiriş (yalnız başlık). Destek: §4.
- **van Zijl & Mbewe (2013), de Montaignac vd. (2012), Foster & Parvez (2019)**: SFRC eğilme modelleri ve model hatası (Foster: "little work has been undertaken on determining their reliability"). Destek: §5.
- **ÇŞİDB (2026)**: lif 90 TL/kg, C30/37 3 649,35 TL/m³ → 30 kg/m³ × 90 = 2 700 TL/m³ = %73,99 ≈ %74 (hesap: 2 700 / 3 649,35). Destek: §6.
- **Gencturk (2013)**: BA ve ECC çerçeveler, yaşam döngüsü maliyeti, optimizasyon. **Mendiburu Alván vd. (2024)**: tek açıklık/tek kat SFRC portal, SA, 20 kg/m³, ETABS doğrulama (tam metin okundu). **Mergos (2017)**: BA çerçeve, GA, EC8 ve fib MC2010 (lif yok). Destek: §7 boşluk analizi.
- **Karaboga (2005), Simon (2008), Kiran (2015)**: algoritma atıfları. Destek: §8.

## 2. Boşluk analizi (dürüst sonuç)
**Bulunan en yakın çalışmalar:**
1. Mendiburu Alván vd. (2024): SFRC portal çerçeve + SA + lif dozajı (20 kg/m³) + ETABS kontrolü. Kapsam tek açıklık/tek kat (içerme ölçütü), Excel tabanlı, maliyet işçilik hariç, konferans bildirisi; tam metinde (pdftotext) "Model Code", "fib", "RILEM", "CMOD" ve lifsiz karşılaştırmayı gösteren "sin fibra"/"comparaci" ifadeleri bulunmadı; yani lif kapasitesinin hangi modelle hesaplandığı ve lifsiz kıyas yapılıp yapılmadığı metinden çıkarılamadı (yokluk kanıtı değil, belirsizlik).
2. Gencturk (2013): BA vs ECC çerçeve optimizasyonu; malzeme PVA-lifli ECC (çelik lifli beton değil), performans temelli, yaşam döngüsü maliyeti.
3. Mergos (2017): fib MC2010 ile BA çerçeve optimizasyonu; lif yok.

**Taramamızda bulunamadı:** çok katlı (2B/3B) SFRC kirişli çerçevede lif tipi ve dozajının ayrık tasarım değişkeni olduğu, kapasiteyi fib MC2010 ile hesaplayan ve aynı katalog/kısıt/cezayla lifsiz BA tasarımla karşılaştıran çalışma. Bu bir "yoktur" iddiası değil, tarama kapsamında bulunamadığı beyanıdır (Giriş §7 aynı hedge ile yazıldı). "İlk" veya "özgün" sözcüğü kullanılmadı.

**Tarama sınırları:** WebSearch (standart ve extended) ve Crossref bibliyografik sorguları; Scopus/Web of Science, Google Scholar, ScienceDirect tam metin araması yapılmadı (erişim yok). Türkçe literatür (DergiPark, YÖK Tez) yalnız bir Crossref sorgusuyla tarandı; yeterli değildir. IA/ST kurumsal erişimle Scopus/WoS'ta aşağıdaki dizeleri çalıştırmalıdır.

**Kullanılan arama dizeleri (2026-12-01):**
- Crossref `query.bibliographic`: "steel fibre reinforced concrete frame structure optimum design cost fibre volume fraction metaheuristic"; "optimization of fiber reinforced concrete beam cross-section and fiber content minimum cost design code"; "celik lifli betonarme cerceve optimizasyon meta sezgisel maliyet"; "multi-objective optimization steel fibre reinforced concrete structural elements cost carbon fibre dosage"; "structural optimization fibre reinforced concrete frames seismic steel fibers reduced reinforcement cost comparison"; "life cycle cost steel fibre reinforced concrete beams replacing stirrups cost saving optimisation"; "optimum design steel fiber reinforced concrete beams genetic algorithm cost"; "cost optimization of steel fibre reinforced concrete beams flexure shear metaheuristic"; "steel fiber reinforced concrete beams optimum design harmony search"; "reinforced concrete frame optimization ETABS OAPI metaheuristic"; "ETABS API integration optimization reinforced concrete building metaheuristic".
- WebSearch: "steel fiber OR steel fibre reinforced concrete frame structure cost optimization metaheuristic fiber content design variable ETABS" (extended); "optimum design of steel fiber reinforced concrete frame structures metaheuristic cost optimization fibre dosage beams" (extended); "optimization of reinforced concrete beams with steel fibers minimum cost fibre dosage genetic algorithm OR harmony search OR particle swarm fib Model Code" (standard).
- Bu aramalarda çıkan ve incelenen: LACCEI 2024 Paper 724 (bulundu, tam metin okundu); Phan & Van Phan (2026) (Springer; erişilemedi); Güldal vd. (2026); Maguiña Molina & Olarte Navarro (2026); Ezeldin & Hsu (1993, ACI, lifli kiriş kesme+eğilme analizi; optimizasyon içeriği doğrulanamadı, atıf yok).

## 3. Doğrulanamayan veya yanlış çıkan kaynaklar (MakaleMetni.docx Girişi)
- **Mergos (2016)**: MakaleMetni.docx, bu çalışmayı "Fib Model Code 2010 kullanarak lifli betonarme çerçevelerin sismik optimizasyonu" diye anıyor. Doğru künye Mergos (2017), EESD 46(7):1181-1201; PDF'te "fibre/fiber" geçmez, "fib" = Uluslararası Beton Federasyonu, çalışma geleneksel BA'dır. **IA/ST'ye düzeltme gerekir:** bu atıf lifli beton boşluğunu desteklemek için kullanılamaz.
- **Kaveh & Sabzi (2012)** (BB-BC, IJCE 10(3):189-200): Crossref'te bulunamadı; Giriş'te kullanılmadı. Papers/'ta olan Kaveh & Sabzi (2011) kullanıldı.
- **Taerwe & Matthys (2013), Kozak (2013), Gülşan (2019), Casanova vd. (1997), Vandewalle vd. (2003), Afzal vd. (2020), Polizzotto & Rizzo (1987), Butenweg & Thierauf (1998), Fragiadakis vd. (2008), Chen vd. (2021), Venkateshwaran & Tan (2017), Abdelmgeed vd. (2022), Jahjouh vd. (2013), Öztürk vd. (2012)**: bu turda doğrulanmadı, Giriş'e alınmadı. Venkateshwaran, Tan & Li (2017), Struct. Concr. 19(2):352-365 (10.1002/suco.201700030) Crossref'te var, başlık "Residual flexural strengths of steel fiber reinforced concrete with multiple hooked-end fibers"; MakaleMetni.docx'in "Venkateshwaran & Tan, 2017" ve `UNIT_PRICE_EVIDENCE` "Venkateshwaran 2018" atıfıyla eşleşmesi yazarlar ve yıl bakımından DOĞRULANAMADI. Chen (2021) Crossref sorgusunda bulunamadı.
- **Tapao & Cheerarot (2017)**: künye doğrulandı; MakaleMetni.docx'in "Tapao & Cheerarot, 2017" atfı ile uyumlu. **Örnek 3 kaynağı** Tapao değil Negrin & Chagoyén (2022) (MEMORY §3d).

## 4. Yazara sorular
1. MakaleMetni.docx'teki Mergos (2016) cümlesi hangi kaynağa dayanıyordu? Lifli çerçeve optimizasyonu için başka bir kaynak var mı? Yoksa cümle kaldırılmalı.
2. Mendiburu Alván vd. (2024) (konferans, tek açıklık/tek kat) ve Gencturk (2013) (ECC) boşluk paragrafında anılıyor. Bu dürüstlük hakem açısından yararlı; ancak IA bu ayrıntıyı Girişte mi, yoksa Tartışmada mı tutmak ister?
3. Karaboga (2005) için teknik rapor mu (şimdiki hâl), yoksa Karaboga & Basturk (2007, J. Glob. Optim.) mi atıf yapılacak? Structures hakemleri dergi kaynağını tercih edebilir.
4. "AFAD (2018)" yazar adı doğru mu (Yönetmelik künyesi Resmî Gazete 30364 Mükerrer; hazırlayan kurum AFAD mı, İçişleri Bakanlığı mı)? Duysak vd. (2023) bildirisinin dergi versiyonu (RIMNI 2026) atfı için IA kararı gerekir.
5. Türkçe ve İngilizce metinde "Örnek 1-3" tanıtım cümlesi, Yöntem Çizelge 5'teki özelliklerle aynıdır; Örnek 3'ün "2 kat × 3,5 m, 2 × 6 m ve 2 × 5 m" bilgisi Yöntem metninden alındı.
6. Giriş'te fiyat hesabı (30 kg/m³ × 90 TL/kg = 2 700 TL/m³, C30/37'nin %74'ü) girdi veridir, sonuç değil; yine de lif fiyatı ve doz kararı IA'dadır (MEMORY §3d: tedarikçi fiyat yanıtı). Fiyat değişirse bu cümle güncellenir.

## 5. Yeni PDF'ler (Papers/)
- `Mendiburu2024_LACCEI724_SFRC-portal-SA.pdf`: 915 907 bayt, SHA-256 `37d25f248c164cc4850e8cabbf314aa25dc2025bc21239c04f289bdbdc47c3d6`; URL https://laccei.org/LEIRD2024-VirtualEdition/full-papers/Contribution_724_a.pdf.
- `Mergos2017_EESD46-7_authorversion.pdf`: 1 467 680 bayt, SHA-256 `1f878cfd6642a512b99f89a697618d302c35ce43e01dbef81ca20e5bc0140963`; URL https://openaccess.city.ac.uk/id/eprint/15826/1/Mergos_EESD_2016_author_version.pdf (yazar kabul sürümü).
