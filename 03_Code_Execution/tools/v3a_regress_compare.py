# V3a regresyon karsilastirmasi (okuma-yalniz): T3 bayrak kombinasyonlari <-> T2 dump. Cikti: regress/REGRESS_TABLE.md
import os,sys,collections
base=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','04_Results','ex3','v3a','regress')
designs=open(os.path.join(base,'designs.txt')).read().split()
def tag(d): return d.replace(',','_')
def rd(dirn,kind,d): return open(os.path.join(base,dirn,f'{kind}_{tag(d)}.txt'),'rb').read()
out=['# V3a regresyon tablosu (T3 bayraklari <-> T2 DLL f4f8ab4c...; 10 tasarim; forces + summary)\n','Etiket: FEM. Betik: `tools/v3a_regress_compare.py`. Hicbiri makale bulgusu degildir.\n',
'| Kol | forces ayni | summary ayni | summary farki: yalniz kolon/maliyet/maxG satirlari mi |','|---|---|---|---|']
for v in ['t3_off','t3_noex','t3_dd','t3_both']:
    fs=ss=0; only=True
    for d in designs:
        if rd('t2','forces',d)==rd(v,'forces',d): fs+=1
        a=rd('t2','summary',d).decode().splitlines(); b=rd(v,'summary',d).decode().splitlines()
        if a==b: ss+=1
        else:
            if len(a)!=len(b): only=False
            for x,y in zip(a,b):
                if x!=y and x.split(';')[0] not in ('cost','maxG','col','beam','shear'): only=False
    out.append(f'| {v} | {fs}/10 | {ss}/10 | {"evet" if only else "HAYIR"} |')
# kolon-disi satir degisimi (beam/shear) noex icin
ch=collections.Counter()
for d in designs:
    a=rd('t2','summary',d).decode().splitlines(); b=rd('t3_noex','summary',d).decode().splitlines()
    for x,y in zip(a,b):
        if x!=y: ch[x.split(';')[0]]+=1
out.append('\nt3_noex: degisen summary satir turleri (T2 -> T3 noex): '+str(dict(ch)))
open(os.path.join(base,'REGRESS_TABLE.md'),'w',encoding='utf-8').write('\n'.join(out)+'\n'); print('\n'.join(out))
