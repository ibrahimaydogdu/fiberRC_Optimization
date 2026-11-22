import io,contextlib,re
with contextlib.redirect_stdout(io.StringIO()):
    import roof3
from roof3 import *
import statistics as st
def summ(p):
    rows={}; on=False
    for l in open(p,encoding="utf-8",errors="replace"):
        if l.startswith("DISPLAYTABLE Concrete Joint Design Summary"): on=True; continue
        if l.startswith("DISPLAYTABLE") and on: break
        if on and l.startswith("   Story"):
            f=l.strip().split("|")
            rows[f[2]]=(float(f[10]),float(f[12]))
    return rows
def perdir(cg,bg,i,j,k,rulename):
    sg="S12" if k<=2 else "S34"
    c=cg[f"{ctype(i,j)}_{sg}"]
    nbx=(i>0)+(i<3); nby=(j>0)+(j<2)
    bx=bg["Bx_"+sg]; by=bg["By_"+sg]
    cx=nbx if bx["B"]>=0.75*c["B"] else 0
    cy=nby if by["B"]>=0.75*c["H"] else 0
    o=jointcalc(cg,bg,i,j,k,"one",0.0); out={}
    for d,v in o.items():
        cin,ctr=(cx,cy) if d==0 else (cy,cx)
        cf=rule(rulename,cin,ctr,0,0); s=SC[{1.0:1.0,1.2:1.25,1.7:1.7}[cf]]
        out[d]=v["Vu"]/(v["phiVn"]*s)
    return out
import collections
res=collections.defaultdict(list)
for nm,p in designs.items():
    cg,bg,joint,colve=parse(p); S=summ(p)
    for un,(maj,mn) in S.items():
        # un like C014: i j k
        i,j,k=int(un[1]),int(un[2]),int(un[3])
        if k!=4: continue
        for rn in ("in","prog"):
            pd_=perdir(cg,bg,i,j,k,rn)
            for mapping in ("maj=x","maj=y"):
                ex,ey=(maj,mn) if mapping=="maj=x" else (mn,maj)
                for d,e in ((0,ex),(1,ey)):
                    if d in pd_ and e>0: res[(rn,mapping)].append(pd_[d]/e-1)
for key,v in sorted(res.items()):
    a=[abs(x) for x in v]
    print(key,len(v),"median %.4f max %.3f share<1%% %.2f"%(st.median(a),max(a),sum(x<.01 for x in a)/len(a)))
