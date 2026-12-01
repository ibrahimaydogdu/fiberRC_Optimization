"""Figures 6 and 7: EMPTY TEMPLATES (axes, labels only). NO DATA is plotted: results are not yet approved.
Fig 6 data (later): 04_Results/fibre_breakeven/fibre_breakeven.csv (+ .md); gate: Critic (Results 3.2.3).
Fig 7 data (later): 04_Results/phase2/ and 04_Results/phase3/ run files, 04_Results/phase2_stats.md,
04_Results/phase3_stats.md, 04_Results/phase3/maxfe_decision_20k.txt; gates: Critic + IA (Results 3.4.2).
See figures/PENDING_RESULTS_FIGS.md. Run: python make_fig06_07_templates.py
-> Fig06_fibre_threshold_TEMPLATE_EN/TR, Fig07_cost_vs_FE_TEMPLATE_EN/TR (.png/.svg)
"""
from figcommon import *

TXT = {
    "EN": dict(
        f6_x="Beam group / section of the best plain solution", f6_y="Fibre unit price threshold (TL/kg)",
        f6_ref="main scenario price 90 TL/kg", pend="RESULT PENDING",
        f7_x="Function evaluations (FE, pre-design FEs included)", f7_y="Median best cost (TL)",
        f7a="(a) 30 runs, up to 10,000 FE", f7b="(b) control points, 10 runs",
        f7b_x="FE (control points)"),
    "TR": dict(
        f6_x="En iyi lifsiz çözümün kiriş grubu / kesiti", f6_y="Lif birim fiyat eşiği (TL/kg)",
        f6_ref="ana senaryo fiyatı 90 TL/kg", pend="SONUÇ BEKLENİYOR",
        f7_x="Fonksiyon değerlendirmesi (FD, ön tasarım FD'leri dahil)", f7_y="Ortanca en iyi maliyet (TL)",
        f7a="(a) 30 koşu, 10 000 FD'ye kadar", f7b="(b) kontrol noktaları, 10 koşu",
        f7b_x="FD (kontrol noktaları)"),
}


def stamp(ax, text):
    ax.text(0.5, 0.5, text, transform=ax.transAxes, ha="center", va="center", fontsize=14,
            color="#b0b0b0", fontweight="bold", rotation=20, zorder=1)


def make(lang):
    t = TXT[lang]
    # Figure 6 (single column)
    fig, ax = plt.subplots(figsize=(W1, 70 * MM))
    fig.subplots_adjust(left=0.2, right=0.97, top=0.95, bottom=0.2)
    ax.set_xlabel(t["f6_x"]); ax.set_ylabel(t["f6_y"])
    ax.set_xlim(0, 1); ax.set_ylim(0, 1); ax.set_xticks([]); ax.set_yticks([0, 0.5, 1.0]); ax.set_yticklabels(["", "", ""])
    stamp(ax, t["pend"])
    save(fig, "Fig06_fibre_threshold_TEMPLATE", lang)
    # Figure 7 (double column, two panels; control points are NOT drawn in panel (a))
    fig, (a, b) = plt.subplots(1, 2, figsize=(W2, 75 * MM), gridspec_kw=dict(width_ratios=[2.2, 1]))
    fig.subplots_adjust(left=0.09, right=0.985, top=0.9, bottom=0.2, wspace=0.28)
    a.set_xlim(0, 10000); a.set_xticks([0, 2000, 4000, 6000, 8000, 10000])
    a.set_xticklabels(["0", "2,000", "4,000", "6,000", "8,000", "10,000"] if lang == "EN"
                      else ["0", "2 000", "4 000", "6 000", "8 000", "10 000"])
    a.set_yticks([0, 0.5, 1]); a.set_yticklabels(["", "", ""]); a.set_ylim(0, 1)
    a.set_xlabel(t["f7_x"]); a.set_ylabel(t["f7_y"]); a.set_title(t["f7a"], fontsize=8.5, loc="left")
    b.set_xlim(0, 1); b.set_ylim(0, 1)
    b.set_xticks([0.2, 0.5, 0.8])
    b.set_xticklabels(["10,000", "20,000", "30,000"] if lang == "EN" else ["10 000", "20 000", "30 000"])
    b.set_yticks([0, 0.5, 1]); b.set_yticklabels(["", "", ""])
    b.set_xlabel(t["f7b_x"]); b.set_title(t["f7b"], fontsize=8.5, loc="left")
    stamp(a, t["pend"]); stamp(b, t["pend"])
    save(fig, "Fig07_cost_vs_FE_TEMPLATE", lang)


if __name__ == "__main__":
    for l in ("EN", "TR"):
        make(l)
