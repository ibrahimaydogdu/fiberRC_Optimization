#!/usr/bin/env python
# *** v2 (T5-c, 2026-12-02; IA onayi: N2 tasarimlari icin V5-KESME B/P00 icin VU okuyucusu; DONDURMADAN ONCE) ***
#   Bu dosya v5_gate_table.py (SHA-256 e7ff2e71...c378, bayt-bayt DEGISMEDI) KOPYASIDIR. TEK degisiklik: 'T5-c' ile isaretli blok (N2 VU okuyucusu) + bu baslik. Esikler (THR) ve diger kod AYNI.
#   Ek girdi (yalniz N2 icin; dosya yoksa betik eski betikle AYNI cikti verir): <ROOT>/v2e/beamvu/beamvu_<tasarim>.csv (FEM-only; Ex3ColNoExT3 --campaign; sutunlar: design;combo;element;group;b_mm;h_mm;fc_MPa;vu_end_N;nt_max_N).
#   Formul (Ex3PlanN2/Features.vb AvsEtabs ile ayni; GATES_V5_READY §2): d=h-60; Vc=0,1661*min(sqrt(fc);8,3)*b*d*max(0;1-Nt/(3,5 b h)); phi=0,75; fyt=413,685; Av,min=max(0,062 sqrt(fc);0,35)*b/420;
#     Vu<=0,5 phi Vc ise 0, aksi halde max((Vu/phi-Vc)/(fyt d); Av,min). Kombinasyon bazinda hesaplanir, eleman zarfi (max) ETABS 'etabs_av_s' zarfiyla (G oturumu) kiyaslanir.
#   v2 (T5-b3, 2026-12-02; IA karar 4): YALNIZ N2-* tasarimlari icin eksik girdi (dc_beams/dc_columns G ve W, combo_map, colnoex, beamvu) STDERR'e 'UYARI-GIRDI-EKSIK' yazar; hucre yine uretilmez, cokme yok, cikti dosyalari (md/csv) degismez. Onceki v2 (5cddd468...1d63) SUPERSEDED.
#   Karar kapisi: oran [KESME_B_LO; KESME_B_HI] (eski esik); dolu eleman < KESME_MIN_DOLU_ELEMAN ise BOS-GECIS. ETABS Vu'su OKUNMAZ: Vu uc, FEM istasyon kuvvetidir (V2E §3/V2F: ETABS uc V2 ile birebir; N2'de DOGRULANMADI, oran bunu dolayli sinar).
# Ö3 V3a: v5_gate_table.py (GATES_V5 TASLAK ile birlikte; 2026-11-23; DURUM: TASLAK, DONDURULMADI).
# Etiket: İÇ+DIŞ HAKEM, otomatik mod; IA'ya raporlanır, geri alınabilir. Önceki betikler (v2b/v4_gate_table.py) DEĞİŞMEDİ; bu betik yeni, salt-ekleme.
# Kullanım: python v5_gate_table.py <04_Results/ex3 dizini> <çıktı dizini> [--dry]
#   --dry : V2d/V2e/V2f verisiyle KURU KOŞU (betik hatası için; eşik değişimi YOK; N2 DEĞİL). Girdi:
#     v2d/etabs/<tasarım>_<P00|P75>/dc_{beams,columns}_*_{G,W}.csv  (T1 DLL; kolon prog_dcr = ACI-muafiyetli)
#     v2e/colnoex/colnoex_<tasarım>.csv  (muafiyetsiz program D/C, FEM; bayrak AÇIK karşılığı)
#     v2f/vu/VU_TWO_COLUMNS.md           (n1 E21 Vu(d) ve Vu uç iki sütun)
#     v2d/design_classes.csv, v2d/v2d_gate_summary.csv (yalnız kuru koşu çapraz kontrol)
#
# ---- SABİT EŞİKLER (kuru koşudan ÖNCE yazıldı; betik çalıştırılınca değiştirilmez; değişirse etiket "kalibre" kalır ve GATES_V5 yeniden SHA'lanır) ----
# KÖKEN ETİKETİ: eşiklerin bir kısmı 'n1–n9'dan türetildi, post-hoc kalibre'dir (bağımsız sınama yalnız V3 gerçek optimumlarda); N2 hold-out DEĞİLDİR.
import csv, sys, os, glob, collections, re, math, hashlib

