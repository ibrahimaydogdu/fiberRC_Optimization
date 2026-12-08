"""V3 temiz-oda fiber kontrolu (2026-12-08). v3_handcalc_col.py KULLANMAZ ve KODUNU OKUYARAK UYARLAMAZ: farkli yontem (ince kare hucre izgarasi, egim-acisi/c taramasi, kontur radyal kapasite).
Yalniz sartname parametreleri ortaktir: ACI 318M-14 22.2 (ecu 0,003; 0,85fc' blok, beta1), fy 420, Es 200000, phi (21.2.2, tied), phi*Pn,max = 0,65*0,80*P0, bar merkezi 60 mm, N=4 kose cubugu Ø20.
Girdi: vaka csv (kuvvetler, kN/kNm). Cikti: temiz-oda D/C (yuzey radyal, dogrusal toplam) ve v3_handcalc_col.py sonuclari (csv sutunlari hand_def_dcr / hand_surface_dcr) ile oran.
Kullanim: python -I v3_cleanroom_fiber.py <cases.csv> <cikti.csv>"""
import sys, csv, math
import numpy as np
FY, ES, ECU, COV, DIA = 420.0, 200000.0, 0.003, 60.0, 20.0
GRID = 2.0

class Sec:
    def __init__(s, b, h, fc):
        s.b, s.h, s.fc = b, h, fc
        s.beta1 = 0.85 if fc <= 28 else (0.65 if fc >= 55 else 0.85 - 0.05 * (fc - 28) / 7)
        nu, nv = int(round(h / GRID)), int(round(b / GRID))
        u = -h / 2 + GRID * (np.arange(nu) + 0.5); v = -b / 2 + GRID * (np.arange(nv) + 0.5)
        U, V = np.meshgrid(u, v, indexing="ij"); s.cu, s.cv = U.ravel(), V.ravel(); s.ca = GRID * GRID
        ab = math.pi * DIA ** 2 / 4
        s.bu = np.array([-h / 2 + COV, -h / 2 + COV, h / 2 - COV, h / 2 - COV]); s.bv = np.array([-b / 2 + COV, b / 2 - COV, -b / 2 + COV, b / 2 - COV]); s.ab = ab
        s.ast = 4 * ab; s.ag = b * h
        s.p0 = 0.85 * fc * (s.ag - s.ast) + FY * s.ast
        s.pcap = 0.65 * 0.80 * s.p0 / 1e3            # kN
        s.ten = 0.9 * FY * s.ast / 1e3               # kN (cekme kapasitesi, phi 0,90)
        s.cache = {}

    def curve(s, th, ncs=500):
        """Egim acisi th (basinc yonu n=(cos,sin) u,v), c taramasi: (phiPn kN, phiMu kNm, phiMv kNm), c azalan -> Pn azalir."""
        key = round(th, 6)
        if key in s.cache: return s.cache[key]
        n = np.array([math.cos(th), math.sin(th)])
        dist_c = s.cu * n[0] + s.cv * n[1]; dist_b = s.bu * n[0] + s.bv * n[1]
        dmax = (s.b * abs(n[1]) + s.h * abs(n[0])) / 2          # basinc ucu (kesit koselerinin izdusumu)
        dext = dmax - dist_b.min()  # ekstrem cekme cubugu derinligi (basinc lifinden)
        cs = np.concatenate([np.linspace(dext * 4.0, dext * 0.9, 120), np.linspace(dext * 0.9, 1.0, ncs)])
        out = []
        for c in cs:
            a = s.beta1 * c
            depth = dmax - dist_c            # basinc ucundan derinlik (hucre merkezi)
            frac = np.clip((a - (depth - GRID / 2 * (abs(n[0]) + abs(n[1])))) / (GRID * (abs(n[0]) + abs(n[1]))), 0, 1)
            fcg = 0.85 * s.fc * frac * s.ca
            eps = ECU * (c - (dmax - dist_b)) / c   # + basinc
            fs = np.clip(eps * ES, -FY, FY)
            ab_conc = 0.85 * s.fc
            inblock = (dmax - dist_b) < a                       # cubuk basinc blogu icinde ise beton alani dusulur
            Fs = (fs - np.where(inblock, ab_conc, 0)) * s.ab
            P = fcg.sum() + Fs.sum()
            Mu = (fcg * s.cu).sum() + (Fs * s.bu).sum(); Mv = (fcg * s.cv).sum() + (Fs * s.bv).sum()
            et = -eps.min()                      # ekstrem cekme birim sekildegistirmesi
            ey = FY / ES
            ph = 0.65 if et <= ey else (0.90 if et >= 0.005 else 0.65 + 0.25 * (et - ey) / (0.005 - ey))
            out.append((ph * P / 1e3, ph * Mu / 1e6, ph * Mv / 1e6))
        # saf eksenel uc (c -> sonsuz): P0, M=0 icin phi 0,65 (kontur kapanisi pcap ile kirpilir)
        arr = np.array(out)
        s.cache[key] = arr
        return arr

    def contour(s, p, na=72):
        """Verilen tasarim eksenel yuku p (kN) icin (phiMu, phiMv) konturu."""
        pts = []
        for th in np.linspace(0, 2 * math.pi, na, endpoint=False):
            arr = s.curve(th)
            P = arr[:, 0]
            # P azalan c ile azalir (buyuk c -> buyuk P); p araliginda ilk kesisim
            idx = np.where((P[:-1] - p) * (P[1:] - p) <= 0)[0]
            if len(idx) == 0: continue
            i = idx[-1]
            t = 0 if P[i + 1] == P[i] else (p - P[i]) / (P[i + 1] - P[i])
            pts.append((arr[i, 1] + t * (arr[i + 1, 1] - arr[i, 1]), arr[i, 2] + t * (arr[i + 1, 2] - arr[i, 2])))
        return np.array(pts)

    def radial(s, p, m3, m2):
        pts = s.contour(p)
        if len(pts) < 8: return 0.0
        ang = np.arctan2(pts[:, 1], pts[:, 0]); r = np.hypot(pts[:, 0], pts[:, 1])
        o = np.argsort(ang); ang, r = ang[o], r[o]
        al = math.atan2(m2, m3)
        return float(np.interp(al, np.concatenate([ang - 2 * math.pi, ang, ang + 2 * math.pi]), np.concatenate([r, r, r])))

    def uni(s, p, axis):
        pts = s.contour(p)
        if len(pts) == 0: return 0.0
        # eksen (Mu: v=0, Mv: u=0) ile konturun kesisimi: en yakin acilarda dogrusal
        ang = np.arctan2(pts[:, 1], pts[:, 0]); r = np.hypot(pts[:, 0], pts[:, 1]); o = np.argsort(ang); ang, r = ang[o], r[o]
        a0 = 0.0 if axis == 'u' else math.pi / 2
        f = lambda a: float(np.interp(a, np.concatenate([ang - 2 * math.pi, ang, ang + 2 * math.pi]), np.concatenate([r, r, r])))
        return f(a0)

