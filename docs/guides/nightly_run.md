# Nightly benchmark run

<!-- nightly-baseline: ee55277ce346b53065b27c3a55c6aca503d06dd9 -->
<!-- nightly-owed: TiledCosineTopKBenchmarks TiledSparseDenseProductBenchmarks -->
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

- Commit: `ee55277ce346b53065b27c3a55c6aca503d06dd9`
- Previous run: `ee55277ce346b53065b27c3a55c6aca503d06dd9`
- Runner: Linux / X64 (GitHub hosted)

## Classes re-run

Selected by `tools/select_benchmarks.py` from the sources that changed since the previous run, and what earlier nights owed:

- `CoxBenchmarks`
- `SurvivalBenchmarks`
- `ChainedProductBenchmarks`
- `StationarityBenchmarks`
- `TransformerIncumbentBenchmarks`
- `SerialCorrelationBenchmarks`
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
- `RobustScalerSparseBenchmarks`
- `GlmNegativeBinomialBenchmarks`
- `LeastSquaresRoutingBenchmarks`

### Lodestar.Gpu.Benchmarks.ChainedProductBenchmarks-report-github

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

| Method       | Rows  | Width | Device               | Mean          | Error          | StdDev      | Ratio | RatioSD | Gen0       | Gen1       | Gen2       | Allocated | Alloc Ratio |
|------------- |------ |------ |--------------------- |--------------:|---------------:|------------:|------:|--------:|-----------:|-----------:|-----------:|----------:|------------:|
| **RoundTripped** | **2000**  | **32**    | **CPUAc(...) GPU) [26]** |  **1,827.664 ms** |  **2,208.9629 ms** | **121.0807 ms** | **1.003** |    **0.08** |          **-** |          **-** |          **-** |   **7.32 MB** |        **1.00** |
| Chained      | 2000  | 32    | CPUAc(...) GPU) [26] |  1,893.197 ms |    131.0913 ms |   7.1856 ms | 1.039 |    0.06 |          - |          - |          - |   5.36 MB |        0.73 |
| CpuBaseline  | 2000  | 32    | CPUAc(...) GPU) [26] |      1.615 ms |      0.2328 ms |   0.0128 ms | 0.001 |    0.00 |   330.0781 |   330.0781 |   330.0781 |   1.47 MB |        0.20 |
|              |       |       |                      |               |                |             |       |         |            |            |            |           |             |
| **RoundTripped** | **2000**  | **128**   | **CPUAc(...) GPU) [26]** |  **7,153.206 ms** |  **3,399.5903 ms** | **186.3430 ms** | **1.000** |    **0.03** |  **1000.0000** |  **1000.0000** |  **1000.0000** |  **37.82 MB** |        **1.00** |
| Chained      | 2000  | 128   | CPUAc(...) GPU) [26] |  7,345.538 ms |  7,226.5944 ms | 396.1140 ms | 1.027 |    0.05 |  1000.0000 |  1000.0000 |  1000.0000 |  35.45 MB |        0.94 |
| CpuBaseline  | 2000  | 128   | CPUAc(...) GPU) [26] |      7.121 ms |      1.3176 ms |   0.0722 ms | 0.001 |    0.00 |   492.1875 |   492.1875 |   492.1875 |   5.86 MB |        0.15 |
|              |       |       |                      |               |                |             |       |         |            |            |            |           |             |
| **RoundTripped** | **20000** | **32**    | **CPUAc(...) GPU) [26]** |  **7,180.213 ms** |  **3,911.9132 ms** | **214.4252 ms** | **1.001** |    **0.04** |  **2000.0000** |  **2000.0000** |  **2000.0000** |  **44.38 MB** |        **1.00** |
| Chained      | 20000 | 32    | CPUAc(...) GPU) [26] |  7,141.600 ms |  3,725.0698 ms | 204.1836 ms | 0.995 |    0.04 |  1000.0000 |  1000.0000 |  1000.0000 |  42.13 MB |        0.95 |
| CpuBaseline  | 20000 | 32    | CPUAc(...) GPU) [26] |      8.587 ms |      1.3929 ms |   0.0764 ms | 0.001 |    0.00 |   375.0000 |   375.0000 |   375.0000 |   5.86 MB |        0.13 |
|              |       |       |                      |               |                |             |       |         |            |            |            |           |             |
| **RoundTripped** | **20000** | **128**   | **CPUAc(...) GPU) [26]** | **30,331.493 ms** | **14,953.2792 ms** | **819.6397 ms** | **1.000** |    **0.03** | **16000.0000** | **15000.0000** | **14000.0000** | **388.67 MB** |        **1.00** |
| Chained      | 20000 | 128   | CPUAc(...) GPU) [26] | 30,075.510 ms |  3,932.1992 ms | 215.5371 ms | 0.992 |    0.02 | 20000.0000 | 19000.0000 | 18000.0000 | 385.03 MB |        0.99 |
| CpuBaseline  | 20000 | 128   | CPUAc(...) GPU) [26] |     20.411 ms |      1.1600 ms |   0.0636 ms | 0.001 |    0.00 |   312.5000 |   312.5000 |   312.5000 |  23.44 MB |        0.06 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlmBenchmarks-report-github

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

| Method       | SampleSize | Regressors | Mean      | Error     | StdDev   | Ratio | RatioSD | Gen0    | Gen1    | Allocated  | Alloc Ratio |
|------------- |----------- |----------- |----------:|----------:|---------:|------:|--------:|--------:|--------:|-----------:|------------:|
| **Lodestar_Glm** | **200**        | **1**          |  **34.81 μs** |  **5.331 μs** | **0.292 μs** |  **1.00** |    **0.01** |  **0.7324** |       **-** |   **12.13 KB** |        **1.00** |
| Accord_Glm   | 200        | 1          |  51.36 μs | 17.428 μs | 0.955 μs |  1.48 |    0.03 |  7.2021 |  0.3052 |  117.67 KB |        9.70 |
|              |            |            |           |           |          |       |         |         |         |            |             |
| **Lodestar_Glm** | **200**        | **3**          |  **42.49 μs** |  **3.679 μs** | **0.202 μs** |  **1.00** |    **0.01** |  **1.1597** |  **0.0610** |   **19.38 KB** |        **1.00** |
| Accord_Glm   | 200        | 3          | 109.10 μs | 21.467 μs | 1.177 μs |  2.57 |    0.03 | 10.2539 |  0.6104 |  168.44 KB |        8.69 |
|              |            |            |           |           |          |       |         |         |         |            |             |
| **Lodestar_Glm** | **2000**       | **1**          | **332.76 μs** | **38.373 μs** | **2.103 μs** |  **1.00** |    **0.01** |  **6.3477** |  **0.4883** |  **110.56 KB** |        **1.00** |
| Accord_Glm   | 2000       | 1          | 367.75 μs | 39.866 μs | 2.185 μs |  1.11 |    0.01 | 53.7109 | 16.1133 |  881.77 KB |        7.98 |
|              |            |            |           |           |          |       |         |         |         |            |             |
| **Lodestar_Glm** | **2000**       | **3**          | **401.50 μs** | **41.632 μs** | **2.282 μs** |  **1.00** |    **0.01** | **10.2539** |       **-** |  **174.06 KB** |        **1.00** |
| Accord_Glm   | 2000       | 3          | 731.31 μs | 93.828 μs | 5.143 μs |  1.82 |    0.01 | 77.1484 | 33.2031 | 1265.51 KB |        7.27 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlmNegativeBinomialBenchmarks-report-github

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

| Method | SampleSize | Mean        | Error     | StdDev   | Gen0     | Gen1     | Gen2     | Allocated  |
|------- |----------- |------------:|----------:|---------:|---------:|---------:|---------:|-----------:|
| **Fit**    | **1000**       |    **275.1 μs** |  **42.72 μs** |  **2.34 μs** |   **3.4180** |        **-** |        **-** |    **58.2 KB** |
| **Fit**    | **10000**      |  **2,997.8 μs** | **390.75 μs** | **21.42 μs** |  **97.6563** |  **97.6563** |  **97.6563** |  **550.45 KB** |
| **Fit**    | **100000**     | **30,449.5 μs** | **847.80 μs** | **46.47 μs** | **437.5000** | **437.5000** | **437.5000** | **5474.04 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlmOffsetBenchmarks-report-github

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

