"""V3 kapi tablosu SON-ISLEM (Critic Review_V3_gate_critic.md K1-K4). SALT-OKUNUR: v5_gate_table_v2.py ve onun cikti dosyalari DEGISMEZ.
Girdi: <v3_plan dizini>. Uretir: <v3_plan>/gate/V3_GATE_REPORT_POSTPROCESS.md (BULGU DEGIL; etiketli son-islem).
Icerik: (1) yeniden etiketlenmis kapi ozeti, (2) CD3 dagilim tablosu (G, P00; ETABS D/C > 0,3), (3) stdout GATE| kapilari (V4-PREF/COMBO-*),
(4) tabloda OLMAYAN kapilar ve CD2 = URETILMEDI, (5) program maliyeti ve P75 eksik As, (6) stderr/ETABS ERROR satirlari.
Kullanim: python -I v3_gate_postprocess.py <v3_plan dizini>"""
import sys, os, csv, glob, re, statistics, collections, math

root = sys.argv[1]
gd = os.path.join(root, "gate")
ed = os.path.join(root, "etabs")


def rd(p):
    with open(p, encoding="utf-8-sig") as f:
        return list(csv.DictReader(f, delimiter=";"))


def dec(p):
    return open(p, "rb").read().decode("cp1254", errors="replace")


def st(s):
    s = s.strip()
    if s.startswith("KALDI"):
        return "KALDI"
    if s.startswith("GE"):
        return "GECTI"
    if s.startswith("BO"):
        return "BOS-GECIS"
    if s.startswith("B"):
        return "BILGI"
    return s


o = []
P = o.append
P("# V3 kapi tablosu: SON-ISLEM raporu (BULGU DEGIL; Critic + IA onayi bekler)\n")
P("Kaynak: `gate/v5_gate_summary.csv` (dondurulmus `v5_gate_table_v2.py` ciktisi, DEGISMEDI), `etabs/*` ham ciktilar, `gate/inputs/` (FEM-only colnoex/beamvu; ETABS SONRASI uretildi; A sutunu hold-out degil, post-hoc tani). Bu rapor betik ciktisini degistirmez; yalniz etiketleri duzeltir ve eksikleri ayri yazar. Betigin kendi basligindaki 'V3a TASLAK' adi eski betik adidir; bu rapor V3 verisinin son-islemidir.\n")
summ = rd(os.path.join(gd, "v5_gate_summary.csv"))

# ---- 1) yeniden etiket (yalniz P00 karar hucreleri; P75 ayri)
P("## 1. Yeniden etiketlenmis ozet (P00 karar hucreleri)\n")
P("Kural: BOS-GECIS 'GECTI' sayilmaz; CD3 'B' satiri A'nin kopyasidir (ayri kanit degil, atlanir); KESME 'A' (Vu(d)) satiri BILGI; X sutunu BILGI. CD3 'GECTI/KALDI' tek basina ayirt edici degildir (bolum 2).\n")
P("| Tasarim | Kapi | Oturum | Betik durumu | Raporlama etiketi | dolu/bos |")
P("|---|---|---|---|---|---|")
for r in summ:
    d, pat, g, col, sess = r["tasarım"], r["PatLLF"], r["kapı"], r["sütun"], r["oturum"]
    if pat != "P00":
        continue
    if g == "V5-CD3" and not col.startswith("A"):
        continue
    if g == "V5-KESME" and col.startswith("A"):
        continue
    s = st(r["durum"])
    if g == "V5-CD3":
        e = "KALDI: kritik satir ust bant 1,10 asildi; karar agaci = BILGI + sinirlama, program degismez" if s == "KALDI" else "GECTI (yonlu; esleme kaniti DEGIL)"
    elif s == "BOS-GECIS":
        e = "BOS-GECIS (GECTI sayilmaz)"
    elif s == "BILGI":
        e = "BILGI"
    else:
        e = s
    P("| %s | %s | %s | %s | %s | %s/%s |" % (d, g, sess, s, e, r["dolu"], r["boş"]))

