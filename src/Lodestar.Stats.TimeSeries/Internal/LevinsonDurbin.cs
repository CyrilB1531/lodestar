namespace Lodestar.Stats.TimeSeries.Internal;

/// <summary>The Levinson-Durbin recursion, whose reflection coefficients are the partial autocorrelations.</summary>
/// <remarks>
/// The reference solves each order's Yule-Walker system and keeps its last coefficient, quartic in the order; the
/// recursion is the same numbers in <c>O(order^2)</c>. Past a prediction error of exactly zero, <see cref="PastZeroError"/>
/// reads a lag <c>NaN</c> by decision 0010 where its system's product with the predictor is exactly zero as computed,
/// and solves the others (#1218). A near-zero error is not guarded, and the recursion carries its rounding on, where the
/// reference's per-lag solve keeps it to the ill-conditioned lags: 41 alternating points read -9.2e10 at lag 2.
/// </remarks>
internal static class LevinsonDurbin
{
    /// <summary>The public parameter a direct solve past the bound is blamed on: the lags asked for set its size.</summary>
    private const string LagCountParameter = "lagCount";

    /// <summary>The largest lag solved directly past a zero prediction error, whose system holds 2 MB.</summary>
    /// <remarks>
    /// A run of such solves costs <c>Σ k³/3</c>, 5.7e9 multiply-adds up to here, where 30,000 lags asked 7 GB of one
    /// system and hours of the run (review pass 12). Past it the lag is refused rather than read <c>NaN</c>, which
    /// decision 0010 keeps for a statistic that is undefined, not one left uncomputed.
    /// </remarks>
    internal const int DirectSolveLagLimit = 512;

    /// <summary>The reflection coefficients of an autocovariance sequence.</summary>
    /// <param name="covariance">Autocovariance at lags 0 through <paramref name="order"/>.</param>
    /// <param name="order">The highest lag to report.</param>
    /// <returns>Length <paramref name="order"/> + 1, with index 0 fixed at 1.</returns>
    internal static double[] ReflectionCoefficients(double[] covariance, int order)
    {
        var reflection = new double[order + 1];
        reflection[0] = 1.0;

        var coefficients = new double[order + 1];
        var previous = new double[order + 1];
        double error = covariance[0];

        int k = 1;
        while (k <= order)
        {
            // S1244: only an error of exactly zero makes the division below 0/0 or ±x/0.
#pragma warning disable S1244
            if (error == 0.0)
#pragma warning restore S1244
            {
                k = PastZeroError(covariance, order, k, reflection, previous, out error);
                continue;
            }

            double numerator = covariance[k];
            for (int j = 1; j < k; j++)
            {
                numerator -= previous[j] * covariance[k - j];
            }

            double current = numerator / error;
            reflection[k] = current;
            coefficients[k] = current;
            for (int j = 1; j < k; j++)
            {
                coefficients[j] = previous[j] - (current * previous[k - j]);
            }

            error *= 1.0 - (current * current);
            Array.Copy(coefficients, previous, k + 1);
            k++;
        }

        return reflection;
    }

    /// <summary>
    /// The lags from <paramref name="singular"/> on, past a zero prediction error, up to the first whose system is
    /// regular; returns the lag the recursion resumes at, with <paramref name="previous"/> and the error set from it.
    /// </summary>
    /// <remarks>
    /// The order <c>k − 1</c> predictor <c>a = (1, −φ₁, …)</c>, every row it leaves exactly zero, is a null vector of the
    /// singular system, and of each larger one while every new row <c>Σ aᵢ c₍ᵣ₋ᵢ₎</c> is zero: those lags are <c>NaN</c>
    /// at <c>O(k)</c> each. Past the first row that is not, or where the recursion only rounded the error to zero, each
    /// system is solved directly, <c>O(j³)</c>, as the reference solves it, until one is regular.
    /// </remarks>
    private static int PastZeroError(
        double[] covariance, int order, int singular, double[] reflection, double[] previous, out double error)
    {
        error = 0.0;
        var predictor = new double[singular];
        predictor[0] = 1.0;
        for (int i = 1; i < singular; i++)
        {
            predictor[i] = -previous[i];
        }

        // The recursion's error can round to zero where the predictor leaves a row of the system that is not, its
        // reflection rounding to ±1: such a system is solved rather than read singular.
        bool certified = true;
        for (int row = 0; row < singular && certified; row++)
        {
            certified = Annihilates(predictor, covariance, row);
        }

        int first = singular;
        if (certified)
        {
            reflection[singular] = double.NaN;
            first = singular + 1;
        }

        for (int lag = first; lag <= order; lag++)
        {
            certified = certified && Annihilates(predictor, covariance, lag - 1);
            if (certified)
            {
                reflection[lag] = double.NaN;
                continue;
            }

            if (lag > DirectSolveLagLimit)
            {
                throw PastBound(lag, LagCountParameter);
            }

            double[]? solution = YuleWalkerSolution(covariance, lag);
            if (solution is null)
            {
                reflection[lag] = double.NaN;
                continue;
            }

            reflection[lag] = solution[lag - 1];
            error = covariance[0];
            for (int i = 1; i <= lag; i++)
            {
                previous[i] = solution[i - 1];
                error -= solution[i - 1] * covariance[i];
            }

            return lag + 1;
        }

        return order + 1;
    }

