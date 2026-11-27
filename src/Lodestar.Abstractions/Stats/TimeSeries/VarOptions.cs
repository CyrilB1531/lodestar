namespace Lodestar.Stats.TimeSeries;

/// <summary>What a vector autoregression should estimate.</summary>
/// <remarks>
/// <c>statsmodels</c>' <c>VAR(y).fit(p, trend="c")</c> by default: a constant in every equation.
/// <see cref="Trend"/> is the reference's <c>trend</c>, as <see cref="TrendTerms"/> names it for the stationarity tests.
/// A trend the fit does not estimate is refused by the fit rather than ignored.
/// </remarks>
public sealed record VarOptions
{
    /// <summary>
    /// The deterministic terms of every equation: <see cref="TrendTerms.Constant"/>, the default, or
    /// <see cref="TrendTerms.None"/>, the reference's <c>trend="n"</c>.
    /// </summary>
    public TrendTerms Trend { get; init; } = TrendTerms.Constant;
}
