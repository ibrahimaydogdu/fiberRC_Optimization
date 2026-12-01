#!/usr/bin/env python
# V3a (4): P-M uc capa noktasi, ELLE (bagimsiz Python; program kodu KULLANILMAZ) - program (anchors.csv) - ETABS (6 radyal kapasite noktasi).
# ACI 318M-14: 22.2 (epsCu 0,003; Es 200 GPa; beta1 0,85 @ 30 MPa; fy 420), Pn,max = 0,80 Po (22.4.2.1), phi 21.2.2 (tied: 0,65 .. 0,90, epsT 0,002 .. 0,005).
# ETABS kapasite noktasi: radyal D/C tanimi (OL/OC): kapasite noktasi = talep / ratio (ETABS ratio 3 hane; P-M-M uzayinda dogru uzerinde). Yalniz baskin-yon karsilastirmasi (ÇIKARIM; ikincil moment yok sayilir).
import csv, os, math
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '04_Results', 'ex3', 'v3a', 'colsens')
ES = 200000.0; ECU = 0.003; FY = 420.0

def sec(b, h, fc, nbars, dia, cover):
    # 4 kose (nbars = 4): iki satir x 2 cubuk (300x300 ve 350x300). Genel N icin yalniz 4 desteklenir (uygun 6 satirin hepsi N = 4)
    assert nbars == 4
    ab = math.pi * dia * dia / 4.0
    return dict(b=b, h=h, fc=fc, ys=[cover, h - cover], as_=[2 * ab, 2 * ab])

def phi(et):
    return 0.65 if et <= 0.002 else (0.90 if et >= 0.005 else 0.65 + 0.25 * (et - 0.002) / 0.003)

def at_c(s, c, bend_dir_h=None):
    b, h, fc = s['b'], s['h'], s['fc']
    b1 = 0.85 if fc <= 28 else max(0.65, 0.85 - 0.05 * (fc - 28) / 7.0)
    a = min(b1 * c, h)
    cc = 0.85 * fc * b * a
    pn = cc; mn = cc * (h / 2 - a / 2)
    et = 0.0; ymax = 0.0
    for y, ar in zip(s['ys'], s['as_']):
        eps = ECU * (c - y) / c
        fs = max(-FY, min(FY, ES * eps))
        net = fs - (0.85 * fc if y <= a else 0.0)
        f = net * ar
        pn += f; mn += f * (h / 2 - y)
        if y > ymax: ymax = y; et = -eps
    ph = phi(et)
    return pn, mn, ph, et

def po(s): return 0.85 * s['fc'] * (s['b'] * s['h'] - sum(s['as_'])) + FY * sum(s['as_'])

def curve(s):
    pts = []
    pmaxd = 0.65 * 0.8 * po(s)
    c = 0.5
    while c < 20 * s['h']:
        pn, mn, ph, et = at_c(s, c)
        pts.append((min(ph * pn, pmaxd), abs(ph * mn)))
        c *= 1.01
    return sorted(pts), pmaxd

def cap_m(curve_pts, p):
    for (p0, m0), (p1, m1) in zip(curve_pts, curve_pts[1:]):
        if p0 <= p <= p1 and p1 > p0: return m0 + (m1 - m0) * (p - p0) / (p1 - p0)
    return float('nan')

rows = list(csv.DictReader(open(os.path.join(R, '..', '..', 'v2f', 'colcap', 'colcap.csv')), delimiter=';'))
out = ['# V3a (4): P-M uc capa noktasi, elle / program / ETABS (6 radyal kapasite noktasi; 3 kolon, tek tasarim; genellenmez)\n',
       'Etiket: HESAP (elle, bagimsiz Python), FEM (program `colsens/anchors.csv`), ETABS-DOGRUDAN (6 ratio) + CIKARIM (radyal kapasite noktasi, ikincil moment yok sayilir). Yon: program D/C ETABS\'ten **yuksek** (muhafazakar). Hicbiri makale bulgusu degildir.\n',
       '## 1. Capa noktalari (kesit, 4 kose cubugu Ø20, f\'c 30, d\' = 60 mm bar merkezi)\n',
       '| kesit (b x h) | Po (kN) elle | Po program | φPn,max elle | φPn,max program | φMn(P=0) elle (kN·m) | φMn(P=0) program | dengeli φPn elle | dengeli φMn elle | dengeli φMn program |', '|---|---|---|---|---|---|---|---|---|---|']
anc = list(csv.DictReader(open(os.path.join(R, 'anchors.csv')), delimiter=';'))
seen = set()
for a in anc:
    key = (a['b'], a['h'], a['direction'])
    if key in seen: continue
    seen.add(key)
    b, h = float(a['b']), float(a['h'])
    # program 'M3 (major)' = egilme h boyunca (derinlik h), 'M2 (minor)' = derinlik b
    depth, width = (h, b) if 'major' in a['direction'] else (b, h)
    s = sec(width, depth, 30.0, 4, 20.0, 60.0)
    pts, pmaxd = curve(s)
    m0 = cap_m(pts, 0.0) / 1e6
    cb = (0.003 / (0.003 + 0.0021)) * (depth - 60.0) + 0.0   # dengeli: epsT = epsy; c = d * 0,003/(0,003+epsy) , d = h - 60
    cb = 0.003 / (0.003 + FY / ES) * (depth - 60.0)
    pn, mn, ph, et = at_c(s, cb)
    out.append('| %.0f x %.0f (%s) | %.3f | %.3f | %.3f | %.3f | %.3f | %.3f | %.3f | %.3f | %.3f |' % (b, h, a['direction'], po(s) / 1e3, float(a['Po_kN']), pmaxd / 1e3, float(a['PhiPnMax_kN']), m0, float(a['PhiMn_P0_kNm']), ph * pn / 1e3, abs(ph * mn) / 1e6, float(a['Balanced_PhiMn_kNm'])))
