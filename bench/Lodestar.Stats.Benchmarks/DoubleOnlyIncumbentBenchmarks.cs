using BenchmarkDotNet.Attributes;
using MathNet.Numerics.Distributions;
using MetaDistributions = Meta.Numerics.Statistics.Distributions;

namespace Lodestar.Stats.Benchmarks;

// CA1822: BenchmarkDotNet rejects static benchmarks — see StatsBenchmarks.
#pragma warning disable CA1822

/// <summary>
/// The F and Student tails and quantiles on <c>acceptPrecisionLoss</c>'s double-only path against Math.NET Numerics 5.0.0
/// and Meta.Numerics 4.2.0, beside the exact path: issue #1752's six cases and #1158's four (bench/README.md §74).
/// </summary>
/// <remarks>
/// Meta.Numerics' laws are built once in the setup, as DistributionIncumbentBenchmarks builds them. The first row's setup
/// also prints <see cref="DoubleOnlyAccuracy"/>'s table against tests/oracles/stats_double_only.json, the accuracy half
/// of the comparison.
/// </remarks>
[MemoryDiagnoser]
public class DoubleOnlyIncumbentBenchmarks
{
    // Instance fields, not literals, so the JIT folds no closed form into its answer (DistributionIncumbentBenchmarks).
    private readonly double _largeNumerator = 2000.0;
    private readonly double _largeDenominator = 1e6;
    private readonly double _middleNumerator = 400.0;
    private readonly double _middleDenominator = 1e5;
    private readonly double _smallNumerator = 100.0;
    private readonly double _quantileNumerator = 200.0;
    private readonly double _quantileDenominator = 2e5;
    private readonly double _twoNumerator = 2.0;
    private readonly double _twoDenominator = 20.0;
    private readonly double _studentDf = 10.0;
    private readonly double _largeF = 1.1;
    private readonly double _middleF = 0.9;
    private readonly double _smallF = 1.3;
    private readonly double _farTail = 1.34e-9;
    private readonly double _farTailComplement = 1.0 - 1.34e-9;
    private readonly double _body = 0.3;
    private readonly double _bodyComplement = 0.7;
    private readonly double _lowerLevel = 0.05;
    private readonly double _t = -2.0;
    private readonly double _upper = 0.975;
    private readonly double _twoF = 4.0;
    private readonly double _critical = 0.95;

    // #1752's review: a tail past every double, whose double-only answer must not cost more than the exact path's.
    private readonly double _underflowedF = 3018.2;
    private readonly double _underflowedNumerator = 4118.26;
    private readonly double _underflowedDenominator = 6559.62;

    private MetaDistributions.FisherDistribution _metaLarge = null!;
    private MetaDistributions.FisherDistribution _metaMiddle = null!;
    private MetaDistributions.FisherDistribution _metaSmall = null!;
    private MetaDistributions.FisherDistribution _metaQuantile = null!;
    private MetaDistributions.FisherDistribution _metaTwo = null!;
    private MetaDistributions.StudentDistribution _metaStudent = null!;

    [GlobalSetup]
    public void Setup()
    {
        _metaLarge = new MetaDistributions.FisherDistribution(_largeNumerator, _largeDenominator);
        _metaMiddle = new MetaDistributions.FisherDistribution(_middleNumerator, _middleDenominator);
        _metaSmall = new MetaDistributions.FisherDistribution(_smallNumerator, _largeDenominator);
        _metaQuantile = new MetaDistributions.FisherDistribution(_quantileNumerator, _quantileDenominator);
        _metaTwo = new MetaDistributions.FisherDistribution(_twoNumerator, _twoDenominator);
        _metaStudent = new MetaDistributions.StudentDistribution(_studentDf);
        CheckAgreement();
    }

    /// <summary>The first row's setup, which prints the accuracy table once rather than in every row's process.</summary>
    [GlobalSetup(Target = nameof(DoubleOnly_FisherSf_Large))]
    public void SetupWithAccuracy()
    {
        Setup();
        DoubleOnlyAccuracy.Report();
    }

    [Benchmark(Baseline = true)]
    public double DoubleOnly_FisherSf_Large() => Distributions.FisherSnedecorSf(_largeF, _largeNumerator, _largeDenominator, acceptPrecisionLoss: true);

    [Benchmark]
    public double Exact_FisherSf_Large() => Distributions.FisherSnedecorSf(_largeF, _largeNumerator, _largeDenominator);

    [Benchmark]
    public double MathNet_FisherSf_Large() => 1.0 - FisherSnedecor.CDF(_largeNumerator, _largeDenominator, _largeF);

    [Benchmark]
    public double MetaNumerics_FisherSf_Large() => _metaLarge.RightProbability(_largeF);

