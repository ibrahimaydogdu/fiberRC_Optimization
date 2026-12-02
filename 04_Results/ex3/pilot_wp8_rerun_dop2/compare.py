import glob,os,re,sys,hashlib
old='../pilot_wp8'; new='.'
def norm(path):
    out=[]
    for l in open(path,encoding='utf-8').read().splitlines():
        if l.startswith('#'): 
            l=re.sub(r'Ex3Model built=\S+','',l)
        if l.startswith('method,'):
            l=re.sub(r',wallSeconds,[^,]*,secPerFE,[^,]*','',l)
        out.append(l)
    return out
def cost(path):
    for l in open(path,encoding='utf-8'):
        if l.startswith('bestFeasible,'): return l.split(',')[2]
tot=0;ident_full=0;ident_cost=0;diffs=[]
for st in ('stageA','stageB'):
    for f in sorted(glob.glob(os.path.join(new,st,'EX3_*.csv'))):
        o=os.path.join(old,st,os.path.basename(f))
        if not os.path.exists(o): diffs.append((f,'old missing')); continue
        tot+=1
        a,b=norm(f),norm(o)
        ident_full+= a==b
        ident_cost+= cost(f)==cost(o)
        if a!=b:
            nd=[i for i,(x,y) in enumerate(zip(a,b)) if x!=y]
            diffs.append((os.path.basename(f),'lines differ %d (len %d/%d) first=%s; cost new=%s old=%s'%(len(nd),len(a),len(b),nd[:3],cost(f),cost(o))))
print('files compared',tot,'identical after dropping wallSeconds/secPerFE/build-time:',ident_full,'identical bestFeasible cost string:',ident_cost)
for d in diffs: print(d)
