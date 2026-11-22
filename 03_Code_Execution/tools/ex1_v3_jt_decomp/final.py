import io,contextlib,re,json
with contextlib.redirect_stdout(io.StringIO()):
    import roof3, vk2
from roof3 import *
from vk2 import sc
import statistics as st
def joint_states(nm,cg,bg,cn):
    i,j,k=int(cn[1]),int(cn[2]),int(cn[3])
    sg="S12" if k<=2 else "S34"
    c=cg[f"{ctype(i,j)}_{sg}"]
    nbx=(i>0)+(i<3); nby=(j>0)+(j<2)
    bx=bg["Bx_"+sg]; by=bg["By_"+sg]
    cx=nbx if bx["B"]>=0.75*c["B"] else 0
    cy=nby if by["B"]>=0.75*c["H"] else 0
    o=jointcalc(cg,bg,i,j,k,"one",0.0)
    s_=sc[nm].get(cn)
    res={}
    det={}
    for d,v in o.items():
        b=bx if d==0 else by; n=nbx if d==0 else nby
        dd=b["H"]-60
        mt=Mn(b["B"],dd,b["top"],b["fc"]); mb=Mn(b["B"],dd,b["bot"],b["fc"])
        mp=(mt+mb) if n==2 else max(mt,mb)
        Mc=(s_["Mcx"] if d==0 else s_["Mcy"])*1e6 if s_ else 1e30
        cin,ctr=(cx,cy) if d==0 else (cy,cx)
        cprog=1.7 if cx+cy==4 else (1.2 if (cx+cy==3 or cx==2 or cy==2) else 1.0)
        cin_=rule("in",cin,ctr,0,0)
        base=v["phiVn"]  # coef 1
        vk_b=mp/3000.0 if k<4 else 0.0
        vk_c=min(mp,Mc)/3000.0 if k<4 else 0.0
        S0=(v["Vu0"]-vk_b)/(base*cprog)
        S1=(v["Vu0"]-vk_b)/(base*cin_)
        S2=(v["Vu0"]-vk_b)/(base*SC[{1.0:1.0,1.2:1.25,1.7:1.7}[cin_]])
        S3=(v["Vu0"]-vk_c)/(base*SC[{1.0:1.0,1.2:1.25,1.7:1.7}[cin_]])
        res[d]=(S0,S1,S2,S3)
        det[d]=dict(Vu0=v["Vu0"]/1e3,Mpr=mp/1e6,Mc=Mc/1e6 if Mc<1e29 else None,vk_b=vk_b/1e3,vk_c=vk_c/1e3,cprog=cprog,cin=cin_,base=base/1e3,bj=v["bj"],hC=v["hC"],cx=cx,cy=cy,nbx=nbx,nby=nby,as12=v["as12"])
    st_=[max(res[d][x] for d in res) for x in range(4)]
    return st_,res,det
allrows=[]
for nm,cg,bg,joint,colve in data:
    for cn,(e,pg) in joint.items():
        s,res,det=joint_states(nm,cg,bg,cn)
        allrows.append(dict(d=nm,cn=cn,e=e,pg=pg,s=s,res=res,det=det,k=int(cn[3])))
def stat(f):
    v=[f(r) for r in allrows]; return min(v),st.median(v),max(v)
print("n joints",len(allrows))
for x,lab in enumerate(["S0 program-rule(hand)","S1 +dir-specific confinement","S2 +ETABS 12/15/20 coefs","S3 +column cap"]):
    mn,md,mx=stat(lambda r:r["s"][x]/r["e"]-1)
    print(lab,"min %.4f med %.4f max %.4f"%(mn,md,mx), "share|err|<=1%%: %.3f; <=2.1%%: %.3f"%(sum(abs(r["s"][x]/r["e"]-1)<=0.01 for r in allrows)/len(allrows),sum(abs(r["s"][x]/r["e"]-1)<=0.0215 for r in allrows)/len(allrows)))
print("\nper design: gate-reported prog/ETABS-1 (min over joints) vs reproduced S0 and S3")
for nm in designs:
    rr=[r for r in allrows if r["d"]==nm]
    g=min(r["pg"]/r["e"]-1 for r in rr); gm=max(r["pg"]/r["e"]-1 for r in rr)
    h0=min(r["s"][0]/r["e"]-1 for r in rr); h0m=max(r["s"][0]/r["e"]-1 for r in rr)
    h3=min(r["s"][3]/r["e"]-1 for r in rr); h3m=max(r["s"][3]/r["e"]-1 for r in rr)
    capn=sum(1 for r in rr if r["k"]<4 and any(r["det"][d]["Mc"] is not None and r["det"][d]["Mc"]<r["det"][d]["Mpr"]-1e-9 for d in r["det"]))
    w=min(rr,key=lambda r:r["pg"]/r["e"]); 
    print(f"{nm}: gate {g*100:.2f}..{gm*100:+.2f}% | hand S0 {h0*100:.2f}..{h0m*100:+.2f}% | S3 {h3*100:.2f}..{h3m*100:+.2f}% | cap-active joints(non-roof) {capn}/36 | worst {w['cn']}")
json.dump([{k:v for k,v in r.items() if k!='res'} for r in allrows],open("rows.json","w"),default=str)