| Method              | SampleSize | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|-------------------- |----------- |------------:|-----------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Poisson**             | **200**        |    **29.79 μs** |   **6.836 μs** |  **0.375 μs** |  **1.00** |    **0.02** |   **0.7324** |        **-** |        **-** |   **12.13 KB** |        **1.00** |
| PoissonWithExposure | 200        |    62.37 μs |   6.878 μs |  0.377 μs |  2.09 |    0.03 |   1.2207 |        - |        - |   20.52 KB |        1.69 |
|                     |            |             |            |           |       |         |          |          |          |            |             |
| **Poisson**             | **20000**      | **3,821.66 μs** | **214.919 μs** | **11.780 μs** |  **1.00** |    **0.00** | **328.1250** | **328.1250** | **328.1250** | **1097.73 KB** |        **1.00** |
| PoissonWithExposure | 20000      | 7,446.98 μs | 901.105 μs | 49.393 μs |  1.95 |    0.01 | 546.8750 | 546.8750 | 546.8750 | 1878.49 KB |        1.71 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlmPoissonBenchmarks-report-github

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

| Method | MeanCount | Mean     | Error     | StdDev  | Gen0   | Gen1   | Allocated |
|------- |---------- |---------:|----------:|--------:|-------:|-------:|----------:|
| **Fit**    | **5**         | **300.2 μs** | **142.25 μs** | **7.80 μs** | **6.3477** | **0.4883** | **110.56 KB** |
| **Fit**    | **50000**     | **296.1 μs** |   **7.74 μs** | **0.42 μs** | **6.3477** | **0.4883** | **110.56 KB** |
| **Fit**    | **5000000**   | **296.4 μs** |  **49.91 μs** | **2.74 μs** | **6.3477** | **0.4883** | **110.56 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlsBenchmarks-report-github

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

| Method       | SampleSize | Mean          | Error          | StdDev       | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------- |----------- |--------------:|---------------:|-------------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Gls** | **50**         |      **50.18 μs** |       **2.215 μs** |     **0.121 μs** |  **1.00** |    **0.00** |   **1.6479** |   **0.0610** |        **-** |    **27.1 KB** |        **1.00** |
| MathNet_Gls  | 50         |     102.51 μs |       2.755 μs |     0.151 μs |  2.04 |    0.01 |   1.9531 |   0.1221 |        - |   32.99 KB |        1.22 |
|              |            |               |                |              |       |         |          |          |          |            |             |
| **Lodestar_Gls** | **200**        |     **672.47 μs** |      **21.919 μs** |     **1.201 μs** |  **1.00** |    **0.00** |  **99.6094** |  **99.6094** |  **99.6094** |  **336.57 KB** |        **1.00** |
| MathNet_Gls  | 200        |   2,094.21 μs |     450.447 μs |    24.691 μs |  3.11 |    0.03 |  97.6563 |  97.6563 |  97.6563 |  370.14 KB |        1.10 |
|              |            |               |                |              |       |         |          |          |          |            |             |
| **Lodestar_Gls** | **500**        |   **6,878.59 μs** |   **3,187.036 μs** |   **174.692 μs** |  **1.00** |    **0.03** | **320.3125** | **320.3125** | **320.3125** | **2010.21 KB** |        **1.00** |
| MathNet_Gls  | 500        |  21,804.30 μs |   2,209.951 μs |   121.135 μs |  3.17 |    0.07 | 281.2500 | 281.2500 | 281.2500 | 2225.95 KB |        1.11 |
|              |            |               |                |              |       |         |          |          |          |            |             |
| **Lodestar_Gls** | **1000**       |  **52,085.22 μs** |   **3,798.487 μs** |   **208.208 μs** |  **1.00** |    **0.00** | **100.0000** | **100.0000** | **100.0000** | **7924.17 KB** |        **1.00** |
| MathNet_Gls  | 1000       | 138,077.18 μs | 107,078.375 μs | 5,869.327 μs |  2.65 |    0.10 |        - |        - |        - | 8852.77 KB |        1.12 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.HacClusterBenchmarks-report-github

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

| Method    | SampleSize | Lags | Mean         | Error       | StdDev     | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|---------- |----------- |----- |-------------:|------------:|-----------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Nonrobust** | **100**        | **4**    |    **36.824 μs** |   **6.1636 μs** |  **0.3378 μs** |  **1.00** |    **0.01** |   **0.1221** |        **-** |        **-** |   **2.65 KB** |        **1.00** |
| Hc0       | 100        | 4    |    10.002 μs |   0.9722 μs |  0.0533 μs |  0.27 |    0.00 |   0.5035 |        - |        - |   8.42 KB |        3.18 |
| Hac       | 100        | 4    |    20.400 μs |   0.2684 μs |  0.0147 μs |  0.55 |    0.00 |   0.7629 |        - |        - |   12.6 KB |        4.76 |
| Cluster   | 100        | 4    |     8.887 μs |   0.7707 μs |  0.0422 μs |  0.24 |    0.00 |   0.5646 |        - |        - |   9.46 KB |        3.57 |
|           |            |      |              |             |            |       |         |          |          |          |           |             |
| **Nonrobust** | **10000**      | **4**    |   **472.410 μs** |  **75.5357 μs** |  **4.1404 μs** |  **1.00** |    **0.01** |   **4.3945** |   **0.9766** |        **-** |  **79.99 KB** |        **1.00** |
| Hc0       | 10000      | 4    |   894.505 μs |  38.4144 μs |  2.1056 μs |  1.89 |    0.01 | 124.0234 | 124.0234 | 124.0234 | 472.57 KB |        5.91 |
| Hac       | 10000      | 4    | 1,960.020 μs | 487.8696 μs | 26.7418 μs |  4.15 |    0.06 | 246.0938 | 246.0938 | 246.0938 | 863.55 KB |       10.80 |
| Cluster   | 10000      | 4    |   771.523 μs |  81.8535 μs |  4.4867 μs |  1.63 |    0.01 | 124.0234 | 124.0234 | 124.0234 | 564.93 KB |        7.06 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.LeastSquaresRoutingBenchmarks-report-github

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

| Method            | Regressors | Mean         | Error         | StdDev      | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated   | Alloc Ratio |
|------------------ |----------- |-------------:|--------------:|------------:|------:|--------:|---------:|---------:|---------:|------------:|------------:|
| **Lodestar_Estimate** | **4**          |     **143.1 μs** |      **13.60 μs** |     **0.75 μs** |  **1.00** |    **0.01** |  **49.8047** |  **49.8047** |  **49.8047** |   **188.26 KB** |        **1.00** |
| Lodestar_Fit      | 4          |     205.0 μs |      50.22 μs |     2.75 μs |  1.43 |    0.02 |   1.9531 |        - |        - |    33.12 KB |        0.18 |
| MathNet_Qr        | 4          |     633.6 μs |      79.72 μs |     4.37 μs |  4.43 |    0.03 | 190.4297 | 190.4297 | 190.4297 |   706.04 KB |        3.75 |
|                   |            |              |               |             |       |         |          |          |          |             |             |
| **Lodestar_Estimate** | **250**        |  **63,113.9 μs** |  **54,360.08 μs** | **2,979.66 μs** |  **1.00** |    **0.06** | **375.0000** | **375.0000** | **375.0000** |  **8865.83 KB** |        **1.00** |
| Lodestar_Fit      | 250        | 300,129.2 μs |  40,443.94 μs | 2,216.87 μs |  4.76 |    0.19 |        - |        - |        - |   3499.3 KB |        0.39 |
| MathNet_Qr        | 250        | 506,018.7 μs | 173,253.64 μs | 9,496.62 μs |  8.03 |    0.35 |        - |        - |        - | 32663.57 KB |        3.68 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.MathNetInteropBenchmarks-report-github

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

| Method           | Size | Mean          | Error         | StdDev      | Gen0   | Gen1   | Gen2   | Allocated  |
|----------------- |----- |--------------:|--------------:|------------:|-------:|-------:|-------:|-----------:|
| **Diagonal**         | **1000** |      **4.054 μs** |     **0.9618 μs** |   **0.0527 μs** | **0.9613** | **0.0381** |      **-** |   **15.75 KB** |
| SparseDense      | 1000 |  1,573.486 μs |   221.4687 μs |  12.1394 μs | 5.8594 |      - |      - |  126.59 KB |
| ToSparseSorted   | 1000 |     18.648 μs |     1.3781 μs |   0.0755 μs | 7.4768 | 0.9155 |      - |  122.69 KB |
| ToSparseReversed | 1000 |     88.284 μs |    12.2004 μs |   0.6687 μs | 7.6904 | 2.4414 |      - |  126.63 KB |
| **Diagonal**         | **4000** |     **16.694 μs** |     **7.4670 μs** |   **0.4093 μs** | **3.8147** | **0.2136** |      **-** |   **62.63 KB** |
| SparseDense      | 4000 | 27,241.780 μs | 5,568.0860 μs | 305.2056 μs |      - |      - |      - | 1909.55 KB |
| ToSparseSorted   | 4000 |    532.136 μs |   209.6681 μs |  11.4926 μs | 7.8125 | 7.8125 | 7.8125 | 1893.94 KB |
| ToSparseReversed | 4000 |  1,319.353 μs |   243.2095 μs |  13.3311 μs | 7.8125 | 7.8125 | 7.8125 | 1909.57 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.MultinomialLogitBenchmarks-report-github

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

