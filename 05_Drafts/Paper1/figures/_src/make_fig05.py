"""Figure 5: Example 3 (3-D, four-storey, 116-member residential frame) - oblique view, plan, 10 design groups.
Sources: 03_Code_Execution/EX1_SPEC.md (3 bays x 5.0 m in x, 2 bays x 5.0 m in y, 4 storeys x 3.0 m = 12 m,
116 members = 48 columns + 68 beams, 17 beams per storey = 9 in x + 8 in y, no shear walls) and Sec. "Tasarim
gruplari": six column groups (corner / edge / interior x storeys 1-2 and 3-4) and four beam groups (x / y x storeys
1-2 and 3-4); 05_Drafts/Paper1/02_Methods_EN.md Sec. 2.4.3. Member counts per group are computed here from the
geometry (corner 4, edge 6, interior 2 columns per storey; 9 x-beams, 8 y-beams per storey). Labels C1-C6, B1-B4
are figure labels defined in the caption. Fixed bases are shown as in the other examples (assumption stated in
the Methods text for the whole study: foundation level). Run: python make_fig05.py
"""
from frames3d import *

CCOL = {  # (type, lower) -> colour; lower = storeys 1-2, upper = storeys 3-4
    ("corner", 0): "#A63603", ("corner", 1): "#F16913",
    ("edge", 0): "#08519C", ("edge", 1): "#6BAED6",
    ("int", 0): "#006D2C", ("int", 1): "#74C476"}
BCOL = {("x", 0): "#54278F", ("x", 1): "#9E9AC8", ("y", 0): "#8C6D00", ("y", 1): "#E0B83A"}
CID = {("corner", 0): "C1", ("corner", 1): "C2", ("edge", 0): "C3", ("edge", 1): "C4",
       ("int", 0): "C5", ("int", 1): "C6"}
BID = {("x", 0): "B1", ("x", 1): "B2", ("y", 0): "B3", ("y", 1): "B4"}

TXT = {
    "EN": dict(a="(a) Oblique view", b="(b) Plan (all storeys)", st12="storeys 1-2", st34="storeys 3-4",
               col=("Corner columns", "Edge columns", "Interior columns"),
               cn=("4 per storey", "6 per storey", "2 per storey"),
               beam=("Beams along x (9 per storey)", "Beams along y (8 per storey)"),
               sup="Fixed base"),
    "TR": dict(a="(a) Eğik görünüş", b="(b) Plan (tüm katlar)", st12="1-2. katlar", st34="3-4. katlar",
               col=("Köşe kolonlar", "Kenar kolonlar", "İç kolonlar"),
               cn=("katta 4", "katta 6", "katta 2"),
               beam=("x yönü kirişler (katta 9)", "y yönü kirişler (katta 8)"),
               sup="Ankastre mesnet"),
}


def ctype(ix, iy):
    n = (ix in (0, 3)) + (iy in (0, 2))
    return "corner" if n == 2 else ("edge" if n == 1 else "int")


