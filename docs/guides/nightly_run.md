# Nightly benchmark run

<!-- nightly-baseline: abe1229cdef482e03997ddd0d364e6a51afe2dd4 -->
<!-- nightly-owed: ClassificationReportBenchmarks ClassifierCurveBenchmarks CosineTopKSelectionBenchmarks DecompositionWidthBenchmarks FilteredVectorSearchBenchmarks GlmNegativeBinomialBenchmarks HouseholderQrBenchmarks KolmogorovDurbinBenchmarks LeastSquaresRoutingBenchmarks MultiClassRocAucBenchmarks MultilabelConfusionMatrixBenchmarks PartitionValidityBenchmarks RankingMetricsBenchmarks TiledCosineTopKBenchmarks TiledMinHashSignaturesBenchmarks TiledSparseDenseProductBenchmarks VectorStoreChurnBenchmarks survival-aalen -->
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

- Commit: `abe1229cdef482e03997ddd0d364e6a51afe2dd4`
- Previous run: `abe1229cdef482e03997ddd0d364e6a51afe2dd4`
- Runner: Linux / X64 (GitHub hosted)

## Classes re-run

Selected by `tools/select_benchmarks.py` from the sources that changed since the previous run, and what earlier nights owed:

- `BitParallelEditDistanceBenchmarks`
- `ChainedProductBenchmarks`
- `StatsBenchmarks`
- `RankTestBenchmarks`
- `DistributionTailBenchmarks`
- `DistributionIncumbentBenchmarks`
- `SplitterIncumbentBenchmarks`
- `StationarityBenchmarks`
- `EncoderIncumbentBenchmarks`
- `TransformerIncumbentBenchmarks`
- `ScalerIncumbentBenchmarks`
- `SerialCorrelationBenchmarks`
- `QuantileBenchmarks`
- `OlsBenchmarks`
- `GlsBenchmarks`
- `MathNetInteropBenchmarks`
- `WeightedLeastSquaresBenchmarks`
- `RobustCovarianceBenchmarks`
- `HacClusterBenchmarks`
- `GlmBenchmarks`
- `GlmPoissonBenchmarks`
- `GlmOffsetBenchmarks`
- `MultinomialLogitBenchmarks`
- `VectorAutoregressionBenchmarks`
- `TextRankBenchmarks`
- `DecompositionBenchmarks`
- `KMeansFitIncumbentBenchmarks`
- `KMeansLloydIncumbentBenchmarks`
- `DbscanIncumbentBenchmarks`
- `DbscanDimensionBenchmarks`
- `AgglomerativeIncumbentBenchmarks`
- `PrincipalComponentVarianceBenchmarks`
- `FuzzBenchmarks`
- `FuzzIncumbentBenchmarks`
- `FuzzCodePointBenchmarks`
- `VarianceAndFitBenchmarks`
- `CorrelationBenchmarks`
- `MetaNumericsStatsBenchmarks`
- `KsAutoBenchmarks`
- `MetricsIncumbentBenchmarks`
- `MetricsBenchmarks`
- `ManyLabelsMetricsBenchmarks`
- `RegressionMetricsBenchmarks`
- `PartialRatioLongNeedleBenchmarks`
- `CoxBenchmarks`
- `SurvivalBenchmarks`
- `SilhouetteBenchmarks`
- `ClusteringAgreementBenchmarks`
- `EmbeddingSearchBenchmarks`
- `MannWhitneyExactBenchmarks`
- `RobustScalerSparseBenchmarks`
- `TopKAccuracyBenchmarks`
- `DamerauLevenshteinBenchmarks`
- `QgramBenchmarks`
- `KsExactTableBenchmarks`
- `ProcessExtractBenchmarks`

