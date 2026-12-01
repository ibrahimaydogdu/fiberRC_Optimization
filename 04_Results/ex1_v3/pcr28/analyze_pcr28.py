import csv,sys,statistics as st
d='04_Results/ex1_v3/pcr28/'
def load(f):
    return list(csv.DictReader(open(d+f,encoding='utf-8')))
fr,ll,a28,a29,both=[load(f) for f in ['r_frozen.csv','r_fix_legacy_legacy.csv','r_28a.csv','r_29a.csv','r_28a_29a.csv']]
ex=lambda r:(r['idx'],r['file'],r['method'],r['fibre'],r['fibreprice'],r['cost_eval'],r['T_eval'],r['violated_constraints'])
n=len(fr); print('rows',n,[len(x) for x in (ll,a28,a29,both)])
# regression: frozen vs fix(legacy,legacy): cost,T,viol identical
print('REG frozen vs fix legacy/legacy: cost,T,viol identical', sum(ex(a)==ex(b) for a,b in zip(fr,ll)),'/',n)
# jt ratio ref vs offline
off={r['file']+'|'+r['fibre']+'|'+r['price']:r for r in csv.DictReader(open('04_Results/ex1_v3/jt_offline/jt_offline_863.csv',encoding='utf-8'))}
def key(r): return r['file']+'|'+r['fibre']+'|'+r['fibreprice']
mx=0;mxa=0;miss=0
for l,b in zip(ll,both):
    o=off.get(key(l))
    if o is None: miss+=1; continue
    mx=max(mx,abs(float(l['jt_max_ratio'])-float(o['ratioP']))/float(o['ratioP']))
    mxa=max(mxa,abs(float(b['jt_max_ratio'])-float(o['ratioA']))/float(o['ratioA']))
print('JT ratio: fix legacy vs offline ratioP max rel diff',mx,'; 29a(code) vs offline ratioA (independent) max rel diff',mxa,'; missing keys',miss)
def summ(name,rows):
    T=[float(r['T_eval']) for r in rows]; cost=[float(r['cost_eval']) for r in rows]
    cs=[float(r['cost_src']) for r in rows]
    dc=[c-s for c,s in zip(cost,cs)]
    jt=[float(r['jt_max_ratio']) for r in rows]
    print(f'{name}: T>0 {sum(t>0 for t in T)}/{n}; cost changed {sum(abs(x)>1e-6 for x in dc)}/{n}; JT max ratio min/med/max {min(jt):.4f}/{st.median(jt):.4f}/{max(jt):.4f}; JT>1 {sum(j>1 for j in jt)}; JT>0.95 {sum(j>0.95 for j in jt)}; min margin {1-max(jt):.4f}')
    return jt
j0=summ('frozen-equivalent (legacy/legacy)',ll)
j28=summ('28a only',a28)
j29=summ('29a only',a29)
jb=summ('28a+29a',both)
# 28a result identical to earlier shearfix reeval
old=list(csv.DictReader(open('04_Results/ex1_v3/shearfix/reeval_863.csv',encoding='utf-8')))
print('28a (rebuilt) vs earlier shearfix/reeval_863.csv cost,T,viol,Av/s string identical',sum((a['cost_eval'],a['T_eval'],a['violated_constraints'],a['beam_groups_AvConf_Sconf_zeroVc_Ve_crush'])==(b['cost_eval'],b['T_eval'],b['violated_constraints'],b['beam_groups_AvConf_Sconf_zeroVc_Ve_crush']) for a,b in zip(a28,old)),'/',n)
# 29a effect
ratio=[b/a for a,b in zip(j0,j29)]
print('29a/legacy JT ratio per design: min',min(ratio),'max',max(ratio),'; >1.01:',sum(r>1.01 for r in ratio),'; <0.99:',sum(r<0.99 for r in ratio),'; changed >1e-9:',sum(abs(r-1)>1e-9 for r in ratio))
# cost / T sameness 29a
print('cost_eval identical across all 5 variants:',sum(len({r['cost_eval'] for r in rs})==1 for rs in zip(fr,ll,a28,a29,both)),'/',n)
# lifli vs lifsiz
for lab,f in (('lifsiz',lambda r:r['fibreprice'] and r['fibre']=='0'),('lifli',lambda r:r['fibre']=='1')):
    idx=[i for i,r in enumerate(both) if f(r)]
    print(lab,len(idx),'T>0 (28a+29a)',sum(float(both[i]['T_eval'])>0 for i in idx),'JT max',round(max(float(both[i]['jt_max_ratio']) for i in idx),4))
# best designs
kb=['phase3/bto_alldim/plain_A/BTO_plain_fr1.00_run29.csv','phase3/ato_alldim/fibre_A/ATO_fibre_fr1.00_run17.csv','phase3/fibre_price0/fibre_A/BTO_fibre_fr1.00_run10.csv']
for r0,r1 in zip(ll,both):
    if any(k in r0['file'] for k in kb): print('BEST',r0['file'],r0['fibreprice'],'cost',r1['cost_eval'],'T',r1['T_eval'],'JT',r0['jt_max_ratio'],'->',r1['jt_max_ratio'])
c=sorted(both,key=lambda r:float(r['cost_eval']))
for lab,sel in (('lifsiz min cost T=0',[r for r in both if r['fibre']=='0']),('lifli(90) min cost T=0',[r for r in both if r['fibre']=='1' and r['fibreprice']=='90']),('lifli(0TL) min',[r for r in both if r['fibre']=='1' and float(r['fibreprice'])==0])):
    if sel:
        m=min(sel,key=lambda r:float(r['cost_eval'])); print(lab,m['file'],m['cost_eval'],'T',m['T_eval'])
