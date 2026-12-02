# SENTETIK, KANIT DEGIL. v5_gate_table.py'nin gercek (--dry olmayan) modunda N2 dizin duzeniyle BICIM sinamasi icin uydurma (elle yazilmis, yuvarlak) sayilar.
# Hicbir deger ETABS ciktisi degildir; hicbir N2 sonucunu temsil etmez. Cikti klasoru: T5_SENTETIK/root/v2d/etabs/<tasarim>_<P00|P75>/ (betigin bekledigi duzen)
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
BEAM_HDR = "design;session;tag;combo;element;group;etabs_top_req;etabs_bot_req;etabs_av_s;prov_top;prov_bot;prog_top_nt;prog_bot_nt;prog_top_nt0;prog_bot_nt0;prog_av_s_etabsform;nt_max_N;vu_max_N;vc_N;prov_av_s;etabs_tlng;etabs_ttrn;prog_tu_kNm;prog_phiTth_kNm;prog_t_req;prog_al;prog_atps_req;prog_atps;prog_top_t1;prog_bot_t1;prog_top_t1_nt0;prog_bot_t1_nt0;prog_tors_tot_t1;prog_vreb_t1".split(';')
COL_HDR = "design;session;tag;combo;element;group;story;etabs_dcr;prog_dcr;etabs_pmm_combo".split(';')

def write(path, hdr, rows):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, 'w', encoding='utf-8-sig', newline='') as fh:
        fh.write(';'.join(hdr) + '\n')
        for r in rows: fh.write(';'.join(str(r.get(k, 0)) for k in hdr) + '\n')

def make(root, design, pat, sessions=('G', 'W')):
    tag = '%s_%s' % (design, pat)
    d = os.path.join(root, 'v2d', 'etabs', tag)
    for s in sessions:
        beams = []
        for i, (el, grp) in enumerate((('E1', 'BG1'), ('E2', 'BG1'), ('E3', 'BG2'), ('E4', 'BG2'))):
            top = 400.0 + 100.0 * i; bot = 300.0 + 50.0 * i
            beams.append(dict(design=design, session=s, tag=tag, combo='SYN-C1', element=el, group=grp, etabs_top_req=top, etabs_bot_req=bot, etabs_av_s=0.25 + 0.05 * i,
                              prov_top=top * 1.02, prov_bot=bot * 1.02, prog_top_nt=top, prog_bot_nt=bot, prog_av_s_etabsform=0.25 + 0.05 * i, prov_av_s=0.3, prog_phiTth_kNm=10.0, prog_tu_kNm=2.0,
                              prog_top_t1=top, prog_bot_t1=bot, prog_vreb_t1=0.25 + 0.05 * i, nt_max_N=0, vu_max_N=100000, vc_N=80000))
        write(os.path.join(d, 'dc_beams_%s_%s.csv' % (tag, s)), BEAM_HDR, beams)
        cols = []
        for i, (el, grp) in enumerate((('E11', 'C1'), ('E12', 'C2'), ('E13', 'C3'))):
            cols.append(dict(design=design, session=s, tag=tag, combo='SYN-C1', element=el, group=grp, story=1, etabs_dcr=0.60 + 0.10 * i, prog_dcr=0.60 + 0.10 * i, etabs_pmm_combo='SYN-C1'))
        write(os.path.join(d, 'dc_columns_%s_%s.csv' % (tag, s)), COL_HDR, cols)

if __name__ == '__main__':
    root = os.path.join(HERE, sys.argv[1])
    if sys.argv[1] == 'root':            # tam duzen: 2 tasarim x P00/P75 x G/W
        for dn in ('N2-A1', 'N2-B'):
            for pat in ('P00', 'P75'): make(root, dn, pat)
    else:                                # eksik duzen (hata testi): yalniz G oturumu, P75 yok
        make(root, 'N2-A1', 'P00', sessions=('G',))
    # v2e/colnoex/colnoex_<tasarim>.csv (A sutunu karar hucresi icin betigin bekledigi dosya; SENTETIK)
    if sys.argv[1] == 'root':
        for dn in ('N2-A1', 'N2-B'):
            p = os.path.join(root, 'v2e', 'colnoex', 'colnoex_%s.csv' % dn)
            os.makedirs(os.path.dirname(p), exist_ok=True)
            with open(p, 'w', encoding='utf-8-sig', newline='') as fh:
                fh.write('combo;element;prog_dcr_noexempt\n')
                for el, v in (('E11', 0.60), ('E12', 0.70), ('E13', 0.80)): fh.write('SYN-C1;%s;%s\n' % (el, v))