### Lodestar.Gpu.Benchmarks.BitParallelEditDistanceBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.23GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | Texts  | TextLength | Device               | Mean       | Error         | StdDev      | Median     | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------ |------- |----------- |--------------------- |-----------:|--------------:|------------:|-----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **CpuBaseline** | **10000**  | **32**         | **CPUAc(...) GPU) [26]** |   **2.550 ms** |     **0.0301 ms** |   **0.0016 ms** |   **2.551 ms** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| GpuResident | 10000  | 32         | CPUAc(...) GPU) [26] |   4.525 ms |    10.0421 ms |   0.5504 ms |   4.294 ms |  1.77 |    0.19 |        - |        - |        - |    42824 B |          NA |
| GpuFromHost | 10000  | 32         | CPUAc(...) GPU) [26] |   6.138 ms |     5.8648 ms |   0.3215 ms |   6.165 ms |  2.41 |    0.11 |  93.7500 |  93.7500 |  93.7500 |   471051 B |          NA |
|             |        |            |                      |            |               |             |            |       |         |          |          |          |            |             |
| **CpuBaseline** | **10000**  | **256**        | **CPUAc(...) GPU) [26]** |  **12.093 ms** |     **0.1547 ms** |   **0.0085 ms** |  **12.094 ms** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| GpuResident | 10000  | 256        | CPUAc(...) GPU) [26] |   9.187 ms |     5.2109 ms |   0.2856 ms |   9.074 ms |  0.76 |    0.02 |        - |        - |        - |    42824 B |          NA |
| GpuFromHost | 10000  | 256        | CPUAc(...) GPU) [26] |  11.837 ms |    17.1698 ms |   0.9411 ms |  12.238 ms |  0.98 |    0.07 | 328.1250 | 328.1250 | 328.1250 |  2711077 B |          NA |
|             |        |            |                      |            |               |             |            |       |         |          |          |          |            |             |
| **CpuBaseline** | **200000** | **32**         | **CPUAc(...) GPU) [26]** |  **51.331 ms** |     **0.5318 ms** |   **0.0292 ms** |  **51.339 ms** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| GpuResident | 200000 | 32         | CPUAc(...) GPU) [26] |  46.502 ms |    58.1825 ms |   3.1892 ms |  45.835 ms |  0.91 |    0.05 |        - |        - |        - |   802824 B |          NA |
| GpuFromHost | 200000 | 32         | CPUAc(...) GPU) [26] |  53.060 ms |    96.6503 ms |   5.2977 ms |  51.139 ms |  1.03 |    0.09 | 444.4444 | 444.4444 | 444.4444 |  8071886 B |          NA |
|             |        |            |                      |            |               |             |            |       |         |          |          |          |            |             |
| **CpuBaseline** | **200000** | **256**        | **CPUAc(...) GPU) [26]** | **240.906 ms** |     **7.8009 ms** |   **0.4276 ms** | **240.801 ms** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| GpuResident | 200000 | 256        | CPUAc(...) GPU) [26] | 147.798 ms |   103.5651 ms |   5.6768 ms | 147.962 ms |  0.61 |    0.02 |        - |        - |        - |   802824 B |          NA |
| GpuFromHost | 200000 | 256        | CPUAc(...) GPU) [26] | 325.839 ms | 2,844.0286 ms | 155.8908 ms | 243.414 ms |  1.35 |    0.56 | 500.0000 | 500.0000 | 500.0000 | 52871204 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Gpu.Benchmarks.ChainedProductBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.70GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method       | Rows  | Width | Device               | Mean          | Error         | StdDev      | Ratio | RatioSD | Gen0       | Gen1       | Gen2       | Allocated | Alloc Ratio |
|------------- |------ |------ |--------------------- |--------------:|--------------:|------------:|------:|--------:|-----------:|-----------:|-----------:|----------:|------------:|
| **RoundTripped** | **2000**  | **32**    | **CPUAc(...) GPU) [26]** |  **2,079.140 ms** | **7,009.5460 ms** | **384.2169 ms** | **1.021** |    **0.22** |          **-** |          **-** |          **-** |   **7.32 MB** |        **1.00** |
| Chained      | 2000  | 32    | CPUAc(...) GPU) [26] |  1,815.889 ms | 1,465.7079 ms |  80.3404 ms | 0.892 |    0.13 |          - |          - |          - |   5.36 MB |        0.73 |
| CpuBaseline  | 2000  | 32    | CPUAc(...) GPU) [26] |      1.551 ms |     0.3510 ms |   0.0192 ms | 0.001 |    0.00 |   318.3594 |   318.3594 |   318.3594 |   1.47 MB |        0.20 |
|              |       |       |                      |               |               |             |       |         |            |            |            |           |             |
| **RoundTripped** | **2000**  | **128**   | **CPUAc(...) GPU) [26]** |  **7,191.498 ms** | **3,165.9664 ms** | **173.5373 ms** | **1.000** |    **0.03** |  **1000.0000** |  **1000.0000** |  **1000.0000** |  **37.82 MB** |        **1.00** |
| Chained      | 2000  | 128   | CPUAc(...) GPU) [26] |  7,169.902 ms | 1,018.9023 ms |  55.8495 ms | 0.997 |    0.02 |  1000.0000 |  1000.0000 |  1000.0000 |  34.63 MB |        0.92 |
| CpuBaseline  | 2000  | 128   | CPUAc(...) GPU) [26] |      6.977 ms |     0.9728 ms |   0.0533 ms | 0.001 |    0.00 |   492.1875 |   492.1875 |   492.1875 |   5.86 MB |        0.15 |
|              |       |       |                      |               |               |             |       |         |            |            |            |           |             |
| **RoundTripped** | **20000** | **32**    | **CPUAc(...) GPU) [26]** |  **7,190.145 ms** | **4,549.2815 ms** | **249.3615 ms** | **1.001** |    **0.04** |  **1000.0000** |  **1000.0000** |  **1000.0000** |  **44.09 MB** |        **1.00** |
| Chained      | 20000 | 32    | CPUAc(...) GPU) [26] |  7,316.621 ms |   667.0202 ms |  36.5616 ms | 1.018 |    0.03 |  1000.0000 |  1000.0000 |  1000.0000 |  42.13 MB |        0.96 |
| CpuBaseline  | 20000 | 32    | CPUAc(...) GPU) [26] |      9.310 ms |    14.1811 ms |   0.7773 ms | 0.001 |    0.00 |   343.7500 |   343.7500 |   343.7500 |   5.86 MB |        0.13 |
|              |       |       |                      |               |               |             |       |         |            |            |            |           |             |
| **RoundTripped** | **20000** | **128**   | **CPUAc(...) GPU) [26]** | **29,599.565 ms** | **7,654.8551 ms** | **419.5884 ms** | **1.000** |    **0.02** | **14000.0000** | **13000.0000** | **12000.0000** | **388.75 MB** |        **1.00** |
| Chained      | 20000 | 128   | CPUAc(...) GPU) [26] | 30,422.970 ms | 7,938.8501 ms | 435.1552 ms | 1.028 |    0.02 | 20000.0000 | 19000.0000 | 18000.0000 | 385.12 MB |        0.99 |
| CpuBaseline  | 20000 | 128   | CPUAc(...) GPU) [26] |     24.847 ms |     4.3938 ms |   0.2408 ms | 0.001 |    0.00 |   312.5000 |   312.5000 |   312.5000 |  23.44 MB |        0.06 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.CorrelationBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.61GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                         | PairCount | Mean             | Error           | StdDev        | Ratio    | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|------------------------------- |---------- |-----------------:|----------------:|--------------:|---------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar_Pearson**               | **100**       |         **982.3 ns** |        **71.58 ns** |       **3.92 ns** |     **1.00** |    **0.00** |        **-** |        **-** |        **-** |         **-** |          **NA** |
| MetaNumerics_Pearson           | 100       |         797.2 ns |        74.15 ns |       4.06 ns |     0.81 |    0.00 |   0.0095 |        - |        - |     168 B |          NA |
| Lodestar_Spearman              | 100       |       2,651.6 ns |       350.18 ns |      19.19 ns |     2.70 |    0.02 |   0.2441 |        - |        - |    4144 B |          NA |
| MetaNumerics_Spearman          | 100       |       3,736.4 ns |       703.85 ns |      38.58 ns |     3.80 |    0.04 |   0.1183 |        - |        - |    2024 B |          NA |
| Lodestar_KendallTau            | 100       |       5,479.6 ns |       171.11 ns |       9.38 ns |     5.58 |    0.02 |        - |        - |        - |         - |          NA |
| MetaNumerics_KendallTau        | 100       |      10,749.7 ns |     2,119.35 ns |     116.17 ns |    10.94 |    0.11 |        - |        - |        - |     152 B |          NA |
| Lodestar_KendallTau_Asymptotic | 100       |       5,476.2 ns |     1,081.23 ns |      59.27 ns |     5.57 |    0.06 |        - |        - |        - |         - |          NA |
|                                |           |                  |                 |               |          |         |          |          |          |           |             |
| **Lodestar_Pearson**               | **10000**     |      **84,846.6 ns** |     **5,110.16 ns** |     **280.11 ns** |     **1.00** |    **0.00** |        **-** |        **-** |        **-** |         **-** |          **NA** |
| MetaNumerics_Pearson           | 10000     |      56,695.6 ns |     1,894.71 ns |     103.86 ns |     0.67 |    0.00 |        - |        - |        - |     168 B |          NA |
| Lodestar_Spearman              | 10000     |   1,135,254.6 ns |   105,148.54 ns |   5,763.55 ns |    13.38 |    0.07 | 166.0156 | 166.0156 | 166.0156 | 1324791 B |          NA |
| MetaNumerics_Spearman          | 10000     |   1,951,260.4 ns |   121,835.08 ns |   6,678.19 ns |    23.00 |    0.09 |   7.8125 |        - |        - |  160424 B |          NA |
| Lodestar_KendallTau            | 10000     |   2,125,784.3 ns |    38,251.24 ns |   2,096.68 ns |    25.05 |    0.07 |        - |        - |        - |         - |          NA |
| MetaNumerics_KendallTau        | 10000     | 288,782,461.2 ns | 5,833,323.51 ns | 319,744.15 ns | 3,403.61 |   10.25 |        - |        - |        - |     152 B |          NA |
| Lodestar_KendallTau_Asymptotic | 10000     |   2,128,863.6 ns |    29,030.17 ns |   1,591.24 ns |    25.09 |    0.07 |        - |        - |        - |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.DistributionIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.18GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                          | Mean        | Error      | StdDev    | Ratio | Gen0   | Allocated | Alloc Ratio |
|-------------------------------- |------------:|-----------:|----------:|------:|-------:|----------:|------------:|
| Lodestar_StudentCdf             | 2,447.52 ns | 250.961 ns | 13.756 ns | 1.000 |      - |         - |          NA |
| MathNet_StudentCdf              |   299.83 ns |  31.878 ns |  1.747 ns | 0.123 |      - |         - |          NA |
| MetaNumerics_StudentCdf         |   340.63 ns |  65.116 ns |  3.569 ns | 0.139 |      - |         - |          NA |
| Lodestar_StudentQuantile        | 7,374.93 ns |  85.233 ns |  4.672 ns | 3.013 |      - |         - |          NA |
| MathNet_StudentQuantile         | 5,643.48 ns | 381.119 ns | 20.890 ns | 2.306 |      - |     112 B |          NA |
| MetaNumerics_StudentQuantile    | 1,190.66 ns | 112.251 ns |  6.153 ns | 0.486 | 0.0172 |     288 B |          NA |
| Lodestar_FisherCdf              |   774.33 ns |   7.870 ns |  0.431 ns | 0.316 |      - |         - |          NA |
| MathNet_FisherCdf               |   131.39 ns |   2.001 ns |  0.110 ns | 0.054 |      - |         - |          NA |
| MetaNumerics_FisherCdf          |   135.40 ns |  17.841 ns |  0.978 ns | 0.055 |      - |         - |          NA |
| Lodestar_FisherQuantile         | 2,811.03 ns |  12.164 ns |  0.667 ns | 1.149 |      - |         - |          NA |
| MathNet_FisherQuantile          | 2,672.10 ns | 282.232 ns | 15.470 ns | 1.092 | 0.0038 |     104 B |          NA |
| MetaNumerics_FisherQuantile     |   318.44 ns |   8.171 ns |  0.448 ns | 0.130 |      - |         - |          NA |
| Lodestar_ChiSquaredCdf          |    40.90 ns |   3.617 ns |  0.198 ns | 0.017 |      - |         - |          NA |
| MathNet_ChiSquaredCdf           |    61.37 ns |  12.579 ns |  0.689 ns | 0.025 |      - |         - |          NA |
| MetaNumerics_ChiSquaredCdf      |    72.16 ns |  12.023 ns |  0.659 ns | 0.029 |      - |         - |          NA |
| Lodestar_ChiSquaredQuantile     |   359.00 ns |  19.061 ns |  1.045 ns | 0.147 |      - |         - |          NA |
| MathNet_ChiSquaredQuantile      |   472.03 ns |  64.470 ns |  3.534 ns | 0.193 |      - |         - |          NA |
| MetaNumerics_ChiSquaredQuantile |   390.32 ns |  14.300 ns |  0.784 ns | 0.159 |      - |         - |          NA |
| Lodestar_NormalCdf              |    24.36 ns |   5.114 ns |  0.280 ns | 0.010 |      - |         - |          NA |
| MathNet_NormalCdf               |    22.42 ns |  12.557 ns |  0.688 ns | 0.009 |      - |         - |          NA |
| MetaNumerics_NormalCdf          |    65.11 ns |   3.084 ns |  0.169 ns | 0.027 |      - |         - |          NA |
| Lodestar_NormalQuantile         |    29.03 ns |   5.214 ns |  0.286 ns | 0.012 |      - |         - |          NA |
| MathNet_NormalQuantile          |    30.49 ns |   0.280 ns |  0.015 ns | 0.012 |      - |         - |          NA |
| MetaNumerics_NormalQuantile     |   179.08 ns |   0.395 ns |  0.022 ns | 0.073 |      - |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.DistributionTailBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.22GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                     | Mean      | Error    | StdDev   | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------------------- |----------:|---------:|---------:|------:|--------:|----------:|------------:|
| ChiSquaredSfOneDf          |  31.14 ns | 6.100 ns | 0.334 ns |  1.00 |    0.01 |         - |          NA |
| ChiSquaredSfFourDf         |  13.49 ns | 1.847 ns | 0.101 ns |  0.43 |    0.00 |         - |          NA |
| ChiSquaredSfThreeDfFarTail |  43.52 ns | 1.581 ns | 0.087 ns |  1.40 |    0.01 |         - |          NA |
| ChiSquaredSfHundredDf      |  75.80 ns | 2.915 ns | 0.160 ns |  2.43 |    0.02 |         - |          NA |
| ChiSquaredSfFractionalDf   | 269.30 ns | 8.174 ns | 0.448 ns |  8.65 |    0.08 |         - |          NA |
| NormalQuantile             |  28.80 ns | 0.235 ns | 0.013 ns |  0.93 |    0.01 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlmBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.09GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method       | SampleSize | Regressors | Mean      | Error      | StdDev    | Ratio | RatioSD | Gen0    | Gen1    | Allocated  | Alloc Ratio |
|------------- |----------- |----------- |----------:|-----------:|----------:|------:|--------:|--------:|--------:|-----------:|------------:|
| **Lodestar_Glm** | **200**        | **1**          |  **34.49 μs** |   **4.118 μs** |  **0.226 μs** |  **1.00** |    **0.01** |  **0.7324** |       **-** |   **12.16 KB** |        **1.00** |
| Accord_Glm   | 200        | 1          |  54.57 μs |  11.348 μs |  0.622 μs |  1.58 |    0.02 |  7.2021 |  0.3052 |  117.67 KB |        9.67 |
|              |            |            |           |            |           |       |         |         |         |            |             |
| **Lodestar_Glm** | **200**        | **3**          |  **42.36 μs** |  **11.019 μs** |  **0.604 μs** |  **1.00** |    **0.02** |  **1.1597** |       **-** |   **19.43 KB** |        **1.00** |
| Accord_Glm   | 200        | 3          | 101.75 μs |  13.637 μs |  0.747 μs |  2.40 |    0.03 | 10.2539 |  0.6104 |  168.44 KB |        8.67 |
|              |            |            |           |            |           |       |         |         |         |            |             |
| **Lodestar_Glm** | **2000**       | **1**          | **333.30 μs** |   **7.119 μs** |  **0.390 μs** |  **1.00** |    **0.00** |  **6.3477** |  **0.9766** |   **110.6 KB** |        **1.00** |
| Accord_Glm   | 2000       | 1          | 364.66 μs |  86.078 μs |  4.718 μs |  1.09 |    0.01 | 53.7109 | 16.1133 |  881.77 KB |        7.97 |
|              |            |            |           |            |           |       |         |         |         |            |             |
| **Lodestar_Glm** | **2000**       | **3**          | **403.81 μs** |  **27.852 μs** |  **1.527 μs** |  **1.00** |    **0.00** | **10.2539** |  **4.8828** |  **174.12 KB** |        **1.00** |
| Accord_Glm   | 2000       | 3          | 717.00 μs | 195.191 μs | 10.699 μs |  1.78 |    0.02 | 77.1484 | 33.2031 | 1265.51 KB |        7.27 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlmOffsetBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.23GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method              | SampleSize | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|-------------------- |----------- |------------:|-----------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Poisson**             | **200**        |    **29.74 μs** |   **0.545 μs** |  **0.030 μs** |  **1.00** |    **0.00** |   **0.7324** |        **-** |        **-** |   **12.16 KB** |        **1.00** |
| PoissonWithExposure | 200        |    59.97 μs |  12.623 μs |  0.692 μs |  2.02 |    0.02 |   1.2207 |        - |        - |   20.56 KB |        1.69 |
|                     |            |             |            |           |       |         |          |          |          |            |             |
| **Poisson**             | **20000**      | **4,035.00 μs** | **165.169 μs** |  **9.053 μs** |  **1.00** |    **0.00** | **328.1250** | **328.1250** | **328.1250** | **1097.61 KB** |        **1.00** |
| PoissonWithExposure | 20000      | 7,634.29 μs | 890.474 μs | 48.810 μs |  1.89 |    0.01 | 546.8750 | 546.8750 | 546.8750 | 1878.12 KB |        1.71 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlmPoissonBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | MeanCount | Mean     | Error    | StdDev  | Gen0   | Gen1   | Allocated |
|------- |---------- |---------:|---------:|--------:|-------:|-------:|----------:|
| **Fit**    | **5**         | **321.2 μs** | **51.17 μs** | **2.80 μs** | **6.3477** | **0.9766** |  **110.6 KB** |
| **Fit**    | **50000**     | **297.1 μs** | **34.32 μs** | **1.88 μs** | **6.3477** | **0.9766** |  **110.6 KB** |
| **Fit**    | **5000000**   | **318.5 μs** |  **5.12 μs** | **0.28 μs** | **6.3477** | **0.9766** |  **110.6 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlsBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method       | SampleSize | Mean          | Error          | StdDev       | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------- |----------- |--------------:|---------------:|-------------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Gls** | **50**         |      **52.48 μs** |       **2.874 μs** |     **0.158 μs** |  **1.00** |    **0.00** |   **1.6479** |   **0.0610** |        **-** |   **27.16 KB** |        **1.00** |
| MathNet_Gls  | 50         |     103.07 μs |       6.720 μs |     0.368 μs |  1.96 |    0.01 |   1.9531 |   0.1221 |        - |   32.99 KB |        1.21 |
|              |            |               |                |              |       |         |          |          |          |            |             |
| **Lodestar_Gls** | **200**        |     **675.80 μs** |      **40.664 μs** |     **2.229 μs** |  **1.00** |    **0.00** |  **99.6094** |  **99.6094** |  **99.6094** |   **336.6 KB** |        **1.00** |
| MathNet_Gls  | 200        |   1,956.02 μs |     240.628 μs |    13.190 μs |  2.89 |    0.02 |  97.6563 |  97.6563 |  97.6563 |  370.08 KB |        1.10 |
|              |            |               |                |              |       |         |          |          |          |            |             |
| **Lodestar_Gls** | **500**        |   **7,061.87 μs** |   **1,704.302 μs** |    **93.419 μs** |  **1.00** |    **0.02** | **320.3125** | **320.3125** | **320.3125** | **2010.16 KB** |        **1.00** |
| MathNet_Gls  | 500        |  22,283.61 μs |   4,499.457 μs |   246.630 μs |  3.16 |    0.05 | 281.2500 | 281.2500 | 281.2500 | 2226.74 KB |        1.11 |
|              |            |               |                |              |       |         |          |          |          |            |             |
| **Lodestar_Gls** | **1000**       |  **51,260.98 μs** |   **1,470.031 μs** |    **80.577 μs** |  **1.00** |    **0.00** | **100.0000** | **100.0000** | **100.0000** |  **7924.1 KB** |        **1.00** |
| MathNet_Gls  | 1000       | 140,519.13 μs | 159,337.404 μs | 8,733.821 μs |  2.74 |    0.15 |        - |        - |        - | 8847.29 KB |        1.12 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.HacClusterBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.66GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method    | SampleSize | Mean         | Error       | StdDev     | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|---------- |----------- |-------------:|------------:|-----------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Nonrobust** | **100**        |    **40.217 μs** |   **4.7851 μs** |  **0.2623 μs** |  **1.00** |    **0.01** |   **0.1221** |        **-** |        **-** |   **2.71 KB** |        **1.00** |
| Hc0       | 100        |    10.154 μs |   1.9070 μs |  0.1045 μs |  0.25 |    0.00 |   0.5188 |        - |        - |   8.48 KB |        3.13 |
| Hac       | 100        |    19.154 μs |   0.9996 μs |  0.0548 μs |  0.48 |    0.00 |   0.7629 |        - |        - |  12.66 KB |        4.67 |
| Cluster   | 100        |     9.115 μs |   0.2815 μs |  0.0154 μs |  0.23 |    0.00 |   0.5798 |        - |        - |   9.52 KB |        3.51 |
|           |            |              |             |            |       |         |          |          |          |           |             |
| **Nonrobust** | **10000**      |   **468.177 μs** |  **48.0495 μs** |  **2.6338 μs** |  **1.00** |    **0.01** |   **4.3945** |   **0.9766** |        **-** |  **80.05 KB** |        **1.00** |
| Hc0       | 10000      |   901.531 μs | 139.8743 μs |  7.6670 μs |  1.93 |    0.02 | 124.0234 | 124.0234 | 124.0234 | 472.59 KB |        5.90 |
| Hac       | 10000      | 1,988.410 μs | 395.2369 μs | 21.6643 μs |  4.25 |    0.05 | 246.0938 | 246.0938 | 246.0938 | 863.53 KB |       10.79 |
| Cluster   | 10000      |   783.941 μs |  99.8802 μs |  5.4748 μs |  1.67 |    0.01 | 124.0234 | 124.0234 | 124.0234 | 564.95 KB |        7.06 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.KsAutoBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.68GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method            | SampleSize | Mean        | Error     | StdDev   | Ratio | Gen0   | Allocated | Alloc Ratio |
|------------------ |----------- |------------:|----------:|---------:|------:|-------:|----------:|------------:|
| **Before_Asymptotic** | **1000**       |    **32.58 μs** |  **1.597 μs** | **0.088 μs** |  **1.00** | **0.9155** |  **15.73 KB** |        **1.00** |
| After_Auto        | 1000       |    33.29 μs |  1.073 μs | 0.059 μs |  1.02 | 0.9155 |  15.67 KB |        1.00 |
|                   |            |             |           |          |       |        |           |             |
| **Before_Asymptotic** | **10000**      | **1,986.57 μs** | **86.174 μs** | **4.724 μs** |  **1.00** | **7.8125** |  **156.3 KB** |        **1.00** |
| After_Auto        | 10000      | 1,459.02 μs | 47.978 μs | 2.630 μs |  0.73 | 7.8125 |  156.3 KB |        1.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.KsExactTableBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method        | Shape    | Mean        | Error      | StdDev    | Gen0   | Allocated |
|-------------- |--------- |------------:|-----------:|----------:|-------:|----------:|
| **TwoSidedExact** | **999x1001** | **3,400.70 μs** | **284.152 μs** | **15.575 μs** |      **-** |  **39.27 KB** |
| **TwoSidedExact** | **99x101**   |    **46.88 μs** |   **3.349 μs** |  **0.184 μs** | **0.2441** |   **4.12 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.MannWhitneyExactBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.18GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | Shape   | Mean     | Error    | StdDev  | Gen0      | Gen1      | Gen2      | Allocated |
|------- |-------- |---------:|---------:|--------:|----------:|----------:|----------:|----------:|
| **Exact**  | **141x141** | **553.7 ms** | **134.4 ms** | **7.37 ms** | **1000.0000** | **1000.0000** | **1000.0000** |  **43.23 MB** |
| **Exact**  | **8x2500**  | **440.8 ms** | **118.2 ms** | **6.48 ms** |         **-** |         **-** |         **-** |    **2.9 MB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.MathNetInteropBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.66GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method           | Size | Mean          | Error        | StdDev      | Gen0   | Gen1   | Gen2   | Allocated  |
|----------------- |----- |--------------:|-------------:|------------:|-------:|-------:|-------:|-----------:|
| **Diagonal**         | **1000** |      **3.975 μs** |     **2.631 μs** |   **0.1442 μs** | **0.9613** | **0.0381** |      **-** |   **15.75 KB** |
| SparseDense      | 1000 |  1,566.057 μs |   191.503 μs |  10.4969 μs | 5.8594 |      - |      - |  126.59 KB |
| ToSparseSorted   | 1000 |     17.527 μs |     1.490 μs |   0.0817 μs | 7.4768 | 0.9155 |      - |  122.69 KB |
| ToSparseReversed | 1000 |     87.134 μs |    10.293 μs |   0.5642 μs | 7.6904 | 2.4414 |      - |  126.63 KB |
| **Diagonal**         | **4000** |     **16.130 μs** |     **3.766 μs** |   **0.2064 μs** | **3.8147** | **0.2136** |      **-** |   **62.63 KB** |
| SparseDense      | 4000 | 26,638.280 μs | 3,065.959 μs | 168.0556 μs |      - |      - |      - | 1909.52 KB |
| ToSparseSorted   | 4000 |    526.432 μs |   105.148 μs |   5.7635 μs | 7.8125 | 7.8125 | 7.8125 | 1893.93 KB |
| ToSparseReversed | 4000 |  1,299.021 μs |   415.687 μs |  22.7852 μs | 7.8125 | 7.8125 | 7.8125 | 1909.56 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.MetaNumericsStatsBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                         | SampleSize | Mean           | Error         | StdDev      | Ratio  | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------- |----------- |---------------:|--------------:|------------:|-------:|--------:|-------:|----------:|------------:|
| **Lodestar_StudentT**              | **100**        |     **5,271.8 ns** |     **212.58 ns** |    **11.65 ns** |   **1.00** |    **0.00** |      **-** |      **64 B** |        **1.00** |
| MetaNumerics_StudentT          | 100        |     2,185.9 ns |     225.80 ns |    12.38 ns |   0.41 |    0.00 | 0.0038 |     104 B |        1.62 |
| Lodestar_MannWhitney           | 100        |     2,364.2 ns |     585.16 ns |    32.07 ns |   0.45 |    0.01 |      - |         - |        0.00 |
| MetaNumerics_MannWhitney       | 100        |     3,848.3 ns |     750.25 ns |    41.12 ns |   0.73 |    0.01 | 0.0687 |    1176 B |       18.38 |
| Lodestar_KruskalWallis         | 100        |     7,698.4 ns |   2,836.35 ns |   155.47 ns |   1.46 |    0.03 |      - |      32 B |        0.50 |
| MetaNumerics_KruskalWallis     | 100        |     9,399.1 ns |   2,697.53 ns |   147.86 ns |   1.78 |    0.02 | 0.1068 |    1896 B |       29.62 |
| Lodestar_KolmogorovSmirnov     | 100        |     2,476.0 ns |     227.27 ns |    12.46 ns |   0.47 |    0.00 | 0.0954 |    1648 B |       25.75 |
| MetaNumerics_KolmogorovSmirnov | 100        |     3,872.9 ns |     193.24 ns |    10.59 ns |   0.73 |    0.00 | 0.0687 |    1168 B |       18.25 |
| Lodestar_OneWayAnova           | 100        |     1,659.2 ns |      55.62 ns |     3.05 ns |   0.31 |    0.00 | 0.0019 |      32 B |        0.50 |
| MetaNumerics_OneWayAnova       | 100        |     3,151.5 ns |     161.64 ns |     8.86 ns |   0.60 |    0.00 | 0.0420 |     744 B |       11.62 |
| Lodestar_Wilcoxon              | 100        |     1,095.0 ns |     151.36 ns |     8.30 ns |   0.21 |    0.00 | 0.0496 |     856 B |       13.38 |
| MetaNumerics_Wilcoxon          | 100        |     1,062.5 ns |     267.27 ns |    14.65 ns |   0.20 |    0.00 | 0.0572 |     976 B |       15.25 |
| Lodestar_FisherExact           | 100        |       457.2 ns |      23.12 ns |     1.27 ns |   0.09 |    0.00 |      - |         - |        0.00 |
| MetaNumerics_FisherExact       | 100        |     1,548.1 ns |      72.62 ns |     3.98 ns |   0.29 |    0.00 | 0.0553 |     944 B |       14.75 |
| Lodestar_ChiSquare             | 100        |       112.8 ns |       8.63 ns |     0.47 ns |   0.02 |    0.00 | 0.0100 |     168 B |        2.62 |
| MetaNumerics_ChiSquare         | 100        |       667.2 ns |      61.44 ns |     3.37 ns |   0.13 |    0.00 | 0.0572 |     968 B |       15.12 |
|                                |            |                |               |             |        |         |        |           |             |
| **Lodestar_StudentT**              | **10000**      |    **55,718.1 ns** |   **2,523.51 ns** |   **138.32 ns** |  **1.000** |    **0.00** |      **-** |      **64 B** |        **1.00** |
| MetaNumerics_StudentT          | 10000      |   178,709.4 ns |   1,751.32 ns |    96.00 ns |  3.207 |    0.01 |      - |     104 B |        1.62 |
| Lodestar_MannWhitney           | 10000      |   691,967.5 ns |  34,342.58 ns | 1,882.43 ns | 12.419 |    0.04 |      - |         - |        0.00 |
| MetaNumerics_MannWhitney       | 10000      | 2,073,323.8 ns | 156,328.57 ns | 8,568.90 ns | 37.211 |    0.16 | 3.9063 |   80376 B |    1,255.88 |
| Lodestar_KruskalWallis         | 10000      | 1,471,031.5 ns | 132,068.38 ns | 7,239.11 ns | 26.401 |    0.13 |      - |      32 B |        0.50 |
| MetaNumerics_KruskalWallis     | 10000      | 3,588,206.4 ns | 122,455.14 ns | 6,712.18 ns | 64.400 |    0.17 | 3.9063 |  120696 B |    1,885.88 |
| Lodestar_KolmogorovSmirnov     | 10000      | 1,456,179.5 ns |  77,619.48 ns | 4,254.59 ns | 26.135 |    0.09 | 7.8125 |  160048 B |    2,500.75 |
| MetaNumerics_KolmogorovSmirnov | 10000      | 2,157,458.6 ns | 163,395.33 ns | 8,956.25 ns | 38.721 |    0.16 | 3.9063 |   80368 B |    1,255.75 |
| Lodestar_OneWayAnova           | 10000      |    85,797.5 ns |   4,273.26 ns |   234.23 ns |  1.540 |    0.00 |      - |      32 B |        0.50 |
| MetaNumerics_OneWayAnova       | 10000      |   267,448.2 ns |   7,031.12 ns |   385.40 ns |  4.800 |    0.01 |      - |     744 B |       11.62 |
| Lodestar_Wilcoxon              | 10000      |   213,565.3 ns |  22,899.45 ns | 1,255.20 ns |  3.833 |    0.02 | 4.6387 |   80056 B |    1,250.88 |
| MetaNumerics_Wilcoxon          | 10000      |   383,929.2 ns |  39,217.04 ns | 2,149.62 ns |  6.891 |    0.04 | 4.3945 |   80176 B |    1,252.75 |
| Lodestar_FisherExact           | 10000      |       457.3 ns |      14.43 ns |     0.79 ns |  0.008 |    0.00 |      - |         - |        0.00 |
| MetaNumerics_FisherExact       | 10000      |     1,540.4 ns |     250.06 ns |    13.71 ns |  0.028 |    0.00 | 0.0553 |     944 B |       14.75 |
| Lodestar_ChiSquare             | 10000      |       114.7 ns |       7.25 ns |     0.40 ns |  0.002 |    0.00 | 0.0100 |     168 B |        2.62 |
| MetaNumerics_ChiSquare         | 10000      |       674.4 ns |      34.38 ns |     1.88 ns |  0.012 |    0.00 | 0.0572 |     968 B |       15.12 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.MultinomialLogitBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.68GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method   | SampleSize | Mean       | Error       | StdDev   | Ratio | RatioSD | Gen0     | Gen1     | Allocated  | Alloc Ratio |
|--------- |----------- |-----------:|------------:|---------:|------:|--------:|---------:|---------:|-----------:|------------:|
| **Lodestar** | **200**        |   **133.2 μs** |     **7.99 μs** |  **0.44 μs** |  **1.00** |    **0.00** |   **0.9766** |        **-** |   **19.24 KB** |        **1.00** |
| Accord   | 200        |   892.3 μs |   139.68 μs |  7.66 μs |  6.70 |    0.05 |  88.8672 |   7.8125 | 1466.83 KB |       76.23 |
|          |            |            |             |          |       |         |          |          |            |             |
| **Lodestar** | **2000**       | **1,299.5 μs** |    **61.82 μs** |  **3.39 μs** |  **1.00** |    **0.00** |   **7.8125** |        **-** |  **131.74 KB** |        **1.00** |
| Accord   | 2000       | 7,050.6 μs | 1,583.99 μs | 86.82 μs |  5.43 |    0.06 | 734.3750 | 359.3750 | 12015.2 KB |       91.20 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.OlsBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.64GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method       | SampleSize | Mean        | Error        | StdDev     | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------- |----------- |------------:|-------------:|-----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Ols** | **100**        |    **40.58 μs** |     **3.431 μs** |   **0.188 μs** |  **1.00** |    **0.01** |   **0.1221** |        **-** |        **-** |    **2.71 KB** |        **1.00** |
| Accord_Ols   | 100        |   263.82 μs |    30.462 μs |   1.670 μs |  6.50 |    0.04 |   2.4414 |        - |        - |      43 KB |       15.86 |
| MathNet_Ols  | 100        |    30.16 μs |     7.196 μs |   0.394 μs |  0.74 |    0.01 |   2.1362 |        - |        - |   35.42 KB |       13.07 |
|              |            |             |              |            |       |         |          |          |          |            |             |
| **Lodestar_Ols** | **10000**      |   **465.75 μs** |    **28.064 μs** |   **1.538 μs** |  **1.00** |    **0.00** |   **4.3945** |   **0.4883** |        **-** |   **80.05 KB** |        **1.00** |
| Accord_Ols   | 10000      | 4,722.35 μs | 4,243.477 μs | 232.599 μs | 10.14 |    0.43 | 210.9375 | 187.5000 |        - | 3523.47 KB |       44.01 |
| MathNet_Ols  | 10000      | 1,679.71 μs |   349.759 μs |  19.171 μs |  3.61 |    0.04 | 443.3594 | 443.3594 | 443.3594 | 1765.73 KB |       22.06 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.QuantileBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.61GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                       | Mean           | Error       | StdDev     | Ratio     | RatioSD  | Allocated | Alloc Ratio |
|----------------------------- |---------------:|------------:|-----------:|----------:|---------:|----------:|------------:|
| NormalQuantile               |      0.3467 ns |   0.3440 ns |  0.0189 ns |      1.00 |     0.07 |         - |          NA |
| NormalQuantileFarTail        |      0.3309 ns |   0.0340 ns |  0.0019 ns |      0.96 |     0.05 |         - |          NA |
| StudentQuantile              | 14,392.7240 ns | 783.4298 ns | 42.9424 ns | 41,600.56 | 2,018.91 |         - |          NA |
| StudentQuantileCauchyFarTail |  2,332.6789 ns |  59.8230 ns |  3.2791 ns |  6,742.35 |   326.85 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.RankTestBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.13GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                    | SampleSize | Ties  | Mean        | Error       | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|-------------------------- |----------- |------ |------------:|------------:|----------:|---------:|---------:|---------:|-----------:|
| **KruskalWallisTest**         | **10000**      | **False** |  **1,497.3 μs** |   **143.18 μs** |   **7.85 μs** |        **-** |        **-** |        **-** |       **80 B** |
| WilcoxonPaired            | 10000      | False |    423.0 μs |    13.70 μs |   0.75 μs |   4.3945 |        - |        - |    80056 B |
| KruskalWallisManyGroups   | 10000      | False |    605.1 μs |   125.35 μs |   6.87 μs |  83.0078 |  83.0078 |  83.0078 |   741628 B |
| WilcoxonPooledDifferences | 10000      | False |  1,261.0 μs |    57.81 μs |   3.17 μs |        - |        - |        - |          - |
| MannWhitneyTest           | 10000      | False |    706.1 μs |    41.15 μs |   2.26 μs |        - |        - |        - |          - |
| **KruskalWallisTest**         | **10000**      | **True**  |    **622.2 μs** |    **67.88 μs** |   **3.72 μs** |        **-** |        **-** |        **-** |       **80 B** |
| WilcoxonPaired            | 10000      | True  |    243.2 μs |    45.17 μs |   2.48 μs |   4.3945 |        - |        - |    80056 B |
| KruskalWallisManyGroups   | 10000      | True  |    517.0 μs |    92.45 μs |   5.07 μs |  83.0078 |  83.0078 |  83.0078 |   741628 B |
| WilcoxonPooledDifferences | 10000      | True  |    773.5 μs |    51.46 μs |   2.82 μs |        - |        - |        - |          - |
| MannWhitneyTest           | 10000      | True  |    387.3 μs |    22.93 μs |   1.26 μs |        - |        - |        - |          - |
| **KruskalWallisTest**         | **100000**     | **False** | **14,994.2 μs** | **2,048.42 μs** | **112.28 μs** |        **-** |        **-** |        **-** |       **80 B** |
| WilcoxonPaired            | 100000     | False |  4,527.4 μs |   230.60 μs |  12.64 μs | 101.5625 | 101.5625 | 101.5625 |   800122 B |
| KruskalWallisManyGroups   | 100000     | False |  4,648.5 μs |   439.40 μs |  24.09 μs | 523.4375 | 523.4375 | 523.4375 |  5062521 B |
| WilcoxonPooledDifferences | 100000     | False | 17,022.0 μs |   998.99 μs |  54.76 μs | 468.7500 | 468.7500 | 468.7500 | 19462530 B |
| MannWhitneyTest           | 100000     | False |  7,128.9 μs |   646.42 μs |  35.43 μs |        - |        - |        - |          - |
| **KruskalWallisTest**         | **100000**     | **True**  |  **6,064.5 μs** |   **262.35 μs** |  **14.38 μs** |        **-** |        **-** |        **-** |       **80 B** |
| WilcoxonPaired            | 100000     | True  |  2,823.0 μs | 1,216.23 μs |  66.67 μs | 113.2813 | 113.2813 | 113.2813 |   800129 B |
| KruskalWallisManyGroups   | 100000     | True  |  3,268.1 μs |   848.86 μs |  46.53 μs | 511.7188 | 511.7188 | 511.7188 |  5062519 B |
| WilcoxonPooledDifferences | 100000     | True  | 13,697.0 μs | 1,218.65 μs |  66.80 μs | 531.2500 | 531.2500 | 531.2500 | 19281501 B |
| MannWhitneyTest           | 100000     | True  |  3,754.9 μs |   116.84 μs |   6.40 μs |        - |        - |        - |          - |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.RobustCovarianceBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.99GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | SampleSize | Covariance | Mean        | Error      | StdDev    | Gen0     | Gen1     | Gen2     | Allocated |
|------- |----------- |----------- |------------:|-----------:|----------:|---------:|---------:|---------:|----------:|
| **Fit**    | **100**        | **Nonrobust**  |    **40.53 μs** |   **1.026 μs** |  **0.056 μs** |   **0.1221** |        **-** |        **-** |   **2.66 KB** |
| **Fit**    | **100**        | **Hc0**        |    **10.12 μs** |   **0.494 μs** |  **0.027 μs** |   **0.5035** |        **-** |        **-** |   **8.44 KB** |
| **Fit**    | **100**        | **Hc1**        |    **10.27 μs** |   **0.040 μs** |  **0.002 μs** |   **0.5035** |        **-** |        **-** |   **8.44 KB** |
| **Fit**    | **100**        | **Hc2**        |    **11.77 μs** |   **0.903 μs** |  **0.049 μs** |   **0.5646** |        **-** |        **-** |   **9.24 KB** |
| **Fit**    | **100**        | **Hc3**        |    **11.50 μs** |   **0.398 μs** |  **0.022 μs** |   **0.5646** |        **-** |        **-** |   **9.24 KB** |
| **Fit**    | **10000**      | **Nonrobust**  |   **467.00 μs** |  **79.224 μs** |  **4.343 μs** |   **4.3945** |   **0.9766** |        **-** |  **80.01 KB** |
| **Fit**    | **10000**      | **Hc0**        |   **905.78 μs** | **181.009 μs** |  **9.922 μs** | **124.0234** | **124.0234** | **124.0234** | **472.54 KB** |
| **Fit**    | **10000**      | **Hc1**        |   **982.09 μs** |  **50.269 μs** |  **2.755 μs** | **124.0234** | **124.0234** | **124.0234** | **472.54 KB** |
| **Fit**    | **10000**      | **Hc2**        | **1,057.40 μs** | **175.718 μs** |  **9.632 μs** | **123.0469** | **123.0469** | **123.0469** | **550.69 KB** |
| **Fit**    | **10000**      | **Hc3**        | **1,047.17 μs** | **229.682 μs** | **12.590 μs** | **123.0469** | **123.0469** | **123.0469** | **550.69 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.SerialCorrelationBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                         | SampleSize | Mean       | Error     | StdDev    | Ratio | Gen0   | Allocated | Alloc Ratio |
|------------------------------- |----------- |-----------:|----------:|----------:|------:|-------:|----------:|------------:|
| **LodestarAutocorrelation**        | **200**        |   **4.453 μs** | **0.4215 μs** | **0.0231 μs** |  **1.00** | **0.1526** |    **2624 B** |        **1.00** |
| CortexAutocorrelation          | 200        |  11.530 μs | 0.3414 μs | 0.0187 μs |  2.59 |      - |     192 B |        0.07 |
| LodestarPartialAutocorrelation | 200        |   4.936 μs | 0.8011 μs | 0.0439 μs |  1.11 | 0.1678 |    2816 B |        1.07 |
| CortexPartialAutocorrelation   | 200        |  12.214 μs | 0.3501 μs | 0.0192 μs |  2.74 | 0.0458 |     768 B |        0.29 |
| LodestarLjungBox               | 200        |   5.031 μs | 0.4485 μs | 0.0246 μs |  1.13 | 0.1373 |    2344 B |        0.89 |
| CortexLjungBox                 | 200        |  11.652 μs | 0.3480 μs | 0.0191 μs |  2.62 |      - |     224 B |        0.09 |
|                                |            |            |           |           |       |        |           |             |
| **LodestarAutocorrelation**        | **2000**       |  **49.037 μs** | **2.4867 μs** | **0.1363 μs** |  **1.00** | **0.9766** |   **17024 B** |        **1.00** |
| CortexAutocorrelation          | 2000       | 120.814 μs | 1.1309 μs | 0.0620 μs |  2.46 |      - |     192 B |        0.01 |
| LodestarPartialAutocorrelation | 2000       |  49.495 μs | 1.0505 μs | 0.0576 μs |  1.01 | 0.9766 |   17216 B |        1.01 |
| CortexPartialAutocorrelation   | 2000       | 121.496 μs | 3.2132 μs | 0.1761 μs |  2.48 |      - |     768 B |        0.05 |
| LodestarLjungBox               | 2000       |  49.778 μs | 2.0468 μs | 0.1122 μs |  1.02 | 0.9766 |   16744 B |        0.98 |
| CortexLjungBox                 | 2000       | 120.926 μs | 1.7392 μs | 0.0953 μs |  2.47 |      - |     224 B |        0.01 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.StationarityBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.66GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                        | SampleSize | Mean       | Error       | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------------------------ |----------- |-----------:|------------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **LodestarAugmentedDickeyFuller** | **200**        |   **7.441 μs** |   **0.2359 μs** | **0.0129 μs** |  **1.00** |    **0.00** |   **1.4648** |   **0.0381** |        **-** |   **23.94 KB** |        **1.00** |
| LodestarAdfAutolag            | 200        |  28.405 μs |   5.1163 μs | 0.2804 μs |  3.82 |    0.03 |   4.0588 |   0.5493 |        - |   66.62 KB |        2.78 |
| CortexAugmentedDickeyFuller   | 200        |  25.114 μs |   0.0612 μs | 0.0034 μs |  3.37 |    0.01 |   0.9766 |   0.0305 |        - |   16.18 KB |        0.68 |
| LodestarKpss                  | 200        |   3.919 μs |   0.1396 μs | 0.0077 μs |  0.53 |    0.00 |   0.0992 |        - |        - |    1.69 KB |        0.07 |
| CortexKpss                    | 200        |   3.954 μs |   0.4633 μs | 0.0254 μs |  0.53 |    0.00 |   0.2060 |        - |        - |    3.43 KB |        0.14 |
| LodestarDecompose             | 200        |   1.467 μs |   0.5355 μs | 0.0294 μs |  0.20 |    0.00 |   0.3967 |   0.0038 |        - |     6.5 KB |        0.27 |
| CortexDecompose               | 200        |   2.796 μs |   0.5646 μs | 0.0309 μs |  0.38 |    0.00 |   0.4997 |   0.0076 |        - |    8.16 KB |        0.34 |
|                               |            |            |             |           |       |         |          |          |          |            |             |
| **LodestarAugmentedDickeyFuller** | **2000**       | **113.833 μs** |  **16.3889 μs** | **0.8983 μs** |  **1.00** |    **0.01** |  **30.2734** |  **30.2734** |  **30.2734** |  **234.88 KB** |        **1.00** |
| LodestarAdfAutolag            | 2000       | 961.499 μs | 104.2542 μs | 5.7145 μs |  8.45 |    0.07 | 249.0234 | 249.0234 | 249.0234 | 1001.25 KB |        4.26 |
| CortexAugmentedDickeyFuller   | 2000       | 291.489 μs |  51.5542 μs | 2.8259 μs |  2.56 |    0.03 |  30.2734 |  30.2734 |  30.2734 |  142.75 KB |        0.61 |
| LodestarKpss                  | 2000       |  96.155 μs |   3.1379 μs | 0.1720 μs |  0.84 |    0.01 |   0.8545 |        - |        - |   15.75 KB |        0.07 |
| CortexKpss                    | 2000       |  97.645 μs |  10.8918 μs | 0.5970 μs |  0.86 |    0.01 |   1.8311 |        - |        - |   31.55 KB |        0.13 |
| LodestarDecompose             | 2000       |  13.589 μs |   5.3875 μs | 0.2953 μs |  0.12 |    0.00 |   3.8300 |   0.4120 |        - |   62.75 KB |        0.27 |
| CortexDecompose               | 2000       |  27.183 μs |   4.9101 μs | 0.2691 μs |  0.24 |    0.00 |   4.7913 |   0.4578 |        - |   78.48 KB |        0.33 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.StatsBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method              | SampleSize | Mean            | Error         | StdDev       | Ratio   | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------- |----------- |----------------:|--------------:|-------------:|--------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **LodestarWelchT**      | **100**        |      **6,623.9 ns** |     **130.02 ns** |      **7.13 ns** |    **1.00** |    **0.00** |        **-** |        **-** |        **-** |         **-** |          **NA** |
| AccordWelchT        | 100        |     38,569.3 ns |   6,016.69 ns |    329.80 ns |    5.82 |    0.04 |        - |        - |        - |     392 B |          NA |
| LodestarMannWhitney | 100        |      2,283.9 ns |     458.35 ns |     25.12 ns |    0.34 |    0.00 |        - |        - |        - |         - |          NA |
| AccordMannWhitney   | 100        |     23,482.2 ns |   1,618.57 ns |     88.72 ns |    3.55 |    0.01 |   1.3733 |   0.0305 |        - |   23336 B |          NA |
| LodestarChiSquare   | 100        |        113.8 ns |      10.84 ns |      0.59 ns |    0.02 |    0.00 |   0.0100 |        - |        - |     168 B |          NA |
| AccordChiSquare     | 100        |        211.8 ns |       6.40 ns |      0.35 ns |    0.03 |    0.00 |   0.0100 |        - |        - |     168 B |          NA |
|                     |            |                 |               |              |         |         |          |          |          |           |             |
| **LodestarWelchT**      | **10000**      |     **54,923.0 ns** |  **15,849.77 ns** |    **868.78 ns** |   **1.000** |    **0.02** |        **-** |        **-** |        **-** |         **-** |          **NA** |
| AccordWelchT        | 10000      |    141,695.4 ns |  20,361.34 ns |  1,116.07 ns |   2.580 |    0.04 |        - |        - |        - |     392 B |          NA |
| LodestarMannWhitney | 10000      |    688,555.1 ns |  32,757.43 ns |  1,795.55 ns |  12.539 |    0.17 |        - |        - |        - |         - |          NA |
| AccordMannWhitney   | 10000      | 12,376,343.8 ns | 963,022.95 ns | 52,786.54 ns | 225.377 |    3.17 | 234.3750 | 234.3750 | 234.3750 | 2241127 B |          NA |
| LodestarChiSquare   | 10000      |        113.0 ns |       3.19 ns |      0.17 ns |   0.002 |    0.00 |   0.0100 |        - |        - |     168 B |          NA |
| AccordChiSquare     | 10000      |        210.4 ns |      19.51 ns |      1.07 ns |   0.004 |    0.00 |   0.0100 |        - |        - |     168 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.VarianceAndFitBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                   | GroupSize | Mean           | Error        | StdDev      | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------------------- |---------- |---------------:|-------------:|------------:|------:|--------:|--------:|-------:|----------:|------------:|
| **Lodestar_Levene**          | **100**       |     **2,732.4 ns** |    **771.06 ns** |    **42.26 ns** |  **1.00** |    **0.02** |  **0.3014** |      **-** |    **5072 B** |       **1.000** |
| Accord_Levene            | 100       |     4,072.8 ns |    734.59 ns |    40.27 ns |  1.49 |    0.02 |  0.3204 |      - |    5480 B |       1.080 |
| Lodestar_Bartlett        | 100       |       607.9 ns |     53.38 ns |     2.93 ns |  0.22 |    0.00 |  0.0048 |      - |      80 B |       0.016 |
| Accord_Bartlett          | 100       |     1,181.8 ns |     41.83 ns |     2.29 ns |  0.43 |    0.01 |  0.0095 |      - |     168 B |       0.033 |
| Lodestar_Binomial        | 100       |       812.7 ns |    143.50 ns |     7.87 ns |  0.30 |    0.00 |  0.0029 |      - |      48 B |       0.009 |
| Accord_Binomial          | 100       |     4,527.4 ns |    419.06 ns |    22.97 ns |  1.66 |    0.02 |  0.1297 |      - |    2216 B |       0.437 |
| Lodestar_AndersonDarling | 100       |     8,972.4 ns |    340.68 ns |    18.67 ns |  3.28 |    0.04 |  0.0458 |      - |    1000 B |       0.197 |
| Accord_AndersonDarling   | 100       |     6,271.5 ns |    743.20 ns |    40.74 ns |  2.30 |    0.03 |  0.0610 |      - |    1096 B |       0.216 |
| Lodestar_ClopperPearson  | 100       |     4,342.9 ns |    548.31 ns |    30.05 ns |  1.59 |    0.02 |       - |      - |      48 B |       0.009 |
|                          |           |                |              |             |       |         |         |        |           |             |
| **Lodestar_Levene**          | **10000**     |   **368,313.2 ns** | **53,863.13 ns** | **2,952.42 ns** | **1.000** |    **0.01** | **28.3203** |      **-** |  **480272 B** |       **1.000** |
| Accord_Levene            | 10000     | 1,326,032.6 ns | 29,927.93 ns | 1,640.45 ns | 3.600 |    0.03 | 27.3438 | 5.8594 |  480680 B |       1.001 |
| Lodestar_Bartlett        | 10000     |    56,447.6 ns |  3,455.31 ns |   189.40 ns | 0.153 |    0.00 |       - |      - |      80 B |       0.000 |
| Accord_Bartlett          | 10000     |   112,771.1 ns |  2,851.66 ns |   156.31 ns | 0.306 |    0.00 |       - |      - |     168 B |       0.000 |
| Lodestar_Binomial        | 10000     |     1,047.1 ns |    520.16 ns |    28.51 ns | 0.003 |    0.00 |  0.0019 |      - |      48 B |       0.000 |
| Accord_Binomial          | 10000     |   872,762.3 ns | 38,663.28 ns | 2,119.26 ns | 2.370 |    0.02 | 11.7188 |      - |  200216 B |       0.417 |
| Lodestar_AndersonDarling | 10000     | 1,429,281.5 ns | 20,624.27 ns | 1,130.49 ns | 3.881 |    0.03 |  3.9063 |      - |   80200 B |       0.167 |
| Accord_AndersonDarling   | 10000     |             NA |           NA |          NA |     ? |       ? |      NA |     NA |        NA |           ? |
| Lodestar_ClopperPearson  | 10000     |    10,902.5 ns |    677.06 ns |    37.11 ns | 0.030 |    0.00 |       - |      - |      48 B |       0.000 |

