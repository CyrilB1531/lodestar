# Nightly benchmark run

<!-- nightly-baseline: b0b214a25e3066486d1255474650ff982749ce19 -->
<!-- nightly-owed: AddedTokenScanBenchmarks BertNormalizerBenchmarks BitParallelEditDistanceBenchmarks BkTreeNearestBenchmarks Bm25Benchmarks ChainedProductBenchmarks ClassificationReportBenchmarks ClassifierCurveBenchmarks ClusteringAgreementBenchmarks CosineTopKSelectionBenchmarks CoxBenchmarks DamerauLevenshteinBenchmarks DecompositionWidthBenchmarks DistributionIncumbentBenchmarks DistributionTailBenchmarks DoubleMetaphoneBenchmarks EmbeddingSearchBenchmarks EmbeddingSearchHelpersBenchmarks EncoderIncumbentBenchmarks FilteredVectorSearchBenchmarks GlmBenchmarks GlmNegativeBinomialBenchmarks GlmOffsetBenchmarks GlmPoissonBenchmarks GlsBenchmarks HacClusterBenchmarks HouseholderQrBenchmarks KolmogorovDurbinBenchmarks KsExactTableBenchmarks LeastSquaresRoutingBenchmarks MannWhitneyExactBenchmarks MathNetInteropBenchmarks MultiClassRocAucBenchmarks MultilabelConfusionMatrixBenchmarks MultinomialLogitBenchmarks OlsBenchmarks OsaBenchmarks PartitionValidityBenchmarks PrecompiledNormalizerBenchmarks ProcessExtractBenchmarks QgramBenchmarks QuantileBenchmarks RankTestBenchmarks RankingMetricsBenchmarks RatcliffObershelpBenchmarks RobustCovarianceBenchmarks RobustScalerSparseBenchmarks ScalerIncumbentBenchmarks SentencePieceBpeLineageBenchmarks SerialCorrelationBenchmarks SilhouetteBenchmarks SimilaritySketchBenchmarks SplitterIncumbentBenchmarks StationarityBenchmarks StatsBenchmarks SurvivalBenchmarks TextRankBenchmarks TiledCosineTopKBenchmarks TiledMinHashSignaturesBenchmarks TiledSparseDenseProductBenchmarks TokenPatternBenchmarks TopKAccuracyBenchmarks TransformerIncumbentBenchmarks VectorAutoregressionBenchmarks VectorMathBenchmarks VectorStoreChurnBenchmarks VectorizerBenchmarks WeightedLeastSquaresBenchmarks cluster-weighted cox-extended cross-conformal glm iv nmf-transform ols onehot panel survival-aalen survival-family survival-parametric var -->
<!-- nightly-cut: TiledCosineTopKBenchmarks TiledSparseDenseProductBenchmarks -->

> **Generated. Do not edit.** Produced by `.github/workflows/bench-nightly.yml`; every edit is
> overwritten by the next run. The curated figures, measured on a named machine, are in
> [performance](performance.md). The last known reading for a method quiet tonight is in
> [benchmark_latest](benchmark_latest.md).

**Read the ratios, not the means.** These run on a GitHub hosted runner: a shared VM whose
hardware differs from night to night and whose neighbours are unknown. An absolute figure here
is not comparable to the performance page, and not reliably comparable to yesterday's. A ratio
against a baseline measured in the same run, on the same VM, in the same minute, is.

## This run

- Commit: `b0b214a25e3066486d1255474650ff982749ce19`
- Previous run: `b0b214a25e3066486d1255474650ff982749ce19`
- Runner: Linux / X64 (GitHub hosted)

## Classes re-run

Selected by `tools/select_benchmarks.py` from the sources that changed since the previous run, and what earlier nights owed:

- `BatchEmbeddingBenchmarks`
- `BkTreeBenchmarks`
- `BlockedTableBenchmarks`
- `BpeBenchmarks`
- `BpeScalingBenchmarks`
- `BpeWordCacheBenchmarks`
- `BucketRouteDiagnostics`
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
- `CdistIncumbentBenchmarks`
- `CdistCutoffBenchmarks`
- `FuzzCodePointBenchmarks`
- `MetaNumericsPcaBenchmarks`
- `VarianceAndFitBenchmarks`
- `CorrelationBenchmarks`
- `MetaNumericsStatsBenchmarks`
- `KsAutoBenchmarks`
- `MetricsIncumbentBenchmarks`
- `TokenizerIncumbentBenchmarks`
- `VectorizerIncumbentBenchmarks`
- `IndelBenchmarks`
- `IndelPatternBenchmarks`
- `IndelCodePointBenchmarks`
- `LcsGateBenchmarks`
- `LevenshteinBenchmarks`
- `LevenshteinIncumbentBenchmarks`
- `LevenshteinCodePointBenchmarks`
- `MetricsBenchmarks`
- `ManyLabelsMetricsBenchmarks`
- `RegressionMetricsBenchmarks`
- `MyersGateBenchmarks`
- `PartialRatioLongNeedleBenchmarks`
- `AsyncArtifactBenchmarks`
- `ArtifactTimeBenchmarks`
- `ArtifactLoadOnlyBenchmarks`
- `SmallArtifactBenchmarks`
- `PersistenceBenchmarks`
- `StopWordBenchmarks`

### Lodestar.Stats.Benchmarks.CorrelationBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                         | PairCount | Mean             | Error           | StdDev        | Ratio    | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|------------------------------- |---------- |-----------------:|----------------:|--------------:|---------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar_Pearson**               | **100**       |         **981.4 ns** |        **19.95 ns** |       **1.09 ns** |     **1.00** |    **0.00** |        **-** |        **-** |        **-** |         **-** |          **NA** |
| MetaNumerics_Pearson           | 100       |         798.9 ns |        44.07 ns |       2.42 ns |     0.81 |    0.00 |   0.0095 |        - |        - |     168 B |          NA |
| Lodestar_Spearman              | 100       |       2,620.4 ns |       427.81 ns |      23.45 ns |     2.67 |    0.02 |   0.2441 |        - |        - |    4144 B |          NA |
| MetaNumerics_Spearman          | 100       |       3,657.7 ns |       600.26 ns |      32.90 ns |     3.73 |    0.03 |   0.1183 |        - |        - |    2024 B |          NA |
| Lodestar_KendallTau            | 100       |       5,373.5 ns |     2,467.11 ns |     135.23 ns |     5.48 |    0.12 |        - |        - |        - |         - |          NA |
| MetaNumerics_KendallTau        | 100       |      10,717.1 ns |     2,801.38 ns |     153.55 ns |    10.92 |    0.14 |        - |        - |        - |     152 B |          NA |
| Lodestar_KendallTau_Asymptotic | 100       |       5,367.7 ns |       104.04 ns |       5.70 ns |     5.47 |    0.01 |        - |        - |        - |         - |          NA |
|                                |           |                  |                 |               |          |         |          |          |          |           |             |
| **Lodestar_Pearson**               | **10000**     |      **85,527.8 ns** |     **2,262.74 ns** |     **124.03 ns** |     **1.00** |    **0.00** |        **-** |        **-** |        **-** |         **-** |          **NA** |
| MetaNumerics_Pearson           | 10000     |      56,732.0 ns |     1,438.37 ns |      78.84 ns |     0.66 |    0.00 |        - |        - |        - |     168 B |          NA |
| Lodestar_Spearman              | 10000     |   1,118,005.9 ns |   156,391.89 ns |   8,572.37 ns |    13.07 |    0.09 | 166.0156 | 166.0156 | 166.0156 | 1324850 B |          NA |
| MetaNumerics_Spearman          | 10000     |   1,945,340.8 ns |    14,238.73 ns |     780.47 ns |    22.75 |    0.03 |   7.8125 |        - |        - |  160427 B |          NA |
| Lodestar_KendallTau            | 10000     |   2,114,508.9 ns |    39,525.02 ns |   2,166.50 ns |    24.72 |    0.04 |        - |        - |        - |         - |          NA |
| MetaNumerics_KendallTau        | 10000     | 287,776,752.3 ns | 3,577,357.12 ns | 196,087.02 ns | 3,364.72 |    4.67 |        - |        - |        - |         - |          NA |
| Lodestar_KendallTau_Asymptotic | 10000     |   2,123,215.8 ns |    30,332.85 ns |   1,662.65 ns |    24.82 |    0.04 |        - |        - |        - |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.KsAutoBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method            | SampleSize | Mean        | Error      | StdDev   | Ratio | Gen0   | Allocated | Alloc Ratio |
|------------------ |----------- |------------:|-----------:|---------:|------:|-------:|----------:|------------:|
| **Before_Asymptotic** | **1000**       |    **32.42 μs** |   **6.333 μs** | **0.347 μs** |  **1.00** | **0.9155** |  **15.73 KB** |        **1.00** |
| After_Auto        | 1000       |    35.03 μs |   1.664 μs | 0.091 μs |  1.08 | 0.9155 |  15.67 KB |        1.00 |
|                   |            |             |            |          |       |        |           |             |
| **Before_Asymptotic** | **10000**      | **1,998.96 μs** | **100.912 μs** | **5.531 μs** |  **1.00** | **7.8125** |  **156.3 KB** |        **1.00** |
| After_Auto        | 10000      | 1,448.66 μs |  37.713 μs | 2.067 μs |  0.72 | 7.8125 |  156.3 KB |        1.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.MetaNumericsStatsBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                         | SampleSize | Mean           | Error         | StdDev       | Ratio  | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------- |----------- |---------------:|--------------:|-------------:|-------:|--------:|-------:|----------:|------------:|
| **Lodestar_StudentT**              | **100**        |     **5,250.1 ns** |     **679.18 ns** |     **37.23 ns** |   **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| MetaNumerics_StudentT          | 100        |     2,191.2 ns |     285.65 ns |     15.66 ns |   0.42 |    0.00 | 0.0038 |     104 B |          NA |
| Lodestar_MannWhitney           | 100        |     2,300.8 ns |     502.36 ns |     27.54 ns |   0.44 |    0.01 |      - |         - |          NA |
| MetaNumerics_MannWhitney       | 100        |     3,998.4 ns |     265.90 ns |     14.57 ns |   0.76 |    0.01 | 0.0687 |    1176 B |          NA |
| Lodestar_KruskalWallis         | 100        |     7,729.6 ns |   1,081.70 ns |     59.29 ns |   1.47 |    0.01 |      - |      32 B |          NA |
| MetaNumerics_KruskalWallis     | 100        |     9,651.2 ns |   2,173.89 ns |    119.16 ns |   1.84 |    0.02 | 0.1068 |    1896 B |          NA |
| Lodestar_KolmogorovSmirnov     | 100        |     2,490.2 ns |     234.58 ns |     12.86 ns |   0.47 |    0.00 | 0.0954 |    1648 B |          NA |
| MetaNumerics_KolmogorovSmirnov | 100        |     4,012.3 ns |     125.81 ns |      6.90 ns |   0.76 |    0.00 | 0.0687 |    1168 B |          NA |
| Lodestar_OneWayAnova           | 100        |     1,677.6 ns |      59.87 ns |      3.28 ns |   0.32 |    0.00 | 0.0019 |      32 B |          NA |
| MetaNumerics_OneWayAnova       | 100        |     3,142.6 ns |      83.10 ns |      4.56 ns |   0.60 |    0.00 | 0.0420 |     744 B |          NA |
| Lodestar_Wilcoxon              | 100        |     1,109.1 ns |     348.20 ns |     19.09 ns |   0.21 |    0.00 | 0.0477 |     824 B |          NA |
| MetaNumerics_Wilcoxon          | 100        |     1,052.4 ns |      69.12 ns |      3.79 ns |   0.20 |    0.00 | 0.0572 |     976 B |          NA |
| Lodestar_FisherExact           | 100        |       460.7 ns |      85.77 ns |      4.70 ns |   0.09 |    0.00 |      - |         - |          NA |
| MetaNumerics_FisherExact       | 100        |     1,529.2 ns |      98.24 ns |      5.38 ns |   0.29 |    0.00 | 0.0553 |     944 B |          NA |
| Lodestar_ChiSquare             | 100        |       113.5 ns |      13.55 ns |      0.74 ns |   0.02 |    0.00 | 0.0100 |     168 B |          NA |
| MetaNumerics_ChiSquare         | 100        |       666.7 ns |      47.32 ns |      2.59 ns |   0.13 |    0.00 | 0.0572 |     968 B |          NA |
|                                |            |                |               |              |        |         |        |           |             |
| **Lodestar_StudentT**              | **10000**      |    **62,941.3 ns** |  **15,051.19 ns** |    **825.01 ns** |  **1.000** |    **0.02** |      **-** |         **-** |          **NA** |
| MetaNumerics_StudentT          | 10000      |   178,802.8 ns |      80.80 ns |      4.43 ns |  2.841 |    0.03 |      - |     104 B |          NA |
| Lodestar_MannWhitney           | 10000      |   691,418.4 ns |  96,867.58 ns |  5,309.64 ns | 10.986 |    0.14 |      - |         - |          NA |
| MetaNumerics_MannWhitney       | 10000      | 2,088,374.0 ns | 114,925.94 ns |  6,299.48 ns | 33.183 |    0.38 | 3.9063 |   80382 B |          NA |
| Lodestar_KruskalWallis         | 10000      | 1,441,796.1 ns | 387,674.53 ns | 21,249.75 ns | 22.910 |    0.39 |      - |      35 B |          NA |
| MetaNumerics_KruskalWallis     | 10000      | 3,627,016.8 ns | 216,370.40 ns | 11,859.99 ns | 57.632 |    0.67 | 3.9063 |  120702 B |          NA |
| Lodestar_KolmogorovSmirnov     | 10000      | 1,455,421.6 ns |  57,616.62 ns |  3,158.16 ns | 23.126 |    0.26 | 7.8125 |  160051 B |          NA |
| MetaNumerics_KolmogorovSmirnov | 10000      | 2,158,952.3 ns | 268,993.32 ns | 14,744.43 ns | 34.305 |    0.44 | 3.9063 |   80374 B |          NA |
| Lodestar_OneWayAnova           | 10000      |    85,711.3 ns |     720.82 ns |     39.51 ns |  1.362 |    0.02 |      - |      32 B |          NA |
| MetaNumerics_OneWayAnova       | 10000      |   268,436.8 ns |   6,422.82 ns |    352.06 ns |  4.265 |    0.05 |      - |     745 B |          NA |
| Lodestar_Wilcoxon              | 10000      |   189,015.8 ns |  21,387.03 ns |  1,172.30 ns |  3.003 |    0.04 | 4.6387 |   80056 B |          NA |
| MetaNumerics_Wilcoxon          | 10000      |   379,656.5 ns |  45,902.92 ns |  2,516.09 ns |  6.033 |    0.08 | 4.3945 |   80177 B |          NA |
| Lodestar_FisherExact           | 10000      |       457.6 ns |      17.14 ns |      0.94 ns |  0.007 |    0.00 |      - |         - |          NA |
| MetaNumerics_FisherExact       | 10000      |     1,543.8 ns |     386.79 ns |     21.20 ns |  0.025 |    0.00 | 0.0553 |     944 B |          NA |
| Lodestar_ChiSquare             | 10000      |       113.5 ns |      11.69 ns |      0.64 ns |  0.002 |    0.00 | 0.0100 |     168 B |          NA |
| MetaNumerics_ChiSquare         | 10000      |       674.0 ns |     101.02 ns |      5.54 ns |  0.011 |    0.00 | 0.0572 |     968 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.VarianceAndFitBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                   | GroupSize | Mean           | Error         | StdDev      | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------------------- |---------- |---------------:|--------------:|------------:|------:|--------:|--------:|-------:|----------:|------------:|
| **Lodestar_Levene**          | **100**       |     **2,699.7 ns** |     **576.02 ns** |    **31.57 ns** |  **1.00** |    **0.01** |  **0.3014** |      **-** |    **5072 B** |       **1.000** |
| Accord_Levene            | 100       |     3,980.8 ns |     150.41 ns |     8.24 ns |  1.47 |    0.02 |  0.3204 |      - |    5480 B |       1.080 |
| Lodestar_Bartlett        | 100       |       606.8 ns |       8.29 ns |     0.45 ns |  0.22 |    0.00 |  0.0048 |      - |      80 B |       0.016 |
| Accord_Bartlett          | 100       |     1,153.2 ns |      86.95 ns |     4.77 ns |  0.43 |    0.00 |  0.0095 |      - |     168 B |       0.033 |
| Lodestar_Binomial        | 100       |       810.3 ns |      82.18 ns |     4.50 ns |  0.30 |    0.00 |  0.0029 |      - |      48 B |       0.009 |
| Accord_Binomial          | 100       |     4,489.6 ns |   1,284.72 ns |    70.42 ns |  1.66 |    0.03 |  0.1297 |      - |    2216 B |       0.437 |
| Lodestar_AndersonDarling | 100       |     9,048.2 ns |   1,135.80 ns |    62.26 ns |  3.35 |    0.04 |  0.0458 |      - |    1000 B |       0.197 |
| Accord_AndersonDarling   | 100       |     6,267.3 ns |      81.85 ns |     4.49 ns |  2.32 |    0.02 |  0.0610 |      - |    1096 B |       0.216 |
| Lodestar_ClopperPearson  | 100       |     4,361.9 ns |     542.85 ns |    29.76 ns |  1.62 |    0.02 |       - |      - |      48 B |       0.009 |
|                          |           |                |               |             |       |         |         |        |           |             |
| **Lodestar_Levene**          | **10000**     |   **368,250.0 ns** |  **21,546.11 ns** | **1,181.02 ns** | **1.000** |    **0.00** | **28.3203** |      **-** |  **480272 B** |       **1.000** |
| Accord_Levene            | 10000     | 1,335,581.7 ns |  75,138.01 ns | 4,118.57 ns | 3.627 |    0.01 | 27.3438 | 5.8594 |  480681 B |       1.001 |
| Lodestar_Bartlett        | 10000     |    56,312.5 ns |     686.00 ns |    37.60 ns | 0.153 |    0.00 |       - |      - |      80 B |       0.000 |
| Accord_Bartlett          | 10000     |   112,321.3 ns |   1,730.29 ns |    94.84 ns | 0.305 |    0.00 |       - |      - |     168 B |       0.000 |
| Lodestar_Binomial        | 10000     |     1,042.5 ns |     256.43 ns |    14.06 ns | 0.003 |    0.00 |  0.0019 |      - |      48 B |       0.000 |
| Accord_Binomial          | 10000     |   874,629.4 ns | 139,076.24 ns | 7,623.24 ns | 2.375 |    0.02 | 11.7188 | 2.9297 |  200217 B |       0.417 |
| Lodestar_AndersonDarling | 10000     | 1,433,652.5 ns |  98,053.17 ns | 5,374.62 ns | 3.893 |    0.02 |  3.9063 |      - |   80201 B |       0.167 |
| Accord_AndersonDarling   | 10000     |             NA |            NA |          NA |     ? |       ? |      NA |     NA |        NA |           ? |
| Lodestar_ClopperPearson  | 10000     |    10,986.8 ns |   2,817.95 ns |   154.46 ns | 0.030 |    0.00 |       - |      - |      48 B |       0.000 |

