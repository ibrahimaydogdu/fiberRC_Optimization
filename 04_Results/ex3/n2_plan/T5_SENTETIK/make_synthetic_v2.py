# SENTETIK, KANIT DEGIL (T5_SENTETIK_v2). v5_gate_table_v2.py N2 VU okuyucusu icin BICIM/mantik sinamasi: uydurma, yuvarlak sayilar. ETABS ciktisi DEGIL; hicbir N2 sonucunu temsil etmez.
# root_v2 (tam): N2-B (ETABS Av/s = formul: GECTI beklenir), N2-D (ETABS Av/s %5 yuksek: KALDI beklenir), N2-F (beamvu'da bir ETABS elemani eksik: GIRDI-EKSIK beklenir); P00/P75 x G/W; colnoex/beamvu var.
# root_v2_partial (kismi): N2-B yalniz G/P00; beamvu YOK (KESME-B hucresi uretilmemeli, A BILGI kalmali), colnoex VAR; N2-D yalniz G/P00; colnoex YOK (A/P00 CD3 hucresi uretilmemeli), beamvu VAR.
import os, sys, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import make_synthetic as ms
HERE = os.path.dirname(os.path.abspath(__file__))
GROUPS = {'BG1': (200.0, 450.0, 30.0), 'BG2': (250.0, 500.0, 30.0)}
# (eleman, grup, Vu_end kN): her grupta 1 eleman Av,min bolgesinde (Vu kucuk), 3 eleman Av,min ustunde
ELEM = [('E1', 'BG1', 15.0), ('E2', 'BG1', 90.0), ('E3', 'BG1', 110.0), ('E4', 'BG1', 130.0), ('E5', 'BG2', 20.0), ('E6', 'BG2', 120.0), ('E7', 'BG2', 150.0), ('E8', 'BG2', 170.0)]

def avs(vu, b, h, fc):
    d = h - 60.0
    vc = 0.1661 * min(math.sqrt(fc), 8.3) * b * d
    avmin = max(0.062 * math.sqrt(fc), 0.35) * b / 420.0
    if vu <= 0.5 * 0.75 * vc: return 0.0, avmin
    return max(max((vu / 0.75 - vc) / (413.685 * d), 0.0), avmin), avmin

def make_beams(root, design, pat, sess, factor=1.0):
    tag = '%s_%s' % (design, pat); d = os.path.join(root, 'v2d', 'etabs', tag)
    rows = []
    for el, grp, vu in ELEM:
        b, h, fc = GROUPS[grp]; a, amin = avs(vu * 1000.0, b, h, fc)
        a = a if a > 0 else amin
        if a > amin * (1 + 1e-4): a *= factor
        rows.append(dict(design=design, session=sess, tag=tag, combo='G01', element=el, group=grp, etabs_top_req=500.0, etabs_bot_req=400.0, etabs_av_s=a, prov_top=510.0, prov_bot=410.0,
                         prog_top_nt=500.0, prog_bot_nt=400.0, prog_av_s_etabsform=a, prov_av_s=a, prog_phiTth_kNm=10.0, prog_tu_kNm=2.0, prog_top_t1=500.0, prog_bot_t1=400.0, prog_vreb_t1=a, vu_max_N=vu * 1000.0))
    ms.write(os.path.join(d, 'dc_beams_%s_%s.csv' % (tag, sess)), ms.BEAM_HDR, rows)
    cols = [dict(design=design, session=sess, tag=tag, combo='G01', element=el, group=g, story=1, etabs_dcr=0.60 + 0.10 * i, prog_dcr=0.60 + 0.10 * i, etabs_pmm_combo='G01') for i, (el, g) in enumerate((('E11', 'C1'), ('E12', 'C2'), ('E13', 'C3')))]
    ms.write(os.path.join(d, 'dc_columns_%s_%s.csv' % (tag, sess)), ms.COL_HDR, cols)

def make_colnoex(root, design):
    p = os.path.join(root, 'v2e', 'colnoex', 'colnoex_%s.csv' % design); os.makedirs(os.path.dirname(p), exist_ok=True)
    with open(p, 'w', encoding='utf-8-sig', newline='') as fh:
        fh.write('design;combo;element;group;story;prog_dcr;prog_dcr_noexempt\n')
        for el, v in (('E11', 0.60), ('E12', 0.70), ('E13', 0.80)): fh.write('%s;G01;%s;C1;1;%s;%s\n' % (design, el, v, v))

def make_beamvu(root, design, drop=None):
    p = os.path.join(root, 'v2e', 'beamvu', 'beamvu_%s.csv' % design); os.makedirs(os.path.dirname(p), exist_ok=True)
    with open(p, 'w', encoding='utf-8-sig', newline='') as fh:
        fh.write('design;combo;element;group;b_mm;h_mm;fc_MPa;vu_end_N;nt_max_N\n')
        for el, grp, vu in ELEM:
            if el == drop: continue
            b, h, fc = GROUPS[grp]; fh.write('%s;G01;%s;%s;%s;%s;%s;%s;0\n' % (design, el, grp, b, h, fc, vu * 1000.0))

if __name__ == '__main__':
    name = sys.argv[1]; root = os.path.join(HERE, name)
    if name == 'root_v2':
        for dn, fac, drop in (('N2-B', 1.0, None), ('N2-D', 1.05, None), ('N2-F', 1.0, 'E7')):
            for pat in ('P00', 'P75'):
                for s in ('G', 'W'): make_beams(root, dn, pat, s, fac)
            make_colnoex(root, dn); make_beamvu(root, dn, drop)
    else:
        make_beams(root, 'N2-B', 'P00', 'G'); make_colnoex(root, 'N2-B')             # beamvu YOK
        make_beams(root, 'N2-D', 'P00', 'G'); make_beamvu(root, 'N2-D')               # colnoex YOK
