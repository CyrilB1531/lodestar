using System.Buffers;
#if NET
using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
#endif
using Lodestar.Text.Internal;

namespace Lodestar.Text.Distances;

// SonarLint S4136: the overloads are grouped by concern, with the generic core deliberately last.
#pragma warning disable S4136

/// <summary>
/// Hamming distance: the number of positions at which two sequences differ,
/// plus the absolute length difference when they are unequal.
/// </summary>
/// <remarks>
/// Matches <c>jellyfish.hamming_distance</c> except on combining-mark input; see
/// <c>docs/decisions/0007-the-deliberate-divergences.md</c>. Pass
/// <see cref="TextElement.CodePoint"/> for code-point semantics on
/// supplementary-plane input. All members are stateless and thread-safe.
/// </remarks>
public static class Hamming
{
    // Cached so the code-point path allocates no delegate per call.
    private static readonly CodePointPair.Measure MeasureCodePoints = Distance<int>;

    /// <summary>Computes the Hamming distance between <paramref name="a"/> and <paramref name="b"/>.</summary>
    public static int Distance(ReadOnlySpan<char> a, ReadOnlySpan<char> b, TextElement element = TextElement.Utf16Unit)
    {
        return element == TextElement.CodePoint
            ? DistanceCodePoints(a, b, out _, out _)
            : DistanceChars(a, b);
    }

    /// <summary>
    /// Length-normalized similarity in <c>[0, 1]</c>: <c>1 - distance / max(len(a), len(b))</c>.
    /// Two empty inputs are perfectly similar (<c>1</c>). This is a Lodestar convenience;
    /// jellyfish itself exposes only the integer distance.
    /// </summary>
    public static double NormalizedSimilarity(ReadOnlySpan<char> a, ReadOnlySpan<char> b, TextElement element = TextElement.Utf16Unit)
    {
        int distance;
        int maxLen;
        if (element == TextElement.CodePoint)
        {
            distance = DistanceCodePoints(a, b, out int lenA, out int lenB);
            maxLen = Math.Max(lenA, lenB);
        }
        else
        {
            distance = DistanceChars(a, b);
            maxLen = Math.Max(a.Length, b.Length);
        }

        return maxLen == 0 ? 1.0 : 1.0 - (double)distance / maxLen;
    }

    /// <summary>Computes the Hamming distance over any sequence of equatable elements.</summary>
    public static int Distance<T>(ReadOnlySpan<T> a, ReadOnlySpan<T> b)
        where T : IEquatable<T>
    {
        int min = Math.Min(a.Length, b.Length);
        int distance = Math.Abs(a.Length - b.Length);
        for (int i = 0; i < min; i++)
        {
            if (!a[i].Equals(b[i]))
            {
                distance++;
            }
        }
        return distance;
    }

    /// <summary>The UTF-16 distance, a register of units compared at a time where the hardware has one.</summary>
    /// <remarks>
    /// The generic loop compares one unit and branches per position; a register's equality mask
    /// counts its mismatches with one population count, the shape Raffinert.FuzzySharp 7 measured
    /// 4× to 6× ahead of that loop (#1904).
    /// </remarks>
    private static int DistanceChars(ReadOnlySpan<char> a, ReadOnlySpan<char> b)
    {
        int min = Math.Min(a.Length, b.Length);
        int distance = Math.Abs(a.Length - b.Length);
        int i = 0;
#if NET
        if (Vector128.IsHardwareAccelerated && min >= Vector128<ushort>.Count)
        {
            int equal = CountEqual(MemoryMarshal.Cast<char, ushort>(a.Slice(0, min)), MemoryMarshal.Cast<char, ushort>(b.Slice(0, min)), out i);
            distance += i - equal;
        }
#endif
        for (; i < min; i++)
        {
            if (a[i] != b[i])
            {
                distance++;
            }
        }

        return distance;
    }

#if NET
    /// <summary>How many units agree over the leading whole registers, and where those end.</summary>
    /// <remarks>
    /// An equal lane reads all ones, -1, so subtracting the comparison counts it; the counts stay
    /// in the register until the end, where reading a mask per register cost 10 ns at 64 units
    /// against Raffinert.FuzzySharp 7's 5 (#1904). A lane holds at most 65,535, so they are
    /// summed out before that many registers have passed.
    /// </remarks>
    private static int CountEqual(ReadOnlySpan<ushort> x, ReadOnlySpan<ushort> y, out int reached)
    {
        int equal = 0;
        int i = 0;
        if (Vector512.IsHardwareAccelerated)
        {
            equal = CountEqualWide(x, y, ref i);
        }

        int width = Vector256<ushort>.Count;
        while (Vector256.IsHardwareAccelerated && i + width <= x.Length)
        {
            Vector256<ushort> counts = Vector256<ushort>.Zero;
            for (int step = 0; step < ushort.MaxValue && i + width <= x.Length; step++, i += width)
            {
                counts -= Vector256.Equals(Vector256.Create(x.Slice(i, width)), Vector256.Create(y.Slice(i, width)));
            }

            equal += (int)Vector256.Sum(Vector256.WidenLower(counts) + Vector256.WidenUpper(counts));
        }

        // Narrower registers for what remains: one past the wider ones, every one on a 128-bit target.
        while (i + Vector128<ushort>.Count <= x.Length)
        {
            Vector128<ushort> same = Vector128.Equals(Vector128.Create(x.Slice(i, Vector128<ushort>.Count)), Vector128.Create(y.Slice(i, Vector128<ushort>.Count)));
            equal += BitOperations.PopCount(same.ExtractMostSignificantBits());
            i += Vector128<ushort>.Count;
        }

        reached = i;
        return equal;
    }

    /// <summary>The 512-bit part of <see cref="CountEqual"/>, advancing <paramref name="i"/> past the registers it read.</summary>
    private static int CountEqualWide(ReadOnlySpan<ushort> x, ReadOnlySpan<ushort> y, ref int i)
    {
        int equal = 0;
        int wide = Vector512<ushort>.Count;
        // Up to four registers a mask each beats the widening sum: 3.5 ns against 4.3 at 64
        // units, and past 128 the sum wins (#1904).
        for (; i + wide <= x.Length && x.Length <= 128; i += wide)
        {
            equal += BitOperations.PopCount(Vector512.Equals(Vector512.Create(x.Slice(i, wide)), Vector512.Create(y.Slice(i, wide))).ExtractMostSignificantBits());
        }

        while (i + wide <= x.Length)
        {
            Vector512<ushort> counts = Vector512<ushort>.Zero;
            for (int step = 0; step < ushort.MaxValue && i + wide <= x.Length; step++, i += wide)
            {
                counts -= Vector512.Equals(Vector512.Create(x.Slice(i, wide)), Vector512.Create(y.Slice(i, wide)));
            }

            equal += (int)Vector512.Sum(Vector512.WidenLower(counts) + Vector512.WidenUpper(counts));
        }

        return equal;
    }
#endif

    private static int DistanceCodePoints(ReadOnlySpan<char> a, ReadOnlySpan<char> b, out int lenA, out int lenB) =>
        CodePointPair.Distance(a, b, MeasureCodePoints, out lenA, out lenB);
}
