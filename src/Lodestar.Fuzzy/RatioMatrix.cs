#if NET
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
#endif
using Lodestar.Text.Distances;

namespace Lodestar.Fuzzy;

/// <summary>
/// The score matrix under <see cref="Fuzz.Ratio(string, string)"/>, <see cref="Process.Cdist"/>'s
/// default scorer, with the equality table of a query up to 128 Latin-1 units built once rather
/// than per pair (#1904).
/// </summary>
/// <remarks>
/// With a vector unit on .NET 10, a query of 1 to 64 Latin-1 units takes a SIMD lane beside its width
/// class where enough share it, as rapidfuzz's <c>cdist</c> does, by Hyyrö's recurrence (decision 0002); any
/// other holds an <see cref="IndelPattern"/> from three choices. Every cell is the pairwise bits.
/// </remarks>
internal static class RatioMatrix
{
    /// <summary>Fills <paramref name="scores"/>, row-major, zeroing a cell under <paramref name="scoreCutoff"/>.</summary>
    internal static void Fill(
        IReadOnlyList<string?> queries, IReadOnlyList<string?> choices, double scoreCutoff, double[] scores)
    {
        int rows = queries.Count;
        int columns = choices.Count;
        var held = new bool[rows];
#if NET
        // The widest batch of the narrowest class is the most any class can pack; if it cannot pay, none can.
        if (Vector.IsHardwareAccelerated && columns > 0 && Pays(Math.Min(rows, 2 * Vector<byte>.Count), columns))
        {
            PackAll(queries, choices, scoreCutoff, scores, held);
        }
#endif

        for (int row = 0; row < rows; row++)
        {
            string? query = queries[row];
            if (query is null || held[row])
            {
                continue;
            }

            FillRow(query, choices, scoreCutoff, scores.AsSpan(row * columns, columns));
        }
    }

    /// <summary>One row not packed into a lane: a held pattern from <see cref="Process.HoldFrom"/> choices, the pairwise call below.</summary>
    private static void FillRow(string query, IReadOnlyList<string?> choices, double scoreCutoff, Span<double> row)
    {
        using IndelPattern? pattern = row.Length >= Process.HoldFrom ? IndelPattern.For(query) : null;
        for (int column = 0; column < row.Length; column++)
        {
            string? choice = choices[column];
            if (choice is null || BelowLengthCeiling(query.Length, choice.Length, scoreCutoff))
            {
                continue;
            }

            double score = pattern is null ? Fuzz.Ratio(query, choice) : 100.0 * pattern.NormalizedSimilarity(choice.AsSpan());
            row[column] = Cut(score, scoreCutoff);
        }
    }

    /// <summary>Whether the two lengths alone put a pair under the cutoff, with no scan able to lift it.</summary>
    /// <remarks><see cref="Fuzz.LengthCeiling"/> is exact where it binds, so a pair scoring the cutoff to the last bit survives (#1134).</remarks>
    private static bool BelowLengthCeiling(int a, int b, double scoreCutoff) =>
        scoreCutoff > 0.0 && Fuzz.LengthCeiling(a, b) < scoreCutoff;

    private static double Cut(double score, double scoreCutoff) => score >= scoreCutoff ? score : 0.0;

#if NET
    /// <summary>Whether a width class of <paramref name="rows"/> queries saves more than its tables cost.</summary>
    /// <remarks>
    /// Measured against held patterns on an AVX-512 Ryzen: a pass costs 4/3 of a held row per
    /// choice, the tables about 33 held cells, so one query never gains (5,436 ns against 3,856 at
    /// 256 choices) and two do from 50 choices (#1904).
    /// </remarks>
    private static bool Pays(int rows, int columns) => ((3L * rows) - 4) * columns >= 100;

    /// <summary>One entry per Latin-1 unit; a unit above it matches no packed query.</summary>
    private const int Entries = 256;

    /// <summary>The ratio from the LCS, by the expression <c>Indel.NormalizedSimilarity</c> evaluates, times 100.</summary>
    private static double Ratio(int m, int n, int lcs)
    {
        int total = m + n;
        int distance = total - (2 * lcs);
        return 100.0 * (1.0 - (total == 0 ? 0.0 : (double)distance / total));
    }

    /// <summary>The width class a query of <paramref name="length"/> units packs into: 8, 16, 32 or 64 bits a lane.</summary>
    private static int WidthClass(int length)
    {
        if (length <= 8)
        {
            return 0;
        }

        if (length <= 16)
        {
            return 1;
        }

        return length <= 32 ? 2 : 3;
    }

