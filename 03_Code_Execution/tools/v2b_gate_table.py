#!/usr/bin/env python
# Ö3 V2b D/C turu kapı tablosu (GATES_FROZEN EK-2 eşikleri; değiştirilmedi). Kullanım: python v2b_gate_table.py <v2b_dc dizini> [tasarımlar...]
# Girdi: <dizin>/<tasarım>/dc_columns_<tag>_<G|W>.csv, dc_beams_*.csv, console_dc_<tasarım>.txt (GATE| satırları). Çıktı: <dizin>/gate_table.md, <dizin>/gate_summary.csv
import csv, sys, os, glob, collections

root = sys.argv[1]
designs = sys.argv[2:] or ['mid', 'big', 'min', 'ort']

def rd(path):
    if not os.path.exists(path): return None
    with open(path, encoding='utf-8-sig') as fh:
        return list(csv.DictReader(fh, delimiter=';'))

def gates_from_console(path):
    out = []
    if not os.path.exists(path): return out
    with open(path, encoding='utf-8-sig', errors='replace') as fh:
        for ln in fh:
            if ln.startswith('GATE|'):
                p = ln.rstrip('\n').split('|')
                out.append(p[1:])
    return out

L = []
w = L.append
summ = []
w('# Ö3 V2b D/C turu: kapı tablosu (EK-2 eşikleri, koşudan önce donduruldu)\n')
w('Etiket: ETABS-EŞLEMELİ (kimlik/uygulama testi; "bağımsız doğrulama" DEĞİL). Eşik değiştirilmedi. Hiçbir sayı makale bulgusu değildir.\n')
for d in designs:
    dd = os.path.join(root, d)
    w('\n## Tasarım %s\n' % d)
    w('| Kapı | Oturum | Ölçüt | Ölçülen | Eşik | Durum |')
    w('|---|---|---|---|---|---|')
    for g in gates_from_console((glob.glob(os.path.join(dd, 'console_dc_*.txt')) or [''])[0]):
        if len(g) >= 7:
            w('| %s | %s | %s | %s | %s | %s |' % (g[0], g[1], g[2], g[3], g[4], g[5]))
            summ.append((d, g[0], g[1], g[5], g[3]))
    colsAll = {}
    for sess in ('G', 'W'):
        cols = rd(os.path.join(dd, 'dc_columns_%s_%s.csv' % (d, sess)))
        if cols is None: continue
        for r in cols:
            r['e'] = float(r['etabs_dcr']); r['p'] = float(r['prog_dcr'])
        colsAll[sess] = cols
        # CD1
        bad = [r for r in cols if r['e'] > 1.0 + 1e-9 and r['p'] <= 1.0]
        w('| V2b-CD1 | %s | ETABS D/C > 1 olup program ≤ 1 (kolon x kombinasyon; %d satır) | %d | = 0 | %s |' % (sess, len(cols), len(bad), 'GEÇTİ' if not bad else 'KALDI'))
        summ.append((d, 'V2b-CD1', sess, 'GEÇTİ' if not bad else 'KALDI', str(len(bad))))
        # CD2
        sel = [r for r in cols if r['e'] > 0.02]
        if sel:
            ratios = [(r['p'] / r['e'], r) for r in sel]
            mn = min(ratios, key=lambda t: t[0]); mx = max(ratios, key=lambda t: t[0])
            nlow = sum(1 for t in ratios if t[0] < 0.95)
            st = 'GEÇTİ' if mn[0] >= 0.95 else 'KALDI'
            w('| V2b-CD2 | %s | program/ETABS D/C (ETABS D/C > 0,02; %d satır) | min %.3f (%s %s), max %.3f (%s %s); < 0,95 olan %d satır | min ≥ 0,95; max BİLGİ | %s |' % (sess, len(sel), mn[0], mn[1]['combo'], mn[1]['element'], mx[0], mx[1]['combo'], mx[1]['element'], nlow, st))
            summ.append((d, 'V2b-CD2', sess, st, '%.3f' % mn[0]))
        else:
            w('| V2b-CD2 | %s | ETABS D/C > 0,02 satırı yok (maks ETABS D/C %.4f) | ÖLÇÜLEMEDİ (satır yok) | min ≥ 0,95 | ÖLÇÜLEMEDİ |' % (sess, max(r['e'] for r in cols)))
            summ.append((d, 'V2b-CD2', sess, 'ÖLÇÜLEMEDİ', ''))
        # CD3
        e = max(r['e'] for r in cols); p = max(r['p'] for r in cols)
        gap = 100.0 * (e - p) / e if e > 0 else 0.0
        st = 'GEÇTİ' if gap <= 5.0 else 'KALDI'
        w('| V2b-CD3 | %s | kritik D/C: ETABS %.4f, program %.4f | (ETABS−program)/ETABS = %.2f %% | ≤ %%5 | %s |' % (sess, e, p, gap, st))
        summ.append((d, 'V2b-CD3', sess, st, '%.2f' % gap))
    # kirişler
    begin = {}
    for sess in ('G', 'W'):
        bm = rd(os.path.join(dd, 'dc_beams_%s_%s.csv' % (d, sess)))
        if bm is None: continue
        for r in bm:
            for k in ('etabs_top_req', 'etabs_bot_req', 'etabs_av_s', 'prov_top', 'prov_bot', 'prog_top_nt', 'prog_bot_nt', 'prog_top_nt0', 'prog_bot_nt0', 'prog_av_s_etabsform', 'nt_max_N', 'vu_max_N', 'vc_N', 'prov_av_s'):
                r[k] = float(r[k])
        begin[sess] = bm
        env = collections.defaultdict(lambda: collections.defaultdict(float))
        for r in bm:
            e = env[r['element']]
            for k in ('etabs_top_req', 'etabs_bot_req', 'etabs_av_s', 'prog_top_nt', 'prog_bot_nt', 'prog_top_nt0', 'prog_bot_nt0', 'prog_av_s_etabsform', 'nt_max_N'):
                e[k] = max(e[k], r[k])
            e['prov_top'] = r['prov_top']; e['prov_bot'] = r['prov_bot']; e['prov_av_s'] = r['prov_av_s']; e['group'] = r['group']
        # B1
        rat = []; rat0 = []
        for el, e in env.items():
            if e['etabs_top_req'] > 50.0:
                rat.append((e['prog_top_nt'] / e['etabs_top_req'], el, 'üst')); rat0.append(e['prog_top_nt0'] / e['etabs_top_req'])
            if e['etabs_bot_req'] > 50.0:
                rat.append((e['prog_bot_nt'] / e['etabs_bot_req'], el, 'alt')); rat0.append(e['prog_bot_nt0'] / e['etabs_bot_req'])
        if rat:
            mn = min(rat, key=lambda t: t[0]); mx = max(rat, key=lambda t: t[0])
            st = 'GEÇTİ' if mn[0] >= 0.98 and mx[0] <= 1.10 else 'KALDI'
            w('| V2b-B1 | %s | gerekli As program/ETABS (zarf; ETABS As > 50 mm²; %d yüz) | min %.3f (%s %s), max %.3f (%s %s); nt = 0 programı: min %.3f max %.3f | 0,98–1,10 | %s |' % (sess, len(rat), mn[0], mn[1], mn[2], mx[0], mx[1], mx[2], min(rat0), max(rat0), st))
            summ.append((d, 'V2b-B1', sess, st, '%.3f-%.3f' % (mn[0], mx[0])))
        else:
            w('| V2b-B1 | %s | ETABS gerekli As > 50 mm² olan yüz yok | ÖLÇÜLEMEDİ | 0,98–1,10 | ÖLÇÜLEMEDİ |' % sess)
            summ.append((d, 'V2b-B1', sess, 'ÖLÇÜLEMEDİ', ''))
        # B2 (yalnız G oturumu)
        if sess == 'G':
            ra = [(e['prog_av_s_etabsform'] / e['etabs_av_s'], el) for el, e in env.items() if e['etabs_av_s'] > 1e-9]
            if ra:
                mn = min(ra, key=lambda t: t[0]); mx = max(ra, key=lambda t: t[0])
                st = 'GEÇTİ' if mn[0] >= 0.98 and mx[0] <= 1.02 else 'KALDI'
                w('| V2b-B2 | G | gravite Av/s ETABS-formu program/ETABS (zarf; %d kiriş) | min %.3f (%s), max %.3f (%s) | 0,98–1,02 | %s |' % (len(ra), mn[0], mn[1], mx[0], mx[1], st))
                summ.append((d, 'V2b-B2', 'G', st, '%.3f-%.3f' % (mn[0], mx[0])))
    # B1b, B2b: iki oturumun ETABS zarfı
    if begin:
        envAll = collections.defaultdict(lambda: collections.defaultdict(float))
        for sess, bm in begin.items():
            for r in bm:
                e = envAll[r['element']]
                for k in ('etabs_top_req', 'etabs_bot_req', 'etabs_av_s'):
                    e[k] = max(e[k], r[k])
                e['prov_top'] = r['prov_top']; e['prov_bot'] = r['prov_bot']; e['prov_av_s'] = r['prov_av_s']
        b1 = []
        for el, e in envAll.items():
            if e['prov_top'] > 0: b1.append((e['etabs_top_req'] / e['prov_top'], el, 'üst'))
            if e['prov_bot'] > 0: b1.append((e['etabs_bot_req'] / e['prov_bot'], el, 'alt'))
        mx = max(b1, key=lambda t: t[0])
        st = 'GEÇTİ' if mx[0] <= 1.0 + 1e-9 else 'KALDI'
        nover = sum(1 for t in b1 if t[0] > 1.0 + 1e-9)
        w('| V2b-B1b | G+W | ETABS gerekli As / programın sağladığı As (iki oturum zarfı; %d yüz) | max %.4f (%s %s); > 1 olan %d yüz | ≤ 1 (tautoloji uyarısı) | %s |' % (len(b1), mx[0], mx[1], mx[2], nover, st))
        summ.append((d, 'V2b-B1b', 'G+W', st, '%.4f' % mx[0]))
        b2 = [(e['etabs_av_s'] / e['prov_av_s'], el) for el, e in envAll.items() if e['prov_av_s'] > 0]
        mx = max(b2, key=lambda t: t[0])
        st = 'GEÇTİ' if mx[0] <= 1.0 + 1e-9 else 'KALDI'
        w('| V2b-B2b | G+W | ETABS ham Av/s / programın sağladığı Av/s (iki oturum zarfı; %d kiriş) | max %.4f (%s) | ≤ 1 (istasyon ayrılamaz: BİLGİ) | %s |' % (len(b2), mx[0], mx[1], st))
        summ.append((d, 'V2b-B2b', 'G+W', st, '%.4f' % mx[0]))

