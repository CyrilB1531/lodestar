using System.Globalization;
using System.Numerics;
using Lodestar.Stats.Regression;
using Lodestar.Stats.TimeSeries.Internal;

namespace Lodestar.Stats.TimeSeries;

/// <summary>
/// A vector autoregression with the inference table on top of it, at <c>statsmodels.tsa.api.VAR</c> parity.
/// </summary>
/// <remarks>
/// Several series that move together, each explained by every series' own past. The fit is least squares equation by
/// equation on the stacked lags — <see cref="OrdinaryLeastSquares.Estimate"/>'s arithmetic per equation, over one shared QR.
/// That a VAR is least squares is why <see href="https://github.com/CyrilB1531/lodestar/blob/main/docs/decisions/0004-what-is-written-here-and-what-is-delegated.md">decision 0004</see>
/// records it as writable, unlike the likelihood-fitted models beside it, and <see href="https://github.com/CyrilB1531/lodestar/blob/main/docs/decisions/0011-vector-autoregression-instrumental-variables-and-panel-regression-are-written-here.md">decision 0011</see>
/// records it as written here.
/// </remarks>
public static class VectorAutoregression
{
    /// <summary>Fits a VAR of the given lag order and reports what a summary table holds.</summary>
    /// <param name="series">The observations, row-major in time: <paramref name="variableCount"/> values each, oldest first.</param>
    /// <param name="variableCount">How many variables each observation carries; at least two.</param>
    /// <param name="lagOrder">How many lags enter each equation; at least one.</param>
    /// <param name="options">The deterministic terms, a constant or none, or null for the reference's default of a constant.</param>
    /// <returns>The coefficients per equation with their errors, t statistics and p-values, the residual covariances, and the criteria.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="variableCount"/> is below two, <paramref name="lagOrder"/> is below one, or <paramref name="options"/> asks for a trend other than a constant or none.</exception>
    /// <exception cref="ArgumentException"><paramref name="series"/> is not a whole number of observations, holds a non-finite value, leaves no residual degree of freedom after the lags are taken, gives a lagged design with a column collinear with the columns before it, or gives one, usable rows by parameters, of more cells than one array holds.</exception>
    /// <remarks>
    /// The p-values read the normal, as the reference's do, and no intervals are reported because the reference
    /// publishes none for this model.
    /// </remarks>
    public static VarSummary Fit(
        ReadOnlySpan<double> series,
        int variableCount,
        int lagOrder,
        VarOptions? options = null)
    {
        Guard.NotLessThan(variableCount, 2);
        Guard.NotLessThan(lagOrder, 1);
        VarOptions settings = options ?? new VarOptions();
        int observations = Observations(series, variableCount);
        bool withIntercept = settings.Trend switch
        {
            TrendTerms.Constant => true,
            TrendTerms.None => false,
            _ => throw new ArgumentOutOfRangeException(
                nameof(options), settings.Trend, "A vector autoregression is fitted with a constant or with none."),
        };
        int usable = observations - lagOrder;
        // In long: variableCount × lagOrder wrapped negative and passed this check (#1614).
        long counted = (withIntercept ? 1 : 0) + ((long)variableCount * lagOrder);
        if (usable - counted < 1)
        {
            throw new ArgumentException(
                $"{observations} observations of {variableCount} variables at lag {lagOrder} leave {usable} usable rows "
                + $"for {counted} parameters per equation, and every standard error here divides by their difference.",
                nameof(series));
        }

        int parameters = (int)counted;

        // The stacked design, usable rows by parameters, refused past one array rather than wrapped (#1614).
        _ = TableLength.Of(usable, parameters, nameof(series));
        // Each variable read at unit scale: the rank check sets the constant's ones beside the lags, so a series at 2^52
        // was called collinear (#1791); a power of two per column moves no estimate's bit, short of the subnormals.
        int[] exponents = SeriesChecks.UnitExponentsOf(series, variableCount);
        double[] design = LagDesign.Stack(
            SubnormalLifted(series, exponents), variableCount, lagOrder, withIntercept, Factors(exponents), out double[][] responses);
        var coefficients = new double[variableCount][];
        var errors = new double[variableCount][];
        var residuals = new double[variableCount][];
        var sums = new double[variableCount];

        // Every equation shares the design, so one QR and one inverse of R serve them all.
        var reflections = new SharedReflections(design, parameters, withIntercept: false, responses);
        reflections.ReflectThrough(parameters);
        double[] inverse = reflections.RequireFullRank(parameters, nameof(series));
        double[] squaredNorms = SharedReflections.SquaredNorms(inverse, parameters);
        for (int equation = 0; equation < variableCount; equation++)
        {
            double residualSumOfSquares = reflections.ResidualSumOfSquares(equation, parameters);
            (coefficients[equation], errors[equation]) = reflections.Estimates(
                equation, parameters, inverse, squaredNorms, residualSumOfSquares);
            sums[equation] = residualSumOfSquares;
            residuals[equation] = Residuals(design, responses[equation], coefficients[equation], parameters);
        }

        return Tabulate(
            new VarFit(coefficients, errors, squaredNorms, sums, reflections.ResidualCount(parameters), residuals, usable, parameters, exponents), lagOrder, withIntercept);
    }

