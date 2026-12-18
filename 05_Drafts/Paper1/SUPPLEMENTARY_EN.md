# Supplementary Material

## S1. ETABS-OAPI comparison and re-analysis

Program outputs are compared with ETABS (version 22.6.0) through the OAPI. The comparison consists of sequential gates (V0-V5); each gate is evaluated against its threshold, and a gate that is not passed is reported as not passed. The thresholds were written before the ETABS reading concerned. A threshold is not relaxed to make a design pass.

Gate V0 (environment) records the ETABS and OAPI versions, the build environment, the success of building from source, and the SHA-256 digests of the binaries used. Gate V1 (model) checks geometry, loads, combinations, materials and group definitions against the source document and the description in the paper. Gate V2 tests whether the results produced by the program and by ETABS for the same model and load (periods, base shear, displacement, member forces, column demand/capacity ratio, beam reinforcement) agree within the thresholds. Gate V3 covers the writing of the designs reported in the paper into ETABS, re-analysis without correction, and reading of the design capacity ratios. Gate V4 is the manual check of the drift unit chain. Gate V5 tests the agreement of the cost table with the formula-based Excel file and with the objective value of the program (≤ 0.5%).

The V3 gates for Example 3 are summarised in Table S1. ETABS does not include the fibre contribution to section strength and capacity shear; the ETABS result for fibre designs therefore works with the plain reinforcement and is labelled "ETABS without fibre contribution". A direct ETABS test of fibre sections is made with the variant of the same sections with fibre set to zero. The fibre contribution and the capacity chain are checked additionally with a formula-based second-implementation Excel calculation written by the authors; every cell is a formula, and the inputs are frozen values taken from ETABS.

Table S1. ETABS comparison gates of Example 3 (thresholds written before the ETABS readings)

| Gate | Criterion | Threshold |
|:---|:---|:---|
| V3-FE1 | Periods (12 modes), program ↔ ETABS | ≤ 0.5% |
| V3-FE2 | Base shear | ≤ 0.5% |
| V3-FE3 | Corner displacement (5% accidental eccentricity) | ≤ 0.5% |
| V3-FE4 | Member forces: static; with mode combination | ≤ 0.1%; ≤ 0.5% |
| V3-G | Total storey weight and sum of reactions | ≤ 0.1% |
| V3-CD1 | Number of column × combination cases with ETABS D/C > 1 but program ≤ 1 | 0 |
| V3-CD2 | Column D/C, program / ETABS | ≥ 0.95 |
| V3-CD3 | Critical column D/C, difference on the unsafe side | ≤ 5% |
| V3-B1 | Required beam $A_s$, program / ETABS | 0.98-1.10 |
| V3-B1b | ETABS required $A_s$ / $A_s$ provided by the program (plain designs) | ≤ 1 |
| V3-B2 / B2b | Gravity $A_v/s$, program / ETABS; raw ETABS requirement / provided | 0.98-1.02; ≤ 1 |
| V3-B3 | Capacity shear, program / ETABS | ≥ 0.95 |
| V3-CV | Column capacity shear, program ≥ ETABS | ≥ 1.00 |
| V3-JT | Joint shear ratio, program ↔ ETABS | ±5% |
| V3-SCWB | $\Sigma M_{nc}/\Sigma M_{nb}$; program must not exceed ETABS on the unsafe side | ≤ 2% |
| V3-DR; V3-Q | Drift and stability index (post-processed from ETABS output) | ≤ 0.5%; ≤ 1% |
| V3-N | Beam axial tension $P_t/(\phi f_y A_s)$ | ≤ 2% (negligible) |

In Example 3 the components compared with ETABS output are the column P-M-M capacity ratio, the required beam reinforcement, the gravity and capacity shear reinforcement, the column capacity shear, the joint shear and the strong-column ratio. Program checks such as the confinement-zone tie layout, the TBDY dimension-ratio limits and ACI 18.7.2.1(b), the stability index $Q$ (not computed in ETABS) and the intermediate magnification values ($EI_{eff}$, $\beta_{dns}$, $P_c$; not readable through the OAPI) cannot be compared directly with ETABS. For these components, force and displacement output is taken from ETABS and post-processed, or checked by a second-implementation calculation, and each row is marked with one of the labels PROGRAM, ETABS direct, ETABS without fibre contribution, ETABS mapped or second implementation.

For Examples 1 and 2 the comparison follows the same gate scheme; because the constraint sets differ, the gates are defined in plans specific to these examples (force comparison, column and beam demand/capacity ratios, the deflection leg, and the Excel check of the fibre contribution). For Example 1 the thresholds were written on 2026-11-20 before the first ETABS pass and were not changed from the V2-a step. [A45] The rule that selects the designs re-analysed in ETABS was defined after the results were seen; the rule and the selection scripts are recorded.

