using Lodestar.Stats.Regression.Internal;

// CS0618: FisherSf is the F tail's name in the published Lodestar.Stats this package builds against, obsolete in the
// working tree (#1217); the call moves to FisherSnedecorSf with the floor.
#pragma warning disable CS0618

namespace Lodestar.Stats.Regression;

/// <summary>
/// Ordinary least squares with the inference table on top of it, at
/// <c>statsmodels.api.OLS</c> parity.
/// </summary>
/// <remarks>
/// Spans in, one summary out. The estimate is the cheap half: what this returns that a
/// solver does not is the covariance of the estimates, and the tail probabilities read on it.
/// </remarks>
public static class OrdinaryLeastSquares
{
    /// <summary>Fits a linear model and reports what a summary table holds.</summary>
    /// <param name="design">The regressors, row-major: <paramref name="featureCount"/> values per row, with no constant column of your own.</param>
    /// <param name="response">One observed value per row of <paramref name="design"/>.</param>
    /// <param name="featureCount">How many regressors each row carries.</param>
    /// <param name="options">Whether to fit an intercept and at what confidence; <see langword="null"/> fits one at 0.95.</param>
    /// <returns>The fitted model, with its standard errors, t statistics, p-values, intervals and VIFs.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="featureCount"/> is not positive, or a value of <paramref name="design"/> or <paramref name="response"/> is NaN or infinite.</exception>
    /// <exception cref="ArgumentException"><paramref name="design"/> is not a whole number of rows, <paramref name="response"/> has a different length, <paramref name="options"/> sets <see cref="OlsOptions.HacLags"/> or <see cref="OlsOptions.SmallSampleCorrection"/> for a type that does not read it or asks for <see cref="CovarianceType.Hac"/> without lags or <see cref="CovarianceType.Cluster"/> without labels, there are no residual degrees of freedom left, a column of the design, intercept included, is collinear with the columns before it, or a copy of the design the fit makes — the VIFs' on their QR fallback, or with its intercept on the reflection fallback or for a robust covariance — is more cells than one array holds.</exception>
    /// <remarks>
    /// Solved through the normal equations when a bound on the column-scaled design's condition number
    /// stays within 200, and through Householder reflections of the design otherwise: forming
    /// <c>XᵀX</c> squares its condition number, which the near-collinear designs a VIF exists to
    /// report cannot afford. <c>statsmodels</c> solves through a pseudo-inverse.
    /// </remarks>
    public static OlsSummary Fit(
        ReadOnlySpan<double> design,
        ReadOnlySpan<double> response,
        int featureCount,
        OlsOptions? options = null)
    {
        Guard.NotLessThan(featureCount, 1);
        OlsOptions settings = options ?? new OlsOptions();
        int rowCount = LeastSquares.FiniteRows(design, response, featureCount);
        int parameterCount = featureCount + (settings.WithIntercept ? 1 : 0);

        RequireResidualDegreesOfFreedom(rowCount, parameterCount, nameof(design));
        CheckCovariance(settings, default, clustered: false, rowCount, nameof(options));

        return Summarise(
            design,
            response,
            TotalSumOfSquares(response, settings.WithIntercept),
            featureCount,
            settings);
    }

    /// <summary>Fits a linear model whose rows fall in clusters, and reports what a summary table holds.</summary>
    /// <param name="design">The regressors, row-major: <paramref name="featureCount"/> values per row, with no constant column of your own.</param>
    /// <param name="response">One observed value per row of <paramref name="design"/>.</param>
    /// <param name="clusters">One cluster label per row of <paramref name="design"/>; any integers, in any order, at least two distinct.</param>
    /// <param name="featureCount">How many regressors each row carries.</param>
    /// <param name="options">Whether to fit an intercept, the correction and the confidence; its <see cref="OlsOptions.CovarianceType"/> must be <see cref="CovarianceType.Cluster"/>.</param>
    /// <returns>The fitted model, with cluster-robust standard errors, z statistics, p-values, intervals and VIFs.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="featureCount"/> is not positive, or a value of <paramref name="design"/> or <paramref name="response"/> is NaN or infinite.</exception>
    /// <exception cref="ArgumentException"><paramref name="design"/> is not a whole number of rows, <paramref name="response"/> or <paramref name="clusters"/> has a different length, <paramref name="clusters"/> names fewer than two clusters, <paramref name="options"/> asks for another covariance, no residual degrees of freedom are left, a column of the design, intercept included, is collinear with the columns before it, or a copy of the design the fit makes — the VIFs' on their QR fallback, or with its intercept on the reflection fallback or for a robust covariance — is more cells than one array holds.</exception>
    /// <remarks>
    /// <c>statsmodels</c>' <c>fit(cov_type="cluster", cov_kwds={"groups": clusters})</c>. The labels only say which rows
    /// share a cluster, so relabelling them changes nothing.
    /// </remarks>
    public static OlsSummary Fit(
        ReadOnlySpan<double> design,
        ReadOnlySpan<double> response,
        ReadOnlySpan<int> clusters,
        int featureCount,
        OlsOptions options)
    {
        Guard.NotLessThan(featureCount, 1);
        Guard.NotNull(options);
        int rowCount = LeastSquares.Rows(design, response, featureCount);
        ClusterLabels.RequireLength(clusters.Length, rowCount);
        LeastSquares.RequireFinite(design, response, featureCount);
        int parameterCount = featureCount + (options.WithIntercept ? 1 : 0);
        RequireResidualDegreesOfFreedom(rowCount, parameterCount, nameof(design));
        ClusterLabels? labels = CheckCovariance(options, clusters, clustered: true, rowCount, nameof(options));

        return Summarise(
            design,
            response,
            TotalSumOfSquares(response, options.WithIntercept),
            featureCount,
            options,
            labels);
    }

