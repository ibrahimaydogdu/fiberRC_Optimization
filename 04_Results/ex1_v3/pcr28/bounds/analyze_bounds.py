import csv, collections, statistics as st
d = '04_Results/ex1_v3/pcr28/bounds/'
rows = list(csv.DictReader(open(d + 'bounds_groups.csv', encoding='utf-8')))
assert not any(r['group'] == '' for r in rows)
V = ['BASE', 'VC0', 'GRAV', 'SC', 'ALL']
des = collections.defaultdict(lambda: {v: [] for v in V})
meta = {}
for r in rows:
    des[r['idx']][r['variant']].append(r)
    meta[r['idx']] = r
out = []
print('designs', len(des), 'groups', len(rows) // 5)
summ = {}
for v in V:
    mc, mm, mk = [], [], []
    ng_c = ng_m = ng_k = nd_c = nd_m = nd_k = 0
    worst = (0, None)
    for i, dd in des.items():
        gs = dd[v]
        uc = max(float(g['uConf']) for g in gs)
        um = max(float(g['uMid']) for g in gs)
        ck = max(float(g['crush_g']) for g in gs)
        mc.append(uc); mm.append(um); mk.append(ck)
        ng_c += sum(float(g['uConf']) > 1 for g in gs); ng_m += sum(float(g['uMid']) > 1 for g in gs); ng_k += sum(float(g['crush_g']) > 0 for g in gs)
        nd_c += uc > 1; nd_m += um > 1; nd_k += ck > 0
        if uc > worst[0]:
            w = max(gs, key=lambda g: float(g['uConf']))
            worst = (uc, (meta[i]['file'], w['group']))
    summ[v] = dict(maxc=max(mc), medc=st.median(mc), maxm=max(mm), maxk=max(mk), ndc=nd_c, ndm=nd_m, ndk=nd_k, ngc=ng_c, ngm=ng_m, ngk=ng_k, worst=worst)
    print(v, {k: (round(x, 4) if isinstance(x, float) else x) for k, x in summ[v].items()})
for i, dd in des.items():
    m = meta[i]
    row = [i, m['file'], m['method'], m['fibre'], m['fibreprice']]
    for v in V:
        gs = dd[v]
        row += [max(float(g['uConf']) for g in gs), max(float(g['uMid']) for g in gs), max(float(g['crush_g']) for g in gs)]
    out.append(row)
hdr = ['idx', 'file', 'method', 'fibre', 'fibreprice']
for v in V:
    hdr += [f'uConf_{v}', f'uMid_{v}', f'crush_{v}']
with open(d + 'bounds_per_design.csv', 'w', newline='', encoding='utf-8') as f:
    w = csv.writer(f); w.writerow(hdr); w.writerows(out)
# by fibre
for fb in ('0', '1'):
    for v in ('BASE', 'ALL'):
        xs = [max(float(g['uConf']) for g in des[i][v]) for i in des if meta[i]['fibre'] == fb]
        ys = [max(float(g['uMid']) for g in des[i][v]) for i in des if meta[i]['fibre'] == fb]
        print('fibre', fb, v, 'n', len(xs), 'max uConf', round(max(xs), 4), 'max uMid', round(max(ys), 4))
# best designs
best = {'lifsiz_O1P': 'bto_alldim/plain_A/BTO_plain_fr1.00_run29.csv', 'lifli_F1': 'ato_alldim/fibre_A/ATO_fibre_fr1.00_run17.csv', 'lifli0_run10': 'fibre_price0/fibre_A/BTO_fibre_fr1.00_run10.csv'}
for k, s in best.items():
    for i in des:
        if meta[i]['file'].endswith(s):
            print('BEST', k, 'idx', i, {v: (round(max(float(g['uConf']) for g in des[i][v]), 4), round(max(float(g['uMid']) for g in des[i][v]), 4)) for v in V})
# JT upper bound from jt_offline
jt = list(csv.DictReader(open('04_Results/ex1_v3/jt_offline/jt_offline_863.csv', encoding='utf-8')))
rp = [float(r['ratioP']) for r in jt]; rabc = [float(r['ratioABC']) for r in jt]
err = 0.0212
ub = [x * (1 + err) for x in rabc]
print('JT: n', len(jt), 'max P', max(rp), 'max ABC', max(rabc), 'ABC*(1+err) max', max(ub), 'n>1', sum(u > 1 for u in ub), 'n>0.98', sum(u > 0.98 for u in ub), 'n>0.95', sum(u > 0.95 for u in ub))
mx = max(range(len(jt)), key=lambda k: ub[k]); print('JT worst', jt[mx]['file'], jt[mx]['jointABC'])
# worst per fibre
for fb in ('0', '1'):
    u = [ub[k] for k in range(len(jt)) if jt[k]['fibre'] == fb]; print('JT fibre', fb, max(u), len(u))
with open(d + 'jt_upper_bound_per_design.csv', 'w', newline='', encoding='utf-8') as f:
    w = csv.writer(f); w.writerow(['idx', 'file', 'fibre', 'ratioP', 'ratioABC', 'ratioABC_x1.0212'])
    for k, r in enumerate(jt): w.writerow([r['idx'], r['file'], r['fibre'], r['ratioP'], r['ratioABC'], ub[k]])
