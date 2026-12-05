# Nightly benchmark run

<!-- nightly-baseline: c95212c39232c1a9664512b73ef59e4f1c3b8d3e -->
<!-- nightly-owed: BitParallelEditDistanceBenchmarks ChainedProductBenchmarks CosineTopKSelectionBenchmarks DistributionIncumbentBenchmarks DistributionTailBenchmarks EncoderIncumbentBenchmarks GlmBenchmarks GlmOffsetBenchmarks GlmPoissonBenchmarks GlsBenchmarks HacClusterBenchmarks MathNetInteropBenchmarks MultinomialLogitBenchmarks OlsBenchmarks QuantileBenchmarks RankTestBenchmarks RobustCovarianceBenchmarks ScalerIncumbentBenchmarks SerialCorrelationBenchmarks SplitterIncumbentBenchmarks StationarityBenchmarks StatsBenchmarks TextRankBenchmarks TiledCosineTopKBenchmarks TiledMinHashSignaturesBenchmarks TiledSparseDenseProductBenchmarks TransformerIncumbentBenchmarks VectorAutoregressionBenchmarks WeightedLeastSquaresBenchmarks cluster-weighted cox-extended cross-conformal ols onehot survival-family survival-parametric -->
<!-- nightly-cut: CosineTopKSelectionBenchmarks TiledCosineTopKBenchmarks TiledMinHashSignaturesBenchmarks TiledSparseDenseProductBenchmarks -->

> **Generated. Do not edit.** Produced by `.github/workflows/bench-nightly.yml`; every edit is
> overwritten by the next run. The curated figures, measured on a named machine, are in
> [performance](performance.md). The last known reading for a method quiet tonight is in
> [benchmark_latest](benchmark_latest.md).

**Read the ratios, not the means.** These run on a GitHub hosted runner: a shared VM whose
hardware differs from night to night and whose neighbours are unknown. An absolute figure here
is not comparable to the performance page, and not reliably comparable to yesterday's. A ratio
against a baseline measured in the same run, on the same VM, in the same minute, is.

## This run

- Commit: `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`
- Previous run: `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`
- Runner: Linux / X64 (GitHub hosted)

## Classes re-run

Selected by `tools/select_benchmarks.py` from the sources that changed since the previous run, and what earlier nights owed:

- `CoxBenchmarks`
- `SurvivalBenchmarks`
- `DoubleOnlyIncumbentBenchmarks`
- `SilhouetteBenchmarks`
- `ClusteringAgreementBenchmarks`
- `EmbeddingSearchBenchmarks`
- `MannWhitneyExactBenchmarks`
- `RobustScalerSparseBenchmarks`
- `TopKAccuracyBenchmarks`
- `DamerauLevenshteinBenchmarks`
- `QgramBenchmarks`
- `KsExactTableBenchmarks`
- `OsaBenchmarks`
- `RatcliffObershelpBenchmarks`
- `DoubleMetaphoneBenchmarks`
- `ProcessExtractBenchmarks`
- `FilteredVectorSearchBenchmarks`
- `VectorStoreChurnBenchmarks`
- `SentencePieceBpeLineageBenchmarks`
- `BertNormalizerBenchmarks`
- `AddedTokenScanBenchmarks`
- `PrecompiledNormalizerBenchmarks`
- `EmbeddingSearchHelpersBenchmarks`
- `RankingMetricsBenchmarks`
- `MultilabelConfusionMatrixBenchmarks`
- `ClassifierCurveBenchmarks`
- `PartitionValidityBenchmarks`
- `ClassificationReportBenchmarks`
- `MultiClassRocAucBenchmarks`
- `KolmogorovDurbinBenchmarks`
- `DecompositionWidthBenchmarks`
- `HouseholderQrBenchmarks`
- `GlmNegativeBinomialBenchmarks`
- `LeastSquaresRoutingBenchmarks`
- `BkTreeNearestBenchmarks`
- `DecompositionBenchmarks`
- `KMeansFitIncumbentBenchmarks`
- `KMeansLloydIncumbentBenchmarks`
- `DbscanIncumbentBenchmarks`
- `DbscanDimensionBenchmarks`
- `AgglomerativeIncumbentBenchmarks`
- `PartialFitBenchmarks`
- `PrincipalComponentVarianceBenchmarks`
- `FuzzBenchmarks`
- `FuzzIncumbentBenchmarks`
- `FuzzCodePointBenchmarks`
- `MetaNumericsPcaBenchmarks`
- `VarianceAndFitBenchmarks`
- `CorrelationBenchmarks`
- `MetaNumericsStatsBenchmarks`
- `KsAutoBenchmarks`
- `MetricsIncumbentBenchmarks`
- `VectorizerIncumbentBenchmarks`
- `MetricsBenchmarks`
- `ManyLabelsMetricsBenchmarks`
- `RegressionMetricsBenchmarks`
- `PartialRatioLongNeedleBenchmarks`
- `AsyncArtifactBenchmarks`
- `ArtifactTimeBenchmarks`
- `ArtifactLoadOnlyBenchmarks`
- `SmallArtifactBenchmarks`
- `PersistenceBenchmarks`
- `StopWordBenchmarks`
- `VectorMathBenchmarks`
- `VectorizerBenchmarks`
- `TokenPatternBenchmarks`
- `Bm25Benchmarks`

### Lodestar.Stats.Benchmarks.CorrelationBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                         | PairCount | Mean             | Error            | StdDev        | Ratio    | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|------------------------------- |---------- |-----------------:|-----------------:|--------------:|---------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar_Pearson**               | **100**       |         **581.8 ns** |          **2.22 ns** |       **0.12 ns** |     **1.00** |    **0.00** |        **-** |        **-** |        **-** |         **-** |          **NA** |
| MetaNumerics_Pearson           | 100       |         526.3 ns |         40.46 ns |       2.22 ns |     0.90 |    0.00 |   0.0095 |        - |        - |     168 B |          NA |
| Lodestar_Spearman              | 100       |       1,353.3 ns |         86.16 ns |       4.72 ns |     2.33 |    0.01 |   0.2460 |        - |        - |    4144 B |          NA |
| MetaNumerics_Spearman          | 100       |       1,822.7 ns |        422.47 ns |      23.16 ns |     3.13 |    0.03 |   0.1202 |        - |        - |    2024 B |          NA |
| Lodestar_KendallTau            | 100       |       2,745.2 ns |        319.69 ns |      17.52 ns |     4.72 |    0.03 |        - |        - |        - |         - |          NA |
| MetaNumerics_KendallTau        | 100       |       5,435.1 ns |      1,283.58 ns |      70.36 ns |     9.34 |    0.10 |   0.0076 |        - |        - |     152 B |          NA |
| Lodestar_KendallTau_Asymptotic | 100       |       2,752.6 ns |      1,368.53 ns |      75.01 ns |     4.73 |    0.11 |        - |        - |        - |         - |          NA |
|                                |           |                  |                  |               |          |         |          |          |          |           |             |
| **Lodestar_Pearson**               | **10000**     |      **53,316.4 ns** |      **9,262.67 ns** |     **507.72 ns** |     **1.00** |    **0.01** |        **-** |        **-** |        **-** |         **-** |          **NA** |
| MetaNumerics_Pearson           | 10000     |      40,852.3 ns |      3,219.08 ns |     176.45 ns |     0.77 |    0.01 |        - |        - |        - |     168 B |          NA |
| Lodestar_Spearman              | 10000     |     506,030.7 ns |     72,033.59 ns |   3,948.40 ns |     9.49 |    0.10 | 166.0156 | 166.0156 | 166.0156 | 1324791 B |          NA |
| MetaNumerics_Spearman          | 10000     |   1,242,852.9 ns |    110,643.79 ns |   6,064.76 ns |    23.31 |    0.22 |   7.8125 |        - |        - |  160424 B |          NA |
| Lodestar_KendallTau            | 10000     |   1,637,013.0 ns |    216,706.26 ns |  11,878.40 ns |    30.71 |    0.32 |        - |        - |        - |         - |          NA |
| MetaNumerics_KendallTau        | 10000     | 176,183,992.3 ns | 15,823,279.89 ns | 867,327.37 ns | 3,304.70 |   30.55 |        - |        - |        - |     152 B |          NA |
| Lodestar_KendallTau_Asymptotic | 10000     |   1,638,451.0 ns |    285,029.14 ns |  15,623.41 ns |    30.73 |    0.36 |        - |        - |        - |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.DoubleOnlyIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.09GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                            | Mean         | Error        | StdDev     | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|---------------------------------- |-------------:|-------------:|-----------:|------:|--------:|-------:|----------:|------------:|
| DoubleOnly_FisherSf_Large         |    226.48 ns |    26.083 ns |   1.430 ns |  1.00 |    0.01 |      - |         - |          NA |
| Exact_FisherSf_Large              |  1,902.76 ns |   154.913 ns |   8.491 ns |  8.40 |    0.06 |      - |         - |          NA |
| MathNet_FisherSf_Large            |    297.59 ns |   135.335 ns |   7.418 ns |  1.31 |    0.03 |      - |         - |          NA |
| MetaNumerics_FisherSf_Large       |    265.34 ns |    24.765 ns |   1.357 ns |  1.17 |    0.01 |      - |         - |          NA |
| DoubleOnly_FisherCdf_Middle       |    187.79 ns |     6.099 ns |   0.334 ns |  0.83 |    0.00 |      - |         - |          NA |
| Exact_FisherCdf_Middle            |  1,816.03 ns |   150.415 ns |   8.245 ns |  8.02 |    0.05 |      - |         - |          NA |
| MathNet_FisherCdf_Middle          |    308.46 ns |    85.023 ns |   4.660 ns |  1.36 |    0.02 |      - |         - |          NA |
| MetaNumerics_FisherCdf_Middle     |    278.96 ns |    45.611 ns |   2.500 ns |  1.23 |    0.01 |      - |         - |          NA |
| DoubleOnly_FisherSf_Small         |    182.89 ns |    19.341 ns |   1.060 ns |  0.81 |    0.01 |      - |         - |          NA |
| Exact_FisherSf_Small              |  1,797.91 ns |   309.173 ns |  16.947 ns |  7.94 |    0.08 |      - |         - |          NA |
| MathNet_FisherSf_Small            |    251.10 ns |    46.135 ns |   2.529 ns |  1.11 |    0.01 |      - |         - |          NA |
| MetaNumerics_FisherSf_Small       |    205.73 ns |    10.289 ns |   0.564 ns |  0.91 |    0.01 |      - |         - |          NA |
| DoubleOnly_FisherIsf_FarTail      |    514.20 ns |   115.015 ns |   6.304 ns |  2.27 |    0.03 |      - |         - |          NA |
| Exact_FisherIsf_FarTail           | 12,166.34 ns | 1,385.366 ns |  75.937 ns | 53.72 |    0.41 |      - |         - |          NA |
| MathNet_FisherIsf_FarTail         |  4,958.75 ns | 1,412.078 ns |  77.401 ns | 21.90 |    0.32 |      - |     104 B |          NA |
| MetaNumerics_FisherIsf_FarTail    |    604.09 ns |    69.019 ns |   3.783 ns |  2.67 |    0.02 |      - |         - |          NA |
| DoubleOnly_FisherIsf_Body         |  1,001.76 ns |   160.023 ns |   8.771 ns |  4.42 |    0.04 |      - |         - |          NA |
| Exact_FisherIsf_Body              |  7,855.37 ns | 1,047.793 ns |  57.433 ns | 34.69 |    0.29 |      - |         - |          NA |
| MathNet_FisherIsf_Body            |  7,652.32 ns | 2,652.620 ns | 145.399 ns | 33.79 |    0.59 |      - |     104 B |          NA |
| MetaNumerics_FisherIsf_Body       |  5,219.74 ns |   125.645 ns |   6.887 ns | 23.05 |    0.13 |      - |         - |          NA |
| DoubleOnly_FisherQuantile_Large   |    537.87 ns |   128.884 ns |   7.065 ns |  2.37 |    0.03 |      - |         - |          NA |
| Exact_FisherQuantile_Large        |  5,225.51 ns |   115.449 ns |   6.328 ns | 23.07 |    0.13 |      - |         - |          NA |
| MathNet_FisherQuantile_Large      |  4,287.24 ns |   236.690 ns |  12.974 ns | 18.93 |    0.11 |      - |     104 B |          NA |
| MetaNumerics_FisherQuantile_Large |    726.80 ns |    39.928 ns |   2.189 ns |  3.21 |    0.02 |      - |         - |          NA |
| DoubleOnly_StudentCdf             |    150.67 ns |    62.121 ns |   3.405 ns |  0.67 |    0.01 |      - |         - |          NA |
| Exact_StudentCdf                  |  1,304.15 ns |   170.297 ns |   9.335 ns |  5.76 |    0.05 |      - |         - |          NA |
| MathNet_StudentCdf                |    191.46 ns |    21.230 ns |   1.164 ns |  0.85 |    0.01 |      - |         - |          NA |
| MetaNumerics_StudentCdf           |    228.84 ns |   120.031 ns |   6.579 ns |  1.01 |    0.03 |      - |         - |          NA |
| DoubleOnly_StudentQuantile        |    402.32 ns |   181.460 ns |   9.946 ns |  1.78 |    0.04 |      - |         - |          NA |
| Exact_StudentQuantile             |  4,348.93 ns | 1,684.538 ns |  92.335 ns | 19.20 |    0.37 |      - |         - |          NA |
| MathNet_StudentQuantile           |  3,575.98 ns |   842.229 ns |  46.165 ns | 15.79 |    0.20 | 0.0038 |     112 B |          NA |
| MetaNumerics_StudentQuantile      |    818.19 ns |    12.228 ns |   0.670 ns |  3.61 |    0.02 | 0.0172 |     288 B |          NA |
| DoubleOnly_FisherCdf_Two          |     19.31 ns |     1.542 ns |   0.085 ns |  0.09 |    0.00 |      - |         - |          NA |
| Exact_FisherCdf_Two               |    452.54 ns |    29.114 ns |   1.596 ns |  2.00 |    0.01 |      - |         - |          NA |
| MathNet_FisherCdf_Two             |     77.02 ns |    21.889 ns |   1.200 ns |  0.34 |    0.00 |      - |         - |          NA |
| MetaNumerics_FisherCdf_Two        |     82.32 ns |    19.788 ns |   1.085 ns |  0.36 |    0.00 |      - |         - |          NA |
| DoubleOnly_FisherQuantile_Two     |    159.31 ns |    12.014 ns |   0.659 ns |  0.70 |    0.00 |      - |         - |          NA |
| Exact_FisherQuantile_Two          |  1,635.77 ns |   126.152 ns |   6.915 ns |  7.22 |    0.05 |      - |         - |          NA |
| MathNet_FisherQuantile_Two        |  1,517.49 ns |    71.725 ns |   3.932 ns |  6.70 |    0.04 | 0.0057 |     104 B |          NA |
| MetaNumerics_FisherQuantile_Two   |    221.79 ns |    13.313 ns |   0.730 ns |  0.98 |    0.01 |      - |         - |          NA |
| DoubleOnly_FisherCdf_Underflowed  |     38.65 ns |     5.608 ns |   0.307 ns |  0.17 |    0.00 |      - |         - |          NA |
| Exact_FisherCdf_Underflowed       |     94.24 ns |     7.338 ns |   0.402 ns |  0.42 |    0.00 |      - |         - |          NA |
| DoubleOnly_FisherSf_Underflowed   |     39.04 ns |     1.487 ns |   0.081 ns |  0.17 |    0.00 |      - |         - |          NA |
| Exact_FisherSf_Underflowed        |     95.23 ns |     4.639 ns |   0.254 ns |  0.42 |    0.00 |      - |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlmNegativeBinomialBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | SampleSize | Mean        | Error       | StdDev   | Gen0     | Gen1     | Gen2     | Allocated  |
|------- |----------- |------------:|------------:|---------:|---------:|---------:|---------:|-----------:|
| **Fit**    | **1000**       |    **148.2 μs** |    **71.86 μs** |  **3.94 μs** |   **3.4180** |   **0.2441** |        **-** |   **58.23 KB** |
| **Fit**    | **10000**      |  **1,675.5 μs** |   **167.65 μs** |  **9.19 μs** |  **99.6094** |  **99.6094** |  **99.6094** |  **550.45 KB** |
| **Fit**    | **100000**     | **17,321.0 μs** | **1,730.31 μs** | **94.84 μs** | **437.5000** | **437.5000** | **437.5000** | **5473.91 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.KolmogorovDurbinBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.32GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | SampleSize | Mean       | Error       | StdDev    | Gen0    | Gen1    | Gen2    | Allocated |
|----------- |----------- |-----------:|------------:|----------:|--------:|--------:|--------:|----------:|
| **Asymptotic** | **100**        |   **4.399 μs** |   **0.7034 μs** | **0.0386 μs** |  **0.2823** |       **-** |       **-** |   **4.73 KB** |
| **Asymptotic** | **280**        |  **55.276 μs** |  **10.5067 μs** | **0.5759 μs** |  **1.4648** |       **-** |       **-** |   **24.7 KB** |
| **Asymptotic** | **20000**      | **690.272 μs** | **114.2510 μs** | **6.2625 μs** | **99.6094** | **99.6094** | **99.6094** | **352.74 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.KsAutoBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.39GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method            | SampleSize | Mean        | Error      | StdDev   | Ratio | Gen0   | Allocated | Alloc Ratio |
|------------------ |----------- |------------:|-----------:|---------:|------:|-------:|----------:|------------:|
| **Before_Asymptotic** | **1000**       |    **12.25 μs** |   **1.709 μs** | **0.094 μs** |  **1.00** | **0.9613** |  **15.73 KB** |        **1.00** |
| After_Auto        | 1000       |    14.42 μs |   1.678 μs | 0.092 μs |  1.18 | 0.9460 |  15.67 KB |        1.00 |
|                   |            |             |            |          |       |        |           |             |
| **Before_Asymptotic** | **10000**      | **1,264.74 μs** |  **57.636 μs** | **3.159 μs** |  **1.00** | **7.8125** |  **156.3 KB** |        **1.00** |
| After_Auto        | 10000      |   990.42 μs | 143.555 μs | 7.869 μs |  0.78 | 7.8125 |  156.3 KB |        1.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.KsExactTableBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.45GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method        | Shape    | Mean        | Error     | StdDev   | Gen0   | Allocated |
|-------------- |--------- |------------:|----------:|---------:|-------:|----------:|
| **TwoSidedExact** | **999x1001** | **2,072.05 μs** | **76.920 μs** | **4.216 μs** |      **-** |  **39.27 KB** |
| **TwoSidedExact** | **99x101**   |    **30.75 μs** |  **2.250 μs** | **0.123 μs** | **0.2441** |   **4.12 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.LeastSquaresRoutingBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.25GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method            | Regressors | Mean          | Error        | StdDev       | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated   | Alloc Ratio |
|------------------ |----------- |--------------:|-------------:|-------------:|------:|--------:|----------:|----------:|----------:|------------:|------------:|
| **Lodestar_Estimate** | **4**          |      **93.97 μs** |     **15.74 μs** |     **0.863 μs** |  **1.00** |    **0.01** |   **49.9268** |   **49.9268** |   **49.9268** |   **188.24 KB** |        **1.00** |
| Lodestar_Fit      | 4          |     118.68 μs |     27.12 μs |     1.487 μs |  1.26 |    0.02 |    1.9531 |    0.1221 |         - |    33.18 KB |        0.18 |
| MathNet_Qr        | 4          |     358.29 μs |     30.60 μs |     1.677 μs |  3.81 |    0.03 |  190.4297 |  190.4297 |  190.4297 |   705.82 KB |        3.75 |
|                   |            |               |              |              |       |         |           |           |           |             |             |
| **Lodestar_Estimate** | **250**        |  **34,809.18 μs** |  **4,893.23 μs** |   **268.215 μs** |  **1.00** |    **0.01** |  **333.3333** |  **333.3333** |  **333.3333** |  **8865.59 KB** |        **1.00** |
| Lodestar_Fit      | 250        | 157,448.37 μs | 74,935.09 μs | 4,107.445 μs |  4.52 |    0.11 |         - |         - |         - |  3500.93 KB |        0.39 |
| MathNet_Qr        | 250        | 316,425.12 μs | 32,685.12 μs | 1,791.582 μs |  9.09 |    0.08 | 1000.0000 | 1000.0000 | 1000.0000 | 32694.59 KB |        3.69 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.MannWhitneyExactBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.16GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | Shape   | Mean     | Error     | StdDev   | Gen0      | Gen1      | Gen2      | Allocated |
|------- |-------- |---------:|----------:|---------:|----------:|----------:|----------:|----------:|
| **Exact**  | **141x141** | **407.3 ms** | **720.35 ms** | **39.49 ms** | **1000.0000** | **1000.0000** | **1000.0000** |  **43.23 MB** |
| **Exact**  | **8x2500**  | **242.2 ms** |  **16.55 ms** |  **0.91 ms** |  **500.0000** |  **500.0000** |  **500.0000** |    **2.9 MB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.MetaNumericsStatsBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                         | SampleSize | Mean            | Error          | StdDev        | Ratio  | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------- |----------- |----------------:|---------------:|--------------:|-------:|--------:|-------:|----------:|------------:|
| **Lodestar_StudentT**              | **100**        |     **2,669.40 ns** |     **182.694 ns** |     **10.014 ns** |   **1.00** |    **0.00** | **0.0038** |      **64 B** |        **1.00** |
| MetaNumerics_StudentT          | 100        |     1,480.08 ns |      13.068 ns |      0.716 ns |   0.55 |    0.00 | 0.0057 |     104 B |        1.62 |
| Lodestar_MannWhitney           | 100        |     1,156.89 ns |      20.877 ns |      1.144 ns |   0.43 |    0.00 |      - |         - |        0.00 |
| MetaNumerics_MannWhitney       | 100        |     1,879.71 ns |     101.338 ns |      5.555 ns |   0.70 |    0.00 | 0.0687 |    1176 B |       18.38 |
| Lodestar_KruskalWallis         | 100        |     3,515.89 ns |     311.559 ns |     17.078 ns |   1.32 |    0.01 |      - |      32 B |        0.50 |
| MetaNumerics_KruskalWallis     | 100        |     4,603.50 ns |     245.051 ns |     13.432 ns |   1.72 |    0.01 | 0.1068 |    1896 B |       29.62 |
| Lodestar_KolmogorovSmirnov     | 100        |     1,201.06 ns |      52.152 ns |      2.859 ns |   0.45 |    0.00 | 0.0973 |    1648 B |       25.75 |
| MetaNumerics_KolmogorovSmirnov | 100        |     1,858.31 ns |     248.433 ns |     13.617 ns |   0.70 |    0.00 | 0.0687 |    1168 B |       18.25 |
| Lodestar_OneWayAnova           | 100        |       839.55 ns |     280.855 ns |     15.395 ns |   0.31 |    0.01 | 0.0019 |      32 B |        0.50 |
| MetaNumerics_OneWayAnova       | 100        |     1,994.60 ns |     126.227 ns |      6.919 ns |   0.75 |    0.00 | 0.0420 |     744 B |       11.62 |
| Lodestar_Wilcoxon              | 100        |       616.85 ns |      40.780 ns |      2.235 ns |   0.23 |    0.00 | 0.0505 |     856 B |       13.38 |
| MetaNumerics_Wilcoxon          | 100        |       516.36 ns |     121.687 ns |      6.670 ns |   0.19 |    0.00 | 0.0582 |     976 B |       15.25 |
| Lodestar_FisherExact           | 100        |       236.61 ns |       5.013 ns |      0.275 ns |   0.09 |    0.00 |      - |         - |        0.00 |
| MetaNumerics_FisherExact       | 100        |       806.78 ns |     426.212 ns |     23.362 ns |   0.30 |    0.01 | 0.0563 |     944 B |       14.75 |
| Lodestar_ChiSquare             | 100        |        61.44 ns |      13.303 ns |      0.729 ns |   0.02 |    0.00 | 0.0100 |     168 B |        2.62 |
| MetaNumerics_ChiSquare         | 100        |       364.83 ns |     273.706 ns |     15.003 ns |   0.14 |    0.00 | 0.0577 |     968 B |       15.12 |
|                                |            |                 |                |               |        |         |        |           |             |
| **Lodestar_StudentT**              | **10000**      |    **25,432.09 ns** |   **1,770.106 ns** |     **97.025 ns** |  **1.000** |    **0.00** |      **-** |      **64 B** |        **1.00** |
| MetaNumerics_StudentT          | 10000      |   125,959.61 ns |  30,687.048 ns |  1,682.061 ns |  4.953 |    0.06 |      - |     104 B |        1.62 |
| Lodestar_MannWhitney           | 10000      |   220,916.97 ns |  18,439.886 ns |  1,010.752 ns |  8.687 |    0.04 |      - |         - |        0.00 |
| MetaNumerics_MannWhitney       | 10000      | 1,351,093.77 ns | 107,314.157 ns |  5,882.251 ns | 53.126 |    0.27 | 3.9063 |   80376 B |    1,255.88 |
| Lodestar_KruskalWallis         | 10000      |   628,569.22 ns | 182,309.940 ns |  9,993.023 ns | 24.716 |    0.35 |      - |      32 B |        0.50 |
| MetaNumerics_KruskalWallis     | 10000      | 2,457,906.87 ns | 329,860.481 ns | 18,080.766 ns | 96.647 |    0.69 | 3.9063 |  120696 B |    1,885.88 |
| Lodestar_KolmogorovSmirnov     | 10000      | 1,016,103.83 ns | 141,822.317 ns |  7,773.760 ns | 39.954 |    0.30 | 7.8125 |  160048 B |    2,500.75 |
| MetaNumerics_KolmogorovSmirnov | 10000      | 1,425,125.37 ns | 349,784.811 ns | 19,172.886 ns | 56.037 |    0.68 | 3.9063 |   80368 B |    1,255.75 |
| Lodestar_OneWayAnova           | 10000      |    41,273.92 ns |   8,551.800 ns |    468.753 ns |  1.623 |    0.02 |      - |      32 B |        0.50 |
| MetaNumerics_OneWayAnova       | 10000      |   187,573.04 ns |  11,520.425 ns |    631.473 ns |  7.376 |    0.03 |      - |     744 B |       11.62 |
| Lodestar_Wilcoxon              | 10000      |   100,938.34 ns |  15,997.262 ns |    876.864 ns |  3.969 |    0.03 | 4.7607 |   80056 B |    1,250.88 |
| MetaNumerics_Wilcoxon          | 10000      |   181,686.65 ns |  55,038.036 ns |  3,016.820 ns |  7.144 |    0.11 | 4.6387 |   80176 B |    1,252.75 |
| Lodestar_FisherExact           | 10000      |       237.51 ns |      12.704 ns |      0.696 ns |  0.009 |    0.00 |      - |         - |        0.00 |
| MetaNumerics_FisherExact       | 10000      |       798.57 ns |      91.849 ns |      5.035 ns |  0.031 |    0.00 | 0.0563 |     944 B |       14.75 |
| Lodestar_ChiSquare             | 10000      |        59.04 ns |       4.771 ns |      0.262 ns |  0.002 |    0.00 | 0.0100 |     168 B |        2.62 |
| MetaNumerics_ChiSquare         | 10000      |       363.78 ns |      14.419 ns |      0.790 ns |  0.014 |    0.00 | 0.0577 |     968 B |       15.12 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.VarianceAndFitBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.43GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                   | GroupSize | Mean         | Error         | StdDev       | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------------------- |---------- |-------------:|--------------:|-------------:|------:|--------:|--------:|-------:|----------:|------------:|
| **Lodestar_Levene**          | **100**       |   **1,364.2 ns** |     **261.75 ns** |     **14.35 ns** |  **1.00** |    **0.01** |  **0.3014** | **0.0019** |    **5072 B** |       **1.000** |
| Accord_Levene            | 100       |   1,874.4 ns |      71.68 ns |      3.93 ns |  1.37 |    0.01 |  0.3262 |      - |    5480 B |       1.080 |
| Lodestar_Bartlett        | 100       |     267.7 ns |      46.24 ns |      2.53 ns |  0.20 |    0.00 |  0.0048 |      - |      80 B |       0.016 |
| Accord_Bartlett          | 100       |     494.3 ns |      25.66 ns |      1.41 ns |  0.36 |    0.00 |  0.0095 |      - |     168 B |       0.033 |
| Lodestar_Binomial        | 100       |     477.3 ns |      13.79 ns |      0.76 ns |  0.35 |    0.00 |  0.0029 |      - |      48 B |       0.009 |
| Accord_Binomial          | 100       |   2,236.1 ns |      78.06 ns |      4.28 ns |  1.64 |    0.02 |  0.1297 |      - |    2216 B |       0.437 |
| Lodestar_AndersonDarling | 100       |   4,842.4 ns |     307.70 ns |     16.87 ns |  3.55 |    0.03 |  0.0534 |      - |    1000 B |       0.197 |
| Accord_AndersonDarling   | 100       |   3,428.9 ns |     353.10 ns |     19.35 ns |  2.51 |    0.03 |  0.0648 |      - |    1096 B |       0.216 |
| Lodestar_ClopperPearson  | 100       |   2,822.9 ns |      87.32 ns |      4.79 ns |  2.07 |    0.02 |       - |      - |      48 B |       0.009 |
|                          |           |              |               |              |       |         |         |        |           |             |
| **Lodestar_Levene**          | **10000**     | **145,794.6 ns** | **278,426.66 ns** | **15,261.50 ns** | **1.007** |    **0.13** | **28.5645** |      **-** |  **480272 B** |       **1.000** |
| Accord_Levene            | 10000     | 845,515.6 ns |  58,001.04 ns |  3,179.23 ns | 5.840 |    0.50 | 28.3203 | 6.8359 |  480680 B |       1.001 |
| Lodestar_Bartlett        | 10000     |  26,814.3 ns |   1,074.82 ns |     58.91 ns | 0.185 |    0.02 |       - |      - |      80 B |       0.000 |
| Accord_Bartlett          | 10000     |  53,488.5 ns |   1,275.27 ns |     69.90 ns | 0.369 |    0.03 |       - |      - |     168 B |       0.000 |
| Lodestar_Binomial        | 10000     |     628.0 ns |     261.61 ns |     14.34 ns | 0.004 |    0.00 |  0.0029 |      - |      48 B |       0.000 |
| Accord_Binomial          | 10000     | 463,732.4 ns |  82,262.61 ns |  4,509.09 ns | 3.203 |    0.28 | 11.7188 |      - |  200216 B |       0.417 |
| Lodestar_AndersonDarling | 10000     | 879,609.2 ns |  45,933.08 ns |  2,517.75 ns | 6.075 |    0.52 |  3.9063 |      - |   80200 B |       0.167 |
| Accord_AndersonDarling   | 10000     |           NA |            NA |           NA |     ? |       ? |      NA |     NA |        NA |           ? |
| Lodestar_ClopperPearson  | 10000     |   7,599.9 ns |     252.62 ns |     13.85 ns | 0.052 |    0.00 |       - |      - |      48 B |       0.000 |