| Method   | SampleSize | Mean       | Error       | StdDev   | Ratio | RatioSD | Gen0     | Gen1     | Allocated   | Alloc Ratio |
|--------- |----------- |-----------:|------------:|---------:|------:|--------:|---------:|---------:|------------:|------------:|
| **Lodestar** | **200**        |   **136.5 μs** |     **5.23 μs** |  **0.29 μs** |  **1.00** |    **0.00** |   **0.9766** |        **-** |    **19.24 KB** |        **1.00** |
| Accord   | 200        |   917.2 μs |   110.28 μs |  6.04 μs |  6.72 |    0.04 |  88.8672 |   7.8125 |  1466.83 KB |       76.23 |
|          |            |            |             |          |       |         |          |          |             |             |
| **Lodestar** | **2000**       | **1,331.3 μs** |   **122.18 μs** |  **6.70 μs** |  **1.00** |    **0.01** |   **7.8125** |        **-** |   **131.74 KB** |        **1.00** |
| Accord   | 2000       | 7,392.5 μs | 1,019.15 μs | 55.86 μs |  5.55 |    0.04 | 734.3750 | 359.3750 | 12015.21 KB |       91.20 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.OlsBenchmarks-report-github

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

| Method       | SampleSize | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------- |----------- |------------:|-----------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Ols** | **100**        |    **37.23 μs** |   **1.903 μs** |  **0.104 μs** |  **1.00** |    **0.00** |   **0.1221** |        **-** |        **-** |    **2.65 KB** |        **1.00** |
| Accord_Ols   | 100        |   264.73 μs |  59.876 μs |  3.282 μs |  7.11 |    0.08 |   2.4414 |        - |        - |      43 KB |       16.24 |
| MathNet_Ols  | 100        |    30.33 μs |   5.177 μs |  0.284 μs |  0.81 |    0.01 |   2.1362 |   0.0610 |        - |   35.64 KB |       13.46 |
|              |            |             |            |           |       |         |          |          |          |            |             |
| **Lodestar_Ols** | **10000**      |   **496.18 μs** |  **95.670 μs** |  **5.244 μs** |  **1.00** |    **0.01** |   **3.9063** |        **-** |        **-** |   **79.99 KB** |        **1.00** |
| Accord_Ols   | 10000      | 4,963.71 μs | 127.986 μs |  7.015 μs | 10.00 |    0.09 | 210.9375 | 187.5000 |        - | 3523.47 KB |       44.05 |
| MathNet_Ols  | 10000      | 1,700.61 μs | 330.337 μs | 18.107 μs |  3.43 |    0.04 | 441.4063 | 441.4063 | 441.4063 | 1765.72 KB |       22.07 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.RobustCovarianceBenchmarks-report-github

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

| Method | SampleSize | Covariance | Mean        | Error      | StdDev   | Gen0     | Gen1     | Gen2     | Allocated |
|------- |----------- |----------- |------------:|-----------:|---------:|---------:|---------:|---------:|----------:|
| **Fit**    | **100**        | **Nonrobust**  |    **37.50 μs** |   **5.709 μs** | **0.313 μs** |   **0.1221** |        **-** |        **-** |    **2.6 KB** |
| **Fit**    | **100**        | **Hc0**        |    **10.06 μs** |   **0.771 μs** | **0.042 μs** |   **0.5035** |        **-** |        **-** |   **8.38 KB** |
| **Fit**    | **100**        | **Hc1**        |    **10.26 μs** |   **0.807 μs** | **0.044 μs** |   **0.5035** |        **-** |        **-** |   **8.38 KB** |
| **Fit**    | **100**        | **Hc2**        |    **11.81 μs** |   **0.644 μs** | **0.035 μs** |   **0.5493** |        **-** |        **-** |   **9.18 KB** |
| **Fit**    | **100**        | **Hc3**        |    **11.68 μs** |   **1.245 μs** | **0.068 μs** |   **0.5493** |        **-** |        **-** |   **9.18 KB** |
| **Fit**    | **10000**      | **Nonrobust**  |   **460.51 μs** |  **18.242 μs** | **1.000 μs** |   **4.3945** |   **0.9766** |        **-** |  **79.95 KB** |
| **Fit**    | **10000**      | **Hc0**        |   **887.88 μs** |  **62.527 μs** | **3.427 μs** | **124.0234** | **124.0234** | **124.0234** | **472.52 KB** |
| **Fit**    | **10000**      | **Hc1**        |   **915.83 μs** |  **21.009 μs** | **1.152 μs** | **124.0234** | **124.0234** | **124.0234** | **472.52 KB** |
| **Fit**    | **10000**      | **Hc2**        | **1,039.43 μs** | **146.800 μs** | **8.047 μs** | **123.0469** | **123.0469** | **123.0469** | **550.67 KB** |
| **Fit**    | **10000**      | **Hc3**        | **1,063.79 μs** |  **29.490 μs** | **1.616 μs** | **123.0469** | **123.0469** | **123.0469** | **550.67 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.SerialCorrelationBenchmarks-report-github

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

| Method                         | SampleSize | Mean       | Error     | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------- |----------- |-----------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| **LodestarAutocorrelation**        | **200**        |   **4.459 μs** | **0.3236 μs** | **0.0177 μs** |  **1.00** |    **0.00** | **0.1526** |    **2624 B** |        **1.00** |
| CortexAutocorrelation          | 200        |  11.579 μs | 1.1401 μs | 0.0625 μs |  2.60 |    0.02 |      - |     192 B |        0.07 |
| LodestarPartialAutocorrelation | 200        |   5.280 μs | 0.6159 μs | 0.0338 μs |  1.18 |    0.01 | 0.1678 |    2816 B |        1.07 |
| CortexPartialAutocorrelation   | 200        |  12.184 μs | 0.6266 μs | 0.0343 μs |  2.73 |    0.01 | 0.0458 |     768 B |        0.29 |
| LodestarLjungBox               | 200        |   5.096 μs | 1.2892 μs | 0.0707 μs |  1.14 |    0.01 | 0.1373 |    2344 B |        0.89 |
| CortexLjungBox                 | 200        |  11.662 μs | 0.2565 μs | 0.0141 μs |  2.62 |    0.01 |      - |     224 B |        0.09 |
|                                |            |            |           |           |       |         |        |           |             |
| **LodestarAutocorrelation**        | **2000**       |  **49.380 μs** | **1.1821 μs** | **0.0648 μs** |  **1.00** |    **0.00** | **0.9766** |   **17024 B** |        **1.00** |
| CortexAutocorrelation          | 2000       | 120.998 μs | 1.4145 μs | 0.0775 μs |  2.45 |    0.00 |      - |     192 B |        0.01 |
| LodestarPartialAutocorrelation | 2000       |  49.863 μs | 0.8198 μs | 0.0449 μs |  1.01 |    0.00 | 0.9766 |   17216 B |        1.01 |
| CortexPartialAutocorrelation   | 2000       | 121.574 μs | 3.0866 μs | 0.1692 μs |  2.46 |    0.00 |      - |     768 B |        0.05 |
| LodestarLjungBox               | 2000       |  50.184 μs | 0.7302 μs | 0.0400 μs |  1.02 |    0.00 | 0.9766 |   16744 B |        0.98 |
| CortexLjungBox                 | 2000       | 120.972 μs | 2.7341 μs | 0.1499 μs |  2.45 |    0.00 |      - |     224 B |        0.01 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.StationarityBenchmarks-report-github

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

