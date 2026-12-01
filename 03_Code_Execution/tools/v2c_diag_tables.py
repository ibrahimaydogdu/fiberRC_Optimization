#!/usr/bin/env python
# Ö3 V2c tanı tabloları (2026-11-23). V2b aracı (v2b_gate_table.py) DEĞİŞMEDİ; bu betik yeni, salt-ekleme.
# Kullanım: python v2c_diag_tables.py <04_Results/ex3 dizini>
# Girdi : v2b_dc/<tasarım>/dc_{columns,beams}_<tag>_{G,W}.csv + console_dc_*.txt (PatLLF = 0,75 varsayılan; DONMUŞ ham)
#         v2c_diag/dc_pat0_<tasarım>/... (PatLLF = 0), v2c_diag/mid_sdcD_assign, mid_sdcA_default (2x2)
# Çıktı : v2c_diag/V2C_GATES.md, v2c_gate_summary.csv, v2c_cd2_2x2.csv
# Kapı eşikleri EK-2 ile AYNI (B1 0,98-1,10; B1b <= 1; CD2 >= 0,95); yeni kimlikler V2c-*. Kural/eşik oynatılmaz. Yön etiketi: GÜVENSİZ (program < ETABS) / GÜVENLİ (program > ETABS).
import csv, sys, os, glob, collections, re

root = sys.argv[1]
v2b = os.path.join(root, 'v2b_dc'); v2c = os.path.join(root, 'v2c_diag')
SENT = 1.0e8   # program sentinel (1e9: kesit tek sıralı eğilmede uygulanamaz)


def rd(path):
    if not os.path.exists(path): return None
    with open(path, encoding='utf-8-sig') as fh:
        return list(csv.DictReader(fh, delimiter=';'))


def prog_ok(console):
    """programın kendi kıstasına göre uygun mu: PROGRAM-KİRİŞ satırında Infinity yok ve kolon D/C <= 1"""
    if not os.path.exists(console): return None, ''
    txt = open(console, encoding='utf-8-sig', errors='replace').read()
    inf = 'Infinity' in ''.join(l for l in txt.splitlines() if l.startswith('PROGRAM-KİRİŞ') or l.startswith('PROGRAM-K'))
    dcr = [float(m.group(1)) for m in re.finditer(r'PROGRAM-KOLON [^:]+: DcrMax ([0-9.]+)', txt)]
    mx = max(dcr) if dcr else float('nan')
    return (not inf) and mx <= 1.0 + 1e-9, 'kolon DcrMax %.3f%s' % (mx, '; AsTop/AsBot Infinity' if inf else '')


def load_beams(d, tag, sess):
    bm = rd(os.path.join(d, 'dc_beams_%s_%s.csv' % (tag, sess)))
    if bm is None: return None
    keys = ('etabs_top_req', 'etabs_bot_req', 'etabs_av_s', 'prov_top', 'prov_bot', 'prog_top_nt', 'prog_bot_nt', 'prog_av_s_etabsform', 'prov_av_s')
    for r in bm:
        for k in keys: r[k] = float(r[k])
    return bm


def envelope(bm):
    env = collections.defaultdict(lambda: collections.defaultdict(float))
    for r in bm:
        e = env[r['element']]
        for k in ('etabs_top_req', 'etabs_bot_req', 'etabs_av_s', 'prog_top_nt', 'prog_bot_nt'):
            e[k] = max(e[k], r[k])
        e['prov_top'] = r['prov_top']; e['prov_bot'] = r['prov_bot']; e['group'] = r['group']
    return env


def direction(ratio):
    return 'GÜVENSİZ' if ratio < 0.98 else ('GÜVENLİ' if ratio > 1.10 else 'eşik içi')


L = []; w = L.append
summ = []
w('# Ö3 V2c tanı turu: kapı tabloları (2026-11-23)\n')
w('Etiket: ETABS-EŞLEMELİ tanı (kimlik/uygulama testi; "bağımsız doğrulama" DEĞİL). Eşikler EK-2 ile aynı (oynatılmadı); kapı kimlikleri V2c-*; V2b sonuçlarının yerine GEÇMEZ. Hiçbir sayı makale bulgusu değildir.')
w('Veri kümeleri: **P75** = V2b ham (ETABS PatLLF = 0,75 varsayılan, DONMUŞ); **P00** = V2c koşusu (ETABS PatLLF = 0; aynı model/dll 0379101b…).\n')

