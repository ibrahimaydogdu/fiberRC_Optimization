# Supplementary Material

## S1. ETABS-OAPI comparison and re-analysis

Program outputs are compared with ETABS (version 22.6.0) through the OAPI. The comparison consists of sequential gates (V0-V5); each gate is evaluated against its threshold, and a gate that is not passed is reported as not passed. The thresholds were written before the ETABS reading concerned. The same agent (an AI assistant used by the authors) wrote and approved them; the independent review by an internal critic and the senior author followed. The definition of gate V3-CD3 was corrected after the V2i step: the plan had described it as not being a gate, which disagreed with the V2i table. A threshold is not relaxed to make a design pass.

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

For Examples 1 and 2 the comparison follows the same gate scheme; because the constraint sets differ, the gates are defined in plans specific to these examples (force comparison, column and beam demand/capacity ratios, the deflection leg, and the Excel check of the fibre contribution). For Example 1 the thresholds were written on 2026-11-20 before the first ETABS pass and were not changed from the V2-a step. For Example 2 the gate plan is a draft that has not been frozen (the freezing date is open) and no campaign has been run; its thresholds are to be fixed in writing before the best designs found in the campaign are analysed. The rule that selects the designs re-analysed in ETABS was defined after the results were seen; the rule and the selection scripts are recorded.

## Supplementary items

Items S-1 to S-20 list the test, comparison and sensitivity results available for the Supplementary Material. All items are drafts; none is released to the main text before the Critic and IA gates. (The item labels S-n differ from the gate S2, the comparison of the fibre section model with experiments.)

| No. | Item | Source (project root relative) | Status |
|:---|:---|:---|:---|
| S-1 | Example 1 model unit tests (T1-T27) | `03_Code_Execution/ex2_work/Ex2Model.Tests/Program.vb` | DRAFT, awaiting Critic |
| S-2 | Bit-level regression of the plain path (PCR-23) | `03_Code_Execution/ex2_work/regression_pcr23/` | DRAFT, awaiting Critic |
| S-3 | Example 3 binary regression (Phase 2 vs Phase 3) | `04_Results/regression_dll/; 04_Results/regression_phase2_phase3/` | DRAFT, awaiting Critic |
| S-4 | Stale-lcs audit | `04_Results/ex2/o1_required_audit.md` | DRAFT, awaiting Critic |
| S-5 | Example 1 ETABS V1/V2-a records | `03_Code_Execution/EX2_VALIDATION_REPORT.md; 04_Results/ex2/v1_v2a_etabs/` | DRAFT, awaiting Critic |
| S-6 | Example 1 ETABS re-analysis (strength, patterns, deflection legs) and independent fibre Excel | `04_Results/ex2/v3_etabs/; EX2_VALIDATION_REPORT.md §8-§11` | DRAFT, awaiting Critic |
| S-7 | Example 1 campaigns 1-4 (statistics and analyses) | `04_Results/ex2_stats*.md; 04_Results/ex2_analysis*.md` | DRAFT, awaiting Critic |
| S-8 | Example 1 deterministic tools and sensitivities; zero-price result and F0 design with deflection-assumption table | `04_Results/ex2/analysis2/; 04_Results/ex2/analysis4/sensitivity_defl/; 04_Results/ex2/price0_check/` | DRAFT, awaiting Critic |
| S-9 | Fibre price threshold (break-even) | `04_Results/fibre_breakeven/` | DRAFT, awaiting Critic |
| S-10 | Example 3 campaigns (Phase 0-3, one-variable BBO/TSA series as post hoc variant) | `04_Results/campaign_stats.md; ablation_stats.md; phase2_stats.md; phase3_stats.md` | DRAFT, awaiting Critic |
| S-11 | Example 3 fibre price zero and pre-design flag control | `04_Results/phase3/fibre_price0/; 04_Results/fibrex0_fullbudget/REPORT.md` | DRAFT, awaiting Critic |
| S-12 | Example 3 ETABS re-analysis, gate tables and active-constraint margins | `04_Results/ex1_v3/; 03_Code_Execution/EX1_V3_PLAN.md §12` | DRAFT, awaiting Critic |
| S-13 | Example 3 offline re-evaluations (JT, PCR-28/29a, bounds, E412) | `04_Results/ex1_v3/jt_offline/; pcr28/; pcr28/bounds/; open4/pcr28e/` | DRAFT, awaiting Critic |
| S-14 | Example 1 minimum Av/s unit-system check | `04_Results/ex2/minAvs_check.md` | DRAFT, awaiting Critic |
| S-15 | Conforti et al. (2013) limited consistency check | `04_Results/s2_conforti/` | DRAFT, awaiting Critic |
| S-16 | Example 2 ETABS re-analysis records | `04_Results/ex3/v3a/; 04_Results/ex3/v2a/ ve v2b_dc/` | DRAFT, awaiting Critic |
| S-17 | Example 3 additional load assumptions (Table S3) | `03_Code_Execution/EX1_SPEC.md` (load table) | DRAFT, awaiting Critic |
| S-18 | Conforti et al. (2013) $f_R$ multiplier sensitivity (post hoc) | `04_Results/s2_conforti/addendum_fr_sensitivity/` | DRAFT, awaiting Critic |
| S-19 | Literature search protocol (Section S5) | `01_Literature/LITERATURE_REVIEW_NOTES.md; SCOPUS_SEARCH_PROTOCOL.md; SCOPUS_CANDIDATES.md` | DRAFT, awaiting Critic |
| S-20 | Meskenas et al. (2021) beam comparison (Section S8; pre-registered; plain-beam gate not passed) | `04_Results/s2_meskenas/` | DRAFT, awaiting Critic |

