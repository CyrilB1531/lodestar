# Changelog — Lodestar.Stats.TimeSeries

What changed in `Lodestar.Stats.TimeSeries`, one release at a time and newest first. Each entry is one
sentence, the issue and the commit, as [`CONTRIBUTING.md`](https://github.com/CyrilB1531/lodestar/blob/main/CONTRIBUTING.md#definition-of-done)'s item 7 sets out.

## [Unreleased]

### Changed

- `VectorAutoregression.Fit` reads its deterministic terms from `VarOptions.Trend`, which replaces `VarOptions.WithIntercept` in the next `Lodestar.Abstractions`. ([#1218](https://github.com/CyrilB1531/lodestar/issues/1218))
- `Lodestar.Stats.TimeSeries` needs the next `Lodestar.Stats`, for the upper normal quantile its band multiplier reads. ([#1729](https://github.com/CyrilB1531/lodestar/issues/1729))
- `Lodestar.Stats.TimeSeries` needs the next `Lodestar.Stats` for the normal tails its p-values read, too. ([#1218](https://github.com/CyrilB1531/lodestar/issues/1218))

### Fixed

- `VectorAutoregression.Fit` reads each p-value at the coefficient over the root of its variance, its squared norm times RSS over its degrees of freedom held as two doubles, where it read the coefficient over its rounded standard error and erred by up to 633 ulps across its far-tail test and the grid in [#1858's spec](https://github.com/CyrilB1531/lodestar/blob/main/docs/superpowers/specs/2026-11-30_1858_one-restriction-root-var-exact-power.md#settled). ([#1858](https://github.com/CyrilB1531/lodestar/issues/1858))
- `VectorAutoregression.Fit` raises its final prediction error's factor exactly and rounds it once for every number of variables, where it kept `Math.Pow`'s bits below overflow, one ulp off on glibc at `41^10`. ([#1861](https://github.com/CyrilB1531/lodestar/issues/1861))
- `SerialCorrelation.PartialAutocorrelation` reads `NaN` at each lag whose Yule-Walker system is singular as computed, past a prediction error of exactly zero, shown so by its predictor or by a zero pivot, and solves the first regular one after, where it read an infinity or `NaN` at every lag from there, and refuses naming `lagCount` a lag above 512 that needs a direct solve. ([#1218](https://github.com/CyrilB1531/lodestar/issues/1218))
- `VectorAutoregression.Fit` reads each variable at unit scale, so a series at `2^52` or `2^-600`, or one variable at `2^50` beside another at one, is fitted as at scale one, where it was refused as collinear. ([#1791](https://github.com/CyrilB1531/lodestar/issues/1791))
- `Stationarity.Kpss`, `Stationarity.AugmentedDickeyFuller` and the serial correlations read a series reaching `2^1023` at a factor of `2^-1022`, so its values from 1 to 2 stay normal. ([#1218](https://github.com/CyrilB1531/lodestar/issues/1218))
- `VectorAutoregression.Fit` reads each p-value off the normal tail of the coefficient over its standard error held past a double, where it formed that ratio in doubles. ([#1854](https://github.com/CyrilB1531/lodestar/issues/1854))
- `VectorAutoregression.Fit` raises its final prediction error's factor past the doubles by squarings in double-double, where it chained one rounded product per variable, and rounds a subnormal final prediction error once, where it rounded twice. ([#1854](https://github.com/CyrilB1531/lodestar/issues/1854))
- `VectorAutoregression.Fit` writes the non-finite value it refuses in the invariant culture, as the stationarity tests do. ([#1218](https://github.com/CyrilB1531/lodestar/issues/1218))
- `Stationarity.Kpss` caps an automatic lag window past `int` at `n - 1` before the cast, where .NET Framework read `int.MinValue`, and refuses a NaN or infinite one with `ArgumentOutOfRangeException` naming `series`, where NaN read 0 and infinity a window that depended on the runtime. ([#1792](https://github.com/CyrilB1531/lodestar/issues/1792))
- `Stationarity.AugmentedDickeyFuller` and `VectorAutoregression.Fit` read their p-values through `Lodestar.Stats`' normal tails rather than a chi-squared tail. ([#1218](https://github.com/CyrilB1531/lodestar/issues/1218))
- `Stationarity.AugmentedDickeyFuller` reads a finite series at any scale, where one far from unit scale was called rank-deficient and one whose neighbours' difference overflowed was refused naming `response`. ([#1225](https://github.com/CyrilB1531/lodestar/issues/1225))
- `Stationarity.Kpss`, `SerialCorrelation.Autocorrelation`, `PartialAutocorrelation` and `LjungBox` read a series far from unit scale at unit scale, so at 2^600 or 2^-1000 they answer their scale-1 values, where they read NaN. ([#1779](https://github.com/CyrilB1531/lodestar/issues/1779))
- `Stationarity.AugmentedDickeyFuller` scales each value as it builds its design and copies the series only far from unit scale, bit-identical, where the copy cost 8% at 200 points. ([#1779](https://github.com/CyrilB1531/lodestar/issues/1779))
- `SerialCorrelation.Autocorrelation` and `PartialAutocorrelation` keep their band multiplier's digits at a confidence level near one, which moves an ordinary level's by a few ulps toward the exact quantile. ([#1729](https://github.com/CyrilB1531/lodestar/issues/1729))
- `VectorAutoregression.Fit` counts its parameters per equation in `long`, so a lag order whose count passes `int` is refused as leaving no residual degree of freedom, where the count wrapped negative, passed and overflowed the design. ([#1614](https://github.com/CyrilB1531/lodestar/issues/1614))
- `VectorAutoregression.Fit` and `Stationarity.AugmentedDickeyFuller` refuse a lagged design past one array, where the product wrapped or failed to allocate. ([#1614](https://github.com/CyrilB1531/lodestar/issues/1614))
- The Jacobi spectrum behind the rank check of every least-squares fit compares an off-diagonal entry with the product of two square roots rather than the root of a product, which overflowed past `1e154`. ([#1255](https://github.com/CyrilB1531/lodestar/issues/1255))

## [0.1.0] — 2026-09-24

### Added

- The package, with `Stationarity.AugmentedDickeyFuller`, `Stationarity.Kpss` and `SeasonalDecomposition.Decompose`. ([#671](https://github.com/CyrilB1531/lodestar/issues/671), [`2986d69e`](https://github.com/CyrilB1531/lodestar/commit/2986d69e))
- `SerialCorrelation`, with `Autocorrelation`, `PartialAutocorrelation` and `LjungBox`, moved here from `Lodestar.Stats`. ([#617](https://github.com/CyrilB1531/lodestar/issues/617), [`2f5efb26`](https://github.com/CyrilB1531/lodestar/commit/2f5efb26))
- `VectorAutoregression.Fit` estimates a VAR(p) with its inference table. ([#786](https://github.com/CyrilB1531/lodestar/issues/786), [`2b5cd107`](https://github.com/CyrilB1531/lodestar/commit/2b5cd107))

### Changed

- `KpssLagRule`, `LagSelection`, `PValueBound`, `SeasonalModel`, `TrendTerms` and `VarOptions` are compiled into `Lodestar.Abstractions` under the same names and forwarded from here. ([#1142](https://github.com/CyrilB1531/lodestar/issues/1142))
- The augmented Dickey-Fuller lag search and `VectorAutoregression.Fit` factor their design once for every lag or equation, 8.5 times faster at 2,000 points, and the autocovariance centres its series once. ([#843](https://github.com/CyrilB1531/lodestar/issues/843))

### Fixed

- `VectorAutoregression.Fit` refuses a collinear lagged design with `ArgumentException`, where a variable proportional to another gave coefficients near 1e13. ([#873](https://github.com/CyrilB1531/lodestar/issues/873))
- The Dickey-Fuller and seasonal decomposition options refuse an undeclared enum value, a too-short augmented Dickey-Fuller series is refused naming `series` or `options`, and a lag count below one is `ArgumentOutOfRangeException` like the other counts. ([#907](https://github.com/CyrilB1531/lodestar/issues/907))
- `SerialCorrelation.LjungBox` computes its scale in `double`, where from 46,340 observations `n * (n + 2)` overflowed and every statistic came out negative with a p-value of 1. ([#864](https://github.com/CyrilB1531/lodestar/issues/864))
- `Stationarity.Kpss` refuses a series lying exactly on a straight line under `ConstantAndTrend`, where it returned `NaN` and a window that depended on the runtime. ([#874](https://github.com/CyrilB1531/lodestar/issues/874))
- `Stationarity.AugmentedDickeyFuller` names `series` when the lagged design it builds has no unique solution, where the estimate's refusal cited a `design` parameter no caller passed. ([#979](https://github.com/CyrilB1531/lodestar/issues/979))
- `Stationarity.Kpss` measures that line against `n·ε` of the largest observation, where only a fit leaving exact zeros was refused and 99 of 100 random lines were answered from their rounding noise. ([#976](https://github.com/CyrilB1531/lodestar/issues/976))
- Both stationarity tests refuse a straight line on one bar that does not grow with the series, `Stationarity.AugmentedDickeyFuller` at lag zero too, where a million points of a 1e-10 wobble were called a line and a line's lag-zero statistic was one rounding error over another. ([#1080](https://github.com/CyrilB1531/lodestar/issues/1080))
- The augmented Dickey-Fuller lag search refuses a candidate design with no unique solution instead of ranking it on rounding, which answered a statistic of exactly 0 on a line bent at its first point. ([#977](https://github.com/CyrilB1531/lodestar/issues/977))
- A too-large `DickeyFullerOptions.MaxLag` is refused with the reason that applies, and `KpssOptions.LagRule` refuses an undeclared value where it is set. ([#984](https://github.com/CyrilB1531/lodestar/issues/984))
- `VectorAutoregression.Fit` refuses a collinear lagged design on the singular values, as `Lodestar.Stats.Regression`'s fits now do, where the per-column pivot missed a column far smaller than the ones it depends on. ([#978](https://github.com/CyrilB1531/lodestar/issues/978))
