using Xunit;

namespace Lodestar.Stats.TimeSeries.Tests;

/// <summary>
/// Every statistic here is invariant to the series' scale, and a power of two scales each value exactly, so each reads
/// the same doubles at every scale: KPSS, the autocorrelations and Ljung-Box read NaN at 2^600 and 2^-1000 (#1779), and
/// the VAR refused a constant beside lags from 2^52 (#1791).
/// </summary>
public sealed class ScaleInvarianceTests
{
    public static TheoryData<int> Exponents => new() { -1000, -600, -129, -128, -1, 1, 127, 128, 600, 1015, 1024 };

    // A 120-point AR(1) at 0.5, its largest magnitude below one.
    private static readonly double[] Series = Autoregressive(120);

    private static double[] Scaled(int exponent) => [.. Series.Select(value => Math.ScaleB(value, exponent))];

    [Theory]
    [MemberData(nameof(Exponents))]
    public void Kpss_reads_the_same_statistic_at_every_scale(int exponent)
    {
        foreach (TrendTerms trend in new[] { TrendTerms.Constant, TrendTerms.ConstantAndTrend })
        {
            var options = new KpssOptions { Regression = trend };
            KpssResult expected = Stationarity.Kpss(Series, options);
            KpssResult actual = Stationarity.Kpss(Scaled(exponent), options);

            Assert.Equal(expected.Statistic, actual.Statistic);
            Assert.Equal(expected.LagCount, actual.LagCount);
        }
    }

    [Theory]
    [MemberData(nameof(Exponents))]
    public void The_autocorrelations_read_the_same_values_at_every_scale(int exponent)
    {
        double[] series = Scaled(exponent);

        Assert.Equal(SerialCorrelation.Autocorrelation(Series, 5).Values, SerialCorrelation.Autocorrelation(series, 5).Values);
        Assert.Equal(
            SerialCorrelation.PartialAutocorrelation(Series, 5).Values, SerialCorrelation.PartialAutocorrelation(series, 5).Values);
        Assert.Equal(SerialCorrelation.LjungBox(Series, 5).Statistics, SerialCorrelation.LjungBox(series, 5).Statistics);
    }

    /// <summary>The regression reads each value scaled as it builds its design, the copy saved, so no bit moves (#1779).</summary>
    [Theory]
    [MemberData(nameof(Exponents))]
    public void Adf_reads_the_same_statistic_at_every_scale(int exponent)
    {
        foreach (LagSelection selection in new[] { LagSelection.Akaike, LagSelection.TStatistic })
        {
            var options = new DickeyFullerOptions { Regression = TrendTerms.ConstantAndTrend, LagSelection = selection };
            DickeyFullerResult expected = Stationarity.AugmentedDickeyFuller(Series, options);
            DickeyFullerResult actual = Stationarity.AugmentedDickeyFuller(Scaled(exponent), options);

            Assert.Equal(expected.Statistic, actual.Statistic);
            Assert.Equal(expected.UsedLag, actual.UsedLag);
        }
    }

    public static TheoryData<int> VarExponents => new() { -1000, -600, -129, -60, -1, 1, 52, 60, 128, 600, 1015 };

    /// <summary>
    /// The design is read at unit scale, so a lag's estimate, error, z and p keep their bits, the constant's scale
    /// with the series and the criteria shift by <c>2K·ln 2</c> per power, where from 2^52 the constant's column was
    /// called collinear with the lags (#1791).
    /// </summary>
    [Theory]
    [MemberData(nameof(VarExponents))]
    public void Var_reads_the_same_fit_at_every_scale(int exponent)
    {
        // The AR(1) beside itself reversed: two variables neither of whose lags spans the other's.
        double[] system = [.. Series.Zip(Series.Reverse(), (a, b) => new[] { a, b }).SelectMany(pair => pair)];
        double[] scaled = [.. system.Select(value => value * Math.Pow(2.0, exponent))];
        foreach (TrendTerms trend in new[] { TrendTerms.Constant, TrendTerms.None })
        {
            var options = new VarOptions { Trend = trend };
            VarSummary expected = VectorAutoregression.Fit(system, 2, 2, options);
            VarSummary actual = VectorAutoregression.Fit(scaled, 2, 2, options);
            int lags = trend == TrendTerms.Constant ? 1 : 0;
            for (int equation = 0; equation < 2; equation++)
            {
                Assert.Equal(expected.Coefficients[equation].Skip(lags), actual.Coefficients[equation].Skip(lags));
                Assert.Equal(expected.StandardErrors[equation].Skip(lags), actual.StandardErrors[equation].Skip(lags));
                Assert.Equal(expected.TStatistics[equation], actual.TStatistics[equation]);
                Assert.Equal(expected.PValues[equation], actual.PValues[equation]);
                if (lags == 1)
                {
                    Assert.Equal(expected.Coefficients[equation][0] * Math.Pow(2.0, exponent), actual.Coefficients[equation][0]);
                    Assert.Equal(expected.StandardErrors[equation][0] * Math.Pow(2.0, exponent), actual.StandardErrors[equation][0]);
                }
            }

            double shift = 2.0 * 2 * exponent * Math.Log(2.0);
            Assert.Equal(expected.Akaike + shift, actual.Akaike, 1e-12 * Math.Max(1.0, Math.Abs(shift)));
            Assert.Equal(expected.LogLikelihood - (0.5 * actual.ObservationsUsed * shift), actual.LogLikelihood, 1e-9 * Math.Max(1.0, Math.Abs(actual.LogLikelihood)));
        }
    }

