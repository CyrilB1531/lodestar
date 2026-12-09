using System.Buffers;
using Lodestar.Text.Internal;

namespace Lodestar.Text.Distances;

// SonarLint S3776: cognitive complexity: a faithful implementation of a published rule-engine; decomposing it would break the 1:1 mapping with the reference that makes divergences auditable.
// SonarLint S4136: the overloads are grouped by concern, with the generic core deliberately last.
#pragma warning disable S3776, S4136

/// <summary>
/// Unrestricted Damerau-Levenshtein (Lowrance-Wagner: insertions, deletions,
/// substitutions and transpositions of adjacent characters, a substring editable
/// more than once, unlike <see cref="Osa"/>). A true metric at unit costs.
/// </summary>
/// <remarks>
/// Reference behavior: <c>rapidfuzz.distance.DamerauLevenshtein</c>; see
/// <c>docs/equivalence.md</c>. See <see cref="TextElement"/> for the UTF-16
/// vs code-point choice. All members are stateless and thread-safe.
/// </remarks>
public static class DamerauLevenshtein
{
    // Cached so the code-point path allocates no delegate per call.
    private static readonly CodePointPair.Measure MeasureCodePoints = Distance<int>;

    /// <summary>Computes the Damerau-Levenshtein distance between <paramref name="a"/> and <paramref name="b"/>.</summary>
    public static int Distance(ReadOnlySpan<char> a, ReadOnlySpan<char> b, TextElement element = TextElement.Utf16Unit)
    {
        return element == TextElement.CodePoint
            ? DistanceCodePoints(a, b, out _, out _)
            : DistanceChars(a, b);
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
            distance = DistanceChars(a, b);
            maxLen = Math.Max(a.Length, b.Length);
        }

