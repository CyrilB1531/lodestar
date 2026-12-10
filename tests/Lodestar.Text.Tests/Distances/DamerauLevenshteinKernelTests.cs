using Lodestar.Text.Distances;
using Xunit;

namespace Lodestar.Text.Tests.Distances;

/// <summary>
/// The UTF-16 distance, whose symbol ids come from a Latin-1 table, and the generic path, whose
/// ids come from a dictionary, against the whole Lowrance-Wagner table they both shortcut (#1904).
/// </summary>
public sealed class DamerauLevenshteinKernelTests
{
    public static TheoryData<string, int> Shapes => new()
    {
        { "abc", 12 },
        { "abcdéÿ", 70 },
        { "ab中", 40 },
        { "abcdefghij", 200 },
    };

    [Theory]
    [MemberData(nameof(Shapes))]
    public void The_table_ids_answer_what_the_dictionary_ids_answer(string alphabet, int maxLength)
    {
        // CA5394: a seeded generator gives the same pairs on every run; nothing here is secret.
#pragma warning disable CA5394
        var random = new Random((maxLength * 13) + alphabet.Length);
        for (int trial = 0; trial < 500; trial++)
        {
            string a = Draw(random, alphabet, maxLength);
            string b = random.Next(2) == 0 ? Swap(random, a) : Draw(random, alphabet, maxLength);
#pragma warning restore CA5394
            int expected = Reference(a, b);
            Assert.Equal(expected, DamerauLevenshtein.Distance<char>(a.AsSpan(), b.AsSpan()));
            Assert.Equal(expected, DamerauLevenshtein.Distance(a, b));
            string first = b;
            string second = a;
            Assert.Equal(expected, DamerauLevenshtein.Distance(first, second));
        }
    }

#pragma warning disable CA5394
    private static string Draw(Random random, string alphabet, int maxLength)
    {
        char[] chars = new char[random.Next(maxLength + 1)];
        for (int i = 0; i < chars.Length; i++)
        {
            chars[i] = alphabet[random.Next(alphabet.Length)];
        }

        return new string(chars);
    }

    private static string Swap(Random random, string value)
    {
        char[] chars = value.ToCharArray();
        for (int edit = 0; edit < 4 && chars.Length > 1; edit++)
        {
            int at = random.Next(chars.Length - 1);
            (chars[at], chars[at + 1]) = (chars[at + 1], chars[at]);
        }

        return new string(chars);
    }
#pragma warning restore CA5394

    /// <summary>The full (m + 2) × (n + 2) table of Lowrance and Wagner, with no trim and no row reuse.</summary>
    private static int Reference(string a, string b)
    {
        int m = a.Length;
        int n = b.Length;
        int big = m + n;
        var lastRow = new Dictionary<char, int>();
        int[][] d = new int[m + 2][];
        for (int i = 0; i < m + 2; i++)
        {
            d[i] = new int[n + 2];
        }

        d[0][0] = big;
        for (int i = 0; i <= m; i++)
        {
            d[i + 1][0] = big;
            d[i + 1][1] = i;
        }

        for (int j = 0; j <= n; j++)
        {
            d[0][j + 1] = big;
            d[1][j + 1] = j;
        }

        for (int i = 1; i <= m; i++)
        {
            int lastMatch = 0;
            for (int j = 1; j <= n; j++)
            {
                int k = lastRow.TryGetValue(b[j - 1], out int row) ? row : 0;
                int l = lastMatch;
                int cost = a[i - 1] == b[j - 1] ? 0 : 1;
                if (cost == 0)
                {
                    lastMatch = j;
                }

                d[i + 1][j + 1] = Math.Min(
                    Math.Min(d[i][j] + cost, d[i + 1][j] + 1),
                    Math.Min(d[i][j + 1] + 1, d[k][l] + (i - k - 1) + 1 + (j - l - 1)));
            }

            lastRow[a[i - 1]] = i;
        }

        return d[m + 1][n + 1];
    }
}
