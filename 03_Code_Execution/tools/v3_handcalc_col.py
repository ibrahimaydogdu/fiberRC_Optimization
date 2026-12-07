"""V3 kolon el hesabi / kucuk test seti (Adim 0; 03_Code_Execution/V3_HANDCALC_PLAN.md). Programin KODUNU kullanmaz: ACI 318M-14 (22.2, 22.4.2, 21.2.2; e_min: programla uyum kabulu, bkz. EMIN_BASE)
fiber integrasyonu ile bagimsiz kapasite hesabi. Programin sonucu yalniz MEVCUT arac Ex3ColCap.exe (V2f; program kodunu degistirmez) ile alinir.
Cikti: D/C uc yolla: PROGRAM (Ex3ColCap, delta=1, e_min dahil), EL-TANIM (programin D/C tanimi: uc-eksenli dogrusal toplam, radyal olcek; bagimsiz kodlanmis),
EL-YUZEY (gercek P-Mx-My yuzeyi, fiber; ETABS OL/OC tanimina yakin). Betimsel; bulgu degil.
Kullanim: python -I v3_handcalc_col.py <ColCap.exe> <cikti_dizini>
Birimler: N, mm, MPa; kN, kNm (girdi/cikti). Kesit: b (genislik, v ekseni), h (derinlik, u ekseni); M3 = u ekseninde (derinlik h), M2 = v ekseninde (derinlik b)."""
import sys, os, math, csv, subprocess, itertools
import numpy as np

EXE, OUT = sys.argv[1], sys.argv[2]
os.makedirs(OUT, exist_ok=True)
# EMIN_BASE = 15,24 mm: programla AYNI (ACI 318-14 6.6.4.5.4 ABD birimi 0,6 in; ACI 318M SI: 15 mm). e_min'in TUM kolonlara uygulanmasi
# ETABS/program davranisidir (ACI'de maddenin yeri delta_ns buyutme hesabinin icindedir); ACI zorunlulugu olarak sunulmaz.
ES, ECU, FY, COVER, EMIN_BASE = 200000.0, 0.003, 420.0, 60.0, 15.24


def beta1(fc):
    return 0.85 if fc <= 28 else (0.65 if fc >= 55 else 0.85 - 0.05 * (fc - 28) / 7.0)


def phi_of(et):
    ey = FY / ES
    if et <= ey: return 0.65
    if et >= 0.005: return 0.90
    return 0.65 + 0.25 * (et - ey) / (0.005 - ey)


def perimeter_counts(sa, sb, n):
    s = n // 2 + 2
    sh, lg = min(sa, sb), max(sa, sb)
    n_short = min(s - 2, max(2, int(math.floor(s * sh / (sh + lg) + 0.5))))
    n_long = s - n_short
    return (n_short, n_long) if sa <= sb else (n_long, n_short)


def bars(b, h, n, dia):
    """Cubuk koordinatlari (u: derinlik h yonu, v: genislik b yonu), kesit merkezine gore; her biri alan ab."""
    nb, nh = perimeter_counts(b, h, n)      # nb: b kenari boyunca (uc sirada), nh: h kenari boyunca sira sayisi
    ab = math.pi * dia * dia / 4.0
    pts = []
    for k in range(nh):
        u = -h / 2 + COVER + (h - 2 * COVER) * k / (nh - 1)
        if k in (0, nh - 1):
            vs = [-b / 2 + COVER + (b - 2 * COVER) * j / (nb - 1) for j in range(nb)] if nb > 1 else [0.0]
        else:
            vs = [-b / 2 + COVER, b / 2 - COVER]
        for v in vs: pts.append((u, v, ab))
    return np.array(pts)


def clip(poly, n, t0):
    """Sutherland-Hodgman: n.p >= t0 yarim duzlemi."""
    out = []
    for i in range(len(poly)):
        p, q = poly[i], poly[(i + 1) % len(poly)]
        dp, dq = n[0] * p[0] + n[1] * p[1] - t0, n[0] * q[0] + n[1] * q[1] - t0
        if dp >= 0: out.append(p)
        if dp * dq < 0:
            t = dp / (dp - dq)
            out.append((p[0] + t * (q[0] - p[0]), p[1] + t * (q[1] - p[1])))
    return out


def area_cent(poly):
    if len(poly) < 3: return 0.0, 0.0, 0.0
    a = cx = cy = 0.0
    for i in range(len(poly)):
        x0, y0 = poly[i]; x1, y1 = poly[(i + 1) % len(poly)]
        cr = x0 * y1 - x1 * y0
        a += cr; cx += (x0 + x1) * cr; cy += (y0 + y1) * cr
    a *= 0.5
    if abs(a) < 1e-12: return 0.0, 0.0, 0.0
    return a, cx / (6 * a), cy / (6 * a)


