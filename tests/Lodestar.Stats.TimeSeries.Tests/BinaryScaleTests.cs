using Lodestar.Internal;
using Xunit;

namespace Lodestar.Stats.TimeSeries.Tests;

/// <summary>The once-rounded power-of-two scaling against <c>Math.ScaleB</c>, which the netstandard2.0 mirror needs.</summary>
public sealed class BinaryScaleTests
{
    [Fact]
    public void Every_value_scales_as_math_scaleb_scales_it()
    {
        // CA5394: a seeded Random draws reproducible test data; no security use.
#pragma warning disable CA5394
        var random = new Random(23);
        double[] edges = [0.0, -0.0, double.Epsilon, -double.Epsilon, 2.2250738585072014e-308, double.MaxValue, 1.0, 1.5, -3.0];
        int[] steps = [0, 1, -1, 52, -52, 1022, -1022, 1023, -1023, 1074, -1074, 1075, -1075, 1076, -1076, 2046, -2046, 2100, -2100, int.MaxValue, int.MinValue];
        for (int draw = 0; draw < 20_000; draw++)
        {
            bool edge = draw < edges.Length * steps.Length;
            double sign = random.Next(2) == 0 ? 1.0 : -1.0;
            double value = edge ? edges[draw / steps.Length] : sign * BitConverter.Int64BitsToDouble(random.NextInt64(0, 0x7FF0_0000_0000_0000L));
            int exponent = edge ? steps[draw % steps.Length] : random.Next(-2200, 2200);

            Assert.Equal(BitConverter.DoubleToInt64Bits(Math.ScaleB(value, exponent)), BitConverter.DoubleToInt64Bits(BinaryScale.Of(value, exponent)));
        }
#pragma warning restore CA5394
    }

    /// <summary>Fixed bits at the subnormal ties and the overflow edge, which hold the fallback without the framework.</summary>
    [Theory]
    [InlineData(1.0, -1074, 1L)]
    [InlineData(1.0, -1075, 0L)]
    [InlineData(1.5, -1075, 1L)]
    [InlineData(3.0, -1075, 2L)]
    [InlineData(1.0, -1076, 0L)]
    [InlineData(1.0, -1022, 0x0010_0000_0000_0000L)]
    [InlineData(1.0, 1023, 0x7FE0_0000_0000_0000L)]
    [InlineData(1.0, 1024, 0x7FF0_0000_0000_0000L)]
    [InlineData(double.Epsilon, 2097, 0x7FE0_0000_0000_0000L)]
    public void The_edges_round_to_fixed_bits(double value, int exponent, long bits) =>
        Assert.Equal(bits, BitConverter.DoubleToInt64Bits(BinaryScale.Of(value, exponent)));

    [Fact]
    public void Zero_has_exponent_zero_and_a_subnormal_its_own() =>
        Assert.Equal((0, 0, -1074, -1023), (BinaryScale.ExponentOf(0.0), BinaryScale.ExponentOf(-0.0),
            BinaryScale.ExponentOf(double.Epsilon), BinaryScale.ExponentOf(Math.ScaleB(1.0, -1023))));

    /// <summary>
    /// A sum whose high part lands on a subnormal tie at a shift of only −40, where half a subnormal ulp is itself a
    /// subnormal double: the low part's sign breaks it, against <c>Fraction</c>'s exact rounding, in units of 2^-1074 (#1854).
    /// </summary>
    [Theory]
    [InlineData(1, 1, 17179869185L)]
    [InlineData(1, -1, 17179869184L)]
    [InlineData(3, -1, 17179869185L)]
    [InlineData(3, 1, 17179869186L)]
    public void A_sum_on_a_subnormal_tie_rounds_once_at_a_short_shift(int units, int sign, long expected)
    {
        double high = Math.ScaleB(1.0 + (units * Math.ScaleB(1.0, -35)), -1000);
        double low = sign * Math.ScaleB(1.0, -1060);

        Assert.Equal(expected * double.Epsilon, BinaryScale.OfSum(high, low, -40));
    }

    /// <summary>Past ±2,200, where netstandard2.0's steps clamp, every finite sum scales to ±0 or ±∞, with no false tie.</summary>
    [Theory]
    [InlineData(1.5, 1e-17, -2300, 0.0)]
    [InlineData(1.5, -1e-17, 2300, double.PositiveInfinity)]
    [InlineData(-1.5, 1e-17, 2300, double.NegativeInfinity)]
    [InlineData(4.9e-324, 4.9e-324, -2201, 0.0)]
    [InlineData(1e300, 1e283, -2201, 0.0)]
    public void A_sum_past_the_clamp_scales_to_zero_or_infinity(double high, double low, int exponent, double expected)
    {
        Assert.Equal(expected, BinaryScale.OfSum(high, low, exponent));
    }

    /// <summary>
    /// A high part near the largest double, scaled into the smallest subnormals: scaled back, its rounding passes the
    /// largest double, so the tie is read at a quarter of its scale; the expected values are the exact sums rounded once,
    /// in units of 2^-1074 (#1854).
    /// </summary>
    [Theory]
    [InlineData(1.75, 1023, -1, -2098, 1L)]
    [InlineData(1.0, 1023, 1, -2098, 1L)]
    [InlineData(1.0, 1023, -1, -2098, 0L)]
    [InlineData(1.5, 1023, -1, -2097, 1L)]
    [InlineData(1.5, 1023, 1, -2097, 2L)]
    public void A_sum_near_the_largest_double_rounds_once_into_the_subnormals(
        double mantissa, int scale, int sign, int exponent, long expected)
    {
        double high = Math.ScaleB(mantissa, scale);
        double low = sign * Math.ScaleB(1.0, 900);

        Assert.Equal(expected * double.Epsilon, BinaryScale.OfSum(high, low, exponent));
    }
}
