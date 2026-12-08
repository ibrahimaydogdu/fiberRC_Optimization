"""V3 ETABS tek-kolon turu: talep tarafini (delta_ns, e_min) kapasite tarafindan ayirma (V2f yontemi; Critic kosulu 2).
ETABS'in KENDI PMM zarfi kuvvetleri (Top satiri; delta_ns ve e_min dahil) uzerinde PROGRAM (Ex3ColCap), EL-TANIM ve EL-YUZEY D/C'si yeniden hesaplanir; ETABS D/C ile oranlanir.
ETABS gerekmez. SURUM 2 (Critic tur 2 K1): EL-TANIM ve EL-YUZEY D/C'si e_min SARMASI OLMADAN dogrudan ETABS PMM kuvvetlerinde hesaplanir (ETABS PMM satiri kritik e_min varyantini zaten tasir; sarma ikinci varyanti ekleyip ETABS'in hesaplamadigi iki eksenli e_min talebi uretiyordu).
PROGRAM sutunu: Ex3ColCap DcrWithEffects'i (e_min her eksende ayri, buyuk varyant) cagirir ve atlanamaz; bu yuzden yalniz iki eksende M >= P*e_min olan 'idempotent' vakalarda gecerlidir; digerlerinde (M < P*e_min olan en az bir eksen; M2 = 0 dahil) PROGRAM yerine EL-TANIM VEKIL olarak yazilir (prog_kaynak sutunu).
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
# SURUM 3 (2026-12-09): gecersiz vaka 68 ve 71 yeniden kosusu (colsingle/rerun_68_71) ayni kayit kurallarıyla eklenir; rerun sonucu full'daki gecersiz satirin yerine gecer.
RERUN = BASE + "/colsingle/rerun_68_71"
if os.path.exists(RERUN + "/etabs_single_col_results.csv"):
    for r_ in csv.DictReader(open(RERUN + "/etabs_single_col_results.csv", encoding="utf-8-sig"), delimiter=";"): res[r_["id"]] = r_
pmm = {}
for tf in [BASE + "/colsingle/full/etabs_single_col_tables.csv", RERUN + "/etabs_single_col_tables.csv"]:
    if not os.path.exists(tf): continue
    for line in open(tf, encoding="utf-8-sig"):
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
    e3 = pu * (ns["EMIN_BASE"] + 0.03 * s.h); e2 = pu * (ns["EMIN_BASE"] + 0.03 * s.b)
    aff = pu > 0 and (M3 < e3 * 0.999 or M2 < e2 * 0.999)     # ColCap'in e_min varyanti ETABS kuvvetini degistirir
    d_def = ns["dcr_def"](s, pu, M3, M2)
    d_srf = ns["dcr_surf"](s, pu, M3, M2)
    if aff: nchg += 1; prog = d_def; kay = "EL-TANIM vekil"
    else: kay = "ColCap"
    e = float(res[i]["etabs_ratio_R"])
    rows.append((i, cases[i]["case"].split()[0], cases[i]["rol"], P, a, b_, e, rr, prog, d_def, d_srf, kay))
    print(i, "E %.4f PMM-oran %.3f | prog %.4f def %.4f yuzey %.4f" % (e, rr, prog, d_def, d_srf), flush=True)
with open(BASE + "/colsingle/full/v3_etabs_pmm_recompute.csv", "w", encoding="utf-8") as o:
    o.write("id;tur;rol;P_kN_PMM;M3_PMM;M2_PMM;etabs_dcr_R;etabs_dcr_PMMtablo;prog_dcr_PMMkuvvet;eltanim_dcr_PMMkuvvet;elyuzey_dcr_PMMkuvvet;ETABS/PROGRAM;ETABS/ELTANIM;ETABS/YUZEY;prog_kaynak\n")
    for (i, t, ro, P, a, b_, e, rr, pg, d1, d2, kay) in rows:
        o.write("%s;%s;%s;%.3f;%.4f;%.4f;%.5f;%.3f;%.5f;%.5f;%.5f;%.4f;%.4f;%.4f;%s\n" % (i, t, ro, P, a, b_, e, rr, pg, d1, d2, e / pg, e / d1, e / d2, kay))
print("TAMAM", len(rows), "ColCap e_min varyantindan etkilenen (PROGRAM yerine EL-TANIM vekil):", nchg)