# V2b-DS bölümü: GATE satırındaki "|fark|" metni '|' ayraçlı bölmeyi bozduğundan regex ile okunur; hücrelerde '|' yazılmaz.
import re
w('\n## V2b-DS (δs eşlemesi; EK-2 eşiği: mutlak fark ≤ 0,02; ds_<tasarım>/console_ds_<tasarım>.txt)\n')
w('| Tasarım | Kapı | Oturum | Ölçülen: maks mutlak fark (ETABS büyütme − 1/(1−Q)) | Eşik | Durum | Programın kullandığı δs (BİLGİ: sınıf) |')
w('|---|---|---|---|---|---|---|')
for d in designs:
    fp = os.path.join(root, 'ds_' + d, 'console_ds_%s.txt' % d)
    if not os.path.exists(fp): continue
    Ls = open(fp, encoding='utf-8-sig').read().splitlines()
    g = [l for l in Ls if l.startswith('GATE|V2b-DS')]
    if not g: continue
    m = re.search(r'maks \|fark\| ([0-9.]+) \(([^)]*)\)', g[0])
    st = 'GEÇTİ' if 'GEÇTİ' in g[0] else 'KALDI'
    info = '; '.join('%s: %s' % (l.split(':')[0][3:], l.split('programın kullandığı δs ')[1].split(';')[0]) for l in Ls if l.startswith('DS kat'))
    w('| %s | V2b-DS | W | %s (%s) | ≤ 0,02 | %s | %s |' % (d, m.group(1), m.group(2), st, info))
    summ.append((d, 'V2b-DS', 'W', st, m.group(1)))
w('\n## Özet (kapı x tasarım)\n')
w('| Tasarım | Kapı | Oturum | Durum | Ölçülen |')
w('|---|---|---|---|---|')
for s in summ:
    w('| %s | %s | %s | %s | %s |' % s)
with open(os.path.join(root, 'gate_table.md'), 'w', encoding='utf-8') as fh:
    fh.write('\n'.join(L) + '\n')
with open(os.path.join(root, 'gate_summary.csv'), 'w', encoding='utf-8-sig', newline='') as fh:
    cw = csv.writer(fh, delimiter=';')
    cw.writerow(['tasarım', 'kapı', 'oturum', 'durum', 'ölçülen'])
    for s in summ: cw.writerow(s)
cnt = collections.Counter(s[3] for s in summ)
print('yazıldı', os.path.join(root, 'gate_table.md'), dict(cnt))
