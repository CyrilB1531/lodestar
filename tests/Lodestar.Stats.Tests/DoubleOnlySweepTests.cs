using System.Globalization;
using Xunit;

namespace Lodestar.Stats.Tests;

// CA5394: a seeded Random draws a reproducible sweep; nothing here is a security use.
#pragma warning disable CA5394

/// <summary>
/// The bound the <c>acceptPrecisionLoss</c> tails promise, held over a seeded sweep of the whole region: dfs log-uniform
/// from 1 to 1e15, a third of the F pairs within a factor of two of each other, statistics across the centre and both
/// tails, against the exact path (#1752's review), down past the normal doubles, where a tail the exact path keeps as a
/// subnormal must keep it, and each tail test asserts it drew such points. The suite runs a slice in seconds; <c>LODESTAR_DOUBLE_ONLY_SWEEP</c>
/// scales it: at 100, 2 million F draws and 2 million Student draws, both tails of each, and 200,000 quantile draws, an F
/// and a Student quantile of each where the exact path's answer lies in the region.
/// </summary>
public sealed class DoubleOnlySweepTests
{
    // The tails' promised bound against the exact path: the sweep's worst is 5.2e-11 (spec 1752).
    private const double TailBound = 1e-10;

    // The quantiles' distance from the exact path's answer, measured not promised: 2.6e-13 (F) and 1.4e-12 (Student) at
    // worst over the spec's independent million-quantile sweep (spec 1752, Measured), the residual promise aside.
    private const double QuantileBound = 1e-11;

    private const int SliceTails = 20_000;
    private const int SliceQuantiles = 2_000;

