# Changelog — Lodestar.Preprocessing

What changed in `Lodestar.Preprocessing`, one release at a time and newest first. Each entry is one
sentence, the issue and the commit, as [`CONTRIBUTING.md`](https://github.com/CyrilB1531/lodestar/blob/main/CONTRIBUTING.md#definition-of-done)'s item 7 sets out.

Everything before 1.0.0 is in [this file as it stood before the release](https://github.com/CyrilB1531/lodestar/blob/cf480848/src/Lodestar.Preprocessing/CHANGELOG.md), the [release tags](https://github.com/CyrilB1531/lodestar/tags) and the [closed issues](https://github.com/CyrilB1531/lodestar/issues?q=is%3Aissue+is%3Aclosed+label%3ALodestar.Preprocessing).

## [Unreleased]

## [1.0.0] — 2026-12-04

### Added

- `Splitters` takes scikit-learn's `random_state` on every shuffled split and adds `GroupKFold`, `StratifiedGroupKFold`, `TimeSeries`, `RepeatedKFold`, `RepeatedStratifiedKFold` and `StratifiedTrainTest`, replaying numpy's legacy generator for the seed. ([#1157](https://github.com/CyrilB1531/lodestar/issues/1157))
- `OneHotEncoder` groups infrequent categories by `MinFrequency`, `MinFrequencyShare` and `MaxCategories`, and gains `TransformSparse`, `FeatureNames` and `InfrequentCategories`. ([#1161](https://github.com/CyrilB1531/lodestar/issues/1161))

### Changed

- `Lodestar.Preprocessing` needs the next `Lodestar.Stats`, for the normal CDF `QuantileTransformer` reads. ([#1218](https://github.com/CyrilB1531/lodestar/issues/1218))
- `RobustScaler`'s unit-variance scale and `QuantileTransformer`'s normal output take `Lodestar.Stats`' normal quantile, now scipy's `ndtri`, so they reach scikit-learn's last bit where they parted by up to 5.5e-13. ([#1684](https://github.com/CyrilB1531/lodestar/issues/1684))
- `Normalizer.Transform(CsrMatrix)` refuses a NaN or infinite stored value, as `normalize` does, where it scaled it; every refusal the previous release made keeps its words and order. ([#1230](https://github.com/CyrilB1531/lodestar/issues/1230))
- `PolynomialFeatures` builds each term from one of the degree below, in scikit-learn's order, so a term of degree 3 or more can differ from the previous release in its last bits. ([#1230](https://github.com/CyrilB1531/lodestar/issues/1230))
- `PowerTransformer` refuses a Yeo-Johnson column whose spread leaves the exponent's search bounds crossed, "The lower bound exceeds the upper bound." as scikit-learn's `fminbound` refuses it, and a Box-Cox column scipy finds no bracket for, where the previous release fitted an exponent. ([#1230](https://github.com/CyrilB1531/lodestar/issues/1230))
- A standardising `PowerTransformer` refuses a value its fitted power overflows, "Input X contains infinity or a value too large for dtype('float64')" as scikit-learn's scaler does, where it returned infinities. ([#1230](https://github.com/CyrilB1531/lodestar/issues/1230))
- `PowerTransformer` keeps Yeo-Johnson's identity exponent on a constant feature, where it answered NaN on zeros and an absurd exponent otherwise, and refuses one under Box-Cox, "Data must not be constant.", where it fitted an absurd exponent. ([#1253](https://github.com/CyrilB1531/lodestar/issues/1253))
- `SimpleImputer`'s mean strategy treats a feature whose mean is past the float range as one with no value, refusing it or, under `KeepEmptyFeatures`, filling with zero as `np.ma.mean` masks it and scikit-learn drops or zero-fills it, where it filled with infinity. ([#1230](https://github.com/CyrilB1531/lodestar/issues/1230))
- `OrdinalEncoder.Transform` codes a fitted `NaN` category `NaN`, scikit-learn's `encoded_missing_value`, where it gave its index. ([#1229](https://github.com/CyrilB1531/lodestar/issues/1229))
- `KBinsDiscretizer.InverseTransform` reads a negative ordinal code from the last bin and refuses one past either end, a NaN or infinite code, and an all-zero one-hot block, as numpy indexes and scikit-learn refuses, where it clamped. ([#1230](https://github.com/CyrilB1531/lodestar/issues/1230))
- `Splitters.KFold`, `StratifiedKFold` and `TrainTest` called with `default` as their third argument no longer compile, since it now matches both the `order` and the `randomState` overload; pass `ReadOnlySpan<int>.Empty` or drop the argument. ([#1157](https://github.com/CyrilB1531/lodestar/issues/1157))
- Every fitted statistic, category list and split index is a read-only view, so casting one back to its array no longer edits the fitted object; `KBinsDiscretizer.Transform` finds a bin by binary search and the sparse scalers scan for duplicate cells once. ([#1232](https://github.com/CyrilB1531/lodestar/issues/1232))
- The `Lodestar.*` dependencies' floor is 1.0.0. ([#1109](https://github.com/CyrilB1531/lodestar/issues/1109))

### Fixed

- `QuantileTransformer`'s normal output reads `Lodestar.Stats`' normal CDF rather than the chi-squared tail of `x²`. ([#1218](https://github.com/CyrilB1531/lodestar/issues/1218))
- A refusal naming a value — an unseen category, a non-positive Box-Cox value, a non-finite sample dense or sparse, a sparse cell's duplicate sum, a percentile or feature range, a split order's out-of-range row — prints it in the invariant culture, so the message no longer changes with the machine's locale. ([#1683](https://github.com/CyrilB1531/lodestar/issues/1683))
- Before .NET 6 — on .NET Framework, .NET Core and .NET 5, and on legacy Mono, held there unmeasured — the refusals of an array past the largest one read those runtimes' bound for elements wider than a byte, `0x7FEFFFFF`, where a count between it and `Array.MaxLength` passed them and failed to allocate. ([#1614](https://github.com/CyrilB1531/lodestar/issues/1614))
- `KBinsDiscretizer` places its uniform edges and quantile levels with `np.linspace` and reads each percentile through numpy's own `_lerp`, so a value on an edge lands in scikit-learn's bin and a collapsed edge collapses. ([#1226](https://github.com/CyrilB1531/lodestar/issues/1226), [#1237](https://github.com/CyrilB1531/lodestar/issues/1237))
- `PowerTransformer` searches the Box-Cox exponent as `scipy.stats.boxcox` does, bracketed from `(-2, 2)` and unbounded with its overflow guard, where it clamped it to `[-2, 2]`, and takes both families' likelihoods and transforms in scipy's arithmetic, the variance directly where it holds and in scipy's logarithms where a power overflows or cancels, and searches the Yeo-Johnson exponent with `fminbound`'s own steps, so it stops where scikit-learn's does wherever the likelihood is not flat to rounding, where a column near `1e10` ran to its bound. ([#1227](https://github.com/CyrilB1531/lodestar/issues/1227))
- The dense `Normalizer` sums a row's L1 norm pairwise and its L2 norm in `row_norms`' `einsum` order, and `SimpleImputer`'s mean and `KnnImputer`'s fallback mean take `np.ma.mean`'s filled sums, so each lands on scikit-learn's last bit where a left-to-right sum missed it by an ulp — the L2 norm against numpy on x86-64, whose baseline kernel does not fuse a multiply-add as an Arm build's does. ([#1230](https://github.com/CyrilB1531/lodestar/issues/1230))
- A floating `NaN` category sorts last, as scikit-learn sorts it; `OneHotEncoder` names a `Half` as numpy writes a `float16`; and `OneHotEncoder` and `OrdinalEncoder` refuse an infinite floating category in `Fit`, and `OneHotEncoder` one it would pass over as unknown, as the reference's `allow-nan` check does. ([#1229](https://github.com/CyrilB1531/lodestar/issues/1229))
- Six behaviours now follow scikit-learn and numpy where they diverged — `Normalizer`'s floor, the medians and percentiles, `KBinsDiscretizer`'s constant feature, `PolynomialFeatures`' size check, `PowerTransformer`'s standardisation, and `StandardScaler` on a column whose sum could overflow in fit, partial fit and the mean-only path — and `KnnImputer` keeps its nearest donors in a bounded heap, ties to the lower row. ([#1230](https://github.com/CyrilB1531/lodestar/issues/1230))
- `StandardScaler.Fit` takes its mean and variance in `_incremental_mean_and_var`'s sums and numpy's order, so a nearly constant column gives scikit-learn's values to the last bit, and the `PowerTransformer` standardising through it its standardisation, the powers within an ulp of scipy's. ([#1230](https://github.com/CyrilB1531/lodestar/issues/1230))
- `QuantileTransformer.References` are `np.linspace(0, 1, n_quantiles)` to the last bit, where `i / (n - 1)` put some an ulp off. ([#1230](https://github.com/CyrilB1531/lodestar/issues/1230))
- String categories sort by code point, not by UTF-16 unit, as numpy sorts them. ([#1254](https://github.com/CyrilB1531/lodestar/issues/1254))
- `StandardScaler.Fit` over a `CsrMatrix` takes each column's variance in scikit-learn's two passes, so a column far from zero no longer loses its variance to cancellation. ([#1228](https://github.com/CyrilB1531/lodestar/issues/1228))
- `OneHotEncoder.Transform`, `KBinsDiscretizer.Transform`, `PolynomialFeatures.Transform` and the stratified splitters refuse a table past the largest array with a documented `ArgumentException` instead of wrapping in `int`. ([#1314](https://github.com/CyrilB1531/lodestar/issues/1314))
- `RepeatedKFold` and `RepeatedStratifiedKFold` refuse more repeats times folds than one list holds with a documented `ArgumentException` naming `repeatCount`, where the capacity wrapped under `capacity`. ([#1318](https://github.com/CyrilB1531/lodestar/issues/1318))
