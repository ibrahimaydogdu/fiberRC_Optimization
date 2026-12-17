"""Figure 2: flow of the three algorithms side by side (EN: ABC/BBO/TSA; TR: YAKO/BTO/ATO).
Source (read-only): 03_Code_Execution/program_work/FemRcModel/Optimizers.vb  (Abc, Bbo, Tsa);
parameters from 05_Drafts/Paper1/02_Methods_EN.md Table 3 (population 100/100/20, trial limit 50,
mutation 0.1, search tendency 0.5, 2-5 seeds per tree = 10-25 % of 20, 10,000 FE upper limit).
Main series: ABC one random dimension per move; BBO and TSA all dimensions per move.
Run: python make_fig02.py -> Fig02_algorithms_EN / _TR .png/.svg
"""
from figcommon import *

NAMES = {"EN": ("ABC", "BBO", "TSA"), "TR": ("YAKO", "BTO", "ATO")}
TXT = {
    "EN": dict(
        init=["Initial population:\n100 food sources\n(random; Example 3:\none source is the\npre-design)",
              "Initial population:\n100 habitats\n(random; Example 3:\none habitat is the\npre-design)",
              "Initial population:\n20 trees\n(random; Example 3:\none tree is the\npre-design)"],
        steps=[
            ["Employed bees: each source\nchanges one random dimension\nusing a neighbour source;\ngreedy selection",
             "Onlooker bees: sources chosen\nin proportion to fitness; same\nmove and greedy selection",
             "Scout: source with the largest\ntrial counter above 50 is\nreplaced by a random vector"],
            ["Rank habitats by cost;\nemigration $\\mu_i$ = (N - i)/N,\nimmigration $\\lambda_i$ = 1 - $\\mu_i$",
             "Each dimension: with probability\n$\\lambda_i$ copy the value of a habitat\nchosen by roulette on $\\mu$",
             "Uniform-reset mutation\n(probability 0.1);\ngreedy replacement"],
            ["Best tree of the population\nis found",
             "Each tree makes 2-5 seeds; each\ndimension moves towards the best\ntree (probability 0.5), else towards\na random tree",
             "Best seed replaces its tree\nif it has lower penalised cost"]],
        stop="FE count < 10,000?",
        yes="yes", no="no",
        end="Best design found\n(stop at the FE limit)",
        common="Common to all methods: integer design vectors, bounds, penalised cost $F_p$ (Eq. 4), FE counter, greedy selection",
    ),
    "TR": dict(
        init=["Başlangıç popülasyonu:\n100 besin kaynağı\n(rastgele; Örnek 3:\nbir üye ön tasarım)",
              "Başlangıç popülasyonu:\n100 habitat\n(rastgele; Örnek 3:\nbir üye ön tasarım)",
              "Başlangıç popülasyonu:\n20 ağaç\n(rastgele; Örnek 3:\nbir üye ön tasarım)"],
        steps=[
            ["İşçi arılar: her kaynak komşu\nkaynağı kullanarak bir rastgele\nboyutu değiştirir;\naçgözlü seçim",
             "Gözcü arılar: kaynaklar uygunlukla\norantılı seçilir; aynı hamle ve\naçgözlü seçim",
             "Kâşif: deneme sayacı 50'yi aşan\nen yüksek sayaçlı kaynak\nrastgele vektörle değişir"],
            ["Habitatlar maliyete göre sıralanır;\nçıkış $\\mu_i$ = (N - i)/N,\ngiriş $\\lambda_i$ = 1 - $\\mu_i$",
             "Her boyut: $\\lambda_i$ olasılığıyla, $\\mu$\nüzerinde rulet ile seçilen\nhabitatın değeri alınır",
             "Düzgün sıfırlama mutasyonu\n(olasılık 0,1);\naçgözlü yer değiştirme"],
            ["Popülasyonun en iyi ağacı\nbulunur",
             "Her ağaç 2-5 tohum üretir; her boyut\n0,5 olasılıkla en iyi ağaca, aksi\nhâlde rastgele bir ağaca doğru\nilerler",
             "En iyi tohum, cezalı maliyeti\ndüşükse ağacın yerini alır"]],
        stop="FD sayısı < 10 000?",
        yes="evet", no="hayır",
        end="Bulunan en iyi tasarım\n(FD sınırında durur)",
        common="Tüm yöntemlerde ortak: tamsayı tasarım vektörleri, sınırlar, cezalı maliyet $F_p$ (Denk. 4), FD sayacı, açgözlü seçim",
    ),
}
COLS = [SKY, "#f2c76e", "#8fd3b8"]
COLS = ["#cfe6f5", "#fbe3b0", "#cdeede"]


def make(lang):
    t = TXT[lang]
    fig = plt.figure(figsize=(W2, 128 * MM))
    ax = fig.add_axes([0, 0, 1, 1]); ax.set_xlim(0, 1); ax.set_ylim(0, 1); ax.axis("off")
    cw, gap = 0.28, 0.05
    for c in range(3):
        x = 0.045 + c * (cw + gap)
        cx = x + cw / 2
        ax.text(cx, 0.965, NAMES[lang][c], ha="center", va="center", fontsize=10, fontweight="bold")
        ys = [0.795, 0.585, 0.40, 0.215]
        hs = [0.135, 0.15, 0.145, 0.13]
        ys = [0.80, 0.60, 0.425, 0.25]
        hs = [0.125, 0.155, 0.15, 0.13]
        # initial population
        box(ax, x, 0.805, cw, 0.125, t["init"][c], fc="white", fs=8)
        yy = 0.805
        boxes = []
        step_y = [0.615, 0.43, 0.245]
        step_h = [0.15, 0.15, 0.135]
        arrow(ax, (cx, 0.805), (cx, 0.765))
        step_y = [0.620, 0.440, 0.265]
        step_h = [0.14, 0.14, 0.14]
        for k in range(3):
            box(ax, x, step_y[k], cw, step_h[k], t["steps"][c][k], fc=COLS[c], fs=8)
            if k < 2:
                arrow(ax, (cx, step_y[k]), (cx, step_y[k + 1] + step_h[k + 1]))
        # decision box
        dy = 0.135
        arrow(ax, (cx, step_y[2]), (cx, dy + 0.075))
        box(ax, x + 0.04, dy, cw - 0.08, 0.075, t["stop"], fc="white", fs=8, r=0.03)
        # loop back (no) on left side
        lx = x - 0.022
        ax.plot([x + 0.04, lx, lx], [dy + 0.0375, dy + 0.0375, 0.765 + 0.0], color=BLACK, lw=0.9, zorder=2)
        arrow(ax, (lx, 0.765), (cx - 0.0001, 0.765), lw=0.9)
        ax.text(lx + 0.005, dy + 0.045, t["yes"], fontsize=8, ha="left", va="bottom")
        # exit
        arrow(ax, (cx, dy), (cx, 0.075))
        ax.text(cx + 0.01, dy - 0.02, t["no"], fontsize=8, ha="left", va="center")
        box(ax, x + 0.02, 0.01, cw - 0.04, 0.065, t["end"], fc="white", fs=8)
    ax.text(0.5, 0.0, "", fontsize=8)
    save(fig, "Fig02_algorithms", lang)


if __name__ == "__main__":
    for l in ("EN", "TR"):
        make(l)