    /// <summary>
    /// What the table is read from: the per-equation estimates, errors and residual rows at unit scale, the squared norms,
    /// residual sums of squares and their divisor whose product and quotient are the errors' squares, the two counts they
    /// share, and the exponent of the power of two each variable was read times.
    /// </summary>
    private sealed record VarFit(
        double[][] Estimates, double[][] Errors, double[] SquaredNorms, double[] ResidualSums, int ResidualCount,
        double[][] Rows, int Usable, int Parameters, int[] Exponents);

    /// <summary>Each variable's power of two, from 2^-1022 to 2^1023, the rest of a subnormal variable's lift taken by <see cref="SubnormalLifted"/>.</summary>
    private static double[] Factors(int[] exponents) => [.. exponents.Select(exponent => BinaryScale.PowerOf(Math.Min(exponent, 1023)))];

    /// <summary>
    /// The series, or a copy whose variables with a largest magnitude below 2^-1023 are lifted by the part of their power
    /// past 2^1023, exactly, so that <see cref="Factors"/> brings them to unit scale as well.
    /// </summary>
    private static ReadOnlySpan<double> SubnormalLifted(ReadOnlySpan<double> series, int[] exponents)
    {
        if (exponents.All(exponent => exponent <= 1023))
        {
            return series;
        }

        double[] lifted = series.ToArray();
        for (int at = 0; at < lifted.Length; at++)
        {
            int rest = exponents[at % exponents.Length] - 1023;
            if (rest > 0)
            {
                lifted[at] = BinaryScale.Of(lifted[at], rest);
            }
        }

        return lifted;
    }

    private static int Observations(ReadOnlySpan<double> series, int variableCount)
    {
        if (series.Length == 0 || series.Length % variableCount != 0)
        {
            throw new ArgumentException(
                $"series holds {series.Length} values, which is not a whole number of observations of {variableCount} variables.",
                nameof(series));
        }

        for (int i = 0; i < series.Length; i++)
        {
            if (double.IsNaN(series[i]) || double.IsInfinity(series[i]))
            {
                throw new ArgumentException(
                    $"series[{i}] is {series[i].ToString(CultureInfo.InvariantCulture)}, and a fit reads every observation.", nameof(series));
            }
        }

        return series.Length / variableCount;
    }

    private static double[] Residuals(double[] design, double[] response, double[] coefficients, int parameters)
    {
        var residuals = new double[response.Length];
        for (int row = 0; row < response.Length; row++)
        {
            double fitted = 0.0;
            int at = row * parameters;
            for (int column = 0; column < parameters; column++)
            {
                fitted += design[at + column] * coefficients[column];
            }

            residuals[row] = response[row] - fitted;
        }

        return residuals;
    }

