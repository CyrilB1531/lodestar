#if NET
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
#endif

namespace Lodestar.Text.Internal;

/// <summary>Common prefix and suffix removal, shared by the distances that may drop them.</summary>
internal static class Affixes
{
    /// <summary>
    /// Strips the longest common prefix and suffix from both operands, and returns how many
    /// elements went.
    /// </summary>
    /// <remarks>
    /// Edit distance discards the count, a shared affix costing no edit; the subsequence
    /// adds it back, every stripped element being in it. Safe because equal ends can always
    /// be matched to each other. <b>Not</b> safe for the longest common <i>substring</i>:
    /// trimming <c>"abc"</c> against <c>"abd"</c> reports 0 where the answer is 2.
    /// </remarks>
    public static int Trim(ref ReadOnlySpan<char> a, ref ReadOnlySpan<char> b)
    {
#if NET
        int start = a.CommonPrefixLength(b);
        int suffix = CommonSuffixLength(a.Slice(start), b.Slice(start));
        int trimmed = start + suffix;
        a = a.Slice(start, a.Length - trimmed);
        b = b.Slice(start, b.Length - trimmed);
        return trimmed;
#else
        return Trim<char>(ref a, ref b);
#endif
    }

    /// <inheritdoc cref="Trim(ref ReadOnlySpan{char}, ref ReadOnlySpan{char})"/>
    public static int Trim<T>(ref ReadOnlySpan<T> a, ref ReadOnlySpan<T> b)
        where T : IEquatable<T>
    {
        int start = 0;
        int endA = a.Length;
        int endB = b.Length;
        while (start < endA && start < endB && a[start].Equals(b[start]))
        {
            start++;
        }

        while (endA > start && endB > start && a[endA - 1].Equals(b[endB - 1]))
        {
            endA--;
            endB--;
        }

        int trimmed = start + (a.Length - endA);
        a = a[start..endA];
        b = b[start..endB];
        return trimmed;
    }

#if NET
    /// <summary>How many units <paramref name="a"/> and <paramref name="b"/> share at their ends, a register at a time.</summary>
    /// <remarks>
    /// The scalar loop was most of what a pair sharing 70 units at each end cost: 0.9 ns a unit
    /// against FuzzySharp 7's vectorized trim (#1904).
    /// </remarks>
    private static int CommonSuffixLength(ReadOnlySpan<char> a, ReadOnlySpan<char> b)
    {
        ReadOnlySpan<ushort> x = MemoryMarshal.Cast<char, ushort>(a);
        ReadOnlySpan<ushort> y = MemoryMarshal.Cast<char, ushort>(b);
        int min = Math.Min(x.Length, y.Length);
        int shared = 0;
        int width = Vector128<ushort>.Count;
        if (Vector128.IsHardwareAccelerated)
        {
            while (shared + width <= min)
            {
                Vector128<ushort> left = Vector128.Create(x.Slice(x.Length - shared - width, width));
                Vector128<ushort> right = Vector128.Create(y.Slice(y.Length - shared - width, width));
                uint differ = ~Vector128.Equals(left, right).ExtractMostSignificantBits() & ((1u << width) - 1);
                if (differ != 0)
                {
                    // The highest differing lane is the one nearest the end.
                    return shared + (width - 1 - (31 - System.Numerics.BitOperations.LeadingZeroCount(differ)));
                }

                shared += width;
            }
        }

        while (shared < min && x[x.Length - 1 - shared] == y[y.Length - 1 - shared])
        {
            shared++;
        }

        return shared;
    }
#endif
}