THR = {
    'B1_LO': 0.98, 'B1_HI': 1.10,                 # V4'ten aynen
    'B1B_TOL_ABS': 1.0, 'TOL_REL': 1.0e-4,         # R-TOL (V4'ten aynen)
    'KESME_B_LO': 0.98, 'KESME_B_HI': 1.02,        # B sütunu: hesap yeniden üretimi (V2E: <= 1,3e-5 sapma)
    'KESME_MIN_DOLU_ELEMAN': 6,                    # [n1–n9'dan türetildi, post-hoc kalibre] Av,min üstü dolu eleman sayısı altında kapı 'BOŞ-GEÇİŞ'
    'CD1_DOLU_CRIT': 0.97,                         # [n1–n9'dan türetildi] ETABS kritik D/C >= 0,97 ise CD1 'dolu'
    'CD3_LO': 0.95, 'CD3_HI': 1.10,                # kritik satır program/ETABS iki yönlü band [n1–n9'dan türetildi]
    'CD3_ROW_LO': 0.90,                            # ETABS D/C >= 0,5 x kritik satırlarda program/ETABS alt sınırı [n1–n9'dan türetildi]
    'CD3_ROW_INFO_HI': 1.15,                       # üst taraf BİLGİ sınırı (dış hakem V2f §2(1)); kapı DEĞİL
    'CD2_LO': 0.95,
    'T_BAND': 0.02,
}
SENT = 1.0e8
L_BEAM = {'BG1': 6.0, 'BG2': 5.0}
RHO_STEEL = 7850.0
CAMPAIGN_LABEL = 'A: kampanya konfigürasyonu (NoNonSwayExemption AÇIK, ACI kesme d); B: ETABS-hizalı (bayrak AÇIK; kesme: ETABS sabitleri + Vu uç, post-processing); X: BİLGİ (ACI-muafiyetli tek-FE yeniden değerlendirme)'
# Karar hücreleri: B/P00 = KİMLİK (program ETABS formülünü yeniden üretiyor mu), A/P00 = KULLANIM (kampanya konfigürasyonunun ETABS'e karşı durumu); diğerleri BİLGİ.

if len(sys.argv) < 3:
    print(__doc__); sys.exit(2)
ROOT = sys.argv[1]; OUT = sys.argv[2]; DRY = '--dry' in sys.argv
os.makedirs(OUT, exist_ok=True)
V2D = os.path.join(ROOT, 'v2d'); V2E = os.path.join(ROOT, 'v2e'); V2F = os.path.join(ROOT, 'v2f')


def rd(path):
    if not os.path.exists(path): return None
    with open(path, encoding='utf-8-sig') as fh:
        return list(csv.DictReader(fh, delimiter=';'))


def warn_missing(design, what, path):
    # T5-b3: yalniz stderr; N2-* disinda sessiz (eski girdilerde stderr bos kalir)
    if design.startswith('N2-'):
        sys.stderr.write('UYARI-GIRDI-EKSIK: %s %s eksik: %s (ilgili hucre URETILMEYECEK; koşu TAMAM sayilmaz)\n' % (design, what, path))


def num(rows, keys):
    for r in rows:
        for k in keys:
            if k in r and r[k] != '': r[k] = float(r[k])
    return rows


classes = {}
cf = os.path.join(V2D, 'design_classes.csv')
if os.path.exists(cf):
    for r in rd(cf): classes[r['design']] = r

L = []; w = L.append
rowsout = []    # (design, pat, gate, column, session, status, measured, filled, empty)


def rec(design, pat, gate, col, sess, status, meas, filled=None, empty=None):
    rowsout.append((design, pat, gate, col, sess, status, meas, '' if filled is None else filled, '' if empty is None else empty))
    w('| %s | %s | %s | %s | %s | %s | %s | %s |' % (design, pat, gate, col, sess, meas, status, '%s/%s' % (filled, empty) if filled is not None else ''))


w('# Ö3 V3a: v5_gate_table.py çıktısı (GATES_V5 TASLAK; %s)\n' % ('KURU KOŞU (V2d/V2e/V2f verisi; N2 DEĞİL)' if DRY else 'koşu'))
w('Etiket: İÇ+DIŞ HAKEM, otomatik mod; IA\'ya raporlanır, geri alınabilir. **TASLAK, DONDURULMADI.** Hiçbir sayı makale bulgusu değildir; "doğrulandı" yok. Sütunlar: %s.\n' % CAMPAIGN_LABEL)
w('Eşikler: `THR` sabiti (betik başı), kuru koşudan önce yazıldı; **"n1–n9\'dan türetildi, post-hoc kalibre"** etiketli olanlar bağımsız sınama sayılmaz. Dolu/boş: her kapı satırı "dolu/boş" sayısını yazar; boş geçiş "GEÇTİ" sayılmaz.\n')
w('| Tasarım | PatLLF | Kapı | Sütun | Oturum | Ölçülen | Durum | dolu/boş |')
w('|---|---|---|---|---|---|---|---|')

