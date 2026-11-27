namespace Lodestar.Stats.TimeSeries.Internal;

/// <summary><c>value·2^exponent</c>, rounded once, which two multiplications by powers of two are not.</summary>
/// <remarks>
/// A product of two factors can leave the doubles on the way to a result inside them, as the VAR's estimates did with
/// variables at 2^600 and 2^-600 (#1791). <c>Math.ScaleB</c> on net10; on netstandard2.0, which lacks it, exact steps
/// to the result's exponent or to 2^-1022, whichever is higher, and then the one step that rounds.
/// </remarks>
internal static class BinaryScale
{
    /// <summary><paramref name="value"/> times <c>2^exponent</c>, rounded once.</summary>
    internal static double Of(double value, int exponent)
    {
#if NET
        return Math.ScaleB(value, exponent);
#else
        // S1244: zero, like ±∞ and NaN, has no exponent to step from and scales to itself.
#pragma warning disable S1244
        if (exponent == 0 || value == 0.0 || double.IsNaN(value) || double.IsInfinity(value))
#pragma warning restore S1244
        {
            return value;
        }

        // Clamped first: past ±2,200 every finite value is already ±∞ or ±0, and own + exponent cannot wrap.
        int own = ExponentOf(value);
        int target = own + Math.Max(-2200, Math.Min(2200, exponent));
        if (target > 1023)
        {
            return value > 0.0 ? double.PositiveInfinity : double.NegativeInfinity;
        }

        if (target < -1076)
        {
            return value > 0.0 ? 0.0 : -0.0;
        }

        int exact = Math.Max(target, -1022);
        return Steps(value, exact - own) * PowerOf(target - exact);
#endif
    }

    /// <summary>The <c>k</c> with <c>2^k ≤ |value| &lt; 2^(k+1)</c> for a finite value, and 0 for zero, which has none.</summary>
    internal static int ExponentOf(double value)
    {
        long bits = BitConverter.DoubleToInt64Bits(value) & long.MaxValue;
        if (bits == 0)
        {
            return 0;
        }

        int field = (int)(bits >> 52);
        return field == 0 ? ExponentOf(value * PowerOf(64)) - 64 : field - 1023;
    }

    /// <summary><c>2^exponent</c> for an exponent from -1022 to 1023, read off its bits.</summary>
    internal static double PowerOf(int exponent) => BitConverter.Int64BitsToDouble((long)(exponent + 1023) << 52);
#if !NET

    /// <summary>Steps of at most 2^±1000, each exact while the value moves toward a normal result.</summary>
    private static double Steps(double value, int exponent)
    {
        for (; exponent > 1000; exponent -= 1000)
        {
            value *= PowerOf(1000);
        }

        for (; exponent < -1000; exponent += 1000)
        {
            value *= PowerOf(-1000);
        }

        return value * PowerOf(exponent);
    }
#endif
}
