using System.Text.Json;
using Lodestar.Stats.TimeSeries.Tests.Oracles;
using Xunit;

namespace Lodestar.Stats.TimeSeries.Tests;

/// <summary>
/// The final prediction error's <c>((T + m)/(T − m))^K</c>, the exact power of the given double rounded once for every K
/// (#1861): main kept <c>Math.Pow</c>'s bits where they were finite, which glibc's sets one ulp off on the first five
/// cases below, and its K chained products past them erred by up to 89 ulps over #1854's grid of 2,116 powers.
/// </summary>
public sealed class FinalPredictionFactorTests
{
    /// <summary>Each mantissa and exponent is Python's <c>Fraction(ratio)**power</c>, rounded once to nearest, ties to even.</summary>
    [Theory]
    [InlineData(41.0, 10, 1.4902145417830415, 53L)]
    [InlineData(1.0740740740740742, 10, 1.0216740007694953, 1L)]
    [InlineData(1.0930232558139534, 20, 1.4809079200946051, 2L)]
    [InlineData(2.6129032258064515, 50, 1.2164564105288487, 69L)]
    [InlineData(1.3255813953488371, 50, 1.2581142788561912, 20L)]
    [InlineData(3.0, 600, 1.969050937233332, 950L)]
    [InlineData(1.0001, 1000, 1.1051653926032206, 0L)]
    [InlineData(0.5, 3, 1.0, -3L)]
    [InlineData(-1.5, 3, -1.6875, 1L)]
    [InlineData(5e-324, 2, 1.0, -2148L)]
    [InlineData(1.75, 0, 1.0, 0L)]
    [InlineData(3.0, 660, 1.0535439329063434, 1046L)]
    [InlineData(2.990950226244344, 660, 1.147564621469622, 1043L)]
    [InlineData(5.0, 2000, 1.810251033812138, 4643L)]
    [InlineData(3.727272727272727, 1500, 1.1333386167048223, 2847L)]
    [InlineData(1e300, 7, 1.0345470533514889, 6976L)]
    [InlineData(1.5, 2000, 1.898686140082599, 1169L)]
    [InlineData(1.01, 80_000, 1.3411198456043019, 1148L)]
    public void The_factor_is_the_exact_power_rounded_once(double ratio, int power, double mantissa, long exponent)
    {
        Assert.Equal((mantissa, exponent), VectorAutoregression.Split(ratio, power));
    }

    /// <summary>
    /// Every case of <c>tests/oracles/stats_var_power.json</c>, Python's <c>Fraction(ratio) ** power</c> rounded once,
    /// bit for bit: 801 ratios <c>Fit</c> forms on 2 to 400 rows at powers to 40, the overflow boundary of those that
    /// leave the doubles by 4,000, and the five cases glibc's <c>pow</c> rounds wrong.
    /// </summary>
    [Fact]
    public void Every_corpus_power_is_the_exact_power_rounded_once()
    {
        using JsonDocument document = StatsCorpus.Load("stats_var_power.json");
        int replayed = 0;
        foreach (JsonElement frozen in document.RootElement.GetProperty("cases").EnumerateArray())
        {
            double ratio = frozen.GetProperty("ratio").GetDouble();
            int power = frozen.GetProperty("power").GetInt32();

            Assert.True(
                (frozen.GetProperty("mantissa").GetDouble(), frozen.GetProperty("exponent").GetInt64()) == VectorAutoregression.Split(ratio, power),
                $"{ratio:R}^{power}");
            replayed++;
        }

        Assert.Equal(801, replayed);
    }