## S2. Pre-design and run arms (details)

Pre-design of Example 3. In the first stage (guided scaling) a generous starting design is made feasible by raising by one step the columns and beams of the storey concerned if a drift or stability violation exists, and all groups if any other violation exists. In the second stage (fully stressed design, FSD) groups whose utilisation is below a trigger are reduced by one step, beams before columns (column demand/capacity ratio 0.85, beam reinforcement ratio 0.7); if the frame stays feasible the step is kept, otherwise it is reverted and the group is frozen. The output is the starting design $\mathbf{x}_0$ and a search box for each variable: the box lies between 2 steps below and 3 steps above the pre-design index and is clipped to the pool limits. Concrete class, fibre type and fibre dose are not narrowed in the box. The function evaluations of the pre-design are included in the total budget; the budget left for the search is the total FE minus the pre-design FEs and is recorded in each run log.

Fibre scenario. The pre-design is repeated with the fibre capacity model and with the same (fibre type, dose) pair in all four beam groups: two fibre types and five positive dose values, plus the plain candidate, form a grid, and the candidate with the lowest penalised cost becomes the starting design. The function evaluations of all candidates are included in the budget. In the plain scenario the pre-design is made with the plain capacity model.

Run arms. The legacy arm (code name R) is the old layout without variable derivation and without pre-design (44 variables in the design vector, of which 36 vary in the plain scenario; random start, full pool). The derived arm (A) derives the column reinforcement ratio and the column concrete class from the design rules and thereby reduces the number of variables to 24 (32 in the fibre scenario). The PD-start arm (C) adds the pre-design starting point to the derived arm; the PD-box arm adds the pre-design box to the PD-start arm.

## S3. Additional load assumptions of Example 3

Table S2. Additional load assumptions of Example 3 (thicknesses are assumptions; no source has been entered for them)

| Item | Derivation | Value | Basis |
|:---|:---|:---|:---|
| Reinforced concrete unit weight | 24 + 1 | 25 kN/m³ | EN 1991-1-1 Table A.1; TS ISO 9194 Annex A |
| Slab self-weight | 0.150 m × 25 | 3.75 kN/m² | slab thickness 150 mm (assumed); computed by the program |
| Screed, normal floor | 21 kN/m³ × 0.05 m | 1.05 kN/m² | unit weight TS ISO 9194; thickness assumed |
| Floor covering | 24 kN/m³ × 0.02 m | 0.48 kN/m² | unit weight TS ISO 9194; thickness assumed |
| Ceiling plaster | 19 kN/m³ × 0.015 m | 0.29 kN/m² | EN 1991-1-1 Table A.1; thickness assumed |
| Interior partition wall (8.5 cm hollow brick, plastered) | 1.50 kN/m² of wall × 2.5 m × 0.35 m/m² | 1.3 kN/m² | unit weight range TS ISO 9194; wall density per plan area assumed |
| Additional dead load, normal floor (sum, self-weight excluded) | 1.05 + 0.48 + 0.29 + 1.3 | 3.12 kN/m² | |
| Exterior wall (13.5 cm hollow brick, plastered), line load on beams | 2.23 kN/m² × 2.5 m | 5.6 kN/m | wall thicknesses (assumed) |
| Roof additional dead load (slope and protection screed, insulation, ceiling plaster) | about 0.10 m × 21 kN/m³ = 2.1; insulation and waterproofing about 0.15; plaster 0.29 | about 2.5 kN/m² | layer thicknesses assumed; no source entered |
| Floor live load | | 2.0 kN/m² | TS 498:2021 Table 6; no live-load reduction |
| Snow load, roof | | 0.75 kN/m² | TS 498:2021, snow region 1, 0-200 m; shape coefficient 1 |

## S4. Literature search protocol

