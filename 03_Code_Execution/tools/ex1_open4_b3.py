# Ö1 open4 B3 teşhisi: ETABS-siz, mevcut günlüklerden (BEAMROW + GATE-B) çevrimdışı hesap. Program/kapı/DLL değişmez.
# Kullanım: python ex1_open4_b3.py <console_all.txt> <çıktı_dizini> <kod>
import sys, re, csv, math, statistics as st
log, out, code = sys.argv[1], sys.argv[2], sys.argv[3]
FY, PHI, FYT_ALT = 420.0, 0.75, 413.69
def kv(t, start):
    return {t[i]: t[i+1] for i in range(start, len(t)-1, 2)}
beam, gb = [], {}
for l in open(log, encoding='utf-8'):
    l = l.rstrip('\n')
    if l.startswith('BEAMROW,'):
        t = l.split(','); h = kv(t, 5)
        r = dict(combo=t[1], beam=t[2], group=t[4], cracked=int(h['cracked']))
        for k in ('b','h','fc','dd','ln_mm','AsTopE','AsBotE','VareaE','VminE','AvMinProg','vp_N','vg_N','ve_N','pV','prodVe_N','prodVdy_N','prodVseis_N','prodAvConf'):
            r[k] = float(h[k])
        r['prodZeroVc'] = int(h['prodZeroVc']); beam.append(r)
    elif l.startswith('GATE-B,'):
        t = l.split(','); h = kv(t, 4); gb[(t[1], t[2])] = dict(top=float(h['TopProv']), bot=float(h['BotProv']), vprov=float(h['VprovAvS']), b2b=float(h['B2b']))
seis = [r for r in beam if r['cracked'] == 1]
def mpr(As, b, d, fc, fs=1.25*FY):
    if As <= 0: return 0.0
    a = As*fs/(0.85*fc*b); return As*fs*(d-a/2)
rows = []
for r in seis:
    g = gb[(r['combo'], r['beam'])]
    mp = mpr(g['top'], r['b'], r['dd'], r['fc']) + mpr(g['bot'], r['b'], r['dd'], r['fc'])
    vp = mp/r['ln_mm']; vg = r['vg_N']; ve = vp+vg; E = r['VareaE']; am = r['AvMinProg']; d = r['dd']
    vc = 0.17*math.sqrt(r['fc'])*r['b']*d
    zero = vp >= 0.5*ve
    a_vc0 = max(ve/PHI/(FY*d), am)                            # (i) Vc=0 zorla, Mpr sağlanan As
    a_rule = max(max(ve/PHI-(0 if zero else vc), 0)/(FY*d), am)   # 18.6.5.2 kiriş bazlı (28a mantığı)
    a_rule413 = max(max(ve/PHI-(0 if zero else vc), 0)/(FYT_ALT*d), am)
    vE = E*PHI*FY*d                                            # ETABS ima edilen Ve (Vc=0, fyt=420 varsayımı)
    valid = (E > am*1.02) and zero
    rows.append(dict(combo=r['combo'], beam=r['beam'], group=r['group'], fc=r['fc'], b=r['b'], h=r['h'], ln=r['ln_mm'], asT_req=r['AsTopE'], asB_req=r['AsBotE'],
        asT_prov=g['top'], asB_prov=g['bot'], avs_prov=g['vprov'], etabs=E, gate_pV=r['pV'], frozen_prod=r['prodAvConf'], prodZeroVc=r['prodZeroVc'],
        vp_kN=vp/1e3, vg_kN=vg/1e3, ve_kN=ve/1e3, zeroVc_beam=int(zero),
        i_vc0=a_vc0, rule_beam=a_rule, rule_beam_fy413=a_rule413,
        iii_req_mpr=r['pV'], vg_implied_kN=((vE-vp)/1e3 if valid else float('nan')),
        r_gate=r['pV']/E, r_frozen=r['prodAvConf']/E, r_vc0=a_vc0/E, r_rule=a_rule/E, r_rule413=a_rule413/E, b2b=E/g['vprov']))
# --- CSV (tüm satırlar) ---
with open(f'{out}/{code}_B3_rows.csv', 'w', newline='', encoding='utf-8') as f:
    w = csv.DictWriter(f, fieldnames=list(rows[0].keys())); w.writeheader(); w.writerows(rows)
def sm(v):
    v = sorted(x for x in v if x == x)
    if not v: return 'n=0'
    return f'{v[len(v)//2]:.3f} ({v[0]:.3f}–{v[-1]:.3f}; n={len(v)})'
