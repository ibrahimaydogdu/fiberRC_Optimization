"""PCR-30 Ex3 offline tolerance summary (reads 04_Results/ex3/pcr30/tol_*.csv produced by Ex3PcrTol; writes tol_summary.csv). ETABS-free.
Usage: python pcr30_ex3_summary.py <repo_root>"""
import csv, sys, os

root = sys.argv[1] if len(sys.argv) > 1 else '.'
d = os.path.join(root, '04_Results/ex3/pcr30')
pools = [('PLAIN_main', 'random_PLAIN_main'), ('FIBRE_main', 'random_FIBRE_main'), ('PLAIN_fullbox', 'random_PLAIN_fullbox')]
L = ['havuz,senaryo,n_kayitli_uygun,n_kalan,en_ucuz_taban_TL,en_ucuz_yeni_TL,artis_yuzde,tavan_T0_korundu,orta_nokta_korundu']
fx = [r for r in csv.DictReader(open(os.path.join(d, 'tol_fixed_points.csv'))) if 'ERROR' not in r['x']]


def scen_fn(name):
    # returns (ok(r), dcost(r))
    parts = name.split('+')

    def ok(r):
        for p in parts:
            if p.startswith('AVSDEM') and int(r['trip_' + p]) > 0: return False
            if p.startswith('AVSALL') and int(r['trip_' + p]) > 0: return False
            if p == 'CD2_0.07' and r['CD2_0.07_ok'] != '1': return False
            if p.startswith('B1B') and r['ok_' + p] not in ('1',): return False
        return True

    def dc(r):
        s = 0.0
        for p in parts:
            if p.startswith('AVS') or p.startswith('B1B'):
                s += float(r['dCost_' + p])
        return s
    return ok, dc


scens = ['AVSDEM_0.075', 'AVSALL_0.075', 'AVSALL_0.1', 'CD2_0.07', 'CD2_0.07+AVSDEM_0.075', 'CD2_0.07+AVSALL_0.075', 'B1B_0.1', 'B1B_0.3', 'B1B_0.34', 'CD2_0.07+AVSALL_0.075+B1B_0.3']
for arm, fn in pools:
    R = [r for r in csv.DictReader(open(os.path.join(d, 'tol_%s.csv' % fn))) if 'ERROR' not in r['x']]
    base = min(float(r['cost_eval']) for r in R)
    for s in scens:
        if 'B1B' in s and arm == 'FIBRE_main':
            L.append('%s,%s,%d,na,%.2f,na,na,na,na' % (arm, s, len(R), base)); continue
        ok, dc = scen_fn(s)
        K = [r for r in R if ok(r)]
        best = min(float(r['cost_eval']) + dc(r) for r in K) if K else None
        cl = [r for r in fx if r['arm'] == arm and r['label'] == 'CEILING']
        md = [r for r in fx if r['arm'] == arm and r['label'] == 'MID']
        L.append('%s,%s,%d,%d,%.2f,%s,%s,%s,%s' % (arm, s, len(R), len(K), base, '' if best is None else '%.2f' % best, '' if best is None else '%.3f' % ((best / base - 1) * 100),
                 'evet' if cl and ok(cl[0]) else 'HAYIR', 'evet' if md and ok(md[0]) else 'HAYIR'))
open(os.path.join(d, 'tol_summary.csv'), 'w', encoding='utf-8').write('\n'.join(L) + '\n')
print('\n'.join(L))
