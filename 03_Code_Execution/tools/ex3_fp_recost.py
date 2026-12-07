"""Ex3 sens: arama sonucu tasarimlarin yeniden maliyetlenmesi (Critic Review_sens2_critic.md Konu 2, 'ucretsiz yol'). YENI ARAMA YOK.
Donmus Ex3RunnerT3AX.exe --evalonly ile, sens/out'taki her lifli ATO CSV'sinin 'x' vektoru (arama sonucu en iyi tasarim) TEK degerlendirme ile
yeniden maliyetlenir: kendi fiyatinda (dogrulama: CSV cost ile ayni olmali) ve 0 TL/kg'da (lif disi maliyet + T fiyattan bagimsiz mi kontrolu).
Buradan: lif kutlesi kg = fibre_TL / fiyat; bu TASARIMIN lifsiz referansla (456328,855 TL; kampanya lifsiz ATO medyani) baglanma fiyati
p* = (C_lifsiz - C_lifdisi) / kg. Bu deger yalniz O tasarim icindir (kesit/sinif sabit); aramanin esik fiyati DEGILDIR (fiyat degisince arama
farkli tasarim bulabilir). Betimsel; bulgu degil.
Kullanim: python -I ex3_fp_recost.py <bin_dir> <sens_out> <fr> <fiyat1,fiyat2,...> [rapor.md]   ornek: ... bin_ax sens/out 2.00 40,20,10"""
import sys, os, re, glob, subprocess, tempfile, statistics
bindir, sens, fr = sys.argv[1], sys.argv[2], sys.argv[3]
prices = [int(p) for p in sys.argv[4].split(",")]
outp = sys.argv[5] if len(sys.argv) > 5 else None
EXE = os.path.join(bindir, "Ex3RunnerT3AX.exe")
CPLAIN = 456328.855  # kampanya lifsiz ATO (30/30 kosuda ayni; price_fr_fixedsection.md ve asdump_opt.csv: 456328,86)


def kv(l):
    p = l.split(",")
    return {p[i]: p[i + 1] for i in range(0, len(p) - 1, 2)}


def evalx(x, price):
    with tempfile.NamedTemporaryFile("w", suffix=".txt", delete=False) as t:
        t.write(",".join(map(str, x)))
        tp = t.name
    try:
        r = subprocess.run([EXE, "--evalonly", tp, "--fibre", "1", "--fr", fr, "--fibreprice", str(price), "--noex", "1", "--dd", "0"],
                           capture_output=True, text=True, encoding="cp1254", errors="replace", timeout=300)
    finally:
        os.unlink(tp)
    for l in r.stdout.splitlines():
        if l.startswith("cost_TL,"):
            d = kv(l)
            return dict(cost=float(d["cost_TL"]), T=float(d["T"]), fibre=float(d["fibre"]), other=float(d["concrete"]) + float(d["rebar"]) + float(d["formwork"]))
    raise RuntimeError("cost_TL satiri yok: " + r.stdout[:200] + r.stderr[:200])


o = []
P = o.append
P("# Ex3 sens: arama sonucu tasarimlarin yeniden maliyetlenmesi (YENI ARAMA YOK; betimsel; EK MATERYAL; bulgu degil)\n")
P("Yontem: donmus `Ex3RunnerT3AX.exe --evalonly` (SHA listesi bat'lardakiyle ayni), `--fibre 1 --fr %s --noex 1 --dd 0`. Her CSV'nin `x` vektoru kendi fiyatinda ve 0 TL/kg'da tek degerlendirme ile maliyetlenir. Lifsiz referans %.3f TL. Baglanma fiyati p* = (C_lifsiz - C_lifdisi)/kg, yalniz O sabit tasarim icindir; aramanin esik fiyati DEGILDIR.\n" % (fr, CPLAIN))
P("| fR | Fiyat | Koşu | CSV maliyet | Yeniden maliyet | fark | T | Lif kg | Lif dışı TL (fiyatta) | Lif dışı TL (0 TL/kg) | Lif dışı eşit | Tasarım baglanma p* (TL/kg) | Lifsize göre % (kendi fiyatında) |")
P("|---|---|---|---|---|---|---|---|---|---|---|---|---|")
summ = {}
for pr in prices:
    for f in sorted(glob.glob(os.path.join(sens, "EX3_ATO_fibre_fr%s_fp%d_run*.csv" % (fr, pr)))):
        L = open(f, encoding="utf-8").read().splitlines()
        h = kv(next(l for l in L if l.startswith("method,")))
        fz = kv(next(l for l in L if l.startswith("Fpen,")))
        x = [int(v) for v in next(l for l in L if l.startswith("x,")).split(",")[1:]]
        a = evalx(x, pr)
        z = evalx(x, 0)
        kg = a["fibre"] / pr if pr else float("nan")
        eq = abs(a["other"] - z["other"]) < 0.01 and a["T"] == z["T"]
        pstar = (CPLAIN - a["other"]) / kg if kg > 0 else float("nan")
        csvc = float(fz["cost"])
        P("| x%s | %d | %s | %.4f | %.4f | %+.4f | %g | %.1f | %.2f | %.2f | %s | %s | %+.2f |" % (
            fr, pr, h["run"], csvc, a["cost"], a["cost"] - csvc, a["T"], kg, a["other"], z["other"], "evet" if eq else "HAYIR",
            ("%.2f" % pstar) if kg > 0 else "lif yok", (a["cost"] - CPLAIN) / CPLAIN * 100))
        bfl = next((l for l in L if l.startswith("bestFeasible_x,")), None)
        xeq = bfl is not None and [int(v) for v in bfl.split(",")[1:]] == x
        feas = kv(next(l for l in L if l.startswith("Fpen,"))).get("feasible") == "True"
        summ.setdefault(pr, []).append((kg, pstar, eq, abs(a["cost"] - csvc), xeq and feas))
