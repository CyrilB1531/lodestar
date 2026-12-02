using Lodestar.Stats;

namespace Lodestar.Internal;

/// <summary>Tails at a quotient held to some 106 bits, <c>tₕ + tₗ</c>, read as <c>survival(tₕ) − density(tₕ)·tₗ</c> (#1854).</summary>
/// <remarks>
/// A tail reads its argument's rounding about <c>t²</c>-fold. <see cref="TwoSided(double, ReadOnlySpan{double}, double)"/>:
/// <c>a²/Πb</c> and <c>2·Φ̄</c> of its root, a root past <c>2^±400</c> reading 0 or 1, a zero, infinite or NaN operand
/// or a negative factor the caller's statistic and its χ²₁ tail. <see cref="UpperTailOfQuotient{TState}"/> (<c>a/b</c>,
/// any law) and <c>UpperTailOverRoot</c> (<c>a/√b</c>, the root not rounded first), signed: a zero, infinite or NaN
/// numerator, a denominator not positive and finite, or a quotient outside the normal doubles reads the plain quotient's
/// tail; under a root, a subnormal variance reads the quotient over its rounded root, held, as before #1858.
/// </remarks>
internal static class SquaredRatioTail
{
    /// <summary>A root past this power of two either way has a tail that rounds to 0 (past about 38) or 1 (below 2^-54).</summary>
    private const int RootExponentLimit = 400;

    /// <summary>The statistic and its p-value.</summary>
    /// <param name="numerator">The <c>a</c> whose square is over the denominator.</param>
    /// <param name="factors">The denominator's factors, each read as given.</param>
    /// <param name="plain">The statistic as the caller computed it, read with its χ²₁ tail where the ratio cannot be held.</param>
    internal static (double Statistic, double PValue) TwoSided(double numerator, ReadOnlySpan<double> factors, double plain) =>
        TwoSided(numerator, factors, 0.0, plain);

    /// <summary>
    /// The statistic <c>a²/(b + bₗ)</c> and its p-value, the one factor a sum the caller formed as two doubles (#1858); a
    /// low part that is not finite, or beside a subnormal factor whose own low bits are gone, reads the factor alone.
    /// </summary>
    internal static (double Statistic, double PValue) TwoSided(double numerator, double factor, double factorLow, double plain)
    {
        Span<double> factors = stackalloc double[1];
        factors[0] = factor;
        bool usable = !double.IsNaN(factorLow) && !double.IsInfinity(factorLow) && factor >= DoubleLimits.SmallestNormal;
        return TwoSided(numerator, factors, usable ? factorLow : 0.0, plain);
    }

    private static (double Statistic, double PValue) TwoSided(
        double numerator, ReadOnlySpan<double> factors, double firstLow, double plain)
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
        for (int index = 0; index < factors.Length; index++)
        {
            double factor = factors[index];
            if (!IsPositiveFinite(factor))
            {
                return (plain, Distributions.ChiSquaredSf(plain, 1.0));
            }

            (double unit, int unitExponent) = Unit(factor);
            double product = high * unit;
            // The first factor's own low part, at its unit scale: the product before it is exactly one.
            double error = ExactProduct.ProductError(product, high, unit) + (low * unit)
                + (index == 0 ? BinaryScale.Of(firstLow, -unitExponent) : 0.0);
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

    /// <summary>
    /// <c>2·Φ̄(|numerator|/√(variance + varianceLow))</c>, a coefficient's two-sided normal p-value at the root of its
    /// variance, not at its rounded standard error (#1858). Where the variance cannot be held, subnormal or not positive,
    /// or <paramref name="error"/>, the standard error the caller reports, is not positive and finite, the decision the
    /// caller's own arithmetic took: <see cref="TwoSidedOverError"/> at that error, bit for bit what the summaries read
    /// before; a zero error of either sign reads 0 beside a non-zero numerator and NaN beside a zero one.
    /// </summary>
    internal static double TwoSidedNormalOverRoot(double numerator, double variance, double varianceLow, double error) =>
        IsPositiveFinite(error) && TryHold(Math.Abs(numerator), variance, varianceLow, root: true, out double high, out double low)
            ? 2.0 * (Distributions.NormalSf(high) - (Distributions.NormalPdf(high) * low))
            : TwoSidedOverError(numerator, error);

    /// <summary>
    /// <c>2·Φ̄(|numerator|/error)</c>, the ratio held past a double: what the summaries read before #1858, and still read
    /// where the variance cannot be held; a zero, infinite or NaN numerator, or an error that is not positive and finite,
    /// reads the plain <c>2·NormalSf(|numerator/error|)</c>.
    /// </summary>
    private static double TwoSidedOverError(double numerator, double error)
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
        return TryHold(numerator, error, 0.0, root: false, out double high, out double low)
            ? survival(high, state) - (density(high, state) * low)
            : survival(plain, state);
    }

    /// <summary>
    /// The normal upper tail at <c>numerator/√variance</c>, the quotient held past a double; where it cannot be, the tail
    /// at <c>numerator / Math.Sqrt(variance)</c>, as <see cref="UpperTailOfQuotient{TState}"/> reads it.
    /// </summary>
    internal static double NormalUpperTailOverRoot(double numerator, double variance) =>
        NormalUpperTailOverRoot(numerator, variance, 0.0, Math.Sqrt(variance));

    /// <summary>
    /// The normal upper tail at <c>numerator/√(variance + varianceLow)</c>, a variance held as two doubles; where it cannot
    /// be held, the tail at <c>numerator/error</c>, <paramref name="error"/> the root the caller read.
    /// </summary>
    internal static double NormalUpperTailOverRoot(double numerator, double variance, double varianceLow, double error) =>
        UpperTailOverRoot(
            numerator, variance, varianceLow, error, 0,
            static (x, _) => Distributions.NormalSf(x), static (x, _) => Distributions.NormalPdf(x));

