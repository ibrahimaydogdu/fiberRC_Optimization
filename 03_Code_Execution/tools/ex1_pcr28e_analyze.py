# PCR-28e cevrimdisi aciklayici varyant analizi (ETABS yok). Girdi: 04_Results/ex1_v3/open4/pcr28e/*.csv (Ex1B3E412Run ciktilari) + open4/b3_all/*_B3_rows.csv (ETABS-DOGRUDAN VareaE).
# Kullanim: python ex1_pcr28e_analyze.py <repo_kok>
import sys, csv, os, math, statistics as st, re
root = sys.argv[1]
O = os.path.join(root, '04_Results/ex1_v3/open4/pcr28e')
B3 = os.path.join(root, '04_Results/ex1_v3/open4')
SH = os.path.join(root, '04_Results/ex1_v3/shearfix')
AVPROV = 2 * math.pi * 10 * 10 / 4.0  # 157.08 mm2 (2 kol, D10)
VARS = [('V0', 'frozenrule', 'taban: donmus kural (grup ZeroVc, E411 gravite)'),
        ('V1', 'member_E411', '28a kiriş-bazlı ZeroVc, E411'),
        ('V2', 'group_E412env', 'grup ZeroVc, E411+E412 zarfı'),
        ('V3', 'member_E412env', 'kiriş-bazlı ZeroVc, E411+E412 zarfı (aciklayici varyant)')]
def rd(p):
    return list(csv.reader(open(p, encoding='utf-8'), delimiter=','))
def main_rows(p):
    rows = rd(p)[1:]
    return {r[0]: r for r in rows if len(r) >= 13}
def det_rows(p):
    out = {}
    for r in rd(p)[1:]:
        if len(r) < 19: continue
        out.setdefault(r[0], []).append(r)
    return out
def pct(a, b): return (a / b - 1) * 100 if b else float('nan')
def q(v, p):
    v = sorted(v); k = (len(v) - 1) * p; f = math.floor(k); c = min(f + 1, len(v) - 1); return v[f] + (v[c] - v[f]) * (k - f)
L = []; P = L.append
# ---------- 1. regresyon V0 ↔ donmus DLL ----------
fr = main_rows(os.path.join(SH, 'reeval_863_frozen_legacy.csv'))
V = {}
for k, nm, _ in VARS:
    V[k] = dict(main=main_rows(os.path.join(O, f'r863_{k}_{nm}.csv')), det=det_rows(os.path.join(O, f'r863_{k}_{nm}_detail.csv')))
n863 = len(V['V0']['main'])
def strip_group(s):
    return re.sub(r'/z[^/]*', '', s)
bad = 0; badcost = 0
for i, r in V['V0']['main'].items():
    f = fr[i]
    if r[9] != f[9] or r[10] != f[10] or r[12] != f[11]: badcost += 1
    if strip_group(r[13]) != strip_group(f[12]): bad += 1
P('## 1. Regresyon: varyant V0 (E412 kapali, legacy grup kurali, JT legacy) ↔ donmus DLL (FemRcModel c1a95951…; shearfix/reeval_863_frozen_legacy.csv)')
P(f'- {n863} tasarım; maliyet/T/ihlal metni farklı: {badcost}; grup Av/s-SConf-Ve-ezilme metni farklı: {bad} (karşılaştırma: NZero alanı çıkarılarak, "R" biçimli tam sayı karakter karşılaştırması). Beklenen 0/0.')
P('')
# ---------- 2. 863 tasarim etkisi ----------
P('## 2. 863 T = 0 tasarım: maliyet / T / Vc = 0 grubu / Av/s değişimi (taban V0 ↔ varyantlar; ETABS yok)')
P('| varyant | T>0 tasarım | maliyeti değişen tasarım | maliyet Δ (TL) min / medyan / maks | maliyet Δ % maks | SConf değişen grup | seçilen Av/s artan grup | Av/s oranı (V/V0) medyan / %95 / maks | en büyük kullanım (Av_gerek·SConf/157,08) | en büyük ezilme g (C1e) | ezilme g>0 grup |')
P('|---|---|---|---|---|---|---|---|---|---|---|')
base = V['V0']
tot_groups = sum(len(v) for v in base['det'].values())
for k, nm, desc in VARS:
    d = V[k]; dc = []; tpos = 0; nchg = 0
    for i, r in d['main'].items():
        c0 = float(base['main'][i][9]); c1 = float(r[9]); dc.append(c1 - c0)
        if float(r[10]) > 0: tpos += 1
        if abs(c1 - c0) > 1e-6: nchg += 1
    sc = 0; avup = 0; ratios = []; umax = 0; gmax = -9; gpos = 0
    for i, gl in d['det'].items():
        b0 = {g[2]: g for g in base['det'][i]}
        for g in gl:
            b = b0[g[2]]
            if abs(float(g[4]) - float(b[4])) > 1e-9: sc += 1
            a1, a0 = float(g[3]), float(b[3])
            if a1 > a0 * (1 + 1e-9): avup += 1
            ratios.append(a1 / a0)
            umax = max(umax, a1 * float(g[4]) / AVPROV)
            gmax = max(gmax, float(g[5]))
            if float(g[5]) > 0: gpos += 1
    mxp = max(abs(x) for x in dc) / min(float(base['main'][i][9]) for i in base['main']) * 100
    P(f"| {k} {desc} | {tpos}/{len(d['main'])} | {nchg} | {min(dc):.4f} / {st.median(dc):.4f} / {max(dc):.4f} | {mxp:.4f} | {sc}/{tot_groups} | {avup}/{tot_groups} | {st.median(ratios):.3f} / {q(ratios,0.95):.3f} / {max(ratios):.3f} | {umax:.3f} | {gmax:.3f} | {gpos} |")
