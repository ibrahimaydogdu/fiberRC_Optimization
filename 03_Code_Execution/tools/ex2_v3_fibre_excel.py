#!/usr/bin/env python3
"""EX2 V3 independent fibre check workbook generator (EX2_V3_PLAN section 4 + section 10).

Writes 04_Results/ex2/v3_etabs/V3_fibre_independent.xlsx. Every computed cell is an Excel FORMULA (AGENTS rule 2); python only
places inputs (read from frozen program / ETABS outputs, source-labelled) and formulas. Independence = IMPLEMENTATION independence
only (same fR data, same model equations as specified in EX2_SPEC / MC2010 / ACI; code not reused).

Usage: python ex2_v3_fibre_excel.py <project_root>
"""
import csv, os, re, sys
from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment
from openpyxl.utils import get_column_letter as L

ROOT = sys.argv[1] if len(sys.argv) > 1 else '.'
V3 = os.path.join(ROOT, '04_Results/ex2/v3_etabs')
RAW = os.path.join(V3, 'raw_patterns')
EV = os.path.join(V3, 'evalonly')
OUT = os.path.join(V3, 'V3_fibre_independent.xlsx')

DESIGNS = ['P', 'F0', 'F0Z', 'Y90', 'Y90n', 'F0Y']
FIBRE_DESIGNS = ['F0', 'F0Y', 'Y90']        # designs with dose > 0 in at least one beam group
PRICE = {'P': 90.0, 'F0': 0.0, 'F0Z': 0.0, 'Y90': 90.0, 'Y90n': 90.0, 'F0Y': 0.0}   # TL/kg used in the program evaluation of that design
GROUPS = ['B_S1', 'B_S2', 'B_S3']
BPOOL = [250, 300, 350, 400, 450]; HPOOL = [300, 350, 400, 450, 500, 550, 600]
DOSES = [0, 20, 25, 30, 35, 40]; TYPES = ['4D', '5D']
GRID = {'4D': ([20, 25, 30, 35, 40], [2.7, 3.3, 3.8, 4.3, 4.7], [3.4, 4.1, 4.8, 5.3, 5.7]),
        '5D': ([25, 30, 35], [3.1, 3.6, 4.1], [4.4, 5.0, 5.6])}
SCALES = [1.0, 0.8]


def rd_csv(p):
    with open(p, newline='') as f:
        return list(csv.DictReader(f))


def parse_x(design):
    with open(os.path.join(V3, 'x', design + '.txt')) as f:
        v = [int(t) for t in f.readline().strip().split(',')[1:]]
    out = {}
    if len(v) == 18:
        k = 12
        for g in GROUPS:
            out[g] = (BPOOL[v[k]], HPOOL[v[k + 1]], None, 0); k += 2
    else:
        k = 12
        for g in GROUPS:
            dose = DOSES[v[k + 3]]
            out[g] = (BPOOL[v[k]], HPOOL[v[k + 1]], TYPES[v[k + 2]] if dose > 0 else None, dose); k += 4
    return out


def parse_eval(design):
    d = {'beam': {}}
    with open(os.path.join(EV, design + '_evalonly.txt')) as f:
        for ln in f:
            p = ln.strip().split(',')
            if p[0] == 'Fpen': d['cost'] = float(p[3])
            elif p[0] == 'concrete': d['concrete'] = float(p[1]); d['rebar'] = float(p[3]); d['formwork'] = float(p[5]); d['fibre'] = float(p[7])
            elif p[0] == 'beams_TL': d['beams'] = {p[i]: float(p[i + 1]) for i in range(1, len(p) - 1, 2)}
            elif p[0] == 'beam':
                kv = {p[i]: p[i + 1] for i in range(2, len(p) - 1, 2)}; d['beam'][p[1]] = kv
    return d


P3 = os.path.join(V3, 'raw_patterns_p3')


def etabs_demands(design):
    """ETABS-DOGRUDAN beam demands per group from ETABS station forces: 24 pattern combinations (raw_patterns_p3/*_pattern_forces.csv, pass 3) + U1, U2 (raw_patterns/*_station_forces.csv).
    MuUst = max hogging, MuAlt = max sagging (kNm, M3 sagging +), Nt = max tension (kN, ETABS P tension +) over group elements and combinations;
    Vu_d = max |V2| at x = d and L - d (linear interpolation between 0.5 m stations; exact for uniform load)."""
    geo = {g['element']: g for g in GEO[design]}
    rows = []   # (element, combo, x, P, V2, M3)
    for r in rd_csv(os.path.join(P3, design + '_pattern_forces.csv')):
        rows.append((r['element'], r['combo'], float(r['x_m']), float(r['P_ETABS_kN']), float(r['V2_ETABS_kN']), float(r['M3_ETABS_kNm'])))
    for r in rd_csv(os.path.join(RAW, design + '_station_forces.csv')):
        if r['type'] == 'beam' and r['case'] in ('U1', 'U2'):
            rows.append((r['element'], r['case'], float(r['x_m']), float(r['P_ETABS_kN']), float(r['V2_ETABS_kN']), float(r['M3_ETABS_kNm'])))
    out = {}
    for g in GROUPS:
        els = [e for e, v in geo.items() if v['section'] == g]
        d_mm = float(GRP[design][g]['d_mm'])
        mu_top = mu_bot = nt = vu = 0.0
        series = {}
        for (e, c, x, P, V, M) in rows:
            if e not in els: continue
            mu_top = max(mu_top, -M); mu_bot = max(mu_bot, M); nt = max(nt, P)
            series.setdefault((e, c), []).append((x, V))
        for (e, c), pts in series.items():
            pts.sort(); L = float(geo[e]['L_m'])
            for xq in (d_mm / 1000.0, L - d_mm / 1000.0):
                for i in range(len(pts) - 1):
                    if pts[i][0] - 1e-9 <= xq <= pts[i + 1][0] + 1e-9:
                        t = (xq - pts[i][0]) / (pts[i + 1][0] - pts[i][0]); v = pts[i][1] + t * (pts[i + 1][1] - pts[i][1]); vu = max(vu, abs(v)); break
        out[g] = (mu_top, mu_bot, nt, vu)
    return out


wb = Workbook()
HDR = Font(bold=True); FILL_IN = PatternFill('solid', fgColor='FFF2CC'); FILL_F = PatternFill('solid', fgColor='E2EFDA'); FILL_H = PatternFill('solid', fgColor='D9E1F2')