L = []
P = L.append
combos = sorted({r['combo'] for r in rows})
P(f'## {code}: tek tablo özeti (kiriş × birleşim satırı: {len(rows)})')
P('| birleşim | kapı pV/ETABS | frozen prodAvConf/ETABS | (i) Vc=0, Mpr sağlanan As | kiriş-bazlı 18.6.5.2 (28a mantığı) | aynı, fyt=413,69 | prod: <0,95 kiriş | kapı: <0,95 kiriş |')
P('|---|---|---|---|---|---|---|---|')
for c in combos:
    s = [r for r in rows if r['combo'] == c]
    P(f"| {c} | {sm([r['r_gate'] for r in s])} | {sm([r['r_frozen'] for r in s])} | {sm([r['r_vc0'] for r in s])} | {sm([r['r_rule'] for r in s])} | {sm([r['r_rule413'] for r in s])} | {sum(r['r_frozen']<0.95 for r in s)} | {sum(r['r_gate']<0.95 for r in s)} |")
P('')
P('### Ima edilen ETABS gravite kesmesi / aracın gravite kesmesi (Vc=0 geçerli, E > Av,min olan satırlar)')
for c in combos:
    s = [r for r in rows if r['combo'] == c and r['vg_implied_kN'] == r['vg_implied_kN']]
    P(f"- {c}: vg_ima/vg_araç {sm([r['vg_implied_kN']/r['vg_kN'] for r in s])}; vg_ima − vg_araç (kN) {sm([r['vg_implied_kN']-r['vg_kN'] for r in s])}")
P('')
P('### Gruplar: grup bazında frozen / kapı / sağlanan Av/s')
P('| grup | birleşim | n kiriş | ETABS maks Av/s | frozen prodAvConf | frozen/ETABS(maks) | kapı pV maks | sağlanan Av/s | B2b maks |')
P('|---|---|---|---|---|---|---|---|---|')
for gname in sorted({r['group'] for r in rows}):
    for c in combos:
        s = [r for r in rows if r['group'] == gname and r['combo'] == c]
        em = max(r['etabs'] for r in s)
        P(f"| {gname} | {c} | {len(s)} | {em:.4f} | {s[0]['frozen_prod']:.4f} | {s[0]['frozen_prod']/em:.3f} | {max(r['gate_pV'] for r in s):.4f} | {s[0]['avs_prov']:.3f} | {max(r['b2b'] for r in s):.4f} |")
open(f'{out}/{code}_B3_summary.md', 'w', encoding='utf-8').write('\n'.join(L)+'\n')
# --- 68 kirişlik tek tablo: her kiriş için E411 ve E412 zarfı (iki yön birleşiminin ETABS maksimumu) ---
bt = []
for nm in sorted({r['beam'] for r in rows}):
    s = [r for r in rows if r['beam'] == nm]
    def env(pref):
        q = [r for r in s if r['combo'].startswith(pref)]
        k = max(q, key=lambda r: r['etabs']); return k
    a, b = env('E411'), env('E412')
    bt.append((nm, s[0]['group'], int(s[0]['fc']), int(s[0]['b']), int(s[0]['h']), int(s[0]['ln']), a, b))
T = ['| kiriş | grup | fc | b×h | ln mm | As üst/alt sağlanan | sağlanan Av/s | E411: ETABS | kapı pV | frozen | kiriş-bazlı 18.6.5.2 | ZeroVc(kiriş) | E412: ETABS | kapı pV | frozen | kiriş-bazlı | B2b maks |', '|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|']
for nm, gname, fc, bb, hh, ln, a, b in bt:
    T.append(f"| {nm} | {gname} | {fc} | {bb}×{hh} | {ln} | {a['asT_prov']:.0f}/{a['asB_prov']:.0f} | {a['avs_prov']:.3f} | {a['etabs']:.4f} | {a['gate_pV']:.4f} | {a['frozen_prod']:.4f} | {a['rule_beam']:.4f} | {a['zeroVc_beam']} | {b['etabs']:.4f} | {b['gate_pV']:.4f} | {b['frozen_prod']:.4f} | {b['rule_beam']:.4f} | {max(a['b2b'], b['b2b']):.4f} |")
open(f'{out}/{code}_B3_beams.md', 'w', encoding='utf-8').write('\n'.join(T)+'\n')
print('\n'.join(L))

