# ETABS donatı malzemesi OAPI okuması (O1-P modeli) — kısa not (2026-11-22, ETABS-DOĞRUDAN)
- Okuma: `PropMaterial.GetORebar_1` (ETABS 22, `rebar_material_readback.txt`; kaydedilmiş `ex1_v2c_cracked.EDB`, ayrı oturum).
- R420 (programın tanımı): Fy 420,000 / Fu 500,000 / eFy 462,000 / eFu 550,000 MPa; 4 kiriş grubunda boyuna ve etriye malzemesi R420 (`GetRebarBeam`).
- A615Gr60 (ETABS varsayılan): Fy 413,685 MPa (60 ksi), kolon özelliklerinde atanmış.
- Sonuç: önceki "413,69 MPa fyt eşdeğeri" model malzemesi R420'den gelmiyor; ETABS kesme tasarımı 413,685'e eşdeğer bir değerle çalışıyor gibi (ÇIKARIM; kaynağı OAPI'den okunamadı). "ETABS 60 ksi kullanıyor" yazılmaz. Kayıtlı dosya tasarımdan önceki durumdur (kod okuması ACI 318-19; koşucu tasarımda ACI 318-14 ayarlar).
- Sınırlama: koşucu oturumu içinde okunmadı (koşucu kapalıydı); ayrı bir oturumda aynı EDB açıldı.
