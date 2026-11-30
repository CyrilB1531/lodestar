# IvSummary

An instrumental-variables fit's inference table and diagnostics, as `linearmodels` reports them.

<!-- docs-declaration -->

```csharp
public sealed class IvSummary
```

**Properties** — the per-coefficient lists run constant, exogenous, endogenous: `Coefficients`,
`StandardErrors`, `TStatistics`, `PValues`, `ConfidenceLower` and `ConfidenceUpper`.
[`CovarianceType`](ivcovariancetype.md), `Debiased`, `Bandwidth` (the kernel's, as given or as
chosen, else `null`) and `ConfidenceLevel` echo how they were computed. `HasConstant` says whether
the regressors hold a constant, which centres `RSquared`, `NaN` with `AdjustedRSquared` on a response that does not vary
under it ([#1779](https://github.com/CyrilB1531/lodestar/issues/1779)); `AdjustedRSquared` and
`ResidualDegreesOfFreedom` follow. `ModelTest` is the joint test that every coefficient but the
constant is zero, a [`WaldTest`](../common/waldtest.md); of one coefficient, its p-value is that coefficient's row in
`PValues`, bit for bit wherever its statistic is positive, a square past the doubles included, but on residuals exactly zero, where the test answers its own `+∞` and 0 or NaN and the row its 0 or NaN, a coefficient exactly zero reading NaN ([#1854](https://github.com/CyrilB1531/lodestar/issues/1854), [#1858](https://github.com/CyrilB1531/lodestar/issues/1858)). `Kappa` is the `k`-class parameter, `null` for GMM.
`FirstStage` holds one [`IvFirstStage`](ivfirststage.md) per endogenous regressor. A test whose
covariance block is singular, as with at most as many clusters as coefficients tested, or on an exact fit under a robust, kernel or clustered covariance, reports a `NaN`
statistic and p-value; under an overidentified LIML, whose `κ ≠ 1` leaves its scores a nonzero total, the cluster
count alone makes the model test singular only below the coefficients tested. The one singular block read otherwise is
the unadjusted one residuals exactly zero leave, below. On an exact fit, every residual exactly zero, a robust,
kernel or clustered covariance is zero: each standard error is 0, each interval the point estimate, and each t
statistic, p-value and the model test `NaN`; residuals of one rounding read the ordinary formulas
([#1784](https://github.com/CyrilB1531/lodestar/issues/1784)). The unadjusted covariance, `s²` times a fixed
matrix, is the homoskedastic one, as the non-robust OLS and the panel's unadjusted covariances are; where every
residual is exactly zero it is zero, and its model and first-stage tests are `+∞` with p-value 0, each t statistic a
coefficient over a zero error. Where they are not, a response that does not vary beside a constant column, the one
the model test leaves out, leaves that test `NaN` as it leaves the R², where it read the rounding; a constant the
columns only span leaves no column out, and the test of every coefficient reads its ratio
([#1790](https://github.com/CyrilB1531/lodestar/issues/1790)). A first stage is its own fit, and its instrument test is `NaN` only where that stage is exact under such a
covariance.
`Overidentification` is Sargan's test for 2SLS and LIML and Hansen's J for GMM, `null` when the
model is just identified.

**Example** — the whole-model half of the table.

```csharp
using Lodestar.Stats.Regression;
using Lodestar.Stats.Regression.Instrumental;

double[] response = [3.1, 4.0, 5.2, 4.4, 6.9, 7.1, 6.0, 8.8, 9.1, 8.2, 10.7, 11.3];
double[] exogenous = [0.2, -1.0, 0.5, 1.3, -0.4, 0.9, -1.2, 0.1, 1.7, -0.6, 0.8, -0.3];
double[] endogenous = [1.0, 1.4, 2.1, 1.8, 3.0, 3.3, 2.6, 3.9, 4.2, 3.7, 4.9, 5.4];
double[] instruments =
    [0.9, 0.1, 1.5, -0.3, 2.2, 0.4, 1.7, 0.8, 3.1, -0.2, 3.3, 0.6,
     2.4, 1.1, 3.8, -0.5, 4.1, 0.9, 3.5, 0.2, 4.6, -0.1, 5.2, 0.7];

var design = new IvDesign(response, exogenous, 1, endogenous, 1, instruments, 2);

IvSummary summary = InstrumentalVariables.TwoStageLeastSquares(
    design, new IvOptions { Debiased = true });

double fit = summary.RSquared;                   // => 0.9961817721…
double overall = summary.ModelTest!.Statistic;   // => 1414.83778…
int? denominator = summary.ModelTest.DenominatorDegreesOfFreedom;  // => 9
double exogenousP = summary.PValues[1];          // => 0.3990498032…
```

**Remarks** — **p-values are the precise tail.** The reference computes `2 − 2·cdf`, which returns
zero below `1e-16`; this returns the tail itself, and the two agree to `1e-15` absolute. Under
`Debiased` the model test is an F and the coefficients read Student's t with
`ResidualDegreesOfFreedom`; otherwise a χ² and the normal; either tail read off each coefficient over the root of
its variance held past a double, the root not rounded first ([#1854](https://github.com/CyrilB1531/lodestar/issues/1854), [#1858](https://github.com/CyrilB1531/lodestar/issues/1858)). Each first stage's test of one instrument
reads Student's tail under the unadjusted covariance and the normal under the others, whatever `Debiased` says.

The per-coefficient lists are the fit's own arrays, taken and exposed as they are, not copied: a
caller casting one back to its array and writing to it changes this summary, and every holder of
the same array ([#1305](https://github.com/CyrilB1531/lodestar/issues/1305)).

**Applies to** — net10.0, netstandard2.0.

**See also** — [`InstrumentalVariables`](../iv/instrumentalvariables.md), [`IvFirstStage`](ivfirststage.md).
