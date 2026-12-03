using System.Globalization;
using System.Text.Json;
using MathNet.Numerics.Distributions;
using MetaDistributions = Meta.Numerics.Statistics.Distributions;

namespace Lodestar.Stats.Benchmarks;

/// <summary>
/// The F and Student tails' and quantiles' errors in ulps, per region, on the exact path, the double-only path, Math.NET
/// Numerics and Meta.Numerics, against tests/oracles/stats_double_only.json's 60-digit finite sums (#1752).
/// </summary>
/// <remarks>
/// A tail is judged against the sum rounded once, so a misrounded tail is any other double. A quantile is judged on the
/// smaller tail's side, where the probability keeps its digits, against the exact path's answer, the smallest double whose
/// tail reaches it. F's regions are the harmonic shape <c>ab/(a + b)</c>; Student's the df.
/// </remarks>
internal static class DoubleOnlyAccuracy
{
    private const string Corpus = "tests/oracles/stats_double_only.json";

    private static readonly string[] Libraries = ["exact", "double-only", "Math.NET", "Meta.Numerics"];

    /// <summary>Prints the table bench/README.md §74 describes, one row per region, kind and library.</summary>
    internal static void Report()
    {
        var errors = new SortedDictionary<string, List<double>>(StringComparer.Ordinal);
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(Locate()));
        foreach (JsonElement point in document.RootElement.GetProperty("cases").EnumerateArray())
        {
            if (point.GetProperty("law").GetString() == "f")
            {
                AddFisher(point, errors);
            }
            else
            {
                AddStudent(point, errors);
            }
        }
        // console-print: the accuracy table the benchmark log carries for the spec and performance.md to quote.
        Console.WriteLine("// DoubleOnlyAccuracy: region | kind | library | points | median ulps | max ulps | misrounded");
        foreach ((string key, List<double> list) in errors)
        {
            list.Sort();
            int misrounded = list.Count(ulps => ulps > 0.0);
            // console-print: one row of that table.
            Console.WriteLine(string.Create(
                CultureInfo.InvariantCulture,
                $"// {key} | {list.Count} | {list[list.Count / 2]:G3} | {list[^1]:G3} | {misrounded}"));
        }
    }

    private static void AddFisher(JsonElement point, SortedDictionary<string, List<double>> errors)
    {
        double f = point.GetProperty("x").GetDouble();
        double numerator = point.GetProperty("dfn").GetDouble();
        double denominator = point.GetProperty("dfd").GetDouble();
        double lower = point.GetProperty("cdf").GetDouble();
        double upper = point.GetProperty("sf").GetDouble();
        double harmonic = numerator / 2.0 * (denominator / 2.0) / ((numerator + denominator) / 2.0);
        string region = Band(harmonic, 10.0, 1000.0, ("F, ab/(a+b) < 10", "F, 10 to 1000", "F, from 1000"));
        var meta = new MetaDistributions.FisherDistribution(numerator, denominator);
        Func<double>[] cdfs =
        [
            () => Distributions.FisherSnedecorCdf(f, numerator, denominator),
            () => Distributions.FisherSnedecorCdf(f, numerator, denominator, acceptPrecisionLoss: true),
            () => FisherSnedecor.CDF(numerator, denominator, f),
            () => meta.LeftProbability(f),
        ];
        Func<double>[] sfs =
        [
            () => Distributions.FisherSnedecorSf(f, numerator, denominator),
            () => Distributions.FisherSnedecorSf(f, numerator, denominator, acceptPrecisionLoss: true),
            () => 1.0 - FisherSnedecor.CDF(numerator, denominator, f),
            () => meta.RightProbability(f),
        ];
        Func<double, double>[] quantiles =
        [
            p => Distributions.FisherSnedecorQuantile(p, numerator, denominator),
            p => Distributions.FisherSnedecorQuantile(p, numerator, denominator, acceptPrecisionLoss: true),
            p => FisherSnedecor.InvCDF(numerator, denominator, p),
            meta.InverseLeftProbability,
        ];
        Func<double, double>[] inverses =
        [
            p => Distributions.FisherSnedecorIsf(p, numerator, denominator),
            p => Distributions.FisherSnedecorIsf(p, numerator, denominator, acceptPrecisionLoss: true),
            p => FisherSnedecor.InvCDF(numerator, denominator, 1.0 - p),
            meta.InverseRightProbability,
        ];
        AddAll(errors, region, (lower, upper), (cdfs, sfs), (quantiles, inverses));
    }

    private static void AddStudent(JsonElement point, SortedDictionary<string, List<double>> errors)
    {
        double t = point.GetProperty("x").GetDouble();
        double df = point.GetProperty("df").GetDouble();
        double lower = point.GetProperty("cdf").GetDouble();
        double upper = point.GetProperty("sf").GetDouble();
        string region = Band(df, 11.0, 1001.0, ("t, df to 10", "t, df 30 to 1000", "t, df from 1e4"));
        var meta = new MetaDistributions.StudentDistribution(df);
        Func<double>[] cdfs =
        [
            () => Distributions.StudentCdf(t, df),
            () => Distributions.StudentCdf(t, df, acceptPrecisionLoss: true),
            () => StudentT.CDF(0.0, 1.0, df, t),
            () => meta.LeftProbability(t),
        ];
        Func<double>[] sfs =
        [
            () => Distributions.StudentSf(t, df),
            () => Distributions.StudentSf(t, df, acceptPrecisionLoss: true),
            () => 1.0 - StudentT.CDF(0.0, 1.0, df, t),
            () => meta.RightProbability(t),
        ];
        Func<double, double>[] quantiles =
        [
            p => Distributions.StudentQuantile(p, df),
            p => Distributions.StudentQuantile(p, df, acceptPrecisionLoss: true),
            p => StudentT.InvCDF(0.0, 1.0, df, p),
            meta.InverseLeftProbability,
        ];
        Func<double, double>[] inverses =
        [
            p => Distributions.StudentIsf(p, df),
            p => Distributions.StudentIsf(p, df, acceptPrecisionLoss: true),
            p => StudentT.InvCDF(0.0, 1.0, df, 1.0 - p),
            meta.InverseRightProbability,
        ];
        AddAll(errors, region, (lower, upper), (cdfs, sfs), (quantiles, inverses));
    }

    /// <summary>Each library's two tails against the sums, and its quantile of the smaller one against the exact path's.</summary>
    private static void AddAll(
        SortedDictionary<string, List<double>> errors,
        string region,
        (double Lower, double Upper) exact,
        (Func<double>[] Cdfs, Func<double>[] Sfs) tails,
        (Func<double, double>[] Quantiles, Func<double, double>[] Inverses) inverses)
    {
        bool lowerKept = exact.Lower <= exact.Upper;
        double kept = lowerKept ? exact.Lower : exact.Upper;
        double root = lowerKept ? inverses.Quantiles[0](kept) : inverses.Inverses[0](kept);
        for (int library = 0; library < Libraries.Length; library++)
        {
            string tailKey = $"{region} | tail | {Libraries[library]}";
            Add(errors, tailKey, Ulps(Safe(tails.Cdfs[library]), exact.Lower));
            Add(errors, tailKey, Ulps(Safe(tails.Sfs[library]), exact.Upper));
            if (kept > 0.0)
            {
                Func<double, double> inverse = lowerKept ? inverses.Quantiles[library] : inverses.Inverses[library];
                Add(errors, $"{region} | quantile | {Libraries[library]}", Ulps(Safe(() => inverse(kept)), root));
            }
        }
    }

    /// <summary>The band <paramref name="value"/> falls in: below the first bound, below the second, or past it.</summary>
    private static string Band(double value, double first, double second, (string Below, string Between, string Past) names)
    {
        if (value < first)
        {
            return names.Below;
        }
        return value < second ? names.Between : names.Past;
    }

    private static void Add(SortedDictionary<string, List<double>> errors, string key, double ulps)
    {
        if (!errors.TryGetValue(key, out List<double>? list))
        {
            list = [];
            errors[key] = list;
        }
        list.Add(ulps);
    }

    /// <summary>The distance from the reference in its ulps, +∞ for a NaN or a throw: a library that answers nothing missed.</summary>
    private static double Ulps(double value, double reference)
    {
        if (double.IsNaN(value))
        {
            return double.PositiveInfinity;
        }
        double magnitude = Math.Abs(reference);
        double ulp = magnitude > 0.0 ? Math.BitIncrement(magnitude) - magnitude : double.Epsilon;
        return Math.Abs(value - reference) / ulp;
    }

    // CA1031: an incumbent that throws on a point has missed it, which the table records as +∞ rather than stopping.
#pragma warning disable CA1031
    private static double Safe(Func<double> value)
    {
        try
        {
            return value();
        }
        catch (Exception)
        {
            return double.NaN;
        }
    }
#pragma warning restore CA1031

    /// <summary>The corpus, from the first directory above this assembly that holds Lodestar.slnx.</summary>
    private static string Locate()
    {
        for (DirectoryInfo? directory = new(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Lodestar.slnx")))
            {
                return Path.Combine(directory.FullName, Corpus);
            }
        }
        throw new FileNotFoundException("No Lodestar.slnx above the benchmark assembly.", Corpus);
    }
}
