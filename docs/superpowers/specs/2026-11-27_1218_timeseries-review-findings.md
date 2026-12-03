# Time-series review findings: the singular PACF, the VAR's trend and scale, the KPSS window

**Issues:** [#1218](https://github.com/CyrilB1531/lodestar/issues/1218),
[#1791](https://github.com/CyrilB1531/lodestar/issues/1791),
[#1792](https://github.com/CyrilB1531/lodestar/issues/1792).
**Status:** written with the work, 2026-11-27.
**Date:** 2026-11-27.

## The problem

[#1218](https://github.com/CyrilB1531/lodestar/issues/1218) bundles four points of the review of `main` before 1.0.0. `PartialAutocorrelation` reads `NaN` from lag 2 of an
alternating `±1` series, where statsmodels 0.15.0's `pacf` answers `0.5, -1/3, 0.25` through `pinv`, and `-∞` at lag
2 of `0, 2, 0, 1`. `VarOptions.WithIntercept` is a `bool` where the stationarity tests take `TrendTerms`, so the
reference's `"ct"` would change its type after 1.0. `MacKinnon.NormalCdf`'s remark says no normal CDF is published,
stale since `Distributions.NormalCdf`. The autocovariance's `O(n·lagCount)` cost is not documented.

Under #1791, `VectorAutoregression.Fit` with a constant refuses a series times `2^52`, `2^60` or `2^-60` as collinear, the
column of ones beside lags of `2^52`. #1792: KPSS's guard on Hobijn's window serves a NaN that #1779 made unreachable,
and its test no longer reaches it.

## The rule

- **PACF:** lag `k` is the last coefficient of order `k`'s Yule-Walker system, which the Levinson-Durbin recursion
  reads off order `k − 1`'s. Where its prediction error is exactly zero, and every row the predictor
  leaves of that system too (review passes 26 and 27), the next system is singular as computed, its coefficient `0/0` or `x/0`, and that
  lag reads `NaN` by
  [decision 0010](https://github.com/CyrilB1531/lodestar/blob/5542ac69/docs/decisions/0010-each-algorithm-follows-its-defining-document.md). Past it, every system the last
  regular order's predictor still annihilates reads `NaN`; the first it does not is solved directly, `NaN` at a zero
  pivot, and a regular solve resumes the recursion.
- **VAR trend:** `VarOptions.Trend` is a `TrendTerms`, `Constant` by default, `None` accepted; `Fit` refuses every
  other value with `ArgumentOutOfRangeException` naming `options`, as the stationarity options refuse theirs (review
  pass 17), once the series' shape and values are checked, since
  `VarOptions` is an `Lodestar.Abstractions` data type, which decision 0003(e) keeps free of validation.
  `VarOptions.WithIntercept` is removed. `VarSummary.HasIntercept` stays.
- **VAR scale:** the design is built from each variable times `2^kᵢ`, the power of two that brings its largest
  magnitude into `[1, 2)`, always. Every z and p is read as computed; every other output is the unit one times its
  one power of two, applied at once and exact while the result is normal: equation `i`'s constant and its error by `2^-kᵢ`, its lag of variable `j` and that
  error by `2^(kⱼ − kᵢ)`, covariance `(i, j)` by `2^-(kᵢ + kⱼ)`, the determinant by `2^(−2·Σkᵢ)`. The determinant's
  logarithm is read off it while it is normal and finite, and off the unit one less `2·Σkᵢ·ln 2` otherwise.
- **KPSS window:** a finite Hobijn window is capped at `n − 1` in `double`, before the cast; a NaN or infinite one is
  refused with `ArgumentOutOfRangeException` naming `series`, as the reference's `int()` raises (Cyril, 2026-11-29).
- **Normal tails:** MacKinnon's p-value reads `Distributions.NormalCdf`, and every two-sided normal p-value of the
  VAR, `Lodestar.Stats.Regression` and `Lodestar.Survival` reads `2·Distributions.NormalSf(|z|)`, rather than
  `ChiSquaredSf(z², 1)`, `KaplanMeier.CompareAt` and `ParametricSurvival.CompareAt` among them, whose statistic is
  the square of a gap over its error; `QuantileTransformer`'s normal output reads `Distributions.NormalCdf` too.
- **Autocovariance:** unchanged; its cost is measured against statsmodels' FFT below, under Evidence, and stated on
  the autocorrelation's reference page.

Public members touched: `SerialCorrelation.PartialAutocorrelation`, `VectorAutoregression.Fit`, `VarOptions`
(`WithIntercept` removed, `Trend` added), `TrendTerms` (documentation), `Stationarity.Kpss`,
`Stationarity.AugmentedDickeyFuller` (p-value); and, for their normal p-values, `OrdinaryLeastSquares`, `WeightedLeastSquares` and
`GeneralizedLeastSquares` under a robust covariance, `GeneralizedLinearModel`, `MultinomialLogit`, `InstrumentalVariables` and `PanelRegression` without
`Debiased`, the Cox, AFT and parametric fits of `Lodestar.Survival`, and `QuantileTransformer`'s normal output.

## Decisions

- **`NaN` at a singular lag rather than the reference's minimum-norm solution.** Decision 0010: the library's answer
  on degenerate input is its choice, and the coefficient of a singular system is undefined. A later system the
  adjusted autocovariance, not positive semi-definite, leaves regular is defined, and answers as the reference's solve:
  `1.0` at lag 3 of `0, 1, 0, 1, 0, 1, 0` (review pass 11). Solving every later lag directly cost `k²` doubles a lag,
  80 GB at 100,000 lags of an alternating series (review pass 1); the predictor's certificate settles those in `O(k)`
  each, and a direct solve runs only where it fails, its size refused past one array.
- **`Trend`, not `Regression`.** The reference's VAR keyword is `trend`; the stationarity tests' `Regression` follows
  `adfuller`'s and `kpss`'s `regression`.
- **Unit scale always, and per variable.** The constant's column does not scale with the series, so no range of scales
  spares the rank check; ADF already reads every series at unit scale for the same reason (#1225). One factor for the
  whole series left one variable at `2^50` beside another at one refused (first review pass); a power of two per
  column keeps every estimate's bits as well.
- **One rounding per output, not one division per factor** (second review pass). Dividing by `fᵢ` then `fⱼ` left a
  covariance asymmetric and a final prediction error infinite with variables at `2^600` and `2^-600`, the product
  overflowing on its way back; `BinaryScale.Of` applies the summed exponent at once, `Math.ScaleB` on net10 and exact
  steps on netstandard2.0, which `BinaryScaleTests` holds to `Math.ScaleB`'s bits over 20,000 values and exponents.
- **The normal tails swap.** Over 20,000 points of `z ∈ [-38, 8]` scored against mpmath at 60 digits, the chi-squared
  route to `Φ` erred by up to 504 ulps, `Distributions.NormalCdf` by up to 3.71, nearer on 14,974 points and further on
  390. For the VAR's `2·Φ(−|z|)`, over 20,000 points of `|z|` up to 40 and down to `1e-300`, `ChiSquaredSf(z², 1)` erred
  by up to 504 ulps and `2·NormalSf(|z|)` by up to 3.60, identical on 8,925, nearer on 10,188, further on 887 (review
  pass 3). `Lodestar.Stats.Regression`'s fits, `Lodestar.Survival`'s summaries and `Lodestar.Preprocessing`'s
  `QuantileTransformer` read the same `ChiSquaredSf(z², 1)`, and take the same swap in this branch (Cyril, 2026-11-29,
  after review passes 4, 5 and 21).

## Settled

- **The reference's minimum-norm numbers at a singular lag are not reproduced** (decision 0010, above).
- **The bound refuses only when no regular system comes by lag 512** (review pass 28): refusing before the first
  solve would refuse calls a regular system settles at lag 5, so a call that reaches the bound has paid its solves.
- **The direct per-lag solve is bounded at lag 512** (Cyril, 2026-11-29, after review passes 12 to 26):
  `LevinsonDurbin.DirectSolveLagLimit`, 2 MB a system and `Σ k³/3`, 5.7e9 multiply-adds, for a run of solves up to it.
  A lag past it that needs a direct solve is refused with `ArgumentException` naming `lagCount`, not read `NaN`:
  decision 0010 keeps `NaN` for a statistic that is undefined, and that lag's is defined, statsmodels solving it. The
  certified lags past the bound still read `NaN` at `O(k)` each, the alternating series' whole run among them.
- **A near-zero error answers numbers, and the recursion carries its rounding on** (review passes 12 and 23), from a
  Levinson step or a direct solve alike, where the reference's per-lag solve keeps it to the ill-conditioned lags;
  guarding it would need a threshold the reference does not draw, or the per-lag solve at `O(k³)` a lag: an alternating `±1` series of 41 points reads
  `-9.2e10` at lag 2 where 40 points read `NaN`, its error rounding near zero rather than to it, and the reference page
  says so beside the 40-point case.
- **The exact-zero test is the arithmetic's, not the reference's** (review passes 8 and 30), the error's and the
  predictor's rows alike: a product that cancels to exactly zero as computed reads the lag `NaN` without a confirming
  solve, as the error itself does. Levinson's error is tested for exact
  zero on this package's autocovariance, so a coefficient whose square rounds to one, leaving `1 − φ²` exactly zero,
  reads the next lag `NaN` with it. On `0, 1, 0, 1, 0, 1, 0` the reference's lag-2 system is singular too, and its
  `0.4958` is `pinv`'s answer there (review pass 16). An error near zero answers numbers, as the reference's solve
  does, and the CHANGELOG and pages say "exactly zero".
- **A NaN or infinite KPSS window is refused** (Cyril, 2026-11-29, after review passes 1 to 3, 10, 21 and 26): with
  `ArgumentOutOfRangeException` naming `series`, as statsmodels' `int(nan)` and `int(inf)` raise. Residuals
  `1, -1, 0, 0` reach `+∞` through `Kpss`, which `Kpss_refuses_an_infinite_automatic_window` pins; zero residuals reach
  NaN on `HobijnLag` only, `Kpss` refusing every series that leaves them. A finite window past `int` is capped at
  `n − 1`, as the reference caps it, which `Kpss_caps_a_window_past_int_at_n_minus_one` pins on exact residuals.
- **`VarOptions.WithIntercept` is removed, not kept obsolete, with the CHANGELOG note as written** (Cyril, 2026-11-29,
  after review passes 7, 8, 21, 23 and 26). Kept as a plain property, it
  let `Lodestar.Stats.TimeSeries` 0.1.0 beside the next `Lodestar.Abstractions` fit a constant where the caller set
  `Trend` to `None`, silently; deriving it from `Trend` is logic in a data type, which decision 0003(e) and
  `DataTypesCarryNoCodeTests` refuse. Removed, that pairing fails loudly with `MissingMethodException`, and the
  CHANGELOG says to take the two together.
- **`Lodestar.Abstractions`' version and the packages' floors are the release's to raise** (review passes 1, 3, 11,
  13, 16 and 18): CONTRIBUTING.md's *Working across two packages* says "A feature pull request never touches
  `Version.props`", its comment included; the CHANGELOG entry says to take the next
  `Lodestar.Abstractions` with the next `Lodestar.Stats.TimeSeries` (review passes 1 and 3).
- **A value more than `2^1022` below its variable's largest reads its subnormal rounding** (review passes 8 and 20),
  as the reference page says, and the CHANGELOG entry claims no exact rescale: bounding each factor by the variable's smallest value would cost a second scan for values whose
  share of every product lies past the doubles' 53 bits.
- **The `2^1023` refinement has its CHANGELOG line** (review passes 18 and 21), though reading KPSS, the
  autocorrelations and ADF at unit scale is #1779's, still unreleased.
- **A variable reaching `2^1023` lands in `[2, 4)`** (review passes 6 and 17): its factor stops at `2^-1022`, the
  smallest normal power, so its values from 1 to 2 stay normal rather than round into the subnormals (review pass 24). KPSS, the
  autocorrelations and ADF read the same rule through `SeriesChecks.UnitExponent`, where #1779's factor reached the
  subnormal `2^-1023`; `ScaleInvarianceTests` holds their statistics at `2^1024` to the scale-one bits.
- **A variable whose values are all subnormal reaches unit scale too** (review pass 3): its power past `2^1023` lifts
  a copy of the series first, exactly, so the factor applied while stacking stays a double.
- **The determinant carries its exponent apart** (review pass 4): at unit scale forty variables at a level of 1,000
  underflowed the pivots' product, where the series' own determinant was normal, and the criteria read `±∞`. The
  product's exponent is moved out after each pivot, exactly, so the determinant at the series' scale is the plain
  product's bits while it is normal, and its logarithm `ln m + e·ln 2` past it, where `main` read `±∞` too.
- **The final prediction error is the mantissa times its factor, scaled once** (review pass 9): read off the
  determinant at the series' scale, it lost its digits where that determinant was subnormal and the error normal,
  one variable at `2^-230` among forty. It is `main`'s bits wherever both are normal.
- **The final prediction error's factor carries its exponent apart too** (review pass 13): `((T + m)/(T − m))^K`
  passes the doubles at 660 variables, 3 to the 660th, while the error stays one; `Math.Pow`'s bits are kept wherever
  it is finite, so the error is `main`'s wherever both are normal.
- **`CompareAt` reads statistic and p-value from one `z`, the gap over its error** (review passes 24 and 28): the
  statistic is `z²`, lifelines' chi-squared, and the p-value `2·Φ(−z)`, so neither overflows without the other. A
  variance rounding to zero or below, as a parametric fit's delta method can, has no `z` and reads lifelines'
  `gap²/variance` and `chi2.sf` (review pass 29).
- **The Cox proportional-hazards test keeps `ChiSquaredSf`** (review pass 21): its statistic is Schoenfeld's quadratic
  form, not the square of one computed `z`, so no square's rounding precedes the tail. Superseded by
  [#1854](https://github.com/CyrilB1531/lodestar/issues/1854), which reads it and the two-group log-rank off a root
  held past a double ([its spec](2026-11-29_1854_cox-logrank-normal-tail-var-power.md)).
- **The p-value route parts from lifelines' arithmetic in the far tail** (review pass 9), which its equivalence rows
  now say: lifelines squares `z` first. linearmodels' rows already said their `2 − 2·cdf` reads zero below `1e-16`
  (review pass 11). The corpora, compared at `1e-9`, hold either way.
- **The VAR at the edge of the range**: a pivot that is itself subnormal keeps its digits only, and covariances past
  `2^±1023` read `0` or `∞`, the doubles they are.
- **The VAR's unit scale costs 1 to 3% at two variables** (Evidence): one multiply per design cell. Equilibrating
  only the rank check's triangle would cost nothing in range but needs the scaled path beside it for `2^±600`, where
  the reflections' sums overflow; one path was kept.
- **The determinant's elimination pivots as at the series' scale** (review passes 10 and 23): each candidate row is
  compared times `2^-kᵣ` by exponent and then mantissa, so no shift leaves the doubles, so the unit-scale elimination makes the series' scale's choices and its bits; compared as
  held, five final prediction errors had moved by one ulp.
- **The long-lag measurement lives in this spec** (review passes 4, 5 and 14): not on the reference page, whose subject
  is what the function is for and which keeps the cost statement and a link, nor in `performance.md`, which holds one
  comparison per capability and has the autocorrelation's against Cortex.TimeSeries.
- **The autocovariance keeps its direct sum.** #1218 asks to document or add an FFT path; the cost is documented, and
  an FFT path is a separate change.

## Evidence

- Reproduced on `main` at 52d30eae: `[1, -1, NaN, NaN, NaN, NaN]` on the alternating series, `-∞` on `0, 2, 0, 1`,
  and `ArgumentException` from VAR at `2^52`, `2^60`, `2^-60`, `2^600` and `2^-600`; statsmodels 0.15.0 answers
  `0.5, -0.333, 0.25, -0.2` with four `Matrix is singular. Using pinv.` warnings, and a VAR constant of `-3.7e-18` at
  `2^52` and lag coefficients of `0` at `2^-60`.
- `SerialCorrelationEdgeTests`, `StationarityEdgeTests.Kpss_caps_a_window_past_int_at_n_minus_one`,
  `ScaleInvarianceTests.Var_reads_the_same_fit_at_every_scale` and `OptionsValidationTests` pin the rule.
- A grid of 7,434 calls over `PartialAutocorrelation`, `Kpss`, `AugmentedDickeyFuller`, `VarOptions.Trend` and
  `VectorAutoregression.Fit`, 27 univariate series and 15 systems at up to eleven powers of two, two of the systems
  with variables at `2^50` and `2^±300` beside one at one and two of forty variables at a level of 1,000, against `main`: net10.0 and netstandard2.0 print the same
  bytes; 354 VAR calls `main` refused are answered, the rest `main` answered are answered bit for bit but their
  p-values, by up to 63 ulps, the normal tail's swap, and six fits of forty variables whose
  criteria `main` read as `±∞`, its determinant past the doubles, and now reads finite;
  108 PACF lines move, each a `±∞` to `NaN`, and 45 of them a later `NaN` to the regular
  system's solve; 342 ADF p-values move by at most 7 ulps, the CDF swap; the new trend
  refusal names `options`; KPSS refuses the 18 automatic windows `main` read from an `s0` of exactly zero, the
  2-point series and `1, -1, 0, 0` at every scale, as statsmodels raises on both; nothing else moves.
- A differential of 3,000 random series of 4 to 16 points over small alphabets against statsmodels' `pacf`, lags 1 to
  `n/2`: 14,110 agree at `1e-9`, none is infinite, the 89 that read `NaN` are each a lag where `yule_walker` warns its
  matrix is singular, and the 33 that differ each lie at or past a system whose condition number exceeds `1e10`, the
  recursion carrying that rounding where the reference solves each lag afresh (review pass 11).
- An A/B of `VectorAutoregression.Fit` against `main`, best of 25 `Stopwatch` rounds, three runs each, on the Ryzen 7
  8700G: 9.71–9.94 μs against 9.99–10.04 μs at 500 × 2, lag 1, and 132.1–137.0 μs against 136.4–137.5 μs at
  5,000 × 2 — 1 to 3%, the multiply that reads each value at its variable's unit scale; a strided scalar scan for the
  factors had cost 7%, and the vector one replaced it.
- The autocorrelation at long lags against statsmodels 0.15.0's `acf` on numpy 2.5.3, on the Ryzen 7 8700G, .NET
  10.0.15, 2026-11-27: one 200,000-point AR(1), best of five `Stopwatch` calls against `time.perf_counter`'s best of
  three. At 20 lags 3.2 ms against `fft=True`'s 25.8 ms and `fft=False`'s 1,273.1 ms; at 2,000, 236.9 ms against 25.4
  and 1,356.0; at 20,000, 2,278.9 ms against 24.0 and 1,534.7. The direct sum's 0.11 to 0.16 ms a lag reaches the
  FFT's 25 ms near 200 lags. It stays out of `performance.md`, which holds one comparison per capability and has the
  autocorrelation's against Cortex.TimeSeries (review pass 5).
