# Distributions.FisherSnedecorSf

The upper tail of the *F* distribution: `P(F > f)`.

<!-- docs-declaration -->

```csharp
public static double FisherSnedecorSf(double f, double numeratorDf, double denominatorDf)
```

<!-- docs-declaration -->

```csharp
public static double FisherSnedecorSf(double f, double numeratorDf, double denominatorDf, bool acceptPrecisionLoss)
```

**Parameters** — `f` is the statistic. `numeratorDf` and `denominatorDf` are the two degrees of
freedom, both of which must be positive and finite. `acceptPrecisionLoss` is `false` for the exact path, the three-argument overload's, and `true` for the double-only path the remarks describe.

**Returns** — `scipy.stats.f.sf(f, dfn, dfd)`.

**Exceptions** — `ArgumentOutOfRangeException` when either degrees-of-freedom argument is not
positive, `NaN` included.

**Example** — the overall significance of a model with two regressors on twenty residual degrees
of freedom.

```csharp
using Lodestar.Stats;

double overall = Distributions.FisherSnedecorSf(4.0, 2.0, 20.0);  // => 0.0345716…

// Far into the tail, where an absolute tolerance would accept a zero.
double extreme = Distributions.FisherSnedecorSf(500.0, 3.0, 100.0);  // => 4.8466962308085…
double fast = Distributions.FisherSnedecorSf(4.0, 2.0, 20.0, acceptPrecisionLoss: true);  // => 0.0345716…
```

**Remarks** — the same tail one-way ANOVA already reports here, exposed for a caller that computed
its own *F* — a regression's overall test, or a nested-model comparison — rather than handing this
package its groups.

The two degrees of freedom are **not** interchangeable: `FisherSnedecorSf(f, a, b)` and `FisherSnedecorSf(f, b, a)`
are different numbers, and the numerator's is the one that counts the constraints being tested.

**`acceptPrecisionLoss: true` computes in doubles alone** ([#1752](https://github.com/CyrilB1531/lodestar/issues/1752)): the incomplete beta by its continued fraction's even part, one division a pair of terms, by its closed form where a shape is one, by Temme's expansion where both shapes reach `3e4` within a factor of 1000 of each other, and by the double forms where a shape of 1000 meets one of at most 20 or more than 1000 times smaller (BGRAT), or where a shape passes `1e15`. It is ahead of Meta.Numerics on every case [`performance.md`](../../../../src/Lodestar.Stats/performance.md) times. Against 60-digit finite sums it lies at a median of 0 to 11 ulps and at most 831, where Math.NET Numerics lies at 5 to 6.9e5 and at most 2.5e11, and **within `2e-11` of 60-digit sums and `2.2e-11` of the exact path, relatively**, where measured: over 100,000 random points against the exact path, the worst found 3.8e4 ulps where Math.NET Numerics reads `0`; it is not rounded once, so two neighbouring statistics can read their tails out of order. Where both shapes lie from `3e4` to `1e5` the exact path computes in doubles too and stands up to `1.5e-11` from 60-digit sums; there this path keeps within `2e-11` of the sums, `1.93e-11` at worst over 426 points, and `2.2e-11` of the exact path. Below a df of one, where a half of `d₁f/(d₁f + d₂)`, the front or the tail it returns falls under `1e-280`, or at an end of the support, it is the exact path.

**Applies to** — net10.0, netstandard2.0.

**See also** — [`OneWayAnova`](../tests/onewayanova.md),
[`Distributions.StudentSf`](distributions-studentsf.md).
