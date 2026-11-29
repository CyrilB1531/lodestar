using Lodestar.Stats.TimeSeries.Internal;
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
}
