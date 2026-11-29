using Lodestar.Stats.Internal;

namespace Lodestar.Stats;

/// <summary>Student's and Welch's t-tests: independent, paired and one-sample.</summary>
/// <remarks>
/// Arrays in, a statistic and a p-value out; every entry point is static.
/// <see cref="Independent"/> defaults to <see cref="Variance.Welch"/>, where
/// <c>scipy.stats.ttest_ind</c> defaults to Student's <c>equal_var=True</c>:
/// pooling is only correct when the two populations share a variance, so the
/// safer default costs a word at the call site rather than a wrong answer.
/// </remarks>
public static class TTest
{
    /// <summary>The two-sample t-test on independent samples.</summary>
    /// <param name="a">The first sample; an empty one answers <c>NaN</c> (decision 0010).</param>
    /// <param name="b">The second sample; an empty one answers <c>NaN</c> (decision 0010).</param>
    /// <param name="alternative">Which tail the p-value covers.</param>
    /// <param name="variance">Whether to pool the two variances.</param>
    /// <param name="nanPolicy">What to do with a <c>NaN</c> in either sample.</param>
    /// <returns>The statistic, the p-value and the degrees of freedom; <c>NaN</c> for each with no value to read (decision 0010).</returns>
    /// <exception cref="ArgumentException">
    /// When <paramref name="nanPolicy"/> is
    /// <see cref="NanPolicy.Raise"/> and either sample holds a <c>NaN</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">An option is outside its enumeration.</exception>
    public static TTestResult Independent(
        ReadOnlySpan<double> a,
        ReadOnlySpan<double> b,
        Alternative alternative = Alternative.TwoSided,
        Variance variance = Variance.Welch,
        NanPolicy nanPolicy = NanPolicy.Propagate)
    {
        // An option outside its enumeration is refused last, once the input has met every refusal of its own (#1704's Review A).
        TTestResult result = IndependentCore(a, b, alternative, variance, nanPolicy);
        Options.Require(alternative);
        Options.Require(variance);
        Options.Require(nanPolicy);
        return result;
    }

    private static TTestResult IndependentCore(
        ReadOnlySpan<double> a, ReadOnlySpan<double> b, Alternative alternative, Variance variance, NanPolicy nanPolicy)
    {
        ReadOnlySpan<double> x = NanFilter.Apply(a, nanPolicy, nameof(a));
        ReadOnlySpan<double> y = NanFilter.Apply(b, nanPolicy, nameof(b));

        if (x.IsEmpty || y.IsEmpty)
        {
            return Undefined(alternative);
        }

        (double meanA, double varianceA) = MeanAndVariance(x);
        (double meanB, double varianceB) = MeanAndVariance(y);
        int n = x.Length;
        int m = y.Length;

        double standardError;
        double df;
        if (variance == Variance.Equal)
        {
            // From the sums of squares, not (n − 1)·variance: a one-value sample adds none rather than 0·NaN.
            double pooled = (SumOfSquares(x, meanA) + SumOfSquares(y, meanB)) / (n + m - 2);
            standardError = Math.Sqrt(pooled * ((1.0 / n) + (1.0 / m)));
            df = n + m - 2;
        }
        else
        {
            double termA = varianceA / n;
            double termB = varianceB / m;
            standardError = Math.Sqrt(termA + termB);

            // Welch-Satterthwaite. The denominator divides by n-1 and m-1; a one-value sample makes it NaN, and the
            // substitution below one, as scipy's does.
            double numerator = (termA + termB) * (termA + termB);
            df = numerator / ((termA * termA / (n - 1)) + (termB * termB / (m - 1)));

            // Two constant samples make it 0/0, and scipy's ttest_ind takes one degree of freedom there.
            if (double.IsNaN(df))
            {
                df = 1.0;
            }
        }

        // A NaN kept by NanPolicy.Propagate makes every figure NaN, the degrees of freedom included, as scipy's are.
        if (x.IndexOf(double.NaN) >= 0 || y.IndexOf(double.NaN) >= 0)
        {
            df = double.NaN;
        }

        double difference = meanA - meanB;
        return Build(difference, difference, standardError, df, alternative);
    }

