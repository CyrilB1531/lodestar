# The Cox and log-rank normal tails, the VAR's prediction-error power, two KPSS wording slips

**Issues:** [#1854](https://github.com/CyrilB1531/lodestar/issues/1854).
**Status:** written with the work, 2026-11-29.
**Date:** 2026-11-29.

## The problem

The post-merge review of #1853 found four points. `CoxProportionalHazards.TestProportionalHazards` and the two-group
log-rank read `ChiSquaredSf` of a rounded square, `cross²/(deaths·error²·squares)` and `d²/v`, the class
[#1853's decision on normal tails](2026-11-27_1218_timeseries-review-findings.md#decisions) moved to `2·NormalSf(|z|)`
elsewhere. Where `Math.Pow` overflows, the VAR's final prediction error raised `((T + m)/(T − m))` to the `K` by `K`
chained products. One comment on KPSS's window said `±∞` where only `+∞` is reachable, and the KPSS reference page
dropped a noun.

## The rule

- **Cox, log-rank and fixed-time tails:** for the proportional-hazards test, the log-rank whenever it compares two
  groups (`LogRank.Test`, a two-group `MultiGroup`, each pair of `Pairwise`), and the two `CompareAt` tests, whose
  `gap²/variance` #1218 read through a `z` formed in doubles, the statistic is `x = a²/Πb`, with `a` the
  numerator and `b` the denominator's factors as computed. Its p-value is `2·Φ̄(√x)`, `√x` held to some 106 bits as
  `zₕ + zₗ` and read as `2·(NormalSf(zₕ) − NormalPdf(zₕ)·zₗ)`. The statistic is `x` held to some 106 bits and rounded
  once, through `BinaryScale.OfSum` where it is subnormal; the quotient's high part can sit just past half an ulp of
  the exact ratio, and there the statistic can land one ulp off. A root past
  `2^±400` reads the tail it rounds to, `0` or `1`. A zero, infinite or NaN operand, or a factor below zero, keeps `main`'s
  statistic and its `ChiSquaredSf`. The multi-group log-rank on `k − 1 > 1` degrees of freedom is unchanged.
- **VAR power:** where `Math.Pow(ratio, K)` is finite its bits are kept, as before. Past it the power is formed by
  squarings in double-double, its exponent kept apart, and rounded once. Before that rounding it carries a relative
  error of about `K·2^-104`, each squaring doubling what it carries, so it is the exact power rounded once wherever
  that power lies farther than this from a midpoint; that is checked on the tested powers, not proved for all.
- **Wording:** the window comment reads `+∞ or NaN`, the page "whose autocovariances cancel so near it".

Public members touched: the p-values of `MannWhitney.Test`, `Wilcoxon.Paired`, `Wilcoxon.OneSample` and
`KendallTau.Test` (asymptotic), of `ShapiroWilk.Test`, of `TTest.Independent`, `TTest.Paired` and `TTest.OneSample`, of
`OrdinaryLeastSquares`, `WeightedLeastSquares` and `GeneralizedLeastSquares`, `GeneralizedLinearModel`,
`MultinomialLogit`, and `InstrumentalVariables` and `PanelRegression`; `CoxProportionalHazards.TestProportionalHazards`, `LogRank.Test`, `LogRank.MultiGroup` with
two groups, `LogRank.Pairwise`, `KaplanMeier.CompareAt`, `ParametricSurvival.CompareAt`, `VectorAutoregression.Fit`
(`FinalPredictionError` and the coefficients' p-values), the p-values of `CoxSummary`, `AftSummary` and
`ParametricSummary`, and `VectorAutoregression.Split`'s infinite ratio, internal, which reads `+∞` as `main`'s
chain did.

## Decisions

- **The ratio is held past a double, not just swapped to `2·NormalSf(|z|)`** (#1854 point 1). In these two tests the
  computed quantities are the square's parts, not a `z`. Forming `z = |d|/√v` in doubles rounds twice, and the tail
  carries that rounding about `z²`-fold. A probe drew 20,000 pairs `(d, v)` with `z` from 1 to 37 and scored them against
  mpmath at 60 digits on those doubles. `ChiSquaredSf(d²/v, 1)` erred by up to 847.6 ulps, the plain swap by up to
  2,065.3, and the held root by up to 3.94. The issue's plain swap would have doubled the error it reported.
- **Double-double squarings for the VAR, not exponentiation by squaring in doubles.** Squaring in doubles carries
  each step's rounding through every later squaring, `K·ε` in the worst case, no better than the chain. In
  double-double that `K·ε` becomes `K·2^-104`, and every power of the grid below read within half an ulp.

## Settled

- **#1853's settled entry keeping `ChiSquaredSf` for the Cox test is superseded here.** Its reason, that no square's
  rounding precedes the tail, still holds for `ChiSquaredSf` itself. The squares' own roundings, five for Cox and two
  for the log-rank, were the larger cost.
- **At ordinary `z` the new p-value can sit up to 3.3 ulps from the exact tail where `main`'s sat nearer** (16 of
  10,084 scored grid points, each further than `main` by more than one ulp). That is `NormalSf`'s own error inside the
  8-ulp contract, as #1853 measured for the same swap (390 of 20,000 further). The grid's worst is 3.29 ulps, `main`'s
  is unbounded.
- **The statistic moves by up to two ulps** on the Cox test and one on the log-rank, rounded once where `main` rounded
  up to five times. A subnormal statistic, out of the root's window, is rounded from its two parts by
  `BinaryScale.OfSum`, which breaks a subnormal tie by the low part's sign.
- **`BinaryScale` moved to `src/Shared/`** behind `LodestarIncludesBinaryScale`, so `Lodestar.Stats.TimeSeries` and
  `Lodestar.Survival` compile one copy; the Survival helper's own exponent and scaling code is gone. The corpora, compared at `1e-9`, hold.
- **Degenerate operands keep `main`'s answer**, a zero numerator's `0` and `1`, a zero, negative or NaN variance's
  pseudo-inverse reading, by design: the defining documents leave those to the arithmetic, and `main`'s is the one
  shipped.
- **`Fit` hands the power a finite ratio above one**, at most `2m + 1`, since it refuses fewer usable rows than
  parameters plus one. `Split` still reads an infinite ratio as `+∞`, as `main`'s chain did, rather than the NaN of
  `∞·∞ − ∞` its double-double product would give; `FinalPredictionFactorTests.An_infinite_ratio_reads_an_infinite_factor`
  holds it, and only a test reaches it.
- **The final prediction error is rounded once** (fourth review pass): `Determinants` multiplied the determinant's
  mantissa by the factor's in doubles and then scaled, two roundings where the error is subnormal. It now forms the
  product as a double-double and scales it through `BinaryScale.OfSum`, which breaks a subnormal tie by the low
  part's sign; a normal error keeps `main`'s bits, the rounded product scaled exactly. `SquaredRatioTail` reads its
  out-of-window statistic through the same member, so neither keeps its own copy.
- **The Cox route is held through the public member** by
  `CoxEdgeTests.The_proportional_hazards_test_reads_its_far_tail_to_eight_ulps`, its four parts pinned so a change to
  their arithmetic asks for the reference to be recomputed. The log-rank's route is held through `LogRank.Test` and
  a two-group `MultiGroup` by `SurvivalEdgeTests.The_p_value_is_the_published_normal_tail`, which the chi-squared route misses by 89 ulps.
- **The denominator's product is brought back into `[1, 2)` after each factor**, exactly, so the helper takes any
  number of factors: 1,100 factors of 1.75 read mpmath's tail.

- **The two `CompareAt` tests take the same route** (third review pass of this branch): #1218 had moved them to
  `2·NormalSf(|gap|/√variance)`, the plain swap the Decisions above measure at 2,065 ulps. Their degenerate answers are
  `main`'s: a variance not positive reads `gap²/variance` and its `ChiSquaredSf` as before, and a zero, infinite or
  NaN gap, or an infinite variance, reads the same statistic and p-value `main`'s `z` gave.
- **The summaries' p-values take the held ratio too** (fifth review pass): `CoxSummary`, `AftSummary`,
  `ParametricSummary` and the VAR read `2·NormalSf(|estimate/error|)`, the quotient rounded once and the tail
  amplifying it about `z²`-fold. `SquaredRatioTail.TwoSidedOverError` holds `estimate²/(error·error)` instead, the
  numerator and error as each summary reports them, so the reference is the exact tail of those two doubles. An
  estimate that is zero or not finite, or an error that is not positive and finite, reads `main`'s plain formula, bit
  for bit. `SquaredRatioTail` moved to `src/Shared/` behind `LodestarIncludesSquaredRatioTail` for the VAR's use.
  The reported `ZStatistics` keep the plain quotient.
- **`Lodestar.Stats.Regression`'s normal p-values take it too** (Cyril, after the sixth review pass): the robust
  covariances of `OrdinaryLeastSquares`, `WeightedLeastSquares` and `GeneralizedLeastSquares`, `GeneralizedLinearModel`,
  `MultinomialLogit`, and `InstrumentalVariables` and `PanelRegression` without `Debiased`, through
  `SquaredRatioTail.TwoSidedOverError`, which the package now includes.
- **Student tails take it too** (Cyril, after the seventh review pass): `SquaredRatioTail.UpperTailOfQuotient` holds
  the quotient as `tₕ + tₗ` and reads `survival(tₕ) − density(tₕ)·tₗ`, the first-order step the normal tail takes,
  for the non-robust OLS, WLS and GLS tables, the debiased IV and panel tests, and `TTest`'s three tests on every
  alternative. Student's tail amplifies the quotient's rounding about `(df + 1)·t²/(df + t²)`-fold, so the gain is
  largest at large `df`; where `t²` is far above `df` it is the bounded `df + 1`.
- **The rank tests and Shapiro-Wilk take it too** (Cyril, after the eighth review pass): `MannWhitney`, `Wilcoxon`
  and `KendallTau`'s normal approximations read `numerator/√variance` through
  `SquaredRatioTail.NormalUpperTailOverRoot`, the continuity-corrected numerator formed as `main` forms it, on every
  alternative; `ShapiroWilk` reads Royston's `(y − μ)/σ` through `UpperTailOfQuotient`.
- **Every normal or Student tail fed by a quotient rounded in doubles is covered, but these** (eighth review pass, a
  search of `src/` for `/ Math.Sqrt(`, `NormalSf(`, `Normal.Sf(`, `NormalCdf(`, `StudentSf(` and `StudentCdf(`):
  - `Spearman.Test`: its `t = r·√((n − 2)/(1 − r²))` is no quotient of two reported values, its conditioning sits in
    `1 − r²`, and holding it would mean holding `r` past a double first.
  - `Lodestar.Survival`'s `Special` log-normal terms and `GeneralizedGammaQuantile`: a likelihood's logarithm and a
    quantile's root search, no reported p-value; the fits compare to lifelines at `1e-9`, as before.
  - `QuantileTransformer`'s normal output and `MacKinnon`'s p-value: a value mapped through `Φ` and a polynomial's,
    no quotient.
  - `Distributions` and `Beta`'s own normal limit of Student's tail: the tails themselves.
- **A test of one restriction reads its coefficient's p-value** (Cyril, after the ninth review pass): the IV model
  test and first stage of one coefficient, the panel's robust model test of one, and the robust OLS F of one slope
  read `CoefficientTail.OneRestriction`, the coefficient over the square root of its variance held past a double,
  normal or Student's on the test's own degrees of freedom, since `F(1, df)` is `t²` on `df`; so a summary's model
  test and its coefficient's row agree bit for bit. A variance or coefficient the ratio cannot hold, or a statistic
  that is not positive and finite, keeps `main`'s χ² or F tail.
- **Every χ² or F tail on one degree of freedom fed by a rounded square is covered, but these** (a search of `src/`
  for `ChiSquaredSf(` and `FisherSf(`): the homoskedastic F of OLS and the panel, `PanelCore`'s and the poolability
  F, read off sums of squares, no square of a quotient; Sargan's and Hansen's J, Bartlett's, Fligner's and Friedman's
  statistics and Ljung-Box, sums or quadratic forms over several components; the likelihood-ratio tests of the Cox,
  AFT and multinomial fits, a difference of log-likelihoods; and the multi-group log-rank, on `k − 1 > 1`.
- **The IV first stage has no far-tail test through the public member**: its coefficient and variance are internal to
  the first-stage fit. It reads the same `OneRestriction` the model test does, which `WaldTailTests` holds.
- **`Split` reads `−∞` as the chained products did**, `+∞` to an even power and `−∞` to an odd one; `Fit` hands it
  neither.
- **No call allocates per coefficient** (eighth review pass): the Student and Shapiro-Wilk callers pass static lambdas
  with the degrees of freedom as state, the one- and four-factor calls go through `stackalloc`, and the two-group
  log-rank forms its pseudo-inverse's quadratic form only where the ratio cannot be held.
- **`DoubleLimits.SmallestNormal`, in `src/Shared/`, is the one place `2^-1022` is written**: `BinaryScale`,
  `SquaredRatioTail` and `VectorAutoregression` read it, and `NearZero.SmallestNormal` is defined from it.
- **`BinaryScale.OfSum` reads the tie at the subnormal boundary too** (fifth review pass): its early return skipped a
  result rounded up to `2^-1022` from the tie just below it, where a negative low part says round down;
  `FinalPredictionError(1.1107439771810286, 1.8005949535516055, -1023)` read `2^-1022`, one ulp high. It now returns
  early only past `2^-1022`; and a subnormal half-ulp, at shifts past −53, breaks a tie too (sixth review pass),
  where the check had asked for a normal one. Past ±2,200 it returns the scaled high part, ±0 or ±∞, rather than let
  netstandard2.0's clamped steps compare two infinities. Where `|high|` exceeds one the tie is read at a quarter of
  its scale, since a rounding up near the largest double scaled back past it: `OfSum(1.75·2^1023, −ε, −2098)` read the
  false tie `−∞ = ∞` and returned 0 where `2^-1074` is the answer (seventh review pass). `SquaredRatioTail` renormalizes its quotient by a two-sum before handing it on, since
  `OfSum` reads a low part within half an ulp of its high one.
- **The log-rank's three-group path keeps `ChiSquaredSf`**, which the record `0097` that decision 0003 cites published for it;
  `SurvivalEdgeTests.Three_groups_read_the_published_chi_squared_tail` holds it bit for bit.

## Evidence

- Reproduced on `main` at 82db9993: `SurvivalEdgeTests.The_p_value_is_the_published_normal_tail` reads
  `1.6699142745418569e-271` against mpmath's `1.6699142745418803e-271`, 89 ulps. `FinalPredictionFactorTests`
  fails on six of its seven powers. It compares each power with the exact one rounded once, by equality, after
  asserting that power lies farther than `K·2^-100` from a midpoint, relatively, so equality is owed: the guard
  shifts by 47, the power's top bits reaching `2^53`.
  `CoxEdgeTests.The_proportional_hazards_test_reads_its_far_tail_to_eight_ulps`, 1,600 subjects whose hazards cross,
  reads mpmath's tail to 1.3 ulps, where `main`'s route misses it by 208.
- A grid of 10,288 calls to the tail helper covers the operands at their representation edges (zero, ±0, NaN, ±∞,
  the largest double, the smallest subnormal, both sides of `2^-1022`), 6,000 random magnitudes over the whole
  exponent range in the log-rank's and Cox's shapes, and 4,000 points with `z` up to 40. It is scored against mpmath
  at 80 digits. net10.0 and netstandard2.0 print the same bytes. Every degenerate operand reads `main`'s answer.
  The worst error is 3.29 ulps and the mean 0.27.
- A grid of 2,554 calls to the VAR's power, ratios from `(T + m)/(T − m)` with `K` up to 5,000 and the edge ratios,
  scored against `Fraction` powers. net10.0 and netstandard2.0 print the same bytes. The 438 finite powers keep
  `Math.Pow`'s bits, and the 2,116 past it are within 0.5 ulps, where `main`'s chain erred by up to 89.1.
- A public grid of 11,064 calls against `main`: `LogRank.Test`, `MultiGroup` with two and three groups and `Pairwise`
  over 411 samples and six weightings, and the Cox test over 300 fits and four transforms. Every refusal is
  unchanged. No call on more than one degree of freedom moves; the 36 three-group calls that move are samples
  whose labelling left two groups. Two-group statistics move by up to one ulp and their p-values by up to 443,
  toward the exact tail on the helper's evidence. Cox statistics move by up to two ulps and their
  p-values by up to six.
- A `CompareAt` grid of 52,356 calls against `main`: 128 Kaplan-Meier curves, from one subject to 300 and
  degenerate ones among them, paired and read at twelve times, negative, `NaN` and infinite among them, and 60
  parametric fits of four models paired at the same times. Every refusal and every `NaN` is unchanged. Statistics move
  by up to three ulps, rounded once where `main` rounded three times, and p-values by up to 1,545, toward the exact
  tail on the helper's evidence. `SurvivalEdgeTests.The_curves_compared_at_a_time_read_their_far_tail_to_eight_ulps`
  and `ParametricEdgeTests.Two_fits_compared_at_a_time_read_their_far_tail_to_eight_ulps` read mpmath's tails to
  2.17 and 0.91 ulps, where `main` misses them by 147 and 809.
- A grid of 7,296 calls to the final prediction error's rounding, `mantissa·factor·2^shift`: the edge values (±0,
  NaN, ±∞, the smallest subnormal and normal, the largest mantissa) crossed with sixteen shifts, and 6,000 random
  mantissas and factors in `[1, 2)`, negative ones among them, at shifts into the subnormals and across the range. It is
  scored against `Fraction` rounding. net10.0 and netstandard2.0 print the same bytes. Every call with both operands in
  `[1, 2)`, the domain `Determinants` passes, is the exact value rounded once; the 95 that move from `main` are all
  subnormal, and no normal result moves. Outside that domain, with a subnormal operand, 27 calls read `main`'s
  `Of(m·f)` unchanged, not the exact rounding. `FinalPredictionFactorTests.A_subnormal_final_prediction_error_is_rounded_once`
  fails by one ulp on each of its three cases with the old formula.
- The final prediction error's grid, extended to the `2^-1022` boundary: 22,500 more calls whose product lies on or
  beside `2 − k·2^-52` or `1 + k·2^-52` at shifts −1024 to −1022, negative mantissas among them, so the scaled value
  sits on the ties either side of `2^-1022` with low parts of either sign. Of the 28,626 calls with both operands in
  `[1, 2)`, 4,003 land on `2^-1022` or the largest subnormal; every one is the exact value rounded once, net10.0 and
  netstandard2.0 print the same bytes, and no result above `2^-1022` moves from `main`.
  `SquaredRatioTailTests.A_statistic_on_the_subnormal_boundary_is_rounded_once` and the fourth case of
  `A_subnormal_final_prediction_error_is_rounded_once` fail with the early return at `2^-1022` included.
- A summaries grid against `main`: 150 survival samples of 3 to 3,000 subjects at seven time scales, each fitted by
  Cox, an AFT model and a parametric model, and 80 VARs of one to three variables, constant series among them. Every
  refusal is unchanged and every fit's estimates and errors are `main`'s. Of 835 p-values that move, scored against
  mpmath on the reported estimate and error, the worst is 3.15 ulps, where `main`'s reached 672; nine sit further
  than `main`'s by more than one ulp, all within 3.15, `NormalSf`'s own error. A far-tail test per summary,
  `CoxEdgeTests.A_coefficient_reads_its_far_tail_to_eight_ulps` and `An_aft_coefficient_…`,
  `ParametricEdgeTests.A_parameter_…` and `VectorAutoregressionEdgeTests.A_coefficient_…`, reads mpmath's tail to
  8 ulps where `main`'s formula misses it by 209, 123, 215 and 296.
- A regression grid against `main`: 120 seeded samples of 2 to 4,000 rows at seven regressor scales, constant
  responses among them, fitted by OLS under every `CovarianceType`, three GLM families, the multinomial logit, 2SLS and
  LIML under every `IvCovarianceType` with and without `Debiased`, and fixed, between and random effects with and
  without it; 3,960 calls. Every refusal and every coefficient and standard error is `main`'s, and no Student-tail
  p-value moves. Of 2,693 normal p-values that move, scored against mpmath on the reported coefficient and error, the
  worst is 3.41 ulps, where `main`'s reached 1,101; 21 sit further than `main`'s by more than one ulp, all within 3.41.
  `CoefficientTailTests` holds one far-tail case per member to 8 ulps; `main`'s formula misses them by 194 (OLS HC1), 142
  (Poisson GLM), 221 (multinomial logit), 187 (2SLS) and 154 (fixed effects).
- `BinaryScaleTests.A_sum_on_a_subnormal_tie_rounds_once_at_a_short_shift` fails on two of its four cases with the
  normal-half check, and `A_sum_past_the_clamp_scales_to_zero_or_infinity` holds the guard past ±2,200 on both
  frameworks.
- The Student tails against `main`. The regression grid above, rerun: its 2,051 Student p-values that move (non-robust
  OLS, 2SLS and LIML under `Debiased`, the three panel estimators under `Debiased`), scored against mpmath's
  regularized incomplete beta on the reported coefficient, error and residual degrees of freedom, sit within 0.99 ulps,
  where `main`'s reached 294.5; none is further than `main`'s, and no coefficient, error or refusal moves. A t-test
  grid of 6,000 calls, 400 seeded samples of one to 3,000 values at scales from `1e-10` to `1e10`, constant samples
  and kept NaNs among them, through `OneSample`, `Independent` (Welch and pooled), `Paired` and `OneSample` with
  `NanPolicy.Omit` on every alternative: 2,310 p-values move, 504 of them where `t²` exceeds `100·df`, all within 0.98
  ulps of mpmath, where `main`'s reached 332; the statistic, estimate, error and degrees of freedom are `main`'s.
  `TTestTailTests` (five cases) and `CoefficientTailTests`' three Student cases hold one far-tail case per path to
  8 ulps; `main`'s formula fails each.
- `BinaryScaleTests.A_sum_near_the_largest_double_rounds_once_into_the_subnormals` fails on three of its five cases
  with the tie read at `high`'s own scale.
- The rank tests and Shapiro-Wilk against `main`: 27,562 calls over 300 seeded samples of one to 1,500 values, ties at
  two to five levels among them and constant samples, through `MannWhitney.Test` with and without the continuity
  correction, `Wilcoxon.OneSample` and `Paired` under each `ZeroMethod` with and without it, and `KendallTau.Test`,
  each on every alternative under `ExactMethod.Auto` and `Asymptotic`, and `ShapiroWilk.Test` on the samples and on
  exponential ones of three to 1,500 values. Every refusal and every statistic is `main`'s; 9,918 p-values move, by
  at most `6.5e-14` relatively, the quotient's rounding at the tail's slope. Each moved call's parts are `main`'s, so
  its accuracy is the helper's: a grid of 18,242 calls to `NormalUpperTailOverRoot` and `UpperTailOfQuotient`,
  normal and Student at 1 to 100,000 degrees of freedom and `t` to `4e6`, over `2^±500`, reads mpmath within 3.18,
  3.52 and 0.98 ulps, the same bytes on net10.0 and netstandard2.0. `RankTailTests` holds three alternatives each of
  the Mann-Whitney, Wilcoxon and Kendall tests and one Shapiro-Wilk case to 8 ulps; `main`'s formula fails all ten.
- The one-restriction tests against `main`, the regression grid rerun with each summary's model tests and first
  stages: no statistic, estimate or refusal moves; the robust OLS F of one slope moves on 385 calls and the panels'
  robust model tests on 517, all within 3.09 ulps of mpmath on the coefficient and error, where `main`'s reached
  1,075; the IV first stages of one instrument move on 620 calls, unscored, their parts internal. `WaldTailTests`
  holds the OLS F, the IV model test debiased or not, and the panel's to 8 ulps and to their coefficients' p-values;
  `main`'s tails fail four of its five cases, the fifth an equality `main`'s rounding happened to keep.
- Speed after the density's first-order step, AMD Ryzen 7 8700G, .NET 10.0.15, `BenchmarkDotNet` 0.14.0 default job
  in-process, 2026-11-30 20:46 to 20:51 UTC: `TTest.Independent` (Welch) 3.81 μs at 100 and 34.9 μs at 10,000 against
  the 3.51 and 38.0 published, `KendallTau.Test` 3.18 μs and 1.39 ms against 3.18 and 1.37, the OLS fit 23.2 μs and
  285 μs against 23.6 and 300. The log-rank family against lifelines, 20:40 to 20:45 UTC: every row still ahead, the
  narrowest 4.42× on processor time. The out-of-process job could not build, BenchmarkDotNet finding a second
  `Lodestar.Stats.Benchmarks` project under `.claude/worktrees/`.
