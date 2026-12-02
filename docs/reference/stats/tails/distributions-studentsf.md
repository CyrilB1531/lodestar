# Distributions.StudentSf

The upper tail of Student's *t*: `P(T > t)`.

<!-- docs-declaration -->

```csharp
public static double StudentSf(double t, double df)
```

<!-- docs-declaration -->

```csharp
public static double StudentSf(double t, double df, bool acceptPrecisionLoss)
```

**Parameters** — `t` is the statistic. `df` is the degrees of freedom, which must be positive; `+∞` is the standard normal law, as scipy's is. `acceptPrecisionLoss` is `false` for the exact path, the two-argument overload's, and `true` for the double-only path the remarks describe.

**Returns** — `scipy.stats.t.sf(t, df)`; from df `1e20` the normal tail with its first term in `1/df`, `φ(t)(t³ + t)/(4 df)`, and to df `1e-12` its first order, `½ − (df/2) asinh(t/√df)`, within `1.3e-19` of the law and one half at every finite `t` to df `1e-20`, where scipy's reads `0` at `t = 1e300` (#1690).

**Exceptions** — `ArgumentOutOfRangeException` when `df` is not positive, `NaN` included.

**Example** — one tail, and the two-sided p-value a regression table prints.

```csharp
using Lodestar.Stats;

double upper = Distributions.StudentSf(2.0, 12.0);   // => 0.0343275…
double twoSided = 2.0 * upper;                        // => 0.0686550…

// Symmetric about zero, so the two tails of the same magnitude sum to one.
double whole = upper + Distributions.StudentSf(-2.0, 12.0);  // => 1
double fast = Distributions.StudentSf(2.0, 12.0, acceptPrecisionLoss: true);   // => 0.0343275…
```

**Remarks** — **one tail, not two.** A regression reports `2 × StudentSf(|t|, df)` beside each
coefficient, and doubling is the caller's step rather than this method's, because a one-sided test
exists and would be wrong to double.

Accurate into the far tail, which is the reason this member is published rather than left to a
caller's own approximation: the corpus behind it reaches `3.1e-24` and is compared relatively, so
an implementation returning zero there fails rather than passing on an absolute tolerance.

`df` of `NaN` is refused rather than propagated. It fails every ordering, so a guard written as
`df <= 0` would have let it through and returned a `NaN` probability from a public method.

**`acceptPrecisionLoss: true` computes in doubles alone** ([#1752](https://github.com/CyrilB1531/lodestar/issues/1752)): the incomplete beta by its continued fraction's even part, one division a pair of terms, by its closed form where a shape is one, by Temme's expansion where both shapes reach `3e4`, and by the double forms where a shape of 1000 meets one of at most 20 or more than 1000 times smaller, or where a shape passes `1e15`. It is ahead of Meta.Numerics on every case [`performance.md`](../../../../src/Lodestar.Stats/performance.md) times. Against 60-digit finite sums it lies at a median of 0 to 11 ulps and at most 831, where Math.NET Numerics lies at 5 to 6.9e5 and at most 2.5e11, and over 100,000 random points within `2e-11` of the exact path, relatively; it is not rounded once, so two neighbouring statistics can read their tails out of order. Below a df of one, from a df of `1e20`, past `|t| = 1e50`, or where the front or the tail it returns falls under `1e-280`, it is the exact path.

**Applies to** — net10.0, netstandard2.0.

**See also** — [`Distributions.StudentQuantile`](distributions-studentquantile.md),
[`Distributions.FisherSnedecorSf`](distributions-fishersnedecorsf.md), [`TTest`](../tests/ttest.md).
