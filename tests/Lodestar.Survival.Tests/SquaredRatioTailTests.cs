using Lodestar.Stats;
using Lodestar.Internal;
using Lodestar.Survival.Internal;
using Xunit;

namespace Lodestar.Survival.Tests;

/// <summary>The two-sided normal p-value of <c>a²/Πb</c>, held to eight ulps of the exact tail of the given doubles (#1854).</summary>
public sealed class SquaredRatioTailTests
{
    /// <summary>
    /// Each expected value is mpmath's at 60 digits, <c>a²/Πb</c> and <c>erfc(√(x/2))</c> of these very doubles; the
    /// first seven are the log-rank's shape, the next three Cox's, the last four operands far from one or subnormal.
    /// </summary>
    [Theory]
    [InlineData(6.184636663437632, new double[] { 16.999873936113072 }, 2.2500008413287422, 0.1336143298931543)]
    [InlineData(32.39920620796643, new double[] { 29.15853368749903 }, 36.00004630398702, 1.9731284010331636e-09)]
    [InlineData(59.37785001644866, new double[] { 24.484187865424296 }, 144.0002458711233, 3.552524473224037e-33)]
    [InlineData(80.05593582060894, new double[] { 16.022356218922543 }, 400.0006473794677, 5.5054614528270704e-89)]
    [InlineData(78.2509075236216, new double[] { 8.399455548805692 }, 729.0001706290393, 1.4777699482793667e-160)]
    [InlineData(169.33477630919322, new double[] { 26.330817766705334 }, 1089.000224821821, 8.121457413205031e-239)]
    [InlineData(45.66693466537877, new double[] { 1.5653720815040286 }, 1332.2512560261257, 1.1082484075789603e-291)]
    [InlineData(311.13267426139925, new double[] { 37.0, 0.7754188428668395, 0.7754188428668395, 483.47508762075273 }, 9.000004329496779, 0.00269978966737674)]
    [InlineData(7827.609185726377, new double[] { 37.0, 0.8566686055577991, 0.8566686055577991, 3610.360383953098 }, 625.0003869042165, 6.112208992441387e-138)]
    [InlineData(2380.758046520816, new double[] { 37.0, 0.6798047225947567, 0.6798047225947567, 270.5977211103075 }, 1225.0006192371532, 2.2491243667267883e-268)]
    [InlineData(-3e+150, new double[] { 2.5e+299 }, 36.0, 1.9731752900753954e-09)]
    [InlineData(7e-160, new double[] { 2.9989784702563665e-306 }, 1.6338896889717005e-13, 0.9999996774838792)]
    [InlineData(1e-160, new double[] { 4.9e-321 }, 2.040345295436599, 0.15317487262516996)]
    [InlineData(5.5e-320, new double[] { 3.0, 1e-160, 1e-160, 4e-321 }, 25.195604272480228, 5.180012810379277e-07)]
    public void The_tail_holds_eight_ulps_of_the_exact_ratio(double numerator, double[] factors, double statistic, double pValue)
    {
        (double actualStatistic, double actualPValue) = SquaredRatioTail.TwoSided(numerator, factors, double.NaN);

        Assert.Equal(statistic, actualStatistic, Ulps(statistic, 1.0));
        Assert.Equal(pValue, actualPValue, Ulps(pValue, 8.0));
    }

    /// <summary>A zero, infinite or NaN operand, or a factor below zero, reads the caller's statistic and its χ²₁ tail.</summary>
    [Theory]
    [InlineData(0.0, 1.0)]
    [InlineData(double.NaN, 1.0)]
    [InlineData(double.PositiveInfinity, 1.0)]
    [InlineData(1.0, 0.0)]
    [InlineData(1.0, -1.0)]
    [InlineData(1.0, double.NaN)]
    [InlineData(1.0, double.PositiveInfinity)]
    public void An_operand_it_cannot_hold_reads_the_plain_statistic(double numerator, double factor)
    {
        const double plain = 4.25;

        (double statistic, double pValue) = SquaredRatioTail.TwoSided(numerator, [factor], plain);

        Assert.Equal(plain, statistic);
        Assert.Equal(Distributions.ChiSquaredSf(plain, 1.0), pValue);
    }