    /// <summary>
    /// <c>survival(numerator/√(variance + varianceLow))</c>, a variance held as two doubles where its caller formed it as a
    /// product or a sum, so that rounding is not amplified either. A variance that cannot be held, subnormal or not
    /// positive, or an <paramref name="error"/> the caller reports that is not positive and finite, reads
    /// <see cref="UpperTailOfQuotient{TState}"/> at that error, as the callers read it before #1858.
    /// </summary>
    internal static double UpperTailOverRoot<TState>(
        double numerator, double variance, double varianceLow, double error, TState state,
        Func<double, TState, double> survival, Func<double, TState, double> density) =>
        IsPositiveFinite(error) && TryHold(numerator, variance, varianceLow, root: true, out double high, out double low)
            ? survival(high, state) - (density(high, state) * low)
            : UpperTailOfQuotient(numerator, error, state, survival, density);

    /// <summary>
    /// <c>numerator/denominator</c>, or <c>numerator/√(denominator + denominatorLow)</c> where <paramref name="root"/>, as
    /// <c>high + low</c> to some 106 bits, signed as the numerator; false for a zero, infinite or NaN numerator, a
    /// denominator that is not positive and finite, a low part that is not finite, a subnormal variance under a root, or a
    /// quotient outside the normal doubles.
    /// </summary>
    private static bool TryHold(
        double numerator, double denominator, double denominatorLow, bool root, out double high, out double low)
    {
        high = 0.0;
        low = 0.0;
        double magnitude = Math.Abs(numerator);
        if (!IsPositiveFinite(magnitude) || !IsPositiveFinite(denominator) || double.IsNaN(denominatorLow)
            || double.IsInfinity(denominatorLow))
        {
            return false;
        }

        // A subnormal variance has lost its low bits, and its low part with them, past what holding the root can save:
        // its callers read the quotient over the standard error instead, as before #1858.
        if (root && denominator < DoubleLimits.SmallestNormal)
        {
            return false;
        }

        (double top, int topExponent) = Unit(magnitude);
        (double bottom, int bottomExponent) = Unit(denominator);
        double bottomLow = 0.0;
        if (root)
        {
            double squareLow = BinaryScale.Of(denominatorLow, -bottomExponent);
            // An even exponent, so the root's is whole: the mantissa in [1, 4), its root in [1, 2).
            if ((bottomExponent & 1) != 0)
            {
                bottom *= 2.0;
                squareLow *= 2.0;
                bottomExponent--;
            }

            double square = bottom;
            bottom = Math.Sqrt(square);
            bottomLow = (ExactProduct.Residual(square, bottom, bottom) + squareLow) / (2.0 * bottom);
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

    /// <summary>
    /// <c>factor·dividend/divisor</c> as <c>high + low</c> to some 106 bits, the quotient's remainder exact by the fused
    /// residual: a variance a fit forms as a fixed term times a dispersion, a sum over its degrees of freedom (#1858). A
    /// subnormal quotient reads a NaN low part, so the tails read the caller's standard error instead.
    /// </summary>
    internal static (double High, double Low) HeldProduct(double factor, double dividend, double divisor)
    {
        double quotient = dividend / divisor;
        if (Math.Abs(quotient) > 0.0 && Math.Abs(quotient) < DoubleLimits.SmallestNormal)
        {
            // A subnormal quotient has lost bits no remainder restores: a NaN low part sends the tail to the caller's
            // standard error, as before #1858.
            return (factor * quotient, double.NaN);
        }

        double remainder = ExactProduct.Residual(dividend, quotient, divisor) / divisor;
        double product = factor * quotient;
        double error = ExactProduct.ProductError(product, factor, quotient) + (factor * remainder);
        double high = product + error;
        return (high, error - (high - product));
    }

    /// <summary>
    /// <c>left/leftRoot² + right/rightRoot²</c> as <c>high + low</c> to some 106 bits: the delta-method variance the
    /// fixed-time comparisons sum, each square and quotient and the sum held past a double (#1858).
    /// </summary>
    internal static (double High, double Low) SumOverSquares(double left, double leftRoot, double right, double rightRoot)
    {
        (double leftHigh, double leftLow) = OverSquare(left, leftRoot);
        (double rightHigh, double rightLow) = OverSquare(right, rightRoot);
        double sum = leftHigh + rightHigh;
        double back = sum - leftHigh;
        double error = (leftHigh - (sum - back)) + (rightHigh - back) + leftLow + rightLow;
        double high = sum + error;
        return (high, error - (high - sum));
    }

    /// <summary><c>value/root²</c> to some 106 bits, the square's error and the quotient's remainder exact.</summary>
    private static (double High, double Low) OverSquare(double value, double root)
    {
        double square = root * root;
        double squareLow = ExactProduct.ProductError(square, root, root);
        double quotient = value / square;
        double remainder = ExactProduct.Residual(value, quotient, square) - (quotient * squareLow);
        return (quotient, remainder / square);
    }

    private static bool IsPositiveFinite(double value) => value > 0.0 && value <= double.MaxValue;

    /// <summary>A positive finite value as <c>m·2^e</c>, <c>m</c> in <c>[1, 2)</c>, exactly.</summary>
    private static (double Mantissa, int Exponent) Unit(double value)
    {
        int exponent = BinaryScale.ExponentOf(value);
        return (BinaryScale.Of(value, -exponent), exponent);
    }
}
