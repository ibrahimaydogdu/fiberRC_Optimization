import csv,re,sys
rows=[]
for r in csv.reader(open('all_T0_margins.csv',encoding='utf-8')):
    m={}
    for c in r[5:]:
        k,v=c.split('=');m[k]=float(v)
    rows.append((r[1],float(r[2]),r[3],m))
def run(name,tols):
    out=[]
    for fib in ('0','1'):
        R=[x for x in rows if x[0]==fib]
        base=min(x[1] for x in R)
        ok=[x for x in R if all(x[3][k]>=t for k,t in tols.items())]
        n=len(ok)
        best=min(x[1] for x in ok) if ok else None
        out.append((fib,len(R),n,base,best,(best/base-1)*100 if best else None))
    print(name,tols)
    for o in out: print('  fibre',o[0],'n',o[1],'kalan',o[2],'min',round(o[3],2),'yeni min',None if o[4] is None else round(o[4],2),'artis%',None if o[5] is None else round(o[5],2))
run('A0',{})
for s in (0.01,0.025,0.03,0.05): run('SCWB',{'SCWB':s})
for s in (0.03,0.05): run('JS',{'JS':s})
for s in (0.0005,0.005,0.01,0.03): run('Q',{'Q':s})
run('SCWB+JS+Q',{'SCWB':0.03,'JS':0.03,'Q':0.005})
run('SCWB+JS+Q hi',{'SCWB':0.05,'JS':0.05,'Q':0.01})