    private static VarSummary Tabulate(VarFit fit, int lagOrder, bool withIntercept)
    {
        int usable = fit.Usable;
        int[] exponents = fit.Exponents;
        int variableCount = exponents.Length;
        var z = new double[variableCount][];
        var p = new double[variableCount][];
        for (int equation = 0; equation < variableCount; equation++)
        {
            z[equation] = new double[fit.Parameters];
            p[equation] = new double[fit.Parameters];
            for (int column = 0; column < fit.Parameters; column++)
            {
                double statistic = fit.Estimates[equation][column] / fit.Errors[equation][column];
                z[equation][column] = statistic;
                // The normal, as the reference reads it, at the estimate over the root of its variance, norm·RSS/df held
                // past a double, since the tail amplifies its rounding about z²-fold (#1218, #1854, #1858).
                (double high, double low) = SquaredRatioTail.HeldProduct(
                    fit.SquaredNorms[column], fit.ResidualSums[equation], fit.ResidualCount);
                p[equation][column] = SquaredRatioTail.TwoSidedNormalOverRoot(
                    fit.Estimates[equation][column], high, low, fit.Errors[equation][column]);
            }
        }

        double[] crossProducts = CrossProducts(fit.Rows, usable);
        var covariance = new double[crossProducts.Length];
        var maximumLikelihood = new double[crossProducts.Length];
        var unitMaximumLikelihood = new double[crossProducts.Length];
        for (int i = 0; i < crossProducts.Length; i++)
        {
            // Back at the series' scale by one power of two, exact while normal, so (i, j) and (j, i) stay one double.
            int shift = -(exponents[i / variableCount] + exponents[i % variableCount]);
            covariance[i] = BinaryScale.Of(crossProducts[i] / (usable - fit.Parameters), shift);
            unitMaximumLikelihood[i] = crossProducts[i] / usable;
            maximumLikelihood[i] = BinaryScale.Of(unitMaximumLikelihood[i], shift);
        }

        (double logDeterminant, double finalPredictionError) = Determinants(
            unitMaximumLikelihood, exponents, (usable + fit.Parameters) / (double)(usable - fit.Parameters));
        // The reference counts free_params = df_model * neqs, so a fit without a constant drops K of them:
        // (K·p + 1)·K with one, K²p without.
        double free = (double)fit.Parameters * variableCount;
        return new VarSummary
        {
            Coefficients = AsGiven(fit.Estimates, exponents, withIntercept),
            StandardErrors = AsGiven(fit.Errors, exponents, withIntercept),
            TStatistics = z,
            PValues = p,
            ResidualCovariance = covariance,
            ResidualCovarianceMaximumLikelihood = maximumLikelihood,
            LogLikelihood = (-0.5 * usable * variableCount * Math.Log(2.0 * Math.PI))
                - (0.5 * usable * logDeterminant) - (0.5 * usable * variableCount),
            Akaike = logDeterminant + (2.0 * free / usable),
            Bayesian = logDeterminant + (free * Math.Log(usable) / usable),
            HannanQuinn = logDeterminant + (2.0 * free * Math.Log(Math.Log(usable)) / usable),
            FinalPredictionError = finalPredictionError,
            LagOrder = lagOrder,
            VariableCount = variableCount,
            ObservationsUsed = usable,
            ModelDegreesOfFreedom = fit.Parameters,
            ResidualDegreesOfFreedom = usable - fit.Parameters,
            HasIntercept = withIntercept,
        };
    }

    /// <summary>
    /// Each estimate or error back at the series' scale, exactly while it is normal: equation <c>i</c>'s constant times
    /// <c>2^-kᵢ</c>, its lag of variable <c>j</c> times <c>2^(kⱼ − kᵢ)</c>.
    /// </summary>
    private static double[][] AsGiven(double[][] unit, int[] exponents, bool withIntercept)
    {
        int variableCount = exponents.Length;
        int first = withIntercept ? 1 : 0;
        for (int equation = 0; equation < variableCount; equation++)
        {
            double[] row = unit[equation];
            int own = exponents[equation];
            if (withIntercept)
            {
                row[0] = BinaryScale.Of(row[0], -own);
            }

            for (int column = first; column < row.Length; column++)
            {
                row[column] = BinaryScale.Of(row[column], exponents[(column - first) % variableCount] - own);
            }
        }

        return unit;
    }

    /// <summary>
    /// The logarithm of the maximum-likelihood covariance's determinant at the series' scale, and that determinant times
    /// <paramref name="predictionRatio"/> to the <c>K</c>, the final prediction error.
    /// </summary>
    /// <remarks>
    /// The unit determinant is <c>m·2^e</c>; at the series' scale it is <c>m·2^s</c>, <c>s = e − 2·Σkᵢ</c>. While that
    /// is normal its logarithm is read off it, and otherwise <c>ln m + s·ln 2</c>; the error is <c>m</c> times the
    /// factor's mantissa, scaled by both exponents at once, so it leaves the doubles only where it does itself.
    /// </remarks>
    private static (double Logarithm, double FinalPredictionError) Determinants(
        double[] unit, int[] exponents, double predictionRatio)
    {
        (double mantissa, long exponent) = Determinant(unit, exponents);
        // Summed in long and clamped: past ±2^20 every scaling of a finite mantissa is already zero or infinity.
        long shift = exponent - (2L * exponents.Sum(value => (long)value));
        int clamped = (int)Math.Max(-(1L << 20), Math.Min(1L << 20, shift));
        double determinant = BinaryScale.Of(mantissa, clamped);
        bool normal = determinant >= DoubleLimits.SmallestNormal && !double.IsInfinity(determinant);
        double logarithm = normal ? Math.Log(determinant) : Math.Log(mantissa) + (shift * Math.Log(2.0));
        (double factor, long factorExponent) = Split(predictionRatio, exponents.Length);
        long errorShift = Math.Max(-(1L << 20), Math.Min(1L << 20, shift + factorExponent));
        return (logarithm, FinalPredictionError(mantissa, factor, (int)errorShift));
    }

