# -*- coding: utf-8 -*-
"""V3a (3): P75 ucuz testleri. (a) n1 G01 E21/E27 Middle alt yuz Mu: L carpani (lscale 1,6 -> 1,0 -> 0,5 yani canli yuk terimleri carpani x 1, x 0,625, x 0,3125) x PatLLF;
(b) E27 onset testi (tahmin 0,417; ETABS 0,42 -> 55,147; V2f verisi); (c) elle cozulur basit 1 ve 2 acikliklı kiris PatLLF 0/0,5/0,75/1 ve yuk olcegi.
Girdi: v3a/etabs/*/stdout.txt (BTAB satirlari), v2f/etabs/n1_PL*/stdout.txt (L = 1,6 taban). Cikti: v3a/p75/P75_V3A_TABLES.md. Etiketler: ETABS-DOGRUDAN, HESAP, CIKARIM."""
import os, re, glob, io
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
V3 = os.path.join(ROOT, '04_Results', 'ex3', 'v3a'); V2F = os.path.join(ROOT, '04_Results', 'ex3', 'v2f')
OUT = os.path.join(V3, 'p75'); os.makedirs(OUT, exist_ok=True)
o = io.open(os.path.join(OUT, 'P75_V3A_TABLES.md'), 'w', encoding='utf-8')
def pr(s=''): o.write(s + '\n'); print(s)

def parse(stdout):
    rows = {}
    for ln in open(stdout, encoding='utf-8', errors='replace'):
        m = re.match(r'BTAB (G\d\d) Concrete Beam Flexure En (.*)$', ln.strip())
        if not m: continue
        t = m.group(2).split('|')
        rows[(m.group(1), t[2], t[4])] = float(t[9])   # MomentBot kN.m
    return rows

data = {}   # (lscale, p) -> rows
def pk(tag):
    m = re.match(r'n1_L(\d+)_PL(\d+)$', tag)
    ls = {'10': 1.0, '05': 0.5, '625': 0.625, '3125': 0.3125}[m.group(1)]; p = {'0': 0.0, '05': 0.5, '1': 1.0}[m.group(2)]
    return ls, p
for d in sorted(glob.glob(os.path.join(V3, 'etabs', 'n1_L*_PL*'))):
    if not os.path.exists(os.path.join(d, 'DONE')): continue
    # L carpani: kombinasyondaki canli yuk terimi carpani 1,6 * lscale_arg? -> arguman lscale (terim carpani) = 1,0 / 0,5 ; etkin canli yuk faktoru = 1,6 * lscale
    data[pk(os.path.basename(d))] = parse(os.path.join(d, 'stdout.txt'))
for tag, p in (('0', 0.0), ('05', 0.5), ('1', 1.0), ('042', 0.42), ('045', 0.45)):
    f = os.path.join(V2F, 'etabs', 'n1_PL' + tag, 'stdout.txt')
    if os.path.exists(f): data[(None, p)] = data.get((None, p), {}); data[(None, p)] = parse(f)

pr('# V3a (3): P75 ucuz testleri (ETABS-DOGRUDAN Mu; n1 G01, tek tasarim, tek kiris seti; genelleme YOK)\n')
pr('Etiket: ETABS-DOGRUDAN (Mu), HESAP (K olcegi: farklar), CIKARIM (yorum). "G01 E21\'de desteklenmedi" dili; "mekanizma bilindi / ETABS cift sayiyor" YASAK. Canli yuk terim carpani: v2f = 1,6 (taban; scale 1); v3a: `--lscale` x terim carpani -> etkin canli yuk faktoru 1,6 x lscale (DIKKAT asagida).\n')
pr('NOT (arguman anlami): `--lscale s` canli yuk (QP) terimlerinin kombinasyon carpanini s ile CARPAR; DLL kombinasyonundaki carpan 1,6 icerir. Yani s = 1,0 -> etkin 1,6 (taban, v2f ile ayni), s = 0,625 -> 1,0, s = 0,3125 -> 0,5. V3a kosulari: `--lscale 1.0` (etkin 1,6: tekrar = ETABS tekrarlanabilirlik/taban dogrulamasi), `0.625` (etkin 1,0), `0.5` (etkin 0,8), `0.3125` (etkin 0,5). Tablo etkin faktoru yazar.\n')
effL = {None: 1.6, 1.0: 1.6, 0.625: 1.0, 0.5: 0.8, 0.3125: 0.5}
LS_ORDER = (None, 1.0, 0.625, 0.5, 0.3125)
for el in ('E21', 'E27'):
    pr('### G01 %s Middle alt yuz Mu (kN·m)\n' % el)
    pr('| etkin L faktoru | PatLLF 0 | 0,45 | 0,5 | 1,0 | K = Mu(1,0) - D0 (D0 = 1,2D, bkz.) | Mu(0,5) - Mu(0) | Mu(1)-Mu(0) |')
    pr('|---|---|---|---|---|---|---|---|')
    for ls in LS_ORDER:
        g = lambda p: data.get((ls, p), {}).get(('G01', el, 'Middle'))
        v = [g(0.0), g(0.45), g(0.5), g(1.0)]
        f = lambda x: '-' if x is None else '%.4f' % x
        d51 = '-' if (v[0] is None or v[2] is None) else '%.4f' % (v[2] - v[0])
        d1 = '-' if (v[0] is None or v[3] is None) else '%.4f' % (v[3] - v[0])
        pr('| %.1f (%s) | %s | %s | %s | %s | - | %s | %s |' % (effL[ls], 'v2f' if ls is None else 'v3a', f(v[0]), f(v[1]), f(v[2]), f(v[3]), d51, d1))
    pr('')
