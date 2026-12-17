# Critic, round 7 (short check): Conclusions paragraph split and Introduction S5 sentence

Verdict: CONDITIONAL (no blocking defect; three minor fixes, one optional).

## Checked and passed
- Split points: para 1 (13) ends at the Example 3 fibre-dose sentence; para 2 (15) starts at "The residual flexural strengths" / "Artık eğilme dayanımları"; para 3 (17) starts at "The section model is based on" / "Kesit modeli ACI 318-14 ve ...". Each boundary falls at a sentence start; no sentence opens with a dangling "therefore/this/these/The values" whose antecedent is in the previous paragraph. Internal antecedents ("The values are commercially confidential", "its direction and size", "PD-box") are inside the same paragraph.
- Sentence counts per paragraph are identical in EN and TR (15 / 19 / 20 / 13 full stops), so parity holds.
- Assemble: MANUSCRIPT_EN.md and MANUSCRIPT_TR.md (lines 503, 505, 507, 509) render four separate paragraphs with blank lines; the manuscript is newer than both sources (15:48:42 vs 15:48:34); the Introduction line in MANUSCRIPT_EN.md is identical to 01_Introduction_EN.md line 21.
- No subheadings were added; defensive text stays in the limitation paragraphs. Compliant with the IA instruction.
- Duplicates: none found between paragraphs (deflection items in para 1 concern Example 3, in para 3 concern Example 1; TS 500 only in para 3).
- Content versus HEAD: HEAD had a short limitations summary, so a sentence-level loss check against HEAD is not possible; the working-tree text is a superset of HEAD's limitation topics (fibre model vs one dataset, manufacturer strengths, Example 3 capacity-design checks, post-result decisions). Nothing from HEAD is missing.
- S5: "Section S5" is the correct number in both languages (SUPPLEMENTARY_EN/TR.md line 117, "S5. Literature search protocol" / "S5. Literatür tarama protokolü"; also S-19 index row). S6 and S8 cited in para 4 exist.

## Findings

### Minor 1 (05_Conclusions_EN.md:13 / _TR.md:13): Example 3 limitations sit in the ETABS paragraph
"Further limitations of Example 3: no beam-slab T-section ...; no deflection constraint ...; beam axial force ...; roof additional dead load ..." are design assumptions, not ETABS verification limits. This contradicts the stated grouping (para 3 = code basis and design assumptions) and "Further limitations" has a weak antecedent in para 1 (ETABS limits). Fix: move that sentence (EN "Further limitations of Example 3: ... without a source.") to para 3, directly after "...a TS 500 moment and shear check is planned for the final design of Example 3.", and begin it "Further limitations of Example 3 are: ...". TR: move "Örnek 3'ün diğer sınırlamaları: ... dayanır." to the same place in para 3 (after "...kontrolü planlanmıştır."). Then para 1 ends with the list of components outside the ETABS comparison plus the zero fibre dose sentence, which is cleaner.

### Minor 2 (para order and future-work sentence)
The future-work sentence "Further work follows from these limitations: a reinforced beam test ... [✱ IA/ST ...] [IA decision ...]" ends para 3, but its first item (beam test) answers para 4, and para 4 closes the section with "experimental confirmation ... is recommended". Order 1-2-3-4 is logical (4 follows from "section model" in 3 and gives a closing recommendation). Keep the order. Fix: move the future-work sentence and both bracket markers (EN 17 end; TR 17 end) to the end of para 4 (after "...before practical application."), so "these limitations" covers all four paragraphs and the paper's last sentence states the way forward. If IA prefers to leave the marker placement, minimum change: none required.

### Minor 3 (01_Introduction_EN.md:21 / _TR.md:21): redundant reference and a claim slightly broader than S5
(a) The first sentence says "the search protocol is given in the Supplementary Material" and the last says "Section S5"; one reference suffices. Fix EN first sentence: "We searched for studies that optimise frames with fibre-containing concrete (Section S5 of the Supplementary Material)." Last sentence: "Among the records examined in this limited search, we did not find a study that ...". TR: "Lif içeren betonla çerçeve optimize eden çalışmalar tarandı (Ek Materyal Bölüm S5)." and "Bu sınırlı taramada incelenen kayıtlar arasında, ... bulamadık."
(b) S5 says the 46 Scopus candidates were assessed from titles and bibliographic data only, ranked by citation count (top 50 per query), Web of Science not used, and recommends repeating in WoS before submission. The hedge "among the records examined in the limited search" is adequate and grammatical (EN and TR), but a title-level screen cannot establish absence of a study with these specific features. Fix (optional but advised): "Among the records examined (mainly at title level) in the limited search described in Section S5 ..." / TR "Ek Materyal Bölüm S5'te açıklanan sınırlı taramada (ağırlıklı olarak başlık düzeyinde) incelenen kayıtlar arasında, ...". Also keep the open item "repeat in Web of Science before submission" in OPEN_ITEMS (the Introduction no longer carries the old Scopus/WoS caveat).

### Optional (para 2, EN/TR line 15)
Para 2 is about 600 words and mixes fibre inputs/price with search-budget and post-result decisions. If a further split is wanted, break before "The designs reported in this study are the cheapest feasible solutions" / "Raporlanan tasarımlar bu çalışmada bulunan en ucuz uygun çözümlerdir" (budget and controls) or before "Decisions were taken after results were seen" / "Sonuçlar görüldükten sonra kararlar alınmıştır". Not required.

## Notes (no action)
- "TBDY" is used in Conclusions (para 1, para 3) without expansion; it is defined and used in Methods (02_Methods_EN.md:51 onwards). Acceptable if expanded at first use in Methods; confirm at assembly.
- Remaining bracketed [RESULT PENDING] / [✱] markers are as intended and still gate-held.
