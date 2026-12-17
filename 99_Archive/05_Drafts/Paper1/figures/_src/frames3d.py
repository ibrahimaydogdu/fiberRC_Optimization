"""Shared oblique-projection helpers for the 3-D frame schematics (Figures 4 and 5). No data."""
from figcommon import *

KY, ANG = 0.5, 30.0


def P(x, y, z):
    return oblique(x, y, z, KY, ANG)


def seg(ax, a, b, color, lw=2.6, ls="-", z=3):
    (x0, y0), (x1, y1) = P(*a), P(*b)
    ax.plot([x0, x1], [y0, y1], color=color, lw=lw, ls=ls, solid_capstyle="butt", zorder=z)


def tag(ax, a, b, text, fs=8, z=9):
    (x0, y0), (x1, y1) = P(*a), P(*b)
    ax.text((x0 + x1) / 2, (y0 + y1) / 2, text, ha="center", va="center", fontsize=fs,
            fontweight="bold", color=BLACK, zorder=z,
            bbox=dict(boxstyle="round,pad=0.14", fc="white", ec="none", alpha=0.92))


def base_marks(ax, pts):
    for (x, y) in pts:
        px, py = P(x, y, 0)
        ax.plot([px], [py], marker="s", ms=4.2, color=BLACK, zorder=8)


def dim3(ax, a, b, text, off=(0, 0), fs=8, rot=0.0, color=DGREY):
    (x0, y0), (x1, y1) = P(*a), P(*b)
    ax.annotate("", xy=(x0, y0), xytext=(x1, y1),
                arrowprops=dict(arrowstyle="<|-|>", color=color, lw=0.7, mutation_scale=6,
                                shrinkA=0, shrinkB=0))
    ax.text((x0 + x1) / 2 + off[0], (y0 + y1) / 2 + off[1], text, ha="center", va="center",
            fontsize=fs, color=color, rotation=rot, rotation_mode="anchor")