Benchmarks with issues:
  VarianceAndFitBenchmarks.Accord_AndersonDarling: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3) [GroupSize=10000]

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.VectorAutoregressionBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.16GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | SampleSize | Variables | Lags | Mean        | Error      | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|------- |----------- |---------- |----- |------------:|-----------:|----------:|---------:|---------:|---------:|-----------:|
| **Fit**    | **500**        | **2**         | **1**    |    **17.01 μs** |   **1.916 μs** |  **0.105 μs** |   **2.9602** |   **0.3662** |        **-** |    **48.8 KB** |
| **Fit**    | **500**        | **2**         | **4**    |    **39.33 μs** |   **4.985 μs** |  **0.273 μs** |   **5.8594** |   **1.4038** |        **-** |   **96.57 KB** |
| **Fit**    | **500**        | **5**         | **1**    |    **54.96 μs** |   **8.342 μs** |  **0.457 μs** |   **6.7139** |   **1.3428** |        **-** |  **110.33 KB** |
| **Fit**    | **500**        | **5**         | **4**    |   **169.47 μs** |  **17.283 μs** |  **0.947 μs** |  **14.1602** |   **6.8359** |        **-** |  **234.73 KB** |
| **Fit**    | **5000**       | **2**         | **1**    |   **220.98 μs** |  **33.631 μs** |  **1.843 μs** |  **73.9746** |  **73.9746** |  **73.9746** |  **470.74 KB** |
| **Fit**    | **5000**       | **2**         | **4**    |   **586.40 μs** |  **22.479 μs** |  **1.232 μs** | **221.6797** | **221.6797** | **221.6797** |  **940.39 KB** |
| **Fit**    | **5000**       | **5**         | **1**    |   **752.38 μs** |  **72.052 μs** |  **3.949 μs** | **142.5781** | **142.5781** | **142.5781** | **1059.63 KB** |
| **Fit**    | **5000**       | **5**         | **4**    | **2,352.23 μs** | **248.729 μs** | **13.634 μs** | **496.0938** | **496.0938** | **496.0938** |  **2238.8 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.WeightedLeastSquaresBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method       | SampleSize | Mean         | Error         | StdDev     | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated   | Alloc Ratio |
|------------- |----------- |-------------:|--------------:|-----------:|------:|--------:|----------:|----------:|----------:|------------:|------------:|
| **Lodestar_Wls** | **200**        |     **49.83 μs** |      **6.779 μs** |   **0.372 μs** |  **1.00** |    **0.01** |    **0.1831** |         **-** |         **-** |     **3.49 KB** |        **1.00** |
| MathNet_Wls  | 200        |     19.38 μs |      2.280 μs |   0.125 μs |  0.39 |    0.00 |    3.6926 |    0.1831 |         - |    58.32 KB |       16.70 |
|              |            |              |               |            |       |         |           |           |           |             |             |
| **Lodestar_Wls** | **2000**       |    **140.70 μs** |     **14.967 μs** |   **0.820 μs** |  **1.00** |    **0.01** |    **0.9766** |         **-** |         **-** |    **17.55 KB** |        **1.00** |
| MathNet_Wls  | 2000       |    114.57 μs |     33.642 μs |   1.844 μs |  0.81 |    0.01 |   33.2031 |   13.6719 |         - |   508.31 KB |       28.96 |
|              |            |              |               |            |       |         |           |           |           |             |             |
| **Lodestar_Wls** | **20000**      |    **972.81 μs** |     **74.230 μs** |   **4.069 μs** |  **1.00** |    **0.01** |   **46.8750** |   **46.8750** |   **46.8750** |   **158.48 KB** |        **1.00** |
| MathNet_Wls  | 20000      |  1,546.69 μs |    768.993 μs |  42.151 μs |  1.59 |    0.04 | 1023.4375 | 1023.4375 | 1023.4375 |  5028.05 KB |       31.73 |
|              |            |              |               |            |       |         |           |           |           |             |             |
| **Lodestar_Wls** | **200000**     |  **9,459.61 μs** |    **681.304 μs** |  **37.345 μs** |  **1.00** |    **0.00** |   **93.7500** |   **93.7500** |   **93.7500** |  **1564.73 KB** |        **1.00** |
| MathNet_Wls  | 200000     | 18,493.61 μs | 12,627.172 μs | 692.138 μs |  1.96 |    0.06 |  906.2500 |  906.2500 |  906.2500 | 50026.14 KB |       31.97 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Survival.Benchmarks.CoxBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.16GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | SampleSize | Covariates | Mean        | Error     | StdDev   | Gen0     | Gen1     | Gen2     | Allocated  |
|------- |----------- |----------- |------------:|----------:|---------:|---------:|---------:|---------:|-----------:|
| **Fit**    | **1000**       | **2**          |    **434.1 μs** |  **26.65 μs** |  **1.46 μs** |   **8.3008** |   **0.9766** |        **-** |  **140.32 KB** |
| **Fit**    | **1000**       | **8**          |  **1,920.9 μs** | **358.31 μs** | **19.64 μs** |  **11.7188** |        **-** |        **-** |  **201.32 KB** |
| **Fit**    | **10000**      | **2**          |  **5,115.7 μs** | **479.85 μs** | **26.30 μs** | **164.0625** | **164.0625** | **164.0625** | **1248.56 KB** |
| **Fit**    | **10000**      | **8**          | **16,761.6 μs** | **540.17 μs** | **29.61 μs** | **281.2500** | **250.0000** | **250.0000** |  **1736.8 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Survival.Benchmarks.SurvivalBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.62GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method              | SampleSize | DistinctPercent | Mean         | Error        | StdDev     | Ratio | RatioSD | Gen0      | Gen1      | Gen2     | Allocated  | Alloc Ratio |
|-------------------- |----------- |---------------- |-------------:|-------------:|-----------:|------:|--------:|----------:|----------:|---------:|-----------:|------------:|
| **KaplanMeierEstimate** | **1000**       | **4**               |     **16.00 μs** |     **4.769 μs** |   **0.261 μs** |  **1.00** |    **0.02** |    **0.9766** |         **-** |        **-** |   **15.98 KB** |        **1.00** |
| NelsonAalenEstimate | 1000       | 4               |     14.37 μs |     0.549 μs |   0.030 μs |  0.90 |    0.01 |    0.9308 |    0.0153 |        - |   15.27 KB |        0.96 |
| LogRankTest         | 1000       | 4               |     21.55 μs |     2.293 μs |   0.126 μs |  1.35 |    0.02 |    1.6174 |    0.1221 |        - |    26.8 KB |        1.68 |
|                     |            |                 |              |              |            |       |         |           |           |          |            |             |
| **KaplanMeierEstimate** | **1000**       | **100**             |     **56.91 μs** |     **2.280 μs** |   **0.125 μs** |  **1.00** |    **0.00** |    **4.3945** |    **0.4883** |        **-** |      **72 KB** |        **1.00** |
| NelsonAalenEstimate | 1000       | 100             |     22.89 μs |     3.887 μs |   0.213 μs |  0.40 |    0.00 |    3.7842 |    0.3967 |        - |    62.2 KB |        0.86 |
| LogRankTest         | 1000       | 100             |     49.19 μs |     4.507 μs |   0.247 μs |  0.86 |    0.00 |    2.9907 |    0.3662 |        - |   49.54 KB |        0.69 |
|                     |            |                 |              |              |            |       |         |           |           |          |            |             |
| **KaplanMeierEstimate** | **100000**     | **4**               |  **8,497.60 μs** |   **320.135 μs** |  **17.548 μs** |  **1.00** |    **0.00** |  **328.1250** |  **312.5000** | **312.5000** | **1517.81 KB** |        **1.00** |
| NelsonAalenEstimate | 100000     | 4               |  8,314.16 μs |   420.377 μs |  23.042 μs |  0.98 |    0.00 |  328.1250 |  312.5000 | 312.5000 | 1455.23 KB |        0.96 |
| LogRankTest         | 100000     | 4               |  9,823.42 μs |   600.691 μs |  32.926 μs |  1.16 |    0.00 |  484.3750 |  484.3750 | 484.3750 | 2598.62 KB |        1.71 |
|                     |            |                 |              |              |            |       |         |           |           |          |            |             |
| **KaplanMeierEstimate** | **100000**     | **100**             | **15,274.62 μs** | **1,720.203 μs** |  **94.290 μs** |  **1.00** |    **0.01** | **1125.0000** | **1078.1250** | **968.7500** | **6649.68 KB** |        **1.00** |
| NelsonAalenEstimate | 100000     | 100             | 12,452.75 μs | 4,635.261 μs | 254.074 μs |  0.82 |    0.02 |  875.0000 |  859.3750 | 718.7500 |    5660 KB |        0.85 |
| LogRankTest         | 100000     | 100             | 16,172.04 μs | 1,501.315 μs |  82.292 μs |  1.06 |    0.01 |  500.0000 |  500.0000 | 500.0000 | 4916.17 KB |        0.74 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.AgglomerativeIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.18GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                 | Rows | Method   | Mean           | Error         | StdDev       | Ratio  | RatioSD | Gen0       | Gen1       | Gen2      | Allocated    | Alloc Ratio |
|----------------------- |----- |--------- |---------------:|--------------:|-------------:|-------:|--------:|-----------:|-----------:|----------:|-------------:|------------:|
| **Lodestar_Fit**           | **500**  | **average**  |     **1,934.8 μs** |      **35.33 μs** |      **1.94 μs** |   **1.00** |    **0.00** |   **248.0469** |   **248.0469** |  **248.0469** |   **1022.47 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | average  |    99,997.6 μs |  15,804.62 μs |    866.30 μs |  51.68 |    0.39 |  3666.6667 |  1500.0000 |  833.3333 |  59880.38 KB |       58.56 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **500**  | **complete** |     **1,873.7 μs** |     **112.59 μs** |      **6.17 μs** |   **1.00** |    **0.00** |   **248.0469** |   **248.0469** |  **248.0469** |   **1022.32 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | complete |    98,564.5 μs |  16,751.17 μs |    918.19 μs |  52.60 |    0.45 |  5000.0000 |  2000.0000 | 1000.0000 |  83111.39 KB |       81.30 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **500**  | **single**   |       **777.8 μs** |      **33.78 μs** |      **1.85 μs** |   **1.00** |    **0.00** |     **0.9766** |          **-** |         **-** |     **30.34 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | single   |   142,048.3 μs |  18,853.68 μs |  1,033.43 μs | 182.64 |    1.21 |  4750.0000 |  1750.0000 |  750.0000 |  81289.45 KB |    2,678.95 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **500**  | **ward**     |     **2,221.5 μs** |      **63.63 μs** |      **3.49 μs** |   **1.00** |    **0.00** |   **246.0938** |   **246.0938** |  **246.0938** |   **1022.32 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | ward     |    76,110.0 μs |  27,353.64 μs |  1,499.35 μs |  34.26 |    0.59 |  3857.1429 |  1714.2857 |  857.1429 |  64190.79 KB |       62.79 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **average**  |    **15,721.3 μs** |   **2,588.88 μs** |    **141.91 μs** |   **1.00** |    **0.01** |   **500.0000** |   **500.0000** |  **500.0000** |   **8924.96 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | average  | 1,753,712.1 μs |  92,155.53 μs |  5,051.36 μs | 111.56 |    0.92 | 35000.0000 | 10000.0000 | 4000.0000 | 537150.01 KB |       60.19 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **complete** |    **14,659.5 μs** |   **3,700.01 μs** |    **202.81 μs** |   **1.00** |    **0.02** |   **500.0000** |   **500.0000** |  **500.0000** |   **8924.82 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | complete | 1,656,102.5 μs | 169,220.75 μs |  9,275.56 μs | 112.99 |    1.45 | 48000.0000 | 12000.0000 | 4000.0000 | 747350.76 KB |       83.74 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **single**   |     **6,515.3 μs** |     **518.82 μs** |     **28.44 μs** |   **1.00** |    **0.01** |          **-** |          **-** |         **-** |     **89.91 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | single   | 3,002,209.2 μs | 116,692.48 μs |  6,396.31 μs | 460.80 |    1.94 | 47000.0000 | 12000.0000 | 4000.0000 | 732671.84 KB |    8,148.58 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **ward**     |    **18,114.5 μs** |   **1,637.62 μs** |     **89.76 μs** |   **1.00** |    **0.01** |   **500.0000** |   **500.0000** |  **500.0000** |   **8924.82 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | ward     | 1,755,750.1 μs | 663,641.53 μs | 36,376.43 μs |  96.93 |    1.79 | 38000.0000 | 11000.0000 | 4000.0000 | 573621.13 KB |       64.27 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ClusteringAgreementBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.61GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                         | Clusters | Mean       | Error      | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|------------------------------- |--------- |-----------:|-----------:|----------:|---------:|---------:|---------:|-----------:|
| **AdjustedRandScore**              | **10**       |   **2.083 ms** |  **0.1457 ms** | **0.0080 ms** |        **-** |        **-** |        **-** |   **12.06 KB** |
| MutualInformationScore         | 10       |   2.142 ms |  0.3084 ms | 0.0169 ms |        - |        - |        - |   12.06 KB |
| AdjustedMutualInformationScore | 10       |  20.653 ms |  2.1121 ms | 0.1158 ms | 218.7500 | 218.7500 | 218.7500 | 1030.99 KB |
| **AdjustedRandScore**              | **100**      |   **3.052 ms** |  **1.7886 ms** | **0.0980 ms** | **187.5000** | **187.5000** | **187.5000** |  **937.53 KB** |
| MutualInformationScore         | 100      |   3.152 ms |  0.4335 ms | 0.0238 ms | 210.9375 | 199.2188 | 199.2188 |  937.54 KB |
| AdjustedMutualInformationScore | 100      | 178.854 ms | 11.3704 ms | 0.6232 ms | 333.3333 | 333.3333 | 333.3333 |  1744.7 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DamerauLevenshteinBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method              | Length | Mean            | Error           | StdDev       | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------- |------- |----------------:|----------------:|-------------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar**            | **12**     |        **873.5 ns** |        **15.74 ns** |      **0.86 ns** |  **1.00** |    **0.00** |   **0.0496** |        **-** |        **-** |     **840 B** |        **1.00** |
| F23StringSimilarity | 12     |      1,821.8 ns |       966.93 ns |     53.00 ns |  2.09 |    0.05 |   0.0896 |        - |        - |    1520 B |        1.81 |
|                     |        |                 |                 |              |       |         |          |          |          |           |             |
| **Lodestar**            | **120**    |     **69,567.5 ns** |    **10,392.17 ns** |    **569.63 ns** |  **1.00** |    **0.01** |   **0.1221** |        **-** |        **-** |    **2128 B** |        **1.00** |
| F23StringSimilarity | 120    |    150,033.6 ns |    10,295.73 ns |    564.34 ns |  2.16 |    0.02 |   3.4180 |        - |        - |   61064 B |       28.70 |
|                     |        |                 |                 |              |       |         |          |          |          |           |             |
| **Lodestar**            | **1000**   |  **4,278,531.6 ns** | **1,077,993.01 ns** | **59,088.43 ns** |  **1.00** |    **0.02** |        **-** |        **-** |        **-** |    **5648 B** |        **1.00** |
| F23StringSimilarity | 1000   | 11,594,896.6 ns |   807,899.59 ns | 44,283.70 ns |  2.71 |    0.03 | 984.3750 | 984.3750 | 984.3750 | 4018206 B |      711.44 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DbscanDimensionBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.99GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method       | Shape     | Mean        | Error     | StdDev    | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated | Alloc Ratio |
|------------- |---------- |------------:|----------:|----------:|------:|--------:|-----------:|----------:|----------:|----------:|------------:|
| **Lodestar_Fit** | **10000x8x8** |   **158.61 ms** |  **41.37 ms** |  **2.267 ms** |  **1.00** |    **0.02** |  **1750.0000** | **1750.0000** | **1750.0000** |  **29.42 MB** |        **1.00** |
| NumFlat_Fit  | 10000x8x8 | 2,320.41 ms | 258.74 ms | 14.182 ms | 14.63 |    0.20 | 14000.0000 | 8000.0000 | 7000.0000 | 156.31 MB |        5.31 |
|              |           |             |           |           |       |         |            |           |           |           |             |
| **Lodestar_Fit** | **5000x16x8** |    **57.20 ms** |  **27.75 ms** |  **1.521 ms** |  **1.00** |    **0.03** |  **1444.4444** | **1444.4444** | **1444.4444** |  **13.96 MB** |        **1.00** |
| NumFlat_Fit  | 5000x16x8 |   837.95 ms |  38.96 ms |  2.135 ms | 14.66 |    0.33 |  5000.0000 | 3000.0000 | 3000.0000 |  59.77 MB |        4.28 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DbscanIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.19GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                   | Shape      | Mean        | Error      | StdDev   | Ratio | RatioSD | Gen0       | Gen1       | Gen2       | Allocated | Alloc Ratio |
|------------------------- |----------- |------------:|-----------:|---------:|------:|--------:|-----------:|-----------:|-----------:|----------:|------------:|
| **Lodestar_Fit**             | **20000x2x10** |   **178.52 ms** |  **11.775 ms** | **0.645 ms** |  **1.00** |    **0.00** |  **1333.3333** |  **1333.3333** |  **1333.3333** | **112.66 MB** |        **1.00** |
| NumFlat_Fit              | 20000x2x10 | 7,100.87 ms |  85.875 ms | 4.707 ms | 39.78 |    0.13 | 38000.0000 | 13000.0000 | 11000.0000 | 531.88 MB |        4.72 |
| Dbscan_CalculateClusters | 20000x2x10 | 3,990.19 ms | 180.931 ms | 9.917 ms | 22.35 |    0.08 | 22000.0000 | 12000.0000 | 10000.0000 | 372.12 MB |        3.30 |
|                          |            |             |            |          |       |         |            |            |            |           |             |
| **Lodestar_Fit**             | **5000x2x5**   |    **20.86 ms** |   **1.000 ms** | **0.055 ms** |  **1.00** |    **0.00** |  **1312.5000** |  **1312.5000** |  **1312.5000** |  **14.16 MB** |        **1.00** |
| NumFlat_Fit              | 5000x2x5   |   476.70 ms | 108.899 ms | 5.969 ms | 22.86 |    0.25 |  4000.0000 |  3000.0000 |  2000.0000 |  66.59 MB |        4.70 |
| Dbscan_CalculateClusters | 5000x2x5   |   265.41 ms |  57.005 ms | 3.125 ms | 12.73 |    0.13 |  3500.0000 |  3500.0000 |  3500.0000 |   40.4 MB |        2.85 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DecompositionBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                                    | Mean      | Error     | StdDev    | Ratio | RatioSD |
|------------------------------------------ |----------:|----------:|----------:|------:|--------:|
| TruncatedSvd_Rank20                       | 12.824 ms | 2.9799 ms | 0.1633 ms |  1.00 |    0.02 |
| Nmf_Rank20                                | 94.775 ms | 7.7854 ms | 0.4267 ms |  7.39 |    0.09 |
| Nmf_Transform                             |  2.982 ms | 0.2918 ms | 0.0160 ms |  0.23 |    0.00 |
| MlNet_ProjectToPrincipalComponents_Rank20 | 24.198 ms | 1.0519 ms | 0.0577 ms |  1.89 |    0.02 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.EmbeddingSearchBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.16GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | Count  | Mean       | Error      | StdDev    | Allocated |
|------------ |------- |-----------:|-----------:|----------:|----------:|
| **SearchTop10** | **10000**  |   **540.6 μs** |   **102.4 μs** |   **5.61 μs** |   **1.63 KB** |
| **SearchTop10** | **100000** | **8,675.5 μs** | **2,290.3 μs** | **125.54 μs** |   **1.63 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.EncoderIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.69GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  Job-RFKBKU : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

