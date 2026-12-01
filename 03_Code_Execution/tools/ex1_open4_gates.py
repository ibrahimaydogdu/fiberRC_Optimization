# Ö1 open4: V3-B2b / V3-B3 / V3-B1b / V3-SCWB / V3-JT satırlarını mevcut gate_table.md dosyalarından toplar (yeniden ölçüm YOK).
import re, os
R = '04_Results/ex1_v3'; OUT = R + '/open4'
src = []
for c in ('P', 'F1', 'P2', 'Z1', 'L0', 'F2', 'ABC', 'BTO1D'):
    src.append((f'O1-{c}', 'kayıtlı8 (donmuş DLL)', f'{R}/O1-{c}/A/gate_table.md'))
src += [('O1-P (28a+29a DLL, C modu; B-kapıları ölçülemedi)', 'pcr28', f'{R}/pcr28/etabs_O1P/gate_table.md')]
for c in ('P2', 'ACT1', 'Z1', 'L0'):
    src.append((f'O1-{c} (28a+29a DLL)', 'pcr28', f'{R}/pcr28/etabs_O1{c}/gate_table.md'))
for i in range(1, 13):
    src.append((f'R{i:02d}', 'R10', f'{R}/R10/R{i:02d}/A/gate_table.md'))
for i in range(1, 8):
    src.append((f'SC{i}', 'zorlama7', f'{R}/stress_columns/SC{i}/A/gate_table.md'))
src.append(('O1-P (follow-up tekrar, P_rep)', 'followup', f'{R}/followup_etabs/P_rep/gate_table.md'))
src.append(('O1-P2 (follow-up)', 'followup', f'{R}/followup_etabs/P2_A/gate_table.md'))
src.append(('O1-ACT1 (follow-up)', 'followup', f'{R}/followup_etabs/ACT1_A/gate_table.md'))
def row(txt, key):
    for l in txt.split('\n'):
        if l.startswith(f'| {key} |'):
            return [x.strip() for x in l.strip().strip('|').split('|')]
    return None
L = ['| tasarım | küme | V3-B2b (ETABS gereksinimi / sağlanan Av/s; ≤ 1) | V3-B3 (≥ 0,95) | V3-B1b (≤ 1) | V3-SCWB (≤ +%2) | V3-JT (±%5) | kaynak |', '|---|---|---|---|---|---|---|---|']
for lab, grp, p in src:
    if not os.path.exists(p):
        L.append(f'| {lab} | {grp} | dosya YOK | | | | | {p} |'); continue
    t = open(p, encoding='utf-8').read()
    def f(r):
        if r is None: return 'satır yok'
        if r[1][:1] in '<>±' or r[1].startswith('>=') or r[1].startswith('<='):
            meas = r[3] if r[3] != 'aynı' else r[2]
            return f"{meas} → {r[4].replace('*', '')}"
        return f"{r[1]} → {r[3].replace('*', '')}"
    b2b = row(t, 'V3-B2b'); b3 = row(t, 'V3-B3'); b1b = row(t, 'V3-B1b'); sc = row(t, 'V3-SCWB'); jt = row(t, 'V3-JT')
    L.append(f'| {lab} | {grp} | {f(b2b)} | {f(b3)} | {f(b1b)} | {f(sc)} | {f(jt)} | `{p}` |')
open(OUT + '/gate_matrix_open4.md', 'w', encoding='utf-8').write('\n'.join(L) + '\n')
print('\n'.join(L))