    /// <summary>A root past <c>2^±400</c> reads the tail it rounds to, with the statistic its square, where the plain one is ∞/∞ or 0/0.</summary>
    [Theory]
    [InlineData(1e130, 1e-260, double.PositiveInfinity, 0.0)]
    [InlineData(1e-130, 1e260, 0.0, 1.0)]
    [InlineData(1e200, 1e-100, double.PositiveInfinity, 0.0)]
    [InlineData(1e-200, 1e100, 0.0, 1.0)]
    public void A_root_past_the_window_reads_its_rounded_tail(double numerator, double factor, double statistic, double pValue)
    {
        (double actualStatistic, double actualPValue) = SquaredRatioTail.TwoSided(numerator, [factor], double.NaN);

        Assert.Equal(statistic, actualStatistic);
        Assert.Equal(pValue, actualPValue);
    }

    /// <summary>
    /// <c>a²/(2b)</c> whose double-double quotient's high part is <c>2 − 2^-52</c>, scaled to the tie just below
    /// <c>2^-1022</c>: the low part's sign settles it, one way each, against <c>Fraction</c>'s exact rounding (#1854).
    /// </summary>
    [Theory]
    [InlineData(2.6539856429035374e-154, 1.5827878624810392, 4503599627370496L)]
    [InlineData(2.19832319859761e-154, 1.0859470725018152, 4503599627370495L)]
    public void A_statistic_on_the_subnormal_boundary_is_rounded_once(double numerator, double factor, long units)
    {
        (double statistic, double pValue) = SquaredRatioTail.TwoSided(numerator, [factor, 2.0], double.NaN);

        Assert.Equal(units * double.Epsilon, statistic);
        Assert.Equal(1.0, pValue);
    }

    /// <summary>
    /// 1,100 factors of 1.75 multiply past the doubles unless the product is brought back into <c>[1, 2)</c> each step;
    /// mpmath at 80 digits reads <c>a²/1.75^1100</c> as 9 and its tail as below.
    /// </summary>
    [Fact]
    public void Any_number_of_factors_stays_inside_the_doubles()
    {
        double[] factors = [.. Enumerable.Repeat(1.75, 1100)];

        (double statistic, double pValue) = SquaredRatioTail.TwoSided(1.4062030390342685e+134, factors, double.NaN);

        Assert.Equal(9.0, statistic, Ulps(9.0, 1.0));
        Assert.Equal(0.002699796063260189, pValue, Ulps(0.002699796063260189, 8.0));
    }

    /// <summary>
    /// A variance or error of −0, +0 or below zero, the numerator zero or not, on every path that cannot hold its
    /// quotient: each reads the plain formula its callers read before #1858, bit for bit, never a two-sided 2 (#1858).
    /// </summary>
    [Theory]
    [InlineData(0.5, "-0.0")]
    [InlineData(0.5, "0.0")]
    [InlineData(0.5, "-1.0")]
    [InlineData(-0.5, "-0.0")]
    [InlineData(0.0, "-0.0")]
    [InlineData(0.0, "0.0")]
    [InlineData(0.0, "-1.0")]
    public void A_variance_that_is_not_positive_reads_the_plain_formula(double numerator, string written)
    {
        double variance = double.Parse(written, System.Globalization.CultureInfo.InvariantCulture);
        double error = Math.Sqrt(variance);

        Assert.Equal(2.0 * Distributions.NormalSf(Math.Abs(numerator / error)), SquaredRatioTail.TwoSidedNormalOverRoot(numerator, variance, 0.0, error));
        Assert.Equal(Distributions.NormalSf(numerator / error), SquaredRatioTail.NormalUpperTailOverRoot(numerator, variance));
        Assert.Equal(Distributions.NormalSf(numerator / error), SquaredRatioTail.NormalUpperTailOverRoot(numerator, variance, 1e-30, error));
        Assert.Equal(
            Distributions.StudentSf(numerator / error, 5.0),
            SquaredRatioTail.UpperTailOverRoot(numerator, variance, 0.0, Math.Sqrt(variance), 5.0, static (x, d) => Distributions.StudentSf(x, d), static (x, d) => Distributions.StudentPdf(x, d)));
        Assert.Equal(
            Distributions.StudentSf(numerator / variance, 5.0),
            SquaredRatioTail.UpperTailOfQuotient(numerator, variance, 5.0, static (x, d) => Distributions.StudentSf(x, d), static (x, d) => Distributions.StudentPdf(x, d)));
        Assert.False(SquaredRatioTail.TwoSidedNormalOverRoot(numerator, variance, 0.0, error) > 1.0);
    }

