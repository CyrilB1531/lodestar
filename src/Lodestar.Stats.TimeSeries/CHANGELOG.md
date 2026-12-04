# Changelog — Lodestar.Stats.TimeSeries

What changed in `Lodestar.Stats.TimeSeries`, one release at a time and newest first. Each entry is one
sentence, the issue and the commit, as [`CONTRIBUTING.md`](https://github.com/CyrilB1531/lodestar/blob/main/CONTRIBUTING.md#definition-of-done)'s item 7 sets out.

Everything before 1.0.0 is in [this file as it stood before the release](https://github.com/CyrilB1531/lodestar/blob/cf480848/src/Lodestar.Stats.TimeSeries/CHANGELOG.md), the [release tags](https://github.com/CyrilB1531/lodestar/tags) and the [closed issues](https://github.com/CyrilB1531/lodestar/issues?q=is%3Aissue+is%3Aclosed+label%3ALodestar.Stats.TimeSeries).

## [Unreleased]

## [1.0.0] — 2026-12-04

### Changed

- `VectorAutoregression.Fit` reads its deterministic terms from `VarOptions.Trend`, which replaces `VarOptions.WithIntercept` in the next `Lodestar.Abstractions`. ([#1218](https://github.com/CyrilB1531/lodestar/issues/1218))
- `Lodestar.Stats.TimeSeries` needs the next `Lodestar.Stats`, for the upper normal quantile its band multiplier reads. ([#1729](https://github.com/CyrilB1531/lodestar/issues/1729))
- `Lodestar.Stats.TimeSeries` needs the next `Lodestar.Stats` for the normal tails its p-values read, too. ([#1218](https://github.com/CyrilB1531/lodestar/issues/1218))
- The `Lodestar.*` dependencies' floor is 1.0.0. ([#1109](https://github.com/CyrilB1531/lodestar/issues/1109))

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