Benchmarks with issues:
  VarianceAndFitBenchmarks.Accord_AndersonDarling: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3) [GroupSize=10000]

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.AgglomerativeIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                 | Rows | Method   | Mean           | Error         | StdDev       | Ratio  | RatioSD | Gen0       | Gen1       | Gen2      | Allocated    | Alloc Ratio |
|----------------------- |----- |--------- |---------------:|--------------:|-------------:|-------:|--------:|-----------:|-----------:|----------:|-------------:|------------:|
| **Lodestar_Fit**           | **500**  | **average**  |     **1,911.1 μs** |     **110.59 μs** |      **6.06 μs** |   **1.00** |    **0.00** |   **246.0938** |   **246.0938** |  **246.0938** |   **1022.55 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | average  |    88,495.4 μs |   7,660.04 μs |    419.87 μs |  46.31 |    0.23 |  3666.6667 |  1500.0000 |  833.3333 |  59880.37 KB |       58.56 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **500**  | **complete** |     **1,839.0 μs** |     **150.23 μs** |      **8.23 μs** |   **1.00** |    **0.01** |   **248.0469** |   **248.0469** |  **248.0469** |    **1022.4 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | complete |    99,176.6 μs |  18,028.39 μs |    988.20 μs |  53.93 |    0.51 |  5000.0000 |  1800.0000 |  800.0000 |  83111.74 KB |       81.29 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **500**  | **single**   |       **775.5 μs** |      **78.25 μs** |      **4.29 μs** |   **1.00** |    **0.01** |     **0.9766** |          **-** |         **-** |     **30.34 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | single   |   140,717.8 μs |  20,853.70 μs |  1,143.06 μs | 181.45 |    1.54 |  4750.0000 |  1750.0000 |  750.0000 |  81289.96 KB |    2,678.88 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **500**  | **ward**     |     **2,216.3 μs** |     **491.43 μs** |     **26.94 μs** |   **1.00** |    **0.01** |   **246.0938** |   **246.0938** |  **246.0938** |    **1022.4 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | ward     |    80,202.6 μs |  10,632.22 μs |    582.79 μs |  36.19 |    0.44 |  3875.0000 |  1750.0000 |  875.0000 |  64191.18 KB |       62.78 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **average**  |    **15,330.6 μs** |   **2,538.39 μs** |    **139.14 μs** |   **1.00** |    **0.01** |   **500.0000** |   **500.0000** |  **500.0000** |   **8925.15 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | average  | 1,550,329.0 μs |  20,762.37 μs |  1,138.06 μs | 101.13 |    0.80 | 35000.0000 | 10000.0000 | 4000.0000 | 537153.95 KB |       60.18 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **complete** |    **14,032.5 μs** |   **2,185.06 μs** |    **119.77 μs** |   **1.00** |    **0.01** |   **500.0000** |   **500.0000** |  **500.0000** |      **8925 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | complete | 2,003,207.1 μs | 281,583.49 μs | 15,434.54 μs | 142.76 |    1.42 | 48000.0000 | 12000.0000 | 4000.0000 | 747352.87 KB |       83.74 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **single**   |     **6,484.1 μs** |      **88.79 μs** |      **4.87 μs** |   **1.00** |    **0.00** |          **-** |          **-** |         **-** |     **89.92 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | single   | 3,034,758.4 μs |  48,395.97 μs |  2,652.75 μs | 468.03 |    0.47 | 47000.0000 | 12000.0000 | 4000.0000 |  732674.2 KB |    8,147.90 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **ward**     |    **17,654.9 μs** |   **6,588.07 μs** |    **361.11 μs** |   **1.00** |    **0.03** |   **500.0000** |   **500.0000** |  **500.0000** |   **8925.01 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | ward     | 1,743,924.4 μs | 322,215.30 μs | 17,661.71 μs |  98.81 |    1.97 | 38000.0000 | 11000.0000 | 4000.0000 | 573623.49 KB |       64.27 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ArtifactLoadOnlyBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method           | Mean     | Error    | StdDev   | Gen0      | Gen1      | Gen2     | Allocated |
|----------------- |---------:|---------:|---------:|----------:|----------:|---------:|----------:|
| CountLoadAsync2M | 26.52 ms | 13.35 ms | 0.732 ms |  750.0000 |  687.5000 | 343.7500 |  21.53 MB |
| CountLoadAsync4M | 50.40 ms | 39.36 ms | 2.158 ms | 1200.0000 | 1100.0000 | 500.0000 |  43.93 MB |
| CountLoad4M      | 46.96 ms | 17.03 ms | 0.934 ms | 1333.3333 | 1250.0000 | 500.0000 |  43.92 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ArtifactTimeBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                | Mean          | Error          | StdDev       | Gen0      | Gen1      | Gen2     | Allocated   |
|---------------------- |--------------:|---------------:|-------------:|----------:|----------:|---------:|------------:|
| CountFitLongDocuments | 181,963.09 μs | 104,483.246 μs | 5,727.079 μs |         - |         - |        - | 54334.63 KB |
| CountSave240K         |     407.37 μs |      87.055 μs |     4.772 μs |    9.2773 |    2.9297 |   2.9297 |   504.66 KB |
| CountSaveAsync240K    |     433.30 μs |     177.197 μs |     9.713 μs |   10.7422 |    4.3945 |   4.3945 |   739.44 KB |
| TfidfSave45K          |      48.31 μs |       1.334 μs |     0.073 μs |    8.3618 |    1.6479 |        - |   137.13 KB |
| TfidfSaveAsync45K     |      50.43 μs |       6.167 μs |     0.338 μs |   11.1084 |         - |        - |   181.88 KB |
| IndexSave942K         |     286.09 μs |      46.235 μs |     2.534 μs |    7.3242 |    0.9766 |   0.9766 |    243.5 KB |
| IndexSaveAsync942K    |     285.49 μs |      62.992 μs |     3.453 μs |    7.8125 |    0.9766 |   0.9766 |   243.62 KB |
| CountLoadAsync2M      |  26,308.48 μs |  24,612.765 μs | 1,349.109 μs |  593.7500 |  562.5000 | 187.5000 | 22049.13 KB |
| CountLoadAsync4M      |  53,823.87 μs |  28,827.863 μs | 1,580.152 μs | 1181.8182 | 1090.9091 | 363.6364 | 44983.59 KB |
| CountLoad4M           |  52,883.97 μs |  26,329.622 μs | 1,443.215 μs | 1181.8182 | 1090.9091 | 363.6364 | 44976.85 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.AsyncArtifactBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                 | Mean          | Error          | StdDev      | Gen0     | Gen1     | Gen2     | Allocated   |
|----------------------- |--------------:|---------------:|------------:|---------:|---------:|---------:|------------:|
| TfidfSaveAsyncSmall    |     14.606 μs |     58.1770 μs |   3.1889 μs |   1.6785 |   0.0916 |        - |    27.43 KB |
| CountSaveAsyncWide     |    499.185 μs |    242.4687 μs |  13.2905 μs |  35.1563 |  29.2969 |  29.2969 |   740.15 KB |
| HashingLoadUndeclared  |      4.985 μs |      0.4353 μs |   0.0239 μs |   5.0964 |        - |        - |    83.87 KB |
| TfidfLoadUndeclared    |     26.440 μs |      4.1566 μs |   0.2278 μs |   7.4158 |   0.8240 |        - |   121.83 KB |
| CountLoadUndeclared24K |    120.633 μs |      9.0932 μs |   0.4984 μs |  16.1133 |   3.1738 |        - |   264.67 KB |
| CountLoadUndeclared78K |    862.606 μs |    490.5859 μs |  26.8907 μs |  39.0625 |  37.1094 |   9.7656 |   656.32 KB |
| CountLoadUndeclared1M  | 11,540.484 μs | 13,779.0140 μs | 755.2743 μs | 515.6250 | 500.0000 | 296.8750 | 10793.85 KB |
| CountSaveAsync1M       |  2,096.670 μs |  1,137.1042 μs |  62.3285 μs | 121.0938 | 113.2813 | 113.2813 |  3162.02 KB |
| IndexSaveAsyncLongHead |  3,328.289 μs |    413.4106 μs |  22.6604 μs |  93.7500 |  89.8438 |  89.8438 |  2124.16 KB |
| CountLoadUndeclared2M  | 22,545.836 μs |  4,230.4960 μs | 231.8878 μs | 875.0000 | 843.7500 | 468.7500 | 22045.21 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BatchEmbeddingBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method             | CorpusSize | Mean       | Error       | StdDev    | Ratio | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------------- |----------- |-----------:|------------:|----------:|------:|--------:|-------:|----------:|------------:|
| **UnitLoop**           | **1**          |   **5.488 μs** |   **0.6172 μs** | **0.0338 μs** |  **1.00** |  **0.1373** |      **-** |   **2.27 KB** |        **1.00** |
| EmbedBatch         | 1          |   6.047 μs |   1.3202 μs | 0.0724 μs |  1.10 |  0.1678 |      - |   2.81 KB |        1.24 |
| EmbedBatchBucketed | 1          |   5.896 μs |   0.5353 μs | 0.0293 μs |  1.07 |  0.1678 |      - |   2.81 KB |        1.24 |
|                    |            |            |             |           |       |         |        |           |             |
| **UnitLoop**           | **8**          |  **55.466 μs** |   **1.3406 μs** | **0.0735 μs** |  **1.00** |  **1.7700** |      **-** |  **29.48 KB** |        **1.00** |
| EmbedBatch         | 8          |  21.585 μs |   4.2331 μs | 0.2320 μs |  0.39 |  1.3428 |      - |  22.38 KB |        0.76 |
| EmbedBatchBucketed | 8          |  21.308 μs |   0.2318 μs | 0.0127 μs |  0.38 |  1.3428 |      - |  22.38 KB |        0.76 |
|                    |            |            |             |           |       |         |        |           |             |
| **UnitLoop**           | **32**         | **219.189 μs** |  **12.1570 μs** | **0.6664 μs** |  **1.00** |  **6.5918** |      **-** | **110.99 KB** |        **1.00** |
| EmbedBatch         | 32         |  80.514 μs |   4.2907 μs | 0.2352 μs |  0.37 |  5.0049 | 0.1221 |  82.75 KB |        0.75 |
| EmbedBatchBucketed | 32         |  69.744 μs |  15.0613 μs | 0.8256 μs |  0.32 |  4.1504 | 0.1221 |  69.23 KB |        0.62 |
|                    |            |            |             |           |       |         |        |           |             |
| **UnitLoop**           | **128**        | **862.445 μs** | **116.7684 μs** | **6.4005 μs** |  **1.00** | **26.3672** |      **-** |  **443.9 KB** |        **1.00** |
| EmbedBatch         | 128        | 319.052 μs |  35.6482 μs | 1.9540 μs |  0.37 | 20.0195 | 2.4414 | 329.78 KB |        0.74 |
| EmbedBatchBucketed | 128        | 263.603 μs |  31.2292 μs | 1.7118 μs |  0.31 | 15.6250 | 1.9531 | 262.27 KB |        0.59 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BkTreeBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method             | Radius | Shape     | Mean      | Error      | StdDev   | Ratio | RatioSD | Allocated  | Alloc Ratio |
|------------------- |------- |---------- |----------:|-----------:|---------:|------:|--------:|-----------:|------------:|
| **LengthFilteredScan** | **1**      | **clustered** | **134.74 ms** |   **2.367 ms** | **0.130 ms** |  **1.00** |    **0.00** |   **27.25 KB** |        **1.00** |
| TreeWithinDistance | 1      | clustered |  65.83 ms |   6.704 ms | 0.367 ms |  0.49 |    0.00 |  103.68 KB |        3.80 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **1**      | **uniform**   | **142.24 ms** |  **76.777 ms** | **4.208 ms** |  **1.00** |    **0.04** |   **23.86 KB** |        **1.00** |
| TreeWithinDistance | 1      | uniform   |  61.70 ms |   1.194 ms | 0.065 ms |  0.43 |    0.01 |  116.47 KB |        4.88 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **2**      | **clustered** | **203.42 ms** |  **64.631 ms** | **3.543 ms** |  **1.00** |    **0.02** |  **103.44 KB** |        **1.00** |
| TreeWithinDistance | 2      | clustered | 245.67 ms |   3.625 ms | 0.199 ms |  1.21 |    0.02 |     259 KB |        2.50 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **2**      | **uniform**   | **207.77 ms** |  **14.703 ms** | **0.806 ms** |  **1.00** |    **0.00** |   **54.65 KB** |        **1.00** |
| TreeWithinDistance | 2      | uniform   | 218.94 ms |   9.098 ms | 0.499 ms |  1.05 |    0.00 |   192.8 KB |        3.53 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **3**      | **clustered** | **271.62 ms** |   **5.711 ms** | **0.313 ms** |  **1.00** |    **0.00** |   **949.9 KB** |        **1.00** |
| TreeWithinDistance | 3      | clustered | 344.22 ms | 100.089 ms | 5.486 ms |  1.27 |    0.02 | 1366.63 KB |        1.44 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **3**      | **uniform**   | **285.74 ms** |  **62.964 ms** | **3.451 ms** |  **1.00** |    **0.01** |  **741.56 KB** |        **1.00** |
| TreeWithinDistance | 3      | uniform   | 321.89 ms |  33.864 ms | 1.856 ms |  1.13 |    0.01 | 1152.95 KB |        1.55 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **4**      | **clustered** | **294.98 ms** |   **9.205 ms** | **0.505 ms** |  **1.00** |    **0.00** | **5113.56 KB** |        **1.00** |
| TreeWithinDistance | 4      | clustered | 398.92 ms |  39.875 ms | 2.186 ms |  1.35 |    0.01 |  7216.2 KB |        1.41 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **4**      | **uniform**   | **300.95 ms** |  **26.771 ms** | **1.467 ms** |  **1.00** |    **0.01** | **5514.13 KB** |        **1.00** |
| TreeWithinDistance | 4      | uniform   | 404.44 ms |  59.143 ms | 3.242 ms |  1.34 |    0.01 |  7964.5 KB |        1.44 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BlockedTableBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | length | Mean          | Error        | StdDev     | Allocated |
|------- |------- |--------------:|-------------:|-----------:|----------:|
| **Latin**  | **1000**   |      **44.79 μs** |     **1.688 μs** |   **0.093 μs** |         **-** |
| Cjk    | 1000   |      63.28 μs |     7.727 μs |   0.424 μs |         - |
| **Latin**  | **10000**  |   **4,112.11 μs** |   **781.257 μs** |  **42.823 μs** |         **-** |
| Cjk    | 10000  |   7,237.49 μs | 1,613.811 μs |  88.458 μs |         - |
| **Latin**  | **65536**  | **184,434.99 μs** | **4,099.969 μs** | **224.733 μs** |         **-** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BpeBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method  | Mean     | Error     | StdDev   | Ratio | RatioSD | Gen0      | Allocated | Alloc Ratio |
|-------- |---------:|----------:|---------:|------:|--------:|----------:|----------:|------------:|
| Unigram | 27.93 ms |  0.991 ms | 0.054 ms |  1.00 |    0.00 |  500.0000 |   8.19 MB |        1.00 |
| Bpe     | 82.42 ms | 10.875 ms | 0.596 ms |  2.95 |    0.02 | 1714.2857 |  28.47 MB |        3.48 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BpeScalingBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                    | Length | Mean      | Error     | StdDev   | Gen0   | Allocated |
|-------------------------- |------- |----------:|----------:|---------:|-------:|----------:|
| **BpeOnOnePathologicalToken** | **512**    |  **18.60 μs** |  **1.848 μs** | **0.101 μs** | **0.4578** |   **7.48 KB** |
| **BpeOnOnePathologicalToken** | **1024**   |  **49.98 μs** | **29.850 μs** | **1.636 μs** | **0.8545** |  **14.53 KB** |
| **BpeOnOnePathologicalToken** | **2048**   | **179.04 μs** | **19.899 μs** | **1.091 μs** | **1.7090** |  **28.58 KB** |
| **BpeOnOnePathologicalToken** | **4096**   | **380.74 μs** | **48.308 μs** | **2.648 μs** | **3.4180** |  **56.63 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BpeWordCacheBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  InvocationCount=1  IterationCount=3  
LaunchCount=1  UnrollFactor=1  WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method            | Mean     | Error     | StdDev    | Allocated |
|------------------ |---------:|----------:|----------:|----------:|
| EncodeUnseenProse | 7.722 ms | 17.599 ms | 0.9647 ms |   1.54 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BucketRouteDiagnostics-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Alphabet | Mean       | Error      | StdDev    | Allocated |
|----------- |--------- |-----------:|-----------:|----------:|----------:|
| **DpGroup**    | **cjk**      |  **19.253 μs** |  **5.3876 μs** | **0.2953 μs** |         **-** |
| MyersGroup | cjk      | 240.060 μs | 66.7586 μs | 3.6593 μs |         - |
| **DpGroup**    | **latin**    |   **9.713 μs** |  **0.7041 μs** | **0.0386 μs** |         **-** |
| MyersGroup | latin    | 133.278 μs | 10.6009 μs | 0.5811 μs |         - |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.CdistCutoffBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                   | Cutoff | Widths | Mean      | Error     | StdDev   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------- |------- |------- |----------:|----------:|---------:|------:|--------:|-------:|----------:|------------:|
| **Lodestar_Cdist_Bounded**   | **0**      | **False**  | **302.69 μs** |  **49.20 μs** | **2.697 μs** |  **1.00** |    **0.01** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 0      | False  | 312.94 μs |  65.25 μs | 3.577 μs |  1.03 |    0.01 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **0**      | **True**   | **354.48 μs** |  **55.65 μs** | **3.050 μs** |  **1.00** |    **0.01** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 0      | True   | 323.49 μs |  27.75 μs | 1.521 μs |  0.91 |    0.01 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **60**     | **False**  | **314.73 μs** |  **76.10 μs** | **4.171 μs** |  **1.00** |    **0.02** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 60     | False  | 311.96 μs |  37.15 μs | 2.036 μs |  0.99 |    0.01 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **60**     | **True**   | **275.94 μs** |  **90.68 μs** | **4.970 μs** |  **1.00** |    **0.02** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 60     | True   | 322.20 μs |  50.97 μs | 2.794 μs |  1.17 |    0.02 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **80**     | **False**  | **304.04 μs** |  **28.99 μs** | **1.589 μs** |  **1.00** |    **0.01** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 80     | False  | 309.91 μs |  18.09 μs | 0.992 μs |  1.02 |    0.01 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **80**     | **True**   | **170.33 μs** |  **48.80 μs** | **2.675 μs** |  **1.00** |    **0.02** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 80     | True   | 319.01 μs |  33.26 μs | 1.823 μs |  1.87 |    0.03 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **90**     | **False**  | **227.52 μs** | **151.92 μs** | **8.327 μs** |  **1.00** |    **0.05** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 90     | False  | 297.00 μs |  54.14 μs | 2.967 μs |  1.31 |    0.04 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **90**     | **True**   |  **90.27 μs** |  **12.29 μs** | **0.674 μs** |  **1.00** |    **0.01** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 90     | True   | 323.43 μs |  88.83 μs | 4.869 μs |  3.58 |    0.05 | 1.9531 |  32.02 KB |        1.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.CdistIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                        | Size | Mean       | Error     | StdDev   | Ratio | RatioSD | Gen0     | Gen1    | Gen2    | Allocated  | Alloc Ratio |
|------------------------------ |----- |-----------:|----------:|---------:|------:|--------:|---------:|--------:|--------:|-----------:|------------:|
| **Lodestar_Cdist**                | **50**   |   **190.0 μs** |  **20.00 μs** |  **1.10 μs** |  **1.00** |    **0.01** |   **0.9766** |       **-** |       **-** |   **19.55 KB** |        **1.00** |
| Lodestar_HandWrittenLoop      | 50   |   174.2 μs |  13.53 μs |  0.74 μs |  0.92 |    0.01 |   0.9766 |       - |       - |   19.55 KB |        1.00 |
| FuzzySharp_ExtractAllPerQuery | 50   |   475.4 μs | 140.80 μs |  7.72 μs |  2.50 |    0.04 |  18.0664 |       - |       - |  301.95 KB |       15.44 |
|                               |      |            |           |          |       |         |          |         |         |            |             |
| **Lodestar_Cdist**                | **200**  | **3,262.3 μs** | **103.98 μs** |  **5.70 μs** |  **1.00** |    **0.00** |  **97.6563** | **97.6563** | **97.6563** |  **312.62 KB** |        **1.00** |
| Lodestar_HandWrittenLoop      | 200  | 3,116.5 μs | 332.56 μs | 18.23 μs |  0.96 |    0.01 |  97.6563 | 97.6563 | 97.6563 |  312.62 KB |        1.00 |
| FuzzySharp_ExtractAllPerQuery | 200  | 7,482.9 μs | 435.93 μs | 23.89 μs |  2.29 |    0.01 | 289.0625 |       - |       - | 4723.45 KB |       15.11 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DbscanDimensionBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method       | Shape     | Mean        | Error     | StdDev   | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated | Alloc Ratio |
|------------- |---------- |------------:|----------:|---------:|------:|--------:|-----------:|----------:|----------:|----------:|------------:|
| **Lodestar_Fit** | **10000x8x8** |   **154.37 ms** | **79.944 ms** | **4.382 ms** |  **1.00** |    **0.04** |  **1750.0000** | **1750.0000** | **1750.0000** |  **29.42 MB** |        **1.00** |
| NumFlat_Fit  | 10000x8x8 | 2,532.56 ms | 81.099 ms | 4.445 ms | 16.41 |    0.41 | 14000.0000 | 8000.0000 | 7000.0000 | 156.32 MB |        5.31 |
|              |           |             |           |          |       |         |            |           |           |           |             |
| **Lodestar_Fit** | **5000x16x8** |    **56.35 ms** |  **3.861 ms** | **0.212 ms** |  **1.00** |    **0.00** |  **1444.4444** | **1444.4444** | **1444.4444** |  **13.95 MB** |        **1.00** |
| NumFlat_Fit  | 5000x16x8 |   812.49 ms | 60.522 ms | 3.317 ms | 14.42 |    0.07 |  5000.0000 | 3000.0000 | 3000.0000 |  59.77 MB |        4.28 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DbscanIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                   | Shape      | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0       | Gen1       | Gen2       | Allocated | Alloc Ratio |
|------------------------- |----------- |------------:|-----------:|----------:|------:|--------:|-----------:|-----------:|-----------:|----------:|------------:|
| **Lodestar_Fit**             | **20000x2x10** |   **178.34 ms** |   **9.811 ms** |  **0.538 ms** |  **1.00** |    **0.00** |  **1333.3333** |  **1333.3333** |  **1333.3333** | **112.66 MB** |        **1.00** |
| NumFlat_Fit              | 20000x2x10 | 6,706.04 ms |  35.917 ms |  1.969 ms | 37.60 |    0.10 | 38000.0000 | 14000.0000 | 11000.0000 | 531.87 MB |        4.72 |
| Dbscan_CalculateClusters | 20000x2x10 | 3,964.49 ms | 248.278 ms | 13.609 ms | 22.23 |    0.09 | 22000.0000 | 12000.0000 | 10000.0000 | 372.13 MB |        3.30 |
|                          |            |             |            |           |       |         |            |            |            |           |             |
| **Lodestar_Fit**             | **5000x2x5**   |    **20.00 ms** |   **2.760 ms** |  **0.151 ms** |  **1.00** |    **0.01** |  **1312.5000** |  **1312.5000** |  **1312.5000** |  **14.16 MB** |        **1.00** |
| NumFlat_Fit              | 5000x2x5   |   494.17 ms |  23.321 ms |  1.278 ms | 24.71 |    0.17 |  4000.0000 |  3000.0000 |  2000.0000 |  66.59 MB |        4.70 |
| Dbscan_CalculateClusters | 5000x2x5   |   263.33 ms |   7.464 ms |  0.409 ms | 13.17 |    0.09 |  3500.0000 |  3500.0000 |  3500.0000 |   40.4 MB |        2.85 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DecompositionBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                                    | Mean      | Error     | StdDev    | Ratio | RatioSD |
|------------------------------------------ |----------:|----------:|----------:|------:|--------:|
| TruncatedSvd_Rank20                       | 12.772 ms | 2.6661 ms | 0.1461 ms |  1.00 |    0.01 |
| Nmf_Rank20                                | 97.504 ms | 8.0154 ms | 0.4394 ms |  7.64 |    0.08 |
| Nmf_Transform                             |  2.990 ms | 0.5705 ms | 0.0313 ms |  0.23 |    0.00 |
| MlNet_ProjectToPrincipalComponents_Rank20 | 24.181 ms | 1.0633 ms | 0.0583 ms |  1.89 |    0.02 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method         | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------- |------------:|-----------:|----------:|------:|--------:|-------:|----------:|------------:|
| Ratio          |    96.94 ns |   0.772 ns |  0.042 ns |  1.00 |    0.00 |      - |         - |          NA |
| PartialRatio   |   749.93 ns |  73.306 ns |  4.018 ns |  7.74 |    0.04 |      - |         - |          NA |
| TokenSortRatio |   822.15 ns |  25.669 ns |  1.407 ns |  8.48 |    0.01 | 0.0668 |    1120 B |          NA |
| TokenSetRatio  |   900.73 ns |  88.668 ns |  4.860 ns |  9.29 |    0.04 | 0.0534 |     896 B |          NA |
| WRatio         | 1,265.86 ns | 215.506 ns | 11.813 ns | 13.06 |    0.11 | 0.0668 |    1120 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzCodePointBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                    | Mean               | Error              | StdDev          | Ratio  | RatioSD | Gen0    | Gen1    | Allocated | Alloc Ratio |
|-------------------------- |-------------------:|-------------------:|----------------:|-------:|--------:|--------:|--------:|----------:|------------:|
| Ratio_RepeatedEmoji       |  2,031,216.0814 ns |    486,798.6191 ns |  26,683.0750 ns |  1.000 |    0.02 |  7.8125 |       - |  160508 B |        1.00 |
| TokenSortRatio_EmojiWords |    649,864.5885 ns |    119,091.0638 ns |   6,527.7831 ns |  0.320 |    0.00 | 35.1563 | 12.6953 |  602664 B |        3.75 |
| WRatio_ProseAndOneEmoji   |  1,064,656.9740 ns |    203,233.9337 ns |  11,139.9377 ns |  0.524 |    0.01 | 42.9688 | 15.6250 |  720569 B |        4.49 |
| Ratio_DistinctAstral      | 70,807,468.5417 ns | 14,367,999.5825 ns | 787,558.5429 ns | 34.864 |    0.52 |       - |       - |  510798 B |        3.18 |
| WRatio_EmptyOperand       |          0.0000 ns |          0.0000 ns |       0.0000 ns |  0.000 |    0.00 |       - |       - |         - |        0.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Operation     | Mean        | Error     | StdDev   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|----------- |-------------- |------------:|----------:|---------:|------:|--------:|-------:|----------:|------------:|
| **Lodestar**   | **Ratio**         |    **101.8 ns** |  **18.21 ns** |  **1.00 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| FuzzySharp | Ratio         |    206.1 ns |  28.13 ns |  1.54 ns |  2.03 |    0.02 | 0.0048 |      80 B |          NA |
|            |               |             |           |          |       |         |        |           |             |
| **Lodestar**   | **PartialRatio**  |    **760.8 ns** |  **36.40 ns** |  **2.00 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| FuzzySharp | PartialRatio  | 10,564.0 ns | 560.06 ns | 30.70 ns | 13.89 |    0.05 |      - |     160 B |          NA |
|            |               |             |           |          |       |         |        |           |             |
| **Lodestar**   | **TokenSetRatio** |    **980.4 ns** | **143.45 ns** |  **7.86 ns** |  **1.00** |    **0.01** | **0.0534** |     **896 B** |        **1.00** |
| FuzzySharp | TokenSetRatio |  2,182.0 ns | 476.97 ns | 26.14 ns |  2.23 |    0.03 | 0.1144 |    1944 B |        2.17 |
|            |               |             |           |          |       |         |        |           |             |
| **Lodestar**   | **WRatio**        |  **1,268.5 ns** |  **63.30 ns** |  **3.47 ns** |  **1.00** |    **0.00** | **0.0668** |    **1120 B** |        **1.00** |
| FuzzySharp | WRatio        |  4,890.7 ns | 704.63 ns | 38.62 ns |  3.86 |    0.03 | 0.1831 |    3096 B |        2.76 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.IndelBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                     | Length | Mean        | Error      | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------------------- |------- |------------:|-----------:|----------:|------:|--------:|----------:|------------:|
| **Distance_Utf16**             | **8**      |    **26.76 ns** |   **4.568 ns** |  **0.250 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_CodePoint         | 8      |    41.28 ns |  10.340 ns |  0.567 ns |  1.54 |    0.02 |         - |          NA |
| NormalizedSimilarity_Utf16 | 8      |    27.42 ns |   1.509 ns |  0.083 ns |  1.02 |    0.01 |         - |          NA |
| SubsequenceLength_Utf16    | 8      |    26.41 ns |   5.333 ns |  0.292 ns |  0.99 |    0.01 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **12**     |    **28.35 ns** |   **1.478 ns** |  **0.081 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint         | 12     |    43.58 ns |   7.842 ns |  0.430 ns |  1.54 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 12     |    28.82 ns |   3.632 ns |  0.199 ns |  1.02 |    0.01 |         - |          NA |
| SubsequenceLength_Utf16    | 12     |    28.08 ns |  10.165 ns |  0.557 ns |  0.99 |    0.02 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **16**     |    **30.72 ns** |   **0.971 ns** |  **0.053 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint         | 16     |    45.67 ns |   9.839 ns |  0.539 ns |  1.49 |    0.02 |         - |          NA |
| NormalizedSimilarity_Utf16 | 16     |    31.35 ns |   5.410 ns |  0.297 ns |  1.02 |    0.01 |         - |          NA |
| SubsequenceLength_Utf16    | 16     |    29.87 ns |   5.670 ns |  0.311 ns |  0.97 |    0.01 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **20**     |    **36.77 ns** |   **4.427 ns** |  **0.243 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_CodePoint         | 20     |    46.89 ns |   5.126 ns |  0.281 ns |  1.28 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 20     |    38.14 ns |   6.036 ns |  0.331 ns |  1.04 |    0.01 |         - |          NA |
| SubsequenceLength_Utf16    | 20     |    33.31 ns |   0.357 ns |  0.020 ns |  0.91 |    0.01 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **24**     |    **59.99 ns** |   **4.181 ns** |  **0.229 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint         | 24     |    60.99 ns |   2.354 ns |  0.129 ns |  1.02 |    0.00 |         - |          NA |
| NormalizedSimilarity_Utf16 | 24     |    56.67 ns |   2.444 ns |  0.134 ns |  0.94 |    0.00 |         - |          NA |
| SubsequenceLength_Utf16    | 24     |    58.36 ns |  35.510 ns |  1.946 ns |  0.97 |    0.03 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **32**     |    **63.24 ns** |   **7.129 ns** |  **0.391 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_CodePoint         | 32     |    70.69 ns |  16.894 ns |  0.926 ns |  1.12 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 32     |    65.95 ns |  15.981 ns |  0.876 ns |  1.04 |    0.01 |         - |          NA |
| SubsequenceLength_Utf16    | 32     |    62.76 ns |   0.664 ns |  0.036 ns |  0.99 |    0.01 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **128**    |   **374.84 ns** |   **0.750 ns** |  **0.041 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint         | 128    |   389.46 ns |  80.380 ns |  4.406 ns |  1.04 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 128    |   380.79 ns |  79.024 ns |  4.332 ns |  1.02 |    0.01 |         - |          NA |
| SubsequenceLength_Utf16    | 128    |   376.15 ns |  13.019 ns |  0.714 ns |  1.00 |    0.00 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **512**    | **4,595.10 ns** | **362.008 ns** | **19.843 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_CodePoint         | 512    | 4,783.77 ns | 570.521 ns | 31.272 ns |  1.04 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 512    | 4,636.40 ns | 595.244 ns | 32.627 ns |  1.01 |    0.01 |         - |          NA |
| SubsequenceLength_Utf16    | 512    | 4,559.27 ns |  23.210 ns |  1.272 ns |  0.99 |    0.00 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.IndelCodePointBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method             | Length | Mean        | Error       | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------- |------- |------------:|------------:|----------:|------:|--------:|----------:|------------:|
| **Distance_CodePoint** | **20**     |    **394.6 ns** |    **33.44 ns** |   **1.83 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 20     |    192.3 ns |    27.70 ns |   1.52 ns |  0.49 |    0.00 |         - |          NA |
|                    |        |             |             |           |       |         |           |             |
| **Distance_CodePoint** | **128**    |  **2,383.1 ns** |   **112.47 ns** |   **6.16 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 128    |  3,082.6 ns | 1,146.27 ns |  62.83 ns |  1.29 |    0.02 |         - |          NA |
|                    |        |             |             |           |       |         |           |             |
| **Distance_CodePoint** | **512**    | **13,286.0 ns** | **2,263.42 ns** | **124.07 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 512    | 31,992.2 ns | 3,687.77 ns | 202.14 ns |  2.41 |    0.02 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.IndelPatternBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method               | Corpus       | Length | Mean        | Error       | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------- |------------- |------- |------------:|------------:|----------:|------:|--------:|-------:|----------:|------------:|
| **Lodestar_Pairwise**    | **beyondTable**  | **4**      |  **8,613.7 ns** |   **925.53 ns** |  **50.73 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | beyondTable  | 4      |  7,956.5 ns | 3,480.46 ns | 190.78 ns |  0.92 |    0.02 |      - |      40 B |          NA |
| FuzzySharp_PerText   | beyondTable  | 4      | 11,886.2 ns | 2,285.03 ns | 125.25 ns |  1.38 |    0.01 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **beyondTable**  | **16**     | **10,078.5 ns** | **3,862.34 ns** | **211.71 ns** |  **1.00** |    **0.03** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | beyondTable  | 16     |  9,906.4 ns | 3,775.44 ns | 206.94 ns |  0.98 |    0.03 |      - |      40 B |          NA |
| FuzzySharp_PerText   | beyondTable  | 16     | 14,395.7 ns |   977.17 ns |  53.56 ns |  1.43 |    0.03 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **beyondTable**  | **32**     | **12,396.2 ns** | **3,389.31 ns** | **185.78 ns** |  **1.00** |    **0.02** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | beyondTable  | 32     | 12,169.6 ns |   815.83 ns |  44.72 ns |  0.98 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | beyondTable  | 32     | 18,173.1 ns | 2,540.61 ns | 139.26 ns |  1.47 |    0.02 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **longAffix**    | **4**      |  **5,246.8 ns** | **1,588.86 ns** |  **87.09 ns** |  **1.00** |    **0.02** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | longAffix    | 4      |  6,022.1 ns | 1,695.20 ns |  92.92 ns |  1.15 |    0.02 |      - |      40 B |          NA |
| FuzzySharp_PerText   | longAffix    | 4      |  9,441.4 ns | 3,044.07 ns | 166.86 ns |  1.80 |    0.04 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **longAffix**    | **16**     |  **7,081.5 ns** | **5,131.93 ns** | **281.30 ns** |  **1.00** |    **0.05** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | longAffix    | 16     |  7,309.2 ns | 3,757.28 ns | 205.95 ns |  1.03 |    0.04 |      - |      40 B |          NA |
| FuzzySharp_PerText   | longAffix    | 16     | 11,365.5 ns | 2,824.37 ns | 154.81 ns |  1.61 |    0.06 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **longAffix**    | **32**     |  **9,536.4 ns** | **4,131.09 ns** | **226.44 ns** |  **1.00** |    **0.03** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | longAffix    | 32     |  8,729.7 ns |   403.67 ns |  22.13 ns |  0.92 |    0.02 |      - |      40 B |          NA |
| FuzzySharp_PerText   | longAffix    | 32     | 15,185.0 ns | 2,333.57 ns | 127.91 ns |  1.59 |    0.04 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **oneWordAffix** | **4**      |  **3,719.0 ns** |   **381.98 ns** |  **20.94 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | oneWordAffix | 4      |  3,951.6 ns |   539.94 ns |  29.60 ns |  1.06 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | oneWordAffix | 4      |  7,585.9 ns | 5,267.85 ns | 288.75 ns |  2.04 |    0.07 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **oneWordAffix** | **16**     |  **5,423.7 ns** |   **407.39 ns** |  **22.33 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | oneWordAffix | 16     |  5,256.3 ns | 1,566.33 ns |  85.86 ns |  0.97 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | oneWordAffix | 16     |  9,825.2 ns |   369.03 ns |  20.23 ns |  1.81 |    0.01 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **oneWordAffix** | **32**     |  **7,942.8 ns** |   **341.63 ns** |  **18.73 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | oneWordAffix | 32     |  7,471.9 ns | 1,523.05 ns |  83.48 ns |  0.94 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | oneWordAffix | 32     | 13,554.2 ns |   737.46 ns |  40.42 ns |  1.71 |    0.01 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **sharing24**    | **4**      |  **2,345.8 ns** |   **612.29 ns** |  **33.56 ns** |  **1.00** |    **0.02** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | sharing24    | 4      |  1,999.6 ns |   123.27 ns |   6.76 ns |  0.85 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | sharing24    | 4      |  6,153.2 ns | 1,183.00 ns |  64.84 ns |  2.62 |    0.04 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **sharing24**    | **16**     |  **3,984.6 ns** |    **95.94 ns** |   **5.26 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | sharing24    | 16     |  2,717.2 ns |   100.77 ns |   5.52 ns |  0.68 |    0.00 |      - |      40 B |          NA |
| FuzzySharp_PerText   | sharing24    | 16     |  8,490.1 ns |   469.85 ns |  25.75 ns |  2.13 |    0.01 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **sharing24**    | **32**     |  **6,454.0 ns** |   **626.64 ns** |  **34.35 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | sharing24    | 32     |  3,710.3 ns |   193.73 ns |  10.62 ns |  0.57 |    0.00 |      - |      40 B |          NA |
| FuzzySharp_PerText   | sharing24    | 32     | 12,733.6 ns | 1,992.63 ns | 109.22 ns |  1.97 |    0.02 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **suffixOnly**   | **4**      |  **3,605.0 ns** |   **430.89 ns** |  **23.62 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | suffixOnly   | 4      |  3,267.1 ns |   236.58 ns |  12.97 ns |  0.91 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | suffixOnly   | 4      |  7,194.7 ns | 2,661.92 ns | 145.91 ns |  2.00 |    0.04 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **suffixOnly**   | **16**     |  **5,408.4 ns** |   **474.25 ns** |  **26.00 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | suffixOnly   | 16     |  4,047.3 ns | 1,273.40 ns |  69.80 ns |  0.75 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | suffixOnly   | 16     | 10,160.6 ns |   192.19 ns |  10.53 ns |  1.88 |    0.01 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **suffixOnly**   | **32**     |  **7,811.7 ns** | **1,512.87 ns** |  **82.93 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | suffixOnly   | 32     |  7,398.7 ns |   886.76 ns |  48.61 ns |  0.95 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | suffixOnly   | 32     | 14,007.4 ns |   715.84 ns |  39.24 ns |  1.79 |    0.02 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **unrelated**    | **4**      |  **1,351.8 ns** |   **276.23 ns** |  **15.14 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | unrelated    | 4      |    537.4 ns |    61.21 ns |   3.35 ns |  0.40 |    0.00 | 0.0019 |      40 B |          NA |
| FuzzySharp_PerText   | unrelated    | 4      |  4,959.5 ns | 1,640.55 ns |  89.92 ns |  3.67 |    0.07 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **unrelated**    | **16**     |  **3,057.6 ns** |   **293.87 ns** |  **16.11 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | unrelated    | 16     |  1,344.7 ns |   111.54 ns |   6.11 ns |  0.44 |    0.00 | 0.0019 |      40 B |          NA |
| FuzzySharp_PerText   | unrelated    | 16     |  7,530.7 ns |   288.24 ns |  15.80 ns |  2.46 |    0.01 | 0.3052 |    5120 B |          NA |
|                      |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **unrelated**    | **32**     |  **5,333.3 ns** |   **533.98 ns** |  **29.27 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | unrelated    | 32     |  2,238.6 ns |   311.61 ns |  17.08 ns |  0.42 |    0.00 |      - |      40 B |          NA |
| FuzzySharp_PerText   | unrelated    | 32     | 12,001.5 ns | 2,137.28 ns | 117.15 ns |  2.25 |    0.02 | 0.3052 |    5120 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.KMeansFitIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method           | Shape       | Mean         | Error        | StdDev      | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|----------------- |------------ |-------------:|-------------:|------------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Fit**     | **10000x16x16** |   **5,334.8 μs** |     **598.8 μs** |    **32.82 μs** |  **1.00** |    **0.01** | **250.0000** | **242.1875** | **242.1875** | **1495.92 KB** |       **1.000** |
| NumFlat_Fit      | 10000x16x16 |  39,141.1 μs |   4,114.4 μs |   225.52 μs |  7.34 |    0.05 |        - |        - |        - |   10.39 KB |       0.007 |
| MetaNumerics_Fit | 10000x16x16 |  83,747.4 μs |   9,151.1 μs |   501.60 μs | 15.70 |    0.12 |        - |        - |        - |   41.95 KB |       0.028 |
|                  |             |              |              |             |       |         |          |          |          |            |             |
| **Lodestar_Fit**     | **10000x2x8**   |     **789.0 μs** |     **174.3 μs** |     **9.55 μs** |  **1.00** |    **0.01** |  **49.8047** |  **49.8047** |  **49.8047** |  **391.94 KB** |       **1.000** |
| NumFlat_Fit      | 10000x2x8   |   4,815.1 μs |     184.1 μs |    10.09 μs |  6.10 |    0.06 |        - |        - |        - |       3 KB |       0.008 |
| MetaNumerics_Fit | 10000x2x8   |   3,057.7 μs |     329.7 μs |    18.07 μs |  3.88 |    0.04 |        - |        - |        - |   39.57 KB |       0.101 |
|                  |             |              |              |             |       |         |          |          |          |            |             |
| **Lodestar_Fit**     | **50000x8x32**  |  **26,351.3 μs** |     **742.5 μs** |    **40.70 μs** |  **1.00** |    **0.00** | **343.7500** | **343.7500** | **343.7500** | **4309.02 KB** |       **1.000** |
| NumFlat_Fit      | 50000x8x32  | 437,102.6 μs |  61,864.4 μs | 3,391.00 μs | 16.59 |    0.11 |        - |        - |        - |   16.01 KB |       0.004 |
| MetaNumerics_Fit | 50000x8x32  | 748,490.8 μs | 165,044.3 μs | 9,046.63 μs | 28.40 |    0.30 |        - |        - |        - |  199.91 KB |       0.046 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.KMeansLloydIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method         | Shape       | Mean       | Error      | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|--------------- |------------ |-----------:|-----------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Lloyd** | **10000x16x16** |   **4.910 ms** |  **0.4947 ms** | **0.0271 ms** |  **1.00** |    **0.01** | **250.0000** | **242.1875** | **242.1875** | **1426.34 KB** |       **1.000** |
| NumFlat_Lloyd  | 10000x16x16 |  16.771 ms |  4.9475 ms | 0.2712 ms |  3.42 |    0.05 |        - |        - |        - |   13.56 KB |       0.010 |
|                |             |            |            |           |       |         |          |          |          |            |             |
| **Lodestar_Lloyd** | **10000x2x8**   |  **26.291 ms** |  **0.7269 ms** | **0.0398 ms** |  **1.00** |    **0.00** |  **31.2500** |  **31.2500** |  **31.2500** |   **360.4 KB** |        **1.00** |
| NumFlat_Lloyd  | 10000x2x8   | 114.620 ms | 25.9825 ms | 1.4242 ms |  4.36 |    0.05 |        - |        - |        - |   96.48 KB |        0.27 |
|                |             |            |            |           |       |         |          |          |          |            |             |
| **Lodestar_Lloyd** | **50000x8x32**  |  **47.648 ms** |  **2.0057 ms** | **0.1099 ms** |  **1.00** |    **0.00** | **181.8182** | **181.8182** | **181.8182** | **3946.72 KB** |       **1.000** |
| NumFlat_Lloyd  | 50000x8x32  | 208.088 ms | 23.7359 ms | 1.3010 ms |  4.37 |    0.03 |        - |        - |        - |   36.47 KB |       0.009 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.LcsGateBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Band | Mean         | Error        | StdDev     | Ratio | RatioSD | Allocated | Alloc Ratio |
|----------- |----- |-------------:|-------------:|-----------:|------:|--------:|----------:|------------:|
| **Dp**         | **8**    |    **135.45 ns** |    **48.314 ns** |   **2.648 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Kernel     | 8    |     56.52 ns |    11.770 ns |   0.645 ns |  0.42 |    0.01 |         - |          NA |
| Dp_Cjk     | 8    |    131.63 ns |     3.298 ns |   0.181 ns |  0.97 |    0.02 |         - |          NA |
| Kernel_Cjk | 8    |    107.73 ns |     8.825 ns |   0.484 ns |  0.80 |    0.01 |         - |          NA |
|            |      |              |              |            |       |         |           |             |
| **Dp**         | **12**   |    **222.66 ns** |   **126.531 ns** |   **6.936 ns** |  **1.00** |    **0.04** |         **-** |          **NA** |
| Kernel     | 12   |     62.92 ns |    20.498 ns |   1.124 ns |  0.28 |    0.01 |         - |          NA |
| Dp_Cjk     | 12   |    219.81 ns |    52.784 ns |   2.893 ns |  0.99 |    0.03 |         - |          NA |
| Kernel_Cjk | 12   |    111.54 ns |    24.927 ns |   1.366 ns |  0.50 |    0.01 |         - |          NA |
|            |      |              |              |            |       |         |           |             |
| **Dp**         | **14**   |    **289.34 ns** |   **186.591 ns** |  **10.228 ns** |  **1.00** |    **0.04** |         **-** |          **NA** |
| Kernel     | 14   |     66.56 ns |     4.295 ns |   0.235 ns |  0.23 |    0.01 |         - |          NA |
| Dp_Cjk     | 14   |    278.65 ns |   249.146 ns |  13.657 ns |  0.96 |    0.05 |         - |          NA |
| Kernel_Cjk | 14   |    113.94 ns |    22.799 ns |   1.250 ns |  0.39 |    0.01 |         - |          NA |
|            |      |              |              |            |       |         |           |             |
| **Dp**         | **16**   |    **368.01 ns** |   **290.057 ns** |  **15.899 ns** |  **1.00** |    **0.05** |         **-** |          **NA** |
| Kernel     | 16   |     72.49 ns |     6.068 ns |   0.333 ns |  0.20 |    0.01 |         - |          NA |
| Dp_Cjk     | 16   |    354.72 ns |   112.959 ns |   6.192 ns |  0.97 |    0.04 |         - |          NA |
| Kernel_Cjk | 16   |    122.87 ns |     2.935 ns |   0.161 ns |  0.33 |    0.01 |         - |          NA |
|            |      |              |              |            |       |         |           |             |
| **Dp**         | **18**   |    **450.93 ns** |    **58.140 ns** |   **3.187 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 18   |     75.99 ns |    15.441 ns |   0.846 ns |  0.17 |    0.00 |         - |          NA |
| Dp_Cjk     | 18   |    438.86 ns |    23.825 ns |   1.306 ns |  0.97 |    0.01 |         - |          NA |
| Kernel_Cjk | 18   |    124.22 ns |    43.906 ns |   2.407 ns |  0.28 |    0.00 |         - |          NA |
|            |      |              |              |            |       |         |           |             |
| **Dp**         | **20**   |    **781.87 ns** |   **135.827 ns** |   **7.445 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 20   |     80.87 ns |     0.774 ns |   0.042 ns |  0.10 |    0.00 |         - |          NA |
| Dp_Cjk     | 20   |    765.79 ns |    14.652 ns |   0.803 ns |  0.98 |    0.01 |         - |          NA |
| Kernel_Cjk | 20   |    129.52 ns |    17.845 ns |   0.978 ns |  0.17 |    0.00 |         - |          NA |
|            |      |              |              |            |       |         |           |             |
| **Dp**         | **24**   |  **1,008.80 ns** |   **132.049 ns** |   **7.238 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 24   |     86.21 ns |     0.952 ns |   0.052 ns |  0.09 |    0.00 |         - |          NA |
| Dp_Cjk     | 24   |    974.08 ns |   236.815 ns |  12.981 ns |  0.97 |    0.01 |         - |          NA |
| Kernel_Cjk | 24   |    143.86 ns |    46.292 ns |   2.537 ns |  0.14 |    0.00 |         - |          NA |
|            |      |              |              |            |       |         |           |             |
| **Dp**         | **32**   |  **1,545.24 ns** |   **380.044 ns** |  **20.831 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Kernel     | 32   |    105.64 ns |     6.305 ns |   0.346 ns |  0.07 |    0.00 |         - |          NA |
| Dp_Cjk     | 32   |  1,566.91 ns |   134.914 ns |   7.395 ns |  1.01 |    0.01 |         - |          NA |
| Kernel_Cjk | 32   |    167.99 ns |     1.443 ns |   0.079 ns |  0.11 |    0.00 |         - |          NA |
|            |      |              |              |            |       |         |           |             |
| **Dp**         | **48**   |  **3,569.54 ns** |   **408.359 ns** |  **22.384 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 48   |    133.37 ns |     6.130 ns |   0.336 ns |  0.04 |    0.00 |         - |          NA |
| Dp_Cjk     | 48   |  3,165.06 ns | 1,157.534 ns |  63.448 ns |  0.89 |    0.02 |         - |          NA |
| Kernel_Cjk | 48   |    240.45 ns |    40.739 ns |   2.233 ns |  0.07 |    0.00 |         - |          NA |
|            |      |              |              |            |       |         |           |             |
| **Dp**         | **64**   |  **5,790.71 ns** | **4,276.006 ns** | **234.382 ns** |  **1.00** |    **0.05** |         **-** |          **NA** |
| Kernel     | 64   |    162.57 ns |     4.819 ns |   0.264 ns |  0.03 |    0.00 |         - |          NA |
| Dp_Cjk     | 64   |  5,469.51 ns | 6,930.509 ns | 379.885 ns |  0.95 |    0.07 |         - |          NA |
| Kernel_Cjk | 64   |    292.49 ns |    42.569 ns |   2.333 ns |  0.05 |    0.00 |         - |          NA |
|            |      |              |              |            |       |         |           |             |
| **Dp**         | **96**   | **12,071.22 ns** | **3,036.170 ns** | **166.423 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Kernel     | 96   |    323.76 ns |     3.265 ns |   0.179 ns |  0.03 |    0.00 |         - |          NA |
| Dp_Cjk     | 96   | 12,259.66 ns | 7,197.816 ns | 394.537 ns |  1.02 |    0.03 |         - |          NA |
| Kernel_Cjk | 96   |    930.01 ns |    78.113 ns |   4.282 ns |  0.08 |    0.00 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.LevenshteinBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                     | Length | Mean         | Error        | StdDev     | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------------------- |------- |-------------:|-------------:|-----------:|------:|--------:|----------:|------------:|
| **Distance_Utf16**             | **8**      |     **25.91 ns** |     **3.930 ns** |   **0.215 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16_Cjk         | 8      |     24.97 ns |     0.555 ns |   0.030 ns |  0.96 |    0.01 |         - |          NA |
| Distance_CodePoint         | 8      |    119.19 ns |     4.319 ns |   0.237 ns |  4.60 |    0.03 |         - |          NA |
| NormalizedSimilarity_Utf16 | 8      |     25.04 ns |     0.950 ns |   0.052 ns |  0.97 |    0.01 |         - |          NA |
|                            |        |              |              |            |       |         |           |             |
| **Distance_Utf16**             | **64**     |    **278.52 ns** |    **16.724 ns** |   **0.917 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16_Cjk         | 64     |    370.32 ns |    54.674 ns |   2.997 ns |  1.33 |    0.01 |         - |          NA |
| Distance_CodePoint         | 64     |    679.66 ns |   138.418 ns |   7.587 ns |  2.44 |    0.02 |         - |          NA |
| NormalizedSimilarity_Utf16 | 64     |    276.80 ns |    37.234 ns |   2.041 ns |  0.99 |    0.01 |         - |          NA |
|                            |        |              |              |            |       |         |           |             |
| **Distance_Utf16**             | **128**    |    **883.50 ns** |   **132.266 ns** |   **7.250 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16_Cjk         | 128    |  1,898.50 ns |   129.936 ns |   7.122 ns |  2.15 |    0.02 |         - |          NA |
| Distance_CodePoint         | 128    |  1,623.52 ns |   142.409 ns |   7.806 ns |  1.84 |    0.02 |         - |          NA |
| NormalizedSimilarity_Utf16 | 128    |    893.66 ns |     3.561 ns |   0.195 ns |  1.01 |    0.01 |         - |          NA |
|                            |        |              |              |            |       |         |           |             |
| **Distance_Utf16**             | **512**    | **11,359.84 ns** | **2,093.420 ns** | **114.747 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16_Cjk         | 512    | 16,649.28 ns | 1,918.887 ns | 105.181 ns |  1.47 |    0.02 |         - |          NA |
| Distance_CodePoint         | 512    | 13,461.10 ns |   967.640 ns |  53.040 ns |  1.19 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 512    | 10,977.28 ns |   616.935 ns |  33.816 ns |  0.97 |    0.01 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.LevenshteinCodePointBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method             | Length | Distinct | Mean         | Error        | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------- |------- |--------- |-------------:|-------------:|----------:|------:|--------:|----------:|------------:|
| **Distance_CodePoint** | **16**     | **32**       |     **384.6 ns** |     **67.31 ns** |   **3.69 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 16     | 32       |     237.7 ns |     24.99 ns |   1.37 ns |  0.62 |    0.01 |         - |          NA |
|                    |        |          |              |              |           |       |         |           |             |
| **Distance_CodePoint** | **16**     | **512**      |     **332.8 ns** |     **35.30 ns** |   **1.93 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 16     | 512      |     244.9 ns |     46.01 ns |   2.52 ns |  0.74 |    0.01 |         - |          NA |
|                    |        |          |              |              |           |       |         |           |             |
| **Distance_CodePoint** | **24**     | **32**       |     **427.6 ns** |     **53.16 ns** |   **2.91 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 24     | 32       |     320.4 ns |     14.01 ns |   0.77 ns |  0.75 |    0.00 |         - |          NA |
|                    |        |          |              |              |           |       |         |           |             |
| **Distance_CodePoint** | **24**     | **512**      |     **426.3 ns** |      **5.37 ns** |   **0.29 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 24     | 512      |     326.1 ns |     26.36 ns |   1.45 ns |  0.76 |    0.00 |         - |          NA |
|                    |        |          |              |              |           |       |         |           |             |
| **Distance_CodePoint** | **32**     | **32**       |     **516.1 ns** |    **102.49 ns** |   **5.62 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 32     | 32       |     411.6 ns |     37.09 ns |   2.03 ns |  0.80 |    0.01 |         - |          NA |
|                    |        |          |              |              |           |       |         |           |             |
| **Distance_CodePoint** | **32**     | **512**      |     **513.2 ns** |     **46.15 ns** |   **2.53 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 32     | 512      |     419.8 ns |     17.23 ns |   0.94 ns |  0.82 |    0.00 |         - |          NA |
|                    |        |          |              |              |           |       |         |           |             |
| **Distance_CodePoint** | **40**     | **32**       |     **608.5 ns** |     **54.62 ns** |   **2.99 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 40     | 32       |   1,300.3 ns |    227.37 ns |  12.46 ns |  2.14 |    0.02 |         - |          NA |
|                    |        |          |              |              |           |       |         |           |             |
| **Distance_CodePoint** | **40**     | **512**      |     **615.3 ns** |    **144.12 ns** |   **7.90 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Distance_Utf16     | 40     | 512      |   1,276.0 ns |     27.28 ns |   1.50 ns |  2.07 |    0.02 |         - |          NA |
|                    |        |          |              |              |           |       |         |           |             |
| **Distance_CodePoint** | **128**    | **32**       |   **1,884.0 ns** |    **548.11 ns** |  **30.04 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Distance_Utf16     | 128    | 32       |   5,439.4 ns |    283.27 ns |  15.53 ns |  2.89 |    0.04 |         - |          NA |
|                    |        |          |              |              |           |       |         |           |             |
| **Distance_CodePoint** | **128**    | **512**      |   **1,888.7 ns** |    **134.51 ns** |   **7.37 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 128    | 512      |   5,535.9 ns |  1,025.61 ns |  56.22 ns |  2.93 |    0.03 |         - |          NA |
|                    |        |          |              |              |           |       |         |           |             |
| **Distance_CodePoint** | **512**    | **32**       |  **14,735.7 ns** |    **770.43 ns** |  **42.23 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 512    | 32       |  58,271.5 ns | 11,065.97 ns | 606.56 ns |  3.95 |    0.04 |         - |          NA |
|                    |        |          |              |              |           |       |         |           |             |
| **Distance_CodePoint** | **512**    | **512**      | **429,863.0 ns** | **10,325.03 ns** | **565.95 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 512    | 512      |  59,299.4 ns |  9,865.67 ns | 540.77 ns |  0.14 |    0.00 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.LevenshteinIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method               | Length | Mean          | Error          | StdDev       | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------- |------- |--------------:|---------------:|-------------:|------:|--------:|-------:|----------:|------------:|
| **Lodestar**             | **8**      |      **24.36 ns** |       **1.934 ns** |     **0.106 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Fastenshtein         | 8      |      84.32 ns |       7.396 ns |     0.405 ns |  3.46 |    0.02 | 0.0033 |      56 B |          NA |
| Quickenshtein        | 8      |      81.15 ns |      23.948 ns |     1.313 ns |  3.33 |    0.05 |      - |         - |          NA |
| F23_StringSimilarity | 8      |     180.64 ns |      11.585 ns |     0.635 ns |  7.41 |    0.04 | 0.0076 |     128 B |          NA |
|                      |        |               |                |              |       |         |        |           |             |
| **Lodestar**             | **64**     |     **279.06 ns** |      **16.000 ns** |     **0.877 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Fastenshtein         | 64     |   6,373.80 ns |     804.883 ns |    44.118 ns | 22.84 |    0.15 | 0.0153 |     280 B |          NA |
| Quickenshtein        | 64     |   1,424.84 ns |      61.798 ns |     3.387 ns |  5.11 |    0.02 |      - |         - |          NA |
| F23_StringSimilarity | 64     |  10,255.77 ns |     792.467 ns |    43.438 ns | 36.75 |    0.17 | 0.0305 |     576 B |          NA |
|                      |        |               |                |              |       |         |        |           |             |
| **Lodestar**             | **512**    |  **10,989.97 ns** |   **1,784.822 ns** |    **97.832 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Fastenshtein         | 512    | 501,041.36 ns |  66,446.406 ns | 3,642.152 ns | 45.59 |    0.45 |      - |    2073 B |          NA |
| Quickenshtein        | 512    |  38,247.20 ns |   2,637.597 ns |   144.576 ns |  3.48 |    0.03 |      - |         - |          NA |
| F23_StringSimilarity | 512    | 704,544.95 ns | 117,890.609 ns | 6,461.982 ns | 64.11 |    0.71 |      - |    4161 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ManyLabelsMetricsBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method            | Labels | Mean     | Error     | StdDev  | Gen0    | Gen1    | Allocated |
|------------------ |------- |---------:|----------:|--------:|--------:|--------:|----------:|
| **F1Macro**           | **1000**   | **598.5 μs** | **120.08 μs** | **6.58 μs** |  **3.9063** |       **-** |  **67.71 KB** |
| PrecisionWeighted | 1000   | 599.7 μs |  32.53 μs | 1.78 μs |  3.9063 |       - |  67.71 KB |
| ReportRows        | 1000   | 596.8 μs |  86.69 μs | 4.75 μs |  8.7891 |  1.9531 | 153.99 KB |
| **F1Macro**           | **5000**   | **773.0 μs** | **162.51 μs** | **8.91 μs** | **20.5078** |  **5.8594** | **337.24 KB** |
| PrecisionWeighted | 5000   | 774.0 μs | 112.20 μs | 6.15 μs | 20.5078 |  5.8594 | 337.24 KB |
| ReportRows        | 5000   | 912.0 μs |  88.89 μs | 4.87 μs | 46.8750 | 18.5547 | 767.27 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MetaNumericsPcaBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                          | Shape   | Mean          | Error         | StdDev       | Ratio  | RatioSD | Gen0     | Gen1     | Gen2     | Allocated   | Alloc Ratio |
|-------------------------------- |-------- |--------------:|--------------:|-------------:|-------:|--------:|---------:|---------:|---------:|------------:|------------:|
| **Lodestar_ExplainedVarianceRatio** | **2000x10** |     **133.35 μs** |     **51.839 μs** |     **2.841 μs** |   **1.00** |    **0.03** |        **-** |        **-** |        **-** |     **2.45 KB** |        **1.00** |
| MetaNumerics_VarianceFraction   | 2000x10 | 132,605.01 μs | 84,692.609 μs | 4,642.288 μs | 994.71 |   35.19 | 750.0000 | 750.0000 | 750.0000 |  31414.4 KB |   12,805.87 |
|                                 |         |               |               |              |        |         |          |          |          |             |             |
| **Lodestar_ExplainedVarianceRatio** | **2000x50** |   **2,788.74 μs** |    **187.264 μs** |    **10.265 μs** |   **1.00** |    **0.00** |        **-** |        **-** |        **-** |    **42.14 KB** |        **1.00** |
| MetaNumerics_VarianceFraction   | 2000x50 | 616,670.65 μs | 89,997.387 μs | 4,933.060 μs | 221.13 |    1.69 |        - |        - |        - | 32054.48 KB |      760.60 |
|                                 |         |               |               |              |        |         |          |          |          |             |             |
| **Lodestar_ExplainedVarianceRatio** | **200x10**  |      **22.28 μs** |      **5.658 μs** |     **0.310 μs** |   **1.00** |    **0.02** |   **0.1221** |        **-** |        **-** |     **2.45 KB** |        **1.00** |
| MetaNumerics_VarianceFraction   | 200x10  |     869.39 μs |     86.961 μs |     4.767 μs |  39.03 |    0.50 |  99.6094 |  99.6094 |  99.6094 |   329.71 KB |      134.40 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MetricsBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method         | Samples | Classes | Mean           | Error           | StdDev       | Gen0   | Allocated |
|--------------- |-------- |-------- |---------------:|----------------:|-------------:|-------:|----------:|
| **Matrix**         | **1000**    | **2**       |     **4,351.5 ns** |     **1,503.68 ns** |     **82.42 ns** | **0.0229** |     **400 B** |
| MatrixWeighted | 1000    | 2       |     7,230.5 ns |       739.97 ns |     40.56 ns | 0.0229 |     400 B |
| AccuracyScore  | 1000    | 2       |       111.0 ns |        22.15 ns |      1.21 ns |      - |         - |
| F1Macro        | 1000    | 2       |     4,718.2 ns |       282.61 ns |     15.49 ns | 0.0381 |     656 B |
| Report         | 1000    | 2       |     7,244.3 ns |       120.02 ns |      6.58 ns | 0.3128 |    5336 B |
| **Matrix**         | **1000**    | **10**      |     **5,184.4 ns** |     **1,548.43 ns** |     **84.87 ns** | **0.0763** |    **1336 B** |
| MatrixWeighted | 1000    | 10      |     7,361.5 ns |       829.88 ns |     45.49 ns | 0.0763 |    1336 B |
| AccuracyScore  | 1000    | 10      |       108.7 ns |         1.21 ns |      0.07 ns |      - |         - |
| F1Macro        | 1000    | 10      |     5,107.7 ns |       725.55 ns |     39.77 ns | 0.1068 |    1880 B |
| Report         | 1000    | 10      |    11,679.1 ns |     2,462.01 ns |    134.95 ns | 0.7324 |   12360 B |
| **Matrix**         | **100000**  | **2**       |   **474,114.8 ns** |    **60,037.74 ns** |  **3,290.87 ns** |      **-** |     **400 B** |
| MatrixWeighted | 100000  | 2       |   819,272.5 ns |   106,742.43 ns |  5,850.91 ns |      - |     401 B |
| AccuracyScore  | 100000  | 2       |    12,808.8 ns |     3,930.99 ns |    215.47 ns |      - |         - |
| F1Macro        | 100000  | 2       |   462,921.5 ns |    41,981.86 ns |  2,301.17 ns |      - |     656 B |
| Report         | 100000  | 2       |   465,548.7 ns |    29,102.28 ns |  1,595.19 ns |      - |    5360 B |
| **Matrix**         | **100000**  | **10**      |   **496,457.9 ns** |   **116,353.32 ns** |  **6,377.72 ns** |      **-** |    **1337 B** |
| MatrixWeighted | 100000  | 10      |   918,863.4 ns |    67,687.12 ns |  3,710.16 ns |      - |    1337 B |
| AccuracyScore  | 100000  | 10      |    12,313.4 ns |     1,241.39 ns |     68.04 ns |      - |         - |
| F1Macro        | 100000  | 10      |   509,846.0 ns |    16,208.41 ns |    888.44 ns |      - |    1881 B |
| Report         | 100000  | 10      |   503,169.2 ns |    67,554.98 ns |  3,702.92 ns |      - |   12705 B |
| **Matrix**         | **1000000** | **2**       | **4,759,766.7 ns** |    **98,057.87 ns** |  **5,374.88 ns** |      **-** |     **406 B** |
| MatrixWeighted | 1000000 | 2       | 8,340,759.8 ns | 1,572,093.71 ns | 86,171.76 ns |      - |     412 B |
| AccuracyScore  | 1000000 | 2       |   120,474.8 ns |     6,819.29 ns |    373.79 ns |      - |         - |
| F1Macro        | 1000000 | 2       | 4,768,363.7 ns |   362,365.04 ns | 19,862.45 ns |      - |     662 B |
| Report         | 1000000 | 2       | 4,611,518.4 ns |    72,674.62 ns |  3,983.54 ns |      - |    5382 B |
| **Matrix**         | **1000000** | **10**      | **4,940,750.5 ns** |   **678,373.38 ns** | **37,183.93 ns** |      **-** |    **1342 B** |
| MatrixWeighted | 1000000 | 10      | 9,246,909.1 ns |   401,819.91 ns | 22,025.11 ns |      - |    1348 B |
| AccuracyScore  | 1000000 | 10      |   127,876.7 ns |   211,479.47 ns | 11,591.90 ns |      - |         - |
| F1Macro        | 1000000 | 10      | 4,924,512.6 ns |    94,017.56 ns |  5,153.42 ns |      - |    1886 B |
| Report         | 1000000 | 10      | 4,936,974.5 ns |    59,410.40 ns |  3,256.48 ns |      - |   12750 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MetricsIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method   | Samples | Request       | Mean          | Error         | StdDev       | Ratio    | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|--------- |-------- |-------------- |--------------:|--------------:|-------------:|---------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar** | **100000**  | **Bundle**        |   **9,855.52 μs** |     **39.087 μs** |     **2.142 μs** |     **1.00** |    **0.00** |        **-** |        **-** |        **-** |     **1296 B** |        **1.00** |
| MlNet    | 100000  | Bundle        |  34,244.64 μs |  1,969.568 μs |   107.959 μs |     3.47 |    0.01 | 600.0000 | 600.0000 | 600.0000 |  5089801 B |    3,927.32 |
|          |         |               |               |               |              |          |         |          |          |          |            |             |
| **Lodestar** | **100000**  | **AccuracyAlone** |      **11.18 μs** |      **0.980 μs** |     **0.054 μs** |     **1.00** |    **0.01** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| MlNet    | 100000  | AccuracyAlone |  35,052.44 μs | 10,334.021 μs |   566.443 μs | 3,136.41 |   45.79 | 600.0000 | 600.0000 | 600.0000 |  5089266 B |          NA |
|          |         |               |               |               |              |          |         |          |          |          |            |             |
| **Lodestar** | **1000000** | **Bundle**        | **140,892.41 μs** | **43,992.205 μs** | **2,411.361 μs** |     **1.00** |    **0.02** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| MlNet    | 1000000 | Bundle        | 224,572.06 μs | 16,074.720 μs |   881.110 μs |     1.59 |    0.02 |        - |        - |        - | 23228008 B |          NA |
|          |         |               |               |               |              |          |         |          |          |          |            |             |
| **Lodestar** | **1000000** | **AccuracyAlone** |     **140.98 μs** |     **73.489 μs** |     **4.028 μs** |     **1.00** |    **0.04** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| MlNet    | 1000000 | AccuracyAlone | 224,495.67 μs | 12,014.356 μs |   658.547 μs | 1,593.33 |   40.23 |        - |        - |        - | 23228008 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MyersGateBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Band | Mean         | Error         | StdDev     | Ratio | RatioSD | Allocated | Alloc Ratio |
|----------- |----- |-------------:|--------------:|-----------:|------:|--------:|----------:|------------:|
| **Dp**         | **4**    |     **73.60 ns** |      **7.608 ns** |   **0.417 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 4    |     74.23 ns |     21.341 ns |   1.170 ns |  1.01 |    0.01 |         - |          NA |
| Dp_Cjk     | 4    |     75.24 ns |      5.531 ns |   0.303 ns |  1.02 |    0.01 |         - |          NA |
| Kernel_Cjk | 4    |     73.24 ns |      3.067 ns |   0.168 ns |  1.00 |    0.01 |         - |          NA |
|            |      |              |               |            |       |         |           |             |
| **Dp**         | **6**    |    **104.91 ns** |     **20.759 ns** |   **1.138 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 6    |     79.80 ns |      5.819 ns |   0.319 ns |  0.76 |    0.01 |         - |          NA |
| Dp_Cjk     | 6    |    104.16 ns |      1.853 ns |   0.102 ns |  0.99 |    0.01 |         - |          NA |
| Kernel_Cjk | 6    |    130.12 ns |     13.457 ns |   0.738 ns |  1.24 |    0.01 |         - |          NA |
|            |      |              |               |            |       |         |           |             |
| **Dp**         | **8**    |    **165.19 ns** |     **42.498 ns** |   **2.329 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Kernel     | 8    |     95.53 ns |     15.834 ns |   0.868 ns |  0.58 |    0.01 |         - |          NA |
| Dp_Cjk     | 8    |    160.85 ns |      1.688 ns |   0.093 ns |  0.97 |    0.01 |         - |          NA |
| Kernel_Cjk | 8    |    183.41 ns |     35.279 ns |   1.934 ns |  1.11 |    0.02 |         - |          NA |
|            |      |              |               |            |       |         |           |             |
| **Dp**         | **10**   |    **199.26 ns** |     **27.623 ns** |   **1.514 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 10   |    100.59 ns |     15.933 ns |   0.873 ns |  0.50 |    0.01 |         - |          NA |
| Dp_Cjk     | 10   |    195.83 ns |      4.744 ns |   0.260 ns |  0.98 |    0.01 |         - |          NA |
| Kernel_Cjk | 10   |    151.05 ns |     30.013 ns |   1.645 ns |  0.76 |    0.01 |         - |          NA |
|            |      |              |               |            |       |         |           |             |
| **Dp**         | **12**   |    **249.72 ns** |    **149.808 ns** |   **8.212 ns** |  **1.00** |    **0.04** |         **-** |          **NA** |
| Kernel     | 12   |    110.47 ns |     18.630 ns |   1.021 ns |  0.44 |    0.01 |         - |          NA |
| Dp_Cjk     | 12   |    245.21 ns |      9.488 ns |   0.520 ns |  0.98 |    0.03 |         - |          NA |
| Kernel_Cjk | 12   |    161.59 ns |      4.857 ns |   0.266 ns |  0.65 |    0.02 |         - |          NA |
|            |      |              |               |            |       |         |           |             |
| **Dp**         | **16**   |    **411.45 ns** |     **37.544 ns** |   **2.058 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 16   |    130.19 ns |      4.921 ns |   0.270 ns |  0.32 |    0.00 |         - |          NA |
| Dp_Cjk     | 16   |    415.69 ns |    118.039 ns |   6.470 ns |  1.01 |    0.01 |         - |          NA |
| Kernel_Cjk | 16   |    182.92 ns |      3.277 ns |   0.180 ns |  0.44 |    0.00 |         - |          NA |
|            |      |              |               |            |       |         |           |             |
| **Dp**         | **24**   |    **845.02 ns** |     **94.265 ns** |   **5.167 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 24   |    161.46 ns |     36.791 ns |   2.017 ns |  0.19 |    0.00 |         - |          NA |
| Dp_Cjk     | 24   |    843.25 ns |     25.042 ns |   1.373 ns |  1.00 |    0.01 |         - |          NA |
| Kernel_Cjk | 24   |    228.28 ns |      4.130 ns |   0.226 ns |  0.27 |    0.00 |         - |          NA |
|            |      |              |               |            |       |         |           |             |
| **Dp**         | **32**   |  **1,422.17 ns** |     **30.526 ns** |   **1.673 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 32   |    197.39 ns |     26.110 ns |   1.431 ns |  0.14 |    0.00 |         - |          NA |
| Dp_Cjk     | 32   |  1,459.95 ns |    174.717 ns |   9.577 ns |  1.03 |    0.01 |         - |          NA |
| Kernel_Cjk | 32   |    271.11 ns |     62.536 ns |   3.428 ns |  0.19 |    0.00 |         - |          NA |
|            |      |              |               |            |       |         |           |             |
| **Dp**         | **48**   |  **3,296.93 ns** |     **60.317 ns** |   **3.306 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 48   |    268.92 ns |      1.757 ns |   0.096 ns |  0.08 |    0.00 |         - |          NA |
| Dp_Cjk     | 48   |  3,417.12 ns |    540.797 ns |  29.643 ns |  1.04 |    0.01 |         - |          NA |
| Kernel_Cjk | 48   |    374.48 ns |      3.599 ns |   0.197 ns |  0.11 |    0.00 |         - |          NA |
|            |      |              |               |            |       |         |           |             |
| **Dp**         | **64**   |  **6,273.89 ns** |  **2,575.164 ns** | **141.153 ns** |  **1.00** |    **0.03** |         **-** |          **NA** |
| Kernel     | 64   |    341.00 ns |     25.762 ns |   1.412 ns |  0.05 |    0.00 |         - |          NA |
| Dp_Cjk     | 64   |  6,915.24 ns |  5,964.130 ns | 326.914 ns |  1.10 |    0.05 |         - |          NA |
| Kernel_Cjk | 64   |    441.18 ns |     63.528 ns |   3.482 ns |  0.07 |    0.00 |         - |          NA |
|            |      |              |               |            |       |         |           |             |
| **Dp**         | **96**   | **14,059.44 ns** |  **3,224.179 ns** | **176.728 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Kernel     | 96   |    722.69 ns |     33.862 ns |   1.856 ns |  0.05 |    0.00 |         - |          NA |
| Dp_Cjk     | 96   | 14,893.26 ns | 13,999.733 ns | 767.373 ns |  1.06 |    0.05 |         - |          NA |
| Kernel_Cjk | 96   |  1,496.38 ns |     53.772 ns |   2.947 ns |  0.11 |    0.00 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PartialFitBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                | RowCount | BatchCount | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|---------------------- |--------- |----------- |------------:|-----------:|----------:|------:|--------:|-------:|----------:|------------:|
| **WholeFit**              | **10000**    | **10**         |   **205.29 μs** |   **5.373 μs** |  **0.294 μs** |  **1.00** |    **0.00** |      **-** |     **800 B** |        **1.00** |
| BatchedFit            | 10000    | 10         |   228.39 μs |   6.536 μs |  0.358 μs |  1.11 |    0.00 | 0.2441 |    7784 B |        9.73 |
| SparseFit             | 10000    | 10         |    59.07 μs |   4.735 μs |  0.260 μs |  0.29 |    0.00 |      - |     800 B |        1.00 |
| DenseFitOfTheSameData | 10000    | 10         |   200.18 μs |  31.678 μs |  1.736 μs |  0.98 |    0.01 |      - |     800 B |        1.00 |
|                       |          |            |             |            |           |       |         |        |           |             |
| **WholeFit**              | **10000**    | **100**        |   **204.85 μs** |  **18.467 μs** |  **1.012 μs** |  **1.00** |    **0.01** |      **-** |     **800 B** |        **1.00** |
| BatchedFit            | 10000    | 100        |   255.04 μs |  36.473 μs |  1.999 μs |  1.24 |    0.01 | 4.3945 |   77624 B |       97.03 |
| SparseFit             | 10000    | 100        |    61.76 μs |  12.076 μs |  0.662 μs |  0.30 |    0.00 |      - |     800 B |        1.00 |
| DenseFitOfTheSameData | 10000    | 100        |   197.75 μs |   9.425 μs |  0.517 μs |  0.97 |    0.00 |      - |     800 B |        1.00 |
|                       |          |            |             |            |           |       |         |        |           |             |
| **WholeFit**              | **100000**   | **10**         | **2,067.01 μs** | **682.946 μs** | **37.435 μs** |  **1.00** |    **0.02** |      **-** |     **803 B** |        **1.00** |
| BatchedFit            | 100000   | 10         | 2,028.55 μs |  19.786 μs |  1.085 μs |  0.98 |    0.02 |      - |    7784 B |        9.69 |
| SparseFit             | 100000   | 10         | 1,078.18 μs |  61.408 μs |  3.366 μs |  0.52 |    0.01 |      - |     801 B |        1.00 |
| DenseFitOfTheSameData | 100000   | 10         | 2,000.56 μs | 505.989 μs | 27.735 μs |  0.97 |    0.02 |      - |     803 B |        1.00 |
|                       |          |            |             |            |           |       |         |        |           |             |
| **WholeFit**              | **100000**   | **100**        | **2,040.85 μs** |  **54.639 μs** |  **2.995 μs** |  **1.00** |    **0.00** |      **-** |     **803 B** |        **1.00** |
| BatchedFit            | 100000   | 100        | 2,096.25 μs | 553.583 μs | 30.344 μs |  1.03 |    0.01 | 3.9063 |   77627 B |       96.67 |
| SparseFit             | 100000   | 100        | 1,082.26 μs |  92.805 μs |  5.087 μs |  0.53 |    0.00 |      - |     801 B |        1.00 |
| DenseFitOfTheSameData | 100000   | 100        | 1,973.72 μs |  83.918 μs |  4.600 μs |  0.97 |    0.00 |      - |     803 B |        1.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PartialRatioLongNeedleBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | NeedleLength | Mean         | Error      | StdDev    | Allocated |
|------------ |------------- |-------------:|-----------:|----------:|----------:|
| **Embedded**    | **65**           |    **10.416 μs** |  **1.5331 μs** | **0.0840 μs** |         **-** |
| EqualLength | 65           |     2.974 μs |  0.4814 μs | 0.0264 μs |         - |
| **Embedded**    | **128**          |    **40.595 μs** |  **7.0101 μs** | **0.3842 μs** |         **-** |
| EqualLength | 128          |     5.349 μs |  0.3711 μs | 0.0203 μs |         - |
| **Embedded**    | **512**          | **1,320.913 μs** | **51.7187 μs** | **2.8349 μs** |         **-** |
| EqualLength | 512          |    44.822 μs |  0.8550 μs | 0.0469 μs |         - |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PersistenceBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                 | Mean      | Error     | StdDev    | Gen0     | Gen1     | Gen2     | Allocated   |
|----------------------- |----------:|----------:|----------:|---------:|---------:|---------:|------------:|
| VocabTxt               |  4.324 ms | 4.4662 ms | 0.2448 ms | 109.3750 | 101.5625 |  31.2500 |  3711.63 KB |
| TokenizerJsonWordPiece | 11.738 ms | 1.9329 ms | 0.1059 ms | 187.5000 | 171.8750 |  46.8750 |  5852.31 KB |
| TokenizerJsonUnigram   | 12.878 ms | 0.7098 ms | 0.0389 ms |  78.1250 |  62.5000 |  15.6250 |  4748.83 KB |
| SpieceModel            |  5.159 ms | 0.2933 ms | 0.0161 ms | 101.5625 |  93.7500 |  31.2500 |  4292.27 KB |
| TfidfSave              |  1.642 ms | 0.2646 ms | 0.0145 ms |  21.4844 |  15.6250 |  15.6250 |  2137.05 KB |
| TfidfLoad              |  4.596 ms | 0.4305 ms | 0.0236 ms |  85.9375 |  78.1250 |  23.4375 |  2921.38 KB |
| EmbeddingIndexSave     |  4.998 ms | 1.1026 ms | 0.0604 ms | 257.8125 | 257.8125 | 257.8125 |  20349.9 KB |
| EmbeddingIndexLoad     |  8.454 ms | 0.7739 ms | 0.0424 ms | 179.6875 | 148.4375 | 117.1875 | 16094.39 KB |
| EmbeddingIndexSaveFile | 49.728 ms | 8.7133 ms | 0.4776 ms |        - |        - |        - |   323.43 KB |
| EmbeddingIndexLoadGzip | 73.771 ms | 4.6928 ms | 0.2572 ms |        - |        - |        - | 16095.25 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PrincipalComponentVarianceBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                     | Shape   | Mean         | Error      | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|--------------------------- |-------- |-------------:|-----------:|----------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar_ExplainedVariance** | **100x200** |  **9,246.46 μs** | **213.536 μs** | **11.705 μs** |  **1.00** |    **0.00** |  **46.8750** |  **46.8750** |  **46.8750** | **318.35 KB** |        **1.00** |
| NumFlat_Pca                | 100x200 | 15,012.77 μs | 277.756 μs | 15.225 μs |  1.62 |    0.00 | 187.5000 | 187.5000 | 187.5000 | 628.54 KB |        1.97 |
|                            |         |              |            |           |       |         |          |          |          |           |             |
| **Lodestar_ExplainedVariance** | **2000x10** |    **129.80 μs** |  **37.571 μs** |  **2.059 μs** |  **1.00** |    **0.02** |        **-** |        **-** |        **-** |   **2.45 KB** |        **1.00** |
| NumFlat_Pca                | 2000x10 |    181.26 μs |   6.515 μs |  0.357 μs |  1.40 |    0.02 |        - |        - |        - |   1.94 KB |        0.79 |
|                            |         |              |            |           |       |         |          |          |          |           |             |
| **Lodestar_ExplainedVariance** | **2000x50** |  **2,802.48 μs** |  **91.348 μs** |  **5.007 μs** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |  **42.14 KB** |        **1.00** |
| NumFlat_Pca                | 2000x50 |  2,590.43 μs | 100.803 μs |  5.525 μs |  0.92 |    0.00 |        - |        - |        - |  40.07 KB |        0.95 |
|                            |         |              |            |           |       |         |          |          |          |           |             |
| **Lodestar_ExplainedVariance** | **200x10**  |     **22.47 μs** |   **1.327 μs** |  **0.073 μs** |  **1.00** |    **0.00** |   **0.1221** |        **-** |        **-** |   **2.45 KB** |        **1.00** |
| NumFlat_Pca                | 200x10  |     27.93 μs |   7.548 μs |  0.414 μs |  1.24 |    0.02 |   0.0916 |        - |        - |   1.94 KB |        0.79 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RegressionMetricsBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method   | Samples | Mean        | Error      | StdDev    | Gen0     | Gen1     | Gen2     | Allocated |
|--------- |-------- |------------:|-----------:|----------:|---------:|---------:|---------:|----------:|
| **Mse**      | **100000**  |    **45.59 μs** |   **5.656 μs** |  **0.310 μs** |        **-** |        **-** |        **-** |         **-** |
| Mae      | 100000  |    44.86 μs |   3.594 μs |  0.197 μs |        - |        - |        - |         - |
| R2Score  | 100000  |   110.53 μs |   0.921 μs |  0.050 μs |        - |        - |        - |      64 B |
| MedianAe | 100000  |   538.14 μs | 257.431 μs | 14.111 μs | 199.2188 | 199.2188 | 199.2188 |  800186 B |
| **Mse**      | **1000000** |   **467.07 μs** | **146.397 μs** |  **8.024 μs** |        **-** |        **-** |        **-** |         **-** |
| Mae      | 1000000 |   448.96 μs |  17.423 μs |  0.955 μs |        - |        - |        - |         - |
| R2Score  | 1000000 | 1,114.65 μs | 289.083 μs | 15.846 μs |        - |        - |        - |      65 B |
| MedianAe | 1000000 | 6,928.88 μs | 239.935 μs | 13.152 μs | 320.3125 | 320.3125 | 320.3125 | 8000269 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.SmallArtifactBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                 | Mean            | Error          | StdDev        | Gen0     | Gen1     | Gen2     | Allocated  |
|----------------------- |----------------:|---------------:|--------------:|---------:|---------:|---------:|-----------:|
| CountSaveAsync         |      1,074.6 ns |       376.1 ns |      20.62 ns |   0.3262 |   0.0057 |        - |     5464 B |
| TfidfSaveAsync         |      1,261.8 ns |       154.2 ns |       8.45 ns |   0.3338 |        - |        - |     5592 B |
| HashingSaveAsync       |      1,114.8 ns |       807.4 ns |      44.25 ns |   0.3281 |   0.0057 |        - |     5496 B |
| IndexSaveAsync         |        436.1 ns |       162.9 ns |       8.93 ns |   0.0386 |        - |        - |      648 B |
| CountLoadSeekable1400K | 11,582,168.8 ns | 2,597,926.0 ns | 142,401.09 ns | 890.6250 | 859.3750 | 625.0000 | 12227088 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.StopWordBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method               | Documents | Mean     | Error     | StdDev    | Ratio | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|--------------------- |---------- |---------:|----------:|----------:|------:|---------:|---------:|---------:|-----------:|------------:|
| **Count**                | **200**       | **1.847 ms** | **0.1186 ms** | **0.0065 ms** |  **1.00** | **115.2344** | **115.2344** | **115.2344** |  **869.91 KB** |        **1.00** |
| CountWithStopWords   | 200       | 1.379 ms | 0.0322 ms | 0.0018 ms |  0.75 |  23.4375 |   7.8125 |        - |   407.6 KB |        0.47 |
| Hashing              | 200       | 1.971 ms | 0.1189 ms | 0.0065 ms |  1.07 |  70.3125 |  70.3125 |  70.3125 |  554.26 KB |        0.64 |
| HashingWithStopWords | 200       | 1.671 ms | 0.0758 ms | 0.0042 ms |  0.90 |  15.6250 |   3.9063 |        - |  273.65 KB |        0.31 |
|                      |           |          |           |           |       |          |          |          |            |             |
| **Count**                | **1000**      | **8.739 ms** | **0.1005 ms** | **0.0055 ms** |  **1.00** | **859.3750** | **859.3750** | **859.3750** | **3436.53 KB** |        **1.00** |
| CountWithStopWords   | 1000      | 7.039 ms | 0.3045 ms | 0.0167 ms |  0.81 | 382.8125 | 382.8125 | 382.8125 | 1660.72 KB |        0.48 |
| Hashing              | 1000      | 9.547 ms | 0.7026 ms | 0.0385 ms |  1.09 | 515.6250 | 500.0000 | 500.0000 | 2348.84 KB |        0.68 |
| HashingWithStopWords | 1000      | 8.647 ms | 0.4088 ms | 0.0224 ms |  0.99 | 265.6250 | 265.6250 | 265.6250 | 1139.46 KB |        0.33 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TokenizerIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method       | Model         | Mean      | Error      | StdDev    | Ratio | RatioSD | Gen0      | Allocated | Alloc Ratio |
|------------- |-------------- |----------:|-----------:|----------:|------:|--------:|----------:|----------:|------------:|
| **Lodestar**     | **WordPiece**     |  **21.00 ms** |   **3.768 ms** |  **0.207 ms** |  **1.00** |    **0.01** |  **531.2500** |   **8.71 MB** |        **1.00** |
| MlTokenizers | WordPiece     |  53.84 ms |  11.495 ms |  0.630 ms |  2.56 |    0.03 |  200.0000 |   3.55 MB |        0.41 |
|              |               |           |            |           |       |         |           |           |             |
| **Lodestar**     | **SentencePiece** |  **62.14 ms** |   **1.976 ms** |  **0.108 ms** |  **1.00** |    **0.00** |  **444.4444** |   **7.98 MB** |        **1.00** |
| MlTokenizers | SentencePiece |  68.43 ms |  34.503 ms |  1.891 ms |  1.10 |    0.03 |  250.0000 |   5.65 MB |        0.71 |
|              |               |           |            |           |       |         |           |           |             |
| **Lodestar**     | **ByteLevelBpe**  |  **83.68 ms** |  **41.809 ms** |  **2.292 ms** |  **1.00** |    **0.03** | **1666.6667** |  **28.47 MB** |        **1.00** |
| MlTokenizers | ByteLevelBpe  | 249.35 ms | 183.419 ms | 10.054 ms |  2.98 |    0.13 | 3666.6667 |  59.08 MB |        2.08 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.VectorizerIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method   | Documents | Mean       | Error       | StdDev    | Ratio | RatioSD | Gen0       | Gen1       | Gen2       | Allocated | Alloc Ratio |
|--------- |---------- |-----------:|------------:|----------:|------:|--------:|-----------:|-----------:|-----------:|----------:|------------:|
| **Lodestar** | **200**       |   **3.452 ms** |   **0.5387 ms** | **0.0295 ms** |  **1.00** |    **0.01** |   **152.3438** |   **152.3438** |   **152.3438** |   **1.78 MB** |        **1.00** |
| MlNet    | 200       |  60.166 ms | 102.7246 ms | 5.6307 ms | 17.43 |    1.42 |  7500.0000 |  7500.0000 |  7500.0000 |  28.27 MB |       15.84 |
|          |           |            |             |           |       |         |            |            |            |           |             |
| **Lodestar** | **1000**      |  **17.318 ms** |   **1.9970 ms** | **0.1095 ms** |  **1.00** |    **0.01** |  **1500.0000** |  **1500.0000** |  **1500.0000** |   **8.11 MB** |        **1.00** |
| MlNet    | 1000      | 371.889 ms | 123.2763 ms | 6.7572 ms | 21.47 |    0.36 | 77000.0000 | 77000.0000 | 77000.0000 | 324.35 MB |       40.00 |

