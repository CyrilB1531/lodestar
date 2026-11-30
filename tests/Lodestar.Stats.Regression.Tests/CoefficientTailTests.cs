using Lodestar.Stats.Regression.Instrumental;
using Lodestar.Stats.Regression.Panel;
using Xunit;

namespace Lodestar.Stats.Regression.Tests;

/// <summary>
/// Each two-sided p-value of the package, normal or Student's, read off the coefficient over its standard error held
/// past a double: mpmath at 80 digits on the coefficient, error and degrees of freedom pinned in each case reads the
/// p-value asserted to 8 ulps, which main's tail of the rounded quotient misses by the count each summary gives (#1854).
/// The pins ask for the reference to be recomputed if a fit's arithmetic moves.
/// </summary>
public sealed class CoefficientTailTests
{
    /// <summary>OLS under HC1, 3,000 seeded rows, the slope at 0.5: main misses by 194 ulps.</summary>
    [Fact]
    public void A_robust_ols_slope_reads_its_far_tail_to_eight_ulps()
    {
        const int n = 3000;
        Random random = Seeded();
        double[] x = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] y = [.. x.Select(v => 1 + (0.5 * v) + Draw(random) - 0.5)];

        OlsSummary fit = OrdinaryLeastSquares.Fit(x, y, 1, new OlsOptions { CovarianceType = CovarianceType.Hc1 });

        AssertTail((0.5109141886164665, 0.018349124492856042), 1.2710346450232546e-170, fit.Coefficients[1], fit.StandardErrors[1], fit.PValues[1]);
    }

    /// <summary>A Poisson GLM of 400 seeded counts, the log-rate slope near one: main misses by 142 ulps.</summary>
    [Fact]
    public void A_glm_coefficient_reads_its_far_tail_to_eight_ulps()
    {
        const int n = 400;
        Random random = Seeded();
        double[] x = [.. Enumerable.Range(0, n).Select(_ => (2 * Draw(random)) - 1)];
        double[] y = [.. x.Select(v => Poisson(random, Math.Exp(1.5 + v)))];

        GlmSummary fit = GeneralizedLinearModel.Fit(x, y, 1, GlmFamily.Poisson);

        AssertTail((0.9159185631242327, 0.039345792534012186), 7.288569667705754e-120, fit.Coefficients[1], fit.StandardErrors[1], fit.PValues[1]);
    }

    /// <summary>A three-class multinomial logit of 3,000 seeded rows: main misses the first class's slope by 221 ulps.</summary>
    [Fact]
    public void A_multinomial_coefficient_reads_its_far_tail_to_eight_ulps()
    {
        const int n = 3000;
        Random random = Seeded();
        double[] x = [.. Enumerable.Range(0, n).Select(_ => (4 * Draw(random)) - 2)];
        int[] y = [.. x.Select(v => Category(random, v))];

        MultinomialLogitSummary fit = MultinomialLogit.Fit(x, y, 1);

        AssertTail((1.625821963424139, 0.07978689524721179), 2.67258377473724e-92, fit.Coefficients[0][1], fit.StandardErrors[0][1], fit.PValues[0][1]);
    }

    /// <summary>Two-stage least squares on 1,500 seeded rows, robust and not debiased: main misses the endogenous slope by 187 ulps.</summary>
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

        AssertTail((0.6165448870962682, 0.025913725929521753), 4.0209903690228735e-125, fit.Coefficients[2], fit.StandardErrors[2], fit.PValues[2]);
    }

    /// <summary>Entity fixed effects over 150 entities and 10 periods, not debiased: main misses the slope by 154 ulps.</summary>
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

        AssertTail((0.4840499501577793, 0.02606383616244661), 5.444342486071284e-77, fit.Coefficients[1], fit.StandardErrors[1], fit.PValues[1]);
    }

    /// <summary>The same OLS rows without a robust covariance, Student's t on 2,998 degrees of freedom: main misses by 101 ulps.</summary>
    [Fact]
    public void An_ols_slope_reads_its_student_far_tail_to_eight_ulps()
    {
        const int n = 3000;
        Random random = Seeded();
        double[] x = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] y = [.. x.Select(v => 1 + (0.5 * v) + Draw(random) - 0.5)];

        OlsSummary fit = OrdinaryLeastSquares.Fit(x, y, 1);

        Assert.Equal(2998, fit.ResidualDegreesOfFreedom);
        AssertTail((0.5109141886164665, 0.01851776751799646), 1.6077942419601086e-149, fit.Coefficients[1], fit.StandardErrors[1], fit.PValues[1]);
    }

    /// <summary>The same 2SLS rows debiased, Student's t on 1,497 degrees of freedom: main misses by 53 ulps.</summary>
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
        AssertTail((0.6165448870962682, 0.02593967859093806), 3.2581834812645747e-106, fit.Coefficients[2], fit.StandardErrors[2], fit.PValues[2]);
    }

    /// <summary>The same fixed-effects panel debiased, Student's t on 1,349 degrees of freedom: main misses by 110 ulps.</summary>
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
        AssertTail((0.4840499501577793, 0.026083149863624127), 1.192846472216745e-68, fit.Coefficients[1], fit.StandardErrors[1], fit.PValues[1]);
    }

    private static void AssertTail((double Coefficient, double Error) pinned, double expected, double coefficient, double error, double pValue)
    {
        Assert.Equal(pinned, (coefficient, error));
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
