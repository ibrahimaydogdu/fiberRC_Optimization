#!/usr/bin/env python
# Ö3 V2d kapı tabloları (2026-11-23). Önceki betikler (v2b_gate_table.py, v2c_diag_tables.py) DEĞİŞMEDİ; bu betik yeni, salt-ekleme.
# Kullanım: python v4_gate_table.py <04_Results/ex3/v2d dizini>
# Girdi : v2d/etabs/<tasarım>_<P00|P75>/dc_{columns,beams}_<tasarım>_<P00|P75>_{G,W}.csv + console_dc_*.txt   (EtabsEx3De; T1 DLL)
#         v2d/tenv/tenv_<tasarım>.csv (Ex3DumpT tenv; FEM burulma zarfı G/W ayrı), v2d/design_classes.csv (sınıf U/K/M)
# Çıktı : v2d/gate_table.md, v2d_gate_summary.csv, v2d_p75_eksik.csv
# Kapı tanımları ve eşikler: v2d/GATES_V4.md (koşudan ÖNCE yazıldı; SHA günlükte). Eşik oynatılmaz; geçmeyen KALDI.
import csv, sys, os, glob, collections, re, math

root = sys.argv[1]
SENT = 1.0e8
TOL_ABS_AS = 1.0        # mm2 (R-TOL)
TOL_REL = 1.0e-4
TOL_ABS_AV = 1.0e-3     # mm2/mm
L_BEAM = {'BG1': 6.0, 'BG2': 5.0}   # m
RHO_STEEL = 7850.0


def rd(path):
    if not os.path.exists(path): return None
    with open(path, encoding='utf-8-sig') as fh:
        return list(csv.DictReader(fh, delimiter=';'))


def num(rows, keys):
    for r in rows:
        for k in keys:
            if k in r and r[k] != '': r[k] = float(r[k])
    return rows


def direction(ratio, diff):
    if abs(diff) <= TOL_ABS_AS: return 'tolerans içi'
    return 'GÜVENSİZ' if ratio < 0.98 else ('GÜVENLİ' if ratio > 1.10 else 'eşik içi')


classes = {}
cf = os.path.join(root, 'design_classes.csv')
if os.path.exists(cf):
    for r in rd(cf): classes[r['design']] = r

L = []; w = L.append
summ = []
p75rows = [['design', 'session', 'element', 'group', 'face', 'etabs_req_mm2', 'prov_mm2', 'eksik_mm2', 'eksik_kg_celik']]
w('# Ö3 V2d kapı tablosu (GATES_V4; 2026-11-23)\n')
w('Etiket: İÇ+DIŞ HAKEM, otomatik mod; IA\'ya raporlanır, geri alınabilir. ETABS-EŞLEMELİ kimlik/uygulama testi; **"bağımsız doğrulama" DEĞİL**; hiçbir sayı makale bulgusu değildir; "doğrulandı" yok. Eşikler GATES_V4.md ile (oynatılmadı). Birincil = P00 (PatLLF 0); P75 (PatLLF 0,75) zorunlu eşlik.\n')

