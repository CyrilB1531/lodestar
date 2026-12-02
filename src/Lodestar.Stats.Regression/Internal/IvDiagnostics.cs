using Lodestar.Stats.Regression.Instrumental;

// CS0618: FisherSf is the F tail's name in the published Lodestar.Stats this package builds against, obsolete in the
// working tree (#1217); the call moves to FisherSnedecorSf with the floor.
#pragma warning disable CS0618

namespace Lodestar.Stats.Regression.Internal;

/// <summary>Turns an instrumental-variables fit into the table <c>linearmodels</c> reports, diagnostics included.</summary>
internal static class IvDiagnostics
{
    /// <summary>The table, the R², the model test, the first stage and the overidentification test.</summary>
    /// <param name="problem">The problem the fit solved.</param>
    /// <param name="fit">The fit.</param>
    /// <param name="spec">The covariance it was reported under.</param>
    /// <param name="confidenceLevel">The intervals' level.</param>
    /// <param name="gmm">Whether GMM produced it, which selects Hansen's J over Sargan's test.</param>
    /// <param name="instrumentCount">The excluded instruments, the trailing columns of <c>Z</c>.</param>
    public static IvSummary Summarise(
        IvProblem problem, IvFit fit, IvCovarianceSpec spec, double confidenceLevel, bool gmm, int instrumentCount)
    {
        int n = problem.N;
        int k = problem.K;
        int residualDf = n - k;
        var errors = new double[k];
        var t = new double[k];
        var p = new double[k];
        var lower = new double[k];
        var upper = new double[k];
        double quantile = spec.Debiased
            ? CriticalValue.TwoSidedStudent(confidenceLevel, residualDf)
            : CriticalValue.TwoSided(confidenceLevel);
        // An exact fit's robust covariance is zero, so each coefficient's test, as the joint one, is undefined (#1779).
        bool exact = fit.Vanishes && spec.Type != IvCovarianceType.Unadjusted;
        for (int j = 0; j < k; j++)
        {
            errors[j] = Math.Sqrt(fit.Covariance[(j * k) + j]);
            t[j] = exact ? double.NaN : fit.Coefficients[j] / errors[j];
            p[j] = exact ? double.NaN : CoefficientTail.TwoSided(fit.Coefficients[j], fit.Covariance[(j * k) + j], spec.Debiased, residualDf);
            lower[j] = fit.Coefficients[j] - (quantile * errors[j]);
            upper[j] = fit.Coefficients[j] + (quantile * errors[j]);
        }

        (bool hasConstant, _) = IvScores.FindConstant(problem.X, k, n);
        // Read once, beside a constant only, the one place the R² and the model test read it.
        bool flatResponse = NothingToExplain(hasConstant, problem.Y);
        double r2 = RSquared(problem.Y, fit.Residuals, hasConstant, flatResponse);
        int c = hasConstant ? 1 : 0;
        return new IvSummary
        {
            Coefficients = fit.Coefficients,
            StandardErrors = errors,
            TStatistics = t,
            PValues = p,
            ConfidenceLower = lower,
            ConfidenceUpper = upper,
            CovarianceType = spec.Type,
            Debiased = spec.Debiased,
            Bandwidth = spec.Type == IvCovarianceType.Kernel ? fit.Bandwidth : null,
            ConfidenceLevel = confidenceLevel,
            HasConstant = hasConstant,
            RSquared = r2,
            AdjustedRSquared = 1.0 - ((n - c) / (double)(n - k) * (1.0 - r2)),
            ModelTest = ModelTest(problem, fit, spec, flatResponse),
            ResidualDegreesOfFreedom = residualDf,
            Kappa = gmm ? null : fit.Kappa,
            FirstStage = FirstStage(problem, spec with { Bandwidth = fit.Bandwidth ?? spec.Bandwidth }, instrumentCount),
            Overidentification = gmm ? HansenJ(problem, fit) : Sargan(problem, fit),
        };
    }

