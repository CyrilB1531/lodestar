using System.Globalization;

namespace Lodestar.Stats.TimeSeries.Internal;

/// <summary>The refusals the stationarity tests and the decomposition share.</summary>
internal static class SeriesChecks
{
    /// <summary>2⁻¹²⁸, the smallest largest magnitude a series is read at as given.</summary>
    private const double SmallestUnscaled = 2.938735877055719e-39;

    /// <summary>2¹²⁸, past which a series is read at unit scale.</summary>
    private const double LargestUnscaled = 3.402823669209385e+38;

    internal static void RefuseNonFinite(ReadOnlySpan<double> series)
    {
        for (int row = 0; row < series.Length; row++)
        {
            // double.IsFinite is not on netstandard2.0, so the two halves are asked separately.
            if (double.IsNaN(series[row]) || double.IsInfinity(series[row]))
            {
                throw new ArgumentException(
                    $"row {row} carries {series[row].ToString(CultureInfo.InvariantCulture)}, which the "
                    + "reference refuses too: a gapped series needs interpolating first.", nameof(series));
            }
        }
    }

    /// <summary>
    /// The power of two that brings the largest magnitude into <c>[1, 2)</c>, or <c>[2, 4)</c> past 2^1023, the series times it outside
    /// <c>[2⁻¹²⁸, 2¹²⁸)</c> or null inside, and the largest magnitude of what the caller then reads.
    /// </summary>
    /// <remarks>
    /// A power of two scales every value exactly, short of the subnormals, so a statistic invariant to the series' scale
    /// reads the same doubles at either scale wherever nothing it forms overflows or underflows: inside the range no
    /// square, sum of <c>n³</c> squares or ratio does, below 2³¹ points, and the copy, 8% of ADF at 200 points, is saved
    /// (#1779). Outside it the copy is read at unit scale: no difference overflows, nor a square underflows.
    /// </remarks>
    internal static (double[]? Scaled, double Factor, double Largest) UnitScale(ReadOnlySpan<double> series)
    {
        double largest = LargestMagnitude.Of(series);
        double factor = UnitFactor(largest);
        if (largest >= SmallestUnscaled && largest < LargestUnscaled)
        {
            return (null, factor, largest);
        }

        var scaled = new double[series.Length];
        for (int row = 0; row < series.Length; row++)
        {
            scaled[row] = series[row] * factor;
        }

        return (scaled, factor, largest * factor);
    }

    /// <summary>Per variable of a row-major series, the <c>k</c> that brings its largest magnitude into <c>[1, 2)</c>, or <c>[2, 4)</c> past 2^1023.</summary>
    /// <remarks>
    /// For the VAR, whose rank check sets a column of ones beside every variable's lags, which no range of scales spares
    /// (#1791). Up to 1074 for a variable whose values are all subnormal, which the caller lifts past 2^1023 itself.
    /// The series is finite, every caller having refused it otherwise.
    /// </remarks>
    internal static int[] UnitExponentsOf(ReadOnlySpan<double> series, int variableCount)
    {
        double[] largest = LargestMagnitude.PerVariable(series, variableCount);
        var exponents = new int[variableCount];
        for (int variable = 0; variable < variableCount; variable++)
        {
            exponents[variable] = UnitExponent(largest[variable]);
        }

        return exponents;
    }

    /// <summary>The power of two that brings <paramref name="largest"/> into <c>[1, 2)</c>, from 2^-1022 to 2^1023.</summary>
    /// <remarks>A subnormal stops short of unit scale at 2^1023, and a magnitude past 2^1023 lands in <c>[2, 4)</c>.</remarks>
    private static double UnitFactor(double largest) => BinaryScale.PowerOf(Math.Min(1023, UnitExponent(largest)));

    /// <summary>
    /// The <c>k</c> for which <c>2^k</c> brings <paramref name="largest"/> into <c>[1, 2)</c>: at least -1022, so a magnitude
    /// past 2^1023 lands in <c>[2, 4)</c>, keeping its values from 1 to 2 out of the subnormals, and 0 for zero.
    /// </summary>
    private static int UnitExponent(double largest) =>
        largest > 0.0 ? Math.Max(-1022, -BinaryScale.ExponentOf(largest)) : 0;

    internal static void RefuseConstant(ReadOnlySpan<double> series)
    {
        if (series.Length < 2)
        {
            throw new ArgumentException(
                $"a series of {series.Length} cannot be tested: two points are the minimum.", nameof(series));
        }

        // S1244: constant means exactly constant; a series that merely varies little is testable.
#pragma warning disable S1244
        for (int row = 1; row < series.Length; row++)
        {
            if (series[row] != series[0])
            {
                return;
            }
        }
#pragma warning restore S1244

        throw new ArgumentException(
            $"every value is {series[0].ToString(CultureInfo.InvariantCulture)}: a constant series has no "
            + "variance to test.", nameof(series));
    }

    /// <summary>Machine epsilon for <see cref="double"/>, which <see cref="double.Epsilon"/> is not.</summary>
    private const double MachineEpsilon = 2.220446049250313e-16;

    /// <summary>How many ulps of the largest observation a stored line's second difference may reach.</summary>
    /// <remarks>
    /// Four times the worst of 200 random <c>a + b·i</c> per length, which measured 1.4 to 2.2 ulps from
    /// 30 points to a million: a second difference reads three neighbours and sums nothing, so its floor
    /// does not grow with the series the way the line fit's residuals do (#1080).
    /// </remarks>
    private const double SecondDifferenceUlps = 8.0;

    /// <summary>Refuses a series that lies on one straight line, which leaves a regression only rounding.</summary>
    /// <param name="series">The observations, in time order.</param>
    /// <param name="lineResiduals">The same series less its least-squares line, from <see cref="LineFit.Residuals"/>.</param>
    /// <param name="scale">The series' largest magnitude, as <see cref="UnitScale"/> read it.</param>
    /// <param name="consequence">What a line costs this caller, completing the message after the colon.</param>
    /// <remarks>
    /// A line has to fail both tests. The residual root-mean-square against <c>n·ε</c> of the largest
    /// observation is the global one and cannot be tightened, because the line fit sums naively and a
    /// perfect line already leaves 1.05e4 ulps at a million points. The largest second difference against
    /// eight ulps is the local one and cannot stand alone, because second differences of <c>δ</c> still
    /// allow a bend of <c>δ·n²/8</c>. Both are written <c>&lt;=</c>, so the NaN residuals an overflowing
    /// fit leaves are answered rather than reported as a line (#1080).
    /// </remarks>
    /// <exception cref="ArgumentException"><paramref name="series"/> lies on one straight line.</exception>
    internal static void RefuseStraightLine(
        ReadOnlySpan<double> series, double[] lineResiduals, double scale, string consequence)
    {
        double sumOfSquares = 0.0;
        foreach (double residual in lineResiduals)
        {
            sumOfSquares += residual * residual;
        }

        double largestBend = 0.0;
        for (int row = 2; row < series.Length; row++)
        {
            largestBend = Math.Max(largestBend, Math.Abs(series[row] - (2.0 * series[row - 1]) + series[row - 2]));
        }

        if (Math.Sqrt(sumOfSquares / lineResiduals.Length) <= lineResiduals.Length * MachineEpsilon * scale
            && largestBend <= SecondDifferenceUlps * MachineEpsilon * scale)
        {
            throw new ArgumentException($"every value lies on one straight line: {consequence}", nameof(series));
        }
    }
}
