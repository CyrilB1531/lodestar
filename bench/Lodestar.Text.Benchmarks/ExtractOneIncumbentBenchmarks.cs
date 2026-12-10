using BenchmarkDotNet.Attributes;
using Lodestar.Fuzzy;
using Raffinert.FuzzySharp.SimilarityRatio;
using Raffinert.FuzzySharp.SimilarityRatio.Scorer.Composite;
using Raffinert.FuzzySharp.SimilarityRatio.Scorer.StrategySensitive;

namespace Lodestar.Text.Benchmarks;

// CA1822: see LevenshteinIncumbentBenchmarks.
#pragma warning disable CA1822

/// <summary>Which scorer a row of <see cref="ExtractOneIncumbentBenchmarks"/> extracts with.</summary>
public enum ExtractScorer
{
    /// <summary><see cref="Fuzz.Ratio(string, string)"/>.</summary>
    Ratio,

    /// <summary><see cref="Fuzz.WRatio(string, string)"/>, the default on both sides.</summary>
    WRatio,
}

/// <summary>
/// <see cref="Process.ExtractOne"/> against Raffinert.FuzzySharp 7's, which caches its query
/// across the choices (#1904).
/// </summary>
/// <remarks>
/// No preprocessing on either side: FuzzySharp's default lowercases and strips punctuation, which
/// is a different computation, so its row passes the identity. The setup refuses a row whose two
/// winners differ in choice or score.
/// </remarks>
[MemoryDiagnoser]
public class ExtractOneIncumbentBenchmarks
{
    private string _query = string.Empty;
    private string[] _choices = [];

    /// <summary>The scorer both libraries extract with.</summary>
    [ParamsAllValues]
    public ExtractScorer Scorer { get; set; }

    /// <summary>How many choices the query is scored against.</summary>
    [Params(1_000, 10_000)]
    public int Choices { get; set; } = 1_000;

    [GlobalSetup]
    public void Setup()
    {
        _query = CdistCorpus.Phrases(1, 1904, 2, 4)[0];
        _choices = CdistCorpus.Phrases(Choices, 1905, 1, 6);
        ExtractResult ours = Process.ExtractOne(_query, _choices, OurScorer())!.Value;
        var theirs = Incumbent();
        if (ours.Index != theirs.Index || Math.Abs(ours.Score - theirs.Score) > 1e-9)
        {
            throw new InvalidOperationException(
                $"{Scorer}: the incumbent picks {theirs.Index} at {theirs.Score}, this package {ours.Index} at {ours.Score}");
        }
    }

    [Benchmark(Baseline = true)]
    public double Lodestar() => Process.ExtractOne(_query, _choices, OurScorer())!.Value.Score;

    [Benchmark]
    public double FuzzySharp() => Incumbent().Score;

    private Func<string, string, double> OurScorer() => Scorer == ExtractScorer.Ratio ? Fuzz.Ratio : Fuzz.WRatio;

    private Raffinert.FuzzySharp.Extractor.ExtractedResult<string> Incumbent() =>
        Raffinert.FuzzySharp.Process.ExtractOne(
            _query,
            _choices,
            static s => s,
            Scorer == ExtractScorer.Ratio ? ScorerCache.Get<DefaultRatioScorer>() : ScorerCache.Get<WeightedRatioScorer>(),
            0);
}
