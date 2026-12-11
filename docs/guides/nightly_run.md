# Nightly benchmark run

<!-- nightly-baseline: c543af82e4b91dfdd231e4a758a909dab32bc33f -->
<!-- nightly-owed:  -->
<!-- nightly-cut:  -->

> **Generated. Do not edit.** Produced by `.github/workflows/bench-nightly.yml`; every edit is
> overwritten by the next run. The curated figures, measured on a named machine, are in
> [performance](performance.md). The last known reading for a method quiet tonight is in
> [benchmark_latest](benchmark_latest.md).

**Read the ratios, not the means.** These run on a GitHub hosted runner: a shared VM whose
hardware differs from night to night and whose neighbours are unknown. An absolute figure here
is not comparable to the performance page, and not reliably comparable to yesterday's. A ratio
against a baseline measured in the same run, on the same VM, in the same minute, is.

## This run

- Commit: `c543af82e4b91dfdd231e4a758a909dab32bc33f`
- Previous run: `c543af82e4b91dfdd231e4a758a909dab32bc33f`
- Runner: Linux / X64 (GitHub hosted)

## Classes re-run

Selected by `tools/select_benchmarks.py` from the sources that changed since the previous run, and what earlier nights owed:

- `BkTreeBenchmarks`
- `BlockedTableBenchmarks`
- `BucketRouteDiagnostics`
- `FuzzBenchmarks`
- `FuzzIncumbentBenchmarks`
- `CdistIncumbentBenchmarks`
- `CdistCutoffBenchmarks`
- `ExtractOneIncumbentBenchmarks`
- `FuzzCodePointBenchmarks`
- `IndelBenchmarks`
- `DistanceIncumbentBenchmarks`
- `IndelPatternBenchmarks`
- `IndelCodePointBenchmarks`
- `LcsGateBenchmarks`
- `LevenshteinBenchmarks`
- `LevenshteinIncumbentBenchmarks`
- `LevenshteinCodePointBenchmarks`
- `MyersGateBenchmarks`
- `PartialRatioLongNeedleBenchmarks`
- `StopWordBenchmarks`
- `VectorizerBenchmarks`
- `TokenPatternBenchmarks`
- `BitParallelEditDistanceBenchmarks`
- `TextRankBenchmarks`
- `EmbeddingSearchBenchmarks`
- `DamerauLevenshteinBenchmarks`
- `QgramBenchmarks`
- `OsaBenchmarks`
- `RatcliffObershelpBenchmarks`
- `ProcessExtractBenchmarks`
- `FilteredVectorSearchBenchmarks`
- `VectorStoreChurnBenchmarks`
- `BkTreeNearestBenchmarks`

