using Lodestar.Text;
using Lodestar.Text.Distances;

namespace Lodestar.Fuzzy;

/// <summary>
/// Applied fuzzy-matching ratios, reproducing <c>rapidfuzz.fuzz</c>.
/// </summary>
/// <remarks>
/// Scores are in <c>[0, 100]</c>, case-sensitive with punctuation kept, as in rapidfuzz. <see cref="Ratio(string, string)"/>
/// is the Indel similarity ×100, <em>not</em> Levenshtein. By default each scorer compares UTF-16 units and splits
/// on <see cref="char.IsWhiteSpace(char)"/>; its <see cref="TextElement.CodePoint"/> overload compares code points,
/// splits on rapidfuzz's whitespace and sorts tokens by code point, as rapidfuzz does (decision 0001, #892). A null string
/// scores 0, as rapidfuzz scores <c>None</c> (#1611). Thread-safe.
/// </remarks>
public static class Fuzz
{
    private const string UndeclaredUnit = "The unit must be Utf16Unit or CodePoint.";

    /// <summary>Indel similarity ×100 — the base ratio.</summary>
    public static double Ratio(string? a, string? b)
    {
        if (a is null || b is null)
        {
            return 0.0;
        }

        return 100.0 * Indel.NormalizedSimilarity(a, b);
    }

    /// <summary><see cref="Ratio(string, string)"/>, over the unit <paramref name="element"/> names.</summary>
    /// <param name="a">The first string.</param>
    /// <param name="b">The second string.</param>
    /// <param name="element"><see cref="TextElement.CodePoint"/> for rapidfuzz's score on any string, the BMP or past it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="element"/> is not a declared value.</exception>
    public static double Ratio(string? a, string? b, TextElement element)
    {
        if (element == TextElement.Utf16Unit)
        {
            return Ratio(a, b);
        }

        if (a is null || b is null)
        {
            return NullScore(element);
        }

        CodePointPair? pair = CodePointPair.Of(a, b, element, tokens: false);
        return pair is null ? RatioOverCodePoints(a, b) : Ratio(pair.Value.A, pair.Value.B);
    }

    /// <summary>Best <see cref="Ratio(string, string)"/> between the shorter string and any substring of the longer.</summary>
    public static double PartialRatio(string? a, string? b)
    {
        if (a is null || b is null)
        {
            return 0.0;
        }

        if (a.Length == 0 && b.Length == 0)
        {
            return 100.0;
        }
        if (a.Length == 0 || b.Length == 0)
        {
            return 0.0;
        }

        // Slide the shorter string over the longer. When lengths are equal, neither
        // is strictly shorter, so try both orientations (matches rapidfuzz).
        if (a.Length < b.Length)
        {
            return SlideMax(a, b);
        }
        if (b.Length < a.Length)
        {
            return SlideMax(b, a);
        }

        // Nothing beats a whole window matched, so the second orientation is not scanned after one.
        double first = SlideMax(a, b);
        return first >= 100.0 ? first : Math.Max(first, SlideMax(b, a));
    }

    /// <summary><see cref="PartialRatio(string, string)"/>, over the unit <paramref name="element"/> names.</summary>
    /// <param name="a">The first string.</param>
    /// <param name="b">The second string.</param>
    /// <param name="element"><see cref="TextElement.CodePoint"/> for rapidfuzz's score on any string, the BMP or past it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="element"/> is not a declared value.</exception>
    /// <exception cref="ArgumentException">The two strings hold more distinct code points than a <see cref="char"/> can rank, which only <see cref="Ratio(string, string, TextElement)"/> answers.</exception>
    public static double PartialRatio(string? a, string? b, TextElement element)
    {
        if (element == TextElement.Utf16Unit)
        {
            return PartialRatio(a, b);
        }

        if (a is null || b is null)
        {
            return NullScore(element);
        }

        CodePointPair pair = Required(CodePointPair.Of(a, b, element, tokens: false));
        return PartialRatio(pair.A, pair.B);
    }

