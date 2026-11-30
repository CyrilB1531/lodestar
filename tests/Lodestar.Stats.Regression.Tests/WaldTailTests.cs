using Lodestar.Stats.Regression.Instrumental;
using Lodestar.Stats.Regression.Panel;
using Xunit;

namespace Lodestar.Stats.Regression.Tests;

/// <summary>
/// A test of one restriction is its coefficient's square, so it reads the coefficient's own p-value, held past a double
/// (#1854): mpmath at 80 digits on the coefficient, error and degrees of freedom pinned in each case reads the p-value
/// asserted to 8 ulps, which main's tail of the rounded square misses by the count each case gives.
/// </summary>
public sealed class WaldTailTests
{
    /// <summary>OLS under HC1, one slope: F(1, 2,998) is Student's tail at the slope over its error; main misses by 280 ulps.</summary>
    [Fact]
    public void A_robust_ols_f_of_one_slope_reads_its_far_tail_to_eight_ulps()
    {
        const int n = 3000;
        Random random = Seeded();
        double[] x = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] y = [.. x.Select(v => 1 + (0.5 * v) + Draw(random) - 0.5)];

        OlsSummary fit = OrdinaryLeastSquares.Fit(x, y, 1, new OlsOptions { CovarianceType = CovarianceType.Hc1 });

        Assert.Equal((0.5109141886164665, 0.018349124492856042, 1), (fit.Coefficients[1], fit.StandardErrors[1], fit.FNumeratorDegreesOfFreedom));
        AssertTail(5.933192400047512e-152, fit.FPValue);
    }

    /// <summary>2SLS of one endogenous regressor, robust: the model test is its coefficient's; main misses by 189 and 74 ulps.</summary>
    [Theory]
    [InlineData(false, 0.0255642205331963, 2.5973890377927995e-114)]
    [InlineData(true, 0.025581280408657366, 2.3824347318249364e-98)]
    public void An_iv_model_test_of_one_coefficient_reads_its_far_tail_to_eight_ulps(bool debiased, double error, double expected)
    {
        IvSummary fit = Iv(debiased);

        Assert.Equal((0.5809201859702232, error), (fit.Coefficients[1], fit.StandardErrors[1]));
        AssertTail(expected, fit.ModelTest!.PValue);
        Assert.Equal(fit.PValues[1], fit.ModelTest.PValue);
    }

    /// <summary>Entity fixed effects, one slope: the robust model test is the slope's; main misses the normal case by 244 ulps.</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_panel_model_test_of_one_slope_is_the_slope_p_value(bool debiased)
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
            new PanelDesign(y, x, 1, entity, period), new PanelOptions { EntityEffects = true, Debiased = debiased });

        Assert.Equal(fit.PValues[1], fit.RobustModelTest!.PValue);
        if (!debiased)
        {
            Assert.Equal((0.4840499501577793, 0.02606383616244661), (fit.Coefficients[1], fit.StandardErrors[1]));
            AssertTail(5.444342486071284e-77, fit.RobustModelTest.PValue);
        }
    }

    private static IvSummary Iv(bool debiased)
    {
        const int n = 1500;
        Random random = Seeded();
        double[] z = [.. Enumerable.Range(0, n).Select(_ => Draw(random) - 0.5)];
        double[] endogenous = [.. z.Select(v => v + (0.2 * (Draw(random) - 0.5)))];
        double[] y = [.. endogenous.Select(v => 1 + (0.6 * v) + Draw(random) - 0.5)];
        return InstrumentalVariables.TwoStageLeastSquares(new IvDesign(y, [], 0, endogenous, 1, z, 1), new IvOptions { Debiased = debiased });
    }

    private static void AssertTail(double expected, double pValue) =>
        Assert.Equal(expected, pValue, 8.0 * (Math.BitIncrement(expected) - expected));

    // CA5394: a seeded Random draws reproducible test data; no security use.
#pragma warning disable CA5394
    private static Random Seeded() => new(1854);

    private static double Draw(Random random) => random.NextDouble();
#pragma warning restore CA5394
}
