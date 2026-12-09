using System.Buffers;
using Lodestar.Text.Internal;

namespace Lodestar.Text.Distances;

// SonarLint S3776: cognitive complexity: a faithful implementation of a published rule-engine; decomposing it would break the 1:1 mapping with the reference that makes divergences auditable.
// SonarLint S4136: the overloads are grouped by concern, with the generic core deliberately last.
#pragma warning disable S3776, S4136

/// <summary>
/// Optimal String Alignment distance (restricted Damerau-Levenshtein): adjacent
/// transpositions allowed, but no substring edited more than once. Not a metric.
/// </summary>
/// <remarks>
/// Reference behavior: <c>rapidfuzz.distance.OSA</c>; see
/// <c>docs/equivalence.md</c> for the divergence from
/// <see cref="DamerauLevenshtein"/>. See <see cref="TextElement"/> for the
/// UTF-16 vs code-point choice. All members are stateless and thread-safe.
/// </remarks>
public static class Osa
{
    // Cached so the code-point path allocates no delegate per call.
    private static readonly CodePointPair.Measure MeasureCodePoints = Distance<int>;

    /// <summary>Computes the OSA distance between <paramref name="a"/> and <paramref name="b"/>.</summary>
    public static int Distance(ReadOnlySpan<char> a, ReadOnlySpan<char> b, TextElement element = TextElement.Utf16Unit)
    {
        return element == TextElement.CodePoint
            ? DistanceCodePoints(a, b, out _, out _)
            : DistanceUtf16(a, b);
    }

