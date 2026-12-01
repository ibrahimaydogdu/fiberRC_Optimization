# -*- coding: utf-8 -*-
"""V2f (c): ETABS kiris eglilme tablosu (Mu, As) PatLLF taramasi (n1) + FEM panel etkileri. Girdi: 04_Results/ex3/v2f/etabs/n1_PL*/stdout.txt (BTAB satirlari) ve v2e/regress/t2on/forces_n1.txt.
Cikti: 04_Results/ex3/v2f/p75/P75_MU_TABLE.md. Etiketler: ETABS-DOGRUDAN (Mu, As), FEM (panel etkileri), CIKARIM (yorum)."""
import os, re, glob, sys, io
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
E = os.path.join(ROOT, '04_Results', 'ex3', 'v2f', 'etabs')
OUT = os.path.join(ROOT, '04_Results', 'ex3', 'v2f', 'p75'); os.makedirs(OUT, exist_ok=True)
o = io.open(os.path.join(OUT, 'P75_MU_TABLE.md'), 'w', encoding='utf-8')
def pr(s=''): o.write(s + '\n'); print(s)
runs = {}
for d in sorted(glob.glob(os.path.join(E, 'n1_PL*'))):
    if not os.path.exists(os.path.join(d, 'DONE')): continue
    tag = os.path.basename(d)[5:]
    p = {'0': 0.0, '035': 0.35, '04': 0.4, '042': 0.42, '045': 0.45, '048': 0.48, '05': 0.5, '1': 1.0}[tag]
    rows = {}
    for ln in open(os.path.join(d, 'stdout.txt'), encoding='utf-8', errors='replace'):
        m = re.match(r'BTAB (G\d\d) Concrete Beam Flexure En (.*)$', ln.strip())
        if not m: continue
        t = m.group(2).split('|')
        # Story|Label|UniqueName|DesignSect|Location|AsTopCombo|MomentTop|AsTop|AsBotCombo|MomentBot|AsBot|Status
        rows[(m.group(1), t[2], t[4])] = dict(mt=float(t[6]), at=float(t[7]) * 1e6, mb=float(t[9]), ab=float(t[10]) * 1e6)
    runs[p] = rows
ps = sorted(runs)
pr('# V2f (c): PatLLF ince taraması ve kiriş eğilme tablosu (n1; ETABS-DOĞRUDAN; Mu = ETABS "Concrete Beam Flexure Envelope" MomentBot/MomentTop, kN·m; As mm²)\n')
pr('Koşular (DONE): PatLLF = ' + ', '.join(str(p) for p in ps) + '. Hepsi n1, G oturumu, 8 kombinasyon (G01, G02, G03, G05, G08, G10, G11, G15). **Tek tasarım, tek kiriş seti: genelleme YOK.**\n')
for cb in ('G01', 'G10', 'G02', 'G05', 'G11', 'G15'):
    for el in ('E21', 'E27'):
        for loc in ('Middle', 'End-I', 'End-J'):
            if not all((cb, el, loc) in runs[p] for p in ps): continue
            pr('### %s %s %s: alt yüz (bottom) Mu / As' % (cb, el, loc))
            pr('| PatLLF | Mu alt (kN·m) | As alt (mm²) | ΔMu (p − 0) | Mu üst | As üst |')
            pr('|---|---|---|---|---|---|')
            b = runs[0.0][(cb, el, loc)]['mb'] if 0.0 in runs else 0
            for p in ps:
                r = runs[p][(cb, el, loc)]
                pr('| %s | %.4f | %.2f | %+.4f | %.4f | %.2f |' % (p, r['mb'], r['ab'], r['mb'] - b, r['mt'], r['at']))
            pr('')
        # not: yalniz ilk 4 kombinasyon icin alt yuz tablolari
    # dis
o.close()