    /// <summary>
    /// Slides <paramref name="pattern"/> across <paramref name="text"/> and returns the
    /// best ratio over the aligned windows (full length in the interior, truncated at edges).
    /// </summary>
    private static double SlideMax(string pattern, string text)
    {
        int m = pattern.Length;
        int n = text.Length;
        if (m == 0 || n == 0)
        {
            return 0.0;
        }
        if (m <= ShortNeedleWindows.MaxNeedle)
        {
            return ShortNeedleWindows.SlideMax(pattern, text);
        }

        return LongNeedleWindows.SlideMax(pattern, text);
    }

    /// <summary><see cref="Ratio(string, string)"/> after splitting, sorting and rejoining the tokens of each string.</summary>
    public static double TokenSortRatio(string? a, string? b)
    {
        if (a is null || b is null)
        {
            return 0.0;
        }

        Span<TokenList.Token> bufferA = stackalloc TokenList.Token[TokenList.StackTokens];
        Span<TokenList.Token> bufferB = stackalloc TokenList.Token[TokenList.StackTokens];
        return JoinedRatio(TokenList.Of(a, bufferA), TokenList.Of(b, bufferB));
    }

    /// <summary><see cref="TokenSortRatio(string, string)"/>, over the unit <paramref name="element"/> names.</summary>
    /// <param name="a">The first string.</param>
    /// <param name="b">The second string.</param>
    /// <param name="element"><see cref="TextElement.CodePoint"/> for rapidfuzz's score on any string, the BMP or past it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="element"/> is not a declared value.</exception>
    /// <exception cref="ArgumentException">The two strings hold more distinct code points than a <see cref="char"/> can rank, which only <see cref="Ratio(string, string, TextElement)"/> answers.</exception>
    public static double TokenSortRatio(string? a, string? b, TextElement element)
    {
        if (element == TextElement.Utf16Unit)
        {
            return TokenSortRatio(a, b);
        }

        if (a is null || b is null)
        {
            return NullScore(element);
        }

        CodePointPair pair = Required(CodePointPair.Of(a, b, element, tokens: true));
        return JoinedRatio(TokenList.From(pair.TokensA), TokenList.From(pair.TokensB));
    }

    /// <summary>Token-set ratio: compares the shared tokens against each string's full sorted token set.</summary>
    public static double TokenSetRatio(string? a, string? b)
    {
        if (a is null || b is null)
        {
            return 0.0;
        }

        return TokenSet(a, b, partial: false);
    }

    /// <summary><see cref="TokenSetRatio(string, string)"/>, over the unit <paramref name="element"/> names.</summary>
    /// <param name="a">The first string.</param>
    /// <param name="b">The second string.</param>
    /// <param name="element"><see cref="TextElement.CodePoint"/> for rapidfuzz's score on any string, the BMP or past it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="element"/> is not a declared value.</exception>
    /// <exception cref="ArgumentException">The two strings hold more distinct code points than a <see cref="char"/> can rank, which only <see cref="Ratio(string, string, TextElement)"/> answers.</exception>
    public static double TokenSetRatio(string? a, string? b, TextElement element)
    {
        if (element == TextElement.Utf16Unit)
        {
            return TokenSetRatio(a, b);
        }

        if (a is null || b is null)
        {
            return NullScore(element);
        }

        CodePointPair pair = Required(CodePointPair.Of(a, b, element, tokens: true));
        return TokenSet(TokenList.From(pair.TokensA), TokenList.From(pair.TokensB), partial: false);
    }

    /// <summary><see cref="PartialRatio(string, string)"/> on sorted-token strings.</summary>
    public static double PartialTokenSortRatio(string? a, string? b)
    {
        if (a is null || b is null)
        {
            return 0.0;
        }

        Span<TokenList.Token> bufferA = stackalloc TokenList.Token[TokenList.StackTokens];
        Span<TokenList.Token> bufferB = stackalloc TokenList.Token[TokenList.StackTokens];
        return PartialRatio(TokenList.Of(a, bufferA).Joined(), TokenList.Of(b, bufferB).Joined());
    }