P("\nP75 (zorunlu es-lik; karar hucresi DEGIL): betikte ham KALDI gorunen B1/B1b satirlari **BILGI (P75 eksik As)** diye okunur, program/kural ayari yok:\n")
P("| Tasarim | Kapi | Oturum | Betik durumu | Raporlama etiketi |")
P("|---|---|---|---|---|")
for r in summ:
    if r["PatLLF"] == "P75" and r["kapı"] in ("V5-B1 alt", "V5-B1 üst", "V5-B1b") and st(r["durum"]) == "KALDI":
        P("| %s | %s | %s | KALDI | BILGI (P75 eksik As) |" % (r["tasarım"], r["kapı"], r["oturum"]))

# ---- 2) CD3 dagilimi
P("\n## 2. CD3 dagilim tablosu (G oturumu, P00; ETABS D/C > 0,3 satirlari; oran = program(muafiyetsiz, bayrak ACIK) / ETABS)\n")
P("Makalede bu dagilim verilir; '4/5 gecti' denmez. Oranlar program>ETABS yonune (muhafazakar) kaymistir; bunun nedeni ACIK (hipotez, kanitlanmadi).\n")
P("| Tasarim | n | min | medyan | p95 | maks | < 0,95 | > 1,10 | > 1,15 | program>ETABS | kritik satir oran (combo/eleman) | betik durumu |")
P("|---|---|---|---|---|---|---|---|---|---|---|---|")
for k in range(1, 6):
    t = "V3-%d" % k
    cm = rd(os.path.join(ed, t + "_P00", "dc_columns_%s_P00_G.csv" % t))
    cn = rd(os.path.join(gd, "inputs", "colnoex_%s.csv" % t))
    pn = {(r["combo"], r["element"]): float(r["prog_dcr_noexempt"]) for r in cn}
    et = {(r["combo"], r["element"]): float(r["etabs_dcr"]) for r in cm}
    keys = [q for q in et if q in pn and et[q] > 0.3]
    rat = sorted(pn[q] / et[q] for q in keys)
    crit = max(et, key=lambda q: et[q])
    cr = pn[crit] / et[crit]
    p95 = rat[min(len(rat) - 1, int(math.ceil(0.95 * len(rat))) - 1)]
    bs = next(st(r["durum"]) for r in summ if r["tasarım"] == t and r["PatLLF"] == "P00" and r["kapı"] == "V5-CD3" and r["sütun"].startswith("A"))
    P("| %s | %d | %.3f | %.3f | %.3f | %.3f | %d | %d | %d | %d | %.3f (%s/%s) | %s |" % (
        t, len(rat), rat[0], statistics.median(rat), p95, rat[-1],
        sum(x < 0.95 for x in rat), sum(x > 1.10 for x in rat), sum(x > 1.15 for x in rat), sum(x > 1.0 for x in rat), cr, crit[0], crit[1], bs))

# ---- 3) stdout GATE|
P("\n## 3. ETABS oturumu stdout kapilari (`GATE|` satirlari; betik tablosunda yok)\n")
P("| Kapi | GECTI | diger | toplam satir |")
P("|---|---|---|---|")
cnt = collections.defaultdict(collections.Counter)
for f in sorted(glob.glob(os.path.join(ed, "*", "stdout.txt"))):
    for l in dec(f).split(chr(10)):  # splitlines() satiri bozuk karakterde boler
        if l.startswith("GATE|"):
            p = l.split("|")
            # alan ayraci bazi satirlarda ASCII '|' degil; durum, 'tag ' oncesindeki alandan regex ile okunur
            sk = "KALDI" if re.search(r".KALDI.tag ", l) else ("GECTI" if re.search(r".GE.{1,2}T.{1,2}.tag ", l) else "?")
            cnt[p[1]][sk] += 1
for g, c in sorted(cnt.items()):
    P("| %s | %d | %s | %d |" % (g, c.get("GECTI", 0), ", ".join("%s %d" % (k, v) for k, v in c.items() if k != "GECTI") or "-", sum(c.values())))
