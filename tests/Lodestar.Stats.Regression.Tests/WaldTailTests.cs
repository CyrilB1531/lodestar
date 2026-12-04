using Lodestar.Stats.Regression.Instrumental;
using Lodestar.Stats.Regression.Internal;
using Lodestar.Stats.Regression.Panel;
using Xunit;

namespace Lodestar.Stats.Regression.Tests;

/// <summary>
/// A test of one restriction is its coefficient's square, so it reads the tail at the coefficient over the root of its
/// variance, held past a double without rounding the root first (#1854, #1858): mpmath at 120 digits on the coefficient,
/// variance and degrees of freedom pinned in each case reads the p-value asserted to 8 ulps, which main's tail at the
/// coefficient over its rounded standard error misses by the count each case gives. The pinned standard error is the
/// variance's rounded root, which ties the pinned variance to the fit's.
/// </summary>
public sealed class WaldTailTests
{
    /// <summary>OLS under HC1, one slope: F(1, 2,998) is Student's tail at the slope over the root; main misses by 340 ulps.</summary>
    [Fact]
    public void A_robust_ols_f_of_one_slope_reads_its_far_tail_to_eight_ulps()
    {
        const int n = 3000;
        Random random = Seeded();
        double[] x = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] y = [.. x.Select(v => 1 + (0.5 * v) + Draw(random) - 0.5)];

        OlsSummary fit = OrdinaryLeastSquares.Fit(x, y, 1, new OlsOptions { CovarianceType = CovarianceType.Hc1 });