dirs = sorted(d for d in glob.glob(os.path.join(V2D, 'etabs', '*_P*')) if os.path.isdir(d))
for dd in dirs:
    tag = os.path.basename(dd)
    design, pat = tag.rsplit('_', 1)
    cls = classes.get(design, {}).get('class', '?')
    beams = {}; cols = {}
    for sess in ('G', 'W'):
        bm = rd(os.path.join(dd, 'dc_beams_%s_%s.csv' % (tag, sess)))
        cm = rd(os.path.join(dd, 'dc_columns_%s_%s.csv' % (tag, sess)))
        if bm is None: warn_missing(design, 'dc_beams', os.path.join(dd, 'dc_beams_%s_%s.csv' % (tag, sess)))
        if cm is None: warn_missing(design, 'dc_columns', os.path.join(dd, 'dc_columns_%s_%s.csv' % (tag, sess)))
        if not os.path.exists(os.path.join(dd, 'combo_map_%s_%s.csv' % (tag, sess))): warn_missing(design, 'combo_map', os.path.join(dd, 'combo_map_%s_%s.csv' % (tag, sess)))
        if bm is not None:
            num(bm, ['etabs_top_req', 'etabs_bot_req', 'etabs_av_s', 'prov_top', 'prov_bot', 'prog_av_s_etabsform', 'prov_av_s', 'etabs_tlng', 'etabs_ttrn', 'prog_tu_kNm', 'prog_phiTth_kNm',
                     'prog_t_req', 'prog_al', 'prog_atps_req', 'prog_top_t1', 'prog_bot_t1', 'prog_vreb_t1'])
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

    # ---- V5-B1 (A = B: kiriş eğilmesi bayraktan bağımsız; program T1'li); zarf, yüz bazlı
    for sess, env in envs.items():
        for face, kp, ke in (('üst', 'prog_top_t1', 'etabs_top_req'), ('alt', 'prog_bot_t1', 'etabs_bot_req')):
            rat = []; nsent = 0; nbos = 0
            for el, e in env.items():
                if e[ke] > 50.0:
                    if e[kp] >= SENT: nsent += 1
                    else: rat.append((e[kp] / e[ke], e[kp] - e[ke], el))
                else: nbos += 1
            if not rat:
                rec(design, pat, 'V5-B1 ' + face, 'A=B', sess, 'BOŞ-GEÇİŞ', 'ETABS As > 50 mm² yüz yok', 0, nbos); continue
            bad = [t for t in rat if (t[0] < THR['B1_LO'] or t[0] > THR['B1_HI']) and abs(t[1]) > max(THR['B1B_TOL_ABS'], THR['TOL_REL'])]
            mn = min(rat, key=lambda t: t[0]); mx = max(rat, key=lambda t: t[0])
            rec(design, pat, 'V5-B1 ' + face, 'A=B', sess, 'GEÇTİ' if not bad else 'KALDI', 'min %.4f (%s), max %.4f (%s); band dışı %d; sentinel %d' % (mn[0], mn[2], mx[0], mx[2], len(bad), nsent), len(rat), nbos + nsent)
    # ---- V5-B1b (G+W)
    if envs:
        agg = collections.defaultdict(lambda: collections.defaultdict(float))
        for sess, env in envs.items():
            for el, e in env.items():
                a = agg[el]
                a['etabs_top_req'] = max(a['etabs_top_req'], e['etabs_top_req']); a['etabs_bot_req'] = max(a['etabs_bot_req'], e['etabs_bot_req'])
                a['prov_top'] = e['prov_top']; a['prov_bot'] = e['prov_bot']; a['group'] = e['group']
        b1 = []
        for el, e in agg.items():
            for face, kr, kp in (('üst', 'etabs_top_req', 'prov_top'), ('alt', 'etabs_bot_req', 'prov_bot')):
                if 0 < e[kp] < SENT:
                    over = e[kr] - e[kp]
                    b1.append((e[kr] / e[kp], el, face, over <= max(THR['B1B_TOL_ABS'], THR['TOL_REL'] * e[kp]), over, e['group'], e[kr], e[kp]))
        if b1:
            mx = max(b1, key=lambda t: t[0]); nover = sum(1 for t in b1 if not t[3])
            rec(design, pat, 'V5-B1b', 'A=B', 'G+W', 'GEÇTİ' if nover == 0 else 'KALDI', 'max %.6f (%s %s); tolerans dışı %d yüz' % (mx[0], mx[1], mx[2], nover), len(b1), 0)
            if pat == 'P75':
                kg = sum((t[6] - t[7]) * 1e-6 * L_BEAM.get(t[5], 5.0) * RHO_STEEL for t in b1 if not t[3])
                rec(design, pat, 'V5-P75 (rapor)', 'X', 'G+W', 'BİLGİ', 'P75 eksik: %d yüz, ≈ %.2f kg (üst sınır kütle; ETABS iç mekanizma AÇIK)' % (sum(1 for t in b1 if not t[3]), kg))

    # ---- V5-KESME: B = hesap yeniden üretimi (V4-B2 tanımı); dolu = Av,min üstü eleman sayısı
    if 'G' in envs:
        ra = []; nbos = 0
        # Av,min(grup) = ETABS Av/s'in grup içi en küçük pozitif değeri (ETABS Av,min tabanına oturur; veriden okunur, b varsayımı yok)
        avmin = {}
        for r in beams['G']:
            if r['etabs_av_s'] > 1e-9: avmin[r['group']] = min(avmin.get(r['group'], 1e9), r['etabs_av_s'])
        for el, e in envs['G'].items():
            if e['etabs_av_s'] > 1e-9:
                if e['etabs_av_s'] > avmin.get(e['group'], 1e9) * (1.0 + 1e-4): ra.append((e['prog_vreb'] / e['etabs_av_s'], el, e['prog_vreb'] - e['etabs_av_s']))
                else: nbos += 1
        if ra:
            bad = [t for t in ra if (t[0] < THR['KESME_B_LO'] or t[0] > THR['KESME_B_HI']) and abs(t[2]) > 1e-3]
            mn = min(ra, key=lambda t: t[0]); mx = max(ra, key=lambda t: t[0])
            v4st = 'GEÇTİ' if not bad else 'KALDI'
            if len(ra) < THR['KESME_MIN_DOLU_ELEMAN'] and not bad: v4st = 'BOŞ-GEÇİŞ'
            # V2d CSV'sinde Vu(uç) yok: bu oran programın kendi Vu'su (Vu(d)) ile ETABS sabitlerinden hesaplanır = A sütunu; B (Vu uç) yalnız n1 E21 (v2f/vu) için var.
            rec(design, pat, 'V5-KESME', 'A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ)', 'G', 'BİLGİ(%s)' % v4st, 'min %.4f (%s), max %.4f (%s); band dışı %d (beklenen < 1: Vu(d) < Vu uç)' % (mn[0], mn[1], mx[0], mx[1], len(bad)), len(ra), nbos)
        else:
            rec(design, pat, 'V5-KESME', 'A (Vu(d) + ETABS sabitleri; V4-B2 tanımı; BİLGİ)', 'G', 'BİLGİ(BOŞ-GEÇİŞ)', 'Av,min üstü eleman yok', 0, nbos)


    # ---- T5-c (v2): V5-KESME B (kimlik; hesap yeniden uretimi) N2 tasarimlari icin: FEM Vu uc (beamvu) + ETABS sabitleri formulu / ETABS Av/s (G oturumu zarfi)
    bvf = os.path.join(V2E, 'beamvu', 'beamvu_%s.csv' % design)
    if not os.path.exists(bvf) and pat == 'P00': warn_missing(design, 'beamvu (V5-KESME B/P00 hucresi)', bvf)
    if os.path.exists(bvf) and 'G' in envs:
        bv = rd(bvf)
        fvu = {}; ntpos = 0
        for r in bv:
            b_ = float(r['b_mm']); h_ = float(r['h_mm']); fc_ = float(r['fc_MPa']); vu_ = float(r['vu_end_N']); nt_ = float(r['nt_max_N'])
            d_ = h_ - 60.0
            vc_ = 0.1661 * min(math.sqrt(fc_), 8.3) * b_ * d_ * max(0.0, 1.0 - nt_ / (3.5 * b_ * h_))
            if nt_ > 0: ntpos += 1
            if vu_ <= 0.5 * 0.75 * vc_: a_ = 0.0
            else: a_ = max(max((vu_ / 0.75 - vc_) / (413.685 * d_), 0.0), max(0.062 * math.sqrt(fc_), 0.35) * b_ / 420.0)
            fvu[r['element']] = max(fvu.get(r['element'], 0.0), a_)
        avmin2 = {}
        for r in beams['G']:
            if r['etabs_av_s'] > 1e-9: avmin2[r['group']] = min(avmin2.get(r['group'], 1e9), r['etabs_av_s'])
        miss = [el for el in envs['G'] if el not in fvu]
        rb = []; nbos2 = 0
        for el, e in envs['G'].items():
            if e['etabs_av_s'] > 1e-9 and el in fvu:
                if e['etabs_av_s'] > avmin2.get(e['group'], 1e9) * (1.0 + 1e-4): rb.append((fvu[el] / e['etabs_av_s'], el, fvu[el] - e['etabs_av_s']))
                else: nbos2 += 1
        colb = 'B (hesap yeniden üretimi; Vu uç FEM + ETABS sabitleri; N2 okuyucu v2)'
        if miss:
            rec(design, pat, 'V5-KESME', colb, 'G', 'GİRDİ-EKSİK', 'beamvu dosyasında olmayan ETABS elemanı: %d (%s...); hücre ÜRETİLEMEDİ' % (len(miss), ','.join(sorted(miss)[:3])), 0, len(envs['G']))
        else:
            if rb:
                bad = [t for t in rb if (t[0] < THR['KESME_B_LO'] or t[0] > THR['KESME_B_HI']) and abs(t[2]) > 1e-3]
                mn = min(rb, key=lambda t: t[0]); mx = max(rb, key=lambda t: t[0])
                st_b = 'GEÇTİ' if not bad else 'KALDI'
                if len(rb) < THR['KESME_MIN_DOLU_ELEMAN'] and not bad: st_b = 'BOŞ-GEÇİŞ'
                meas = 'min %.6f (%s), max %.6f (%s); band dışı %d; Nt>0 satır %d (formülde Vc düşürür)' % (mn[0], mn[1], mx[0], mx[1], len(bad), ntpos)
            else:
                st_b = 'BOŞ-GEÇİŞ'; meas = 'Av,min üstü eleman yok'
            if pat != 'P00': st_b = 'BİLGİ(%s)' % st_b     # P75: BİLGİ eşlik (karar hücresi B/P00)
            rec(design, pat, 'V5-KESME', colb, 'G', st_b, meas, len(rb), nbos2)

    # ---- Torsiyon (V4 tanımları; durum sayıları dolu/boş)
    for sess, env in envs.items():
        dis = []; border = []; both = []
        for el, e in env.items():
            fem_req = e['tors_any'] > 0; et_req = e['etabs_tlng'] > 1e-9 or e['etabs_ttrn'] > 1e-9
            ratio = (e['prog_tu_kNm'] / e['phiTth']) if e['phiTth'] > 0 else 0
            if fem_req != et_req: (border if abs(ratio - 1.0) <= THR['T_BAND'] else dis).append(el)
            if fem_req and et_req: both.append((el, e))
        nfull = sum(1 for e in env.values() if e['tors_any'] > 0 or e['etabs_tlng'] > 1e-9)
        st = 'GEÇTİ' if not dis else 'KALDI'
        if nfull == 0 and not dis: st = 'BOŞ-GEÇİŞ'
        rec(design, pat, 'V5-T-ENV', 'A=B', sess, st, 'durum uyuşmazlığı %d; eşik-yakını muaf %d' % (len(dis), len(border)), nfull, len(env) - nfull)
        ral = [(e['prog_al'] / e['etabs_tlng'], el) for el, e in both if e['etabs_tlng'] > 1e-9]
        if ral:
            bad = [t for t in ral if t[0] < 0.98 or t[0] > 1.02]
            rec(design, pat, 'V5-T-AL', 'A=B', sess, 'GEÇTİ' if not bad else 'KALDI', 'min %.4f, max %.4f; band dışı %d' % (min(ral)[0], max(ral)[0], len(bad)), len(ral), len(env) - len(ral))

    # ---- Kolon: CD1 (boş-geçiş), CD2, CD3; A = bayrak AÇIK (colnoex), X = muafiyetli (V2d prog_dcr)
    for sess, cm in cols.items():
        emax = max(r['e'] for r in cm)
        # X: muafiyetli (V2d sütunu, bayrak kapalı)
        px = max(r['p'] for r in cm)
        # A: muafiyetsiz (FEM) -> yalnız G oturumu ve colnoex dosyası olan tasarımlarda
        cn = None
        if sess == 'G':
            xs = classes.get(design, {}).get('x', design).replace(',', '_')
            cnf = os.path.join(V2E, 'colnoex', 'colnoex_%s.csv' % design)
            if not os.path.exists(cnf): cnf = os.path.join(V2E, 'colnoex', 'colnoex_%s.csv' % xs)
            cn = rd(cnf)
            if cn is None and pat == 'P00': warn_missing(design, 'colnoex (V5-CD3 A/P00 hucresi)', cnf)
        for col, key_p, rows in (('X (muafiyetli, BİLGİ)', 'p', cm),):
            sel = [r for r in rows if r['e'] > 0.3]
            if sel:
                rats = [r['p'] / r['e'] for r in sel]
                crit = max(rows, key=lambda r: r['e'])
                rec(design, pat, 'V5-CD3', col, sess, 'BİLGİ', 'satır %d (ETABS D/C > 0,3); min %.3f, maks %.3f; <0,95: %d; kritik satır %.3f' % (len(sel), min(rats), max(rats), sum(1 for t in rats if t < 0.95), crit['p'] / crit['e']), len(sel), len(rows) - len(sel))
        if cn is not None and pat == 'P00':
            et = {(r['combo'], r['element']): r['e'] for r in cm}
            pn = {(r['combo'], r['element']): float(r['prog_dcr_noexempt']) for r in cn}
            keys = [k for k in et if k in pn and et[k] > 0.3]
            rats = [pn[k] / et[k] for k in keys]
            crit = max(keys, key=lambda k: et[k])
            cr = pn[crit] / et[crit]
            ecrit = et[crit]
            rowlow = [k for k in keys if et[k] >= 0.5 * ecrit and pn[k] / et[k] < THR['CD3_ROW_LO']]
            rowhi = [k for k in keys if et[k] >= 0.5 * ecrit and pn[k] / et[k] > THR['CD3_ROW_INFO_HI']]
            ok = THR['CD3_LO'] <= cr <= THR['CD3_HI'] and not rowlow
            st = 'GEÇTİ' if ok else 'KALDI'
            rec(design, pat, 'V5-CD3', 'A (bayrak AÇIK; yönlü: eşleşme kanıtı DEĞİL)', 'G', st,
                'satır %d; min %.3f, maks %.3f; <0,95: %d; kritik satır program/ETABS %.3f; ETABS>=0,5xkritik satırlarda <0,90: %d, >1,15 (BİLGİ): %d; işaret: program>ETABS %d / <ETABS %d' % (len(keys), min(rats), max(rats), sum(1 for t in rats if t < 0.95), cr, len(rowlow), len(rowhi), sum(1 for t in rats if t > 1.0), sum(1 for t in rats if t < 1.0)), len(keys), 0)
            rec(design, pat, 'V5-CD3', 'B (ETABS-hizalı; bayrak AÇIK = A kolon tarafı)', 'G', st, 'A ile aynı (kolon tarafında B = A); kimlik iddiası yalnız B/P00 kesme ve eğilme kapılarından', len(keys), 0)
        # CD1 boş-geçiş
        cd1 = sum(1 for r in cm if r['e'] > 1.0 + 1e-9 and r['p'] <= 1.0)
        pbad = sum(1 for r in cm if r['p'] > 1.0)
        dolu = (emax >= THR['CD1_DOLU_CRIT']) or (pbad > 0)
        st1 = 'GEÇTİ' if cd1 == 0 else 'KALDI'
        if cd1 == 0 and not dolu: st1 = 'BOŞ-GEÇİŞ'
        rec(design, pat, 'V5-CD1', 'X (muafiyetli program sütunu)', sess, st1, 'ETABS D/C > 1 ve program ≤ 1: %d satır; ETABS kritik %.4f; program D/C > 1: %d' % (cd1, emax, pbad), 1 if dolu else 0, 0 if dolu else 1)

