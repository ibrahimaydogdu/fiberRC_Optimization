"""Ex3 sens2 analizi: ATO lifli, fR x2, lif fiyati {90, 60} TL/kg (10 kosu/hucre; tohum 5001-5010). Betimsel; EK MATERYAL; bulgu degil.
POST-HOC EKLENTI: ex3_sens_stats.py ailesine (4 fiyat x 2 fR) on kayitli degildi; ayri etiketlenir.
Referans: kampanya ATO lifsiz (ayni 10 tohum; maliyet lif fiyatindan bagimsiz). Baglam satirlari: sens/out'tan fR x2 hucreleri (fp40,20,10,0).
Critic Review_sens_critic.md K2-K4: lif>0 kosu sayisi (n/10) ILK sutunlarda; lifsiz referans sifir varyansli -> Mann-Whitney p'leri anlamsiz kucuk
cikabilir, yalniz BILGI; Holm ailesi iki boyutta etiketli (2 = yalniz sens2; 10 = sens(fR x2: 4) + sens2(2) + sens(fR x1: 4) toplam post-hoc aile).
Kullanim: python -I ex3_sens2_stats.py <sens2_out> <sens_out> <campaign_out> [rapor.md]"""
import sys, os, re, glob, statistics
from scipy.stats import mannwhitneyu
s2, s1, cd = sys.argv[1], sys.argv[2], sys.argv[3]
outp = sys.argv[4] if len(sys.argv) > 4 else None
INF = float("inf")
med = statistics.median


def kv(l):
    p = l.split(",")
    return {p[i]: p[i + 1] for i in range(0, len(p) - 1, 2)}


def load(f):
    L = open(f, encoding="utf-8").read().splitlines()
    h = kv(L[2])
    r = kv(L[3])
    fh = next((l for l in L if l.startswith("feasible_history")), "feasible_history,")
    hv = [float(t.split(":")[1]) for t in fh.split(",", 1)[1].split(";") if t.strip()]
    return dict(seed=int(h["seed"]), fes=int(h["FEs"]), fr=float(h["fRscale"]), best=min(hv) if hv else INF,
                fz=r.get("fibreZero") == "True", T=float(r["T"]))


def cells(d):
    out = {}
    for f in sorted(glob.glob(os.path.join(d, "EX3_ATO_fibre_fr*_fp*_run*.csv"))):
        m = re.match(r"EX3_ATO_fibre_fr([\d.]+)_fp(\d+)_run(\d+)\.csv", os.path.basename(f))
        out.setdefault((float(m.group(1)), int(m.group(2))), []).append(load(f))
    return out


new = cells(s2)
ctx = {k: v for k, v in cells(s1).items() if k[0] == 2.0}
allc = {k: v for k, v in cells(s1).items()}
plain = {int(re.search(r"run(\d+)", f).group(1)): load(f) for f in glob.glob(os.path.join(cd, "EX3_ATO_plain_fr1.00_fp90_run*.csv"))}
p10 = [plain[i]["best"] for i in range(1, 11)]
fm = lambda x: "inf" if x == INF else "%.0f" % x


def a12(b):
    return (sum(1 for x in b for y in p10 if x < y) + 0.5 * sum(1 for x in b for y in p10 if x == y)) / (len(b) * len(p10))


def holm(pv_by_key):
    ks = sorted(pv_by_key, key=lambda k: pv_by_key[k])
    n = len(ks)
    prev = 0.0
    out = {}
    for i, k in enumerate(ks):
        prev = max(prev, min(1.0, (n - i) * pv_by_key[k]))
        out[k] = prev
    return out


pv_new = {k: mannwhitneyu([x["best"] for x in v], p10, alternative="two-sided").pvalue for k, v in new.items()} if new else {}
pv_all = {k: mannwhitneyu([x["best"] for x in v], p10, alternative="two-sided").pvalue for k, v in {**allc, **new}.items()}
h2 = holm(pv_new) if pv_new else {}
h10 = holm(pv_all)

