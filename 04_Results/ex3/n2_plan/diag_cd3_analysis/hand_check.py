import os
import re,glob,math,sys,os
sys.path.insert(0,'/tmp'); 
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'hand_pm.py')).read().split("for name,")[0])
out=[]
for d in sorted(glob.glob('N2-*')):
    t=open(d+'/stdout.txt',encoding='utf-8',errors='replace').read().splitlines()
    grp=d.split('_')[1]; el=d.split('_')[2]
    kol=[l for l in t if l.startswith('KOLON '+grp+':')][0]
    m=re.search(r'(\d+) x (\d+).*NBars (\d+)',kol); b,h,nb=int(m.group(1)),int(m.group(2)),int(m.group(3))
    prog=float(re.search(r'program D/C.*? ([0-9.]+)$',[l for l in t if 'DIAG-D program D/C' in l][0]).group(1))
    # PMM envelope rows
    i=[k for k,l in enumerate(t) if 'Concrete Column PMM Envelope' in l][0]
    rows=[]
    for l in t[i+1:]:
        if l.startswith('DIAG-D'): break
        p=l.strip().split('|')
        if len(p)>=10 and p[1]==el.replace('E','C') or (len(p)>=10 and p[2]==el):
            try: rows.append((float(p[5]),float(p[6] or 0),float(p[7] or 0),float(p[9]),p[4]))
            except: pass
    rows=[r for r in rows if r[3]>0]
    r=max(rows,key=lambda r:r[3]); P,Mj,Mn_,et,loc=r
    # As from design summary
    j=[k for k,l in enumerate(t) if 'Concrete Column Design Summary' in l][0]
    As=None
    for l in t[j+1:]:
        if l.startswith('DIAG-D'): break
        p=l.strip().split('|')
        if len(p)>10 and p[2]==el: As=float(p[10])*1e6; break
    Asf=As/2.0 if nb==4 else None
    res=[]
    for (Dj,Dn) in [(h,b),(b,h)]:
        Bj=b if Dj==h else h; Bn=h if Dn==b else b
        mj=phiMn(Bj,Dj,P,As_face=Asf)[0]; mn=phiMn(Bn,Dn,P,As_face=Asf)[0]
        a1,a2=abs(Mj)/mj,abs(Mn_)/mn
        res.append((a1+a2,math.hypot(a1,a2)))
    print('%-18s %dx%d nb=%d As=%.0f P=%.1f Mmaj=%.1f Mmin=%.1f | ETABS %.3f prog %.3f prog/E %.2f | hand lin %.3f/%.3f SRSS %.3f/%.3f'%(d,b,h,nb,As,P,Mj,Mn_,et,prog,prog/et,res[0][0],res[1][0],res[0][1],res[1][1]))
