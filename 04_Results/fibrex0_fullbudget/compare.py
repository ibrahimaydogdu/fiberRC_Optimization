import glob,os,re,csv,statistics as st
R=os.path.dirname(os.path.abspath(__file__))
def parse(d):
    f=glob.glob(d+'/*.csv')
    if not f: return None
    L=[l.rstrip('\n') for l in open(f[0],encoding='utf-8')]
    meta=dict(zip(L[1].split(',')[0::2],L[1].split(',')[1::2]))
    cost=float(re.search(r'Fpen,([\d.]+)',L[2]).group(1))
    xs=L[3]
    h=[(int(a),float(b)) for a,b in (l.split(',') for l in L[L.index('history_FE,best')+1:] if l)]
    return dict(fes=int(meta['FEs']),pred=int(meta['predesignEvals']),x0=float(meta['x0cost']),cost=cost,x=xs,h=h,fx=meta.get('fibreX0'))
def at(h,fe):  # best-so-far at search-FE fe (None if no feasible yet)
    v=None
    for f,b in h:
        if f<=fe: v=b
        else: break
    return v
cells=[(m,a) for m in('BTO','ATO') for a in('C','ABC')]
seeds=sorted({int(re.search(r's(\d+)$',p).group(1)) for p in glob.glob(R+'/out/*_s100?') if os.path.isdir(p)})
rows=[];out=[]
out.append('method,arm,seed,fx0_cost,fx1_cost,diff_pct(fx1-fx0)/fx0,fx0_searchFE,fx1_searchFE,fx0_pred,fx1_pred,x_identical,fx0_cost_at_9637searchFE,fx1_cost_at_9637searchFE,fx0_totalFE,fx1_totalFE')
for m,a in cells:
    for s in seeds:
        r0=parse(f'{R}/out/{m}_{a}_fx0_s{s}');r1=parse(f'{R}/out/{m}_{a}_fx1_s{s}')
        if not r0 or not r1: continue
        c0=at(r0['h'],9637);c1=at(r1['h'],9637)
        out.append(f"{m},{a},{s},{r0['cost']:.2f},{r1['cost']:.2f},{100*(r1['cost']-r0['cost'])/r0['cost']:.3f},{r0['fes']},{r1['fes']},{r0['pred']},{r1['pred']},{r0['x']==r1['x']},{c0:.2f},{c1:.2f},{r0['fes']+r0['pred']},{r1['fes']+r1['pred']}")
        rows.append((m,a,s,r0,r1))
open(R+'/paired_final.csv','w').write('\n'.join(out)+'\n')
# FE-median curves (total-FE axis: history FE counted as search FE + predesign offset)
grid=[1000,2000,3000,5000,7500,9637,10000]
cv=['method,arm,n,totalFE,median_fx0,median_fx1,diff_pct,n_feasible_fx0,n_feasible_fx1']
cvs=['method,arm,n,searchFE,median_fx0,median_fx1,diff_pct']
txt=[]
for m,a in cells:
    rs=[r for r in rows if r[0]==m and r[1]==a]
    if not rs: continue
    n=len(rs)
    d=[100*(r[4]['cost']-r[3]['cost'])/r[3]['cost'] for r in rs]
    w1=sum(1 for r in rs if r[4]['cost']<r[3]['cost']);w0=sum(1 for r in rs if r[4]['cost']>r[3]['cost']);t=n-w1-w0
    txt.append(f"{m} {a} n={n}: final fx1<fx0 in {w1}, fx1>fx0 in {w0}, equal {t}; median paired diff {st.median(d):.3f}% (min {min(d):.3f}, max {max(d):.3f}); median cost fx0 {st.median(r[3]['cost'] for r in rs):.0f} fx1 {st.median(r[4]['cost'] for r in rs):.0f}")
    for g in grid:
        # total-FE axis: search FE = g - pred
        v0=[at(r[3]['h'],g-r[3]['pred']) for r in rs];v1=[at(r[4]['h'],g-r[4]['pred']) for r in rs]
        f0=[x for x in v0 if x is not None];f1=[x for x in v1 if x is not None]
        if len(f0)==n and len(f1)==n:
            m0,m1=st.median(f0),st.median(f1);cv.append(f'{m},{a},{n},{g},{m0:.0f},{m1:.0f},{100*(m1-m0)/m0:.3f},{len(f0)},{len(f1)}')
        else: cv.append(f'{m},{a},{n},{g},NA(feasible<n),NA,NA,{len(f0)},{len(f1)}')
        g2=g if g<=9637 else None
        if g2:
            v0=[at(r[3]['h'],g2) for r in rs];v1=[at(r[4]['h'],g2) for r in rs]
            if None not in v0+v1:
                m0,m1=st.median(v0),st.median(v1);cvs.append(f'{m},{a},{n},{g2},{m0:.0f},{m1:.0f},{100*(m1-m0)/m0:.3f}')
open(R+'/fe_median_curves_totalFE.csv','w').write('\n'.join(cv)+'\n')
open(R+'/fe_median_curves_searchFE.csv','w').write('\n'.join(cvs)+'\n')
open(R+'/summary.txt','w').write('\n'.join(txt)+'\n')
print('\n'.join(txt));print('\n'.join(cv))