    /// <summary>Refuses the options a covariance type does not take, and makes the cluster labels dense.</summary>
    /// <param name="settings">The options, defaults resolved.</param>
    /// <param name="clusters">The labels the caller passed, their length judged with the design's; empty through an overload without them.</param>
    /// <param name="clustered">Whether the call came through an overload taking labels.</param>
    /// <param name="rowCount">Rows in the design.</param>
    /// <param name="optionsName">The public parameter the options arrived in, named by the exception.</param>
    /// <returns>The labels renumbered from zero in first-seen order, or <see langword="null"/> for an unclustered call.</returns>
    /// <exception cref="ArgumentException">The options and the overload disagree, or the labels name one cluster.</exception>
    internal static ClusterLabels? CheckCovariance(
        OlsOptions settings, ReadOnlySpan<int> clusters, bool clustered, int rowCount, string optionsName)
    {
        CovarianceType type = settings.CovarianceType;
        if ((type == CovarianceType.Hac) != settings.HacLags.HasValue)
        {
            throw new ArgumentException(
                $"HacLags is set with covariance type {type}; it is required with Hac and read by nothing else.",
                optionsName);
        }

        if (settings.SmallSampleCorrection.HasValue && type is not (CovarianceType.Hac or CovarianceType.Cluster))
        {
            throw new ArgumentException(
                $"SmallSampleCorrection is set with covariance type {type}, which has no correction to switch.",
                optionsName);
        }

        if ((type == CovarianceType.Cluster) != clustered)
        {
            throw new ArgumentException(
                clustered
                    ? $"Cluster labels were passed with covariance type {type}, which does not read them."
                    : "The Cluster covariance needs one label per row, through the overload that takes them.",
                optionsName);
        }

        return clustered ? ClusterLabels.Dense(clusters, rowCount) : null;
    }

    /// <summary>Refuses a design with no residual degree of freedom left.</summary>
    /// <exception cref="ArgumentException">No residual degree of freedom is left.</exception>
    internal static void RequireResidualDegreesOfFreedom(int rowCount, int parameterCount, string parameterName)
    {
        int residualDegreesOfFreedom = rowCount - parameterCount;
        if (residualDegreesOfFreedom < 1)
        {
            throw new ArgumentException(
                $"{rowCount} rows fit {parameterCount} parameters with {residualDegreesOfFreedom} degrees "
                + "of freedom left, and every standard error here divides by that.",
                parameterName);
        }
    }

    /// <summary>Everything from the solve onward, shared by the ordinary and the weighted fit.</summary>
    /// <param name="design">The regressors as the caller gave them, row-major, with no constant column.</param>
    /// <param name="response">The response as the caller gave it.</param>
    /// <param name="totalSumOfSquares">The denominator of R², which a weighted fit centres on its weighted mean.</param>
    /// <param name="featureCount">Regressors per row.</param>
    /// <param name="settings">The options the caller passed, defaults resolved.</param>
    /// <param name="clusters">The dense cluster labels of a cluster fit; <see langword="null"/> otherwise.</param>
    /// <param name="weights">The weighted fit's weights, applied inside the solve rather than to a copy; empty otherwise.</param>
    internal static OlsSummary Summarise(
        ReadOnlySpan<double> design,
        ReadOnlySpan<double> response,
        double totalSumOfSquares,
        int featureCount,
        OlsOptions settings,
        ClusterLabels? clusters = null,
        ReadOnlySpan<double> weights = default)
    {
        int rowCount = response.Length;
        int parameterCount = featureCount + (settings.WithIntercept ? 1 : 0);
        (double[] coefficients, double[] inverseUpper) =
            LeastSquares.Solve(design, rowCount, featureCount, settings.WithIntercept, response, weights);

        double[] residuals = Residuals(design, rowCount, featureCount, response, coefficients, weights);

        // The robust covariances read the design row by row, so it is built — and whitened — only for them.
        double[]? robustMatrix = settings.CovarianceType == CovarianceType.Nonrobust
            ? null
            : Whiten(LeastSquares.Design(design, rowCount, featureCount, settings.WithIntercept, nameof(design)), rowCount, parameterCount, weights);

        return Tabulate(
            new SolvedFit(coefficients, inverseUpper, residuals, robustMatrix, clusters)
            {
                ConstantResponse = settings.WithIntercept && IsConstant(response, weights),
            },
            Vif(design, rowCount, featureCount, settings.WithIntercept),
            totalSumOfSquares,
            rowCount,
            settings);
    }