class Sec:
    def __init__(self, b, h, fc, n, dia):
        self.b, self.h, self.fc, self.n, self.dia = b, h, fc, n, dia
        self.bar = bars(b, h, n, dia)
        self.ast = float(self.bar[:, 2].sum())
        self.rect = [(-h / 2, -b / 2), (h / 2, -b / 2), (h / 2, b / 2), (-h / 2, b / 2)]
        self.po = 0.85 * fc * (b * h - self.ast) + FY * self.ast
        self.pcap = 0.65 * 0.80 * self.po          # phi Pn,max (ACI Tablo 22.4.2.1; phi 0,65)
        self.ten = -0.90 * FY * self.ast
        self.b1 = beta1(fc)
        self.diag = math.hypot(b, h)

    def point(self, theta, c):
        """Tarafsiz eksen normali (cos,sin) = (u,v) yonunde en dis basinc lifi; doner: phiPn, phiMu (u ekseni), phiMv, epsT [N, N.mm]"""
        n = (math.cos(theta), math.sin(theta))
        t_max = max(n[0] * p[0] + n[1] * p[1] for p in self.rect)
        a = min(self.b1 * c, 2 * self.diag)
        poly = clip(self.rect, n, t_max - a)
        ar, cu, cv = area_cent(poly)
        cc = 0.85 * self.fc * ar
        pn, mu, mv = cc, cc * cu, cc * cv
        dist = t_max - (self.bar[:, 0] * n[0] + self.bar[:, 1] * n[1])
        eps = ECU * (1 - dist / c)
        fs = np.clip(ES * eps, -FY, FY)
        net = np.where(dist <= a, fs - 0.85 * self.fc, fs)
        f = net * self.bar[:, 2]
        pn += float(f.sum()); mu += float((f * self.bar[:, 0]).sum()); mv += float((f * self.bar[:, 1]).sum())
        et = -float(eps.min())
        ph = phi_of(et)
        return ph * pn, ph * mu, ph * mv, et

    def solve_c(self, theta, p_target):
        """phi Pn(c,theta) = p_target (ilk gecis, c artarken); sinirlar icinde yoksa None."""
        cs = np.exp(np.linspace(math.log(0.5), math.log(20 * self.diag), 90))
        prev = None
        for c in cs:
            pp = min(self.point(theta, c)[0], self.pcap)
            if pp >= p_target:
                if prev is None: return c
                lo, hi = prev, c
                for _ in range(40):
                    mid = 0.5 * (lo + hi)
                    if min(self.point(theta, mid)[0], self.pcap) < p_target: lo = mid
                    else: hi = mid
                return 0.5 * (lo + hi)
            prev = c
        return None

    def uni_cap(self, p, axis):
        """Tek eksenli phi Mn(P): axis 'u' (M3, derinlik h) veya 'v' (M2, derinlik b). 0 = aralik disi."""
        if p >= self.pcap or p <= self.ten: return 0.0
        th = 0.0 if axis == 'u' else math.pi / 2
        c = self.solve_c(th, p)
        if c is None: return 0.0
        pt = self.point(th, c)
        return abs(pt[1] if axis == 'u' else pt[2])

    def contour(self, p, nth=72):
        """P sabit iken (phiMu, phiMv) konturu; tarafsiz eksen acisi 0..360 derece."""
        pts = []
        for i in range(nth):
            th = 2 * math.pi * i / nth
            c = self.solve_c(th, p)
            if c is None: continue
            pt = self.point(th, c)
            pts.append((pt[1], pt[2]))
        return pts

    def surf_cap_dir(self, p, mu, mv):
        """P'de (mu,mv) yonundeki yuzey kapasitesi (yaricap); konturun kutupsal yaricapi, aci interpolasyonu."""
        pts = self.contour(p)
        if len(pts) < 8: return 0.0
        ang = np.array([math.atan2(q[1], q[0]) for q in pts]); rad = np.array([math.hypot(q[0], q[1]) for q in pts])
        o = np.argsort(ang); ang, rad = ang[o], rad[o]
        al = math.atan2(mv, mu)
        return float(np.interp(al, np.concatenate([ang - 2 * math.pi, ang, ang + 2 * math.pi]), np.concatenate([rad, rad, rad])))


