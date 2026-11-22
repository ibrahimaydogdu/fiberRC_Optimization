import csv,statistics as st,re,collections
R=list(csv.DictReader(open("jt_offline_863.csv")))
f=lambda r,k:float(r[k])
# margins file
M={}
for l in csv.reader(open("../margins/all_T0_margins.csv")):
    d={}
    for c in l[5:]:
        k,v=c.split("=",1); d[k]=float(v) if v not in("",) else None
    M[l[3]]=(float(l[2]),d,l[1])
# match by file+cost+fibre
byk={}
for l in csv.reader(open("../margins/all_T0_margins.csv")):
    byk[(l[3],round(float(l[2]),3))]=l
miss=0;rows=[]
for r in R:
    l=byk.get((r['file'],round(f(r,'cost_src'),3)))
    if l is None: miss+=1; continue
    d={c.split("=")[0]:float(c.split("=")[1]) for c in l[5:]}
    rows.append((r,d))
print("matched",len(rows),"miss",miss)
dif=[abs(d['JS']-(1-f(r,'ratioP'))) for r,d in rows]
print("JS margin vs 1-ratioP max diff",max(dif))
# binding
cnt=collections.Counter(); 
for r,d in rows:
    d2=dict(d); d2['JS_ABC']=1-f(r,'ratioABC')
    kmin=min(d,key=lambda k:d[k]); cnt[kmin]+=1
print("argmin margin among {PM,SCWB,JS,DR,Q,BSH,CSH} (program JS):",cnt)
cnt2=collections.Counter()
for r,d in rows:
    d2=dict(d); d2['JS']=1-f(r,'ratioABC'); cnt2[min(d2,key=lambda k:d2[k])]+=1
print("with ABC JS:",cnt2)
for k in ['PM','SCWB','JS','DR','Q','BSH','CSH']:
    v=[d[k] for r,d in rows]; print(k,"min margin %.4f med %.4f"%(min(v),st.median(v)))
v=[1-f(r,'ratioABC') for r in R];print("JS ABC margin min %.4f med %.4f"%(min(v),st.median(v)))
# near-active counts
for th in (0.01,0.02,0.05,0.10):
    print("th",th,"JS_P margin<th:",sum((1-f(r,'ratioP'))<th for r in R),"JS_ABC margin<th:",sum((1-f(r,'ratioABC'))<th for r in R),"SCWB<th",sum(d['SCWB']<th for r,d in rows))
# group by fibre and arm
def arm(r):
    m=re.search(r'(plain|fibre|ato_alldim|bto_alldim|30k|20k|phase\d)[^/]*/?([A-Za-z_]*)',r['file']); return r['file'].split('/')[1]+'/'+r['file'].split('/')[2]
g=collections.defaultdict(list)
for r in R: g[(r['fibre'])].append(r)
for k,v in sorted(g.items()):
    print("fibre",k,len(v),"maxP %.4f maxABC %.4f minmargin_ABC %.4f cheapest %.1f"%(max(f(x,'ratioP') for x in v),max(f(x,'ratioABC') for x in v),1-max(f(x,'ratioABC') for x in v),min(f(x,'cost_src') for x in v)))
    ch=min(v,key=lambda x:f(x,'cost_src')); print("  cheapest",ch['file'],f(ch,'ratioP'),f(ch,'ratioABC'),ch['jointABC'])
    feas=[x for x in v if f(x,'ratioABC')<=1]; print("  cheapest feasible ABC",min(f(x,'cost_src') for x in feas),len(feas),len(v))
g=collections.defaultdict(list)
for r in R: g[arm(r)].append(r)
print("per arm (dir) : n, maxP, maxABC, cost-min, nviolABC")
for k,v in sorted(g.items()):
    print(k,len(v),"%.4f %.4f %.0f"%(max(f(x,'ratioP') for x in v),max(f(x,'ratioABC') for x in v),min(f(x,'cost_src') for x in v)),sum(int(x['nviolABC'])>0 for x in v))
top=sorted(R,key=lambda r:-f(r,'ratioABC'))[:5]
for r in top: print("TOP",r['file'],r['fibre'],f(r,'cost_src'),f(r,'ratioP'),f(r,'ratioABC'),r['jointP'],r['jointABC'],r['nCapActive'])
print("designs with cap active (any joint)",sum(int(r['nCapActive'])>0 for r in R),"sum",sum(int(r['nCapActive']) for r in R))
print("ABC increase vs P >1%:",sum(f(r,'ratioABC')/f(r,'ratioP')>1.01 for r in R)," >5%",sum(f(r,'ratioABC')/f(r,'ratioP')>1.05 for r in R), "<0.99:",sum(f(r,'ratioABC')/f(r,'ratioP')<0.99 for r in R))
print("A != P :",sum(abs(f(r,'ratioA')/f(r,'ratioP')-1)>1e-9 for r in R),"; AC/A max",max(f(r,'ratioAC')/f(r,'ratioA') for r in R),min(f(r,'ratioAC')/f(r,'ratioA') for r in R))
print("ABC != AC :",sum(abs(f(r,'ratioABC')/f(r,'ratioAC')-1)>1e-9 for r in R))
# hypothetical: what factor on ratio would be needed to flip? max ratio 
print("headroom factor min (1/maxABC)",1/max(f(r,'ratioABC') for r in R))