Benchmarks with issues:
  VarianceAndFitBenchmarks.Accord_AndersonDarling: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3) [GroupSize=10000]

<!-- markdownlint-enable MD060 -->

### Lodestar.Survival.Benchmarks.CoxBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.12GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | SampleSize | Covariates | Mean        | Error       | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|------- |----------- |----------- |------------:|------------:|----------:|---------:|---------:|---------:|-----------:|
| **Fit**    | **1000**       | **2**          |    **192.3 μs** |     **6.03 μs** |   **0.33 μs** |   **8.5449** |   **0.9766** |        **-** |  **140.32 KB** |
| **Fit**    | **1000**       | **8**          |  **1,238.9 μs** |   **388.88 μs** |  **21.32 μs** |  **11.7188** |   **1.9531** |        **-** |  **201.32 KB** |
| **Fit**    | **10000**      | **2**          |  **3,601.4 μs** |   **426.03 μs** |  **23.35 μs** | **164.0625** | **164.0625** | **164.0625** | **1248.56 KB** |
| **Fit**    | **10000**      | **8**          | **11,270.6 μs** | **5,493.49 μs** | **301.12 μs** | **281.2500** | **265.6250** | **250.0000** | **1738.04 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Survival.Benchmarks.SurvivalBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.23GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method              | SampleSize | DistinctPercent | Mean          | Error        | StdDev      | Ratio | RatioSD | Gen0      | Gen1      | Gen2     | Allocated  | Alloc Ratio |
|-------------------- |----------- |---------------- |--------------:|-------------:|------------:|------:|--------:|----------:|----------:|---------:|-----------:|------------:|
| **KaplanMeierEstimate** | **1000**       | **4**               |      **8.932 μs** |     **7.160 μs** |   **0.3925 μs** |  **1.00** |    **0.05** |    **0.9766** |    **0.0153** |        **-** |   **15.98 KB** |        **1.00** |
| NelsonAalenEstimate | 1000       | 4               |      8.124 μs |     2.208 μs |   0.1210 μs |  0.91 |    0.04 |    0.9308 |    0.0153 |        - |   15.27 KB |        0.96 |
| LogRankTest         | 1000       | 4               |     12.012 μs |     1.048 μs |   0.0575 μs |  1.35 |    0.05 |    1.6327 |    0.1373 |        - |    26.8 KB |        1.68 |
|                     |            |                 |               |              |             |       |         |           |           |          |            |             |
| **KaplanMeierEstimate** | **1000**       | **100**             |     **33.121 μs** |    **15.293 μs** |   **0.8382 μs** |  **1.00** |    **0.03** |    **4.3945** |    **0.4883** |        **-** |      **72 KB** |        **1.00** |
| NelsonAalenEstimate | 1000       | 100             |     12.748 μs |     2.292 μs |   0.1256 μs |  0.39 |    0.01 |    3.7994 |    0.4120 |        - |    62.2 KB |        0.86 |
| LogRankTest         | 1000       | 100             |     25.710 μs |     9.119 μs |   0.4998 μs |  0.78 |    0.02 |    3.0212 |    0.3662 |        - |   49.54 KB |        0.69 |
|                     |            |                 |               |              |             |       |         |           |           |          |            |             |
| **KaplanMeierEstimate** | **100000**     | **4**               |  **5,862.941 μs** |   **589.284 μs** |  **32.3007 μs** |  **1.00** |    **0.01** |  **335.9375** |  **320.3125** | **320.3125** | **1517.82 KB** |        **1.00** |
| NelsonAalenEstimate | 100000     | 4               |  5,861.442 μs |   604.187 μs |  33.1175 μs |  1.00 |    0.01 |  335.9375 |  320.3125 | 320.3125 | 1455.23 KB |        0.96 |
| LogRankTest         | 100000     | 4               |  6,547.433 μs | 1,289.899 μs |  70.7037 μs |  1.12 |    0.01 |  507.8125 |  500.0000 | 500.0000 | 2598.63 KB |        1.71 |
|                     |            |                 |               |              |             |       |         |           |           |          |            |             |
| **KaplanMeierEstimate** | **100000**     | **100**             | **10,017.198 μs** | **6,978.871 μs** | **382.5355 μs** |  **1.00** |    **0.05** | **1078.1250** | **1062.5000** | **921.8750** | **6649.66 KB** |        **1.00** |
| NelsonAalenEstimate | 100000     | 100             |  8,867.612 μs |   380.182 μs |  20.8391 μs |  0.89 |    0.03 |  890.6250 |  859.3750 | 734.3750 |    5660 KB |        0.85 |
| LogRankTest         | 100000     | 100             | 11,236.106 μs |   168.481 μs |   9.2350 μs |  1.12 |    0.04 |  531.2500 |  531.2500 | 531.2500 | 4916.18 KB |        0.74 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.AddedTokenScanBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.30GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                  | Mean     | Error    | StdDev   | Gen0      | Allocated |
|------------------------ |---------:|---------:|---------:|----------:|----------:|
| ChatTemplate            | 60.52 ms | 9.196 ms | 0.504 ms | 2000.0000 |   33.3 MB |
| ProseWithoutAddedTokens | 51.04 ms | 7.070 ms | 0.388 ms | 1700.0000 |  28.47 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.AgglomerativeIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.47GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                 | Rows | Method   | Mean           | Error         | StdDev       | Ratio  | RatioSD | Gen0       | Gen1       | Gen2      | Allocated    | Alloc Ratio |
|----------------------- |----- |--------- |---------------:|--------------:|-------------:|-------:|--------:|-----------:|-----------:|----------:|-------------:|------------:|
| **Lodestar_Fit**           | **500**  | **average**  |     **1,140.1 μs** |      **73.72 μs** |      **4.04 μs** |   **1.00** |    **0.00** |   **248.0469** |   **248.0469** |  **248.0469** |   **1022.47 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | average  |    49,064.3 μs |   3,490.62 μs |    191.33 μs |  43.04 |    0.20 |  3909.0909 |  1636.3636 | 1000.0000 |  59880.62 KB |       58.56 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **500**  | **complete** |     **1,037.7 μs** |      **55.12 μs** |      **3.02 μs** |   **1.00** |    **0.00** |   **248.0469** |   **248.0469** |  **248.0469** |   **1022.32 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | complete |    49,534.7 μs |  13,761.34 μs |    754.31 μs |  47.74 |    0.64 |  5100.0000 |  1800.0000 |  800.0000 |  83111.24 KB |       81.30 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **500**  | **single**   |       **376.3 μs** |      **50.19 μs** |      **2.75 μs** |   **1.00** |    **0.01** |     **1.4648** |          **-** |         **-** |     **30.34 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | single   |    71,658.2 μs |   4,300.48 μs |    235.72 μs | 190.44 |    1.32 |  4875.0000 |  1875.0000 |  875.0000 |  81289.54 KB |    2,678.95 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **500**  | **ward**     |     **1,361.8 μs** |     **140.87 μs** |      **7.72 μs** |   **1.00** |    **0.01** |   **248.0469** |   **248.0469** |  **248.0469** |   **1022.32 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | ward     |    44,149.7 μs |  24,947.02 μs |  1,367.43 μs |  32.42 |    0.88 |  3923.0769 |  1846.1538 |  923.0769 |  64190.83 KB |       62.79 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **average**  |     **8,473.2 μs** |   **2,072.98 μs** |    **113.63 μs** |   **1.00** |    **0.02** |   **500.0000** |   **500.0000** |  **500.0000** |   **8924.96 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | average  |   777,364.6 μs |  40,883.47 μs |  2,240.96 μs |  91.76 |    1.08 | 35000.0000 | 10000.0000 | 4000.0000 | 537148.09 KB |       60.18 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **complete** |     **7,290.8 μs** |     **721.78 μs** |     **39.56 μs** |   **1.00** |    **0.01** |   **507.8125** |   **500.0000** |  **500.0000** |   **8924.82 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | complete |   991,091.9 μs |  51,138.47 μs |  2,803.07 μs | 135.94 |    0.72 | 48000.0000 | 12000.0000 | 4000.0000 | 747351.15 KB |       83.74 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **single**   |     **3,469.1 μs** |     **626.25 μs** |     **34.33 μs** |   **1.00** |    **0.01** |     **3.9063** |          **-** |         **-** |     **89.91 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | single   | 1,680,122.5 μs | 260,572.92 μs | 14,282.88 μs | 484.34 |    5.46 | 47000.0000 | 12000.0000 | 4000.0000 | 732671.79 KB |    8,148.58 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **ward**     |    **10,261.4 μs** |     **431.37 μs** |     **23.64 μs** |   **1.00** |    **0.00** |   **500.0000** |   **500.0000** |  **500.0000** |   **8924.82 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | ward     |   743,098.2 μs |  66,897.80 μs |  3,666.89 μs |  72.42 |    0.34 | 38000.0000 | 11000.0000 | 4000.0000 | 573616.45 KB |       64.27 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ArtifactLoadOnlyBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method           | Mean     | Error     | StdDev   | Gen0      | Gen1      | Gen2     | Allocated |
|----------------- |---------:|----------:|---------:|----------:|----------:|---------:|----------:|
| CountLoadAsync2M | 14.73 ms |  3.836 ms | 0.210 ms |  750.0000 |  687.5000 | 343.7500 |  21.53 MB |
| CountLoadAsync4M | 29.23 ms | 19.376 ms | 1.062 ms | 1437.5000 | 1406.2500 | 625.0000 |  43.93 MB |
| CountLoad4M      | 28.33 ms |  3.847 ms | 0.211 ms | 1593.7500 | 1562.5000 | 750.0000 |  43.92 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ArtifactTimeBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.41GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                | Mean          | Error         | StdDev       | Gen0      | Gen1      | Gen2     | Allocated   |
|---------------------- |--------------:|--------------:|-------------:|----------:|----------:|---------:|------------:|
| CountFitLongDocuments | 103,976.73 μs | 60,373.515 μs | 3,309.276 μs |  200.0000 |  200.0000 | 200.0000 | 54334.33 KB |
| CountSave240K         |     221.26 μs |     16.555 μs |     0.907 μs |    9.7656 |    3.4180 |   3.1738 |   504.66 KB |
| CountSaveAsync240K    |     240.16 μs |     82.969 μs |     4.548 μs |   12.9395 |    6.3477 |   6.3477 |   739.44 KB |
| TfidfSave45K          |      25.08 μs |      9.290 μs |     0.509 μs |    8.3618 |    1.6479 |        - |   137.13 KB |
| TfidfSaveAsync45K     |      26.54 μs |      4.018 μs |     0.220 μs |   11.1084 |         - |        - |   181.88 KB |
| IndexSave942K         |     130.65 μs |     22.138 μs |     1.213 μs |    7.5684 |    1.2207 |   0.9766 |    243.5 KB |
| IndexSaveAsync942K    |     133.97 μs |     45.079 μs |     2.471 μs |    7.8125 |    0.9766 |   0.9766 |   243.62 KB |
| CountLoadAsync2M      |  15,012.86 μs | 17,549.788 μs |   961.963 μs |  593.7500 |  562.5000 | 187.5000 | 22048.72 KB |
| CountLoadAsync4M      |  28,892.50 μs | 12,474.584 μs |   683.774 μs | 1250.0000 | 1187.5000 | 406.2500 | 44984.22 KB |
| CountLoad4M           |  29,130.16 μs |  4,853.306 μs |   266.026 μs | 1250.0000 | 1218.7500 | 406.2500 | 44976.78 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.AsyncArtifactBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.25GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                 | Mean          | Error         | StdDev     | Gen0      | Gen1      | Gen2     | Allocated   |
|----------------------- |--------------:|--------------:|-----------:|----------:|----------:|---------:|------------:|
| TfidfSaveAsyncSmall    |      7.876 μs |    11.1699 μs |  0.6123 μs |    1.6785 |    0.0916 |        - |    27.43 KB |
| CountSaveAsyncWide     |    287.721 μs |    65.4583 μs |  3.5880 μs |   36.1328 |   29.7852 |  29.7852 |   740.11 KB |
| HashingLoadUndeclared  |      2.702 μs |     0.4942 μs |  0.0271 μs |    5.1003 |         - |        - |    83.87 KB |
| TfidfLoadUndeclared    |     15.049 μs |     0.9119 μs |  0.0500 μs |    7.4310 |    0.8240 |        - |   121.83 KB |
| CountLoadUndeclared24K |     71.107 μs |    14.4409 μs |  0.7916 μs |   16.1133 |    3.1738 |        - |   264.67 KB |
| CountLoadUndeclared78K |    543.363 μs |   492.3651 μs | 26.9882 μs |   38.0859 |   37.1094 |   8.7891 |   656.34 KB |
| CountLoadUndeclared1M  |  6,452.236 μs | 1,107.3872 μs | 60.6996 μs |  554.6875 |  546.8750 | 335.9375 | 10793.81 KB |
| CountSaveAsync1M       |  1,244.147 μs |   366.1876 μs | 20.0720 μs |  125.0000 |  117.1875 | 117.1875 |  3161.99 KB |
| IndexSaveAsyncLongHead |  1,753.352 μs |   522.1464 μs | 28.6206 μs |   95.7031 |   89.8438 |  89.8438 |  2124.32 KB |
| CountLoadUndeclared2M  | 11,477.103 μs | 1,458.6462 μs | 79.9533 μs | 1046.8750 | 1031.2500 | 625.0000 | 22044.92 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BertNormalizerBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.20GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | Text     | Lowercase | Mean     | Error     | StdDev   | Gen0      | Allocated |
|------- |--------- |---------- |---------:|----------:|---------:|----------:|----------:|
| **Encode** | **Ascii**    | **False**     | **21.70 ms** |  **5.557 ms** | **0.305 ms** |  **718.7500** |   **11.7 MB** |
| **Encode** | **Ascii**    | **True**      | **21.60 ms** | **10.081 ms** | **0.553 ms** |  **718.7500** |   **11.7 MB** |
| **Encode** | **Accented** | **False**     | **19.06 ms** |  **2.308 ms** | **0.126 ms** |  **718.7500** |  **11.69 MB** |
| **Encode** | **Accented** | **True**      | **26.12 ms** |  **2.452 ms** | **0.134 ms** | **1250.0000** |  **20.38 MB** |
| **Encode** | **Cjk**      | **False**     | **21.77 ms** | **14.112 ms** | **0.774 ms** | **1343.7500** |  **21.55 MB** |
| **Encode** | **Cjk**      | **True**      | **31.94 ms** | **16.674 ms** | **0.914 ms** | **1500.0000** |  **24.48 MB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BkTreeNearestBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.03GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | Count | Mean     | Error     | StdDev   | Ratio | Gen0      | Gen1      | Gen2      | Allocated   | Alloc Ratio |
|------------ |------ |---------:|----------:|---------:|------:|----------:|----------:|----------:|------------:|------------:|
| **FullScan**    | **10**    | **55.22 ms** |  **3.274 ms** | **0.179 ms** |  **1.00** | **1888.8889** | **1888.8889** | **1888.8889** |  **9385.87 KB** |       **1.000** |
| TreeNearest | 10    | 31.84 ms |  1.354 ms | 0.074 ms |  0.58 |         - |         - |         - |    29.53 KB |       0.003 |
|             |       |          |           |          |       |           |           |           |             |             |
| **FullScan**    | **2000**  | **55.23 ms** |  **0.906 ms** | **0.050 ms** |  **1.00** | **1900.0000** | **1900.0000** | **1900.0000** | **10008.96 KB** |        **1.00** |
| TreeNearest | 2000  | 50.61 ms | 10.162 ms | 0.557 ms |  0.92 |         - |         - |         - |  1273.28 KB |        0.13 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.Bm25Benchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.49GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                 | Documents | Mean            | Error            | StdDev          | Ratio    | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|----------------------- |---------- |----------------:|-----------------:|----------------:|---------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| **LodestarQuery**          | **1000**      |        **884.9 ns** |         **18.14 ns** |         **0.99 ns** |     **1.00** |    **0.00** |    **0.0248** |         **-** |         **-** |      **424 B** |        **1.00** |
| LodestarQueryMultiTerm | 1000      |      1,310.3 ns |        245.99 ns |        13.48 ns |     1.48 |    0.01 |    0.0248 |         - |         - |      424 B |        1.00 |
| LuceneQuery            | 1000      |      1,519.7 ns |         99.94 ns |         5.48 ns |     1.72 |    0.01 |    0.1698 |         - |         - |     2840 B |        6.70 |
| LodestarFromText       | 1000      |  2,179,049.9 ns |  1,768,933.50 ns |    96,961.21 ns | 2,462.50 |   94.92 |  917.9688 |  890.6250 |  886.7188 |  3723467 B |    8,781.76 |
| LuceneFromText         | 1000      |  4,598,201.0 ns |    154,872.03 ns |     8,489.06 ns | 5,196.33 |    9.72 |   93.7500 |   31.2500 |         - |  1617439 B |    3,814.71 |
|                        |           |                 |                  |                 |          |         |           |           |           |            |             |
| **LodestarQuery**          | **20000**     |     **11,995.2 ns** |      **8,877.45 ns** |       **486.60 ns** |     **1.00** |    **0.05** |    **0.0153** |         **-** |         **-** |      **424 B** |        **1.00** |
| LodestarQueryMultiTerm | 20000     |     19,283.1 ns |      2,223.39 ns |       121.87 ns |     1.61 |    0.06 |         - |         - |         - |      424 B |        1.00 |
| LuceneQuery            | 20000     |      9,397.2 ns |        301.15 ns |        16.51 ns |     0.78 |    0.03 |    0.2136 |         - |         - |     3808 B |        8.98 |
| LodestarFromText       | 20000     | 42,270,760.5 ns |  9,242,872.42 ns |   506,633.03 ns | 3,527.93 |  131.57 | 1923.0769 | 1846.1538 | 1846.1538 | 61667076 B |  145,441.22 |
| LuceneFromText         | 20000     | 98,993,766.6 ns | 25,772,720.99 ns | 1,412,689.81 ns | 8,262.04 |  313.08 | 1600.0000 | 1000.0000 |  200.0000 | 26298522 B |   62,024.82 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ClassificationReportBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.31GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | Classes | Mean         | Error        | StdDev    | Gen0   | Gen1   | Allocated |
|------- |-------- |-------------:|-------------:|----------:|-------:|-------:|----------:|
| **Report** | **10**      |     **271.7 ns** |     **26.81 ns** |   **1.47 ns** | **0.1016** |      **-** |   **1.66 KB** |
| **Report** | **1000**    | **127,350.9 ns** | **14,835.87 ns** | **813.20 ns** | **7.3242** | **1.7090** | **121.55 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ClassifierCurveBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.29GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method          | Mean      | Error     | StdDev    | Gen0      | Gen1      | Gen2      | Allocated |
|---------------- |----------:|----------:|----------:|----------:|----------:|----------:|----------:|
| Roc             | 107.99 ms | 189.08 ms | 10.364 ms |  800.0000 |  800.0000 |  800.0000 |  53.79 MB |
| PrecisionRecall |  95.92 ms |  11.42 ms |  0.626 ms | 1000.0000 | 1000.0000 | 1000.0000 |  68.66 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ClusteringAgreementBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                         | Clusters | Mean       | Error      | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|------------------------------- |--------- |-----------:|-----------:|----------:|---------:|---------:|---------:|-----------:|
| **AdjustedRandScore**              | **10**       |   **1.256 ms** |  **0.0699 ms** | **0.0038 ms** |        **-** |        **-** |        **-** |   **12.06 KB** |
| MutualInformationScore         | 10       |   1.256 ms |  0.1918 ms | 0.0105 ms |        - |        - |        - |   12.06 KB |
| AdjustedMutualInformationScore | 10       |  13.044 ms |  0.7950 ms | 0.0436 ms | 234.3750 | 234.3750 | 234.3750 |    1031 KB |
| **AdjustedRandScore**              | **100**      |   **1.821 ms** |  **0.5293 ms** | **0.0290 ms** | **212.8906** | **199.2188** | **199.2188** |  **937.63 KB** |
| MutualInformationScore         | 100      |   2.028 ms |  0.3173 ms | 0.0174 ms | 210.9375 | 199.2188 | 199.2188 |  937.54 KB |
| AdjustedMutualInformationScore | 100      | 113.559 ms | 60.1932 ms | 3.2994 ms | 250.0000 | 250.0000 | 250.0000 | 1744.55 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DamerauLevenshteinBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.25GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method              | Length | Mean           | Error          | StdDev       | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------- |------- |---------------:|---------------:|-------------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar**            | **12**     |       **426.2 ns** |       **276.1 ns** |     **15.13 ns** |  **1.00** |    **0.04** |   **0.0501** |        **-** |        **-** |     **840 B** |        **1.00** |
| F23StringSimilarity | 12     |     1,029.8 ns |     2,145.8 ns |    117.62 ns |  2.42 |    0.25 |   0.0896 |        - |        - |    1520 B |        1.81 |
|                     |        |                |                |              |       |         |          |          |          |           |             |
| **Lodestar**            | **120**    |    **30,955.5 ns** |    **12,037.7 ns** |    **659.83 ns** |  **1.00** |    **0.03** |   **0.1221** |        **-** |        **-** |    **2128 B** |        **1.00** |
| F23StringSimilarity | 120    |    81,204.0 ns |    11,194.6 ns |    613.62 ns |  2.62 |    0.05 |   3.5400 |        - |        - |   61064 B |       28.70 |
|                     |        |                |                |              |       |         |          |          |          |           |             |
| **Lodestar**            | **1000**   | **2,492,552.3 ns** | **1,106,324.2 ns** | **60,641.36 ns** |  **1.00** |    **0.03** |        **-** |        **-** |        **-** |    **5648 B** |        **1.00** |
| F23StringSimilarity | 1000   | 7,957,727.5 ns |   782,148.9 ns | 42,872.22 ns |  3.19 |    0.07 | 984.3750 | 984.3750 | 984.3750 | 4018206 B |      711.44 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DbscanDimensionBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.37GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method       | Shape     | Mean        | Error      | StdDev   | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated | Alloc Ratio |
|------------- |---------- |------------:|-----------:|---------:|------:|--------:|-----------:|----------:|----------:|----------:|------------:|
| **Lodestar_Fit** | **10000x8x8** |   **103.66 ms** |  **19.939 ms** | **1.093 ms** |  **1.00** |    **0.01** |  **1800.0000** | **1800.0000** | **1800.0000** |  **29.42 MB** |        **1.00** |
| NumFlat_Fit  | 10000x8x8 | 1,199.07 ms | 102.181 ms | 5.601 ms | 11.57 |    0.11 | 14000.0000 | 8000.0000 | 7000.0000 | 156.31 MB |        5.31 |
|              |           |             |            |          |       |         |            |           |           |           |             |
| **Lodestar_Fit** | **5000x16x8** |    **33.61 ms** |   **2.270 ms** | **0.124 ms** |  **1.00** |    **0.00** |  **1466.6667** | **1466.6667** | **1466.6667** |  **13.96 MB** |        **1.00** |
| NumFlat_Fit  | 5000x16x8 |   417.63 ms |  59.849 ms | 3.281 ms | 12.43 |    0.09 |  5000.0000 | 3000.0000 | 3000.0000 |  59.77 MB |        4.28 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DbscanIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.51GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                   | Shape      | Mean        | Error      | StdDev   | Ratio | RatioSD | Gen0       | Gen1       | Gen2       | Allocated | Alloc Ratio |
|------------------------- |----------- |------------:|-----------:|---------:|------:|--------:|-----------:|-----------:|-----------:|----------:|------------:|
| **Lodestar_Fit**             | **20000x2x10** |   **124.41 ms** |  **31.587 ms** | **1.731 ms** |  **1.00** |    **0.02** |  **1000.0000** |  **1000.0000** |  **1000.0000** | **112.66 MB** |        **1.00** |
| NumFlat_Fit              | 20000x2x10 | 3,570.59 ms |  81.931 ms | 4.491 ms | 28.70 |    0.35 | 38000.0000 | 14000.0000 | 11000.0000 | 531.86 MB |        4.72 |
| Dbscan_CalculateClusters | 20000x2x10 | 2,124.90 ms |  80.505 ms | 4.413 ms | 17.08 |    0.21 | 22000.0000 | 12000.0000 | 10000.0000 |  372.1 MB |        3.30 |
|                          |            |             |            |          |       |         |            |            |            |           |             |
| **Lodestar_Fit**             | **5000x2x5**   |    **13.01 ms** |   **4.152 ms** | **0.228 ms** |  **1.00** |    **0.02** |  **1343.7500** |  **1343.7500** |  **1343.7500** |  **14.16 MB** |        **1.00** |
| NumFlat_Fit              | 5000x2x5   |   251.04 ms | 120.790 ms | 6.621 ms | 19.30 |    0.53 |  5000.0000 |  3500.0000 |  3000.0000 |  66.59 MB |        4.70 |
| Dbscan_CalculateClusters | 5000x2x5   |   145.10 ms |   3.204 ms | 0.176 ms | 11.16 |    0.17 |  3750.0000 |  3750.0000 |  3750.0000 |   40.4 MB |        2.85 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DecompositionBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                                    | Mean      | Error     | StdDev    | Ratio | RatioSD |
|------------------------------------------ |----------:|----------:|----------:|------:|--------:|
| TruncatedSvd_Rank20                       |  7.302 ms | 0.8276 ms | 0.0454 ms |  1.00 |    0.01 |
| Nmf_Rank20                                | 56.057 ms | 2.5014 ms | 0.1371 ms |  7.68 |    0.04 |
| Nmf_Transform                             |  1.715 ms | 0.6197 ms | 0.0340 ms |  0.23 |    0.00 |
| MlNet_ProjectToPrincipalComponents_Rank20 | 11.482 ms | 0.6403 ms | 0.0351 ms |  1.57 |    0.01 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DecompositionWidthBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.21GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                     | Columns | Mean         | Error        | StdDev       | Gen0      | Gen1      | Gen2      | Allocated    |
|--------------------------- |-------- |-------------:|-------------:|-------------:|----------:|----------:|----------:|-------------:|
| **TruncatedSvd_Rank20**        | **500**     |  **11,808.7 μs** |     **783.0 μs** |     **42.92 μs** | **3031.2500** | **3000.0000** | **3000.0000** |  **11691.44 KB** |
| TruncatedSvd_Transform     | 500     |     357.8 μs |     170.2 μs |      9.33 μs |   90.8203 |   90.8203 |   90.8203 |    312.55 KB |
| Nmf_Frobenius_Rank20       | 500     | 117,084.5 μs |  15,380.5 μs |    843.06 μs | 4400.0000 | 4400.0000 | 4400.0000 |  18140.19 KB |
| Nmf_KullbackLeibler_Rank20 | 500     | 138,049.7 μs |  19,372.0 μs |  1,061.85 μs | 4500.0000 | 4500.0000 | 4500.0000 |  18594.33 KB |
| **TruncatedSvd_Rank20**        | **20000**   |  **83,998.7 μs** |  **44,237.3 μs** |  **2,424.80 μs** | **6428.5714** | **6428.5714** | **6428.5714** | **115063.62 KB** |
| TruncatedSvd_Transform     | 20000   |     529.0 μs |     418.9 μs |     22.96 μs |   43.9453 |   43.9453 |   43.9453 |    312.54 KB |
| Nmf_Frobenius_Rank20       | 20000   | 406,039.8 μs | 104,429.9 μs |  5,724.16 μs | 5000.0000 | 5000.0000 | 5000.0000 | 166223.43 KB |
| Nmf_KullbackLeibler_Rank20 | 20000   | 336,550.7 μs | 286,579.1 μs | 15,708.37 μs | 5000.0000 | 5000.0000 | 5000.0000 | 166678.44 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DoubleMetaphoneBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | Mean     | Error    | StdDev  | Gen0    | Allocated |
|------- |---------:|---------:|--------:|--------:|----------:|
| Encode | 137.9 μs | 16.25 μs | 0.89 μs | 29.7852 |  488.6 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.EmbeddingSearchBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.51GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | Count  | Mean       | Error     | StdDev   | Allocated |
|------------ |------- |-----------:|----------:|---------:|----------:|
| **SearchTop10** | **10000**  |   **254.7 μs** |  **92.27 μs** |  **5.06 μs** |   **1.63 KB** |
| **SearchTop10** | **100000** | **3,947.1 μs** | **784.23 μs** | **42.99 μs** |   **1.63 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.EmbeddingSearchHelpersBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.51GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method              | Rows   | Mean        | Error        | StdDev      | Gen0     | Gen1     | Gen2     | Allocated    |
|-------------------- |------- |------------:|-------------:|------------:|---------:|---------:|---------:|-------------:|
| **FromBlockNormalized** | **1000**   |    **521.7 μs** |      **7.58 μs** |     **0.42 μs** | **249.0234** | **249.0234** | **249.0234** |    **1500.1 KB** |
| MmrSelect100        | 1000   |  3,604.0 μs |    332.94 μs |    18.25 μs |        - |        - |        - |     24.92 KB |
| **FromBlockNormalized** | **100000** | **55,488.7 μs** | **48,114.73 μs** | **2,637.33 μs** | **333.3333** | **333.3333** | **333.3333** | **150000.13 KB** |
| MmrSelect100        | 100000 |  3,614.1 μs |    482.62 μs |    26.45 μs |        - |        - |        - |     24.92 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FilteredVectorSearchBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.14GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method          | Records | Mean        | Error       | StdDev    | Gen0    | Gen1   | Gen2   | Allocated  |
|---------------- |-------- |------------:|------------:|----------:|--------:|-------:|-------:|-----------:|
| **FilteredTop10**   | **10000**   |    **236.9 μs** |    **31.66 μs** |   **1.74 μs** |       **-** |      **-** |      **-** |    **7.18 KB** |
| Unfiltered      | 10000   |    463.0 μs |   178.24 μs |   9.77 μs |       - |      - |      - |    2.93 KB |
| HybridSelective | 10000   |    271.9 μs |    34.81 μs |   1.91 μs |  0.4883 |      - |      - |   15.11 KB |
| HybridBroad     | 10000   |    796.7 μs |    58.66 μs |   3.22 μs | 14.6484 | 3.9063 | 3.9063 |   342.5 KB |
| **FilteredTop10**   | **100000**  |  **8,331.4 μs** | **1,070.00 μs** |  **58.65 μs** |       **-** |      **-** |      **-** |    **7.17 KB** |
| Unfiltered      | 100000  |  4,015.6 μs | 4,802.41 μs | 263.24 μs |       - |      - |      - |    2.93 KB |
| HybridSelective | 100000  |  4,547.1 μs | 1,014.51 μs |  55.61 μs |       - |      - |      - |   15.11 KB |
| HybridBroad     | 100000  | 10,411.8 μs | 3,920.50 μs | 214.90 μs |       - |      - |      - | 3155.05 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method         | Mean      | Error      | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------- |----------:|-----------:|----------:|------:|--------:|-------:|----------:|------------:|
| Ratio          |  61.17 ns |   3.307 ns |  0.181 ns |  1.00 |    0.00 |      - |         - |          NA |
| PartialRatio   | 389.62 ns |  51.850 ns |  2.842 ns |  6.37 |    0.04 |      - |         - |          NA |
| TokenSortRatio | 440.04 ns | 176.143 ns |  9.655 ns |  7.19 |    0.14 | 0.0668 |    1120 B |          NA |
| TokenSetRatio  | 496.05 ns | 217.365 ns | 11.915 ns |  8.11 |    0.17 | 0.0534 |     896 B |          NA |
| WRatio         | 619.15 ns | 111.420 ns |  6.107 ns | 10.12 |    0.09 | 0.0668 |    1120 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzCodePointBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.51GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                    | Mean           | Error         | StdDev      | Ratio  | RatioSD | Gen0    | Gen1    | Allocated | Alloc Ratio |
|-------------------------- |---------------:|--------------:|------------:|-------:|--------:|--------:|--------:|----------:|------------:|
| Ratio_RepeatedEmoji       |  1,170.6812 μs |    27.5614 μs |   1.5107 μs |  1.000 |    0.00 |  7.8125 |       - |  160504 B |        1.00 |
| TokenSortRatio_EmojiWords |    303.9134 μs |    63.9911 μs |   3.5076 μs |  0.260 |    0.00 | 35.6445 | 13.6719 |  602664 B |        3.75 |
| WRatio_ProseAndOneEmoji   |    648.2463 μs |    40.6344 μs |   2.2273 μs |  0.554 |    0.00 | 42.9688 | 15.6250 |  720568 B |        4.49 |
| Ratio_DistinctAstral      | 49,254.1730 μs | 2,704.8164 μs | 148.2601 μs | 42.073 |    0.12 |       - |       - |  510666 B |        3.18 |
| WRatio_EmptyOperand       |      0.0000 μs |     0.0000 μs |   0.0000 μs |  0.000 |    0.00 |       - |       - |         - |        0.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Operation     | Mean      | Error      | StdDev   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|----------- |-------------- |----------:|-----------:|---------:|------:|--------:|-------:|----------:|------------:|
| **Lodestar**   | **Ratio**         |  **58.97 ns** |   **2.264 ns** | **0.124 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| FuzzySharp | Ratio         |  57.39 ns |   2.449 ns | 0.134 ns |  0.97 |    0.00 |      - |         - |          NA |
|            |               |           |            |          |       |         |        |           |             |
| **Lodestar**   | **PartialRatio**  | **395.99 ns** |  **33.359 ns** | **1.829 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| FuzzySharp | PartialRatio  | 306.48 ns |  22.834 ns | 1.252 ns |  0.77 |    0.00 |      - |         - |          NA |
|            |               |           |            |          |       |         |        |           |             |
| **Lodestar**   | **TokenSetRatio** | **491.17 ns** |  **54.416 ns** | **2.983 ns** |  **1.00** |    **0.01** | **0.0534** |     **896 B** |        **1.00** |
| FuzzySharp | TokenSetRatio | 198.93 ns | 125.514 ns | 6.880 ns |  0.41 |    0.01 |      - |         - |        0.00 |
|            |               |           |            |          |       |         |        |           |             |
| **Lodestar**   | **WRatio**        | **629.66 ns** | **176.689 ns** | **9.685 ns** |  **1.00** |    **0.02** | **0.0668** |    **1120 B** |        **1.00** |
| FuzzySharp | WRatio        | 513.37 ns |  65.157 ns | 3.571 ns |  0.82 |    0.01 |      - |         - |        0.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.HouseholderQrBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.21GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | Rows  | Mean        | Error    | StdDev   | Gen0     | Gen1     | Gen2     | Allocated |
|------------ |------ |------------:|---------:|---------:|---------:|---------:|---------:|----------:|
| **Householder** | **2000**  |    **885.9 μs** | **178.7 μs** |  **9.79 μs** | **278.3203** | **267.5781** | **250.0000** |   **1.38 MB** |
| **Householder** | **20000** | **10,284.5 μs** | **973.4 μs** | **53.36 μs** | **984.3750** | **984.3750** | **984.3750** |  **13.74 MB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.KMeansFitIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.12GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method           | Shape       | Mean         | Error        | StdDev      | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|----------------- |------------ |-------------:|-------------:|------------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Fit**     | **10000x16x16** |   **3,179.5 μs** |  **1,648.97 μs** |    **90.39 μs** |  **1.00** |    **0.03** | **257.8125** | **246.0938** | **246.0938** | **1495.83 KB** |       **1.000** |
| NumFlat_Fit      | 10000x16x16 |  21,268.2 μs | 12,185.72 μs |   667.94 μs |  6.69 |    0.24 |        - |        - |        - |   10.29 KB |       0.007 |
| MetaNumerics_Fit | 10000x16x16 |  52,020.7 μs |  2,659.12 μs |   145.76 μs | 16.37 |    0.40 |        - |        - |        - |   41.72 KB |       0.028 |
|                  |             |              |              |             |       |         |          |          |          |            |             |
| **Lodestar_Fit**     | **10000x2x8**   |     **469.0 μs** |     **99.66 μs** |     **5.46 μs** |  **1.00** |    **0.01** |  **49.8047** |  **49.8047** |  **49.8047** |  **391.92 KB** |       **1.000** |
| NumFlat_Fit      | 10000x2x8   |   2,735.1 μs |    226.70 μs |    12.43 μs |  5.83 |    0.06 |        - |        - |        - |    2.99 KB |       0.008 |
| MetaNumerics_Fit | 10000x2x8   |   1,629.1 μs |    589.07 μs |    32.29 μs |  3.47 |    0.07 |   1.9531 |        - |        - |   39.56 KB |       0.101 |
|                  |             |              |              |             |       |         |          |          |          |            |             |
| **Lodestar_Fit**     | **50000x8x32**  |  **15,485.6 μs** |    **374.82 μs** |    **20.54 μs** |  **1.00** |    **0.00** | **375.0000** | **375.0000** | **375.0000** | **4308.89 KB** |       **1.000** |
| NumFlat_Fit      | 50000x8x32  | 246,163.2 μs | 55,371.73 μs | 3,035.11 μs | 15.90 |    0.17 |        - |        - |        - |   14.91 KB |       0.003 |
| MetaNumerics_Fit | 50000x8x32  | 397,228.4 μs | 17,253.49 μs |   945.72 μs | 25.65 |    0.06 |        - |        - |        - |  198.53 KB |       0.046 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.KMeansLloydIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.11GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method         | Shape       | Mean       | Error      | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|--------------- |------------ |-----------:|-----------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Lloyd** | **10000x16x16** |   **2.633 ms** |  **0.2986 ms** | **0.0164 ms** |  **1.00** |    **0.01** | **253.9063** | **246.0938** | **246.0938** | **1426.26 KB** |       **1.000** |
| NumFlat_Lloyd  | 10000x16x16 |   8.222 ms |  0.8271 ms | 0.0453 ms |  3.12 |    0.02 |        - |        - |        - |   13.56 KB |       0.010 |
|                |             |            |            |           |       |         |          |          |          |            |             |
| **Lodestar_Lloyd** | **10000x2x8**   |  **14.272 ms** | **13.3864 ms** | **0.7338 ms** |  **1.00** |    **0.06** |  **46.8750** |  **46.8750** |  **46.8750** |  **360.37 KB** |        **1.00** |
| NumFlat_Lloyd  | 10000x2x8   |  64.187 ms | 37.5916 ms | 2.0605 ms |  4.51 |    0.23 |        - |        - |        - |   96.27 KB |        0.27 |
|                |             |            |            |           |       |         |          |          |          |            |             |
| **Lodestar_Lloyd** | **50000x8x32**  |  **26.978 ms** |  **1.3888 ms** | **0.0761 ms** |  **1.00** |    **0.00** | **343.7500** | **343.7500** | **343.7500** | **3947.51 KB** |       **1.000** |
| NumFlat_Lloyd  | 50000x8x32  | 113.122 ms | 21.4513 ms | 1.1758 ms |  4.19 |    0.04 |        - |        - |        - |   36.13 KB |       0.009 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ManyLabelsMetricsBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.21GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method            | Labels | Mean     | Error     | StdDev  | Gen0    | Gen1    | Allocated |
|------------------ |------- |---------:|----------:|--------:|--------:|--------:|----------:|
| **F1Macro**           | **1000**   | **265.9 μs** | **103.82 μs** | **5.69 μs** |  **3.9063** |       **-** |  **67.71 KB** |
| PrecisionWeighted | 1000   | 271.0 μs |  92.23 μs | 5.06 μs |  3.9063 |       - |  67.71 KB |
| ReportRows        | 1000   | 289.8 μs |  59.35 μs | 3.25 μs |  9.2773 |  2.9297 | 153.98 KB |
| **F1Macro**           | **5000**   | **334.1 μs** |  **41.42 μs** | **2.27 μs** | **20.5078** |  **6.3477** | **337.24 KB** |
| PrecisionWeighted | 5000   | 366.1 μs |  46.08 μs | 2.53 μs | 20.5078 |  6.3477 | 337.24 KB |
| ReportRows        | 5000   | 457.8 μs |  77.37 μs | 4.24 μs | 46.8750 | 17.0898 | 767.27 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MetaNumericsPcaBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.49GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                          | Shape   | Mean          | Error         | StdDev       | Ratio  | RatioSD | Gen0     | Gen1     | Gen2     | Allocated   | Alloc Ratio |
|-------------------------------- |-------- |--------------:|--------------:|-------------:|-------:|--------:|---------:|---------:|---------:|------------:|------------:|
| **Lodestar_ExplainedVarianceRatio** | **2000x10** |      **80.00 μs** |     **61.694 μs** |     **3.382 μs** |   **1.00** |    **0.05** |   **0.1221** |        **-** |        **-** |     **2.45 KB** |        **1.00** |
| MetaNumerics_VarianceFraction   | 2000x10 |  59,113.87 μs |  1,854.837 μs |   101.670 μs | 739.82 |   27.34 | 888.8889 | 888.8889 | 888.8889 | 31413.97 KB |   12,805.70 |
|                                 |         |               |               |              |        |         |          |          |          |             |             |
| **Lodestar_ExplainedVarianceRatio** | **2000x50** |   **2,107.31 μs** |    **349.255 μs** |    **19.144 μs** |   **1.00** |    **0.01** |        **-** |        **-** |        **-** |    **42.14 KB** |        **1.00** |
| MetaNumerics_VarianceFraction   | 2000x50 | 291,814.70 μs | 92,661.911 μs | 5,079.112 μs | 138.48 |    2.35 | 500.0000 | 500.0000 | 500.0000 | 32057.87 KB |      760.74 |
|                                 |         |               |               |              |        |         |          |          |          |             |             |
| **Lodestar_ExplainedVarianceRatio** | **200x10**  |      **13.06 μs** |      **1.068 μs** |     **0.059 μs** |   **1.00** |    **0.01** |   **0.1373** |        **-** |        **-** |     **2.45 KB** |        **1.00** |
| MetaNumerics_VarianceFraction   | 200x10  |     494.96 μs |    113.374 μs |     6.214 μs |  37.89 |    0.44 |  99.6094 |  99.6094 |  99.6094 |   329.67 KB |      134.39 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MetricsBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method         | Samples | Classes | Mean            | Error            | StdDev         | Gen0   | Allocated |
|--------------- |-------- |-------- |----------------:|-----------------:|---------------:|-------:|----------:|
| **Matrix**         | **1000**    | **2**       |     **2,353.17 ns** |       **728.146 ns** |      **39.912 ns** | **0.0229** |     **400 B** |
| MatrixWeighted | 1000    | 2       |     3,916.63 ns |       539.879 ns |      29.593 ns | 0.0229 |     400 B |
| AccuracyScore  | 1000    | 2       |        62.20 ns |         6.510 ns |       0.357 ns |      - |         - |
| F1Macro        | 1000    | 2       |     2,350.16 ns |       240.175 ns |      13.165 ns | 0.0381 |     656 B |
| Report         | 1000    | 2       |     3,602.92 ns |     1,061.479 ns |      58.183 ns | 0.3166 |    5336 B |
| **Matrix**         | **1000**    | **10**      |     **2,345.39 ns** |       **106.358 ns** |       **5.830 ns** | **0.0763** |    **1336 B** |
| MatrixWeighted | 1000    | 10      |     4,011.22 ns |       109.585 ns |       6.007 ns | 0.0763 |    1336 B |
| AccuracyScore  | 1000    | 10      |        59.54 ns |        11.018 ns |       0.604 ns |      - |         - |
| F1Macro        | 1000    | 10      |     2,129.99 ns |       320.599 ns |      17.573 ns | 0.1106 |    1880 B |
| Report         | 1000    | 10      |     5,384.35 ns |       341.604 ns |      18.724 ns | 0.7324 |   12360 B |
| **Matrix**         | **100000**  | **2**       |   **218,627.89 ns** |    **26,435.748 ns** |   **1,449.033 ns** |      **-** |     **400 B** |
| MatrixWeighted | 100000  | 2       |   391,322.79 ns |    38,661.707 ns |   2,119.179 ns |      - |     400 B |
| AccuracyScore  | 100000  | 2       |    11,768.92 ns |     2,936.389 ns |     160.953 ns |      - |         - |
| F1Macro        | 100000  | 2       |   227,933.92 ns |    42,937.433 ns |   2,353.546 ns |      - |     656 B |
| Report         | 100000  | 2       |   230,681.95 ns |    12,120.721 ns |     664.378 ns | 0.2441 |    5360 B |
| **Matrix**         | **100000**  | **10**      |   **178,914.22 ns** |    **25,869.308 ns** |   **1,417.984 ns** |      **-** |    **1336 B** |
| MatrixWeighted | 100000  | 10      |   501,389.34 ns |    27,975.524 ns |   1,533.433 ns |      - |    1336 B |
| AccuracyScore  | 100000  | 10      |    11,141.55 ns |       149.059 ns |       8.170 ns |      - |         - |
| F1Macro        | 100000  | 10      |   180,181.99 ns |    47,550.765 ns |   2,606.418 ns |      - |    1880 B |
| Report         | 100000  | 10      |   212,936.20 ns |    47,074.914 ns |   2,580.335 ns | 0.7324 |   12704 B |
| **Matrix**         | **1000000** | **2**       | **2,345,878.09 ns** |   **197,475.690 ns** |  **10,824.309 ns** |      **-** |     **400 B** |
| MatrixWeighted | 1000000 | 2       | 4,756,485.86 ns |   440,246.069 ns |  24,131.373 ns |      - |     400 B |
| AccuracyScore  | 1000000 | 2       |   125,312.62 ns |    19,088.028 ns |   1,046.279 ns |      - |         - |
| F1Macro        | 1000000 | 2       | 2,239,268.99 ns |   766,387.217 ns |  42,008.270 ns |      - |     656 B |
| Report         | 1000000 | 2       | 2,297,104.04 ns |   102,254.763 ns |   5,604.929 ns |      - |    5376 B |
| **Matrix**         | **1000000** | **10**      | **1,913,391.60 ns** |   **989,748.867 ns** |  **54,251.475 ns** |      **-** |    **1336 B** |
| MatrixWeighted | 1000000 | 10      | 5,804,415.04 ns | 1,826,706.735 ns | 100,127.961 ns |      - |    1336 B |
| AccuracyScore  | 1000000 | 10      |   118,216.18 ns |     5,898.741 ns |     323.330 ns |      - |         - |
| F1Macro        | 1000000 | 10      | 1,879,632.57 ns |   974,085.355 ns |  53,392.905 ns |      - |    1880 B |
| Report         | 1000000 | 10      | 1,844,233.04 ns |   333,680.091 ns |  18,290.132 ns |      - |   12744 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MetricsIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.48GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method   | Samples | Request       | Mean           | Error          | StdDev        | Ratio    | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|--------- |-------- |-------------- |---------------:|---------------:|--------------:|---------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar** | **100000**  | **Bundle**        |   **4,738.341 μs** |  **1,111.9243 μs** |    **60.9483 μs** |     **1.00** |    **0.02** |        **-** |        **-** |        **-** |     **1264 B** |        **1.00** |
| MlNet    | 100000  | Bundle        |  22,668.459 μs |    787.9411 μs |    43.1897 μs |     4.78 |    0.05 | 593.7500 | 593.7500 | 593.7500 |  5088442 B |    4,025.67 |
|          |         |               |                |                |               |          |         |          |          |          |            |             |
| **Lodestar** | **100000**  | **AccuracyAlone** |       **5.872 μs** |      **0.6275 μs** |     **0.0344 μs** |     **1.00** |    **0.01** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| MlNet    | 100000  | AccuracyAlone |  22,878.471 μs |    954.7115 μs |    52.3310 μs | 3,896.12 |   21.20 | 593.7500 | 593.7500 | 593.7500 |  5088696 B |          NA |
|          |         |               |                |                |               |          |         |          |          |          |            |             |
| **Lodestar** | **1000000** | **Bundle**        |  **79,103.057 μs** | **10,044.2407 μs** |   **550.5587 μs** |     **1.00** |    **0.01** |        **-** |        **-** |        **-** |     **1264 B** |        **1.00** |
| MlNet    | 1000000 | Bundle        | 146,078.435 μs | 80,933.6612 μs | 4,436.2471 μs |     1.85 |    0.05 | 250.0000 | 250.0000 | 250.0000 | 23229474 B |   18,377.75 |
|          |         |               |                |                |               |          |         |          |          |          |            |             |
| **Lodestar** | **1000000** | **AccuracyAlone** |      **76.585 μs** |      **0.6119 μs** |     **0.0335 μs** |     **1.00** |    **0.00** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| MlNet    | 1000000 | AccuracyAlone | 142,530.469 μs | 27,897.6869 μs | 1,529.1664 μs | 1,861.08 |   17.31 | 250.0000 | 250.0000 | 250.0000 | 23229474 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MultiClassRocAucBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.30GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method    | Samples | Mean      | Error      | StdDev    | Allocated |
|---------- |-------- |----------:|-----------:|----------:|----------:|
| **OneVsRest** | **100000**  |  **15.54 ms** |   **1.868 ms** |  **0.102 ms** |     **304 B** |
| OneVsOne  | 100000  |  42.25 ms |  10.975 ms |  0.602 ms |  803122 B |
| **OneVsRest** | **1000000** | **374.04 ms** | **288.909 ms** | **15.836 ms** |     **304 B** |
| OneVsOne  | 1000000 | 631.46 ms | 101.126 ms |  5.543 ms | 8003184 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MultilabelConfusionMatrixBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.14GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method           | Mean      | Error     | StdDev    | Gen0      | Gen1      | Gen2     | Allocated   |
|----------------- |----------:|----------:|----------:|----------:|----------:|---------:|------------:|
| PerLabel         |  5.523 ms | 1.2959 ms | 0.0710 ms |         - |         - |        - |     7.84 KB |
| PerLabelWeighted |  7.040 ms | 1.5072 ms | 0.0826 ms |         - |         - |        - |     7.84 KB |
| PerSample        | 49.719 ms | 6.2702 ms | 0.3437 ms | 3181.8182 | 3090.9091 | 909.0909 | 39063.56 KB |
| PerClass         |  3.541 ms | 0.1763 ms | 0.0097 ms |         - |         - |        - |     7.98 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.OsaBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method             | Length | Mean         | Error        | StdDev     | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------- |------- |-------------:|-------------:|-----------:|------:|--------:|----------:|------------:|
| **Distance_Utf16**     | **8**      |     **21.30 ns** |     **2.905 ns** |   **0.159 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_CodePoint | 8      |     82.16 ns |     4.930 ns |   0.270 ns |  3.86 |    0.03 |         - |          NA |
|                    |        |              |              |            |       |         |           |             |
| **Distance_Utf16**     | **32**     |     **91.30 ns** |     **7.121 ns** |   **0.390 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_CodePoint | 32     |    669.18 ns |   283.668 ns |  15.549 ns |  7.33 |    0.15 |         - |          NA |
|                    |        |              |              |            |       |         |           |             |
| **Distance_Utf16**     | **64**     |    **217.49 ns** |     **7.759 ns** |   **0.425 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint | 64     |  3,578.24 ns | 1,963.792 ns | 107.642 ns | 16.45 |    0.43 |         - |          NA |
|                    |        |              |              |            |       |         |           |             |
| **Distance_Utf16**     | **128**    | **19,909.91 ns** | **3,461.279 ns** | **189.724 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_CodePoint | 128    | 20,153.46 ns |   790.938 ns |  43.354 ns |  1.01 |    0.01 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PartialFitBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.51GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                | RowCount | BatchCount | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|---------------------- |--------- |----------- |------------:|-----------:|----------:|------:|--------:|-------:|----------:|------------:|
| **WholeFit**              | **10000**    | **10**         |   **138.68 μs** |  **14.028 μs** |  **0.769 μs** |  **1.00** |    **0.01** |      **-** |     **800 B** |        **1.00** |
| BatchedFit            | 10000    | 10         |   141.82 μs |   6.522 μs |  0.357 μs |  1.02 |    0.01 | 0.2441 |    7784 B |        9.73 |
| SparseFit             | 10000    | 10         |    30.67 μs |  20.709 μs |  1.135 μs |  0.22 |    0.01 | 0.0305 |     800 B |        1.00 |
| DenseFitOfTheSameData | 10000    | 10         |   137.59 μs |  15.016 μs |  0.823 μs |  0.99 |    0.01 |      - |     800 B |        1.00 |
|                       |          |            |             |            |           |       |         |        |           |             |
| **WholeFit**              | **10000**    | **100**        |   **140.87 μs** |  **36.072 μs** |  **1.977 μs** |  **1.00** |    **0.02** |      **-** |     **800 B** |        **1.00** |
| BatchedFit            | 10000    | 100        |   149.70 μs |  13.691 μs |  0.750 μs |  1.06 |    0.01 | 4.6387 |   77624 B |       97.03 |
| SparseFit             | 10000    | 100        |    30.60 μs |  15.238 μs |  0.835 μs |  0.22 |    0.01 | 0.0305 |     800 B |        1.00 |
| DenseFitOfTheSameData | 10000    | 100        |   137.68 μs |   8.229 μs |  0.451 μs |  0.98 |    0.01 |      - |     800 B |        1.00 |
|                       |          |            |             |            |           |       |         |        |           |             |
| **WholeFit**              | **100000**   | **10**         | **1,398.11 μs** |  **68.311 μs** |  **3.744 μs** |  **1.00** |    **0.00** |      **-** |     **800 B** |        **1.00** |
| BatchedFit            | 100000   | 10         | 1,410.00 μs | 281.761 μs | 15.444 μs |  1.01 |    0.01 |      - |    7784 B |        9.73 |
| SparseFit             | 100000   | 10         |   766.17 μs | 142.261 μs |  7.798 μs |  0.55 |    0.00 |      - |     800 B |        1.00 |
| DenseFitOfTheSameData | 100000   | 10         | 1,397.48 μs | 484.335 μs | 26.548 μs |  1.00 |    0.02 |      - |     800 B |        1.00 |
|                       |          |            |             |            |           |       |         |        |           |             |
| **WholeFit**              | **100000**   | **100**        | **1,384.47 μs** | **137.431 μs** |  **7.533 μs** |  **1.00** |    **0.01** |      **-** |     **800 B** |        **1.00** |
| BatchedFit            | 100000   | 100        | 1,404.66 μs |  53.110 μs |  2.911 μs |  1.01 |    0.01 | 3.9063 |   77624 B |       97.03 |
| SparseFit             | 100000   | 100        |   745.18 μs |  82.542 μs |  4.524 μs |  0.54 |    0.00 |      - |     800 B |        1.00 |
| DenseFitOfTheSameData | 100000   | 100        | 1,324.87 μs |  69.530 μs |  3.811 μs |  0.96 |    0.01 |      - |     800 B |        1.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PartialRatioLongNeedleBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.31GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | NeedleLength | Mean       | Error      | StdDev    | Allocated |
|------------ |------------- |-----------:|-----------:|----------:|----------:|
| **Embedded**    | **65**           |   **6.297 μs** |  **0.0577 μs** | **0.0032 μs** |         **-** |
| EqualLength | 65           |   1.652 μs |  0.0873 μs | 0.0048 μs |         - |
| **Embedded**    | **128**          |  **24.048 μs** |  **1.5023 μs** | **0.0823 μs** |         **-** |
| EqualLength | 128          |   3.160 μs |  0.4471 μs | 0.0245 μs |         - |
| **Embedded**    | **512**          | **863.220 μs** | **18.7061 μs** | **1.0253 μs** |         **-** |
| EqualLength | 512          |  26.342 μs |  2.5628 μs | 0.1405 μs |         - |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PartitionValidityBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.30GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                | Mean      | Error     | StdDev    | Gen0     | Gen1     | Gen2     | Allocated |
|---------------------- |----------:|----------:|----------:|---------:|---------:|---------:|----------:|
| DaviesBouldinScore    |  6.649 ms | 1.0354 ms | 0.0568 ms | 156.2500 | 156.2500 | 156.2500 |   3.82 MB |
| CalinskiHarabaszScore | 10.159 ms | 0.5245 ms | 0.0287 ms | 156.2500 | 156.2500 | 156.2500 |   3.82 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PersistenceBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                 | Mean      | Error      | StdDev    | Gen0     | Gen1     | Gen2     | Allocated   |
|----------------------- |----------:|-----------:|----------:|---------:|---------:|---------:|------------:|
| VocabTxt               |  2.658 ms |  1.3604 ms | 0.0746 ms | 117.1875 | 113.2813 |  35.1563 |  3711.61 KB |
| TokenizerJsonWordPiece |  6.591 ms |  5.1760 ms | 0.2837 ms | 187.5000 | 171.8750 |  46.8750 |  5852.36 KB |
| TokenizerJsonUnigram   |  6.235 ms |  0.6259 ms | 0.0343 ms | 109.3750 | 101.5625 |  39.0625 |  4748.89 KB |
| SpieceModel            |  2.907 ms |  1.7952 ms | 0.0984 ms | 113.2813 | 105.4688 |  39.0625 |  4292.21 KB |
| TfidfSave              |  1.022 ms |  0.7342 ms | 0.0402 ms |  25.3906 |  19.5313 |  19.5313 |  2137.07 KB |
| TfidfLoad              |  2.818 ms |  0.9281 ms | 0.0509 ms |  85.9375 |  78.1250 |  23.4375 |  2921.37 KB |
| EmbeddingIndexSave     |  2.290 ms |  0.1952 ms | 0.0107 ms | 277.3438 | 273.4375 | 273.4375 | 20349.93 KB |
| EmbeddingIndexLoad     |  4.887 ms |  1.1605 ms | 0.0636 ms | 179.6875 | 140.6250 | 117.1875 | 16094.44 KB |
| EmbeddingIndexSaveFile | 72.131 ms | 10.5903 ms | 0.5805 ms |        - |        - |        - |   323.38 KB |
| EmbeddingIndexLoadGzip | 45.524 ms |  3.3809 ms | 0.1853 ms |        - |        - |        - |  16095.1 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PrecompiledNormalizerBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.19GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method             | Mean      | Error     | StdDev    | Gen0     | Allocated |
|------------------- |----------:|----------:|----------:|---------:|----------:|
| NormalizeDocuments |  7.920 ms | 0.9915 ms | 0.0543 ms | 171.8750 |   2.75 MB |
| EncodeDocuments    | 41.055 ms | 2.5249 ms | 0.1384 ms | 615.3846 |  10.74 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PrincipalComponentVarianceBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.25GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                     | Shape   | Mean        | Error        | StdDev     | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|--------------------------- |-------- |------------:|-------------:|-----------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar_ExplainedVariance** | **100x200** | **4,779.02 μs** |   **352.044 μs** |  **19.297 μs** |  **1.00** |    **0.00** |  **46.8750** |  **46.8750** |  **46.8750** | **318.33 KB** |        **1.00** |
| NumFlat_Pca                | 100x200 | 9,280.62 μs | 4,932.627 μs | 270.374 μs |  1.94 |    0.05 | 187.5000 | 187.5000 | 187.5000 | 628.47 KB |        1.97 |
|                            |         |             |              |            |       |         |          |          |          |           |             |
| **Lodestar_ExplainedVariance** | **2000x10** |    **75.92 μs** |    **25.033 μs** |   **1.372 μs** |  **1.00** |    **0.02** |   **0.1221** |        **-** |        **-** |   **2.45 KB** |        **1.00** |
| NumFlat_Pca                | 2000x10 |   100.73 μs |     6.777 μs |   0.371 μs |  1.33 |    0.02 |        - |        - |        - |   1.94 KB |        0.79 |
|                            |         |             |              |            |       |         |          |          |          |           |             |
| **Lodestar_ExplainedVariance** | **2000x50** | **1,623.61 μs** |    **55.627 μs** |   **3.049 μs** |  **1.00** |    **0.00** |   **1.9531** |        **-** |        **-** |  **42.14 KB** |        **1.00** |
| NumFlat_Pca                | 2000x50 | 1,533.29 μs |   240.401 μs |  13.177 μs |  0.94 |    0.01 |   1.9531 |        - |        - |  40.06 KB |        0.95 |
|                            |         |             |              |            |       |         |          |          |          |           |             |
| **Lodestar_ExplainedVariance** | **200x10**  |    **13.25 μs** |     **5.889 μs** |   **0.323 μs** |  **1.00** |    **0.03** |   **0.1373** |        **-** |        **-** |   **2.45 KB** |        **1.00** |
| NumFlat_Pca                | 200x10  |    14.72 μs |     1.433 μs |   0.079 μs |  1.11 |    0.02 |   0.1068 |        - |        - |   1.94 KB |        0.79 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ProcessExtractBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Limit | Mean     | Error     | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|----------- |------ |---------:|----------:|----------:|------:|--------:|----------:|------------:|
| **Extract**    | **1**     | **4.790 ms** | **1.5233 ms** | **0.0835 ms** |  **1.00** |    **0.02** |     **112 B** |        **1.00** |
| ExtractOne | 1     | 4.389 ms | 0.5840 ms | 0.0320 ms |  0.92 |    0.01 |         - |        0.00 |
|            |       |          |           |           |       |         |           |             |
| **Extract**    | **5**     | **4.626 ms** | **2.3328 ms** | **0.1279 ms** |  **1.00** |    **0.03** |     **208 B** |        **1.00** |
| ExtractOne | 5     | 4.386 ms | 0.1104 ms | 0.0061 ms |  0.95 |    0.02 |         - |        0.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.QgramBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.50GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method            | Q | Element   | Mean     | Error     | StdDev    | Gen0   | Allocated |
|------------------ |-- |---------- |---------:|----------:|----------:|-------:|----------:|
| **JaccardSimilarity** | **1** | **Utf16Unit** | **2.638 μs** | **0.2407 μs** | **0.0132 μs** | **0.0114** |     **192 B** |
| **JaccardSimilarity** | **1** | **CodePoint** | **1.943 μs** | **0.2434 μs** | **0.0133 μs** | **0.0114** |     **192 B** |
| **JaccardSimilarity** | **3** | **Utf16Unit** | **3.169 μs** | **0.8759 μs** | **0.0480 μs** | **0.0114** |     **192 B** |
| **JaccardSimilarity** | **3** | **CodePoint** | **2.388 μs** | **0.2638 μs** | **0.0145 μs** | **0.0114** |     **192 B** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RankingMetricsBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.09GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                            | Mean      | Error      | StdDev    | Gen0    | Gen1    | Gen2    | Allocated |
|---------------------------------- |----------:|-----------:|----------:|--------:|--------:|--------:|----------:|
| NdcgTieAveraged                   | 24.852 ms |  0.5387 ms | 0.0295 ms |       - |       - |       - |  800296 B |
| NdcgIgnoringTies                  | 24.653 ms | 17.7879 ms | 0.9750 ms |       - |       - |       - |  800296 B |
| DcgTieAveraged                    | 15.649 ms |  6.7225 ms | 0.3685 ms |       - |       - |       - |  800296 B |
| ReciprocalRankScore               | 13.249 ms |  0.4997 ms | 0.0274 ms |       - |       - |       - |     168 B |
| CoverageErrorScore                |  4.615 ms |  0.5850 ms | 0.0321 ms | 15.6250 | 15.6250 | 15.6250 |  800029 B |
| LabelRankingAveragePrecisionScore | 42.051 ms |  4.4782 ms | 0.2455 ms |       - |       - |       - |     336 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RatcliffObershelpBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.51GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                   | Length | Mean         | Error        | StdDev      | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------------- |------- |-------------:|-------------:|------------:|------:|--------:|----------:|------------:|
| **Similarity_Containment**   | **64**     |     **205.9 ns** |     **61.80 ns** |     **3.39 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Similarity_NearDuplicate | 64     |   3,058.8 ns |  2,262.06 ns |   123.99 ns | 14.86 |    0.56 |         - |          NA |
|                          |        |              |              |             |       |         |           |             |
| **Similarity_Containment**   | **512**    |  **11,876.4 ns** |  **1,222.99 ns** |    **67.04 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Similarity_NearDuplicate | 512    | 249,312.3 ns | 83,645.21 ns | 4,584.88 ns | 20.99 |    0.35 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RegressionMetricsBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.23GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method   | Samples | Mean        | Error      | StdDev    | Gen0     | Gen1     | Gen2     | Allocated |
|--------- |-------- |------------:|-----------:|----------:|---------:|---------:|---------:|----------:|
| **Mse**      | **100000**  |    **31.65 μs** |   **0.330 μs** |  **0.018 μs** |        **-** |        **-** |        **-** |         **-** |
| Mae      | 100000  |    30.52 μs |   4.259 μs |  0.233 μs |        - |        - |        - |         - |
| R2Score  | 100000  |    79.25 μs |   2.432 μs |  0.133 μs |        - |        - |        - |      64 B |
| MedianAe | 100000  |   305.51 μs |  36.017 μs |  1.974 μs | 199.7070 | 199.7070 | 199.7070 |  800118 B |
| **Mse**      | **1000000** |   **323.95 μs** |   **3.598 μs** |  **0.197 μs** |        **-** |        **-** |        **-** |         **-** |
| Mae      | 1000000 |   316.02 μs |   9.281 μs |  0.509 μs |        - |        - |        - |         - |
| R2Score  | 1000000 |   807.03 μs |  15.262 μs |  0.837 μs |        - |        - |        - |      64 B |
| MedianAe | 1000000 | 4,777.91 μs | 931.879 μs | 51.079 μs | 320.3125 | 320.3125 | 320.3125 | 8000156 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RobustScalerSparseBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.49GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | Shape        | Mean     | Error    | StdDev   | Gen0    | Gen1    | Gen2    | Allocated |
|------- |------------- |---------:|---------:|---------:|--------:|--------:|--------:|----------:|
| **Fit**    | **2000x2000x20** | **14.32 ms** | **6.055 ms** | **0.332 ms** | **93.7500** | **93.7500** | **93.7500** | **367.45 KB** |
| **Fit**    | **500x20000x5**  | **31.35 ms** | **2.077 ms** | **0.114 ms** | **31.2500** | **31.2500** | **31.2500** | **414.31 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.SentencePieceBpeLineageBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.25GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method          | Model   | Mean     | Error    | StdDev   | Gen0      | Allocated |
|---------------- |-------- |---------:|---------:|---------:|----------:|----------:|
| **EncodeDocuments** | **Llama2**  | **92.29 ms** | **24.75 ms** | **1.356 ms** | **2166.6667** |  **37.05 MB** |
| **EncodeDocuments** | **Mistral** | **91.09 ms** | **36.82 ms** | **2.018 ms** | **2166.6667** |  **37.03 MB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.SilhouetteBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.23GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method    | Samples | Mean     | Error     | StdDev   | Gen0    | Gen1    | Gen2    | Allocated |
|---------- |-------- |---------:|----------:|---------:|--------:|--------:|--------:|----------:|
| **PerSample** | **2000**    | **13.12 ms** |  **3.458 ms** | **0.190 ms** | **31.2500** | **31.2500** | **31.2500** | **148.71 KB** |
| **PerSample** | **5000**    | **91.59 ms** | **13.178 ms** | **0.722 ms** |       **-** |       **-** |       **-** | **371.36 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.SmallArtifactBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                 | Mean           | Error           | StdDev        | Gen0     | Gen1     | Gen2     | Allocated  |
|----------------------- |---------------:|----------------:|--------------:|---------:|---------:|---------:|-----------:|
| CountSaveAsync         |       541.5 ns |         6.94 ns |       0.38 ns |   0.3262 |   0.0057 |        - |     5464 B |
| TfidfSaveAsync         |       693.6 ns |        37.42 ns |       2.05 ns |   0.3338 |        - |        - |     5592 B |
| HashingSaveAsync       |       581.9 ns |       102.74 ns |       5.63 ns |   0.3281 |   0.0057 |        - |     5496 B |
| IndexSaveAsync         |       211.3 ns |        36.70 ns |       2.01 ns |   0.0386 |        - |        - |      648 B |
| CountLoadSeekable1400K | 6,610,189.6 ns | 2,701,739.66 ns | 148,091.47 ns | 914.0625 | 882.8125 | 640.6250 | 12226871 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.StopWordBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.45GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method               | Documents | Mean       | Error     | StdDev   | Ratio | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|--------------------- |---------- |-----------:|----------:|---------:|------:|---------:|---------:|---------:|-----------:|------------:|
| **Count**                | **200**       | **1,279.8 μs** | **150.20 μs** |  **8.23 μs** |  **1.00** | **115.2344** | **115.2344** | **115.2344** |  **869.87 KB** |        **1.00** |
| CountWithStopWords   | 200       |   897.9 μs |  36.07 μs |  1.98 μs |  0.70 |  24.4141 |   7.8125 |        - |  407.59 KB |        0.47 |
| Hashing              | 200       | 1,337.3 μs |  39.88 μs |  2.19 μs |  1.04 |  72.2656 |  72.2656 |  72.2656 |  554.24 KB |        0.64 |
| HashingWithStopWords | 200       | 1,057.8 μs |  59.73 μs |  3.27 μs |  0.83 |  15.6250 |   3.9063 |        - |  273.65 KB |        0.31 |
|                      |           |            |           |          |       |          |          |          |            |             |
| **Count**                | **1000**      | **6,077.8 μs** | **338.17 μs** | **18.54 μs** |  **1.00** | **867.1875** | **867.1875** | **867.1875** | **3436.26 KB** |        **1.00** |
| CountWithStopWords   | 1000      | 4,591.4 μs | 138.35 μs |  7.58 μs |  0.76 | 382.8125 | 382.8125 | 382.8125 | 1660.59 KB |        0.48 |
| Hashing              | 1000      | 6,598.5 μs | 550.26 μs | 30.16 μs |  1.09 | 515.6250 | 500.0000 | 500.0000 | 2348.46 KB |        0.68 |
| HashingWithStopWords | 1000      | 5,424.5 μs |  97.44 μs |  5.34 μs |  0.89 | 265.6250 | 265.6250 | 265.6250 | 1139.36 KB |        0.33 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TokenPatternBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                     | Pattern       | Mean            | Error           | StdDev        | Gen0     | Gen1     | Gen2    | Allocated  |
|--------------------------- |-------------- |----------------:|----------------:|--------------:|---------:|---------:|--------:|-----------:|
| **Fit**                        | **[^ ]+**         | **19,621,031.6 ns** | **1,892,930.62 ns** | **103,757.91 ns** |  **62.5000** |  **31.2500** |       **-** | **1554.55 KB** |
| Construct                  | [^ ]+         |      1,136.1 ns |        94.10 ns |       5.16 ns |   0.3319 |   0.0019 |       - |    5.43 KB |
| ConstructAndFitOneDocument | [^ ]+         |      1,790.2 ns |       231.07 ns |      12.67 ns |   0.4539 |   0.0038 |       - |    7.43 KB |
| **Fit**                        | **[a-z]+**        | **16,625,594.5 ns** |   **247,648.47 ns** |  **13,574.45 ns** |        **-** |        **-** |       **-** |    **7.18 KB** |
| Construct                  | [a-z]+        |      1,062.3 ns |        62.22 ns |       3.41 ns |   0.3300 |   0.0019 |       - |     5.4 KB |
| ConstructAndFitOneDocument | [a-z]+        |      1,592.8 ns |        76.10 ns |       4.17 ns |   0.4387 |   0.0038 |       - |    7.18 KB |
| **Fit**                        | **[A-Za-z]\\w+**  | **23,043,548.7 ns** | **1,748,787.69 ns** |  **95,856.95 ns** |  **62.5000** |  **31.2500** |       **-** | **1555.94 KB** |
| Construct                  | [A-Za-z]\\w+  |      1,919.7 ns |       238.14 ns |      13.05 ns |   0.4158 |   0.0038 |       - |    6.81 KB |
| ConstructAndFitOneDocument | [A-Za-z]\\w+  |      2,619.8 ns |     1,444.56 ns |      79.18 ns |   0.5341 |        - |       - |    8.81 KB |
| **Fit**                        | **\\b\\w\\w+\\b** | **12,115,901.1 ns** |   **809,962.35 ns** |  **44,396.77 ns** | **156.2500** | **140.6250** | **93.7500** | **9743.56 KB** |
| Construct                  | \\b\\w\\w+\\b |        612.8 ns |        55.05 ns |       3.02 ns |   0.1135 |        - |       - |    1.87 KB |
| ConstructAndFitOneDocument | \\b\\w\\w+\\b |      1,133.8 ns |       143.15 ns |       7.85 ns |   0.2346 |        - |       - |    3.84 KB |
| **Fit**                        | **\\S+**          | **19,702,994.8 ns** | **1,599,514.27 ns** |  **87,674.78 ns** |  **62.5000** |  **31.2500** |       **-** | **1554.41 KB** |
| Construct                  | \\S+          |      1,222.8 ns |       543.04 ns |      29.77 ns |   0.3223 |   0.0019 |       - |    5.29 KB |
| ConstructAndFitOneDocument | \\S+          |      1,878.7 ns |       649.08 ns |      35.58 ns |   0.4444 |   0.0038 |       - |    7.29 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TopKAccuracyBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.47GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | Classes | Mean      | Error     | StdDev    | Allocated |
|------- |-------- |----------:|----------:|----------:|----------:|
| **TopTwo** | **10**      |  **9.001 ms** |  **2.603 ms** | **0.1427 ms** |         **-** |
| **TopTwo** | **100**     | **60.537 ms** | **17.507 ms** | **0.9596 ms** |         **-** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.VectorMathBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | Dim  | Mean     | Error    | StdDev   | Ratio | Allocated | Alloc Ratio |
|------- |----- |---------:|---------:|---------:|------:|----------:|------------:|
| **Dot**    | **384**  | **23.09 ns** | **2.951 ns** | **0.162 ns** |  **1.00** |         **-** |          **NA** |
| L2Norm | 384  | 22.24 ns | 0.882 ns | 0.048 ns |  0.96 |         - |          NA |
|        |      |          |          |          |       |           |             |
| **Dot**    | **768**  | **43.95 ns** | **0.516 ns** | **0.028 ns** |  **1.00** |         **-** |          **NA** |
| L2Norm | 768  | 40.50 ns | 0.920 ns | 0.050 ns |  0.92 |         - |          NA |
|        |      |          |          |          |       |           |             |
| **Dot**    | **1024** | **57.83 ns** | **1.852 ns** | **0.102 ns** |  **1.00** |         **-** |          **NA** |
| L2Norm | 1024 | 55.10 ns | 0.841 ns | 0.046 ns |  0.95 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.VectorStoreChurnBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.22GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  Job-KCTEEL : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