    /// <summary><see cref="PartialTokenSortRatio(string, string)"/>, over the unit <paramref name="element"/> names.</summary>
    /// <param name="a">The first string.</param>
    /// <param name="b">The second string.</param>
    /// <param name="element"><see cref="TextElement.CodePoint"/> for rapidfuzz's score on any string, the BMP or past it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="element"/> is not a declared value.</exception>
    /// <exception cref="ArgumentException">The two strings hold more distinct code points than a <see cref="char"/> can rank, which only <see cref="Ratio(string, string, TextElement)"/> answers.</exception>
    public static double PartialTokenSortRatio(string? a, string? b, TextElement element)
    {
        if (element == TextElement.Utf16Unit)
        {
            return PartialTokenSortRatio(a, b);
        }

        if (a is null || b is null)
        {
            return NullScore(element);
        }

        CodePointPair pair = Required(CodePointPair.Of(a, b, element, tokens: true));
        return PartialRatio(string.Join(" ", pair.TokensA), string.Join(" ", pair.TokensB));
    }

    /// <summary>Token-set ratio using <see cref="PartialRatio(string, string)"/> for the comparisons.</summary>
    public static double PartialTokenSetRatio(string? a, string? b)
    {
        if (a is null || b is null)
        {
            return 0.0;
        }

        return TokenSet(a, b, partial: true);
    }

    /// <summary><see cref="PartialTokenSetRatio(string, string)"/>, over the unit <paramref name="element"/> names.</summary>
    /// <param name="a">The first string.</param>
    /// <param name="b">The second string.</param>
    /// <param name="element"><see cref="TextElement.CodePoint"/> for rapidfuzz's score on any string, the BMP or past it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="element"/> is not a declared value.</exception>
    /// <exception cref="ArgumentException">The two strings hold more distinct code points than a <see cref="char"/> can rank, which only <see cref="Ratio(string, string, TextElement)"/> answers.</exception>
    public static double PartialTokenSetRatio(string? a, string? b, TextElement element)
    {
        if (element == TextElement.Utf16Unit)
        {
            return PartialTokenSetRatio(a, b);
        }

        if (a is null || b is null)
        {
            return NullScore(element);
        }

        CodePointPair pair = Required(CodePointPair.Of(a, b, element, tokens: true));
        return TokenSet(TokenList.From(pair.TokensA), TokenList.From(pair.TokensB), partial: true);
    }

    /// <summary>
    /// Weighted ratio: combines the base, partial and token ratios with rapidfuzz's
    /// length-dependent weighting and returns the maximum.
    /// </summary>
    public static double WRatio(string? a, string? b)
    {
        if (a is null || b is null)
        {
            return 0.0;
        }

        // Before the tokenization, which #970 moved behind it: an empty operand scores zero whatever
        // the other holds, and Process.Extract pays this per empty choice (#987).
        if (a.Length == 0 || b.Length == 0)
        {
            return 0.0;
        }

        Span<TokenList.Token> bufferA = stackalloc TokenList.Token[TokenList.StackTokens];
        Span<TokenList.Token> bufferB = stackalloc TokenList.Token[TokenList.StackTokens];
        return WRatio(a, b, Ratio(a, b), TokenList.Of(a, bufferA), TokenList.Of(b, bufferB), ScoreBar.None);
    }

    /// <summary><see cref="WRatio(string, string)"/>, over the unit <paramref name="element"/> names.</summary>
    /// <param name="a">The first string.</param>
    /// <param name="b">The second string.</param>
    /// <param name="element"><see cref="TextElement.CodePoint"/> for rapidfuzz's score on any string, the BMP or past it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="element"/> is not a declared value.</exception>
    /// <exception cref="ArgumentException">The two strings hold more distinct code points than a <see cref="char"/> can rank, which only <see cref="Ratio(string, string, TextElement)"/> answers.</exception>
    public static double WRatio(string? a, string? b, TextElement element)
    {
        if (element == TextElement.Utf16Unit)
        {
            return WRatio(a, b);
        }

        if (a is null || b is null)
        {
            return NullScore(element);
        }

        // The UTF-16 overload's fast path, taken before the alphabet and both tokenizations (#1057). An
        // undeclared unit skips it, so the pair below still refuses that unit as it did.
        if (element == TextElement.CodePoint && (a.Length == 0 || b.Length == 0))
        {
            return 0.0;
        }

        CodePointPair pair = Required(CodePointPair.Of(a, b, element, tokens: true));
        return WRatio(pair.A, pair.B, Ratio(pair.A, pair.B), TokenList.From(pair.TokensA), TokenList.From(pair.TokensB), ScoreBar.None);
    }