    /// <summary>A zero or NaN ratio reads <c>Math.Pow</c>, exact there; a negative power, no count of variables, is refused.</summary>
    [Fact]
    public void A_zero_or_nan_ratio_reads_math_pow_and_a_negative_power_is_refused()
    {
        Assert.Equal((0.0, 0L), VectorAutoregression.Split(0.0, 3));
        Assert.Equal((1.0, 0L), VectorAutoregression.Split(0.0, 0));
        Assert.True(double.IsNegative(VectorAutoregression.Split(-0.0, 3).Mantissa));
        Assert.True(double.IsNaN(VectorAutoregression.Split(double.NaN, 3).Mantissa));
        Assert.Equal((1.0, 0L), VectorAutoregression.Split(double.NaN, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => VectorAutoregression.Split(2.0, -1));
    }

    /// <summary>Every ratio to the power 0 reads <c>(1, 0)</c>, an infinite one too, as <c>Math.Pow</c> and main read it.</summary>
    [Theory]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.NaN)]
    [InlineData(0.0)]
    [InlineData(5e-324)]
    [InlineData(3.0)]
    [InlineData(-3.0)]
    public void Every_ratio_to_the_power_zero_reads_one(double ratio)
    {
        Assert.Equal((1.0, 0L), VectorAutoregression.Split(ratio, 0));
    }

    /// <summary>
    /// A subnormal final prediction error is the exact <c>mantissa·factor·2^shift</c> rounded once: each case's product
    /// rounds to a subnormal tie, which the rounded product then breaks to even, one ulp from the exact rounding that
    /// Python's <c>Fraction</c> gives, in units of <c>2^-1074</c> (#1854).
    /// </summary>
    [Theory]
    [InlineData(1.848313649493012, 1.8306257123584004, -1026, 952390425227651L)]
    [InlineData(1.9438872189798793, 1.539999822348418, -1026, 842619541720315L)]
    [InlineData(1.1840504499728848, 1.953767636215966, -1026, 651152796975475L)]
    // The product rounds to 2 − 2^-52, the tie just below 2^-1022 at this shift; its error, below zero, says round down.
    [InlineData(1.1107439771810286, 1.8005949535516055, -1023, 4503599627370495L)]
    public void A_subnormal_final_prediction_error_is_rounded_once(double mantissa, double factor, int shift, long units)
    {
        Assert.Equal(units * double.Epsilon, VectorAutoregression.FinalPredictionError(mantissa, factor, shift));
    }

    /// <summary>Wherever the error is normal, or the product not finite, it is the rounded product scaled, as before.</summary>
    [Theory]
    [InlineData(1.848313649493012, 1.8306257123584004, -1000)]
    [InlineData(1.5, 1.25, 0)]
    [InlineData(0.0, 1.5, -1060)]
    [InlineData(1.5, double.PositiveInfinity, -10)]
    [InlineData(0.0, double.PositiveInfinity, -10)]
    [InlineData(double.NaN, 1.5, -10)]
    [InlineData(1.75, 1.75, 2000)]
    public void A_normal_final_prediction_error_keeps_the_scaled_product(double mantissa, double factor, int shift)
    {
        Assert.Equal(Math.ScaleB(mantissa * factor, shift), VectorAutoregression.FinalPredictionError(mantissa, factor, shift));
    }

    /// <summary>An infinite ratio reads an infinite factor, as main's chained products did, not the NaN of ∞·∞ − ∞.</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(660)]
    public void An_infinite_ratio_reads_an_infinite_factor(int power)
    {
        (double mantissa, _) = VectorAutoregression.Split(double.PositiveInfinity, power);

        Assert.Equal(double.PositiveInfinity, mantissa);
    }

    /// <summary>−∞ reads the sign the chained products gave it: +∞ to an even power, −∞ to an odd one.</summary>
    [Theory]
    [InlineData(1, double.NegativeInfinity)]
    [InlineData(2, double.PositiveInfinity)]
    [InlineData(3, double.NegativeInfinity)]
    [InlineData(660, double.PositiveInfinity)]
    public void A_negative_infinite_ratio_reads_the_chained_sign(int power, double expected)
    {
        (double mantissa, _) = VectorAutoregression.Split(double.NegativeInfinity, power);

        Assert.Equal(expected, mantissa);
    }
}
