"""Figure 3: Example 1 (2-D, three-storey, three-bay frame, 21 members) - schematic with member groups.
Sources: 03_Code_Execution/EX2_SPEC.md Sec. 1 (bays 5-6-5 m, storey height 3.3 m, 12 columns + 9 beams,
fixed bases) and Sec. 1.2 (9 design groups: 6 column groups = edge/middle x 3 storeys, 3 beam groups = one per
storey); 05_Drafts/Paper1/02_Methods_EN.md Sec. 2.4.1. Group labels C1-C6, B1-B3 are figure labels defined in
the caption (EN/TR). No data. Run: python make_fig03.py -> Fig03_example1_EN / _TR .png/.svg
"""
from figcommon import *

TXT = {
    "EN": dict(
        leg=["Edge columns (2 members per group)", "Middle columns (2 members per group)",
             "Beams (3 members per group)"],
        st=["storey 1", "storey 2", "storey 3"], sup="Fixed base",
        head="Member groups (9)", fix="fixed support"),
    "TR": dict(
        leg=["Kenar kolonlar (grupta 2 eleman)", "Orta kolonlar (grupta 2 eleman)",
             "Kirişler (grupta 3 eleman)"],
        st=["1. kat", "2. kat", "3. kat"], sup="Ankastre mesnet",
        head="Eleman grupları (9)", fix="ankastre mesnet"),
}
EDGE = ["#08306B", "#2171B5", "#6BAED6"]
MID = ["#7F2704", "#D94801", "#FD8D3C"]
BEAM = ["#00441B", "#238B45", "#74C476"]


def make(lang):
    t = TXT[lang]
    dm = (lambda q: q.replace(".", ",")) if lang == "TR" else (lambda q: q)
    fig = plt.figure(figsize=(W2, 100 * MM))
    ax = fig.add_axes([0.0, 0.0, 0.66, 1.0]); ax.set_aspect("equal"); ax.axis("off")
    xs = [0, 5, 11, 16]; H = 3.3
    lw = 3.4
    # members
    for s in range(3):
        z0, z1 = s * H, (s + 1) * H
        for i, x in enumerate(xs):
            edge = i in (0, 3)
            col = (EDGE if edge else MID)[s]
            ax.plot([x, x], [z0, z1], color=col, lw=lw, solid_capstyle="butt", zorder=3)
            lab = f"C{s + 1}" if edge else f"C{s + 4}"
            dx = -0.28 if i == 0 else (0.28 if i == 3 else 0.28)
            ha = "right" if i == 0 else "left"
            ax.text(x + dx, (z0 + z1) / 2, lab, ha=ha, va="center", fontsize=8.5, color=BLACK,
                    fontweight="bold", zorder=5)
        zb = z1
        for b in range(3):
            ax.plot([xs[b], xs[b + 1]], [zb, zb], color=BEAM[s], lw=lw, solid_capstyle="butt", zorder=4)
            ax.text((xs[b] + xs[b + 1]) / 2, zb + 0.22, f"B{s + 1}", ha="center", va="bottom",
                    fontsize=8.5, color=BLACK, fontweight="bold")
    for x in xs:
        fixed_support(ax, x, 0, s=0.42)
    # dimensions
    yb = -1.45
    for a, b, txt in ((0, 5, "5.0 m"), (5, 11, "6.0 m"), (11, 16, "5.0 m")):
        dim_h(ax, a, b, yb, dm(txt), off=0.12)
    for s in range(3):
        dim_v(ax, 17.5, s * H, (s + 1) * H, dm("3.3 m"), off=0.55, ha="center")
    ax.set_xlim(-2.0, 19.3); ax.set_ylim(-2.4, 11.2)
    # legend panel
    lx = fig.add_axes([0.66, 0.0, 0.34, 1.0]); lx.set_xlim(0, 1); lx.set_ylim(0, 1); lx.axis("off")
    lx.text(0.04, 0.90, t["head"], fontsize=8.5, fontweight="bold", va="center")
    for r, (cols, names, lab) in enumerate(((EDGE, ["C1", "C2", "C3"], t["leg"][0]),
                                            (MID, ["C4", "C5", "C6"], t["leg"][1]),
                                            (BEAM, ["B1", "B2", "B3"], t["leg"][2]))):
        y = 0.76 - r * 0.22
        lx.text(0.04, y + 0.075, lab, fontsize=8, va="center")
        for k in range(3):
            xx = 0.06 + k * 0.30
            lx.plot([xx, xx + 0.07], [y - 0.01, y - 0.01], color=cols[k], lw=3.4, solid_capstyle="butt")
            lx.text(xx + 0.085, y - 0.01, f"{names[k]}", fontsize=8, va="center", color=BLACK, fontweight="bold")
            lx.text(xx, y - 0.07, t["st"][k], fontsize=8, va="center")
    fixed_support(lx, 0.07, 0.10, s=0.025)
    lx.text(0.14, 0.085, t["sup"], fontsize=8, va="center")
    save(fig, "Fig03_example1", lang)


if __name__ == "__main__":
    for l in ("EN", "TR"):
        make(l)