sets = [('P75', v2b, lambda d: d, ['mid', 'big', 'min', 'ort']), ('P00', v2c, lambda d: 'dc_pat0_' + d, ['mid', 'big', 'min', 'ort'])]
w('## 1. B1 / B1b (kiriş gerekli As), yön etiketli, sentinel ayrı sınıf\n')
w('| Küme | Tasarım | Uygun mu (program kıstası) | Oturum | Yüz | Yüz sayısı | min oran | max oran | Yön | Sentinel (program uygulanamaz) | B1 durum | B1b max (ETABS req/prov) | B1b > 1 yüz | B1b durum |')
w('|---|---|---|---|---|---|---|---|---|---|---|---|---|---|')
for name, base, sub, dess in sets:
    for d in dess:
        dd = os.path.join(base, sub(d) if name == 'P00' else d)
        if not os.path.isdir(dd): continue
        con = (glob.glob(os.path.join(dd, 'console_dc_*.txt')) or [''])[0]
        ok, okinfo = prog_ok(con)
        begin = {}
        for sess in ('G', 'W'):
            bm = load_beams(dd, d, sess)
            if bm is None: continue
            begin[sess] = bm
            env = envelope(bm)
            for face, kp, ke in (('üst', 'prog_top_nt', 'etabs_top_req'), ('alt', 'prog_bot_nt', 'etabs_bot_req')):
                rat = []; nsent = 0
                for el, e in env.items():
                    if e[ke] > 50.0:
                        if e[kp] >= SENT: nsent += 1
                        else: rat.append(e[kp] / e[ke])
                if not rat:
                    w('| %s | %s | %s | %s | %s | 0 | - | - | - | %d | ÖLÇÜLEMEDİ | | | |' % (name, d, 'EVET' if ok else 'HAYIR (' + okinfo + ')', sess, face, nsent)); continue
                mn, mx = min(rat), max(rat)
                st = 'GEÇTİ' if mn >= 0.98 and mx <= 1.10 else 'KALDI'
                dirs = '/'.join(sorted(set(direction(r) for r in rat if direction(r) != 'eşik içi'))) or 'eşik içi'
                w('| %s | %s | %s | %s | %s | %d | %.3f | %.3f | %s | %d | %s | | | |' % (name, d, 'EVET' if ok else 'HAYIR (' + okinfo + ')', sess, face, len(rat), mn, mx, dirs, nsent, st))
                summ.append((name, d, 'V2c-B1', sess + '-' + face, st, '%.3f-%.3f; sentinel %d; %s; uygun=%s' % (mn, mx, nsent, dirs, ok)))
        if begin:
            envAll = collections.defaultdict(lambda: collections.defaultdict(float))
            for sess, bm in begin.items():
                for r in bm:
                    e = envAll[r['element']]
                    for k in ('etabs_top_req', 'etabs_bot_req'): e[k] = max(e[k], r[k])
                    e['prov_top'] = r['prov_top']; e['prov_bot'] = r['prov_bot']
            b1 = []
            for el, e in envAll.items():
                if 0 < e['prov_top'] < SENT: b1.append((e['etabs_top_req'] / e['prov_top'], el, 'üst'))
                if 0 < e['prov_bot'] < SENT: b1.append((e['etabs_bot_req'] / e['prov_bot'], el, 'alt'))
            mx = max(b1, key=lambda t: t[0]); nov = sum(1 for t in b1 if t[0] > 1.0 + 1e-9)
            st = 'GEÇTİ' if mx[0] <= 1.0 + 1e-9 else 'KALDI'
            w('| %s | %s | %s | G+W | tümü | %d | | %.4f (%s %s) | %s | | | %.4f (%s %s) | %d | %s |' % (name, d, 'EVET' if ok else 'HAYIR (' + okinfo + ')', len(b1), mx[0], mx[1], mx[2], 'GÜVENSİZ (ETABS > sağlanan)' if mx[0] > 1.0 else 'güvenli', mx[0], mx[1], mx[2], nov, st))
            summ.append((name, d, 'V2c-B1b', 'G+W', st, '%.4f; >1 yüz %d; uygun=%s' % (mx[0], nov, ok)))

# --- CD2 / CD2b / CD3 / CD1: tüm kümeler ve 2x2
w('\n## 2. CD2 (V2b tanımı, ağırlıksız) ve CD2b (ağırlıklı: ETABS D/C >= 0,5 x oturum kritik D/C; program/ETABS >= 0,95); SDC x çerçeve tipi 2x2 (yalnız mid)\n')
w('CD2b tanımı iç Critic önerisindendir ("ETABS D/C ≥ 0,5 × kritik"); sonuçlara bakılmadan bu betikte sabitlendi; eşik 0,95 (CD2 ile aynı). ')
w('Sürekli özet: program/ETABS D/C oranı yüzdelikleri (ETABS D/C > 0,02 satırları).\n')
w('| Küme | Tasarım/koşu | SDC | Çerçeve tipi atanmış | Oturum | maks ETABS D/C | CD1 ihlal | CD2 min oran (< 0,95 satır) | CD2 durum | CD2b satır (≥0,5×kritik) | CD2b min oran | CD2b durum | CD3 fark % | oran p5 / p50 / p95 | CD3 durum |')
w('|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|')
runs = [('P75', 'v2b_dc/mid', 'mid', 'A', 'evet'), ('P75', 'v2b_dc/big', 'big', 'A', 'evet'), ('P75', 'v2b_dc/min', 'min', 'A', 'evet'), ('P75', 'v2b_dc/ort', 'ort', 'A', 'evet'),
        ('P75', 'v2b_dc/mid_sdcD', 'mid_sdcD', 'D', 'hayır'),
        ('V2c', 'v2c_diag/mid_sdcD_assign', 'mid_sdcD_assign', 'D', 'evet'), ('V2c', 'v2c_diag/mid_sdcA_default', 'mid_sdcA_default', 'A', 'hayır')]
