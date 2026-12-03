# Nightly benchmark run

<!-- nightly-baseline: 795653b2c9ba3880d7919d7a659f77ca59d39980 -->
<!-- nightly-owed: AddedTokenScanBenchmarks AgglomerativeIncumbentBenchmarks ArtifactLoadOnlyBenchmarks ArtifactTimeBenchmarks AsyncArtifactBenchmarks BatchEmbeddingBenchmarks BertNormalizerBenchmarks BkTreeBenchmarks BkTreeNearestBenchmarks BlockedTableBenchmarks BpeBenchmarks BpeScalingBenchmarks BpeWordCacheBenchmarks BucketRouteDiagnostics CdistCutoffBenchmarks CdistIncumbentBenchmarks ClassificationReportBenchmarks ClassifierCurveBenchmarks ClusteringAgreementBenchmarks CorrelationBenchmarks DamerauLevenshteinBenchmarks DbscanDimensionBenchmarks DbscanIncumbentBenchmarks DecompositionBenchmarks DecompositionWidthBenchmarks DistributionIncumbentBenchmarks DistributionTailBenchmarks DoubleMetaphoneBenchmarks EmbeddingSearchBenchmarks EmbeddingSearchHelpersBenchmarks EncoderIncumbentBenchmarks FilteredVectorSearchBenchmarks FuzzBenchmarks FuzzCodePointBenchmarks FuzzIncumbentBenchmarks GlmBenchmarks GlmNegativeBinomialBenchmarks GlmOffsetBenchmarks GlmPoissonBenchmarks GlsBenchmarks HacClusterBenchmarks HouseholderQrBenchmarks IndelBenchmarks IndelCodePointBenchmarks IndelPatternBenchmarks KMeansFitIncumbentBenchmarks KMeansLloydIncumbentBenchmarks KolmogorovDurbinBenchmarks KsAutoBenchmarks KsExactTableBenchmarks LcsGateBenchmarks LeastSquaresRoutingBenchmarks LevenshteinBenchmarks LevenshteinCodePointBenchmarks LevenshteinIncumbentBenchmarks MannWhitneyExactBenchmarks ManyLabelsMetricsBenchmarks MathNetInteropBenchmarks MetaNumericsPcaBenchmarks MetaNumericsStatsBenchmarks MetricsBenchmarks MetricsIncumbentBenchmarks MultiClassRocAucBenchmarks MultilabelConfusionMatrixBenchmarks MultinomialLogitBenchmarks MyersGateBenchmarks OlsBenchmarks OsaBenchmarks PartialFitBenchmarks PartialRatioLongNeedleBenchmarks PartitionValidityBenchmarks PersistenceBenchmarks PrecompiledNormalizerBenchmarks PrincipalComponentVarianceBenchmarks ProcessExtractBenchmarks QgramBenchmarks QuantileBenchmarks RankTestBenchmarks RankingMetricsBenchmarks RatcliffObershelpBenchmarks RegressionMetricsBenchmarks RobustCovarianceBenchmarks RobustScalerSparseBenchmarks ScalerIncumbentBenchmarks SentencePieceBpeLineageBenchmarks SerialCorrelationBenchmarks SilhouetteBenchmarks SmallArtifactBenchmarks SplitterIncumbentBenchmarks StationarityBenchmarks StatsBenchmarks StopWordBenchmarks TextRankBenchmarks TiledCosineTopKBenchmarks TiledMinHashSignaturesBenchmarks TiledSparseDenseProductBenchmarks TokenizerIncumbentBenchmarks TopKAccuracyBenchmarks TransformerIncumbentBenchmarks VarianceAndFitBenchmarks VectorAutoregressionBenchmarks VectorStoreChurnBenchmarks VectorizerIncumbentBenchmarks WeightedLeastSquaresBenchmarks cdist indel metrics persistence splitters stats transformers -->
<!-- nightly-cut: TiledCosineTopKBenchmarks TiledMinHashSignaturesBenchmarks TiledSparseDenseProductBenchmarks -->

> **Generated. Do not edit.** Produced by `.github/workflows/bench-nightly.yml`; every edit is
> overwritten by the next run. The curated figures, measured on a named machine, are in
> [performance](performance.md). The last known reading for a method quiet tonight is in
> [benchmark_latest](benchmark_latest.md).

**Read the ratios, not the means.** These run on a GitHub hosted runner: a shared VM whose
hardware differs from night to night and whose neighbours are unknown. An absolute figure here
is not comparable to the performance page, and not reliably comparable to yesterday's. A ratio
against a baseline measured in the same run, on the same VM, in the same minute, is.

## This run

- Commit: `795653b2c9ba3880d7919d7a659f77ca59d39980`
- Previous run: `795653b2c9ba3880d7919d7a659f77ca59d39980`
- Runner: Linux / X64 (GitHub hosted)

## Classes re-run

Selected by `tools/select_benchmarks.py` from the sources that changed since the previous run, and what earlier nights owed:

- `VectorMathBenchmarks`
- `VectorizerBenchmarks`
- `TokenPatternBenchmarks`
- `SimilaritySketchBenchmarks`
- `Bm25Benchmarks`
- `CoxBenchmarks`
- `SurvivalBenchmarks`
- `CosineTopKSelectionBenchmarks`
- `BitParallelEditDistanceBenchmarks`
- `ChainedProductBenchmarks`