def make(lang):
    t = TXT[lang]
    dm = (lambda s: s.replace(".", ",")) if lang == "TR" else (lambda s: s)
    fig = plt.figure(figsize=(W2, 112 * MM))
    ax = fig.add_axes([0.0, 0.0, 0.645, 0.94]); ax.set_aspect("equal"); ax.axis("off")
    fig.text(0.01, 0.995, t["a"], fontsize=8.5, fontweight="bold", va="top")
    xs, ys = [0, 5, 10, 15], [0, 5, 10]
    zs = [0, 3, 6, 9, 12]
    for iy in (2, 1, 0):
        y = ys[iy]
        for s in range(4):
            lo = 0 if s < 2 else 1
            for ix in range(4):
                seg(ax, (xs[ix], y, zs[s]), (xs[ix], y, zs[s + 1]), CCOL[(ctype(ix, iy), lo)], lw=2.8)
        for s in range(1, 5):
            lo = 0 if s <= 2 else 1
            for ix in range(3):
                seg(ax, (xs[ix], y, zs[s]), (xs[ix + 1], y, zs[s]), BCOL[("x", lo)], lw=2.4)
        if iy < 2:
            for s in range(1, 5):
                lo = 0 if s <= 2 else 1
                for ix in range(4):
                    seg(ax, (xs[ix], ys[iy], zs[s]), (xs[ix], ys[iy + 1], zs[s]), BCOL[("y", lo)], lw=2.4,
                        ls=(0, (4, 1.6)))
    # one tag per group
    tag(ax, (0, 0, 0.6), (0, 0, 2.4), "C1"); tag(ax, (0, 0, 6.6), (0, 0, 8.4), "C2")
    tag(ax, (5, 0, 0.6), (5, 0, 2.4), "C3"); tag(ax, (5, 0, 6.6), (5, 0, 8.4), "C4")
    tag(ax, (5, 5, 0.6), (5, 5, 2.4), "C5"); tag(ax, (5, 5, 6.6), (5, 5, 8.4), "C6")
    tag(ax, (0, 0, 3), (5, 0, 3), "B1"); tag(ax, (0, 0, 9), (5, 0, 9), "B2")
    tag(ax, (15, 0, 3), (15, 5, 3), "B3"); tag(ax, (15, 0, 9), (15, 5, 9), "B4")
    base_marks(ax, [(x, y) for x in xs for y in ys])
    zb = -1.2
    for a, b in ((0, 5), (5, 10), (10, 15)):
        dim3(ax, (a, 0, zb), (b, 0, zb), dm("5.0 m"), off=(0, -0.6))
    for a, b in ((0, 5), (5, 10)):
        dim3(ax, (15.9, a, 0), (15.9, b, 0), dm("5.0 m"), off=(0.6, -0.5), rot=30)
    for a, b in ((0, 3), (3, 6), (6, 9), (9, 12)):
        dim3(ax, (-0.9, 0, a), (-0.9, 0, b), dm("3.0 m"), off=(-0.7, 0), rot=90)
    ax.set_xlim(-2.8, 21.4); ax.set_ylim(-3.2, 15.2)
    # plan
    pa = fig.add_axes([0.665, 0.50, 0.33, 0.44]); pa.set_aspect("equal"); pa.axis("off")
    fig.text(0.665, 0.995, t["b"], fontsize=8.5, fontweight="bold", va="top")
    for iy in range(3):
        pa.plot([0, 15], [ys[iy]] * 2, color=BCOL[("x", 0)], lw=2.0, solid_capstyle="butt", zorder=2)
    for ix in range(4):
        pa.plot([xs[ix]] * 2, [0, 10], color=BCOL[("y", 0)], lw=2.0, ls=(0, (4, 1.6)), solid_capstyle="butt", zorder=2)
    for ix in range(4):
        for iy in range(3):
            c = ctype(ix, iy)
            pa.plot([xs[ix]], [ys[iy]], marker="s", ms=8.5, color="white", mec=CCOL[(c, 0)], mew=1.7, zorder=4)
    for (txt, x, y) in (("corner", 0, 0), ("edge", 5, 0), ("int", 5, 5)):
        pass
    pa.text(0, -1.7, {"EN": "corner", "TR": "köşe"}[lang], ha="center", va="top", fontsize=8)
    pa.text(5, -1.7, {"EN": "edge", "TR": "kenar"}[lang], ha="center", va="top", fontsize=8)
    pa.text(7.5, 6.2, {"EN": "interior", "TR": "iç"}[lang], ha="center", va="bottom", fontsize=8,
            bbox=dict(boxstyle="round,pad=0.1", fc="white", ec="none"), zorder=6)
    pa.annotate("", xy=(17.4, 0), xytext=(15.8, 0), arrowprops=dict(arrowstyle="-|>", lw=0.8, color=DGREY))
    pa.text(17.8, 0, "x", fontsize=8, va="center", color=DGREY)
    pa.annotate("", xy=(0, 12.3), xytext=(0, 10.8), arrowprops=dict(arrowstyle="-|>", lw=0.8, color=DGREY))
    pa.text(1.0, 11.6, "y", fontsize=8, va="center", color=DGREY)
    pa.set_xlim(-2.0, 19.0); pa.set_ylim(-4.0, 13.2)
    # legend table
    lg = fig.add_axes([0.665, 0.0, 0.335, 0.50]); lg.set_xlim(0, 1); lg.set_ylim(0, 1); lg.axis("off")
    lg.text(0.30, 0.955, t["st12"], fontsize=8, ha="left", va="center", fontweight="bold")
    lg.text(0.64, 0.955, t["st34"], fontsize=8, ha="left", va="center", fontweight="bold")
    rows = [(t["col"][0] + ", " + t["cn"][0], "corner", CID), (t["col"][1] + ", " + t["cn"][1], "edge", CID),
            (t["col"][2] + ", " + t["cn"][2], "int", CID)]
    y = 0.80
    for lab, ty, ids in rows:
        lg.text(0.01, y + 0.065, lab, fontsize=8, va="center")
        for lo, xx in ((0, 0.30), (1, 0.64)):
            lg.plot([xx - 0.0, xx + 0.07], [y - 0.01, y - 0.01], color=CCOL[(ty, lo)], lw=3.0, solid_capstyle="butt")
            lg.text(xx + 0.09, y - 0.01, ids[(ty, lo)], fontsize=8, va="center", fontweight="bold")
        y -= 0.16
    for lab, d in ((t["beam"][0], "x"), (t["beam"][1], "y")):
        lg.text(0.01, y + 0.065, lab, fontsize=8, va="center")
        for lo, xx in ((0, 0.30), (1, 0.64)):
            lg.plot([xx, xx + 0.07], [y - 0.01, y - 0.01], color=BCOL[(d, lo)], lw=2.4,
                    ls="-" if d == "x" else (0, (3, 1.2)), solid_capstyle="butt")
            lg.text(xx + 0.09, y - 0.01, BID[(d, lo)], fontsize=8, va="center", fontweight="bold")
        y -= 0.16
    lg.plot([0.035], [0.03], marker="s", ms=4.2, color=BLACK)
    lg.text(0.09, 0.03, t["sup"], fontsize=8, va="center")
    save(fig, "Fig05_example3", lang)


if __name__ == "__main__":
    for l in ("EN", "TR"):
        make(l)