        return maxLen == 0 ? 0.0 : (double)distance / maxLen;
    }

    /// <summary>Length-normalized similarity in <c>[0, 1]</c>: <c>1 - NormalizedDistance</c>.</summary>
    public static double NormalizedSimilarity(ReadOnlySpan<char> a, ReadOnlySpan<char> b, TextElement element = TextElement.Utf16Unit)
    {
        return 1.0 - NormalizedDistance(a, b, element);
    }

    /// <summary>Computes the Damerau-Levenshtein distance over any sequence of equatable elements.</summary>
    /// <remarks>
    /// The common prefix and suffix go first, as rapidfuzz strips them; the rest runs Zhao and
    /// Sahni's linear-space recurrence over the shorter side, three rows instead of the whole
    /// (m + 2) × (n + 2) table (#1199).
    /// </remarks>
    public static int Distance<T>(ReadOnlySpan<T> a, ReadOnlySpan<T> b)
        where T : IEquatable<T>
    {
        Affixes.Trim(ref a, ref b);
        // The distance is symmetric, so the shorter side takes the columns and the rows cost its length.
        if (b.Length > a.Length)
        {
            ReadOnlySpan<T> longer = b;
            b = a;
            a = longer;
        }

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

        // Each symbol of b gets a dense id once and a reuses them (0 when b lacks it): a transposition
        // only ever asks where b's symbol last occurred in a, so a's other symbols need no slot (#828).
        var ids = new Dictionary<T, int>();
        int[] bIds = new int[n];
        for (int j = 0; j < n; j++)
        {
            if (!ids.TryGetValue(b[j], out int id))
            {
                id = ids.Count + 1;
                ids.Add(b[j], id);
            }

            bIds[j] = id;
        }

        int[] aIds = new int[m];
        for (int i = 0; i < m; i++)
        {
            aIds[i] = ids.TryGetValue(a[i], out int known) ? known : 0;
        }

        return Zhao(aIds, bIds, ids.Count);
    }

    /// <summary>The UTF-16 distance, with symbol ids read from a table where both sides are Latin-1.</summary>
    /// <remarks>
    /// The recurrence compares ids only, so the table changes no answer; the hashing it replaces
    /// was most of what a short pair cost (#1904).
    /// </remarks>
    private static int DistanceChars(ReadOnlySpan<char> a, ReadOnlySpan<char> b)
    {
        Affixes.Trim(ref a, ref b);
        if (b.Length > a.Length)
        {
            ReadOnlySpan<char> longer = b;
            b = a;
            a = longer;
        }

        if (a.Length == 0 || b.Length == 0)
        {
            return a.Length + b.Length;
        }

        if (!BitParallelLcs.IsLatin1(a) || !BitParallelLcs.IsLatin1(b))
        {
            return Distance<char>(a, b);
        }

        Span<int> table = stackalloc int[256];
        int symbols = 0;
        int[] bIds = new int[b.Length];
        for (int j = 0; j < b.Length; j++)
        {
            ref int id = ref table[b[j]];
            if (id == 0)
            {
                id = ++symbols;
            }

            bIds[j] = id;
        }

        int[] aIds = new int[a.Length];
        for (int i = 0; i < a.Length; i++)
        {
            aIds[i] = table[a[i]];
        }

        return Zhao(aIds, bIds, symbols);
    }

    /// <summary>Widest row allocated outright, in ints; a wider one is rented.</summary>
    private const int OwnedRow = 128;

    /// <summary>Zhao and Sahni's linear-space recurrence over symbol ids, <paramref name="aIds"/> the longer side.</summary>
    /// <remarks>
    /// An id of 0 in <paramref name="aIds"/> is a symbol <paramref name="bIds"/> never holds. "No
    /// row yet" and "no column yet" are sentinels far enough back that the two transposition terms
    /// they feed can never win, rather than tests on every cell; those terms are summed in
    /// <see cref="long"/> so a sentinel cannot wrap them (#1904).
    /// </remarks>
    private static int Zhao(int[] aIds, int[] bIds, int symbols)
    {
        int n = bIds.Length;
        int width = n + 2;
        if (width <= OwnedRow)
        {
            return Zhao(aIds, bIds, symbols, new int[width], new int[width], new int[width]);
        }

        int[] row = ArrayPool<int>.Shared.Rent(width);
        int[] previous = ArrayPool<int>.Shared.Rent(width);
        int[] saved = ArrayPool<int>.Shared.Rent(width);
        try
        {
            return Zhao(aIds, bIds, symbols, row, previous, saved);
        }
        finally
        {
            ArrayPool<int>.Shared.Return(saved);
            ArrayPool<int>.Shared.Return(previous);
            ArrayPool<int>.Shared.Return(row);
        }
    }

    /// <summary>The recurrence over three rows of at least <c>bIds.Length + 2</c> ints each.</summary>
    /// <remarks>
    /// Arrays, not spans of one buffer: a span is two registers and three of them spilled from the
    /// inner loop, which measured 19% slower at 512 and stack zeroing 25% slower at 8 (#1904).
    /// </remarks>
    private static int Zhao(int[] aIds, int[] bIds, int symbols, int[] row, int[] previous, int[] saved)
    {
        int m = aIds.Length;
        int n = bIds.Length;
        int big = m + 1; // past any distance, which is at most the longer length
        int never = -big; // a row or column so far back the term it feeds exceeds big
        int[] lastRow = new int[symbols + 1]; // symbol id -> last row of a holding it
        lastRow.AsSpan().Fill(never);

        // Three rows offset by one, so column -1 exists: the row being written, the row before it,
        // and each column's value two rows up at its last match (Zhao's FR).
        int width = n + 2;
        row[0] = big;
        for (int j = 0; j <= n; j++)
        {
            row[j + 1] = j;
        }

        previous.AsSpan(0, width).Fill(big);
        saved.AsSpan(0, width).Fill(big);

        for (int i = 1; i <= m; i++)
        {
            // row now holds the row two up, which the transpositions read before it is overwritten.
            int[] swap = row;
            row = previous;
            previous = swap;

            int aId = aIds[i - 1];
            int lastMatchCol = never; // l: the last column of this row where b matched a[i - 1]
            int twoUpLeft = row[1];   // H[i-2][j-1] as j advances
            int twoUpAtMatch = big;   // H[i-2][l-1], saved at the last match of this row
            row[1] = i;

            for (int j = 1; j <= n; j++)
            {
                int bId = bIds[j - 1];
                int value = Math.Min(previous[j] + (aId == bId ? 0 : 1), Math.Min(row[j], previous[j + 1]) + 1);
                if (aId == bId)
                {
                    lastMatchCol = j;
                    saved[j + 1] = previous[j - 1];
                    twoUpAtMatch = twoUpLeft;
                }
                else
                {
                    int lastMatchRow = lastRow[bId];
                    // Summed in long: a sentinel term reaches 3m, past an int beyond ~700M units.
                    if (j - lastMatchCol == 1)
                    {
                        value = (int)Math.Min(value, (long)saved[j + 1] + i - lastMatchRow);
                    }
                    else if (i - lastMatchRow == 1)
                    {
                        value = (int)Math.Min(value, (long)twoUpAtMatch + j - lastMatchCol);
                    }
                }

                twoUpLeft = row[j + 1];
                row[j + 1] = value;
            }

            lastRow[aId] = i;
        }

        return row[n + 1];
    }

    private static int DistanceCodePoints(ReadOnlySpan<char> a, ReadOnlySpan<char> b, out int lenA, out int lenB) =>
        CodePointPair.Distance(a, b, MeasureCodePoints, out lenA, out lenB);
}
