"""V3 V5-CD2 / CD2b SON-ISLEM (Critic Review_V3_gate_critic.md; HANDOFF 206/209'da 'URETILMEDI' olan kapi). SALT-OKUNUR.
v5_gate_table_v2.py ve cikti dosyalari DEGISMEZ; esikler GATES_V5/V4'ten aynen: CD2 = program/ETABS kolon D/C orani, ETABS D/C > 0,02 satirlarinda
min >= 0,95 (agirliksiz); CD2b = ETABS D/C >= 0,5 x oturum kritik ETABS D/C satirlarinda min >= 0,95. Tanimlar v4_gate_table.py satir 190-196 ile ayni.
GATES_V5_DRAFT: 'A sutunu KALDI olabilir (dns muafiyeti); B sutunu >= 0,95 aranir, 0,977 alti artik yazilir' -> 0,977 alti satir sayisi ayri yazilir.
Program sutunlari:
  A = bayrak ACIK (NoNonSwayExemption; colnoex_<tasarim>.csv prog_dcr_noexempt; yalniz G oturumu girdisi var; kolon tarafinda B = A)
  X = muafiyetli (dc_columns prog_dcr; BILGI)
Karar hucresi: A/P00 (G). W oturumunda A girdisi yok -> A/W URETILEMEDI (girdi yok); yalniz X (BILGI) yazilir. P75 BILGI esligi.
Kullanim: python -I v3_cd2_postprocess.py <v3_plan dizini>   -> <v3_plan>/gate/V3_CD2_REPORT.md   (BULGU DEGIL; etiketli son-islem)"""
import sys, os, csv, statistics

root = sys.argv[1]
gd = os.path.join(root, "gate")
ed = os.path.join(root, "etabs")
LO = 0.95
RES = 0.977


def rd(p):
    with open(p, encoding="utf-8-sig") as f:
        return list(csv.DictReader(f, delimiter=";"))


def cd2(et, pr):
    """et, pr: {(combo, element): D/C}; doner: (n2, min2, nlow2, nres2, n2b, min2b, nlow2b, crit, rowmin2)"""
    keys = [k for k in et if k in pr and et[k] > 0.02]
    rat = {k: pr[k] / et[k] for k in keys}
    emax = max(et.values())
    keysb = [k for k in et if k in pr and et[k] >= 0.5 * emax]
    ratb = {k: pr[k] / et[k] for k in keysb}
    m2 = min(rat, key=rat.get)
    mb = min(ratb, key=ratb.get)
    return dict(n=len(rat), mn=rat[m2], at=m2, nlow=sum(v < LO for v in rat.values()), nres=sum(v < RES for v in rat.values()),
                nb=len(ratb), mnb=ratb[mb], atb=mb, nlowb=sum(v < LO for v in ratb.values()), emax=emax, med=statistics.median(rat.values()))


def stat(r, key):
    return "GECTI" if r[key] >= LO else "KALDI"


