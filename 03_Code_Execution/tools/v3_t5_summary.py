"""T5 (narin kolon, delta_ns) ETABS turu: betimsel ozet. Kullanim: python -I v3_t5_summary.py <v3_plan klasoru> <cikti.md>. ETABS gerekmez."""
import csv, sys, os
B, out = sys.argv[1], sys.argv[2]
cases = {r["id"]: r for r in csv.DictReader(open(B + "/handcalc/etabs_single_column_cases.csv", encoding="utf-8-sig"), delimiter=";")}
ref = {r["id"]: r for r in csv.DictReader(open(B + "/colsingle/full/etabs_single_col_results.csv", encoding="utf-8-sig"), delimiter=";")}
L = ["# T5 (narin kolon) ETABS turu: betimsel özet (2026-12-13)", "",
     "Kaynak: `colsingle/t5/lu3,lu4,lu5` (IA, 2026-12-08 16:17–16:25, ETABS 22.6.0.4035). Büyütme = ETABS PMM zarfı momenti (Top/Bottom büyüğü) / girilen moment; ETABS D/C = `etabs_ratio_R`; lu = 1 m referansı `colsingle/full` (vaka 4, 6, 8, 20, 21: kısa kolon, δns payı ≈ %0–1,2).",
     "Yorum yasağı: sonuç görüldükten sonra yazılmıştır; 'beklentiyle uyuştu' denmez (V3_HANDCALC_REPORT §6b). Betimseldir; havuzlanmış hüküm yok.", "",
     "| vaka | tür | P kN | M3 gir | M2 gir | lu m | büyütme M3 | büyütme M2 | diğer eksen PMM momenti (e_min·δ; vaka 21'de M3, diğerlerinde M2) kN·m | ETABS D/C | D/C lu=1 m |", "|---|---|---|---|---|---|---|---|---|---|---|"]
for lu in (3, 4, 5):
    pm = {}
    for line in open("%s/colsingle/t5/lu%d/etabs_single_col_tables.csv" % (B, lu), encoding="utf-8-sig"):
        p = line.rstrip("\n").split(";")
        if len(p) >= 4 and p[1].startswith("Concrete Column PMM Envelope"):
            v = p[3].split("|"); pm.setdefault(p[0], {})[v[4]] = (float(v[5]), float(v[6]), float(v[7]))
    res = {r["id"]: r for r in csv.DictReader(open("%s/colsingle/t5/lu%d/etabs_single_col_results.csv" % (B, lu), encoding="utf-8-sig"), delimiter=";")}
    for i in ("3", "4", "6", "8", "20", "21"):
        c = cases[i]; m3 = float(c["M3_kNm(u ekseni, derinlik h)"]); m2 = float(c["M2_kNm(v ekseni, derinlik b)"]); P = float(c["P_kN"])
        t, b = pm[i]["Top"], pm[i]["Bottom"]
        a3 = "%.3f" % (max(abs(t[1]), abs(b[1])) / m3) if m3 else "–"; a2 = "%.3f" % (max(abs(t[2]), abs(b[2])) / m2) if m2 else "–"
        mm = "%.2f" % max(abs(t[2]), abs(b[2])) if (m2 == 0 and m3 > 0) else ("%.2f" % max(abs(t[1]), abs(b[1])) if (m3 == 0 and m2 > 0) else "–")
        L.append("| %s | %s | %.1f | %.2f | %.2f | %d | %s | %s | %s | %.4f | %s |" % (i, c["case"].split()[0], P, m3, m2, lu, a3, a2, mm, float(res[i]["etabs_ratio_R"]), ("%.4f" % float(ref[i]["etabs_ratio_R"])) if i in ref else "–"))
L += ["", "Gözlemler (betimsel): (1) P = 0 vakasında (3) büyütme 1,000 ve D/C lu'dan bağımsız (0,50429). (2) Diğer vakalarda büyütme lu ile artar; en büyüğü P = 369–422 kN vakalarında lu = 5 m'de 1,13–1,18. (3) Tek eksenli M3 vakalarında ETABS'in PMM zarfında ikinci eksende moment görünür (vaka 4: 9,47 / 9,92 / 10,58 kN·m; P·e_min = 8,94 kN·m'ın δns ile büyütülmüş hali), yani δns e_min momentine de uygulanıyor. (4) Küme düşük P/Pc'lidir (δ ≤ ≈1,2); δns'nin hızlandığı bölge (P/0,75Pc ≥ 0,5) ve D/C > 1 bu turda sınanmadı. (5) önceki Critic turunun (`Review_v3_cleanroom_t5_critic.md` B1; sonuç görüldükten sonra yazılmış, bu yüzden post-hoc) formül hesabı vaka 4 için (δ ≈ 1,06 / 1,10 / 1,18; βdns = 0) bu tablodaki 1,059 / 1,110 / 1,184 ile aynı mertebededir; karşılaştırma sonuç görüldükten sonradır, 'formülle tutarlı' hükmü sonraki ön kayıtlı tura (vaka 11, T9) bırakılır."]
open(out, "w", encoding="utf-8").write("\n".join(L) + "\n")