# ---- V5-KESME A: Vu(d) iki sütun (v2f/vu md; n1 E21; BİLGİ)
vu = os.path.join(V2F, 'vu', 'VU_TWO_COLUMNS.md')
if os.path.exists(vu):
    ub = []; ud = []; els = set()
    for ln in open(vu, encoding='utf-8'):
        m = re.match(r'\|\s*(G\d\d)\s*\|\s*(E\d+)\s*\|\s*([IJ])\s*\|\s*([\d.]+)\s*\|\s*([\d.]+)\s*\|\s*([\d.]+)\s*\|\s*([\d.]+)\s*\|', ln)
        if m: ub.append(float(m.group(6))); ud.append(float(m.group(7))); els.add(m.group(2))
    nelem = len(els)
    if ub:
        rec('n1', 'P00', 'V5-KESME', 'B (hesap yeniden üretimi; Vu uç)', 'G', 'BOŞ-GEÇİŞ' if nelem < THR['KESME_MIN_DOLU_ELEMAN'] else ('GEÇTİ' if THR['KESME_B_LO'] <= min(ub) and max(ub) <= THR['KESME_B_HI'] else 'KALDI'), 'E21 %d satır, %d tekil eleman: %.6f-%.6f (formül(ETABS sabitleri, Vu uç)/ETABS; hesap yeniden üretimi)' % (len(ub), nelem, min(ub), max(ub)), len(ub), 0)
        rec('n1', 'P00', 'V5-KESME', 'A (Vu(d); BİLGİ, beklenen < 1)', 'G', 'BİLGİ', 'E21 %d satır (tekil değer ≈ 4–5): %.4f-%.4f' % (len(ud), min(ud), max(ud)), len(ud), 0)

