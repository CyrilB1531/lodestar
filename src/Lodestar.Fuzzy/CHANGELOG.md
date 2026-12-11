# Changelog — Lodestar.Fuzzy

What changed in `Lodestar.Fuzzy`, one release at a time and newest first. Each entry is one
sentence, the issue and the commit, as [`CONTRIBUTING.md`](https://github.com/CyrilB1531/lodestar/blob/main/CONTRIBUTING.md#definition-of-done)'s item 7 sets out.

Everything before 1.0.0 is in [this file as it stood before the release](https://github.com/CyrilB1531/lodestar/blob/cf480848/src/Lodestar.Fuzzy/CHANGELOG.md), the [release tags](https://github.com/CyrilB1531/lodestar/tags) and the [closed issues](https://github.com/CyrilB1531/lodestar/issues?q=is%3Aissue+is%3Aclosed+label%3ALodestar.Fuzzy).

## [Unreleased]

### Changed

- `Process.Cdist` holds the equality table of each query up to 128 Latin-1 units across the choices under its default scorer, short Latin-1 queries packed into SIMD lanes where a vector unit is and enough queries share a width to pay for it, and each query's sorted tokens under `Fuzz.WRatio`, where a pair whose ceiling is under the cutoff is not scored; every cell is the pairwise score, bit for bit. ([#1904](https://github.com/CyrilB1531/lodestar/issues/1904))
- `Process.Extract` and `Process.ExtractOne` hold the query the same way under `Fuzz.Ratio`, except over a collection known to hold fewer than three, and `Fuzz.WRatio`, and stop a choice whose ceiling cannot enter the results. ([#1904](https://github.com/CyrilB1531/lodestar/issues/1904))
- The token scorers split and sort tokens as ranges of the string rather than a string apiece, and `Fuzz.PartialRatio` reads an ASCII needle's table by the unit itself, with the same scores. ([#1904](https://github.com/CyrilB1531/lodestar/issues/1904))
- The `Lodestar.Text` floor is 1.0.1, the release past GHSA-jhxf-6qff-p2jg, and the audit suppression that stood in for it goes. ([#1908](https://github.com/CyrilB1531/lodestar/issues/1908))

## [1.0.0] — 2026-12-04

### Changed

- The `Lodestar.*` dependencies' floor is 1.0.0. ([#1109](https://github.com/CyrilB1531/lodestar/issues/1109))

### Fixed

- `Process.Cdist` refuses a matrix past the runtime's largest array, `Array.MaxLength` or `0x7FEFFFFF` before .NET 6, where it bounded it at `int.MaxValue` and a count between failed to allocate. ([#1614](https://github.com/CyrilB1531/lodestar/issues/1614))
- `Process.Extract` and `Process.ExtractOne` skip a null choice with its index kept and match nothing for a null query, and `Process.Cdist` scores either `0`, as rapidfuzz treats `None`, where they threw `ArgumentNullException`. ([#1233](https://github.com/CyrilB1531/lodestar/issues/1233))
- Every `Fuzz` scorer scores a null string `0` on either side, as rapidfuzz scores `None`, where it threw `ArgumentNullException`, so an undeclared `TextElement` beside a null now throws `ArgumentOutOfRangeException`. ([#1611](https://github.com/CyrilB1531/lodestar/issues/1611))
- `Deduplicator.FindClusters` refuses a null blocking key with an `ArgumentException` naming `blockingKey`, where `Dictionary` threw `ArgumentNullException` naming its own `key`. ([#1612](https://github.com/CyrilB1531/lodestar/issues/1612))