LaunchCount=1
```

<!-- markdownlint-disable MD060 -->

| Method           | Job        | IterationCount | RunStrategy | WarmupCount | Records | Mean        | Error        | StdDev     | Gen0   | Gen1   | Allocated |
|----------------- |----------- |--------------- |------------ |------------ |-------- |------------:|-------------:|-----------:|-------:|-------:|----------:|
| **UpsertThenSearch** | **Job-KCTEEL** | **20**             | **Throughput**  | **5**           | **1000**    |    **31.19 μs** |     **0.676 μs** |   **0.778 μs** | **0.1831** |      **-** |   **3.12 KB** |
| UpsertThenHybrid | Job-KCTEEL | 20             | Throughput  | 5           | 1000    |    40.24 μs |     1.073 μs |   1.193 μs | 1.2207 | 0.0610 |  20.55 KB |
| Hybrid           | Job-KCTEEL | 20             | Throughput  | 5           | 1000    |    37.58 μs |     1.054 μs |   1.172 μs | 0.9155 |      - |  15.52 KB |
| UpsertThenSearch | ShortRun   | 3              | Default     | 3           | 1000    |    48.60 μs |     1.084 μs |   0.059 μs | 0.1831 |      - |   3.12 KB |
| UpsertThenHybrid | ShortRun   | 3              | Default     | 3           | 1000    |    38.21 μs |    19.970 μs |   1.095 μs | 1.2207 | 0.0610 |  20.55 KB |
| Hybrid           | ShortRun   | 3              | Default     | 3           | 1000    |    34.61 μs |     7.732 μs |   0.424 μs | 0.9155 |      - |  15.52 KB |
| **UpsertThenSearch** | **Job-KCTEEL** | **20**             | **Throughput**  | **5**           | **10000**   |   **457.69 μs** |     **5.605 μs** |   **5.756 μs** |      **-** |      **-** |   **3.12 KB** |
| UpsertThenHybrid | Job-KCTEEL | 20             | Throughput  | 5           | 10000   |   492.18 μs |    12.089 μs |  13.922 μs | 0.9766 |      - |  26.13 KB |
| Hybrid           | Job-KCTEEL | 20             | Throughput  | 5           | 10000   |   671.36 μs |     5.564 μs |   6.407 μs | 0.9766 |      - |  21.14 KB |
| UpsertThenSearch | ShortRun   | 3              | Default     | 3           | 10000   |   257.35 μs |     3.365 μs |   0.184 μs |      - |      - |   3.12 KB |
| UpsertThenHybrid | ShortRun   | 3              | Default     | 3           | 10000   |   480.43 μs |    24.831 μs |   1.361 μs | 1.4648 |      - |  26.13 KB |
| Hybrid           | ShortRun   | 3              | Default     | 3           | 10000   |   474.55 μs |    58.192 μs |   3.190 μs | 0.9766 |      - |  21.14 KB |
| **UpsertThenSearch** | **Job-KCTEEL** | **20**             | **Throughput**  | **5**           | **100000**  | **3,891.40 μs** |    **70.202 μs** |  **80.845 μs** |      **-** |      **-** |   **3.12 KB** |
| UpsertThenHybrid | Job-KCTEEL | 20             | Throughput  | 5           | 100000  | 7,534.22 μs |   179.262 μs | 206.439 μs |      - |      - |  45.93 KB |
| Hybrid           | Job-KCTEEL | 20             | Throughput  | 5           | 100000  | 7,675.21 μs |    67.308 μs |  77.512 μs |      - |      - |  40.98 KB |
| UpsertThenSearch | ShortRun   | 3              | Default     | 3           | 100000  | 5,134.04 μs |   712.314 μs |  39.044 μs |      - |      - |   3.12 KB |
| UpsertThenHybrid | ShortRun   | 3              | Default     | 3           | 100000  | 8,254.15 μs |   787.558 μs |  43.169 μs |      - |      - |  45.93 KB |
| Hybrid           | ShortRun   | 3              | Default     | 3           | 100000  | 7,301.68 μs | 3,757.447 μs | 205.958 μs |      - |      - |  40.98 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.VectorizerBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.52GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                | Documents | Mean        | Error        | StdDev    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|---------------------- |---------- |------------:|-------------:|----------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| **Count**                 | **200**       |    **99.07 μs** |     **1.791 μs** |  **0.098 μs** |  **1.00** |    **0.00** |   **12.4512** |    **2.1973** |         **-** |   **205.5 KB** |        **1.00** |
| Tfidf                 | 200       |   108.80 μs |     8.449 μs |  0.463 μs |  1.10 |    0.00 |   14.2822 |    3.5400 |         - |  234.64 KB |        1.14 |
| CountBigrams          | 200       |   387.95 μs |    12.460 μs |  0.683 μs |  3.92 |    0.01 |   35.6445 |   13.1836 |         - |  586.98 KB |        2.86 |
| CountCharWordBoundary | 200       | 1,279.76 μs |   113.023 μs |  6.195 μs | 12.92 |    0.06 |  382.8125 |  382.8125 |  382.8125 |  1676.4 KB |        8.16 |
| Hashing               | 200       |   109.91 μs |     5.664 μs |  0.310 μs |  1.11 |    0.00 |    8.3008 |    1.0986 |         - |  136.13 KB |        0.66 |
|                       |           |             |              |           |       |         |           |           |           |            |             |
| **Count**                 | **1000**      |   **968.65 μs** |    **75.939 μs** |  **4.162 μs** |  **1.00** |    **0.01** |  **109.3750** |  **109.3750** |  **109.3750** |   **835.3 KB** |        **1.00** |
| Tfidf                 | 1000      | 1,073.15 μs |    85.392 μs |  4.681 μs |  1.11 |    0.01 |  142.5781 |  142.5781 |  142.5781 |   979.7 KB |        1.17 |
| CountBigrams          | 1000      | 2,428.96 μs |   962.153 μs | 52.739 μs |  2.51 |    0.05 |  398.4375 |  398.4375 |  398.4375 | 2319.66 KB |        2.78 |
| CountCharWordBoundary | 1000      | 8,358.65 μs | 1,789.946 μs | 98.113 μs |  8.63 |    0.09 | 1046.8750 | 1015.6250 | 1015.6250 | 12012.7 KB |       14.38 |
| Hashing               | 1000      | 1,002.44 μs |    65.652 μs |  3.599 μs |  1.03 |    0.01 |   70.3125 |   70.3125 |   70.3125 |  570.75 KB |        0.68 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.VectorizerIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.51GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method   | Documents | Mean       | Error       | StdDev     | Ratio | RatioSD | Gen0       | Gen1       | Gen2       | Allocated | Alloc Ratio |
|--------- |---------- |-----------:|------------:|-----------:|------:|--------:|-----------:|-----------:|-----------:|----------:|------------:|
| **Lodestar** | **200**       |   **2.678 ms** |   **0.4943 ms** |  **0.0271 ms** |  **1.00** |    **0.01** |   **152.3438** |   **152.3438** |   **152.3438** |   **1.78 MB** |        **1.00** |
| MlNet    | 200       |  32.946 ms |  40.4666 ms |  2.2181 ms | 12.30 |    0.73 |  5142.8571 |  5142.8571 |  5142.8571 |  28.36 MB |       15.89 |
|          |           |            |             |            |       |         |            |            |            |           |             |
| **Lodestar** | **1000**      |  **11.914 ms** |   **8.3585 ms** |  **0.4582 ms** |  **1.00** |    **0.05** |  **1500.0000** |  **1500.0000** |  **1500.0000** |   **8.11 MB** |        **1.00** |
| MlNet    | 1000      | 216.468 ms | 232.2258 ms | 12.7291 ms | 18.19 |    1.11 | 78000.0000 | 78000.0000 | 78000.0000 | 324.37 MB |       40.00 |

<!-- markdownlint-enable MD060 -->

## Against rapidfuzz, in this same run

Both sides on this VM in these minutes, which is what makes the ratio readable where the absolutes are not.

- `survival-aalen`
- `metrics`
- `persistence`
- `stats`
- `splitters`
- `glm`
- `var`
- `iv`
- `panel`

### compare-glm

```text
Python: {'scipy': '1.18.1', 'statsmodels': '0.15.0', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| glm_negative_binomial_n1000 | 0.197 | 1.379 | 7.00x | 0.197 | 1.379 | 7.00x |
| glm_gamma_n1000 | 0.239 | 1.749 | 7.32x | 0.239 | 1.749 | 7.32x |
| glm_poisson_exposure_n1000 | 0.208 | 1.605 | 7.72x | 0.208 | 1.605 | 7.72x |
| mnlogit_n1000 | 0.421 | 6.895 | 16.39x | 0.421 | 6.894 | 16.39x |
| glm_negative_binomial_n10000 | 1.777 | 5.600 | 3.15x | 1.780 | 5.600 | 3.15x |
| glm_gamma_n10000 | 2.010 | 6.563 | 3.26x | 2.013 | 6.562 | 3.26x |
| glm_poisson_exposure_n10000 | 2.251 | 6.615 | 2.94x | 2.254 | 6.615 | 2.93x |
| mnlogit_n10000 | 4.244 | 36.844 | 8.68x | 4.246 | 36.843 | 8.68x |
| glm_negative_binomial_n100000 | 19.099 | 60.702 | 3.18x | 19.440 | 238.475 | 12.27x |
| glm_gamma_n100000 | 21.929 | 68.746 | 3.14x | 22.265 | 274.093 | 12.31x |
| glm_poisson_exposure_n100000 | 30.680 | 66.610 | 2.17x | 31.493 | 258.685 | 8.21x |
| mnlogit_n100000 | 43.072 | 355.719 | 8.26x | 43.262 | 861.743 | 19.92x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-iv

```text
Python: {'linearmodels': '7.0', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| 2sls_robust_n1000 | 0.855 | 25.712 | 30.08x | 0.855 | 25.711 | 30.08x |
| liml_robust_n1000 | 0.933 | 25.660 | 27.51x | 0.933 | 25.659 | 27.51x |
| gmm_robust_n1000 | 0.862 | 25.548 | 29.64x | 0.862 | 25.547 | 29.64x |
| 2sls_kernel_n1000 | 4.886 | 27.291 | 5.59x | 4.886 | 27.289 | 5.58x |
| 2sls_clustered_n1000 | 0.836 | 26.866 | 32.13x | 0.836 | 26.866 | 32.13x |
| 2sls_robust_n10000 | 8.998 | 126.831 | 14.10x | 9.248 | 253.566 | 27.42x |
| liml_robust_n10000 | 9.945 | 129.807 | 13.05x | 10.239 | 258.814 | 25.28x |
| gmm_robust_n10000 | 8.893 | 125.211 | 14.08x | 9.154 | 250.457 | 27.36x |
| 2sls_kernel_n10000 | 52.629 | 135.698 | 2.58x | 52.951 | 270.647 | 5.11x |
| 2sls_clustered_n10000 | 8.307 | 135.308 | 16.29x | 8.505 | 270.786 | 31.84x |
| 2sls_robust_n100000 | 104.219 | 1540.043 | 14.78x | 107.083 | 5437.055 | 50.77x |
| liml_robust_n100000 | 116.638 | 1562.174 | 13.39x | 120.898 | 5465.459 | 45.21x |
| gmm_robust_n100000 | 112.521 | 1434.953 | 12.75x | 113.740 | 5127.962 | 45.08x |
| 2sls_kernel_n100000 | 1974.631 | 1995.153 | 1.01x | 1977.386 | 7302.708 | 3.69x |
| 2sls_clustered_n100000 | 99.220 | 1561.728 | 15.74x | 101.101 | 5673.016 | 56.11x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-metrics

```text
Python: {'scikit-learn': '1.9.1', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| confusion_matrix_n1000_k2 | 0.002 | 0.422 | 181.94x | 0.002 | 0.422 | 181.94x |
| accuracy_n1000_k2 | 0.000 | 0.226 | 3728.89x | 0.000 | 0.226 | 3727.40x |
| precision_recall_f1_macro_n1000_k2 | 0.002 | 0.750 | 308.90x | 0.002 | 0.750 | 308.90x |
| classification_report_n1000_k2 | 0.004 | 2.919 | 813.97x | 0.004 | 2.919 | 813.97x |
| roc_auc_binary_n1000_k2 | 0.009 | 0.805 | 94.12x | 0.009 | 0.805 | 94.12x |
| balanced_accuracy_n1000_k2 | 0.002 | 0.447 | 189.50x | 0.002 | 0.447 | 189.50x |
| matthews_n1000_k2 | 0.002 | 0.848 | 360.24x | 0.002 | 0.848 | 360.23x |
| cohen_kappa_n1000_k2 | 0.002 | 0.467 | 197.54x | 0.002 | 0.467 | 197.54x |
| mse_n1000_k2 | 0.000 | 0.123 | 404.64x | 0.000 | 0.123 | 404.64x |
| mae_n1000_k2 | 0.000 | 0.123 | 410.06x | 0.000 | 0.123 | 410.06x |
| median_ae_n1000_k2 | 0.003 | 0.125 | 47.82x | 0.003 | 0.125 | 47.82x |
| r2_n1000_k2 | 0.001 | 0.145 | 186.58x | 0.001 | 0.145 | 186.57x |
| confusion_matrix_n1000_k10 | 0.002 | 0.428 | 222.33x | 0.002 | 0.428 | 222.33x |
| accuracy_n1000_k10 | 0.000 | 0.227 | 3747.32x | 0.000 | 0.227 | 3747.30x |
| precision_recall_f1_macro_n1000_k10 | 0.002 | 0.754 | 345.29x | 0.002 | 0.754 | 345.30x |
| classification_report_n1000_k10 | 0.005 | 2.944 | 567.44x | 0.005 | 2.944 | 567.45x |
| roc_auc_ovr_macro_n1000_k10 | 0.323 | 4.336 | 13.42x | 0.323 | 4.336 | 13.42x |
| balanced_accuracy_n1000_k10 | 0.002 | 0.450 | 203.59x | 0.002 | 0.450 | 203.58x |
| matthews_n1000_k10 | 0.002 | 0.856 | 382.78x | 0.002 | 0.856 | 382.78x |
| cohen_kappa_n1000_k10 | 0.003 | 0.471 | 175.39x | 0.003 | 0.471 | 175.39x |
| mse_n1000_k10 | 0.000 | 0.123 | 405.13x | 0.000 | 0.123 | 405.14x |
| mae_n1000_k10 | 0.000 | 0.123 | 413.01x | 0.000 | 0.123 | 413.01x |
| median_ae_n1000_k10 | 0.003 | 0.125 | 47.77x | 0.003 | 0.125 | 47.76x |
| r2_n1000_k10 | 0.001 | 0.145 | 185.69x | 0.001 | 0.145 | 185.70x |
| confusion_matrix_n100000_k2 | 0.217 | 6.224 | 28.67x | 0.217 | 6.223 | 28.67x |
| accuracy_n100000_k2 | 0.006 | 2.148 | 369.23x | 0.006 | 2.148 | 369.23x |
| precision_recall_f1_macro_n100000_k2 | 0.217 | 7.295 | 33.62x | 0.217 | 7.295 | 33.62x |
| classification_report_n100000_k2 | 0.219 | 15.873 | 72.56x | 0.219 | 15.872 | 72.56x |
| roc_auc_binary_n100000_k2 | 2.204 | 15.851 | 7.19x | 2.204 | 15.850 | 7.19x |
| balanced_accuracy_n100000_k2 | 0.217 | 6.256 | 28.83x | 0.217 | 6.256 | 28.83x |
| matthews_n100000_k2 | 0.217 | 12.593 | 58.07x | 0.217 | 12.592 | 58.07x |
| cohen_kappa_n100000_k2 | 0.217 | 6.287 | 28.97x | 0.217 | 6.286 | 28.97x |
| mse_n100000_k2 | 0.029 | 0.204 | 6.97x | 0.029 | 0.204 | 6.97x |
| mae_n100000_k2 | 0.028 | 0.208 | 7.34x | 0.028 | 0.208 | 7.34x |
| median_ae_n100000_k2 | 0.316 | 1.063 | 3.37x | 0.330 | 1.063 | 3.22x |
| r2_n100000_k2 | 0.074 | 0.302 | 4.10x | 0.074 | 0.302 | 4.10x |
| confusion_matrix_n100000_k10 | 0.180 | 6.209 | 34.43x | 0.180 | 6.209 | 34.43x |
| accuracy_n100000_k10 | 0.006 | 2.145 | 374.22x | 0.006 | 2.145 | 374.20x |
| precision_recall_f1_macro_n100000_k10 | 0.178 | 7.658 | 42.99x | 0.178 | 7.658 | 42.99x |
| classification_report_n100000_k10 | 0.183 | 17.380 | 95.06x | 0.183 | 17.379 | 95.06x |
| roc_auc_ovr_macro_n100000_k10 | 14.129 | 127.954 | 9.06x | 14.128 | 127.947 | 9.06x |
| balanced_accuracy_n100000_k10 | 0.180 | 6.226 | 34.50x | 0.180 | 6.226 | 34.50x |
| matthews_n100000_k10 | 0.181 | 12.949 | 71.69x | 0.181 | 12.949 | 71.68x |
| cohen_kappa_n100000_k10 | 0.180 | 6.256 | 34.77x | 0.180 | 6.256 | 34.77x |
| mse_n100000_k10 | 0.029 | 0.205 | 6.98x | 0.029 | 0.205 | 6.98x |
| mae_n100000_k10 | 0.029 | 0.210 | 7.35x | 0.029 | 0.210 | 7.35x |
| median_ae_n100000_k10 | 0.342 | 1.060 | 3.10x | 0.372 | 1.060 | 2.85x |
| r2_n100000_k10 | 0.073 | 0.303 | 4.13x | 0.073 | 0.303 | 4.13x |
| confusion_matrix_n1000000_k2 | 2.182 | 59.030 | 27.05x | 2.182 | 59.018 | 27.05x |
| accuracy_n1000000_k2 | 0.074 | 19.473 | 263.47x | 0.074 | 19.465 | 263.38x |
| precision_recall_f1_macro_n1000000_k2 | 2.184 | 66.712 | 30.54x | 2.184 | 66.704 | 30.54x |
| classification_report_n1000000_k2 | 2.281 | 133.184 | 58.40x | 2.281 | 133.163 | 58.39x |
| roc_auc_binary_n1000000_k2 | 34.456 | 179.576 | 5.21x | 34.452 | 179.555 | 5.21x |
| balanced_accuracy_n1000000_k2 | 2.182 | 58.929 | 27.00x | 2.182 | 58.924 | 27.00x |
| matthews_n1000000_k2 | 2.184 | 120.191 | 55.03x | 2.184 | 120.081 | 54.98x |
| cohen_kappa_n1000000_k2 | 2.185 | 59.071 | 27.04x | 2.184 | 59.067 | 27.04x |
| mse_n1000000_k2 | 0.297 | 0.828 | 2.79x | 0.297 | 0.828 | 2.79x |
| mae_n1000000_k2 | 0.288 | 1.275 | 4.42x | 0.288 | 1.275 | 4.42x |
| median_ae_n1000000_k2 | 3.689 | 9.183 | 2.49x | 3.883 | 9.182 | 2.36x |
| r2_n1000000_k2 | 0.741 | 1.481 | 2.00x | 0.741 | 1.481 | 2.00x |
| confusion_matrix_n1000000_k10 | 1.785 | 59.189 | 33.15x | 1.785 | 59.185 | 33.15x |
| accuracy_n1000000_k10 | 0.072 | 19.493 | 269.45x | 0.072 | 19.486 | 269.36x |
| precision_recall_f1_macro_n1000000_k10 | 1.783 | 70.158 | 39.34x | 1.783 | 70.142 | 39.33x |
| classification_report_n1000000_k10 | 1.787 | 147.750 | 82.67x | 1.787 | 147.744 | 82.67x |
| balanced_accuracy_n1000000_k10 | 1.790 | 58.772 | 32.83x | 1.790 | 58.769 | 32.83x |
| matthews_n1000000_k10 | 1.804 | 124.355 | 68.95x | 1.803 | 124.343 | 68.95x |
| cohen_kappa_n1000000_k10 | 1.794 | 58.780 | 32.76x | 1.794 | 58.777 | 32.76x |
| mse_n1000000_k10 | 0.299 | 0.786 | 2.63x | 0.299 | 0.786 | 2.63x |
| mae_n1000000_k10 | 0.290 | 1.315 | 4.54x | 0.290 | 1.314 | 4.53x |
| median_ae_n1000000_k10 | 3.039 | 9.242 | 3.04x | 3.111 | 9.242 | 2.97x |
| r2_n1000000_k10 | 0.747 | 1.415 | 1.89x | 0.747 | 1.415 | 1.89x |

ratio > 1 means Lodestar is faster. cpu is the merge gate for this branch
(docs/guides/performance.md): every operation, every size, must be >= 1x.

<!-- markdownlint-enable MD060 -->

### compare-panel

```text
Python: {'linearmodels': '7.0', 'numpy': '2.5.5', 'pandas': '2.3.3'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| fe_entity_n1000 | 0.134 | 9.373 | 69.90x | 0.134 | 9.373 | 69.90x |
| fe_twoway_clustered_n1000 | 0.216 | 14.629 | 67.63x | 0.216 | 14.628 | 67.62x |
| fe_kernel_n1000 | 0.141 | 9.755 | 69.05x | 0.141 | 9.752 | 69.03x |
| between_robust_n1000 | 0.080 | 9.727 | 120.86x | 0.080 | 9.726 | 120.86x |
| first_difference_robust_n1000 | 0.141 | 11.506 | 81.42x | 0.141 | 11.506 | 81.42x |
| random_effects_n1000 | 0.140 | 13.148 | 93.72x | 0.140 | 13.147 | 93.72x |
| fe_entity_n10000 | 1.496 | 15.434 | 10.32x | 1.553 | 15.425 | 9.93x |
| fe_twoway_clustered_n10000 | 2.705 | 30.483 | 11.27x | 2.882 | 60.909 | 21.13x |
| fe_kernel_n10000 | 1.655 | 16.009 | 9.68x | 1.680 | 16.008 | 9.53x |
| between_robust_n10000 | 0.852 | 14.687 | 17.24x | 0.854 | 14.687 | 17.21x |
| first_difference_robust_n10000 | 1.604 | 17.454 | 10.88x | 1.608 | 17.451 | 10.85x |
| random_effects_n10000 | 1.612 | 20.622 | 12.79x | 1.632 | 20.621 | 12.64x |
| fe_entity_n100000 | 19.401 | 108.594 | 5.60x | 20.785 | 432.302 | 20.80x |
| fe_twoway_clustered_n100000 | 30.888 | 212.389 | 6.88x | 32.826 | 844.797 | 25.74x |
| fe_kernel_n100000 | 20.685 | 90.428 | 4.37x | 21.537 | 359.379 | 16.69x |
| between_robust_n100000 | 11.755 | 95.191 | 8.10x | 12.160 | 379.117 | 31.18x |
| first_difference_robust_n100000 | 19.548 | 103.477 | 5.29x | 21.116 | 411.815 | 19.50x |
| random_effects_n100000 | 19.611 | 127.139 | 6.48x | 20.927 | 507.526 | 24.25x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-persistence

```text
Python: {'tokenizers': '0.23.3', 'sentencepiece': '0.2.3', 'scikit-learn': '1.9.1', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu | C# bytes | Py bytes |
|:---|---:|---:|---:|---:|---:|---:|---:|---:|
| vocab_txt | 3.371 | 5.308 | 1.57x | 3.599 | 5.308 | 1.47x | 228,891 | 228,891 |
| tokenizer_json_wordpiece | 6.973 | 8.860 | 1.27x | 7.204 | 8.859 | 1.23x | 706,526 | 706,526 |
| tokenizer_json_unigram | 6.943 | 25.923 | 3.73x | 7.106 | 25.921 | 3.65x | 1,990,038 | 1,990,038 |
| spiece_model | 4.013 | 9.337 | 2.33x | 4.158 | 9.336 | 2.25x | 347,061 | 347,061 |
| tfidf_save | 1.040 | 1.455 | 1.40x | 1.054 | 1.455 | 1.38x | 581,787 | 591,922 |
| tfidf_load | 2.870 | 2.539 | 0.88x | 2.983 | 2.539 | 0.85x | 581,787 | 591,922 |
| embedding_index_save | 2.063 | 0.797 | 0.39x | 2.206 | 0.797 | 0.36x | 20,589,007 | 15,360,128 |
| embedding_index_save_file | 71.285 | 53.818 | 0.75x | 6.724 | 3.537 | 0.53x | 20,589,007 | 15,360,128 |
| embedding_index_load | 4.270 | 0.807 | 0.19x | 4.718 | 0.805 | 0.17x | 20,589,007 | 15,360,128 |
| embedding_index_load_file | 4.653 | 0.376 | 0.08x | 5.035 | 0.375 | 0.07x | 20,589,007 | 15,360,128 |
| embedding_index_load_memory | 3.598 | 0.774 | 0.22x | 3.983 | 0.774 | 0.19x | 20,589,007 | 15,360,128 |
| embedding_index_ingest_npy | 2.606 | 0.772 | 0.30x | 2.672 | 0.772 | 0.29x | 15,360,128 | 15,360,128 |
| embedding_index_view_floor | 0.000 | 0.000 | 71.93x | 0.000 | 0.000 | 71.93x | 20,589,007 | 15,360,128 |
| embedding_index_save_gzip | 273.914 | 394.657 | 1.44x | 274.776 | 394.605 | 1.44x | 15,250,490 | 14,022,374 |
| embedding_index_load_gzip | 45.446 | 47.533 | 1.05x | 46.047 | 47.531 | 1.03x | 15,250,490 | 14,022,374 |

ratio > 1 means Lodestar is faster. cpu is the honest one: elapsed time
hides work .NET does on background GC threads; CPython is single-threaded.
bytes is what the row wrote or read; a results file from before #378
carries none, and the two columns then disappear rather than read zero.

<!-- markdownlint-enable MD060 -->

### compare-splitters

```text
Python: {'scikit-learn': '1.9.1', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| kfold_n10000 | 0.037 | 0.057 | 1.57x | 0.037 | 0.057 | 1.57x |
| stratified_n10000 | 0.086 | 0.410 | 4.78x | 0.086 | 0.410 | 4.78x |
| traintest_n10000 | 0.003 | 0.099 | 35.12x | 0.003 | 0.099 | 35.12x |
| kfold_seeded_n10000 | 0.139 | 0.396 | 2.84x | 0.139 | 0.396 | 2.84x |
| stratified_seeded_n10000 | 0.164 | 0.798 | 4.86x | 0.164 | 0.798 | 4.86x |
| traintest_seeded_n10000 | 0.036 | 0.214 | 6.02x | 0.036 | 0.214 | 6.02x |
| stratified_traintest_n10000 | 0.480 | 1.389 | 2.89x | 0.480 | 1.389 | 2.89x |
| group_kfold_n10000 | 0.058 | 0.296 | 5.06x | 0.058 | 0.296 | 5.06x |
| stratified_group_kfold_n10000 | 0.123 | 13.441 | 108.97x | 0.123 | 13.440 | 108.96x |
| timeseries_n10000 | 0.000 | 0.007 | 96.70x | 0.000 | 0.007 | 96.70x |
| repeated_kfold_n10000 | 0.663 | 1.171 | 1.77x | 0.662 | 1.171 | 1.77x |
| kfold_n100000 | 0.639 | 1.753 | 2.74x | 0.739 | 1.750 | 2.37x |
| stratified_n100000 | 1.134 | 4.387 | 3.87x | 1.242 | 4.375 | 3.52x |
| traintest_n100000 | 0.161 | 0.188 | 1.17x | 0.162 | 0.188 | 1.16x |
| kfold_seeded_n100000 | 2.603 | 5.185 | 1.99x | 2.722 | 5.185 | 1.90x |
| stratified_seeded_n100000 | 2.906 | 8.326 | 2.87x | 3.011 | 8.326 | 2.76x |
| traintest_seeded_n100000 | 1.477 | 1.093 | 0.74x | 1.504 | 1.093 | 0.73x |
| stratified_traintest_n100000 | 6.047 | 13.597 | 2.25x | 6.113 | 13.592 | 2.22x |
| group_kfold_n100000 | 0.822 | 4.414 | 5.37x | 0.921 | 4.414 | 4.79x |
| stratified_group_kfold_n100000 | 1.499 | 137.922 | 92.03x | 1.611 | 137.914 | 85.60x |
| timeseries_n100000 | 0.000 | 0.028 | 404.74x | 0.000 | 0.028 | 404.75x |
| repeated_kfold_n100000 | 6.977 | 15.014 | 2.15x | 7.075 | 15.001 | 2.12x |
| kfold_n1000000 | 7.629 | 11.970 | 1.57x | 8.407 | 11.969 | 1.42x |
| stratified_n1000000 | 12.945 | 39.387 | 3.04x | 13.954 | 39.386 | 2.82x |
| traintest_n1000000 | 0.491 | 1.119 | 2.28x | 0.580 | 1.116 | 1.92x |
| kfold_seeded_n1000000 | 28.515 | 43.767 | 1.53x | 30.069 | 43.754 | 1.46x |
| stratified_seeded_n1000000 | 34.511 | 69.916 | 2.03x | 36.722 | 69.906 | 1.90x |
| traintest_seeded_n1000000 | 15.685 | 9.497 | 0.61x | 16.142 | 9.494 | 0.59x |
| stratified_traintest_n1000000 | 70.540 | 140.961 | 2.00x | 70.903 | 140.937 | 1.99x |
| group_kfold_n1000000 | 8.392 | 34.722 | 4.14x | 9.038 | 34.718 | 3.84x |
| stratified_group_kfold_n1000000 | 16.223 | 1355.993 | 83.59x | 17.120 | 1354.578 | 79.12x |
| timeseries_n1000000 | 0.000 | 0.230 | 4197.21x | 0.000 | 0.229 | 4190.23x |
| repeated_kfold_n1000000 | 76.677 | 126.520 | 1.65x | 78.780 | 126.446 | 1.61x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-stats

```text
Python: {'scipy': '1.18.1', 'statsmodels': '0.15.0', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| welch_t_n1000 | 0.004 | 0.300 | 70.13x | 0.004 | 0.299 | 70.12x |
| mann_whitney_n1000 | 0.013 | 0.254 | 19.23x | 0.013 | 0.254 | 19.20x |
| chi_square_n1000 | 0.000 | 0.127 | 1444.49x | 0.000 | 0.127 | 1444.51x |
| fligner_n1000 | 0.036 | 0.278 | 7.63x | 0.036 | 0.278 | 7.63x |
| anderson_ksamp_n1000 | 0.035 | 0.160 | 4.54x | 0.035 | 0.160 | 4.54x |
| spearman_matrix_n1000 | 0.047 | 0.275 | 5.87x | 0.047 | 0.275 | 5.87x |
| pointbiserial_n1000 | 0.006 | 0.220 | 36.95x | 0.006 | 0.220 | 36.95x |
| welch_t_n10000 | 0.025 | 0.324 | 12.78x | 0.025 | 0.324 | 12.78x |
| mann_whitney_n10000 | 0.239 | 1.477 | 6.19x | 0.239 | 1.477 | 6.19x |
| chi_square_n10000 | 0.001 | 0.129 | 191.03x | 0.001 | 0.129 | 191.03x |
| fligner_n10000 | 0.584 | 1.837 | 3.15x | 0.624 | 1.837 | 2.94x |
| anderson_ksamp_n10000 | 0.957 | 2.279 | 2.38x | 1.024 | 2.279 | 2.23x |
| spearman_matrix_n10000 | 0.856 | 2.660 | 3.11x | 0.884 | 2.660 | 3.01x |
| pointbiserial_n10000 | 0.056 | 0.250 | 4.42x | 0.056 | 0.250 | 4.42x |
| welch_t_n100000 | 0.241 | 0.542 | 2.25x | 0.241 | 0.542 | 2.25x |
| mann_whitney_n100000 | 3.195 | 16.184 | 5.06x | 3.195 | 16.184 | 5.07x |
| chi_square_n100000 | 0.008 | 0.137 | 18.12x | 0.008 | 0.137 | 18.12x |
| fligner_n100000 | 7.579 | 19.673 | 2.60x | 7.929 | 19.672 | 2.48x |
| anderson_ksamp_n100000 | 7.661 | 25.134 | 3.28x | 7.905 | 25.133 | 3.18x |
| spearman_matrix_n100000 | 7.838 | 31.254 | 3.99x | 8.182 | 31.254 | 3.82x |
| pointbiserial_n100000 | 0.830 | 0.683 | 0.82x | 0.837 | 2.717 | 3.24x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-survival-aalen

```text
Python: {'lifelines': '0.30.3', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| fit_1000 | 0.259 | 30.533 | 117.68x | 0.259 | 121.708 | 469.12x |
| fit_penalised_weighted_1000 | 0.261 | 33.042 | 126.57x | 0.261 | 131.534 | 503.89x |
| predict_survival_1000 | 0.498 | 0.917 | 1.84x | 0.499 | 0.917 | 1.84x |
| fit_10000 | 4.828 | 330.413 | 68.44x | 4.921 | 673.628 | 136.88x |
| fit_penalised_weighted_10000 | 4.753 | 339.392 | 71.41x | 4.961 | 682.842 | 137.63x |
| predict_survival_10000 | 1.893 | 1.325 | 0.70x | 2.030 | 5.291 | 2.61x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-var

```text
Python: {'scipy': '1.18.1', 'statsmodels': '0.15.0', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| var_n1000 | 0.022 | 1.255 | 58.27x | 0.022 | 1.255 | 58.27x |
| var_n10000 | 0.277 | 8.335 | 30.11x | 0.279 | 8.334 | 29.86x |
| var_n100000 | 2.206 | 87.231 | 39.54x | 2.299 | 87.222 | 37.94x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

## Classes selected, and not reached tonight

The run stops starting them when the time left cannot hold one, so these were carried to the next run rather than measured badly or killed mid-flight. They are asked for first tomorrow whether or not anything else changes.

- `BitParallelEditDistanceBenchmarks`
- `ChainedProductBenchmarks`
- `DistributionIncumbentBenchmarks`
- `DistributionTailBenchmarks`
- `EncoderIncumbentBenchmarks`
- `GlmBenchmarks`
- `GlmOffsetBenchmarks`
- `GlmPoissonBenchmarks`
- `GlsBenchmarks`
- `HacClusterBenchmarks`
- `MathNetInteropBenchmarks`
- `MultinomialLogitBenchmarks`
- `OlsBenchmarks`
- `QuantileBenchmarks`
- `RankTestBenchmarks`
- `RobustCovarianceBenchmarks`
- `ScalerIncumbentBenchmarks`
- `SerialCorrelationBenchmarks`
- `SplitterIncumbentBenchmarks`
- `StationarityBenchmarks`
- `StatsBenchmarks`
- `TextRankBenchmarks`
- `TransformerIncumbentBenchmarks`
- `VectorAutoregressionBenchmarks`
- `WeightedLeastSquaresBenchmarks`

## Comparisons selected, and not reached tonight

The run stops starting them when the time left cannot hold one, so these were carried to the next run rather than measured badly or killed mid-flight. They are asked for first tomorrow whether or not anything else changes.

- `cluster-weighted`
- `cox-extended`
- `cross-conformal`
- `ols`
- `onehot`
- `survival-family`
- `survival-parametric`

## Asked for last

Each was cut at its phase's stop, tonight or on an earlier night and not run since, or left unsettled by a step that died. They are asked for after everything else, so one that does not fit the window takes only what the rest leave.

- `CosineTopKSelectionBenchmarks`
- `TiledCosineTopKBenchmarks`
- `TiledMinHashSignaturesBenchmarks`
- `TiledSparseDenseProductBenchmarks`

## Ratios that moved

Read against `bench/nightly/ratios.csv` by `tools/nightly_series.py`, under the thresholds that script sets. A ratio moves when either side of it does: read its baseline before calling a movement a regression.

**New tonight: 22.** Each of these had not moved on its previous reading.

| class | parameters | method | kind | tonight | against | change | threshold |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| `FuzzIncumbentBenchmarks` | Operation=PartialRatio | `FuzzySharp` | step | 0.77 | 13.64 | -94% | 30% |
| `FuzzIncumbentBenchmarks` | Operation=TokenSetRatio | `FuzzySharp` | step | 0.41 | 2.23 | -82% | 30% |
| `FuzzIncumbentBenchmarks` | Operation=WRatio | `FuzzySharp` | step | 0.82 | 4.17 | -80% | 30% |
| `Bm25Benchmarks` | Documents=20000 | `LuceneFromText` | step | 8262.04 | 4844.03 | +71% | 47% |
| `FuzzIncumbentBenchmarks` | Operation=Ratio | `FuzzySharp` | step | 0.97 | 2.22 | -56% | 30% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `Lodestar_FisherExact` | drift | 0.009 | 0.006 | +50% | 20% |
| `LeastSquaresRoutingBenchmarks` | Regressors=250 | `MathNet_Qr` | drift | 9.09 | 6.58 | +38% | 20% |
| `PartialFitBenchmarks` | RowCount=10000, BatchCount=10 | `SparseFit` | drift | 0.22 | 0.36 | -36% | 20% |
| `PartialFitBenchmarks` | RowCount=10000, BatchCount=100 | `SparseFit` | drift | 0.22 | 0.35 | -34% | 20% |
| `VectorizerBenchmarks` | Documents=200 | `CountBigrams` | step | 3.92 | 2.99 | +31% | 30% |
| `VarianceAndFitBenchmarks` | GroupSize=100 | `Lodestar_ClopperPearson` | drift | 2.07 | 1.51 | +30% | 20% |
| `CorrelationBenchmarks` | PairCount=10000 | `Lodestar_Spearman` | drift | 9.49 | 13.67 | -30% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `MetaNumerics_FisherExact` | drift | 0.031 | 0.024 | +29% | 20% |
| `LeastSquaresRoutingBenchmarks` | Regressors=4 | `Lodestar_Fit` | drift | 1.26 | 1.69 | -25% | 20% |
| `CorrelationBenchmarks` | PairCount=10000 | `MetaNumerics_Pearson` | drift | 0.77 | 0.62 | +24% | 20% |
| `LeastSquaresRoutingBenchmarks` | Regressors=4 | `MathNet_Qr` | drift | 3.81 | 5.13 | -23% | 20% |
| `DbscanDimensionBenchmarks` | Shape=10000x8x8 | `NumFlat_Fit` | drift | 11.57 | 14.96 | -23% | 20% |
| `VarianceAndFitBenchmarks` | GroupSize=100 | `Lodestar_Binomial` | drift | 0.35 | 0.27 | +22% | 20% |
| `FuzzCodePointBenchmarks` | — | `TokenSortRatio_EmojiWords` | drift | 0.26 | 0.343 | -22% | 20% |
| `CorrelationBenchmarks` | PairCount=100 | `MetaNumerics_Spearman` | drift | 3.13 | 4 | -21% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=100 | `Lodestar_KruskalWallis` | drift | 1.32 | 1.68 | -21% | 20% |
| `DbscanIncumbentBenchmarks` | Shape=20000x2x10 | `Dbscan_CalculateClusters` | drift | 17.08 | 21.64 | -21% | 20% |

**Still away from their median: 23.** These moved on an earlier run, and their median has not caught up yet.

| class | parameters | method | kind | tonight | against | change | threshold |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| `MetricsIncumbentBenchmarks` | Samples=1000000, Request=AccuracyAlone | `MlNet` | step | 1861.08 | 890.42 | +109% | 63% |
| `MetricsIncumbentBenchmarks` | Samples=100000, Request=AccuracyAlone | `MlNet` | drift | 3896.12 | 2232.53 | +74% | 20% |
| `VarianceAndFitBenchmarks` | GroupSize=10000 | `Lodestar_ClopperPearson` | step | 0.052 | 0.03 | +73% | 30% |
| `VarianceAndFitBenchmarks` | GroupSize=10000 | `Accord_Levene` | step | 5.84 | 3.445 | +70% | 30% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `MetaNumerics_StudentT` | step | 4.953 | 2.988 | +66% | 30% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `MetaNumerics_OneWayAnova` | step | 7.376 | 4.483 | +65% | 30% |
| `VarianceAndFitBenchmarks` | GroupSize=10000 | `Lodestar_AndersonDarling` | step | 6.075 | 3.723 | +63% | 30% |
| `KMeansFitIncumbentBenchmarks` | Shape=50000x8x32 | `MetaNumerics_Fit` | drift | 25.65 | 18.12 | +51% | 20% |
| `VarianceAndFitBenchmarks` | GroupSize=10000 | `Accord_Binomial` | step | 3.203 | 2.135 | +50% | 32% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `MetaNumerics_MannWhitney` | drift | 53.126 | 35.035 | +49% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `Lodestar_KolmogorovSmirnov` | step | 39.954 | 26.851 | +49% | 43% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `MetaNumerics_KruskalWallis` | step | 96.647 | 65.235 | +48% | 40% |
| `MetaNumericsPcaBenchmarks` | Shape=2000x50 | `MetaNumerics_VarianceFraction` | drift | 138.48 | 346.94 | -47% | 20% |
| `MetricsIncumbentBenchmarks` | Samples=1000000, Request=Bundle | `MlNet` | drift | 1.85 | 1.26 | +47% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `MetaNumerics_KolmogorovSmirnov` | step | 56.037 | 38.283 | +46% | 34% |
| `KMeansFitIncumbentBenchmarks` | Shape=10000x16x16 | `MetaNumerics_Fit` | drift | 16.37 | 11.25 | +46% | 20% |
| `MetaNumericsPcaBenchmarks` | Shape=2000x10 | `MetaNumerics_VarianceFraction` | drift | 739.82 | 1500.53 | -45% | 20% |
| `MetricsIncumbentBenchmarks` | Samples=100000, Request=Bundle | `MlNet` | drift | 4.78 | 3.36 | +42% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=100 | `Lodestar_ChiSquare` | drift | 0.02 | 0.03 | -33% | 20% |
| `VarianceAndFitBenchmarks` | GroupSize=10000 | `Lodestar_Binomial` | step | 0.004 | 0.003 | +33% | 30% |
| `KMeansFitIncumbentBenchmarks` | Shape=10000x2x8 | `NumFlat_Fit` | drift | 5.83 | 4.74 | +29% | 20% |
| `VarianceAndFitBenchmarks` | GroupSize=100 | `Accord_Binomial` | drift | 1.64 | 1.32 | +24% | 20% |
| `KMeansFitIncumbentBenchmarks` | Shape=10000x2x8 | `MetaNumerics_Fit` | drift | 3.47 | 2.86 | +21% | 20% |
