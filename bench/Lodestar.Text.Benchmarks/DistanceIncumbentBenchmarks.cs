using BenchmarkDotNet.Attributes;
using Lodestar.Text.Distances;

namespace Lodestar.Text.Benchmarks;

// CA1822: see LevenshteinIncumbentBenchmarks.
#pragma warning disable CA1822

/// <summary>Which distance a row of <see cref="DistanceIncumbentBenchmarks"/> measures.</summary>
public enum DistanceOperation
{
    /// <summary><see cref="Text.Distances.Levenshtein.Distance(ReadOnlySpan{char}, ReadOnlySpan{char}, TextElement)"/>.</summary>
    Levenshtein,

    /// <summary><see cref="Text.Distances.Indel.Distance(ReadOnlySpan{char}, ReadOnlySpan{char}, TextElement)"/>.</summary>
    Indel,

    /// <summary><see cref="Text.Distances.Osa.Distance(ReadOnlySpan{char}, ReadOnlySpan{char}, TextElement)"/>.</summary>
    Osa,

    /// <summary><see cref="Text.Distances.DamerauLevenshtein.Distance(ReadOnlySpan{char}, ReadOnlySpan{char}, TextElement)"/>.</summary>
    DamerauLevenshtein,

    /// <summary><see cref="Text.Distances.Hamming.Distance(ReadOnlySpan{char}, ReadOnlySpan{char}, TextElement)"/>.</summary>
    Hamming,

    /// <summary><see cref="Text.Distances.Jaro.Similarity(ReadOnlySpan{char}, ReadOnlySpan{char}, TextElement)"/>.</summary>
    Jaro,

    /// <summary><see cref="Text.Distances.JaroWinkler.Similarity(ReadOnlySpan{char}, ReadOnlySpan{char}, double, TextElement)"/>.</summary>
    JaroWinkler,
}

/// <summary>
/// The pairwise distances against Raffinert.FuzzySharp 7, which added OSA, Damerau-Levenshtein,
/// Hamming, Jaro and Jaro-Winkler to its Levenshtein and Indel (#1904).
/// </summary>
/// <remarks>
/// Both sides are the static two-string call, over the pair <see cref="LevenshteinIncumbentBenchmarks"/>
/// measures; the operation is a parameter so each gets its own baseline, as in
/// <see cref="FuzzIncumbentBenchmarks"/>. The setup refuses a row whose two answers differ.
/// </remarks>
[MemoryDiagnoser]
public class DistanceIncumbentBenchmarks
{
    private string _a = string.Empty;
    private string _b = string.Empty;

    /// <summary>The distance this row measures on both libraries.</summary>
    [ParamsAllValues]
    public DistanceOperation Operation { get; set; }

    /// <summary>Length of the generated operands, equal on both sides so Hamming is defined.</summary>
    [Params(8, 64, 512)]
    public int Length { get; set; } = 64;

    [GlobalSetup]
    public void Setup()
    {
        (_a, _b) = ScatteredPair.Build(Length);
        if (Math.Abs(Lodestar() - FuzzySharp()) > 1e-12)
        {
            throw new InvalidOperationException($"{Operation}: the incumbent answers {FuzzySharp()}, this package {Lodestar()}");
        }
    }

    [Benchmark(Baseline = true)]
    public double Lodestar() => Operation switch
    {
        DistanceOperation.Levenshtein => Levenshtein.Distance(_a, _b),
        DistanceOperation.Indel => Indel.Distance(_a, _b),
        DistanceOperation.Osa => Osa.Distance(_a, _b),
        DistanceOperation.DamerauLevenshtein => DamerauLevenshtein.Distance(_a, _b),
        DistanceOperation.Hamming => Hamming.Distance(_a, _b),
        DistanceOperation.Jaro => Jaro.Similarity(_a, _b),
        _ => JaroWinkler.Similarity(_a, _b),
    };

    [Benchmark]
    public double FuzzySharp() => Operation switch
    {
        DistanceOperation.Levenshtein => Raffinert.FuzzySharp.Levenshtein.Distance(_a, _b, 1, 1, 1, null),
        DistanceOperation.Indel => Raffinert.FuzzySharp.Indel.Distance(_a.AsSpan(), _b.AsSpan(), null, null),
        DistanceOperation.Osa => Raffinert.FuzzySharp.OSA.Distance(_a, _b, null),
        DistanceOperation.DamerauLevenshtein => Raffinert.FuzzySharp.DamerauLevenshtein.Distance(_a, _b, null),
        DistanceOperation.Hamming => Raffinert.FuzzySharp.Hamming.Distance(_a, _b, false, null),
        DistanceOperation.Jaro => Raffinert.FuzzySharp.Jaro.Similarity(_a, _b, null),
        _ => Raffinert.FuzzySharp.JaroWinkler.Similarity(_a, _b, 0.1, null),
    };
}
