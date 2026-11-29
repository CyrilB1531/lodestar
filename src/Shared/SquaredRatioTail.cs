using Lodestar.Stats;

namespace Lodestar.Internal;

/// <summary>Tails at a quotient held to some 106 bits, <c>tₕ + tₗ</c>, read as <c>survival(tₕ) − density(tₕ)·tₗ</c> (#1854).</summary>
/// <remarks>
/// A tail reads its argument's rounding about <c>t²</c>-fold. <see cref="TwoSided(double, ReadOnlySpan{double}, double)"/>:
/// <c>a²/Πb</c> and <c>2·Φ̄</c> of its root, a root past <c>2^±400</c> reading 0 or 1, a zero, infinite or NaN operand
/// or a negative factor the caller's statistic and its χ²₁ tail. <see cref="UpperTailOfQuotient{TState}"/> (<c>a/b</c>,
/// any law) and <see cref="NormalUpperTailOverRoot"/> (<c>a/√b</c>), signed: a zero, infinite or NaN numerator, a
/// denominator not positive and finite, or a quotient outside the normal doubles reads the plain quotient's tail.
/// </remarks>
internal static class SquaredRatioTail
{
    /// <summary>A root past this power of two either way has a tail that rounds to 0 (past about 38) or 1 (below 2^-54).</summary>
    private const int RootExponentLimit = 400;

    /// <summary>The statistic and its p-value.</summary>
    /// <param name="numerator">The <c>a</c> whose square is over the denominator.</param>
    /// <param name="factors">The denominator's factors, each read as given.</param>
    /// <param name="plain">The statistic as the caller computed it, read with its χ²₁ tail where the ratio cannot be held.</param>
    internal static (double Statistic, double PValue) TwoSided(double numerator, ReadOnlySpan<double> factors, double plain)
    {
        if (!IsPositiveFinite(Math.Abs(numerator)))
        {
            return (plain, Distributions.ChiSquaredSf(plain, 1.0));
        }

        (double top, int topExponent) = Unit(Math.Abs(numerator));
        double squareHigh = top * top;
        double squareLow = ExactProduct.ProductError(squareHigh, top, top);
        double high = 1.0;
        double low = 0.0;
        long exponent = 2L * topExponent;
        foreach (double factor in factors)
        {
            if (!IsPositiveFinite(factor))
            {
                return (plain, Distributions.ChiSquaredSf(plain, 1.0));
            }

            (double unit, int unitExponent) = Unit(factor);
            double product = high * unit;
            double error = ExactProduct.ProductError(product, high, unit) + (low * unit);
            high = product + error;
            low = error - (high - product);
            exponent -= unitExponent;
            if (high >= 2.0)
            {
                // Back into [1, 2), exactly, so any number of factors stays inside the doubles.
                high *= 0.5;
                low *= 0.5;
                exponent--;
            }
        }

        // The quotient of the two double-doubles, its remainder exact by the fused residual.
        double ratioHigh = squareHigh / high;
        double remainder = ExactProduct.Residual(squareHigh, ratioHigh, high) + squareLow - (ratioHigh * low);
        double ratioLow = remainder / high;
        if ((exponent & 1L) != 0)
        {
            ratioHigh *= 2.0;
            ratioLow *= 2.0;
            exponent--;
        }

        long half = exponent / 2;
        if (half < -RootExponentLimit || half > RootExponentLimit)
        {
            // Renormalized first: OfSum reads a low part within half an ulp of its high one.
            double sum = ratioHigh + ratioLow;
            double rest = ratioLow - (sum - ratioHigh);
            int clamped = (int)Math.Max(-2200L, Math.Min(2200L, exponent));
            return (BinaryScale.OfSum(sum, rest, clamped), half > 0 ? 0.0 : 1.0);
        }

        double rootHigh = Math.Sqrt(ratioHigh);
        double rootLow = (ExactProduct.Residual(ratioHigh, rootHigh, rootHigh) + ratioLow) / (2.0 * rootHigh);
        double scale = BinaryScale.PowerOf((int)half);
        double z = rootHigh * scale;
        double zLow = rootLow * scale;
        double statistic = (ratioHigh + ratioLow) * scale * scale;
        return (statistic, 2.0 * (Distributions.NormalSf(z) - (Distributions.NormalPdf(z) * zLow)));
    }

    /// <summary>The statistic <c>a²/b</c> and its p-value, one factor and no array.</summary>
    internal static (double Statistic, double PValue) TwoSided(double numerator, double factor, double plain)
    {
        Span<double> factors = stackalloc double[1];
        factors[0] = factor;
        return TwoSided(numerator, factors, plain);
    }

    /// <summary>Whether <see cref="TwoSided(double, double, double)"/> holds <c>a²/b</c> rather than read the caller's statistic.</summary>
    internal static bool CanHold(double numerator, double factor) => IsPositiveFinite(Math.Abs(numerator)) && IsPositiveFinite(factor);

