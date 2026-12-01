# V3a (2) dd bagimsizlik kontrolu. Girdi: (i) dd_indep/patforces_*.csv (ham desen kuvvetleri: D ve C(kat,panel); VB'de aile/zarf KODU YOK),
# (ii) regress/t3_dd/forces_*.txt ve regress/t3_off/forces_*.txt (programin gercek gravite kombinasyonlari istasyon kuvvetleri).
# Aile (ACI 318M-14 6.4.2 panel yorumu) ve zarf burada AYRI KODLA uretilir (Ex3PatAciD.Family642/Run kullanilmaz). Cikti: dd_indep/DD_INDEP_TABLE.md.
# Yorum yok: yalniz sayilar. 'kapsama 1,000' dili kullanilmaz.
import os, re, csv, collections
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '04_Results', 'ex3', 'v3a')
designs = open(os.path.join(R, 'regress', 'designs.txt')).read().split()
def tag(d): return d.replace(',', '_')
STATE = {'all': {0, 1, 2, 3}, 'damaA': {0, 3}, 'damaB': {1, 2}, 'single0': {0}, 'single1': {1}, 'single2': {2}, 'single3': {3},
         'pairX1': {0, 1}, 'pairX2': {2, 3}, 'pairY1': {0, 2}, 'pairY2': {1, 3}}

def load_pat(d):
    D = {}; C = {}; meta = None
    for l in open(os.path.join(R, 'dd_indep', 'patforces_%s.csv' % tag(d))):
        p = l.strip().split(';')
        if p[0] == 'meta':
            meta = {k: int(v) for k, v in (q.split('=') for q in p[1:])}; continue
        kind, f, pn, ei, j = p[0], int(p[1]), int(p[2]), int(p[3]), int(p[5])
        v = tuple(map(float, p[6:9]))  # M3, V2, T
        if kind == 'D': D[(ei, j)] = v
        else: C[(f, pn, ei, j)] = v
    return meta, D, C

def load_forces(path):
    combos = []; cur = None
    for l in open(path):
        l = l.rstrip('\n')
        if l.startswith('combo '):
            m = re.match(r'combo (\d+) (.*) gross=(\w+)', l)
            cur = {'name': m.group(2), 'gross': m.group(3) == 'True', 'st': {}}; combos.append(cur); continue
        p = l.split(';')
        if p[0] in ('F', 'S') or len(p) < 3 or p[1] == 'null': continue
        ei, j = int(p[0]), int(p[1])
        cur['st'][(ei, j)] = (float(p[2 + 5]), float(p[2 + 1]), float(p[2 + 3]))  # 5=M3, 1=V2, 3=T
    return combos

def fam_642(nx, ny):
    pats = set()
    def pid(ix, iy): return iy * nx + ix if 0 <= ix < nx and 0 <= iy < ny else None
    for xdir in (True, False):
        nspan = nx if xdir else ny; nline = (ny if xdir else nx) + 1
        for g in range(nline):
            def adj(s):
                a = (pid(s, g - 1), pid(s, g)) if xdir else (pid(g - 1, s), pid(g, s))
                return {q for q in a if q is not None}
            for s in range(nspan):
                pat = set()
                for s2 in range(nspan):
                    if (s2 - s) % 2 == 0: pat |= adj(s2)
                pats.add(frozenset(pat))
            for k in range(nspan + 1):
                pat = set()
                for s2 in (k - 1, k):
                    if 0 <= s2 < nspan: pat |= adj(s2)
                if pat: pats.add(frozenset(pat))
    return pats

def env_dd(pats, nstory, D, C, ei, ns, comp):
    hi = -1e300; lo = 1e300
    for f in range(1, nstory + 1):
        for pat in pats:
            for j in range(ns):
                v = D[(ei, j)][comp] + sum(C[(f, q, ei, j)][comp] for q in pat)
                hi = max(hi, v); lo = min(lo, v)
    return hi, lo

def env_all(nstory, D, C, np_, ei, ns, comp):
    hi = -1e300; lo = 1e300
    for j in range(ns):
        up = sum(max(0, C[(f, p, ei, j)][comp]) for f in range(1, nstory + 1) for p in range(np_))
        dn = sum(min(0, C[(f, p, ei, j)][comp]) for f in range(1, nstory + 1) for p in range(np_))
        hi = max(hi, D[(ei, j)][comp] + up); lo = min(lo, D[(ei, j)][comp] + dn)
    return hi, lo

def prog_env(combos, ei, ns, comp):
    hi = -1e300; lo = 1e300
    for c in combos:
        if not c['gross']: continue
        for j in range(ns):
            v = c['st'][(ei, j)][comp]; hi = max(hi, v); lo = min(lo, v)
    return hi, lo

out = ['# V3a (2) dd bagimsizlik kontrolu (FEM; yorumsuz tablo)\n',
       'Etiket: FEM + HESAP. Betik `tools/v3a_dd_indep.py`; ham desen kuvvetleri `dd_indep/patforces_*.csv` (VB: `Ex3DdIndepDump`, aile/zarf kodu YOK). Program zarfi `regress/t3_dd|t3_off/forces_*.txt` istasyon kuvvetlerinden (gross kombinasyonlar) bu betikte yeniden kuruldu.\n']
