"""Figure 1: optimisation and re-analysis flow (ETABS is NOT inside the loop).
Sources (text only, no numeric data): 05_Drafts/Paper1/02_Methods_EN.md Sec. 2.3.1 (loop and ETABS role),
Eq. 4 (F_p = C(1+T)^2), Table 3 (10,000 FE upper limit); Ex. 3 pre-design: 03_Code_Execution/PREDESIGN_PROTOCOL.md.
Run: python make_fig01.py   -> Fig01_workflow_EN/TR .png/.svg
"""
from figcommon import *

TXT = {
 "EN": dict(
  frame="Optimisation loop (ETABS is not called): one FE per design vector",
  a="Design vector x\n(integer indices)\nb, h per group;\nconcrete class;\nfibre type, dose",
  b="Model and analysis\nauthors' 3-D beam\nFE solver (VB.NET);\nall load combinations",
  c="Member design\nACI 318M-14;\nfib MC2010 (fibre);\ncapacity design\n(Example 3)",
  d="Cost and penalty\nconstraints g,\ncost C(x);\nF$_p$ = C(1 + T)$^2$\n(Eq. 4)",
  e="Search algorithm\nABC, BBO or TSA\n(Figure 2);\nnew design\nvectors",
  etabs_in="ETABS models of the examples, built once\nthrough OAPI and read by the FE solver",
  pre="Pre-design (Example 3 only): initial\ndesign for the search; its FEs are counted",
  loop="Same FE counter, bounds and penalty for all methods; upper limit 10,000 FE",
  best="Best design of each run\n(cost, constraints satisfied)",
  etabs="ETABS-OAPI re-analysis of the\nselected designs (not part of the loop)",
  ver="Design capacity ratios\nread from ETABS; compared\nwith the FE solver",
  after="After the optimisation: ETABS is used only to re-analyse the selected designs",
 ),
 "TR": dict(
  frame="Optimizasyon döngüsü (ETABS çağrılmaz): vektör başına bir FD",
  a="Tasarım vektörü x\n(tamsayı indisler)\ngrup başına b, h;\nbeton sınıfı;\nlif tipi, dozu",
  b="Model ve analiz\nyazarların 3B çubuk\nSE çözücüsü (VB.NET);\ntüm yük birleşimleri",
  c="Eleman tasarımı\nACI 318M-14;\nfib MC2010 (lif);\nkapasite tasarımı\n(Örnek 3)",
  d="Maliyet ve ceza\nkısıtlar g,\nmaliyet C(x);\nF$_p$ = C(1 + T)$^2$\n(Denk. 4)",
  e="Arama algoritması\nYAKO, BTO veya\nATO (Şekil 2);\nyeni tasarım\nvektörleri",
  etabs_in="Örneklerin ETABS modelleri; OAPI ile bir kez\nkurulur, SE çözücüsü tarafından okunur",
  pre="Ön tasarım (yalnız Örnek 3): aramanın\nbaşlangıç tasarımı; FD'leri sayılır",
  loop="Tüm yöntemlerde aynı FD sayacı, sınırlar ve ceza; üst sınır 10 000 FD",
  best="Her koşunun en iyi tasarımı\n(maliyet, kısıtlar sağlanıyor)",
  etabs="Seçilen tasarımların ETABS-OAPI ile\nyeniden analizi (döngünün parçası değil)",
  ver="Tasarım kapasite oranları\nETABS'ten okunur; SE\nçözücüsüyle karşılaştırılır",
  after="Optimizasyondan sonra: ETABS yalnız seçilen tasarımların yeniden analizinde kullanılır",
 ),
}


FE_FILL, ET_FILL = "#d6ebf8", "#fbe6b8"


def make(lang):
    t = TXT[lang]
    fig = plt.figure(figsize=(W2, 98 * MM))
    ax = fig.add_axes([0, 0, 1, 1]); ax.set_xlim(0, 1); ax.set_ylim(0, 1); ax.axis("off")
    # loop frame
    ax.add_patch(FancyBboxPatch((0.01, 0.34), 0.98, 0.47, boxstyle="round,pad=0,rounding_size=0.015",
                                fc="none", ec=BLACK, lw=1.0, ls=(0, (5, 3)), zorder=1))
    ax.text(0.33, 0.785, t["frame"], fontsize=8, fontweight="bold", va="center", ha="left")
    xs = [0.02 + i * 0.1975 for i in range(5)]
    y0, h = 0.44, 0.27
    for x, k in zip(xs, "abcde"):
        box(ax, x, y0, 0.17, h, t[k], fc=FE_FILL, fs=8)
    for i in range(4):
        arrow(ax, (xs[i] + 0.17, y0 + h / 2), (xs[i + 1], y0 + h / 2))
    # return arrow E -> A
    yr = 0.395
    ax.plot([0.88, 0.88], [y0, yr], color=BLACK, lw=1.0, zorder=2)
    ax.plot([0.88, 0.105], [yr, yr], color=BLACK, lw=1.0, zorder=2)
    arrow(ax, (0.105, yr), (0.105, y0))
    ax.text(0.49, 0.363, t["loop"], fontsize=8, ha="center", va="center")
    # inputs above
    box(ax, 0.12, 0.865, 0.36, 0.11, t["etabs_in"], fc=ET_FILL, ls=(0, (4, 2)), fs=8)
    arrow(ax, (0.30, 0.865), (xs[1] + 0.085, y0 + h), ls=(0, (4, 2)))
    box(ax, 0.55, 0.865, 0.43, 0.11, t["pre"], fc="white", ls=(0, (1, 2)), fs=8)
    arrow(ax, (0.90, 0.865), (xs[4] + 0.085, y0 + h), ls=(0, (1, 2)))
    # exit to best design
    arrow(ax, (0.955, y0), (0.955, 0.27))
    box(ax, 0.66, 0.15, 0.32, 0.12, t["best"], fc=FE_FILL, fs=8)
    box(ax, 0.27, 0.15, 0.34, 0.12, t["etabs"], fc=ET_FILL, ls=(0, (4, 2)), fs=8, bold=False)
    box(ax, 0.01, 0.15, 0.21, 0.12, t["ver"], fc=ET_FILL, ls=(0, (4, 2)), fs=8)
    arrow(ax, (0.66, 0.21), (0.61, 0.21))
    arrow(ax, (0.27, 0.21), (0.22, 0.21))
    ax.text(0.5, 0.055, t["after"], fontsize=8, ha="center", va="center", style="italic")
    save(fig, "Fig01_workflow", lang)


if __name__ == "__main__":
    for l in ("EN", "TR"):
        make(l)