    /// <summary>
    /// <see cref="WRatio(string, string)"/> against one query, its tokens split and sorted once for
    /// every choice rather than once per pair, and a choice stopped where its ceiling is under the
    /// bar — what Raffinert.FuzzySharp 7's cached scorer and rapidfuzz's cutoff do (#1904). One
    /// call at a time: past 32 query tokens every call reuses one buffer.
    /// </summary>
    /// <remarks>
    /// The list is copied per choice, since <see cref="TokenList.Distinct"/> compacts it in place: onto
    /// the stack up to 32 tokens, past that into one array the scorer holds, used one call at a time.
    /// </remarks>
    internal static Func<string, ScoreBar, double> WRatioAgainst(string query)
    {
        if (query.Length == 0)
        {
            return static (_, _) => 0.0;
        }

        Span<TokenList.Token> buffer = stackalloc TokenList.Token[TokenList.StackTokens];
        TokenList.Token[] held = TokenList.Of(query, buffer).ToArray();
        TokenList.Token[]? wide = held.Length > TokenList.StackTokens ? new TokenList.Token[held.Length] : null;
        return (choice, bar) =>
        {
            if (choice.Length == 0)
            {
                return 0.0;
            }

            // The lengths alone bound every term; checked before the choice is even split.
            if (bar.Excludes(Math.Max(LengthCeiling(query.Length, choice.Length), Rest(query.Length, choice.Length))))
            {
                return double.NegativeInfinity;
            }

            // The plain ratio first: where it settles the pair, neither side is split.
            double ratio = Ratio(query, choice);
            if (bar.Excludes(Math.Max(ratio, Rest(query.Length, choice.Length))))
            {
                return double.NegativeInfinity;
            }

            Span<TokenList.Token> bufferA = wide is null ? stackalloc TokenList.Token[TokenList.StackTokens] : wide;
            Span<TokenList.Token> bufferB = stackalloc TokenList.Token[TokenList.StackTokens];
            return WRatio(query, choice, ratio, TokenList.Over(query, held, bufferA), TokenList.Of(choice, bufferB), bar);
        };
    }

    /// <summary>The most <see cref="Ratio(string, string)"/> can score over two lengths, by its own expression.</summary>
    /// <remarks>An Indel edit moves one unit, so the distance is at least the difference in lengths (#1134).</remarks>
    internal static double LengthCeiling(int a, int b)
    {
        int total = a + b;
        return total == 0 ? 100.0 : 100.0 * (1.0 - ((double)Math.Abs(a - b) / total));
    }

    /// <summary>The most any of <see cref="WRatio(string, string)"/>'s terms but the plain ratio can score.</summary>
    /// <remarks>Each is a ratio of at most 100 times its scales, and rounding keeps a product monotone.</remarks>
    private static double Rest(int a, int b)
    {
        double lenRatio = (double)Math.Max(a, b) / Math.Min(a, b);
        if (lenRatio < 1.5)
        {
            return 100.0 * 0.95;
        }

        return 100.0 * (lenRatio > 8.0 ? 0.6 : 0.9);
    }

