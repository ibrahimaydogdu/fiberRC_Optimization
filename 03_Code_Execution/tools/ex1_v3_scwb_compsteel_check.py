"""Ö1 V3 hakem k2 §4.3: ΣMnb için basınç donatısı katkısı kontrolü (ETABS'siz, yalnız elle hesap).
Girdi: O1-P kiriş grubu girdileri (evalonly çıktısından, 04_Results/ex1_v3/O1-P/evalonly_evalonly.txt BEAMGROUP satırları)
       ve followup_etabs/SCWB_separation.csv (ETABS BC oranı, programın ΣMnc'si, ELLE ΣMnb).
Yöntem: (A) programın formülü = tek donatılı AciBeam.Flexure (basınç donatısı ihmal; fy = 420, d = h - 60)
        (B) basınç donatılı, birim şekil değiştirme uygunluğu, d' = 60 mm, fs' = ±fy ile sınırlı:
            B1: C = 0,85 fc b a + As' fs'          (yer değiştiren beton düzeltmesi yok)
            B2: C = 0,85 fc b a + As' (fs' - 0,85 fc)  (yer değiştiren beton düzeltmesi var)
Çalıştırma: python -I 03_Code_Execution/tools/ex1_v3_scwb_compsteel_check.py  (proje kökünden)
Çıktı: 04_Results/ex1_v3/followup_etabs/scwb_comp_steel_rows.csv (stdout özet de yazar)."""
import csv, math, re, statistics, sys

ROOT = "04_Results/ex1_v3/"
EVAL = ROOT + "O1-P/evalonly_evalonly.txt"
SEP = ROOT + "followup_etabs/SCWB_separation.csv"
OUT = ROOT + "followup_etabs/scwb_comp_steel_rows.csv"
FY, ES, ECU, DP = 420.0, 200000.0, 0.003, 60.0


def beta1(fc):
    return 0.85 if fc <= 28 else (0.65 if fc >= 55 else 0.85 - 0.05 * (fc - 28) / 7.0)


def mn_single(b, d, a_s, fc):
    """RcCore.AciBeam.Flexure Mn (N.mm), basınç donatısı ihmal."""
    fs = FY
    cy = a_s * FY / (0.85 * fc * b * beta1(fc))
    if ECU * (d - cy) / cy < FY / ES:
        qa = 0.85 * fc * b * beta1(fc)
        qb = a_s * ES * ECU
        c = (-qb + math.sqrt(qb * qb + 4 * qa * qb * d)) / (2 * qa)
        fs = min(FY, ES * ECU * (d - c) / c)
    a = a_s * fs / (0.85 * fc * b)
    return a_s * fs * (d - a / 2.0)


def mn_double(b, h, a_t, a_c, fc, displaced):
    d = h - DP
    b1 = beta1(fc)

    def force_res(c):
        fs = max(-FY, min(FY, ES * ECU * (d - c) / c))
        fsc = max(-FY, min(FY, ES * ECU * (c - DP) / c))
        a = b1 * c
        cc = 0.85 * fc * b * a + a_c * (fsc - (0.85 * fc if displaced else 0.0))
        return cc - a_t * fs, fs, fsc, a

    lo, hi = 1e-6 * d, h
    for _ in range(200):
        mid = 0.5 * (lo + hi)
        if force_res(mid)[0] > 0:
            hi = mid
        else:
            lo = mid
    c = 0.5 * (lo + hi)
    _, fs, fsc, a = force_res(c)
    m = 0.85 * fc * b * a * (d - a / 2.0) + a_c * (fsc - (0.85 * fc if displaced else 0.0)) * (d - DP)
    return m


groups = {}
for line in open(EVAL, encoding="utf-8", errors="replace"):
    mt = re.match(r"BEAMGROUP (\S+) B=(\d+) H=(\d+) fc=(\d+) AsTop=(\d+) AsBot=(\d+)", line)
    if mt and mt.group(1) not in groups:
        groups[mt.group(1)] = dict(b=float(mt.group(2)), h=float(mt.group(3)), fc=float(mt.group(4)),
                                   top=float(mt.group(5)), bot=float(mt.group(6)))
if len(groups) != 4:
    sys.exit("BEAMGROUP satırları okunamadı: %r" % list(groups))


def mn_pair(g, scale, mode):
    """(MrTop, MrBot) kN.m: tension top / tension bottom."""
    G = groups[g]
    t, bt = G["top"] * scale, G["bot"] * scale
    if mode == "A":
        f = lambda a: mn_single(G["b"], G["h"] - DP, a, G["fc"])
        return f(t) * 1e-6, f(bt) * 1e-6
    disp = mode == "B2"
    return (mn_double(G["b"], G["h"], t, bt, G["fc"], disp) * 1e-6,
            mn_double(G["b"], G["h"], bt, t, G["fc"], disp) * 1e-6)


def sum_mnb(joint, direction, scale, mode):
    i, j, k = int(joint[1]), int(joint[2]), int(joint[3])
    suffix = "S12" if k <= 2 else "S34"
    g = ("Bx_" if direction == 0 else "By_") + suffix
    idx, n = (i, 3) if direction == 0 else (j, 2)
    two = 0 < idx < n
    mt, mb = mn_pair(g, scale, mode)
    return (mt + mb) if two else max(mt, mb), g


rows_out = []
unmatched = 0
with open(SEP, encoding="utf-8-sig") as f:
    rd = list(csv.DictReader(f))
