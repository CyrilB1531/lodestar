using Lodestar.Text.Distances;
using Xunit;

namespace Lodestar.Text.Tests.Distances;

/// <summary>
/// The UTF-16 distance, which compares a register of units at a time, against the generic loop
/// it replaced: every length around a register's width, unequal lengths, units past Latin-1 (#1904).
/// </summary>
public sealed class HammingKernelTests
{
    [Fact]
    public void Distance_equals_the_generic_loop_around_every_register_width()
    {
        // CA5394: a seeded generator gives the same pairs on every run; nothing here is secret.
#pragma warning disable CA5394
        var random = new Random(1904);
        const string alphabet = "abé中";
        // To 136: registers are read a mask each up to 128 units, by the widening sum past it.
        for (int length = 0; length <= 136; length++)
        {
            for (int trial = 0; trial < 20; trial++)
            {
                char[] a = new char[length];
                for (int i = 0; i < length; i++)
                {
                    a[i] = alphabet[random.Next(alphabet.Length)];
                }

                char[] b = new char[length + random.Next(3)];
                for (int i = 0; i < b.Length; i++)
                {
                    b[i] = i < length && random.Next(4) != 0 ? a[i] : alphabet[random.Next(alphabet.Length)];
                }
#pragma warning restore CA5394

                int expected = Hamming.Distance<char>(a, b);
                Assert.Equal(expected, Hamming.Distance(new string(a), new string(b)));
                Assert.Equal(expected, Hamming.Distance(new string(b), new string(a)));
            }
        }
    }

    /// <summary>
    /// Past 65,535 registers of 32 units the per-lane counts are summed out before a lane wraps;
    /// 2.2M units crosses that on a 512-bit host and twice over on a 256-bit one.
    /// </summary>
    [Fact]
    public void Distance_equals_the_generic_loop_past_the_lane_count_flush()
    {
        char[] a = new string('a', 2_200_000).ToCharArray();
        char[] b = (char[])a.Clone();
        for (int i = 7; i < b.Length; i += 9_973)
        {
            b[i] = 'b';
        }

        Assert.Equal(Hamming.Distance<char>(a, b), Hamming.Distance(new string(a), new string(b)));
    }
}
