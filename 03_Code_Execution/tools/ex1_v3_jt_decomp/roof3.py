from jt import *
import statistics as st
SC={1.0:0.9966,1.25:1.2457,1.7:1.6609}
def rule(name,cin,ctr,nb_in,nb_tr):
    n=cin+ctr
    if name=="prog": return 1.7 if n==4 else (1.2 if n==3 or cin==2 or ctr==2 else 1.0)  # program (faceX==2 or faceY==2)
    if name=="in": return 1.7 if (n==4) else (1.2 if (n==3 or cin==2) else 1.0)
    if name=="tr": return 1.7 if (n==4) else (1.2 if (n==3 or ctr==2) else 1.0)
    if name=="n3": return 1.7 if n==4 else (1.2 if n==3 else 1.0)
    if name=="in_only": return 1.7 if n==4 else (1.2 if cin==2 else 1.0)
    if name=="n4_only": return 1.7 if n==4 else 1.0
def pred(cg,bg,i,j,k,name,vk=1.0,etabsscale=True):
    sg="S12" if k<=2 else "S34"
    c=cg[f"{ctype(i,j)}_{sg}"]
    nbx=(i>0)+(i<3); nby=(j>0)+(j<2)
    bx=bg["Bx_"+sg]; by=bg["By_"+sg]
    cx=nbx if bx["B"]>=0.75*c["B"] else 0
    cy=nby if by["B"]>=0.75*c["H"] else 0
    o=jointcalc(cg,bg,i,j,k,"one",vk)
    best=0
    for d,v in o.items():
        cin,ctr=(cx,cy) if d==0 else (cy,cx)
        cf=rule(name,cin,ctr,0,0)
        s=SC[{1.0:1.0,1.2:1.25,1.7:1.7}[cf]] if etabsscale else cf
        best=max(best,v["Vu"]/(v["phiVn"]*s))
    return best
data=[(nm,)+parse(p) for nm,p in designs.items()]
for name in ("prog","in","tr","n3","in_only","n4_only"):
  for kk,label in (((4,),"roof,Vkol=0"),((1,2,3),"non-roof Vkol=prog")):
    errs=[]
    for nm,cg,bg,joint,colve in data:
        for cn,(e,pg) in joint.items():
            i,j,k=int(cn[1]),int(cn[2]),int(cn[3])
            if k not in kk: continue
            errs.append(pred(cg,bg,i,j,k,name,1.0)/e-1)
    a=[abs(x) for x in errs]
    print(name,label,len(a),"median|err| %.4f  max|err| %.3f  share<1%%: %.2f  min %.3f max %.3f"%(st.median(a),max(a),sum(x<0.01 for x in a)/len(a),min(errs),max(errs)))
