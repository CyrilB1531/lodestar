using System.Reflection;
using Lodestar.Text.Distances;

namespace Lodestar.Fuzzy;

/// <summary>
/// Finds the best matches for a query within a collection of choices, reproducing
/// <c>rapidfuzz.process</c>.
/// </summary>
/// <remarks>
/// The default scorer is <see cref="Fuzz.WRatio(string, string)"/> (like rapidfuzz). Results are
/// sorted by score descending, ties broken by original index, filtered by a score
/// cutoff and capped at a limit.
/// </remarks>
public static class Process
{
    /// <summary>Held once, so <see cref="Fuzz.Ratio(string, string)"/> can be told from a scorer a caller passed: <see cref="Cdist"/>'s default, and a query an extraction holds from three choices.</summary>
    private static readonly Func<string, string, double> IndelRatio = Fuzz.Ratio;

    /// <summary>Held once, so the extraction default can be told from a scorer a caller passed.</summary>
    private static readonly Func<string, string, double> WeightedRatio = Fuzz.WRatio;

    private static readonly MethodInfo IndelRatioMethod = IndelRatio.Method;

    private static readonly MethodInfo WeightedRatioMethod = WeightedRatio.Method;

    /// <summary>Whether <paramref name="scorer"/> calls <paramref name="known"/>'s one static method, as <see cref="Delegate.Equals(object)"/> would say.</summary>
    /// <remarks>
    /// <see cref="Delegate.Equals(object)"/> between two static method groups compares their methods
    /// by reflection, about 40 ns a call on .NET 10, more than scoring one short pair (#1904).
    /// </remarks>
    private static bool Is(Func<string, string, double> scorer, Func<string, string, double> known, MethodInfo method)
    {
        if (ReferenceEquals(scorer, known))
        {
            return true;
        }

#if NET
        return scorer.Target is null && scorer.HasSingleTarget && scorer.Method == method;
#else
        _ = method;
        return known.Equals(scorer);
#endif
    }

    /// <summary>The fewest choices a held <see cref="IndelPattern"/> pays for itself over, as measured.</summary>
    internal const int HoldFrom = 3;

    /// <summary>
    /// The scorer against one query. The two this package can hold a query for take it once: the
    /// equality table of a query up to 128 Latin-1 units for <see cref="Fuzz.Ratio(string, string)"/>,
    /// the sorted tokens for <see cref="Fuzz.WRatio(string, string)"/> — what Raffinert.FuzzySharp
    /// 7's cached scorers hold; with it ExtractOne over 10,000 choices runs 2.1× to 3.0× ahead of
    /// theirs, per the package's performance page (#1904). For any other delegate, and for
    /// <c>Ratio</c> over a collection of fewer than <see cref="HoldFrom"/>, it returns no scorer.
    /// </summary>
    /// <returns>
    /// The held scorer, which returns <see cref="double.NegativeInfinity"/> for a pair its bar shows
    /// cannot matter, or null where none is held; and the pattern to dispose once the choices are scored, if one was built.
    /// </returns>
    private static (Func<string, ScoreBar, double>? Score, IDisposable? Held) Against(
        string query, Func<string, string, double> scorer, IEnumerable<string?> choices)
    {
        // Under three choices the table costs more than it saves: 72 ns against 49 for one (#1904).
        if (Is(scorer, IndelRatio, IndelRatioMethod) && !(choices is IReadOnlyCollection<string?> { Count: < HoldFrom }))
        {
            IndelPattern pattern = IndelPattern.For(query);
            return ((choice, bar) => bar.Excludes(Fuzz.LengthCeiling(query.Length, choice.Length))
                ? double.NegativeInfinity
                : 100.0 * pattern.NormalizedSimilarity(choice.AsSpan()), pattern);
        }

        if (Is(scorer, WeightedRatio, WeightedRatioMethod))
        {
            return (Fuzz.WRatioAgainst(query), null);
        }

        return (null, null);
    }