o = []
P = o.append
P("# Ex3 sens2: ATO lifli, fR x2 icin lif fiyati 90 ve 60 TL/kg (betimsel; EK MATERYAL; POST-HOC; bulgu degil)\n")
P("Kaynak: `%s` (%d CSV; beklenen 20), baglam `%s`, referans kampanya `%s`. 10 kosu/hucre, tohum 5001-5010, 10 000 FE, ATO, ayni donmus ikili. Bu iki ayar `ex3_sens_stats.py` ailesine ON KAYITLI DEGILDI (post-hoc eklenti); baska duzeye genelleme yok.\n" % (s2, sum(len(v) for v in new.values()), s1, cd))
bad = [(k, x["seed"]) for k, v in new.items() for x in v if x["fes"] != 10000 or x["T"] != 0.0]
errs = glob.glob(os.path.join(s2, "*.ERROR.txt"))
P("Butunluk: FE != 10000 veya uygunsuz kosu: %d; ERROR dosyasi: %d; kosu/hucre: %s.\n" % (len(bad), len(errs), ", ".join("fr%g-fp%d=%d" % (k[0], k[1], len(v)) for k, v in sorted(new.items())) or "KOSU YOK"))
P("Referans: lifsiz ATO ayni 10 tohum medyani **%s** TL (kampanya n=30 medyani %s). Lifsiz referansin 10 kosusu ayni degerde ise varyans sifirdir; Mann-Whitney p'leri BILGI niteligindedir, ana okuma lif>0 kosu sayisi ve medyan farkidir.\n" % (fm(med(p10)), fm(med([x["best"] for x in plain.values()]))))
P("## 1. Hucre ozeti (once n/10; sonra maliyet)\n")
P("| fR | Fiyat TL/kg | n | Lif>0 kosu (n/10) | Lif=0 kosu | Medyan TL | En iyi | Kotu | Medyan vs lifsiz % | A12 (P lifli<lifsiz) | U p (ham) | Holm p (aile 2) | Holm p (aile 10) | Kaynak |")
P("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|")


def row(k, v, src, fam2):
    b = [x["best"] for x in v]
    fz = sum(x["fz"] for x in v)
    return "| x%g | %d | %d | %d/%d | %d | %s | %s | %s | %+.2f | %.2f | %.3g | %s | %.3g | %s |" % (
        k[0], k[1], len(v), len(v) - fz, len(v), fz, fm(med(b)), fm(min(b)), fm(max(b)), (med(b) - med(p10)) / med(p10) * 100, a12(b),
        pv_all[k], ("%.3g" % h2[k]) if fam2 and k in h2 else "-", h10[k], src)


for k in sorted(new, key=lambda k: -k[1]):
    P(row(k, sorted(new[k], key=lambda x: x["seed"]), "sens2 (YENI, post-hoc)", True))
P("\nBaglam (ayni fR x2; onceki `sens/out`, ayni tohumlar, DEGISMEDI):\n")
P("| fR | Fiyat TL/kg | n | Lif>0 kosu (n/10) | Lif=0 kosu | Medyan TL | En iyi | Kotu | Medyan vs lifsiz % | A12 (P lifli<lifsiz) | U p (ham) | Holm p (aile 2) | Holm p (aile 10) | Kaynak |")
P("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|")
for k in sorted(ctx, key=lambda k: -k[1]):
    P(row(k, sorted(ctx[k], key=lambda x: x["seed"]), "sens (onceki)", False))
P("\nAile 10 = sens (8 hucre) + sens2 (2 hucre); onceki rapordaki Holm p (aile 8) bu rapordaki aile-10 degerleriyle ayni degildir; makalede bir aile secilip etiketlenir.\n")
P("## 2. Okuma siniri\n")
P("- 'fR x2 icin esik fiyat', mekanizma (hangi bilesen: x2 fR mi, fp40 mi) veya 'lif ekonomik/pahali' hukmu cikarilmaz; yalniz bu noktalarda ATO'nun buldugu sonuclar raporlanir.")
P("- Fiyat 0 TL/kg kazanc olarak sunulmaz. 90/60 TL/kg ayarlari sabit tek fR x2 noktasindadir; baska fR duzeyine genelleme yok.")
P("- Hucre basina 10 kosu; yalniz ATO; yontemler arasi p verilmez. Lifsiz referans sifir varyansli olabilir (bkz. ustte).")
P("- Sabit-kesit break-even (`price_fr_fixedsection.md`) ile bu arama sonucu ayri tutulur.")
txt = "\n".join(o)
print(txt)
if outp:
    open(outp, "w", encoding="utf-8").write(txt + "\n")