| Method                        | SampleSize | Mean       | Error      | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------------------------ |----------- |-----------:|-----------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **LodestarAugmentedDickeyFuller** | **200**        |   **7.767 μs** |  **1.3506 μs** | **0.0740 μs** |  **1.00** |    **0.01** |   **1.4648** |   **0.0381** |        **-** |   **23.94 KB** |        **1.00** |
| LodestarAdfAutolag            | 200        |  30.010 μs |  5.9180 μs | 0.3244 μs |  3.86 |    0.05 |   4.0588 |   0.5493 |        - |   66.62 KB |        2.78 |
| CortexAugmentedDickeyFuller   | 200        |  25.073 μs |  1.8794 μs | 0.1030 μs |  3.23 |    0.03 |   0.9766 |   0.0305 |        - |   16.18 KB |        0.68 |
| LodestarKpss                  | 200        |   3.948 μs |  0.1042 μs | 0.0057 μs |  0.51 |    0.00 |   0.0992 |        - |        - |    1.69 KB |        0.07 |
| CortexKpss                    | 200        |   4.047 μs |  0.4969 μs | 0.0272 μs |  0.52 |    0.01 |   0.2060 |        - |        - |    3.43 KB |        0.14 |
| LodestarDecompose             | 200        |   1.572 μs |  0.2326 μs | 0.0128 μs |  0.20 |    0.00 |   0.3967 |   0.0038 |        - |     6.5 KB |        0.27 |
| CortexDecompose               | 200        |   2.837 μs |  0.4694 μs | 0.0257 μs |  0.37 |    0.00 |   0.4997 |   0.0076 |        - |    8.16 KB |        0.34 |
|                               |            |            |            |           |       |         |          |          |          |            |             |
| **LodestarAugmentedDickeyFuller** | **2000**       | **117.176 μs** | **13.8409 μs** | **0.7587 μs** |  **1.00** |    **0.01** |  **30.2734** |  **30.2734** |  **30.2734** |  **234.89 KB** |        **1.00** |
| LodestarAdfAutolag            | 2000       | 931.961 μs | 69.9346 μs | 3.8334 μs |  7.95 |    0.05 | 249.0234 | 249.0234 | 249.0234 | 1001.33 KB |        4.26 |
| CortexAugmentedDickeyFuller   | 2000       | 295.234 μs |  7.4948 μs | 0.4108 μs |  2.52 |    0.01 |  30.2734 |  30.2734 |  30.2734 |  142.76 KB |        0.61 |
| LodestarKpss                  | 2000       |  96.554 μs |  3.0991 μs | 0.1699 μs |  0.82 |    0.00 |   0.8545 |        - |        - |   15.75 KB |        0.07 |
| CortexKpss                    | 2000       |  98.440 μs | 11.2754 μs | 0.6180 μs |  0.84 |    0.01 |   1.8311 |        - |        - |   31.55 KB |        0.13 |
| LodestarDecompose             | 2000       |  14.460 μs |  2.7837 μs | 0.1526 μs |  0.12 |    0.00 |   3.8300 |   0.4120 |        - |   62.75 KB |        0.27 |
| CortexDecompose               | 2000       |  31.344 μs |  3.3401 μs | 0.1831 μs |  0.27 |    0.00 |   4.7913 |   0.4578 |        - |   78.48 KB |        0.33 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.VectorAutoregressionBenchmarks-report-github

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

| Method | SampleSize | Variables | Lags | Mean        | Error      | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|------- |----------- |---------- |----- |------------:|-----------:|----------:|---------:|---------:|---------:|-----------:|
| **Fit**    | **500**        | **2**         | **1**    |    **17.56 μs** |   **1.005 μs** |  **0.055 μs** |   **2.9602** |   **0.3662** |        **-** |   **48.54 KB** |
| **Fit**    | **500**        | **2**         | **4**    |    **39.13 μs** |   **3.696 μs** |  **0.203 μs** |   **5.8594** |   **1.8921** |        **-** |    **96.3 KB** |
| **Fit**    | **500**        | **5**         | **1**    |    **54.19 μs** |   **8.813 μs** |  **0.483 μs** |   **6.7139** |   **1.6479** |        **-** |  **109.95 KB** |
| **Fit**    | **500**        | **5**         | **4**    |   **165.37 μs** |  **37.761 μs** |  **2.070 μs** |  **14.1602** |   **6.8359** |        **-** |  **234.35 KB** |
| **Fit**    | **5000**       | **2**         | **1**    |   **216.78 μs** |  **44.847 μs** |  **2.458 μs** |  **73.9746** |  **73.9746** |  **73.9746** |  **470.46 KB** |
| **Fit**    | **5000**       | **2**         | **4**    |   **568.99 μs** |  **59.767 μs** |  **3.276 μs** | **221.6797** | **221.6797** | **221.6797** |   **940.2 KB** |
| **Fit**    | **5000**       | **5**         | **1**    |   **734.91 μs** |  **91.046 μs** |  **4.991 μs** | **142.5781** | **142.5781** | **142.5781** | **1059.26 KB** |
| **Fit**    | **5000**       | **5**         | **4**    | **2,304.44 μs** | **391.574 μs** | **21.463 μs** | **496.0938** | **496.0938** | **496.0938** | **2238.59 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.WeightedLeastSquaresBenchmarks-report-github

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

| Method       | SampleSize | Mean         | Error         | StdDev     | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated   | Alloc Ratio |
|------------- |----------- |-------------:|--------------:|-----------:|------:|--------:|----------:|----------:|----------:|------------:|------------:|
| **Lodestar_Wls** | **200**        |     **47.06 μs** |     **17.941 μs** |   **0.983 μs** |  **1.00** |    **0.03** |    **0.1831** |         **-** |         **-** |     **3.43 KB** |        **1.00** |
| MathNet_Wls  | 200        |     19.06 μs |      1.769 μs |   0.097 μs |  0.41 |    0.01 |    3.6926 |    0.1526 |         - |    58.26 KB |       16.99 |
|              |            |              |               |            |       |         |           |           |           |             |             |
| **Lodestar_Wls** | **2000**       |    **135.02 μs** |     **12.381 μs** |   **0.679 μs** |  **1.00** |    **0.01** |    **0.9766** |         **-** |         **-** |    **17.49 KB** |        **1.00** |
| MathNet_Wls  | 2000       |    119.33 μs |     21.883 μs |   1.200 μs |  0.88 |    0.01 |   33.2031 |   13.1836 |         - |   508.31 KB |       29.06 |
|              |            |              |               |            |       |         |           |           |           |             |             |
| **Lodestar_Wls** | **20000**      |    **974.58 μs** |    **129.166 μs** |   **7.080 μs** |  **1.00** |    **0.01** |   **46.8750** |   **46.8750** |   **46.8750** |    **158.5 KB** |        **1.00** |
| MathNet_Wls  | 20000      |  1,692.70 μs |  3,746.701 μs | 205.369 μs |  1.74 |    0.18 | 1000.0000 | 1000.0000 | 1000.0000 |  5028.98 KB |       31.73 |
|              |            |              |               |            |       |         |           |           |           |             |             |
| **Lodestar_Wls** | **200000**     |  **9,623.37 μs** |    **629.968 μs** |  **34.531 μs** |  **1.00** |    **0.00** |   **93.7500** |   **93.7500** |   **93.7500** |  **1564.71 KB** |        **1.00** |
| MathNet_Wls  | 200000     | 18,288.74 μs | 17,473.743 μs | 957.795 μs |  1.90 |    0.09 |  812.5000 |  812.5000 |  812.5000 | 50026.24 KB |       31.97 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Survival.Benchmarks.CoxBenchmarks-report-github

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

| Method | SampleSize | Covariates | Mean        | Error       | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|------- |----------- |----------- |------------:|------------:|----------:|---------:|---------:|---------:|-----------:|
| **Fit**    | **1000**       | **2**          |    **433.5 μs** |    **27.48 μs** |   **1.51 μs** |   **8.3008** |   **0.9766** |        **-** |  **140.32 KB** |
| **Fit**    | **1000**       | **8**          |  **1,929.9 μs** |   **267.43 μs** |  **14.66 μs** |  **11.7188** |   **1.9531** |        **-** |  **201.32 KB** |
| **Fit**    | **10000**      | **2**          |  **5,116.8 μs** |    **72.60 μs** |   **3.98 μs** | **164.0625** | **164.0625** | **164.0625** | **1248.62 KB** |
| **Fit**    | **10000**      | **8**          | **16,850.2 μs** | **3,561.47 μs** | **195.22 μs** | **281.2500** | **250.0000** | **250.0000** | **1737.36 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Survival.Benchmarks.SurvivalBenchmarks-report-github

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

