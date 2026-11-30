using Lodestar.Stats.Internal;

namespace Lodestar.Stats;

/// <summary>The Mann-Whitney U test: do two independent samples come from one distribution?</summary>
/// <remarks>
/// The rank-based counterpart to <see cref="TTest.Independent"/>: it assumes
/// nothing about the shape of either distribution, only that a value from one
/// can be compared with a value from the other.
/// </remarks>
public static class MannWhitney
{
    // Measured against scipy 1.18.0: Auto is exact whenever the smaller
    // sample holds eight or fewer values, not when both do.
    private const int AutoExactThreshold = 8;

    // long-comment: the bound below is a measured performance ceiling, not an
    // arbitrary round number, and a reviewer should be able to see the
    // measurement without leaving the source.
    // RankDistributions.MannWhitneyCounts rolls a (min(n,m)+1) x (n*m+1) table
    // through max(n,m) steps -- O(n*m * min(n,m) * max(n,m)) cell updates. At the
    // bound, 141 x 141 takes about 0.4 s and 43 MB and 8 x 2,500 about 0.3 s and
    // 3 MB (#814, measured 2026-09-16; sized by the second sample alone the
    // second built a 400 MB table nine times). Auto's own threshold does NOT
    // bound n*m by itself: the exact branch only needs the *smaller* sample at
    // or under eight, so Auto is bounded here as well, falling back to
    // asymptotic rather than refusing, since a caller who never asked for Exact
    // must not be handed an exception over it.
    private const long MaxExactProduct = 20_000;

    /// <summary>Compares two independent samples by their ranks.</summary>
    /// <param name="x">The first sample; an empty one answers <c>NaN</c> (decision 0010).</param>
    /// <param name="y">The second sample; an empty one answers <c>NaN</c> (decision 0010).</param>
    /// <param name="alternative">Which tail the p-value covers.</param>
    /// <param name="continuity">Whether the normal approximation gets the half-unit
    /// correction, ignored on the exact branch.</param>
    /// <param name="method">
    /// Exact, asymptotic, or chosen by sample size and ties. Past the same size bound
    /// <see cref="ExactMethod.Exact"/> is refused for, <see cref="ExactMethod.Auto"/>
    /// falls back to asymptotic rather than building the table -- it never throws.
    /// </param>
    /// <param name="nanPolicy">What to do with a <c>NaN</c> in either sample.</param>
    /// <returns>U for the first sample, and the p-value; <c>NaN</c> for both where a sample is empty (decision 0010).</returns>
    /// <exception cref="ArgumentException">
    /// When <paramref name="nanPolicy"/> is
    /// <see cref="NanPolicy.Raise"/> and either sample holds a <c>NaN</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="method"/> is <see cref="ExactMethod.Exact"/> and
    /// <c>x.Length * y.Length</c> exceeds 20,000; the table's build cost is quadratic
    /// in that product. Pass <see cref="ExactMethod.Asymptotic"/> instead. Also an option outside its enumeration.
    /// </exception>
    public static TestResult Test(
        ReadOnlySpan<double> x,
        ReadOnlySpan<double> y,
        Alternative alternative = Alternative.TwoSided,
        Continuity continuity = Continuity.Applied,
        ExactMethod method = ExactMethod.Auto,
        NanPolicy nanPolicy = NanPolicy.Propagate)
    {
        // An option outside its enumeration is refused last, once the input has met every refusal of its own (#1704's Review A).
        TestResult result = TestCore(x, y, alternative, continuity, method, nanPolicy);
        Options.Require(alternative);
        Options.Require(continuity);
        Options.Require(method);
        Options.Require(nanPolicy);
        return result;
    }

    private static TestResult TestCore(
        ReadOnlySpan<double> x,
        ReadOnlySpan<double> y,
        Alternative alternative,
        Continuity continuity,
        ExactMethod method,
        NanPolicy nanPolicy)
    {
        ReadOnlySpan<double> left = NanFilter.Apply(x, nanPolicy, nameof(x));
        ReadOnlySpan<double> right = NanFilter.Apply(y, nanPolicy, nameof(y));

        // An empty sample leaves U undefined, which Mann and Whitney's paper does not cover: NaN, as decision 0010 rules.
        if (left.Length == 0 || right.Length == 0)
        {
            return new TestResult(double.NaN, double.NaN);
        }

        int n = left.Length;
        int m = right.Length;

        // Under the default NanPolicy.Propagate a NaN anywhere propagates rather
        // than taking a false finite rank (Ranks.HasNaN's remark).
        if (Ranks.HasNaN(left) || Ranks.HasNaN(right))
        {
            return new TestResult(double.NaN, double.NaN);
        }

        (double rankSumX, double tieCorrection, bool ties) = TwoSampleRanks.Compute(left, right);

        // U counts the pairs (xi, yj) with xi > yj, recovered from the rank sum by subtracting
        // the ranks x would hold if it sorted first; in double, as n * (n + 1) overflows int.
        double u = rankSumX - (n * (n + 1.0) / 2.0);

        bool wantsExact = method switch
        {
            ExactMethod.Exact => true,
            ExactMethod.Asymptotic => false,
            _ => !ties && (n <= AutoExactThreshold || m <= AutoExactThreshold),
        };

        bool tableTooLarge = (long)n * m > MaxExactProduct;
        if (method == ExactMethod.Exact && tableTooLarge)
        {
            throw new ArgumentOutOfRangeException(
                nameof(method),
                method,
                $"Exact Mann-Whitney needs x.Length * y.Length <= {MaxExactProduct}; " +
                $"got {n} * {m} = {(long)n * m}. Pass ExactMethod.Asymptotic instead.");
        }

        // Auto never throws: past the bound it falls back to asymptotic
        // instead, since nothing the caller wrote asked for an exact answer.
        bool exact = wantsExact && !tableTooLarge;

        double pValue = exact
            ? ExactPValue(u, n, m, alternative)
            : AsymptoticPValue(u, n, m, tieCorrection, alternative, continuity);

        return new TestResult(u, pValue);
    }