def hdr(ws, r, labels, c0=1):
    for i, t in enumerate(labels):
        c = ws.cell(r, c0 + i, t); c.font = HDR; c.fill = FILL_H; c.alignment = Alignment(wrap_text=True, vertical='top')


# ------------------------------------------------------------------ OkuBeni
ws0 = wb.active; ws0.title = 'OkuBeni'
notes = [
    'V3 bagimsiz lifli kontrol calisma kitabi (EX2_V3_PLAN sec.4, sec.10) - 2026-11-20, Claude Code. TASLAK: Critic + IA onayi bekler.',
    'Her hesaplanan hucre FORMULDUR (AGENTS kural 2). Sari hucreler girdi: kaynak etiketi sutun basliginda/kaynak satirinda yazili.',
    'Kaynak etiketleri: PROGRAM (donmus kampanya-4 ikilisi, evalonly; DLL SHA 04_Results/ex2/v3_etabs/evalonly/sha_check.txt); ETABS-DOGRUDAN (raw_patterns/*_beam_groups.csv);',
    '   UYGULAMA-BAGIMSIZ-YENIDEN-HESAP (bu kitaptaki formuller). "Bagimsiz" yalniz UYGULAMA bagimsizligidir: ayni fR verisi, ayni model denklemleri (SFRC beton cekme blogu fib MC2010 5.6 + ACI 22.2).',
    'ETABS lif katkisini hesaplamaz; ETABS ile dogrulanan yalniz lifsiz kisimdir. Bu kitap ETABS-LIF-KATKISIZ sutunlarini lif kapasitesiyle birlestirmez, yalniz ETABS turevi talebi (Mu_E, Vu_E) bagimsiz lifli kapasiteyle karsilastirir.',
    'Talep: Mu, Nt ve Vu dogrudan ETABS istasyon kuvvetlerinden (24 desen PC01-PC24 + U1/U2); Vu x = d ve L - d dogrusal enterpolasyon (0,5 m istasyonlar). ETABS gerekli As (lifsiz, eksenel dahil) yalniz bilgi sutunudur (Egilme!T).',
    'UYARI: K1 ve K2 ayni testin iki yuzudur: programin saglanan As degeri bir cubuk duzeni degil, Ms icin cozulmus surekli koktur; K2 = 1,0000 emniyet payi gostermez. K1-K5 kodlama/aritmetik hatasini dislar, MODEL dogrulugunu degil. K2/K4 tolerans +0,0005: programin As degerinin 0,1 mm2 yuvarlamasi ve Mu 0,01 kNm yuvarlamasi.'
    'Yasak iddialar: "ETABS lifli kirisi dogruladi", "ACI uyumlu", "lifli optimum". fR verisi gizli tedarikci verisidir; karakteristik oldugu DOGRULANAMADI (fR x 0,8 varyanti bayrakli).',
    'fR x 0,8 ve MC2010-yerel kesme biçimi (dVF gamma_c = 1,5, ayri phi uygulanmaz) varyantlari BAYRAKLI duyarlilik satirlaridir; ana kapi fR x 1,0 ve ana kesme formatidir.',
    'Eksik (bu kitapta yok): Ie/sehim bagimsiz kontrolu (sehim bacagi ayri paket), kolon donati/etriye bagimsiz hesabi (kolon donati maliyeti PROGRAM etiketli, toplamdan cikarilarak alindi).',
]
for i, t in enumerate(notes, 1): ws0.cell(i, 1, t)
ws0.column_dimensions['A'].width = 180

# ------------------------------------------------------------------ Malzeme
wm = wb.create_sheet('Malzeme')
mat = [('fc (MPa)', 30.0, 'C30 (Ex2Problem.Fc; EX2_SPEC)'), ('fy (MPa)', 420.0, 'ACI/ A06'), ('Es (MPa)', 200000.0, 'ACI 20.2.2.2'),
       ('eps_cu', 0.003, 'ACI 22.2.2.1'), ('beta1', None, 'ACI Tablo 22.2.2.4.3 (formul)'), ('gamma_F', 1.5, 'MC2010 Tablo 5.6-1 (lif kismi katsayi, eglme)'),
       ('eps_Fu', 0.02, 'MC2010 5.6.4: degisken dagilim %2'), ('w_max (mm)', 2.5, 'MC2010 5.6.4: 2,5 mm'), ('CMOD3 (mm)', 2.5, 'MC2010 5.6-6'),
       ('phi_v', 0.75, 'ACI 21.2.1(b)'), ('fyt (MPa)', 420.0, 'ACI'), ('Av (mm2), iki kollu O10', None, 'formul'),
       ('fctk,min (MPa)', None, 'MC2010 Tablo 5.1-1 (formul): 0,7 x 0,30 fck^(2/3)'), ('wu kesme (mm)', 1.5, 'fib Bull.56 Vol.2 Denk. 7.7-4 metni'),
       ('celik yogunlugu (kg/m3)', 7850.0, 'Ex2Evaluator.SteelDensity'), ('etriye ortu merkezi (mm)', 45.0, 'Ex2Evaluator.StirrupCover'), ('kanca (x O)', 12.0, 'Ex2Evaluator.HookLen'),
       ('O etriye (mm)', 10.0, 'BeamShearGravity.StirrupDia'),
       ('Beton C30 (TL/m3)', 3649.35, 'PriceSet.ConcreteC30 (CSIDB 15.150.1006)'), ('Donati malzeme (TL/kg)', 24.2, 'PriceSet.RebarMaterial'),
       ('Iscilik O<=12 (TL/ton)', 46482.43, 'PriceSet.RebarLabourSmall'), ('Iscilik O>12 (TL/ton)', 44681.18, 'PriceSet.RebarLabourLarge'),
       ('Kalip (TL/m2)', 873.03, 'PriceSet.Formwork'), ('ETABS fyt (MPa)', 413.685, 'V2-a ETABS sabiti'), ('ETABS Vc katsayisi', 0.166, 'V2-a ETABS sabiti'),
       ('ETABS Av/s tabani (mm2/mm)', 0.20833, 'ETABS_Av_s min tabani (0,35 b/420, b = 250)')]
