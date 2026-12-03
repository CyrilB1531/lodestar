# Distributions.StudentIsf

The `t` with `P(T > t) = p`: the inverse of `StudentSf`.

<!-- docs-declaration -->

```csharp
public static double StudentIsf(double p, double df)
```

<!-- docs-declaration -->

```csharp
public static double StudentIsf(double p, double df, bool acceptPrecisionLoss)
```

**Parameters** — `p` is a probability in `[0, 1]`; `0` answers `+∞` and `1` answers `−∞`. `df` is the degrees of freedom, which must be positive; `+∞` is the standard normal law, as scipy's is. `acceptPrecisionLoss` is `false` for the exact path, the two-argument overload's, and `true` for the double-only path the remarks describe.

**Returns** — `scipy.stats.t.isf(p, df)`, except where the root lies past the largest double, at a df below `1.05` and `p` near one half or tiny: `±∞` there, but the largest double of that sign where its rounded tail is `p`, or its smaller one the smaller of `p` and one less `p`, where scipy answers finite values that are roots of no tail (`t.isf(0.4, 1e-300)` is `6703.9`), and every `p` but one half from df `1e-20` down (#1690).

**Exceptions** — `ArgumentOutOfRangeException` when `p` is outside `[0, 1]`, `NaN` included, or when `df` is not positive.

**Example** — the upper 2.5% point on twelve degrees of freedom.

```csharp
using Lodestar.Stats;

double upper = Distributions.StudentIsf(0.025, 12.0);   // => 2.178812…
double fast = Distributions.StudentIsf(0.025, 12.0, acceptPrecisionLoss: true);   // => 2.178812…
```

**Remarks** — The mirror of [`StudentQuantile`](distributions-studentquantile.md). **It reaches past `1.3e154`**: the Cauchy's (`df = 1`) point at `1e-300` is `1/(π·1e-300) = 3.18e299`, which an overflowing `t²` used to cap (#1158). **It searches for the smallest double whose upper tail before its last rounding falls to `p`**, but where its root lies past every double, `±∞` there as above unless at the largest double of that sign [`StudentSf`](distributions-studentsf.md) rounds to `p`, or the smaller tail there, as [`StudentSf`](distributions-studentsf.md) rounds it, to the smaller of `p` and one less `p`, which answers that double ([#1746](https://github.com/CyrilB1531/lodestar/issues/1746)), judged on the smaller tail, one less `p` past one half. **The contract is 8 ulps** (Cyril, 2026-10-29): the tail at the answer lies within 8 ulps of its target, or the answer lies next to the crossing where one ulp of the statistic moves the tail further, past the 14 to 15 digits Algorithm 708 certifies; the smallest double reaching it is the method's aim, not its promise. The tail is the regularized incomplete beta to 106 bits, rounded once, within 8 ulps of its exact value and monotone in the statistic to within that, and Newton steps on it settle the inversion's root, with a search of the doubles within 128 ulps of where they land, then of the root, then from the root however far; to df `1e-12` it is the first order's closed-form root, and from `1e20` the normal law's; at `p = 0.5` it is `0`, the median; where `p` and the inversion's root's tail are both subnormal it answers that root, the exact tail telling nothing finer than a subnormal's granule ([#1745](https://github.com/CyrilB1531/lodestar/issues/1745)).

A point past the largest double, such as the `1e-300` point on half a degree of freedom near `1e600`, is `±∞` rather than `±1.8e308`.

**`acceptPrecisionLoss: true` computes in doubles alone** ([#1752](https://github.com/CyrilB1531/lodestar/issues/1752)): Halley's iteration on the smaller tail, from Cornish and Fisher's expansion, a leading term or a closed form, stopped where its step is under `2⁻⁵⁰` of the root's small side or its predicted error under `2⁻⁵³`. **It promises that the double-only tail at its internal point, the beta variable the statistic is formed from, lies within `1e-10` of `p`, relatively, or within what two ulps of that point move the tail, up to the rounding of the statistic returned**, which the iteration checks before it answers and hands the call to the exact path where it fails; and that the answer lies within `1e-11` of the exact path's, relatively, which `DoubleOnlySweepTests` at `LODESTAR_DOUBLE_ONLY_SWEEP=100` holds over 200,000 draws of p log-uniform down to `1e-280` and across the body. It is not the smallest double whose exact tail reaches `p`. Measured, not promised: the worst of a million quantiles of an independent sweep is `1.4e-12` from the exact path's answer, where Math.NET Numerics' fails outright; over the 60-digit sums' points the median is 1 to 2 ulps and the worst 41. It is ahead of Meta.Numerics on every case [`performance.md`](../../../../src/Lodestar.Stats/performance.md) times. Below a df of one, from a df of `1e20`, with the doubled tail `2·min(p, 1 − p)` or one less it under `1e-280`, where the root's small side falls under `1e-280`, or where the check or sixteen steps fail, it is the exact path.

**Applies to** — net10.0, netstandard2.0.

**See also** — [`Distributions.StudentQuantile`](distributions-studentquantile.md), [`Distributions.StudentSf`](distributions-studentsf.md).
