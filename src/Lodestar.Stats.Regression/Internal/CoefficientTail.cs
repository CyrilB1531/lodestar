namespace Lodestar.Stats.Regression.Internal;

/// <summary>
/// A coefficient's two-sided p-value, normal or Student's, read off the coefficient over the root of its variance held
/// past a double, the root not rounded first (#1854, #1858): every coefficient table of the package reads it here, and so
/// does a test of one restriction, so the two agree where they read the same law. The robust OLS F reads Student's
/// where its row reads the normal, as statsmodels' <c>f_pvalue</c> and <c>pvalues</c> do (#1859).
/// </summary>
internal static class CoefficientTail
{
    /// <summary><see cref="TwoSided(double, double, double, double, bool, int)"/> of a variance held in one double.</summary>
    internal static double TwoSided(double coefficient, double variance, bool student, int df) =>
        TwoSided(coefficient, variance, 0.0, Math.Sqrt(variance), student, df);

    /// <summary>
    /// <c>2·Φ̄(|coefficient|/√(variance + varianceLow))</c>, or <c>min(1, 2·T̄_df)</c> of it where <paramref name="student"/>,
    /// the variance's low part what its formation's rounding dropped. Where the variance cannot be held, not positive or
    /// subnormal, the tail the tables read before, at <c>coefficient/error</c> held past a double, <paramref name="error"/>
    /// the reported standard error; plain only where the coefficient or error is zero, infinite or NaN, so a zero error
    /// of either sign keeps main's answer.
    /// </summary>
    internal static double TwoSided(double coefficient, double variance, double varianceLow, double error, bool student, int df)
    {
        double magnitude = Math.Abs(coefficient);
        return student
            ? Math.Min(1.0, 2.0 * SquaredRatioTail.UpperTailOverRoot(
                magnitude, variance, varianceLow, error, (double)df,
                static (x, d) => Distributions.StudentSf(x, d), static (x, d) => Distributions.StudentPdf(x, d)))
            : SquaredRatioTail.TwoSidedNormalOverRoot(coefficient, variance, varianceLow, error);
    }

    /// <summary>
    /// The p-value of a test of one restriction, <paramref name="coefficient"/> = 0, whose statistic is its square over
    /// <paramref name="variance"/>: <see cref="TwoSided(double, double, bool, int)"/>, since <c>F(1, df)</c> is <c>t²</c>
    /// on <c>df</c>, where the ratio can be held, a square past the doubles included; <see langword="null"/> where it
    /// cannot, or the statistic is zero, negative or NaN, and the caller's own tail stands.
    /// </summary>
    internal static double? OneRestriction(double coefficient, double variance, double statistic, bool student, int df) =>
        OneRestriction(coefficient, variance, 0.0, Math.Sqrt(variance), statistic, student, df);

    /// <summary>
    /// <see cref="OneRestriction(double, double, double, bool, int)"/> of a variance held as two doubles; where the variance
    /// cannot be held, the tail at the coefficient over <paramref name="error"/>, the standard error its row reports.
    /// </summary>
    internal static double? OneRestriction(
        double coefficient, double variance, double varianceLow, double error, double statistic, bool student, int df) =>
        SquaredRatioTail.CanHold(coefficient, variance) && statistic > 0.0
            ? TwoSided(coefficient, variance, varianceLow, error, student, df)
            : null;
}
