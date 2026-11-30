using Xunit;

namespace Lodestar.Stats.Tests;

/// <summary>
/// The t-tests' tails read off the numerator over the root of its variance held past a double, the variance itself held
/// as two doubles, so neither its rounding nor its root's is amplified (#1854, #1858): mpmath at 80 digits, through the
/// regularized incomplete beta, on the numerator, the two-part variance the code forms from the pinned samples and the
/// degrees of freedom, reads the p-value asserted to 8 ulps, which main's tail at the numerator over the rounded standard
/// error misses by the count each case gives. The pins ask for the reference to be recomputed if the arithmetic moves.
/// </summary>
public sealed class TTestTailTests
{
    [Fact]
    public void A_one_sample_test_reads_its_far_tail_to_eight_ulps()
    {
        (double[] a, _) = Samples(2000);

        TTestResult result = TTest.OneSample(a, 0.25);

        // main misses by 234 ulps.
        AssertTail((0.2599967686098521, 0.0065053365018393405, 1999.0), 3.217053519914697e-257, result, result.Estimate - 0.25);
    }

    [Fact]
    public void A_welch_test_reads_its_far_tail_to_eight_ulps()
    {
        (double[] a, double[] b) = Samples(2000);

        TTestResult result = TTest.Independent(a, b);

        // main misses by 21 ulps.
        AssertTail((0.09948192324190536, 0.008286231875878156, 3792.641344449992), 1.284984692473595e-32, result, result.Estimate);
    }

    [Fact]
    public void A_pooled_test_reads_its_far_tail_to_eight_ulps()
    {
        (double[] a, double[] b) = Samples(2000);

        TTestResult result = TTest.Independent(a, b, Alternative.TwoSided, Variance.Equal);

        // main misses by 39 ulps.
        AssertTail((0.09948192324190536, 0.008286231875878156, 3998.0), 1.2005744423314231e-32, result, result.Estimate);
    }

    [Fact]
    public void A_one_sided_lower_test_reads_its_far_tail_to_eight_ulps()
    {
        (double[] a, double[] b) = Samples(2000);

        // S2234: the samples are swapped on purpose, so the statistic is negative and the lower tail is the far one.
#pragma warning disable S2234
        TTestResult result = TTest.Independent(b, a, Alternative.Less);
#pragma warning restore S2234

        // main misses by 21 ulps.
        AssertTail((-0.09948192324190536, 0.008286231875878156, 3792.641344449992), 6.424923462367975e-33, result, result.Estimate);
    }

    [Fact]
    public void A_paired_one_sided_upper_test_reads_its_far_tail_to_eight_ulps()
    {
        (double[] a, _, double[] shifted) = PairedSamples(1000);

        TTestResult result = TTest.Paired(shifted, a, Alternative.Greater);

        // main misses by 23 ulps.
        AssertTail((0.050923360073158244, 0.0009202230339219395, 999.0), 8.258101182065175e-307, result, result.Estimate);
    }

    private static void AssertTail((double Numerator, double Error, double Df) pinned, double expected, TTestResult result, double numerator)
    {
        // Pinned so a change to the test's arithmetic asks for the reference to be recomputed.
        Assert.Equal(pinned, (numerator, result.StandardError, result.DegreesOfFreedom));
        Assert.Equal(expected, result.PValue, 8.0 * (Math.BitIncrement(expected) - expected));
    }

    // CA5394: a seeded Random draws reproducible test data; no security use.
#pragma warning disable CA5394
    private static (double[] A, double[] B) Samples(int n)
    {
        var random = new Random(1854);
        double[] a = [.. Enumerable.Range(0, n).Select(_ => random.NextDouble())];
        double[] b = [.. Enumerable.Range(0, n).Select(_ => random.NextDouble() * 0.8)];
        return (a, b);
    }

    /// <summary>The draws the probe made, in its order: the samples, then three alternatives' worth of shifts.</summary>
    private static (double[] A, double[] B, double[] Shifted) PairedSamples(int n)
    {
        var random = new Random(1854);
        double[] a = [.. Enumerable.Range(0, n).Select(_ => random.NextDouble())];
        double[] b = [.. Enumerable.Range(0, n).Select(_ => random.NextDouble() * 0.8)];
        // The probe drew one set of shifts for the two-sided pass before the upper one.
        _ = Enumerable.Range(0, n).Select(_ => random.NextDouble()).ToArray();
        double[] shifted = [.. a.Select(v => v + 0.05 + (0.1 * (random.NextDouble() - 0.5)))];
        return (a, b, shifted);
    }
#pragma warning restore CA5394
}