### Lodestar.Gpu.Benchmarks.BitParallelEditDistanceBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Xeon 6975P-C, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | Texts  | TextLength | Device               | Mean       | Error       | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------ |------- |----------- |--------------------- |-----------:|------------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **CpuBaseline** | **10000**  | **32**         | **CPUAc(...) GPU) [26]** |   **2.160 ms** |   **0.1243 ms** | **0.0068 ms** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |        **4 B** |        **1.00** |
| GpuResident | 10000  | 32         | CPUAc(...) GPU) [26] |   4.967 ms |   7.9284 ms | 0.4346 ms |  2.30 |    0.17 |        - |        - |        - |    42832 B |   10,708.00 |
| GpuFromHost | 10000  | 32         | CPUAc(...) GPU) [26] |   5.635 ms |   7.0377 ms | 0.3858 ms |  2.61 |    0.15 |  93.7500 |  93.7500 |  93.7500 |   471059 B |  117,764.75 |
|             |        |            |                      |            |             |           |       |         |          |          |          |            |             |
| **CpuBaseline** | **10000**  | **256**        | **CPUAc(...) GPU) [26]** |  **10.315 ms** |   **0.3209 ms** | **0.0176 ms** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |       **16 B** |        **1.00** |
| GpuResident | 10000  | 256        | CPUAc(...) GPU) [26] |   8.175 ms |   0.5400 ms | 0.0296 ms |  0.79 |    0.00 |        - |        - |        - |    42825 B |    2,676.56 |
| GpuFromHost | 10000  | 256        | CPUAc(...) GPU) [26] |  10.425 ms |  11.5212 ms | 0.6315 ms |  1.01 |    0.05 | 328.1250 | 328.1250 | 328.1250 |  2711059 B |  169,441.19 |
|             |        |            |                      |            |             |           |       |         |          |          |          |            |             |
| **CpuBaseline** | **200000** | **32**         | **CPUAc(...) GPU) [26]** |  **43.859 ms** |   **1.8956 ms** | **0.1039 ms** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |       **61 B** |        **1.00** |
| GpuResident | 200000 | 32         | CPUAc(...) GPU) [26] |  50.450 ms |  16.4006 ms | 0.8990 ms |  1.15 |    0.02 |        - |        - |        - |   802830 B |   13,161.15 |
| GpuFromHost | 200000 | 32         | CPUAc(...) GPU) [26] |  64.065 ms | 174.7573 ms | 9.5790 ms |  1.46 |    0.19 | 375.0000 | 375.0000 | 375.0000 |  8072005 B |  132,327.95 |
|             |        |            |                      |            |             |           |       |         |          |          |          |            |             |
| **CpuBaseline** | **200000** | **256**        | **CPUAc(...) GPU) [26]** | **206.609 ms** |   **3.4496 ms** | **0.1891 ms** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |      **341 B** |        **1.00** |
| GpuResident | 200000 | 256        | CPUAc(...) GPU) [26] | 126.563 ms |  50.6129 ms | 2.7743 ms |  0.61 |    0.01 |        - |        - |        - |   803080 B |    2,355.07 |
| GpuFromHost | 200000 | 256        | CPUAc(...) GPU) [26] | 204.171 ms |  66.5773 ms | 3.6493 ms |  0.99 |    0.02 | 333.3333 | 333.3333 | 333.3333 | 52871293 B |  155,047.78 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Gpu.Benchmarks.ChainedProductBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Xeon 6975P-C, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method       | Rows  | Width | Device               | Mean          | Error         | StdDev      | Ratio | RatioSD | Gen0       | Gen1       | Gen2       | Allocated | Alloc Ratio |
|------------- |------ |------ |--------------------- |--------------:|--------------:|------------:|------:|--------:|-----------:|-----------:|-----------:|----------:|------------:|
| **RoundTripped** | **2000**  | **32**    | **CPUAc(...) GPU) [26]** |  **1,392.122 ms** |   **734.2612 ms** |  **40.2473 ms** | **1.001** |    **0.04** |          **-** |          **-** |          **-** |   **7.32 MB** |        **1.00** |
| Chained      | 2000  | 32    | CPUAc(...) GPU) [26] |  1,532.755 ms |   684.9100 ms |  37.5422 ms | 1.102 |    0.04 |          - |          - |          - |   5.36 MB |        0.73 |
| CpuBaseline  | 2000  | 32    | CPUAc(...) GPU) [26] |      1.094 ms |     0.4335 ms |   0.0238 ms | 0.001 |    0.00 |   287.1094 |   287.1094 |   287.1094 |   1.47 MB |        0.20 |
|              |       |       |                      |               |               |             |       |         |            |            |            |           |             |
| **RoundTripped** | **2000**  | **128**   | **CPUAc(...) GPU) [26]** |  **5,935.320 ms** | **2,525.9462 ms** | **138.4556 ms** | **1.000** |    **0.03** |  **1000.0000** |  **1000.0000** |  **1000.0000** |  **38.32 MB** |        **1.00** |
| Chained      | 2000  | 128   | CPUAc(...) GPU) [26] |  5,439.329 ms | 1,606.4407 ms |  88.0544 ms | 0.917 |    0.02 |  1000.0000 |  1000.0000 |  1000.0000 |  35.38 MB |        0.92 |
| CpuBaseline  | 2000  | 128   | CPUAc(...) GPU) [26] |      4.940 ms |     0.2338 ms |   0.0128 ms | 0.001 |    0.00 |   492.1875 |   492.1875 |   492.1875 |   5.86 MB |        0.15 |
|              |       |       |                      |               |               |             |       |         |            |            |            |           |             |
| **RoundTripped** | **20000** | **32**    | **CPUAc(...) GPU) [26]** |  **5,544.151 ms** | **1,327.9236 ms** |  **72.7880 ms** | **1.000** |    **0.02** |  **1000.0000** |  **1000.0000** |  **1000.0000** |  **44.09 MB** |        **1.00** |
| Chained      | 20000 | 32    | CPUAc(...) GPU) [26] |  5,778.502 ms | 2,963.3883 ms | 162.4333 ms | 1.042 |    0.03 |  1000.0000 |  1000.0000 |  1000.0000 |  42.14 MB |        0.96 |
| CpuBaseline  | 20000 | 32    | CPUAc(...) GPU) [26] |      4.679 ms |     4.6467 ms |   0.2547 ms | 0.001 |    0.00 |   375.0000 |   375.0000 |   375.0000 |   5.86 MB |        0.13 |
|              |       |       |                      |               |               |             |       |         |            |            |            |           |             |
| **RoundTripped** | **20000** | **128**   | **CPUAc(...) GPU) [26]** | **23,651.395 ms** |   **700.4582 ms** |  **38.3945 ms** | **1.000** |    **0.00** | **12000.0000** | **12000.0000** | **12000.0000** | **388.85 MB** |        **1.00** |
| Chained      | 20000 | 128   | CPUAc(...) GPU) [26] | 23,319.992 ms | 8,779.3623 ms | 481.2265 ms | 0.986 |    0.02 | 16000.0000 | 16000.0000 | 16000.0000 | 385.01 MB |        0.99 |
| CpuBaseline  | 20000 | 128   | CPUAc(...) GPU) [26] |     16.884 ms |     3.9881 ms |   0.2186 ms | 0.001 |    0.00 |   312.5000 |   312.5000 |   312.5000 |  23.44 MB |        0.06 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Gpu.Benchmarks.CosineTopKSelectionBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Xeon 6975P-C, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method       | Documents | K    | Device               | Mean           | Error          | StdDev        | Ratio    | RatioSD | Allocated   | Alloc Ratio |
|------------- |---------- |----- |--------------------- |---------------:|---------------:|--------------:|---------:|--------:|------------:|------------:|
| **SimdBaseline** | **10000**     | **10**   | **CPUAc(...) GPU) [26]** |       **8.609 ms** |      **0.5278 ms** |     **0.0289 ms** |     **1.00** |    **0.00** |    **26.02 KB** |        **1.00** |
| GpuResident  | 10000     | 10   | CPUAc(...) GPU) [26] |  20,396.852 ms | 14,401.9322 ms |   789.4185 ms | 2,369.18 |   79.71 |  1518.85 KB |       58.38 |
|              |           |      |                      |                |                |               |          |         |             |             |
| **SimdBaseline** | **10000**     | **100**  | **CPUAc(...) GPU) [26]** |       **9.380 ms** |      **0.7537 ms** |     **0.0413 ms** |     **1.00** |    **0.01** |    **37.27 KB** |        **1.00** |
| GpuResident  | 10000     | 100  | CPUAc(...) GPU) [26] |  20,059.345 ms |  4,146.4465 ms |   227.2807 ms | 2,138.66 |   22.51 |   1540.7 KB |       41.34 |
|              |           |      |                      |                |                |               |          |         |             |             |
| **SimdBaseline** | **10000**     | **1000** | **CPUAc(...) GPU) [26]** |      **13.251 ms** |      **0.9240 ms** |     **0.0506 ms** |     **1.00** |    **0.00** |   **149.77 KB** |        **1.00** |
| GpuResident  | 10000     | 1000 | CPUAc(...) GPU) [26] |  23,625.010 ms |    941.6782 ms |    51.6166 ms | 1,782.92 |    6.79 |  1766.63 KB |       11.80 |
|              |           |      |                      |                |                |               |          |         |             |             |
| **SimdBaseline** | **100000**    | **10**   | **CPUAc(...) GPU) [26]** |     **199.462 ms** |     **28.4835 ms** |     **1.5613 ms** |     **1.00** |    **0.01** |    **26.33 KB** |        **1.00** |
| GpuResident  | 100000    | 10   | CPUAc(...) GPU) [26] | 196,293.782 ms | 52,073.4540 ms | 2,854.3217 ms |   984.15 |   14.08 | 39278.26 KB |    1,491.60 |
|              |           |      |                      |                |                |               |          |         |             |             |
| **SimdBaseline** | **100000**    | **100**  | **CPUAc(...) GPU) [26]** |     **166.264 ms** |     **40.4237 ms** |     **2.2158 ms** |     **1.00** |    **0.02** |    **37.58 KB** |        **1.00** |
| GpuResident  | 100000    | 100  | CPUAc(...) GPU) [26] | 194,519.492 ms |  6,384.7102 ms |   349.9675 ms | 1,170.08 |   13.60 | 39300.76 KB |    1,045.71 |
|              |           |      |                      |                |                |               |          |         |             |             |
| **SimdBaseline** | **100000**    | **1000** | **CPUAc(...) GPU) [26]** |     **174.416 ms** |    **118.4197 ms** |     **6.4910 ms** |     **1.00** |    **0.05** |   **150.08 KB** |        **1.00** |
| GpuResident  | 100000    | 1000 | CPUAc(...) GPU) [26] | 197,574.163 ms | 54,665.4806 ms | 2,996.3995 ms | 1,133.80 |   38.77 | 39525.76 KB |      263.36 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Survival.Benchmarks.CoxBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Xeon 6975P-C, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | SampleSize | Covariates | Mean        | Error     | StdDev   | Gen0     | Gen1     | Gen2     | Allocated  |
|------- |----------- |----------- |------------:|----------:|---------:|---------:|---------:|---------:|-----------:|
| **Fit**    | **1000**       | **2**          |    **337.9 μs** |   **5.20 μs** |  **0.28 μs** |   **1.4648** |        **-** |        **-** |  **140.32 KB** |
| **Fit**    | **1000**       | **8**          |  **1,428.3 μs** |  **18.00 μs** |  **0.99 μs** |   **1.9531** |        **-** |        **-** |  **201.32 KB** |
| **Fit**    | **10000**      | **2**          |  **3,981.7 μs** | **200.77 μs** | **11.01 μs** | **164.0625** | **164.0625** | **164.0625** | **1248.62 KB** |
| **Fit**    | **10000**      | **8**          | **12,712.5 μs** | **737.26 μs** | **40.41 μs** | **250.0000** | **250.0000** | **250.0000** | **1738.11 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Survival.Benchmarks.SurvivalBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Xeon 6975P-C, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method              | SampleSize | DistinctPercent | Mean         | Error        | StdDev     | Ratio | RatioSD | Gen0      | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|-------------------- |----------- |---------------- |-------------:|-------------:|-----------:|------:|--------:|----------:|---------:|---------:|-----------:|------------:|
| **KaplanMeierEstimate** | **1000**       | **4**               |     **12.97 μs** |     **0.167 μs** |   **0.009 μs** |  **1.00** |    **0.00** |    **0.1831** |        **-** |        **-** |   **15.98 KB** |        **1.00** |
| NelsonAalenEstimate | 1000       | 4               |     11.61 μs |     1.331 μs |   0.073 μs |  0.90 |    0.00 |    0.1831 |        - |        - |   15.27 KB |        0.96 |
| LogRankTest         | 1000       | 4               |     16.51 μs |     1.404 μs |   0.077 μs |  1.27 |    0.01 |    0.3052 |        - |        - |    26.8 KB |        1.68 |
|                     |            |                 |              |              |            |       |         |           |          |          |            |             |
| **KaplanMeierEstimate** | **1000**       | **100**             |     **48.98 μs** |     **3.165 μs** |   **0.173 μs** |  **1.00** |    **0.00** |    **0.8545** |   **0.0610** |        **-** |      **72 KB** |        **1.00** |
| NelsonAalenEstimate | 1000       | 100             |     20.30 μs |     0.562 μs |   0.031 μs |  0.41 |    0.00 |    0.7324 |   0.0916 |        - |    62.2 KB |        0.86 |
| LogRankTest         | 1000       | 100             |     33.81 μs |     2.838 μs |   0.156 μs |  0.69 |    0.00 |    0.5493 |   0.0610 |        - |   49.54 KB |        0.69 |
|                     |            |                 |              |              |            |       |         |           |          |          |            |             |
| **KaplanMeierEstimate** | **100000**     | **4**               |  **6,531.50 μs** |    **22.759 μs** |   **1.247 μs** |  **1.00** |    **0.00** |  **320.3125** | **320.3125** | **320.3125** | **1517.93 KB** |        **1.00** |
| NelsonAalenEstimate | 100000     | 4               |  6,370.55 μs |   349.166 μs |  19.139 μs |  0.98 |    0.00 |  320.3125 | 320.3125 | 320.3125 | 1455.34 KB |        0.96 |
| LogRankTest         | 100000     | 4               |  7,424.40 μs | 1,118.692 μs |  61.319 μs |  1.14 |    0.01 |  500.0000 | 500.0000 | 500.0000 | 2598.79 KB |        1.71 |
|                     |            |                 |              |              |            |       |         |           |          |          |            |             |
| **KaplanMeierEstimate** | **100000**     | **100**             | **11,715.85 μs** | **2,823.451 μs** | **154.763 μs** |  **1.00** |    **0.02** | **1000.0000** | **984.3750** | **968.7500** | **6650.01 KB** |        **1.00** |
| NelsonAalenEstimate | 100000     | 100             |  9,878.46 μs |   264.146 μs |  14.479 μs |  0.84 |    0.01 |  687.5000 | 671.8750 | 656.2500 | 5660.22 KB |        0.85 |
| LogRankTest         | 100000     | 100             | 11,106.19 μs |   944.181 μs |  51.754 μs |  0.95 |    0.01 |  546.8750 | 546.8750 | 546.8750 | 4916.38 KB |        0.74 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.Bm25Benchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Xeon 6975P-C, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                 | Documents | Mean          | Error          | StdDev        | Ratio    | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|----------------------- |---------- |--------------:|---------------:|--------------:|---------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| **LodestarQuery**          | **1000**      |      **1.673 μs** |      **0.1073 μs** |     **0.0059 μs** |     **1.00** |    **0.00** |    **0.0038** |         **-** |         **-** |      **424 B** |        **1.00** |
| LodestarQueryMultiTerm | 1000      |      2.047 μs |      0.1093 μs |     0.0060 μs |     1.22 |    0.00 |    0.0038 |         - |         - |      424 B |        1.00 |
| LuceneQuery            | 1000      |      2.373 μs |      0.1557 μs |     0.0085 μs |     1.42 |    0.01 |    0.0610 |         - |         - |     5264 B |       12.42 |
| LodestarFromText       | 1000      |  2,911.388 μs |    348.2213 μs |    19.0872 μs | 1,740.51 |   11.22 |  882.8125 |  882.8125 |  882.8125 |  3722829 B |    8,780.26 |
| LuceneFromText         | 1000      |  5,369.840 μs |    214.7030 μs |    11.7686 μs | 3,210.25 |   11.53 |   15.6250 |    7.8125 |         - |  1375059 B |    3,243.06 |
|                        |           |               |                |               |          |         |           |           |           |            |             |
| **LodestarQuery**          | **20000**     |     **22.437 μs** |      **0.4617 μs** |     **0.0253 μs** |     **1.00** |    **0.00** |         **-** |         **-** |         **-** |      **424 B** |        **1.00** |
| LodestarQueryMultiTerm | 20000     |     30.581 μs |      1.7000 μs |     0.0932 μs |     1.36 |    0.00 |         - |         - |         - |      424 B |        1.00 |
| LuceneQuery            | 20000     |     12.479 μs |      0.3849 μs |     0.0211 μs |     0.56 |    0.00 |    0.0916 |         - |         - |     8648 B |       20.40 |
| LodestarFromText       | 20000     | 59,242.382 μs |  4,358.6703 μs |   238.9134 μs | 2,640.34 |    9.58 | 1666.6667 | 1666.6667 | 1666.6667 | 61662630 B |  145,430.73 |
| LuceneFromText         | 20000     | 85,136.894 μs | 68,216.5101 μs | 3,739.1771 μs | 3,794.42 |  144.37 |         - |         - |         - | 22418053 B |   52,872.77 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.SimilaritySketchBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Xeon 6975P-C, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method               | Documents | Permutations | Mean       | Error      | StdDev    | Ratio | Gen0      | Gen1      | Gen2     | Allocated    | Alloc Ratio |
|--------------------- |---------- |------------- |-----------:|-----------:|----------:|------:|----------:|----------:|---------:|-------------:|------------:|
| **ExactPairwise**        | **500**       | **64**           |  **45.095 ms** |  **2.5675 ms** | **0.1407 ms** |  **1.00** |   **83.3333** |         **-** |        **-** |    **8152.4 KB** |        **1.00** |
| SketchThenVerify     | 500       | 64           |   7.160 ms |  0.4361 ms | 0.0239 ms |  0.16 |   85.9375 |   85.9375 |  85.9375 |   2533.15 KB |        0.31 |
| SignaturesOnly       | 500       | 64           |   5.814 ms |  0.3358 ms | 0.0184 ms |  0.13 |         - |         - |        - |    304.73 KB |        0.04 |
| AffineSignaturesOnly | 500       | 64           |   4.391 ms |  0.3100 ms | 0.0170 ms |  0.10 |         - |         - |        - |    305.28 KB |        0.04 |
| FingerprintsOnly     | 500       | 64           |   7.460 ms |  0.1732 ms | 0.0095 ms |  0.17 |         - |         - |        - |    429.69 KB |        0.05 |
|                      |           |              |            |            |           |       |           |           |          |              |             |
| **ExactPairwise**        | **500**       | **128**          |  **45.146 ms** |  **3.6951 ms** | **0.2025 ms** |  **1.00** |   **83.3333** |         **-** |        **-** |    **8152.4 KB** |        **1.00** |
| SketchThenVerify     | 500       | 128          |   9.602 ms |  0.5684 ms | 0.0312 ms |  0.21 |  218.7500 |  218.7500 | 218.7500 |   4578.87 KB |        0.56 |
| SignaturesOnly       | 500       | 128          |   7.155 ms |  0.4853 ms | 0.0266 ms |  0.16 |         - |         - |        - |    429.73 KB |        0.05 |
| AffineSignaturesOnly | 500       | 128          |   4.563 ms |  0.5803 ms | 0.0318 ms |  0.10 |         - |         - |        - |    430.78 KB |        0.05 |
| FingerprintsOnly     | 500       | 128          |   7.483 ms |  0.5805 ms | 0.0318 ms |  0.17 |         - |         - |        - |    429.69 KB |        0.05 |
|                      |           |              |            |            |           |       |           |           |          |              |             |
| **ExactPairwise**        | **2000**      | **64**           | **790.022 ms** | **38.4663 ms** | **2.1085 ms** |  **1.00** | **1000.0000** |         **-** |        **-** | **126360.09 KB** |       **1.000** |
| SketchThenVerify     | 2000      | 64           |  30.506 ms |  3.0138 ms | 0.1652 ms |  0.04 |  593.7500 |  593.7500 | 500.0000 |  10335.48 KB |       0.082 |
| SignaturesOnly       | 2000      | 64           |  23.238 ms |  0.7679 ms | 0.0421 ms |  0.03 |         - |         - |        - |   1218.81 KB |       0.010 |
| AffineSignaturesOnly | 2000      | 64           |  17.574 ms |  2.3483 ms | 0.1287 ms |  0.02 |         - |         - |        - |   1219.36 KB |       0.010 |
| FingerprintsOnly     | 2000      | 64           |  31.019 ms |  1.3240 ms | 0.0726 ms |  0.04 |         - |         - |        - |   1718.77 KB |       0.014 |
|                      |           |              |            |            |           |       |           |           |          |              |             |
| **ExactPairwise**        | **2000**      | **128**          | **786.516 ms** | **19.6616 ms** | **1.0777 ms** |  **1.00** | **1000.0000** |         **-** |        **-** | **126360.09 KB** |        **1.00** |
| SketchThenVerify     | 2000      | 128          |  43.480 ms |  5.6336 ms | 0.3088 ms |  0.06 | 1000.0000 | 1000.0000 | 833.3333 |  18665.58 KB |        0.15 |
| SignaturesOnly       | 2000      | 128          |  28.581 ms |  0.2296 ms | 0.0126 ms |  0.04 |         - |         - |        - |   1718.81 KB |        0.01 |
| AffineSignaturesOnly | 2000      | 128          |  18.128 ms |  2.3726 ms | 0.1301 ms |  0.02 |         - |         - |        - |   1719.86 KB |        0.01 |
| FingerprintsOnly     | 2000      | 128          |  29.449 ms |  0.3751 ms | 0.0206 ms |  0.04 |         - |         - |        - |   1718.77 KB |        0.01 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TokenPatternBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Xeon 6975P-C, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                     | Pattern       | Mean            | Error           | StdDev        | Gen0    | Gen1    | Gen2    | Allocated  |
|--------------------------- |-------------- |----------------:|----------------:|--------------:|--------:|--------:|--------:|-----------:|
| **Fit**                        | **[^ ]+**         | **24,726,171.6 ns** |   **748,022.93 ns** |  **41,001.66 ns** |       **-** |       **-** |       **-** | **1554.58 KB** |
| Construct                  | [^ ]+         |      1,606.8 ns |       380.15 ns |      20.84 ns |  0.0648 |       - |       - |    5.43 KB |
| ConstructAndFitOneDocument | [^ ]+         |      2,372.6 ns |       721.08 ns |      39.52 ns |  0.0877 |       - |       - |    7.43 KB |
| **Fit**                        | **[a-z]+**        | **18,340,394.2 ns** | **1,343,906.40 ns** |  **73,664.04 ns** |       **-** |       **-** |       **-** |     **7.2 KB** |
| Construct                  | [a-z]+        |      1,431.5 ns |       218.23 ns |      11.96 ns |  0.0648 |       - |       - |     5.4 KB |
| ConstructAndFitOneDocument | [a-z]+        |      2,049.7 ns |       327.91 ns |      17.97 ns |  0.0877 |       - |       - |    7.18 KB |
| **Fit**                        | **[A-Za-z]\\w+**  | **28,257,314.8 ns** | **2,268,339.97 ns** | **124,335.37 ns** |       **-** |       **-** |       **-** | **1555.96 KB** |
| Construct                  | [A-Za-z]\\w+  |      2,533.8 ns |       732.77 ns |      40.17 ns |  0.0801 |       - |       - |    6.81 KB |
| ConstructAndFitOneDocument | [A-Za-z]\\w+  |      3,638.8 ns |     1,001.75 ns |      54.91 ns |  0.1068 |       - |       - |    8.81 KB |
| **Fit**                        | **\\b\\w\\w+\\b** | **17,598,895.3 ns** | **1,120,412.57 ns** |  **61,413.59 ns** | **62.5000** | **62.5000** | **62.5000** |  **9743.5 KB** |
| Construct                  | \\b\\w\\w+\\b |        818.0 ns |        94.07 ns |       5.16 ns |  0.0219 |       - |       - |    1.87 KB |
| ConstructAndFitOneDocument | \\b\\w\\w+\\b |      1,410.9 ns |       341.94 ns |      18.74 ns |  0.0458 |       - |       - |    3.84 KB |
| **Fit**                        | **\\S+**          | **25,764,387.8 ns** | **1,560,247.14 ns** |  **85,522.41 ns** |       **-** |       **-** |       **-** | **1554.45 KB** |
| Construct                  | \\S+          |      1,784.1 ns |       378.16 ns |      20.73 ns |  0.0629 |       - |       - |    5.29 KB |
| ConstructAndFitOneDocument | \\S+          |      2,706.8 ns |       407.31 ns |      22.33 ns |  0.0877 |       - |       - |    7.29 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.VectorMathBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Xeon 6975P-C, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | Dim  | Mean      | Error    | StdDev   | Ratio | Allocated | Alloc Ratio |
|------- |----- |----------:|---------:|---------:|------:|----------:|------------:|
| **Dot**    | **384**  |  **44.03 ns** | **3.506 ns** | **0.192 ns** |  **1.00** |         **-** |          **NA** |
| L2Norm | 384  |  36.40 ns | 2.292 ns | 0.126 ns |  0.83 |         - |          NA |
|        |      |           |          |          |       |           |             |
| **Dot**    | **768**  |  **75.01 ns** | **0.523 ns** | **0.029 ns** |  **1.00** |         **-** |          **NA** |
| L2Norm | 768  |  59.69 ns | 5.908 ns | 0.324 ns |  0.80 |         - |          NA |
|        |      |           |          |          |       |           |             |
| **Dot**    | **1024** |  **96.84 ns** | **1.065 ns** | **0.058 ns** |  **1.00** |         **-** |          **NA** |
| L2Norm | 1024 | 142.97 ns | 2.154 ns | 0.118 ns |  1.48 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.VectorizerBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Xeon 6975P-C, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                | Documents | Mean        | Error       | StdDev   | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated   | Alloc Ratio |
|---------------------- |---------- |------------:|------------:|---------:|------:|--------:|----------:|----------:|----------:|------------:|------------:|
| **Count**                 | **200**       |    **199.5 μs** |    **14.23 μs** |  **0.78 μs** |  **1.00** |    **0.00** |    **2.4414** |    **0.4883** |         **-** |    **205.5 KB** |        **1.00** |
| Tfidf                 | 200       |    213.9 μs |     6.45 μs |  0.35 μs |  1.07 |    0.00 |    2.6855 |    0.4883 |         - |   234.64 KB |        1.14 |
| CountBigrams          | 200       |    596.9 μs |    53.45 μs |  2.93 μs |  2.99 |    0.02 |    6.8359 |    1.9531 |         - |   586.99 KB |        2.86 |
| CountCharWordBoundary | 200       |  1,743.5 μs | 1,376.19 μs | 75.43 μs |  8.74 |    0.33 |  375.0000 |  375.0000 |  375.0000 |  1676.53 KB |        8.16 |
| Hashing               | 200       |    218.8 μs |     9.10 μs |  0.50 μs |  1.10 |    0.00 |    1.4648 |         - |         - |   136.13 KB |        0.66 |
|                       |           |             |             |          |       |         |           |           |           |             |             |
| **Count**                 | **1000**      |  **1,261.0 μs** |   **148.08 μs** |  **8.12 μs** |  **1.00** |    **0.01** |  **109.3750** |  **109.3750** |  **109.3750** |   **835.34 KB** |        **1.00** |
| Tfidf                 | 1000      |  1,350.4 μs |    48.02 μs |  2.63 μs |  1.07 |    0.01 |  142.5781 |  142.5781 |  142.5781 |   979.75 KB |        1.17 |
| CountBigrams          | 1000      |  2,955.4 μs |    48.17 μs |  2.64 μs |  2.34 |    0.01 |  398.4375 |  398.4375 |  398.4375 |   2319.8 KB |        2.78 |
| CountCharWordBoundary | 1000      | 10,066.4 μs |   339.95 μs | 18.63 μs |  7.98 |    0.05 | 1015.6250 | 1015.6250 | 1015.6250 | 12013.04 KB |       14.38 |
| Hashing               | 1000      |  1,329.6 μs |    72.74 μs |  3.99 μs |  1.05 |    0.01 |   70.3125 |   70.3125 |   70.3125 |   570.77 KB |        0.68 |

