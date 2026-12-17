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
