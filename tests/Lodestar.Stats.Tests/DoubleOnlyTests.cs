using System.Text.Json;
using Lodestar.Stats.Tests.Oracles;
using Xunit;

namespace Lodestar.Stats.Tests;

/// <summary>
/// The F and Student tails and quantiles with <c>acceptPrecisionLoss</c> (#1752): within reach of the 60-digit finite
/// sums of stats_double_only.json and of scipy's corpus, and the exact path's answer wherever the double-only path does
/// not hold the arguments.
/// </summary>
public sealed class DoubleOnlyTests
{
    // The double-only tails' worst over the sums is 831 ulps, under 2e-13 relative (spec 1752), five times under this.
    private const double TailRelative = 1e-12;

    // Its quantiles' worst against the exact path's over the same points is 41 ulps, under 1e-14 relative.
    private const double QuantileRelative = 1e-13;

    // Off the sums' points the quantiles keep within 1e-11 of the exact path, which DoubleOnlySweepTests holds; this grid's tighter.
    private const double RandomQuantileRelative = 2.5e-13;

    private static readonly JsonDocument Sums = StatsCorpus.Load("stats_double_only.json");

    private static IReadOnlyList<JsonElement> Cases =>
        [.. Sums.RootElement.GetProperty("cases").EnumerateArray()];

    public static TheoryData<int> Indices()
    {
        var data = new TheoryData<int>();
        for (int i = 0; i < Cases.Count; i++)
        {
            data.Add(i);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(Indices))]
    public void Both_tails_are_within_reach_of_the_finite_sums(int index)
    {
        JsonElement point = Cases[index];
        double x = point.GetProperty("x").GetDouble();
        double lower = point.GetProperty("cdf").GetDouble();
        double upper = point.GetProperty("sf").GetDouble();
        (double cdf, double sf) = point.GetProperty("law").GetString() == "f"
            ? (Distributions.FisherSnedecorCdf(x, Arg(point, "dfn"), Arg(point, "dfd"), acceptPrecisionLoss: true),
                Distributions.FisherSnedecorSf(x, Arg(point, "dfn"), Arg(point, "dfd"), acceptPrecisionLoss: true))
            : (Distributions.StudentCdf(x, Arg(point, "df"), acceptPrecisionLoss: true),
                Distributions.StudentSf(x, Arg(point, "df"), acceptPrecisionLoss: true));

        AssertRelative(lower, cdf, TailRelative, point);
        AssertRelative(upper, sf, TailRelative, point);
    }