hdr(wm, 1, ['Parametre', 'Deger', 'Kaynak'])
M = {}
for i, (nm, val, src) in enumerate(mat, 2):
    wm.cell(i, 1, nm); wm.cell(i, 3, src)
    if val is not None: wm.cell(i, 2, val).fill = FILL_IN
    M[nm] = f'Malzeme!$B${i}'
r_b1 = 2 + [m[0] for m in mat].index('beta1'); wm.cell(r_b1, 2, f'=IF({M["fc (MPa)"].split("!")[1]}<=28,0.85,IF({M["fc (MPa)"].split("!")[1]}>=55,0.65,0.85-0.05*({M["fc (MPa)"].split("!")[1]}-28)/7))').fill = FILL_F
r_av = 2 + [m[0] for m in mat].index('Av (mm2), iki kollu O10'); wm.cell(r_av, 2, f'=2*PI()*{M["O etriye (mm)"].split("!")[1]}^2/4').fill = FILL_F
r_fk = 2 + [m[0] for m in mat].index('fctk,min (MPa)'); wm.cell(r_fk, 2, f'=0.7*0.3*{M["fc (MPa)"].split("!")[1]}^(2/3)').fill = FILL_F
FC, FY, ES, ECU, B1, GF, EFU, WMAX, CM3, PHIV, FYT, AV, FCTK, WU15 = (M[k] for k in ['fc (MPa)', 'fy (MPa)', 'Es (MPa)', 'eps_cu', 'beta1', 'gamma_F', 'eps_Fu', 'w_max (mm)', 'CMOD3 (mm)', 'phi_v', 'fyt (MPa)', 'Av (mm2), iki kollu O10', 'fctk,min (MPa)', 'wu kesme (mm)'])
# fR grids
gr0 = len(mat) + 4
wm.cell(gr0 - 1, 1, 'fR1/fR3 karakteristik kabul edilir (DOGRULANAMADI); kaynak: gizli tedarikci tasarim verisi (Evidence/CMOD_test_verileri.xlsx 4D_*, 5D_*), C30; program FibreTable ile ayni transkripsiyon (girdi)').font = HDR
GRID_REF = {}
r = gr0
for ty in TYPES:
    doses, f1, f3 = GRID[ty]
    wm.cell(r, 1, ty + ' doz (kg/m3)'); wm.cell(r + 1, 1, ty + ' fR1 (MPa)'); wm.cell(r + 2, 1, ty + ' fR3 (MPa)')
    for j in range(len(doses)):
        for k, arr in enumerate([doses, f1, f3]): wm.cell(r + k, 2 + j, arr[j]).fill = FILL_IN
    n = len(doses); c1, c2 = L(2), L(1 + n)
    GRID_REF[ty] = (f'Malzeme!${c1}${r}:${c2}${r}', f'Malzeme!${c1}${r + 1}:${c2}${r + 1}', f'Malzeme!${c1}${r + 2}:${c2}${r + 2}', n)
    r += 4
wm.column_dimensions['A'].width = 34; wm.column_dimensions['C'].width = 60


def interp(ty_cell, dose_cell, which):  # which 1 -> fR1, 2 -> fR3 ; formula text using IF on type
    parts = []
    for ty in TYPES:
        d, a1, a3, n = GRID_REF[ty]; arr = a1 if which == 1 else a3
        m = f'MIN(MATCH({dose_cell},{d},1),{n - 1})'
        parts.append(f'IF({ty_cell}="{ty}",INDEX({arr},{m})+({dose_cell}-INDEX({d},{m}))/(INDEX({d},{m}+1)-INDEX({d},{m}))*(INDEX({arr},{m}+1)-INDEX({arr},{m})),')
    return '=IF(' + dose_cell + '<=0,0,' + ''.join(parts) + '0' + ')' * len(parts) + ')'


# ------------------------------------------------------------------ Girdi
wg = wb.create_sheet('Girdi')
cols = ['Tasarim', 'Grup', 'b (mm)', 'h (mm)', 'd (mm)', 'AsUst saglanan (mm2)', 'AsAlt saglanan (mm2)', 'Lif tipi', 'Doz (kg/m3)', 's etriye (mm)',
        'MuUst PROGRAM (kNm)', 'MuAlt PROGRAM (kNm)', 'Nt PROGRAM (kN)', 'Vu_d PROGRAM (kN)', 'Vcf PROGRAM (kN)', 'dVF PROGRAM (kN)',
        'ETABS gerekli AsUst (mm2)', 'ETABS gerekli AsAlt (mm2)', 'ETABS Av/s x=d (mm2/mm)', 'Lif fiyati (TL/kg)', 'fR1 (MPa)', 'fR3 (MPa)', 'Anahtar', 'MuUst ETABS (kNm)', 'MuAlt ETABS (kNm)', 'Nt ETABS (kN)', 'Vu_d ETABS (kN)']
src = ['', '', 'ETABS-DOGRUDAN/geometri', '', 'csv', 'PROGRAM (surekli kok; *_beam_groups.csv prog_AsTop_prov)', 'PROGRAM prog_AsBot_prov', 'x vektoru', 'x vektoru', 'prog_s_mm',
       'PROGRAM evalonly', 'PROGRAM evalonly', 'PROGRAM evalonly (desenli)', 'PROGRAM evalonly', 'PROGRAM evalonly', 'PROGRAM evalonly',
       'ETABS-DOGRUDAN', 'ETABS-DOGRUDAN', 'ETABS-DOGRUDAN', 'program degerlendirme fiyati', 'UYGULAMA-BAGIMSIZ-YENIDEN-HESAP (tablo enterpolasyonu)', 'UYGULAMA-BAGIMSIZ-YENIDEN-HESAP', '', 'ETABS-DOGRUDAN: pattern_forces + U1/U2, max hogging', 'max sagging', 'max cekme (ETABS P)', 'x=d ve L-d enterpolasyon, max |V2|']
