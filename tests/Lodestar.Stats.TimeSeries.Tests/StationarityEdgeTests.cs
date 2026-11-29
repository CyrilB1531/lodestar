using Xunit;

namespace Lodestar.Stats.TimeSeries.Tests;

/// <summary>Every refusal the spec's table lists, by parameter name and a fragment of the message.</summary>
public sealed class StationarityEdgeTests
{
    private static readonly double[] Walk =
        [0.0, 1.2, 0.7, 2.1, 3.0, 2.4, 3.9, 5.1, 4.6, 6.0, 7.3, 6.8, 8.2, 9.5, 9.1, 10.4, 11.8, 11.2, 12.7, 14.0];

    [Fact]
    public void Adf_refuses_a_non_finite_value()
    {
        double[] series = (double[])Walk.Clone();
        series[3] = double.NaN;

        ArgumentException error = Assert.Throws<ArgumentException>(() => Stationarity.AugmentedDickeyFuller(series));
        Assert.Equal("series", error.ParamName);
        Assert.Contains("row 3", error.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// The statistic is invariant to the series' scale, and is read at unit scale: at 1e16 and 1e-20 main called the lagged
    /// design rank-deficient, and neighbours at ±1e308 overflowed their difference (#1225).
    /// </summary>
    [Theory]
    [InlineData(1e16)]
    [InlineData(1e-20)]
    [InlineData(1e307)]
    public void Adf_reads_a_series_at_any_scale(double scale)
    {
        double[] walk = RandomWalk();
        DickeyFullerResult unit = Stationarity.AugmentedDickeyFuller(walk);

        DickeyFullerResult scaled = Stationarity.AugmentedDickeyFuller([.. walk.Select(v => v * scale)]);

        Assert.Equal(unit.UsedLag, scaled.UsedLag);
        Assert.Equal(unit.Statistic, scaled.Statistic, Math.Abs(unit.Statistic) * 1e-12);
    }

    [Fact]
    public void Adf_reads_a_power_of_two_scaling_exactly()
    {
        double[] walk = RandomWalk();
        DickeyFullerResult unit = Stationarity.AugmentedDickeyFuller(walk);

        DickeyFullerResult scaled = Stationarity.AugmentedDickeyFuller([.. walk.Select(v => v * Math.Pow(2, 900))]);

        Assert.Equal(unit.UsedLag, scaled.UsedLag);
        Assert.Equal(unit.Statistic, scaled.Statistic);
    }

    /// <summary>
    /// The lag search compares its candidates at unit scale, so at scales where the caller's residual sums overflow or
    /// underflow it still picks the lag it picks at scale one (Review A pass 6 on #1225).
    /// </summary>
    [Theory]
    [InlineData(1e154)]
    [InlineData(1e160)]
    [InlineData(1e-162)]
    [InlineData(1e-200)]
    public void Adf_searches_the_lag_alike_at_any_scale(double scale)
    {
        double[] walk = AutoregressiveWalk();
        DickeyFullerResult unit = Stationarity.AugmentedDickeyFuller(walk);

        DickeyFullerResult scaled = Stationarity.AugmentedDickeyFuller([.. walk.Select(v => v * scale)]);

        Assert.True(unit.UsedLag > 0, $"{unit.UsedLag}");
        Assert.Equal(unit.UsedLag, scaled.UsedLag);
        Assert.Equal(unit.Statistic, scaled.Statistic, Math.Abs(unit.Statistic) * 1e-12);
        Assert.True(double.IsFinite(scaled.InformationCriterion), $"{scaled.InformationCriterion}");
    }

    /// <summary>Two hundred steps of a walk whose increments follow an AR(1), seeded, so the search keeps lags.</summary>
    private static double[] AutoregressiveWalk()
    {
        // SonarLint S2245, CA5394: a seeded Random builds a reproducible series; no security use.
#pragma warning disable S2245, CA5394
        var random = new Random(5);
        var walk = new double[200];
        double level = 0.0;
        double step = 0.0;
        for (int i = 0; i < walk.Length; i++)
        {
            step = (0.6 * step) + random.NextDouble() - 0.5;
            level += step;
            walk[i] = level;
        }
#pragma warning restore S2245, CA5394

        return walk;
    }

    /// <summary>Sixty steps of a random walk, seeded.</summary>
    private static double[] RandomWalk()
    {
        // SonarLint S2245, CA5394: a seeded Random builds a reproducible series; no security use.
#pragma warning disable S2245, CA5394
        var random = new Random(3);
        var walk = new double[60];
        double level = 0.0;
        for (int i = 0; i < walk.Length; i++)
        {
            level += random.NextDouble() - 0.5;
            walk[i] = level;
        }
#pragma warning restore S2245, CA5394

        return walk;
    }

    [Fact]
    public void Adf_refuses_a_constant_series()
    {
        ArgumentException error = Assert.Throws<ArgumentException>(
            () => Stationarity.AugmentedDickeyFuller([2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0]));
        Assert.Equal("series", error.ParamName);
        Assert.Contains("constant", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Adf_refuses_a_maximum_lag_above_what_the_series_supports()
    {
        // 20 points under a constant: 20/2 − 1 − 1 = 8.
        ArgumentException error = Assert.Throws<ArgumentException>(
            () => Stationarity.AugmentedDickeyFuller(Walk, new DickeyFullerOptions { MaxLag = 9 }));
        Assert.Equal("options", error.ParamName);
        Assert.Contains("8", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Adf_refuses_a_series_too_short_for_its_trend_terms()
    {
        ArgumentException error = Assert.Throws<ArgumentException>(
            () => Stationarity.AugmentedDickeyFuller(
                [1.0, 3.0, 2.0, 5.0, 4.0, 7.0],
                new DickeyFullerOptions { Regression = TrendTerms.ConstantAndQuadraticTrend }));
        Assert.Equal("series", error.ParamName);
        Assert.Contains("too short", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Kpss_refuses_a_straight_line_its_trend_fits_exactly()
    {
        // The statistic was 0/0 and the window a NaN cast to int; a level null still tests the line (#874).
        double[] line = [.. Enumerable.Range(1, 30).Select(i => (double)i)];

        ArgumentException refusal = Assert.Throws<ArgumentException>(
            () => Stationarity.Kpss(line, new KpssOptions { Regression = TrendTerms.ConstantAndTrend }));
        KpssResult level = Stationarity.Kpss(line, new KpssOptions { Regression = TrendTerms.Constant });

        Assert.Equal("series", refusal.ParamName);
        Assert.Contains("straight line", refusal.Message, StringComparison.Ordinal);
        Assert.Equal(0.8577681058127098, level.Statistic, 1e-12);
    }

    [Theory]
    [InlineData(TrendTerms.ConstantAndTrend, LagSelection.Fixed, 1)]
    [InlineData(TrendTerms.ConstantAndTrend, LagSelection.TStatistic, 1)]
    [InlineData(TrendTerms.Constant, LagSelection.Fixed, 1)]
    [InlineData(TrendTerms.Constant, LagSelection.Fixed, 0)]
    [InlineData(TrendTerms.None, LagSelection.Fixed, 0)]
    public void Augmented_dickey_fuller_refuses_a_straight_line_naming_the_series(
        TrendTerms regression, LagSelection selection, int maxLag)
    {
        // Above lag zero the lagged differences repeat the intercept and the estimate refuses the design (#979).
        // At lag zero the design is full rank and the fit exact, and the statistic was 0.1474698045709202 (#1080).
        double[] line = [.. Enumerable.Range(0, 40).Select(i => 0.3 + (0.1 * i))];

        ArgumentException refusal = Assert.Throws<ArgumentException>(
            () => Stationarity.AugmentedDickeyFuller(
                line,
                new DickeyFullerOptions { Regression = regression, LagSelection = selection, MaxLag = maxLag }));

        Assert.Equal("series", refusal.ParamName);
        Assert.Contains("straight line", refusal.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(0.3, 0.1, 30)]
    [InlineData(0.7, 1.3, 50)]
    [InlineData(0.0, 1.0 / 3.0, 40)]
    public void Kpss_refuses_a_line_whose_fit_leaves_only_rounding(double intercept, double slope, int count)
    {
        // Exact zeros are what 1, 2, ..., 30 happens to leave. These three left 1e-15 and were answered
        // with 0.6443, 3.4590 and 0.5470, none of them statsmodels' value for the same line (#976).
        double[] line = [.. Enumerable.Range(0, count).Select(i => intercept + (slope * i))];

        ArgumentException refusal = Assert.Throws<ArgumentException>(
            () => Stationarity.Kpss(line, new KpssOptions { Regression = TrendTerms.ConstantAndTrend }));

        Assert.Equal("series", refusal.ParamName);
        Assert.Contains("straight line", refusal.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Kpss_tests_a_series_that_merely_lies_close_to_a_line()
    {
        // A millionth off the line in one place: ill-fitted, not exactly fitted.
        double[] series = [.. Enumerable.Range(0, 40).Select(i => 0.3 + (0.1 * i))];
        series[7] += 1e-6;

        KpssResult result = Stationarity.Kpss(series, new KpssOptions { Regression = TrendTerms.ConstantAndTrend });

        Assert.True(double.IsFinite(result.Statistic));
    }

    [Fact]
    public void Kpss_tests_a_long_series_whose_noise_is_thousands_of_ulps()
    {
        // A departure of 1e-10 from 1.0 is 4.5e5 ulps, and its residual root-mean-square 7.07e-11. A bar
        // that grew with the series made it 2.22e-10 at a million points, and called the wobble a line (#1080).
        double[] series = new double[1_000_000];
        for (int i = 0; i < series.Length; i++)
        {
            series[i] = 1.0 + (Math.Sin(i * 0.7) * 1e-10);
        }

        KpssResult result = Stationarity.Kpss(series, new KpssOptions { Regression = TrendTerms.ConstantAndTrend });

        Assert.True(double.IsFinite(result.Statistic));
    }

    [Fact]
    public void Kpss_tests_a_line_whose_points_miss_it_by_thousands_of_ulps()
    {
        // A departure of 1e-7 from values reaching 26,000 is 4.3e5 ulps of the largest, and its residual
        // root-mean-square 7.07e-8, against n·ε of the largest at 2.89e-7 (#1080).
        double[] series = new double[50_000];
        for (int i = 0; i < series.Length; i++)
        {
            series[i] = 1000.0 + (0.5 * i) + (Math.Sin(i * 0.9) * 1e-7);
        }

        KpssResult result = Stationarity.Kpss(series, new KpssOptions { Regression = TrendTerms.ConstantAndTrend });

        Assert.True(double.IsFinite(result.Statistic));
    }

    [Fact]
    public void Kpss_does_not_call_an_overflowing_fit_a_straight_line()
    {
        // The line fit's mean overflowed and every residual was NaN, which a `>` test sent to the refusal branch
        // (#1080); read at unit scale, the series is answered as its halves 1 and 2 are (#1779).
        double[] series = [.. Enumerable.Range(0, 30).Select(i => i % 2 == 0 ? 1e307 : 2e307)];
        double[] unit = [.. series.Select(value => value * Math.Pow(2.0, -1020))];

        KpssResult result = Stationarity.Kpss(series, new KpssOptions { Regression = TrendTerms.ConstantAndTrend });
        KpssResult expected = Stationarity.Kpss(unit, new KpssOptions { Regression = TrendTerms.ConstantAndTrend });

        Assert.True(double.IsFinite(result.Statistic), $"{result.Statistic}");
        Assert.Equal(expected.Statistic, result.Statistic);
        Assert.Equal(expected.LagCount, result.LagCount);
    }

    /// <summary>
    /// Residuals 1, -1, 0, 0 hold s0 at exactly 2/4 - 1/2 = 0 and s1 at -1/2, so Hobijn's window is +∞; it is refused
    /// naming series, as statsmodels 0.15.0's int(inf) raises OverflowError, where it cast or capped (#1792).
    /// </summary>
    [Fact]
    public void Kpss_refuses_an_infinite_automatic_window()
    {
        ArgumentOutOfRangeException error =
            Assert.Throws<ArgumentOutOfRangeException>(() => Stationarity.Kpss([1.0, -1.0, 0.0, 0.0]));

        Assert.Equal("series", error.ParamName);
        Assert.Contains("Infinity", error.Message, StringComparison.Ordinal);
    }

    /// <summary>A fixed window reads the same series: only the automatic rule is undefined there (#1792).</summary>
    [Fact]
    public void Kpss_answers_that_series_at_a_fixed_window() =>
        Assert.True(double.IsFinite(
            Stationarity.Kpss([1.0, -1.0, 0.0, 0.0], new KpssOptions { LagRule = KpssLagRule.Fixed, LagCount = 3 }).Statistic));

    /// <summary>
    /// Residuals 1, -1, 0, 2^-25 hold s0 at exactly 2^-52 and s1 at -1/2, so Hobijn's window is near 3e10, finite but
    /// past int: capped at n - 1 before the cast, as statsmodels' min(int(window), n - 1), where .NET Framework's cast
    /// read int.MinValue (#1792).
    /// </summary>
    [Fact]
    public void Kpss_caps_a_window_past_int_at_n_minus_one()
    {
        double[] residuals = [1.0, -1.0, 0.0, Math.ScaleB(1.0, -25)];

        Assert.Equal(3, Stationarity.HobijnLag(residuals, "series"));
    }

    /// <summary>Zero residuals leave s0 and s1 both zero and the window 0/0, which is refused (#1792).</summary>
    [Fact]
    public void A_nan_window_is_refused() =>
        Assert.Contains("NaN", Assert.Throws<ArgumentOutOfRangeException>(
            () => Stationarity.HobijnLag(new double[6], "series")).Message, StringComparison.Ordinal);

    [Fact]
    public void Kpss_refuses_a_constant_series()
    {
        ArgumentException error = Assert.Throws<ArgumentException>(() => Stationarity.Kpss([4.0, 4.0, 4.0, 4.0, 4.0]));
        Assert.Equal("series", error.ParamName);
    }

    [Fact]
    public void Kpss_refuses_a_fixed_window_at_the_series_length()
    {
        ArgumentException error = Assert.Throws<ArgumentException>(
            () => Stationarity.Kpss(Walk, new KpssOptions { LagRule = KpssLagRule.Fixed, LagCount = Walk.Length }));
        Assert.Equal("options", error.ParamName);
        Assert.Contains("20", error.Message, StringComparison.Ordinal);
    }

    // SonarLint S2245, CA5394: a seeded Random builds a reproducible walk; no security use.
#pragma warning disable S2245, CA5394
    [Fact]
    public void Kpss_on_a_walk_rejects_what_adf_cannot()
    {
        double[] walk = new double[200];
        var random = new Random(671);
        for (int i = 1; i < walk.Length; i++)
        {
            walk[i] = walk[i - 1] + (random.NextDouble() - 0.5);
        }

        Assert.True(Stationarity.AugmentedDickeyFuller(walk).PValue > 0.05);
        Assert.True(Stationarity.Kpss(walk).PValue < 0.05);
    }
#pragma warning restore S2245, CA5394

    [Fact]
    public void A_short_series_without_trend_terms_is_refused_by_name()
    {
        // The widest default candidate fitted 10 parameters to 10 rows and failed naming "design" (#907).
        double[] series = [.. Enumerable.Range(0, 20).Select(i => Math.Sin(i) + (i * 0.1))];

        ArgumentException byDefault = Assert.Throws<ArgumentException>(
            () => Stationarity.AugmentedDickeyFuller(series, new DickeyFullerOptions { Regression = TrendTerms.None }));
        ArgumentException byMaxLag = Assert.Throws<ArgumentException>(
            () => Stationarity.AugmentedDickeyFuller(series, new DickeyFullerOptions { Regression = TrendTerms.None, MaxLag = 9 }));

        Assert.Equal("series", byDefault.ParamName);
        Assert.Equal("options", byMaxLag.ParamName);
    }

    [Fact]
    public void Undeclared_option_values_are_refused_where_they_are_set()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DickeyFullerOptions { Regression = (TrendTerms)42 });
        Assert.Throws<ArgumentOutOfRangeException>(() => new DickeyFullerOptions { LagSelection = (LagSelection)42 });
        Assert.Throws<ArgumentOutOfRangeException>(() => new SeasonalDecompositionOptions { Model = (SeasonalModel)42 });

        // Kpss used to accept it here and refuse it at the call, naming `options` (#984).
        ArgumentOutOfRangeException lagRule = Assert.Throws<ArgumentOutOfRangeException>(
            () => new KpssOptions { LagRule = (KpssLagRule)42 });
        Assert.Equal("value", lagRule.ParamName);
    }

    [Theory]
    [InlineData(LagSelection.Akaike)]
    [InlineData(LagSelection.Schwarz)]
    [InlineData(LagSelection.TStatistic)]
    public void The_lag_search_refuses_a_candidate_design_with_no_unique_solution(LagSelection selection)
    {
        // A line bent at its first point: not a line, but every difference the search reads is 1, so each lagged
        // difference repeats the intercept. The search answered a statistic of exactly 0 at lag 1 (#977).
        double[] bent = [.. Enumerable.Range(1, 50).Select(i => (double)i)];
        bent[0] = -5.0;

        ArgumentException refusal = Assert.Throws<ArgumentException>(
            () => Stationarity.AugmentedDickeyFuller(bent, new DickeyFullerOptions { LagSelection = selection }));

        Assert.Equal("series", refusal.ParamName);
        Assert.Contains("no unique least-squares solution", refusal.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_maximum_lag_above_the_ceiling_says_so_rather_than_blaming_the_degrees_of_freedom()
    {
        // 101 points under a trend: the ceiling is 101/2 − 2 − 1 = 47, and lag 48 still leaves one degree of
        // freedom, which the single message used to deny (#984).
        double[] series = [.. Enumerable.Range(0, 101).Select(i => Math.Sin(i * 1.3) + (0.01 * i))];

        ArgumentException refusal = Assert.Throws<ArgumentException>(
            () => Stationarity.AugmentedDickeyFuller(
                series, new DickeyFullerOptions { Regression = TrendTerms.ConstantAndTrend, MaxLag = 48 }));

        Assert.Equal("options", refusal.ParamName);
        Assert.Contains("n/2 − terms − 1 = 47", refusal.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("degree of freedom", refusal.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_series_too_short_for_any_lag_does_not_offer_a_negative_one()
    {
        // The single message printed "at most -2 does" here (#984).
        ArgumentException refusal = Assert.Throws<ArgumentException>(
            () => Stationarity.AugmentedDickeyFuller(
                [1.0, 4.0, 2.0, 8.0, 3.0],
                new DickeyFullerOptions { Regression = TrendTerms.ConstantAndQuadraticTrend, MaxLag = 3 }));

        Assert.Equal("options", refusal.ParamName);
        Assert.Contains("at any lag", refusal.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("-", refusal.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_lagged_design_past_one_array_is_refused_before_it_is_allocated()
    {
        // 100,000 points at MaxLag 49,990: about 50,000 rows of 50,000 columns, which wrapped or failed to allocate (#1614).
        double[] series = Enumerable.Range(0, 100_000).Select(i => Math.Sin(i * 0.37) + (i * 1e-3)).ToArray();

        ArgumentException error = Assert.Throws<ArgumentException>(
            () => Stationarity.AugmentedDickeyFuller(series, new DickeyFullerOptions { MaxLag = 49_990 }));
        Assert.Equal("series", error.ParamName);
        Assert.Contains("more than one array holds", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(LagSelection.Akaike)]
    [InlineData(LagSelection.Fixed)]
    public void The_constant_column_counts_toward_the_lagged_design_bound(LagSelection selection)
    {
        // 46,684 rows of 46,000 lagged columns fit one array; the constant makes 46,001, which wrapped (#1614).
        double[] series = Enumerable.Range(0, 92_684).Select(i => Math.Sin(i * 0.37) + (i * 1e-3)).ToArray();

        ArgumentException error = Assert.Throws<ArgumentException>(
            () => Stationarity.AugmentedDickeyFuller(
                series, new DickeyFullerOptions { MaxLag = 45_999, LagSelection = selection }));
        Assert.Equal("series", error.ParamName);
        Assert.Contains("more than one array holds", error.Message, StringComparison.Ordinal);
    }
}