    /// <summary>The weighted ratio over two strings and their sorted tokens, which each mode supplies its own way.</summary>
    /// <param name="a">The first string.</param>
    /// <param name="b">The second string.</param>
    /// <param name="ratio">The plain <see cref="Ratio(string, string)"/> of the two, which a held query's caller has already taken.</param>
    /// <param name="tokensA">The first string's tokens, ordinally sorted; compacted in place.</param>
    /// <param name="tokensB">The second string's tokens, ordinally sorted; compacted in place.</param>
    /// <param name="bar">What the score must clear to matter; a term that cannot lift it past is not computed.</param>
    private static double WRatio(string a, string b, double ratio, TokenList tokensA, TokenList tokensB, ScoreBar bar)
    {
        if (a.Length == 0 || b.Length == 0)
        {
            return 0.0;
        }

        const double unbaseScale = 0.95;
        double lenRatio = (double)Math.Max(a.Length, b.Length) / Math.Min(a.Length, b.Length);

        // A held caller has already stopped a pair whose ratio and Rest are both under the bar.
        double best = ratio;
        // The sort and set ratios share one tokenization and one sort per side: the set ratio
        // only deduplicates what the sort ratio already ordered.
        if (lenRatio < 1.5)
        {
            // Distinct compacts in place, so a list with a repeated token is joined before it runs.
            double sorted = tokensA.HasRepeat() || tokensB.HasRepeat() ? JoinedRatio(tokensA, tokensB) : double.NaN;
            double set = TokenSet(tokensA, tokensB, partial: false);

            // A sort ratio cannot raise the maximum past a set ratio of 100, so with no repeated token
            // it is not computed (#1904); otherwise the joined tokens go on the stack up to 512 units.
            if (set >= 100.0)
            {
                return Math.Max(best, set * unbaseScale);
            }

            sorted = double.IsNaN(sorted) ? JoinedRatio(tokensA, tokensB) : sorted;
            return Math.Max(best, Math.Max(sorted, set) * unbaseScale);
        }

        double partialScale = lenRatio > 8.0 ? 0.6 : 0.9;
        best = Math.Max(best, PartialRatio(a, b) * partialScale);

        // The two token terms carry the 0.95 the plain partial ratio does not.
        if (bar.Excludes(Math.Max(best, 100.0 * unbaseScale * partialScale)))
        {
            return double.NegativeInfinity;
        }

        best = Math.Max(best, PartialRatio(tokensA.Joined(), tokensB.Joined()) * unbaseScale * partialScale);
        best = Math.Max(best, TokenSet(tokensA, tokensB, partial: true) * unbaseScale * partialScale);
        return best;
    }

    /// <summary><see cref="Ratio(string, string)"/> of the two token lists, each joined by one space.</summary>
    /// <remarks>Reads every token, so it runs before <see cref="TokenList.Distinct"/> wherever that would drop one.</remarks>
    private static double JoinedRatio(TokenList tokensA, TokenList tokensB)
    {
        int lengthA = tokensA.JoinedLength();
        int total = lengthA + tokensB.JoinedLength();
        Span<char> buffer = total <= 512 ? stackalloc char[total] : new char[total];
        tokensA.Join(buffer.Slice(0, lengthA));
        tokensB.Join(buffer.Slice(lengthA));
        return 100.0 * Indel.NormalizedSimilarity(buffer.Slice(0, lengthA), buffer.Slice(lengthA), TextElement.Utf16Unit);
    }

    /// <summary>A null string's score, 0 as rapidfuzz scores <c>None</c>, once the unit is declared (#1611).</summary>
    private static double NullScore(TextElement element) =>
        element == TextElement.CodePoint
            ? 0.0
            : throw new ArgumentOutOfRangeException(nameof(element), element, UndeclaredUnit);

    /// <summary>Two strings and their tokens rewritten one unit per code point, the tokens sorted by code point.</summary>
    private readonly struct CodePointPair
    {
        private CodePointPair(string a, string b, string[] tokensA, string[] tokensB)
        {
            A = a;
            B = b;
            TokensA = tokensA;
            TokensB = tokensB;
        }

        public string A { get; }

        public string B { get; }

        public string[] TokensA { get; }

        public string[] TokensB { get; }

        /// <param name="a">The first string.</param>
        /// <param name="b">The second string.</param>
        /// <param name="element">The unit, refused unless it is the code point.</param>
        /// <param name="tokens">Whether the caller reads <see cref="TokensA"/>, which only the token scorers do (#987).</param>
        public static CodePointPair? Of(string a, string b, TextElement element, bool tokens)
        {
            if (element != TextElement.CodePoint)
            {
                throw new ArgumentOutOfRangeException(nameof(element), element, UndeclaredUnit);
            }

            CodePointAlphabet? map = CodePointAlphabet.Over(a, b);
            if (map is null)
            {
                return null;
            }

            CodePointAlphabet alphabet = map.Value;
            return new CodePointPair(
                alphabet.Map(a),
                alphabet.Map(b),
                tokens ? Sorted(alphabet, a) : [],
                tokens ? Sorted(alphabet, b) : []);
        }

        /// <summary>Mapped before sorting: the map keeps code-point order, so an ordinal sort of its units is that order.</summary>
        private static string[] Sorted(CodePointAlphabet alphabet, string text)
        {
            string[] tokens = CodePointAlphabet.Tokenize(text);
            for (int i = 0; i < tokens.Length; i++)
            {
                tokens[i] = alphabet.Map(tokens[i]);
            }

            Array.Sort(tokens, StringComparer.Ordinal);
            return tokens;
        }
    }