def dcr_def(sx, pu, m3, m2):
    """Programin D/C tanimi (RadialDcr): lam*(P,M3,M2) icin M3/capx(lam P) + M2/capy(lam P) = 1; D/C = 1/lam. Bagimsiz kodlanmis."""
    if pu > 0: lam_cap = sx.pcap / pu
    elif pu < 0: lam_cap = sx.ten / pu
    else: lam_cap = 50.0
    if m3 <= 0 and m2 <= 0: return 0.0 if pu == 0 else 1.0 / lam_cap
    hi = min(lam_cap, 50.0)

    def g(lam):
        s = 0.0
        if m3 > 0:
            c = sx.uni_cap(lam * pu, 'u')
            if c <= 0: return 1e9
            s += lam * m3 / c
        if m2 > 0:
            c = sx.uni_cap(lam * pu, 'v')
            if c <= 0: return 1e9
            s += lam * m2 / c
        return s
    if g(hi) < 1.0: return 1.0 / hi
    lo = 0.0
    for _ in range(40):
        mid = 0.5 * (lo + hi)
        if g(mid) < 1.0: lo = mid
        else: hi = mid
    return 1.0 / (0.5 * (lo + hi))


def dcr_surf(s, pu, m3, m2):
    """Gercek P-Mu-Mv yuzeyi uzerinde radyal D/C (ETABS OL/OC): lam*(P,M3,M2) yuzeye ulasana dek."""
    if pu > 0: lam_cap = s.pcap / pu
    elif pu < 0: lam_cap = s.ten / pu
    else: lam_cap = 50.0
    mag = math.hypot(m3, m2)
    if mag <= 0: return 0.0 if pu == 0 else 1.0 / lam_cap
    hi = min(lam_cap, 50.0)

    def g(lam):
        r = s.surf_cap_dir(lam * pu, m3, m2)
        return 1e9 if r <= 0 else lam * mag / r
    if g(hi) < 1.0: return 1.0 / hi
    lo = 0.0
    for _ in range(26):
        mid = 0.5 * (lo + hi)
        if g(mid) < 1.0: lo = mid
        else: hi = mid
    return 1.0 / (0.5 * (lo + hi))


def with_emin(fn, pu, m3, m2, h_u, h_v):
    """DcrWithEffects (delta=1): e_min her yonde ayri (e_min = 15,24 + 0,03 h mm; programla ayni kabul; ACI 318M SI formu 15 + 0,03 h)."""
    e3 = pu * (EMIN_BASE + 0.03 * h_u) if pu > 0 else 0.0
    e2 = pu * (EMIN_BASE + 0.03 * h_v) if pu > 0 else 0.0
    return min(max(fn(pu, max(m3, e3), m2), fn(pu, m3, max(m2, e2))), 10.0)


def run_exe(inp, outdir):
    os.makedirs(outdir, exist_ok=True)
    subprocess.run([EXE, outdir, inp], check=True, capture_output=True, cwd=os.path.dirname(EXE))
    with open(os.path.join(outdir, "colcap.csv"), encoding="utf-8") as f:
        return list(csv.DictReader(f, delimiter=";"))


DESIGNS = ["6,0,3,0,1,1,1,2,0,1,1,3", "mid", "big", "ort"]
GROUPS = ["C1", "C2", "C3"]
probe = os.path.join(OUT, "probe_input.csv")
with open(probe, "w", encoding="utf-8") as f:
    f.write("design;label;P_kN;MMajor_kNm;MMinor_kNm;etabs_ratio;group\n")
    for d, g in itertools.product(DESIGNS, GROUPS): f.write("%s;probe;100;10;5;1;%s\n" % (d, g))
pr = run_exe(probe, os.path.join(OUT, "probe_out"))
secs = {}
for r in pr:
    secs[(r["design"], r["group"])] = Sec(float(r["b"]), float(r["h"]), float(r["fc"]), int(r["nbars"]), float(r["bardia"]))

