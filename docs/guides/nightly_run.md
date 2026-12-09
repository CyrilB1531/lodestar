# Nightly benchmark run

<!-- nightly-baseline: abe1229cdef482e03997ddd0d364e6a51afe2dd4 -->
<!-- nightly-owed: CosineTopKSelectionBenchmarks TiledCosineTopKBenchmarks TiledMinHashSignaturesBenchmarks TiledSparseDenseProductBenchmarks -->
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

- `FilteredVectorSearchBenchmarks`
- `VectorStoreChurnBenchmarks`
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

### Lodestar.Stats.Benchmarks.GlmNegativeBinomialBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.85GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | SampleSize | Mean        | Error       | StdDev   | Gen0     | Gen1     | Gen2     | Allocated  |
|------- |----------- |------------:|------------:|---------:|---------:|---------:|---------:|-----------:|
| **Fit**    | **1000**       |    **492.7 μs** |    **20.11 μs** |  **1.10 μs** |   **2.9297** |        **-** |        **-** |   **58.23 KB** |
| **Fit**    | **10000**      |  **3,085.3 μs** |   **160.04 μs** |  **8.77 μs** |  **97.6563** |  **97.6563** |  **97.6563** |  **550.45 KB** |
| **Fit**    | **100000**     | **32,261.3 μs** | **1,456.81 μs** | **79.85 μs** | **437.5000** | **437.5000** | **437.5000** | **5473.91 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.KolmogorovDurbinBenchmarks-report-github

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

| Method     | SampleSize | Mean         | Error       | StdDev    | Gen0    | Gen1    | Gen2    | Allocated |
|----------- |----------- |-------------:|------------:|----------:|--------:|--------:|--------:|----------:|
| **Asymptotic** | **100**        |     **7.303 μs** |   **0.4893 μs** | **0.0268 μs** |  **0.2823** |       **-** |       **-** |   **4.73 KB** |
| **Asymptotic** | **280**        |    **94.711 μs** |  **13.6313 μs** | **0.7472 μs** |  **1.4648** |       **-** |       **-** |   **24.7 KB** |
| **Asymptotic** | **20000**      | **1,033.954 μs** | **147.5080 μs** | **8.0854 μs** | **99.6094** | **99.6094** | **99.6094** | **352.74 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.LeastSquaresRoutingBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.89GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method            | Regressors | Mean         | Error        | StdDev      | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated   | Alloc Ratio |
|------------------ |----------- |-------------:|-------------:|------------:|------:|--------:|---------:|---------:|---------:|------------:|------------:|
| **Lodestar_Estimate** | **4**          |     **141.5 μs** |     **15.31 μs** |     **0.84 μs** |  **1.00** |    **0.01** |  **49.8047** |  **49.8047** |  **49.8047** |   **188.24 KB** |        **1.00** |
| Lodestar_Fit      | 4          |     198.0 μs |     25.31 μs |     1.39 μs |  1.40 |    0.01 |   1.9531 |        - |        - |    33.18 KB |        0.18 |
| MathNet_Qr        | 4          |     632.8 μs |     82.59 μs |     4.53 μs |  4.47 |    0.04 | 190.4297 | 190.4297 | 190.4297 |      706 KB |        3.75 |
|                   |            |              |              |             |       |         |          |          |          |             |             |
| **Lodestar_Estimate** | **250**        |  **62,078.9 μs** | **65,600.54 μs** | **3,595.79 μs** |  **1.00** |    **0.07** | **375.0000** | **375.0000** | **375.0000** |  **8865.61 KB** |        **1.00** |
| Lodestar_Fit      | 250        | 298,594.9 μs | 66,143.57 μs | 3,625.55 μs |  4.82 |    0.24 |        - |        - |        - |  3500.93 KB |        0.39 |
| MathNet_Qr        | 250        | 477,595.3 μs | 96,525.11 μs | 5,290.87 μs |  7.71 |    0.38 |        - |        - |        - | 32662.73 KB |        3.68 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ClassificationReportBenchmarks-report-github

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

| Method | Classes | Mean         | Error        | StdDev    | Gen0   | Gen1   | Allocated |
|------- |-------- |-------------:|-------------:|----------:|-------:|-------:|----------:|
| **Report** | **10**      |     **551.3 ns** |     **49.51 ns** |   **2.71 ns** | **0.1011** |      **-** |   **1.66 KB** |
| **Report** | **1000**    | **213,199.9 ns** | **11,656.70 ns** | **638.94 ns** | **7.3242** | **1.7090** | **121.55 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ClassifierCurveBenchmarks-report-github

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