    /// <summary>What the table is read from: the estimate, R⁻¹, the residuals, and the matrix a robust covariance reads.</summary>
    /// <param name="Coefficients">The estimate, intercept first.</param>
    /// <param name="InverseUpper">R⁻¹, or U⁻¹ from the normal equations, row-major.</param>
    /// <param name="RowResiduals">The residuals of the rows the solve ran on — whitened for a weighted or generalized fit.</param>
    /// <param name="RobustMatrix">Those rows' design, intercept column included, when a robust covariance is asked for.</param>
    /// <param name="Clusters">The dense cluster labels of a cluster fit; <see langword="null"/> otherwise.</param>
    internal readonly record struct SolvedFit(
        double[] Coefficients,
        double[] InverseUpper,
        double[] RowResiduals,
        double[]? RobustMatrix,
        ClusterLabels? Clusters = null)
    {
        /// <summary>Whether a fit with an intercept was given a response that does not vary, which leaves its F undefined.</summary>
        public bool ConstantResponse { get; init; }
    }

    /// <summary>Whether every value equals the first, compared exactly, as the rounded total of squares rarely is zero.</summary>
    internal static bool IsConstant(ReadOnlySpan<double> values) => IsConstant(values, default);

    /// <summary>Whether every value a positive weight keeps equals the first such, every value where no weights are given.</summary>
    /// <remarks>A zero weight removes its row from the fit, so a response constant on the others is constant to it (Review A pass 26).</remarks>
    internal static bool IsConstant(ReadOnlySpan<double> values, ReadOnlySpan<double> weights)
    {
        bool seen = false;
        double first = 0.0;
        for (int i = 0; i < values.Length; i++)
        {
            if (!weights.IsEmpty && !(weights[i] > 0.0))
            {
                continue;
            }

            // S1244: the exact test, the point of reading the response rather than its rounded total.
#pragma warning disable S1244
            if (seen && values[i] != first)
#pragma warning restore S1244
            {
                return false;
            }

            first = values[i];
            seen = true;
        }

        return true;
    }

    /// <summary>The inference table on top of a solved fit, shared by the ordinary, weighted and generalized fits.</summary>
    internal static OlsSummary Tabulate(
        SolvedFit fit, double[] varianceInflationFactors, double totalSumOfSquares, int rowCount, OlsOptions settings)
    {
        double[] coefficients = fit.Coefficients;
        double[] inverseUpper = fit.InverseUpper;
        double[] residuals = fit.RowResiduals;
        int parameterCount = coefficients.Length;
        int residualDegreesOfFreedom = rowCount - parameterCount;
        double residualSumOfSquares = Dot(residuals, residuals);
        double residualVariance = residualSumOfSquares / residualDegreesOfFreedom;
        double residualStandardError = Math.Sqrt(residualVariance);

        bool robust = fit.RobustMatrix is not null;
        SandwichParts? sandwich = robust ? RobustSandwich(fit, rowCount, settings) : null;
        double[]? covariance = sandwich?.Covariance;

        // The covariance's diagonal, or R⁻¹'s squared norms times RSS over its degrees of freedom, held (#1858).
        double[] norms = covariance is null
            ? LeastSquares.SquaredNorms(inverseUpper, parameterCount)
            : Diagonal(covariance, parameterCount);
        double dispersion = covariance is null ? residualVariance : 1.0;
        var standardErrors = new double[parameterCount];

        var tStatistics = new double[parameterCount];
        var pValues = new double[parameterCount];
        var lower = new double[parameterCount];
        var upper = new double[parameterCount];
        double multiplier = robust
            ? CriticalValue.TwoSided(settings.ConfidenceLevel)
            : CriticalValue.TwoSidedStudent(settings.ConfidenceLevel, residualDegreesOfFreedom);

        // An exact fit's robust covariance is zero: each coefficient's Wald test, as the joint one, is undefined (#1779).
        bool undefined = sandwich is { ZeroBlock: true };
        for (int j = 0; j < parameterCount; j++)
        {
            double variance = norms[j] * dispersion;
            standardErrors[j] = Math.Sqrt(variance);
            (double High, double Low) held = covariance is null
                ? SquaredRatioTail.HeldProduct(norms[j], residualSumOfSquares, residualDegreesOfFreedom)
                : (variance, 0.0);
            (tStatistics[j], pValues[j]) = CoefficientTest(
                coefficients[j], held, standardErrors[j], robust, undefined, residualDegreesOfFreedom);
            lower[j] = coefficients[j] - (multiplier * standardErrors[j]);
            upper[j] = coefficients[j] + (multiplier * standardErrors[j]);
        }

        // A constant response under an intercept leaves R² undefined, residuals exactly zero or not: 0/0 at best (pass 26).
        double rSquared = fit.ConstantResponse ? double.NaN : 1.0 - (residualSumOfSquares / totalSumOfSquares);
        int modelDegreesOfFreedom = parameterCount - (settings.WithIntercept ? 1 : 0);
        // Cluster scores sum to zero, so G clusters span G − 1 directions; the F reads its denominator on that count.
        int? clusterDegreesOfFreedom = fit.Clusters is { } grouped ? grouped.Count - 1 : null;
        (double fStatistic, int numeratorDegreesOfFreedom) = sandwich is null
            ? (HomoskedasticF(fit.ConstantResponse, totalSumOfSquares, residualSumOfSquares, residuals, modelDegreesOfFreedom, residualDegreesOfFreedom), modelDegreesOfFreedom)
            : RobustCovariance.Wald(sandwich, coefficients, settings.WithIntercept);

        int denominatorDegreesOfFreedom = clusterDegreesOfFreedom ?? residualDegreesOfFreedom;
        // A robust F of one restriction is one slope's square: F(1, df)'s tail is Student's at the slope over the root of
        // its variance, held past a double (#1854, #1858). The homoskedastic F reads sums of squares, no such quotient.
        int offset = settings.WithIntercept ? 1 : 0;
        double? single = covariance is not null && numeratorDegreesOfFreedom == 1 && parameterCount - offset == 1
            ? CoefficientTail.OneRestriction(
                coefficients[offset], covariance[(offset * parameterCount) + offset], fStatistic, student: true, denominatorDegreesOfFreedom)
            : null;

        return new OlsSummary
        {
            Coefficients = coefficients,
            StandardErrors = standardErrors,
            TStatistics = tStatistics,
            PValues = pValues,
            ConfidenceLower = lower,
            ConfidenceUpper = upper,
            VarianceInflationFactors = varianceInflationFactors,
            CovarianceType = settings.CovarianceType,
            HasIntercept = settings.WithIntercept,
            ConfidenceLevel = settings.ConfidenceLevel,
            RSquared = rSquared,
            AdjustedRSquared = AdjustedRSquared(rSquared, rowCount, parameterCount, settings.WithIntercept),
            FStatistic = fStatistic,
            // Rank zero, an exact fit's zero covariance, leaves no numerator degree of freedom to read a tail on.
            FPValue = numeratorDegreesOfFreedom < 1
                ? double.NaN
                : single ?? Distributions.FisherSf(fStatistic, numeratorDegreesOfFreedom, denominatorDegreesOfFreedom),
            FNumeratorDegreesOfFreedom = numeratorDegreesOfFreedom,
            ResidualDegreesOfFreedom = residualDegreesOfFreedom,
            ResidualStandardError = residualStandardError,
        };
    }