    /// <summary>The joint Wald test that every coefficient but the first constant column is zero.</summary>
    /// <remarks>
    /// Unadjusted, it is the classical F in Wald form: <c>+∞</c> on residuals exactly zero, then NaN where the constant
    /// column it leaves out leaves a response that does not vary nothing to explain, as the R² beside it (decision 0010,
    /// #1790). A constant the columns only span leaves out none, and its test of every coefficient is not 0/0.
    /// </remarks>
    private static WaldTest? ModelTest(IvProblem problem, IvFit fit, IvCovarianceSpec spec, bool flatResponse)
    {
        bool debiased = spec.Debiased;
        int k = problem.K;
        int constant = IvScores.FirstFlatColumn(problem.X, k, problem.N);
        int[] tested = [.. Enumerable.Range(0, k).Where(j => j != constant)];
        if (tested.Length == 0)
        {
            return null;
        }

        int df = tested.Length;
        int residualDf = problem.N - k;
        if (Vanishes(spec, fit))
        {
            return new WaldTest(double.PositiveInfinity, 0.0, df, debiased ? residualDf : null);
        }

        if (spec.Type == IvCovarianceType.Unadjusted && constant >= 0 && flatResponse)
        {
            return new WaldTest(double.NaN, double.NaN, df, debiased ? residualDf : null);
        }

        double statistic = Quadratic(fit.Coefficients, fit.Covariance, k, tested, fit.LargestRank);
        // One restriction is one coefficient's square: its row's tail at the coefficient over the root of its variance,
        // held past a double, rather than the tail of a rounded square (#1854, #1858).
        double? single = df == 1
            ? CoefficientTail.OneRestriction(fit.Coefficients[tested[0]], fit.Covariance[(tested[0] * k) + tested[0]], statistic, debiased, residualDf)
            : null;
        return debiased
            ? new WaldTest(statistic / df, single ?? Distributions.FisherSf(statistic / df, df, residualDf), df, residualDf)
            : new WaldTest(statistic, single ?? Distributions.ChiSquaredSf(statistic, df), df, null);
    }

    /// <summary>One row per endogenous regressor, each regression reported under the fit's own covariance.</summary>
    /// <remarks>
    /// The fit's covariance configuration travels whole, the bandwidth it chose included, as the reference's does; the
    /// instruments' test is an F under an unadjusted covariance and a χ² under the others.
    /// </remarks>
    private static IvFirstStage[] FirstStage(IvProblem problem, IvCovarianceSpec spec, int instrumentCount)
    {
        int n = problem.N;
        int l = problem.L;
        int shared = problem.ExogenousCount;
        int endogenousCount = problem.K - shared;
        var ols = new IvProblem(problem.Z, l, problem.Z, l, problem.Y, n, l);
        (bool zConstant, _) = IvScores.FindConstant(problem.Z, l, n);

        double[] instruments = Trailing(problem.Z, l, n, instrumentCount);
        double[]? exogenous = shared == 0 ? null : IvCore.Columns(problem.X, problem.K, n, shared);
        double[] partialInstruments = exogenous is null
            ? instruments
            : IvCore.Annihilate(instruments, instrumentCount, exogenous, shared, n);
        (bool partialConstant, _) = IvScores.FindConstant(partialInstruments, instrumentCount, n);

        double[] shea = SheaFactors(problem);
        var rows = new IvFirstStage[endogenousCount];
        int[] tested = [.. Enumerable.Range(l - instrumentCount, instrumentCount)];
        for (int j = 0; j < endogenousCount; j++)
        {
            double[] endogenous = Column(problem.X, problem.K, n, shared + j);
            IvFit full = IvCore.KClass(Retarget(ols, endogenous), 1.0, spec);
            WaldTest test = FirstStageTest(full, spec, l, tested, instrumentCount, n);

            double[] partialResponse = exogenous is null ? endogenous : IvCore.Annihilate(endogenous, 1, exogenous, shared, n);
            double[] partialResiduals = IvCore.Annihilate(partialResponse, 1, partialInstruments, instrumentCount, n);
            rows[j] = new IvFirstStage
            {
                RSquared = RSquared(endogenous, full.Residuals, zConstant),
                PartialRSquared = RSquared(partialResponse, partialResiduals, partialConstant),
                SheaRSquared = shea[j],
                InstrumentTest = test,
            };
        }

        return rows;
    }