pr('Okuma (yorumsuz): Mu(PL 0) = kombinasyon momenti (1,2D + L_etkin x panel desenleri); Mu(1,0) ve Mu(0,5) L olcegiyle degisimi asagida HESAP: D0 sabit (48,33; L bagimsiz) varsayimiyla K(L) = Mu(1,0) - 48,33; K(L)/K(1,6) orani L orani (0,5 = 0,8/1,6) ile karsilastirilir.\n')
pr('| etkin L | Mu(1,0) | K = Mu(1,0) - 48,33 | K / K(1,6) | L / 1,6 | (L/1,6)^2 |')
pr('|---|---|---|---|---|---|')
kb = None
for ls in LS_ORDER:
    m1 = data.get((ls, 1.0), {}).get(('G01', 'E21', 'Middle'))
    if m1 is None: continue
    k = m1 - 48.33
    if ls is None: kb = k
    pr('| %.1f (%s) | %.4f | %.4f | %s | %.3f | %.3f |' % (effL[ls], 'v2f' if ls is None else 'v3a', m1, k, '%.3f' % (k / kb) if kb else '-', effL[ls] / 1.6, (effL[ls] / 1.6) ** 2))
pr('')
# (b) E27 onset
pr('### E27 onset testi (G01 E27 Middle; V2f verisi; tahmin: iç hakem hesabi 0,45/0,5/1,0 -> K = 66,67, D0 = 27,15, esik 0,417)\n')
pr('| PatLLF | ETABS Mu (kN·m) | model max(M_komb 54,938; 27,15 + 66,67 p) |')
pr('|---|---|---|')
e27 = {}
for tag, p in (('0', 0.0), ('042', 0.42), ('045', 0.45), ('05', 0.5), ('1', 1.0)):
    r = data.get((None, p), {}).get(('G01', 'E27', 'Middle'))
    if r is not None: pr('| %s | %.4f | %.4f |' % (p, r, max(54.9381, 27.15 + 66.67 * p)))
pr('')

# (c) basit kiris
pr('### Elle cozulur basit kiris (b = 250, h = 450, C30, L = 6 m/aciklik, wd = 20 kN/m, wl = 15 kN/m, ozagirlik 0; U1 = 1,2D + 1,6L; PatLLF)\n')
pr('Hesap (elastik, Euler-Bernoulli, esit EI): 1 aciklik Mu = 48 x 36/8 = 216,000; 2 acikliklik surekli: tum-yuklu max M+ = 9/128 w L² = 121,500 (3L/8 yani x = 2,25 m), mesnet M = wL²/8 = 216,000; canli yuk yalniz 1. aciklikta (desen) M+ = 142,594 (x = 2,625 m; Middle x = 3 m istasyonunda 141,75); ETABS kiris elemani kayma deformasyonlu (h/L = 1/13): %0,3-0,4 sapma beklenir.\n')
pr('| model | PatLLF | yuk (wd/wl) | ETABS Mu(+) Middle | ETABS Mu(-) mesnet | elle tum-yuklu M+ | elle desen M+ | ETABS/elle desen |')
pr('|---|---|---|---|---|---|---|---|')
for d in sorted(glob.glob(os.path.join(V3, 'etabs', 'simple_*'))):
    if not os.path.exists(os.path.join(d, 'DONE')): continue
    tag = os.path.basename(d)
    sp = int(re.search(r'S(\d)', tag).group(1)); pl = re.search(r'PL(\d+)', tag).group(1); pl = {'0': 0.0, '05': 0.5, '075': 0.75, '1': 1.0}[pl]
    wl = 15.0; m = re.search(r'wl(\d+)', tag)
    if m: wl = {'75': 7.5, '30': 30.0}[m.group(1)]
    mb = []; mt = []
    for ln in open(os.path.join(d, 'stdout.txt'), encoding='utf-8', errors='replace'):
        if ln.startswith('BTAB ') and '|Middle|' in ln:
            t = ln.strip()[5:].split('|'); mb.append(float(t[9])); mt.append(float(t[6]))
        if ln.startswith('BTAB ') and 'End-' in ln:
            t = ln.strip()[5:].split('|'); mt.append(float(t[6]))
    w1 = 1.2 * 20 + 1.6 * wl; w2 = 1.2 * 20; L = 6.0
    if sp == 1: allm = w1 * L * L / 8.0; pat = allm
    else:
        allm = 9.0 / 128.0 * w1 * L * L
        mbm = (w1 + w2) * L * L / 16.0; ra = w1 * L / 2.0 - mbm / L; pat = ra * ra / (2.0 * w1)
    mid = max(mb) if mb else float('nan'); sup = min(mt) if mt else float('nan')
    pr('| %d aciklik (%s) | %s | 20/%s | %.4f | %.4f | %.3f | %.3f | %.3f |' % (sp, tag, pl, wl, mid, sup, allm, pat, mid / pat))
pr('\nOkuma (yorumsuz): 1 aciklikli basit kirişte PatLLF Mu\'yu degistirmedi (216,000). 2 aciklikta PatLLF 0 -> Mu = tum-yuklu degere yakin; PatLLF 1 -> Mu elle desen degerinin (142,6; yalniz birinci aciklik canli yuklu) UZERINDE (ETABS/elle > 1). Bu, tek ETABS surumu (22.6.0.4035) ve tek basit geometri icin gozlemdir; "mekanizma bilindi", "ETABS cift sayiyor/yanlis" DENMEZ; ETABS PatLLF tanimi (CSI belgesi) okunmadi (AÇIK).')
o.close()
