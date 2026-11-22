#!/bin/bash
# V3-PAT sayimi: kiriş basina U1 (gravite) ETABS gerekli ust As / alt As / Av/s degerini dort deprem birlesiminin en buyugu ile karsilastirir. Girdi: BEAMROW satirli console_all.txt.
awk -F, '
 $1=="BEAMROW" { combo=$2; name=$3; for(i=4;i<NF;i++){ if($i=="TopReqE") t=$(i+1); if($i=="BotReqE") b=$(i+1); if($i=="VareaE") v=$(i+1) }
   ct[name,combo]=t; cb[name,combo]=b; cv[name,combo]=v; names[name]=1; combos[combo]=1 }
 END { n=0; gt=0; gb=0; gv=0; any=0; maxrt=0; maxrb=0; maxrv=0;
   for (k in names) { n++; mt=0; mb=0; mv=0;
     for (c in combos) { if (c=="U1") continue; if (ct[k,c]+0>mt) mt=ct[k,c]+0; if (cb[k,c]+0>mb) mb=cb[k,c]+0; if (cv[k,c]+0>mv) mv=cv[k,c]+0 }
     ut=ct[k,"U1"]+0; ub=cb[k,"U1"]+0; uv=cv[k,"U1"]+0;
     a=(ut>mt); b2=(ub>mb); c2=(uv>mv); if(a)gt++; if(b2)gb++; if(c2)gv++; if(a||b2||c2) any++;
     if (mt>0 && ut/mt>maxrt) maxrt=ut/mt; if (mb>0 && ub/mb>maxrb) maxrb=ub/mb; if (mv>0 && uv/mv>maxrv) maxrv=uv/mv }
   printf "beams %d | U1 > seismic: top As %d, bottom As %d, Av/s %d | any %d | max U1/seismic ratios: top %.3f bot %.3f Av/s %.3f\n", n, gt, gb, gv, any, maxrt, maxrb, maxrv }' "$1"
