"""Ex3 duyarlilik analizi (ATO lifli; fR olcegi x lif fiyati; 10 kosu/hucre; tohum 5001-5010). Betimsel; ustunluk/optimum iddiasi yok.
Referans: kampanya ATO lifsiz (30 kosu; maliyet lif fiyatindan bagimsiz) ve kampanya ATO lifli fp90 fr1.00 (30 kosu).
Holm ailesi = 8 test (her duyarlilik hucresi vs ayni 10 tohumlu lifsiz ATO kosulari; MWU iki yonlu).
Kullanim: python -I ex3_sens_stats.py <sens_out> <campaign_out> [rapor.md]"""
import sys, os, re, glob, statistics
from scipy.stats import mannwhitneyu
sd, cd = sys.argv[1], sys.argv[2]; outp = sys.argv[3] if len(sys.argv) > 3 else None
INF = float("inf"); med = statistics.median
def kv(l):
    p = l.split(","); return {p[i]: p[i+1] for i in range(0, len(p)-1, 2)}
def load(f):
    L = open(f, encoding="utf-8").read().splitlines()
    h = kv(L[2]); r = kv(L[3])
    fh = next((l for l in L if l.startswith("feasible_history")), "feasible_history,")
    hv = [float(t.split(":")[1]) for t in fh.split(",", 1)[1].split(";") if t.strip()]
    return dict(seed=int(h["seed"]), fes=int(h["FEs"]), price=float(h["fibreprice"]) if "fibreprice" in h else None,
                fr=float(h["fRscale"]), best=min(hv) if hv else INF, fz=r.get("fibreZero") == "True", T=float(r["T"]))
sens = {}
for f in sorted(glob.glob(os.path.join(sd, "EX3_ATO_fibre_fr*_fp*_run*.csv"))):
    m = re.match(r"EX3_ATO_fibre_fr([\d.]+)_fp(\d+)_run(\d+)\.csv", os.path.basename(f))
    sens.setdefault((float(m.group(1)), int(m.group(2))), []).append(load(f))
plain = {int(re.search(r"run(\d+)", f).group(1)): load(f) for f in glob.glob(os.path.join(cd, "EX3_ATO_plain_fr1.00_fp90_run*.csv"))}
fib90 = {int(re.search(r"run(\d+)", f).group(1)): load(f) for f in glob.glob(os.path.join(cd, "EX3_ATO_fibre_fr1.00_fp90_run*.csv"))}
fm = lambda x: "inf" if x == INF else "%.0f" % x
o = []; P = o.append
P("# Ex3 duyarlilik analizi: ATO lifli, fR olcegi x lif fiyati (betimsel; EK MATERYAL, bulgu degil)\n")
P("Kaynak: `%s` (%d CSV) ve kampanya `%s`. 10 kosu/hucre, tohum 5001-5010 (kampanya kosu 1-10 ile ayni tohumlar), 10 000 FE, ATO. Yalnizca bu iki fR olcegi ve dort fiyat; baska duzeye genelleme yok.\n" % (sd, sum(len(v) for v in sens.values()), cd))
bad = [(k, x["seed"]) for k, v in sens.items() for x in v if x["fes"] != 10000 or x["T"] != 0.0]
P("Butunluk: FE != 10000 veya uygunsuz kosu: %d. Kosu sayisi/hucre: %s.\n" % (len(bad), ", ".join("fr%g-fp%d=%d" % (k[0], k[1], len(v)) for k, v in sorted(sens.items()))))
p10 = [plain[i]["best"] for i in range(1, 11)]; p30 = [x["best"] for x in plain.values()]
f10 = [fib90[i]["best"] for i in range(1, 11)]
P("Referans (kampanya): lifsiz ATO medyan **%s** (n=30), ayni 10 tohum medyani **%s**; lifli fp90 fr1.0 medyan **%s** (n=30), ayni 10 tohum **%s**; lifli fp90'da lif=0 kosu: %d/30.\n" % (fm(med(p30)), fm(med(p10)), fm(med([x["best"] for x in fib90.values()])), fm(med(f10)), sum(x["fz"] for x in fib90.values())))
P("## 1. Hucre ozeti\n")
P("| fR olcegi | Fiyat TL/kg | n | Medyan TL | En iyi | Kotu | Medyan vs lifsiz (ayni 10 tohum) % | Lif=0 kosu | Lif>0 kosu | A12 (P lifli<lifsiz) | U p (ham) | Holm p |")
P("|---|---|---|---|---|---|---|---|---|---|---|---|")
rows = []
for k in sorted(sens, key=lambda k: (k[0], -k[1])):
    v = sorted(sens[k], key=lambda x: x["seed"]); b = [x["best"] for x in v]
    p = mannwhitneyu(b, p10, alternative="two-sided").pvalue
    a12 = (sum(1 for x in b for y in p10 if x < y) + 0.5 * sum(1 for x in b for y in p10 if x == y)) / (len(b) * len(p10))
    rows.append([k, v, b, p, a12])
ps = sorted(r[3] for r in rows); n = len(ps); holm = {}; prev = 0
for i, pv in enumerate(ps): prev = max(prev, min(1.0, (n - i) * pv)); holm[pv] = prev
for k, v, b, p, a12 in rows:
    fz = sum(x["fz"] for x in v)
    P("| x%g | %d | %d | %s | %s | %s | %+.2f | %d | %d | %.2f | %.3g | %.3g |" % (k[0], k[1], len(v), fm(med(b)), fm(min(b)), fm(max(b)), (med(b) - med(p10)) / med(p10) * 100, fz, len(v) - fz, a12, p, holm[p]))
P("\nFiyat 0 TL/kg satirlari: lif maliyetsiz oldugundan lifli uzay lifsiz uzayi kapsar; fark yalniz aramanin lifli degiskenlerle bulabildigini gosterir (ATO 10 000 FE, arama gurultusu dahil).\n")
P("## 2. Okuma siniri\n")
P("- Hucre basina 10 kosu; Holm ailesi 8 test; yontemler arasi p verilmez (yalniz ATO).")
P("- Sabit-kesit break-even (`price_fr_fixedsection.md`) lif maliyetinin dogrusal oldugunu varsayar; burada arama kesiti degistirebilir. Iki sonuc ayri tutulur.")
P("- 'Lif pahali/ekonomik' veya 'lifli >= lifsiz' hukmu bu tablodan cikarilmaz; yalniz bu fiyat/fR noktalarinda ATO'nun buldugu sonuclar raporlanir.")
txt = "\n".join(o); print(txt)
if outp: open(outp, "w", encoding="utf-8").write(txt + "\n")