    /// <summary>The Indel similarity over code points, which no <see cref="char"/> map bounds (#982).</summary>
    /// <remarks>
    /// <see cref="Ratio(string, string)"/>'s own expression, over the decoded code points: the kernel
    /// <see cref="Indel.Distance{T}(ReadOnlySpan{T}, ReadOnlySpan{T})"/> takes any equatable element.
    /// </remarks>
    private static double RatioOverCodePoints(string a, string b)
    {
        int[] first = CodePointAlphabet.Decode(a);
        int[] second = CodePointAlphabet.Decode(b);
        int total = first.Length + second.Length;
        return total == 0 ? 100.0 : 100.0 * (1.0 - ((double)Indel.Distance<int>(first, second) / total));
    }

    /// <summary>The pair, or the refusal the scorers that need the map owe the caller.</summary>
    private static CodePointPair Required(CodePointPair? pair) =>
        pair ?? throw new ArgumentException(
            "The two strings hold more distinct code points than the 63,455 non-surrogate UTF-16 units this "
            + "scorer ranks them on. Ratio answers such a pair; the others need a wider kernel (#982).");

    private static double TokenSet(string a, string b, bool partial)
    {
        Span<TokenList.Token> bufferA = stackalloc TokenList.Token[TokenList.StackTokens];
        Span<TokenList.Token> bufferB = stackalloc TokenList.Token[TokenList.StackTokens];
        return TokenSet(TokenList.Of(a, bufferA), TokenList.Of(b, bufferB), partial);
    }

    /// <remarks>
    /// Sorted, deduplicated token ranges rather than five <c>SortedSet&lt;string&gt;</c>: the sets hold
    /// a handful of tokens each, and a red-black node apiece was most of what #494 measured.
    /// </remarks>
    private static double TokenSet(TokenList tokensA, TokenList tokensB, bool partial)
    {
        TokenList setA = tokensA.Distinct();
        TokenList setB = tokensB.Distinct();

        // rapidfuzz scores 0 when either side has no words; the prefix reading below would give 100.
        if (setA.Count == 0 || setB.Count == 0)
        {
            return 0.0;
        }

        var shape = default(SetShape);
        Measure(setA, setB, ref shape);

        // 100 needs no strings (#1904): partially, the intersection opens each combined string;
        // in full, a set holding the other has the intersection for its combined string.
        if (shape.SharedCount > 0 && (partial || shape.OnlyACount == 0 || shape.OnlyBCount == 0))
        {
            return 100.0;
        }

        int lengthA = shape.CombinedLength(shape.OnlyAChars, shape.OnlyACount);
        int lengthB = shape.CombinedLength(shape.OnlyBChars, shape.OnlyBCount);

        // Both combined strings are written side by side into one buffer of spaces, so the
        // tokens are copied once and no separator is written.
        int total = lengthA + lengthB;
        Span<char> buffer = total <= 512 ? stackalloc char[total] : new char[total];
        buffer.Fill(' ');
        Write(setA, setB, shape, buffer.Slice(0, lengthA), buffer.Slice(lengthA));
        ReadOnlySpan<char> combinedA = buffer.Slice(0, lengthA);
        ReadOnlySpan<char> combinedB = buffer.Slice(lengthA);

        if (partial)
        {
            string sect = combinedA.Slice(0, shape.SharedLength).ToString();
            string first = combinedA.ToString();
            string second = combinedB.ToString();
            double p1 = PartialRatio(sect, first);
            double p2 = PartialRatio(sect, second);
            return Math.Max(p1, Math.Max(p2, PartialRatio(first, second)));
        }

        double r1 = PrefixRatio(shape.SharedLength, lengthA);
        double r2 = PrefixRatio(shape.SharedLength, lengthB);
        return Math.Max(r1, Math.Max(r2, 100.0 * Indel.NormalizedSimilarity(combinedA, combinedB)));
    }

