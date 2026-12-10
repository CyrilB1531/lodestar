using BenchmarkDotNet.Attributes;
using Lodestar.Fuzzy;
using Raffinert.FuzzySharp.SimilarityRatio.Scorer.StrategySensitive;

namespace Lodestar.Text.Benchmarks;

// CA1822: see LevenshteinIncumbentBenchmarks.
#pragma warning disable CA1822

/// <summary>
/// <see cref="Process.Cdist"/> against Raffinert.FuzzySharp's own <c>Process.Cdist</c>, and
/// against the <c>ExtractAll</c>-per-query loop that library forced before it had one (#1123, #1904).
/// </summary>
/// <remarks>
/// FuzzySharp 7.0.0 added the matrix call, which packs short queries into SIMD lanes; before it,
/// <c>Process</c> exported nothing taking two collections. Its row runs on one thread, as this
/// package's does, and the per-query loop stays as the shape a caller of 6.x wrote.
/// </remarks>
[MemoryDiagnoser]
public class CdistIncumbentBenchmarks
{
    private readonly DefaultRatioScorer _scorer = new();
    private string[] _queries = [];
    private string[] _choices = [];

    /// <summary>How many queries and how many choices; the work is the square of it.</summary>
    [Params(50, 200, 500)]
    public int Size { get; set; } = 50;

    [GlobalSetup]
    public void Prepare()
    {
        _queries = CdistCorpus.Phrases(Size, 1123);
        _choices = CdistCorpus.Phrases(Size, 1124);

        // A row that computes something else is not a comparison: every cell must agree.
        ScoreMatrix ours = Process.Cdist(_queries, _choices);
#pragma warning disable CA1814 // see IncumbentMatrix
        double[,] theirs = IncumbentMatrix();
#pragma warning restore CA1814
        for (int row = 0; row < _queries.Length; row++)
        {
            for (int column = 0; column < _choices.Length; column++)
            {
                if (Math.Abs(ours[row, column] - theirs[row, column]) > 1e-9)
                {
                    throw new InvalidOperationException($"the incumbent's matrix differs at ({row}, {column})");
                }
            }
        }
    }

    [Benchmark(Baseline = true)]
    public double Lodestar_Cdist()
    {
        ScoreMatrix matrix = Process.Cdist(_queries, _choices);
        return matrix[0, 0];
    }

    /// <summary>The same matrix written by hand against this package, which is what a caller does today.</summary>
    [Benchmark]
    public double Lodestar_HandWrittenLoop()
    {
        var scores = new double[_queries.Length * _choices.Length];
        for (int row = 0; row < _queries.Length; row++)
        {
            for (int column = 0; column < _choices.Length; column++)
            {
                scores[(row * _choices.Length) + column] = Fuzz.Ratio(_queries[row], _choices[column]);
            }
        }

        return scores[0];
    }

    /// <summary>The incumbent's own matrix call, held to one thread as this package's is.</summary>
    [Benchmark]
    public double FuzzySharp_Cdist() => IncumbentMatrix()[0, 0];

    [Benchmark]
    public double FuzzySharp_ExtractAllPerQuery()
    {
        double total = 0.0;
        foreach (string query in _queries)
        {
            foreach (var hit in Raffinert.FuzzySharp.Process.ExtractAll(query, _choices, s => s, _scorer, 0))
            {
                total += hit.Score;
            }
        }

        return total;
    }

    // CA1814: the rectangular array is the incumbent's return type, not a choice made here.
#pragma warning disable CA1814
    private double[,] IncumbentMatrix() =>
        Raffinert.FuzzySharp.Process.Cdist(_queries, _choices, null, _scorer, 0, 1, default);
#pragma warning restore CA1814
}
