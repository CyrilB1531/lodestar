# A double-only path for the F and Student tails and quantiles

**Issues:** [#1752](https://github.com/CyrilB1531/lodestar/issues/1752).
**Status:** written with the work, 2026-12-02.
**Date:** 2026-12-02.

## The problem

[#1745](https://github.com/CyrilB1531/lodestar/issues/1745) took the F and Student tails to 106 bits and their
quantiles to the smallest double whose exact tail reaches `p`. That costs time against Math.NET Numerics and
Meta.Numerics, which compute in doubles: the 2026-10-27 run in `src/Lodestar.Stats/performance.md` read the tails at 6
to 7.5 times Math.NET's time and the quantiles at 5.6 to 8.4 times Meta.Numerics'. A caller who wants speed over the
last bits had no way to ask for it.

## The rule

- **Eight overloads, one Boolean.** `StudentSf`, `StudentCdf`, `StudentQuantile`, `StudentIsf`, `FisherSnedecorSf`,
  `FisherSnedecorCdf`, `FisherSnedecorQuantile` and `FisherSnedecorIsf` each gain an overload ending in
  `bool acceptPrecisionLoss`. `false` is the existing overload, called as it is. `true` takes the double-only path.
- **The double-only path holds** dfs from one (both shapes from ½), Student's df below `1e20` and `|t|` to `1e50`, F's
  split halves from `1e-280`, quantile targets from `1e-280` to one less it (for Student, the doubled tail `2·min(p, 1 − p)` and one less it), F roots from `1e-280` to `1e280`, and a front `x^a y^b / B(a, b)` from
  `1e-280`, and a tail or a root's small side from `1e-280`. **Outside that region it answers the exact path's value, bit
  for bit**, the refusals included. The double-only
  path never throws: each of its members answers NaN outside the region, and the public overload then calls the exact
  one, which validates.
- **The tail** is `I_x(a, b)` from `x = d₁f/(d₁f + d₂)` or `df/(df + t²)`, each half one division. Where a shape is one it
  is the closed form, `1 − y^b` or `x^a`, the power taken on the side whose logarithm keeps its digits. Where a shape
  passes `1e15`, or both reach `3e4` within a factor of 1000 of each other (Temme's expansion, `UniformBeta`), it is the
  double forms. Elsewhere the method is chosen from an estimate of the error A&S 26.5.8's continued fraction would leave
  at (a, b, x): where it is under `5e-11`, the fraction, its even part by Steed's method, each pair of terms over one
  denominator so a pair costs one division, times `Beta.FastFront`; else DiDonato and Morris's expansion (BGRAT) where
  its region holds; else Temme's expansion where both shapes reach `1e4` within a factor of 1000; else the exact
  path. The estimate is `4e-15 (A/B) √h/(1 + z²) + 3e-17 h + 4e-16 κ`, A the shape on
  the side the fraction runs, B the other, h the harmonic shape, z the point's distance from the mean in standard
  deviations and κ the condition number of the fraction's first term; it lies above the fraction's worst per decade of
  A/B and h over 100,000 points against the exact path's double-double.
- **The quantile** is Halley's iteration on the smaller tail, moving the smaller of `x` and `y` and forming the other as
  one less it, inside the bracket the residuals' signs keep, bisecting a step that leaves it. It stops where the step is
  under `2⁻⁵⁰` of the small side, or where Halley's predicted error, `(c₂² − c₃)e³` at the step for `e`, taken four
  times over, is under `2⁻⁵³` of it. Seeds: the closed form where a shape is one; the leading term `(p·a·B)^(1/a)` and its
  next order where it is under ¼; Cornish and Fisher's expansion to the excess kurtosis about the normal quantile; Meta
  Numerics' crude split; for Student, `Beta.StudentTail.Seed`. Sixteen steps without settling hands the call to the exact
  path.
- **What the quantile promises** is that the double-only tail at its internal point, the beta variable `x` the
  statistic is formed from, lies within `1e-10` of the target, relatively, or within what two ulps of `x` move the tail,
  up to the rounding of the statistic returned: the iteration settles on its steps, then reads the tail there and hands
  the call to the exact path past that bound. Two ulps: the double nearest a root leaves half of one, and the settling
  may land a neighbour off it. At dfs past 1e12 one ulp of `x` moves the tail some 1e-8, which the fixed `2e-11` before never
  met: 15.5% of isf calls with dfs to 1e15 ran sixteen steps and then the exact path, 5 times its time (#1752's review);
  with the two-ulp reach none of 19,952 does for that reason, and they take 1.1 µs to the exact path's 3.4 to 9.2. It
  is not the exact path's smallest double whose exact tail reaches `p`. Student's floor is on the one-sided tail it
  returns, as F's is. A seed whose root lies outside the region, or a Student tail under `e^(−340 df)`, hands the call
  over before iterating.

## Decisions

- **Overloads, not an optional parameter.** `StudentSf(double, double)` and `StudentQuantile(double, double)` shipped in
  0.5.0, and `Lodestar.Stats.Regression` 0.2 is compiled against them; an optional parameter replaces the two-argument
  signature in metadata and breaks such a binary with `MissingMethodException`, which the obsolete `FisherSf` exists to
  avoid. The two-argument overload is the default the issue asks for, `false` with no caller changed. All eight take
  the same shape so the page reads one way.
- **The even part by Steed, one division a pair**, not Lentz's three divisions a term nor a forward recurrence of
  convergents. Measured in a scratch harness, 2026-12-02, at dfs `(2000, 1e6)` and `f = 1.1`:
  Steed on each term 265 ns, its even part 235 ns, Meta.Numerics 252 ns (Stopwatch, tiered compilation off); the forward recurrence with one division a pair
  took 572 terms where Steed took 50, its convergents cancelling past a shape of 1e5 (`(a + n)² ≈ −d₂ₙ₊₁`).
- **`1 + d₁` from `y` past `x = ½`**, `(1 − b + y(a + b))/(a + 1)`: from `d₁` it cancelled, and the tail at dfs
  `(8, 602232)` was 1.1e5 ulps off the exact one, 2.6e4 after.
- **DiDonato and Morris's region to a small shape of 20**: through the fraction the tail at dfs `(1, 911544)` was
  1.25e5 ulps off, and with BGRAT taking that region the worst of 20,000 random F tails fell from 1.25e5 ulps to 2.4e4.
  Past 20, BGRAT's incomplete gamma at shape 1000 cost 1 µs at dfs `(2000, 1e6)`, four times the fraction.
- **And to shapes more than 1000 apart, whatever the small one** (the gate's differential, 60,000 F points against the
  exact path): the fraction on the large shape's side cancels in `1 + d·D` by about the ratio, `1.3e-3` relative at dfs
  `(3.7e14, 41)`. Swept over small shapes from 10 to `9e4` and ratios from 10 to `1e14`, the fraction held `6e-12` to a
  ratio of 1000 and BGRAT `3e-13` past it; at 300, the `(200, 2e5)` quantile took BGRAT and 868 ns, Meta.Numerics' 684.
- **Temme's expansion from both shapes of `3e4`, not `1e5`**: near the mean of shapes `(99999, 99999)` the fraction
  took 9 to 13 µs, twice the exact path's 4.9, and the expansion 0.6 µs. Its dropped term, of order `1/min(a, b)²`, is
  the band's worst in the differential below, `8.7e-12`.
- **A tail or a root under `1e-280` is the exact path's**: through the double forms a subnormal tail kept a digit, 2.5e-323
  for 3e-323 at dfs `(3, 2001)`, and an F root formed from a subnormal side, `FisherSnedecorIsf(1e-10, 1e300, 1)`, read
  `1e-4` off.
- **Halley's error predicted from the derivatives, not from the last step's**, so a seed near enough settles on one
  step: `FisherSnedecorIsf(0.3, 2000, 1e6)` takes one, its Cornish-Fisher seed `1.5e-8` off, and one more tail to confirm it.

- **The inversion stays on the double-only path in the far tails and at the median** (#1752's review). Its bracket is
  judged and halved on the small side, geometrically where its ends lie four or more times apart: judged on both sides, a
  root whose large side rounded to one sat on the starting end and every step was refused. Twice or half the target
  away it steps on `log T`, where on `T` it gained some two nats a tail. Halley's constant is taken on the step relative to
  the small side, where `x²` underflowed below `1.5e-162` and read NaN. Student's seed is split from `t/√df`, whose
  square overflowed past `1.3e154`. A tail under the floor reads as zero inside the iteration, which needs only the
  residual's sign. The quantiles handed to the exact path, 22% (F) and 6% (t) at `p` from `1e-100` to `1e-16` and 37%
  and 15% below by the review's count, fell to none of 4,000 random dfs from 1 to `1e6` per band, at most `1.8e-13`
  from the exact path; `DoubleOnlyTests.Far_tails_and_the_median_stay_on_the_double_only_path` holds a grid of them.
- **`I_½(a, a) = ½` is read at once**, as the exact path reads it: through the fraction, `FisherSnedecorSf(1, 2e4, 2e4,
  true)` took 1,980 ns to the exact path's 486.

## Measured

**Differential.** 60,000 random F points, a quarter with both dfs from `2e4` to `5e5`, and 40,000 Student ones over every
branch, dfs log-uniform from 1 to `1e16` and at the branches' bounds, statistics and targets from `1e-300`, against the
exact path: no tail past `1.6e-11` relative, the worst far tails below `1e-200` in Temme's region; no quantile past
`2.5e-13`.

**Speed.** `DoubleOnlyIncumbentBenchmarks`, BenchmarkDotNet 0.14.0, in-process toolchain, AMD Ryzen 7 8700G, .NET 10.0.15,
2026-12-02, under the machine lock: [`src/Lodestar.Stats/performance.md`](../../../src/Lodestar.Stats/performance.md) has
the table. The double-only path is ahead of Meta.Numerics on all ten cases, #1752's six and #1158's four.

**Accuracy.** `DoubleOnlyAccuracy`, which the first row's setup prints, scores each library against
[`stats_double_only.json`](../../../tests/oracles/stats_double_only.json): 686 F points at even dfs from 2 to 2e6, their two
tails the binomial sums of `I_x(a, b)` at 60 digits, and 90 Student points at even dfs from 2 to 1e6, A&S 26.7.3's
finite sum, at the scipy quantiles of levels from `1e-12` to `0.999` rounded to six digits. Ulps of the sum rounded once;
a misround is any other double. The quantile is judged on the smaller tail against the exact path's answer.

| region | kind | double-only median / max / off | Math.NET median / max / off |
| --- | --- | --- | --- |
| F, `ab/(a + b)` below 10 | tail | 0 / 72 / 337 of 728 | 250 / 5.0e7 / 603 |
| F, 10 to 1000 | tail | 2 / 831 / 356 of 546 | 2.9e3 / 2.4e7 / 477 |
| F, from 1000 | tail | 11 / 795 / 71 of 98 | 6.9e5 / 1.4e7 / 90 |
| t, df to 10 | tail | 1 / 21 / 30 of 60 | 5 / 1.5e11 / 40 |
| t, df 30 to 1000 | tail | 1 / 113 / 36 of 60 | 350 / 2.5e11 / 48 |
| t, df from 1e4 | tail | 0 / 21 / 26 of 60 | 1.5e5 / 2.0e11 / 50 |
| F, below 10 | quantile | 1 / 41 / 262 of 364 | 1.2e5 / 8.5e15 / 364 |
| F, 10 to 1000 | quantile | 1 / 19 / 201 of 273 | 4.3e4 / 9.0e15 / 273 |
| F, from 1000 | quantile | 1 / 9 / 31 of 49 | 1.8e4 / 8.8e15 / 49 |
| t, df to 10 | quantile | 2 / 17 / 25 of 30 | 4.8e4 / ∞ / 29 |
| t, df 30 to 1000 | quantile | 1 / 25 / 22 of 30 | 1.4e4 / 8.9e17 / 30 |
| t, df from 1e4 | quantile | 1 / 3 / 20 of 30 | 2.1e6 / 8.9e17 / 30 |

The double-only path is no worse than Math.NET on any region, median, maximum or count. Over scipy's corpus,
`stats_distribution_functions.json`, its t and F tails sit at a median of 0 and 1 ulp and its quantiles at 1, where
Math.NET's sit at 1, 5, and 1.3e4 to 6.6e5; its worst there is 4.2e3 ulps on an F tail, Math.NET's 8.4e15.

**The worst points found off the corpus** (the review's 300,000-point probe), against Math.NET Numerics at the same
points: `FisherSnedecorSf(1.4246900051886353, 13931.481074444655, 25897.626868318435)` reads 3.8e4 ulps from the exact
path, Math.NET's `0`; `FisherSnedecorIsf(0.10624032947895719, 1.3790324713937159, 1724.3601340516263)` 441 ulps, Math.NET's
8.5e3; `StudentIsf(0.0419021748062163, 1145.9993075672878)` 204 ulps, Math.NET's 4.9e3.

**The band of both shapes from `3e4` to `1e5`** (#1752's review): the exact path computes in doubles there too, and
against 60-digit binomial sums it stands up to `1.52e-11` off. The double-only tail's deviation from the mean is formed
from `f` there, and shapes over 1000 apart take BGRAT rather than Temme. Against the sums, at the 26 points of a
200,000-point sweep furthest from the exact path, the double-only tail fell from `2.16e-11` to `1.93e-11` at worst, and
400 random deep tails (`f` 10 to 40 standard deviations below one) stayed within `1.60e-11`; against the exact path, 3 of
200,000 far tails pass `2e-11`, `2.21e-11` at worst, the exact path's own error included.

**Superseded: the F tail bound of the fourth round**, `2e-11` of the sums and `2.2e-11` of the exact path, held over the
sums and the band above but not over the whole sweep below, which reached `5.2e-11` against the exact path.

**The promised bounds and the sweep that holds them** (#1752's review: fixed thresholds kept leaving corners where a
sampled maximum, written as a bound, was passed). A bound is promised only where the seeded sweep `DoubleOnlySweepTests`
holds it at `LODESTAR_DOUBLE_ONLY_SWEEP=100`, which pre-review-gate runs: 2 million F draws, dfs log-uniform from 1 to
`1e15` with a third of the pairs within a factor of two, at statistics a quarter log-uniform from `1e-30` to `1e30` and
the rest some standard deviations from the mean, both tails each; 2 million Student draws, df from 1 to `1e19`, `t`
across the centre and both tails; 200,000 quantile draws, p log-uniform down to `1e-280` or uniform. It holds the tails
within `1e-10` of the exact path, the promise, and the quantiles within `1e-11` of the exact path's answer, a measured
figure the quantile pages do not promise; the suite runs a hundredth
of it in seconds. An independent sweep (other seeds, 3.4 million F tails, 1.8 million Student tails, a million
quantiles) measured at worst `5.2e-11` for F tails (both shapes from `3e4`, the exact path's own `1.5e-11` included),
`4.8e-12` for Student's, `2.6e-13` and `1.4e-12` for the F and Student quantiles, and in every region Math.NET Numerics'
worst far past ours: `3.2e6` for F tails, past `1e200` for Student's, and failures for both quantiles. The tight
`2e-11` the earlier rounds wrote held over the sums but not over the sweep against the exact path, so it is no longer
promised.

**Tails past every double, answered here** (#1752's review): where Stirling's bounds on Γ and a bound on the tail over
its front put the small tail under half the smallest subnormal, `log(4.94e-324/2)`, it reads `0` and the other side `1`
before any method runs, and the small side between that and `1e-280` is the exact path's; the large side also reads `1`
wherever its complement's front falls under `1e-280`. Checked only past 30 standard deviations or a point within `1e-20`
of an end. The bound on the tail over its front is an upper bound at every shape: where both shapes reach one the
integrand is log-concave and lies under its tangent in logs at the point, so the tail is at most `f(x)/g`, g that
tangent's slope; else `(1 − t)^(b−1)` is at most `y^(b−1)` below one and one from it. The earlier `front/(a·min(1, y))`
undershot past a second shape of one and read `FisherSnedecorCdf(0.9945841256038314, 2e8, 2e8, true)` as `0` for the
exact `6.4e-323`; `DoubleOnlySweepTests` now runs below `1e-280`, subnormals included, and there takes nothing but the
exact path's value. `FisherSnedecorCdf(3018.2, 4118.26, 6559.62, true)` had taken 420 ns to the exact path's 231; the benchmark
rows `DoubleOnly_FisherCdf_Underflowed` and `DoubleOnly_FisherSf_Underflowed` time it at 42.6 and 43.3 ns, the exact path's
97.7 and 98.3 (2026-12-03, 17:38 to 17:53 UTC, a run whose exact path stood 9% above the previous one's).

**The fraction's tolerance is `5e-11`, and Temme's expansion takes over from both shapes of `1e4`** where neither the
fraction nor BGRAT holds: at `1e-11`, the fraction's first-term cancellation near its switch point, `(a + b)ε`, sent the
median quantiles of dfs around `(48713, 347225)` to the exact path.

## Settled

- **The quantile is not the exact path's.** It is a root of a tail that can sit hundreds of ulps from the exact one
  where the harmonic shape passes 10; the reference pages say so, and that `acceptPrecisionLoss: false` is the call for
  the smallest double reaching `p`.
- **Meta.Numerics is nearer the sums than the double-only path at Student's df to 10** (tails 1 / 6 ulps, quantiles 1 / 4,
  against 1 / 21 and 2 / 17). The issue's bar is Math.NET's; Meta.Numerics' laws take `log B` once, in their
  constructor, which a static call cannot.
- **No hypothesis test exposes the Boolean.** The issue left it to them "if they expose it"; none does, and adding it
  to `TTest` or `OneWayAnova` would be their own change.
- **The region's boundaries are not continuous**: at a df of one, at a front, a tail or a root of `1e-280`, at the
  bounds of DiDonato and Morris's region, the answer moves from one method to another by up to the larger method's error. The tails are not
  monotone in the statistic to within less than that error.