cases = []   # (design, group, tag, P kN, M3 kNm, M2 kNm)
for (d, g), s in secs.items():
    pc = s.pcap / 1e3
    for fp in (0.2, 0.5, 0.8): cases.append((d, g, "T1 saf eksenel (e_min)", fp * pc, 0.0, 0.0))
    for fp in (0.0, 0.2, 0.5):
        P = fp * s.pcap
        cases.append((d, g, "T2a tek eks M3", fp * pc, 0.5 * s.uni_cap(P, 'u') / 1e6, 0.0))
        cases.append((d, g, "T2b tek eks M2", fp * pc, 0.0, 0.5 * s.uni_cap(P, 'v') / 1e6))
    for fp in (0.2, 0.5):
        P = fp * s.pcap
        cases.append((d, g, "T3 cift eks", fp * pc, 0.4 * s.uni_cap(P, 'u') / 1e6, 0.3 * s.uni_cap(P, 'v') / 1e6))
    for fp in (0.05, 0.12):
        P = fp * s.pcap
        cases.append((d, g, "T6 gerilme-kontrollu yuksek M (phi=0,90 plato)", fp * pc, 0.9 * s.uni_cap(P, 'u') / 1e6, 0.0))
    # --- Critic (2026-12-06) sonrasi eklenen vakalar ---
    for fp in (0.25, 0.30):   # phi rampasi ici (0,0021 < eps_t < 0,005; Critic tur 2: 0,40 Pcap rampada degil; eps_t asagida dogrulanir)
        P = fp * s.pcap
        cases.append((d, g, "T9 phi rampasi ici (M=0,9 kap.)", fp * pc, 0.9 * s.uni_cap(P, 'u') / 1e6, 0.0))
    for fp in (0.65, 0.80):   # moment varken yuksek eksenel (programin c izgarasi kose bolgesi)
        P = fp * s.pcap
        cap = s.uni_cap(P, 'u')
        if cap > 0: cases.append((d, g, "T8 yuksek eksenel + moment (M=0,5 kap.)", fp * pc, 0.5 * cap / 1e6, 0.0))
    for fp in (0.0, 0.2):     # farkli aci: M3 ~ M2 (1:1)
        P = fp * s.pcap
        cases.append((d, g, "T3b cift eks 1:1", fp * pc, 0.35 * s.uni_cap(P, 'u') / 1e6, 0.35 * s.uni_cap(P, 'v') / 1e6))
    P = 0.3 * s.pcap          # kucuk M: e_min baskin
    cases.append((d, g, "T4 kucuk M (0,05 kap.)", 0.3 * pc, 0.05 * s.uni_cap(P, 'u') / 1e6, 0.0))

tin = os.path.join(OUT, "tests_input.csv")
with open(tin, "w", encoding="utf-8") as f:
    f.write("design;label;P_kN;MMajor_kNm;MMinor_kNm;etabs_ratio;group\n")
    for i, (d, g, tag, P, m3, m2) in enumerate(cases):
        f.write("%s;%d|%s;%.4f;%.4f;%.4f;1;%s\n" % (d, i, tag, P, m3, m2, g))
res = run_exe(tin, os.path.join(OUT, "tests_out"))

rows = []
for i, (d, g, tag, P, m3, m2) in enumerate(cases):
    s = secs[(d, g)]
    pu, M3, M2 = P * 1e3, m3 * 1e6, m2 * 1e6
    assert res[i]["label"].split("|")[0] == str(i), "ColCap cikti sirasi/etiket kaymasi: %d" % i
    assert res[i]["design"] == d and res[i]["group"] == g, "ColCap tasarim/grup kaymasi: %d" % i
    prog = float(res[i]["prog_dcr_with_etabs_PM"])
    d_def = with_emin(lambda p, a, b_: dcr_def(s, p, a, b_), pu, M3, M2, s.h, s.b)
    d_srf = with_emin(lambda p, a, b_: dcr_surf(s, p, a, b_), pu, M3, M2, s.h, s.b)
    if tag.startswith("T9"):
        th = 0.0; cc = s.solve_c(th, P * 1e3); et = s.point(th, cc)[3]
        print("   T9 eps_t = %.5f (rampa 0,0021-0,005)" % et, flush=True)
        if not 0.0021 < et < 0.005: print("   UYARI: T9 vakasi %d phi rampasi DISINDA (eps_t %.5f)" % (i, et), flush=True)
    rows.append((d, g, "%gx%g n=%d d=%g fc=%g" % (s.b, s.h, s.n, s.dia, s.fc), tag, P, m3, m2, prog, d_def, d_srf))
    print(i, d, g, tag, "prog %.4f el-tanim %.4f el-yuzey %.4f" % (prog, d_def, d_srf), flush=True)

with open(os.path.join(OUT, "handcalc_results.csv"), "w", encoding="utf-8") as f:
    f.write("design;group;section;case;P_kN;M3_kNm;M2_kNm;prog_dcr;hand_def_dcr;hand_surface_dcr;prog_over_hand_def;prog_over_hand_surf;hand_def_over_surf\n")
    for r in rows:
        f.write("%s;%s;%s;%s;%.3f;%.3f;%.3f;%.5f;%.5f;%.5f;%.4f;%.4f;%.4f\n" % (r[:7] + (r[7], r[8], r[9], r[7] / r[8] if r[8] else float('nan'), r[7] / r[9] if r[9] else float('nan'), r[8] / r[9] if r[9] else float('nan'))))
print("TAMAM", len(rows))