    [Benchmark]
    public double DoubleOnly_FisherCdf_Middle() => Distributions.FisherSnedecorCdf(_middleF, _middleNumerator, _middleDenominator, acceptPrecisionLoss: true);

    [Benchmark]
    public double Exact_FisherCdf_Middle() => Distributions.FisherSnedecorCdf(_middleF, _middleNumerator, _middleDenominator);

    [Benchmark]
    public double MathNet_FisherCdf_Middle() => FisherSnedecor.CDF(_middleNumerator, _middleDenominator, _middleF);

    [Benchmark]
    public double MetaNumerics_FisherCdf_Middle() => _metaMiddle.LeftProbability(_middleF);

    [Benchmark]
    public double DoubleOnly_FisherSf_Small() => Distributions.FisherSnedecorSf(_smallF, _smallNumerator, _largeDenominator, acceptPrecisionLoss: true);

    [Benchmark]
    public double Exact_FisherSf_Small() => Distributions.FisherSnedecorSf(_smallF, _smallNumerator, _largeDenominator);

    [Benchmark]
    public double MathNet_FisherSf_Small() => 1.0 - FisherSnedecor.CDF(_smallNumerator, _largeDenominator, _smallF);

    [Benchmark]
    public double MetaNumerics_FisherSf_Small() => _metaSmall.RightProbability(_smallF);

    [Benchmark]
    public double DoubleOnly_FisherIsf_FarTail() => Distributions.FisherSnedecorIsf(_farTail, _largeNumerator, _largeDenominator, acceptPrecisionLoss: true);

    [Benchmark]
    public double Exact_FisherIsf_FarTail() => Distributions.FisherSnedecorIsf(_farTail, _largeNumerator, _largeDenominator);

    [Benchmark]
    public double MathNet_FisherIsf_FarTail() => FisherSnedecor.InvCDF(_largeNumerator, _largeDenominator, _farTailComplement);

    [Benchmark]
    public double MetaNumerics_FisherIsf_FarTail() => _metaLarge.InverseRightProbability(_farTail);

    [Benchmark]
    public double DoubleOnly_FisherIsf_Body() => Distributions.FisherSnedecorIsf(_body, _largeNumerator, _largeDenominator, acceptPrecisionLoss: true);

    [Benchmark]
    public double Exact_FisherIsf_Body() => Distributions.FisherSnedecorIsf(_body, _largeNumerator, _largeDenominator);

    [Benchmark]
    public double MathNet_FisherIsf_Body() => FisherSnedecor.InvCDF(_largeNumerator, _largeDenominator, _bodyComplement);

    [Benchmark]
    public double MetaNumerics_FisherIsf_Body() => _metaLarge.InverseRightProbability(_body);

    [Benchmark]
    public double DoubleOnly_FisherQuantile_Large() => Distributions.FisherSnedecorQuantile(_lowerLevel, _quantileNumerator, _quantileDenominator, acceptPrecisionLoss: true);

    [Benchmark]
    public double Exact_FisherQuantile_Large() => Distributions.FisherSnedecorQuantile(_lowerLevel, _quantileNumerator, _quantileDenominator);

    [Benchmark]
    public double MathNet_FisherQuantile_Large() => FisherSnedecor.InvCDF(_quantileNumerator, _quantileDenominator, _lowerLevel);

    [Benchmark]
    public double MetaNumerics_FisherQuantile_Large() => _metaQuantile.InverseLeftProbability(_lowerLevel);

    [Benchmark]
    public double DoubleOnly_StudentCdf() => Distributions.StudentCdf(_t, _studentDf, acceptPrecisionLoss: true);

    [Benchmark]
    public double Exact_StudentCdf() => Distributions.StudentCdf(_t, _studentDf);

    [Benchmark]
    public double MathNet_StudentCdf() => StudentT.CDF(0.0, 1.0, _studentDf, _t);

    [Benchmark]
    public double MetaNumerics_StudentCdf() => _metaStudent.LeftProbability(_t);

    [Benchmark]
    public double DoubleOnly_StudentQuantile() => Distributions.StudentQuantile(_upper, _studentDf, acceptPrecisionLoss: true);

    [Benchmark]
    public double Exact_StudentQuantile() => Distributions.StudentQuantile(_upper, _studentDf);

    [Benchmark]
    public double MathNet_StudentQuantile() => StudentT.InvCDF(0.0, 1.0, _studentDf, _upper);

    [Benchmark]
    public double MetaNumerics_StudentQuantile() => _metaStudent.InverseLeftProbability(_upper);

    [Benchmark]
    public double DoubleOnly_FisherCdf_Two() => Distributions.FisherSnedecorCdf(_twoF, _twoNumerator, _twoDenominator, acceptPrecisionLoss: true);

