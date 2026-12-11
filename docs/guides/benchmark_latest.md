# Latest known benchmark result, per method

> **Generated. Do not edit.** Produced by `.github/workflows/bench-nightly.yml` from the
> wiki's own history, alongside [nightly_run](nightly_run.md).

**Not a comparison across methods.** Each section below is the last night that method was
actually re-run -- whichever night touched the source near it, not necessarily last night,
and not the same night as its neighbours here. Every run measures on a GitHub hosted
runner whose hardware differs night to night, so a number here says "this is the last
known reading", never "faster than the section above it".

## Per method

### Lodestar.Gpu.Benchmarks.BitParallelEditDistanceBenchmarks-report-github

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Gpu.Benchmarks.ChainedProductBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Gpu.Benchmarks.CosineTopKSelectionBenchmarks-report-github

_As of 2026-12-10, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

```text
BenchmarkDotNet v0.15.8, Linux Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45 4.55GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method       | Documents | K    | Device               | Mean           | Error          | StdDev        | Ratio    | RatioSD | Gen0   | Allocated   | Alloc Ratio |
|------------- |---------- |----- |--------------------- |---------------:|---------------:|--------------:|---------:|--------:|-------:|------------:|------------:|
| **SimdBaseline** | **10000**     | **10**   | **CPUAc(...) GPU) [26]** |       **5.505 ms** |      **0.2167 ms** |     **0.0119 ms** |     **1.00** |    **0.00** |      **-** |       **26 KB** |        **1.00** |
| GpuResident  | 10000     | 10   | CPUAc(...) GPU) [26] |  23,839.356 ms | 21,886.6345 ms | 1,199.6803 ms | 4,330.72 |  188.91 |      - |  1518.13 KB |       58.39 |
|              |           |      |                      |                |                |               |          |         |        |             |             |
| **SimdBaseline** | **10000**     | **100**  | **CPUAc(...) GPU) [26]** |       **4.446 ms** |      **0.1762 ms** |     **0.0097 ms** |     **1.00** |    **0.00** |      **-** |    **37.25 KB** |        **1.00** |
| GpuResident  | 10000     | 100  | CPUAc(...) GPU) [26] |  23,828.670 ms | 10,648.3591 ms |   583.6725 ms | 5,359.11 |  114.13 |      - |  1540.63 KB |       41.36 |
|              |           |      |                      |                |                |               |          |         |        |             |             |
| **SimdBaseline** | **10000**     | **1000** | **CPUAc(...) GPU) [26]** |       **7.688 ms** |      **0.4698 ms** |     **0.0258 ms** |     **1.00** |    **0.00** | **7.8125** |   **149.75 KB** |        **1.00** |
| GpuResident  | 10000     | 1000 | CPUAc(...) GPU) [26] |  27,519.547 ms |  6,493.1325 ms |   355.9105 ms | 3,579.39 |   41.41 |      - |  1765.63 KB |       11.79 |
|              |           |      |                      |                |                |               |          |         |        |             |             |
| **SimdBaseline** | **100000**    | **10**   | **CPUAc(...) GPU) [26]** |      **56.824 ms** |      **6.8294 ms** |     **0.3743 ms** |     **1.00** |    **0.01** |      **-** |       **26 KB** |        **1.00** |
| GpuResident  | 100000    | 10   | CPUAc(...) GPU) [26] | 231,091.523 ms | 19,679.0880 ms | 1,078.6772 ms | 4,066.91 |   28.49 |      - | 39277.26 KB |    1,510.66 |
|              |           |      |                      |                |                |               |          |         |        |             |             |
| **SimdBaseline** | **100000**    | **100**  | **CPUAc(...) GPU) [26]** |      **58.376 ms** |      **7.2876 ms** |     **0.3995 ms** |     **1.00** |    **0.01** |      **-** |    **37.25 KB** |        **1.00** |
| GpuResident  | 100000    | 100  | CPUAc(...) GPU) [26] | 232,033.265 ms |  7,939.0794 ms |   435.1677 ms | 3,974.91 |   24.43 |      - | 39299.76 KB |    1,055.03 |
|              |           |      |                      |                |                |               |          |         |        |             |             |
| **SimdBaseline** | **100000**    | **1000** | **CPUAc(...) GPU) [26]** |      **62.626 ms** |     **10.3489 ms** |     **0.5673 ms** |     **1.00** |    **0.01** |      **-** |   **149.75 KB** |        **1.00** |
| GpuResident  | 100000    | 1000 | CPUAc(...) GPU) [26] | 237,170.989 ms | 30,089.9589 ms | 1,649.3322 ms | 3,787.32 |   37.35 |      - | 39524.76 KB |      263.94 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Gpu.Benchmarks.TiledMinHashSignaturesBenchmarks-report-github

_As of 2026-11-18, measured at commit `1a87da350fbdf0a6f569275fd6868c72f0bd8371`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Xeon Platinum 8370C CPU 2.80GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method         | Documents | Permutations | Device               | Mean         | Error         | StdDev       | Ratio | RatioSD | Gen0       | Gen1       | Gen2      | Allocated | Alloc Ratio |
|--------------- |---------- |------------- |--------------------- |-------------:|--------------:|-------------:|------:|--------:|-----------:|-----------:|----------:|----------:|------------:|
| **CpuBaseline**    | **5000**      | **64**           | **CPUAc(...) GPU) [26]** |     **88.08 ms** |      **5.474 ms** |     **0.300 ms** |  **1.00** |    **0.00** |          **-** |          **-** |         **-** |   **2.98 MB** |        **1.00** |
| GpuResident    | 5000      | 64           | CPUAc(...) GPU) [26] |  4,572.75 ms |  2,829.875 ms |   155.115 ms | 51.91 |    1.53 |          - |          - |         - |   5.81 MB |        1.95 |
| GpuWithHashing | 5000      | 64           | CPUAc(...) GPU) [26] |  4,584.78 ms |  2,337.456 ms |   128.124 ms | 52.05 |    1.27 |          - |          - |         - |  10.94 MB |        3.68 |
|                |           |              |                      |              |               |              |       |         |            |            |           |           |             |
| **CpuBaseline**    | **5000**      | **128**          | **CPUAc(...) GPU) [26]** |    **106.29 ms** |     **16.010 ms** |     **0.878 ms** |  **1.00** |    **0.01** |          **-** |          **-** |         **-** |    **4.2 MB** |        **1.00** |
| GpuResident    | 5000      | 128          | CPUAc(...) GPU) [26] |  8,530.43 ms |  5,095.588 ms |   279.306 ms | 80.26 |    2.35 |          - |          - |         - |  13.78 MB |        3.28 |
| GpuWithHashing | 5000      | 128          | CPUAc(...) GPU) [26] |  9,006.34 ms |  1,701.221 ms |    93.250 ms | 84.74 |    0.97 |          - |          - |         - |  18.91 MB |        4.51 |
|                |           |              |                      |              |               |              |       |         |            |            |           |           |             |
| **CpuBaseline**    | **50000**     | **64**           | **CPUAc(...) GPU) [26]** |    **877.98 ms** |    **146.065 ms** |     **8.006 ms** |  **1.00** |    **0.01** |  **1000.0000** |          **-** |         **-** |  **29.76 MB** |        **1.00** |
| GpuResident    | 50000     | 64           | CPUAc(...) GPU) [26] | 43,189.71 ms |  1,724.803 ms |    94.542 ms | 49.19 |    0.40 |  3000.0000 |  2000.0000 | 2000.0000 | 160.07 MB |        5.38 |
| GpuWithHashing | 50000     | 64           | CPUAc(...) GPU) [26] | 44,100.17 ms |  2,678.312 ms |   146.807 ms | 50.23 |    0.42 |  5000.0000 |  3000.0000 | 2000.0000 | 211.63 MB |        7.11 |
|                |           |              |                      |              |               |              |       |         |            |            |           |           |             |
| **CpuBaseline**    | **50000**     | **128**          | **CPUAc(...) GPU) [26]** |  **1,062.07 ms** |    **177.276 ms** |     **9.717 ms** |  **1.00** |    **0.01** |  **1000.0000** |          **-** |         **-** |  **41.96 MB** |        **1.00** |
| GpuResident    | 50000     | 128          | CPUAc(...) GPU) [26] | 86,186.90 ms | 11,179.375 ms |   612.779 ms | 81.15 |    0.82 | 10000.0000 |  9000.0000 | 8000.0000 | 536.25 MB |       12.78 |
| GpuWithHashing | 50000     | 128          | CPUAc(...) GPU) [26] | 88,871.79 ms | 42,422.425 ms | 2,325.316 ms | 83.68 |    2.01 | 12000.0000 | 10000.0000 | 8000.0000 | 587.68 MB |       14.01 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Gpu.Benchmarks.TiledSparseDenseProductBenchmarks-report-github

_As of 2026-10-16, measured at commit `724c791262e7139428ab02fd4e70a6e05305bac7`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 24.04.5 LTS (Noble Numbat)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 10.0.402
  [Host]   : .NET 10.0.13 (10.0.1326.50504), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.13 (10.0.1326.50504), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method      | Documents | Width | Device               | Mean           | Error          | StdDev        | Ratio    | RatioSD | Gen0       | Gen1       | Gen2       | Allocated  | Alloc Ratio |
|------------ |---------- |------ |--------------------- |---------------:|---------------:|--------------:|---------:|--------:|-----------:|-----------:|-----------:|-----------:|------------:|
| **CpuBaseline** | **5000**      | **64**    | **CPUAc(...) GPU) [26]** |       **4.736 ms** |      **0.1452 ms** |     **0.0080 ms** |     **1.00** |    **0.00** |   **148.4375** |   **148.4375** |   **148.4375** |    **2.44 MB** |        **1.00** |
| GpuResident | 5000      | 64    | CPUAc(...) GPU) [26] |   7,936.388 ms | 10,448.8434 ms |   572.7364 ms | 1,675.93 |  104.77 |          - |          - |          - |   20.95 MB |        8.58 |
| GpuFromHost | 5000      | 64    | CPUAc(...) GPU) [26] |   7,583.749 ms |  3,533.5361 ms |   193.6850 ms | 1,601.47 |   35.50 |          - |          - |          - |   23.26 MB |        9.53 |
|             |           |       |                      |                |                |               |          |         |            |            |            |            |             |
| **CpuBaseline** | **5000**      | **256**   | **CPUAc(...) GPU) [26]** |      **15.436 ms** |      **2.7440 ms** |     **0.1504 ms** |     **1.00** |    **0.01** |   **125.0000** |   **125.0000** |   **125.0000** |    **9.77 MB** |        **1.00** |
| GpuResident | 5000      | 256   | CPUAc(...) GPU) [26] |  30,068.332 ms |  6,222.5518 ms |   341.0791 ms | 1,948.06 |   25.18 |  1000.0000 |          - |          - |  139.74 MB |       14.31 |
| GpuFromHost | 5000      | 256   | CPUAc(...) GPU) [26] |  29,886.177 ms |  6,531.8107 ms |   358.0306 ms | 1,936.26 |   25.85 |  1000.0000 |          - |          - |  146.05 MB |       14.96 |
|             |           |       |                      |                |                |               |          |         |            |            |            |            |             |
| **CpuBaseline** | **50000**     | **64**    | **CPUAc(...) GPU) [26]** |      **46.911 ms** |      **1.4874 ms** |     **0.0815 ms** |     **1.00** |    **0.00** |   **181.8182** |   **181.8182** |   **181.8182** |   **24.41 MB** |        **1.00** |
| GpuResident | 50000     | 64    | CPUAc(...) GPU) [26] |  74,761.614 ms | 15,795.4996 ms |   865.8046 ms | 1,593.68 |   16.16 | 10000.0000 |  9000.0000 |  8000.0000 |  519.77 MB |       21.29 |
| GpuFromHost | 50000     | 64    | CPUAc(...) GPU) [26] |  75,025.414 ms | 14,813.2074 ms |   811.9619 ms | 1,599.30 |   15.18 | 11000.0000 | 10000.0000 |  9000.0000 |  546.85 MB |       22.40 |
|             |           |       |                      |                |                |               |          |         |            |            |            |            |             |
| **CpuBaseline** | **50000**     | **256**   | **CPUAc(...) GPU) [26]** |     **168.351 ms** |     **79.0823 ms** |     **4.3348 ms** |     **1.00** |    **0.03** |   **250.0000** |   **250.0000** |   **250.0000** |   **97.66 MB** |        **1.00** |
| GpuResident | 50000     | 256   | CPUAc(...) GPU) [26] | 308,955.099 ms | 21,708.5470 ms | 1,189.9187 ms | 1,836.01 |   42.01 | 83000.0000 | 82000.0000 | 72000.0000 |  7354.9 MB |       75.31 |
| GpuFromHost | 50000     | 256   | CPUAc(...) GPU) [26] | 303,791.917 ms | 16,859.3839 ms |   924.1197 ms | 1,805.33 |   41.14 | 81000.0000 | 80000.0000 | 70000.0000 | 7381.63 MB |       75.59 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.CorrelationBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Stats.Benchmarks.DoubleOnlyIncumbentBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

### Lodestar.Stats.Benchmarks.GlmBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Stats.Benchmarks.GlmNegativeBinomialBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Stats.Benchmarks.GlmOffsetBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Stats.Benchmarks.KolmogorovDurbinBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Stats.Benchmarks.KsAutoBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Stats.Benchmarks.LeastSquaresRoutingBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Stats.Benchmarks.MannWhitneyExactBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.AddedTokenScanBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.ArtifactLoadOnlyBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

### Lodestar.Text.Benchmarks.BatchEmbeddingBenchmarks-report-github

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method             | CorpusSize | Mean       | Error      | StdDev    | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------------- |----------- |-----------:|-----------:|----------:|------:|--------:|--------:|-------:|----------:|------------:|
| **UnitLoop**           | **1**          |   **2.872 μs** |  **0.2204 μs** | **0.0121 μs** |  **1.00** |    **0.01** |  **0.1373** |      **-** |   **2.27 KB** |        **1.00** |
| EmbedBatch         | 1          |   3.098 μs |  0.3476 μs | 0.0191 μs |  1.08 |    0.01 |  0.1717 |      - |   2.81 KB |        1.24 |
| EmbedBatchBucketed | 1          |   3.063 μs |  0.8831 μs | 0.0484 μs |  1.07 |    0.02 |  0.1717 |      - |   2.81 KB |        1.24 |
|                    |            |            |            |           |       |         |         |        |           |             |
| **UnitLoop**           | **8**          |  **28.976 μs** | **21.6863 μs** | **1.1887 μs** |  **1.00** |    **0.05** |  **1.8005** |      **-** |  **29.48 KB** |        **1.00** |
| EmbedBatch         | 8          |  10.078 μs |  2.4678 μs | 0.1353 μs |  0.35 |    0.01 |  1.3580 | 0.0153 |  22.38 KB |        0.76 |
| EmbedBatchBucketed | 8          |  10.074 μs |  0.1586 μs | 0.0087 μs |  0.35 |    0.01 |  1.3580 | 0.0153 |  22.38 KB |        0.76 |
|                    |            |            |            |           |       |         |         |        |           |             |
| **UnitLoop**           | **32**         | **112.362 μs** |  **2.0781 μs** | **0.1139 μs** |  **1.00** |    **0.00** |  **6.7139** |      **-** | **110.99 KB** |        **1.00** |
| EmbedBatch         | 32         |  39.296 μs | 20.1338 μs | 1.1036 μs |  0.35 |    0.01 |  5.0049 | 0.1831 |  82.75 KB |        0.75 |
| EmbedBatchBucketed | 32         |  34.342 μs |  3.5501 μs | 0.1946 μs |  0.31 |    0.00 |  4.2114 | 0.1221 |  69.23 KB |        0.62 |
|                    |            |            |            |           |       |         |         |        |           |             |
| **UnitLoop**           | **128**        | **444.544 μs** | **85.9375 μs** | **4.7105 μs** |  **1.00** |    **0.01** | **26.8555** | **0.4883** |  **443.9 KB** |        **1.00** |
| EmbedBatch         | 128        | 146.158 μs | 36.0246 μs | 1.9746 μs |  0.33 |    0.00 | 20.0195 | 2.6855 | 329.78 KB |        0.74 |
| EmbedBatchBucketed | 128        | 132.286 μs | 10.7936 μs | 0.5916 μs |  0.30 |    0.00 | 15.8691 | 2.1973 | 262.27 KB |        0.59 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BertNormalizerBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

### Lodestar.Text.Benchmarks.BkTreeBenchmarks-report-github

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.BlockedTableBenchmarks-report-github (run 2)

_As of 2026-08-27, measured at commit `2483f1a00691271083f00baf3835de96bf0a4076`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 24.04.4 LTS (Noble Numbat)
AMD EPYC 9V74, 1 CPU, 4 logical and 2 physical cores
.NET SDK 10.0.400
  [Host]   : .NET 10.0.11 (10.0.1126.37416), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.11 (10.0.1126.37416), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method | length | Mean          | Error        | StdDev     | Allocated |
|------- |------- |--------------:|-------------:|-----------:|----------:|
| **Latin**  | **1000**   |      **51.93 μs** |     **0.631 μs** |   **0.035 μs** |         **-** |
| Cjk    | 1000   |      56.06 μs |     2.402 μs |   0.132 μs |         - |
| **Latin**  | **10000**  |   **5,514.80 μs** | **1,122.506 μs** |  **61.528 μs** |         **-** |
| Cjk    | 10000  |   6,234.71 μs |   289.373 μs |  15.862 μs |         - |
| **Latin**  | **65536**  | **202,152.38 μs** | **5,826.234 μs** | **319.356 μs** |         **-** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.Bm25Benchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

### Lodestar.Text.Benchmarks.BpeBenchmarks-report-github

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method  | Mean     | Error    | StdDev   | Ratio | RatioSD | Gen0      | Allocated | Alloc Ratio |
|-------- |---------:|---------:|---------:|------:|--------:|----------:|----------:|------------:|
| Unigram | 14.71 ms | 3.204 ms | 0.176 ms |  1.00 |    0.01 |  500.0000 |   8.19 MB |        1.00 |
| Bpe     | 51.23 ms | 5.383 ms | 0.295 ms |  3.48 |    0.04 | 1700.0000 |  28.47 MB |        3.48 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BpeScalingBenchmarks-report-github

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method                    | Length | Mean       | Error     | StdDev    | Gen0   | Gen1   | Allocated |
|-------------------------- |------- |-----------:|----------:|----------:|-------:|-------:|----------:|
| **BpeOnOnePathologicalToken** | **512**    |   **8.782 μs** |  **1.361 μs** | **0.0746 μs** | **0.4578** |      **-** |   **7.48 KB** |
| **BpeOnOnePathologicalToken** | **1024**   |  **18.598 μs** |  **6.190 μs** | **0.3393 μs** | **0.8850** |      **-** |  **14.53 KB** |
| **BpeOnOnePathologicalToken** | **2048**   |  **39.344 μs** |  **5.892 μs** | **0.3230 μs** | **1.7090** | **0.0610** |  **28.58 KB** |
| **BpeOnOnePathologicalToken** | **4096**   | **247.970 μs** | **26.801 μs** | **1.4691 μs** | **3.4180** |      **-** |  **56.63 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BpeWordCacheBenchmarks-report-github

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  InvocationCount=1  IterationCount=3  
LaunchCount=1  UnrollFactor=1  WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method            | Mean     | Error    | StdDev    | Allocated |
|------------------ |---------:|---------:|----------:|----------:|
| EncodeUnseenProse | 3.751 ms | 3.624 ms | 0.1987 ms |   1.54 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BucketRouteDiagnostics-report-github

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.ClassificationReportBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.ClusteringAgreementBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.DbscanDimensionBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.DecompositionWidthBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.DistanceIncumbentBenchmarks-report-github

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.DoubleMetaphoneBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.EmbeddingSearchHelpersBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

### Lodestar.Text.Benchmarks.EncoderIncumbentBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.ExtractOneIncumbentBenchmarks-report-github

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.HouseholderQrBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.IndelBenchmarks-report-github

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.KMeansFitIncumbentBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.LcsGateBenchmarks-report-github

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.ManyLabelsMetricsBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.MetaNumericsPcaBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.MultiClassRocAucBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.MyersGateBenchmarks-report-github

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.PartialFitBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.PartitionValidityBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.PersistenceBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.RankingMetricsBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.RatcliffObershelpBenchmarks-report-github

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.RegressionMetricsBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.SentencePieceBpeLineageBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.SimilaritySketchBenchmarks-report-github

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

### Lodestar.Text.Benchmarks.SmallArtifactBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

### Lodestar.Text.Benchmarks.SplitterIncumbentBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.StopWordBenchmarks-report-github

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.TokenizerIncumbentBenchmarks-report-github

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3
```