    /// <summary>Whether row <paramref name="row"/> of the Toeplitz system times the predictor, <c>Σ aᵢ c(|row − i|)</c>, is exactly zero.</summary>
    private static bool Annihilates(double[] predictor, double[] covariance, int row)
    {
        double total = 0.0;
        for (int i = 0; i < predictor.Length; i++)
        {
            total += predictor[i] * covariance[Math.Abs(row - i)];
        }

        // S1244: the predictor is a null vector of the system exactly when every row it leaves is exactly zero.
#pragma warning disable S1244
        return total == 0.0;
#pragma warning restore S1244
    }

    /// <summary>The refusal of a direct solve past <see cref="DirectSolveLagLimit"/>, blamed on the lag count.</summary>
    private static ArgumentException PastBound(int lag, string parameterName) => new(
        $"lag {lag}, past a prediction error of exactly zero, needs a direct solve, which is bounded at lag "
        + $"{DirectSolveLagLimit}; ask for fewer lags.",
        parameterName);

    /// <summary>Order <paramref name="order"/>'s Yule-Walker solution, or null where its system is singular.</summary>
    /// <remarks>
    /// Gaussian elimination with partial pivoting, the method of LAPACK's <c>gesv</c> behind <c>numpy.linalg.solve</c>,
    /// whose refusal at an exact zero pivot is where the reference falls back to <c>pinv</c>.
    /// </remarks>
    private static double[]? YuleWalkerSolution(double[] covariance, int order)
    {
        int width = order + 1;
        double[] system = AugmentedToeplitz(covariance, order);
        for (int pivot = 0; pivot < order; pivot++)
        {
            double head = RaiseLargest(system, width, order, pivot);
            // S1244: gesv refuses an exact zero pivot only; a small one solves there and here.
#pragma warning disable S1244
            if (head == 0.0)
#pragma warning restore S1244
            {
                return null;
            }

            for (int row = pivot + 1; row < order; row++)
            {
                double factor = system[(row * width) + pivot] / head;
                for (int column = pivot; column < width; column++)
                {
                    system[(row * width) + column] -= factor * system[(pivot * width) + column];
                }
            }
        }

        var solution = new double[order];
        for (int row = order - 1; row >= 0; row--)
        {
            double value = system[(row * width) + order];
            for (int column = row + 1; column < order; column++)
            {
                value -= system[(row * width) + column] * solution[column];
            }

            solution[row] = value / system[(row * width) + row];
        }

        return solution;
    }

    /// <summary>The system <c>[toeplitz(c₀ … c₍ₖ₋₁₎) | c₁ … cₖ]</c>, row-major, <paramref name="order"/> + 1 wide.</summary>
    private static double[] AugmentedToeplitz(double[] covariance, int order)
    {
        int width = order + 1;
        var system = new double[order * width];
        for (int row = 0; row < order; row++)
        {
            for (int column = 0; column < order; column++)
            {
                system[(row * width) + column] = covariance[Math.Abs(row - column)];
            }

            system[(row * width) + order] = covariance[row + 1];
        }

        return system;
    }

    /// <summary>Swaps the row holding the pivot column's largest remaining magnitude onto the pivot, and returns it.</summary>
    private static double RaiseLargest(double[] system, int width, int order, int pivot)
    {
        int largest = pivot;
        for (int row = pivot + 1; row < order; row++)
        {
            if (Math.Abs(system[(row * width) + pivot]) > Math.Abs(system[(largest * width) + pivot]))
            {
                largest = row;
            }
        }

        for (int column = pivot; column < width; column++)
        {
            (system[(pivot * width) + column], system[(largest * width) + column]) =
                (system[(largest * width) + column], system[(pivot * width) + column]);
        }

        return system[(pivot * width) + pivot];
    }
}