    [Benchmark]
    public double Exact_FisherCdf_Two() => Distributions.FisherSnedecorCdf(_twoF, _twoNumerator, _twoDenominator);

    [Benchmark]
    public double MathNet_FisherCdf_Two() => FisherSnedecor.CDF(_twoNumerator, _twoDenominator, _twoF);

    [Benchmark]
    public double MetaNumerics_FisherCdf_Two() => _metaTwo.LeftProbability(_twoF);

    [Benchmark]
    public double DoubleOnly_FisherQuantile_Two() => Distributions.FisherSnedecorQuantile(_critical, _twoNumerator, _twoDenominator, acceptPrecisionLoss: true);

    [Benchmark]
    public double Exact_FisherQuantile_Two() => Distributions.FisherSnedecorQuantile(_critical, _twoNumerator, _twoDenominator);

    [Benchmark]
    public double MathNet_FisherQuantile_Two() => FisherSnedecor.InvCDF(_twoNumerator, _twoDenominator, _critical);

    [Benchmark]
    public double MetaNumerics_FisherQuantile_Two() => _metaTwo.InverseLeftProbability(_critical);

    [Benchmark]
    public double DoubleOnly_FisherCdf_Underflowed() => Distributions.FisherSnedecorCdf(_underflowedF, _underflowedNumerator, _underflowedDenominator, acceptPrecisionLoss: true);

    [Benchmark]
    public double Exact_FisherCdf_Underflowed() => Distributions.FisherSnedecorCdf(_underflowedF, _underflowedNumerator, _underflowedDenominator);

    [Benchmark]
    public double DoubleOnly_FisherSf_Underflowed() => Distributions.FisherSnedecorSf(_underflowedF, _underflowedNumerator, _underflowedDenominator, acceptPrecisionLoss: true);

    [Benchmark]
    public double Exact_FisherSf_Underflowed() => Distributions.FisherSnedecorSf(_underflowedF, _underflowedNumerator, _underflowedDenominator);

    /// <summary>Records every incumbent's value that differs from the exact path's past 1e-9, and the double-only path's.</summary>
    private void CheckAgreement()
    {
        (string Name, double Exact, double DoubleOnly, double MathNet, double Meta)[] rows =
        [
            ("F sf (2000, 1e6)", Exact_FisherSf_Large(), DoubleOnly_FisherSf_Large(), MathNet_FisherSf_Large(), MetaNumerics_FisherSf_Large()),
            ("F cdf (400, 1e5)", Exact_FisherCdf_Middle(), DoubleOnly_FisherCdf_Middle(), MathNet_FisherCdf_Middle(), MetaNumerics_FisherCdf_Middle()),
            ("F sf (100, 1e6)", Exact_FisherSf_Small(), DoubleOnly_FisherSf_Small(), MathNet_FisherSf_Small(), MetaNumerics_FisherSf_Small()),
            ("F isf 1.34e-9", Exact_FisherIsf_FarTail(), DoubleOnly_FisherIsf_FarTail(), MathNet_FisherIsf_FarTail(), MetaNumerics_FisherIsf_FarTail()),
            ("F isf 0.3", Exact_FisherIsf_Body(), DoubleOnly_FisherIsf_Body(), MathNet_FisherIsf_Body(), MetaNumerics_FisherIsf_Body()),
            ("F quantile (200, 2e5)", Exact_FisherQuantile_Large(), DoubleOnly_FisherQuantile_Large(), MathNet_FisherQuantile_Large(), MetaNumerics_FisherQuantile_Large()),
            ("t cdf", Exact_StudentCdf(), DoubleOnly_StudentCdf(), MathNet_StudentCdf(), MetaNumerics_StudentCdf()),
            ("t quantile", Exact_StudentQuantile(), DoubleOnly_StudentQuantile(), MathNet_StudentQuantile(), MetaNumerics_StudentQuantile()),
            ("F cdf (2, 20)", Exact_FisherCdf_Two(), DoubleOnly_FisherCdf_Two(), MathNet_FisherCdf_Two(), MetaNumerics_FisherCdf_Two()),
            ("F quantile (2, 20)", Exact_FisherQuantile_Two(), DoubleOnly_FisherQuantile_Two(), MathNet_FisherQuantile_Two(), MetaNumerics_FisherQuantile_Two()),
        ];
        foreach ((string name, double exact, double doubleOnly, double mathNet, double meta) in rows)
        {
            MetaNumericsAgreement.Record($"{name}, double-only", exact, doubleOnly);
            MetaNumericsAgreement.Record($"{name}, Math.NET", exact, mathNet);
            MetaNumericsAgreement.Record($"{name}, Meta.Numerics", exact, meta);
        }
        MetaNumericsAgreement.Report(nameof(DoubleOnlyIncumbentBenchmarks));
    }
}