<!-- markdownlint-disable MD060 -->

| Method       | Model         | Mean      | Error     | StdDev   | Ratio | RatioSD | Gen0      | Allocated | Alloc Ratio |
|------------- |-------------- |----------:|----------:|---------:|------:|--------:|----------:|----------:|------------:|
| **Lodestar**     | **WordPiece**     |  **10.95 ms** |  **1.664 ms** | **0.091 ms** |  **1.00** |    **0.01** |  **531.2500** |   **8.71 MB** |        **1.00** |
| MlTokenizers | WordPiece     |  29.63 ms |  8.153 ms | 0.447 ms |  2.71 |    0.04 |  218.7500 |   3.55 MB |        0.41 |
|              |               |           |           |          |       |         |           |           |             |
| **Lodestar**     | **SentencePiece** |  **30.89 ms** |  **6.396 ms** | **0.351 ms** |  **1.00** |    **0.01** |  **500.0000** |   **7.98 MB** |        **1.00** |
| MlTokenizers | SentencePiece |  40.54 ms |  9.106 ms | 0.499 ms |  1.31 |    0.02 |  307.6923 |   5.65 MB |        0.71 |
|              |               |           |           |          |       |         |           |           |             |
| **Lodestar**     | **ByteLevelBpe**  |  **51.08 ms** | **10.761 ms** | **0.590 ms** |  **1.00** |    **0.01** | **1700.0000** |  **28.47 MB** |        **1.00** |
| MlTokenizers | ByteLevelBpe  | 154.78 ms | 81.259 ms | 4.454 ms |  3.03 |    0.08 | 3500.0000 |  59.08 MB |        2.08 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TopKAccuracyBenchmarks-report-github

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### Lodestar.Text.Benchmarks.VectorMathBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### Lodestar.Text.Benchmarks.VectorizerIncumbentBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

