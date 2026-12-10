using BenchmarkDotNet.Attributes;
using Lodestar.Fuzzy;

namespace Lodestar.Text.Benchmarks;

// CA1822: see LevenshteinIncumbentBenchmarks.
#pragma warning disable CA1822

/// <summary>
/// What a cutoff buys <see cref="Process.Cdist"/>, read across the baseline's <c>Cutoff</c> values;
/// the lambda row, which the gate cannot recognise, scores pair by pair (#1134, #1904).
/// </summary>
/// <remarks>
/// Every phrase is 65 to 128 units, past the 64 the default scorer packs into SIMD lanes and within
/// the 128 an <c>IndelPattern</c> keeps a table for, so each query is a held pattern the length
/// bound applies to.
/// </remarks>
[MemoryDiagnoser]
public class CdistCutoffBenchmarks
{
    private string[] _queries = [];
    private string[] _choices = [];

    /// <summary>The cutoff cells are reported above; <c>0</c> rejects nothing, so the bound cannot fire.</summary>
    [Params(0, 60, 80, 90)]
    public int Cutoff { get; set; }

    /// <summary>Phrases cut to 65 to 128 units, or to 118 to 128: how much spread the lengths give the bound.</summary>
    [Params(true, false)]
    public bool Widths { get; set; } = true;

    [GlobalSetup]
    public void Prepare()
    {
        int shortest = Widths ? 65 : 118;
        _queries = CdistCorpus.Cut(CdistCorpus.Phrases(64, 1134, 30, 40), shortest, 1134);
        _choices = CdistCorpus.Cut(CdistCorpus.Phrases(64, 1135, 30, 40), shortest, 1135);
    }

    [Benchmark(Baseline = true)]
    public double Lodestar_Cdist_Bounded()
    {
        ScoreMatrix matrix = Process.Cdist(_queries, _choices, scorer: null, Cutoff);
        return matrix[0, 0];
    }

    /// <summary>The same scores through a delegate the gate refuses to recognise, so every pair is scored.</summary>
    [Benchmark]
    public double Lodestar_Cdist_EveryPair()
    {
        ScoreMatrix matrix = Process.Cdist(_queries, _choices, (a, b) => Fuzz.Ratio(a, b), Cutoff);
        return matrix[0, 0];
    }
}