P('')
# Vc=0 grup sayilari (V0 detail; E411 ve E412 kararlari bagimsiz tanilar)
g411 = g412 = m411 = m412 = mem = 0
chg = 0
byfib = {}
for i, gl in base['det'].items():
    for g in gl:
        z1, z2 = int(g[10]), int(g[11]); g411 += z1; g412 += z2
        m411 += int(g[12]); m412 += int(g[13]); mem += int(g[14])
        if z1 != z2: chg += 1
P('### Vc = 0 kararı (sargı bölgesi; teşhis sütunları, varyanttan bağımsız)')
P(f'- Grup kuralı (grubun en büyük Ve\'li kirişi): E411 gravitesiyle Vc = 0 olan grup {g411}/{tot_groups}; E412 gravitesiyle {g412}/{tot_groups}; kararı farklı olan grup {chg}.')
P(f'- Kiriş kuralı: Vc = 0 olan kiriş (kiriş×tasarım) E411 {m411}/{mem}; E412 {m412}/{mem}.')
P('')
# V0 vs V3 Av/s buyume ve en buyuk grup
P('### Seçilen sargı bölgesi Av/s: varyant / taban oranı, grup düzeyi (n = %d grup)' % tot_groups)
for k, nm, desc in VARS[1:]:
    rr = []
    for i, gl in V[k]['det'].items():
        b0 = {g[2]: g for g in base['det'][i]}
        for g in gl: rr.append(float(g[3]) / float(b0[g[2]][3]))
    P(f'- {k}: min {min(rr):.3f}, %5 {q(rr,.05):.3f}, medyan {st.median(rr):.3f}, %95 {q(rr,.95):.3f}, maks {max(rr):.3f}; >1,5× olan grup {sum(x>1.5 for x in rr)}')
P('')
# SConf'un sLimConf ile baglandigi grup sayisi (taban): SConf == min(d/4,120,150) → SConf degisimi 0 ise.
# ---------- 3. 22 ETABS tasarimi: uretim grup Av/s ↔ ETABS ----------
P('## 3. ETABS\'te analiz edilen 22 tasarım: üretim grup Av/s (varyantlar) ↔ ETABS ham gereksinimi (VareaE; ETABS-DOĞRUDAN, mevcut günlüklerin yeniden okunması)')
names = [r[0] for r in rd(os.path.join(O, 'designs22_list.csv'))[1:]]
codes = names
d22 = {}
for k, nm, _ in VARS:
    d22[k] = dict(main=main_rows(os.path.join(O, f'd22_{k}_{nm}.csv')), det=det_rows(os.path.join(O, f'd22_{k}_{nm}_detail.csv')))
# idx -> kod: idx sirasi liste sirasi (tekrar eden vektor atlanirsa file ile eslestir)
idx_by_code = {}
for i, r in d22['V0']['main'].items(): idx_by_code[r[1]] = i
missing = [c for c in codes if c not in idx_by_code]
P(f'- Tekilleştirme: aynı (lif, fiyat, x) vektörü tekrarlayan tasarım atlanır; eşleşmeyen kod: {missing if missing else "yok"}.')
etabs = {}
for c in codes:
    p = os.path.join(B3, 'b3_all' if c.startswith(('R', 'SC')) else '', f'{c}_B3_rows.csv')
    if not os.path.exists(p): p = os.path.join(B3, f'{c}_B3_rows.csv')
    if not os.path.exists(p): p = os.path.join(B3, 'b3_all', f'{c}_B3_rows.csv')
    etabs[c] = list(csv.DictReader(open(p, encoding='utf-8')))