    /// <summary><c>mantissa·factor·2^shift</c>, rounded once from the product's double-double, a subnormal error too.</summary>
    internal static double FinalPredictionError(double mantissa, double factor, int shift)
    {
        double product = mantissa * factor;
        if (double.IsNaN(product) || double.IsInfinity(product))
        {
            return BinaryScale.Of(product, shift);
        }

        return BinaryScale.OfSum(product, ExactProduct.ProductError(product, mantissa, factor), shift);
    }

    /// <summary>
    /// <c>((T + m)/(T − m))^K</c> as <c>f·2^e</c>, <c>|f|</c> in <c>[1, 2)</c> for a finite non-zero ratio, so a factor past
    /// the doubles stays one; at <c>K = 0</c>, <c>(1, 0)</c> for every ratio, as <c>Math.Pow</c> reads it.
    /// </summary>
    /// <remarks>
    /// The exact power rounded once, ties to even, its integer significand raised in <see cref="BigInteger"/>, so no runtime's
    /// <c>pow</c> sets the last bit, as glibc's set 41^10 one ulp high (#1861). With exponent 0: a zero ratio reads
    /// <c>(±0, 0)</c>, NaN <c>(NaN, 0)</c>, ±∞ the infinity K chained products read, +∞ to an even power.
    /// </remarks>
    internal static (double Mantissa, long Exponent) Split(double ratio, int power)
    {
        Guard.NotLessThan(power, 0);
        if (power == 0)
        {
            return (1.0, 0);
        }

        // S1244: zero, like NaN, has no significand to raise; Math.Pow reads both exactly.
#pragma warning disable S1244
        if (ratio == 0.0 || double.IsNaN(ratio))
#pragma warning restore S1244
        {
            return (Math.Pow(ratio, power), 0);
        }

        if (double.IsInfinity(ratio))
        {
            // Fit hands no such ratio on; the factor stays the infinity the chained products read, −∞ to an even power +∞.
            return (ratio < 0.0 && (power & 1) == 0 ? double.PositiveInfinity : ratio, 0);
        }

        return ExactPower(ratio, power);
    }

    /// <summary>A finite non-zero ratio to a positive power, exactly, rounded once to nearest with ties to even.</summary>
    private static (double Mantissa, long Exponent) ExactPower(double ratio, int power)
    {
        long bits = BitConverter.DoubleToInt64Bits(ratio);
        int field = (int)((bits >> 52) & 0x7FF);
        long fraction = bits & ((1L << 52) - 1);
        long significand = field == 0 ? fraction : fraction | (1L << 52);
        long scale = (long)(field == 0 ? -1074 : field - 1075) * power;
        BigInteger exact = BigInteger.Pow(significand, power);
        int drop = checked((int)Math.Max(0L, BitLength(exact) - 53));
        BigInteger top = exact >> drop;
        if (drop > 0)
        {
            int side = (exact - (top << drop)).CompareTo(BigInteger.One << (drop - 1));
            if (side > 0 || (side == 0 && !top.IsEven))
            {
                top += BigInteger.One;
            }
        }

        // At most 2^53, so exact as a double, and its own exponent moved apart exactly.
        double rounded = (double)top;
        int part = BinaryScale.ExponentOf(rounded);
        double mantissa = BinaryScale.Of(rounded, -part);
        return (ratio < 0.0 && (power & 1) != 0 ? -mantissa : mantissa, scale + drop + part);
    }

    /// <summary>The number of bits of a positive integer, <c>GetBitLength</c> where the framework has it.</summary>
    private static long BitLength(BigInteger value)
    {
#if NET
        return value.GetBitLength();
#else
        byte[] bytes = value.ToByteArray();
        int last = bytes.Length - 1;
        while (last > 0 && bytes[last] == 0)
        {
            last--;
        }

        int top = 0;
        for (int remaining = bytes[last]; remaining != 0; remaining >>= 1)
        {
            top++;
        }

        return (8L * last) + top;
#endif
    }