### compare-cdist

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### compare-cluster-weighted

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### compare-indel

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### compare-iv

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### compare-levenshtein

_As of 2026-12-11, measured at commit `c543af82e4b91dfdd231e4a758a909dab32bc33f`._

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

### compare-metrics

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### compare-nmf-transform

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### compare-persistence

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### compare-survival-aalen

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### compare-survival-family

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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

### compare-transformers

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
Python: {'scikit-learn': '1.9.1', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| normalize_n10000 | 0.186 | 0.211 | 1.13x | 0.187 | 0.211 | 1.13x |
| polynomial_n10000 | 0.511 | 0.461 | 0.90x | 0.513 | 0.461 | 0.90x |
| kbins_fit_n10000 | 0.988 | 1.152 | 1.17x | 0.988 | 1.152 | 1.17x |
| kbins_n10000 | 0.309 | 2.762 | 8.93x | 0.371 | 2.761 | 7.44x |
| quantile_fit_n10000 | 1.052 | 2.130 | 2.02x | 1.052 | 2.130 | 2.02x |
| quantile_n10000 | 0.993 | 1.015 | 1.02x | 0.992 | 1.015 | 1.02x |
| power_fit_n10000 | 3.277 | 34.551 | 10.54x | 3.280 | 34.546 | 10.53x |
| power_n10000 | 0.787 | 0.440 | 0.56x | 0.787 | 0.440 | 0.56x |
| knn_impute_n10000 | 3.521 | 13.783 | 3.91x | 3.521 | 54.736 | 15.55x |
| label_n10000 | 0.687 | 0.421 | 0.61x | 0.687 | 0.421 | 0.61x |
| normalize_n100000 | 0.979 | 1.003 | 1.02x | 1.261 | 1.003 | 0.80x |
| polynomial_n100000 | 2.279 | 3.339 | 1.47x | 2.873 | 3.337 | 1.16x |
| kbins_fit_n100000 | 10.248 | 4.781 | 0.47x | 10.764 | 4.781 | 0.44x |
| kbins_n100000 | 3.646 | 7.122 | 1.95x | 4.359 | 7.120 | 1.63x |
| quantile_fit_n100000 | 10.543 | 11.350 | 1.08x | 10.988 | 11.350 | 1.03x |
| quantile_n100000 | 9.099 | 9.476 | 1.04x | 9.377 | 9.475 | 1.01x |
| power_fit_n100000 | 34.526 | 219.290 | 6.35x | 36.278 | 219.283 | 6.04x |
| power_n100000 | 7.035 | 2.678 | 0.38x | 7.326 | 2.678 | 0.37x |
| knn_impute_n100000 | 3.591 | 10.264 | 2.86x | 3.591 | 41.009 | 11.42x |
| label_n100000 | 8.837 | 4.512 | 0.51x | 9.029 | 4.511 | 0.50x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-var

_As of 2026-12-09, measured at commit `abe1229cdef482e03997ddd0d364e6a51afe2dd4`._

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
