import sys, os
EXE, TMPD = sys.argv[1], sys.argv[2]
HC = sys.argv[3]
src = open(HC, encoding="utf-8").read().split("DESIGNS = [")[0]
sys.argv = ["x", EXE, TMPD]
ns = {"__name__": "hc"}
exec(compile(src, HC, "exec"), ns)
D = "6,0,3,0,1,1,1,2,0,1,1,3"
# (label, group, row, P, MMajor, MMinor, etabs)
rows = [("H1","C3","Bot",61.1587,14.5087,17.3255,0.4242),("H1","C3","Top",53.2837,12.5581,15.5342,0.3737),
        ("H2","C1","Bot",757.1638,0,23.4485,0.4296),("H2","C1","Top",750.0763,23.1567,0,0.4240),
        ("H3","C2","Bot",145.6057,46.5365,3.8414,0.5627),("H3","C2","Top",134.5807,41.2828,3.5434,0.4906)]
os.makedirs(TMPD, exist_ok=True)
inp = os.path.join(TMPD, "in.csv")
with open(inp, "w") as o:
    o.write("design;label;P_kN;MMajor_kNm;MMinor_kNm;etabs_ratio;group\n")
    for h,g,r,P,a,b,e in rows: o.write("%s;%s_%s;%.4f;%.4f;%.4f;1;%s\n"%(D,h,r,P,a,b,g))
out = ns["run_exe"](inp, os.path.join(TMPD,"out"))
for k,(h,g,r,P,a,b,e) in enumerate(rows):
    q = out[k]
    s = ns["Sec"](float(q["b"]),float(q["h"]),float(q["fc"]),int(q["nbars"]),float(q["bardia"]))
    pu,M3,M2 = P*1e3,a*1e6,b*1e6
    e3 = pu*(ns["EMIN_BASE"]+0.03*s.h); e2 = pu*(ns["EMIN_BASE"]+0.03*s.b)
    dd = ns["dcr_def"](s,pu,M3,M2); ds = ns["dcr_surf"](s,pu,M3,M2)
    pg = float(q["prog_dcr_with_etabs_PM"])
    print(h,r,"b%.0f h%.0f"%(s.b,s.h),"M3 %.2f (emin %.2f) M2 %.2f (emin %.2f)"%(a,e3/1e6,b,e2/1e6),"| ETABS %.4f ColCap %.4f def %.4f yuzey %.4f | E/ColCap %.4f E/def %.4f E/yuzey %.4f"%(e,pg,dd,ds,e/pg,e/dd,e/ds))
