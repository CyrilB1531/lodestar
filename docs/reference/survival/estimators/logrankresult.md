# LogRankResult

The outcome of a log-rank test, two groups or more.

<!-- docs-declaration -->

```csharp
public sealed record LogRankResult(double Statistic, double PValue, int DegreesOfFreedom)
```

**Parameters** — `Statistic` is the log-rank statistic, `PValue` its upper-tail chi-squared
probability, read for two groups as the equal normal tail of its root where the observed-less-expected difference is non-zero and finite and its variance positive and finite; otherwise [`Distributions.ChiSquaredSf`](../../stats/tails/distributions-chisquaredsf.md) of the statistic, and `DegreesOfFreedom` is one for two groups and one fewer than the groups for more.

**Example** — two arms that cannot separate.

```csharp
using Lodestar.Survival;

LogRankResult result = LogRank.Test(
    [2, 4, 6], [true, true, true],
    [2, 4, 6], [true, true, true]);

double statistic = result.Statistic;  // => 0
double p = result.PValue;  // => 1
int df = result.DegreesOfFreedom;  // => 1
```

**Remarks** — `Statistic` is a quadratic form and is never negative. `DegreesOfFreedom` is a field
rather than a constant because [`LogRank.MultiGroup`](logrank-multigroup.md) reports `k − 1`, and a
caller reading it should not have to know which test produced the record.

`PValue` comes from
[`Distributions.ChiSquaredSf`](../../stats/tails/distributions-chisquaredsf.md), the same tail the
chi-squared tests in `Lodestar.Stats` report — but for two groups, where it is the equal normal tail
[`Distributions.NormalSf`](../../stats/tails/distributions-normalsf.md) of the statistic's root, that
root held past a double, since the square's rounding costs the far tail its digits
([#1854](https://github.com/CyrilB1531/lodestar/issues/1854)), wherever the observed-less-expected difference is
non-zero and finite and its variance positive and finite.

**Applies to** — net10.0, netstandard2.0.

**See also** — [`LogRank.Test`](logrank-test.md).

## Members

| Member | What it does |
| --- | --- |
| [`LogRankResult.GetHashCode`](logrankresult-gethashcode.md) | A hash consistent with the equality, every `NaN` alike. |
