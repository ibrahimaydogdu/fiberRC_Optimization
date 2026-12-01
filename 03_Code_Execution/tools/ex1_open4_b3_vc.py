# Ö1 open4 B3: Vc katsayısı duyarlılığı. ETABS Vc ≈ 0,1661·√f'c (Ö3 V2e gözlemi) ↔ 0,17·√f'c (ACI 318M-14 Tablo 22.5.5.1).
# Girdi: ex1_open4_b3.py'nin <kod>_B3_rows.csv dosyaları (d = h − 60; vp, vg kN; etabs = VareaE). Kullanım: python -I -X utf8 ex1_open4_b3_vc.py <dizin> <kod>...
import csv, math, sys
d0 = sys.argv[1]
print('| tasarım | Vc=0,17√f\'c, fyt 420: kiriş zarfı min / med | E411 satır min | Vc=0,1661√f\'c, fyt 420: min / med | E411 satır min | Vc=0,1661√f\'c, fyt 413,69: min / med / maks | E411 satır min |')
print('|---|---|---|---|---|---|---|')
for code in sys.argv[2:]:
    rows = list(csv.DictReader(open(f'{d0}/{code}_B3_rows.csv', encoding='utf-8')))
    cells = []
    for cvc, fyt in ((0.17, 420.0), (0.1661, 420.0), (0.1661, 413.69)):
        per = {}; e411 = []
        for r in rows:
            b = float(r['b']); dd = float(r['h']) - 60.0; fc = float(r['fc'])
            vp = float(r['vp_kN']) * 1e3; ve = vp + float(r['vg_kN']) * 1e3
            vc = cvc * math.sqrt(fc) * b * dd
            am = max(0.062 * math.sqrt(fc) * b / 420.0, 0.35 * b / 420.0)
            a = max(max(ve / 0.75 - (0 if vp >= 0.5 * ve else vc), 0) / (fyt * dd), am)
            per.setdefault(r['beam'], []).append((a, float(r['etabs'])))
            if r['combo'].startswith('E411'): e411.append(a / float(r['etabs']))
        v = sorted(max(x[0] for x in l) / max(x[1] for x in l) for l in per.values())
        cells.append((v[0], v[len(v) // 2], v[-1], min(e411)))
    c = cells
    print(f"| {code} | {c[0][0]:.3f} / {c[0][1]:.3f} | {c[0][3]:.3f} | {c[1][0]:.3f} / {c[1][1]:.3f} | {c[1][3]:.3f} | {c[2][0]:.3f} / {c[2][1]:.3f} / {c[2][2]:.3f} | {c[2][3]:.3f} |")
