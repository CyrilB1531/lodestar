using Lodestar.Stats.Regression.Instrumental;
using Lodestar.Stats.Regression.Panel;
using Xunit;

namespace Lodestar.Stats.Regression.Tests;

/// <summary>
/// Each two-sided p-value of the package, normal or Student's, read off the coefficient over the root of its variance
/// held past a double, the root not rounded first (#1854, #1858): mpmath at 80 digits on the coefficient, variance and
/// degrees of freedom pinned in each case reads the p-value asserted to 8 ulps, which main's tail at the coefficient
/// over its rounded standard error misses by the count each summary gives. The reported standard error is asserted to
/// be the pinned variance's root, so the pins ask for the reference to be recomputed if a fit's arithmetic moves.
/// </summary>
public sealed class CoefficientTailTests
{
    /// <summary>OLS under HC1, 3,000 seeded rows, the slope at 0.5: main misses by 422 ulps.</summary>
    [Fact]
    public void A_robust_ols_slope_reads_its_far_tail_to_eight_ulps()
    {
        const int n = 3000;
        Random random = Seeded();
        double[] x = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] y = [.. x.Select(v => 1 + (0.5 * v) + Draw(random) - 0.5)];

        OlsSummary fit = OrdinaryLeastSquares.Fit(x, y, 1, new OlsOptions { CovarianceType = CovarianceType.Hc1 });

