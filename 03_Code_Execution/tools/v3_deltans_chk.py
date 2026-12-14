"""Program delta_ns (Ex3DeltaNsChk, donmus T3 DLL) <-> ETABS buyutme karsilastirmasi (DELTANS_PREREG.md). ETABS gerekmez.
Kullanim: python -I v3_deltans_chk.py <v3_plan klasoru> <Ex3DeltaNsChk.exe> <cikti_klasoru>"""
import csv, sys, subprocess, os
B, EXE, OUT = sys.argv[1], sys.argv[2], sys.argv[3]
os.makedirs(OUT, exist_ok=True)
cases = {r["id"]: r for r in csv.DictReader(open(B + "/handcalc/etabs_single_column_cases.csv", encoding="utf-8-sig"), delimiter=";")}
SEC = {"300x300": (300.0, 300.0), "350x300": (350.0, 300.0)}  # (b, h); M3: depth=h,width=b ; M2: depth=b,width=h
sets = [("t5", "t5/lu%d", (3, 4, 5), ("3", "4", "6", "8", "20", "21")), ("t5b", "t5b/lu%d", (4, 5), ("10", "11"))]
rows, inp = [], ["key;fc;depth;width;lu_mm;pu_N;betaDns;mA;mB"]
for tag, pat, lus, ids in sets:
    for lu in lus:
        pm = {}
        for line in open("%s/colsingle/%s/etabs_single_col_tables.csv" % (B, pat % lu), encoding="utf-8-sig"):
            p = line.rstrip("\n").split(";")
            if len(p) >= 4 and p[1].startswith("Concrete Column PMM Envelope"):
                v = p[3].split("|"); pm.setdefault(p[0], {})[v[4]] = (float(v[5]), float(v[6]), float(v[7]))
        for i in ids:
            c = cases[i]; b, h = SEC[c["section"].split()[0]]
            P = float(c["P_kN"]); m3 = float(c["M3_kNm(u ekseni, derinlik h)"]); m2 = float(c["M2_kNm(v ekseni, derinlik b)"])
            t, bt = pm[i]["Top"], pm[i]["Bottom"]
            for ax, m, depth, width, k in (("M3", m3, h, b, 1), ("M2", m2, b, h, 2)):
                if m == 0 and not (P == 0): continue
                if m == 0 and P == 0 and ax == "M2": continue
                eb = max(abs(t[k]), abs(bt[k])) / m if m else float("nan")
                key = "%s|%s|%d|%s" % (tag, i, lu, ax)
                inp.append("%s;40;%s;%s;%d;%s;0;0;%s" % (key, depth, width, lu * 1000, P * 1000.0, abs(m) * 1e6 if m else 1.0))
                rows.append((key, tag, i, lu, ax, P, m, eb))
open(OUT + "/deltans_input.csv", "w").write("\n".join(inp) + "\n")
subprocess.run([EXE, OUT + "/deltans_input.csv", OUT + "/deltans_output.csv"], check=True, stdout=subprocess.DEVNULL)
res = {r["key"]: r for r in csv.DictReader(open(OUT + "/deltans_output.csv"), delimiter=";")}
L = ["# Program δns (F-NE / F-NS) ↔ ETABS büyütmesi (2026-12-13; betimsel)", "",
     "Ön kayıt: `DELTANS_PREREG.md` (SHA-256 `%s…`). Araç `Ex3DeltaNsChk` (donmuş T3 DLL; Ex2Model f7207d66…). ETABS büyütmesi = PMM zarfı momenti (Top/Bottom büyüğü) / girilen moment; βdns = 0, fc 40, lu girdi." % os.popen("sha256sum \"%s/DELTANS_PREREG.md\"" % B).read()[:12], "",
     "| vaka | eksen | P kN | lu m | ETABS büyütme | F-NE δ | F-NE sapma % | F-NS δ | lu/r | M1/M2=0 sınırı | not |", "|---|---|---|---|---|---|---|---|---|---|---|"]
ne_ok = ne_n = 0; ns_diff = []
for key, tag, i, lu, ax, P, m, eb in rows:
    r = res[key]; ne = float(r["dns_noexempt"]); ns = float(r["dns_nonsway"])
    if m == 0:
        L.append("| %s | – | %.1f | %d | 1.000 (P=0) | %.4f | – | %.4f | %.1f | %.0f | P = 0: δ = 1 beklenir (bilgi) |" % (i, P, lu, ne, ns, float(r["lu_over_r"]), float(r["nonsway_limit"]))); continue
    dev = (ne - eb) / eb * 100
    note = "SINIR DIŞI (O/S, δ>1,4)" if (i == "11") else ""
    ne_n += 1; ne_ok += abs(dev) <= 0.1
    if ns != ne: ns_diff.append((i, lu, ax))
    L.append("| %s | %s | %.1f | %d | %.4f | %.4f | %+.3f | %.4f | %.1f | %.0f | %s |" % (i, ax, P, lu, eb, ne, dev, ns, float(r["lu_over_r"]), float(r["nonsway_limit"]), note))
L += ["", "**F-NE ≤ %%0,1 ölçütü:** %d/%d hücre. **F-NS (muafiyetli)** F-NE'den farklı olan hücreler (muafiyet devrede, δ = 1): %s." % (ne_ok, ne_n, ", ".join("vaka %s lu %s %s" % x for x in ns_diff) or "yok"),
      "", "Sınır: yalnız bu hücreler (C1/C2, fc 40, βdns = 0, Cm = 1, tek uç momenti); iki taraf aynı ACI 6.6.4.5 formülünü uygular → bağımsız doğrulama değil, uygulama tutarlılık kontrolü. Yasak çıkarımlar: DELTANS_PREREG §4."]
open(OUT + "/DELTANS_SONUC.md", "w", encoding="utf-8").write("\n".join(L) + "\n")
print("\n".join(L))
