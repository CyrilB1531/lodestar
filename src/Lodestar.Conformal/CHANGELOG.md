# Changelog — Lodestar.Conformal

What changed in `Lodestar.Conformal`, one release at a time and newest first. Each entry is one
sentence, the issue and the commit, as [`CONTRIBUTING.md`](https://github.com/CyrilB1531/lodestar/blob/main/CONTRIBUTING.md#definition-of-done)'s item 7 sets out.

Everything before 1.0.0 is in [this file as it stood before the release](https://github.com/CyrilB1531/lodestar/blob/cf480848/src/Lodestar.Conformal/CHANGELOG.md), the [release tags](https://github.com/CyrilB1531/lodestar/tags) and the [closed issues](https://github.com/CyrilB1531/lodestar/issues?q=is%3Aissue+is%3Aclosed+label%3ALodestar.Conformal).

## [Unreleased]

## [1.0.0] — 2026-12-04

### Added

- `CrossConformal` computes CV+, Jackknife+ and jackknife-after-bootstrap intervals at MAPIE parity, and `SplitConformal.GammaScores` and `GammaInterval` the gamma conformity score. ([#1159](https://github.com/CyrilB1531/lodestar/issues/1159))

### Changed

- The `Lodestar.*` dependencies' floor is 1.0.0. ([#1109](https://github.com/CyrilB1531/lodestar/issues/1109))

### Fixed

- `SplitConformal.LeastAmbiguousScores` compares the probability block's length in `long`, where a class count wrapping the product let a short block through to an index out of range. ([#1614](https://github.com/CyrilB1531/lodestar/issues/1614))
