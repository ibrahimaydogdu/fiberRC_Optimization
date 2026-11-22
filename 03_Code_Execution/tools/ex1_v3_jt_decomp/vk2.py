import io,contextlib,re
with contextlib.redirect_stdout(io.StringIO()):
    import roof3
from roof3 import *
import statistics as st
def scwb(p):
    d={}
    for l in open(p,encoding="utf-8",errors="replace"):
        m=re.match(r"SCWBROW,J(\d+),colElem,(C\d+),ETABS_BC_major,(\S+),ETABS_BC_minor,(\S+),progX_SumMc_kNm,(\S+),progX_SumMb_kNm,(\S+),progY_SumMc_kNm,(\S+),progY_SumMb_kNm,(\S+)",l.strip())
        if m:
            try: d[m[2]]=dict(Mcx=float(m[5]),Mbx=float(m[6]),Mcy=float(m[7]),Mby=float(m[8]),bc1=float(m[3]),bc2=float(m[4]))
            except: pass
    return d
sc={nm:scwb(p) for nm,p in designs.items()}
def predC(nm,cg,bg,cn,kappa,mode):
    i,j,k=int(cn[1]),int(cn[2]),int(cn[3])
    sg="S12" if k<=2 else "S34"
    c=cg[f"{ctype(i,j)}_{sg}"]
    nbx=(i>0)+(i<3); nby=(j>0)+(j<2)
    bx=bg["Bx_"+sg]; by=bg["By_"+sg]
    cx=nbx if bx["B"]>=0.75*c["B"] else 0
    cy=nby if by["B"]>=0.75*c["H"] else 0
    o=jointcalc(cg,bg,i,j,k,"one",0.0)
    best=0
    s_=sc[nm].get(cn)
    for d,v in o.items():
        b=bx if d==0 else by; n=nbx if d==0 else nby
        dd=b["H"]-60
        mt=Mn(b["B"],dd,b["top"],b["fc"]); mb=Mn(b["B"],dd,b["bot"],b["fc"])
        mp=(mt+mb) if n==2 else max(mt,mb)
        Mc=(s_["Mcx"] if d==0 else s_["Mcy"])*1e6 if s_ else 1e30
        if mode=="min": mpe=min(mp,kappa*Mc)
        vk=mpe/3000.0 if k<4 else 0.0
        Vu=max(v["Vu0"]-vk,0)
        cin=cx if d==0 else cy; ctr=cy if d==0 else cx
        cf=rule("in",cin,ctr,0,0); s=SC[{1.0:1.0,1.2:1.25,1.7:1.7}[cf]]
        best=max(best,Vu/(v["phiVn"]*s))
    return best
for kappa in (0.7,0.8,0.9,1.0,1.1,1.2,1.3):
    errs=[]; 
    for nm,cg,bg,joint,colve in data:
        for cn,(e,pg) in joint.items():
            k=int(cn[3])
            if k==4: continue
            errs.append(predC(nm,cg,bg,cn,kappa,"min")/e-1)
    a=[abs(x) for x in errs]
    print(kappa,len(a),"median %.4f max %.3f <1%% %.2f <2%% %.2f <5%% %.2f min %.3f max %.3f"%(st.median(a),max(a),sum(x<.01 for x in a)/len(a),sum(x<.02 for x in a)/len(a),sum(x<.05 for x in a)/len(a),min(errs),max(errs)))