    /// <summary>Length-normalized distance in <c>[0, 1]</c>: <c>distance / max(len(a), len(b))</c>.</summary>
    public static double NormalizedDistance(ReadOnlySpan<char> a, ReadOnlySpan<char> b, TextElement element = TextElement.Utf16Unit)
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
            distance = DistanceUtf16(a, b);
            maxLen = Math.Max(a.Length, b.Length);
        }

        return maxLen == 0 ? 0.0 : (double)distance / maxLen;
    }

    /// <summary>Length-normalized similarity in <c>[0, 1]</c>: <c>1 - NormalizedDistance</c>.</summary>
    public static double NormalizedSimilarity(ReadOnlySpan<char> a, ReadOnlySpan<char> b, TextElement element = TextElement.Utf16Unit)
    {
        return 1.0 - NormalizedDistance(a, b, element);
    }

    /// <summary>Computes the OSA distance over any sequence of equatable elements.</summary>
    public static int Distance<T>(ReadOnlySpan<T> a, ReadOnlySpan<T> b)
        where T : IEquatable<T>
    {
        // A shared prefix or suffix is matched at no cost by an optimal alignment, which is
        // why rapidfuzz trims before its OSA too; the rows then span only what differs.
        Affixes.Trim(ref a, ref b);
        int m = a.Length;
        int n = b.Length;
        if (m == 0)
        {
            return n;
        }
        if (n == 0)
        {
            return m;
        }

        // Three rolling rows of width n+1: the transposition term needs D[i-2][j-2].
        int width = n + 1;
        int[] rented = ArrayPool<int>.Shared.Rent(width * 3);
        try
        {
            Span<int> buffer = rented.AsSpan(0, width * 3);
            Span<int> prev2 = buffer.Slice(0, width);
            Span<int> prev1 = buffer.Slice(width, width);
            Span<int> current = buffer.Slice(width * 2, width);

            for (int j = 0; j <= n; j++)
            {
                prev1[j] = j; // D[0][j]
            }

            for (int i = 1; i <= m; i++)
            {
                current[0] = i;
                T ai = a[i - 1];
                for (int j = 1; j <= n; j++)
                {
                    int cost = ai.Equals(b[j - 1]) ? 0 : 1;
                    int value = prev1[j - 1] + cost;      // substitution / match
                    int deletion = prev1[j] + 1;
                    int insertion = current[j - 1] + 1;
                    if (deletion < value)
                    {
                        value = deletion;
                    }
                    if (insertion < value)
                    {
                        value = insertion;
                    }
                    if (i > 1 && j > 1
                        && ai.Equals(b[j - 2])
                        && a[i - 2].Equals(b[j - 1]))
                    {
                        int transposition = prev2[j - 2] + 1;
                        if (transposition < value)
                        {
                            value = transposition;
                        }
                    }
                    current[j] = value;
                }

                // Rotate rows: prev2 <- prev1 <- current <- (reuse old prev2).
                Span<int> recycled = prev2;
                prev2 = prev1;
                prev1 = current;
                current = recycled;
            }

            return prev1[n];
        }
        finally
        {
            ArrayPool<int>.Shared.Return(rented);
        }
    }

    /// <summary>The longest pattern <see cref="HyyroBlocked"/> can rent its 260 words a block for.</summary>
    private const int BlockedReach = int.MaxValue / 260 * 64;

    /// <summary>The UTF-16 distance, bit-parallel over a Latin-1 pattern up to <see cref="BlockedReach"/> units.</summary>
    /// <remarks>
    /// Past one word the recurrence runs over blocks of 64 rows: a pattern of 65 units took the
    /// dynamic program, 31× behind Raffinert.FuzzySharp 7 at 512 (#1904); the blocks read 551 ns
    /// against the program's 5,996 at 65 units and 1,045 against 23,451 at 128.
    /// </remarks>
    private static int DistanceUtf16(ReadOnlySpan<char> a, ReadOnlySpan<char> b)
    {
        Affixes.Trim(ref a, ref b);
        ReadOnlySpan<char> pattern = a.Length <= b.Length ? a : b;
        ReadOnlySpan<char> text = a.Length <= b.Length ? b : a;
        // Past BlockedReach the 260 words a block rents would overflow an int count.
        if (pattern.Length == 0 || pattern.Length > BlockedReach || !BitParallelLcs.IsLatin1(pattern))
        {
            return Distance<char>(a, b);
        }

        return pattern.Length <= 64 ? Hyyro(pattern, text) : HyyroBlocked(pattern, text);
    }

    /// <summary>Hyyrö's (2003) OSA recurrence over blocks of 64 pattern rows.</summary>
    /// <remarks>
    /// <see cref="Hyyro"/> with each word's carries handed up to the next: the addition's carry,
    /// the top bit of each horizontal delta, and the top bit of <c>~D0 &amp; Eq</c> the
    /// transposition term shifts. Row 0 grows by one per column, so the first block takes a
    /// horizontal increase in, as the single-word kernel's <c>| 1</c> does.
    /// </remarks>
    private static int HyyroBlocked(ReadOnlySpan<char> pattern, ReadOnlySpan<char> text)
    {
        int words = (pattern.Length + 63) >> 6;
        ulong[] rented = ArrayPool<ulong>.Shared.Rent((256 + 4) * words);
        try
        {
            Span<ulong> all = rented.AsSpan(0, (256 + 4) * words);
            all.Clear();
            Span<ulong> peq = all.Slice(0, 256 * words);
            Span<ulong> vp = all.Slice(256 * words, words);
            Span<ulong> vn = all.Slice((257 * words), words);
            Span<ulong> d0 = all.Slice(258 * words, words);
            Span<ulong> previousEq = all.Slice(259 * words, words);
            for (int i = 0; i < pattern.Length; i++)
            {
                peq[(pattern[i] * words) + (i >> 6)] |= 1UL << (i & 63);
            }

            vp.Fill(ulong.MaxValue);
            ulong last = 1UL << ((pattern.Length - 1) & 63);
            int distance = pattern.Length;
            foreach (char c in text)
            {
                ReadOnlySpan<ulong> eq = c < 256 ? peq.Slice(c * words, words) : ReadOnlySpan<ulong>.Empty;
                ulong addCarry = 0UL;
                ulong hpCarry = 1UL;
                ulong hnCarry = 0UL;
                ulong trCarry = 0UL;
                ulong topHp = 0UL;
                ulong topHn = 0UL;
                for (int w = 0; w < words; w++)
                {
                    ulong e = eq.IsEmpty ? 0UL : eq[w];
                    ulong reach = ~d0[w] & e;
                    ulong transposition = ((reach << 1) | trCarry) & previousEq[w];
                    trCarry = reach >> 63;

                    ulong x = e & vp[w];
                    ulong sum = x + vp[w] + addCarry;
                    addCarry = sum < x || (addCarry != 0UL && sum == x) ? 1UL : 0UL;

                    ulong d = (sum ^ vp[w]) | e | vn[w] | transposition;
                    ulong hp = vn[w] | ~(d | vp[w]);
                    ulong hn = d & vp[w];
                    topHp = hp;
                    topHn = hn;
                    ulong shiftedHp = (hp << 1) | hpCarry;
                    ulong shiftedHn = (hn << 1) | hnCarry;
                    hpCarry = hp >> 63;
                    hnCarry = hn >> 63;
                    vp[w] = shiftedHn | ~(d | shiftedHp);
                    vn[w] = shiftedHp & d;
                    d0[w] = d;
                    previousEq[w] = e;
                }

                // The loop ends on the top block, so its deltas are what the last row moved by.
                if ((topHp & last) != 0UL)
                {
                    distance++;
                }
                else if ((topHn & last) != 0UL)
                {
                    distance--;
                }
            }

            return distance;
        }
        finally
        {
            ArrayPool<ulong>.Shared.Return(rented);
        }
    }

    /// <summary>Hyyrö's (2003) bit-parallel OSA over a Latin-1 pattern of at most 64 units.</summary>
    /// <remarks>
    /// Myers' Levenshtein recurrence with one more term, <c>TR</c>, which marks the cells a
    /// transposition of the previous and current text characters reaches. The distance is
    /// symmetric, so the shorter operand is the pattern; a text unit above U+00FF matches nothing.
    /// </remarks>
    private static int Hyyro(ReadOnlySpan<char> pattern, ReadOnlySpan<char> text)
    {
        Span<ulong> peq = stackalloc ulong[256];
        for (int i = 0; i < pattern.Length; i++)
        {
            peq[pattern[i]] |= 1UL << i;
        }

        ulong vp = ulong.MaxValue;
        ulong vn = 0UL;
        ulong d0 = 0UL;
        ulong previousEq = 0UL;
        ulong last = 1UL << (pattern.Length - 1);
        int distance = pattern.Length;
        foreach (char c in text)
        {
            ulong eq = c < 256 ? peq[c] : 0UL;
            ulong transposition = ((~d0 & eq) << 1) & previousEq;
            d0 = (((eq & vp) + vp) ^ vp) | eq | vn | transposition;
            ulong hp = vn | ~(d0 | vp);
            ulong hn = d0 & vp;
            if ((hp & last) != 0UL)
            {
                distance++;
            }
            else if ((hn & last) != 0UL)
            {
                distance--;
            }

            hp = (hp << 1) | 1UL;
            hn <<= 1;
            vp = hn | ~(d0 | hp);
            vn = hp & d0;
            previousEq = eq;
        }

        return distance;
    }

    private static int DistanceCodePoints(ReadOnlySpan<char> a, ReadOnlySpan<char> b, out int lenA, out int lenB) =>
        CodePointPair.Distance(a, b, MeasureCodePoints, out lenA, out lenB);
}
