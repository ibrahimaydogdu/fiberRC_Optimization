"""PCR-AX bit-bit regresyon karsilastirici (ref = AX'siz T3 kosucusu, ax = AX gunluklu kosucu).
Kural (EX3_CAMPAIGN_PREREG_v0.3.md 4(b),(c)): baslik (#) satirlari, 'method,...' satiri (wallSeconds/secPerFE) ve YENI alan satirlari
(beamAxial_summary, bestFeasible_axRatio) haric tum satirlar bayt-bayt ayni olmali. 'method,' satirinda yalniz wallSeconds ve secPerFE alanlari haric tutulur.
Kullanim: python -I -X utf8 cmp_ax.py out_ref out_ax
"""
import sys, os, re, hashlib

NEW = ("beamAxial_summary,", "bestFeasible_axRatio,")


def norm(path):
    out = []
    with open(path, encoding="utf-8", newline="") as f:
        for ln in f.read().split("\n"):
            if ln.startswith("#"):
                continue
            if ln.startswith(NEW):
                continue
            if ln.startswith("method,"):
                ln = re.sub(r",wallSeconds,[^,]*,secPerFE,[^,]*", ",wallSeconds,<x>,secPerFE,<x>", ln)
            out.append(ln)
    return "\n".join(out)


def main(a, b):
    fa = sorted(x for x in os.listdir(a) if x.endswith(".csv"))
    fb = sorted(x for x in os.listdir(b) if x.endswith(".csv"))
    print("ref dosya:", len(fa), "ax dosya:", len(fb), "ayni ad kumesi:", fa == fb)
    same = diff = 0
    rows = []
    for n in fa:
        if n not in fb:
            continue
        ha = hashlib.sha256(norm(os.path.join(a, n)).encode()).hexdigest()
        hb = hashlib.sha256(norm(os.path.join(b, n)).encode()).hexdigest()
        ok = ha == hb
        same += ok
        diff += (not ok)
        rows.append((n, ok, ha[:12], hb[:12]))
    for r in rows:
        print(("AYNI  " if r[1] else "FARK  ") + r[0] + "  " + r[2] + " " + r[3])
    print("OZET: aynı", same, "fark", diff, "toplam", len(rows))
    return 0 if diff == 0 and fa == fb else 1


if __name__ == "__main__":
    sys.exit(main(sys.argv[1], sys.argv[2]))