nx = ny = 2
fam = fam_642(nx, ny)
dd_states = {frozenset(v) for v in STATE.values()}
out.append('## 1. Desen-kumesi (panel alt-kumesi) karsilastirmasi (tek kat icin)\n')
out.append('- F642 (ayri kodla) farkli panel alt-kumesi: %d: ' % len(fam) + ', '.join(sorted(str(sorted(s)) for s in fam)))
out.append('- Programin dd durumlari (Combos3D.LiveStates, 11 durum): %d' % len(dd_states))
out.append('- F642 alt-kumeleri programin dd durumlarinin ICINDE mi: %s (fark: %s)' % (fam <= dd_states, sorted(map(sorted, fam - dd_states))))
out.append('- Programin dd durumlarinda F642de OLMAYANLAR: %s\n' % sorted(map(sorted, dd_states - fam)))
out.append('Not: F642 alt-kumelerinin programin durum listesinin alt-kumesi olmasi 2x2 panel icin yapisal bir ozelliktir (durum listesi tum tek/cift/dama/hepsi alt-kumelerini kapsar); bu nedenle tek-kat dd zarfi icin program/F642dd >= 1 TANIM/YAPI geregidir ve bagimsiz bir bilgi tasimaz. Bagimsiz bilgi yalniz program/ALL sutunlaridir.\n')
out.append('## 2. Oranlar (eleman minimumu; Ex3PatAciD ile ayni oran tanimi; program zarfi forces dosyasindan)\n')
out.append('| tasarim | bilesen | prog(dd kapali)/F642dd | prog(dd acik)/F642dd | prog(dd kapali)/ALL | prog(dd acik)/ALL | v2f aci_patterns prog/ALL (dd acik) |')
out.append('|---|---|---|---|---|---|---|')
ref = {}
for d in designs:
    for l in list(csv.reader(open(os.path.join(R, '..', 'v2f', 'dd', 'pat_on', 'aci_patterns_%s.csv' % tag(d))), delimiter=';'))[1:]:
        ref.setdefault((d, l[3]), []).append(float(l[14]))
maxdiff = 0.0
sumtab = {}
for d in designs:
    meta, D, C = load_pat(d); np_ = meta['npanels']
    cOff = load_forces(os.path.join(R, 'regress', 't3_off', 'forces_%s.txt' % tag(d)))
    cOn = load_forces(os.path.join(R, 'regress', 't3_dd', 'forces_%s.txt' % tag(d)))
    elems = sorted({k[0] for k in D}); NS = {e: 1 + max(k[1] for k in D if k[0] == e) for e in elems}
    res = collections.defaultdict(lambda: [9e9] * 4)
    rt = lambda u, v: u / v if abs(v) > 1e-9 else 1.0
    for ei in elems:
        ns = NS[ei]
        for comp, nm in ((0, 'M3'), (1, 'V2'), (2, 'T')):
            dh, dl = env_dd(fam, meta['nstory'], D, C, ei, ns, comp)
            ah, al = env_all(meta['nstory'], D, C, np_, ei, ns, comp)
            ph0, pl0 = prog_env(cOff, ei, ns, comp); ph1, pl1 = prog_env(cOn, ei, ns, comp)
            if nm == 'M3': items = [('M3+', ph0, ph1, dh, ah), ('M3-', pl0, pl1, dl, al)]
            else:
                ab = lambda u, v: max(abs(u), abs(v)); items = [(nm, ab(ph0, pl0), ab(ph1, pl1), ab(dh, dl), ab(ah, al))]
            for n2, p0, p1, fd, fa in items:
                r = res[n2]; r[0] = min(r[0], rt(p0, fd)); r[1] = min(r[1], rt(p1, fd)); r[2] = min(r[2], rt(p0, fa)); r[3] = min(r[3], rt(p1, fa))
    for n2 in ('M3+', 'M3-', 'V2', 'T'):
        r = res[n2]; rf = min(ref[(d, n2)])
        maxdiff = max(maxdiff, abs(r[3] - rf))
        out.append('| %s | %s | %.4f | %.4f | %.4f | %.4f | %.4f |' % (d, n2, r[0], r[1], r[2], r[3], rf))
        sumtab.setdefault(n2, []).append((r[2], r[3]))
out.append('\nEn buyuk |ayri-kod prog(dd acik)/ALL - v2f raporu prog/ALL| = %.2e\n' % maxdiff)
out.append('## 3. Ozet aralik (10 tasarim; min-max)\n')
out.append('| bilesen | prog/ALL dd kapali | prog/ALL dd acik |'); out.append('|---|---|---|')
for n2, v in sumtab.items():
    a = [x[0] for x in v]; b = [x[1] for x in v]
    out.append('| %s | %.3f-%.3f | %.3f-%.3f |' % (n2, min(a), max(a), min(b), max(b)))
open(os.path.join(R, 'dd_indep', 'DD_INDEP_TABLE.md'), 'w', encoding='utf-8').write('\n'.join(out) + '\n')
print('\n'.join(out[:10])); print('\n'.join(out[-12:]))
