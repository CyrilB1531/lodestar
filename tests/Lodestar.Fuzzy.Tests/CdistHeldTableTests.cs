using Xunit;

namespace Lodestar.Fuzzy.Tests;

// CA5394/S2245 (insecure randomness): a seeded Random draws a reproducible corpus, so a failing
// pair can be reached again from the seed alone. No security use.
#pragma warning disable CA5394, S2245

/// <summary>
/// The default scorer's matrix holds each query's table, packing short Latin-1 queries into SIMD
/// lanes by width: every cell must be the pairwise <see cref="Fuzz.Ratio(string, string)"/>, bit
/// for bit, whichever route its query took (#1904).
/// </summary>
public sealed class CdistHeldTableTests
{
    /// <summary>Lengths on both sides of every lane width, and past the held table's two words.</summary>
    private static readonly int[] Lengths = [0, 1, 2, 7, 8, 9, 15, 16, 17, 31, 32, 33, 63, 64, 65, 127, 128, 129, 200];

    private static readonly double[] Cutoffs = [double.NegativeInfinity, 0.0, 50.0, 90.0, 100.0, 101.0, double.NaN];

    [Fact]
    public void Every_cell_is_the_pairwise_ratio_at_every_width()
    {
        string?[] queries = Corpus(1904, wide: false);
        string?[] choices = Corpus(1905, wide: false);

        AssertPairwise(queries, choices);
    }

    /// <summary>
    /// A query above Latin-1 cannot share a lane; a choice above it must match no packed query at
    /// that unit, and a lane must not read another's bits.
    /// </summary>
    [Fact]
    public void Units_above_Latin1_on_either_side_change_no_cell()
    {
        string?[] queries = Corpus(1906, wide: true);
        string?[] choices = Corpus(1907, wide: true);

        AssertPairwise(queries, choices);
    }

    /// <summary>
    /// Around the sizes where a width class stops being packed and a row stops holding its table,
    /// each cell scored by whichever route its size takes.
    /// </summary>
    [Fact]
    public void Small_matrices_score_every_cell_on_either_side_of_the_thresholds()
    {
        var random = new Random(1909);
        foreach (int rows in new[] { 1, 2, 3 })
        {
            foreach (int columns in new[] { 0, 1, 2, 3, 4, 10, 11, 15, 16, 17, 31, 32, 33 })
            {
                string?[] queries = Enumerable.Range(0, rows).Select(_ => Draw(random, random.Next(1, 80), false)).ToArray<string?>();
                string?[] choices = Enumerable.Range(0, columns).Select(_ => Draw(random, random.Next(0, 80), false)).ToArray<string?>();
                AssertPairwise(queries, choices);
            }
        }
    }

    /// <summary>
    /// A width class one or a dozen queries past a whole number of batches, at every register width,
    /// so a remainder batch is dropped to held patterns or packed on its own.
    /// </summary>
    [Fact]
    public void A_remainder_batch_scores_every_cell_whether_or_not_it_is_packed()
    {
        var random = new Random(1910);
        foreach (int rows in new[] { 33, 65, 129, 140, 257 })
        {
            foreach (int columns in new[] { 3, 40 })
            {
                string?[] queries = Enumerable.Range(0, rows).Select(_ => Draw(random, random.Next(1, 9), false)).ToArray<string?>();
                string?[] choices = Enumerable.Range(0, columns).Select(_ => Draw(random, random.Next(0, 20), false)).ToArray<string?>();
                AssertPairwise(queries, choices);
            }
        }
    }

    /// <summary>More queries of one width than a register holds, so a batch is partly filled.</summary>
    [Fact]
    public void A_partly_filled_batch_scores_only_its_own_lanes()
    {
        var random = new Random(1908);
        string?[] queries = Enumerable.Range(0, 37).Select(_ => Draw(random, random.Next(1, 9), false)).ToArray<string?>();
        string?[] choices = Enumerable.Range(0, 11).Select(_ => Draw(random, random.Next(0, 20), false)).ToArray<string?>();

        AssertPairwise(queries, choices);
    }

    /// <summary>
    /// <see cref="Fuzz.WRatio(string, string)"/> holds each query's tokens and stops a pair under the
    /// cutoff early: what it writes must still be the pairwise score, or the 0.0 a score under it reads.
    /// </summary>
    [Fact]
    public void WRatio_cells_are_the_pairwise_scores_under_every_cutoff()
    {
        string[] words = ["new", "york", "mets", "yorks", "a", "met", "s", "newyork"];
        var random = new Random(1909);
        // One phrase in eight is 17 to 40 tokens: past TokenList's insertion sort and its stack.
        string?[] Phrases() => Enumerable.Range(0, 40)
            .Select(i => string.Join(" ", Enumerable.Range(0, i % 8 == 0 ? random.Next(17, 41) : random.Next(0, 8)).Select(_ => words[random.Next(words.Length)])))
            .Append(null)
            .ToArray<string?>();

        AssertPairwise(Phrases(), Phrases(), Fuzz.WRatio);
    }

    private static void AssertPairwise(string?[] queries, string?[] choices) => AssertPairwise(queries, choices, Fuzz.Ratio);

    private static void AssertPairwise(string?[] queries, string?[] choices, Func<string?, string?, double> scorer)
    {
        foreach (double cutoff in Cutoffs)
        {
            ScoreMatrix matrix = Process.Cdist(queries, choices, scorer, cutoff);
            for (int row = 0; row < queries.Length; row++)
            {
                for (int column = 0; column < choices.Length; column++)
                {
                    double expected = scorer(queries[row], choices[column]);
                    expected = expected >= cutoff && queries[row] is not null && choices[column] is not null ? expected : 0.0;

                    // Exact, compared as bits: the same integer LCS through the same expression,
                    // so a tolerance would hide a defect.
                    Assert.True(
                        BitConverter.DoubleToInt64Bits(expected) == BitConverter.DoubleToInt64Bits(matrix[row, column]),
                        $"({row}, {column}) at cutoff {cutoff}: {matrix[row, column]} against {expected}");
                }
            }
        }
    }

    private static string?[] Corpus(int seed, bool wide)
    {
        var random = new Random(seed);
        var corpus = new List<string?> { null };
        foreach (int length in Lengths)
        {
            corpus.Add(Draw(random, length, wide));
            corpus.Add(Draw(random, length, wide));
        }

        return corpus.ToArray();
    }

    /// <summary>A small alphabet so pairs share characters, with a unit past Latin-1 now and then when asked.</summary>
    private static string Draw(Random random, int length, bool wide)
    {
        var text = new char[length];
        for (int i = 0; i < length; i++)
        {
            text[i] = wide && random.Next(6) == 0 ? (char)(0x3B1 + random.Next(3)) : (char)('a' + random.Next(6));
        }

        return new string(text);
    }
}
