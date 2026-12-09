namespace Lodestar.Fuzzy;

/// <summary>
/// What a score must clear to change an extraction's answer: the cutoff, and strictly the score
/// it would displace. A scorer that can show a pair's ceiling is under it may stop early (#1904).
/// </summary>
/// <remarks>
/// A stopped pair reads <see cref="double.NegativeInfinity"/>, which no finite cutoff admits and,
/// on the strict comparison every caller makes, no kept score yields to; under a cutoff of negative
/// infinity only the displaced score can stop a pair, so it stays out. A pair that clears the bar
/// gets its exact score, so nothing kept changes.
/// </remarks>
internal readonly struct ScoreBar
{
    /// <summary>A bar no ceiling is under: every score is computed in full.</summary>
    internal static readonly ScoreBar None = new(double.NegativeInfinity, double.NaN);

    internal ScoreBar(double cutoff, double displaced)
    {
        this.Cutoff = cutoff;
        this.Displaced = displaced;
    }

    /// <summary>The least score kept, inclusive.</summary>
    internal double Cutoff { get; }

    /// <summary>The score a new one must strictly exceed, or NaN while there is none.</summary>
    internal double Displaced { get; }

    /// <summary>Whether a pair scoring at most <paramref name="ceiling"/> cannot change the answer.</summary>
    internal bool Excludes(double ceiling) =>
        ceiling < this.Cutoff || (!double.IsNaN(this.Displaced) && ceiling <= this.Displaced);
}