hdr(wg, 2, cols)
for i, t in enumerate(src): wg.cell(1, 1 + i, t).font = Font(italic=True, size=8)
EVAL = {d: parse_eval(d) for d in DESIGNS}
GEO = {d: rd_csv(os.path.join(RAW, d + '_geometry.csv')) for d in DESIGNS}
GRP = {d: {r['group']: r for r in rd_csv(os.path.join(RAW, d + '_beam_groups.csv'))} for d in DESIGNS}
XD = {d: parse_x(d) for d in DESIGNS}
GROW = {}   # (design, group) -> row in Girdi
ETD = {d: etabs_demands(d) for d in DESIGNS}
row = 3
for d in DESIGNS:
    for g in GROUPS:
        gc = GRP[d][g]; bv = EVAL[d]['beam'][g]; b, h, ty, dose = XD[d][g]
        assert abs(float(gc['b_mm']) - b) < 1e-9 and abs(float(gc['h_mm']) - h) < 1e-9, (d, g)
        vals = [d, g, float(gc['b_mm']), float(gc['h_mm']), float(gc['d_mm']), float(gc['prog_AsTop_prov']), float(gc['prog_AsBot_prov']), ty or '-', float(dose), float(gc['prog_s_mm']),
                float(bv['MuTop']), float(bv['MuBot']), float(bv['Nt_kN']), float(bv['Vu_d']), float(bv['Vcf']), float(bv['dVF']),
                float(gc['ETABS_TopReq_max']), float(gc['ETABS_BotReq_max']), float(gc['ETABS_Av_s_at_d']), PRICE[d]]
        for j, v in enumerate(vals): wg.cell(row, 1 + j, v).fill = FILL_IN
        wg.cell(row, 21, interp(f'$H{row}', f'$I{row}', 1)).fill = FILL_F
        wg.cell(row, 22, interp(f'$H{row}', f'$I{row}', 2)).fill = FILL_F
        wg.cell(row, 23, f'=A{row}&"|"&B{row}')
        for j, v in enumerate(ETD[d][g]): wg.cell(row, 24 + j, v).fill = FILL_IN
        GROW[(d, g)] = row; row += 1
for c in range(1, 28): wg.column_dimensions[L(c)].width = 13
wg.row_dimensions[2].height = 45

# ------------------------------------------------------------------ Bisect blocks (flexure)
wbz = wb.create_sheet('Bisect')
NIT = 46
BLK = {}   # (design, group, face, scale) -> dict of result cell refs
brow = 1
wbz.cell(brow, 1, 'Eglme: SFRC kesit, tarafsiz eksen c ikiye bolme (c = (lo+hi)/2), lcs = max(h - c, 0,2 h) tutarli (c ile ayni anda), denge: 0,85 fc b min(beta1 c,h) - As fs - b f1 = 0. Eksenel cekme Nt: As_b = As - Nt/(0,9 fy) (phi dogrulamasi ayri hucrede).').font = HDR
brow = 3


def block(d, g, face, scale):
    global brow
    gr = GROW[(d, g)]
    r0 = brow
    title = f'{d} {g} {face} fRx{scale}'
    wbz.cell(r0, 1, title).font = HDR
    lab = ['b', 'h', 'd', 'As', 'Nt (N)', 'As_b', 'fR1', 'fR3', 'fts', 'beta1']
    for i, t in enumerate(lab): wbz.cell(r0 + 1, 1 + i, t).font = HDR
    asc = 'F' if face == 'Ust' else 'G'
    wbz.cell(r0 + 2, 1, f'=Girdi!C{gr}'); wbz.cell(r0 + 2, 2, f'=Girdi!D{gr}'); wbz.cell(r0 + 2, 3, f'=Girdi!E{gr}')
    wbz.cell(r0 + 2, 4, f'=Girdi!{asc}{gr}'); wbz.cell(r0 + 2, 5, f'=Girdi!Z{gr}*1000')
    wbz.cell(r0 + 2, 6, f'=D{r0 + 2}-E{r0 + 2}/(0.9*{FY})')
    wbz.cell(r0 + 2, 7, f'=Girdi!U{gr}*{scale}'); wbz.cell(r0 + 2, 8, f'=Girdi!V{gr}*{scale}')
    wbz.cell(r0 + 2, 9, f'=0.45*G{r0 + 2}'); wbz.cell(r0 + 2, 10, f'={B1}')
    hdrs = ['i', 'lo', 'hi', 'c', 'lcs', 'wu', 'ftu', 'yu', 'l', 'k', 'f1', 'f2', 'Cc', 'fs', 'bal']
    for i, t in enumerate(hdrs): wbz.cell(r0 + 3, 1 + i, t).font = HDR
    P = r0 + 2
    b, h, dd, asb, fR1, fR3, fts, b1 = (f'$A${P}', f'$B${P}', f'$C${P}', f'$F${P}', f'$G${P}', f'$H${P}', f'$I${P}', f'$J${P}')
    first = r0 + 4
    for it in range(NIT):
        r = first + it
        wbz.cell(r, 1, it)
        if it == 0:
            wbz.cell(r, 2, f'=0.0001*{dd}'); wbz.cell(r, 3, f'={h}')
        else:
            wbz.cell(r, 2, f'=IF(O{r - 1}>0,B{r - 1},D{r - 1})'); wbz.cell(r, 3, f'=IF(O{r - 1}>0,D{r - 1},C{r - 1})')
        wbz.cell(r, 4, f'=(B{r}+C{r})/2')
        wbz.cell(r, 5, f'=MAX({h}-D{r},0.2*{h})')
        wbz.cell(r, 6, f'=MIN(E{r}*{EFU},{WMAX})')
        wbz.cell(r, 7, f'=MAX(0,{fts}-F{r}/{CM3}*({fts}-0.5*{fR3}+0.2*{fR1}))')
        wbz.cell(r, 8, f'=F{r}*D{r}/(E{r}*{ECU})')
        wbz.cell(r, 9, f'=MIN({h}-D{r},H{r})')
        wbz.cell(r, 10, f'=({fts}-G{r})/H{r}')
        wbz.cell(r, 11, f'=({fts}*I{r}-J{r}*I{r}^2/2)/{GF}')
        wbz.cell(r, 12, f'=({fts}*I{r}^2/2-J{r}*I{r}^3/3)/{GF}')
        wbz.cell(r, 13, f'=0.85*{FC}*{b}*MIN({b1}*D{r},{h})')
        wbz.cell(r, 14, f'=MIN({FY},{ES}*{ECU}*({dd}-D{r})/D{r})')
        wbz.cell(r, 15, f'=M{r}-{asb}*N{r}-{b}*K{r}')
    last = first + NIT - 1
    res = last + 1
    wbz.cell(res, 1, 'SONUC').font = HDR
    labs = ['c', 'a', 'eps_t', 'phi', 'Mn (Nmm)', 'phiMn (Nmm)', 'lcs', 'w_alt/wu (>1: lif bolgesi kesildi)']
    for i, t in enumerate(labs): wbz.cell(res + 1, 2 + i, t).font = HDR
    rr = res + 2
    wbz.cell(rr, 2, f'=D{last}')
    wbz.cell(rr, 3, f'=MIN({b1}*B{rr},{h})')
    wbz.cell(rr, 4, f'={ECU}*({dd}-B{rr})/B{rr}')
    wbz.cell(rr, 5, f'=IF(D{rr}<={FY}/{ES},0.65,IF(D{rr}>=0.005,0.9,0.65+(0.9-0.65)*(D{rr}-{FY}/{ES})/(0.005-{FY}/{ES})))')
    wbz.cell(rr, 6, f'={asb}*N{last}*({dd}-C{rr}/2)+{b}*((B{rr}-C{rr}/2)*K{last}+L{last})')
    wbz.cell(rr, 7, f'=E{rr}*F{rr}')
    wbz.cell(rr, 8, f'=E{last}')
    wbz.cell(rr, 9, f'=E{last}*{ECU}*({h}-B{rr})/B{rr}/F{last}')
    BLK[(d, g, face, scale)] = {'c': f'Bisect!$B${rr}', 'eps': f'Bisect!$D${rr}', 'phi': f'Bisect!$E${rr}', 'Mn': f'Bisect!$F${rr}', 'phiMn': f'Bisect!$G${rr}',
                                'lcs': f'Bisect!$H${rr}', 'wr': f'Bisect!$I${rr}', 'resid': f'Bisect!$O${last}', 'asb': f'Bisect!$F${P}'}
    brow = rr + 3