P("\nBu kapilar kombinasyon tanimi / taban kuvveti / uc kuvvet okumasi farkini sinar (ETABS-FEM); program dogrulamasi degildir.\n")

# ---- 4) eksik kapilar
P("## 4. Tabloda ve stdout'ta BULUNMAYAN kapilar\n")
have = set(r["kapı"].split(" ")[0] for r in summ) | set(cnt)
for g in ("V5-REG", "V5-UNIT", "V5-CD-KAP", "V5-MAX", "V5-DESEN", "V5-CD2", "V5-CD2b", "V5-T-AT", "V5-T-DUY"):
    if g in have:
        P("- %s: tabloda VAR" % g)
    elif g.startswith("V5-CD2"):
        P("- %s: **URETILMEDI** (GATES_V5 §3 ile §11 tutarsiz; betik degistirilmeden ayri etiketli betik gerekir; o zamana dek 'URETILMEDI')" % g)
    else:
        P("- %s: V3 kaniti BULUNAMADI" % g)
tal = [r for r in summ if r["kapı"] == "V5-T-AL"]
P("- V5-T-AL: %s (burulma dolu 0 oldugundan satir uretilmedi)" % ("%d satir" % len(tal) if tal else "satir yok"))

# ---- 5) maliyet ve P75
P("\n## 5. Program maliyeti (ETABS kosusundaki 'PROGRAM: maliyet') ve P75 eksik As\n")
P("| Tasarim | ETABS'e giden program maliyeti TL (lifsiz-esdeger) | PatLLF arg | P75 eksik yuz (G+W) | P75 ust sinir kutle kg |")
P("|---|---|---|---|---|")
for k in range(1, 6):
    t = "V3-%d" % k
    s = dec(os.path.join(ed, t + "_P00", "stdout.txt"))
    m = re.search(r"PROGRAM: maliyet (\d+) TL", s)
    a = re.search(r"PatLLF arg\S*: ([\d.]+)", s)
    r75 = next(r for r in summ if r["tasarım"] == t and r["PatLLF"] == "P75" and r["kapı"].startswith("V5-P75"))
    mm = re.search(r"P75 eksik: (\d+) .{1,4}z, .{1,3} ([\d.]+) kg", r75["ölçülen"])
    P("| %s | %s | %s | %s | %s |" % (t, m.group(1) if m else "?", a.group(1) if a else "?", mm.group(1) if mm else "?", mm.group(2) if mm else "?"))
P("\nETABS lif katkisini okumaz; V3-5 icin V3_SELECTION_RECORD'daki lifli maliyet ile yukaridaki lifsiz-esdeger maliyet FARKLIDIR. P75'te ETABS gerekli As, saglananin ustunde (4 kiris alt yuzu/tasarim); ETABS varsayilan PatLLF degeri DOGRULANAMADI.\n")

# ---- 6) stderr / ERROR
P("## 6. stderr ve ETABS ERROR satirlari\n")
se = collections.Counter(dec(f).strip() for f in glob.glob(os.path.join(ed, "*", "stderr.txt")))
P("- stderr: %d farkli metin; dagilim: %s" % (len(se), "; ".join("%dx '%s'" % (v, k.replace("\n", " / ")) for k, v in se.items())))
er = collections.Counter()
for f in glob.glob(os.path.join(ed, "*", "stdout.txt")):
    for l in dec(f).splitlines():
        if "ETABS ERROR" in l:
            er[l.strip()] += 1
P("- stdout 'ETABS ERROR' satirlari: " + ("; ".join("%dx '%s'" % (v, k) for k, v in er.items()) or "yok") + " (N2 ve n1 kosularinda da ayni satir var; etkisi incelenmedi).")
P("- `.Y_` iletisinin kok nedeni BILINMIYOR; sinirlama cumlesi veya Process Monitor izi gerekir.")

txt = "\n".join(o) + "\n"
open(os.path.join(gd, "V3_GATE_REPORT_POSTPROCESS.md"), "w", encoding="utf-8").write(txt)
print(txt)
