# Changelog — Lodestar.Cluster

What changed in `Lodestar.Cluster`, one release at a time and newest first. Each entry is one
sentence, the issue and the commit, as [`CONTRIBUTING.md`](https://github.com/CyrilB1531/lodestar/blob/main/CONTRIBUTING.md#definition-of-done)'s item 7 sets out.

Everything before 1.0.0 is in [this file as it stood before the release](https://github.com/CyrilB1531/lodestar/blob/cf480848/src/Lodestar.Cluster/CHANGELOG.md), the [release tags](https://github.com/CyrilB1531/lodestar/tags) and the [closed issues](https://github.com/CyrilB1531/lodestar/issues?q=is%3Aissue+is%3Aclosed+label%3ALodestar.Cluster).

## [Unreleased]

## [1.0.0] — 2026-12-04

### Added

- `KMeans.Fit`, `Dbscan.Fit` and `Dbscan.FitPrecomputed` take one weight per sample, and `KMeans` restarts from several given or drawn starts, keeping scikit-learn's winner. ([#1163](https://github.com/CyrilB1531/lodestar/issues/1163))

### Changed

- `KMeans` assigns one centre per vector lane, and `Dbscan.Fit` scans only the rows within reach along the widest feature. ([#1163](https://github.com/CyrilB1531/lodestar/issues/1163))
- The weighted overloads take `sampleWeight`, and `KMeans.Fit` takes it after `clusterCount`, as every other package names and places it. ([#1208](https://github.com/CyrilB1531/lodestar/issues/1208))
- The `Lodestar.*` dependencies' floor is 1.0.0. ([#1109](https://github.com/CyrilB1531/lodestar/issues/1109))

### Fixed

- `AgglomerativeClustering` refuses, under any linkage but single, more rows than one array of pairwise distances holds — from 65,537, 65,521 before .NET 6 — where the allocation failed, and, under single linkage, more rows than a merge tree of twice them less one fits in one array, where the lengths wrapped past 2³⁰ rows or failed to allocate. ([#1614](https://github.com/CyrilB1531/lodestar/issues/1614))
- `Dbscan.FitPrecomputed` refuses a negative distance, as scikit-learn refuses it. ([#1207](https://github.com/CyrilB1531/lodestar/issues/1207))
- `KMeans` runs Lloyd on the centred samples, as scikit-learn does, so `Iterations` matches `n_iter_` where a zero shift turned on rounding. ([#1208](https://github.com/CyrilB1531/lodestar/issues/1208))