for d in FIBRE_DESIGNS:
    for g in GROUPS:
        if XD[d][g][3] > 0:
            for sc in SCALES:
                for face in ['Ust', 'Alt']: block(d, g, face, sc)
for c in range(1, 16): wbz.column_dimensions[L(c)].width = 12

# ------------------------------------------------------------------ Egilme summary
we = wb.create_sheet('Egilme')
eh = ['Tasarim', 'Grup', 'Yuz', 'fR olcegi', 'As saglanan', 'As_b (Nt dusulmus)', 'phiMn BAGIMSIZ (kNm)', 'phi', 'eps_t', 'lcs (mm)', 'w_alt/wu', 'denge artigi (N)',
      'Ms PROGRAM (kNm)', 'phiMn_bag / Ms_prog (K1: 0,99-1,01)', 'As_E LIFSIZ gerekli (mm2; ETABS-LIF-KATKISIZ, eksenel dahil)', 'Mu ETABS kuvvet (kNm)', 'Ms_E (kNm) = Mu - Nt(d-h/2)', 'D/C = Ms_E / phiMn_bag (K2: <=1)', 'D/C = Ms_prog / phiMn_bag', 'As_E lifsiz gerekli / As saglanan (lif kredisi gostergesi)']
hdr(we, 1, eh)
EROW = {}
er = 2
for (d, g, face, sc), ref in BLK.items():
    gr = GROW[(d, g)]
    mu = 'K' if face == 'Ust' else 'L'; ase = 'Q' if face == 'Ust' else 'R'; asc = 'F' if face == 'Ust' else 'G'
    we.cell(er, 1, d); we.cell(er, 2, g); we.cell(er, 3, face); we.cell(er, 4, sc)
    we.cell(er, 5, f'=Girdi!{asc}{gr}'); we.cell(er, 6, f'={ref["asb"]}')
    we.cell(er, 7, f'={ref["phiMn"]}/1000000'); we.cell(er, 8, f'={ref["phi"]}'); we.cell(er, 9, f'={ref["eps"]}'); we.cell(er, 10, f'={ref["lcs"]}'); we.cell(er, 11, f'={ref["wr"]}'); we.cell(er, 12, f'={ref["resid"]}')
    ntp = f'Girdi!M{gr}*1000'; nte = f'Girdi!Z{gr}*1000'; ecc = f'(Girdi!E{gr}-Girdi!D{gr}/2)'
    we.cell(er, 13, f'=MAX(Girdi!{mu}{gr}*1000000-{ntp}*{ecc},0)/1000000')
    we.cell(er, 14, f'=G{er}/M{er}')
    we.cell(er, 15, f'=Girdi!{ase}{gr}')
    muE = 'X' if face == 'Ust' else 'Y'
    we.cell(er, 16, f'=Girdi!{muE}{gr}')
    we.cell(er, 17, f'=MAX(P{er}*1000000-{nte}*{ecc},0)/1000000')
    we.cell(er, 18, f'=Q{er}/G{er}'); we.cell(er, 19, f'=M{er}/G{er}')
    we.cell(er, 20, f'=O{er}/E{er}')
    EROW[(d, g, face, sc)] = er; er += 1
EL = er - 1
for c in range(1, 21): we.column_dimensions[L(c)].width = 14
we.row_dimensions[1].height = 60

# ------------------------------------------------------------------ Kesme
wk = wb.create_sheet('Kesme')
kh = ['Tasarim', 'Grup', 'fR olcegi', 'b', 'h', 'd', 'Doz', 'AsUst', 'Nt (kN)', 'fR1', 'fR3', 'fts', 'fFtuk (wu=1,5)', 'gecerli (fR3/fR1>0,5 ve doz>0)', 'k', 'rho_l', 'VRdF(fFtuk, gc=1) (kN)', 'VRdF(0, gc=1) (kN)',
      'dVF gc=1 (kN) BAGIMSIZ', 'dVF gc=1,5 (kN)', 'Vc,ACI (kN)', 'Eksenel carpan (22.5.7.1)', 'Vc,f = Vc*AF + dVF (kN)', 's (mm)', 'Vs saglanan (kN)', 'phiVn ana (kN)', 'phiVn MC2010-yerel (kN)',
      'Vc,f PROGRAM (kN)', 'Vc,f bag/prog (K3: 0,99-1,01)', 'dVF PROGRAM (kN)', 'Vu_d PROGRAM (kN)', 'D/C = Vu_prog / phiVn', 'ETABS Av/s x=d', 'Vu_E (kN) ETABS-Av/s turevi (- = Av,min tabani; capraz kontrol)', 'D/C = Vu_Eforce / phiVn ana (K4: <=1)', 'D/C = Vu_Eforce / phiVn MC2010-yerel', 'Vu_d ETABS kuvvet (kN)']