    /// <summary>The paired t-test: a one-sample test on the differences.</summary>
    /// <param name="a">The first measurement of each pair.</param>
    /// <param name="b">The second measurement of each pair, in the same order.</param>
    /// <param name="alternative">Which tail the p-value covers.</param>
    /// <param name="nanPolicy">What to do with a <c>NaN</c> in either sample.</param>
    /// <returns>The statistic, the p-value and the degrees of freedom; <c>NaN</c> for each with no value to read (decision 0010).</returns>
    /// <exception cref="ArgumentException">
    /// The samples differ in length. When <paramref
    /// name="nanPolicy"/> is <see cref="NanPolicy.Raise"/> and either sample holds a
    /// <c>NaN</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">An option is outside its enumeration.</exception>
    public static TTestResult Paired(
        ReadOnlySpan<double> a,
        ReadOnlySpan<double> b,
        Alternative alternative = Alternative.TwoSided,
        NanPolicy nanPolicy = NanPolicy.Propagate)
    {
        // Options last, as in Independent.
        TTestResult result = PairedCore(a, b, alternative, nanPolicy);
        Options.Require(alternative);
        Options.Require(nanPolicy);
        return result;
    }

    private static TTestResult PairedCore(ReadOnlySpan<double> a, ReadOnlySpan<double> b, Alternative alternative, NanPolicy nanPolicy)
    {
        ReadOnlySpan<double> x = a;
        ReadOnlySpan<double> y = b;
        if (nanPolicy != NanPolicy.Propagate)
        {
            NanFilter.ApplyAligned(a, b, nanPolicy, nameof(a), nameof(b), out x, out y);
        }

        if (x.Length != y.Length)
        {
            throw new ArgumentException(
                $"A paired test needs the same number of values in both samples; got {x.Length} and {y.Length}.",
                nameof(b));
        }

        if (x.IsEmpty)
        {
            return Undefined(alternative);
        }

        double[] differences = new double[x.Length];
        for (int i = 0; i < x.Length; i++)
        {
            differences[i] = x[i] - y[i];
        }

        // scipy looks for a NaN in the two samples, not in their differences, where ∞ − ∞ makes one.
        return FromValues(differences, 0.0, alternative, x.IndexOf(double.NaN) >= 0 || y.IndexOf(double.NaN) >= 0);
    }

    /// <summary>The one-sample t-test against a stated population mean.</summary>
    /// <param name="sample">The sample; an empty one answers <c>NaN</c> (decision 0010).</param>
    /// <param name="populationMean">The mean the null hypothesis states.</param>
    /// <param name="alternative">Which tail the p-value covers.</param>
    /// <param name="nanPolicy">What to do with a <c>NaN</c> in the sample.</param>
    /// <returns>The statistic, the p-value and the degrees of freedom; <c>NaN</c> for each with no value to read (decision 0010).</returns>
    /// <exception cref="ArgumentException">
    /// When <paramref name="nanPolicy"/>
    /// is <see cref="NanPolicy.Raise"/> and the sample holds a <c>NaN</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="populationMean"/> is NaN or infinite.
    /// Or an option is outside its enumeration.
    /// </exception>
    public static TTestResult OneSample(
        ReadOnlySpan<double> sample,
        double populationMean,
        Alternative alternative = Alternative.TwoSided,
        NanPolicy nanPolicy = NanPolicy.Propagate)
    {
        // Options last, as in Independent.
        TTestResult result = OneSampleCore(sample, populationMean, alternative, nanPolicy);
        Options.Require(alternative);
        Options.Require(nanPolicy);
        return result;
    }

