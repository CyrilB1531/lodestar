using Lodestar.Text.Distances;
using Xunit;

namespace Lodestar.Text.Tests.Distances;

/// <summary>
/// The UTF-16 Jaro, which chains each symbol's positions instead of scanning the window, against
/// the code-point path, which still scans it: on text with no surrogate the two measure the same
/// units, so every pair must agree to the bit, Jaro-Winkler's boost included (#1904).
/// </summary>
public sealed class JaroKernelTests
{
    public static TheoryData<string, int> Shapes => new()
    {
        { "ab", 10 },
        { "abcd", 70 },
        { "abcdefgh", 300 },
        { "abéÿ", 140 },
        { "ab中", 70 },
    };

    [Theory]
    [MemberData(nameof(Shapes))]
    public void The_chained_match_is_the_window_scan(string alphabet, int maxLength)
    {
        // CA5394: a seeded generator gives the same pairs on every run; nothing here is secret.
#pragma warning disable CA5394
        var random = new Random((maxLength * 17) + alphabet.Length);
        for (int trial = 0; trial < 1_000; trial++)
        {
            string a = Draw(random, alphabet, maxLength);
            string b = random.Next(3) == 0 ? Shuffle(random, a) : Draw(random, alphabet, maxLength);
#pragma warning restore CA5394
            AssertSameBits(Jaro.Similarity(a, b, TextElement.CodePoint), Jaro.Similarity(a, b));
            AssertSameBits(JaroWinkler.Similarity(a, b, element: TextElement.CodePoint), JaroWinkler.Similarity(a, b));
        }
    }

    /// <summary>A first string past Latin-1 against a Latin-1 second, which keeps the chained path and skips its wide units.</summary>
    [Fact]
    public void A_wide_first_string_against_a_latin1_second_takes_the_chain()
    {
#pragma warning disable CA5394
        var random = new Random(1904);
        for (int trial = 0; trial < 1_000; trial++)
        {
            string a = Draw(random, "abé中あ", 120);
            string b = Draw(random, "abcé", 120);
#pragma warning restore CA5394
            AssertSameBits(Jaro.Similarity(a, b, TextElement.CodePoint), Jaro.Similarity(a, b));
            AssertSameBits(JaroWinkler.Similarity(a, b, element: TextElement.CodePoint), JaroWinkler.Similarity(a, b));
        }
    }

    private static void AssertSameBits(double expected, double actual) =>
        Assert.Equal(BitConverter.DoubleToInt64Bits(expected), BitConverter.DoubleToInt64Bits(actual));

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

    private static string Shuffle(Random random, string value)
    {
        char[] chars = value.ToCharArray();
        for (int edit = 0; edit < chars.Length / 4; edit++)
        {
            int at = random.Next(chars.Length);
            int to = random.Next(chars.Length);
            (chars[at], chars[to]) = (chars[to], chars[at]);
        }

        return new string(chars);
    }
#pragma warning restore CA5394
}
