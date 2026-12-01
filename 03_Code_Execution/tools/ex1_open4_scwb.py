# Ö1 open4 SCWB analizi (ETABS-siz; mevcut günlükler + program-tarafı dökümü). Eşik/program/DLL değişmez.
# Kullanım (proje kökünden): python -I -X utf8 03_Code_Execution/tools/ex1_open4_scwb.py
import re, csv, os
R = '04_Results/ex1_v3'
OUT = R + '/open4'
designs = []
for c in ('P', 'F1', 'P2', 'Z1', 'L0', 'F2', 'ABC', 'BTO1D'):
    designs.append((f'O1-{c}', 'kayıtlı8', f'{R}/O1-{c}/A/console_all.txt'))
designs.append(('O1-ACT1', 'kayıtlı+', f'{R}/pcr28/etabs_O1ACT1/A/console_all.txt'))
for i in range(1, 13):
    designs.append((f'R{i:02d}', 'R10', f'{R}/R10/R{i:02d}/A/console_all.txt'))
for i in range(1, 8):
    designs.append((f'SC{i}', 'zorlama7', f'{R}/stress_columns/SC{i}/A/console_all.txt'))
jre = re.compile(r'^JOINT (\S+) joint shear ratio ETABS (\S+) program (\S+) \| sum Mnc/sum Mnb ETABS (\S+) / (\S+) program x (\S+) y (\S+)')
tab = []
for lab, grp, path in designs:
    if not os.path.exists(path):
        tab.append((lab, grp, None)); continue
    J = []
    for l in open(path, encoding='utf-8'):
        m = jre.match(l)
        if m:
            J.append((m.group(1), float(m.group(4)), float(m.group(5)), float(m.group(6)), float(m.group(7))))
    if len(J) != 48:
        tab.append((lab, grp, 'n=%d' % len(J))); continue
    emin, ej = min((min(a, b), j) for j, a, b, x, y in J)
    pmin = min(min(x, y) for _, _, _, x, y in J)
    diffs = [x / a - 1 for _, a, b, x, y in J] + [y / b - 1 for _, a, b, x, y in J]
    tab.append((lab, grp, dict(emin=emin, ej=ej, pmin=pmin, dmin=min(diffs), dmax=max(diffs),
                               nlt12=sum(1 for _, a, b, _, _ in J if min(a, b) < 1.2),
                               nlt125=sum(1 for _, a, b, _, _ in J if min(a, b) < 1.25))))
L = ['# SCWB: ETABS mutlak ΣMnc/ΣMnb tablosu (ETABS-DOĞRUDAN; JOINT satırları, 48 birleşim × 2 doğrultu, günlük `console_all.txt`)', '',
     'Kapı eşiği DONUK: program/ETABS − 1 ≤ +%2 (EX1_V3_PLAN §3). Tablo yeni ölçüm değildir; mevcut günlüklerin yeniden okunmasıdır. x/y eşlemesi "ETABS ilk = program x" varsayımıdır (k1_followup §1; sayısal tutarlılıkla desteklenir, GetLocalAxes ile doğrulanmadı).',
     'Yönetmelik eşiği: ΣMnc/ΣMnb ≥ 1,2 (ACI 318M-14 18.7.3.2). "ETABS<1,20" = ETABS mutlak oranı eşiğin altında olan birleşim sayısı (her birleşim için min(ETABS ilk, ETABS ikinci)).', '',
     '| tasarım | küme | ETABS min oran | ETABS min birleşimi | program min oran | program/ETABS−1 min…maks | ETABS<1,20 birleşim | ETABS<1,25 birleşim |', '|---|---|---|---|---|---|---|---|']
for lab, grp, d in tab:
    if d is None:
        L.append(f'| {lab} | {grp} | günlük YOK | | | | | |'); continue
    if isinstance(d, str):
        L.append(f'| {lab} | {grp} | JOINT satırı {d} (okunamadı) | | | | | |'); continue
    L.append(f"| {lab} | {grp} | {d['emin']:.3f} | {d['ej']} | {d['pmin']:.3f} | {d['dmin']*100:+.2f}%…{d['dmax']*100:+.2f}% | {d['nlt12']} | {d['nlt125']} |")
ok = [d for _, g, d in tab if isinstance(d, dict)]
L += ['', f"Özet: okunan {len(ok)} tasarım; ETABS min oran en küçük {min(d['emin'] for d in ok):.3f}; ETABS < 1,20 birleşimi olan tasarım sayısı {sum(1 for d in ok if d['nlt12'] > 0)}; program/ETABS−1 genel aralık {min(d['dmin'] for d in ok)*100:+.2f}% … {max(d['dmax'] for d in ok)*100:+.2f}% (F1/F2 lifli: program lif katkısını sayar, ETABS saymaz; işaret ters olabilir).", '']
pool = []
for r in csv.reader(open(R + '/margins/all_T0_margins.csv', encoding='utf-8')):
    m = {k: float(v) for k, v in (x.split('=') for x in r[5:12])}
    pool.append(dict(id=r[0], fib=int(r[1]), cost=float(r[2]), src=r[3], **m))