## S2. Correspondence of example numbers with project codes

The examples are numbered in this paper in order of increasing size. The project files, result folders and source paths cited in this document use the project codes.

Table S0. Example numbers of the paper and project codes

| Paper | System | Project code | Main folders |
|:---|:---|:---|:---|
| Example 1 | 2D, 3 storeys, 21 members, gravity load | O2 (EX2) | `04_Results/ex2/`, `04_Results/ex2_stats*.md` |
| Example 2 | 3D, 2 storeys, 42 members, gravity and wind load | O3 (EX3) | `04_Results/ex3/` |
| Example 3 | 3D, 4 storeys, 116 members, earthquake load | O1 (EX1) | `04_Results/ex1_v3/`, `04_Results/phase2_stats.md`, `04_Results/phase3_stats.md` |

## S3. Pre-design and run arms (details)

Pre-design of Example 3. In the first stage (guided scaling) a generous starting design is made feasible by raising by one step the columns and beams of the storey concerned if a drift or stability violation exists, and all groups if any other violation exists. In the second stage (fully stressed design, FSD) groups whose utilisation is below a trigger are reduced by one step, beams before columns (column demand/capacity ratio 0.85, beam reinforcement ratio 0.7); if the frame stays feasible the step is kept, otherwise it is reverted and the group is frozen. The output is the starting design $\mathbf{x}_0$ and a search box for each variable: the box lies between 2 steps below and 3 steps above the pre-design index and is clipped to the pool limits. Concrete class, fibre type and fibre dose are not narrowed in the box. The function evaluations of the pre-design are included in the total budget; the budget left for the search is the total FE minus the pre-design FEs and is recorded in each run log.

Fibre scenario. The pre-design is repeated with the fibre capacity model and with the same (fibre type, dose) pair in all four beam groups: two fibre types and five positive dose values, plus the plain candidate, form a grid, and the candidate with the lowest penalised cost becomes the starting design. The function evaluations of all candidates are included in the budget. In the plain scenario the pre-design is made with the plain capacity model. The fibre-scenario pre-design was introduced after the first-stage results had been seen (Table 18 of the paper).

Run arms. The legacy arm (code name R) is the old layout without variable derivation and without pre-design (44 variables in the design vector, of which 36 vary in the plain scenario; random start, full pool). The derived arm (A) derives the column reinforcement ratio and the column concrete class from the design rules and thereby reduces the number of variables to 24 (32 in the fibre scenario). The PD-start arm (C) adds the pre-design starting point to the derived arm; the PD-box arm adds the pre-design box to the PD-start arm.

