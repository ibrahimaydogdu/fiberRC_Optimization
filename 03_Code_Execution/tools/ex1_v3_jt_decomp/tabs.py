import io,contextlib
with contextlib.redirect_stdout(io.StringIO()):
    import final
from final import *
print("| Tasarim | en kotu birlesim (program/ETABS-1) | ETABS | S0 | S1 | S2 | S3 |")
for nm in ["SC1","SC2","SC3","SC4","SC5","SC6","SC7","R10","R11","R12"]:
    rr=[r for r in allrows if r["d"]==nm]
    w=min(rr,key=lambda r:r["pg"]/r["e"])
    print(nm,w["cn"],"E=%.3f pg=%.3f"%(w["e"],w["pg"]),["%.3f"%x for x in w["s"]],["%+.1f%%"%((x/w["e"]-1)*100) for x in w["s"]])
    for d,dt in w["det"].items():
        print("    dir",d,{k:(round(v,2) if isinstance(v,float) else v) for k,v in dt.items()},["%.3f"%x for x in w["res"][d]] if "res" in w else "")
# mechanism counts in designs: joints where each step changes result by >1% relative to E
print()
for nm in designs:
    rr=[r for r in allrows if r["d"]==nm]
    a=sum(1 for r in rr if abs(r["s"][1]/r["s"][0]-1)>0.01)
    b=sum(1 for r in rr if abs(r["s"][2]/r["s"][1]-1)>0.01)
    c=sum(1 for r in rr if abs(r["s"][3]/r["s"][2]-1)>0.01)
    print(nm,"n48: dir-conf changes>1%:",a,"| coef scale changes>1%:",b,"| col cap changes>1%:",c)