    /// <summary>Packs every query a lane can hold, by width class, and marks it held.</summary>
    private static void PackAll(
        IReadOnlyList<string?> queries, IReadOnlyList<string?> choices, double scoreCutoff, double[] scores, bool[] held)
    {
        var classes = new List<int>[4];
        for (int i = 0; i < classes.Length; i++)
        {
            classes[i] = [];
        }

        for (int row = 0; row < queries.Count; row++)
        {
            string? query = queries[row];
            if (query is null || query.Length is 0 or > 64 || !IsLatin1(query))
            {
                continue;
            }

            classes[WidthClass(query.Length)].Add(row);
        }

        int columns = choices.Count;
        int[] lanes = [2 * Vector<byte>.Count, 2 * Vector<ushort>.Count, 2 * Vector<uint>.Count, 2 * Vector<ulong>.Count];
        for (int c = 0; c < classes.Length; c++)
        {
            List<int> rows = classes[c];
            KeepWhatPays(rows, lanes[c], columns);
            for (int i = 0; i < rows.Count; i++)
            {
                held[rows[i]] = true;
            }
        }

        Pack<byte>(classes[0], queries, choices, scores);
        Pack<ushort>(classes[1], queries, choices, scores);
        Pack<uint>(classes[2], queries, choices, scores);
        Pack<ulong>(classes[3], queries, choices, scores);

        var lengths = new double[columns];
        for (int column = 0; column < columns; column++)
        {
            lengths[column] = choices[column]?.Length ?? double.NaN;
        }

        for (int row = 0; row < queries.Count; row++)
        {
            if (held[row])
            {
                Finish(scores.AsSpan(row * columns, columns), queries[row]!.Length, lengths, scoreCutoff);
            }
        }
    }

    /// <summary>Drops the batches of <paramref name="lanes"/> queries, the last one partly filled, that do not pay.</summary>
    /// <remarks>Each batch is its own pass and its own table, so a short remainder is judged alone.</remarks>
    private static void KeepWhatPays(List<int> rows, int lanes, int columns)
    {
        int whole = rows.Count / lanes * lanes;
        if (!Pays(Math.Min(lanes, rows.Count), columns))
        {
            rows.Clear();
        }
        else if (rows.Count > whole && !Pays(rows.Count - whole, columns))
        {
            rows.RemoveRange(whole, rows.Count - whole);
        }
    }

    private static bool IsLatin1(string text) => text.AsSpan().IndexOfAnyExceptInRange('\0', '\u00FF') < 0;

    /// <summary>Scores one width class, two registers of <c>Vector&lt;T&gt;.Count</c> queries per pass over the choices.</summary>
    /// <remarks>
    /// Two, because each step of the recurrence waits on the one before: a lone register leaves the
    /// core idle between steps, and a second independent one fills that wait.
    /// </remarks>
    private static void Pack<T>(
        List<int> rows, IReadOnlyList<string?> queries, IReadOnlyList<string?> choices, double[] scores)
        where T : unmanaged, IBinaryInteger<T>
    {
        if (rows.Count == 0)
        {
            return;
        }

        int width = 2 * Vector<T>.Count;
        var table = new T[Entries * width];
        var masks = new T[width];
        for (int first = 0; first < rows.Count; first += width)
        {
            int count = Math.Min(width, rows.Count - first);
            Array.Clear(table);
            for (int lane = 0; lane < count; lane++)
            {
                masks[lane] = Fill(queries[rows[first + lane]]!, table, width, lane);
            }

            ScoreBatch(rows.GetRange(first, count), queries, choices, table, masks, scores);
        }
    }

    /// <summary>Writes one query's bits into its lane of the table and returns the bits it owns.</summary>
    /// <remarks>The two registers sit side by side per unit, so lane <c>Count + k</c> is the second one's <c>k</c>.</remarks>
    private static T Fill<T>(string query, T[] table, int width, int lane)
        where T : unmanaged, IBinaryInteger<T>
    {
        for (int i = 0; i < query.Length; i++)
        {
            table[(query[i] * width) + lane] |= T.One << i;
        }

        // The carries a recurrence leaves above bit m are the lane's own debris, never counted.
        return query.Length == Unsafe.SizeOf<T>() * 8 ? T.AllBitsSet : (T.One << query.Length) - T.One;
    }

