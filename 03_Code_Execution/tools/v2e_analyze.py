# -*- coding: utf-8 -*-
"""V2e teshis analizi (2026-11-23). Girdi: 04_Results/ex3/v2e/etabs/*/diag_beams_*.csv (ve v2d ham CSV). Cikti: 04_Results/ex3/v2e/V2E_TABLES.md.
Etiketler: ETABS-DOGRUDAN = ETABS ciktisi; HESAP = bu betigin formulu ETABS ciktisina karsi. Makale bulgusu degildir."""
import csv, glob, os, io, sys
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
V2E = os.path.join(ROOT, '04_Results', 'ex3', 'v2e')
V2D = os.path.join(ROOT, '04_Results', 'ex3', 'v2d')
PHI = 0.75
PSI = 0.006894757293
def kap(fc): return 2.0 * ((fc / PSI) ** 0.5) * PSI / (fc ** 0.5)   # 2 sqrt(f'c psi) -> MPa, sqrt(MPa) cinsinden katsayi (0,1661)
def load(tag):
    p = os.path.join(V2E, 'etabs', tag, 'diag_beams_%s.csv' % tag)
    if not os.path.exists(p): return None
    return list(csv.DictReader(open(p, encoding='utf-8-sig'), delimiter=';'))
out = io.open(os.path.join(V2E, 'V2E_TABLES.md'), 'w', encoding='utf-8')
def pr(s=''): out.write(s + '\n')
pr('# V2e tablolari (betik: `03_Code_Execution/tools/v2e_analyze.py`; hiçbiri makale bulgusu değildir)\n')

# ---- (a) PatLLF taramasi
pr('## A. PatLLF taraması (n1, G oturumu; ETABS-DOĞRUDAN; alt yüz gerekli As, mm², eleman içi en büyük istasyon değeri)\n')
tags = ['PL0', 'PL025', 'PL035', 'PL04', 'PL05', 'PL075', 'PL1']
labels = {'PL0': '0', 'PL025': '0,25', 'PL035': '0,35', 'PL04': '0,4', 'PL05': '0,5', 'PL075': '0,75', 'PL1': '1,0'}
combos = ['G01', 'G02', 'G05', 'G10', 'G11']
pr('| PatLLF | ' + ' | '.join('%s E21 / E27' % c for c in combos) + ' |')
pr('|---|' + '---|' * len(combos))
for t in tags:
    R = load('n1_' + t)
    if R is None: continue
    cells = []
    for cw in combos:
        v = []
        for el in ('E21', 'E27'):
            rows = [r for r in R if r['state'] == '0' and r['selected_combo'] == cw and r['elem'] == el]
            v.append('%.1f' % max(float(r['botreq_mm2']) for r in rows) if rows else '-')
        cells.append(' / '.join(v))
    pr('| %s | ' % labels[t] + ' | '.join(cells) + ' |')
pr('\nKontrol eden kombinasyon adı (BotCombo) tüm PatLLF değerlerinde seçili kombinasyonun kendisidir; ETABS özeti ayrı bir "desen kombinasyonu" adı vermez. state 1 (varsa ETABS ekli kombinasyonları kapatma): ETABS StartDesign sonrası kullanıcı dışı kombinasyon sayısı günlükte (`DIAG-B2`).\n')

# ---- (c) kesme tasarimi
pr('## C. ETABS kesme tasarımı: formül yeniden üretimi (HESAP ↔ ETABS-DOĞRUDAN)\n')
pr('Formül: Av/s = (Vu/φ − Vc) / (fyt · d); φ = 0,75; d = h − örtü(girilen); Vu = ETABS kuvvet çıktısı uç istasyonu (x = 0 ve x = L; yük kombinasyonu seçili); Vc = κ √f\'c b d, κ = 2√f\'c(psi) dönüşümüyle %.4f; fyt = min(girilen fy; 413,685 MPa = 60 ksi) (üçüncü sütun: fyt = 420 sabit). Hata = formül / ETABS − 1, yalnız Av,min üstü istasyonlar.\n' % kap(30))
pr('| Koşu | örtü (mm) | fy girişi (MPa) | d = h − örtü (mm) | n istasyon | maks |hata| fyt = min(giriş; 413,685) | maks |hata| fyt=420 (κ=0,1661) | ACI sabitleriyle (0,17; 420) oran aralığı |')
pr('|---|---|---|---|---|---|---|---|')
def shear_rows(tag, h, b, cover, fyin):
    R = load(tag)
    if R is None: return None
    d = h - cover
    e413 = []; e420 = []; aci = []
    for r in R:
        if r['state'] != '0' or r['elem'] != 'E21': continue
        loc = float(r['loc_m'])
        if loc not in (0.0, 6.0): continue
        if r['etabs_V2_first_kN'] == '': continue
        v = abs(float(r['etabs_V2_first_kN'] if loc == 0 else r['etabs_V2_last_kN'])) * 1000.0
        e = float(r['vreq_mm2_per_mm'])
        amin = max(0.062 * 30 ** 0.5, 0.35) * b / min(fyin, 413.685)
        if e <= amin * 1.02: continue
        vc = kap(30) * 30 ** 0.5 * b * d
        e413.append(abs(((v / PHI - vc) / (min(fyin, 413.685) * d)) / e - 1.0))
        e420.append(abs(((v / PHI - vc) / (420.0 * d)) / e - 1.0))
        aci.append(((v / PHI - 0.17 * 30 ** 0.5 * b * d) / (420.0 * d)) / e)
    return d, len(e413), (max(e413) if e413 else None), (max(e420) if e420 else None), ((min(aci), max(aci)) if aci else None)
for tag, cover, fyin in [('n1_cov50', 50, 420), ('n1_PL0', 60, 420), ('n1_cov70', 70, 420), ('n1_fy500', 60, 500), ('n1_fy400', 60, 400)]:
    r = shear_rows(tag, 450, 250, cover, fyin)
    if r is None: continue
    d, n, a, b_, c = r
    pr('| %s | %d | %d | %d | %d | %s | %s | %s |' % (tag, cover, fyin, d, n, ('%.1e' % a) if a is not None else '-', ('%.1e' % b_) if b_ is not None else '-', ('%.3f–%.3f' % c) if c else '-'))
out.close()
print('yazildi', os.path.join(V2E, 'V2E_TABLES.md'))
