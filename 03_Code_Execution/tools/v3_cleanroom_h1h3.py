"""H1-H3 ETABS PMM kuvvetlerinde temiz-oda D/C (e_min sarmasi yok). Kullanim: python -I v3_cleanroom_h1h3.py <cikti.csv>. Betik D/C'leri v3_pmm_h1h3_decomp.py ciktisindan (H1H3_PMM_DECOMP.md) alinmistir."""
import sys, importlib.util, os
d = os.path.dirname(os.path.abspath(__file__)); sys.argv = [sys.argv[0]] + sys.argv[1:]; out = sys.argv[1]
sp = importlib.util.spec_from_file_location("cr", os.path.join(d, "v3_cleanroom_fiber.py")); m = importlib.util.module_from_spec(sp); sp.loader.exec_module(m)
R = [("H1 Alt",300,250,40,61.1587,14.5087,17.3255,0.5343,0.4227),("H1 Ust",300,250,40,53.2837,12.5581,15.5342,0.4716,0.3722),
     ("H2 Alt",300,300,40,757.1638,0,23.4485,0.4177,0.4177),("H2 Ust",300,300,40,750.0763,23.1567,0,0.4134,0.4134),
     ("H3 Alt",350,300,40,145.6057,46.5365,3.8414,0.6023,0.5473),("H3 Ust",350,300,40,134.5807,41.2828,3.5434,0.5272,0.4767)]
with open(out, "w", encoding="utf-8") as o:
    o.write("satir;P_kN;MMajor;MMinor;betik_TANIM;temiz_DOGRUSAL;oran_T;betik_YUZEY;temiz_YUZEY;oran_Y\n")
    for n,b,h,fc,P,a,c,td,ts in R:
        s = m.Sec(b,h,fc); dl = m.dcr_linear(s,P,a,c); ds = m.dcr_surface(s,P,a,c)
        o.write("%s;%.4f;%.4f;%.4f;%.4f;%.5f;%.5f;%.4f;%.5f;%.5f\n" % (n,P,a,c,td,dl,dl/td,ts,ds,ds/ts))