    /// <summary>A first stage's instrument test: an F under the unadjusted covariance and a χ² under the others.</summary>
    private static WaldTest FirstStageTest(IvFit full, IvCovarianceSpec spec, int l, int[] tested, int instrumentCount, int n)
    {
        if (Vanishes(spec, full))
        {
            return new WaldTest(double.PositiveInfinity, 0.0, instrumentCount, n - l);
        }

        double statistic = Quadratic(full.Coefficients, full.Covariance, l, tested, full.LargestRank);
        bool unadjusted = spec.Type == IvCovarianceType.Unadjusted;
        // One instrument is one coefficient's square, read as the Wald test of the model reads it (#1854).
        double? single = instrumentCount == 1
            ? CoefficientTail.OneRestriction(full.Coefficients[tested[0]], full.Covariance[(tested[0] * l) + tested[0]], statistic, unadjusted, n - l)
            : null;
        return unadjusted
            ? new WaldTest(
                statistic / instrumentCount,
                single ?? Distributions.FisherSf(statistic / instrumentCount, instrumentCount, n - l),
                instrumentCount,
                n - l)
            : new WaldTest(statistic, single ?? Distributions.ChiSquaredSf(statistic, instrumentCount), instrumentCount, null);
    }

    /// <summary>
    /// Whether the unadjusted covariance, <c>s²</c> times a fixed matrix, is zero because the residuals are exactly zero:
    /// its model and first-stage tests are then infinite, as the classical F and the panel's unadjusted test are (#1779).
    /// </summary>
    private static bool Vanishes(IvCovarianceSpec spec, IvFit fit) =>
        spec.Type == IvCovarianceType.Unadjusted && fit.Vanishes;

    /// <summary>Shea's partial R², from unadjusted OLS and unadjusted 2SLS on the same regressors.</summary>
    private static double[] SheaFactors(IvProblem problem)
    {
        int n = problem.N;
        int k = problem.K;
        var unadjusted = new IvCovarianceSpec(IvCovarianceType.Unadjusted, false, KernelType.Bartlett, null, null);
        IvFit twoStage = IvCore.KClass(problem, 1.0, unadjusted);
        IvFit ols = IvCore.KClass(new IvProblem(problem.X, k, problem.X, k, problem.Y, n, k), 1.0, unadjusted);
        (bool constant, _) = IvScores.FindConstant(problem.X, k, n);
        // The total cancels in the ratio wherever it is not exactly zero, so Shea's R² keeps main's arithmetic.
        double r2TwoStage = Explained(problem.Y, twoStage.Residuals, constant);
        double r2Ols = Explained(problem.Y, ols.Residuals, constant);
        var shea = new double[k - problem.ExogenousCount];
        for (int j = 0; j < shea.Length; j++)
        {
            int column = problem.ExogenousCount + j;
            double ratio = Math.Sqrt(ols.Covariance[(column * k) + column]) / Math.Sqrt(twoStage.Covariance[(column * k) + column]);
            shea[j] = ratio * ratio * (1.0 - r2TwoStage) / (1.0 - r2Ols);
        }

        return shea;
    }

    /// <summary>Sargan's <c>n·(1 − ûᵀû/eᵀe)</c>, <c>û</c> the residuals purged of the instruments; <see langword="null"/> when just identified.</summary>
    private static WaldTest? Sargan(IvProblem problem, IvFit fit)
    {
        int df = problem.L - problem.K;
        if (df == 0)
        {
            return null;
        }

        double[] purged = IvCore.Annihilate(fit.Residuals, 1, problem.Z, problem.L, problem.N);
        double statistic = problem.N * (1.0 - (Dot(purged, purged) / Dot(fit.Residuals, fit.Residuals)));
        return new WaldTest(statistic, Distributions.ChiSquaredSf(statistic, df), df, null);
    }