    /// <summary>
    /// Each variable is read at its own unit scale, so one at 2^50 beside one at 1 is fitted, every z and p as at one
    /// scale, and every other output is the one-scale value times its power of two, rounded once: equation i's lag of
    /// variable j by 2^(eᵢ − eⱼ), its constant by 2^eᵢ, covariance (i, j) by 2^(eᵢ + eⱼ), where a product of two
    /// factors overflowed at 2^600 beside 2^-600 (#1791).
    /// </summary>
    [Theory]
    [InlineData(50, 0)]
    [InlineData(0, -50)]
    [InlineData(600, -600)]
    [InlineData(-1000, 1000)]
    [InlineData(1000, -1000)]
    [InlineData(-1000, -1000)]
    [InlineData(1015, 1015)]
    [InlineData(1024, 0)]
    public void Var_reads_each_variable_at_its_own_scale(int first, int second)
    {
        int[] exponents = [first, second];
        double[] system = [.. Series.Zip(Series.Reverse(), (a, b) => new[] { a, b }).SelectMany(pair => pair)];
        double[] scaled = [.. system.Select((value, at) => Math.ScaleB(value, exponents[at % 2]))];
        // At 2^1024 the first variable reaches 2^1023, whose factor stops at 2^-1022 rather than round into the subnormals.
        Assert.True(first < 1024 || scaled.Where((_, at) => at % 2 == 0).Max(Math.Abs) >= Math.ScaleB(1.0, 1023));
        VarSummary expected = VectorAutoregression.Fit(system, 2, 2);
        VarSummary actual = VectorAutoregression.Fit(scaled, 2, 2);
        for (int equation = 0; equation < 2; equation++)
        {
            Assert.Equal(expected.TStatistics[equation], actual.TStatistics[equation]);
            Assert.Equal(expected.PValues[equation], actual.PValues[equation]);
            Assert.Equal(Math.ScaleB(expected.Coefficients[equation][0], exponents[equation]), actual.Coefficients[equation][0]);
            Assert.Equal(Math.ScaleB(expected.StandardErrors[equation][0], exponents[equation]), actual.StandardErrors[equation][0]);
            for (int column = 1; column < 5; column++)
            {
                int shift = exponents[equation] - exponents[(column - 1) % 2];
                Assert.Equal(Math.ScaleB(expected.Coefficients[equation][column], shift), actual.Coefficients[equation][column]);
                Assert.Equal(Math.ScaleB(expected.StandardErrors[equation][column], shift), actual.StandardErrors[equation][column]);
            }
        }

        for (int i = 0; i < 4; i++)
        {
            int shift = exponents[i / 2] + exponents[i % 2];
            Assert.Equal(Math.ScaleB(expected.ResidualCovariance[i], shift), actual.ResidualCovariance[i]);
            Assert.Equal(
                Math.ScaleB(expected.ResidualCovarianceMaximumLikelihood[i], shift), actual.ResidualCovarianceMaximumLikelihood[i]);
        }

        Assert.Equal(actual.ResidualCovariance[1], actual.ResidualCovariance[2]);
        Assert.Equal(Math.ScaleB(expected.FinalPredictionError, 2 * (first + second)), actual.FinalPredictionError);
        double logShift = 2.0 * (first + second) * Math.Log(2.0);
        Assert.Equal(expected.Akaike + logShift, actual.Akaike, 1e-12 * Math.Max(1.0, Math.Abs(logShift)));
    }

