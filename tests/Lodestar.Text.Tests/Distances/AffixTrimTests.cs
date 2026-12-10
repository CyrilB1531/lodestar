using Lodestar.Text.Internal;
using Xunit;

namespace Lodestar.Text.Tests.Distances;

/// <summary>
/// The UTF-16 trim, which finds the shared ends a register at a time on .NET 10, against the
/// generic one it shortcuts: every affix length around a register's width, the first difference
/// in every lane, and operands of unequal length (#1904).
/// </summary>
public sealed class AffixTrimTests
{
    [Fact]
    public void Trim_over_chars_cuts_what_the_generic_trim_cuts()
    {
        // CA5394: a seeded generator gives the same pairs on every run; nothing here is secret.
#pragma warning disable CA5394
        var random = new Random(1904);
        const string alphabet = "abé中";
        for (int prefix = 0; prefix <= 20; prefix++)
        {
            for (int suffix = 0; suffix <= 40; suffix++)
            {
                for (int trial = 0; trial < 4; trial++)
                {
                    string shared = Draw(random, alphabet, prefix + suffix);
                    string head = shared.Remove(prefix);
                    string tail = shared.Remove(0, prefix);
                    string a = head + Draw(random, alphabet, random.Next(4)) + tail;
                    string b = head + Draw(random, alphabet, random.Next(4)) + tail;
                    AssertSameTrim(a, b);
                }
            }
        }
#pragma warning restore CA5394
    }

    [Fact]
    public void One_operand_ending_the_other_trims_to_the_shorter_length()
    {
        AssertSameTrim("xyzabcdefghijklmnopqrstu", "abcdefghijklmnopqrstu");
        AssertSameTrim(string.Empty, "abcdefghijklmnopqrstu");
        AssertSameTrim("abcdefghijklmnopqrstu", "abcdefghijklmnopqrstu");
    }

    private static void AssertSameTrim(string a, string b)
    {
        ReadOnlySpan<char> x = a.AsSpan();
        ReadOnlySpan<char> y = b.AsSpan();
        int trimmed = Affixes.Trim(ref x, ref y);

        ReadOnlySpan<char> genericX = a.AsSpan();
        ReadOnlySpan<char> genericY = b.AsSpan();
        int genericTrimmed = Affixes.Trim<char>(ref genericX, ref genericY);

        Assert.Equal(genericTrimmed, trimmed);
        Assert.Equal(genericX.ToString(), x.ToString());
        Assert.Equal(genericY.ToString(), y.ToString());
    }

#pragma warning disable CA5394
    private static string Draw(Random random, string alphabet, int length)
    {
        var text = new char[length];
        for (int i = 0; i < text.Length; i++)
        {
            text[i] = alphabet[random.Next(alphabet.Length)];
        }

        return new string(text);
    }
#pragma warning restore CA5394
}
