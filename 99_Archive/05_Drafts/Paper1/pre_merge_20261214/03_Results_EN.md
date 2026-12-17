# 3. Results

[SKELETON. No numerical result is stated in this file. Every heading lists the table or figure to be inserted, its source file (project root relative) and the gates that must be passed before the content enters the text. [RESULT PENDING] marks a sentence that is written only after the gates are passed. Remove this paragraph at assembly.]

## 3.1 Statistical treatment

Comparisons between groups are made with the Mann-Whitney U test (Mann and Whitney, 1947); multiple comparisons are corrected with the Holm method (Holm, 1979), and the Vargha-Delaney A12 (Vargha and Delaney, 2000) is given as the effect size. Different algorithms and different search spaces do not share random streams, so no test paired by seed is used. A test family is the set of comparisons made within one example for one contrast (for instance the plain-fibre comparison of one method in one arm); the Holm correction is applied within each family, and the family is named in each table. The median difference in percent is given with each p-value. The results are not interpreted as a ranking of the methods.

Each run series is described by the best, mean, worst and standard deviation of the final cost over feasible runs, with the number of runs (Section 2.3.4).

The searches are independent: the range of the results of the three methods is reported, and no settling, convergence or optimality is claimed. As a common reference, the lowest feasible cost found for an example over all arms, methods and budgets of this study is given as the best-known reference (label: post hoc; not an optimum), and each series is also expressed as a percentage above it. [RESULT PENDING: best-known cost per example; source: run files under `04_Results/`; gates V5, Critic, IA.]

Reading the fibre results. The fibre search space contains the plain design (zero dose), so a fibre-scenario run can reach every plain design. A difference between the scenarios therefore mixes the effect of the fibre with the search efficiency in a larger space (for Example 3, 32 instead of 24 variables), and these runs cannot separate the two. The share of fibre-scenario runs that select a positive dose is reported as information; it is not read as a statement that fibre is or is not economical. The question of the paper is under which price and design conditions a fibre is selected.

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
- Gates: S2 (the fibre section model is compared with one dataset only, Section 5), independent Excel check of the fibre contribution (`04_Results/ex2/v3_etabs/V3_fibre_independent.xlsx`), Critic, IA.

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
- The 10,000 FE budget is stated as an upper limit; the paper does not state a convergence or sufficiency point. Control points (n = 10) and the 10,000 FE series (n = 30) do not share a panel.
- Gates: Critic, IA.

![Median best cost against the number of function evaluations, Example 3. (a) 30 runs up to 10,000 FE, pre-design FEs included; (b) control points of 10 runs at 10,000, 20,000 and 30,000 FE, shown separately from the 30-run series. *Template only; no data are plotted.*](figures/Fig07_cost_vs_FE_TEMPLATE_EN.png)

### 3.4.3 Move rule of BBO and TSA

[RESULT PENDING: Table 14: all-variable (main series) and one-variable (post hoc variant) moves of BBO and TSA per arm and scenario, with the median difference and the Holm-adjusted p.]

- Source: `04_Results/phase3_stats.md` Part 2; the one-variable series is placed in the Supplementary Material (`05_Drafts/SUPPLEMENTARY_INDEX.md` §G).
- Gates: Critic, IA. The bit-level comparison of the two campaign binaries (`04_Results/regression_dll/`, `04_Results/regression_phase2_phase3/`) covers specific seeds only (Section 5).

### 3.4.4 Plain and fibre scenarios

[RESULT PENDING: Table 15: final cost statistics of the plain and fibre scenarios per method and arm (n = 30), with Mann-Whitney U, Holm-adjusted p and A12, and the number of runs with a positive fibre dose in the fibre scenario.]

- Source: `04_Results/phase3_stats.md`, `04_Results/phase2_stats.md`. The fibre-dose count was recounted from the run CSV files on 2026-12-02 (all-variable BBO and TSA runs in arms A, C and PD-box: 7 of 180 with a positive dose, which matches the earlier record; the counts per cell are in `05_Drafts/Paper1/DUZELTME_KAYDI.md`); the values enter the text only after the gates. The count is information, not a finding on economy. Sensitivity: `04_Results/phase3/fibre_price0/` and `04_Results/fibrex0_fullbudget/REPORT.md` (Supplementary Material only).
- Gates: S2, Critic, IA. No sentence on the economy of the fibre is written.

## 3.5 Plain and fibre scenarios across the examples

[RESULT PENDING: Table 16: for each example, the best-known reference (post hoc label), the best feasible cost found for the plain and fibre scenarios, the item-by-item cost change (concrete, longitudinal reinforcement, stirrups, formwork and fibre; TL) and the unit prices used. Every row is a formula in the Excel file.]

- Source: `04_Results/Maliyet_Metraj.xlsx` (formula-based; the file is produced and checked by IA, AGENTS rule 2).
- Gates: Excel check by IA, gate V5 (cost table against the objective value of the program, ≤ 0.5%), Critic.

## 3.6 Re-analysis in ETABS

[RESULT PENDING: Table 17: for each re-analysed design, the ETABS demand/capacity ratios and the gate states against the frozen thresholds, with the label of each row (PROGRAM, ETABS direct, ETABS without fibre contribution, ETABS mapped, implementation-independent). The full gate tables are in the Supplementary Material (Table S1 and the design list).]

- Source, Example 3: `04_Results/ex1_v3/O1-*/gate_table.md`, `04_Results/ex1_v3/pcr28/V3_REP_summary.md`, `04_Results/ex1_v3/active_constraints.md`.
- Source, Example 1: `04_Results/ex2/v3_etabs/` (strength and deflection legs), `03_Code_Execution/EX2_VALIDATION_REPORT.md` §8-§11.
- Source, Example 2: `04_Results/ex3/v3a/V3A_REPORT.md`.
- Designs are described as "re-analysed in ETABS". Failed gate entries (Example 3: V3-B3 and V3-SCWB in all re-analysed designs) stay in the table with their state and are reported in Section 4.1 and explained in Section 5.
- Gates: V3 ETABS, Critic, IA.

## 3.7 Gate table of this section

[Skeleton table, uncaptioned, to be removed at assembly.]

| Subsection | Content | V3 ETABS | S2 | Excel (V5) | Critic | IA |
|:---|:---|:---|:---|:---|:---|:---|
| 3.1 | Statistical treatment | not needed | not needed | not needed | pending | pending |
| 3.2.1 | Example 1 plain designs | leg run 2026-11-20, report pending | not needed | pending | pending | pending |
| 3.2.2 | Example 1 fibre designs | leg run 2026-11-20, report pending | one-dataset comparison, report pending | pending | pending | pending |
| 3.2.3 | Fibre effect, price threshold | not needed | pending | pending | pending | pending |
| 3.3 | Example 2 | gate plan frozen, designs pending | pending | pending | pending | pending |
| 3.4.1 | Example 3 arms | records exist, gates failed or open (Section 3.6) | not needed | pending | pending | pending |
| 3.4.2 | Budget control points | not needed | not needed | not needed | pending | pending |
| 3.4.3 | Move rule of BBO and TSA | not needed | not needed | not needed | pending | pending |
| 3.4.4 | Example 3 plain and fibre | records exist, gates failed or open (Section 3.6) | pending | pending | pending | pending |
| 3.5 | Cross-example table | pending | pending | pending | pending | pending |
| 3.6 | ETABS re-analysis | in progress | not needed | not needed | pending | pending |
