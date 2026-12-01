#!/usr/bin/env python
# Ö3 V2-a FE4/FE4st marj tanısı (2026-11-22, hakem turu): fe4diag_raw_*.csv -> mutlak/bağıl fark tabloları.
# Kullanım: python ex3_fe4_diag.py <posthoc dizini> <çıktı .md>
import csv, sys, os, glob, collections

root, out = sys.argv[1], sys.argv[2]
rows = []
for f in sorted(glob.glob(os.path.join(root, 'fe4diag_*', 'fe4diag_raw_*.csv'))):
    with open(f, encoding='utf-8-sig') as fh:
        for r in csv.DictReader(fh, delimiter=';'):
            r['ETABS'] = float(r['ETABS']); r['FEM'] = float(r['FEM']); r['diff'] = float(r['diff'])
            r['pos_m'] = float(r['pos_m']); r['length_m'] = float(r['length_m'])
            rows.append(r)

def kind(p):
    if p.startswith('QP'): return 'QP (panel canlı, yayılı değişken)'
    if p in ('G1', 'G2'): return 'G1/G2 (panel sabit, yayılı değişken)'
    if p == 'SW': return 'SW (öz ağırlık, düzgün)'
    if p in ('WX', 'WY'): return 'WX/WY (düğüm yükü)'
    return 'HX/HY (düğüm yükü)'

# desen başına referans: aynı tasarım, model, desen ve aynı tür (kuvvet P,V2,V3 / moment T,M2,M3) en büyük |FEM| (V2a normalizasyonu)
ref = collections.defaultdict(float)
for r in rows:
    t = 'F' if r['comp'] in ('P', 'V2', 'V3') else 'M'
    k = (r['design'], r['model'], r['pattern'], t)
    ref[k] = max(ref[k], abs(r['FEM']))
for r in rows:
    t = 'F' if r['comp'] in ('P', 'V2', 'V3') else 'M'
    rf = ref[(r['design'], r['model'], r['pattern'], t)]
    r['rel'] = 100.0 * abs(r['diff']) / rf if rf >= 0.01 else 0.0

L = []
w = L.append
w('# Ö3 V2-a FE4/FE4st marj tanısı (post-hoc, 2026-11-22)\n')
w('Veri: `fe4diag_raw_<tasarım>_<G|W>.csv` (ETABS ham ve FEM istasyon kuvvetleri; 4 tasarım x 2 model x 42 eleman x 15 desen x istasyon x 6 bileşen; toplam %d satır). Bağıl fark = |fark| / (aynı tasarım, model, desen ve aynı tür en büyük |FEM|) [V2a normalizasyonu; ref < 0,01 ise 0]. Hiçbir sayı makale bulgusu değildir.\n' % len(rows))

def agg(keyf, rows_, title, order=None):
    d = collections.defaultdict(lambda: [0.0, 0.0, 0, 0.0])
    for r in rows_:
        k = keyf(r)
        a = d[k]
        a[0] = max(a[0], abs(r['diff'])); a[1] = max(a[1], r['rel']); a[2] += 1; a[3] += abs(r['diff'])
    w('\n### ' + title + '\n')
    w('| Grup | maks mutlak fark | maks bağıl % | ortalama mutlak fark | n |')
    w('|---|---|---|---|---|')
    for k in (order or sorted(d)):
        if k in d:
            a = d[k]
            w('| %s | %.3e | %.5f | %.3e | %d |' % (k, a[0], a[1], a[3] / a[2], a[2]))

agg(lambda r: r['model'] + ' | ' + kind(r['pattern']), rows, '1. Model x desen türü (kuvvet+moment, tüm istasyonlar)')
agg(lambda r: r['model'] + ' | ' + r['comp'], rows, '2. Model x bileşen (tüm desenler)')
qp = [r for r in rows if r['pattern'].startswith('QP')]
agg(lambda r: r['model'] + ' | ' + r['etype'] + ' | ' + r['comp'], qp, '3. QP desenleri: model x eleman türü x bileşen')
agg(lambda r: r['model'] + ' | ' + r['etype'] + ' | yük şekli = ' + r['load_shape'], rows, '4. Eleman türü x yük şekli (o desende elemanın kendi yükü: yok / düzgün / değişken / düğüm)')
agg(lambda r: r['model'] + ' | ' + r['group'], qp, '5. QP desenleri: model x grup')
agg(lambda r: r['design'] + ' | ' + r['model'], qp, '6. QP desenleri: tasarım x model (kare/dikdörtgen kolon, kiriş boyutu etkisi)')
agg(lambda r: r['model'] + ' | pozisyon ' + ('uç' if r['pos_m'] in (0.0,) or abs(r['pos_m'] - r['length_m']) < 1e-6 else 'ara'), qp, '7. QP desenleri: uç / ara istasyon')

