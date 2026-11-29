namespace Lodestar.Stats.Regression.Internal;

/// <summary>
/// A coefficient's two-sided p-value, normal or Student's, read off the coefficient over its standard error held past a
/// double (#1854): the OLS, IV and panel tables and their tests of one restriction read it here, so the two agree;
/// <c>GeneralizedLinearModel</c> and <c>MultinomialLogit</c> call <see cref="SquaredRatioTail.TwoSidedOverError"/> directly.
/// </summary>
internal static class CoefficientTail
{
    /// <summary><c>2·Φ̄(|coefficient|/error)</c>.</summary>
    internal static double Normal(double coefficient, double error) => SquaredRatioTail.TwoSidedOverError(coefficient, error);

    /// <summary><c>2·T̄_df(|coefficient|/error)</c>, the F(1, df) tail of its square.</summary>
    internal static double Student(double coefficient, double error, double df) =>
        2.0 * SquaredRatioTail.UpperTailOfQuotient(
            Math.Abs(coefficient), error, df, static (x, d) => Distributions.StudentSf(x, d), static (x, d) => Distributions.StudentPdf(x, d));

    /// <summary>Student's tail capped at one where <paramref name="debiased"/>, as linearmodels caps it, else the normal one.</summary>
    internal static double TwoSided(double coefficient, double error, bool debiased, int residualDf) =>
        debiased ? Math.Min(1.0, Student(coefficient, error, residualDf)) : Normal(coefficient, error);

    /// <summary>
    /// The p-value of a test of one restriction, <paramref name="coefficient"/> = 0, whose statistic is its square over
    /// <paramref name="variance"/>: the coefficient's own two-sided p-value where the ratio can be held, so the test and
    /// the coefficient's row agree; <see langword="null"/> where it cannot, or the statistic is not positive and finite,
    /// and the caller's own tail stands.
    /// </summary>
    internal static double? OneRestriction(double coefficient, double variance, double statistic, bool student, int df) =>
        SquaredRatioTail.CanHold(coefficient, variance) && statistic > 0.0 && statistic <= double.MaxValue
            ? TwoSided(coefficient, Math.Sqrt(variance), student, df)
            : null;
}
