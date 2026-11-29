namespace Lodestar.Internal;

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

    /// <summary>
    /// <c>(high + low)·2^exponent</c>, <paramref name="low"/> at most half an ulp of <paramref name="high"/>, rounded once.
    /// </summary>
    /// <remarks>
    /// <see cref="Of"/> of <paramref name="high"/> alone rounds twice into the subnormals, <paramref name="high"/> being a
    /// rounding already: where it lands on a subnormal tie, <paramref name="low"/>'s sign is what breaks it (#1854).
    /// Any exponent and any finite <paramref name="high"/> are taken: past ±2,200 every finite value scales to ±0 or ±∞,
    /// and the tie is read at a quarter of <paramref name="high"/>'s scale where it exceeds one, so nothing overflows.
    /// </remarks>
    internal static double OfSum(double high, double low, int exponent)
    {
        double rounded = Of(high, exponent);
        // S1244: an exact zero low part leaves high's rounding the only one.
#pragma warning disable S1244
        if (low == 0.0 || double.IsNaN(rounded) || double.IsInfinity(rounded) || Math.Abs(rounded) > DoubleLimits.SmallestNormal
            || exponent < -2200 || exponent > 2200)
#pragma warning restore S1244
        {
            return rounded;
        }

        // Exact: what the subnormal rounding dropped, against half a subnormal ulp, at high's scale or a quarter of it,
        // since a rounding up near the largest double scales back past it (OfSum(1.75·2^1023, −ε, −2098)).
        int quarter = Math.Abs(high) > 1.0 ? 2 : 0;
        double rest = Of(high, -quarter) - Of(rounded, -exponent - quarter);
        double half = Of(double.Epsilon, -exponent - quarter) * 0.5;
        // S1244: a tie is the exact half, and any other value is not one, however near.
#pragma warning disable S1244
        bool tie = half > 0.0 && half <= double.MaxValue && Math.Abs(rest) == half;
#pragma warning restore S1244
        if (!tie || (rest > 0.0) != (low > 0.0))
        {
            return rounded;
        }

        double step = rest > 0.0 ? double.Epsilon : -double.Epsilon;
        return rounded + step;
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
