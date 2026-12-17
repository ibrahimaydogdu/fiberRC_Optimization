import hashlib,os
R='04_Results/ex2/v3_etabs'
lines=[]
for base in ['raw_patterns_p3','evalonly']:
    for dp,dn,fn in os.walk(R+'/'+base):
        for n in sorted(fn):
            f=os.path.join(dp,n).replace(os.sep,'/')
            lines.append(hashlib.sha256(open(f,'rb').read()).hexdigest()+'  '+f[len(R)+1:])
for f in [R+'/V3_fibre_independent.xlsx','03_Code_Execution/tools/ex2_v3_fibre_excel.py','03_Code_Execution/ex2_work/EtabsEx2_V3/Program.vb']:
    lines.append(hashlib.sha256(open(f,'rb').read()).hexdigest()+'  '+f)
open(R+'/SHA256SUMS_v3_pass3_excel.txt','w').write('\n'.join(lines)+'\n')
print(len(lines)); print([l for l in lines if 'xlsx' in l or 'Program.vb' in l or 'excel.py' in l])
