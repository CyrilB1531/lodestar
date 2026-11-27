namespace Lodestar.Stats.TimeSeries;

/// <summary>The deterministic terms a unit-root or stationarity regression, or a vector autoregression, carries.</summary>
public enum TrendTerms
{
    /// <summary>No constant and no trend — the reference's <c>"n"</c>. ADF and the VAR only.</summary>
    None,

    /// <summary>A constant — <c>"c"</c>, the default of both tests and of the VAR.</summary>
    Constant,

    /// <summary>A constant and a linear trend — <c>"ct"</c>. ADF and KPSS only.</summary>
    ConstantAndTrend,

    /// <summary>A constant, a linear and a quadratic trend — <c>"ctt"</c>. ADF only.</summary>
    ConstantAndQuadraticTrend,
}