| Method          | Mean     | Error    | StdDev  | Gen0      | Gen1      | Gen2      | Allocated |
|---------------- |---------:|---------:|--------:|----------:|----------:|----------:|----------:|
| Roc             | 150.4 ms | 46.19 ms | 2.53 ms |  750.0000 |  750.0000 |  750.0000 |  53.79 MB |
| PrecisionRecall | 134.8 ms | 13.46 ms | 0.74 ms | 1000.0000 | 1000.0000 | 1000.0000 |  68.66 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DecompositionWidthBenchmarks-report-github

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

| Method                     | Columns | Mean         | Error         | StdDev      | Gen0      | Gen1      | Gen2      | Allocated    |
|--------------------------- |-------- |-------------:|--------------:|------------:|----------:|----------:|----------:|-------------:|
| **TruncatedSvd_Rank20**        | **500**     |  **19,723.9 μs** |   **2,590.55 μs** |   **142.00 μs** | **3031.2500** | **3000.0000** | **3000.0000** |  **11691.44 KB** |
| TruncatedSvd_Transform     | 500     |     533.7 μs |      71.68 μs |     3.93 μs |   90.8203 |   90.8203 |   90.8203 |    312.55 KB |
| Nmf_Frobenius_Rank20       | 500     | 175,023.8 μs |  50,962.84 μs | 2,793.45 μs | 4500.0000 | 4500.0000 | 4500.0000 |  18141.62 KB |
| Nmf_KullbackLeibler_Rank20 | 500     | 239,339.6 μs |  47,273.97 μs | 2,591.25 μs | 4000.0000 | 4000.0000 | 4000.0000 |  18594.15 KB |
| **TruncatedSvd_Rank20**        | **20000**   | **141,657.3 μs** |  **40,072.39 μs** | **2,196.50 μs** | **3750.0000** | **3750.0000** | **3750.0000** | **115062.81 KB** |
| TruncatedSvd_Transform     | 20000   |     910.5 μs |      32.27 μs |     1.77 μs |   43.9453 |   43.9453 |   43.9453 |    312.54 KB |
| Nmf_Frobenius_Rank20       | 20000   | 760,146.0 μs | 107,752.82 μs | 5,906.30 μs | 5000.0000 | 5000.0000 | 5000.0000 | 166223.43 KB |
| Nmf_KullbackLeibler_Rank20 | 20000   | 589,082.5 μs |  34,912.11 μs | 1,913.65 μs | 5000.0000 | 5000.0000 | 5000.0000 | 166678.44 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FilteredVectorSearchBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 3.07GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method          | Records | Mean        | Error       | StdDev    | Gen0   | Allocated  |
|---------------- |-------- |------------:|------------:|----------:|-------:|-----------:|
| **FilteredTop10**   | **10000**   |    **492.7 μs** |   **187.00 μs** |  **10.25 μs** |      **-** |    **7.17 KB** |
| Unfiltered      | 10000   |    580.0 μs |   134.36 μs |   7.36 μs |      - |    2.93 KB |
| HybridSelective | 10000   |    606.2 μs |    12.80 μs |   0.70 μs |      - |   15.11 KB |
| HybridBroad     | 10000   |  1,438.7 μs |    67.03 μs |   3.67 μs | 9.7656 |  342.48 KB |
| **FilteredTop10**   | **100000**  |  **8,789.4 μs** | **1,386.05 μs** |  **75.97 μs** |      **-** |    **7.17 KB** |
| Unfiltered      | 100000  |  8,586.8 μs | 1,146.57 μs |  62.85 μs |      - |    2.93 KB |
| HybridSelective | 100000  |  9,293.3 μs | 1,222.54 μs |  67.01 μs |      - |   15.11 KB |
| HybridBroad     | 100000  | 17,223.6 μs | 2,352.35 μs | 128.94 μs |      - | 3155.05 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.HouseholderQrBenchmarks-report-github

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

| Method      | Rows  | Mean      | Error     | StdDev    | Gen0     | Gen1     | Gen2     | Allocated |
|------------ |------ |----------:|----------:|----------:|---------:|---------:|---------:|----------:|
| **Householder** | **2000**  |  **1.536 ms** | **0.3071 ms** | **0.0168 ms** | **277.3438** | **259.7656** | **250.0000** |   **1.38 MB** |
| **Householder** | **20000** | **18.029 ms** | **1.7499 ms** | **0.0959 ms** | **968.7500** | **968.7500** | **968.7500** |  **13.74 MB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MultiClassRocAucBenchmarks-report-github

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