    private static int Scale =>
        int.TryParse(Environment.GetEnvironmentVariable("LODESTAR_DOUBLE_ONLY_SWEEP"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int scale) && scale > 0
            ? scale
            : 1;

    [Fact]
    public void F_tails_hold_the_bound_over_the_sweep()
    {
        var random = new Random(1752);
        var worst = new Worst();
        for (int i = 0; i < SliceTails * Scale; i++)
        {
            (double dfn, double dfd) = Dfs(random);
            double f = Statistic(random, dfn, dfd);
            FisherTails(f, dfn, dfd, worst);
        }
        Assert.True(worst.Error <= TailBound, $"worst {worst.Error:E2} at {worst.Where}");
        Assert.True(worst.Subnormals > 0, "no subnormal tail drawn");
    }

    [Fact]
    public void Student_tails_hold_the_bound_over_the_sweep()
    {
        var random = new Random(1753);
        var worst = new Worst();
        for (int i = 0; i < SliceTails * Scale; i++)
        {
            double df = LogUniform(random, 1.0, 1e19);
            double t = (random.Next(2) == 0 ? -1.0 : 1.0) * (random.Next(3) == 0 ? LogUniform(random, 1e-30, 1e50) : LogUniform(random, 1e-3, 60.0));
            StudentTails(t, df, worst);
        }
        Assert.True(worst.Error <= TailBound, $"worst {worst.Error:E2} at {worst.Where}");
        Assert.True(worst.Subnormals > 0, "no subnormal tail drawn");
    }

    [Fact]
    public void Quantiles_stay_near_the_exact_path_over_the_sweep()
    {
        var random = new Random(1754);
        var worst = new Worst();
        for (int i = 0; i < SliceQuantiles * Scale; i++)
        {
            (double dfn, double dfd) = Dfs(random);
            double p = random.Next(2) == 0 ? LogUniform(random, 1e-280, 0.5) : random.NextDouble();
            bool lower = random.Next(2) == 0;
            double df = LogUniform(random, 1.0, 1e19);
            if (p > 0.0)
            {
                FisherQuantile(p, dfn, dfd, lower, worst);
                StudentQuantile(p, df, lower, worst);
            }
        }
        Assert.True(worst.Error <= QuantileBound, $"worst {worst.Error:E2} at {worst.Where}");
    }

    private static void FisherTails(double f, double dfn, double dfd, Worst worst)
    {
        foreach (bool upper in new[] { true, false })
        {
            double exact = upper ? Distributions.FisherSnedecorSf(f, dfn, dfd) : Distributions.FisherSnedecorCdf(f, dfn, dfd);
            double fast = upper
                ? Distributions.FisherSnedecorSf(f, dfn, dfd, acceptPrecisionLoss: true)
                : Distributions.FisherSnedecorCdf(f, dfn, dfd, acceptPrecisionLoss: true);
            worst.Count(exact);
            worst.Track(TailError(fast, exact), $"F {(upper ? "sf" : "cdf")}({f:R}, {dfn:R}, {dfd:R})");
        }
    }

    private static void StudentTails(double t, double df, Worst worst)
    {
        foreach (bool upper in new[] { true, false })
        {
            double exact = upper ? Distributions.StudentSf(t, df) : Distributions.StudentCdf(t, df);
            double fast = upper ? Distributions.StudentSf(t, df, acceptPrecisionLoss: true) : Distributions.StudentCdf(t, df, acceptPrecisionLoss: true);
            worst.Count(exact);
            worst.Track(TailError(fast, exact), $"t {(upper ? "sf" : "cdf")}({t:R}, {df:R})");
        }
    }

    private static void FisherQuantile(double p, double dfn, double dfd, bool lower, Worst worst)
    {
        double exact = lower ? Distributions.FisherSnedecorQuantile(p, dfn, dfd) : Distributions.FisherSnedecorIsf(p, dfn, dfd);
        if (exact >= 1e-270 && exact <= 1e270)
        {
            double fast = lower
                ? Distributions.FisherSnedecorQuantile(p, dfn, dfd, acceptPrecisionLoss: true)
                : Distributions.FisherSnedecorIsf(p, dfn, dfd, acceptPrecisionLoss: true);
            worst.Track(Relative(fast, exact), $"F q({p:R}, {dfn:R}, {dfd:R}, lower {lower})");
        }
    }

    private static void StudentQuantile(double p, double df, bool lower, Worst worst)
    {
        double exact = lower ? Distributions.StudentQuantile(p, df) : Distributions.StudentIsf(p, df);
        if (Math.Abs(exact) < 1e100 && Math.Abs(exact) > 0.0)
        {
            double fast = lower ? Distributions.StudentQuantile(p, df, acceptPrecisionLoss: true) : Distributions.StudentIsf(p, df, acceptPrecisionLoss: true);
            worst.Track(Relative(fast, exact), $"t q({p:R}, {df:R}, lower {lower})");
        }
    }

    /// <summary>Two dfs log-uniform from 1 to 1e15, a third of the pairs within a factor of two.</summary>
    private static (double Numerator, double Denominator) Dfs(Random random)
    {
        double dfn = LogUniform(random, 1.0, 1e15);
        double dfd = random.Next(3) == 0 ? dfn * LogUniform(random, 0.5, 2.0) : LogUniform(random, 1.0, 1e15);
        return (dfn, dfd);
    }

    /// <summary>An F statistic: a quarter log-uniform from 1e-30 to 1e30, the rest the beta point some standard deviations
    /// from its mean, a third of them within one.</summary>
    private static double Statistic(Random random, double dfn, double dfd)
    {
        if (random.Next(4) == 0)
        {
            return LogUniform(random, 1e-30, 1e30);
        }
        double a = dfn / 2.0;
        double b = dfd / 2.0;
        double sum = a + b;
        double deviation = Math.Sqrt(a / sum * (b / sum) / (sum + 1.0));
        double z = (random.Next(2) == 0 ? -1.0 : 1.0) * (random.Next(3) == 0 ? random.NextDouble() : LogUniform(random, 0.01, 40.0));
        double x = Math.Clamp((a / sum) + (z * deviation), 1e-300, 1.0 - 1e-16);
        return x / (1.0 - x) * dfd / dfn;
    }

    private static double LogUniform(Random random, double low, double high) =>
        Math.Exp(Math.Log(low) + (random.NextDouble() * (Math.Log(high) - Math.Log(low))));

    /// <summary>A tail's error against the exact path: relative where the exact tail is normal; under the normal doubles,
    /// where the double-only path answers the exact path's own value or a 0 or 1 its bound rounds to, nothing but equality,
    /// so a 0 for a positive subnormal fails.</summary>
    private static double TailError(double fast, double exact)
    {
        // S1244: equal doubles, the one acceptable answer under the normal doubles.
#pragma warning disable S1244
        if (fast == exact || (double.IsNaN(fast) && double.IsNaN(exact)))
#pragma warning restore S1244
        {
            return 0.0;
        }
        return exact >= 2.2250738585072014e-308 ? Relative(fast, exact) : double.PositiveInfinity;
    }

    private static double Relative(double value, double reference) =>
        double.IsNaN(value) ? double.PositiveInfinity : Math.Abs(value - reference) / Math.Abs(reference);

    /// <summary>The sweep's largest error and where it fell, and how many subnormal tails it drew.</summary>
    private sealed class Worst
    {
        internal double Error { get; private set; }

        internal string? Where { get; private set; }

        internal int Subnormals { get; private set; }

        internal void Count(double tail)
        {
            if (tail > 0.0 && tail < 2.2250738585072014e-308)
            {
                Subnormals++;
            }
        }

        internal void Track(double error, string where)
        {
            if (error > Error)
            {
                Error = error;
                Where = where;
            }
        }
    }
}