    /// <summary>
    /// statsmodels' <c>mse_model / mse_resid</c>, <c>((TSS − RSS)/df_model)/(RSS/df_resid)</c>; <c>+∞</c> where every
    /// residual is exactly zero, as the panel's and the IV unadjusted tests; NaN on a constant response under an intercept.
    /// </summary>
    /// <remarks>
    /// Not <c>R²/df_model/((1 − R²)/df_resid)</c>, whose <c>1 − R²</c> read <c>+∞</c> on a noisy fit beside a far row (Review
    /// A pass 12). Under an intercept, every value a positive weight keeps equal leaves nothing to explain (decision 0010):
    /// it read <c>−df_resid</c> off the rounding, −98 on 100 rows of 5, as statsmodels does, main −84.65 at 0.1 (passes 23, 25).
    /// </remarks>
    private static double HomoskedasticF(
        bool constantResponse, double totalSumOfSquares, double residualSumOfSquares, double[] residuals, int modelDf, int residualDf)
    {
        if (ExactFit.Vanishes(residuals))
        {
            return double.PositiveInfinity;
        }

        return constantResponse
            ? double.NaN
            : (totalSumOfSquares - residualSumOfSquares) / modelDf / (residualSumOfSquares / residualDf);
    }

    /// <summary>One coefficient's t statistic and two-sided p-value, both NaN where its covariance is an exact fit's zero.</summary>
    private static (double T, double P) CoefficientTest(
        double coefficient, (double High, double Low) variance, double error, bool robust, bool undefined, int residualDegreesOfFreedom)
    {
        if (undefined)
        {
            return (double.NaN, double.NaN);
        }

        double t = coefficient / error;
        // The tail of the coefficient over the root of its variance held past a double, which it amplifies t²-fold (#1858).
        return (t, CoefficientTail.TwoSided(coefficient, variance.High, variance.Low, error, student: !robust, residualDegreesOfFreedom));
    }

