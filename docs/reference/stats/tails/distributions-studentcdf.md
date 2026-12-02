# Distributions.StudentCdf

Student's *t* lower tail: `P(T ≤ t)`.

<!-- docs-declaration -->

```csharp
public static double StudentCdf(double t, double df)
```

<!-- docs-declaration -->

```csharp
public static double StudentCdf(double t, double df, bool acceptPrecisionLoss)
```

**Parameters** — `t` is the statistic; `NaN` answers `NaN`. `df` is the degrees of freedom, which must be positive; `+∞` is the standard normal law, as scipy's is. `acceptPrecisionLoss` is `false` for the exact path, the two-argument overload's, and `true` for the double-only path the remarks describe.

**Returns** — `scipy.stats.t.cdf(t, df)`, the upper tail of `−t`; from df `1e20` the normal law's lower tail less its first term in `1/df`, and to df `1e-12` the first-order `½ + (df/2) asinh(t/√df)`, one half at every finite `t` to df `1e-20`, where scipy's reads `1` at `t = 1e300` (#1690).

**Exceptions** — `ArgumentOutOfRangeException` when `df` is not positive, `NaN` included.

**Example** — a one-sided lower p-value on ten degrees of freedom.

```csharp
using Lodestar.Stats;

double lower = Distributions.StudentCdf(-2.0, 10.0);   // => 0.036694…
double fast = Distributions.StudentCdf(-2.0, 10.0, acceptPrecisionLoss: true);   // => 0.036694…
```

**Remarks** — The upper tail of `−t`, by the law's symmetry, so a small lower tail keeps its digits.

**`acceptPrecisionLoss: true` computes in doubles alone** ([#1752](https://github.com/CyrilB1531/lodestar/issues/1752)): the incomplete beta by its continued fraction's even part, one division a pair of terms, by its closed form where a shape is one, by Temme's expansion where both shapes reach `3e4`, and by the double forms where a shape of 1000 meets one of at most 20 or more than 1000 times smaller, or where a shape passes `1e15`. It is ahead of Meta.Numerics on every case [`performance.md`](../../../../src/Lodestar.Stats/performance.md) times. Against 60-digit finite sums it lies at a median of 0 to 11 ulps and at most 831, where Math.NET Numerics lies at 5 to 6.9e5 and at most 2.5e11, and over 100,000 random points within `2e-11` of the exact path, relatively; it is not rounded once, so two neighbouring statistics can read their tails out of order. Below a df of one, from a df of `1e20`, past `|t| = 1e50`, or where the front or the tail it returns falls under `1e-280`, it is the exact path.

**Applies to** — net10.0, netstandard2.0.

**See also** — [`Distributions.StudentSf`](distributions-studentsf.md), [`Distributions.StudentQuantile`](distributions-studentquantile.md).
