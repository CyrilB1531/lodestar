using Xunit;

namespace Lodestar.Fuzzy.Tests;

// CA5394/S2245 (insecure randomness): a seeded Random draws a reproducible corpus, so a failing
// pair can be reached again from the seed alone. No security use.
#pragma warning disable CA5394, S2245

/// <summary>
/// <see cref="Fuzz.WRatio(string, string)"/> skips a sort ratio a set ratio of 100 makes moot, and
/// the set ratios answer 100 without writing the strings when one set holds the other: each must
/// still be rapidfuzz's composition of the public ratios, bit for bit (#1904).
/// </summary>
public sealed class WRatioCompositionTests
{
    private static readonly string[] Words = ["new", "york", "mets", "new", "yorks", "a", "met", "s"];

    [Fact]
    public void WRatio_is_the_composition_of_the_public_ratios()
    {
        var random = new Random(1904);
        for (int trial = 0; trial < 5_000; trial++)
        {
            string a = Phrase(random);
            string b = random.Next(3) == 0 ? Subset(random, a) : Phrase(random);
            AssertSameBits(Composition(a, b), Fuzz.WRatio(a, b));
        }
    }

    [Fact]
    public void A_set_holding_the_other_scores_100_and_any_shared_token_scores_100_partially()
    {
        var random = new Random(1905);
        for (int trial = 0; trial < 2_000; trial++)
        {
            string a = Phrase(random);
            string b = Subset(random, a);
            AssertSameBits(Reference(a, b, partial: false), Fuzz.TokenSetRatio(a, b));
            AssertSameBits(Reference(a, b, partial: true), Fuzz.PartialTokenSetRatio(a, b));
            string c = Phrase(random);
            AssertSameBits(Reference(a, c, partial: false), Fuzz.TokenSetRatio(a, c));
            AssertSameBits(Reference(a, c, partial: true), Fuzz.PartialTokenSetRatio(a, c));
        }
    }

    [Fact]
    public void Token_ranges_split_and_sort_as_Split_and_an_ordinal_sort_do()
    {
        // Past sixteen tokens the sort changes hands, and every separator char.IsWhiteSpace knows splits.
        string[] separators = [" ", "  ", "\t", "\n", "\u00A0", "\u2003", "\u3000"];
        string[] words = ["new", "New", "york", "yörk", "é", "e\u0301", "mets", "z", "Z", "a"];
        var random = new Random(1906);
        for (int trial = 0; trial < 2_000; trial++)
        {
            string a = Text(random, words, separators);
            string b = Text(random, words, separators);
            string sortedA = string.Join(" ", Sorted(a));
            string sortedB = string.Join(" ", Sorted(b));
            AssertSameBits(Fuzz.Ratio(sortedA, sortedB), Fuzz.TokenSortRatio(a, b));
            AssertSameBits(Fuzz.PartialRatio(sortedA, sortedB), Fuzz.PartialTokenSortRatio(a, b));
            AssertSameBits(Reference(a, b, partial: false), Fuzz.TokenSetRatio(a, b));
            AssertSameBits(Composition(a, b), Fuzz.WRatio(a, b));
        }
    }

    private static string Text(Random random, string[] words, string[] separators)
    {
        var text = new System.Text.StringBuilder();
        int count = random.Next(0, 40);
        for (int i = 0; i < count; i++)
        {
            text.Append(separators[random.Next(separators.Length)]).Append(words[random.Next(words.Length)]);
        }

        return text.Append(separators[random.Next(separators.Length)]).ToString();
    }

    private static string[] Sorted(string text)
    {
        string[] tokens = Tokens(text);
        Array.Sort(tokens, StringComparer.Ordinal);
        return tokens;
    }

    /// <summary>rapidfuzz's <c>WRatio</c>, written out over the public ratios.</summary>
    private static double Composition(string a, string b)
    {
        if (a.Length == 0 || b.Length == 0)
        {
            return 0.0;
        }

        const double UnbaseScale = 0.95;
        double lenRatio = (double)Math.Max(a.Length, b.Length) / Math.Min(a.Length, b.Length);
        double best = Fuzz.Ratio(a, b);
        if (lenRatio < 1.5)
        {
            best = Math.Max(best, Fuzz.TokenSortRatio(a, b) * UnbaseScale);
            return Math.Max(best, Reference(a, b, partial: false) * UnbaseScale);
        }

        double partialScale = lenRatio > 8.0 ? 0.6 : 0.9;
        best = Math.Max(best, Fuzz.PartialRatio(a, b) * partialScale);
        best = Math.Max(best, Fuzz.PartialTokenSortRatio(a, b) * UnbaseScale * partialScale);
        return Math.Max(best, Reference(a, b, partial: true) * UnbaseScale * partialScale);
    }

    /// <summary>The token set ratio with nothing skipped: every string written, every ratio taken.</summary>
    private static double Reference(string a, string b, bool partial)
    {
        var setA = new SortedSet<string>(Tokens(a), StringComparer.Ordinal);
        var setB = new SortedSet<string>(Tokens(b), StringComparer.Ordinal);
        if (setA.Count == 0 || setB.Count == 0)
        {
            return 0.0;
        }

        string sect = string.Join(" ", setA.Intersect(setB, StringComparer.Ordinal));
        string onlyA = string.Join(" ", setA.Except(setB, StringComparer.Ordinal));
        string onlyB = string.Join(" ", setB.Except(setA, StringComparer.Ordinal));
        string first = Combine(sect, onlyA);
        string second = Combine(sect, onlyB);
        Func<string, string, double> ratio = partial ? Fuzz.PartialRatio : Fuzz.Ratio;
        double best = ratio(first, second);
        if (sect.Length > 0)
        {
            best = Math.Max(best, Math.Max(ratio(sect, first), ratio(sect, second)));
        }

        return best;
    }

    private static string Combine(string sect, string only)
    {
        if (sect.Length == 0)
        {
            return only;
        }

        return only.Length == 0 ? sect : sect + " " + only;
    }

    private static string[] Tokens(string text) => text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

    private static string Phrase(Random random) =>
        string.Join(" ", Enumerable.Range(0, random.Next(0, 7)).Select(_ => Words[random.Next(Words.Length)]));

    private static string Subset(Random random, string phrase) =>
        string.Join(" ", Tokens(phrase).Where(_ => random.Next(3) != 0).Reverse());

    private static void AssertSameBits(double expected, double actual) =>
        Assert.Equal(BitConverter.DoubleToInt64Bits(expected), BitConverter.DoubleToInt64Bits(actual));
}
