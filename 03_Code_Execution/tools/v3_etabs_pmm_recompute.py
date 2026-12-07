"""V3 ETABS tek-kolon turu: talep tarafini (delta_ns, e_min) kapasite tarafindan ayirma (V2f yontemi; Critic kosulu 2).
ETABS'in KENDI PMM zarfi kuvvetleri (Top satiri; delta_ns ve e_min dahil) uzerinde PROGRAM (Ex3ColCap), EL-TANIM ve EL-YUZEY D/C'si yeniden hesaplanir; ETABS D/C ile oranlanir.
ETABS gerekmez. e_min sarmasi: ETABS momentleri zaten >= P*e_min oldugundan with_emin idempotenttir (kontrol asagida sayilir).
Kullanim: python -I v3_etabs_pmm_recompute.py <v3_plan klasoru> <Ex3ColCap.exe>"""
import sys, os, csv, subprocess
BASE, EXE = sys.argv[1], sys.argv[2]
HC = os.path.join(os.path.dirname(os.path.abspath(__file__)), "v3_handcalc_col.py")
src = open(HC, encoding="utf-8").read().split("DESIGNS = [")[0]
sys.argv = ["x", EXE, os.path.join(BASE, "colsingle", "full", "pmm_recompute_tmp")]
ns = {"__name__": "hc"}
exec(compile(src, HC, "exec"), ns)
f = lambda t: float(t.replace(",", "."))
cases = {r["id"]: r for r in csv.DictReader(open(BASE + "/handcalc/etabs_single_column_cases.csv", encoding="utf-8-sig"), delimiter=";")}
res = {r["id"]: r for r in csv.DictReader(open(BASE + "/colsingle/full/etabs_single_col_results.csv", encoding="utf-8-sig"), delimiter=";")}
pmm = {}
for line in open(BASE + "/colsingle/full/etabs_single_col_tables.csv", encoding="utf-8-sig"):
    p = line.rstrip("\n").split(";")
    if len(p) >= 4 and p[1].startswith("Concrete Column PMM Envelope"):
        v = p[3].split("|")
        if v[4] == "Top": pmm[p[0]] = (float(v[5]), abs(float(v[6])), abs(float(v[7])), float(v[9]))
ids = []
for i in cases:
    x = res.get(i)
    try:
        float(x["etabs_ratio_R"]); ok = bool(x["fem_kuvvet_ilk_son(P|M2|M3|P|M2|M3)"]) and i in pmm
    except Exception: ok = False
    if ok: ids.append(i)
tmp = ns["OUT"]; os.makedirs(tmp, exist_ok=True)
inp = os.path.join(tmp, "pmm_input.csv")
with open(inp, "w", encoding="utf-8") as o:
    o.write("design;label;P_kN;MMajor_kNm;MMinor_kNm;etabs_ratio;group\n")
    for i in ids:
        P, a, b_, _ = pmm[i]; o.write("%s;%s;%.4f;%.4f;%.4f;1;%s\n" % (cases[i]["design"], i, P, a, b_, cases[i]["group"]))
out = ns["run_exe"](inp, os.path.join(tmp, "out"))
rows = []; nchg = 0
for k, i in enumerate(ids):
    r = out[k]; assert r["label"] == i and r["group"] == cases[i]["group"]
    s = ns["Sec"](float(r["b"]), float(r["h"]), float(r["fc"]), int(r["nbars"]), float(r["bardia"]))
    P, a, b_, rr = pmm[i]; pu, M3, M2 = P * 1e3, a * 1e6, b_ * 1e6
    prog = float(r["prog_dcr_with_etabs_PM"])
    # e_min idempotans kontrolu
    e3 = pu * (ns["EMIN_BASE"] + 0.03 * s.h); e2 = pu * (ns["EMIN_BASE"] + 0.03 * s.b)
    if M3 < e3 * 0.999 or M2 < e2 * 0.999 and M2 > 0: nchg += 1
    d_def = ns["with_emin"](lambda p, x1, y1: ns["dcr_def"](s, p, x1, y1), pu, M3, M2, s.h, s.b)
    d_srf = ns["with_emin"](lambda p, x1, y1: ns["dcr_surf"](s, p, x1, y1), pu, M3, M2, s.h, s.b)
    e = float(res[i]["etabs_ratio_R"])
    rows.append((i, cases[i]["case"].split()[0], cases[i]["rol"], P, a, b_, e, rr, prog, d_def, d_srf))
    print(i, "E %.4f PMM-oran %.3f | prog %.4f def %.4f yuzey %.4f" % (e, rr, prog, d_def, d_srf), flush=True)
with open(BASE + "/colsingle/full/v3_etabs_pmm_recompute.csv", "w", encoding="utf-8") as o:
    o.write("id;tur;rol;P_kN_PMM;M3_PMM;M2_PMM;etabs_dcr_R;etabs_dcr_PMMtablo;prog_dcr_PMMkuvvet;eltanim_dcr_PMMkuvvet;elyuzey_dcr_PMMkuvvet;ETABS/PROGRAM;ETABS/ELTANIM;ETABS/YUZEY\n")
    for (i, t, ro, P, a, b_, e, rr, pg, d1, d2) in rows:
        o.write("%s;%s;%s;%.3f;%.4f;%.4f;%.5f;%.3f;%.5f;%.5f;%.5f;%.4f;%.4f;%.4f\n" % (i, t, ro, P, a, b_, e, rr, pg, d1, d2, e / pg, e / d1, e / d2))
print("TAMAM", len(rows), "emin-idempotans ihlali (M < P*emin):", nchg)
