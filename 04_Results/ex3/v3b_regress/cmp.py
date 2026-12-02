import glob, os, re, sys
keys=('Fpen','cost','x','maxG','bestFeasible_x','bestFeasible','bestFeasible_maxG','feas_summary','sway_summary','errors')
def load(p):
    d={}
    for l in open(p,encoding='utf-8'):
        l=l.rstrip('\n')
        if l.startswith('#') : continue
        k=l.split(',',1)[0]
        d[k]=l
    return d
rows=[]
for f in sorted(glob.glob('tr_t0/*.csv')):
    b=os.path.basename(f); g='tr_t3/'+b
    if not os.path.exists(g): rows.append((b,'T3 yok'));continue
    a=load(f); c=load(g)
    same=[k for k in keys if a.get(k)==c.get(k)]
    diff=[k for k in keys if a.get(k)!=c.get(k)]
    fa=float(a['bestFeasible'].split(',')[2]) if 'bestFeasible' in a else None
    fc=float(c['bestFeasible'].split(',')[2]) if 'bestFeasible' in c else None
    rows.append((b,len(diff),diff,fa,fc,a.get('x')==c.get('x'),a.get('bestFeasible_x')==c.get('bestFeasible_x'),a['feas_summary'].split(',')[5],c['feas_summary'].split(',')[5],a['feas_summary'].split(',')[3] ,c['feas_summary'].split(',')[3]))
for r in rows: print(r)
