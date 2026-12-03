using System.Text.Json;
using Lodestar.Stats.Tests.Oracles;
using Xunit;

namespace Lodestar.Stats.Tests;

/// <summary>
/// pdf, cdf, sf, quantile and inverse sf of the normal, t, chi-squared and F laws against
/// <c>scipy.stats</c>, over the body and both far tails (#1158).
/// </summary>
/// <remarks>
/// Compared relatively, as the older distributions corpus is: the grid reaches probabilities of
/// 1e-300, where an absolute 1e-9 would accept an implementation returning zero.
/// </remarks>
public sealed class DistributionFunctionsOracleTests
{
    private const double Relative = 1e-9;

    private static readonly JsonDocument Corpus = StatsCorpus.Load("stats_distribution_functions.json");

    private static IReadOnlyList<JsonElement> Cases =>
        [.. Corpus.RootElement.GetProperty("cases").EnumerateArray()];

    public static TheoryData<int> Indices()
    {
        var data = new TheoryData<int>();
        for (int i = 0; i < Cases.Count; i++)
        {
            data.Add(i);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(Indices))]
    public void Each_function_matches_scipy(int index)
    {
        JsonElement frozen = Cases[index];
        JsonElement args = frozen.GetProperty("args");
        double expected = frozen.GetProperty("value").GetDouble();
        double x = args.GetProperty("x").GetDouble();
        string call = $"{frozen.GetProperty("law").GetString()}.{frozen.GetProperty("function").GetString()}";

        double actual = call switch
        {
            "norm.pdf" => Distributions.NormalPdf(x),
            "norm.cdf" => Distributions.NormalCdf(x),
            "norm.sf" => Distributions.NormalSf(x),
            "norm.ppf" => Distributions.NormalQuantile(x),
            "norm.isf" => Distributions.NormalIsf(x),
            "t.pdf" => Distributions.StudentPdf(x, Arg(args, "df")),
            "t.cdf" => Distributions.StudentCdf(x, Arg(args, "df")),
            "t.sf" => Distributions.StudentSf(x, Arg(args, "df")),
            "t.ppf" => Distributions.StudentQuantile(x, Arg(args, "df")),
            "t.isf" => Distributions.StudentIsf(x, Arg(args, "df")),
            "chi2.pdf" => Distributions.ChiSquaredPdf(x, Arg(args, "df")),
            "chi2.cdf" => Distributions.ChiSquaredCdf(x, Arg(args, "df")),
            "chi2.sf" => Distributions.ChiSquaredSf(x, Arg(args, "df")),
            "chi2.ppf" => Distributions.ChiSquaredQuantile(x, Arg(args, "df")),
            "chi2.isf" => Distributions.ChiSquaredIsf(x, Arg(args, "df")),
            "f.pdf" => Distributions.FisherSnedecorPdf(x, Arg(args, "dfn"), Arg(args, "dfd")),
            "f.cdf" => Distributions.FisherSnedecorCdf(x, Arg(args, "dfn"), Arg(args, "dfd")),
            "f.sf" => Distributions.FisherSnedecorSf(x, Arg(args, "dfn"), Arg(args, "dfd")),
            "f.ppf" => Distributions.FisherSnedecorQuantile(x, Arg(args, "dfn"), Arg(args, "dfd")),
            "f.isf" => Distributions.FisherSnedecorIsf(x, Arg(args, "dfn"), Arg(args, "dfd")),
            _ => throw new InvalidOperationException($"No function for {call}."),
        };

        AssertRelative(expected, actual, call, args);
    }

    /// <summary>The indices of the t and F tails and quantiles, the eight members that take <c>acceptPrecisionLoss</c>.</summary>
    public static TheoryData<int> PrecisionLossIndices()
    {
        string[] calls = ["t.cdf", "t.sf", "t.ppf", "t.isf", "f.cdf", "f.sf", "f.ppf", "f.isf"];
        var data = new TheoryData<int>();
        for (int i = 0; i < Cases.Count; i++)
        {
            string call = $"{Cases[i].GetProperty("law").GetString()}.{Cases[i].GetProperty("function").GetString()}";
            if (calls.Contains(call, StringComparer.Ordinal))
            {
                data.Add(i);
            }
        }
        return data;
    }

    /// <summary>The t and F tails and quantiles with <c>acceptPrecisionLoss</c> against the same points, at the same
    /// tolerance: the double-only path, or the exact one where it does not hold the arguments (#1752).</summary>
    [Theory]
    [MemberData(nameof(PrecisionLossIndices))]
    public void Each_tail_and_quantile_with_precision_loss_matches_scipy(int index)
    {
        JsonElement frozen = Cases[index];
        JsonElement args = frozen.GetProperty("args");
        double x = args.GetProperty("x").GetDouble();
        string call = $"{frozen.GetProperty("law").GetString()}.{frozen.GetProperty("function").GetString()}";
        double actual = call switch
        {
            "t.cdf" => Distributions.StudentCdf(x, Arg(args, "df"), acceptPrecisionLoss: true),
            "t.sf" => Distributions.StudentSf(x, Arg(args, "df"), acceptPrecisionLoss: true),
            "t.ppf" => Distributions.StudentQuantile(x, Arg(args, "df"), acceptPrecisionLoss: true),
            "t.isf" => Distributions.StudentIsf(x, Arg(args, "df"), acceptPrecisionLoss: true),
            "f.cdf" => Distributions.FisherSnedecorCdf(x, Arg(args, "dfn"), Arg(args, "dfd"), acceptPrecisionLoss: true),
            "f.sf" => Distributions.FisherSnedecorSf(x, Arg(args, "dfn"), Arg(args, "dfd"), acceptPrecisionLoss: true),
            "f.ppf" => Distributions.FisherSnedecorQuantile(x, Arg(args, "dfn"), Arg(args, "dfd"), acceptPrecisionLoss: true),
            "f.isf" => Distributions.FisherSnedecorIsf(x, Arg(args, "dfn"), Arg(args, "dfd"), acceptPrecisionLoss: true),
            _ => throw new InvalidOperationException($"No precision-loss overload for {call}."),
        };
        AssertRelative(frozen.GetProperty("value").GetDouble(), actual, call, args);
    }

    private static double Arg(JsonElement args, string name) => args.GetProperty(name).GetDouble();

    private static void AssertRelative(double expected, double actual, string call, JsonElement args)
    {
        // S1244: a value scipy answers as exactly zero is compared as zero; every other is relative.
#pragma warning disable S1244
        double error = expected == 0.0 ? Math.Abs(actual) : Math.Abs(actual - expected) / Math.Abs(expected);
#pragma warning restore S1244
        Assert.True(error <= Relative,
            $"{call}({args.GetRawText().Replace("\n", "", StringComparison.Ordinal).Replace(" ", "", StringComparison.Ordinal)}): expected {expected:R}, got {actual:R}, relative error {error:E2}");
    }
}