The search for studies that optimise frames with fibre-containing concrete (Introduction) was carried out on 2026-12-01 with the following sources. Crossref bibliographic queries (`query.bibliographic`): "steel fibre reinforced concrete frame structure optimum design cost fibre volume fraction metaheuristic"; "optimization of fiber reinforced concrete beam cross-section and fiber content minimum cost design code"; "celik lifli betonarme cerceve optimizasyon meta sezgisel maliyet"; "multi-objective optimization steel fibre reinforced concrete structural elements cost carbon fibre dosage"; "structural optimization fibre reinforced concrete frames seismic steel fibers reduced reinforcement cost comparison"; "life cycle cost steel fibre reinforced concrete beams replacing stirrups cost saving optimisation"; "optimum design steel fiber reinforced concrete beams genetic algorithm cost"; "cost optimization of steel fibre reinforced concrete beams flexure shear metaheuristic"; "steel fiber reinforced concrete beams optimum design harmony search"; "reinforced concrete frame optimization ETABS OAPI metaheuristic"; "ETABS API integration optimization reinforced concrete building metaheuristic". Web searches: "steel fiber OR steel fibre reinforced concrete frame structure cost optimization metaheuristic fiber content design variable ETABS"; "optimum design of steel fiber reinforced concrete frame structures metaheuristic cost optimization fibre dosage beams"; "optimization of reinforced concrete beams with steel fibers minimum cost fibre dosage genetic algorithm OR harmony search OR particle swarm fib Model Code".

The databases used were Crossref, the open web and, on 2026-12-15, Scopus. The Scopus search (16 queries on frame optimisation with fibre-containing concrete, metaheuristic RC frame optimisation, SFRC section models and SFRC beam tests; title, abstract and keyword fields, 2000-2026, English, the 50 most cited records per query) gave 46 candidate records, which were assessed from titles and bibliographic data only; the full texts of 11 beam-test candidates were read after the screening (the comparison of Section S7 uses one of them). Web of Science, Google Scholar and full-text search in publisher platforms were not used. Turkish literature (DergiPark, national thesis database) was searched only with one Crossref query and is not covered adequately. No date filter was applied to the Crossref and open-web searches; the Scopus search was limited to 2000-2026 and to the 50 most cited records per query. Studies of single-element SFRC beam or slab cost optimisation (not frames) were not searched separately in Crossref or the open web. The Scopus records were ranked by citation count, so recent studies with few citations may be missing. Repetition of the search in Web of Science is recommended before submission.

## S5. Notes on the comparison with the beam tests of Conforti et al. (2013)

The comparison was run with the characteristic length $l_{cs} = 0.7h$ (the value used in the $M_{pr}$ path of the program), with $l_{cs}$ of 100 mm and 200 mm and with the rigid-plastic law as sensitivity variants. The iterative rule of Eq. 20 ($l_{cs} = \max(h - c, 0.2h)$), which the production design path of the program uses, was not run separately; the comparison therefore does not test that rule. The multiplier sensitivity on the published $f_R$ values (0.8 and 0.6) is post hoc and was not pre-registered: mean ratio of measured to computed moment $R$ of the eight fibre beams 1.028, 1.051 and 1.075 at the multipliers 1.0, 0.8 and 0.6.

A directional note on a further test series: in Pająk and Wandzik (2021) the ratio in their Table 7 is +21.1% where the authors state 20%; no calculation was made with these data.

## S6. Derivation of reinforcement from the design variables (pseudo-code)

The pseudo-code follows the code; constants are those of the code (N, mm, MPa; $f_y = f_{yt} = 420$ MPa). Reinforcement is not selected as bar diameters and counts in the beams: the required steel areas are continuous quantities, and the cost uses area times length times density. Column bars are counted for a 20 mm bar; ties and stirrups are 10 mm with two legs (beams) or one leg per supported perimeter bar (columns).

Algorithm S6-1. Evaluation of one design vector (Example 3)