    private static TTestResult OneSampleCore(
        ReadOnlySpan<double> sample, double populationMean, Alternative alternative, NanPolicy nanPolicy)
    {
        ReadOnlySpan<double> values = NanFilter.Apply(sample, nanPolicy, nameof(sample));

        if (double.IsNaN(populationMean) || double.IsInfinity(populationMean))
        {
            throw new ArgumentOutOfRangeException(
                nameof(populationMean), populationMean, "The population mean must be finite.");
        }

        if (values.IsEmpty)
        {
            return Undefined(alternative);
        }

        return FromValues(values, populationMean, alternative, values.IndexOf(double.NaN) >= 0);
    }

    /// <summary>The one-sample test on validated values; a NaN kept in the input makes the degrees of freedom NaN.</summary>
    private static TTestResult FromValues(ReadOnlySpan<double> values, double populationMean, Alternative alternative, bool nanKept)
    {
        (double mean, double variance) = MeanAndVariance(values);
        double standardError = Math.Sqrt(variance / values.Length);
        // A confidence interval centres on the sample mean, not the statistic's
        // offset from populationMean: scipy brackets the population mean itself.
        return Build(mean - populationMean, mean, standardError, nanKept ? double.NaN : values.Length - 1, alternative);
    }

    /// <summary>The result of a test with no value to read: a mean of nothing is undefined, NaN as decision 0010 rules.</summary>
    private static TTestResult Undefined(Alternative alternative) =>
        Build(double.NaN, double.NaN, double.NaN, double.NaN, alternative);

    // The sample variance, n-1 denominator, in two passes: the sum-of-squares
    // shortcut cancels catastrophically once the mean dominates the spread -- a real corpus case.
    private static (double Mean, double Variance) MeanAndVariance(ReadOnlySpan<double> values)
    {
        double sum = 0.0;
        for (int i = 0; i < values.Length; i++)
        {
            sum += values[i];
        }

        double mean = sum / values.Length;

        return (mean, SumOfSquares(values, mean) / (values.Length - 1));
    }

    private static double SumOfSquares(ReadOnlySpan<double> values, double mean)
    {
        double squares = 0.0;
        for (int i = 0; i < values.Length; i++)
        {
            double deviation = values[i] - mean;
            squares += deviation * deviation;
        }

        return squares;
    }

    // estimate is what a confidence interval centres on; it is not always the
    // statistic's numerator -- OneSample's is offset by a value the interval ignores.
    private static TTestResult Build(
        double numerator, double estimate, double standardError, double df, Alternative alternative)
    {
        double statistic = numerator / standardError;
        double pValue = PValue(numerator, standardError, df, alternative);

        return new TTestResult(statistic, pValue, df)
        {
            Estimate = estimate,
            StandardError = standardError,
            Alternative = alternative,
        };
    }

    /// <summary>The tail at <c>numerator/standardError</c>, the quotient held past a double, which the tail amplifies about
    /// <c>(df + 1)·t²/(df + t²)</c>-fold (#1854).</summary>
    private static double PValue(double numerator, double standardError, double df, Alternative alternative)
    {
        if (double.IsNaN(numerator / standardError))
        {
            return double.NaN;
        }

        return alternative switch
        {
            // Twice the tail at |t|, not one minus the tail at -t: the latter
            // cancels to zero exactly where the former is 1e-53.
            Alternative.TwoSided => 2.0 * Tail(Math.Abs(numerator), standardError, df),
            Alternative.Greater => Tail(numerator, standardError, df),
            Alternative.Less => Tail(-numerator, standardError, df),
            _ => throw new ArgumentOutOfRangeException(nameof(alternative), alternative, null),
        };
    }

    private static double Tail(double numerator, double standardError, double df) =>
        SquaredRatioTail.UpperTailOfQuotient(
            numerator, standardError, df, static (t, d) => Beta.StudentSf(t, d), static (t, d) => Densities.Student(t, d));
}
