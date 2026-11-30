using Lodestar.Survival.Internal;
using Xunit;

namespace Lodestar.Survival.Tests;

/// <summary>What the three entry points refuse, and the shapes they promise.</summary>
public sealed class SurvivalEdgeTests
{
    private static readonly double[] Durations = [1.0, 2.0, 3.0];
    private static readonly bool[] Events = [true, false, true];

    [Fact]
    public void Spans_of_different_length_are_refused()
    {
        Assert.Throws<ArgumentException>(() =>
            KaplanMeier.Estimate([1.0, 2.0], [true]));
        Assert.Throws<ArgumentException>(() =>
            NelsonAalen.Estimate([1.0, 2.0], [true]));
    }

    [Fact]
    public void An_empty_sample_is_refused()
    {
        Assert.Throws<ArgumentException>(() => KaplanMeier.Estimate([], []));
    }

    [Theory]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    public void A_duration_that_is_not_a_time_is_refused(double bad)
    {
        Assert.Throws<ArgumentException>(() =>
            KaplanMeier.Estimate([1.0, bad], [true, true]));
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(1.0)]
    [InlineData(double.NaN)]
    public void A_confidence_level_outside_the_open_unit_interval_is_refused(double level)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            KaplanMeier.Estimate(Durations, Events, level));
    }

    /// <summary>Time zero is a step, and nothing has happened at it.</summary>
    [Fact]
    public void The_curve_opens_at_time_zero_with_everyone_at_risk()
    {
        KaplanMeierCurve curve = KaplanMeier.Estimate(Durations, Events);

        Assert.Equal(0.0, curve.Steps[0].Time);
        Assert.Equal(3, curve.Steps[0].AtRisk);
        Assert.Equal(0, curve.Steps[0].Events);
        Assert.Equal(1.0, curve.Survival[0]);
    }

    /// <summary>Survival never rises, and the hazard never falls.</summary>
    [Fact]
    public void The_two_curves_are_monotone_in_opposite_directions()
    {
        KaplanMeierCurve km = KaplanMeier.Estimate(Durations, Events);
        NelsonAalenCurve na = NelsonAalen.Estimate(Durations, Events);

        for (int i = 1; i < km.Survival.Length; i++)
        {
            Assert.True(km.Survival[i] <= km.Survival[i - 1]);
            Assert.True(na.CumulativeHazard[i] >= na.CumulativeHazard[i - 1]);
        }
    }

    /// <summary>
    /// A censoring leaves the risk set without moving the estimate, which is the step
    /// Kaplan-Meier is most often got wrong on.
    /// </summary>
    [Fact]
    public void A_time_carrying_only_censorings_does_not_move_the_estimate()
    {
        KaplanMeierCurve curve = KaplanMeier.Estimate([1.0, 2.0, 3.0], [true, false, true]);

        int censoringStep = Array.FindIndex(curve.Steps, s => s.Censored > 0 && s.Events == 0);
        Assert.True(censoringStep > 0);
        Assert.Equal(curve.Survival[censoringStep - 1], curve.Survival[censoringStep]);
    }

    /// <summary>Two identical arms cannot separate, so the statistic is zero.</summary>
    [Fact]
    public void Identical_arms_give_a_zero_statistic_and_a_p_value_of_one()
    {
        LogRankResult result = LogRank.Test(
            [1.0, 2.0, 3.0], [true, true, true],
            [1.0, 2.0, 3.0], [true, true, true]);

        Assert.Equal(0.0, result.Statistic, 1e-12);
        Assert.Equal(1.0, result.PValue, 1e-12);
        Assert.Equal(1, result.DegreesOfFreedom);
    }

    /// <summary>
    /// The two-group log-rank p-value is the published normal tail of the statistic's root, held past a double (#1854).
    /// One death in A at weight 3.3 and one censoring in B at 1,237.1: mpmath at 60 digits on the d and v the accumulator's
    /// own double arithmetic forms, 3.2912205740083844 and 0.008739819966738808, reads the tail below, which the
    /// chi-squared tail of the rounded statistic misses by 89 ulps, 1.6699142745418569e-271.
    /// </summary>
    [Fact]
    public void The_p_value_is_the_published_normal_tail()
    {
        const double expected = 1.6699142745418803e-271;
        double ulp = Math.BitIncrement(expected) - expected;
        LogRankResult test = LogRank.Test([1.0], [true], [3.3], [2.0], [false], [1237.1], new LogRankOptions());
        LogRankResult multiGroup = LogRank.MultiGroup([1.0, 2.0], [0, 1], [true, false], [3.3, 1237.1]);

        Assert.Equal(1239.4, test.Statistic, Math.BitIncrement(1239.4) - 1239.4);
        Assert.Equal(expected, test.PValue, 8.0 * ulp);
        Assert.Equal(test, multiGroup);
    }

    /// <summary>
    /// Three groups or more read the published chi-squared tail on <c>k − 1</c> degrees of freedom, the path the
    /// record 0097 that decision 0003 cites published it for; only two groups read the normal tail of the
    /// statistic's root (#1854).
    /// </summary>
    [Fact]
    public void Three_groups_read_the_published_chi_squared_tail()
    {
        LogRankResult result = LogRank.MultiGroup(
            [1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 10.0, 11.0, 12.0],
            [0, 1, 2, 0, 1, 2, 0, 1, 2, 2, 2, 1],
            [true, true, true, true, false, true, true, true, true, true, false, true]);

        Assert.Equal(2, result.DegreesOfFreedom);
        Assert.Equal(Lodestar.Stats.Distributions.ChiSquaredSf(result.Statistic, 2.0), result.PValue);
    }

    /// <summary>
    /// 1,400 subjects a curve, a tenth dying at time 1 in A and nine tenths in B, the rest censored at 10, compared at 2:
    /// mpmath at 80 digits on the gap pinned below over the variance's exact sum of its two quotients, of the logarithms
    /// and variances the curves give, reads 2.10055373821637e-249, which main's tail at the variance rounded to a double
    /// misses by 11 ulps (#1854, #1858).
    /// </summary>
    [Fact]
    public void The_curves_compared_at_a_time_read_their_far_tail_to_eight_ulps()
    {
        const int n = 1400;
        KaplanMeierCurve a = KaplanMeier.Estimate(
            [.. Enumerable.Range(0, n).Select(i => i < n / 10 ? 1.0 : 10.0)], [.. Enumerable.Range(0, n).Select(i => i < n / 10)]);
        KaplanMeierCurve b = KaplanMeier.Estimate(
            [.. Enumerable.Range(0, n).Select(i => i < 9 * n / 10 ? 1.0 : 10.0)], [.. Enumerable.Range(0, n).Select(i => i < 9 * n / 10)]);
        (double survivalA, double varianceA) = CurveTimeline.At(a, 2.0);
        (double survivalB, double varianceB) = CurveTimeline.At(b, 2.0);
        double logA = Math.Log(survivalA);
        double logB = Math.Log(survivalB);

        Lodestar.Stats.TestResult result = KaplanMeier.CompareAt(2.0, a, b);

        // The parts CompareAt forms, pinned so a change to their arithmetic asks for the reference to be recomputed.
        Assert.Equal(-3.0843997725604013, Math.Log(-logA) - Math.Log(-logB));
        Assert.Equal(0.008361970996678455, (varianceA / (logA * logA)) + (varianceB / (logB * logB)));
        Assert.Equal(1137.7128622844566, result.Statistic, Math.BitIncrement(1137.7128622844566) - 1137.7128622844566);
        Assert.Equal(2.10055373821637e-249, result.PValue, 8.0 * (Math.BitIncrement(2.10055373821637e-249) - 2.10055373821637e-249));
    }
}
