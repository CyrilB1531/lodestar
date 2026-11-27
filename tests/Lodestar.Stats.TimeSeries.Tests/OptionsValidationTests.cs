using Xunit;

namespace Lodestar.Stats.TimeSeries.Tests;

/// <summary>Every option refuses where it is set, naming the value, but the VAR's, a data type the fit checks.</summary>
public sealed class OptionsValidationTests
{
    [Fact]
    public void A_negative_maximum_lag_is_refused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DickeyFullerOptions { MaxLag = -1 });

    [Fact]
    public void A_null_maximum_lag_means_the_default_rule() =>
        Assert.Null(new DickeyFullerOptions().MaxLag);

    [Theory]
    [InlineData(TrendTerms.None)]
    [InlineData(TrendTerms.ConstantAndQuadraticTrend)]
    public void Kpss_refuses_terms_it_does_not_define(TrendTerms terms) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new KpssOptions { Regression = terms });

    [Theory]
    [InlineData(TrendTerms.ConstantAndTrend)]
    [InlineData(TrendTerms.ConstantAndQuadraticTrend)]
    [InlineData((TrendTerms)99)]
    public void Var_refuses_terms_it_does_not_fit(TrendTerms terms) =>
        Assert.Equal(
            "options",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => VectorAutoregression.Fit([1.0, 2.0, 0.5, 3.0, 2.5, 1.0, 0.2, 4.0, 1.5, 2.0], 2, 1, new VarOptions { Trend = terms }))
                .ParamName);

    [Fact]
    public void A_negative_kpss_lag_count_is_refused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new KpssOptions { LagCount = -1 });

    [Fact]
    public void A_negative_extrapolation_is_refused() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new SeasonalDecompositionOptions { ExtrapolateTrend = -1 });

    [Fact]
    public void The_defaults_are_the_references() =>
        Assert.Equal(
            (TrendTerms.Constant, LagSelection.Akaike, TrendTerms.Constant, KpssLagRule.Automatic, SeasonalModel.Additive, true, 0,
             TrendTerms.Constant),
            (new DickeyFullerOptions().Regression, new DickeyFullerOptions().LagSelection,
             new KpssOptions().Regression, new KpssOptions().LagRule,
             new SeasonalDecompositionOptions().Model, new SeasonalDecompositionOptions().TwoSided,
             new SeasonalDecompositionOptions().ExtrapolateTrend, new VarOptions().Trend));
}
