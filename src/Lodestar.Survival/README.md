# Lodestar.Survival

[![Lodestar.Survival on NuGet](https://img.shields.io/nuget/v/Lodestar.Survival?label=NuGet&color=004880)](https://www.nuget.org/packages/Lodestar.Survival)

Survival analysis: the Kaplan-Meier survival function with Greenwood variance and log-log confidence
intervals, right- or left-censored, its restricted mean and fixed-time comparison, the Nelson-Aalen
cumulative hazard and the Breslow-Fleming-Harrington curve, the log-rank family — weighted,
multi-group and pairwise — the concordance index, the Cox proportional-hazards model — stratified,
weighted, penalised, robust, with its proportional hazards test, predictions and a time-varying
form — Aalen's additive hazards model, and the parametric models: six univariate fits and three
accelerated failure time regressions, right-, left- or interval-censored, with weights and delayed
entry. No C#
implementation of these existed before this package.

## Install

```bash
dotnet add package Lodestar.Survival
```

## Example

```csharp
using Lodestar.Survival;

// Three subjects: an event at 1, a censoring at 2, an event at 3.
KaplanMeierCurve curve = KaplanMeier.Estimate([1, 2, 3], [true, false, true]);

double afterFirst = curve.Survival[1];   // 0.666…
```

## Parity

Replayed against lifelines.
[`docs/equivalence.md`](https://github.com/CyrilB1531/lodestar/blob/main/docs/equivalence.md) maps each Python call to its C#
counterpart, with every deliberate divergence.

## Dependencies

A core package ([decision 0003](https://github.com/CyrilB1531/lodestar/blob/main/docs/decisions/0003-the-package-layout-tiers-boundaries-and-edges.md)),
built for `net10.0` and `netstandard2.0`:

- `Lodestar.Stats` 1.0.0 or later
- `Lodestar.Abstractions` 1.0.0 or later
- `System.Memory` 4.6.3 or later, on `netstandard2.0` only
- `System.Numerics.Vectors` 4.6.1 or later, on `netstandard2.0` only

## Documentation

- Guide: [survival analysis](https://github.com/CyrilB1531/lodestar/blob/main/docs/guides/survival-analysis.md)
- Reference: [survival/estimators](https://github.com/CyrilB1531/lodestar/blob/main/docs/reference/survival/estimators.md)
- [Changelog](https://github.com/CyrilB1531/lodestar/blob/main/src/Lodestar.Survival/CHANGELOG.md)
- [Performance](https://github.com/CyrilB1531/lodestar/blob/main/src/Lodestar.Survival/performance.md)
- [All packages](https://github.com/CyrilB1531/lodestar/blob/main/README.md)