hdr(wk, 1, kh)
KROW = {}
kr = 2
for d in FIBRE_DESIGNS:
    for g in GROUPS:
        for sc in SCALES:
            gr = GROW[(d, g)]; r = kr
            wk.cell(r, 1, d); wk.cell(r, 2, g); wk.cell(r, 3, sc)
            wk.cell(r, 4, f'=Girdi!C{gr}'); wk.cell(r, 5, f'=Girdi!D{gr}'); wk.cell(r, 6, f'=Girdi!E{gr}'); wk.cell(r, 7, f'=Girdi!I{gr}'); wk.cell(r, 8, f'=Girdi!F{gr}'); wk.cell(r, 9, f'=Girdi!Z{gr}')
            wk.cell(r, 10, f'=Girdi!U{gr}*C{r}'); wk.cell(r, 11, f'=Girdi!V{gr}*C{r}'); wk.cell(r, 12, f'=0.45*J{r}')
            wk.cell(r, 13, f'=MAX(0,L{r}-{WU15}/{CM3}*(L{r}-0.5*K{r}+0.2*J{r}))')
            wk.cell(r, 14, f'=AND(G{r}>0,J{r}>0,K{r}/MAX(J{r},0.000001)>0.5)')
            wk.cell(r, 15, f'=MIN(2,1+SQRT(200/F{r}))'); wk.cell(r, 16, f'=H{r}/(D{r}*F{r})')
            vr = lambda ff, gc: f'MAX((0.18/{gc})*O{r}*(100*P{r}*(1+7.5*{ff}/{FCTK})*{FC})^(1/3),0.035*O{r}^1.5*SQRT({FC}))*D{r}*F{r}/1000'
            wk.cell(r, 17, '=' + vr(f'M{r}', 1)); wk.cell(r, 18, '=' + vr('0', 1))
            wk.cell(r, 19, f'=IF(N{r},MAX(0,Q{r}-R{r}),0)')
            wk.cell(r, 20, f'=IF(N{r},MAX(0,{vr(f"M{r}", 1.5)}-{vr("0", 1.5)}),0)')
            wk.cell(r, 21, f'=0.17*SQRT({FC})*D{r}*F{r}/1000')
            wk.cell(r, 22, f'=MAX(0,1-I{r}*1000/(3.5*D{r}*E{r}))')
            wk.cell(r, 23, f'=U{r}*V{r}+S{r}')
            wk.cell(r, 24, f'=Girdi!J{gr}')
            wk.cell(r, 25, f'=MIN({AV}*{FYT}*F{r}/X{r},0.66*SQRT({FC})*D{r}*F{r})/1000')
            wk.cell(r, 26, f'={PHIV}*(W{r}+Y{r})')
            wk.cell(r, 27, f'={PHIV}*(U{r}*V{r}+Y{r})+T{r}')
            wk.cell(r, 28, f'=Girdi!O{gr}'); wk.cell(r, 29, f'=W{r}/AB{r}'); wk.cell(r, 30, f'=Girdi!P{gr}'); wk.cell(r, 31, f'=Girdi!N{gr}')
            wk.cell(r, 32, f'=AE{r}/Z{r}')
            wk.cell(r, 33, f'=Girdi!S{gr}')
            wk.cell(r, 34, f'=IF(AG{r}>{M["ETABS Av/s tabani (mm2/mm)"]}+0.0001,{PHIV}*(AG{r}*{M["ETABS fyt (MPa)"]}*F{r}+{M["ETABS Vc katsayisi"]}*SQRT({FC})*D{r}*F{r})/1000,"-")')
            wk.cell(r, 37, f'=Girdi!AA{gr}'); wk.cell(r, 35, f'=AK{r}/Z{r}'); wk.cell(r, 36, f'=AK{r}/AA{r}')
            KROW[(d, g, sc)] = r; kr += 1
KL = kr - 1
for c in range(1, 38): wk.column_dimensions[L(c)].width = 13
wk.row_dimensions[1].height = 75

