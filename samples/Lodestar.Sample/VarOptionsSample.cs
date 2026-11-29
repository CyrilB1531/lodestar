using Lodestar.Stats.TimeSeries;

namespace Lodestar.Sample;

/// <summary>The one choice a vector autoregression takes: the deterministic terms each equation carries.</summary>
internal static class VarOptionsSample
{
    public static void Run()
    {
        Console.WriteLine("VAR options (Lodestar.Stats.TimeSeries)");

        var options = new VarOptions { Trend = TrendTerms.None };

        VarSummary withConstant = VectorAutoregression.Fit(Corpus.VarSeries, 2, 1);
        VarSummary without = VectorAutoregression.Fit(Corpus.VarSeries, 2, 1, options);

        Console.WriteLine($"  intercept fitted : {withConstant.HasIntercept} against {without.HasIntercept} ({options.Trend})");
        Console.WriteLine(
            $"  parameters       : {withConstant.ModelDegreesOfFreedom} against {without.ModelDegreesOfFreedom}");
        Console.WriteLine($"  AIC              : {Inv.F4(withConstant.Akaike)} against {Inv.F4(without.Akaike)}");
        Console.WriteLine();
    }
}