# --- ek: gravite ölçek taraması (tek parametre; G/Q ayrıştırılamaz), grup düzeyi 28a yeniden üretimi, ima edilen gravite (fyt=413,69) ---
def rule_av(r, g, scale, fyt):
    mp = mpr(g['top'], r['b'], r['dd'], r['fc']) + mpr(g['bot'], r['b'], r['dd'], r['fc'])
    vp = mp/r['ln_mm']; ve = vp + scale*r['vg_N']; vc = 0.17*math.sqrt(r['fc'])*r['b']*r['dd']
    zero = vp >= 0.5*ve
    return max(max(ve/PHI-(0 if zero else vc), 0)/(fyt*r['dd']), r['AvMinProg'])
L2 = ['', '### Gravite ölçek taraması (aracın vg değeri x s; kiriş-bazlı 18.6.5.2, Mpr sağlanan As): ETABS oranı min–medyan–maks, <0,95 kiriş sayısı (E411 | E412, 2 yön birleşimi birlikte)']
L2.append('| s | fyt | E411 min / med / maks / <0,95 | E412 min / med / maks / <0,95 |'); L2.append('|---|---|---|---|')
for fyt in (FY, FYT_ALT):
    for sc in (1.00, 1.02, 1.04, 1.05, 1.06):
        cells = []
        for pref in ('E411', 'E412'):
            v = [rule_av(r, gb[(r['combo'], r['beam'])], sc, fyt)/r['VareaE'] for r in seis if r['combo'].startswith(pref)]
            sv = sorted(v); cells.append(f"{sv[0]:.3f} / {sv[len(sv)//2]:.3f} / {sv[-1]:.3f} / {sum(x<0.95 for x in v)}")
        L2.append(f"| {sc:.2f} | {fyt:g} | {cells[0]} | {cells[1]} |")
L2 += ['', '### Ima edilen ETABS gravite kesmesi, fyt=413,69 varsayımıyla (vg_ima/vg_araç)']
for c in combos:
    v = []
    for r in seis:
        if r['combo'] != c: continue
        g = gb[(c, r['beam'])]; mp = mpr(g['top'], r['b'], r['dd'], r['fc']) + mpr(g['bot'], r['b'], r['dd'], r['fc']); vp = mp/r['ln_mm']
        ve0 = vp + r['vg_N']
        if r['VareaE'] > r['AvMinProg']*1.02 and vp >= 0.5*ve0:
            v.append((r['VareaE']*PHI*FYT_ALT*r['dd'] - vp)/r['vg_N'])
    L2.append(f"- {c}: {sm(v)}")
# grup düzeyi 28a (kiriş-bazlı ZeroVc, vg = E411 kiriş vg'si = VdySimple; Mpr sağlanan As) vs ETABS grup maksimumu (iki E411/E412 birleşiminin her biri)
L2 += ['', '### Grup düzeyi: üretim kuralı 28a (kiriş-bazlı ZeroVc; vg = E411 satırı) yeniden üretimi ↔ ETABS grup maks. Av/s (donmuş DLL grup değeri de yan yana)']
L2.append('| grup | donmuş prodAvConf | 28a çevrimdışı (grup maks) | ETABS maks E411 | ETABS maks E412 | donmuş/ETABS(E411;E412) | 28a/ETABS(E411;E412) |'); L2.append('|---|---|---|---|---|---|---|')
for gname in sorted({r['group'] for r in seis}):
    ss = [r for r in seis if r['group'] == gname and r['combo'] == 'E411_X+0.3Y']
    v28 = max(rule_av(r, gb[(r['combo'], r['beam'])], 1.0, FY) for r in ss)
    e411 = max(r['VareaE'] for r in seis if r['group'] == gname and r['combo'].startswith('E411'))
    e412 = max(r['VareaE'] for r in seis if r['group'] == gname and r['combo'].startswith('E412'))
    fz = ss[0]['prodAvConf']
    L2.append(f"| {gname} | {fz:.4f} | {v28:.4f} | {e411:.4f} | {e412:.4f} | {fz/e411:.3f}; {fz/e412:.3f} | {v28/e411:.3f}; {v28/e412:.3f} |")
open(f'{out}/{code}_B3_summary.md', 'a', encoding='utf-8').write(chr(10).join(L2)+chr(10))
print(chr(10).join(L2))

