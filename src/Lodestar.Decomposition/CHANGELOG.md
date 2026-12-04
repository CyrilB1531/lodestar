# Changelog — Lodestar.Decomposition

What changed in `Lodestar.Decomposition`, one release at a time and newest first. Each entry is one
sentence, the issue and the commit, as [`CONTRIBUTING.md`](https://github.com/CyrilB1531/lodestar/blob/main/CONTRIBUTING.md#definition-of-done)'s item 7 sets out.

Everything before 1.0.0 is in [this file as it stood before the release](https://github.com/CyrilB1531/lodestar/blob/cf480848/src/Lodestar.Decomposition/CHANGELOG.md), the [release tags](https://github.com/CyrilB1531/lodestar/tags) and the [closed issues](https://github.com/CyrilB1531/lodestar/issues?q=is%3Aissue+is%3Aclosed+label%3ALodestar.Decomposition).

## [Unreleased]

## [1.0.0] — 2026-12-04

### Changed

- `Nmf.Fit` starts from NNDSVDA by default, as scikit-learn's `init=None` does, every fitted array is a read-only view, and `TruncatedSvd.Fit` no longer forms the left singular vectors it discards. ([#1232](https://github.com/CyrilB1531/lodestar/issues/1232))
- The `Lodestar.*` dependencies' floor is 1.0.0. ([#1109](https://github.com/CyrilB1531/lodestar/issues/1109))

### Fixed

- Before .NET 6 — on .NET Framework, .NET Core and .NET 5, and on legacy Mono, held there unmeasured — the refusals of an array past the largest one read those runtimes' bound for elements wider than a byte, `0x7FEFFFFF`, where a count between it and `Array.MaxLength` passed them and failed to allocate. ([#1614](https://github.com/CyrilB1531/lodestar/issues/1614))
- `TruncatedSvd.Fit` and `Nmf.Fit` factor a matrix with fewer rows than columns as its transpose, as scikit-learn's `transpose="auto"` does, `TruncatedSvd.Fit` takes scikit-learn's `n_components <= n_features` bound and its variance ratio's two-pass total, and `PrincipalComponentVariance.Compute` rescales by a power of two a block whose Gram would leave the doubles, and refuses a variance past the largest double instead of throwing from the solver. ([#1228](https://github.com/CyrilB1531/lodestar/issues/1228), [#1231](https://github.com/CyrilB1531/lodestar/issues/1231), [#1255](https://github.com/CyrilB1531/lodestar/issues/1255), [#1256](https://github.com/CyrilB1531/lodestar/issues/1256))
- `TruncatedSvd.Fit` and `Nmf.Fit` refuse a range-finder block past the largest array by `componentCount`, where it failed inside `CsrMatrix` under a parameter `Fit` does not have, and both `Transform`s refuse a projection past it instead of throwing `OverflowException`. ([#1315](https://github.com/CyrilB1531/lodestar/issues/1315))
- `QrDecomposition.Householder` builds LAPACK's reflectors, so on a matrix of full rank its factors are `numpy.linalg.qr`'s entry for entry, signs, infinities and NaNs included, where a matrix holding `+∞` left a `NaN` on a pivot numpy reports infinite. ([#1305](https://github.com/CyrilB1531/lodestar/issues/1305))