for r in rd:
    joint = r["joint"]
    elle_b = float(r["ELLE_Mb_base"])
    cand = [(abs(sum_mnb(joint, d, 1.0, "A")[0] - elle_b), d) for d in (0, 1)]
    err, d = min(cand)
    if err / elle_b > 0.002:
        unmatched += 1
    a0, g = sum_mnb(joint, d, 1.0, "A")
    a1, _ = sum_mnb(joint, d, 1.2, "A")
    b1_0, _ = sum_mnb(joint, d, 1.0, "B1")
    b1_1, _ = sum_mnb(joint, d, 1.2, "B1")
    b2_0, _ = sum_mnb(joint, d, 1.0, "B2")
    b2_1, _ = sum_mnb(joint, d, 1.2, "B2")
    imp = 1.0 / float(r["impliedBase_over_PROGRAM"])      # beklenen ETABS ΣMnb / ELLE ΣMnb  (ΣMnc_ETABS = ΣMnc_PROGRAM varsayımıyla)
    etabs_scale = 1.0 / float(r["BCratio_scaled_over_base"])   # ΣMnc sabitse ETABS ΣMnb ölçekli/taban
    rows_out.append(dict(joint=joint, dir="xy"[d], group=g, elle_Mb=a0, csv_ELLE=elle_b,
                         comp_over_single_B1=b1_0 / a0, comp_over_single_B2=b2_0 / a0,
                         needed_ETABSMb_over_ELLE=imp,
                         scale_single=a1 / a0, scale_B1=b1_1 / b1_0, scale_B2=b2_1 / b2_0,
                         scale_needed_if_Mc_fixed=etabs_scale))

with open(OUT, "w", newline="", encoding="utf-8") as f:
    w = csv.DictWriter(f, fieldnames=list(rows_out[0].keys()))
    w.writeheader()
    w.writerows(rows_out)


def rng(key, sel=lambda r: True):
    v = [r[key] for r in rows_out if sel(r)]
    return min(v), statistics.median(v), max(v), len(v)


print("kiriş grupları:", groups)
print("eşleşmeyen satır (ELLE_Mb ile |fark| > %0,2):", unmatched, "/", len(rows_out))
for key in ("comp_over_single_B1", "comp_over_single_B2", "needed_ETABSMb_over_ELLE"):
    print(key, "min/medyan/maks/n = %.4f / %.4f / %.4f / %d" % rng(key))
for g in sorted(groups):
    sel = lambda r, g=g: r["group"] == g
    print(g, "B1 %.4f–%.4f  B2 %.4f–%.4f  gerekli %.4f–%.4f  (n=%d)" % (
        rng("comp_over_single_B1", sel)[0], rng("comp_over_single_B1", sel)[2],
        rng("comp_over_single_B2", sel)[0], rng("comp_over_single_B2", sel)[2],
        rng("needed_ETABSMb_over_ELLE", sel)[0], rng("needed_ETABSMb_over_ELLE", sel)[2], rng("joint", sel)[3] if False else len([1 for r in rows_out if sel(r)])))
roof = [r for r in rows_out if r["scale_needed_if_Mc_fixed"] < 0.0 or abs(r["scale_needed_if_Mc_fixed"] - r["scale_single"]) > 0.02]
print("çatı/sapan satır sayısı (gerekli ölçek ELLE ölçeğinden > 0,02 farklı):", len(roof))
for r in roof:
    print("  %s %s %s  ölçek: tek %.4f  B1 %.4f  B2 %.4f  gerekli (ΣMnc sabit) %.4f" % (
        r["joint"], r["dir"], r["group"], r["scale_single"], r["scale_B1"], r["scale_B2"], r["scale_needed_if_Mc_fixed"]))

# Kalan fark: ETABS ΣMnb = basınç donatılı Mn (B1/B2) varsayılırsa ima edilen ETABS ΣMnc / PROGRAM ΣMnc
# (ima edilen ΣMnc_ETABS = ETABS oranı x ΣMnb_ETABS; taban/PROGRAM = impliedBase_over_PROGRAM x (ΣMnb_B / ΣMnb_ELLE))
res1, res2 = [], []
for r, s in zip(rows_out, rd):
    k = float(s["impliedBase_over_PROGRAM"])
    res1.append(k * r["comp_over_single_B1"])
    res2.append(k * r["comp_over_single_B2"])
print("ima edilen ETABS ΣMnc / PROGRAM ΣMnc, ETABS ΣMnb = tek donatılı ELLE (taban): min/medyan/maks = %.4f / %.4f / %.4f" % (
    min(float(s["impliedBase_over_PROGRAM"]) for s in rd), statistics.median(float(s["impliedBase_over_PROGRAM"]) for s in rd), max(float(s["impliedBase_over_PROGRAM"]) for s in rd)))
for nm, v in (("B1", res1), ("B2", res2)):
    print("ima edilen ETABS ΣMnc / PROGRAM ΣMnc, ETABS ΣMnb = %s: min/medyan/maks = %.4f / %.4f / %.4f ; satır sayısı <0,99: %d, >1,01: %d, |1-x|<=0,01: %d / %d" % (
        nm, min(v), statistics.median(v), max(v), sum(1 for x in v if x < 0.99), sum(1 for x in v if x > 1.01), sum(1 for x in v if abs(1 - x) <= 0.01), len(v)))