# ---- Kuru koşu: çapraz kontrol (V4 özeti ile B1/B1b/KESME/CD1 durumları aynı mı) ve bilinen V2E CD3 sayıları
w('\n## Kuru koşu çapraz kontrolü (betik hatası içindir; eşik değişimi YOK)\n')
chk = []
if DRY:
    old = rd(os.path.join(V2D, 'v2d_gate_summary.csv')) or []
    oldmap = {(r['tasarım'], r['PatLLF'], r['kapı'], r['oturum']): r for r in old}
    same = diff = 0; lines = []
    for (design, pat, gate, col, sess, st, meas, fl, em) in rowsout:
        if gate.startswith('V5-B1b'): key = ('V4-B1b', 'G+W')
        elif gate.startswith('V5-B1 '): key = ('V4-B1', sess + '-' + gate.split()[1])
        elif gate == 'V5-KESME' and 'V4-B2 tanımı' in col: key = ('V4-B2', 'G')
        else: continue
        o = oldmap.get((design, pat, key[0], key[1]))
        if not o: continue
        o_st = o['durum'].replace('BİLGİ(', '').replace(')', '')
        new_st = st.replace('BİLGİ(', '').replace(')', '')
        new_st = 'GEÇTİ' if new_st in ('GEÇTİ', 'BOŞ-GEÇİŞ') else new_st
        if o_st == new_st: same += 1
        else: diff += 1; lines.append('%s %s %s: V4 %s ↔ V5 %s' % (design, pat, key, o_st, st))
    w('V4 özeti ile durum karşılaştırması (B1, B1b, B2↔KESME-B; GEÇTİ ≡ GEÇTİ/BOŞ-GEÇİŞ): aynı %d, farklı %d' % (same, diff))
    for ln in lines[:20]: w('- ' + ln)
    chk.append(('V4_ile_ayni_durum', same, diff))
    # V2E §5 bilinen sayılar (kritik satır program/ETABS: muafiyetli → muafiyetsiz)
    known = {'mid': (0.993, 1.065), 'n1': (0.993, 1.051), 'ort': (1.002, 1.052), 'big': (0.995, 0.995)}
    w('\nV2E_REPORT §5 bilinen kritik-satır oranları ↔ bu betik (P00, G; 3 hane yuvarlama):\n')
    w('| Tasarım | V2E muafiyetli | betik X | V2E muafiyetsiz | betik A | eşleşme |')
    w('|---|---|---|---|---|---|')
    for d, (k0, k1) in known.items():
        xa = [r for r in rowsout if r[0] == d and r[1] == 'P00' and r[2] == 'V5-CD3' and r[3].startswith('X') and r[4] == 'G']
        aa = [r for r in rowsout if r[0] == d and r[1] == 'P00' and r[2] == 'V5-CD3' and r[3].startswith('A') and r[4] == 'G']
        xm = re.search(r'kritik satır ([\d.]+)', xa[0][6]) if xa else None
        am = re.search(r'kritik satır program/ETABS ([\d.]+)', aa[0][6]) if aa else None
        xv = float(xm.group(1)) if xm else None; av = float(am.group(1)) if am else None
        okm = (xv is not None and abs(xv - k0) < 0.0015) and (av is not None and abs(av - k1) < 0.0015)
        w('| %s | %.3f | %s | %.3f | %s | %s |' % (d, k0, '%.3f' % xv if xv is not None else '-', k1, '%.3f' % av if av is not None else '-', 'EVET' if okm else 'HAYIR'))
        chk.append(('V2E_CD3_%s' % d, okm, ''))

