# Tails past the rounded standard error, the VAR's exact power, two page slips

**Issues:** [#1858](https://github.com/CyrilB1531/lodestar/issues/1858),
[#1859](https://github.com/CyrilB1531/lodestar/issues/1859),
[#1860](https://github.com/CyrilB1531/lodestar/issues/1860),
[#1861](https://github.com/CyrilB1531/lodestar/issues/1861).
**Status:** written with the work, 2026-11-30.
**Date:** 2026-11-30.

## The problem

The post-merge review of #1857 found four points in what
[#1854's spec](2026-11-29_1854_cox-logrank-normal-tail-var-power.md) shipped. `CoefficientTail.OneRestriction`
handed the tail `Math.Sqrt(variance)`, a standard error already rounded, so a test of one restriction read its
statistic `b²/v` with that rounding amplified about `t²`-fold. Its class summary said the coefficient table and the
one-restriction test agree, which the robust OLS F, Student's beside a normal row, does not. The Survival
performance page carried a second set of log-rank numbers beside its table. And `VectorAutoregression.Split` kept
`Math.Pow`'s bits wherever they were finite, a last bit that depends on the runtime's `pow`.

## The rule

- **Coefficient tails** (Cyril, after the first, second and third review passes): every p-value read at an
  estimate over a standard error that is a rounded root, namely every coefficient table of `Lodestar.Stats.Regression`
  (OLS, WLS and GLS, robust or not, `GeneralizedLinearModel`, `MultinomialLogit`, `InstrumentalVariables`,
  `PanelRegression`), the IV model test and first stage of one coefficient, the panel's robust model test of one, the
  robust OLS F of one slope, `VectorAutoregression`'s table, the Cox, AFT and parametric summaries, the two
  `CompareAt` tests, `TTest`'s three tests and the asymptotic `MannWhitney.Test` and `KendallTau.Test`, on every
  alternative, reads `2·Φ̄(|b|/√v)`, or
  `min(1, 2·T̄_df(|b|/√v))` where the row reads Student's or the test is an F (one-sided for the one-sided
  alternatives). Here `b` is the estimate and `v` its variance, held as `vₕ + vₗ` from the last sums the code forms:
  `R⁻¹`'s squared norm times RSS over its degrees of freedom (OLS, WLS, GLS without a robust covariance, the VAR),
  times Pearson's χ² over its degrees of freedom (the Gamma GLM), `(X'X)⁻¹ⱼⱼ` times RSS over `n − extra − k` when
  debiased and `n − extra` otherwise (the panel's unadjusted covariance), `varA/(log S_A)² + varB/(log S_B)²` (the two
  `CompareAt` tests), `SS/((n − 1)·n)`, `(SS_a + SS_b)·(n + m)/((n + m − 2)·n·m)` and
  `SS_a/((n − 1)·n) + SS_b/((m − 1)·m)` (`TTest`), and the counts' formulas of Mann-Whitney's tie-corrected and
  Kendall's variances; a covariance's diagonal formed by matrix products (a sandwich, a kernel, the IV's bread, an
  inverse Hessian) is one double, as computed. `|b|/√v` is held to some 106 bits as `tₕ + tₗ` without rounding the
  root first, and the tail read as `survival(tₕ) − density(tₕ)·tₗ`. A variance that cannot be held, zero of either
  sign, negative, NaN or subnormal, or a quotient outside the normal doubles, reads `main`'s answer bit for bit: the
  tail at `b/SE` held past a double, the plain tail where `b` or `SE` is zero, infinite or NaN. A test of one
  restriction whose statistic is zero, negative or NaN keeps its χ² or F tail, and one whose square passes the
  doubles reads its row's tail. The reported standard errors, statistics and intervals are untouched, but `CompareAt`'s
  statistic, which `gap²/(vₕ + vₗ)` now rounds once.
- **The robust OLS F reads Student's** `F(1, df)` tail where its row reads the normal, as statsmodels does.
- **VAR power:** `Split(ratio, K)` is `ratio^K` exactly, rounded once to nearest with ties to even, for every
  `K ≥ 1`: the ratio's integer significand raised in `BigInteger`, its top 53 bits rounded over every bit below
  them. `K = 0` reads `(1, 0)` for every ratio, as `Math.Pow` and `main` read it; a zero or NaN ratio reads
  `(±0, 0)` or `(NaN, 0)`, `Math.Pow`'s exact answer; an infinite one the infinity `main` read; a negative `K` is
  refused.
- **The performance page** carries one comparison per capability: the log-rank table reads one window, the re-run.

Public members touched: the `PValues` of `OlsSummary` (OLS, WLS, GLS), `GlmSummary`, `MultinomialLogitSummary`,
`IvSummary`, `PanelSummary`, `VarSummary`, `CoxSummary`, `AftSummary` and `ParametricSummary`, the p-values of
`TTest.OneSample`, `TTest.Paired`, `TTest.Independent`, the asymptotic `MannWhitney.Test` and `KendallTau.Test`, `OlsSummary.FPValue` (robust, one slope), `IvSummary.ModelTest` and
`IvFirstStage.InstrumentTest` of one coefficient, `PanelSummary.RobustModelTest` of one coefficient, and
`VarSummary.FinalPredictionError`.

## Decisions

- **The robust OLS F keeps Student's tail** (#1859's alternative, rejected). statsmodels 0.15.0, on 300 seeded rows
  under HC1 with one slope, reads `use_t = False`, `pvalues[1] = 1.6011483944521687e-19`, the normal tail of `t`,
  and `f_pvalue = 2.0806809909407535e-17`, which is `scipy.stats.f.sf(fvalue, 1, 298)` to the last digit and
  `2·t.sf(|t|, 298)` to 13 digits. Reading the normal would part from the reference by two orders of magnitude there, so the
  split stays and the summary names it.
- **The tail reads `b/√v`, not `b/SE`** (#1858). `SquaredRatioTail.UpperTailOverRoot` holds the quotient through
  `TryHold`'s root mode, which `NormalUpperTailOverRoot` already used, now one generic member with the normal as a
  caller. On the five public cases of `WaldTailTests`, `main`'s tail at `b/SE` sits 340, 130, 52, 112 and 74 ulps
  from mpmath's at `b/√v`, at 120 digits on the pinned doubles, the values the tests assert.
- **The variance is held from the last sums the code forms** (second and third review passes): a product, quotient
  or sum of computed sums and counts costs roundings the tail amplifies as it does the root's, so the dispersion
  quotients RSS/df and Pearson's χ²/df, the t-tests' divisions of their sums of squares, and Mann-Whitney's and
  Kendall's count formulas are formed as double-doubles, through `SquaredRatioTail.HeldProduct` or `Lodestar.Stats`'
  `DoubleDouble`. The sums themselves, a sum of squares or a tie correction, are as computed. A covariance whose
  diagonal comes out of matrix products, the sandwiches, the kernels, the IV's unadjusted `V⁻¹(s²V)V⁻¹/n`, the
  survival fits' inverse Hessians, carries roundings no factor list reaches and stays one double; the panel's
  unadjusted `(X'X)⁻¹·s²` is a fixed matrix times a dispersion, and is held. Wilcoxon's `Σr²/4` is exact already.
- **`BigInteger` for every power, not double-double squarings** (#1861). The issue's fix direction, double-double
  for every `K`, rounds correctly only where the power lies farther than about `K·2^-104` from a midpoint, which
  #1854 checked on the tested powers and did not prove. The integer power is exact by construction; its cost is a
  `53·K`-bit integer, and `Fit`'s `K` is the variable count, whose `K × K` products dominate long before.

## Settled

- **A one-restriction test and its coefficient's row agree bit for bit** where they read one law and the statistic
  is positive, a square past the doubles included, residuals exactly zero aside, as #1854 settled, now both at `b/√v`: the first review pass of this branch found the row
  still at `b/SE` once the test had moved, 130 ulps apart on `WaldTailTests`' IV case, and Cyril moved the rows too.
  The robust OLS F and its normal row, and the IV first stage, which has no row, read their own law.
- **The p-values move only toward the exact tail** (the grid the CHANGELOGs cite). A grid of 57,429 output lines
  over OLS, WLS, GLS, GLM, `MultinomialLogit`, IV, the four panel estimators, the VAR at lags 1 and 2, Cox, every AFT
  and parametric model, `KaplanMeier.CompareAt` and `ParametricSurvival.CompareAt` (exponential, Weibull, log-normal)
  at five times, and `TTest`'s three tests on every alternative, on 4 to 400 rows, signal from none to strong,
  exact, constant, zero, `1e±150`-scaled and subnormal responses and a constant column, under every covariance and
  with and without `Debiased`, against `main`: no estimate, standard error, statistic, interval or prediction error
  moved but `CompareAt`'s statistic, no 0, 1, NaN or refusal moved, net10.0 and netstandard2.0 agree byte for byte,
  and 4,524 p-values moved.
  Each of the 8,806 held tails with a normal variance the grid reads, scored against mpmath on `b²/(vₕ + vₗ)`, sits
  within 3 ulps; `main`'s tail at `b/SE` sits up to 760 ulps off in `Lodestar.Stats.Regression` (the between
  estimator; 567 for OLS), 670 in `Lodestar.Survival` (AFT), 435 in the t-tests and 328 in the VAR, whose
  far-tail test reaches 633; each CHANGELOG cites the larger of its grid's and its tests' figures. 13 sit 2 ulps
  further than `main`'s, ordinary normal tails at `NormalSf`'s own error, inside the 8-ulp contract. The pre-review
  grid of `Lodestar.Stats`, which replays every rank and t-test against scipy, moved the t-tests, `MannWhitney.Test`
  and `KendallTau.Test` and nothing else, net10.0 and netstandard2.0 byte for byte, no refusal moved, and no class of
  input sits nearer scipy on `main`; the rank tests' moves are scored against an exact variance only on the cases
  `RankTailTests` pins, where `main` misses by 225 (Kendall) and 298 (tied Mann-Whitney) ulps.
- **The search of `src/` for a tail read at a quotient over a rounded root** (`TwoSidedOverError`,
  `UpperTailOfQuotient`, `/ Math.Sqrt(`) leaves `ShapiroWilk`, whose `σ` is Royston's `exp` of a polynomial, no root,
  and `Spearman`, whose `t = r·√((n − 2)/(1 − r²))` is no quotient of a reported estimate and error, as #1854
  settled; `Pearson` and the point-biserial read the beta law at `r` itself. Welch's degrees of freedom are a quotient
  too, but the tail's sensitivity to them is no `t²`-fold amplification, and they stay as computed.
- **The variance is pinned, not read**: no summary exposes it, so each public case pins `v` and asserts that the
  reported standard error is `Math.Sqrt(v)`; a `v` off by an ulp would move the p-value past the 8-ulp tolerance. A
  two-part variance's low part is named in the test's summary, and the reference is mpmath's on `vₕ + vₗ`, which for
  `TTest`'s quotients and sums is within some `2^-104` of the factors' exact value, far below an ulp of the tail.
- **A square past the doubles is held through the internal member**: `|b|/√v = 1e155` on one and two degrees of
  freedom reads `6.366197723675813e-156` and `1e-310`, mpmath's, where the test read `FisherSf(∞) = 0`. No public fit
  of the grid reached such a square, so `WaldTailTests` holds it through `CoefficientTail.OneRestriction`.
- **The IV first stage has no far-tail test through the public member**, as #1854 settled; its p-value at `|t|`
  near 200 is 0 on both sides. It reads the same `OneRestriction` the grid holds.
- **A subnormal ratio is raised exactly** where `main`'s `Math.Pow` underflowed: `Split(5e-324, 2)` reads
  `(1, −2148)`, where it read `(0, 0)`. `Fit` hands it a ratio above one, so only a test reaches it.
- **A NaN ratio reads `(NaN, 0)`** where `main` read `(NaN, 1024)`; the final prediction error is `NaN` either way.
- **`Split`'s cost grows with `K`**: `1.01^80000`, a 4.2-million-bit integer, is the slowest case tested.
- **`Split`'s reference is Python's `Fraction`**, frozen as `tests/oracles/stats_var_power.json` by
  `generate_stats_var_power`: 801 cases, the ratios `Fit` forms on 2 to 400 rows sampled every 13 rows at 1 to 12
  parameters, at powers 1, 5, 12 and 40 and the three around the first power past the doubles where it comes by
  4,000, and the five glibc cases. The C# copy of the rounding the test carried, the production algorithm again, is
  gone; the whole `FinalPredictionFactorTests` class runs in about a second on each suite.
- **A variance that cannot be held reads `main`'s answer bit for bit** (third review pass): a zero variance of either
  sign, a negative or NaN one, read `2·Φ̄(|b/SE|)` or Student's `min(1, 2·T̄(|b|/SE))`, 0 at `SE = −0` where a
  quotient `|b|/SE` had read the two-sided 2; a subnormal variance, whose low bits a double-double cannot restore,
  reads the tail at `b/SE` held past a double, as `main`'s summaries and t-tests did. On the grid, the t-tests on
  subnormal responses read variances of `1.6e-322`, where `main`'s path and a held one part by 1.4 %, both far from
  any exact variance; they now read `main`'s. `SquaredRatioTailTests` and `WaldTailTests` hold each path.
- **`CompareAt`'s statistic moves, toward the exact one** (fourth review pass): `gap²/(vₕ + vₗ)` is rounded once
  from the held sum, so 187 of the grid's statistics moved, by up to 2 ulps. Scored against the exact rational
  `gap²/(varA/(log S_A)² + varB/(log S_B)²)` of the computed parts, the branch's 367 finite statistics are each its
  correct rounding where `main`'s sat up to 2 ulps off; their p-values sit within 3 ulps of mpmath, `main`'s up to
  201, one 2 ulps further than `main`'s, an ordinary tail at `NormalSf`'s own error. A variance `main` could not hold,
  not positive, infinite or NaN, keeps `main`'s statistic and χ²₁ tail bit for bit; a subnormal one ignores its low
  part, as `main` read it. `SurvivalEdgeTests` and `ParametricEdgeTests` pin one each, which `main` misses by 11 and
  283 ulps.
- **Sums accumulated over the observations stay as computed**: the log-rank's hypergeometric variance, Greenwood's
  sums, the sums of squares, RSS and Pearson's χ² carry a rounding per term, which holding their last addition would
  not remove; holding them means compensated summation inside each fit, which would move the reported statistics,
  standard errors and estimates the same sums feed, past this rule's promise to leave every reported value but
  `CompareAt`'s statistic untouched. The rule holds the operations after the last such sum.
- **The reported standard error decides whether the variance is held** (fifth review pass): a held variance can be
  positive where the caller's own arithmetic read none, as 1,000,003 equal values split 500,001 and 500,002, whose
  Mann-Whitney tie term rounds the double variance to exactly zero while the counts keep about one half, or finite
  where it read none, as an unadjusted panel whose `(n/(n − extra − k))·RSS` overflows to an infinite standard error
  and a t of 0 while `RSS/(n − extra − k)` does not. Every root path holds only where the error the caller reports is
  positive and finite, so it reads `main`'s 1 or NaN there, scipy's for the first, and a p-value never contradicts the
  statistic beside it; `RankTailTests`, `WaldTailTests` and `SquaredRatioTailTests` hold each case.
- **A subnormal dispersion quotient is not held** (sixth review pass): RSS/df or χ²/df below `2^-1022` has lost bits
  its remainder cannot restore, though the variance it scales may be normal; `HeldProduct` then returns a NaN low
  part, and the tail reads the caller's standard error, `main`'s answer. `SquaredRatioTailTests` holds it.
- **The test of one coefficient and its row part on residuals exactly zero**: there the test answers its own `+∞` and
  0, or NaN under a singular block (#1779), before the tail is read, and the row its 0 or NaN; the docs qualify the
  bit-for-bit claim so.
- **`stats_var_power.json` records the version `exact`**, not the interpreter's: its arithmetic is exact, and a version
  read off a contributor's newer Python would fail the reproducibility gate against CI's. No other corpus reads the
  interpreter's version.
- **`TTestResult.StandardError` is computed as before**, in doubles, and can sit an ulp from the root of the variance
  the p-value reads; `ttest.md` says so. Computing it as that rounded root would move a reported value the oracles
  compare, for no gain the p-value needs.
- **A quotient past the largest double reads the plain tail**, 0, on both sides of the change: on one degree of freedom Student's
  tail there is subnormal, at most `2/(π·1.8e308)`, about `3.5e-309`, which the rule leaves to the plain quotient.