P("\n## Özet (fiyat basina; koşu medyani/aralık)\n")
P("| Fiyat | n | Lif kg (min–medyan–maks) | Baglanma p* (min–medyan–maks) TL/kg | Lif dışı eşit | maks fark yeniden-CSV TL | x = bestFeasible_x ve feasible |")
P("|---|---|---|---|---|---|---|")
for pr, v in summ.items():
    kgs = [q[0] for q in v if q[0] > 0]
    ps = [q[1] for q in v if q[0] > 0]
    P("| %d | %d | %s | %s | %d/%d | %.4f | %d/%d |" % (pr, len(v), ("%.0f–%.0f–%.0f" % (min(kgs), statistics.median(kgs), max(kgs))) if kgs else "lif yok",
                                                  ("%.1f–%.1f–%.1f" % (min(ps), statistics.median(ps), max(ps))) if ps else "-", sum(q[2] for q in v), len(v), max(q[3] for q in v),
                                                  sum(q[4] for q in v), len(v)))
allp = [q[1] for v in summ.values() for q in v if q[0] > 0]
P("\nAnlamli buyukluk zarftir, medyan degil: **maks p* = %.2f TL/kg** (%d tasarim). Bu, en az bir arama sonucu tasarimin o fiyatta lifsizden ucuz kaldigini gosteren VARLIK kaniti/alt sinirdir; ustten sinir bilgisi vermez. Ayni fiyat ve tohumlarda tasarim cesitliligi var (ornegin fp40'ta bir kosu 168 kg'lik, digerlerinden pahali bir tasarimda kalmis); ATO 10 000 FE sonunda ayni tasarima yakinsamamistir, bu 'optimum' dilini yasak tutar.\n" % (max(allp), len(allp)))
P("## Okuma siniri\n")
P("- Bu tablo YENI ARAMA degildir; yalniz arama sonucu sabit tasarimlarin yeniden maliyetidir. p*, o tasarim kesit/sinif sabitken lifsiz referansla maliyet-esitlik fiyatidir; aramanin esik fiyati, optimum veya 'lif ekonomik/pahali' hukmu degildir.")
P("- 'Lif dışı eşit' sutunu YALNIZ lif disi maliyetin ve T'nin fiyattan bagimsizligini sinar (fiyatta ve 0 TL/kg'da). kg = fibre/fiyat tanimi geregi kg x fiyat dogrusalligini AYRICA sinamaz; HAYIR cikarsa p* kullanilmaz.")
P("- fp0 hucreleri haric: fiyat 0'da kg = fibre/fiyat tanimsiz (p* hesaplanamaz). CPLAIN (456328,855) sabit kodludur (kampanya lifsiz ATO 30/30 ayni deger; asdump_opt.csv 456328,86).")
P("- fR x2 kaynaksiz bir duyarlilik olcegidir; maliyet yalniz program maliyetidir (ETABS dogrulamasi yok); n=10/hucre; fR x1 hesaba alinmadi.")
P("- 'Yeniden maliyet = CSV maliyet' kontrolu donmus ikilinin ayni tasarimi yeniden urettigini gosterir (farklilik varsa DLL/ayar uyumsuzlugu).")
P("- fR x%s ve bu fiyatlar disina genelleme yok; lifsiz referans 456328,855 TL kampanya degeridir." % fr)
txt = "\n".join(o)
sys.stdout.reconfigure(encoding="utf-8")
print(txt)
if outp:
    open(outp, "w", encoding="utf-8").write(txt + "\n")