dirs = sorted(d for d in glob.glob(os.path.join(root, 'etabs', '*_P*')) if os.path.isdir(d))
for dd in dirs:
    tag = os.path.basename(dd)                 # <tasarım>_<P00|P75>
    design, pat = tag.rsplit('_', 1)
    cls = classes.get(design, {}).get('class', '?')
    carry = cls in ('U', 'K')
    w('\n## %s | PatLLF %s | sınıf %s%s\n' % (design, pat, cls, '' if carry else ' (kapı taşımaz; BİLGİ)'))
    w('| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |')
    w('|---|---|---|---|---|---|')
    # --- GATE satırları (araç günlüğü): PREF, COMBO-*
    con = (glob.glob(os.path.join(dd, 'console_dc_*.txt')) or [''])[0]
    if con:
        for ln in open(con, encoding='utf-8-sig', errors='replace').read().splitlines():
            if ln.startswith('GATE|'):
                p = ln.split('|')
                if len(p) >= 8:
                    w('| %s | %s | %s | %s | %s | %s |' % (p[1], p[2], p[3], p[4].replace('|', '/'), p[5], p[6]))
                    summ.append((design, pat, p[1], p[2], p[6], p[4][:80]))
    beams = {}; cols = {}
    for sess in ('G', 'W'):
        bm = rd(os.path.join(dd, 'dc_beams_%s_%s.csv' % (tag, sess)))
        cm = rd(os.path.join(dd, 'dc_columns_%s_%s.csv' % (tag, sess)))
        if bm is not None:
            num(bm, ['etabs_top_req', 'etabs_bot_req', 'etabs_av_s', 'prov_top', 'prov_bot', 'prog_top_nt', 'prog_bot_nt', 'prog_av_s_etabsform', 'prov_av_s',
                     'etabs_tlng', 'etabs_ttrn', 'prog_tu_kNm', 'prog_phiTth_kNm', 'prog_t_req', 'prog_al', 'prog_atps_req', 'prog_atps', 'prog_top_t1', 'prog_bot_t1', 'prog_tors_tot_t1', 'prog_vreb_t1'])
            beams[sess] = bm
        if cm is not None:
            for r in cm: r['e'] = float(r['etabs_dcr']); r['p'] = float(r['prog_dcr'])
            cols[sess] = cm

    def envelope(bm):
        env = collections.defaultdict(lambda: collections.defaultdict(float))
        for r in bm:
            e = env[r['element']]
            for k in ('etabs_top_req', 'etabs_bot_req', 'etabs_av_s', 'prog_top_t1', 'prog_bot_t1', 'etabs_tlng', 'etabs_ttrn', 'prog_al', 'prog_atps_req', 'prog_tu_kNm'):
                e[k] = max(e[k], r[k])
            vr = r['prog_vreb_t1'] if r['prog_t_req'] > 0 else r['prog_av_s_etabsform']
            e['prog_vreb'] = max(e['prog_vreb'], vr)
            e['tors_any'] = max(e['tors_any'], r['prog_t_req'])
            e['phiTth'] = r['prog_phiTth_kNm']
            e['prov_top'] = r['prov_top']; e['prov_bot'] = r['prov_bot']; e['prov_av_s'] = r['prov_av_s']; e['group'] = r['group']
        return env

    envs = {s: envelope(b) for s, b in beams.items()}
    # ---- B1 (yüz bazlı, T1'li program)
    for sess, env in envs.items():
        for face, kp, ke in (('üst', 'prog_top_t1', 'etabs_top_req'), ('alt', 'prog_bot_t1', 'etabs_bot_req')):
            rat = []; nsent = 0
            for el, e in env.items():
                if e[ke] > 50.0:
                    if e[kp] >= SENT: nsent += 1
                    else: rat.append((e[kp] / e[ke], e[kp] - e[ke], el))
            if not rat:
                w('| V4-B1 | %s | %s yüzü: ETABS As > 50 mm² yüz yok | ÖLÇÜLEMEDİ | 0,98–1,10 | ÖLÇÜLEMEDİ |' % (sess, face)); continue
            bad = [t for t in rat if (t[0] < 0.98 or t[0] > 1.10) and abs(t[1]) > max(TOL_ABS_AS, TOL_REL * 1.0)]
            mn = min(rat, key=lambda t: t[0]); mx = max(rat, key=lambda t: t[0])
            st = 'GEÇTİ' if not bad else 'KALDI'
            dirs_ = '/'.join(sorted(set(direction(t[0], t[1]) for t in bad))) or 'eşik içi/tolerans içi'
            w('| V4-B1 | %s | %s yüzü program(T1)/ETABS (zarf; %d yüz; sentinel %d) | min %.4f (%s), max %.4f (%s); band dışı %d; %s | 0,98–1,10 (+ R-TOL 1 mm²) | %s |' % (sess, face, len(rat), nsent, mn[0], mn[2], mx[0], mx[2], len(bad), dirs_, st))
            summ.append((design, pat, 'V4-B1', sess + '-' + face, st if carry else 'BİLGİ(' + st + ')', '%.3f-%.3f; band dışı %d; sentinel %d; %s' % (mn[0], mx[0], len(bad), nsent, dirs_)))
    # ---- B1b (G+W)
    if envs:
        agg = collections.defaultdict(lambda: collections.defaultdict(float))
        for sess, env in envs.items():
            for el, e in env.items():
                a = agg[el]
                a['etabs_top_req'] = max(a['etabs_top_req'], e['etabs_top_req']); a['etabs_bot_req'] = max(a['etabs_bot_req'], e['etabs_bot_req'])
                a['etabs_av_s'] = max(a['etabs_av_s'], e['etabs_av_s']); a['etabs_ttrn'] = max(a['etabs_ttrn'], e['etabs_ttrn'])
                a['prov_top'] = e['prov_top']; a['prov_bot'] = e['prov_bot']; a['prov_av_s'] = e['prov_av_s']; a['group'] = e['group']
        b1 = []
        for el, e in agg.items():
            for face, kr, kp in (('üst', 'etabs_top_req', 'prov_top'), ('alt', 'etabs_bot_req', 'prov_bot')):
                if 0 < e[kp] < SENT:
                    over = e[kr] - e[kp]
                    ok = over <= max(TOL_ABS_AS, TOL_REL * e[kp])
                    b1.append((e[kr] / e[kp], el, face, ok, over, e['group'], e[kr], e[kp]))
        if b1:
            mx = max(b1, key=lambda t: t[0]); nover = sum(1 for t in b1 if not t[3])
            st = 'GEÇTİ' if nover == 0 else 'KALDI'
            w('| V4-B1b | G+W | ETABS gerekli As / programın sağladığı As (T1; %d yüz) | max %.6f (%s %s); tolerans dışı %d yüz | ≤ 1 + R-TOL | %s |' % (len(b1), mx[0], mx[1], mx[2], nover, st))
            summ.append((design, pat, 'V4-B1b', 'G+W', st if carry else 'BİLGİ(' + st + ')', 'max %.6f; tolerans dışı %d' % (mx[0], nover)))
            if pat == 'P75':
                for t in b1:
                    if not t[3]:
                        deficit = t[6] - t[7]
                        p75rows.append([design, 'G+W', t[1], t[5], t[2], '%.2f' % t[6], '%.2f' % t[7], '%.2f' % deficit, '%.4f' % (deficit * 1e-6 * L_BEAM.get(t[5], 5.0) * RHO_STEEL)])
                nd = sum(1 for t in b1 if not t[3])
                kg = sum((t[6] - t[7]) * 1e-6 * L_BEAM.get(t[5], 5.0) * RHO_STEEL for t in b1 if not t[3])
                w('| V4-P75-EKSİK | G+W | P75: ETABS As > program sağlanan As + tolerans (eleman×yüz) | %d yüz; eksik çelik ≈ %.2f kg (yalnız eksik, eleman boyu x ρ çelik) | BİLGİ | BİLGİ |' % (nd, kg))
                summ.append((design, pat, 'V4-P75-EKSİK', 'G+W', 'BİLGİ', '%d yüz; %.2f kg' % (nd, kg)))
        # B2b (BİLGİ): (VRebar + 2 TTrn) / sağlanan Av/s
        b2 = []
        for el, e in agg.items():
            if e['prov_av_s'] > 0:
                tot = e['etabs_av_s'] + 2.0 * e['etabs_ttrn']
                b2.append((tot / e['prov_av_s'], el, tot - e['prov_av_s']))
        if b2:
            mx = max(b2, key=lambda t: t[0]); nover = sum(1 for t in b2 if t[2] > max(TOL_ABS_AV, TOL_REL * 1.0))
            st = 'GEÇTİ' if nover == 0 else 'KALDI'
            w('| V4-B2b | G+W | ETABS (VRebar + 2 TTrnRebar) / programın sağladığı Av/s (%d kiriş) | max %.4f (%s); tolerans dışı %d | ≤ 1 + R-TOL (BİLGİ) | %s (BİLGİ) |' % (len(b2), mx[0], mx[1], nover, st))
            summ.append((design, pat, 'V4-B2b', 'G+W', 'BİLGİ(' + st + ')', 'max %.4f' % mx[0]))
    # ---- B2 (yalnız G)
    if 'G' in envs:
        ra = [(e['prog_vreb'] / e['etabs_av_s'], el, e['prog_vreb'] - e['etabs_av_s']) for el, e in envs['G'].items() if e['etabs_av_s'] > 1e-9]
        if ra:
            bad = [t for t in ra if (t[0] < 0.98 or t[0] > 1.02) and abs(t[2]) > TOL_ABS_AV]
            mn = min(ra, key=lambda t: t[0]); mx = max(ra, key=lambda t: t[0])
            st = 'GEÇTİ' if not bad else 'KALDI'
            w('| V4-B2 | G | gravite Av/s (VRebar anlamı) program(T1)/ETABS (zarf; %d kiriş) | min %.4f (%s), max %.4f (%s); band dışı %d | 0,98–1,02 (+ R-TOL) | %s |' % (len(ra), mn[0], mn[1], mx[0], mx[1], len(bad), st))
            summ.append((design, pat, 'V4-B2', 'G', st if carry else 'BİLGİ(' + st + ')', '%.3f-%.3f; band dışı %d' % (mn[0], mx[0], len(bad))))
    # ---- Torsiyon kapıları (T-ENV durum, T-AL, T-AT, T-DUY)
    for sess, env in envs.items():
        dis = []; borderline = []; both = []
        for el, e in env.items():
            fem_req = e['tors_any'] > 0
            et_req = e['etabs_tlng'] > 1e-9 or e['etabs_ttrn'] > 1e-9
            ratio = (e['prog_tu_kNm'] / e['phiTth']) if e['phiTth'] > 0 else 0
            if fem_req != et_req:
                (borderline if abs(ratio - 1.0) <= 0.02 else dis).append((el, ratio, fem_req, et_req))
            if fem_req and et_req: both.append((el, e))
        st = 'GEÇTİ' if not dis else 'KALDI'
        w('| V4-T-ENV | %s | burulma durumu (FEM Tu ≥ φTth ↔ ETABS TLng/TTrn > 0; %d kiriş) | uyuşmazlık %d (%s); eşik-yakını (±%%2) muaf %d (%s) | = 0 (muaf: ±%%2) | %s |' % (sess, len(env), len(dis), ', '.join('%s %.3f F%d/E%d' % (a, b, int(c), int(d_)) for a, b, c, d_ in dis[:6]), len(borderline), ', '.join('%s %.3f' % (a, b) for a, b, _, _ in borderline[:6]), st))
        summ.append((design, pat, 'V4-T-ENV', sess, st if carry else 'BİLGİ(' + st + ')', 'uyuşmazlık %d; eşik-yakını %d; FEM gerekli %d, ETABS gerekli %d' % (len(dis), len(borderline), sum(1 for e in env.values() if e['tors_any'] > 0), sum(1 for e in env.values() if e['etabs_tlng'] > 1e-9))))
        if both:
            ral = [(e['prog_al'] / e['etabs_tlng'], el) for el, e in both if e['etabs_tlng'] > 1e-9]
            rat_ = [(e['prog_atps_req'] / e['etabs_ttrn'], el) for el, e in both if e['etabs_ttrn'] > 1e-9]
            if ral:
                bad = [t for t in ral if t[0] < 0.98 or t[0] > 1.02]; mn = min(ral); mx = max(ral)
                st = 'GEÇTİ' if not bad else 'KALDI'
                w('| V4-T-AL | %s | program Al / ETABS TLngRebar (%d kiriş) | min %.4f (%s), max %.4f (%s); band dışı %d | 0,98–1,02 | %s |' % (sess, len(ral), mn[0], mn[1], mx[0], mx[1], len(bad), st))
                summ.append((design, pat, 'V4-T-AL', sess, st if carry else 'BİLGİ(' + st + ')', '%.4f-%.4f' % (mn[0], mx[0])))
            if rat_:
                bad = [t for t in rat_ if t[0] < 0.98 or t[0] > 1.02]; mn = min(rat_); mx = max(rat_)
                st = 'GEÇTİ' if not bad else 'KALDI'
                w('| V4-T-AT | %s | program At/s (talep) / ETABS TTrnRebar (%d kiriş) | min %.4f (%s), max %.4f (%s); band dışı %d | 0,98–1,02 | %s |' % (sess, len(rat_), mn[0], mn[1], mx[0], mx[1], len(bad), st))
                summ.append((design, pat, 'V4-T-AT', sess, st if carry else 'BİLGİ(' + st + ')', '%.4f-%.4f' % (mn[0], mx[0])))
        near = [el for el, e in env.items() if e['phiTth'] > 0 and abs(e['prog_tu_kNm'] / e['phiTth'] - 1.0) <= 0.005]
        w('| V4-T-DUY | %s | |Tu/φTth − 1| ≤ %%0,5 kiriş sayısı | %d (%s) | BİLGİ | BİLGİ |' % (sess, len(near), ', '.join(near[:6])))
        summ.append((design, pat, 'V4-T-DUY', sess, 'BİLGİ', str(len(near))))
    # ---- Kolon kapıları
    for sess, cm in cols.items():
        emax = max(r['e'] for r in cm); pmax = max(r['p'] for r in cm)
        cd1 = sum(1 for r in cm if r['e'] > 1.0 + 1e-9 and r['p'] <= 1.0)
        st1 = 'GEÇTİ' if cd1 == 0 else 'KALDI'
        sel = [r for r in cm if r['e'] > 0.02]
        rats = sorted(r['p'] / r['e'] for r in sel)
        mn = rats[0] if rats else float('nan'); nlow = sum(1 for t in rats if t < 0.95)
        st2 = 'GEÇTİ' if rats and mn >= 0.95 else 'KALDI'
        selb = [r for r in cm if r['e'] >= 0.5 * emax]
        mnb = min(r['p'] / r['e'] for r in selb)
        stb = 'GEÇTİ' if mnb >= 0.95 else 'KALDI'
        gap = 100.0 * (emax - pmax) / emax
        st3 = 'GEÇTİ' if gap <= 5.0 else 'KALDI'
        for gid, meas, thr, st in (('V4-CD1', 'ETABS D/C > 1 ve program ≤ 1: %d satır' % cd1, '= 0', st1), ('V4-CD2', 'program/ETABS min %.3f (%d satır < 0,95; %d satır)' % (mn, nlow, len(sel)), 'min ≥ 0,95', st2),
                                   ('V4-CD2b', 'ETABS D/C ≥ 0,5×kritik: %d satır, min oran %.3f' % (len(selb), mnb), '≥ 0,95', stb), ('V4-CD3', 'kritik D/C ETABS %.4f program %.4f; (ETABS−program)/ETABS = %.2f %%' % (emax, pmax, gap), '≤ %5', st3)):
            w('| %s | %s | %s | %s | %s | %s |' % (gid, sess, 'kolon D/C', meas, thr, st))
            summ.append((design, pat, gid, sess, st if carry else 'BİLGİ(' + st + ')', meas[:90]))

