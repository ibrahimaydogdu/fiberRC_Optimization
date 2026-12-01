import csv, statistics as st, sys, collections
raw=list(csv.DictReader(open(sys.argv[1])))
out=[]
def P(*a): out.append(" ".join(str(x) for x in a))
beams=collections.OrderedDict()
for r in raw:
    beams.setdefault(r['beam'],{'type':r['type'],'pair':r['pair'],'mexp':float(r['Mexp_kNm'])})
    beams[r['beam']][(r['variant'],r['fibre'])]=(float(r['Mmodel_kNm']),r['FibreLimited'],float(r['c_mm']),float(r['EpsT']))
rows=[]
for v,name in [('A','V-A (ANA, uretim: Linear, lcs=0.7h=175)'),('lcs100','V-lcs100'),('lcs200','V-lcs200'),('RP','V-RP (rijit-plastik)')]:
    P("\n## Varyant",name)
    P("| Kiris | Mexp | Mmodel | R=Mexp/Mmodel | R-1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |")
    P("|---|---|---|---|---|---|---|---|---|---|")
    R={};R0={};M={}
    for b,d in beams.items():
        m,fl,c,e=d[(v,'1')]
        m0=d[(v,'0')][0] if (v,'0') in d else m
        R[b]=d['mexp']/m; R0[b]=d['mexp']/m0; M[b]=m
        P(f"| {b} | {d['mexp']:.0f} | {m:.2f} | {R[b]:.4f} | {100*(R[b]-1):+.2f} | {m0:.2f} | {R0[b]:.4f} | {c:.1f} | {e:.5f} | {fl} |")
    msr=[b for b in beams if beams[b]['type']=='MSR']; frc=[b for b in beams if beams[b]['type']=='FRC']
    g0=[0.93<=R[b]<=1.07 for b in msr]
    P(f"\n- **G0** (4 MSR, R in [0,93; 1,07]): R = {', '.join(f'{R[b]:.4f}' for b in msr)} -> **{'GECTI' if all(g0) else 'KALDI'}** ({sum(g0)}/4)")
    g1a=[0.90<=R[b]<=1.10 for b in frc]
    mean=st.mean(R[b] for b in frc); sd=st.stdev([R[b] for b in frc]); cov=100*sd/mean
    P(f"- **G1a** (8 FRC her biri R in [0,90; 1,10]): min {min(R[b] for b in frc):.4f}, maks {max(R[b] for b in frc):.4f} -> **{'GECTI' if all(g1a) else 'KALDI'}** ({sum(g1a)}/8)")
    P(f"- **G1b** (ortalama R in [0,95; 1,05]): ortalama {mean:.4f} -> **{'GECTI' if 0.95<=mean<=1.05 else 'KALDI'}**")
    P(f"- **G1c** (CoV <= %5): SD {sd:.4f}, CoV %{cov:.2f} -> **{'GECTI' if cov<=5 else 'KALDI'}**")
    ea=st.mean(abs(R[b]-1) for b in frc); e0=st.mean(abs(R0[b]-1) for b in frc)
    P(f"- **G2a** (lifli model ort |R-1| < lifsiz-referans): {ea:.4f} vs {e0:.4f} -> **{'GECTI' if ea<e0 else 'KALDI'}**")
    conds=[]
    msrmean={w:st.mean(M[b] for b in msr if b.startswith(w+'_')) for w in ('W750','W1000')}
    msrexp={w:st.mean(beams[b]['mexp'] for b in msr if b.startswith(w+'_')) for w in ('W750','W1000')}
    G2b=[]
    P("\n  Lif artisi (koşul başına):\n")
    P("  | Koşul | dMexp (kN.m) | dMmodel (kN.m) | oran dMmodel/dMexp | dMexp/M (%) | dMmodel/M (%) | band [0,5;1,5] |")
    P("  |---|---|---|---|---|---|---|")
    tot_e=tot_m=0
    for w in ('W750','W1000'):
        for t in ('FRC25','FRC35'):
            bs=[b for b in frc if b.startswith(f'{w}_{t}')]
            de=st.mean(beams[b]['mexp'] for b in bs)-msrexp[w]
            dm=st.mean(M[b] for b in bs)-msrmean[w]
            ok=0.5<= dm/de <=1.5; G2b.append(ok); tot_e+=de; tot_m+=dm
            P(f"  | {w} {t} | {de:.2f} | {dm:.2f} | {dm/de:.3f} | {100*de/msrexp[w]:.2f} | {100*dm/msrmean[w]:.2f} | {'GECTI' if ok else 'KALDI'} |")
    P(f"\n- **G2b** (4 kosulun hepsinde oran [0,5; 1,5]): **{'GECTI' if all(G2b) else 'KALDI'}** ({sum(G2b)}/4); birlesik oran {tot_m/tot_e:.3f} (bilgi)")
    Rmsr=st.mean(R[b] for b in msr)
    P(f"- **G2c (ek kosul, veri gorulmus sonrasi, yalniz ek)** |ort R(FRC) - ort R(MSR)| <= 0,05: |{mean:.4f} - {Rmsr:.4f}| = {abs(mean-Rmsr):.4f} -> **{'GECTI' if abs(mean-Rmsr)<=0.05 else 'KALDI'}**")
    P(f"- **G2 (a ve b)**: **{'GECTI' if (ea<e0 and all(G2b)) else 'KALDI'}**")
    P(f"- **G3 (isaret)**: ort R(MSR) = {Rmsr:.4f} ({100*(Rmsr-1):+.2f} %), ort R(FRC) = {mean:.4f} ({100*(mean-1):+.2f} %); R>1 = model Mexp'i dusuk hesaplar. Lifsiz-referansla FRC ort R0 = {st.mean(R0[b] for b in frc):.4f}")
    # pair means (for dis hakem comparison)
    P("\n  Cift ortalamasi R (dis hakem tablosu karsilastirmasi icin):")
    for key in ['W750_MSR','W750_FRC25','W750_FRC35','W1000_MSR','W1000_FRC25','W1000_FRC35']:
        bs=[b for b in beams if beams[b]['pair']==key]
        P(f"  - {key}: Mexp ort {st.mean(beams[b]['mexp'] for b in bs):.1f}, Mmodel ort {st.mean(M[b] for b in bs):.2f}, oran {st.mean(beams[b]['mexp'] for b in bs)/st.mean(M[b] for b in bs):.4f}")
open(sys.argv[2],'w',encoding='utf-8').write("\n".join(out))
print("\n".join(out))