out.append('\nNot: program ColCurve P=0 noktasini 160 noktali egrinin dogrusal enterpolasyonu ile verir (elle: 1 %% adimli tarama); fark ≤ enterpolasyon duzeyindedir.\n')
out.append('## 2. ETABS radyal kapasite noktalari ↔ elle egri (baskin yon; ÇIKARIM)\n')
out.append('| satir | P talep (kN) | M baskin (kN·m) | ETABS ratio | ETABS kapasite noktasi P (kN) | M (kN·m) | elle φMn(P_cap) | M_cap(ETABS)/elle | program D/C ÷ ETABS (V2f) |')
out.append('|---|---|---|---|---|---|---|---|---|')
for r in rows:
    b, h = float(r['b']), float(r['h']); p = float(r['P_kN']); m3 = abs(float(r['MMajor_kNm'])); m2 = abs(float(r['MMinor_kNm'])); er = float(r['etabs_ratio'])
    if m3 >= m2: depth, width, mdom, mname = h, b, m3, 'M major (derinlik h)'
    else: depth, width, mdom, mname = b, h, m2, 'M minor (derinlik b)'
    s = sec(width, depth, 30.0, 4, 20.0, 60.0); pts, pmaxd = curve(s)
    pcap = p / er; mcap = mdom / er
    hand = cap_m(pts, pcap * 1000.0) / 1e6
    out.append('| %s %s (%s) | %.1f | %.2f (%s) | %.5f | %.1f | %.2f | %.2f | %.3f | %.4f |' % (r['design'][:6], r['label'], r['group'], p, mdom, mname, er, pcap, mcap, hand, mcap / hand if hand == hand else float('nan'), float(r['ratio_prog_over_etabs'])))
out.append('\nOkuma (yorumsuz): oran M_cap(ETABS)/elle > 1 ise ETABS aynı P\'de elle (d\' = 60 mm, 4Ø20) egrisinden daha YUKSEK moment kapasitesi veriyor (ikincil moment yok sayildi: ETABS biaksiyel, elle uniaksiyel -> elle degerler biaksiyel etkiyi icermez). Program D/C ÷ ETABS > 1 satirlariyla yon tutarli ise "program muhafazakar" okunur; nedeni (d\', cubuk yerlesimi, phi, radyal tanim) AÇIK.')
# ---- 3. radyal D/C: elle uniaksiyel / elle biaksiyel DOGRUSAL toplam (programin tanimi, ayri kodla) / ETABS / program
def radial_lin(pu_kN, m3, m2, c3, c2):
    lo, hi = 0.001, 50.0
    def g(lam):
        t = 0.0
        if m3 > 0:
            c = cap_m(c3[0], pu_kN * lam * 1000) / 1e6
            if not c == c or c <= 0: return 1e9
            t += lam * m3 / c
        if m2 > 0:
            c = cap_m(c2[0], pu_kN * lam * 1000) / 1e6
            if not c == c or c <= 0: return 1e9
            t += lam * m2 / c
        return t
    for _ in range(80):
        mid = 0.5 * (lo + hi)
        if g(mid) < 1.0: lo = mid
        else: hi = mid
    return 1.0 / lo
out.append('\n## 3. Radyal D/C: elle (uniaksiyel baskin yon; biaksiyel dogrusal toplam) <-> ETABS <-> program (HESAP, ayri kodla; ETABS tablosundaki moment zaten e_min icerir)\n')
out.append('| satir | ETABS ratio | elle uniaksiyel radyal D/C | elle biaksiyel DOGRUSAL toplam radyal D/C | program D/C (V2f colcap) | ETABS/elle-uni | program/elle-lin |')
out.append('|---|---|---|---|---|---|---|')
for r in rows:
    b, h = float(r['b']), float(r['h']); p = float(r['P_kN']); m3 = abs(float(r['MMajor_kNm'])); m2 = abs(float(r['MMinor_kNm'])); er = float(r['etabs_ratio']); pg = float(r['prog_dcr_with_etabs_PM'])
    s3 = sec(b, h, 30.0, 4, 20.0, 60.0); s2 = sec(h, b, 30.0, 4, 20.0, 60.0)
    c3 = curve(s3); c2 = curve(s2)
    uni = radial_lin(p, m3, 0.0, c3, c2) if m3 >= m2 else radial_lin(p, 0.0, m2, c3, c2)
    lin = radial_lin(p, m3, m2, c3, c2)
    out.append('| %s %s | %.5f | %.4f | %.4f | %.4f | %.3f | %.3f |' % (r['design'][:6], r['label'], er, uni, lin, pg, er / uni, pg / lin))
out.append('\nOkuma (yorumsuz): "elle biaksiyel dogrusal" sutunu programin RadialDcr tanimini (lam P noktasinda M3/phiMn3 + M2/phiMn2 = 1) bagimsiz kodla yeniden uretir; son sutun ~ 1 ise program D/C bu tanimdan gelir. ETABS/elle-uni 1,0x ise ETABS ratio uniaksiyel hesaba yakin, programin dogrusal toplami kadar yukseltmemis. ETABS biaksiyel yuzey tanimi dogrudan okunmadi: CIKARIM; "kapasite farkinin nedeni bilindi" DENMEZ; yon: program muhafazakar.')
open(os.path.join(R, 'PM_ANCHORS_HAND.md'), 'w', encoding='utf-8').write('\n'.join(out) + '\n'); print('\n'.join(out))