### Lodestar.Gpu.Benchmarks.BitParallelEditDistanceBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.56GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | Texts  | TextLength | Device               | Mean       | Error       | StdDev     | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------ |------- |----------- |--------------------- |-----------:|------------:|-----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **CpuBaseline** | **10000**  | **32**         | **CPUAc(...) GPU) [26]** |   **2.355 ms** |   **0.1100 ms** |  **0.0060 ms** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| GpuResident | 10000  | 32         | CPUAc(...) GPU) [26] |   4.962 ms |   3.1157 ms |  0.1708 ms |  2.11 |    0.06 |        - |        - |        - |    42824 B |          NA |
| GpuFromHost | 10000  | 32         | CPUAc(...) GPU) [26] |   5.889 ms |   6.8560 ms |  0.3758 ms |  2.50 |    0.14 |  93.7500 |  93.7500 |  93.7500 |   471051 B |          NA |
|             |        |            |                      |            |             |            |       |         |          |          |          |            |             |
| **CpuBaseline** | **10000**  | **256**        | **CPUAc(...) GPU) [26]** |  **11.138 ms** |   **0.1086 ms** |  **0.0060 ms** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| GpuResident | 10000  | 256        | CPUAc(...) GPU) [26] |   8.514 ms |   9.2945 ms |  0.5095 ms |  0.76 |    0.04 |        - |        - |        - |    42824 B |          NA |
| GpuFromHost | 10000  | 256        | CPUAc(...) GPU) [26] |  11.569 ms |  28.3678 ms |  1.5549 ms |  1.04 |    0.12 | 328.1250 | 328.1250 | 328.1250 |  2711089 B |          NA |
|             |        |            |                      |            |             |            |       |         |          |          |          |            |             |
| **CpuBaseline** | **200000** | **32**         | **CPUAc(...) GPU) [26]** |  **47.214 ms** |   **3.0255 ms** |  **0.1658 ms** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| GpuResident | 200000 | 32         | CPUAc(...) GPU) [26] |  47.119 ms |   6.9267 ms |  0.3797 ms |  1.00 |    0.01 |        - |        - |        - |   802824 B |          NA |
| GpuFromHost | 200000 | 32         | CPUAc(...) GPU) [26] |  61.567 ms | 254.0327 ms | 13.9244 ms |  1.30 |    0.26 | 375.0000 | 375.0000 | 375.0000 |  8071916 B |          NA |
|             |        |            |                      |            |             |            |       |         |          |          |          |            |             |
| **CpuBaseline** | **200000** | **256**        | **CPUAc(...) GPU) [26]** | **222.103 ms** |   **7.3828 ms** |  **0.4047 ms** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| GpuResident | 200000 | 256        | CPUAc(...) GPU) [26] | 132.601 ms |   9.0503 ms |  0.4961 ms |  0.60 |    0.00 |        - |        - |        - |   802824 B |          NA |
| GpuFromHost | 200000 | 256        | CPUAc(...) GPU) [26] | 204.394 ms |  39.6766 ms |  2.1748 ms |  0.92 |    0.01 | 333.3333 | 333.3333 | 333.3333 | 52871048 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BkTreeBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method             | Radius | Shape     | Mean      | Error      | StdDev   | Ratio | RatioSD | Allocated  | Alloc Ratio |
|------------------- |------- |---------- |----------:|-----------:|---------:|------:|--------:|-----------:|------------:|
| **LengthFilteredScan** | **1**      | **clustered** | **119.48 ms** |  **10.684 ms** | **0.586 ms** |  **1.00** |    **0.01** |   **26.83 KB** |        **1.00** |
| TreeWithinDistance | 1      | clustered |  70.46 ms |   4.943 ms | 0.271 ms |  0.59 |    0.00 |  103.47 KB |        3.86 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **1**      | **uniform**   | **126.90 ms** |   **1.999 ms** | **0.110 ms** |  **1.00** |    **0.00** |   **23.44 KB** |        **1.00** |
| TreeWithinDistance | 1      | uniform   |  66.15 ms |  10.313 ms | 0.565 ms |  0.52 |    0.00 |  116.27 KB |        4.96 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **2**      | **clustered** | **178.94 ms** |  **12.297 ms** | **0.674 ms** |  **1.00** |    **0.00** |  **102.88 KB** |        **1.00** |
| TreeWithinDistance | 2      | clustered | 289.45 ms |  14.582 ms | 0.799 ms |  1.62 |    0.01 |  258.43 KB |        2.51 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **2**      | **uniform**   | **182.61 ms** |  **14.980 ms** | **0.821 ms** |  **1.00** |    **0.01** |   **54.09 KB** |        **1.00** |
| TreeWithinDistance | 2      | uniform   | 255.20 ms |  25.902 ms | 1.420 ms |  1.40 |    0.01 |  192.23 KB |        3.55 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **3**      | **clustered** | **223.42 ms** |   **9.117 ms** | **0.500 ms** |  **1.00** |    **0.00** |  **949.05 KB** |        **1.00** |
| TreeWithinDistance | 3      | clustered | 396.83 ms |  32.232 ms | 1.767 ms |  1.78 |    0.01 | 1364.93 KB |        1.44 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **3**      | **uniform**   | **226.19 ms** |  **26.015 ms** | **1.426 ms** |  **1.00** |    **0.01** |  **740.71 KB** |        **1.00** |
| TreeWithinDistance | 3      | uniform   | 373.62 ms | 117.425 ms | 6.436 ms |  1.65 |    0.03 |  1152.1 KB |        1.56 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **4**      | **clustered** | **258.25 ms** |  **13.069 ms** | **0.716 ms** |  **1.00** |    **0.00** | **5112.71 KB** |        **1.00** |
| TreeWithinDistance | 4      | clustered | 457.92 ms |  40.010 ms | 2.193 ms |  1.77 |    0.01 |  7214.5 KB |        1.41 |
|                    |        |           |           |            |          |       |         |            |             |
| **LengthFilteredScan** | **4**      | **uniform**   | **266.41 ms** |  **19.289 ms** | **1.057 ms** |  **1.00** |    **0.00** | **5513.28 KB** |        **1.00** |
| TreeWithinDistance | 4      | uniform   | 452.30 ms |  18.290 ms | 1.003 ms |  1.70 |    0.01 |  7962.8 KB |        1.44 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BkTreeNearestBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | Count | Mean     | Error    | StdDev   | Ratio | Gen0      | Gen1      | Gen2      | Allocated   | Alloc Ratio |
|------------ |------ |---------:|---------:|---------:|------:|----------:|----------:|----------:|------------:|------------:|
| **FullScan**    | **10**    | **74.07 ms** | **0.558 ms** | **0.031 ms** |  **1.00** | **1857.1429** | **1857.1429** | **1857.1429** |  **9385.82 KB** |       **1.000** |
| TreeNearest | 10    | 51.45 ms | 0.640 ms | 0.035 ms |  0.69 |         - |         - |         - |    29.53 KB |       0.003 |
|             |       |          |          |          |       |           |           |           |             |             |
| **FullScan**    | **2000**  | **76.16 ms** | **4.334 ms** | **0.238 ms** |  **1.00** | **1857.1429** | **1857.1429** | **1857.1429** | **10007.69 KB** |        **1.00** |
| TreeNearest | 2000  | 77.45 ms | 0.933 ms | 0.051 ms |  1.02 |         - |         - |         - |  1273.28 KB |        0.13 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BlockedTableBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | length | Mean          | Error          | StdDev       | Allocated |
|------- |------- |--------------:|---------------:|-------------:|----------:|
| **Latin**  | **1000**   |      **37.00 μs** |       **0.166 μs** |     **0.009 μs** |         **-** |
| Cjk    | 1000   |      49.56 μs |       5.031 μs |     0.276 μs |         - |
| **Latin**  | **10000**  |   **3,472.79 μs** |     **150.519 μs** |     **8.250 μs** |         **-** |
| Cjk    | 10000  |   5,425.39 μs |     242.386 μs |    13.286 μs |         - |
| **Latin**  | **65536**  | **161,092.48 μs** | **128,688.188 μs** | **7,053.834 μs** |         **-** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BucketRouteDiagnostics-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.45GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Alphabet | Mean       | Error      | StdDev    | Allocated |
|----------- |--------- |-----------:|-----------:|----------:|----------:|
| **DpGroup**    | **cjk**      |  **11.831 μs** |  **0.9935 μs** | **0.0545 μs** |         **-** |
| MyersGroup | cjk      | 193.351 μs | 16.8221 μs | 0.9221 μs |         - |
| **DpGroup**    | **latin**    |   **6.247 μs** |  **0.4170 μs** | **0.0229 μs** |         **-** |
| MyersGroup | latin    | 109.564 μs | 11.6996 μs | 0.6413 μs |         - |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.CdistCutoffBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.58GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                   | Cutoff | Widths | Mean       | Error     | StdDev   | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------------- |------- |------- |-----------:|----------:|---------:|------:|--------:|----------:|------------:|
| **Lodestar_Cdist_Bounded**   | **0**      | **False**  |   **775.4 μs** |  **28.50 μs** |  **1.56 μs** |  **1.00** |    **0.00** |  **35.26 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 0      | False  | 1,275.2 μs |  39.15 μs |  2.15 μs |  1.64 |    0.00 |  34.02 KB |        0.96 |
|                          |        |        |            |           |          |       |         |           |             |
| **Lodestar_Cdist_Bounded**   | **0**      | **True**   |   **662.9 μs** |  **37.63 μs** |  **2.06 μs** |  **1.00** |    **0.00** |  **35.26 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 0      | True   | 1,108.2 μs | 122.96 μs |  6.74 μs |  1.67 |    0.01 |  34.02 KB |        0.96 |
|                          |        |        |            |           |          |       |         |           |             |
| **Lodestar_Cdist_Bounded**   | **60**     | **False**  |   **787.9 μs** | **211.01 μs** | **11.57 μs** |  **1.00** |    **0.02** |  **35.26 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 60     | False  | 1,324.2 μs |  32.37 μs |  1.77 μs |  1.68 |    0.02 |  34.02 KB |        0.96 |
|                          |        |        |            |           |          |       |         |           |             |
| **Lodestar_Cdist_Bounded**   | **60**     | **True**   |   **663.9 μs** |  **26.74 μs** |  **1.47 μs** |  **1.00** |    **0.00** |  **35.26 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 60     | True   | 1,130.1 μs |  67.58 μs |  3.70 μs |  1.70 |    0.01 |  34.02 KB |        0.96 |
|                          |        |        |            |           |          |       |         |           |             |
| **Lodestar_Cdist_Bounded**   | **80**     | **False**  |   **793.7 μs** |  **39.00 μs** |  **2.14 μs** |  **1.00** |    **0.00** |  **35.26 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 80     | False  | 1,274.9 μs |  72.86 μs |  3.99 μs |  1.61 |    0.01 |  34.02 KB |        0.96 |
|                          |        |        |            |           |          |       |         |           |             |
| **Lodestar_Cdist_Bounded**   | **80**     | **True**   |   **578.3 μs** |  **19.99 μs** |  **1.10 μs** |  **1.00** |    **0.00** |  **35.26 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 80     | True   | 1,132.9 μs |  36.28 μs |  1.99 μs |  1.96 |    0.00 |  34.02 KB |        0.96 |
|                          |        |        |            |           |          |       |         |           |             |
| **Lodestar_Cdist_Bounded**   | **90**     | **False**  |   **781.9 μs** |  **50.69 μs** |  **2.78 μs** |  **1.00** |    **0.00** |  **35.26 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 90     | False  | 1,272.4 μs | 112.23 μs |  6.15 μs |  1.63 |    0.01 |  34.02 KB |        0.96 |
|                          |        |        |            |           |          |       |         |           |             |
| **Lodestar_Cdist_Bounded**   | **90**     | **True**   |   **373.0 μs** |   **6.43 μs** |  **0.35 μs** |  **1.00** |    **0.00** |  **35.26 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 90     | True   | 1,107.4 μs | 103.40 μs |  5.67 μs |  2.97 |    0.01 |  34.02 KB |        0.96 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.CdistIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                        | Size | Mean         | Error        | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------------------------ |----- |-------------:|-------------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Cdist**                | **50**   |     **13.61 μs** |     **1.360 μs** |  **0.075 μs** |  **1.00** |    **0.01** |   **0.6409** |   **0.0305** |        **-** |   **53.45 KB** |        **1.00** |
| Lodestar_HandWrittenLoop      | 50   |    145.66 μs |     8.389 μs |  0.460 μs | 10.70 |    0.06 |        - |        - |        - |   19.55 KB |        0.37 |
| FuzzySharp_Cdist              | 50   |     30.35 μs |     6.147 μs |  0.337 μs |  2.23 |    0.02 |   0.9766 |   0.1221 |        - |   81.23 KB |        1.52 |
| FuzzySharp_ExtractAllPerQuery | 50   |    191.23 μs |     2.045 μs |  0.112 μs | 14.05 |    0.07 |   1.2207 |        - |        - |  107.03 KB |        2.00 |
|                               |      |              |              |           |       |         |          |          |          |            |             |
| **Lodestar_Cdist**                | **200**  |    **243.31 μs** |    **10.520 μs** |  **0.577 μs** |  **1.00** |    **0.00** |  **99.8535** |  **99.8535** |  **99.8535** |  **350.53 KB** |        **1.00** |
| Lodestar_HandWrittenLoop      | 200  |  2,754.46 μs |   102.926 μs |  5.642 μs | 11.32 |    0.03 |  97.6563 |  97.6563 |  97.6563 |  312.59 KB |        0.89 |
| FuzzySharp_Cdist              | 200  |    497.25 μs |    42.877 μs |  2.350 μs |  2.04 |    0.01 |  99.6094 |  99.6094 |  99.6094 |  532.02 KB |        1.52 |
| FuzzySharp_ExtractAllPerQuery | 200  |  3,164.24 μs |    93.489 μs |  5.124 μs | 13.01 |    0.03 |  19.5313 |        - |        - |    1600 KB |        4.56 |
|                               |      |              |              |           |       |         |          |          |          |            |             |
| **Lodestar_Cdist**                | **500**  |  **1,460.16 μs** |   **188.120 μs** | **10.311 μs** |  **1.00** |    **0.01** | **498.0469** | **498.0469** | **498.0469** | **1998.25 KB** |        **1.00** |
| Lodestar_HandWrittenLoop      | 500  | 17,090.68 μs | 1,124.701 μs | 61.649 μs | 11.71 |    0.08 | 468.7500 | 468.7500 | 468.7500 | 1953.46 KB |        0.98 |
| FuzzySharp_Cdist              | 500  |  3,032.14 μs | 1,005.317 μs | 55.105 μs |  2.08 |    0.04 | 496.0938 | 496.0938 | 496.0938 | 2495.28 KB |        1.25 |
| FuzzySharp_ExtractAllPerQuery | 500  | 20,117.09 μs | 1,196.658 μs | 65.593 μs | 13.78 |    0.09 |  93.7500 |        - |        - | 9859.38 KB |        4.93 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DamerauLevenshteinBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method              | Length | Mean           | Error         | StdDev       | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------- |------- |---------------:|--------------:|-------------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar**            | **12**     |       **437.0 ns** |      **42.75 ns** |      **2.34 ns** |  **1.00** |    **0.01** |   **0.0052** |        **-** |        **-** |     **456 B** |        **1.00** |
| F23StringSimilarity | 12     |     1,305.7 ns |     118.09 ns |      6.47 ns |  2.99 |    0.02 |   0.0172 |        - |        - |    1520 B |        3.33 |
|                     |        |                |               |              |       |         |          |          |          |           |             |
| **Lodestar**            | **120**    |    **36,897.0 ns** |   **5,554.42 ns** |    **304.46 ns** |  **1.00** |    **0.01** |        **-** |        **-** |        **-** |    **2680 B** |        **1.00** |
| F23StringSimilarity | 120    |   108,805.0 ns |  10,541.41 ns |    577.81 ns |  2.95 |    0.03 |   0.6104 |        - |        - |   61064 B |       22.79 |
|                     |        |                |               |              |       |         |          |          |          |           |             |
| **Lodestar**            | **1000**   | **2,562,453.7 ns** | **171,405.54 ns** |  **9,395.32 ns** |  **1.00** |    **0.00** |        **-** |        **-** |        **-** |    **8184 B** |        **1.00** |
| F23StringSimilarity | 1000   | 8,979,460.6 ns | 994,492.58 ns | 54,511.49 ns |  3.50 |    0.02 | 984.3750 | 984.3750 | 984.3750 | 4018206 B |      490.98 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DistanceIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Length | Operation          | Mean           | Error           | StdDev         | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|----------- |------- |------------------- |---------------:|----------------:|---------------:|------:|--------:|-------:|----------:|------------:|
| **Lodestar**   | **8**      | **Levenshtein**        |      **19.623 ns** |       **0.3891 ns** |      **0.0213 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| FuzzySharp | 8      | Levenshtein        |      20.167 ns |       2.5490 ns |      0.1397 ns |  1.03 |    0.01 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **8**      | **Indel**              |      **22.720 ns** |       **4.0562 ns** |      **0.2223 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| FuzzySharp | 8      | Indel              |      39.430 ns |       6.0961 ns |      0.3341 ns |  1.74 |    0.02 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **8**      | **Osa**                |      **27.826 ns** |       **1.3117 ns** |      **0.0719 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| FuzzySharp | 8      | Osa                |      36.126 ns |       4.1968 ns |      0.2300 ns |  1.30 |    0.01 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **8**      | **DamerauLevenshtein** |      **60.075 ns** |       **9.0562 ns** |      **0.4964 ns** |  **1.00** |    **0.01** | **0.0025** |     **216 B** |        **1.00** |
| FuzzySharp | 8      | DamerauLevenshtein |      71.600 ns |      20.4784 ns |      1.1225 ns |  1.19 |    0.02 | 0.0048 |     408 B |        1.89 |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **8**      | **Hamming**            |       **2.505 ns** |       **0.1331 ns** |      **0.0073 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| FuzzySharp | 8      | Hamming            |       1.960 ns |       0.2416 ns |      0.0132 ns |  0.78 |    0.00 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **8**      | **Jaro**               |     **107.008 ns** |       **9.2694 ns** |      **0.5081 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| FuzzySharp | 8      | Jaro               |      85.523 ns |       6.1852 ns |      0.3390 ns |  0.80 |    0.00 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **8**      | **JaroWinkler**        |     **115.229 ns** |       **8.8395 ns** |      **0.4845 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| FuzzySharp | 8      | JaroWinkler        |      93.440 ns |      16.6207 ns |      0.9110 ns |  0.81 |    0.01 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **64**     | **Levenshtein**        |     **230.703 ns** |       **4.0663 ns** |      **0.2229 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| FuzzySharp | 64     | Levenshtein        |     250.915 ns |      14.0410 ns |      0.7696 ns |  1.09 |    0.00 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **64**     | **Indel**              |      **98.394 ns** |       **5.6225 ns** |      **0.3082 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| FuzzySharp | 64     | Indel              |     195.189 ns |       4.7643 ns |      0.2611 ns |  1.98 |    0.01 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **64**     | **Osa**                |     **265.531 ns** |       **6.4294 ns** |      **0.3524 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| FuzzySharp | 64     | Osa                |     380.085 ns |       9.9854 ns |      0.5473 ns |  1.43 |    0.00 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **64**     | **DamerauLevenshtein** |   **6,872.594 ns** |     **535.5569 ns** |     **29.3557 ns** |  **1.00** |    **0.01** | **0.0153** |    **1344 B** |        **1.00** |
| FuzzySharp | 64     | DamerauLevenshtein |   7,473.901 ns |     320.9443 ns |     17.5920 ns |  1.09 |    0.00 | 0.0305 |    2824 B |        2.10 |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **64**     | **Hamming**            |       **3.127 ns** |       **0.4776 ns** |      **0.0262 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| FuzzySharp | 64     | Hamming            |       2.150 ns |       0.1415 ns |      0.0078 ns |  0.69 |    0.01 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **64**     | **Jaro**               |     **327.025 ns** |      **22.7517 ns** |      **1.2471 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| FuzzySharp | 64     | Jaro               |     537.252 ns |      37.7631 ns |      2.0699 ns |  1.64 |    0.01 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **64**     | **JaroWinkler**        |     **372.282 ns** |      **27.8805 ns** |      **1.5282 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| FuzzySharp | 64     | JaroWinkler        |     538.213 ns |       8.7673 ns |      0.4806 ns |  1.45 |    0.01 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **512**    | **Levenshtein**        |   **9,884.673 ns** |   **1,282.9736 ns** |     **70.3241 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| FuzzySharp | 512    | Levenshtein        |  11,170.546 ns |     276.9867 ns |     15.1826 ns |  1.13 |    0.01 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **512**    | **Indel**              |   **3,782.543 ns** |     **154.0495 ns** |      **8.4440 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| FuzzySharp | 512    | Indel              |   4,535.010 ns |     628.5619 ns |     34.4536 ns |  1.20 |    0.01 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **512**    | **Osa**                |  **12,497.129 ns** |     **943.1881 ns** |     **51.6993 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| FuzzySharp | 512    | Osa                |  18,626.924 ns |     232.8419 ns |     12.7629 ns |  1.49 |    0.01 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **512**    | **DamerauLevenshtein** | **876,141.560 ns** | **262,790.0946 ns** | **14,404.4119 ns** |  **1.00** |    **0.02** |      **-** |    **4104 B** |        **1.00** |
| FuzzySharp | 512    | DamerauLevenshtein | 918,525.432 ns |  23,451.7467 ns |  1,285.4694 ns |  1.05 |    0.01 |      - |   11648 B |        2.84 |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **512**    | **Hamming**            |      **15.620 ns** |       **1.7673 ns** |      **0.0969 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| FuzzySharp | 512    | Hamming            |      14.949 ns |       1.6057 ns |      0.0880 ns |  0.96 |    0.01 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **512**    | **Jaro**               |   **2,030.375 ns** |     **239.0367 ns** |     **13.1024 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| FuzzySharp | 512    | Jaro               |   2,781.596 ns |      87.8088 ns |      4.8131 ns |  1.37 |    0.01 |      - |         - |          NA |
|            |        |                    |                |                 |                |       |         |        |           |             |
| **Lodestar**   | **512**    | **JaroWinkler**        |   **2,403.369 ns** |   **1,020.1389 ns** |     **55.9173 ns** |  **1.00** |    **0.03** |      **-** |         **-** |          **NA** |
| FuzzySharp | 512    | JaroWinkler        |   2,857.397 ns |     563.9027 ns |     30.9094 ns |  1.19 |    0.03 |      - |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.EmbeddingSearchBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | Count  | Mean       | Error       | StdDev    | Allocated |
|------------ |------- |-----------:|------------:|----------:|----------:|
| **SearchTop10** | **10000**  |   **549.0 μs** |    **15.13 μs** |   **0.83 μs** |   **1.63 KB** |
| **SearchTop10** | **100000** | **6,860.7 μs** | **3,414.54 μs** | **187.16 μs** |   **1.63 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ExtractOneIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Choices | Scorer | Mean        | Error      | StdDev   | Ratio | Allocated | Alloc Ratio |
|----------- |-------- |------- |------------:|-----------:|---------:|------:|----------:|------------:|
| **Lodestar**   | **1000**    | **Ratio**  |    **14.23 μs** |   **0.114 μs** | **0.006 μs** |  **1.00** |     **136 B** |        **1.00** |
| FuzzySharp | 1000    | Ratio  |    41.84 μs |   4.117 μs | 0.226 μs |  2.94 |     112 B |        0.82 |
|            |         |        |             |            |          |       |           |             |
| **Lodestar**   | **1000**    | **WRatio** |   **491.11 μs** |  **11.981 μs** | **0.657 μs** |  **1.00** |     **376 B** |        **1.00** |
| FuzzySharp | 1000    | WRatio | 1,123.52 μs |  18.747 μs | 1.028 μs |  2.29 |      40 B |        0.11 |
|            |         |        |             |            |          |       |           |             |
| **Lodestar**   | **10000**   | **Ratio**  |   **179.70 μs** |   **5.553 μs** | **0.304 μs** |  **1.00** |     **136 B** |        **1.00** |
| FuzzySharp | 10000   | Ratio  |   316.05 μs |  12.459 μs | 0.683 μs |  1.76 |     112 B |        0.82 |
|            |         |        |             |            |          |       |           |             |
| **Lodestar**   | **10000**   | **WRatio** | **2,682.42 μs** |  **89.105 μs** | **4.884 μs** |  **1.00** |     **376 B** |        **1.00** |
| FuzzySharp | 10000   | WRatio | 4,884.32 μs | 166.982 μs | 9.153 μs |  1.82 |      40 B |        0.11 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FilteredVectorSearchBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.50GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method          | Records | Mean        | Error       | StdDev    | Gen0   | Allocated  |
|---------------- |-------- |------------:|------------:|----------:|-------:|-----------:|
| **FilteredTop10**   | **10000**   |    **548.6 μs** |    **45.03 μs** |   **2.47 μs** |      **-** |    **7.17 KB** |
| Unfiltered      | 10000   |    587.6 μs |   668.95 μs |  36.67 μs |      - |    2.93 KB |
| HybridSelective | 10000   |    729.4 μs |    30.49 μs |   1.67 μs |      - |   15.11 KB |
| HybridBroad     | 10000   |  1,431.6 μs |    29.71 μs |   1.63 μs | 1.9531 |  342.48 KB |
| **FilteredTop10**   | **100000**  |  **4,916.9 μs** |   **230.51 μs** |  **12.63 μs** |      **-** |    **7.17 KB** |
| Unfiltered      | 100000  |  7,101.6 μs | 2,932.54 μs | 160.74 μs |      - |    2.93 KB |
| HybridSelective | 100000  |  8,083.4 μs | 3,409.70 μs | 186.90 μs |      - |   15.11 KB |
| HybridBroad     | 100000  | 18,116.9 μs | 7,403.35 μs | 405.80 μs |      - | 3155.05 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method         | Mean      | Error      | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------- |----------:|-----------:|----------:|------:|--------:|----------:|------------:|
| Ratio          |  80.68 ns |   0.890 ns |  0.049 ns |  1.00 |    0.00 |         - |          NA |
| PartialRatio   | 405.22 ns |  14.268 ns |  0.782 ns |  5.02 |    0.01 |         - |          NA |
| TokenSortRatio | 267.55 ns |  15.921 ns |  0.873 ns |  3.32 |    0.01 |         - |          NA |
| TokenSetRatio  | 260.07 ns |  36.680 ns |  2.011 ns |  3.22 |    0.02 |         - |          NA |
| WRatio         | 451.62 ns | 269.068 ns | 14.749 ns |  5.60 |    0.16 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzCodePointBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                    | Mean           | Error         | StdDev      | Ratio  | RatioSD | Gen0   | Gen1   | Allocated | Alloc Ratio |
|-------------------------- |---------------:|--------------:|------------:|-------:|--------:|-------:|-------:|----------:|------------:|
| Ratio_RepeatedEmoji       |  1,594.7863 μs |   260.6581 μs |  14.2875 μs |  1.000 |    0.01 |      - |      - |  160504 B |        1.00 |
| TokenSortRatio_EmojiWords |    588.2761 μs |    49.7664 μs |   2.7279 μs |  0.369 |    0.00 | 6.8359 | 1.9531 |  650736 B |        4.05 |
| WRatio_ProseAndOneEmoji   |    991.7596 μs |   167.7672 μs |   9.1959 μs |  0.622 |    0.01 | 7.8125 | 1.9531 |  785112 B |        4.89 |
| Ratio_DistinctAstral      | 72,414.2423 μs | 4,274.9235 μs | 234.3230 μs | 45.409 |    0.37 |      - |      - |  510664 B |        3.18 |
| WRatio_EmptyOperand       |      0.0000 μs |     0.0000 μs |   0.0000 μs |  0.000 |    0.00 |      - |      - |         - |        0.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Operation     | Mean      | Error     | StdDev   | Ratio | Allocated | Alloc Ratio |
|----------- |-------------- |----------:|----------:|---------:|------:|----------:|------------:|
| **Lodestar**   | **Ratio**         |  **88.02 ns** |  **0.630 ns** | **0.035 ns** |  **1.00** |         **-** |          **NA** |
| FuzzySharp | Ratio         |  79.45 ns |  1.812 ns | 0.099 ns |  0.90 |         - |          NA |
|            |               |           |           |          |       |           |             |
| **Lodestar**   | **PartialRatio**  | **402.91 ns** | **47.420 ns** | **2.599 ns** |  **1.00** |         **-** |          **NA** |
| FuzzySharp | PartialRatio  | 471.05 ns | 25.908 ns | 1.420 ns |  1.17 |         - |          NA |
|            |               |           |           |          |       |           |             |
| **Lodestar**   | **TokenSetRatio** | **262.94 ns** | **15.958 ns** | **0.875 ns** |  **1.00** |         **-** |          **NA** |
| FuzzySharp | TokenSetRatio | 287.91 ns | 25.993 ns | 1.425 ns |  1.09 |         - |          NA |
|            |               |           |           |          |       |           |             |
| **Lodestar**   | **WRatio**        | **456.76 ns** | **12.778 ns** | **0.700 ns** |  **1.00** |         **-** |          **NA** |
| FuzzySharp | WRatio        | 725.97 ns | 17.371 ns | 0.952 ns |  1.59 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.IndelBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                     | Length | Mean        | Error      | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------------------- |------- |------------:|-----------:|----------:|------:|--------:|----------:|------------:|
| **Distance_Utf16**             | **8**      |    **22.35 ns** |   **0.984 ns** |  **0.054 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint         | 8      |    27.35 ns |   2.624 ns |  0.144 ns |  1.22 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 8      |    23.60 ns |   1.992 ns |  0.109 ns |  1.06 |    0.00 |         - |          NA |
| SubsequenceLength_Utf16    | 8      |    21.03 ns |   1.436 ns |  0.079 ns |  0.94 |    0.00 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **12**     |    **19.84 ns** |   **0.184 ns** |  **0.010 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint         | 12     |    26.47 ns |   2.545 ns |  0.139 ns |  1.33 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 12     |    20.85 ns |   0.741 ns |  0.041 ns |  1.05 |    0.00 |         - |          NA |
| SubsequenceLength_Utf16    | 12     |    18.93 ns |   3.088 ns |  0.169 ns |  0.95 |    0.01 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **16**     |    **18.86 ns** |   **0.513 ns** |  **0.028 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint         | 16     |    23.21 ns |   2.071 ns |  0.114 ns |  1.23 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 16     |    21.07 ns |   0.424 ns |  0.023 ns |  1.12 |    0.00 |         - |          NA |
| SubsequenceLength_Utf16    | 16     |    20.28 ns |   0.484 ns |  0.027 ns |  1.08 |    0.00 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **20**     |    **25.94 ns** |   **2.069 ns** |  **0.113 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_CodePoint         | 20     |    26.62 ns |   0.761 ns |  0.042 ns |  1.03 |    0.00 |         - |          NA |
| NormalizedSimilarity_Utf16 | 20     |    23.73 ns |   0.473 ns |  0.026 ns |  0.91 |    0.00 |         - |          NA |
| SubsequenceLength_Utf16    | 20     |    25.69 ns |   0.602 ns |  0.033 ns |  0.99 |    0.00 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **24**     |    **50.51 ns** |   **0.983 ns** |  **0.054 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint         | 24     |    45.52 ns |  16.859 ns |  0.924 ns |  0.90 |    0.02 |         - |          NA |
| NormalizedSimilarity_Utf16 | 24     |    42.04 ns |   1.337 ns |  0.073 ns |  0.83 |    0.00 |         - |          NA |
| SubsequenceLength_Utf16    | 24     |    47.23 ns |   4.691 ns |  0.257 ns |  0.94 |    0.00 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **32**     |    **53.68 ns** |   **1.584 ns** |  **0.087 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint         | 32     |    50.84 ns |  21.279 ns |  1.166 ns |  0.95 |    0.02 |         - |          NA |
| NormalizedSimilarity_Utf16 | 32     |    46.15 ns |   0.117 ns |  0.006 ns |  0.86 |    0.00 |         - |          NA |
| SubsequenceLength_Utf16    | 32     |    53.37 ns |   4.828 ns |  0.265 ns |  0.99 |    0.00 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **128**    |   **300.84 ns** |  **70.796 ns** |  **3.881 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Distance_CodePoint         | 128    |   325.26 ns |   5.009 ns |  0.275 ns |  1.08 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 128    |   297.32 ns |  25.777 ns |  1.413 ns |  0.99 |    0.01 |         - |          NA |
| SubsequenceLength_Utf16    | 128    |   294.39 ns |  11.484 ns |  0.629 ns |  0.98 |    0.01 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **512**    | **3,810.99 ns** | **170.594 ns** |  **9.351 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint         | 512    | 3,866.01 ns | 357.807 ns | 19.613 ns |  1.01 |    0.00 |         - |          NA |
| NormalizedSimilarity_Utf16 | 512    | 3,906.15 ns |  48.218 ns |  2.643 ns |  1.02 |    0.00 |         - |          NA |
| SubsequenceLength_Utf16    | 512    | 3,810.57 ns |  17.111 ns |  0.938 ns |  1.00 |    0.00 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.IndelCodePointBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method             | Length | Mean        | Error       | StdDev    | Ratio | Allocated | Alloc Ratio |
|------------------- |------- |------------:|------------:|----------:|------:|----------:|------------:|
| **Distance_CodePoint** | **20**     |    **313.1 ns** |    **14.82 ns** |   **0.81 ns** |  **1.00** |         **-** |          **NA** |
| Distance_Utf16     | 20     |    143.2 ns |     5.65 ns |   0.31 ns |  0.46 |         - |          NA |
|                    |        |             |             |           |       |           |             |
| **Distance_CodePoint** | **128**    |  **1,765.1 ns** |    **88.89 ns** |   **4.87 ns** |  **1.00** |         **-** |          **NA** |
| Distance_Utf16     | 128    |  2,161.4 ns |   188.42 ns |  10.33 ns |  1.22 |         - |          NA |
|                    |        |             |             |           |       |           |             |
| **Distance_CodePoint** | **512**    | **11,350.2 ns** |   **192.34 ns** |  **10.54 ns** |  **1.00** |         **-** |          **NA** |
| Distance_Utf16     | 512    | 27,778.7 ns | 2,132.98 ns | 116.92 ns |  2.45 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.IndelPatternBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                 | Corpus       | Length | Mean        | Error       | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|----------------------- |------------- |------- |------------:|------------:|----------:|------:|--------:|-------:|----------:|------------:|
| **Lodestar_Pairwise**      | **beyondTable**  | **4**      |  **2,221.2 ns** |    **15.51 ns** |   **0.85 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | beyondTable  | 4      |  2,181.6 ns |    12.31 ns |   0.67 ns |  0.98 |    0.00 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | beyondTable  | 4      | 31,761.7 ns | 1,145.69 ns |  62.80 ns | 14.30 |    0.02 |      - |      80 B |          NA |
| FuzzySharp_PerText     | beyondTable  | 4      |  2,121.3 ns |    90.89 ns |   4.98 ns |  0.95 |    0.00 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **beyondTable**  | **16**     |  **3,391.3 ns** |   **156.57 ns** |   **8.58 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | beyondTable  | 16     |  3,420.7 ns |   748.16 ns |  41.01 ns |  1.01 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | beyondTable  | 16     | 34,409.2 ns | 2,182.89 ns | 119.65 ns | 10.15 |    0.04 |      - |      80 B |          NA |
| FuzzySharp_PerText     | beyondTable  | 16     |  3,378.1 ns |    43.85 ns |   2.40 ns |  1.00 |    0.00 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **beyondTable**  | **32**     |  **5,901.0 ns** |   **478.87 ns** |  **26.25 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | beyondTable  | 32     |  6,243.8 ns | 3,410.95 ns | 186.97 ns |  1.06 |    0.03 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | beyondTable  | 32     | 37,791.4 ns | 6,846.91 ns | 375.30 ns |  6.40 |    0.06 |      - |      80 B |          NA |
| FuzzySharp_PerText     | beyondTable  | 32     |  4,734.7 ns |    57.51 ns |   3.15 ns |  0.80 |    0.00 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **longAffix**    | **4**      |  **1,885.3 ns** |    **45.79 ns** |   **2.51 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | longAffix    | 4      |  2,023.3 ns |   150.42 ns |   8.25 ns |  1.07 |    0.00 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | longAffix    | 4      |  9,196.2 ns | 2,028.81 ns | 111.21 ns |  4.88 |    0.05 |      - |      80 B |          NA |
| FuzzySharp_PerText     | longAffix    | 4      |  2,013.5 ns |   142.78 ns |   7.83 ns |  1.07 |    0.00 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **longAffix**    | **16**     |  **3,157.4 ns** |   **183.60 ns** |  **10.06 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | longAffix    | 16     |  3,220.1 ns |   133.23 ns |   7.30 ns |  1.02 |    0.00 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | longAffix    | 16     | 10,208.9 ns |   391.39 ns |  21.45 ns |  3.23 |    0.01 |      - |      80 B |          NA |
| FuzzySharp_PerText     | longAffix    | 16     |  2,976.3 ns |   134.57 ns |   7.38 ns |  0.94 |    0.00 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **longAffix**    | **32**     |  **5,906.3 ns** |   **148.42 ns** |   **8.14 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | longAffix    | 32     |  6,347.2 ns | 3,370.51 ns | 184.75 ns |  1.07 |    0.03 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | longAffix    | 32     | 11,741.4 ns |   920.15 ns |  50.44 ns |  1.99 |    0.01 |      - |      80 B |          NA |
| FuzzySharp_PerText     | longAffix    | 32     |  4,566.2 ns |   183.95 ns |  10.08 ns |  0.77 |    0.00 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **oneWordAffix** | **4**      |  **1,547.3 ns** |    **34.96 ns** |   **1.92 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | oneWordAffix | 4      |  1,884.5 ns |    22.98 ns |   1.26 ns |  1.22 |    0.00 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | oneWordAffix | 4      |  3,443.3 ns |   106.92 ns |   5.86 ns |  2.23 |    0.00 |      - |      80 B |          NA |
| FuzzySharp_PerText     | oneWordAffix | 4      |  2,094.7 ns |    53.46 ns |   2.93 ns |  1.35 |    0.00 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **oneWordAffix** | **16**     |  **2,781.4 ns** |   **300.00 ns** |  **16.44 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | oneWordAffix | 16     |  2,991.6 ns |   113.39 ns |   6.22 ns |  1.08 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | oneWordAffix | 16     |  7,070.1 ns |   211.25 ns |  11.58 ns |  2.54 |    0.01 |      - |      80 B |          NA |
| FuzzySharp_PerText     | oneWordAffix | 16     |  2,966.8 ns |    80.10 ns |   4.39 ns |  1.07 |    0.01 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **oneWordAffix** | **32**     |  **5,432.3 ns** |    **60.15 ns** |   **3.30 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | oneWordAffix | 32     |  5,106.2 ns | 2,650.03 ns | 145.26 ns |  0.94 |    0.02 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | oneWordAffix | 32     |  8,559.7 ns |   172.76 ns |   9.47 ns |  1.58 |    0.00 |      - |      80 B |          NA |
| FuzzySharp_PerText     | oneWordAffix | 32     |  4,475.7 ns |   273.85 ns |  15.01 ns |  0.82 |    0.00 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **sharing24**    | **4**      |  **1,332.7 ns** |    **77.50 ns** |   **4.25 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | sharing24    | 4      |  1,578.2 ns |   108.17 ns |   5.93 ns |  1.18 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | sharing24    | 4      |  1,743.7 ns |    83.04 ns |   4.55 ns |  1.31 |    0.00 |      - |      80 B |          NA |
| FuzzySharp_PerText     | sharing24    | 4      |  2,080.8 ns |    39.55 ns |   2.17 ns |  1.56 |    0.00 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **sharing24**    | **16**     |  **2,489.3 ns** |   **210.13 ns** |  **11.52 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | sharing24    | 16     |  2,113.3 ns |    59.88 ns |   3.28 ns |  0.85 |    0.00 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | sharing24    | 16     |  2,387.6 ns |    49.53 ns |   2.71 ns |  0.96 |    0.00 |      - |      80 B |          NA |
| FuzzySharp_PerText     | sharing24    | 16     |  2,876.5 ns |   360.01 ns |  19.73 ns |  1.16 |    0.01 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **sharing24**    | **32**     |  **4,333.3 ns** |   **549.63 ns** |  **30.13 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | sharing24    | 32     |  2,869.1 ns |    86.24 ns |   4.73 ns |  0.66 |    0.00 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | sharing24    | 32     |  3,226.0 ns |   130.49 ns |   7.15 ns |  0.74 |    0.00 |      - |      80 B |          NA |
| FuzzySharp_PerText     | sharing24    | 32     |  4,575.1 ns |   458.90 ns |  25.15 ns |  1.06 |    0.01 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **suffixOnly**   | **4**      |  **1,770.9 ns** |    **67.99 ns** |   **3.73 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | suffixOnly   | 4      |  2,047.9 ns | 1,008.66 ns |  55.29 ns |  1.16 |    0.03 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | suffixOnly   | 4      |  2,852.6 ns |    77.93 ns |   4.27 ns |  1.61 |    0.00 |      - |      80 B |          NA |
| FuzzySharp_PerText     | suffixOnly   | 4      |  1,926.2 ns |   196.74 ns |  10.78 ns |  1.09 |    0.01 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **suffixOnly**   | **16**     |  **2,835.1 ns** |   **101.49 ns** |   **5.56 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | suffixOnly   | 16     |  3,035.7 ns |    98.93 ns |   5.42 ns |  1.07 |    0.00 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | suffixOnly   | 16     |  3,503.9 ns |   213.33 ns |  11.69 ns |  1.24 |    0.00 |      - |      80 B |          NA |
| FuzzySharp_PerText     | suffixOnly   | 16     |  2,897.8 ns |   256.34 ns |  14.05 ns |  1.02 |    0.00 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **suffixOnly**   | **32**     |  **5,771.8 ns** |   **123.50 ns** |   **6.77 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | suffixOnly   | 32     |  4,524.4 ns |   101.47 ns |   5.56 ns |  0.78 |    0.00 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | suffixOnly   | 32     |  7,547.9 ns |   852.95 ns |  46.75 ns |  1.31 |    0.01 |      - |      80 B |          NA |
| FuzzySharp_PerText     | suffixOnly   | 32     |  4,596.0 ns |   206.07 ns |  11.30 ns |  0.80 |    0.00 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **unrelated**    | **4**      |  **1,091.5 ns** |    **15.01 ns** |   **0.82 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | unrelated    | 4      |    381.5 ns |    32.37 ns |   1.77 ns |  0.35 |    0.00 | 0.0005 |      40 B |          NA |
| FuzzySharp_HeldPattern | unrelated    | 4      |    422.2 ns |     9.75 ns |   0.53 ns |  0.39 |    0.00 | 0.0010 |      80 B |          NA |
| FuzzySharp_PerText     | unrelated    | 4      |  1,756.8 ns |    41.40 ns |   2.27 ns |  1.61 |    0.00 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **unrelated**    | **16**     |  **2,444.9 ns** |   **125.09 ns** |   **6.86 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | unrelated    | 16     |    959.5 ns |    43.54 ns |   2.39 ns |  0.39 |    0.00 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | unrelated    | 16     |  1,043.9 ns |   203.99 ns |  11.18 ns |  0.43 |    0.00 |      - |      80 B |          NA |
| FuzzySharp_PerText     | unrelated    | 16     |  2,755.8 ns |   247.43 ns |  13.56 ns |  1.13 |    0.01 |      - |         - |          NA |
|                        |              |        |             |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**      | **unrelated**    | **32**     |  **3,926.3 ns** |   **191.20 ns** |  **10.48 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern   | unrelated    | 32     |  1,789.0 ns |    30.13 ns |   1.65 ns |  0.46 |    0.00 |      - |      40 B |          NA |
| FuzzySharp_HeldPattern | unrelated    | 32     |  1,945.0 ns |   106.54 ns |   5.84 ns |  0.50 |    0.00 |      - |      80 B |          NA |
| FuzzySharp_PerText     | unrelated    | 32     |  4,403.9 ns |   147.29 ns |   8.07 ns |  1.12 |    0.00 |      - |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.LcsGateBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Band | Mean        | Error        | StdDev     | Ratio | RatioSD | Allocated | Alloc Ratio |
|----------- |----- |------------:|-------------:|-----------:|------:|--------:|----------:|------------:|
| **Dp**         | **8**    |   **103.07 ns** |     **4.823 ns** |   **0.264 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 8    |    32.01 ns |     6.547 ns |   0.359 ns |  0.31 |    0.00 |         - |          NA |
| Dp_Cjk     | 8    |   103.01 ns |     2.936 ns |   0.161 ns |  1.00 |    0.00 |         - |          NA |
| Kernel_Cjk | 8    |    52.35 ns |     2.896 ns |   0.159 ns |  0.51 |    0.00 |         - |          NA |
|            |      |             |              |            |       |         |           |             |
| **Dp**         | **12**   |   **183.09 ns** |     **3.806 ns** |   **0.209 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 12   |    39.07 ns |     4.244 ns |   0.233 ns |  0.21 |    0.00 |         - |          NA |
| Dp_Cjk     | 12   |   184.15 ns |    10.329 ns |   0.566 ns |  1.01 |    0.00 |         - |          NA |
| Kernel_Cjk | 12   |    72.39 ns |     0.498 ns |   0.027 ns |  0.40 |    0.00 |         - |          NA |
|            |      |             |              |            |       |         |           |             |
| **Dp**         | **14**   |   **233.94 ns** |     **5.410 ns** |   **0.297 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 14   |    41.85 ns |     3.125 ns |   0.171 ns |  0.18 |    0.00 |         - |          NA |
| Dp_Cjk     | 14   |   235.00 ns |     8.348 ns |   0.458 ns |  1.00 |    0.00 |         - |          NA |
| Kernel_Cjk | 14   |    74.01 ns |     1.811 ns |   0.099 ns |  0.32 |    0.00 |         - |          NA |
|            |      |             |              |            |       |         |           |             |
| **Dp**         | **16**   |   **289.76 ns** |     **5.172 ns** |   **0.283 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 16   |    43.38 ns |     0.268 ns |   0.015 ns |  0.15 |    0.00 |         - |          NA |
| Dp_Cjk     | 16   |   290.21 ns |    15.477 ns |   0.848 ns |  1.00 |    0.00 |         - |          NA |
| Kernel_Cjk | 16   |    77.04 ns |     4.008 ns |   0.220 ns |  0.27 |    0.00 |         - |          NA |
|            |      |             |              |            |       |         |           |             |
| **Dp**         | **18**   |   **351.72 ns** |    **38.745 ns** |   **2.124 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 18   |    46.98 ns |     2.719 ns |   0.149 ns |  0.13 |    0.00 |         - |          NA |
| Dp_Cjk     | 18   |   351.80 ns |     8.700 ns |   0.477 ns |  1.00 |    0.01 |         - |          NA |
| Kernel_Cjk | 18   |    81.54 ns |     0.395 ns |   0.022 ns |  0.23 |    0.00 |         - |          NA |
|            |      |             |              |            |       |         |           |             |
| **Dp**         | **20**   |   **414.95 ns** |     **9.819 ns** |   **0.538 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 20   |    49.99 ns |     5.992 ns |   0.328 ns |  0.12 |    0.00 |         - |          NA |
| Dp_Cjk     | 20   |   416.32 ns |     9.397 ns |   0.515 ns |  1.00 |    0.00 |         - |          NA |
| Kernel_Cjk | 20   |    84.38 ns |     6.335 ns |   0.347 ns |  0.20 |    0.00 |         - |          NA |
|            |      |             |              |            |       |         |           |             |
| **Dp**         | **24**   |   **566.72 ns** |   **360.107 ns** |  **19.739 ns** |  **1.00** |    **0.04** |         **-** |          **NA** |
| Kernel     | 24   |    56.62 ns |     2.207 ns |   0.121 ns |  0.10 |    0.00 |         - |          NA |
| Dp_Cjk     | 24   |   556.53 ns |    46.636 ns |   2.556 ns |  0.98 |    0.03 |         - |          NA |
| Kernel_Cjk | 24   |    96.10 ns |     8.843 ns |   0.485 ns |  0.17 |    0.01 |         - |          NA |
|            |      |             |              |            |       |         |           |             |
| **Dp**         | **32**   |   **949.35 ns** |    **65.595 ns** |   **3.595 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 32   |    71.07 ns |     0.870 ns |   0.048 ns |  0.07 |    0.00 |         - |          NA |
| Dp_Cjk     | 32   | 1,035.97 ns |   339.708 ns |  18.621 ns |  1.09 |    0.02 |         - |          NA |
| Kernel_Cjk | 32   |   110.19 ns |     5.586 ns |   0.306 ns |  0.12 |    0.00 |         - |          NA |
|            |      |             |              |            |       |         |           |             |
| **Dp**         | **48**   | **1,921.40 ns** |    **75.515 ns** |   **4.139 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 48   |    86.83 ns |    10.813 ns |   0.593 ns |  0.05 |    0.00 |         - |          NA |
| Dp_Cjk     | 48   | 2,082.03 ns |    88.272 ns |   4.839 ns |  1.08 |    0.00 |         - |          NA |
| Kernel_Cjk | 48   |   169.37 ns |    11.010 ns |   0.604 ns |  0.09 |    0.00 |         - |          NA |
|            |      |             |              |            |       |         |           |             |
| **Dp**         | **64**   | **3,768.71 ns** |    **37.490 ns** |   **2.055 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 64   |   113.10 ns |     6.958 ns |   0.381 ns |  0.03 |    0.00 |         - |          NA |
| Dp_Cjk     | 64   | 3,595.13 ns |   423.818 ns |  23.231 ns |  0.95 |    0.01 |         - |          NA |
| Kernel_Cjk | 64   |   206.51 ns |     2.435 ns |   0.133 ns |  0.05 |    0.00 |         - |          NA |
|            |      |             |              |            |       |         |           |             |
| **Dp**         | **96**   | **9,235.73 ns** | **2,164.100 ns** | **118.622 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Kernel     | 96   |   237.76 ns |     4.280 ns |   0.235 ns |  0.03 |    0.00 |         - |          NA |
| Dp_Cjk     | 96   | 8,076.46 ns |   515.531 ns |  28.258 ns |  0.87 |    0.01 |         - |          NA |
| Kernel_Cjk | 96   |   651.36 ns |    56.627 ns |   3.104 ns |  0.07 |    0.00 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.LevenshteinBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                     | Length | Mean         | Error        | StdDev     | Ratio | Allocated | Alloc Ratio |
|--------------------------- |------- |-------------:|-------------:|-----------:|------:|----------:|------------:|
| **Distance_Utf16**             | **8**      |     **20.52 ns** |     **0.363 ns** |   **0.020 ns** |  **1.00** |         **-** |          **NA** |
| Distance_Utf16_Cjk         | 8      |     20.99 ns |     1.945 ns |   0.107 ns |  1.02 |         - |          NA |
| Distance_CodePoint         | 8      |    112.00 ns |     2.511 ns |   0.138 ns |  5.46 |         - |          NA |
| NormalizedSimilarity_Utf16 | 8      |     24.27 ns |     0.135 ns |   0.007 ns |  1.18 |         - |          NA |
|                            |        |              |              |            |       |           |             |
| **Distance_Utf16**             | **64**     |    **228.25 ns** |     **1.588 ns** |   **0.087 ns** |  **1.00** |         **-** |          **NA** |
| Distance_Utf16_Cjk         | 64     |    299.44 ns |     5.666 ns |   0.311 ns |  1.31 |         - |          NA |
| Distance_CodePoint         | 64     |    576.40 ns |    20.778 ns |   1.139 ns |  2.53 |         - |          NA |
| NormalizedSimilarity_Utf16 | 64     |    233.56 ns |     1.609 ns |   0.088 ns |  1.02 |         - |          NA |
|                            |        |              |              |            |       |           |             |
| **Distance_Utf16**             | **128**    |    **717.72 ns** |    **81.565 ns** |   **4.471 ns** |  **1.00** |         **-** |          **NA** |
| Distance_Utf16_Cjk         | 128    |  1,360.74 ns |    36.139 ns |   1.981 ns |  1.90 |         - |          NA |
| Distance_CodePoint         | 128    |  1,307.73 ns |   138.513 ns |   7.592 ns |  1.82 |         - |          NA |
| NormalizedSimilarity_Utf16 | 128    |    735.64 ns |    56.189 ns |   3.080 ns |  1.02 |         - |          NA |
|                            |        |              |              |            |       |           |             |
| **Distance_Utf16**             | **512**    |  **9,938.94 ns** | **2,000.392 ns** | **109.648 ns** |  **1.00** |         **-** |          **NA** |
| Distance_Utf16_Cjk         | 512    | 13,851.06 ns |   154.348 ns |   8.460 ns |  1.39 |         - |          NA |
| Distance_CodePoint         | 512    | 11,219.90 ns |   442.305 ns |  24.244 ns |  1.13 |         - |          NA |
| NormalizedSimilarity_Utf16 | 512    |  9,327.39 ns |   395.369 ns |  21.671 ns |  0.94 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.LevenshteinCodePointBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method             | Length | Distinct | Mean         | Error         | StdDev       | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------- |------- |--------- |-------------:|--------------:|-------------:|------:|--------:|----------:|------------:|
| **Distance_CodePoint** | **16**     | **32**       |     **278.6 ns** |      **31.12 ns** |      **1.71 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 16     | 32       |     186.7 ns |       5.07 ns |      0.28 ns |  0.67 |    0.00 |         - |          NA |
|                    |        |          |              |               |              |       |         |           |             |
| **Distance_CodePoint** | **16**     | **512**      |     **276.0 ns** |      **14.44 ns** |      **0.79 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 16     | 512      |     186.8 ns |       5.68 ns |      0.31 ns |  0.68 |    0.00 |         - |          NA |
|                    |        |          |              |               |              |       |         |           |             |
| **Distance_CodePoint** | **24**     | **32**       |     **355.7 ns** |      **22.10 ns** |      **1.21 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 24     | 32       |     257.1 ns |      15.48 ns |      0.85 ns |  0.72 |    0.00 |         - |          NA |
|                    |        |          |              |               |              |       |         |           |             |
| **Distance_CodePoint** | **24**     | **512**      |     **353.4 ns** |      **51.67 ns** |      **2.83 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 24     | 512      |     260.8 ns |      11.85 ns |      0.65 ns |  0.74 |    0.01 |         - |          NA |
|                    |        |          |              |               |              |       |         |           |             |
| **Distance_CodePoint** | **32**     | **32**       |     **433.7 ns** |      **33.22 ns** |      **1.82 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 32     | 32       |     335.5 ns |      11.67 ns |      0.64 ns |  0.77 |    0.00 |         - |          NA |
|                    |        |          |              |               |              |       |         |           |             |
| **Distance_CodePoint** | **32**     | **512**      |     **426.4 ns** |       **3.74 ns** |      **0.21 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 32     | 512      |     334.6 ns |       3.71 ns |      0.20 ns |  0.78 |    0.00 |         - |          NA |
|                    |        |          |              |               |              |       |         |           |             |
| **Distance_CodePoint** | **40**     | **32**       |     **509.9 ns** |      **68.29 ns** |      **3.74 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 40     | 32       |     956.9 ns |     505.76 ns |     27.72 ns |  1.88 |    0.05 |         - |          NA |
|                    |        |          |              |               |              |       |         |           |             |
| **Distance_CodePoint** | **40**     | **512**      |     **497.6 ns** |       **3.97 ns** |      **0.22 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 40     | 512      |     909.1 ns |      48.00 ns |      2.63 ns |  1.83 |    0.00 |         - |          NA |
|                    |        |          |              |               |              |       |         |           |             |
| **Distance_CodePoint** | **128**    | **32**       |   **1,561.5 ns** |     **155.85 ns** |      **8.54 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 128    | 32       |   4,218.3 ns |     863.89 ns |     47.35 ns |  2.70 |    0.03 |         - |          NA |
|                    |        |          |              |               |              |       |         |           |             |
| **Distance_CodePoint** | **128**    | **512**      |   **1,546.1 ns** |      **88.01 ns** |      **4.82 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 128    | 512      |   4,032.2 ns |     570.41 ns |     31.27 ns |  2.61 |    0.02 |         - |          NA |
|                    |        |          |              |               |              |       |         |           |             |
| **Distance_CodePoint** | **512**    | **32**       |  **12,477.9 ns** |     **226.76 ns** |     **12.43 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 512    | 32       |  50,616.0 ns |   1,440.91 ns |     78.98 ns |  4.06 |    0.01 |         - |          NA |
|                    |        |          |              |               |              |       |         |           |             |
| **Distance_CodePoint** | **512**    | **512**      | **447,619.6 ns** | **470,191.07 ns** | **25,772.76 ns** |  **1.00** |    **0.07** |         **-** |          **NA** |
| Distance_Utf16     | 512    | 512      |  50,703.3 ns |   2,501.48 ns |    137.11 ns |  0.11 |    0.01 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.LevenshteinIncumbentBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method               | Length | Mean          | Error         | StdDev       | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------- |------- |--------------:|--------------:|-------------:|------:|--------:|-------:|----------:|------------:|
| **Lodestar**             | **8**      |      **21.56 ns** |      **1.126 ns** |     **0.062 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Fastenshtein         | 8      |      74.66 ns |      6.630 ns |     0.363 ns |  3.46 |    0.02 | 0.0006 |      56 B |          NA |
| Quickenshtein        | 8      |      68.30 ns |      2.534 ns |     0.139 ns |  3.17 |    0.01 |      - |         - |          NA |
| F23_StringSimilarity | 8      |     163.60 ns |     14.228 ns |     0.780 ns |  7.59 |    0.04 | 0.0014 |     128 B |          NA |
|                      |        |               |               |              |       |         |        |           |             |
| **Lodestar**             | **64**     |     **233.69 ns** |      **1.392 ns** |     **0.076 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Fastenshtein         | 64     |   4,790.82 ns |    711.654 ns |    39.008 ns | 20.50 |    0.14 |      - |     280 B |          NA |
| Quickenshtein        | 64     |   1,108.69 ns |     20.881 ns |     1.145 ns |  4.74 |    0.00 |      - |         - |          NA |
| F23_StringSimilarity | 64     |   7,596.25 ns |    920.665 ns |    50.465 ns | 32.51 |    0.19 |      - |     576 B |          NA |
|                      |        |               |               |              |       |         |        |           |             |
| **Lodestar**             | **512**    |   **9,812.36 ns** |    **851.896 ns** |    **46.695 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Fastenshtein         | 512    | 380,539.77 ns | 15,835.161 ns |   867.979 ns | 38.78 |    0.18 |      - |    2072 B |          NA |
| Quickenshtein        | 512    |  31,963.59 ns |  1,165.984 ns |    63.912 ns |  3.26 |    0.01 |      - |         - |          NA |
| F23_StringSimilarity | 512    | 652,051.03 ns | 38,414.708 ns | 2,105.640 ns | 66.45 |    0.33 |      - |    4160 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MyersGateBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Band | Mean        | Error        | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|----------- |----- |------------:|-------------:|----------:|------:|--------:|----------:|------------:|
| **Dp**         | **4**    |    **61.02 ns** |     **9.311 ns** |  **0.510 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 4    |    42.10 ns |     0.140 ns |  0.008 ns |  0.69 |    0.00 |         - |          NA |
| Dp_Cjk     | 4    |    60.41 ns |     2.068 ns |  0.113 ns |  0.99 |    0.01 |         - |          NA |
| Kernel_Cjk | 4    |    42.30 ns |     4.870 ns |  0.267 ns |  0.69 |    0.01 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **6**    |    **81.54 ns** |     **5.201 ns** |  **0.285 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 6    |    43.93 ns |     1.806 ns |  0.099 ns |  0.54 |    0.00 |         - |          NA |
| Dp_Cjk     | 6    |    80.97 ns |     1.711 ns |  0.094 ns |  0.99 |    0.00 |         - |          NA |
| Kernel_Cjk | 6    |    77.01 ns |     4.001 ns |  0.219 ns |  0.94 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **8**    |   **110.43 ns** |     **4.577 ns** |  **0.251 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 8    |    54.35 ns |     1.951 ns |  0.107 ns |  0.49 |    0.00 |         - |          NA |
| Dp_Cjk     | 8    |   110.04 ns |     2.676 ns |  0.147 ns |  1.00 |    0.00 |         - |          NA |
| Kernel_Cjk | 8    |   111.08 ns |    66.869 ns |  3.665 ns |  1.01 |    0.03 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **10**   |   **153.48 ns** |    **17.737 ns** |  **0.972 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 10   |    56.09 ns |     0.915 ns |  0.050 ns |  0.37 |    0.00 |         - |          NA |
| Dp_Cjk     | 10   |   154.70 ns |    24.111 ns |  1.322 ns |  1.01 |    0.01 |         - |          NA |
| Kernel_Cjk | 10   |    89.13 ns |     4.656 ns |  0.255 ns |  0.58 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **12**   |   **206.01 ns** |    **18.050 ns** |  **0.989 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 12   |    60.93 ns |     5.621 ns |  0.308 ns |  0.30 |    0.00 |         - |          NA |
| Dp_Cjk     | 12   |   206.94 ns |     9.110 ns |  0.499 ns |  1.00 |    0.00 |         - |          NA |
| Kernel_Cjk | 12   |   102.61 ns |     3.634 ns |  0.199 ns |  0.50 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **16**   |   **321.12 ns** |    **23.751 ns** |  **1.302 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 16   |    77.46 ns |     0.272 ns |  0.015 ns |  0.24 |    0.00 |         - |          NA |
| Dp_Cjk     | 16   |   321.13 ns |    21.003 ns |  1.151 ns |  1.00 |    0.00 |         - |          NA |
| Kernel_Cjk | 16   |   120.06 ns |    10.489 ns |  0.575 ns |  0.37 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **24**   |   **659.35 ns** |    **32.985 ns** |  **1.808 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 24   |   110.08 ns |     4.190 ns |  0.230 ns |  0.17 |    0.00 |         - |          NA |
| Dp_Cjk     | 24   |   661.59 ns |    54.636 ns |  2.995 ns |  1.00 |    0.00 |         - |          NA |
| Kernel_Cjk | 24   |   157.19 ns |     3.208 ns |  0.176 ns |  0.24 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **32**   | **1,138.36 ns** |    **71.202 ns** |  **3.903 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 32   |   146.64 ns |    13.535 ns |  0.742 ns |  0.13 |    0.00 |         - |          NA |
| Dp_Cjk     | 32   | 1,234.27 ns |    21.467 ns |  1.177 ns |  1.08 |    0.00 |         - |          NA |
| Kernel_Cjk | 32   |   192.63 ns |     4.935 ns |  0.270 ns |  0.17 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **48**   | **2,707.96 ns** |    **22.583 ns** |  **1.238 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 48   |   207.30 ns |     3.367 ns |  0.185 ns |  0.08 |    0.00 |         - |          NA |
| Dp_Cjk     | 48   | 2,499.02 ns |   282.864 ns | 15.505 ns |  0.92 |    0.00 |         - |          NA |
| Kernel_Cjk | 48   |   275.24 ns |    16.151 ns |  0.885 ns |  0.10 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **64**   | **4,435.69 ns** |   **579.811 ns** | **31.781 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 64   |   271.15 ns |     5.510 ns |  0.302 ns |  0.06 |    0.00 |         - |          NA |
| Dp_Cjk     | 64   | 4,437.29 ns |   267.524 ns | 14.664 ns |  1.00 |    0.01 |         - |          NA |
| Kernel_Cjk | 64   |   340.09 ns |     9.017 ns |  0.494 ns |  0.08 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **96**   | **9,768.73 ns** |   **429.272 ns** | **23.530 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 96   |   578.16 ns |    42.032 ns |  2.304 ns |  0.06 |    0.00 |         - |          NA |
| Dp_Cjk     | 96   | 9,781.97 ns | 1,164.586 ns | 63.835 ns |  1.00 |    0.01 |         - |          NA |
| Kernel_Cjk | 96   | 1,144.63 ns |    24.147 ns |  1.324 ns |  0.12 |    0.00 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.OsaBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method             | Length | Mean         | Error        | StdDev     | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------- |------- |-------------:|-------------:|-----------:|------:|--------:|----------:|------------:|
| **Distance_Utf16**     | **8**      |     **28.17 ns** |     **3.100 ns** |   **0.170 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_CodePoint | 8      |    124.85 ns |     7.186 ns |   0.394 ns |  4.43 |    0.03 |         - |          NA |
|                    |        |              |              |            |       |         |           |             |
| **Distance_Utf16**     | **32**     |    **112.11 ns** |     **1.201 ns** |   **0.066 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint | 32     |  1,076.56 ns |    64.928 ns |   3.559 ns |  9.60 |    0.03 |         - |          NA |
|                    |        |              |              |            |       |         |           |             |
| **Distance_Utf16**     | **64**     |    **264.63 ns** |     **2.057 ns** |   **0.113 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint | 64     |  6,159.04 ns | 1,391.381 ns |  76.266 ns | 23.27 |    0.25 |         - |          NA |
|                    |        |              |              |            |       |         |           |             |
| **Distance_Utf16**     | **128**    |  **1,062.76 ns** |    **30.591 ns** |   **1.677 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint | 128    | 31,906.31 ns | 2,854.410 ns | 156.460 ns | 30.02 |    0.13 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PartialRatioLongNeedleBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | NeedleLength | Mean       | Error      | StdDev    | Allocated |
|------------ |------------- |-----------:|-----------:|----------:|----------:|
| **Embedded**    | **65**           |   **6.719 μs** |  **1.6659 μs** | **0.0913 μs** |         **-** |
| EqualLength | 65           |   2.057 μs |  0.0396 μs | 0.0022 μs |         - |
| **Embedded**    | **128**          |  **25.595 μs** |  **0.9657 μs** | **0.0529 μs** |         **-** |
| EqualLength | 128          |   3.907 μs |  0.5046 μs | 0.0277 μs |         - |
| **Embedded**    | **512**          | **918.200 μs** | **60.9882 μs** | **3.3430 μs** |         **-** |
| EqualLength | 512          |  33.045 μs |  1.1445 μs | 0.0627 μs |         - |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ProcessExtractBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.59GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method     | Limit | Mean     | Error     | StdDev    | Ratio | Allocated | Alloc Ratio |
|----------- |------ |---------:|----------:|----------:|------:|----------:|------------:|
| **Extract**    | **1**     | **3.534 ms** | **0.0138 ms** | **0.0008 ms** |  **1.00** |     **248 B** |        **1.00** |
| ExtractOne | 1     | 3.465 ms | 0.1187 ms | 0.0065 ms |  0.98 |     168 B |        0.68 |
|            |       |          |           |           |       |           |             |
| **Extract**    | **5**     | **3.551 ms** | **0.0179 ms** | **0.0010 ms** |  **1.00** |     **344 B** |        **1.00** |
| ExtractOne | 5     | 3.471 ms | 0.1092 ms | 0.0060 ms |  0.98 |     168 B |        0.49 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.QgramBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.37GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method            | Q | Element   | Mean     | Error     | StdDev    | Allocated |
|------------------ |-- |---------- |---------:|----------:|----------:|----------:|
| **JaccardSimilarity** | **1** | **Utf16Unit** | **3.559 μs** | **0.1061 μs** | **0.0058 μs** |     **192 B** |
| **JaccardSimilarity** | **1** | **CodePoint** | **3.029 μs** | **0.3750 μs** | **0.0206 μs** |     **192 B** |
| **JaccardSimilarity** | **3** | **Utf16Unit** | **4.491 μs** | **0.9417 μs** | **0.0516 μs** |     **192 B** |
| **JaccardSimilarity** | **3** | **CodePoint** | **3.725 μs** | **0.1263 μs** | **0.0069 μs** |     **192 B** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RatcliffObershelpBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                   | Length | Mean         | Error       | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------------- |------- |-------------:|------------:|----------:|------:|--------:|----------:|------------:|
| **Similarity_Containment**   | **64**     |     **275.1 ns** |   **250.91 ns** |  **13.75 ns** |  **1.00** |    **0.06** |         **-** |          **NA** |
| Similarity_NearDuplicate | 64     |   3,751.8 ns |    22.81 ns |   1.25 ns | 13.66 |    0.58 |         - |          NA |
|                          |        |              |             |           |       |         |           |             |
| **Similarity_Containment**   | **512**    |  **15,681.4 ns** |   **894.47 ns** |  **49.03 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Similarity_NearDuplicate | 512    | 455,379.2 ns | 8,247.39 ns | 452.07 ns | 29.04 |    0.08 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.StopWordBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.58GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method               | Documents | Mean     | Error     | StdDev    | Ratio | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|--------------------- |---------- |---------:|----------:|----------:|------:|---------:|---------:|---------:|-----------:|------------:|
| **Count**                | **200**       | **1.767 ms** | **0.1013 ms** | **0.0056 ms** |  **1.00** | **115.2344** | **115.2344** | **115.2344** |  **869.87 KB** |        **1.00** |
| CountWithStopWords   | 200       | 1.316 ms | 0.1260 ms | 0.0069 ms |  0.74 |   3.9063 |        - |        - |  407.59 KB |        0.47 |
| Hashing              | 200       | 1.851 ms | 0.0649 ms | 0.0036 ms |  1.05 |  72.2656 |  72.2656 |  72.2656 |  554.24 KB |        0.64 |
| HashingWithStopWords | 200       | 1.505 ms | 0.0728 ms | 0.0040 ms |  0.85 |   1.9531 |        - |        - |  273.65 KB |        0.31 |
|                      |           |          |           |           |       |          |          |          |            |             |
| **Count**                | **1000**      | **8.484 ms** | **0.8388 ms** | **0.0460 ms** |  **1.00** | **859.3750** | **859.3750** | **859.3750** | **3436.17 KB** |        **1.00** |
| CountWithStopWords   | 1000      | 6.587 ms | 0.2548 ms | 0.0140 ms |  0.78 | 382.8125 | 382.8125 | 382.8125 | 1660.59 KB |        0.48 |
| Hashing              | 1000      | 9.240 ms | 0.7302 ms | 0.0400 ms |  1.09 | 500.0000 | 500.0000 | 500.0000 | 2348.67 KB |        0.68 |
| HashingWithStopWords | 1000      | 7.640 ms | 0.1834 ms | 0.0101 ms |  0.90 | 265.6250 | 265.6250 | 265.6250 | 1139.36 KB |        0.33 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TextRankBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.44GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method  | Words | Mean        | Error       | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|-------- |------ |------------:|------------:|----------:|---------:|---------:|---------:|-----------:|
| **Extract** | **2000**  |    **523.3 μs** |    **30.81 μs** |   **1.69 μs** |   **5.8594** |   **1.9531** |        **-** |  **499.33 KB** |
| **Extract** | **8000**  |  **2,250.8 μs** |   **804.92 μs** |  **44.12 μs** |  **39.0625** |  **39.0625** |  **39.0625** | **1965.52 KB** |
| **Extract** | **32000** | **10,678.0 μs** | **3,176.92 μs** | **174.14 μs** | **703.1250** | **703.1250** | **703.1250** | **7946.46 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TokenPatternBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.58GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                     | Pattern       | Mean            | Error           | StdDev        | Gen0    | Gen1    | Gen2    | Allocated  |
|--------------------------- |-------------- |----------------:|----------------:|--------------:|--------:|--------:|--------:|-----------:|
| **Fit**                        | **[^ ]+**         | **29,162,420.7 ns** |   **953,461.71 ns** |  **52,262.45 ns** |       **-** |       **-** |       **-** | **1554.55 KB** |
| Construct                  | [^ ]+         |      1,518.4 ns |        44.48 ns |       2.44 ns |  0.0648 |       - |       - |    5.43 KB |
| ConstructAndFitOneDocument | [^ ]+         |      2,433.4 ns |       131.75 ns |       7.22 ns |  0.0877 |       - |       - |    7.43 KB |
| **Fit**                        | **[a-z]+**        | **23,472,348.9 ns** |   **434,539.43 ns** |  **23,818.57 ns** |       **-** |       **-** |       **-** |    **7.18 KB** |
| Construct                  | [a-z]+        |      1,429.0 ns |        61.52 ns |       3.37 ns |  0.0648 |       - |       - |     5.4 KB |
| ConstructAndFitOneDocument | [a-z]+        |      2,089.4 ns |       124.32 ns |       6.81 ns |  0.0877 |       - |       - |    7.18 KB |
| **Fit**                        | **[A-Za-z]\\w+**  | **33,484,966.2 ns** | **4,476,856.34 ns** | **245,391.60 ns** |       **-** |       **-** |       **-** | **1555.94 KB** |
| Construct                  | [A-Za-z]\\w+  |      2,501.9 ns |       500.29 ns |      27.42 ns |  0.0801 |       - |       - |    6.81 KB |
| ConstructAndFitOneDocument | [A-Za-z]\\w+  |      3,511.7 ns |       497.82 ns |      27.29 ns |  0.0916 |       - |       - |    8.81 KB |
| **Fit**                        | **\\b\\w\\w+\\b** | **18,565,550.7 ns** |   **471,080.30 ns** |  **25,821.50 ns** | **62.5000** | **62.5000** | **62.5000** | **9743.41 KB** |
| Construct                  | \\b\\w\\w+\\b |        848.1 ns |        84.27 ns |       4.62 ns |  0.0219 |       - |       - |    1.87 KB |
| ConstructAndFitOneDocument | \\b\\w\\w+\\b |      1,375.2 ns |        91.50 ns |       5.02 ns |  0.0458 |       - |       - |    3.84 KB |
| **Fit**                        | **\\S+**          | **30,623,824.1 ns** |   **270,120.03 ns** |  **14,806.19 ns** |       **-** |       **-** |       **-** | **1554.41 KB** |
| Construct                  | \\S+          |      1,727.7 ns |        42.17 ns |       2.31 ns |  0.0629 |       - |       - |    5.29 KB |
| ConstructAndFitOneDocument | \\S+          |      2,642.3 ns |       137.26 ns |       7.52 ns |  0.0877 |       - |       - |    7.29 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.VectorStoreChurnBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.58GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  Job-KCTEEL : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