def dcr_surface(sc, pu, m3, m2):
    lamcap = sc.pcap / pu if pu > 0 else 50.0
    mag = math.hypot(m3, m2)
    if mag == 0: return pu / sc.pcap if pu > 0 else 0.0
    hi = min(lamcap, 50.0)
    g = lambda l: (1e9 if (r := sc.radial(l * pu, m3, m2)) <= 0 else l * mag / r)
    if g(hi) < 1: return 1 / hi
    lo = 0.0
    for _ in range(22):
        mid = (lo + hi) / 2
        if g(mid) < 1: lo = mid
        else: hi = mid
    return 1 / ((lo + hi) / 2)

def dcr_linear(sc, pu, m3, m2):
    lamcap = sc.pcap / pu if pu > 0 else 50.0
    if m3 <= 0 and m2 <= 0: return pu / sc.pcap if pu > 0 else 0.0
    hi = min(lamcap, 50.0)
    def g(l):
        s_ = 0.0
        if m3 > 0:
            c = sc.uni(l * pu, 'u'); s_ += 1e9 if c <= 0 else l * m3 / c
        if m2 > 0:
            c = sc.uni(l * pu, 'v'); s_ += 1e9 if c <= 0 else l * m2 / c
        return s_
    if g(hi) < 1: return 1 / hi
    lo = 0.0
    for _ in range(22):
        mid = (lo + hi) / 2
        if g(mid) < 1: lo = mid
        else: hi = mid
    return 1 / ((lo + hi) / 2)

if __name__ == "__main__":
    src, dst = sys.argv[1], sys.argv[2]
    rows = list(csv.DictReader(open(src, encoding="utf-8-sig"), delimiter=";"))
    cache = {}; out = []
    for r in rows:
        sec = r["section"]
        if "n=4" not in sec: continue
        b, h = [float(x) for x in sec.split()[0].split("x")]   # kesit 'bxh' (H1: C3 = b300 h250)
        fc = float(sec.split("fc=")[1])
        key = (b, h, fc)
        if key not in cache: cache[key] = Sec(b, h, fc)
        sc = cache[key]
        pu = float(r["P_kN"]) * 1e3 / 1e3; m3 = float(r["M3_kNm(u ekseni, derinlik h)"]); m2 = float(r["M2_kNm(v ekseni, derinlik b)"])
        e3 = pu * 1e3 * (15.24 + 0.03 * h) / 1e6; e2 = pu * 1e3 * (15.24 + 0.03 * b) / 1e6     # e_min (ACI 6.6.4.5.4; ETABS/program: tum kolonlar), kNm
        v1 = (max(m3, e3), m2); v2 = (m3, max(m2, e2))        # iki varyant: her eksende ayri, buyuk D/C
        ds = max(dcr_surface(sc, pu, *v1), dcr_surface(sc, pu, *v2)); dl = max(dcr_linear(sc, pu, *v1), dcr_linear(sc, pu, *v2))
        hd, hs = float(r["hand_def_dcr"]), float(r["hand_surface_dcr"])
        out.append((r["id"], sec, r["case"].split()[0], pu, m3, m2, hd, dl, dl / hd if hd else 0, hs, ds, ds / hs if hs else 0))
        print(out[-1], flush=True)
    with open(dst, "w", encoding="utf-8") as o:
        o.write("id;kesit;tur;P;M3;M2;betik_TANIM;temiz_DOGRUSAL;oran_T;betik_YUZEY;temiz_YUZEY;oran_Y\n")
        for t in out: o.write(";".join(str(x) if not isinstance(x, float) else "%.5f" % x for x in t) + "\n")
