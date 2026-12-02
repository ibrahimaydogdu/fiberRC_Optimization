import glob,re,csv,os,statistics as st,sys
d=sys.argv[1]; out=sys.argv[2]
rows=[]
for f in sorted(glob.glob(os.path.join(d,'EX3_*.csv'))):
    L=open(f,encoding='utf-8').read().splitlines()
    g={}
    for l in L:
        p=l.split(',')
        if l.startswith('method,'): g.update({'method':p[1],'run':p[3],'seed':p[5],'FEs':p[7],'scenario':p[9],'wallSeconds':p[15],'secPerFE':p[17]})
        elif l.startswith('Fpen,'): g.update({'cost':p[3],'T':p[5],'feasible':p[7],'fibreZero':p[9]})
        elif l.startswith('x,'): g['x']=' '.join(p[1:])
        elif l.startswith('bestFeasible,'): 
            m=re.search(r'QMax,([\d.eE+-]+),swayStoreyDirs,(\d+),driftRatio,([\d.eE+-]+)',l)
            g['bestFeasible_driftRatio']=m.group(3) if m else ''
            g['bestFeasible_fibreZero']=p[6]; g['bestFeasible_cost']=p[2]
        elif l.startswith('bestFeasible_x,'): g['bestFeasible_x']=' '.join(p[1:])
        elif l.startswith('feas_summary,'): g.update({'feasibleEvals':p[4],'firstFeasibleFE':p[6],'windBindingEvals':p[12],'windBindingBeamEvals':p[14],'windBindingColEvals':p[16],'windBindingFeasEvals':p[18]})
        elif l.startswith('sway_summary,'): g.update({'swayEvals':p[2],'QnearEvals':p[4],'QmaxSeen':p[6],'driftFeasMaxRatio':p[8],'driftFeasOverH500':p[10]})
        elif l.startswith('errors,'): g['errors']=p[2]
        elif l.startswith('governing_counts_feasible,'): g['govFeas']=';'.join(p[1:])
    g['file']=os.path.basename(f); rows.append(g)
keys=['file','method','run','seed','FEs','scenario','bestFeasible_cost','cost','T','feasible','fibreZero','bestFeasible_fibreZero','wallSeconds','secPerFE','feasibleEvals','firstFeasibleFE','windBindingEvals','windBindingBeamEvals','windBindingColEvals','windBindingFeasEvals','swayEvals','QnearEvals','QmaxSeen','driftFeasMaxRatio','driftFeasOverH500','bestFeasible_driftRatio','errors','x','bestFeasible_x','govFeas']
with open(out,'w',newline='',encoding='utf-8') as fh:
    w=csv.DictWriter(fh,keys,extrasaction='ignore'); w.writeheader(); w.writerows(rows)
print(len(rows),'rows')
cells={}
for r in rows: cells.setdefault((r['scenario'],r['method']),[]).append(r)
print('scenario,method,n,feasibleRuns,bestFeasCost(min/med/max),meanSecPerFE,firstFeasFE(med),feasEvals/100(mean),windBindFeasEvals(mean),windBindBeamAny,windBindColAny,driftOverH500(sum),maxDriftRatio,errors,fibreZeroRuns')
for k,v in sorted(cells.items()):
    fe=[float(r['bestFeasible_cost']) for r in v if 'bestFeasible_cost' in r]
    ff=[int(r['firstFeasibleFE']) for r in v if int(r['firstFeasibleFE'])>0]
    print(','.join(map(str,[k[0],k[1],len(v),len(fe),('%.0f/%.0f/%.0f'%(min(fe),st.median(fe),max(fe))) if fe else 'none',
      '%.4f'%st.mean(float(r['secPerFE']) for r in v), st.median(ff) if ff else '-','%.1f'%st.mean(int(r['feasibleEvals']) for r in v),'%.1f'%st.mean(int(r['windBindingFeasEvals']) for r in v),
      sum(int(r['windBindingBeamEvals'])>0 for r in v),sum(int(r['windBindingColEvals'])>0 for r in v),sum(int(r['driftFeasOverH500']) for r in v),max(float(r['driftFeasMaxRatio']) for r in v),sum(int(r['errors']) for r in v),sum(r.get('bestFeasible_fibreZero')=='True' for r in v)])))