| Method    | Samples | Mean        | Error      | StdDev    | Allocated |
|---------- |-------- |------------:|-----------:|----------:|----------:|
| **OneVsRest** | **100000**  |    **37.86 ms** |   **2.396 ms** |  **0.131 ms** |     **304 B** |
| OneVsOne  | 100000  |    85.83 ms |   5.917 ms |  0.324 ms |  803184 B |
| **OneVsRest** | **1000000** |   **579.80 ms** | **351.575 ms** | **19.271 ms** |     **304 B** |
| OneVsOne  | 1000000 | 1,171.91 ms | 275.960 ms | 15.126 ms | 8003184 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MultilabelConfusionMatrixBenchmarks-report-github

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

| Method           | Mean      | Error      | StdDev    | Gen0      | Gen1      | Gen2     | Allocated   |
|----------------- |----------:|-----------:|----------:|----------:|----------:|---------:|------------:|
| PerLabel         |  6.862 ms |  0.2997 ms | 0.0164 ms |         - |         - |        - |     7.84 KB |
| PerLabelWeighted | 11.368 ms |  0.3624 ms | 0.0199 ms |         - |         - |        - |     7.84 KB |
| PerSample        | 69.685 ms | 57.5117 ms | 3.1524 ms | 3142.8571 | 3000.0000 | 857.1429 | 39062.81 KB |
| PerClass         |  4.605 ms |  0.0343 ms | 0.0019 ms |         - |         - |        - |     7.98 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PartitionValidityBenchmarks-report-github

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

| Method                | Mean     | Error    | StdDev   | Gen0     | Gen1     | Gen2     | Allocated |
|---------------------- |---------:|---------:|---------:|---------:|---------:|---------:|----------:|
| DaviesBouldinScore    | 10.81 ms | 6.436 ms | 0.353 ms | 140.6250 | 140.6250 | 140.6250 |   3.82 MB |
| CalinskiHarabaszScore | 16.37 ms | 0.653 ms | 0.036 ms | 140.6250 | 140.6250 | 140.6250 |   3.82 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RankingMetricsBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.69GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                            | Mean      | Error     | StdDev    | Gen0    | Gen1    | Gen2    | Allocated |
|---------------------------------- |----------:|----------:|----------:|--------:|--------:|--------:|----------:|
| NdcgTieAveraged                   | 37.263 ms | 3.0287 ms | 0.1660 ms |       - |       - |       - |  800296 B |
| NdcgIgnoringTies                  | 34.816 ms | 1.2612 ms | 0.0691 ms |       - |       - |       - |  800296 B |
| DcgTieAveraged                    | 21.557 ms | 2.1063 ms | 0.1155 ms |       - |       - |       - |  800296 B |
| ReciprocalRankScore               | 17.508 ms | 0.2913 ms | 0.0160 ms |       - |       - |       - |     168 B |
| CoverageErrorScore                |  5.597 ms | 0.3871 ms | 0.0212 ms | 15.6250 | 15.6250 | 15.6250 |  800029 B |
| LabelRankingAveragePrecisionScore | 52.743 ms | 2.0938 ms | 0.1148 ms |       - |       - |       - |     336 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.VectorStoreChurnBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763 2.65GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  Job-KCTEEL : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  ShortRun   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

