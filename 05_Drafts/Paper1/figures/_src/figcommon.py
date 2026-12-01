"""Common helpers for the Paper 1 figures (matplotlib only; no external data).
Widths: Structures single column 90 mm, double column 190 mm. Minimum text 8 pt at final size.
Palette: Okabe-Ito (colour-blind safe); every group is also identified by a text label and by
line style / lightness so that the figures stay readable in grey scale.
"""
import os
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch, FancyArrowPatch, Polygon

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.abspath(os.path.join(HERE, ".."))
MM = 1 / 25.4
W1, W2 = 90 * MM, 190 * MM

# Okabe-Ito
BLUE, ORANGE, GREEN, VERMILION = "#0072B2", "#E69F00", "#009E73", "#D55E00"
SKY, PINK, YELLOW, BLACK = "#56B4E9", "#CC79A7", "#F0E442", "#000000"
GREY, LGREY, DGREY = "#8c8c8c", "#e6e6e6", "#404040"

plt.rcParams.update({
    "font.family": "sans-serif",
    "font.sans-serif": ["Arial", "Liberation Sans", "DejaVu Sans"],
    "font.size": 8.5, "axes.labelsize": 8.5, "xtick.labelsize": 8, "ytick.labelsize": 8,
    "legend.fontsize": 8, "axes.linewidth": 0.7, "svg.fonttype": "path",
    "savefig.dpi": 300, "figure.dpi": 100,
})


def save(fig, stem, lang):
    """Write <stem>_<LANG>.png (300 dpi) and .svg into figures/."""
    for ext in ("png", "svg"):
        p = os.path.join(OUT, f"{stem}_{lang}.{ext}")
        fig.savefig(p, format=ext, dpi=300, facecolor="white")
        print("wrote", os.path.basename(p))
    plt.close(fig)


def box(ax, x, y, w, h, text, fc="white", ec=BLACK, lw=0.9, fs=8.5, ls="-", bold=False,
        va="center", ha="center", r=0.012, tcolor=BLACK, z=3):
    p = FancyBboxPatch((x, y), w, h, boxstyle=f"round,pad=0,rounding_size={r}",
                       fc=fc, ec=ec, lw=lw, ls=ls, zorder=z)
    ax.add_patch(p)
    tx = x + w / 2 if ha == "center" else x + 0.008
    ax.text(tx, y + h / 2 if va == "center" else y + h - 0.008, text, ha=ha, va=va,
            fontsize=fs, fontweight="bold" if bold else "normal", color=tcolor,
            zorder=z + 1, linespacing=1.15)
    return p


def arrow(ax, p0, p1, lw=1.0, ls="-", color=BLACK, rad=0.0, ms=8, z=2):
    a = FancyArrowPatch(p0, p1, arrowstyle="-|>", mutation_scale=ms, lw=lw, ls=ls,
                        color=color, connectionstyle=f"arc3,rad={rad}", zorder=z,
                        shrinkA=0, shrinkB=0)
    ax.add_patch(a)
    return a


def fixed_support(ax, x, y, s=0.35, color=BLACK, lw=0.8):
    """Fixed (clamped) base: ground line with hatch below point (x, y)."""
    ax.plot([x - s, x + s], [y, y], color=color, lw=lw + 0.4, zorder=6, solid_capstyle="butt")
    for k in range(5):
        xx = x - s + k * (2 * s / 4)
        ax.plot([xx, xx - s * 0.45], [y, y - s * 0.55], color=color, lw=lw * 0.8, zorder=6)


def dim_h(ax, x0, x1, y, text, off=0.0, fs=8, tick=0.12, color=DGREY):
    ax.annotate("", xy=(x0, y), xytext=(x1, y),
                arrowprops=dict(arrowstyle="<|-|>", color=color, lw=0.7, mutation_scale=6,
                                shrinkA=0, shrinkB=0))
    ax.text((x0 + x1) / 2, y + off, text, ha="center", va="bottom", fontsize=fs, color=color)


def dim_v(ax, x, y0, y1, text, off=0.0, fs=8, color=DGREY, ha="right"):
    ax.annotate("", xy=(x, y0), xytext=(x, y1),
                arrowprops=dict(arrowstyle="<|-|>", color=color, lw=0.7, mutation_scale=6,
                                shrinkA=0, shrinkB=0))
    ax.text(x + off, (y0 + y1) / 2, text, ha=ha, va="center", fontsize=fs, color=color,
            rotation=90)


def oblique(x, y, z, ky=0.5, ang=30.0):
    """Cabinet-type oblique projection (x right, z up, y receding up-right)."""
    import math
    a = math.radians(ang)
    return x + ky * y * math.cos(a), z + ky * y * math.sin(a)
