import csv, statistics as st, sys, collections
# usage: s2_analyze.py out.md raw1.csv[:label] ...  (yalniz csv okur; modeli yeniden uygulamaz)
out=[]
def P(*a): out.append(" ".join(str(x) for x in a))
SW=2.36
def analyse(path,label):
    raw=list(csv.DictReader(open(path)))
    beams=collections.OrderedDict()
    for r in raw:
        beams.setdefault(r['beam'],{'type':r['type'],'pair':r['pair'],'mexp':float(r['Mexp_kNm'])})
        beams[r['beam']][(r['variant'],r['fibre'])]=(float(r['Mmodel_kNm']),r['FibreLimited'],float(r['c_mm']),float(r['EpsT']))
    for v,name in [('A','V-A (ANA, lcs=0.7h=210)'),('lcs100','V-lcs100'),('lcs200','V-lcs200'),('RP','V-RP')]:
      for dm,dn in [(0.0,'Mexp (okunan)'),(-1.0,'Mexp-1'),(1.0,'Mexp+1'),(SW,'Mexp+oz agirlik 2,36')]:
        if (label!='fR x1,0' and (v!='A' or dm!=0.0)): continue
        if (v!='A' and dm!=0.0): continue
        P(f"\n## {label} | {name} | {dn}")
        P("| Kiris | Mexp | Mmodel | R | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | FibreLimited |")
        P("|---|---|---|---|---|---|---|---|---|")
        R={};R0={};M={};ME={}
        for b,d in beams.items():
            m,fl,c,e=d[(v,'1')]; m0=d[(v,'0')][0] if (v,'0') in d else m
            me=d['mexp']+dm; ME[b]=me; R[b]=me/m; R0[b]=me/m0; M[b]=m
            P(f"| {b} | {me:.1f} | {m:.2f} | {R[b]:.4f} | {100*(R[b]-1):+.1f} | {m0:.2f} | {R0[b]:.4f} | {c:.1f} | {fl} |")
        pc=[b for b in beams if beams[b]['type']=='PC']; frc=[b for b in beams if beams[b]['type']=='FRC']
        g0=[0.93<=R[b]<=1.07 for b in pc]
        P(f"\n- **G0** (3 PC, R in [0,93; 1,07]): R = {', '.join(f'{R[b]:.4f}' for b in pc)} -> **{'GECTI' if all(g0) else 'KALDI'}** ({sum(g0)}/3)")
        g1a=[0.90<=R[b]<=1.10 for b in frc]; mean=st.mean(R[b] for b in frc); sd=st.stdev([R[b] for b in frc]); cov=100*sd/mean
        P(f"- **G1a** (8 FRC her biri R in [0,90; 1,10]): min {min(R[b] for b in frc):.4f}, maks {max(R[b] for b in frc):.4f} -> **{'GECTI' if all(g1a) else 'KALDI'}** ({sum(g1a)}/8)")
        P(f"- **G1b** (ortalama R in [0,95; 1,05]): {mean:.4f} -> **{'GECTI' if 0.95<=mean<=1.05 else 'KALDI'}**")
        P(f"- **G1c** (CoV <= %5): SD {sd:.4f}, CoV %{cov:.2f} -> **{'GECTI' if cov<=5 else 'KALDI'}**")
        ea=st.mean(abs(R[b]-1) for b in frc); e0=st.mean(abs(R0[b]-1) for b in frc)
        P(f"- **G2a** (lifli model ort |R-1| < lifsiz-referans): {ea:.4f} vs {e0:.4f} -> **{'GECTI' if ea<e0 else 'KALDI'}**")
        G2b=[]; P("\n  Lif artisi (kiris basina, ayni serinin PC kirisina gore):\n"); P("  | Kiris | dMexp | dMmodel | oran | band [0,5;1,5] |"); P("  |---|---|---|---|---|")
        for b in frc:
            s=beams[b]['pair'].split('_')[0]; pcb=[x for x in pc if x.startswith(s+'-')][0]
            de=ME[b]-ME[pcb]; dmm=M[b]-M[pcb]; ok=0.5<=dmm/de<=1.5; G2b.append(ok)
            P(f"  | {b} | {de:.1f} | {dmm:.2f} | {dmm/de:.2f} | {'GECTI' if ok else 'KALDI'} |")
        P(f"\n- **G2b** (8 kirisin hepsinde oran [0,5; 1,5]): **{'GECTI' if all(G2b) else 'KALDI'}** ({sum(G2b)}/8)")
        Rpc=st.mean(R[b] for b in pc)
        P(f"- **G3 (isaret)**: ort R(PC) = {Rpc:.4f} ({100*(Rpc-1):+.1f} %), ort R(FRC) = {mean:.4f} ({100*(mean-1):+.1f} %), ort R0(FRC) = {st.mean(R0[b] for b in frc):.4f}")
for a in sys.argv[2:]:
    p,l=a.split("::"); analyse(p,l)
open(sys.argv[1],'w',encoding='utf-8').write("\n".join(out)); print("\n".join(out))