def cnt(f):
    return sum(1 for p in pool if f(p))
L += ['## Havuz (kayıtlı 863 T = 0 tasarım; `margins/all_T0_margins.csv`, program SCWB marjı = 1 − 1,2/oran): HESAP', '', '| program SCWB marjı eşiği | tasarım sayısı |', '|---|---|']
for th in (0.0125, 0.02, 0.025, 0.0321, 0.03846, 0.05):
    L.append(f'| < {th} | {cnt(lambda p: p["SCWB"] < th)} |')
keys = ('PM', 'SCWB', 'JS', 'DR', 'Q', 'BSH', 'CSH')
tight = {k: cnt(lambda p, k=k: p[k] == min(p[q] for q in keys)) for k in keys}
L += ['', f"En küçük marj SCWB olan tasarım sayısı: **{tight['SCWB']}** (diğerleri: " + ', '.join(f'{k} {v}' for k, v in tight.items() if k != 'SCWB') +
      f"; toplam {sum(tight.values())}). 'Aktif kısıt 79' kaynağı: `jt_offline/JT_offline_report.md` madde 4 (\"en dar marj Q (784 tasarım) ve SCWB (79 tasarım)\"): 7 marjın (PM, SCWB, JS, DR, Q, BSH, CSH) en küçüğü SCWB olan tasarım sayısıdır; bir \"aktif\" EŞİK tanımı değildir (marj < 0,05 olan 447 tasarım ayrı bir sayıdır).", '']
L += ['## ×1,04 çevrimdışı duyarlılık (eşik 1,20 → 1,248; program ve eşik dosyaları değişmez): HESAP', '',
      'Kural: program oranı ≥ 1,248 ⇔ SCWB marjı ≥ 1 − 1,2/1,248 = 0,03846. Kayıtlı havuz yeniden ARANMADI; "en ucuz kalan" yalnız bu havuzdaki alt kümedir, yeniden aramanın sonucu bilinmez ("tolerans maliyeti %X" cümlesi YASAK).', '',
      '| kriter | lif bayrağı | n | en ucuz (tüm havuz) TL | marj | kalan n | en ucuz kalan TL | fark % | kalanın marjı |', '|---|---|---|---|---|---|---|---|---|']
for fl in (0, 1):
    S = [p for p in pool if p['fib'] == fl]
    c0 = min(S, key=lambda p: p['cost'])
    for nm, th in (('×1,04 (marj ≥ 0,03846)', 0.03846), ('program/ETABS maks +%3,32 kapsaması (marj ≥ 0,0321)', 0.0321)):
        Rr = [p for p in S if p['SCWB'] >= th]
        if Rr:
            c = min(Rr, key=lambda p: p['cost'])
            L.append(f"| {nm} | {fl} | {len(S)} | {c0['cost']:.2f} | {c0['SCWB']:.4f} | {len(Rr)} | {c['cost']:.2f} | {(c['cost']/c0['cost']-1)*100:+.2f} | {c['SCWB']:.4f} |")
        else:
            L.append(f"| {nm} | {fl} | {len(S)} | {c0['cost']:.2f} | {c0['SCWB']:.4f} | 0 | YOK | | |")
L += ['', 'Not: lif bayrağı 1 = lifli senaryo (`all_T0_margins.csv` 2. sütun); lifli kümede lif miktarı çoğu tasarımda 0 olabilir (phase3_stats): "lifli pahalı/ekonomik" yorumu YASAK. Elenen en ucuz tasarım yerine gelen tasarım için ETABS koşusu YAPILMADI.', '']
open(OUT + '/scwb_abs_table.md', 'w', encoding='utf-8').write('\n'.join(L) + '\n')
print('\n'.join(L))

rows = list(csv.DictReader(open(OUT + '/scwb/O1-P_scwb_pu.csv', encoding='utf-8').read().split(chr(10))[1:], delimiter=';'))
sep = list(csv.DictReader(open(R + '/followup_etabs/SCWB_separation.csv', encoding='utf-8-sig')))
cs = list(csv.DictReader(open(R + '/followup_etabs/scwb_comp_steel_rows.csv', encoding='utf-8-sig')))
seen = {}
out = []
for r, c in zip(sep, cs):
    jn = r['joint']
    d = c['dir']
    assert c['joint'] == jn and abs(float(c['csv_ELLE']) - float(r['ELLE_Mb_base'])) < 1e-9
    cols = [q for q in rows if q['joint'] == f'{jn}{d}']
    bc = float(r['etabsBC_base']); mb = float(r['ELLE_Mb_base']); comp = float(c['comp_over_single_B1'])
    progMc = float(cols[0]['ProgSumMrCol_kNm'])
    assert abs(progMc - float(r['PROGRAM_Mc'])) < 0.1, (jn, d, progMc, r['PROGRAM_Mc'])
    mcA = bc * mb; mcB = bc * mb * comp
    slope = sum(float(q['Slope_kNm_per_kN']) for q in cols)
    out.append(dict(joint=jn, dir=d, story=jn[3], ncol=len(cols), progMc=progMc, mcA=mcA, mcB=mcB, ratioA=mcA / progMc, ratioB=mcB / progMc, slope=slope,
                    dPA_kN=(mcA - progMc) / slope, dPB_kN=(mcB - progMc) / slope,
                    ndMin=','.join(f"{float(q['NdMin_kN']):.0f}" for q in cols), ndMax=','.join(f"{float(q['NdMax_kN']):.0f}" for q in cols), group=','.join(q['group'] for q in cols)))
