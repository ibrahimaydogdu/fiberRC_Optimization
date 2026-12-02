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

The characteristic length $l_{cs}$ is taken as the distance $h - c$ between the neutral axis and the tension fibre and is updated during the iteration with the value of the previous step; the lower limit is $0.2h$ (Eq. 20). For an unreinforced section Model Code defines $l_{cs} = \min(s_{rm}, y)$; here the mean crack spacing $s_{rm}$ is neglected. The rigid-plastic constitutive law ($f_{Ftu} = f_{R3}/3$, $w_u = \mathrm{CMOD}_3$) is used only in the sensitivity calculation. The input values $f_{R1}$ and $f_{R3}$ are characteristic values supplied by the manufacturer; their statistical basis is not documented. The values are commercially confidential and are not reproduced; results are therefore reported with the $f_R \times 0.8$ and $\times 0.6$ sensitivity (applied to flexure and shear together).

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

The section capacity is based on ACI 318-14, whereas TBDY-2018 7.2.4 prescribes the assumptions of TS 500 for section calculations; ETABS is also run with the ACI 318-14 code. The effect of the difference between ACI and TS 500 on the design has not been examined in this study (a TS 500 check of the final design of Example 3 is planned) and is stated as a limitation (Section 4.4). The reinforcement class is B420C ($f_y = 420$ MPa), and, in line with TBDY 7.2.5.1, no concrete class lower than C25 is used.

## 2.3 Optimisation procedure

### 2.3.1 Analysis and software platform

The frame analyses are performed with a three-dimensional beam-element finite element solver written by the authors, which runs inside the optimisation loop; the optimisation loop does not call ETABS. ETABS is used for two purposes. The models of the examples are created in ETABS and run through its Open Application Programming Interface (OAPI) so that the finite element solver can read them, and selected designs are re-analysed in ETABS after the optimisation (the re-analysis procedure is given in the Supplementary Material). In this respect the study differs from Maguiña Molina and Olarte Navarro (2026), who run ETABS inside the loop. The program is written in VB.NET (.NET Framework 4.7.2). One function evaluation (FE) includes the full analysis of one design vector, the design of all members, and the computation of cost and constraints. All methods use the same FE counter, the same bounds and the same penalty function (Eq. 4); the flow is shown in Figure 1.