o = []
P = o.append
P("# V3 V5-CD2 / CD2b son-islem raporu (BULGU DEGIL; Critic + IA onayi bekler)\n")
P("Kaynak: `etabs/<tasarim>_<P00|P75>/dc_columns_*_{G,W}.csv` (etabs_dcr, prog_dcr = X muafiyetli) ve `gate/inputs/colnoex_V3-x.csv` (A, bayrak ACIK; FEM-only, ETABS SONRASI uretildi; hold-out degil). Esikler gevsetilmedi: min >= 0,95; 0,977 alti satir sayisi 'artik' olarak ayri yazilir. Tanimlar `v4_gate_table.py` ile ayni; dondurulmus kapi betigi degismedi.\n")
P("CD2: ETABS D/C > 0,02 satirlari; CD2b: ETABS D/C >= 0,5 x oturum kritik ETABS D/C. Oran = program / ETABS. GATES_V5 notu: A sutununda muafiyet nedeniyle KALDI olabilir; bu 'bilinen sebepli' sayilmaz (sebep ETABS-DOGRUDAN + HESAP ile gosterilmedi).\n")
P("| Tasarim | PatLLF | Oturum | Sutun | CD2 n | CD2 min (combo/eleman) | < 0,95 | < 0,977 | CD2 durum | CD2b n | CD2b min | CD2b < 0,95 | CD2b durum | Rol |")
P("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|")
res = []
for k in range(1, 6):
    t = "V3-%d" % k
    cn = rd(os.path.join(gd, "inputs", "colnoex_%s.csv" % t))
    pa = {(r["combo"], r["element"]): float(r["prog_dcr_noexempt"]) for r in cn}
    for pat in ("P00", "P75"):
        for sess in ("G", "W"):
            cm = rd(os.path.join(ed, "%s_%s" % (t, pat), "dc_columns_%s_%s_%s.csv" % (t, pat, sess)))
            et = {(r["combo"], r["element"]): float(r["etabs_dcr"]) for r in cm}
            px = {(r["combo"], r["element"]): float(r["prog_dcr"]) for r in cm}
            for col, pr in (("A", pa), ("X", px)):
                if col == "A" and sess == "W":
                    P("| %s | %s | W | A | - | - | - | - | URETILEMEDI (A girdisi yalniz G oturumu icin var) | - | - | - | URETILEMEDI | BILGI |" % (t, pat))
                    continue
                r = cd2(et, pr)
                role = "KARAR (A/P00)" if (col == "A" and pat == "P00" and sess == "G") else "BILGI"
                P("| %s | %s | %s | %s | %d | %.3f (%s/%s) | %d | %d | %s | %d | %.3f | %d | %s | %s |" % (
                    t, pat, sess, col, r["n"], r["mn"], r["at"][0], r["at"][1], r["nlow"], r["nres"], stat(r, "mn"), r["nb"], r["mnb"], r["nlowb"], stat(r, "mnb"), role))
                res.append((t, pat, sess, col, r))

P("\n## Karar hucreleri (A/P00, G oturumu)\n")
P("| Tasarim | CD2 min | CD2 durum | CD2b min | CD2b durum | CD2'de < 0,95 satir | ETABS kritik D/C |")
P("|---|---|---|---|---|---|---|")
for t, pat, sess, col, r in res:
    if col == "A" and pat == "P00" and sess == "G":
        P("| %s | %.3f | %s | %.3f | %s | %d | %.4f |" % (t, r["mn"], stat(r, "mn"), r["mnb"], stat(r, "mnb"), r["nlow"], r["emax"]))
n_ok = sum(1 for t, pat, sess, col, r in res if col == "A" and pat == "P00" and sess == "G" and r["mn"] >= LO)
P("\nCD2 (A/P00/G) GECTI sayisi: %d/5; CD2b: %d/5. Bu sayilar tek basina 'program ETABS ile eslesti' demek degildir: CD3 dagilimi (V3_GATE_REPORT_POSTPROCESS bolum 2) ve satir bazli artik birlikte okunur.\n" % (
    n_ok, sum(1 for t, pat, sess, col, r in res if col == "A" and pat == "P00" and sess == "G" and r["mnb"] >= LO)))
P("## Sinirlar\n")
P("- 'CD2 cozuldu' denmez (GATES_V5_DRAFT yasak listesi). KALDI hucreleri sebep gosterilmeden 'muafiyet nedeniyle' diye aciklanmaz.")
P("- W oturumunda A (bayrak ACIK) program degeri girdisi yok; W icin yalniz X (muafiyetli, BILGI).")
P("- P75 satirlari zorunlu esliktir (kolon D/C P00 ile ayni olmasi beklenir); karar hucresi degil.")
txt = "\n".join(o) + "\n"
open(os.path.join(gd, "V3_CD2_REPORT.md"), "w", encoding="utf-8").write(txt)
print(txt)