    /// <summary>The robust covariance a fit asked for: its filling, the shared bread, and the type's small-sample factor.</summary>
    private static SandwichParts RobustSandwich(SolvedFit fit, int rowCount, OlsOptions settings)
    {
        double[] matrix = fit.RobustMatrix!;
        int parameterCount = fit.Coefficients.Length;
        double degreesOfFreedomFactor = (double)rowCount / (rowCount - parameterCount);
        // Rows interpolated: the covariance is zero in exact arithmetic, whatever rounding leaves (#1779 pass 8).
        if (Interpolates(matrix, parameterCount, rowCount))
        {
            return SandwichParts.Zero(parameterCount);
        }

        // Every residual the filling reads exactly zero leaves it zero (#1779, #1784), but where HC2 or HC3 divides by a
        // leverage of exactly one, whose 0/0 reads NaN as statsmodels' does (#1779 pass 10). Null but for HC2 and HC3.
        double[]? divisors = RobustCovariance.Divisors(matrix, fit.InverseUpper, rowCount, parameterCount, settings.CovarianceType);
        if (ExactFit.Vanishes(fit.RowResiduals) && !RobustCovariance.HasZeroDivisor(divisors))
        {
            return SandwichParts.Zero(parameterCount);
        }

        if (settings.CovarianceType == CovarianceType.Cluster)
        {
            ClusterLabels clusters = fit.Clusters
                ?? throw new InvalidOperationException("A Cluster fit reached its covariance without its labels.");
            (double[] clustered, int spanning, double[] sums) =
                RobustCovariance.ClusterMeat(matrix, fit.RowResiduals, clusters.Labels, parameterCount, clusters.Count);
            double? clusterCorrection = settings.SmallSampleCorrection ?? true
                ? (double)clusters.Count / (clusters.Count - 1) * ((rowCount - 1.0) / (rowCount - parameterCount))
                : null;
            int clusterRank = Math.Max(0, spanning - 1);
            return RobustCovariance.Sandwich(
                clustered, fit.InverseUpper, parameterCount, clusterCorrection, clusterRank, ClusterScores(fit, sums, clusters));
        }

        if (settings.CovarianceType == CovarianceType.Hac)
        {
            int lags = settings.HacLags!.Value;
            double[] hac = RobustCovariance.HacMeat(matrix, fit.RowResiduals, rowCount, parameterCount, lags);
            return RobustCovariance.Sandwich(
                hac, fit.InverseUpper, parameterCount, settings.SmallSampleCorrection == true ? degreesOfFreedomFactor : null,
                null, () => HacScores(fit, matrix, rowCount, lags));
        }

        double[] meat = RobustCovariance.HeteroskedasticMeat(matrix, divisors, fit.RowResiduals, rowCount, parameterCount);
        return RobustCovariance.Sandwich(
            meat, fit.InverseUpper, parameterCount, settings.CovarianceType == CovarianceType.Hc1 ? degreesOfFreedomFactor : null,
            null, () => RobustCovariance.HeteroskedasticScores(
                matrix, divisors, fit.RowResiduals, Magnitudes(fit, matrix), rowCount, parameterCount));
    }

    // The score rows are built only by a test short of full rank; each closure is made here, off the fit's own frame.
    private static Func<ScoreRows> ClusterScores(SolvedFit fit, double[] sums, ClusterLabels clusters) =>
        () => new ScoreRows(
            sums,
            RobustCovariance.AbsoluteClusterSums(
                fit.RobustMatrix!, Magnitudes(fit, fit.RobustMatrix!), clusters.Labels, fit.Coefficients.Length, clusters.Count),
            clusters.Count);

    private static double[] Magnitudes(SolvedFit fit, double[] matrix) =>
        RobustCovariance.ResidualMagnitudes(matrix, fit.RowResiduals, fit.Coefficients, fit.RowResiduals.Length);

    private static ScoreRows HacScores(SolvedFit fit, double[] matrix, int rowCount, int lags)
    {
        int parameterCount = fit.Coefficients.Length;
        (double[] rows, int count) = RobustCovariance.HacScores(matrix, fit.RowResiduals, rowCount, parameterCount, lags, absolute: false);
        (double[] sizes, _) = RobustCovariance.HacScores(matrix, Magnitudes(fit, matrix), rowCount, parameterCount, lags, absolute: true);
        return new ScoreRows(rows, sizes, count);
    }

    /// <summary>Whether no more rows than parameters carry a regressor that is not zero, so the fit interpolates them.</summary>
    /// <remarks>
    /// A row of zeros, as a zero weight leaves, scores zero; the others, as many as the parameters, are fitted exactly,
    /// so every residual and the covariance with them are zero in exact arithmetic, whatever rounding leaves (pass 8).
    /// </remarks>
    private static bool Interpolates(double[] matrix, int parameterCount, int rowCount) =>
        IvScores.Spanning(matrix, parameterCount, rowCount, stopPast: parameterCount) <= parameterCount;