LaunchCount=1
```

<!-- markdownlint-disable MD060 -->

| Method           | Job        | IterationCount | RunStrategy | WarmupCount | Records | Mean         | Error        | StdDev     | Gen0   | Allocated |
|----------------- |----------- |--------------- |------------ |------------ |-------- |-------------:|-------------:|-----------:|-------:|----------:|
| **UpsertThenSearch** | **Job-KCTEEL** | **20**             | **Throughput**  | **5**           | **1000**    |     **53.31 μs** |     **0.182 μs** |   **0.194 μs** |      **-** |   **3.12 KB** |
| UpsertThenHybrid | Job-KCTEEL | 20             | Throughput  | 5           | 1000    |     72.48 μs |     0.284 μs |   0.327 μs | 0.2441 |  20.55 KB |
| Hybrid           | Job-KCTEEL | 20             | Throughput  | 5           | 1000    |     65.56 μs |     0.711 μs |   0.818 μs | 0.1221 |  15.52 KB |
| UpsertThenSearch | ShortRun   | 3              | Default     | 3           | 1000    |     55.11 μs |     2.646 μs |   0.145 μs |      - |   3.12 KB |
| UpsertThenHybrid | ShortRun   | 3              | Default     | 3           | 1000    |     73.50 μs |     5.558 μs |   0.305 μs | 0.2441 |  20.55 KB |
| Hybrid           | ShortRun   | 3              | Default     | 3           | 1000    |    135.15 μs |     4.696 μs |   0.257 μs |      - |  15.52 KB |
| **UpsertThenSearch** | **Job-KCTEEL** | **20**             | **Throughput**  | **5**           | **10000**   |    **612.61 μs** |    **22.601 μs** |  **26.027 μs** |      **-** |   **3.12 KB** |
| UpsertThenHybrid | Job-KCTEEL | 20             | Throughput  | 5           | 10000   |    980.36 μs |     2.305 μs |   2.466 μs |      - |  26.13 KB |
| Hybrid           | Job-KCTEEL | 20             | Throughput  | 5           | 10000   |    891.91 μs |     6.033 μs |   5.925 μs |      - |  21.14 KB |
| UpsertThenSearch | ShortRun   | 3              | Default     | 3           | 10000   |    566.47 μs |    44.171 μs |   2.421 μs |      - |   3.12 KB |
| UpsertThenHybrid | ShortRun   | 3              | Default     | 3           | 10000   |    944.42 μs |   622.067 μs |  34.098 μs |      - |  26.13 KB |
| Hybrid           | ShortRun   | 3              | Default     | 3           | 10000   |    884.28 μs |   505.099 μs |  27.686 μs |      - |  21.14 KB |
| **UpsertThenSearch** | **Job-KCTEEL** | **20**             | **Throughput**  | **5**           | **100000**  |  **7,472.31 μs** |   **210.879 μs** | **242.849 μs** |      **-** |   **3.12 KB** |
| UpsertThenHybrid | Job-KCTEEL | 20             | Throughput  | 5           | 100000  | 12,296.85 μs |   689.622 μs | 794.170 μs |      - |  45.93 KB |
| Hybrid           | Job-KCTEEL | 20             | Throughput  | 5           | 100000  | 12,304.32 μs |   390.424 μs | 449.613 μs |      - |  40.98 KB |
| UpsertThenSearch | ShortRun   | 3              | Default     | 3           | 100000  |  7,491.09 μs | 5,987.344 μs | 328.187 μs |      - |   3.12 KB |
| UpsertThenHybrid | ShortRun   | 3              | Default     | 3           | 100000  | 11,768.76 μs | 2,947.876 μs | 161.583 μs |      - |  45.93 KB |
| Hybrid           | ShortRun   | 3              | Default     | 3           | 100000  | 11,788.50 μs | 2,369.336 μs | 129.871 μs |      - |  40.98 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.VectorizerBenchmarks-report-github

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
INTEL XEON PLATINUM 8573C 3.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                | Documents | Mean        | Error       | StdDev   | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated  | Alloc Ratio |
|---------------------- |---------- |------------:|------------:|---------:|------:|--------:|----------:|----------:|----------:|-----------:|------------:|
| **Count**                 | **200**       |    **209.3 μs** |    **13.10 μs** |  **0.72 μs** |  **1.00** |    **0.00** |    **2.4414** |    **0.4883** |         **-** |   **205.5 KB** |        **1.00** |
| Tfidf                 | 200       |    222.6 μs |     7.69 μs |  0.42 μs |  1.06 |    0.00 |    2.6855 |    0.4883 |         - |  234.64 KB |        1.14 |
| CountBigrams          | 200       |    622.7 μs |    35.27 μs |  1.93 μs |  2.97 |    0.01 |    6.8359 |    1.9531 |         - |  586.98 KB |        2.86 |
| CountCharWordBoundary | 200       |  1,765.2 μs |    37.68 μs |  2.07 μs |  8.43 |    0.03 |  382.8125 |  382.8125 |  382.8125 |  1676.4 KB |        8.16 |
| Hashing               | 200       |    235.7 μs |     2.78 μs |  0.15 μs |  1.13 |    0.00 |    1.4648 |         - |         - |  136.13 KB |        0.66 |
|                       |           |             |             |          |       |         |           |           |           |            |             |
| **Count**                 | **1000**      |  **1,336.9 μs** |    **11.64 μs** |  **0.64 μs** |  **1.00** |    **0.00** |  **109.3750** |  **109.3750** |  **109.3750** |   **835.3 KB** |        **1.00** |
| Tfidf                 | 1000      |  1,449.3 μs |    52.70 μs |  2.89 μs |  1.08 |    0.00 |  142.5781 |  142.5781 |  142.5781 |   979.7 KB |        1.17 |
| CountBigrams          | 1000      |  3,236.3 μs |    78.77 μs |  4.32 μs |  2.42 |    0.00 |  398.4375 |  398.4375 |  398.4375 | 2319.66 KB |        2.78 |
| CountCharWordBoundary | 1000      | 11,013.3 μs | 1,744.45 μs | 95.62 μs |  8.24 |    0.06 | 1015.6250 | 1015.6250 | 1015.6250 | 12012.7 KB |       14.38 |
| Hashing               | 1000      |  1,393.9 μs |    53.89 μs |  2.95 μs |  1.04 |    0.00 |   70.3125 |   70.3125 |   70.3125 |  570.75 KB |        0.68 |

<!-- markdownlint-enable MD060 -->

## Against rapidfuzz, in this same run

Both sides on this VM in these minutes, which is what makes the ratio readable where the absolutes are not.

- `levenshtein`
- `indel`
- `cdist`

### compare-cdist

```text
Python: {'rapidfuzz': '3.14.6', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.16
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| cdist_ratio_n50 | 0.014 | 0.023 | 1.68x | 0.014 | 0.023 | 1.68x |
| cdist_wratio_n50 | 1.363 | 1.854 | 1.36x | 1.363 | 1.854 | 1.36x |
| cdist_ratio_varied_n50 | 0.013 | 0.018 | 1.39x | 0.013 | 0.018 | 1.39x |
| cdist_ratio_varied_cutoff90_n50 | 0.013 | 0.018 | 1.38x | 0.013 | 0.018 | 1.38x |
| cdist_ratio_n200 | 0.227 | 0.275 | 1.21x | 0.228 | 0.275 | 1.20x |
| cdist_wratio_n200 | 18.863 | 27.532 | 1.46x | 18.864 | 27.532 | 1.46x |
| cdist_ratio_varied_n200 | 0.206 | 0.214 | 1.04x | 0.206 | 0.214 | 1.03x |
| cdist_ratio_varied_cutoff90_n200 | 0.205 | 0.214 | 1.04x | 0.206 | 0.214 | 1.04x |
| cdist_ratio_n500 | 1.361 | 1.642 | 1.21x | 1.365 | 1.642 | 1.20x |
| cdist_wratio_n500 | 108.890 | 162.451 | 1.49x | 108.906 | 162.454 | 1.49x |
| cdist_ratio_varied_n500 | 1.224 | 1.256 | 1.03x | 1.228 | 1.256 | 1.02x |
| cdist_ratio_varied_cutoff90_n500 | 1.232 | 1.258 | 1.02x | 1.238 | 1.258 | 1.02x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-indel

```text
Python: rapidfuzz 3.14.6 (py 3.12.16)
C#:     Lodestar.Text on .NET 10.0.16 (mode Utf16Unit)
```

<!-- markdownlint-disable MD060 -->

| alphabet | length | Python ns/pair | C# ns/pair | speedup (py/C#) |
|---|---:|---:|---:|:---|
| latin | 8 | 91.3 | 13.8 | 6.60x C# faster |
| latin | 32 | 132.3 | 60.2 | 2.20x C# faster |
| latin | 128 | 375.3 | 318.6 | 1.18x C# faster |
| latin | 512 | 3349.9 | 3867.6 | 1.15x Py faster |
| cjk | 8 | 100.3 | 13.9 | 7.22x C# faster |
| cjk | 32 | 246.5 | 192.9 | 1.28x C# faster |
| cjk | 128 | 1652.0 | 1069.3 | 1.54x C# faster |
| cjk | 512 | 14689.4 | 6919.9 | 2.12x C# faster |

Note: Indel is len(a)+len(b)-2*LCS on both sides, so this compares the subsequence kernels. Lodestar's is Hyyro's bit-parallel LLCS above a pattern of 8 and a rolling-row dynamic program below it (#273).

<!-- markdownlint-enable MD060 -->

### compare-levenshtein

```text
Python: rapidfuzz 3.14.6 (py 3.12.16)
C#:     Lodestar.Text on .NET 10.0.16 (mode Utf16Unit)
```

<!-- markdownlint-disable MD060 -->

| alphabet | length | Python ns/pair | C# ns/pair | speedup (py/C#) |
|---|---:|---:|---:|:---|
| latin | 8 | 114.1 | 13.1 | 8.74x C# faster |
| latin | 32 | 198.1 | 121.1 | 1.64x C# faster |
| latin | 128 | 1299.9 | 694.1 | 1.87x C# faster |
| latin | 512 | 10417.7 | 9486.8 | 1.10x C# faster |
| cjk | 8 | 115.1 | 13.2 | 8.74x C# faster |
| cjk | 32 | 306.6 | 239.4 | 1.28x C# faster |
| cjk | 128 | 2471.4 | 1808.0 | 1.37x C# faster |
| cjk | 512 | 21887.7 | 15504.4 | 1.41x C# faster |

Note: Python times the realistic per-call loop; rapidfuzz's C core uses the bit-parallel Myers algorithm, so it scales better on long strings.

<!-- markdownlint-enable MD060 -->

## Ratios that moved

Read against `bench/nightly/ratios.csv` by `tools/nightly_series.py`, under the thresholds that script sets. A ratio moves when either side of it does: read its baseline before calling a movement a regression.

**New tonight: 37.** Each of these had not moved on its previous reading.

| class | parameters | method | kind | tonight | against | change | threshold |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| `OsaBenchmarks` | Length=128 | `Distance_CodePoint` | step | 30.02 | 0.99 | +2932% | 30% |
| `CdistIncumbentBenchmarks` | Size=50 | `Lodestar_HandWrittenLoop` | step | 10.7 | 0.92 | +1063% | 30% |
| `CdistIncumbentBenchmarks` | Size=200 | `Lodestar_HandWrittenLoop` | step | 11.32 | 0.99 | +1043% | 30% |
| `CdistIncumbentBenchmarks` | Size=200 | `FuzzySharp_ExtractAllPerQuery` | step | 13.01 | 2.1 | +520% | 30% |
| `CdistIncumbentBenchmarks` | Size=50 | `FuzzySharp_ExtractAllPerQuery` | step | 14.05 | 2.45 | +473% | 30% |
| `CdistCutoffBenchmarks` | Cutoff=0, Widths=True | `Lodestar_Cdist_EveryPair` | step | 1.67 | 0.93 | +80% | 30% |
| `CdistCutoffBenchmarks` | Cutoff=60, Widths=False | `Lodestar_Cdist_EveryPair` | step | 1.68 | 0.99 | +70% | 30% |
| `FuzzBenchmarks` | — | `TokenSetRatio` | step | 3.22 | 9.29 | -65% | 46% |
| `FuzzBenchmarks` | — | `TokenSortRatio` | step | 3.32 | 8.48 | -61% | 49% |
| `CdistCutoffBenchmarks` | Cutoff=0, Widths=False | `Lodestar_Cdist_EveryPair` | step | 1.64 | 1.03 | +59% | 30% |
| `FuzzBenchmarks` | — | `WRatio` | step | 5.6 | 12.23 | -54% | 42% |
| `CdistCutoffBenchmarks` | Cutoff=80, Widths=False | `Lodestar_Cdist_EveryPair` | step | 1.61 | 1.05 | +53% | 30% |
| `IndelPatternBenchmarks` | Corpus=unrelated, Length=4 | `FuzzySharp_PerText` | step | 1.61 | 3.35 | -52% | 30% |
| `IndelPatternBenchmarks` | Corpus=suffixOnly, Length=32 | `FuzzySharp_PerText` | step | 0.8 | 1.5 | -47% | 36% |
| `IndelPatternBenchmarks` | Corpus=sharing24, Length=4 | `Lodestar_HeldPattern` | step | 1.18 | 0.81 | +46% | 30% |
| `DamerauLevenshteinBenchmarks` | Length=12 | `F23StringSimilarity` | step | 2.99 | 2.06 | +45% | 30% |
| `IndelPatternBenchmarks` | Corpus=oneWordAffix, Length=32 | `FuzzySharp_PerText` | step | 0.82 | 1.47 | -44% | 30% |
| `CdistCutoffBenchmarks` | Cutoff=60, Widths=True | `Lodestar_Cdist_EveryPair` | step | 1.7 | 1.18 | +44% | 30% |
| `IndelPatternBenchmarks` | Corpus=longAffix, Length=32 | `FuzzySharp_PerText` | step | 0.77 | 1.36 | -43% | 30% |
| `IndelPatternBenchmarks` | Corpus=beyondTable, Length=32 | `FuzzySharp_PerText` | step | 0.8 | 1.38 | -42% | 30% |
| `IndelPatternBenchmarks` | Corpus=suffixOnly, Length=4 | `FuzzySharp_PerText` | step | 1.09 | 1.84 | -41% | 30% |
| `IndelPatternBenchmarks` | Corpus=suffixOnly, Length=16 | `FuzzySharp_PerText` | step | 1.02 | 1.7 | -40% | 30% |
| `IndelPatternBenchmarks` | Corpus=longAffix, Length=16 | `FuzzySharp_PerText` | step | 0.94 | 1.53 | -39% | 30% |
| `IndelPatternBenchmarks` | Corpus=longAffix, Length=4 | `FuzzySharp_PerText` | step | 1.07 | 1.67 | -36% | 30% |
| `IndelPatternBenchmarks` | Corpus=oneWordAffix, Length=16 | `FuzzySharp_PerText` | step | 1.07 | 1.67 | -36% | 30% |
| `IndelPatternBenchmarks` | Corpus=sharing24, Length=16 | `FuzzySharp_PerText` | step | 1.16 | 1.8 | -36% | 30% |
| `OsaBenchmarks` | Length=8 | `Distance_CodePoint` | step | 4.43 | 3.28 | +35% | 30% |
| `LcsGateBenchmarks` | Band=8 | `Kernel_Cjk` | step | 0.51 | 0.78 | -35% | 30% |
| `IndelPatternBenchmarks` | Corpus=beyondTable, Length=4 | `FuzzySharp_PerText` | step | 0.95 | 1.44 | -34% | 30% |
| `IndelPatternBenchmarks` | Corpus=sharing24, Length=4 | `FuzzySharp_PerText` | step | 1.56 | 2.34 | -33% | 30% |
| `DamerauLevenshteinBenchmarks` | Length=120 | `F23StringSimilarity` | step | 2.95 | 2.22 | +33% | 30% |
| `FuzzBenchmarks` | — | `PartialRatio` | step | 5.02 | 7.47 | -33% | 30% |
| `LcsGateBenchmarks` | Band=8 | `Kernel` | step | 0.31 | 0.45 | -31% | 30% |
| `IndelPatternBenchmarks` | Corpus=beyondTable, Length=16 | `FuzzySharp_PerText` | step | 1 | 1.45 | -31% | 30% |
| `MyersGateBenchmarks` | Band=4 | `Kernel` | step | 0.69 | 1 | -31% | 30% |
| `MyersGateBenchmarks` | Band=4 | `Kernel_Cjk` | step | 0.69 | 0.99 | -30% | 30% |
| `IndelPatternBenchmarks` | Corpus=suffixOnly, Length=4 | `Lodestar_HeldPattern` | drift | 1.16 | 0.91 | +22% | 20% |

**Still away from their median: 25.** These moved on an earlier run, and their median has not caught up yet.

| class | parameters | method | kind | tonight | against | change | threshold |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| `FuzzIncumbentBenchmarks` | Operation=PartialRatio | `FuzzySharp` | step | 1.17 | 13.64 | -91% | 30% |
| `FuzzIncumbentBenchmarks` | Operation=WRatio | `FuzzySharp` | step | 1.59 | 3.86 | -59% | 30% |
| `FuzzIncumbentBenchmarks` | Operation=Ratio | `FuzzySharp` | step | 0.9 | 2.02 | -55% | 30% |
| `IndelPatternBenchmarks` | Corpus=unrelated, Length=32 | `Lodestar_HeldPattern` | step | 0.46 | 0.3 | +53% | 30% |
| `IndelPatternBenchmarks` | Corpus=suffixOnly, Length=16 | `Lodestar_HeldPattern` | step | 1.07 | 0.7 | +53% | 30% |
| `IndelPatternBenchmarks` | Corpus=sharing24, Length=16 | `Lodestar_HeldPattern` | step | 0.85 | 0.56 | +52% | 30% |
| `IndelPatternBenchmarks` | Corpus=sharing24, Length=32 | `Lodestar_HeldPattern` | step | 0.66 | 0.44 | +50% | 34% |
| `FuzzIncumbentBenchmarks` | Operation=TokenSetRatio | `FuzzySharp` | step | 1.09 | 2.14 | -49% | 30% |
| `IndelPatternBenchmarks` | Corpus=unrelated, Length=16 | `FuzzySharp_PerText` | step | 1.13 | 2.05 | -45% | 30% |
| `IndelPatternBenchmarks` | Corpus=longAffix, Length=32 | `Lodestar_HeldPattern` | step | 1.07 | 0.76 | +41% | 37% |
| `IndelPatternBenchmarks` | Corpus=unrelated, Length=16 | `Lodestar_HeldPattern` | drift | 0.39 | 0.31 | +35% | 20% |
| `IndelPatternBenchmarks` | Corpus=beyondTable, Length=32 | `Lodestar_HeldPattern` | step | 1.06 | 0.79 | +34% | 30% |
| `IndelPatternBenchmarks` | Corpus=sharing24, Length=32 | `FuzzySharp_PerText` | step | 1.06 | 1.58 | -33% | 30% |
| `IndelPatternBenchmarks` | Corpus=unrelated, Length=32 | `FuzzySharp_PerText` | step | 1.12 | 1.64 | -32% | 30% |
| `LcsGateBenchmarks` | Band=20 | `Kernel` | drift | 0.12 | 0.14 | -29% | 20% |
| `LcsGateBenchmarks` | Band=20 | `Kernel_Cjk` | drift | 0.2 | 0.23 | -26% | 20% |
| `IndelPatternBenchmarks` | Corpus=oneWordAffix, Length=32 | `Lodestar_HeldPattern` | drift | 0.94 | 0.75 | +25% | 20% |
| `LcsGateBenchmarks` | Band=16 | `Kernel` | drift | 0.15 | 0.2 | -25% | 20% |
| `LcsGateBenchmarks` | Band=18 | `Kernel` | drift | 0.13 | 0.17 | -24% | 20% |
| `IndelPatternBenchmarks` | Corpus=suffixOnly, Length=32 | `Lodestar_HeldPattern` | drift | 0.78 | 0.77 | +23% | 20% |
| `LcsGateBenchmarks` | Band=24 | `Kernel_Cjk` | drift | 0.17 | 0.18 | -22% | 20% |
| `LcsGateBenchmarks` | Band=32 | `Kernel` | drift | 0.07 | 0.09 | -22% | 20% |
| `BkTreeBenchmarks` | Radius=2, Shape=clustered | `TreeWithinDistance` | drift | 1.62 | 1.53 | -21% | 20% |
| `BkTreeBenchmarks` | Radius=3, Shape=uniform | `TreeWithinDistance` | drift | 1.65 | 1.55 | -21% | 20% |
| `LcsGateBenchmarks` | Band=48 | `Kernel` | drift | 0.05 | 0.05 | -20% | 20% |