LaunchCount=1
```

<!-- markdownlint-disable MD060 -->

| Method           | Job        | IterationCount | RunStrategy | WarmupCount | Records | Mean         | Error      | StdDev    | Gen0   | Allocated |
|----------------- |----------- |--------------- |------------ |------------ |-------- |-------------:|-----------:|----------:|-------:|----------:|
| **UpsertThenSearch** | **Job-KCTEEL** | **20**             | **Throughput**  | **5**           | **1000**    |     **59.57 μs** |   **0.142 μs** |  **0.152 μs** | **0.1831** |   **3.12 KB** |
| UpsertThenHybrid | Job-KCTEEL | 20             | Throughput  | 5           | 1000    |     78.30 μs |   0.281 μs |  0.313 μs | 1.2207 |  20.55 KB |
| Hybrid           | Job-KCTEEL | 20             | Throughput  | 5           | 1000    |     74.25 μs |   0.218 μs |  0.233 μs | 0.8545 |  15.52 KB |
| UpsertThenSearch | ShortRun   | 3              | Default     | 3           | 1000    |     60.99 μs |   4.205 μs |  0.231 μs | 0.1221 |   3.12 KB |
| UpsertThenHybrid | ShortRun   | 3              | Default     | 3           | 1000    |     76.88 μs |   9.569 μs |  0.524 μs | 1.2207 |  20.55 KB |
| Hybrid           | ShortRun   | 3              | Default     | 3           | 1000    |     71.22 μs |   4.361 μs |  0.239 μs | 0.8545 |  15.52 KB |
| **UpsertThenSearch** | **Job-KCTEEL** | **20**             | **Throughput**  | **5**           | **10000**   |    **556.64 μs** |   **5.516 μs** |  **6.131 μs** |      **-** |   **3.12 KB** |
| UpsertThenHybrid | Job-KCTEEL | 20             | Throughput  | 5           | 10000   |    874.13 μs |   6.324 μs |  7.029 μs | 0.9766 |  26.13 KB |
| Hybrid           | Job-KCTEEL | 20             | Throughput  | 5           | 10000   |    835.09 μs |   3.292 μs |  3.791 μs | 0.9766 |  21.14 KB |
| UpsertThenSearch | ShortRun   | 3              | Default     | 3           | 10000   |    555.71 μs |  48.376 μs |  2.652 μs |      - |   3.12 KB |
| UpsertThenHybrid | ShortRun   | 3              | Default     | 3           | 10000   |    899.67 μs | 266.000 μs | 14.580 μs | 0.9766 |  26.13 KB |
| Hybrid           | ShortRun   | 3              | Default     | 3           | 10000   |    848.14 μs | 220.873 μs | 12.107 μs | 0.9766 |  21.14 KB |
| **UpsertThenSearch** | **Job-KCTEEL** | **20**             | **Throughput**  | **5**           | **100000**  |  **8,501.09 μs** |  **46.467 μs** | **53.512 μs** |      **-** |   **3.12 KB** |
| UpsertThenHybrid | Job-KCTEEL | 20             | Throughput  | 5           | 100000  | 12,182.77 μs |  45.652 μs | 48.847 μs |      - |  45.93 KB |
| Hybrid           | Job-KCTEEL | 20             | Throughput  | 5           | 100000  | 12,923.39 μs |  71.906 μs | 82.807 μs |      - |  40.98 KB |
| UpsertThenSearch | ShortRun   | 3              | Default     | 3           | 100000  |  8,458.34 μs | 754.610 μs | 41.363 μs |      - |   3.12 KB |
| UpsertThenHybrid | ShortRun   | 3              | Default     | 3           | 100000  | 12,649.01 μs | 248.750 μs | 13.635 μs |      - |  45.93 KB |
| Hybrid           | ShortRun   | 3              | Default     | 3           | 100000  | 12,332.44 μs | 553.429 μs | 30.335 μs |      - |  40.98 KB |

<!-- markdownlint-enable MD060 -->

## Against rapidfuzz, in this same run

Both sides on this VM in these minutes, which is what makes the ratio readable where the absolutes are not.

- `survival-aalen`

### compare-survival-aalen

```text
Python: {'lifelines': '0.30.3', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| fit_1000 | 0.636 | 83.556 | 131.45x | 0.636 | 332.449 | 523.05x |
| fit_penalised_weighted_1000 | 0.644 | 91.786 | 142.58x | 0.644 | 364.963 | 566.95x |
| predict_survival_1000 | 0.822 | 2.426 | 2.95x | 0.828 | 2.426 | 2.93x |
| fit_10000 | 7.129 | 605.627 | 84.95x | 7.429 | 978.356 | 131.69x |
| fit_penalised_weighted_10000 | 7.169 | 635.948 | 88.70x | 7.475 | 999.362 | 133.70x |
| predict_survival_10000 | 3.344 | 4.822 | 1.44x | 3.606 | 19.277 | 5.35x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

## Asked for last

Each was cut at its phase's stop, tonight or on an earlier night and not run since, or left unsettled by a step that died. They are asked for after everything else, so one that does not fit the window takes only what the rest leave.

- `CosineTopKSelectionBenchmarks`
- `TiledCosineTopKBenchmarks`
- `TiledMinHashSignaturesBenchmarks`
- `TiledSparseDenseProductBenchmarks`

## Ratios that moved

Read against `bench/nightly/ratios.csv` by `tools/nightly_series.py`, under the thresholds that script sets. A ratio moves when either side of it does: read its baseline before calling a movement a regression.

**New tonight: 0.** Each of these had not moved on its previous reading.

None.

**Still away from their median: 1.** These moved on an earlier run, and their median has not caught up yet.

| class | parameters | method | kind | tonight | against | change | threshold |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| `LeastSquaresRoutingBenchmarks` | Regressors=250 | `MathNet_Qr` | drift | 7.71 | 6.58 | +22% | 20% |