    /// <summary>Fits a linear model and reports the estimates and their standard errors, without the inference table.</summary>
    /// <param name="design">The regressors, row-major: <paramref name="featureCount"/> values per row, with no constant column of your own.</param>
    /// <param name="response">One observed value per row of <paramref name="design"/>.</param>
    /// <param name="featureCount">How many regressors each row carries.</param>
    /// <param name="withIntercept">Whether to fit a constant, prepended to the coefficients. Default true.</param>
    /// <returns>The coefficients, their standard errors and t statistics, and the residual sum of squares.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="featureCount"/> is not positive, or a value of <paramref name="design"/> or <paramref name="response"/> is NaN or infinite.</exception>
    /// <exception cref="ArgumentException"><paramref name="design"/> is not a whole number of rows, <paramref name="response"/> has a different length, there are no residual degrees of freedom left, a column of <paramref name="design"/> lies within rounding of the span of the columns before it, or the design it forms, rows times parameters, is more cells than one array holds.</exception>
    /// <remarks>
    /// Always the Householder reflections <see cref="Fit(ReadOnlySpan{double}, ReadOnlySpan{double}, int, OlsOptions)"/> falls back to, for a caller fitting many regressions and
    /// reading a coefficient, a t statistic or a likelihood from each. It skips what <see cref="Fit(ReadOnlySpan{double}, ReadOnlySpan{double}, int, OlsOptions)"/>
    /// adds on top — p-values, intervals, R², the F test, the VIFs and the robust covariances — and agrees with
    /// <see cref="Fit(ReadOnlySpan{double}, ReadOnlySpan{double}, int, OlsOptions)"/> on the numbers it keeps to rounding, not to the bit, when that fit took the normal equations.
    /// A rank-deficient or collinear design is refused here as it is there (#979).
    /// </remarks>
    public static OlsEstimate Estimate(
        ReadOnlySpan<double> design,
        ReadOnlySpan<double> response,
        int featureCount,
        bool withIntercept = true)
    {
        Guard.NotLessThan(featureCount, 1);
        (double[] coefficients, double[] standardErrors, double[] tStatistics, double residualSumOfSquares, int residualDegreesOfFreedom) =
            HouseholderEstimate.Fit(design, response, featureCount, withIntercept);

        return new OlsEstimate
        {
            Coefficients = coefficients,
            StandardErrors = standardErrors,
            TStatistics = tStatistics,
            ResidualSumOfSquares = residualSumOfSquares,
            ResidualDegreesOfFreedom = residualDegreesOfFreedom,
            HasIntercept = withIntercept,
        };
    }

    /// <summary>A covariance's diagonal, whose square roots are the standard errors.</summary>
    private static double[] Diagonal(double[] covariance, int order)
    {
        var variances = new double[order];
        for (int i = 0; i < order; i++)
        {
            variances[i] = covariance[(i * order) + i];
        }

        return variances;
    }

    /// <summary>What the model leaves unexplained, row by row.</summary>
    private static double[] Residuals(
        ReadOnlySpan<double> design,
        int rowCount,
        int featureCount,
        ReadOnlySpan<double> response,
        double[] coefficients,
        ReadOnlySpan<double> weights)
    {
        int first = coefficients.Length - featureCount;
        var residuals = new double[rowCount];
        for (int row = 0; row < rowCount; row++)
        {
            double fitted = first == 1 ? coefficients[0] : 0.0;
            int at = row * featureCount;
            for (int column = 0; column < featureCount; column++)
            {
                fitted += design[at + column] * coefficients[column + first];
            }

            // A weighted residual is the whitened one, √w·(y − ŷ), which is what the variance and HC read.
            residuals[row] = weights.IsEmpty ? response[row] - fitted : Math.Sqrt(weights[row]) * (response[row] - fitted);
        }

        return residuals;
    }

    /// <summary>The design scaled row by row by the square root of its weight, for the robust covariances that read it; the design itself when unweighted.</summary>
    private static double[] Whiten(double[] matrix, int rowCount, int parameterCount, ReadOnlySpan<double> weights)
    {
        if (weights.IsEmpty)
        {
            return matrix;
        }

        var whitened = new double[matrix.Length];
        for (int row = 0; row < rowCount; row++)
        {
            double root = Math.Sqrt(weights[row]);
            int start = row * parameterCount;
            for (int column = 0; column < parameterCount; column++)
            {
                whitened[start + column] = matrix[start + column] * root;
            }
        }

        return whitened;
    }

    /// <summary>R²'s denominator — centred against the mean, or against zero with no intercept.</summary>
    private static double TotalSumOfSquares(ReadOnlySpan<double> response, bool withIntercept)
    {
        double total = 0.0;
        if (withIntercept)
        {
            double mean = 0.0;
            for (int i = 0; i < response.Length; i++)
            {
                mean += response[i];
            }

            mean /= response.Length;
            for (int i = 0; i < response.Length; i++)
            {
                double deviation = response[i] - mean;
                total += deviation * deviation;
            }
        }
        else
        {
            for (int i = 0; i < response.Length; i++)
            {
                total += response[i] * response[i];
            }
        }

        return total;
    }

    /// <summary>R-squared penalised for the parameters spent reaching it.</summary>
    private static double AdjustedRSquared(
        double rSquared, int rowCount, int parameterCount, bool withIntercept)
    {
        // With no intercept the uncentred R-squared is adjusted against n rather than n-1,
        // which is statsmodels' rule and the reason the two forms differ by more than a term.
        int total = withIntercept ? rowCount - 1 : rowCount;
        return 1.0 - ((1.0 - rSquared) * total / (rowCount - parameterCount));
    }