LaunchCount=1
```

<!-- markdownlint-disable MD060 -->

| Method                          | Job        | InvocationCount | IterationCount | RunStrategy | UnrollFactor | WarmupCount | RowCount | Mean         | Error        | StdDev       | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|-------------------------------- |----------- |---------------- |--------------- |------------ |------------- |------------ |--------- |-------------:|-------------:|-------------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_OneHot**                 | **Job-RFKBKU** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **1000**     |    **321.13 μs** |    **40.026 μs** |    **44.489 μs** |  **1.02** |    **0.20** |        **-** |        **-** |        **-** |  **166.08 KB** |        **1.00** |
| Lodestar_Ordinal                | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |    267.71 μs |    17.246 μs |    19.169 μs |  0.85 |    0.13 |        - |        - |        - |   17.12 KB |        0.10 |
| Lodestar_Impute                 | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |     82.18 μs |     6.250 μs |     6.419 μs |  0.26 |    0.04 |        - |        - |        - |   31.46 KB |        0.19 |
| MlNet_OneHotEncoding_Fit        | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |    594.02 μs |    57.364 μs |    66.061 μs |  1.88 |    0.33 |        - |        - |        - |   33.47 KB |        0.20 |
| MlNet_OneHotEncoding_Read       | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,595.66 μs |   127.875 μs |   142.133 μs |  5.06 |    0.83 |        - |        - |        - |   313.2 KB |        1.89 |
| MlNet_ReplaceMissingValues_Read | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,251.91 μs |    31.619 μs |    33.833 μs |  3.97 |    0.56 |        - |        - |        - |  335.43 KB |        2.02 |
|                                 |            |                 |                |             |              |             |          |              |              |              |       |         |          |          |          |            |             |
| Lodestar_OneHot                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    177.20 μs |    20.603 μs |     1.129 μs |  1.00 |    0.01 |  49.8047 |  49.8047 |  49.8047 |  165.84 KB |        1.00 |
| Lodestar_Ordinal                | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     70.48 μs |     7.857 μs |     0.431 μs |  0.40 |    0.00 |   0.9766 |        - |        - |   16.91 KB |        0.10 |
| Lodestar_Impute                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     17.02 μs |     3.847 μs |     0.211 μs |  0.10 |    0.00 |   1.8921 |        - |        - |   31.42 KB |        0.19 |
| MlNet_OneHotEncoding_Fit        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    935.15 μs | 2,357.347 μs |   129.214 μs |  5.28 |    0.63 |  59.5703 |   7.8125 |        - |  986.36 KB |        5.95 |
| MlNet_OneHotEncoding_Read       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    929.04 μs |   875.025 μs |    47.963 μs |  5.24 |    0.24 |  48.8281 |   7.8125 |        - |  795.69 KB |        4.80 |
| MlNet_ReplaceMissingValues_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    248.72 μs |    79.114 μs |     4.337 μs |  1.40 |    0.02 |  19.5313 |  19.0430 |        - |  303.38 KB |        1.83 |
|                                 |            |                 |                |             |              |             |          |              |              |              |       |         |          |          |          |            |             |
| **Lodestar_OneHot**                 | **Job-RFKBKU** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **20000**    |  **5,327.06 μs** |   **700.914 μs** |   **749.970 μs** |  **1.02** |    **0.20** |        **-** |        **-** |        **-** | **3283.27 KB** |        **1.00** |
| Lodestar_Ordinal                | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  4,611.82 μs |   435.207 μs |   427.432 μs |  0.88 |    0.14 |        - |        - |        - |  313.99 KB |        0.10 |
| Lodestar_Impute                 | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |    658.69 μs |     9.174 μs |    10.197 μs |  0.13 |    0.02 |        - |        - |        - |  625.21 KB |        0.19 |
| MlNet_OneHotEncoding_Fit        | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  4,408.62 μs |    32.925 μs |    32.337 μs |  0.84 |    0.11 |        - |        - |        - |   33.47 KB |        0.01 |
| MlNet_OneHotEncoding_Read       | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    | 15,368.61 μs | 2,956.724 μs | 3,286.391 μs |  2.94 |    0.73 |        - |        - |        - |  468.75 KB |        0.14 |
| MlNet_ReplaceMissingValues_Read | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    | 10,845.71 μs | 3,053.660 μs | 3,394.135 μs |  2.07 |    0.70 |        - |        - |        - |   454.4 KB |        0.14 |
|                                 |            |                 |                |             |              |             |          |              |              |              |       |         |          |          |          |            |             |
| Lodestar_OneHot                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  3,621.84 μs |   825.359 μs |    45.241 μs |  1.00 |    0.02 | 992.1875 | 992.1875 | 992.1875 | 3291.32 KB |        1.00 |
| Lodestar_Ordinal                | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  3,151.85 μs |   345.752 μs |    18.952 μs |  0.87 |    0.01 |  89.8438 |  89.8438 |  89.8438 |  314.39 KB |        0.10 |
| Lodestar_Impute                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    423.99 μs |    20.944 μs |     1.148 μs |  0.12 |    0.00 | 126.4648 | 126.4648 | 126.4648 |   626.1 KB |        0.19 |
| MlNet_OneHotEncoding_Fit        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,545.29 μs | 1,050.140 μs |    57.562 μs |  0.43 |    0.01 |  29.2969 |   5.8594 |        - |  510.02 KB |        0.15 |
| MlNet_OneHotEncoding_Read       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  4,254.35 μs |   579.686 μs |    31.775 μs |  1.17 |    0.01 |  31.2500 |  15.6250 |        - |  567.94 KB |        0.17 |
| MlNet_ReplaceMissingValues_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  2,540.31 μs | 1,312.092 μs |    71.920 μs |  0.70 |    0.02 |  27.3438 |  11.7188 |        - |  473.03 KB |        0.14 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method         | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------- |------------:|-----------:|----------:|------:|--------:|-------:|----------:|------------:|
| Ratio          |    97.89 ns |  11.886 ns |  0.652 ns |  1.00 |    0.01 |      - |         - |          NA |
| PartialRatio   |   731.58 ns |   4.577 ns |  0.251 ns |  7.47 |    0.04 |      - |         - |          NA |
| TokenSortRatio |   839.94 ns |  79.484 ns |  4.357 ns |  8.58 |    0.06 | 0.0668 |    1120 B |          NA |
| TokenSetRatio  |   990.52 ns | 143.674 ns |  7.875 ns | 10.12 |    0.09 | 0.0534 |     896 B |          NA |
| WRatio         | 1,197.41 ns | 184.464 ns | 10.111 ns | 12.23 |    0.11 | 0.0668 |    1120 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzCodePointBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.22GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                    | Mean               | Error              | StdDev            | Ratio  | RatioSD | Gen0    | Gen1    | Allocated | Alloc Ratio |
|-------------------------- |-------------------:|-------------------:|------------------:|-------:|--------:|--------:|--------:|----------:|------------:|
| Ratio_RepeatedEmoji       |  1,955,172.1641 ns |     62,221.4556 ns |     3,410.5680 ns |  1.000 |    0.00 |  7.8125 |       - |  160504 B |        1.00 |
| TokenSortRatio_EmojiWords |    649,799.4691 ns |     85,697.6897 ns |     4,697.3796 ns |  0.332 |    0.00 | 35.1563 | 12.6953 |  602664 B |        3.75 |
| WRatio_ProseAndOneEmoji   |  1,089,822.0247 ns |    391,170.2019 ns |    21,441.3588 ns |  0.557 |    0.01 | 42.9688 | 15.6250 |  720568 B |        4.49 |
| Ratio_DistinctAstral      | 73,747,922.4167 ns | 37,475,178.5229 ns | 2,054,140.9975 ns | 37.719 |    0.91 |       - |       - |  510664 B |        3.18 |
| WRatio_EmptyOperand       |          0.0428 ns |          0.1275 ns |         0.0070 ns |  0.000 |    0.00 |       - |       - |         - |        0.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.81GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Operation     | Mean        | Error      | StdDev    | Ratio | Gen0   | Allocated | Alloc Ratio |
|----------- |-------------- |------------:|-----------:|----------:|------:|-------:|----------:|------------:|
| **Lodestar**   | **Ratio**         |    **99.63 ns** |  **18.524 ns** |  **1.015 ns** |  **1.00** |      **-** |         **-** |          **NA** |
| FuzzySharp | Ratio         |    96.55 ns |   9.814 ns |  0.538 ns |  0.97 |      - |         - |          NA |
|            |               |             |            |           |       |        |           |             |
| **Lodestar**   | **PartialRatio**  |   **725.42 ns** |  **34.788 ns** |  **1.907 ns** |  **1.00** |      **-** |         **-** |          **NA** |
| FuzzySharp | PartialRatio  |   574.40 ns |  10.145 ns |  0.556 ns |  0.79 |      - |         - |          NA |
|            |               |             |            |           |       |        |           |             |
| **Lodestar**   | **TokenSetRatio** |   **987.51 ns** |  **87.595 ns** |  **4.801 ns** |  **1.00** | **0.0534** |     **896 B** |        **1.00** |
| FuzzySharp | TokenSetRatio |   428.28 ns |  40.172 ns |  2.202 ns |  0.43 |      - |         - |        0.00 |
|            |               |             |            |           |       |        |           |             |
| **Lodestar**   | **WRatio**        | **1,192.42 ns** | **160.042 ns** |  **8.772 ns** |  **1.00** | **0.0668** |    **1120 B** |        **1.00** |
| FuzzySharp | WRatio        | 1,004.23 ns | 198.218 ns | 10.865 ns |  0.84 |      - |         - |        0.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.KMeansFitIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.09GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method           | Shape       | Mean         | Error         | StdDev      | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|----------------- |------------ |-------------:|--------------:|------------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Fit**     | **10000x16x16** |   **5,445.6 μs** |     **845.65 μs** |    **46.35 μs** |  **1.00** |    **0.01** | **250.0000** | **242.1875** | **242.1875** | **1495.83 KB** |       **1.000** |
| NumFlat_Fit      | 10000x16x16 |  38,701.8 μs |   5,934.99 μs |   325.32 μs |  7.11 |    0.07 |        - |        - |        - |   10.29 KB |       0.007 |
| MetaNumerics_Fit | 10000x16x16 |  83,424.9 μs |   2,401.54 μs |   131.64 μs | 15.32 |    0.11 |        - |        - |        - |   41.72 KB |       0.028 |
|                  |             |              |               |             |       |         |          |          |          |            |             |
| **Lodestar_Fit**     | **10000x2x8**   |     **791.3 μs** |      **54.74 μs** |     **3.00 μs** |  **1.00** |    **0.00** |  **49.8047** |  **49.8047** |  **49.8047** |  **391.92 KB** |       **1.000** |
| NumFlat_Fit      | 10000x2x8   |   4,749.0 μs |     164.41 μs |     9.01 μs |  6.00 |    0.02 |        - |        - |        - |    2.99 KB |       0.008 |
| MetaNumerics_Fit | 10000x2x8   |   3,075.7 μs |   1,010.01 μs |    55.36 μs |  3.89 |    0.06 |        - |        - |        - |   39.56 KB |       0.101 |
|                  |             |              |               |             |       |         |          |          |          |            |             |
| **Lodestar_Fit**     | **50000x8x32**  |  **26,600.0 μs** |   **3,238.46 μs** |   **177.51 μs** |  **1.00** |    **0.01** | **343.7500** | **343.7500** | **343.7500** | **4308.86 KB** |       **1.000** |
| NumFlat_Fit      | 50000x8x32  | 444,194.7 μs |  20,100.77 μs | 1,101.79 μs | 16.70 |    0.10 |        - |        - |        - |   14.91 KB |       0.003 |
| MetaNumerics_Fit | 50000x8x32  | 743,866.1 μs | 108,400.04 μs | 5,941.77 μs | 27.97 |    0.25 |        - |        - |        - |  198.53 KB |       0.046 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.KMeansLloydIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.64GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method         | Shape       | Mean       | Error      | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|--------------- |------------ |-----------:|-----------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Lloyd** | **10000x16x16** |   **4.876 ms** |  **0.6489 ms** | **0.0356 ms** |  **1.00** |    **0.01** | **250.0000** | **242.1875** | **242.1875** | **1426.25 KB** |       **1.000** |
| NumFlat_Lloyd  | 10000x16x16 |  16.595 ms |  1.2410 ms | 0.0680 ms |  3.40 |    0.02 |        - |        - |        - |   13.56 KB |       0.010 |
|                |             |            |            |           |       |         |          |          |          |            |             |
| **Lodestar_Lloyd** | **10000x2x8**   |  **26.421 ms** |  **0.9729 ms** | **0.0533 ms** |  **1.00** |    **0.00** |  **31.2500** |  **31.2500** |  **31.2500** |  **360.36 KB** |        **1.00** |
| NumFlat_Lloyd  | 10000x2x8   | 113.107 ms |  6.8686 ms | 0.3765 ms |  4.28 |    0.01 |        - |        - |        - |   96.27 KB |        0.27 |
|                |             |            |            |           |       |         |          |          |          |            |             |
| **Lodestar_Lloyd** | **50000x8x32**  |  **46.420 ms** |  **4.4826 ms** | **0.2457 ms** |  **1.00** |    **0.01** | **181.8182** | **181.8182** | **181.8182** | **3946.56 KB** |       **1.000** |
| NumFlat_Lloyd  | 50000x8x32  | 211.749 ms | 54.8562 ms | 3.0069 ms |  4.56 |    0.06 |        - |        - |        - |   36.13 KB |       0.009 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ManyLabelsMetricsBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.74GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method            | Labels | Mean     | Error     | StdDev  | Gen0    | Gen1    | Allocated |
|------------------ |------- |---------:|----------:|--------:|--------:|--------:|----------:|
| **F1Macro**           | **1000**   | **631.1 μs** |  **43.48 μs** | **2.38 μs** |  **3.9063** |       **-** |  **67.71 KB** |
| PrecisionWeighted | 1000   | 609.6 μs |  96.18 μs | 5.27 μs |  3.9063 |       - |  67.71 KB |
| ReportRows        | 1000   | 603.5 μs |  78.68 μs | 4.31 μs |  8.7891 |  1.9531 | 153.98 KB |
| **F1Macro**           | **5000**   | **769.3 μs** |  **47.15 μs** | **2.58 μs** | **20.5078** |  **5.8594** | **337.24 KB** |
| PrecisionWeighted | 5000   | 772.5 μs |  48.43 μs | 2.65 μs | 20.5078 |  5.8594 | 337.24 KB |
| ReportRows        | 5000   | 919.8 μs | 126.73 μs | 6.95 μs | 46.8750 | 18.5547 | 767.27 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MetricsBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.22GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method         | Samples | Classes | Mean           | Error         | StdDev       | Gen0   | Allocated |
|--------------- |-------- |-------- |---------------:|--------------:|-------------:|-------:|----------:|
| **Matrix**         | **1000**    | **2**       |     **4,323.1 ns** |     **281.75 ns** |     **15.44 ns** | **0.0229** |     **400 B** |
| MatrixWeighted | 1000    | 2       |     7,212.6 ns |     864.89 ns |     47.41 ns | 0.0229 |     400 B |
| AccuracyScore  | 1000    | 2       |       123.4 ns |       3.12 ns |      0.17 ns |      - |         - |
| F1Macro        | 1000    | 2       |     4,476.9 ns |     311.34 ns |     17.07 ns | 0.0381 |     656 B |
| Report         | 1000    | 2       |     7,343.3 ns |     110.47 ns |      6.06 ns | 0.3128 |    5336 B |
| **Matrix**         | **1000**    | **10**      |     **5,010.6 ns** |   **1,005.03 ns** |     **55.09 ns** | **0.0763** |    **1336 B** |
| MatrixWeighted | 1000    | 10      |     7,587.1 ns |     375.89 ns |     20.60 ns | 0.0763 |    1336 B |
| AccuracyScore  | 1000    | 10      |       124.5 ns |      28.41 ns |      1.56 ns |      - |         - |
| F1Macro        | 1000    | 10      |     5,621.9 ns |     652.19 ns |     35.75 ns | 0.1068 |    1880 B |
| Report         | 1000    | 10      |    11,677.2 ns |     855.86 ns |     46.91 ns | 0.7324 |   12360 B |
| **Matrix**         | **100000**  | **2**       |   **463,642.0 ns** |  **23,502.92 ns** |  **1,288.27 ns** |      **-** |     **400 B** |
| MatrixWeighted | 100000  | 2       |   811,704.6 ns |  41,297.61 ns |  2,263.66 ns |      - |     400 B |
| AccuracyScore  | 100000  | 2       |    12,349.2 ns |   2,331.20 ns |    127.78 ns |      - |         - |
| F1Macro        | 100000  | 2       |   478,147.0 ns |  23,092.54 ns |  1,265.78 ns |      - |     656 B |
| Report         | 100000  | 2       |   480,737.8 ns |  38,066.17 ns |  2,086.54 ns |      - |    5360 B |
| **Matrix**         | **100000**  | **10**      |   **494,254.6 ns** |  **17,138.49 ns** |    **939.42 ns** |      **-** |    **1336 B** |
| MatrixWeighted | 100000  | 10      |   921,697.6 ns |  82,950.29 ns |  4,546.79 ns |      - |    1336 B |
| AccuracyScore  | 100000  | 10      |    12,214.4 ns |      43.50 ns |      2.38 ns |      - |         - |
| F1Macro        | 100000  | 10      |   506,515.8 ns |  62,393.04 ns |  3,419.97 ns |      - |    1880 B |
| Report         | 100000  | 10      |   518,790.0 ns |  55,362.22 ns |  3,034.59 ns |      - |   12704 B |
| **Matrix**         | **1000000** | **2**       | **4,609,976.9 ns** | **149,295.86 ns** |  **8,183.41 ns** |      **-** |     **400 B** |
| MatrixWeighted | 1000000 | 2       | 8,340,448.8 ns | 409,485.38 ns | 22,445.28 ns |      - |     400 B |
| AccuracyScore  | 1000000 | 2       |   130,544.4 ns | 122,305.13 ns |  6,703.96 ns |      - |         - |
| F1Macro        | 1000000 | 2       | 4,613,364.4 ns | 256,778.23 ns | 14,074.88 ns |      - |     656 B |
| Report         | 1000000 | 2       | 4,625,052.2 ns | 370,216.87 ns | 20,292.84 ns |      - |    5376 B |
| **Matrix**         | **1000000** | **10**      | **5,023,386.0 ns** | **696,965.03 ns** | **38,203.01 ns** |      **-** |    **1336 B** |
| MatrixWeighted | 1000000 | 10      | 9,489,219.8 ns | 606,056.72 ns | 33,220.01 ns |      - |    1336 B |
| AccuracyScore  | 1000000 | 10      |   125,080.6 ns | 143,831.32 ns |  7,883.88 ns |      - |         - |
| F1Macro        | 1000000 | 10      | 4,932,075.8 ns | 285,892.31 ns | 15,670.72 ns |      - |    1880 B |
| Report         | 1000000 | 10      | 4,946,653.1 ns | 144,739.11 ns |  7,933.64 ns |      - |   12744 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MetricsIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.21GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method   | Samples | Request       | Mean          | Error         | StdDev       | Ratio    | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|--------- |-------- |-------------- |--------------:|--------------:|-------------:|---------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar** | **100000**  | **Bundle**        |   **9,986.26 μs** |  **2,319.613 μs** |   **127.146 μs** |     **1.00** |    **0.02** |        **-** |        **-** |        **-** |     **1264 B** |        **1.00** |
| MlNet    | 100000  | Bundle        |  34,287.91 μs |  2,192.020 μs |   120.152 μs |     3.43 |    0.04 | 666.6667 | 666.6667 | 666.6667 |  5089576 B |    4,026.56 |
|          |         |               |               |               |              |          |         |          |          |          |            |             |
| **Lodestar** | **100000**  | **AccuracyAlone** |      **12.32 μs** |      **1.846 μs** |     **0.101 μs** |     **1.00** |    **0.01** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| MlNet    | 100000  | AccuracyAlone |  34,892.05 μs |  3,986.975 μs |   218.540 μs | 2,833.11 |   25.31 | 600.0000 | 600.0000 | 600.0000 |  5089528 B |          NA |
|          |         |               |               |               |              |          |         |          |          |          |            |             |
| **Lodestar** | **1000000** | **Bundle**        | **141,541.26 μs** | **44,635.576 μs** | **2,446.627 μs** |     **1.00** |    **0.02** |        **-** |        **-** |        **-** |     **1264 B** |        **1.00** |
| MlNet    | 1000000 | Bundle        | 227,233.35 μs | 31,142.054 μs | 1,707.001 μs |     1.61 |    0.03 |        - |        - |        - | 23227747 B |   18,376.38 |
|          |         |               |               |               |              |          |         |          |          |          |            |             |
| **Lodestar** | **1000000** | **AccuracyAlone** |     **136.22 μs** |     **15.672 μs** |     **0.859 μs** |     **1.00** |    **0.01** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| MlNet    | 1000000 | AccuracyAlone | 225,497.08 μs | 10,075.298 μs |   552.261 μs | 1,655.48 |    9.67 |        - |        - |        - | 23231032 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PartialRatioLongNeedleBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.67GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | NeedleLength | Mean         | Error     | StdDev    | Allocated |
|------------ |------------- |-------------:|----------:|----------:|----------:|
| **Embedded**    | **65**           |    **10.855 μs** | **1.1634 μs** | **0.0638 μs** |         **-** |
| EqualLength | 65           |     2.927 μs | 0.4944 μs | 0.0271 μs |         - |
| **Embedded**    | **128**          |    **38.698 μs** | **0.3171 μs** | **0.0174 μs** |         **-** |
| EqualLength | 128          |     5.330 μs | 0.6959 μs | 0.0381 μs |         - |
| **Embedded**    | **512**          | **1,353.010 μs** | **9.5274 μs** | **0.5222 μs** |         **-** |
| EqualLength | 512          |    44.636 μs | 6.0539 μs | 0.3318 μs |         - |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PrincipalComponentVarianceBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                     | Shape   | Mean         | Error        | StdDev    | Ratio | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|--------------------------- |-------- |-------------:|-------------:|----------:|------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar_ExplainedVariance** | **100x200** |  **9,114.51 μs** |   **286.685 μs** | **15.714 μs** |  **1.00** |  **46.8750** |  **46.8750** |  **46.8750** | **318.33 KB** |        **1.00** |
| NumFlat_Pca                | 100x200 | 15,519.80 μs | 1,273.263 μs | 69.792 μs |  1.70 | 187.5000 | 187.5000 | 187.5000 | 628.47 KB |        1.97 |
|                            |         |              |              |           |       |          |          |          |           |             |
| **Lodestar_ExplainedVariance** | **2000x10** |    **133.92 μs** |    **23.847 μs** |  **1.307 μs** |  **1.00** |        **-** |        **-** |        **-** |   **2.45 KB** |        **1.00** |
| NumFlat_Pca                | 2000x10 |    199.75 μs |    19.576 μs |  1.073 μs |  1.49 |        - |        - |        - |   1.94 KB |        0.79 |
|                            |         |              |              |           |       |          |          |          |           |             |
| **Lodestar_ExplainedVariance** | **2000x50** |  **2,909.38 μs** |   **261.838 μs** | **14.352 μs** |  **1.00** |        **-** |        **-** |        **-** |  **42.14 KB** |        **1.00** |
| NumFlat_Pca                | 2000x50 |  2,695.44 μs |   144.699 μs |  7.931 μs |  0.93 |        - |        - |        - |  40.06 KB |        0.95 |
|                            |         |              |              |           |       |          |          |          |           |             |
| **Lodestar_ExplainedVariance** | **200x10**  |     **22.71 μs** |     **2.175 μs** |  **0.119 μs** |  **1.00** |   **0.1221** |        **-** |        **-** |   **2.45 KB** |        **1.00** |
| NumFlat_Pca                | 200x10  |     25.66 μs |     2.197 μs |  0.120 μs |  1.13 |   0.0916 |        - |        - |   1.94 KB |        0.79 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ProcessExtractBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Limit | Mean     | Error     | StdDev    | Ratio | Allocated | Alloc Ratio |
|----------- |------ |---------:|----------:|----------:|------:|----------:|------------:|
| **Extract**    | **1**     | **6.901 ms** | **0.3377 ms** | **0.0185 ms** |  **1.00** |     **112 B** |        **1.00** |
| ExtractOne | 1     | 6.711 ms | 0.7315 ms | 0.0401 ms |  0.97 |         - |        0.00 |
|            |       |          |           |           |       |           |             |
| **Extract**    | **5**     | **6.832 ms** | **0.0963 ms** | **0.0053 ms** |  **1.00** |     **208 B** |        **1.00** |
| ExtractOne | 5     | 6.685 ms | 0.0961 ms | 0.0053 ms |  0.98 |         - |        0.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.QgramBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method            | Q | Element   | Mean     | Error     | StdDev    | Gen0   | Allocated |
|------------------ |-- |---------- |---------:|----------:|----------:|-------:|----------:|
| **JaccardSimilarity** | **1** | **Utf16Unit** | **4.752 μs** | **0.3525 μs** | **0.0193 μs** | **0.0076** |     **192 B** |
| **JaccardSimilarity** | **1** | **CodePoint** | **3.931 μs** | **0.5200 μs** | **0.0285 μs** | **0.0076** |     **192 B** |
| **JaccardSimilarity** | **3** | **Utf16Unit** | **5.888 μs** | **0.3251 μs** | **0.0178 μs** | **0.0076** |     **192 B** |
| **JaccardSimilarity** | **3** | **CodePoint** | **4.930 μs** | **1.3133 μs** | **0.0720 μs** | **0.0076** |     **192 B** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RegressionMetricsBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method   | Samples | Mean        | Error        | StdDev    | Gen0     | Gen1     | Gen2     | Allocated |
|--------- |-------- |------------:|-------------:|----------:|---------:|---------:|---------:|----------:|
| **Mse**      | **100000**  |    **46.15 μs** |     **3.368 μs** |  **0.185 μs** |        **-** |        **-** |        **-** |         **-** |
| Mae      | 100000  |    42.50 μs |     2.558 μs |  0.140 μs |        - |        - |        - |         - |
| R2Score  | 100000  |   110.56 μs |     7.006 μs |  0.384 μs |        - |        - |        - |      64 B |
| MedianAe | 100000  |   537.68 μs |    75.867 μs |  4.159 μs | 199.2188 | 199.2188 | 199.2188 |  800118 B |
| **Mse**      | **1000000** |   **460.62 μs** |    **61.239 μs** |  **3.357 μs** |        **-** |        **-** |        **-** |         **-** |
| Mae      | 1000000 |   430.30 μs |    39.860 μs |  2.185 μs |        - |        - |        - |         - |
| R2Score  | 1000000 | 1,110.78 μs |    92.395 μs |  5.064 μs |        - |        - |        - |      64 B |
| MedianAe | 1000000 | 6,947.16 μs | 1,218.899 μs | 66.812 μs | 320.3125 | 320.3125 | 320.3125 | 8000156 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RobustScalerSparseBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.73GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | Shape        | Mean     | Error    | StdDev   | Gen0    | Gen1    | Gen2    | Allocated |
|------- |------------- |---------:|---------:|---------:|--------:|--------:|--------:|----------:|
| **Fit**    | **2000x2000x20** | **24.81 ms** | **1.441 ms** | **0.079 ms** | **93.7500** | **93.7500** | **93.7500** | **367.45 KB** |
| **Fit**    | **500x20000x5**  | **42.52 ms** | **7.312 ms** | **0.401 ms** |       **-** |       **-** |       **-** |  **414.3 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ScalerIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.24GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  Job-RFKBKU : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

LaunchCount=1
```