    /// <summary>A variable whose values are all subnormal reaches unit scale too, past the 2^1023 a double factor holds.</summary>
    [Fact]
    public void Var_reads_a_subnormal_variable_at_unit_scale()
    {
        double[] system = [.. Series.Zip(Series.Reverse(), (a, b) => new[] { Math.ScaleB(a, -1060), b }).SelectMany(pair => pair)];
        double[] lifted = [.. system.Select((value, at) => at % 2 == 0 ? Math.ScaleB(value, 1060) : value)];

        VarSummary expected = VectorAutoregression.Fit(lifted, 2, 2);
        VarSummary actual = VectorAutoregression.Fit(system, 2, 2);

        Assert.Equal(expected.TStatistics, actual.TStatistics);
        Assert.Equal(expected.PValues, actual.PValues);
    }

    /// <summary>
    /// Forty variables at a level of 1,000 with innovations of 0.035: at unit scale the pivots' product underflowed, and
    /// the criteria read ±∞, where the series' own determinant, near 2^-572, is normal (#1791).
    /// </summary>
    [Fact]
    public void Var_criteria_survive_a_unit_determinant_below_the_doubles()
    {
        // CA5394: a seeded Random draws reproducible test data; no security use.
#pragma warning disable CA5394
        var random = new Random(31);
        double[] series = [.. Enumerable.Range(0, 120 * 40).Select(_ => 1000.0 + (0.035 * random.NextDouble()))];
#pragma warning restore CA5394
        double[] raised = [.. series.Select(value => Math.ScaleB(value, 10))];

        VarSummary fit = VectorAutoregression.Fit(series, 40, 1);
        VarSummary reference = VectorAutoregression.Fit(raised, 40, 1);

        double shift = 2.0 * 40 * 10 * Math.Log(2.0);
        Assert.True(double.IsFinite(fit.Akaike) && double.IsFinite(fit.LogLikelihood), $"{fit.Akaike}, {fit.LogLikelihood}");
        Assert.Equal(Math.ScaleB(reference.FinalPredictionError, -2 * 40 * 10), fit.FinalPredictionError);
        Assert.Equal(reference.Akaike - shift, fit.Akaike, 1e-12 * Math.Abs(fit.Akaike));

        // One variable at 2^-230 sends the determinant into the subnormals while the error, 2^41 times it, keeps its
        // digits; its pivots, chosen at the series' scale, come in another order, which moves the last few bits.
        double[] lowered = [.. series.Select((value, at) => at % 40 == 0 ? Math.ScaleB(value, -230) : value)];
        VarSummary low = VectorAutoregression.Fit(lowered, 40, 1);
        double expectedLow = Math.ScaleB(fit.FinalPredictionError, -460);
        Assert.Equal(expectedLow, low.FinalPredictionError, 1e-12 * expectedLow);
        Assert.True(low.FinalPredictionError >= 2.2250738585072014e-308, $"{low.FinalPredictionError}");
    }

    /// <summary>
    /// 660 variables at lag 1 on 1,323 observations raise (T + m)/(T − m) = 3 to the 660th, past the doubles, while the
    /// final prediction error, the residual determinant times it, is a double: read apart, it is finite (#1791).
    /// </summary>
    [Fact]
    public void Var_final_prediction_error_survives_a_factor_past_the_doubles()
    {
        const int variables = 660;
        // CA5394: a seeded Random draws reproducible test data; no security use.
#pragma warning disable CA5394
        var random = new Random(37);
        double[] series = [.. Enumerable.Range(0, 1323 * variables).Select(_ => 3.0 * (random.NextDouble() - 0.5))];
#pragma warning restore CA5394

        VarSummary fit = VectorAutoregression.Fit(series, variables, 1);

        double ratio = (fit.ObservationsUsed + fit.ModelDegreesOfFreedom) / (double)fit.ResidualDegreesOfFreedom;
        double logDeterminant = fit.Akaike - (2.0 * fit.ModelDegreesOfFreedom * variables / fit.ObservationsUsed);
        double expected = Math.Exp(logDeterminant + (variables * Math.Log(ratio)));
        Assert.True(double.IsInfinity(Math.Pow(ratio, variables)), $"{ratio}");
        Assert.True(expected >= 2.2250738585072014e-308 && double.IsFinite(expected), $"{expected}");
        Assert.Equal(expected, fit.FinalPredictionError, 1e-9 * expected);
    }

    private static double[] Autoregressive(int n)
    {
        // CA5394: a seeded Random draws reproducible test data; no security use.
#pragma warning disable CA5394
        var random = new Random(4);
        var series = new double[n];
        double level = 0.0;
        for (int i = 0; i < n; i++)
        {
            level = (0.5 * level) + random.NextDouble() - 0.5;
            series[i] = level;
        }
#pragma warning restore CA5394

        return series;
    }
}
