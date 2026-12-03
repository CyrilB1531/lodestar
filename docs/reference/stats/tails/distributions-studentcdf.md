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

**`acceptPrecisionLoss: true` computes in doubles alone** ([#1752](https://github.com/CyrilB1531/lodestar/issues/1752)): the incomplete beta `I_x(df/2, ½)` by its continued fraction's even part, one division a pair of terms, where that fraction's estimated error stays under `5e-11`; else by DiDonato and Morris's expansion (BGRAT), which holds from df 2000; by its closed form at df 2; by the double forms past df `2e15`; else by the exact path. **It promises `1e-10` of the exact path, relatively**, which a seeded sweep holds: `DoubleOnlySweepTests` at `LODESTAR_DOUBLE_ONLY_SWEEP=100`, 2 million dfs log-uniform from 1 to `1e19` at statistics across the centre and both tails, each one's two tails. Measured, not promised: the worst of 1.8 million tails of an independent sweep is `4.8e-12`, where Math.NET Numerics' passes `1e200`; against 60-digit finite sums at even dfs the median is 0 to 1 ulp and the worst 113 ulps. It is not rounded once, so two neighbouring statistics can read their tails out of order. It is ahead of Meta.Numerics on every case [`performance.md`](../../../../src/Lodestar.Stats/performance.md) times. Below a df of one, from a df of `1e20`, past `|t| = 1e50`, or where the tail it returns falls under `1e-280`, it is the exact path; but a tail that an upper bound puts under half the smallest subnormal, Stirling's bounds on its front times the integrand's on the rest, reads `0`, and the other side `1`, on this path, as the large side does wherever its complement's front falls under `1e-280`.

**Applies to** — net10.0, netstandard2.0.

**See also** — [`Distributions.StudentSf`](distributions-studentsf.md), [`Distributions.StudentQuantile`](distributions-studentquantile.md).