```
Input: design vector x (group sections, beam concrete class, fibre type and dose per beam group)
1  Decode x into column groups (b, h) and beam groups (bw, h, class, fibre or none).
   Column rho and column class are NOT in x in the derived arms (A, C, PD-box).
2  Column class: set every column group to C30.
3  Analyse the frame (gross sections; load combinations of the example).
4  For each column group g: if the P-M demand/capacity ratio of g (rho = 4 %) > 1 in C30,
   set the class of g to C40 and mark "switched". If switched, analyse the frame again.
5  Beams, for each beam group (envelope over all members of the group):
   5a  d = h - 60 ;  Mu_top, Mu_bot = envelope of hogging / sagging moments over all combinations
   5b  As_req = steel area giving phi*Mn >= Mu (plain: ACI closed form with phi iteration;
       fibre: bisection on As, 60 steps, characteristic length l_cs = max(h - c, 0.2 h) iterated)
   5c  As_min = max( ACI 9.6.1.2 minimum , 0.8 f_ctd / (f_y/1.15) * bw * d )
   5d  As_top = max(As_req_top, As_min) ;  As_bot = max(As_req_bot, As_min, 0.5 As_top)
   5e  constraints: As <= 0.02 bw d ;  eps_t >= 0.004 at the provided area
6  Column rho (derived arms): for each column group g
   6a  rho_i = 1 % + 0.25 % * i, i = 0..12 ; D/C(rho) does not increase with rho
   6b  if D/C(rho_0) <= 1: i = 0; elseif D/C(rho_12) > 1: i = 12; else bisection for the smallest i with D/C <= 1
   6c  repeat up to 13 passes: evaluate the strong-column condition (ACI 18.7.3.2) at every joint;
       for each violating joint raise i by one step for every column group meeting at the joint (i <= 12);
       stop when no joint raises a group
   6d  number of bars N = ceil(rho b h / A_bar), at least 4, made even (A_bar = pi 20^2 / 4);  As_col = N A_bar
7  Column ties (confinement zone length L_k, spacings S_conf and S_mid), per direction d:
   Ash/s = bc * max( 0.3 (Ag/Ach - 1) f'c/f_yt , 0.09 f'c/f_yt , axial term when Pu is high )  (ACI Table 18.7.5.4)
   Av/s (shear) = max(Ve/phi - Vc, 0) / (f_yt d_eff), Ve from the probable moment strengths (capacity design)
   S_conf = max(50, min( s_lim , legs * A_tie / max(Ash/s, Av/s) )),  s_lim = min(least dim/4, 6 db, s_o)
   S_mid = min(6 db, 150, legs * A_tie / (Av/s outside the confinement zone))
8  Beam stirrups: Ve = (Mpr_top + Mpr_bot)/ln + gravity shear (Mpr with 1.25 f_y, phi = 1)
   Vc = 0 in the confinement zones when the earthquake part of Ve >= Ve/2 (ACI 18.6.5.2); the fibre part is also 0
   Av/s_conf = max( (Ve/phi - Vc_conf)/(f_yt d), Av,min/s );  S_conf = max(50, min(Av/(Av/s_conf), d/4, 6 db, 150))
   S_mid = max(50, min(Av/(Av/s_mid), d/2, 300)), with Vc (plain) or the fibre shear strength acting
9  Quantities per member: concrete b*h*clear length; formwork (column 2(b+h) L, beam (b + 2 max(h - slab, 0)) L);
   longitudinal steel A_s * density * centre-to-centre length; stirrups/ties = number of sets * length per set * area * density
   (number of sets from the zone lengths and spacings; one extra set per member; hooks 12 dtie per hook)
10 Cost = sum over members of Cost.Member (class price * volume + formwork + reinforcement + fibre dose * volume * price)
   (Table 1 prices; stirrup/tie mass at the small-diameter price, longitudinal mass at the large-diameter price)
11 Constraints g_j (22 types); group violation = max(0, max over members of g); T = sum of group violations;
   F_pen = F (1 + T)^2 ; F_pen = F when T = 0
```