<!-- markdownlint-enable MD060 -->

## Against rapidfuzz, in this same run

Both sides on this VM in these minutes, which is what makes the ratio readable where the absolutes are not.

- `levenshtein`
- `indel`
- `metrics`
- `persistence`
- `stats`
- `splitters`
- `transformers`
- `cdist`

### compare-cdist

```text
Python: {'rapidfuzz': '3.14.6', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| cdist_ratio_n50 | 0.172 | 0.036 | 0.21x | 0.172 | 0.036 | 0.21x |
| cdist_wratio_n50 | 2.249 | 2.282 | 1.01x | 2.249 | 2.282 | 1.01x |
| cdist_ratio_varied_n50 | 0.147 | 0.031 | 0.21x | 0.147 | 0.031 | 0.21x |
| cdist_ratio_varied_cutoff90_n50 | 0.060 | 0.031 | 0.52x | 0.060 | 0.031 | 0.52x |
| cdist_ratio_n200 | 2.876 | 0.439 | 0.15x | 2.879 | 0.439 | 0.15x |
| cdist_wratio_n200 | 34.530 | 34.498 | 1.00x | 34.532 | 34.495 | 1.00x |
| cdist_ratio_varied_n200 | 2.429 | 0.385 | 0.16x | 2.431 | 0.385 | 0.16x |
| cdist_ratio_varied_cutoff90_n200 | 1.018 | 0.385 | 0.38x | 1.020 | 0.385 | 0.38x |
| cdist_ratio_n500 | 17.228 | 2.646 | 0.15x | 17.239 | 2.646 | 0.15x |
| cdist_wratio_n500 | 208.393 | 207.330 | 0.99x | 208.554 | 207.324 | 0.99x |
| cdist_ratio_varied_n500 | 14.169 | 2.290 | 0.16x | 14.294 | 2.290 | 0.16x |
| cdist_ratio_varied_cutoff90_n500 | 5.585 | 2.290 | 0.41x | 5.681 | 2.290 | 0.40x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-indel

```text
Python: rapidfuzz 3.14.6 (py 3.12.16)
C#:     Lodestar.Text on .NET 10.0.15 (mode Utf16Unit)
```

<!-- markdownlint-disable MD060 -->

| alphabet | length | Python ns/pair | C# ns/pair | speedup (py/C#) |
|---|---:|---:|---:|:---|
| latin | 8 | 118.2 | 29.5 | 4.00x C# faster |
| latin | 32 | 182.2 | 88.0 | 2.07x C# faster |
| latin | 128 | 440.5 | 396.9 | 1.11x C# faster |
| latin | 512 | 4435.4 | 4885.9 | 1.10x Py faster |
| cjk | 8 | 152.0 | 27.9 | 5.46x C# faster |
| cjk | 32 | 340.6 | 206.4 | 1.65x C# faster |
| cjk | 128 | 1836.3 | 1355.9 | 1.35x C# faster |
| cjk | 512 | 14832.9 | 8723.3 | 1.70x C# faster |

Note: Indel is len(a)+len(b)-2*LCS on both sides, so this compares the subsequence kernels. Lodestar's is Hyyro's bit-parallel LLCS above a pattern of 8 and a rolling-row dynamic program below it (#273).

<!-- markdownlint-enable MD060 -->

### compare-levenshtein

```text
Python: rapidfuzz 3.14.6 (py 3.12.16)
C#:     Lodestar.Text on .NET 10.0.15 (mode Utf16Unit)
```

<!-- markdownlint-disable MD060 -->

| alphabet | length | Python ns/pair | C# ns/pair | speedup (py/C#) |
|---|---:|---:|---:|:---|
| latin | 8 | 151.9 | 18.7 | 8.13x C# faster |
| latin | 32 | 281.6 | 158.3 | 1.78x C# faster |
| latin | 128 | 1712.9 | 865.9 | 1.98x C# faster |
| latin | 512 | 14052.4 | 11511.3 | 1.22x C# faster |
| cjk | 8 | 162.0 | 18.5 | 8.76x C# faster |
| cjk | 32 | 385.7 | 288.6 | 1.34x C# faster |
| cjk | 128 | 2773.1 | 2057.4 | 1.35x C# faster |
| cjk | 512 | 23538.8 | 18992.2 | 1.24x C# faster |

Note: Python times the realistic per-call loop; rapidfuzz's C core uses the bit-parallel Myers algorithm, so it scales better on long strings.

<!-- markdownlint-enable MD060 -->

### compare-metrics

```text
Python: {'scikit-learn': '1.9.1', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| confusion_matrix_n1000_k2 | 0.005 | 0.967 | 205.50x | 0.005 | 0.967 | 205.50x |
| accuracy_n1000_k2 | 0.000 | 0.509 | 3829.43x | 0.000 | 0.509 | 3828.41x |
| precision_recall_f1_macro_n1000_k2 | 0.005 | 1.769 | 359.02x | 0.005 | 1.769 | 359.01x |
| classification_report_n1000_k2 | 0.007 | 6.808 | 951.08x | 0.007 | 6.808 | 951.08x |
| roc_auc_binary_n1000_k2 | 0.018 | 1.895 | 107.72x | 0.018 | 1.895 | 107.71x |
| balanced_accuracy_n1000_k2 | 0.005 | 1.032 | 216.33x | 0.005 | 1.032 | 216.32x |
| matthews_n1000_k2 | 0.005 | 1.970 | 422.85x | 0.005 | 1.970 | 422.82x |
| cohen_kappa_n1000_k2 | 0.005 | 1.072 | 223.97x | 0.005 | 1.072 | 223.95x |
| mse_n1000_k2 | 0.000 | 0.295 | 604.95x | 0.000 | 0.295 | 604.94x |
| mae_n1000_k2 | 0.000 | 0.296 | 610.08x | 0.000 | 0.296 | 610.04x |
| median_ae_n1000_k2 | 0.006 | 0.309 | 56.21x | 0.006 | 0.309 | 56.21x |
| r2_n1000_k2 | 0.001 | 0.358 | 303.32x | 0.001 | 0.358 | 303.31x |
| confusion_matrix_n1000_k10 | 0.005 | 0.967 | 190.64x | 0.005 | 0.967 | 190.64x |
| accuracy_n1000_k10 | 0.000 | 0.512 | 3821.64x | 0.000 | 0.512 | 3821.82x |
| precision_recall_f1_macro_n1000_k10 | 0.006 | 1.762 | 301.20x | 0.006 | 1.762 | 301.21x |
| classification_report_n1000_k10 | 0.011 | 6.883 | 599.28x | 0.011 | 6.883 | 599.30x |
| roc_auc_ovr_macro_n1000_k10 | 0.522 | 9.691 | 18.58x | 0.522 | 9.690 | 18.58x |
| balanced_accuracy_n1000_k10 | 0.006 | 1.029 | 180.50x | 0.006 | 1.029 | 180.51x |
| matthews_n1000_k10 | 0.006 | 1.988 | 356.48x | 0.006 | 1.988 | 356.48x |
| cohen_kappa_n1000_k10 | 0.006 | 1.081 | 179.42x | 0.006 | 1.081 | 179.42x |
| mse_n1000_k10 | 0.000 | 0.295 | 600.33x | 0.000 | 0.295 | 600.32x |
| mae_n1000_k10 | 0.000 | 0.295 | 607.44x | 0.000 | 0.295 | 607.45x |
| median_ae_n1000_k10 | 0.006 | 0.307 | 55.34x | 0.006 | 0.307 | 55.34x |
| r2_n1000_k10 | 0.001 | 0.358 | 300.31x | 0.001 | 0.358 | 300.27x |
| confusion_matrix_n100000_k2 | 0.460 | 10.660 | 23.20x | 0.459 | 10.660 | 23.20x |
| accuracy_n100000_k2 | 0.013 | 3.731 | 288.50x | 0.013 | 3.731 | 288.50x |
| precision_recall_f1_macro_n100000_k2 | 0.460 | 12.319 | 26.79x | 0.460 | 12.319 | 26.79x |
| classification_report_n100000_k2 | 0.463 | 27.040 | 58.46x | 0.463 | 27.039 | 58.46x |
| roc_auc_binary_n100000_k2 | 4.363 | 26.566 | 6.09x | 4.362 | 26.564 | 6.09x |
| balanced_accuracy_n100000_k2 | 0.460 | 10.732 | 23.33x | 0.460 | 10.731 | 23.33x |
| matthews_n100000_k2 | 0.460 | 21.489 | 46.74x | 0.460 | 21.488 | 46.74x |
| cohen_kappa_n100000_k2 | 0.460 | 10.782 | 23.45x | 0.460 | 10.782 | 23.45x |
| mse_n100000_k2 | 0.045 | 0.443 | 9.86x | 0.045 | 0.443 | 9.86x |
| mae_n100000_k2 | 0.045 | 0.449 | 9.95x | 0.045 | 0.449 | 9.95x |
| median_ae_n100000_k2 | 0.685 | 1.786 | 2.61x | 0.730 | 1.786 | 2.44x |
| r2_n100000_k2 | 0.109 | 0.647 | 5.92x | 0.109 | 0.647 | 5.92x |
| confusion_matrix_n100000_k10 | 0.492 | 10.664 | 21.66x | 0.492 | 10.664 | 21.66x |
| accuracy_n100000_k10 | 0.012 | 3.754 | 305.22x | 0.012 | 3.754 | 305.24x |
| precision_recall_f1_macro_n100000_k10 | 0.493 | 12.929 | 26.24x | 0.493 | 12.929 | 26.24x |
| classification_report_n100000_k10 | 0.499 | 29.458 | 59.02x | 0.499 | 29.457 | 59.01x |
| roc_auc_ovr_macro_n100000_k10 | 35.125 | 216.037 | 6.15x | 35.124 | 215.959 | 6.15x |
| balanced_accuracy_n100000_k10 | 0.492 | 10.923 | 22.20x | 0.492 | 10.922 | 22.20x |
| matthews_n100000_k10 | 0.492 | 22.401 | 45.53x | 0.492 | 22.399 | 45.52x |
| cohen_kappa_n100000_k10 | 0.493 | 10.805 | 21.94x | 0.493 | 10.804 | 21.94x |
| mse_n100000_k10 | 0.045 | 0.434 | 9.67x | 0.045 | 0.434 | 9.67x |
| mae_n100000_k10 | 0.045 | 0.430 | 9.57x | 0.045 | 0.430 | 9.57x |
| median_ae_n100000_k10 | 0.669 | 1.784 | 2.67x | 0.712 | 1.784 | 2.50x |
| r2_n100000_k10 | 0.110 | 0.629 | 5.74x | 0.110 | 0.629 | 5.74x |
| confusion_matrix_n1000000_k2 | 4.590 | 99.585 | 21.70x | 4.590 | 99.556 | 21.69x |
| accuracy_n1000000_k2 | 0.121 | 33.111 | 274.20x | 0.121 | 33.111 | 274.21x |
| precision_recall_f1_macro_n1000000_k2 | 4.598 | 107.331 | 23.34x | 4.598 | 107.316 | 23.34x |
| classification_report_n1000000_k2 | 4.599 | 210.012 | 45.66x | 4.599 | 210.009 | 45.66x |
| roc_auc_binary_n1000000_k2 | 54.656 | 285.702 | 5.23x | 54.653 | 285.690 | 5.23x |
| balanced_accuracy_n1000000_k2 | 4.599 | 99.758 | 21.69x | 4.599 | 99.746 | 21.69x |
| matthews_n1000000_k2 | 4.594 | 199.412 | 43.40x | 4.594 | 199.404 | 43.40x |
| cohen_kappa_n1000000_k2 | 4.595 | 99.269 | 21.60x | 4.595 | 99.266 | 21.60x |
| mse_n1000000_k2 | 0.452 | 1.450 | 3.21x | 0.452 | 1.450 | 3.21x |
| mae_n1000000_k2 | 0.455 | 2.094 | 4.60x | 0.455 | 2.094 | 4.60x |
| median_ae_n1000000_k2 | 6.653 | 14.186 | 2.13x | 6.804 | 14.185 | 2.08x |
| r2_n1000000_k2 | 1.099 | 2.777 | 2.53x | 1.099 | 2.776 | 2.53x |
| confusion_matrix_n1000000_k10 | 4.903 | 99.619 | 20.32x | 4.903 | 99.616 | 20.32x |
| accuracy_n1000000_k10 | 0.122 | 33.049 | 271.32x | 0.122 | 33.048 | 271.32x |
| precision_recall_f1_macro_n1000000_k10 | 4.904 | 113.862 | 23.22x | 4.904 | 113.830 | 23.21x |
| classification_report_n1000000_k10 | 4.909 | 235.858 | 48.05x | 4.909 | 235.842 | 48.05x |
| balanced_accuracy_n1000000_k10 | 4.906 | 99.777 | 20.34x | 4.906 | 99.773 | 20.34x |
| matthews_n1000000_k10 | 4.901 | 207.450 | 42.33x | 4.901 | 207.423 | 42.32x |
| cohen_kappa_n1000000_k10 | 4.844 | 99.317 | 20.50x | 4.844 | 99.311 | 20.50x |
| mse_n1000000_k10 | 0.444 | 1.409 | 3.17x | 0.444 | 1.409 | 3.17x |
| mae_n1000000_k10 | 0.452 | 1.982 | 4.38x | 0.452 | 1.982 | 4.38x |
| median_ae_n1000000_k10 | 6.496 | 14.047 | 2.16x | 6.633 | 14.047 | 2.12x |
| r2_n1000000_k10 | 1.123 | 2.513 | 2.24x | 1.123 | 2.513 | 2.24x |

ratio > 1 means Lodestar is faster. cpu is the merge gate for this branch
(docs/guides/performance.md): every operation, every size, must be >= 1x.

<!-- markdownlint-enable MD060 -->

### compare-persistence

```text
Python: {'tokenizers': '0.23.3', 'sentencepiece': '0.2.3', 'scikit-learn': '1.9.1', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu | C# bytes | Py bytes |
|:---|---:|---:|---:|---:|---:|---:|---:|---:|
| vocab_txt | 5.509 | 9.240 | 1.68x | 5.860 | 9.239 | 1.58x | 228,891 | 228,891 |
| tokenizer_json_wordpiece | 12.989 | 15.872 | 1.22x | 13.338 | 15.871 | 1.19x | 706,526 | 706,526 |
| tokenizer_json_unigram | 14.385 | 36.635 | 2.55x | 14.706 | 36.632 | 2.49x | 1,990,038 | 1,990,038 |
| spiece_model | 6.297 | 14.668 | 2.33x | 6.461 | 14.667 | 2.27x | 347,061 | 347,061 |
| tfidf_save | 1.819 | 2.439 | 1.34x | 1.826 | 2.439 | 1.34x | 581,787 | 591,922 |
| tfidf_load | 4.840 | 4.039 | 0.83x | 5.048 | 4.038 | 0.80x | 581,787 | 591,922 |
| embedding_index_save | 5.122 | 1.587 | 0.31x | 5.448 | 1.586 | 0.29x | 20,589,007 | 15,360,128 |
| embedding_index_save_file | 49.376 | 37.342 | 0.76x | 10.464 | 4.939 | 0.47x | 20,589,007 | 15,360,128 |
| embedding_index_load | 8.250 | 1.482 | 0.18x | 8.780 | 1.474 | 0.17x | 20,589,007 | 15,360,128 |
| embedding_index_load_file | 7.914 | 0.881 | 0.11x | 8.508 | 0.880 | 0.10x | 20,589,007 | 15,360,128 |
| embedding_index_load_memory | 6.711 | 1.357 | 0.20x | 6.957 | 1.350 | 0.19x | 20,589,007 | 15,360,128 |
| embedding_index_ingest_npy | 3.308 | 1.370 | 0.41x | 3.475 | 1.364 | 0.39x | 15,360,128 | 15,360,128 |
| embedding_index_view_floor | 0.000 | 0.001 | 89.22x | 0.000 | 0.001 | 89.22x | 20,589,007 | 15,360,128 |
| embedding_index_save_gzip | 413.419 | 582.127 | 1.41x | 413.399 | 582.121 | 1.41x | 15,250,490 | 14,022,374 |
| embedding_index_load_gzip | 70.833 | 66.465 | 0.94x | 70.978 | 66.463 | 0.94x | 15,250,490 | 14,022,374 |

ratio > 1 means Lodestar is faster. cpu is the honest one: elapsed time
hides work .NET does on background GC threads; CPython is single-threaded.
bytes is what the row wrote or read; a results file from before #378
carries none, and the two columns then disappear rather than read zero.

<!-- markdownlint-enable MD060 -->

### compare-splitters

```text
Python: {'scikit-learn': '1.9.1', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| kfold_n10000 | 0.084 | 0.112 | 1.33x | 0.084 | 0.112 | 1.33x |
| stratified_n10000 | 0.176 | 0.851 | 4.83x | 0.176 | 0.851 | 4.83x |
| traintest_n10000 | 0.004 | 0.229 | 52.15x | 0.004 | 0.229 | 52.15x |
| kfold_seeded_n10000 | 0.305 | 0.652 | 2.14x | 0.305 | 0.652 | 2.14x |
| stratified_seeded_n10000 | 0.427 | 1.441 | 3.37x | 0.427 | 1.441 | 3.37x |
| traintest_seeded_n10000 | 0.167 | 0.501 | 3.00x | 0.167 | 0.501 | 3.00x |
| stratified_traintest_n10000 | 0.661 | 2.674 | 4.05x | 0.661 | 2.674 | 4.05x |
| group_kfold_n10000 | 0.119 | 0.579 | 4.88x | 0.119 | 0.579 | 4.88x |
| stratified_group_kfold_n10000 | 0.234 | 30.710 | 131.01x | 0.234 | 30.709 | 131.01x |
| timeseries_n10000 | 0.000 | 0.012 | 98.70x | 0.000 | 0.012 | 98.70x |
| repeated_kfold_n10000 | 0.951 | 1.749 | 1.84x | 0.951 | 1.749 | 1.84x |
| kfold_n100000 | 1.149 | 2.466 | 2.15x | 1.298 | 2.466 | 1.90x |
| stratified_n100000 | 2.193 | 7.099 | 3.24x | 2.362 | 7.094 | 3.00x |
| traintest_n100000 | 0.222 | 0.396 | 1.79x | 0.223 | 0.396 | 1.77x |
| kfold_seeded_n100000 | 3.606 | 7.216 | 2.00x | 3.797 | 7.206 | 1.90x |
| stratified_seeded_n100000 | 4.679 | 12.292 | 2.63x | 4.903 | 12.291 | 2.51x |
| traintest_seeded_n100000 | 2.045 | 1.967 | 0.96x | 2.091 | 1.967 | 0.94x |
| stratified_traintest_n100000 | 8.075 | 23.120 | 2.86x | 8.184 | 23.082 | 2.82x |
| group_kfold_n100000 | 1.608 | 6.922 | 4.30x | 1.780 | 6.909 | 3.88x |
| stratified_group_kfold_n100000 | 2.736 | 307.052 | 112.22x | 2.925 | 307.039 | 104.98x |
| timeseries_n100000 | 0.000 | 0.043 | 358.21x | 0.000 | 0.043 | 358.28x |
| repeated_kfold_n100000 | 9.910 | 20.753 | 2.09x | 10.131 | 20.731 | 2.05x |
| kfold_n1000000 | 10.265 | 18.898 | 1.84x | 11.100 | 18.849 | 1.70x |
| stratified_n1000000 | 21.534 | 64.467 | 2.99x | 22.278 | 64.464 | 2.89x |
| traintest_n1000000 | 0.459 | 2.003 | 4.36x | 0.537 | 2.003 | 3.73x |
| kfold_seeded_n1000000 | 39.621 | 61.380 | 1.55x | 40.842 | 61.317 | 1.50x |
| stratified_seeded_n1000000 | 50.825 | 105.573 | 2.08x | 52.323 | 105.553 | 2.02x |
| traintest_seeded_n1000000 | 20.029 | 16.717 | 0.83x | 20.207 | 16.716 | 0.83x |
| stratified_traintest_n1000000 | 93.624 | 230.506 | 2.46x | 94.128 | 230.488 | 2.45x |
| group_kfold_n1000000 | 16.591 | 54.272 | 3.27x | 17.932 | 54.271 | 3.03x |
| stratified_group_kfold_n1000000 | 29.441 | 3059.234 | 103.91x | 31.296 | 3059.060 | 97.75x |
| timeseries_n1000000 | 0.000 | 0.327 | 3171.45x | 0.000 | 0.327 | 3171.57x |
| repeated_kfold_n1000000 | 110.718 | 177.157 | 1.60x | 113.673 | 177.151 | 1.56x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-stats

```text
Python: {'scipy': '1.18.1', 'statsmodels': '0.15.0', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| welch_t_n1000 | 0.009 | 0.794 | 92.19x | 0.009 | 0.794 | 92.19x |
| mann_whitney_n1000 | 0.030 | 0.720 | 23.85x | 0.030 | 0.720 | 23.85x |
| chi_square_n1000 | 0.000 | 0.328 | 1545.67x | 0.000 | 0.328 | 1545.72x |
| fligner_n1000 | 0.073 | 0.790 | 10.79x | 0.073 | 0.790 | 10.79x |
| anderson_ksamp_n1000 | 0.165 | 0.387 | 2.35x | 0.165 | 0.387 | 2.35x |
| spearman_matrix_n1000 | 0.103 | 0.886 | 8.62x | 0.103 | 0.886 | 8.62x |
| pointbiserial_n1000 | 0.010 | 0.563 | 54.15x | 0.010 | 0.563 | 54.15x |
| welch_t_n10000 | 0.054 | 0.846 | 15.68x | 0.054 | 0.845 | 15.68x |
| mann_whitney_n10000 | 0.731 | 2.775 | 3.80x | 0.731 | 2.775 | 3.79x |
| chi_square_n10000 | 0.001 | 0.332 | 226.46x | 0.001 | 0.332 | 226.45x |
| fligner_n10000 | 1.396 | 3.202 | 2.29x | 1.482 | 3.202 | 2.16x |
| anderson_ksamp_n10000 | 2.025 | 3.952 | 1.95x | 2.153 | 3.952 | 1.84x |
| spearman_matrix_n10000 | 2.173 | 4.693 | 2.16x | 2.238 | 4.693 | 2.10x |
| pointbiserial_n10000 | 0.100 | 0.619 | 6.21x | 0.100 | 0.619 | 6.21x |
| welch_t_n100000 | 0.518 | 1.217 | 2.35x | 0.518 | 1.217 | 2.35x |
| mann_whitney_n100000 | 7.771 | 27.645 | 3.56x | 7.770 | 27.644 | 3.56x |
| chi_square_n100000 | 0.014 | 0.356 | 25.20x | 0.014 | 0.356 | 25.20x |
| fligner_n100000 | 14.774 | 31.847 | 2.16x | 15.173 | 31.845 | 2.10x |
| anderson_ksamp_n100000 | 15.661 | 42.875 | 2.74x | 16.067 | 42.872 | 2.67x |
| spearman_matrix_n100000 | 18.166 | 51.170 | 2.82x | 18.672 | 51.167 | 2.74x |
| pointbiserial_n100000 | 1.294 | 1.407 | 1.09x | 1.308 | 5.611 | 4.29x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-transformers

```text
Python: {'scikit-learn': '1.9.1', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| normalize_n10000 | 0.276 | 0.453 | 1.64x | 0.278 | 0.453 | 1.63x |
| polynomial_n10000 | 0.768 | 1.016 | 1.32x | 0.772 | 1.015 | 1.32x |
| kbins_fit_n10000 | 1.456 | 2.544 | 1.75x | 1.456 | 2.544 | 1.75x |
| kbins_n10000 | 0.719 | 4.532 | 6.30x | 0.826 | 4.532 | 5.49x |
| quantile_fit_n10000 | 1.548 | 3.686 | 2.38x | 1.548 | 3.686 | 2.38x |
| quantile_n10000 | 1.811 | 1.681 | 0.93x | 1.812 | 1.681 | 0.93x |
| power_fit_n10000 | 5.857 | 126.770 | 21.64x | 5.858 | 126.765 | 21.64x |
| power_n10000 | 1.554 | 1.412 | 0.91x | 1.556 | 1.412 | 0.91x |
| knn_impute_n10000 | 7.380 | 23.367 | 3.17x | 7.380 | 93.241 | 12.63x |
| label_n10000 | 1.158 | 0.756 | 0.65x | 1.158 | 0.756 | 0.65x |
| normalize_n100000 | 1.519 | 1.835 | 1.21x | 1.936 | 1.834 | 0.95x |
| polynomial_n100000 | 3.748 | 7.240 | 1.93x | 4.625 | 7.239 | 1.57x |
| kbins_fit_n100000 | 14.626 | 8.194 | 0.56x | 15.473 | 8.194 | 0.53x |
| kbins_n100000 | 7.846 | 12.071 | 1.54x | 9.048 | 12.069 | 1.33x |
| quantile_fit_n100000 | 14.942 | 17.930 | 1.20x | 15.718 | 17.930 | 1.14x |
| quantile_n100000 | 16.736 | 14.540 | 0.87x | 17.207 | 14.539 | 0.84x |
| power_fit_n100000 | 62.616 | 795.829 | 12.71x | 65.433 | 795.809 | 12.16x |
| power_n100000 | 14.303 | 9.080 | 0.63x | 14.765 | 9.080 | 0.61x |
| knn_impute_n100000 | 7.352 | 18.559 | 2.52x | 7.352 | 74.057 | 10.07x |
| label_n100000 | 15.053 | 7.223 | 0.48x | 15.384 | 7.223 | 0.47x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

## Classes selected, and not reached tonight

The run stops starting them when the time left cannot hold one, so these were carried to the next run rather than measured badly or killed mid-flight. They are asked for first tomorrow whether or not anything else changes.

- `AddedTokenScanBenchmarks`
- `BertNormalizerBenchmarks`
- `BitParallelEditDistanceBenchmarks`
- `BkTreeNearestBenchmarks`
- `Bm25Benchmarks`
- `ChainedProductBenchmarks`
- `ClassificationReportBenchmarks`
- `ClassifierCurveBenchmarks`
- `ClusteringAgreementBenchmarks`
- `CosineTopKSelectionBenchmarks`
- `CoxBenchmarks`
- `DamerauLevenshteinBenchmarks`
- `DecompositionWidthBenchmarks`
- `DistributionIncumbentBenchmarks`
- `DistributionTailBenchmarks`
- `DoubleMetaphoneBenchmarks`
- `EmbeddingSearchBenchmarks`
- `EmbeddingSearchHelpersBenchmarks`
- `EncoderIncumbentBenchmarks`
- `FilteredVectorSearchBenchmarks`
- `GlmBenchmarks`
- `GlmNegativeBinomialBenchmarks`
- `GlmOffsetBenchmarks`
- `GlmPoissonBenchmarks`
- `GlsBenchmarks`
- `HacClusterBenchmarks`
- `HouseholderQrBenchmarks`
- `KolmogorovDurbinBenchmarks`
- `KsExactTableBenchmarks`
- `LeastSquaresRoutingBenchmarks`
- `MannWhitneyExactBenchmarks`
- `MathNetInteropBenchmarks`
- `MultiClassRocAucBenchmarks`
- `MultilabelConfusionMatrixBenchmarks`
- `MultinomialLogitBenchmarks`
- `OlsBenchmarks`
- `OsaBenchmarks`
- `PartitionValidityBenchmarks`
- `PrecompiledNormalizerBenchmarks`
- `ProcessExtractBenchmarks`
- `QgramBenchmarks`
- `QuantileBenchmarks`
- `RankTestBenchmarks`
- `RankingMetricsBenchmarks`
- `RatcliffObershelpBenchmarks`
- `RobustCovarianceBenchmarks`
- `RobustScalerSparseBenchmarks`
- `ScalerIncumbentBenchmarks`
- `SentencePieceBpeLineageBenchmarks`
- `SerialCorrelationBenchmarks`
- `SilhouetteBenchmarks`
- `SimilaritySketchBenchmarks`
- `SplitterIncumbentBenchmarks`
- `StationarityBenchmarks`
- `StatsBenchmarks`
- `SurvivalBenchmarks`
- `TextRankBenchmarks`
- `TiledMinHashSignaturesBenchmarks`
- `TokenPatternBenchmarks`
- `TopKAccuracyBenchmarks`
- `TransformerIncumbentBenchmarks`
- `VectorAutoregressionBenchmarks`
- `VectorMathBenchmarks`
- `VectorStoreChurnBenchmarks`
- `VectorizerBenchmarks`
- `WeightedLeastSquaresBenchmarks`

## Comparisons selected, and not reached tonight

The run stops starting them when the time left cannot hold one, so these were carried to the next run rather than measured badly or killed mid-flight. They are asked for first tomorrow whether or not anything else changes.

- `cluster-weighted`
- `cox-extended`
- `cross-conformal`
- `glm`
- `iv`
- `nmf-transform`
- `ols`
- `onehot`
- `panel`
- `survival-aalen`
- `survival-family`
- `survival-parametric`
- `var`

## Asked for last

Each was cut at its phase's stop, tonight or on an earlier night and not run since, or left unsettled by a step that died. They are asked for after everything else, so one that does not fit the window takes only what the rest leave.

- `TiledCosineTopKBenchmarks`
- `TiledSparseDenseProductBenchmarks`

## Ratios that moved

Read against `bench/nightly/ratios.csv` by `tools/nightly_series.py`, under the thresholds that script sets. A ratio moves when either side of it does: read its baseline before calling a movement a regression.

**New tonight: 1.** Each of these had not moved on its previous reading.

| class | parameters | method | kind | tonight | against | change | threshold |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| `LevenshteinIncumbentBenchmarks` | Length=512 | `Fastenshtein` | drift | 45.59 | 35.51 | +24% | 20% |

**Still away from their median: 8.** These moved on an earlier run, and their median has not caught up yet.

| class | parameters | method | kind | tonight | against | change | threshold |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| `MetricsIncumbentBenchmarks` | Samples=1000000, Request=AccuracyAlone | `MlNet` | step | 1593.33 | 890.42 | +79% | 43% |
| `KMeansFitIncumbentBenchmarks` | Shape=50000x8x32 | `MetaNumerics_Fit` | step | 28.4 | 18.12 | +57% | 32% |
| `IndelPatternBenchmarks` | Corpus=unrelated, Length=16 | `Lodestar_HeldPattern` | step | 0.44 | 0.31 | +42% | 30% |
| `IndelPatternBenchmarks` | Corpus=unrelated, Length=32 | `Lodestar_HeldPattern` | step | 0.42 | 0.3 | +40% | 30% |
| `KMeansFitIncumbentBenchmarks` | Shape=10000x16x16 | `MetaNumerics_Fit` | step | 15.7 | 11.25 | +40% | 30% |
| `IndelPatternBenchmarks` | Corpus=unrelated, Length=32 | `FuzzySharp_PerText` | step | 2.25 | 1.64 | +37% | 30% |
| `KMeansFitIncumbentBenchmarks` | Shape=10000x2x8 | `MetaNumerics_Fit` | step | 3.88 | 2.86 | +36% | 30% |
| `MetaNumericsStatsBenchmarks` | SampleSize=100 | `Lodestar_ChiSquare` | drift | 0.02 | 0.03 | -33% | 20% |
