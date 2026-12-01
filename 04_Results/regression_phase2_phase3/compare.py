import glob,os,re,sys
R=os.path.dirname(os.path.abspath(__file__)); P2=os.path.join(R,'..','phase2')
def lines(f): return [l.rstrip('\n') for l in open(f,encoding='utf-8')][1:]  # skip DLL header
def ref(m,scn,arm,seed):
    for f in sorted(glob.glob(f'{P2}/{scn}_{arm}/{m}_{scn}_fr1.00_run*.csv')):
        L=lines(f)
        if re.search(r',seed,%d,'%seed,L[0]): return f,L
    return None,None
rows=[]
for d in sorted(glob.glob(R+'/out3/*_s100?')):
    if not os.path.isdir(d): continue
    n=os.path.basename(d); m,scn,arm,s=n.split('_'); seed=int(s[1:])
    c=glob.glob(d+'/*.csv')
    if not c: rows.append((n,'NO OUTPUT'));continue
    a=lines(c[0]); f,b=ref(m,scn,arm,seed)
    if b is None: rows.append((n,'NO PHASE2 REF'));continue
    norm=lambda l:re.sub(r'run,\d+,','run,N,',l)
    diff=[i for i in range(max(len(a),len(b))) if i>=len(a) or i>=len(b) or norm(a[i])!=norm(b[i])]
    names=['meta','cost','x','feas_summary','violations','history']
    def g(L,k):
        for l in L:
            if l.startswith(k): return l
    meta3=a[0];meta2=b[0]
    st='IDENTICAL' if not diff else 'DIFF lines '+','.join(str(i) for i in diff)
    rows.append((n,st,meta2[:0], re.search(r'FEs,(\d+)',meta2).group(1),re.search(r'FEs,(\d+)',meta3).group(1),
      re.search(r'Fpen,([\d.]+)',b[1]).group(1),re.search(r'Fpen,([\d.]+)',a[1]).group(1),'x same' if g(a,'x,')==g(b,'x,') else 'x differ',
      re.search(r'predesignEvals,(\d+)',meta2).group(1) if 'predesignEvals' in meta2 else '-',re.search(r'predesignEvals,(\d+)',meta3).group(1) if 'predesignEvals' in meta3 else '-'))
print('cell | status | FEs p2 | FEs p3 | cost p2 | cost p3 | x | predFE p2 | predFE p3')
for r in rows: print(' | '.join(str(x) for x in r if x!=''))
print('identical',sum(1 for r in rows if r[1]=='IDENTICAL'),'of',len(rows))
