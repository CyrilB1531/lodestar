# Distributions.FisherSnedecorCdf

The *F* lower tail: `P(F ≤ f)`.

<!-- docs-declaration -->

```csharp
public static double FisherSnedecorCdf(double f, double numeratorDf, double denominatorDf)
```

<!-- docs-declaration -->

```csharp
public static double FisherSnedecorCdf(double f, double numeratorDf, double denominatorDf, bool acceptPrecisionLoss)
```

**Parameters** — `f` is the statistic; below zero the tail is zero, and `NaN` answers `NaN`. `numeratorDf` and `denominatorDf` are the two degrees of freedom, each of which must be positive and finite. `acceptPrecisionLoss` is `false` for the exact path, the three-argument overload's, and `true` for the double-only path the remarks describe.

**Returns** — `scipy.stats.f.cdf(f, dfn, dfd)`.

**Exceptions** — `ArgumentOutOfRangeException` when either degrees of freedom is not positive, `NaN` included.

**Example** — the mass below an overall test statistic of four.

```csharp
using Lodestar.Stats;

double below = Distributions.FisherSnedecorCdf(4.0, 2.0, 20.0);   // => 0.965428…
double fast = Distributions.FisherSnedecorCdf(4.0, 2.0, 20.0, acceptPrecisionLoss: true);   // => 0.965428…
```

**Remarks** — The regularized incomplete beta `I_y(d₁/2, d₂/2)` at `y = d₁f/(d₁f + d₂)`, evaluated on its own side, never as one minus [`FisherSnedecorSf`](distributions-fishersnedecorsf.md). `y` and `1 − y` are each formed by division, so at shapes `(1e10, 1)`, where `y` rounds to one, the complement still carries its digits; at `+∞` the tail is one.

**`acceptPrecisionLoss: true` computes in doubles alone** ([#1752](https://github.com/CyrilB1531/lodestar/issues/1752)): the incomplete beta by its continued fraction's even part, one division a pair of terms, by its closed form where a shape is one, by Temme's expansion where both shapes reach `3e4` within a factor of 1000 of each other, and by the double forms where a shape of 1000 meets one of at most 20 or more than 1000 times smaller (BGRAT), or where a shape passes `1e15`. It is ahead of Meta.Numerics on every case [`performance.md`](../../../../src/Lodestar.Stats/performance.md) times. Against 60-digit finite sums it lies at a median of 0 to 11 ulps and at most 831, where Math.NET Numerics lies at 5 to 6.9e5 and at most 2.5e11, and **within `2e-11` of 60-digit sums and `2.2e-11` of the exact path, relatively**, where measured: over 100,000 random points against the exact path, the worst found 3.8e4 ulps where Math.NET Numerics reads `0`; it is not rounded once, so two neighbouring statistics can read their tails out of order. Where both shapes lie from `3e4` to `1e5` the exact path computes in doubles too and stands up to `1.5e-11` from 60-digit sums; there this path keeps within `2e-11` of the sums, `1.93e-11` at worst over 426 points, and `2.2e-11` of the exact path. Below a df of one, where a half of `d₁f/(d₁f + d₂)`, the front or the tail it returns falls under `1e-280`, or at an end of the support, it is the exact path.

**Applies to** — net10.0, netstandard2.0.

**See also** — [`Distributions.FisherSnedecorSf`](distributions-fishersnedecorsf.md), [`Distributions.FisherSnedecorQuantile`](distributions-fishersnedecorquantile.md).
