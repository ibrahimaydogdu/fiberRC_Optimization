"""V3 temiz-oda fiber kontrolu, N=6 / fc=30 vakalari (53-71) (2026-12-13). v3_cleanroom_fiber.py'yi ICE AKTARIR ve DEGISTIRMEZ (SHA degismez); yalniz cubuk yerlesimini N=6'ya cevirir.
Ortak sartname girdisi: N=6 yerlesimi, programin PerimeterCounts kuralindan (kare 300x300 icin 3 cubuk b yonunde x 2 sira h yonunde: u = +-(h/2-60), v = -90, 0, +90); Ø20, ortu 60 mm.
Kullanim: python -I v3_cleanroom_fiber_n6.py <cases.csv> <cikti.csv>"""
import sys, csv, math
import numpy as np
sys.path.insert(0, __import__("os").path.dirname(__import__("os").path.abspath(__file__)))
import v3_cleanroom_fiber as cr

class Sec6(cr.Sec):
    def __init__(s, b, h, fc):
        super().__init__(b, h, fc)
        assert abs(b - 300) < 1e-9 and abs(h - 300) < 1e-9, "yerlesim yalniz 300x300 icin kodlandi"
        us, vs = [-(h / 2 - cr.COV), (h / 2 - cr.COV)], [-(b / 2 - cr.COV), 0.0, (b / 2 - cr.COV)]
        s.bu = np.array([u for u in us for v in vs]); s.bv = np.array([v for u in us for v in vs])
        s.ast = 6 * s.ab
        s.p0 = 0.85 * fc * (s.ag - s.ast) + cr.FY * s.ast
        s.pcap = 0.65 * 0.80 * s.p0 / 1e3
        s.ten = 0.9 * cr.FY * s.ast / 1e3
        s.cache = {}

if __name__ == "__main__":
    src, dst = sys.argv[1], sys.argv[2]
    rows = list(csv.DictReader(open(src, encoding="utf-8-sig"), delimiter=";"))
    cache = {}; out = []
    for r in rows:
        sec = r["section"]
        if "n=6" not in sec: continue
        b, h = [float(x) for x in sec.split()[0].split("x")]
        fc = float(sec.split("fc=")[1])
        key = (b, h, fc)
        if key not in cache: cache[key] = Sec6(b, h, fc)
        sc = cache[key]
        pu = float(r["P_kN"]); m3 = float(r["M3_kNm(u ekseni, derinlik h)"]); m2 = float(r["M2_kNm(v ekseni, derinlik b)"])
        e3 = pu * 1e3 * (15.24 + 0.03 * h) / 1e6; e2 = pu * 1e3 * (15.24 + 0.03 * b) / 1e6
        v1 = (max(m3, e3), m2); v2 = (m3, max(m2, e2))
        ds = max(cr.dcr_surface(sc, pu, *v1), cr.dcr_surface(sc, pu, *v2)); dl = max(cr.dcr_linear(sc, pu, *v1), cr.dcr_linear(sc, pu, *v2))
        hd, hs = float(r["hand_def_dcr"]), float(r["hand_surface_dcr"])
        out.append((r["id"], sec, r["case"].split()[0], pu, m3, m2, hd, dl, dl / hd if hd else 0, hs, ds, ds / hs if hs else 0))
        print(out[-1], flush=True)
    with open(dst, "w", encoding="utf-8") as o:
        o.write("id;kesit;tur;P;M3;M2;betik_TANIM;temiz_DOGRUSAL;oran_T;betik_YUZEY;temiz_YUZEY;oran_Y\n")
        for t in out: o.write(";".join(str(x) if not isinstance(x, float) else "%.5f" % x for x in t) + "\n")