    /// <summary>One VIF per regressor, read off a single decomposition of the standardised block.</summary>
    /// <remarks>
    /// The design is standardised first, which is what
    /// <c>statsmodels.stats.outliers_influence.variance_inflation_factor</c> does since 0.15.0.
    /// With an intercept that is a no-op on the answer — an affine change of the regressors
    /// leaves R² alone once a constant absorbs the shift — and without one it is the whole
    /// difference between this and the textbook formula.
    /// </remarks>
    internal static double[] Vif(ReadOnlySpan<double> design, int rowCount, int regressorCount, bool withIntercept)
    {
        var factors = new double[regressorCount];
        if (regressorCount == 1 && !withIntercept)
        {
            // statsmodels raises a ValueError here: nothing is left to explain the only
            // regressor. NaN, because one undefined diagnostic does not sink a valid fit.
            factors[0] = double.NaN;
            return factors;
        }

        // long-comment: why one decomposition replaces one regression per regressor (#591).
        // Reached only when the Gram route above declines: a factor past its ceiling, or a Gram matrix
        // that is not safely positive definite — the near-perfectly collinear designs the clip is for.
        // For standardised Z the correlation matrix is ZᵀZ/n, and a VIF is a diagonal entry of
        // its inverse — the same number the auxiliary regression of a column on the others
        // reaches the long way round. Through the QR that is Zᵀ Z = RᵀR, so (ZᵀZ)⁻¹ = R⁻¹R⁻ᵀ and
        // the j-th diagonal is the squared norm of R⁻¹'s j-th row. The intercept's column drops
        // out rather than being held out: standardised regressors are centred, so a constant
        // explains none of them. Measured against tests/oracles/stats_ols.json, the identity
        // agrees with the regressions to 1.3e-12 relative on the near-collinear case whose VIF
        // is 6e4, and to 3.4e-15 or better on the other five — inside the corpus's own 1e-9.
        if (TryGramFactors(design, rowCount, regressorCount, factors))
        {
            return factors;
        }

        double[] standardised = StandardiseRegressors(design, rowCount, regressorCount);
        double[] columns = LeastSquares.ColumnMajor(standardised, rowCount, regressorCount);
        LeastSquares.Triangularize(columns, rowCount, regressorCount, projected: null);
        double[] inverseUpper = LeastSquares.InvertUpper(
            LeastSquares.Upper(columns, rowCount, regressorCount), regressorCount);

        for (int column = 0; column < regressorCount; column++)
        {
            double total = 0.0;
            for (int k = column; k < regressorCount; k++)
            {
                double entry = inverseUpper[(column * regressorCount) + k];
                total += entry * entry;
            }

            factors[column] = Clip(rowCount * total);
        }

        return factors;
    }

    /// <summary>The largest factor the Gram route is trusted to report; past it the QR route answers.</summary>
    /// <remarks>
    /// The Gram matrix squares the standardised block's condition number, so a factor near <c>κ</c> carries a
    /// relative error near <c>κ·ε</c>. Measured on the corpus's near-collinear case, a VIF of 5.9e4 lands 2.8e-11
    /// from statsmodels' (the QR route: 1.3e-12), so a ceiling of 1e5 keeps the Gram route near 5e-11, twenty
    /// times inside the corpus's 1e-9 (#782).
    /// </remarks>
    private const double GramFactorCeiling = 1e5;

    /// <summary>The VIFs from the regressors' Gram matrix, <c>n·diag((ZᵀZ)⁻¹)</c>, when that route is safe.</summary>
    /// <returns><see langword="false"/>, leaving <paramref name="factors"/> to the QR route, when the Gram matrix is not safely positive definite or a factor passes <see cref="GramFactorCeiling"/>.</returns>
    /// <remarks>
    /// Two passes over the rows and a <c>p × p</c> factorization, where the QR route is a standardised copy and
    /// reflections over every row: the VIFs were two fifths of a weighted fit's remaining time at 2 000 rows (#782).
    /// The standardisation is the same as <see cref="StandardiseRegressors"/>, applied inside the sums.
    /// </remarks>
    private static bool TryGramFactors(ReadOnlySpan<double> design, int rowCount, int order, double[] factors)
    {
        double[] gram = StandardisedGram(design, rowCount, order);
        if (!LeastSquares.TryUpperCholesky(gram, order))
        {
            return false;
        }

        // G = UᵀU, so G⁻¹ = U⁻¹U⁻ᵀ and its j-th diagonal is the squared norm of U⁻¹'s j-th row, as in the QR route.
        double[] inverseUpper = LeastSquares.InvertUpper(gram, order);
        for (int column = 0; column < order; column++)
        {
            double total = 0.0;
            for (int k = column; k < order; k++)
            {
                double entry = inverseUpper[(column * order) + k];
                total += entry * entry;
            }

            double factor = rowCount * total;
            if (!(factor <= GramFactorCeiling))
            {
                return false;
            }

            factors[column] = Clip(factor);
        }

        return true;
    }