# ------------------------------------------------------------------ Maliyet
wc = wb.create_sheet('Maliyet')
wc.cell(1, 1, 'Maliyet = Miktar x Birim fiyat (kiris kalemleri BAGIMSIZ: beton, kalip, boyuna donati, etriye, lif; kolon beton+kalip BAGIMSIZ; kolon donati+etriye PROGRAM toplamindan kiris donati cikarilarak, PROGRAM etiketli). Birim fiyat: Malzeme sayfasi.').font = HDR
hdr(wc, 3, ['Tasarim', 'Kalem', 'Miktar', 'Birim', 'Birim fiyat (TL)', 'Tutar (TL)', 'Not'])
cr = 4
CS = {}
for d in DESIGNS:
    start = cr
    geo = GEO[d]
    # per-element table on right side (columns J..): element rows
    ev = EVAL[d]
    cost_rows = {}
    # element rows
    er0 = cr
    wc.cell(cr, 9, f'{d} elemanlar').font = HDR
    for i, t in enumerate(['eleman', 'grup', 'L (m)', 'b (mm)', 'h (mm)', 'tip', 'beton (m3)', 'kalip (m2)', 'boyuna donati (kg)', 'etriye (kg)', 'lif (kg)']): wc.cell(cr + 1, 10 + i, t).font = HDR
    rr = cr + 2
    e_first = rr
    for ge in geo:
        g = ge['section']; is_beam = g.startswith('B_')
        wc.cell(rr, 10, ge['element']); wc.cell(rr, 11, g); wc.cell(rr, 12, float(ge['L_m'])).fill = FILL_IN
        wc.cell(rr, 13, float(ge['femWidth_mm'])).fill = FILL_IN; wc.cell(rr, 14, float(ge['femDepth_mm'])).fill = FILL_IN
        wc.cell(rr, 15, 'kiris' if is_beam else 'kolon')
        wc.cell(rr, 16, f'=M{rr}*N{rr}*0.000001*L{rr}')
        wc.cell(rr, 17, f'=IF(O{rr}="kiris",(M{rr}+2*N{rr})*0.001*L{rr},2*(M{rr}+N{rr})*0.001*L{rr})')
        if is_beam:
            gr = GROW[(d, g)]
            wc.cell(rr, 18, f'=(Girdi!F{gr}+Girdi!G{gr})*0.000001*{M["celik yogunlugu (kg/m3)"]}*L{rr}')
            setlen = f'(2*(M{rr}-2*{M["etriye ortu merkezi (mm)"]})+2*(N{rr}-2*{M["etriye ortu merkezi (mm)"]})+2*{M["kanca (x O)"]}*{M["O etriye (mm)"]})*0.001'
            wc.cell(rr, 19, f'=(L{rr}*1000/Girdi!J{gr}+1)*{setlen}*PI()*{M["O etriye (mm)"]}^2/4*0.000001*{M["celik yogunlugu (kg/m3)"]}')
            wc.cell(rr, 20, f'=Girdi!I{gr}*P{rr}')
        else:
            wc.cell(rr, 18, 0); wc.cell(rr, 19, 0); wc.cell(rr, 20, 0)
        rr += 1
    e_last = rr - 1
    sv = lambda col, cond: f'SUMIFS({col}{e_first}:{col}{e_last},O{e_first}:O{e_last},"{cond}")'
    price_long = f'({M["Donati malzeme (TL/kg)"]}+{M["Iscilik O>12 (TL/ton)"]}/1000)'
    price_stir = f'({M["Donati malzeme (TL/kg)"]}+{M["Iscilik O<=12 (TL/ton)"]}/1000)'
    items = [
        ('Kiris betonu', f'={sv("P", "kiris")}', 'm3', f'={M["Beton C30 (TL/m3)"]}', ''),
        ('Kolon betonu', f'={sv("P", "kolon")}', 'm3', f'={M["Beton C30 (TL/m3)"]}', ''),
        ('Kiris kalibi', f'={sv("Q", "kiris")}', 'm2', f'={M["Kalip (TL/m2)"]}', ''),
        ('Kolon kalibi', f'={sv("Q", "kolon")}', 'm2', f'={M["Kalip (TL/m2)"]}', ''),
        ('Kiris boyuna donati', f'={sv("R", "kiris")}', 'kg', f'={price_long}', 'O16 fiyati (RebarPerKg(16))'),
        ('Kiris etriyesi', f'={sv("S", "kiris")}', 'kg', f'={price_stir}', 'O12 fiyati (RebarPerKg(12))'),
        ('Lif', f'={sv("T", "kiris")}', 'kg', PRICE[d], 'program degerlendirme fiyati (TL/kg)'),
    ]
    r_it = cr
    first_it = r_it + 1
    wc.cell(cr, 1, d).font = HDR
    for i, (nm, q, u, p, note) in enumerate(items):
        r = first_it + i
        wc.cell(r, 1, d); wc.cell(r, 2, nm); wc.cell(r, 3, q); wc.cell(r, 4, u); wc.cell(r, 5, p); wc.cell(r, 6, f'=C{r}*E{r}'); wc.cell(r, 7, note)
        if nm == 'Lif': wc.cell(r, 5).fill = FILL_IN
    r_col = first_it + len(items)
    wc.cell(r_col, 1, d); wc.cell(r_col, 2, 'Kolon donati + etriye (PROGRAM: toplam donati - kiris donati)')
    wc.cell(r_col, 3, 'PROGRAM'); 
    wc.cell(r_col, 7, 'PROGRAM etiketli: evalonly toplam donati TL (I) - kiris donati TL (J + K); girdi hucreleri sagda')
    wc.cell(r_col, 6, f'=AF{first_it}-(AG{first_it}+AH{first_it})')
    wc.cell(first_it - 1, 32, 'PROGRAM evalonly: toplam donati (TL)').font = HDR
    wc.cell(first_it - 1, 33, 'program kiris boyuna (TL)').font = HDR
    wc.cell(first_it - 1, 34, 'program kiris etriye (TL)').font = HDR
    wc.cell(first_it, 32, ev['rebar']).fill = FILL_IN; wc.cell(first_it, 33, ev['beams']['long']).fill = FILL_IN; wc.cell(first_it, 34, ev['beams']['stirrup']).fill = FILL_IN
    r_tot = r_col + 1
    wc.cell(r_tot, 1, d); wc.cell(r_tot, 2, 'TOPLAM BAGIMSIZ').font = HDR
    wc.cell(r_tot, 6, f'=SUM(F{first_it}:F{r_col})').font = HDR
    wc.cell(r_tot + 1, 2, 'PROGRAM maliyeti (evalonly Fpen)'); wc.cell(r_tot + 1, 6, ev['cost']).fill = FILL_IN
    wc.cell(r_tot + 2, 2, 'fark (%)  [K5: <= 0,5]'); wc.cell(r_tot + 2, 6, f'=(F{r_tot}-F{r_tot + 1})/F{r_tot + 1}*100')
    wc.cell(r_tot + 3, 2, 'beton+kalip+lif+kiris donati: PROGRAM kalem karsilastirmasi (TL)')
    wc.cell(r_tot + 4, 2, 'beton toplam bag/program (%)'); wc.cell(r_tot + 4, 6, f'=((F{first_it}+F{first_it + 1})-{ev["concrete"]})/{ev["concrete"]}*100')
    wc.cell(r_tot + 5, 2, 'kalip toplam bag/program (%)'); wc.cell(r_tot + 5, 6, f'=((F{first_it + 2}+F{first_it + 3})-{ev["formwork"]})/{ev["formwork"]}*100')
    wc.cell(r_tot + 6, 2, 'kiris boyuna donati bag/program (%)'); wc.cell(r_tot + 6, 6, f'=(F{first_it + 4}-{ev["beams"]["long"]})/{ev["beams"]["long"]}*100')
    wc.cell(r_tot + 7, 2, 'kiris etriye bag/program (%)'); wc.cell(r_tot + 7, 6, f'=(F{first_it + 5}-{ev["beams"]["stirrup"]})/{ev["beams"]["stirrup"]}*100')
    CS[d] = {'diff': f'Maliyet!$F${r_tot + 2}', 'tot': f'Maliyet!$F${r_tot}', 'prog': f'Maliyet!$F${r_tot + 1}'}
    cr = max(rr, r_tot + 9) + 2
wc.column_dimensions['B'].width = 52; wc.column_dimensions['G'].width = 44
for c in 'ACDEF': wc.column_dimensions[c].width = 16

# ------------------------------------------------------------------ Kapilar
wq = wb.create_sheet('Kapilar')
hdr(wq, 1, ['Kapi', 'Olcut', 'Deger', 'Esik', 'Sonuc', 'Kaynak etiketi / not'])
rowq = 2


