# -*- coding: utf-8 -*-
"""V2f: V2E_REPORT ozet maddelerinin ham CSV ile yeniden kontrolu (FEM/ETABS ciktisi okunur; yeni ETABS yok)."""
import csv, os, collections
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
E = os.path.join(ROOT, '04_Results', 'ex3', 'v2e', 'etabs')
def load(t):
    return list(csv.DictReader(open(os.path.join(E, 'n1_' + t, 'diag_beams_n1_%s.csv' % t), encoding='utf-8-sig'), delimiter=';'))
tags = ['PL0', 'PL025', 'PL035', 'PL04', 'PL05', 'PL075', 'PL1']
D = {t: load(t) for t in tags}
print('## kombinasyon kumeleri (state 0)')
for t in tags:
    print(t, sorted(set(r['selected_combo'] for r in D[t] if r['state'] == '0')), 'n_rows', len([r for r in D[t] if r['state'] == '0']))
def key(r): return (r['selected_combo'], r['elem'], r['loc_m'])
base = {key(r): r for r in D['PL0'] if r['state'] == '0'}
print('\n## PL0 ile karsilastirma: ortak anahtar sayisi, Av/s (vreq) degisen, ust yuz (topreq) degisen, alt yuz (botreq) degisen')
for t in tags[1:]:
    cur = {key(r): r for r in D[t] if r['state'] == '0'}
    common = [k for k in cur if k in base]
    dv = [k for k in common if abs(float(cur[k]['vreq_mm2_per_mm']) - float(base[k]['vreq_mm2_per_mm'])) > 1e-9]
    dt = [k for k in common if abs(float(cur[k]['topreq_mm2']) - float(base[k]['topreq_mm2'])) > 1e-6]
    db = [k for k in common if abs(float(cur[k]['botreq_mm2']) - float(base[k]['botreq_mm2'])) > 1e-6]
    print(t, 'ortak', len(common), 'only_cur', len(cur) - len(common), 'only_base', len(base) - len(common), 'Av/s_degisen', len(dv), 'ust_degisen', len(dt), 'alt_degisen', len(db))
    if t in ('PL075', 'PL1'):
        for k in dv[:12]: print('   ', k, base[k]['vreq_mm2_per_mm'][:8], '->', cur[k]['vreq_mm2_per_mm'][:8], 'vmin', cur[k]['vmin'][:6])
print('\n## G11/E21 ve G05/E21 alt yuz max, PL0 ... PL1')
for c in ('G11', 'G05', 'G01'):
    for t in tags:
        v = [float(r['botreq_mm2']) for r in D[t] if r['state'] == '0' and r['selected_combo'] == c and r['elem'] == 'E21']
        print(c, t, max(v) if v else '-')
print('\n## alt yuz degisen anahtarlar: PL025 ve PL04 (PL0 ile fark, mm2)')
for t in ('PL025', 'PL04'):
    cur = {key(r): r for r in D[t] if r['state'] == '0'}
    n = 0
    for k in cur:
        if k in base:
            d = float(cur[k]['botreq_mm2']) - float(base[k]['botreq_mm2'])
            if abs(d) > 1e-6:
                n += 1
                if n <= 8: print(t, k, round(float(base[k]['botreq_mm2']), 2), '->', round(float(cur[k]['botreq_mm2']), 2), 'fark', round(d, 3))
    print(t, 'toplam', n)
