# Changelog — Lodestar.Extensions.MathNet

What changed in `Lodestar.Extensions.MathNet`, one release at a time and newest first. Each entry is one
sentence, the issue and the commit, as [`CONTRIBUTING.md`](https://github.com/CyrilB1531/lodestar/blob/main/CONTRIBUTING.md#definition-of-done)'s item 7 sets out.

Everything before 1.0.0 is in [this file as it stood before the release](https://github.com/CyrilB1531/lodestar/blob/cf480848/src/Lodestar.Extensions.MathNet/CHANGELOG.md), the [release tags](https://github.com/CyrilB1531/lodestar/tags) and the [closed issues](https://github.com/CyrilB1531/lodestar/issues?q=is%3Aissue+is%3Aclosed+label%3ALodestar.Extensions.MathNet).

## [Unreleased]

## [1.0.0] — 2026-12-04

### Changed

- The `Lodestar.*` dependencies' floor is 1.0.0. ([#1109](https://github.com/CyrilB1531/lodestar/issues/1109))
- `MathNetInterop.ToCsrMatrix` walks a diagonal matrix over its diagonal and a dense one over its own array, 86 to 330 times faster on a diagonal and 2.4 times on a 4,000-square dense matrix, where it read every cell. ([#1220](https://github.com/CyrilB1531/lodestar/issues/1220))

### Fixed

- Before .NET 6 — on .NET Framework, .NET Core and .NET 5, and on legacy Mono, held there unmeasured — the refusals of an array past the largest one read those runtimes' bound for elements wider than a byte, `0x7FEFFFFF`, where a count between it and `Array.MaxLength` passed them and failed to allocate. ([#1614](https://github.com/CyrilB1531/lodestar/issues/1614))
- The package's README, remarks and reference pages say which conversions copy three arrays and which walk a storage, which keep an explicit zero, and cite no decision for what it does not record. ([#1403](https://github.com/CyrilB1531/lodestar/issues/1403), [#1404](https://github.com/CyrilB1531/lodestar/issues/1404), [#1405](https://github.com/CyrilB1531/lodestar/issues/1405), [#1406](https://github.com/CyrilB1531/lodestar/issues/1406), [#1407](https://github.com/CyrilB1531/lodestar/issues/1407), [#1408](https://github.com/CyrilB1531/lodestar/issues/1408))
- `MathNetInterop.ToCsrMatrix` refuses a matrix with more rows than one array of row pointers holds, where `rows + 1` wrapped, and its remark no longer says Math.NET accepts only its own storages. ([#1529](https://github.com/CyrilB1531/lodestar/issues/1529), [#1530](https://github.com/CyrilB1531/lodestar/issues/1530))
- `MathNetInterop.ToSparseMatrix` refuses an inconsistent `CsrMatrix` with an `ArgumentException`, checked in its constructor's order, and sorts an unordered row itself rather than through Math.NET's unstable sort, adding a repeated column in stored order as `ToDense` does, and `ToCsrMatrix` reads a diagonal matrix from its array and refuses a caller's storage that reports an entry outside the matrix, more values than one array holds or two different walks. ([#1547](https://github.com/CyrilB1531/lodestar/issues/1547), [#1548](https://github.com/CyrilB1531/lodestar/issues/1548), [#1549](https://github.com/CyrilB1531/lodestar/issues/1549), [#1550](https://github.com/CyrilB1531/lodestar/issues/1550), [#1551](https://github.com/CyrilB1531/lodestar/issues/1551), [#1571](https://github.com/CyrilB1531/lodestar/issues/1571), [#1574](https://github.com/CyrilB1531/lodestar/issues/1574))
- `MathNetInterop.ToCsrMatrix` refuses with an `ArgumentException` under `matrix` a compressed-row storage whose public arrays were left inconsistent, where it threw `OverflowException` or named an internal parameter, and reads a null array as empty. ([#1608](https://github.com/CyrilB1531/lodestar/issues/1608))