# ---- matris: kapı x tasarım (oturumlar birlikte: hepsi GEÇTİ ise GEÇTİ, biri KALDI ise KALDI)
w(chr(10) + '## Matris: kapı × tasarım (P00 / P75); tüm oturumlar birlikte' + chr(10))
ORDER = ['mid', 'big', 'ort', 'min', 'n1', 'n2', 'n5', 'n6', 'n7', 'n9']
designs_all = sorted(set(s_[0] for s_ in summ), key=lambda d: ORDER.index(d) if d in ORDER else 99)
gates_all = ['V4-B1', 'V4-B1b', 'V4-B2', 'V4-T-ENV', 'V4-T-AL', 'V4-T-AT', 'V4-CD1', 'V4-CD2', 'V4-CD2b', 'V4-CD3']
w('| Kapı | ' + ' | '.join('%s (%s)' % (d, classes.get(d, {}).get('class', '?')) for d in designs_all) + ' |')
w('|---|' + '---|' * len(designs_all))


def cell(g, d, p):
    st = [s_[4] for s_ in summ if s_[0] == d and s_[1] == p and s_[2] == g]
    if not st: return '-'
    core = [x.replace('BİLGİ(', '').replace(')', '') for x in st]
    return 'GEÇTİ' if all(x == 'GEÇTİ' for x in core) else ('KALDI' if any(x == 'KALDI' for x in core) else core[0])


