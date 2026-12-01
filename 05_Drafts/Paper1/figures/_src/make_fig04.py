"""Figure 4: Example 2 (3-D, two-storey, 42-member frame) - oblique view and plan with member groups.
Sources: 03_Code_Execution/EX3_SPEC.md Sec. 1 (2 storeys x 3.5 m; x direction 2 x 6 m, y direction 2 x 5 m;
3 x 3 = 9 columns per storey = 18 columns; 24 beams = 2 x 12; fixed bases) and group decision D-1:
beam group 1 = 6 m lines (x direction, 12 members), group 2 = 5 m lines (y direction, 12 members);
column groups C1 interior (2 members), C2 edge (8), C3 corner (8), same group in both storeys.
Group labels B1, B2, C1-C3 are figure labels defined in the caption. Run: python make_fig04.py
"""
from frames3d import *

TXT = {
    "EN": dict(a="(a) Oblique view", b="(b) Plan (both storeys)",
               leg=[("B1", "x-direction beams, 6 m (12 members)"),
                    ("B2", "y-direction beams, 5 m (12 members)"),
                    ("C1", "Interior columns (2 members)"),
                    ("C2", "Edge columns (8 members)"),
                    ("C3", "Corner columns (8 members)")],
               sup="Fixed base", x="x", y="y"),
    "TR": dict(a="(a) Eğik görünüş", b="(b) Plan (iki kat)",
               leg=[("B1", "x yönü kirişler, 6 m (12 eleman)"),
                    ("B2", "y yönü kirişler, 5 m (12 eleman)"),
                    ("C1", "İç kolonlar (2 eleman)"),
                    ("C2", "Kenar kolonlar (8 eleman)"),
                    ("C3", "Köşe kolonlar (8 eleman)")],
               sup="Ankastre mesnet", x="x", y="y"),
}
CB1, CB2 = BLUE, VERMILION
CC = {"C1": GREEN, "C2": "#7A7A7A", "C3": BLACK}


def ctype(ix, iy):
    n = (ix in (0, 2)) + (iy in (0, 2))
    return "C3" if n == 2 else ("C2" if n == 1 else "C1")