    /// <summary>
    /// Returns the best matches for <paramref name="query"/> among <paramref name="choices"/>.
    /// </summary>
    /// <param name="query">The query string; a null one matches nothing, as rapidfuzz's <c>None</c> does.</param>
    /// <param name="choices">The candidate strings; a null one is skipped, its index kept, as rapidfuzz skips <c>None</c>.</param>
    /// <param name="scorer">Similarity scorer (default <see cref="Fuzz.WRatio(string, string)"/>), returning a value in [0, 100].</param>
    /// <param name="limit">Maximum number of results (default 5); <c>null</c> returns all above the cutoff.</param>
    /// <param name="scoreCutoff">Minimum score to keep (inclusive). Default 0.</param>
    /// <exception cref="ArgumentNullException"><paramref name="choices"/> is null and <paramref name="query"/> is not.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> is negative while neither <paramref name="query"/> nor <paramref name="choices"/> is null.</exception>
    public static IReadOnlyList<ExtractResult> Extract(
        string? query,
        IEnumerable<string?> choices,
        Func<string, string, double>? scorer = null,
        int? limit = 5,
        double scoreCutoff = 0.0)
    {
        // process.extract(None, …) answers [] before it reads the choices or the limit (#1233).
        if (query is null)
        {
            return new List<ExtractResult>();
        }

        Guard.NotNull(choices);

        if (limit is < 0)
        {
            // rapidfuzz's compiled extract fails on a negative limit too, with no parameter named.
            throw new ArgumentOutOfRangeException(nameof(limit), limit, "The limit cannot be negative.");
        }
        scorer ??= WeightedRatio;

        // A bounded limit keeps only a heap of that many hits: the final order is total, so the
        // kept set and its sorted order are the ones a full sort and truncation gave.
        if (limit is { } bound)
        {
            return TopHits(query, choices, scorer, bound, scoreCutoff);
        }

        var hits = new List<ExtractResult>();
        (Func<string, ScoreBar, double>? score, IDisposable? held) = Against(query, scorer, choices);
        var bar = new ScoreBar(scoreCutoff, double.NaN);
        using (held)
        {
            int index = 0;
            foreach (string? choice in choices)
            {
                int at = index++;
                if (choice is null)
                {
                    continue;
                }

                double value = score is null ? scorer(query, choice) : score(choice, bar);
                if (value >= scoreCutoff)
                {
                    hits.Add(new ExtractResult(choice, value, at));
                }
            }
        }

        hits.Sort(Compare);
        return hits;
    }

    /// <summary>Stable order: score descending, ties by original index.</summary>
    private static int Compare(ExtractResult x, ExtractResult y)
    {
        int c = y.Score.CompareTo(x.Score);
        return c != 0 ? c : x.Index.CompareTo(y.Index);
    }

    private static List<ExtractResult> TopHits(
        string query,
        IEnumerable<string?> choices,
        Func<string, string, double> scorer,
        int limit,
        double scoreCutoff)
    {
        // A heap ordered by Compare with the worst kept hit at its root, the one a better hit evicts.
        var heap = new List<ExtractResult>(Math.Min(limit, 64));
        (Func<string, ScoreBar, double>? scoreOf, IDisposable? held) = Against(query, scorer, choices);
        using var release = held;
        int index = 0;
        foreach (string? choice in choices)
        {
            int at = index++;
            if (choice is null)
            {
                continue;
            }

            // Once the heap is full a hit must beat its root, and a pair that cannot is not finished.
            var bar = new ScoreBar(scoreCutoff, heap.Count == limit && limit > 0 ? heap[0].Score : double.NaN);
            double score = scoreOf is null ? scorer(query, choice) : scoreOf(choice, bar);
            if (score >= scoreCutoff && limit > 0)
            {
                var hit = new ExtractResult(choice, score, at);
                if (heap.Count < limit)
                {
                    heap.Add(hit);
                    SiftUp(heap, heap.Count - 1);
                }

                // Every kept hit has a lower index, so only a strictly higher score ranks above the root.
                else if (score.CompareTo(heap[0].Score) > 0)
                {
                    heap[0] = hit;
                    SiftDown(heap, 0);
                }
            }
        }

        heap.Sort(Compare);
        return heap;
    }

    private static void SiftUp(List<ExtractResult> heap, int child)
    {
        ExtractResult item = heap[child];
        while (child > 0)
        {
            int parent = (child - 1) >> 1;
            if (Compare(heap[parent], item) >= 0)
            {
                break;
            }
            heap[child] = heap[parent];
            child = parent;
        }
        heap[child] = item;
    }

    private static void SiftDown(List<ExtractResult> heap, int parent)
    {
        ExtractResult item = heap[parent];
        int count = heap.Count;
        while (true)
        {
            int child = (2 * parent) + 1;
            if (child >= count)
            {
                break;
            }
            if (child + 1 < count && Compare(heap[child + 1], heap[child]) > 0)
            {
                child++;
            }
            if (Compare(heap[child], item) <= 0)
            {
                break;
            }
            heap[parent] = heap[child];
            parent = child;
        }
        heap[parent] = item;
    }