with open(OUT + '/scwb/O1-P_pu_inference.csv', 'w', newline='', encoding='utf-8') as f:
    w = csv.DictWriter(f, fieldnames=list(out[0].keys())); w.writeheader(); w.writerows(out)
def tri(v, f='.3f'):
    v = sorted(v)
    return f'{v[0]:{f}} / {v[len(v)//2]:{f}} / {v[-1]:{f}}'
P = ['# SCWB Pu/PMM teşhisi (O1-P; PROGRAM-tarafı döküm + ima edilen ETABS ΣMnc; ETABS bu turda AÇILMADI)', '',
     'Yöntem: (1) `Ex1ScwbPu` (donmuş FemRcModel c1a95951…, FemCore 8da9dfd2…, RcCore 14f84b75…; maliyet 1 386 277,2947439728 TL = kayıtlı; yeni araç, programa dokunmaz) her birleşim için programın kullandığı eksenel aralığı (min/maks Nd, deprem birleşimleri), uçlardaki Mr ve Mr(P) eğimini yazar. (2) ima edilen ETABS ΣMnc = ETABS oranı × ΣMnb; ΣMnb bilinmediğinden iki varsayım: A = programın tek-donatılı elle ΣMnb (SCWB_separation), B1 = basınç donatılı (scwb_comp_steel_check). (3) Programın Mr(P) eğimiyle doğrusal ters çözüm: ima edilen ΣMnc\'yi veren ortak ΔP (kN) = (ΣMc,ima − ΣMc,program)/Σeğim. ÇIKARIMdır (ETABS Pu ve Mn okunmadı); ΔP < 0, "ETABS daha düşük eksenel yükte Mn okuyor gibi" demektir ve Pu seçimi ile PMM ayrıklaştırmasını AYIRMAZ.', '',
     '| kat | satır (birleşim×yön) | kolon/birleşim | ima ΣMc/program ΣMc, A (min / med / maks) | B1 (min / med / maks) | ΔP A (kN) | ΔP B1 (kN) |', '|---|---|---|---|---|---|---|']
for k in sorted({o['story'] for o in out}):
    S = [o for o in out if o['story'] == k]
    P.append(f"| {k} | {len(S)} | {S[0]['ncol']} | {tri([o['ratioA'] for o in S])} | {tri([o['ratioB'] for o in S])} | {tri([o['dPA_kN'] for o in S], '.1f')} | {tri([o['dPB_kN'] for o in S], '.1f')} |")
roof = [o for o in out if o['story'] == '4']
P += ['', 'Çatı (kat 4; tek kolon) en düşük 12 satır (ima/program A):', '', '| birleşim | yön | grup | program Mc kNm | ima Mc A | ima Mc B1 | ΔP A kN | ΔP B1 kN | programın Nd min / maks (kN) |', '|---|---|---|---|---|---|---|---|---|']
for o in sorted(roof, key=lambda o: o['ratioA'])[:12]:
    P.append(f"| {o['joint']} | {o['dir']} | {o['group']} | {o['progMc']:.1f} | {o['mcA']:.1f} | {o['mcB']:.1f} | {o['dPA_kN']:+.1f} | {o['dPB_kN']:+.1f} | {o['ndMin']} / {o['ndMax']} |")
ev = [o for o in out if o['story'] != '4']
P += ['', f"Kat 1–3: ima/program A {tri([o['ratioA'] for o in ev])}; B1 {tri([o['ratioB'] for o in ev])}; ΔP A {tri([o['dPA_kN'] for o in ev], '.1f')} kN.", '',
      'OKUMA (yalnız ÇIKARIM): ΔP programın kendi Nd aralığı ve ΣMnb varsayımıyla birlikte okunur; A ve B1 arasındaki fark, ETABS ΣMnb\'sinin bilinmemesinin belirsizliğidir. ΔP tek bir mekanizmayı (Pu seçimi / PMM ayrıklaştırma / φ / poligon yaklaşımı) sınamaz.']
open(OUT + '/scwb/O1-P_pu_diagnosis.md', 'w', encoding='utf-8').write('\n'.join(P) + '\n')
print('\n'.join(P))
