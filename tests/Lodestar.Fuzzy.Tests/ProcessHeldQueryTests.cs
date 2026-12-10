using Xunit;

namespace Lodestar.Fuzzy.Tests;

// CA5394/S2245 (insecure randomness): a seeded Random draws a reproducible corpus, so a failing
// pair can be reached again from the seed alone. No security use.
#pragma warning disable CA5394, S2245

/// <summary>
/// <see cref="Process.Extract"/> and <see cref="Process.ExtractOne"/> hold the query for
/// <see cref="Fuzz.Ratio(string, string)"/> and <see cref="Fuzz.WRatio(string, string)"/>, and stop
/// a choice whose ceiling cannot change the answer. A lambda over the same scorer is neither held
/// nor stopped, so the two must return the same hits, scores to the bit (#1904).
/// </summary>
public sealed class ProcessHeldQueryTests
{
    private static readonly string[] Words = ["new", "york", "mets", "yankees", "boston", "red", "sox", "a", "nyc"];

    private static readonly double[] Cutoffs = [double.NegativeInfinity, 0.0, 50.0, 85.0, 95.0, 101.0, double.NaN];

    public static TheoryData<string> Scorers => new() { "Ratio", "WRatio" };

    [Theory]
    [MemberData(nameof(Scorers))]
    public void A_held_query_extracts_what_the_plain_scorer_extracts(string name)
    {
        Func<string, string, double> held = name == "Ratio" ? Fuzz.Ratio : Fuzz.WRatio;
        Func<string, string, double> plain = name == "Ratio" ? (a, b) => Fuzz.Ratio(a, b) : (a, b) => Fuzz.WRatio(a, b);
        var random = new Random(1904);
        for (int trial = 0; trial < 200; trial++)
        {
            // One query in ten past the 32 tokens TokenList holds on the stack, and past its insertion sort.
            string query = trial % 10 == 0 ? Phrase(random, 17, 40) : Phrase(random, 0, 4);
            string?[] choices = Enumerable.Range(0, 60).Select(_ => random.Next(15) == 0 ? null : Phrase(random, 0, 8)).ToArray();
            foreach (double cutoff in Cutoffs)
            {
                AssertSame(Process.ExtractOne(query, choices, plain, cutoff), Process.ExtractOne(query, choices, held, cutoff));
                foreach (int? limit in new int?[] { 0, 1, 3, null })
                {
                    AssertSame(Process.Extract(query, choices, plain, limit, cutoff), Process.Extract(query, choices, held, limit, cutoff));
                }
            }
        }
    }

    /// <summary>
    /// Queries past the 128 units a held table covers or past Latin-1, which <see cref="Fuzz.Ratio(string, string)"/>
    /// scores pair by pair, joined by white space other than a space, which <see cref="Fuzz.WRatio(string, string)"/> splits on.
    /// </summary>
    [Theory]
    [MemberData(nameof(Scorers))]
    public void A_long_or_wide_query_extracts_what_the_plain_scorer_extracts(string name)
    {
        Func<string, string, double> held = name == "Ratio" ? Fuzz.Ratio : Fuzz.WRatio;
        Func<string, string, double> plain = name == "Ratio" ? (a, b) => Fuzz.Ratio(a, b) : (a, b) => Fuzz.WRatio(a, b);
        string[] words = ["new", "york", "café", "中文", "mets", "naïve", "sox"];
        string[] gaps = [" ", "\u00A0", "\t", "\u0085", "  "];
        var random = new Random(1905);
        string Draw(int min, int max) => string.Concat(Enumerable.Range(0, random.Next(min, max + 1))
            .Select(i => (i == 0 ? "" : gaps[random.Next(gaps.Length)]) + words[random.Next(words.Length)]));
        for (int trial = 0; trial < 60; trial++)
        {
            string query = trial % 2 == 0 ? Draw(30, 45) : Draw(1, 6);
            string?[] choices = Enumerable.Range(0, 40).Select(_ => random.Next(12) == 0 ? null : Draw(1, 45)).ToArray();
            foreach (double cutoff in Cutoffs)
            {
                AssertSame(Process.ExtractOne(query, choices, plain, cutoff), Process.ExtractOne(query, choices, held, cutoff));
                AssertSame(Process.Extract(query, choices, plain, 3, cutoff), Process.Extract(query, choices, held, 3, cutoff));
                AssertSame(Process.Extract(query, choices, plain, null, cutoff), Process.Extract(query, choices, held, null, cutoff));
            }
        }
    }

    private static void AssertSame(IReadOnlyList<ExtractResult> expected, IReadOnlyList<ExtractResult> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int i = 0; i < expected.Count; i++)
        {
            AssertSame(expected[i], actual[i]);
        }
    }

    private static void AssertSame(ExtractResult? expected, ExtractResult? actual)
    {
        Assert.Equal(expected.HasValue, actual.HasValue);
        if (expected is { } e && actual is { } a)
        {
            Assert.Equal(e.Index, a.Index);
            Assert.Equal(e.Choice, a.Choice);
            Assert.Equal(BitConverter.DoubleToInt64Bits(e.Score), BitConverter.DoubleToInt64Bits(a.Score));
        }
    }

    private static string Phrase(Random random, int min, int max) =>
        string.Join(" ", Enumerable.Range(0, random.Next(min, max + 1)).Select(_ => Words[random.Next(Words.Length)]));
}
