"""PCR-30 offline tolerance analysis, v2 (ETABS-free; program/DLL unchanged; replaces nothing: pcr30_tol_offline.py stays as recorded).

Corrections / additions vs v1 (iic Critic item 4):
 * 'marj' = -g where g is the RAW relative constraint value written by Ex1Margins (SCWB: g = 1.2*SumMb/SumMc - 1; JT: g = Ve/Limit - 1; Q: g = Q/0.05 - 1). Verified in Checks.vb lines 19, 115 / Ex1Margins/Program.vb.
 * V3 deviation delta = program/ETABS - 1 is on the RATIO (SCWB: SumMc/SumMb, i.e. the inverse of 1.2*SumMb/SumMc up to the 1.2 factor). The exact tolerance form is therefore
   margin >= delta/(1+delta)  (ETABS pass guaranteed if program ratio >= ETABS limit*(1+delta)); the v1/PCR-30a form  margin >= tol  is the slightly stricter (conservative) form.
   Both forms are reported (FORM_A = margin >= tol [PCR-30a text], FORM_B = margin >= tol/(1+tol) [exact]).
 * Av/s: cost effect is read from avs_tol_per_design.csv (Ex1ShearTol tool); feasibility bound from pcr28/bounds/bounds_groups.csv.
Usage: python pcr30_tol_offline_v2.py <repo_root>
"""
import csv, sys, os, statistics as st

root = sys.argv[1] if len(sys.argv) > 1 else '.'
mar = os.path.join(root, '04_Results/ex1_v3/margins/all_T0_margins.csv')
out = os.path.join(root, '04_Results/ex1_v3/pcr30')
rows = []
for r in csv.reader(open(mar, encoding='utf-8')):
    m = {}
    for c in r[5:]:
        k, v = c.split('=')
        m[k] = float(v)
    rows.append((r[1], float(r[2]), r[3], m))


def run(tols, form):
    res = []
    for fib in ('0', '1'):
        R = [x for x in rows if x[0] == fib]
        base = min(x[1] for x in R)
        thr = {k: (t if form == 'A' else t / (1.0 + t)) for k, t in tols.items()}
        ok = [x for x in R if all(x[3][k] >= t for k, t in thr.items())]
        best = min(x[1] for x in ok) if ok else None
        res.append((fib, len(R), len(ok), base, best))
    return res


scen = [('Taban (tolerans yok)', {})]
for s in (0.01, 0.025, 0.03, 0.05):
    scen.append(('SCWB %g' % s, {'SCWB': s}))
for s in (0.03, 0.05):
    scen.append(('JT %g' % s, {'JS': s}))
for s in (0.0005, 0.005, 0.01, 0.03):
    scen.append(('Q %g' % s, {'Q': s}))
scen.append(('ONERILEN: SCWB 0,03 + JT 0,03 + Q 0,0005', {'SCWB': 0.03, 'JS': 0.03, 'Q': 0.0005}))
scen.append(('SCWB 0,03 + JT 0,03 + Q 0,005', {'SCWB': 0.03, 'JS': 0.03, 'Q': 0.005}))
scen.append(('UST DUYARLILIK: SCWB 0,05 + JT 0,05 + Q 0,01', {'SCWB': 0.05, 'JS': 0.05, 'Q': 0.01}))

lines = ['senaryo,form,fibre,n_kayitli,n_kalan,en_ucuz_taban_TL,en_ucuz_yeni_TL,artis_yuzde']
for name, t in scen:
    for form in ('A', 'B'):
        for fib, n, k, base, best in run(t, form):
            lines.append('%s,%s,%s,%d,%d,%.2f,%s,%s' % (name, form, fib, n, k, base, '' if best is None else '%.2f' % best, '' if best is None else '%.2f' % ((best / base - 1) * 100)))
open(os.path.join(out, 'scwb_js_q_scan.csv'), 'w', encoding='utf-8').write('\n'.join(lines) + '\n')

# Av/s per-design cost effect
av = list(csv.DictReader(open(os.path.join(out, 'avs_tol_per_design.csv'))))
avl = ['varyant,n,n_dCost_pozitif,maks_dCost_TL,maks_dCost_yuzde,medyan_dCost_yuzde,n_C1d_aralik_ihlali_(T>0)']
for k in av[0]:
    if k.startswith('dCost'):
        v = [float(r[k]) for r in av]
        rel = [float(r[k]) / float(r['cost_eval']) * 100 for r in av]
        trip = sum(int(r[k.replace('dCost', 'trip')]) > 0 for r in av)
        avl.append('%s,%d,%d,%.4f,%.6f,%.6f,%d' % (k, len(av), sum(x > 0 for x in v), max(v), max(rel), st.median(rel), trip))
open(os.path.join(out, 'avs_tol_summary.csv'), 'w', encoding='utf-8').write('\n'.join(avl) + '\n')
print('\n'.join(avl))

# Av/s feasibility bound from existing bounds file (member rule 28a/29a copy): u*(1+tol) <= 1  <=>  tol <= 1/u - 1
bg = list(csv.DictReader(open(os.path.join(root, '04_Results/ex1_v3/pcr28/bounds/bounds_groups.csv'))))
bl = ['varyant,u_sargi_maks,u_orta_maks,esik_tol_sargi(1/u-1),esik_tol_orta,n_grup,n_grup_u*(1+0.075)>1_sargi,n_grup_u*(1+0.075)>1_orta,n_grup_u*(1+0.1)>1_sargi']
for var in ('BASE', 'GRAV', 'SC', 'ALL', 'VC0'):
    g = [r for r in bg if r['variant'] == var]
    uc = [float(r['uConf']) for r in g]
    um = [float(r['uMid']) for r in g]
    bl.append('%s,%.4f,%.4f,%.4f,%.4f,%d,%d,%d,%d' % (var, max(uc), max(um), 1 / max(uc) - 1, 1 / max(um) - 1, len(g), sum(u * 1.075 > 1 for u in uc), sum(u * 1.075 > 1 for u in um), sum(u * 1.1 > 1 for u in uc)))
open(os.path.join(out, 'avs_tol_feasibility_bound.csv'), 'w', encoding='utf-8').write('\n'.join(bl) + '\n')
print('\n'.join(bl))

# spacing governance: share of groups where the chosen conf spacing equals the ACI limit (demand does not govern)
b = [r for r in bg if r['variant'] == 'BASE']
lim = sum(1 for r in b if float(r['SConf_mm']) >= min(float(r['d_mm']) / 4, 120.0, 150.0) - 1e-6)
print('BASE groups', len(b), 'sargi araligi ACI ust siniri (min(d/4,120,150)) ile ayni:', lim)
print('SConf dagilimi min', min(float(r['SConf_mm']) for r in b))
