using Xunit;

namespace Lodestar.Stats.Tests;

/// <summary>
/// The asymptotic rank tests and Shapiro-Wilk read their normal tail at the numerator over its scale held past a double:
/// mpmath at 80 digits on the numerator and variance each test forms, exact here by construction, reads the p-value
/// asserted to 8 ulps; main's tail of the quotient rounded in doubles misses it by the count each case gives (#1854).
/// </summary>
public sealed class RankTailTests
{
    private static readonly double[] Low = [.. Enumerable.Range(1, 600).Select(i => (double)i)];
    private static readonly double[] High = [.. Enumerable.Range(601, 600).Select(i => (double)i)];
    private static readonly double[] Rising = [.. Enumerable.Range(1, 400).Select(i => (double)i)];
    private static readonly double[] Falling = [.. Enumerable.Range(1, 400).Select(i => 401.0 - i)];

    /// <summary>
    /// Two separated samples of 600: the variance is <c>600·600/12·1201</c>, 36,030,000, and the deviation 180,000, less
    /// the continuity correction where it applies; main misses by 74, 74 and 279 ulps.
    /// </summary>
    [Theory]
    [InlineData(Alternative.TwoSided, Continuity.Applied, false, 1.431568309356353e-197)]
    [InlineData(Alternative.Less, Continuity.Applied, false, 7.157841546781765e-198)]
    [InlineData(Alternative.Greater, Continuity.None, true, 7.139964390456192e-198)]
    public void Mann_whitney_reads_its_far_tail_to_eight_ulps(Alternative alternative, Continuity continuity, bool swapped, double expected)
    {
        TestResult result = swapped
            ? MannWhitney.Test(High, Low, alternative, continuity, ExactMethod.Asymptotic)
            : MannWhitney.Test(Low, High, alternative, continuity, ExactMethod.Asymptotic);

        AssertTail(expected, result.PValue);
    }

    /// <summary>
    /// The differences 1 to 600, or their negatives: the variance is the squared ranks' sum over four, 18,045,025, and the
    /// deviation 90,150; main misses by 34, 34 and 79 ulps.
    /// </summary>
    [Theory]
    [InlineData(Alternative.TwoSided, Continuity.Applied, false, 5.993223300479922e-100)]
    [InlineData(Alternative.Greater, Continuity.Applied, false, 2.996611650239961e-100)]
    [InlineData(Alternative.Less, Continuity.None, true, 2.989119214746773e-100)]
    public void Wilcoxon_reads_its_far_tail_to_eight_ulps(Alternative alternative, Continuity continuity, bool negated, double expected)
    {
        double[] differences = negated ? [.. Low.Select(v => -v)] : Low;

        TestResult result = Wilcoxon.OneSample(differences, ZeroMethod.Wilcox, alternative, continuity, ExactMethod.Asymptotic);

        AssertTail(expected, result.PValue);
    }

    /// <summary>
    /// 400 untied pairs in the same or the reverse order: the variance is <c>400·399·805/18</c> and the excess ±79,800; main
    /// misses each by 198 ulps.
    /// </summary>
    [Theory]
    [InlineData(Alternative.TwoSided, false, 4.933171446412086e-196)]
    [InlineData(Alternative.Less, true, 2.466585723206043e-196)]
    [InlineData(Alternative.Greater, false, 2.466585723206043e-196)]
    public void Kendall_tau_reads_its_far_tail_to_eight_ulps(Alternative alternative, bool reversed, double expected)
    {
        TestResult result = KendallTau.Test(Rising, reversed ? Falling : Rising, alternative, method: ExactMethod.Asymptotic);

        AssertTail(expected, result.PValue);
    }

    /// <summary>
    /// 5,000 values of <c>e^(8i/5000)</c>: mpmath at 80 digits on Royston's numerator and scale, pinned below, reads
    /// 1.0762092363177597e-73, which main misses by 152 ulps.
    /// </summary>
    [Fact]
    public void Shapiro_wilk_reads_its_far_tail_to_eight_ulps()
    {
        const int n = 5000;
        double[] sample = [.. Enumerable.Range(0, n).Select(i => Math.Exp(i * 8.0 / n))];

        TestResult result = ShapiroWilk.Test(sample);

        // Pinned so a change to the transform's arithmetic asks for the reference to be recomputed.
        Assert.Equal((6.906449484778192, 0.38111697163752856), ShapiroWilk.Standardized(result.Statistic, n));
        AssertTail(1.0762092363177597e-73, result.PValue);
    }

    private static void AssertTail(double expected, double pValue) =>
        Assert.Equal(expected, pValue, 8.0 * (Math.BitIncrement(expected) - expected));
}