<!-- markdownlint-enable MD060 -->

## Against rapidfuzz, in this same run

Both sides on this VM in these minutes, which is what makes the ratio readable where the absolutes are not.

- `nmf-transform`
- `glm`
- `var`
- `iv`
- `panel`
- `cross-conformal`
- `onehot`
- `cluster-weighted`
- `survival-family`
- `cox-extended`
- `survival-parametric`
- `survival-aalen`
- `ols`
- `levenshtein`

### compare-cluster-weighted

```text
Python: {'scikit-learn': '1.9.1', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| kmeans_weighted_10000 | 3.947 | 2.754 | 0.70x | 3.953 | 5.501 | 1.39x |
| kmeans_restarts_10000 | 16.266 | 7.239 | 0.45x | 16.275 | 14.456 | 0.89x |
| kmeans_weighted_100000 | 44.896 | 22.303 | 0.50x | 45.339 | 36.078 | 0.80x |
| kmeans_restarts_100000 | 166.963 | 60.463 | 0.36x | 167.357 | 110.074 | 0.66x |
| dbscan_weighted_5000 | 6.109 | 21.619 | 3.54x | 6.438 | 21.618 | 3.36x |
| dbscan_weighted_20000 | 79.288 | 139.170 | 1.76x | 81.348 | 139.165 | 1.71x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-cox-extended

```text
Python: {'lifelines': '0.30.3', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| stratified_weighted_1000 | 0.590 | 67.747 | 114.76x | 0.592 | 67.743 | 114.49x |
| ridge_robust_1000 | 0.660 | 62.603 | 94.81x | 0.660 | 62.601 | 94.81x |
| lasso_1000 | 4.223 | 549.981 | 130.24x | 4.223 | 549.963 | 130.24x |
| ph_test_1000 | 0.112 | 11.966 | 107.28x | 0.112 | 11.965 | 107.28x |
| predict_survival_1000 | 0.025 | 1.070 | 42.75x | 0.025 | 1.070 | 42.75x |
| time_varying_1000 | 39.131 | 191.314 | 4.89x | 39.131 | 191.305 | 4.89x |
| stratified_weighted_10000 | 6.482 | 373.892 | 57.68x | 6.521 | 373.877 | 57.34x |
| ridge_robust_10000 | 7.386 | 707.673 | 95.81x | 7.583 | 707.619 | 93.32x |
| lasso_10000 | 39.845 | 3742.207 | 93.92x | 39.886 | 3742.012 | 93.82x |
| ph_test_10000 | 1.640 | 120.918 | 73.75x | 1.699 | 120.913 | 71.17x |
| predict_survival_10000 | 0.027 | 1.089 | 39.63x | 0.027 | 1.089 | 39.63x |
| time_varying_10000 | 1314.670 | 3694.851 | 2.81x | 1316.248 | 3694.676 | 2.81x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-cross-conformal

```text
Python: {'mapie': '1.5.0', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| cv_plus_n1000 | 3.970 | 24.176 | 6.09x | 3.970 | 96.106 | 24.21x |
| cv_minmax_n1000 | 2.874 | 4.047 | 1.41x | 2.874 | 16.139 | 5.62x |
| cv_plus_gamma_n1000 | 4.573 | 24.991 | 5.46x | 4.574 | 99.319 | 21.71x |
| bootstrap_plus_n1000 | 13.902 | 25.642 | 1.84x | 13.902 | 101.968 | 7.33x |
| cv_plus_n10000 | 48.060 | 109.492 | 2.28x | 48.058 | 424.195 | 8.83x |
| cv_minmax_n10000 | 27.681 | 24.981 | 0.90x | 27.680 | 99.017 | 3.58x |
| cv_plus_gamma_n10000 | 58.963 | 118.644 | 2.01x | 58.961 | 431.616 | 7.32x |
| bootstrap_plus_n10000 | 145.054 | 111.641 | 0.77x | 145.045 | 429.250 | 2.96x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-glm

```text
Python: {'scipy': '1.18.1', 'statsmodels': '0.15.0', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| glm_negative_binomial_n1000 | 0.274 | 1.766 | 6.43x | 0.274 | 1.766 | 6.43x |
| glm_gamma_n1000 | 0.346 | 2.283 | 6.60x | 0.346 | 2.283 | 6.60x |
| glm_poisson_exposure_n1000 | 0.266 | 2.061 | 7.74x | 0.266 | 2.061 | 7.74x |
| mnlogit_n1000 | 0.619 | 8.848 | 14.29x | 0.619 | 8.848 | 14.29x |
| glm_negative_binomial_n10000 | 2.461 | 7.238 | 2.94x | 2.468 | 7.237 | 2.93x |
| glm_gamma_n10000 | 2.914 | 8.513 | 2.92x | 2.921 | 8.513 | 2.91x |
| glm_poisson_exposure_n10000 | 2.847 | 8.290 | 2.91x | 2.854 | 8.290 | 2.91x |
| mnlogit_n10000 | 6.154 | 49.123 | 7.98x | 6.158 | 49.121 | 7.98x |
| glm_negative_binomial_n100000 | 28.299 | 81.467 | 2.88x | 28.534 | 325.029 | 11.39x |
| glm_gamma_n100000 | 33.300 | 98.063 | 2.94x | 33.541 | 386.328 | 11.52x |
| glm_poisson_exposure_n100000 | 38.731 | 91.679 | 2.37x | 38.967 | 366.285 | 9.40x |
| mnlogit_n100000 | 62.937 | 505.455 | 8.03x | 63.301 | 1064.191 | 16.81x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-iv

```text
Python: {'linearmodels': '7.0', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| 2sls_robust_n1000 | 1.404 | 33.707 | 24.01x | 1.404 | 33.706 | 24.01x |
| liml_robust_n1000 | 1.533 | 34.405 | 22.44x | 1.533 | 34.404 | 22.44x |
| gmm_robust_n1000 | 1.418 | 33.620 | 23.72x | 1.418 | 33.619 | 23.72x |
| 2sls_kernel_n1000 | 8.448 | 35.648 | 4.22x | 8.448 | 35.646 | 4.22x |
| 2sls_clustered_n1000 | 1.368 | 35.003 | 25.59x | 1.368 | 35.001 | 25.59x |
| 2sls_robust_n10000 | 14.346 | 162.183 | 11.31x | 14.478 | 324.171 | 22.39x |
| liml_robust_n10000 | 15.798 | 159.766 | 10.11x | 15.935 | 319.498 | 20.05x |
| gmm_robust_n10000 | 14.372 | 159.072 | 11.07x | 14.619 | 318.062 | 21.76x |
| 2sls_kernel_n10000 | 91.784 | 167.426 | 1.82x | 92.181 | 334.919 | 3.63x |
| 2sls_clustered_n10000 | 13.776 | 168.568 | 12.24x | 13.859 | 337.064 | 24.32x |
| 2sls_robust_n100000 | 163.833 | 1685.075 | 10.29x | 165.779 | 5761.487 | 34.75x |
| liml_robust_n100000 | 174.771 | 1684.328 | 9.64x | 178.082 | 5733.304 | 32.19x |
| gmm_robust_n100000 | 167.462 | 1621.682 | 9.68x | 169.279 | 5505.705 | 32.52x |
| 2sls_kernel_n100000 | 3431.331 | 2393.585 | 0.70x | 3433.440 | 7998.683 | 2.33x |
| 2sls_clustered_n100000 | 155.364 | 1748.859 | 11.26x | 158.491 | 6160.096 | 38.87x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-levenshtein

```text
Python: rapidfuzz 3.14.6 (py 3.12.16)
C#:     Lodestar.Text on .NET 10.0.15 (mode Utf16Unit)
```

<!-- markdownlint-disable MD060 -->

| alphabet | length | Python ns/pair | C# ns/pair | speedup (py/C#) |
|---|---:|---:|---:|:---|
| latin | 8 | 100.0 | 11.9 | 8.38x C# faster |
| latin | 32 | 173.3 | 125.3 | 1.38x C# faster |
| latin | 128 | 1167.5 | 673.0 | 1.73x C# faster |
| latin | 512 | 9674.1 | 9395.7 | 1.03x C# faster |
| cjk | 8 | 101.3 | 11.8 | 8.57x C# faster |
| cjk | 32 | 271.3 | 216.3 | 1.25x C# faster |
| cjk | 128 | 2302.5 | 1603.4 | 1.44x C# faster |
| cjk | 512 | 20076.6 | 13728.8 | 1.46x C# faster |

Note: Python times the realistic per-call loop; rapidfuzz's C core uses the bit-parallel Myers algorithm, so it scales better on long strings.

<!-- markdownlint-enable MD060 -->

### compare-nmf-transform

```text
Python: {'scikit-learn': '1.9.1', 'scipy': '1.18.1'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| transform_frobenius_n100 | 1.973 | 0.484 | 0.25x | 1.973 | 0.484 | 0.25x |
| transform_frobenius_n500 | 6.032 | 1.086 | 0.18x | 6.033 | 1.086 | 0.18x |
| transform_frobenius_n2000 | 21.341 | 3.692 | 0.17x | 21.345 | 14.732 | 0.69x |
| transform_kl_n100 | 1.006 | 9.322 | 9.26x | 1.006 | 9.322 | 9.26x |
| transform_kl_n500 | 4.403 | 19.271 | 4.38x | 4.403 | 19.270 | 4.38x |
| transform_kl_n2000 | 17.053 | 68.111 | 3.99x | 17.076 | 272.331 | 15.95x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-ols

```text
Python: {'scipy': '1.18.1', 'statsmodels': '0.15.0', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| ols_summary_n1000 | 0.063 | 1.359 | 21.63x | 0.063 | 1.359 | 21.63x |
| ols_hac_n1000 | 0.137 | 1.748 | 12.74x | 0.137 | 1.748 | 12.74x |
| ols_cluster_n1000 | 0.052 | 1.788 | 34.22x | 0.052 | 1.788 | 34.22x |
| ols_summary_n10000 | 0.365 | 6.892 | 18.90x | 0.365 | 6.892 | 18.90x |
| ols_hac_n10000 | 1.369 | 7.794 | 5.69x | 1.376 | 7.793 | 5.67x |
| ols_cluster_n10000 | 0.491 | 8.163 | 16.63x | 0.494 | 8.162 | 16.53x |
| ols_summary_n100000 | 3.721 | 87.054 | 23.40x | 3.724 | 345.491 | 92.77x |
| ols_hac_n100000 | 14.955 | 97.881 | 6.54x | 15.293 | 390.180 | 25.51x |
| ols_cluster_n100000 | 6.039 | 101.277 | 16.77x | 6.243 | 400.443 | 64.14x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-onehot

```text
Python: {'scikit-learn': '1.9.1', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| sparse_10000 | 1.422 | 3.255 | 2.29x | 1.424 | 3.255 | 2.29x |
| sparse_infrequent_10000 | 1.788 | 3.307 | 1.85x | 1.792 | 3.307 | 1.85x |
| sparse_100000 | 14.315 | 25.565 | 1.79x | 14.471 | 25.563 | 1.77x |
| sparse_infrequent_100000 | 14.681 | 20.679 | 1.41x | 14.882 | 20.677 | 1.39x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-panel

```text
Python: {'linearmodels': '7.0', 'numpy': '2.5.4', 'pandas': '2.3.3'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| fe_entity_n1000 | 0.205 | 12.386 | 60.50x | 0.207 | 12.385 | 59.71x |
| fe_twoway_clustered_n1000 | 0.358 | 19.241 | 53.75x | 0.358 | 19.240 | 53.74x |
| fe_kernel_n1000 | 0.218 | 12.720 | 58.26x | 0.218 | 12.719 | 58.26x |
| between_robust_n1000 | 0.122 | 11.807 | 97.09x | 0.122 | 11.807 | 97.09x |
| first_difference_robust_n1000 | 0.213 | 13.950 | 65.46x | 0.213 | 13.949 | 65.46x |
| random_effects_n1000 | 0.211 | 16.368 | 77.61x | 0.211 | 16.367 | 77.61x |
| fe_entity_n10000 | 2.061 | 19.634 | 9.53x | 2.133 | 19.633 | 9.21x |
| fe_twoway_clustered_n10000 | 3.927 | 35.712 | 9.09x | 4.027 | 71.375 | 17.73x |
| fe_kernel_n10000 | 2.201 | 19.898 | 9.04x | 2.240 | 19.897 | 8.88x |
| between_robust_n10000 | 1.348 | 19.036 | 14.12x | 1.353 | 19.036 | 14.07x |
| first_difference_robust_n10000 | 2.164 | 22.221 | 10.27x | 2.176 | 22.219 | 10.21x |
| random_effects_n10000 | 2.129 | 26.190 | 12.30x | 2.159 | 26.190 | 12.13x |
| fe_entity_n100000 | 21.631 | 109.548 | 5.06x | 22.015 | 435.355 | 19.78x |
| fe_twoway_clustered_n100000 | 39.160 | 225.648 | 5.76x | 39.811 | 895.042 | 22.48x |
| fe_kernel_n100000 | 26.021 | 105.136 | 4.04x | 26.221 | 417.010 | 15.90x |
| between_robust_n100000 | 14.218 | 106.825 | 7.51x | 14.352 | 426.590 | 29.72x |
| first_difference_robust_n100000 | 21.304 | 120.013 | 5.63x | 21.410 | 476.306 | 22.25x |
| random_effects_n100000 | 25.139 | 140.769 | 5.60x | 25.884 | 562.440 | 21.73x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-survival-aalen

```text
Python: {'lifelines': '0.30.3', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| fit_1000 | 0.563 | 37.034 | 65.80x | 0.563 | 147.831 | 262.67x |
| fit_penalised_weighted_1000 | 0.550 | 40.690 | 73.92x | 0.550 | 162.467 | 295.15x |
| predict_survival_1000 | 0.548 | 1.393 | 2.54x | 0.553 | 1.393 | 2.52x |
| fit_10000 | 6.776 | 464.457 | 68.55x | 6.962 | 804.822 | 115.60x |
| fit_penalised_weighted_10000 | 7.033 | 478.730 | 68.07x | 6.936 | 818.060 | 117.95x |
| predict_survival_10000 | 2.302 | 2.129 | 0.92x | 2.470 | 8.431 | 3.41x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-survival-family

```text
Python: {'lifelines': '0.30.3', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| logrank_wilcoxon_weighted_1000 | 0.018 | 8.158 | 460.05x | 0.018 | 8.158 | 459.96x |
| logrank_fleming_harrington_1000 | 0.024 | 12.494 | 528.09x | 0.024 | 12.494 | 527.99x |
| multigroup_1000 | 0.082 | 17.082 | 209.54x | 0.082 | 17.081 | 209.55x |
| pairwise_1000 | 0.250 | 85.876 | 343.88x | 0.250 | 85.858 | 343.81x |
| rmst_1000 | 0.078 | 662.304 | 8500.63x | 0.078 | 662.261 | 8500.24x |
| fixed_point_1000 | 0.032 | 9.029 | 282.46x | 0.032 | 9.028 | 282.46x |
| concordance_1000 | 0.101 | 4.821 | 47.66x | 0.101 | 4.821 | 47.66x |
| logrank_wilcoxon_weighted_10000 | 0.273 | 9.692 | 35.52x | 0.273 | 9.692 | 35.51x |
| logrank_fleming_harrington_10000 | 0.335 | 15.676 | 46.83x | 0.335 | 15.676 | 46.83x |
| multigroup_10000 | 1.425 | 26.676 | 18.72x | 1.430 | 26.674 | 18.65x |
| pairwise_10000 | 3.316 | 101.191 | 30.52x | 3.316 | 101.190 | 30.52x |
| rmst_10000 | 1.191 | 753.852 | 632.85x | 1.192 | 753.829 | 632.26x |
| fixed_point_10000 | 0.392 | 10.863 | 27.74x | 0.392 | 10.863 | 27.74x |
| concordance_10000 | 1.891 | 59.326 | 31.38x | 1.890 | 59.323 | 31.38x |
| logrank_wilcoxon_weighted_100000 | 3.092 | 15.815 | 5.12x | 3.177 | 15.812 | 4.98x |
| logrank_fleming_harrington_100000 | 3.043 | 24.919 | 8.19x | 3.098 | 24.913 | 8.04x |
| multigroup_100000 | 7.806 | 36.161 | 4.63x | 7.856 | 36.161 | 4.60x |
| pairwise_100000 | 33.187 | 161.855 | 4.88x | 34.006 | 161.845 | 4.76x |
| rmst_100000 | 7.004 | 277.675 | 39.65x | 7.163 | 277.662 | 38.76x |
| fixed_point_100000 | 3.723 | 20.353 | 5.47x | 4.000 | 20.348 | 5.09x |
| concordance_100000 | 23.880 | 495.255 | 20.74x | 23.940 | 495.233 | 20.69x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-survival-parametric

```text
Python: {'lifelines': '0.30.3', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| weibull_1000 | 2.796 | 36.440 | 13.03x | 2.796 | 36.438 | 13.03x |
| loglogistic_left_1000 | 7.550 | 52.752 | 6.99x | 7.549 | 52.750 | 6.99x |
| lognormal_interval_1000 | 2.767 | 93.810 | 33.91x | 2.767 | 93.805 | 33.91x |
| generalized_gamma_1000 | 10.197 | 523.994 | 51.39x | 10.196 | 523.978 | 51.39x |
| weibull_aft_1000 | 5.949 | 70.534 | 11.86x | 5.949 | 70.532 | 11.86x |
| lognormal_aft_ridge_robust_1000 | 7.288 | 2651.162 | 363.78x | 7.288 | 2651.023 | 363.77x |
| loglogistic_aft_interval_1000 | 8.170 | 111.778 | 13.68x | 8.170 | 111.775 | 13.68x |
| breslow_fleming_harrington_1000 | 0.202 | 4.182 | 20.68x | 0.202 | 4.182 | 20.68x |
| kaplan_meier_left_1000 | 0.071 | 4.949 | 69.90x | 0.071 | 4.949 | 69.88x |
| weibull_10000 | 26.500 | 44.067 | 1.66x | 26.498 | 44.065 | 1.66x |
| loglogistic_left_10000 | 84.077 | 101.430 | 1.21x | 84.081 | 101.425 | 1.21x |
| lognormal_interval_10000 | 25.457 | 197.702 | 7.77x | 25.459 | 197.692 | 7.77x |
| generalized_gamma_10000 | 84.068 | 1391.927 | 16.56x | 84.072 | 1391.837 | 16.56x |
| weibull_aft_10000 | 62.906 | 88.088 | 1.40x | 62.910 | 88.083 | 1.40x |
| lognormal_aft_ridge_robust_10000 | 97.150 | 25680.246 | 264.34x | 97.148 | 25678.885 | 264.33x |
| loglogistic_aft_interval_10000 | 75.141 | 168.972 | 2.25x | 75.145 | 168.963 | 2.25x |
| breslow_fleming_harrington_10000 | 2.114 | 5.519 | 2.61x | 2.114 | 5.518 | 2.61x |
| kaplan_meier_left_10000 | 0.742 | 6.347 | 8.56x | 0.742 | 6.346 | 8.56x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-var

```text
Python: {'scipy': '1.18.1', 'statsmodels': '0.15.0', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| var_n1000 | 0.052 | 1.611 | 30.74x | 0.052 | 1.611 | 30.74x |
| var_n10000 | 0.535 | 9.826 | 18.37x | 0.539 | 9.825 | 18.22x |
| var_n100000 | 5.406 | 92.815 | 17.17x | 5.555 | 92.811 | 16.71x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

## Classes selected, and not reached tonight

The run stops starting them when the time left cannot hold one, so these were carried to the next run rather than measured badly or killed mid-flight. They are asked for first tomorrow whether or not anything else changes.

- `AddedTokenScanBenchmarks`
- `AgglomerativeIncumbentBenchmarks`
- `ArtifactLoadOnlyBenchmarks`
- `ArtifactTimeBenchmarks`
- `AsyncArtifactBenchmarks`
- `BatchEmbeddingBenchmarks`
- `BertNormalizerBenchmarks`
- `BkTreeBenchmarks`
- `BkTreeNearestBenchmarks`
- `BlockedTableBenchmarks`
- `BpeBenchmarks`
- `BpeScalingBenchmarks`
- `BpeWordCacheBenchmarks`
- `BucketRouteDiagnostics`
- `CdistCutoffBenchmarks`
- `CdistIncumbentBenchmarks`
- `ClassificationReportBenchmarks`
- `ClassifierCurveBenchmarks`
- `ClusteringAgreementBenchmarks`
- `CorrelationBenchmarks`
- `DamerauLevenshteinBenchmarks`
- `DbscanDimensionBenchmarks`
- `DbscanIncumbentBenchmarks`
- `DecompositionBenchmarks`
- `DecompositionWidthBenchmarks`
- `DistributionIncumbentBenchmarks`
- `DistributionTailBenchmarks`
- `DoubleMetaphoneBenchmarks`
- `EmbeddingSearchBenchmarks`
- `EmbeddingSearchHelpersBenchmarks`
- `EncoderIncumbentBenchmarks`
- `FilteredVectorSearchBenchmarks`
- `FuzzBenchmarks`
- `FuzzCodePointBenchmarks`
- `FuzzIncumbentBenchmarks`
- `GlmBenchmarks`
- `GlmNegativeBinomialBenchmarks`
- `GlmOffsetBenchmarks`
- `GlmPoissonBenchmarks`
- `GlsBenchmarks`
- `HacClusterBenchmarks`
- `HouseholderQrBenchmarks`
- `IndelBenchmarks`
- `IndelCodePointBenchmarks`
- `IndelPatternBenchmarks`
- `KMeansFitIncumbentBenchmarks`
- `KMeansLloydIncumbentBenchmarks`
- `KolmogorovDurbinBenchmarks`
- `KsAutoBenchmarks`
- `KsExactTableBenchmarks`
- `LcsGateBenchmarks`
- `LeastSquaresRoutingBenchmarks`
- `LevenshteinBenchmarks`
- `LevenshteinCodePointBenchmarks`
- `LevenshteinIncumbentBenchmarks`
- `MannWhitneyExactBenchmarks`
- `ManyLabelsMetricsBenchmarks`
- `MathNetInteropBenchmarks`
- `MetaNumericsPcaBenchmarks`
- `MetaNumericsStatsBenchmarks`
- `MetricsBenchmarks`
- `MetricsIncumbentBenchmarks`
- `MultiClassRocAucBenchmarks`
- `MultilabelConfusionMatrixBenchmarks`
- `MultinomialLogitBenchmarks`
- `MyersGateBenchmarks`
- `OlsBenchmarks`
- `OsaBenchmarks`
- `PartialFitBenchmarks`
- `PartialRatioLongNeedleBenchmarks`
- `PartitionValidityBenchmarks`
- `PersistenceBenchmarks`
- `PrecompiledNormalizerBenchmarks`
- `PrincipalComponentVarianceBenchmarks`
- `ProcessExtractBenchmarks`
- `QgramBenchmarks`
- `QuantileBenchmarks`
- `RankTestBenchmarks`
- `RankingMetricsBenchmarks`
- `RatcliffObershelpBenchmarks`
- `RegressionMetricsBenchmarks`
- `RobustCovarianceBenchmarks`
- `RobustScalerSparseBenchmarks`
- `ScalerIncumbentBenchmarks`
- `SentencePieceBpeLineageBenchmarks`
- `SerialCorrelationBenchmarks`
- `SilhouetteBenchmarks`
- `SmallArtifactBenchmarks`
- `SplitterIncumbentBenchmarks`
- `StationarityBenchmarks`
- `StatsBenchmarks`
- `StopWordBenchmarks`
- `TextRankBenchmarks`
- `TokenizerIncumbentBenchmarks`
- `TopKAccuracyBenchmarks`
- `TransformerIncumbentBenchmarks`
- `VarianceAndFitBenchmarks`
- `VectorAutoregressionBenchmarks`
- `VectorStoreChurnBenchmarks`
- `VectorizerIncumbentBenchmarks`
- `WeightedLeastSquaresBenchmarks`

## Comparisons selected, and not reached tonight

The run stops starting them when the time left cannot hold one, so these were carried to the next run rather than measured badly or killed mid-flight. They are asked for first tomorrow whether or not anything else changes.

- `cdist`
- `indel`
- `metrics`
- `persistence`
- `splitters`
- `stats`
- `transformers`

## Asked for last

Each was cut at its phase's stop, tonight or on an earlier night and not run since, or left unsettled by a step that died. They are asked for after everything else, so one that does not fit the window takes only what the rest leave.

- `TiledCosineTopKBenchmarks`
- `TiledMinHashSignaturesBenchmarks`
- `TiledSparseDenseProductBenchmarks`

## Ratios that moved

Read against `bench/nightly/ratios.csv` by `tools/nightly_series.py`, under the thresholds that script sets. A ratio moves when either side of it does: read its baseline before calling a movement a regression.

**New tonight: 8.** Each of these had not moved on its previous reading.

| class | parameters | method | kind | tonight | against | change | threshold |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| `VectorMathBenchmarks` | Dim=1024 | `L2Norm` | step | 1.48 | 0.85 | +74% | 30% |
| `CosineTopKSelectionBenchmarks` | Documents=100000, K=10, Device=CPUAc(...) GPU) [26] | `GpuResident` | step | 984.15 | 2046.8 | -52% | 30% |
| `CosineTopKSelectionBenchmarks` | Documents=100000, K=1000, Device=CPUAc(...) GPU) [26] | `GpuResident` | step | 1133.8 | 1937.8 | -41% | 30% |
| `CosineTopKSelectionBenchmarks` | Documents=100000, K=100, Device=CPUAc(...) GPU) [26] | `GpuResident` | step | 1170.08 | 1970.14 | -41% | 30% |
| `SimilaritySketchBenchmarks` | Documents=2000, Permutations=64 | `AffineSignaturesOnly` | step | 0.02 | 0.03 | -33% | 30% |
| `SimilaritySketchBenchmarks` | Documents=2000, Permutations=128 | `AffineSignaturesOnly` | step | 0.02 | 0.03 | -33% | 30% |
| `SimilaritySketchBenchmarks` | Documents=2000, Permutations=64 | `SignaturesOnly` | drift | 0.03 | 0.04 | -25% | 20% |
| `SimilaritySketchBenchmarks` | Documents=2000, Permutations=128 | `FingerprintsOnly` | drift | 0.04 | 0.05 | -20% | 20% |
