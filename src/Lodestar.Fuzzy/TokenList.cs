namespace Lodestar.Fuzzy;

/// <summary>
/// A string's whitespace-separated tokens as ranges of it, ordinally sorted: what the token scorers
/// read, without a string per token and, up to <see cref="StackTokens"/>, without the heap (#1904).
/// </summary>
/// <remarks>
/// <c>string.Split</c> and a sort through <c>StringComparer.Ordinal</c> were most of what a token
/// ratio cost, 2× behind Raffinert.FuzzySharp 7 on a nine-word pair. A range compares by
/// <c>SequenceCompareTo</c> over UTF-16 units, the order <c>string.CompareOrdinal</c> gives, and
/// splits where <see cref="char.IsWhiteSpace(char)"/> does, as <c>Split(null)</c> splits.
/// </remarks>
internal readonly ref struct TokenList
{
    /// <summary>The tokens a caller's stack buffer holds; a text with more splits onto the heap.</summary>
    public const int StackTokens = 32;

    /// <summary>Past this many tokens the sort hands over to the framework's; below, insertion wins.</summary>
    private const int InsertionSortLimit = 16;

    /// <summary>Bit <c>c</c> is set where <see cref="char.IsWhiteSpace(char)"/> holds for <c>c</c> below 64.</summary>
    /// <remarks>Built from the framework's own answer, so the two cannot disagree; nothing in 64–127 is white space.</remarks>
    private static readonly ulong LowWhiteSpace = BuildLowWhiteSpace();

    private readonly string source;
    private readonly Span<Token> tokens;

    private TokenList(string source, Span<Token> tokens)
    {
        this.source = source;
        this.tokens = tokens;
    }

    /// <summary>How many tokens are held.</summary>
    public int Count => this.tokens.Length;

    /// <summary>The token at <paramref name="index"/>.</summary>
    public ReadOnlySpan<char> this[int index] => this.tokens[index].In(this.source);

    /// <summary>Splits <paramref name="text"/> on whitespace into <paramref name="buffer"/>, or the heap past it, sorted ordinally.</summary>
    public static TokenList Of(string text, Span<Token> buffer)
    {
        int count = Split(text, buffer);
        Span<Token> tokens;
        if (count <= buffer.Length)
        {
            tokens = buffer.Slice(0, count);
        }
        else
        {
            tokens = new Token[count];
            Split(text, tokens);
        }

        Sort(text, tokens);
        return new TokenList(text, tokens);
    }

    /// <summary>A held list's tokens copied into <paramref name="buffer"/>, or the heap past it, to compact per pair.</summary>
    public static TokenList Over(string text, Token[] held, Span<Token> buffer)
    {
        Span<Token> tokens = held.Length <= buffer.Length ? buffer.Slice(0, held.Length) : new Token[held.Length];
        held.CopyTo(tokens);
        return new TokenList(text, tokens);
    }

    /// <summary>Holds tokens already split and sorted, as the code-point path supplies them.</summary>
    public static TokenList From(string[] sorted)
    {
        var tokens = new Token[sorted.Length];
        int at = 0;
        for (int i = 0; i < sorted.Length; i++)
        {
            tokens[i] = new Token(at, sorted[i].Length);
            at += sorted[i].Length;
        }

        return new TokenList(string.Concat(sorted), tokens);
    }

    /// <summary>The ranges, to hold past this call.</summary>
    public Token[] ToArray() => this.tokens.ToArray();

    /// <summary>The length of the tokens joined by one space.</summary>
    public int JoinedLength()
    {
        int length = Math.Max(0, this.Count - 1);
        foreach (Token token in this.tokens)
        {
            length += token.Length;
        }

        return length;
    }

    /// <summary>Writes the tokens joined by one space into <paramref name="into"/>, which <see cref="JoinedLength"/> sized.</summary>
    public void Join(Span<char> into)
    {
        int at = 0;
        for (int i = 0; i < this.Count; i++)
        {
            if (i > 0)
            {
                into[at++] = ' ';
            }

            this[i].CopyTo(into.Slice(at));
            at += this.tokens[i].Length;
        }
    }

    /// <summary>The tokens joined by one space.</summary>
    public string Joined()
    {
        int length = this.JoinedLength();
        Span<char> buffer = length <= 512 ? stackalloc char[length] : new char[length];
        this.Join(buffer);
        return buffer.ToString();
    }

    /// <summary>Whether a token appears twice, the case <see cref="Distinct"/> reorders.</summary>
    public bool HasRepeat()
    {
        for (int i = 1; i < this.Count; i++)
        {
            if (this[i].SequenceEqual(this[i - 1]))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>The list without repeated tokens, in sorted order, compacted over this one's storage.</summary>
    /// <remarks>Where a token repeated, this list then reads moved tokens, so whatever reads it runs first.</remarks>
    public TokenList Distinct()
    {
        if (this.Count <= 1)
        {
            return this;
        }

        int kept = 1;
        for (int i = 1; i < this.Count; i++)
        {
            if (!this[i].SequenceEqual(this[kept - 1]))
            {
                this.tokens[kept++] = this.tokens[i];
            }
        }

        return new TokenList(this.source, this.tokens.Slice(0, kept));
    }

    /// <summary>Ordinal order of token <paramref name="i"/> here against token <paramref name="j"/> of <paramref name="other"/>.</summary>
    /// <remarks>Tokens are never empty, and most pairs differ at their first unit, so that is read first.</remarks>
    public int CompareTo(int i, TokenList other, int j)
    {
        char x = this.source[this.tokens[i].Start];
        char y = other.source[other.tokens[j].Start];
        return x != y ? x - y : this[i].SequenceCompareTo(other[j]);
    }

    /// <summary>The length of token <paramref name="index"/>.</summary>
    public int LengthOf(int index) => this.tokens[index].Length;

    /// <summary>
    /// Writes each token's range into <paramref name="into"/> while it has room, and returns how many
    /// there are — more than it holds when the text outgrows it.
    /// </summary>
    private static int Split(string text, Span<Token> into)
    {
        int count = 0;
        int i = 0;
        while (true)
        {
            while (i < text.Length && IsWhiteSpace(text[i]))
            {
                i++;
            }

            if (i == text.Length)
            {
                return count;
            }

            int start = i;
            while (i < text.Length && !IsWhiteSpace(text[i]))
            {
                i++;
            }

            if (count < into.Length)
            {
                into[count] = new Token(start, i - start);
            }

            count++;
        }
    }

    /// <summary><see cref="char.IsWhiteSpace(char)"/>: a mask below 64, false from 64 to 127, the framework from 128.</summary>
    private static bool IsWhiteSpace(char c) =>
        c < 64 ? ((LowWhiteSpace >> c) & 1) != 0 : c >= 128 && char.IsWhiteSpace(c);

    private static ulong BuildLowWhiteSpace()
    {
        ulong mask = 0;
        for (int c = 0; c < 64; c++)
        {
            if (char.IsWhiteSpace((char)c))
            {
                mask |= 1UL << c;
            }
        }

        return mask;
    }

    private static bool Precedes(ReadOnlySpan<char> token, ReadOnlySpan<char> other) =>
        token[0] != other[0] ? token[0] < other[0] : token.SequenceCompareTo(other) < 0;

    private static void Sort(string text, Span<Token> tokens)
    {
        if (tokens.Length > InsertionSortLimit)
        {
            SortLong(text, tokens);
            return;
        }

        for (int i = 1; i < tokens.Length; i++)
        {
            Token token = tokens[i];
            ReadOnlySpan<char> span = token.In(text);
            int j = i - 1;
            while (j >= 0 && Precedes(span, tokens[j].In(text)))
            {
                tokens[j + 1] = tokens[j];
                j--;
            }

            tokens[j + 1] = token;
        }
    }

    /// <remarks>
    /// Apart from <see cref="Sort"/>, whose every call would otherwise allocate a comparer. On .NET 10
    /// a struct comparer sorts the span in place; netstandard2.0 has no span sort, so it copies.
    /// </remarks>
    private static void SortLong(string text, Span<Token> tokens)
    {
#if NET
        tokens.Sort(new Ordinal(text));
#else
        Token[] array = tokens.ToArray();
        Array.Sort(array, new Ordinal(text));
        array.CopyTo(tokens);
#endif
    }

    /// <summary>Two tokens of one text in <c>string.CompareOrdinal</c>'s order, with nothing captured on the heap.</summary>
    private readonly struct Ordinal : IComparer<Token>
    {
        private readonly string text;

        public Ordinal(string text) => this.text = text;

        public int Compare(Token x, Token y) => x.In(this.text).SequenceCompareTo(y.In(this.text));
    }

    /// <summary>One token, as its start and length in the source.</summary>
    internal readonly struct Token
    {
        public Token(int start, int length)
        {
            this.Start = start;
            this.Length = length;
        }

        public int Start { get; }

        public int Length { get; }

        public ReadOnlySpan<char> In(string source) => source.AsSpan(this.Start, this.Length);
    }
}