# --- neden daraltma: üretim kuralı yalnız E411 tipi gravite (G+Q+0.2S) kullanır; ETABS zarfı E411+E412. Test: kiriş-bazlı kural, gravite birleşimlerinin ZARFI (E411 ve E412 vg'leri ayrı) ---
L3 = ['', '### Zarf testi (hipotez H-ENV): kiriş-bazlı 18.6.5.2 kuralı, vg = E411 ve E412 satırlarının ayrı değerleri, Av/s = ikisinin maksimumu; ETABS = dört deprem birleşiminin maksimumu']
byk = {}
for r in seis: byk.setdefault((r['beam'], r['combo'][:4]), []).append(r)
def env_ratio(fyt):
    out = []
    for nm in sorted({r['beam'] for r in seis}):
        a = []; e = []
        for pref in ('E411', 'E412'):
            for r in byk[(nm, pref)]:
                a.append(rule_av(r, gb[(r['combo'], r['beam'])], 1.0, fyt)); e.append(r['VareaE'])
        out.append((nm, max(a)/max(e), max(a), max(e)))
    return out
for fyt in (FY, FYT_ALT):
    o = env_ratio(fyt); v = sorted(x[1] for x in o)
    L3.append(f"- fyt={fyt:g}: kiriş zarfı oranı min {v[0]:.3f}, medyan {v[len(v)//2]:.3f}, maks {v[-1]:.3f}; <0,95 kiriş {sum(x<0.95 for x in v)}/68; <0,98 {sum(x<0.98 for x in v)}/68; en düşük 3: " + ', '.join(f"{x[0]} {x[1]:.3f}" for x in sorted(o, key=lambda x: x[1])[:3]))
L3.append(''); L3.append('| grup | donmuş | 28a (E411 vg) | H-ENV grup maks (E411+E412 vg) | ETABS grup maks (4 birleşim) | donmuş/ETABS | 28a/ETABS | H-ENV/ETABS |'); L3.append('|---|---|---|---|---|---|---|---|')
for gname in sorted({r['group'] for r in seis}):
    ss = [r for r in seis if r['group'] == gname]
    v28 = max(rule_av(r, gb[(r['combo'], r['beam'])], 1.0, FY) for r in ss if r['combo'] == 'E411_X+0.3Y')
    venv = max(rule_av(r, gb[(r['combo'], r['beam'])], 1.0, FY) for r in ss)
    em = max(r['VareaE'] for r in ss); fz = ss[0]['prodAvConf']
    L3.append(f"| {gname} | {fz:.4f} | {v28:.4f} | {venv:.4f} | {em:.4f} | {fz/em:.3f} | {v28/em:.3f} | {venv/em:.3f} |")
open(f'{out}/{code}_B3_summary.md', 'a', encoding='utf-8').write(chr(10).join(L3)+chr(10))
print(chr(10).join(L3))

# --- tek satırlık ölçüt dosyası (tasarımlar arası karşılaştırma için) ---
def _min(v): return min(v)
gm = _min([r['r_gate'] for r in rows]); fm = _min([r['r_frozen'] for r in rows])
e420 = min(x[1] for x in env_ratio(FY)); e413 = min(x[1] for x in env_ratio(FYT_ALT))
gr = []; g28 = []; gfz = []
for gname in sorted({r['group'] for r in seis}):
    ss = [r for r in seis if r['group'] == gname]
    em = max(r['VareaE'] for r in ss)
    gr.append(max(rule_av(r, gb[(r['combo'], r['beam'])], 1.0, FY) for r in ss)/em)
    g28.append(max(rule_av(r, gb[(r['combo'], r['beam'])], 1.0, FY) for r in ss if r['combo'] == 'E411_X+0.3Y')/em)
    gfz.append(ss[0]['prodAvConf']/em)
import os
mp = os.path.join(out, 'b3_metrics.tsv')
new = not os.path.exists(mp)
with open(mp, 'a', encoding='utf-8') as f:
    if new: f.write('kod\tgate_min\tfrozen_beam_min\tenv_beam_min_fy420\tenv_beam_min_fy413\tgroup_env_min\tgroup_28a_E411_min\tgroup_frozen_min\tB2b_max\n')
    f.write(f"{code}\t{gm:.3f}\t{fm:.3f}\t{e420:.3f}\t{e413:.3f}\t{min(gr):.3f}\t{min(g28):.3f}\t{min(gfz):.3f}\t{max(r['b2b'] for r in rows):.4f}\n")