## S4. Chronology of decisions taken after results were seen

Table S2. Decisions taken after results were seen, with the project record

| Step | Date | Results seen before the decision | Project record |
|:---|:---|:---|:---|
| Pre-design protocol and coverage threshold | 2026-11-02 | yes (360-run earlier campaign and box coverage measurement, 2026-11-01; `00_System/HANDOFF.md` item 68) | `03_Code_Execution/PREDESIGN_PROTOCOL.md` §6 |
| Coverage test of the pre-design box (0 of 10, 0 of 30) | 2026-11-03 | no | `00_System/HANDOFF.md` items 71-72 |
| First stage, 1,000 FE | 2026-11-03 to 2026-11-04 | partly (2-seed pilot and failed coverage test seen; protocol frozen before the runs) | `04_Results/ablation_stats.md` |
| One-dimension move for BBO and TSA (second stage, 540 runs, 10,000 FE) | 2026-11-04 to 2026-11-09 | yes | `04_Results/phase2_stats.md`; protocol §8 |
| Fibre-capacity pre-design | 2026-11-09 | yes | protocol §9 |
| Control points at 20,000 and 30,000 FE | approximately 2026-11-09 to 2026-11-13 (uncertain by one day) | yes | `04_Results/phase3_stats.md` Part 1 |
| All-dimension move as the main series (third stage, 240 runs) | runs decided 2026-11-13; main-series status decided 2026-11-16; finished 2026-11-15 | yes | `04_Results/phase3_stats.md` Part 2 |
| Deflection constraint of Example 1, campaigns 1-4 | 2026-11-18 and 2026-11-19 | yes | `04_Results/ex2_stats_campaign4.md` |
| Rule for the designs re-analysed in ETABS | Example 1: 2026-11-20; Example 3: 2026-11-21 | yes | `04_Results/ex1_v3/` |
| Campaign rules of Example 2 | not frozen | no campaign run | `03_Code_Execution/EX3_CAMPAIGN_PREREG.md` |

Table S3. Additional load assumptions of Example 3 (thicknesses are assumptions; no source has been entered for them)

| Item | Derivation | Value | Basis |
|:---|:---|:---|:---|
| Reinforced concrete unit weight | 24 + 1 | 25 kN/m³ | EN 1991-1-1 Table A.1; TS ISO 9194 Annex A |
| Slab self-weight | 0.150 m × 25 | 3.75 kN/m² | slab thickness 150 mm (author decision); computed by the program |
| Screed, normal floor | 21 kN/m³ × 0.05 m | 1.05 kN/m² | unit weight TS ISO 9194; thickness assumed |
| Floor covering | 24 kN/m³ × 0.02 m | 0.48 kN/m² | unit weight TS ISO 9194; thickness assumed |
| Ceiling plaster | 19 kN/m³ × 0.015 m | 0.29 kN/m² | EN 1991-1-1 Table A.1; thickness assumed |
| Interior partition wall (8.5 cm hollow brick, plastered) | 1.50 kN/m² of wall × 2.5 m × 0.35 m/m² | 1.3 kN/m² | unit weight range TS ISO 9194; wall density per plan area assumed |
| Additional dead load, normal floor (sum, self-weight excluded) | 1.05 + 0.48 + 0.29 + 1.3 | 3.12 kN/m² | |
| Exterior wall (13.5 cm hollow brick, plastered), line load on beams | 2.23 kN/m² × 2.5 m | 5.6 kN/m | wall thicknesses (author decision) |
| Roof additional dead load (slope and protection screed, insulation, ceiling plaster) | about 0.10 m × 21 kN/m³ = 2.1; insulation and waterproofing about 0.15; plaster 0.29 | about 2.5 kN/m² | layer thicknesses assumed; no source entered |
| Floor live load | | 2.0 kN/m² | TS 498:2021 Table 6; no live-load reduction |
| Snow load, roof | | 0.75 kN/m² | TS 498:2021, snow region 1, 0-200 m; shape coefficient 1 |

