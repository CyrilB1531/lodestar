# Vector autoregression — `Lodestar.Stats.TimeSeries`

One entry point, [`VectorAutoregression.Fit`](var/vectorautoregression-fit.md), which estimates a VAR(p): several series
that move together, each explained by every series' own past, with the table `statsmodels`' `VAR(y).fit(p)` prints —
the coefficients per equation with their standard errors, t statistics and p-values, the residual covariances, the
log-likelihood, and the four information criteria.

**Why this model and not the others.**
[Decision 0004](../../decisions/0004-what-is-written-here-and-what-is-delegated.md) records
the reading of ARIMA, SARIMAX, VAR and state space. The likelihood-fitted three do not reproduce their own answer at the tolerance
every corpus here is held to; the VAR is least squares on the stacked lags, which `numpy.linalg.lstsq` matches at a
relative gap of `0.0`, so it could be written, and is
([decision 0011](../../decisions/0011-vector-autoregression-instrumental-variables-and-panel-regression-are-written-here.md)
amends `0004`'s row to say so). Forecasting stays delegated to `Microsoft.ML.TimeSeries` ([decision 0004](../../decisions/0004-what-is-written-here-and-what-is-delegated.md)).

## Types

| Type | What it is |
| --- | --- |
| [`VectorAutoregression`](var/vectorautoregression.md) | Fits the model and builds the table. |
| [`VarSummary`](var/varsummary.md) | The coefficients per equation, their inference, and the whole-model numbers. |
| [`VarOptions`](var/varoptions.md) | The deterministic terms each equation carries. |

## See also

- [Stationarity tests](stationarity-tests.md) — what to run before fitting one.
- [Serial correlation](correlation.md) — the diagnostics that lead to a lag order.
- [statsmodels → .NET](../../migration/statsmodels.md), [Python → C# equivalence](../../equivalence.md).