    /// <summary><see cref="Ratio(string, string)"/> of a string against one it is a prefix of, from the two lengths.</summary>
    /// <remarks>
    /// The intersection opens each combined string, so their longest common subsequence is the
    /// intersection itself and the Indel distance is the length difference — rapidfuzz reads it the
    /// same way. The expression is Indel.NormalizedDistance's, so the score is the same bits.
    /// </remarks>
    private static double PrefixRatio(int prefixLength, int length)
    {
        int total = prefixLength + length;
        double distance = total == 0 ? 0.0 : (double)(length - prefixLength) / total;
        return 100.0 * (1.0 - distance);
    }

    /// <summary>Token and character counts of the shared and either-side-only parts of two token sets.</summary>
    private struct SetShape
    {
        public int SharedCount;
        public int SharedChars;
        public int OnlyACount;
        public int OnlyAChars;
        public int OnlyBCount;
        public int OnlyBChars;

        /// <summary>The joined intersection's length, separators included.</summary>
        public readonly int SharedLength => SharedCount == 0 ? 0 : SharedChars + SharedCount - 1;

        /// <summary>The length of the intersection joined with one side's remainder.</summary>
        public readonly int CombinedLength(int onlyChars, int onlyCount) =>
            onlyCount == 0 ? SharedLength : SharedChars + onlyChars + SharedCount + onlyCount - 1;
    }

    /// <summary>Counts what a merge of two sorted, distinct token lists would put in each part.</summary>
    private static void Measure(TokenList first, TokenList second, ref SetShape shape)
    {
        int i = 0;
        int j = 0;
        while (i < first.Count && j < second.Count)
        {
            int order = first.CompareTo(i, second, j);
            if (order == 0)
            {
                shape.SharedCount++;
                shape.SharedChars += first.LengthOf(i++);
                j++;
            }
            else if (order < 0)
            {
                shape.OnlyACount++;
                shape.OnlyAChars += first.LengthOf(i++);
            }
            else
            {
                shape.OnlyBCount++;
                shape.OnlyBChars += second.LengthOf(j++);
            }
        }

        for (; i < first.Count; i++)
        {
            shape.OnlyACount++;
            shape.OnlyAChars += first.LengthOf(i);
        }
        for (; j < second.Count; j++)
        {
            shape.OnlyBCount++;
            shape.OnlyBChars += second.LengthOf(j);
        }
    }

    /// <summary>
    /// Writes the intersection followed by each side's remainder, in sorted order, into buffers
    /// already filled with spaces — the strings joining the three lists with one space gave.
    /// </summary>
    private static void Write(TokenList first, TokenList second, SetShape shape, Span<char> combinedA, Span<char> combinedB)
    {
        int shared = 0;
        int restStart = shape.SharedCount == 0 ? 0 : shape.SharedLength + 1;
        int onlyA = restStart;
        int onlyB = restStart;
        int i = 0;
        int j = 0;
        while (i < first.Count && j < second.Count)
        {
            int order = first.CompareTo(i, second, j);
            if (order == 0)
            {
                first[i].CopyTo(combinedA.Slice(shared));
                first[i].CopyTo(combinedB.Slice(shared));
                shared += first.LengthOf(i++) + 1;
                j++;
            }
            else if (order < 0)
            {
                first[i].CopyTo(combinedA.Slice(onlyA));
                onlyA += first.LengthOf(i++) + 1;
            }
            else
            {
                second[j].CopyTo(combinedB.Slice(onlyB));
                onlyB += second.LengthOf(j++) + 1;
            }
        }

        for (; i < first.Count; i++)
        {
            first[i].CopyTo(combinedA.Slice(onlyA));
            onlyA += first.LengthOf(i) + 1;
        }
        for (; j < second.Count; j++)
        {
            second[j].CopyTo(combinedB.Slice(onlyB));
            onlyB += second.LengthOf(j) + 1;
        }
    }
}