## S5. Literature search protocol

The search for studies that optimise frames with fibre-containing concrete (Introduction) was carried out on 2026-12-01 with the following sources. Crossref bibliographic queries (`query.bibliographic`): "steel fibre reinforced concrete frame structure optimum design cost fibre volume fraction metaheuristic"; "optimization of fiber reinforced concrete beam cross-section and fiber content minimum cost design code"; "celik lifli betonarme cerceve optimizasyon meta sezgisel maliyet"; "multi-objective optimization steel fibre reinforced concrete structural elements cost carbon fibre dosage"; "structural optimization fibre reinforced concrete frames seismic steel fibers reduced reinforcement cost comparison"; "life cycle cost steel fibre reinforced concrete beams replacing stirrups cost saving optimisation"; "optimum design steel fiber reinforced concrete beams genetic algorithm cost"; "cost optimization of steel fibre reinforced concrete beams flexure shear metaheuristic"; "steel fiber reinforced concrete beams optimum design harmony search"; "reinforced concrete frame optimization ETABS OAPI metaheuristic"; "ETABS API integration optimization reinforced concrete building metaheuristic". Web searches: "steel fiber OR steel fibre reinforced concrete frame structure cost optimization metaheuristic fiber content design variable ETABS"; "optimum design of steel fiber reinforced concrete frame structures metaheuristic cost optimization fibre dosage beams"; "optimization of reinforced concrete beams with steel fibers minimum cost fibre dosage genetic algorithm OR harmony search OR particle swarm fib Model Code".

The databases used were Crossref, the open web and, on 2026-12-15, Scopus. The Scopus search (16 queries on frame optimisation with fibre-containing concrete, metaheuristic RC frame optimisation, SFRC section models and SFRC beam tests; title, abstract and keyword fields, 2000-2026, English, the 50 most cited records per query) gave 46 candidate records, which were assessed from titles and bibliographic data only; the full texts of 11 beam-test candidates were read after the screening (the comparison of Section S8 uses one of them) (`01_Literature/SCOPUS_SEARCH_PROTOCOL.md`; `SCOPUS_CANDIDATES.md`). Web of Science, Google Scholar and full-text search in publisher platforms were not used. Turkish literature (DergiPark, national thesis database) was searched only with one Crossref query and is not covered adequately. No date filter was applied to the Crossref and open-web searches; the Scopus search was limited to 2000-2026 and to the 50 most cited records per query. Studies of single-element SFRC beam or slab cost optimisation (not frames) were not searched separately in Crossref or the open web. The Scopus records were ranked by citation count, so recent studies with few citations may be missing. Repetition of the search in Web of Science is recommended before submission.

## S6. Notes on the comparison with the beam tests of Conforti et al. (2013)

The comparison was run with the characteristic length $l_{cs} = 0.7h$ (the value used in the $M_{pr}$ path of the program), with $l_{cs}$ of 100 mm and 200 mm and with the rigid-plastic law as sensitivity variants. The iterative rule of Eq. 20 ($l_{cs} = \max(h - c, 0.2h)$), which the production design path of the program uses, was not run separately; the comparison therefore does not test that rule. The multiplier sensitivity on the published $f_R$ values (0.8 and 0.6) is post hoc and was not pre-registered (item S-18): mean ratio of measured to computed moment $R$ of the eight fibre beams 1.028, 1.051 and 1.075 at the multipliers 1.0, 0.8 and 0.6.

A directional note on a further test series: in Pająk and Wandzik (2021) the ratio in their Table 7 is +21.1% where the authors state 20%; no calculation was made with these data, and the query to the author has not been answered (decision date 2026-12-08).


## S7. Derivation of reinforcement from the design variables (pseudo-code)

