# -*- coding: utf-8 -*-
"""V2f: Vu iki sutun post-processing (kod degisikligi YOK). FEM istasyon kuvvetlerinden (forces_*.txt; T2 regresyon dokumu) Vu(d) ve uc Vu;
ETABS sabitleriyle (kappa=0,1661; fyt=413,685; phi=0,75; d = h - 60) Av/s hesabi; ETABS Av/s ile (diag_beams_n1_PL0.csv) karsilastirma. n1, E21/E27, G01,G02,G05,G10,G15."""
import csv, os, sys
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
F = os.path.join(ROOT, '04_Results', 'ex3', 'v2e', 'regress', 't2on', 'forces_3_1_3_0_1_1_1_2_0_0_0_1.txt')
D = os.path.join(ROOT, '04_Results', 'ex3', 'v2e', 'etabs', 'n1_PL0', 'diag_beams_n1_PL0.csv')
out = open(os.path.join(ROOT, '04_Results', 'ex3', 'v2f', 'vu', 'VU_TWO_COLUMNS.md'), 'w', encoding='utf-8')
def pr(s=''): out.write(s + '\n'); print(s)
EI = {'E21': 20}   # E27 (BG2) farkli b,h,d: bu betik yalniz BG1 (b=250,h=450)
B, H, COV, FC = 250.0, 450.0, 60.0, 30.0
PHI, KAP, FYT = 0.75, 0.1661, 413.685
d = H - COV
VC = KAP * FC ** 0.5 * B * d / 1000.0   # kN
cur = None; cname = {}; st = {}
for ln in open(F, encoding='utf-8'):
    ln = ln.strip()
    if ln.startswith('combo '):
        p = ln.split(' ', 2); cur = int(p[1]); cname[cur] = p[2]; continue
    t = ln.split(';')
    if len(t) >= 8 and t[1].isdigit() and t[0].isdigit() and int(t[0]) in EI.values():
        st.setdefault((cur, int(t[0])), []).append([float(v) for v in t[2:8]])
def grid(rows):
    x = [0.0]
    for j in range(len(rows) - 1):
        dm = rows[j + 1][5] - rows[j][5]; vb = 0.5 * (rows[j][1] + rows[j + 1][1])
        x.append(x[-1] + (abs(dm / vb) if abs(vb) > 1e-9 else 0.0))
    return x
R = {}
for r in csv.DictReader(open(D, encoding='utf-8-sig'), delimiter=';'):
    if r['state'] != '0': continue
    R.setdefault((r['selected_combo'], r['elem']), []).append(r)
pr('# V2f: Vu iki sütun (ACI d\'de / ETABS uç istasyon); n1, PatLLF 0; post-processing, kod değişikliği YOK\n')
pr('Etiketler: ETABS Av/s = ETABS-DOĞRUDAN; Vu(uç) = FEM istasyon kuvveti (ETABS uç V2 ile aynı, bkz. kontrol sütunu); Vu(d) = FEM kuvvet diyagramının x = d uzaklığına doğrusal enterpolasyonu (ÇIKARIM/FEM; tek eleman, ACI 9.4.3.2 koşullarının sağlandığı varsayımı, program grup zarfı DEĞİL); Av/s formülü V2e §3 (HESAP, ETABS sabitleri). d = 390 mm, b = 250, f\'c = 30. Yalnız ETABS Av/s > Av,min olan uç istasyonlar.\n')
pr('| kombinasyon | eleman | uç | x (m) | ETABS Av/s | formül(Vu uç) / ETABS | formül(Vu d\'de) / ETABS | Vu uç (kN) | Vu d\'de (kN) | d\'de/uç |')
pr('|---|---|---|---|---|---|---|---|---|---|')
ratios_e = []; ratios_d = []
cm = {}
for r in csv.DictReader(open(os.path.join(ROOT, '04_Results', 'ex3', 'v2e', 'etabs', 'n1_PL0', 'combo_map_n1_PL0_G.csv'), encoding='utf-8-sig'), delimiter=';'):
    cm[r['etabs_name']] = int(r['program_index'])
def interp(xs, vs, x):
    for j in range(len(xs) - 1):
        if xs[j] <= x <= xs[j + 1]:
            t = (x - xs[j]) / (xs[j + 1] - xs[j]); return vs[j] + t * (vs[j + 1] - vs[j])
    return None
for (cb, el), rows in sorted(R.items()):
    if el not in EI or cb not in cm: continue
    sr = st[(cm[cb], EI[el])]; xs = grid(sr); L = xs[-1]; print('grid L', cb, el, round(L, 4), file=sys.stderr); vs = [q[1] for q in sr]
    for rr in rows:
        loc = float(rr['loc_m'])
        Lmax = max(float(q['loc_m']) for q in rows)
        if abs(loc) < 1e-9: end = 0; vend = abs(vs[0]); vd = abs(interp(xs, vs, d / 1000.0))
        elif abs(loc - Lmax) < 1e-9: end = 1; vend = abs(vs[-1]); vd = abs(interp(xs, vs, L - d / 1000.0))
        else: continue
        if float(rr['vmin']) != 0 or float(rr['vreq_mm2_per_mm']) <= 0: continue
        ev = float(rr['vreq_mm2_per_mm'])
        if abs(ev - 0.35 * 250 / 420) < 1e-4 or abs(ev - 0.35 * 200 / 420) < 1e-4: continue   # Av,min bolgesi (ETABS 420) kapi disi
        fe = (vend / PHI - VC) / (FYT * d / 1000.0) / 1.0  # kN/(MPa*m) -> mm2/mm: kN / (N/mm2 * mm) = 1000 N/(N/mm) /mm ... Av/s mm2/mm
        fe = (vend * 1000.0 / PHI - VC * 1000.0) / (FYT * d)
        fd = (vd * 1000.0 / PHI - VC * 1000.0) / (FYT * d)
        ratios_e.append(fe / ev); ratios_d.append(fd / ev)
        pr('| %s | %s | %s | %.2f | %.5f | %.5f | %.4f | %.2f | %.2f | %.4f |' % (cb, el, 'I' if end == 0 else 'J', loc, ev, fe / ev, fd / ev, vend, vd, vd / vend))
pr('')
pr('Özet: uç Vu ile formül/ETABS aralığı %.6f–%.6f (n = %d); Vu(d) ile formül/ETABS %.4f–%.4f. Vu(d) sütunu ETABS-uç kuralından düşüktür (ACI d de daha az talep); büyüklük bu tek tasarım/eleman için, genelleme YOK. Grup zarfı (program) bu tabloda yoktur; programın gerçek Av/s değeri grup zarfı ve etriye aralığı yuvarlaması içerir.' % (min(ratios_e), max(ratios_e), len(ratios_e), min(ratios_d), max(ratios_d)))
