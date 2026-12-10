using System.Buffers;
using Lodestar.Text.Internal;

namespace Lodestar.Text.Distances;

// SonarLint S3776: cognitive complexity: a faithful implementation of a published rule-engine; decomposing it would break the 1:1 mapping with the reference that makes divergences auditable.
#pragma warning disable S3776

/// <summary>
/// Jaro similarity: a value in <c>[0, 1]</c> based on matching characters within a
/// sliding window and the number of transpositions among them.
/// </summary>
/// <remarks>
/// Reference behavior: <c>jellyfish.jaro_similarity</c>, empty ⇒ <c>0</c>; see
/// <c>docs/decisions/0007-the-deliberate-divergences.md</c> for the divergence.
/// Pass <see cref="TextElement.CodePoint"/> for supplementary-plane parity
/// (jellyfish operates on code points). All members are stateless and thread-safe.
/// </remarks>
public static class Jaro
{
    /// <summary>Computes the Jaro similarity of <paramref name="a"/> and <paramref name="b"/>.</summary>
    public static double Similarity(ReadOnlySpan<char> a, ReadOnlySpan<char> b, TextElement element = TextElement.Utf16Unit)
    {
        if (element != TextElement.CodePoint)
        {
            return SimilarityChars(a, b);
        }

        int[] bufA = ArrayPool<int>.Shared.Rent(Math.Max(1, a.Length));
        int[] bufB = ArrayPool<int>.Shared.Rent(Math.Max(1, b.Length));
        try
        {
            int lenA = CodePoints.Decode(a, bufA);
            int lenB = CodePoints.Decode(b, bufB);
            return SimilarityCore<int>(bufA.AsSpan(0, lenA), bufB.AsSpan(0, lenB));
        }
        finally
        {
            ArrayPool<int>.Shared.Return(bufA);
            ArrayPool<int>.Shared.Return(bufB);
        }
    }

    /// <summary>Jaro distance: <c>1 - Similarity</c>.</summary>
    public static double Distance(ReadOnlySpan<char> a, ReadOnlySpan<char> b, TextElement element = TextElement.Utf16Unit)
    {
        return 1.0 - Similarity(a, b, element);
    }

    /// <summary>Longest pair the window scan keeps: where the two are level (#1904).</summary>
    /// <remarks>The scan against the chains: 93 ns against 100 at 12 units, 113 and 111 at 16, a gap inside the run's noise, 154 against 123 at 20.</remarks>
    private const int ShortPair = 16;

    /// <summary>The UTF-16 Jaro, in time linear in the two lengths when the second is Latin-1.</summary>
    /// <remarks>
    /// The generic core scans the whole window for each unit of <paramref name="s1"/>, which is
    /// quadratic once the window is the string: 24× behind Raffinert.FuzzySharp 7 at 512 (#1904).
    /// Here each unit of <paramref name="s2"/> chains to the next of its kind, and each symbol
    /// keeps a cursor at its first position that is neither matched nor behind the window. The
    /// window's low edge only rises, and each match takes the cursor's own position, so a cursor
    /// never moves back and the greedy match is the generic core's, position for position.
    /// </remarks>
    internal static double SimilarityChars(ReadOnlySpan<char> s1, ReadOnlySpan<char> s2)
    {
        int len1 = s1.Length;
        int len2 = s2.Length;
        // Below ShortPair the window is a few units and the scan beats filling 256 cursors.
        if (len1 == 0 || len2 == 0 || Math.Max(len1, len2) <= ShortPair || !BitParallelLcs.IsLatin1(s2))
        {
            return SimilarityCore(s1, s2);
        }

        int window = Math.Max(0, Math.Max(len1, len2) / 2 - 1);
        int[] next = ArrayPool<int>.Shared.Rent(len2);
        bool[] matched1 = ArrayPool<bool>.Shared.Rent(len1);
        bool[] matched2 = ArrayPool<bool>.Shared.Rent(len2);
        try
        {
            Span<int> cursor = stackalloc int[256];
            cursor.Fill(-1);
            for (int j = len2 - 1; j >= 0; j--)
            {
                next[j] = cursor[s2[j]];
                cursor[s2[j]] = j;
            }

            Array.Clear(matched1, 0, len1);
            Array.Clear(matched2, 0, len2);
            int matches = 0;
            for (int i = 0; i < len1; i++)
            {
                char c = s1[i];
                if (c > 0xFF)
                {
                    continue;
                }

                int lo = Math.Max(0, i - window);
                int j = cursor[c];
                while (j >= 0 && j < lo)
                {
                    j = next[j];
                }

                if (j >= 0 && j < Math.Min(i + window + 1, len2))
                {
                    matched1[i] = true;
                    matched2[j] = true;
                    matches++;
                    j = next[j];
                }

                cursor[c] = j;
            }

            return matches == 0 ? 0.0 : Score(s1, s2, matched1, matched2, matches);
        }
        finally
        {
            ArrayPool<int>.Shared.Return(next);
            ArrayPool<bool>.Shared.Return(matched1);
            ArrayPool<bool>.Shared.Return(matched2);
        }
    }

    /// <summary>The similarity from the matched positions: the transposition walk both cores end in.</summary>
    private static double Score<T>(ReadOnlySpan<T> s1, ReadOnlySpan<T> s2, bool[] matched1, bool[] matched2, int matches)
        where T : IEquatable<T>
    {
        int transpositions = 0;
        int k = 0;
        for (int i = 0; i < s1.Length; i++)
        {
            if (!matched1[i])
            {
                continue;
            }
            while (!matched2[k])
            {
                k++;
            }
            if (!s1[i].Equals(s2[k]))
            {
                transpositions++;
            }
            k++;
        }

        // Matched-character mismatches always come in pairs (published Jaro
        // property), so halving with integer division is exact, matching jellyfish and rapidfuzz.
        int half = transpositions / 2;
        double m = matches;
        return (m / s1.Length + m / s2.Length + (m - half) / m) / 3.0;
    }

    /// <summary>The shared Jaro core over any sequence of equatable elements.</summary>
    internal static double SimilarityCore<T>(ReadOnlySpan<T> s1, ReadOnlySpan<T> s2)
        where T : IEquatable<T>
    {
        int len1 = s1.Length;
        int len2 = s2.Length;
        if (len1 == 0 || len2 == 0)
        {
            return 0.0;
        }

        int window = Math.Max(0, Math.Max(len1, len2) / 2 - 1);

        bool[] matched1 = ArrayPool<bool>.Shared.Rent(len1);
        bool[] matched2 = ArrayPool<bool>.Shared.Rent(len2);
        try
        {
            Array.Clear(matched1, 0, len1);
            Array.Clear(matched2, 0, len2);

            int matches = 0;
            for (int i = 0; i < len1; i++)
            {
                int lo = Math.Max(0, i - window);
                int hi = Math.Min(i + window + 1, len2);
                for (int j = lo; j < hi; j++)
                {
                    if (!matched2[j] && s1[i].Equals(s2[j]))
                    {
                        matched1[i] = true;
                        matched2[j] = true;
                        matches++;
                        break;
                    }
                }
            }

            return matches == 0 ? 0.0 : Score(s1, s2, matched1, matched2, matches);
        }
        finally
        {
            ArrayPool<bool>.Shared.Return(matched1);
            ArrayPool<bool>.Shared.Return(matched2);
        }
    }
}
