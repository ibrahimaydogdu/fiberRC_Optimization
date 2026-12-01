import sys,os
sys.argv=['x'];exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'compare.py')).read().split('cells=')[0])
ok=0;n=0
for m in('BTO','ATO'):
  for a in('C','ABC'):
    for s in(1001,1002,1003):
      r0=parse(f'{R}/out/{m}_{a}_fx0_s{s}');r1=parse(f'{R}/out/{m}_{a}_fx1_s{s}')
      h0=[t for t in r0['h'] if t[0]<=9637];h1=r1['h'];n+=1;ok+=(h0==h1)
      print(m,a,s,'history(fx0 truncated at search FE 9637)==history(fx1):',h0==h1)
print(ok,'of',n)
