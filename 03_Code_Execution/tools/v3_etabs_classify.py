# ETABS tek-kolon turu: on kayit (V3_HANDCALC_REPORT §6) kural siniflandirmasi. Salt okur; p-degeri yok.
# Iki esik: "dar" = |oran-1| <= %0,8 (muhafazakar okuma), "literal" = <= %1,0 (on kayit metni). Sinir bandi: (esik, %1,2). Oran = ETABS/X.
# SURUM 2 (2026-12-08): (B) e_min sarmasiz (Critic tur 2 K1); vekil PROGRAM sutunu isaretli.
# Iki girdi: (A) program/el-hesabinin KENDI vaka kuvvetleriyle (cases.csv; delta_ns=1) ve (B) ETABS PMM kuvvetleriyle (v3_etabs_pmm_recompute.csv; talep ayrilmis).
import csv,sys,statistics as st,collections,os
base=sys.argv[1]
f=lambda t:float(t.replace(',','.'))
cases={r['id']:r for r in csv.DictReader(open(base+'/handcalc/etabs_single_column_cases.csv',encoding='utf-8-sig'),delimiter=';')}
res={r['id']:r for r in csv.DictReader(open(base+'/colsingle/full/etabs_single_col_results.csv',encoding='utf-8-sig'),delimiter=';')}
rr=base+'/colsingle/rerun_68_71/etabs_single_col_results.csv'   # SURUM 3: vaka 68/71 yeniden kosusu gecersiz satirlarin yerine gecer
if os.path.exists(rr):
    for x in csv.DictReader(open(rr,encoding='utf-8-sig'),delimiter=';'): res[x['id']]=x
pmmf=base+'/colsingle/full/v3_etabs_pmm_recompute.csv'
rec={r['id']:r for r in csv.DictReader(open(pmmf,encoding='utf-8'),delimiter=';')} if os.path.exists(pmmf) else {}
def cls(rp,rs,t):
    b=lambda r:'y' if abs(r-1)<=t else ('s' if abs(r-1)<0.012 else 'n')
    sp,ss=b(rp),b(rs)
    if 's' in (sp,ss) and 'n' not in (sp,ss): return 'sinirda'
    if sp=='y' and ss=='y': return 'uc yontem ortusur'
    if ss=='y' and sp=='n': return 'ETABS~yuzey, program farkli'
    if sp=='y' and ss=='n': return 'ETABS~program'
    if 's' in (sp,ss): return 'sinirda'
    return 'ayristirilamadi'
rows=[];gec=[]
for i,c in cases.items():
    x=res.get(i)
    try: e=float(x['etabs_ratio_R']); ok=bool(x['fem_kuvvet_ilk_son(P|M2|M3|P|M2|M3)'])
    except Exception: ok=False
    if not ok: gec.append(i); continue
    P,D,S=f(c['prog_dcr']),f(c['hand_def_dcr']),f(c['hand_surface_dcr'])
    d=dict(id=i,tur=c['case'].split()[0],rol=c['rol'],kesit=c['section'][:4],etabs=e,E_P=e/P,E_D=e/D,E_S=e/S)
    for t,n in((0.008,'dar'),(0.010,'lit')): d['A_'+n]=cls(e/P,e/S,t)
    if i in rec:
        r=rec[i]; d.update(B_P=float(r['ETABS/PROGRAM']),B_D=float(r['ETABS/ELTANIM']),B_S=float(r['ETABS/YUZEY']),pmmR=abs(float(r['etabs_dcr_R'])-float(r['etabs_dcr_PMMtablo'])),B_kay=r['prog_kaynak'])
        for t,n in((0.008,'dar'),(0.010,'lit')): d['B_'+n]=cls(d['B_P'],d['B_S'],t)
    rows.append(d)
fk=lambda r:('%.4f'%r if isinstance(r,float) else str(r))
with open(base+'/colsingle/full/v3_etabs_classify.csv','w',encoding='utf-8') as o:
    ks=list(rows[0].keys()) if not rec else list(max(rows,key=len).keys())
    o.write(';'.join(ks)+'\n')
    for r in rows:o.write(';'.join(fk(r.get(k,'')) for k in ks)+'\n')
out=['# ETABS tek-kolon turu: siniflandirma (betimsel; on kayit §6 kurali; iki esik)\n\n','Gecersiz/eksik vaka: '+', '.join(gec)+f' ({len(rows)} gecerli). Oran = ETABS/X. dar: <=%0,8; literal: <=%1,0; sinir bandi (esik; %1,2).\n\n']
def ozet(pref,title):
    out.append(f'## {title}\n\n|esik|dagilim|\n|---|---|\n')
    for n in('dar','lit'):
        v=[r[pref+'_'+n] for r in rows if pref+'_'+n in r]
        out.append(f'|{n}|'+'; '.join(f'{k}: {c}' for k,c in collections.Counter(v).most_common())+'|\n')
    out.append('\n')
def tablo(pk,sk,dk,title):
    for grp,key in(('Vaka turu','tur'),('Rol','rol')):
        out.append(f'### {title} - {grp}\n\n|{key}|n|ETABS/PROGRAM min-med-maks|ETABS/EL-TANIM min-med-maks|ETABS/YUZEY min-med-maks|\n|---|---|---|---|---|\n')
        for g in sorted(set(r[key] for r in rows if pk in r)):
            v=[r for r in rows if r[key]==g and pk in r]
            m=lambda k:'%.3f-%.3f-%.3f'%(min(r[k] for r in v),st.median(r[k] for r in v),max(r[k] for r in v))
            out.append(f'|{g}|{len(v)}|{m(pk)}|{m(dk)}|{m(sk)}|\n')
        out.append('\n')
ozet('A','(A) Vaka girdi kuvvetleri (programin/el hesabinin delta_ns=1 talebi; ETABS talebi delta_ns icerir: talep+kapasite karisik)')
tablo('E_P','E_S','E_D','(A)')
if rec:
    ozet('B','(B) ETABS PMM kuvvetlerinde yeniden hesap (talep tarafi ayrildi; V2f yontemi)')
    tablo('B_P','B_S','B_D','(B)')
    out.append('(B) PROGRAM sutunu: ColCap %d vaka; EL-TANIM VEKIL %d vaka (ColCap e_min varyanti ETABS PMM kuvvetine ikinci e_min ekler; Critic tur 2 K1). Vekil siniflandirmada PROGRAM yerine kullanilir.\n\n'%(sum(r.get('B_kay')=='ColCap' for r in rows),sum(r.get('B_kay')=='EL-TANIM vekil' for r in rows)))
    out.append('R biçimi - PMM tablosu farki: maks %.5f (n=%d)\n'%(max(r['pmmR'] for r in rows if 'pmmR' in r),sum('pmmR' in r for r in rows)))
open(base+'/colsingle/full/v3_etabs_classify.md','w',encoding='utf-8').write(''.join(out)); print(''.join(out))