for g in gates_all:
    w('| %s | ' % g + ' | '.join('%s / %s' % (cell(g, d, 'P00'), cell(g, d, 'P75')) for d in designs_all) + ' |')

# ---- özet
w('\n## Özet: kapı × tasarım × PatLLF\n')
w('| Tasarım | PatLLF | Kapı | Oturum | Durum | Ölçülen |')
w('|---|---|---|---|---|---|')
for s in summ: w('| %s | %s | %s | %s | %s | %s |' % s)
with open(os.path.join(root, 'gate_table.md'), 'w', encoding='utf-8') as fh: fh.write('\n'.join(L) + '\n')
with open(os.path.join(root, 'v2d_gate_summary.csv'), 'w', encoding='utf-8-sig', newline='') as fh:
    cw = csv.writer(fh, delimiter=';'); cw.writerow(['tasarım', 'PatLLF', 'kapı', 'oturum', 'durum', 'ölçülen'])
    for s in summ: cw.writerow(s)
with open(os.path.join(root, 'v2d_p75_eksik.csv'), 'w', encoding='utf-8-sig', newline='') as fh:
    csv.writer(fh, delimiter=';').writerows(p75rows)
cnt = collections.Counter((s[2], s[4].split('(')[0]) for s in summ)
print('gate_table.md yazıldı; kapı sayısı', len(summ))
for k, v in sorted(cnt.items()): print(k, v)
