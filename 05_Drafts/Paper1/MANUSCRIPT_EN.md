---
title: "Cost optimisation of reinforced concrete frames with steel fibre reinforced beams: a metaheuristic search with ETABS-OAPI re-analysis"
---

[✱ The title is a proposal (shortened, 2026-12-02); the final title is the authors' decision.]

**Abstract**

Whether steel fibres lower the cost of a reinforced concrete frame depends on the section dimensions, the concrete class, the fibre dose and the unit prices, so the question is under which conditions a fibre is selected. This study formulates the cost minimisation of frames with plain and steel fibre reinforced concrete (SFRC) beams as a discrete optimisation problem in which the fibre type and dose are design variables; the fibre scenario contains the plain design as the zero dose. The other variables are the section dimensions and concrete classes of beam and column groups; longitudinal reinforcement and stirrups are derived from the design. Section capacities follow ACI 318-14, and the fibre contribution follows fib Model Code 2010 with residual flexural strengths supplied by the fibre manufacturer. The cost includes concrete, formwork, reinforcement and fibre at the 2026 official Turkish unit prices. The optimisation loop runs in a finite element solver written by the authors; ETABS-OAPI is used to create the models and to re-analyse selected designs. The artificial bee colony (ABC), biogeography-based optimisation (BBO) and tree-seed algorithm (TSA) are run as independent searches under the same budget, section pool and penalty. The examples are a two-dimensional three-storey frame with 21 members under gravity load, a three-dimensional two-storey frame with 42 members under gravity and wind load, and a three-dimensional four-storey residential frame with 116 members under earthquake load (TBDY-2018). [RESULT PENDING: the optimisation of the 42-member example (Example 2) depends on a campaign that has not been run; until it is completed the abstract states two optimised examples and one model with ETABS records.] Statistics use independent runs, the Mann-Whitney U test with Holm correction and the Vargha-Delaney effect size. [RESULT PENDING: cost comparison of plain and fibre scenarios; source 04_Results/ex2_stats_campaign4.md, 04_Results/phase3_stats.md; gates V3 ETABS, S2, Critic, IA.] [RESULT PENDING: ETABS re-analysis outcome; source 04_Results/ex1_v3/, 04_Results/ex2/v3_etabs/, 04_Results/ex3/v3a/; gates V3, Critic, IA.]

**Keywords:** steel fibre reinforced concrete; frame optimisation; metaheuristics; ETABS OAPI; ACI 318-14; fib Model Code 2010; cost minimisation


<!--
DURUM: TASLAK (2026-12-01), Literature Analyst + Academic Stylist. Numaralama: bu bölüm denklem/çizelge/şekil içermez; Yöntem (2.x) numaralarına dokunulmaz.
Atıf kuralı: yalnız REFERENCES_ALL.md'de DOĞRULANDI/KISMEN olan kaynaklar. Her cümlenin kaynak dayanağı 01_Literature/LITERATURE_REVIEW_NOTES.md'de.
Paragraf eşleşmesi: 01_Introduction_TR.md ile birebir (9 paragraf).
-->

# 1. Introduction

Kaveh and Sabzi (2011) define the cost of a reinforced concrete (RC) planar frame as the sum of the concrete, formwork and reinforcing-steel costs of all members, and minimise it over discrete member sizes under ACI 318-08. Cost minimisation of RC frames has since been approached with genetic algorithms (Rajeev & Krishnamoorthy, 1998; Camp et al., 2003; Govindaraj & Ramasamy, 2007), simulated annealing (Paya et al., 2008), harmony search (Akin & Saka, 2015), big bang-big crunch (Camp & Huq, 2013) and the artificial bee colony algorithm (Tapao & Cheerarot, 2017). In Kaveh and Sabzi (2011) the design variables are discrete member sizes and the constraints follow the design code.

Negrin and Chagoyén (2022) observe that most RC optimisation studies deal with isolated elements or plane frames and that three-dimensional RC buildings are rarely studied; they optimise a three-dimensional frame with biogeography-based optimisation for cost, embodied energy and CO₂ emissions. Duysak et al. (2023) optimise a two-dimensional RC frame with the flower pollination algorithm. Three recent studies couple the optimiser to an analysis program. Maguiña Molina and Olarte Navarro (2026) link genetic and particle swarm algorithms to ETABS through the CSi API for three-dimensional frames, that is, ETABS runs inside their optimisation loop; Güldal et al. (2026) apply the Jaya and Rao algorithms with a matrix displacement analysis; and Phan and Phan (2026) develop a Python program that links the Jaya algorithm and a genetic algorithm to ETABS through the ETABS-OAPI to minimise the concrete and reinforcement cost of three- and six-storey three-dimensional RC frames designed to TCVN 5574:2018. Coupling an optimiser to ETABS is therefore established; in the abstracts and titles we read, and in the full text of Phan and Phan (2026), none of these studies treats the fibre as a design variable.

ACI 318M-14 states in its commentary that "the Code only addresses the use of discontinuous deformed steel fibers in resisting shear" (ACI Committee 318, 2014, R26.4.2.1(a)(11)), so the flexural contribution of steel fibres in beams has to be taken from another document. The fib Model Code 2010 provides it through the residual flexural tensile strengths $f_{R1k}$ and $f_{R3k}$, which are obtained from three-point bending tests of notched prisms at crack mouth opening displacements (CMOD) of 0.5 mm and 2.5 mm (fib, 2012a; European Committee for Standardization [CEN], 2007). The same document allows fibres to substitute conventional reinforcement at the ultimate limit state when $f_{R1k}/f_{Lk} > 0.4$ and $f_{R3k}/f_{R1k} > 0.5$, where $f_{Lk}$ is the characteristic limit of proportionality (fib, 2012a).

Tests on RC beams with steel fibres show that this substitution is not free of side effects. Meda et al. (2012) tested seven full-scale beams with three fibre contents and report that a sufficient amount of fibre moves the failure from concrete crushing to steel rupture, and they discuss the concern that fibres reduce the rotation capacity of RC members. Dancygier and Berkover (2016) measured ductility ratios of fibrous beams with reinforcement ratios below 0.5% that were 50-80% lower than those of the control beams without fibres. In two-span beams with 30 or 60 kg/m³ of steel fibres, Mahmood et al. (2018) recorded higher load capacity, more cracks at a smaller spacing and sufficient rotation for moment redistribution. Narrower and more closely spaced cracks in RC members with steel fibres were also reported by Tiberti et al. (2015), and Pająk and Wandzik (2021) tested the partial replacement of longitudinal bars with recycled steel fibres. The ductility of lightly reinforced shallow SFRC beams was examined by Nogales et al. (2025) and, in the framework of Model Code 2020, by Colombo et al. (2023).

Analytical flexural models for steel fibre reinforced concrete (SFRC) with and without steel bars exist (van Zijl & Mbewe, 2013; de Montaignac et al., 2012), but their accuracy is not uniform. Foster and Parvez (2019) note that numerous models have been developed for the strength contribution of steel fibres in RC beams, whereas little work has been done on their reliability. For a design optimisation this means that the fibre term enters the capacity calculation together with a model uncertainty, and the capacity check has to be reproducible in a design program that engineers use.

Whether fibres reduce the total cost of a frame is also an economic question. At the 2026 unit prices of the Ministry of Environment, Urbanisation and Climate Change (ÇŞİDB, 2026), 30 kg/m³ of hooked-end steel fibre at 90 TL/kg costs 2,700 TL per m³ of concrete, which equals 74% of the unit price of C30/37 concrete (3,649.35 TL/m³). Fibres can lower the reinforcement mass, the stirrup demand or the beam depth in tests; whether they do so in a frame is what this study tests, and the possible savings have to be weighed against that cost. In a frame the balance depends on more than the beam: a change in beam stiffness redistributes the member forces, changes the storey drift and alters the demand on the columns. The balance has therefore to be searched at frame level, under the same constraints for the plain and the fibre design. The question of this paper is accordingly not whether fibre is economical in general but under which price and design conditions a fibre is selected.

We searched for studies that optimise frames with fibre-containing concrete (Section S5 of the Supplementary Material). Gencturk (2013) compares RC and engineered cementitious composite (ECC) frames in an optimisation framework with life-cycle cost, and the cementitious composite there is not steel-fibre concrete. Mendiburu Alván et al. (2024) apply simulated annealing to a single-bay, single-storey SFRC portal frame, report an optimum fibre dosage of 20 kg/m³ and check the design in ETABS. The fib Model Code 2010 itself appears in frame optimisation for conventional RC seismic design (Mergos, 2017). Among the records examined (mainly at title level) in this limited search, we did not find a study that includes beams with steel fibre type and dosage among the discrete design variables of multi-storey frames, with design capacities following the fib Model Code 2010, and compares the result with a plain RC design obtained under the same catalogue, constraints and penalty.

This study develops such a framework. The design vector contains section dimensions and concrete grades for beam and column groups and, in the fibre scenario, a fibre type and dosage per beam group, with zero dosage standing for plain concrete. Section capacities follow ACI 318-14, and the fibre contribution in beams follows the fib Model Code 2010 with residual strengths supplied by the fibre manufacturer. The frame analysis runs in a finite element solver inside the optimisation loop. ETABS is not part of the loop: the models are created in ETABS through its open application programming interface (OAPI) so that the solver can read them, and selected designs are re-analysed in ETABS. This differs from Maguiña Molina and Olarte Navarro (2026), who run ETABS inside the loop. The cost function consists of concrete, formwork, reinforcement and fibre costs at the 2026 ÇŞİDB unit prices. The artificial bee colony (Karaboga, 2005; Karaboga & Başturk, 2007), biogeography-based optimisation (Simon, 2008) and tree-seed (Kiran, 2015) algorithms are used as independent searches; the range of their results is reported.

Three frames of increasing size are examined: a two-dimensional three-storey frame with 21 members under gravity loading (Example 1), a three-dimensional two-storey frame with 42 members under gravity and wind loading (Example 2) and a three-dimensional four-storey residential frame with 116 members under earthquake loading (Example 3). [RESULT PENDING: the optimisation of Example 2 depends on a campaign that has not been run; if it is not completed, the optimisation claim covers Examples 1 and 3, and Example 2 is reported as a model with ETABS records (IA decision 2026-12-01).] The plain and the fibre scenario are run under identical conditions in each optimised example, and selected designs are re-analysed in ETABS.


# 2. Materials and Methods

## 2.1 Problem definition

The algorithm developed in this study aims to determine the discrete design variables that minimise the total cost of steel fibre reinforced concrete (SFRC) beam frames and plain reinforced concrete frames. The plain and the fibre scenario share the same base section catalogue, the same constraints and the same penalty function. In the fibre scenario, a fibre type and a fibre dosage per beam group are added to the design parameters of the plain scenario; a dosage of zero corresponds to a plain (standard) reinforced concrete beam.

The objective function is the sum of the concrete, formwork, reinforcement and fibre costs of the frame (Eq. 1). Concrete volume and formwork area follow from the clear member length between member axes, and reinforcement mass from the axis length. For beams the formwork area is $(b + 2(h - t_s))L$ with the slab thickness $t_s$ deducted in Example 3 and $(b + 2h)L$ without deduction in Examples 1 and 2; for columns it is $2(b + h)L$ from the perimeter. Slab concrete and slab reinforcement are not design variables and are not included in the cost.

$$
C(\mathbf{x}) = \sum_{i}\left[V_i\,p_{c}(f'_{c,i}) + A_{f,i}\,p_{f} + m_{s,i}\,p_{s} + w_{fib,i}\,V_i\,p_{fib}\right]
$$

In Eq. 1, $\mathbf{x}$ is the design vector, $V_i$ the concrete volume of member $i$ (m³), $p_c$ the unit price that depends on the concrete class (TL/m³), $A_{f,i}$ the formwork area (m²), $p_f$ the formwork unit price (TL/m²), $m_{s,i}$ the mass of longitudinal and transverse reinforcement (kg), $p_s$ the sum of the material and labour price of reinforcement (TL/kg), $w_{fib,i}$ the fibre dosage (kg/m³) and $p_{fib}$ the fibre unit price (TL/kg). The fibre term applies only to beam design. The unit prices of the main scenario are given in Table 1 in Turkish lira (TL) and are not changed within a run series; price sensitivity is given in the Supplementary Material.

Table: Unit prices used in the cost calculation (ÇŞİDB 2026 price list, January 2026; TL)

| Item | Item code | Unit | Price |
|:---|:---|:---|---:|
| In-place concrete C25/30 | 15.150.1005 | TL/m³ | 3,524.35 |
| In-place concrete C30/37 (pump and placing included) | 15.150.1006 | TL/m³ | 3,649.35 |
| In-place concrete C35/45 | 15.150.1007 | TL/m³ | 3,836.85 |
| In-place concrete C40/50 | 15.150.1008 | TL/m³ | 3,961.85 |
| Reinforcement material (ribbed, Ø8-32) | 10.130.1704, 1705 | TL/kg | 24.20 |
| Reinforcement labour Ø8-12 | 15.160.1003 | TL/tonne | 46,482.43 |
| Reinforcement labour Ø14-28 | 15.160.1004 | TL/tonne | 44,681.18 |
| Reinforcement, material plus labour, Ø8-12 (derived: 24.20 + 46.48) | derived | TL/kg | 70.68 |
| Reinforcement, material plus labour, Ø14-28 (derived: 24.20 + 44.68) | derived | TL/kg | 68.88 |
| Timber plane-surface formwork | 15.180.1002 | TL/m² | 873.03 |
| Steel fibre (glued, hooked ends, 0.90 × 60 mm) | 10.300.4014 | TL/kg | 90.00 |

The prices are taken from the 2026 unit price list of the Ministry of Environment, Urbanisation and Climate Change (ÇŞİDB, 2026). The reinforcement cost is the sum of the material price and the diameter-dependent labour price; stirrups are priced in the Ø8-12 class and longitudinal bars in the Ø14-28 class. In fibre concrete only the fibre cost is added, and the concrete price is the same as for plain concrete because the list has no separate difference item for fibre concrete. In the main scenario the fibre price is 90 TL/kg; other price points, including fibre and labour price points, are given in the Supplementary Material.

The design variables consist of geometric variables (the section dimensions $b$ and $h$ for column groups; the web width $b_w$ and the depth $h$ for beam groups) and material variables (the concrete class and, for beams, the fibre type and the fibre dosage). All design variables are discrete and indexed, so that reinforcement details are not searched as continuous variables: each variable is selected from a section and material catalogue. Members are assigned to design groups, and all members of a group share the same section, material and, for beams, the same fibre definition. The longitudinal reinforcement ratio and the stirrup spacing are not design variables; they are outputs derived from the design rules and the minimum reinforcement conditions (Section 2.2); the derivation steps are given as pseudo-code in the Supplementary Material (Section S7). The pool limits specific to each example are given in Section 2.4.

The number of constraints varies from example to example. The seismic design includes 22 constraint types in nine families (Table 2); the constraint sets of the other examples are given in Table 6. Each constraint is normalised by its demand $D$ and its capacity or limit value $C$ (capacity calculations in Section 2.2), which gives the constraint function of Eq. 2; $g_{ij} \le 0$ means that the constraint is satisfied.

$$
g_{ij} = \frac{D_{ij}}{C_{ij}} - 1
$$

Designs that violate the constraints are penalised by enlarging the objective function. The penalty is computed with Eq. 3: for each constraint type $j$ (22 types in Example 3) the most critical violation at member or group level is taken, and the violations of the types are summed. The penalised objective is given in Eq. 4. A constraint that cannot be computed (NaN) is treated as violated. The multiplicative form keeps the best design unchanged when the currency or scale of the cost changes.

$$
T = \sum_{j} \max\!\left(0,\ \max_{i}\ g_{ij}\right)
$$

$$
F_p(\mathbf{x}) = C(\mathbf{x})\,\bigl(1 + T\bigr)^{2}
$$

The constraint families g4, g7 and g8 of Table 2 rest on the capacity design of the high-ductility frame. The capacity-design chain follows ACI 318M-14 Chapter 18: the beam design shear $V_e$ comes from the probable moment strengths (Eq. 21), the column design shear from the probable strengths of the limiting beams, the strong-column condition from 18.7.3.2 (Eq. 11), the joint shear from 18.8.4 (Eq. 12) and the confinement reinforcement from ACI Table 18.7.5.4. TBDY-2018 is used only for loads, spectrum, dimension and ratio limits, the storey drift limit and the structural system class (high-ductility frame, A11). In all examples the section capacity is computed with ACI 318-14, and the fibre contribution in fibre beams with fib Model Code 2010.

Table: Constraint families of Example 3 (22 constraint types; $g \le 0$ is required for each)

| Family | Constraint | Clause | Limit |
|:---|:---|:---|:---|
| g1 | Smallest column side; axial load limit; $b/h \ge 0.4$; column dimension ≥ 20 $d_b$ (beam bars) | TBDY 7.3.1.1, 7.3.1.2; ACI 18.7.2.1(b), 18.8.2.3 | ≥ 300 mm; $N_d \le 0.40 f_{ck} A_c$ |
| g2 | Column longitudinal reinforcement ratio | TBDY 7.3.2.1 | $1\% \le \rho \le 4\%$ |
| g3 | Column P-M-M radial demand/capacity ratio (including δns and $M_{2,min}$) | ACI 22.4, 6.6.4.5 | ≤ 1 |
| g4 | Column shear: $V_s \le 0.66\sqrt{f'_c}\,b\,d$; cross-tie spacing $h_x$; lower limit of tie spacing | ACI 22.5.1.2, 18.7.5.2(e) | ≤ 1; ≥ 50 mm |
| g5 | Beam dimensions: $b_w$, $h$, $h \le 3.5\,b_w$, $b_w \le h + b_c$ | TBDY 7.4.1.1 | ≥ 250 mm; ≥ 300 mm |
| g6 | Beam tension reinforcement ratio; strain | TBDY 7.4.2.4; ACI 9.3.3.1 | $\rho \le 2\%$; $\varepsilon_t \ge 0.004$ |
| g7 | Beam shear: $V_s \le 0.66\sqrt{f'_c}\,b_w d$; lower limit of confinement-zone stirrup spacing | ACI 22.5.1.2, 18.6.4.4 | ≤ 1; ≥ 50 mm |
| g8 | Strong column-weak beam (Eq. 11); joint shear (Eq. 12) | ACI 18.7.3.2, 18.8.4 | $\Sigma M_{nc} \ge 1.2\,\Sigma M_{nb}$; $V_u \le \phi V_n$ |
| g9 | Interstorey drift (Eq. 24); stability index (Eq. 25) | TBDY 4.9.1; ACI 6.6.4.3 | ≤ 0.008 κ; $Q \le 0.05$ |

The provisions of Chapter 18 for the high-ductility frame are not applied in the examples under gravity and wind loads only (no earthquake load); their dimension and ratio limits are likewise not applied, and the corresponding constraint sets are detailed in Section 2.4.

## 2.2 Design model

### 2.2.1 Plain beams

The flexural strength of plain beams is computed with the sectional assumptions of ACI 318M-14 (ACI Committee 318, 2014): plane sections remain plane, the concrete compressive strain is limited to 0.003, the tensile strength of concrete is neglected and the compression zone is an equivalent rectangular block with stress $0.85 f'_c$. The strength reduction factor is taken from ACI Table 21.2.2 as a function of the net tensile strain, and beams must satisfy $\varepsilon_t \ge 0.004$. The concrete modulus is given by Eq. 5 and the reinforcement modulus is 200 GPa. Shear strength is the sum of the concrete contribution (Eq. 6) and the stirrup contribution, which is limited by Eq. 7; the strength reduction factor for shear is $\phi = 0.75$. The factor $\lambda$ is 1.0 for normal-weight concrete.

$$
E_c = 4700\sqrt{f'_c}\ \ \text{(MPa)}
$$

$$
V_c = 0.17\lambda\sqrt{f'_c}\,b_w d
$$

$$
V_s \le 0.66\sqrt{f'_c}\,b_w d
$$

In the program the term $\sqrt{f'_c}$ in the shear expressions is limited to 8.3 MPa (ACI 318M-14, 22.5.3.1); the limit is inactive for $f'_c \le 40$ MPa, the upper limit of the concrete classes used.

The stirrup spacing limits depend on the loading regime. Where seismic provisions apply (Section 2.4), the spacing in the confinement zone is limited by Eq. 8 and in the middle zone by Eq. 9; the stirrup is Ø10 with two legs, and a longitudinal bar diameter of 20 mm is assumed in the limit calculation. In the gravity-load regime only the $d/2$ and $d/4$ limits are used.

$$
s_{conf} \le \min\left(d/4,\ 6 d_b,\ 150\ \text{mm}\right)
$$

$$
s_{mid} \le \min\left(d/2,\ 300\ \text{mm}\right)
$$

### 2.2.2 Columns

For columns the P-M interaction curve is built with the assumptions of ACI 22.4 and 22.2, and the maximum axial strength is limited according to ACI Table 22.4.2.1. The column capacity ratio is the radial demand/capacity ratio found by scaling the load point from the origin to the curve (the same definition as in the ETABS column design). Second-order effects are taken into account with the moment magnification factors of ACI 6.6.4.5 and 6.6.4.6, and the minimum moment (Eq. 10; $P_u$ in N, $h$ in mm) is applied separately about each axis. Where the sway effect from earthquake load is considered, it is classified with the stability index $Q$. The confinement-zone ties of columns are determined according to ACI Table 18.7.5.4 where seismic provisions apply.

$$
M_{2,min} = P_u(15 + 0.03h)
$$

The column shear design is a capacity design: the column end moment is the smaller of the column $M_{pr}$ and half of the sum $\Sigma M_{pr}$ of the beams framing into the joint; at the roof the full $\Sigma M_{pr}$ is used, and at the base the column $M_{pr}$. The strong-column condition is checked with Eq. 11 and the joint shear with Eq. 12; the joint shear coefficient $\gamma$ is 1.7, 1.2 or 1.0 depending on the confinement condition, and $\phi = 0.85$ is used. In the strong-column check $P_u$ is the smallest axial load among the seismic combinations, no exemption is applied, and the fibre contribution of fibre beams is included with $\gamma_F = 1$.

$$
\sum M_{nc} \ge 1.2 \sum M_{nb}
$$

$$
V_u = 1.25 f_y\left(A_{s1} + A_{s2}\right) - V_{col}, \qquad \phi V_n = \phi\,\gamma \sqrt{f'_c}\,A_j
$$

### 2.2.3 Steel fibre reinforced beams

The flexural capacity of an SFRC beam is computed by adding the fib Model Code 2010 tensile constitutive law to the ACI sectional assumptions. The crack width in the tension zone increases linearly with the distance from the neutral axis (Eq. 15), and the fibre stress is a function of the crack width. The equilibrium equation is solved for the neutral axis depth $c$ by bisection (Eq. 13); the flexural strength follows from taking moments about the compression resultant (Eq. 14).

$$
0.85 f'_c\, b\, a = A_s f_s + b \int_{0}^{h-c} \sigma_f\bigl(w(y)\bigr)\,dy, \qquad a = \min(\beta_1 c,\ h)
$$

$$
M_n = A_s f_s\left(d - \frac{a}{2}\right) + b \int_{0}^{h-c} \sigma_f\bigl(w(y)\bigr)\left(c - \frac{a}{2} + y\right) dy
$$

$$
w(y) = l_{cs}\,\varepsilon_{cu}\,\frac{y}{c}
$$

For the tensile stress of the fibres the linear stress-crack width model of fib Model Code 2010 (fib, 2012a) is used. The characteristic residual flexural tensile strengths $f_{R1k}$ and $f_{R3k}$ are tied to the crack mouth opening displacement (CMOD) values of the three-point bending test according to EN 14651. The reference stresses are given by Eqs. 16 and 17, the ultimate crack width by Eq. 18 and the design stress by Eq. 19. Here $\mathrm{CMOD}_3 = 2.5$ mm, $\varepsilon_{Fu} = 0.02$ (variable strain distribution), $\gamma_F = 1.5$, and the upper limit of the crack width is 2.5 mm; the region $w > w_u$ gives no contribution.

$$
f_{Fts,k} = 0.45\, f_{R1k}
$$

$$
f_{Ftu,k} = \max\!\left[0,\ f_{Fts,k} - \frac{w_u}{\mathrm{CMOD}_3}\left(f_{Fts,k} - 0.5 f_{R3k} + 0.2 f_{R1k}\right)\right]
$$

$$
w_u = \min\!\left(l_{cs}\,\varepsilon_{Fu},\ 2.5\ \text{mm}\right)
$$

$$
\sigma_f(w) = \frac{1}{\gamma_F}\left[f_{Fts,k} - \bigl(f_{Fts,k} - f_{Ftu,k}\bigr)\frac{w}{w_u}\right] \quad (w \le w_u), \qquad \sigma_f(w) = 0 \quad (w > w_u)
$$

The characteristic length $l_{cs}$ is taken as the distance $h - c$ between the neutral axis and the tension fibre and is updated during the iteration with the value of the previous step; the lower limit is $0.2h$, a numerical bound adopted in this study (Eq. 20). For an unreinforced section Model Code defines $l_{cs} = \min(s_{rm}, y)$; here the mean crack spacing $s_{rm}$ is neglected. The rigid-plastic constitutive law ($f_{Ftu} = f_{R3}/3$, $w_u = \mathrm{CMOD}_3$) is used only in the sensitivity calculation. The input values $f_{R1}$ and $f_{R3}$ are characteristic values supplied by the manufacturer; the fibre test data are not reproduced for commercial reasons (see Data availability), and the results are reported with the $f_R \times 0.8$ and $\times 0.6$ sensitivity (applied to flexure and shear together).

$$
l_{cs} = \max\left(h - c,\ 0.2h\right)
$$

Where seismic provisions apply, the probable moment strength of the beam, $M_{pr}$, is computed with $1.25 f_y$ and $\phi = 1$; for the fibre contribution $\gamma_F = 1$ and $l_{cs} = 0.7h$ are used. The design shear of the beam consists of the probable moments and the gravity shear of the seismic combination (Eq. 21). In the end zone (over 2$h$), $V_c = 0$ is taken if the earthquake-induced shear is at least half of $V_e$ (ACI 18.6.5.2); this decision is made for the beam with the largest $V_e$ of the group and applied to the whole group. The fibre contribution is taken as zero throughout the confinement zone.

$$
V_e = V_{dy} + \frac{M_{pr}^{top} + M_{pr}^{bot}}{\ell_n}
$$

For the shear strength of fibre beams, Eq. 7.7-4 of fib Model Code 2010 (First Complete Draft, Bulletin 56; fib, 2010) is used (Eq. 22). Here $k = 1 + \sqrt{200/d} \le 2$, $\rho_l = A_{sl}/(b_w d)$, and $f_{Ftuk}$ is the reference tensile strength computed with $w_u = 1.5$ mm; the lower limit of Eq. 7.7-5 is applied. This equation gives the concrete and fibre contributions in one term. In the examples under gravity and wind loads only the effect of the fibres is added to the ACI concrete contribution as an increment, so that a difference between ACI and Model Code for plain concrete does not appear as a fibre contribution (Eq. 23). The safety format in these examples is $\gamma_c = 1.0$ with $\phi = 0.75$. In the earthquake example, $\gamma_c = 1.5$ with $\phi = 0.75$ is used together in the middle zone. In all examples the minimum shear reinforcement $A_{v,min}$ is also required in fibre beams, because the doses used (20-40 kg/m³) are below the 60 kg/m³ lower limit of ACI 26.4.2.2(d).

$$
V_{Rd,F} = \left\{\frac{0.18}{\gamma_c}\,k\left[100\,\rho_l\left(1 + 7.5\frac{f_{Ftuk}}{f_{ctk}}\right) f_{ck}\right]^{1/3} + 0.15\,\sigma_{cp}\right\} b_w\, d
$$

$$
V_{c,f} = V_{c} + \Delta V_F, \qquad \Delta V_F = V_{Rd,F}\bigl(f_{Ftuk};\ \gamma_c = 1.0\bigr) - V_{Rd,F}\bigl(0;\ \gamma_c = 1.0\bigr)
$$

### 2.2.4 Frame-level checks and code basis

The interstorey drift is checked according to TBDY-2018 Eqs. 4.32, 4.33 and 4.34a: the storey drift computed with reduced loads is amplified by $R/I$ and multiplied by the ratio $\lambda$ of the DD-3 and DD-2 spectral accelerations (Eq. 24). For a frame adjacent to infill walls the limit is $0.008\kappa$ with $\kappa = 1$. The stability index $Q$ is computed according to ACI 6.6.4.4.1 (Eq. 25). In Example 3 it must not exceed 0.05; in Examples 1 and 2, $Q \le 0.05$ classifies a storey as non-sway and $Q \le 1/3$ is the constraint (Table 6).

$$
\frac{\lambda\,(R/I)\,\Delta_{i,max}}{h_i} \le 0.008\,\kappa
$$

$$
Q = \frac{\sum P_u\,\Delta_o}{V_{us}\,\ell_c} \le 0.05
$$

The section capacity is based on ACI 318-14, whereas TBDY-2018 7.2.4 prescribes the assumptions of TS 500 for section calculations; ETABS is also run with the ACI 318-14 code. The reinforcement class is B420C ($f_y = 420$ MPa), and, in line with TBDY 7.2.5.1, no concrete class lower than C25 is used. The limitations of the code basis are stated in Section 5.

## 2.3 Optimisation procedure

### 2.3.1 Analysis and software platform

The frame analyses are performed with a three-dimensional beam-element finite element solver written by the authors, which runs inside the optimisation loop; the optimisation loop does not call ETABS. ETABS is used for two purposes. The models of the examples are created in ETABS and run through its Open Application Programming Interface (OAPI) so that the finite element solver can read them, and selected designs are re-analysed in ETABS after the optimisation (the re-analysis procedure is given in the Supplementary Material). In this respect the study differs from Maguiña Molina and Olarte Navarro (2026), who run ETABS inside the loop. The program is written in VB.NET (.NET Framework 4.7.2). One function evaluation (FE) includes the full analysis of one design vector, the design of all members, and the computation of cost and constraints. All methods use the same FE counter, the same bounds and the same penalty function (Eq. 4); the flow is shown in Figure 1.

![Optimisation and re-analysis flow. Inside the dashed frame, each function evaluation (FE) decodes one design vector, analyses the frame with the authors' three-dimensional beam-element finite element (FE) solver, designs all members, computes the cost and the constraint penalty $F_p$ (Eq. 4) and returns it to the search algorithm; ETABS is not called inside the loop. The ETABS models of the examples are built once through the Open Application Programming Interface (OAPI) and read by the FE solver. The pre-design start is used in Example 3 only. After the optimisation, the selected designs are re-analysed in ETABS-OAPI and the design capacity ratios are read from ETABS. The schematic was drawn programmatically (Python/matplotlib); the script was written with AI assistance (Claude Code, Anthropic).](figures/Fig01_workflow_EN.png)

### 2.3.2 Optimisation algorithms

Three metaheuristic algorithms are used: the artificial bee colony (ABC), biogeography-based optimisation (BBO) and the tree-seed algorithm (TSA); in the project files they carry the Turkish abbreviations YAKO, BTO and ATO. The algorithms (Karaboga, 2005; Karaboga & Başturk, 2007; Simon, 2008; Kiran, 2015) have been reimplemented on integer design vectors; their parameters are given in Table 3. The three algorithms are independent searches of different character; the range of their results is reported, and the budget of each search is set as an upper limit of 10,000 FE. The flow of the algorithms is shown in Figure 2.

Table: Parameters of the metaheuristics and common conditions

| Parameter | ABC | BBO | TSA |
|:---|:---|:---|:---|
| Population / number of food sources | 100 | 100 | 20 |
| Method parameter | trial limit = 50 | mutation probability = 0.1 | search tendency = 0.5 |
| Move | one random dimension per move | all dimensions (main series; Section 2.3.2) | all dimensions (main series; Section 2.3.2) |
| Selection | greedy | greedy | greedy per seed |
| FE upper limit (pre-design FEs included) | 10,000 | 10,000 | 10,000 |
| Independent runs; seeds | 30; 1001-1030 | 30; 1001-1030 | 30; 1001-1030 |

In ABC the employed, onlooker and scout phases are applied in turn; each candidate is generated in a single dimension from the difference with a neighbouring source and is kept on the integer grid. In BBO the habitats are ranked by cost; the emigration rate $\mu_i$ and the immigration rate $\lambda_i$ of the habitat of rank $i$ are given by Eqs. 26 and 27, where $N$ is the population size. The source habitat is chosen by roulette selection over $\mu$, and uniform-reset mutation follows.

$$
\mu_i = \frac{N - i}{N}
$$

$$
\lambda_i = 1 - \mu_i
$$

In TSA each tree produces between 2 and 5 seeds; each dimension of a seed moves towards the best tree with the probability given by the search tendency and otherwise towards a random tree, and the best seed replaces the tree if it is better. In ABC (and in the one-dimension variant of BBO and TSA) a move that does not change the value is shifted to a neighbouring integer.

![Flow of the three search algorithms as implemented: artificial bee colony (ABC), biogeography-based optimisation (BBO) and tree-seed algorithm (TSA). Parameters follow Table 3 (ABC: 100 food sources, trial limit 50, one random dimension per move; BBO: 100 habitats, mutation probability 0.1, all dimensions; TSA: 20 trees, search tendency 0.5, 2-5 seeds per tree, all dimensions). All methods share the FE counter (upper limit 10,000 FE), the bounds and the penalised cost. The schematic was drawn programmatically (Python/matplotlib); the script was written with AI assistance (Claude Code, Anthropic).](figures/Fig02_algorithms_EN.png)

The main runs follow the original update structure: single-dimension updates in ABC and all-dimension updates in BBO and TSA. One-dimension variants of BBO and TSA, run before the main series and chosen after the first-stage results had been seen, are given in the Supplementary Material; the order of these decisions is given in Table 18 (Section 4.3).

### 2.3.3 Pre-design

In the large earthquake-load model (Example 3) the search is guided by a deterministic two-stage pre-design (guided scaling, then a fully stressed design that reduces under-utilised groups). It yields a starting design $\mathbf{x}_0$ and, for one arm, a search box of -2/+3 index steps around it. The function evaluations of the pre-design are counted in the total budget. In the fibre scenario the pre-design is repeated with the fibre capacity model over a grid of fibre type and dose. The procedure, the box definition and the fibre-scenario variant are described in the Supplementary Material; the coverage test of the box is reported in Section 3.4.1. Examples 1 and 2 are run without pre-design.

### 2.3.4 Run arms and run conditions

Four arms are defined for Example 3 with respect to the starting point and the pool (Table 4): the legacy arm R (old layout without variable derivation and pre-design), the derived arm A (column reinforcement ratio and column concrete class derived from the design rules; 24 variables, 32 in the fibre scenario), the PD-start arm C (arm A with the pre-design starting point) and the PD-box arm (arm C with the pre-design box). The other examples are run with the derived arm only (Section 2.4). The main series of Example 3 consists of arms A and C; the PD-box arm is a control arm because its box did not pass the coverage test, and the legacy arm is an ablation arm in the Supplementary Material.

Table: Run arms of Example 3

| Arm | Number of variables (plain / fibre) | Start | Search box |
|:---|:---|:---|:---|
| Legacy (R) | 36 / 44 | random | full pool |
| Derived (A) | 24 / 32 | random | full pool |
| PD-start (C) | 24 / 32 | pre-design $\mathbf{x}_0$ | full pool |
| PD-box | 24 / 32 | pre-design $\mathbf{x}_0$ | pre-design box (−2/+3 steps) |

At least 30 independent runs are made for each method and scenario; the seeds of the runs are 1001-1030 and are the same across methods and scenarios. The upper budget of each run is 10,000 FE. Control points of 10 runs at 20,000 and 30,000 FE for ABC and TSA are reported separately from the 30-run 10,000 FE series. The primary measure is the best feasible cost found at the end of the run (TL). A run that finds no feasible solution is treated as right-censored and enters the rankings as $+\infty$. Best, mean, worst and standard deviation are given only over feasible runs, with the number of runs stated.

## 2.4 Examples

Three examples are examined, and their properties are summarised in Table 5. They are numbered in order of increasing size; the correspondence with the project codes is given in Supplementary Table S0. The geometry and load definitions of Examples 1 and 2 are adapted from published studies (Duysak et al., 2023; Negrin and Chagoyén, 2022); the analyses and designs are carried out with the model developed in this study and the criteria of Section 2.2. These two examples borrow geometry and load magnitudes and are not benchmarks for a numerical comparison with the source studies. Example 3 is a three-dimensional residential frame defined in this study. In all examples the fibre is present only in beams and the fibre geometry is glued hooked-end steel 65/60; the fibre data are described in Section 2.2.3 and below. [RESULT PENDING: the optimisation of Example 2 depends on a campaign that has not been run (Section 3.3).]

Table: Summary of the examples

| Example | System | Members / groups | Load | Concrete | Source |
|:---|:---|:---|:---|:---|:---|
| Example 1 | 2D, 3 storeys × 3.3 m; bays 5-6-5 m | 21 (12 columns + 9 beams); 9 groups | gravity only | C30 | geometry and load of Duysak et al. (2023) |
| Example 2 | 3D, 2 storeys × 3.5 m; x direction 2 × 6 m, y direction 2 × 5 m | 42 (18 columns + 24 beams); 5 groups | gravity + wind | beams C30 or C40; columns C25-C40 | geometry, load and section range of Negrin and Chagoyén (2022) |
| Example 3 | 3D, 4 storeys × 3.0 m; x direction 3 × 5.0 m, y direction 2 × 5.0 m; no shear walls | 116 (48 columns + 68 beams); 10 groups | gravity + earthquake (TBDY-2018, Muratpaşa, ZC, DD-2) | C30 or C40 | defined in this study; loads from TS 498:2021 |

### 2.4.1 Example 1: two-dimensional, three-storey, three-bay frame

Example 1 uses the geometry and load magnitudes of the planar frame in Duysak et al. (2023): outer bays of 5 m, a middle bay of 6 m, a storey height of 3.3 m, 30 kN/m dead and 20 kN/m live load on all beams, and fixed bases. The system consists of 12 columns and 9 beams, that is 21 members (Figure 3). The load combinations, the treatment of self-weight and the reinforcement detailing are defined in this study (below and Section 2.2).

![Example 1: two-dimensional, three-storey, three-bay frame with 21 members (bays 5.0-6.0-5.0 m, storey height 3.3 m, fixed bases). The nine design groups are the edge columns of storeys 1-3 (C1-C3), the middle columns of storeys 1-3 (C4-C6) and the beams of storeys 1-3 (B1-B3). Group labels are used only in this figure and are not the member numbers of the model. The schematic was drawn programmatically (Python/matplotlib); the script was written with AI assistance (Claude Code, Anthropic).](figures/Fig03_example1_EN.png)

The self-weight of columns and beams is added separately with a unit weight of 25 kN/m³; the value of 30 kN/m is assumed to include the slab, finishes and walls and not to include the beam self-weight. The design combinations are $1.4D$ and $1.2D + 1.6L$. The live load is patterned according to ACI 6.4.2 (24 patterns and two main combinations). The analysis is linear elastic with gross sections. The design variables belong to nine groups: six column groups (edge and middle × three storeys) and three beam groups (one per storey). For columns and beams $b = 250$-450 mm (50 mm steps, 5 values), $h = 300$-600 mm (50 mm steps, 7 values), and the concrete class is C30. The number of variables is 18 in the plain scenario and 24 in the fibre scenario.

The constraint set is given in Table 6; the deflection constraint is the $\ell/480$ limit of ACI Table 24.2.2 and is computed under ACI 6.4.2 patterned live load with an envelope of the smallest $I_e/I_g$ per beam group. The later deflection is found with $\delta_{after} = \xi\,\delta_D + \delta_L$ ($\xi = 2.0$, $\delta_L = \delta_{D+L} - \delta_D$); the contribution of the fibres to stiffness is neglected. Campaigns 1-4 are reported together (Table 18).

In the fibre scenario the fibre type (type 1, type 2) and the dosage (0, 20, 25, 30, 35, 40 kg/m³) are chosen per beam group. For C30, manufacturer data exist for doses of 20-40 kg/m³ (type 1) and 25-35 kg/m³ (type 2); no values outside these ranges are extrapolated. Fibre price scenarios other than the main one (90 TL/kg), including the zero-price scenario, are given in the Supplementary Material. The effect of the fibres is also reported with the section fixed: fibres are applied in turn to the beam groups of the best plain solutions, and the changes in the cost of concrete, longitudinal reinforcement, stirrups, formwork and fibre are computed item by item.

### 2.4.2 Example 2: three-dimensional, two-storey, 42-member frame

Example 2 uses the geometry, load magnitudes, section range and group structure of the three-dimensional frame of Negrin and Chagoyén (2022). The storey height is 3.5 m (7 m in total), there are 2 bays × 6 m in the x direction and 2 bays × 5 m in the y direction; with 9 columns per storey and 24 beams there are 42 members (Figure 4). The supports are assumed fixed at foundation level. The load path, the wind application and the serviceability combinations are defined in this study. The optimisation of this example depends on a campaign that has not been run (Section 3.3).

![Example 2: three-dimensional, two-storey frame with 42 members (18 columns, 24 beams; two bays of 6.0 m in x and two bays of 5.0 m in y; storey height 3.5 m; fixed bases). (a) Oblique view; (b) plan, the same in both storeys. Beam groups: B1 (x direction, 6 m, 12 members) and B2 (y direction, 5 m, 12 members). Column groups: C1 interior (2 members), C2 edge (8) and C3 corner (8), the same group in both storeys. The schematic was drawn programmatically (Python/matplotlib); the script was written with AI assistance (Claude Code, Anthropic).](figures/Fig04_example2_EN.png)

The loads are taken from Negrin and Chagoyén (2022, their Table 1): dead load of 4.80 and 5.43 kN/m² on the floor and the roof; live load of 4.00 and 0.80 kN/m²; wind pressure of 0.92 kN/m² for 0-5 m and 1.01 kN/m² for 7 m. The gravity load is transferred to the beams as a trapezoidal (6 m beams) and a triangular (5 m beams) load so that the area is conserved with two-way distribution; no slab object is defined. The wind is converted to a storey force according to the storey-height share and is applied in the +x and +y directions (49.88 kN in the x direction and 59.85 kN in the y direction in total); the rigid diaphragm and six degrees of freedom are active. The design combinations are those of Negrin and Chagoyén: $1.2D + 1.6L$; $1.2D + 0.8W$; $1.2D + 1.4W + 0.5L$ and $0.9D + 1.4W$. The wind factors differ from those of ACI 318-14 Table 5.3.1.

The design problem consists of 12 discrete variables: $h$ and $b$ for the 6 m beams (group 1) and the 5 m beams (group 2); the x and y dimensions for three column types (interior, edge, corner); and the concrete class of beams and columns. The beam depth is 300-600 mm in the 6 m group and 250-500 mm in the 5 m group, the width is 200-400 mm and the column dimensions are 250-500 mm (all in 50 mm steps); the beam concrete class is {30, 40} MPa in the main series and the column concrete class is {25, 30, 35, 40} MPa. The plain pool is then $35 \cdot 30 \cdot 6^6 \cdot 2 \cdot 4 = 391,910,400$ designs; the fibre scenario enlarges this space with the fibre type and dose encodings. Longitudinal reinforcement and stirrups are derived from the design; there is no pre-design and no search box in this example.

The constraints are given in Table 6. The stiffness regime has two parts: combinations without wind are solved with gross sections, and combinations with wind and the storey stability calculation with cracked sections (0.70 for columns and 0.35 $I_g$ for beams), and results from models of different stiffness are not summed in the same combination. The fit of beam reinforcement is checked for at most two layers according to ACI 25.2.1-25.2.3, and when two layers are needed the effective depth is computed from the centroid of the bar layers. The lateral drift of the top storey is a reported measure with the adopted threshold $\Delta/H \le 1/500$ under service wind; it becomes a constraint if the threshold is exceeded in a feasible design, a rule fixed before the campaign.

Table: Constraints of Example 1 and Example 2

| Constraint | Clause | Example 1 | Example 2 |
|:---|:---|:---|:---|
| Column P-M D/C ≤ 1 (δns; δs in sway storeys) | ACI 22.4, 6.6.4.5, 6.6.4.6 | uniaxial (in-plane) | biaxial (radial) |
| Column longitudinal reinforcement ratio | ACI 10.6.1.1 | 1-4% | 1-4% |
| Beam: $A_s \ge A_{s,min}$; $\varepsilon_t \ge 0.004$ | ACI 9.6.1.2, 9.3.3.1 | yes | yes |
| Beam shear: $V_u \le \phi(V_{c,f} + V_s)$; $V_s \le 0.66\sqrt{f'_c}\,b_w d$; $A_{v,min}$ | ACI 22.5, 9.6.3.3 | yes | yes |
| Beam flexure D/C ≤ 1 (patterned envelope, including axial tension) | ACI 9.5.1, 22.2, 6.4 | yes | yes |
| Deflection $\ell/480$ (patterned L; envelope $I_e$) | ACI Table 24.2.2 | yes | yes |
| Second-order moment limit $M_2 \le 1.4\,M_1$ | ACI 6.2.6 | yes | each axis |
| Storey stability $Q \le 1/3$ | ACI 6.6.4.6.2 | yes | x and y separately |
| Reinforcement fit (at most two layers; clear spacing) | ACI 25.2.1-25.2.3 | no | yes |
| Top-storey drift $\Delta/H \le 1/500$ | adopted threshold | no (no lateral load) | reported only (not a constraint; conditional rule in Section 2.4.2) |

### 2.4.3 Example 3: three-dimensional, four-storey residential frame

Example 3 is a regular, symmetric reinforced concrete residential frame without shear walls: 3 bays × 5.0 m in the x direction, 2 bays × 5.0 m in the y direction, 4 storeys × 3.0 m (total height 12 m). The frame consists of 116 members (48 columns, 68 beams); there are 17 beams per storey (Figure 5). The members are divided into ten design groups: six column groups (corner, edge and interior columns × storeys 1-2 and 3-4) and four beam groups (x and y directions × storeys 1-2 and 3-4). The fibre is present only in beams, and the type and dose are chosen per beam group.

![Example 3: three-dimensional, four-storey residential frame without shear walls, 116 members (48 columns, 68 beams; three bays of 5.0 m in x, two bays of 5.0 m in y; storey height 3.0 m; fixed bases). (a) Oblique view with one labelled member per group; (b) plan. Ten design groups: corner (C1, C2), edge (C3, C4) and interior (C5, C6) columns for storeys 1-2 and 3-4, and beams along x (B1, B2) and along y (B3, B4) for storeys 1-2 and 3-4. Dark tones: storeys 1-2; light tones: storeys 3-4. Fibre is present only in beams. The schematic was drawn programmatically (Python/matplotlib); the script was written with AI assistance (Claude Code, Anthropic).](figures/Fig05_example3_EN.png)

Materials: concrete C30 or C40, reinforcement and stirrups B420C ($f_y = 420$ MPa, $E_s = 200$ GPa), $E_c = 4700\sqrt{f'_c}$. The column section $b$ and $h$ is 300-700 mm (50 mm steps), and the beam width is 250-500 mm and the depth 300-800 mm (50 mm steps). The column longitudinal reinforcement ratio is derived from the design rules from a grid of 1-4% with a step of 0.25, and the column concrete class is derived so that it becomes C40 if the section is inadequate in C30 even with at most 4% reinforcement. In fibre beams the fibre type is type 1 ($f_u = 1600$ N/mm²) or type 2 ($f_u = 2300$ N/mm²) and the dose is 0, 20, 25, 30, 35, 40 kg/m³; there is no extrapolation to (type, concrete class, dose) combinations without manufacturer data, and the dose is repaired to the nearest tabulated value. The encoded size of the plain pool is approximately $9^{12}\cdot 132^{4} \approx 8.6\times 10^{19}$.

The earthquake action is defined according to TBDY-2018 (AFAD, 2018): Antalya Muratpaşa (36.899° N, 30.675° E), soil class ZC, for the DD-2 earthquake ground motion level $S_{DS} = 0.718$ and $S_{D1} = 0.226$; the corner periods are $T_A = 0.063$ s, $T_B = 0.315$ s and $T_L = 6$ s. The structural system is the high-ductility frame (A11; $R = 8$, $D = 3$); the building importance factor is 1, the building usage class is 3 (residential), the seismic design class is 2 and the building height class is 6. The mass is computed with $w_G + 0.30\,w_Q$ and includes 30% of the snow load on the roof. The effective section stiffnesses are 0.35 for beams and 0.70 for columns. The design combinations are TBDY Eqs. 4.11 and 4.12 and $1.4G + 1.6Q$; 5% additional eccentricity is applied. For sensitivity, the DD-1 values ($S_{DS} = 1.336$; $S_{D1} = 0.435$) are also used.

The vertical loads are derived from Turkish standards. The residential floor live load is 2.0 kN/m² (TS 498:2021 Table 6; TSE, 2021), and no live-load reduction is applied. The snow load on the roof is 0.75 kN/m² for snow region 1 and an altitude of 0-200 m, with the shape coefficient taken as $\mu = 1$. The unit weight of reinforced concrete is 25 kN/m³ and the slab thickness is 150 mm. The additional dead load of a normal floor is 3.12 kN/m² (the sum of screed, floor covering, ceiling plaster and interior partition walls); the exterior wall is applied to the beams as a line load of 5.6 kN/m. The additional dead load of the roof (slope and protection screed, insulation and ceiling plaster) is assumed to be 2.5 kN/m² from assumed layer thicknesses, and the layer table is given in the Supplementary Material (Table S3). The optimisation model transfers the loads to the beams as line loads; the ETABS model uses area loads, a membrane slab and a rigid diaphragm, and the total storey weights of the two models are equalised (gate V3-G, Supplementary Table S1).

The constraint set of Example 3 is given in Table 2 and the capacity-design chain in Section 2.2. Selected designs are re-analysed in ETABS; the selection rule, which was defined after the data were seen, and the re-analysis procedure are given in the Supplementary Material.


# 3. Results

## 3.1 Statistical treatment

Comparisons between groups are made with the Mann-Whitney U test (Mann and Whitney, 1947); multiple comparisons are corrected with the Holm method (Holm, 1979), and the Vargha-Delaney A12 (Vargha and Delaney, 2000) is given as the effect size. Different algorithms and different search spaces do not share random streams, so no test paired by seed is used. A test family is the set of comparisons made within one example for one contrast (for instance the plain-fibre comparison of one method in one arm); the Holm correction is applied within each family, and the family is named in each table. The median difference in percent is given with each p-value.

Each run series is described by the best, mean, worst and standard deviation of the final cost over feasible runs, with the number of runs (Section 2.3.4).

The searches are independent: the range of the results of the three methods is reported, and the budget of each search was set as an upper limit of 10,000 FE. As a common reference, the lowest feasible cost found for an example over all arms, methods and budgets of this study is given as the best-known reference (label: post hoc), and each series is also expressed as a percentage above it. [RESULT PENDING: best-known cost per example; source: run files under `04_Results/`; gates V5, Critic, IA.]

Reading the fibre results. The fibre search space contains the plain design (zero dose), so a fibre-scenario run can reach every plain design. A difference between the scenarios therefore mixes the effect of the fibre with the search efficiency in a larger space (for Example 3, 32 instead of 24 variables). The share of fibre-scenario runs that select a positive dose is reported as information. The question of the paper is under which price and design conditions a fibre is selected.

## 3.2 Example 1: two-dimensional, three-storey frame

### 3.2.1 Plain designs

[RESULT PENDING: best plain design per method (section dimensions per group, cost in TL); Table 7 (cost by item, TL = quantity × unit price, formula-based) and Table 8 (best, mean, worst, standard deviation and number of feasible runs for ABC, BBO and TSA, plain and fibre scenarios).]

- Table 7 source: `04_Results/Maliyet_Metraj.xlsx` (formula-based; to be produced for Example 1) and `04_Results/ex2_stats_campaign4.md`, `04_Results/ex2_analysis_campaign4.md`.
- Table 8 source: `04_Results/ex2_stats_campaign4.md`; campaigns 1-3 as sensitivity to the deflection premise: `04_Results/ex2_stats.md`, `ex2_stats_campaign2.md`, `ex2_stats_campaign3.md`.
- Gates: Critic on Table 8 and on the joint reporting of campaigns 1-4; IA approval; ETABS re-analysis of the designs (Section 3.6).

### 3.2.2 Fibre scenario (90 TL/kg)

[RESULT PENDING: best fibre design per method with fibre type and dose per beam group; Table 9: plain and fibre scenarios side by side at 90 TL/kg, with Mann-Whitney U, Holm-adjusted p and A12.]

- Source: `04_Results/ex2_stats_campaign4.md`, `04_Results/ex2_analysis_campaign4.md` (§12 for the deflection-assumption sensitivity).
- The zero-price fibre result and the F0 design appear only in the Supplementary Material, together with the deflection-assumption table (IA decision 2026-11-19; `05_Drafts/SUPPLEMENTARY_INDEX.md` §D).
- Gates: S2 (fibre section model comparison, Section 4.2), second-implementation Excel check of the fibre contribution (`04_Results/ex2/v3_etabs/V3_fibre_independent.xlsx`), Critic, IA.

### 3.2.3 Fibre effect with the section fixed and fibre price threshold

[RESULT PENDING: Table 10: fibre applied in turn to the beam groups of the best plain solutions; change in the cost of concrete, longitudinal reinforcement, stirrups, formwork and fibre, item by item (TL). Figure 6: fibre unit price threshold by section.]

- Source: `04_Results/fibre_breakeven/fibre_breakeven.md`, `fibre_breakeven.csv`; `04_Results/ex2/analysis4/`; `04_Results/ex2_analysis_campaign4.md`.
- Gates: Critic. The threshold is reported as a lower bound of the calculation and not as a proven bound.

![Fibre unit price threshold by section for Example 1 (TL/kg), computed with the section fixed. *Template only; no data are plotted.*](figures/Fig06_fibre_threshold_TEMPLATE_EN.png)

## 3.3 Example 2: three-dimensional, two-storey frame

[RESULT PENDING, conditional on a campaign that has not been run: Table 11 (best designs and cost by item, TL) and Table 12 (run statistics for ABC, BBO and TSA, plain and fibre scenarios; all-variable moves for BBO and TSA).]

- Source: Example 2 campaign files under `04_Results/ex3/`. At the time of the skeleton the campaign was not run; rules are in `03_Code_Execution/EX3_CAMPAIGN_PREREG.md`. The existing files in `04_Results/ex3/` (v0a-v0d, v2a-v2f, v3a) are code and ETABS re-analysis records, not campaign results.
- Gates: pre-registered campaign rules frozen (the freezing date is open in the pre-registration), V3 ETABS (`04_Results/ex3/v3a/V3A_REPORT.md`, gate plan frozen), Critic, IA.
- If the campaign is not completed before submission, this subsection is reduced to the model description and the re-analysis records, and the optimisation claim of the paper is limited to Examples 1 and 3. (IA decision 2026-12-01: accepted.)

## 3.4 Example 3: three-dimensional, four-storey residential frame

### 3.4.1 Run arms

[RESULT PENDING: Table 13: final cost statistics of the arms A, C and PD-box for ABC, BBO and TSA, plain and fibre scenarios, at 10,000 FE, n = 30; the legacy arm R as the reference of the first stage.]

- Source: `04_Results/ablation_stats.md` (first stage, 1,000 FE), `04_Results/phase2_stats.md` (second stage, 10,000 FE), `04_Results/phase3_stats.md` (all-variable moves of BBO and TSA, Part 2).
- Main series: arms A and C (IA decision 2026-12-01); the PD-box arm is a control arm and the legacy arm R an ablation arm.
- Gates: Critic, IA. Statements on a difference between arms use the Holm-adjusted test results only.

Coverage test of the PD-box. The box built by the pre-design was tested against the best feasible solutions of the earlier campaign (360 runs, legacy layout): none of the best 10 and none of the best 30 solutions lay inside the box (0 of 10 and 0 of 30), against a threshold of at least 9 of 10 fixed in advance (protocol frozen 2026-11-02; test run 2026-11-03). The box therefore does not cover the region of the earlier best solutions, and the PD-box arm is reported as a control arm whose results depend on the box definition. A separate leave-one-out test on boxes built directly from the best 10 or best 30 earlier solutions (margin -2/+3) gave coverage of 9 of 10 to 10 of 10; it tests a different box and is not the test of the pre-design box. (Source: `03_Code_Execution/PREDESIGN_PROTOCOL.md` §5 and §8; `00_System/HANDOFF.md` items 71-72; `04_Results/box_coverage_baselineA.txt`.)

### 3.4.2 Budget control points

[RESULT PENDING: Figure 7: median best cost against function evaluations (including the pre-design FEs) for the arms; control points of 10 runs at 20,000 and 30,000 FE for ABC and TSA, reported separately from the 30-run 10,000 FE series.]

- Source: `04_Results/phase3/maxfe_decision_20k.txt`, `04_Results/phase3_stats.md` (Part 1), `04_Results/phase2_stats.md`.
- The budget was set as an upper limit of 10,000 FE. Control points (n = 10) and the 10,000 FE series (n = 30) are reported in separate panels.
- Gates: Critic, IA.

![Median best cost against the number of function evaluations, Example 3. (a) 30 runs up to 10,000 FE, pre-design FEs included; (b) control points of 10 runs at 10,000, 20,000 and 30,000 FE, shown separately from the 30-run series. *Template only; no data are plotted.*](figures/Fig07_cost_vs_FE_TEMPLATE_EN.png)

### 3.4.3 Move rule of BBO and TSA

[RESULT PENDING: Table 14: all-variable (main series) and one-variable (post hoc variant) moves of BBO and TSA per arm and scenario, with the median difference and the Holm-adjusted p.]

- Source: `04_Results/phase3_stats.md` Part 2; the one-variable series is placed in the Supplementary Material (`05_Drafts/SUPPLEMENTARY_INDEX.md` §G).
- Gates: Critic, IA. The bit-level comparison of the two campaign binaries (`04_Results/regression_dll/`, `04_Results/regression_phase2_phase3/`) is reported in Section 5.

### 3.4.4 Plain and fibre scenarios

[RESULT PENDING: Table 15: final cost statistics of the plain and fibre scenarios per method and arm (n = 30), with Mann-Whitney U, Holm-adjusted p and A12, and the number of runs with a positive fibre dose in the fibre scenario.]

- Source: `04_Results/phase3_stats.md`, `04_Results/phase2_stats.md`. The fibre-dose count was recounted from the run CSV files on 2026-12-02 (all-variable BBO and TSA runs in arms A, C and PD-box: 7 of 180 with a positive dose, which matches the earlier record; the counts per cell are in `05_Drafts/Paper1/DUZELTME_KAYDI.md`); the values enter the text only after the gates. Sensitivity: `04_Results/phase3/fibre_price0/` and `04_Results/fibrex0_fullbudget/REPORT.md` (Supplementary Material only).
- Gates: S2, Critic, IA. No sentence on the economy of the fibre is written.

## 3.5 Plain and fibre scenarios across the examples

[RESULT PENDING: Table 16: for each example, the best-known reference (post hoc label), the best feasible cost found for the plain and fibre scenarios, the item-by-item cost change (concrete, longitudinal reinforcement, stirrups, formwork and fibre; TL) and the unit prices used. Every row is a formula in the Excel file.]

- Source: `04_Results/Maliyet_Metraj.xlsx` (formula-based; the file is produced and checked by IA, AGENTS rule 2).
- Gates: Excel check by IA, gate V5 (cost table against the objective value of the program, ≤ 0.5%), Critic.

## 3.6 Re-analysis in ETABS

[RESULT PENDING: Table 17: for each re-analysed design, the ETABS demand/capacity ratios and the gate states against the frozen thresholds, with the label of each row (PROGRAM, ETABS direct, ETABS without fibre contribution, ETABS mapped, second implementation). The full gate tables are in the Supplementary Material (Table S1 and the design list).]

- Source, Example 3: `04_Results/ex1_v3/O1-*/gate_table.md`, `04_Results/ex1_v3/pcr28/V3_REP_summary.md`, `04_Results/ex1_v3/active_constraints.md`.
- Source, Example 1: `04_Results/ex2/v3_etabs/` (strength and deflection legs), `03_Code_Execution/EX2_VALIDATION_REPORT.md` §8-§11.
- Source, Example 2: `04_Results/ex3/v3a/V3A_REPORT.md`.
- Designs are described as "re-analysed in ETABS". Failed gate entries (Example 3: V3-B3 and V3-SCWB in all re-analysed designs, V3-B2(i) in four of five) stay in the table with their state and are reported in Section 4.1 and explained in Section 5.
- Gates: V3 ETABS, Critic, IA.


# 4. Discussion

[DRAFT. Only the outcomes of the re-analysis and of the section-model comparison and the order of the decisions are given here; all limitations are stated once, in Section 5. Remove this paragraph at assembly.]

## 4.1 ETABS re-analysis

Agreement with ETABS is assessed for quantities that have equivalent definitions in both models. The designs are labelled as re-analysed in ETABS.

For the capacity design of Example 3 three gates did not pass: V3-B3 and V3-SCWB in all re-analysed designs and V3-B2(i) in four of the five (P2, ACT1, Z1, L0; minimum program/ETABS ratio of the gravity shear-reinforcement demand 0.930 against the pre-set threshold of 0.98) [RESULT PENDING: confirm the figures; `04_Results/ex1_v3/pcr28/V3_REP_summary.md` §2-§3; Critic, IA]. These deviations hold for the five designs re-analysed.

(i) Beam capacity-shear demand (gate V3-B3). The shear-reinforcement demand of the capacity-design check (ACI 318M-14 §18.6.5) did not agree with ETABS at the threshold set in advance (program/ETABS ≥ 0.95) for the re-analysed designs [RESULT PENDING: number of designs and minimum ratio; `04_Results/ex1_v3/open4/B3_REPORT.md`, gate V3-B3; Critic, IA].

(ii) Strong column-weak beam ratio (gate V3-SCWB). The program ratio $\Sigma M_{nc}/\Sigma M_{nb}$ exceeded the ETABS value systematically, so the pre-set gate failed for the re-analysed designs [RESULT PENDING: range of the difference and the smallest ETABS ratio; `04_Results/ex1_v3/open4/SCWB_REPORT.md`; Critic, IA]. One design (ACT1) is retained in the table with its failed gate entries.

The explanations of these results and the parts of the capacity design that remain outside the ETABS comparison are given in Section 5.

## 4.2 Fibre section model: comparison with published beams

The comparison with 12 beams that failed in flexure (4 plain, 8 fibre) from the experiments of Conforti et al. (2013) uses the section routine of the program with the characteristic length $l_{cs} = 0.7h$ (the value of the $M_{pr}$ path), evaluated with bands recorded in advance; sensitivity values of $l_{cs}$ of 100 mm and 200 mm were also computed. In a post hoc sensitivity (not pre-registered) the published $f_R$ values of that series were multiplied by 0.8 and 0.6: the mean ratio of measured to computed moment $R$ of the eight fibre beams was 1.028 at the original values, 1.051 at 0.8 and 1.075 at 0.6, so the pre-set band of 0.95-1.05 for the mean was exceeded by 0.001 at 0.8, and the individual band of 0.90-1.10 was also exceeded at 0.6; in the main configuration the computed moments of all 12 beams are below the measured ones. [RESULT PENDING: outcome of the Conforti comparison; `04_Results/s2_conforti/REPORT.md`; gates S2, Critic, IA.]

The second series (Meskenas et al., 2021) was evaluated with the same section routine, the same characteristic length $l_{cs} = 0.7h$ and the same bands, recorded before the model was run; the measured moments were read from published moment-curvature figures. One of the three plain beams fell outside the band of 0.93-1.07 for the ratio of measured to computed moment (0.682, 0.995 and 1.024), so the fibre beams are reported but not read as a test of the fibre model. Among the fibre beams the ratio ranges from 0.76 to 1.19, the coefficient of variation of the ratio was 18.2% against a limit of 5%, and the computed moment gain over the plain beam of the same series is smaller than the measured gain in all eight beams; in the series with the highest reinforcement ratio the measured moments of all four beams are 21-32% below the computed flexural capacities. The failure mode is not reported for any of the three series. The bands for the moment ratio were the same in both comparisons; the criterion on the moment gain relative to the plain reference was applied to four width-dose groups in the Conforti series and to eight single beams in the Meskenas series, where the computed gain was smaller than the measured gain in all eight beams but fell within the criterion band in four. The sensitivity variants (Section S8) did not change this outcome. The two series are not combined. The Conforti series is limited to wide, shallow beams with one fibre type, and the Meskenas series did not meet its pre-set conditions, so neither supports a statement on the accuracy of the fibre model over the range of Example 3. [RESULT PENDING: Meskenas comparison; `04_Results/s2_meskenas/REPORT.md`; gates Critic, IA.]

## 4.3 Decisions taken after results were seen

Table 18 lists the decisions taken after results were seen, in the order in which they were taken.

Table 18. Decisions taken after results were seen (dates from the project record)

| Step | Date | Results seen before the decision | Consequence |
|:---|:---|:---|:---|
| Pre-design protocol and coverage threshold (at least 9 of 10; margin -2/+3) | 2026-11-02 | yes (a 360-run earlier campaign and a coverage measurement of the box, 2026-11-01) | box did not pass the test on 2026-11-03 (0 of 10); PD-box arm reported as a control arm |
| First stage, 1,000 FE, arms R, A, C, PD-box | 2026-11-03 to 2026-11-04 | partly (results of a 2-seed pilot and of the failed coverage test were seen; the ablation protocol was frozen before the runs) | arms A and C continue |
| One-dimension move for BBO and TSA (k = 1), second stage, 540 runs at 10,000 FE | 2026-11-04 to 2026-11-09 | yes (first-stage results) | later reversed for the main series (see below) |
| Fibre-capacity pre-design (fibre type and dose grid) | 2026-11-09 | yes (second-stage results) | recorded in the pre-design protocol, §9 |
| Control points at 20,000 and 30,000 FE (ABC, TSA; n = 10) | approximately 2026-11-09 to 2026-11-13 (dates uncertain by one day) | yes | budget stated as an upper limit |
| Return to the all-dimension move of BBO and TSA as the main series (third stage, 240 runs at 10,000 FE) | runs decided 2026-11-13; main-series status decided 2026-11-16; finished 2026-11-15 | yes (one-dimension results) | the one-dimension series is a post hoc variant (Supplementary Material) |
| Deflection constraint of Example 1 made binding; campaigns 1-4 | campaign 3 finished 2026-11-18; campaign 4 finished 2026-11-19 | yes (earlier campaigns and an external review) | campaigns 1-4 reported together |
| Rule for the designs re-analysed in ETABS | Example 1: 2026-11-20; Example 3: 2026-11-21 (both after the optimisation results) | yes | the set is a selected set |
| Campaign rules of Example 2 (pre-registration) | not frozen; freezing date open | no campaign run | campaign not run |


# 5. Conclusions

This study formulated the cost minimisation of reinforced concrete frames with plain and steel fibre reinforced beams as a discrete optimisation problem with ACI 318-14 and fib Model Code 2010 section models, and searched it with ABC (artificial bee colony), BBO (biogeography-based optimisation) and TSA (tree-seed algorithm) as independent searches in Examples 1 and 3. [RESULT PENDING: the 42-member Example 2 is included in this sentence only if its campaign is completed; otherwise it is reported as a model with ETABS records.]

[RESULT PENDING: one sentence per example on the lowest feasible cost found in the plain and fibre scenarios, with unit and table reference; source `04_Results/Maliyet_Metraj.xlsx`, `04_Results/ex2_stats_campaign4.md`, `04_Results/phase3_stats.md`; gates V5, Critic, IA.]

[RESULT PENDING: one sentence on the ETABS re-analysis of the selected designs, including the gates that were not passed; source `04_Results/ex1_v3/`, `04_Results/ex2/v3_etabs/`, `04_Results/ex3/v3a/`; gates V3, Critic, IA.]

[RESULT PENDING: one sentence on the share of fibre-scenario runs with a positive fibre dose and the fibre price threshold, stated within the section model, unit prices and search space; source `04_Results/phase3_stats.md`, `04_Results/fibre_breakeven/`; gates S2, Critic, IA.]

The limitations of the work are stated below. ETABS does not include the contribution of fibres to section strength. The capacity ratios that ETABS gives for a fibre design therefore do not verify the fibre contribution, which is checked separately with a formula-based Excel calculation. This calculation is a second implementation written by the same authors and is not an external verification. The program takes the $V_c = 0$ decision from a single gravity combination, whereas ETABS evaluates a lighter gravity combination as well. An offline copy of the program that adds the lighter combination was run by the authors with the same formulae; it is an explanatory reconstruction and not an independent verification, and the ETABS rule itself was not inspected. The stirrups provided are governed by the confinement-zone spacing limit and exceed the raw ETABS requirement. The cause of the offset in the strong column-weak beam ratio was not isolated. The set of presented designs is every design re-analysed in ETABS; whether the set was frozen before the ETABS readings could not be documented. The strong column-weak beam provision is not shown to be satisfied. The deviations from ETABS hold for the five designs re-analysed and are not generalised to other designs. The column capacity shear, the joint shear and the strong-column ratio are computed in ETABS only if the beam reinforcement is assigned before the analysis. ETABS treats the base-end column shear and the group-maximum design differently from the program, so the program produces larger shear in the lower storeys; this is not taken as evidence of agreement with ETABS. The components that remain outside the ETABS comparison are the base-end column shear and the group-maximum design, the confinement-zone tie layout, the TBDY dimension-ratio limits, the stability index, the intermediate magnification values, live-load patterning and torsion. All re-analysed Example 3 designs have a fibre dose of zero [RESULT PENDING: confirm for every design listed in Table 17; `04_Results/ex1_v3/pcr28/V3_REP_summary.md` §4], so no ETABS reading of a fibre section is part of the re-analysis of Example 3.

The residual flexural strengths $f_{R1}$ and $f_{R3}$ are characteristic values supplied by the fibre manufacturer; their statistical basis is not documented, and no statistical conversion from mean to characteristic values is applied (Model Code gives none). The values are commercially confidential and are not reproduced; results are therefore reported with the $f_R \times 0.8$ and $\times 0.6$ sensitivity [RESULT PENDING: sensitivity results for the examples; Critic, IA]. If the supplied values were means and not characteristic values, the fibre contribution would be overestimated. The fibre unit price of 90 TL/kg is from the ÇŞİDB 2026 item; the supplier did not provide a quotation, and sensitivity analyses on the fibre price, including a zero price and the break-even price, are in the Supplementary Material. The fibre prices in the thesis (3.50 and 4.75 $/kg) could not be linked to a source and are not used in the main scenario. In the fibre scenarios the share of runs with a positive fibre dose is reported [RESULT PENDING: share of runs with fibre dose > 0 per example and method; recount from the run files; Critic, IA]. The fibre search space contains the plain design, so a difference between the scenarios mixes the fibre effect with the search efficiency, and the share of positive doses is information and not a finding on economy. The results depend on the section model, the unit prices and the search space, so no general statement is made on whether fibres are economical. The designs reported in this study are the cheapest feasible solutions found in this study, and a global optimum is not claimed. The budget is a 10,000 FE upper limit and is not a convergence or sufficiency point. The three methods are independent searches; the range of their results is reported, there is no settling, convergence or optimality claim, and the methods are not ranked. Decisions were taken after results were seen: (i) BBO and TSA were first run with the original all-dimension move; in a later stage, after the first-stage results had been seen, they were run with one random dimension changed per move (k = 1, chosen for consistency with ABC and not tuned to the results); the original all-dimension move was then run again with the same seeds, budget and arms. The main series is the all-dimension move, and the one-dimension series is given in the Supplementary Material as a variant selected after the data were seen. [RESULT PENDING: median cost difference between the two moves per arm; `04_Results/phase3_stats.md` Part 2; Critic, IA.] (ii) The fibre-scenario pre-design (starting design from the (fibre type, dose) grid) was introduced after the results of the first campaign stage had been seen. (iii) The deflection constraint of Example 1 was made binding after the results of earlier campaigns and an external review had been seen. Table 18 (Section 4.3) lists these decisions in the order in which they were taken. The bit-level comparison between the binaries of two campaign versions (Phase 2 and Phase 3) is partial (specific seeds, specific arms); in the repeats of the ABC runs of the fibre pre-design box arm (PD-box), one of 40 runs did not repeat exactly, and the root cause was not investigated. In the PD-box arm the search stuck to the box floor in some cells, and in these cells the result depends on the box definition. A control with the fibre-seeded pre-design switched off (three seeds, four cells; +319 FE of pre-design in the fibre scenario) gave the same search trajectory in all 12 pairs and does not allow a general statement (`04_Results/fibrex0_fullbudget/REPORT.md`). Control points of 10 runs at 20,000 and 30,000 FE (ABC and TSA) are not combined with the 30-run series.

Further limitations of Example 3: there is no beam-slab T-section effect, which may be on the unsafe side for the strong column-weak beam ratio; there is no deflection constraint and the serviceability limit state has not been checked; the beam axial force is not used in the design; the roof additional dead load of 2.5 kN/m² rests on assumed layer thicknesses without a source. The section model is based on ACI 318-14 and fib Model Code 2010; part of the code provisions are taken from draft documents. The equations for fibre shear strength are taken from fib Bulletin 56 (Model Code 2010, First Complete Draft, Volume 2) and have not been compared with the final text of Model Code 2010 (fib Bulletin 66; fib, 2012b). According to ACI 318M-14 R26.4.2.1(a)(11), fibre is within the scope of the code only in shear; the flexural contribution of the fibres is outside the scope of ACI and is computed with fib Model Code 2010. The fibre doses used (20-40 kg/m³) are below the 60 kg/m³ lower limit that ACI 26.4.2.2(d) requires for shear, so the fibre exemptions of ACI are not used and the fibre contribution is a declared departure from ACI. The section calculation follows ACI 318-14, whereas TBDY 7.2.4 prescribes the assumptions of TS 500. The effect of this difference on the design was not examined in this study; a TS 500 moment and shear check is planned for the final design of Example 3. Also not carried out in this study are the ±20% dead-load sensitivity of Example 3 and the ACI wind-factor variant of Example 2; they are planned. The $V_c = 0$ decision of the end zone is made at group level, whereas ACI 18.6.5.2 is member-based. Fibre contribution in the confinement zone of the beams is taken as zero. In Example 1 the fibre contribution is computed with the Model Code increment rule on the shear side and with $\gamma_F = 1.5$ on the flexure side; because $\gamma_c = 1.0$ and $\phi = 0.75$ are used in shear, the safety format is mixed and differs from that of Example 3 ($\gamma_c = 1.5$ and $\phi = 0.75$). The fibre stiffness is neglected in the deflection calculation. The assumptions on instantaneous dead-load deflection, the sustained share of live load and the Bischoff $I_e$ change the deflection ratio by an amount that could push it above 1, so the deflection limit is met only within the stated deflection model. The source of Example 1 is a national conference paper (Duysak et al., 2023) that gives no self-weight, load combinations or reinforcement detailing. The live-load pattern, the deflection constraint and the capacity-ratio constraint were added in this study to the source problem. In Example 2, it is not documented in the provisions consulted whether ACI 6.6.3.1.1 applies to first-order strength analysis, so the two-regime stiffness choice is a design decision of this study. Rigid end zones are not defined, and neither a conservative nor a negligible effect is stated, because its direction and size were not measured. The wind load is derived from the tributary storey force and differs by 12.5% from the vector in the thesis ETABS model; the ETABS vector is a sensitivity point. Torsion is not part of the design, since compatibility torsion is neglected according to ACI 22.7.4.1. Negrin and Chagoyén (2022) used Cuban standards and SAP2000 and took $E = 220$ GPa; this study uses ACI 318-14, 200 GPa and its own model, so the results are not compared with theirs. [RESULT PENDING: Example 2 campaign outcome; `03_Code_Execution/EX3_CAMPAIGN_PREREG.md`; gates V3, Critic, IA.]

The section model was compared with two published beam series. The first (Conforti et al., 2013) consists of wide, shallow beams (width 750 and 1000 mm, total depth 250 mm) with one fibre type at two doses (25 and 35 kg/m³); the cylinder compressive strength was calculated from the cube strength ($f_{cm} = 0.83R_{cm}$), the residual strengths are batch means, the steel yield strength is a measured value, and all fibre beams failed by concrete crushing. The plain reference beams had minimum stirrups, and the mean measured moment capacities of the fibre beams exceeded those of the reference beams of the same width by 8-11% for each width and dose. The second series (Meskenas et al., 2021; 11 beams of 280 × 300 mm, three plain and eight fibre beams, three reinforcement ratios) reports the EN 14651 residual strengths and the cylinder strength for the same concrete; its measured moment capacities were read from published moment-curvature figures (reading uncertainty of ±1 kN·m, assumed from the line thickness). One of the three plain beams fell outside the pre-registered band of 0.93-1.07 for the ratio of measured to computed moment (0.682, 0.995 and 1.024), and the criteria for the scatter and the fibre increment of the fibre beams were not met either, so the fibre-beam comparison is not read as a test of the fibre model. Descriptively, in the series with the highest reinforcement ratio the measured moments were 21-32% below the computed capacities; in the other two series the measured moments of the fibre beams were equal to or higher than the computed ones (1.02-1.19), and in all eight fibre beams the computed moment gain over the plain beam of the same series was smaller than the measured gain. The failure modes are not reported for any of the three series, and the cause cannot be isolated. Both comparisons are given in the Supplementary Material (Sections S6 and S8). Neither comparison covers shear, seismic detailing or the concrete classes of Example 3. In both, the safety factors were set to 1, and the $f_R$ inputs of the section routine are test means, not characteristic values. The iterative rule of Eq. 20 used in the design path was not run in these comparisons, so they do not test it. Its lower limit $0.2h$ is a numerical bound adopted in this study and is not in Model Code, and the mean crack spacing $s_{rm}$ is neglected. The fibre-related cost differences depend on the section model and the unit prices used, and experimental confirmation on reinforced steel fibre reinforced concrete beams is recommended before practical application. Further work follows from these limitations: a reinforced beam test with complete input data and a reported failure mode, an ETABS-equivalent definition of the capacity-design checks, and a fibre unit price from supplier quotations or a published price survey. [✱ IA/ST: wording of the future-work sentence.] [IA decision 2026-12-15: limitation sentence in the Conclusions; author (ST) confirmation was requested and not received.]


# Data availability

[PLACEHOLDER. Decisions marked ✱ are open (AGENTS.md).]

Source code. The source code of the optimisation program is available at [✱ IA decision: repository address and licence; release timing at submission or at acceptance]. The random seeds (1001-1030) are given in Section 2.3.4, and the program version and SHA-256 digests are recorded in each run file.

Data. The fibre test data (the residual flexural strengths $f_{R1}$ and $f_{R3}$) are commercially confidential and cannot be shared; derived outputs from which these values can be recomputed (beam capacity and cost tables) are not shared either. Run output files (CSV): [✱ IA: whether the run outputs will be shared]. The data of Conforti et al. (2013) and the other published data used are available from the cited sources. The unit prices are from the ÇŞİDB 2026 price list (ÇŞİDB, 2026).


# Declarations

**CRediT authorship contribution statement.** Author order: İbrahim Aydoğdu (IA), Seda Turan (ST), Engin Emsen (EE) [✱ IA confirms the final order; corresponding author: IA]. IA: Conceptualization, Methodology, Software (developed jointly with ST), Validation, Formal analysis, Resources, Writing - original draft, Writing - review and editing, Visualization, Supervision, Project administration. ST: Conceptualization, Methodology, Software (developed jointly with IA), Validation, Formal analysis, Investigation, Data curation, Writing - original draft (the text is derived from the doctoral thesis of ST), Writing - review and editing, Visualization. EE: Methodology (reinforced concrete provisions), Writing - original draft, Writing - review and editing, Supervision (reinforced concrete design aspects). Funding acquisition: [✱ none or to be stated].

**Declaration of competing interest.** The fibre test data were supplied by a fibre manufacturer; the manufacturer had no role in the study design, the analysis, the writing or the decision to publish (wording approved by IA, 2026-12-02; the authors confirm the three facts - no financial relationship, no draft review by the manufacturer, no business relationship - at submission). The authors declare no other competing interests [✱ authors confirm].

**Funding.** [✱ funding statement, or: this research received no specific grant from funding agencies in the public, commercial or not-for-profit sectors.]

**Acknowledgements.** [✱ to be written by the authors.]

**Declaration of generative AI and AI-assisted technologies in the writing process.** During the preparation of this work the authors used AI assistants, namely Claude Code (Anthropic; model versions [✱ authors confirm]) and Gemini/Antigravity (Google; version [✱ authors confirm]), for drafting and editing the text, literature searching, code review and consistency checks, simulated peer review, and drafting the scripts that generated Figures 1-7. The AI assistants are not authors. All content, calculations, citations and figures were checked by the authors, who take full responsibility for the content of the publication. Figures 1-5 are explanatory schematics drawn programmatically (Python/matplotlib); the scripts were written with AI assistance (see the figure captions). [✱ journal Guide for Authors to be checked before submission]


<!--
DURUM: TASLAK (2026-12-01). Giriş (01_Introduction_EN/TR) + Yöntem (02_Methods_EN/TR) birleşik kaynakçası, APA 7. Metin içi: İngilizce "et al./and", Türkçe "vd./ve".
Durum kodları: DOĞRULANDI (künye birincil kaynaktan: PDF başlık sayfası ya da Crossref kaydı) · KISMEN (künye Crossref/yayıncı/arama sonucu ile eşleşti, ancak birincil belge görülmedi ya da bir alan ikincil kaynaklıdır) · DOĞRULANAMADI.
"İçerik düzeyi": TAM METİN (PDF okundu) / ÖZET (özet ya da yayıncı sayfası) / YALNIZ KÜNYE (başlık düzeyi; metinde yalnız başlığın desteklediği ifade kurulmuştur).
Crossref = api.crossref.org/works/{DOI} (2026-12-01). PDF'ler Papers/ altındadır.
-->

# Kaynakça / References

ACI Committee 318. (2014). *Building code requirements for structural concrete (ACI 318M-14) and commentary (ACI 318RM-14)*. American Concrete Institute.

AFAD. (2018). *Türkiye Bina Deprem Yönetmeliği (TBDY-2018): Deprem etkisi altında binaların tasarımı için esaslar* [Turkish Building Earthquake Code (TBDY-2018): Principles for the design of buildings under earthquake effects]. Resmî Gazete, 18 Mart 2018, Sayı 30364 (Mükerrer).

Akin, A., & Saka, M. P. (2015). Harmony search algorithm based optimum detailed design of reinforced concrete plane frames subject to ACI 318-05 provisions. *Computers & Structures, 147*, 79-95. https://doi.org/10.1016/j.compstruc.2014.10.003

Camp, C. V., & Huq, F. (2013). CO2 and cost optimization of reinforced concrete frames using a big bang-big crunch algorithm. *Engineering Structures, 48*, 363-372. https://doi.org/10.1016/j.engstruct.2012.09.004

Camp, C. V., Pezeshk, S., & Hansson, H. (2003). Flexural design of reinforced concrete frames using a genetic algorithm. *Journal of Structural Engineering, 129*(1), 105-115. https://doi.org/10.1061/(ASCE)0733-9445(2003)129:1(105)

Colombo, M., Conforti, A., di Prisco, M., Leporace-Guimil, B., Plizzari, G., & Zani, G. (2023). The basis for ductility evaluation in SFRC structures in MC2020: An investigation on slabs and shallow beams. *Structural Concrete, 24*(4), 4406-4423. https://doi.org/10.1002/suco.202300114

Conforti, A., Minelli, F., & Plizzari, G. A. (2013). Wide-shallow beams with and without steel fibres: A peculiar behaviour in shear and flexure. *Composites Part B: Engineering, 51*, 282-290. https://doi.org/10.1016/j.compositesb.2013.03.033

Çevre, Şehircilik ve İklim Değişikliği Bakanlığı. (2026). *Birim fiyatlar, 1 Ocak 2026 tarihinden itibaren geçerli* [Unit prices, valid from 1 January 2026] [Price list]. Yüksek Fen Kurulu Başkanlığı. [✱ IA/ST: the official title of the list and its web address could not be verified (cover page of the copy held carries no title); fill in before submission]

Dancygier, A. N., & Berkover, E. (2016). Cracking localization and reduced ductility in fiber-reinforced concrete beams with low reinforcement ratios. *Engineering Structures, 111*, 411-424. https://doi.org/10.1016/j.engstruct.2015.11.046

de Montaignac, R., Massicotte, B., & Charron, J.-P. (2012). Design of SFRC structural elements: Flexural behaviour prediction. *Materials and Structures, 45*(4), 623-636. https://doi.org/10.1617/s11527-011-9785-y

Duysak, Y., Nigdeli, S. M., & Bekdaş, G. (2023). *2 boyutlu betonarme çerçeve sistemin çiçek tozlaşma algoritması ile optimum tasarımı* [Optimum design of a two-dimensional reinforced concrete frame system with the flower pollination algorithm] [Conference paper]. 23. Ulusal Mekanik Kongresi, Konya Teknik Üniversitesi, 4-8 Eylül 2023.

European Committee for Standardization. (2007). *Test method for metallic fibre concrete: Measuring the flexural tensile strength (limit of proportionality (LOP), residual)* (EN 14651:2005+A1:2007). CEN.

fib. (2010). *fib Model Code 2010: First complete draft, Volume 2* (fib Bulletin 56). International Federation for Structural Concrete.

fib. (2012a). *Model Code 2010: Final draft, Volume 1* (fib Bulletin 65). International Federation for Structural Concrete.

fib. (2012b). *Model Code 2010: Final draft, Volume 2* (fib Bulletin 66). International Federation for Structural Concrete. https://doi.org/10.35789/fib.bull.0066

Foster, S. J., & Parvez, A. (2019). Assessment of model error for reinforced concrete beams with steel fibers in bending. *Structural Concrete, 20*(3), 1010-1021. https://doi.org/10.1002/suco.201800090

Gencturk, B. (2013). Life-cycle cost assessment of RC and ECC frames using structural optimization. *Earthquake Engineering & Structural Dynamics, 42*(1), 61-79. https://doi.org/10.1002/eqe.2193

Govindaraj, V., & Ramasamy, J. V. (2007). Optimum detailed design of reinforced concrete frames using genetic algorithms. *Engineering Optimization, 39*(4), 471-494. https://doi.org/10.1080/03052150601180767

Güldal, E. R., Nigdeli, S. M., Bekdaş, G., & Geem, Z. W. (2026). Parameter-free metaheuristic-based method for reinforced concrete frame cost optimization. *Journal of Composites Science, 10*(5), Article 231. https://doi.org/10.3390/jcs10050231

Holm, S. (1979). A simple sequentially rejective multiple test procedure. *Scandinavian Journal of Statistics, 6*(2), 65-70. https://www.jstor.org/stable/4615733

Karaboga, D. (2005). *An idea based on honey bee swarm for numerical optimization* (Technical Report TR06). Erciyes University, Engineering Faculty, Computer Engineering Department.

Karaboga, D., & Başturk, B. (2007). A powerful and efficient algorithm for numerical function optimization: Artificial bee colony (ABC) algorithm. *Journal of Global Optimization, 39*(3), 459-471. https://doi.org/10.1007/s10898-007-9149-x

Kaveh, A., & Sabzi, O. (2011). A comparative study of two meta-heuristic algorithms for optimum design of reinforced concrete frames. *International Journal of Civil Engineering, 9*(3), 193-206.

Kiran, M. S. (2015). TSA: Tree-seed algorithm for continuous optimization. *Expert Systems with Applications, 42*, 6686-6698. https://doi.org/10.1016/j.eswa.2015.04.055

Maguiña Molina, R., & Olarte Navarro, J. (2026). Metaheuristic cost optimization of reinforced concrete frame superstructures coupled to ETABS with nested reinforcement design. *International Journal of Civil Infrastructure, 9*, 91-103. https://doi.org/10.11159/ijci.2026.010

Mahmood, S. M. F., Agarwal, A., Foster, S. J., & Valipour, H. (2018). Flexural performance of steel fibre reinforced concrete beams designed for moment redistribution. *Engineering Structures, 177*, 695-706. https://doi.org/10.1016/j.engstruct.2018.10.007

Mann, H. B., & Whitney, D. R. (1947). On a test of whether one of two random variables is stochastically larger than the other. *The Annals of Mathematical Statistics, 18*(1), 50-60. https://doi.org/10.1214/aoms/1177730491

Meda, A., Minelli, F., & Plizzari, G. A. (2012). Flexural behaviour of RC beams in fibre reinforced concrete. *Composites Part B: Engineering, 43*(8), 2930-2937. https://doi.org/10.1016/j.compositesb.2012.06.003

Mendiburu Alván, J. O., Pizán García, S. M., Noriega Vidal, E. M., Martell Ortiz, J. C., Herrera Viloche, A. A., & Rodriguez Beltran, E. J. (2024). Optimization of the design of a steel fiber reinforced concrete portal frame using the metaheuristic Simulated Annealing algorithm. *Proceedings of the 22nd LACCEI International Multi-Conference for Engineering, Education, and Technology (LEIRD 2024)*, Paper 724. https://dx.doi.org/10.18687/LEIRD2024.1.1.724

Meskenas, A., Ramanauskas, R., Sokolov, A., Bacinskas, D., & Kaklauskas, G. (2021). Residual stress-strain relations inversely derived from experimental moment-curvature response of RC beams with fibres compared to the recommendations of design codes. *Structures, 34*, 3363-3375. https://doi.org/10.1016/j.istruc.2021.09.070

Mergos, P. E. (2017). Optimum seismic design of reinforced concrete frames according to Eurocode 8 and fib Model Code 2010. *Earthquake Engineering & Structural Dynamics, 46*(7), 1181-1201. https://doi.org/10.1002/eqe.2851

Negrin, I. A., & Chagoyén, E. L. (2022). Economic and environmental design optimisation of reinforced concrete frame buildings: A comparative study. *Structures, 38*, 64-75. https://doi.org/10.1016/j.istruc.2022.01.090

Nogales, A., Galeote, E., Aidarov, S., Quijano, N., & de la Fuente, A. (2025). On the ductility of lightly reinforced steel fibre reinforced concrete shallow beams subjected to flexure: Experimental evidences. *Engineering Structures, 343*, Article 121237. https://doi.org/10.1016/j.engstruct.2025.121237

Pająk, M., & Wandzik, G. (2021). Laboratory tests of concrete beams reinforced with recycled steel fibres and steel bars. *Materials, 14*(22), Article 6752. https://doi.org/10.3390/ma14226752

Paya, I., Yepes, V., González-Vidosa, F., & Hospitaler, A. (2008). Multiobjective optimization of concrete frames by simulated annealing. *Computer-Aided Civil and Infrastructure Engineering, 23*(8), 596-610. https://doi.org/10.1111/j.1467-8667.2008.00561.x

Phan, H. D., & Phan, S. V. (2026). Material cost optimization in the structural design of three-dimensional reinforced concrete building frames using evolutionary algorithms. *Innovative Infrastructure Solutions, 11*(4), Article 215. https://doi.org/10.1007/s41062-026-02619-9

Rajeev, S., & Krishnamoorthy, C. S. (1998). Genetic algorithm-based methodology for design optimization of reinforced concrete frames. *Computer-Aided Civil and Infrastructure Engineering, 13*(1), 63-74. https://doi.org/10.1111/0885-9507.00086

Simon, D. (2008). Biogeography-based optimization. *IEEE Transactions on Evolutionary Computation, 12*(6), 702-713. https://doi.org/10.1109/TEVC.2008.919004

Tapao, A., & Cheerarot, R. (2017). Optimal parameters and performance of artificial bee colony algorithm for minimum cost design of reinforced concrete frames. *Engineering Structures, 151*, 802-820. https://doi.org/10.1016/j.engstruct.2017.08.059

Tiberti, G., Minelli, F., & Plizzari, G. (2015). Cracking behavior in reinforced concrete members with steel fibers: A comprehensive experimental study. *Cement and Concrete Research, 68*, 24-34. https://doi.org/10.1016/j.cemconres.2014.10.011

Türk Standardları Enstitüsü. (2021). *TS 498:2021 Yapı elemanlarının boyutlandırılmasında alınacak yüklerin hesap değerleri* [Design values of loads to be used in the dimensioning of building elements]. TSE.

van Zijl, G. P. A. G., & Mbewe, P. B. K. (2013). Flexural modelling of steel fibre-reinforced concrete beams with and without steel bars. *Engineering Structures, 53*, 52-62. https://doi.org/10.1016/j.engstruct.2013.03.036

Vargha, A., & Delaney, H. D. (2000). A critique and improvement of the "CL" common language effect size statistics of McGraw and Wong. *Journal of Educational and Behavioral Statistics, 25*(2), 101-132. https://doi.org/10.3102/10769986025002101
