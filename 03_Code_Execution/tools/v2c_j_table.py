#!/usr/bin/env python
# Ö3 V2c J düzeltmesi: eski DLL (0379101b…) ↔ J düzeltmeli DLL (fea9969f…) kapı karşılaştırması. Eşikler aynı; "-J" kimlikli satırlar eski hükümlerin yerine GEÇMEZ.
# Kullanım: python v2c_j_table.py <04_Results/ex3 dizini>  -> v2c_diag/V2C_J_TABLE.md, v2c_j_summary.csv
import os, re, sys, glob, csv
root = sys.argv[1]; v2c = os.path.join(root, 'v2c_diag')
def gates(path):
    out = []
    if not os.path.exists(path): return out
    for ln in open(path, encoding='utf-8-sig', errors='replace'):
        if ln.startswith('GATE|'):
            p = ln.rstrip('\n').split('|')
            if len(p) >= 7: out.append(p[1:])
    return out
def num(s):
    m = re.search(r'%\s*([0-9]+\.[0-9]+(?:E[-+]?[0-9]+)?)', s)
    return float(m.group(1)) if m else None
def stat(s):
    return 'KALDI' if 'KALDI' in s else ('GEÇTİ' if s.startswith('GE') else s)
L = ['# Ö3 V2c: J düzeltmesi öncesi/sonrası kapı karşılaştırması (eşikler aynı; "-J" kimlikli satırlar eski GEÇTİ/KALDI hükümlerinin yerine geçmez)\n']
rows = [['takım', 'tasarım', 'kapı', 'oturum', 'eski_ölçülen_%', 'J_ölçülen_%', 'eski_durum', 'J_durum']]
sets = [('V2a', os.path.join(root, 'v2a', '{d}', 'stdout.txt'), os.path.join(v2c, 'j_v2a', '{d}', 'stdout.txt'), ('V2a-FE2', 'V2a-FE3', 'V2a-FE4', 'V2a-FE4st', 'V2a-G', 'V1-LOAD')),
        ('V2b', os.path.join(root, 'v2b_dc', '{d}', 'console_dc_{d}.txt'), os.path.join(v2c, 'j_v2b', '{d}', 'console_dc_{d}.txt'), ('V2b-COMBO-FZ', 'V2b-COMBO-FE4'))]
for name, oldp, newp, ids in sets:
    L.append('\n## %s\n' % name)
    L.append('| Tasarım | Kapı | Oturum | Eski ölçülen (maks %) | J ölçülen (maks %) | Eski durum | J durum |')
    L.append('|---|---|---|---|---|---|---|')
    for d in ('mid', 'big', 'min', 'ort'):
        go = {(g[0], g[1]): g for g in gates(oldp.format(d=d))}
        gn = {(g[0].replace('-J', ''), g[1]): g for g in gates(newp.format(d=d))}
        for (gid, sess), n in sorted(gn.items()):
            if gid not in ids: continue
            o = go.get((gid, sess))
            on = num(o[3]) if o else None; nn = num(n[3])
            L.append('| %s | %s-J | %s | %s | %s | %s | %s |' % (d, gid, sess, '%.5f' % on if on is not None else (o[3][:40] if o else 'yok'), '%.5f' % nn if nn is not None else n[3][:40], stat(o[5]) if o else '-', stat(n[5])))
            rows.append([name, d, gid + '-J', sess, on, nn, stat(o[5]) if o else '', stat(n[5])])
open(os.path.join(v2c, 'V2C_J_TABLE.md'), 'w', encoding='utf-8').write('\n'.join(L) + '\n')
with open(os.path.join(v2c, 'v2c_j_summary.csv'), 'w', encoding='utf-8-sig', newline='') as fh:
    csv.writer(fh, delimiter=';').writerows(rows)
print('written', len(rows) - 1)