| Method              | SampleSize | DistinctPercent | Mean         | Error        | StdDev     | Ratio | Gen0      | Gen1      | Gen2     | Allocated  | Alloc Ratio |
|-------------------- |----------- |---------------- |-------------:|-------------:|-----------:|------:|----------:|----------:|---------:|-----------:|------------:|
| **KaplanMeierEstimate** | **1000**       | **4**               |     **16.15 μs** |     **3.184 μs** |   **0.175 μs** |  **1.00** |    **0.9766** |         **-** |        **-** |   **15.98 KB** |        **1.00** |
| NelsonAalenEstimate | 1000       | 4               |     14.27 μs |     3.098 μs |   0.170 μs |  0.88 |    0.9308 |    0.0153 |        - |   15.27 KB |        0.96 |
| LogRankTest         | 1000       | 4               |     21.25 μs |     1.530 μs |   0.084 μs |  1.32 |    1.6174 |    0.0610 |        - |   26.84 KB |        1.68 |
|                     |            |                 |              |              |            |       |           |           |          |            |             |
| **KaplanMeierEstimate** | **1000**       | **100**             |     **57.99 μs** |     **2.208 μs** |   **0.121 μs** |  **1.00** |    **4.3945** |    **0.4883** |        **-** |      **72 KB** |        **1.00** |
| NelsonAalenEstimate | 1000       | 100             |     23.62 μs |     7.090 μs |   0.389 μs |  0.41 |    3.7842 |    0.3967 |        - |    62.2 KB |        0.86 |
| LogRankTest         | 1000       | 100             |     48.01 μs |     0.944 μs |   0.052 μs |  0.83 |    2.9907 |    0.3052 |        - |   49.57 KB |        0.69 |
|                     |            |                 |              |              |            |       |           |           |          |            |             |
| **KaplanMeierEstimate** | **100000**     | **4**               |  **8,681.08 μs** |   **264.945 μs** |  **14.523 μs** |  **1.00** |  **328.1250** |  **312.5000** | **312.5000** | **1517.93 KB** |        **1.00** |
| NelsonAalenEstimate | 100000     | 4               |  8,414.33 μs |   620.725 μs |  34.024 μs |  0.97 |  328.1250 |  312.5000 | 312.5000 | 1455.33 KB |        0.96 |
| LogRankTest         | 100000     | 4               |  9,856.83 μs | 1,175.700 μs |  64.444 μs |  1.14 |  484.3750 |  484.3750 | 484.3750 | 2598.82 KB |        1.71 |
|                     |            |                 |              |              |            |       |           |           |          |            |             |
| **KaplanMeierEstimate** | **100000**     | **100**             | **15,242.13 μs** | **2,057.031 μs** | **112.753 μs** |  **1.00** | **1125.0000** | **1109.3750** | **968.7500** | **6650.01 KB** |        **1.00** |
| NelsonAalenEstimate | 100000     | 100             | 12,296.66 μs | 3,536.926 μs | 193.871 μs |  0.81 |  843.7500 |  812.5000 | 687.5000 | 5660.23 KB |        0.85 |
| LogRankTest         | 100000     | 100             | 16,278.89 μs | 2,284.280 μs | 125.209 μs |  1.07 |  500.0000 |  500.0000 | 500.0000 | 4916.39 KB |        0.74 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RobustScalerSparseBenchmarks-report-github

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

| Method | Shape        | Mean     | Error     | StdDev   | Gen0    | Gen1    | Gen2    | Allocated |
|------- |------------- |---------:|----------:|---------:|--------:|--------:|--------:|----------:|
| **Fit**    | **2000x2000x20** | **28.17 ms** |  **5.328 ms** | **0.292 ms** | **93.7500** | **93.7500** | **93.7500** | **367.51 KB** |
| **Fit**    | **500x20000x5**  | **44.15 ms** | **13.505 ms** | **0.740 ms** |       **-** |       **-** |       **-** | **414.36 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TransformerIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  Job-OJIJKZ : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