        AssertPinned((0.5109141886164665, 0.00033669036965432956), fit.Coefficients[1], fit.StandardErrors[1]);
        Assert.Equal(1, fit.FNumeratorDegreesOfFreedom);
        AssertTail(5.9331924000478e-152, fit.FPValue);
    }

    /// <summary>2SLS of one endogenous regressor, robust: main misses by 130 and 52 ulps, and the row reads the same tail.</summary>
    [Theory]
    [InlineData(false, 0.0006535293714698954, 2.5973890377928464e-114)]
    [InlineData(true, 0.0006544019073463572, 2.3824347318249533e-98)]
    public void An_iv_model_test_of_one_coefficient_reads_its_far_tail_to_eight_ulps(bool debiased, double variance, double expected)
    {
        IvSummary fit = Iv(debiased);

        AssertPinned((0.5809201859702232, variance), fit.Coefficients[1], fit.StandardErrors[1]);
        AssertTail(expected, fit.ModelTest!.PValue);
        Assert.Equal(fit.PValues[1], fit.ModelTest.PValue);
    }

    /// <summary>
    /// Entity fixed effects, one slope, the model test under the unadjusted covariance, whose variance is held as the
    /// pinned value plus its low part, as the row's test above gives it: main misses by 131 and 17 ulps; the row agrees.
    /// </summary>
    [Theory]
    [InlineData(false, 0.0006793235555028597, 5.444342486071183e-77)]
    [InlineData(true, 0.0006803307068082753, 1.1928464722167414e-68)]
    public void A_panel_model_test_of_one_slope_reads_its_far_tail_to_eight_ulps(bool debiased, double variance, double expected)
    {
        const int entities = 150;
        const int periods = 10;
        const int n = entities * periods;
        Random random = Seeded();
        int[] entity = [.. Enumerable.Range(0, n).Select(i => i / periods)];
        int[] period = [.. Enumerable.Range(0, n).Select(i => i % periods)];
        double[] effects = [.. Enumerable.Range(0, entities).Select(_ => Draw(random))];
        double[] x = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] y = [.. x.Select((v, i) => effects[entity[i]] + (0.5 * v) + Draw(random) - 0.5)];

        PanelSummary fit = PanelRegression.FixedEffects(
            new PanelDesign(y, x, 1, entity, period), new PanelOptions { EntityEffects = true, Debiased = debiased });

        AssertPinned((0.4840499501577793, variance), fit.Coefficients[1], fit.StandardErrors[1]);
        AssertTail(expected, fit.RobustModelTest!.PValue);
        Assert.Equal(fit.PValues[1], fit.RobustModelTest.PValue);
    }

    /// <summary>
    /// The grid: each coefficient and variance, an even and an odd exponent, far operands, a subnormal variance and a
    /// quotient past the doubles either way, read normal and on 1, 5 and 2,998 degrees of freedom, against mpmath.
    /// </summary>
    [Theory]
    [InlineData(0.5109141886164665, 0.00033669036965432956, 1.2710346450233322e-170, 0.022853929736094562, 1.1185557344936924e-06, 5.9331924000478e-152)]
    [InlineData(-0.5109141886164665, 0.00033669036965432956, 1.2710346450233322e-170, 0.022853929736094562, 1.1185557344936924e-06, 5.9331924000478e-152)]
    [InlineData(0.5809201859702232, 0.0006535293714698954, 2.5973890377928464e-114, 0.027997296656664478, 3.068422334226515e-06, 1.326855234549379e-105)]
    [InlineData(3e150, 2.5e299, 1.9731752900753954e-09, 0.10513691342250686, 0.0018461382895940143, 2.2094835389094287e-09)]
    [InlineData(1e-160, 4.9e-321, 0.15317487262516996, 0.38883474406836116, 0.21254392841812758, 0.1532790406322481)]
    [InlineData(7e-160, 2.9989784702563665e-306, 0.9999996774838792, 0.9999997426693666, 0.9999996931153126, 0.9999996775107723)]
    [InlineData(1e200, 1e-100, 0.0, 6.366197723675814e-251, 0.0, 0.0)]
    [InlineData(1e-200, 1e100, 1.0, 1.0, 1.0, 1.0)]
    [InlineData(1e-300, 1e300, 1.0, 1.0, 1.0, 1.0)]
    [InlineData(2.0, 1.0, 0.04550026389635842, 0.2951672353008665, 0.10193947882985836, 0.04559032311991211)]
    public void One_restriction_reads_the_tail_of_its_coefficient_over_the_root(
        double coefficient, double variance, double normal, double one, double five, double many)
    {
        double statistic = coefficient * coefficient / variance;
        statistic = statistic > 0.0 && statistic <= double.MaxValue ? statistic : 1.0;

        AssertTail(normal, CoefficientTail.OneRestriction(coefficient, variance, statistic, student: false, 7)!.Value);
        AssertTail(one, CoefficientTail.OneRestriction(coefficient, variance, statistic, student: true, 1)!.Value);
        AssertTail(five, CoefficientTail.OneRestriction(coefficient, variance, statistic, student: true, 5)!.Value);
        AssertTail(many, CoefficientTail.OneRestriction(coefficient, variance, statistic, student: true, 2998)!.Value);
    }

    /// <summary>
    /// A square past the doubles, <c>|b|/√v = 1e155</c>, the debiased IV and panel tests on one and two degrees of freedom:
    /// the statistic is <c>+∞</c>, and the test still reads its row's tail, mpmath's at 80 digits, where it read
    /// <c>FisherSnedecorSf(∞) = 0</c>. No public fit of this branch's grid reached such a square, so it is held here.
    /// </summary>
    [Theory]
    [InlineData(1, 6.366197723675813e-156)]
    [InlineData(2, 1e-310)]
    public void A_square_past_the_doubles_reads_its_row_tail(int df, double expected)
    {
        double? pValue = CoefficientTail.OneRestriction(1e5, 1e-300, double.PositiveInfinity, student: true, df);

        Assert.Equal(CoefficientTail.TwoSided(1e5, 1e-300, student: true, df), pValue);
        AssertTail(expected, pValue!.Value);
    }

    /// <summary>
    /// A variance of −0, +0 or below zero reads the plain tail a row read before #1858, bit for bit: the normal's
    /// <c>2·Φ̄(|b/se|)</c>, 0 at a zero error of either sign, and Student's <c>min(1, 2·T̄(|b|/se))</c> (#1858).
    /// </summary>
    [Theory]
    [InlineData(0.5, "-0.0")]
    [InlineData(0.5, "0.0")]
    [InlineData(0.5, "-1.0")]
    [InlineData(-0.5, "-0.0")]
    [InlineData(0.0, "0.0")]
    public void A_row_whose_variance_is_not_positive_reads_the_plain_tail(double coefficient, string written)
    {
        double variance = double.Parse(written, System.Globalization.CultureInfo.InvariantCulture);
        double error = Math.Sqrt(variance);

        Assert.Equal(2.0 * Distributions.NormalSf(Math.Abs(coefficient / error)), CoefficientTail.TwoSided(coefficient, variance, student: false, 5));
        Assert.Equal(
            Math.Min(1.0, 2.0 * Distributions.StudentSf(Math.Abs(coefficient) / error, 5.0)),
            CoefficientTail.TwoSided(coefficient, variance, student: true, 5));
    }

    /// <summary>
    /// Entity fixed effects under the unadjusted covariance, the response scaled by powers of 2^(1/16) until RSS sits just
    /// below the largest double: there <c>(n/(n − extra − k))·RSS</c> overflows, each standard error is +∞ and each t
    /// is 0, while <c>RSS/(n − extra − k)</c> stays finite. The row reads main's 1 at that +∞ error, never a tail at the
    /// finite held variance that would contradict its t (#1858).
    /// </summary>
    [Fact]
    public void An_unadjusted_panel_whose_error_overflows_reads_its_t()
    {
        const int entities = 10;
        const int periods = 3;
        const int n = entities * periods;
        Random random = Seeded();
        int[] entity = [.. Enumerable.Range(0, n).Select(i => i / periods)];
        int[] period = [.. Enumerable.Range(0, n).Select(i => i % periods)];
        double[] x = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] noise = [.. x.Select(v => v + Draw(random) - 0.5)];
        int overflowed = 0;
        for (int step = 0; step < 256; step++)
        {
            double scale = Math.Pow(2.0, 500.0 + (step / 16.0));
            double[] y = [.. noise.Select(v => v * scale)];

            PanelSummary fit = PanelRegression.FixedEffects(new PanelDesign(y, x, 1, entity, period), new PanelOptions { EntityEffects = true });

            if (double.IsPositiveInfinity(fit.StandardErrors[0]) && !double.IsInfinity(fit.Coefficients[0]))
            {
                overflowed++;
                Assert.Equal(0.0, fit.TStatistics[0]);
                Assert.Equal(1.0, fit.PValues[0]);
            }
        }

        Assert.True(overflowed > 0, "no scale overflowed the standard error alone");
    }

    /// <summary>A zero, infinite or NaN coefficient, a variance not positive and finite, or a statistic zero, negative or NaN: the caller's tail stands.</summary>
    [Theory]
    [InlineData(0.0, 1.0, 1.0)]
    [InlineData(double.NaN, 1.0, 1.0)]
    [InlineData(double.PositiveInfinity, 1.0, 1.0)]
    [InlineData(double.NegativeInfinity, 1.0, 1.0)]
    [InlineData(1.0, 0.0, 1.0)]
    [InlineData(1.0, -1.0, 1.0)]
    [InlineData(1.0, double.NaN, 1.0)]
    [InlineData(1.0, double.PositiveInfinity, 1.0)]
    [InlineData(1.0, 1.0, 0.0)]
    [InlineData(1.0, 1.0, -1.0)]
    [InlineData(1.0, 1.0, double.NaN)]
    public void One_restriction_it_cannot_hold_leaves_the_caller_tail(double coefficient, double variance, double statistic)
    {
        Assert.Null(CoefficientTail.OneRestriction(coefficient, variance, statistic, student: false, 7));
        Assert.Null(CoefficientTail.OneRestriction(coefficient, variance, statistic, student: true, 7));
    }

    private static IvSummary Iv(bool debiased)
    {
        const int n = 1500;
        Random random = Seeded();
        double[] z = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] endogenous = [.. z.Select(v => v + (0.2 * (Draw(random) - 0.5)))];
        double[] y = [.. endogenous.Select(v => 1 + (0.6 * v) + Draw(random) - 0.5)];
        return InstrumentalVariables.TwoStageLeastSquares(new IvDesign(y, [], 0, endogenous, 1, z, 1), new IvOptions { Debiased = debiased });
    }

    private static void AssertPinned((double Coefficient, double Variance) pinned, double coefficient, double error)
    {
        Assert.Equal(pinned.Coefficient, coefficient);
        Assert.Equal(Math.Sqrt(pinned.Variance), error);
    }

    private static void AssertTail(double expected, double pValue) =>
        Assert.Equal(expected, pValue, 8.0 * (Math.BitIncrement(expected) - expected));

    // CA5394: a seeded Random draws reproducible test data; no security use.
#pragma warning disable CA5394
    private static Random Seeded() => new(1854);

    private static double Draw(Random random) => random.NextDouble();
#pragma warning restore CA5394
}
