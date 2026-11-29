using System.Numerics;
using Xunit;

namespace Lodestar.Stats.TimeSeries.Tests;

/// <summary>
/// The final prediction error's <c>((T + m)/(T − m))^K</c> past the doubles, the exact power of the given double rounded
/// once: main's K chained products erred by up to 89 ulps over #1854's grid of 2,116 such powers.
/// </summary>
public sealed class FinalPredictionFactorTests
{
    public static TheoryData<double, int> Powers => new()
    {
        { 3.0, 660 },
        { 1983.0 / 663.0, 660 },
        { 5000.0 / 1000.0, 2000 },
        { 4100.0 / 1100.0, 1500 },
        { 1.01, 80_000 },
        { 1e300, 7 },
        { 1.5, 2000 },
    };

    [Theory]
    [MemberData(nameof(Powers))]
    public void A_factor_past_the_doubles_is_the_exact_power_rounded_once(double ratio, int power)
    {
        Assert.True(double.IsInfinity(Math.Pow(ratio, power)), $"{ratio}^{power}");

        (double mantissa, long exponent) = VectorAutoregression.Split(ratio, power);
        (double expected, long expectedExponent, bool clear) = Exact(ratio, power);

        // The double-double power errs by about K·2^-104 before its last rounding, each squaring doubling what it
        // carries; a power farther than K·2^-100 from a midpoint must then round as the exact one does.
        Assert.True(clear, $"{ratio}^{power} lies too near a midpoint for equality to be owed");
        Assert.Equal(expectedExponent, exponent);
        Assert.Equal(expected, mantissa);
    }

    /// <summary>Where Math.Pow is finite its own bits are kept, moved apart exactly.</summary>
    [Theory]
    [InlineData(3.0, 600)]
    [InlineData(1.0001, 1000)]
    [InlineData(0.5, 3)]
    public void A_finite_factor_keeps_math_pow_bits(double ratio, int power)
    {
        (double mantissa, long exponent) = VectorAutoregression.Split(ratio, power);

        Assert.Equal(Math.Pow(ratio, power), Math.ScaleB(mantissa, (int)exponent));
        Assert.InRange(mantissa, 1.0, 2.0);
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

    /// <summary>
    /// <c>ratio^power</c> as <c>m·2^e</c>, <c>m</c> in <c>[1, 2)</c>: the integer power's top 53 bits, rounded once to
    /// nearest with ties to even over every bit below them, and a mantissa that rounds up to 2 renormalized; and
    /// whether the exact power lies farther than <c>K·2^-100</c>, relatively, from the nearest midpoint.
    /// </summary>
    private static (double Mantissa, long Exponent, bool Clear) Exact(double ratio, int power)
    {
        long bits = BitConverter.DoubleToInt64Bits(ratio);
        int field = (int)((bits >> 52) & 0x7FF);
        var significand = new BigInteger((bits & ((1L << 52) - 1)) | (1L << 52));
        long scale = (long)(field - 1075) * power;
        BigInteger whole = BigInteger.Pow(significand, power);
        long length = whole.GetBitLength();
        int shift = (int)(length - 53);
        BigInteger top = whole >> shift;
        BigInteger rest = whole - (top << shift);
        BigInteger half = BigInteger.One << (shift - 1);
        bool clear = BigInteger.Abs(rest - half) << 47 > new BigInteger(power) << shift;
        if (rest > half || (rest == half && !top.IsEven))
        {
            top += 1;
        }

        if (top == BigInteger.One << 53)
        {
            top >>= 1;
            length++;
        }

        return (Math.ScaleB((double)top, -52), length - 1 + scale, clear);
    }
}
