# Kiriş As / MinAs dökümü (HANDOFF 199 önerisi 1) — betimsel tanı, Critic + IA onayı bekliyor

Araç: `03_Code_Execution/program_work/Ex3AsDump` (yeni, salt-okunur; program kodu değişmedi; kampanya DLL'leri `Ex3RunnerT3AX/dll`, SHA'lar CSV başlığıyla birebir: Ex3Model 0828f28f…3477, FemRcModel c1a95951…f5a9, RcCore 14f84b75…eef, Ex2Model f7207d66…66bb, FemCore 8da9dfd2…c0c). Derleme `C:\ex3_asdump` altında (Drive yolundaki kesme işareti MSBuild'i bozuyor). Kampanya ayarları: NoNonSwayExemption AÇIK, IncludeDD KAPALI, 90 TL/kg, fR ×1,0. Veri: `asdump_opt.csv`.

Tasarım: kampanya ortak noktası x = 5,0,3,0,1,1,2,1,0,0,0,1 (BG1 550×200, BG2 400×200, C30; lifsiz 456 328,86 TL; bu dökümde yeniden hesap bit-bit aynı maliyeti verdi).

## Bulgu 1: MinAs yönetmiyor (HESAP; hipotez "As = MinAs" çürüdü)
Tüm yüzlerde gerekli donatı (req) MinAs'ın çok üstünde: BG1 üst 961,7 / MinAs 326,7; BG1 alt 612,9; BG2 üst 801,0 / MinAs 226,7; BG2 alt 498,3 mm². `minAs_governs = False` 44/44 satır; AlHalf (burulma) = 0. Yani kiriş donatısı eğilme talebiyle belirleniyor; lifin kazanç sağlayabileceği bölgede.

## Bulgu 2: lif donatıyı azaltıyor ama az (HESAP, sabit kesit)
Lifli aday (iki grupta aynı tip/doz) için gerekli donatı lifsize göre: BG1 üst −%1,9 (20 kg/m³) … −%3,6 (40); BG2 üst −%4,7 … −%8,8; alt yüzlerde −%1,0…−%4,5. Kesit, Mu ve d sabit.

## Bulgu 3: sabit kesitte net maliyet artıyor (HESAP; kampanya optimumu çevresinde tek nokta, aranmış sonuç değil)
Lifsiz bileşenler: beton 65 834, donatı 192 841, kalıp 197 654 TL. Lifli adaylarda donatı tasarrufu 2 577–4 832 TL, lif maliyeti 22 896–45 792 TL; net +20 319 … +40 960 TL (+%4,5…+%9,0). Aynı tabanda break-even lif fiyatı ≈ 9,5–10,8 TL/kg (90 TL/kg'ın ≈ %11–12'si; fR ×1,0, bu kesitte). Mekanizma: kiriş donatısı toplam maliyetin ≈ %42'si ve lif %20'lik donatı azalmasının çok altında (≈ %1–9) donatı azaltıyor; lifin kalıp/beton boyutlarını küçültme etkisi bu tanıda YOK (kesit sabit).

## Yazılabilir / yazılamaz
Yazılabilir: "Kampanya ortak noktasında kiriş donatısı MinAs ile belirlenmiyor (As/MinAs ≈ 2,0–3,5); lif (20–40 kg/m³) gerekli boyuna donatıyı sabit kesitte %1–9 azaltıyor; bu azalma 90 TL/kg lif fiyatında lif maliyetini karşılamıyor (break-even ≈ 10 TL/kg; bu kesit, fR ×1,0)." Yazılamaz: "lif ekonomik değil/işe yaramaz", genel break-even, "optimum"; kesit-küçültme (h, b, beton sınıfı) yolu bu tanıda ölçülmedi; kesit serbest arama bütçesi ile lifli BTO/ATO (lif = 0'a indi) farklı kanıttır. fR ölçeği (×1,5/2,0) ve fiyat duyarlılığı yapılmadı.