        AssertTail((0.5109141886164665, 0.00033669036965432956), 1.2710346450233322e-170, fit.Coefficients[1], fit.StandardErrors[1], fit.PValues[1]);
    }

    /// <summary>A Poisson GLM of 600 seeded counts, the log-rate slope near one: main misses by 152 ulps.</summary>
    [Fact]
    public void A_glm_coefficient_reads_its_far_tail_to_eight_ulps()
    {
        const int n = 600;
        Random random = Seeded();
        double[] x = [.. Enumerable.Range(0, n).Select(_ => (2 * Draw(random)) - 1)];
        double[] y = [.. x.Select(v => Poisson(random, Math.Exp(1.5 + v)))];

        GlmSummary fit = GeneralizedLinearModel.Fit(x, y, 1, GlmFamily.Poisson);

        AssertTail((0.9962977762340876, 0.0010771773050400374), 2.0892132434336967e-202, fit.Coefficients[1], fit.StandardErrors[1], fit.PValues[1]);
    }

    /// <summary>
    /// A Gamma GLM of 3,000 seeded rows, whose dispersion is Pearson's χ² over its degrees of freedom: the variance, R⁻¹'s
    /// squared norm times that quotient, held as the pinned value plus 1.8991807867396683e-21; main misses by 30 ulps, the quotient rounded by 121 (#1858).
    /// </summary>
    [Fact]
    public void A_gamma_glm_coefficient_reads_its_dispersion_held()
    {
        const int n = 3000;
        Random random = Seeded();
        double[] x = [.. Enumerable.Range(0, n).Select(_ => (2 * Draw(random)) - 1)];
        double[] y = [.. x.Select(v => Math.Exp(0.5 + (0.25 * v)) * (0.5 + Draw(random)))];

        GlmSummary fit = GeneralizedLinearModel.Fit(x, y, 1, GlmFamily.Gamma);

        AssertTail((-0.15346000871555737, 3.0960894310498034e-05), 1.9532120121302185e-167, fit.Coefficients[1], fit.StandardErrors[1], fit.PValues[1]);
    }

    /// <summary>A three-class multinomial logit of 3,000 seeded rows: main misses the first class's slope by 255 ulps.</summary>
    [Fact]
    public void A_multinomial_coefficient_reads_its_far_tail_to_eight_ulps()
    {
        const int n = 3000;
        Random random = Seeded();
        double[] x = [.. Enumerable.Range(0, n).Select(_ => (4 * Draw(random)) - 2)];
        int[] y = [.. x.Select(v => Category(random, v))];

        MultinomialLogitSummary fit = MultinomialLogit.Fit(x, y, 1);

        AssertTail((1.625821963424139, 0.006365948653189548), 2.672583774737327e-92, fit.Coefficients[0][1], fit.StandardErrors[0][1], fit.PValues[0][1]);
    }

    /// <summary>Two-stage least squares on 1,500 seeded rows, robust and not debiased: main misses the endogenous slope by 253 ulps.</summary>
    [Fact]
    public void An_iv_coefficient_reads_its_far_tail_to_eight_ulps()
    {
        const int n = 1500;
        Random random = Seeded();
        double[] z = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] w = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] endogenous = [.. z.Select((v, i) => v + (0.3 * w[i]) + (0.2 * (Draw(random) - 0.5)))];
        double[] y = [.. endogenous.Select((v, i) => 1 + (0.6 * v) + (0.3 * w[i]) + Draw(random) - 0.5)];

        IvSummary fit = InstrumentalVariables.TwoStageLeastSquares(new IvDesign(y, w, 1, endogenous, 1, z, 1), new IvOptions { Debiased = false });

        AssertTail((0.6165448870962682, 0.0006715211915503681), 4.0209903690230063e-125, fit.Coefficients[2], fit.StandardErrors[2], fit.PValues[2]);
    }

    /// <summary>
    /// Entity fixed effects over 150 entities and 10 periods, not debiased, the unadjusted covariance, whose variance is
    /// <c>(X'X)⁻¹ⱼⱼ·RSS/(n − extra)</c> held, the pinned value plus −1.0363599356716289e-20: main misses the slope by 131 ulps.
    /// </summary>
    [Fact]
    public void A_panel_coefficient_reads_its_far_tail_to_eight_ulps()
    {
        const int entities = 150;
        const int periods = 10;
        const int n = entities * periods;
        Random random = Seeded();
        int[] entity = [.. Enumerable.Range(0, n).Select(i => i / periods)];
        int[] period = [.. Enumerable.Range(0, n).Select(i => i % periods)];
        double[] effects = [.. Enumerable.Range(0, entities).Select(_ => Draw(random))];
        double[] x = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] y = [.. x.Select((v, i) => effects[entity[i]] + (0.5 * v) + Draw(random) - 0.5)];

        PanelSummary fit = PanelRegression.FixedEffects(
            new PanelDesign(y, x, 1, entity, period), new PanelOptions { EntityEffects = true, Debiased = false });

        AssertTail((0.4840499501577793, 0.0006793235555028597), 5.444342486071183e-77, fit.Coefficients[1], fit.StandardErrors[1], fit.PValues[1]);
    }

    /// <summary>
    /// The same OLS rows without a robust covariance, Student's t on 2,998 degrees of freedom, the variance R⁻¹'s squared
    /// norm times RSS/(n − k) held, the pinned value plus −2.2810612725813067e-22: main misses by 382 ulps.
    /// </summary>
    [Fact]
    public void An_ols_slope_reads_its_student_far_tail_to_eight_ulps()
    {
        const int n = 3000;
        Random random = Seeded();
        double[] x = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] y = [.. x.Select(v => 1 + (0.5 * v) + Draw(random) - 0.5)];

        OlsSummary fit = OrdinaryLeastSquares.Fit(x, y, 1);

        Assert.Equal(2998, fit.ResidualDegreesOfFreedom);
        AssertTail((0.5109141886164665, 0.0003429077138505648), 1.6077942419601915e-149, fit.Coefficients[1], fit.StandardErrors[1], fit.PValues[1]);
    }

    /// <summary>The same 2SLS rows debiased, Student's t on 1,497 degrees of freedom: main misses by 50 ulps.</summary>
    [Fact]
    public void A_debiased_iv_coefficient_reads_its_student_far_tail_to_eight_ulps()
    {
        const int n = 1500;
        Random random = Seeded();
        double[] z = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] w = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] endogenous = [.. z.Select((v, i) => v + (0.3 * w[i]) + (0.2 * (Draw(random) - 0.5)))];
        double[] y = [.. endogenous.Select((v, i) => 1 + (0.6 * v) + (0.3 * w[i]) + Draw(random) - 0.5)];

        IvSummary fit = InstrumentalVariables.TwoStageLeastSquares(new IvDesign(y, w, 1, endogenous, 1, z, 1), new IvOptions { Debiased = true });

        Assert.Equal(1497, fit.ResidualDegreesOfFreedom);
        AssertTail((0.6165448870962682, 0.0006728669254011703), 3.258183481264599e-106, fit.Coefficients[2], fit.StandardErrors[2], fit.PValues[2]);
    }

    /// <summary>
    /// The same fixed-effects panel debiased, Student's t on 1,349 degrees of freedom, the variance held as the pinned
    /// value plus 4.829172413678141e-20: main misses by 17 ulps.
    /// </summary>
    [Fact]
    public void A_debiased_panel_coefficient_reads_its_student_far_tail_to_eight_ulps()
    {
        const int entities = 150;
        const int periods = 10;
        const int n = entities * periods;
        Random random = Seeded();
        int[] entity = [.. Enumerable.Range(0, n).Select(i => i / periods)];
        int[] period = [.. Enumerable.Range(0, n).Select(i => i % periods)];
        double[] effects = [.. Enumerable.Range(0, entities).Select(_ => Draw(random))];
        double[] x = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] y = [.. x.Select((v, i) => effects[entity[i]] + (0.5 * v) + Draw(random) - 0.5)];

        PanelSummary fit = PanelRegression.FixedEffects(
            new PanelDesign(y, x, 1, entity, period), new PanelOptions { EntityEffects = true, Debiased = true });

        Assert.Equal(1349, fit.ResidualDegreesOfFreedom);
        AssertTail((0.4840499501577793, 0.0006803307068082753), 1.1928464722167414e-68, fit.Coefficients[1], fit.StandardErrors[1], fit.PValues[1]);
    }

    private static void AssertTail((double Coefficient, double Variance) pinned, double expected, double coefficient, double error, double pValue)
    {
        Assert.Equal((pinned.Coefficient, Math.Sqrt(pinned.Variance)), (coefficient, error));
        Assert.Equal(expected, pValue, 8.0 * (Math.BitIncrement(expected) - expected));
    }

    // CA5394: a seeded Random draws reproducible test data; no security use.
#pragma warning disable CA5394
    private static Random Seeded() => new(1854);

    private static double Draw(Random random) => random.NextDouble();
#pragma warning restore CA5394

    /// <summary>Knuth's multiplication method, one uniform draw a step.</summary>
    private static double Poisson(Random random, double mean)
    {
        double limit = Math.Exp(-mean);
        double product = 1.0;
        int count = 0;
        do
        {
            count++;
            product *= Draw(random);
        }
        while (product > limit);
        return count - 1;
    }

    private static int Category(Random random, double v)
    {
        double up = Math.Exp(1.5 * v);
        double down = Math.Exp(-1.5 * v);
        double u = Draw(random) * (1 + up + down);
        if (u < 1)
        {
            return 0;
        }

        return u < 1 + up ? 1 : 2;
    }
}