    /// <summary><c>residualᵀresidual</c>, row-major and symmetric.</summary>
    private static double[] CrossProducts(double[][] residuals, int usable)
    {
        int variableCount = residuals.Length;
        var products = new double[variableCount * variableCount];
        for (int i = 0; i < variableCount; i++)
        {
            for (int j = 0; j < variableCount; j++)
            {
                double total = 0.0;
                for (int row = 0; row < usable; row++)
                {
                    total += residuals[i][row] * residuals[j][row];
                }

                products[(i * variableCount) + j] = total;
            }
        }

        return products;
    }

    /// <summary>The determinant of a small symmetric matrix, by Gaussian elimination with partial pivoting, as <c>m·2^e</c>.</summary>
    /// <remarks>
    /// The residual covariance is positive definite for any design the fit accepted, so a Cholesky would serve; the
    /// elimination is here because it also reports a singular matrix as a zero determinant rather than a failure, and
    /// the criteria above then read as the infinities they are. The product is carried with its exponent apart, since
    /// at unit scale forty variables' pivots underflowed it where the series' own was normal (#1791).
    /// </remarks>
    private static (double Mantissa, long Exponent) Determinant(double[] matrix, int[] exponents)
    {
        int order = exponents.Length;
        double[] working = [.. matrix];
        int[] rowExponents = [.. exponents];
        double determinant = 1.0;
        long exponent = 0;
        for (int pivot = 0; pivot < order; pivot++)
        {
            determinant *= Pivot(working, rowExponents, pivot) ? 1.0 : -1.0;
            double head = working[(pivot * order) + pivot];
            determinant *= head;
            // S1244: an exactly zero pivot is a singular covariance, whose determinant is zero.
#pragma warning disable S1244
            if (head == 0.0)
#pragma warning restore S1244
            {
                return (0.0, 0);
            }

            // Moving the product's exponent out is exact, so every rounding is the plain product's own: the series' scale's.
            int part = BinaryScale.ExponentOf(determinant);
            determinant = BinaryScale.Of(determinant, -part);
            exponent += part;
            Eliminate(working, order, pivot, head);
        }

        return (determinant, exponent);
    }

    /// <summary>Moves the largest remaining entry of the pivot's column onto the diagonal; false when a swap was needed.</summary>
    private static bool Pivot(double[] working, int[] rowExponents, int pivot)
    {
        int order = rowExponents.Length;
        int largest = pivot;
        for (int row = pivot + 1; row < order; row++)
        {
            // Compared as the series' scale holds them, row r times 2^-kᵣ, so the elimination pivots as it did there.
            if (LargerAtScale(working[(row * order) + pivot], rowExponents[row], working[(largest * order) + pivot], rowExponents[largest]))
            {
                largest = row;
            }
        }

        if (largest == pivot)
        {
            return true;
        }

        for (int column = 0; column < order; column++)
        {
            (working[(pivot * order) + column], working[(largest * order) + column]) =
                (working[(largest * order) + column], working[(pivot * order) + column]);
        }

        (rowExponents[pivot], rowExponents[largest]) = (rowExponents[largest], rowExponents[pivot]);
        return false;
    }

    /// <summary>Whether <c>|a|·2^-ka</c> exceeds <c>|b|·2^-kb</c>, by exponent and then mantissa, so neither side leaves the doubles.</summary>
    private static bool LargerAtScale(double a, int aExponent, double b, int bExponent)
    {
        double left = Math.Abs(a);
        double right = Math.Abs(b);
        // S1244: a zero entry exceeds nothing, and every other entry exceeds a zero one.
#pragma warning disable S1244
        if (left == 0.0 || right == 0.0)
#pragma warning restore S1244
        {
            return left > right;
        }

        long leftExponent = (long)BinaryScale.ExponentOf(left) - aExponent;
        long rightExponent = (long)BinaryScale.ExponentOf(right) - bExponent;
        return leftExponent != rightExponent
            ? leftExponent > rightExponent
            : BinaryScale.Of(left, -BinaryScale.ExponentOf(left)) > BinaryScale.Of(right, -BinaryScale.ExponentOf(right));
    }

    /// <summary>Clears the pivot's column below the diagonal.</summary>
    private static void Eliminate(double[] working, int order, int pivot, double head)
    {
        for (int row = pivot + 1; row < order; row++)
        {
            double factor = working[(row * order) + pivot] / head;
            for (int column = pivot; column < order; column++)
            {
                working[(row * order) + column] -= factor * working[(pivot * order) + column];
            }
        }
    }
}