# ---- karar hücreleri ve durdurma/karar ağacı (TASLAK)
w('\n## Karar hücreleri (birincil)\n')
w('Birincil: **B/P00** (kimlik: eğilme B1/B1b, KESME-B, burulma) ve **A/P00** (kullanım: kampanya konfigürasyonunun ETABS\'e karşı kolon CD3 yönlü durumu). Diğer tüm hücreler (P75, W oturumu, X sütunu, V5-CD3 B=A tekrarı, V5-P75, V5-MAX) **BİLGİ**. "CD3 A sütununda GEÇTİ" eşleşme kanıtı sayılmaz (iki zıt işaretli sapma birbirini götürebilir); yönlü sayı (program>ETABS / <ETABS) yazılır.\n')
w('| Kapı | Karar hücresi | Rol |')
w('|---|---|---|')
for g, c, r_ in (('V5-B1 / B1b (üst, alt)', 'B/P00 (A=B)', 'KİMLİK'), ('V5-KESME', 'B/P00', 'KİMLİK = hesap yeniden üretimi (program doğrulaması DEĞİL)'), ('V5-T-ENV / T-AL / T-AT', 'B/P00', 'KİMLİK'),
                 ('V5-CD1 / CD2', 'A/P00', 'KULLANIM (boş-geçiş yazılır)'), ('V5-CD3', 'A/P00', 'KULLANIM, yönlü; eşleşme iddiası YOK'), ('V5-KESME A (Vu(d))', 'A/P00', 'BİLGİ (beklenen < 1)'),
                 ('V5-P75, V5-MAX', '-', 'BİLGİ (kiriş yeniden kontrolü totolojik; max kuralı ΔC raporu)'), ('V5-DESEN', '-', 'BİLGİ'), ('P75 tüm hücreler', '-', 'BİLGİ (zorunlu eşlik)')):
    w('| %s | %s | %s |' % (g, c, r_))