    // long-comment: this reads as an unmotivated detour from "compute atMost
    // and atLeast" without the corpus history behind why it changed shape.
    // Measured against scipy 1.18.0: the exact branch never calls a CDF, only
    // a survival function, truncating the chosen statistic toward zero first.
    // Less reads U2's survival rather than U1's CDF; the null distribution's
    // symmetry makes the two equivalent when untied, but under ties the
    // truncation and the choice of which U feeds the lookup both matter,
    // and no corpus case exercised that (commit ddfe5a3d; RankTestEdgeTests'
    // MannWhitney_exact_matches_scipy_on_tied_data pins it).
    private static double ExactPValue(double u, int n, int m, Alternative alternative)
    {
        double[] counts = RankDistributions.MannWhitneyCounts(n, m);
        double total = 0.0;
        for (int i = 0; i < counts.Length; i++)
        {
            total += counts[i];
        }

        double u1 = u;
        double u2 = (n * m) - u;

        (double chosen, double factor) = alternative switch
        {
            Alternative.Greater => (u1, 1.0),
            Alternative.Less => (u2, 1.0),
            Alternative.TwoSided => (Math.Max(u1, u2), 2.0),
            _ => throw new ArgumentOutOfRangeException(nameof(alternative), alternative, null),
        };

        double survival = SurvivalAtLeast(counts, chosen);
        return Math.Min(1.0, factor * survival / total);
    }

    // (int) truncates toward zero, matching numpy's astype(int64) on the
    // always-nonnegative U scipy feeds it here.
    private static double SurvivalAtLeast(double[] counts, double k)
    {
        int floor = Math.Max(0, (int)k);
        double sum = 0.0;
        for (int i = floor; i < counts.Length; i++)
        {
            sum += counts[i];
        }

        return sum;
    }

    private static double AsymptoticPValue(
        double u,
        int n,
        int m,
        double tieCorrection,
        Alternative alternative,
        Continuity continuity)
    {
        double total = n + m;
        double mean = (double)n * m / 2.0;

        // The tie correction shrinks the variance: tied values carry less
        // information about the ordering than distinct ones do.
        double tieTerm = tieCorrection / (total * (total - 1.0));
        double variance = (double)n * m / 12.0 * (total + 1.0 - tieTerm);
        // The same variance from the counts, held as two doubles, so the tail reads none of its divisions' rounding (#1858).
        DoubleDouble held = DoubleDouble.Product(n, m) / new DoubleDouble(12.0, 0.0)
            * (new DoubleDouble(total + 1.0, 0.0) - (new DoubleDouble(tieCorrection, 0.0) / DoubleDouble.Product(total, total - 1.0)));
        double error = Math.Sqrt(variance);
        double deviation = u - mean;

        double correction = continuity == Continuity.Applied ? 0.5 : 0.0;
        double numerator = alternative switch
        {
            Alternative.Less => deviation + correction,
            Alternative.Greater => deviation - correction,
            // scipy's sign(deviation) correction: none at a deviation of zero, so a zero variance reads 0/0, NaN (#1704's Review A).
            Alternative.TwoSided => Math.Abs(deviation) > 0.0 ? Math.Abs(deviation) - correction : 0.0,
            _ => throw new ArgumentOutOfRangeException(nameof(alternative), alternative, null),
        };

        // The tail at numerator/√variance, the quotient held past a double, which the tail amplifies about z²-fold (#1854).
        return alternative switch
        {
            // The upper tail at −numerator, not one minus the tail at numerator: the far tail is exactly where
            // 1 − (a value near 1) cancels the bits a corpus case at 1e-14 needs.
            Alternative.Less => SquaredRatioTail.NormalUpperTailOverRoot(-numerator, held.High, held.Low, error),
            Alternative.Greater => SquaredRatioTail.NormalUpperTailOverRoot(numerator, held.High, held.Low, error),
            Alternative.TwoSided => Math.Min(1.0, 2.0 * SquaredRatioTail.NormalUpperTailOverRoot(numerator, held.High, held.Low, error)),
            _ => throw new ArgumentOutOfRangeException(nameof(alternative), alternative, null),
        };
    }
}