Differences in Examples 1 and 2 (gravity regime, ACI 318M-14 without Chapter 18): steps 6c, 7 and 8 are replaced as follows. Column rho: the same grid and bisection of step 6b without the strong-column pass. Beam steel: As_bot = max(As_req_bot, As_min) (no 50 % rule, no 2 % cap); the axial tension of the group is added where present; for fibre beams the capacity is the fixed point of the characteristic length. Beam stirrups: one spacing per group, Av/s = max((Vu/phi - Vc,f)/(f_yt d), Av,min/s when Vu > 0.5 phi Vc), S = min(Av/(Av/s), s_max) with s_max = d/2 (600 mm) or d/4 (300 mm) when Vs > 0.33 sqrt(f'c) bw d (ACI Table 9.7.6.2.2), Vu at distance d from the support face. Column ties: one spacing, s <= min(16 db, 48 dtie, least dimension) (ACI 25.7.2.1(b)), Av,min and shear as for beams, with Vc from ACI 22.5.6.1 or 22.5.7.1. In Example 1 the column class is C30 fixed; in Example 2 it is a design variable.

Assumptions of the code that affect the quantities (all marked as assumptions in the code): cover to bar centroid 60 mm (cover 40 mm, tie 10 mm, half of a 20 mm bar); tie centreline 45 mm; longitudinal bars run over the centre-to-centre length without laps or development lengths; hook length 12 dtie; beam bar diameter 20 mm in the 6 db spacing limit and in the joint-width condition; no reduction of the tie quantity in the joint. The cost is therefore a material and formwork quantity cost under these detailing assumptions and not a detailed bar schedule.

## S7. Notes on the comparison with the beam tests of Meskenas et al. (2021)

The series has 11 beams (three plain and eight fibre beams) of 280 × 300 mm, in three reinforcement ratios, tested in four-point bending (span 3000 mm). The EN 14651 residual strengths and the cylinder strength were measured for the same concrete batches. Numerical values of the measured moment capacity are not tabulated in the publication; they were read from the moment-curvature plots (Fig. 8, 300 ppi raster, assumed reading uncertainty ±1 kN·m from the line thickness). The moment values were read before the pre-registration was sealed and the bands were pre-registered before the model was run; the $f_R$ values of the publication were used as reported and treated as test means, with the same limits as in the comparison of Section S5.

Moments are the end points of the curves read from Fig. 8. Ratio of measured to computed moment of the three plain beams: 0.682, 0.995 and 1.024 (band 0.93-1.07); the criteria for the fibre beams were interpreted only if this band was met, and it was not. The sensitivity variants ($l_{cs}$ of 100 mm and 200 mm, rigid-plastic law, $f_R$ multipliers 0.8 and 0.6, measured moment ±1 kN·m and with the self-weight moment added) did not change this outcome. In the series with the highest reinforcement ratio the measured moments are 21-32% below the computed flexural capacities and the publication does not report the failure mode. The rule of Eq. 20 was not run separately.

Table S7-1. Meskenas et al. (2021), main configuration ($f_R \times 1.0$, $l_{cs} = 0.7h = 210$ mm): measured moment (read from Fig. 8, ±1 kN·m assumed), computed moment and ratio of measured to computed moment; PC = plain beam, SFRC = fibre beam.

| Beam | Measured moment (kN·m) | Computed moment (kN·m) | Ratio (measured/computed) |
|---|---|---|---|
| S1-PC1 | 83.4 | 122.29 | 0.682 |
| S1-SFRC1_0.5 | 98.5 | 125.99 | 0.782 |
| S1-SFRC1_1.0 | 100.5 | 131.67 | 0.763 |
| S1-SFRC1_1.5 | 105.6 | 133.78 | 0.789 |
| S2-PC1 | 70.0 | 70.34 | 0.995 |
| S2-SFRC1_0.5 | 81.7 | 74.51 | 1.097 |
| S2-SFRC1_1.0 | 81.6 | 79.68 | 1.024 |
| S2-SFRC1_1.5 | 86.2 | 79.80 | 1.080 |
| S3-PC2 | 50.2 | 49.02 | 1.024 |
| S3-SFRC2_0.3 | 59.2 | 49.61 | 1.193 |
| S3-SFRC2_0.6 | 59.9 | 51.62 | 1.161 |

In none of the sensitivity variants was the plain-beam criterion met.

## S8. Fibre price sensitivity

The main scenario uses a fibre price of 90 TL/kg. This section reports how the result depends on the price. Three calculations are used. The first keeps the section dimensions fixed and asks at which fibre price the fibre design reaches the cost of the plain design; the lowest such price over the designs examined is reported, and it is not a bound of the problem because the sections are not optimised again. The second is a search at a fibre price of zero. The third is a check of the deflection model. A search at zero price is a different objective function from the search at 90 TL/kg, so the two are not tested against each other.

### S8.1 Example 1 (two-dimensional frame)

*Search at zero fibre price.* The search was repeated with a fibre price of 0 TL/kg (30 runs per method, 10,000 FE). The lowest cost found was 234,190.76 TL (BBO and TSA; ABC 234,655.82 TL). The lowest cost of the plain scenario is 236,456.22 TL. The difference between the scenarios is therefore 2,265.46 TL, or 0.958%, in the median of TSA, which equals its lowest cost (BBO: -2,230.44 TL, -0.943%; ABC: +447.20 TL, +0.189%). A positive fibre dose was selected in 30 of 30 runs at 0 TL/kg, but in 0 of 30 runs of BBO and TSA and in 4 of 30 runs of ABC at 90 TL/kg. The lowest cost of an ABC run with a positive dose at 90 TL/kg is 242,093.21 TL (40 kg of fibre), which is more expensive than the plain design. No p value is given for the zero-price comparison: at a price of zero the plain design space is a subset of the fibre design space, so the test would measure the search success and not the effect of the fibre. The saving at zero price comes together with smaller sections and is not a statement on the economy of fibres at the real price. [A46]

*Lowest break-even price over the designs examined.* For the 44 distinct final vectors of the zero-price runs (90 runs), the section dimensions were fixed, the fibre type and dose of every subset of the beam groups were varied, the reinforcement was derived again, and the fibre price was found at which the total cost equals that of the best plain design (236,456.22 TL). The result is the lowest such price over these designs and not the break-even price of the problem. The same calculation was made with the published residual flexural strengths multiplied by 0.6, 0.8, 1.0 and 1.2.

Table S8-1. Lowest fibre price (TL/kg), over the 44 designs examined, at which a fibre design with fixed sections reaches the cost of the best plain design, Example 1.

| Residual strengths multiplied by | 0.6 | 0.8 | 1.0 | 1.2 |
|:---|---:|---:|---:|---:|
| All subsets of the beam groups | 5.15 | 7.23 | 9.81 | 13.58 |
| All three groups with fibre | 5.15 | 7.23 | 9.47 | 11.90 |

The fibre price of 90 TL/kg is between 6.6 and 17.5 times the values of the first row. A rough scale for an upper value was also computed: the smallest feasible fibre section of each beam group (fibre mass 40 kg) gives (236,456.22 - 234,190.76)/40.00 = 56.64 TL/kg. This is an approximate scale and not a bound, because the fibre-free cost used in it (234,190.76 TL) is not proven to be the minimum. Neither number says that fibres are or are not economical in general, since the designs were not optimised again and one fibre product and one price level were used.

*Sensitivity to the deflection model.* The deflection limit ℓ/480 is checked under patterned live load with the envelope of the smallest effective moment of inertia. This rule (used in the fourth search campaign of Example 1; the first three campaigns used less strict checks) was added after the results of the earlier campaigns had been seen and is therefore a post hoc rule. Table S8-2 gives the worst ratio of computed deflection to the limit (a value above 1 means that the limit is exceeded) for the best plain design (P), the best design of the zero-price search (F0) and the same sections as F0 with the fibre set to zero (F0Z).

Table S8-2. Ratio of computed to permitted deflection under changed assumptions, Example 1.

| Variant | P | F0 | F0Z |
|:---|---:|---:|---:|
| Base (axis span, no sustained share of live load, Branson, envelope) | 0.6962 | 0.9847 | 0.9548 |
| Clear span instead of axis span | 0.7459 | 1.0365 | 1.0051 |
| Sustained share of live load 0.25 | 0.7744 | 1.0796 | 1.0463 |
| Sustained share of live load 0.50 | 0.8527 | 1.1746 | 1.1377 |
| Instantaneous dead-load deflection counted | 0.8877 | 1.2871 | 1.2493 |
| Bischoff effective moment of inertia | 0.8124 | 1.0572 | 1.0208 |
| Branson, per load case | 0.6966 | 0.9843 | 0.9545 |
| Gross section (upper limit, not an estimate of the fibre stiffness) | 0.3275 | 0.4605 | 0.4605 |
| Share 0.25 and Bischoff | 0.8785 | 1.1423 | 1.1031 |
| Share 0.25, Bischoff and clear span | 0.9413 | 1.2024 | 1.1612 |

The plain design stays at or below 0.95 in all variants (largest value 0.941). The zero-price design F0 meets the limit only in the base case, in the case with Branson per load case and in the gross-section limit; with the other assumptions it exceeds the limit. The same sections without fibre exceed it in the same variants, so the exceedance is a property of the 500 mm beam over a span of 6 m and not of the fibre. The plain-section variant F0Z costs 237,504.92 TL, which is 1,048.70 TL more than P, and about 68% of the non-fibre saving of F0 comes from a flexural credit for fibre that ACI 318-14 does not recognise. F0 is therefore considered to meet the deflection limit only under the stated deflection model.

### S8.2 Example 3 (three-dimensional frame, 116 members)

*Fixed-section calculation at zero price.* Sections and column reinforcement of the final designs of the plain scenario (arm A, all-variable moves) that satisfy all constraints were kept (26 designs of BBO and 30 designs of TSA). For each design the fibre type and the dose index of the four beam groups were varied over the fibre grid, the fibre price was set to zero, and the residual strengths were multiplied by 0.8, 1.0 and 1.2. The cost change Δ is the cost without the fibre charge minus the cost of the plain design with the same sections. A negative Δ means that fibre at price zero lowers the cost of this design.

Table S8-3. Fixed-section calculation at a fibre price of zero, Example 3.

| Method | Configurations | Configurations with Δ < 0 | Δ (TL), minimum / median / maximum | Break-even price of the configurations with Δ < 0 (TL/kg), minimum / median / maximum |
|:---|---:|---:|:---|:---|
| BBO | 780 | 149 | -4,448 / 15,016 / 21,164 | 0.884 / 2.054 / 4.337 |
| TSA | 900 | 404 | -10,814 / 10,199 / 20,991 | 0.671 / 2.129 / 8.022 |

Δ is positive in 631 of the 780 configurations of BBO and in 496 of the 900 configurations of TSA. The largest saving of one configuration is 4,448 TL for BBO and 10,814 TL for TSA, which is 0.3% and 0.8% of the cost of the plain design with the same sections. In no configuration with a negative Δ is the break-even price above 8.1 TL/kg, and the medians of these configurations are about 2 TL/kg. Configurations with a negative Δ are 149 of 780 (19.1%) for BBO and 404 of 900 (44.9%) for TSA; in the others fibre at price zero does not lower the cost and no break-even price exists. These values do not show that fibre is or is not economical at 90 TL/kg. The calculation fixes the sections, does not optimise again, uses one source of residual strengths, assumes a fibre contribution of zero in the confinement zones and uses the capacity assumptions of the section model. [A47]

*Search at zero price.* This search is a post hoc addition made after the main series had been seen. It used BBO only, with the all-dimension move, arm A, 10 runs (seeds 1001-1010) and 10,000 FE, and a fibre price of 0 TL/kg. The lowest of the 10 runs is 1,392,753 TL with 1,022 kg of fibre. The lowest cost of the plain scenario is 1,386,277 TL, taken from 30 runs. The sample sizes differ (10 and 30 runs), so the comparison is between the lowest costs of two different numbers of runs. The search at zero price did not find a design cheaper than the plain best; this is a search outcome and not a bound, and it is not a statement on the economy of the fibre. [A48]

## S9. One-dimension move of BBO and TSA

In the second stage, BBO and TSA were run with a move that changes one randomly chosen dimension (k = 1), as ABC does. The main series later used the all-dimension move for BBO and TSA, run again with the same seeds (1001-1030) and the same arms. The one-dimension series was chosen after the first-stage results had been seen and is therefore a post hoc variant. Both series have 30 runs per cell and an upper limit of 10,000 FE including the FE of the pre-design. All runs found a feasible design. The two series were run with different builds of the program (hash prefixes a2b418c2 for the one-dimension series and c1a95951 for the all-dimension series); bit-for-bit agreement of the two builds was checked for the seeds 1001-1003 of BBO and TSA only. In the fibre cells TSA arm C, TSA PD-box and BBO PD-box, the all-dimension series used a fibre-capacity pre-design of 363 FE instead of 44 FE, which leaves 9,637 instead of 9,956 FE for the search (3.2% less), so the budgets of the two series are not equal in these cells.

Table S9-1. Median final cost (TL) of the all-dimension move (main series) and the one-dimension move, with the Holm-adjusted p value of the Mann-Whitney U test (m = 12) and A12 (probability that an all-dimension run is cheaper).

| Method | Scenario | Arm | All-dimension | One-dimension | One-dimension dearer by (% of all-dimension median) | p (Holm) | A12 |
|:---|:---|:---|---:|---:|---:|---:|---:|
| TSA | plain | A | 1,427,926 | 1,440,825 | 0.9% | 0.0026 | 0.76 |
| TSA | plain | C | 1,423,950 | 1,427,864 | 0.3% | 0.395 | 0.56 |
| TSA | plain | PD-box | 1,424,611 | 1,462,542 | 2.7% | 9.4e-11 | 1.00 |
| TSA | fibre | A | 1,439,234 | 1,467,811 | 2.0% | 0.028 | 0.69 |
| TSA | fibre | C | 1,447,546 | 1,466,229 | 1.3% | 0.011 | 0.72 |
| TSA | fibre | PD-box | 1,424,611 | 1,477,556 | 3.7% | 2.5e-10 | 1.00 |
| BBO | plain | A | 1,400,709 | 1,503,872 | 7.4% | 3.0e-10 | 1.00 |
| BBO | plain | C | 1,403,512 | 1,493,623 | 6.4% | 3.0e-10 | 1.00 |
| BBO | plain | PD-box | 1,432,446 | 1,483,992 | 3.6% | 3.0e-10 | 0.99 |
| BBO | fibre | A | 1,406,575 | 1,590,540 | 13.1% | 3.0e-10 | 1.00 |
| BBO | fibre | C | 1,406,962 | 1,575,109 | 11.9% | 3.0e-10 | 1.00 |
| BBO | fibre | PD-box | 1,434,218 | 1,545,385 | 7.7% | 3.0e-10 | 1.00 |

In all twelve cells the median of the all-dimension move is lower than that of the one-dimension move, by 0.3% to 13.1% of the all-dimension median. The difference is larger for BBO than for TSA, and in one cell (TSA, plain, arm C) no difference is detected after the Holm correction (p = 0.395, A12 = 0.56). This is a statement on the two move rules of the two methods in this problem and not on the ranking of the methods. [A49]

## S10. First stage and the legacy arm R

The first stage compared the four arms of Example 3 at a budget of 1,000 FE (30 runs per method, scenario and arm; 720 runs). Arm R is the legacy layout without variable derivation and without pre-design (44 variables in the design vector, 36 varying in the plain scenario). The pre-design of the arms C and PD-box uses 33 FE (plain) and 44 FE (fibre scenario), which are included in the 1,000 FE.

Table S10-1. Median cost (TL) at 1,000 FE and number of runs with a feasible final design (of 30), first stage, Example 3.

| Arm | Method | Plain, median | Plain, feasible | Fibre, median | Fibre, feasible |
|:---|:---|---:|---:|---:|---:|
| R | ABC | 2,226,203 | 25 | 2,296,774 | 23 |
| R | BBO | 1,959,431 | 30 | 2,054,820 | 30 |
| R | TSA | 1,994,386 | 30 | 2,124,787 | 30 |
| A | ABC | 1,784,096 | 30 | 1,902,464 | 26 |
| A | BBO | 1,635,948 | 30 | 1,715,640 | 30 |
| A | TSA | 1,649,120 | 30 | 1,724,814 | 30 |
| C | ABC | 1,646,599 | 30 | 1,651,566 | 30 |
| C | BBO | 1,639,203 | 30 | 1,664,921 | 30 |
| C | TSA | 1,641,834 | 30 | 1,664,921 | 30 |
| PD-box | ABC | 1,656,152 | 30 | 1,658,788 | 30 |
| PD-box | BBO | 1,580,546 | 30 | 1,639,376 | 30 |
| PD-box | TSA | 1,564,591 | 30 | 1,623,480 | 30 |

The pooled median over the three methods (runs without a feasible design counted as infinite cost) is 2,026,241 TL for arm R in the plain scenario, against 1,651,929 TL (A), 1,644,253 TL (C) and 1,591,592 TL (PD-box); in the fibre scenario it is 2,125,877 TL for arm R, against 1,747,943 TL, 1,664,921 TL and 1,647,458 TL. Arm R is more expensive than every other arm in every cell, and in all comparisons of arm R with another arm the Holm-adjusted p value (m = 48) is at most 2.9e-05 and A12 is at most 0.15. The median first feasible design appears after 108 to 250 FE in arm R, after 40 to 82 FE in arm A, and at the first FE in the arms C and PD-box (these start from the pre-design). Arm R is therefore kept as an ablation arm, and the main series uses the derived arms. The arm rule fixed before the second stage selected the PD-box arm; the main series uses arms A and C, and the PD-box arm is a control arm because the box did not pass the coverage test (Section 3.4.1 of the main text). The first-stage results do not allow a statement on the final cost at 10,000 FE. [A50]

## S11. Selection of the designs re-analysed in ETABS

The designs that were re-analysed in ETABS (Section 3.6 of the main text) are a selected set. The selection was made after the optimisation results were known and is not a random sample.

*Example 3.* The design vectors were extracted by script from the 1,050 run files of the second and third stage (these include 10 zero-price runs and the 20,000 and 30,000 FE control runs); 964 of them are feasible. The criterion was the lowest cost among the feasible final designs. Every vector was evaluated again with the frozen program version, and the design was kept only if it was feasible and its cost agreed with the run file to within 0.001%. The set contains the cheapest feasible plain design (1,386,277.29 TL, BBO, all-dimension move), a plain design of a different method with a different section set (1,410,278.23 TL, ABC; this design comes from a 20,000 FE control run with the one-dimension move, so its budget differs from that of the 10,000 FE series), the cheapest feasible design of the all-dimension series that contains fibre, the same sections without fibre, and a design chosen because a main constraint of the optimisation is active in it, taken from a 20,000 FE one-dimension control run of TSA in the plain scenario [A51]. Designs with a positive fibre dose are rare in the main series (7 of 180 runs of the all-dimension fibre series, 5 of them feasible), so a fibre design is not representative of the series. For every selected design the smallest margin of each main constraint was computed with the program, to check that the set covers the constraints on which the optimisation relies.

*Example 1.* The design vectors were extracted by script from the run files of the fourth search campaign (see S8.1) and re-evaluated with the program (feasible, cost equal). The set contains the best plain design, the cheapest design with a positive fibre dose at 90 TL/kg (242,093.21 TL, 40 kg of fibre), the best design of the zero-price search (F0, 234,190.76 TL) and the same sections without fibre (F0Z). The rule was fixed after the optimisation results were available. [A52]

For both examples the comparison with ETABS in the selected designs is a test of the constraint evaluation in the region that the optimisation exploits most; the gates that failed are listed in Section 3.6 of the main text. It is not a statement on all designs found, and it is not a verification of the fibre contribution, because ETABS does not include the fibre contribution to section strength.
