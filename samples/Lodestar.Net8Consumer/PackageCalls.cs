using Lodestar.Abstractions;
using Lodestar.Cluster;
using Lodestar.Conformal;
using Lodestar.Decomposition;
using Lodestar.Extensions.MathNet;
using Lodestar.Fuzzy;
using Lodestar.Gpu.Compute;
using Lodestar.Metrics;
using Lodestar.Preprocessing;
using Lodestar.Stats;
using Lodestar.Stats.Regression;
using Lodestar.Stats.TimeSeries;
using Lodestar.Survival;
using Lodestar.Text.Distances;
using MathNet.Numerics.LinearAlgebra.Double;

namespace Lodestar.Net8Consumer;

/// <summary>
/// One call, with an answer known by hand, into each of the fourteen packages
/// <see cref="InteropCalls"/> does not drive: the core ones, Gpu and Extensions.MathNet.
/// </summary>
internal static class PackageCalls
{
    private static readonly double[] CsrValues = [1.0, 2.0, 3.0];
    private static readonly int[] CsrColumns = [0, 2, 1];
    private static readonly int[] CsrRows = [0, 2, 3];
    private static readonly int[] TrueLabels = [0, 1, 1, 0];
    private static readonly int[] PredictedLabels = [0, 1, 0, 0];
    private static readonly double[] QrMatrix = [1.0, 2.0, 3.0, 4.0, 5.0, 7.0];
    private static readonly double[] Blobs = [0.0, 0.0, 0.0, 1.0, 10.0, 10.0, 10.0, 11.0, 5.0, 5.0];
    private static readonly double[] BlobCentres = [0.0, 0.0, 10.0, 10.0, 5.0, 5.0];
    private static readonly double[] OneThree = [1.0, 3.0];
    private static readonly double[] OneTwoThree = [1.0, 2.0, 3.0];
    private static readonly double[] Line = [1.0, 2.0, 3.0, 4.0];
    private static readonly double[] OnLine = [3.0, 5.0, 7.0, 9.0];
    private static readonly double[] Series = [1.0, 3.0, 2.0, 5.0, 4.0, 7.0, 6.0, 9.0];
    private static readonly bool[] AllObserved = [true, true, true];
    private static readonly double[] Unsorted = [9.0, 7.0, 8.0];
    private static readonly int[] UnsortedColumns = [4, 0, 2];
    private static readonly int[] OneRow = [0, 3];
    private static readonly int[] DiagonalRows = [0, 1, 2];
    private static readonly int[] DiagonalColumns = [0, 1];
    private static readonly double[] Diagonal = [2.0, 3.0];
    private static readonly double[] Identity = [1.0, 0.0, 0.0, 1.0];

    /// <summary>Each package's name, with the value it returned and the value it owes.</summary>
    public static IEnumerable<(string Package, double Actual, double Expected)> Answers()
    {
        // Row 0 holds 1 and 2.
        yield return ("Lodestar.Abstractions", new CsrMatrix(2, 3, CsrValues, CsrColumns, CsrRows).RowL1Norm(0), 3.0);
        yield return ("Lodestar.Text", Levenshtein.Distance("kitten", "sitting"), 3.0);
        // One substitution is two indels over eight characters.
        yield return ("Lodestar.Fuzzy", Fuzz.Ratio("abcd", "abce"), 75.0);
        yield return ("Lodestar.Metrics", Accuracy.Score(ConfusionMatrix.Compute(TrueLabels, PredictedLabels)), 0.75);
        yield return ("Lodestar.Conformal", SplitConformal.Interval(11.0, 1.5).Upper, 12.5);
        // R is upper triangular: its entry below the diagonal is zero.
        yield return ("Lodestar.Decomposition", QrDecomposition.Householder(QrMatrix, rowCount: 3, columnCount: 2).R[2], 0.0);
        // Seeded at the three groups' own points, the middle one ends alone in cluster 2.
        yield return ("Lodestar.Cluster",
            KMeans.Fit(Blobs, featureCount: 2, clusterCount: 3, new KMeansOptions { InitialCentres = BlobCentres }).Labels[4], 2.0);
        yield return ("Lodestar.Preprocessing", StandardScaler.Fit(OneThree, featureCount: 1).Mean![0], 2.0);
        // The sample mean is the hypothesised one.
        yield return ("Lodestar.Stats", TTest.OneSample(OneTwoThree, populationMean: 2.0).Statistic, 0.0);
        // y = 1 + 2x exactly: the slope comes back whole.
        yield return ("Lodestar.Stats.Regression",
            Math.Round(OrdinaryLeastSquares.Fit(Line, OnLine, featureCount: 1).Coefficients[1], 9), 2.0);
        yield return ("Lodestar.Stats.TimeSeries", SerialCorrelation.Autocorrelation(Series, lagCount: 2).Values[0], 1.0);
        // Every subject has the event, so the curve ends at zero.
        KaplanMeierCurve curve = KaplanMeier.Estimate(OneTwoThree, AllObserved);
        yield return ("Lodestar.Survival", curve.Survival[^1], 0.0);
        // Out-of-order columns, sorted by the conversion.
        yield return ("Lodestar.Extensions.MathNet",
            MathNetInterop.ToSparseMatrix(new CsrMatrix(1, 5, Unsorted, UnsortedColumns, OneRow))[0, 4], 9.0);
        yield return ("Lodestar.Gpu", GpuDiagonalSquared(), 4.0);
    }

    /// <summary>diag(2, 3) times itself on the CPU accelerator: the first entry is 4.</summary>
    private static double GpuDiagonalSquared()
    {
        using GpuContext context = GpuContext.Create(preferCpu: true);
        using var matrix = DeviceSparseMatrix.Upload(context, DiagonalRows, DiagonalColumns, Diagonal, 2, 2);
        var kernel = new TiledSparseDenseProduct(context);
        using var identity = DeviceDenseBlock.Upload(context, Identity, 2, 2);
        using DeviceDenseBlock once = kernel.Multiply(matrix, identity);
        using DeviceDenseBlock twice = kernel.Multiply(matrix, once);
        return twice.Download()[0];
    }
}
