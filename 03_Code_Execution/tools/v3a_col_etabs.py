# -*- coding: utf-8 -*-
"""V3a (4): ETABS kolon PMM ratio'sunun ortu (ETABS SetRebarColumn cover) ve donati duzeni (N = 8) duyarliligi (mid E17 G01, E15 G11; PatLLF 0; tek tasarim) <-> programin ayni (P, M) icin D/C'si (colsens).
Girdi: v2e/etabs/mid_colE17G01, mid_colE15G11 (taban: cover 40 mm, N = 4); v3a/etabs/col_*/stdout.txt; v3a/colsens/colsens.csv (program, d' = 50/60/70 ve N = 8). Cikti: v3a/colsens/COL_ETABS_SENS.md.
Etiket: ETABS-DOGRUDAN (ratio), FEM (program D/C), HESAP (oran), CIKARIM (esleme: ETABS cover 40 = tie kenarina temiz ortu -> bar merkezi 60 varsayimi ProgramD'); ETABS cover tanimi dogrudan okunmadi."""
import os, re, csv, io
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
V3 = os.path.join(ROOT, '04_Results', 'ex3', 'v3a'); V2E = os.path.join(ROOT, '04_Results', 'ex3', 'v2e', 'etabs')
runs = {  # (kolon, varyant) -> stdout
    ('E17', 'taban (cover 40, N=4)'): os.path.join(V2E, 'mid_colE17G01', 'stdout.txt'),
    ('E15', 'taban (cover 40, N=4)'): os.path.join(V2E, 'mid_colE15G11', 'stdout.txt'),
}
for e, g in (('E17', 'G01'), ('E15', 'G11')):
    for cv in (30, 50):
        runs[(e, 'cover %d' % cv)] = os.path.join(V3, 'etabs', 'col_%s_%s_cov%d' % (e, g, cv), 'stdout.txt')
    runs[(e, 'N=8 (3+3 yuzlu)')] = os.path.join(V3, 'etabs', 'col_%s_%s_N8' % (e, g), 'stdout.txt')

def parse(path, elem):
    out = {}
    if not os.path.exists(path): return out
    for ln in open(path, encoding='utf-8', errors='replace'):
        t = ln.strip().split('|')
        # Story2|C8|E17|C2|Top|152.8684|3.9148|-36.1706|G01|0.465|   (PMM envelope: P, MMajor, MMinor, combo, ratio)
        if len(t) >= 10 and t[2] == elem and t[4] in ('Top', 'Bottom') and re.match(r'^-?\d', t[5] or '') and re.match(r'^G\d\d$', t[8]):
            out[t[4]] = (float(t[5]), float(t[6]), float(t[7]), float(t[9]))
    return out

prog = {}
for r in csv.DictReader(open(os.path.join(V3, 'colsens', 'colsens.csv'), encoding='utf-8-sig'), delimiter=';'):
    if r['design'] == 'mid':
        key = ('E17' if r['label'].startswith('E17') else 'E15', 'Top' if r['label'].endswith('top') else 'Bottom')
        if r['variant'] == 'cover': prog[(key, 'cover', float(r['cover_mm']))] = float(r['prog_dcr'])
        if r['variant'] == 'layout': prog[(key, 'layout', int(r['nbars']))] = float(r['prog_dcr'])
o = io.open(os.path.join(V3, 'colsens', 'COL_ETABS_SENS.md'), 'w', encoding='utf-8')
def pr(s=''): o.write(s + '\n'); print(s)
pr('# V3a (4): ETABS kolon ratio duyarliligi (mid; PatLLF 0; ETABS 22.6.0.4035; tek tasarim, 2 kolon; genellenmez)\n')
pr('Etiket: ETABS-DOGRUDAN (PMM Envelope ratio, 3 hane), FEM (program D/C ayni (P, M) icin), HESAP (oranlar). Program eslemesi (ÇIKARIM): ETABS cover c <-> programda bar merkezi d\' = c + 20 mm (40 -> 60); ETABS cover tanimi dogrudan okunmadi. Beklenen: P, M, M degismez (talep rebardan bagimsiz).\n')
pr('| kolon | uc | varyant | ETABS P (kN) | MMajor | MMinor | ETABS ratio | program D/C (esleme) | program/ETABS | ETABS ratio / taban |')
pr('|---|---|---|---|---|---|---|---|---|---|')
base = {}
for (el, var), path in runs.items():
    rows = parse(path, el)
    for loc in ('Top', 'Bottom'):
        if loc not in rows: pr('| %s | %s | %s | (okunamadi / kosu yok) | | | | | | |' % (el, loc, var)); continue
        P, M3, M2, rt = rows[loc]
        if var.startswith('taban'): base[(el, loc)] = rt
        if var.startswith('taban'): pg = prog.get(((el, loc), 'cover', 60.0))
        elif var.startswith('cover'): pg = prog.get(((el, loc), 'cover', float(var.split()[1]) + 20.0))
        else: pg = prog.get(((el, loc), 'layout', 8))
        pr('| %s | %s | %s | %.3f | %.3f | %.3f | %.5f | %s | %s | %s |' % (el, loc, var, P, M3, M2, rt, '%.4f' % pg if pg else '-', '%.3f' % (pg / rt) if pg else '-', '%.3f' % (rt / base[(el, loc)]) if (el, loc) in base else '-'))
pr('\nOkuma (yorumsuz): ETABS ratio\'nun cover ile degisim hizi (ETABS ratio / taban) ile programin d\' ile degisim hizi karsilastirilir; program/ETABS oraninin cover degisince sabit kalmasi (≈ 1,02-1,07) farkin d\' secimi kaynakli olmadigina isaret eder (ÇIKARIM; N = 8 ayni sorgu). Hicbiri "kapasite farki cozuldu" DEGILDIR.')
o.close()