    /// <summary>Hansen's <c>n·ḡᵀWḡ</c> at the second step's weight; <see langword="null"/> when just identified.</summary>
    private static WaldTest? HansenJ(IvProblem problem, IvFit fit)
    {
        int df = problem.L - problem.K;
        if (df == 0)
        {
            return null;
        }

        int l = problem.L;
        var mean = new double[l];
        for (int row = 0; row < problem.N; row++)
        {
            for (int j = 0; j < l; j++)
            {
                mean[j] += problem.Z[(row * l) + j] * fit.Residuals[row];
            }
        }

        for (int j = 0; j < l; j++)
        {
            mean[j] /= problem.N;
        }

        double statistic = problem.N * Dot(mean, Dense.Multiply(fit.Weight!, mean, l, l, 1));
        return new WaldTest(statistic, Distributions.ChiSquaredSf(statistic, df), df, null);
    }

    /// <summary><c>bᵀC⁻¹b</c> over the selected coefficients; NaN when their covariance is singular, where the reference inverts noise.</summary>
    private static double Quadratic(double[] coefficients, double[] covariance, int k, int[] selected, int largestRank)
    {
        int m = selected.Length;
        var b = new double[m];
        var block = new double[m * m];
        for (int i = 0; i < m; i++)
        {
            b[i] = coefficients[selected[i]];
            for (int j = 0; j < m; j++)
            {
                block[(i * m) + j] = covariance[(selected[i] * k) + selected[j]];
            }
        }

        return CovarianceRank.QuadraticForm(b, block, m, largestRank);
    }

    /// <summary><see cref="RSquared(double[], double[], bool, bool)"/>, the response's constancy read here, beside a constant only.</summary>
    private static double RSquared(double[] response, double[] residuals, bool centred) =>
        RSquared(response, residuals, centred, NothingToExplain(centred, response));

    /// <summary><see cref="Explained"/>, NaN where a constant leaves a response that does not vary nothing to explain (Review A pass 26).</summary>
    /// <param name="response">The response.</param>
    /// <param name="residuals">Its residuals.</param>
    /// <param name="centred">Whether the regressors hold a constant, which centres the total.</param>
    /// <param name="flat">Whether a constant leaves the response nothing to explain: centred, and constant read exactly by the caller.</param>
    private static double RSquared(double[] response, double[] residuals, bool centred, bool flat) =>
        flat ? double.NaN : Explained(response, residuals, centred);

    /// <summary>Whether a constant leaves the response nothing to explain: centred, and every value equal, compared exactly.</summary>
    private static bool NothingToExplain(bool centred, double[] response) => centred && OrdinaryLeastSquares.IsConstant(response);

    /// <summary><c>1 − RSS/TSS</c>, the total sum of squares centred when the regressors hold a constant.</summary>
    private static double Explained(double[] response, double[] residuals, bool centred)
    {
        double mean = 0.0;
        if (centred)
        {
            foreach (double value in response)
            {
                mean += value;
            }

            mean /= response.Length;
        }

        double total = 0.0;
        foreach (double value in response)
        {
            total += (value - mean) * (value - mean);
        }

        return 1.0 - (Dot(residuals, residuals) / total);
    }

    private static IvProblem Retarget(IvProblem problem, double[] response) =>
        new(problem.X, problem.K, problem.Z, problem.L, response, problem.N, problem.ExogenousCount);

    private static double[] Column(double[] block, int columns, int rows, int column)
    {
        var values = new double[rows];
        for (int row = 0; row < rows; row++)
        {
            values[row] = block[(row * columns) + column];
        }

        return values;
    }

    private static double[] Trailing(double[] block, int columns, int rows, int count)
    {
        var values = new double[rows * count];
        for (int row = 0; row < rows; row++)
        {
            Array.Copy(block, (row * columns) + columns - count, values, row * count, count);
        }

        return values;
    }

    private static double Dot(double[] a, double[] b)
    {
        double sum = 0.0;
        for (int i = 0; i < a.Length; i++)
        {
            sum += a[i] * b[i];
        }

        return sum;
    }
}
