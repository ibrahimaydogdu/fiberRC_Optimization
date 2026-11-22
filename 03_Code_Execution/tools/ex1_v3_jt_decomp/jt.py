import re,glob,os,math,sys,json
ROOT="f:/My Drive/MyProjects/Makale Çalışmaları/2027/SedaDoktora3/04_Results/ex1_v3/"
designs={}
for p in sorted(glob.glob(ROOT+"stress_columns/SC*/A/console_all.txt")):
    designs[os.path.normpath(p).split(os.sep)[-3]]=p
for p in sorted(glob.glob(ROOT+"R10/R*/A/console_all.txt")):
    designs[os.path.normpath(p).split(os.sep)[-3]]=p
def beta1(fc): return 0.85 if fc<=28 else max(0.65,0.85-0.05*(fc-28)/7)
def Mn(b,d,As,fc,fy=525.0):
    # reproduce AciBeam.Flexure (Es=200000, ecu=0.003)
    Es=200000.;ecu=0.003;b1=beta1(fc)
    c=As*fy/(0.85*fc*b*b1);fs=fy
    if ecu*(d-c)/c<fy/Es:
        qa=0.85*fc*b*b1;qb=As*Es*ecu
        c=(-qb+math.sqrt(qb*qb+4*qa*qb*d))/(2*qa);fs=min(fy,Es*ecu*(d-c)/c)
    a=As*fs/(0.85*fc*b)
    return As*fs*(d-a/2)  # N.mm
def parse(p):
    t=open(p,encoding="utf-8",errors="replace").read().splitlines()
    cg={};bg={};joint={};colve={}
    for l in t:
        m=re.match(r"COLGROUP (\S+) B=(\S+) H=(\S+) fc=(\S+) rho=(\S+) AsTotal=(\S+)",l)
        if m: cg[m[1]]=dict(B=float(m[2]),H=float(m[3]),fc=float(m[4]),rho=float(m[5]))
        m=re.match(r"BEAMGROUP (\S+) B=(\S+) H=(\S+) fc=(\S+) AsTop=(\S+) AsBot=(\S+) fibre=(\S+)",l)
        if m: bg[m[1]]=dict(B=float(m[2]),H=float(m[3]),fc=float(m[4]),top=float(m[5]),bot=float(m[6]),fib=m[7])
        m=re.match(r"JOINT (C\d+) joint shear ratio ETABS (\S+) program (\S+) \|",l)
        if m: joint[m[1]]=(float(m[2]),float(m[3]))
        m=re.match(r"COLVE (C\d+) design shear ETABS (\S+) kN \[(\S+)\] production (\S+) kN",l)
        if m: colve[m[1]]=(float(m[2]),float(m[4]))
    return cg,bg,joint,colve
def ctype(i,j):
    ci=i in(0,3); cj=j in(0,2)
    return "CCorner" if ci and cj else ("CInter" if (not ci and not cj) else "CEdge")
H=3000.0
def jointcalc(cg,bg,i,j,k,coefmode="prog",vk=1.0,fy=420.0):
    sg="S12" if k<=2 else "S34"
    c=cg[f"{ctype(i,j)}_{sg}"]
    out={}
    hasAbove=k<4
    # faces
    nbx=(i>0)+(i<3); nby=(j>0)+(j<2)
    bx=bg["Bx_"+sg]; by=bg["By_"+sg]
    faceX=nbx if bx["B"]>=0.75*c["B"] else 0
    faceY=nby if by["B"]>=0.75*c["H"] else 0
    nconf=faceX+faceY
    for d in (0,1):
        b=bx if d==0 else by; n=nbx if d==0 else nby
        if n==0: continue
        top,bot=b["top"],b["bot"]; dd=b["H"]-60
        mt=Mn(b["B"],dd,top,b["fc"]); mb=Mn(b["B"],dd,bot,b["fc"])
        if n==2: as12=top+bot; mpr=mt+mb
        else: as12=max(top,bot); mpr=max(mt,mb)
        vkol=mpr/H if hasAbove else 0.0
        Vu0=1.25*fy*as12
        hC=c["H"] if d==0 else c["B"]; bC=c["B"] if d==0 else c["H"]
        bj=min(bC,b["B"]+hC)
        if coefmode=="prog": coef=1.7 if nconf==4 else (1.2 if (nconf==3 or faceX==2 or faceY==2) else 1.0)
        elif coefmode=="one": coef=1.0
        elif coefmode=="inline":   # only beams in the shear direction
            f=faceX if d==0 else faceY; coef=1.2 if f==2 else 1.0
        elif coefmode=="transv":
            f=faceY if d==0 else faceX; coef=1.2 if f==2 else 1.0
        phiVn=0.85*coef*math.sqrt(c["fc"])*bj*hC
        out[d]=dict(Vu0=Vu0,Vkol=vkol,Vu=max(Vu0-vk*vkol,0),phiVn=phiVn,coef=coef,bj=bj,hC=hC,r=max(Vu0-vk*vkol,0)/phiVn,as12=as12,mpr=mpr,nconf=nconf)
    return out
if __name__=="__main__":
    rows=[]
    for nm,p in designs.items():
        cg,bg,joint,colve=parse(p)
        for cn,(e,pg) in joint.items():
            i,j,k=int(cn[1]),int(cn[2]),int(cn[3])
            o=jointcalc(cg,bg,i,j,k)
            rp=max(v["r"] for v in o.values())
            rows.append((nm,cn,e,pg,rp))
    # reproduce program
    err=[abs(r[4]/r[3]-1) for r in rows if r[3]>0]
    print("n",len(rows),"program reproduction max rel err",max(err),"median",sorted(err)[len(err)//2])
    bad=[r for r in rows if r[3]>0 and abs(r[4]/r[3]-1)>0.01]
    print(len(bad),bad[:10])
