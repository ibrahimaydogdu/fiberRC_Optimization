"""Ex3 kampanya istatistigi (EX3_CAMPAIGN_PREREG.md v0.2 madde 4-5; v0.3 FINAL). Betimsel; ustunluk iddiasi yok.
Birincil olcu: kosu basina en iyi UYGUN maliyet (TL); uygunsuz = +inf (saga sansurlu). Holm ailesi = 3 test (YAKO, BTO, ATO: lifli vs lifsiz).
Capraz yontem karsilastirmasi betimsel (p yok). Kullanim: python -I ex3_campaign_stats.py <out_dir> [rapor.md]"""
import sys, os, re, glob, statistics, collections
from scipy.stats import mannwhitneyu
d = sys.argv[1]; outp = sys.argv[2] if len(sys.argv) > 2 else None
INF = float("inf"); med = statistics.median
def kv(l):
    p = l.split(","); return {p[i]: p[i+1] for i in range(0, len(p)-1, 2)}
R = {}; chk = []; shas = collections.Counter()
for f in sorted(glob.glob(os.path.join(d, "EX3_*.csv"))):
    L = open(f, encoding="utf-8").read().splitlines()
    m = re.match(r"EX3_(\w+?)_(plain|fibre)_fr1\.00_fp90_run(\d+)\.csv", os.path.basename(f))
    meth, sc, run = m.group(1), m.group(2), int(m.group(3))
    shas[L[0]] += 1
    hdr = kv(L[2]); res = kv(L[3])
    fh = next((l for l in L if l.startswith("feasible_history")), "feasible_history,")
    h = [float(t.split(":")[1]) for t in fh.split(",", 1)[1].split(";") if t.strip()]
    best = min(h) if h else INF
    er = next(l for l in L if l.startswith("errors,"))
    fs = next(l for l in L if l.startswith("feas_summary"))
    fsk = kv(fs.split(",", 1)[1])
    xs = next((l for l in L if l.startswith("bestFeasible_x,")), "")
    xv = [int(float(v)) for v in xs.split(",")[1:]] if xs else []
    chk.append((meth, sc, run, int(hdr["FEs"]), int(hdr["seed"]), er, float(hdr["wallSeconds"]), int(fsk["feasibleEvals"]), int(fsk["firstFeasibleFE"]) if fsk["firstFeasibleFE"].lstrip("-").isdigit() else -1))
    R.setdefault((meth, sc), {})[run] = (best, xv, float(hdr["wallSeconds"]))
o = []; P = o.append
P("# Ex3 kampanya analizi (betimsel)\n")
P("Kaynak: `%s` (%d CSV). Birincil olcu: kosu basina en iyi uygun maliyet (TL); uygunsuz kosu +inf. Ustunluk/optimum iddiasi yok.\n" % (d, len(chk)))
P("## 0. Butunluk\n")
P("- Baslik (DLL/ikili SHA satiri) farkli deger sayisi: **%d** (1 olmali)." % len(shas))
P("- FE != 10000 olan kosu: **%d**; errors sayaci != 0 olan: **%d**." % (sum(1 for c in chk if c[3] != 10000), sum(1 for c in chk if not c[5].startswith("errors,count,0"))))
bad = [c for c in chk if c[4] != 5000 + c[2]]
P("- Tohum != 5000+kosu: **%d**." % len(bad))
cnt = collections.Counter((c[0], c[1]) for c in chk)
P("- Hucre basina kosu: " + ", ".join("%s-%s=%d" % (k[0], k[1], v) for k, v in sorted(cnt.items())) + "\n")
P("## 1. Hucre ozeti (TL; En iyi / Medyan / Kotu; ortalama+SS yalniz uygun kosulardan)\n")
P("| Yontem | Senaryo | n | Uygunsuz | En iyi | Medyan | Kotu | Ort. (uygun) | SS (uygun) | Lif>0 kosu | Sure ort. (s) |")
P("|---|---|---|---|---|---|---|---|---|---|---|")
fm = lambda x: "inf" if x == INF else "%.0f" % x
def fibre_pos(xv):  # son 4 degisken lif; bkz. bestFeasible_x (12 + lifli 4)
    return None
for meth in ("YAKO", "BTO", "ATO", "RAND"):
    for sc in ("plain", "fibre"):
        r = R[(meth, sc)]; v = sorted(b for b, _, _ in r.values()); fe = [b for b in v if b < INF]
        mean = statistics.mean(fe) if fe else float("nan"); sd = statistics.stdev(fe) if len(fe) > 1 else float("nan")
        P("| %s | %s | %d | %d | %s | %s | %s | %.0f | %.0f | %s | %.0f |" % (meth, "lifsiz" if sc == "plain" else "lifli", len(v), len(v)-len(fe), fm(v[0]), fm(med(v)), fm(v[-1]), mean, sd, "-", statistics.mean(w for _, _, w in r.values())))
P("\n## 2. Lifli-lifsiz (Holm ailesi = 3: YAKO, BTO, ATO; MWU iki yonlu; A12 = P(lifli < lifsiz))\n")
P("| Yontem | Medyan lifsiz | Medyan lifli | Fark % (lifli-lifsiz)/lifsiz | U p (ham) | Holm p | A12 | Esit (bag) cift |")
P("|---|---|---|---|---|---|---|---|")
rows = []
for meth in ("YAKO", "BTO", "ATO"):
    a = [b for b, _, _ in R[(meth, "plain")].values()]; b_ = [b for b, _, _ in R[(meth, "fibre")].values()]
    p = mannwhitneyu(b_, a, alternative="two-sided").pvalue
    a12 = (sum(1 for x in b_ for y in a if x < y) + 0.5 * sum(1 for x in b_ for y in a if x == y)) / (len(a)*len(b_))
    ties = sum(1 for x in b_ for y in a if x == y)
    rows.append([meth, med(a), med(b_), p, a12, ties])
ps = sorted(r[3] for r in rows); n = len(ps)
holm = {}; prev = 0
for i, pv in enumerate(ps):
    prev = max(prev, min(1.0, (n-i)*pv)); holm[pv] = prev
for meth, ma, mb, p, a12, ties in rows:
    P("| %s | %.0f | %.0f | %+.2f | %.2e | %.2e | %.2f | %d |" % (meth, ma, mb, (mb-ma)/ma*100, p, holm[p], a12, ties))
P("\n## 3. Yontemler arasi (betimsel, p yok): medyan TL ve RAND'a gore fark %\n")
P("| Senaryo | YAKO | BTO | ATO | RAND |")
P("|---|---|---|---|---|")
for sc in ("plain", "fibre"):
    ms = {m: med([b for b, _, _ in R[(m, sc)].values()]) for m in ("YAKO", "BTO", "ATO", "RAND")}
    P("| %s | %s |" % ("lifsiz" if sc == "plain" else "lifli", " | ".join("%.0f (%+.1f%%)" % (ms[m], (ms[m]-ms["RAND"])/ms["RAND"]*100) for m in ("YAKO", "BTO", "ATO", "RAND"))))
txt = "\n".join(o)
print(txt)
if outp: open(outp, "w", encoding="utf-8").write(txt + "\n")