    [Theory]
    [MemberData(nameof(Indices))]
    public void The_quantile_of_the_smaller_tail_is_within_reach_of_the_exact_path(int index)
    {
        JsonElement point = Cases[index];
        double lower = point.GetProperty("cdf").GetDouble();
        double upper = point.GetProperty("sf").GetDouble();
        bool lowerKept = lower <= upper;
        double kept = lowerKept ? lower : upper;
        if (point.GetProperty("law").GetString() == "f")
        {
            double dfn = Arg(point, "dfn");
            double dfd = Arg(point, "dfd");
            double exact = lowerKept ? Distributions.FisherSnedecorQuantile(kept, dfn, dfd) : Distributions.FisherSnedecorIsf(kept, dfn, dfd);
            double fast = lowerKept
                ? Distributions.FisherSnedecorQuantile(kept, dfn, dfd, acceptPrecisionLoss: true)
                : Distributions.FisherSnedecorIsf(kept, dfn, dfd, acceptPrecisionLoss: true);
            AssertRelative(exact, fast, QuantileRelative, point);
            return;
        }
        double df = Arg(point, "df");
        double exactT = lowerKept ? Distributions.StudentQuantile(kept, df) : Distributions.StudentIsf(kept, df);
        double fastT = lowerKept
            ? Distributions.StudentQuantile(kept, df, acceptPrecisionLoss: true)
            : Distributions.StudentIsf(kept, df, acceptPrecisionLoss: true);
        AssertRelative(exactT, fastT, QuantileRelative, point);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    public void Degrees_of_freedom_that_are_not_positive_are_refused_on_both_paths(double df)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.StudentSf(1.0, df, acceptPrecisionLoss: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.StudentCdf(1.0, df, acceptPrecisionLoss: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.StudentQuantile(0.3, df, acceptPrecisionLoss: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.StudentIsf(0.3, df, acceptPrecisionLoss: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.FisherSnedecorSf(1.0, df, 5.0, acceptPrecisionLoss: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.FisherSnedecorCdf(1.0, 5.0, df, acceptPrecisionLoss: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.FisherSnedecorQuantile(0.3, df, 5.0, acceptPrecisionLoss: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.FisherSnedecorIsf(0.3, 5.0, df, acceptPrecisionLoss: true));
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.5)]
    [InlineData(double.NaN)]
    public void Probabilities_outside_the_unit_interval_are_refused_on_both_paths(double p)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.StudentQuantile(p, 5.0, acceptPrecisionLoss: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.StudentIsf(p, 5.0, acceptPrecisionLoss: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.FisherSnedecorQuantile(p, 4.0, 9.0, acceptPrecisionLoss: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => Distributions.FisherSnedecorIsf(p, 4.0, 9.0, acceptPrecisionLoss: true));
    }

    /// <summary>Where the double-only path does not hold the arguments it answers the exact path's value, bit for bit:
    /// a df below one, a statistic at or past the support's ends or NaN, the endpoints of p, a target below 1e-280, an
    /// infinite df.</summary>
    [Theory]
    [InlineData(0.5, 3.0, 1.0, 0.3)]
    [InlineData(4.0, 0.25, 2.0, 0.3)]
    [InlineData(4.0, 9.0, 0.0, 0.0)]
    [InlineData(4.0, 9.0, -3.0, 1.0)]
    [InlineData(4.0, 9.0, double.PositiveInfinity, 1e-300)]
    [InlineData(4.0, 9.0, double.NaN, 1e-290)]
    [InlineData(2000.0, 1e6, 1e300, 0.5)]
    public void Outside_its_region_the_fisher_path_is_the_exact_one(double dfn, double dfd, double f, double p)
    {
        Assert.Equal(Distributions.FisherSnedecorSf(f, dfn, dfd), Distributions.FisherSnedecorSf(f, dfn, dfd, acceptPrecisionLoss: true));
        Assert.Equal(Distributions.FisherSnedecorCdf(f, dfn, dfd), Distributions.FisherSnedecorCdf(f, dfn, dfd, acceptPrecisionLoss: true));
        foreach (double probability in new[] { 0.0, 1.0, p })
        {
            if (dfn >= 1.0 && dfd >= 1.0 && probability > 1e-280 && probability < 1.0)
            {
                continue;
            }
            Assert.Equal(
                Distributions.FisherSnedecorQuantile(probability, dfn, dfd),
                Distributions.FisherSnedecorQuantile(probability, dfn, dfd, acceptPrecisionLoss: true));
            Assert.Equal(
                Distributions.FisherSnedecorIsf(probability, dfn, dfd),
                Distributions.FisherSnedecorIsf(probability, dfn, dfd, acceptPrecisionLoss: true));
        }
    }

    [Theory]
    [InlineData(0.5, 1.0)]
    [InlineData(3.0, double.PositiveInfinity)]
    [InlineData(3.0, double.NegativeInfinity)]
    [InlineData(3.0, double.NaN)]
    [InlineData(3.0, 1e60)]
    [InlineData(double.PositiveInfinity, 1.5)]
    [InlineData(1e21, 1.5)]
    public void Outside_its_region_the_student_path_is_the_exact_one(double df, double t)
    {
        Assert.Equal(Distributions.StudentSf(t, df), Distributions.StudentSf(t, df, acceptPrecisionLoss: true));
        Assert.Equal(Distributions.StudentCdf(t, df), Distributions.StudentCdf(t, df, acceptPrecisionLoss: true));
        foreach (double probability in new[] { 0.0, 1.0, 1e-300 })
        {
            Assert.Equal(Distributions.StudentQuantile(probability, df), Distributions.StudentQuantile(probability, df, acceptPrecisionLoss: true));
            Assert.Equal(Distributions.StudentIsf(probability, df), Distributions.StudentIsf(probability, df, acceptPrecisionLoss: true));
        }
    }

    [Fact]
    public void Passing_false_is_the_exact_path_bit_for_bit()
    {
        Assert.Equal(Distributions.StudentSf(2.0, 12.0), Distributions.StudentSf(2.0, 12.0, acceptPrecisionLoss: false));
        Assert.Equal(Distributions.StudentCdf(-2.0, 10.0), Distributions.StudentCdf(-2.0, 10.0, acceptPrecisionLoss: false));
        Assert.Equal(Distributions.StudentQuantile(0.975, 10.0), Distributions.StudentQuantile(0.975, 10.0, acceptPrecisionLoss: false));
        Assert.Equal(Distributions.StudentIsf(0.025, 10.0), Distributions.StudentIsf(0.025, 10.0, acceptPrecisionLoss: false));
        Assert.Equal(Distributions.FisherSnedecorSf(1.1, 2000.0, 1e6), Distributions.FisherSnedecorSf(1.1, 2000.0, 1e6, acceptPrecisionLoss: false));
        Assert.Equal(Distributions.FisherSnedecorCdf(4.0, 2.0, 20.0), Distributions.FisherSnedecorCdf(4.0, 2.0, 20.0, acceptPrecisionLoss: false));
        Assert.Equal(Distributions.FisherSnedecorQuantile(0.95, 2.0, 20.0), Distributions.FisherSnedecorQuantile(0.95, 2.0, 20.0, acceptPrecisionLoss: false));
        Assert.Equal(Distributions.FisherSnedecorIsf(0.3, 2000.0, 1e6), Distributions.FisherSnedecorIsf(0.3, 2000.0, 1e6, acceptPrecisionLoss: false));
    }

    [Fact]
    public void The_median_and_the_symmetric_point_are_held()
    {
        Assert.Equal(0.5, Distributions.StudentSf(0.0, 7.0, acceptPrecisionLoss: true));
        Assert.Equal(0.5, Distributions.StudentCdf(0.0, 7.0, acceptPrecisionLoss: true));
        Assert.Equal(0.0, Distributions.StudentQuantile(0.5, 7.0, acceptPrecisionLoss: true));
        Assert.Equal(1.0, Distributions.FisherSnedecorQuantile(0.5, 9.0, 9.0, acceptPrecisionLoss: true), 14);
    }

    /// <summary>The far tails and the median stay on the double-only path, which answers within reach of the exact one:
    /// before its bracket was judged on the small side and its far steps taken on the log of the tail, 22% of F quantiles
    /// from 1e-100 to 1e-16 fell to the exact path (#1752's review).</summary>
    [Theory]
    [InlineData(1e-250)]
    [InlineData(1e-150)]
    [InlineData(1e-100)]
    [InlineData(1e-50)]
    [InlineData(1e-20)]
    [InlineData(1e-8)]
    [InlineData(0.5 - 1e-9)]
    [InlineData(0.5 + 1e-14)]
    public void Far_tails_and_the_median_stay_on_the_double_only_path(double p)
    {
        double[] dfs = [1.0, 2.0, 5.0, 10.0, 30.0, 100.0, 1e3, 1e4, 1e5, 1e6];
        foreach (double dfn in dfs)
        {
            foreach (bool lower in new[] { true, false })
            {
                AssertStudentStays(p, dfn, lower);
                foreach (double dfd in dfs)
                {
                    AssertFisherStays(p, dfn, dfd, lower);
                }
            }
        }
    }

    private static void AssertStudentStays(double p, double df, bool lower)
    {
        double exact = lower ? Distributions.StudentQuantile(p, df) : Distributions.StudentIsf(p, df);
        if (!(Math.Abs(exact) < 1e100))
        {
            return;
        }
        double fast = Lodestar.Stats.Internal.DoubleOnly.StudentQuantile(p, upper: !lower, df);
        Assert.False(double.IsNaN(fast), $"t, p {p:R}, df {df:R}, lower {lower}: the exact path answered");
        Assert.True(Math.Abs(fast - exact) <= RandomQuantileRelative * Math.Abs(exact), $"t, p {p:R}, df {df:R}: {fast:R} for {exact:R}");
    }

    private static void AssertFisherStays(double p, double dfn, double dfd, bool lower)
    {
        double exact = lower ? Distributions.FisherSnedecorQuantile(p, dfn, dfd) : Distributions.FisherSnedecorIsf(p, dfn, dfd);
        if (!(exact >= 1e-270 && exact <= 1e270))
        {
            return;
        }
        double fast = Lodestar.Stats.Internal.DoubleOnly.FisherQuantile(p, lower, dfn, dfd);
        Assert.False(double.IsNaN(fast), $"F, p {p:R}, dfs ({dfn:R}, {dfd:R}), lower {lower}: the exact path answered");
        Assert.True(Math.Abs(fast - exact) <= RandomQuantileRelative * exact, $"F, p {p:R}, dfs ({dfn:R}, {dfd:R}): {fast:R} for {exact:R}");
    }

    /// <summary>Past dfs of 1e12 one ulp of the internal point moves the tail past 1e-10 of p, and the settled root is
    /// confirmed within two such ulps rather than refused into the exact path (#1752's review).</summary>
    [Theory]
    [InlineData(0.3, 1e12, 2e12)]
    [InlineData(1e-50, 1e14, 2e14)]
    [InlineData(4.1368441442741927e-190, 26030063697265.19, 2427126548401.32)]
    [InlineData(0.3, 1e9, 3e9)]
    public void Huge_dfs_stay_on_the_double_only_path(double p, double dfn, double dfd)
    {
        foreach (bool lower in new[] { true, false })
        {
            AssertFisherStays(p, dfn, dfd, lower);
        }
    }

    /// <summary>A tail past every double reads its 0, and the other side its 1, on the double-only path itself, from a bound
    /// on the front before any method runs: handed to the exact path after its own work, it cost 420 ns to the exact path's
    /// 231 (#1752's review).</summary>
    [Theory]
    [InlineData(3018.2, 4118.26, 6559.62)]
    [InlineData(370.24, 1970.77, 5.48e13)]
    public void Tails_past_the_doubles_answer_on_the_double_only_path(double f, double dfn, double dfd)
    {
        foreach (bool upper in new[] { true, false })
        {
            double fast = Lodestar.Stats.Internal.DoubleOnly.FisherTail(f, dfn, dfd, upper);
            double exact = upper ? Distributions.FisherSnedecorSf(f, dfn, dfd) : Distributions.FisherSnedecorCdf(f, dfn, dfd);
            Assert.Equal(exact, fast);
        }
        Assert.Equal(0.0, Lodestar.Stats.Internal.DoubleOnly.StudentSf(1e40, 20.0));
        Assert.Equal(1.0, Lodestar.Stats.Internal.DoubleOnly.StudentSf(-1e40, 20.0));
    }

    /// <summary>A far tail the bound cannot put past every double keeps its subnormal value, the exact path's: the bound
    /// front/(a min(1, y)) undershot the tail past a second shape of one and read 0 here (#1752's review).</summary>
    [Fact]
    public void A_subnormal_far_tail_keeps_its_value()
    {
        double exact = Distributions.FisherSnedecorCdf(0.9945841256038314, 2e8, 2e8);
        Assert.True(exact > 0.0 && exact < 1e-300);
        Assert.Equal(exact, Distributions.FisherSnedecorCdf(0.9945841256038314, 2e8, 2e8, acceptPrecisionLoss: true));
    }

    /// <summary>A far tail near 3e-324 rounds to the smallest subnormal, not to 0: the double-only path calls a tail past
    /// every double only below half of 4.94e-324, where rounding takes it to 0. A threshold at 4.94e-324 itself read 0 at
    /// both points (#1752's review).</summary>
    [Theory]
    [InlineData(50.276404606485514, 100.0, 1000.0)]
    [InlineData(502.5429347265398, 3.0, 1e5)]
    public void A_far_tail_near_the_smallest_subnormal_keeps_it(double f, double dfn, double dfd)
    {
        Assert.Equal(double.Epsilon, Distributions.FisherSnedecorSf(f, dfn, dfd));
        Assert.Equal(double.Epsilon, Distributions.FisherSnedecorSf(f, dfn, dfd, acceptPrecisionLoss: true));
    }

    /// <summary>Equal dfs at one read one half at once, as the exact path's symmetry does.</summary>
    [Theory]
    [InlineData(2e4)]
    [InlineData(5.9e4)]
    [InlineData(7.0)]
    public void Equal_dfs_at_one_read_one_half(double df)
    {
        Assert.Equal(0.5, Distributions.FisherSnedecorSf(1.0, df, df, acceptPrecisionLoss: true));
        Assert.Equal(0.5, Distributions.FisherSnedecorCdf(1.0, df, df, acceptPrecisionLoss: true));
    }

    private static double Arg(JsonElement point, string name) => point.GetProperty(name).GetDouble();

    private static void AssertRelative(double expected, double actual, double tolerance, JsonElement point)
    {
        // S1244: an expected zero is compared as zero; every other relatively.
#pragma warning disable S1244
        double error = expected == 0.0 ? Math.Abs(actual) : Math.Abs(actual - expected) / Math.Abs(expected);
#pragma warning restore S1244
        Assert.True(error <= tolerance, $"{point.GetRawText()}: expected {expected:R}, got {actual:R}, relative error {error:E2}");
    }
}