    /// <summary><c>2·Φ̄(|numerator|/error)</c>, a coefficient's two-sided normal p-value, its ratio held past a double.</summary>
    /// <remarks>
    /// A zero, infinite or NaN numerator, or an error that is not positive and finite, reads the plain
    /// <c>2·NormalSf(|numerator/error|)</c>, bit for bit what a summary read before #1854.
    /// </remarks>
    internal static double TwoSidedOverError(double numerator, double error)
    {
        double z = numerator / error;
        if (!IsPositiveFinite(Math.Abs(numerator)) || !IsPositiveFinite(error))
        {
            return 2.0 * Distributions.NormalSf(Math.Abs(z));
        }

        Span<double> factors = stackalloc double[2];
        factors[0] = error;
        factors[1] = error;
        return TwoSided(numerator, factors, z * z).PValue;
    }

    /// <summary>
    /// <c>survival(numerator/error)</c>, the quotient held past a double and the tail read to first order,
    /// <c>survival(tₕ) − density(tₕ)·tₗ</c>, as the normal one is above: Student's tail amplifies a quotient's rounding
    /// about <c>(df + 1)·t²/(df + t²)</c>-fold (#1854). <paramref name="state"/>, the degrees of freedom say, reaches
    /// both laws, so a caller passes static lambdas and allocates nothing.
    /// </summary>
    /// <remarks>
    /// A zero, infinite or NaN numerator, an error that is not positive and finite, or a quotient past the normal
    /// doubles reads the plain <c>survival(numerator/error)</c>, bit for bit what the callers read before.
    /// </remarks>
    internal static double UpperTailOfQuotient<TState>(
        double numerator, double error, TState state, Func<double, TState, double> survival, Func<double, TState, double> density)
    {
        double plain = numerator / error;
        return TryHold(numerator, error, root: false, out double high, out double low)
            ? survival(high, state) - (density(high, state) * low)
            : survival(plain, state);
    }

    /// <summary>
    /// The normal upper tail at <c>numerator/√variance</c>, the quotient held past a double; where it cannot be, the plain
    /// <c>NormalSf(numerator / Math.Sqrt(variance))</c>, bit for bit what the rank tests read before #1854.
    /// </summary>
    internal static double NormalUpperTailOverRoot(double numerator, double variance) =>
        TryHold(numerator, variance, root: true, out double high, out double low)
            ? Distributions.NormalSf(high) - (Distributions.NormalPdf(high) * low)
            : Distributions.NormalSf(numerator / Math.Sqrt(variance));

    /// <summary>
    /// <c>numerator/denominator</c>, or <c>numerator/√denominator</c> where <paramref name="root"/>, as <c>high + low</c>
    /// to some 106 bits, signed as the numerator; false for a zero, infinite or NaN numerator, a denominator that is not
    /// positive and finite, or a quotient outside the normal doubles.
    /// </summary>
    private static bool TryHold(double numerator, double denominator, bool root, out double high, out double low)
    {
        high = 0.0;
        low = 0.0;
        double magnitude = Math.Abs(numerator);
        if (!IsPositiveFinite(magnitude) || !IsPositiveFinite(denominator))
        {
            return false;
        }

        (double top, int topExponent) = Unit(magnitude);
        (double bottom, int bottomExponent) = Unit(denominator);
        double bottomLow = 0.0;
        if (root)
        {
            // An even exponent, so the root's is whole: the mantissa in [1, 4), its root in [1, 2).
            if ((bottomExponent & 1) != 0)
            {
                bottom *= 2.0;
                bottomExponent--;
            }

            double square = bottom;
            bottom = Math.Sqrt(square);
            bottomLow = ExactProduct.Residual(square, bottom, bottom) / (2.0 * bottom);
            bottomExponent /= 2;
        }

        double quotient = top / bottom;
        double rest = (ExactProduct.Residual(top, quotient, bottom) - (quotient * bottomLow)) / bottom;
        int exponent = topExponent - bottomExponent;
        high = BinaryScale.Of(quotient, exponent);
        if (!(high >= DoubleLimits.SmallestNormal) || double.IsInfinity(high))
        {
            return false;
        }

        low = BinaryScale.Of(rest, exponent);
        if (numerator < 0.0)
        {
            high = -high;
            low = -low;
        }

        return true;
    }

    private static bool IsPositiveFinite(double value) => value > 0.0 && value <= double.MaxValue;

    /// <summary>A positive finite value as <c>m·2^e</c>, <c>m</c> in <c>[1, 2)</c>, exactly.</summary>
    private static (double Mantissa, int Exponent) Unit(double value)
    {
        int exponent = BinaryScale.ExponentOf(value);
        return (BinaryScale.Of(value, -exponent), exponent);
    }
}