Source: `FemRcModel/Ex1Evaluator.vb`, `BeamDesign.vb`, `ColumnDesign.vb`, `RcCore/AciBeam.vb`, `Cost.vb`, `Penalty.vb` (Example 3); `Ex2Model/GravityDesign.vb`, `Ex2Evaluator.vb` and `Ex3Model/Design3D.vb`, `Ex3Evaluator.vb` (Examples 1 and 2). The pseudo-code follows the code; constants are those of the code (N, mm, MPa; $f_y = f_{yt} = 420$ MPa). Reinforcement is not selected as bar diameters and counts in the beams: the required steel areas are continuous quantities, and the cost uses area times length times density. Column bars are counted for a 20 mm bar; ties and stirrups are 10 mm with two legs (beams) or one leg per supported perimeter bar (columns).

Algorithm S7-1. Evaluation of one design vector (Example 3)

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

Differences in Examples 1 and 2 (gravity regime, ACI 318M-14 without Chapter 18; `Ex2Evaluator.vb`, `Ex3Evaluator.vb`): steps 6c, 7 and 8 are replaced as follows. Column rho: the same grid and bisection of step 6b without the strong-column pass. Beam steel: As_bot = max(As_req_bot, As_min) (no 50 % rule, no 2 % cap); the axial tension of the group is added where present; for fibre beams the capacity is the fixed point of the characteristic length. Beam stirrups: one spacing per group, Av/s = max((Vu/phi - Vc,f)/(f_yt d), Av,min/s when Vu > 0.5 phi Vc), S = min(Av/(Av/s), s_max) with s_max = d/2 (600 mm) or d/4 (300 mm) when Vs > 0.33 sqrt(f'c) bw d (ACI Table 9.7.6.2.2), Vu at distance d from the support face. Column ties: one spacing, s <= min(16 db, 48 dtie, least dimension) (ACI 25.7.2.1(b)), Av,min and shear as for beams, with Vc from ACI 22.5.6.1 or 22.5.7.1. In Example 1 the column class is C30 fixed; in Example 2 it is a design variable.

Assumptions of the code that affect the quantities (all marked as assumptions in the code): cover to bar centroid 60 mm (cover 40 mm, tie 10 mm, half of a 20 mm bar); tie centreline 45 mm; longitudinal bars run over the centre-to-centre length without laps or development lengths; hook length 12 dtie; beam bar diameter 20 mm in the 6 db spacing limit and in the joint-width condition; no reduction of the tie quantity in the joint. The cost is therefore a material and formwork quantity cost under these detailing assumptions and not a detailed bar schedule.

## S8. Notes on the comparison with the beam tests of Meskenas et al. (2021)

The series has 11 beams (three plain and eight fibre beams) of 280 × 300 mm, in three reinforcement ratios, tested in four-point bending (span 3000 mm). The EN 14651 residual strengths and the cylinder strength were measured for the same concrete batches. Numerical values of the measured moment capacity are not tabulated in the publication; they were read from the moment-curvature plots (Fig. 8, 300 ppi raster, assumed reading uncertainty ±1 kN·m from the line thickness). The moment values were read before the pre-registration was sealed and the bands were pre-registered before the model was run; the $f_R$ values of the publication were used as reported and treated as test means, with the same limits as in the comparison of Section S6 (`04_Results/s2_meskenas/S2_MESKENAS_PREREG.md`).

Moments are the end points of the curves read from Fig. 8. Ratio of measured to computed moment of the three plain beams: 0.682, 0.995 and 1.024 (band 0.93-1.07); the criteria for the fibre beams were interpreted only if this band was met, and it was not. The sensitivity variants ($l_{cs}$ of 100 mm and 200 mm, rigid-plastic law, $f_R$ multipliers 0.8 and 0.6, measured moment ±1 kN·m and with the self-weight moment added) did not change this outcome. In the series with the highest reinforcement ratio the measured moments are 21-32% below the computed flexural capacities and the publication does not report the failure mode. The rule of Eq. 20 was not run separately. Details: `04_Results/s2_meskenas/REPORT.md` (item S-20).

Table S8-1. Meskenas et al. (2021), main configuration ($f_R \times 1.0$, $l_{cs} = 0.7h = 210$ mm): measured moment (read from Fig. 8, ±1 kN·m assumed), computed moment and ratio of measured to computed moment; PC = plain beam, SFRC = fibre beam. Source: `04_Results/s2_meskenas/s2_results.md`.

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
