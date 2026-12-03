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

**`acceptPrecisionLoss: true` computes in doubles alone** ([#1752](https://github.com/CyrilB1531/lodestar/issues/1752)): the incomplete beta by its closed form where a shape is one; by the double forms where a shape passes `1e15` or both reach `3e4` within a factor of 1000, Temme's expansion among them; else by its continued fraction's even part, one division a pair of terms, where that fraction's estimated error (from the shapes' ratio, the harmonic shape, the point's distance from the mean and its first term's cancellation) stays under `5e-11`; else by DiDonato and Morris's expansion (BGRAT) where it holds; else by Temme's expansion where both shapes reach `1e4` within a factor of 1000; else by the exact path. **It promises `1e-10` of the exact path, relatively**, which a seeded sweep holds: `DoubleOnlySweepTests` at `LODESTAR_DOUBLE_ONLY_SWEEP=100`, 2 million pairs of dfs log-uniform from 1 to `1e15`, a third within a factor of two, at statistics across the centre and both tails, each pair's two tails. Measured, not promised: the worst of 3.4 million tails of an independent sweep is `5.2e-11`, where Math.NET Numerics' is `3.2e6`; against 60-digit finite sums at even dfs the median is 0 to 11 ulps and the worst 831 ulps on the corpus, and `1.93e-11` on 426 points where both shapes lie from `3e4` to `1e5`, where the exact path itself stands up to `1.52e-11` from the sums. It is not rounded once, so two neighbouring statistics can read their tails out of order. It is ahead of Meta.Numerics on every case [`performance.md`](../../../../src/Lodestar.Stats/performance.md) times. Below a df of one, where a half of `d₁f/(d₁f + d₂)` or the tail it returns falls under `1e-280`, or at an end of the support, it is the exact path; but a tail that an upper bound puts under half the smallest subnormal, Stirling's bounds on its front times the integrand's on the rest, reads `0`, and the other side `1`, on this path, as the large side does wherever its complement's front falls under `1e-280`.

**Applies to** — net10.0, netstandard2.0.

**See also** — [`OneWayAnova`](../tests/onewayanova.md),
[`Distributions.StudentSf`](distributions-studentsf.md).