csvrows = [['küme', 'koşu', 'SDC', 'çerçeve_tipi_atanmış', 'oturum', 'maks_ETABS_DC', 'CD1_ihlal', 'CD2_min', 'CD2_düşük_satır', 'CD2_durum', 'CD2b_satır', 'CD2b_min', 'CD2b_durum', 'CD3_fark_%', 'CD3_durum']]
d2x2 = {}
for name, rel, tag, sdc, asg in runs:
    dd = os.path.join(root, rel)
    for sess in ('G', 'W'):
        cols = rd(os.path.join(dd, 'dc_columns_%s_%s.csv' % (tag, sess)))
        if cols is None: continue
        for r in cols: r['e'] = float(r['etabs_dcr']); r['p'] = float(r['prog_dcr'])
        emax = max(r['e'] for r in cols); pmax = max(r['p'] for r in cols)
        cd1 = sum(1 for r in cols if r['e'] > 1.0 + 1e-9 and r['p'] <= 1.0)
        sel = [r for r in cols if r['e'] > 0.02]
        rats = sorted(r['p'] / r['e'] for r in sel)
        mn = rats[0]; nlow = sum(1 for t in rats if t < 0.95)
        st2 = 'GEÇTİ' if mn >= 0.95 else 'KALDI'
        selb = [r for r in cols if r['e'] >= 0.5 * emax]
        mnb = min(r['p'] / r['e'] for r in selb)
        stb = 'GEÇTİ' if mnb >= 0.95 else 'KALDI'
        gap = 100.0 * (emax - pmax) / emax
        st3 = 'GEÇTİ' if gap <= 5.0 else 'KALDI'
        pc = lambda q: rats[min(len(rats) - 1, int(q * (len(rats) - 1)))]
        w('| %s | %s | %s | %s | %s | %.4f | %d | %.3f (%d) | %s | %d | %.3f | %s | %.2f | %.3f / %.3f / %.3f | %s |' % (name, tag, sdc, asg, sess, emax, cd1, mn, nlow, st2, len(selb), mnb, stb, gap, pc(0.05), pc(0.5), pc(0.95), st3))
        csvrows.append([name, tag, sdc, asg, sess, '%.4f' % emax, cd1, '%.3f' % mn, nlow, st2, len(selb), '%.3f' % mnb, stb, '%.2f' % gap, st3])
        summ.append((name, tag, 'V2c-CD2b', sess, stb, '%.3f (satır %d); CD2 %s %.3f; CD3 %.2f%%' % (mnb, len(selb), st2, mn, gap)))
        d2x2[(tag, sess)] = (emax, mn, nlow, mnb, gap)
w('\n**2x2 özet (mid; ETABS kritik D/C / CD2 min oran / CD2b min oran):**\n')
w('| | çerçeve tipi atanmış (Ds, tip) | ETABS "program determined" |')
w('|---|---|---|')
for sd, rowtags in (('SDC = A', ('mid', 'mid_sdcA_default')), ('SDC = D', ('mid_sdcD_assign', 'mid_sdcD'))):
    cells = []
    for t in rowtags:
        parts = []
        for sess in ('G', 'W'):
            v = d2x2.get((t, sess))
            parts.append('%s: %.4f / %.3f / %.3f' % (sess, v[0], v[1], v[3]) if v else '%s: koşu yok' % sess)
        cells.append('; '.join(parts))
    w('| %s | %s | %s |' % (sd, cells[0], cells[1]))

w('\n## 3. Özet (V2c kapı satırları)\n')
w('| Küme | Tasarım/koşu | Kapı | Oturum | Durum | Ölçülen |')
w('|---|---|---|---|---|---|')
for s in summ: w('| %s | %s | %s | %s | %s | %s |' % s)
with open(os.path.join(v2c, 'V2C_GATES.md'), 'w', encoding='utf-8') as fh: fh.write('\n'.join(L) + '\n')
with open(os.path.join(v2c, 'v2c_gate_summary.csv'), 'w', encoding='utf-8-sig', newline='') as fh:
    cw = csv.writer(fh, delimiter=';'); cw.writerow(['küme', 'tasarım/koşu', 'kapı', 'oturum', 'durum', 'ölçülen'])
    for s in summ: cw.writerow(s)
with open(os.path.join(v2c, 'v2c_cd2_2x2.csv'), 'w', encoding='utf-8-sig', newline='') as fh:
    csv.writer(fh, delimiter=';').writerows(csvrows)
print('written V2C_GATES.md', dict(collections.Counter(s[4] for s in summ)))