    /// <summary><c>ZᵀZ</c> for the standardised regressors, row-major and symmetric, without forming <c>Z</c>.</summary>
    /// <remarks>
    /// Two passes over the rows whatever the regressor count: the means, then the centred cross-products, whose
    /// diagonal is each column's variance. Standardising is dividing those by the spreads afterwards, not per row.
    /// A column whose population spread is at or below 1e-10 is left uncentred and unscaled, as
    /// <see cref="StandardiseRegressors"/> leaves it.
    /// </remarks>
    private static double[] StandardisedGram(ReadOnlySpan<double> design, int rowCount, int order)
    {
        var mean = new double[order];
        for (int row = 0; row < rowCount; row++)
        {
            int at = row * order;
            for (int column = 0; column < order; column++)
            {
                mean[column] += design[at + column];
            }
        }

        for (int column = 0; column < order; column++)
        {
            mean[column] /= rowCount;
        }

        double[] centred = CentredCrossProducts(design, rowCount, mean);
        var spread = new double[order];
        bool allVary = true;
        for (int column = 0; column < order; column++)
        {
            spread[column] = Math.Sqrt(centred[(column * order) + column] / rowCount);
            allVary &= spread[column] > 1e-10;
        }

        if (!allVary)
        {
            // Rare: redo the sums with the constant columns left as they stand rather than centred.
            for (int column = 0; column < order; column++)
            {
                if (!(spread[column] > 1e-10))
                {
                    mean[column] = 0.0;
                    spread[column] = 1.0;
                }
            }

            centred = CentredCrossProducts(design, rowCount, mean);
        }

        var gram = new double[order * order];
        for (int i = 0; i < order; i++)
        {
            for (int j = i; j < order; j++)
            {
                double value = centred[(i * order) + j] / (spread[i] * spread[j]);
                gram[(i * order) + j] = value;
                gram[(j * order) + i] = value;
            }
        }

        return gram;
    }

    /// <summary><c>Σ (xᵢ − mᵢ)(xⱼ − mⱼ)</c> over the regressor columns, upper triangle, one pass over the rows.</summary>
    private static double[] CentredCrossProducts(ReadOnlySpan<double> design, int rowCount, double[] mean)
    {
        int order = mean.Length;
        var sums = new double[order * order];
        var deviation = new double[order];
        for (int row = 0; row < rowCount; row++)
        {
            int at = row * order;
            for (int column = 0; column < order; column++)
            {
                deviation[column] = design[at + column] - mean[column];
            }

            for (int i = 0; i < order; i++)
            {
                double di = deviation[i];
                for (int j = i; j < order; j++)
                {
                    sums[(i * order) + j] += di * deviation[j];
                }
            }
        }

        return sums;
    }

    /// <summary>The ceiling a perfectly collinear pair reaches, rather than an infinity.</summary>
    /// <remarks>
    /// The reference clips the explained fraction at <c>1 - 1e-15</c> before dividing, so this
    /// is that quotient rather than a round number: subtracting 1e-15 from one lands on the
    /// neighbouring double, not on 1e-15 exactly, and the cap inherits the difference.
    /// </remarks>
    private const double MaximumFactor = 1.0 / (1.0 - (1.0 - 1e-15));

    /// <summary>A factor held inside the range an explained fraction in [0, 1) can produce.</summary>
    private static double Clip(double factor) =>
        double.IsNaN(factor) ? MaximumFactor : Math.Min(Math.Max(factor, 1.0), MaximumFactor);

    /// <summary>The regressor columns alone, each centred and scaled to unit spread.</summary>
    /// <remarks>
    /// The spread is the population standard deviation, and the 1e-10 floor is the reference's:
    /// a column that does not vary is left as it stands rather than divided by zero.
    /// </remarks>
    private static double[] StandardiseRegressors(ReadOnlySpan<double> design, int rowCount, int regressorCount)
    {
        // The QR fallback's copy, which a span over native memory can outgrow: refused where it is made (#1614).
        var working = new double[TableLength.Of(rowCount, regressorCount, nameof(design))];

        for (int column = 0; column < regressorCount; column++)
        {
            int source = column;
            double mean = 0.0;
            for (int row = 0; row < rowCount; row++)
            {
                mean += design[(row * regressorCount) + source];
            }

            mean /= rowCount;

            double variance = 0.0;
            for (int row = 0; row < rowCount; row++)
            {
                double deviation = design[(row * regressorCount) + source] - mean;
                variance += deviation * deviation;
            }

            double spread = Math.Sqrt(variance / rowCount);
            bool varies = spread > 1e-10;
            for (int row = 0; row < rowCount; row++)
            {
                double value = design[(row * regressorCount) + source];
                working[(row * regressorCount) + column] = varies ? (value - mean) / spread : value;
            }
        }

        return working;
    }

    /// <summary>A plain inner product; the two arrays here are always the same length.</summary>
    internal static double Dot(double[] left, double[] right)
    {
        double total = 0.0;
        for (int i = 0; i < left.Length; i++)
        {
            total += left[i] * right[i];
        }

        return total;
    }
}