LaunchCount=1
```

<!-- markdownlint-disable MD060 -->

| Method                      | Job        | InvocationCount | IterationCount | RunStrategy | UnrollFactor | WarmupCount | RowCount | Mean         | Error        | StdDev       | Median       | Ratio  | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|---------------------------- |----------- |---------------- |--------------- |------------ |------------- |------------ |--------- |-------------:|-------------:|-------------:|-------------:|-------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Normalize**          | **Job-OJIJKZ** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **1000**     |     **55.43 μs** |     **1.935 μs** |     **1.987 μs** |     **54.59 μs** |   **1.00** |    **0.05** |        **-** |        **-** |        **-** |   **31.99 KB** |        **1.00** |
| Lodestar_Polynomial         | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 1000     |     86.69 μs |     0.996 μs |     1.147 μs |     86.35 μs |   1.57 |    0.06 |        - |        - |        - |  118.16 KB |        3.69 |
| Lodestar_Discretize         | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 1000     |    189.17 μs |    12.492 μs |    14.386 μs |    190.16 μs |   3.42 |    0.28 |        - |        - |        - |  156.99 KB |        4.91 |
| Lodestar_Discretize_64Bins  | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 1000     |    273.81 μs |    16.555 μs |    19.065 μs |    262.82 μs |   4.95 |    0.37 |        - |        - |        - |   31.99 KB |        1.00 |
| Lodestar_Discretize_Fit     | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,013.20 μs |    14.654 μs |    16.288 μs |  1,011.23 μs |  18.30 |    0.66 |        - |        - |        - |   33.98 KB |        1.06 |
| Lodestar_Quantile           | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,572.75 μs |    10.792 μs |    11.996 μs |  1,572.84 μs |  28.41 |    0.95 |        - |        - |        - |   31.99 KB |        1.00 |
| Lodestar_Quantile_Fit       | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,078.20 μs |    15.223 μs |    16.288 μs |  1,078.53 μs |  19.47 |    0.70 |        - |        - |        - |  110.84 KB |        3.46 |
| Lodestar_Power              | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 1000     |    218.21 μs |     9.353 μs |    10.396 μs |    214.55 μs |   3.94 |    0.22 |        - |        - |        - |   31.99 KB |        1.00 |
| Lodestar_Power_Fit          | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,855.17 μs |    15.418 μs |    16.497 μs |  1,851.57 μs |  33.51 |    1.14 |        - |        - |        - |  135.77 KB |        4.24 |
| Lodestar_KnnImpute          | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 1000     | 13,687.00 μs | 5,362.761 μs | 6,175.764 μs |  9,344.39 μs | 247.20 |  109.23 |        - |        - |        - |  103.87 KB |        3.25 |
| MlNet_NormalizeLpNorm_Read  | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,251.58 μs |    74.404 μs |    79.611 μs |  1,258.61 μs |  22.60 |    1.58 |        - |        - |        - |  289.47 KB |        9.05 |
| MlNet_NormalizeBinning_Read | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 1000     |  3,012.98 μs |   136.073 μs |   145.597 μs |  3,001.56 μs |  54.42 |    3.12 |        - |        - |        - |   425.8 KB |       13.31 |
|                             |            |                 |                |             |              |             |          |              |              |              |              |        |         |          |          |          |            |             |
| Lodestar_Normalize          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     13.84 μs |     0.999 μs |     0.055 μs |     13.82 μs |   1.00 |    0.00 |   1.9073 |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Polynomial         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     83.52 μs |     6.901 μs |     0.378 μs |     83.41 μs |   6.03 |    0.03 |  36.9873 |  36.9873 |  36.9873 |  117.47 KB |        3.76 |
| Lodestar_Discretize         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    136.78 μs |    11.618 μs |     0.637 μs |    136.59 μs |   9.88 |    0.05 |  49.8047 |  49.8047 |  49.8047 |  156.31 KB |        5.00 |
| Lodestar_Discretize_64Bins  | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     75.55 μs |     2.505 μs |     0.137 μs |     75.50 μs |   5.46 |    0.02 |   1.8311 |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Discretize_Fit     | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     72.29 μs |   148.111 μs |     8.118 μs |     71.04 μs |   5.22 |    0.51 |   2.0142 |   0.0610 |        - |   33.26 KB |        1.06 |
| Lodestar_Quantile           | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    467.23 μs |    25.064 μs |     1.374 μs |    467.34 μs |  33.75 |    0.14 |   1.4648 |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Quantile_Fit       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    205.61 μs |    59.198 μs |     3.245 μs |    205.70 μs |  14.85 |    0.21 |   6.5918 |   0.9766 |        - |   110.1 KB |        3.52 |
| Lodestar_Power              | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    142.32 μs |     2.800 μs |     0.153 μs |    142.33 μs |  10.28 |    0.04 |   1.7090 |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Power_Fit          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    711.21 μs |   104.228 μs |     5.713 μs |    708.55 μs |  51.37 |    0.40 |   7.8125 |        - |        - |  134.99 KB |        4.32 |
| Lodestar_KnnImpute          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  8,747.68 μs | 2,346.611 μs |   128.626 μs |  8,680.25 μs | 631.89 |    8.33 |        - |        - |        - |  103.16 KB |        3.30 |
| MlNet_NormalizeLpNorm_Read  | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    271.88 μs |    17.216 μs |     0.944 μs |    271.84 μs |  19.64 |    0.09 |  19.0430 |  18.5547 |   0.4883 |  297.94 KB |        9.53 |
| MlNet_NormalizeBinning_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  1,022.44 μs | 1,178.028 μs |    64.572 μs |  1,029.86 μs |  73.86 |    4.05 |  42.9688 |   5.8594 |        - |  702.07 KB |       22.45 |
|                             |            |                 |                |             |              |             |          |              |              |              |              |        |         |          |          |          |            |             |
| **Lodestar_Normalize**          | **Job-OJIJKZ** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **20000**    |    **492.73 μs** |    **14.204 μs** |    **15.199 μs** |    **489.00 μs** |   **1.00** |    **0.04** |        **-** |        **-** |        **-** |  **625.09 KB** |        **1.00** |
| Lodestar_Polynomial         | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 20000    |  1,657.32 μs |    20.753 μs |    23.067 μs |  1,663.03 μs |   3.37 |    0.11 |        - |        - |        - | 2344.73 KB |        3.75 |
| Lodestar_Discretize         | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 20000    |  3,655.78 μs |    38.070 μs |    43.842 μs |  3,646.56 μs |   7.43 |    0.23 |        - |        - |        - | 3125.74 KB |        5.00 |
| Lodestar_Discretize_64Bins  | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 20000    |  4,559.28 μs |    26.514 μs |    29.470 μs |  4,552.39 μs |   9.26 |    0.28 |        - |        - |        - |  625.74 KB |        1.00 |
| Lodestar_Discretize_Fit     | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 20000    | 11,213.46 μs | 5,635.559 μs | 6,489.918 μs |  6,150.77 μs |  22.78 |   12.89 |        - |        - |        - |  627.73 KB |        1.00 |
| Lodestar_Quantile           | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 20000    | 10,930.93 μs |   751.021 μs |   737.603 μs | 10,611.58 μs |  22.20 |    1.59 |        - |        - |        - |  625.74 KB |        1.00 |
| Lodestar_Quantile_Fit       | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 20000    | 11,595.37 μs | 5,661.631 μs | 6,519.943 μs |  6,865.11 μs |  23.55 |   12.95 |        - |        - |        - |  704.59 KB |        1.13 |
| Lodestar_Power              | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 20000    |  3,058.60 μs |    20.221 μs |    22.476 μs |  3,059.91 μs |   6.21 |    0.19 |        - |        - |        - |  625.74 KB |        1.00 |
| Lodestar_Power_Fit          | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 20000    | 14,230.20 μs |    79.639 μs |    78.216 μs | 14,232.43 μs |  28.91 |    0.86 |        - |        - |        - |  2659.2 KB |        4.25 |
| Lodestar_KnnImpute          | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 20000    |  9,739.22 μs |    40.540 μs |    45.060 μs |  9,731.28 μs |  19.78 |    0.59 |        - |        - |        - |  105.37 KB |        0.17 |
| MlNet_NormalizeLpNorm_Read  | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 20000    | 11,537.72 μs | 2,633.702 μs | 2,818.032 μs | 11,864.25 μs |  23.44 |    5.62 |        - |        - |        - |  545.55 KB |        0.87 |
| MlNet_NormalizeBinning_Read | Job-OJIJKZ | 1               | 20             | Throughput  | 1            | 5           | 20000    | 28,784.00 μs | 2,629.270 μs | 2,700.066 μs | 28,119.38 μs |  58.47 |    5.60 |        - |        - |        - | 2073.52 KB |        3.32 |
|                             |            |                 |                |             |              |             |          |              |              |              |              |        |         |          |          |          |            |             |
| Lodestar_Normalize          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    693.04 μs |    27.757 μs |     1.521 μs |    693.50 μs |   1.00 |    0.00 | 199.2188 | 199.2188 | 199.2188 |  625.16 KB |        1.00 |
| Lodestar_Polynomial         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    698.94 μs |   184.076 μs |    10.090 μs |    703.50 μs |   1.01 |    0.01 | 291.0156 | 291.0156 | 291.0156 | 2346.28 KB |        3.75 |
| Lodestar_Discretize         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  3,171.92 μs |   249.244 μs |    13.662 μs |  3,168.64 μs |   4.58 |    0.02 | 996.0938 | 996.0938 | 996.0938 | 3125.68 KB |        5.00 |
| Lodestar_Discretize_64Bins  | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,924.31 μs |    49.731 μs |     2.726 μs |  1,923.92 μs |   2.78 |    0.01 | 199.2188 | 199.2188 | 199.2188 |  625.16 KB |        1.00 |
| Lodestar_Discretize_Fit     | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  5,801.67 μs |   396.010 μs |    21.707 μs |  5,812.03 μs |   8.37 |    0.03 | 195.3125 | 195.3125 | 195.3125 |  627.14 KB |        1.00 |
| Lodestar_Quantile           | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 10,428.22 μs |   938.916 μs |    51.465 μs | 10,417.85 μs |  15.05 |    0.07 | 187.5000 | 187.5000 | 187.5000 |  625.16 KB |        1.00 |
| Lodestar_Quantile_Fit       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  5,946.63 μs |   190.082 μs |    10.419 μs |  5,952.00 μs |   8.58 |    0.02 | 195.3125 | 195.3125 | 195.3125 |  703.99 KB |        1.13 |
| Lodestar_Power              | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  3,278.67 μs |   276.727 μs |    15.168 μs |  3,283.50 μs |   4.73 |    0.02 | 199.2188 | 199.2188 | 199.2188 |  625.16 KB |        1.00 |
| Lodestar_Power_Fit          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 13,422.67 μs |   823.605 μs |    45.145 μs | 13,410.62 μs |  19.37 |    0.07 | 750.0000 | 750.0000 | 750.0000 | 2662.35 KB |        4.26 |
| Lodestar_KnnImpute          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  9,136.45 μs |   293.865 μs |    16.108 μs |  9,136.23 μs |  13.18 |    0.03 |        - |        - |        - |  104.66 KB |        0.17 |
| MlNet_NormalizeLpNorm_Read  | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  2,368.96 μs |   777.847 μs |    42.636 μs |  2,359.91 μs |   3.42 |    0.05 |  27.3438 |  11.7188 |        - |  467.97 KB |        0.75 |
| MlNet_NormalizeBinning_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 10,767.87 μs | 1,105.400 μs |    60.591 μs | 10,756.40 μs |  15.54 |    0.08 | 265.6250 | 218.7500 | 187.5000 | 2132.98 KB |        3.41 |

<!-- markdownlint-enable MD060 -->

## Against rapidfuzz, in this same run

Both sides on this VM in these minutes, which is what makes the ratio readable where the absolutes are not.

- `transformers`
- `glm`
- `var`
- `iv`
- `panel`
- `onehot`
- `survival-family`
- `cox-extended`
- `survival-parametric`
- `survival-aalen`
- `ols`

### compare-cox-extended

```text
Python: {'lifelines': '0.30.3', 'numpy': '2.5.4'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| stratified_weighted_1000 | 0.819 | 124.258 | 151.66x | 0.819 | 124.253 | 151.66x |
| ridge_robust_1000 | 0.903 | 114.157 | 126.47x | 0.903 | 114.146 | 126.46x |
| lasso_1000 | 6.353 | 1064.813 | 167.61x | 6.353 | 1064.752 | 167.61x |
| ph_test_1000 | 0.134 | 20.601 | 154.22x | 0.134 | 20.599 | 154.22x |
| predict_survival_1000 | 0.031 | 1.783 | 56.95x | 0.031 | 1.783 | 56.96x |
| time_varying_1000 | 68.817 | 344.633 | 5.01x | 68.820 | 344.607 | 5.01x |
| stratified_weighted_10000 | 8.805 | 696.598 | 79.12x | 8.847 | 696.561 | 78.73x |
| ridge_robust_10000 | 9.888 | 1095.167 | 110.75x | 10.148 | 1095.125 | 107.92x |
| lasso_10000 | 57.314 | 7050.690 | 123.02x | 57.360 | 7050.283 | 122.91x |
| ph_test_10000 | 2.053 | 203.089 | 98.94x | 2.138 | 203.081 | 95.00x |
| predict_survival_10000 | 0.032 | 1.800 | 55.95x | 0.032 | 1.800 | 55.95x |
| time_varying_10000 | 2559.190 | 5173.460 | 2.02x | 2560.002 | 5173.078 | 2.02x |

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
| glm_negative_binomial_n1000 | 0.402 | 3.321 | 8.27x | 0.402 | 3.321 | 8.27x |
| glm_gamma_n1000 | 0.482 | 4.131 | 8.57x | 0.482 | 4.130 | 8.57x |
| glm_poisson_exposure_n1000 | 0.402 | 3.879 | 9.65x | 0.402 | 3.879 | 9.65x |
| mnlogit_n1000 | 0.795 | 17.762 | 22.33x | 0.795 | 17.762 | 22.34x |
| glm_negative_binomial_n10000 | 3.580 | 12.525 | 3.50x | 3.589 | 12.523 | 3.49x |
| glm_gamma_n10000 | 4.154 | 12.959 | 3.12x | 4.165 | 12.957 | 3.11x |
| glm_poisson_exposure_n10000 | 4.382 | 13.001 | 2.97x | 4.391 | 13.000 | 2.96x |
| mnlogit_n10000 | 8.061 | 96.326 | 11.95x | 8.068 | 96.316 | 11.94x |
| glm_negative_binomial_n100000 | 36.864 | 145.476 | 3.95x | 37.378 | 569.565 | 15.24x |
| glm_gamma_n100000 | 43.491 | 157.156 | 3.61x | 43.799 | 605.942 | 13.83x |
| glm_poisson_exposure_n100000 | 55.647 | 131.818 | 2.37x | 56.333 | 526.225 | 9.34x |
| mnlogit_n100000 | 80.917 | 873.857 | 10.80x | 80.967 | 1579.923 | 19.51x |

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
| 2sls_robust_n1000 | 1.633 | 52.567 | 32.19x | 1.633 | 52.562 | 32.19x |
| liml_robust_n1000 | 1.780 | 53.016 | 29.78x | 1.780 | 53.013 | 29.78x |
| gmm_robust_n1000 | 1.646 | 52.154 | 31.69x | 1.646 | 52.152 | 31.68x |
| 2sls_kernel_n1000 | 9.921 | 55.726 | 5.62x | 9.920 | 55.724 | 5.62x |
| 2sls_clustered_n1000 | 1.585 | 54.927 | 34.65x | 1.585 | 54.926 | 34.65x |
| 2sls_robust_n10000 | 16.798 | 230.627 | 13.73x | 17.338 | 461.098 | 26.59x |
| liml_robust_n10000 | 18.265 | 237.443 | 13.00x | 18.834 | 474.923 | 25.22x |
| gmm_robust_n10000 | 16.831 | 222.944 | 13.25x | 17.359 | 445.804 | 25.68x |
| 2sls_kernel_n10000 | 106.793 | 252.850 | 2.37x | 107.269 | 505.337 | 4.71x |
| 2sls_clustered_n10000 | 16.153 | 243.105 | 15.05x | 16.581 | 485.639 | 29.29x |
| 2sls_robust_n100000 | 186.963 | 2506.416 | 13.41x | 190.091 | 7744.916 | 40.74x |
| liml_robust_n100000 | 198.659 | 2475.011 | 12.46x | 202.440 | 7691.761 | 38.00x |
| gmm_robust_n100000 | 186.103 | 2426.619 | 13.04x | 190.454 | 7498.018 | 39.37x |
| 2sls_kernel_n100000 | 4028.536 | 3239.604 | 0.80x | 4031.666 | 10123.527 | 2.51x |
| 2sls_clustered_n100000 | 169.647 | 2713.999 | 16.00x | 171.946 | 8707.022 | 50.64x |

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
| ols_summary_n1000 | 0.088 | 2.917 | 33.05x | 0.088 | 2.917 | 33.05x |
| ols_hac_n1000 | 0.188 | 3.409 | 18.10x | 0.188 | 3.409 | 18.11x |
| ols_cluster_n1000 | 0.062 | 3.447 | 55.27x | 0.062 | 3.447 | 55.27x |
| ols_summary_n10000 | 0.453 | 11.423 | 25.22x | 0.453 | 11.423 | 25.22x |
| ols_hac_n10000 | 1.908 | 12.617 | 6.61x | 1.915 | 12.617 | 6.59x |
| ols_cluster_n10000 | 0.608 | 12.991 | 21.37x | 0.611 | 12.990 | 21.25x |
| ols_summary_n100000 | 4.351 | 116.091 | 26.68x | 4.373 | 463.088 | 105.90x |
| ols_hac_n100000 | 19.752 | 127.221 | 6.44x | 20.247 | 507.323 | 25.06x |
| ols_cluster_n100000 | 6.965 | 132.356 | 19.00x | 7.270 | 527.424 | 72.55x |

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
| sparse_10000 | 1.678 | 4.309 | 2.57x | 1.681 | 4.309 | 2.56x |
| sparse_infrequent_10000 | 2.116 | 4.646 | 2.20x | 2.120 | 4.646 | 2.19x |
| sparse_100000 | 17.026 | 31.244 | 1.84x | 17.546 | 31.234 | 1.78x |
| sparse_infrequent_100000 | 18.821 | 26.109 | 1.39x | 19.269 | 26.106 | 1.35x |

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
| fe_entity_n1000 | 0.271 | 19.132 | 70.57x | 0.271 | 19.132 | 70.58x |
| fe_twoway_clustered_n1000 | 0.438 | 30.707 | 70.13x | 0.438 | 30.705 | 70.13x |
| fe_kernel_n1000 | 0.285 | 19.811 | 69.52x | 0.285 | 19.810 | 69.52x |
| between_robust_n1000 | 0.156 | 18.764 | 120.06x | 0.156 | 18.762 | 120.06x |
| first_difference_robust_n1000 | 0.292 | 22.350 | 76.58x | 0.292 | 22.349 | 76.58x |
| random_effects_n1000 | 0.277 | 25.746 | 93.10x | 0.277 | 25.744 | 93.09x |
| fe_entity_n10000 | 2.680 | 28.849 | 10.76x | 2.788 | 28.848 | 10.35x |
| fe_twoway_clustered_n10000 | 4.829 | 55.564 | 11.51x | 5.160 | 111.012 | 21.51x |
| fe_kernel_n10000 | 2.955 | 30.141 | 10.20x | 3.009 | 30.117 | 10.01x |
| between_robust_n10000 | 1.554 | 28.334 | 18.23x | 1.560 | 28.331 | 18.16x |
| first_difference_robust_n10000 | 2.997 | 33.751 | 11.26x | 3.012 | 33.747 | 11.20x |
| random_effects_n10000 | 2.842 | 38.764 | 13.64x | 2.881 | 38.735 | 13.44x |
| fe_entity_n100000 | 33.435 | 183.933 | 5.50x | 35.176 | 734.423 | 20.88x |
| fe_twoway_clustered_n100000 | 50.553 | 356.220 | 7.05x | 52.440 | 1282.509 | 24.46x |
| fe_kernel_n100000 | 34.331 | 169.968 | 4.95x | 34.976 | 666.120 | 19.05x |
| between_robust_n100000 | 19.383 | 163.721 | 8.45x | 20.041 | 535.712 | 26.73x |
| first_difference_robust_n100000 | 33.699 | 193.390 | 5.74x | 35.475 | 769.488 | 21.69x |
| random_effects_n100000 | 35.356 | 231.196 | 6.54x | 36.719 | 910.133 | 24.79x |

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
| fit_1000 | 0.657 | 83.405 | 126.97x | 0.657 | 331.196 | 504.22x |
| fit_penalised_weighted_1000 | 0.654 | 91.885 | 140.50x | 0.654 | 366.739 | 560.85x |
| predict_survival_1000 | 0.836 | 2.313 | 2.77x | 0.841 | 2.313 | 2.75x |
| fit_10000 | 7.335 | 619.607 | 84.48x | 7.609 | 993.927 | 130.62x |
| fit_penalised_weighted_10000 | 7.324 | 644.472 | 87.99x | 7.603 | 1023.157 | 134.56x |
| predict_survival_10000 | 3.349 | 4.896 | 1.46x | 3.586 | 19.542 | 5.45x |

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
| logrank_wilcoxon_weighted_1000 | 0.027 | 13.717 | 513.28x | 0.027 | 13.715 | 513.24x |
| logrank_fleming_harrington_1000 | 0.035 | 20.889 | 594.09x | 0.035 | 20.887 | 594.08x |
| multigroup_1000 | 0.116 | 28.019 | 241.93x | 0.116 | 28.017 | 241.93x |
| pairwise_1000 | 0.312 | 144.998 | 465.29x | 0.312 | 144.991 | 465.33x |
| rmst_1000 | 0.089 | 1272.517 | 14224.14x | 0.089 | 1272.409 | 14224.06x |
| fixed_point_1000 | 0.036 | 14.897 | 408.28x | 0.036 | 14.896 | 408.28x |
| concordance_1000 | 0.049 | 8.192 | 166.41x | 0.049 | 8.192 | 166.42x |
| logrank_wilcoxon_weighted_10000 | 0.338 | 15.494 | 45.90x | 0.338 | 15.494 | 45.90x |
| logrank_fleming_harrington_10000 | 0.418 | 24.886 | 59.53x | 0.418 | 24.884 | 59.52x |
| multigroup_10000 | 2.486 | 40.867 | 16.44x | 2.490 | 40.867 | 16.41x |
| pairwise_10000 | 4.789 | 165.263 | 34.51x | 4.789 | 165.256 | 34.51x |
| rmst_10000 | 1.839 | 1358.165 | 738.49x | 1.875 | 1358.076 | 724.16x |
| fixed_point_10000 | 0.408 | 17.355 | 42.54x | 0.408 | 17.354 | 42.54x |
| concordance_10000 | 2.374 | 99.777 | 42.02x | 2.375 | 99.774 | 42.02x |
| logrank_wilcoxon_weighted_100000 | 4.451 | 24.305 | 5.46x | 4.593 | 24.284 | 5.29x |
| logrank_fleming_harrington_100000 | 4.375 | 37.655 | 8.61x | 4.465 | 37.652 | 8.43x |
| multigroup_100000 | 11.392 | 54.679 | 4.80x | 11.593 | 54.676 | 4.72x |
| pairwise_100000 | 47.655 | 247.494 | 5.19x | 49.372 | 247.346 | 5.01x |
| rmst_100000 | 9.221 | 501.891 | 54.43x | 9.359 | 501.853 | 53.62x |
| fixed_point_100000 | 4.768 | 31.623 | 6.63x | 4.924 | 31.621 | 6.42x |
| concordance_100000 | 29.891 | 808.495 | 27.05x | 30.155 | 808.460 | 26.81x |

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
| weibull_1000 | 3.475 | 71.492 | 20.57x | 3.475 | 71.491 | 20.57x |
| loglogistic_left_1000 | 9.238 | 100.752 | 10.91x | 9.244 | 100.743 | 10.90x |
| lognormal_interval_1000 | 3.328 | 184.753 | 55.51x | 3.328 | 184.747 | 55.51x |
| generalized_gamma_1000 | 13.385 | 826.577 | 61.75x | 13.432 | 826.551 | 61.54x |
| weibull_aft_1000 | 7.100 | 131.458 | 18.52x | 7.105 | 131.454 | 18.50x |
| lognormal_aft_ridge_robust_1000 | 8.572 | 4701.117 | 548.44x | 8.676 | 4700.883 | 541.83x |
| loglogistic_aft_interval_1000 | 9.472 | 206.181 | 21.77x | 9.474 | 206.167 | 21.76x |
| breslow_fleming_harrington_1000 | 0.253 | 6.796 | 26.81x | 0.253 | 6.796 | 26.81x |
| kaplan_meier_left_1000 | 0.090 | 7.960 | 88.92x | 0.090 | 7.960 | 88.91x |
| weibull_10000 | 34.804 | 85.951 | 2.47x | 34.801 | 85.947 | 2.47x |
| loglogistic_left_10000 | 96.772 | 176.520 | 1.82x | 96.767 | 176.512 | 1.82x |
| lognormal_interval_10000 | 29.050 | 335.344 | 11.54x | 29.049 | 335.319 | 11.54x |
| generalized_gamma_10000 | 104.747 | 2090.959 | 19.96x | 104.736 | 2090.770 | 19.96x |
| weibull_aft_10000 | 68.786 | 153.746 | 2.24x | 68.786 | 153.737 | 2.23x |
| lognormal_aft_ridge_robust_10000 | 121.112 | 45078.176 | 372.20x | 121.113 | 45075.529 | 372.18x |
| loglogistic_aft_interval_10000 | 89.772 | 281.182 | 3.13x | 89.777 | 281.161 | 3.13x |
| breslow_fleming_harrington_10000 | 2.558 | 8.670 | 3.39x | 2.558 | 8.670 | 3.39x |
| kaplan_meier_left_10000 | 0.957 | 10.073 | 10.53x | 0.957 | 10.073 | 10.53x |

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
| normalize_n10000 | 0.282 | 0.456 | 1.62x | 0.283 | 0.456 | 1.61x |
| polynomial_n10000 | 0.787 | 1.009 | 1.28x | 0.791 | 1.009 | 1.28x |
| kbins_fit_n10000 | 1.453 | 2.535 | 1.74x | 1.453 | 2.535 | 1.74x |
| kbins_n10000 | 1.313 | 4.569 | 3.48x | 1.319 | 4.569 | 3.46x |
| quantile_fit_n10000 | 1.552 | 3.677 | 2.37x | 1.552 | 3.677 | 2.37x |
| quantile_n10000 | 1.846 | 1.683 | 0.91x | 1.849 | 1.683 | 0.91x |
| power_fit_n10000 | 5.907 | 126.914 | 21.48x | 5.910 | 126.909 | 21.47x |
| power_n10000 | 1.567 | 1.413 | 0.90x | 1.569 | 1.413 | 0.90x |
| knn_impute_n10000 | 7.331 | 24.057 | 3.28x | 7.330 | 95.391 | 13.01x |
| label_n10000 | 1.151 | 0.758 | 0.66x | 1.151 | 0.758 | 0.66x |
| normalize_n100000 | 1.548 | 1.847 | 1.19x | 1.971 | 1.847 | 0.94x |
| polynomial_n100000 | 3.934 | 7.093 | 1.80x | 4.826 | 7.091 | 1.47x |
| kbins_fit_n100000 | 14.705 | 8.165 | 0.56x | 15.583 | 8.165 | 0.52x |
| kbins_n100000 | 7.848 | 12.578 | 1.60x | 8.851 | 12.575 | 1.42x |
| quantile_fit_n100000 | 14.967 | 18.105 | 1.21x | 15.762 | 18.104 | 1.15x |
| quantile_n100000 | 17.136 | 14.587 | 0.85x | 17.596 | 14.587 | 0.83x |
| power_fit_n100000 | 64.274 | 807.498 | 12.56x | 67.548 | 807.465 | 11.95x |
| power_n100000 | 14.389 | 9.086 | 0.63x | 14.867 | 9.086 | 0.61x |
| knn_impute_n100000 | 7.345 | 18.826 | 2.56x | 7.345 | 75.161 | 10.23x |
| label_n100000 | 15.127 | 7.289 | 0.48x | 15.469 | 7.288 | 0.47x |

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
| var_n1000 | 0.042 | 2.622 | 61.99x | 0.042 | 2.621 | 61.99x |
| var_n10000 | 0.524 | 16.751 | 31.99x | 0.526 | 16.750 | 31.86x |
| var_n100000 | 4.538 | 158.656 | 34.96x | 4.783 | 382.493 | 79.97x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

## Asked for last

Each was cut at its phase's stop, tonight or on an earlier night and not run since, or left unsettled by a step that died. They are asked for after everything else, so one that does not fit the window takes only what the rest leave.

- `TiledCosineTopKBenchmarks`
- `TiledSparseDenseProductBenchmarks`

## Ratios that moved

Read against `bench/nightly/ratios.csv` by `tools/nightly_series.py`, under the thresholds that script sets. A ratio moves when either side of it does: read its baseline before calling a movement a regression.

**New tonight: 0.** Each of these had not moved on its previous reading.

None.

**Still away from their median: 2.** These moved on an earlier run, and their median has not caught up yet.

| class | parameters | method | kind | tonight | against | change | threshold |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| `GlsBenchmarks` | SampleSize=50 | `MathNet_Gls` | drift | 2.04 | 2.11 | -36% | 20% |
| `StationarityBenchmarks` | SampleSize=2000 | `CortexKpss` | drift | 0.84 | 0.88 | -20% | 20% |
