import sys, numpy as np
from PIL import Image
from scipy import ndimage as ndi
img = np.array(Image.open(sys.argv[1]).convert("RGB")).astype(int)
H,W,_ = img.shape
print("size", W, H)
R,G,B = img[...,0],img[...,1],img[...,2]
green = (G>130)&(R<90)&(B<120)&(G-R>70)
dark = (R<110)&(G<110)&(B<110)
panels = {"a":(70,975,0,540),"b":(1060,1960,0,540),"c":(565,1465,660,1195)}
ranges = {"a":(120,20),"b":(90,15),"c":(70,14)}
for k,(x0,x1,y0,y1) in panels.items():
    sub = dark[y0:y1, x0:x1]
    rows = sub.sum(axis=1)
    cand = [y0+i for i in range(len(rows)) if rows[i] > 0.55*(x1-x0)]
    # cluster
    cl=[]; 
    for y in cand:
        if cl and y-cl[-1][-1]<=3: cl[-1].append(y)
        else: cl.append([y])
    ys=[np.mean(c) for c in cl]
    print(k,"gridline rows", [round(v,1) for v in ys])
print("--- yesil egri uc noktalari")
cal = {"a":(518.0,20.5,0,120),"b":(518.0,20.5,0,90),"c":(1174.0,675.5,0,70)}
legend = {"a":(645,960,300,415),"b":(1635,1950,300,415),"c":(1140,1455,958,1072)}
lab,n = ndi.label(green, structure=np.ones((3,3)))
for k,(x0,x1,y0,y1) in panels.items():
    ya0,ya1,m0,m1 = cal[k]
    lx0,lx1,ly0,ly1 = legend[k]
    rows=[]
    for i in range(1,n+1):
        ys,xs = np.where(lab==i)
        if len(ys)<150: continue
        if not (x0<=xs.mean()<=x1 and y0<=ys.mean()<=y1): continue
        if lx0<=xs.mean()<=lx1 and ly0<=ys.mean()<=ly1: continue
        top = ys.argmin(); right = xs.argmax()
        mt = m0+(ya0-ys[top])*(m1-m0)/(ya0-ya1)
        mr = m0+(ya0-ys[right])*(m1-m0)/(ya0-ya1)
        rows.append((xs[right], len(ys), xs[top], ys[top], round(mt,2), xs[right], ys[right], round(mr,2)))
    for r in sorted(rows,key=lambda r:-r[4]): print(k, "n=%d top(x=%d,y=%d) M_top=%.2f | right(x=%d,y=%d) M_right=%.2f"%(r[1],r[2],r[3],r[4],r[5],r[6],r[7]))
print("--- merkez (son 5 sutun)")
for k,(x0,x1,y0,y1) in panels.items():
    ya0,ya1,m0,m1 = cal[k]; lx0,lx1,ly0,ly1 = legend[k]
    for i in range(1,n+1):
        ys,xs = np.where(lab==i)
        if len(ys)<1000: continue
        if not (x0<=xs.mean()<=x1 and y0<=ys.mean()<=y1): continue
        if lx0<=xs.mean()<=lx1 and ly0<=ys.mean()<=ly1: continue
        sel = xs>=xs.max()-4
        yc = ys[sel].mean(); thick = ys[sel].max()-ys[sel].min()+1
        print(k, "xend=%d  M_center=%.2f  (kalinlik %d px = %.2f kNm)"%(xs.max(), m0+(ya0-yc)*(m1-m0)/(ya0-ya1), thick, thick*(m1-m0)/(ya0-ya1)))