def make(lang):
    t = TXT[lang]
    dm = (lambda q: q.replace(".", ",")) if lang == "TR" else (lambda q: q)
    fig = plt.figure(figsize=(W2, 90 * MM))
    ax = fig.add_axes([0.0, 0.0, 0.64, 0.93]); ax.set_aspect("equal"); ax.axis("off")
    ax.text(0.01, 0.995, t["a"], transform=fig.transFigure, fontsize=8.5, fontweight="bold", va="top")
    xs, ys, zs = [0, 6, 12], [0, 5, 10], [0, 3.5, 7]
    # far to near
    for iy in (2, 1, 0):
        y = ys[iy]
        for s in (0, 1):
            for ix in range(3):
                seg(ax, (xs[ix], y, zs[s]), (xs[ix], y, zs[s + 1]), CC[ctype(ix, iy)], lw=3.2)
        for s in (1, 2):
            for ix in range(2):
                seg(ax, (xs[ix], y, zs[s]), (xs[ix + 1], y, zs[s]), CB1, lw=2.6)
        if iy > 0:
            pass
        # y-direction beams from this line toward the viewer (iy-1 .. iy)
        if iy < 2:
            for s in (1, 2):
                for ix in range(3):
                    seg(ax, (xs[ix], ys[iy], zs[s]), (xs[ix], ys[iy + 1], zs[s]), CB2, lw=2.6, ls=(0, (4, 1.6)))
    # redraw far beams over? (beams of line iy=2 along x drawn above in loop). Tags:
    tag(ax, (0, 0, 3.5), (6, 0, 3.5), "B1")
    tag(ax, (12, 0, 7), (12, 5, 7), "B2")
    tag(ax, (6, 5, 1.2), (6, 5, 2.6), "C1")
    tag(ax, (6, 0, 1.2), (6, 0, 2.6), "C2")
    tag(ax, (0, 0, 1.2), (0, 0, 2.6), "C3")
    base_marks(ax, [(x, y) for x in xs for y in ys])
    # dimensions
    zb = -1.1
    dim3(ax, (0, 0, zb), (6, 0, zb), "6 m", off=(0, -0.55))
    dim3(ax, (6, 0, zb), (12, 0, zb), "6 m", off=(0, -0.55))
    dim3(ax, (12.9, 0, 0), (12.9, 5, 0), "5 m", off=(0.55, -0.45), rot=30)
    dim3(ax, (12.9, 5, 0), (12.9, 10, 0), "5 m", off=(0.55, -0.45), rot=30)
    px, py = P(-0.8, 0, 0)
    dim3(ax, (-0.9, 0, 0), (-0.9, 0, 3.5), dm("3.5 m"), off=(-0.62, 0), rot=90)
    dim3(ax, (-0.9, 0, 3.5), (-0.9, 0, 7), dm("3.5 m"), off=(-0.62, 0), rot=90)
    ax.set_xlim(-2.6, 19.2); ax.set_ylim(-3.0, 10.4)
    # plan
    pa = fig.add_axes([0.665, 0.40, 0.33, 0.52]); pa.set_aspect("equal"); pa.axis("off")
    fig.text(0.665, 0.995, t["b"], fontsize=8.5, fontweight="bold", va="top")
    for iy in range(3):
        pa.plot([0, 12], [ys[iy]] * 2, color=CB1, lw=2.4, solid_capstyle="butt", zorder=2)
    for ix in range(3):
        pa.plot([xs[ix]] * 2, [0, 10], color=CB2, lw=2.4, ls=(0, (4, 1.6)), solid_capstyle="butt", zorder=2)
    for ix in range(3):
        for iy in range(3):
            c = ctype(ix, iy)
            pa.plot([xs[ix]], [ys[iy]], marker="s", ms=11, color="white", mec=CC[c], mew=1.6, zorder=4)
            pa.text(xs[ix], ys[iy], c, ha="center", va="center", fontsize=8, fontweight="bold", zorder=5)
    pa.text(6, 10.9, "B1", ha="center", va="bottom", fontsize=8, fontweight="bold")
    pa.text(-1.0, 5, "B2", ha="right", va="center", fontsize=8, fontweight="bold")
    pa.annotate("", xy=(14.2, 0), xytext=(12.6, 0), arrowprops=dict(arrowstyle="-|>", lw=0.8, color=DGREY))
    pa.text(14.6, 0, t["x"], fontsize=8, va="center", color=DGREY)
    pa.annotate("", xy=(0, 11.8), xytext=(0, 10.6), arrowprops=dict(arrowstyle="-|>", lw=0.8, color=DGREY))
    pa.text(0.9, 11.2, t["y"], fontsize=8, va="center", color=DGREY)
    pa.set_xlim(-2.4, 15.5); pa.set_ylim(-1.0, 12.6)
    # legend
    lg = fig.add_axes([0.665, 0.0, 0.335, 0.40]); lg.set_xlim(0, 1); lg.set_ylim(0, 1); lg.axis("off")
    for r, (k, lab) in enumerate(t["leg"]):
        y = 0.92 - r * 0.17
        if k == "B1":
            lg.plot([0.02, 0.12], [y, y], color=CB1, lw=2.6)
        elif k == "B2":
            lg.plot([0.02, 0.12], [y, y], color=CB2, lw=2.6, ls=(0, (4, 1.6)))
        else:
            lg.plot([0.02, 0.12], [y, y], color=CC[k], lw=3.2)
        lg.text(0.15, y, f"{k}  {lab}", fontsize=8, va="center")
    lg.plot([0.07], [0.92 - 5 * 0.17 + 0.0], marker="s", ms=4.2, color=BLACK)
    lg.text(0.15, 0.92 - 5 * 0.17, t["sup"], fontsize=8, va="center")
    save(fig, "Fig04_example2", lang)


if __name__ == "__main__":
    for l in ("EN", "TR"):
        make(l)
