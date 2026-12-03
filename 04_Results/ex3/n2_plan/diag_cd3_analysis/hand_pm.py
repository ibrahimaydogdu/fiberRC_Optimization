import math
fc=25;fy=420;Es=200000;b1=0.85-0.05*(fc-28)/7; b1=0.85 if fc<=28 else b1
def phiMn(B,D,P_kN,As_face=628.0,dp=60.0):
    # B width, D depth(direction of bending), bars: As_face on each face at dp from face
    d=D-dp; best=None
    # sweep c to get Pn(c); find c with phi*Pn=P
    def pn(c):
        a=min(b1*c,D); Cc=0.85*fc*a*B
        es1=0.003*(c-dp)/c; es2=0.003*(c-d)/c
        f1=max(-fy,min(fy,Es*es1)); f2=max(-fy,min(fy,Es*es2))
        # compression bar force (subtract concrete displaced if in a)
        Fs1=As_face*(f1-(0.85*fc if dp<a else 0)); Fs2=As_face*(f2-(0.85*fc if d<a else 0))
        Pn=Cc+Fs1+Fs2
        Mn=Cc*(D/2-a/2)+Fs1*(D/2-dp)+Fs2*(D/2-d)   # about centroid, N*mm
        et=-es2
        phi=0.65 if et<=fy/Es else (0.9 if et>=0.005 else 0.65+0.25*(et-fy/Es)/(0.005-fy/Es))
        return Pn/1e3,Mn/1e6,phi
    lo,hi=1.0,5*D
    for _ in range(200):
        mid=(lo+hi)/2; Pn,Mn,phi=pn(mid)
        if phi*Pn>P_kN: hi=mid
        else: lo=mid
    Pn,Mn,phi=pn((lo+hi)/2); return phi*Mn,phi,Pn
for name,(B,D) in {'D=300(h=X)':(400,300),'D=400(b=Y)':(300,400)}.items():
    m,phi,pn=phiMn(B,D,79.5); print(name,'phiMn(P=79.5)=%.1f kNm phi=%.2f'%(m,phi))
# ratios for Mmajor=33.0, Mminor=25.78
Mj,Mn_=33.0,25.78
for (Dj,Dn) in [(400,300),(300,400)]:
    mj=phiMn(300 if Dj==400 else 400,Dj,79.5)[0]; mn=phiMn(300 if Dn==400 else 400,Dn,79.5)[0]
    lin=Mj/mj+Mn_/mn; print('major depth',Dj,'minor depth',Dn,'uni major %.3f uni minor %.3f linear-sum %.3f'%(Mj/mj,Mn_/mn,lin),'SRSS %.3f'%math.hypot(Mj/mj,Mn_/mn))