![Optimisation and re-analysis flow. Inside the dashed frame, each function evaluation (FE) decodes one design vector, analyses the frame with the authors' three-dimensional beam-element finite element (FE) solver, designs all members, computes the cost and the constraint penalty $F_p$ (Eq. 4) and returns it to the search algorithm; ETABS is not called inside the loop. The ETABS models of the examples are built once through the Open Application Programming Interface (OAPI) and read by the FE solver. The pre-design start is used in Example 3 only. After the optimisation, the selected designs are re-analysed in ETABS-OAPI and the design capacity ratios are read from ETABS. The schematic was drawn programmatically (Python/matplotlib); the script was written with AI assistance (Claude Code, Anthropic).](figures/Fig01_workflow_EN.png)

### 2.3.2 Optimisation algorithms

Three metaheuristic algorithms are used: the artificial bee colony (ABC), biogeography-based optimisation (BBO) and the tree-seed algorithm (TSA); in the project files they carry the Turkish abbreviations YAKO, BTO and ATO. The algorithms (Karaboga, 2005; Karaboga & Başturk, 2007; Simon, 2008; Kiran, 2015) have been reimplemented on integer design vectors; their parameters are given in Table 3. The three algorithms are independent searches of different character; the range of their results is reported, and no convergence, settling or optimality claim is made. The flow of the algorithms is shown in Figure 2.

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

The constraint set is given in Table 6; the deflection constraint is the $\ell/480$ limit of ACI Table 24.2.2 and is computed under ACI 6.4.2 patterned live load with an envelope of the smallest $I_e/I_g$ per beam group. The later deflection is found with $\delta_{after} = \xi\,\delta_D + \delta_L$ ($\xi = 2.0$, $\delta_L = \delta_{D+L} - \delta_D$); the contribution of the fibres to stiffness is neglected. The deflection constraint was made binding in a later campaign stage, after the results of the earlier campaigns were available; campaigns 1-4 are reported together, and the earlier campaigns are given as a sensitivity to this premise.

In the fibre scenario the fibre type (type 1, type 2) and the dosage (0, 20, 25, 30, 35, 40 kg/m³) are chosen per beam group. For C30, manufacturer data exist for doses of 20-40 kg/m³ (type 1) and 25-35 kg/m³ (type 2); no values outside these ranges are extrapolated. Fibre price scenarios other than the main one (90 TL/kg), including the zero-price scenario, are given in the Supplementary Material. The effect of the fibres is also reported with the section fixed: fibres are applied in turn to the beam groups of the best plain solutions, and the changes in the cost of concrete, longitudinal reinforcement, stirrups, formwork and fibre are computed item by item.

### 2.4.2 Example 2: three-dimensional, two-storey, 42-member frame

Example 2 uses the geometry, load magnitudes, section range and group structure of the three-dimensional frame of Negrin and Chagoyén (2022). The storey height is 3.5 m (7 m in total), there are 2 bays × 6 m in the x direction and 2 bays × 5 m in the y direction; with 9 columns per storey and 24 beams there are 42 members (Figure 4). The supports are assumed fixed at foundation level. The load path, the wind application and the serviceability combinations are defined in this study. The optimisation of this example depends on a campaign that has not been run (Section 3.3).

![Example 2: three-dimensional, two-storey frame with 42 members (18 columns, 24 beams; two bays of 6.0 m in x and two bays of 5.0 m in y; storey height 3.5 m; fixed bases). (a) Oblique view; (b) plan, the same in both storeys. Beam groups: B1 (x direction, 6 m, 12 members) and B2 (y direction, 5 m, 12 members). Column groups: C1 interior (2 members), C2 edge (8) and C3 corner (8), the same group in both storeys. The schematic was drawn programmatically (Python/matplotlib); the script was written with AI assistance (Claude Code, Anthropic).](figures/Fig04_example2_EN.png)

The loads are taken from Negrin and Chagoyén (2022, their Table 1): dead load of 4.80 and 5.43 kN/m² on the floor and the roof; live load of 4.00 and 0.80 kN/m²; wind pressure of 0.92 kN/m² for 0-5 m and 1.01 kN/m² for 7 m. The gravity load is transferred to the beams as a trapezoidal (6 m beams) and a triangular (5 m beams) load so that the area is conserved with two-way distribution; no slab object is defined. The wind is converted to a storey force according to the storey-height share and is applied in the +x and +y directions (49.88 kN in the x direction and 59.85 kN in the y direction in total); the rigid diaphragm and six degrees of freedom are active. The design combinations are those of Negrin and Chagoyén: $1.2D + 1.6L$; $1.2D + 0.8W$; $1.2D + 1.4W + 0.5L$ and $0.9D + 1.4W$. The wind factors differ from those of ACI 318-14 Table 5.3.1; a variant in which the wind factors follow the ACI form has not been run and is planned as a sensitivity analysis if the campaign is carried out.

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

The vertical loads are derived from Turkish standards. The residential floor live load is 2.0 kN/m² (TS 498:2021 Table 6; TSE, 2021), and no live-load reduction is applied. The snow load on the roof is 0.75 kN/m² for snow region 1 and an altitude of 0-200 m, with the shape coefficient taken as $\mu = 1$. The unit weight of reinforced concrete is 25 kN/m³ and the slab thickness is 150 mm. The additional dead load of a normal floor is 3.12 kN/m² (the sum of screed, floor covering, ceiling plaster and interior partition walls); the exterior wall is applied to the beams as a line load of 5.6 kN/m. A ±20% sensitivity analysis of the dead load has not been carried out in this study; it is planned for the final designs. The additional dead load of the roof (slope and protection screed, insulation and ceiling plaster) is assumed to be 2.5 kN/m²; no source has been entered for the layer thicknesses behind this value, which are assumptions, and the layer table is given in the Supplementary Material (Table S3). The optimisation model transfers the loads to the beams as line loads; the ETABS model uses area loads, a membrane slab and a rigid diaphragm, and the total storey weights of the two models are equalised (gate V3-G, Supplementary Table S1).

The constraint set of Example 3 is given in Table 2 and the capacity-design chain in Section 2.2. Selected designs are re-analysed in ETABS; the selection rule, which was defined after the data were seen, and the re-analysis procedure are given in the Supplementary Material.