rowsout = []
P('')
P('Grup düzeyi oran = üretim grup Av/s (seçilen, Av,min tabanlı) / ETABS grup maksimumu (E411 ailesi | E412 ailesi | dört birleşim). Min = tasarım içi en küçük grup oranı. "<0,95" yalnız açıklayıcıdır (kapı eşiği değişmedi, kapı sonucu değildir).')
P('| tasarım | V0 min(E411/E412/4) | V1 min | V2 min | V3 min | V3 grup oranı<0,95 (4 birleşim) | sağlanan Av/s (V0 / V3), mm²/mm | ETABS ham maks (grup maks) | ETABS ham / sağlanan (V0) maks | ETABS ham / sağlanan (V3) maks |')
P('|---|---|---|---|---|---|---|---|---|---|')
allmin = {k: [] for k, _, _ in VARS}
for c in codes:
    if c not in idx_by_code: continue
    i = idx_by_code[c]
    E = etabs[c]
    groups = sorted({r['group'] for r in E})
    em = {}
    for g in groups:
        e411 = max(float(r['etabs']) for r in E if r['group'] == g and r['combo'].startswith('E411'))
        e412 = max(float(r['etabs']) for r in E if r['group'] == g and r['combo'].startswith('E412'))
        em[g] = (e411, e412, max(e411, e412))
    cells = {}; prov = {}; below = 0
    for k, nm, _ in VARS:
        gd = {g[2]: g for g in d22[k]['det'][i]}
        mins = [10, 10, 10];
        for g in groups:
            a = float(gd[g][3]);
            for j in range(3): mins[j] = min(mins[j], a / em[g][j])
        cells[k] = mins; allmin[k].append((c, mins))
        prov[k] = {g: AVPROV / float(gd[g][4]) for g in groups}
        if k == 'V3': below = sum(float(gd[g][3]) / em[g][2] < 0.95 for g in groups)
    emax = max(em[g][2] for g in groups)
    r0 = max(em[g][2] / prov['V0'][g] for g in groups); r3 = max(em[g][2] / prov['V3'][g] for g in groups)
    pv0 = min(prov['V0'].values()); pv3 = min(prov['V3'].values())
    f3 = lambda m: f'{m[0]:.3f}/{m[1]:.3f}/{m[2]:.3f}'
    P(f"| {c} | {f3(cells['V0'])} | {f3(cells['V1'])} | {f3(cells['V2'])} | {f3(cells['V3'])} | {below}/{len(groups)} | min {pv0:.3f} / {pv3:.3f} | {emax:.4f} | {r0:.4f} | {r3:.4f} |")
    rowsout.append([c] + [x for k, _, _ in VARS for x in cells[k]] + [below, len(groups), pv0, pv3, emax, r0, r3])
P('')
P('Özet (22 tasarım; her varyant için tasarım-min oranlarının en küçüğü; sütun sırası E411 / E412 / dört birleşim):')
for k, nm, desc in VARS:
    s = []
    for j in range(3):
        mm = min(allmin[k], key=lambda t: t[1][j]); s.append(f'{mm[1][j]:.3f} ({mm[0]})')
    P(f'- {k}: ' + ' | '.join(s))
with open(os.path.join(O, 'd22_group_ratios.csv'), 'w', newline='', encoding='utf-8') as f:
    w = csv.writer(f); w.writerow(['design'] + [f'{k}_min_{t}' for k, _, _ in VARS for t in ('E411', 'E412', 'E4all')] + ['V3_groups_below_0.95', 'n_groups', 'minProvAvs_V0', 'minProvAvs_V3', 'ETABS_raw_max', 'ETABSraw_over_prov_V0', 'ETABSraw_over_prov_V3'])
    w.writerows(rowsout)
# ---------- 4. kiriş düzeyi (V3 uretim kiriş Av/s ↔ ETABS kiriş zarfi) ----------
P('')
P('## 4. Kiriş düzeyi (açıklayıcı): V3 üretim kiriş Av/s (member_detail; E411 ve E412 gravite zarfı, Av,min tabanlı) ↔ ETABS kiriş Av/s (dört deprem birleşiminin kiriş maksimumu)')
P('Eşleşme anahtarı: kiriş adı. Bu hesap, B3_REPORT §4 (H-ENV; Python el kodu) ile AYNI sorunun üretim-kodu (E412 kopyası) üzerindeki karşılığıdır; ikisi bağımsız değildir.')
P('| tasarım | n kiriş | min(V3/ETABS) | medyan | <0,95 kiriş | B3_REPORT H-ENV kiriş zarfı min (fyt 420) |')
P('|---|---|---|---|---|---|')
hm = {}
for r in rd(os.path.join(B3, 'b3_all', 'b3_metrics.tsv')) if False else []: pass
for ln in open(os.path.join(B3, 'b3_metrics.tsv'), encoding='utf-8').read().split('\n')[1:]:
    t = ln.split('\t')
    if len(t) > 3: hm[t[0]] = t[3]
rb = {}
for c in codes:
    if c not in idx_by_code: continue
    i = idx_by_code[c]
    mem = {}
    for g in d22['V3']['det'][i]:
        for part in g[18].split('|'):
            t = part.split(':'); v = t[1].split('/'); mem[t[0]] = (float(v[2]), float(v[5]))
    E = etabs[c]
    em = {}
    for r in E: em[r['beam']] = max(em.get(r['beam'], 0), float(r['etabs']))
    ra = [max(mem[b]) / em[b] for b in em if b in mem]
    rb[c] = ra
    P(f"| {c} | {len(ra)} | {min(ra):.3f} | {st.median(ra):.3f} | {sum(x<0.95 for x in ra)} | {hm.get(c,'-')} |")
open(os.path.join(O, 'analysis_output.md'), 'w', encoding='utf-8').write('\n'.join(L) + '\n')
print('\n'.join(L))
