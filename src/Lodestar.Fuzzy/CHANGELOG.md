# Changelog — Lodestar.Fuzzy

What changed in `Lodestar.Fuzzy`, one release at a time and newest first. Each entry is one
sentence, the issue and the commit, as [`CONTRIBUTING.md`](https://github.com/CyrilB1531/lodestar/blob/main/CONTRIBUTING.md#definition-of-done)'s item 7 sets out.

Everything before 1.0.0 is in [this file as it stood before the release](https://github.com/CyrilB1531/lodestar/blob/cf480848/src/Lodestar.Fuzzy/CHANGELOG.md), the [release tags](https://github.com/CyrilB1531/lodestar/tags) and the [closed issues](https://github.com/CyrilB1531/lodestar/issues?q=is%3Aissue+is%3Aclosed+label%3ALodestar.Fuzzy).

## [Unreleased]

## [1.0.0] — 2026-12-04

### Changed

- The `Lodestar.*` dependencies' floor is 1.0.0. ([#1109](https://github.com/CyrilB1531/lodestar/issues/1109))

### Fixed

- `Process.Cdist` refuses a matrix past the runtime's largest array, `Array.MaxLength` or `0x7FEFFFFF` before .NET 6, where it bounded it at `int.MaxValue` and a count between failed to allocate. ([#1614](https://github.com/CyrilB1531/lodestar/issues/1614))
- `Process.Extract` and `Process.ExtractOne` skip a null choice with its index kept and match nothing for a null query, and `Process.Cdist` scores either `0`, as rapidfuzz treats `None`, where they threw `ArgumentNullException`. ([#1233](https://github.com/CyrilB1531/lodestar/issues/1233))
- Every `Fuzz` scorer scores a null string `0` on either side, as rapidfuzz scores `None`, where it threw `ArgumentNullException`, so an undeclared `TextElement` beside a null now throws `ArgumentOutOfRangeException`. ([#1611](https://github.com/CyrilB1531/lodestar/issues/1611))
- `Deduplicator.FindClusters` refuses a null blocking key with an `ArgumentException` naming `blockingKey`, where `Dictionary` threw `ArgumentNullException` naming its own `key`. ([#1612](https://github.com/CyrilB1531/lodestar/issues/1612))
