# Supplementary Material: draft of the missing sections (S8-S11)

*Draft for the authors. All numbers are taken from the project result files named in AUTHOR_NOTES_Paper1.md, section 5; nothing was recalculated. Markers [A#] refer to the same file. The section numbers continue after S7 of SUPPLEMENTARY_EN_antiai.md.*

## S8. Fibre price sensitivity

The main scenario uses a fibre price of 90 TL/kg. This section reports how the result depends on the price. Two kinds of calculation are used. The first keeps the section dimensions fixed and asks at which fibre price the fibre design reaches the cost of the plain design (a lower bound of the break-even price, because the design is not optimised again). The second is a search at a fibre price of zero. A search at zero price is a different objective function from the search at 90 TL/kg, so the two are not tested against each other.

### S8.1 Example 1 (two-dimensional frame)

*Search at zero fibre price.* The search was repeated with a fibre price of 0 TL/kg (30 runs per method, 10,000 FE). The lowest cost found was 234,190.76 TL (BBO and TSA; ABC 234,655.82 TL). The lowest cost of the plain scenario is 236,456.22 TL. The difference between the scenarios is therefore 2,265.46 TL, or 0.958%, in the median of TSA (BBO: -2,230.44 TL, -0.943%; ABC: +447.20 TL, +0.189%). A positive fibre dose was selected in 30 of 30 runs at 0 TL/kg, but in 0 of 30 runs of BBO and TSA and in 4 of 30 runs of ABC at 90 TL/kg. The lowest cost of an ABC run with a positive dose at 90 TL/kg is 242,093.21 TL (40 kg of fibre), which is more expensive than the plain design. No p value is given for the zero-price comparison: at a price of zero the plain design space is a subset of the fibre design space, so the test would measure the search success and not the effect of the fibre. The saving at zero price comes together with smaller sections and is not a statement on the economy of fibres at the real price. [A46]

*Lower bound of the break-even price.* For the 44 distinct final vectors of the zero-price runs (90 runs), the section dimensions were fixed, the fibre type and dose of every subset of the beam groups were varied, the reinforcement was derived again, and the fibre price was found at which the total cost equals that of the best plain design (236,456.22 TL). The result is a lower bound for these designs and not the break-even price of the problem. The same calculation was made with the published residual flexural strengths multiplied by 0.6, 0.8, 1.0 and 1.2.

Table S8-1. Lower bound of the fibre price (TL/kg) at which a fibre design with fixed sections reaches the cost of the best plain design, Example 1.

| Residual strengths multiplied by | 0.6 | 0.8 | 1.0 | 1.2 |
|:---|---:|---:|---:|---:|
| All subsets of the beam groups | 5.15 | 7.23 | 9.81 | 13.58 |
| All three groups with fibre | 5.15 | 7.23 | 9.47 | 11.90 |

The fibre price of 90 TL/kg is between 6.6 and 17.5 times the lower bounds of the first row. A rough scale for an upper value was also computed: the smallest feasible fibre section of each beam group (fibre mass 40 kg) gives (236,456.22 - 234,190.76)/40.00 = 56.64 TL/kg. This is an approximate scale and not a bound, because the fibre-free cost used in it (234,190.76 TL) is not proven to be the minimum. Neither number says that fibres are or are not economical in general, since the designs were not optimised again and one fibre product and one price level were used.

*Sensitivity to the deflection model.* The deflection limit ℓ/480 is checked under patterned live load with the envelope of the smallest effective moment of inertia. Table S8-2 gives the worst ratio of computed deflection to the limit (a value above 1 means that the limit is exceeded) for the best plain design (P), the best design of the zero-price search (F0) and the same sections as F0 with the fibre set to zero (F0Z).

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

The plain design stays at or below 0.94 in all variants. The zero-price design F0 meets the limit only in the base case, in the case with Branson per load case and in the gross-section limit; with the other assumptions it exceeds the limit. The same sections without fibre exceed it in the same variants, so the exceedance is a property of the 500 mm beam over a span of 6 m and not of the fibre. F0 is therefore considered to meet the deflection limit only under the stated deflection model.

### S8.2 Example 3 (three-dimensional frame, 116 members)

*Fixed-section calculation at zero price.* Sections and column reinforcement of the final designs of the plain scenario (arm A, all-variable moves) that satisfy all constraints were kept (26 designs of BBO and 30 designs of TSA). For each design the fibre type and the dose index of the four beam groups were varied over the fibre grid, the fibre price was set to zero, and the residual strengths were multiplied by 0.8, 1.0 and 1.2. The cost change Δ is the cost without the fibre charge minus the cost of the plain design with the same sections. A negative Δ means that fibre at price zero lowers the cost of this design.

Table S8-3. Fixed-section calculation at a fibre price of zero, Example 3.

| Method | Configurations | Configurations with Δ < 0 | Δ (TL), minimum / median / maximum | Break-even price of the configurations with Δ < 0 (TL/kg), minimum / median / maximum |
|:---|---:|---:|:---|:---|
| BBO | 780 | 149 | -4,448 / 15,016 / 21,164 | 0.884 / 2.054 / 4.337 |
| TSA | 900 | 404 | -10,814 / 10,199 / 20,991 | 0.671 / 2.129 / 8.022 |

Δ is positive in 631 of the 780 configurations of BBO and in 496 of the 900 configurations of TSA. The largest saving of one configuration is 4,448 TL for BBO and 10,814 TL for TSA, which is 0.3% and 0.8% of the cost of the plain design with the same sections. In no configuration with a negative Δ is the break-even price above 8.1 TL/kg, and the medians are about 2 TL/kg, much lower than 90 TL/kg. The calculation fixes the sections, does not optimise again, uses one source of residual strengths, assumes a fibre contribution of zero in the confinement zones and uses the capacity assumptions of the section model. [A47]

*Search at zero price.* The search of the fibre scenario with a price of 0 TL/kg (arm A) found a lowest cost of 1,392,753 TL with 1,022 kg of fibre. The lowest cost of the plain scenario is 1,386,277 TL. The search at zero price therefore did not find a design cheaper than the plain best. This is consistent with the larger search space of the fibre scenario (Section 3.1 of the main text) and is not a statement on the economy of the fibre. [A48]

## S9. One-dimension move of BBO and TSA

In the second stage, BBO and TSA were run with a move that changes one randomly chosen dimension (k = 1), as ABC does. The main series later used the all-dimension move for BBO and TSA, run again with the same seeds, budget and arms. The one-dimension series was chosen after the first-stage results had been seen and is therefore a post hoc variant. Both series have 30 runs per cell, 10,000 FE including the FE of the pre-design, and the same seeds (1001-1030). All runs found a feasible design.

Table S9-1. Median final cost (TL) of the all-dimension move (main series) and the one-dimension move, with the Holm-adjusted p value of the Mann-Whitney U test (m = 12) and A12 (probability that an all-dimension run is cheaper).

| Method | Scenario | Arm | All-dimension | One-dimension | One-dimension dearer by | p (Holm) | A12 |
|:---|:---|:---|---:|---:|---:|---:|---:|
| TSA | plain | A | 1,427,926 | 1,440,825 | 0.9% | 0.0026 | 0.76 |
| TSA | plain | C | 1,423,950 | 1,427,864 | 0.3% | 0.395 | 0.56 |
| TSA | plain | PD-box | 1,424,611 | 1,462,542 | 2.6% | 9.4e-11 | 1.00 |
| TSA | fibre | A | 1,439,234 | 1,467,811 | 1.9% | 0.028 | 0.69 |
| TSA | fibre | C | 1,447,546 | 1,466,229 | 1.3% | 0.011 | 0.72 |
| TSA | fibre | PD-box | 1,424,611 | 1,477,556 | 3.6% | 2.5e-10 | 1.00 |
| BBO | plain | A | 1,400,709 | 1,503,872 | 6.9% | 3.0e-10 | 1.00 |
| BBO | plain | C | 1,403,512 | 1,493,623 | 6.0% | 3.0e-10 | 1.00 |
| BBO | plain | PD-box | 1,432,446 | 1,483,992 | 3.5% | 3.0e-10 | 0.99 |
| BBO | fibre | A | 1,406,575 | 1,590,540 | 11.6% | 3.0e-10 | 1.00 |
| BBO | fibre | C | 1,406,962 | 1,575,109 | 10.7% | 3.0e-10 | 1.00 |
| BBO | fibre | PD-box | 1,434,218 | 1,545,385 | 7.2% | 3.0e-10 | 1.00 |

In all twelve cells the median of the all-dimension move is lower than that of the one-dimension move, by 0.3% to 11.6%. The difference is larger for BBO than for TSA, and in one cell (TSA, plain, arm C) it is not distinguishable from zero after the Holm correction. This is a statement on the two move rules of the two methods in this problem and not on the ranking of the methods. [A49]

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

The pooled median over the three methods (runs without a feasible design counted as infinite cost) is 2,026,241 TL for arm R in the plain scenario, against 1,651,929 TL (A), 1,644,253 TL (C) and 1,591,592 TL (PD-box); in the fibre scenario it is 2,125,877 TL for arm R, against 1,747,943 TL, 1,664,921 TL and 1,647,458 TL. Arm R is more expensive than every other arm in every cell, and in all comparisons of arm R with another arm the Holm-adjusted p value (m = 48) is at most 2.9e-05 and A12 is at most 0.15. The median first feasible design appears after 108 to 250 FE in arm R, after 40 to 82 FE in arm A, and at the first FE in the arms C and PD-box (these start from the pre-design). Arm R is therefore kept as an ablation arm, and the main series uses the derived arms. The first-stage results do not allow a statement on the final cost at 10,000 FE. [A50]

## S11. Selection of the designs re-analysed in ETABS

The designs that were re-analysed in ETABS (Section 3.6 of the main text) are a selected set. The selection was made after the optimisation results were known and is not a random sample.

*Example 3.* The design vectors were extracted by script from the 1,050 run files of the second and third stage; 964 of them are feasible. The criterion was the lowest cost among the feasible final designs. Every vector was evaluated again with the frozen program version, and the design was kept only if it was feasible and its cost agreed with the run file to within 0.001%. The set contains the cheapest feasible plain design (1,386,277.29 TL, BBO, all-dimension move), a plain design of a different method with a different section set (1,410,278.23 TL, ABC), the cheapest feasible design of the all-dimension series that contains fibre, the same sections without fibre, and a design chosen because a main constraint of the optimisation is active in it [A51]. Designs with a positive fibre dose are rare in the main series (7 of 180 runs of the all-dimension fibre series, 5 of them feasible), so a fibre design is not representative of the series. For every selected design the smallest margin of each main constraint was computed with the program, to check that the set covers the constraints on which the optimisation relies.

*Example 1.* The design vectors were extracted by script from the run files of the fourth campaign and re-evaluated with the program (feasible, cost equal). The set contains the best plain design, the cheapest design with a positive fibre dose at 90 TL/kg (242,093.21 TL, 40 kg of fibre), the best design of the zero-price search (F0, 234,190.76 TL) and the same sections without fibre (F0Z). The rule was fixed after the optimisation results were available. [A52]

For both examples the agreement with ETABS in the selected designs is a test of the constraint evaluation in the region that the optimisation exploits most. It is not a statement on all designs found, and it is not a verification of the fibre contribution, because ETABS does not include the fibre contribution to section strength.