def gate(name, crit, formula, thr, test, note):
    global rowq
    wq.cell(rowq, 1, name); wq.cell(rowq, 2, crit); wq.cell(rowq, 3, formula); wq.cell(rowq, 4, thr); wq.cell(rowq, 5, test.replace('{r}', str(rowq))); wq.cell(rowq, 6, note); rowq += 1


e1 = lambda col, sc: f'{col}$2:{col}${EL}'
# per-design gates
for d in FIBRE_DESIGNS:
    rows = [EROW[k] for k in EROW if k[0] == d and k[3] == 1.0]
    krows = [KROW[k] for k in KROW if k[0] == d and k[2] == 1.0]
    # use MAXIFS/MINIFS (Excel 2019+)
    gate(f'K1 {d}', 'phiMn bagimsiz / Ms program, EN KUCUK (fR x 1,0)', f'=_xlfn.MINIFS(Egilme!N$2:N${EL},Egilme!A$2:A${EL},"{d}",Egilme!D$2:D${EL},1)', 0.99, '=IF(C{r}>=D{r},"ESIK ICINDE","ESIK DISI")', 'UYGULAMA-BAGIMSIZ-YENIDEN-HESAP vs PROGRAM (program As Ms icin gerekli: oran ~1)')
    gate(f'K1 {d}', 'phiMn bagimsiz / Ms program, EN BUYUK', f'=_xlfn.MAXIFS(Egilme!N$2:N${EL},Egilme!A$2:A${EL},"{d}",Egilme!D$2:D${EL},1)', 1.01, '=IF(C{r}<=D{r},"ESIK ICINDE","ESIK DISI")', '')
    gate(f'K2 {d}', 'D/C eglme = Ms_E / phiMn_bag, EN BUYUK (fR x 1,0)', f'=_xlfn.MAXIFS(Egilme!R$2:R${EL},Egilme!A$2:A${EL},"{d}",Egilme!D$2:D${EL},1)', 1.0, '=IF(C{r}<=D{r}+0.0005,"ESIK ICINDE","ESIK DISI")', 'ETABS-DOGRUDAN kuvvet (24 desen + U1/U2; Mu ve Nt) / BAGIMSIZ lifli kapasite; esik tolerans +0,0005 (PROGRAM kNm 0,01 yuvarlamasi; ETABS kuvvet = FEM kuvvet, fark 0,0000)')
    gate(f'K3 {d}', 'Vc,f bagimsiz / program, EN KUCUK', f'=_xlfn.MINIFS(Kesme!AC$2:AC${KL},Kesme!A$2:A${KL},"{d}",Kesme!C$2:C${KL},1)', 0.99, '=IF(C{r}>=D{r},"ESIK ICINDE","ESIK DISI")', 'UYGULAMA-BAGIMSIZ-YENIDEN-HESAP vs PROGRAM (kNm/kN yuvarlama 0,01)')
    gate(f'K3 {d}', 'Vc,f bagimsiz / program, EN BUYUK', f'=_xlfn.MAXIFS(Kesme!AC$2:AC${KL},Kesme!A$2:A${KL},"{d}",Kesme!C$2:C${KL},1)', 1.01, '=IF(C{r}<=D{r},"ESIK ICINDE","ESIK DISI")', '')
    gate(f'K4 {d}', 'D/C kesme (Vu_E ETABS turevi) EN BUYUK, ana format', f'=_xlfn.MAXIFS(Kesme!AI$2:AI${KL},Kesme!A$2:A${KL},"{d}",Kesme!C$2:C${KL},1)', 1.0, '=IF(C{r}<=D{r}+0.0005,"ESIK ICINDE","ESIK DISI")', 'Vu = ETABS kuvvetten x = d ve L - d (enterpolasyon); tolerans +0,0005')
    gate(f'K4p {d}', 'D/C kesme (Vu PROGRAM) EN BUYUK', f'=_xlfn.MAXIFS(Kesme!AF$2:AF${KL},Kesme!A$2:A${KL},"{d}",Kesme!C$2:C${KL},1)', 1.0, '=IF(C{r}<=D{r}+0.0005,"ESIK ICINDE","ESIK DISI")', 'PROGRAM talep / BAGIMSIZ kapasite')
for d in DESIGNS:
    gate(f'K5 {d}', 'maliyet farki (%) bagimsiz - program', f'={CS[d]["diff"]}', 0.5, '=IF(ABS(C{r})<=D{r},"ESIK ICINDE","ESIK DISI")', 'esik 0,5 % (kolon donati PROGRAM etiketli)')
wq.cell(rowq + 1, 1, 'BAYRAKLI DUYARLILIK (kapi degil, rapor; fR x 0,8 karakteristik olmama riski)').font = HDR
rowq += 2
for d in FIBRE_DESIGNS:
    gate(f'S-fR0.8 {d}', 'D/C eglme EN BUYUK (fR x 0,8; saglanan donati sabit)', f'=_xlfn.MAXIFS(Egilme!R$2:R${EL},Egilme!A$2:A${EL},"{d}",Egilme!D$2:D${EL},0.8)', 1.0, '=IF(C{r}<=D{r}+0.0005,"<=1","> 1 (BAYRAK)")', 'sadece rapor')
    gate(f'S-fR0.8 {d}', 'D/C kesme EN BUYUK (Vu_E; fR x 0,8)', f'=_xlfn.MAXIFS(Kesme!AI$2:AI${KL},Kesme!A$2:A${KL},"{d}",Kesme!C$2:C${KL},0.8)', 1.0, '=IF(C{r}<=D{r}+0.0005,"<=1","> 1 (BAYRAK)")', 'sadece rapor')
    gate(f'S-MC2010 {d}', 'D/C kesme EN BUYUK (MC2010-yerel, fR x 1,0; Vu_E)', f'=_xlfn.MAXIFS(Kesme!AJ$2:AJ${KL},Kesme!A$2:A${KL},"{d}",Kesme!C$2:C${KL},1)', 1.0, '=IF(C{r}<=D{r}+0.0005,"<=1","> 1 (BAYRAK)")', 'sadece rapor')
for c, w in zip('ABCDEF', [18, 56, 12, 8, 14, 80]): wq.column_dimensions[c].width = w

wb.save(OUT)
print('saved', OUT, 'bisect blocks', len(BLK), 'egilme rows', EL - 1, 'kesme rows', KL - 1)