# en büyük 12 satır (mutlak), QP
top = sorted(rows, key=lambda r: -abs(r['diff']))[:12]
w('\n### 8. En büyük 12 mutlak fark (tüm desenler)\n')
w('| tasarım | model | desen | eleman | tür | yük şekli | istasyon (m) | bileşen | ETABS | FEM | fark |')
w('|---|---|---|---|---|---|---|---|---|---|---|')
for r in top:
    w('| %s | %s | %s | %s | %s | %s | %.3f | %s | %.5f | %.5f | %.3e |' % (r['design'], r['model'], r['pattern'], r['element'], r['etype'], r['load_shape'], r['pos_m'], r['comp'], r['ETABS'], r['FEM'], r['diff']))

# desen içi tek-desen tablosu: aynı yükün bir QP için hangi elemanlarda fark
one = [r for r in rows if r['pattern'] == 'QP0_2' and r['design'] == 'mid']
d = collections.defaultdict(float)
for r in one: d[(r['model'], r['element'], r['load_shape'])] = max(d[(r['model'], r['element'], r['load_shape'])], abs(r['diff']))
w('\n### 9. mid, QP0_2: eleman başına maks mutlak fark (üst 14; W)\n')
w('| eleman | yük şekli | maks mutlak fark |')
w('|---|---|---|')
for k, v in sorted([(k, v) for k, v in d.items() if k[0] == 'W'], key=lambda kv: -kv[1])[:14]:
    w('| %s | %s | %.3e |' % (k[1], k[2], v))

# G/W oranı
wg = collections.defaultdict(lambda: [0.0, 0.0])
for r in qp:
    wg[r['model']][0] = max(wg[r['model']][0], abs(r['diff']))
w('\n### 10. G / W\n')
w('QP desenlerinde maks mutlak fark: G %.3e, W %.3e (oran W/G = %.2f).\n' % (wg['G'][0], wg['W'][0], wg['W'][0] / max(wg['G'][0], 1e-30)))

# yükü olmayan elemanlarda fark (yayılımı)
noload = [r for r in qp if r['load_shape'] == 'yok']
loaded = [r for r in qp if r['load_shape'] != 'yok']
w('QP desenlerinde elemanın KENDİ yükü olmayan (kolon ve yüksüz kirişler) satırlarda maks mutlak fark %.3e; yüklü (değişken) kirişlerde %.3e.\n' % (max(abs(r['diff']) for r in noload), max(abs(r['diff']) for r in loaded)))
sw = [r for r in rows if r['pattern'] == 'SW']
w('SW (düzgün) deseninde maks mutlak fark: %.3e; WX/WY/HX/HY (düğüm yükü) maks mutlak fark: %.3e.\n' % (max(abs(r['diff']) for r in sw), max(abs(r['diff']) for r in rows if r['pattern'] in ('WX', 'WY', 'HX', 'HY'))))

# işaret tutarlılığı: M3 fark işareti (ETABS-FEM) kiriş uçlarında
sg = collections.defaultdict(lambda: [0, 0])
for r in qp:
    if r['comp'] == 'M3' and r['etype'] == 'kiriş' and abs(r['diff']) > 1e-4:
        sg[r['model']][0 if r['diff'] > 0 else 1] += 1
w('Kiriş M3 farkı > 1e-4 olan QP satırlarında işaret: ' + '; '.join('%s: + %d, − %d' % (k, v[0], v[1]) for k, v in sg.items()) + '\n')

with open(out, 'w', encoding='utf-8') as fh:
    fh.write('\n'.join(L) + '\n')
print('yazıldı', out, len(rows))