w('\n## Durdurma / karar ağacı (TASLAK; N2 başlamadan önce dondurulur; IA onayı)\n')
w('| Durum (karar hücresi) | Eylem | Sayaç |')
w('|---|---|---|')
for a, b, c in (('B/P00 KALDI (B1 / B1b / KESME-B / T-ENV): program formül/kod farkı', 'DURDUR; PCR taslağı (kod hatası mı, ETABS sabit mi: ayrıştırma); N2 sonucu program/kural ayarında kullanılmaz; düzeltme sonrası N3 + yeni SHA', 'N3 sayacı +1; N3 sonrası ikinci KALDI = sınırlama beyanı, IA kararı'),
                ('A/P00 kolon CD3 üst bant (>1,10) veya satır alt sınır (<0,90)', 'BİLGİ + "aşırı muhafazakâr/güvensiz (nedeni AÇIK)"; program değişmez; sınırlama bölümüne', '-'),
                ('A/P00 kolon CD1 KALDI (ETABS D/C > 1, program ≤ 1)', 'DURDUR (güvensiz yön); PCR taslağı (kapasite/talep ayrıştırma V2f); N3', 'N3 +1'),
                ('BOŞ-GEÇİŞ (dolu < eşik)', 'GEÇTİ yazılmaz; "ÖLÇÜLEMEDİ (boş)" ve sınıf eksikliği N3 tasarım adayı olarak not; program değişmez', '-'),
                ('P75 eşlik: ETABS As > program (eksik)', 'BİLGİ; max(program, ETABS) raporu (MAX_RULE); program/kural ayarı YOK', '-'),
                ('Ham veri / betik hatası', 'koşu geçersiz; betik düzeltilir; yeni SHA; koşu tekrarı', 'N2 tekrarı yazılır')):
    w('| %s | %s | %s |' % (a, b, c))