    /// <summary>
    /// A subnormal variance has lost the bits holding its root would save: every root path reads the quotient over the
    /// standard error held past a double instead, as its callers read it before #1858.
    /// </summary>
    [Theory]
    [InlineData(1e-160, 4.9e-321)]
    [InlineData(9.013672501553654e-162, 1.6e-322)]
    [InlineData(-3e-162, 2e-310)]
    public void A_subnormal_variance_reads_the_quotient_over_its_error(double numerator, double variance)
    {
        double error = Math.Sqrt(variance);
        double z = numerator / error;

        Assert.Equal(SquaredRatioTail.TwoSided(numerator, [error, error], z * z).PValue, SquaredRatioTail.TwoSidedNormalOverRoot(numerator, variance, 0.0, error));
        Assert.Equal(
            SquaredRatioTail.UpperTailOfQuotient(numerator, error, 5.0, static (x, d) => Distributions.StudentSf(x, d), static (x, d) => Distributions.StudentPdf(x, d)),
            SquaredRatioTail.UpperTailOverRoot(numerator, variance, 0.0, Math.Sqrt(variance), 5.0, static (x, d) => Distributions.StudentSf(x, d), static (x, d) => Distributions.StudentPdf(x, d)));
    }

    /// <summary>
    /// A held variance that is positive beside a reported error that is not, zero, infinite or NaN: the error decides, as
    /// the caller's own arithmetic did, so the p-value never contradicts the reported statistic (#1858).
    /// </summary>
    [Theory]
    [InlineData("0.0")]
    [InlineData("-0.0")]
    [InlineData("Infinity")]
    [InlineData("NaN")]
    public void An_error_that_is_not_positive_and_finite_decides(string written)
    {
        double error = double.Parse(written, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(Distributions.NormalSf(0.5 / error), SquaredRatioTail.NormalUpperTailOverRoot(0.5, 0.5, 0.0, error));
        Assert.Equal(2.0 * Distributions.NormalSf(Math.Abs(0.5 / error)), SquaredRatioTail.TwoSidedNormalOverRoot(0.5, 0.5, 0.0, error));
    }

    /// <summary>
    /// A dispersion quotient that lands subnormal, RSS/df at 1e-318 beside a squared norm of 1e14, has lost bits no
    /// remainder restores: its low part reads NaN, and the tail the caller's standard error gives, as before #1858.
    /// </summary>
    [Fact]
    public void A_subnormal_dispersion_quotient_reads_the_caller_error()
    {
        (double high, double low) = SquaredRatioTail.HeldProduct(1e14, 1e-318, 3.0);
        double error = Math.Sqrt(high);
        double numerator = 20.0 * error;
        double z = numerator / error;

        Assert.True(double.IsNaN(low));
        Assert.Equal(SquaredRatioTail.TwoSided(numerator, [error, error], z * z).PValue, SquaredRatioTail.TwoSidedNormalOverRoot(numerator, high, low, error));
        Assert.Equal(
            SquaredRatioTail.UpperTailOfQuotient(numerator, error, 5.0, static (x, d) => Distributions.StudentSf(x, d), static (x, d) => Distributions.StudentPdf(x, d)),
            SquaredRatioTail.UpperTailOverRoot(numerator, high, low, error, 5.0, static (x, d) => Distributions.StudentSf(x, d), static (x, d) => Distributions.StudentPdf(x, d)));
    }

    private static double Ulps(double value, double count) => count * (Math.BitIncrement(Math.Abs(value)) - Math.Abs(value));
}