    /// <summary>Scores every query against every choice, reproducing <c>rapidfuzz.process.cdist</c>.</summary>
    /// <param name="queries">The queries, one per row of the result; a null one, never handed to the scorer, scores <c>0</c> in every column, as rapidfuzz's <c>WRatio</c> scores <c>None</c> where its default <c>ratio</c> reads uninitialised memory.</param>
    /// <param name="choices">The choices, one per column; a null one, never handed to the scorer, scores <c>0</c> in every row, as rapidfuzz's own scorers score <c>None</c>.</param>
    /// <param name="scorer">
    /// Similarity scorer in <c>[0, 100]</c>. <see langword="null"/> takes
    /// <see cref="Fuzz.Ratio(string, string)"/> — <c>cdist</c>'s default, <strong>not</strong>
    /// <see cref="Extract"/>'s <see cref="Fuzz.WRatio(string, string)"/>.
    /// </param>
    /// <param name="scoreCutoff">Minimum score to report; a cell below it reads <c>0</c> rather than being dropped.</param>
    /// <returns>A <see cref="ScoreMatrix"/> of <c>queries.Count</c> rows by <c>choices.Count</c> columns.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="queries"/> or <paramref name="choices"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The matrix would hold more scores than one array holds.</exception>
    /// <remarks>
    /// The cutoff zeroes where <see cref="Extract"/>'s filters; empty inputs give an empty matrix. The
    /// default scorer skips a pair its lengths put under it unless the query is packed into a SIMD
    /// lane, WRatio one its lengths, plain or partial ratio do; every cell reads the pairwise score.
    /// </remarks>
    public static ScoreMatrix Cdist(
        IReadOnlyList<string?> queries,
        IReadOnlyList<string?> choices,
        Func<string, string, double>? scorer = null,
        double scoreCutoff = 0.0)
    {
        Guard.NotNull(queries);
        Guard.NotNull(choices);
        scorer ??= IndelRatio;

        int rows = queries.Count;
        int columns = choices.Count;
        long cells = (long)rows * columns;
        // The runtime's largest array, not int.MaxValue, which let a count between the two fail to allocate; past
        // int.MaxValue the refusal reads as it did (#1614).
        if (cells > TableLength.MaxLength)
        {
            throw TooManyScores(rows, columns, cells, nameof(queries));
        }

        var scores = new double[cells];

        // The default scorer holds each query's table across the choices, where a delegate
        // cannot: the same scores, bit for bit, at a fraction of the pairwise cost (#1904).
        if (Is(scorer, IndelRatio, IndelRatioMethod))
        {
            RatioMatrix.Fill(queries, choices, scoreCutoff, scores);
            return new ScoreMatrix(rows, columns, scores);
        }

        // WRatio holds each query's tokens and stops a pair its ceiling keeps under the cutoff, which
        // reads negative infinity and so the 0.0 a score under it is written as.
        var bar = new ScoreBar(scoreCutoff, double.NaN);
        for (int row = 0; row < rows; row++)
        {
            string? query = queries[row];
            if (query is not null)
            {
                FillRow(query, choices, scorer, bar, scores.AsSpan(row * columns, columns));
            }
        }

        return new ScoreMatrix(rows, columns, scores);
    }

    /// <summary>One row of <see cref="Cdist"/> under a scorer <see cref="RatioMatrix"/> does not take.</summary>
    private static void FillRow(string query, IReadOnlyList<string?> choices, Func<string, string, double> scorer, ScoreBar bar, Span<double> row)
    {
        (Func<string, ScoreBar, double>? score, IDisposable? held) = Against(query, scorer, choices);
        using (held)
        {
            for (int column = 0; column < row.Length; column++)
            {
                string? choice = choices[column];
                if (choice is null)
                {
                    continue;
                }

                double value = score is null ? scorer(query, choice) : score(choice, bar);
                row[column] = value >= bar.Cutoff ? value : 0.0;
            }
        }
    }

    private static ArgumentOutOfRangeException TooManyScores(int rows, int columns, long cells, string paramName)
    {
        string reach = cells > int.MaxValue ? "past int.MaxValue" : "more than one array holds";
        return new ArgumentOutOfRangeException(
            paramName, cells, $"Scoring {rows} queries against {columns} choices needs {cells} scores, {reach}.");
    }

    /// <summary>Returns the single best match, or <c>null</c> if none clears the cutoff or the query is null.</summary>
    /// <param name="query">The query string; a null one matches nothing, as rapidfuzz's <c>None</c> does.</param>
    /// <param name="choices">The candidate strings; a null one is skipped, its index kept, as rapidfuzz skips <c>None</c>.</param>
    /// <param name="scorer">Similarity scorer (default <see cref="Fuzz.WRatio(string, string)"/>), returning a value in [0, 100].</param>
    /// <param name="scoreCutoff">Minimum score to keep (inclusive). Default 0.</param>
    /// <returns>The best match, or <c>null</c> when none clears <paramref name="scoreCutoff"/> or <paramref name="query"/> is null.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="choices"/> is null and <paramref name="query"/> is not.</exception>
    public static ExtractResult? ExtractOne(
        string? query,
        IEnumerable<string?> choices,
        Func<string, string, double>? scorer = null,
        double scoreCutoff = 0.0)
    {
        // process.extractOne(None, …) answers None before it reads the choices (#1233).
        if (query is null)
        {
            return null;
        }

        Guard.NotNull(choices);

        scorer ??= WeightedRatio;
        (Func<string, ScoreBar, double>? scoreOf, IDisposable? held) = Against(query, scorer, choices);
        using var release = held;

        // Strictly higher only, so the first of equal scores stays: the head of the sorted list.
        ExtractResult? best = null;
        int index = 0;
        foreach (string? choice in choices)
        {
            int at = index++;
            if (choice is null)
            {
                continue;
            }

            double score = scoreOf is null ? scorer(query, choice) : scoreOf(choice, new ScoreBar(scoreCutoff, best?.Score ?? double.NaN));
            if (score >= scoreCutoff && (best is not { } kept || score.CompareTo(kept.Score) > 0))
            {
                best = new ExtractResult(choice, score, at);
            }
        }
        return best;
    }
}
