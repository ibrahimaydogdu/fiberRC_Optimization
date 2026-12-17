# Review: Discussion 4.2, second paragraph (Meskenas et al., 2021), round 6
Verdict: CONDITIONAL (one major wording fix, three minor).

Checked against REPORT.md, S2_MESKENAS_PREREG.md, Conforti REPORT.md, 05_Conclusions_EN/TR line 15, Supplementary S8 (exists, 05_Supplementary_EN line 180).

## Numbers (all verified)
- 0.682 / 0.995 / 1.024, band 0.93-1.07: match (G0).
- 0.76-1.19 among the eight fibre beams: match (0.763-1.193).
- Scatter beyond limit: G1c, CoV 18.2% vs 5%: match.
- Gain smaller in all eight: G2b ratios 0.07-0.81, all below 1. "All eight" is correct as a descriptive statement. G2b (band 0.5-1.5) passed only 4/8, so the sentence must not be read as a pass/fail claim. It is not.
- 21-32%: matches Series 1 (R 0.68-0.79). It covers all beams of that series, plain included.
- Variants did not change the outcome: G0 never passed, G1c and G2b never passed. Correct.
- Same l_cs = 0.7h (210 mm) and same bands: PREREG §5 says "Conforti ön kaydıyla aynı değerler". Correct.
- "Section S8" exists.

## Findings

MAJOR 1. EN line 21 / TR line 21: "The three plain beams did not meet the band ... (0.682, 0.995 and 1.024)" / "Üç lifsiz kiriş ... bandını sağlamamıştır". Two of the three (0.995, 1.024) lie inside the band. Only S1-PC1 is outside. The sentence contradicts its own numbers and Conclusions line 15 ("One of the three plain beams fell outside").
Fix EN: "One of the three plain beams fell outside the band of 0.93-1.07 for the ratio of measured to computed moment (0.682; the other two 0.995 and 1.024), so the pre-set condition for the plain beams was not met and the fibre beams are reported but not read as a test of the fibre model."
Fix TR: "Üç lifsiz kirişten biri, ölçülen momentin hesaplanan momente oranı için 0,93-1,07 bandının dışında kalmıştır (0,682; diğer ikisi 0,995 ve 1,024); lifsiz kirişler için önceden belirlenen koşul sağlanmamış, bu nedenle lifli kirişler raporlanmış, lif modelinin sınanması olarak okunmamıştır."

MINOR 2 (Conforti sentence, EN/TR line 21 last sentence). For Conforti the plain-beam gate passed (4/4, R 1.013-1.066), so "neither supports" is true only on scope grounds, not because of a gate failure. The Conclusions state the scope reasons (wide shallow beams, one fibre type, crushing failure, no shear or seismic coverage). Say so in the sentence.
Fix EN: "The two series are not combined. The Conforti series is limited to wide, shallow beams with one fibre type, and the Meskenas series did not meet its pre-set conditions, so neither supports a statement on the accuracy of the fibre model over the range of Example 3."
Fix TR: "İki seri birleştirilmemiştir. Conforti serisi tek lif tipli, geniş ve sığ kirişlerle sınırlıdır; Meskenas serisi önceden belirlenen koşulları sağlamamıştır; bu nedenle hiçbiri lif modelinin doğruluğu hakkında Örnek 3'ün aralığında bir ifadeyi desteklemez."
No contradiction with the Conforti paragraph above: it states the model is conservative for that series. Series 2 and 3 of Meskenas show the same direction (1.02-1.19), and only Series 1 is the opposite.

MINOR 3. "the scatter exceeds the pre-set limit" has no number, and the tense is present while the rest is past. Fix: "the coefficient of variation was 18.2% against the pre-set limit of 5%" (TR: "değişim katsayısı %18,2 olup önceden belirlenen %5 sınırını aşmıştır"). Also use the past tense for "was smaller ... in all eight beams (ratios 0.07-0.81)".

MINOR 4. "the failure mode is not reported" is attached only to the highest-ratio series. Conclusions: not reported for any of the three. Fix: "the failure modes are not reported for any of the series" (TR: "göçme biçimleri hiçbir seri için bildirilmemiştir"). Also add "of that series" after "measured moments" so the 21-32% is clearly all beams of Series 1.

## Other checks
- Banned claims (model validated, S2 closed, independent confirmation, generalisation, fibre expensive/economic): none present.
- Anti-AI blacklist: none. Sentences are mostly under 30 words. The last sentence of line 21 is long but has a single mechanism.
- EN/TR parity: numbers and structure match; the same MAJOR 1 error is in both.
- Marker: "[RESULT PENDING: Meskenas comparison; path; gates Critic, IA.]" / "[SONUÇ BEKLİYOR: ...; Critic, IA kapıları.]" follows the form of the other markers. Keep it until Critic and IA clear the paragraph.
