using Lodestar.Stats.TimeSeries;
using Xunit;

namespace Lodestar.Stats.TimeSeries.Tests;

public sealed class SerialCorrelationEdgeTests
{
    private static readonly double[] Series =
        [1.0, 3.0, 2.0, 5.0, 4.0, 7.0, 6.0, 9.0, 8.0, 11.0];

    [Fact]
    public void Lag_zero_is_exactly_one_and_its_interval_is_a_point()
    {
        AutocorrelationResult result = SerialCorrelation.Autocorrelation(Series, lagCount: 4);

        Assert.Equal(1.0, result.Values[0]);
        Assert.Equal(1.0, result.ConfidenceLower[0]);
        Assert.Equal(1.0, result.ConfidenceUpper[0]);
        Assert.Equal(5, result.Values.Count);
    }

    [Fact]
    public void A_series_shorter_than_two_points_is_refused()
    {
        ArgumentException refusal = Assert.Throws<ArgumentException>(
            () => SerialCorrelation.Autocorrelation([1.0], lagCount: 1));

        Assert.Equal("series", refusal.ParamName);
        Assert.Contains("two points", refusal.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_constant_series_is_refused_rather_than_divided_by_zero()
    {
        ArgumentException refusal = Assert.Throws<ArgumentException>(
            () => SerialCorrelation.Autocorrelation([2.0, 2.0, 2.0, 2.0], lagCount: 2));

        Assert.Equal("series", refusal.ParamName);
        Assert.Contains("every value is", refusal.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void A_non_finite_value_is_refused(double value)
    {
        ArgumentException refusal = Assert.Throws<ArgumentException>(
            () => SerialCorrelation.Autocorrelation([1.0, 2.0, value, 4.0], lagCount: 2));

        Assert.Equal("series", refusal.ParamName);
        Assert.Contains("row 2", refusal.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void A_lag_count_below_one_is_refused(int lagCount)
    {
        ArgumentOutOfRangeException refusal = Assert.Throws<ArgumentOutOfRangeException>(
            () => SerialCorrelation.Autocorrelation(Series, lagCount));

        Assert.Equal("lagCount", refusal.ParamName);
    }

    [Fact]
    public void A_lag_count_reaching_the_series_length_is_refused()
    {
        ArgumentException refusal = Assert.Throws<ArgumentException>(
            () => SerialCorrelation.Autocorrelation(Series, lagCount: 10));

        Assert.Equal("lagCount", refusal.ParamName);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(1.0)]
    [InlineData(double.NaN)]
    public void A_confidence_level_outside_the_open_unit_interval_is_refused(double level)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new AutocorrelationOptions { ConfidenceLevel = level });
    }

    [Fact]
    public void The_adjusted_estimator_divides_by_a_smaller_denominator()
    {
        AutocorrelationResult biased = SerialCorrelation.Autocorrelation(Series, 4);
        AutocorrelationResult adjusted = SerialCorrelation.Autocorrelation(
            Series, 4, new AutocorrelationOptions { Adjusted = true });

        // n / (n - k) > 1 at every lag past zero, and the ratio is exactly that factor.
        for (int lag = 1; lag <= 4; lag++)
        {
            Assert.Equal(
                biased.Values[lag] * (Series.Length / (double)(Series.Length - lag)),
                adjusted.Values[lag],
                12);
        }
    }

    [Fact]
    public void The_flat_band_is_the_same_width_at_every_lag()
    {
        AutocorrelationResult result = SerialCorrelation.Autocorrelation(
            Series, 4, new AutocorrelationOptions { BartlettConfidenceInterval = false });

        double width = result.ConfidenceUpper[1] - result.ConfidenceLower[1];
        for (int lag = 2; lag <= 4; lag++)
        {
            Assert.Equal(width, result.ConfidenceUpper[lag] - result.ConfidenceLower[lag], 12);
        }
    }

    [Fact]
    public void The_bartlett_band_widens_with_the_lag()
    {
        AutocorrelationResult result = SerialCorrelation.Autocorrelation(Series, 4);

        double previous = result.ConfidenceUpper[1] - result.ConfidenceLower[1];
        for (int lag = 2; lag <= 4; lag++)
        {
            double width = result.ConfidenceUpper[lag] - result.ConfidenceLower[lag];
            Assert.True(width >= previous, $"lag {lag}: {width} is not at least {previous}.");
            previous = width;
        }
    }

    [Fact]
    public void The_partial_function_reports_lag_zero_as_one()
    {
        AutocorrelationResult result =
            SerialCorrelation.PartialAutocorrelation(Series, lagCount: 4);

        Assert.Equal(1.0, result.Values[0]);
        Assert.Equal(1.0, result.ConfidenceLower[0]);
        Assert.Equal(1.0, result.ConfidenceUpper[0]);
    }

    [Fact]
    public void The_first_partial_coefficient_equals_the_first_autocorrelation()
    {
        // Levinson-Durbin's first reflection coefficient is r1/r0 by construction, and the
        // adjusted autocorrelation is the same ratio: numerator over n - 1, denominator over n.
        AutocorrelationResult partial =
            SerialCorrelation.PartialAutocorrelation(Series, lagCount: 3);
        AutocorrelationResult adjusted = SerialCorrelation.Autocorrelation(
            Series, 3, new AutocorrelationOptions { Adjusted = true });

        Assert.Equal(adjusted.Values[1], partial.Values[1], 12);
    }

    [Fact]
    public void The_partial_band_is_flat_even_though_the_autocorrelation_band_is_not()
    {
        AutocorrelationResult result =
            SerialCorrelation.PartialAutocorrelation(Series, lagCount: 4);

        double width = result.ConfidenceUpper[1] - result.ConfidenceLower[1];
        for (int lag = 2; lag <= 4; lag++)
        {
            Assert.Equal(width, result.ConfidenceUpper[lag] - result.ConfidenceLower[lag], 12);
        }
    }

    [Fact]
    public void A_partial_lag_count_past_half_the_series_is_refused()
    {
        ArgumentException refusal = Assert.Throws<ArgumentException>(
            () => SerialCorrelation.PartialAutocorrelation(Series, lagCount: 6));

        Assert.Equal("lagCount", refusal.ParamName);
    }

    /// <summary>
    /// Lag 1 leaves a prediction error of exactly zero on an alternating series, so every later system is singular and
    /// reads NaN by decision 0007, where statsmodels' pinv answers 0.5, -1/3, 0.25 (#1218).
    /// </summary>
    [Fact]
    public void A_partial_autocorrelation_whose_system_is_singular_is_nan()
    {
        double[] alternating = [.. Enumerable.Range(0, 20).Select(i => i % 2 == 0 ? 1.0 : -1.0)];

        AutocorrelationResult result = SerialCorrelation.PartialAutocorrelation(alternating, lagCount: 5);

        Assert.Equal([1.0, -1.0], result.Values.Take(2));
        Assert.All(result.Values.Skip(2), value => Assert.True(double.IsNaN(value), $"{value}"));
    }

    /// <summary>The zero error met a non-zero numerator, which divided to -∞ (#1218).</summary>
    [Fact]
    public void A_singular_system_is_nan_rather_than_an_infinity()
    {
        AutocorrelationResult result = SerialCorrelation.PartialAutocorrelation([0.0, 2.0, 0.0, 1.0], lagCount: 2);

        Assert.True(double.IsNaN(result.Values[2]), $"{result.Values[2]}");
    }

    /// <summary>
    /// The adjusted autocovariance is not positive semi-definite, so a system past the zero error can be regular, and is
    /// solved as the reference solves it: 1.0 at lag 3 here, statsmodels 0.15.0's value (#1218).
    /// </summary>
    [Fact]
    public void A_regular_system_past_a_zero_error_is_solved()
    {
        AutocorrelationResult result =
            SerialCorrelation.PartialAutocorrelation([0.0, 1.0, 0.0, 1.0, 0.0, 1.0, 0.0], lagCount: 3);

        Assert.Equal(-1.0, result.Values[1]);
        Assert.True(double.IsNaN(result.Values[2]), $"{result.Values[2]}");
        Assert.Equal(1.0, result.Values[3], 12);
    }

    /// <summary>
    /// Lag 2 reads NaN, its system singular as computed; lag 3 is solved directly, 1.0, and the recursion resumes from
    /// it: lags 4 to 7 are statsmodels 0.15.0's own, which solves each afresh (#1218).
    /// </summary>
    [Fact]
    public void The_recursion_resumes_after_a_solved_lag()
    {
        double[] series = [.. Enumerable.Range(0, 15).Select(i => i % 2 == 0 ? 0.3 : -0.1)];
        double[] reference = [1.0, 0.4088879173042305, 0.41955933856456556, 0.09842631972777577, 0.3443687120095909];

        AutocorrelationResult result = SerialCorrelation.PartialAutocorrelation(series, lagCount: 7);

        Assert.True(double.IsNaN(result.Values[2]), $"{result.Values[2]}");
        for (int lag = 3; lag <= 7; lag++)
        {
            Assert.Equal(reference[lag - 3], result.Values[lag], 1e-9);
        }
    }

    /// <summary>
    /// An alternating autocovariance broken at lag 599 leaves its predictor certifying every lag to 599 and the next a
    /// direct solve past the bound of 512, refused naming lagCount; broken at lag 5, the solves stay inside it (#1218).
    /// </summary>
    [Theory]
    [InlineData(5, false)]
    [InlineData(599, true)]
    public void A_direct_solve_past_its_bound_is_refused(int broken, bool refused)
    {
        double[] covariance = [.. Enumerable.Range(0, 700).Select(lag => lag % 2 == 0 ? 1.0 : -1.0)];
        covariance[broken] = 0.5;

        if (refused)
        {
            Assert.Equal("lagCount", Assert.Throws<ArgumentException>(
                () => Lodestar.Stats.TimeSeries.Internal.LevinsonDurbin.ReflectionCoefficients(covariance, 699)).ParamName);
        }
        else
        {
            double[] reflection = Lodestar.Stats.TimeSeries.Internal.LevinsonDurbin.ReflectionCoefficients(covariance, 8);
            Assert.True(double.IsNaN(reflection[2]), string.Join(", ", reflection));
        }
    }

    [Fact]
    public void A_partial_lag_count_at_half_the_series_is_allowed()
    {
        AutocorrelationResult result =
            SerialCorrelation.PartialAutocorrelation(Series, lagCount: 5);

        Assert.Equal(6, result.Values.Count);
    }

    [Fact]
    public void The_statistic_is_indexed_from_lag_one_and_never_decreases()
    {
        LjungBoxResult result = SerialCorrelation.LjungBox(Series, lagCount: 4);

        Assert.Equal(4, result.Statistics.Count);
        Assert.Equal(4, result.PValues.Count);
        Assert.Equal([1, 2, 3, 4], result.DegreesOfFreedom);
        for (int i = 1; i < result.Statistics.Count; i++)
        {
            Assert.True(
                result.Statistics[i] >= result.Statistics[i - 1],
                $"lag {i + 1}: {result.Statistics[i]} is below {result.Statistics[i - 1]}.");
        }
    }

    [Fact]
    public void Box_pierce_is_empty_unless_it_is_asked_for()
    {
        LjungBoxResult without = SerialCorrelation.LjungBox(Series, lagCount: 3);
        LjungBoxResult with = SerialCorrelation.LjungBox(
            Series, 3, new LjungBoxOptions { BoxPierce = true });

        Assert.Empty(without.BoxPierceStatistics);
        Assert.Empty(without.BoxPiercePValues);
        Assert.Equal(3, with.BoxPierceStatistics.Count);
        Assert.Equal(3, with.BoxPiercePValues.Count);

        // Box-Pierce is n*sum(r_k^2), where Ljung-Box is n*(n + 2)*sum(r_k^2)/(n - k) -- the
        // factor (n + 2)/(n - k) is at least 1 at every lag, so Box-Pierce is the smaller of the two.
        for (int i = 0; i < 3; i++)
        {
            Assert.True(with.Statistics[i] >= with.BoxPierceStatistics[i]);
        }
    }

    [Fact]
    public void A_model_degrees_of_freedom_that_swallows_a_lag_gives_NaN_at_that_lag_only()
    {
        LjungBoxResult result = SerialCorrelation.LjungBox(
            Series, 4, new LjungBoxOptions { ModelDegreesOfFreedom = 2 });

        Assert.Equal(double.NaN, result.PValues[0]);
        Assert.Equal(double.NaN, result.PValues[1]);
        Assert.False(double.IsNaN(result.PValues[2]));
        Assert.Equal([-1, 0, 1, 2], result.DegreesOfFreedom);
        Assert.False(double.IsNaN(result.Statistics[0]));
    }

    [Fact]
    public void A_negative_model_degrees_of_freedom_is_refused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new LjungBoxOptions { ModelDegreesOfFreedom = -1 });
    }

    [Fact]
    public void A_constant_series_is_refused_by_ljung_box_too()
    {
        ArgumentException refusal = Assert.Throws<ArgumentException>(
            () => SerialCorrelation.LjungBox([3.0, 3.0, 3.0, 3.0], lagCount: 2));

        Assert.Equal("series", refusal.ParamName);
    }

    [Fact]
    public void Ljung_box_past_the_int_square_matches_statsmodels()
    {
        // n * (n + 2) wrapped negative from n = 46,340, so every statistic came out below zero (#864).
        const int n = 50_000;
        double[] series = new double[n];
        for (int i = 0; i < n; i++)
        {
            series[i] = ((i * 37 % 101) / 101.0) + ((long)i * i % 13 / 13.0);
        }

        LjungBoxResult result = SerialCorrelation.LjungBox(series, 3);

        // statsmodels 0.15.0 acorr_ljungbox(x, lags=3) on the same series.
        double[] expected = [10.633871516341527, 1009.587836818561, 4554.031088631746];
        for (int lag = 0; lag < 3; lag++)
        {
            Assert.Equal(expected[lag], result.Statistics[lag], expected[lag] * 1e-9);
        }
        Assert.Equal(0.0011103501853379936, result.PValues[0], 0.0011103501853379936 * 1e-9);
    }

    [Fact]
    public void A_lag_count_below_one_is_out_of_range_for_every_correlation()
    {
        // The sibling counts, VAR's lagOrder and the seasonal period, already threw this type (#907).
        Assert.Equal("lagCount", Assert.Throws<ArgumentOutOfRangeException>(() => SerialCorrelation.Autocorrelation(Series, 0)).ParamName);
        Assert.Equal("lagCount", Assert.Throws<ArgumentOutOfRangeException>(() => SerialCorrelation.PartialAutocorrelation(Series, 0)).ParamName);
        Assert.Equal("lagCount", Assert.Throws<ArgumentOutOfRangeException>(() => SerialCorrelation.LjungBox(Series, 0)).ParamName);
    }

    [Fact]
    public void A_band_near_a_level_of_one_keeps_its_multiplier_digits()
    {
        // 1 − (1 − level)/2 rounded: at 1 − 1e-12 the multiplier kept about four digits, and read +∞ at 1 − 2^-53.
        double level = 1.0 - 1e-12;
        AutocorrelationResult result = SerialCorrelation.Autocorrelation(
            Series, 1, new AutocorrelationOptions { BartlettConfidenceInterval = false, ConfidenceLevel = level });
        double expected = 7.1305098928792724 / Math.Sqrt(Series.Length);

        Assert.Equal(expected, (result.ConfidenceUpper[1] - result.ConfidenceLower[1]) / 2.0, 1e-14 * expected);
    }
}