<!-- markdownlint-disable MD060 -->

| Method                            | Job        | InvocationCount | IterationCount | RunStrategy | UnrollFactor | WarmupCount | RowCount | Mean          | Error          | StdDev        | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|---------------------------------- |----------- |---------------- |--------------- |------------ |------------- |------------ |--------- |--------------:|---------------:|--------------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar_MinMax**                   | **Job-RFKBKU** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **1000**     |    **127.058 μs** |      **1.7711 μs** |     **1.8951 μs** |  **1.00** |    **0.02** |        **-** |        **-** |        **-** |   **80896 B** |       **1.000** |
| Lodestar_MaxAbs                   | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |    115.667 μs |      1.8367 μs |     1.8861 μs |  0.91 |    0.02 |        - |        - |        - |   80360 B |       0.993 |
| Lodestar_Robust                   | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |  2,278.427 μs |     33.5058 μs |    38.5853 μs | 17.94 |    0.39 |        - |        - |        - |  160616 B |       1.985 |
| Lodestar_Standard                 | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |    120.243 μs |      1.1166 μs |     1.1947 μs |  0.95 |    0.02 |        - |        - |        - |   80824 B |       0.999 |
| Lodestar_Standard_SparseFit       | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |     69.359 μs |      1.8495 μs |     1.7300 μs |  0.55 |    0.02 |        - |        - |        - |     824 B |       0.010 |
| Lodestar_MaxAbs_SparseFit         | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |     74.729 μs |     10.6900 μs |    11.8819 μs |  0.59 |    0.09 |        - |        - |        - |     400 B |       0.005 |
| Lodestar_MaxAbs_SparseClip        | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |     92.070 μs |      2.9989 μs |     2.9453 μs |  0.72 |    0.02 |        - |        - |        - |   27120 B |       0.335 |
| MlNet_NormalizeMinMax_Fit         | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |    425.485 μs |     15.9139 μs |    17.6883 μs |  3.35 |    0.14 |        - |        - |        - |    8792 B |       0.109 |
| MlNet_NormalizeMinMax_Read        | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |  2,254.662 μs |     64.1040 μs |    68.5906 μs | 17.75 |    0.59 |        - |        - |        - |  294488 B |       3.640 |
| MlNet_NormalizeRobustScaling_Read | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |  6,553.658 μs |     90.5008 μs |    92.9377 μs | 51.59 |    1.03 |        - |        - |        - |  422280 B |       5.220 |
|                                   |            |                 |                |             |              |             |          |               |                |               |       |         |          |          |          |           |             |
| Lodestar_MinMax                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     43.920 μs |      8.7925 μs |     0.4819 μs |  1.00 |    0.01 |   4.7607 |        - |        - |   80896 B |       1.000 |
| Lodestar_MaxAbs                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     39.381 μs |      5.5998 μs |     0.3069 μs |  0.90 |    0.01 |   4.7607 |        - |        - |   80336 B |       0.993 |
| Lodestar_Robust                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    459.211 μs |     39.1260 μs |     2.1446 μs | 10.46 |    0.11 |   9.2773 |        - |        - |  160616 B |       1.985 |
| Lodestar_Standard                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     44.776 μs |      6.1430 μs |     0.3367 μs |  1.02 |    0.01 |   4.7607 |        - |        - |   80824 B |       0.999 |
| Lodestar_Standard_SparseFit       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     10.435 μs |      0.3713 μs |     0.0204 μs |  0.24 |    0.00 |   0.0458 |        - |        - |     824 B |       0.010 |
| Lodestar_MaxAbs_SparseFit         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |      7.666 μs |      0.7201 μs |     0.0395 μs |  0.17 |    0.00 |   0.0153 |        - |        - |     376 B |       0.005 |
| Lodestar_MaxAbs_SparseClip        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     11.466 μs |      1.4883 μs |     0.0816 μs |  0.26 |    0.00 |   1.6174 |   0.1068 |        - |   27120 B |       0.335 |
| MlNet_NormalizeMinMax_Fit         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  1,593.580 μs |  4,431.1501 μs |   242.8863 μs | 36.29 |    4.80 |  83.4961 |   7.3242 |        - | 1398987 B |      17.294 |
| MlNet_NormalizeMinMax_Read        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    992.166 μs |    566.0809 μs |    31.0288 μs | 22.59 |    0.65 |  39.0625 |   1.9531 |        - |  648557 B |       8.017 |
| MlNet_NormalizeRobustScaling_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  1,490.504 μs |  1,648.1251 μs |    90.3393 μs | 33.94 |    1.81 |  31.2500 |        - |        - |  557342 B |       6.890 |
|                                   |            |                 |                |             |              |             |          |               |                |               |       |         |          |          |          |           |             |
| **Lodestar_MinMax**                   | **Job-RFKBKU** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **20000**    |  **1,552.982 μs** |     **12.5649 μs** |    **13.9658 μs** |  **1.00** |    **0.01** |        **-** |        **-** |        **-** | **1600896 B** |       **1.000** |
| Lodestar_MaxAbs                   | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  1,419.496 μs |      8.1363 μs |     9.3697 μs |  0.91 |    0.01 |        - |        - |        - | 1600360 B |       1.000 |
| Lodestar_Robust                   | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    | 15,347.790 μs |    770.1116 μs |   790.8479 μs |  9.88 |    0.50 |        - |        - |        - | 3200616 B |       1.999 |
| Lodestar_Standard                 | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  1,547.919 μs |     26.4021 μs |    30.4047 μs |  1.00 |    0.02 |        - |        - |        - | 1600824 B |       1.000 |
| Lodestar_Standard_SparseFit       | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |    418.577 μs |      6.7349 μs |     7.7559 μs |  0.27 |    0.01 |        - |        - |        - |     824 B |       0.001 |
| Lodestar_MaxAbs_SparseFit         | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |    326.345 μs |      7.5691 μs |     8.4131 μs |  0.21 |    0.01 |        - |        - |        - |     400 B |       0.000 |
| Lodestar_MaxAbs_SparseClip        | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |    404.637 μs |      6.3013 μs |     7.0039 μs |  0.26 |    0.00 |        - |        - |        - |  559016 B |       0.349 |
| MlNet_NormalizeMinMax_Fit         | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  6,236.944 μs |  1,035.1370 μs | 1,107.5849 μs |  4.02 |    0.70 |        - |        - |        - |    8792 B |       0.005 |
| MlNet_NormalizeMinMax_Read        | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    | 18,850.671 μs |  7,168.3487 μs | 8,255.0810 μs | 12.14 |    5.19 |        - |        - |        - |  471200 B |       0.294 |
| MlNet_NormalizeRobustScaling_Read | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    | 19,348.831 μs |    175.3393 μs |   187.6111 μs | 12.46 |    0.16 |        - |        - |        - | 4282232 B |       2.675 |
|                                   |            |                 |                |             |              |             |          |               |                |               |       |         |          |          |          |           |             |
| Lodestar_MinMax                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,476.024 μs |    805.6140 μs |    44.1584 μs |  1.00 |    0.04 | 330.0781 | 330.0781 | 330.0781 | 1601820 B |       1.000 |
| Lodestar_MaxAbs                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,538.264 μs |  1,594.2180 μs |    87.3845 μs |  1.04 |    0.06 | 330.0781 | 330.0781 | 330.0781 | 1600455 B |       0.999 |
| Lodestar_Robust                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 14,613.207 μs |    632.9342 μs |    34.6933 μs |  9.91 |    0.26 | 875.0000 | 875.0000 | 875.0000 | 3200889 B |       1.998 |
| Lodestar_Standard                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,383.535 μs |  1,525.7632 μs |    83.6322 μs |  0.94 |    0.05 | 330.0781 | 330.0781 | 330.0781 | 1600957 B |       0.999 |
| Lodestar_Standard_SparseFit       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    305.074 μs |      1.5384 μs |     0.0843 μs |  0.21 |    0.01 |        - |        - |        - |     824 B |       0.001 |
| Lodestar_MaxAbs_SparseFit         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    259.672 μs |     31.1628 μs |     1.7081 μs |  0.18 |    0.00 |        - |        - |        - |     376 B |       0.000 |
| Lodestar_MaxAbs_SparseClip        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    401.920 μs |    354.4419 μs |    19.4282 μs |  0.27 |    0.01 | 128.9063 | 124.0234 | 124.0234 |  560036 B |       0.350 |
| MlNet_NormalizeMinMax_Fit         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,258.630 μs |    976.7421 μs |    53.5385 μs |  0.85 |    0.04 |  19.5313 |   3.9063 |        - |  354152 B |       0.221 |
| MlNet_NormalizeMinMax_Read        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  5,222.396 μs | 17,850.7143 μs |   978.4579 μs |  3.54 |    0.58 |  31.2500 |  15.6250 |        - |  545558 B |       0.341 |
| MlNet_NormalizeRobustScaling_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 19,420.031 μs |  1,564.2164 μs |    85.7400 μs | 13.16 |    0.35 | 250.0000 |  93.7500 |        - | 4301190 B |       2.685 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.SilhouetteBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.23GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method    | Samples | Mean      | Error     | StdDev   | Gen0    | Gen1    | Gen2    | Allocated |
|---------- |-------- |----------:|----------:|---------:|--------:|--------:|--------:|----------:|
| **PerSample** | **2000**    |  **27.35 ms** |  **2.076 ms** | **0.114 ms** | **31.2500** | **31.2500** | **31.2500** | **148.71 KB** |
| **PerSample** | **5000**    | **193.68 ms** | **16.228 ms** | **0.890 ms** |       **-** |       **-** |       **-** | **371.36 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.SplitterIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.23GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                          | SampleCount | Mean          | Error        | StdDev      | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|-------------------------------- |------------ |--------------:|-------------:|------------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_KFold**                  | **10000**       |     **74.957 μs** |    **46.153 μs** |   **2.5298 μs** |  **1.00** |    **0.04** |  **16.7236** |   **4.7607** |        **-** |  **274.17 KB** |        **1.00** |
| Lodestar_StratifiedKFold        | 10000       |    180.681 μs |    38.846 μs |   2.1293 μs |  2.41 |    0.07 |  19.0430 |   6.8359 |        - |  313.77 KB |        1.14 |
| Lodestar_TrainTest              | 10000       |      4.586 μs |     2.361 μs |   0.1294 μs |  0.06 |    0.00 |   2.3956 |   0.2594 |        - |   39.19 KB |        0.14 |
| MlNet_CrossValidationSplit      | 10000       |    329.675 μs |    23.160 μs |   1.2695 μs |  4.40 |    0.13 |   2.4414 |   0.9766 |        - |   40.55 KB |        0.15 |
| MlNet_CrossValidationSplit_Read | 10000       |  5,834.702 μs |   513.498 μs |  28.1466 μs | 77.90 |    2.30 |   7.8125 |        - |        - |  149.06 KB |        0.54 |
| MlNet_TrainTestSplit            | 10000       |     61.501 μs |     3.424 μs |   0.1877 μs |  0.82 |    0.02 |   0.7324 |   0.2441 |        - |   12.55 KB |        0.05 |
| MlNet_TrainTestSplit_Read       | 10000       |  1,101.727 μs |    96.249 μs |   5.2757 μs | 14.71 |    0.43 |   1.9531 |        - |        - |   34.26 KB |        0.12 |
|                                 |             |               |              |             |       |         |          |          |          |            |             |
| **Lodestar_KFold**                  | **100000**      |  **1,084.391 μs** |   **539.785 μs** |  **29.5875 μs** |  **1.00** |    **0.03** | **455.0781** | **439.4531** | **431.6406** | **2738.36 KB** |       **1.000** |
| Lodestar_StratifiedKFold        | 100000      |  2,287.087 μs |   391.297 μs |  21.4483 μs |  2.11 |    0.05 | 566.4063 | 550.7813 | 542.9688 | 3130.07 KB |       1.143 |
| Lodestar_TrainTest              | 100000      |     93.884 μs |    95.090 μs |   5.2122 μs |  0.09 |    0.00 |  55.9082 |  55.9082 |  55.9082 |  391.15 KB |       0.143 |
| MlNet_CrossValidationSplit      | 100000      |    279.798 μs |   141.499 μs |   7.7560 μs |  0.26 |    0.01 |   1.9531 |        - |        - |   40.55 KB |       0.015 |
| MlNet_CrossValidationSplit_Read | 100000      | 44,750.256 μs | 3,009.383 μs | 164.9544 μs | 41.29 |    0.99 |        - |        - |        - |  148.73 KB |       0.054 |
| MlNet_TrainTestSplit            | 100000      |     63.311 μs |     6.745 μs |   0.3697 μs |  0.06 |    0.00 |   0.7324 |   0.2441 |        - |   12.55 KB |       0.005 |
| MlNet_TrainTestSplit_Read       | 100000      |  7,624.820 μs |   296.954 μs |  16.2770 μs |  7.03 |    0.17 |        - |        - |        - |   34.18 KB |       0.012 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TextRankBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.63GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method  | Words | Mean        | Error     | StdDev   | Gen0     | Gen1     | Gen2     | Allocated  |
|-------- |------ |------------:|----------:|---------:|---------:|---------:|---------:|-----------:|
| **Extract** | **2000**  |    **634.0 μs** |  **80.12 μs** |  **4.39 μs** |  **30.2734** |  **10.7422** |        **-** |  **499.33 KB** |
| **Extract** | **8000**  |  **2,788.9 μs** | **964.73 μs** | **52.88 μs** | **121.0938** |  **78.1250** |  **39.0625** | **1965.52 KB** |
| **Extract** | **32000** | **11,888.6 μs** | **457.81 μs** | **25.09 μs** | **859.3750** | **859.3750** | **734.3750** | **7946.54 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TopKAccuracyBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | Classes | Mean     | Error    | StdDev   | Allocated |
|------- |-------- |---------:|---------:|---------:|----------:|
| **TopTwo** | **10**      | **11.55 ms** | **0.825 ms** | **0.045 ms** |         **-** |
| **TopTwo** | **100**     | **87.73 ms** | **3.405 ms** | **0.187 ms** |         **-** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TransformerIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.06GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  Job-RFKBKU : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