    /// <summary>Scans every choice once against one packed batch and writes each lane's LCS into its cell.</summary>
    private static void ScoreBatch<T>(
        List<int> batch,
        IReadOnlyList<string?> queries,
        IReadOnlyList<string?> choices,
        T[] table,
        T[] masks,
        double[] scores)
        where T : unmanaged, IBinaryInteger<T>
    {
        ReadOnlySpan<Vector<T>> peq = MemoryMarshal.Cast<T, Vector<T>>(table.AsSpan());
        int columns = choices.Count;
        int count = batch.Count;
        Span<int> starts = stackalloc int[count];
        Span<int> lengths = stackalloc int[count];
        for (int lane = 0; lane < count; lane++)
        {
            starts[lane] = batch[lane] * columns;
            lengths[lane] = queries[batch[lane]]!.Length;
        }

        // The registers are read back through memory once per choice, not once per lane.
        Span<T> lanes = stackalloc T[2 * Vector<T>.Count];
        for (int column = 0; column < columns; column++)
        {
            string? choice = choices[column];
            if (choice is null)
            {
                continue;
            }

            (Vector<T> low, Vector<T> high) = Scan(peq, choice);
            low.CopyTo(lanes);
            high.CopyTo(lanes.Slice(Vector<T>.Count));
            for (int lane = 0; lane < count; lane++)
            {
                // The LCS alone, held in the cell until Finish turns each row into ratios.
                int m = lengths[lane];
                scores[starts[lane] + column] = m - int.CreateTruncating(T.PopCount(lanes[lane] & masks[lane]));
            }
        }
    }

    /// <summary>Turns a packed row's LCS counts into ratios, a register of columns at a time.</summary>
    /// <remarks>
    /// <c>100 * (1 - (m + n - 2 lcs) / (m + n))</c> lane by lane is the expression
    /// <see cref="Ratio"/> evaluates, and IEEE division rounds the same in a register as alone, so
    /// the cells are those bits; contiguous, where the scan writes one row per lane. A null
    /// choice's length is NaN, which fails the cutoff comparison and reads 0.
    /// </remarks>
    private static void Finish(Span<double> row, int m, ReadOnlySpan<double> lengths, double scoreCutoff)
    {
        var pattern = new Vector<double>(m);
        var two = new Vector<double>(2.0);
        var hundred = new Vector<double>(100.0);
        var cutoff = new Vector<double>(scoreCutoff);
        int width = Vector<double>.Count;
        int column = 0;
        for (; column + width <= row.Length; column += width)
        {
            Vector<double> total = pattern + new Vector<double>(lengths.Slice(column, width));
            Vector<double> lcs = new(row.Slice(column, width));
            Vector<double> score = hundred * (Vector<double>.One - ((total - (two * lcs)) / total));
            Vector.ConditionalSelect(Vector.GreaterThanOrEqual(score, cutoff), score, Vector<double>.Zero)
                .CopyTo(row.Slice(column, width));
        }

        for (; column < row.Length; column++)
        {
            double score = double.IsNaN(lengths[column]) ? double.NaN : Ratio(m, (int)lengths[column], (int)row[column]);
            row[column] = Cut(score, scoreCutoff);
        }
    }

    /// <summary>The LCS recurrence <c>V = (V + (V &amp; P)) | (V - (V &amp; P))</c>, one lane per query, two registers.</summary>
    private static (Vector<T> Low, Vector<T> High) Scan<T>(ReadOnlySpan<Vector<T>> peq, string choice)
        where T : unmanaged, IBinaryInteger<T>
    {
        // Indexed through a reference: the unit is tested against the table's width already, and
        // the span's own check on every step was a visible share of a short choice.
        ref Vector<T> first = ref MemoryMarshal.GetReference(peq);
        Vector<T> low = Vector<T>.AllBitsSet;
        Vector<T> high = Vector<T>.AllBitsSet;
        for (int i = 0; i < choice.Length; i++)
        {
            // A unit above Latin-1 matches no packed query: no bit moves and V stands.
            char c = choice[i];
            if (c < Entries)
            {
                Vector<T> u = low & Unsafe.Add(ref first, 2 * c);
                Vector<T> w = high & Unsafe.Add(ref first, (2 * c) + 1);
                low = (low + u) | (low - u);
                high = (high + w) | (high - w);
            }
        }

        return (low, high);
    }
#endif
}