w('\nKural: N2 sonucu program/kural ayarında kullanılmaz; ayar gerekirse N3 + yeni dondurma. Kapıda eşik gevşetilmez. Eşiklerin kökeni: bkz. betik başı etiketleri.\n')

# ---- çıktı
sha = hashlib.sha256(open(__file__, 'rb').read()).hexdigest()
w('\nBetik SHA-256: `%s` (bu çalıştırmadaki dosya)' % sha)
outp = os.path.join(OUT, 'V5_GATE_TABLE%s.md' % ('_DRY' if DRY else ''))
with open(outp, 'w', encoding='utf-8') as fh: fh.write('\n'.join(L) + '\n')
with open(os.path.join(OUT, 'v5_gate_summary%s.csv' % ('_dry' if DRY else '')), 'w', encoding='utf-8-sig', newline='') as fh:
    cw = csv.writer(fh, delimiter=';'); cw.writerow(['tasarım', 'PatLLF', 'kapı', 'sütun', 'oturum', 'durum', 'ölçülen', 'dolu', 'boş'])
    for r in rowsout: cw.writerow(r)
cnt = collections.Counter((r[2].split(' ')[0], r[5]) for r in rowsout)
print('yazıldı', outp, 'satır', len(rowsout))
for k, v in sorted(cnt.items()): print(k, v)
for c in chk: print(c)