LaunchCount=1
```

<!-- markdownlint-disable MD060 -->

| Method                      | Job        | InvocationCount | IterationCount | RunStrategy | UnrollFactor | WarmupCount | RowCount | Mean         | Error         | StdDev        | Median       | Ratio  | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|---------------------------- |----------- |---------------- |--------------- |------------ |------------- |------------ |--------- |-------------:|--------------:|--------------:|-------------:|-------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Normalize**          | **Job-RFKBKU** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **1000**     |     **58.89 μs** |      **3.340 μs** |      **3.713 μs** |     **59.07 μs** |   **1.00** |    **0.09** |        **-** |        **-** |        **-** |   **31.27 KB** |        **1.00** |
| Lodestar_Polynomial         | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |     87.27 μs |      1.004 μs |      1.074 μs |     87.27 μs |   1.49 |    0.09 |        - |        - |        - |  117.45 KB |        3.76 |
| Lodestar_Discretize         | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |    178.42 μs |      7.683 μs |      8.540 μs |    177.22 μs |   3.04 |    0.23 |        - |        - |        - |  156.27 KB |        5.00 |
| Lodestar_Discretize_64Bins  | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |    271.07 μs |     13.690 μs |     15.765 μs |    265.99 μs |   4.62 |    0.38 |        - |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Discretize_Fit     | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |    950.05 μs |     16.347 μs |     18.170 μs |    945.11 μs |  16.19 |    1.03 |        - |        - |        - |   33.26 KB |        1.06 |
| Lodestar_Quantile           | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,545.64 μs |     13.186 μs |     14.656 μs |  1,543.74 μs |  26.34 |    1.62 |        - |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Quantile_Fit       | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,057.08 μs |     31.476 μs |     34.985 μs |  1,043.58 μs |  18.02 |    1.24 |        - |        - |        - |  110.13 KB |        3.52 |
| Lodestar_Power              | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |    208.24 μs |      2.605 μs |      2.559 μs |    207.07 μs |   3.55 |    0.22 |        - |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Power_Fit          | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,873.37 μs |     28.693 μs |     33.043 μs |  1,859.98 μs |  31.93 |    2.02 |        - |        - |        - |  135.05 KB |        4.32 |
| Lodestar_KnnImpute          | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     | 14,081.44 μs |  5,667.806 μs |  6,527.053 μs |  9,756.35 μs | 239.99 |  109.74 |        - |        - |        - |  103.15 KB |        3.30 |
| MlNet_NormalizeLpNorm_Read  | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,265.16 μs |     56.547 μs |     60.505 μs |  1,264.58 μs |  21.56 |    1.65 |        - |        - |        - |  313.05 KB |       10.01 |
| MlNet_NormalizeBinning_Read | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 1000     |  3,044.86 μs |    152.026 μs |    168.976 μs |  3,111.88 μs |  51.89 |    4.23 |        - |        - |        - |  386.08 KB |       12.35 |
|                             |            |                 |                |             |              |             |          |              |               |               |              |        |         |          |          |          |            |             |
| Lodestar_Normalize          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     14.01 μs |      2.740 μs |      0.150 μs |     13.97 μs |   1.00 |    0.01 |   1.9073 |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Polynomial         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     83.57 μs |      7.883 μs |      0.432 μs |     83.34 μs |   5.96 |    0.06 |  36.9873 |  36.9873 |  36.9873 |  117.46 KB |        3.76 |
| Lodestar_Discretize         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    135.46 μs |      8.543 μs |      0.468 μs |    135.53 μs |   9.67 |    0.09 |  49.8047 |  49.8047 |  49.8047 |  156.29 KB |        5.00 |
| Lodestar_Discretize_64Bins  | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     75.46 μs |      3.893 μs |      0.213 μs |     75.54 μs |   5.39 |    0.05 |   1.8311 |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Discretize_Fit     | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     76.46 μs |     85.004 μs |      4.659 μs |     77.31 μs |   5.46 |    0.29 |   1.9531 |        - |        - |   33.26 KB |        1.06 |
| Lodestar_Quantile           | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    484.66 μs |    107.074 μs |      5.869 μs |    482.58 μs |  34.59 |    0.48 |   0.9766 |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Quantile_Fit       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    190.26 μs |    289.164 μs |     15.850 μs |    185.97 μs |  13.58 |    0.99 |   6.5918 |   0.9766 |        - |   110.1 KB |        3.52 |
| Lodestar_Power              | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    141.35 μs |      4.804 μs |      0.263 μs |    141.23 μs |  10.09 |    0.09 |   1.7090 |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Power_Fit          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    687.51 μs |     24.258 μs |      1.330 μs |    687.20 μs |  49.07 |    0.46 |   7.8125 |        - |        - |  134.99 KB |        4.32 |
| Lodestar_KnnImpute          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  8,671.19 μs |    417.472 μs |     22.883 μs |  8,659.52 μs | 618.88 |    5.89 |        - |        - |        - |  103.15 KB |        3.30 |
| MlNet_NormalizeLpNorm_Read  | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    254.44 μs |      8.954 μs |      0.491 μs |    254.20 μs |  18.16 |    0.17 |  19.0430 |  18.5547 |   0.4883 |  299.05 KB |        9.56 |
| MlNet_NormalizeBinning_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  1,016.74 μs |    978.766 μs |     53.649 μs |    992.78 μs |  72.57 |    3.38 |  42.9688 |   5.8594 |        - |  704.38 KB |       22.52 |
|                             |            |                 |                |             |              |             |          |              |               |               |              |        |         |          |          |          |            |             |
| **Lodestar_Normalize**          | **Job-RFKBKU** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **20000**    |    **499.02 μs** |      **9.680 μs** |     **10.760 μs** |    **499.57 μs** |   **1.00** |    **0.03** |        **-** |        **-** |        **-** |  **625.02 KB** |        **1.00** |
| Lodestar_Polynomial         | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  1,606.76 μs |     16.133 μs |     18.579 μs |  1,608.10 μs |   3.22 |    0.08 |        - |        - |        - | 2344.01 KB |        3.75 |
| Lodestar_Discretize         | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  3,340.99 μs |    302.488 μs |    348.346 μs |  3,513.75 μs |   6.70 |    0.70 |        - |        - |        - | 3125.02 KB |        5.00 |
| Lodestar_Discretize_64Bins  | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  4,458.79 μs |     42.656 μs |     47.412 μs |  4,436.60 μs |   8.94 |    0.21 |        - |        - |        - |  625.02 KB |        1.00 |
| Lodestar_Discretize_Fit     | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  9,444.54 μs |  4,937.145 μs |  5,685.623 μs |  5,991.68 μs |  18.93 |   11.13 |        - |        - |        - |  627.01 KB |        1.00 |
| Lodestar_Quantile           | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    | 10,778.39 μs |    480.234 μs |    449.211 μs | 10,636.63 μs |  21.61 |    0.98 |        - |        - |        - |  625.02 KB |        1.00 |
| Lodestar_Quantile_Fit       | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  6,045.29 μs |    347.458 μs |    325.013 μs |  6,045.63 μs |  12.12 |    0.68 |        - |        - |        - |  703.88 KB |        1.13 |
| Lodestar_Power              | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  3,020.38 μs |     11.014 μs |     12.242 μs |  3,019.41 μs |   6.06 |    0.13 |        - |        - |        - |  625.02 KB |        1.00 |
| Lodestar_Power_Fit          | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    | 14,594.38 μs |    326.086 μs |    334.866 μs | 14,782.17 μs |  29.26 |    0.90 |        - |        - |        - | 2658.48 KB |        4.25 |
| Lodestar_KnnImpute          | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    | 14,940.80 μs |  5,979.733 μs |  6,886.269 μs |  9,586.43 μs |  29.95 |   13.49 |        - |        - |        - |  104.65 KB |        0.17 |
| MlNet_NormalizeLpNorm_Read  | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    | 10,703.51 μs |  5,052.829 μs |  5,616.206 μs | 12,945.48 μs |  21.46 |   10.99 |        - |        - |        - |  453.24 KB |        0.73 |
| MlNet_NormalizeBinning_Read | Job-RFKBKU | 1               | 20             | Throughput  | 1            | 5           | 20000    | 24,849.55 μs | 13,147.475 μs | 15,140.652 μs | 14,221.78 μs |  49.82 |   29.65 |        - |        - |        - | 2075.27 KB |        3.32 |
|                             |            |                 |                |             |              |             |          |              |               |               |              |        |         |          |          |          |            |             |
| Lodestar_Normalize          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    683.04 μs |    116.804 μs |      6.402 μs |    683.56 μs |   1.00 |    0.01 | 199.2188 | 199.2188 | 199.2188 |  625.09 KB |        1.00 |
| Lodestar_Polynomial         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    755.50 μs |    275.248 μs |     15.087 μs |    762.23 μs |   1.11 |    0.02 | 259.7656 | 259.7656 | 259.7656 | 2346.06 KB |        3.75 |
| Lodestar_Discretize         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  3,142.08 μs |    617.620 μs |     33.854 μs |  3,135.89 μs |   4.60 |    0.06 | 996.0938 | 996.0938 | 996.0938 | 3125.35 KB |        5.00 |
| Lodestar_Discretize_64Bins  | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,908.38 μs |    577.592 μs |     31.660 μs |  1,898.00 μs |   2.79 |    0.05 | 199.2188 | 199.2188 | 199.2188 |  625.09 KB |        1.00 |
| Lodestar_Discretize_Fit     | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  5,754.06 μs |    256.353 μs |     14.052 μs |  5,758.76 μs |   8.42 |    0.07 | 195.3125 | 195.3125 | 195.3125 |  627.07 KB |        1.00 |
| Lodestar_Quantile           | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 10,676.13 μs |    232.725 μs |     12.756 μs | 10,677.17 μs |  15.63 |    0.13 | 187.5000 | 187.5000 | 187.5000 |  625.08 KB |        1.00 |
| Lodestar_Quantile_Fit       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  5,904.56 μs |    275.224 μs |     15.086 μs |  5,897.09 μs |   8.65 |    0.07 | 195.3125 | 195.3125 | 195.3125 |  703.92 KB |        1.13 |
| Lodestar_Power              | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  3,238.04 μs |    298.800 μs |     16.378 μs |  3,235.16 μs |   4.74 |    0.04 | 199.2188 | 199.2188 | 199.2188 |  625.09 KB |        1.00 |
| Lodestar_Power_Fit          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 13,057.33 μs |    581.742 μs |     31.887 μs | 13,062.99 μs |  19.12 |    0.16 | 750.0000 | 750.0000 | 750.0000 | 2661.82 KB |        4.26 |
| Lodestar_KnnImpute          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  9,057.00 μs |    342.189 μs |     18.757 μs |  9,046.73 μs |  13.26 |    0.11 |        - |        - |        - |  104.65 KB |        0.17 |
| MlNet_NormalizeLpNorm_Read  | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  2,333.75 μs |  1,493.676 μs |     81.873 μs |  2,311.59 μs |   3.42 |    0.11 |  27.3438 |  11.7188 |        - |  457.09 KB |        0.73 |
| MlNet_NormalizeBinning_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 10,960.35 μs |  7,939.659 μs |    435.200 μs | 10,711.74 μs |  16.05 |    0.57 | 265.6250 | 218.7500 | 187.5000 | 2123.22 KB |        3.40 |

<!-- markdownlint-enable MD060 -->

## Against rapidfuzz, in this same run

Both sides on this VM in these minutes, which is what makes the ratio readable where the absolutes are not.

- `cross-conformal`
- `onehot`
- `cluster-weighted`
- `survival-family`
- `cox-extended`
- `survival-parametric`
- `ols`
- `metrics`
- `stats`
- `glm`
- `var`
- `iv`
- `panel`

### compare-cluster-weighted

```text
Python: {'scikit-learn': '1.9.1', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| kmeans_weighted_10000 | 5.174 | 3.940 | 0.76x | 5.179 | 7.871 | 1.52x |
| kmeans_restarts_10000 | 21.234 | 10.221 | 0.48x | 21.239 | 20.415 | 0.96x |
| kmeans_weighted_100000 | 51.415 | 27.981 | 0.54x | 51.919 | 47.402 | 0.91x |
| kmeans_restarts_100000 | 205.742 | 72.946 | 0.35x | 206.325 | 134.783 | 0.65x |
| dbscan_weighted_5000 | 8.262 | 32.219 | 3.90x | 8.862 | 32.215 | 3.64x |
| dbscan_weighted_20000 | 103.446 | 192.090 | 1.86x | 104.650 | 191.908 | 1.83x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-cox-extended

```text
Python: {'lifelines': '0.30.3', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| stratified_weighted_1000 | 0.820 | 121.912 | 148.61x | 0.820 | 121.908 | 148.62x |
| ridge_robust_1000 | 0.899 | 112.309 | 124.90x | 0.899 | 112.302 | 124.90x |
| lasso_1000 | 6.328 | 1050.279 | 165.97x | 6.328 | 1050.204 | 165.97x |
| ph_test_1000 | 0.129 | 20.552 | 159.33x | 0.129 | 20.550 | 159.33x |
| predict_survival_1000 | 0.033 | 1.769 | 54.25x | 0.033 | 1.769 | 54.26x |
| time_varying_1000 | 68.936 | 341.952 | 4.96x | 69.046 | 341.925 | 4.95x |
| stratified_weighted_10000 | 8.675 | 692.947 | 79.87x | 8.724 | 692.902 | 79.43x |
| ridge_robust_10000 | 9.738 | 1121.517 | 115.17x | 9.981 | 1121.473 | 112.36x |
| lasso_10000 | 56.536 | 6983.092 | 123.52x | 56.570 | 6982.596 | 123.43x |
| ph_test_10000 | 2.031 | 204.736 | 100.81x | 2.109 | 204.730 | 97.07x |
| predict_survival_10000 | 0.033 | 1.770 | 53.14x | 0.033 | 1.770 | 53.13x |
| time_varying_10000 | 2572.480 | 5133.370 | 2.00x | 2573.307 | 5132.928 | 1.99x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-cross-conformal

```text
Python: {'mapie': '1.5.0', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| cv_plus_n1000 | 3.961 | 48.764 | 12.31x | 3.961 | 192.915 | 48.70x |
| cv_minmax_n1000 | 3.030 | 5.554 | 1.83x | 3.030 | 22.070 | 7.28x |
| cv_plus_gamma_n1000 | 4.508 | 49.175 | 10.91x | 4.507 | 196.172 | 43.52x |
| bootstrap_plus_n1000 | 14.373 | 49.163 | 3.42x | 14.373 | 196.223 | 13.65x |
| cv_plus_n10000 | 38.427 | 124.854 | 3.25x | 38.424 | 467.248 | 12.16x |
| cv_minmax_n10000 | 30.259 | 26.511 | 0.88x | 30.256 | 104.610 | 3.46x |
| cv_plus_gamma_n10000 | 57.352 | 130.895 | 2.28x | 57.347 | 472.732 | 8.24x |
| bootstrap_plus_n10000 | 142.989 | 126.430 | 0.88x | 142.983 | 477.256 | 3.34x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-glm

```text
Python: {'scipy': '1.18.1', 'statsmodels': '0.15.0', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| glm_negative_binomial_n1000 | 0.394 | 3.304 | 8.39x | 0.394 | 3.304 | 8.39x |
| glm_gamma_n1000 | 0.475 | 4.140 | 8.71x | 0.475 | 4.140 | 8.71x |
| glm_poisson_exposure_n1000 | 0.397 | 3.899 | 9.82x | 0.397 | 3.899 | 9.82x |
| mnlogit_n1000 | 0.799 | 17.535 | 21.95x | 0.799 | 17.534 | 21.95x |
| glm_negative_binomial_n10000 | 3.533 | 11.225 | 3.18x | 3.537 | 11.224 | 3.17x |
| glm_gamma_n10000 | 4.095 | 12.952 | 3.16x | 4.102 | 12.952 | 3.16x |
| glm_poisson_exposure_n10000 | 4.267 | 12.894 | 3.02x | 4.274 | 12.893 | 3.02x |
| mnlogit_n10000 | 7.996 | 94.527 | 11.82x | 8.002 | 94.523 | 11.81x |
| glm_negative_binomial_n100000 | 37.685 | 148.879 | 3.95x | 38.050 | 595.030 | 15.64x |
| glm_gamma_n100000 | 42.378 | 185.789 | 4.38x | 42.843 | 724.318 | 16.91x |
| glm_poisson_exposure_n100000 | 55.524 | 131.088 | 2.36x | 55.957 | 523.387 | 9.35x |
| mnlogit_n100000 | 79.860 | 867.172 | 10.86x | 79.990 | 1579.582 | 19.75x |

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
| 2sls_robust_n1000 | 1.634 | 53.216 | 32.57x | 1.634 | 53.212 | 32.57x |
| liml_robust_n1000 | 1.781 | 53.378 | 29.98x | 1.781 | 53.373 | 29.97x |
| gmm_robust_n1000 | 1.632 | 52.351 | 32.09x | 1.632 | 52.349 | 32.08x |
| 2sls_kernel_n1000 | 9.898 | 56.249 | 5.68x | 9.898 | 56.246 | 5.68x |
| 2sls_clustered_n1000 | 1.575 | 54.583 | 34.65x | 1.575 | 54.579 | 34.65x |
| 2sls_robust_n10000 | 16.455 | 229.141 | 13.93x | 16.960 | 458.370 | 27.03x |
| liml_robust_n10000 | 18.011 | 241.878 | 13.43x | 18.570 | 483.051 | 26.01x |
| gmm_robust_n10000 | 16.928 | 218.826 | 12.93x | 17.428 | 437.562 | 25.11x |
| 2sls_kernel_n10000 | 106.327 | 247.310 | 2.33x | 106.855 | 494.545 | 4.63x |
| 2sls_clustered_n10000 | 15.473 | 242.811 | 15.69x | 15.856 | 485.535 | 30.62x |
| 2sls_robust_n100000 | 184.091 | 2512.237 | 13.65x | 185.338 | 7851.598 | 42.36x |
| liml_robust_n100000 | 196.454 | 2478.288 | 12.62x | 198.927 | 7708.060 | 38.75x |
| gmm_robust_n100000 | 190.579 | 2393.758 | 12.56x | 197.647 | 7471.104 | 37.80x |
| 2sls_kernel_n100000 | 4014.998 | 3213.893 | 0.80x | 4017.146 | 10133.107 | 2.52x |
| 2sls_clustered_n100000 | 173.087 | 2728.489 | 15.76x | 176.150 | 8753.607 | 49.69x |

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
| confusion_matrix_n1000_k2 | 0.004 | 0.963 | 222.74x | 0.004 | 0.963 | 222.80x |
| accuracy_n1000_k2 | 0.000 | 0.512 | 3858.18x | 0.000 | 0.512 | 3857.84x |
| precision_recall_f1_macro_n1000_k2 | 0.005 | 1.768 | 356.46x | 0.005 | 1.768 | 356.48x |
| classification_report_n1000_k2 | 0.007 | 6.806 | 944.22x | 0.007 | 6.806 | 944.19x |
| roc_auc_binary_n1000_k2 | 0.018 | 1.900 | 105.63x | 0.018 | 1.900 | 105.18x |
| balanced_accuracy_n1000_k2 | 0.005 | 1.031 | 217.98x | 0.005 | 1.031 | 217.97x |
| matthews_n1000_k2 | 0.004 | 1.975 | 447.23x | 0.004 | 1.975 | 447.16x |
| cohen_kappa_n1000_k2 | 0.005 | 1.080 | 234.48x | 0.005 | 1.080 | 234.49x |
| mse_n1000_k2 | 0.000 | 0.299 | 609.33x | 0.000 | 0.299 | 609.32x |
| mae_n1000_k2 | 0.000 | 0.296 | 610.16x | 0.000 | 0.296 | 610.17x |
| median_ae_n1000_k2 | 0.006 | 0.313 | 56.25x | 0.006 | 0.313 | 56.25x |
| r2_n1000_k2 | 0.001 | 0.361 | 299.21x | 0.001 | 0.361 | 299.20x |
| confusion_matrix_n1000_k10 | 0.005 | 0.983 | 194.24x | 0.005 | 0.983 | 194.27x |
| accuracy_n1000_k10 | 0.000 | 0.513 | 3787.73x | 0.000 | 0.513 | 3787.71x |
| precision_recall_f1_macro_n1000_k10 | 0.006 | 1.767 | 304.36x | 0.006 | 1.767 | 304.33x |
| classification_report_n1000_k10 | 0.012 | 6.846 | 593.34x | 0.012 | 6.845 | 593.36x |
| roc_auc_ovr_macro_n1000_k10 | 0.517 | 9.750 | 18.85x | 0.517 | 9.750 | 18.85x |
| balanced_accuracy_n1000_k10 | 0.006 | 1.037 | 182.05x | 0.006 | 1.037 | 182.06x |
| matthews_n1000_k10 | 0.006 | 2.009 | 354.72x | 0.006 | 2.009 | 354.74x |
| cohen_kappa_n1000_k10 | 0.006 | 1.094 | 181.56x | 0.006 | 1.094 | 181.56x |
| mse_n1000_k10 | 0.000 | 0.295 | 609.32x | 0.000 | 0.295 | 609.28x |
| mae_n1000_k10 | 0.000 | 0.294 | 610.74x | 0.000 | 0.294 | 610.75x |
| median_ae_n1000_k10 | 0.006 | 0.310 | 55.69x | 0.006 | 0.310 | 55.69x |
| r2_n1000_k10 | 0.001 | 0.358 | 297.66x | 0.001 | 0.358 | 297.65x |
| confusion_matrix_n100000_k2 | 0.459 | 10.716 | 23.34x | 0.459 | 10.715 | 23.34x |
| accuracy_n100000_k2 | 0.013 | 3.787 | 300.35x | 0.013 | 3.787 | 300.36x |
| precision_recall_f1_macro_n100000_k2 | 0.460 | 12.352 | 26.86x | 0.460 | 12.351 | 26.86x |
| classification_report_n100000_k2 | 0.463 | 27.000 | 58.33x | 0.463 | 26.999 | 58.33x |
| roc_auc_binary_n100000_k2 | 4.365 | 26.585 | 6.09x | 4.365 | 26.585 | 6.09x |
| balanced_accuracy_n100000_k2 | 0.460 | 10.806 | 23.52x | 0.459 | 10.805 | 23.52x |
| matthews_n100000_k2 | 0.459 | 21.594 | 47.08x | 0.459 | 21.592 | 47.01x |
| cohen_kappa_n100000_k2 | 0.459 | 10.842 | 23.61x | 0.459 | 10.841 | 23.61x |
| mse_n100000_k2 | 0.045 | 0.449 | 9.87x | 0.045 | 0.449 | 9.87x |
| mae_n100000_k2 | 0.045 | 0.452 | 10.06x | 0.045 | 0.452 | 10.06x |
| median_ae_n100000_k2 | 0.685 | 1.790 | 2.61x | 0.708 | 1.790 | 2.53x |
| r2_n100000_k2 | 0.110 | 0.658 | 5.96x | 0.110 | 0.658 | 5.96x |
| confusion_matrix_n100000_k10 | 0.492 | 10.758 | 21.85x | 0.492 | 10.755 | 21.84x |
| accuracy_n100000_k10 | 0.013 | 3.762 | 293.38x | 0.013 | 3.762 | 293.33x |
| precision_recall_f1_macro_n100000_k10 | 0.492 | 12.951 | 26.30x | 0.492 | 12.950 | 26.30x |
| classification_report_n100000_k10 | 0.499 | 29.558 | 59.25x | 0.499 | 29.557 | 59.25x |
| roc_auc_ovr_macro_n100000_k10 | 35.169 | 214.957 | 6.11x | 35.175 | 214.944 | 6.11x |
| balanced_accuracy_n100000_k10 | 0.493 | 10.793 | 21.91x | 0.493 | 10.792 | 21.91x |
| matthews_n100000_k10 | 0.492 | 22.237 | 45.18x | 0.492 | 22.236 | 45.18x |
| cohen_kappa_n100000_k10 | 0.493 | 10.833 | 21.99x | 0.493 | 10.833 | 21.99x |
| mse_n100000_k10 | 0.046 | 0.438 | 9.62x | 0.046 | 0.438 | 9.62x |
| mae_n100000_k10 | 0.045 | 0.433 | 9.62x | 0.045 | 0.433 | 9.62x |
| median_ae_n100000_k10 | 0.684 | 1.785 | 2.61x | 0.730 | 1.785 | 2.45x |
| r2_n100000_k10 | 0.110 | 0.637 | 5.78x | 0.110 | 0.637 | 5.78x |
| confusion_matrix_n1000000_k2 | 4.595 | 99.622 | 21.68x | 4.595 | 99.619 | 21.68x |
| accuracy_n1000000_k2 | 0.136 | 33.107 | 243.43x | 0.136 | 33.105 | 243.48x |
| precision_recall_f1_macro_n1000000_k2 | 4.598 | 108.211 | 23.53x | 4.597 | 108.201 | 23.54x |
| classification_report_n1000000_k2 | 4.603 | 210.618 | 45.76x | 4.601 | 210.597 | 45.77x |
| roc_auc_binary_n1000000_k2 | 58.075 | 290.130 | 5.00x | 58.068 | 290.107 | 5.00x |
| balanced_accuracy_n1000000_k2 | 4.593 | 99.871 | 21.74x | 4.593 | 99.868 | 21.74x |
| matthews_n1000000_k2 | 4.592 | 200.110 | 43.58x | 4.592 | 199.990 | 43.55x |
| cohen_kappa_n1000000_k2 | 4.599 | 99.733 | 21.69x | 4.599 | 99.718 | 21.68x |
| mse_n1000000_k2 | 0.457 | 1.533 | 3.36x | 0.457 | 1.532 | 3.36x |
| mae_n1000000_k2 | 0.454 | 2.107 | 4.64x | 0.454 | 2.103 | 4.63x |
| median_ae_n1000000_k2 | 6.832 | 14.269 | 2.09x | 6.961 | 14.259 | 2.05x |
| r2_n1000000_k2 | 1.110 | 2.852 | 2.57x | 1.110 | 2.848 | 2.57x |
| confusion_matrix_n1000000_k10 | 4.905 | 100.252 | 20.44x | 4.904 | 100.246 | 20.44x |
| accuracy_n1000000_k10 | 0.122 | 33.269 | 271.77x | 0.122 | 33.266 | 271.74x |
| precision_recall_f1_macro_n1000000_k10 | 4.895 | 114.448 | 23.38x | 4.895 | 114.403 | 23.37x |
| classification_report_n1000000_k10 | 4.915 | 234.675 | 47.75x | 4.915 | 234.668 | 47.74x |
| balanced_accuracy_n1000000_k10 | 4.905 | 100.050 | 20.40x | 4.904 | 100.045 | 20.40x |
| matthews_n1000000_k10 | 4.905 | 207.059 | 42.21x | 4.905 | 207.051 | 42.21x |
| cohen_kappa_n1000000_k10 | 4.912 | 99.975 | 20.36x | 4.911 | 99.969 | 20.35x |
| mse_n1000000_k10 | 0.451 | 1.534 | 3.40x | 0.451 | 1.533 | 3.40x |
| mae_n1000000_k10 | 0.451 | 2.195 | 4.87x | 0.451 | 2.188 | 4.85x |
| median_ae_n1000000_k10 | 6.561 | 14.239 | 2.17x | 6.685 | 14.237 | 2.13x |
| r2_n1000000_k10 | 1.119 | 2.667 | 2.38x | 1.119 | 2.661 | 2.38x |

ratio > 1 means Lodestar is faster. cpu is the merge gate for this branch
(docs/guides/performance.md): every operation, every size, must be >= 1x.

<!-- markdownlint-enable MD060 -->

### compare-ols

```text
Python: {'scipy': '1.18.1', 'statsmodels': '0.15.0', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| ols_summary_n1000 | 0.094 | 2.905 | 30.93x | 0.094 | 2.905 | 30.94x |
| ols_hac_n1000 | 0.159 | 3.408 | 21.38x | 0.159 | 3.408 | 21.38x |
| ols_cluster_n1000 | 0.062 | 3.439 | 55.11x | 0.062 | 3.439 | 55.11x |
| ols_summary_n10000 | 0.459 | 11.406 | 24.84x | 0.459 | 11.405 | 24.84x |
| ols_hac_n10000 | 1.647 | 12.631 | 7.67x | 1.650 | 12.630 | 7.66x |
| ols_cluster_n10000 | 0.606 | 12.964 | 21.39x | 0.608 | 12.963 | 21.32x |
| ols_summary_n100000 | 4.344 | 110.223 | 25.37x | 4.366 | 440.131 | 100.82x |
| ols_hac_n100000 | 17.066 | 122.402 | 7.17x | 17.576 | 486.151 | 27.66x |
| ols_cluster_n100000 | 6.994 | 126.038 | 18.02x | 7.295 | 503.095 | 68.96x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-onehot

```text
Python: {'scikit-learn': '1.9.1', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| sparse_10000 | 1.665 | 4.253 | 2.55x | 1.669 | 4.253 | 2.55x |
| sparse_infrequent_10000 | 2.123 | 4.546 | 2.14x | 2.127 | 4.546 | 2.14x |
| sparse_100000 | 16.872 | 30.500 | 1.81x | 17.333 | 30.491 | 1.76x |
| sparse_infrequent_100000 | 18.948 | 25.412 | 1.34x | 19.396 | 25.410 | 1.31x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-panel

```text
Python: {'linearmodels': '7.0', 'numpy': '2.5.5', 'pandas': '2.3.3'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| fe_entity_n1000 | 0.267 | 18.837 | 70.53x | 0.267 | 18.830 | 70.51x |
| fe_twoway_clustered_n1000 | 0.431 | 29.883 | 69.41x | 0.430 | 29.881 | 69.42x |
| fe_kernel_n1000 | 0.283 | 19.441 | 68.64x | 0.283 | 19.439 | 68.63x |
| between_robust_n1000 | 0.156 | 18.480 | 118.49x | 0.156 | 18.474 | 118.45x |
| first_difference_robust_n1000 | 0.293 | 22.146 | 75.49x | 0.293 | 22.146 | 75.49x |
| random_effects_n1000 | 0.275 | 25.458 | 92.57x | 0.275 | 25.455 | 92.57x |
| fe_entity_n10000 | 2.686 | 28.404 | 10.58x | 2.796 | 28.403 | 10.16x |
| fe_twoway_clustered_n10000 | 4.844 | 53.865 | 11.12x | 5.153 | 107.735 | 20.91x |
| fe_kernel_n10000 | 2.920 | 27.583 | 9.45x | 2.968 | 27.581 | 9.29x |
| between_robust_n10000 | 1.527 | 27.131 | 17.77x | 1.532 | 27.130 | 17.71x |
| first_difference_robust_n10000 | 2.933 | 32.629 | 11.12x | 2.940 | 32.627 | 11.10x |
| random_effects_n10000 | 2.791 | 37.776 | 13.54x | 2.831 | 37.743 | 13.33x |
| fe_entity_n100000 | 32.753 | 179.225 | 5.47x | 34.703 | 715.315 | 20.61x |
| fe_twoway_clustered_n100000 | 51.368 | 336.172 | 6.54x | 53.492 | 1197.095 | 22.38x |
| fe_kernel_n100000 | 35.365 | 161.682 | 4.57x | 36.670 | 645.024 | 17.59x |
| between_robust_n100000 | 19.834 | 159.019 | 8.02x | 20.387 | 520.805 | 25.55x |
| first_difference_robust_n100000 | 33.765 | 186.584 | 5.53x | 35.460 | 744.247 | 20.99x |
| random_effects_n100000 | 33.442 | 226.804 | 6.78x | 35.080 | 887.854 | 25.31x |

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
| welch_t_n1000 | 0.009 | 0.795 | 91.85x | 0.009 | 0.795 | 91.86x |
| mann_whitney_n1000 | 0.030 | 0.725 | 24.36x | 0.030 | 0.725 | 24.36x |
| chi_square_n1000 | 0.000 | 0.335 | 1575.35x | 0.000 | 0.335 | 1575.39x |
| fligner_n1000 | 0.074 | 0.796 | 10.71x | 0.074 | 0.796 | 10.71x |
| anderson_ksamp_n1000 | 0.161 | 0.389 | 2.41x | 0.161 | 0.389 | 2.41x |
| spearman_matrix_n1000 | 0.110 | 0.891 | 8.09x | 0.110 | 0.891 | 8.09x |
| pointbiserial_n1000 | 0.010 | 0.559 | 53.40x | 0.010 | 0.558 | 53.39x |
| welch_t_n10000 | 0.055 | 0.851 | 15.58x | 0.055 | 0.851 | 15.58x |
| mann_whitney_n10000 | 0.683 | 2.797 | 4.09x | 0.683 | 2.797 | 4.09x |
| chi_square_n10000 | 0.001 | 0.340 | 244.82x | 0.001 | 0.340 | 244.82x |
| fligner_n10000 | 1.421 | 3.204 | 2.25x | 1.510 | 3.204 | 2.12x |
| anderson_ksamp_n10000 | 2.058 | 3.961 | 1.93x | 2.189 | 3.961 | 1.81x |
| spearman_matrix_n10000 | 2.140 | 4.706 | 2.20x | 2.203 | 4.705 | 2.14x |
| pointbiserial_n10000 | 0.101 | 0.624 | 6.18x | 0.101 | 0.624 | 6.18x |
| welch_t_n100000 | 0.519 | 1.213 | 2.34x | 0.519 | 1.213 | 2.34x |
| mann_whitney_n100000 | 7.691 | 27.951 | 3.63x | 7.691 | 27.949 | 3.63x |
| chi_square_n100000 | 0.014 | 0.360 | 25.82x | 0.014 | 0.360 | 25.87x |
| fligner_n100000 | 15.008 | 32.137 | 2.14x | 15.585 | 32.133 | 2.06x |
| anderson_ksamp_n100000 | 15.783 | 43.041 | 2.73x | 16.215 | 43.036 | 2.65x |
| spearman_matrix_n100000 | 18.509 | 51.266 | 2.77x | 19.057 | 51.262 | 2.69x |
| pointbiserial_n100000 | 1.304 | 1.372 | 1.05x | 1.319 | 5.478 | 4.15x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-survival-family

```text
Python: {'lifelines': '0.30.3', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| logrank_wilcoxon_weighted_1000 | 0.026 | 13.675 | 524.63x | 0.026 | 13.671 | 524.53x |
| logrank_fleming_harrington_1000 | 0.034 | 20.574 | 596.36x | 0.034 | 20.565 | 596.17x |
| multigroup_1000 | 0.113 | 27.742 | 245.50x | 0.113 | 27.738 | 245.49x |
| pairwise_1000 | 0.300 | 143.684 | 479.11x | 0.300 | 143.672 | 479.09x |
| rmst_1000 | 0.088 | 1256.717 | 14325.99x | 0.088 | 1256.596 | 14325.28x |
| fixed_point_1000 | 0.037 | 14.822 | 405.90x | 0.037 | 14.822 | 405.91x |
| concordance_1000 | 0.049 | 8.158 | 166.43x | 0.049 | 8.158 | 166.44x |
| logrank_wilcoxon_weighted_10000 | 0.348 | 15.280 | 43.92x | 0.348 | 15.279 | 43.92x |
| logrank_fleming_harrington_10000 | 0.431 | 24.272 | 56.25x | 0.431 | 24.269 | 56.25x |
| multigroup_10000 | 2.465 | 39.730 | 16.12x | 2.468 | 39.728 | 16.10x |
| pairwise_10000 | 4.777 | 161.137 | 33.73x | 4.777 | 161.132 | 33.73x |
| rmst_10000 | 1.812 | 1344.387 | 741.86x | 1.856 | 1344.317 | 724.17x |
| fixed_point_10000 | 0.422 | 17.064 | 40.44x | 0.422 | 17.064 | 40.44x |
| concordance_10000 | 2.359 | 98.879 | 41.92x | 2.359 | 98.876 | 41.92x |
| logrank_wilcoxon_weighted_100000 | 4.374 | 23.583 | 5.39x | 4.506 | 23.581 | 5.23x |
| logrank_fleming_harrington_100000 | 4.323 | 37.433 | 8.66x | 4.409 | 37.431 | 8.49x |
| multigroup_100000 | 11.430 | 52.621 | 4.60x | 11.620 | 52.536 | 4.52x |
| pairwise_100000 | 45.802 | 241.317 | 5.27x | 47.400 | 241.177 | 5.09x |
| rmst_100000 | 9.215 | 495.552 | 53.78x | 9.345 | 495.499 | 53.02x |
| fixed_point_100000 | 4.772 | 31.067 | 6.51x | 4.929 | 31.063 | 6.30x |
| concordance_100000 | 29.722 | 808.818 | 27.21x | 30.035 | 808.751 | 26.93x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-survival-parametric

```text
Python: {'lifelines': '0.30.3', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| weibull_1000 | 3.231 | 71.801 | 22.23x | 3.230 | 71.792 | 22.23x |
| loglogistic_left_1000 | 8.621 | 100.766 | 11.69x | 8.622 | 100.754 | 11.69x |
| lognormal_interval_1000 | 3.146 | 186.385 | 59.25x | 3.145 | 186.369 | 59.25x |
| generalized_gamma_1000 | 12.572 | 827.465 | 65.82x | 12.616 | 827.406 | 65.58x |
| weibull_aft_1000 | 6.922 | 129.597 | 18.72x | 6.923 | 129.590 | 18.72x |
| lognormal_aft_ridge_robust_1000 | 8.980 | 4579.298 | 509.94x | 8.982 | 4578.902 | 509.77x |
| loglogistic_aft_interval_1000 | 9.643 | 204.076 | 21.16x | 9.647 | 204.063 | 21.15x |
| breslow_fleming_harrington_1000 | 0.255 | 6.655 | 26.13x | 0.255 | 6.654 | 26.13x |
| kaplan_meier_left_1000 | 0.087 | 7.834 | 89.91x | 0.087 | 7.833 | 89.90x |
| weibull_10000 | 32.700 | 85.266 | 2.61x | 32.697 | 85.254 | 2.61x |
| loglogistic_left_10000 | 97.214 | 175.414 | 1.80x | 97.209 | 175.402 | 1.80x |
| lognormal_interval_10000 | 29.017 | 331.562 | 11.43x | 29.015 | 331.527 | 11.43x |
| generalized_gamma_10000 | 100.989 | 2046.737 | 20.27x | 100.979 | 2046.583 | 20.27x |
| weibull_aft_10000 | 70.012 | 151.080 | 2.16x | 70.019 | 151.058 | 2.16x |
| lognormal_aft_ridge_robust_10000 | 126.433 | 44342.710 | 350.72x | 126.436 | 44339.378 | 350.69x |
| loglogistic_aft_interval_10000 | 87.784 | 275.768 | 3.14x | 87.790 | 275.744 | 3.14x |
| breslow_fleming_harrington_10000 | 2.533 | 8.402 | 3.32x | 2.533 | 8.402 | 3.32x |
| kaplan_meier_left_10000 | 0.951 | 9.732 | 10.24x | 0.951 | 9.731 | 10.24x |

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
| var_n1000 | 0.046 | 2.620 | 57.43x | 0.046 | 2.620 | 57.44x |
| var_n10000 | 0.535 | 16.424 | 30.71x | 0.538 | 16.424 | 30.55x |
| var_n100000 | 4.445 | 198.284 | 44.61x | 4.656 | 422.181 | 90.67x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

## Classes selected, and not reached tonight

The run stops starting them when the time left cannot hold one, so these were carried to the next run rather than measured badly or killed mid-flight. They are asked for first tomorrow whether or not anything else changes.

- `ClassificationReportBenchmarks`
- `ClassifierCurveBenchmarks`
- `DecompositionWidthBenchmarks`
- `FilteredVectorSearchBenchmarks`
- `GlmNegativeBinomialBenchmarks`
- `HouseholderQrBenchmarks`
- `KolmogorovDurbinBenchmarks`
- `LeastSquaresRoutingBenchmarks`
- `MultiClassRocAucBenchmarks`
- `MultilabelConfusionMatrixBenchmarks`
- `PartitionValidityBenchmarks`
- `RankingMetricsBenchmarks`
- `VectorStoreChurnBenchmarks`

## Comparisons selected, and not reached tonight

The run stops starting them when the time left cannot hold one, so these were carried to the next run rather than measured badly or killed mid-flight. They are asked for first tomorrow whether or not anything else changes.

- `survival-aalen`

## Asked for last

Each was cut at its phase's stop, tonight or on an earlier night and not run since, or left unsettled by a step that died. They are asked for after everything else, so one that does not fit the window takes only what the rest leave.

- `CosineTopKSelectionBenchmarks`
- `TiledCosineTopKBenchmarks`
- `TiledMinHashSignaturesBenchmarks`
- `TiledSparseDenseProductBenchmarks`

## Ratios that moved

Read against `bench/nightly/ratios.csv` by `tools/nightly_series.py`, under the thresholds that script sets. A ratio moves when either side of it does: read its baseline before calling a movement a regression.

**New tonight: 1.** Each of these had not moved on its previous reading.

| class | parameters | method | kind | tonight | against | change | threshold |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| `BitParallelEditDistanceBenchmarks` | Texts=200000, TextLength=256, Device=CPUAc(...) GPU) [26] | `GpuFromHost` | step | 1.35 | 0.99 | +36% | 30% |

**Still away from their median: 39.** These moved on an earlier run, and their median has not caught up yet.

| class | parameters | method | kind | tonight | against | change | threshold |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| `MetricsIncumbentBenchmarks` | Samples=1000000, Request=AccuracyAlone | `MlNet` | drift | 1655.48 | 890.42 | +102% | 20% |
| `FuzzIncumbentBenchmarks` | Operation=PartialRatio | `FuzzySharp` | step | 0.79 | 13.64 | -94% | 30% |
| `FuzzIncumbentBenchmarks` | Operation=TokenSetRatio | `FuzzySharp` | step | 0.43 | 2.14 | -80% | 30% |
| `FuzzIncumbentBenchmarks` | Operation=WRatio | `FuzzySharp` | step | 0.84 | 4.11 | -80% | 30% |
| `MetricsIncumbentBenchmarks` | Samples=100000, Request=AccuracyAlone | `MlNet` | drift | 2833.11 | 2232.53 | +74% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `MetaNumerics_StudentT` | drift | 3.207 | 2.981 | +64% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `MetaNumerics_OneWayAnova` | drift | 4.8 | 4.478 | +63% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `Lodestar_KolmogorovSmirnov` | drift | 26.135 | 24.354 | +61% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `MetaNumerics_KolmogorovSmirnov` | drift | 38.721 | 36.046 | +55% | 20% |
| `VarianceAndFitBenchmarks` | GroupSize=10000 | `Lodestar_ClopperPearson` | drift | 0.03 | 0.029 | +55% | 20% |
| `VarianceAndFitBenchmarks` | GroupSize=10000 | `Accord_Levene` | drift | 3.6 | 3.445 | +53% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `MetaNumerics_KruskalWallis` | drift | 64.4 | 59.777 | +53% | 20% |
| `FuzzIncumbentBenchmarks` | Operation=Ratio | `FuzzySharp` | step | 0.97 | 2.03 | -52% | 30% |
| `KMeansFitIncumbentBenchmarks` | Shape=50000x8x32 | `MetaNumerics_Fit` | drift | 27.97 | 18.12 | +51% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `Lodestar_FisherExact` | drift | 0.008 | 0.006 | +50% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `MetaNumerics_MannWhitney` | drift | 37.211 | 35.035 | +49% | 20% |
| `VarianceAndFitBenchmarks` | GroupSize=10000 | `Lodestar_AndersonDarling` | drift | 3.881 | 3.705 | +47% | 20% |
| `MetricsIncumbentBenchmarks` | Samples=1000000, Request=Bundle | `MlNet` | drift | 1.61 | 1.26 | +47% | 20% |
| `KMeansFitIncumbentBenchmarks` | Shape=10000x16x16 | `MetaNumerics_Fit` | drift | 15.32 | 11.25 | +46% | 20% |
| `MetricsIncumbentBenchmarks` | Samples=100000, Request=Bundle | `MlNet` | drift | 3.43 | 3.36 | +42% | 20% |
| `VarianceAndFitBenchmarks` | GroupSize=10000 | `Accord_Binomial` | drift | 2.37 | 2.135 | +40% | 20% |
| `StatsBenchmarks` | SampleSize=10000 | `LodestarMannWhitney` | drift | 12.539 | 12.97 | -34% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=100 | `Lodestar_ChiSquare` | drift | 0.02 | 0.03 | -33% | 20% |
| `VarianceAndFitBenchmarks` | GroupSize=10000 | `Lodestar_Binomial` | drift | 0.003 | 0.003 | +33% | 20% |
| `VarianceAndFitBenchmarks` | GroupSize=100 | `Lodestar_ClopperPearson` | drift | 1.59 | 1.51 | +30% | 20% |
| `CorrelationBenchmarks` | PairCount=10000 | `Lodestar_Spearman` | drift | 13.38 | 13.67 | -30% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=10000 | `MetaNumerics_FisherExact` | drift | 0.028 | 0.024 | +29% | 20% |
| `KMeansFitIncumbentBenchmarks` | Shape=10000x2x8 | `NumFlat_Fit` | drift | 6 | 4.74 | +27% | 20% |
| `StatsBenchmarks` | SampleSize=100 | `AccordChiSquare` | drift | 0.03 | 0.04 | -25% | 20% |
| `EncoderIncumbentBenchmarks` | Job=ShortRun, InvocationCount=Default, IterationCount=3, RunStrategy=Default, UnrollFactor=16, WarmupCount=3, RowCount=20000 | `Lodestar_Impute` | drift | 0.12 | 0.12 | -25% | 20% |
| `VarianceAndFitBenchmarks` | GroupSize=100 | `Accord_Binomial` | drift | 1.66 | 1.32 | +24% | 20% |
| `CorrelationBenchmarks` | PairCount=10000 | `MetaNumerics_Pearson` | drift | 0.67 | 0.62 | +24% | 20% |
| `DbscanDimensionBenchmarks` | Shape=10000x8x8 | `NumFlat_Fit` | drift | 14.63 | 14.96 | -23% | 20% |
| `VarianceAndFitBenchmarks` | GroupSize=100 | `Lodestar_Binomial` | drift | 0.3 | 0.27 | +22% | 20% |
| `FuzzCodePointBenchmarks` | — | `TokenSortRatio_EmojiWords` | drift | 0.332 | 0.343 | -22% | 20% |
| `CorrelationBenchmarks` | PairCount=100 | `MetaNumerics_Spearman` | drift | 3.8 | 4 | -21% | 20% |
| `MetaNumericsStatsBenchmarks` | SampleSize=100 | `Lodestar_KruskalWallis` | drift | 1.46 | 1.68 | -21% | 20% |
| `KMeansFitIncumbentBenchmarks` | Shape=10000x2x8 | `MetaNumerics_Fit` | drift | 3.89 | 2.86 | +21% | 20% |
| `DbscanIncumbentBenchmarks` | Shape=20000x2x10 | `Dbscan_CalculateClusters` | drift | 22.35 | 21.64 | -21% | 20% |
