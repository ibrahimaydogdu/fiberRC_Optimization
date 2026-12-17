import re,collections
rows=[]
for l in open('v0d_log.txt',encoding='utf-8'):
    p=l.rstrip('\n').split('|')
    if len(p)>=12 and p[3] in('Dead','Live') and re.match(r'^\d+$',p[0]):
        rows.append(p)
beam=collections.defaultdict(float)  # (pattern,frame)->|resultant|
peak=collections.defaultdict(float)
kind={}
for p in rows:
    beam[(p[3],p[0])]+=abs(float(p[10])); peak[(p[3],p[0])]=max(peak[(p[3],p[0])],abs(float(p[7])),abs(float(p[8])))
    kind[p[0]]=p[1]
tot=collections.defaultdict(float)
for (pat,f),v in sorted(beam.items(),key=lambda x:(x[0][0],int(x[0][1]))):
    tot[(pat,kind[f])]+=v
for k,v in sorted(tot.items()): print(k,round(v,2))
for pat in('Dead','Live'): print(pat,'TOTAL',round(sum(v for k,v in tot.items() if k[0]==pat),2))
print('peaks per frame (Dead/Live):')
for f in sorted({k[1] for k in beam},key=int):
    print(f,kind[f],'D peak',peak[('Dead',f)],'sum',round(beam[('Dead',f)],2),'| L peak',peak[('Live',f)],'sum',round(beam[('Live',f)],2))
