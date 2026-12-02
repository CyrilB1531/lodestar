# Performance — Lodestar.Survival

What `Lodestar.Survival` costs against the library a reader would otherwise reach for. How to read
a row, and what this page leaves out:
[`docs/guides/performance.md`](../../docs/guides/performance.md#how-to-read-a-row).

## Aalen's additive model against lifelines (issue #1173)

Full method:
[`bench/README.md`](https://github.com/CyrilB1531/lodestar/blob/main/bench/README.md#69-aalens-additive-model-against-lifelines-issue-1173).
lifelines 0.30.3 on numpy 2.5.3 is the incumbent: no free .NET library fits the model. Machine: AMD
Ryzen 7 8700G w/ Radeon 780M Graphics, 1 CPU, 16 logical and 8 physical cores, .NET 10.0.12, under the
repository's machine lock on 2026-09-26: the C# side 16:22 to 16:23 UTC, the Python side at 16:23 UTC.
Milliseconds of processor time per call, best of five, four covariates.

| operation | 1,000 | 10,000 |
| --- | ---: | ---: |
| [`AalenAdditive.Fit`](../../docs/reference/survival/estimators/aalenadditive-fit.md) | 5.02 / 278 (**55.3**) | 139 / 1,458 (**10.5**) |
| `Fit`, weighted, both penalties | 5.00 / 280 (**55.9**) | 139 / 1,435 (**10.3**) |
| [`PredictSurvivalFunction`](../../docs/reference/survival/estimators/aalensummary-predictsurvivalfunction.md), 100 subjects | 0.577 / 0.931 (**1.61**) | 2.42 / 4.57 (**1.89**) |

Each cell is Lodestar / lifelines, and the ratio lifelines over Lodestar.

**How it reads.** Ahead on every row in processor time. lifelines spreads its products over BLAS
threads, so on the elapsed clock its fit is 2.6× behind at 10,000 rather than 10×, and its prediction
at 10,000 is ahead, 1.14 ms against 2.21: the prediction is a product and an exponential per subject
and event time, which numpy vectorises and this computes one at a time. Both fits rebuild the product
of the covariates over the subjects at risk at every event time, so the cost grows with events times
subjects on both sides.

## Parametric survival models against lifelines (issue #1172)

Full method:
[`bench/README.md`](https://github.com/CyrilB1531/lodestar/blob/main/bench/README.md#68-parametric-survival-models-against-lifelines-issue-1172).
lifelines 0.30.3 on numpy 2.5.3 is the incumbent: no free .NET library fits these models. Machine: AMD
Ryzen 7 8700G w/ Radeon 780M Graphics, 1 CPU, 16 logical and 8 physical cores, .NET 10.0.12, under the
repository's machine lock on 2026-09-26: the Python side 12:48 to 12:52 UTC, the C# side 12:57 to 12:59
UTC. Milliseconds of processor time per call, best of five, four covariates for the regressions, each
fit at lifelines' defaults as a caller runs it — which stop short of the maximum this reaches.

| operation | 1,000 | 10,000 |
| --- | ---: | ---: |
| [`ParametricSurvival.Fit`](../../docs/reference/survival/estimators/parametricsurvival-fit.md), Weibull | 1.84 / 25.2 (**13.7**) | 18.4 / 30.0 (**1.63**) |
| [`FitLeftCensored`](../../docs/reference/survival/estimators/parametricsurvival-fitleftcensored.md), log-logistic | 3.69 / 36.7 (**9.95**) | 40.9 / 69.4 (**1.70**) |
| [`FitIntervalCensored`](../../docs/reference/survival/estimators/parametricsurvival-fitintervalcensored.md), log-normal | 3.37 / 68.3 (**20.3**) | 34.7 / 142 (**4.10**) |
| `Fit`, generalized gamma | 37.4 / 429 (**11.5**) | 481 / 1,130 (**2.35**) |
| [`AcceleratedFailureTime.Fit`](../../docs/reference/survival/estimators/acceleratedfailuretime-fit.md), Weibull | 4.04 / 49.6 (**12.3**) | 40.4 / 58.3 (**1.44**) |
| `Fit`, log-normal, ridge 0.1, robust variance | 6.70 / 1,897 (**283**) | 87.4 / 18,108 (**207**) |
| [`FitIntervalCensored`](../../docs/reference/survival/estimators/acceleratedfailuretime-fitintervalcensored.md), log-logistic | 6.72 / 77.0 (**11.5**) | 62.5 / 113 (**1.81**) |
| [`BreslowFlemingHarrington.Estimate`](../../docs/reference/survival/estimators/breslowflemingharrington-estimate.md) | 0.087 / 2.81 (**32.4**) | 1.62 / 3.81 (**2.36**) |
| [`KaplanMeier.EstimateLeftCensored`](../../docs/reference/survival/estimators/kaplanmeier-estimateleftcensored.md) | 0.054 / 3.38 (**63.2**) | 0.647 / 4.48 (**6.92**) |

Each cell is Lodestar / lifelines, and the ratio lifelines over Lodestar.

**How it reads.** Ahead on every row, by less at 10,000: lifelines' likelihoods are vectorised numpy
whose cost barely grows from 1,000 to 10,000, while each Newton step here is a pass over the subjects.
The regressions differentiate each subject in its two linear predictors alone and carry the result to
the coefficients, so a step costs the square of the coefficients once per subject, not per operation.
The robust variance is the outlier because lifelines differentiates each subject separately through
autograd; the generalized gamma pays here for the incomplete gamma evaluated at five shapes per term.

## The extended Cox model against lifelines (issue #1171)

Full method:
[`bench/README.md`](https://github.com/CyrilB1531/lodestar/blob/main/bench/README.md#67-the-extended-cox-model-against-lifelines-issue-1171).
lifelines 0.30.3 on numpy 2.5.3 is the incumbent: no free .NET library fits a Cox model. Machine: AMD
Ryzen 7 8700G w/ Radeon 780M Graphics, 1 CPU, 16 logical and 8 physical cores, .NET 10.0.12, under the
repository's machine lock on 2026-09-26: the C# side 10:18 to 10:19 UTC, the Python side 10:19 to 10:21
UTC. Milliseconds of processor time per call, best of five, four covariates, each fit at lifelines'
defaults as a caller runs it.

| operation | 1,000 | 10,000 |
| --- | ---: | ---: |
| [`CoxProportionalHazards.Fit`](../../docs/reference/survival/estimators/coxproportionalhazards-fit.md), three strata, weighted | 0.493 / 56.6 (**115**) | 5.74 / 316 (**55.1**) |
| `Fit`, ridge 0.1, robust variance | 0.551 / 54.7 (**99.3**) | 6.79 / 568 (**83.7**) |
| `Fit`, lasso 0.05 | 4.00 / 480 (**120**) | 36.8 / 3,155 (**85.8**) |
| [`TestProportionalHazards`](../../docs/reference/survival/estimators/coxproportionalhazards-testproportionalhazards.md), rank | 0.081 / 10.3 (**126**) | 1.43 / 98.5 (**69.0**) |
| [`PredictSurvivalFunction`](../../docs/reference/survival/estimators/coxsummary-predictsurvivalfunction.md), 100 subjects × 10 times | 0.020 / 0.790 (**40.0**) | 0.021 / 0.786 (**37.6**) |
| [`CoxTimeVarying.Fit`](../../docs/reference/survival/estimators/coxtimevarying-fit.md), two intervals per subject | 40.0 / 159 (**3.98**) | 1,563 / 2,802 (**1.79**) |

Each cell is Lodestar / lifelines, and the ratio lifelines over Lodestar.

**How it reads.** Ahead on every row. The time-varying fit is the close one: at each event time both
sides rebuild the risk set from every interval, lifelines' algorithm and this one's, so the cost grows
with events times intervals on both sides and the margin is only the per-interval arithmetic. The lasso
is lifelines' own loop, reproduced step for step, so both sides take the same number of steps; the
robust variance is linear here where lifelines' score residuals are quadratic in the subjects.

## The log-rank family, the restricted mean and the concordance index against lifelines (issue #1170)

Full method:
[`bench/README.md`](https://github.com/CyrilB1531/lodestar/blob/main/bench/README.md#66-the-log-rank-family-the-restricted-mean-and-the-concordance-index-against-lifelines-issue-1170).
No .NET library computes any of these, so lifelines 0.30.3 on numpy 2.5.3 is the incumbent. Machine:
AMD Ryzen 7 8700G w/ Radeon 780M Graphics, 1 CPU, 16 logical and 8 physical cores, .NET 10.0.15,
under the repository's machine lock on 2026-11-30, after #1854 read the two-group log-rank's and
`CompareAt`'s tails at a quotient held past a double: the C# side 21:44 to 21:47 UTC, the Python side
21:47 to 21:49 UTC. Milliseconds of processor time per call, best of five; each operation includes
the fit it reads.

| operation | 1,000 | 10,000 | 100,000 |
| --- | ---: | ---: | ---: |
| [`LogRank.Test`](../../docs/reference/survival/estimators/logrank-test.md), Wilcoxon, weighted | 0.016 / 6.27 (**380**) | 0.167 / 7.59 (**45.4**) | 3.27 / 15.3 (**4.70**) |
| `LogRank.Test`, Fleming-Harrington | 0.022 / 9.72 (**439**) | 0.215 / 12.5 (**58.0**) | 3.09 / 23.7 (**7.66**) |
| [`LogRank.MultiGroup`](../../docs/reference/survival/estimators/logrank-multigroup.md), five groups | 0.072 / 13.0 (**182**) | 1.60 / 22.7 (**14.2**) | 8.09 / 37.0 (**4.58**) |
| [`LogRank.Pairwise`](../../docs/reference/survival/estimators/logrank-pairwise.md), ten pairs | 0.181 / 66.1 (**365**) | 3.06 / 76.9 (**25.2**) | 37.0 / 157 (**4.25**) |
| [`KaplanMeier.RestrictedMean`](../../docs/reference/survival/estimators/kaplanmeier-restrictedmean.md), with the fit | 0.060 / 493 (**8,269**) | 1.25 / 520 (**417**) | 6.44 / 194 (**30.1**) |
| [`KaplanMeier.CompareAt`](../../docs/reference/survival/estimators/kaplanmeier-compareat.md), with two fits | 0.024 / 6.96 (**286**) | 0.269 / 8.65 (**32.1**) | 3.59 / 18.0 (**5.03**) |
| [`Concordance.Index`](../../docs/reference/survival/estimators/concordance-index.md) | 0.033 / 4.09 (**126**) | 1.58 / 49.1 (**31.1**) | 19.9 / 430 (**21.7**) |

Each cell is Lodestar / lifelines, and the ratio lifelines over Lodestar.

**How it reads.** Ahead on every row, on both clocks: lifelines runs single-threaded here, so its
elapsed and processor times agree. The small sizes measure lifelines' pandas overhead more than any
arithmetic. The restricted mean is the outlier because lifelines integrates the second moment by
adaptive quadrature over a step function, which is both the cost and the 1.5 % divergence the
reference page records; this sums the steps.
